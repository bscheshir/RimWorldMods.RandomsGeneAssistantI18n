using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class PatchNiceBillTab
    {
        private const string ModPackageId = "andromeda.nicebilltab";
        private const float DefaultRecipesHeightOffset = 8f;

        private static FieldInfo recipeHolderRecipeField;
        private static FieldInfo recipesHeightOffsetField;

        public static void HandlePatch(Harmony harmony)
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == ModPackageId))
            {
                return;
            }

            GeneRecipeBillSupport.EnsurePatched(harmony);

            Type drawerType = AccessTools.TypeByName("NiceBillTab.TabBillsDrawer");
            Type holderType = AccessTools.TypeByName("NiceBillTab.RecipeHolder");
            if (drawerType == null || holderType == null)
            {
                Log.Warning("RGA_Log_NiceBillTabMethodNotFound".Translate());
                return;
            }

            recipeHolderRecipeField = AccessTools.Field(holderType, "recipe");
            recipesHeightOffsetField = AccessTools.Field(drawerType, "RecipesHeightOffset");

            MethodInfo drawRecipePreview = AccessTools.Method(drawerType, "DrawRecipePreview");
            MethodInfo drawRecipeCompact = AccessTools.Method(drawerType, "DrawRecipePreviewCompact");
            MethodInfo drawBillPreview = AccessTools.Method(drawerType, "DrawBillPreview");

            if (drawRecipePreview == null && drawRecipeCompact == null && drawBillPreview == null)
            {
                Log.Warning("RGA_Log_NiceBillTabMethodNotFound".Translate());
                return;
            }

            if (drawRecipePreview != null)
            {
                harmony.Patch(
                    drawRecipePreview,
                    postfix: new HarmonyMethod(typeof(PatchNiceBillTab), nameof(DrawRecipePreview_Postfix)));
            }

            if (drawRecipeCompact != null)
            {
                harmony.Patch(
                    drawRecipeCompact,
                    postfix: new HarmonyMethod(typeof(PatchNiceBillTab), nameof(DrawRecipePreviewCompact_Postfix)));
            }

            if (drawBillPreview != null)
            {
                harmony.Patch(
                    drawBillPreview,
                    postfix: new HarmonyMethod(typeof(PatchNiceBillTab), nameof(DrawBillPreview_Postfix)));
            }
        }

        public static void DrawRecipePreview_Postfix(Rect recipePreviewRect, object data, float __result)
        {
            if (data == null || recipeHolderRecipeField == null)
            {
                return;
            }

            if (recipeHolderRecipeField.GetValue(data) is RecipeDef recipe &&
                GeneRecipeBillSupport.TryGetGeneForRecipe(recipe, out GeneDef gene))
            {
                float offset = recipesHeightOffsetField != null ? (float)recipesHeightOffsetField.GetValue(null) : DefaultRecipesHeightOffset;
                Rect cardRect = new Rect(recipePreviewRect.x + 6f, recipePreviewRect.y + 6f, recipePreviewRect.width - 12f, __result - offset - 6f);
                GeneBackgroundRenderer.DrawGeneOverlayRect(gene, cardRect);
            }
        }

        public static void DrawRecipePreviewCompact_Postfix(Rect recipePreviewRect, object data, float __result)
        {
            if (data == null || recipeHolderRecipeField == null)
            {
                return;
            }

            if (recipeHolderRecipeField.GetValue(data) is RecipeDef recipe &&
                GeneRecipeBillSupport.TryGetGeneForRecipe(recipe, out GeneDef gene))
            {
                Rect cardRect = new Rect(recipePreviewRect.x + 4f, recipePreviewRect.y + 4f, recipePreviewRect.width - 8f, __result - 6f);
                GeneBackgroundRenderer.DrawGeneOverlayRect(gene, cardRect);
            }
        }

        public static void DrawBillPreview_Postfix(Rect recipePreviewRect, Bill bill, float __result)
        {
            if (bill?.recipe != null && GeneRecipeBillSupport.TryGetGeneForRecipe(bill.recipe, out GeneDef gene))
            {
                float offset = recipesHeightOffsetField != null ? (float)recipesHeightOffsetField.GetValue(null) : DefaultRecipesHeightOffset;
                Rect cardRect = new Rect(recipePreviewRect.x + 6f, recipePreviewRect.y + 6f, recipePreviewRect.width - 12f, __result - offset - 6f);
                GeneBackgroundRenderer.DrawGeneOverlayRect(gene, cardRect);
            }
        }
    }
}
