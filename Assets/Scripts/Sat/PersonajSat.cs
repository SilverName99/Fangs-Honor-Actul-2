using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Someone in a place of the village by the hours of their day (Miriam cooking in the kitchen in the morning, sewing
    /// in her room at noon): shown between two hours, faded in and out. At night darker, like the pictures around
    /// (Act 1 darkened its characters at night: brightness 0.6). She breathes: a slow rise and fall from the feet.
    /// </summary>
    public class PersonajSat : MonoBehaviour
    {
        public float de, pana;
        [Tooltip("Cât de mult se mișcă respirând (0..1, din înălțime).")]
        public float respiratie = 0.008f;
        public float perioada = 4.2f;
        [Tooltip("Noaptea, culoarea cu care se înmulțește (lângă foc, mai caldă).")]
        public Color noaptea = new Color(0.62f, 0.56f, 0.56f);

        SpriteRenderer[] m_S;
        float m_A = -1f, m_Faza;

        void Awake()
        {
            m_S = GetComponentsInChildren<SpriteRenderer>(true);
            m_Faza = Random.value * 10f;
        }

        void Update()
        {
            float tinta = TimpSat.Intre(TimpSat.Ora, de, pana) ? 1f : 0f;
            m_A = m_A < 0f ? tinta : Mathf.MoveTowards(m_A, tinta, Time.deltaTime / 0.8f);
            var c = Color.Lerp(Color.white, noaptea, TimpSat.Noapte);
            c.a = m_A;
            foreach (var s in m_S)
            {
                s.color = c;
                s.enabled = m_A > 0.002f;
            }
            float r = Mathf.Sin((Time.time + m_Faza) * Mathf.PI * 2f / perioada);
            transform.localScale = new Vector3(1f - r * respiratie * 0.4f, 1f + r * respiratie, 1f);
        }

        /// <summary>She is there now.</summary>
        public bool Aici => TimpSat.Intre(TimpSat.Ora, de, pana);
    }
}
