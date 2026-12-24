using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What a fight on the road brings and what it costs, in one place. ALL THE NUMBERS ARE PROVISIONAL (proposed by
    /// Claude, de hotărât de autor). The directions are the author's (23 December 2026): a defeat is a retreat with
    /// losses, to flee has a price, a fight won gives something.
    /// </summary>
    public static class UrmariLupta
    {
        /// <summary>To flee: the hours lost and the health each one loses, the same as "(Fugim.)" at the wolves
        /// (Surse/Drum/evenimente.txt); from the wolves of the night, a ration left behind instead of the hours.</summary>
        public const int FugaOre = 2, FugaViata = 2, FugaRatiiNoaptea = 1;

        /// <summary>A defeat: the rations lost, and at most so many coins.</summary>
        public const int InfrangereRatii = 2, InfrangereMonede = 10;

        /// <summary>The hour of the night at which the wolves come (the night's light is whole from 22 to 4:30).</summary>
        public const float OraLupilor = 23f;

        class Dusman
        {
            public string unu, multi;
            public int ratii, monede;   // what each one leaves when beaten
        }

        // the boar 3 rations; the garrison (two orcs, a crusher, a thrower) 6 rations and 18 coins in all
        static readonly Dictionary<string, Dusman> k_Dusmani = new Dictionary<string, Dusman>
        {
            ["Lup cenușiu"] = new Dusman { unu = "un lup cenușiu", multi = "lupi cenușii" },
            ["Mistreț"] = new Dusman { unu = "un mistreț", multi = "mistreți", ratii = 3 },
            ["Orc"] = new Dusman { unu = "un orc", multi = "orci", ratii = 1, monede = 4 },
            ["Zdrobitorul"] = new Dusman { unu = "un zdrobitor", multi = "zdrobitori", ratii = 2, monede = 6 },
            ["Aruncătorul"] = new Dusman { unu = "un aruncător", multi = "aruncători", ratii = 2, monede = 4 },
            ["Toboșarul"] = new Dusman { unu = "un toboșar", multi = "toboșari", ratii = 1, monede = 4 },
        };

        static Dusman Al(FisaLuptator f) => f != null && k_Dusmani.TryGetValue(f.nume, out var d) ? d : null;

        /// <summary>Whom the fight was with, as the journal says it: "3 lupi cenușii", "2 orci, un zdrobitor și un
        /// aruncător" (it goes after "am învins" and after "cu").</summary>
        public static string CuCine(IEnumerable<FisaLuptator> inamici)
        {
            var parti = inamici.Where(f => f != null).GroupBy(f => f).Select(g =>
            {
                var d = Al(g.Key);
                int n = g.Count();
                if (d == null) return n == 1 ? g.Key.nume : $"{g.Key.nume} ×{n}";
                return n == 1 ? d.unu : HartaSectorului.Cate(n, d.unu, d.multi);
            }).ToList();
            if (parti.Count == 0) return "inamicii";
            return parti.Count == 1 ? parti[0] : string.Join(", ", parti.Take(parti.Count - 1)) + " și " + parti[parti.Count - 1];
        }

        /// <summary>The same from the text of a road event ("Lup cenușiu*3,Orc*1"): "3 lupi cenușii și un orc".</summary>
        public static string CuCine(string lupta)
        {
            var parti = new List<string>();
            foreach (var b in (lupta ?? "").Split(','))
            {
                var f = b.Split('*');
                string nume = f[0].Trim();
                if (nume == "") continue;
                int n = f.Length > 1 && int.TryParse(f[1].Trim(), out var x) ? x : 1;
                k_Dusmani.TryGetValue(nume, out var d);
                parti.Add(d == null ? (n == 1 ? nume : $"{nume} ×{n}") : n == 1 ? d.unu : HartaSectorului.Cate(n, d.unu, d.multi));
            }
            return parti.Count <= 1 ? string.Concat(parti) : string.Join(", ", parti.Take(parti.Count - 1)) + " și " + parti[parti.Count - 1];
        }

        /// <summary>What the beaten ones leave: rations and coins.</summary>
        public static (int ratii, int monede) Prada(IEnumerable<FisaLuptator> inamici)
        {
            int r = 0, m = 0;
            foreach (var f in inamici)
            {
                var d = Al(f);
                if (d == null) continue;
                r += d.ratii;
                m += d.monede;
            }
            return (r, m);
        }
    }
}
