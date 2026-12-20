using HarmonyLib;
using ColonistBarExtended.Options;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistBarExtended.Patches
{
    // Lets every enabled option draw on each colonist portrait, after vanilla drawing.
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawColonist")]
    public static class DrawColonistPatch
    {
        public static void Postfix(Rect rect, Pawn colonist)
        {
            foreach (IPawnBarOption option in PawnBarOptions.All)
            {
                if (ColonistBarExtendedMod.Settings.IsEnabled(option)) option.DrawOnColonist(rect, colonist);
            }
        }
    }
}
