using System.Collections.Generic;
using FangsHonor.Interfata;
using FangsHonor.Personaje;
using FangsHonor.Test;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The shadows of those who walk on the close road: a soft spot under each foot, paler while the foot is in the air, one
    /// under the body and, by day with the sun out, a long one, longer in the morning and in the evening, behind them (on all
    /// the roads the light is painted low over the horizon they walk towards). They follow the feet's bones of the drawing
    /// that is seen, so they are right in the walk, in standing and between the two. They lie over the ground and its puddles
    /// and under the fog that drifts along the road, outside the walkers' own sorting groups.
    /// </summary>
    public class UmbreleGrupului : MonoBehaviour
    {
        const int k_Ordine = -18;   // the ground is at -20, the puddles at -19, the road's fog at -17 (FundalBuilder)

        class Om
        {
            public Transform radacina;
            public Desene desene;
            public readonly Dictionary<GameObject, Transform[]> talpi = new Dictionary<GameObject, Transform[]>();
            public SpriteRenderer soare, trup;
            public SpriteRenderer[] picior = new SpriteRenderer[2];
            public Transform[] copite;   // the four of an animal with its riders on it; null: a man's two feet
        }

        readonly List<Om> m_Oameni = new List<Om>();
        Sprite m_Pata;

        /// <summary>The bridge or the ford they are at (null = none): the ground rises under them there, and in the water they
        /// throw no shadow.</summary>
        [System.NonSerialized] public TrecereaApei apa;

        /// <summary>Everyone in the group gets his shadows.</summary>
        public void Pune(List<TestMers> grup)
        {
            m_Pata = Pata();
            foreach (var t in grup)
            {
                var o = new Om { radacina = t.transform, desene = t.GetComponent<Desene>() };
                o.soare = Una("Umbra: soarele");
                o.trup = Una("Umbra: trupul");
                var copite = System.Array.FindAll(t.GetComponentsInChildren<Transform>(true), x => x.name.StartsWith("copita_"));
                if (copite.Length == 4)
                {
                    o.copite = copite;
                    o.picior = new SpriteRenderer[4];
                }
                for (int i = 0; i < o.picior.Length; i++) o.picior[i] = Una("Umbra: talpa");
                m_Oameni.Add(o);
            }
        }

        void LateUpdate()
        {
            float ora = TimpSat.Ora, acoperit = TimpSat.Acoperit;
            float sus = Mathf.Clamp01(1f - Mathf.Abs(ora - 13f) / 6f);   // how high the sun is
            float soare = Mathf.Clamp01((ora - 6f) / 1.5f) * Mathf.Clamp01((19.5f - ora) / 1.5f) * (1f - acoperit);
            float lung = Mathf.Lerp(4.6f, 1f, sus);
            foreach (var o in m_Oameni)
            {
                float jos = o.radacina.position.y, scara = o.radacina.lossyScale.y, aici = o.radacina.position.x;
                float uscat = apa != null ? 1f - Mathf.Clamp01(apa.Adancime(aici) / 0.4f) : 1f;
                float Jos(float x) => apa != null ? jos + apa.Diferenta(aici, x) : jos;
                float st = float.MaxValue, dr = float.MinValue;
                for (int i = 0; i < o.picior.Length; i++)
                {
                    var p = o.copite != null ? Copita(o.copite[i]) : Talpa(o, i);
                    st = Mathf.Min(st, p.x);
                    dr = Mathf.Max(dr, p.x);
                    // the ankle is half a unit over the sole while the foot is on the ground, an animal's fetlock up to 0.8
                    float inalt = (p.y - Jos(p.x)) / scara;
                    float saltat = Mathf.Clamp01(o.copite != null ? (inalt - 0.8f) / 0.3f : (inalt - 0.6f) / 0.9f);
                    Pune(o.picior[i], p.x, Jos(p.x), 1.25f * scara, 0.34f, 0.5f * (1f - 0.8f * saltat) * uscat);
                }
                float mijloc = (st + dr) / 2f, lat = dr - st + 1.5f * scara;
                Pune(o.soare, mijloc - lung / 2f, jos, lat + lung, 0.7f, Mathf.Lerp(0.24f, 0.34f, sus) * soare * uscat);
                Pune(o.trup, mijloc, jos, lat, 0.6f, 0.32f * (1f - 0.15f * acoperit) * uscat);
            }
        }

        static void Pune(SpriteRenderer s, float x, float jos, float lat, float inalt, float tarie)
        {
            s.enabled = tarie > 0.004f;
            s.transform.position = new Vector3(x, jos + 0.05f, 0f);
            s.transform.localScale = new Vector3(lat, inalt, 1f);
            s.color = new Color(0f, 0f, 0f, FonturiActul1.Voal(tarie));   // as dark as it would look in Photoshop
        }

        // where a foot is: over the middle of its sole, at the height of its ankle (between two drawings, on the way from
        // one's to the other's)
        static Vector2 Talpa(Om o, int care)
        {
            var d = o.desene;
            if (d == null || d.Jos == null) return PeLoc(o, care);
            var p = Talpa(o, d.Jos, care);
            return d.Sus != null ? Vector2.Lerp(p, Talpa(o, d.Sus, care), d.Trecere) : p;
        }

        static Vector2 Talpa(Om o, GameObject desen, int care)
        {
            if (!o.talpi.TryGetValue(desen, out var t))
            {
                t = new Transform[2];
                foreach (var os in desen.GetComponentsInChildren<Transform>(true))
                    if (os.name == "laba_fata" || os.name == "cizma_fata") t[0] = os;
                    else if (os.name == "laba_spate" || os.name == "cizma_spate") t[1] = os;
                o.talpi[desen] = t;
            }
            // the bone goes from the ankle to the toes, along its x
            return t[care] != null ? (Vector2)t[care].position + new Vector2(t[care].right.x * 0.3f, 0f) : PeLoc(o, care);
        }

        // the same for a hoof: its bone goes from the fetlock to the hoof's tip
        static Vector2 Copita(Transform os) => (Vector2)os.position + new Vector2(os.right.x * 0.35f, 0f);

        static Vector2 PeLoc(Om o, int care) => (Vector2)o.radacina.position + new Vector2(care == 0 ? 0.6f : -0.6f, 0.5f);

        SpriteRenderer Una(string nume)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<SpriteRenderer>();
            s.sprite = m_Pata;
            s.sortingOrder = k_Ordine;
            return s;
        }

        // a soft round, one unit wide: full in the middle, gone at the edge
        static Sprite Pata()
        {
            const int w = 64;
            var tex = new Texture2D(w, w, TextureFormat.RGBA32, true) { name = "Umbra", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * w];
            for (int y = 0; y < w; y++)
                for (int x = 0; x < w; x++)
                {
                    float r = new Vector2((x + 0.5f) / w * 2f - 1f, (y + 0.5f) / w * 2f - 1f).magnitude;
                    px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * Mathf.SmoothStep(0f, 1f, (1f - r) / 0.8f)));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, w, w), new Vector2(0.5f, 0.5f), w);
        }

        void OnDestroy()
        {
            if (m_Pata == null) return;
            Destroy(m_Pata.texture);
            Destroy(m_Pata);
        }
    }
}
