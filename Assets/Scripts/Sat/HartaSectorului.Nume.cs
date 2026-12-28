using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The names of the places on the sector's map (accepted by the author, 23 December 2026; the study's Î9): on small
    /// plates of parchment, Act 1's, to be read from any distance, and pressed like the place itself. Before a name, a
    /// house (one can go in) or crossed swords (a known danger); over the place the mission's step of now leads to, the
    /// gold "!". A name never lies under a tent of the way shown, under the marker, or under another name: when the spot
    /// it has in the data is taken, it slides to the nearest free one. They are not all in sight at once (decided by the author, 28
    /// December 2026): a small button under the map's own name shows them and hides them; hidden, only the plate of the place under the
    /// mouse comes, in its own spot, and that of the place whose sheet is open. The "!" stays.
    /// </summary>
    public partial class HartaSectorului
    {
        class NumeLoc
        {
            public Loc loc;
            public RectTransform rt;
            public Image placa, semn;
            public TextMeshProUGUI text;
            public Vector2 marime;      // px
            public Vector2 acum, spre;  // its middle, on the picture: where it is, where it goes
            public CanvasGroup grup;
        }

        readonly List<NumeLoc> m_Nume = new List<NumeLoc>();
        string m_SubNume;   // the plate under the mouse
        RectTransform m_Misiune;
        float m_SemnePana;
        Loc m_LoculMisiunii;

        const float k_NumeInalt = 36f, k_NumeInaltMic = 31f;

        void CreeazaNumele()
        {
            foreach (var l in locuri)
            {
                var n = new NumeLoc { loc = l };
                float h = l.mic ? k_NumeInaltMic : k_NumeInalt;
                n.placa = Pergament.Placuta("Nume " + l.id, m_Strat, h);
                n.rt = n.placa.rectTransform;
                n.grup = n.placa.gameObject.AddComponent<CanvasGroup>();
                n.grup.alpha = 0f;
                n.text = Ui.Text("Text", n.rt, l.nume, l.mic ? 17f : 20f, Pergament.Maro, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(m_Tema.font));
                n.text.textWrappingMode = TextWrappingModes.NoWrap;
                n.semn = Ui.Imagine("Semn", n.rt, null, Pergament.Maro);
                n.semn.preserveAspect = true;
                n.semn.raycastTarget = false;
                var lm = LaMouse.Pe(n.placa.gameObject);
                lm.intra += () => m_SubNume = l.id;
                lm.iese += () => { if (m_SubNume == l.id) m_SubNume = null; };
                lm.clic += () => Clic(l);
                m_Nume.Add(n);
            }
            m_Misiune = Ui.Nou("Semnul misiunii", m_Strat);
            Ui.Pune(m_Misiune, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), Vector2.zero);
            var s = Pergament.SemnMisiune(m_Misiune, m_Tema, 34f);
            Ui.Umple(s.rectTransform);
            m_Misiune.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            m_Misiune.gameObject.SetActive(false);
            SemneleNumelor();
            AseazaNumele();
            foreach (var n in m_Nume) n.acum = n.spre;
        }

        // the sign before each name, by what is there now, and the plate as long as both
        void SemneleNumelor()
        {
            foreach (var n in m_Nume)
            {
                float h = n.loc.mic ? k_NumeInaltMic : k_NumeInalt, capat = h * 0.9f;
                bool pericol = BarieraLa(n.loc) != null;
                n.semn.sprite = pericol ? Pictograme.Sabii : !string.IsNullOrEmpty(n.loc.vedere) ? Pictograme.Casa : null;
                n.semn.color = pericol ? Pergament.Rosu : Pergament.Maro;
                n.semn.gameObject.SetActive(n.semn.sprite != null);
                float s = n.semn.sprite != null ? 20f : 0f, w = n.text.GetPreferredValues(n.loc.nume, 1000f, 40f).x + 1f;
                Ui.Pune(n.semn.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 18f), new Vector2(capat, 0f));
                Ui.Pune(n.text.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, h), new Vector2(capat + s, 1f));
                n.marime = new Vector2(2f * capat + s + w, h);
                n.rt.sizeDelta = n.marime;
            }
        }

        /// <summary>The place the main mission's step of now leads to: the one it asks to be reached, or the one whose
        /// barrier it asks to be opened (null = none on this map, or the group is there).</summary>
        Loc LoculMisiunii()
        {
            var semne = Misiunile.Principala?.Acum?.pas?.semne;
            if (string.IsNullOrEmpty(semne)) return null;
            foreach (var x in semne.Split(','))
            {
                string s = x.Trim();
                Loc l = s.StartsWith("ajuns_") ? Gaseste(s.Substring(6))
                    : s == "@plecat" ? Gaseste(bariere.FirstOrDefault()?.ocolis)
                    : Gaseste(bariere.Find(b => b.liber == s)?.loc);
                if (l != null) return l == Aici ? null : l;
            }
            return null;
        }

        // ---------------------------------------------------------------- where each one stands

        // Each name at the free spot nearest to its own (the data's), by what a spot would cover. The chosen place's
        // first, then the large ones, so that they are the ones that keep theirs.
        void AseazaNumele()
        {
            if (m_Strat == null || m_Nume.Count == 0) return;
            var oprit = new List<Rect>();      // what a name may not lie on
            var puncte = new List<Vector2>();  // what it had better not
            foreach (var r in m_Popasuri.Concat(m_PopasuriAlte))
                if (r.gameObject.activeSelf) oprit.Add(new Rect(r.anchoredPosition.x - 25f, -r.anchoredPosition.y - 25f, 56f, 54f));
            foreach (var s in m_Vazute)
                if (s.rt.gameObject.activeSelf)
                    oprit.Add(new Rect(s.rt.anchoredPosition.x - s.rt.sizeDelta.x / 2f - 2f, -s.rt.anchoredPosition.y - s.rt.sizeDelta.y / 2f - 2f, s.rt.sizeDelta.x + 4f, s.rt.sizeDelta.y + 4f));
            foreach (var d in m_Puncte.Concat(m_PuncteAlte))
                if (d.gameObject.activeSelf) puncte.Add(new Vector2(d.rectTransform.anchoredPosition.x, -d.rectTransform.anchoredPosition.y));
            if (!InMers) oprit.Add(new Rect(m_Grup.x - 36f, m_Grup.y - 98f, 92f, 104f));   // the marker, and how the group goes beside it
            if (m_Plan != null) oprit.Add(new Rect(m_Plan.spre.poz.x - 27f, m_Plan.spre.poz.y - 27f, 54f, 54f));
            if (m_LoculMisiunii != null) oprit.Add(new Rect(m_LoculMisiunii.poz.x - 22f, m_LoculMisiunii.poz.y - 70f, 44f, 44f));
            oprit.AddRange(PesteHarta());

            foreach (var n in m_Nume.OrderBy(x => m_Plan != null && x.loc == m_Plan.spre ? 0 : x.loc.mic ? 2 : 1))
            {
                var baza = n.loc.eticheta != Vector2.zero ? n.loc.eticheta : n.loc.poz + new Vector2(0f, 64f);
                float best = float.MaxValue;
                foreach (var o in Locuri(n, baza))
                {
                    var c = new Vector2(Mathf.Clamp(o.x, n.marime.x / 2f + 6f, 1914f - n.marime.x / 2f), Mathf.Clamp(o.y, n.marime.y / 2f + 6f, 1074f - n.marime.y / 2f));
                    var loc = new Rect(c.x - n.marime.x / 2f - 3f, c.y - n.marime.y / 2f - 3f, n.marime.x + 6f, n.marime.y + 6f);
                    float cost = Vector2.Distance(c, baza);
                    foreach (var r in oprit)
                        if (r.Overlaps(loc)) cost += 2000f + Mathf.Min(r.xMax, loc.xMax) - Mathf.Max(r.xMin, loc.xMin) + Mathf.Min(r.yMax, loc.yMax) - Mathf.Max(r.yMin, loc.yMin);
                    if (cost >= best) continue;
                    foreach (var p in puncte) if (loc.Contains(p)) cost += 7f;
                    if (cost >= best) continue;
                    best = cost;
                    n.spre = c;
                }
                if (Joc.DenumirileHartii) oprit.Add(new Rect(n.spre.x - n.marime.x / 2f - 2f, n.spre.y - n.marime.y / 2f - 2f, n.marime.x + 4f, n.marime.y + 4f));
            }
        }

        // the spots tried for a name: its own, some steps round it, and the four sides of its place
        static IEnumerable<Vector2> Locuri(NumeLoc n, Vector2 baza)
        {
            yield return baza;
            for (int pas = 1; pas <= 7; pas++)
                for (int u = 0; u < 16; u++)
                {
                    float a = u * Mathf.PI / 8f;
                    yield return baza + new Vector2(Mathf.Cos(a) * pas * 22f, Mathf.Sin(a) * pas * 14f);
                }
            var p = n.loc.poz;
            float lat = n.marime.x / 2f + 40f;
            yield return p + new Vector2(lat, 0f);
            yield return p - new Vector2(lat, 0f);
            yield return p + new Vector2(0f, 52f);
            yield return p - new Vector2(0f, 60f);
        }

        // the parts of the picture under the interface's own pieces, in the picture's pixels: the faces and the
        // provisions, the pinned note, the place's name, the day's signs and the buttons, the map's icon; and the sheet
        IEnumerable<Rect> PesteHarta()
        {
            yield return new Rect(0f, 0f, 690f, 130f);
            yield return new Rect(0f, 130f, 410f, 150f);
            yield return new Rect(0f, 280f, 326f, 150f);
            yield return new Rect(780f, 0f, 360f, 134f);
            yield return new Rect(1150f, 0f, 770f, 140f);
            yield return new Rect(1540f, 130f, 380f, 72f);
            yield return new Rect(1740f, 900f, 180f, 180f);
            if (m_Card != null && m_Card.gameObject.activeSelf) yield return new Rect(k_FoaieX, k_FoaieJos - k_InaltFoaie, k_LatFoaie, k_InaltFoaie);
            // the road's band while they walk ("Baum" stood with its lower edge on it)
            if (Calatoria.Activa) yield return new Rect((1920f - BandaDrumului.Lat) / 2f, 1080f - BandaDrumului.Jos - BandaDrumului.Inalt - 4f, BandaDrumului.Lat, BandaDrumului.Inalt);
        }

        // ---------------------------------------------------------------- all of them, or only the one under the mouse

        RectTransform m_BtnNume;
        CanvasGroup m_BtnNumeGrup;
        TextMeshProUGUI m_BtnNumeText;
        bool? m_NumeToate;   // what the button says now

        void CreeazaButonulNumelor()
        {
            var p = Pergament.Placuta("Denumirile", m_Fise, 34f);
            m_BtnNume = p.rectTransform;
            m_BtnNumeGrup = p.gameObject.AddComponent<CanvasGroup>();
            m_BtnNumeText = Ui.Cerneala(Ui.Text("Text", m_BtnNume, "", 16.5f, Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Tema.font)), 0.06f);
            m_BtnNumeText.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(m_BtnNumeText.rectTransform);
            var lumina = Ui.Imagine("Sub mouse", m_BtnNume, Pergament.Forme.pata, new Color(1f, 0.78f, 0.3f, 0.55f));
            lumina.raycastTarget = false;
            Ui.Umple(lumina.rectTransform, -26f, -22f);
            lumina.transform.SetAsFirstSibling();
            lumina.enabled = false;
            var lm = LaMouse.Buton(p.gameObject, 1.05f);
            lm.intra += () => lumina.enabled = true;
            lm.iese += () => lumina.enabled = false;
            lm.clic += () =>
            {
                Joc.DenumirileHartii = !Joc.DenumirileHartii;
                AseazaNumele();
            };
        }

        // under the map's name (under the day of the way, on the road); not over an event, the camp, or a talk
        void ButonulNumelor(bool toate)
        {
            bool arata = !PanouEveniment.Deschis && !TaberaNoptii.Deschisa && !SatNavigare.Instanta.interfata.HudAscuns;
            m_BtnNumeGrup.alpha = Mathf.MoveTowards(m_BtnNumeGrup.alpha, arata ? 1f : 0f, Time.unscaledDeltaTime / 0.15f);
            m_BtnNumeGrup.blocksRaycasts = arata;
            m_BtnNume.anchoredPosition = new Vector2(0f, Calatoria.Activa ? -122f : -98f);
            if (m_NumeToate == toate) return;
            m_NumeToate = toate;
            m_BtnNumeText.text = toate ? "Ascunde denumirile" : "Arată denumirile";
            Ui.Pune(m_BtnNume, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(m_BtnNumeText.GetPreferredValues(m_BtnNumeText.text, 1000f, 40f).x + 58f, 34f), m_BtnNume.anchoredPosition);
        }

        // ---------------------------------------------------------------- each frame

        // the plates follow the map's light (dimmer at night), the one under the mouse and the chosen one bright and a
        // little larger; the card of the one under the mouse
        void AprindeNumele()
        {
            m_SemnePana -= Time.unscaledDeltaTime;
            if (m_SemnePana <= 0f)
            {
                m_SemnePana = 0.5f;
                var inainte = m_LoculMisiunii;
                m_LoculMisiunii = LoculMisiunii();
                SemneleNumelor();
                if (inainte != m_LoculMisiunii) AseazaNumele();
                m_Misiune.gameObject.SetActive(m_LoculMisiunii != null);
            }
            if (m_LoculMisiunii != null)
                m_Misiune.anchoredPosition = new Vector2(m_LoculMisiunii.poz.x, -m_LoculMisiunii.poz.y + 48f + 3f * Mathf.Sin(Time.unscaledTime * 2.4f));

            var noapte = Color.Lerp(Color.white, new Color(0.62f, 0.64f, 0.76f), TimpSat.Intuneric);
            string sub = InMers || PanouEveniment.Deschis ? null : m_SubNume ?? m_Sub;
            bool toate = Joc.DenumirileHartii;
            ButonulNumelor(toate);
            float t = 1f - Mathf.Exp(-Time.unscaledDeltaTime * 14f);
            foreach (var n in m_Nume)
            {
                bool arata = toate || n.loc.id == sub || FoaieDeschisa && n.loc == m_CardLoc;
                if (n.grup.alpha <= 0.01f) n.acum = n.spre;   // (it comes in its own spot, it doesn't slide there)
                n.grup.alpha = Mathf.MoveTowards(n.grup.alpha, arata ? 1f : 0f, Time.unscaledDeltaTime / 0.14f);
                n.grup.blocksRaycasts = arata;
                bool aprins = n.loc.id == sub || (m_Plan != null && n.loc == m_Plan.spre);
                n.placa.color = Color.Lerp(n.placa.color, aprins ? Color.white : noapte * new Color(0.95f, 0.94f, 0.92f), t);
                float k = Mathf.Lerp(n.rt.localScale.x, n.loc.id == sub ? 1.08f : aprins ? 1.04f : 1f, t);
                n.rt.localScale = new Vector3(k, k, 1f);
                n.acum = Vector2.Distance(n.acum, n.spre) < 0.5f ? n.spre : Vector2.Lerp(n.acum, n.spre, t);
                n.rt.anchorMin = n.rt.anchorMax = Vector2.up;
                n.rt.pivot = new Vector2(0.5f, 0.5f);
                n.rt.anchoredPosition = new Vector2(n.acum.x, -n.acum.y);
            }
        }
    }
}
