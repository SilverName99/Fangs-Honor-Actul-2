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
        public int cate = 4;
        public float inaltime = 34f;
        public float de = 6.5f, pana = 19f;
        public int ordineBaza = 5000;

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

        Vector2 Undeva() => mijloc + new Vector2(Random.Range(-0.5f, 0.5f) * marime.x, Random.Range(-0.5f, 0.5f) * marime.y);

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
                        var t = g.poz + Random.insideUnitCircle * new Vector2(140f, 35f) * (inaltime / 46f);
                        t.x = Mathf.Clamp(t.x, mijloc.x - marime.x / 2f, mijloc.x + marime.x / 2f);
                        t.y = Mathf.Clamp(t.y, mijloc.y - marime.y / 2f, mijloc.y + marime.y / 2f);
                        g.tinta = t;
                        g.merge = true;
                    }
                }
                float bob = g.merge ? Mathf.Abs(Mathf.Sin(g.faza)) * 1.5f : 0f;
                var w = Lume(g.poz + new Vector2(0f, -bob));
                g.t.position = new Vector3(w.x, w.y, 0f);
                g.s.sortingOrder = ordineBaza + Mathf.RoundToInt(g.poz.y);
                var c = lumina;
                c.a = m_A;
                g.s.color = c;
                g.s.enabled = m_A > 0.002f;
            }
        }
    }
}
