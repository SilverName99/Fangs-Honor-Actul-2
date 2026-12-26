using System.Collections.Generic;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// What the abilities of two (a trust of 5, LuptaPeRunde.Grup.cs) bring into the fight's words: on the parchment before the
    /// click, why Bram's blow is harder on one who is stunned, and the knife that follows Vale's shield; in the panel, at a
    /// foe's turn, that the shield of light will blind him. The names are the ones the book explains.
    /// </summary>
    public partial class InterfataLupta
    {
        /// <summary>The parchment's rows about them, for one of those an ability would strike.</summary>
        IEnumerable<string> DespreGrup(Prognoza p, Abilitate a)
        {
            if (!a.Loveste || p.oprit) yield break;
            if (Socoteala.PeNicovala(m_Curent, p.tinta))
                yield return $"<color={k_Galben}>{LuptaPeRunde.NumeInDoi(m_Curent.Nume)}: +{Mathf.RoundToInt((Socoteala.Nicovala - 1f) * 100f)}% pe amețiți</color>";
            var cutit = LuptaPeRunde.CutitulLuiFinn(asezare, m_Curent, a, out var finn);
            if (cutit == null || p.prinderea != Prinderea.Prinde || p.tinta.viata <= p.Pierde(p.daunaMin)) yield break;   // not stunned, or felled by the shield alone
            yield return $"<color={k_Galben}>{LuptaPeRunde.NumeInDoi(finn.Nume)}: apoi Finn,\n{Socoteala.Sansa(finn, cutit, p.tinta)}% · "
                       + $"{Interval(Socoteala.Dauna(finn, cutit, p.tinta, finn.DauneMin, false), Socoteala.Dauna(finn, cutit, p.tinta, finn.DauneMax, false))} daune</color>";
        }

        /// <summary>That the shield of light stops this blow, and blinds the one who gives it when Elian can do that.</summary>
        string ScutulOpreste(Atac at, Prognoza p) =>
            "Scutul de lumină o oprește" + (LuptaPeRunde.Orbeste(asezare, p.tinta, at.cine, out _, out _) ? " și îl orbește" : "");
    }
}
