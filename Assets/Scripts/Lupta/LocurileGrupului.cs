using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The places the group starts a fight from: the ones their abilities ask for
    /// (<see cref="ReguliLupta.LocuriDupaAbilitati"/>), but whoever the player has put elsewhere before an earlier fight
    /// (LuptaPeRunde.Asezarea.cs) starts from there. Kept for each person, not for the group as it was: when somebody joins,
    /// those moved stay where they were put; who has left keeps nobody's place.
    /// </summary>
    public static class LocurileGrupului
    {
        /// <summary>Who stands elsewhere than the rules would have him, and where (by FisaLuptator.Persoana).</summary>
        [Salvat] static readonly Dictionary<string, int> s_Mutati = new Dictionary<string, int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput() => s_Mutati.Clear();

        /// <summary>The place of each, in the group's order.</summary>
        public static int[] Pentru(IList<FisaLuptator> grup)
        {
            var locuri = ReguliLupta.LocuriDupaAbilitati(grup);
            var liber = new bool[AsezareLupta.Locuri];
            for (int loc = 0; loc < liber.Length; loc++) liber[loc] = true;
            var pus = new bool[locuri.Length];
            void Pune(int i, int loc)
            {
                locuri[i] = loc;
                liber[loc] = false;
                pus[i] = true;
            }
            for (int i = 0; i < locuri.Length; i++)   // those the player put somewhere
                if (s_Mutati.TryGetValue(grup[i].Persoana, out int loc) && loc >= 0 && loc < liber.Length && liber[loc]) Pune(i, loc);
            for (int i = 0; i < locuri.Length; i++)   // the others where the rules have them, if nobody was put there
                if (!pus[i] && liber[locuri[i]]) Pune(i, locuri[i]);
            for (int i = 0; i < locuri.Length; i++)   // else on the free place from which he can use the most
            {
                if (pus[i]) continue;
                var active = grup[i].ActiveLaInceput();
                int bun = -1;
                for (int loc = 0; loc < liber.Length; loc++)
                    if (liber[loc] && (bun < 0 || ReguliLupta.Cate(active, loc) > ReguliLupta.Cate(active, bun))) bun = loc;
                Pune(i, bun);
            }
            return locuri;
        }

        /// <summary>The fight begins with them so, and the next one is to begin the same. Who stands where the rules would
        /// have him is forgotten, who stands elsewhere than it was proposed is remembered; one whom another has only pushed
        /// aside is not (his own place waits for him, if the other leaves), unless without him they would stand otherwise.</summary>
        public static void TineMinte(IList<InLupta> aliati)
        {
            var grup = new List<FisaLuptator>();
            foreach (var l in aliati) grup.Add(l.fisa);
            if (grup.Contains(null)) return;
            int[] reguli = ReguliLupta.LocuriDupaAbilitati(grup), propuse = Pentru(grup);
            for (int i = 0; i < reguli.Length; i++)
                if (aliati[i].loc == reguli[i]) s_Mutati.Remove(grup[i].Persoana);
                else if (aliati[i].loc != propuse[i]) s_Mutati[grup[i].Persoana] = aliati[i].loc;
            for (int deCateOri = 0; deCateOri < reguli.Length; deCateOri++)   // each time one more is where he stands
            {
                var iar = Pentru(grup);
                int altfel = 0;
                while (altfel < iar.Length && iar[altfel] == aliati[altfel].loc) altfel++;
                if (altfel == iar.Length) return;
                s_Mutati[grup[altfel].Persoana] = aliati[altfel].loc;
            }
        }
    }
}
