using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FangsHonor.Sat
{
    // The named stops (accepted by the author, 23 December 2026; the names, the gifts and the numbers are PROVISIONAL, proposed
    // by Claude): a camp on the road has its name, and one gift or one fault for that night alone (sector_popas= in
    // Surse/Sector7/sector.txt). Which one: the one asked for at a place ("(Rămânem la noapte...)"); else that of a place just
    // ahead, to which the group still walks in the evening, or just passed; else one drawn by the land. Each comes once on a way;
    // when a land has none left, an ordinary camp. What each changes of the night is in TreburiTabara.Popasul.cs.
    public static partial class Calatoria
    {
        /// <summary>A named stop: where it is, its rule, its line and Vale's words.</summary>
        [Serializable]
        public class LocDePopas
        {
            public string id, nume;
            [Tooltip("Popasul unui loc: nodul lui de pe hartă (gol = se trage după teren).")]
            public string nod;
            [Tooltip("Cu câte ore de mers înainte de nod și după el mai e popasul lui.")]
            public float inainte, dupa;
            [Tooltip("Se trage dintre cele ale terenului acesta (gol = e popasul unui loc).")]
            public string teren;
            [Tooltip("Darul sau hiba nopții: atac=0.5;vede=1...")]
            public string regula;
            [Tooltip("Regula în cuvinte, pe un rând; ce se citește la sosire, în vocea lui Vale.")]
            public string rand, text;

            public bool Are(string cheie) => Chei(regula).ContainsKey(cheie);

            /// <summary>A number of its rule ("atac=0.5", "odihna=+1", "straja=x2": 2); <paramref name="lipsa"/> when the rule
            /// says nothing of it.</summary>
            public float Cat(string cheie, float lipsa = 0f) => Chei(regula).TryGetValue(cheie, out var v) ? Numar(v.TrimStart('x')) : lipsa;

            /// <summary>"straja=x2": whoever keeps watch is worth two; "straja=+1": one more, with nobody awake (the dogs).</summary>
            public bool StrajaDubla => Chei(regula).TryGetValue("straja", out var v) && v.StartsWith("x");
        }

        [Uitat("filled by the sector's map when it opens")] public static readonly List<LocDePopas> LocuriDePopas = new List<LocDePopas>();

        /// <summary>Those that came on this way, by their ids.</summary>
        [Salvat] static readonly HashSet<string> s_PopasuriFolosite = new HashSet<string>();

        /// <summary>Those slept at on the whole journey: of a land's, one not known yet comes first (the great road is two ways, and
        /// the open field came on both).</summary>
        [Salvat] static readonly HashSet<string> s_PopasuriStiute = new HashSet<string>();

        // tonight's, chosen when the camp is made (null = an ordinary one); the one a place's option asked for (popas=)
        [Uitat("of the evening under way: nothing is saved in one")] static string s_PopasAcum, s_PopasCerut;
        [Uitat("of the evening under way: nothing is saved in one")] static bool s_PopasAles;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaPopasurile()
        {
            LocuriDePopas.Clear();
            s_PopasuriStiute.Clear();
            PopasuriNoi();
        }

        // another way: every named stop may come again
        static void PopasuriNoi()
        {
            s_PopasuriFolosite.Clear();
            SeaTrecut();
        }

        // the evening is over
        static void SeaTrecut()
        {
            s_PopasAcum = s_PopasCerut = null;
            s_PopasAles = false;
        }

        /// <summary>The land tonight's camp is on: that of the road just walked (a place may stand where two lands meet).</summary>
        public static string TerenulTaberei => Plan?.TerenLa(Mathf.Max(0f, Mers - 0.05f) / Mathf.Max(0.01f, Plan.oreMers));

        /// <summary>The named stop of tonight's camp, chosen when it is first asked (null = an ordinary camp).</summary>
        public static LocDePopas PopasulDeAcum()
        {
            if (Plan == null && s_PopasCerut == null) return null;   // (the camp at the garrison's bridge)
            if (!s_PopasAles)
            {
                var p = s_PopasCerut != null ? LocuriDePopas.Find(x => x.id == s_PopasCerut) : null;
                p = p ?? LocuriDePopas.Find(x => LaPopas(Plan, x, Mers));
                if (p == null)
                {
                    var l = LocuriDePopas.Where(x => x.teren == TerenulTaberei && !s_PopasuriFolosite.Contains(x.id)).ToList();
                    if (l.Exists(x => !s_PopasuriStiute.Contains(x.id))) l.RemoveAll(x => s_PopasuriStiute.Contains(x.id));
                    if (l.Count > 0) p = l[Random.Range(0, l.Count)];
                }
                if (p != null && s_PopasuriFolosite.Add(p.id)) s_PopasuriStiute.Add(p.id);
                s_PopasAcum = p?.id;
                s_PopasAles = true;
            }
            return s_PopasAcum != null ? LocuriDePopas.Find(x => x.id == s_PopasAcum) : null;
        }

        /// <summary>The camp made at the place where a way has just ended (HartaSectorului.TabaraLaLoc): that place's stop, if it
        /// has one.</summary>
        public static void TabaraLaCapat(string nod) => s_PopasCerut = LocuriDePopas.Find(x => x.nod == nod)?.id;

        // a place's stop, not yet used, with the group there or just past it
        static bool LaPopas(HartaSectorului.Plan p, LocDePopas x, float mers) =>
            OreLaPopas(p, x) is float la && mers >= la - 0.01f && mers <= la + x.dupa;

        // after how many hours of this way a place's stop is; null = it is not on it, or it is its end, or it came already
        static float? OreLaPopas(HartaSectorului.Plan p, LocDePopas x) =>
            !string.IsNullOrEmpty(x.nod) && !s_PopasuriFolosite.Contains(x.id) && p.OreLaNod(x.nod) is float la && la < p.oreMers - 0.01f ? la : (float?)null;

        /// <summary>At dusk, after <paramref name="mers"/> hours of the way: when the place of a named stop is just ahead, the group
        /// still walks to it, and camps there. The hours walked and those left are moved with it.</summary>
        public static void Trage(HartaSectorului.Plan p, ref float mers, ref float rest)
        {
            if (s_PopasCerut != null) return;   // they said they stay here
            float acum = mers, inca = 0f;
            if (LocuriDePopas.Exists(x => LaPopas(p, x, acum))) return;   // at one already
            foreach (var x in LocuriDePopas)
                if (OreLaPopas(p, x) is float la && la > acum && la - acum <= x.inainte && (inca == 0f || la - acum < inca)) inca = la - acum;
            mers += inca;
            rest -= inca;
        }

        static readonly string[] k_ACata = { "întâi", "a doua", "a treia", "a patra", "a cincea", "a șasea", "a șaptea", "a opta", "a noua",
                                             "a zecea", "a unsprezecea", "a douăsprezecea", "a treisprezecea", "a paisprezecea" };

        /// <summary>"Noaptea întâi", "Noaptea a doua": for the journal.</summary>
        public static string Noaptea(int a) => "Noaptea " + (a >= 1 && a <= k_ACata.Length ? k_ACata[a - 1] : $"a {a}-a");
    }
}
