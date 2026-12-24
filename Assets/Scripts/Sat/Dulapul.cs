using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Act 1's painted cabinet, with what is drawn on it: the titles on its two cloths, the parchment sheets, the small
    /// parchment buttons, the boxes, the card under the mouse and the short message at the bottom. The chest
    /// (<see cref="CufarulSat"/>), the inventory (<see cref="InventarulGrupului"/>) and the gear
    /// (<see cref="EchipamentulGrupului"/>) stand on it, so the three look the same. Places are counted from the top left
    /// of the 1920 × 1080 stage, y downwards; what is on a sheet is Act 1's 900 × 1250 design at <see cref="k"/>.
    /// </summary>
    public class Dulapul
    {
        /// <summary>Act 1's design to the stage.</summary>
        public const float k = 0.597f;

        /// <summary>The inventory and the gear are drawn on the cabinet (proposed by Claude, 25 December 2026). False: in
        /// the navy windows they had before, kept so the author can compare them (F2, the "Luptă" tab).</summary>
        public static bool Pornit = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Pornit = true;

        public const float LatimeFoaie = 537f, InaltimeFoaie = 746f;

        public static Color Titlu => new Color(233f / 255f, 201f / 255f, 127f / 255f);
        public static Color Maro => FonturiActul1.Maro;
        public static Color MaroText => new Color(44f / 255f, 26f / 255f, 12f / 255f);
        public static Color Rosu => new Color(150f / 255f, 22f / 255f, 12f / 255f);
        public static Color Verde => new Color(38f / 255f, 88f / 255f, 24f / 255f);
        public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        public readonly InterfataSat ui;
        public readonly RectTransform root, scena;
        public readonly TMP_FontAsset f, fb, fi;
        readonly FisaDulap m_Fisa;

        static Forme s_Forme;
        public static Forme Forme => s_Forme != null && s_Forme.disc != null ? s_Forme : s_Forme = new Forme();

        /// <summary>The cabinet on <paramref name="root"/> (a whole-screen object of the interface).</summary>
        public Dulapul(InterfataSat ui, RectTransform root)
        {
            this.ui = ui;
            this.root = root;
            f = FonturiActul1.Georgia(ui.tema.font);
            fb = FonturiActul1.GeorgiaBold(ui.tema.font);
            fi = FonturiActul1.GeorgiaItalic(ui.tema.font);
            scena = Ui.Nou("Scena", root);
            Ui.Pune(scena, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1920f, 1080f), Vector2.zero);
            var fundal = Ui.Imagine("Fundal", scena, FonturiActul1.Piesa("ui_inventar_fundal"));
            Ui.Umple(fundal.rectTransform);
            m_Fisa = FisaDulap.Creeaza(root, f, fb);
        }

        /// <summary>Takes everything off the cabinet, to be drawn anew.</summary>
        public void Goleste()
        {
            Fisa(null, null);
            foreach (Transform c in scena)
                if (c.name != "Fundal") Object.Destroy(c.gameObject);
        }

        /// <summary>The card at the mouse (null = none).</summary>
        public void Fisa(string titlu, string text)
        {
            if (m_Fisa != null) m_Fisa.Arata(titlu, text);
        }

        // ---------------------------------------------------------------- text

        public TextMeshProUGUI Scrie(Transform p, string text, float marime, Color c, TextAlignmentOptions al, bool bold = false)
        {
            var t = Ui.Text("Text", p, text, marime, c, al, bold ? fb : f);
            t.richText = true;
            return t;
        }

        /// <summary>A text in its place on <paramref name="p"/>, from its top left.</summary>
        public TextMeshProUGUI Scrie(Transform p, string text, float marime, Color c, TextAlignmentOptions al, float x, float y, float w, float h, bool bold = false)
        {
            var t = Scrie(p, text, marime, c, al, bold);
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return t;
        }

        /// <summary>A paragraph from the top left, in Act 1's line height; its height back.</summary>
        public float Paragraf(RectTransform p, string s, float marime, Color cul, bool gros, float linie, float w, float x, float y)
        {
            var t = Scrie(p, s, marime, cul, TextAlignmentOptions.TopLeft, gros);
            var fata = t.font != null ? t.font.faceInfo : default;
            float natural = fata.pointSize > 0 ? fata.lineHeight / fata.pointSize : 1.15f;
            t.lineSpacing = (linie - natural) * 100f;
            float h = t.GetPreferredValues(s, w, 10000f).y;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return h;
        }

        /// <summary>The title on one of the cabinet's cloths: Georgia 700, small capitals, gold, with a shadow.</summary>
        public void TitluMare(string text, bool stanga)
        {
            var t = Scrie(scena, $"<smallcaps>{text}</smallcaps>", 41.8f, Titlu, TextAlignmentOptions.Bottom, true);
            t.characterSpacing = 8f;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umbra(t, 1f);
            Ui.Pune(t.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(600f, 60f), stanga ? new Vector2(567f, -92f) : new Vector2(1352f, -93f));
        }

        // ---------------------------------------------------------------- pieces

        static Sprite s_FoaieLata;

        /// <summary>A parchment sheet, by its bottom middle. One wider than Act 1's keeps its corners as they are.</summary>
        public RectTransform Foaie(string nume, float x, float yJos, float w = LatimeFoaie)
        {
            var s = FonturiActul1.Piesa("ui_inventar_foaie");
            bool lata = w > LatimeFoaie + 1f && s != null;
            if (lata && s_FoaieLata == null)
                s_FoaieLata = Sprite.Create(s.texture, s.rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(110f, 110f, 110f, 110f));
            var im = Ui.Imagine(nume, scena, lata ? s_FoaieLata : s);
            if (lata)
            {
                im.type = Image.Type.Sliced;
                im.pixelsPerUnitMultiplier = s.rect.width / LatimeFoaie;
            }
            Ui.Pune(im.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(w, InaltimeFoaie), new Vector2(x, -yJos));
            return im.rectTransform;
        }

        /// <summary>A thin line of ink.</summary>
        public void Linie(Transform p, float x, float y, float w, float alfa = 0.45f)
        {
            var l = Ui.Imagine("Linie", p, null, new Color(90f / 255f, 60f / 255f, 30f / 255f, alfa));
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 1.8f), new Vector2(x, -y));
        }

        /// <summary>A box with a rounded border (solid or dashed); its place and size are the caller's.</summary>
        public RectTransform Cutie(Transform p, string nume, bool punctat, Color culoare)
        {
            var c = Ui.Imagine(nume, p, punctat ? Forme.chenarPunctat : Forme.chenar, culoare);
            c.type = punctat ? Image.Type.Tiled : Image.Type.Sliced;
            c.pixelsPerUnitMultiplier = 2f / k;   // the sprites are drawn at twice Act 1's size
            c.raycastTarget = false;
            return c.rectTransform;
        }

        /// <summary>The pale wash inside a box, under what is on it.</summary>
        public void Fond(RectTransform cutie, Color c)
        {
            var fund = Ui.Imagine("Fund", cutie, Forme.rotunjit, c);
            fund.type = Image.Type.Sliced;
            fund.pixelsPerUnitMultiplier = 16f / (12f * k);
            fund.raycastTarget = false;
            Ui.Umple(fund.rectTransform);
            fund.transform.SetAsFirstSibling();
        }

        /// <summary>Act 1's small parchment button (.buton-mic-meniu), as wide as its word. One that can't be used is
        /// faded and has no click (<paramref name="clic"/> null).</summary>
        public RectTransform ButonMic(Transform p, string text, System.Action clic, float font = 17f, float padX = 26f * k, float padY = 12f * k)
        {
            var b = PanouMic.Buton(p, text, new Vector2(100f, 40f), font, ui.tema.font);
            var t = b.GetComponentInChildren<TextMeshProUGUI>();
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.lineSpacing = 0f;
            float w = t.GetPreferredValues(text, 10000f, 10000f).x;
            b.sizeDelta = new Vector2(w + 2f * padX, font * 1.15f + 2f * padY);
            Ui.Umple(t.rectTransform, 0f, 0f);
            if (clic != null) LaMouse.Pe(b.gameObject).clic += clic;
            else
            {
                b.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.45f);
                t.color = new Color(Maro.r, Maro.g, Maro.b, 0.6f);
                var lm = LaMouse.Pe(b.gameObject);
                lm.intra = lm.iese = null;
            }
            return b;
        }

        /// <summary>"Închide" (or "Înapoi"): parchment, 89 px high, at the bottom right.</summary>
        public void Inchide(string text, System.Action clic)
        {
            var b = PanouMic.Buton(scena, text, new Vector2(230f, 89.3f), 35.7f, ui.tema.font);
            b.name = "Inchide";
            Ui.Pune(b, Vector2.up, new Vector2(0.5f, 0f), new Vector2(230f, 89.3f), new Vector2(1653f, -1033f));
            LaMouse.Pe(b.gameObject).clic += clic;
        }

        /// <summary>A short message at the bottom (Act 1's toast); a new one takes the place of the last.</summary>
        public void Toast(string text)
        {
            if (m_Toast != null) Object.Destroy(m_Toast);
            var b = Ui.Imagine("Toast", root, Forme.rotunjit, new Color(20f / 255f, 14f / 255f, 8f / 255f, FonturiActul1.Voal(0.92f)));
            b.type = Image.Type.Sliced;
            b.raycastTarget = false;
            var t = Scrie(b.rectTransform, text, 30f, FonturiActul1.Crem, TextAlignmentOptions.Center);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            float w = t.GetPreferredValues(text, 1600f, 60f).x + 64f;
            Ui.Pune(b.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(w, 72f), new Vector2(0f, 60f));
            Ui.Umple(t.rectTransform, 32f, 0f);
            m_Toast = b.gameObject;
            Object.Destroy(m_Toast, 2.5f);
        }

        GameObject m_Toast;

        /// <summary>The message goes (its window closes).</summary>
        public void FaraToast()
        {
            if (m_Toast != null) Object.Destroy(m_Toast);
        }
    }

    /// <summary>The card beside the mouse on the cabinet: a dark plate with a gold line, its title and its text in Georgia.</summary>
    public class FisaDulap : MonoBehaviour
    {
        RectTransform m_Rt, m_Root;
        TextMeshProUGUI m_Titlu, m_Text;

        public static FisaDulap Creeaza(RectTransform root, TMP_FontAsset f, TMP_FontAsset fb)
        {
            var im = Ui.Imagine("Fisa dulapului", root, Dulapul.Forme.rotunjit, new Color(0.035f, 0.022f, 0.012f, 0.985f));
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 2f;
            im.raycastTarget = false;
            var c = Ui.Imagine("Chenar", im.rectTransform, Dulapul.Forme.chenar, new Color(0.62f, 0.43f, 0.16f));
            c.type = Image.Type.Sliced;
            c.pixelsPerUnitMultiplier = 2.6f;
            c.raycastTarget = false;
            Ui.Umple(c.rectTransform);
            var a = im.gameObject.AddComponent<FisaDulap>();
            a.m_Rt = im.rectTransform;
            a.m_Root = root;
            a.m_Titlu = Ui.Text("Titlu", a.m_Rt, "", 20f, Dulapul.Titlu, TextAlignmentOptions.TopLeft, fb);
            a.m_Text = Ui.Text("Text", a.m_Rt, "", 16f, FonturiActul1.Crem, TextAlignmentOptions.TopLeft, f);
            a.m_Text.richText = true;
            im.gameObject.SetActive(false);
            return a;
        }

        public void Arata(string titlu, string text)
        {
            if (titlu == null)
            {
                gameObject.SetActive(false);
                return;
            }
            gameObject.SetActive(true);   // (a hidden text is measured wrong)
            m_Titlu.text = titlu;
            m_Text.text = text ?? "";
            const float px = 18f, py = 13f, max = 310f;
            var mt = m_Titlu.GetPreferredValues(titlu, max, 200f);
            var mx = string.IsNullOrEmpty(text) ? Vector2.zero : m_Text.GetPreferredValues(text, max, 600f);
            float w = Mathf.Min(max, Mathf.Max(mt.x, mx.x) + 2f);
            Ui.Pune(m_Titlu.rectTransform, Vector2.up, Vector2.up, new Vector2(w, mt.y), new Vector2(px, -py));
            Ui.Pune(m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(w, mx.y), new Vector2(px, -py - mt.y - 4f));
            Ui.Pune(m_Rt, Vector2.zero, Vector2.up, new Vector2(w + 2f * px, 2f * py + mt.y + (mx.y > 0f ? 4f + mx.y : 0f)), Vector2.zero);
            transform.SetAsLastSibling();
            LateUpdate();
        }

        // beside the mouse, kept on the screen
        void LateUpdate()
        {
            var r = m_Root.rect;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Root, InterfataSat.Mouse, null, out var p);
            p -= r.min;
            var s = m_Rt.sizeDelta;
            float x = p.x + 26f, y = p.y - 22f;
            if (x + s.x > r.width - 8f) x = p.x - 18f - s.x;
            if (y - s.y < 8f) y = Mathf.Min(r.height - 8f, p.y + 18f + s.y);
            m_Rt.anchoredPosition = new Vector2(x, y);
        }
    }
}
