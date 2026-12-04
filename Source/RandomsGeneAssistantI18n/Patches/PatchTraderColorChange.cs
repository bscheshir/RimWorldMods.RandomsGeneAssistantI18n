using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace RandomsGeneAssistantI18n.Patches
{
    [HarmonyPatch(typeof(TradeUI), nameof(TradeUI.DrawTradeableRow))]
    public static class PatchTraderColorChange
    {
        [HarmonyPrefix]
        public static void Prefix(Rect rect, Tradeable trad, int index)
        {
            GeneBackgroundRenderer.DrawTradableGenepackBackground(rect, trad);
        }
    }
}
