using FangsHonor.Lumina;
using UnityEngine;

namespace FangsHonor.Sat
{
    public partial class DrumulDeAproape
    {
        float m_HartaNoapte = -1f;   // 0..1: how much the small map's night picture covers the day's

        // the small map stands in the light of the road (in the colours of the day it was the brightest thing on an evening's
        // screen); its night picture comes at the hour it comes on the map itself
        void LuminaHartii()
        {
            float spre = OreleZilei.NoaptePictata(TimpSat.Ora) ? 1f : 0f;
            m_HartaNoapte = m_HartaNoapte < 0f ? spre : Mathf.MoveTowards(m_HartaNoapte, spre, Time.deltaTime / 1.5f);
            var l = TimpSat.Lumina;
            m_Zi.color = new Color(l.r, l.g, l.b);
            m_Noapte.color = new Color(1f, 1f, 1f, m_HartaNoapte);
        }
    }
}
