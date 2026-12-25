using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A stage of the road, counted for the page at its end (<see cref="PaginaDrumului"/>; accepted by the author, 23
    /// December 2026): from the village left, or from the last place that had such a page, to the one the group comes to.
    /// How long it took, the nights in the camp and the rations eaten there, the fights and how they ended, who fell, what
    /// opened on the map. Another way taken from the middle of the road, a defeat, the wait at the garrison's bridge are
    /// all of the same stage. Its words are Vale's, as the journal's; PROVISIONAL (proposed by Claude).
    /// </summary>
    public static class Etapa
    {
        /// <summary>What a row of the page tells: its picture and its ink go by it.</summary>
        public enum Fel { Drum, Lupte, Deschis, Ratii, Monede, Convoi, Pleaca }

        class Cont
        {
            public string deLa, deLaNume;   // the place left: its id and its name
            public float ora;               // when (hours since the first day's midnight)
            public int monede, nopti, ratii;
            public List<(string cu, SfarsitLupta fel)> lupte = new List<(string, SfarsitLupta)>();
            public Dictionary<string, int> cazuti = new Dictionary<string, int>();   // who fell, and how many times
            public List<string> deschise = new List<string>();
        }

        [Salvat] static Cont s_Cont;   // the stage under way (null = none)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Cont = null;

        /// <summary>The group sets out from a place: the stage begins here, unless it began further back.</summary>
        public static void Pleaca(string loc, string nume, float ora) => s_Cont ??= new Cont { deLa = loc, deLaNume = nume, ora = ora, monede = Grupul.Monede };

        /// <summary>A night in the camp, and the rations eaten there.</summary>
        public static void Noapte(int ratii)
        {
            if (s_Cont == null) return;
            s_Cont.nopti++;
            s_Cont.ratii += ratii;
        }

        /// <summary>A fight is over: with whom, how it ended, who of ours lay on the ground.</summary>
        public static void Lupta(string cu, SfarsitLupta fel, IEnumerable<string> cazuti)
        {
            if (s_Cont == null) return;
            s_Cont.lupte.Add((cu, fel));
            if (fel == SfarsitLupta.Infrangere) return;   // (beaten, all of them fell: the defeat says it)
            foreach (var n in cazuti) s_Cont.cazuti[n] = (s_Cont.cazuti.TryGetValue(n, out var k) ? k : 0) + 1;
        }

        /// <summary>Something opened on the map (the garrison's bridge), in one sentence.</summary>
        public static void Deschis(string text) => s_Cont?.deschise.Add(text);

        /// <summary>A stage is under way.</summary>
        public static bool AreInceput => s_Cont != null;

        /// <summary>What the page of a stage says about the way: its title (and a short one, for a place with a long name:
        /// the other page says it), and its rows, in their order.</summary>
        public class Fila
        {
            public string titlu, scurt;
            public List<(Fel fel, string text)> randuri;
        }

        /// <summary>The group has got to a place, at the hour <paramref name="ora"/> (<paramref name="sat"/>: a village, one
        /// goes in). A stage with a night in the camp or a fight ends there: its page, which the journal keeps too, and the
        /// next way begins another. After a short walk with nothing to tell (null) only a village ends it: a place on the
        /// way belongs to the stage.</summary>
        public static Fila LaSosire(string loc, string nume, bool sat, float ora)
        {
            var c = s_Cont;
            bool are = c != null && (c.nopti > 0 || c.lupte.Count > 0);
            if (are || sat) s_Cont = null;
            if (!are) return null;
            bool inapoi = loc == c.deLa;
            var f = new Fila
            {
                titlu = inapoi ? $"Înapoi la {nume}" : $"De la {c.deLaNume} la {nume}",
                scurt = inapoi ? "Înapoi" : $"De la {c.deLaNume} până aici",
                randuri = Randurile(c, ora),
            };
            JurnalulDrumului.Scrie($"{f.titlu}. {string.Join(" ", f.randuri.Where(r => r.fel != Fel.Convoi).Select(r => r.text))}");
            return f;
        }

        static List<(Fel, string)> Randurile(Cont c, float ora)
        {
            var r = new List<(Fel, string)>
            {
                (Fel.Drum, $"{HartaSectorului.Durata(ora - c.ora)} de drum{(c.nopti == 0 ? "" : c.nopti == 1 ? ", o\u00A0noapte în tabără" : $", {HartaSectorului.Cate(c.nopti, "noapte", "nopți")} în tabără")}."),
                (Fel.Lupte, Luptele(c.lupte) + Cazutii(c.cazuti)),
            };
            r.AddRange(c.deschise.Select(x => (Fel.Deschis, x)));
            if (c.nopti > 0)
                r.Add((Fel.Ratii, c.ratii == 0 ? "N-am avut rații: ne-am culcat flămânzi."
                    : $"Rații mâncate: {c.ratii}. {(Grupul.Ratii == 0 ? "Nu ne-a mai rămas niciuna." : Grupul.Ratii == 1 ? "Ne-a rămas una." : $"Ne-au rămas {Grupul.Ratii}.")}"));
            int bani = Grupul.Monede - c.monede;
            if (bani != 0) r.Add((Fel.Monede, $"Monede: {Grupul.Monede} ({(bani > 0 ? "+" : "−")}{Mathf.Abs(bani)} pe drum)."));
            int z = Grupul.ZileConvoi(1 + Mathf.FloorToInt(ora / 24f));
            r.Add((Fel.Convoi, z > 0 ? $"Convoiul orcilor: cam {HartaSectorului.Cate(z, "zi", "zile")} până la Altaris." : "Convoiul orcilor a ajuns sub zidurile Altarisului."));
            return r;
        }

        // with whom, each once, and how it went when it was not simply won ("garnizoana de la pod (o înfrângere, apoi
        // victoria)")
        static string Luptele(List<(string cu, SfarsitLupta fel)> l)
        {
            if (l.Count == 0) return "Nicio luptă.";
            var cu = l.GroupBy(x => x.cu).Select(g => g.Key + Cum(g.Select(x => x.fel).ToList())).ToList();
            return (l.Count == 1 ? "O luptă: " : HartaSectorului.Cate(l.Count, "luptă", "lupte") + ": ")
                 + (cu.Count == 1 ? cu[0] : string.Join(", ", cu.Take(cu.Count - 1)) + " și " + cu[cu.Count - 1]) + ".";
        }

        static string Cum(List<SfarsitLupta> r)
        {
            int n = r.Count, v = r.Count(x => x == SfarsitLupta.Victorie), i = r.Count(x => x == SfarsitLupta.Infrangere), f = n - v - i;
            if (v == n) return n == 1 ? "" : $" (de {n} ori)";
            var cate = new List<string>();
            if (i > 0) cate.Add(i == 1 ? "o înfrângere" : $"{i} înfrângeri");
            if (f > 0) cate.Add(f == 1 ? "o retragere" : $"{f} retrageri");
            if (v == 1 && r[n - 1] == SfarsitLupta.Victorie) return $" ({string.Join(", ", cate)}, apoi victoria)";
            if (v > 0) cate.Insert(0, v == 1 ? "o victorie" : $"{v} victorii");
            return $" ({string.Join(", ", cate)})";
        }

        static string Cazutii(Dictionary<string, int> c)
        {
            if (c.Count == 0) return "";
            string Ori(int n) => n == 1 ? "o dată" : $"de {n} ori";
            if (c.Count > 1) return $" Au căzut: {string.Join(", ", c.Select(kv => $"{TreburiTabara.Scurt(kv.Key)} ({Ori(kv.Value)})"))}.";
            var unu = c.First();
            string nume = TreburiTabara.Scurt(unu.Key);
            return $" {nume} {(nume.Contains(" și ") ? "au" : "a")} căzut {Ori(unu.Value)}.";
        }
    }
}
