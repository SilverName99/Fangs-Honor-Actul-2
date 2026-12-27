using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What the group carries, place by place (asked by the author, 20 December 2026: as in Act 1, a thing that doesn't
    /// fit in the backpack waits, "N-ai loc pentru…"), and the chest in Vale's room. A thing of each kind (the rations,
    /// the wood, the food and the drink, the goods, the fight items) takes one place for every ten of it; a piece of gear,
    /// one place.
    /// The backpack has 12 places on foot, and 6 more from each saddle; the chest, 40 (as in Act 1). PROVISIONAL (proposed
    /// by Claude): ten in a place and the places of the backpack. The gear nobody wears takes no place (decided by the
    /// author, 20 December 2026: the start's kit alone was 13 things in 12 places).
    /// </summary>
    public static class Rucsacul
    {
        /// <summary>How many things of a kind fit in one place (PROVISIONAL).</summary>
        public const int PeLoc = 10;

        public const int LocuriPeJos = 12, LocuriSa = 6, LocuriCufar = 40;

        /// <summary>A kind the group carries: its id ("ratii", "lemne", "paine", "obiect:Pansament", "piesa:…").</summary>
        public class Lucru
        {
            public string id, nume, text;
            public Sprite icon;
            public int cate;
            public Echipamentul.Piesa piesa;   // a piece of gear: shown in a square of its own, but it takes no place
            public int Locuri => piesa != null ? 0 : Mathf.CeilToInt(cate / (float)PeLoc);
            public int Casute => piesa != null ? 1 : Locuri;
        }

        [Salvat] static readonly Dictionary<string, int> s_Cufar = new Dictionary<string, int>();
        [Salvat] static readonly List<Echipamentul.Piesa> s_CufarPiese = new List<Echipamentul.Piesa>();

        /// <summary>What didn't fit and waits to be taken (Act 1's stare.deLuat): kind, how many.</summary>
        [Salvat] public static readonly List<(string id, int cate)> DeLuat = new List<(string, int)>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Cufar.Clear();
            s_CufarPiese.Clear();
            DeLuat.Clear();
        }

        [Uitat("a file of the game; how many there are now: Grupul.s_Obiecte")] static ObiecteGrup s_Obiecte;

        /// <summary>The fight items (set by the village's interface).</summary>
        public static ObiecteGrup Obiecte { get => s_Obiecte; set { if (value != null) s_Obiecte = value; } }

        public static int Locuri => LocuriPeJos + (Povestea.Are("zimbrac") ? LocuriSa : 0) + (Povestea.Are("cal") ? LocuriSa : 0);

        // ---------------------------------------------------------------- one kind, by its id

        public static string Nume(string id)
        {
            if (id == "ratii") return "Rații";
            if (id == "lemne") return "Lemne";
            if (id.StartsWith("obiect:")) return id.Substring(7);
            return Ratia.Al(id)?.nume ?? id;
        }

        public static Sprite Icon(string id)
        {
            if (id == "ratii") return Resources.Load<Sprite>("Echipament/Ratii");
            if (id == "lemne") return Resources.Load<Sprite>("Echipament/Lemne");
            if (id.StartsWith("obiect:")) return Obiect(id)?.iconita;
            return Ratia.Al(id)?.Imagine;
        }

        static string Text(string id)
        {
            if (id == "ratii") return $"Mâncare și băutură: una de om pe zi. Se fac din merinde: {Ratia.TextReteta}.";
            if (id == "lemne") return $"Brațe de lemne uscate: unul arde o noapte la tabără. {(Animale.AreZimbrac || Animale.AreCal ? "Se" : "Pe jos se")} pot duce cel mult patru.";
            if (id.StartsWith("obiect:")) return Obiect(id)?.descriere;
            var l = Ratia.Al(id);
            return l == null ? "" : l.Marfa ? l.text + " Se vinde la negustor sau la han." : l.Seara ? $"{l.text} {TreburiTabara.Rostul(id)}" : l.text;
        }

        static ObiecteGrup.Obiect Obiect(string id) => s_Obiecte?.obiecte.FirstOrDefault(o => o != null && "obiect:" + o.nume == id);

        /// <summary>How many the backpack has of a kind.</summary>
        public static int Cate(string id)
        {
            if (id == "ratii") return Grupul.Ratii;
            if (id == "lemne") return Grupul.Lemne;
            if (id.StartsWith("obiect:")) return Grupul.CateObiecte(Obiect(id));
            return Ratia.Cate(id);
        }

        static void PuneCate(string id, int n)
        {
            n = Mathf.Max(0, n);
            if (id == "ratii") Grupul.Ratii = n;
            else if (id == "lemne") Grupul.Lemne = n;
            else if (id.StartsWith("obiect:")) Grupul.PuneObiecte(Obiect(id), n);
            else Ratia.Adauga(id, n - Ratia.Cate(id));
        }

        // ---------------------------------------------------------------- the backpack

        /// <summary>The kinds the group carries, in order: the rations, the wood, the food and the drink, the goods, the
        /// fight items, the gear nobody wears.</summary>
        public static List<Lucru> InRucsac()
        {
            var l = new List<Lucru>();
            void Adauga(string id)
            {
                int n = Cate(id);
                if (n > 0) l.Add(Cu(id, n));
            }
            Adauga("ratii");
            Adauga("lemne");
            foreach (var x in Ratia.Lucruri) Adauga(x.id);
            if (s_Obiecte != null)
                foreach (var o in s_Obiecte.obiecte)
                    if (o != null) Adauga("obiect:" + o.nume);
            foreach (var p in Echipamentul.Rucsac) l.Add(DinPiesa(p));
            return l;
        }

        /// <summary>So many of a kind, as a square shows them, wherever they are (in the backpack, at a merchant's).</summary>
        public static Lucru Cu(string id, int cate) => new Lucru { id = id, nume = Nume(id), icon = Icon(id), cate = cate, text = Text(id) };

        /// <summary>A piece of gear as a thing of the backpack (or of the chest).</summary>
        public static Lucru DinPiesa(Echipamentul.Piesa p) => new Lucru
        {
            id = "piesa:" + p.id, nume = p.nume, icon = p.Sprite, cate = 1, piesa = p,
            text = (p.armura > 0 ? $"+{p.armura} armură. " : "") + p.descriere,
        };

        public static int Folosite => InRucsac().Sum(x => x.Locuri);

        /// <summary>How many of <paramref name="cate"/> more of a kind fit in the backpack now.</summary>
        public static int Incape(string id, int cate)
        {
            if (cate <= 0) return 0;
            int liber = Locuri - Folosite;
            int areDeja = Cate(id);
            int rest = areDeja % PeLoc == 0 ? 0 : PeLoc - areDeja % PeLoc;   // room left on the last place of it
            return Mathf.Min(cate, rest + Mathf.Max(0, liber) * PeLoc);
        }

        /// <summary>Gives the group <paramref name="cate"/> of a kind: what fits goes in the backpack, the rest waits
        /// ("N-ai loc pentru…"). How many went in.</summary>
        public static int Primeste(string id, int cate)
        {
            if (cate <= 0) return 0;
            int intra = Incape(id, cate);
            PuneCate(id, Cate(id) + intra);
            if (cate > intra) AdaugaDeLuat(id, cate - intra);
            return intra;
        }

        static void AdaugaDeLuat(string id, int cate)
        {
            int i = DeLuat.FindIndex(x => x.id == id);
            if (i >= 0) DeLuat[i] = (id, DeLuat[i].cate + cate);
            else DeLuat.Add((id, cate));
        }

        /// <summary>Takes what fits of a waiting thing, at most <paramref name="celMult"/>; how many were taken.</summary>
        public static int IaDeLuat(string id, int celMult = int.MaxValue)
        {
            int i = DeLuat.FindIndex(x => x.id == id);
            if (i < 0) return 0;
            int cate = DeLuat[i].cate, intra = Incape(id, Mathf.Min(cate, celMult));
            PuneCate(id, Cate(id) + intra);
            if (cate - intra > 0) DeLuat[i] = (id, cate - intra);
            else DeLuat.RemoveAt(i);
            return intra;
        }

        /// <summary>Takes in whatever waits and has room by now, in the order it came.</summary>
        public static void IaCeIncape()
        {
            foreach (var (id, _) in DeLuat.ToList()) IaDeLuat(id);
        }

        /// <summary>Puts out of the backpack as many of a kind as <paramref name="l"/> says, beside what waits: they can be
        /// taken back until the screen closes. How many went.</summary>
        public static int LasaAici(Lucru l)
        {
            int n = Mathf.Min(l.cate, Cate(l.id));
            if (n <= 0) return 0;
            PuneCate(l.id, Cate(l.id) - n);
            AdaugaDeLuat(l.id, n);
            return n;
        }

        /// <summary>In Vale's room nothing is left behind: what waits goes into the chest, as far as it fits there.</summary>
        public static void DeLuatInCufar()
        {
            foreach (var (id, cate) in DeLuat.ToList())
            {
                int raman = cate - AdaugaInCufar(id, cate);
                DeLuat.RemoveAll(x => x.id == id);
                if (raman > 0) DeLuat.Add((id, raman));
            }
        }

        /// <summary>"Lemn ×2, Pâine ×1" of what waits.</summary>
        public static string TextDeLuat() => string.Join(", ", DeLuat.Select(x => $"{Nume(x.id)} ×{x.cate}"));

        /// <summary>Throws away as many of a kind as <paramref name="l"/> says (a square's worth), or a piece of gear.</summary>
        public static void Arunca(Lucru l)
        {
            if (l.piesa != null) Echipamentul.DinRucsac(l.piesa);
            else PuneCate(l.id, Cate(l.id) - l.cate);
        }

        // ---------------------------------------------------------------- the chest in Vale's room

        public static List<Lucru> InCufar()
        {
            var l = new List<Lucru>();
            foreach (var kv in s_Cufar)
                if (kv.Value > 0) l.Add(new Lucru { id = kv.Key, nume = Nume(kv.Key), icon = Icon(kv.Key), cate = kv.Value, text = Text(kv.Key) });
            foreach (var p in s_CufarPiese) l.Add(DinPiesa(p));
            return l;
        }

        public static int FolositeCufar => InCufar().Sum(x => x.Locuri);

        /// <summary>From the backpack into the chest, as many as <paramref name="l"/> says and fit there; how many went
        /// (0 = no room in the chest).</summary>
        public static int InCufar(Lucru l)
        {
            if (l.piesa != null)
            {
                if (!Echipamentul.DinRucsac(l.piesa)) return 0;
                s_CufarPiese.Add(l.piesa);
                return 1;
            }
            int incape = AdaugaInCufar(l.id, l.cate);
            if (incape > 0) PuneCate(l.id, Cate(l.id) - incape);
            return incape;
        }

        // as many as fit in the chest; how many went
        static int AdaugaInCufar(string id, int cate)
        {
            int are = s_Cufar.TryGetValue(id, out var c) ? c : 0;
            int rest = are % PeLoc == 0 ? 0 : PeLoc - are % PeLoc;
            int incape = Mathf.Min(cate, rest + Mathf.Max(0, LocuriCufar - FolositeCufar) * PeLoc);
            if (incape <= 0) return 0;
            s_Cufar[id] = are + incape;
            return incape;
        }

        /// <summary>From the chest into the backpack, as many as <paramref name="l"/> says and fit; how many went (0 = no
        /// room in the backpack). The rest of the kind stays in the chest.</summary>
        public static int DinCufar(Lucru l)
        {
            if (l.piesa != null)
            {
                s_CufarPiese.Remove(l.piesa);
                Echipamentul.InRucsac(l.piesa);
                return 1;
            }
            int intra = Incape(l.id, l.cate);
            if (intra <= 0) return 0;
            s_Cufar[l.id] = Mathf.Max(0, (s_Cufar.TryGetValue(l.id, out var c) ? c : 0) - intra);
            PuneCate(l.id, Cate(l.id) + intra);
            return intra;
        }
    }
}
