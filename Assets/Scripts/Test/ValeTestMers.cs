using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Test
{
    /// <summary>
    /// Walk test: after a short pause Vale walks right for a few seconds, then stops (the Animator goes back
    /// to standing). Space starts the sequence again from the start position.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class ValeTestMers : MonoBehaviour
    {
        [Tooltip("Viteza de mers, în unități pe secundă (potrivită pasului din animație, ca tălpile să nu alunece).")]
        public float viteza = 1f;

        [Tooltip("Cât stă pe loc înainte să pornească, în secunde.")]
        public float pauzaInainte = 1f;

        [Tooltip("Cât merge, în secunde.")]
        public float durataMers = 6f;

        static readonly int VitezaId = Animator.StringToHash("Viteza");

        Animator m_Animator;
        Vector3 m_Start;
        float m_Timp;

        /// <summary>True while Vale is walking.</summary>
        public bool Merge => m_Timp >= pauzaInainte && m_Timp < pauzaInainte + durataMers;

        void Start()
        {
            m_Animator = GetComponent<Animator>();
            m_Start = transform.position;
        }

        /// <summary>Starts the sequence again from the start position (Space does the same).</summary>
        public void Reporneste()
        {
            transform.position = m_Start;
            m_Timp = 0f;
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                Reporneste();

            m_Timp += Time.deltaTime;
            if (Merge)
                transform.position += Vector3.right * (viteza * Time.deltaTime);
            m_Animator.SetFloat(VitezaId, Merge ? viteza : 0f);
        }
    }
}
