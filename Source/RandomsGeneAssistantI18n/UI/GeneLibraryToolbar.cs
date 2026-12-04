using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.UI
{
    public static class GeneLibraryToolbar
    {
        public enum GeneVisibilityMode
        {
            ShowAll = 0,
            HideFullyAcquired = 1,
            HideFullyAndPartiallyAcquired = 2,
            HideIgnored = 3,
            HideFullyAcquiredAndIgnored = 4,
            HideAllAcquiredAndIgnored = 5
        }

        private const int BottomButtonsCount = 5;

        public static GeneVisibilityMode VisibilityMode = GeneVisibilityMode.ShowAll;

        public static bool Draw(Rect inRect, Vector2 buttonSize)
        {
            float buttonWidth = buttonSize.x;
            float buttonHeight = buttonSize.y;
            float separator = (inRect.width - buttonWidth * BottomButtonsCount) / (BottomButtonsCount - 1);
            float buttonY = inRect.yMax;
            bool shouldClose = false;

            if (Widgets.ButtonText(
                new Rect(inRect.xMin, buttonY, buttonWidth, buttonHeight),
                "RGA_Library_Btn_Cancel".Translate()))
            {
                RandomsGeneAssistantMod.Settings.RevertGeneIgnore();
                shouldClose = true;
            }

            if (Widgets.ButtonText(
                new Rect(inRect.xMin + (buttonWidth + separator) * 1f, buttonY, buttonWidth, buttonHeight),
                "RGA_Library_Btn_Ignore".Translate()))
            {
                OpenCategoryFilterMenu(true);
            }

            if (Widgets.ButtonText(
                new Rect(inRect.xMin + (buttonWidth + separator) * 2f, buttonY, buttonWidth, buttonHeight),
                "RGA_Library_Btn_Allow".Translate()))
            {
                OpenCategoryFilterMenu(false);
            }

            if (Widgets.ButtonText(
                new Rect(inRect.xMin + (buttonWidth + separator) * 3f, buttonY, buttonWidth, buttonHeight),
                "RGA_Library_Btn_Visibility".Translate()))
            {
                OpenVisibilityMenu();
            }

            if (Widgets.ButtonText(
                new Rect(inRect.xMin + (buttonWidth + separator) * 4f, buttonY, buttonWidth, buttonHeight),
                "RGA_Library_Btn_SaveAndClose".Translate()))
            {
                RandomsGeneAssistantMod.Settings.CommitGeneIgnore();
                shouldClose = true;
            }

            return shouldClose;
        }

        private static void OpenCategoryFilterMenu(bool ignore)
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>
            {
                new FloatMenuOption(
                    "RGA_Library_Filter_Cosmetic".Translate(),
                    () => ApplyCategoryIgnore(GeneCategoryFilter.Cosmetic, ignore)),
                new FloatMenuOption(
                    "RGA_Library_Filter_Positive".Translate(),
                    () => ApplyCategoryIgnore(GeneCategoryFilter.Positive, ignore)),
                new FloatMenuOption(
                    "RGA_Library_Filter_Negative".Translate(),
                    () => ApplyCategoryIgnore(GeneCategoryFilter.Negative, ignore)),
                new FloatMenuOption(
                    "RGA_Library_Filter_Archite".Translate(),
                    () => ApplyCategoryIgnore(GeneCategoryFilter.Archite, ignore)),
                new FloatMenuOption(
                    "RGA_Library_Filter_All".Translate(),
                    () => ApplyCategoryIgnore(GeneCategoryFilter.All, ignore))
            };

            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static void OpenVisibilityMenu()
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>
            {
                new FloatMenuOption(
                    "RGA_Library_Vis_ShowAll".Translate(),
                    () => VisibilityMode = GeneVisibilityMode.ShowAll),
                new FloatMenuOption(
                    "RGA_Library_Vis_HideAcquired".Translate(),
                    () => VisibilityMode = GeneVisibilityMode.HideFullyAcquired),
                new FloatMenuOption(
                    "RGA_Library_Vis_HideAcquiredAndPartial".Translate(),
                    () => VisibilityMode = GeneVisibilityMode.HideFullyAndPartiallyAcquired),
                new FloatMenuOption(
                    "RGA_Library_Vis_HideIgnored".Translate(),
                    () => VisibilityMode = GeneVisibilityMode.HideIgnored),
                new FloatMenuOption(
                    "RGA_Library_Vis_HideAcquiredAndIgnored".Translate(),
                    () => VisibilityMode = GeneVisibilityMode.HideFullyAcquiredAndIgnored),
                new FloatMenuOption(
                    "RGA_Library_Vis_HideAll".Translate(),
                    () => VisibilityMode = GeneVisibilityMode.HideAllAcquiredAndIgnored)
            };

            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static void ApplyCategoryIgnore(GeneCategoryFilter filter, bool ignore)
        {
            List<GeneDef> matching = GeneQueryUtility.GetGenesByCategory(filter);
            if (ignore)
            {
                RandomsGeneAssistantMod.Settings.AddToGeneIgnore(matching);
            }
            else
            {
                RandomsGeneAssistantMod.Settings.RemoveFromGeneIgnore(new HashSet<GeneDef>(matching));
            }
        }
    }
}
