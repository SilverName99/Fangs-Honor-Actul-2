using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    // The chest in Vale's room, open behind the plank (painted, Surse/Interfata/inventar_idei/D/cufar_generat.png): its forty
    // places, ten on a row, and at the right the gear left in it, which takes none.
    public partial class FoileRucsacului
    {
        const float k_LocCufar = 82f, k_PasCufar = 88f, k_SusCufar = 256f;

        void Cufarul()
        {
            var p = Tava.Zona(m_T.spate, "Foaie Cufar");
            Tava.LuminaMare(p, 960f, 380f, 1000f, 520f, Tava.Rgb(255, 174, 90, 0.235f));
            var la = new Rect(960f - 785.75f, 10.24f, 1571.5f, 789.5f);
            Tava.Contur(p, "umbra_cufar", la, new Color(0f, 0f, 0f, 0.93f), 6f);
            Tava.Pune(p, "cufar", la.x, la.y, la.width, la.height);

            var lucruri = Rucsacul.InCufar();
            var celule = Casutele(lucruri);
            string cate = $"{celule.Count} / {Rucsacul.LocuriCufar} de locuri";
            float l1 = m_T.Lat("Cufărul", m_T.titlu, 42f), x = 960f - (l1 + 22f + m_T.Lat(cate, m_T.fb, 28f)) / 2f;
            m_T.Rand(p, "Cufărul", m_T.titlu, 42f, Tava.Aur, x, 112f);
            m_T.Rand(p, cate, m_T.fb, 28f, celule.Count >= Rucsacul.LocuriCufar ? Tava.Rosu : Tava.Crem, x + l1 + 22f, 114f);
            m_T.Rand(p, "Ce lași aici rămâne acasă, în Baum.", m_T.fi, 22f, Tava.CremStins, 361f, 229f);
            for (int i = 0; i < Rucsacul.LocuriCufar; i++)
                Casuta(p, 361f + i % 10 * k_PasCufar, k_SusCufar + i / 10 * k_PasCufar, k_LocCufar, i < celule.Count ? celule[i].l : null, i < celule.Count ? celule[i].loc : 0, true);
            TitluNepurtate(p, 1307f, 228f, 22f, 19f, 10f);
            Piesele(p, lucruri.Where(l => l.piesa != null).ToList(), 2, 1307f, k_SusCufar, k_LocCufar, k_PasCufar, 3, 4, true);
        }

        void SpreCufar(Detalii d, Rucsacul.Lucru l)
        {
            m_Cate = Mathf.Clamp(m_Cate, 1, l.cate);
            if (l.piesa == null) d.pas = l.cate;
            d.fapta = m_AlesSus ? "Ia în rucsac" : "În cufăr";
            bool sus = m_AlesSus;
            d.laFapta = () => Muta(Bucati(l, m_Cate), sus);
            if (!sus) d.arunca = () => Arunca(Bucati(l, m_Cate));   // (a piece of gear too: here things are sorted)
            if (l.piesa != null) return;
            // what is worth knowing before it is moved
            if (sus && Rucsacul.Incape(l.id, 1) == 0)
            {
                d.urmare = "Nu e loc în rucsac.";
                d.rau = true;
                d.laFapta = null;
            }
            else if (!sus && l.id == "ratii") d.urmare = RatiiRamase(Rucsacul.Cate("ratii") - m_Cate);
            else
            {
                int dincolo = sus ? Rucsacul.Cate(l.id) : Rucsacul.InCufar().Where(x => x.id == l.id).Sum(x => x.cate);
                if (dincolo > 0) d.urmare = $"{(sus ? "În rucsac" : "În cufăr")} mai {(dincolo == 1 ? "e una" : $"sunt {dincolo}")}.";
            }
        }

        static string RatiiRamase(int n) => n <= 0 ? "Grupul rămâne fără rații." : $"Grupului îi {(n == 1 ? "rămâne o rație" : $"rămân {HartaSectorului.Cate(n, "rație", "rații")}")}.";
    }
}
