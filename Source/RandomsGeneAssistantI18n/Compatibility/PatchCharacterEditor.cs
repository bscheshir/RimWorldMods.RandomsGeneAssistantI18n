using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class PatchCharacterEditor
    {
        private const string ModPackageId = "void.charactereditor";

        public static void HandlePatch(Harmony harmony)
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == ModPackageId))
            {
                return;
            }

            MethodBase target = TargetMethod();
            if (target == null)
            {
                Log.Warning("RGA_Log_CharacterEditorMethodNotFound".Translate());
                return;
            }

            harmony.Patch(
                target,
                new HarmonyMethod(typeof(PatchCharacterEditor), nameof(Prefix)));
        }

        public static MethodBase TargetMethod()
        {
            Type raceToolType = AccessTools.TypeByName("RaceTool");
            return raceToolType == null ? null : AccessTools.Method(raceToolType, "CanHaveChangedBodySize");
        }

        [HarmonyPrefix]
        public static bool Prefix(ref bool __result, Pawn p)
        {
            __result = p != null && p.RaceProps.Humanlike && (p.DevelopmentalStage > DevelopmentalStage.Child);
            return false;
        }
    }
}
