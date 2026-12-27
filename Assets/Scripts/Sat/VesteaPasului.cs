using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The news of a step, on a strip of Act 1's parchment at the bottom of the screen (on the road seen from close by, under
    /// its title): the mission, what was done (✓) and what is to be done now ("Pas nou: …", or "De făcut: …" when it is the
    /// same as before), "(în carte)". It waits until nobody talks and nothing is open over the place, and stays until the next
    /// click, which is not its own business unless it is on it: then the book opens at that mission. Once that step is over it
    /// goes by itself, for the news of the next. It also keeps <see cref="Noutati"/> up to date and the sign on the book's button.
    /// </summary>
    public class VesteaPasului : MonoBehaviour
    {
        const float k_Jos = 54f, k_PesteBanda = BandaDrumului.Jos + BandaDrumului.Inalt + 12f;
        const float k_SubTitlu = 164f;   // seen from close by: under the name of the way, lower than the clock's plate
        const float k_LatMin = 420f, k_LatMax = 1040f, k_Margine = 38f, k_Sus = 22f, k_Rand = 29f, k_Semn = 30f;
        const float k_Liniste = 1f;    // how long nothing else has been going on before it comes (more than the first thoughts of the act wait)
        const float k_DeCitit = 0.8f;  // a click made in its first moments was meant for something else
        const float k_Citita = 4f;     // this long on the screen, it was read: a click in what opened over it counts too

        InterfataSat m_Ui;
        RectTransform m_Rt, m_Bifa, m_SemnButon;
        CanvasGroup m_Grup;
        TextMeshProUGUI m_Titlu, m_Facut, m_Pas, m_InCarte;
        string m_Misiune;      // the one it tells of (null: no news)
        string m_PasulSpus;    // and the step it says comes next (null: none, the mission is closed)
        bool m_Drumul;         // that is the main road, whose chapters are told as one
        bool m_Peste, m_EraLiber;
        float m_Pana, m_Liniste, m_De, m_Apare;

        /// <param name="semn">The sign on the book's button.</param>
        public static VesteaPasului Creeaza(InterfataSat ui, RectTransform panza, RectTransform semn)
        {
            var f = Pergament.Foaie("Vestea pasului", panza, 2f);
            var v = f.gameObject.AddComponent<VesteaPasului>();
            v.m_Ui = ui;
            v.m_SemnButon = semn;
            v.m_Rt = f.rectTransform;
            v.m_Grup = f.gameObject.AddComponent<CanvasGroup>();
            v.m_Grup.alpha = 0f;
            v.m_Grup.blocksRaycasts = false;
            v.m_Titlu = Pergament.Scrie(v.m_Rt, ui.tema, "Titlu", "", 21f, Pergament.Maro, Pergament.Litera.Groasa, 0f, 0f, 0f, 0f, TextAlignmentOptions.MidlineLeft);
            v.m_Facut = Pergament.Scrie(v.m_Rt, ui.tema, "Facut", "", 19f, Pergament.MaroStins, Pergament.Litera.Dreapta, 0f, 0f, 0f, 0f, TextAlignmentOptions.MidlineLeft);
            v.m_Pas = Pergament.Scrie(v.m_Rt, ui.tema, "Pas", "", 19f, Pergament.Maro, Pergament.Litera.Groasa, 0f, 0f, 0f, 0f, TextAlignmentOptions.MidlineLeft);
            v.m_InCarte = Pergament.Scrie(v.m_Rt, ui.tema, "In carte", "(în carte)", 18f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 0f, 0f, 0f, TextAlignmentOptions.MidlineLeft);
            var bifa = Ui.Text("Bifa", v.m_Rt, "✓", 22f, Pergament.Verde, TextAlignmentOptions.Center, FonturiActul1.Semne != null ? FonturiActul1.Semne : FonturiActul1.Caveat);
            v.m_Bifa = bifa.rectTransform;
            foreach (var t in new[] { v.m_Titlu, v.m_Facut, v.m_Pas, v.m_InCarte, bifa }) t.textWrappingMode = TextWrappingModes.NoWrap;
            var lm = LaMouse.Buton(f.gameObject, 1.015f);
            lm.intra = () => v.m_Peste = true;
            lm.iese = () => v.m_Peste = false;
            // (it comes where a talk's frame was: the clicks of a hurried hand are not for it either, until that hand has rested a little)
            lm.poate = () => v.m_De > k_DeCitit;
            lm.clic = () =>
            {
                if (v.m_De > k_DeCitit) v.Deschide();
                else v.m_De = Mathf.Min(v.m_De, k_DeCitit - 0.3f);
            };
            return v;
        }

        /// <summary>It is on the screen: the cards under the mouse keep clear of it.</summary>
        public bool SeVede => m_Misiune != null && m_Grup.alpha > 0f;
        public RectTransform Rt => m_Rt;

        void Deschide()
        {
            string m = m_Misiune;
            m_Misiune = null;
            if (m != null) m_Ui.DeschideCartea(Noutati.Misiuni, null, m);
        }

        // nobody talks, nothing is open, the camp is not made, and no place's sheet lies where it would stand
        bool Liber
        {
            get
            {
                var nav = SatNavigare.Instanta;
                var sector = nav != null && nav.Curenta != null ? nav.Curenta.GetComponent<HartaSectorului>() : null;
                return !InterfataSat.FereastraDeschisa && !m_Ui.HudAscuns && !PanouEveniment.Deschis && !TaberaNoptii.Deschisa && !m_Ui.SePriveste
                       && !m_Ui.SeArataLocul && (nav == null || nav.Curenta != null && !nav.Trece) && !(sector != null && sector.FoaieDeschisa);
            }
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);   // (a scene's first frames are long)
            bool liber = Liber;
            m_Pana -= dt;
            if (m_Pana <= 0f || liber && !m_EraLiber)   // (at once when what was open closes: it is not shown again after its time)
            {
                m_Pana = 0.4f;
                Noutati.Cauta();
                // (read meanwhile in the book, or its step is over)
                if (m_Misiune != null && (!Noutati.E(Noutati.Misiunea(m_Misiune)) || Trecuta())) m_Misiune = null;
            }
            m_EraLiber = liber;
            Semnul(dt);
            if (m_Misiune == null)
            {
                m_Liniste = liber ? m_Liniste + dt : 0f;
                if (m_Liniste >= k_Liniste && m_Grup.alpha <= 0f && Noutati.Ia() is { } v) Scrie(v);
            }
            else
            {
                // (it was there when the click came, even if who heard it first has just opened something with it)
                bool peEcran = liber || m_Grup.blocksRaycasts;
                if (peEcran) m_De += dt;
                var m = Mouse.current;
                if (m_De > (peEcran ? k_DeCitit : k_Citita) && !m_Peste && m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame)) m_Misiune = null;
            }
            bool arata = m_Misiune != null && liber;
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, arata ? 1f : 0f, Time.unscaledDeltaTime / 0.22f);
            m_Grup.blocksRaycasts = arata;
            if (m_Grup.alpha <= 0f) return;
            // over the road's band while the group walks
            float jos = Calatoria.Activa && !Calatoria.Ajuns ? k_PesteBanda : k_Jos;
            // on the road the group's words come at the bottom left, up to 672: at their right, as far as the screen lets it
            float laturi = (((RectTransform)m_Rt.parent).rect.width - m_Rt.sizeDelta.x) / 2f;
            float x = jos == k_PesteBanda ? Mathf.Clamp(686f - laturi, 0f, Mathf.Max(0f, laturi - 14f)) : 0f;
            m_Rt.anchoredPosition = new Vector2(x, jos - 16f * (1f - m_Grup.alpha) * (1f - m_Grup.alpha));
            if (SatNavigare.Instanta == null) SubTitlu();
        }

        // the road seen from close by has the group on its lower half: until the next click it would stand over their legs.
        // There it comes in the sky, under the title
        void SubTitlu()
        {
            m_Rt.anchorMin = m_Rt.anchorMax = m_Rt.pivot = new Vector2(0.5f, 1f);
            m_Rt.anchoredPosition = new Vector2(0f, 16f * (1f - m_Grup.alpha) * (1f - m_Grup.alpha) - k_SubTitlu);
        }

        // the sign on the book's button: it comes a little larger, once
        void Semnul(float dt)
        {
            if (m_SemnButon == null) return;
            bool nou = Noutati.Este;
            if (m_SemnButon.gameObject.activeSelf != nou)
            {
                m_SemnButon.gameObject.SetActive(nou);
                m_Apare = nou ? 1f : 0f;
            }
            if (m_Apare <= 0f) return;
            m_Apare = Mathf.Max(0f, m_Apare - dt / 0.35f);
            m_SemnButon.localScale = Vector3.one * (1f + 0.7f * m_Apare * m_Apare);
        }

        // the step of now is another than the one it tells of (by its name: a step's words change on the way, with the rations)
        bool Trecuta()
        {
            var s = Misiunile.Incepute().LastOrDefault(x => m_Drumul ? x.misiune.principala : x.misiune.id == m_Misiune);
            return s == null || s.misiune.id != m_Misiune || s.Acum?.pas.id != m_PasulSpus;
        }

        void Scrie(Noutati.Veste v)
        {
            var mi = v.stare.misiune;
            m_Misiune = mi.id;
            m_PasulSpus = v.stare.Acum?.pas.id;
            m_Drumul = mi.principala;
            m_De = m_Liniste = 0f;   // (the next one waits its quiet moment after this one goes)
            m_Titlu.text = (v.noua && !v.stare.gata ? "Misiune nouă: " : "")   // (begun and ended before anybody could be told: the uncle's lesson)
                          + (mi.principala ? "Drumul spre Altaris" : mi.titlu);
            string facut = v.facute.Count > 0 ? v.facute[v.facute.Count - 1] : "", acum = v.stare.Acum?.text;
            m_Facut.text = facut;
            m_Pas.text = v.stare.gata ? "Misiune terminată." : acum != null ? $"{(v.pasNou ? "Pas nou" : "De făcut")}: {acum}" : "";
            Aseaza();
        }

        // the rows it has, one under the other; as wide as the longest, the letters smaller if that is too wide
        void Aseaza()
        {
            float loc = k_LatMax - 2f * k_Margine;
            float Lat(TextMeshProUGUI t, float litera, float incape)
            {
                t.fontSize = litera;
                float w = t.text == "" ? 0f : t.GetPreferredValues(t.text, 4000f, 60f).x + 2f;
                while (w > incape && t.fontSize > 15f)
                {
                    t.fontSize -= 0.5f;
                    w = t.GetPreferredValues(t.text, 4000f, 60f).x + 2f;
                }
                return w;
            }
            float wc = Lat(m_InCarte, 18f, loc), wt = Lat(m_Titlu, 21f, loc - 110f), wf = Lat(m_Facut, 19f, loc - k_Semn), wp = Lat(m_Pas, 19f, loc - wc - 12f);
            bool facut = m_Facut.text != "", pas = m_Pas.text != "";
            float y = k_Sus;
            void Rand(TextMeshProUGUI t, float x, float w, bool da)
            {
                t.gameObject.SetActive(da);
                if (!da) return;
                Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, k_Rand), new Vector2(x, -y));
            }
            Rand(m_Titlu, k_Margine, wt, true);
            // "(în carte)" after the last row
            if (!facut && !pas) Rand(m_InCarte, k_Margine + wt + 12f, wc, true);
            y += k_Rand;
            Rand(m_Facut, k_Margine + k_Semn, wf, facut);
            m_Bifa.gameObject.SetActive(facut);
            if (facut)
            {
                Ui.Pune(m_Bifa, Vector2.up, Vector2.up, new Vector2(24f, k_Rand), new Vector2(k_Margine - 2f, -y));
                if (!pas) Rand(m_InCarte, k_Margine + k_Semn + wf + 12f, wc, true);
                y += k_Rand;
            }
            Rand(m_Pas, k_Margine, wp, pas);
            if (pas)
            {
                Rand(m_InCarte, k_Margine + wp + 12f, wc, true);
                y += k_Rand;
            }
            float lat = Mathf.Max(wt + (!facut && !pas ? wc + 12f : 0f), facut ? k_Semn + wf + (pas ? 0f : wc + 12f) : 0f, pas ? wp + wc + 12f : 0f);
            Ui.Pune(m_Rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(Mathf.Clamp(lat + 2f * k_Margine, k_LatMin, k_LatMax), y + k_Sus), new Vector2(0f, k_Jos));
        }
    }
}
