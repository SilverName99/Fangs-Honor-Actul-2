using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>Fireflies over the grass at night (a few already at dusk): small green-gold lights that drift and blink.</summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class LicuriciSat : MonoBehaviour
    {
        [Tooltip("Câți se aprind pe secundă, noaptea.")]
        public float rata = 3f;

        ParticleSystem m_P;

        void Awake() => m_P = GetComponent<ParticleSystem>();

        void Update()
        {
            float cat = Mathf.Max(Mathf.Clamp01((TimpSat.Noapte - 0.2f) / 0.6f), 0.25f * TimpSat.Foc * (1f - TimpSat.Noapte));
            var em = m_P.emission;
            em.rateOverTime = rata * cat * (1f - Mathf.Clamp01(TimpSat.Ploaie * 2f));
        }
    }
}
