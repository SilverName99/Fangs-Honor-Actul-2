using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Plain shapes drawn in code, for what the interface's images do not have: a round disc (to cut faces round) and a
    /// ring (the health ring, filled round like a clock hand turning). Each interface has its set; all the sets show the
    /// same pictures, drawn once for the whole game.
    /// </summary>
    public class Forme
    {
        [Uitat("the shapes drawn so far, the same in every game")]
        static readonly Dictionary<string, Sprite> s_Desenate = new Dictionary<string, Sprite>();

        /// <summary>A picture drawn in code: drawn the first time it is needed (or again, if Unity let it go), then the same
        /// for everyone who asks for it by this name; on the video card only, not in memory as well.</summary>
        public static Sprite Una(string nume, Func<Sprite> deseneaza)
        {
            if (s_Desenate.TryGetValue(nume, out var s) && s != null) return s;
            s = deseneaza();
            s.texture.Apply(false, true);
            return s_Desenate[nume] = s;
        }

        public readonly Sprite disc = Una("Disc", () => Fa("Disc", 0f, 1f));

        /// <summary>A ring whose band runs from 80% to 100% of the radius.</summary>
        public readonly Sprite inel = Una("Inel", () => Fa("Inel", 0.8f, 1f));

        /// <summary>A thinner ring, from 86% to 100% of the radius: the health and armour in the channel of the designed frame.</summary>
        public readonly Sprite canal = Una("Canal", () => Fa("Canal", 0.86f, 1f));

        /// <summary>A soft glow: brightest at 72% of the radius, fading inwards and outwards (round a magic frame).</summary>
        public readonly Sprite halo = Una("Halo", Halou);

        /// <summary>An open eye, white (tinted by the image): the almond outline and the iris with its pupil.</summary>
        public readonly Sprite ochi = Una("Ochi", Ochi);

        /// <summary>A soft dark blot, darkest in the middle (the shadow under feet, in the frames of the interface).</summary>
        public readonly Sprite pata = Una("Pata", Pata);

        /// <summary>A rectangle with round corners (16 px), sliced: it stretches to any size and keeps its corners (the
        /// dark inside of Act 1's dialogue frame: border-radius 16px).</summary>
        public readonly Sprite rotunjit = Una("Rotunjit", () => Rotunjit(16));

        /// <summary>A rounded outline, drawn at twice Act 1's size (radius 12, line 2: border: 2px solid), sliced.</summary>
        public readonly Sprite chenar = Una("Chenar", () => Chenar(24, 4));

        static Sprite Chenar(int r, int t)
        {
            int b = r + 1;   // the corner's slice
            int n = 2 * b + 2;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Chenar", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    bool colt = (fx < r || fx > n - r) && (fy < r || fy > n - r);
                    // the distance to the outer edge (below 0 inside): to the arc in a corner, to the nearest side elsewhere
                    float sdf;
                    if (colt)
                    {
                        float cx = Mathf.Clamp(fx, r, n - r), cy = Mathf.Clamp(fy, r, n - r);
                        sdf = Mathf.Sqrt((fx - cx) * (fx - cx) + (fy - cy) * (fy - cy)) - r;
                    }
                    else sdf = -Mathf.Min(Mathf.Min(fx, n - fx), Mathf.Min(fy, n - fy));
                    float a = Mathf.Clamp01(Mathf.Clamp01(0.5f - sdf) - Mathf.Clamp01(0.5f - (sdf + t)));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        static Sprite Rotunjit(int r)
        {
            int n = r * 2 + 4;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Rotunjit", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    // distance outside the rounded corner's arc (only the corners are round)
                    float cx = Mathf.Clamp(x + 0.5f, r, n - r), cy = Mathf.Clamp(y + 0.5f, r, n - r);
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    float a = Mathf.Clamp01(r + 0.5f - d);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r + 1, r + 1, r + 1, r + 1));
        }

        static Sprite Pata()
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Pata", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Clamp01(Mathf.Sqrt(u * u + v * v));
                    float a = (1f - r * r) * (1f - r * r);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

        static Sprite Ochi()
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Ochi", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[n * n];
            float soft = 2f / n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float migdala = Mathf.Abs(v) - 0.5f * (1f - u * u);              // under 0 inside the almond
                    float contur = Mathf.Clamp01((0.075f - Mathf.Abs(migdala)) / soft) * Mathf.Clamp01((0.98f - Mathf.Abs(u)) / soft);
                    float r = Mathf.Sqrt(u * u + v * v);
                    float iris = Mathf.Clamp01((0.3f - r) / soft) * Mathf.Clamp01((r - 0.11f) / soft);
                    float a = Mathf.Max(contur, iris);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

        static Sprite Halou()
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Halo", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v), d = (r - 0.72f) / (r < 0.72f ? 0.16f : 0.12f);
                    float a = Mathf.Exp(-d * d) * Mathf.Clamp01((1f - r) / 0.04f);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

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
