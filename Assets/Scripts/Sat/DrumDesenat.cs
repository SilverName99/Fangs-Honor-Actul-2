using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road of a way's bar (<see cref="BandaZilelor"/>; decided by the author, 28 December 2026: no lands' colours, a road
    /// beautifully drawn): a narrow one that winds a little, two lines of ink with gold between them and short strokes along its
    /// middle. What is walked of it is ink all through. Drawn as a mesh, with soft edges, so it is as sharp at any length; what
    /// stands on it asks where it runs (<see cref="La"/>).
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class DrumDesenat : MaskableGraphic
    {
        static readonly Color k_Cerneala = new Color(0.26f, 0.15f, 0.07f), k_Aur = new Color(0.93f, 0.70f, 0.27f), k_Lumina = new Color(1f, 0.89f, 0.56f), k_Mers = new Color(0.45f, 0.29f, 0.13f);
        const float k_Pas = 3f, k_Moale = 0.9f;   // a point at every so many units; how soft the edges are

        float m_Gros = 9f, m_Unda = 3f, m_Trecut;

        /// <summary>How wide the road is and how far it winds up and down.</summary>
        public void Fel(float gros, float unda)
        {
            (m_Gros, m_Unda) = (gros, unda);
            SetVerticesDirty();
        }

        /// <summary>Up to where it is walked, in units from its beginning.</summary>
        public float Trecut
        {
            set
            {
                if (Mathf.Abs(value - m_Trecut) < 0.2f) return;
                m_Trecut = value;
                SetVerticesDirty();
            }
        }

        /// <summary>How high over (or under) its middle line the road runs at a distance from its beginning; level at both ends.</summary>
        public float La(float x)
        {
            float lat = rectTransform.rect.width, capat = Mathf.Clamp01(Mathf.Min(x, lat - x) / 26f);
            return m_Unda * Mathf.SmoothStep(0f, 1f, capat) * (0.72f * Mathf.Sin(x * 0.062f + 0.4f) + 0.42f * Mathf.Sin(x * 0.027f + 2.1f));
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float lat = rectTransform.rect.width, g = m_Gros / 2f;
            if (lat < 2f) return;
            float mers = Mathf.Clamp(m_Trecut, 0f, lat);
            // the soft shadow under it, the ink of its edges, the gold, a lighter thread on its upper side
            Fasie(vh, 0f, lat, -1.6f, g + 2.6f, new Color(0.2f, 0.1f, 0.03f, 0.22f), 2.4f);
            Fasie(vh, 0f, lat, 0f, g, k_Cerneala, k_Moale);
            if (mers < lat) Fasie(vh, mers, lat, 0f, g - 1.7f, k_Aur, k_Moale);
            if (mers < lat) Fasie(vh, mers, lat, g * 0.3f, g * 0.2f, k_Lumina, k_Moale);
            if (mers > 0f) Fasie(vh, 0f, mers, 0f, g - 1.7f, k_Mers, k_Moale);
            for (float x = 9f; x + 7f < lat; x += 15f)
                if (x >= mers) Fasie(vh, x, x + 7f, 0f, 0.55f, new Color(k_Cerneala.r, k_Cerneala.g, k_Cerneala.b, 0.75f), 0.6f);
        }

        // a band along the road, from one distance to another, so far over its middle, so wide to each side, its edges fading out
        void Fasie(VertexHelper vh, float de, float pana, float peste, float jumatate, Color c, float moale)
        {
            var r = rectTransform.rect;
            int n = Mathf.Max(1, Mathf.CeilToInt((pana - de) / k_Pas)), baza = vh.currentVertCount;
            c *= color;
            var stins = new Color(c.r, c.g, c.b, 0f);
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Lerp(de, pana, i / (float)n), panta = (La(x + 1f) - La(x - 1f)) / 2f;
                var normala = new Vector2(-panta, 1f).normalized;
                var m = new Vector2(r.xMin + x, r.center.y + La(x)) + normala * peste;
                vh.AddVert(m + normala * (jumatate + moale), stins, Vector2.zero);
                vh.AddVert(m + normala * jumatate, c, Vector2.zero);
                vh.AddVert(m - normala * jumatate, c, Vector2.zero);
                vh.AddVert(m - normala * (jumatate + moale), stins, Vector2.zero);
                if (i == 0) continue;
                int a = baza + (i - 1) * 4, b = baza + i * 4;
                for (int k = 0; k < 3; k++)
                {
                    vh.AddTriangle(a + k, b + k, b + k + 1);
                    vh.AddTriangle(a + k, b + k + 1, a + k + 1);
                }
            }
        }
    }
}
