using System;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The step of now (the main mission's, or a side one's, picked in the book or just begun), on a scrap of parchment pinned under the coins, in the book's handwriting
    /// ("▸ Vorbesc cu Fratele Elian despre vis." and, smaller, where he is at this hour). A click opens the book at the
    /// missions. The words are the book's own (<see cref="Misiunile.Prinsa"/>).
    /// </summary>
    public class NotaPasului : MonoBehaviour
    {
        const float k_Latime = 290f, k_X = 26f;

        static Sprite s_Foaie;

        TextMeshProUGUI m_Text, m_Unde;
        RectTransform m_Rt;
        string m_Scris;
        float m_Pana, m_Nou;

        public RectTransform Rt => m_Rt;

        public static NotaPasului Creeaza(RectTransform parinte, Vector2 poz, Action clic, Action<string, string> fisa)
        {
            var im = Ui.Imagine("Pasul de acum", parinte, Foaie());
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 2.6f;   // the sheet's corners with their nails, small
            im.color = new Color(1f, 0.97f, 0.9f);
            var n = im.gameObject.AddComponent<NotaPasului>();
            n.m_Rt = im.rectTransform;
            Ui.Pune(n.m_Rt, Vector2.up, Vector2.up, new Vector2(k_Latime, 100f), poz);
            n.m_Text = Ui.Text("Text", n.m_Rt, "", 28f, FonturiActul1.Maro, TextAlignmentOptions.TopLeft, FonturiActul1.Caveat);
            n.m_Text.fontStyle = FontStyles.Bold;
            n.m_Text.lineSpacing = -18f;
            n.m_Unde = Ui.Text("Unde", n.m_Rt, "", 24f, new Color(58f / 255f, 28f / 255f, 10f / 255f), TextAlignmentOptions.TopLeft, FonturiActul1.Caveat);
            n.m_Unde.fontStyle = FontStyles.Bold;   // the thin strokes were lost on the bright sheet
            n.m_Unde.lineSpacing = -18f;
            var lm = LaMouse.Buton(im.gameObject, 1.03f);
            lm.intra += () => fisa?.Invoke(Misiunile.Prinsa?.misiune.titlu ?? "Misiuni", "<i>Un clic: cartea, la Misiuni.</i>");
            lm.iese += () => fisa?.Invoke(null, null);
            lm.clic += () => clic?.Invoke();
            n.Scrie();
            return n;
        }

        // Act 1's sheet of the inventory, cut so that its corners keep their shape at any size
        static Sprite Foaie()
        {
            if (s_Foaie != null) return s_Foaie;
            var p = FonturiActul1.Piesa("ui_inventar_foaie");
            if (p == null) return null;
            return s_Foaie = Sprite.Create(p.texture, p.rect, new Vector2(0.5f, 0.5f), p.pixelsPerUnit, 0, SpriteMeshType.FullRect, new Vector4(62f, 62f, 62f, 62f));
        }

        // the last two words stay together: no word alone on the last line
        static string Legat(string s)
        {
            int i = string.IsNullOrEmpty(s) ? -1 : s.LastIndexOf(' ');
            return i < 0 ? s ?? "" : s.Substring(0, i) + "\u00A0" + s.Substring(i + 1);
        }

        void Scrie()
        {
            var p = Misiunile.Prinsa?.Acum;
            if (p == null) return;
            string scris = p.text + "|" + p.unde;
            if (scris == m_Scris) return;
            if (m_Scris != null && !m_Scris.StartsWith(p.text + "|")) m_Nou = 1.2f;   // another step: the note stirs a little
            m_Scris = scris;
            m_Text.text = "▸ " + Legat(p.text);
            m_Unde.text = Legat(p.unde);
            const float lat = k_Latime - 2f * k_X;
            float h = m_Text.GetPreferredValues(m_Text.text, lat, 400f).y, u = string.IsNullOrEmpty(p.unde) ? 0f : m_Unde.GetPreferredValues(m_Unde.text, lat, 400f).y;
            Ui.Pune(m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, h + 2f), new Vector2(k_X, -15f));
            Ui.Pune(m_Unde.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, u + 2f), new Vector2(k_X, -15f - h));
            m_Rt.sizeDelta = new Vector2(k_Latime, 15f + h + u + 16f);
        }

        void Update()
        {
            m_Pana -= Time.unscaledDeltaTime;
            if (m_Pana <= 0f)
            {
                m_Pana = 0.4f;
                Scrie();
            }
            if (m_Nou <= 0f) return;
            m_Nou = Mathf.Max(0f, m_Nou - Time.unscaledDeltaTime);
            m_Rt.localRotation = Quaternion.Euler(0f, 0f, 2.2f * m_Nou * Mathf.Sin(m_Nou * 14f));
        }
    }
}
