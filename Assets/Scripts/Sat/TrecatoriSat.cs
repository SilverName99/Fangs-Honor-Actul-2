using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Villagers going about their day on the paths the author drew in the village editor (Tools/img/sat_editor.py):
    /// each walks a path from one end to the other, in either direction, fading in at the end it comes from and out at
    /// the one it goes to (a door, the gate, the edge of the picture). They walk without hopping: the picture is drawn
    /// mid-stride and the shader FangsHonor/Mers closes and opens the stride at each step, as far as they move, with the
    /// body a little higher when the feet are together. Smaller further up the picture, by the two sizes the author set
    /// (near and far); on a map, hidden behind the houses that stand in front of them. By day; fewer in the evening and
    /// in the rain; at night they go home.
    /// </summary>
    public class TrecatoriSat : MonoBehaviour
    {
        [Serializable]
        public class Drum
        {
            public string nume;
            [Tooltip("Punctele, în pixeli pe imaginea de 1920×1080.")]
            public List<Vector2> puncte = new List<Vector2>();
            [Tooltip("Câți merg pe el deodată, ziua.")]
            public int cati = 2;
        }

        [Serializable]
        public class Om
        {
            public Sprite sprite;
            [Tooltip("Mersul (Tools/img/trecatori.py): mijlocul dintre picioare, jumătatea pasului, șoldul, banda picioarelor.")]
            public float mijloc = 0.5f, pas = 0.15f, sold = 0.46f, banda = 0.4f;
            [Tooltip("Două picioare, care trec unul pe lângă altul la fiecare pas; altfel o fustă lungă, al cărei pas doar se strânge și se deschide.")]
            public bool picioare = true;
        }

        public List<Drum> drumuri = new List<Drum>();
        public List<Om> oameni = new List<Om>();
        public Sprite umbra;
        public Material mers;

        [Tooltip("Mărimea unui om jos (aproape) și sus (departe): y-ul tălpilor și înălțimea, în pixeli pe imaginea de 1920×1080.")]
        public Vector2 aproape = new Vector2(1000f, 40f), departe = new Vector2(300f, 24f);
        [Tooltip("Cât merge un om într-o secundă, din înălțimea lui (un om merge cam 0,8 din înălțimea lui pe secundă).")]
        public float viteza = 0.7f;
        [Tooltip("Cât înaintează la un pas, din înălțimea lui.")]
        public float lungimePas = 0.42f;
        public float de = 6f, pana = 21.5f;
        [Tooltip("Pe o hartă: ascunși după casele din fața lor, ca piesele. Altfel, la ordinea de mai jos.")]
        public bool peHarta;
        public int ordine = 15;
        [Tooltip("Pe hartă, jos, unde imaginea e estompată (cerut de autor: și oamenii de acolo): de la ce y (pixeli pe imaginea de 1920×1080) începe, unde e cel mai tare și cât de tare (pixeli).")]
        public Vector3 estompare = new Vector3(735f, 940f, 4.5f);

        class Trecator
        {
            public Transform t, corp;
            public SpriteRenderer s, u;
            public Om om;
            public Drum drum;
            public List<Vector2> cale;
            public float[] dist;
            public float d, viteza, alfa, abatere;
            public bool pleaca;
        }

        readonly List<Trecator> m_T = new List<Trecator>();
        readonly Dictionary<Drum, float> m_Urmatorul = new Dictionary<Drum, float>();
        MaterialPropertyBlock m_Bloc;
        AdancimeHarta m_Adancime;
        static readonly int k_Pas = Shader.PropertyToID("_Pas"), k_Banda = Shader.PropertyToID("_Banda"), k_Estompare = Shader.PropertyToID("_Estompare");

        static Vector2 Lume(Vector2 px) => new Vector2(px.x / 100f - 9.6f, 5.4f - px.y / 100f);

        /// <summary>A person's height at a height on the picture (in pixels), between the two the author set.</summary>
        public float Inaltime(float y)
        {
            float t = Mathf.Approximately(aproape.x, departe.x) ? 0f : (y - aproape.x) / (departe.x - aproape.x);
            return Mathf.Max(departe.y * 0.4f, Mathf.LerpUnclamped(aproape.y, departe.y, t));
        }

        void OnEnable()
        {
            m_Bloc ??= new MaterialPropertyBlock();
            // the view is opened again: some are already on their way, wherever they would be by now
            foreach (var t in m_T) if (t.t != null) Destroy(t.t.gameObject);
            m_T.Clear();
            m_Urmatorul.Clear();
            if (!Zi()) return;
            foreach (var d in drumuri)
            {
                int n = Cati(d);
                for (int i = 0; i < n; i++)
                    if (UnityEngine.Random.value < 0.75f) Nou(d, UnityEngine.Random.Range(0.08f, 0.92f));
                m_Urmatorul[d] = UnityEngine.Random.Range(1f, 6f);
            }
        }

        bool Zi() => TimpSat.Intre(TimpSat.Ora, de, pana) && TimpSat.Noapte < 0.6f;

        /// <summary>How many on a path now: all by day, half in the evening, a third in the rain.</summary>
        int Cati(Drum d)
        {
            float k = 1f;
            if (TimpSat.Foc > 0.5f) k *= 0.5f;
            if (TimpSat.Ploaie > 0.3f) k *= 0.34f;
            return Mathf.Max(d.cati > 0 ? 1 : 0, Mathf.RoundToInt(d.cati * k));
        }

        void Update()
        {
            bool zi = Zi();
            foreach (var d in drumuri)
            {
                if (!zi) break;
                m_Urmatorul.TryGetValue(d, out float pana_);
                pana_ -= Time.deltaTime;
                if (pana_ <= 0f)
                {
                    if (m_T.FindAll(x => x.drum == d && !x.pleaca).Count < Cati(d)) Nou(d, 0f);
                    pana_ = UnityEngine.Random.Range(3f, 11f);
                }
                m_Urmatorul[d] = pana_;
            }

            for (int i = m_T.Count - 1; i >= 0; i--)
            {
                var t = m_T[i];
                if (!zi) t.pleaca = true;
                float h = Inaltime(PeImagine(t).y);
                float graba = TimpSat.Ploaie > 0.3f ? 1.3f : 1f;     // in the rain they hurry
                t.d += t.viteza * h * graba * Time.deltaTime;
                float lung = t.dist[t.dist.Length - 1];
                float capat = Mathf.Min(t.d, lung - t.d);
                float tinta = t.pleaca ? 0f : Mathf.Clamp01(capat / Mathf.Max(1f, h * 0.6f));
                t.alfa = Mathf.MoveTowards(t.alfa, tinta, Time.deltaTime / (t.pleaca ? 1.5f : 0.35f));
                if (t.d >= lung || (t.pleaca && t.alfa <= 0f))
                {
                    Destroy(t.t.gameObject);
                    m_T.RemoveAt(i);
                    continue;
                }
                Pune(t);
            }
        }

        Vector2 PeImagine(Trecator t)
        {
            int k = 1;
            while (k < t.dist.Length - 1 && t.dist[k] < t.d) k++;
            float u = Mathf.InverseLerp(t.dist[k - 1], t.dist[k], t.d);
            return Vector2.Lerp(t.cale[k - 1], t.cale[k], u);
        }

        void Pune(Trecator t)
        {
            int k = 1;
            while (k < t.dist.Length - 1 && t.dist[k] < t.d) k++;
            var dir = t.cale[k] - t.cale[k - 1];
            var px = PeImagine(t);
            px.y += t.abatere;
            float h = Inaltime(px.y);

            // the stride closes and opens again at each step, as far as they have walked
            // at each step, as far as they have walked: two legs pass each other (one step: they change places), a skirt
            // closes and opens; the body a little higher when the feet are together
            float pasi = t.d / Mathf.Max(1f, h * lungimePas);
            float cat, sus;
            if (t.om.picioare)
            {
                cat = t.om.pas * (1f - Mathf.Cos(pasi * Mathf.PI));
                float s = Mathf.Sin(pasi * Mathf.PI);
                sus = s * s;
            }
            else
            {
                sus = 0.5f - 0.5f * Mathf.Cos(pasi * Mathf.PI * 2f);
                cat = sus * t.om.pas * 0.8f;
            }
            var p = Lume(px);
            t.t.position = new Vector3(p.x, p.y, 0f);
            float sc = h / 100f / Mathf.Max(0.001f, t.s.sprite.bounds.size.y);
            t.t.localScale = new Vector3(sc, sc, 1f);
            t.corp.localPosition = new Vector3(0f, sus * h * 0.012f / 100f / sc, 0f);
            t.s.flipX = dir.x < 0f;

            t.s.GetPropertyBlock(m_Bloc);
            m_Bloc.SetVector(k_Pas, new Vector4(cat, t.om.picioare ? 1f : 0f, t.om.sold, t.om.mijloc));   // flipped, the uv stay
            m_Bloc.SetFloat(k_Banda, t.om.banda);
            // near the bottom of the map the picture is blurred, and so are they (asked by the author)
            float est = peHarta && estompare.z > 0f ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(estompare.x, estompare.y, px.y)) * estompare.z : 0f;
            var marime = t.s.sprite.bounds.size;
            float ev = est / Mathf.Max(1f, h), eu = ev * marime.y / Mathf.Max(0.001f, marime.x);
            m_Bloc.SetVector(k_Estompare, new Vector4(eu, ev, 0f, 0f));
            t.s.SetPropertyBlock(m_Bloc);

            int o = ordine;
            if (peHarta)
            {
                // in front of the houses whose foundation is above their feet, behind the others (AdancimeHarta)
                o = 100 + Mathf.RoundToInt(px.y / 1080f * 1000f) * 10 + 5;
                if (m_Adancime == null) m_Adancime = GetComponentInParent<AdancimeHarta>();
                if (m_Adancime != null) o = m_Adancime.Ordine(px, h * 0.5f, h, o);
            }
            t.s.sortingOrder = o;
            t.u.sortingOrder = o - 1;
            // (nothing lights them, FangsHonor/Mers: they take the hour's and the weather's light by themselves, as the ground does)
            var l = TimpSat.Lumina;
            var c = new Color(l.r, l.g, l.b) * Color.Lerp(Color.white, new Color(0.42f, 0.45f, 0.62f), TimpSat.Noapte);
            c.a = t.alfa;
            t.s.color = c;
            t.u.color = new Color(0f, 0f, 0f, 0.3f * t.alfa * (1f - TimpSat.Acoperit * 0.6f) / (1f + est * 0.15f));
        }

        void Nou(Drum drum, float undeLaStart)
        {
            if (drum.puncte.Count < 2 || oameni.Count == 0) return;
            var cale = new List<Vector2>(drum.puncte);
            if (UnityEngine.Random.value < 0.5f) cale.Reverse();
            var dist = new float[cale.Count];
            for (int i = 1; i < cale.Count; i++) dist[i] = dist[i - 1] + (cale[i] - cale[i - 1]).magnitude;
            if (dist[dist.Length - 1] < 1f) return;

            var om = oameni[UnityEngine.Random.Range(0, oameni.Count)];
            var go = new GameObject("Trecator");
            go.transform.SetParent(transform, false);
            var corp = new GameObject("Corp").transform;
            corp.SetParent(go.transform, false);
            var s = corp.gameObject.AddComponent<SpriteRenderer>();
            s.sprite = om.sprite;
            if (mers != null) s.sharedMaterial = mers;
            var um = new GameObject("Umbra");
            um.transform.SetParent(go.transform, false);
            var u = um.AddComponent<SpriteRenderer>();
            u.sprite = umbra;
            float latime = s.sprite.bounds.size.x * 0.55f;
            if (umbra != null)
                um.transform.localScale = new Vector3(latime / Mathf.Max(0.001f, umbra.bounds.size.x), latime * 0.28f / Mathf.Max(0.001f, umbra.bounds.size.y), 1f);
            var t = new Trecator
            {
                t = go.transform, corp = corp, s = s, u = u, om = om, drum = drum, cale = cale, dist = dist,
                viteza = viteza * UnityEngine.Random.Range(0.85f, 1.15f),
                abatere = UnityEngine.Random.Range(-1f, 1f) * 4f,     // not all on the very line the author drew
                d = undeLaStart * dist[dist.Length - 1],
                alfa = undeLaStart > 0f ? 1f : 0f,
            };
            m_T.Add(t);
            Pune(t);
        }
    }
}
