using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The two sheets of things on the cabinet: the backpack's ("Rucsac"), the same at the chest and in the inventory, and
    /// the chest's ("În cufăr"). The backpack's: how many places are taken of how many, the coins beside, what waits for a
    /// place, the numbered places (a kind stretches over as many as it takes, ten in each), the gear nobody wears on a row
    /// of its own (it takes no place), and the box at the bottom: the thing picked and what can be done with it, or, with
    /// nothing picked, the rations. What is done, is done with the square picked, and it says exactly how many.
    /// </summary>
    public class FoileRucsacului
    {
        const float k = Dulapul.k;
        const float k_Text = 16.5f;   // the smallest letters on the sheets
        static Color Maro => Dulapul.Maro;
        static Color MaroText => Dulapul.MaroText;

        readonly Dulapul m_D;
        readonly bool m_CuCufar;
        readonly Action m_Refa;

        Rucsacul.Lucru m_Ales;
        bool m_AlesDinCufar;
        int m_AlesLoc;                                    // which square of it (a kind over ten has more)
        readonly List<string> m_Ratie = new List<string>();   // the food and the drink picked for the next ration
        readonly ScrollRect[] m_Derulare = new ScrollRect[2];
        readonly float[] m_Unde = new float[2];           // how far down each sheet was scrolled
        RectTransform m_FoaieCufar, m_FoaieRucsac;
        Image m_Fantoma;

        public bool SeTrage => m_Fantoma != null;

        /// <param name="refa">Draws the whole cabinet anew (after a move, a throw, a pick).</param>
        public FoileRucsacului(Dulapul d, bool cuCufar, Action refa)
        {
            m_D = d;
            m_CuCufar = cuCufar;
            m_Refa = refa;
        }

        /// <summary>Nothing picked, the sheets at their top (the window opens anew).</summary>
        public void DeLaInceput()
        {
            m_Ales = null;
            m_Ratie.Clear();
            m_Unde[0] = m_Unde[1] = 0f;
            m_Derulare[0] = m_Derulare[1] = null;
        }

        /// <summary>Draws the backpack's sheet (and the chest's, at the chest), as things are now.</summary>
        public void Deseneaza()
        {
            // the lists stay where they were scrolled
            for (int i = 0; i < 2; i++)
                if (m_Derulare[i] != null) m_Unde[i] = m_Derulare[i].content.anchoredPosition.y;
            // the one picked, as it is now (a ration made meanwhile leaves fewer in its square, or none)
            if (m_Ales != null && m_Ales.piesa == null) m_Ales.cate = Mathf.Min(Rucsacul.PeLoc, CateAcum(m_Ales.id, m_AlesDinCufar) - m_AlesLoc * Rucsacul.PeLoc);
            if (m_Ales != null && (m_Ales.cate <= 0 || !Lucrurile(m_AlesDinCufar).Any(x => x.id == m_Ales.id))) m_Ales = null;
            m_Ratie.RemoveAll(a => Ratia.Cate(a) <= 0);
            m_FoaieRucsac = Foaie(1358f, false);
            if (m_CuCufar) m_FoaieCufar = Foaie(562f, true);
        }

        static List<Rucsacul.Lucru> Lucrurile(bool dinCufar) => dinCufar ? Rucsacul.InCufar() : Rucsacul.InRucsac();
        static int CateAcum(string id, bool dinCufar) => Lucrurile(dinCufar).Where(x => x.id == id).Sum(x => x.cate);

        // ---------------------------------------------------------------- a sheet

        RectTransform Foaie(float x, bool cufar)
        {
            var f = m_D.Foaie(cufar ? "Foaie Cufar" : "Foaie Rucsac", x, 875f);
            const float pad = 100f * k, sus = 120f * k, jos = 110f * k, lat = Dulapul.LatimeFoaie - 2f * pad;
            float y = sus;

            // the header: the name in small capitals, the places taken beside it (red when there is none left), the
            // coins at the right (they take no place), a line under them
            var lucruri = cufar ? Rucsacul.InCufar() : Rucsacul.InRucsac();
            int folosite = lucruri.Sum(l => l.Locuri), locuri = cufar ? Rucsacul.LocuriCufar : Rucsacul.Locuri;
            var nume = m_D.Scrie(f, $"<smallcaps>{(cufar ? "În cufăr" : "Rucsac")}</smallcaps>", 46f * k, Maro, TextAlignmentOptions.BottomLeft, pad, y, lat, 34f, true);
            float ln = nume.GetPreferredValues(nume.text, 600f, 60f).x;
            var nr = m_D.Scrie(f, $"{folosite} / {locuri} {HartaSectorului.Unitatea(locuri, "loc", "locuri")}", 20f, folosite >= locuri ? Dulapul.Rosu : Maro, TextAlignmentOptions.BottomLeft, pad + ln + 16f, y, 200f, 32f, true);
            nr.name = "Locuri";
            nr.raycastTarget = true;
            var lm = LaMouse.Pe(nr.gameObject);
            lm.intra = () => m_D.Fisa("Locurile", $"{Rucsacul.PeLoc} bucăți dintr-un fel țin un loc. {(cufar ? "Echipamentul" : "Monedele și echipamentul")} nu țin loc.");
            lm.iese = () => m_D.Fisa(null, null);
            if (!cufar)
            {
                var m = m_D.Scrie(f, Grupul.Monede.ToString(), 20f, Maro, TextAlignmentOptions.BottomRight, pad, y, lat, 32f, true);
                float lm2 = m.GetPreferredValues(m.text, 300f, 60f).x;
                var ic = Ui.Imagine("Monede", f, m_D.ui.tema.iconMonede);
                ic.preserveAspect = true;
                Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(1f, 1f), new Vector2(30f, 30f), new Vector2(pad + lat - lm2 - 7f, -y - 3f));
                var lmm = LaMouse.Pe(ic.gameObject);
                lmm.intra = () => m_D.Fisa("Monede", $"{HartaSectorului.Cate(Grupul.Monede, "monedă", "monede")} în pungă.");
                lmm.iese = () => m_D.Fisa(null, null);
            }
            y += 34f + 10f * k;
            m_D.Linie(f, pad, y, lat);
            y += 22f * k;

            // what waits for a place (Act 1's dashed row): "N-ai loc pentru…", "Ia-l", "Lasă-l"
            if (!cufar)
                foreach (var (id, cate) in Rucsacul.DeLuat.ToList())
                    y += DeLuat(f, id, cate, pad, y, lat) + 22f * k;

            // the box at the bottom: what is picked, or the rations; the list fills what is left above it
            float hBox = Descriere(f, cufar, pad, jos, lat);
            Lista(f, cufar, lucruri, locuri, pad, y, lat, Dulapul.InaltimeFoaie - jos - hBox - 12f - y);
            return f;
        }

        // the numbered places, then the gear nobody wears; scrolled only when it doesn't fit, and then with a bar
        void Lista(RectTransform f, bool cufar, List<Rucsacul.Lucru> lucruri, int locuri, float pad, float y, float lat, float inaltime)
        {
            var vizor = Ui.Imagine("Grila", f, null, Color.clear);   // (an image, so the wheel is felt between the squares too)
            Ui.Pune(vizor.rectTransform, Vector2.up, Vector2.up, new Vector2(lat + 4f, inaltime), new Vector2(pad, -y));
            vizor.gameObject.AddComponent<RectMask2D>();
            var sr = vizor.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.inertia = false;
            sr.scrollSensitivity = 30f;
            var cont = Ui.Nou("Continut", vizor.transform);
            cont.anchorMin = new Vector2(0f, 1f);
            cont.anchorMax = new Vector2(1f, 1f);
            cont.pivot = new Vector2(0.5f, 1f);
            sr.content = cont;
            sr.viewport = vizor.rectTransform;

            var celule = new List<(Rucsacul.Lucru l, int loc)>();
            foreach (var l in lucruri.Where(l => l.piesa == null))
                for (int i = 0; i < l.Casute; i++)
                    celule.Add((new Rucsacul.Lucru { id = l.id, nume = l.nume, text = l.text, icon = l.icon, cate = Mathf.Min(Rucsacul.PeLoc, l.cate - i * Rucsacul.PeLoc) }, i));

            // the backpack's places on foot, then each saddle's under its name; the chest's all together
            bool mici = cufar || locuri > Rucsacul.LocuriPeJos;
            int col = mici ? 6 : 4;
            float m = (mici ? 104f : 160f) * k, pas = m + (mici ? 12f : 16f) * k;
            var randuri = new List<(string nume, int cate)>();
            if (cufar) randuri.Add((null, locuri));
            else
            {
                randuri.Add((null, Rucsacul.LocuriPeJos));
                if (Povestea.Are("zimbrac")) randuri.Add(("Șaua zimbracului", Rucsacul.LocuriSa));
                if (Povestea.Are("cal")) randuri.Add(("Șaua calului", Rucsacul.LocuriSa));
            }
            // more than there is room for (what was hunted or gathered on the road): shown too, after the last place
            if (celule.Count > locuri) randuri[randuri.Count - 1] = (randuri[randuri.Count - 1].nume, randuri[randuri.Count - 1].cate + celule.Count - locuri);
            float h = 0f;
            int j = 0;
            foreach (var (nume, cate) in randuri)
            {
                if (nume != null)
                {
                    m_D.Scrie(cont, $"<i>{nume}</i>", k_Text, MaroText, TextAlignmentOptions.BottomLeft, 0f, h - 2f, lat, 20f);
                    h += 21f;
                }
                for (int i = 0; i < cate; i++, j++)
                    Celula(cont, new Vector2(i % col * pas, -h - i / col * pas), m, j < celule.Count ? celule[j].l : null, j < celule.Count ? celule[j].loc : 0, cufar);
                h += (cate + col - 1) / col * pas;
            }

            // the gear nobody wears, on Act 1's parchment squares: it takes no place
            var piese = lucruri.Where(l => l.piesa != null).ToList();
            bool sei = !cufar && locuri < Rucsacul.LocuriPeJos + 2 * Rucsacul.LocuriSa;
            if (piese.Count > 0 || sei)
            {
                if (piese.Count > 0) m_D.Scrie(cont, "<i>Echipament nepurtat · nu ține loc</i>", k_Text, MaroText, TextAlignmentOptions.BottomLeft, 0f, h - 1f, lat, 20f);
                if (sei) Sei(cont, lat, h - 1f);
                h += 23f;
                int cp = piese.Count > 6 ? 8 : 6;
                float mp = cp == 6 ? 62f : 46f, pp = (lat - mp) / (cp - 1);
                for (int i = 0; i < piese.Count; i++) Celula(cont, new Vector2(i % cp * pp, -h - i / cp * (mp + 6f)), mp, piese[i], 0, cufar);
                h += (piese.Count + cp - 1) / cp * (mp + 6f);
            }
            h -= 5f;

            cont.sizeDelta = new Vector2(0f, h);
            bool deruleaza = h > inaltime + 1f;
            sr.vertical = deruleaza;
            int care = cufar ? 1 : 0;
            m_Derulare[care] = sr;
            cont.anchoredPosition = new Vector2(0f, deruleaza ? Mathf.Clamp(m_Unde[care], 0f, h - inaltime) : 0f);
            if (!deruleaza) return;
            // the bar: a line of ink, with the part in sight thicker on it
            var bara = Ui.Imagine("Derulare", f, null, new Color(90f / 255f, 60f / 255f, 30f / 255f, 0.3f));
            Ui.Pune(bara.rectTransform, Vector2.up, Vector2.up, new Vector2(7f, inaltime), new Vector2(pad + lat + 9f, -y));
            var maner = Ui.Imagine("Maner", bara.rectTransform, null, new Color(90f / 255f, 48f / 255f, 18f / 255f));
            Ui.Umple(maner.rectTransform);
            var sb = bara.gameObject.AddComponent<Scrollbar>();
            sb.transition = Selectable.Transition.None;
            sb.direction = Scrollbar.Direction.BottomToTop;
            sb.targetGraphic = maner;
            sb.handleRect = maner.rectTransform;
            sr.verticalScrollbar = sb;
        }

        // the saddles still to come: the two animals with a lock, at the right of the row, and what opens them
        void Sei(RectTransform p, float lat, float y)
        {
            float x = lat;
            foreach (var (semn, icon, titlu, text) in new[]
            {
                ("cal", m_D.ui.tema.iconCal, "Șaua calului", $"Încă {Rucsacul.LocuriSa} locuri, cu un cal."),
                ("zimbrac", m_D.ui.tema.iconZimbrac, "Șaua zimbracului", $"Încă {Rucsacul.LocuriSa} locuri, cu zimbracul de la sătucul cu cai."),
            })
            {
                if (Povestea.Are(semn)) continue;
                x -= 50f;
                var c = Ui.Imagine("Sa " + semn, p, null, Color.clear);
                Ui.Pune(c.rectTransform, Vector2.up, Vector2.up, new Vector2(46f, 24f), new Vector2(x + 4f, -y));
                foreach (var (sp, dx, s) in new[] { (icon, 0f, 24f), (m_D.ui.tema.lacat, 25f, 20f) })
                {
                    var ic = Ui.Imagine("Iconita", c.rectTransform, sp);
                    ic.preserveAspect = true;
                    ic.raycastTarget = false;
                    Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(s, s), new Vector2(dx, 0f));
                }
                var lm = LaMouse.Pe(c.gameObject);
                lm.intra = () => m_D.Fisa(titlu, text);
                lm.iese = () => m_D.Fisa(null, null);
            }
        }

        static bool EMerinde(Rucsacul.Lucru l) => l != null && l.piesa == null && Ratia.Al(l.id) is { Marfa: false };

        // where a thing is used, in a word or two
        static string Folos(Rucsacul.Lucru l)
        {
            if (l.piesa != null) return Echipamentul.NumeLoc[(int)l.piesa.loc].ToLowerInvariant() + (l.piesa.armura > 0 ? $" · +{l.piesa.armura} armură" : "");
            if (l.id == "ratii" || l.id == "lemne") return "tabără";
            if (l.id.StartsWith("obiect:")) return "luptă";
            return Ratia.Al(l.id) is { } x ? (x.Marfa ? "marfă · de vânzare" : $"merinde · {x.Fel}") : "";
        }

        void Celula(RectTransform p, Vector2 pos, float m, Rucsacul.Lucru l, int loc, bool cufar)
        {
            // picked, or (in the inventory) one of the things of the next ration
            bool ales = l != null && (m_Ales != null && m_Ales.id == l.id && m_AlesLoc == loc && m_AlesDinCufar == cufar || !cufar && loc == 0 && m_Ratie.Contains(l.id));
            string piesa = l?.piesa != null ? "ui_slot_echipament" : "ui_slot";
            var normal = FonturiActul1.Piesa(piesa);
            var sub = FonturiActul1.Piesa(piesa + "_hover");
            var c = Ui.Imagine("Loc", p, ales ? sub : normal, l == null ? new Color(1f, 1f, 1f, 0.6f) : Color.white);
            Ui.Pune(c.rectTransform, Vector2.up, Vector2.up, new Vector2(m, m), pos);
            if (l == null) return;
            if (l.icon != null)
            {
                var ic = Ui.Imagine("Iconita", c.rectTransform, l.icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, m * 0.14f, m * 0.14f);
            }
            if (ales)
            {
                // the one picked is ringed, not only lit (the lit square alone is hard to tell from the others)
                var inel = m_D.Cutie(c.rectTransform, "Ales", false, new Color(1f, 0.95f, 0.72f));
                inel.GetComponent<Image>().pixelsPerUnitMultiplier = 1.5f;
                Ui.Umple(inel, -2f, -2f);
            }
            if (l.piesa == null && l.cate > 1)
            {
                var t = m_D.Scrie(c.rectTransform, l.cate.ToString(), m > 70f ? 19f : 16f, Color.white, TextAlignmentOptions.BottomRight, true);
                Ui.Umbra(t, 1f);
                Ui.Umple(t.rectTransform, m * 0.1f, m * 0.06f);
            }
            var lm = LaMouse.Pe(c.gameObject);
            lm.intra = () =>
            {
                if (!ales) c.sprite = sub;
                if (!SeTrage) m_D.Fisa(l.nume + (l.cate > 1 ? $" ×{l.cate}" : ""), Folos(l));
            };
            lm.iese = () => { if (!ales) c.sprite = normal; m_D.Fisa(null, null); };
            lm.clic = () => Alege(l, loc, cufar);
            if (m_CuCufar)
            {
                var t = c.gameObject.AddComponent<Tras>();
                t.foi = this;
                t.lucru = l;
                t.dinCufar = cufar;
            }
        }

        // a click picks the square; again, it lets it go. Food or drink, in the inventory, is picked for the next ration
        // too: another of its kind takes its place
        void Alege(Rucsacul.Lucru l, int loc, bool cufar)
        {
            bool acelasi = m_Ales != null && m_Ales.id == l.id && m_AlesLoc == loc && m_AlesDinCufar == cufar;
            m_Ales = acelasi ? null : l;
            m_AlesDinCufar = cufar;
            m_AlesLoc = loc;
            if (acelasi) m_Ratie.Clear();
            else if (!m_CuCufar && EMerinde(l))
            {
                string fel = Ratia.Al(l.id).fel;
                m_Ratie.RemoveAll(a => Ratia.Al(a)?.fel == fel);
                m_Ratie.Add(l.id);
            }
            m_Refa();
        }

        // ---------------------------------------------------------------- the box at the bottom

        // Act 1's .detalii-inv: a fine border, round corners, a pale wash; the picture on the left; on its right the name,
        // what it is and, at the bottom, what can be done (parchment buttons). Built from the bottom of the sheet; its
        // height back.
        float Descriere(RectTransform f, bool cufar, float pad, float jos, float lat)
        {
            var l = m_Ales != null && m_AlesDinCufar == cufar ? m_Ales : null;
            const float px = 18f * k, py = 14f * k, ic = 110f * k;
            var box = m_D.Cutie(f, "Descriere", false, new Color(90f / 255f, 60f / 255f, 30f / 255f, FonturiActul1.Voal(0.5f)));
            float h;
            if (l == null && cufar)
            {
                // nothing picked from the chest: only a line, which says that what is in it stays at home
                h = 2f * py + m_D.Paragraf(box, "Ce lași aici rămâne acasă, în Baum. Trage lucrurile între rucsac și cufăr sau apasă pe ele.", k_Text, MaroText, false, 1.2f, lat - 2f * px, px, py);
            }
            else
            {
                m_D.Fond(box, new Color(1f, 245f / 255f, 220f / 255f, 0.35f));
                var icon = l != null ? l.icon : Rucsacul.Icon("ratii");
                if (icon != null)
                {
                    var im = Ui.Imagine("Iconita", box, icon);
                    im.preserveAspect = true;
                    im.raycastTarget = false;
                    Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(ic, ic), new Vector2(px, -py));
                }
                const float x = px + ic + 20f * k, y0 = py;
                float w = lat - x - px, y = y0;
                var butoane = new List<RectTransform>();
                if (l == null) y = Ratii(box, w, x, y, butoane);
                else
                {
                    y += m_D.Paragraf(box, $"{l.nume}{(l.cate > 1 ? $" ×{l.cate}" : "")}  <size=80%><color=#{Dulapul.Hex(MaroText)}>{Folos(l)}</color></size>", 32f * k, Maro, true, 1.15f, w, x, y) + 3f;
                    if (!string.IsNullOrEmpty(l.text)) y += m_D.Paragraf(box, l.text, k_Text, MaroText, false, 1.2f, w, x, y);
                    if (cufar) butoane.Add(m_D.ButonMic(box, "Ia în rucsac", () => Muta(l, true)));
                    else
                    {
                        if (m_CuCufar) butoane.Add(m_D.ButonMic(box, "În cufăr", () => Muta(l, false)));
                        else if (EMerinde(l)) y = RatiaAleasa(box, w, x, y, butoane);
                        butoane.Add(m_D.ButonMic(box, "Aruncă", () => Arunca(l)));
                    }
                }
                float hb = butoane.Count > 0 ? butoane.Max(b => b.sizeDelta.y) : 0f;
                h = Mathf.Max(200f * k, Mathf.Max(py + ic, y + 6f + hb) + py);
                float bx = x;
                foreach (var b in butoane)
                {
                    Ui.Pune(b, Vector2.zero, Vector2.zero, b.sizeDelta, new Vector2(bx, py));
                    bx += b.sizeDelta.x + 8f;
                }
            }
            Ui.Pune(box, Vector2.zero, Vector2.zero, new Vector2(lat, h), new Vector2(pad, jos));
            return h;
        }

        // nothing picked: the rations. How many there are and for how long, how many the road asks for, how many can be
        // made and of what
        float Ratii(RectTransform box, float w, float x, float y, List<RectTransform> butoane)
        {
            int oameni = Grupul.Membri.Count;
            y += m_D.Paragraf(box, $"Rații: {Grupul.Ratii}  <size=80%><color=#{Dulapul.Hex(MaroText)}>grupul mănâncă {oameni} pe zi</color></size>", 32f * k, Maro, true, 1.15f, w, x, y) + 3f;
            string drum = TextDrum();
            if (drum != null) y += m_D.Paragraf(box, drum, k_Text, MaroText, false, 1.2f, w, x, y);
            var intra = Ratia.CeIntra(out int ies);
            y += m_D.Paragraf(box, ies > 0 ? $"Din merinde {(ies == 1 ? "iese o rație" : $"ies {ies}")}: {string.Join(" + ", intra.Select(kv => $"{kv.Value} {Ratia.Al(kv.Key).nume}"))}." : DeCeNu(), k_Text, MaroText, false, 1.2f, w, x, y);
            Butoane(box, butoane, ies);
            return y;
        }

        // a food or a drink picked: the ration it would make, the other half proposed by the game until it is picked too
        float RatiaAleasa(RectTransform box, float w, float x, float y, List<RectTransform> butoane)
        {
            var r = Ratia.Propune(m_Ratie);
            bool poate = Ratia.SePoateFace(r);
            y += m_D.Paragraf(box, poate ? $"<b>Rația: {string.Join(" + ", r.Select(a => Ratia.Al(a).nume))}.</b>" : DeCeNu(), k_Text, poate ? Maro : Dulapul.Rosu, false, 1.2f, w, x, y);
            Ratia.CeIntra(out int ies);
            Butoane(box, butoane, ies);
            return y;
        }

        void Butoane(RectTransform box, List<RectTransform> butoane, int ies)
        {
            butoane.Add(m_D.ButonMic(box, "Fă rația", ies > 0 ? () => { if (Ratia.Fa(Ratia.Propune(m_Ratie))) Facut(1); } : null));
            butoane.Add(m_D.ButonMic(box, ies > 0 ? $"Toate ({ies})" : "Toate", ies > 0 ? () => Facut(Ratia.FaToate()) : null));
        }

        void Facut(int n)
        {
            m_Refa();
            if (n > 0) m_D.Toast($"Ai făcut {HartaSectorului.Cate(n, "rație", "rații")}.");
        }

        static string DeCeNu()
        {
            bool Are(string fel) => Ratia.Lucruri.Any(x => x.fel == fel && Ratia.Cate(x.id) > 0);
            return !Are("mancare") ? (Are("bautura") ? "N-ai nicio mâncare pentru rații." : "N-ai merinde pentru rații.") : "N-ai nicio băutură pentru rații.";
        }

        // how many rations the road asks for: the one walked now, or the one last looked at on the sector's map
        static string TextDrum()
        {
            int oameni = Grupul.Membri.Count;
            string Cat(int cere, string macar = "") => Grupul.Ratii >= cere ? "" : $" <color=#{Dulapul.Hex(Dulapul.Rosu)}>{(cere - Grupul.Ratii == 1 ? "Lipsește" : "Lipsesc")} {macar}{(cere - Grupul.Ratii == 1 ? "una" : (cere - Grupul.Ratii).ToString())}.</color>";
            if (Calatoria.Activa)
            {
                int cere = Mathf.Max(0, Calatoria.Plan.popasuri.Count - Calatoria.Popas) * oameni;
                return cere > 0 ? $"Drumul mai cere {cere}.{Cat(cere)}" : null;
            }
            if (HartaSectorului.DrumulPrivit is not { } d || d.nopti <= 0) return null;
            int unu = d.nopti * oameni, doi = d.noptiOcolis * oameni;
            return doi > 0 ? $"{d.nume}: {unu} prin pod, {doi} pe ocoliș.{Cat(unu, "cel puțin ")}" : $"{d.nume}: drumul cere {unu}.{Cat(unu)}";
        }

        // ---------------------------------------------------------------- what is done, with the square picked

        static string Scris(Rucsacul.Lucru l) => l.nume + (l.cate > 1 ? $" ×{l.cate}" : "");

        void Arunca(Rucsacul.Lucru l)
        {
            int raman = l.piesa != null ? 0 : Rucsacul.Cate(l.id) - l.cate;
            PanouMic.Arata(m_D.ui.Panza, m_D.ui.tema.font, null, $"Arunci {Scris(l)}?{(raman > 0 ? $" Îți {(raman == 1 ? "rămâne" : "rămân")} {raman}." : "")} Nu se mai poate recupera.", true,
                ("Aruncă", () =>
                {
                    Rucsacul.Arunca(l);
                    m_Ales = null;
                    m_Refa();
                    m_D.Toast($"Ai aruncat {Scris(l)}.{(raman > 0 ? $" Mai ai {raman}." : "")}");
                }), ("Păstrează", null));
        }

        void Muta(Rucsacul.Lucru l, bool dinCufar)
        {
            int n = dinCufar ? Rucsacul.DinCufar(l) : Rucsacul.InCufar(l);
            m_Ales = null;
            m_Refa();
            if (n == 0) m_D.Toast(dinCufar ? "Nu e loc în rucsac." : "Cufărul e plin.");
            else if (n < l.cate) m_D.Toast($"{l.nume}: {(n == 1 ? "a încăput doar una" : $"au încăput doar {n}")} din {l.cate}.");
        }

        // ---------------------------------------------------------------- what waits for a place

        // Act 1's .de-luat: a dashed border (2px dashed #8a6a3e, round 10), 14 × 18 of room, the sentence (26), then
        // "Ia-l" and "Lasă-l" (Act 1's sheet buttons: 20 × 42 of room, Georgia 700 31)
        float DeLuat(RectTransform f, string id, int cate, float pad, float y, float lat)
        {
            string text = $"N-ai loc pentru: {Rucsacul.Nume(id)} ×{cate}. Aruncă sau mută ceva, apoi <nobr>{(cate == 1 ? "ia-l" : "ia-le")}</nobr>.";
            const float px = 18f * k, py = 14f * k;
            var chenar = m_D.Cutie(f, "De luat", true, new Color(138f / 255f, 106f / 255f, 62f / 255f));
            float yy = py + m_D.Paragraf(chenar, text, 26f * k, Maro, false, 1.25f, lat - 2f * px, px, py) + 14f * k;
            bool incape = Rucsacul.Incape(id, cate) > 0;
            var ia = m_D.ButonMic(chenar, cate == 1 ? "Ia-l" : "Ia-le", !incape ? null : () =>
            {
                Rucsacul.IaDeLuat(id);
                bool rest = Rucsacul.DeLuat.Any(x => x.id == id);
                m_Refa();
                if (rest) m_D.Toast("Tot nu e loc.");
            }, 31f * k, 42f * k, 20f * k);
            Ui.Pune(ia, Vector2.up, Vector2.up, ia.sizeDelta, new Vector2(px, -yy));
            if (!incape) LaMouse.Pe(ia.gameObject).clic = () => m_D.Toast("Tot nu e loc.");   // Act 1's faded button says why
            var lasa = m_D.ButonMic(chenar, cate == 1 ? "Lasă-l" : "Lasă-le", () => { Rucsacul.LasaDeLuat(id); m_Refa(); }, 31f * k, 42f * k, 20f * k);
            Ui.Pune(lasa, Vector2.up, Vector2.up, lasa.sizeDelta, new Vector2(px + ia.sizeDelta.x + 14f * k, -yy));
            float h = yy + Mathf.Max(ia.sizeDelta.y, lasa.sizeDelta.y) + py;
            Ui.Pune(chenar, Vector2.up, Vector2.up, new Vector2(lat, h), new Vector2(pad, -y));
            return h;
        }

        // ---------------------------------------------------------------- dragging between the sheets (at the chest)

        class Tras : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            public FoileRucsacului foi;
            public Rucsacul.Lucru lucru;
            public bool dinCufar;

            public void OnBeginDrag(PointerEventData e)
            {
                foi.m_D.Fisa(null, null);
                foi.m_Fantoma = Ui.Imagine("Fantoma", foi.m_D.root, lucru.icon, new Color(1f, 1f, 1f, 0.85f));
                foi.m_Fantoma.preserveAspect = true;
                foi.m_Fantoma.raycastTarget = false;
                foi.m_Fantoma.rectTransform.sizeDelta = new Vector2(64f, 64f);
                OnDrag(e);
            }

            public void OnDrag(PointerEventData e)
            {
                if (foi.m_Fantoma == null) return;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(foi.m_D.root, e.position, e.pressEventCamera, out var p);
                foi.m_Fantoma.rectTransform.anchoredPosition = p;
            }

            public void OnEndDrag(PointerEventData e)
            {
                if (foi.m_Fantoma != null) Destroy(foi.m_Fantoma.gameObject);
                foi.m_Fantoma = null;
                var tinta = dinCufar ? foi.m_FoaieRucsac : foi.m_FoaieCufar;
                if (tinta != null && RectTransformUtility.RectangleContainsScreenPoint(tinta, e.position, e.pressEventCamera)) foi.Muta(lucru, dinCufar);
            }
        }
    }
}
