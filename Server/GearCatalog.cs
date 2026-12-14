using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;

namespace RaidBotLoadouts;

internal sealed record GearEntry(MongoId Id, EquipmentSlots Slot, BotTypeInventory Source);
internal sealed record ArmorSelection(GearEntry Entry, int? Grade);

internal sealed class GearCatalog
{
    private static readonly (MongoId Id, string Label, string EnglishLabel)[] Categories =
    [
        (BaseClasses.SHOTGUN, "Дробовики", "Shotguns"),
        (BaseClasses.ASSAULT_RIFLE, "Штурмовые винтовки", "Assault rifles"),
        (BaseClasses.ASSAULT_CARBINE, "Штурмовые карабины", "Assault carbines"),
        (BaseClasses.SMG, "Пистолеты-пулемёты", "Submachine guns"),
        (BaseClasses.MARKSMAN_RIFLE, "Марксманские винтовки", "Marksman rifles"),
        (BaseClasses.SNIPER_RIFLE, "Снайперские винтовки", "Sniper rifles"),
        (BaseClasses.MACHINE_GUN, "Пулемёты", "Machine guns"),
        (BaseClasses.PISTOL, "Пистолеты", "Pistols"),
        (BaseClasses.REVOLVER, "Револьверы", "Revolvers"),
        (BaseClasses.GRENADE_LAUNCHER, "Гранатомёты", "Grenade launchers"),
        (BaseClasses.ROCKET_LAUNCHER, "Ракетницы", "Flare guns"),
        (BaseClasses.SPECIAL_WEAPON, "Специальное оружие", "Special weapons")
    ];

    internal Dictionary<string, GearEntry> WeaponById { get; } = new(StringComparer.OrdinalIgnoreCase);
    internal Dictionary<string, GearEntry> ArmorById { get; } = new(StringComparer.OrdinalIgnoreCase);
    internal Dictionary<string, GearEntry[]> WeaponsByCategory { get; } = new(StringComparer.OrdinalIgnoreCase);
    internal Dictionary<int, GearEntry[]> ArmorByClass { get; }
    internal GearChoice[] Weapons { get; }
    internal GearChoice[] Armor { get; }
    internal GearChoice[] WeaponCategories { get; }

