using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Act 1's talk box, for what is told on the road (accepted by the author, 23 December 2026: an event is a scene of
    /// Act 1, its picture above and the talk's box below): the dark box in its gold frame, the navy plate with the title
    /// where a talk has the name, the numbered choices, and the small parchment plates of a price. The pieces are those of
    /// the talks (PovesteaSat, in the village's scene), kept here when that scene starts, so that the road seen up close,
    /// where there are no talks, has them too. Without them (a road's scene opened by itself in the Editor) plain frames
    /// stand in.
    /// </summary>
    public static class CasetaDialog
    {
        /// <summary>As wide as the talk's box (DialogSat); as high as what it holds, but not less than this.</summary>
        public const float Latime = 1640f, Inaltime = 250f;
        const float k = 1640f / 2306f;   // the pieces' own scale there

        public static Color Crem => new Color(0.953f, 0.902f, 0.784f);
        public static Color Auriu => new Color(1f, 0.81f, 0.29f);
        /// <summary>What is said beside the main thing, and a choice that cannot be made.</summary>
        public static Color Stins => new Color(0.72f, 0.67f, 0.58f);

        static Sprite s_Rama, s_Nume, s_Raspuns, s_RaspunsSub, s_Ornament;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Rama = s_Nume = s_Raspuns = s_RaspunsSub = s_Ornament = null;

        /// <summary>Keeps the talks' pieces for the road (the village's scene has started).</summary>
        public static void TinePiesele(PovesteaSat p)
        {
            if (p == null || p.dialogChenar == null || (s_Rama != null && s_Rama.texture == p.dialogChenar.texture)) return;
            s_Rama = Taiata(p.dialogChenar, 120f);   // (its corners have an ornament: they stay whole at any size)
            s_Nume = p.dialogNume;
            s_Raspuns = Taiata(p.dialogAlegere, 48f);
            s_RaspunsSub = Taiata(p.dialogAlegereSub, 64f);
            s_Ornament = p.dialogOrnament;
        }

        static Sprite Taiata(Sprite s, float m) => s == null ? null
            : Sprite.Create(s.texture, s.rect, new Vector2(0.5f, 0.5f), s.pixelsPerUnit, 0, SpriteMeshType.FullRect, new Vector4(m, m, m, m));

        /// <summary>The world darkens under the interface, not over it: what a choice changes stays lit (the hour, the
        /// rations, the coins). Whoever asks for it (<paramref name="cine"/>, on the interface's canvas) takes it away with
        /// itself.</summary>
        public static Image Voal(Component cine, float tarie)
        {
            var c = cine.GetComponentInParent<Canvas>();
            if (c == null) return null;
            var v = Ui.Imagine("Voalul evenimentului", c.transform, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(tarie)));
            v.raycastTarget = false;
            Ui.Umple(v.rectTransform, -10f, -10f);
            var bara = c.GetComponentInChildren<BaraGrupului>(true);
            v.transform.SetSiblingIndex(bara != null ? bara.transform.GetSiblingIndex() : 0);
            return v;
        }

        /// <summary>The empty box, with its ornament; the caller gives it its place and its size.</summary>
        public static RectTransform Cutia(Transform parinte, TemaInterfata tema)
        {
            var rt = Ui.Nou("Caseta", parinte);
            var fund = Ui.Imagine("Fund", rt, Pergament.Forme.rotunjit, new Color(18f / 255f, 12f / 255f, 7f / 255f, FonturiActul1.Voal(0.8f)));
            fund.type = Image.Type.Sliced;
            Ui.Umple(fund.rectTransform, 6f, 6f);
            Rama(rt, tema);
            if (s_Ornament != null)
            {
                var orn = Ui.Imagine("Ornament", rt, s_Ornament);
                orn.raycastTarget = false;
                Ui.Pune(orn.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(285f * k, 83f * k), new Vector2(0f, 4f));
            }
            return rt;
        }

        /// <summary>The gold frame alone, over <paramref name="peste"/>, reaching <paramref name="afara"/> past it.</summary>
        public static void Rama(Transform peste, TemaInterfata tema, float afara = 0f)
        {
            var r = Ui.Imagine("Rama", peste, s_Rama != null ? s_Rama : Pergament.Forme.chenar, s_Rama != null ? Color.white : Pergament.Aur);
            r.type = Image.Type.Sliced;
            r.pixelsPerUnitMultiplier = s_Rama != null ? 1f / k : 2f;
            r.raycastTarget = false;
            Ui.Umple(r.rectTransform, -afara, -afara);
        }

        /// <summary>The navy plate over the box's top edge, with the title.</summary>
        public static TextMeshProUGUI Titlu(RectTransform cutie, TemaInterfata tema, string text)
        {
            var placa = Ui.Imagine("Nume", cutie, s_Nume != null ? s_Nume : tema.banda != null ? tema.banda : tema.placa);
            placa.raycastTarget = false;
            if (s_Nume == null) placa.type = Image.Type.Sliced;
            Ui.Pune(placa.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(739f * k, 112f * k), new Vector2(36f, 0f));
            var t = Ui.Text("Titlu", placa.rectTransform, text, 28f, Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font));
            Ui.Umple(t.rectTransform, 62f, 0f);
            return Pergament.Incape(t, 18f, true);
        }

        /// <summary>One choice: Act 1's band, its glowing one in its place under the mouse. Without <paramref name="clic"/> it
        /// cannot be chosen, and is dim. The caller sets its size with <see cref="Asaza"/>.</summary>
        public static (RectTransform rt, TextMeshProUGUI text, LaMouse mouse) Raspuns(Transform parinte, TemaInterfata tema, string text, System.Action clic)
        {
            bool poate = clic != null;
            var b = Ui.Imagine("Optiune", parinte, s_Raspuns != null ? s_Raspuns : Pergament.Forme.rotunjit,
                               s_Raspuns == null ? new Color(0.1f, 0.075f, 0.05f, 0.95f) : poate ? Color.white : new Color(0.6f, 0.58f, 0.55f, 0.8f));
            b.type = Image.Type.Sliced;
            if (s_Raspuns == null) Pergament.Chenar(b.rectTransform, Pergament.Aur);
            Image sub = null;
            if (s_RaspunsSub != null && poate)
            {
                sub = Ui.Imagine("Sub", b.rectTransform, s_RaspunsSub);
                sub.type = Image.Type.Sliced;
                sub.raycastTarget = false;
                sub.gameObject.SetActive(false);
            }
            var t = Ui.Text("Text", b.rectTransform, text, 25f, poate ? Crem : Stins, TextAlignmentOptions.MidlineLeft, FonturiActul1.Georgia(tema.font));
            t.richText = true;
            Pergament.Incape(t, 17f, true);
            var lm = LaMouse.Pe(b.gameObject);
            lm.clic = clic;
            // Act 1: under the mouse the plain picture goes and the glowing one comes, no fading
            lm.intra = () =>
            {
                if (sub != null) sub.gameObject.SetActive(true);
                if (poate && s_Raspuns != null) b.color = sub != null ? new Color(1f, 1f, 1f, 0f) : new Color(1f, 0.93f, 0.8f);
            };
            lm.iese = () =>
            {
                if (sub != null) sub.gameObject.SetActive(false);
                if (poate && s_Raspuns != null) b.color = Color.white;
            };
            return (b.rectTransform, t, lm);
        }

        /// <summary>Puts a choice at (x, y) from the top left of its parent, at any size: the band's corners keep their
        /// shape. <paramref name="dreapta"/>: what its words leave free at its right end (the prices).</summary>
        public static void Asaza(RectTransform raspuns, float x, float y, float lat, float inalt, float dreapta)
        {
            Ui.Pune(raspuns, Vector2.up, Vector2.up, new Vector2(lat, inalt), new Vector2(x, -y));
            float scara = inalt / 97f;   // (the band's picture is 97 high)
            if (s_Raspuns != null) raspuns.GetComponent<Image>().pixelsPerUnitMultiplier = 1f / scara;
            var sub = raspuns.Find("Sub");
            if (sub != null)
            {
                sub.GetComponent<Image>().pixelsPerUnitMultiplier = 1f / scara;
                Ui.Umple((RectTransform)sub, -19.5f * scara, -16f * scara);   // its glow, past the band
            }
            var t = (RectTransform)raspuns.Find("Text");
            Ui.Umple(t);
            t.offsetMin = new Vector2(24f, 0f);
            t.offsetMax = new Vector2(-dreapta, 0f);
        }

        /// <summary>A price, on its small parchment plate: red for what is lost, green for what is got, crossed swords before
        /// a fight; as long as its words. How it is meant is read from how it is written ("−2 rații", "Finn: −1 viață", "Bram
        /// obosește", "+3 rații", "luptă: 3 lupi", "ajungi mâine"), unless <paramref name="bine"/> says it.</summary>
        public static RectTransform Pret(Transform parinte, TemaInterfata tema, string text, float inalt = 32f, bool? bine = null)
        {
            bool lupta = text.StartsWith("luptă");
            var c = bine.HasValue ? (bine.Value ? Pergament.Verde : Pergament.Rosu)
                  : lupta || text.StartsWith("−") || text.Contains(": −") || text.EndsWith(" obosește") ? Pergament.Rosu : text.StartsWith("+") ? Pergament.Verde : Pergament.Maro;
            var f = Ui.Imagine("Pret", parinte, Pergament.Forme.rotunjit, new Color(0.965f, 0.91f, 0.79f));
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 32f / inalt;   // round ends (its corners are 16 px)
            f.raycastTarget = false;
            var ch = Ui.Imagine("Chenar", f.rectTransform, Pergament.Forme.chenar, c);
            ch.type = Image.Type.Sliced;
            ch.pixelsPerUnitMultiplier = 48f / inalt;
            ch.raycastTarget = false;
            Ui.Umple(ch.rectTransform);
            float x = inalt * 0.44f;
            if (lupta)
            {
                var s = Ui.Imagine("Sabii", f.rectTransform, Pictograme.Sabii, c);
                s.raycastTarget = false;
                Ui.Pune(s.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(inalt * 0.56f, inalt * 0.56f), new Vector2(x - 1f, 0f));
                x += inalt * 0.66f;
            }
            var t = Ui.Text("Text", f.rectTransform, text, inalt * 0.53f, c, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(tema.font));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            float w = t.GetPreferredValues(text, 2000f, inalt).x + 2f;
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, inalt), new Vector2(x, 0.5f));
            f.rectTransform.sizeDelta = new Vector2(x + w + inalt * 0.4f, inalt);
            return f.rectTransform;
        }
    }
}
