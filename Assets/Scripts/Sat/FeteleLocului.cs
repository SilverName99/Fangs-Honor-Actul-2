using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Whoever is in the place under the mouse: only their faces, round, in a row over it, with no words (decided by the
    /// author, 27 December 2026, instead of the card with the way, the hours and the prices). They keep off the interface and
    /// off the signs of the missions. With nobody there, the place only glows.
    /// </summary>
    public class FeteleLocului : MonoBehaviour
    {
        const float k_Fata = 66f, k_Pas = 84f, k_Gol = 14f;   // a face, from one to the next, over the place; in the picture's pixels
        const int k_PeRand = 7;

        InterfataSat m_Ui;
        RectTransform m_Panza, m_Strat, m_Fete;
        CanvasGroup m_Grup;
        TintaSat m_Tinta;
        string m_Cine = "";      // whose faces those are
        int m_Minut;
        readonly Vector3[] m_Colturi = new Vector3[4];

        public static FeteleLocului Creeaza(InterfataSat ui, RectTransform panza)
        {
            var strat = Ui.Nou("Fetele locului", panza);
            strat.SetSiblingIndex(0);   // under the interface
            Ui.Pune(strat, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(1920f, 1080f), Vector2.zero);
            var f = strat.gameObject.AddComponent<FeteleLocului>();
            f.m_Ui = ui;
            f.m_Panza = panza;
            f.m_Strat = strat;
            f.m_Grup = strat.gameObject.AddComponent<CanvasGroup>();
            f.m_Grup.alpha = 0f;
            f.m_Grup.blocksRaycasts = f.m_Grup.interactable = false;
            return f;
        }

        /// <summary>They stand over this place now.</summary>
        public bool Pe(TintaSat t) => t != null && m_Tinta == t && m_Cine != "";

        /// <summary>The place under the mouse (null: none).</summary>
        public void Arata(TintaSat t)
        {
            m_Tinta = t;
            if (t != null) Reface();
        }

        static int Minutul => Mathf.FloorToInt(CineEUnde.Acum * 60f + 0.5f);

        // on the sector's map, where the group stands: the group (Vale alone is there already, on its marker); in a village, whoever
        // one can speak with there; on the kingdom's map nobody
        static List<(string cine, string nume, Sprite fata)> Cine(TintaSat t)
        {
            var nav = SatNavigare.Instanta;
            var harta = nav != null && nav.Curenta != null ? nav.Curenta.GetComponent<HartaSectorului>() : null;
            if (harta != null)
                return harta.GrupulLa(t) && Lupta.Grupul.Membri.Count > 1 ? Lupta.Grupul.Membri.Where(m => m.fisa != null).Select(m => (m.fisa.nume, m.fisa.nume, m.fisa.fata)).ToList()
                                         : new List<(string, string, Sprite)>();
            if (InterfataSat.Asezarea(nav != null ? nav.Curenta : null) == null || string.IsNullOrEmpty(t.vedere) || CineEUnde.EInapoi(t) || t.blocat?.Invoke() != null) return new List<(string, string, Sprite)>();
            return CineEUnde.Acolo(t, CineEUnde.Acum).Select(o => (o.cine, o.nume, (Sprite)null)).ToList();
        }

        void Reface()
        {
            m_Minut = Minutul;
            var cine = Cine(m_Tinta);
            if (m_Fete != null)
            {
                m_Fete.gameObject.SetActive(false);   // (it goes only at the end of the frame)
                Destroy(m_Fete.gameObject);
                m_Fete = null;
            }
            m_Cine = string.Join(",", cine.Select(c => c.cine));
            if (cine.Count == 0) return;
            int randuri = (cine.Count + k_PeRand - 1) / k_PeRand;
            var marime = new Vector2(Mathf.Min(cine.Count, k_PeRand) * k_Pas, randuri * k_Pas);
            m_Fete = Ui.Nou("Randul", m_Strat);
            for (int i = 0; i < cine.Count; i++)
            {
                int r = i / k_PeRand, peRand = Mathf.Min(k_PeRand, cine.Count - r * k_PeRand);
                var f = FataOm.Creeaza(m_Fete, m_Ui.tema, cine[i].cine, cine[i].nume, k_Fata, false, null, cine[i].fata);
                Ui.Pune(f, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(k_Fata, k_Fata), new Vector2((i % k_PeRand - (peRand - 1) / 2f) * k_Pas, -(r + 0.5f) * k_Pas));
            }
            SemneMisiuni.PesteImagine(m_Strat, m_Panza, SatNavigare.Instanta.cam);
            var b = m_Tinta.Margini;
            float sus = Mathf.Max(0f, (5.4f - b.max.y) * 100f);
            var ocupate = Ocupate();
            ocupate.Add(Rect.MinMaxRect((b.min.x + 9.6f) * 100f, sus, (b.max.x + 9.6f) * 100f, (5.4f - b.min.y) * 100f));   // (nor on the place itself: the forest's path, under six faces)
            var loc = PrivireAnsamblu.Liber(new Vector2((b.center.x + 9.6f) * 100f, sus - marime.y - k_Gol), marime, ocupate);
            Ui.Pune(m_Fete, Vector2.up, new Vector2(0.5f, 1f), marime, new Vector2(loc.center.x, -loc.yMin));
        }

        List<Rect> Ocupate()
        {
            var l = new List<Rect>();
            void Ocupa(RectTransform r)
            {
                if (r == null || !r.gameObject.activeInHierarchy) return;
                r.GetWorldCorners(m_Colturi);
                Vector2 a = m_Strat.InverseTransformPoint(m_Colturi[1]), b = m_Strat.InverseTransformPoint(m_Colturi[3]);
                l.Add(Rect.MinMaxRect(a.x, -a.y, b.x, -b.y));
            }
            foreach (var p in m_Ui.Piesele()) Ocupa(p);
            if (m_Panza.Find("Semnele misiunilor") is { } semne) foreach (Transform x in semne) Ocupa((RectTransform)x);
            if (m_Panza.Find("Harta sectorului") is { } h) foreach (Transform x in h) if (x.name.StartsWith("Nume ")) Ocupa((RectTransform)x);
            return l;
        }

        void LateUpdate()
        {
            bool arata = m_Tinta != null && m_Fete != null && m_Tinta.isActiveAndEnabled;
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, arata ? 1f : 0f, Time.unscaledDeltaTime / 0.14f);
            if (m_Tinta != null && m_Minut != Minutul) Reface();
            if (m_Grup.alpha > 0f && SatNavigare.Instanta != null) SemneMisiuni.PesteImagine(m_Strat, m_Panza, SatNavigare.Instanta.cam);
        }
    }
}
