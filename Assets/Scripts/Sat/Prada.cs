using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What a beaten enemy leaves behind (accepted by the author, 23 December 2026: "prada: blăni, carne, monede,
    /// trofeu"). ALL THE NUMBERS ARE HERE, IN ONE PLACE, AND ARE PROVISIONAL (proposed by Claude, de hotărât): what each
    /// kind of enemy leaves, and the places with a loot of their own (the garrison of the bridge), which is the same
    /// however many held them. Given by the road's fights (<see cref="Calatoria"/>): the things go in the backpack as far
    /// as they fit, the rest waits ("N-ai loc pentru…"). What the furs and the hides are sold for is in the talks
    /// (vinde=blana:3: Surse/Baum/dialoguri_prada.txt, Surse/Satuc/discutii.txt).
    /// </summary>
    public static class Prada
    {
        /// <summary>A loot: coins and things, by the backpack's ids ("blana", "carne", "obiect:Pansament").</summary>
        public class Ce
        {
            public int monede;
            public readonly List<(string id, int cate)> lucruri;

            public Ce(int monede, params (string id, int cate)[] lucruri)
            {
                this.monede = monede;
                this.lucruri = lucruri.ToList();
            }
        }

        // ================================================================ THE NUMBERS (PROVISIONAL, de hotărât)

        /// <summary>By the fighter's name, what each one leaves. Whoever is not here leaves nothing.</summary>
        static readonly Dictionary<string, Ce> k_Tabel = new Dictionary<string, Ce>
        {
            ["Lup cenușiu"] = new Ce(0, ("blana", 1)),             // a pelt each, to be sold
            ["Mistreț"] = new Ce(0, ("carne", 3), ("piele", 1)),   // three meals and the hide
            ["Lup de ceață"] = new Ce(0, ("blana_ceata", 1)),   // 7 each; the last one often runs with his: 9-10 coins' worth a fight
            ["Scorburarul"] = new Ce(0, ("scoarta", 1)),         // 9
            ["Sălămâzdra"] = new Ce(0, ("venin", 1)),            // 9
            ["Pietrosul"] = new Ce(0, ("placa", 3)),             // 9
            ["Orc"] = new Ce(3),
            ["Aruncătorul"] = new Ce(3),
            ["Scutașul"] = new Ce(3),
            ["Vânătorul"] = new Ce(3),
            ["Stegarul"] = new Ce(6),                              // in no fight yet
            ["Zdrobitorul"] = new Ce(6),
            ["Toboșarul"] = new Ce(2),                             // in no fight yet
        };

        /// <summary>The garrison of the stone bridge: what is taken from those at the barrier, as soon as they are down (the
        /// potion serves in the respite), and from those in the palisade, with their stores (six rations' worth of food and
        /// drink). A sum for each of the two waves, however many orcs are in it (the combat plan, 5.5).</summary>
        [Uitat("a table")] public static readonly Ce Bariera = new Ce(9, ("obiect:Poțiune de viață", 1)),
                                  Palisada = new Ce(9, ("carne", 6), ("apa", 4), ("bere", 2));

        // ================================================================

        // how a thing is told in a sentence, in the journal and in the news; on the fight's page and in the backpack it has
        // its own name
        static readonly Dictionary<string, (string unu, string multe)> k_Vorbe = new Dictionary<string, (string, string)>
        {
            ["blana"] = ("o blană de lup", "blănuri de lup"),
            ["piele"] = ("o piele de mistreț", "piei de mistreț"),
            ["blana_ceata"] = ("o blană de lup de ceață", "blănuri de lup de ceață"),
            ["scoarta"] = ("o bucată de scoarță", "bucăți de scoarță"),
            ["venin"] = ("o glandă cu venin", "glande cu venin"),
            ["placa"] = ("o placă de piatră", "plăci de piatră"),
            ["carne"] = ("o bucată de carne", "bucăți de carne"),
            ["apa"] = ("o ploscă de apă", "ploști de apă"),
            ["bere"] = ("o halbă de bere", "halbe de bere"),
            ["obiect:Poțiune de viață"] = ("o poțiune de viață", "poțiuni de viață"),
        };

        /// <summary>What was taken, after it was given.</summary>
        public class Luat
        {
            /// <summary>Each thing with its picture, for the page at the fight's end: "+9 monede", "+3 Blănuri de lup".</summary>
            public readonly List<RaportLupta.Lucru> lucruri = new List<RaportLupta.Lucru>();
            /// <summary>All of it went in the backpack; what didn't fit waits.</summary>
            public bool incape = true;
            internal readonly List<string> vorbe = new List<string>();

            /// <summary>In a sentence ("3 bucăți de carne și o piele de mistreț"); empty = nothing.</summary>
            public string Vorbe => vorbe.Count < 2 ? string.Concat(vorbe)
                : string.Join(", ", vorbe.Take(vorbe.Count - 1)) + " și " + vorbe[vorbe.Count - 1];
        }

        /// <summary>What the beaten ones leave, each by his kind.</summary>
        public static Ce DeLa(IEnumerable<FisaLuptator> invinsi)
        {
            var tot = new Ce(0);
            foreach (var f in invinsi)
            {
                if (f == null || !k_Tabel.TryGetValue(f.nume, out var c)) continue;
                tot.monede += c.monede;
                foreach (var (id, cate) in c.lucruri)
                {
                    int i = tot.lucruri.FindIndex(x => x.id == id);
                    if (i < 0) tot.lucruri.Add((id, cate));
                    else tot.lucruri[i] = (id, tot.lucruri[i].cate + cate);
                }
            }
            return tot;
        }

        /// <summary>What was struck off these in the fight stays on the ground even if they run: the Pietros's plates.</summary>
        static readonly HashSet<string> k_LasaSiFugind = new HashSet<string> { "Pietrosul" };

        /// <summary>A loot without what those who ran took with them (a wolf, his pelt).</summary>
        public static Ce Fara(Ce ce, IEnumerable<FisaLuptator> fugiti)
        {
            var luat = DeLa(fugiti.Where(f => f != null && !k_LasaSiFugind.Contains(f.nume)));
            return new Ce(Mathf.Max(0, ce.monede - luat.monede),
                ce.lucruri.Select(x => (x.id, x.cate - luat.lucruri.Where(y => y.id == x.id).Sum(y => y.cate))).Where(x => x.Item2 > 0).ToArray());
        }

        /// <summary>Gives the group a loot: the coins in the purse, the things in the backpack.</summary>
        public static Luat Da(Ce ce)
        {
            var luat = new Luat();
            if (ce.monede > 0)
            {
                Grupul.Monede += ce.monede;
                string monede = HartaSectorului.Cate(ce.monede, "monedă", "monede");
                luat.lucruri.Add(new RaportLupta.Lucru { monede = true, text = "+" + monede });
                luat.vorbe.Add(ce.monede == 1 ? "o monedă" : monede);
            }
            foreach (var (id, cate) in ce.lucruri)
            {
                if (cate <= 0) continue;
                if (Rucsacul.Primeste(id, cate) < cate) luat.incape = false;
                luat.lucruri.Add(new RaportLupta.Lucru { icon = Rucsacul.Icon(id), text = $"+{cate} {Ratia.Al(id)?.Cate(cate) ?? Rucsacul.Nume(id)}" });
                luat.vorbe.Add(!k_Vorbe.TryGetValue(id, out var v) ? $"{cate} {Rucsacul.Nume(id)}" : cate == 1 ? v.unu : HartaSectorului.Cate(cate, v.unu, v.multe));
            }
            return luat;
        }
    }
}
