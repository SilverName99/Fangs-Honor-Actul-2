using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Birds and bats over the village. Birds: now and then a small flock crosses the sky above the village by day, in
    /// a loose V, beating their wings and gliding. Bats: at dusk and at night, a few flit out of the forest, twisting
    /// this way and that, then go back. Dark shapes, drawn over everything on the map, coloured a little by the light.
    /// </summary>
    public class ZburatoareSat : MonoBehaviour
    {
        public enum Fel { Pasari, Lilieci }

        public Fel fel;
        public Sprite[] cadre = new Sprite[0];
        [Tooltip("Între ce ore zboară.")]
        public float de = 6f, pana = 19f;
        [Tooltip("Zona de cer în care trec (pixeli pe imaginea de 1920×1080): y de sus și de jos; la lilieci, locul din care ies.")]
        public Vector2 zona = new Vector2(40f, 260f);
        public Vector2 iesire = new Vector2(180f, 160f);
        [Tooltip("Cât așteaptă între două treceri, în secunde.")]
        public Vector2 pauza = new Vector2(10f, 28f);
        public float marime = 18f;
        public int ordine = 31000;
        [Tooltip("Se văd doar pe cer (masca cerului din vedere): prin spatele casei și al copacilor.")]
        public bool doarPeCer;

        class Zburator
        {
            public SpriteRenderer s;
            public Vector2 poz, vit;
            public float faza, viteza, viata;
        }

        readonly List<Zburator> m_Z = new List<Zburator>();
        float m_Urmatoarea = 3f;

        static Vector2 Lume(Vector2 px) => new Vector2(px.x / 100f - 9.6f, 5.4f - px.y / 100f);

        void Update()
        {
            m_Urmatoarea -= Time.deltaTime;
            bool acum = TimpSat.Intre(TimpSat.Ora, de, pana) && TimpSat.Acoperit < 0.4f;
            if (m_Urmatoarea <= 0f)
            {
                m_Urmatoarea = Random.Range(pauza.x, pauza.y);
                if (acum && m_Z.Count < 40)
                {
                    if (fel == Fel.Pasari) Stol();
                    else Lilieci();
                }
            }

            var culoare = Color.Lerp(new Color(0.12f, 0.1f, 0.09f), new Color(0.05f, 0.06f, 0.1f), TimpSat.Noapte);
            for (int i = m_Z.Count - 1; i >= 0; i--)
            {
                var z = m_Z[i];
                z.viata += Time.deltaTime;
                if (fel == Fel.Lilieci)
                {
                    // twisting flight, pulled back towards the forest after a while
                    float t = z.viata;
                    z.vit = Quaternion.Euler(0, 0, Mathf.Sin(t * 3.3f + z.faza) * 140f * Time.deltaTime) * z.vit;
                    if (t > 7f) z.vit = Vector2.Lerp(z.vit, (Lume(iesire) - z.poz).normalized * z.viteza, Time.deltaTime * 0.8f);
                }
                z.poz += z.vit * Time.deltaTime;
                z.faza += Time.deltaTime * (fel == Fel.Lilieci ? 14f : 1f);
                // birds beat their wings slowly a while (about twice a second, asked by the author: faster looked
                // comic), then glide with them still
                int k;
                if (fel == Fel.Pasari)
                {
                    float ciclu = Mathf.Repeat(z.faza, 4.2f);
                    k = ciclu < 1.8f ? new[] { 0, 1, 2, 1 }[(int)(Mathf.Repeat(z.faza * 2f, 1f) * 4f) % 4] : 1;
                }
                else k = (int)(Mathf.Repeat(z.faza, 1f) * 2f);
                z.s.sprite = cadre[Mathf.Clamp(k, 0, cadre.Length - 1)];
                z.s.flipX = z.vit.x < 0f;
                float apare = Mathf.Clamp01(z.viata / 0.8f);
                z.s.color = new Color(culoare.r, culoare.g, culoare.b, 0.9f * apare);
                z.s.transform.position = z.poz;
                bool afara = Mathf.Abs(z.poz.x) > 11f || z.poz.y > 6.5f || z.poz.y < -6.5f;
                bool inapoi = fel == Fel.Lilieci && z.viata > 9f && (z.poz - Lume(iesire)).magnitude < 0.3f;
                if (afara || inapoi || z.viata > 60f)
                {
                    Destroy(z.s.gameObject);
                    m_Z.RemoveAt(i);
                }
            }
        }

        Zburator Nou(Vector2 poz, Vector2 vit, float scara)
        {
            var go = new GameObject(fel == Fel.Pasari ? "Pasare" : "Liliac");
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<SpriteRenderer>();
            s.sprite = cadre[0];
            s.sortingOrder = ordine;
            if (doarPeCer) s.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            float px = marime * scara;
            go.transform.localScale = Vector3.one * (px / 100f) / Mathf.Max(0.01f, cadre[0].bounds.size.x);
            var z = new Zburator { s = s, poz = poz, vit = vit, faza = Random.value * 4f, viteza = vit.magnitude };
            m_Z.Add(z);
            return z;
        }

        void Stol()
        {
            bool spreDreapta = Random.value < 0.5f;
            float y = Random.Range(zona.x, zona.y);
            int n = Random.Range(3, 9);
            float viteza = Random.Range(0.9f, 1.4f);
            var dir = new Vector2(spreDreapta ? 1f : -1f, Random.Range(-0.12f, 0.12f)).normalized;
            var start = Lume(new Vector2(spreDreapta ? -60f : 1980f, y));
            for (int i = 0; i < n; i++)
            {
                // a loose V: each one behind and beside the one before
                int rand = (i + 1) / 2, parte = i % 2 == 0 ? 1 : -1;
                var off = -dir * rand * Random.Range(0.28f, 0.4f) + new Vector2(-dir.y, dir.x) * parte * rand * Random.Range(0.16f, 0.26f);
                Nou(start + off, dir * viteza * Random.Range(0.96f, 1.04f), Random.Range(0.8f, 1.15f));
            }
        }

        void Lilieci()
        {
            int n = Random.Range(1, 4);
            for (int i = 0; i < n; i++)
            {
                float u = Random.Range(-0.5f, 0.5f) * Mathf.PI;
                var v = new Vector2(Mathf.Cos(u), Mathf.Sin(u) * 0.6f) * Random.Range(1.2f, 1.8f);
                Nou(Lume(iesire) + Random.insideUnitCircle * 0.2f, v, Random.Range(0.8f, 1.1f));
            }
        }
    }
}
