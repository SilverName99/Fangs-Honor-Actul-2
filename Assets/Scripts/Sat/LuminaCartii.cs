using FangsHonor.Interfata;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The book's button glows softly while there is something new in the book (a mission, a step, an ability), until the player
    /// has seen it there: the only news of a mission on the screen (decided by the author, 27 December 2026, instead of the
    /// strip at the bottom and of the small rhomb). It also keeps <see cref="Noutati"/> up to date.
    /// </summary>
    public class LuminaCartii : MonoBehaviour
    {
        const float k_Bataie = 2.6f;    // one breath of the light, in seconds. PROVISIONAL

        Image m_Buton, m_Halo;
        float m_Pana, m_Cat, m_Faza;

        public static LuminaCartii Pune(RectTransform buton)
        {
            var l = buton.gameObject.AddComponent<LuminaCartii>();
            // under the icon: a pool of light round the button, then Act 1's own lit button, as under the mouse
            l.m_Halo = Ui.Imagine("Lumina", buton, Pergament.Forme.pata, Color.clear);
            l.m_Halo.raycastTarget = false;
            Ui.Umple(l.m_Halo.rectTransform, -46f, -46f);
            l.m_Halo.transform.SetSiblingIndex(0);
            l.m_Buton = Ui.Imagine("Aprins", buton, FonturiActul1.Piesa("ui_hud_buton_hover"), Color.clear);
            l.m_Buton.raycastTarget = false;
            Ui.Pune(l.m_Buton.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(116f, 116f), Vector2.zero);
            l.m_Buton.transform.SetSiblingIndex(1);
            return l;
        }

        /// <summary>It glows now (tests, the built game's check).</summary>
        public bool Aprinsa => m_Cat > 0.5f;

        void Update()
        {
            m_Pana -= Time.unscaledDeltaTime;
            if (m_Pana <= 0f)
            {
                m_Pana = 0.4f;
                Noutati.Cauta();
            }
            bool nou = Noutati.Este;
            if (!nou && m_Cat <= 0f) return;
            m_Faza = m_Cat <= 0f ? 0f : m_Faza + Time.unscaledDeltaTime / k_Bataie;
            m_Cat = Mathf.MoveTowards(m_Cat, nou ? 1f : 0f, Time.unscaledDeltaTime / 0.7f);
            float b = 0.5f - 0.5f * Mathf.Cos(m_Faza * 2f * Mathf.PI), a = Mathf.SmoothStep(0f, 1f, m_Cat);
            m_Halo.color = new Color(1f, 0.78f, 0.34f, a * Mathf.Lerp(0.16f, 0.5f, b));
            m_Buton.color = new Color(1f, 1f, 1f, a * Mathf.Lerp(0.3f, 1f, b));
        }
    }
}
