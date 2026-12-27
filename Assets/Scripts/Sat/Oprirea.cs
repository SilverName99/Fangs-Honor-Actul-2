using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The stop on the road ("Oprește", on the band; accepted by the author, 23 December 2026: a way once begun can be
    /// stopped or turned back): what can be done there, each with what it costs, on the panel of the road's events. The
    /// same on the sector's map and on the road seen up close; turning back and going elsewhere are done on the map
    /// (HartaSectorului.Oprire). The words are PROVISIONAL (proposed by Claude).
    /// </summary>
    public static class Oprirea
    {
        /// <summary>What was chosen (the option's own word); null or empty = the walk goes on.</summary>
        public const string Tabara = "tabara_aici", Inapoi = "inapoi", Altundeva = "altundeva";

        /// <summary>Where the group stands, by the land, as the story says it.</summary>
        public static string Unde(string teren) => teren switch
        {
            "padure" => "în pădure",
            "lanuri" => "între lanuri",
            "podis" => "pe podiș",
            "pod" => "lângă pod",
            _ => "în câmp deschis",
        };

        /// <summary>The panel's words and options, at the hour <paramref name="acum"/>. <paramref name="deUnde"/>: the
        /// place left last, to turn back to, by its name (null = none, or the way already leads there), and how many hours of
        /// walking it is away (below 0: not known here). <paramref name="inapoi"/>: the way back, where it is planned (the map);
        /// else they go back over the land they have come through.</summary>
        public static Calatoria.Eveniment Panoul(float acum, string deUnde, float oreInapoi, HartaSectorului.Plan inapoi = null)
        {
            var p = Calatoria.Plan;
            float rest = p.oreMers - Calatoria.Mers, ora = Mathf.Repeat(acum, 24f);
            // (what is left of the day is what a camp made now gives up)
            string timp = ora >= p.plecare && ora < p.seara ? $"Până seara mai avem {BandaDrumului.Sferturi(p.seara - ora)}." : "E noapte.";
            var e = new Calatoria.Eveniment
            {
                id = "oprire", titlu = "Ne oprim puțin",
                text = $"Ne-am tras la marginea drumului, {Unde(Calatoria.Teren)}. {timp}",
            };
            int oameni = Grupul.Membri.Count;
            var apoi = new List<float>();   // (after how many hours of walking each night after the one here comes)
            var dupa = Calatoria.Socoteste(rest, Calatoria.ZoriDupa(acum), true, apoi);
            int damb = Animale.DinDesagi(Calatoria.TerenulTaberei) + apoi.Sum(o => Animale.DinDesagi(p.TerenLa((Calatoria.Mers + o) / Mathf.Max(0.01f, p.oreMers))));
            e.optiuni.Add(new Calatoria.Optiune { text = "(Facem tabără aici.)", efecte = Tabara,
                pret = $"{HartaSectorului.PretRatii((1 + dupa.nopti) * oameni + damb)}|ajungi {Cand(dupa.sosire, acum)}" });
            if (deUnde != null)
            {
                string pret = null;
                if (oreInapoi >= 0f)
                {
                    var popasuri = new List<float>();
                    var i = Calatoria.Socoteste(oreInapoi, acum, false, popasuri);
                    pret = $"ajungi {Cand(i.sosire, acum)}";
                    string Teren(float o) => inapoi != null ? inapoi.TerenLa(o / Mathf.Max(0.01f, inapoi.oreMers)) : p.TerenLa((Calatoria.Mers - o) / Mathf.Max(0.01f, p.oreMers));
                    if (i.nopti > 0) pret = $"{HartaSectorului.PretRatii(i.nopti * oameni + popasuri.Sum(o => Animale.DinDesagi(Teren(o))))}|{pret}";
                }
                e.optiuni.Add(new Calatoria.Optiune { text = $"(Ne întoarcem la {HartaSectorului.FaraArticol(deUnde)}.)", efecte = Inapoi, pret = pret });
            }
            e.optiuni.Add(new Calatoria.Optiune { text = "(Mergem în altă parte.)", efecte = Altundeva, pret = "alegi pe hartă" });
            int nopti = Mathf.Max(0, p.popasuri.Count - Calatoria.Popas);   // (all the prices are of the whole way still to go: they can be weighed one against another)
            e.optiuni.Add(new Calatoria.Optiune { text = "(Mergem mai departe.)", pret = $"{(nopti > 0 ? HartaSectorului.PretRatii(nopti * oameni + p.RatiiDamb(Calatoria.Popas)) + "|" : "")}ajungi {Cand(p.sosire, acum)}" });
            return e;
        }

        /// <summary>"azi, ~18:45", "mâine, ~10:15", "19 Brumărel, ~16:30".</summary>
        public static string Cand(float t, float acum) => $"{HartaSectorului.ZiuaScurta(t, acum)}, ~{HartaSectorului.Ora(t)}";

        /// <summary>A camp made before the evening: the hours until dusk pass first (then the camp, as on any evening).</summary>
        public static IEnumerator PanaSeara()
        {
            var mz = TimpSat.Momentul;
            var p = Calatoria.Plan;
            if (mz == null || p == null) yield break;
            float ora = Mathf.Repeat(mz.OraTotala, 24f);
            if (ora < p.plecare || ora >= p.seara - 0.05f) yield break;
            mz.AvanseazaOra(p.seara - ora, 1.6f);
            while (mz.OraSeMisca) yield return null;
        }
    }
}
