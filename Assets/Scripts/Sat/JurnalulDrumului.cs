using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road's journal (interfata_actul2.md: "eventual și un jurnal al drumului, ce s-a întâmplat, zi cu zi"):
    /// written by itself as the group goes, the setting out and the arrivals, the nights in the camp, what happened on
    /// the road and the fights. The book shows it, day by day.
    /// </summary>
    public static class JurnalulDrumului
    {
        public struct Intrare
        {
            public int ziua;
            public float ora;
            public string text;
            public bool rau;   // a defeat: in red-brown ink
        }

        [Salvat] static readonly List<Intrare> s_Intrari = new List<Intrare>();

        public static IReadOnlyList<Intrare> Intrari => s_Intrari;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Intrari.Clear();

        /// <summary>Writes a line, at the day and the hour of now, or at <paramref name="oraTotala"/> (hours since the first
        /// day's midnight), when what it tells ends later than the clock shows (Roderick's lesson).
        /// <paramref name="rau"/>: a defeat.</summary>
        public static void Scrie(string text, float? oraTotala = null, bool rau = false)
        {
            var mz = TimpSat.Momentul;
            float ora = oraTotala ?? (mz != null ? mz.OraTotalaTinta : 12f);
            s_Intrari.Add(new Intrare { ziua = 1 + Mathf.FloorToInt(ora / 24f), ora = Mathf.Repeat(ora, 24f), text = InVorbeleLui(text), rau = rau });
        }

        /// <summary>It is in Vale's hand: in it, and on a stage's page, his uncle and the smith are not called by their bare names, as
        /// the lines that name people by their sheets do ("Roderick și Bram s-au întors la Baum.").</summary>
        public static string InVorbeleLui(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            foreach (var (nume, el, lui) in new[] { ("Roderick", "unchiul", "unchiului"), ("Bram", "domnul", "domnului") })
            {
                s = Regex.Replace(s, $@"\blui {nume}\b", $"{lui} {nume}");
                s = Regex.Replace(s, $@"(?<!(?i:{el}|{lui}) )\b{nume}\b", $"{el} {nume}");
            }
            return Regex.Replace(s, @"(?:^|(?<=[.!?] ))[ud](?=nchiul|omnul)", m => m.Value.ToUpperInvariant());
        }
    }
}
