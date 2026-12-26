using System;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FangsHonor.Sat
{
    // The left end of the tray: the thing picked, large, its name, what it is, what changes if one presses, and its deed, the
    // only lit button of the screen. A question (what is thrown away, what is left behind) is asked here too, with the rest of
    // the screen dimmed. Then the deeds themselves.
    public partial class FoileRucsacului
    {
        // what is said there: gathered by whoever knows it, drawn in one place
        class Detalii
        {
            public string nume;
            public Sprite icon;
            public bool stins;           // nothing is picked: the picture is only a sign
            public string descriere;     // what it is
            public string urmare;        // what changes
            public bool rau;             // it can't be done, or something is lost
            public string fapta;         // the deed's word (null: none) and the deed (null: it can't be done now)
            public Action laFapta;
            public string aDoua;         // a second button beside it
            public Action laADoua;
            public int pas;              // "how many", from one to so many (0: not asked)
            public Action arunca;        // it can be thrown away
        }

        const float k_Rand = 27f / 21f;   // the lines of the words, apart, by their size

        void Stanga()
        {
            var p = m_Stanga;
            Tava.Goleste(p);
            var d = m_Intrebare ?? Detaliile();
            const float x = Tava.XAles, xt = x + 178f, sus = Tava.YJos - 48f;
            m_T.Rand(p, d.nume, m_T.titlu, 29f, Tava.Aur, x, Tava.YTitlu, 0f, d.arunca != null ? 312f : 416f);
            if (d.arunca != null) m_T.Buton(p, "Aruncă", 364f, 752f, 90f, 36f, 19f, d.arunca);

            // the picture: as high as the tray, or, over a whole row of buttons, shorter
            bool rand = d.pas > 0 || d.aDoua != null;
            Tava.Lumina(p, x + 78f, 900f, 120f, 130f, Tava.Rgb(255, 190, 100, d.stins ? 0.048f : 0.117f));
            if (d.icon != null)
            {
                var la = Tava.Potrivit(d.icon, x + 78f, rand ? 886f : d.stins ? 900f : 922f, d.stins ? 140f : 152f, rand ? 160f : d.stins ? 150f : 206f);
                Tava.UmbraLui(p, d.icon, la, 6f, d.stins ? 0.75f : 0.93f);
                Tava.Desen(p, d.icon, la, d.stins ? Tava.Rgb(158, 154, 148) : Color.white);
            }

            // the words, as large as they fit over the buttons
            // (no word alone on a last row; what is tied by hand already, as the design breaks it, stays as it is)
            string unu = Ui.Legat(d.descriere), doi = d.urmare != null && d.urmare.Contains('\u00a0') ? d.urmare : Ui.Legat(d.urmare);
            float marime = 21f, loc = (d.fapta != null || rand ? sus - 6f : Tava.YJos) - 808f;
            int n1, n2;
            while (true)
            {
                n1 = m_T.Randuri(unu, m_T.fi, marime, 232f);
                n2 = m_T.Randuri(doi, m_T.fb, marime, 236f);
                if (marime <= 16f || (n1 + n2) * marime * k_Rand + (n1 > 0 && n2 > 0 ? 12f : 0f) <= loc) break;
                marime -= 0.5f;
            }
            float pas = marime * k_Rand, y = 808f + marime * 2f / 3f;
            if (n1 > 0) m_T.Paragraf(p, unu, m_T.fi, marime, pas, Tava.CremStins, xt, y, 232f);
            if (n2 > 0) m_T.Paragraf(p, doi, m_T.fb, marime, pas, d.rau ? Tava.Rosu : Tava.Crem, xt, n1 > 0 ? y + n1 * pas + 12f : y, 236f);

            // the deeds, always in the same places, so that a second press meets the same button
            if (d.pas > 0)
            {
                void Semnul(string semn, int cu, float unde)
                {
                    void Pas()
                    {
                        m_Cate = Mathf.Clamp(m_Cate + cu, 1, d.pas);
                        Stanga();
                    }
                    bool poate = Mathf.Clamp(m_Cate + cu, 1, d.pas) != m_Cate;
                    var b = m_T.Buton(p, semn, unde, sus, 46f, 48f, 28f, poate ? Pas : (Action)null);
                    if (!poate) return;
                    var t = b.gameObject.AddComponent<Tinut>();
                    t.foi = this;
                    t.cu = cu;
                    t.pas = Pas;
                }
                Semnul("−", -1, x);
                m_T.Rand(p, m_Cate.ToString(), m_T.fb, 30f, Tava.Crem, x + 75f, sus + 23f, 0.5f, 54f);
                Semnul("+", 1, x + 104f);
                if (d.fapta != null) m_T.Buton(p, d.fapta, x + 162f, sus, 252f, 48f, 21f, d.laFapta, true);
            }
            else if (d.aDoua != null)
            {
                m_T.Buton(p, d.fapta, x, sus, 202f, 48f, 23f, d.laFapta, true);
                m_T.Buton(p, d.aDoua, x + 212f, sus, 202f, 48f, 23f, d.laADoua);
            }
            else if (d.fapta != null) m_T.Buton(p, d.fapta, xt, sus, 232f, 48f, 24f, d.laFapta, true);
        }

        int m_TineCu;       // the plus (1) or the minus (-1) held down, and when it goes on by itself
        float m_TineLa;

        /// <summary>A plus or a minus that goes on by itself while it is held (many are bought at once). The words at the left
        /// are drawn anew at each step, the button with them: the new one, under the same mouse, goes on from the old one.</summary>
        class Tinut : MonoBehaviour, IPointerDownHandler
        {
            public FoileRucsacului foi;
            public int cu;
            public Action pas;

            public void OnPointerDown(PointerEventData e)
            {
                foi.m_TineCu = e.button == PointerEventData.InputButton.Left ? cu : 0;
                foi.m_TineLa = Time.unscaledTime + 0.4f;
            }

            void Update()
            {
                if (foi.m_TineCu != cu) return;
                var m = UnityEngine.InputSystem.Mouse.current;
                if (m == null || !m.leftButton.isPressed) foi.m_TineCu = 0;
                else if (Time.unscaledTime >= foi.m_TineLa && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, InterfataSat.Mouse, null))
                {
                    foi.m_TineLa = Time.unscaledTime + 0.09f;
                    pas();
                }
            }
        }

        // ---------------------------------------------------------------- what is said

        Detalii Detaliile()
        {
            var om = Om?.Invoke();
            if (m_Dusa != null) return InMana(om);
            if (m_Poveste && m_Ales == null) return DinPoveste();
            if (om != null && LocAles is { } loc) return Locul(om, loc);
            var l = m_Ales;
            if (l == null) return NimicAles();
            var d = new Detalii { nume = l.nume, icon = l.icon, descriere = l.piesa != null ? l.piesa.descriere : l.id == "ratii" ? "Mâncare și băutură: una de om pe zi." : l.text };
            if (m_Fel == Sus.Cufar) SpreCufar(d, l);
            else if (m_AlesSus && m_Fel == Sus.Marfa) DeCumparat(d, l);
            else if (m_AlesSus && m_Fel == Sus.Asteapta) DeLuat(d, l);
            else if (l.piesa != null) Piesa(d, l, om);
            else
            {
                // in the backpack
                if (m_Fel == Sus.Asteapta) DeLasat(d, l);
                else if (m_Fel == Sus.Marfa && Da(l.id) > 0) DeVandut(d, l);
                else if (EMerinde(l)) DeRatie(d);
                else if (m_Fel == Sus.Marfa) d.urmare = NuCumpara;
                else if (Ratia.Al(l.id) is { Seara: true }) d.urmare = "La tabără: unul pe\u00a0seară, lângă „Dormi”.";
                else if (SemnulLui(l) == Folosinta.Lupta) d.urmare = "În luptă: unul pe\u00a0tură, înaintea abilității.";
                if (d.pas == 0) d.arunca = () => Arunca(l);
            }
            return d;
        }

        // a piece nobody wears: what it would do for the one chosen. (Thrown away only at the chest: it takes no place, and
        // the design has no such button here)
        void Piesa(Detalii d, Rucsacul.Lucru l, Grupul.Membru om)
        {
            if (om == null)
            {
                d.urmare = m_Fel == Sus.Marfa ? NuCumpara : "Se pune pe cineva din Inventar.";
                return;
            }
            d.urmare = Punerea(om, l.piesa);
            d.fapta = $"Pune-{Pronume(l.nume)}";
            d.laFapta = () => PunePeEl(l.piesa);
        }

        Detalii NimicAles()
        {
            var d = new Detalii { nume = "Nimic ales", icon = m_T.ui.tema.iconRucsac, stins = true };
            string drum = TextDrum();
            d.descriere = Rucsacul.InRucsac().Any(x => x.piesa == null) ? drum : "Rucsacul e gol.";
            if (FaraLoc is { } fara)
            {
                d.urmare = fara;
                d.rau = true;
            }
            else d.urmare = m_Fel switch
            {
                Sus.Cufar => "Apasă pe un lucru sau trage-l în cufăr ori în rucsac.",
                Sus.Marfa => "Apasă pe un lucru ca să vezi ce e și cât costă.",
                Sus.Asteapta => Rucsacul.DeLuat.Count == 0 ? "Nu mai așteaptă nimic." : "Apasă pe un lucru sau trage-l în rucsac.",
                _ => "Apasă pe un lucru sau trage-l pe omul care să-l poarte.",
            };
            return d;
        }

        /// <summary>The name in the interface's short texts; of two in one ("Kaia și Ember"), the first.</summary>
        public static string Prenume(Grupul.Membru m)
        {
            string n = m.fisa.nume.Replace("Fratele ", "");
            int si = n.IndexOf(" și ", StringComparison.Ordinal);
            return si > 0 ? n.Substring(0, si) : n;
        }

        // "lui Vale", "Fratelui Elian", "Kaiei"
        static string Lui(Grupul.Membru m)
        {
            string n = m.fisa.Persoana;
            return n.StartsWith("Fratele ") ? "Fratelui " + n.Substring(8) : n.EndsWith("a") ? n.Substring(0, n.Length - 1) + "ei" : "lui " + n;
        }

        // what stands for a thing after a deed ("Pune-l", "Ia-o"), by its name; of more than one, "le"
        static string Pronume(string nume, int cate = 1)
        {
            string c = nume.Split(' ')[0];
            return cate > 1 || c == "Lemne" || c == "Cuțite" ? "le" : c == "Lapte" ? "l" : c == "Rații" || c.EndsWith("ă") || c.EndsWith("a") || c.EndsWith("e") ? "o" : c.EndsWith("i") ? "i" : "l";
        }

        // "Îl pui lui Vale: armura crește de la 5 la 7."
        static string Punerea(Grupul.Membru om, Echipamentul.Piesa p)
        {
            string cui = Pronume(p.nume) switch { "o" => "O", "i" => "Îi", _ => "Îl" };
            return $"{cui} pui {Lui(om)}: {Schimbarea(om.ArmuraMax, EchipamentulGrupului.ArmuraCu(om, p.loc, p))}.";
        }

        // (the two numbers stay on one line)
        static string Schimbarea(int acum, int apoi) =>
            apoi == acum ? (acum == 0 ? "armura nu se\u00a0schimbă" : $"armura rămâne\u00a0{acum}") : acum == 0 ? $"armura crește cu\u00a0{apoi}" : apoi == 0 ? "nu mai are\u00a0armură" : $"armura {(apoi > acum ? "crește" : "scade")} de\u00a0la\u00a0{acum}\u00a0la\u00a0{apoi}";

        // what a piece is; of a weapon, its three numbers one under another, as on an ability's card, then the line about it
        // (only the numbers while it is in the hand: then there is something else to say)
        static string Despre(Echipamentul.Piesa p, bool inMana = false) =>
            !p.fixa ? p.descriere : (inMana ? p.descriere.Split('\n')[0] : p.descriere).Replace(" · ", "\n");

        // one of his places picked: what he wears there and what his armour would be without it; or what would go there
        Detalii Locul(Grupul.Membru om, Echipamentul.Loc loc)
        {
            var p = Echipamentul.Purtat(om, loc);
            if (p == null)
                return new Detalii
                {
                    nume = Echipamentul.NumeLoc[(int)loc], icon = FonturiActul1.Piesa(EchipamentulGrupului.DesenGol(loc)), stins = true, descriere = "Loc gol.",
                    urmare = Echipamentul.Rucsac.Any(x => x.loc == loc) ? "La „Nepurtate” e încercuit ce se poartă aici." : "N-ai nimic pentru locul ăsta.",
                };
            var d = new Detalii { nume = p.nume, icon = EchipamentulGrupului.DesenPurtat(om, p) ?? FonturiActul1.Piesa(EchipamentulGrupului.DesenGol(loc)), descriere = Despre(p) };
            if (p.fixa)
            {
                // the line about it, then its three numbers, in the light: they are what one looks for
                var r = p.descriere.Split('\n');
                d.descriere = r.Length > 1 ? r[1] : null;
                d.urmare = r[0].Replace(" · ", "\n");
            }
            else
            {
                string fara = Pronume(p.nume) switch { "o" => "ea", "i" => "ei", _ => "el" };
                d.urmare = $"Fără {fara}, {Schimbarea(om.ArmuraMax, EchipamentulGrupului.ArmuraCu(om, loc, null))}.";
                d.fapta = $"Dă-{Pronume(p.nume)} jos";
                d.laFapta = () => DaJos(loc);
            }
            return d;
        }

        // ---------------------------------------------------------------- a piece in the hand

        Echipamentul.Piesa m_Dusa;    // the piece being dragged, off one of his places or not, and over whom
        Echipamentul.Loc? m_DusaDin;
        Grupul.Membru m_PesteCine;

        /// <summary>A piece is carried by the mouse (null: no more): the words at the left are about it, and about whoever is
        /// under it.</summary>
        public void SeDuce(Echipamentul.Piesa p, Echipamentul.Loc? din, Grupul.Membru peste)
        {
            if (p != null && m_Dusa == null)
            {
                // picked up: it is the one picked, too
                Nimic();
                m_Aprinsa?.Stinge(true);
                foreach (var c in m_Incercuite) c.Incercuieste(false);
                if (din.HasValue) LocAles = din;
                else
                {
                    m_Ales = Rucsacul.DinPiesa(p);
                    m_AlesSus = false;
                    m_AlesLoc = 0;
                }
            }
            m_Dusa = p;
            m_DusaDin = din;
            m_PesteCine = peste;
            if (p != null && m_Stanga != null) Stanga();
        }

        Detalii InMana(Grupul.Membru om)
        {
            var cine = m_PesteCine ?? om;
            var d = new Detalii { nume = m_Dusa.nume, icon = m_DusaDin is { } din ? EchipamentulGrupului.DesenPurtat(om, m_Dusa) ?? FonturiActul1.Piesa(EchipamentulGrupului.DesenGol(din)) : m_Dusa.Sprite, descriere = Despre(m_Dusa, true) };
            bool poate = EchipamentulGrupului.PoatePurta(m_Dusa);
            string ce = Pronume(m_Dusa.nume);
            if (!poate)
            {
                d.rau = cine != om;
                d.urmare = d.rau ? $"{cine.fisa.Persoana} nu{(ce == "l" ? "-" : " ")}{ce} poate purta: fiecare rămâne cu arma lui." : "Fiecare rămâne cu arma lui.";
            }
            else if (m_DusaDin.HasValue && cine == om) d.urmare = $"Trage-{ce} pe altcineva sau pe tavă.";
            else d.urmare = Punerea(cine, m_Dusa);
            d.fapta = $"Pune-{ce}";
            d.laFapta = poate ? () => { } : (Action)null;
            return d;
        }

        // ---------------------------------------------------------------- the ration of what is picked

        // a food or a drink picked: the ration it would make, the other half proposed by the game until it is picked too
        void DeRatie(Detalii d)
        {
            var r = Ratia.Propune(m_Ratie);
            bool poate = Ratia.SePoateFace(r);
            d.urmare = poate ? $"Rația: {string.Join(" + ", r.Select(a => Ratia.Al(a).nume))}." : DeCeNu();
            d.rau = !poate;
            d.fapta = "Fă rația";
            d.laFapta = poate ? FaRatia : (Action)null;
        }

        // ---------------------------------------------------------------- what is done, with the one picked

        // so many of a square's things
        static Rucsacul.Lucru Bucati(Rucsacul.Lucru l, int n) => l.piesa != null || n >= l.cate ? l : Rucsacul.Cu(l.id, n);

        static string Scris(Rucsacul.Lucru l) => l.nume + (l.cate > 1 ? $" ×{l.cate}" : "");

        // put on, or taken off: the one picked stays picked where it went, so that a second press undoes it
        void PunePeEl(Echipamentul.Piesa p)
        {
            if (!Echipamentul.Pune(Om(), p, p.loc)) return;
            AlegeLocul(p.loc);
            m_Refa();
        }

        /// <summary>Takes a piece off the chosen one; it stays the one picked, in the tray.</summary>
        public void DaJos(Echipamentul.Loc loc)
        {
            var p = Echipamentul.Purtat(Om(), loc);
            if (!Echipamentul.Scoate(Om(), loc)) return;
            Nimic();
            m_Ales = Rucsacul.DinPiesa(p);
            m_AlesSus = false;
            m_AlesLoc = 0;
            m_Arata = true;
            m_Refa();
        }

        void Arunca(Rucsacul.Lucru l)
        {
            int raman = Rucsacul.Cate(l.id) - l.cate;
            Intreaba("Arunci?", l.icon, $"{Scris(l)}.", $"Nu se mai {(l.cate == 1 ? "poate" : "pot")} recupera.{(raman > 0 ? $" Îți {(raman == 1 ? "rămâne" : "rămân")}\u00a0{raman}." : "")}", "Aruncă", () =>
            {
                Rucsacul.Arunca(l);
                m_Ales = null;
                m_Refa();
                m_T.Toast($"Ai aruncat {Scris(l)}.{(raman > 0 ? $" Mai ai {raman}." : "")}");
            }, "Păstrează");
        }

        // over the plank or back, as many as fit there
        void Muta(Rucsacul.Lucru l, bool deSus)
        {
            int n = m_Fel == Sus.Asteapta ? deSus ? Rucsacul.IaDeLuat(l.id, l.cate) : Rucsacul.LasaAici(l)
                                          : deSus ? Rucsacul.DinCufar(l) : Rucsacul.InCufar(l);
            m_Ales = null;
            m_Refa();
            if (n == 0) m_T.Toast(deSus ? "Nu e loc în rucsac." : "Cufărul e plin.");
            else if (n < l.cate) m_T.Toast($"{l.nume}: {(n == 1 ? "a încăput doar una" : $"au încăput doar {n}")} din {l.cate}.");
        }

        // ---------------------------------------------------------------- a question

        Detalii m_Intrebare;

        /// <summary>A question waits for its answer: nothing else can be pressed.</summary>
        public bool SeIntreaba => m_Intrebare != null;

        /// <summary>Asks at the left of the tray, with everything else dimmed; "no" (Esc and the right button too) only takes
        /// the question away.</summary>
        void Intreaba(string titlu, Sprite icon, string ce, string urmare, string da, Action laDa, string nu)
        {
            m_Intrebare = new Detalii
            {
                nume = titlu, icon = icon, descriere = ce, urmare = urmare,
                fapta = da, laFapta = () => Raspunde(laDa), aDoua = nu, laADoua = () => Raspunde(null),
            };
            m_Refa();
        }

        void Raspunde(Action ce)
        {
            m_Intrebare = null;
            if (ce != null) ce();
            else m_Refa();
        }

        // the rest of the screen, dimmed, takes the mouse (far beyond the stage, for the wider screens)
        void Voalul()
        {
            var p = Tava.Zona(m_Foaie, "Voal");
            foreach (var r in new[] { new Rect(-3000f, -3000f, 7920f, 3000f + Tava.YScandura), new Rect(-3000f, Tava.YScandura, 3472f, 37f), new Rect(472f, Tava.YScandura, 5000f, 1000f) })
                Tava.La(Ui.Imagine("Voal", p, null, new Color(0f, 0f, 0f, 0.74f)).rectTransform, r.x, r.y, r.width, r.height);
        }
    }
}
