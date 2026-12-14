using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;

namespace RaidBotLoadouts;

internal static class MeleeBotPatches
{
    [HarmonyPatch(typeof(BotWeaponSelector), nameof(BotWeaponSelector.SetSlotItem))]
    private static class WeaponSelection
    {
        private static bool Prefix(BotWeaponSelector __instance, Callback<IHandsController> onSpawn)
        {
            __instance.FindItemsInSlots(anyway: false);
            if (__instance is InfectedBotWeaponSelector || __instance._melee is null
                || __instance.FirstPrimaryWeaponItem is not null || __instance.SecondPrimaryWeaponItem is not null
                || __instance._holsterItem is not null)
            {
                return true;
            }

            // The standard spawn selector only checks slots for firearms.
            var owner = __instance._owner;
            var player = owner.GetPlayer;
            __instance._mainWeapon = EquipmentSlot.Scabbard;
            __instance._lastEquipmentSlot = EquipmentSlot.Scabbard;
            __instance.IsChanging = true;
            if (player.HandsController.Item == __instance._melee)
            {
                OnEquipped(new Result<IHandsController>(player.HandsController));
            }
            else
            {
                player.SetSlotItem(EquipmentSlot.Scabbard, OnEquipped);
            }
            return false;

            void OnEquipped(Result<IHandsController> result)
            {
                onSpawn(result);
                if (result.Succeed && owner.WeaponManager.IsMelee)
                {
                    owner.WeaponManager.IsReady = true;
                }
            }
        }
    }

    [HarmonyPatch(typeof(BaseBrain), MethodType.Constructor, typeof(BotOwner))]
    private static class BrainSetup
    {
        private const int MeleeLayerId = 6526;

        private static void Postfix(BaseBrain __instance, BotOwner owner)
        {
            if (owner.WeaponManager.Selector._mainWeapon == EquipmentSlot.Scabbard)
            {
                __instance.TryAddLayer(MeleeLayerId, new MeleeLayer(owner), activeOnStart: true);
            }
        }
    }

    [HarmonyPatch(typeof(BotWeaponManager), nameof(BotWeaponManager.ChecnBlockAuto))]
    private static class FireMode
    {
        private static bool Prefix(BotWeaponManager __instance) =>
            __instance.ShootController is not null || __instance.Melee?.MeleeWeaponEquipped != true;
    }

    [HarmonyPatch(typeof(ShootData), nameof(ShootData.OnMoveStateChanged))]
    private static class TriggerOnMove
    {
        private static bool Prefix(ShootData __instance) =>
            __instance.ShootController is not null || !__instance._owner.WeaponManager.IsMelee;
    }

    [HarmonyPatch(typeof(BotUnderbarrelLauncherController), nameof(BotUnderbarrelLauncherController.IsActive), MethodType.Getter)]
    private static class LauncherActive
    {
        private static bool Prefix(BotUnderbarrelLauncherController __instance, ref bool __result)
        {
            if (__instance._owner.WeaponManager.CurrentWeapon is not null)
            {
                return true;
            }

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(BotUnderbarrelLauncherController), nameof(BotUnderbarrelLauncherController.TryGetUnderbarrelWeapon))]
    private static class LauncherLookup
    {
        private static bool Prefix(BotUnderbarrelLauncherController __instance, ref Launcher? underbarrelWeapon, ref bool __result)
        {
            if (__instance._owner.WeaponManager.CurrentWeapon is not null)
            {
                return true;
            }

            underbarrelWeapon = null;
            __result = false;
            return false;
        }
    }

    private sealed class MeleeLayer(BotOwner owner) : BaseLogicLayerSimple(owner, 200)
    {
        public override string Name() => "Raid Bot Loadouts melee";

        public override bool ShallUseNow() => _owner.WeaponManager.IsMelee && _owner.Memory.GoalEnemy is not null;

        public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision() =>
            new(BotLogicDecision.oneMeleeAttack, "Melee only");

        public override AICoreActionEnd EndOneMeleeAttack() =>
            new("Melee target lost", !ShallUseNow());
    }
}
