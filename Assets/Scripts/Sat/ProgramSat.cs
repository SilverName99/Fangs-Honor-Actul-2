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

        /// <summary>Someone, or a thing to press, in few words, for the cards (Surse/Baum/program.txt: cine=, lucru=).</summary>
        [Serializable]
        public class Cine
        {
            [Tooltip("Id-ul din discuții (agnes, moara_lucru, @dormi).")]
            public string id;
            [Tooltip("Cine e omul (hangița); la un lucru, ce e de făcut acolo (de lucru, la saci).")]
            public string ce;
            [Tooltip("La un lucru: ce face clicul (dormi, alegi cât).")]
            public string fapta;
            [Tooltip("Fața în portretul din dialog și în imaginea din sat: mijlocul cercului (x din lățime, y din înălțime, de sus) și raza lui (din înălțime); raza 0 = nu e.")]
            public Vector3 portret, imagine;
        }

        public List<Cine> cine = new List<Cine>();

        /// <summary>What there is to do in the village, for the day's page (Surse/Baum/program.txt: azi=); its hours are worked
        /// out from the talks (AziInSat).</summary>
        [Serializable]
        public class Azi
        {
            [Tooltip("Id-ul din discuții al omului sau al lucrului.")]
            public string cine;
            [Tooltip("Ramura răspunsului din meniul lui, id-ul discuției, sau „magazin” (marfa lui).")]
            public string ramura;
            [Tooltip("Ce e de făcut, în câteva cuvinte; la magazin gol = ce vinde, cu prețurile.")]
            public string text;
            [Tooltip("La un lucru, care n-are față: semnul din cerc (monede, cal sau id-ul din rucsac: carne, apa).")]
            public string semn;
        }

        public List<Azi> azi = new List<Azi>();

        /// <summary>What is known of someone or of a thing (null = nothing).</summary>
        public Cine Despre(string id) => cine.Find(c => c.id == id);

        public static ProgramSat Al => s_P != null ? s_P : s_P = FindAnyObjectByType<ProgramSat>();
        static ProgramSat s_P;

        /// <summary>The lines for a place at an hour (none = nobody there worth naming).</summary>
        public IEnumerable<string> Acum(string loc, float ora)
        {
            foreach (var i in Randuri(loc, ora)) yield return i.text;
        }

        /// <summary>The same, each with its hours.</summary>
        public IEnumerable<Intrare> Randuri(string loc, float ora)
        {
            foreach (var i in intrari)
                if (i.loc == loc && TimpSat.Intre(ora, i.de, i.pana) && Povestea.Indeplinite(i.cere))
                    yield return i;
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
