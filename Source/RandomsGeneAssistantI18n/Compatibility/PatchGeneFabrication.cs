using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class PatchGeneFabrication
    {
        private const string ModPackageId = "amch.eragon.hcgenefabrication";
        private const float GenePickerCardWidth = 168f;
        private const float GenePickerCardHeight = 87f;

        private static bool inGenePickerDraw;
        private static GeneDef currentPickerGene;

        public static void HandlePatch(Harmony harmony)
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == ModPackageId))
            {
                return;
            }

            GeneRecipeBillSupport.EnsurePatched(harmony);

            MethodBase target = TargetMethod();
            if (target == null)
            {
                Log.Warning("RGA_Log_GeneFabricationMethodNotFound".Translate());
                return;
            }

            harmony.Patch(
                target,
                prefix: new HarmonyMethod(typeof(PatchGeneFabrication), nameof(DrawGenes_Prefix)),
                postfix: new HarmonyMethod(typeof(PatchGeneFabrication), nameof(DrawGenes_Postfix)));

            MethodInfo drawGeneDefMethod = AccessTools.Method(typeof(GeneUIUtility), nameof(GeneUIUtility.DrawGeneDef));
            if (drawGeneDefMethod != null)
            {
                harmony.Patch(
                    drawGeneDefMethod,
                    prefix: new HarmonyMethod(typeof(PatchGeneFabrication), nameof(DrawGeneDef_Prefix)));
            }

            MethodInfo drawBiostatsMethod = AccessTools.Method(typeof(GeneUIUtility), nameof(GeneUIUtility.DrawBiostats));
            if (drawBiostatsMethod != null)
            {
                harmony.Patch(
                    drawBiostatsMethod,
                    postfix: new HarmonyMethod(typeof(PatchGeneFabrication), nameof(DrawBiostats_Postfix)));
            }
        }

        public static MethodBase TargetMethod()
        {
            Type genePickerType = AccessTools.TypeByName("GeneFabrication.UI.GenePicker");
            return genePickerType == null ? null : AccessTools.Method(genePickerType, "DrawGenes");
        }

        public static void DrawGenes_Prefix()
        {
            inGenePickerDraw = true;
            currentPickerGene = null;
        }

        public static void DrawGenes_Postfix()
        {
            inGenePickerDraw = false;
            currentPickerGene = null;
        }

        public static void DrawBiostats_Postfix(float curX, float curY)
        {
            if (!inGenePickerDraw || currentPickerGene == null)
            {
                return;
            }

            float cardX = Mathf.Floor(curX / 186f) * 186f;
            Rect fullCardRect = new Rect(cardX, curY, GenePickerCardWidth, GenePickerCardHeight);
            GeneBackgroundRenderer.DrawGeneOverlayRect(currentPickerGene, fullCardRect);
        }

        public static void DrawGeneDef_Prefix(GeneDef gene, Rect geneRect)
        {
            if (!inGenePickerDraw || gene == null)
            {
                return;
            }

            currentPickerGene = gene;
            float cardX = Mathf.Floor(geneRect.x / 186f) * 186f;
            Rect fullCardRect = new Rect(cardX, geneRect.y, GenePickerCardWidth, GenePickerCardHeight);
            GeneBackgroundRenderer.DrawGeneOverlayRect(gene, fullCardRect);
        }
    }
}
