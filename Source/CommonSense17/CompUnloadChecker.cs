using HarmonyLib;
using RimWorld;
using Verse;

namespace CommonSense
{
    public class CompUnloadChecker : ThingComp
    {
        public bool ShouldUnload = false;
        public bool WasInInventory = false;

        public override void PostExposeData()
        {
            base.PostExposeData();
            if (parent.ParentHolder != null)
            {
                Scribe_Values.Look(ref ShouldUnload, "CommonSenseShouldUnload", defaultValue: false);
                Scribe_Values.Look(ref WasInInventory, "CommonSenseWasInInventory", defaultValue: false);
            }
        }
        public void Init(bool AShouldUnload, bool AWasInInventory)
        {
            ShouldUnload = AShouldUnload;
            WasInInventory = AWasInInventory;
        }

        public static CompUnloadChecker GetChecker(Thing thing, bool InitShouldUnload = false, bool InitWasInInventory = false)
        {

            if (thing is not ThingWithComps && !thing.GetType().IsSubclassOf(typeof(ThingWithComps)))
                return null;
            ThingWithComps TWC = (ThingWithComps)thing;
            if (TWC.AllComps == null)
                return null;
            CompUnloadChecker thingComp = thing.TryGetComp<CompUnloadChecker>();
            if (thingComp == null)
            {
                thingComp = (CompUnloadChecker)Activator.CreateInstance(typeof(CompUnloadChecker));
                thingComp.parent = TWC;
                TWC.AllComps.Add(thingComp);
            }
            thingComp.ShouldUnload = thingComp.ShouldUnload || InitShouldUnload;
            thingComp.WasInInventory = thingComp.WasInInventory || InitWasInInventory;
            return thingComp;
        }

        public static Thing GetFirstMarked(Pawn pawn)
        {
            Thing t = null;
            if (pawn.inventory != null) t = pawn.inventory.innerContainer.FirstOrDefault(x => x.TryGetComp<CompUnloadChecker>()?.ShouldUnload == true);
            if (Settings.gui_manual_unload)
            {
                if (t == null && pawn.equipment != null) t = pawn.equipment.AllEquipmentListForReading.FirstOrDefault(x => x.TryGetComp<CompUnloadChecker>()?.ShouldUnload == true);
                if (t == null && pawn.apparel != null) t = pawn.apparel.WornApparel.FirstOrDefault(x => x.TryGetComp<CompUnloadChecker>()?.ShouldUnload == true);
            }
            return t;
        }
    }
}