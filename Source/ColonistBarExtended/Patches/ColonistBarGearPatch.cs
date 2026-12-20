using System;
using System.Collections.Generic;
using HarmonyLib;
using ColonistBarExtended.Options;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistBarExtended.Patches
{
    // Small gear button just right of the colonist bar; clicking it opens a menu with one checkbox row per option,
    // followed by vanilla's colonist bar settings.
    [HarmonyPatch(typeof(ColonistBar), "ColonistBarOnGUI")]
    public static class ColonistBarGearPatch
    {
        private const float Gap = 4f;

        // ColonistBar.Visible is non-public.
        private static readonly Func<ColonistBar, bool> IsVisible =
            AccessTools.MethodDelegate<Func<ColonistBar, bool>>(
                AccessTools.PropertyGetter(typeof(ColonistBar), "Visible"));

        public static void Postfix(ColonistBar __instance)
        {
            if (!IsVisible(__instance)) return;
            List<Vector2> locs = __instance.DrawLocs;
            if (locs == null || locs.Count == 0) return;

            // Rightmost portrait (the bar can wrap into several rows).
            Vector2 right = locs[0];
            for (int i = 1; i < locs.Count; i++)
            {
                if (locs[i].x > right.x) right = locs[i];
            }

            Vector2 size = __instance.Size;
            float gear = Mathf.Clamp(size.y * 0.2f, 12f, 12f);
            Rect rect = new Rect(right.x + size.x + Gap, right.y, gear, gear);

            TooltipHandler.TipRegion(rect, "Colonist Bar Extended options");
            if (Widgets.ButtonImage(rect, GearIcon.Tex, new Color(1f, 1f, 1f, 0.35f), GenUI.MouseoverColor))
            {
                Find.WindowStack.Add(new FloatMenu(BuildMenu()));
            }
        }

        private static List<FloatMenuOption> BuildMenu()
        {
            var menu = new List<FloatMenuOption>();
            foreach (IPawnBarOption option in PawnBarOptions.All)
            {
                bool enabled = ColonistBarExtendedMod.Settings.IsEnabled(option);
                menu.Add(new FloatMenuOption(option.Label, () => ColonistBarExtendedMod.Toggle(option),
                    enabled ? Widgets.CheckboxOnTex : Widgets.CheckboxOffTex, Color.white));
            }
            menu.AddRange(NativeBarSettings.MenuRows());
            return menu;
        }
    }
}
