using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A warm light added over the picture (a window lit from inside, the forge's fire, a hearth): it comes on between
    /// two hours, each window a little apart from the others, so they light one by one in the evening and go out one by
    /// one at night, and it flickers like a flame. With <see cref="dupaFoc"/> it burns only as much as the hearths do
    /// (<see cref="TimpSat.Foc"/>); otherwise by its hours alone (the forge burns by day too).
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

        SpriteRenderer m_S;
        float m_A, m_Seed, m_Abatere;

        void Awake()
        {
            m_S = GetComponent<SpriteRenderer>();
            m_Seed = Random.value * 100f;
            m_Abatere = Random.Range(-0.35f, 0.45f);   // each window lit a little apart
            m_A = Tinta();
            Pune();
        }

        float Tinta()
        {
            float ora = TimpSat.Ora;
            bool aprinsa = TimpSat.Intre(Mathf.Repeat(ora - m_Abatere, 24f), de, pana) && Povestea.Indeplinite(cere);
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
