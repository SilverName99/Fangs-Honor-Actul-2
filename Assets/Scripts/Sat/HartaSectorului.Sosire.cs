using System.Collections;
using System.Collections.Generic;
using FangsHonor.Lumina;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The end of a stage, on the map (accepted by the author, 23 December 2026; the study's A3): the book's page
    /// (<see cref="PaginaDrumului"/>) over the village just reached, from which one goes in. A place with no house ends no stage
    /// (28 December 2026: from place to place the road goes on); a night there is a camp.
    /// </summary>
    public partial class HartaSectorului
    {
        // the page of the stage; pleaca: who of the group goes home from here, in words; grup: what the road did to the group, at
        // the stage's end (the convoy's row comes after it)
        IEnumerator Pagina(Plan p, Etapa.Fila fila, IEnumerable<string> pleaca, List<(Etapa.Fel, string)> grup)
        {
            int convoi = fila.randuri.FindIndex(r => r.fel == Etapa.Fel.Convoi);
            fila.randuri.InsertRange(convoi < 0 ? fila.randuri.Count : convoi, grup);
            var l = p.spre;
            float acum = Momentul != null ? Momentul.OraTotala : p.sosire, ora = Mathf.Repeat(acum, 24f);
            string cine = string.Join(" ", pleaca);
            if (cine != "") fila.randuri.Add((Etapa.Fel.Pleaca, cine));
            // where the inn has an evening of its own (Surse/Drum/grup.txt), until it has been had; not in the hours when it sleeps
            if (PovesteaSat.AreSeara(l.vedere) && ora >= 5f && ora < 22f)
                fila.randuri.Add((Etapa.Fel.Han, $"Aici e han: {(ora >= 19f ? "în seara asta" : "diseară")} putem dormi în paturi."));
            var d = Calendar.Data(1 + Mathf.FloorToInt(acum / 24f));
            string parte = ora >= 14f && ora < 17f ? "după-amiaza" : TimpSat.Moment(ora);   // (written as a date is: four o'clock is no noon)
            var pag = PaginaDrumului.Arata(m_Fise, m_Tema, Imaginea(l), l.nume, Descriere(l), null,
                                           $"{d.ziSaptamana.ToLowerInvariant()}, {d.zi} {d.luna} · {parte}", fila, $"Intră în {l.nume}", "Rămâi pe hartă");
            while (pag.Ales < 0) yield return null;
            bool inainte = pag.Ales == 0;
            pag.gameObject.SetActive(false);   // (closed from this very moment, not from the frame's end)
            Destroy(pag.gameObject);
            if (inainte) SatNavigare.Instanta.Mergi(l.vedere);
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
            var tab = TaberaNoptii.Arata(SatNavigare.Instanta.interfata, m_Strat, teren);
            while (!tab.Gata) yield return null;
            if (mz.OraTotala < zori - 0.01f) mz.AvanseazaOra(zori - mz.OraTotala, secundeNoapte);   // (if the camp itself did not show it passing)
            while (mz.OraSeMisca) yield return null;
            yield return tab.Iesi();
            Merge = false;
            Salvare.Acum("a camp's morning");
        }
    }
}
