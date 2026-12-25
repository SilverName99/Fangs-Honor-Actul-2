using System.Collections.Generic;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What happens on the road (decided by the author): a panel in the middle of the screen, over a darkened world, with
    /// what happens and the options (to flee, to fight, others; some only with someone in the group, some only with
    /// enough rations or coins). An option chosen shows what follows and what it cost or brought, then "Mai departe"
    /// (or "La luptă"). The walk waits for it. On the sector's map and on the road seen up close.
    /// </summary>
    public class PanouEveniment : MonoBehaviour
    {
        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);
        static Color Verde => new Color(0.55f, 0.95f, 0.45f);
        static Color Rosu => new Color(1f, 0.45f, 0.36f);
        const float k_Latime = 640f;

        /// <summary>The panel is closed: what was chosen.</summary>
        public bool Gata { get; private set; }
        public float Ore { get; private set; }
        public string Lupta { get; private set; }
        /// <summary>The option chosen (a talk may go on with another).</summary>
        public Calatoria.Optiune Aleasa { get; private set; }

        /// <summary>An event's panel is on the screen, waiting for its choice: the view under it stays as it is (Esc, the
        /// right button and the map's icon do nothing until it is answered).</summary>
        public static bool Deschis => s_Deschise > 0;

        [Uitat("which window is open now")] static int s_Deschise;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Deschise = 0;

        void OnEnable() => s_Deschise++;

        void OnDisable() => s_Deschise = Mathf.Max(0, s_Deschise - 1);

        bool m_Jurnal = true;

        TemaInterfata m_Tema;
        RectTransform m_Panou;
        TextMeshProUGUI m_Text;
        Forme m_Forme;
        readonly List<GameObject> m_Butoane = new List<GameObject>();
        Calatoria.Eveniment m_E;

        /// <summary>Shows it; <paramref name="jurnal"/> = what is chosen goes in the road's journal (not for the talks in
        /// a village).</summary>
        public static PanouEveniment Arata(RectTransform panza, TemaInterfata tema, Calatoria.Eveniment e, bool jurnal = true)
        {
            // the world darkens behind it, and takes no clicks
            var fond = Ui.Imagine("Eveniment", panza, null, new Color(0f, 0f, 0f, 0.45f));
            Ui.Umple(fond.rectTransform, -10f, -10f);
            var p = fond.gameObject.AddComponent<PanouEveniment>();
            p.m_Tema = tema;
            p.m_E = e;
            p.m_Jurnal = jurnal;
            var f = Ui.Imagine("Panou", fond.rectTransform, tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.3f;
            p.m_Panou = f.rectTransform;
            p.Construieste();
            return p;
        }

        float Titlu(float y)
        {
            var t = Ui.Umbra(Ui.Text("Titlu", m_Panou, m_E.titlu, 27f, Auriu, TextAlignmentOptions.Top, m_Tema.FontTitlu));
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(k_Latime - 60f, 44f), new Vector2(30f, -y));
            y += 44f;
            if (m_Tema.ornament != null)
            {
                var o = Ui.Imagine("Ornament", m_Panou, m_Tema.ornament);
                o.preserveAspect = true;
                o.raycastTarget = false;
                Ui.Pune(o.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(160f, 26f), new Vector2(0f, -y));
                y += 30f;
            }
            return y;
        }

        void Construieste()
        {
            float y = Titlu(Imaginea());
            var optiuni = m_E.optiuni.FindAll(Calatoria.Vizibila);
            bool fete = optiuni.Exists(o => Al(o.cine) != null);
            m_Text = Ui.Text("Text", m_Panou, Ui.Legat(m_E.text), 21f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Text.fontStyle = FontStyles.Italic;
            float h = m_Text.GetPreferredValues(m_Text.text, k_Latime - 80f, 400f).y + 6f;
            Ui.Pune(m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(k_Latime - 80f, h), new Vector2(40f, -y));
            y += h + 18f;
            foreach (var o in optiuni)
            {
                string deCe = Calatoria.DeCeNu(o);
                var optiune = o;
                var b = Optiune(o.text, deCe ?? string.Join(" · ", Calatoria.Costuri(o)), Al(o.cine), fete, y, deCe == null, () => Alege(optiune));
                y += 58f;
                m_Butoane.Add(b);
            }
            y += 20f;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_Latime, y), new Vector2(0f, 40f));
        }

        // the event's painting (Resources/Evenimente), at the top, in a thin gold frame; returns where the title begins.
        // Without one, the panel is as it always was
        float Imaginea()
        {
            m_Forme = new Forme();
            var s = Resources.Load<Sprite>("Evenimente/" + (string.IsNullOrEmpty(m_E.imagine) ? m_E.id : m_E.imagine));
            if (s == null) return 28f;
            const float margine = 20f;
            float w = k_Latime - 2f * margine, h = Mathf.Round(w * s.rect.height / s.rect.width);
            var im = Ui.Imagine("Imagine", m_Panou, s);
            im.raycastTarget = false;
            Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(margine, -margine));
            var ch = Ui.Imagine("Chenar", im.rectTransform, m_Forme.chenar, new Color(0.78f, 0.6f, 0.3f));
            ch.type = Image.Type.Sliced;
            ch.pixelsPerUnitMultiplier = 2f;
            ch.raycastTarget = false;
            Ui.Umple(ch.rectTransform, -2f, -2f);
            return margine + h + 14f;
        }

        // the one of the group whose doing an option is (null: anyone's)
        static Grupul.Membru Al(string cine)
        {
            if (string.IsNullOrEmpty(cine)) return null;
            foreach (var m in Grupul.Membri)
                if (m.fisa != null && m.fisa.nume == cine) return m;
            return null;
        }

        // an option: its words from the left, what it costs (or why it can't be chosen) in small letters at the right
        // end, and at the left the face of the one who does it (a review's question, agreed by the author: "whose merit it is")
        GameObject Optiune(string text, string cost, Grupul.Membru cine, bool fete, float y, bool poate, System.Action clic)
        {
            var b = Benzi.Buton(Benzi.Fel.Alegere, m_Panou, m_Tema, text, clic, poate: poate, literaMin: 15f, margine: 50f, crestere: 1.03f, nume: "Optiune");
            Ui.Pune(b.rt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Latime - 60f, 52f), new Vector2(0f, -y));
            float stanga = fete ? 88f : 54f, dreapta = 50f;
            if (cine != null)
            {
                var m = Medalion.Creeaza(b.rt, m_Tema, m_Forme, 34f, false, false);
                m.Cer(m_Tema.Cer(0, false));
                m.ArataMembru(cine);
                foreach (var g in m.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;   // the click is the button's
                Ui.Pune((RectTransform)m.transform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(62f, 1f));
            }
            if (!string.IsNullOrEmpty(cost))
            {
                var c = Ui.Text("Cost", b.rt, cost, 16.5f, new Color(0.34f, 0.04f, 0.015f), TextAlignmentOptions.MidlineRight, FonturiActul1.GeorgiaBold(m_Tema.font));
                c.textWrappingMode = TextWrappingModes.NoWrap;
                float w = c.GetPreferredValues(cost, 1000f, 40f).x + 2f;
                Ui.Pune(c.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(w, 40f), new Vector2(-dreapta, 1f));
                dreapta += w + 14f;
            }
            b.text.alignment = TextAlignmentOptions.MidlineLeft;
            b.text.rectTransform.offsetMin = new Vector2(stanga, b.text.rectTransform.offsetMin.y);
            b.text.rectTransform.offsetMax = new Vector2(-dreapta, b.text.rectTransform.offsetMax.y);
            return b.gameObject;
        }

        // a button the whole panel's width: an option on the parchment scroll (a choice among several), what follows
        // it ("Mai departe", "La luptă") on the leather strap (Benzi). A long option shrinks to fit its band (the text
        // was checked on every band); one that cannot be chosen is dimmed and takes no click
        GameObject Buton(string text, float y, bool poate, System.Action clic, Benzi.Fel fel = Benzi.Fel.Alegere)
        {
            var b = Benzi.Buton(fel, m_Panou, m_Tema, text, clic, poate: poate, literaMin: 15f, margine: 50f, crestere: 1.03f, nume: "Optiune");
            Ui.Pune(b.rt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Latime - 60f, 52f), new Vector2(0f, -y));
            return b.gameObject;
        }

        void Alege(Calatoria.Optiune o)
        {
            foreach (var b in m_Butoane) Destroy(b);
            m_Butoane.Clear();
            var linii = Calatoria.Aplica(o, out float ore, out string lupta);
            // its own line in the journal (Surse/Drum/evenimente.txt), told in the past; a fight writes its line at its end
            // (with whom, and how it went), and a choice that nothing follows, like waiting at the bridge, leaves none
            if (m_Jurnal && lupta == null)
            {
                string rand = !string.IsNullOrEmpty(o.jurnal) ? o.jurnal : !string.IsNullOrEmpty(o.urmare) ? $"{m_E.titlu}. {o.urmare}" : null;
                if (rand != null) JurnalulDrumului.Scrie(rand);
            }
            Ore = ore;
            Lupta = lupta;
            Aleasa = o;
            // a talk that only goes on with another, with nothing to show: at once
            if (string.IsNullOrEmpty(o.urmare) && linii.Count == 0 && lupta == null)
            {
                Gata = true;
                return;
            }
            // what follows, and what it cost or brought
            string text = o.urmare;
            if (linii.Count > 0)
            {
                text += "\n\n<i></i>";
                foreach (var (l, bine) in linii)
                    text += $"<color=#{ColorUtility.ToHtmlStringRGB(bine ? Verde : Rosu)}>{l}</color>   ";
            }
            m_Text.text = Ui.Legat(text);
            m_Text.richText = true;
            float y = m_Text.rectTransform.anchoredPosition.y * -1f;
            float h = m_Text.GetPreferredValues(m_Text.text, k_Latime - 80f, 400f).y + 6f;
            m_Text.rectTransform.sizeDelta = new Vector2(k_Latime - 80f, h);
            y += h + 18f;
            Buton(lupta != null ? "La luptă" : "Mai departe", y, true, () => Gata = true, Benzi.Fel.Fapta);
            y += 58f + 20f;
            m_Panou.sizeDelta = new Vector2(k_Latime, y);
        }
    }
}
