using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PawnBarRelations
{
    public class PawnBarRelationsSettings : ModSettings
    {
        public bool showRelations = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref showRelations, "showRelations", true);
        }
    }

    public class PawnBarRelationsMod : Mod
    {
        public static PawnBarRelationsMod Instance;
        public static PawnBarRelationsSettings Settings;

        public PawnBarRelationsMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<PawnBarRelationsSettings>();
            new Harmony("evankirsch.pawnbarrelations").PatchAll(typeof(PawnBarRelationsMod).Assembly);
            Log.Message("[Pawn Bar Relations] Patches applied.");
        }

        public static void SetShowRelations(bool value)
        {
            Settings.showRelations = value;
            Instance.WriteSettings();
        }
    }

    // Small gear button just right of the colonist bar; clicking it opens a menu to show/hide the relations display.
    [HarmonyPatch(typeof(ColonistBar), "ColonistBarOnGUI")]
    public static class ColonistBar_ColonistBarOnGUI_Patch
    {
        private const float Gap = 4f;

        // ColonistBar.Visible is non-public.
        private static readonly System.Func<ColonistBar, bool> IsVisible =
            AccessTools.MethodDelegate<System.Func<ColonistBar, bool>>(
                AccessTools.PropertyGetter(typeof(ColonistBar), "Visible"));

        public static void Postfix(ColonistBar __instance)
        {
            if (!IsVisible(__instance)) return;
            var locs = __instance.DrawLocs;
            if (locs == null || locs.Count == 0) return;

            // Rightmost portrait (the bar can wrap into several rows).
            Vector2 right = locs[0];
            for (int i = 1; i < locs.Count; i++)
            {
                if (locs[i].x > right.x) right = locs[i];
            }

            Vector2 size = __instance.Size;
            float gear = Mathf.Clamp(size.y * 0.4f, 14f, 24f);
            Rect rect = new Rect(right.x + size.x + Gap, right.y, gear, gear);

            bool show = PawnBarRelationsMod.Settings.showRelations;
            TooltipHandler.TipRegion(rect, "Pawn Bar Relations: " + (show ? "shown" : "hidden"));
            if (Widgets.ButtonImage(rect, TexButton.OpenInspectSettings))
            {
                Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption>
                {
                    new FloatMenuOption(show ? "Hide relations display" : "Show relations display",
                        () => PawnBarRelationsMod.SetShowRelations(!show))
                }));
            }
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
            if (!PawnBarRelationsMod.Settings.showRelations) return;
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
