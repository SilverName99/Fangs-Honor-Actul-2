using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The rations are made from the inventory (decided by the author, 19 December 2026): one picks the food and the
    /// drink in the backpack and makes the ration. THE RECIPE IS HERE, IN ONE PLACE, AND IS PROVISIONAL (proposed by
    /// Claude, de hotărât): 1 food (bread, roast meat, stew) + 1 drink (water, milk, beer) = 1 ration. What the group
    /// carries of each is kept while the game runs, back to its start at each Play.
    /// </summary>
    public static class Ratia
    {
        // ================================================================ THE RECIPE (PROVISIONAL, de hotărât)

        /// <summary>One ration: how many things of each kind (mâncare, băutură).</summary>
        public static readonly (string fel, int cate)[] Reteta = { ("mancare", 1), ("bautura", 1) };

        /// <summary>The things rations are made of: id, name, kind, the picture's name in Resources/Merinde, what it is.</summary>
        public static readonly Lucru[] Lucruri =
        {
            new Lucru("paine", "Pâine", "mancare", "Paine", "O pâine rotundă, cu coaja tare. Ține bine la drum."),
            new Lucru("carne", "Carne friptă", "mancare", "Carne", "Carne friptă, învelită în pânză."),
            new Lucru("tocana", "Tocană", "mancare", "Tocana", "O oală de tocană cu orz, legată la gură."),
            new Lucru("apa", "Apă", "bautura", "Apa", "O ploscă plină cu apă de izvor."),
            new Lucru("lapte", "Lapte", "bautura", "Lapte", "O cană de lapte proaspăt, cu capac."),
            new Lucru("bere", "Bere", "bautura", "Bere", "O sticlă de bere de la tavernă."),
        };

        /// <summary>What the group has at the start (PROVISIONAL: a little, to make the first rations with).</summary>
        static readonly (string id, int cate)[] k_LaStart = { ("paine", 2), ("apa", 2) };

        // ================================================================

        public class Lucru
        {
            public readonly string id, nume, fel, imagine, text;
            public Lucru(string id, string nume, string fel, string imagine, string text)
            {
                this.id = id;
                this.nume = nume;
                this.fel = fel;
                this.imagine = imagine;
                this.text = text;
            }

            public string Fel => fel == "mancare" ? "mâncare" : fel == "bautura" ? "băutură" : fel;
            public Sprite Imagine => Resources.Load<Sprite>("Merinde/" + imagine);
        }

        static readonly Dictionary<string, int> s_Are = new Dictionary<string, int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput()
        {
            s_Are.Clear();
            foreach (var (id, cate) in k_LaStart) s_Are[id] = cate;
        }

        public static Lucru Al(string id) => Lucruri.FirstOrDefault(l => l.id == id);

        public static int Cate(string id) => s_Are.TryGetValue(id, out var n) ? n : 0;

        public static void Adauga(string id, int cate)
        {
            if (Al(id) == null) return;
            s_Are[id] = Mathf.Max(0, Cate(id) + cate);
        }

        /// <summary>How many rations can be made now of what the backpack holds.</summary>
        public static int CateSePot => Reteta.Min(r => Lucruri.Where(l => l.fel == r.fel).Sum(l => Cate(l.id)) / Mathf.Max(1, r.cate));

        /// <summary>How the recipe reads ("1 mâncare + 1 băutură").</summary>
        public static string TextReteta => string.Join(" + ", Reteta.Select(r => $"{r.cate} {(r.fel == "mancare" ? "mâncare" : r.fel == "bautura" ? (r.cate == 1 ? "băutură" : "băuturi") : r.fel)}"));

        /// <summary>The things picked make exactly one ration, and there are enough of them.</summary>
        public static bool SePoateFace(IList<string> alese)
        {
            if (alese == null || alese.Count == 0) return false;
            foreach (var (fel, cate) in Reteta)
                if (alese.Count(a => Al(a)?.fel == fel) != cate) return false;
            if (alese.Any(a => Al(a) == null)) return false;
            return alese.GroupBy(a => a).All(g => Cate(g.Key) >= g.Count());
        }

        /// <summary>Makes one ration of the things picked; false = they don't make one.</summary>
        public static bool Fa(IList<string> alese)
        {
            if (!SePoateFace(alese)) return false;
            foreach (var a in alese) s_Are[a] = Cate(a) - 1;
            Grupul.Ratii++;
            return true;
        }

        /// <summary>Makes as many rations as can be made, each time of what there is most of; how many were made.</summary>
        public static int FaToate()
        {
            int n = 0;
            while (true)
            {
                var alese = new List<string>();
                foreach (var (fel, cate) in Reteta)
                    for (int i = 0; i < cate; i++)
                    {
                        var l = Lucruri.Where(x => x.fel == fel).OrderByDescending(x => Cate(x.id) - alese.Count(a => a == x.id)).FirstOrDefault();
                        if (l != null) alese.Add(l.id);
                    }
                if (!Fa(alese)) return n;
                n++;
            }
        }
    }
}
