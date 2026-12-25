using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A warm light added over the picture (a window lit from inside, the forge's fire, a hearth): it comes on between
    /// two hours, each window a little apart from the others, so they light one by one in the evening and go out one by
    /// one at night, and it flickers like a flame. None burns past its last hour: the picture under it may be dark from
    /// then on. With <see cref="dupaFoc"/> it burns only as much as the hearths do (<see cref="TimpSat.Foc"/>); otherwise
    /// by its hours alone (the forge burns by day too).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class LuminaSat : MonoBehaviour
    {
        [Tooltip("Cât ține în poveste (semn=, fara=); gol = mereu (Kaia și focul ei, până pleacă).")]
        public string cere;

        public float de = 18f, pana = 23f;
        [Range(0f, 2f)] public float tarie = 0.8f;
        [Tooltip("Cât pâlpâie (0 = deloc).")]
        public float palpaire = 0.25f;
        [Tooltip("Arde doar cât ard vetrele (seara și noaptea).")]
        public bool dupaFoc = true;
        [Tooltip("Ziua, cât se vede din ea (focul fierăriei se vede puțin și ziua).")]
        [Range(0f, 1f)] public float ziua;
        [Tooltip("Chiar la orele ei, odată cu flăcările (vatra); altfel, cu câteva minute mai târziu, respectiv mai devreme.")]
        public bool deodata;

        SpriteRenderer m_S;
        float m_A, m_Seed, m_Dupa, m_Inainte;

        void Awake()
        {
            m_S = GetComponent<SpriteRenderer>();
            m_Seed = Random.value * 100f;
            // each window lit a little apart: so long after its first hour, and put out so long before its last
            m_Dupa = deodata ? 0f : Random.Range(0f, 0.45f);
            m_Inainte = deodata ? 0f : Random.Range(0f, 0.35f);
        }

        // the view comes on the screen, perhaps at another hour than one left it: what burns at this hour, at once
        void OnEnable()
        {
            m_A = Tinta();
            Pune();
        }

        float Tinta()
        {
            float cat = Mathf.Repeat(pana - de, 24f);   // how long it burns; 0: day and night (0-24)
            bool aprinsa = (cat < 0.01f || Mathf.Repeat(TimpSat.OraLocului - de - m_Dupa, 24f) < cat - m_Dupa - m_Inainte) && Povestea.Indeplinite(cere);
            if (!aprinsa) return 0f;
            float seara = Mathf.Max(TimpSat.Foc, TimpSat.Noapte);
            return dupaFoc ? seara : Mathf.Lerp(ziua, 1f, seara);
        }

        void Update()
        {
            m_A = Mathf.MoveTowards(m_A, Tinta(), Time.deltaTime / 1.2f);
            Pune();
        }

        void Pune()
        {
            float t = Time.time * 3.1f + m_Seed;
            float p = 1f - palpaire * (0.5f * Mathf.PerlinNoise(t, m_Seed) + 0.5f * Mathf.PerlinNoise(t * 2.7f, m_Seed + 7f));
            var c = m_S.color;
            c.a = m_A * tarie * p;
            m_S.color = c;
            m_S.enabled = c.a > 0.003f;
        }
    }
}
