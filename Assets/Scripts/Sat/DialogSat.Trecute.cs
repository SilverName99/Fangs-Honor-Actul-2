using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The talk taken back, a line at a time (the author, 27 December 2026, for whoever has hurried past one): the wheel turned up
    /// puts the line before in the same box, just as it stood (the name, the words, the faces and the light on them; under a
    /// question, the answer Vale gave, lit), a little paler, with a small „citit” in the place of the arrow. The wheel turned down, a
    /// click, Space or Enter come one line on, and after the last one read the talk is exactly where it was; Esc and the right
    /// button go there at once. Only the picture comes back: nothing happens again. On a touch screen, where there is no
    /// wheel, a small button over the eye takes it back too: it is there only while the last touch was a finger's.
    /// </summary>
    public partial class DialogSat
    {
        /// <summary>What stood on the screen with one line.</summary>
        class Clipa
        {
            public PovesteaSat.Replica r;
            public List<PovesteaSat.Alegere> alegeri;
            public bool faraNume;
            public string emotieVale, dreapta, emotieDreapta;
            public int ales = -1;    // the answer given under it
            public float unde;       // how far its answers were scrolled then
        }

        const float k_RotitaPas = 0.1f;   // a notch of the wheel, a line: not two of the same notch

        static Color CremPal => new Color(216f / 255f, 204f / 255f, 178f / 255f);

        readonly List<Clipa> m_Clipe = new List<Clipa>();   // the last one is the talk's own, now
        int m_InUrma = -1;                                  // the one looked at again (-1: the talk is at its own)
        float m_RotitaLa, m_ListaMiscata = -9f, m_UndeAcum;
        string m_ListaAcum;
        TextMeshProUGUI m_Citit;
        RectTransform m_SusDeget;
        CanvasGroup m_SusDegetG;

        /// <summary>A line already read is on the screen, not the talk's own.</summary>
        public bool InTrecut => m_InUrma >= 0;

        // ---------------------------------------------------------------- what was said

        void Noteaza(Clipa c)
        {
            // (the same line once more, now with the answers under it)
            if (m_Clipe.Count > 0 && m_Clipe[m_Clipe.Count - 1] is var u && u.r == c.r && u.alegeri.Count == 0) m_Clipe.RemoveAt(m_Clipe.Count - 1);
            m_Clipe.Add(c);
        }

        void NoteazaAlegerea()
        {
            var c = m_Clipe[m_Clipe.Count - 1];
            (c.ales, c.unde) = (m_Ales, m_Unde);
            // (the same answer to the same line: the bread of five days is read once)
            if (m_Clipe.Count > 1 && m_Clipe[m_Clipe.Count - 2] is var d && d.r?.text == c.r?.text && d.ales >= 0 && d.alegeri[d.ales].text == c.alegeri[c.ales].text)
                m_Clipe.RemoveAt(m_Clipe.Count - 2);
        }

        // ---------------------------------------------------------------- back and forth

        void Muta(int cu)
        {
            int prezent = m_Clipe.Count - 1, spre = (InTrecut ? m_InUrma : prezent) + cu;
            if (spre < 0 || !InTrecut && cu > 0) return;
            if (spre >= prezent)
            {
                InPrezent();
                return;
            }
            if (!InTrecut) (m_ListaAcum, m_UndeAcum) = (m_ListaCui, m_Unde);
            m_InUrma = spre;
            Deseneaza(m_Clipe[spre], true);
        }

        void InPrezent()
        {
            if (!InTrecut) return;
            m_InUrma = -1;
            (m_ListaCui, m_Unde) = (m_ListaAcum, m_UndeAcum);
            Deseneaza(m_Clipe[m_Clipe.Count - 1], false);
            m_Continua = false;
            Ferestre.Schimbat(true);   // (the second click of a double one does not go on with the talk)
        }

        // every frame, before the talk's own keys: true, the keys were these
        bool Trecutele(Keyboard kb)
        {
            TineButonul();
            float rotita = Mouse.current != null && Time.unscaledTime >= m_RotitaLa ? Mouse.current.scroll.ReadValue().y : 0f;
            if (!InTrecut)
            {
                if (m_Ascuns || rotita == 0f) return false;
                // the choices scroll under the mouse: up, as far as there are more; the hand that has just brought them to their
                // beginning stops there
                if (m_Scroll.vertical && RectTransformUtility.RectangleContainsScreenPoint(m_Vizor, InterfataSat.Mouse, null) && (rotita < 0f || m_Lista.anchoredPosition.y > 1f))
                    m_ListaMiscata = Time.unscaledTime;
                else if (rotita > 0f && Time.unscaledTime > m_ListaMiscata + 0.45f)
                {
                    m_RotitaLa = Time.unscaledTime + k_RotitaPas;
                    Muta(-1);
                }
                return InTrecut;
            }
            if (Ferestre.Inapoi(this))
            {
                InPrezent();
                return true;
            }
            bool Apasat(params Key[] taste) => kb != null && taste.Any(t => kb[t].wasPressedThisFrame);
            int pas = rotita != 0f ? (rotita > 0f ? -1 : 1)
                    : Apasat(Key.Space, Key.Enter, Key.NumpadEnter, Key.DownArrow, Key.RightArrow) ? 1 : Apasat(Key.UpArrow, Key.LeftArrow) ? -1 : 0;
            if (rotita != 0f) m_RotitaLa = Time.unscaledTime + k_RotitaPas;
            if (pas != 0) Muta(pas);
            return true;
        }

        // ---------------------------------------------------------------- the small word, and the button of the touch screen

        void FaCititul()
        {
            m_Citit = Ui.Text("Citit", m_Caseta, "citit", 22f, new Color(CremPal.r, CremPal.g, CremPal.b, 0.6f), TextAlignmentOptions.BottomRight, FonturiActul1.GeorgiaItalic(m_Tema.font));
            m_Citit.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(m_Citit.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(120f, 28f), new Vector2(-76f, 15f));
            m_Citit.gameObject.SetActive(false);

            var im = Ui.Imagine("Replica dinainte", m_Root, FonturiActul1.Piesa("ui_icon_inapoi"), Color.white);
            im.preserveAspect = true;
            m_SusDeget = im.rectTransform;
            Ui.Pune(m_SusDeget, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(62f, 62f), new Vector2(72f, 158f));
            m_SusDeget.localRotation = Quaternion.Euler(0f, 0f, -90f);   // (Act 1's arrow of „Înapoi”, turned up)
            m_SusDegetG = im.gameObject.AddComponent<CanvasGroup>();
            LaMouse.Pe(im.gameObject).clic = () => Muta(-1);
            TineButonul();
        }

        // Windows makes mouse moves of its own out of a touch, in the same moment: only a mouse moved well after it counts
        static bool CuDegetul
        {
            get
            {
                var t = Touchscreen.current;
                if (t == null || t.lastUpdateTime <= 0.0) return false;
                var m = Mouse.current;
                return m == null || m.lastUpdateTime < t.lastUpdateTime + 1.0;
            }
        }

        void TineButonul()
        {
            bool da = CuDegetul && !m_Ascuns && m_Clipe.Count > 1;
            m_SusDegetG.alpha = da ? 0.8f : 0f;
            m_SusDegetG.blocksRaycasts = da;
        }
    }
}
