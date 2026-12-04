using HarmonyLib;
using RandomsGeneAssistantI18n.Compatibility;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n
{
    public sealed class RandomsGeneAssistantMod : Mod
    {
        public static GeneAssistantSettings Settings { get; private set; }

        public RandomsGeneAssistantMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<GeneAssistantSettings>();
            Settings.EnsureInitialized();

            Harmony harmony = new Harmony("BSCheshir.RandomsGeneAssistantI18n");
            harmony.PatchAll();

            PatchTradeUIRevisited.HandlePatch(harmony);
            PatchGeneripperUI.HandlePatch(harmony);
            PatchCharacterEditor.HandlePatch(harmony);
            PatchGeneFabrication.HandlePatch(harmony);
            PatchDubsMintMenus.HandlePatch(harmony);
            PatchNiceBillTab.HandlePatch(harmony);
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            ModSettingsWindow.Draw(inRect, Settings);
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "RGA_SettingsCategory".Translate();
        }
    }
}
