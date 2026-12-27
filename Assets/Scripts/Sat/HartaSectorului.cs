using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The sector's map (jocul_nou.md, decided by the author): a view above the village's map, with its places of
    /// interest. Over the place where the group is stands the marker with Vale's face, and beside it how the group goes
    /// (on foot, riding, the zimbrac). Under the mouse, a place says how long the way there is; a click on it opens its
    /// card: how long the way takes (days, hours), how many nights in the camp and how many rations the group needs (one
    /// a day for each, decided by the author), and when it gets there. On setting out, the dotted way shows, with an
    /// icon at each night's stop, and the marker walks on it while the hour passes; at dusk the group camps (a ration
    /// for each) and sets out again at dawn. While it walks, the group talks: a face and its line, without stopping
    /// (decided by the author). A click on the place where the group is goes into it (Baum: the village).
    /// The places, the ways and the hours are read by SatBuilder from the view's spec (Surse/Sector7/sector.txt).
    /// What the group says on the way and the names of the places are PROVISIONAL (proposed by Claude).
    /// </summary>
    public partial class HartaSectorului : MonoBehaviour
    {
        /// <summary>What is written about a place once a sign of the story is set (the bridge, after the garrison falls),
        /// and its painting then (Resources/Locuri). Empty: the text stays; the painting is the one with the sign's name,
        /// if there is one.</summary>
        [Serializable]
        public class Dupa
        {
            public string semn, descriere, imagine;
        }

        [Serializable]
        public class Loc
        {
            public string id, nume, nod, descriere;
            [Tooltip("Ce scrie despre el după ce un semn al poveștii e pus (ultimul care ține).")]
            public List<Dupa> dupa = new List<Dupa>();
            [Tooltip("Unde stă indicatorul cu Vale, deasupra locului, în pixeli pe imaginea de 1920×1080.")]
            public Vector2 poz;
            [Tooltip("Vederea în care se intră (Baum: harta satului); gol = încă nu se poate.")]
            public string vedere;
            [Tooltip("Unde stă numele lui, în pixeli (0,0 = sub indicator).")]
            public Vector2 eticheta;
            [Tooltip("Un loc mai mic (podul ars, piatra cu semne): numele lui, mai mic și mai stins, se aprinde sub mouse.")]
            public bool mic;

            /// <summary>The name after a preposition: "la vad", "spre trecătoare".</summary>
            public string FaraArticol => HartaSectorului.FaraArticol(nume);
        }

        /// <summary>A place's name as it goes after a preposition ("la", "spre", "de la"): a single word loses its article there
        /// ("Vadul": "la vad"; "Trecătoarea": "spre trecătoare"); with other words after it the name stays whole ("la Podul
        /// ars"), as does one without an article ("la Rast").</summary>
        public static string FaraArticol(string nume) => nume.Contains(' ') ? nume
            : nume.EndsWith("ul") ? char.ToLower(nume[0]) + nume.Substring(1, nume.Length - 3)
            : nume.EndsWith("ea") ? char.ToLower(nume[0]) + nume.Substring(1, nume.Length - 2) : nume;

        [Serializable]
        public class Nod
        {
            public string id;
            public Vector2 poz;
        }

        [Serializable]
        public class Drum
        {
            public string de, spre;
            [Tooltip("Locul prin care trece: padure, campie, lanuri, podis (drumul văzut de aproape).")]
            public string teren;
            public List<Vector2> puncte = new List<Vector2>();
            [Tooltip("Câte ore de mers ține, după poveste (harta nu e la scară); 0 = după lungime (orePe100).")]
            public float ore;
        }

        [Serializable]
        public class DrumDeAproape
        {
            public string teren, scena;
        }

        [Tooltip("Scena drumului văzut de aproape, pentru fiecare fel de loc.")]
        public List<DrumDeAproape> deAproape = new List<DrumDeAproape>();

        [Tooltip("Scena luptei, pentru fiecare fel de loc (evenimentele de pe drum).")]
        public List<DrumDeAproape> lupte = new List<DrumDeAproape>();

        [Tooltip("Ce se poate întâmpla pe drum (Surse/Drum/evenimente.txt).")]
        public List<Calatoria.Eveniment> evenimente = new List<Calatoria.Eveniment>();
        [Tooltip("Ce vrea fiecare din grup la un eveniment, cu vorba lui (Surse/Drum/evenimente.txt, sfat=).")]
        public List<Calatoria.Sfat> sfaturi = new List<Calatoria.Sfat>();

        /// <summary>
        /// A piece of road no way crosses, from either side, until a sign opens it (decided by the author, 19 December
        /// 2026: the orcs' garrison at the stone bridge, on the main road west of Baum). The piece is the one between
        /// its node and the node beyond it; its place, on the near side, can be gone to: there one chooses to attack,
        /// to turn back for the detour, or to wait. There is no toll (chosen by the author, 23 December 2026: "fără
        /// taxă, doar luptă sau ocoliș"). The orcs come in two waves, more of them when more of ours come; those of the
        /// first, once down, stay down (<see cref="Inamicii"/>, <see cref="TextePod"/>). How many, and what a defeat costs,
        /// are PROVISIONAL.
        /// </summary>
        [Serializable]
        public class Bariera
        {
            public string nod, loc;
            [Tooltip("Capătul celălalt al bucății de drum închise (de la nod până la el nu trece nimeni, din nicio parte).")]
            public string dincolo;
            [Tooltip("Semnul care o deschide (garnizoana învinsă).")]
            public string liber;
            [Tooltip("Cine apără (Orc@0,Orc@1+Zdrobitorul@0: valurile, după „+”, fiecare cu locul lui), în scena de luptă a terenului.")]
            public string lupta, teren;
            [Tooltip("Ce aduce în plus fiecare om al nostru peste trei, pe valuri (Orc@2+Orc@3;Orc@3+Orc@4: al patrulea; al cincilea).")]
            public string veterani;
            [Tooltip("Locul de dincolo la care duc cele două drumuri: prin ea și pe ocoliș.")]
            public string ocolis;
            public string titlu, text;

            public bool Deschisa => !string.IsNullOrEmpty(liber) && Povestea.Are(liber);

            /// <summary>This road is the piece it holds.</summary>
            public bool Tine(Drum d) => !string.IsNullOrEmpty(dincolo) && ((d.de == nod && d.spre == dincolo) || (d.de == dincolo && d.spre == nod));
        }

        public List<Bariera> bariere = new List<Bariera>();

        /// <summary>The tutorial's events (decided by the author: both ways teach the fight, the camp and the events):
        /// on a way through a barrier ("pod") or around it ("ocolis"), on those days of the way, those events come for sure.</summary>
        [Serializable]
        public class Ghid
        {
            public string fel;
            public List<int> zile = new List<int>();
            public List<string> evenimente = new List<string>();
        }

        public List<Ghid> ghid = new List<Ghid>();

        [Tooltip("Popasurile cu nume (sector_popas=): ale locurilor și cele trase după teren.")]
        public List<Calatoria.LocDePopas> popasuriCuNume = new List<Calatoria.LocDePopas>();

        [Tooltip("Cât de des, pe oră de mers (cel mult o dată pe zi).")]
        public float sansa = 0.06f;

        [Header("Tabăra de noapte")]
        public Sprite taberaPadure;
        public Sprite taberaPadureStinsa, taberaCamp, taberaCampStinsa;
        public AudioClip taberaSunet;
        public Sprite taberaPadurePloaie, taberaCampPloaie, taberaCampFlacara, taberaCampTrepied, taberaUmbra;
        public AudioClip taberaPloaie;
        public List<Calatoria.OmLaTabara> taberaOameni = new List<Calatoria.OmLaTabara>();
        public List<Sprite> taberaIconite = new List<Sprite>();

        public List<Loc> locuri = new List<Loc>();
        public List<Nod> noduri = new List<Nod>();
        public List<Drum> drumuri = new List<Drum>();

        [Tooltip("Ore de mers pe jos la 100 de pixeli de drum.")]
        public float orePe100 = 1.5f;

        [Tooltip("Ora la care pornește grupul dimineața și ora la care se oprește pentru noapte.")]
        public float plecare = 7f, popas = 19f;

        public string start = "baum";

        [Tooltip("Câte secunde ține pe hartă o oră de mers.")]
        public float secundePeOra = 0.8f;

        [Tooltip("Câte secunde ține pe hartă o noapte în tabără.")]
        public float secundeNoapte = 2.6f;

        /// <summary>Where the group is (a place's id); null = at <see cref="start"/>, where every journey begins.</summary>
        [Salvat] public static string LoculGrupului;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            LoculGrupului = null;
            DrumulPrivit = null;
            DambPeDrum = default;
        }

        /// <summary>The way last looked at on the map (a place's card): its name and its nights in the camp; with two ways
        /// (the closed bridge), through the bridge and round it. The inventory says how many rations it asks for. Null =
        /// none, or the group has set out.</summary>
        [Salvat] public static (string nume, int nopti, int noptiOcolis)? DrumulPrivit;

        /// <summary>The rations of the same way, or ways, that are the zimbrac's (Plan.RatiiDamb).</summary>
        [Salvat] public static (int prin, int ocolis) DambPeDrum;

        /// <summary>True while the group walks on the map (the map takes no clicks then).</summary>
        public bool Merge { get; private set; }

        /// <summary>How long a way takes, from the hour it is asked at.</summary>
        public class Plan
        {
            public Loc spre;
            public List<Vector2> puncte;
            public List<string> terenuri;         // the land of the piece of way that ends at each point
            public float plecare = 7f, seara = 19f;
            public float lungime;                 // px
            public float oreMers;                 // hours of walking
            public List<float> ore;               // the hours of walking up to each point (the ways keep their own hours)
            public float acum, pornire, sosire;   // hours since the first day's midnight
            public readonly List<float> popasuri = new List<float>();   // after how many hours of walking each night's stop comes
            /// <summary>"pod" = to a barrier's place; "ocolis" = around a closed barrier; null = neither.</summary>
            public string fel;
            /// <summary>The tutorial's events of this way: on which day of it (1 = the first), which event.</summary>
            public readonly List<(int zi, string eveniment)> ghid = new List<(int, string)>();
            /// <summary>The place left last, by its name; and whether this way began on the road after it (another way taken
            /// at a stop), so that what is walked of it is not the way back there.</summary>
            public string deUnde;
            public bool dinDrum;
            /// <summary>The nodes of the map along the way, in order, and after how many hours of walking each is reached (the
            /// places with something to see, and the named stops, stand at some of them).</summary>
            public readonly List<(string nod, float ore)> noduri = new List<(string, float)>();
            public int Nopti => popasuri.Count;
            public int Ratii => Nopti * Grupul.LaDrum + RatiiDamb();

            /// <summary>The land under one of its camps, as the camp itself takes it (Calatoria.TerenulTaberei).</summary>
            public string TerenLaPopas(int i) => TerenLa(Mathf.Max(0f, popasuri[i] - 0.05f) / Mathf.Max(0.01f, oreMers));

            /// <summary>The rations the zimbrac takes for himself in its camps, from the one numbered <paramref name="dela"/> on: one
            /// for each night in the forest (Animale.DinDesagi).</summary>
            public int RatiiDamb(int dela = 0)
            {
                int n = 0;
                for (int i = dela; i < popasuri.Count; i++) n += Animale.DinDesagi(TerenLaPopas(i));
                return n;
            }

            public float? OreLaNod(string nod)
            {
                foreach (var (n, o) in noduri)
                    if (n == nod) return o;
                return null;
            }

            /// <summary>After how many hours of walking the group is at a part (0..1) of the way's length: its dots stand at even
            /// distances, while each piece of it has its own pace.</summary>
            public float OreLaLungime(float parte)
            {
                if (ore == null || ore.Count != puncte.Count) return Mathf.Clamp01(parte) * oreMers;
                float d = Mathf.Clamp01(parte) * Lungime(puncte);
                for (int i = 1; i < puncte.Count; i++)
                {
                    float s = Vector2.Distance(puncte[i - 1], puncte[i]);
                    if (d <= s) return s <= 0f ? ore[i] : Mathf.Lerp(ore[i - 1], ore[i], d / s);
                    d -= s;
                }
                return oreMers;
            }

            /// <summary>The land at a part (0..1) of the hours of walking.</summary>
            public string TerenLa(float parte)
            {
                if (terenuri == null || puncte.Count < 2) return null;
                return terenuri[Bucata(parte, out _)];
            }

            /// <summary>Where the group is after a part (0..1) of the hours of walking.</summary>
            public Vector2 La(float parte)
            {
                if (puncte.Count == 0) return Vector2.zero;
                if (puncte.Count == 1) return puncte[0];
                int i = Bucata(parte, out float u);
                return Vector2.Lerp(puncte[i - 1], puncte[i], u);
            }

            // the piece of way (ending at point i) after a part of the hours, and how far along it
            int Bucata(float parte, out float u)
            {
                u = 1f;
                if (ore == null || ore.Count != puncte.Count)
                {
                    float d = Mathf.Clamp01(parte) * Lungime(puncte);
                    for (int i = 1; i < puncte.Count; i++)
                    {
                        float s = Vector2.Distance(puncte[i - 1], puncte[i]);
                        if (d <= s || i == puncte.Count - 1)
                        {
                            u = s <= 0f ? 1f : Mathf.Clamp01(d / s);
                            return i;
                        }
                        d -= s;
                    }
                    return puncte.Count - 1;
                }
                float h = Mathf.Clamp01(parte) * oreMers;
                for (int i = 1; i < puncte.Count; i++)
                    if (h <= ore[i] || i == puncte.Count - 1)
                    {
                        float s = ore[i] - ore[i - 1];
                        u = s <= 0f ? 1f : Mathf.Clamp01((h - ore[i - 1]) / s);
                        return i;
                    }
                return puncte.Count - 1;
            }
        }

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);
        static Color Rosu => new Color(1f, 0.45f, 0.36f);
        static Color Verde => new Color(0.55f, 0.95f, 0.45f);

        TemaInterfata m_Tema;
        Forme m_Forme;
        RectTransform m_Panza, m_Strat, m_Fise;
        RectTransform m_Indicator, m_Tinta;
        Image m_Calare;
        readonly List<Image> m_Puncte = new List<Image>();
        readonly List<RectTransform> m_Popasuri = new List<RectTransform>();
        ReplicileGrupului m_Replici;
        Vector2 m_Grup;   // where the marker stands now, px
        string m_Sub;     // the place under the mouse

        static MomentulZilei Momentul => TimpSat.Momentul;

        Loc Gaseste(string id) => locuri.Find(l => l.id == id);
        Loc Aici => m_PeDrum ?? Gaseste(LoculGrupului ?? start) ?? (locuri.Count > 0 ? locuri[0] : null);   // (held on a way: where it stands)

        /// <summary>The name of the place where the group is.</summary>
        public string UndeEGrupul => Aici?.nume;

        // ---------------------------------------------------------------- the ways

        Vector2 PozNod(string id)
        {
            var n = noduri.Find(x => x.id == id);
            if (n != null) return n.poz;
            var l = Gaseste(id);
            return l != null ? l.poz : Vector2.zero;
        }

        static float Lungime(IReadOnlyList<Vector2> p)
        {
            float s = 0f;
            for (int i = 1; i < p.Count; i++) s += Vector2.Distance(p[i - 1], p[i]);
            return s;
        }

        // how long a way takes as the group goes now (riding, each land shortens it by its own measure), and how many hours each
        // pixel of it is; what the file gives is on foot
        float OreDrum(Drum d) => (d.ore > 0f ? d.ore : Lungime(d.puncte) / 100f * orePe100) * Animale.FactorOre(d.teren);
        float Rata(Drum d) => RataPeJos(d) * Animale.FactorOre(d.teren);

        float RataPeJos(Drum d)
        {
            float l = Lungime(d.puncte);
            return d.ore > 0f && l > 0.01f ? d.ore / l : orePe100 / 100f;
        }

        /// <summary>The quickest way between two nodes, as the points along it (null = none), with each point's land and
        /// the hours per pixel of the piece ending at it. A barrier not yet open holds its piece of road, from both
        /// sides (the garrison's bridge: one goes there and back, not across), but for <paramref name="deschisa"/>,
        /// taken as open. <paramref name="noduri"/> gets the nodes along the way, in order.</summary>
        List<Vector2> Cale(string de, string spre, List<string> terenuri, List<float> rate, Bariera deschisa = null, List<string> noduri = null)
        {
            var dist = new Dictionary<string, float> { [de] = 0f };
            var prin = new Dictionary<string, (string nod, Drum drum)>();
            var deschise = new List<string> { de };
            var vazute = new HashSet<string>();
            while (deschise.Count > 0)
            {
                var n = deschise.OrderBy(x => dist[x]).First();
                deschise.Remove(n);
                if (n == spre) break;
                if (!vazute.Add(n)) continue;
                foreach (var d in drumuri)
                {
                    string alt = d.de == n ? d.spre : d.spre == n ? d.de : null;
                    if (alt == null || vazute.Contains(alt) || Inchis(d, deschisa)) continue;
                    float nd = dist[n] + OreDrum(d);
                    if (dist.TryGetValue(alt, out var vechi) && vechi <= nd) continue;
                    dist[alt] = nd;
                    prin[alt] = (n, d);
                    if (!deschise.Contains(alt)) deschise.Add(alt);
                }
            }
            if (de != spre && !prin.ContainsKey(spre)) return null;
            var puncte = new List<Vector2> { PozNod(spre) };
            var ter = new List<string>();
            var rt = new List<float>();
            var trecute = new List<string> { spre };
            for (string n = spre; n != de; n = prin[n].nod)
            {
                var (inapoi, d) = prin[n];
                trecute.Add(inapoi);
                var p = d.de == inapoi ? d.puncte : Enumerable.Reverse(d.puncte).ToList();
                for (int i = p.Count - 2; i >= 0; i--)
                {
                    puncte.Add(p[i]);
                    ter.Add(d.teren);
                    rt.Add(Rata(d));
                }
            }
            puncte.Reverse();
            ter.Reverse();
            rt.Reverse();
            // the first point has no piece of way ending at it: the land of the next
            ter.Insert(0, ter.Count > 0 ? ter[0] : null);
            rt.Insert(0, orePe100 / 100f);
            terenuri.AddRange(ter);
            rate?.AddRange(rt);
            if (noduri != null)
            {
                trecute.Reverse();
                noduri.AddRange(trecute);
            }
            return puncte;
        }

        /// <summary>A piece of road held by a barrier not yet open (the garrison's bridge).</summary>
        bool Inchis(Drum d, Bariera deschisa = null)
        {
            foreach (var b in bariere)
                if (b != deschisa && !b.Deschisa && b.Tine(d)) return true;
            return false;
        }

        /// <summary>The closed barrier whose place this is (null = none).</summary>
        Bariera BarieraLa(Loc l) => l == null ? null : bariere.Find(b => b.loc == l.id && !b.Deschisa);

        /// <summary>The group is beyond a closed barrier (at the hamlet, having come by the detour, with the garrison
        /// still at the bridge): the quickest way to the barrier's place, were it open, would cross the piece of road it
        /// holds. From there the barrier's place is reached only the long way round, on its near side, and the places
        /// behind it only by the detour: there are no two ways to show.</summary>
        bool DeDincolo(Bariera b)
        {
            var aici = Aici;
            if (aici == null || b == null || b.Deschisa) return false;
            var trecute = new List<string>();
            return Cale(aici.nod, b.nod, new List<string>(), null, b, trecute) != null && trecute.Contains(b.dincolo);
        }

        /// <summary>The places a way between two nodes goes past, in order (without its two ends).</summary>
        List<Loc> LocuriPeCale(string de, string spre, Bariera deschisa = null)
        {
            var noduri = new List<string>();
            var peCale = new List<Loc>();
            if (Cale(de, spre, new List<string>(), null, deschisa, noduri) == null) return peCale;
            for (int i = 1; i < noduri.Count - 1; i++)
            {
                var l = locuri.Find(x => x.nod == noduri[i]);
                if (l != null) peCale.Add(l);
            }
            return peCale;
        }

        /// <summary>From a closed barrier's place the detour goes back first: the first place on it one can go into
        /// (Baum), where the group turns back to and sets out again from (null = none).</summary>
        Loc Intoarcere(Bariera b)
        {
            var aici = Aici;
            var tinta = b != null ? Gaseste(b.ocolis) : null;
            if (aici == null || tinta == null) return null;
            return LocuriPeCale(aici.nod, tinta.nod).Find(l => !string.IsNullOrEmpty(l.vedere));
        }

        /// <summary>A place where there is nothing to do yet (no view of its own, no barrier, nothing left to see): said
        /// plainly, before one walks days for it.</summary>
        bool Gol(Loc l) => l != null && string.IsNullOrEmpty(l.vedere) && !bariere.Exists(b => b.loc == l.id) && Calatoria.LocNevazut(l.nod) == null;

        const string k_Gol = "Încă nu e nimic de făcut aici.";

        /// <summary>A place's painting (Resources/Locuri), by the last thing that has happened there; null = it has none.</summary>
        static Sprite Imaginea(Loc l)
        {
            Sprite s = null;
            foreach (var d in l.dupa ?? new List<Dupa>())
                if (!string.IsNullOrEmpty(d.semn) && Povestea.Are(d.semn))
                {
                    var noua = Resources.Load<Sprite>("Locuri/" + (string.IsNullOrEmpty(d.imagine) ? d.semn : d.imagine));
                    if (noua != null) s = noua;
                }
            return s != null ? s : Resources.Load<Sprite>("Locuri/" + l.id);
        }

        /// <summary>What is written about a place now: after a sign of the story, its later text.</summary>
        string Descriere(Loc l)
        {
            string s = l.descriere ?? "";
            if (l.dupa != null)
                foreach (var d in l.dupa)
                    if (!string.IsNullOrEmpty(d.semn) && !string.IsNullOrEmpty(d.descriere) && Povestea.Are(d.semn)) s = d.descriere;
            return s;
        }

        /// <summary>Whether the quickest way, were every barrier open, would go through a closed one (the way shown is then
        /// the detour).</summary>
        Bariera OcolesteBariera(Loc spre)
        {
            var aici = Aici;
            if (aici == null || spre == null) return null;
            foreach (var b in bariere)
            {
                if (b.Deschisa || b.loc == spre.id) continue;
                var rf = new List<float>();
                var re = new List<float>();
                var fara = Cale(aici.nod, spre.nod, new List<string>(), rf);
                var cuEa = Cale(aici.nod, spre.nod, new List<string>(), re, b);
                if (cuEa != null && (fara == null || OreCale(cuEa, re) + 0.5f < OreCale(fara, rf))) return b;
            }
            return null;
        }

        // the hours of a way, from its points and each piece's hours per pixel
        static float OreCale(List<Vector2> c, List<float> rate)
        {
            float s = 0f;
            for (int i = 1; i < c.Count && i < rate.Count; i++) s += Vector2.Distance(c[i - 1], c[i]) * rate[i];
            return s;
        }

        float Dimineata(float t) => Mathf.Floor(t / 24f) * 24f + plecare;

        /// <summary>The way from where the group is to <paramref name="spre"/>, if it set out now. With
        /// <paramref name="prin"/>, the way as it would be were that barrier open (only to show it on a card: the way
        /// through the garrison's bridge, beside the detour; the time of the fight is not in it).</summary>
        public Plan Planifica(Loc spre, Bariera prin = null)
        {
            var aici = Aici;
            if (aici == null || spre == null || aici == spre) return null;
            var ter = new List<string>();
            var rate = new List<float>();
            var cale = Cale(aici.nod, spre.nod, ter, rate, prin);
            if (cale == null) return null;
            var p = new Plan { spre = spre, puncte = new List<Vector2> { aici.poz }, terenuri = new List<string> { ter.Count > 0 ? ter[0] : null }, plecare = plecare, seara = popas };
            p.deUnde = Gaseste(LoculGrupului ?? start)?.nume;
            p.dinDrum = m_PeDrum != null;
            p.puncte.AddRange(cale);
            p.terenuri.AddRange(ter);
            p.puncte.Add(spre.poz);
            p.terenuri.Add(ter.Count > 0 ? ter[ter.Count - 1] : null);
            p.lungime = Lungime(p.puncte);
            // the hours up to each point: each way its own (from the place to its node and back, by the measure of the map)
            float baza = orePe100 / 100f;
            p.ore = new List<float> { 0f };
            for (int i = 1; i < p.puncte.Count; i++)
            {
                float r = i >= 2 && i - 1 < rate.Count && i < p.puncte.Count - 1 ? rate[i - 1] : baza * Animale.FactorOre(p.terenuri[i]);
                p.ore.Add(p.ore[i - 1] + Vector2.Distance(p.puncte[i - 1], p.puncte[i]) * r);
            }
            p.oreMers = p.ore[p.ore.Count - 1];
            PuneNodurile(p);
            float t = Momentul != null ? Momentul.OraTotalaTinta : 9f;   // (hours still passing, a sleep: from their end)
            p.acum = t;
            // at night they set out at dawn
            float ora = Mathf.Repeat(t, 24f);
            if (ora >= popas) t = Dimineata(t) + 24f;
            else if (ora < plecare) t = Dimineata(t);
            p.pornire = t;
            if (m_PeDrum != null && t > p.acum + 0.01f) p.popasuri.Add(0f);   // on the road the night is a camp
            float rest = p.oreMers, mers = 0f;
            while (rest > 0.0001f)
            {
                float panaSeara = Mathf.Floor(t / 24f) * 24f + popas - t;
                if (rest <= panaSeara + Calatoria.LaPoarta)
                {
                    t += rest;
                    mers += rest;
                    rest = 0f;
                }
                else
                {
                    t += panaSeara;
                    mers += panaSeara;
                    rest -= panaSeara;
                    Calatoria.Trage(p, ref mers, ref rest);   // on to the named stop just ahead
                    p.popasuri.Add(mers);
                    t = Dimineata(t) + 24f;
                }
            }
            p.sosire = t;
            if (prin != null) return p;   // shown, never walked: it has no kind and no events of its own
            p.fel = BarieraLa(spre) != null ? "pod" : OcolesteBariera(spre) != null ? "ocolis" : null;
            var g = p.fel != null ? ghid.Find(x => x.fel == p.fel) : null;
            if (g != null)
                for (int i = 0; i < g.zile.Count && i < g.evenimente.Count; i++) p.ghid.Add((g.zile[i], g.evenimente[i]));
            return p;
        }

        // the nodes along a way, by where they stand on it (one read from an older save has none yet)
        void PuneNodurile(Plan p)
        {
            if (p.noduri.Count > 0 || p.ore == null || p.ore.Count != p.puncte.Count) return;
            var toate = drumuri.SelectMany(d => new[] { d.de, d.spre }).Distinct().Select(id => (id, poz: PozNod(id))).ToList();
            for (int i = 1; i < p.puncte.Count; i++)
                foreach (var (id, poz) in toate)
                    if ((poz - p.puncte[i]).sqrMagnitude < 0.25f && !p.noduri.Exists(x => x.nod == id)) p.noduri.Add((id, p.ore[i]));
        }

        public static Vector2 PeCale(IReadOnlyList<Vector2> p, float parte)
        {
            float tot = Lungime(p), d = Mathf.Clamp01(parte) * tot;
            for (int i = 1; i < p.Count; i++)
            {
                float s = Vector2.Distance(p[i - 1], p[i]);
                if (d <= s || i == p.Count - 1) return Vector2.Lerp(p[i - 1], p[i], s <= 0f ? 1f : Mathf.Clamp01(d / s));
                d -= s;
            }
            return p.Count > 0 ? p[p.Count - 1] : Vector2.zero;
        }

        // ---------------------------------------------------------------- words

        /// <summary>A number with its noun, in Romanian: 1 oră, 3 ore, 20 de ore.</summary>
        public static string Cate(int n, string unu, string multe)
        {
            return $"{n} {Unitatea(n, unu, multe)}";
        }

        /// <summary>Only the word that goes with a number, for where the number is written apart, in another size:
        /// "zi", "zile", "de zile" (from 20 on, and at the round hundreds).</summary>
        public static string Unitatea(int n, string unu, string multe)
        {
            if (n == 1) return unu;
            int r = n % 100;
            return n > 0 && (r == 0 || r >= 20) ? "de " + multe : multe;
        }

        /// <summary>The rations something takes, on a price's plate: "−4 rații", and how many there are when they are too few
        /// ("−4 rații (ai 1)").</summary>
        public static string PretRatii(int cate) => $"−{Cate(cate, "rație", "rații")}{(cate > Grupul.Ratii ? $" (ai {Grupul.Ratii})" : "")}";

        // a camp where they stand: everybody's supper, and what the zimbrac takes
        static string PretTabara(string teren) => $"{PretRatii(Oameni + Animale.DinDesagi(teren))}|până în zori";

        public static string Durata(float ore)
        {
            int h = Mathf.Max(1, Mathf.RoundToInt(ore));
            int zile = h / 24;
            h %= 24;
            if (zile == 0) return Cate(h, "oră", "ore");
            return h == 0 ? Cate(zile, "zi", "zile") : $"{Cate(zile, "zi", "zile")} și {Cate(h, "oră", "ore")}";
        }

        /// <summary>A short way in words, to five minutes: "40 de minute", "o oră", "o oră și 20 de minute".</summary>
        public static string DurataScurta(float ore)
        {
            int min = Mathf.Max(5, Mathf.RoundToInt(ore * 60f / 5f) * 5), h = min / 60;
            min %= 60;
            string o = h == 1 ? "o\u00A0oră" : Cate(h, "oră", "ore");
            return h == 0 ? Cate(min, "minut", "minute") : min == 0 ? o : $"{o} și {Cate(min, "minut", "minute")}";
        }

        public static string Ora(float t)
        {
            float o = Mathf.Repeat(t, 24f);
            int m = Mathf.RoundToInt(o * 60f / 15f) * 15;
            return $"{(m / 60) % 24:00}:{m % 60:00}";
        }

        static string Ziua(float t, float acum)
        {
            int z = 1 + Mathf.FloorToInt(t / 24f), azi = 1 + Mathf.FloorToInt(acum / 24f);
            if (z == azi) return "azi";
            if (z == azi + 1) return "mâine";
            var d = Calendar.Data(z);
            return $"{d.ziSaptamana.ToLowerInvariant()}, {d.zi} {d.luna}";
        }

        static string Culoare(Color c) => ColorUtility.ToHtmlStringRGB(c);

        /// <summary>The short card under the mouse: how far a place is, or that the group is there.</summary>
        public string FisaScurta(TintaSat t)
        {
            var l = t != null ? Gaseste(t.loc) : null;
            return l != null ? FisaScurta(l) : null;
        }

        string FisaScurta(Loc l)
        {
            if (l == Aici)
            {
                if (BarieraLa(l) != null) return "Ești aici. Un clic: garnizoana.";
                return $"Ești aici. {(Gol(l) ? k_Gol + " " : "")}Un clic: {(string.IsNullOrEmpty(l.vedere) ? "tabăra" : "intri")}.";
            }
            var p = Planifica(l);
            if (p == null) return $"<color=#{Culoare(Stins)}><i>Nu e drum până acolo.</i></color>";
            // beyond the garrison's bridge: the two ways there, side by side (seen from its near side)
            var ocolita = BarieraLa(l) == null ? OcolesteBariera(l) : null;
            var prin = ocolita != null && !DeDincolo(ocolita) ? Planifica(l, ocolita) : null;
            if (prin != null)
                return $"Pe la pod: {Durata(prin.sosire - prin.pornire)}\nPe ocoliș: {Durata(p.sosire - p.pornire)}\n<size=85%>Un clic: cele două drumuri.</size>";
            string s = $"{Durata(p.sosire - p.pornire)} de drum";
            if (Animale.Calare) s += ", călare";
            else if (Animale.AreZimbrac && Animale.AreCal) s += ", pe jos";   // (more people than places in the saddles)
            if (p.Nopti > 0) s += $" · {Cate(p.Nopti, "noapte", "nopți").Replace(' ', '\u00A0')} în tabără";
            return s + "\n<size=85%>Un clic: drumul și rațiile.</size>";
        }

        // ---------------------------------------------------------------- the interface on the map

        void OnEnable()
        {
            if (m_Strat != null) m_Strat.gameObject.SetActive(true);
            if (m_Fise != null) m_Fise.gameObject.SetActive(true);
            m_Grup = Calatoria.Activa ? Calatoria.Poz : Aici != null ? Aici.poz : Vector2.zero;
            if (m_Indicator != null) PuneIndicatorul(m_Grup);
            SemnulMersului();   // (they may have got the animals since)
            // the journey taken up again before the garrison: its panel opens by itself, as at the arrival or the dawn saved there
            if (Reluata && !Calatoria.Activa) s_NoapteaLa ??= BarieraLa(Aici)?.nod;
            Reluata = false;
            Calatoria.Drumuri.Clear();
            foreach (var d in deAproape) Calatoria.Drumuri[d.teren] = d.scena;
            Calatoria.Lupte.Clear();
            foreach (var d in lupte) Calatoria.Lupte[d.teren] = d.scena;
            Calatoria.Evenimente.Clear();
            Calatoria.Evenimente.AddRange(evenimente);
            Calatoria.Sfaturi.Clear();
            Calatoria.Sfaturi.AddRange(sfaturi);
            Calatoria.Sansa = sansa;
            Calatoria.LocuriDePopas.Clear();
            Calatoria.LocuriDePopas.AddRange(popasuriCuNume);
            Calatoria.TaberaPadure = taberaPadure;
            Calatoria.TaberaPadureStinsa = taberaPadureStinsa;
            Calatoria.TaberaCamp = taberaCamp;
            Calatoria.TaberaCampStinsa = taberaCampStinsa;
            Calatoria.TaberaSunet = taberaSunet;
            Calatoria.TaberaPadurePloaie = taberaPadurePloaie;
            Calatoria.TaberaCampPloaie = taberaCampPloaie;
            Calatoria.TaberaCampFlacara = taberaCampFlacara;
            Calatoria.TaberaCampTrepied = taberaCampTrepied;
            Calatoria.TaberaUmbra = taberaUmbra;
            Calatoria.TaberaPloaie = taberaPloaie;
            Calatoria.OameniTabara.Clear();
            Calatoria.OameniTabara.AddRange(taberaOameni);
            Calatoria.IconiteTabara.Clear();
            foreach (var s in taberaIconite) if (s != null) Calatoria.IconiteTabara[s.name] = s;
            Calatoria.ScenaHartii = gameObject.scene.name;
            // a way read from a save leads to a copy of its place: to the map's own again
            if (Calatoria.Activa)
            {
                Calatoria.Plan.spre = Gaseste(Calatoria.Plan.spre.id) ?? Calatoria.Plan.spre;
                PuneNodurile(Calatoria.Plan);
            }
            // back from the road seen up close, or a journey taken up again on the way: the walk goes on
            if (Calatoria.Activa && !Merge) StartCoroutine(Mergi());
            else if (s_NoapteaLa != null) StartCoroutine(DimineataLaPod());            // back from the night's wolves at the bridge
            else if (Calatoria.Rezultat != null || Salvare.SACerut) StartCoroutine(SpuneRezultatul());   // back from the bridge's fight: won, its news; beaten or gone back, only the save it asked for
            else if (Animale.Calare && !Povestea.Are(Animale.SemnVeste)) StartCoroutine(VesteCalare());
        }

        // the first map opened with both animals: they ride from now on (told once)
        IEnumerator VesteCalare()
        {
            yield return null;
            while (!Construieste() || InterfataSat.FereastraDeschisa || PanouMic.Deschis != null) yield return null;
            Povestea.Pune(Animale.SemnVeste);
            SatNavigare.Instanta.interfata?.Veste("Călare", Animale.Veste);
        }

        // the barrier the group camped at tonight (its node): the wolves' fight is another scene, and the camp's own end
        // is lost with this one; whoever comes back at dawn finds the garrison's panel open all the same
        [Uitat("of the night under way: nothing is saved in one")] static string s_NoapteaLa;

        /// <summary>The journey has just been read from the disk ("Continuă"), and the map has not been open since.</summary>
        [Uitat("of the reading itself")] public static bool Reluata;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaNoaptea()
        {
            s_NoapteaLa = null;
            Reluata = false;
        }

        IEnumerator DimineataLaPod()
        {
            yield return SpuneRezultatul();   // (the scene's time takes the hour handed over first, too)
            yield return DupaNoapte();
        }

        // dawn at the bridge: whatever waits to be read or picked first (the news, "N-ai loc pentru…"), then the garrison
        IEnumerator DupaNoapte()
        {
            var b = bariere.Find(x => x.nod == s_NoapteaLa);
            s_NoapteaLa = null;
            yield return new WaitForSeconds(0.4f);
            while (InterfataSat.FereastraDeschisa || PanouMic.Deschis != null) yield return null;
            if (b != null && !b.Deschisa && !Calatoria.Activa && BarieraLa(Aici) == b) yield return LaBariera(b);
        }

        IEnumerator SpuneRezultatul()
        {
            yield return null;
            while (!Construieste()) yield return null;
            SpuneRezultatulAcum();
        }

        // how the fight ended: news that stays until it is read (Act 1's small panel), not a card gone in two seconds; on a
        // way read from a save, where the group is (the walk waits for the player, who has only just sat down)
        void SpuneRezultatulAcum()
        {
            Salvare.DacaSACerut();   // the dawn after a fight, the bridge free: with the news still to be read
            var ui = SatNavigare.Instanta.interfata;
            if (Calatoria.Rezultat != null) ui?.Veste("După luptă", Calatoria.Rezultat);
            else if (Calatoria.Reluat && Calatoria.Activa)
            {
                float ramase = Calatoria.Plan.sosire - (Momentul != null ? Momentul.OraTotala : 0f);
                ui?.Veste("Pe drum", $"Am strâns tabăra. Până la {Calatoria.Plan.spre.FaraArticol} mai avem {(ramase < 1.75f ? DurataScurta(ramase) : Durata(ramase))} de drum.");
            }
            Calatoria.Rezultat = null;
            Calatoria.Reluat = false;
        }

        void OnDisable()
        {
            Merge = false;   // the walk (if any) stops with the view; Calatoria keeps where it is
            m_Oprit = false;
            ScoateLoculPeDrum();
            // an event's panel left open goes with the view: the walk that read its choice stops here, so nobody would
            // close it any more (at the garrison's bridge, a click on the bridge opens it again)
            if (m_Fise != null)
            {
                foreach (var pan in m_Fise.GetComponentsInChildren<PanouEveniment>(true)) Destroy(pan.gameObject);
                foreach (var pag in m_Fise.GetComponentsInChildren<PaginaDrumului>(true)) Destroy(pag.gameObject);
            }
            if (m_Strat != null) m_Strat.gameObject.SetActive(false);
            if (m_Fise != null) m_Fise.gameObject.SetActive(false);
            InchideCardul();
        }

        bool Construieste()
        {
            if (m_Strat != null) return true;
            var ui = SatNavigare.Instanta != null ? SatNavigare.Instanta.interfata : null;
            if (ui == null || ui.Panza == null || ui.tema == null) return false;
            m_Tema = ui.tema;
            m_Panza = ui.Panza;
            m_Forme = new Forme();

            // the layer that sits on the picture: under the rest of the interface, its units the picture's pixels
            m_Strat = Ui.Nou("Harta sectorului", m_Panza);
            m_Strat.SetSiblingIndex(0);
            m_Strat.anchorMin = m_Strat.anchorMax = new Vector2(0.5f, 0.5f);
            m_Strat.pivot = new Vector2(0f, 1f);
            m_Strat.sizeDelta = new Vector2(1920f, 1080f);

            CreeazaTinta();

            // the marker: Vale's face in the bronze frame, a little above the ground, and how the group goes beside it
            m_Indicator = Ui.Nou("Indicator", m_Strat);
            Ui.Pune(m_Indicator, Vector2.up, new Vector2(0.5f, 0f), new Vector2(60f, 90f), Vector2.zero);
            var umbra = Ui.Imagine("Umbra", m_Indicator, m_Forme.disc, new Color(0f, 0f, 0f, 0.45f));
            umbra.raycastTarget = false;
            Ui.Pune(umbra.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(34f, 11f), Vector2.zero);
            var coada = Ui.Imagine("Coada", m_Indicator, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament);
            coada.preserveAspect = true;
            coada.raycastTarget = false;
            Ui.Pune(coada.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(22f, 26f), new Vector2(0f, 4f));
            var m = Medalion.Creeaza(m_Indicator, m_Tema, m_Forme, 60f, false, false);
            var mr = (RectTransform)m.transform;
            Ui.Pune(mr, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(60f, 60f), new Vector2(0f, 30f));
            var vale = Grupul.Membri.Count > 0 ? Grupul.Membri[0] : null;
            m.ArataMembru(vale);
            m.CuCerulDeAfara();
            var calare = Ui.Imagine("Calare", m_Indicator, m_Forme.disc, new Color(0.09f, 0.1f, 0.16f, 0.95f));
            calare.raycastTarget = false;
            Ui.Pune(calare.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(30f, 30f), new Vector2(36f, 36f));
            var inel = Ui.Imagine("Inel", calare.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, Auriu);
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform, -2f, -2f);
            m_Calare = Ui.Imagine("Iconita", calare.rectTransform, m_Tema.iconPeJos);
            m_Calare.preserveAspect = true;
            m_Calare.raycastTarget = false;
            Ui.Umple(m_Calare.rectTransform, 4f, 4f);
            SemnulMersului();
            var lm = LaMouse.Buton(m.gameObject, 1.08f);
            lm.intra += () => ui.Fisa("Grupul", (Merge
                ? $"Pe drum, {(Animale.Calare ? "călare" : "pe jos")}.{(Calatoria.ScenaDrumului != null ? " Un clic: drumul văzut de aproape." : "")}"
                : $"Aici: {Aici?.nume}. {(Animale.Calare ? "Călare" : "Pe jos")}.") + ZileLibere());
            lm.iese += () => ui.Fisa(null, null);
            lm.clic += DeAproape;
            lm.poate = () => Calatoria.Activa && !Calatoria.LaTabara && Calatoria.ScenaDrumului != null;   // (the fingertip: only while they walk)

            // the cards and the group's lines: over the rest of the interface
            m_Fise = Ui.Nou("Fisele sectorului", m_Panza);
            Ui.Umple(m_Fise);
            CardGol();
            CreeazaNumele();
            CreeazaBanda();
            // (two seconds are five hours of walking here: what the group has to say of a fight just over would find the next place too near, and
            // be lost. After the Scorburar's it always was: the castle comes seven hours on)
            m_Replici = ReplicileGrupului.Creeaza(m_Fise, m_Tema, m_Forme, new Vector2(36f, BandaDrumului.Jos + BandaDrumului.Inalt + 10f), 0.3f);
            PuneIndicatorul(m_Grup);
            m_Strat.gameObject.SetActive(isActiveAndEnabled);
            m_Fise.gameObject.SetActive(isActiveAndEnabled);
            return true;
        }

        // how the group goes, on the small disc beside Vale's face: the boot, or the zimbrac's head, larger (it is the darker one)
        void SemnulMersului()
        {
            if (m_Calare == null) return;
            m_Calare.sprite = Animale.SemnMers(m_Tema);
            ((RectTransform)m_Calare.rectTransform.parent).sizeDelta = Vector2.one * (Animale.Calare ? 40f : 30f);
        }

        // the picture's pixels on the canvas: the camera shows the whole picture
        void LateUpdate()
        {
            if (!Construieste()) return;
            var cam = SatNavigare.Instanta.cam;
            if (cam == null) return;
            var a = cam.WorldToScreenPoint(new Vector3(-9.6f, 5.4f, 0f));
            var b = cam.WorldToScreenPoint(new Vector3(9.6f, -5.4f, 0f));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Panza, a, null, out var la);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Panza, b, null, out var lb);
            float k = (lb.x - la.x) / 1920f;
            m_Strat.anchoredPosition = la;
            m_Strat.localScale = new Vector3(k, k, 1f);

            AprindeNumele();
            TintaLaZi();
            FoaiaLaZi();
            FisaSemnului();
        }

        void PuneIndicatorul(Vector2 px)
        {
            m_Grup = px;
            if (m_Indicator == null) return;
            float sus = InMers ? Mathf.Abs(Mathf.Sin(Time.time * 7f)) * 3f : 0f;
            m_Indicator.anchoredPosition = new Vector2(px.x, -px.y + sus);
            m_Indicator.SetAsLastSibling();
        }

        /// <summary>The place under the mouse (null = none): its name brightens.</summary>
        public void Sub(TintaSat t) => m_Sub = t != null ? t.loc : null;

        // ---------------------------------------------------------------- the walk

        void Porneste() => PornesteLa(m_CardLoc);

        // sets out to a place from its card (or from the row of a way that goes there first: the garrison's bridge)
        void PornesteLa(Loc l)
        {
            if (InMers || l == null || LipsesteCineva()) return;
            FoaiaDinNou(true);
            var p = Planifica(l);   // anew: the hour may have moved since the card opened
            if (p == null) return;
            var ui = SatNavigare.Instanta.interfata;
            // a place where there is nothing to do yet: said before the first step too, in the same question
            string gol = Gol(l) ? $"La {l.FaraArticol} încă nu e nimic de făcut, iar drumul ia {Durata(p.sosire - p.pornire)}. " : "";
            if (gol != "" && p.Ratii <= Grupul.Ratii && ui != null)
            {
                PanouMic.Arata(ui.Panza, m_Tema.font, "Un drum degeaba?", gol + "Plecăm totuși?", true, ("(Plecăm.)", () => PleacaDeLaCard(l)), ("(Rămânem.)", null));
                return;
            }
            if (p.Ratii > Grupul.Ratii && ui != null)
            {
                // too few rations for the nights ahead: asked once, before the first step (the card stays under it)
                int oameni = Grupul.LaDrum, nopti = 0, raman = Grupul.Ratii;
                while (nopti < p.Nopti && (raman -= oameni + Animale.DinDesagi(p.TerenLaPopas(nopti))) >= 0) nopti++;
                string cat = Grupul.Ratii == 0 ? "N-avem nicio rație" : $"Avem {Cate(Grupul.Ratii, "rație", "rații")}";
                string ajung = nopti > 0 ? $" Ale noastre ajung pentru {(nopti == 1 ? "o noapte" : Cate(nopti, "noapte", "nopți"))}." : "";
                string cine = Cate(oameni, "om", "oameni") + (p.RatiiDamb() > 0 ? $" și {Animale.Zimbrac}, prin pădure" : "");
                int ies = Ratia.CateSePot;
                if (ies > 0)
                {
                    // there is food in the backpack for some more: made here, on the spot, then counted again
                    PanouMic.Arata(ui.Panza, m_Tema.font, "Rațiile nu ajung",
                        $"{gol}{cat}, iar până {(gol != "" ? "acolo" : "la " + l.FaraArticol)} ne trebuie {p.Ratii}: {Cate(p.Nopti, "noapte", "nopți")}, {cine}. Din merindele din rucsac mai {(ies == 1 ? "iese una" : $"ies {ies}")}.",
                        true, ("(Facem rațiile.)", () => { Ratia.FaToate(); PornesteLa(l); }), ("(Plecăm așa.)", () => PleacaDeLaCard(l)), ("(Mai strângem.)", null));
                    return;
                }
                PanouMic.Arata(ui.Panza, m_Tema.font, "Rațiile nu ajung",
                    $"{gol}{cat}, iar până {(gol != "" ? "acolo" : "la " + l.FaraArticol)} ne trebuie {p.Ratii}: {Cate(p.Nopti, "noapte", "nopți")}, {cine}.{ajung} Cine se culcă flămând pierde viață și nu se odihnește. Plecăm așa?",
                    true, ("(Plecăm.)", () => PleacaDeLaCard(l)), ("(Mai strângem.)", null));
                return;
            }
            PleacaDeLaCard(l);
        }

        // from Baum he doesn't set out without Elian and Finn, who go with him for sure: he thinks of the one he hasn't
        // asked yet, and where to find him (Surse/Baum/dialoguri.txt), and stays; the card stays under his thought
        bool LipsesteCineva()
        {
            if (Aici?.id != start) return false;
            bool elian = Grupul.InGrup("Fratele Elian"), finn = Grupul.InGrup("Finn");
            return !(elian && finn) && PovesteaSat.DeschideRamura(elian ? "nu_plec_fara_finn" : finn ? "nu_plec_fara_elian" : "nu_plec_singur");
        }

        void PleacaDeLaCard(Loc l)
        {
            var p = InMers || !isActiveAndEnabled ? null : Planifica(l);
            if (p == null) return;
            m_Card.gameObject.SetActive(false);
            Ferestre.Inchide(m_Card);
            m_Voal.gameObject.SetActive(false);
            if (m_Oprit) AltDrum(p);
            else StartCoroutine(Pleaca(p));
        }

        /// <summary>
        /// Dusk, with the end of the way near (at most TreburiTabara.MarsOre; decided by the author, 23 December 2026: the
        /// player chooses): the camp here, or the march after dark, each with its hour of arrival and its price. Chosen
        /// the march, there is no camp any more on this way; otherwise the camp comes as always. With the end further
        /// off, nothing is asked. The same on the map and on the road seen up close.
        /// </summary>
        public static IEnumerator SeLasaSeara(InterfataSat ui)
        {
            var mz = Momentul;
            float acum = mz != null ? mz.OraTotalaTinta : 0f, rest = mz != null ? Calatoria.OrePanaLaTinta(acum) : 0f;
            if (rest <= 0f || ui == null || ui.Panza == null) yield break;
            string nume = Calatoria.Plan.spre.FaraArticol, durata = DurataScurta(rest);
            int oameni = Grupul.Membri.Count, damb = Mathf.Min(Animale.DinDesagi(Calatoria.TerenulTaberei), Grupul.Ratii), satui = TreburiTabara.Satui(oameni, Grupul.Ratii - damb, false);
            const string rosu = "#8E1B10";
            string cina = (satui == oameni ? $"cina: −{Cate(oameni + damb, "rație", "rații")} (avem {Grupul.Ratii})"
                : $"<color={rosu}>{(Grupul.Ratii == 0 ? "n-avem nicio rație" : $"avem {Grupul.Ratii} din {Cate(oameni + damb, "rație", "rații")}")}</color>") + (damb > 0 ? $"\nuna e a lui {Animale.Zimbrac}" : "");
            bool ales = false, mars = false;
            PanouMic.DouaCai(ui.Panza, ui.tema.font, "Se lasă seara", $"E ora {Ora(acum)}. Până la {nume} mai avem {durata} de mers.",
                ($"{cina}\nnoaptea în tabără\najungem mâine, pe la {Ora(Calatoria.Zori(acum) + rest)}{(satui < oameni ? $"\n<color={rosu}>{(oameni - satui == 1 ? "unul se culcă flămând" : satui == 0 ? "toți ne culcăm flămânzi" : $"{oameni - satui} se culcă flămânzi")}</color>" : "")}", "(Facem tabără aici.)", () => ales = true),
                ($"mergem pe întuneric\najungem azi, pe la {Ora(acum + rest)}\n<color={rosu}>mâine suntem toți obosiți\n(−{TreburiTabara.ObositPrecizie} precizie)</color>", $"(Mergem până la {nume}.)", () => ales = mars = true));
            // in the open, under a clear sky, the sun goes down behind it
            if (PanouMic.Deschis != null && VremeaDrumului.Acum == VremeaDrumului.Senin && (Calatoria.Teren == "lanuri" || Calatoria.Teren == "campie"))
                PanouMic.Deschis.CuPictura(Resources.Load<Sprite>("Evenimente/mari/apus"));
            while (!ales) yield return null;
            if (mars) Calatoria.MergiNoaptea(acum);
        }

        /// <summary>Sets out towards a place at once (tests).</summary>
        public bool PornesteSpre(string id)
        {
            var p = Planifica(Gaseste(id));
            if (p == null || Merge || !isActiveAndEnabled) return false;
            InchideCardul();
            StartCoroutine(Pleaca(p));
            return true;
        }

        IEnumerator Pleaca(Plan p)
        {
            Salvare.Acum("setting out");   // what was made ready for the way is kept, up to its first camp
            Merge = true;
            Pasul.Liber();
            ArataCalea(p, true);
            SatNavigare.Instanta.ambianta?.Pasi(false);
            var mz = Momentul;
            while (mz != null && mz.OraSeMisca) yield return null;   // the hours of a sleep still passing
            // at night, they wait at the place for the dawn
            if (mz != null && p.pornire > mz.OraTotala + 0.01f)
            {
                mz.AvanseazaOra(p.pornire - mz.OraTotala, 1.6f);
                while (mz.OraSeMisca) yield return null;
            }
            if (Aici != null && !string.IsNullOrEmpty(Aici.vedere)) GrupulPeDrum.Pleaca(Aici.id);
            if (CerCuvantul(p))
                while (PovesteaSat.Deschisa) yield return null;
            JurnalulDrumului.Scrie($"Am pornit de la {Aici?.FaraArticol} spre {p.spre.FaraArticol}{(Animale.Calare ? ", călare" : "")}.");
            if (Aici != null) Etapa.Pleaca(Aici.id, Aici.FaraArticol, mz != null ? mz.OraTotala : p.pornire);
            Calatoria.Porneste(p);
            yield return Mergi();
        }

        // before the first way with a night on it, wherever they set out from, each of them asks for one thing
        static bool CerCuvantul(Plan p) => p.Nopti > 0 && GrupulPeDrum.DeIntrebat && PovesteaSat.DeschideRamura("fag_plecare");

        IEnumerator Mergi()
        {
            Merge = true;
            yield return null;   // the scene's time takes the hour handed over first
            while (!Construieste()) yield return null;
            var p = Calatoria.Plan;
            var mz = Momentul;
            if (mz != null) Calatoria.Reprogrameaza(mz.OraTotala);
            ArataCalea(p, true);
            SpuneRezultatulAcum();   // back from a fight on the road: the walk waits until it is read
            FaCererea();
            float oreDeVorba = 0f;   // walked while two of them talk
            while (!Calatoria.Ajuns || m_Replici.InSchimb)   // (the last word of a talk, then the arrival)
            {
                if (!MergeAcum())
                {
                    yield return null;   // held by the player, or the book or the inventory open: the walk waits
                    continue;
                }
                if (Calatoria.LaTabara && !m_Replici.InSchimb)   // (the last word, then the camp)
                {
                    // little left to go: the camp, or on through the dark
                    yield return SeLasaSeara(SatNavigare.Instanta.interfata);
                    if (!Calatoria.LaTabara)
                    {
                        ArataCalea(p, true);
                        continue;
                    }
                    // dusk: the night's camp (the fire, the supper, the wounds, the stories), then the night passes
                    m_Replici.Taci();
                    yield return Oprirea.PanaSeara();
                    var tab = TaberaNoptii.Arata(SatNavigare.Instanta.interfata, 1);
                    while (!tab.Gata) yield return null;
                    if (mz != null && !tab.EDimineata)
                    {
                        mz.AvanseazaOra(Calatoria.Zori(mz.OraTotala) - mz.OraTotala, secundeNoapte);
                        while (mz.OraSeMisca) yield return null;
                    }
                    yield return tab.Iesi();
                    Salvare.Acum("a camp's morning");
                    continue;
                }
                // (an hour is less than a second here: while two of them talk they go four times slower, to be read. PROVISIONAL)
                float d = Calatoria.Mergi(Time.deltaTime * (m_Replici.InSchimb ? 0.25f : Pasul.Viteza) / Mathf.Max(0.05f, secundePeOra));
                if (mz != null) mz.PuneOraTotala(mz.OraTotala + d);
                PuneIndicatorul(Calatoria.Poz);
                StingeTrecute(p, Calatoria.Parte);
                m_Replici.Merge(Time.deltaTime);
                oreDeVorba += d;
                if (m_Replici.InSchimb)
                {
                    yield return null;   // nothing comes over a talk; its hours count when it is over
                    continue;
                }
                // something happens on the road: the walk waits for it
                var ev = mz != null ? Calatoria.Poate(oreDeVorba, mz.Ziua) : null;
                oreDeVorba = 0f;
                if (ev != null)
                {
                    var pan = PanouEveniment.Arata(m_Fise, m_Tema, ev);
                    while (!pan.Gata) yield return null;
                    Destroy(pan.gameObject);
                    if (pan.Lupta != null && Calatoria.Lupta(pan.Lupta, gameObject.scene.name)) yield break;
                    if (pan.Ore > 0f && mz != null)
                    {
                        mz.AvanseazaOra(pan.Ore, 1.2f);
                        while (mz.OraSeMisca) yield return null;
                        Calatoria.Reprogrameaza(mz.OraTotala);
                        ArataCalea(p, true);
                    }
                }
                yield return null;
            }
            yield return Sosire(p);
        }

        /// <summary>
        /// The group gets there. The one place where a walk ends, whether it was watched on the map or on the road
        /// seen up close (which comes back to the map for it, the walk still under way: seen from there, the arrival
        /// used to be only "Am ajuns.", the book's step stayed unticked and Roderick and Bram stayed in the group).
        /// The story knows where the group has been (the missions); who came only this far goes home, and what the
        /// player gave him to wear is back in the backpack; the faces at the top follow the group by themselves
        /// (BaraGrupului); a closed barrier opens its panel; and the news stays on the screen until it is read: the
        /// stage's page after a way with a night in the camp or a fight (HartaSectorului.Sosire.cs), Act 1's small panel
        /// when only someone leaves the group. A short walk with nothing to tell (an hour to the big tree) keeps the card
        /// at the mouse (PROVISIONAL, proposed by Claude).
        /// </summary>
        IEnumerator Sosire(Plan p)
        {
            while (InterfataSat.FereastraDeschisa) yield return null;   // (a fight's result still unread: one piece of news at a time)
            // what there is to see at the place, when its last hours were walked in the dark (else it came on the road)
            var loc = Calatoria.LaLoc(p.spre.nod);
            if (loc != null)
            {
                var pan = PanouEveniment.Arata(m_Fise, m_Tema, loc);
                while (!pan.Gata) yield return null;
                Destroy(pan.gameObject);
                if (pan.Ore > 0f && Momentul != null)
                {
                    Momentul.AvanseazaOra(pan.Ore, 1.2f);
                    while (Momentul.OraSeMisca) yield return null;
                }
            }
            // another village: the stage ends here. Those Vale gave his word to say now what became of it, while they are all still
            // together, and what the road may give each one's trust is counted anew from here
            bool capat = !string.IsNullOrEmpty(p.spre.vedere) && GrupulPeDrum.CapatDeEtapa(p.spre.id);
            string ocolit = capat ? Ocolit(p.spre) : null;
            var sfarsit = capat ? new GrupulPeDrum.Sfarsit() : null;
            if (capat && sfarsit.DeRaspuns && PovesteaSat.DeschideRamura("fag_sosire"))
                while (PovesteaSat.Deschisa) yield return null;
            float ore = (Momentul != null ? Momentul.OraTotala : p.sosire) - p.pornire;   // on the road, the nights and what was lost with them
            bool cuNopti = p.Nopti > 0;   // (the stops slept at: those still to come are counted anew at each step, and none is left)
            Calatoria.Termina();
            Pasul.Liber();
            TitluDrum.Ascunde(SatNavigare.Instanta.interfata);
            SatNavigare.Instanta.interfata?.Vedere(GetComponent<VedereSat>());
            PuneIndicatorul(p.spre.poz);
            Merge = false;
            ArataCalea(null, false);
            Povestea.Pune("ajuns_" + p.spre.id);
            var grup = new List<(Etapa.Fel fel, string text)>();
            if (capat)
            {
                grup = sfarsit.Randuri(ocolit);
                Grupul.EtapaNoua();
                string cuvantul = sfarsit.InJurnal();
                if (cuvantul != null) JurnalulDrumului.Scrie(cuvantul);
            }
            var plecati = Grupul.LaSosire(p.spre.id);   // Roderick and Bram, at the hamlet
            var bar = BarieraLa(p.spre);
            // (at a barrier still held the stage goes on)
            var fila = bar == null ? Etapa.LaSosire(p.spre.id, p.spre.FaraArticol, !string.IsNullOrEmpty(p.spre.vedere), p.pornire + ore) : null;
            var randuri = new List<string> { cuNopti ? $"Am ajuns după {Durata(ore)} de drum." : "Am ajuns." };
            if (fila == null) randuri.AddRange(grup.Select(r => r.text));
            if (plecati.Count > 0)
            {
                bool unul = plecati.Count == 1;
                string cine = JurnalulDrumului.InVorbeleLui(unul ? plecati[0] : string.Join(", ", plecati.Take(plecati.Count - 1)) + " și " + plecati[plecati.Count - 1]);
                // (once the garrison has fallen, no orcs are left to come from the bridge)
                string deCe = bariere.Exists(b => !b.Deschisa) ? "să-l apere dacă vin orcii de la pod" : "să apere satul";
                randuri.Add($"{cine} {(unul ? "se întoarce" : "se întorc")} acum la Baum, {deCe}.");
                var lasate = plecati.SelectMany(cineva => Echipamentul.CeALasat(cineva)).Select(x => x.nume).ToList();
                if (lasate.Count > 0) randuri.Add($"Ne lasă în rucsac ce {(unul ? "i-am" : "le-am")} dat să poarte: {string.Join(", ", lasate)}.");
                JurnalulDrumului.Scrie($"{cine} {(unul ? "s-a întors" : "s-au întors")} la Baum."
                                       + (lasate.Count > 0 ? $" {(unul ? "Ne-a lăsat" : "Ne-au lăsat")}: {string.Join(", ", lasate)}." : ""));
            }
            Salvare.Acum("arrived");
            if (fila != null)
            {
                // (what the answers brought is on the page: the talk's green rows would rise over it)
                var verzi = SatNavigare.Instanta.interfata.Panza.Find("Primite");
                if (verzi != null) Destroy(verzi.gameObject);
                yield return Pagina(p, fila, randuri.Skip(1), grup);   // the book's page says it all (HartaSectorului.Sosire.cs)
                yield break;
            }
            if (bar == null && !string.IsNullOrEmpty(p.spre.vedere)) randuri.Add("Un clic pe loc: intri.");
            var ui = SatNavigare.Instanta.interfata;
            if (plecati.Count > 0 || (bar == null && cuNopti))
            {
                ui?.Veste(p.spre.nume, string.Join("\n", randuri));
                if (bar != null)
                    while (PanouMic.Deschis != null) yield return null;
            }
            else if (bar == null) ui?.Mesaj(p.spre.nume, string.Join(" ", randuri));
            // at a closed barrier its own panel is the news (the garrison)
            if (bar != null) yield return LaBariera(bar);
        }

        // a village reached round a barrier still held: that way was the counsel of some of them. Who was not followed on this
        // stage yet is followed now, not when they set out: on the road itself there is more to ask him
        string Ocolit(Loc sat)
        {
            var b = bariere.Find(x => x.ocolis == sat.id && !x.Deschisa);
            var cine = b != null ? GrupulPeDrum.AscultaSfatul("bariera_" + b.nod, 2) : new List<string>();
            return cine.Count == 0 ? null : $"{TreburiTabara.Nume(Grupul.Membri.Where(m => cine.Contains(m.fisa.nume)))} {(cine.Count == 1 ? "a" : "au")} vrut ocolișul.";
        }

        const string k_Ocolis = "ocolis", k_TabaraLaPod = "tabara";

        /// <summary>At the garrison's bridge (decided by the author): attack, turn back for the detour, or camp here for a
        /// night (the wounds tended, then another try). No toll (chosen by the author, 23 December 2026). The panel stays
        /// until one of them is chosen; a click on the bridge opens it again. What it says, and whom one fights, go by what is
        /// there now: the barrier standing or fallen, the day or the night, how many of ours have come.</summary>
        IEnumerator LaBariera(Bariera b)
        {
            if (PanouEveniment.Deschis) yield break;
            var ai = Grupul.Membri.Where(m => m.Viu).ToList();
            string aparatorii = Inamicii.CuVeterani(b.lupta, b.veterani, ai.Count);
            bool rupta = Povestea.Are(TextePod.SemnBariera) && Inamicii.FaraPrimulVal(aparatorii) != "";
            if (rupta) aparatorii = Inamicii.FaraPrimulVal(aparatorii);
            bool noaptea = Momentul != null && TextePod.Noapte(Momentul.OraTotala);
            var e = new Calatoria.Eveniment
            {
                id = "bariera_" + b.nod, titlu = b.titlu, imagine = rupta ? TextePod.ImagineRupta : null,
                text = TextePod.Panoul(b.text, rupta, noaptea, TreburiTabara.Nume(ai.Where(m => m.viata * 2 <= m.ViataMax)), TreburiTabara.Nume(ai.Where(m => m.obosit)),
                                       TreburiTabara.Nume(ai.Where(m => m.noptiRanaGrea > 0))),
            };
            e.optiuni.Add(new Calatoria.Optiune
            {
                text = TextePod.Ataca(rupta, noaptea), efecte = "lupta=" + aparatorii,
                urmare = TextePod.Urmarea(rupta, noaptea, Grupul.InGrup("Roderick")),
            });
            // what the other two cost, from here: the whole detour, and a night's supper
            var ocol = Gaseste(b.ocolis) is Loc dincolo ? Planifica(dincolo) : null;
            e.optiuni.Add(new Calatoria.Optiune { text = "(Plecăm pe ocoliș.)", efecte = k_Ocolis, pret = ocol != null ? $"{Cate(ocol.Nopti, "noapte", "nopți")}|{PretRatii(ocol.Ratii)}" : null });
            e.optiuni.Add(new Calatoria.Optiune { text = "(Facem tabără aici.)", efecte = k_TabaraLaPod, pret = PretTabara(b.teren) });
            var pan = PanouEveniment.Arata(m_Fise, m_Tema, e);
            while (!pan.Gata) yield return null;
            var ales = pan.Aleasa;
            string lupta = pan.Lupta;
            Destroy(pan.gameObject);
            if (lupta != null)
            {
                var fundal = GetComponentInChildren<ZiNoapte>();
                if (fundal != null)
                {
                    Calatoria.HartaZi = fundal.zi != null ? fundal.zi.sprite : null;
                    Calatoria.HartaNoapte = fundal.noapte != null ? fundal.noapte.sprite : null;
                }
                Calatoria.ScenaHartii = gameObject.scene.name;
                // what a defeat costs, and the loot: UrmariLupta (PROVISIONAL); beaten, the group wakes on its own bank at dawn
                Calatoria.Lupta(lupta, gameObject.scene.name, b.teren, b.liber, TextePod.Victorie, null, "garnizoana de la pod", Prada.Palisada,
                    new Calatoria.LaPod { noaptea = noaptea, rupta = rupta });
                yield break;
            }
            if (ales != null && ales.efecte == k_TabaraLaPod)
            {
                yield return TabaraLaPod(b);
                yield break;
            }
            if (ales != null && ales.efecte == k_Ocolis)
            {
                // the detour starts further back: the card of the way back there (Baum), else the place beyond with its ways
                var tinta = Gaseste(b.ocolis);
                var inapoi = Intoarcere(b);
                if (inapoi != null) ArataCardul(inapoi, tinta != null ? NotaIntoarcerii(tinta) : null);
                else if (tinta != null) ArataCardul(tinta);
            }
        }

        // a night at the bridge, on the near bank: they wait for the evening, then the camp as on the way (the supper, the
        // chores, perhaps the wolves), and at dawn the garrison is still there
        IEnumerator TabaraLaPod(Bariera b)
        {
            var mz = Momentul;
            if (mz == null) yield break;
            Merge = true;   // the map takes no clicks
            float ora = Mathf.Repeat(mz.OraTotala, 24f);
            if (ora >= plecare && ora < popas)
            {
                mz.AvanseazaOra(popas - ora, 1.6f);
                while (mz.OraSeMisca) yield return null;
            }
            s_NoapteaLa = b.nod;
            var tab = TaberaNoptii.Arata(SatNavigare.Instanta.interfata, 1, b.teren);
            while (!tab.Gata) yield return null;
            if (!tab.EDimineata) mz.AvanseazaOra(Calatoria.ZoriDupa(mz.OraTotala) - mz.OraTotala, secundeNoapte);
            while (mz.OraSeMisca) yield return null;
            yield return tab.Iesi();
            Merge = false;
            Salvare.Acum("a camp's morning");
            yield return DupaNoapte();
        }

        /// <summary>A click on the marker while the group walks: the road seen up close (decided by the author).</summary>
        public void DeAproape()
        {
            // (not with an event's panel open: the scene would change under it and the event be lost unanswered)
            if (!Calatoria.Activa || Calatoria.LaTabara || PanouEveniment.Deschis) return;
            var scena = Calatoria.ScenaDrumului;
            if (scena == null) return;
            var fundal = GetComponentInChildren<ZiNoapte>();
            if (fundal != null)
            {
                Calatoria.HartaZi = fundal.zi != null ? fundal.zi.sprite : null;
                Calatoria.HartaNoapte = fundal.noapte != null ? fundal.noapte.sprite : null;
            }
            Calatoria.ScenaHartii = gameObject.scene.name;
            StopAllCoroutines();
            Merge = false;
            Calatoria.Incarca(scena);
        }

        // a few words rising over the marker (the rations eaten at the camp), as the rewards of Act 1
        void Pluteste(string text, Color c)
        {
            var t = Ui.Text("Pluteste", m_Strat, text, 24f, c, TextAlignmentOptions.Center, m_Tema.FontTitlu);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.25f;
            t.outlineColor = new Color32(15, 8, 5, 255);
            Ui.Pune(t.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(300f, 34f), new Vector2(m_Grup.x, -m_Grup.y + 96f));
            StartCoroutine(Urca(t));
        }

        IEnumerator Urca(TextMeshProUGUI t)
        {
            var start = t.rectTransform.anchoredPosition;
            for (float s = 0f; s < 1f; s += Time.deltaTime / 2.2f)
            {
                t.rectTransform.anchoredPosition = start + new Vector2(0f, 50f * s);
                var c = t.color;
                c.a = s < 0.7f ? 1f : 1f - (s - 0.7f) / 0.3f;
                t.color = c;
                yield return null;
            }
            Destroy(t.gameObject);
        }

    }
}
