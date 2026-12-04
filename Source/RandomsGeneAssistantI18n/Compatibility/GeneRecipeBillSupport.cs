using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class GeneRecipeBillSupport
    {
        private const string MakeGenepackPrefix = "Make_Genepack_";
        private const float BillMarkerSize = 14f;
        private const float BillMarkerGap = 4f;
        private const float BillFallbackOffsetX = 28f;
        private const float BillFallbackOffsetY = 5f;

        private static readonly Dictionary<RecipeDef, GeneDef> GeneByRecipe = new Dictionary<RecipeDef, GeneDef>();
        private static readonly Dictionary<string, GeneDef> GeneByRecipeLabel = new Dictionary<string, GeneDef>();

        private static bool isPatched;
        private static bool cacheInitialized;
        private static Bill activeGeneBill;
        private static GeneDef activeGeneBillDef;

        public static void EnsurePatched(Harmony harmony)
        {
            if (isPatched || harmony == null)
            {
                return;
            }

            isPatched = true;

            MethodInfo floatMenuDoGui = AccessTools.Method(typeof(FloatMenuOption), nameof(FloatMenuOption.DoGUI));
            if (floatMenuDoGui != null)
            {
                harmony.Patch(
                    floatMenuDoGui,
                    postfix: new HarmonyMethod(typeof(GeneRecipeBillSupport), nameof(FloatMenuOption_DoGUI_Postfix)));
            }

            MethodInfo billDoInterface = AccessTools.Method(typeof(Bill), nameof(Bill.DoInterface));
            if (billDoInterface != null)
            {
                harmony.Patch(
                    billDoInterface,
                    prefix: new HarmonyMethod(typeof(GeneRecipeBillSupport), nameof(Bill_DoInterface_Prefix)),
                    postfix: new HarmonyMethod(typeof(GeneRecipeBillSupport), nameof(Bill_DoInterface_Postfix)));
            }

            MethodInfo widgetsLabel = AccessTools.Method(typeof(Widgets), nameof(Widgets.Label), new[] { typeof(Rect), typeof(TaggedString) });
            if (widgetsLabel != null)
            {
                harmony.Patch(
                    widgetsLabel,
                    prefix: new HarmonyMethod(typeof(GeneRecipeBillSupport), nameof(Widgets_Label_TaggedString_Prefix)));
            }
        }

        public static bool TryGetGeneForRecipe(RecipeDef recipe, out GeneDef gene)
        {
            gene = null;
            if (recipe == null)
            {
                return false;
            }

            EnsureCacheInitialized();
            return GeneByRecipe.TryGetValue(recipe, out gene);
        }

        private static void EnsureCacheInitialized()
        {
            if (cacheInitialized)
            {
                return;
            }

            cacheInitialized = true;
            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (recipe == null)
                {
                    continue;
                }

                GeneDef gene = ResolveGeneForRecipe(recipe);
                if (gene != null)
                {
                    GeneByRecipe[recipe] = gene;
                    string labelCap = recipe.LabelCap.ToString();
                    if (!string.IsNullOrEmpty(labelCap) && !GeneByRecipeLabel.ContainsKey(labelCap))
                    {
                        GeneByRecipeLabel[labelCap] = gene;
                    }
                }
            }
        }

        private static GeneDef ResolveGeneForRecipe(RecipeDef recipe)
        {
            if (recipe.modExtensions != null)
            {
                foreach (DefModExtension ext in recipe.modExtensions)
                {
                    if (ext != null && ext.GetType().Name == "RecipeGene")
                    {
                        FieldInfo geneField = AccessTools.Field(ext.GetType(), "gene");
                        if (geneField?.GetValue(ext) is GeneDef extGene)
                        {
                            return extGene;
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(recipe.defName) && recipe.defName.StartsWith(MakeGenepackPrefix))
            {
                string geneDefName = recipe.defName.Substring(MakeGenepackPrefix.Length);
                return DefDatabase<GeneDef>.GetNamedSilentFail(geneDefName);
            }

            return null;
        }

        public static void FloatMenuOption_DoGUI_Postfix(FloatMenuOption __instance, Rect rect)
        {
            if (__instance == null || string.IsNullOrEmpty(__instance.Label))
            {
                return;
            }

            EnsureCacheInitialized();
            if (GeneByRecipeLabel.TryGetValue(__instance.Label, out GeneDef gene))
            {
                GeneBackgroundRenderer.DrawGeneOverlayRect(gene, rect);
            }
        }

        public static void Bill_DoInterface_Prefix(Bill __instance)
        {
            if (__instance?.recipe != null && TryGetGeneForRecipe(__instance.recipe, out GeneDef gene))
            {
                activeGeneBill = __instance;
                activeGeneBillDef = gene;
            }
        }

        public static void Widgets_Label_TaggedString_Prefix(ref Rect rect, TaggedString label)
        {
            if (activeGeneBill == null || activeGeneBillDef == null || label.NullOrEmpty())
            {
                return;
            }

            if (label.RawText == activeGeneBill.LabelCap)
            {
                Rect markerRect = new Rect(rect.x, rect.y + 3f, BillMarkerSize, BillMarkerSize);
                GeneBackgroundRenderer.DrawGeneOverlayRect(activeGeneBillDef, markerRect, drawBorder: true);

                rect.xMin += BillMarkerSize + BillMarkerGap;
                activeGeneBill = null;
                activeGeneBillDef = null;
            }
        }

        public static void Bill_DoInterface_Postfix(float x, float y)
        {
            if (activeGeneBillDef != null)
            {
                Rect markerRect = new Rect(x + BillFallbackOffsetX, y + BillFallbackOffsetY, BillMarkerSize, BillMarkerSize);
                GeneBackgroundRenderer.DrawGeneOverlayRect(activeGeneBillDef, markerRect, drawBorder: true);
            }

            activeGeneBill = null;
            activeGeneBillDef = null;
        }
    }
}
