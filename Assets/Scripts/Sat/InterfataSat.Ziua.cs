using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The clock in the village's interface: the hour a way leads to, and the calendar a click on it opens. The day's page ("Ziua de
    /// azi"), its waiting and the card of time are gone (decided by the author, 27 December 2026).
    /// </summary>
    public partial class InterfataSat
    {
        /// <summary>The hours the way under the mouse takes (0: none): the plate under the dial shows the hour it leads to.</summary>
        public float OreSub { set { if (m_Semne != null) m_Semne.Spre = value; } }

        /// <summary>A way of so many hours was walked: it rises for a moment from under the hour.</summary>
        public void Trecut(float ore) { if (m_Semne != null) m_Semne.Trecut(ore); }

        /// <summary>A click on the clock opens the calendar (not while the hours run, on the way or at work).</summary>
        void DeschideCalendarul()
        {
            var mz = TimpSat.Momentul;
            if (mz == null || mz.OraSeMisca) return;
            CalendarulJocului.Arata(m_Canvas, tema, 1 + Mathf.FloorToInt((mz.OraTotala + 0.01f) / 24f));
        }

        // the place's name answers the mouse only in a village (on the big maps and on the road it is only read)
        void InSat(VedereSat v)
        {
            if (m_Placa != null) PrivireDePeNume(v != null && Asezarea(v) != null);
        }

        /// <summary>The village a view is in (its map: harta, satuc); null on the maps above.</summary>
        public static VedereSat Asezarea(VedereSat v)
        {
            var nav = SatNavigare.Instanta;
            for (; v != null && nav != null; v = string.IsNullOrEmpty(v.parinte) ? null : nav.Gaseste(v.parinte))
                if (v.parinte == "sector") return v;
            return null;
        }
    }
}
