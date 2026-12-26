using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>What the screen has of the book: the sign of what is new on its button, the news of a step at the bottom, and
    /// the place of a step shown on the map from a mission's page.</summary>
    public partial class InterfataSat
    {
        LoculMisiunii m_LoculMisiunii;
        VesteaPasului m_Vestea;

        void FaNoutatile()
        {
            var buton = m_Patrate.FirstOrDefault(p => p.name == "Cartea");
            if (buton == null) return;
            var semn = SemnNou.Pune(buton, tema, 36f, Vector2.one, new Vector2(-9f, -10f));
            semn.gameObject.SetActive(false);
            LaMouse.Pe(buton.gameObject).intra += () =>
            {
                string nou = Noutati.InCuvinte(CarteaJocului.File);
                if (nou != "") FisaSub("Cartea (C)", $"Grupul, abilitățile, misiunile și jurnalul drumului.\n<b>Ceva nou la:</b> {nou}.");
            };
            m_Vestea = VesteaPasului.Creeaza(this, m_Canvas, semn);
        }

        /// <summary>The map shows the place of a mission's step (Esc goes back to the book).</summary>
        public bool SeArataLocul => m_LoculMisiunii != null && m_LoculMisiunii.Deschisa;

        // "Arată pe hartă ›", from the book
        void ArataPeHarta(string misiune)
        {
            var loc = LoculMisiunii.Al(Misiunile.Incepute().FirstOrDefault(s => s.misiune.id == misiune));
            if (loc == null) return;
            if (m_LoculMisiunii == null) m_LoculMisiunii = LoculMisiunii.Creeaza(this, m_Canvas);
            InchideCelelalte(null);
            Fisa(null, null);
            m_LoculMisiunii.Arata(loc, misiune);
        }
    }
}
