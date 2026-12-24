using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road's journal (interfata_actul2.md: "eventual și un jurnal al drumului, ce s-a întâmplat, zi cu zi"):
    /// written by itself as the group goes, the setting out and the arrivals, the nights in the camp, what happened on
    /// the road and the fights. The book shows it, day by day. Kept while the game runs (no saves yet).
    /// </summary>
    public static class JurnalulDrumului
    {
        public struct Intrare
        {
            public int ziua;
            public float ora;
            public string text;
        }

        static readonly List<Intrare> s_Intrari = new List<Intrare>();

        public static IReadOnlyList<Intrare> Intrari => s_Intrari;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Intrari.Clear();

        /// <summary>Writes a line, at the day and the hour of now, or at <paramref name="oraTotala"/> (hours since the first
        /// day's midnight), when what it tells ends later than the clock shows (Roderick's lesson).</summary>
        public static void Scrie(string text, float? oraTotala = null)
        {
            var mz = TimpSat.Momentul;
            float ora = oraTotala ?? (mz != null ? mz.OraTotalaTinta : 12f);
            s_Intrari.Add(new Intrare { ziua = 1 + Mathf.FloorToInt(ora / 24f), ora = Mathf.Repeat(ora, 24f), text = text });
        }
    }
}
