using RimWorld;
using System.Reflection;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace CommonSense
{
    public class JoyGiver_TakeDrug_Patient : JoyGiver_Ingest
    {
        private static readonly List<ThingDef> takeableDrugs = [];

        protected override Thing BestIngestItem(Pawn pawn, Predicate<Thing> extraValidator)
        {
            if (pawn.drugs == null)
            {
                return null;
            }
            bool predicate(Thing t) => CanIngestForJoy(pawn, t) && (extraValidator == null || extraValidator(t)) && t.def.ingestible != null && t.def.ingestible.drugCategory != DrugCategory.None;
            ThingOwner<Thing> innerContainer = pawn.inventory.innerContainer;
            for (int i = 0; i < innerContainer.Count; i++)
            {
                if (predicate(innerContainer[i]))
                {
                    return innerContainer[i];
                }
            }

            takeableDrugs.Clear();
            DrugPolicy currentPolicy = pawn.drugs.CurrentPolicy;
            for (int j = 0; j < currentPolicy.Count; j++)
            {
                if (/*flag ||*/ currentPolicy[j].allowedForJoy)
                {
                    takeableDrugs.Add(currentPolicy[j].drug);
                }
            }
            //
            takeableDrugs.Shuffle();
            for (int k = 0; k < takeableDrugs.Count; k++)
            {
                List<Thing> list = pawn.Map.listerThings.ThingsOfDef(takeableDrugs[k]);
                if (list.Count > 0)
                {
                    Thing thing = GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, list, PathEndMode.OnCell, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, predicate, null);
                    if (thing != null)
                    {
                        return thing;
                    }
                }
            }
            return null;
        }
    }
}