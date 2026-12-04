using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n
{
    public sealed class GeneAssistantSettings : ModSettings
    {
        public const bool DefaultOverrideSorting = true;
        public const bool DefaultSinglesFirst = true;
        public const float DefaultBackgroundSaturation = 0.5f;
        public const bool DefaultOverrideColors = false;
        public const bool DefaultSellFromGeneBanks = false;

        public const float StandardAlpha = 0.4f;
        public const float AlternateAlpha = 0.6f;
        public const float GrayChannel = 0.2f;
        public const float GrayAlpha = 0.6f;
        public const float BorderAlpha = 0.05f;
        public const float AlternateYellowMultiplier = 0.4f;

        public bool overrideSorting = DefaultOverrideSorting;
        public bool singlesFirst = DefaultSinglesFirst;
        public float backgroundSaturation = DefaultBackgroundSaturation;
        public bool overrideColors = DefaultOverrideColors;
        public bool sellFromGeneBanks = DefaultSellFromGeneBanks;
        public HashSet<string> ignoredGeneDefNames = new HashSet<string>();

        private HashSet<GeneDef> ignoredGenesCache;

        public float Saturation => backgroundSaturation;

        public Color GreenColor => overrideColors
            ? new Color(0f, 0f, Saturation, AlternateAlpha)
            : new Color(0f, Saturation, 0f, StandardAlpha);

        public Color YellowColor => overrideColors
            ? new Color(Saturation * AlternateYellowMultiplier, Saturation * AlternateYellowMultiplier, Saturation * AlternateYellowMultiplier, AlternateAlpha)
            : new Color(Saturation, Saturation, 0f, StandardAlpha);

        public Color RedColor => overrideColors
            ? new Color(0f, Saturation, 0f, AlternateAlpha)
            : new Color(Saturation, 0f, 0f, StandardAlpha);

        public Color GrayColor => new Color(GrayChannel, GrayChannel, GrayChannel, GrayAlpha);

        public Color GeneBorderColor => new Color(1f, 1f, 1f, BorderAlpha);

        public HashSet<GeneDef> IgnoredGenes
        {
            get
            {
                if (ignoredGenesCache == null)
                {
                    RebuildGeneIgnoreCache();
                }

                return ignoredGenesCache;
            }
        }

        public void EnsureInitialized()
        {
            if (ignoredGeneDefNames == null)
            {
                ignoredGeneDefNames = new HashSet<string>();
            }
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref overrideSorting, "overrideSorting", DefaultOverrideSorting);
            Scribe_Values.Look(ref singlesFirst, "singlesFirst", DefaultSinglesFirst);
            Scribe_Values.Look(ref backgroundSaturation, "backgroundSaturation", DefaultBackgroundSaturation);
            Scribe_Values.Look(ref overrideColors, "overrideColors", DefaultOverrideColors);
            Scribe_Values.Look(ref sellFromGeneBanks, "sellFromGeneBanks", DefaultSellFromGeneBanks);
            Scribe_Collections.Look(ref ignoredGeneDefNames, "ignoredGenes", LookMode.Value);
            EnsureInitialized();
            base.ExposeData();
        }

        public bool ToggleGeneIgnore(GeneDef gene)
        {
            if (gene == null)
            {
                return false;
            }

            if (IgnoredGenes.Remove(gene))
            {
                return false;
            }

            IgnoredGenes.Add(gene);
            return true;
        }

        public void CommitGeneIgnore()
        {
            EnsureInitialized();
            ignoredGeneDefNames.Clear();

            foreach (GeneDef gene in IgnoredGenes)
            {
                if (gene != null)
                {
                    ignoredGeneDefNames.Add(gene.defName);
                }
            }

            Write();
        }

        public void RevertGeneIgnore()
        {
            RebuildGeneIgnoreCache();
        }

        public void ResetGeneIgnore()
        {
            IgnoredGenes.Clear();
        }

        public void AddToGeneIgnore(IEnumerable<GeneDef> genes)
        {
            if (genes == null)
            {
                return;
            }

            IgnoredGenes.AddRange(genes);
        }

        public void RemoveFromGeneIgnore(HashSet<GeneDef> genes)
        {
            if (genes == null)
            {
                return;
            }

            IgnoredGenes.RemoveWhere(genes.Contains);
        }

        private void RebuildGeneIgnoreCache()
        {
            EnsureInitialized();
            ignoredGenesCache = new HashSet<GeneDef>();

            foreach (GeneDef gene in GeneUtility.GenesInOrder)
            {
                if (gene != null && ignoredGeneDefNames.Contains(gene.defName))
                {
                    ignoredGenesCache.Add(gene);
                }
            }
        }
    }
}
