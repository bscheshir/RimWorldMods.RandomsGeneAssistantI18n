using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.UI
{
    public sealed class Dialog_GeneLibrary : Window
    {
        private const float HeaderOffset = 34f;
        private const float WindowPadding = 10f;
        private const float ScrollbarWidth = 16f;

        private readonly List<GeneDef> geneDefs = new List<GeneDef>();
        private readonly Dictionary<GeneDef, GeneAcquisitionState> geneStates =
            new Dictionary<GeneDef, GeneAcquisitionState>();

        private readonly Building_GeneAssembler parent;
        private Vector2 scrollPosition;
        private float sectionHeight;
        private float scrollHeight;
        private bool closedViaButton;

        public Dialog_GeneLibrary(Building_GeneAssembler parent)
        {
            this.parent = parent;
        }

        public override Vector2 InitialSize => new Vector2(736f, 700f);

        public override void PostOpen()
        {
            if (!ModLister.CheckBiotech("RGA_Library_BiotechCheck".Translate()))
            {
                Close(false);
                return;
            }

            closedViaButton = false;
            base.PostOpen();
        }

        public override void PreClose()
        {
            if (!closedViaButton)
            {
                RandomsGeneAssistantMod.Settings.RevertGeneIgnore();
            }

            base.PreClose();
        }

        public override void DoWindowContents(Rect inRect)
        {
            inRect.yMax -= CloseButSize.y;

            Rect titleRect = inRect;
            titleRect.xMin += HeaderOffset;
            Text.Font = GameFont.Medium;
            Widgets.Label(titleRect, "RGA_Library_Title".Translate());
            Text.Font = GameFont.Small;
            GUI.color = Color.white;

            inRect.yMin += HeaderOffset;
            DrawGenesArea(inRect);

            if (GeneLibraryToolbar.Draw(inRect, CloseButSize))
            {
                closedViaButton = true;
                Close();
            }
        }

        private void DrawGenesArea(Rect rect)
        {
            Rect innerRect = rect.ContractedBy(WindowPadding);
            GUI.BeginGroup(innerRect);

            Rect scrollAreaRect = new Rect(0f, 0f, innerRect.width, innerRect.height - 12f);
            GeneLibraryGrid.RecacheGenes(parent, geneDefs, geneStates);

            GUI.BeginGroup(scrollAreaRect);
            Rect viewRect = new Rect(0f, 0f, scrollAreaRect.width - ScrollbarWidth, scrollHeight);
            float curY = 0f;

            Widgets.BeginScrollView(scrollAreaRect.AtZero(), ref scrollPosition, viewRect);
            Rect visibleRect = viewRect;
            visibleRect.y = scrollPosition.y;
            visibleRect.height = scrollAreaRect.height;

            GeneLibraryGrid.DrawSection(scrollAreaRect, ref curY, ref sectionHeight, visibleRect, geneDefs, geneStates);

            if (Event.current.type == EventType.Layout)
            {
                scrollHeight = curY;
            }

            Widgets.EndScrollView();
            GUI.EndGroup();
            GUI.EndGroup();
        }
    }
}
