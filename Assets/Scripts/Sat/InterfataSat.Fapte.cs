using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What a click on a thing of the house does at once, with its picture over the screen (<see cref="ImagineaFaptei"/>): water for the
    /// flasks, the bread on the table (as in Act 1, asked by the author again on 27 December 2026). Once a day each; in the
    /// evening and at night neither, as he decided in Act 1.
    /// </summary>
    public partial class InterfataSat
    {
        void IaApa() => Ia("apa_casa", "apa:+2", "apa", "Mi-am umplut ploștile azi.");

        // (the same bread his mother gives him if he asks for it: once a day, from her or from the table)
        void IaPaine() => Ia("paine_miriam", "paine:+2", "paine", "Am luat pâinea de azi.");

        void Ia(string semn, string ce, string poza, string gata)
        {
            var mz = TimpSat.Momentul;
            if (mz == null || mz.OraSeMisca) return;
            if (Povestea.AreAzi(semn)) Mesaj(gata);
            else if (TimpSat.Ora < 5f || TimpSat.Ora >= 18f) Mesaj("Mâine dimineață.");
            else if (Rucsacul.Incape(ce.Split(':')[0], 1) == 0) Mesaj("Rucsacul e plin.");
            else
                ImagineaFaptei.Arata(this, poza, () =>
                {
                    var linii = Calatoria.Aplica(new Calatoria.Optiune { efecte = $"obiect={ce};semn={semn}" }, out _, out _);
                    Salvare.Acum("took " + poza);
                    return CuPoze(linii);
                });
        }

        /// <summary>The lines of <see cref="Calatoria.Aplica"/> that are so many of a thing with a picture of its own, for the foot of
        /// a picture; those are taken out of <paramref name="linii"/>.</summary>
        public List<(Sprite, string)> CuPoze(List<(string text, bool bine)> linii)
        {
            var l = new List<(Sprite, string)>();
            foreach (var p in linii.ToList())
            {
                var g = System.Text.RegularExpressions.Regex.Match(p.text, @"^\+(\d+) (?:de )?(.+)$");
                var poza = g.Success ? PozaLui(g.Groups[2].Value) : null;
                if (poza == null) continue;
                linii.Remove(p);
                l.Add((poza, "+" + g.Groups[1].Value));
            }
            return l;
        }

        /// <summary>The picture of what a line of <see cref="Calatoria.Aplica"/> names ("pâine", "monede"); null: it has none.</summary>
        public Sprite PozaLui(string nume) =>
            nume.StartsWith("moned") ? tema.iconMonede : nume.StartsWith("rați") ? Rucsacul.Icon("ratii")
            : Ratia.Lucruri.FirstOrDefault(l => l.nume == nume || l.Cate(2) == nume)?.Imagine is { } lucru ? lucru : Rucsacul.Icon("obiect:" + nume);   // ("2 Legături de lumânări" too)

        /// <summary>The dial with the hour goes over a picture that covers the screen (null: back to its place).</summary>
        public void CeasulPeste(Transform peste)
        {
            if (m_Semne != null) m_Semne.CeasulPe(peste);
        }
    }
}
