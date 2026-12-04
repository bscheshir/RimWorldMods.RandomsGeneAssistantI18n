using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RandomsGeneAssistantI18n
{
    public static class GenepackOperations
    {
        private static readonly MethodInfo ParentContainerGetter =
            AccessTools.PropertyGetter(typeof(Genepack), "ParentContainer");

        private static readonly FastInvokeHandler GetParentContainer =
            ParentContainerGetter != null ? HarmonyLib.MethodInvoker.GetHandler(ParentContainerGetter) : null;

        public static IEnumerable<Thing> FilterGeneBanks(IEnumerable<Thing> source)
        {
            if (source == null)
            {
                yield break;
            }

            bool allowSellFromBanks = RandomsGeneAssistantMod.Settings?.sellFromGeneBanks ?? false;
            foreach (Thing thing in source)
            {
                if (allowSellFromBanks || !(thing is Genepack genepack))
                {
                    yield return thing;
                }
                else if (GetParentContainer == null || GetParentContainer(genepack) == null)
                {
                    yield return thing;
                }
            }
        }

        public static void EjectDuplicateGenepacks(Building_GeneAssembler source)
        {
            if (source == null)
            {
                return;
            }

            List<Genepack> allPacks = source.GetGenepacks(true, true) ?? new List<Genepack>();
            List<Genepack> toEject = new List<Genepack>();
            HashSet<GeneDef> soloDefs = new HashSet<GeneDef>(RandomsGeneAssistantMod.Settings.IgnoredGenes);

            foreach (Genepack gp in allPacks)
            {
                List<GeneDef> genes = gp?.GeneSet?.GenesListForReading;
                if (genes != null && genes.Count == 1 && !soloDefs.Add(genes[0]))
                {
                    toEject.Add(gp);
                }
            }

            foreach (Genepack gp in allPacks)
            {
                List<GeneDef> genes = gp?.GeneSet?.GenesListForReading;
                if (genes != null && genes.Count > 1 && genes.All(soloDefs.Contains))
                {
                    toEject.Add(gp);
                }
            }

            DropGenepacks(source, toEject, "RGA_Msg_NoDuplicateGenepacks");
        }

        public static void EjectCosmeticGenepacks(Building_GeneAssembler source)
        {
            if (source == null)
            {
                return;
            }

            List<Genepack> allPacks = source.GetGenepacks(true, true) ?? new List<Genepack>();
            List<Genepack> toEject = new List<Genepack>();

            foreach (Genepack gp in allPacks)
            {
                List<GeneDef> genes = gp?.GeneSet?.GenesListForReading;
                if (genes != null && genes.Count > 0 && genes.All(GeneQueryUtility.IsCosmeticGene))
                {
                    toEject.Add(gp);
                }
            }

            DropGenepacks(source, toEject, "RGA_Msg_NoCosmeticGenepacks");
        }

        public static void EjectCombinedGenepacks(Building_GeneAssembler source)
        {
            if (source == null)
            {
                return;
            }

            List<Genepack> allPacks = source.GetGenepacks(true, true) ?? new List<Genepack>();
            List<Genepack> toEject = new List<Genepack>();

            foreach (Genepack gp in allPacks)
            {
                List<GeneDef> genes = gp?.GeneSet?.GenesListForReading;
                if (genes != null && genes.Count > 1)
                {
                    toEject.Add(gp);
                }
            }

            DropGenepacks(source, toEject, "RGA_Msg_NoCombinedGenepacks");
        }

        private static void DropGenepacks(Building_GeneAssembler source, List<Genepack> packs, string emptyMessageKey)
        {
            int droppedCount = 0;
            foreach (Genepack gp in packs)
            {
                CompGenepackContainer holder = source.GetGeneBankHoldingPack(gp);
                if (holder?.innerContainer != null && holder.innerContainer.TryDrop(gp, ThingPlaceMode.Near, out _))
                {
                    droppedCount++;
                }
            }

            if (droppedCount == 0)
            {
                Messages.Message(emptyMessageKey.Translate(), MessageTypeDefOf.NegativeEvent, false);
            }
            else
            {
                Messages.Message("RGA_Msg_EjectedGenepacks".Translate(droppedCount), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
