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
        [Serializable]
        public class Loc
        {
            public string id, nume, nod, descriere;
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
        /// A node no way goes through until a sign opens it (decided by the author, 19 December 2026: the orcs'
        /// garrison at the stone bridge, on the main road west of Baum, with a toll on the bridge). Its place can be
        /// gone to: there one chooses to attack, to pay (TODO) or to take the detour. The number of orcs, the toll and
        /// a defeat are PROVISIONAL (TODO, de hotărât).
        /// </summary>
        [Serializable]
        public class Bariera
        {
            public string nod, loc;
            [Tooltip("Semnul care o deschide (garnizoana învinsă).")]
            public string liber;
            [Tooltip("Cine apără (Orc*2,Zdrobitorul*1), în scena de luptă a terenului.")]
            public string lupta, teren;
            [Tooltip("Taxa pe pod, în monede (TODO; 0 = nu se poate plăti).")]
            public int taxa;
            [Tooltip("Locul la care duce ocolișul.")]
            public string ocolis;
            public string titlu, text;

            public bool Deschisa => !string.IsNullOrEmpty(liber) && Povestea.Are(liber);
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
        public Sprite taberaPadurePloaie, taberaCampPloaie, taberaCampFlacara;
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

        /// <summary>Where the group is (a place's id). PROVISIONAL: no saves yet, so at each Play it starts at <see cref="start"/>.</summary>
        public static string LoculGrupului;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => LoculGrupului = null;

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

        TemaInterfata m_Tema;
        Forme m_Forme;
        RectTransform m_Panza, m_Strat, m_Fise;
        readonly Dictionary<string, (Image banda, TextMeshProUGUI text)> m_Etichete = new Dictionary<string, (Image, TextMeshProUGUI)>();
        readonly HashSet<string> m_Mici = new HashSet<string>();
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
        /// the hours per pixel of the piece ending at it.</summary>
        List<Vector2> Cale(string de, string spre, List<string> terenuri, List<float> rate, Bariera deschisa = null)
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
                if (n != de && Inchis(n, deschisa)) continue;   // the garrison's bridge: one goes there, not through
                foreach (var d in drumuri)
                {
                    string alt = d.de == n ? d.spre : d.spre == n ? d.de : null;
                    if (alt == null || vazute.Contains(alt)) continue;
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
            for (string n = spre; n != de; n = prin[n].nod)
            {
                var (inapoi, d) = prin[n];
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
            return puncte;
        }

        /// <summary>A node held by a barrier not yet open.</summary>
        bool Inchis(string nod, Bariera deschisa = null) => bariere.Any(b => b.nod == nod && b != deschisa && !b.Deschisa);

        /// <summary>The closed barrier whose place this is (null = none).</summary>
        Bariera BarieraLa(Loc l) => l == null ? null : bariere.Find(b => b.loc == l.id && !b.Deschisa);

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

        /// <summary>The way from where the group is to <paramref name="spre"/>, if it set out now.</summary>
        public Plan Planifica(Loc spre)
        {
            var aici = Aici;
            if (aici == null || spre == null || aici == spre) return null;
            var ter = new List<string>();
            var rate = new List<float>();
            var cale = Cale(aici.nod, spre.nod, ter, rate);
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
            float t = Momentul != null ? Momentul.OraTotala : 9f;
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
            if (n == 1) return "1 " + unu;
            int r = n % 100;
            return n > 0 && (r == 0 || r >= 20) ? $"{n} de {multe}" : $"{n} {multe}";
        }

        public static string Durata(float ore)
        {
            int h = Mathf.Max(1, Mathf.RoundToInt(ore));
            int zile = h / 24;
            h %= 24;
            if (zile == 0) return Cate(h, "oră", "ore");
            return h == 0 ? Cate(zile, "zi", "zile") : $"{Cate(zile, "zi", "zile")} și {Cate(h, "oră", "ore")}";
        }

        static string Ora(float t)
        {
            float o = Mathf.Repeat(t, 24f);
            int m = Mathf.RoundToInt(o * 60f / 15f) * 15;
            return $"{(m / 60) % 24}:{m % 60:00}";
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
                return string.IsNullOrEmpty(l.vedere) ? "Sunteți aici." : "Sunteți aici. Un clic: intrați.";
            var p = Planifica(l);
            if (p == null) return $"<color=#{Culoare(Stins)}><i>Nu e drum până acolo.</i></color>";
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
            Calatoria.TaberaPloaie = taberaPloaie;
            Calatoria.OameniTabara.Clear();
            Calatoria.OameniTabara.AddRange(taberaOameni);
            Calatoria.IconiteTabara.Clear();
            foreach (var s in taberaIconite) if (s != null) Calatoria.IconiteTabara[s.name] = s;
            Calatoria.ScenaHartii = gameObject.scene.name;
            // back from the road seen up close: the walk goes on
            if (Calatoria.Activa && !Merge) StartCoroutine(Mergi());
            else if (Calatoria.Rezultat != null) StartCoroutine(SpuneRezultatul());   // back from the bridge's fight
        }

        IEnumerator SpuneRezultatul()
        {
            yield return null;
            while (!Construieste()) yield return null;
            if (Calatoria.Rezultat == null) yield break;
            SatNavigare.Instanta.interfata?.Mesaj("După luptă", Calatoria.Rezultat);
            Calatoria.Rezultat = null;
        }

        void OnDisable()
        {
            Merge = false;   // the walk (if any) stops with the view; Calatoria keeps where it is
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

            // the names of the places, under them, each on a small band like the place's name at the top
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
                if (l.mic) m_Mici.Add(l.id);
                m_Etichete[l.id] = (b, e);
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
                : $"Aici: {Aici?.nume}. Merg pe jos.");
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

            // the place under the mouse, and the group's, a little brighter
            foreach (var kv in m_Etichete)
            {
                bool aprins = kv.Key == m_Sub || (m_Plan != null && kv.Key == m_Plan.spre.id);
                float stins = aprins || !m_Mici.Contains(kv.Key) || kv.Key == (LoculGrupului ?? start) ? 1f : 0.72f;
                kv.Value.text.color = aprins ? new Color(1f, 0.96f, 0.8f) : new Color(1f, 0.84f, 0.5f, stins);
                kv.Value.banda.color = aprins ? new Color(1.25f, 1.2f, 1.05f) : new Color(1f, 1f, 1f, stins);
                kv.Value.banda.transform.localScale = Vector3.one * (aprins ? 1.08f : 1f);
            }
            if (m_Tinta.gameObject.activeSelf)
                m_Tinta.anchoredPosition = new Vector2(m_Plan.spre.poz.x, -m_Plan.spre.poz.y + 34f + 4f * Mathf.Sin(Time.time * 3f));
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

        TextMeshProUGUI m_CardTitlu, m_CardText;
        readonly List<(Image icon, TextMeshProUGUI text)> m_CardRanduri = new List<(Image, TextMeshProUGUI)>();
        RectTransform m_BtnPorneste, m_BtnInchide;
        TextMeshProUGUI m_BtnPornesteText;
        Plan m_Plan, m_Arata;
        Loc m_CardLoc;

        void CardGol()
        {
            var f = Ui.Imagine("Cardul locului", m_Fise, m_Tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.4f;
            m_Card = f.rectTransform;
            m_CardGrup = f.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Card, Vector2.zero, new Vector2(0f, 1f), new Vector2(430f, 300f), Vector2.zero);
            m_CardTitlu = Ui.Umbra(Ui.Text("Titlu", m_Card, "", 24f, Auriu, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu));
            m_CardText = Ui.Text("Text", m_Card, "", 18f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_CardText.fontStyle = FontStyles.Italic;
            for (int i = 0; i < 4; i++)
            {
                var ic = Ui.Imagine("Iconita", m_Card, null);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var tx = Ui.Text("Rand", m_Card, "", 19f, Crem, TextAlignmentOptions.MidlineLeft, m_Tema.font);
                tx.richText = true;
                m_CardRanduri.Add((ic, tx));
            }
            m_BtnPorneste = Buton(m_Card, "Pornește", m_Tema.iconPeJos, out m_BtnPornesteText, () => Porneste());
            m_BtnInchide = Buton(m_Card, "Închide", null, out _, () => InchideCardul());
            // at the garrison's bridge: the other choice, the detour (decided by the author)
            m_BtnOcolis = Buton(m_Card, "Pe ocoliș", m_Tema.iconPeJos, out _, () =>
            {
                var b = m_CardLoc != null ? BarieraLa(m_CardLoc) : null;
                var spre = b != null ? Gaseste(b.ocolis) : null;
                if (spre != null) ArataCardul(spre);
            });
            m_Card.gameObject.SetActive(false);
        }

        // a button on the blue band, as "Înapoi"
        RectTransform Buton(Transform parinte, string text, Sprite icon, out TextMeshProUGUI t, Action clic)
        {
            var im = Ui.Imagine("Buton " + text, parinte, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = m_Tema.banda != null ? 2.2f : 1.4f;
            var rt = im.rectTransform;
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", rt, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 24f), new Vector2(50f, 0f));
            }
            t = Ui.Umbra(Ui.Text("Text", rt, text, 21f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform, 2f, 2f);
            t.rectTransform.offsetMin = new Vector2(icon != null ? 80f : 44f, t.rectTransform.offsetMin.y);
            t.rectTransform.offsetMax = new Vector2(-44f, t.rectTransform.offsetMax.y);
            var lm = LaMouse.Buton(rt.gameObject, 1.04f);
            lm.intra += () => im.color = new Color(1.2f, 1.15f, 1.05f);
            lm.iese += () => im.color = Color.white;
            lm.clic += () => clic?.Invoke();
            return rt;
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
            float h = Mathf.Max(30f, tx.GetPreferredValues(text, latime - 70f, 200f).y + 4f);
            Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(28f, 28f), new Vector2(26f, -y - h / 2f));
            Ui.Pune(tx.rectTransform, Vector2.up, new Vector2(0f, 1f), new Vector2(latime - 70f - 26f, h), new Vector2(62f, -y));
            y += h + 4f;
        }

        /// <summary>A click on a place: going in where the group is, else the way there.</summary>
        public void Clic(TintaSat t)
        {
            if (Merge || t == null) return;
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
                if (string.IsNullOrEmpty(l.vedere)) ui.Mesaj(l.nume, "Sunteți aici. Încă nu se poate intra.");
                else SatNavigare.Instanta.Mergi(l.vedere);
                return;
            }
            ArataCardul(l);
        }

        void ArataCardul(Loc l)
        {
            m_CardLoc = l;
            m_Arata = Planifica(l);
            SatNavigare.Instanta.interfata?.Fisa(null, null);
            const float latime = 460f, px = 30f;
            float y = 26f;
            m_CardTitlu.text = l.nume;
            var mt = m_CardTitlu.GetPreferredValues(l.nume, latime - 2 * px, 100f);
            Ui.Pune(m_CardTitlu.rectTransform, Vector2.up, Vector2.up, new Vector2(latime - 2 * px, mt.y + 4f), new Vector2(px, -y));
            y += mt.y + 6f;
            var bariera = BarieraLa(l);
            var ocolita = bariera == null ? OcolesteBariera(l) : null;
            m_CardText.text = (l.descriere ?? "")
                + (bariera != null ? $"\n<color=#{Culoare(Rosu)}>{bariera.text}</color>" : "")
                + (ocolita != null ? $"\n<color=#{Culoare(Rosu)}>Drumul mare e închis la {Gaseste(ocolita.loc)?.nume ?? "pod"}: drumul arătat e ocolișul. Ca să treceți pe drumul mare, mergeți la pod.</color>" : "");
            var md = m_CardText.GetPreferredValues(m_CardText.text, latime - 2 * px, 300f);
            Ui.Pune(m_CardText.rectTransform, Vector2.up, Vector2.up, new Vector2(latime - 2 * px, md.y + 4f), new Vector2(px, -y));
            y += md.y + 14f;

            var p = m_Arata;
            if (p == null)
            {
                Rand(0, null, $"<color=#{Culoare(Stins)}><i>Nu e drum până acolo.</i></color>", ref y, latime);
                for (int i = 1; i < 4; i++) Rand(i, null, null, ref y, latime);
            }
            else
            {
                int membri = Grupul.Membri.Count;
                // on the road from setting out (at night they wait for the dawn), and how much of it walking
                string pornire = p.pornire > p.acum + 0.01f ? $"Porniți {Ziua(p.pornire, p.acum)} în zori, la {Ora(p.pornire)}. " : "";
                string mers = p.Nopti > 0 ? $" ({Cate(Mathf.RoundToInt(p.oreMers), "oră", "ore")} de mers)" : "";
                Rand(0, m_Tema.iconPeJos, $"{pornire}<b>{Durata(p.sosire - p.pornire)}</b> de drum, pe jos{mers}", ref y, latime);
                Rand(1, m_Tema.iconHarta, $"Ajungeți {Ziua(p.sosire, p.acum)} pe la {Ora(p.sosire)}", ref y, latime);
                if (p.Nopti == 0)
                {
                    Rand(2, m_Tema.iconCort, "Ajungeți înainte de noapte.", ref y, latime);
                    Rand(3, m_Tema.iconRatii, $"Nu trebuie rații pe drum (aveți {Grupul.Ratii}).", ref y, latime);
                }
                else
                {
                    Rand(2, m_Tema.iconCort, $"{Cate(p.Nopti, "noapte", "nopți")} în tabără, pe drum", ref y, latime);
                    bool ajung = Grupul.Ratii >= p.Ratii;
                    string r = $"{Cate(p.Ratii, "rație", "rații")} ({Cate(p.Nopti, "noapte", "nopți")} × {membri}); aveți {Grupul.Ratii}";
                    if (!ajung) r = $"<color=#{Culoare(Rosu)}>{r}: nu ajung!</color>";
                    Rand(3, m_Tema.iconRatii, r, ref y, latime);
                }
            }
            y += 10f;
            m_BtnPorneste.gameObject.SetActive(p != null);
            m_BtnPornesteText.text = bariera != null ? "Atacați garnizoana" : "Pornește";
            m_BtnOcolis.gameObject.SetActive(bariera != null && Gaseste(bariera.ocolis) != null);
            if (bariera != null)
            {
                // two ways at the bridge: attack the garrison, or the detour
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
            return d.rectTransform;
        }

        // the dots of the way (faint on the card, whole once set out) and the night's stops
        void ArataCalea(Plan p, bool pornit)
        {
            if (m_Strat == null) return;
            int n = 0;
            if (p != null)
            {
                const float pas = 17f;
                int cate = Mathf.Max(2, Mathf.FloorToInt(p.lungime / pas));
                for (int i = 1; i < cate; i++)
                {
                    if (n >= m_Puncte.Count) m_Puncte.Add(Punct());
                    var d = m_Puncte[n++];
                    d.gameObject.SetActive(true);
                    var poz = PeCale(p.puncte, (float)i / cate);
                    Ui.Pune(d.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(9f, 9f), new Vector2(poz.x, -poz.y));
                    d.color = new Color(0.1f, 0.06f, 0.03f, pornit ? 0.85f : 0.55f);
                    d.transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.9f, 0.62f, pornit ? 1f : 0.6f);
                }
            }
            for (int i = n; i < m_Puncte.Count; i++) m_Puncte[i].gameObject.SetActive(false);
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
                    if (k >= m_Popasuri.Count) m_Popasuri.Add(Popas());
                    var r = m_Popasuri[k++];
                    r.gameObject.SetActive(true);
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
            for (int i = k; i < m_Popasuri.Count; i++) m_Popasuri[i].gameObject.SetActive(false);
            m_Plan = p;
            m_Tinta.gameObject.SetActive(p != null);
            m_Tinta.SetAsLastSibling();
            m_Indicator.SetAsLastSibling();
        }

        // ---------------------------------------------------------------- the walk

        void Porneste()
        {
            if (Merge || m_CardLoc == null) return;
            var p = Planifica(m_CardLoc);   // anew: the hour may have moved since the card opened
            if (p == null) return;
            m_Card.gameObject.SetActive(false);
            StartCoroutine(Pleaca(p));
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
            Merge = true;
            ArataCalea(p, true);
            SatNavigare.Instanta.ambianta?.Pasi(false);
            var mz = Momentul;
            // at night, they wait at the place for the dawn
            if (mz != null && p.pornire > mz.OraTotala + 0.01f)
            {
                mz.AvanseazaOra(p.pornire - mz.OraTotala, 1.6f);
                while (mz.OraSeMisca) yield return null;
            }
            JurnalulDrumului.Scrie($"Ați pornit din {Aici?.nume} spre {p.spre.nume}.");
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
            if (Calatoria.Rezultat != null)
            {
                SatNavigare.Instanta.interfata?.Mesaj("După luptă", Calatoria.Rezultat);
                Calatoria.Rezultat = null;
            }
            while (!Calatoria.Ajuns)
            {
                if (InterfataSat.FereastraDeschisa)
                {
                    yield return null;   // the book or the inventory open: the walk waits
                    continue;
                }
                if (Calatoria.LaTabara)
                {
                    // dusk: the night's camp (the fire, the supper, the wounds, the stories), then the night passes
                    var tab = TaberaNoptii.Arata(SatNavigare.Instanta.interfata, 1);
                    while (!tab.Gata) yield return null;
                    if (mz != null)
                    {
                        mz.AvanseazaOra(Calatoria.Zori(mz.OraTotala) - mz.OraTotala, secundeNoapte);
                        while (mz.OraSeMisca) yield return null;
                    }
                    yield return tab.Iesi();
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
            Calatoria.Termina();
            PuneIndicatorul(p.spre.poz);
            Merge = false;
            ArataCalea(null, false);
            Povestea.Pune("ajuns_" + p.spre.id);   // the story knows where the group has been (the missions)
            var plecati = Grupul.LaSosire(p.spre.id);   // who came only this far goes home (Roderick and Bram, at the hamlet)
            var bar = BarieraLa(p.spre);
            if (bar != null)
            {
                yield return LaBariera(bar);
                yield break;
            }
            string sosire = string.IsNullOrEmpty(p.spre.vedere) ? "Ați ajuns." : "Ați ajuns. Un clic pe loc: intrați.";
            if (plecati.Count > 0)
            {
                string cine = plecati.Count == 1 ? plecati[0] : string.Join(", ", plecati.Take(plecati.Count - 1)) + " și " + plecati[plecati.Count - 1];
                sosire += $"\n{cine} {(plecati.Count == 1 ? "se întoarce" : "se întorc")} acum la Baum, să-l apere dacă vin orcii de la pod.";
                JurnalulDrumului.Scrie($"{cine} {(plecati.Count == 1 ? "s-a întors" : "s-au întors")} la Baum.");
            }
            SatNavigare.Instanta.interfata?.Mesaj(p.spre.nume, sosire);
        }

        /// <summary>At the garrison's bridge (decided by the author): attack, pay the toll (TODO), or the detour.</summary>
        IEnumerator LaBariera(Bariera b)
        {
            var e = new Calatoria.Eveniment { id = "bariera_" + b.nod, titlu = b.titlu, text = b.text };
            e.optiuni.Add(new Calatoria.Optiune { text = "Atacați garnizoana", efecte = "lupta=" + b.lupta, urmare = "Scoateți armele. Orcii sar de lângă foc." });
            if (b.taxa > 0)
                e.optiuni.Add(new Calatoria.Optiune
                {
                    text = $"Plătiți taxa ({Cate(b.taxa, "monedă", "monede")}; TODO, provizoriu)", cere = $"monede={b.taxa}",
                    efecte = $"monede=-{b.taxa};semn={b.liber}",
                    urmare = "Orcul cel mare numără monedele de două ori, mormăie și ridică bariera. Treceți pe sub privirile lor.",
                });
            e.optiuni.Add(new Calatoria.Optiune { text = "Plecați pe ocoliș", efecte = "spre=" + b.ocolis });
            e.optiuni.Add(new Calatoria.Optiune { text = "Mai așteptați" });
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
                Calatoria.Lupta(lupta, gameObject.scene.name, b.teren, b.liber,
                    "Garnizoana e învinsă: podul e liber, iar drumul mare spre sătuc e deschis.",
                    "Orcii v-au respins de la pod. Ați scăpat răniți, pe malul vostru (TODO: ce se întâmplă la o înfrângere, de hotărât).");
                yield break;
            }
            if (b.Deschisa)
            {
                SatNavigare.Instanta.interfata?.Mesaj(Gaseste(b.loc)?.nume ?? "Podul", "Podul e liber: drumul mare spre sătuc e deschis.");
                yield break;
            }
            if (ales != null && !string.IsNullOrEmpty(ales.efecte) && ales.efecte.StartsWith("spre="))
            {
                var spre = Gaseste(ales.efecte.Substring(5));
                if (spre != null) ArataCardul(spre);
            }
        }

        /// <summary>A click on the marker while the group walks: the road seen up close (decided by the author).</summary>
        public void DeAproape()
        {
            if (!Calatoria.Activa || Calatoria.LaTabara) return;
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
