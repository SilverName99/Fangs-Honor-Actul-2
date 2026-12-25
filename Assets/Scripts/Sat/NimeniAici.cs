using FangsHonor.Interfata;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// An empty room says so, on a strip of parchment under the place's name: that nobody is in at this hour, and where the
    /// one Vale is looking for is now, or when he comes (<see cref="CineEUnde.CameraGoala"/>). It follows the clock, and is
    /// not there while one talks or a window is open.
    /// </summary>
    public class NimeniAici : MonoBehaviour
    {
        InterfataSat m_Ui;
        RectTransform m_Loc;     // the plate with the place's name
        RectTransform m_Foaie;
        CanvasGroup m_Grup;
        TextMeshProUGUI m_Text;
        string m_Scrie;
        VedereSat m_Vedere;
        float m_Cand;

        /// <summary>The strip, while it is seen (null: it is not).</summary>
        public RectTransform Foaia => m_Grup.alpha > 0.5f ? m_Foaie : null;

        /// <summary>Under the plate named <paramref name="loc"/>.</summary>
        public static NimeniAici Creeaza(InterfataSat ui, RectTransform panza, RectTransform loc)
        {
            var f = Pergament.Foaie("Nimeni aici", panza, 3.4f);
            f.raycastTarget = false;
            var n = f.gameObject.AddComponent<NimeniAici>();
            n.m_Ui = ui;
            n.m_Loc = loc;
            n.m_Foaie = f.rectTransform;
            n.m_Grup = f.gameObject.AddComponent<CanvasGroup>();
            n.m_Grup.blocksRaycasts = false;
            n.m_Grup.alpha = 0f;
            Ui.Pune(n.m_Foaie, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(300f, 60f), Vector2.zero);
            n.m_Text = Pergament.Scrie(n.m_Foaie, ui.tema, "Text", "", 16.5f, Pergament.Maro, Pergament.Litera.Inclinata, 0f, 0f, 10f, 10f, TextAlignmentOptions.Top);
            n.m_Text.lineSpacing = -4f;
            return n;
        }

        void Update()
        {
            var nav = SatNavigare.Instanta;
            var v = nav != null ? nav.Curenta : null;
            if (Time.unscaledTime >= m_Cand || v != m_Vedere)
            {
                m_Cand = Time.unscaledTime + 0.5f;
                m_Vedere = v;
                Scrie(v != null ? CineEUnde.CameraGoala(v, CineEUnde.Acum) : null);
            }
            bool da = m_Scrie != null && v == m_Vedere && !m_Ui.HudAscuns && !InterfataSat.FereastraDeschisa && !PovesteaSat.Deschisa;
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, da ? 1f : 0f, Time.unscaledDeltaTime / 0.2f);
        }

        void Scrie(string s)
        {
            if (s == m_Scrie) return;
            m_Scrie = s;
            if (s == null) return;
            const float px = 24f, py = 13f;
            float lat = 360f;
            s = Pergament.Legat(s);
            m_Text.text = s;
            var m = m_Text.GetPreferredValues(s, lat, 200f);
            // as narrow as it goes in the same number of rows, so that the last one is not a lonely word
            for (float l = lat - 12f; l >= 190f && m_Text.GetPreferredValues(s, l, 200f).y < m.y + 2f; l -= 12f) lat = l;
            m = m_Text.GetPreferredValues(s, lat, 200f);
            float w = Mathf.Min(m.x, lat) + 4f;
            m_Text.rectTransform.sizeDelta = new Vector2(w, m.y + 4f);
            m_Text.rectTransform.anchoredPosition = new Vector2(px, -py);
            m_Foaie.sizeDelta = new Vector2(w + 2f * px, m.y + 2f * py);
            m_Foaie.anchoredPosition = new Vector2(m_Loc.anchoredPosition.x, m_Loc.anchoredPosition.y - m_Loc.rect.height - 6f);
        }
    }
}
