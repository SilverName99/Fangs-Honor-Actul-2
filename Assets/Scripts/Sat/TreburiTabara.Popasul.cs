using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    // The wood the group finds and can carry, and what a named stop changes of the night (Calatoria.Popasuri.cs): one gift or one
    // fault each. The night itself, in its order, is TreburiTabara.Treci. All the numbers are PROVISIONAL (proposed by Claude).
    public static partial class TreburiTabara
    {
        public const int PlafonLemne = 4;   // the armfuls that can be carried, on foot or in the saddle (the saddlebags are for food)
        public const int LemnePeSeara = 2;  // the most one brings in an evening (a stop may add to it)

        /// <summary>What a rule of the stop says (<paramref name="lipsa"/>: no stop, or nothing of it).</summary>
        public static float Regula(Calatoria.LocDePopas popas, string cheie, float lipsa = 0f) => popas != null ? popas.Cat(cheie, lipsa) : lipsa;

        // ---------------------------------------------------------------- the wood

        static float LemnePeAici(Grupul.Membru m, string teren) => PricepereLemne(m) * Locul(teren).lemne;

        /// <summary>How many armfuls one brings tonight, from-to: his skill times the land, whole, with a chance of one more for
        /// what is over; in the forest at least one.</summary>
        public static (int min, int max) LemneIntre(Grupul.Membru m, string teren, Calatoria.LocDePopas popas = null)
        {
            float cat = LemnePeAici(m, teren);
            int macar = teren == "padure" ? 1 : 0, inPlus = Mathf.RoundToInt(Regula(popas, "adunat"));
            return (Mathf.Clamp(Mathf.FloorToInt(cat + 0.001f), macar, LemnePeSeara) + inPlus, Mathf.Clamp(Mathf.CeilToInt(cat - 0.001f), macar, LemnePeSeara) + inPlus);
        }

        static int LemneAdunate(Grupul.Membru m, string teren, Calatoria.LocDePopas popas)
        {
            var (min, max) = LemneIntre(m, teren, popas);
            return max > min && Random.value < Mathf.Repeat(LemnePeAici(m, teren), 1f) ? max : min;
        }

        /// <summary>The chance (0..1) that the fire burns tonight: with what is carried, what the stop gives, and what those sent for
        /// wood may find.</summary>
        public static float SansaFocului(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi, string teren, Calatoria.LocDePopas popas)
        {
            if (LemneleFocului(popas) == 0 || Grupul.Lemne + Regula(popas, "lemne") >= 1f) return 1f;
            float fara = 1f;
            foreach (var kv in treburi)
                if (kv.Value == Treaba.Lemne)
                {
                    var (min, max) = LemneIntre(kv.Key, teren, popas);
                    fara *= min > 0 ? 0f : max > 0 ? 1f - Mathf.Repeat(LemnePeAici(kv.Key, teren), 1f) : 1f;
                }
            return 1f - fara;
        }

        /// <summary>Wood found by day, on the road, as far as it can be carried; how many armfuls went in the backpack.</summary>
        public static int PrimesteLemne(int n)
        {
            n = Mathf.Min(n, PlafonLemne - Grupul.Lemne, Rucsacul.Incape("lemne", n));   // (what is over stays where it was)
            return n > 0 ? Rucsacul.Primeste("lemne", n) : 0;
        }

        // ---------------------------------------------------------------- the night at a named stop, in Treci's order

        /// <summary>How many armfuls the fire takes there: one, as everywhere, two on the windy ridge, none by the burnt beam.</summary>
        public static int LemneleFocului(Calatoria.LocDePopas popas) => Mathf.RoundToInt(Regula(popas, "lemne_foc", 1f));

        // what lies ready by the old hearth
        static void LaSosire(Noapte n, Calatoria.LocDePopas popas)
        {
            int lemne = Mathf.RoundToInt(Regula(popas, "lemne"));
            if (lemne <= 0) return;
            Grupul.Lemne += lemne;
            n.linii.Add($"Lângă vatră am găsit un braț de lemne uscate. {Verde($"+{HartaSectorului.Cate(lemne, "braț", "brațe")} de lemne")}");
        }

        // the fire, all night long, its own row the last; what the morning finds beyond what can be carried stays by the hearth
        static void Focul(Noapte n, Calatoria.LocDePopas popas)
        {
            int cere = LemneleFocului(popas), arse = Mathf.Min(cere, Grupul.Lemne);
            n.arde = cere == 0 || arse > 0;
            Grupul.Lemne -= arse;
            int peste = Grupul.Lemne - PlafonLemne;
            if (peste > 0)
            {
                Grupul.Lemne = PlafonLemne;
                n.linii.Add($"Mai mult de patru brațe nu se pot duce: {(peste == 1 ? "unul rămâne" : peste + " rămân")} lângă vatră.");
            }
            string minus = Rosu($"−{HartaSectorului.Cate(arse, "braț", "brațe")} de lemne");
            n.linii.Add(!n.arde ? (Regula(popas, "cald") > 0f ? "Fără foc, dar aici nu e frig. Fiarele găsesc însă tabăra mai ușor." : Rosu("Fără foc: o noapte rece, iar fiarele găsesc tabăra mai ușor."))
                : cere == 0 ? "Focul arde toată noaptea, din lemnul găsit pe loc."
                : cere == 1 ? $"Focul arde toată noaptea. {minus}"
                : arse > 1 ? $"Vântul trage de flacără: focul a ars două brațe. {minus}"
                : $"Focul arde cu ce avem; vântul îl culcă la pământ. {minus}");
        }

        /// <summary>The watch as the stop makes it: worth double under the lone tree, one more under the sheepfold.</summary>
        public static int PazaLa(int paza, Calatoria.LocDePopas popas) =>
            popas == null || !popas.Are("straja") ? paza : popas.StrajaDubla ? paza * Mathf.RoundToInt(popas.Cat("straja")) : paza + Mathf.RoundToInt(popas.Cat("straja"));

        /// <summary>The chance of an attack tonight, at this stop.</summary>
        public static float SansaAtac(string teren, bool foc, bool ploua, int paza, Calatoria.LocDePopas popas) =>
            SansaAtac(teren, foc, ploua, PazaLa(paza, popas)) * Regula(popas, "atac", 1f);

        // what those awake made of the fresh tracks
        static void DupaVeghe(Noapte n, IReadOnlyDictionary<Grupul.Membru, Treaba> t, Calatoria.LocDePopas popas, int ziuaMaine)
        {
            var treji = Treji(t);
            if (treji.Count == 0 || Regula(popas, "vede") <= 0f) return;
            var e = Calatoria.Prevede(ziuaMaine, "văzut de cel de strajă");
            bool mai = treji.Count > 1 || treji[0].fisa.nume.Contains(" și ");   // ("Kaia și Ember" are two)
            n.linii.Add($"{Nume(treji)}, de strajă, {(mai ? "au" : "a")} citit urmele din jurul taberei: {(e != null ? $"mâine ne așteaptă {Calatoria.CeSeVede(e)}" : "se duc departe de drumul nostru")}.");
        }

        static List<Grupul.Membru> Treji(IReadOnlyDictionary<Grupul.Membru, Treaba> t) => t.Where(kv => Toate[kv.Value].vegheaza).Select(kv => kv.Key).ToList();

        /// <summary>The corner of the ruined house: whoever keeps watch there is not tired the next day.</summary>
        public static bool StrajaOdihnita(Calatoria.LocDePopas popas) => Regula(popas, "straja_odihnita") > 0f;

        /// <summary>The health a night's rest gives back at this stop.</summary>
        public static int Odihna(bool foc, Calatoria.LocDePopas popas) =>
            (foc || Regula(popas, "cald") > 0f ? OdihnaCuFoc : CuPatura(foc, popas) ? Animale.OdihnaCuPatura : OdihnaFaraFoc) + Mathf.RoundToInt(Regula(popas, "odihna"));

        // a cold night, with the saddle's blanket over them
        static bool CuPatura(bool foc, Calatoria.LocDePopas popas) => !foc && Regula(popas, "cald") <= 0f && Animale.ArePatura;

        // the fish of the brook, the water of the spring: at dawn, or before they lay down when the wolves come (after the fight
        // nobody reads this any more)
        static bool DinApa(Noapte n, Calatoria.LocDePopas popas, string cand)
        {
            int ratii = Mathf.RoundToInt(Regula(popas, "ratii")), apa = Mathf.RoundToInt(Regula(popas, "apa"));
            if (ratii > 0) n.linii.Add($"{cand} am prins doi păstrăvi sub pietre.{Intrat("ratii", ratii, x => HartaSectorului.Cate(x, "rație", "rații"))}");
            if (apa > 0) n.linii.Add($"{cand} am umplut ploștile la izvor.{Intrat("apa", apa, x => $"{x} Apă")}");
            return ratii > 0 || apa > 0;
        }

        // into the backpack as far as it fits; the rest is asked about in the morning ("N-ai loc pentru…")
        static string Intrat(string id, int cate, System.Func<int, string> text)
        {
            int intra = Rucsacul.Primeste(id, cate);
            return intra > 0 ? " " + Verde("+" + text(intra)) : "";
        }
    }
}
