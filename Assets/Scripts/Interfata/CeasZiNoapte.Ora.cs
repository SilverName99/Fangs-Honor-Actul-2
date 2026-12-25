using FangsHonor.Lumina;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The hour and the date under the dial, on the parchment plate of Act 1's own clock, with the weather's sign before the
    /// hour. While the mouse is on something that takes time, the hour is followed by the one it leads to (10:00, an arrow,
    /// 10:15), and once a way is walked how long it was rises for a moment from under the plate ("+15 minute"): going
    /// takes time, coming back does not, and nobody has to say it.
    /// </summary>
    public partial class CeasZiNoapte
    {
        const float k_OraLata = 256f, k_OraInalta = 84f, k_OraCapat = 46f;   // the plate, and what its pointed ends take of it
        const float k_Mare = 30f, k_Mic = 21.5f;                              // the hour alone; the two hours beside each other

        RectTransform m_Randul, m_Sageata, m_SemnOra;
        TextMeshProUGUI m_OraSpre, m_Trecut;
        CanvasGroup m_TrecutG;
        float m_Spre, m_SpreAratat, m_TrecutDe = 99f;

        /// <summary>The plate, under the dial's straight edge.</summary>
        void FaOra(RectTransform root, TemaInterfata tema, float inaltime)
        {
            m_Trecut = Ui.Umbra(Ui.Text("Trecut", root, "", 21f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 1f);
            m_Trecut.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(m_Trecut.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(240f, 30f), Vector2.zero);
            m_TrecutG = m_Trecut.gameObject.AddComponent<CanvasGroup>();
            m_TrecutG.alpha = 0f;

            var p = Pergament.Placuta("Ora", root, 70f).rectTransform;   // (higher than its ends ask: two rows)
            Ui.Pune(p, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(k_OraLata, k_OraInalta), new Vector2(0f, inaltime * 0.06f));
            m_Randul = Ui.Nou("Randul", p);
            Ui.Pune(m_Randul, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_OraLata, 34f), new Vector2(0f, -11f));
            m_Ora = Cifre("Ora", tema, Pergament.Maro);
            m_OraSpre = Cifre("OraSpre", tema, Pergament.Rosu);
            // the arrow between them, drawn (Georgia has none): a line and its point
            m_Sageata = Ui.Nou("Sageata", m_Randul);
            Ui.Pune(m_Sageata, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 12f), Vector2.zero);
            Linia(new Vector2(0f, 0f), 19f, 0f);
            Linia(new Vector2(19.5f, 0f), 8f, 145f);
            Linia(new Vector2(19.5f, 0f), 8f, -145f);

            m_Moment = Pergament.Scrie(p, tema, "Data", "", 18f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, 0f, 0f, 0f, TextAlignmentOptions.Center);
            Ui.Pune(m_Moment.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(k_OraLata - 2f * k_OraCapat - 2f, 24f), new Vector2(0f, 14f));   // ("Miercuri, 17 Brumărel" too, clear of the ends)
            Pergament.Incape(m_Moment, 15f, true);
        }

        TextMeshProUGUI Cifre(string nume, TemaInterfata tema, Color c)
        {
            var t = Ui.Cerneala(Ui.Text(nume, m_Randul, "", k_Mare, c, TextAlignmentOptions.Left, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        void Linia(Vector2 varf, float lung, float unghi)
        {
            var l = Ui.Imagine("Linie", m_Sageata, null, Pergament.Rosu);
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lung, 2f), varf);
            l.rectTransform.localRotation = Quaternion.Euler(0f, 0f, unghi);
        }

        /// <summary>What of the clock can be pressed: the dial's frame and the hour's plate.</summary>
        public System.Collections.Generic.IEnumerable<GameObject> Apasabile
        {
            get
            {
                var rama = transform.Find("Arc/Rama").GetComponent<Image>();
                rama.raycastTarget = true;
                yield return rama.gameObject;
                if (m_Randul != null) yield return PlacaOrei.gameObject;
            }
        }

        /// <summary>The hour's plate.</summary>
        public RectTransform PlacaOrei => (RectTransform)m_Randul.parent;

        /// <summary>What stands before the hour (the weather's sign): it is laid with it, and gives its place to the arrow.</summary>
        public RectTransform SemnOra
        {
            set
            {
                m_SemnOra = value;
                m_MinutAratat = -1;
            }
        }

        /// <summary>How many hours what is under the mouse would take (0: nothing does): the hour it leads to is shown.</summary>
        public float Spre { set => m_Spre = Mathf.Max(0f, value); }

        /// <summary>So much time has just gone by at once: it rises from under the plate for a moment.</summary>
        public void Trecut(float ore)
        {
            if (m_Trecut == null || ore <= 0f) return;
            int m = Mathf.RoundToInt(ore * 60f);
            m_Trecut.text = "+" + (m % 60 == 0 ? Sat.HartaSectorului.Cate(m / 60, "oră", "ore") : m > 60 ? $"{m / 60}:{m % 60:00} ore" : Sat.HartaSectorului.Cate(m, "minut", "minute"));
            m_TrecutDe = 0f;
        }

        static string Ceas(int minut) => $"{minut / 60 % 24:00}:{minut % 60:00}";

        void ScrieOra()
        {
            if (m_Ora == null) return;
            const float sta = 1.7f;
            m_TrecutDe += Time.unscaledDeltaTime;
            m_TrecutG.alpha = m_TrecutDe > sta ? 0f : Mathf.Min(m_TrecutDe / 0.2f, (sta - m_TrecutDe) / 0.5f, 1f);
            m_Trecut.rectTransform.anchoredPosition = new Vector2(0f, -k_OraInalta + 2f - 12f * Mathf.SmoothStep(0f, 1f, m_TrecutDe / 0.5f));

            // the nearest minute: on the road seen up close, dusk stops the walk a few seconds before 19:00 (and the last
            // seconds before midnight are already the next day's, in the date too)
            int cheie = timp.Ziua * 1440 + Mathf.FloorToInt(timp.Ora * 60f + 0.5f);
            if (cheie == m_MinutAratat && m_Spre == m_SpreAratat) return;
            m_MinutAratat = cheie;
            m_SpreAratat = m_Spre;
            var d = Calendar.Data(cheie / 1440);
            m_Moment.text = $"{d.ziSaptamana}, {d.zi} {d.luna}";   // (the year is on the card of time)
            bool spre = m_Spre > 0f;
            m_Ora.text = Ceas(cheie % 1440);
            m_OraSpre.text = spre ? Ceas(cheie % 1440 + Mathf.RoundToInt(m_Spre * 60f)) : "";
            m_Ora.fontSize = m_OraSpre.fontSize = spre ? k_Mic : k_Mare;

            // the row, laid from its middle: the sign and the hour, or the two hours with the arrow between
            float lo = Lat(m_Ora), ls = spre ? Lat(m_OraSpre) : 0f, gol = 7f;
            bool semn = !spre && m_SemnOra != null;
            float lung = spre ? lo + gol + 20f + gol + ls : lo + (semn ? m_SemnOra.sizeDelta.x + gol : 0f);
            float x = (k_OraLata - lung) / 2f;
            if (m_SemnOra != null) m_SemnOra.gameObject.SetActive(!spre);
            if (semn)
            {
                m_SemnOra.position = m_Randul.TransformPoint(new Vector3(x + m_SemnOra.sizeDelta.x / 2f - k_OraLata / 2f, -17f));
                x += m_SemnOra.sizeDelta.x + gol;
            }
            Pune(m_Ora.rectTransform, x, lo);
            x += lo + gol;
            m_Sageata.gameObject.SetActive(spre);
            m_Sageata.anchoredPosition = new Vector2(x, -1f);
            Pune(m_OraSpre.rectTransform, x + 20f + gol, ls);
        }

        static float Lat(TextMeshProUGUI t) => t.GetPreferredValues(t.text, 400f, 40f).x + 1f;

        static void Pune(RectTransform rt, float x, float w) => Ui.Pune(rt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, 34f), new Vector2(x, 0f));
    }
}
