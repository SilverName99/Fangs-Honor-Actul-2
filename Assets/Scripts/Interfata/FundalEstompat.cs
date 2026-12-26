using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The screen behind an open window, blurred (asked by the author: the background more blurred, behind the gear's
    /// window and the others): the screen as it is at the end of a frame, copied small and blurred a few times
    /// (Resources/Interfata/EstompareEcran.shader). Shown on a full-screen RawImage under the window. The small copy is kept
    /// as it was too: a window opened over the same screen may want it blurred less (<see cref="Estompat"/>).
    /// </summary>
    public static class FundalEstompat
    {
        static RenderTexture s_Mic, s_Clar;
        static Material s_Mat;
        static readonly int k_Directie = Shader.PropertyToID("_Directie");

        /// <summary>How many times the screen is blurred when nobody asks otherwise.</summary>
        public const int Treceri = 3;

        /// <summary>The copy comes upside down where the textures start at the top (Direct3D, Metal).</summary>
        public static bool Intors => SystemInfo.graphicsUVStartsAtTop;

        /// <summary>Copies the screen now (call it at the end of a frame) and blurs it; null if it can't.</summary>
        public static Texture Prinde(int treceri = Treceri)
        {
            int w = Screen.width, h = Screen.height;
            if (w < 16 || h < 16) return null;
            var tot = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(tot);
            int mw = Mathf.Max(16, w / 5), mh = Mathf.Max(16, h / 5);
            s_Mic = Textura(s_Mic, mw, mh);
            s_Clar = Textura(s_Clar, mw, mh);
            // halved twice, so the small copy keeps every pixel's colour, not one in five
            var jumatate = RenderTexture.GetTemporary(w / 2, h / 2, 0, RenderTextureFormat.ARGB32);
            jumatate.filterMode = FilterMode.Bilinear;
            Graphics.Blit(tot, jumatate);
            Graphics.Blit(jumatate, s_Clar);
            RenderTexture.ReleaseTemporary(jumatate);
            RenderTexture.ReleaseTemporary(tot);
            return Estompat(treceri);
        }

        static RenderTexture Textura(RenderTexture t, int w, int h)
        {
            if (t != null && t.width == w && t.height == h) return t;
            if (t != null)
            {
                t.Release();
                Object.Destroy(t);
            }
            return new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "Fundal estompat" };
        }

        /// <summary>The screen copied last, blurred so many times (null: none was).</summary>
        public static Texture Estompat(int treceri)
        {
            if (s_Clar == null || s_Mic == null) return null;
            Graphics.Blit(s_Clar, s_Mic);
            if (s_Mat == null)
            {
                var sh = Resources.Load<Shader>("Interfata/EstompareEcran");
                if (sh != null) s_Mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
            }
            if (s_Mat != null)
            {
                var b = RenderTexture.GetTemporary(s_Mic.width, s_Mic.height, 0, RenderTextureFormat.ARGB32);
                b.filterMode = FilterMode.Bilinear;
                for (int k = 1; k <= treceri; k++)
                {
                    s_Mat.SetVector(k_Directie, new Vector4(k, 0f, 0f, 0f));
                    Graphics.Blit(s_Mic, b, s_Mat);
                    s_Mat.SetVector(k_Directie, new Vector4(0f, k, 0f, 0f));
                    Graphics.Blit(b, s_Mic, s_Mat);
                }
                RenderTexture.ReleaseTemporary(b);
            }
            return s_Mic;
        }
    }
}
