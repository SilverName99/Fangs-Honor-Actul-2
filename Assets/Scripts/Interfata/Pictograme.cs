using System;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Small signs drawn in code, white (the image tints them: ink on parchment, cream on a red disc), for what the
    /// interface's painted icons do not have: what stands before a place's name on the sector's map (a house: one can go
    /// in; crossed swords: a known danger), the convoy's flag, and the walk's keys (go on, pause, faster). Each is made
    /// once, when first asked for, and shared.
    /// </summary>
    public static class Pictograme
    {
        const int k_Latura = 64, k_Probe = 4;

        static Sprite s_Casa, s_Sabii, s_Steag, s_Pauza, s_Mers, s_Repede, s_Cort;

        public static Sprite Casa => Fa(ref s_Casa, "Casa", (x, y) =>
            y > 0.46f && y < 0.94f - 0.98f * Mathf.Abs(x - 0.5f)                                // the roof
            || x > 0.17f && x < 0.83f && y > 0.08f && y <= 0.46f && !(x > 0.41f && x < 0.59f && y < 0.34f)   // the walls, the door
            || x > 0.68f && x < 0.78f && y > 0.6f && y < 0.88f);                                // the chimney

        public static Sprite Sabii => Fa(ref s_Sabii, "Sabii", (x, y) => Sabie(x, y) || Sabie(1f - x, y));

        // one sword, its point at the top left, its hilt at the bottom right
        static bool Sabie(float x, float y)
        {
            // along the blade (0 at the point, 1 at the guard) and across it
            Vector2 varf = new Vector2(0.06f, 0.95f), garda = new Vector2(0.69f, 0.3f), d = garda - varf;
            float l = d.magnitude, u = Vector2.Dot(new Vector2(x, y) - varf, d) / (l * l), v = Mathf.Abs((x - varf.x) * d.y - (y - varf.y) * d.x) / l;
            return u > 0f && u <= 1f && v < Mathf.Min(0.055f, u * l * 0.4f)     // the blade
                || u > 1f && u < 1.09f && v < 0.17f                             // the guard
                || u >= 1.09f && u < 1.3f && v < 0.038f                         // the hilt
                || Mathf.Sqrt((u - 1.34f) * (u - 1.34f) * l * l + v * v) < 0.06f;
        }

        public static Sprite Steag => Fa(ref s_Steag, "Steag", (x, y) =>
            x > 0.14f && x < 0.22f && y > 0.03f && y < 0.98f
            || x >= 0.22f && x < 0.93f && y < 0.94f - 0.06f * Mathf.Sin(x * 7f) && y > 0.47f - 0.06f * Mathf.Sin(x * 7f) && !(x > 0.74f && Mathf.Abs(y - 0.7f) < (x - 0.74f)));

        // a tent drawn with the pen: its two sides crossing at the top, the ground, the slit of the door
        public static Sprite Cort => Fa(ref s_Cort, "Cort", (x, y) =>
        {
            float d = Mathf.Abs(x - 0.5f), panta = 0.1f + 0.92f * (0.93f - y);   // how far the side is from the middle at this height
            return y > 0.06f && y < 0.99f && Mathf.Abs(d - panta * 0.5f + 0.05f) < 0.042f
                || y > 0.06f && y < 0.135f && d < 0.46f
                || y >= 0.135f && y < 0.56f && d < 0.028f + 0.1f * Mathf.Clamp01((0.5f - y) / 0.37f) && d > 0.02f + 0.1f * Mathf.Clamp01((0.5f - y) / 0.37f) - 0.045f;
        });

        public static Sprite Pauza => Fa(ref s_Pauza, "Pauza", (x, y) => y > 0.12f && y < 0.88f && (x > 0.2f && x < 0.42f || x > 0.58f && x < 0.8f));

        public static Sprite Mers => Fa(ref s_Mers, "Mers", (x, y) => Varf(x, y, 0.2f, 0.88f));

        public static Sprite Repede => Fa(ref s_Repede, "Repede", (x, y) => Varf(x, y, 0.06f, 0.52f) || Varf(x, y, 0.5f, 0.96f));

        static Sprite s_Pat;

        // a bed seen from its side: the two boards, the mattress, the pillow, the blanket
        public static Sprite Pat => Fa(ref s_Pat, "Pat", (x, y) =>
            x > 0.03f && x < 0.12f && y > 0.12f && y < 0.84f
            || x > 0.88f && x < 0.97f && y > 0.12f && y < 0.6f
            || x >= 0.12f && x <= 0.88f && y > 0.25f && y < 0.41f
            || (x - 0.27f) * (x - 0.27f) / 0.0135f + (y - 0.53f) * (y - 0.53f) / 0.0056f < 1f
            || x > 0.43f && x <= 0.88f && y > 0.45f && y < 0.62f - 1.1f * Mathf.Max(0f, 0.53f - x));

        // a point to the right between two heights of the picture
        static bool Varf(float x, float y, float de, float pana) => x > de && x < pana && Mathf.Abs(y - 0.5f) < 0.4f * (pana - x) / (pana - de);

        // the shape (0..1 each way, y upwards) as a white sprite with soft edges
        static Sprite Fa(ref Sprite s, string nume, Func<float, float, bool> inauntru)
        {
            if (s != null) return s;
            var tex = new Texture2D(k_Latura, k_Latura, TextureFormat.RGBA32, true) { name = nume, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[k_Latura * k_Latura];
            for (int y = 0; y < k_Latura; y++)
                for (int x = 0; x < k_Latura; x++)
                {
                    int cate = 0;
                    for (int j = 0; j < k_Probe; j++)
                        for (int i = 0; i < k_Probe; i++)
                            if (inauntru((x + (i + 0.5f) / k_Probe) / k_Latura, (y + (j + 0.5f) / k_Probe) / k_Latura)) cate++;
                    px[y * k_Latura + x] = new Color32(255, 255, 255, (byte)(255 * cate / (k_Probe * k_Probe)));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return s = Sprite.Create(tex, new Rect(0, 0, k_Latura, k_Latura), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
