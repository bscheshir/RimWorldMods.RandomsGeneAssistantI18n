using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class PatchDubsMintMenus
    {
        private const string ModPackageId = "dubwise.dubsmintmenus";

        private static FieldInfo listerField;
        private static RecipeDef activeMintRecipe;
        private static GeneDef activeMintGene;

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
                Log.Warning("RGA_Log_DubsMintMenusMethodNotFound".Translate());
                return;
            }

            harmony.Patch(
                target,
                prefix: new HarmonyMethod(typeof(PatchDubsMintMenus), nameof(DoRow_Prefix)),
                postfix: new HarmonyMethod(typeof(PatchDubsMintMenus), nameof(DoRow_Postfix)));

            MethodInfo widgetsLabel = AccessTools.Method(typeof(Widgets), nameof(Widgets.Label), new[] { typeof(Rect), typeof(string) });
            if (widgetsLabel != null)
            {
                harmony.Patch(
                    widgetsLabel,
                    prefix: new HarmonyMethod(typeof(PatchDubsMintMenus), nameof(Widgets_Label_Prefix)));
            }
        }

        public static MethodBase TargetMethod()
        {
            Type patchType = AccessTools.TypeByName("DubsMintMenus.Patch_BillStack_DoListing");
            if (patchType == null)
            {
                return null;
            }

            listerField = AccessTools.Field(patchType, "lister");
            return AccessTools.Method(patchType, "DoRow");
        }

        public static void DoRow_Prefix(RecipeDef recipe)
        {
            if (GeneRecipeBillSupport.TryGetGeneForRecipe(recipe, out GeneDef gene))
            {
                activeMintRecipe = recipe;
                activeMintGene = gene;
            }
        }

        public static void DoRow_Postfix()
        {
            activeMintRecipe = null;
            activeMintGene = null;
        }

        public static void Widgets_Label_Prefix(Rect rect, string label)
        {
            if (activeMintRecipe == null || activeMintGene == null || string.IsNullOrEmpty(label))
            {
                return;
            }

            if (label == activeMintRecipe.LabelCap)
            {
                float rowWidth = (listerField?.GetValue(null) as Listing_Standard)?.ColumnWidth ?? (rect.xMax + 1f);
                Rect fullRowRect = new Rect(0f, rect.y - 1f, rowWidth, rect.height + 2f);
                GeneBackgroundRenderer.DrawGeneOverlayRect(activeMintGene, fullRowRect);

                activeMintRecipe = null;
                activeMintGene = null;
            }
        }
    }
}
