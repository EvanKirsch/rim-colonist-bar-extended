using UnityEngine;
using Verse;

namespace ColonistBarExtended.Options
{
    // Draws a small gender icon (vanilla's character-card icon) in the top-right corner of each portrait.
    // Kept small and in the corner so it stays clear of the pawn's face and the centered relation labels.
    public class GenderOption : IPawnBarOption
    {
        private const float SizeFraction = 0.22f;
        private const float MinSize = 10f;
        private const float Inset = 1f;

        public string Key => "gender";
        public string Label => "Gender";
        public bool EnabledByDefault => false;

        public void DrawOnColonist(Rect rect, Pawn colonist)
        {
            if (colonist.gender == Gender.None) return;

            float size = Mathf.Max(MinSize, rect.height * SizeFraction);
            Rect icon = new Rect(rect.xMax - size - Inset, rect.y + Inset, size, size);

            Color oldColor = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(icon, GenderUtility.GetIcon(colonist.gender));
            GUI.color = oldColor;
        }
    }
}
