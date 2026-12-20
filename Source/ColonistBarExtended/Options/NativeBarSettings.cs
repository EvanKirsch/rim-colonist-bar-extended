using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ColonistBarExtended.Options
{
    // Rows for vanilla's colonist bar settings (Options > Interface), shown in the gear menu after our own options.
    // They read and write the game's Prefs directly, so changes here and in vanilla's Options window stay in sync.
    public static class NativeBarSettings
    {
        public static IEnumerable<FloatMenuOption> MenuRows()
        {
            yield return Row("VisibleMood".Translate(), Prefs.VisibleMood, () => Prefs.VisibleMood = !Prefs.VisibleMood);

            string weapons = "ShowWeaponsUnderPortrait".Translate();
            foreach (var (mode, key) in new[]
            {
                (ShowWeaponsUnderPortraitMode.Never, "Never"),
                (ShowWeaponsUnderPortraitMode.WhileDrafted, "ShowWeapons_WhileDrafted"),
                (ShowWeaponsUnderPortraitMode.Always, "ShowWeapons_Always"),
            })
            {
                yield return Row(weapons + ": " + key.Translate(), Prefs.ShowWeaponsUnderPortraitMode == mode,
                    () => Prefs.ShowWeaponsUnderPortraitMode = mode);
            }
        }

        private static FloatMenuOption Row(string label, bool on, Action change)
        {
            return new FloatMenuOption(label, () => { change(); Prefs.Save(); },
                on ? Widgets.CheckboxOnTex : Widgets.CheckboxOffTex, Color.white);
        }
    }
}
