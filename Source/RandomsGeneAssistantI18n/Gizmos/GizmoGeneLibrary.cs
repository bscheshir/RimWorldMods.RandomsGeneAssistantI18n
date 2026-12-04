using System.Collections.Generic;
using HarmonyLib;
using RandomsGeneAssistantI18n.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Gizmos
{
    [HarmonyPatch(typeof(Building_GeneAssembler), nameof(Building_GeneAssembler.GetGizmos))]
    public static class GizmoGeneLibrary
    {
        private static readonly CachedTexture ViewTex = new CachedTexture("UI/Gizmos/ViewGenes");

        [HarmonyPostfix]
        public static void Postfix(Building_GeneAssembler __instance, ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null || __result == null)
            {
                return;
            }

            Command_Action commandViewLibrary = new Command_Action
            {
                defaultLabel = "RGA_Gizmo_ViewLibrary_Label".Translate(),
                defaultDesc = "RGA_Gizmo_ViewLibrary_Desc".Translate(),
                icon = ViewTex.Texture,
                action = () => Find.WindowStack.Add(new Dialog_GeneLibrary(__instance))
            };

            List<Gizmo> gizmos = new List<Gizmo>(__result)
            {
                commandViewLibrary
            };
            __result = gizmos;
        }
    }
}
