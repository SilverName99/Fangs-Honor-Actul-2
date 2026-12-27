using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The pace of a fight, ×1, ×2 or ×4, as in Act 1 („jucătorul care nu vrea să aștepte nu e obligat”), and what has just
    /// happened in it, in words, for the strip under the clock (InterfataLupta.Ritmul.cs). The pace holds while nobody is
    /// asked anything: the blows, the foes' turns, the numbers that rise, the pauses. While the player chooses, reads a board
    /// or looks in the book, time is the game's own, so that nobody breathes and no torch burns four times too fast before him.
    /// </summary>
    public partial class LuptaPeRunde
    {
        bool m_LaJucator;                 // one of ours is at turn, and the player has not said yet what he does
        float m_Baza = 1f, m_Pus = 1f;    // the game's own pace (F2 or a test may have asked for another); what was put last from here

        bool SeAsteapta => m_Gata || SeAseaza || m_LaJucator || ui == null || ui.SeCiteste;

        void Update()
        {
            float t = Time.timeScale;
            if (t == 0f) return;   // the menu: the fight stands still (InterfataLupta.Meniu.cs)
            if (!Mathf.Approximately(t, m_Pus)) m_Baza = t;
            m_Pus = m_Baza * (SeAsteapta ? 1f : ui.Viteza);
            if (!Mathf.Approximately(t, m_Pus)) Time.timeScale = m_Pus;
        }

        void OnDestroy()
        {
            if (Mathf.Approximately(Time.timeScale, m_Pus)) Time.timeScale = m_Baza;   // (left for the menu, the game's pace is back already)
        }

        // ---------------------------------------------------------------- what has just happened

        // everybody as he stands before a deed: what it did to each one is the difference
        struct Cum
        {
            public int viata, armura;
            public Dictionary<Efect, (int tarie, int runde)> stari;
        }

        Dictionary<InLupta, Cum> CumStau()
        {
            var d = new Dictionary<InLupta, Cum>();
            foreach (var l in Toti())
            {
                var c = new Cum { viata = l.viata, armura = l.armura, stari = new Dictionary<Efect, (int, int)>() };
                foreach (var s in l.stari) c.stari[s.efect] = (s.tarie, s.runde);
                d[l] = c;
            }
            return d;
        }

        /// <summary>"−4 viață, Amețeală": what he has lost, got and is left with since then (null: nothing).</summary>
        static string CePateste(InLupta l, Cum era)
        {
            var p = new List<string>();
            if (l.viata != era.viata) p.Add($"{l.viata - era.viata:+0;−0} viață");
            if (l.armura != era.armura) p.Add($"{l.armura - era.armura:+0;−0} armură");
            if (!l.Viu) p.Add("cade");
            else if (era.viata <= 0) p.Add("se ridică");
            foreach (var s in l.stari)
            {
                if (s.efect == Efect.Dezmeticire || era.stari.TryGetValue(s.efect, out var e) && s.tarie <= e.tarie && s.runde <= e.runde) continue;
                p.Add(s.efect == Efect.Garda ? $"+{s.tarie} armură" : InterfataLupta.NumeStare(s.efect) + (Socoteala.Rana(s.efect) ? " " + s.tarie : ""));
            }
            foreach (var e in era.stari.Keys)   // a bandage has closed it, courage has driven it away
                if (l.Viu && (Socoteala.Rana(e) || e == Efect.Ingrozit) && !l.Are(e)) p.Add("fără " + InterfataLupta.NumeStare(e));
            return p.Count > 0 ? string.Join(", ", p) : null;
        }

        const string k_FaraUrmari = "fără urmări";

        /// <summary>„Vale, Lovitura cu scutul → Lupul cenușiu 2: −4 viață, Amețeală”.</summary>
        void SpuneFapta(InLupta cine, string cu, Abilitate a, List<Rezultat> rez, Raspuns rip, Dictionary<InLupta, Cum> era)
        {
            string Ce(Rezultat r, Abilitate prin) =>
                r.prinGol ? "trece prin gol" : r.ratat ? "se ferește" : r.oprit ? "îl apără scutul de lumină"
                : (era.TryGetValue(r.tinta, out var e) ? CePateste(r.tinta, e) : null) ?? (!prin.PeInamici ? k_FaraUrmari : prin.Loveste ? "armura ține" : "nu prinde");
            var pe = rez.Where(r => !r.doarArata && era.ContainsKey(r.tinta)).Select(r => (r.tinta, ce: Ce(r, a))).ToList();
            if (pe.Count == 0) return;
            // a help that reaches several (a cry, a shield for all): those it helped, together
            if (!a.PeInamici && pe.Exists(x => x.ce != k_FaraUrmari)) pe.RemoveAll(x => x.ce == k_FaraUrmari);
            string Cui(IEnumerable<InLupta> l) => l.Count() > 2 && l.Count() == asezare.aliatiPusi.Count(x => x.Viu) ? "toți" : string.Join(", ", l.Select(x => x.NumeInFraza));
            string s = $"{cine.NumeInFraza}, {cu}" + (pe.All(x => x.tinta == cine) ? ": " + pe[0].ce : " → " + string.Join(" · ",
                a.PeInamici ? pe.Select(x => $"{x.tinta.NumeInFraza}: {x.ce}") : pe.GroupBy(x => x.ce).Select(g => $"{Cui(g.Select(x => x.tinta))}: {g.Key}")));
            if (rip != null) s += $" · {rip.cine.NumeInFraza} îi răspunde: " + (rip.rez.ratat ? "ratează" : Ce(rip.rez, rip.cu));
            // a shield of light that blinds whoever strikes it („Scut și lumină”): nobody aimed at him, and it takes his next turn
            if (cine.Are(Efect.Orbit) && !era[cine].stari.ContainsKey(Efect.Orbit) && !pe.Exists(x => x.tinta == cine)) s += $" · {cine.NumeInFraza}: {InterfataLupta.NumeStare(Efect.Orbit)}";
            ui.SaIntamplat(s);
        }
    }
}
