using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Patches
{
    [HarmonyPatch(typeof(GeneUtility), nameof(GeneUtility.SortGenepacks))]
    public static class PatchSortGenepacksOverride
    {
        [HarmonyPrefix]
        public static bool Prefix(List<Genepack> genepacks)
        {
            GeneAssistantSettings settings = RandomsGeneAssistantMod.Settings;
            if (settings == null || !settings.overrideSorting || genepacks == null)
            {
                return true;
            }

            List<GeneDef> order = GeneUtility.GenesInOrder;
            if (settings.singlesFirst)
            {
                genepacks.SortBy(
                    x => x?.GeneSet?.GenesListForReading?.Count == 1 ? 0 : 1,
                    x => order.IndexOf(OrderAndGetFirst(order, x?.GeneSet?.GenesListForReading)));
            }
            else
            {
                genepacks.SortBy(x => order.IndexOf(OrderAndGetFirst(order, x?.GeneSet?.GenesListForReading)));
            }

            return false;
        }

        private static GeneDef OrderAndGetFirst(List<GeneDef> order, List<GeneDef> set)
        {
            if (set == null || set.Count == 0)
            {
                return null;
            }

            List<GeneDef> localSet = new List<GeneDef>(set);
            localSet.SortBy(x => -x.biostatCpx, x => -Mathf.Abs(x.biostatMet), x => order.IndexOf(x));
            return localSet[0];
        }
    }
}
