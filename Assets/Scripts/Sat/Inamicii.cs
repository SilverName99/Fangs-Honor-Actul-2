using System.Collections.Generic;
using System.Linq;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The foes of a fight as the data writes them (the effect lupta= of a road event, Surse/Drum/evenimente.txt; the
    /// garrison, sector_bariera= in Surse/Sector7/sector.txt): "Lup cenușiu*3", "Orc*2,Aruncătorul"; with the place one
    /// stands at, "Aruncătorul@5" (0 and 1 the front, low and high; 2 and 3 the middle; 4 and 5 the back; without it the
    /// places fill from the front); in waves, those after a "+" coming once those before it are down (only at the garrison's
    /// bridge now: <see cref="Calatoria.Lupta"/>). Plain C#, so a test outside Unity reads the same data with it.
    /// </summary>
    public static class Inamicii
    {
        const int k_Locuri = 6;   // on each side of the field (AsezareLupta.Locuri)

        /// <summary>How many of ours the numbers are written for; each one more brings what the veterans' field says.</summary>
        public const int OameniDeBaza = 3;

        /// <summary>The waves, in order; in each, every foe by his name, with the place he stands at.</summary>
        public static List<List<(string nume, int loc)>> Citeste(string lupta)
        {
            var valuri = new List<List<(string nume, int loc)>>();
            foreach (var text in (lupta ?? "").Split('+'))
            {
                var val = new List<(string nume, int loc)>();
                foreach (var b in text.Split(','))
                {
                    var (nume, cati, loc) = Bucata(b);
                    for (int i = 0; i < cati; i++) val.Add((nume, loc));
                }
                // those with no place of their own take the free ones, from the front; who has no room stays out
                var libere = new Queue<int>(Enumerable.Range(0, k_Locuri).Where(l => !val.Exists(x => x.loc == l)));
                for (int i = 0; i < val.Count; i++)
                    if (val[i].loc < 0 && libere.Count > 0) val[i] = (val[i].nume, libere.Dequeue());
                val.RemoveAll(x => x.loc < 0);
                if (val.Count > 0) valuri.Add(val);
            }
            return valuri;
        }

        // "Orc", "Orc*2" or "Orc@5"; a place that is not one: -1, as if it had none (the builder refuses it: Verifica)
        static (string nume, int cati, int loc) Bucata(string b)
        {
            int la = b.IndexOf('@'), ori = b.IndexOf('*'), sfarsit = la >= 0 ? la : ori >= 0 ? ori : b.Length;
            string nume = b.Substring(0, sfarsit).Trim(), rest = sfarsit < b.Length ? b.Substring(sfarsit + 1).Trim() : "";
            if (nume == "") return (nume, 0, -1);
            if (la >= 0) return (nume, 1, int.TryParse(rest, out int loc) && loc >= 0 && loc < k_Locuri ? loc : -1);
            return (nume, ori < 0 ? 1 : int.TryParse(rest, out int n) ? n : 0, -1);
        }

        /// <summary>
        /// A garrison grown with the group (the combat plan, 5.5): <paramref name="veterani"/> says what each one of ours
        /// beyond three brings against us, wave by wave, the fourth first ("Orc@2+Orc@3;Orc@3+Orc@4": the fourth, an orc on
        /// place 2 of the first wave and one on place 3 of the second; the fifth, one more in each). More of ours than
        /// written bring nothing more.
        /// </summary>
        public static string CuVeterani(string lupta, string veterani, int oameni)
        {
            var valuri = (lupta ?? "").Split('+');
            var aduc = Aduc(veterani);
            for (int k = 0; k < aduc.Length && k < oameni - OameniDeBaza; k++)
            {
                var pe = aduc[k].Split('+');
                for (int i = 0; i < pe.Length && i < valuri.Length; i++)
                    if (pe[i].Trim() != "") valuri[i] += "," + pe[i].Trim();
            }
            return string.Join("+", valuri);
        }

        static string[] Aduc(string veterani) => string.IsNullOrWhiteSpace(veterani) ? new string[0] : veterani.Split(';');

        /// <summary>Only those after the first wave (it fell in another fight, and stays fallen); empty = there are none.</summary>
        public static string FaraPrimulVal(string lupta)
        {
            int i = (lupta ?? "").IndexOf('+');
            return i < 0 ? "" : lupta.Substring(i + 1);
        }

        /// <summary>What is wrong with a garrison as it is written, however many of ours come (null = nothing): asked by the
        /// builder, so that a slip of the data is found there, not in the fight.</summary>
        public static string Verifica(string lupta, string veterani)
        {
            int valuri = (lupta ?? "").Split('+').Length;
            var aduc = Aduc(veterani);
            for (int k = 0; k < aduc.Length; k++)
                if (aduc[k].Split('+').Length != valuri) return $"\"{aduc[k]}\" has not as many waves as \"{lupta}\"";
            for (int oameni = OameniDeBaza; oameni <= OameniDeBaza + aduc.Length; oameni++)
                foreach (var val in CuVeterani(lupta, veterani, oameni).Split('+'))
                {
                    var locuri = new HashSet<int>();
                    int cati = 0;
                    foreach (var b in val.Split(','))
                    {
                        var (nume, n, loc) = Bucata(b);
                        if (nume == "" || n < 1) return $"\"{b.Trim()}\" in \"{val}\" is no foe (Orc, Orc*2 or Orc@5)";
                        if (b.Contains("@") && loc < 0) return $"\"{b.Trim()}\" in \"{val}\": the places are 0 to {k_Locuri - 1}, one foe on each";
                        if (loc >= 0 && !locuri.Add(loc)) return $"two on place {loc} in \"{val}\" ({oameni} of ours)";
                        cati += n;
                    }
                    if (cati > k_Locuri) return $"{cati} in one wave, \"{val}\" ({oameni} of ours): there is room for {k_Locuri}";
                }
            return null;
        }
    }
}
