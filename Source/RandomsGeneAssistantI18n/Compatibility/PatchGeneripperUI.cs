using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class PatchGeneripperUI
    {
        private const string ModPackageId = "danielwedemeyer.generipper";

        public static void HandlePatch(Harmony harmony)
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == ModPackageId))
            {
                return;
            }

            MethodBase target = TargetMethod();
            if (target == null)
            {
                Log.Warning("RGA_Log_GeneripperMethodNotFound".Translate());
                return;
            }

            harmony.Patch(
                target,
                new HarmonyMethod(typeof(PatchGeneripperUI), nameof(Prefix)));
        }

        public static MethodBase TargetMethod()
        {
            Type selectGeneType = AccessTools.TypeByName("Dialog_SelectGene");
            return selectGeneType == null ? null : AccessTools.Method(selectGeneType, "DrawGeneBasics");
        }

        [HarmonyPrefix]
        public static void Prefix(GeneDef gene, Rect geneRect, GeneType geneType, ref bool doBackground, bool overridden)
        {
            if (GeneBackgroundRenderer.TryDrawGeneDefBackground(gene, geneRect))
            {
                doBackground = false;
            }
        }
    }
}
