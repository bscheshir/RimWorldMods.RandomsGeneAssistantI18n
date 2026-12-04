using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RandomsGeneAssistantI18n.Patches
{
    [HarmonyPatch(typeof(Building_GeneAssembler), nameof(Building_GeneAssembler.GetInspectString))]
    public static class PatchGeneAssemblerFilledSlots
    {
        [HarmonyPostfix]
        public static void Postfix(Building_GeneAssembler __instance, ref string __result)
        {
            if (__instance == null)
            {
                return;
            }

            int filled = 0;
            int total = 0;

            List<Thing> connectedFacilities = __instance.ConnectedFacilities;
            if (connectedFacilities != null)
            {
                foreach (Thing thing in connectedFacilities)
                {
                    CompGenepackContainer comp = thing?.TryGetComp<CompGenepackContainer>();
                    if (comp != null && comp.ContainedGenepacks != null)
                    {
                        filled += comp.ContainedGenepacks.Count;
                        total += comp.Props.maxCapacity;
                    }
                }
            }

            __result += "\n" + "RGA_Inspect_FilledSlots".Translate(filled, total);
        }
    }
}
