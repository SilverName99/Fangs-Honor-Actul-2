using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The group on the road, as people (chosen by the author, 23 December 2026; the numbers and the words are proposed by
    /// Claude, PROVISIONAL): whose counsel is followed at what happens on the way, what it does to his trust, and the word given
    /// to each at the leaving, kept or broken by what is done in the evenings and answered where the stage ends. A stage is the
    /// way between two villages: turning back to the one they set out from does not end it.
    /// </summary>
    public static class GrupulPeDrum
    {
        /// <summary>The village the stage under way began from (null = none yet, or a journey saved on its first road before the
        /// game kept this: that one began at home).</summary>
        [Salvat] static string s_DinSatul;
        const string k_Acasa = "baum";

        /// <summary>The last evening after which someone's armour was still dented in the morning (<see cref="Seara"/>; 0 =
        /// none).</summary>
        [Salvat] static int s_SearaCrapata;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_DinSatul = null;
            s_SearaCrapata = 0;
        }

        /// <summary>The group sets out from a village.</summary>
        public static void Pleaca(string sat) => s_DinSatul = sat;

        /// <summary>The group comes to a village: whether the stage ends here (another than the one it began from).</summary>
        public static bool CapatDeEtapa(string sat) => sat != (s_DinSatul ?? k_Acasa);

        // ---------------------------------------------------------------- trust, in words

        /// <summary>What is said when someone's trust has risen, or fallen: on its plate, under what follows an event; or,
        /// with <paramref name="eticheta"/>, in brackets, after a line of the camp or under his face.</summary>
        public static string RandIncredere(string nume, bool eticheta = false)
        {
            string s = $"ncrederea {Al(nume)}: {Grupul.IncredereaLui(nume)} din {Grupul.IncredereMax}";
            return eticheta ? $"(î{s})" : "Î" + s;
        }

        /// <summary>The same where it has just risen: at 3 and at 5, also what he does from now on in a fight (not said of one who
        /// goes home from where this way ends: Roderick and Bram, at Rast).</summary>
        public static string RandCrescut(string nume, bool eticheta = false)
        {
            string s = RandIncredere(nume, eticheta), nou = Deschis(nume);
            if (Calatoria.Ajuns && Calatoria.Plan is { } p && Grupul.PanaUnde(nume) == p.spre.id) nou = null;
            return nou == null ? s : eticheta ? $"{s.TrimEnd(')')}; de acum, în luptă: {nou})" : $"{s}. De acum, în luptă: {nou}.";
        }

        /// <summary>The same where it has just fallen (the story alone does that: the orc in Morwen's hut).</summary>
        public static string RandScazut(string nume) => $"Încrederea {Al(nume)} {Scade}: {Grupul.IncredereaLui(nume)} din {Grupul.IncredereMax}";
        public const string Scade = "scade";   // (by this word the row is red: DialogSat)

        /// <summary>The name of what his trust, risen to where it is now, has just opened in a fight (null = nothing).</summary>
        public static string Deschis(string nume) => Praguri(nume).Where(p => p.la == Grupul.IncredereaLui(nume)).Select(p => p.nume).FirstOrDefault();

        // what one's trust opens in a fight (LuptaPeRunde.Grup.cs), as Vale writes it in the book: at 3, then at 5
        [Uitat("a table")] static readonly Dictionary<string, (string gest, string inDoi)> k_Praguri = new Dictionary<string, (string, string)>
        {
            ["Fratele Elian"] = ("îmi pune Scutul de lumină", "Când Scutul lui de lumină oprește o lovitură dată mie, cel care a dat-o capătă Orbire și își pierde tura."),
            ["Finn"] = ("aruncă un cuțit în cine m-a lovit", "Când Lovitura cu scutul îi dă cuiva Amețeală, aruncă pe loc un cuțit în el."),
            ["Roderick"] = ("răspunde loviturii date de aproape", "Cât ține Riposta lui, răspunde și la loviturile de aproape date mie."),
            ["Bram"] = ("primește el loviturile o rundă întreagă", "Într-un inamic cu Amețeală, toporul lui lovește cu jumătate mai tare."),
        };

        /// <summary>What his trust opens in a fight: from how much, its name and what it does.</summary>
        public static IEnumerable<(int la, string nume, string ce)> Praguri(string nume)
        {
            if (!k_Praguri.TryGetValue(nume, out var p)) yield break;
            yield return (LuptaPeRunde.PragGest, LuptaPeRunde.NumeGest, $"Când mai am cel mult o treime din viață, {p.gest}. Unul din ei, o dată pe luptă.");
            yield return (LuptaPeRunde.PragInDoi, LuptaPeRunde.NumeInDoi(nume), p.inDoi);
        }

        /// <summary>Why his trust rises no more on this road; <paramref name="scurt"/>: in a few words, after his name.</summary>
        public static string RandPlafon(string nume, bool scurt = false)
        {
            string a = scurt ? Lui(nume) : Al(nume);
            return Grupul.IncredereaLui(nume) >= Grupul.IncredereMax ? $"Încrederea {a} e deja {Grupul.IncredereMax} din {Grupul.IncredereMax}."
                : scurt ? $"Încrederea {a} nu mai crește pe drumul ăsta."
                : $"Încrederea {a} a crescut deja cu {Grupul.IncrederePeEtapa} pe drumul ăsta: mai mult nu urcă până la capătul lui.";
        }

        /// <summary>Whose: "lui Finn", "Kaiei" (she is said alone, without Ember).</summary>
        public static string Al(string nume) => nume.StartsWith("Kaia") ? "Kaiei" : nume.StartsWith("Tessa") ? "Tessei" : "lui " + TreburiTabara.Scurt(nume);
        public static string Lui(string nume) => nume.StartsWith("Kaia") || nume.StartsWith("Tessa") ? "ei" : "lui";

        /// <summary>Of these, the one who trusts Vale least, before them all whoever's trust can still rise on this road (null =
        /// there is nobody but Vale).</summary>
        public static Grupul.Membru CelMaiNeincrezator(IEnumerable<Grupul.Membru> cine) =>
            cine.Where(m => m.fisa.nume != "Vale").OrderBy(m => Grupul.LaPlafon(m.fisa.nume)).ThenBy(m => Grupul.IncredereaLui(m.fisa.nume)).FirstOrDefault();

        // ---------------------------------------------------------------- the counsel

        /// <summary>An option is chosen: those who wanted it (PanouEveniment.Sfatuitori) trust Vale more, each once on a
        /// stage; nobody loses anything. The names of those whose trust has risen.</summary>
        public static List<string> AscultaSfatul(string eveniment, int nr, Calatoria.Optiune o = null) =>
            PanouEveniment.Sfatuitori(eveniment, nr, o).Select(s => s.cine).Where(cine => Grupul.AscultaSfatulLui(cine) && Grupul.CresteDeDrum(cine)).ToList();

        // ---------------------------------------------------------------- the word given

        /// <summary>What one of them asks for at the leaving, once in the game: Vale gives his word (Surse/Drum/grup.txt,
        /// fag_plecare), and the evenings on the road keep it or break it.</summary>
        public class Cuvant
        {
            public string nume, id;   // whose it is; in the signs: fag_dat_ (given), fag_calcat_ (broken), fag_spus_ (answered at the stage's end)
            public string vorba;      // what he asked for
            public string seara;      // what he would like tonight
            public string deCe;       // why tonight's plan breaks it
            public string calcat;     // how the night tells that it was broken
            public string cand;       // when he breaks it, as Vale writes it in the book
        }

        [Uitat("a table")] public static readonly Cuvant[] Cuvinte =
        {
            new Cuvant { nume = "Finn", id = "finn", vorba = "Nicio seară fără cină.", seara = "Întâi ceaunul, pe urmă restul. Cu burta goală nu ține nimeni de strajă.",
                         deCe = "nu ajung rațiile", calcat = "cineva s-a culcat flămând", cand = "în seara în care nu ajung rațiile pentru toți" },
            new Cuvant { nume = "Fratele Elian", id = "elian", vorba = "Niciun om lăsat la nevoie.", seara = "Vale, cine e rănit să stea lângă mine în seara asta. Restul mai așteaptă.",
                         deCe = "un rănit rămâne neoblojit", calcat = "un rănit a rămas neoblojit", cand = "când cineva sub jumătate din viață sau cu o rană grea rămâne neoblojit" },
            new Cuvant { nume = "Roderick", id = "roderick", vorba = "Cineva de strajă în fiecare noapte.", seara = "Cineva de strajă, băiete. Cine, alegi tu. Dar cineva.",
                         deCe = "nimeni de strajă", calcat = "n-a stat nimeni de strajă", cand = "în noaptea în care nu veghează nimeni" },
            new Cuvant { nume = "Bram", id = "bram", vorba = "Niciun fier lăsat rupt două nopți la rând.", seara = "Ce s-a crăpat azi se bate în seara asta. Mâine e mai greu de îndreptat.",
                         deCe = "a doua seară cu o armură crăpată", calcat = "o armură a rămas crăpată două seri la rând", cand = "dacă o armură rămâne crăpată două seri la rând" },
        };

        /// <summary>Vale has given him his word (whether he kept it or not).</summary>
        public static bool Dat(Cuvant c) => Povestea.Are("fag_dat_" + c.id);
        public static bool Calcat(Cuvant c) => Povestea.Are("fag_calcat_" + c.id);
        /// <summary>He has said at a stage's end what he thinks of it: it is over.</summary>
        public static bool Spus(Cuvant c) => Povestea.Are("fag_spus_" + c.id);

        /// <summary>To be kept still: given, not broken, not over, and he is with them.</summary>
        public static bool DeTinut(Cuvant c) => Dat(c) && !Calcat(c) && !Spus(c) && Grupul.InGrup(c.nume);

        /// <summary>The word given to him (null = he asked for none, or was not asked yet).</summary>
        public static Cuvant CuvantulDat(string nume) => System.Array.Find(Cuvinte, c => c.nume == nume && Dat(c));

        /// <summary>Someone of the group was not asked yet, at the leaving, what he wants of the road.</summary>
        public static bool DeIntrebat => Cuvinte.Any(c => Grupul.InGrup(c.nume) && !Dat(c));

        /// <summary>Whether what is done tonight keeps it (<paramref name="flamanzi"/>: how many go to bed hungry; <paramref
        /// name="cuAlifia"/>: the one tended with the ointment out of the backpack, null = nobody).</summary>
        public static bool SeTine(Cuvant c, IReadOnlyDictionary<Grupul.Membru, Treaba> treburi, int flamanzi, Calatoria.LocDePopas popas, Grupul.Membru cuAlifia = null)
        {
            bool Are(Treaba t) => treburi.Values.Contains(t);
            switch (c.id)
            {
                case "finn": return flamanzi == 0;
                case "elian": return Are(Treaba.Oblojirea) || treburi.Keys.All(m => m == cuAlifia || m.viata * 2 >= m.ViataMax && m.noptiRanaGrea == 0);
                case "roderick": return TreburiTabara.PazaLa(TreburiTabara.Paza(treburi.Values), popas) > 0;   // (the sheepfold's dogs are a watch too)
                case "bram": return Are(Treaba.Nicovala) || !CrapataAseara || treburi.Keys.All(m => m.armura >= m.ArmuraMax);
            }
            return true;
        }

        /// <summary>The words that this evening breaks, of those to be kept still.</summary>
        public static List<Cuvant> SeCalca(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi, int flamanzi, Calatoria.LocDePopas popas, Grupul.Membru cuAlifia = null) =>
            Cuvinte.Where(c => DeTinut(c) && !SeTine(c, treburi, flamanzi, popas, cuAlifia)).ToList();

        /// <summary>They have gone to bed like this: those words are broken for good, each once. Which.</summary>
        public static List<Cuvant> Calca(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi, int flamanzi, Calatoria.LocDePopas popas, Grupul.Membru cuAlifia = null)
        {
            var l = SeCalca(treburi, flamanzi, popas, cuAlifia);
            foreach (var c in l) Povestea.Pune("fag_calcat_" + c.id);
            return l;
        }

        // the evenings, counted from the first day's: until noon it is still the last one
        static int Seara => TimpSat.Momentul != null ? Mathf.FloorToInt((TimpSat.Momentul.OraTotalaTinta + 12f) / 24f) : 0;

        // someone's armour stayed dented through last evening's camp too (a night in a village between them makes it another matter)
        static bool CrapataAseara => s_SearaCrapata > 0 && s_SearaCrapata == Seara - 1;

        /// <summary>The camp's night is over, before the clock goes on: whether any armour stays dented is kept for the next
        /// one.</summary>
        public static void DupaNoapte(IEnumerable<Grupul.Membru> cine) => s_SearaCrapata = cine.Any(m => m.armura < m.ArmuraMax) ? Seara : 0;

        // ---------------------------------------------------------------- the end of a stage

        /// <summary>The stage's end, at another village: made while they are all still together and the words are not answered yet,
        /// it knows afterwards what the page says of the group.</summary>
        public class Sfarsit
        {
            readonly List<Cuvant> m_Cuvinte = Cuvinte.Where(c => Dat(c) && !Spus(c) && Grupul.InGrup(c.nume)).ToList();
            readonly List<(string nume, int avea)> m_Oameni = Grupul.Membri.Select(m => m.fisa.nume).Where(n => n != "Vale").Select(n => (n, Grupul.IncredereaLui(n))).ToList();

            /// <summary>Somebody has something to say of the word given to him (Surse/Drum/grup.txt, fag_sosire).</summary>
            public bool DeRaspuns => m_Cuvinte.Count > 0;

            List<string> Oamenii(bool calcat) => m_Cuvinte.Where(c => Spus(c) && Calcat(c) == calcat).Select(c => TreburiTabara.Scurt(c.nume)).ToList();

            /// <summary>The page's rows, once the words are answered: whose word was kept, whose broken, and by how much each one's
            /// trust has risen since they set out. <paramref name="sfatul"/>: a sentence after them (null = none). To be asked for
            /// before the counts begin anew (Grupul.EtapaNoua).</summary>
            public List<(Etapa.Fel fel, string text)> Randuri(string sfatul)
            {
                var r = new List<(Etapa.Fel, string)>();
                List<string> tinut = Oamenii(false), calcat = Oamenii(true), cuvinte = new List<string>();
                if (tinut.Count > 0) cuvinte.Add(Pergament.In(Pergament.Verde, $"Cuvânt ținut: {string.Join(", ", tinut)}."));
                if (calcat.Count > 0) cuvinte.Add(Pergament.In(Pergament.Rosu, $"Cuvânt călcat: {string.Join(", ", calcat)}."));
                if (cuvinte.Count > 0) r.Add((Etapa.Fel.Cuvant, string.Join(" ", cuvinte)));
                // (what the road gave, and what the answer to a word kept has added)
                var crescut = m_Oameni.Select(o => (o.nume, cu: Grupul.CrescutPeEtapa(o.nume) + Grupul.IncredereaLui(o.nume) - o.avea)).Where(o => o.cu > 0)
                                      .Select(o => $"{TreburiTabara.Scurt(o.nume)}\u00A0+{o.cu}").ToList();
                if (crescut.Count > 0) r.Add((Etapa.Fel.Incredere, $"Încrederea: {string.Join(", ", crescut)}.{(sfatul != null ? " " + sfatul : "")}"));
                return r;
            }

            /// <summary>The same words in the journal (null = none was answered).</summary>
            public string InJurnal()
            {
                List<string> tinut = Oamenii(false), calcat = Oamenii(true);
                string Cu(List<string> l) => "față de " + (l.Count == 1 ? l[0] : string.Join(", ", l.Take(l.Count - 1)) + " și " + l[l.Count - 1]);
                return tinut.Count + calcat.Count == 0 ? null
                    : "Cuvântul dat la plecare: " + (tinut.Count > 0 ? $"l-am ținut {Cu(tinut)}" : "") + (tinut.Count > 0 && calcat.Count > 0 ? "; " : "") + (calcat.Count > 0 ? $"l-am călcat {Cu(calcat)}" : "") + ".";
            }
        }

        // ---------------------------------------------------------------- in the book

        /// <summary>What Vale writes under one's trust: what this road has given it, and the word given to him.</summary>
        public static List<string> InCarte(string nume)
        {
            var l = new List<string>();
            int n = Grupul.CrescutPeEtapa(nume);
            bool plin = Grupul.IncredereaLui(nume) >= Grupul.IncredereMax;
            if (n >= Grupul.IncrederePeEtapa) l.Add($"Pe drumul ăsta a crescut cu {n}: mai mult nu urcă până la capătul lui.");
            else if (n > 0 && !plin) l.Add($"Pe drumul ăsta a crescut cu {n}, din cel mult {Grupul.IncrederePeEtapa}.");
            else if (Calatoria.Activa && !plin) l.Add($"Pe un drum crește cu cel mult {Grupul.IncrederePeEtapa}.");
            var c = CuvantulDat(nume);
            if (c != null)
                l.Add($"<b>Cuvântul dat:</b> „{c.vorba}” " + (Calcat(c) ? Pergament.In(Pergament.Rosu, "L-am călcat.") : Spus(c) ? Pergament.In(Pergament.Verde, "L-am ținut.") : $"Îl calc {c.cand}. {Pergament.In(Pergament.Verde, "Ținut până acum.")}"));
            return l;
        }
    }
}
