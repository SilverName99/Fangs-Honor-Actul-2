using FangsHonor.Interfata;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The name at the top while the group is on the road (accepted by the author, 23 December 2026; the study's Î11):
    /// where to, on the band every place's name has, and under it, on a small tab of parchment, which day of the way it is
    /// and through what land ("ziua 1 din 3 · lanuri"); at the camp, what kind of place it is. The band keeps clear of the
    /// weather's sign and of six faces, however long the name: a long one is written smaller.
    /// </summary>
    public class TitluDrum : MonoBehaviour
    {
        const float k_LatMax = 410f, k_Inalt = 30f;

        RectTransform m_Fila;
        TextMeshProUGUI m_Rand, m_Nume;
        float m_LiteraNume;
        string m_Scris, m_RandScris;
        Vector2 m_NumeStanga, m_NumeDreapta;   // where the name lies on the band, for every other name

        /// <summary>Shows a name and its line (null = no line).</summary>
        public static void Arata(InterfataSat ui, string nume, string rand)
        {
            var placa = ui != null ? ui.PlacaLocului : null;
            if (placa == null) return;
            var t = placa.GetComponent<TitluDrum>();
            if (t == null)
            {
                t = placa.gameObject.AddComponent<TitluDrum>();
                t.Construieste(ui.tema);
            }
            t.Scrie(ui, nume, rand);
        }

        /// <summary>The name is a place's again (InterfataSat.Vedere writes it): no tab under it.</summary>
        public static void Ascunde(InterfataSat ui)
        {
            var t = ui != null && ui.PlacaLocului != null ? ui.PlacaLocului.GetComponent<TitluDrum>() : null;
            if (t == null) return;
            t.m_Fila.gameObject.SetActive(false);
            t.m_Scris = t.m_RandScris = null;
            t.CaLaInceput();
        }

        void CaLaInceput()
        {
            m_Nume.enableAutoSizing = false;
            m_Nume.fontSize = m_LiteraNume;
            m_Nume.rectTransform.offsetMin = m_NumeStanga;
            m_Nume.rectTransform.offsetMax = m_NumeDreapta;
        }

        void Construieste(TemaInterfata tema)
        {
            var placa = (RectTransform)transform;
            m_Nume = placa.Find("Nume").GetComponent<TextMeshProUGUI>();
            m_LiteraNume = m_Nume.fontSize;
            m_NumeStanga = m_Nume.rectTransform.offsetMin;
            m_NumeDreapta = m_Nume.rectTransform.offsetMax;
            var f = Pergament.Placuta("Fila drumului", placa, k_Inalt);
            f.raycastTarget = false;
            m_Fila = f.rectTransform;
            m_Fila.SetAsFirstSibling();   // it hangs from under the band
            m_Rand = Ui.Cerneala(Ui.Text("Text", m_Fila, "", 17f, Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(tema.font)));
            m_Rand.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(m_Rand.rectTransform);
        }

        void Scrie(InterfataSat ui, string nume, string rand)
        {
            if (nume != m_Scris)
            {
                m_Scris = nume;
                CaLaInceput();
                ui.Titlu(nume, false);
                var placa = (RectTransform)transform;
                if (placa.sizeDelta.x > k_LatMax)
                {
                    placa.sizeDelta = new Vector2(k_LatMax, placa.sizeDelta.y);
                    m_Nume.rectTransform.offsetMin = new Vector2(80f, m_NumeStanga.y);   // clear of the band's points
                    m_Nume.rectTransform.offsetMax = new Vector2(-80f, m_NumeDreapta.y);
                    m_Nume.fontSizeMax = m_Nume.fontSize;
                    m_Nume.fontSizeMin = 16f;
                    m_Nume.enableAutoSizing = true;
                }
            }
            if (rand == m_RandScris) return;
            m_RandScris = rand;
            m_Fila.gameObject.SetActive(!string.IsNullOrEmpty(rand));
            m_Rand.text = rand ?? "";
            if (string.IsNullOrEmpty(rand)) return;
            Ui.Pune(m_Fila, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(m_Rand.GetPreferredValues(rand, 1000f, 40f).x + 56f, k_Inalt), new Vector2(0f, 5f));
        }
    }
}
