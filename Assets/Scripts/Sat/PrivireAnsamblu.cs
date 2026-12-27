using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The whole view at once, for as long as Tab is held (or after a click on the place's name, until Esc): over the picture
    /// made darker, each place has its name on Act 1's parchment, the faces of those who are there at this hour, the sign of
    /// what they have for the player and the work to be done; where nobody is, the plate is dimmed and says who comes and
    /// when. In a room, the names of those one can speak with. A plate is pressed as its place is. The plates keep off one
    /// another and off the interface.
    /// </summary>
    public class PrivireAnsamblu : MonoBehaviour
    {
        class Loc
        {
            public TintaSat tinta;
            public RectTransform rt, placa;
            public Vector2 dorit, marime;   // where the middle of its top would stand and how large it is, in the picture's pixels
            public Rect rect;               // where it stands (from the picture's top left)
            public int rang;                // who is put down first
        }

        const float k_Nume = 20f, k_Rand = 15.5f, k_Fata = 44f;                  // the letters, a face
        const float k_Unu = 40f, k_Doua = 66f, k_Capat = 31f, k_CapatDoi = 38f;   // a plate with the name alone, with a second row; what its pointed end takes of it
        const float k_RandLat = 300f;                                             // the longest second row; a longer one is set smaller

        InterfataSat m_Ui;
        SemneMisiuni m_Semne;
        RectTransform m_Panza, m_Strat, m_Banda;
        CanvasGroup m_Grup;
        Image m_Voal;
        TextMeshProUGUI m_Tasta, m_Rand;
        readonly List<Loc> m_Locuri = new List<Loc>();
        readonly Vector3[] m_Colturi = new Vector3[4];
        bool m_Fixata, m_Arata;
        VedereSat m_Vedere, m_Aici, m_Sat;
        int m_Minut;
        TintaSat m_Sub;

        public static PrivireAnsamblu Creeaza(InterfataSat ui, RectTransform panza, SemneMisiuni semne)
        {
            var root = Ui.Nou("Privire de ansamblu", panza);
            root.SetSiblingIndex(0);   // under the interface
            Ui.Umple(root);
            var p = root.gameObject.AddComponent<PrivireAnsamblu>();
            p.m_Ui = ui;
            p.m_Panza = panza;
            p.m_Semne = semne;
            p.m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            p.m_Grup.alpha = 0f;
            p.m_Grup.blocksRaycasts = false;   // the click goes to the picture (SatNavigare asks here which plate is under the mouse)
            p.m_Grup.interactable = false;
            p.m_Voal = Ui.Imagine("Voal", root, null, Color.clear);
            Ui.Umple(p.m_Voal.rectTransform, -10f, -10f);
            p.m_Strat = Ui.Nou("Locurile", root);
            Ui.Pune(p.m_Strat, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(1920f, 1080f), Vector2.zero);

            // the strip at the bottom: the key, the hour and the rule of time
            p.m_Banda = Pergament.Placuta("Banda", root, 52f).rectTransform;
            Ui.Pune(p.m_Banda, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(700f, 52f), new Vector2(0f, 24f));
            var tasta = Ui.Imagine("Tasta", p.m_Banda, Pergament.Forme.rotunjit, new Color(0.2f, 0.13f, 0.08f));
            tasta.type = Image.Type.Sliced;
            tasta.pixelsPerUnitMultiplier = 2.4f;
            Ui.Pune(tasta.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(50f, 28f), new Vector2(46f, 0f));
            p.m_Tasta = Ui.Text("Text", tasta.rectTransform, "Tab", 17f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(ui.tema.font));
            Ui.Umple(p.m_Tasta.rectTransform);
            p.m_Rand = Pergament.Scrie(p.m_Banda, ui.tema, "Rand", "", 18f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, 0f, 0f, 0f, TextAlignmentOptions.Left);
            p.m_Rand.textWrappingMode = TextWrappingModes.NoWrap;
            return p;
        }

        /// <summary>It is on the screen.</summary>
        public bool Deschisa => m_Arata;

        /// <summary>The place whose plate is under the mouse (null: none).</summary>
        public TintaSat SubMouse => m_Arata ? m_Sub : null;

        /// <summary>A click on the place's name: it stays until Esc, the same click or a click on something.</summary>
        public void Comuta()
        {
            m_Fixata = !m_Fixata && Poate;
            Ferestre.Schimbat();   // (the second click of a double one does not put it away again)
        }

        /// <summary>Esc: closes it if a click had opened it (false: it was not).</summary>
        public bool Inchide()
        {
            bool era = m_Fixata;
            m_Fixata = false;
            return era;
        }

        // in a village, with nothing else over the picture (the big maps have the places' names on them)
        bool Poate
        {
            get
            {
                var nav = SatNavigare.Instanta;
                return nav != null && nav.cam != null && nav.Curenta != null && !nav.Trece && InterfataSat.Asezarea(nav.Curenta) != null && !m_Ui.HudAscuns
                       && !InterfataSat.FereastraDeschisa && !PanouEveniment.Deschis && !TaberaNoptii.Deschisa;
            }
        }

        void Update()
        {
            var nav = SatNavigare.Instanta;
            var k = Keyboard.current;
            var mouse = Mouse.current;
            CitesteFetele(nav);
            bool poate = Poate;
            bool tab = poate && k != null && k.tabKey.isPressed && !k.altKey.isPressed;   // (Alt+Tab leaves the game)
            if (m_Fixata)
            {
                // a click on nothing, a place gone to, a tap on Tab
                bool peUi = InterfataSat.MouseTest == null && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                bool peLangaTot = poate && mouse != null && mouse.leftButton.wasPressedThisFrame && !peUi && m_Sub == null && nav.CeEsteLa(nav.cam.ScreenToWorldPoint(InterfataSat.Mouse)) == null;
                if (!poate || m_Arata && nav.Curenta != m_Vedere || tab && k.tabKey.wasPressedThisFrame || peLangaTot) m_Fixata = false;
            }
            bool arata = poate && (m_Fixata || tab);
            if (arata != m_Arata)
            {
                m_Arata = arata;
                m_Vedere = null;
                m_Sub = null;
                if (nav != null) nav.SubDinNou();   // (the card under the mouse goes, or comes back)
            }
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, arata ? 1f : 0f, Time.unscaledDeltaTime / 0.12f);
            if (!arata) return;
            float ora = CineEUnde.Acum;
            int minut = Mathf.FloorToInt(ora * 60f + 0.5f);
            if (nav.Curenta != m_Vedere || minut != m_Minut)
            {
                m_Vedere = nav.Curenta;
                m_Minut = minut;
                Reface(ora);
            }
            else SemneMisiuni.PesteImagine(m_Strat, m_Panza, nav.cam);
            m_Tasta.text = m_Fixata ? "Esc" : "Tab";
            SubMouseAcum(nav);
        }

        // the faces are cut out of the talks' portraits: those of the people of a village are read beside the game when one comes
        // into it, so that the first look, with all of them at once, does not wait for the disk
        void CitesteFetele(SatNavigare nav)
        {
            if (nav == null || nav.Curenta == m_Aici) return;
            m_Aici = nav.Curenta;
            var sat = InterfataSat.Asezarea(m_Aici);
            if (sat == null || sat == m_Sat || PovesteaSat.Instanta == null) return;
            m_Sat = sat;
            foreach (var v in nav.vederi)
                if (InterfataSat.Asezarea(v) == sat)
                    foreach (var t in v.GetComponentsInChildren<TintaSat>(true))
                        if (t.GetComponent<PersonajSat>() != null) PovesteaSat.Instanta.PregatesteFata(t.discutie);
        }

        // the plate under the mouse is a little larger and as light as it is; the others wait
        void SubMouseAcum(SatNavigare nav)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Strat, InterfataSat.Mouse, null, out var m);
            m.y = -m.y;
            var sub = m_Locuri.FirstOrDefault(l => l.rect.Contains(m))?.tinta;
            if (sub != m_Sub)
            {
                m_Sub = sub;
                nav.SubDinNou();
            }
            foreach (var l in m_Locuri)
            {
                float s = Mathf.MoveTowards(l.placa.localScale.x, l.tinta.Sub ? 1.06f : 1f, Time.unscaledDeltaTime * 0.6f);
                l.placa.localScale = new Vector3(s, s, 1f);
            }
        }

        // ---------------------------------------------------------------- the plates

        void Reface(float ora)
        {
            foreach (var l in m_Locuri)
            {
                l.rt.gameObject.SetActive(false);   // (it goes only at the end of the frame)
                Destroy(l.rt.gameObject);
            }
            m_Locuri.Clear();
            SemneMisiuni.PesteImagine(m_Strat, m_Panza, SatNavigare.Instanta.cam);
            m_Voal.color = new Color(0f, 0f, 0f, FonturiActul1.Voal(Mathf.Lerp(0.52f, 0.25f, TimpSat.Noapte)));   // (the night's picture is dark by itself)
            float usa = 0f;
            foreach (var t in m_Vedere.GetComponentsInChildren<TintaSat>())
            {
                var om = t.GetComponent<PersonajSat>();
                if (!t.isActiveAndEnabled || om != null && !om.AiciLa(ora)) continue;
                m_Locuri.Add(Fa(t, om != null, ora));
                var v = CineEUnde.Vedere(t);
                if (v != null && !CineEUnde.EInapoi(t)) usa = Mathf.Max(usa, v.minute);
            }

            string s = $"Privire de ansamblu, ora {CineEUnde.Ceas(ora)}";
            if (usa > 0f) s += $" · {(usa >= 5f || InterfataSat.Asezarea(m_Vedere) == m_Vedere ? "un drum de aici" : "o ușă")} ia {HartaSectorului.Cate(Mathf.RoundToInt(usa), "minut", "minute")}, înapoi nu ia timp";
            m_Rand.text = s;
            float lat = m_Rand.GetPreferredValues(s, 1400f, 40f).x + 4f;
            Ui.Pune(m_Rand.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lat, 30f), new Vector2(110f, 0f));
            m_Banda.sizeDelta = new Vector2(110f + lat + 46f, m_Banda.sizeDelta.y);
            Aseaza();
        }

        // a place: its name and, under it on the same plate, why the door is shut, the work there or who comes and when; the
        // faces under the plate, the sign of a mission at its right
        Loc Fa(TintaSat t, bool om, float ora)
        {
            var tema = m_Ui.tema;
            bool inapoi = CineEUnde.EInapoi(t), loc = !string.IsNullOrEmpty(t.vedere);
            var fete = loc && !inapoi ? CineEUnde.Acolo(t, ora) : new List<CineEUnde.Om>();
            string rand = inapoi || om ? "" : Randul(t, ora, fete);
            bool treaba = inapoi || fete.Count > 0 || SatNavigare.SpreAltaris(t) || (loc ? CineEUnde.Treburi(t, ora).Count > 0 : PovesteaSat.AreCeSpune(t.discutie) || CineEUnde.AreTreaba(t.discutie, ora));
            var semn = m_Semne.SemnulLui(t, ora);
            bool stins = !treaba && semn == SemneMisiuni.Semn.Nimic;

            var l = new Loc { tinta = t, rang = om ? 0 : !loc ? 1 : 2, rt = Ui.Nou("Loc " + t.name, m_Strat) };
            bool doua = rand != "";
            float h = doua ? k_Doua : k_Unu;
            var pl = Pergament.Placuta("Placa", l.rt, doua ? 56f : k_Unu);
            pl.color = stins ? new Color(0.85f, 0.82f, 0.78f) : Color.white;
            l.placa = pl.rectTransform;
            var nume = Pergament.Scrie(pl.rectTransform, tema, "Nume", t.nume, k_Nume, Pergament.Maro, Pergament.Litera.Groasa, 0f, 0f, 0f, 0f, TextAlignmentOptions.Center);
            nume.textWrappingMode = TextWrappingModes.NoWrap;
            float w = nume.GetPreferredValues(t.nume, 600f, 40f).x + 2f;
            Ui.Pune(nume.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(w, 26f), new Vector2(0f, doua ? -10f : -7f));
            if (doua)
            {
                var r = Pergament.Scrie(pl.rectTransform, tema, "Rand", rand, k_Rand, stins ? Pergament.Maro : Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 0f, 0f, 0f, TextAlignmentOptions.Center);
                Pergament.Incape(r, 14f, true);
                float wr = Mathf.Min(k_RandLat, r.GetPreferredValues(rand, 700f, 40f).x + 2f);
                Ui.Pune(r.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(wr, 21f), new Vector2(0f, -34f));
                w = Mathf.Max(w, wr);
            }
            w = Mathf.Max(100f, w + 2f * (doua ? k_CapatDoi : k_Capat));
            Ui.Pune(l.placa, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2(0f, -h / 2f));

            float inalt = h;
            if (fete.Count > 0)
            {
                const float pas = k_Fata + 10f;
                for (int i = 0; i < fete.Count; i++)
                {
                    var f = FataOm.Creeaza(l.rt, tema, fete[i].cine, fete[i].nume, k_Fata);
                    Ui.Pune(f, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Fata, k_Fata), new Vector2((i - (fete.Count - 1) / 2f) * pas, -h - 4f));
                }
                inalt += k_Fata + 8f;
                w = Mathf.Max(w, fete.Count * pas);
            }
            if (semn != SemneMisiuni.Semn.Nimic)
            {
                const float lat = 26f;
                var x = Ui.Umbra(Ui.Text("Semn", l.rt, semn == SemneMisiuni.Semn.Nou ? "!" : "?", 46f, semn == SemneMisiuni.Semn.Asteapta ? new Color(0.79f, 0.79f, 0.79f) : new Color(1f, 207f / 255f, 74f / 255f),
                                         TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 1f);
                x.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(x.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 0.5f), new Vector2(lat, 56f), new Vector2(l.placa.sizeDelta.x / 2f - 2f, -h / 2f));
                w = Mathf.Max(w, l.placa.sizeDelta.x + 2f * lat);
            }
            l.marime = new Vector2(w, inalt);
            Ui.Pune(l.rt, Vector2.up, new Vector2(0.5f, 1f), l.marime, Vector2.zero);

            // over a head; on a building's roof or a door's lintel; in the middle of a thing and of a path without a picture
            var b = t.Margini;
            float cx = (b.center.x + 9.6f) * 100f, sus = (5.4f - b.max.y) * 100f, mijloc = (5.4f - b.center.y) * 100f;
            bool contur = loc && t.vizibila && t.GetComponentInChildren<PolygonCollider2D>() != null;
            l.dorit = !string.IsNullOrEmpty(t.eticheta) ? new Vector2(t.etichetaLa.x, t.etichetaLa.y - h / 2f)
                    : om ? new Vector2(cx, sus - h - 6f)
                    : !loc || contur ? new Vector2(cx, mijloc - inalt / 2f)
                    : new Vector2(cx, sus - 6f);
            return l;
        }

        // the second row of a plate, in the words of the cards ("" = the name is enough)
        static string Randul(TintaSat t, float ora, List<CineEUnde.Om> fete)
        {
            if (string.IsNullOrEmpty(t.vedere)) return CineEUnde.AreTreaba(t.discutie, ora) ? Treaba(t, ora) : "";
            if (t.blocat?.Invoke() != null)
            {
                var i = CineEUnde.Incuiat(t, ora);
                return i != null ? $"{i.text}, {CineEUnde.Pana(CineEUnde.Sfarsitul(i))}" : "";
            }
            string treaba = CineEUnde.Treburi(t, ora).Select(x => Treaba(x.tinta, x.ora)).FirstOrDefault(x => x != "");
            if (treaba != null) return treaba;
            if (fete.Count > 0) return "";
            // nobody: what the program says of it (without its hour, if it is too long for a plate), else who comes
            var v = CineEUnde.Vedere(t);
            float acolo = ora + v.minute / 60f;
            string s = CineEUnde.Randuri(t, acolo, fete).FirstOrDefault()?.TrimEnd('.') ?? "";
            const int k_Incap = 38;
            int pana = s.LastIndexOf(", până la ");
            if (s.Length > k_Incap && pana > 0) s = s.Substring(0, pana);
            if (s != "" && s.Length <= k_Incap) return s;
            var vine = CineEUnde.Urmatorul(t, ora);
            if (vine == null) return "";
            return !CineEUnde.Cunoscut(vine.cine, v) ? (CineEUnde.CinevaAcum(t, ora) ? "nimeni când ajungi" : "nimeni acum") : vine.vedere == v ? CineEUnde.Vine(vine, acolo) : "nimeni " + CineEUnde.PanaLa(acolo, vine.peste);
        }

        static string Treaba(TintaSat t, float ora)
        {
            string ce = ProgramSat.Al != null ? ProgramSat.Al.Despre(t.discutie)?.ce ?? "" : "";
            var ore = CineEUnde.OreDeLucru(t.discutie, ora).Distinct().ToList();
            return ce == "" || ore.Count == 0 ? ce : $"{ce}: {string.Join(" sau ", ore.Select(CineEUnde.Ore))}";
        }

        // ---------------------------------------------------------------- where they stand

        Rect InStrat(RectTransform rt)
        {
            rt.GetWorldCorners(m_Colturi);
            Vector2 a = m_Strat.InverseTransformPoint(m_Colturi[1]), b = m_Strat.InverseTransformPoint(m_Colturi[3]);
            return Rect.MinMaxRect(a.x, -a.y, b.x, -b.y);
        }

        // each as near as it can be to where it belongs: those over people first, then the places from the top of the picture
        void Aseaza()
        {
            var ocupate = m_Ui.Piesele().Append(m_Banda).Where(p => p != null && p.gameObject.activeInHierarchy).Select(InStrat).ToList();
            foreach (var l in m_Locuri.OrderBy(l => l.rang).ThenBy(l => l.dorit.y))
            {
                l.rect = Liber(l.dorit, l.marime, ocupate);
                ocupate.Add(l.rect);
                l.rt.anchoredPosition = new Vector2(l.rect.center.x, -l.rect.yMin);
            }
        }

        /// <summary>The nearest free place for a block, round where it would stand (the middle of its top edge): off what is
        /// taken and inside the picture. With no room near, where it covers the least.</summary>
        public static Rect Liber(Vector2 dorit, Vector2 marime, List<Rect> ocupate)
        {
            const float gol = 5f, margine = 10f, pas = 12f;
            var bun = default(Rect);
            float cel = float.MaxValue;
            for (int r = 0; r <= 26; r++)
                for (int k = 0; k < (r == 0 ? 1 : 24); k++)
                {
                    float u = k * Mathf.PI / 12f;
                    float x = Mathf.Clamp(dorit.x - marime.x / 2f + Mathf.Cos(u) * r * pas, margine, 1920f - margine - marime.x);
                    float y = Mathf.Clamp(dorit.y + Mathf.Sin(u) * r * pas, margine, 1080f - margine - marime.y);
                    var c = new Rect(x, y, marime.x, marime.y);
                    var lat = new Rect(x - gol, y - gol, marime.x + 2f * gol, marime.y + 2f * gol);
                    float peste = 0f;
                    foreach (var o in ocupate)
                        peste += Mathf.Max(0f, Mathf.Min(lat.xMax, o.xMax) - Mathf.Max(lat.xMin, o.xMin)) * Mathf.Max(0f, Mathf.Min(lat.yMax, o.yMax) - Mathf.Max(lat.yMin, o.yMin));
                    if (peste <= 0f) return c;
                    if (peste >= cel) continue;
                    cel = peste;
                    bun = c;
                }
            return bun;
        }

        /// <summary>Tests: what is on the screen ("Taverna [agnes,hagen] 455,230").</summary>
        public string Lista() => !m_Arata ? "hidden" : string.Join("; ", m_Locuri.Select(l => $"{l.tinta.nume} {l.rect.x:0},{l.rect.y:0},{l.rect.width:0},{l.rect.height:0}"));
    }
}
