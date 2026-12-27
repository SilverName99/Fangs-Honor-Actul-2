using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What Vale has in hand while a choice on the screen costs coins or hours (in a talk the rest of the interface hides): a
    /// small parchment plate on the frame's upper right edge, with the coins, the hour, or both. After the choice it stays a
    /// moment, with what was paid beside the coins, while the hours run on it.
    /// </summary>
    public partial class DialogSat
    {
        const float k_PlacutaInalta = 66f, k_CatTine = 2.6f;   // (seconds after the last change)

        RectTransform m_Placuta;
        CanvasGroup m_PlacutaG;
        Image m_IconBani, m_IconOra, m_LinieBani;
        TextMeshProUGUI m_BaniText, m_OraText;
        bool m_CostaBani, m_CostaOre;   // some choice on the screen does
        bool m_CuBani, m_CuOra;         // what the plate shows
        int m_Bani, m_Platit;
        (int bani, int platit, int minut) m_Scris;
        float m_PlacutaPana;

        /// <summary>The coins a choice takes, with the lines it leads to.</summary>
        int Bani(PovesteaSat.Alegere a)
        {
            var r = m_P.RamuraCu(a.spre);
            float n = CineEUnde.Numar(a.efecte, "monede") + (r != null ? r.replici.Sum(x => CineEUnde.Numar(x.efecte, "monede")) : 0f);
            return Mathf.RoundToInt(Mathf.Max(0f, -n));
        }

        /// <summary>"până la 14:15": when a choice that takes hours is over (empty: it takes none).</summary>
        string PanaCand(PovesteaSat.Alegere a)
        {
            float acum = CineEUnde.Acum, ore = CineEUnde.Dureaza(a.efecte, a.spre, acum);
            return ore > 0f ? CineEUnde.PanaLa(acum, ore) : "";
        }

        // of the choices just listed: whether they cost something
        void Costurile()
        {
            if (InTrecut)
            {
                // (what he has now is not what he had then)
                m_CostaBani = m_CostaOre = false;
                if (m_PlacutaG != null) m_PlacutaG.alpha = 0f;
                return;
            }
            m_CostaBani = m_Alegeri.Any(a => Bani(a) > 0);
            m_CostaOre = m_Alegeri.Any(a => CineEUnde.Dureaza(a.efecte, a.spre, CineEUnde.Acum) > 0f);
            if (!m_CostaBani && !m_CostaOre) return;
            m_CuBani = m_CostaBani;
            m_CuOra = m_CostaOre;
            m_Bani = Grupul.Monede;
            m_Platit = 0;
            m_PlacutaPana = 0f;
            if (m_BaniText != null) m_BaniText.text = "";   // (written again, with what is shown now)
        }

        void TinePlacuta()
        {
            bool costa = m_CostaBani || m_CostaOre;
            if (m_Placuta == null)
            {
                if (!costa) return;
                FaPlacuta();
            }
            var mz = TimpSat.Momentul;
            // what changes while it is in sight keeps it there a moment longer
            bool seVede = m_PlacutaG.alpha > 0f;
            if (Grupul.Monede != m_Bani)
            {
                m_Platit = Grupul.Monede - m_Bani;
                m_Bani = Grupul.Monede;
                if (seVede && m_CuBani) m_PlacutaPana = Time.unscaledTime + k_CatTine;
            }
            if (seVede && m_CuOra && mz != null && mz.OraSeMisca) m_PlacutaPana = Time.unscaledTime + k_CatTine;
            m_PlacutaG.alpha = Mathf.MoveTowards(m_PlacutaG.alpha, costa || Time.unscaledTime < m_PlacutaPana ? 1f : 0f, Time.unscaledDeltaTime * 5f);
            if (m_PlacutaG.alpha <= 0f) return;
            var acum = (m_Bani, m_Platit, mz != null ? Mathf.RoundToInt(mz.OraTotala * 60f) : 0);
            if (m_BaniText.text != "" && acum == m_Scris) return;
            m_Scris = acum;
            m_BaniText.text = $"{m_Bani}" + (m_Platit == 0 ? "" : $" {Pergament.In(m_Platit < 0 ? Pergament.Rosu : Pergament.Verde, $"<size=80%>{(m_Platit < 0 ? "−" : "+")}{Mathf.Abs(m_Platit)}</size>")}");
            m_OraText.text = CineEUnde.Ceas(mz != null ? mz.OraTotala : 0f);
            LungestePlacuta();
        }

        void FaPlacuta()
        {
            var p = Pergament.Placuta("Placuta", m_Caseta, k_PlacutaInalta);
            p.raycastTarget = false;
            m_Placuta = p.rectTransform;
            m_PlacutaG = p.gameObject.AddComponent<CanvasGroup>();
            m_PlacutaG.alpha = 0f;
            m_IconBani = Ui.Imagine("Monede", m_Placuta, m_Tema.iconMonede);
            m_IconBani.preserveAspect = true;
            m_BaniText = Cifre("Bani");
            m_LinieBani = Pergament.Linie(m_Placuta, 0f, 0f, 2f, 30f);
            m_IconOra = Ui.Imagine("Clepsidra", m_Placuta, m_Tema.actiuneAsteapta);
            m_IconOra.preserveAspect = true;
            m_OraText = Cifre("Ora");
        }

        TextMeshProUGUI Cifre(string nume)
        {
            var t = Ui.Cerneala(Ui.Text(nume, m_Placuta, "", 27f, Pergament.Maro, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(m_Tema.font)), 0.06f);
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        // as long as what is on it, its right end where the frame's corner begins
        void LungestePlacuta()
        {
            const float capat = 50f, gol = 9f;
            float x = capat;
            void Bucata(Image icon, TextMeshProUGUI t, float lat, bool da)
            {
                icon.gameObject.SetActive(da);
                t.gameObject.SetActive(da);
                if (!da) return;
                Ui.Pune(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lat, 38f), new Vector2(x, 0f));
                x += lat + gol;
                float w = t.GetPreferredValues(t.text).x + 2f;
                Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, 40f), new Vector2(x, 0f));
                x += w;
            }
            Bucata(m_IconBani, m_BaniText, 40f, m_CuBani);
            m_LinieBani.gameObject.SetActive(m_CuBani && m_CuOra);
            if (m_CuBani && m_CuOra)
            {
                x += 16f;
                Ui.Pune(m_LinieBani.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(2f, 30f), new Vector2(x, 0f));
                x += 14f;
            }
            Bucata(m_IconOra, m_OraText, 28f, m_CuOra);
            Ui.Pune(m_Placuta, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(x + capat, k_PlacutaInalta), new Vector2(-44f, 0f));
        }
    }
}
