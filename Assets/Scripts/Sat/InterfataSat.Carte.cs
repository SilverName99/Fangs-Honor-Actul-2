using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>What the screen has of the book: the light of what is new round its button, and
    /// the place of a step shown on the map from a mission's page.</summary>
    public partial class InterfataSat
    {
        LoculMisiunii m_LoculMisiunii;

        void FaNoutatile()
        {
            var buton = m_Patrate.FirstOrDefault(p => p.name == "Cartea");
            if (buton != null) LuminaCartii.Pune(buton);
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
