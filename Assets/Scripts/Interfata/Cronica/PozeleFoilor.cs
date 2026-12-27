using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Pictures of the book's pages, for the leaves that turn: what stands on a page is drawn once, by a camera of its own, far
    /// from everything, over the same paper and on the same pixels as on the screen, so that a leaf that begins to move or has
    /// just lain down is the page itself, letter by letter. The small ones (half the size) are for the leaves that run past.
    /// </summary>
    public class PozeleFoilor : MonoBehaviour
    {
        /// <summary>A picture, and where the page is in it: (scale, offset) from the page's 0..1 (from its left, from its bottom).</summary>
        public class Poza
        {
            public RenderTexture rt;
            public Vector4 st;
            public int folosita;

            /// <summary>The same place counted from the right (the left page: from the spine outwards).</summary>
            public Vector4 Oglindit => new Vector4(-st.x, st.y, st.z + st.x, st.w);
        }

        const int k_Strat = 5;   // the interface's layer: the start menu's own camera sees nothing at all

        Camera m_Cam;
        RectTransform m_Foaia;
        readonly Dictionary<(int, bool), Poza> m_Pozele = new Dictionary<(int, bool), Poza>();
        int m_Ceas;

        /// <summary>Where it stands now on the screen: pixels to a unit of the book, and the pixel of the book's middle.</summary>
        float m_Px = 1f;
        Vector2 m_Mijloc;

        public static PozeleFoilor Creeaza(Transform parinte, Vector2 cartea)
        {
            var go = new GameObject("Pozele foilor") { layer = k_Strat };
            go.transform.SetParent(parinte, false);
            go.transform.position = new Vector3(0f, 20000f, 0f);
            var p = go.AddComponent<PozeleFoilor>();
            var c = new GameObject("Foaia", typeof(RectTransform)) { layer = k_Strat };
            c.transform.SetParent(go.transform, false);
            var canvas = c.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            p.m_Foaia = (RectTransform)c.transform;
            p.m_Foaia.sizeDelta = cartea;
            p.m_Cam = new GameObject("Ochiul").AddComponent<Camera>();
            p.m_Cam.transform.SetParent(go.transform, false);
            p.m_Cam.enabled = false;
            p.m_Cam.orthographic = true;
            p.m_Cam.nearClipPlane = 1f;
            p.m_Cam.farClipPlane = 200f;
            p.m_Cam.cullingMask = 1 << k_Strat;
            p.m_Cam.clearFlags = CameraClearFlags.SolidColor;
            p.m_Cam.backgroundColor = Color.black;
            p.m_Cam.allowHDR = p.m_Cam.allowMSAA = false;
            var u = p.m_Cam.GetUniversalAdditionalCameraData();
            u.renderPostProcessing = false;
            u.renderShadows = false;
            return p;
        }

        void OnDestroy() => Uita();

        /// <summary>Where the open book stands on the screen. Another size, another place: the pictures made so far are thrown away.
        /// False = nothing changed.</summary>
        public bool Aseaza(float pxPeUnitate, Vector2 mijloc)
        {
            if (Mathf.Abs(pxPeUnitate - m_Px) < 1e-4f && (mijloc - m_Mijloc).sqrMagnitude < 1e-3f) return false;
            (m_Px, m_Mijloc) = (pxPeUnitate, mijloc);
            Uita();
            return true;
        }

        void Uita()
        {
            foreach (var p in m_Pozele.Values) Elibereaza(p);
            m_Pozele.Clear();
        }

        static void Elibereaza(Poza p)
        {
            if (p.rt == null) return;
            p.rt.Release();
            Destroy(p.rt);
        }

        public bool Are(int ce, bool mica) => m_Pozele.TryGetValue((ce, mica), out var p) && p.rt != null && p.rt.IsCreated();

        /// <summary>The picture number <paramref name="ce"/>: the one made before, or a new one of the place <paramref name="loc"/> (the book's units,
        /// from its middle), with what <paramref name="umple"/> puts there.</summary>
        public Poza Ia(int ce, bool mica, Rect loc, Action<RectTransform> umple)
        {
            if (Are(ce, mica))
            {
                var are = m_Pozele[(ce, mica)];
                are.folosita = ++m_Ceas;
                return are;
            }
            float px = mica ? m_Px * 0.5f : m_Px;
            // the screen's own pixels: from the first one the page touches to the last
            var colt = (mica ? m_Mijloc * 0.5f : m_Mijloc) + loc.min * px;
            var jos = new Vector2(Mathf.Floor(colt.x), Mathf.Floor(colt.y));
            int w = Mathf.CeilToInt(colt.x + loc.width * px - jos.x), h = Mathf.CeilToInt(colt.y + loc.height * px - jos.y);
            var p = new Poza
            {
                rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                {
                    name = "Pagina " + ce, useMipMap = true, autoGenerateMips = false, filterMode = FilterMode.Trilinear, anisoLevel = 4, mipMapBias = -0.6f, wrapMode = TextureWrapMode.Clamp,
                },
                st = new Vector4(loc.width * px / w, loc.height * px / h, (colt.x - jos.x) / w, (colt.y - jos.y) / h),
                folosita = ++m_Ceas,
            };
            m_Pozele[(ce, mica)] = p;

            var pus = Ui.Nou("Pagina", m_Foaia);
            Ui.Umple(pus);
            umple(pus);
            foreach (var t in pus.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = k_Strat;
            Canvas.ForceUpdateCanvases();
            var centru = loc.min + (jos - colt + new Vector2(w, h) * 0.5f) / px;
            m_Cam.transform.localPosition = new Vector3(centru.x, centru.y, -100f);
            m_Cam.orthographicSize = h / px * 0.5f;
            m_Cam.aspect = w / (float)h;
            RenderPipeline.SubmitRenderRequest(m_Cam, new RenderPipeline.StandardRequest { destination = p.rt });
            p.rt.GenerateMips();
            pus.gameObject.SetActive(false);
            Destroy(pus.gameObject);
            return p;
        }

        /// <summary>Only so many large pictures are kept, those asked for last.</summary>
        public void Strange(int cate)
        {
            while (true)
            {
                (int, bool) veche = default;
                int mari = 0, cea = int.MaxValue;
                foreach (var (k, p) in m_Pozele)
                {
                    if (k.Item2) continue;
                    mari++;
                    if (p.folosita < cea) (veche, cea) = (k, p.folosita);
                }
                if (mari <= cate) return;
                Elibereaza(m_Pozele[veche]);
                m_Pozele.Remove(veche);
            }
        }
    }
}
