using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What there is to do in a village today, for the day's page ("Ziua de azi"): the rows azi= of Surse/Baum/program.txt, each
    /// with the hours it can be done in, worked out from the talks' own data (the hours of an answer, "once a day") and from
    /// the hours at which its man is there, so that the page never promises what the talk then hasn't. A row is of one place and of
    /// the hours in that place; where he can be asked right after it only says ("până la 14:00, apoi Taverna"). An answer whose
    /// other conditions don't hold is left out; so is, out of Baum, whoever Vale has not spoken with yet.
    /// </summary>
    public static class AziInSat
    {
        public class Rand
        {
            /// <summary>The talk's id, the name on the picture, the zone, what there is ("la câmp 4 ore"), when; for a thing,
            /// which has no face, the sign in its round frame.</summary>
            public string cine, nume, zona, ce, cand, semn;
            /// <summary>0: now; 1: later today; 2: not before tomorrow.</summary>
            public int stare;
        }

        const int k_Zi = 24 * 60, k_Pas = 5;   // in minutes

        // a picture of someone in the village's views, or a thing to press there, and its zone of the map
        class Loc
        {
            public TintaSat tinta;
            public PersonajSat om;
            public string zona;

            public bool Aici(int min) => om == null || om.AiciLa(min % k_Zi / 60f);
        }

        // one thing to be done, in one place: from when to when, in minutes since the last midnight, and the zone where it can be
        // done right after ("": nowhere)
        class Parte
        {
            public Loc unde;
            public int de, pana;
            public string ce, apoi = "";
        }

        /// <summary>The rows of a village (its map's view) at an hour: what can be done now, later today, tomorrow.</summary>
        public static List<Rand> Randuri(VedereSat sat, float ora)
        {
            var l = new List<Rand>();
            var nav = SatNavigare.Instanta;
            if (sat == null || nav == null || ProgramSat.Al == null || PovesteaSat.Instanta == null) return l;
            var tinte = nav.vederi.Where(v => InterfataSat.Asezarea(v) == sat).SelectMany(v => v.GetComponentsInChildren<TintaSat>(true)).ToList();
            int acum = Mathf.FloorToInt(Mathf.Repeat(ora, 24f) * 60f + 0.01f);
            foreach (var g in ProgramSat.Al.azi.GroupBy(a => a.cine))
            {
                var ale = tinte.Where(t => t.discutie == g.Key).Select(t => new Loc { tinta = t, om = t.GetComponent<PersonajSat>(), zona = Zona(t, sat) }).ToList();
                if (ale.Count == 0 || ale.Any(x => x.om != null) && !CineEUnde.Cunoscut(g.Key, sat)) continue;
                var parti = g.Select(a => Cand(a, ale, acum)).Where(p => p != null).ToList();
                if (parti.Count == 0) continue;
                // of two things of the same man, those of now go before those of tomorrow; one row holds those done in the same
                // place, in the same hours
                int stare = parti.Min(p => Stare(p.de, acum));
                foreach (var r in parti.Where(p => Stare(p.de, acum) == stare).GroupBy(p => (p.unde.zona, p.de, p.pana, p.apoi)))
                {
                    var (zona, de, pana, apoi) = r.Key;
                    string intre = pana - de >= k_Zi ? "" : $", {CineEUnde.Ceas(de / 60f)}–{CineEUnde.Ceas(pana / 60f)}";
                    l.Add(new Rand
                    {
                        cine = g.Key, nume = r.First().unde.tinta.nume, zona = zona, stare = stare,
                        semn = g.Select(a => a.semn).FirstOrDefault(s => !string.IsNullOrEmpty(s)),
                        ce = string.Join(", ", r.Select(p => p.ce)),
                        cand = (stare == 0 ? (intre == "" ? "oricând" : CineEUnde.Pana(pana / 60f)) : (stare == 1 ? "azi" : "mâine") + intre)
                             + (apoi == "" ? "" : ", apoi " + apoi),
                    });
                }
            }
            return l.OrderBy(r => r.stare).ToList();   // (within a state, in the file's order)
        }

        static int Stare(int de, int acum) => de <= acum ? 0 : de < k_Zi ? 1 : 2;

        // where, from when to when a row can be done, the first time from now on (null: not at all)
        static Parte Cand(ProgramSat.Azi a, List<Loc> ale, int acum)
        {
            string ce = a.text;
            var p = PovesteaSat.Instanta;
            string cere = "";
            float ore = 0f;
            var m = p.meniuri.FirstOrDefault(x => x.cine == a.cine && x.ramura == a.ramura);
            var d = p.discutii.FirstOrDefault(x => x.cine == a.cine && x.id == a.ramura);
            if (a.ramura == "magazin")
            {
                string vinde = CineEUnde.Vinde(a.cine, acum / 60f);
                if (vinde == "") return null;
                // (on his own card a coin stands before them; here the word does)
                if (string.IsNullOrEmpty(ce)) ce = System.Text.RegularExpressions.Regex.Replace(vinde, @"\d+", n => HartaSectorului.Cate(int.Parse(n.Value), "monedă", "monede"));
            }
            else if (m != null)
            {
                cere = m.cere;
                ore = CineEUnde.OreleRamurii(m);
            }
            else if (d != null)
            {
                cere = d.cere;
                foreach (var o in d.optiuni) if (Calatoria.Vizibila(o)) ore = Mathf.Max(ore, CineEUnde.Numar(o.efecte, "ore"));
            }
            else return null;   // (an answer the talks don't have: of a step to come)
            if (ore > 0f) ce += $" {CineEUnde.Ore(ore)}";

            bool facut = false;
            var intre = new List<string>();
            foreach (var bucata in (cere ?? "").Split(';'))
            {
                string b = bucata.Trim();
                if (b.StartsWith("ora=")) intre.Add(b.Substring(4));
                else if (b.StartsWith("fara_azi=")) facut |= b.Substring(9).Split(',').Any(Povestea.AreAzi);
                else if (!Povestea.Indeplinite(b)) return null;
            }
            // the place where it can be done at a minute (null: it can't)
            Loc Unde(int min) => intre.All(i => CineEUnde.Intre(i, min / 60f)) ? ale.FirstOrDefault(x => x.Aici(min)) : null;
            int Urmatorul(int min) => (min / k_Pas + 1) * k_Pas;

            int de = facut ? k_Zi : acum, capat = de + k_Zi;
            while (de < capat && Unde(de) == null) de = Urmatorul(de);
            if (de >= capat) return null;
            var parte = new Parte { unde = Unde(de), de = de, pana = de, ce = ce };
            // (a row is of one place: Roderick can be asked in the church until two, then at the tavern)
            Loc loc = parte.unde;
            while (loc != null && loc.zona == parte.unde.zona && parte.pana < de + k_Zi)
            {
                parte.pana = Urmatorul(parte.pana);
                loc = Unde(parte.pana);
            }
            if (loc != null && loc.zona != parte.unde.zona) parte.apoi = loc.zona;
            return parte;
        }

        // the zone of the village's map a target is in ("Taverna", for someone in its hall)
        static string Zona(TintaSat t, VedereSat sat)
        {
            var v = t.GetComponentInParent<VedereSat>(true);
            while (v != null && v != sat && v.parinte != sat.id) v = SatNavigare.Instanta.Gaseste(v.parinte);
            return v != null && v != sat ? v.nume : "";
        }
    }
}
