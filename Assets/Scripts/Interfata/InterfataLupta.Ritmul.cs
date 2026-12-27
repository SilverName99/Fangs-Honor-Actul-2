using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Two things of Act 1's fight. A small button at the left of the menu's, with the fight's pace on it (×1, ×2, ×4; the key V):
    /// each click takes the next one, and it is kept, as the sound is (<see cref="Joc.VitezaLuptei"/>; what goes faster:
    /// LuptaPeRunde.Ritmul.cs). Under the clock, a strip with what has just happened, in one row; the mouse on it shows the last
    /// ones, the newest first. Both go with the rest of the interface, during a blow and while one looks at the land.
    /// </summary>
    public partial class InterfataLupta
    {
        const int k_CateSeTin = 8;
        const float k_FasieMax = 740f, k_FasieH = 26f, k_FasieSus = 104f;
        const float k_FasieDr = 72f;   // how far right of the middle it may go: from there on stand the bars and the states of the foes behind

        TextMeshProUGUI m_VitezaText, m_FasieText;
        UnityEngine.UI.Image m_ButonViteza;
        RectTransform m_Fasie;
        CanvasGroup m_FasieGrup;
        bool m_PesteViteza, m_PesteFasie;
        int m_VitezaScrisa;
        readonly List<string> m_Intamplate = new List<string>();   // the oldest first

        void ConstruiesteRitmul()
        {
            m_ButonViteza = Ui.Imagine("Viteza luptei", m_Sus.transform, tema.sectiune);
            m_ButonViteza.type = UnityEngine.UI.Image.Type.Sliced;
            m_ButonViteza.pixelsPerUnitMultiplier = 3f;
            Ui.Pune(m_ButonViteza.rectTransform, Vector2.one, Vector2.one, new Vector2(64f, 60f), new Vector2(-260f, -25f));
            m_VitezaText = Ui.Text("Cat", m_ButonViteza.rectTransform, "", 25f, new Color(1f, 0.9f, 0.66f), TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font));   // (as the menu's bars beside it)
            Ui.Umple(m_VitezaText.rectTransform);
            m_VitezaText.textWrappingMode = TextWrappingModes.NoWrap;
            var lm = LaMouse.Pe(m_ButonViteza.gameObject);
            lm.intra = () => { m_PesteViteza = true; ScrieViteza(); };
            lm.iese = () => { m_PesteViteza = false; m_ButonViteza.color = Color.white; AscundeCarte(); };
            lm.clic = SchimbaViteza;
            ScrieViteza();

            var f = Ui.Imagine("Ce s-a intamplat", m_Sus.transform, tema.sectiune);
            f.type = UnityEngine.UI.Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 5.2f;   // its frame as thin as the states' squares
            m_Fasie = f.rectTransform;
            m_FasieGrup = f.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Fasie, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_FasieMax, k_FasieH), new Vector2(-40f, -k_FasieSus));
            m_FasieText = Ui.Text("Text", m_Fasie, "", 15.5f, Crem, TextAlignmentOptions.Center, FonturiActul1.Georgia(tema.font));
            Ui.Umple(m_FasieText.rectTransform, 12f, 1f);
            m_FasieText.textWrappingMode = TextWrappingModes.NoWrap;
            m_FasieText.overflowMode = TextOverflowModes.Ellipsis;   // (the whole of it is on the card)
            var fm = LaMouse.Pe(f.gameObject);
            fm.intra = () => { m_PesteFasie = true; ArataIntamplate(); };
            fm.iese = () => { m_PesteFasie = false; AscundeCarte(); };
            m_Fasie.gameObject.SetActive(false);   // nothing has happened yet
        }

        // ---------------------------------------------------------------- the pace

        /// <summary>How many times faster the fight goes, chosen by the player.</summary>
        public int Viteza => Joc.VitezaLuptei;

        /// <summary>A board or the book is open over the fight: it waits, at the game's own pace.</summary>
        public bool SeCiteste => PanouMic.Deschis != null || GrupulDeschis;

        void SchimbaViteza()
        {
            Joc.VitezaLuptei = Joc.Viteze[(Array.IndexOf(Joc.Viteze, Joc.VitezaLuptei) + 1) % Joc.Viteze.Length];
            ScrieViteza();
        }

        void ScrieViteza()
        {
            m_VitezaScrisa = Joc.VitezaLuptei;
            m_VitezaText.text = "×" + m_VitezaScrisa;
            m_ButonViteza.color = m_PesteViteza ? new Color(1f, 0.92f, 0.75f) : Color.white;
            if (m_PesteViteza && !m_Intunecat && !m_Ascuns)
                ArataCarte($"Viteza luptei: ×{m_VitezaScrisa} (V)", "Cât de repede trec loviturile și turele inamicilor. Cât alegi tu, timpul merge ca de obicei.", m_ButonViteza.rectTransform, 0f);
        }

        // ---------------------------------------------------------------- what has just happened

        /// <summary>What has just happened, in a few words, for the strip under the clock.</summary>
        public void SaIntamplat(string text)
        {
            if (!m_Gata || string.IsNullOrEmpty(text)) return;
            m_Intamplate.Add(text);
            if (m_Intamplate.Count > k_CateSeTin) m_Intamplate.RemoveAt(0);
            m_Fasie.gameObject.SetActive(true);
            m_FasieText.text = text;
            float lat = Mathf.Min(k_FasieMax, m_FasieText.GetPreferredValues(text).x + 36f);
            m_Fasie.sizeDelta = new Vector2(lat, k_FasieH);
            m_Fasie.anchoredPosition = new Vector2(Mathf.Min(-40f, k_FasieDr - lat * 0.5f), -k_FasieSus);   // under the clock's middle; a long one leans over our side, where the sky is free
            if (m_PesteFasie) ArataIntamplate();
        }

        /// <summary>The card of a foe on the low line comes down to where the strip is: it stands at the right of its end.</summary>
        void LangaFasie(Vector2 c, float h)
        {
            if (!m_Fasie.gameObject.activeSelf || c.y + h <= m_Canvas.rect.yMax - k_FasieSus - k_FasieH - 4f) return;
            float dupa = m_Fasie.anchoredPosition.x + (m_Fasie.sizeDelta.x + m_CarteL.sizeDelta.x) * 0.5f + 8f;
            if (c.x < dupa) m_CarteL.anchoredPosition = new Vector2(dupa, c.y);
        }

        // the card of one of ours on the high line has nowhere else to be: the strip goes out meanwhile (its words stood cut on both sides of it)
        void FasiaSubCarte()
        {
            if (!m_Fasie.gameObject.activeSelf) return;
            bool sub = false;
            if (m_CarteL.gameObject.activeSelf)
            {
                Vector2 c = m_CarteL.anchoredPosition, f = m_Fasie.anchoredPosition;
                float sus = m_Canvas.rect.yMax + f.y;
                sub = Mathf.Abs(c.x - f.x) < (m_CarteL.sizeDelta.x + m_Fasie.sizeDelta.x) * 0.5f && c.y < sus && c.y + m_CarteL.sizeDelta.y > sus - k_FasieH;
            }
            m_FasieGrup.alpha = sub ? 0f : 1f;
        }

        void ArataIntamplate()
        {
            if (m_Intunecat || m_Ascuns || m_Intamplate.Count == 0) return;
            ArataCarte("Ce s-a întâmplat", string.Join("\n", m_Intamplate.AsEnumerable().Reverse().Select((s, i) => i == 0 ? s : $"<color={k_Gri}>{s}</color>")), m_Fasie, 0f, 640f);
        }
    }
}
