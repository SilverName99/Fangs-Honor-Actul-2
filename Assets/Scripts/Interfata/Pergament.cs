using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The road's interface on Act 1's parchment (asked by the author, 24 December 2026: the interface in Act 1's look):
    /// the wide sheet (Act 1's page of the start menu, made wide by Tools/img/foaie_lata.py), the small plate of a name
    /// (Act 1's clock plate), the inks that are read on them and the few things drawn on them. What is read stands on
    /// parchment; what is pressed keeps the bands of <see cref="Benzi"/>.
    /// </summary>
    public static class Pergament
    {
        /// <summary>Act 1's ink.</summary>
        public static Color Maro => FonturiActul1.Maro;
        /// <summary>The same ink, thinner: what is said beside the main thing (6:1 on the sheet).</summary>
        public static Color MaroStins => new Color(93f / 255f, 63f / 255f, 34f / 255f);
        /// <summary>What is missing, what is a danger (5:1).</summary>
        public static Color Rosu => new Color(156f / 255f, 37f / 255f, 23f / 255f);
        /// <summary>What there is enough of (5:1).</summary>
        public static Color Verde => new Color(36f / 255f, 90f / 255f, 31f / 255f);
        /// <summary>The gold line of the sheet, for frames and for what is chosen.</summary>
        public static Color Aur => new Color(178f / 255f, 122f / 255f, 30f / 255f);

        public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
        /// <summary>A piece of a text in another ink.</summary>
        public static string In(Color c, string s) => $"<color=#{Hex(c)}>{s}</color>";

        [Uitat("drawn again")] static Forme s_Forme;
        /// <summary>The plain shapes, one set for all that is on parchment.</summary>
        public static Forme Forme => s_Forme != null && s_Forme.disc != null ? s_Forme : s_Forme = new Forme();

        static Sprite s_Foaie, s_Placuta;
        const float k_Margine = 72f;   // foaie_lata.py: its corner, with the ornament

        /// <summary>How far in from the edge what is written on a sheet begins (past its gold line).</summary>
        public const float Margine = 36f;

        /// <summary>The wide sheet, at any size: its corners and its torn edges keep their shape. The caller places it.</summary>
        public static Image Foaie(string nume, Transform parinte, float multiplicator = 1.6f)
        {
            if (s_Foaie == null)
            {
                var p = FonturiActul1.Piesa("ui_foaie_lata");
                float m = k_Margine;
                if (p == null)
                {
                    p = FonturiActul1.Piesa("ui_inventar_foaie");   // (without it, the inventory's sheet)
                    m = 62f;
                }
                if (p != null)
                    s_Foaie = Sprite.Create(p.texture, p.rect, new Vector2(0.5f, 0.5f), p.pixelsPerUnit, 0, SpriteMeshType.FullRect, new Vector4(m, m, m, m));
            }
            var im = Ui.Imagine(nume, parinte, s_Foaie, s_Foaie != null ? Color.white : new Color(0.93f, 0.8f, 0.57f));
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = multiplicator;
            return im;
        }

        /// <summary>The small plate of a name, <paramref name="inaltime"/> high: Act 1's clock plate, as long as it is
        /// made, its pointed ends always whole.</summary>
        public static Image Placuta(string nume, Transform parinte, float inaltime)
        {
            if (s_Placuta == null)
            {
                var p = FonturiActul1.Piesa("ui_hud_ceas");
                if (p != null)
                    s_Placuta = Sprite.Create(p.texture, p.rect, new Vector2(0.5f, 0.5f), p.pixelsPerUnit, 0, SpriteMeshType.FullRect, new Vector4(64f, 0f, 64f, 0f));
            }
            var im = Ui.Imagine(nume, parinte, s_Placuta, s_Placuta != null ? Color.white : new Color(0.93f, 0.8f, 0.57f));
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = (s_Placuta != null ? s_Placuta.rect.height : 71f) / inaltime;
            return im;
        }

        public enum Litera { Dreapta, Groasa, Inclinata }

        /// <summary>A text in Act 1's Georgia, at (x, y) from the top left of <paramref name="p"/>; one in ink, a little
        /// heavier than the font's own (<see cref="Ui.Cerneala"/>).</summary>
        public static TextMeshProUGUI Scrie(Transform p, TemaInterfata tema, string nume, string text, float marime, Color c, Litera fel,
                                            float x, float y, float w, float h, TextAlignmentOptions al = TextAlignmentOptions.TopLeft)
        {
            var altfel = tema != null ? tema.font : null;
            var f = fel == Litera.Groasa ? FonturiActul1.GeorgiaBold(altfel) : fel == Litera.Inclinata ? FonturiActul1.GeorgiaItalic(altfel) : FonturiActul1.Georgia(altfel);
            var t = Ui.Text(nume, p, text, marime, c, al, f);
            t.richText = true;
            if (c.grayscale < 0.45f) Ui.Cerneala(t, fel == Litera.Groasa ? 0.06f : 0.16f);
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return t;
        }

        /// <summary>The text with each number kept by its word ("4 nopți", "56 de zile", "o noapte"), and no word alone on the
        /// last row (<see cref="Ui.Legat"/>).</summary>
        public static string Legat(string s) =>
            Ui.Legat(s == null ? null : Regex.Replace(s, @"\d (de )?(?=\p{L})|(?<![\p{L}\d-])[oO] (?=\p{L})", m => m.Value.Replace(' ', '\u00A0')));

        /// <summary>Lets a text set itself smaller, down to <paramref name="min"/>, so that it stays in its place.</summary>
        public static TextMeshProUGUI Incape(TextMeshProUGUI t, float min, bool unRand = false)
        {
            t.fontSizeMax = t.fontSize;
            t.fontSizeMin = min;
            t.enableAutoSizing = true;
            if (unRand) t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        /// <summary>A line of ink, across or down (<paramref name="w"/> or <paramref name="h"/> thin).</summary>
        public static Image Linie(Transform p, float x, float y, float w, float h, float alfa = 0.35f)
        {
            var l = Ui.Imagine("Linie", p, null, new Color(90f / 255f, 60f / 255f, 30f / 255f, alfa));
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return l;
        }

        /// <summary>A thin rounded frame over <paramref name="peste"/>, as large as it.</summary>
        public static Image Chenar(Transform peste, Color c, float afara = 0f)
        {
            var ch = Ui.Imagine("Chenar", peste, Forme.chenar, c);
            ch.type = Image.Type.Sliced;
            ch.pixelsPerUnitMultiplier = 2f;   // drawn at twice its size: a thin line
            ch.raycastTarget = false;
            Ui.Umple(ch.rectTransform, -afara, -afara);
            return ch;
        }

        /// <summary>A pale wash on the sheet, with round corners: what stands together (a row, a choice).</summary>
        public static Image Cutie(string nume, Transform p, float x, float y, float w, float h, float alfa = 0.34f)
        {
            var c = Ui.Imagine(nume, p, Forme.rotunjit, new Color(1f, 0.95f, 0.8f, alfa));
            c.type = Image.Type.Sliced;
            c.pixelsPerUnitMultiplier = 1.6f;
            Ui.Pune(c.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return c;
        }

        /// <summary>A small round sign: a disc with a picture on it (the swords of a danger, the "!" of a mission).</summary>
        public static Image Semn(string nume, Transform p, float d, Color fond, Sprite sprite, Color culoare, float margine = 0.2f)
        {
            var c = Ui.Imagine(nume, p, Forme.disc, fond);
            c.raycastTarget = false;
            c.rectTransform.sizeDelta = new Vector2(d, d);
            if (sprite != null)
            {
                var s = Ui.Imagine("Semnul", c.rectTransform, sprite, culoare);
                s.preserveAspect = true;
                s.raycastTarget = false;
                Ui.Umple(s.rectTransform, d * margine, d * margine);
            }
            return c;
        }

        /// <summary>The gold "!" of a mission (the one the signs over people have), on a dark disc.</summary>
        public static Image SemnMisiune(Transform p, TemaInterfata tema, float d)
        {
            var c = Semn("Misiune", p, d, new Color(0.17f, 0.09f, 0.04f, 0.96f), null, Color.white);
            var inel = Ui.Imagine("Inel", c.rectTransform, tema != null && tema.inelAur != null ? tema.inelAur : Forme.inel, new Color(1f, 0.84f, 0.5f));
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform, -d * 0.06f, -d * 0.06f);
            var t = Ui.Text("Text", c.rectTransform, "!", d * 0.8f, new Color(1f, 207f / 255f, 74f / 255f), TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema != null ? tema.font : null));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform);
            return c;
        }
    }
}
