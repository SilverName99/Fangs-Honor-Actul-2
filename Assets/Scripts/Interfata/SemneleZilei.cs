using System;
using FangsHonor.Lumina;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The day's signs at the top of the screen (interfata_actul2.md, layout A, changed by the author: the time, the
    /// weather and the hour between the place's name and the four buttons): the day/night dial with the hour and the
    /// date under it, the weather before the hour, and under the buttons
    /// the days the orcs' convoy still has to Altaris. What is read here stands on Act 1's parchment. Nothing of it has a
    /// card under the mouse, and a click on the convoy's days does nothing (decided by the author, 27 December 2026); a click
    /// on the clock opens the calendar (<see cref="ClicPeCeas"/>). Anchored to the top right, left of the buttons; the same in
    /// the village, on the road and at the camp.
    /// </summary>
    public class SemneleZilei : MonoBehaviour
    {
        TemaInterfata m_Tema;
        CeasZiNoapte m_Ceas;
        MomentulZilei m_Timp;
        UnityEngine.UI.Image m_Vreme;
        int m_VremeAratata = -1;
        bool m_CuSemn = true;

        /// <summary>
        /// Builds them on <paramref name="canvas"/>: the dial's right edge <paramref name="dreapta"/> from the screen's
        /// right (left of the buttons), the convoy's sign under the buttons.
        /// </summary>
        public static SemneleZilei Creeaza(RectTransform canvas, TemaInterfata tema, float dreapta)
        {
            var root = Ui.Nou("Semnele zilei", canvas);
            Ui.Umple(root);
            var s = root.gameObject.AddComponent<SemneleZilei>();
            s.m_Tema = tema;

            // the dial, half as big (asked by the author), with the hour and the date on their plate under it, wider
            // than the dial so they stay readable
            const float lat = 118f, placa = 240f;
            var ceas = s.m_Ceas = CeasZiNoapte.Creeaza(root, tema, lat, false, false, true);
            var cr = (RectTransform)ceas.transform;
            Ui.Pune(cr, new Vector2(1f, 1f), new Vector2(1f, 1f), cr.sizeDelta, new Vector2(-dreapta - (placa - lat) / 2f, -10f));

            // the weather, before the hour on its plate
            var vf = Ui.Imagine("Vremea", cr, null, Color.clear);
            vf.raycastTarget = false;
            vf.rectTransform.sizeDelta = new Vector2(38f, 36f);
            ceas.SemnOra = vf.rectTransform;
            s.m_Vreme = Ui.Imagine("Iconita", vf.rectTransform, tema.vremeSenin);
            Ui.Umple(s.m_Vreme.rectTransform);
            s.m_Vreme.preserveAspect = true;
            s.m_Vreme.raycastTarget = false;

            // the convoy's days, under the buttons (Act 1's are bigger)
            PlacaConvoiului.Creeaza(root, tema, 22f, 136f);
            s.Actualizeaza();
            return s;
        }

        /// <summary>What a click on the dial or on the hour does (null: nothing).</summary>
        public Action ClicPeCeas
        {
            set
            {
                foreach (var g in m_Ceas.Apasabile)
                {
                    var lm = LaMouse.Pe(g);
                    lm.clic = value;
                    lm.poate = () => m_Timp == null || !m_Timp.OraSeMisca;   // (not while the hours run, on the way or at work)
                }
            }
        }

        /// <summary>How many hours what is under the mouse would take (0: nothing does): the plate shows the hour it leads to.</summary>
        public float Spre { set => m_Ceas.Spre = value; }

        /// <summary>The hour's plate (it hangs out of the dial's own rectangle).</summary>
        public RectTransform Ora => m_Ceas.PlacaOrei;

        /// <summary>So much time has just gone by at once: it rises for a moment from under the hour.</summary>
        public void Trecut(float ore) => m_Ceas.Trecut(ore);

        int m_LocCeas = -1;

        /// <summary>The dial with its hour, alone, goes on another layer as large as this one (over a picture that covers the screen);
        /// null: back to its place.</summary>
        public void CeasulPe(Transform peste)
        {
            var c = m_Ceas.transform;
            if (peste != null)
            {
                if (m_LocCeas < 0) m_LocCeas = c.GetSiblingIndex();
                c.SetParent(peste, false);
            }
            else if (m_LocCeas >= 0)
            {
                c.SetParent(transform, false);
                c.SetSiblingIndex(m_LocCeas);
                m_LocCeas = -1;
            }
        }

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (m_Timp == null) m_Timp = FindAnyObjectByType<MomentulZilei>();
            int v = m_Timp != null ? m_Timp.VremeaCurenta : 0;
            if (v != m_VremeAratata)
            {
                m_VremeAratata = v;
                m_Vreme.sprite = m_Tema.Vreme(v);
            }
            // a clear night has no sign (a sun before 22:00)
            bool cuSemn = v != 0 || m_Timp == null || m_Timp.Ora >= 6f && m_Timp.Ora < 19f;
            if (cuSemn != m_CuSemn)
            {
                m_CuSemn = cuSemn;
                var semn = (RectTransform)m_Vreme.transform.parent;
                semn.gameObject.SetActive(cuSemn);
                m_Ceas.SemnOra = cuSemn ? semn : null;
            }
        }
    }
}
