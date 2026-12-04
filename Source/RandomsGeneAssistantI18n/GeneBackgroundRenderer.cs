using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n
{
    public static class GeneBackgroundRenderer
    {
        public static bool TryGetGeneBackgroundColor(GeneDef gene, out Color color)
        {
            color = default;
            if (gene == null)
            {
                return false;
            }

            Map map = Find.CurrentMap ?? Find.AnyPlayerHomeMap;
            if (map == null || !map.IsPlayerHome)
            {
                return false;
            }

            List<Thing> banks = map.listerThings?.ThingsMatching(
                ThingRequest.ForGroup(ThingRequestGroup.GenepackHolder));
            if (banks == null || banks.Count == 0)
            {
                return false;
            }

            GeneAcquisitionState state = GeneQueryUtility.EvaluateGeneState(gene, banks);
            color = GetColorForState(state);
            return true;
        }

        public static bool TryDrawGeneDefBackground(GeneDef gene, Rect geneRect)
        {
            if (!TryGetGeneBackgroundColor(gene, out Color color))
            {
                return false;
            }

            GUI.BeginGroup(geneRect);
            Rect localRect = geneRect.AtZero();
            Widgets.DrawBoxSolid(localRect, color);
            GUI.color = RandomsGeneAssistantMod.Settings.GeneBorderColor;
            Widgets.DrawBox(localRect);
            GUI.color = Color.white;
            GUI.EndGroup();

            return true;
        }

        public static void DrawGeneOverlayRect(GeneDef gene, Rect rect, bool drawBorder = false)
        {
            if (!TryGetGeneBackgroundColor(gene, out Color color))
            {
                return;
            }

            Widgets.DrawBoxSolid(rect, color);
            if (drawBorder)
            {
                GUI.color = RandomsGeneAssistantMod.Settings.GeneBorderColor;
                Widgets.DrawBox(rect);
                GUI.color = Color.white;
            }
        }

        public static void DrawTradableGenepackBackground(Rect rect, Tradeable trad)
        {
            if (trad == null || trad.ThingDef != ThingDefOf.Genepack)
            {
                return;
            }

            Map map = Find.CurrentMap ?? Find.AnyPlayerHomeMap;
            if (map == null || !map.IsPlayerHome || !(trad.AnyThing is Genepack genepack))
            {
                return;
            }

            List<GeneDef> tradeGenes = genepack.GeneSet?.GenesListForReading;
            if (tradeGenes == null || tradeGenes.Count == 0)
            {
                return;
            }

            List<Thing> banks = map.listerThings?.ThingsMatching(
                ThingRequest.ForGroup(ThingRequestGroup.GenepackHolder));
            if (banks == null || banks.Count == 0)
            {
                return;
            }

            GeneAssistantSettings settings = RandomsGeneAssistantMod.Settings;
            Dictionary<GeneDef, GeneAcquisitionState> tracking = new Dictionary<GeneDef, GeneAcquisitionState>();
            foreach (GeneDef gd in tradeGenes)
            {
                if (gd != null)
                {
                    tracking[gd] = settings != null && settings.IgnoredGenes.Contains(gd)
                        ? GeneAcquisitionState.Standalone
                        : GeneAcquisitionState.Missing;
                }
            }

            if (tracking.Count == 0)
            {
                return;
            }

            GeneAcquisitionState minState = EvaluateTradablePackState(tracking, banks);
            Widgets.DrawBoxSolid(rect, GetColorForState(minState));
            GUI.color = Color.white;
        }

        private static GeneAcquisitionState EvaluateTradablePackState(
            Dictionary<GeneDef, GeneAcquisitionState> tracking,
            List<Thing> banks)
        {
            GeneAcquisitionState minState = tracking.Values.Min();
            if (minState == GeneAcquisitionState.Standalone)
            {
                return minState;
            }

            foreach (Thing bank in banks)
            {
                CompGenepackContainer comp = bank?.TryGetComp<CompGenepackContainer>();
                if (comp?.ContainedGenepacks == null)
                {
                    continue;
                }

                foreach (Genepack gp in comp.ContainedGenepacks)
                {
                    List<GeneDef> packGenes = gp?.GeneSet?.GenesListForReading;
                    if (packGenes == null || packGenes.Count == 0)
                    {
                        continue;
                    }

                    if (packGenes.TrueForAll(tracking.ContainsKey))
                    {
                        foreach (GeneDef g in packGenes)
                        {
                            tracking[g] = GeneAcquisitionState.Standalone;
                        }
                    }
                    else
                    {
                        foreach (GeneDef g in packGenes)
                        {
                            if (tracking.TryGetValue(g, out GeneAcquisitionState current) && current == GeneAcquisitionState.Missing)
                            {
                                tracking[g] = GeneAcquisitionState.InMixedPack;
                            }
                        }
                    }

                    minState = tracking.Values.Min();
                    if (minState == GeneAcquisitionState.Standalone)
                    {
                        return minState;
                    }
                }
            }

            return minState;
        }

        private static Color GetColorForState(GeneAcquisitionState state)
        {
            GeneAssistantSettings settings = RandomsGeneAssistantMod.Settings;
            return state switch
            {
                GeneAcquisitionState.Standalone => settings.GreenColor,
                GeneAcquisitionState.InMixedPack => settings.YellowColor,
                GeneAcquisitionState.Ignored => settings.GrayColor,
                _ => settings.RedColor
            };
        }
    }
}
