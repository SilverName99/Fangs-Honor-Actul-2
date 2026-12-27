using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Soft patches sliding slowly over the village with the wind: the shadows of clouds by day (dark, over the ground
    /// and the houses alike, faded in the morning and evening, gone at night), or the morning mist (a thin pale strip along
    /// the bottom of the picture, off the houses and the people, lifting as the sun climbs: decided by the author, 27 December 2026).
    /// </summary>
    public class NoriSat : MonoBehaviour
    {
        public enum Fel { Umbre, Ceata }

        public Fel fel;
        public Sprite nor;
        [Range(0f, 1f)] public float tarie = 0.16f;
        [Tooltip("Viteza vântului, în pixeli pe secundă (la 1080).")]
        public float vant = 14f;
        public int cati = 4;
        public int ordine = 29000;
        [Tooltip("Ceața: între ce ore se vede (se ridică spre sfârșit).")]
        public float de = 5f, pana = 10f;
        [Tooltip("Între ce înălțimi stă (pixeli pe imaginea de 1920×1080, de sus).")]
        public Vector2 zonaY = new Vector2(0f, 1080f);

        readonly List<SpriteRenderer> m_N = new List<SpriteRenderer>();

        float Y() => 5.4f - Random.Range(zonaY.x, zonaY.y) / 100f;

        void Start()
        {
            for (int i = 0; i < cati; i++)
            {
                var go = new GameObject(fel == Fel.Ceata ? "Ceata" : "Umbra norului");
                go.transform.SetParent(transform, false);
                var s = go.AddComponent<SpriteRenderer>();
                s.sprite = nor;
                s.sortingOrder = ordine;
                float w = fel == Fel.Ceata ? Random.Range(8f, 13f) : Random.Range(7f, 11f);   // units: 100 px each
                float h = w * (fel == Fel.Ceata ? Random.Range(0.18f, 0.3f) : Random.Range(0.45f, 0.6f));
                go.transform.localScale = new Vector3(w / nor.bounds.size.x, h / nor.bounds.size.y, 1f);
                go.transform.position = new Vector3(-12f + i * (24f / cati) + Random.Range(-1.5f, 1.5f), Y(), 0f);
                s.flipX = Random.value < 0.5f;
                m_N.Add(s);
            }
        }

        void Update()
        {
            float ora = TimpSat.Ora;
            float cat;
            if (fel == Fel.Ceata)
            {
                // thickest at dawn, lifting towards the end, none at night
                if (!TimpSat.Intre(ora, de, pana)) cat = 0f;
                else
                {
                    float t = Mathf.InverseLerp(de, pana, ora < de ? ora + 24f : ora);
                    cat = Mathf.Clamp01(t / 0.15f) * Mathf.Clamp01((1f - t) / 0.6f);
                }
                cat *= 1f - TimpSat.Noapte;
            }
            else cat = Mathf.Clamp01(Mathf.Min((ora - 6f) / 3f, (19.5f - ora) / 3f)) * (1f - TimpSat.Noapte) * (1f - TimpSat.Acoperit);

            // the mist's patch is white (ceata.png; the clouds' is black: tinted, it stayed a shadow) and unlit: it takes
            // the light's colour, or it would shine by itself at dawn
            var c = fel == Fel.Ceata ? new Color(0.93f, 0.93f, 0.96f) * Color.Lerp(Color.white, TimpSat.Lumina, 0.8f) : new Color(0.05f, 0.04f, 0.06f);
            foreach (var s in m_N)
            {
                var p = s.transform.position;
                p.x += vant / 100f * Time.deltaTime;
                if (p.x > 15f)
                {
                    p.x = -15f;
                    p.y = Y();
                }
                s.transform.position = p;
                c.a = tarie * cat;
                s.color = c;
                s.enabled = cat > 0.01f;
            }
        }
    }
}
