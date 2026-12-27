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
    /// The lines already gone by in this talk (asked by the author, 27 December 2026, for whoever has hurried past one): the wheel
    /// turned up opens them on the talk's own frame, grown higher, the name and then the words, Vale's thoughts in italics and
    /// the answers he chose. Only to be read. The wheel turned down to the end, a click, Esc, the right button or Space go back
    /// to exactly where the talk was. On a touch screen, where there is no wheel, a small button over the eye does the same: it is
    /// there only while the last touch was a finger's.
    /// </summary>
    public partial class DialogSat
    {
        class Spusa
        {
            public string nume, text;
            public bool gand, aleasa;
        }

        const float k_TrecuteInalt = 780f;        // the frame with them on it, at most; not over the top of a 1080 screen
        const float k_TrecuteMarime = 27f;        // the letters; the talk's own line has 32
        const float k_Treapta = 96f;              // what a notch of the wheel moves

        static Color CremPal => new Color(216f / 255f, 204f / 255f, 178f / 255f);

        readonly List<Spusa> m_Spuse = new List<Spusa>();
        PovesteaSat.Replica m_UltimaScrisa;
        RectTransform m_Trecute, m_TrecuteFoaie, m_SusDeget;
        CanvasGroup m_SusDegetG;
        readonly List<GameObject> m_SubTrecute = new List<GameObject>();   // what of the frame they took the place of
        float m_InaltAcasa, m_InaltulTrecutelor, m_TrecuteSpre, m_ListaMiscata = -9f;
        bool m_CuTrecute, m_TrecuteMerg;

        // ---------------------------------------------------------------- what was said

        // a line comes on the screen: written down, unless it is the same one again, with the choices under it
        void Noteaza(PovesteaSat.Replica r, bool cuAlegeri, bool faraNume)
        {
            if (r == null || string.IsNullOrEmpty(r.text) || ReferenceEquals(r, m_UltimaScrisa)) return;
            m_UltimaScrisa = r;
            string nume = faraNume || string.IsNullOrEmpty(r.cine) ? "" : NumeAl(r.cine);
            if (cuAlegeri && m_Spuse.Any(s => s.text == r.text && s.nume == nume)) return;   // (his menu again, under his first words)
            m_Spuse.Add(new Spusa { nume = nume, text = r.text, gand = r.gand });
        }

        void NoteazaAlegerea(PovesteaSat.Alegere a) => m_Spuse.Add(new Spusa { nume = "Vale", text = a.text, aleasa = true });

        // ---------------------------------------------------------------- the button of the touch screen

        void FaButonulTrecutelor()
        {
            var im = Ui.Imagine("Replicile trecute", m_Root, FonturiActul1.Piesa("ui_icon_inapoi"), Color.white);
            im.preserveAspect = true;
            m_SusDeget = im.rectTransform;
            Ui.Pune(m_SusDeget, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(62f, 62f), new Vector2(72f, 158f));
            m_SusDeget.localRotation = Quaternion.Euler(0f, 0f, -90f);   // (Act 1's arrow of „Înapoi”, turned up)
            m_SusDegetG = im.gameObject.AddComponent<CanvasGroup>();
            LaMouse.Pe(im.gameObject).clic = () => { if (m_CuTrecute) InchideTrecutele(); else DeschideTrecutele(); };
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
            bool da = CuDegetul && !m_Ascuns && m_Spuse.Count > 1;
            m_SusDegetG.alpha = da ? 0.8f : 0f;
            m_SusDegetG.blocksRaycasts = da;
        }

        // ---------------------------------------------------------------- opening, reading, going back

        /// <summary>The lines gone by are on the screen.</summary>
        public bool CuTrecutele => m_CuTrecute;

        // every frame, before the talk's own keys: true, the keys were theirs
        bool Trecutele(Keyboard kb)
        {
            TineButonul();
            float rotita = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
            if (!m_CuTrecute)
            {
                if (m_Ascuns || rotita == 0f) return false;
                // the choices scroll under the mouse: up, as far as there are more; the hand that has just brought them to their
                // beginning stops there
                if (m_Scroll.vertical && RectTransformUtility.RectangleContainsScreenPoint(m_Vizor, InterfataSat.Mouse, null) && (rotita < 0f || m_Lista.anchoredPosition.y > 1f))
                    m_ListaMiscata = Time.unscaledTime;
                else if (rotita > 0f && Time.unscaledTime > m_ListaMiscata + 0.45f) DeschideTrecutele();
                return m_CuTrecute;
            }
            if (Ferestre.Inapoi(this) || kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            {
                InchideTrecutele();
                return true;
            }
            m_Caseta.sizeDelta = new Vector2(k_Latime, Mathf.Lerp(m_Caseta.sizeDelta.y, m_InaltulTrecutelor, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 20f)));
            float jos = Mathf.Max(0f, m_TrecuteFoaie.sizeDelta.y - m_Trecute.rect.height), y = m_TrecuteFoaie.anchoredPosition.y;
            float plus = 0f;
            if (kb != null && kb.upArrowKey.wasPressedThisFrame) plus = 1f;
            if (kb != null && kb.downArrowKey.wasPressedThisFrame) plus = -1f;
            if (rotita != 0f) plus = Mathf.Sign(rotita);
            if (plus != 0f)
            {
                float de = m_TrecuteMerg ? m_TrecuteSpre : y;
                if (plus < 0f && de >= jos - 1f)
                {
                    InchideTrecutele();   // (down past the last one: back in the talk)
                    return true;
                }
                m_TrecuteSpre = Mathf.Clamp(de - plus * k_Treapta, 0f, jos);
                m_TrecuteMerg = true;
            }
            if (m_TrecuteMerg)
            {
                y = Mathf.Lerp(y, m_TrecuteSpre, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 18f));
                if (Mathf.Abs(y - m_TrecuteSpre) < 0.5f)
                {
                    y = m_TrecuteSpre;
                    m_TrecuteMerg = false;
                }
                m_TrecuteFoaie.anchoredPosition = new Vector2(0f, y);
            }
            return true;
        }

        void DeschideTrecutele()
        {
            // (the line on the screen now is the last of them: with nothing before it there is nothing to go back to)
            if (m_CuTrecute || m_Spuse.Count < 2) return;
            m_CuTrecute = true;
            m_InaltAcasa = m_Caseta.sizeDelta.y;
            m_SubTrecute.Clear();
            foreach (Transform c in m_Caseta)
                if (c.gameObject.activeSelf && c.name != "Fund" && c.name != "Rama" && c.name != "Ornament") m_SubTrecute.Add(c.gameObject);
            foreach (var g in m_SubTrecute) g.SetActive(false);
            FaTrecutele();
        }

        void InchideTrecutele()
        {
            if (!m_CuTrecute) return;
            m_CuTrecute = false;
            Destroy(m_Trecute.gameObject);
            foreach (var g in m_SubTrecute)
                if (g != null) g.SetActive(true);
            m_SubTrecute.Clear();
            m_Caseta.sizeDelta = new Vector2(k_Latime, m_InaltAcasa);
            m_Continua = false;
            Ferestre.Schimbat(true);   // (the second click of a double one does not go on with the talk)
        }

        void FaTrecutele()
        {
            const float st = 62f, sus = 52f, jos = 40f;
            var viz = Ui.Imagine("Trecute", m_Caseta, null, Color.clear);   // (takes the finger that drags, and the click)
            m_Trecute = viz.rectTransform;
            m_Trecute.anchorMin = Vector2.zero;
            m_Trecute.anchorMax = Vector2.one;
            m_Trecute.offsetMin = new Vector2(st, jos);
            m_Trecute.offsetMax = new Vector2(-st, -sus);
            var masca = viz.gameObject.AddComponent<RectMask2D>();
            masca.softness = new Vector2Int(0, 34);
            m_TrecuteFoaie = Ui.Nou("Foaia", m_Trecute);
            m_TrecuteFoaie.anchorMin = new Vector2(0f, 1f);
            m_TrecuteFoaie.anchorMax = new Vector2(1f, 1f);
            m_TrecuteFoaie.pivot = new Vector2(0.5f, 1f);
            float lat = k_Latime - 2f * st - 26f, y = 22f;
            Spusa dinainte = null;
            foreach (var s in m_Spuse)
            {
                bool acelasi = dinainte != null && dinainte.nume == s.nume && s.nume != "";
                y += dinainte == null ? 0f : acelasi ? 10f : 24f;
                if (s.nume != "" && !acelasi) y += Rand(s.nume, 23f, Auriu, FonturiActul1.GeorgiaBold(m_Tema.font), y) + 3f;
                y += Rand((s.aleasa ? "<color=#D9B45A>›</color> " : "") + Ui.Legat(s.text), k_TrecuteMarime, s.gand ? CremPal : Crem,
                          s.gand ? FonturiActul1.GeorgiaItalic(m_Tema.font) : FonturiActul1.Georgia(m_Tema.font), y);
                dinainte = s;
            }
            y += 22f;
            m_TrecuteFoaie.sizeDelta = new Vector2(0f, y);
            m_InaltulTrecutelor = Mathf.Clamp(y + sus + jos, m_InaltAcasa, Mathf.Max(m_InaltAcasa, Mathf.Min(k_TrecuteInalt, m_Root.rect.height - 130f)));   // (as high as they ask)

            float Rand(string text, float marime, Color c, TMP_FontAsset f, float la)
            {
                var t = Ui.Text("Rand", m_TrecuteFoaie, text, marime, c, TextAlignmentOptions.TopLeft, f);
                t.richText = true;
                t.lineSpacing = 12f;
                float h = t.GetPreferredValues(text, lat, 4000f).y + 2f;
                Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(lat, h), new Vector2(0f, -la));
                return h;
            }

            var bara = Ui.Imagine("Bara trecutelor", m_Trecute, null, new Color(AurBara.r, AurBara.g, AurBara.b, 0.12f));
            bara.rectTransform.anchorMin = new Vector2(1f, 0f);
            bara.rectTransform.anchorMax = Vector2.one;
            bara.rectTransform.pivot = new Vector2(1f, 0.5f);
            bara.rectTransform.sizeDelta = new Vector2(k_LatBara, -30f);
            bara.rectTransform.anchoredPosition = Vector2.zero;
            var maner = Ui.Imagine("Maner", bara.rectTransform, s_Forme.rotunjit, AurBara);
            maner.type = Image.Type.Sliced;
            maner.pixelsPerUnitMultiplier = 32f / k_LatBara;
            Ui.Umple(maner.rectTransform);
            var sb = bara.gameObject.AddComponent<Scrollbar>();
            sb.transition = Selectable.Transition.None;
            sb.direction = Scrollbar.Direction.BottomToTop;
            sb.targetGraphic = maner;
            sb.handleRect = maner.rectTransform;
            var sr = viz.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 0f;   // (the wheel, wherever the mouse is: Trecutele)
            sr.viewport = m_Trecute;
            sr.content = m_TrecuteFoaie;
            sr.verticalScrollbar = sb;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            LaMouse.Pe(viz.gameObject).clic = InchideTrecutele;
            // it opens at the end, a notch up: the line before the one on the screen is in sight at once
            float inalt = m_InaltulTrecutelor - sus - jos, capat = Mathf.Max(0f, y - inalt);
            m_TrecuteFoaie.anchoredPosition = new Vector2(0f, capat);
            m_TrecuteSpre = Mathf.Max(0f, capat - k_Treapta);
            m_TrecuteMerg = capat > 0f;
        }
    }
}
