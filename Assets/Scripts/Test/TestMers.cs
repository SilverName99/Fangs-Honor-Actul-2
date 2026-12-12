using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Test
{
    /// <summary>
    /// Test scenes: the character waits, walks right for a while, then stops. Space: stops it while it walks, or walks
    /// again from where it is. L: starts a fight (again: ends it). Drives the Animator's speed parameter and, if the
    /// Animator has them, the fight parameter and the loop offset, so the Animator goes between standing, walking and
    /// the fighting stance, and copies of one character in a group do not move all in step.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class TestMers : MonoBehaviour
    {
        [Tooltip("Viteza de mers, în unități pe secundă (cea la care tălpile nu alunecă).")]
        public float viteza = 1f;

        [Tooltip("Cât stă pe loc înainte să pornească, în secunde.")]
        public float pauzaInainte = 1f;

        [Tooltip("Cât merge, în secunde.")]
        public float durataMers = 6f;

        [Tooltip("Parametrul de viteză din Animator.")]
        public string parametru = "Viteza";

        [Tooltip("Parametrul de luptă din Animator (bool); L îl pornește și îl oprește.")]
        public string parametruLupta = "Lupta";

        [Tooltip("Parametrul din Animator de la care pornesc buclele (float, 0..1).")]
        public string parametruFaza = "Faza";

        [Tooltip("De unde pornesc buclele (pasul, respirația), 0..1: în grup, fiecare cu alta, ca să nu meargă toți la fel.")]
        [Range(0f, 1f)] public float faza = 0f;

        [Tooltip("Dacă tastele Space și L lucrează (în scenele cu mai multe personaje, toate le ascultă).")]
        public bool taste = true;

        Animator m_Animator;
        Vector3 m_Start;
        float m_Timp;
        bool m_AreLupta, m_AreFaza;

        public bool Merge => m_Timp >= pauzaInainte && m_Timp < pauzaInainte + durataMers;

        public bool InLupta { get; private set; }

        void Start()
        {
            m_Animator = GetComponent<Animator>();
            m_Start = transform.position;
            foreach (var p in m_Animator.parameters)
            {
                if (p.name == parametruLupta && p.type == AnimatorControllerParameterType.Bool)
                    m_AreLupta = true;
                if (p.name == parametruFaza && p.type == AnimatorControllerParameterType.Float)
                    m_AreFaza = true;
            }
        }

        /// <summary>Back to the start, standing, and the whole sequence again.</summary>
        public void Reporneste()
        {
            transform.position = m_Start;
            m_Timp = 0f;
        }

        /// <summary>Walks again, from where it stands, for the same time.</summary>
        public void MergiIar() => m_Timp = pauzaInainte;

        /// <summary>Stops where it is.</summary>
        public void Opreste() => m_Timp = pauzaInainte + durataMers;

        /// <summary>Starts or ends a fight.</summary>
        public void Lupta(bool inLupta) => InLupta = inLupta;

        void Update()
        {
            var k = Keyboard.current;
            if (taste && k != null)
            {
                if (k.spaceKey.wasPressedThisFrame)
                {
                    if (Merge) Opreste();
                    else MergiIar();
                }
                if (k.lKey.wasPressedThisFrame) Lupta(!InLupta);
            }
            m_Timp += Time.deltaTime;
            if (Merge) transform.position += Vector3.right * (viteza * Time.deltaTime);
            m_Animator.SetFloat(parametru, Merge ? viteza : 0f);
            if (m_AreLupta) m_Animator.SetBool(parametruLupta, InLupta);
            if (m_AreFaza) m_Animator.SetFloat(parametruFaza, faza);
        }
    }
}
