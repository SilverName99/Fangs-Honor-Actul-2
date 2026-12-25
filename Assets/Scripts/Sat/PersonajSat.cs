using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Someone in a place of the village by the hours of their day (Miriam cooking in the kitchen in the morning, sewing
    /// in her room at noon): shown between two hours, faded in and out. At night darker, like the pictures around
    /// (Act 1 darkened its characters at night: brightness 0.6). They stand still: the breathing was taken out (asked by
    /// the author, 18 December 2026).
    /// </summary>
    public class PersonajSat : MonoBehaviour
    {
        [Tooltip("Cât ține în poveste (semn=, fara=); gol = mereu (Kaia și focul ei, până pleacă).")]
        public string cere;

        public float de, pana;
        [Tooltip("Noaptea, culoarea cu care se înmulțește (lângă foc, mai caldă).")]
        public Color noaptea = new Color(0.62f, 0.56f, 0.56f);

        SpriteRenderer[] m_S;
        float m_A = -1f;

        [Tooltip("Umbra de sub tălpi (umbra_om= în fișierul locului); gol = fără.")]
        public SpriteRenderer umbra;
        [Tooltip("Cât de neagră e umbra ziua (0..1), cum s-ar vedea în Photoshop; noaptea, cu o treime mai slabă.")]
        public float umbraTarie = 0.42f;

        void Awake()
        {
            // (his outline is lit by TintaSat)
            var t = GetComponent<TintaSat>();
            m_S = GetComponentsInChildren<SpriteRenderer>(true).Where(s => s != umbra && (t == null || !t.straluciri.Contains(s))).ToArray();
        }

        // the view comes on the screen, perhaps at another hour than one left it: whoever is there is there at once
        void OnEnable() => m_A = -1f;

        void Update()
        {
            float tinta = Aici ? 1f : 0f;
            m_A = m_A < 0f ? tinta : Mathf.MoveTowards(m_A, tinta, Time.deltaTime / 0.8f);
            var c = Color.Lerp(Color.white, noaptea, TimpSat.Noapte);
            c.a = m_A;
            foreach (var s in m_S)
            {
                s.color = c;
                s.enabled = m_A > 0.002f;
            }
            if (umbra == null) return;
            // weaker in the dark; in a room that has no night picture (noaptea = white), the same all day
            float tarie = umbraTarie * (noaptea == Color.white ? 1f : 1f - 0.35f * TimpSat.Noapte);
            umbra.color = new Color(0f, 0f, 0f, FangsHonor.Interfata.FonturiActul1.Voal(tarie) * m_A);
            umbra.enabled = m_A > 0.002f;
        }

        /// <summary>How much of her is seen while she comes or goes (0..1).</summary>
        public float Prezent => Mathf.Max(0f, m_A);

        /// <summary>She is there now.</summary>
        public bool Aici => AiciLa(TimpSat.OraLocului);

        /// <summary>She will be there at that hour (the signs over the doors: once one has walked there).</summary>
        public bool AiciLa(float ora) => TimpSat.Intre(ora, de, pana) && Povestea.Indeplinite(cere);
    }
}
