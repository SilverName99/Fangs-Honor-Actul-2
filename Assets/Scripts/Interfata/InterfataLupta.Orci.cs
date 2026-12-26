using System.Collections.Generic;
using FangsHonor.Lupta;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// What the later orcs bring into the fight's words (proposed by Claude): on the parchment before the click, whom the
    /// shield bearer lets go of if his turn is taken, and that a blow from close by will be given back, how likely and how hard
    /// (the hunter lying in wait); in the panel, at a foe's turn, what a deed that strikes nobody means for us, and who takes
    /// a blow for another when it is aimed at more than one. What they do: <see cref="RegulaInamic"/> (RegulaInamic.Orci.cs).
    /// </summary>
    public partial class InterfataLupta
    {
        /// <summary>The parchment's last rows for one of those an ability would strike (<paramref name="ce"/>: all of them),
        /// after what it does to him.</summary>
        IEnumerable<string> DespreOrci(Prognoza p, Abilitate a, List<Prognoza> ce)
        {
            // stunned or blinded, he lets go of the one behind his shield (if he falls under the blow, that needs no saying)
            bool pierdeTura = Socoteala.IaTura(a.efect) && p.prinderea == Prinderea.Prinde && !p.oprit && !(a.Loveste && p.tinta.viata <= p.Pierde(p.daunaMin));
            var pazit = pierdeTura ? RegulaInamic.Pazit(p.tinta, asezare) : null;
            if (pazit != null) yield return $"<color={k_Galben}>Nu-l mai păzește pe <b>{pazit.Nume}</b></color>";
            var raspuns = Raspunsul(a, ce);
            if (raspuns != null) yield return $"<color={k_Rosu}>{raspuns}</color>";
        }

        /// <summary>That the blow will be given back, by the first of those struck who would (<see cref="Socoteala.CineRaspunde"/>):
        /// with what, how likely, how hard. Null: nobody would, or he surely falls under it.</summary>
        string Raspunsul(Abilitate a, List<Prognoza> ce)
        {
            var c = m_Curent;
            foreach (var p in ce)
            {
                var cel = Socoteala.CineRaspunde(c, a, p.tinta, p.vizat, p.daunaMin);
                if (cel == null) continue;
                bool poateCadea = Socoteala.CineRaspunde(c, a, p.tinta, p.vizat, Socoteala.Dauna(c, a, p.tinta, c.DauneMax, p.critic > 0)) == null;
                var cu = Socoteala.CuCeRaspunde(cel);
                // he is named, unless what stands above is about him: under another's "cade", "Dacă nu cade…" would speak of that one
                string s = cel == m_SubMouse && cel == p.tinta ? (poateCadea ? "Dacă nu cade, îți" : "Îți") : cel.NumeInFraza + (poateCadea ? ", dacă nu cade, îți" : " îți");
                s += $" răspunde cu\u00A0{cu.nume}";
                return c.Are(Efect.ScutLumina) ? s + ",\ndar Scutul de lumină o oprește"
                     : $"{s}:\n{Socoteala.Sansa(cel, cu, c)}% · {Interval(Socoteala.Dauna(cel, cu, c, cel.DauneMin, false), Socoteala.Dauna(cel, cu, c, cel.DauneMax, false))} daune";
            }
            return null;
        }

        /// <summary>Who takes a foe's blow for another, in the panel: a guard or a wall, in place of the one aimed at; or, when he
        /// is aimed at too (the spear through two, a charge along a line), besides his own, all as one blow. Null: everyone his
        /// own.</summary>
        string InLocul(Abilitate a, List<InLupta> vizati, bool pregatita)
        {
            if (!a.Loveste) return null;
            string r = null;
            foreach (var p in Socoteala.Primitori(a, vizati, asezare))
            {
                var ale = vizati.FindAll(v => ReguliLupta.CinePrimeste(v, asezare) == p);   // whose blows he takes
                bool siALui = ale.Remove(p);
                if (ale.Count == 0) continue;
                string cei = string.Join(" și ", ale.ConvertAll(v => v.Nume));
                r = (r != null ? r + " · " : "") + (siALui ? $"{p.Nume} o primește și pentru {cei}"
                    : $"o primește {p.Nume}, în locul {(ale.Count > 1 ? "celor vizați" : "celui vizat")} ({cei})");
                if (pregatita) break;   // beside when it falls there is room for one only
            }
            return r;
        }

        /// <summary>A foe's deed that strikes nobody, in the panel: its numbers (<paramref name="efect"/>: as its card says
        /// them) and, under them, what it means for us.</summary>
        static (string cifre, string nota) FaptaPentruAiLui(Atac at, string efect) => at.cu.efect switch
        {
            Efect.Aparat when at.ce.Count > 0 => ($"+{at.cu.efectTarie} armură", Ui.Legat($"Până la tura lui, loviturile spre {at.ce[0].tinta.Nume} le primește el.")),
            Efect.Riposta when Socoteala.CuCeRaspunde(at.cine) != null => (efect, $"Răspunde loviturilor de aproape cu {Socoteala.CuCeRaspunde(at.cine).nume}."),
            _ => FaptaFiarei(at) ?? (efect, ""),
        };
    }
}
