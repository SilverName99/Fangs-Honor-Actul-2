using System.Collections;
using System.Collections.Generic;
using FangsHonor.Lumina;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The end of a stage, on the map (accepted by the author, 23 December 2026; the study's A3): the book's page
    /// (<see cref="PaginaDrumului"/>) over the place just reached, and what is chosen on it. Into a village one goes from it;
    /// a place with no house to sleep in offers the camp instead, when the evening is near; by day the page is only read.
    /// </summary>
    public partial class HartaSectorului
    {
        const float k_SearaLaLoc = 17f;   // from this hour the page offers the camp: two before the road's own stop (PROVISIONAL)

        // the page of the stage; pleaca: who of the group goes home from here, in words
        IEnumerator Pagina(Plan p, Etapa.Fila fila, IEnumerable<string> pleaca)
        {
            var l = p.spre;
            float acum = Momentul != null ? Momentul.OraTotala : p.sosire, ora = Mathf.Repeat(acum, 24f);
            string cine = string.Join(" ", pleaca);
            if (cine != "") fila.randuri.Add((Etapa.Fel.Pleaca, cine));
            var d = Calendar.Data(1 + Mathf.FloorToInt(acum / 24f));
            bool sat = !string.IsNullOrEmpty(l.vedere), seara = !sat && (ora >= k_SearaLaLoc || ora < 5f);
            var butoane = sat ? new[] { $"Intră în {l.nume}", "Rămâi pe hartă" } : seara ? new[] { "Fă tabăra aici", "Rămâi pe hartă" } : new[] { "Mai departe" };
            string parte = ora >= 14f && ora < 17f ? "după-amiaza" : TimpSat.Moment(ora);   // (written as a date is: four o'clock is no noon)
            var pag = PaginaDrumului.Arata(m_Fise, m_Tema, Imaginea(l), l.nume, Descriere(l), Gol(l) ? k_Gol : null,
                                           $"{d.ziSaptamana.ToLowerInvariant()}, {d.zi} {d.luna} · {parte}", fila, butoane);
            while (pag.Ales < 0) yield return null;
            bool inainte = pag.Ales == 0;
            pag.gameObject.SetActive(false);   // (closed from this very moment, not from the frame's end)
            Destroy(pag.gameObject);
            if (inainte && sat) SatNavigare.Instanta.Mergi(l.vedere);
            else if (inainte && seara) yield return TabaraLaLoc(p.TerenLa(1f), l.nod);
        }

        // a night at the place, as at the garrison's bridge (TabaraLaPod): they wait for the evening, then the camp
        IEnumerator TabaraLaLoc(string teren, string nod)
        {
            var mz = Momentul;
            if (mz == null) yield break;
            Merge = true;   // the map takes no clicks
            float ora = Mathf.Repeat(mz.OraTotala, 24f);
            if (ora >= plecare && ora < popas)
            {
                mz.AvanseazaOra(popas - ora, 1.6f);
                while (mz.OraSeMisca) yield return null;
            }
            float zori = Calatoria.ZoriDupa(mz.OraTotala);
            Calatoria.TabaraLaCapat(nod);
            var tab = TaberaNoptii.Arata(SatNavigare.Instanta.interfata, 1, teren);
            while (!tab.Gata) yield return null;
            if (mz.OraTotala < zori - 0.01f) mz.AvanseazaOra(zori - mz.OraTotala, secundeNoapte);   // (if the camp itself did not show it passing)
            while (mz.OraSeMisca) yield return null;
            yield return tab.Iesi();
            Merge = false;
            Salvare.Acum("a camp's morning");
        }
    }
}
