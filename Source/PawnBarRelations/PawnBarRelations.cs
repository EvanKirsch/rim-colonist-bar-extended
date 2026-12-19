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

    // Draws the selected pawn's opinion of each colonist on that colonist's portrait,
    // plus the relationship label (e.g. "Wife", "Friend") on a second line when there is one.
    // Only active when exactly one humanlike pawn is selected; otherwise vanilla drawing is untouched.
    [HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawColonist")]
    public static class ColonistBarColonistDrawer_DrawColonist_Patch
    {
        private static readonly Color Positive = new Color(0.3f, 0.9f, 0.3f);
        private static readonly Color Negative = new Color(0.95f, 0.3f, 0.3f);
        private static readonly Color Neutral = new Color(0.8f, 0.8f, 0.8f);
        private static readonly Color RelationColor = new Color(0.9f, 0.9f, 0.9f);
        private static readonly Color Backdrop = new Color(0f, 0f, 0f, 0.6f);

        public static void Postfix(Rect rect, Pawn colonist)
        {
            if (Find.Selector.NumSelected != 1) return;
            if (!(Find.Selector.SingleSelectedThing is Pawn selected)) return;
            if (selected == colonist || colonist.Dead) return;
            if (selected.relations == null || !selected.RaceProps.Humanlike) return;

            int opinion = selected.relations.OpinionOf(colonist);
            string opinionLabel = opinion > 0 ? "+" + opinion : opinion.ToString();
            string relationLabel = RelationLabel(selected, colonist, opinion);

            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            bool oldWordWrap = Text.WordWrap;
            Color oldColor = GUI.color;

            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.UpperCenter;
            Text.WordWrap = false;

            Rect opinionRect = DrawBoxedLabel(rect, rect.y, opinionLabel,
                opinion > 0 ? Positive : opinion < 0 ? Negative : Neutral);
            if (relationLabel != null)
            {
                DrawBoxedLabel(rect, opinionRect.yMax, relationLabel.Truncate(rect.width - 4f), RelationColor);
            }

            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            Text.WordWrap = oldWordWrap;
            GUI.color = oldColor;
        }

        // Most important family/romantic relation; otherwise Friend/Rival by opinion threshold, as on the Social tab.
        private static string RelationLabel(Pawn selected, Pawn other, int opinion)
        {
            PawnRelationDef relation = selected.GetMostImportantRelation(other);
            if (relation != null) return relation.GetGenderSpecificLabelCap(other);
            if (opinion >= Pawn_RelationsTracker.FriendOpinionThreshold) return "Friend".Translate();
            if (opinion <= Pawn_RelationsTracker.RivalOpinionThreshold) return "Rival".Translate();
            return null;
        }

        private static Rect DrawBoxedLabel(Rect portrait, float y, string label, Color color)
        {
            Vector2 size = Text.CalcSize(label);
            Rect box = new Rect(portrait.center.x - size.x / 2f - 2f, y, size.x + 4f, size.y);
            GUI.color = Backdrop;
            GUI.DrawTexture(box, BaseContent.WhiteTex);
            GUI.color = color;
            Widgets.Label(box, label);
            return box;
        }
    }
}
