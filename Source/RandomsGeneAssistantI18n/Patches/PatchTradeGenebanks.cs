using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RandomsGeneAssistantI18n.Patches
{
    [HarmonyPatch]
    public static class PatchTradeGenebanks
    {
        [HarmonyPatch(typeof(Pawn_TraderTracker), nameof(Pawn_TraderTracker.ColonyThingsWillingToBuy))]
        [HarmonyPostfix]
        public static IEnumerable<Thing> ColonyThingsWillingToBuy_Postfix(IEnumerable<Thing> __result)
        {
            return GenepackOperations.FilterGeneBanks(__result);
        }

        [HarmonyPatch(typeof(TradeUtility), nameof(TradeUtility.AllLaunchableThingsForTrade))]
        [HarmonyPostfix]
        public static IEnumerable<Thing> AllLaunchableThingsForTrade_Postfix(IEnumerable<Thing> __result)
        {
            return GenepackOperations.FilterGeneBanks(__result);
        }
    }
}
