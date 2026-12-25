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
    public class HartaSectorului : MonoBehaviour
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
        }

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
        }

        /// <summary>The way last looked at on the map (a place's card): its name and its nights in the camp; with two ways
        /// (the closed bridge), through the bridge and round it. The inventory says how many rations it asks for. Null =
        /// none, or the group has set out.</summary>
        [Salvat] public static (string nume, int nopti, int noptiOcolis)? DrumulPrivit;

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
            public int Nopti => popasuri.Count;
            public int Ratii => Nopti * Grupul.Membri.Count;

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
        readonly Dictionary<string, (Image banda, TextMeshProUGUI text)> m_Etichete = new Dictionary<string, (Image, TextMeshProUGUI)>();
        // the same names in ink on the map itself (decided 24 December 2026): the band shows only at the place under the
        // mouse and at the chosen one
        readonly Dictionary<string, (TextMeshProUGUI text, Image lumina)> m_Cerneala = new Dictionary<string, (TextMeshProUGUI, Image)>();
        Material m_MatCerneala;
        Sprite m_Lumina;
        RectTransform m_Indicator, m_Tinta;
        Image m_Calare;
        readonly List<Image> m_Puncte = new List<Image>();
        readonly List<RectTransform> m_Popasuri = new List<RectTransform>();
        RectTransform m_Card, m_BtnOcolis;
        CanvasGroup m_CardGrup;
        ReplicileGrupului m_Replici;
        Vector2 m_Grup;   // where the marker stands now, px
        string m_Sub;     // the place under the mouse

        static MomentulZilei Momentul => TimpSat.Momentul;

        Loc Gaseste(string id) => locuri.Find(l => l.id == id);
        Loc Aici => Gaseste(LoculGrupului ?? start) ?? (locuri.Count > 0 ? locuri[0] : null);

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

        // how long a way takes, and how many hours each pixel of it is
        float OreDrum(Drum d) => d.ore > 0f ? d.ore : Lungime(d.puncte) / 100f * orePe100;

        float Rata(Drum d)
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

        /// <summary>A place where there is nothing to do yet (no view of its own, no barrier): said plainly, before one
        /// walks days for it.</summary>
        bool Gol(Loc l) => l != null && string.IsNullOrEmpty(l.vedere) && !bariere.Exists(b => b.loc == l.id);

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
            p.puncte.AddRange(cale);
            p.terenuri.AddRange(ter);
            p.puncte.Add(spre.poz);
            p.terenuri.Add(ter.Count > 0 ? ter[ter.Count - 1] : null);
            p.lungime = Lungime(p.puncte);
            // the hours up to each point: each way its own (from the place to its node and back, as on foot)
            float baza = orePe100 / 100f;
            p.ore = new List<float> { 0f };
            for (int i = 1; i < p.puncte.Count; i++)
            {
                float r = i >= 2 && i - 1 < rate.Count && i < p.puncte.Count - 1 ? rate[i - 1] : baza;
                p.ore.Add(p.ore[i - 1] + Vector2.Distance(p.puncte[i - 1], p.puncte[i]) * r);
            }
            p.oreMers = p.ore[p.ore.Count - 1];
            float t = Momentul != null ? Momentul.OraTotalaTinta : 9f;   // (hours still passing, a sleep: from their end)
            p.acum = t;
            // at night they set out at dawn
            float ora = Mathf.Repeat(t, 24f);
            if (ora >= popas) t = Dimineata(t) + 24f;
            else if (ora < plecare) t = Dimineata(t);
            p.pornire = t;
            float rest = p.oreMers, mers = 0f;
            while (rest > 0.0001f)
            {
                float panaSeara = Mathf.Floor(t / 24f) * 24f + popas - t;
                if (rest <= panaSeara)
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
            string o = h == 1 ? "o oră" : Cate(h, "oră", "ore");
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
            if (t == null) return null;
            var l = Gaseste(t.loc);
            if (l == null) return null;
            if (l == Aici)
            {
                if (BarieraLa(l) != null) return "Ești aici. Un clic: garnizoana.";
                return Gol(l) ? $"Ești aici. {k_Gol}" : string.IsNullOrEmpty(l.vedere) ? "Ești aici." : "Ești aici. Un clic: intri.";
            }
            var p = Planifica(l);
            if (p == null) return $"<color=#{Culoare(Stins)}><i>Nu e drum până acolo.</i></color>";
            // beyond the garrison's bridge: the two ways there, side by side (seen from its near side)
            var ocolita = BarieraLa(l) == null ? OcolesteBariera(l) : null;
            var prin = ocolita != null && !DeDincolo(ocolita) ? Planifica(l, ocolita) : null;
            if (prin != null)
                return $"Prin pod: {Durata(prin.sosire - prin.pornire)}\nPe ocoliș: {Durata(p.sosire - p.pornire)}\n<size=85%>Un clic: cele două drumuri.</size>";
            string s = $"{Durata(p.sosire - p.pornire)} de drum";
            if (p.Nopti > 0) s += $" · {Cate(p.Nopti, "noapte", "nopți")} în tabără";
            return s + "\n<size=85%>Un clic: drumul și rațiile.</size>";
        }

        // ---------------------------------------------------------------- the interface on the map

        void OnEnable()
        {
            if (m_Strat != null) m_Strat.gameObject.SetActive(true);
            if (m_Fise != null) m_Fise.gameObject.SetActive(true);
            m_Grup = Calatoria.Activa ? Calatoria.Poz : Aici != null ? Aici.poz : Vector2.zero;
            if (m_Indicator != null) PuneIndicatorul(m_Grup);
            Calatoria.Drumuri.Clear();
            foreach (var d in deAproape) Calatoria.Drumuri[d.teren] = d.scena;
            Calatoria.Lupte.Clear();
            foreach (var d in lupte) Calatoria.Lupte[d.teren] = d.scena;
            Calatoria.Evenimente.Clear();
            Calatoria.Evenimente.AddRange(evenimente);
            Calatoria.Sansa = sansa;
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
            if (Calatoria.Activa) Calatoria.Plan.spre = Gaseste(Calatoria.Plan.spre.id) ?? Calatoria.Plan.spre;
            // back from the road seen up close, or a journey taken up again on the way: the walk goes on
            if (Calatoria.Activa && !Merge) StartCoroutine(Mergi());
            else if (s_NoapteaLa != null) StartCoroutine(DimineataLaPod());            // back from the night's wolves at the bridge
            else if (Calatoria.Rezultat != null || Salvare.SACerut) StartCoroutine(SpuneRezultatul());   // back from the bridge's fight: won, its news; beaten or gone back, only the save it asked for
        }

        // the barrier the group camped at tonight (its node): the wolves' fight is another scene, and the camp's own end
        // is lost with this one; whoever comes back at dawn finds the garrison's panel open all the same
        [Uitat("of the night under way: nothing is saved in one")] static string s_NoapteaLa;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaNoaptea() => s_NoapteaLa = null;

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
                ui?.Veste("Pe drum", $"Am strâns tabăra. Până la {Calatoria.Plan.spre.nume} mai avem {Durata(Calatoria.Plan.sosire - (Momentul != null ? Momentul.OraTotala : 0f))} de drum.");
            Calatoria.Rezultat = null;
            Calatoria.Reluat = false;
        }

        void OnDisable()
        {
            Merge = false;   // the walk (if any) stops with the view; Calatoria keeps where it is
            // an event's panel left open goes with the view: the walk that read its choice stops here, so nobody would
            // close it any more (at the garrison's bridge, a click on the bridge opens it again)
            if (m_Fise != null)
                foreach (var pan in m_Fise.GetComponentsInChildren<PanouEveniment>(true)) Destroy(pan.gameObject);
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

            // the names of the places, under them: in ink on the map, with a soft light round the letters; under the
            // mouse, and at the chosen one, on a small band like the place's name at the top
            foreach (var l in locuri)
            {
                var b = Ui.Imagine("Nume " + l.id, m_Strat, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
                b.type = Image.Type.Sliced;
                b.pixelsPerUnitMultiplier = m_Tema.banda != null ? (l.mic ? 4.2f : 3.2f) : 2f;
                b.raycastTarget = false;
                // the small places' names smaller (they light up under the mouse); the letters clear of the pointed ends
                var e = Ui.Umbra(Ui.Text("Text", b.rectTransform, l.nume, l.mic ? 15f : 19f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
                e.textWrappingMode = TextWrappingModes.NoWrap;
                float w = e.GetPreferredValues(l.nume, 1000f, 40f).x + (l.mic ? 76f : 92f);
                Ui.Umple(e.rectTransform, l.mic ? 34f : 42f, 1f);
                var poz = l.eticheta != Vector2.zero ? l.eticheta : l.poz + new Vector2(0f, 64f);
                bool stanga = poz.x - w / 2f < 4f;
                Ui.Pune(b.rectTransform, Vector2.up, new Vector2(stanga ? 0f : 0.5f, 0.5f), new Vector2(w, l.mic ? 28f : 34f), new Vector2(stanga ? 2f : poz.x, -poz.y));
                b.gameObject.SetActive(false);
                m_Etichete[l.id] = (b, e);

                // the light round the ink: a soft patch as long as the name (the font's own glow is too narrow for it)
                var lu = Ui.Imagine("Lumina " + l.id, m_Strat, m_Lumina != null ? m_Lumina : m_Lumina = Lumina());
                lu.type = Image.Type.Sliced;
                lu.raycastTarget = false;
                var c = Ui.Text("Cerneala " + l.id, m_Strat, l.nume, l.mic ? 18f : 23f, CernealaZi, TextAlignmentOptions.Center, m_Tema.FontTitlu);
                c.textWrappingMode = TextWrappingModes.NoWrap;
                c.fontSharedMaterial = MaterialCerneala(c);
                float wc = c.GetPreferredValues(l.nume, 1000f, 40f).x + 8f;
                // (whole on the picture, at its edges too)
                Ui.Pune(c.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(wc, 34f),
                        new Vector2(Mathf.Clamp(poz.x, wc / 2f + 14f, 1920f - 14f - wc / 2f), -poz.y));
                Ui.Pune(lu.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(wc + 30f, l.mic ? 42f : 50f), c.rectTransform.anchoredPosition + new Vector2(0f, 1f));
                m_Cerneala[l.id] = (c, lu);
            }

            // the destination's gold diamond
            var tinta = Ui.Imagine("Tinta", m_Strat, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament);
            tinta.preserveAspect = true;
            tinta.raycastTarget = false;
            m_Tinta = tinta.rectTransform;
            Ui.Pune(m_Tinta, Vector2.up, new Vector2(0.5f, 0f), new Vector2(34f, 34f), Vector2.zero);
            m_Tinta.gameObject.SetActive(false);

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
            var lm = LaMouse.Buton(m.gameObject, 1.08f);
            lm.intra += () => ui.Fisa("Grupul", Merge
                ? (Calatoria.ScenaDrumului != null ? "Pe drum, pe jos. Un clic: drumul văzut de aproape." : "Pe drum, pe jos.")
                : $"Aici: {Aici?.nume}. Pe jos.");
            lm.iese += () => ui.Fisa(null, null);
            lm.clic += DeAproape;

            // the cards and the group's lines: over the rest of the interface
            m_Fise = Ui.Nou("Fisele sectorului", m_Panza);
            Ui.Umple(m_Fise);
            CardGol();
            m_Replici = ReplicileGrupului.Creeaza(m_Fise, m_Tema, m_Forme, new Vector2(36f, 30f));
            PuneIndicatorul(m_Grup);
            m_Strat.gameObject.SetActive(isActiveAndEnabled);
            m_Fise.gameObject.SetActive(isActiveAndEnabled);
            return true;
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

            // the ink follows the map's light: dark ink with a light round it by day, pale letters with a dark one by night
            float noapte = TimpSat.Noapte;
            var cerneala = Color.Lerp(CernealaZi, CernealaNoapte, noapte);
            var lumina = Color.Lerp(new Color(HaloZi.r, HaloZi.g, HaloZi.b, 0.62f), new Color(HaloNoapte.r, HaloNoapte.g, HaloNoapte.b, 0.7f), noapte);
            if (m_MatCerneala != null) m_MatCerneala.SetColor("_UnderlayColor", Color.Lerp(HaloZi, HaloNoapte, noapte));
            // the place under the mouse and the chosen one: on the band, bright
            foreach (var kv in m_Etichete)
            {
                bool aprins = kv.Key == m_Sub || (m_Plan != null && kv.Key == m_Plan.spre.id);
                if (kv.Value.banda.gameObject.activeSelf != aprins)
                {
                    kv.Value.banda.gameObject.SetActive(aprins);
                    kv.Value.text.color = new Color(1f, 0.96f, 0.8f);
                    kv.Value.banda.color = new Color(1.25f, 1.2f, 1.05f);
                    kv.Value.banda.transform.localScale = Vector3.one * 1.08f;
                }
                var c = m_Cerneala[kv.Key];
                c.text.enabled = c.lumina.enabled = !aprins;
                c.text.color = cerneala;
                c.lumina.color = lumina;
            }
            if (m_Tinta.gameObject.activeSelf)
                m_Tinta.anchoredPosition = new Vector2(m_Plan.spre.poz.x, -m_Plan.spre.poz.y + 34f + 4f * Mathf.Sin(Time.time * 3f));
        }

        static Color CernealaZi => new Color(34f / 255f, 17f / 255f, 7f / 255f);
        static Color CernealaNoapte => new Color(238f / 255f, 214f / 255f, 160f / 255f);
        static Color HaloZi => new Color(246f / 255f, 226f / 255f, 178f / 255f, 0.8f);
        static Color HaloNoapte => new Color(8f / 255f, 10f / 255f, 22f / 255f, 0.92f);

        // one material for all the names in ink: the font's own, with a wide soft light behind the letters
        Material MaterialCerneala(TextMeshProUGUI t)
        {
            if (m_MatCerneala != null) return m_MatCerneala;
            m_MatCerneala = new Material(t.font.material) { name = t.font.material.name + " (cerneala)" };
            m_MatCerneala.EnableKeyword("UNDERLAY_ON");
            m_MatCerneala.SetFloat("_FaceDilate", 0.2f);   // a little fuller than print
            m_MatCerneala.SetFloat("_UnderlayOffsetX", 0f);
            m_MatCerneala.SetFloat("_UnderlayOffsetY", 0f);
            m_MatCerneala.SetFloat("_UnderlayDilate", 0.6f);
            m_MatCerneala.SetFloat("_UnderlaySoftness", 0.75f);
            m_MatCerneala.SetColor("_UnderlayColor", HaloZi);
            return m_MatCerneala;
        }

        // a patch with soft edges all round, cut so that it stretches along a name
        static Sprite Lumina()
        {
            const int n = 64, r = 24;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Lumina", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x - 0.5f, x + 0.5f - (n - r))), dy = Mathf.Max(0f, Mathf.Max(r - y - 0.5f, y + 0.5f - (n - r)));
                    float a = Mathf.SmoothStep(1f, 0f, Mathf.Sqrt(dx * dx + dy * dy) / r);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * a));
                }
            t.SetPixels32(px);
            t.Apply(false, true);
            return Sprite.Create(t, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        }

        void OnDestroy()
        {
            if (m_MatCerneala != null) Destroy(m_MatCerneala);
            if (m_Lumina != null)
            {
                Destroy(m_Lumina.texture);
                Destroy(m_Lumina);
            }
        }

        void PuneIndicatorul(Vector2 px)
        {
            m_Grup = px;
            if (m_Indicator == null) return;
            float sus = Merge ? Mathf.Abs(Mathf.Sin(Time.time * 7f)) * 3f : 0f;
            m_Indicator.anchoredPosition = new Vector2(px.x, -px.y + sus);
            m_Indicator.SetAsLastSibling();
        }

        /// <summary>The place under the mouse (null = none): its name brightens.</summary>
        public void Sub(TintaSat t) => m_Sub = t != null ? t.loc : null;

        // ---------------------------------------------------------------- the card of a place

        TextMeshProUGUI m_CardTitlu, m_CardText, m_CardNota;
        Image m_CardImagine;
        readonly List<(Image icon, TextMeshProUGUI text)> m_CardRanduri = new List<(Image, TextMeshProUGUI)>();
        RectTransform m_BtnPorneste, m_BtnInchide;
        TextMeshProUGUI m_BtnPornesteText;
        Plan m_Plan, m_Arata;
        Loc m_CardLoc;
        const int k_Randuri = 5;

        // one of the two ways to a place beyond the garrison's bridge, on that place's card: its name and what is on
        // it, how long it takes, the nights and the rations, and its own button
        class RandDrum
        {
            public RectTransform cutie, buton;
            public Image chenar;
            public TextMeshProUGUI nume, pe, timp, nopti, butonText;
            public Plan plan;      // the way it lights on the map under the mouse
            public Action clic;
        }

        readonly RandDrum[] m_Drumuri = new RandDrum[2];

        void CardGol()
        {
            var f = Ui.Imagine("Cardul locului", m_Fise, m_Tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.4f;
            m_Card = f.rectTransform;
            m_CardGrup = f.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Card, Vector2.zero, new Vector2(0f, 1f), new Vector2(430f, 300f), Vector2.zero);
            m_CardImagine = Ui.Imagine("Imagine", m_Card, null);
            m_CardImagine.raycastTarget = false;
            var ch = Ui.Imagine("Chenar", m_CardImagine.rectTransform, m_Forme.chenar, new Color(0.78f, 0.6f, 0.3f));
            ch.type = Image.Type.Sliced;
            ch.pixelsPerUnitMultiplier = 2f;
            ch.raycastTarget = false;
            Ui.Umple(ch.rectTransform, -2f, -2f);
            m_CardImagine.gameObject.SetActive(false);
            m_CardTitlu = Ui.Umbra(Ui.Text("Titlu", m_Card, "", 24f, Auriu, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu));
            m_CardText = Ui.Text("Text", m_Card, "", 18f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_CardText.fontStyle = FontStyles.Italic;
            for (int i = 0; i < k_Randuri; i++)
            {
                var ic = Ui.Imagine("Iconita", m_Card, null);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var tx = Ui.Text("Rand", m_Card, "", 19f, Crem, TextAlignmentOptions.MidlineLeft, m_Tema.font);
                tx.richText = true;
                m_CardRanduri.Add((ic, tx));
            }
            m_BtnPorneste = Buton(m_Card, "Pornește", m_Tema.iconPeJos, out m_BtnPornesteText, () => Porneste());
            m_BtnInchide = Buton(m_Card, "Închide", null, out _, () => InchideCardul(), Benzi.Fel.Inchide);
            // on the card of the garrison's bridge: the place beyond it, with its two ways (decided by the author)
            m_BtnOcolis = Buton(m_Card, "Pe ocoliș", m_Tema.iconPeJos, out _, () =>
            {
                var b = m_CardLoc != null ? BarieraLa(m_CardLoc) : null;
                var spre = b != null ? Gaseste(b.ocolis) : null;
                if (spre != null) ArataCardul(spre);
            });
            // the two ways to a place beyond the garrison's bridge, one under the other (asked by the author)
            for (int i = 0; i < m_Drumuri.Length; i++)
            {
                int care = i;
                var r = new RandDrum();
                var cutie = Ui.Imagine("Drum", m_Card, m_Forme.rotunjit, new Color(0f, 0f, 0f, 0.32f));
                cutie.type = Image.Type.Sliced;
                r.cutie = cutie.rectTransform;
                r.chenar = Ui.Imagine("Chenar", r.cutie, m_Forme.chenar, Auriu);
                r.chenar.type = Image.Type.Sliced;
                r.chenar.pixelsPerUnitMultiplier = 2f;   // drawn at twice its size: a thin line
                r.chenar.raycastTarget = false;
                Ui.Umple(r.chenar.rectTransform);
                r.nume = Ui.Umbra(Ui.Text("Nume", r.cutie, "", 21f, Auriu, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu));
                r.nume.textWrappingMode = TextWrappingModes.NoWrap;
                r.pe = Ui.Text("Pe unde", r.cutie, "", 15.5f, Stins, TextAlignmentOptions.TopLeft, m_Tema.font);
                r.timp = Ui.Text("Timp", r.cutie, "", 15.5f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
                r.nopti = Ui.Text("Nopti", r.cutie, "", 15.5f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
                foreach (var t in new[] { r.pe, r.timp, r.nopti })
                {
                    // each line whole on its own row: one too long for its column is set smaller, not broken
                    t.richText = true;
                    t.textWrappingMode = TextWrappingModes.NoWrap;
                    t.enableAutoSizing = true;
                    t.fontSizeMax = 15.5f;
                    t.fontSizeMin = 12f;
                    t.lineSpacing = -6f;
                }
                r.buton = Buton(r.cutie, "Pornește", null, out r.butonText, () => r.clic?.Invoke());
                r.butonText.enableAutoSizing = true;
                r.butonText.fontSizeMax = 18f;
                r.butonText.fontSizeMin = 14f;
                // its words clear of the band's ends (the bronze caps of the leather), with room to spare on a button this low
                r.butonText.rectTransform.offsetMin = new Vector2(56f, r.butonText.rectTransform.offsetMin.y);
                r.butonText.rectTransform.offsetMax = new Vector2(-56f, r.butonText.rectTransform.offsetMax.y);
                // the row under the mouse lights its way on the map
                var lm = LaMouse.Pe(cutie.gameObject);
                lm.intra += () => Aprinde(care);
                lm.iese += () => Aprinde(-1);
                r.cutie.gameObject.SetActive(false);
                m_Drumuri[i] = r;
            }
            m_CardNota = Ui.Text("Nota", m_Card, "", 15.5f, Stins, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_CardNota.fontStyle = FontStyles.Italic;
            m_CardNota.gameObject.SetActive(false);
            m_Card.gameObject.SetActive(false);
        }

        // a button of the card: one that sets the group going on the leather strap, "Închide" on Act 1's wooden
        // plaque, as "Înapoi" (Benzi)
        RectTransform Buton(Transform parinte, string text, Sprite icon, out TextMeshProUGUI t, Action clic, Benzi.Fel fel = Benzi.Fel.Fapta)
        {
            var b = Benzi.Buton(fel, parinte, m_Tema, text, clic, icon: icon);
            t = b.text;
            return b.rt;
        }

        void Rand(int i, Sprite icon, string text, ref float y, float latime)
        {
            var (ic, tx) = m_CardRanduri[i];
            bool are = text != null;
            ic.gameObject.SetActive(are && icon != null);
            tx.gameObject.SetActive(are);
            if (!are) return;
            ic.sprite = icon;
            tx.text = text;
            // a row without an icon starts at the card's margin; each is measured at the width it is laid out at
            float x = icon != null ? 62f : 30f, lat = latime - x - 34f;
            float h = Mathf.Max(30f, tx.GetPreferredValues(text, lat, 200f).y + 4f);
            Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(28f, 28f), new Vector2(26f, -y - h / 2f));
            Ui.Pune(tx.rectTransform, Vector2.up, new Vector2(0f, 1f), new Vector2(lat, h), new Vector2(x, -y));
            y += h + 4f;
        }

        /// <summary>A click on a place: going in where the group is, else the way there.</summary>
        public void Clic(TintaSat t)
        {
            if (Merge || t == null || PanouEveniment.Deschis) return;
            var l = Gaseste(t.loc);
            if (l == null) return;
            var ui = SatNavigare.Instanta.interfata;
            if (l == Aici && BarieraLa(l) != null)
            {
                InchideCardul();
                StartCoroutine(LaBariera(BarieraLa(l)));
                return;
            }
            if (l == Aici)
            {
                InchideCardul();
                if (bariere.Exists(b => b.loc == l.id && b.Deschisa)) ui.Mesaj(l.nume, "Ești aici. Podul e liber: drumul mare e deschis.");
                else if (string.IsNullOrEmpty(l.vedere)) ui.Mesaj(l.nume, Gol(l) ? $"Ești aici. {k_Gol}" : "Ești aici.");
                else SatNavigare.Instanta.Mergi(l.vedere);
                return;
            }
            ArataCardul(l);
        }

        /// <summary>The card of a place: what is written about it and the way there. <paramref name="nota"/>: a line
        /// more under what is written (why this card was opened: the detour starts from here).</summary>
        void ArataCardul(Loc l, string nota = null)
        {
            m_CardLoc = l;
            m_Arata = Planifica(l);
            SatNavigare.Instanta.interfata?.Fisa(null, null);
            var bariera = BarieraLa(l);
            bool dincolo = bariera != null && DeDincolo(bariera);   // the garrison's bridge, seen from the hamlet's side
            // a place beyond the garrison's bridge: both ways there, on a sheet of its own. From the hamlet's side there
            // is only the detour (the bridge is gone to, and fought for, on the bank the garrison faces): the plain
            // card, which says why
            var ocolita = bariera == null && m_Arata != null ? OcolesteBariera(l) : null;
            var prin = ocolita != null && !DeDincolo(ocolita) ? Planifica(l, ocolita) : null;
            if (m_Arata != null) DrumulPrivit = (l.nume, (prin ?? m_Arata).Nopti, prin != null ? m_Arata.Nopti : 0);
            if (prin != null)
            {
                DouaDrumuri(l, ocolita, prin);
                return;
            }
            foreach (var r in m_Drumuri) r.cutie.gameObject.SetActive(false);
            m_CardNota.gameObject.SetActive(false);
            m_CardText.fontSize = 18f;

            const float latime = 460f, px = 30f;
            // its painting on top, the card's whole width (Resources/Locuri); without one, the card as before
            float y = PuneImaginea(Imaginea(l), latime);
            m_CardTitlu.text = l.nume;
            var mt = m_CardTitlu.GetPreferredValues(l.nume, latime - 2 * px, 100f);
            Ui.Pune(m_CardTitlu.rectTransform, Vector2.up, Vector2.up, new Vector2(latime - 2 * px, mt.y + 4f), new Vector2(px, -y));
            y += mt.y + 6f;
            m_CardText.text = Descriere(l)
                + (bariera == null ? ""
                   : dincolo ? $"\n<color=#{Culoare(Rosu)}>De pe partea aceasta nu se poate trece: la pod se ajunge doar pe ocoliș, pe malul celălalt.</color>"
                   : $"\n<color=#{Culoare(Rosu)}>{(Povestea.Are(TextePod.SemnBariera) ? TextePod.CardRupta : bariera.text)}</color>")
                + (ocolita != null ? $"\n<color=#{Culoare(Rosu)}>Drumul mare e închis la {Gaseste(ocolita.loc)?.nume ?? "pod"}: îl ține garnizoana orcilor. Drumul arătat e ocolișul.</color>" : "")
                + (Gol(l) ? $"\n<color=#{Culoare(Auriu)}>{k_Gol}</color>" : "")
                + (nota != null ? $"\n<color=#{Culoare(Auriu)}>{nota}</color>" : "");
            var md = m_CardText.GetPreferredValues(m_CardText.text, latime - 2 * px, 300f);
            Ui.Pune(m_CardText.rectTransform, Vector2.up, Vector2.up, new Vector2(latime - 2 * px, md.y + 4f), new Vector2(px, -y));
            y += md.y + 14f;

            var p = m_Arata;
            if (p == null)
            {
                Rand(0, null, $"<color=#{Culoare(Stins)}><i>Nu e drum până acolo.</i></color>", ref y, latime);
                for (int i = 1; i < k_Randuri; i++) Rand(i, null, null, ref y, latime);
            }
            else
            {
                int membri = Grupul.Membri.Count;
                // on the road from setting out (at night they wait for the dawn), and how much of it walking
                string pornire = p.pornire > p.acum + 0.01f ? $"Pornești {Ziua(p.pornire, p.acum)} în zori, la {Ora(p.pornire)}. " : "";
                string mers = p.Nopti > 0 ? $" ({Cate(Mathf.RoundToInt(p.oreMers), "oră", "ore")} de mers)" : "";
                Rand(0, m_Tema.iconPeJos, $"{pornire}<b>{Durata(p.sosire - p.pornire)}</b> de drum, pe jos{mers}", ref y, latime);
                Rand(1, m_Tema.iconHarta, $"Ajungi {Ziua(p.sosire, p.acum)}, pe la {Ora(p.sosire)}", ref y, latime);
                if (p.Nopti == 0)
                {
                    Rand(2, m_Tema.iconCort, "Ajungi înainte de noapte.", ref y, latime);
                    Rand(3, m_Tema.iconRatii, $"Nu-ți trebuie rații pe drum (ai {Grupul.Ratii}).", ref y, latime);
                }
                else
                {
                    Rand(2, m_Tema.iconCort, $"{Cate(p.Nopti, "noapte", "nopți")} în tabără, pe drum", ref y, latime);
                    bool ajung = Grupul.Ratii >= p.Ratii;
                    string r = $"{Cate(p.Ratii, "rație", "rații")} ({Cate(p.Nopti, "noapte", "nopți")} × {membri}); ai {Grupul.Ratii}";
                    if (!ajung) r = $"<color=#{Culoare(Rosu)}>{r}: mai trebuie {p.Ratii - Grupul.Ratii}</color>";
                    Rand(3, m_Tema.iconRatii, r, ref y, latime);
                }
                // the card of the garrison's bridge counts the way up to the bridge: what is left beyond it, and that
                // the choice comes there
                Rand(4, null, bariera != null ? Dincolo(bariera, p, dincolo) : null, ref y, latime);
            }
            y += 10f;
            m_BtnPorneste.gameObject.SetActive(p != null);
            m_BtnPornesteText.text = bariera != null ? "Mergi la pod" : "Pornește";
            // (from the hamlet's side the place beyond is where the group already is: no two ways to show)
            m_BtnOcolis.gameObject.SetActive(bariera != null && !dincolo && Gaseste(bariera.ocolis) != null);
            if (bariera != null)
            {
                // at the bridge's card: going to the bridge, or the place beyond it with its two ways
                Ui.Pune(m_BtnPorneste, Vector2.up, Vector2.up, new Vector2(latime - 2 * px + 24f, 54f), new Vector2(px - 12f, -y));
                y += 54f + 8f;
                Ui.Pune(m_BtnOcolis, Vector2.up, Vector2.up, new Vector2(230f, 54f), new Vector2(px - 12f, -y));
            }
            else Ui.Pune(m_BtnPorneste, Vector2.up, Vector2.up, new Vector2(240f, 54f), new Vector2(px - 12f, -y));
            Ui.Pune(m_BtnInchide, Vector2.up, new Vector2(1f, 1f), new Vector2(190f, 54f), new Vector2(latime - px + 12f, -y));
            if (p == null) Ui.Pune(m_BtnInchide, Vector2.up, Vector2.up, new Vector2(190f, 54f), new Vector2(px - 12f, -y));
            y += 54f + 24f;
            m_Card.sizeDelta = new Vector2(latime, y);
            m_Card.anchorMin = m_Card.anchorMax = new Vector2(0.5f, 0.5f);
            m_Card.anchoredPosition = UndeCardul(l, p, new Vector2(latime, y));
            m_Card.gameObject.SetActive(true);
            m_Card.SetAsLastSibling();
            ArataCalea(p, false);
        }

        // the card's painting, 16:9, in a thin gold frame; returns where what is written under it begins
        float PuneImaginea(Sprite s, float latime)
        {
            m_CardImagine.gameObject.SetActive(s != null);
            if (s == null) return 26f;
            m_CardImagine.sprite = s;
            float w = latime - 2f * k_MargineImagine, h = Mathf.Round(w * s.rect.height / s.rect.width);
            Ui.Pune(m_CardImagine.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(k_MargineImagine, -k_MargineImagine));
            return k_MargineImagine + h + 14f;
        }

        const float k_MargineImagine = 20f;

        // on the bridge's card: what is left of the way beyond the bridge (the nights and the rations), and that at the
        // bridge one still chooses; seen from beyond it (the hamlet's side), only the choice
        string Dincolo(Bariera b, Plan panaLaPod, bool deDincolo)
        {
            string ales = "La pod alegi: lupți sau pleci pe ocoliș.";
            var tinta = Gaseste(b.ocolis);
            var intreg = !deDincolo && tinta != null ? Planifica(tinta, b) : null;
            if (intreg == null) return $"<size=88%><color=#{Culoare(Stins)}><i>{ales}</i></color></size>";
            int nopti = Mathf.Max(0, intreg.Nopti - panaLaPod.Nopti);
            string apoi = nopti > 0
                ? $"Apoi, până la {tinta.nume}: încă {(nopti == 1 ? "o noapte" : Cate(nopti, "noapte", "nopți"))} în tabără, {Cate(nopti * Grupul.Membri.Count, "rație", "rații")}."
                : $"Apoi, până la {tinta.nume}, ajungi înainte de noapte.";
            return $"<size=88%><color=#{Culoare(Stins)}><i>{apoi} {ales}</i></color></size>";
        }

        // ---------------------------------------------------------------- the two ways, on one sheet

        // A place beyond the garrison's bridge (the hamlet): the two ways there, "Prin pod" and "Pe ocoliș", one under
        // the other with the same columns (what is on the way; how long, when there and the convoy's days then; the
        // nights and the rations), each with its own button (decided by the author: the two ways face to face; the
        // form is PROVISIONAL, proposed by Claude). The sheet is wide and low, at the bottom left of the picture, where
        // the map has only fields: both ways stay in sight, the one of the row under the mouse brighter.
        void DouaDrumuri(Loc l, Bariera b, Plan prin)
        {
            const float latime = 1276f, px = 30f, stanga = 300f, rand = 86f;
            for (int i = 0; i < k_Randuri; i++)
            {
                m_CardRanduri[i].icon.gameObject.SetActive(false);
                m_CardRanduri[i].text.gameObject.SetActive(false);
            }
            m_BtnPorneste.gameObject.SetActive(false);
            m_BtnOcolis.gameObject.SetActive(false);

            var pod = Gaseste(b.loc);
            var aici = Aici;
            bool laPod = pod != null && pod == aici;   // at the bridge itself: the way through is the piece it holds
            var ocol = m_Arata;
            var inapoi = laPod ? Intoarcere(b) : null;

            PuneImaginea(null, 0f);   // (the sheet is low: its two ways say more than a picture)

            // the left of the sheet: the place's name, what is written about it, "Închide"
            float y = 22f;
            m_CardTitlu.text = l.nume;
            var mt = m_CardTitlu.GetPreferredValues(l.nume, stanga, 100f);
            Ui.Pune(m_CardTitlu.rectTransform, Vector2.up, Vector2.up, new Vector2(stanga, mt.y + 4f), new Vector2(px, -y));
            y += mt.y + 4f;
            m_CardText.fontSize = 16.5f;
            m_CardText.text = Descriere(l);
            var md = m_CardText.GetPreferredValues(m_CardText.text, stanga, 300f);
            Ui.Pune(m_CardText.rectTransform, Vector2.up, Vector2.up, new Vector2(stanga, md.y + 4f), new Vector2(px, -y));
            y += md.y + 10f;
            float stangaJos = y + 46f + 16f;

            // the right: the two ways, and under them what the choice at the bridge is
            float x0 = px + stanga + 22f, lr = latime - x0 - (px - 12f);
            float yr = 20f;
            string primejdie = $"<color=#{Culoare(Rosu)}><i>{(laPod ? "peste garnizoana orcilor" : "garnizoana orcilor ține podul")}</i></color>";
            PuneDrum(0, "Prin pod", prin, "pe drumul mare\n" + primejdie,
                     laPod ? "La garnizoană" : "Mergi la pod",
                     laPod ? (Action)(() => { InchideCardul(); StartCoroutine(LaBariera(b)); }) : () => PornesteLa(pod),
                     x0, yr, lr, rand);
            yr += rand + 6f;
            PuneDrum(1, "Pe ocoliș", ocol, inapoi != null ? $"întâi înapoi la {inapoi.nume},\nde unde pornește ocolișul" : PeLa(LocuriPeCale(aici.nod, l.nod)),
                     inapoi != null ? $"Înapoi la {inapoi.nume}" : "Pornește",
                     inapoi != null ? (Action)(() => ArataCardul(inapoi, NotaIntoarcerii(l))) : () => PornesteLa(l),
                     x0, yr, lr, rand);
            yr += rand + 8f;
            m_CardNota.gameObject.SetActive(true);
            // (the way through the bridge is shown as it would be with the bridge open: that it has to be fought for
            // is said in words, so that nobody reads its hours as a way past the garrison)
            m_CardNota.text = laPod
                ? $"Prin pod treci doar dacă învingi garnizoana. Altfel, de aici se pleacă doar înapoi{(inapoi != null ? ", spre " + inapoi.nume : "")}."
                : "Prin pod treci doar dacă învingi garnizoana. La pod alegi: lupți sau pleci pe ocoliș.";
            var mn = m_CardNota.GetPreferredValues(m_CardNota.text, lr - 28f, 100f);
            Ui.Pune(m_CardNota.rectTransform, Vector2.up, Vector2.up, new Vector2(lr - 28f, mn.y + 4f), new Vector2(x0 + 14f, -yr));
            yr += mn.y + 4f + 14f;

            float inaltime = Mathf.Max(stangaJos, yr);
            Ui.Pune(m_BtnInchide, Vector2.up, Vector2.up, new Vector2(190f, 46f), new Vector2(px - 12f, -(inaltime - 16f - 46f)));
            m_Card.sizeDelta = new Vector2(latime, inaltime);
            m_Card.anchorMin = m_Card.anchorMax = new Vector2(0.5f, 0.5f);
            // at the bottom left of the picture (its pixels 24..1300, up from 1056), kept on the canvas
            var r = m_Panza.rect;
            var colt = PeEcran(new Vector2(24f, 1056f - inaltime));
            m_Card.anchoredPosition = new Vector2(Mathf.Clamp(colt.x, r.xMin + 8f, Mathf.Max(r.xMin + 8f, r.xMax - 8f - latime)),
                                                  Mathf.Clamp(colt.y, r.yMin + 8f + inaltime, r.yMax - 8f));
            m_Card.gameObject.SetActive(true);
            m_Card.SetAsLastSibling();
            Aprinde(-1);
        }

        // "pe la A, B / și C": the places a way goes past (the last three, the nearest to its end), on two lines at most
        static string PeLa(List<Loc> peCale)
        {
            if (peCale.Count == 0) return "";
            var nume = peCale.Skip(Mathf.Max(0, peCale.Count - 3)).Select(x => x.nume).ToList();
            if (nume.Count == 1) return "pe la " + nume[0];
            return "pe la " + string.Join(", ", nume.Take(nume.Count - 1)) + (nume.Count > 2 ? "\nși " : " și ") + nume[nume.Count - 1];
        }

        static string NotaIntoarcerii(Loc tinta) => $"Ocolișul spre {tinta.nume} pornește de aici.";

        // one of the two ways, laid out at (x, y) from the sheet's top left: what is on it (two lines at most), how
        // long it takes, the nights and the rations, each in its column (a line too long for its column is set
        // smaller, never broken), and its button at the right
        void PuneDrum(int i, string nume, Plan p, string peUnde, string buton, Action clic, float x, float y, float latime, float inaltime)
        {
            // (the columns leave the button 276 wide: "Mergeți la pod" and "Înapoi la Baum" clear of the band's ends)
            const float pad = 14f, spatiu = 12f, lNume = 226f, lTimp = 220f, lNopti = 132f;
            var r = m_Drumuri[i];
            r.plan = p;
            r.clic = clic;
            r.cutie.gameObject.SetActive(true);
            Ui.Pune(r.cutie, Vector2.up, Vector2.up, new Vector2(latime, inaltime), new Vector2(x, -y));
            r.nume.text = nume;
            Ui.Pune(r.nume.rectTransform, Vector2.up, Vector2.up, new Vector2(lNume, 28f), new Vector2(pad, -8f));
            r.pe.text = peUnde;
            Ui.Pune(r.pe.rectTransform, Vector2.up, Vector2.up, new Vector2(lNume, inaltime - 42f), new Vector2(pad, -38f));
            // how long, when there, and how many days the convoy still has then
            int ziSosire = 1 + Mathf.FloorToInt(p.sosire / 24f);
            r.timp.text = $"<size=122%><b>{Durata(p.sosire - p.pornire)}</b></size>\n{Ziua(p.sosire, p.acum)}, pe la {Ora(p.sosire)}\n"
                        + $"<color=#{Culoare(Stins)}>atunci, convoiul: ~{Cate(Grupul.ZileConvoi(ziSosire), "zi", "zile")}</color>";
            float xt = pad + lNume + spatiu;
            Ui.Pune(r.timp.rectTransform, Vector2.up, Vector2.up, new Vector2(lTimp, inaltime - 18f), new Vector2(xt, -11f));
            // the nights in the camp and the rations they take (one a night for each)
            string ratii;
            if (p.Nopti == 0) ratii = "<size=122%><b>fără tabără</b></size>\nnu trebuie rații";
            else
            {
                int lipsa = p.Ratii - Grupul.Ratii;
                ratii = $"<size=122%><b>{Cate(p.Nopti, "noapte", "nopți")}</b></size>\n{Cate(p.Ratii, "rație", "rații")}\n"
                      + (lipsa > 0 ? $"<color=#{Culoare(Rosu)}>ai {Grupul.Ratii}: mai trebuie {lipsa}</color>" : $"<color=#{Culoare(Verde)}>ai {Grupul.Ratii}</color>");
            }
            r.nopti.text = ratii;
            float xn = xt + lTimp + spatiu;
            Ui.Pune(r.nopti.rectTransform, Vector2.up, Vector2.up, new Vector2(lNopti, inaltime - 18f), new Vector2(xn, -11f));
            r.butonText.text = buton;
            Ui.Pune(r.buton, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(latime - (xn + lNopti + 8f) - 6f, 50f), new Vector2(-6f, 0f));
        }

        // on the sheet with two ways: both drawn on the map, the one of the row under the mouse brighter (-1 = neither)
        void Aprinde(int care)
        {
            if (Merge || m_Card == null || !m_Card.gameObject.activeSelf || !m_Drumuri[0].cutie.gameObject.activeSelf) return;
            var a = m_Drumuri[care == 1 ? 1 : 0].plan;
            var b = m_Drumuri[care == 1 ? 0 : 1].plan;
            ArataCalea(a, care >= 0, b, care >= 0 ? 0.45f : 1f);
            for (int i = 0; i < m_Drumuri.Length; i++)
                m_Drumuri[i].chenar.color = new Color(Auriu.r, Auriu.g, Auriu.b, i == care ? 0.95f : 0.3f);
        }

        Vector2 PeEcran(Vector2 px) => m_Strat.anchoredPosition + new Vector2(px.x, -px.y) * m_Strat.localScale.x;

        // where the card goes: of a few spots (beside the place, the four sides of the screen, clear of the interface),
        // the one that hides the least of the way and of the two places (its top left corner, from the canvas' middle)
        Vector2 UndeCardul(Loc l, Plan p, Vector2 m)
        {
            var r = m_Panza.rect;
            var c = PeEcran(l.poz);
            var locuri = new List<Vector2>
            {
                new Vector2(c.x + 70f, c.y + m.y / 2f), new Vector2(c.x - 70f - m.x, c.y + m.y / 2f),
                new Vector2(r.xMin + 24f, r.yMax - 230f), new Vector2(r.xMax - 24f - m.x, r.yMax - 240f),
                new Vector2(r.xMin + 24f, r.yMin + 24f + m.y), new Vector2(r.xMax - 24f - m.x, r.yMin + 100f + m.y),
            };
            var puncte = new List<(Vector2 p, float cat)> { (c, 40f) };
            if (Aici != null) puncte.Add((PeEcran(Aici.poz), 40f));
            puncte.Add((new Vector2(r.xMin + 160f, r.yMax - 330f), 8f));   // the pinned note under the coins
            if (p != null)
                for (float s = 0f; s <= 1f; s += 0.02f) puncte.Add((PeEcran(PeCale(p.puncte, s)), 1f));
            Vector2 ales = locuri[0];
            float best = float.MaxValue;
            foreach (var o in locuri)
            {
                var x = new Vector2(Mathf.Clamp(o.x, r.xMin + 20f, r.xMax - 20f - m.x), Mathf.Clamp(o.y, r.yMin + 20f + m.y, r.yMax - 230f));
                var dr = new Rect(x.x - 30f, x.y - m.y - 30f, m.x + 60f, m.y + 60f);
                float cost = 0f;
                foreach (var (q, cat) in puncte) if (dr.Contains(q)) cost += cat;
                if (cost < best - 0.01f)
                {
                    best = cost;
                    ales = x;
                }
            }
            return ales;
        }

        /// <summary>Closes the card, if one is open (Esc, the right button).</summary>
        public bool InchideCardul()
        {
            if (m_Card == null || !m_Card.gameObject.activeSelf) return false;
            m_Card.gameObject.SetActive(false);
            if (!Merge) ArataCalea(null, false);
            return true;
        }

        // ---------------------------------------------------------------- the dotted way

        Image Punct()
        {
            var p = Ui.Imagine("Punct", m_Strat, m_Forme.disc, new Color(0.1f, 0.06f, 0.03f, 0.85f));
            p.raycastTarget = false;
            var mij = Ui.Imagine("Mijloc", p.rectTransform, m_Forme.disc, new Color(1f, 0.9f, 0.62f));
            mij.raycastTarget = false;
            Ui.Umple(mij.rectTransform, 2.5f, 2.5f);
            return p;
        }

        RectTransform Popas()
        {
            var d = Ui.Imagine("Popas", m_Strat, m_Forme.disc, new Color(0.09f, 0.1f, 0.16f, 0.95f));
            d.raycastTarget = false;
            var inel = Ui.Imagine("Inel", d.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, Auriu);
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform, -2f, -2f);
            var ic = Ui.Imagine("Cort", d.rectTransform, m_Tema.iconCort);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            Ui.Umple(ic.rectTransform, 5f, 5f);
            // which nights these are (several at one spot when a long way is drawn short: "2–10"), in a small badge
            var b = Ui.Imagine("Cate", d.rectTransform, m_Forme.disc, new Color(0.55f, 0.12f, 0.08f, 0.97f));
            b.raycastTarget = false;
            Ui.Pune(b.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(20f, 20f), new Vector2(-2f, 2f));
            var bt = Ui.Text("Text", b.rectTransform, "", 12f, Crem, TextAlignmentOptions.Center, m_Tema.font);
            bt.fontStyle = FontStyles.Bold;
            Ui.Umple(bt.rectTransform);
            b.gameObject.SetActive(false);
            d.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;   // the tents of a way not under the mouse are fainter
            return d.rectTransform;
        }

        // the other way of a sheet with two (the hamlet's: through the bridge, on the detour), drawn with the first
        readonly List<Image> m_PuncteAlte = new List<Image>();
        readonly List<RectTransform> m_PopasuriAlte = new List<RectTransform>();

        // the dots of the way (faint on the card, whole once set out) and the night's stops; on a sheet with two ways,
        // the other one too (<paramref name="alta"/>), as faint as the first or fainter (<paramref name="tarieAlta"/>)
        void ArataCalea(Plan p, bool pornit, Plan alta = null, float tarieAlta = 1f)
        {
            if (m_Strat == null) return;
            Deseneaza(alta, m_PuncteAlte, m_PopasuriAlte, 0.55f * tarieAlta, 0.6f * tarieAlta, Mathf.Lerp(0.4f, 1f, Mathf.InverseLerp(0.45f, 1f, tarieAlta)));
            Deseneaza(p, m_Puncte, m_Popasuri, pornit ? 0.85f : 0.55f, pornit ? 1f : 0.6f, 1f);
            m_Plan = p;
            m_Tinta.gameObject.SetActive(p != null);
            m_Tinta.SetAsLastSibling();
            m_Indicator.SetAsLastSibling();
        }

        // a way's dots (their dark rim and their light middle, each with its alpha) and its tents, out of their pools
        void Deseneaza(Plan p, List<Image> puncte, List<RectTransform> popasuri, float rama, float mijloc, float corturi)
        {
            int n = 0;
            if (p != null)
            {
                const float pas = 17f;
                int cate = Mathf.Max(2, Mathf.FloorToInt(p.lungime / pas));
                for (int i = 1; i < cate; i++)
                {
                    if (n >= puncte.Count) puncte.Add(Punct());
                    var d = puncte[n++];
                    d.gameObject.SetActive(true);
                    var poz = PeCale(p.puncte, (float)i / cate);
                    Ui.Pune(d.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(9f, 9f), new Vector2(poz.x, -poz.y));
                    d.color = new Color(0.1f, 0.06f, 0.03f, rama);
                    d.transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.9f, 0.62f, mijloc);
                }
            }
            for (int i = n; i < puncte.Count; i++) puncte[i].gameObject.SetActive(false);
            int k = 0;
            if (p != null)
            {
                // the nights close together (a way of many days drawn short) as one tent in their middle, with how many
                var grupe = new List<List<Vector2>>();
                foreach (var ore in p.popasuri)
                {
                    var poz = p.La(ore / p.oreMers);
                    var g = grupe.Count > 0 ? grupe[grupe.Count - 1] : null;
                    if (g != null && Vector2.Distance(poz, g[g.Count - 1]) < 44f) g.Add(poz);
                    else grupe.Add(new List<Vector2> { poz });
                }
                int noapte = 0;
                foreach (var g in grupe)
                {
                    var poz = Vector2.zero;
                    foreach (var q in g) poz += q;
                    poz /= g.Count;
                    if (k >= popasuri.Count) popasuri.Add(Popas());
                    var r = popasuri[k++];
                    r.gameObject.SetActive(true);
                    r.GetComponent<CanvasGroup>().alpha = corturi;
                    // the badge: which nights (the first one is 1), so the tents together add up to all of them
                    var b = (RectTransform)r.Find("Cate");
                    b.gameObject.SetActive(true);
                    int prima = noapte + 1, ultima = noapte + g.Count;
                    noapte += g.Count;
                    string cate = prima == ultima ? prima.ToString() : $"{prima}–{ultima}";
                    b.GetComponentInChildren<TextMeshProUGUI>().text = cate;
                    b.sizeDelta = new Vector2(cate.Length <= 1 ? 20f : 8f + 7.5f * cate.Length, 20f);
                    Ui.Pune(r, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(poz.x, -poz.y));
                    r.SetAsLastSibling();
                }
            }
            for (int i = k; i < popasuri.Count; i++) popasuri[i].gameObject.SetActive(false);
        }

        // ---------------------------------------------------------------- the walk

        void Porneste() => PornesteLa(m_CardLoc);

        // sets out to a place from its card (or from the row of a way that goes there first: the garrison's bridge)
        void PornesteLa(Loc l)
        {
            if (Merge || l == null) return;
            var p = Planifica(l);   // anew: the hour may have moved since the card opened
            if (p == null) return;
            var ui = SatNavigare.Instanta.interfata;
            // a place where there is nothing to do yet: said before the first step too, in the same question
            string gol = Gol(l) ? $"La {l.nume} încă nu e nimic de făcut, iar drumul ia {Durata(p.sosire - p.pornire)}. " : "";
            if (gol != "" && p.Ratii <= Grupul.Ratii && ui != null)
            {
                PanouMic.Arata(ui.Panza, m_Tema.font, "Un drum degeaba?", gol + "Plecăm totuși?", true, ("(Plecăm.)", () => PleacaDeLaCard(l)), ("(Rămânem.)", null));
                return;
            }
            if (p.Ratii > Grupul.Ratii && ui != null)
            {
                // too few rations for the nights ahead: asked once, before the first step (the card stays under it)
                int oameni = Grupul.Membri.Count, nopti = Grupul.Ratii / Mathf.Max(1, oameni);
                string cat = Grupul.Ratii == 0 ? "N-avem nicio rație" : $"Avem {Cate(Grupul.Ratii, "rație", "rații")}";
                string ajung = nopti > 0 ? $" Ale noastre ajung pentru {(nopti == 1 ? "o noapte" : Cate(nopti, "noapte", "nopți"))}." : "";
                PanouMic.Arata(ui.Panza, m_Tema.font, "Rațiile nu ajung",
                    $"{gol}{cat}, iar până {(gol != "" ? "acolo" : "la " + l.nume)} ne trebuie {p.Ratii}: {Cate(p.Nopti, "noapte", "nopți")}, {Cate(oameni, "om", "oameni")}.{ajung} Cine se culcă flămând pierde viață și nu se odihnește. Plecăm așa?",
                    true, ("(Plecăm.)", () => PleacaDeLaCard(l)), ("(Mai strângem.)", null));
                return;
            }
            PleacaDeLaCard(l);
        }

        void PleacaDeLaCard(Loc l)
        {
            var p = Merge || !isActiveAndEnabled ? null : Planifica(l);
            if (p == null) return;
            m_Card.gameObject.SetActive(false);
            StartCoroutine(Pleaca(p));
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
            string nume = Calatoria.Plan.spre.nume, durata = DurataScurta(rest);
            int oameni = Grupul.Membri.Count, satui = TreburiTabara.Satui(oameni, Grupul.Ratii, false);
            const string rosu = "#8E1B10";
            string cina = satui == oameni ? $"cina: −{Cate(oameni, "rație", "rații")} (avem {Grupul.Ratii})"
                : $"<color={rosu}>{(Grupul.Ratii == 0 ? "n-avem nicio rație" : $"avem {Grupul.Ratii} din {Cate(oameni, "rație", "rații")}")}</color>";
            bool ales = false, mars = false;
            PanouMic.DouaCai(ui.Panza, ui.tema.font, "Se lasă seara", $"E ora {Ora(acum)}. Până la {nume} mai avem {durata} de mers.",
                ($"{cina}\nnoaptea în tabără\najungem mâine, pe la {Ora(Calatoria.Zori(acum) + rest)}{(satui < oameni ? $"\n<color={rosu}>{(oameni - satui == 1 ? "unul se culcă flămând" : satui == 0 ? "toți ne culcăm flămânzi" : $"{oameni - satui} se culcă flămânzi")}</color>" : "")}", "(Facem tabără aici.)", () => ales = true),
                ($"mergem pe întuneric\najungem azi, pe la {Ora(acum + rest)}\n<color={rosu}>mâine suntem toți obosiți\n(−{TreburiTabara.ObositPrecizie} precizie)</color>", $"(Mergem până la {nume}.)", () => ales = mars = true));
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
            JurnalulDrumului.Scrie($"Am pornit de la {Aici?.nume} spre {p.spre.nume}.");
            Calatoria.Porneste(p);
            yield return Mergi();
        }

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
            while (!Calatoria.Ajuns)
            {
                if (InterfataSat.FereastraDeschisa)
                {
                    yield return null;   // the book or the inventory open: the walk waits
                    continue;
                }
                if (Calatoria.LaTabara)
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
                    var tab = TaberaNoptii.Arata(SatNavigare.Instanta.interfata, 1);
                    while (!tab.Gata) yield return null;
                    if (mz != null)
                    {
                        mz.AvanseazaOra(Calatoria.Zori(mz.OraTotala) - mz.OraTotala, secundeNoapte);
                        while (mz.OraSeMisca) yield return null;
                    }
                    yield return tab.Iesi();
                    Salvare.Acum("a camp's morning");
                    continue;
                }
                float d = Calatoria.Mergi(Time.deltaTime / Mathf.Max(0.05f, secundePeOra));
                if (mz != null) mz.PuneOraTotala(mz.OraTotala + d);
                PuneIndicatorul(Calatoria.Poz);
                StingeTrecute(p, Calatoria.Parte);
                m_Replici.Merge(Time.deltaTime);
                // something happens on the road: the walk waits for it
                var ev = mz != null ? Calatoria.Poate(d, mz.Ziua) : null;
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
        /// (BaraGrupului); a closed barrier opens its panel; and the news stays on the screen until it is read: Act 1's
        /// small panel, after a way with a night in the camp or when someone leaves the group. A short walk with
        /// nothing to tell (an hour to the big tree) keeps the card at the mouse (PROVISIONAL, proposed by Claude).
        /// </summary>
        IEnumerator Sosire(Plan p)
        {
            while (InterfataSat.FereastraDeschisa) yield return null;   // (a fight's result still unread: one piece of news at a time)
            float ore = (Momentul != null ? Momentul.OraTotala : p.sosire) - p.pornire;   // on the road, the nights and what was lost with them
            bool cuNopti = p.Nopti > 0;   // (the stops slept at: those still to come are counted anew at each step, and none is left)
            Calatoria.Termina();
            PuneIndicatorul(p.spre.poz);
            Merge = false;
            ArataCalea(null, false);
            Povestea.Pune("ajuns_" + p.spre.id);
            var plecati = Grupul.LaSosire(p.spre.id);   // Roderick and Bram, at the hamlet
            var bar = BarieraLa(p.spre);
            var randuri = new List<string> { cuNopti ? $"Am ajuns după {Durata(ore)} de drum." : "Am ajuns." };
            if (plecati.Count > 0)
            {
                bool unul = plecati.Count == 1;
                string cine = unul ? plecati[0] : string.Join(", ", plecati.Take(plecati.Count - 1)) + " și " + plecati[plecati.Count - 1];
                // (once the garrison has fallen, no orcs are left to come from the bridge)
                string deCe = bariere.Exists(b => !b.Deschisa) ? "să-l apere dacă vin orcii de la pod" : "să apere satul";
                randuri.Add($"{cine} {(unul ? "se întoarce" : "se întorc")} acum la Baum, {deCe}.");
                var lasate = plecati.SelectMany(cineva => Echipamentul.CeALasat(cineva)).Select(x => x.nume).ToList();
                if (lasate.Count > 0) randuri.Add($"Ne lasă în rucsac ce {(unul ? "i-am" : "le-am")} dat să poarte: {string.Join(", ", lasate)}.");
                JurnalulDrumului.Scrie($"{cine} {(unul ? "s-a întors" : "s-au întors")} la Baum."
                                       + (lasate.Count > 0 ? $" {(unul ? "Ne-a lăsat" : "Ne-au lăsat")}: {string.Join(", ", lasate)}." : ""));
            }
            Salvare.Acum("arrived");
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
                text = TextePod.Panoul(b.text, rupta, noaptea, TreburiTabara.Nume(ai.Where(m => m.viata * 2 <= m.ViataMax)), TreburiTabara.Nume(ai.Where(m => m.obosit))),
            };
            e.optiuni.Add(new Calatoria.Optiune
            {
                text = TextePod.Ataca(rupta, noaptea), efecte = "lupta=" + aparatorii,
                urmare = TextePod.Urmarea(rupta, noaptea, Grupul.InGrup("Roderick")),
            });
            e.optiuni.Add(new Calatoria.Optiune { text = "(Plecăm pe ocoliș.)", efecte = k_Ocolis });
            e.optiuni.Add(new Calatoria.Optiune { text = "(Facem tabără aici.)", efecte = k_TabaraLaPod });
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
            mz.AvanseazaOra(Calatoria.ZoriDupa(mz.OraTotala) - mz.OraTotala, secundeNoapte);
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

        void StingeTrecute(Plan p, float parte)
        {
            int cate = 0;
            foreach (var d in m_Puncte) if (d.gameObject.activeSelf) cate++;
            int trecute = Mathf.FloorToInt(parte * (cate + 1));
            for (int i = 0; i < cate; i++)
            {
                float a = i < trecute ? 0.3f : 1f;
                m_Puncte[i].color = new Color(0.1f, 0.06f, 0.03f, 0.85f * a);
                m_Puncte[i].transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.9f, 0.62f, a);
            }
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
