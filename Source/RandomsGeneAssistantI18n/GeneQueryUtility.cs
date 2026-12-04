using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RandomsGeneAssistantI18n
{
    public enum GeneAcquisitionState
    {
        Ignored = -1,
        Missing = 0,
        InMixedPack = 1,
        Standalone = 2
    }

    public enum GeneCategoryFilter
    {
        Cosmetic,
        Positive,
        Negative,
        Archite,
        All
    }

    public static class GeneQueryUtility
    {
        public static bool IsCosmeticGene(GeneDef gene)
        {
            return gene != null && gene.biostatCpx == 0 && gene.biostatMet == 0 && gene.biostatArc == 0;
        }

        public static List<GeneDef> GetGenesByCategory(GeneCategoryFilter filter)
        {
            List<GeneDef> result = new List<GeneDef>();
            foreach (GeneDef gene in GeneUtility.GenesInOrder)
            {
                if (gene == null)
                {
                    continue;
                }

                bool matches = filter switch
                {
                    GeneCategoryFilter.Cosmetic => IsCosmeticGene(gene),
                    GeneCategoryFilter.Positive => gene.biostatMet < 0,
                    GeneCategoryFilter.Negative => gene.biostatMet > 0,
                    GeneCategoryFilter.Archite => gene.biostatArc > 0,
                    GeneCategoryFilter.All => true,
                    _ => false
                };

                if (matches)
                {
                    result.Add(gene);
                }
            }

            return result;
        }

        public static void PopulateGeneStatesFromPacks(
            IEnumerable<Genepack> packs,
            Dictionary<GeneDef, GeneAcquisitionState> states)
        {
            if (packs == null || states == null)
            {
                return;
            }

            foreach (Genepack gp in packs)
            {
                List<GeneDef> genes = gp?.GeneSet?.GenesListForReading;
                if (genes == null || genes.Count == 0)
                {
                    continue;
                }

                GeneAcquisitionState packState = genes.Count == 1
                    ? GeneAcquisitionState.Standalone
                    : GeneAcquisitionState.InMixedPack;

                foreach (GeneDef g in genes)
                {
                    if (g == null)
                    {
                        continue;
                    }

                    if (!states.TryGetValue(g, out GeneAcquisitionState existing) || packState > existing)
                    {
                        states[g] = packState;
                    }
                }
            }
        }

        public static GeneAcquisitionState EvaluateGeneState(GeneDef gene, List<Thing> banks)
        {
            if (gene == null)
            {
                return GeneAcquisitionState.Missing;
            }

            GeneAssistantSettings settings = RandomsGeneAssistantMod.Settings;
            if (settings != null && settings.IgnoredGenes.Contains(gene))
            {
                return GeneAcquisitionState.Ignored;
            }

            GeneAcquisitionState bestState = GeneAcquisitionState.Missing;

            foreach (Thing bank in banks)
            {
                CompGenepackContainer comp = bank?.TryGetComp<CompGenepackContainer>();
                if (comp?.ContainedGenepacks == null)
                {
                    continue;
                }

                foreach (Genepack gp in comp.ContainedGenepacks)
                {
                    List<GeneDef> genes = gp?.GeneSet?.GenesListForReading;
                    if (genes == null || !genes.Contains(gene))
                    {
                        continue;
                    }

                    if (genes.Count == 1)
                    {
                        return GeneAcquisitionState.Standalone;
                    }

                    bestState = GeneAcquisitionState.InMixedPack;
                }
            }

            return bestState;
        }
    }
}
