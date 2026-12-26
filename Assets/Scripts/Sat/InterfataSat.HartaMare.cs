using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Aldenor's map has its names painted on it, and four of them lie where the interface stands on every other view: ALDENOR
    /// and Caldrath's towers under the dial, CALDRATH half under the convoy's days, SYLVARETH under the pinned note. There the
    /// convoy's days go a little lower, the dial under them, a little smaller, over bare mountains, and the note waits for the
    /// next view, where everything comes back to its place.
    /// </summary>
    public partial class InterfataSat
    {
        const float k_ConvoiMaiJos = 56f;                                       // under CALDRATH
        const float k_CeasPeHarta = 0.85f;                                      // its letters stay over 14 px
        static readonly Vector2 k_ColtPeHarta = new Vector2(-124f, -250f);      // the hour's plate's right edge (left of the orcs' camp), the dial's top

        RectTransform m_CeasSus, m_ConvoiSus;
        Vector2 m_CeasAcasa, m_ConvoiAcasa;

        void LasaNumeleHartii()
        {
            if (m_Semne == null) return;
            if (m_CeasSus == null)
            {
                var ceas = m_Semne.GetComponentInChildren<CeasZiNoapte>(true);
                var convoi = m_Semne.GetComponentInChildren<PlacaConvoiului>(true);
                if (ceas == null || convoi == null) return;
                m_CeasSus = (RectTransform)ceas.transform;
                m_CeasAcasa = m_CeasSus.anchoredPosition;
                m_ConvoiSus = (RectTransform)convoi.transform;
                m_ConvoiAcasa = m_ConvoiSus.anchoredPosition;
            }
            m_ConvoiSus.anchoredPosition = m_ConvoiAcasa - new Vector2(0f, m_HartaMare ? k_ConvoiMaiJos : 0f);
            // (the plate is wider than the dial, which is what is moved)
            float peste = m_Semne.Ora != null ? Mathf.Max(0f, m_Semne.Ora.rect.width - m_CeasSus.rect.width) / 2f : 0f;
            m_CeasSus.localScale = Vector3.one * (m_HartaMare ? k_CeasPeHarta : 1f);
            m_CeasSus.anchoredPosition = m_HartaMare ? k_ColtPeHarta - new Vector2(peste * k_CeasPeHarta, 0f) : m_CeasAcasa;
            // the weather is the place's, not the kingdom's (its sign beside the dial; on the hour's plate it goes with it)
            if (m_Semne.transform.Find("Vremea") is RectTransform vremea) vremea.gameObject.SetActive(!m_HartaMare);
            if (m_Nota != null)
            {
                // (hidden, not off: a sector's card keeps its place under it)
                var g = m_Nota.GetComponent<CanvasGroup>();
                if (g == null) g = m_Nota.gameObject.AddComponent<CanvasGroup>();
                g.alpha = m_HartaMare ? 0f : 1f;
                g.blocksRaycasts = !m_HartaMare;
            }
        }
    }
}
