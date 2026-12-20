using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// How many particles a living thing of the village gives now, by the time of day: dust in the sunbeams (only while
    /// the sun comes in), falling leaves (by day and evening, fewer at night, coloured by the light), and anything
    /// else between two hours.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class ParticuleSat : MonoBehaviour
    {
        [Tooltip("Cât ține în poveste (semn=, fara=); gol = mereu (Kaia și focul ei, până pleacă).")]
        public string cere;

        public enum Fel { Praf, Frunze, IntreOre }

        public Fel fel;
        public float rata = 4f;
        public float de = 8f, pana = 17f;
        [Tooltip("Culoarea de bază; frunzele o iau înmulțită cu lumina momentului.")]
        public Color culoare = Color.white;

        [Tooltip("Doar pornește și oprește emisia (scânteile ciocanului vin în rafale, nu pe secundă).")]
        public bool rafale;

        ParticleSystem m_P;
        float m_Cat = -1f;

        void Awake() => m_P = GetComponent<ParticleSystem>();

        void Update()
        {
            bool ore = TimpSat.Intre(TimpSat.Ora, de, pana) && Povestea.Indeplinite(cere);
            float tinta;
            switch (fel)
            {
                case Fel.Praf:
                    // only while the sun shines in: not in the evening, not at night
                    tinta = ore ? (1f - TimpSat.Noapte) * (1f - TimpSat.Foc * 0.85f) * (1f - TimpSat.Acoperit) : 0f;
                    break;
                case Fel.Frunze:
                    tinta = Mathf.Lerp(1f, 0.25f, TimpSat.Noapte);
                    break;
                default:
                    tinta = ore ? 1f : 0f;
                    break;
            }
            m_Cat = m_Cat < 0f ? tinta : Mathf.MoveTowards(m_Cat, tinta, Time.deltaTime / 2f);
            var em = m_P.emission;
            if (rafale) em.enabled = m_Cat > 0.5f;
            else em.rateOverTime = rata * m_Cat;
            if (fel == Fel.Frunze)
            {
                var main = m_P.main;
                var c = culoare * TimpSat.Lumina;
                c = Color.Lerp(c, culoare * new Color(0.35f, 0.38f, 0.55f), TimpSat.Noapte);
                c.a = culoare.a;
                main.startColor = new ParticleSystem.MinMaxGradient(c, c * new Color(0.75f, 0.6f, 0.45f, 1f));
            }
        }
    }
}
