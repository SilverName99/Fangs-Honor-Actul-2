using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Plain shapes drawn in code, for what the interface's images do not have: a round disc (to cut faces round) and a
    /// ring (the health ring, filled round like a clock hand turning). Each interface makes one set and shares it.
    /// </summary>
    public class Forme
    {
        public readonly Sprite disc = Fa("Disc", 0f, 1f);

        /// <summary>A ring whose band runs from 80% to 100% of the radius.</summary>
        public readonly Sprite inel = Fa("Inel", 0.8f, 1f);

        static Sprite Fa(string nume, float dinauntru, float dinafara)
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = nume, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[n * n];
            float soft = 2.5f / n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Clamp01((dinafara - r) / soft) * (dinauntru <= 0f ? 1f : Mathf.Clamp01((r - dinauntru) / soft));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
