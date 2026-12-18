using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Hens (and a rooster) in a yard by day: each walks a few steps somewhere in its patch, stops, pecks the ground a
    /// few times, looks about, and walks on. At dusk they go in (fade out), and come out again in the morning.
    /// </summary>
    public class GainiSat : MonoBehaviour
    {
        [System.Serializable]
        public class Fel
        {
            public Sprite sta, ciuguleste;
        }

        public List<Fel> feluri = new List<Fel>();
        [Tooltip("Locul lor: mijlocul și mărimea, în pixeli pe imaginea de 1920×1080.")]
        public Vector2 mijloc, marime;
        [Tooltip("Sau conturul în care umblă (pixeli pe imaginea de 1920×1080), desenat în editorul satului: nu ies din el.")]
        public List<Vector2> zona = new List<Vector2>();
        public int cate = 4;
        public float inaltime = 34f;
        public float de = 6.5f, pana = 19f;
        public int ordineBaza = 5000;
        [Tooltip("Pe o hartă: în fața caselor de mai sus și în spatele celor de mai jos, după linia temeliei fiecăreia (AdancimeHarta).")]
        public bool peHarta;
        AdancimeHarta m_Adancime;

        class Gaina
        {
            public Transform t;
            public SpriteRenderer s;
            public Fel f;
            public Vector2 poz, tinta;
            public float asteapta, ciugulit, faza;
            public bool merge;
        }

        readonly List<Gaina> m_G = new List<Gaina>();
        float m_A = -1f;

        static Vector2 Lume(Vector2 px) => new Vector2(px.x / 100f - 9.6f, 5.4f - px.y / 100f);

        Vector2 Undeva()
        {
            if (zona.Count < 3) return mijloc + new Vector2(Random.Range(-0.5f, 0.5f) * marime.x, Random.Range(-0.5f, 0.5f) * marime.y);
            Vector2 min = zona[0], max = zona[0];
            foreach (var p in zona) { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
            for (int i = 0; i < 200; i++)
            {
                var p = new Vector2(Random.Range(min.x, max.x), Random.Range(min.y, max.y));
                if (Inauntru(p)) return p;
            }
            return zona[0];
        }

        bool Inauntru(Vector2 p)
        {
            if (zona.Count < 3) return Mathf.Abs(p.x - mijloc.x) <= marime.x / 2f && Mathf.Abs(p.y - mijloc.y) <= marime.y / 2f;
            bool in_ = false;
            for (int i = 0, j = zona.Count - 1; i < zona.Count; j = i++)
                if ((zona[i].y > p.y) != (zona[j].y > p.y) &&
                    p.x < (zona[j].x - zona[i].x) * (p.y - zona[i].y) / (zona[j].y - zona[i].y) + zona[i].x)
                    in_ = !in_;
            return in_;
        }

        /// <summary>The whole way from a to b stays inside (checked every few pixels).</summary>
        bool DrumInauntru(Vector2 a, Vector2 b)
        {
            int n = Mathf.CeilToInt((b - a).magnitude / 6f);
            for (int i = 1; i <= n; i++)
                if (!Inauntru(Vector2.Lerp(a, b, i / (float)n))) return false;
            return true;
        }

        void Start()
        {
            for (int i = 0; i < cate && feluri.Count > 0; i++)
            {
                var go = new GameObject("Gaina");
                go.transform.SetParent(transform, false);
                var s = go.AddComponent<SpriteRenderer>();
                var f = feluri[i % feluri.Count];
                s.sprite = f.sta;
                float sc = inaltime / 100f / Mathf.Max(0.01f, f.sta.bounds.size.y) * Random.Range(0.92f, 1.05f);
                go.transform.localScale = new Vector3(sc, sc, 1f);
                var g = new Gaina { t = go.transform, s = s, f = f, poz = Undeva(), asteapta = Random.Range(0f, 3f), faza = Random.value * 5f };
                g.tinta = g.poz;
                m_G.Add(g);
            }
        }

        void Update()
        {
            float tinta = TimpSat.Intre(TimpSat.Ora, de, pana) && TimpSat.Noapte < 0.5f && TimpSat.Ploaie < 0.3f ? 1f : 0f;
            m_A = m_A < 0f ? tinta : Mathf.MoveTowards(m_A, tinta, Time.deltaTime / 2f);
            var lumina = Color.Lerp(Color.white, new Color(0.45f, 0.48f, 0.65f), TimpSat.Noapte);
            foreach (var g in m_G)
            {
                if (g.merge)
                {
                    var d = g.tinta - g.poz;
                    float pas = 38f * (inaltime / 46f) * Time.deltaTime;   // px/s, slower for smaller birds
                    if (d.magnitude <= pas)
                    {
                        g.poz = g.tinta;
                        g.merge = false;
                        g.asteapta = Random.Range(1.5f, 5f);
                    }
                    else g.poz += d.normalized * pas;
                    g.s.flipX = d.x < 0f;
                    g.faza += Time.deltaTime * 14f;
                    g.s.sprite = g.f.sta;
                }
                else
                {
                    g.asteapta -= Time.deltaTime;
                    // pecks in short bursts while it stands
                    g.ciugulit -= Time.deltaTime;
                    if (g.ciugulit <= -Random.Range(0.4f, 1.4f)) g.ciugulit = Random.Range(0.12f, 0.25f);
                    g.s.sprite = g.ciugulit > 0f ? g.f.ciuguleste : g.f.sta;
                    if (g.asteapta <= 0f)
                    {
                        // a few steps somewhere, never out of its patch (nor across its edge on the way)
                        g.asteapta = Random.Range(0.5f, 1.5f);
                        for (int i = 0; i < 12; i++)
                        {
                            var t = g.poz + Random.insideUnitCircle * new Vector2(140f, 35f) * (inaltime / 46f);
                            if (!DrumInauntru(g.poz, t)) continue;
                            g.tinta = t;
                            g.merge = true;
                            break;
                        }
                    }
                }
                float bob = g.merge ? Mathf.Abs(Mathf.Sin(g.faza)) * 1.5f : 0f;
                var w = Lume(g.poz + new Vector2(0f, -bob));
                g.t.position = new Vector3(w.x, w.y, 0f);
                if (peHarta)
                {
                    int o = 100 + Mathf.RoundToInt(g.poz.y / 1080f * 1000f) * 10 + 4;
                    if (m_Adancime == null) m_Adancime = GetComponentInParent<AdancimeHarta>();
                    g.s.sortingOrder = m_Adancime != null ? m_Adancime.Ordine(g.poz, inaltime, inaltime, o) : o;
                }
                else g.s.sortingOrder = ordineBaza + Mathf.RoundToInt(g.poz.y);
                var c = lumina;
                c.a = m_A;
                g.s.color = c;
                g.s.enabled = m_A > 0.002f;
            }
        }
    }
}
