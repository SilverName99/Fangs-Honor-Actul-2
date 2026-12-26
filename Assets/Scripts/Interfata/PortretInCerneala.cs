using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// A painted portrait as if it had been drawn in the book, in brown ink (Act 1's book has its people drawn on the right
    /// page): the painting's tone and its lines, the paper showing through the light parts, the sides and the bottom going
    /// out in strokes. It is made from the portraits the game already has. They are not readable, so a copy is read back from
    /// the graphics card, once for each; the rest is worked out here and kept while the game runs.
    /// </summary>
    public static class PortretInCerneala
    {
        const int k_Latura = 560;   // the drawing's longest side, in pixels
        static readonly Color32 k_Cerneala = new Color32(80, 44, 20, 255);

        [Uitat("worked out again when it is asked for")] static readonly Dictionary<EntityId, Sprite> s_Desene = new Dictionary<EntityId, Sprite>();

        /// <summary>The drawing of a portrait; the portrait itself when it can't be read back. <paramref name="loc"/>: of a
        /// place, whose sky goes out at the top as well.</summary>
        public static Sprite Al(Sprite portret, bool loc = false)
        {
            if (portret == null || portret.texture == null) return portret;
            if (s_Desene.TryGetValue(portret.GetEntityId(), out var d) && d != null) return d;
            float mare = Mathf.Max(portret.rect.width, portret.rect.height), k = Mathf.Min(1f, k_Latura / Mathf.Max(1f, mare));
            int w = Mathf.Max(8, Mathf.RoundToInt(portret.rect.width * k)), h = Mathf.Max(8, Mathf.RoundToInt(portret.rect.height * k));
            var px = Citeste(portret, w, h);
            if (!Deseneaza(px, w, h, loc)) return s_Desene[portret.GetEntityId()] = portret;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = portret.name + " (desen)", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            t.SetPixels32(px);
            t.Apply(false, true);
            d = Sprite.Create(t, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f);
            d.name = t.name;
            s_Desene[portret.GetEntityId()] = d;
            return d;
        }

        /// <summary>Whether it was drawn already (or can't be).</summary>
        public static bool Are(Sprite portret) => portret == null || portret.texture == null || s_Desene.TryGetValue(portret.GetEntityId(), out var d) && d != null;

        /// <summary>A sprite's pixels, at the size asked for, from the bottom up (read back from the graphics card).</summary>
        public static Color32[] Citeste(Sprite sp, int w, int h)
        {
            var tex = sp.texture;
            var r = sp.textureRect;
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(tex, rt, new Vector2(r.width / tex.width, r.height / tex.height), new Vector2(r.x / tex.width, r.y / tex.height));
            var inainte = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = inainte;
            RenderTexture.ReleaseTemporary(rt);
            var px = t.GetPixels32();
            Object.Destroy(t);
            return px;
        }

        // the painting's pixels turned into ink, in place; false when there is nothing on it
        static bool Deseneaza(Color32[] px, int w, int h, bool loc)
        {
            int n = px.Length, plini = 0;
            var l = new float[n];
            var trepte = new int[256];
            for (int i = 0; i < n; i++)
            {
                l[i] = (px[i].r * 0.299f + px[i].g * 0.587f + px[i].b * 0.114f) / 255f;
                if (px[i].a < 128) continue;
                trepte[Mathf.Clamp((int)(l[i] * 255f), 0, 255)]++;
                plini++;
            }
            if (plini == 0) return false;
            // from his darkest to his lightest: the whole range of the ink, whatever the painting's light
            float negru = Treapta(trepte, plini * 0.02f), alb = Mathf.Max(negru + 0.05f, Treapta(trepte, plini * 0.985f));
            var pePagina = new float[n];
            for (int i = 0; i < n; i++)
            {
                l[i] = Mathf.Clamp01((l[i] - negru) / (alb - negru));
                pePagina[i] = Mathf.Lerp(1f, l[i], px[i].a / 255f);
            }
            var imprejur = (float[])pePagina.Clone();
            int raza = Mathf.Max(2, Mathf.Max(w, h) / 90);
            Mediaza(imprejur, w, h, raza);
            Mediaza(imprejur, w, h, raza);
            // what hangs only on the tone, on the column or on the row is worked out once: a leaf waits for this to turn
            const int T = 1023;
            float[] tonuri = new float[T + 1], lat = new float[w], undaX = new float[w];
            var voaluri = new byte[T + 1];
            for (int i = 0; i <= T; i++)
            {
                tonuri[i] = Mathf.Pow(1f - i / (float)T, 1.15f) * 0.7f;
                voaluri[i] = (byte)Mathf.RoundToInt(255f * FonturiActul1.Voal(i / (float)T * 0.95f));
            }
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w, m = loc ? 0.14f : 0.22f;
                lat[x] = Trecere(m, u) * Trecere(m, 1f - u);
                undaX[x] = u * 220f + 1.3f * Mathf.Sin(u * 15.5f);
            }
            for (int y = 0; y < h; y++)
            {
                float v = (y + 0.5f) / h, sy = (1f - v) * 500f;
                float jos = loc ? Trecere(0.24f, v) * Trecere(0.3f, 1f - v) : Trecere(0.38f, v), undaY = sy * 0.55f + 2.2f * Mathf.Sin(sy * 0.05f);
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    var c = k_Cerneala;
                    c.a = 0;
                    if (px[i].a > 0)
                    {
                        // the sides and the bottom go out in slanting strokes
                        float margine = lat[x] * jos;
                        if (margine < 1f)
                        {
                            float hasura = 0.5f + 0.5f * Mathf.Sin(undaX[x] + undaY);
                            margine = Mathf.Clamp01(margine * 1.35f - (1f - margine) * hasura * 0.5f);
                        }
                        float linie = Mathf.Clamp01(1f - pePagina[i] / Mathf.Max(imprejur[i], 0.02f));   // darker than what is round it
                        float a = Mathf.Clamp01(tonuri[(int)(l[i] * T + 0.5f)] + linie * 0.7f) * (px[i].a / 255f) * margine;
                        c.a = voaluri[(int)(a * T + 0.5f)];
                    }
                    px[i] = c;
                }
            }
            return true;
        }

        static float Treapta(int[] trepte, float cati)
        {
            float s = 0f;
            for (int i = 0; i < 256; i++)
            {
                s += trepte[i];
                if (s >= cati) return i / 255f;
            }
            return 1f;
        }

        // 0 at the edge, 1 from <latime> inwards, smoothly
        static float Trecere(float latime, float cat)
        {
            float t = Mathf.Clamp01(cat / latime);
            return t * t * (3f - 2f * t);
        }

        // each pixel the mean of those within <r> of it, across and then up
        static void Mediaza(float[] a, int w, int h, int r)
        {
            var rand = new float[Mathf.Max(w, h) + 2 * r + 1];   // (its ends drawn out, so that every pixel has as many round it)
            for (int y = 0; y < h; y++) Rand(y * w, 1, w);
            for (int x = 0; x < w; x++) Rand(x, w, h);

            void Rand(int de, int pas, int n)
            {
                for (int i = 0; i < n; i++) rand[i + r] = a[de + i * pas];
                for (int i = 0; i < r; i++) rand[i] = rand[r];
                for (int i = 0; i <= r; i++) rand[n + r + i] = rand[n + r - 1];
                float s = 0f, parte = 1f / (2 * r + 1);
                for (int i = 0; i <= 2 * r; i++) s += rand[i];
                for (int i = 0; i < n; i++)
                {
                    a[de + i * pas] = s * parte;
                    s += rand[i + 2 * r + 1] - rand[i];
                }
            }
        }
    }
}
