using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What is new in the book since the player last looked: a mission begun, a step done, a mission closed, another day of
    /// the journal, an ability learned, more trust, somebody who joined the group. Nothing has to announce itself: the
    /// state of the game is looked at again from time to time, each thing in it has a key, and a key that was not yet on an
    /// open page is new. Until then the book's button, its tab and its row carry one sign (<see cref="Interfata.SemnNou"/>).
    /// The steps are also told once on the screen (<see cref="VesteaPasului"/>). What was seen is kept in the save.
    /// </summary>
    public static class Noutati
    {
        /// <summary>The book's tabs, by their number.</summary>
        public const int Grup = 0, Abilitati = 1, Misiuni = 2, Jurnal = 3;

        const string k_Inceput = "inceput";   // among the keys seen: the state was looked at once in this journey
        [Salvat] static readonly HashSet<string> s_Vazute = new HashSet<string>();

        /// <summary>What was seen, by its name in the save: read since then and not saved, it is no loss
        /// (<see cref="Salvare.SePierde"/>).</summary>
        public const string InSalvare = nameof(Noutati) + "." + nameof(s_Vazute);

        [Uitat("worked out again from the state of the game")] static readonly List<string> s_Noi = new List<string>();
        [Uitat("of the last look; after a load the first look tells no news")] static HashSet<string> s_Erau;
        [Uitat("news of the moment, told once")] static readonly List<string> s_Vesti = new List<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Vazute.Clear();
            s_Noi.Clear();
            s_Erau = null;
            s_Vesti.Clear();
        }

        // ---------------------------------------------------------------- the keys (each begins with what it belongs to)

        public static string Misiunea(string id) => $"m|{id}|";
        public static string Omul(string nume) => $"o|{nume}|";
        public static string Increderea(string nume) => $"i|{nume}|";
        public static string Abilitatile(string nume) => $"a|{nume}|";
        public static string Abilitatea(string nume, Abilitate a) => $"a|{nume}|{(a != null ? a.name : "")}|";
        public static string Ziua(int zi) => $"j|{zi}|";

        static int Fila(string cheie) => cheie[0] switch { 'm' => Misiuni, 'a' => Abilitati, 'j' => Jurnal, _ => Grup };

        static bool Incepe(string cheie, string cu) => cheie.StartsWith(cu, StringComparison.Ordinal);

        static HashSet<string> Acum()
        {
            var r = new HashSet<string>();
            foreach (var s in Misiunile.Incepute())
            {
                string m = Misiunea(s.misiune.id);
                r.Add(m);
                foreach (var p in s.pasi)
                    if (p.gata) r.Add($"{m}{p.pas.id}|");
            }
            foreach (var m in Grupul.Membri)
            {
                if (m.fisa == null) continue;
                string n = m.fisa.nume;
                r.Add(Omul(n));
                foreach (var a in m.fisa.abilitati)
                    if (m.fisa.Stie(a)) r.Add(Abilitatea(n, a));
                for (int i = n == "Vale" ? 0 : Grupul.IncredereaLui(n); i > 0; i--) r.Add($"{Increderea(n)}{i}|");
            }
            // (not the journal's days: on the road there was one more every day, always the last page, where it opens by itself)
            return r;
        }

        // ---------------------------------------------------------------- the look at the state

        /// <summary>Looks at the state of the game again.</summary>
        public static void Cauta()
        {
            var acum = Acum();
            bool prima = s_Vazute.Add(k_Inceput);
            if (prima)
            {
                // the journey's first look: the group is as it is, and the road's first chapter is the news. A journey saved
                // before the book kept count has more steps done than the waking: nothing of it is news
                bool veche = acum.Count(k => k[0] == 'm' && k.Count(c => c == '|') > 2) > 1;
                foreach (var k in acum)
                    if (veche || k[0] != 'm') s_Vazute.Add(k);
            }
            // whoever has just joined is the news, not each thing he can do
            foreach (var m in Grupul.Membri)
            {
                if (m.fisa == null || s_Vazute.Contains(Omul(m.fisa.nume)) || s_Noi.Contains(Omul(m.fisa.nume))) continue;
                foreach (var k in acum)
                    if (Incepe(k, Abilitatile(m.fisa.nume)) || Incepe(k, Increderea(m.fisa.nume))) s_Vazute.Add(k);
            }
            s_Noi.Clear();
            s_Noi.AddRange(acum.Where(k => !s_Vazute.Contains(k)));
            if (prima || s_Erau != null)
                s_Vesti.AddRange(s_Noi.Where(k => k[0] == 'm' && (prima || !s_Erau.Contains(k))));
            s_Erau = acum;
        }

        /// <summary>Something new for the book's button to tell. The journal is not asked: on the road it has something every
        /// day, and the sign would never go out; its own tab carries it.</summary>
        public static bool Este => s_Noi.Any(k => Fila(k) != Jurnal);

        /// <summary>Something new under a tab.</summary>
        public static bool La(int fila) => s_Noi.Any(k => Fila(k) == fila);

        /// <summary>Something new of what a key begins with (<see cref="Misiunea"/>, <see cref="Omul"/>…).</summary>
        public static bool E(string cheie) => s_Noi.Any(k => Incepe(k, cheie));

        /// <summary>It was on the open page: no longer new.</summary>
        public static void Vazut(string cheie)
        {
            foreach (var k in s_Noi.Where(k => Incepe(k, cheie)).ToList())
            {
                s_Vazute.Add(k);
                s_Noi.Remove(k);
            }
        }

        /// <summary>A tab was in front of the player and he goes from it: its rows are known, opened one by one or not. (Until then
        /// each had to be opened, the closed missions too, and the sign on the button was hardly ever out.)</summary>
        public static void Rasfoita(int fila)
        {
            foreach (var k in s_Noi.Where(k => Fila(k) == fila).ToList())
            {
                s_Vazute.Add(k);
                s_Noi.Remove(k);
            }
        }

        /// <summary>Where the book opens when no page was asked for: at what is new, the missions first (the journal's days
        /// don't count, as for the button). False: where it was left.</summary>
        public static bool Unde(out int fila, out Grupul.Membru om, out string misiune)
        {
            misiune = Misiunile.Incepute().Where(s => E(Misiunea(s.misiune.id))).OrderBy(s => s.gata).FirstOrDefault()?.misiune.id;
            om = misiune != null ? null : Grupul.Membri.FirstOrDefault(m => m.fisa != null && E(Abilitatile(m.fisa.nume)));
            fila = misiune != null ? Misiuni : om != null ? Abilitati : Grup;
            if (fila != Grup) return true;
            om = Grupul.Membri.FirstOrDefault(m => m.fisa != null && (E(Omul(m.fisa.nume)) || E(Increderea(m.fisa.nume))));
            return om != null;
        }

        /// <summary>The tabs with something new, in words ("Misiuni, Jurnal").</summary>
        public static string InCuvinte(string[] file) => string.Join(", ", file.Where((_, i) => La(i)));

        // ---------------------------------------------------------------- the news of the moment

        /// <summary>What happened in a mission since it was last told: its steps done, in their own words, and whether it has
        /// just begun. The main road's chapters are told as one road.</summary>
        public class Veste
        {
            public Misiunile.Stare stare;
            public bool noua, pasNou;   // pasNou: its step of now came with what was done (one done out of its turn leaves it as it was)
            public readonly List<string> facute = new List<string>();
        }

        /// <summary>The next news to tell, taken from the list (null: none). What the book has shown meanwhile is not told.</summary>
        public static Veste Ia()
        {
            s_Vesti.RemoveAll(s_Vazute.Contains);
            if (s_Vesti.Count == 0) return null;
            var toate = Misiunile.Incepute();
            string id = s_Vesti[0].Split('|')[1];
            bool drumul = toate.Any(s => s.misiune.id == id && s.misiune.principala);
            var v = new Veste();
            foreach (var s in toate)
            {
                string m = Misiunea(s.misiune.id);
                if (drumul ? !s.misiune.principala : s.misiune.id != id || !s_Vesti.Any(k => Incepe(k, m))) continue;
                v.stare = s;   // (of the road: the chapter of now, the last one)
                v.noua |= !drumul && s_Vesti.Contains(m);
                bool dinainte = true;   // (of the step of now)
                foreach (var p in s.pasi)
                {
                    if (p.acum) dinainte = false;
                    if (!p.gata || !s_Vesti.Contains($"{m}{p.pas.id}|")) continue;
                    v.facute.Add(p.text);
                    // (one that only shows once it is done, as the bridge won, comes before the step of now, but did not bring it)
                    v.pasNou |= dinainte && (s_Vesti.Contains(m) || p.pas.doar != "semn=" + p.pas.semne);
                }
                v.pasNou |= v.noua;
                s_Vesti.RemoveAll(k => Incepe(k, m));
            }
            s_Vesti.RemoveAll(k => Incepe(k, Misiunea(id)));   // (of a mission the game no longer has)
            return v.stare != null ? v : null;
        }
    }
}
