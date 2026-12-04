using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Patches
{
    [HarmonyPatch(typeof(GeneUIUtility))]
    public static class PatchGeneBackgroundColor
    {
        [HarmonyPatch(nameof(GeneUIUtility.DrawGene))]
        [HarmonyPrefix]
        public static void DrawGene_Prefix(Gene gene, Rect geneRect, GeneType geneType, ref bool doBackground, bool clickable = true)
        {
            if (doBackground && gene != null && GeneBackgroundRenderer.TryDrawGeneDefBackground(gene.def, geneRect))
            {
                doBackground = false;
            }
        }

        [HarmonyPatch("DrawGeneBasics")]
        [HarmonyPrefix]
        public static void DrawGeneBasics_Prefix(Gene gene, Rect geneRect, GeneType geneType, ref bool doBackground, bool clickable, bool overridden)
        {
            if (doBackground && gene != null && GeneBackgroundRenderer.TryDrawGeneDefBackground(gene.def, geneRect))
            {
                doBackground = false;
            }
        }
    }
}
