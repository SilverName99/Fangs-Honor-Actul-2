using System.Collections.Generic;
using FangsHonor.Personaje;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// A torch: a painted stick (or, with no sprite, one drawn in code), a flame of particles and a flickering 2D point
    /// light. The stick's sprite has its pivot where the torch is held, <see cref="sub"/> of the way up. Either held in a
    /// character's hand (one hand bone per drawing; with Desene it goes from one hand to the other during a fade) or,
    /// with no hands, standing where it is placed (stuck in the ground). <see cref="aprinsa"/> lights it: 0 hides it
    /// (daytime), 1 burns fully (night); MomentulZilei sets it. A hand may have a fist (<see cref="Mana.pumn"/>, a picture of
    /// the hand closed on the handle, its pivot on the wrist): while the torch burns, the open hand of the drawing is hidden
    /// (its bone shrunk to nothing), the fist is drawn over the stick, and the torch turns with the hand.
    /// </summary>
    public class Torta : MonoBehaviour
    {
        [System.Serializable]
        public class Mana
        {
            [Tooltip("Desenul (copilul personajului) în care e mâna.")]
            public GameObject desen;

            [Tooltip("Osul mâinii.")]
            public Transform os;

            [Tooltip("Unde e apucată torța, în coordonatele osului (x de-a lungul lui).")]
            public Vector2 apucare = new Vector2(0.1f, 0f);

            [Tooltip("Pumnul strâns pe mâner (cu pivotul pe încheietură, cât desenul). Gol: mâna din desen, deschisă.")]
            public Sprite pumn;

            [Tooltip("Cu pumn: unghiul torței când mâna stă ca în desen; apoi se întoarce cu mâna, întocmai.")]
            public float unghi = -40f;

            [System.NonSerialized] public SpriteRenderer pumnDesenat;
        }

        [Tooltip("Mâinile care o țin, câte una pentru fiecare desen. Goală: torța stă unde e pusă (înfiptă în pământ).")]
        public List<Mana> maini = new List<Mana>();

        [Tooltip("Desenele personajului (pentru trecerea de la o mână la alta).")]
        public Desene desene;

        [Tooltip("Cât de aprinsă e: 0 = stinsă și ascunsă (ziua), 1 = arde de tot (noaptea).")]
        [Range(0f, 1f)] public float aprinsa = 1f;

        [Tooltip("Cât din lumina ei lasă vremea (1 = senin; pe ceață și pe ploaie, mai puțin: mai slabă și mai scurtă).")]
        [Range(0f, 1f)] public float vreme = 1f;

        [Header("Cum arată")]
        public SpriteRenderer bat;
        public ParticleSystem flacara;

        [Tooltip("Haloul de lumină din jurul flăcării (opțional).")]
        public ParticleSystem halou;
        public Light2D lumina;

        [Tooltip("Lungimea bățului, în unități.")]
        public float lungime = 2.4f;

        [Tooltip("Cât din băț e sub mână (sau în pământ), 0..1.")]
        [Range(0f, 1f)] public float sub = 0.25f;

        [Tooltip("Cât e aplecată, în grade (cu minus: vârful în dreapta).")]
        public float aplecare = -18f;

        [Tooltip("Cât din întoarcerea mâinii urmează torța (0 = stă dreaptă).")]
        [Range(0f, 1f)] public float urmeazaMana = 0.3f;

        [Header("Lumina")]
        public float intensitate = 3.5f;
        public float raza = 4.5f;

        [Tooltip("Cât pâlpâie lumina (0..1).")]
        [Range(0f, 1f)] public float palpaire = 0.25f;

        [Tooltip("Câte particule pe secundă are flacăra când arde de tot.")]
        public float particule = 70f;

        readonly Dictionary<Transform, float> m_Repaus = new Dictionary<Transform, float>();
        float m_Seed;
        Vector3 m_LuminaLocal;
        bool m_FaraMana;   // the drawing shown has no hand for it (e.g. the fighting stance, hands full): hidden

        void Awake()
        {
            m_Seed = Random.value * 100f;
            foreach (var m in maini)
            {
                if (m.os != null)
                    m_Repaus[m.os] = m.os.eulerAngles.z;
                if (m.pumn != null && m.os != null)
                {
                    var go = new GameObject("Pumn_" + (m.desen != null ? m.desen.name : m.os.name));
                    go.transform.SetParent(transform, false);
                    m.pumnDesenat = go.AddComponent<SpriteRenderer>();
                    m.pumnDesenat.sprite = m.pumn;
                    m.pumnDesenat.sortingOrder = (bat != null ? bat.sortingOrder : 100) + 10;   // over the stick
                    m.pumnDesenat.enabled = false;
                }
            }
            if (bat != null)
            {
                if (bat.sprite == null)
                    bat.sprite = Bat(lungime, sub);
                float s = lungime / Mathf.Max(0.001f, bat.sprite.bounds.size.y);   // the painted stick, as long as asked
                bat.transform.localScale = new Vector3(s, s, 1f);
            }
            float varf = lungime * (1f - sub);   // the top of the stick, above where it is held
            if (flacara != null)
                flacara.transform.localPosition = new Vector3(0f, varf - lungime * 0.06f, 0f);
            if (halou != null)
                halou.transform.localPosition = new Vector3(0f, varf + 0.2f, 0f);
            if (lumina != null)
                lumina.transform.localPosition = m_LuminaLocal = new Vector3(0f, varf + 0.1f, 0f);
        }

        /// <summary>The stick: 8×64 px of wood, wrapped in dark pitch-soaked cloth at the top; pivot where it is held.</summary>
        static Sprite Bat(float lungime, float sub)
        {
            const int w = 8, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "Torta_bat" };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w, edge = Mathf.Abs(u - 0.5f) * 2f;   // 0 in the middle, 1 at the sides
                bool cap = y >= h - 14;
                float shade = 1f - 0.45f * edge * edge;
                Color c = cap ? new Color(0.16f, 0.11f, 0.08f) * shade : new Color(0.42f, 0.28f, 0.16f) * shade;
                if (!cap && (y * 7 + x * 3) % 11 == 0) c *= 0.85f;                    // grain
                if (cap && (y % 4 == 0)) c *= 0.7f;                                   // the wrapping
                bool inside = cap ? edge < 1.01f : edge < 0.78f;                       // the cloth is thicker than the stick
                c.a = inside ? 1f : 0f;
                px[y * w + x] = c;
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, sub), h / lungime);
        }

        void LateUpdate()
        {
            Tine();
            Arde();
            Pumni();
        }

        Mana m_Jos, m_Sus;
        float m_Trecere;

        void OnDisable()
        {
            foreach (var m in maini)   // the open hands back as drawn
                if (m.pumnDesenat != null && m.os != null)
                    m.os.localScale = Vector3.one;
        }

        // How much of it there is. Under a tenth, nothing at all: the hour has a little of the night's fire until half past
        // seven, and with so little of it the stick and the fist were as good as unseen, but the open hand was already hidden and
        // a spark or two still glowed (with the group held at dawn: a glow on the chest, an arm with no hand).
        float Arsa => m_FaraMana ? 0f : Mathf.InverseLerp(0.1f, 1f, aprinsa);

        // the stick and the fist are whole soon after it is lit
        const float k_Intreaga = 8f;

        // While it burns, the hands that have a fist hide their open hand (the bone shrunk: what is skinned to it
        // goes to the wrist) and show the fist, on the wrist, turned as the hand; during a fade, both, crossfading.
        void Pumni()
        {
            float a = Arsa;
            bool arde = a > 0.001f;
            foreach (var m in maini)
            {
                if (m.pumnDesenat == null || m.os == null)
                    continue;
                float vede = !arde ? 0f : m == m_Jos ? (m_Sus != null ? 1f - m_Trecere : 1f) : m == m_Sus ? m_Trecere : 0f;
                bool arata = vede > 0.001f;
                m.os.localScale = arata ? Vector3.one * 0.001f : Vector3.one;
                m.pumnDesenat.enabled = arata;
                if (!arata)
                    continue;
                var t = m.pumnDesenat.transform;
                t.position = new Vector3(m.os.position.x, m.os.position.y, transform.position.z);
                t.rotation = Quaternion.Euler(0f, 0f, Intoarcere(m));
                float s = (m.desen != null ? m.desen.transform.lossyScale.x : 1f) / Mathf.Max(1e-4f, transform.lossyScale.x);
                t.localScale = new Vector3(s, s, 1f);
                var c = m.pumnDesenat.color;
                c.a = vede * Mathf.Clamp01(a * k_Intreaga);
                m.pumnDesenat.color = c;
            }
        }

        // Follows the hand of the drawing shown; during a fade, from the old hand to the new one.
        void Tine()
        {
            m_FaraMana = false;
            m_Jos = m_Sus = null;
            m_Trecere = 0f;
            if (maini.Count == 0)
                return;
            Mana jos = null, sus = null;
            float t = 0f;
            if (desene != null && desene.Jos != null)
            {
                jos = Gaseste(desene.Jos);
                sus = desene.Sus != null ? Gaseste(desene.Sus) : null;
                t = desene.Trecere;
            }
            if (jos == null && desene == null)
                jos = maini.Find(m => m.desen != null && m.desen.activeInHierarchy && m.os != null);
            if (jos == null)
            {
                m_FaraMana = true;
                return;
            }
            m_Jos = jos;
            m_Sus = sus;
            m_Trecere = t;
            Vector3 p = Apucare(jos);
            float a = Unghi(jos);
            if (sus != null)
            {
                p = Vector3.Lerp(p, Apucare(sus), t);
                a = Mathf.LerpAngle(a, Unghi(sus), t);
            }
            transform.position = new Vector3(p.x, p.y, transform.position.z);
            transform.rotation = Quaternion.Euler(0f, 0f, a);
        }

        Mana Gaseste(GameObject desen) => maini.Find(m => m.desen == desen && m.os != null);

        // where it is held, as if the bone were not shrunk (a hand with a fist is, while the torch burns)
        static Vector3 Apucare(Mana m) => m.os.parent != null
            ? m.os.parent.TransformPoint(m.os.localPosition + m.os.localRotation * (Vector3)m.apucare)
            : m.os.position + m.os.rotation * (Vector3)m.apucare;

        // the torch's angle: in a fist, as the hand turns; in an open hand, leaning, following the hand a little
        float Unghi(Mana m) => m.pumn != null ? m.unghi + Intoarcere(m) : aplecare + urmeazaMana * Intoarcere(m);

        float Intoarcere(Mana m) => m_Repaus.TryGetValue(m.os, out var r) ? Mathf.DeltaAngle(r, m.os.eulerAngles.z) : 0f;

        bool m_AArs;   // it has burnt since the scene opened

        // the particles are born already burning, with the scene: opened by day, a flame hung for half a second where no torch was
        static void Goleste(ParticleSystem p)
        {
            if (p != null && p.particleCount > 0) p.Clear();
        }

        void Arde()
        {
            float a = Arsa;
            if (a > 0.001f) m_AArs = true;
            else if (!m_AArs)
            {
                Goleste(flacara);
                Goleste(halou);
            }
            if (bat != null)
            {
                bat.enabled = a > 0.001f;
                var c = bat.color;
                c.a = Mathf.Clamp01(a * k_Intreaga);
                bat.color = c;
            }
            if (flacara != null)
            {
                var e = flacara.emission;
                e.rateOverTime = particule * a;
            }
            if (halou != null)
            {
                var e = halou.emission;
                e.rateOverTime = 8f * a;
            }
            if (lumina != null)
            {
                lumina.enabled = a > 0.001f;
                float n1 = Mathf.PerlinNoise(m_Seed, Time.time * 9f), n2 = Mathf.PerlinNoise(m_Seed + 7.3f, Time.time * 3.5f);
                lumina.intensity = intensitate * a * vreme * (1f - palpaire + palpaire * 1.6f * n1);
                lumina.pointLightOuterRadius = raza * Mathf.Lerp(0.6f, 1f, vreme) * (0.92f + 0.16f * n2);
                lumina.transform.localPosition = m_LuminaLocal + new Vector3(n2 - 0.5f, n1 - 0.5f, 0f) * 0.06f;
            }
        }
    }
}
