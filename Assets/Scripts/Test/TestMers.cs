using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Test
{
    /// <summary>
    /// Test scenes: the character waits, walks right for a while, then stops; Space starts again.
    /// Drives the Animator's speed parameter, so the Animator goes from standing to walking and back.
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

        Animator m_Animator;
        Vector3 m_Start;
        float m_Timp;

        public bool Merge => m_Timp >= pauzaInainte && m_Timp < pauzaInainte + durataMers;

        void Start()
        {
            m_Animator = GetComponent<Animator>();
            m_Start = transform.position;
        }

        /// <summary>Back to the start, standing, and the whole sequence again.</summary>
        public void Reporneste()
        {
            transform.position = m_Start;
            m_Timp = 0f;
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) Reporneste();
            m_Timp += Time.deltaTime;
            if (Merge) transform.position += Vector3.right * (viteza * Time.deltaTime);
            m_Animator.SetFloat(parametru, Merge ? viteza : 0f);
        }
    }
}
