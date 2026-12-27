using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The choices of a talk, listed as Act 1 lists them (.alegeri.derulare-alegeri): those that don't fit scroll, with a thin
    /// gold bar beside them, and go out at the edge past which there are more; the way out of someone's menu ("La revedere.",
    /// Esc) stands under them, always in sight. At the right end of a choice, small: that he has already told all he had to
    /// say of it, or until what hour the work lasts.
    /// </summary>
    public partial class DialogSat
    {
        const float k_XBara = 1580f, k_LatBara = 10f;   // beside the choices, inside the frame
        const float k_Stins = 36f;                      // so far in from an edge they go out (Act 1's mask: 40 below, 30 above)

        static Color CremStins => new Color(0.68f, 0.62f, 0.52f);
        static Color AurBara => new Color(217f / 255f, 180f / 255f, 90f / 255f, 0.55f);

        RectMask2D m_Masca;
        RectTransform m_Bara, m_LinieIesire, m_Iesire;
        string m_ListaCui;   // the first of the choices last listed: his menu again after an answer stands where it was left
        float m_Unde;
        readonly HashSet<PovesteaSat.Alegere> m_Auzite = new HashSet<PovesteaSat.Alegere>();   // the questions already answered

        void FaLista()
        {
            m_Masca = m_Vizor.GetComponent<RectMask2D>();
            m_Masca.softness = new Vector2Int(0, Mathf.RoundToInt(2f * k_Stins));   // (it goes out over half of it)
            var fond = m_Vizor.gameObject.AddComponent<Image>();   // so that the wheel is felt between the choices too
            fond.color = Color.clear;

            var bara = Ui.Imagine("Bara", m_Caseta, null, Color.clear);
            m_Bara = bara.rectTransform;
            var maner = Ui.Imagine("Maner", m_Bara, s_Forme.rotunjit, AurBara);
            maner.type = Image.Type.Sliced;
            maner.pixelsPerUnitMultiplier = 32f / k_LatBara;   // (its round corners, as wide as the bar)
            Ui.Umple(maner.rectTransform);
            var sb = bara.gameObject.AddComponent<Scrollbar>();
            sb.transition = Selectable.Transition.None;
            sb.direction = Scrollbar.Direction.BottomToTop;
            sb.targetGraphic = maner;
            sb.handleRect = maner.rectTransform;
            m_Scroll.verticalScrollbar = sb;
            m_Scroll.inertia = false;

            var linie = Ui.Imagine("Linia iesirii", m_Caseta, null, new Color(AurBara.r, AurBara.g, AurBara.b, 0.3f));
            linie.raycastTarget = false;
            m_LinieIesire = linie.rectTransform;
        }

        /// <summary>Lays the choices, each <paramref name="h"/> high, from <paramref name="y"/> down; how much they take.</summary>
        float Aseaza(float y, float h, float gol)
        {
            foreach (Transform c in m_Lista) Destroy(c.gameObject);
            if (m_Iesire != null) Destroy(m_Iesire.gameObject);
            m_Iesire = null;
            int n = m_Alegeri.Count;
            float pas = h + gol;
            // so many are seen whole (a sixth one too, under a short line); past them the list scrolls, and shows a piece of
            // the next one
            int intregi = y + 6 * pas <= 500f ? 6 : k_Intregi;
            bool deruleaza = n > intregi, iesire = deruleaza && m_Alegeri[n - 1].inchide;
            int inLista = iesire ? n - 1 : n;
            for (int i = 0; i < inLista; i++) Buton(i, m_Alegeri[i], m_Lista, new Vector2(10f, -i * pas), h);
            float hLista = Mathf.Max(0f, inLista * pas - gol);
            float hVizor = deruleaza ? (iesire ? k_Intregi - 1 : k_Intregi) * pas + h * 0.34f : hLista;
            m_Lista.sizeDelta = new Vector2(0f, hLista);
            Ui.Pune(m_Vizor, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_Latime - 80f, hVizor), new Vector2(40f, -y));
            if (n > 0)
            {
                if (m_ListaCui != m_Alegeri[0].text) m_Unde = 0f;
                m_ListaCui = m_Alegeri[0].text;
            }
            m_Lista.anchoredPosition = new Vector2(0f, Mathf.Clamp(m_Unde, 0f, Mathf.Max(0f, hLista - hVizor)));
            m_Scroll.vertical = deruleaza && !InTrecut;
            m_Scroll.scrollSensitivity = pas / 6f;   // a notch of the wheel (6 for the interface): one choice
            m_Bara.gameObject.SetActive(deruleaza);
            Ui.Pune(m_Bara, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_LatBara, hVizor), new Vector2(k_XBara, -y));
            m_LinieIesire.gameObject.SetActive(iesire);
            if (!iesire) return hVizor;
            Ui.Pune(m_LinieIesire, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_XBara + k_LatBara - 50f, 2f), new Vector2(50f, -(y + hVizor + 7f)));
            m_Iesire = Buton(n - 1, m_Alegeri[n - 1], m_Caseta, new Vector2(50f, -(y + hVizor + 16f)), h);
            return hVizor + 16f + h;
        }

        void LateUpdate()
        {
            if (m_Alegeri.Count > 0)
            {
                // they go out only where there are more, as far as there are: elsewhere the mask's edge is moved out of the way
                m_Unde = m_Lista.anchoredPosition.y;
                float jos = m_Lista.sizeDelta.y - m_Vizor.sizeDelta.y - m_Unde;
                const float tot = k_Stins + 3f;
                var p = new Vector4(0f, -Mathf.Clamp(tot - jos, 0f, tot), 0f, -Mathf.Clamp(tot - m_Unde, 0f, tot));
                if (m_Masca.padding != p) m_Masca.padding = p;
            }
            TinePlacuta();
        }

        /// <summary>What is said at the right end of a choice, small; how much of it that takes.</summary>
        float Nota(RectTransform rt, PovesteaSat.Alegere a)
        {
            string s = a.inchide ? (m_InMeniu ? "Esc" : "") : m_Auzite.Contains(a) ? "ai mai întrebat" : PanaCand(a);
            if (s == "") return 0f;
            var t = Ui.Text("Nota", rt, s, 21f, CremStins, TextAlignmentOptions.MidlineRight, FonturiActul1.GeorgiaItalic(m_Tema.font));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform, 26f, 0f);
            return t.GetPreferredValues(s).x + 24f;
        }

        // ---------------------------------------------------------------- the questions already answered

        // a question of his menu: it brings an answer and nothing else (no goods, no work, nobody in the group, no mission)
        bool Intrebare(PovesteaSat.Alegere a)
        {
            if (!string.IsNullOrEmpty(a.efecte) || !string.IsNullOrEmpty(a.semn)) return false;
            var r = m_P.RamuraCu(a.spre);
            for (int i = 0; r != null && i < 6; i++, r = m_P.RamuraCu(r.apoi))
            {
                if (r.alegeri.Count > 0 || r.replici.Any(x => !string.IsNullOrEmpty(x.efecte))) return false;
                if (string.IsNullOrEmpty(r.apoi)) return true;
            }
            return false;
        }

        void DacaAuzita(PovesteaSat.Alegere a)
        {
            if (Intrebare(a) && Povestea.Are($"auzit:{m_Om}/{a.spre}")) m_Auzite.Add(a);
        }

        // the hamlet's talks: the option that brings nothing is the way out; a question is one that brings only an answer
        static bool Intrebare(Calatoria.Optiune o) => string.IsNullOrEmpty(o.efecte) && !string.IsNullOrEmpty(o.urmare);

        static string SemnAuzit(PovesteaSat.Discutie d, Calatoria.Optiune o) => $"auzit:{d.cine}/{o.text}";

        List<PovesteaSat.Alegere> Alegeri(PovesteaSat.Discutie d, List<Calatoria.Optiune> optiuni)
        {
            var l = optiuni.Select(o => new PovesteaSat.Alegere { text = o.text, cere = o.cere, efecte = o.efecte }).ToList();
            m_Auzite.Clear();
            for (int i = 0; i < l.Count; i++)
                if (Intrebare(optiuni[i]) && Povestea.Are(SemnAuzit(d, optiuni[i]))) m_Auzite.Add(l[i]);
            if (l.Count > 0)
            {
                var u = optiuni[l.Count - 1];
                l[l.Count - 1].inchide = string.IsNullOrEmpty(u.cere) && string.IsNullOrEmpty(u.efecte) && string.IsNullOrEmpty(u.urmare) && string.IsNullOrEmpty(u.apoi);
            }
            return l;
        }
    }
}
