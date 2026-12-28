using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A stage of the road, counted for the page at its end (<see cref="PaginaDrumului"/>; accepted by the author, 23
    /// December 2026): from the village left to the one the group comes to, whatever places it goes through.
    /// How long it took, the nights in the camp and the rations eaten there, the fights and how they ended, who fell, what
    /// opened on the map. Another way taken from the middle of the road, a defeat, the wait at the garrison's bridge are
    /// all of the same stage. Its words are Vale's, as the journal's; PROVISIONAL (proposed by Claude).
    /// </summary>
    public static class Etapa
    {
        /// <summary>What a row of the page tells: its picture and its ink go by it.</summary>
        public enum Fel { Drum, Lupte, Deschis, Ratii, Monede, Convoi, Pleaca, Cuvant, Incredere, Han }

        class Cont
        {
            public string deLa, deLaNume;   // the place left: its id and its name
            public float ora;               // when (hours since the first day's midnight)
            public int inceput;             // its first line in the journal ("Am pornit…")
            public int monede, nopti, ratii;
            public List<(string cu, SfarsitLupta fel)> lupte = new List<(string, SfarsitLupta)>();
            public Dictionary<string, int> cazuti = new Dictionary<string, int>();   // who fell, and in how many fights
            public List<string> deschise = new List<string>();
        }

        [Salvat] static Cont s_Cont;   // the stage under way (null = none)
        [Salvat] static readonly List<Capitol> s_Capitole = new List<Capitol>();   // those behind, as the journal tells them

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Cont = null;
            s_Capitole.Clear();
        }

        /// <summary>The group sets out from a place: the stage begins here, unless it began further back (the line that says
        /// so has just been written in the journal).</summary>
        public static void Pleaca(string loc, string nume, float ora) => s_Cont ??= new Cont { deLa = loc, deLaNume = nume, ora = ora, monede = Grupul.Monede, inceput = Mathf.Max(0, JurnalulDrumului.Intrari.Count - 1) };

        /// <summary>A night in the camp, and the rations eaten there.</summary>
        public static void Noapte(int ratii)
        {
            if (s_Cont == null) return;
            s_Cont.nopti++;
            s_Cont.ratii += ratii;
        }

        /// <summary>A fight is over: with whom, how it ended, who of ours fell in it, raised again or not (as the fight's own page says).</summary>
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

        /// <summary>When the stage under way began (hours since the first day's midnight; null = none).</summary>
        public static float? Inceput => s_Cont?.ora;

        /// <summary>What the page of a stage says about the way: its title (and a short one, for a place with a long name:
        /// the other page says it), and its rows, in their order.</summary>
        public class Fila
        {
            public string titlu, scurt;
            public List<(Fel fel, string text)> randuri;
        }

        /// <summary>The group has got to a village, at the hour <paramref name="ora"/>: the stage ends there, and the next way begins
        /// another (a place with no house belongs to the stage: 28 December 2026). With a night in the camp or a fight it has its
        /// page, which the journal keeps too; after a short walk with nothing to tell, none (null).</summary>
        public static Fila LaSosire(string loc, string nume, float ora)
        {
            var c = s_Cont;
            s_Cont = null;
            if (c == null || c.nopti == 0 && c.lupte.Count == 0) return null;
            bool inapoi = loc == c.deLa;
            var f = new Fila
            {
                titlu = inapoi ? $"Înapoi la {nume}" : $"De la {c.deLaNume} la {nume}",
                scurt = inapoi ? "Înapoi" : $"De la {c.deLaNume} până aici",
                randuri = Randurile(c, ora),
            };
            JurnalulDrumului.Scrie($"{f.titlu}. {string.Join(" ", f.randuri.Where(r => r.fel != Fel.Convoi).Select(r => r.text))}");
            s_Capitole.Add(new Capitol
            {
                deLa = c.deLaNume, la = nume, titlu = f.titlu, inceput = c.inceput, sfarsit = JurnalulDrumului.Intrari.Count - 1,
                nopti = c.nopti, lupte = c.lupte.Count, ore = ora - c.ora, fila = f,
            });
            return f;
        }

        // ---------------------------------------------------------------- in the journal

        /// <summary>A stage as a chapter of the journal: between which of its lines it lies, and the page that closed it, to be
        /// read again.</summary>
        public class Capitol
        {
            public string deLa, la, titlu;         // the two places' names (la: null when it is not known yet)
            public int inceput, sfarsit = -1;      // its first line, and the one of its end (-1: still under way)
            public int nopti, ramase, lupte;       // the nights in the camp (and those still to come), the fights
            public float ore;
            public Fila fila;
            public string imagine, nume, text, nota, data;   // what its page says about the place (its picture: Resources/Locuri)
        }

        /// <summary>The stages, in their order; the one under way, if there is one, is the last.</summary>
        public static List<Capitol> Capitole()
        {
            var l = new List<Capitol>(s_Capitole);
            var c = s_Cont;
            if (c == null) return l;
            // (on the way: where to; held at a barrier, or by a short walk with nothing to tell: only where from)
            var plan = Calatoria.Plan;
            string spre = plan?.spre.FaraArticol;
            l.Add(new Capitol
            {
                deLa = c.deLaNume, la = spre, titlu = spre == null ? $"De la {c.deLaNume}" : spre == c.deLaNume ? $"Înapoi la {spre}" : $"De la {c.deLaNume} spre {spre}",
                inceput = c.inceput, nopti = c.nopti, ramase = plan == null ? 0 : Mathf.Max(0, plan.Nopti - Calatoria.Popas), lupte = c.lupte.Count,
            });
            return l;
        }

        /// <summary>What the page of a stage said about its place, kept with it.</summary>
        public static void Tine(Fila fila, string imagine, string nume, string text, string nota, string data)
        {
            var c = s_Capitole.Find(x => x.fila == fila);
            if (c != null) (c.imagine, c.nume, c.text, c.nota, c.data) = (imagine, nume, text, nota, data);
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
            r.Add((Fel.Convoi, z > 0 ? $"Convoiul orcilor: cam {HartaSectorului.Cate(z, "zi", "zile")} până la Altaris." : Convoiul.AAjuns + "."));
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

        // who fell, in how many fights when it was in more than one ("Au căzut: Vale (în 2 lupte), Elian și Finn.")
        static string Cazutii(Dictionary<string, int> c)
        {
            if (c.Count == 0) return "";
            string In(int n) => HartaSectorului.Cate(n, "luptă", "lupte");
            var nume = c.Select(kv => TreburiTabara.Scurt(kv.Key) + (kv.Value > 1 && c.Count > 1 ? $" (în {In(kv.Value)})" : "")).ToList();
            if (c.Count > 1) return $" Au căzut: {string.Join(", ", nume.Take(nume.Count - 1))} și {nume[nume.Count - 1]}.";
            int ori = c.First().Value;
            return $" {nume[0]} {(nume[0].Contains(" și ") ? "au" : "a")} căzut în {(ori == 1 ? "luptă" : In(ori))}.";
        }
    }
}
