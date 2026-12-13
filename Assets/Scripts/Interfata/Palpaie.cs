using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Slowly breathes a picture's strength up and down, like a faint glow (the dragon's pupil on the fight panel, asked
    /// by the author: it glows a little). Real time, so it goes on while the game time is slowed.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    public class Palpaie : MonoBehaviour
    {
        [Tooltip("Cel mai slab și cel mai tare (alfa).")]
        public float minim = 0.22f, maxim = 0.5f;

        [Tooltip("În câte secunde se întoarce unde a fost.")]
        public float perioada = 3.4f;

        Graphic m_G;
        float m_Faza;

        void Awake()
        {
            m_G = GetComponent<Graphic>();
            m_Faza = Random.value * 10f;
        }

        void Update()
        {
            float t = (Time.unscaledTime + m_Faza) * Mathf.PI * 2f / perioada;
            float u = 0.5f + 0.5f * Mathf.Sin(t) * (0.85f + 0.15f * Mathf.Sin(t * 2.7f));   // not quite even, like a living light
            var c = m_G.color;
            m_G.color = new Color(c.r, c.g, c.b, Mathf.Lerp(minim, maxim, u));
        }
    }
}
