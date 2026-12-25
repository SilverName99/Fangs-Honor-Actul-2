using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The frame in which the group's things are looked after, the inventory's and the shop's look chosen by the author (24
    /// December 2026, idea D of four, "Grupul în picioare"): the place where the group is, blurred and dark, and before it a
    /// plank with a leather tray. Behind the plank stands whoever the screen is about (the group, a seller), on it lies what
    /// is sold or found; in the tray, at the left the thing picked with its deed, the one button that is lit; in the middle
    /// the backpack and the gear nobody wears; at the right the coins, the rations and the way out.
    /// This class only draws; the things are FoileRucsacului's, the people EchipamentulGrupului's. The measures are the
    /// design's own (Surse/Interfata/inventar_idei/D/deseneaza.py), from the top left of a 1920 × 1080 stage which stands at
    /// the bottom of the screen; the tray and the plank go on to its edges. The pieces are in Resources/Inventar
    /// (Tools/img/inventar_piese.py): their alphas, and the opacities written here beside them, are for the blending in
    /// linear space. Tava.Piese.cs: the squares, the buttons, the small signs, the card at the mouse.
    /// </summary>
    public partial class Tava
    {
        /// <summary>Down the stage: the plank's edge, the leather, the middle of the tray's titles, its first squares, the
        /// end of its buttons.</summary>
        public const float YScandura = 700f, YPiele = 734f, YTitlu = 770f, YLocuri = 808f, YJos = 1036f;

        /// <summary>Across it: the thing picked, the backpack, the gear nobody wears, the coins and the rations.</summary>
        public const float XAles = 40f, XRucsac = 488f, XNepurtate = 1222f, XDreapta = 1622f;

        public static Color Crem => Rgb(240, 224, 192);
        public static Color CremStins => Rgb(205, 184, 148);
        public static Color Aur => Rgb(233, 190, 104);
        public static Color Verde => Rgb(176, 206, 128);
        public static Color Rosu => Rgb(232, 128, 98);
        static Color Cerneala => Rgb(48, 28, 14);
        static Color Stins => Rgb(128, 108, 82);
        public static Color Rgb(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);
        public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        /// <summary>The tint of the place behind (InterfataSat's blurred screen) under this frame, and how many times it is
        /// blurred: less than behind the other windows, so that one still knows where the group is.</summary>
        public static Color TonulLocului => Rgb(182, 169, 152);
        public const int EstompareLoc = 1;

        /// <summary>The window is drawn in this frame.</summary>
        public static bool E(Transform fereastra) => fereastra.GetComponent<InventarulGrupului>() != null || fereastra.GetComponent<CufarulSat>() != null;

        public readonly InterfataSat ui;
        public readonly RectTransform root;

        /// <summary>The stage behind the plank (the people, a seller, the chest) and the one before it (what lies on the
        /// plank, the tray).</summary>
        public readonly RectTransform spate, fata;

        /// <summary>Georgia, plain, bold and slanted; and Cinzel, bold, for the names and the titles.</summary>
        public readonly TMP_FontAsset f, fb, fi, titlu;

        readonly RectTransform m_Colt, m_Romb;
        readonly FisaTava m_Fisa;
        GameObject m_Toast;

        /// <summary>The frame on <paramref name="root"/>, a whole-screen object of the interface. The night's camp has it a
        /// little lower (<paramref name="scandura"/>: the plank's edge) and without the veil: there the place behind it is
        /// what one looks at.</summary>
        public Tava(InterfataSat ui, RectTransform root, float scandura = YScandura, bool voal = true)
        {
            this.ui = ui;
            this.root = root;
            f = FonturiActul1.Georgia(ui.tema.font);
            fb = FonturiActul1.GeorgiaBold(ui.tema.font);
            fi = FonturiActul1.GeorgiaItalic(ui.tema.font);
            titlu = CinzelGros(ui.tema.FontTitlu);

            // the edges, the top and the ground of the place, darker (it takes the mouse: nothing under the window hears it)
            if (voal) Ui.Umple(Ui.Imagine("Voal", root, Piesa("voal"), Color.black).rectTransform);
            spate = Scena("Spate");
            m_Colt = Ui.Nou("Colt", root);
            Ui.Umple(m_Colt);
            float piele = scandura + YPiele - YScandura;
            Fasie("umbra_tava", scandura - 60f, 60f, Color.black);
            var tava = Fasie("tava", piele, 1080f - piele, Color.white);
            tava.raycastTarget = true;
            tava.gameObject.AddComponent<TintaPiesa>();   // a worn piece let go on the tray: off him
            Fasie("scandura", scandura, 38f, Color.white);
            // the diamond in the plank's middle, when nothing lies there
            m_Romb = Ui.Nou("Romb", root);
            Ui.Pune(m_Romb, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(170f, 50f), new Vector2(0f, 1080f - scandura - 18f));
            Contur(m_Romb, "umbra_ornament", new Rect(0f, 2f, 170f, 50f), new Color(0f, 0f, 0f, 0.97f));
            Pune(m_Romb, "ornament", 0f, 0f, 170f, 50f);
            fata = Scena("Fata");
            m_Fisa = FisaTava.Creeaza(this);
        }

        static TMP_FontAsset s_Cinzel;

        // (made while playing from the font's file, as the book's handwriting is; without it, the theme's thinner Cinzel)
        static TMP_FontAsset CinzelGros(TMP_FontAsset altfel)
        {
            if (s_Cinzel != null) return s_Cinzel;
            var ttf = Resources.Load<Font>("Fonturi/CinzelBold");
            try { s_Cinzel = ttf != null ? TMP_FontAsset.CreateFontAsset(ttf) : null; }
            catch { s_Cinzel = null; }
            if (s_Cinzel == null) return altfel;
            s_Cinzel.name = "Cinzel Bold (din joc)";
            s_Cinzel.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            s_Cinzel.fallbackFontAssetTable = new List<TMP_FontAsset> { altfel };
            return s_Cinzel;
        }

        RectTransform Scena(string nume)
        {
            var s = Ui.Nou(nume, root);
            Ui.Pune(s, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1920f, 1080f), Vector2.zero);
            return s;
        }

        // a piece as wide as the screen, however wide that is
        Image Fasie(string piesa, float sus, float inalt, Color c)
        {
            var im = Ui.Imagine(piesa, root, Piesa(piesa), c);
            im.raycastTarget = false;
            var rt = im.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, inalt);
            rt.anchoredPosition = new Vector2(0f, 1080f - sus);
            return im;
        }

        /// <summary>How much of the screen there is beyond the stage, at each side.</summary>
        public float Margine => Mathf.Max(0f, (root.rect.width - 1920f) / 2f);

        /// <summary>Everything off the frame, to be drawn anew.</summary>
        public void Goleste()
        {
            FaraFisa();
            foreach (var p in new[] { spate, fata, m_Colt }) Goleste(p);
            m_Romb.gameObject.SetActive(false);
        }

        public static void Goleste(Transform p)
        {
            foreach (Transform c in p) UnityEngine.Object.Destroy(c.gameObject);
        }

        /// <summary>The gold diamond in the plank's middle (nothing lies on it), its own middle so far under the edge.</summary>
        public void Romb(float jos = 18f)
        {
            m_Romb.anchoredPosition += new Vector2(0f, 18f - jos);
            m_Romb.gameObject.SetActive(true);
        }

        /// <summary>A part of a stage, as large as it, that can be drawn anew by itself.</summary>
        public static RectTransform Zona(Transform p, string nume)
        {
            var z = Ui.Nou(nume, p);
            Ui.Umple(z);
            return z;
        }

        // ---------------------------------------------------------------- the pieces

        static readonly Dictionary<string, Sprite> s_Piese = new Dictionary<string, Sprite>();

        /// <summary>One of the frame's pieces, or of another folder's, named with it ("Tabara/cartonas"); null: there is none by
        /// that name, a thing without its shadow.</summary>
        public static Sprite Piesa(string nume)
        {
            if (!s_Piese.TryGetValue(nume, out var s) || (s is not null && s == null)) s_Piese[nume] = s = Resources.Load<Sprite>(nume.Contains('/') ? nume : "Inventar/" + nume);
            return s;
        }

        /// <summary>A rectangle of the stage, from its top left, y down.</summary>
        public static void La(RectTransform rt, float x, float y, float w, float h) => Ui.Pune(rt, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));

        public static Image Pune(Transform p, string piesa, float x, float y, float w, float h, Color? c = null, bool felie = false)
        {
            var im = Ui.Imagine(piesa, p, Piesa(piesa), c);
            im.raycastTarget = false;
            if (felie)
            {
                im.type = Image.Type.Sliced;
                im.pixelsPerUnitMultiplier = 2f;   // the sliced ones are drawn at twice their size
            }
            La(im.rectTransform, x, y, w, h);
            return im;
        }

        /// <summary>A soft patch of light, by its middle and how far it reaches.</summary>
        public static Image Lumina(Transform p, float x, float y, float rx, float ry, Color c) => Pune(p, "pata_lumina", x - rx, y - ry, 2f * rx, 2f * ry, c);

        /// <summary>The large light behind whoever the screen is about: weaker towards the top, where the place is dark.</summary>
        public static Image LuminaMare(Transform p, float x, float y, float rx, float ry, Color c) => Pune(p, "lumina_mare", x - rx, y - ry, 2f * rx, 2f * ry, c);

        /// <summary>A soft patch of shadow (under somebody's feet, under what lies on the plank).</summary>
        public static Image Umbra(Transform p, float x, float y, float rx, float ry, float alfa) => Pune(p, "pata_umbra", x - rx, y - ry, 2f * rx, 2f * ry, new Color(0f, 0f, 0f, alfa));

        /// <summary>The soft shape of a picture, behind it: its shadow, or the light round it. The shape reaches over the
        /// picture by its border (Surse/Interfata/inventar.txt), however large it is drawn. Null: this picture has none.</summary>
        public static Image Contur(Transform p, string silueta, Rect peste, Color c, float maiJos = 0f)
        {
            var s = Piesa(silueta);
            if (s == null) return null;
            float m = s.border.x / Mathf.Max(1f, s.rect.width - 2f * s.border.x) * peste.width;
            return Pune(p, silueta, peste.x - m, peste.y - m + maiJos, peste.width + 2f * m, peste.height + 2f * m, c);
        }

        // ---------------------------------------------------------------- the letters

        static readonly Dictionary<Material, Material> s_CuUmbra = new Dictionary<Material, Material>(), s_CuContur = new Dictionary<Material, Material>();

        /// <summary>The soft shadow under every light word (one material for each font, shared); or the dark edge of the
        /// numbers that stand on pictures.</summary>
        public static void Umbreste(TextMeshProUGUI t, bool contur = false)
        {
            if (t.font == null) return;
            var tinute = contur ? s_CuContur : s_CuUmbra;
            var baza = t.font.material;
            if (!tinute.TryGetValue(baza, out var m) || m == null)
            {
                m = new Material(baza) { name = baza.name + (contur ? " (contur)" : " (umbra moale)") };
                m.EnableKeyword("UNDERLAY_ON");
                m.SetColor("_UnderlayColor", contur ? Rgb(26, 13, 5) : Rgb(10, 5, 2, 0.95f));
                m.SetFloat("_UnderlayOffsetX", 0f);
                m.SetFloat("_UnderlayOffsetY", contur ? 0f : -0.6f);
                m.SetFloat("_UnderlayDilate", contur ? 1f : 0.35f);
                m.SetFloat("_UnderlaySoftness", contur ? 0f : 0.6f);
                tinute[baza] = m;
            }
            t.fontSharedMaterial = m;
        }

        /// <summary>One line, by the middle of its height; <paramref name="ancora"/>: 0 from its left end, 0.5 by its middle,
        /// 1 up to its right end. Never wider than <paramref name="pana"/> (0: as wide as it is): its letters get smaller.</summary>
        public TextMeshProUGUI Rand(Transform p, string text, TMP_FontAsset font, float marime, Color c, float x, float y, float ancora = 0f, float pana = 0f, bool umbra = true)
        {
            var t = Ui.Text("Text", p, text, marime, c, TextAlignmentOptions.Left, font);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.richText = true;
            if (umbra) Umbreste(t);
            float w = Lat(t);
            while (pana > 0f && w > pana && t.fontSize > 15f)
            {
                t.fontSize -= 0.5f;
                w = Lat(t);
            }
            La(t.rectTransform, x - w * ancora, y - marime * 0.75f + 0.5f, w + 1f, marime * 1.5f);
            return t;
        }

        /// <summary>How wide a line is.</summary>
        public static float Lat(TextMeshProUGUI t) => t.GetPreferredValues(t.text, 10000f, 200f).x;

        /// <summary>How wide a line would be.</summary>
        public float Lat(string text, TMP_FontAsset font, float marime) => Masura(text, font, marime, 10000f, false).x;

        TextMeshProUGUI m_Masura;

        /// <summary>A paragraph, by the middle of its first line, its lines <paramref name="pas"/> apart; how many it has.</summary>
        public int Paragraf(Transform p, string text, TMP_FontAsset font, float marime, float pas, Color c, float x, float y, float w)
        {
            var t = Ui.Text("Text", p, text, marime, c, TextAlignmentOptions.TopLeft, font);
            t.richText = true;
            Umbreste(t);
            var fata = font != null ? font.faceInfo : default;
            float linie = fata.pointSize > 0 ? fata.lineHeight / fata.pointSize : 1.15f;
            t.lineSpacing = (pas / marime - linie) * 100f;
            float h = t.GetPreferredValues(text, w, 10000f).y;
            La(t.rectTransform, x, y - linie * marime / 2f + 0.5f, w, h + 1f);
            return Mathf.Max(1, Mathf.RoundToInt((h - linie * marime) / pas) + 1);
        }

        /// <summary>How many lines a paragraph would have.</summary>
        public int Randuri(string text, TMP_FontAsset font, float marime, float w)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            float unul = Masura("Ag", font, marime, 10000f, false).y;
            return Mathf.Max(1, Mathf.RoundToInt(Masura(text, font, marime, w, true).y / Mathf.Max(1f, unul)));
        }

        Vector2 Masura(string text, TMP_FontAsset font, float marime, float w, bool rupt)
        {
            if (m_Masura == null) m_Masura = Ui.Text("Masura", root, "", marime, Color.clear, TextAlignmentOptions.TopLeft, font);
            m_Masura.font = font;
            m_Masura.fontSize = marime;
            m_Masura.textWrappingMode = rupt ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            return m_Masura.GetPreferredValues(text, w, 10000f);
        }

        // ---------------------------------------------------------------- what is said for a moment

        /// <summary>A short message on the leather, under everything, where it covers nothing; a new one takes the last one's
        /// place.</summary>
        public void Toast(string text)
        {
            FaraToast();
            var b = Ui.Nou("Toast", root);
            Ui.Pune(b, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1920f, 1080f), Vector2.zero);
            float w = Lat(text, fb, 22f);
            Umbra(b, 960f, 1058f, w * 0.7f + 60f, 26f, 0.9f);
            Rand(b, text, fb, 22f, Aur, 960f, 1058f, 0.5f, 1800f);
            m_Toast = b.gameObject;
            UnityEngine.Object.Destroy(m_Toast, 2.5f);
        }

        /// <summary>The message goes (its window closes).</summary>
        public void FaraToast()
        {
            if (m_Toast != null) UnityEngine.Object.Destroy(m_Toast);
        }
    }
}
