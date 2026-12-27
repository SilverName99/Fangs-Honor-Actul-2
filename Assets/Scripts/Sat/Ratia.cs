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
    /// carries of each goes with the journey.
    /// </summary>
    public static class Ratia
    {
        // ================================================================ THE RECIPE (PROVISIONAL, de hotărât)

        /// <summary>One ration: how many things of each kind (mâncare, băutură).</summary>
        public static readonly (string fel, int cate)[] Reteta = { ("mancare", 1), ("bautura", 1) };

        /// <summary>The things rations are made of, and the goods carried beside them: id, name, kind, the picture's name in
        /// Resources/Merinde, what it is.</summary>
        public static readonly Lucru[] Lucruri =
        {
            new Lucru("paine", "Pâine", "mancare", "Paine", "O pâine rotundă, cu coaja tare. Ține bine la drum."),
            new Lucru("carne", "Carne friptă", "mancare", "Carne", "O pulpă friptă, rumenă pe margini."),
            new Lucru("tocana", "Tocană", "mancare", "Tocana", "Un castron de tocană cu orz."),
            new Lucru("ciuperci", "Ciuperci", "mancare", "Ciuperci", "Hribi strânși de pe marginea drumului."),
            new Lucru("apa", "Apă", "bautura", "Apa", "O ploscă plină cu apă de izvor."),
            new Lucru("lapte", "Lapte", "bautura", "Lapte", "O cană de lapte proaspăt."),
            new Lucru("bere", "Bere", "bautura", "Bere", "O halbă de bere de la tavernă."),
            // what the beasts leave (Sat/Prada.cs): goods, carried to be sold; never part of a ration
            new Lucru("blana", "Blană de lup", "marfa", "BlanaLup", "O blană de lup cenușiu, cu părul des.", "Blănuri de lup"),
            new Lucru("piele", "Piele de mistreț", "marfa", "Piele", "O piele groasă de mistreț, împăturită pentru drum.", "Piei de mistreț"),
            new Lucru("blana_ceata", "Blană de lup de ceață", "marfa", "BlanaCeata", "O blană lungă și subțire, de culoarea ceții.", "Blănuri de lup de ceață"),
            new Lucru("scoarta", "Scoarță de scorburar", "marfa", "Scoarta", "O bucată de blană tare ca scoarța. Apa nu trece prin ea."),
            new Lucru("venin", "Glandă cu venin", "marfa", "Venin", "Din gâtul unei sălămâzdre, legată strâns la gură.", "Glande cu venin"),
            new Lucru("placa", "Placă de pietros", "marfa", "Placa", "O placă roșie de piatră, crescută în pielea unui pietros.", "Plăci de pietros"),
            // for the camp's evening, one an evening (TreburiTabara.Rucsac.cs): given or bought on the way; never part of a ration
            new Lucru("miere", "Măsură de miere", "seara", "Miere", "Miere într-un borcan de lut, legat la gură cu pânză.", "Măsuri de miere"),
            new Lucru("alifie", "Alifie", "seara", "Alifie", "O alifie verzuie de la Bătrâna Morwen. Miroase a mușețel și a fum."),
            new Lucru("musetel", "Legătură de mușețel", "seara", "Musetel", "Flori de mușețel, pentru ceai. Miros a fân.", "Legături de mușețel"),
            new Lucru("lumanari", "Legătură de lumânări", "seara", "Lumanari", "Lumânări galbene, din ceară de albine, legate cu sfoară.", "Legături de lumânări"),
        };

        /// <summary>What the group has at the start (PROVISIONAL: nothing; the first bread is Miriam's, given with the word
        /// that teaches the ration).</summary>
        static readonly (string id, int cate)[] k_LaStart = { };

        // ================================================================

        public class Lucru
        {
            public readonly string id, nume, fel, imagine, text;
            readonly string m_Multe;
            public Lucru(string id, string nume, string fel, string imagine, string text, string multe = null)
            {
                this.id = id;
                this.nume = nume;
                this.fel = fel;
                this.imagine = imagine;
                this.text = text;
                m_Multe = multe;
            }

            public string Fel => fel == "mancare" ? "mâncare" : fel == "bautura" ? "băutură" : fel == "marfa" ? "marfă" : fel == "seara" ? "lucru de seară" : fel;
            /// <summary>Goods (a pelt, a hide): sold, never eaten.</summary>
            public bool Marfa => fel == "marfa";
            /// <summary>Used at the camp, one an evening (honey, candles).</summary>
            public bool Seara => fel == "seara";
            /// <summary>Its name after a number: "2 Legături de lumânări" ("2 Apă": what is not counted by pieces stays as it is).</summary>
            public string Cate(int n) => n > 1 && m_Multe != null ? m_Multe : nume;
            public Sprite Imagine => Resources.Load<Sprite>("Merinde/" + imagine);
        }

        [Salvat] static readonly Dictionary<string, int> s_Are = new Dictionary<string, int>();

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

        /// <summary>How many things of a kind (mancare, bautura) the backpack holds.</summary>
        public static int CateFel(string fel) => Lucruri.Where(l => l.fel == fel).Sum(l => Cate(l.id));

        /// <summary>Gives away <paramref name="cate"/> things of a kind, each time of what there is most of.</summary>
        public static void Da(string fel, int cate)
        {
            for (int i = 0; i < cate; i++)
            {
                var l = Lucruri.Where(x => x.fel == fel && Cate(x.id) > 0).OrderByDescending(x => Cate(x.id)).FirstOrDefault();
                if (l == null) return;
                s_Are[l.id] = Cate(l.id) - 1;
            }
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
            if (alese.Any(a => !Reteta.Any(r => r.fel == Al(a)?.fel))) return false;   // nothing the recipe doesn't ask for
            return alese.GroupBy(a => a).All(g => Cate(g.Key) >= g.Count());
        }

        /// <summary>Makes one ration of the things picked; false = they don't make one.</summary>
        public static bool Fa(IList<string> alese)
        {
            if (!SePoateFace(alese)) return false;
            foreach (var a in alese) s_Are[a] = Cate(a) - 1;
            Rucsacul.Primeste("ratii", 1);   // by the rule of the places: with no room for it, it waits ("N-ai loc pentru…")
            return true;
        }

        /// <summary>Makes as many rations as can be made, each time of what there is most of; how many were made. They are
        /// given together, once the food made into them has left its places.</summary>
        public static int FaToate()
        {
            int n = 0;
            for (var r = Propune(null); SePoateFace(r); r = Propune(null), n++)
                foreach (var a in r) s_Are[a] = Cate(a) - 1;
            Rucsacul.Primeste("ratii", n);
            return n;
        }

        /// <summary>One ration's things: those picked, and what is missing of each kind from what there is most of.</summary>
        public static List<string> Propune(IList<string> alese) => Propune(alese, Cate);

        static List<string> Propune(IList<string> alese, System.Func<string, int> are)
        {
            var r = new List<string>();
            foreach (var (fel, cate) in Reteta)
            {
                if (alese != null) r.AddRange(alese.Where(a => Al(a)?.fel == fel).Take(cate));
                while (r.Count(a => Al(a)?.fel == fel) < cate)
                {
                    var l = Lucruri.Where(x => x.fel == fel && are(x.id) > r.Count(a => a == x.id)).OrderByDescending(x => are(x.id) - r.Count(a => a == x.id)).FirstOrDefault();
                    if (l == null) break;
                    r.Add(l.id);
                }
            }
            return r;
        }

        /// <summary>What "Toate" would use, kind by kind, and how many rations would come out of it.</summary>
        public static Dictionary<string, int> CeIntra(out int rationi)
        {
            var folosit = new Dictionary<string, int>();
            int Raman(string id) => Cate(id) - (folosit.TryGetValue(id, out var f) ? f : 0);
            rationi = CateSePot;
            for (int i = 0; i < rationi; i++)
                foreach (var a in Propune(null, Raman)) folosit[a] = (folosit.TryGetValue(a, out var f) ? f : 0) + 1;
            return Lucruri.Where(l => folosit.ContainsKey(l.id)).ToDictionary(l => l.id, l => folosit[l.id]);
        }
    }
}
