using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Calls back when the mouse comes over a piece of the interface, leaves it or clicks it. A button can also grow a
    /// little under the mouse and sink when pressed (<see cref="Buton"/>; asked by the author: hover effects).
    /// </summary>
    public class LaMouse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
    {
        public Action intra, iese, clic;

        /// <summary>Whether a click would do something now (null: always). The cursor's fingertip lights only then.</summary>
        public Func<bool> poate;

        /// <summary>How much it grows under the mouse (1 = it doesn't move).</summary>
        public float crestere = 1f;

        Vector3 m_Baza;
        bool m_Peste, m_Apasat, m_AreBaza;

        public void OnPointerEnter(PointerEventData e)
        {
            m_Peste = true;
            intra?.Invoke();
        }

        public void OnPointerExit(PointerEventData e)
        {
            m_Peste = m_Apasat = false;
            iese?.Invoke();
        }

        public void OnPointerDown(PointerEventData e) => m_Apasat = e.button == PointerEventData.InputButton.Left;
        public void OnPointerUp(PointerEventData e) => m_Apasat = false;

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left && Ferestre.SeAudeClicul) clic?.Invoke();
        }

        void OnDisable()
        {
            // hidden while under the mouse (the small map under the night's camp): it never gets the mouse's leaving,
            // so it leaves now, or its card would stay at the mouse
            bool peste = m_Peste;
            m_Peste = m_Apasat = false;
            if (peste) iese?.Invoke();
            if (m_AreBaza) transform.localScale = m_Baza;
        }

        void Update()
        {
            if (m_Peste && clic != null && (poate == null || poate())) CursorJoc.Aprinde();
            if (crestere == 1f) return;
            if (!m_AreBaza)
            {
                m_Baza = transform.localScale;
                m_AreBaza = true;
            }
            float tinta = m_Apasat ? 0.97f : m_Peste ? crestere : 1f;
            var t = m_Baza * tinta;
            transform.localScale = Vector3.Lerp(transform.localScale, t, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 18f));
        }

        /// <summary>Adds (or finds) one on <paramref name="go"/>.</summary>
        public static LaMouse Pe(GameObject go)
        {
            var m = go.GetComponent<LaMouse>();
            return m != null ? m : go.AddComponent<LaMouse>();
        }

        /// <summary>One on <paramref name="go"/> that also grows a little under the mouse and sinks when pressed.</summary>
        public static LaMouse Buton(GameObject go, float crestere = 1.05f)
        {
            var m = Pe(go);
            m.crestere = crestere;
            return m;
        }
    }
}
