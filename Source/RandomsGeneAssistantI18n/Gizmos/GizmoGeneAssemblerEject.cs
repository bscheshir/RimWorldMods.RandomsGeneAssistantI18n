using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistantI18n.Gizmos
{
    [HarmonyPatch(typeof(Building_GeneAssembler), nameof(Building_GeneAssembler.GetGizmos))]
    public static class GizmoGeneAssemblerEject
    {
        private static readonly CachedTexture EjectTex = new CachedTexture("UI/Gizmos/EjectAll");

        [HarmonyPostfix]
        public static void Postfix(Building_GeneAssembler __instance, ref IEnumerable<Gizmo> __result)
        {
            if (__instance == null || __result == null)
            {
                return;
            }

            Command_Action commandEject = new Command_Action
            {
                defaultLabel = "RGA_Gizmo_EjectGenepacks_Label".Translate(),
                defaultDesc = "RGA_Gizmo_EjectGenepacks_Desc".Translate(),
                icon = EjectTex.Texture,
                action = () => OpenEjectionMenu(__instance)
            };

            List<Gizmo> gizmos = new List<Gizmo>(__result)
            {
                commandEject
            };
            __result = gizmos;
        }

        private static void OpenEjectionMenu(Building_GeneAssembler source)
        {
            List<FloatMenuOption> options = new List<FloatMenuOption>
            {
                new FloatMenuOption(
                    "RGA_Menu_EjectDuplicates".Translate(),
                    () => GenepackOperations.EjectDuplicateGenepacks(source)),
                new FloatMenuOption(
                    "RGA_Menu_EjectCosmetic".Translate(),
                    () => GenepackOperations.EjectCosmeticGenepacks(source)),
                new FloatMenuOption(
                    "RGA_Menu_EjectCombined".Translate(),
                    () => GenepackOperations.EjectCombinedGenepacks(source))
            };

            Find.WindowStack.Add(new FloatMenu(options));
        }
    }
}