    internal GearCatalog(BotTable bots, TemplateTable templates, LocaleService locales, ItemHelper items)
    {
        var russian = locales.GetLocaleDb("ru");
        var english = locales.GetLocaleDb("en");
        foreach (var bot in bots.Types.Values.OfType<BotType>())
        {
            var source = bot.BotInventory;
            AddSlot(WeaponById, source, EquipmentSlots.FirstPrimaryWeapon, id => items.IsOfBaseclass(id, BaseClasses.WEAPON));
            AddSlot(WeaponById, source, EquipmentSlots.SecondPrimaryWeapon, id => items.IsOfBaseclass(id, BaseClasses.WEAPON));
            AddSlot(WeaponById, source, EquipmentSlots.Holster, id => items.IsOfBaseclass(id, BaseClasses.WEAPON));
            AddSlot(ArmorById, source, EquipmentSlots.ArmorVest, _ => true);
            AddSlot(ArmorById, source, EquipmentSlots.TacticalVest, id => IsBodyArmor(id, templates, items));
        }

        foreach (var (category, _, _) in Categories)
        {
            var entries = WeaponById.Values.Where(entry => items.IsOfBaseclass(entry.Id, category)).ToArray();
            if (entries.Length > 0)
            {
                WeaponsByCategory.Add(category.ToString(), entries);
            }
        }

        WeaponCategories = Categories.Where(category => WeaponsByCategory.ContainsKey(category.Id.ToString()))
            .Select(category => new GearChoice
            {
                Id = category.Id.ToString(), Name = category.Label, EnglishName = category.EnglishLabel
            }).ToArray();
        ArmorByClass = ArmorById.Values.SelectMany(entry => ArmorGrades(entry).Select(grade => (Grade: grade, Entry: entry)))
            .GroupBy(variant => variant.Grade)
            .ToDictionary(group => group.Key, group => group.Select(variant => variant.Entry).ToArray());
        Weapons = Choices(WeaponById);
        Armor = Choices(ArmorById);

        IEnumerable<int> ArmorGrades(GearEntry entry)
        {
            var properties = templates.Items[entry.Id].Properties;
            var frontSlot = properties?.Slots?.FirstOrDefault(slot => IsFrontPlate(slot.Name));
            if (frontSlot is not null)
            {
                return CompatiblePlates(frontSlot, templates).Select(id => Grade(id, templates)).Distinct();
            }

            var grade = BuiltInGrade(entry.Id, templates);
            return grade > 0 ? [grade] : [];
        }

        void AddSlot(Dictionary<string, GearEntry> catalog, BotTypeInventory source, EquipmentSlots slot, Func<MongoId, bool> include)
        {
            if (!source.Equipment.TryGetValue(slot, out var pool))
            {
                return;
            }

            foreach (var id in pool.Keys)
            {
                var key = id.ToString();
                if (!catalog.ContainsKey(key) && templates.Items.ContainsKey(id) && include(id))
                {
                    catalog.Add(key, new GearEntry(id, slot, source));
                }
            }
        }

        static string? NonBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

        GearChoice[] Choices(Dictionary<string, GearEntry> catalog) => catalog.Select(pair =>
        {
            var nameKey = $"{pair.Key} Name";
            var shortKey = $"{pair.Key} ShortName";
            var templateName = templates.Items[pair.Value.Id].Name;
            var englishName = NonBlank(english.GetValueOrDefault(nameKey)) ?? NonBlank(english.GetValueOrDefault(shortKey));
            return new GearChoice
            {
                Id = pair.Key,
                Name = NonBlank(russian.GetValueOrDefault(nameKey)) ?? englishName ?? NonBlank(templateName) ?? pair.Key,
                EnglishName = englishName,
                // Older clients search Name and SearchText only.
                SearchText = string.Join(" ", russian.GetValueOrDefault(shortKey), englishName,
                    english.GetValueOrDefault(shortKey), templateName, pair.Key)
            };
        }).OrderBy(choice => choice.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }

    internal static bool IsFrontPlate(string? slot) => string.Equals(slot, "front_plate", StringComparison.OrdinalIgnoreCase);
    internal static bool IsBackPlate(string? slot) => string.Equals(slot, "back_plate", StringComparison.OrdinalIgnoreCase);

    internal static MongoId[] CompatiblePlates(Slot slot, TemplateTable templates) =>
        (slot.Properties?.Filters ?? []).SelectMany(filter => filter.Filter ?? [])
            .Where(id => Grade(id, templates) > 0).Distinct().ToArray();

    internal static int Grade(MongoId id, TemplateTable templates) =>
        templates.Items.GetValueOrDefault(id)?.Properties?.ArmorClass ?? 0;

    internal static int BuiltInGrade(MongoId id, TemplateTable templates)
    {
        var grade = Grade(id, templates);
        if (grade > 0)
        {
            return grade;
        }

        var slots = templates.Items.GetValueOrDefault(id)?.Properties?.Slots;
        return slots?.Where(slot => string.Equals(slot.Name, "soft_armor_front", StringComparison.OrdinalIgnoreCase))
            .SelectMany(slot => slot.Properties?.Filters ?? [])
            .SelectMany(filter => filter.Filter ?? [])
            .Select(insert => Grade(insert, templates)).DefaultIfEmpty().Max() ?? 0;
    }

    internal static bool IsBodyArmor(MongoId id, TemplateTable templates, ItemHelper items) =>
        items.IsOfBaseclass(id, BaseClasses.ARMOR)
        || (items.IsOfBaseclass(id, BaseClasses.VEST)
            && (BuiltInGrade(id, templates) > 0
                || templates.Items.GetValueOrDefault(id)?.Properties?.Slots?.Any(slot => IsFrontPlate(slot.Name)) == true));

    internal static bool IsProtectiveGear(MongoId id, TemplateTable templates, ItemHelper items) =>
        BuiltInGrade(id, templates) > 0 || items.IsOfBaseclass(id, BaseClasses.ARMOR_PLATE) || IsBodyArmor(id, templates, items)
        // Modular helmets can get all their protection from required default inserts.
        || templates.Items.GetValueOrDefault(id)?.Properties?.Slots?.Any(slot => slot.Required == true
            && slot.Properties?.Filters?.Any(filter => filter.Plate is { } plate && Grade(plate, templates) > 0) == true) == true;
}
