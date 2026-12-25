using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Smoke from a chimney (or the forge), while the hearth burns (between two hours): soft puffs that rise, widen and
    /// drift with the wind. Its particles are unlit, so it takes the colour of the light itself (warm in the evening,
    /// a dark blue-grey at night, when it shows less).
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class FumSat : MonoBehaviour
    {
        [Tooltip("Cât ține în poveste (semn=, fara=); gol = mereu (Kaia și focul ei, până pleacă).")]
        public string cere;

        public Color culoare = new Color(0.82f, 0.8f, 0.78f, 0.55f);
        [Tooltip("Lumină proprie (scântei): nu ia culoarea luminii.")]
        public bool aprins;
        public float de = 6f, pana = 23f;
        [Tooltip("Câte fuioare pe secundă.")]
        public float rata = 5f;
        [Tooltip("Cât de mult se vede noaptea (0..1).")]
        public float noaptea = 0.45f;

        ParticleSystem m_P;
        float m_Pornit = -1f;

        void Awake() => m_P = GetComponent<ParticleSystem>();

        // the view comes on the screen: at once as the hour asks, with nothing let out before the first frame counts it (a few
        // sparks in a cold hearth, a puff from a chimney that does not smoke)
        void OnEnable()
        {
            m_Pornit = -1f;
            var em = m_P.emission;
            em.rateOverTime = 0f;
        }

        void Update()
        {
            bool arde = TimpSat.Intre(TimpSat.Ora, de, pana) && Povestea.Indeplinite(cere);
            float tinta = arde ? 1f : 0f;
            m_Pornit = m_Pornit < 0f ? tinta : Mathf.MoveTowards(m_Pornit, tinta, Time.deltaTime / 3f);
            var em = m_P.emission;
            em.rateOverTime = rata * m_Pornit;
            var c = culoare;
            if (!aprins)
            {
                c = culoare * TimpSat.Lumina;
                c = Color.Lerp(c, new Color(0.32f, 0.36f, 0.48f) * culoare, TimpSat.Noapte);
            }
            c.a = culoare.a * Mathf.Lerp(1f, noaptea, TimpSat.Noapte);
            var main = m_P.main;
            main.startColor = c;
        }
    }
}
