using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>What one of the group does at the night's camp: an ordinary chore, or one of his two camp abilities.</summary>
    public enum Treaba
    {
        Lemne, Straja, Odihna,
        VorbaBuna, UltimulDeStraja,      // Vale
        Oblojirea, Musetel,              // Elian
        LaCeaun, Iscoada,                // Finn
        Vanatoarea, Urmele,              // Kaia and Ember
        Povestea, StrajaVeteranului,     // Roderick
        Nicovala, Ascutirea,             // Bram
    }

    /// <summary>
    /// The rules of the night's camp (jocul_nou.md, „Tabăra de noapte”, decided by the author): every evening each one
    /// of the group does one thing, an ordinary chore (wood, the watch, rest) or one of his two camp abilities, chosen
    /// in the camp's panel; then the rations (one each), then the night and the morning. What it leaves for the next
    /// day (ready for a fight, courage, sharpened blades, tiredness) holds until the next camp. All the numbers are
    /// PROVISIONAL (proposed by Claude, to be decided by the author).
    /// </summary>
    public static partial class TreburiTabara
    {
        // ---------------------------------------------------------------- the numbers (PROVISIONAL)

        public const int OdihnaCuFoc = 3, OdihnaFaraFoc = 1;     // health back to one who rests
        public const int DormMaiBine = 1;                        // more for each one resting, while Vale keeps the last watch
        public const int Oblojire = 6, OblojireCuFoc = 2;        // Elian's Oblojirea, to each
        // hungry (chosen by the author, 23 December 2026: gradually, over three nights): each night the health below and no
        // rest; from the second in a row he is tired too; from the third Oblojirea no longer helps him
        public const int Flamand = 3;                            // health lost going to sleep hungry (never below 1)
        public const int FlamandObosit = 2, FlamandNeoblojit = 3;   // from which night in a row
        public const int OdihnaArmura = 1;                       // armour back to one who rests by the fire
        public const float MarsOre = 2f;                         // at dusk, no further than this from the end: camp or march on
        public const int LupiPadure = 3, LupiDeschis = 2;        // how many wolves come at night
        public const int RanaUrataPeNoapte = 2, NoptiRanaUrata = 2;   // bleeding or poison carried out of a fight
        public const int RanaUrataInLupta = 2;                   // the wound it opens the next fights with (2, then 1)
        public const int NoptiRanaGrea = 2;                      // a heavy wound, after a fall (its aim: Socoteala.RanaGreaPrecizie)
        public const float AtacPadure = 0.20f, AtacPodis = 0.15f, AtacDeschis = 0.10f;   // a night attack, with nobody on watch
        public const float AtacFaraFoc = 2f, AtacPloaie = 0.8f;  // without a fire the beasts find the camp more easily
        public const float PazaScade = 0.45f;                    // each point of watch multiplies the chance by this
        public const int PregatitiPrecizie = 10, PregatitiRunde = 2;  // not caught unprepared: aim, the first rounds
        public const int CurajPrecizie = 5;                      // Roderick's story: aim and critical, the whole of the next day's fights
        public const int AscutitDauna = 20;                      // Bram's Ascuțirea: damage in percent, the next day
        public const int ObositPrecizie = 10;                    // a night on watch: aim less the next day

        // ---------------------------------------------------------------- what each one can do

        public class Info
        {
            public string nume, cum, icon;
            public bool abilitate;
            public int paza;          // how much it watches over the camp (0 = not at all)
            public bool odihneste;    // he rests (health back, tiredness gone)
            public bool vegheaza;     // awake at night: tired the next day
        }

        [Uitat("a table")] public static readonly Dictionary<Treaba, Info> Toate = new Dictionary<Treaba, Info>
        {
            [Treaba.Lemne] = new Info { nume = "Adună lemne", icon = "Lemne", cum = "Adună lemne pentru foc înainte de întuneric. Fără foc, odihna e mai slabă, iar fiarele găsesc tabăra mai ușor." },
            [Treaba.Straja] = new Info { nume = "Stă de strajă", icon = "Straja", paza = 1, vegheaza = true, cum = "Veghează o parte din noapte: scade șansa unui atac. De oboseală, a doua zi țintește mai prost." },
            [Treaba.Odihna] = new Info { nume = "Se odihnește", icon = "Odihna", odihneste = true, cum = $"Își reface puterile, iar o rană mică se vindecă puțin: +{OdihnaCuFoc} viață la foc, +{OdihnaFaraFoc} fără foc. La foc își repară și din armură: +{OdihnaArmura}." },

            [Treaba.VorbaBuna] = new Info { nume = "Vorba bună", icon = "VorbaBuna", abilitate = true, cum = "Vale stă de vorbă la foc cu unul din grup: încrederea lui crește cu 1. Încă un clic pe card: cu altcineva." },
            [Treaba.UltimulDeStraja] = new Info { nume = "Ultimul de strajă", icon = "UltimulDeStraja", abilitate = true, paza = 2, vegheaza = true, cum = $"Vale veghează toată noaptea: tabăra e greu de surprins, iar ceilalți dorm mai bine (+{DormMaiBine} viață la odihnă). El nu se odihnește. De oboseală, a doua zi țintește mai prost." },
            [Treaba.Oblojirea] = new Info { nume = "Oblojirea", icon = "Oblojirea", abilitate = true, cum = $"Elian oblojește rănile tuturor: +{Oblojire} viață fiecăruia (+{OblojireCuFoc} la foc), mult mai mult decât odihna." },
            [Treaba.Musetel] = new Info { nume = "Ceaiul de mușețel", icon = "Musetel", abilitate = true, cum = "Un ceai pentru toți, dimineața: scoate otrava și sângerarea și alungă oboseala." },
            [Treaba.LaCeaun] = new Info { nume = "La ceaun", icon = "LaCeaun", abilitate = true, cum = "Finn gătește din puțin: în seara asta grupul folosește mai puține rații (una mai puțin la fiecare trei)." },
            [Treaba.Iscoada] = new Info { nume = "Iscoada", icon = "Iscoada", abilitate = true, cum = "Finn cercetează împrejurimile: poate găsi monede sau ierburi de leac, ori vede ce e mâine pe drum. Lupta de a doua zi nu mai prinde grupul pe nepregătite." },
            [Treaba.Vanatoarea] = new Info { nume = "Vânătoarea cu Ember", icon = "Vanatoarea", abilitate = true, cum = "Kaia și Ember vânează și aduc carne: rații (3–5 în pădure, 2–4 pe podiș, 1–3 în loc deschis)." },
            [Treaba.Urmele] = new Info { nume = "Citește urmele", icon = "Urmele", abilitate = true, cum = "Kaia citește urmele din jur: arată ce fiare sunt pe drumul de mâine. Dacă ies în cale, nu prind grupul pe nepregătite." },
            [Treaba.Povestea] = new Info { nume = "Povestea de la foc", icon = "Povestea", abilitate = true, cum = "Roderick spune o poveste din anii Străjii: crește încrederea celui mai neîncrezător și dă curaj tuturor a doua zi." },
            [Treaba.StrajaVeteranului] = new Info { nume = "Straja veteranului", icon = "StrajaVeteranului", abilitate = true, paza = 2, vegheaza = true, cum = "Cea mai bună strajă: scade șansa unui atac cât două străji obișnuite. De oboseală, a doua zi țintește mai prost." },
            [Treaba.Nicovala] = new Info { nume = "Nicovala de drum", icon = "Nicovala", abilitate = true, cum = "Bram îndreaptă și cârpește armurile: armura tuturor e din nou întreagă." },
            [Treaba.Ascutirea] = new Info { nume = "Ascuțirea", icon = "Ascutirea", abilitate = true, cum = $"Bram ascute armele tuturor: a doua zi lovesc mai tare (+{AscutitDauna}% daune)." },
        };

        /// <summary>What a chore does, in words (under the saddle's blanket a night without a fire gives back more).</summary>
        public static string Cum(Treaba t) => t == Treaba.Odihna && Animale.ArePatura
            ? Toate[t].cum.Replace($"+{OdihnaFaraFoc} fără foc", $"+{Animale.OdihnaCuPatura} fără foc, sub pătura de șa") : Toate[t].cum;

        /// <summary>Each one's two camp abilities (decided by the author). The archer's: later.</summary>
        [Uitat("a table")] public static readonly Dictionary<string, Treaba[]> Abilitati = new Dictionary<string, Treaba[]>
        {
            ["Vale"] = new[] { Treaba.VorbaBuna, Treaba.UltimulDeStraja },
            ["Fratele Elian"] = new[] { Treaba.Oblojirea, Treaba.Musetel },
            ["Finn"] = new[] { Treaba.LaCeaun, Treaba.Iscoada },
            ["Kaia și Ember"] = new[] { Treaba.Vanatoarea, Treaba.Urmele },
            ["Roderick"] = new[] { Treaba.Povestea, Treaba.StrajaVeteranului },
            ["Bram"] = new[] { Treaba.Nicovala, Treaba.Ascutirea },
        };

        /// <summary>Why he can't do it tonight, though it is his to do (null = he can): one with a heavy wound keeps no
        /// watch.</summary>
        public static string DeCeNu(Grupul.Membru m, Treaba t) =>
            m != null && m.noptiRanaGrea > 0 && Toate[t].paza > 0 ? $"Cu o rană grea nu {(m.fisa.nume.Contains(" și ") ? "pot" : "poate")} sta de strajă. Oblojirea lui Elian o închide." : null;

        /// <summary>What a heavy wound does and how it passes, said on the page at a fight's end.</summary>
        public static string CeERanaGrea => $"Rană grea: −{Socoteala.RanaGreaPrecizie} precizie și nu stă de strajă. Trece cu Oblojirea, cu o noapte în pat sau în {NoptiRanaGrea} nopți.";

        /// <summary>What he can do tonight: the three chores, then his two abilities.</summary>
        public static List<Treaba> Pentru(Grupul.Membru m)
        {
            var l = new List<Treaba> { Treaba.Lemne, Treaba.Straja, Treaba.Odihna };
            if (m?.fisa != null && Abilitati.TryGetValue(m.fisa.nume, out var a)) l.AddRange(a);
            return l;
        }

        // how good each is at gathering wood, 0..3 (PROVISIONAL)
        static readonly Dictionary<string, int> k_Lemne = new Dictionary<string, int>
        {
            ["Vale"] = 2, ["Fratele Elian"] = 1, ["Finn"] = 2, ["Kaia și Ember"] = 2, ["Roderick"] = 2, ["Bram"] = 3,
        };

        public static int PricepereLemne(Grupul.Membru m) => m?.fisa != null && k_Lemne.TryGetValue(m.fisa.nume, out var p) ? p : 1;

        /// <summary>What the land gives: wood (a forest the most), the beasts' chance to come at night.</summary>
        public static (float lemne, float atac, string cum) Locul(string teren) => teren switch
        {
            "padure" => (0.75f, AtacPadure, "în pădure: un braț sau două"),
            "podis" => (0.5f, AtacPodis, "pe podiș: cam un braț"),
            _ => (0.3f, AtacDeschis, "în loc deschis: cel mult un braț"),
        };

        /// <summary>The name to say (Elian without "Fratele").</summary>
        public static string Scurt(string nume) => nume == "Fratele Elian" ? "Elian" : nume;

        // ---------------------------------------------------------------- tomorrow

        /// <summary>Not caught unprepared tomorrow: by any fight (Iscoada), by beasts (Citește urmele).</summary>
        [Salvat] public static bool Pregatiti, PregatitiFiare;

        /// <summary>Courage tomorrow (Roderick's story), sharpened blades (Bram's Ascuțirea).</summary>
        [Salvat] public static bool Curaj, Ascutit;

        /// <summary>Tests: the wolves come tonight, whatever the chance.</summary>
        [Uitat("for tests")] public static bool Fortat;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Pregatiti = PregatitiFiare = Curaj = Ascutit = s_CeaiDimineata = Fortat = false;

        // Elian's tea is for the morning: when the wolves come, it is drunk after the fight
        [Salvat] static bool s_CeaiDimineata;

        /// <summary>The morning after the wolves: the tea made for it, if any (true), takes away the poison, the bleeding and
        /// the tiredness, those of the night's fight too.</summary>
        public static bool CeaiulDeDimineata()
        {
            if (!s_CeaiDimineata) return false;
            s_CeaiDimineata = false;
            BeauCeaiul(Grupul.Membri);
            return true;
        }

        static void BeauCeaiul(IEnumerable<Grupul.Membru> membri)
        {
            foreach (var m in membri)
            {
                m.obosit = m.noptiFlamand >= FlamandObosit;   // (the tiredness of hunger passes only with food)
                m.noptiSangerare = m.noptiOtrava = 0;
                m.ArataRanile();
            }
        }

        /// <summary>A new night's camp: what the last one left for the day is spent.</summary>
        public static void ZiuaTrecuta() => Uita();

        /// <summary>At a fight's start, on one of the group: what last night's camp left on him.</summary>
        public static void LaLupta(Grupul.Membru m, InLupta l, bool fiare)
        {
            if (Pregatiti || (PregatitiFiare && fiare)) l.PuneStare(Efect.Incurajare, PregatitiRunde, PregatitiPrecizie);
            if (m.obosit) l.PuneDePeDrum(Obosit(DeCeObosit(m)));
            if (Curaj) l.PuneDePeDrum(new DePeDrum { fel = FelDrum.Curaj, precizie = CurajPrecizie, critic = CurajPrecizie, deUnde = "din povestea lui Roderick" });
            if (Ascutit) l.PuneDePeDrum(new DePeDrum { fel = FelDrum.ArmeAscutite, atac = AscutitDauna, deUnde = "de mâna lui Bram" });
            PuneRanile(m, l);
        }

        /// <summary>The tiredness, as it is brought into a fight.</summary>
        public static DePeDrum Obosit(string deUnde) => new DePeDrum { fel = FelDrum.Oboseala, precizie = -ObositPrecizie, deUnde = deUnde };

        /// <summary>Where his tiredness comes from: "din strajă".</summary>
        public static string DeCeObosit(Grupul.Membru m) => m.obositDe switch
        {
            Grupul.Oboseala.Foame => "de foame",
            Grupul.Oboseala.Mars => "din marșul de noapte",
            Grupul.Oboseala.Drum => "de drum",
            _ => "din strajă",
        };

        /// <summary>The wounds he carries, at a fight's start. The fight does not start their nights again; only a wound got
        /// in it does (Calatoria.DupaLupta).</summary>
        static void PuneRanile(Grupul.Membru m, InLupta l)
        {
            if (m.noptiRanaGrea > 0) l.PuneDePeDrum(Socoteala.RanaGrea("dintr-o luptă trecută"));
            if (m.noptiSangerare > 0) l.PuneStare(Efect.Sangerare, RanaUrataInLupta, RanaUrataInLupta).purtata = true;
            if (m.noptiOtrava > 0) l.PuneStare(Efect.Otrava, RanaUrataInLupta, RanaUrataInLupta).purtata = true;
        }

        /// <summary>At the night's fight (the wolves on the camp), on one of the group: ready when someone kept watch; when
        /// nobody did, nothing of his own (it is the place he is caught in that costs him: Calatoria.Lupta); his wounds
        /// carried.</summary>
        public static void LaLuptaDeNoapte(Grupul.Membru m, InLupta l, bool surprinsi)
        {
            if (!surprinsi) l.PuneStare(Efect.Incurajare, PregatitiRunde, PregatitiPrecizie);
            PuneRanile(m, l);
        }

        /// <summary>The chance of an attack tonight: by the land, the fire, the rain, the watch, and the zimbrac by the fire.</summary>
        public static float SansaAtac(string teren, bool foc, bool ploua, int paza) =>
            Locul(teren).atac * (foc ? 1f : AtacFaraFoc) * (ploua ? AtacPloaie : 1f) * Mathf.Pow(PazaScade, paza) * Animale.FactorAtac(foc);

        public static int Paza(IEnumerable<Treaba> treburi) => treburi.Sum(t => Toate[t].paza);

        /// <summary>The rations needed tonight: one each, fewer while Finn cooks.</summary>
        public static int RatiiNecesare(int membri, bool laCeaun) => membri - (laCeaun ? membri / 3 : 0);   // (one less for every three, as the card says)

        /// <summary>How many eat tonight from <paramref name="ratii"/> rations: one each; what Finn cooks goes further,
        /// but only out of what there is (from nothing, nobody eats).</summary>
        public static int Satui(int membri, int ratii, bool laCeaun)
        {
            int trebuie = RatiiNecesare(membri, laCeaun);
            return ratii >= trebuie ? membri : Mathf.Max(0, ratii) * membri / Mathf.Max(1, trebuie);
        }

        /// <summary>Who goes to sleep hungry tonight: the rations go first to those who were hungry last night (the
        /// longest first), then to the others as they stand in the group.</summary>
        public static List<Grupul.Membru> Flamanzi(IEnumerable<Grupul.Membru> membri, bool laCeaun)
        {
            var l = membri.OrderByDescending(m => m.noptiFlamand).ToList();   // (stable: the group's order is kept)
            return l.Skip(Satui(l.Count, Grupul.Ratii, laCeaun)).ToList();
        }

        /// <summary>Is it said of more than one of them? ("Kaia și Ember" are two.)</summary>
        public static bool MaiMulti(IEnumerable<Grupul.Membru> membri) => membri.Skip(1).Any() || membri.Any(m => m.fisa.nume.Contains(" și "));
        static bool MaiMulti(Grupul.Membru m) => m.fisa.nume.Contains(" și ");

        /// <summary>Names one after another: "Vale, Elian și Finn"; "Kaia, Ember și Finn".</summary>
        public static string Nume(IEnumerable<Grupul.Membru> membri)
        {
            var l = membri.SelectMany(m => Scurt(m.fisa.nume).Split(new[] { " și " }, System.StringSplitOptions.None)).ToList();
            return l.Count < 2 ? string.Concat(l) : string.Join(", ", l.Take(l.Count - 1)) + " și " + l[l.Count - 1];
        }

        // ---------------------------------------------------------------- the night

        public class Noapte
        {
            public readonly List<string> linii = new List<string>();     // how the night went
            public int foc, noaptea, dimineata;                          // which of them is the fire's; where the night begins, and the morning
            public readonly List<string> maine = new List<string>();     // what it leaves for tomorrow
            public readonly List<string> jurnal = new List<string>();    // for the journal of the road
            public bool arde, atac, surprinsi;
            public int lupi;   // the wolves coming to the camp (a fight, when atac)
            public Grupul.Membru inSa;   // who sleeps in the saddle tomorrow, after his watch
        }

        static string Verde(string s) => $"<color=#8CF273>{s}</color>";
        static string Rosu(string s) => $"<color=#FF735C>{s}</color>";

        /// <summary>
        /// The night, in order: before dark the wood, the hunt and the scouting; the fire; the supper; the abilities at
        /// the fire; the night (an attack, perhaps); the rest; the morning (the tea). Changes the group. A named stop
        /// (<paramref name="popas"/>) changes one of its rules (TreburiTabara.Popasul.cs). <paramref name="vorbaCu"/>: with whom
        /// Vale talks at the fire (null: with the one who trusts him least).
        /// </summary>
        public static Noapte Treci(IReadOnlyDictionary<Grupul.Membru, Treaba> t, string teren, bool ploua, int ziuaMaine, Calatoria.LocDePopas popas = null, string vorbaCu = null, string dinRucsac = null)
        {
            var n = new Noapte();
            var membri = t.Keys.ToList();
            bool Are(Treaba x) => t.Values.Contains(x);
            string N(Grupul.Membru m) => Scurt(m.fisa.nume);
            // his trust rises by one, if it still can on this road: what is said of it, and what it opens in a fight
            var deschise = new List<(Grupul.Membru cine, string ce)>();
            string Creste(Grupul.Membru m)
            {
                if (!Grupul.CresteDeDrum(m.fisa.nume)) return GrupulPeDrum.RandPlafon(m.fisa.nume, true);
                if (GrupulPeDrum.Deschis(m.fisa.nume) is { } nou) deschise.Add((m, nou));
                return Verde(GrupulPeDrum.RandIncredere(m.fisa.nume, true));
            }
            // the thing chosen for tonight is this one and does something: it is used up (TreburiTabara.Rucsac.cs)
            bool Foloseste(string id, bool face)
            {
                if (dinRucsac != id || !face || Ratia.Cate(id) <= 0) return false;
                Ratia.Adauga(id, -1);
                return true;
            }

            // before dark: the wood
            LaSosire(n, popas);
            foreach (var kv in t.Where(kv => kv.Value == Treaba.Lemne))
            {
                int brate = LemneAdunate(kv.Key, teren, popas);
                Grupul.Lemne += brate;
                n.linii.Add(brate > 0 ? $"{N(kv.Key)} {(MaiMulti(kv.Key) ? "au" : "a")} adunat lemne pentru foc. {Verde($"+{HartaSectorului.Cate(brate, "braț", "brațe")} de lemne")}" : $"{N(kv.Key)} {(MaiMulti(kv.Key) ? "n-au" : "n-a")} găsit lemne uscate pe aici.");
            }
            // the hunt with Ember
            if (Are(Treaba.Vanatoarea))
            {
                int r = teren == "padure" ? Random.Range(3, 6) : teren == "podis" ? Random.Range(2, 5) : Random.Range(1, 4);
                string ce = r >= 4 ? "un căprior" : r >= 2 ? "doi iepuri" : "o potârniche";
                Grupul.Ratii += r;
                n.linii.Add($"Kaia și Ember s-au întors cu {ce}. {Verde($"+{HartaSectorului.Cate(r, "rație", "rații")}")}");
                n.jurnal.Add($"Kaia și Ember au adus {ce}");
            }
            // the scouting, the tracks: tomorrow foreseen
            if (Are(Treaba.Iscoada))
            {
                Pregatiti = true;
                float z = Random.value;
                if (z < 0.35f)
                {
                    int bani = Random.Range(3, 9);
                    Grupul.Monede += bani;
                    n.linii.Add($"Finn s-a întors din iscoadă cu o pungă uitată lângă o piatră de hotar. {Verde($"+{bani} monede")}");
                }
                else if (z < 0.6f)
                {
                    var cel = membri.Where(m => m.Viu).OrderBy(m => (float)m.viata / m.ViataMax).First();
                    int inainte = cel.viata;
                    bool leac = cel.noptiOtrava > 0 || cel.noptiSangerare > 0;   // (used up on him even with his life full)
                    cel.viata = Mathf.Min(cel.ViataMax, cel.viata + 3);
                    if (cel.noptiOtrava > 0) cel.noptiOtrava = 0;
                    else if (cel.noptiSangerare > 0) cel.noptiSangerare = 0;
                    cel.ArataRanile();
                    n.linii.Add($"Finn a găsit ierburi de leac{(cel.viata == inainte && !leac ? ", dar nimeni n-are nevoie de ele" : cel.fisa.nume == "Finn" ? " și și-a oblojit rana cu ele" : $" și i le-a pus pe rană {(cel.fisa.nume.StartsWith("Kaia") ? "Kaiei" : "lui " + N(cel))}")}.{(cel.viata > inainte ? " " + Verde($"+{cel.viata - inainte} viață") : "")}");
                }
                else
                {
                    var e = Calatoria.Prevede(ziuaMaine, "văzut de Finn, în iscoadă");
                    n.linii.Add(!Calatoria.Activa ? "Finn a dat ocol locului și n-a văzut nimic nou." : e != null ? $"Finn a urcat pe un deal și a văzut ce e mâine pe drum: {Calatoria.CeSeVede(e)}." : "Finn a urcat pe un deal: drumul de mâine pare liber.");
                }
                n.maine.Add("Lupta de mâine nu prinde grupul pe nepregătite (iscoada lui Finn).");
            }
            if (Are(Treaba.Urmele))
            {
                PregatitiFiare = true;
                var e = Calatoria.Prevede(ziuaMaine, "citit de Kaia în urme", true);
                n.linii.Add(Calatoria.CuFiare(e) ? $"Kaia a găsit urme proaspete pe drumul de mâine{(e.Cand.ContainsKey("vazut") ? ", lângă " : ": ")}{Calatoria.CeSeVede(e)}." : Calatoria.Activa ? "Kaia n-a găsit urme de fiare pe drumul de mâine." : "Kaia n-a găsit urme de fiare prin preajmă.");
                n.maine.Add("Fiarele nu prind grupul pe nepregătite (urmele citite de Kaia).");
            }

            // the fire
            Focul(n, popas);
            n.foc = n.linii.Count - 1;   // (the fire's own row is the last it writes)

            // the supper: where nothing grows to graze on, the zimbrac puts his nose in the saddlebags before anybody
            int damb = Mathf.Min(Animale.DinDesagi(teren), Grupul.Ratii);
            Grupul.Ratii -= damb;
            bool ceaun = Are(Treaba.LaCeaun);
            var flamand = Flamanzi(membri, ceaun);
            int satui = membri.Count - flamand.Count;
            int mancat = Calatoria.Tabara(RatiiNecesare(membri.Count, ceaun), damb);
            foreach (var m in membri) m.noptiFlamand = flamand.Contains(m) ? m.noptiFlamand + 1 : 0;
            string minus = Rosu($"−{HartaSectorului.Cate(mancat, "rație", "rații")}");
            if (satui == 0) n.linii.Add(Rosu("Nu mai avem nimic de mâncare."));
            else if (ceaun) n.linii.Add($"Finn a gătit la ceaun din puțin: {HartaSectorului.Cate(mancat, "rație", "rații")} pentru {(satui == 1 ? "un om" : HartaSectorului.Cate(satui, "om", "oameni"))}. {minus}");
            else n.linii.Add($"{(n.arde ? "Cina în jurul focului" : "Cina pe întuneric, fără foc")}{(flamand.Count > 0 ? $", doar pentru {satui} din {membri.Count}" : "")}. {minus}");
            // those left hungry, by how many nights in a row (what it costs grows with them)
            foreach (var g in flamand.GroupBy(m => m.noptiFlamand).OrderByDescending(g => g.Key))
            {
                bool unul = !MaiMulti(g);
                string cat = g.Key == 1 ? $"se culcă {(unul ? "flămând" : "flămânzi")}" : $"{(unul ? "e flămând" : "sunt flămânzi")} a {(g.Key == 2 ? "doua" : g.Key == 3 ? "treia" : g.Key + "-a")} noapte la rând";
                n.linii.Add(Rosu($"{Nume(g)} {cat}: −{Flamand} viață și nicio odihnă{(g.Key >= FlamandObosit ? ", iar mâine " + (unul ? "e obosit" : "sunt obosiți") : "")}."));
            }
            if (flamand.Count > 0) n.jurnal.Add($"{Nume(flamand)} {(MaiMulti(flamand) ? "s-au culcat flămânzi" : "s-a culcat flămând")}");
            if (damb > 0) n.linii.Add($"În pădure, {Animale.Zimbrac} n-a avut ce paște și și-a băgat botul în desagi. {Rosu($"−{HartaSectorului.Cate(damb, "rație", "rații")}")}");
            Grupul.Membru Ranit() => CuAlifia(membri.Where(m => m.Viu && m.noptiFlamand < FlamandNeoblojit).Select(m => (m, m.viata, m.noptiRanaGrea > 0)));
            // the word given to some of them, broken tonight (the ointment comes after, but whoever gets it is tended too)
            var calcate = GrupulPeDrum.Calca(t, flamand.Count, popas, dinRucsac == "alifie" && Ratia.Cate("alifie") > 0 ? Ranit() : null);
            var gusta = CuMierea(t, vorbaCu);
            if (Foloseste("miere", gusta != null)) n.linii.Add($"{(satui > 0 ? "După cină" : "În loc de cină")}, câte o lingură de miere. {Creste(gusta)}");

            // the abilities at the fire
            if (Are(Treaba.Oblojirea))
            {
                int cat = Oblojire + (n.arde ? OblojireCuFoc : 0) + Mathf.RoundToInt(Regula(popas, "oblojire")), tot = 0;
                var slabiti = membri.Where(m => m.Viu && m.noptiFlamand >= FlamandNeoblojit).ToList();
                var inchise = membri.Where(m => m.noptiRanaGrea > 0 && !slabiti.Contains(m)).ToList();   // the heavy wounds it closes
                foreach (var m in membri.Where(m => m.Viu && !slabiti.Contains(m)))
                {
                    m.noptiRanaGrea = 0;
                    int inainte = m.viata;
                    m.viata = Mathf.Min(m.ViataMax, m.viata + cat);
                    tot += m.viata - inainte;
                }
                string grele = inchise.Count == 0 ? "" : $"; {(inchise.Count == 1 ? "rana grea s-a închis" : "rănile grele s-au închis")}: {Nume(inchise)}";
                if (tot > 0 || grele != "") n.linii.Add($"Elian a oblojit rănile {(slabiti.Count > 0 ? "celorlalți" : "tuturor")}{grele}.{(tot > 0 ? " " + Verde($"+{tot} viață în total") : "")}");
                else if (slabiti.Count == 0) n.linii.Add("Elian și-a pregătit pansamentele, dar n-a avut ce obloji.");
                if (slabiti.Count > 0) n.linii.Add(Rosu($"{Nume(slabiti)} {(MaiMulti(slabiti) ? "sunt prea slăbiți" : "e prea slăbit")} de foame: oblojirea nu mai ajută."));
            }
            var ranit = Ranit();   // (after Elian's own tending)
            if (Foloseste("alifie", ranit != null)) n.linii.Add(Unge(ranit));
            if (Are(Treaba.VorbaBuna))
            {
                var cu = membri.Find(m => m.fisa.nume == vorbaCu && vorbaCu != "Vale") ?? GrupulPeDrum.CelMaiNeincrezator(membri);
                if (cu != null)
                {
                    n.linii.Add($"Vale a stat de vorbă cu {Scurt(cu.fisa.Persoana)} la foc. {Creste(cu)}");
                }
            }
            if (Are(Treaba.Povestea))
            {
                var cel = GrupulPeDrum.CelMaiNeincrezator(membri.Where(m => t[m] != Treaba.Povestea));   // (not the one who tells it)
                Curaj = true;
                n.linii.Add($"Roderick a povestit despre iernile de la Strajă. {Verde("(curaj pentru mâine)")}");
                if (cel != null)
                {
                    n.linii.Add($"{N(cel)} {(MaiMulti(cel) ? "au" : "a")} ascultat cu ochii mari. {Creste(cel)}");
                }
                n.maine.Add($"Curaj: toți țintesc mai bine în luptele de mâine (+{CurajPrecizie} precizie, +{CurajPrecizie}% critic).");
            }
            // (right after the talks that brought it, not after somebody else's work)
            foreach (var g in deschise.GroupBy(x => x.ce, x => x.cine)) n.linii.Add($"{Nume(g)}, de acum, în luptă: {g.Key}.");
            if (Are(Treaba.Nicovala))
            {
                foreach (var m in membri) m.armura = Mathf.Max(m.armura, m.ArmuraMax);
                n.linii.Add($"Bram a bătut armurile pe nicovala de drum: sunt din nou întregi. {Verde("(armura refăcută)")}");
            }
            if (Are(Treaba.Ascutirea))
            {
                Ascutit = true;
                n.linii.Add("Bram a ascuțit toate armele până după miezul nopții.");
                n.maine.Add($"Armele ascuțite: toți lovesc mai tare mâine (+{AscutitDauna}% daune).");
            }

            // the night: the beasts, perhaps
            n.noaptea = n.linii.Count;
            int paza = Paza(t.Values);
            float sansa = SansaAtac(teren, n.arde, ploua, paza, popas);
            bool lumanare = Foloseste("lumanari", CuLumanarea(t.Values, sansa));
            if (lumanare) sansa = SansaAtac(teren, n.arde, ploua, paza + LumanarePaza, popas);
            // only wolves, for now (decided by the author); the fight comes after the panel
            n.atac = Random.value < sansa || Fortat;
            Fortat = false;
            bool surprinsi = n.atac && PazaLa(paza, popas) == 0 && !Animale.DambLaFoc(n.arde);
            n.surprinsi = surprinsi;
            if (n.atac)
            {
                if (DinApa(n, popas, "Înainte de culcare")) n.noaptea = n.linii.Count;   // (still the evening's)
                n.lupi = teren == "padure" ? LupiPadure : LupiDeschis;
                if (!surprinsi && paza == 0 && PazaLa(0, popas) > 0) n.linii.Add(Rosu($"Noaptea, {n.lupi} lupi se apropie de tabără. Câinii stânei i-au simțit primii: toți treji, cu armele în mână!"));
                else if (!surprinsi && paza == 0)
                {
                    n.linii.Add(Rosu($"Noaptea, {Animale.Zimbrac} a pufnit și a bătut din copită: {n.lupi} lupi dădeau târcoale taberei. Ne-a dat de veste la timp: toți treji, cu armele în mână!"));
                    n.jurnal.Add($"{Animale.Zimbrac} a dat de veste la timp");
                }
                else if (!surprinsi)
                {
                    var straja = t.Where(kv => Toate[kv.Value].paza > 0).Select(kv => kv.Key).ToList();
                    n.linii.Add(Rosu($"Noaptea, {n.lupi} lupi se apropie de tabără. {Nume(straja)} i-{(MaiMulti(straja) ? "au" : "a")} văzut la timp: toți treji, cu armele în mână!"));
                }
                else n.linii.Add(Rosu($"Noaptea, {n.lupi} lupi cad peste tabăra adormită! Nimeni n-a stat de strajă."));
            }
            if (lumanare) n.linii.Add("Lumânările au ars în felinar, una după alta: straja a văzut mai departe.");
            if (Animale.AreZimbrac && !n.arde) n.linii.Add($"Fără foc, {Animale.Zimbrac} n-a stat locului toată noaptea{(surprinsi ? ": nu l-a mai luat nimeni în seamă" : "")}.");
            DupaVeghe(n, t, popas, ziuaMaine);

            // the rest
            bool ultimul = Are(Treaba.UltimulDeStraja);
            int odihna = 0, reparat = 0;
            foreach (var m in membri)
            {
                var info = Toate[t[m]];
                int cat = 0;
                bool seOdihneste = info.odihneste && !flamand.Contains(m);   // nobody rests on an empty stomach
                if (seOdihneste)
                {
                    cat = Odihna(n.arde, popas);
                    if (ultimul) cat += DormMaiBine;
                    if (n.atac) cat = surprinsi ? 0 : cat / 2;
                    m.Odihnit(ziuaMaine);
                    if (n.arde && !surprinsi && m.armura < m.ArmuraMax)
                    {
                        int armura = Mathf.Min(m.ArmuraMax, m.armura + OdihnaArmura);
                        reparat += armura - m.armura;
                        m.armura = armura;
                    }
                }
                if (flamand.Contains(m)) cat -= Flamand;
                if (m.noptiSangerare > 0) { cat -= RanaUrataPeNoapte; m.noptiSangerare--; }
                if (m.noptiOtrava > 0) { cat -= RanaUrataPeNoapte; m.noptiOtrava--; }
                if (m.noptiRanaGrea > 0) m.noptiRanaGrea--;
                int inainte = m.viata;
                m.viata = Mathf.Clamp(m.viata + cat, 1, m.ViataMax);
                if (seOdihneste) odihna += Mathf.Max(0, m.viata - inainte);
                if (info.vegheaza && StrajaOdihnita(popas)) m.Odihnit(ziuaMaine);
                if (m.noptiFlamand >= FlamandObosit) m.Oboseste(Grupul.Oboseala.Foame);
                else if (info.vegheaza && !StrajaOdihnita(popas)) m.Oboseste(Grupul.Oboseala.Straja);
                m.ArataRanile();
            }
            if (odihna > 0) n.linii.Add($"Somnul îi pune pe picioare pe cei care s-au odihnit{(ultimul ? ", sub straja lui Vale" : "")}. {Verde($"+{odihna} viață")}");
            if (odihna > 0 && CuPatura(n.arde, popas)) n.linii.Add("Pătura de șa ne-a mai ținut de cald.");
            if (reparat > 0) n.linii.Add($"La lumina focului, armurile sunt cârpite puțin. {Verde($"+{reparat} armură")}");

            // the morning: what the water gives (told with the end of the night), the chamomile tea
            if (!n.atac) DinApa(n, popas, "În zori");
            GrupulPeDrum.DupaNoapte(membri);
            foreach (var c in calcate)
            {
                string s = $"uvântul dat {GrupulPeDrum.Al(c.nume)} a fost călcat";
                n.linii.Add(Rosu($"C{s}: {c.calcat}."));
                n.jurnal.Add("c" + s);
            }
            n.dimineata = n.linii.Count;
            bool legatura = !Are(Treaba.Musetel) && Foloseste("musetel", n.atac || membri.Any(CereCeai)), ceai = Are(Treaba.Musetel) || legatura, ceaiDupa = ceai && n.atac;
            if (ceaiDupa)
            {
                s_CeaiDimineata = true;
                n.linii.Add(legatura ? "Mușețelul e lângă ceaun: ceaiul îl bem dimineața." : "Elian a pregătit mușețelul: ceaiul îl bem dimineața.");
            }
            else if (ceai)
            {
                BeauCeaiul(membri);
                n.linii.Add($"Dimineața, {(legatura ? "ceai din legătura de mușețel," : "Elian a fiert ceai de mușețel")} pentru toți. {Verde(membri.Any(m => m.obosit) ? "(fără otravă sau sângerare)" : "(fără otravă, sângerare sau oboseală)")}");
            }
            // the horse's gift: one of those still tired after the watch sleeps in the saddle, on tomorrow's way
            n.inSa = ceaiDupa ? null : Animale.InSa(membri.Where(m => m.obosit && Toate[t[m]].vegheaza && m.noptiFlamand < FlamandObosit && m.obositPanaInZiua < ziuaMaine));
            if (n.inSa != null)
            {
                n.inSa.obosit = false;
                bool doi = MaiMulti(n.inSa);
                n.maine.Add($"{N(n.inSa)} {(doi ? "dorm" : "doarme")} mâine în șa, pe {Animale.Cal}: nu mai {(doi ? "sunt obosiți" : "e obosit")} după strajă.");
            }
            if (StrajaOdihnita(popas) && Treji(t).Any(m => !m.obosit)) n.maine.Add("Cine a vegheat pleacă odihnit: colțul de zid l-a ținut la adăpost.");
            // who is tired tomorrow, and why (the tea drunk after the wolves takes away all but the hunger's)
            string DeCe(Grupul.Membru m) => m.noptiFlamand >= FlamandObosit ? " de foame" : Toate[t[m]].vegheaza ? " după strajă" : "";
            foreach (var g in membri.Where(m => m.obosit && !(ceaiDupa && m.noptiFlamand < FlamandObosit)).GroupBy(DeCe))
                n.maine.Add($"{Nume(g)} {(MaiMulti(g) ? "sunt obosiți" : "e obosit")}{g.Key}: {(MaiMulti(g) ? "țintesc" : "țintește")} mai prost mâine (−{ObositPrecizie} precizie).");
            if (flamand.Count > 0 && flamand.Count < membri.Count) n.maine.Add($"{Nume(flamand)} {(MaiMulti(flamand) ? "sunt flămânzi: la cină mănâncă primii" : "e flămând: la cină mănâncă primul")}.");
            var raniti = membri.Where(m => !ceaiDupa && (m.noptiSangerare > 0 || m.noptiOtrava > 0)).Select(N).ToList();
            if (raniti.Count > 0) n.maine.Add($"{string.Join(", ", raniti)}: rana încă sângerează sau e otrăvită.");
            var greu = membri.Where(m => m.noptiRanaGrea > 0).Select(N).ToList();
            if (greu.Count > 0) n.maine.Add($"{string.Join(", ", greu)}: rana încă e grea (−{Socoteala.RanaGreaPrecizie} precizie, fără strajă).");
            n.linii.RemoveAll(string.IsNullOrEmpty);
            return n;
        }
    }
}
