using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The abilities each one enters a fight with, out of those he knows: at most four (as in DD, proposed by Claude), at
    /// least one, chosen before a fight (decided by the author), in the group's book. The rule stands only here: the fights,
    /// the places proposed for the group and the village's book read it through <see cref="FisaLuptator.ActiveLaInceput"/>.
    /// Until the player changes something they are those of the sheet, and what one learns on the way enters a free slot;
    /// what the player has put aside stays aside.
    /// </summary>
    public static class AbilitatiActive
    {
        public const int CelMult = 4;

        /// <summary>What the player has chosen for those whose abilities he changed: the ones they take, and the others they
        /// knew then. (Learned since: in neither.)</summary>
        [Salvat] static readonly HashSet<Abilitate> s_Luate = new HashSet<Abilitate>(), s_Lasate = new HashSet<Abilitate>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput()
        {
            s_Luate.Clear();
            s_Lasate.Clear();
        }

        /// <summary>Those he enters a fight with now.</summary>
        public static List<Abilitate> Ale(FisaLuptator f)
        {
            var r = f.abilitati.FindAll(a => s_Luate.Contains(a) && f.Stie(a));
            bool alese = r.Count > 0;
            foreach (var a in f.active) Adauga(a);
            foreach (var a in f.abilitati) if (FisaLuptator.Deblocate.Contains(a)) Adauga(a);
            if (alese) Ordoneaza(f, r);
            if (r.Count == 0) r.AddRange(f.active);   // (the one he had left was locked again, from F2)
            return r;

            void Adauga(Abilitate a) { if (r.Count < CelMult && !r.Contains(a) && !s_Lasate.Contains(a)) r.Add(a); }
        }

        /// <summary>Puts a known ability among his active ones (<paramref name="active"/>, changed where they are), or puts it
        /// aside. Returns why it can't be, in the player's words; null when it is done. <paramref name="tineMinte"/>: the
        /// next fights begin with them so (not from a try-out, F2).</summary>
        public static string Comuta(FisaLuptator f, List<Abilitate> active, Abilitate a, bool tineMinte = true)
        {
            if (!f.Stie(a)) return $"„{a.nume}” nu e încă învățată.";
            if (active.Contains(a))
            {
                if (active.Count <= 1) return "Trebuie să rămână cel puțin una activă.";
                active.Remove(a);
            }
            else
            {
                if (active.Count >= CelMult) return $"Are deja {CelMult} active: scoate întâi una (un clic pe ea).";
                active.Add(a);
                Ordoneaza(f, active);
            }
            if (!tineMinte) return null;
            foreach (var x in f.abilitati)
            {
                s_Luate.Remove(x);
                s_Lasate.Remove(x);
                if (f.Stie(x)) (active.Contains(x) ? s_Luate : s_Lasate).Add(x);
            }
            return null;
        }

        // in the book's order
        static void Ordoneaza(FisaLuptator f, List<Abilitate> active) => active.Sort((x, y) => f.abilitati.IndexOf(x).CompareTo(f.abilitati.IndexOf(y)));
    }
}
