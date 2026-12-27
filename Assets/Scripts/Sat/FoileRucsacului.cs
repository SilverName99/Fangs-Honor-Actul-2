using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The things, in the frame of the inventory and of the shop (<see cref="Tava"/>). In the tray, always: the backpack with
    /// its places (a kind stretches over as many as it takes, ten in each; the animals' beside, or their locks), the gear
    /// nobody wears (it takes no place), the coins, the rations and the way out; at the left the one picked, what it is, what
    /// changes if one presses, and its deed (FoileRucsacului.Cutia.cs). Over the plank, where it isn't the group
    /// (<see cref="EchipamentulGrupului"/>): the chest (FoileRucsacului.Cufar.cs), what somebody sells
    /// (FoileRucsacului.Marfa.cs), what waits for a place (FoileRucsacului.Asteapta.cs), or the story's things
    /// (FoileRucsacului.Poveste.cs).
    ///
    /// One rule for the mouse, the same everywhere: the name shows under it, a click picks (again, or the right button, lets
    /// go), a double click does what is usually done here, a drag moves.
    /// </summary>
    public partial class FoileRucsacului
    {
        /// <summary>What stands behind the plank, or lies on it.</summary>
        public enum Sus { Grupul, Cufar, Marfa, Asteapta }

        readonly Tava m_T;
        readonly Sus m_Fel;
        readonly Action m_Refa;

        /// <summary>The chosen one of the group: pieces can be put on him (null: nobody, as at the chest).</summary>
        public Func<Grupul.Membru> Om;

        /// <summary>Makes the square of a piece nobody wears one that can be dragged onto somebody.</summary>
        public Action<Tava.Casuta, Echipamentul.Piesa, Echipamentul.Loc?, Sprite> DeTras;

        /// <summary>The button at the right: its word and what it does.</summary>
        public string Iesirea = "Închide";
        public Action Iesi;

        Rucsacul.Lucru m_Ales;
        bool m_AlesSus;                                   // picked over the plank
        bool m_AlesSingur;                                // picked by the screen, not by a click (the first of the goods, or of what waits)
        int m_AlesLoc;                                    // which square of it (a kind over ten has more)
        int m_Cate;                                       // how many of it are moved, bought or sold
        readonly List<string> m_Ratie = new List<string>();   // the food and the drink picked for the next ration
        readonly ScrollRect[] m_Derulare = new ScrollRect[3];   // the backpack, the gear nobody wears, that of the chest
        readonly float[] m_Unde = new float[3];                 // how far down each was scrolled

        /// <summary>One of his places is picked, with the piece on it or empty (then nothing else is picked).</summary>
        public Echipamentul.Loc? LocAles { get; private set; }

        /// <summary>The piece of gear picked in the tray (null = none): the place it fits is lit on him.</summary>
        public Echipamentul.Piesa PiesaAleasa => m_AlesSus ? null : m_Ales?.piesa;

        public bool SeTrage => m_T.SeTrage;

        /// <param name="refa">Draws the whole frame anew (after a move, a throw, a pick).</param>
        public FoileRucsacului(Tava t, Sus fel, Action refa)
        {
            m_T = t;
            m_Fel = fel;
            m_Refa = refa;
        }

        /// <summary>Nothing picked, the lists at their top (the window opens anew).</summary>
        public void DeLaInceput()
        {
            Nimic();
            m_Poveste = false;
            m_Intrebare = null;
            Array.Clear(m_Unde, 0, m_Unde.Length);
            Array.Clear(m_Derulare, 0, m_Derulare.Length);
        }

        void Nimic()
        {
            m_Ales = null;
            m_AlesSingur = false;
            LocAles = null;
            m_Ratie.Clear();
        }

        /// <summary>Lets go what is picked, and turns back from the story's things to the group (the right button); a question
        /// is answered with its "no". False = there was nothing to let go.</summary>
        public bool LasaAlesul()
        {
            if (m_Intrebare != null) Raspunde(null);
            else if (m_Poveste) Intoarce();
            else if ((m_Ales == null || m_AlesSingur) && !LocAles.HasValue && m_Ratie.Count == 0) return false;
            else
            {
                Nimic();
                m_Refa();
            }
            return true;
        }

        /// <summary>Draws the tray, and what is over the plank when it is not the group, as things are now.</summary>
        public void Deseneaza()
        {
            m_Aprinsa = null;
            m_Incercuite.Clear();
            // what had no room goes in by itself once there is some (food made into rations, a thing thrown away, sold, put in
            // the chest); where it lies on the plank, the player chooses
            if (m_Fel != Sus.Asteapta) Rucsacul.IaCeIncape();
            // the lists stay where they were scrolled
            for (int i = 0; i < m_Unde.Length; i++)
                if (m_Derulare[i] != null) m_Unde[i] = m_Derulare[i].content.anchoredPosition.y;
            // the one picked, as it is now (a ration made meanwhile leaves fewer in its square, or none); on the plank, where
            // there are no places, a kind stands whole
            if (m_Ales != null && m_Ales.piesa == null)
                m_Ales.cate = Mathf.Min(m_AlesSus && m_Fel != Sus.Cufar ? int.MaxValue : Rucsacul.PeLoc, CateAcum(m_Ales.id, m_AlesSus) - m_AlesLoc * Rucsacul.PeLoc);
            if (m_Ales != null && (m_Ales.cate <= 0 || !Lucrurile(m_AlesSus).Any(x => x.id == m_Ales.id))) m_Ales = null;
            m_Ratie.RemoveAll(a => Ratia.Cate(a) <= 0);

            if (CuPoveste) m_T.Steagul(m_Poveste ? "Înapoi" : "Obiecte de", m_Poveste ? "la grup" : "poveste", Intoarce);
            if (m_Poveste) Povestea();
            else if (m_Fel == Sus.Cufar) Cufarul();
            else if (m_Fel == Sus.Marfa) Marfa();
            else if (m_Fel == Sus.Asteapta) Asteapta();
            else m_T.Romb();
            m_Foaie = Tava.Zona(m_T.fata, "Foaie Rucsac");
            if (m_Fel == Sus.Grupul) m_Foaie.gameObject.AddComponent<TintaPiesa>();   // (a worn piece let go on any of its squares: off him)
            Tava.Despart(m_Foaie, 471f);
            Rucsac();
            Nepurtate();
            Tava.Despart(m_Foaie, 1599f);
            Dreapta();
            m_Arata = false;
            if (m_Intrebare != null) Voalul();
            m_Stanga = Tava.Zona(m_Foaie, "Descriere");
            Stanga();
        }

        RectTransform m_Foaie, m_Stanga;   // the tray's sheet and, on it, the words at its left (drawn anew by themselves)
        Tava.Casuta m_Aprinsa;             // the square of the one picked
        readonly List<Tava.Casuta> m_Incercuite = new List<Tava.Casuta>();   // those ringed for its sake
        bool m_Arata;                      // the one picked must be in sight, however its list was scrolled

        List<Rucsacul.Lucru> Lucrurile(bool sus) => (m_Fel, sus) switch
        {
            (Sus.Cufar, true) => Rucsacul.InCufar(),
            (Sus.Marfa, true) => DeVanzare(),
            (Sus.Asteapta, true) => Rucsacul.DeLuat.Select(x => Rucsacul.Cu(x.id, x.cate)).ToList(),
            _ => Rucsacul.InRucsac(),
        };

        int CateAcum(string id, bool sus) => Lucrurile(sus).Where(x => x.id == id).Sum(x => x.cate);

        // ---------------------------------------------------------------- the backpack

        // a kind over as many squares as it takes; what is only for selling comes last
        static List<(Rucsacul.Lucru l, int loc)> Casutele(IEnumerable<Rucsacul.Lucru> lucruri)
        {
            var r = new List<(Rucsacul.Lucru, int)>();
            foreach (var l in lucruri.Where(l => l.piesa == null).OrderBy(l => SemnulLui(l) == Folosinta.Marfa))
                for (int i = 0; i < l.Casute; i++)
                    r.Add((new Rucsacul.Lucru { id = l.id, nume = l.nume, text = l.text, icon = l.icon, cate = Mathf.Min(Rucsacul.PeLoc, l.cate - i * Rucsacul.PeLoc) }, i));
            return r;
        }

        // the places on foot, twelve, six on a row; with an animal's, or with more things than places (what was hunted on the
        // road), all of them smaller, on three rows: the backpack's four on a row, each animal's two under its name
        void Rucsac()
        {
            const float x0 = Tava.XRucsac;
            var p = Tava.Zona(m_Foaie, "Rucsacul");
            var celule = Casutele(Rucsacul.InRucsac());
            int locuri = Rucsacul.Locuri;
            bool mici = locuri > Rucsacul.LocuriPeJos || celule.Count > locuri;
            float l = Tava.Lat(m_T.Rand(p, "Rucsac", m_T.titlu, 29f, Tava.Aur, x0, Tava.YTitlu));
            var nr = m_T.Rand(p, $"{celule.Count} / {locuri}", m_T.fb, 24f, celule.Count >= locuri ? Tava.Rosu : Tava.Crem, x0 + l + 14f, Tava.YTitlu);
            nr.name = "Locuri";
            nr.raycastTarget = true;
            Card(nr.gameObject, "Locurile", $"{Rucsacul.PeLoc} bucăți dintr-un fel țin un loc. Monedele și echipamentul nu țin loc.");

            void Una(RectTransform unde, int i, float x, float y, float d) =>
                Casuta(unde, x, y, d, i < celule.Count ? celule[i].l : null, i < celule.Count ? celule[i].loc : 0, false, i >= locuri);

            if (!mici)
            {
                for (int i = 0; i < locuri; i++) Una(p, i, x0 + i % 6 * 118f, Tava.YLocuri + i / 6 * 118f, 110f);
                // the two saddles, each with six more places, locked until the animal is here
                float x = x0 + 700f;
                foreach (var s in Seile.Toate.Reverse()) x = Inchisa(p, s, x, true) - 22f;
                return;
            }
            const float d = 79f, pas = 84f, sus = Tava.YLocuri - 6f;
            if (celule.Count > locuri)
            {
                int randuri = Mathf.Max(3, (celule.Count + 7) / 8);
                var v = Vizor(p, 0, x0, sus, 8 * pas - 5f, 3 * pas - 5f, randuri * pas - 5f, pas);
                for (int i = 0; i < celule.Count; i++) Una(v, i, i % 8 * pas, i / 8 * pas, d);
                return;
            }
            int k = 0;
            float xs = x0;
            void Grup(int cate, int coloane)
            {
                for (int i = 0; i < cate; i++) Una(p, k++, xs + i % coloane * pas, sus + i / coloane * pas, d);
                xs += coloane * pas - 5f + 21.5f;
            }
            Grup(Rucsacul.LocuriPeJos, 4);
            foreach (var s in Seile.Toate)
            {
                if (!s.Are)
                {
                    Inchisa(p, s, xs, false);
                    xs += 2f * pas + 16.5f;
                    continue;
                }
                var ic = s.icon(m_T.ui.tema);
                Tava.Desen(p, ic, Tava.Potrivit(ic, xs + 17f, Tava.YTitlu, 34f, 34f)).raycastTarget = true;
                var t = m_T.Rand(p, s.nume, m_T.titlu, 23f, Tava.Aur, xs + 42f, Tava.YTitlu);
                t.raycastTarget = true;
                Card(t.gameObject, s.rand, s.text);
                LaMouse.Pe(t.gameObject).clic = () => Animale.Arata(m_T.ui, s.semn == "zimbrac");
                Grup(Rucsacul.LocuriSa, 2);
            }
        }

        // an animal not yet with the group: its head in the dark, a lock and the places it would bring; drawn up to x or from
        // it, where it ends (begins) back
        float Inchisa(RectTransform p, Seile.Sa s, float x, bool panaLaX)
        {
            string text = $"+{Rucsacul.LocuriSa} locuri";
            float lat = 40f + m_T.Lat(text, m_T.f, 21f), x0 = panaLaX ? x - lat : x;
            var ic = s.icon(m_T.ui.tema);
            Tava.Desen(p, ic, Tava.Potrivit(ic, x0 + 16f, Tava.YTitlu, 36f, 36f), Tava.Rgb(242, 236, 228));
            Tava.Desen(p, m_T.ui.tema.lacat, Tava.Potrivit(m_T.ui.tema.lacat, x0 + 29f, Tava.YTitlu + 9f, 200f, 22f));
            m_T.Rand(p, text, m_T.f, 21f, Tava.CremStins, x0 + 40f, Tava.YTitlu);
            var z = Ui.Imagine("Sa", p, null, Color.clear);
            Tava.La(z.rectTransform, x0 - 4f, Tava.YTitlu - 20f, lat + 8f, 42f);
            Card(z.gameObject, s.titluInchis, s.inchis);
            return panaLaX ? x0 : x0 + lat;
        }

        void Card(GameObject pe, string titlu, string text)
        {
            var lm = LaMouse.Pe(pe);
            lm.intra = () => m_T.Fisa(titlu, text);
            lm.iese = () => m_T.FaraFisa();
        }

        // ---------------------------------------------------------------- the gear nobody wears

        void Nepurtate()
        {
            var p = Tava.Zona(m_Foaie, "Nepurtate");
            TitluNepurtate(p, Tava.XNepurtate, Tava.YTitlu, 29f, 21f, 14f);
            var piese = Rucsacul.InRucsac().Where(l => l.piesa != null).ToList();
            bool mici = Rucsacul.Locuri > Rucsacul.LocuriPeJos || piese.Count > 6;   // (as large as the backpack's, while they fit)
            if (mici) Piesele(p, piese, 1, Tava.XNepurtate, Tava.YLocuri - 6f, 79f, 84f, 4, 3, false);
            else Piesele(p, piese, 1, Tava.XNepurtate, Tava.YLocuri, 110f, 118f, 3, 2, false);
        }

        void TitluNepurtate(RectTransform p, float x, float y, float marime, float mic, float gol)
        {
            float l = Tava.Lat(m_T.Rand(p, "Nepurtate", m_T.titlu, marime, Tava.Aur, x, y));
            m_T.Rand(p, "nu țin loc", m_T.fi, mic, Tava.Crem, x + l + gol, y);
        }

        // so many squares in sight; more pieces than that are scrolled
        void Piesele(RectTransform p, List<Rucsacul.Lucru> piese, int lista, float x, float y, float d, float pas, int col, int randuri, bool sus)
        {
            int toate = Mathf.Max(randuri, (piese.Count + col - 1) / col), care = m_Arata ? piese.FindIndex(l => EAles(l, 0, sus)) : -1;
            if (care >= 0) m_Unde[lista] = Mathf.Clamp(m_Unde[lista], (care / col + 1 - randuri) * pas, care / col * pas);   // (just taken off somebody: in sight)
            var v = toate > randuri ? Vizor(p, lista, x, y, col * pas - (pas - d), randuri * pas - (pas - d), toate * pas - (pas - d), pas) : null;
            for (int i = 0; i < toate * col; i++)
                Casuta(v ?? p, (v == null ? x : 0f) + i % col * pas, (v == null ? y : 0f) + i / col * pas, d, i < piese.Count ? piese[i] : null, 0, sus);
        }

        // where a list longer than its room is seen: the wheel moves it, a row at a notch, and the bar beside it
        RectTransform Vizor(RectTransform p, int care, float x, float y, float w, float h, float tot, float rand)
        {
            const float afara = 5f;   // (a little of the light of the one picked; no more: the next row is as far)
            var vizor = Ui.Imagine("Lista", p, null, Color.clear);   // (an image, so the wheel is felt between the squares too)
            Tava.La(vizor.rectTransform, x - afara, y - afara, w + 2f * afara, h + 2f * afara);
            vizor.gameObject.AddComponent<RectMask2D>();
            var sr = vizor.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.inertia = false;
            sr.scrollSensitivity = rand / 6f;   // (a notch of the wheel is six of Unity's units)
            var cont = Ui.Nou("Continut", vizor.transform);
            cont.anchorMin = new Vector2(0f, 1f);
            cont.anchorMax = new Vector2(1f, 1f);
            cont.pivot = new Vector2(0.5f, 1f);
            cont.sizeDelta = new Vector2(0f, tot + 2f * afara);
            cont.anchoredPosition = new Vector2(0f, Mathf.Clamp(m_Unde[care], 0f, tot - h));
            sr.content = cont;
            sr.viewport = vizor.rectTransform;
            m_Derulare[care] = sr;
            var bara = Ui.Imagine("Derulare", p, null, Tava.Rgb(150, 110, 60, 0.25f));
            Tava.La(bara.rectTransform, x + w + 9f, y, 5f, h);
            var maner = Ui.Imagine("Maner", bara.rectTransform, null, Tava.Rgb(196, 148, 80));
            Ui.Umple(maner.rectTransform);
            var sb = bara.gameObject.AddComponent<Scrollbar>();
            sb.transition = Selectable.Transition.None;
            sb.direction = Scrollbar.Direction.BottomToTop;
            sb.targetGraphic = maner;
            sb.handleRect = maner.rectTransform;
            sr.verticalScrollbar = sb;
            var inauntru = Ui.Nou("Casute", cont);
            Tava.La(inauntru, afara, afara, w, tot);
            return inauntru;
        }

        // ---------------------------------------------------------------- the coins, the rations, the way out

        void Dreapta()
        {
            const float x = Tava.XDreapta, lat = 264f;
            var p = Tava.Zona(m_Foaie, "Ratiile");
            m_T.Monede(p, x, Tava.YTitlu, Grupul.Monede == 0 ? "Nicio monedă" : Monede(Grupul.Monede), 25f, 36f);

            // how many there are, for how long, how many more can be made; and, under the mouse, how many the road asks for
            var sac = Rucsacul.Icon("ratii");
            var la = Tava.Potrivit(sac, x + 41f, 839f, 82f, 200f);
            Tava.UmbraLui(p, sac, la, 4f, 0.77f);
            Tava.Desen(p, sac, la);
            int oameni = Grupul.Membri.Count;
            string drum = TextDrum();
            bool lipsesc = drum != null && drum.Contains("<color=");   // (it says so in red)
            m_T.Rand(p, Grupul.Ratii == 0 ? "Nicio rație" : HartaSectorului.Cate(Grupul.Ratii, "rație", "rații"), m_T.fb, 25f, lipsesc ? Tava.Rosu : Tava.Crem, x + 94f, 825f, 0f, lat - 94f);
            m_T.Rand(p, $"se mănâncă {(oameni == 1 ? "una" : oameni.ToString())} pe zi", m_T.f, 20f, Tava.CremStins, x + 94f, 855f, 0f, lat - 92f);
            var intra = Ratia.CeIntra(out int ies);
            string din = string.Join(" + ", intra.Select(kv => $"{kv.Value} {Ratia.Al(kv.Key).nume}"));
            m_T.Rand(p, ies == 0 ? DeCeNu() : ies == 1 ? "Din merinde mai iese una." : $"Din merinde mai ies {ies}.", m_T.f, 21f, Tava.CremStins, x, 899f, 0f, lat);
            var z = Ui.Imagine("Ratii", p, null, Color.clear);
            Tava.La(z.rectTransform, x, 802f, lat, 112f);
            Card(z.gameObject, "Rații", string.Join("\n", new[] { drum, ies > 0 ? $"Din merinde {(ies == 1 ? "iese una" : $"ies {ies}")}: {din}." : null, $"O rație: {Ratia.TextReteta}." }.Where(s => s != null)));
            m_T.Buton(p, "Fă rația", x, 922f, 128f, 44f, 21f, ies > 0 ? FaRatia : (Action)null);
            var toate = m_T.Buton(p, ies > 0 ? $"Toate ({ies})" : "Toate", x + 136f, 922f, 128f, 44f, 21f, ies > 0 ? () => Facut(Ratia.FaToate()) : (Action)null);
            if (ies > 0)
            {
                var lm = LaMouse.Pe(toate.gameObject);
                lm.intra += () => m_T.Fisa($"Toate ({ies})", $"Intră {din}.");
                lm.iese += () => m_T.FaraFisa();
            }
            m_T.Buton(p, Iesirea, x, Tava.YJos - 48f, lat, 48f, 24f, () => Iesi?.Invoke()).name = "Inchide";
        }

        // (with nothing picked, or with a food or a drink, the game puts what is missing)
        void FaRatia()
        {
            if (Ratia.Fa(Ratia.Propune(m_Ratie))) Facut(1);
        }

        void Facut(int n)
        {
            m_Refa();
            if (n > 0) m_T.Toast($"Ai făcut {HartaSectorului.Cate(n, "rație", "rații")}. {FaraLoc}".TrimEnd());
        }

        // what has no room (a ration just made, with every place taken): its own screen opens once this one closes
        string FaraLoc => m_Fel == Sus.Asteapta || Rucsacul.DeLuat.Count == 0 ? null : $"N-ai loc pentru: {Rucsacul.TextDeLuat()}.";

        static string DeCeNu()
        {
            bool Are(string fel) => Ratia.Lucruri.Any(x => x.fel == fel && Ratia.Cate(x.id) > 0);
            return !Are("mancare") ? (Are("bautura") ? "N-ai nicio mâncare pentru rații." : "N-ai merinde pentru rații.") : "N-ai nicio băutură pentru rații.";
        }

        // how many rations the road asks for: the one walked now, or the one last looked at on the sector's map
        static string TextDrum()
        {
            int oameni = Grupul.Membri.Count;
            string Rat(int n) => HartaSectorului.Cate(n, "rație", "rații").Replace(' ', '\u00a0');
            string Cat(int cere, string macar = "") => Grupul.Ratii >= cere ? "" : $" <color=#{Tava.Hex(Tava.Rosu)}>{(cere - Grupul.Ratii == 1 ? "Lipsește" : "Lipsesc")} {macar}{(cere - Grupul.Ratii == 1 ? "una" : (cere - Grupul.Ratii).ToString())}.</color>";
            if (Calatoria.Activa)
            {
                int cere = Mathf.Max(0, Calatoria.Plan.popasuri.Count - Calatoria.Popas) * oameni + Calatoria.Plan.RatiiDamb(Calatoria.Popas);
                return cere > 0 ? $"Drumul mai cere {Rat(cere)}.{Cat(cere)}" : null;
            }
            if (HartaSectorului.DrumulPrivit is not { } d || d.nopti <= 0) return null;
            var damb = HartaSectorului.DambPeDrum;
            int unu = d.nopti * Grupul.LaDrum + damb.prin, doi = d.noptiOcolis * Grupul.LaDrum + damb.ocolis;
            return doi > 0 ? $"{d.nume}: {Rat(unu)} pe la pod, {doi} pe ocoliș.{Cat(unu, "cel puțin ")}" : $"{d.nume}: drumul cere {Rat(unu)}.{Cat(unu)}";
        }

        // ---------------------------------------------------------------- a square

        static bool EMerinde(Rucsacul.Lucru l) => l != null && l.piesa == null && Ratia.Al(l.id) is { Marfa: false, Seara: false };

        // what a thing is for
        static Folosinta SemnulLui(Rucsacul.Lucru l) =>
            l.piesa != null || l.id == "ratii" || l.id == "lemne" ? Folosinta.Niciuna : l.id.StartsWith("obiect:") ? Folosinta.Lupta : EMerinde(l) ? Folosinta.Merinde
            : Ratia.Al(l.id) is { Seara: true } ? Folosinta.Niciuna : Folosinta.Marfa;

        // the sign on its square, only where it tells something: on bread (the one eaten and the one kept for a fight look alike and
        // have one name), or where whoever sells buys it too
        Folosinta CuSemn(Rucsacul.Lucru l) =>
            m_Fel == Sus.Marfa && Da(l.id) > 0 ? Folosinta.Marfa : l.nume == Rucsacul.Nume("paine") ? SemnulLui(l) : Folosinta.Niciuna;

        static readonly string[] k_UndeSePoarta = { "cap", "haină", "pantaloni", "armă", "mâna stângă" };

        static string CuMica(string s) => string.IsNullOrEmpty(s) ? s : char.ToLower(s[0]) + s.Substring(1);

        // where a thing is used and what it does there, in one sentence
        static string Folos(Rucsacul.Lucru l)
        {
            if (l.piesa != null) return k_UndeSePoarta[(int)l.piesa.loc] + (l.piesa.armura > 0 ? $" · +{l.piesa.armura} armură" : "");
            if (l.id == "ratii") return "La tabără: una de om pe zi.";
            if (l.id == "lemne") return "La tabără: un braț arde o noapte.";
            if (l.id.StartsWith("obiect:")) return string.IsNullOrEmpty(l.text) ? "Se folosește în luptă." : $"În luptă: {char.ToLower(l.text[0])}{l.text.Substring(1)}";
            return Ratia.Al(l.id) is { } x ? (x.Marfa ? "De vânzare, la negustor sau la han." : x.Seara ? "La tabără: " + CuMica(TreburiTabara.Rostul(x.id)) : $"Merinde: {x.Fel} pentru rații.") : "";
        }

        /// <summary>The card at the mouse: a set's piece says how much of the set he wears.</summary>
        public static string TextFisa(Rucsacul.Lucru l, Grupul.Membru om)
        {
            if (l.piesa?.set == null) return Folos(l);
            int are = om != null ? Echipamentul.PieseSetVanator.Count(id => Echipamentul.Poarta(om, id)) : 0;
            return $"{Folos(l)}\nDin {l.piesa.set}{(are > 0 ? $": {Prenume(om)} poartă {are} din {Echipamentul.PieseSetVanator.Length}" : "")}. Cu toate trei: +{Echipamentul.BonusSet} armură.";
        }

        /// <param name="peste">It has no place of its own (more things than places).</param>
        void Casuta(RectTransform p, float x, float y, float d, Rucsacul.Lucru l, int loc, bool sus, bool peste = false)
        {
            if (l == null)
            {
                m_T.Loc(p, "Loc", x, y, d, null, 0f, false, false);
                return;
            }
            bool ales = EAles(l, loc, sus);
            // an empty place of his is picked: the pieces that fit it are ringed, the others fade
            bool potrivita = l.piesa != null && LocGol is { } gol && l.piesa.loc == gol, stinsa = l.piesa != null && LocGol.HasValue && !potrivita;
            var c = m_T.Loc(p, "Loc", x, y, d, l.icon, l.piesa != null ? 0.8f : d > 95f ? 0.78f : 0.84f, true, ales, stinsa ? 0.35f : 1f, l.piesa == null ? l.cate : 0);
            if (ales) m_Aprinsa = c;
            m_T.Semn(c, l.piesa != null ? Folosinta.Niciuna : CuSemn(l), m_Fel == Sus.Marfa && !sus ? Da(l.id) : 0);
            // (the other half of the next ration)
            if (potrivita || !ales && !sus && loc == 0 && m_Ratie.Contains(l.id))
            {
                c.Incercuieste();
                m_Incercuite.Add(c);
            }
            if (peste) c.fond.color = Tava.Rgb(255, 170, 150);
            var lm = LaMouse.Pe(c.rt.gameObject);
            lm.intra = () =>
            {
                if (SeTrage) return;
                c.Rama(true);
                if (!ales) m_T.Fisa(Scris(l), TextFisa(l, Om?.Invoke()));   // (of the one picked, the words at the left say more)
            };
            lm.iese = () =>
            {
                c.Rama(false);
                m_T.FaraFisa();
            };
            lm.clic = () => Clic(l, loc, sus);
            if (m_Fel == Sus.Grupul)
            {
                if (l.piesa != null && !m_Poveste) DeTras?.Invoke(c, l.piesa, null, l.icon);
            }
            else if (m_Fel == Sus.Cufar || l.piesa == null) TragereIntre(c, l, loc, sus);
        }

        // ---------------------------------------------------------------- the clicks

        // a double click is counted here, not by the object clicked: the square is drawn anew after the first one
        const float k_Dublu = 0.35f;
        string m_UltimulClic;
        float m_CandClic = -1f;

        bool Dublu(string pe)
        {
            bool da = pe == m_UltimulClic && Time.unscaledTime - m_CandClic < k_Dublu;
            m_UltimulClic = da ? null : pe;
            m_CandClic = Time.unscaledTime;
            return da;
        }

        float m_CandFapta = -1f;

        void Clic(Rucsacul.Lucru l, int loc, bool sus)
        {
            if (Dublu($"{sus}:{l.id}:{loc}"))
            {
                m_CandFapta = Time.unscaledTime;
                Fapta(l, sus);
            }
            // (double clicks one after another, to buy more: the first click of the next one doesn't let go what is picked; nor
            // does the click with which a thing picked up is let go in its own square)
            else if (!EAles(l, loc, sus) || !SeTrage && Time.unscaledTime - m_CandFapta > 2f * k_Dublu) Alege(l, loc, sus);
        }

        bool EAles(Rucsacul.Lucru l, int loc, bool sus) => m_Ales != null && m_Ales.id == l.id && m_AlesLoc == loc && m_AlesSus == sus;

        // a click picks the square; again, it lets it go. Food or drink, in the backpack, is picked for the next ration too:
        // another of its kind takes its place
        void Alege(Rucsacul.Lucru l, int loc, bool sus)
        {
            bool acelasi = EAles(l, loc, sus);
            LocAles = null;
            m_AlesSingur = false;
            m_Ales = acelasi ? null : l;
            m_AlesSus = sus;
            m_AlesLoc = loc;
            m_Cate = m_Fel == Sus.Marfa && sus ? 1 : l.cate;   // (bought from one up; moved or sold, the whole square)
            if (l.piesa != null) m_Poveste = false;            // (somebody has to be seen wearing it)
            if (acelasi || SeMuta || sus || !EMerinde(l) || Da(l.id) > 0) m_Ratie.Clear();   // (something else picked: no food stays ringed beside it)
            else
            {
                string fel = Ratia.Al(l.id).fel;
                m_Ratie.RemoveAll(a => Ratia.Al(a)?.fel == fel);
                m_Ratie.Add(l.id);
            }
            m_Refa();
        }

        // things only go over the plank and back (the chest, what waits)
        bool SeMuta => m_Fel is Sus.Cufar or Sus.Asteapta;

        // what a double click does here (what loses something, "Aruncă", has none)
        void Fapta(Rucsacul.Lucru l, bool sus)
        {
            if (SeMuta && (l.piesa == null || m_Fel == Sus.Cufar)) Muta(l, sus);
            else if (m_Fel == Sus.Marfa && sus) Ia(l.id, 1);
            else if (m_Fel == Sus.Marfa && Da(l.id) > 0) Vinde(l.id, 1);
            else if (l.piesa != null && Om != null) PunePeEl(l.piesa);
        }

        /// <summary>A click on one of his places: picks it, with its piece or empty; again, lets it go. A double click on a
        /// piece takes it off.</summary>
        public void ClicPeLoc(Echipamentul.Loc loc)
        {
            bool dublu = Dublu("loc:" + loc);
            if (SeTrage && LocAles == loc) return;   // (picked up and let go in its own place: it stays the one picked)
            if (dublu)
            {
                if (Echipamentul.Purtat(Om(), loc) is { fixa: false }) DaJos(loc);
                return;
            }
            bool acelasi = LocAles == loc;
            Nimic();
            if (!acelasi) LocAles = loc;
            m_Refa();
        }

        /// <summary>Picks one of his places, without drawing (a piece was just let go on him).</summary>
        public void AlegeLocul(Echipamentul.Loc loc)
        {
            Nimic();
            LocAles = loc;
        }

        // his place picked, when it is empty
        Echipamentul.Loc? LocGol => LocAles is { } l && Om?.Invoke() is { } om && Echipamentul.Purtat(om, l) == null ? l : (Echipamentul.Loc?)null;

        // ---------------------------------------------------------------- dragging between the tray and what is over it

        // a square let go on the other side: all of it, or as many as the number at the left says when it is the one picked
        void Trasa(Rucsacul.Lucru l, int loc, bool deSus)
        {
            bool ales = EAles(l, loc, deSus);
            if (SeMuta) Muta(ales ? Bucati(l, m_Cate) : l, deSus);
            else if (deSus) Ia(l.id, ales ? m_Cate : 1);
            else Vinde(l.id, ales ? m_Cate : 1);
        }

        void TragereIntre(Tava.Casuta c, Rucsacul.Lucru l, int loc, bool sus)
        {
            if (l.icon == null || m_Intrebare != null) return;
            var t = c.rt.gameObject.AddComponent<Tras>();
            t.foi = this;
            t.lucru = l;
            t.casuta = c;
            t.loc = loc;
            t.deSus = sus;
        }

        class Tras : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            public FoileRucsacului foi;
            public Rucsacul.Lucru lucru;
            public Tava.Casuta casuta;
            public int loc;
            public bool deSus;

            public void OnBeginDrag(PointerEventData e)
            {
                if (e.button != PointerEventData.InputButton.Left) return;   // (the right one lets go what is picked)
                foi.m_T.Ridica(lucru.icon);
                casuta.Ridicata(true);
                foi.m_T.Duce(e);
            }

            public void OnDrag(PointerEventData e) => foi.m_T.Duce(e);

            public void OnEndDrag(PointerEventData e)
            {
                if (e.button != PointerEventData.InputButton.Left) return;
                bool seDucea = foi.m_T.SeTrage;
                foi.m_T.LasaJos();
                casuta.Ridicata(false);   // (refused, it is whole again; done, everything is drawn anew)
                if (seDucea && foi.m_T.PesteTava(e) == deSus) foi.Trasa(lucru, loc, deSus);
            }

            // (the window closed with it in hand)
            void OnDisable() => foi.m_T.LasaJos();
        }
    }
}
