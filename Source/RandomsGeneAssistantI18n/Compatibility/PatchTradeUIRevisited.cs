using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Compatibility
{
    public static class PatchTradeUIRevisited
    {
        private const string ModPackageId = "hobtook.tradeui";

        public static void HandlePatch(Harmony harmony)
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == ModPackageId))
            {
                return;
            }

            MethodBase target = TargetMethod();
            if (target == null)
            {
                Log.Warning("RGA_Log_TradeUIMethodNotFound".Translate());
                return;
            }

            harmony.Patch(
                target,
                new HarmonyMethod(typeof(PatchTradeUIRevisited), nameof(Prefix)));
        }

        public static MethodBase TargetMethod()
        {
            Type tradeUiType = AccessTools.TypeByName("Harmony_DialogTrade_FillMainRect");
            return tradeUiType == null ? null : AccessTools.Method(tradeUiType, "MyDrawTradableRow");
        }

        [HarmonyPrefix]
        public static void Prefix(Rect mainRect, Tradeable trad, int index, bool isOurs)
        {
            GeneBackgroundRenderer.DrawTradableGenepackBackground(mainRect, trad);
        }
    }
}
