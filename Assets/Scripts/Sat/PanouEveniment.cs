using System.Collections.Generic;
using FangsHonor.Interfata;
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

        static int s_Deschise;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Deschise = 0;

        void OnEnable() => s_Deschise++;

        void OnDisable() => s_Deschise = Mathf.Max(0, s_Deschise - 1);

        bool m_Jurnal = true;

        TemaInterfata m_Tema;
        RectTransform m_Panou;
        TextMeshProUGUI m_Text;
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
            float y = Titlu(28f);
            m_Text = Ui.Text("Text", m_Panou, m_E.text, 21f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Text.fontStyle = FontStyles.Italic;
            float h = m_Text.GetPreferredValues(m_E.text, k_Latime - 80f, 400f).y + 6f;
            Ui.Pune(m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(k_Latime - 80f, h), new Vector2(40f, -y));
            y += h + 18f;
            foreach (var o in m_E.optiuni)
            {
                if (!Calatoria.Vizibila(o)) continue;
                string deCe = Calatoria.DeCeNu(o);
                var optiune = o;
                var b = Buton(deCe == null ? o.text : $"{o.text} <size=75%>({deCe})</size>", y, deCe == null, () => Alege(optiune));
                y += 58f;
                m_Butoane.Add(b);
            }
            y += 20f;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_Latime, y), new Vector2(0f, 40f));
        }

        // a button on the blue band, the whole panel's width
        GameObject Buton(string text, float y, bool poate, System.Action clic)
        {
            var im = Ui.Imagine("Optiune", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = m_Tema.banda != null ? 2.2f : 1.4f;
            Ui.Pune(im.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Latime - 60f, 52f), new Vector2(0f, -y));
            var t = Ui.Umbra(Ui.Text("Text", im.rectTransform, text, 21f, poate ? Auriu : Stins, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            // a long option shrinks to fit its band (the text was checked on every band)
            t.enableAutoSizing = true;
            t.fontSizeMin = 15f;
            t.fontSizeMax = 21f;
            Ui.Umple(t.rectTransform, 50f, 2f);
            if (!poate)
            {
                im.color = new Color(0.6f, 0.6f, 0.6f, 0.8f);
                return im.gameObject;
            }
            var lm = LaMouse.Buton(im.gameObject, 1.03f);
            lm.intra += () => im.color = new Color(1.2f, 1.15f, 1.05f);
            lm.iese += () => im.color = Color.white;
            lm.clic += () => clic?.Invoke();
            return im.gameObject;
        }

        void Alege(Calatoria.Optiune o)
        {
            foreach (var b in m_Butoane) Destroy(b);
            m_Butoane.Clear();
            var linii = Calatoria.Aplica(o, out float ore, out string lupta);
            if (m_Jurnal) JurnalulDrumului.Scrie($"{m_E.titlu}. {o.text}: {o.urmare}");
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
            m_Text.text = text;
            m_Text.richText = true;
            float y = m_Text.rectTransform.anchoredPosition.y * -1f;
            float h = m_Text.GetPreferredValues(text, k_Latime - 80f, 400f).y + 6f;
            m_Text.rectTransform.sizeDelta = new Vector2(k_Latime - 80f, h);
            y += h + 18f;
            Buton(lupta != null ? "La luptă" : "Mai departe", y, true, () => Gata = true);
            y += 58f + 20f;
            m_Panou.sizeDelta = new Vector2(k_Latime, y);
        }
    }
}
