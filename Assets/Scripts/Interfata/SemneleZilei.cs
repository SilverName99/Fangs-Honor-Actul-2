using System;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The day's signs at the top of the screen (interfata_actul2.md, layout A, changed by the author: the time, the
    /// weather and the hour between the place's name and the four buttons): the day/night dial with the hour and the
    /// date under it, the weather before the hour (what it does under the mouse, as in the fight), and under the buttons
    /// the days the orcs' convoy still has to Altaris. What is read here stands on Act 1's parchment. The dial, the hour
    /// and the convoy answer the mouse with one card of time; a click on the dial may open the day's page. Anchored to the
    /// top right, left of the buttons; the same in the village, on the road and at the camp.
    /// </summary>
    public class SemneleZilei : MonoBehaviour
    {
        TemaInterfata m_Tema;
        CeasZiNoapte m_Ceas;
        MomentulZilei m_Timp;
        UnityEngine.UI.Image m_Vreme;
        Action<string, string> m_Fisa;
        int m_VremeAratata = -1;
        Action m_LaVreme;   // the mouse is on the weather's sign: its card, told again when the weather changes under it
        bool m_CuSemn = true;

        /// <summary>
        /// Builds them on <paramref name="canvas"/>: the dial's right edge <paramref name="dreapta"/> from the screen's
        /// right (left of the buttons), the convoy's sign under the buttons. <paramref name="fisa"/> shows a card.
        /// </summary>
        public static SemneleZilei Creeaza(RectTransform canvas, TemaInterfata tema, float dreapta, Action<string, string> fisa)
        {
            var root = Ui.Nou("Semnele zilei", canvas);
            Ui.Umple(root);
            var s = root.gameObject.AddComponent<SemneleZilei>();
            s.m_Tema = tema;
            s.m_Fisa = fisa;

            // the dial, half as big (asked by the author), with the hour and the date on their plate under it, wider
            // than the dial so they stay readable
            const float lat = 118f, placa = 240f;
            var ceas = s.m_Ceas = CeasZiNoapte.Creeaza(root, tema, lat, false, false, true);
            var cr = (RectTransform)ceas.transform;
            Ui.Pune(cr, new Vector2(1f, 1f), new Vector2(1f, 1f), cr.sizeDelta, new Vector2(-dreapta - (placa - lat) / 2f, -10f));

            // the weather, before the hour on its plate, with a card of its own under the mouse (as in the fight)
            var vf = Ui.Imagine("Vremea", cr, null, Color.clear);
            vf.rectTransform.sizeDelta = new Vector2(38f, 36f);
            ceas.SemnOra = vf.rectTransform;
            s.m_Vreme = Ui.Imagine("Iconita", vf.rectTransform, tema.vremeSenin);
            Ui.Umple(s.m_Vreme.rectTransform);
            s.m_Vreme.preserveAspect = true;
            s.m_Vreme.raycastTarget = false;
            var vm = LaMouse.Pe(vf.gameObject);
            vm.intra = () =>
            {
                int v = s.m_Timp != null ? s.m_Timp.VremeaCurenta : 0;
                s.m_Fisa?.Invoke(EfectVreme.Nume(v), EfectVreme.Text(v) + Sat.VremeaDrumului.PeDrum(v));
                s.fisaSub?.Invoke(ceas.PlacaOrei);
                s.m_LaVreme = vm.intra;
            };
            vm.iese = () =>
            {
                s.m_LaVreme = null;
                s.m_Fisa?.Invoke(null, null);
            };

            // the convoy's days, under the buttons (Act 1's are bigger)
            PlacaConvoiului.Creeaza(root, tema, 22f, 136f);
            s.Actualizeaza();
            return s;
        }

        /// <summary>What the card of time says (its title, its text), asked for each time the mouse comes.</summary>
        public Func<(string titlu, string text)> fisaTimpului;

        /// <summary>Told after a card is shown: the plate it stands under.</summary>
        public Action<RectTransform> fisaSub;

        RectTransform m_SubTimp;   // the plate the card of time stands under (null: the mouse is not on the dial)
        int m_MinutFisa;           // the minute it was written at

        int Minutul => m_Timp != null ? Mathf.FloorToInt(m_Timp.OraTotala * 60f + 0.5f) : 0;

        void FisaTimpului(RectTransform sub)
        {
            if (fisaTimpului == null) return;
            m_SubTimp = sub;
            m_MinutFisa = Minutul;
            var (titlu, text) = fisaTimpului();
            m_Fisa?.Invoke(titlu, text);
            fisaSub?.Invoke(sub);
        }

        /// <summary>The card of time says the hour of the clock over it while the mouse stays there: on the road the hours run.</summary>
        public void TineFisa()
        {
            if (m_SubTimp != null && Minutul != m_MinutFisa) FisaTimpului(m_SubTimp);
        }

        /// <summary>The dial and the hour answer the mouse: the card of time, and what a click on them does (null: nothing). The
        /// weather's sign on that plate and the convoy's plate have cards of their own, and do the same at a click.</summary>
        public Action ClicPeCeas
        {
            set
            {
                foreach (var g in m_Ceas.Apasabile)
                {
                    var lm = LaMouse.Pe(g);
                    lm.intra = () => FisaTimpului(m_Ceas.PlacaOrei);
                    lm.iese = () =>
                    {
                        m_SubTimp = null;
                        m_Fisa?.Invoke(null, null);
                    };
                    LaClic(lm, value);
                }
                LaClic(LaMouse.Pe(m_Vreme.transform.parent.gameObject), value);
                if (transform.Find("Convoiul") is RectTransform cv) LaClic(LaMouse.Pe(cv.gameObject), value);
            }
        }

        // (while the hours run, on the way or at work, the page does not open: then the fingertip does not say it would)
        void LaClic(LaMouse lm, Action clic)
        {
            lm.clic = clic;
            lm.poate = () => m_Timp == null || !m_Timp.OraSeMisca;
        }

        /// <summary>How many hours what is under the mouse would take (0: nothing does): the plate shows the hour it leads to.</summary>
        public float Spre { set => m_Ceas.Spre = value; }

        /// <summary>The hour's plate (it hangs out of the dial's own rectangle).</summary>
        public RectTransform Ora => m_Ceas.PlacaOrei;

        /// <summary>So much time has just gone by at once: it rises for a moment from under the hour.</summary>
        public void Trecut(float ore) => m_Ceas.Trecut(ore);

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (m_Timp == null) m_Timp = FindAnyObjectByType<MomentulZilei>();
            int v = m_Timp != null ? m_Timp.VremeaCurenta : 0;
            if (v != m_VremeAratata)
            {
                m_VremeAratata = v;
                m_Vreme.sprite = m_Tema.Vreme(v);
                m_LaVreme?.Invoke();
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
