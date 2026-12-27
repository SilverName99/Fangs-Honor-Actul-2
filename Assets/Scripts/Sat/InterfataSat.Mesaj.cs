using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What the player has to know at once (why something doesn't open, what he has just picked up), in one short row at the
    /// middle of the foot of the screen, never at the mouse (decided by the author, 27 December 2026: a card there could not be
    /// got rid of). It goes by itself after about three seconds, or at the first click or Esc, or when a window opens.
    /// </summary>
    public partial class InterfataSat
    {
        const float k_MesajSta = 3f, k_MesajIese = 0.35f, k_MesajLat = 1240f, k_MesajLitera = 24f;   // PROVISIONAL

        RectTransform m_Mesaj;
        CanvasGroup m_MesajG;
        TextMeshProUGUI m_MesajText;
        Component m_MesajSus;
        VedereSat m_MesajVedere;
        float m_MesajPana;
        int m_MesajDin, m_MesajStins = -9;   // the frame it came in, the one it was sent away in

        static bool ApasatEsc => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        static bool ApasatInapoi => ApasatEsc || UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.rightButton.wasPressedThisFrame;

        static VedereSat VedereaAcum => SatNavigare.Instanta != null ? SatNavigare.Instanta.Curenta : null;

        void FaMesajul()
        {
            var f = Pergament.Placuta("Mesajul", m_Canvas, 58f);
            f.raycastTarget = false;
            m_Mesaj = f.rectTransform;
            m_MesajG = f.gameObject.AddComponent<CanvasGroup>();
            m_MesajG.blocksRaycasts = false;
            m_MesajG.alpha = 0f;
            m_MesajText = Ui.Cerneala(Ui.Text("Text", m_Mesaj, "", k_MesajLitera, Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(tema.font)), 0.08f);
            m_MesajText.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(m_MesajText.rectTransform, 20f, 2f);
        }

        /// <summary>Says it at the foot. Esc on a way that is shut said it again and again: pressed while it is read, it only sends it away.</summary>
        public void Mesaj(string text)
        {
            if (m_Mesaj == null || string.IsNullOrEmpty(text)) return;
            if (ApasatInapoi && text == m_MesajText.text && (m_MesajG.alpha > 0f || m_MesajStins == Time.frameCount) && m_MesajDin != Time.frameCount)
            {
                StingeMesajul();
                return;
            }
            m_MesajText.text = text;
            m_MesajText.fontSize = k_MesajLitera;
            float w = m_MesajText.GetPreferredValues(text, 4000f, 60f).x;
            if (w > k_MesajLat) m_MesajText.fontSize = k_MesajLitera * k_MesajLat / w;
            m_Mesaj.sizeDelta = new Vector2(Mathf.Min(w, k_MesajLat) + 110f, 58f);
            m_MesajPana = Time.unscaledTime + k_MesajSta;
            m_MesajDin = Time.frameCount;
            m_MesajSus = Ferestre.Sus;
            m_MesajVedere = VedereaAcum;
            m_MesajG.alpha = 1f;
            m_Mesaj.SetAsLastSibling();
        }

        void StingeMesajul()
        {
            if (m_MesajG == null || m_MesajG.alpha <= 0f) return;
            m_MesajG.alpha = 0f;
            m_MesajStins = Time.frameCount;
        }

        void TineMesajul()
        {
            if (m_MesajG == null || m_MesajG.alpha <= 0f) return;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (Time.frameCount != m_MesajDin && (ApasatInapoi || mouse != null && mouse.leftButton.wasPressedThisFrame) || VedereaAcum != m_MesajVedere || Ferestre.Sus != null && Ferestre.Sus != m_MesajSus)
            {
                StingeMesajul();
                return;
            }
            m_MesajSus = Ferestre.Sus;   // (said by a window as it closed)
            m_MesajG.alpha = Mathf.Clamp01(1f + (m_MesajPana - Time.unscaledTime) / k_MesajIese);
            // over the road's band, where there is one
            float jos = 34f;
            if (m_Canvas.Find("Banda drumului") is RectTransform banda && banda.gameObject.activeInHierarchy)
            {
                var c = new Vector3[4];
                banda.GetWorldCorners(c);
                jos = m_Canvas.InverseTransformPoint(c[1]).y - m_Canvas.rect.yMin + 12f;
            }
            Ui.Pune(m_Mesaj, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), m_Mesaj.sizeDelta, new Vector2(0f, jos));
        }
    }
}
