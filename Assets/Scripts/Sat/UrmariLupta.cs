using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What a fight on the road costs when it isn't won, and how the enemies are named after it. ALL THE NUMBERS ARE
    /// PROVISIONAL (proposed by Claude, de hotărât de autor). The directions are the author's (23 December 2026): a defeat
    /// is a retreat with losses, to flee has a price; what a fight won gives is in <see cref="Prada"/>.
    /// </summary>
    public static class UrmariLupta
    {
        /// <summary>To flee: the hours lost and the health each one loses, the same as "(Fugim.)" at the wolves
        /// (Surse/Drum/evenimente.txt); from the wolves of the night, a ration left behind instead of the hours. To go back
        /// between two waves (the garrison's bridge) costs only the hours.</summary>
        public const int FugaOre = 2, FugaViata = 2, FugaRatiiNoaptea = 1;

        /// <summary>A defeat: the rations lost, and at most so many coins.</summary>
        public const int InfrangereRatii = 2, InfrangereMonede = 3;   // (together 9 coins' worth: what a fight won leaves)

        /// <summary>After a defeat they wake with no less than half of their health and of their armour (the combat plan,
        /// 7.3): at 1 of 26 the next fight, whichever it was, was lost before it began.</summary>
        public static int DupaInfrangere(int ramas, int intreg) => Mathf.Max(ramas, (intreg + 1) / 2);

        /// <summary>That, in the news after a defeat.</summary>
        public const string RaniLegate = "Rănile sunt legate, dar nu vindecate.";

        /// <summary>The hour of the night at which the wolves come (the night's light is whole from 22 to 4:30).</summary>
        public const float OraLupilor = 23f;

        class Dusman
        {
            public string unu, multi;
        }

        static readonly Dictionary<string, Dusman> k_Dusmani = new Dictionary<string, Dusman>
        {
            ["Lup cenușiu"] = new Dusman { unu = "un lup cenușiu", multi = "lupi cenușii" },
            ["Mistreț"] = new Dusman { unu = "un mistreț", multi = "mistreți" },
            ["Lup de ceață"] = new Dusman { unu = "un lup de ceață", multi = "lupi de ceață" },
            ["Scorburarul"] = new Dusman { unu = "un scorburar", multi = "scorburari" },
            ["Sălămâzdra"] = new Dusman { unu = "o sălămâzdră", multi = "sălămâzdre" },
            ["Pietrosul"] = new Dusman { unu = "un pietros", multi = "pietroși" },
            ["Orc"] = new Dusman { unu = "un orc", multi = "orci" },
            ["Zdrobitorul"] = new Dusman { unu = "un zdrobitor", multi = "zdrobitori" },
            ["Aruncătorul"] = new Dusman { unu = "un aruncător", multi = "aruncători" },
            ["Scutașul"] = new Dusman { unu = "un scutaș", multi = "scutași" },
            ["Vânătorul"] = new Dusman { unu = "un vânător orc", multi = "vânători orci" },
            ["Stegarul"] = new Dusman { unu = "un stegar", multi = "stegari" },
            ["Toboșarul"] = new Dusman { unu = "un toboșar", multi = "toboșari" },
        };

        /// <summary>Whom the fight was with, as the journal says it: "3 lupi cenușii", "2 orci, un zdrobitor și un
        /// aruncător" (it goes after "am învins" and after "cu").</summary>
        public static string CuCine(IEnumerable<FisaLuptator> inamici)
        {
            string cine = Insira(inamici.Where(f => f != null).Select(f => f.nume));
            return cine == "" ? "inamicii" : cine;
        }

        /// <summary>The same from the text of a road event ("Lup cenușiu*3,Orc*1"): "3 lupi cenușii și un orc".</summary>
        public static string CuCine(string lupta) => Insira(Inamicii.Citeste(lupta).SelectMany(val => val).Select(x => x.nume));

        static string Insira(IEnumerable<string> nume)
        {
            var parti = nume.GroupBy(x => x).Select(g =>
            {
                int n = g.Count();
                if (!k_Dusmani.TryGetValue(g.Key, out var d)) return n == 1 ? g.Key : $"{g.Key} ×{n}";
                return n == 1 ? d.unu : HartaSectorului.Cate(n, d.unu, d.multi);
            }).ToList();
            return parti.Count <= 1 ? string.Concat(parti) : string.Join(", ", parti.Take(parti.Count - 1)) + " și " + parti[parti.Count - 1];
        }
    }
}
