using System;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The step of now of the mission the player follows, on a scrap of parchment under the group's faces, in the book's
    /// handwriting ("▸ Vorbesc cu Fratele Elian despre vis." and, smaller, where he is at this hour). It is there only if he
    /// asked for it in the book, by the rhomb before the mission's name, and goes when the mission is over (decided by the
    /// author, 27 December 2026). A click opens the book at it. The words are the book's own (<see cref="Misiunile.Urmarita"/>).
    /// </summary>
    public class NotaPasului : MonoBehaviour
    {
        const float k_Latime = 290f, k_X = 26f, k_Indent = 25f;

        static Sprite s_Foaie;

        TextMeshProUGUI m_Text, m_Unde;
        RectTransform m_Rt;
        string m_Scris;
        float m_Nou;

        public RectTransform Rt => m_Rt;

        public static NotaPasului Creeaza(RectTransform parinte, Vector2 poz, Action clic)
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
            lm.clic += () => clic?.Invoke();
            im.gameObject.SetActive(false);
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

        /// <summary>Looked at in every frame (InterfataSat.Update): whether it is on the screen, and what it says.
        /// <paramref name="loc"/>: there is room for it (not on Aldenor's map, over a painted name).</summary>
        public void Vezi(bool loc)
        {
            var p = loc ? Misiunile.Urmarita?.Acum : null;
            if (gameObject.activeSelf != (p != null))
            {
                gameObject.SetActive(p != null);
                m_Nou = 0f;
                m_Rt.localRotation = Quaternion.identity;
                m_Scris = null;
            }
            if (p == null) return;
            string scris = p.text + "|" + p.unde;
            if (scris == m_Scris) return;
            if (m_Scris != null && !m_Scris.StartsWith(p.text + "|")) m_Nou = 1.2f;   // another step: the note stirs a little
            m_Scris = scris;
            Aseaza(p.text, p.unde);
        }

        void Aseaza(string pas, string unde)
        {
            // the second row of the step, and the grey one under it, start under its words, not under the arrow
            const float lat = k_Latime - 2f * k_X;
            m_Text.text = $"▸<indent={k_Indent}px>{Randuri(m_Text, pas, lat - k_Indent)}</indent>";
            m_Unde.text = Randuri(m_Unde, unde, lat - k_Indent);
            float h = m_Text.GetPreferredValues(m_Text.text, lat, 400f).y;
            float u = string.IsNullOrEmpty(unde) ? 0f : m_Unde.GetPreferredValues(m_Unde.text, lat - k_Indent, 400f).y;
            Ui.Pune(m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, h + 2f), new Vector2(k_X, -15f));
            Ui.Pune(m_Unde.rectTransform, Vector2.up, Vector2.up, new Vector2(lat - k_Indent, u + 2f), new Vector2(k_X + k_Indent, -15f - h));
            m_Rt.sizeDelta = new Vector2(k_Latime, 15f + h + u + 16f);
        }

        /// <summary>The words in rows as a hand would break them: as few as there can be, and among those the ones where no small word is
        /// left at the end of a row („la”, „cu”, „o”), no number is parted from what follows it, no name of two words is cut in two
        /// („Bătrâna / Morwen”) and no short word stands alone at the bottom.</summary>
        static string Randuri(TextMeshProUGUI t, string s, float lat)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var c = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (c.Length < 3 || s.IndexOf('<') >= 0 || s.IndexOf('\n') >= 0) return Ui.Legat(s);
            float Lat(string x) => t.GetPreferredValues(x, 10000f, 100f).x;
            var w = Array.ConvertAll(c, Lat);
            float gol = Lat("a a") - 2f * Lat("a");
            // from the end: the best way to break what is left, from each word on
            var cost = new float[c.Length + 1];
            var pana = new int[c.Length];
            for (int i = c.Length - 1; i >= 0; i--)
            {
                cost[i] = float.MaxValue;
                float r = 0f;
                for (int j = i; j < c.Length; j++)
                {
                    r += w[j] + (j > i ? gol : 0f);
                    if (r > lat - 1f && j > i) break;
                    bool ultimul = j == c.Length - 1;
                    float q = 10f + cost[j + 1] + (ultimul ? (i == j && i > 0 && c[j].Length < 9 ? 1f : 0f) : (1f - r / lat) * (1f - r / lat) + (Tine(c[j], c[j + 1]) ? 2f : 0f));
                    if (q < cost[i]) (cost[i], pana[i]) = (q, j + 1);
                }
            }
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < c.Length; i = pana[i]) sb.Append(i > 0 ? "\n" : "").Append(string.Join("\u00A0", c, i, pana[i] - i));
            return sb.ToString();
        }

        const string k_Legate = " până spre după între lângă fără peste ";   // these hold on to the next word too

        // the two words want to stay on one row
        static bool Tine(string a, string b)
        {
            char u = a[a.Length - 1];
            return a.Length <= 3 && char.IsLetter(u) || k_Legate.Contains($" {a} ") || char.IsDigit(u) || char.IsUpper(a[0]) && char.IsUpper(b[0]) && char.IsLetter(u);
        }

        void Update()
        {
            if (m_Nou <= 0f) return;
            m_Nou = Mathf.Max(0f, m_Nou - Time.unscaledDeltaTime);
            m_Rt.localRotation = Quaternion.Euler(0f, 0f, 2.2f * m_Nou * Mathf.Sin(m_Nou * 14f));
        }
    }
}
