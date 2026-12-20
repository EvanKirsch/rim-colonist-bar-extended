using UnityEngine;
using Verse;

namespace ColonistBarExtended
{
    // Procedurally drawn cog for the colonist-bar options button (crisper at 14-24px than the stock inspect-settings icon).
    // White with alpha so Widgets.ButtonImage can tint it on hover.
    [StaticConstructorOnStartup]
    public static class GearIcon
    {
        public static readonly Texture2D Tex = Build(64, 8);

        private static Texture2D Build(int size, int teeth)
        {
            const float outer = 0.97f, root = 0.72f, hole = 0.30f;
            const float topHalf = 0.32f, baseHalf = 0.55f; // tooth half-widths as a fraction of half a tooth period
            const int ss = 4; // supersamples per axis, for anti-aliasing

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int hits = 0;
                for (int i = 0; i < ss; i++)
                for (int j = 0; j < ss; j++)
                {
                    float u = (x + (i + 0.5f) / ss) / size * 2f - 1f;
                    float v = (y + (j + 0.5f) / ss) / size * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float phase = Mathf.Repeat(Mathf.Atan2(v, u) / (2f * Mathf.PI) * teeth, 1f);
                    float d = Mathf.Abs(phase - 0.5f) * 2f; // 0 at tooth centre, 1 mid-gap
                    float t = Mathf.Clamp01((baseHalf - d) / (baseHalf - topHalf));
                    float edge = root + (outer - root) * t;
                    if (r > hole && r <= edge) hits++;
                }
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * hits / (ss * ss)));
            }

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "ColonistBarExtended_Gear",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            return tex;
        }
    }
}
