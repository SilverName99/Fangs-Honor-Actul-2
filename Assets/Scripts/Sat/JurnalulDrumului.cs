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

        /// <summary>Writes a line, at the day and the hour of now.</summary>
        public static void Scrie(string text)
        {
            var mz = TimpSat.Momentul;
            s_Intrari.Add(new Intrare { ziua = mz != null ? mz.ZiuaTinta : 1, ora = mz != null ? Mathf.Repeat(mz.OraTotalaTinta, 24f) : 12f, text = text });
        }
    }
}
