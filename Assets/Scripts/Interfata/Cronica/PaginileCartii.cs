using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The book's words shared out over its pages, and each page as it is drawn. As in Act 1 (its prolog.js), the text flows by
    /// itself from page to page; a part begins on a new page, unless the one before it has ended in the first third of its last
    /// page. The first leaf has the title and the contents; each chapter has its title leaf, at the left; the last leaf is the
    /// map of Aldenor, on both pages. Even pages are at the left.
    /// </summary>
    public class PaginileCartii
    {
        public enum Fel { Titlu, Cuprins, Capitol, Text, Nescris, Sfarsit, Harta }

        /// <summary>A stretch of a page: the head of a part, or rows of its text.</summary>
        class Bucata
        {
            public int parte;
            public bool antet;
            public string text;
            public float sus;
        }

        public class Pagina
        {
            public Fel fel;
            public int capitol = -1;
            /// <summary>The parts there is something of on it.</summary>
            public readonly List<int> parti = new List<int>();
            internal readonly List<object> bucati = new List<object>();
        }

        public readonly List<Pagina> pagini = new List<Pagina>();

        /// <summary>Where each chapter begins (its title leaf) and each of its parts: pages.</summary>
        public readonly List<int> capitole = new List<int>();
        public readonly List<List<int>> parti = new List<List<int>>();

        public int Foi => pagini.Count / 2;

        // the room of the words on a page, in the book's units (the frame of the open book: 1600 × 1000, from its middle)
        const float k_Latime = 580f, k_Sus = 398f, k_Inaltime = 772f, k_LaCotor = 52f;
        const float k_AlineatEm = 1.5f;
        const string k_Alineat = "<space=1.5em>";   // a paragraph's first row begins a little inwards
        const float k_Litera = 25f, k_Rand = 1.56f, k_Antet = 158f, k_AntetSubText = 30f;

        static readonly Color k_Cerneala = new Color(34f / 255f, 23f / 255f, 14f / 255f), k_Aur = new Color(0x8f / 255f, 0x68 / 255f, 0x2a / 255f),
            k_Romb = new Color(0xa8 / 255f, 0x7c / 255f, 0x2c / 255f), k_Rosu = new Color(0x7a / 255f, 0x2a / 255f, 0x1a / 255f);
        static readonly string[] k_Romane = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII", "XIII", "XIV", "XV" };

        public static string Roman(int i) => i < k_Romane.Length ? k_Romane[i] : (i + 1).ToString();

        public readonly TextulCartii text;
        readonly TMP_FontAsset m_Font, m_Cursiv;
        readonly Rect m_Foaia;
        float m_PasulRandului;

        /// <summary><paramref name="masurare"/>: anywhere shown on a canvas (the words are measured there). <paramref name="foaia"/>: the right page, in the book's units.</summary>
        public PaginileCartii(TextulCartii text, TMP_FontAsset altfel, RectTransform masurare, Rect foaia)
        {
            this.text = text;
            m_Font = FonturiActul1.Georgia(altfel);
            m_Cursiv = FonturiActul1.GeorgiaItalic(altfel);
            m_Foaia = foaia;
            Imparte(masurare);
        }

        // ---------------------------------------------------------------- sharing out

        void Imparte(RectTransform loc)
        {
            var t = Textul(loc, "");
            pagini.Add(new Pagina { fel = Fel.Titlu });
            pagini.Add(new Pagina { fel = Fel.Cuprins });
            for (int c = 0; c < text.capitole.Count; c++)
            {
                var cap = text.capitole[c];
                if (pagini.Count % 2 != 0) pagini.Add(new Pagina { fel = Fel.Sfarsit, capitol = c - 1 });
                capitole.Add(pagini.Count);
                parti.Add(new List<int>());
                pagini.Add(new Pagina { fel = Fel.Capitol, capitol = c });
                Pagina p = null;
                float y = 0f;
                for (int i = 0; i < cap.parti.Count; i++)
                {
                    var parte = cap.parti[i];
                    if (parte.paragrafe.Count == 0)
                    {
                        pagini.Add(p = new Pagina { fel = Fel.Nescris, capitol = c });
                        p.parti.Add(i);
                        parti[c].Add(pagini.Count - 1);
                        p = null;
                        continue;
                    }
                    if (p == null || y > k_Inaltime * 0.35f)
                    {
                        pagini.Add(p = new Pagina { fel = Fel.Text, capitol = c });
                        y = 0f;
                    }
                    else y += k_AntetSubText;
                    parti[c].Add(pagini.Count - 1);
                    p.parti.Add(i);
                    p.bucati.Add(new Bucata { parte = i, antet = true, sus = y });
                    y += k_Antet;
                    Curge(t, parte, i, c, ref p, ref y);
                }
            }
            if (pagini.Count % 2 != 0) pagini.Add(new Pagina { fel = Fel.Sfarsit, capitol = text.capitole.Count - 1 });
            pagini.Add(new Pagina { fel = Fel.Harta });
            pagini.Add(new Pagina { fel = Fel.Harta });
            t.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(t.gameObject);
        }

        // the text of a part, from where the page is now to as many pages as it needs
        void Curge(TextMeshProUGUI t, TextulCartii.Parte parte, int i, int c, ref Pagina p, ref float y)
        {
            t.text = k_Alineat + string.Join("\n" + k_Alineat, parte.paragrafe.ConvertAll(TextulCartii.Pregatit));
            t.ForceMeshUpdate(true);
            var info = t.textInfo;
            int n = info.lineCount, de = 0;
            if (n == 0) return;
            if (m_PasulRandului == 0f && n > 1) m_PasulRandului = info.lineInfo[0].baseline - info.lineInfo[1].baseline;
            while (de < n)
            {
                int la = de;
                float sus = info.lineInfo[de].baseline;
                while (la < n && y + sus - info.lineInfo[la].baseline + m_PasulRandului <= k_Inaltime) la++;
                // no single row of a paragraph alone at the foot or at the head of a page, where it can be helped
                if (la < n && la - de > 3 && !Inceput(info, la) && (la + 1 == n || Inceput(info, la + 1))) la--;
                if (la < n && la - de > 3 && Inceput(info, la - 1) && !Inceput(info, la)) la--;
                if (la > de)
                {
                    var b = new StringBuilder();
                    for (int r = de; r < la; r++) Rand(b, info, r, r == la - 1);
                    p.bucati.Add(new Bucata { parte = i, text = b.ToString(), sus = y });
                    y += sus - info.lineInfo[la - 1].baseline + m_PasulRandului;
                }
                de = la;
                if (de >= n) break;
                pagini.Add(p = new Pagina { fel = Fel.Text, capitol = c });
                p.parti.Add(i);
                y = 0f;
            }
        }

        // row r begins a paragraph
        static bool Inceput(TMP_TextInfo info, int r)
        {
            if (r == 0) return true;
            char c = info.characterInfo[info.lineInfo[r - 1].lastCharacterIndex].character;
            return c == '\n';
        }

        // One row as it was measured, written out: every space in it as wide as makes the row reach the margin (but for a paragraph's
        // last row). TextMeshPro's own justified rows are a space short, so their right edge was ragged
        static void Rand(StringBuilder b, TMP_TextInfo info, int r, bool ultimul)
        {
            int de = info.lineInfo[r].firstCharacterIndex, la = info.lineInfo[r].lastCharacterIndex;
            bool gata = r == info.lineCount - 1 || Inceput(info, r + 1);
            while (la > de && char.IsWhiteSpace(info.characterInfo[la].character)) la--;
            float plin = info.characterInfo[la].xAdvance - info.characterInfo[de].origin, spatii = 0f;
            int cate = 0;
            for (int i = de; i <= la; i++)
                if (info.characterInfo[i].character == ' ')
                {
                    spatii += info.characterInfo[i].xAdvance - info.characterInfo[i].origin;
                    cate++;
                }
            if (Inceput(info, r))
            {
                b.Append(k_Alineat);
                plin += k_AlineatEm * k_Litera;
            }
            float gol = cate == 0 ? 0f : (spatii + (gata ? 0f : Mathf.Max(0f, k_Latime - plin))) / cate;
            string spatiu = $"<space={gol.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}>";
            bool cursiv = false;
            for (int i = de; i <= la; i++)
            {
                var c = info.characterInfo[i];
                bool acum = (c.style & FontStyles.Italic) != 0;
                if (acum != cursiv) b.Append((cursiv = acum) ? "<i>" : "</i>");
                if (c.character == ' ') b.Append(spatiu);
                else if (c.character != '\u00AD') b.Append(c.character);
                else if (i == la) b.Append('-');   // (cut here; elsewhere in the row it is not seen)
            }
            if (cursiv) b.Append("</i>");
            if (!ultimul) b.Append(gata ? '\n' : '\v');   // (\v: another row of the same paragraph)
        }

        TextMeshProUGUI Textul(Transform parinte, string s)
        {
            var t = Ui.Cerneala(Ui.Text("Text", parinte, s, k_Litera, k_Cerneala, TextAlignmentOptions.TopLeft, m_Font), 0.08f);
            var f = m_Font.faceInfo;
            t.lineSpacing = (k_Rand - f.lineHeight / f.pointSize) * 100f;
            t.paragraphSpacing = 30f;
            t.overflowMode = TextOverflowModes.Overflow;
            t.rectTransform.sizeDelta = new Vector2(k_Latime, k_Inaltime);
            return t;
        }

        // ---------------------------------------------------------------- drawing

        /// <summary>The page's words, under <paramref name="parinte"/> (a place as large as the open book). With <paramref name="mergi"/> the rows of the contents can
        /// be clicked: it is told the page.</summary>
        public void Deseneaza(RectTransform parinte, int i, Action<int> mergi = null)
        {
            if (i < 0 || i >= pagini.Count) return;
            var p = pagini[i];
            bool stanga = i % 2 == 0;
            if (p.fel == Fel.Harta)
            {
                var h = Ui.Imagine("Harta", parinte, Resources.Load<Sprite>("Cartea/harta_" + (stanga ? "stanga" : "dreapta")));
                h.raycastTarget = false;
                Ui.Pune(h.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), m_Foaia.size, new Vector2(stanga ? 2f * m_Foaia.xMin - m_Foaia.center.x : m_Foaia.center.x, m_Foaia.center.y));
                return;
            }
            var loc = Ui.Nou("Pagina " + i, parinte);
            Ui.Pune(loc, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(k_Latime, k_Inaltime), new Vector2(stanga ? -k_LaCotor - k_Latime : k_LaCotor, k_Sus));
            switch (p.fel)
            {
                case Fel.Titlu:
                    Romb(loc, 250f, 30f);
                    Randul(loc, text.titlu, 88f, 335f, k_Cerneala, FonturiActul1.Dancing);
                    Romb(loc, 420f, 30f);
                    return;
                case Fel.Cuprins:
                    Cuprinsul(loc, mergi);
                    return;
                case Fel.Capitol:
                    var c = text.capitole[p.capitol];
                    Romb(loc, 260f, 26f);
                    Randul(loc, c.titlu, 96f, 340f, k_Cerneala, FonturiActul1.Dancing);
                    if (c.subtitlu != "") Randul(loc, c.subtitlu, 42f, 420f, k_Aur, FonturiActul1.Dancing);
                    Romb(loc, c.subtitlu != "" ? 480f : 420f, 26f);
                    break;
                case Fel.Sfarsit:
                    Romb(loc, k_Inaltime / 2f - 60f, 30f);
                    Romb(loc, k_Inaltime / 2f - 60f, 20f, -56f);
                    Romb(loc, k_Inaltime / 2f - 60f, 20f, 56f);
                    break;
                case Fel.Nescris:
                    Antetul(loc, p.capitol, p.parti[0], 0f);
                    Randul(loc, text.nescris, 27f, k_Antet + 40f, k_Aur, m_Cursiv);
                    break;
                case Fel.Text:
                    foreach (Bucata b in p.bucati)
                        if (b.antet) Antetul(loc, p.capitol, b.parte, b.sus);
                        else
                        {
                            var t = Textul(loc, b.text);
                            t.textWrappingMode = TextWrappingModes.NoWrap;
                            Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_Latime, k_Inaltime), new Vector2(0f, -b.sus));
                        }
                    break;
            }
            Randul(loc, i.ToString(), 21f, k_Inaltime + 22f, k_Aur, m_Cursiv);
        }

        void Antetul(RectTransform loc, int c, int i, float sus)
        {
            var nr = Randul(loc, $"{text.parte} {Roman(i)}".ToUpper(), 20f, sus + 17f, k_Aur, m_Cursiv);
            nr.characterSpacing = 26f;
            Randul(loc, text.capitole[c].parti[i].titlu, 56f, sus + 68f, k_Cerneala, FonturiActul1.Dancing);
            Romb(loc, sus + 122f, 14f);
        }

        // a row in the middle of the page, its middle at y from the top
        static TextMeshProUGUI Randul(RectTransform loc, string s, float marime, float y, Color culoare, TMP_FontAsset font)
        {
            var t = Ui.Cerneala(Ui.Text("Rand", loc, s, marime, culoare, TextAlignmentOptions.Center, font), 0.1f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(k_Latime, marime * 1.4f), new Vector2(0f, -y));
            return t;
        }

        // the small rhomb of the chronicle, with a thin line on each side of the larger ones
        static void Romb(RectTransform loc, float y, float d, float x = 0f)
        {
            var r = Ui.Imagine("Romb", loc, null, k_Romb);
            r.raycastTarget = false;
            Ui.Pune(r.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), Vector2.one * d * 0.55f, new Vector2(x, -y));
            r.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            if (x != 0f || d < 25f) return;
            for (int s = -1; s <= 1; s += 2)
            {
                var l = Ui.Imagine("Linie", loc, null, new Color(k_Romb.r, k_Romb.g, k_Romb.b, 0.6f));
                l.raycastTarget = false;
                Ui.Pune(l.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(120f, 1.6f), new Vector2(s * (d * 0.5f + 78f), -y));
            }
        }

        void Cuprinsul(RectTransform loc, Action<int> mergi)
        {
            Randul(loc, text.cuprins, 64f, 40f, k_Cerneala, FonturiActul1.Dancing);
            Romb(loc, 98f, 14f);
            // as many rows as there are, the space between them after their number
            int cate = 0;
            foreach (var c in text.capitole) cate += c.parti.Count;
            float mare = 60f, mic = Mathf.Min(42f, (k_Inaltime - 140f - (text.capitole.Count + 1) * mare) / Mathf.Max(1, cate)), y = 128f;
            for (int c = 0; c < text.capitole.Count; c++)
            {
                Intrarea(loc, null, text.capitole[c].titlu, capitole[c], ref y, mare, mergi);
                for (int i = 0; i < text.capitole[c].parti.Count; i++) Intrarea(loc, Roman(i), text.capitole[c].parti[i].titlu, parti[c][i], ref y, mic, mergi);
            }
            Intrarea(loc, null, text.harta, pagini.Count > 2 && pagini[pagini.Count - 1].fel == Fel.Harta ? pagini.Count - 2 : -1, ref y, mare, mergi);
        }

        void Intrarea(RectTransform loc, string numar, string titlu, int pagina, ref float y, float inalt, Action<int> mergi)
        {
            bool cap = numar == null;
            var r = Ui.Imagine("Rand " + titlu, loc, null, Color.clear);
            Ui.Pune(r.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_Latime, inalt), new Vector2(0f, -y));
            y += inalt;
            var bucati = new List<TextMeshProUGUI>();
            TextMeshProUGUI Scrie(string s, float x, float latime, TextAlignmentOptions cum, float marime, TMP_FontAsset font)
            {
                var t = Ui.Cerneala(Ui.Text("Text", r.transform, s, marime, k_Cerneala, cum, font), 0.08f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(t.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(latime, inalt), new Vector2(x, cap ? -4f : 0f));
                bucati.Add(t);
                return t;
            }
            float x0 = cap ? 0f : 74f;
            if (!cap) Scrie(numar, 0f, 58f, TextAlignmentOptions.Right, 21f, m_Cursiv).color = k_Aur;
            var nume = Scrie(titlu, x0, 460f, TextAlignmentOptions.Left, cap ? 40f : 25f, cap ? FonturiActul1.Dancing : m_Font);
            var nr = Scrie(pagina.ToString(), k_Latime - 60f, 60f, TextAlignmentOptions.Right, 22f, m_Cursiv);
            // the dots between the title and the page
            float de = x0 + nume.GetPreferredValues(titlu, 1000f, 60f).x + 14f, pana = k_Latime - nr.GetPreferredValues(pagina.ToString(), 100f, 60f).x - 12f;
            const float pas = 11f;
            int cate = Mathf.FloorToInt((pana - de) / pas);
            if (cate > 0)
            {
                var puncte = Scrie(new string('.', cate), pana - cate * pas, cate * pas, TextAlignmentOptions.Right, 20f, m_Font);
                puncte.characterSpacing = (pas / 20f - puncte.GetPreferredValues("..........", 1000f, 60f).x / 200f) * 100f;
                puncte.color = new Color(k_Aur.r, k_Aur.g, k_Aur.b, 0.8f);
            }
            if (mergi == null)
            {
                r.raycastTarget = false;
                return;
            }
            var culori = bucati.ConvertAll(t => t.color);
            var lm = LaMouse.Pe(r.gameObject);
            lm.intra += () => { foreach (var t in bucati) t.color = k_Rosu; };
            lm.iese += () => { for (int i = 0; i < bucati.Count; i++) bucati[i].color = culori[i]; };
            lm.clic += () => mergi(pagina);
        }
    }
}
