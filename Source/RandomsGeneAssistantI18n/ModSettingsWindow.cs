using System;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n
{
    public static class ModSettingsWindow
    {
        public static void Draw(Rect inRect, GeneAssistantSettings settings)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.CheckboxLabeled(
                "RGA_Setting_OverrideSorting".Translate(),
                ref settings.overrideSorting,
                "RGA_Setting_OverrideSorting_Desc".Translate());

            listing.CheckboxLabeled(
                "RGA_Setting_SinglesFirst".Translate(),
                ref settings.singlesFirst,
                "RGA_Setting_SinglesFirst_Desc".Translate());

            int saturationPercent = (int)Math.Round(settings.backgroundSaturation * 100f);
            listing.Label("RGA_Setting_BackgroundSaturation".Translate(saturationPercent));
            settings.backgroundSaturation = listing.Slider(settings.backgroundSaturation, 0f, 1f);

            listing.CheckboxLabeled(
                "RGA_Setting_AlternateColors".Translate(),
                ref settings.overrideColors,
                "RGA_Setting_AlternateColors_Desc".Translate());

            listing.CheckboxLabeled(
                "RGA_Setting_SellFromGeneBanks".Translate(),
                ref settings.sellFromGeneBanks,
                "RGA_Setting_SellFromGeneBanks_Desc".Translate());

            listing.End();
        }
    }
}
