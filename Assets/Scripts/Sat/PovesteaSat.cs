using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What has happened so far in the story: signs set by the talks and the road ("vorbit_kaia", "ajuns_satuc", "cal"),
    /// read by the talks, the missions and the inventory (the saddles). Kept while the game runs.
    /// </summary>
    public static class Povestea
    {
        static readonly HashSet<string> s_Semne = new HashSet<string>();

        public static bool Are(string semn) => !string.IsNullOrEmpty(semn) && s_Semne.Contains(semn.Trim());

        public static void Pune(string semn)
        {
            if (!string.IsNullOrEmpty(semn)) s_Semne.Add(semn.Trim());
        }

        public static IEnumerable<string> Semne => s_Semne;

        /// <summary>Whether what a talk or an option asks holds: "semn=a,b" (all set), "fara=c" (none set), "ora=21-5"
        /// (between those hours); the other keys (rations, coins) are not this one's business.</summary>
        public static bool Indeplinite(string cere)
        {
            if (string.IsNullOrEmpty(cere)) return true;
            foreach (var bucata in cere.Split(';'))
            {
                int eq = bucata.IndexOf('=');
                if (eq <= 0) continue;
                string k = bucata.Substring(0, eq).Trim();
                var v = bucata.Substring(eq + 1).Split(',').Select(x => x.Trim()).Where(x => x != "");
                if (k == "semn" && !v.All(Are)) return false;
                if (k == "fara" && v.Any(Are)) return false;
                if (k == "ora")
                {
                    var o = bucata.Substring(eq + 1).Split('-');
                    if (o.Length == 2 && float.TryParse(o[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float a)
                        && float.TryParse(o[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float b)
                        && !TimpSat.Intre(TimpSat.Ora, a, b)) return false;
                }
            }
            return true;
        }

        /// <summary>The signs of a mission step (comma-separated) are all set.</summary>
        public static bool Toate(string semne) =>
            !string.IsNullOrEmpty(semne) && semne.Split(',').Select(x => x.Trim()).Where(x => x != "").All(Are);
    }

    /// <summary>
    /// The talks with the people of a place and its missions (PROVISIONAL, proposed by Claude: the hamlet with horses):
    /// a click on someone who has something to say opens a talk, in the panel of the road's events, with its options;
    /// an option may lead to another talk, set signs, start a mission, cost or bring rations and coins. Read by
    /// Tools/unity/SatBuilder.cs from the files named in Surse/Baum/sat.txt (discutii=, misiuni=).
    /// </summary>
    public class PovesteaSat : MonoBehaviour
    {
        [Serializable]
        public class Discutie
        {
            [Tooltip("Id-ul (pentru „apoi” din opțiuni).")]
            public string id;
            [Tooltip("Cu cine (personaj= sau loc= din vedere).")]
            public string cine;
            [Tooltip("Când: semn=a,b; fara=c (gol = oricând). Se deschide prima care ține.")]
            public string cere;
            public string titlu, text;
            public List<Calatoria.Optiune> optiuni = new List<Calatoria.Optiune>();
        }

        [Serializable]
        public class Pas
        {
            public string text;
            [Tooltip("Semnele care îl bifează (toate).")]
            public string semne;
        }

        [Serializable]
        public class Misiune
        {
            public string id, titlu, text;
            public bool principala;
            public List<Pas> pasi = new List<Pas>();
        }

        public List<Discutie> discutii = new List<Discutie>();
        public List<Misiune> misiuni = new List<Misiune>();

        public static PovesteaSat Instanta { get; private set; }

        /// <summary>A talk is open (the village waits for it).</summary>
        public static bool Deschisa { get; private set; }

        PanouEveniment m_Panou;

        void Awake() => Instanta = this;

        void OnDestroy()
        {
            if (Instanta == this) Instanta = null;
            Deschisa = false;
        }

        /// <summary>Someone has something to say now (a talk whose conditions hold).</summary>
        public static bool AreCeSpune(string cine) => Gaseste(cine) != null;

        static Discutie Gaseste(string cine) =>
            Instanta == null ? null : Instanta.discutii.FirstOrDefault(d => d.cine == cine && Povestea.Indeplinite(d.cere));

        public static Misiune MisiuneaCu(string id) => Instanta == null ? null : Instanta.misiuni.FirstOrDefault(m => m.id == id);

        /// <summary>Opens the talk with someone (false = nothing to say now).</summary>
        public static bool Deschide(string cine)
        {
            var d = Gaseste(cine);
            if (d == null || Deschisa) return false;
            Instanta.StartCoroutine(Instanta.Ruleaza(d));
            return true;
        }

        /// <summary>Closes the open talk (Esc).</summary>
        public static void Inchide()
        {
            if (Instanta == null || !Deschisa) return;
            Instanta.StopAllCoroutines();
            if (Instanta.m_Panou != null) Destroy(Instanta.m_Panou.gameObject);
            Deschisa = false;
        }

        IEnumerator Ruleaza(Discutie d)
        {
            var ui = SatNavigare.Instanta != null ? SatNavigare.Instanta.interfata : null;
            if (ui == null || ui.Panza == null || ui.tema == null) yield break;
            Deschisa = true;
            ui.Fisa(null, null);
            while (d != null)
            {
                var e = new Calatoria.Eveniment { id = d.id, titlu = d.titlu, text = d.text, optiuni = d.optiuni };
                m_Panou = PanouEveniment.Arata(ui.Panza, ui.tema, e, false);
                while (m_Panou != null && !m_Panou.Gata) yield return null;
                if (m_Panou == null) break;
                var ales = m_Panou.Aleasa;
                float ore = m_Panou.Ore;
                Destroy(m_Panou.gameObject);
                m_Panou = null;
                // the hours it took pass (a rest at the inn)
                if (ore > 0f && TimpSat.Momentul != null) TimpSat.Momentul.AvanseazaOra(ore, 0.6f);
                d = ales != null && !string.IsNullOrEmpty(ales.apoi)
                    ? discutii.FirstOrDefault(x => x.id == ales.apoi.Trim())
                    : null;
                yield return null;
            }
            Deschisa = false;
        }
    }
}
