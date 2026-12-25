using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    // Behind the cloth sign in the corner: the story's things (ObiectePoveste), in the group's place, large on the plank, as
    // in Act 1's page of them. The one picked is told at the left of the tray, with what can be done with it.
    public partial class FoileRucsacului
    {
        /// <summary>The cloth sign hangs in the corner (the inventory has it; the chest and the shop don't).</summary>
        public bool CuPoveste;

        bool m_Poveste;   // they are in sight
        int m_AlesPoveste;

        /// <summary>The story's things are in the group's place.</summary>
        public bool EPoveste => m_Poveste;

        /// <summary>Shows the story's things, or the group again.</summary>
        public void Intoarce()
        {
            m_Poveste = !m_Poveste;
            m_AlesPoveste = 0;
            Nimic();
            m_Refa();
        }

        void Povestea()
        {
            var p = Tava.Zona(m_T.spate, "Poveste");
            var toate = ObiectePoveste.Avute();
            m_T.Rand(p, "Obiecte de poveste", m_T.titlu, 46f, Tava.Aur, 960f, 62f, 0.5f);
            if (toate.Count == 0)   // (Act 1's words)
            {
                Tava.Lumina(p, 960f, 430f, 760f, 330f, Tava.Rgb(255, 172, 84, 0.197f));
                m_T.Rand(p, "Încă nimic.", m_T.fi, 30f, Tava.Crem, 960f, 380f, 0.5f);
                m_T.Rand(p, "Cheile, scrisorile și celelalte lucruri importante", m_T.fi, 26f, Tava.CremStins, 960f, 428f, 0.5f);
                m_T.Rand(p, "apar aici și nu se pot pierde.", m_T.fi, 26f, Tava.CremStins, 960f, 464f, 0.5f);
                m_T.Romb();
                return;
            }
            m_T.Rand(p, "Nu țin loc în rucsac și nu se pot pierde.", m_T.fi, 24f, Tava.Crem, 960f, 112f, 0.5f);
            m_AlesPoveste = Mathf.Clamp(m_AlesPoveste, 0, toate.Count - 1);
            var peScandura = Tava.Zona(m_T.fata, "Foaie Poveste");
            float pas = Mathf.Min(570f, 1710f / toate.Count);
            for (int i = 0; i < toate.Count; i++)
            {
                var o = toate[i];
                int care = i;
                bool ales = m_Ales == null && i == m_AlesPoveste;
                float x = 960f + (i - (toate.Count - 1) / 2f) * pas;
                Tava.Lumina(p, x, 520f, 330f * pas / 570f, 260f, Tava.Rgb(255, 172, 84, ales ? 0.219f : 0.116f));
                var z = Ui.Nou("Obiect de poveste", peScandura);
                Tava.La(z, x - pas / 2f + 20f, 180f, pas - 40f, 530f);
                var atinge = z.gameObject.AddComponent<UnityEngine.UI.Image>();
                atinge.color = Color.clear;
                float mijloc = (pas - 40f) / 2f;
                m_T.Rand(z, o.nume, m_T.titlu, 30f, ales ? Tava.Aur : Tava.Crem, mijloc, 30f, 0.5f, pas - 50f);
                var t = Ui.Text("Text", z, o.text, 23f, Tava.Crem, TMPro.TextAlignmentOptions.Top, m_T.fi);
                Tava.Umbreste(t);
                t.lineSpacing = 17f;
                Tava.La(t.rectTransform, mijloc - Mathf.Min(215f, mijloc), 59f, Mathf.Min(430f, 2f * mijloc), 90f);
                var desen = o.icon(m_T.ui.tema);
                UnityEngine.UI.Image im = null;
                if (desen != null)
                {
                    float k = pas / 570f;
                    var la = Tava.Potrivit(desen, mijloc, 530f, o.cutie.x * k, o.cutie.y * k, 1f);
                    Tava.Umbra(z, mijloc, 526f, la.width * 0.56f, 16f, 1f);
                    if (ales) Tava.LuminaLui(z, desen, la);
                    im = Tava.Desen(z, desen, la, ales ? Color.white : Tava.Rgb(230, 230, 230));
                }
                var lm = LaMouse.Pe(z.gameObject);
                lm.intra = () => { if (im != null) im.color = Color.white; };
                lm.iese = () => { if (im != null && !ales) im.color = Tava.Rgb(230, 230, 230); };
                lm.clic = () =>
                {
                    Nimic();
                    m_AlesPoveste = care;
                    m_Refa();
                };
                lm.poate = () => !ales;
            }
        }

        Detalii DinPoveste()
        {
            var toate = ObiectePoveste.Avute();
            if (toate.Count == 0)
                return new Detalii { nume = "Nimic ales", icon = m_T.ui.tema.iconRucsac, stins = true, descriere = "Aici se adună ce ține de poveste.", urmare = "Înapoi la grup: steagul din colț." };
            var o = toate[Mathf.Clamp(m_AlesPoveste, 0, toate.Count - 1)];
            var d = new Detalii { nume = o.nume, icon = o.icon(m_T.ui.tema), descriere = o.text, urmare = "Nu ține loc în rucsac." };
            if (SeDeschide(o))
            {
                d.fapta = o.buton;
                d.laFapta = () => m_T.ui.MergiLa(o.vedere);
            }
            return d;
        }

        // the map can be opened from the village and its places; not while it is in sight, on the road, or over an event that
        // waits for its answer
        static bool SeDeschide(ObiectePoveste.Obiect o)
        {
            var nav = SatNavigare.Instanta;
            return o.vedere != null && nav != null && nav.Curenta != null && nav.Curenta.id != o.vedere && nav.Gaseste(o.vedere) != null && !PanouEveniment.Deschis;
        }
    }
}
