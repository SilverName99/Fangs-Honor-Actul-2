using FangsHonor.Interfata;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>The whole view at once (<see cref="PrivireAnsamblu"/>), as the rest of the village asks about it, and the place's
    /// name that opens it.</summary>
    public partial class InterfataSat
    {
        PrivireAnsamblu m_Privire;
        NimeniAici m_Gol;   // what an empty room says, under its name

        /// <summary>It is on the screen: the signs and the names of the ways give their place to its plates.</summary>
        public bool SePriveste => m_Privire != null && m_Privire.Deschisa;

        /// <summary>The place whose plate is under the mouse (null: none).</summary>
        public TintaSat SubPlacuta => SePriveste ? m_Privire.SubMouse : null;

        /// <summary>Esc: closes it, if a click had opened it (else the place of a mission's step, shown from the book).</summary>
        public bool InchidePrivirea() => m_Privire != null && m_Privire.Inchide() || m_LoculMisiunii != null && m_LoculMisiunii.Inchide();

        // the place's name answers the mouse only in a village (on the road, on the big maps, it is only read)
        void PrivireDePeNume(bool da)
        {
            var im = m_Placa.GetComponent<Image>();
            im.raycastTarget = da;
            if (!da || m_Placa.GetComponent<LaMouse>() != null) return;
            var lm = LaMouse.Buton(m_Placa.gameObject, 1.03f);
            lm.intra = () =>
            {
                if (SePriveste) return;   // (nothing more to say of it, and the card would stand over the plate of the church)
                FisaSub("Privire de ansamblu", $"Cine e în fiecare loc și ce e de făcut.\n<i>{Pergament.In(Pergament.MaroStins, "Un clic, sau ține apăsat Tab.")}</i>");
                SubPiesa(m_Gol != null && m_Gol.Foaia != null ? m_Gol.Foaia : m_Placa);
            };
            lm.iese = () => FisaSub(null, null);
            lm.clic = () =>
            {
                m_Privire?.Comuta();
                FisaSub(null, null);
            };
        }
    }
}
