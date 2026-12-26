using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The sky of bad weather: painted clouds over the fair sky, there as far as the weather says
    /// (<see cref="Lumina.MomentulZilei.Vreme.nori"/>). On the road it is one more layer of the sky, in the colour the hour gives
    /// the sky (Tools/unity/FundalBuilder.cs, nori= in the weather's file); in a village, a patch cut out along the roofs and the
    /// trees over the place's own picture (cer_ploaie.png: Tools/img/nori_pe_cer.py, Tools/unity/SatBuilder.cs), and another
    /// over its night's picture, or over the one it has at some hours of the day, where that one has other trees.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class NoriPloaie : MonoBehaviour
    {
        [Tooltip("Pe drum: stratul de cer peste care stau (îi iau culoarea, după ceas). Gol: cerul e pictat în imaginea locului.")]
        public SpriteRenderer cer;

        [Tooltip("Culoarea norilor peste imaginea de noapte a locului (pictată întunecat, sub o lumină albă).")]
        public Color noaptea = Color.white;

        [Tooltip("Aceiași nori, tăiați după imaginea de noapte a locului (gol: cei de zi se potrivesc și noaptea).")]
        public SpriteRenderer deNoapte;

        [Tooltip("Aceiași nori, tăiați după celălalt tablou de zi al locului (gol: cei de zi se potrivesc și peste el).")]
        public SpriteRenderer deVarianta;

        [Tooltip("Celălalt tablou de zi, așa cum îl arată ZiNoapte între orele lui (câmpurile cât se lucrează, fierăria cât Bram e afară).")]
        public SpriteRenderer[] variante;

        SpriteRenderer m_Desen;

        void Awake() => m_Desen = GetComponent<SpriteRenderer>();

        void OnEnable() => Pune();

        void LateUpdate() => Pune();

        void Pune()
        {
            float cat = TimpSat.Nori, n = TimpSat.Noapte, v = 0f;
            var c = cer != null ? cer.color : Color.Lerp(Color.white, noaptea, n);
            if (deVarianta != null)
                foreach (var s in variante)
                    if (s != null && s.enabled) v = Mathf.Max(v, s.color.a);
            // (between two pictures both, so that the fair sky isn't seen through)
            float zi = deNoapte != null ? cat * Mathf.Clamp01(2f - 2f * n) : cat;
            Arata(m_Desen, c, zi * Mathf.Clamp01(2f - 2f * v));
            if (deVarianta != null) Arata(deVarianta, c, zi * Mathf.Clamp01(2f * v));
            if (deNoapte != null) Arata(deNoapte, c, cat * Mathf.Clamp01(2f * n));
        }

        static void Arata(SpriteRenderer sr, Color c, float cat)
        {
            c.a = cat;
            sr.color = c;
            sr.enabled = cat > 0.002f;
        }
    }
}
