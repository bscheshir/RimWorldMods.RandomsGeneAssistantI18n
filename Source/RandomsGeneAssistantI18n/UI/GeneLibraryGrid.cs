using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.UI
{
    public static class GeneLibraryGrid
    {
        private const float CardSize = 90f;
        private const float CardGap = 6f;
        private const int ColumnsCount = 7;
        private const int GeneTooltipHash = 795135468;

        private static readonly CachedTexture GeneBackground_Archite =
            new CachedTexture("UI/Icons/Genes/GeneBackground_ArchiteGene");

        private static readonly CachedTexture GeneBackground_Xenogene =
            new CachedTexture("UI/Icons/Genes/GeneBackground_Xenogene");

        public static void RecacheGenes(
            Building_GeneAssembler parent,
            List<GeneDef> geneDefs,
            Dictionary<GeneDef, GeneAcquisitionState> geneStates)
        {
            geneDefs.Clear();
            geneStates.Clear();

            geneDefs.AddRange(GeneUtility.GenesInOrder);
            geneDefs.SortGeneDefs();

            if (parent == null)
            {
                return;
            }

            List<Genepack> packs = parent.GetGenepacks(true, true);
            GeneQueryUtility.PopulateGeneStatesFromPacks(packs, geneStates);
        }

        public static void DrawSection(
            Rect rect,
            ref float curY,
            ref float sectionHeight,
            Rect visibleRect,
            List<GeneDef> geneDefs,
            Dictionary<GeneDef, GeneAcquisitionState> geneStates)
        {
            float startY = curY;
            Rect sectionRect = new Rect(rect.x, curY, rect.width, sectionHeight);
            Widgets.DrawMenuSection(sectionRect);

            float totalCardsWidth = ColumnsCount * CardSize + (ColumnsCount - 1) * CardGap;
            float sideMargin = (rect.width - 12f - totalCardsWidth) / 2f;
            curY += sideMargin;

            int row = 0;
            int col = 0;
            bool drawn = true;

            for (int i = 0; i < geneDefs.Count; i++)
            {
                if (drawn)
                {
                    if (col >= ColumnsCount - 1)
                    {
                        col = 0;
                        row++;
                    }
                    else if (i > 0)
                    {
                        col++;
                    }
                }

                Rect cardRect = new Rect(
                    sideMargin + col * (CardSize + CardGap),
                    curY + row * (CardSize + CardGap),
                    CardSize,
                    CardSize);

                if (visibleRect.Overlaps(cardRect))
                {
                    drawn = DrawGeneCard(geneDefs[i], cardRect, geneStates);
                }
            }

            curY += (row + 1) * CardSize + row * CardGap + sideMargin;

            if (Event.current.type == EventType.Layout)
            {
                sectionHeight = curY - startY;
            }
        }

        private static bool DrawGeneCard(
            GeneDef gene,
            Rect geneRect,
            Dictionary<GeneDef, GeneAcquisitionState> geneStates)
        {
            bool drawn = DrawGeneBasics(gene, geneRect, geneStates);
            if (drawn && !Mouse.IsOver(geneRect))
            {
                return drawn;
            }

            TooltipHandler.TipRegion(
                geneRect,
                () => gene.LabelCap.Colorize(ColoredText.TipSectionTitleColor) + "\n\n" + gene.DescriptionFull,
                GeneTooltipHash);

            return drawn;
        }

        private static bool DrawGeneBasics(
            GeneDef gene,
            Rect geneRect,
            Dictionary<GeneDef, GeneAcquisitionState> geneStates)
        {
            GeneAssistantSettings settings = RandomsGeneAssistantMod.Settings;
            Color bgColor = settings.RedColor;
            int visMode = (int)GeneLibraryToolbar.VisibilityMode;

            if (settings.IgnoredGenes.Contains(gene))
            {
                if (visMode > 2)
                {
                    return false;
                }

                bgColor = settings.GrayColor;
            }
            else if (geneStates.TryGetValue(gene, out GeneAcquisitionState state))
            {
                if (state == GeneAcquisitionState.InMixedPack)
                {
                    if (visMode % 3 == 2)
                    {
                        return false;
                    }

                    bgColor = settings.YellowColor;
                }
                else if (state == GeneAcquisitionState.Standalone)
                {
                    if (visMode % 3 != 0)
                    {
                        return false;
                    }

                    bgColor = settings.GreenColor;
                }
            }

            GUI.BeginGroup(geneRect);
            Rect localRect = geneRect.AtZero();
            Widgets.DrawBoxSolid(localRect, bgColor);

            GUI.color = settings.GeneBorderColor;
            Widgets.DrawBox(localRect);
            GUI.color = Color.white;

            float iconSize = localRect.width - Text.LineHeight;
            Rect iconRect = new Rect(geneRect.width / 2f - iconSize / 2f, 0f, iconSize, iconSize);

            GUI.DrawTexture(
                iconRect,
                gene.biostatArc != 0 ? GeneBackground_Archite.Texture : GeneBackground_Xenogene.Texture);

            Widgets.DefIcon(iconRect, gene, scale: 0.9f, color: gene.IconColor);

            Text.Font = GameFont.Tiny;
            float labelHeight = Text.CalcHeight(gene.LabelCap, localRect.width);
            Rect labelRect = new Rect(0f, localRect.yMax - labelHeight, localRect.width, labelHeight);
            GUI.DrawTexture(new Rect(labelRect.x, labelRect.yMax - labelHeight, labelRect.width, labelHeight), TexUI.GrayTextBG);

            Text.Anchor = TextAnchor.LowerCenter;
            if (labelHeight < (Text.LineHeight - 2f) * 2f)
            {
                labelRect.y -= 3f;
            }

            Widgets.Label(labelRect, gene.LabelCap);
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;

            if (Widgets.ButtonInvisible(localRect))
            {
                settings.ToggleGeneIgnore(gene);
            }

            GUI.EndGroup();
            return true;
        }
    }
}
