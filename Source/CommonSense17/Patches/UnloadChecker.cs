using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace CommonSense.Patches
{
    [HarmonyPatch(typeof(GenDrop), nameof(GenDrop.TryDropSpawn))]
    public static class GenPlace_TryDropSpawn_NewTmp_CommonSensePatch
    {

        public static void Postfix(Thing resultingThing)
        {
            CompUnloadChecker UChecker = resultingThing.TryGetComp<CompUnloadChecker>();
            if (UChecker != null)
            {
                UChecker.WasInInventory = false;
                UChecker.ShouldUnload = false;
            }

        }
    }

    [HarmonyPatch(typeof(ThingWithComps), "ExposeData")]
    public static class ThingWithComps_ExposeData_CommonSensePatch
    {
        public static void Postfix(ThingWithComps __instance)
        {
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                bool a = false;
                bool b = false;
                Scribe_Values.Look(ref a, "CommonSenseShouldUnload", defaultValue: false);
                Scribe_Values.Look(ref b, "CommonSenseWasInInventory", defaultValue: false);
                if (a || b)
                    CompUnloadChecker.GetChecker(__instance, a, b);
            }
        }
    }

    [HarmonyPatch(typeof(ThingOwner<Thing>), "TryAdd", [typeof(Thing), typeof(bool)])]
    public static class ThingOwnerThing_TryAdd_CommonSensePatch
    {
        public static void Postfix(ThingOwner<Thing> __instance, bool __result, Thing item)
        {
            if (!__result || item.Destroyed || item.stackCount == 0)
                return;

            if (__instance.Owner is Pawn_InventoryTracker)
            {
                CompUnloadChecker.GetChecker(__instance[^1], false, true);
            }
        }
    }

    [HarmonyPatch(typeof(JobGiver_UnloadYourInventory), "TryGiveJob", [typeof(Pawn)])]
    public static class JobGiver_UnloadYourInventory_TryGiveJob_CommonSensePatch
    {
        public static bool Prefix(ref Job __result, ref Pawn pawn)
        {
            Thing thing = CompUnloadChecker.GetFirstMarked(pawn);
            if (thing != null)
            {
                __result = new Job(CommonSenseJobDefOf.UnloadMarkedItems);
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(ITab_Pawn_Gear), "DrawThingRow")]
    public static class ITab_Pawn_Gear_DrawThingRow_CommonSensePatch
    {
        internal static bool Prepare()
        {
            if((ITab_Pawn_Gear_Utility.LCanControl = AccessTools.Property(typeof(ITab_Pawn_Gear), "CanControl")) == null) Log.Message("Couldn't find ITab_Pawn_Gear.CanControl");
            if ((ITab_Pawn_Gear_Utility.LSelPawnForGear = AccessTools.Property(typeof(ITab_Pawn_Gear), "SelPawnForGear")) == null) Log.Message("Couldn't find ITab_Pawn_Gear.SelPawnForGear");
            if ((ITab_Pawn_Gear_Utility.LInterfaceDrop = AccessTools.Method(typeof(ITab_Pawn_Gear), "InterfaceDrop", [typeof(Thing)])) == null) Log.Message("Couldn't find ITab_Pawn_Gear.InterfaceDrop");
            return !Settings.optimal_patching_in_use || Settings.gui_manual_unload;
        }
        internal static bool Prefix(ITab_Pawn_Gear __instance, ref float y, ref float width, Thing thing, bool inventory)
        {
            return Utility.DrawThingRow(__instance, ref y, ref width, thing, inventory);
        }
    }
}