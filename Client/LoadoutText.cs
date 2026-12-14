using System;
using System.Globalization;

namespace RaidBotLoadouts;

internal sealed class LoadoutText(bool russian)
{
    internal static readonly LoadoutText English = new(false);
    internal static readonly LoadoutText Russian = new(true);

    internal static LoadoutText ForCulture(string? culture) =>
        culture == EFT.LocalizationManager.RUSSIAN_LOCALIZATION ? Russian : English;

    internal string Menu => russian ? "Экипировка ботов" : "Bot Loadouts";
    internal string Title => russian ? "Экипировка ботов · следующий рейд" : "Bot Loadouts · Next raid";
    internal string Group => russian ? "Группа" : "Group";
    internal string Weapon => russian ? "Оружие" : "Weapon";
    internal string Armor => russian ? "Броня" : "Armor";
    internal string Scavs => russian ? "Дикие" : "Scavs";
    internal string Pmcs => russian ? "ЧВК" : "PMCs";
    internal string Bosses => russian ? "Боссы" : "Bosses";
    internal string NoGrenades => russian ? "Без гранат" : "No grenades";
    internal string GrenadeHint => russian ? "Убрать гранаты у этой группы" : "Remove grenades from this group";
    internal string Ushankas => russian ? "Ушанки у всех ботов" : "Give all bots ushankas";
    internal string LootFilter => russian ? "Только выбранное оружие и броня в рейде" : "Only selected weapons and armor in this raid";
    internal string FilterHint => russian
        ? "С фильтром пустые поля используют выбор других групп."
        : "With the filter on, empty fields use selections from other groups.";
    internal string Toggle(bool enabled) => russian ? (enabled ? "ВКЛ" : "ВЫКЛ") : (enabled ? "ON" : "OFF");

    internal string Category => russian ? "Категория" : "Category";
    internal string ArmorClass => russian ? "Класс брони" : "Armor class";
    internal string Grade(int grade) => russian ? $"Класс {grade}" : $"Class {grade}";
    internal string Model => russian ? "Модель" : "Model";
    internal string Search => russian ? "Поиск" : "Search";
    internal string NoResults => russian ? "Ничего не найдено." : "No results found.";
    internal string Default => russian ? "По умолчанию" : "Default";
    internal string SpecialMode(bool weapon) => weapon
        ? (russian ? "Только ближний бой" : "Melee only")
        : (russian ? "Без брони" : "No armor");

    internal string Close => russian ? "Закрыть" : "Close";
    internal string Save => russian ? "Сохранить" : "Save";
    internal string Saving => russian ? "Сохраняю…" : "Saving…";
    internal string Retry => russian ? "Повторить" : "Retry";
    internal string Loading => russian ? "Загрузка оружия и брони…" : "Loading weapons and armor…";
    internal string NoCatalog => russian ? "Каталог недоступен." : "Catalog unavailable.";
    internal string NoServer => russian ? "Серверная часть мода недоступна." : "The server mod is unavailable.";
    internal string SaveFailed => russian
        ? "Сохранение не подтверждено сервером. Попробуй ещё раз."
        : "The server did not confirm the save. Please try again.";
    internal string? Error(LoadoutReply? reply) => russian ? reply?.Error : reply?.EnglishError ?? reply?.Error;

    internal string Name(GearChoice? item) => item is null
        ? (russian ? "Предмет недоступен" : "Item unavailable")
        : russian ? item.Name : item.EnglishName ?? item.Name;

    internal void SortModels(GearChoice[] models)
    {
        var comparer = StringComparer.Create(CultureInfo.GetCultureInfo(russian ? "ru" : "en"), true);
        Array.Sort(models, (a, b) => comparer.Compare(Name(a), Name(b)));
    }
}
