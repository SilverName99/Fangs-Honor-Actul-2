using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Villagers going about their day on the village's paths, and now and then the cart: each walks a path from one
    /// end to the other (or back), bobbing at each step, smaller further up the map, faded in and out at the ends, and
    /// hidden behind the houses that stand in front of it. By day and in the evening; at night the paths are empty.
    /// </summary>
    public class TrecatoriSat : MonoBehaviour
    {
        [Serializable]
        public class Drum
        {
            public string nume;
            [Tooltip("Punctele, în pixeli pe imaginea de 1920×1080.")]
            public List<Vector2> puncte = new List<Vector2>();
        }

        public List<Drum> drumuri = new List<Drum>();
        public List<Sprite> oameni = new List<Sprite>();
        public Sprite caruta, umbra;
        [Tooltip("Drumul căruței (numele).")]
        public string drumCaruta;
        public float inaltimeOm = 36f, inaltimeCaruta = 64f;
        public float vitezaOm = 20f, vitezaCaruta = 26f;
        public int cati = 5;
        public float de = 6.5f, pana = 20.5f;
        [Tooltip("Cât așteaptă căruța între două drumuri, în secunde.")]
        public Vector2 pauzaCaruta = new Vector2(50f, 100f);

        class Trecator
        {
            public Transform t;
            public SpriteRenderer s, u;
            public List<Vector2> cale;
            public float[] dist;
            public float d, viteza, faza, inaltime, alfa = 0f;
            public bool caruta, pleaca;
        }

        readonly List<Trecator> m_T = new List<Trecator>();
        float m_Urmatorul = 1f, m_Caruta = 20f;

        static Vector2 Lume(Vector2 px) => new Vector2(px.x / 100f - 9.6f, 5.4f - px.y / 100f);

        void Start()
        {
            // a few already on their way at start
            for (int i = 0; i < cati - 2; i++) Nou(false, UnityEngine.Random.Range(0.1f, 0.8f));
        }

        void Update()
        {
            bool zi = TimpSat.Intre(TimpSat.Ora, de, pana) && TimpSat.Noapte < 0.6f;
            m_Urmatorul -= Time.deltaTime;
            m_Caruta -= Time.deltaTime;
            int oameniPeDrum = m_T.FindAll(x => !x.caruta).Count;
            if (zi && m_Urmatorul <= 0f && oameniPeDrum < cati)
            {
                Nou(false, 0f);
                m_Urmatorul = UnityEngine.Random.Range(3f, 9f);
            }
            if (zi && m_Caruta <= 0f && caruta != null && !m_T.Exists(x => x.caruta))
            {
                Nou(true, 0f);
                m_Caruta = UnityEngine.Random.Range(pauzaCaruta.x, pauzaCaruta.y);
            }

            var noapte = Color.Lerp(Color.white, new Color(0.36f, 0.4f, 0.6f), TimpSat.Noapte);
            for (int i = m_T.Count - 1; i >= 0; i--)
            {
                var t = m_T[i];
                t.d += t.viteza * Time.deltaTime;
                float lung = t.dist[t.dist.Length - 1];
                if (!zi) t.pleaca = true;
                float capat = Mathf.Min(t.d, lung - t.d);
                float tinta = t.pleaca ? 0f : Mathf.Clamp01(capat / 0.3f);
                t.alfa = Mathf.MoveTowards(t.alfa, tinta, Time.deltaTime / (t.pleaca ? 1.5f : 0.4f));
                if (t.d >= lung || (t.pleaca && t.alfa <= 0f))
                {
                    Destroy(t.t.gameObject);
                    m_T.RemoveAt(i);
                    continue;
                }
                Pune(t, noapte);
            }
        }

        void Pune(Trecator t, Color noapte)
        {
            int k = 1;
            while (k < t.dist.Length - 1 && t.dist[k] < t.d) k++;
            float u = Mathf.InverseLerp(t.dist[k - 1], t.dist[k], t.d);
            var p = Vector2.Lerp(t.cale[k - 1], t.cale[k], u);
            var dir = t.cale[k] - t.cale[k - 1];
            float ypx = (5.4f - p.y) * 100f;
            // smaller further up the map
            float h = t.inaltime * (0.72f + 0.5f * ypx / 1080f) / 100f;
            t.faza += Time.deltaTime * (t.caruta ? 6f : 9f);
            float pas = t.caruta ? Mathf.Abs(Mathf.Sin(t.faza)) * 0.006f : Mathf.Abs(Mathf.Sin(t.faza)) * 0.022f;
            t.t.position = new Vector3(p.x, p.y, 0f);
            float sc = h / Mathf.Max(0.001f, t.s.sprite.bounds.size.y);
            t.t.localScale = new Vector3(sc, sc, 1f);
            t.s.transform.localPosition = new Vector3(0f, pas / sc, 0f);
            t.s.flipX = dir.x < 0f;
            // in front of the houses lower on the map, behind those higher up (as the pieces are ordered)
            int ordine = 100 + Mathf.RoundToInt(ypx / 1080f * 1000f) * 10 + 5;
            t.s.sortingOrder = ordine;
            t.u.sortingOrder = ordine - 1;
            var c = noapte;
            c.a = t.alfa;
            t.s.color = c;
            t.u.color = new Color(0f, 0f, 0f, 0.35f * t.alfa);
        }

        void Nou(bool esteCaruta, float undeLaStart)
        {
            if (drumuri.Count == 0 || (!esteCaruta && oameni.Count == 0)) return;
            var drum = esteCaruta ? drumuri.Find(x => x.nume == drumCaruta) ?? drumuri[0] : drumuri[UnityEngine.Random.Range(0, drumuri.Count)];
            var cale = new List<Vector2>();
            foreach (var px in drum.puncte) cale.Add(Lume(px));
            if (UnityEngine.Random.value < 0.5f) cale.Reverse();
            // not all on the very middle of the path
            var abatere = new Vector2(0f, UnityEngine.Random.Range(-0.06f, 0.06f));
            for (int i = 0; i < cale.Count; i++) cale[i] += abatere;
            var dist = new float[cale.Count];
            for (int i = 1; i < cale.Count; i++) dist[i] = dist[i - 1] + (cale[i] - cale[i - 1]).magnitude;

            var go = new GameObject(esteCaruta ? "Caruta" : "Satean");
            go.transform.SetParent(transform, false);
            var corp = new GameObject("Corp");
            corp.transform.SetParent(go.transform, false);
            var s = corp.AddComponent<SpriteRenderer>();
            s.sprite = esteCaruta ? caruta : oameni[UnityEngine.Random.Range(0, oameni.Count)];
            var um = new GameObject("Umbra");
            um.transform.SetParent(go.transform, false);
            var u = um.AddComponent<SpriteRenderer>();
            u.sprite = umbra;
            float latime = s.sprite.bounds.size.x * (esteCaruta ? 0.8f : 0.6f);
            um.transform.localScale = new Vector3(latime / Mathf.Max(0.001f, umbra.bounds.size.x), latime * 0.3f / Mathf.Max(0.001f, umbra.bounds.size.y), 1f);
            var t = new Trecator
            {
                t = go.transform, s = s, u = u, cale = cale, dist = dist, caruta = esteCaruta,
                viteza = (esteCaruta ? vitezaCaruta : vitezaOm * UnityEngine.Random.Range(0.8f, 1.2f)) / 100f,
                inaltime = esteCaruta ? inaltimeCaruta : inaltimeOm * UnityEngine.Random.Range(0.92f, 1.06f),
                faza = UnityEngine.Random.value * 6f, d = undeLaStart * dist[dist.Length - 1],
            };
            t.alfa = undeLaStart > 0f ? 1f : 0f;
            m_T.Add(t);
            Pune(t, Color.white);
        }
    }
}
