using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PawnBarRelations
{
    public class PawnBarRelationsMod : Mod
    {
        public PawnBarRelationsMod(ModContentPack content) : base(content)
        {
            new Harmony("evankirsch.pawnbarrelations").PatchAll(typeof(PawnBarRelationsMod).Assembly);
            Log.Message("[Pawn Bar Relations] Patches applied.");
        }
    }

    // Draws the selected pawn's opinion of each colonist on that colonist's portrait.
    // Only active when exactly one humanlike pawn is selected; otherwise vanilla drawing is untouched.
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawColonist")]
    public static class ColonistBarColonistDrawer_DrawColonist_Patch
    {
        private static readonly Color Positive = new Color(0.3f, 0.9f, 0.3f);
        private static readonly Color Negative = new Color(0.95f, 0.3f, 0.3f);
        private static readonly Color Neutral = new Color(0.8f, 0.8f, 0.8f);
        private static readonly Color Backdrop = new Color(0f, 0f, 0f, 0.6f);

        public static void Postfix(Rect rect, Pawn colonist)
        {
            if (Find.Selector.NumSelected != 1) return;
            if (!(Find.Selector.SingleSelectedThing is Pawn selected)) return;
            if (selected == colonist || colonist.Dead) return;
            if (selected.relations == null || !selected.RaceProps.Humanlike) return;

            int opinion = selected.relations.OpinionOf(colonist);
            string label = opinion > 0 ? "+" + opinion : opinion.ToString();

            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            Color oldColor = GUI.color;

            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.UpperCenter;
            Vector2 size = Text.CalcSize(label);
            Rect labelRect = new Rect(rect.center.x - size.x / 2f - 2f, rect.y, size.x + 4f, size.y);

            GUI.color = Backdrop;
            GUI.DrawTexture(labelRect, BaseContent.WhiteTex);
            GUI.color = opinion > 0 ? Positive : opinion < 0 ? Negative : Neutral;
            Widgets.Label(labelRect, label);

            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            GUI.color = oldColor;
        }
    }
}
