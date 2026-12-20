using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Who is where in the village, by the hour (from the Act 1 characters' days, data/npcs.json): the lines the card
    /// under the mouse shows for a place ("Miriam coase"). Filled by Tools/unity/SatBuilder.cs from Surse/Baum/program.txt.
    /// </summary>
    public class ProgramSat : MonoBehaviour
    {
        [Serializable]
        public class Intrare
        {
            public string loc;
            public float de, pana;
            public string text;
            [Tooltip("Cât ține în poveste (semn=, fara=); gol = mereu.")]
            public string cere;
        }

        public List<Intrare> intrari = new List<Intrare>();

        public static ProgramSat Al => s_P != null ? s_P : s_P = FindAnyObjectByType<ProgramSat>();
        static ProgramSat s_P;

        /// <summary>The lines for a place at an hour (none = nobody there worth naming).</summary>
        public IEnumerable<string> Acum(string loc, float ora)
        {
            foreach (var i in intrari)
                if (i.loc == loc && TimpSat.Intre(ora, i.de, i.pana) && Povestea.Indeplinite(i.cere))
                    yield return i.text;
        }

        /// <summary>Whether a line with this text holds now (the places check it: Miriam asleep, her room locked).</summary>
        public bool Este(string loc, string text, float ora)
        {
            foreach (var i in intrari)
                if (i.loc == loc && i.text == text && TimpSat.Intre(ora, i.de, i.pana) && Povestea.Indeplinite(i.cere))
                    return true;
            return false;
        }
    }
}
