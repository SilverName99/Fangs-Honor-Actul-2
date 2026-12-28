using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The bands of the interface outside the fight, each kind with its own use (asked by the author, 24 December 2026:
    /// the navy band was on too many buttons; the four kinds were chosen by Claude, all in materials Act 1's interface
    /// has). This is the one place that knows them: which picture, how it is laid, what the words on it look like, how
    /// it answers the mouse and how it looks when it cannot be used.
    /// <list type="bullet">
    /// <item><see cref="Fel.Nume"/>: the navy velvet band with gold pointed ends. Names, labels and titles, which are
    /// not buttons (<see cref="Eticheta"/>); the words in the theme's title font, gold.</item>
    /// <item><see cref="Fel.Alegere"/>: the parchment scroll. A choice among several (the options of an event); the
    /// words in Georgia bold, in Act 1's ink, without a shadow.</item>
    /// <item><see cref="Fel.Fapta"/>: the oxblood leather strap with bronze caps. A button that does something
    /// ("Pornește", "Dormiți", "Fă rația"); the words in Georgia bold, cream, with the soft shadow.</item>
    /// <item><see cref="Fel.Inchide"/>: Act 1's wooden plaque with the gold rope, the one of "Înapoi", stretched whole.
    /// "Închide"; the word in Georgia bold, cream.</item>
    /// </list>
    /// Under the mouse a button grows a little and the warm glow of its band shows: a picture of its own, drawn round
    /// the band (the colour above 1 the buttons had is cut to 1 before an interface image is drawn, so it never
    /// showed). A button that cannot be used is dimmed, keeps its words readable and answers nothing.
    /// Where the theme has not the new picture, the navy band is drawn with its gold words, as before.
    /// The measures are those of Surse/Revizie25dec/butoane/README.md.
    /// </summary>
    public static class Benzi
    {
        /// <summary>What a band is for.</summary>
        public enum Fel
        {
            /// <summary>A name, a label, a title: the navy band. Not a button.</summary>
            Nume,
            /// <summary>A choice among several: the parchment scroll.</summary>
            Alegere,
            /// <summary>A button that does something: the leather strap with bronze caps.</summary>
            Fapta,
            /// <summary>"Închide": Act 1's wooden plaque.</summary>
            Inchide,
        }

        /// <summary>The multiplier of a band on a button 50 to 54 high: its ends take 64 at each side (of them, the
        /// bronze cap of the leather 31, the roll of the parchment 28).</summary>
        public const float Multiplicator = 2.2f;

        /// <summary>The multiplier on a button about 46 high, or a narrow one ("Toate", 110 wide): shorter ends (44; the
        /// bronze cap 21), so the words stay clear of them at the size they had (the proofs of the bands have 3 and
        /// the words a point smaller; 3.2 is the other way they give, which leaves the words as they were). A button
        /// is never made narrower than its two ends together.</summary>
        public const float MultiplicatorMic = 3.2f;

        /// <summary>A button made by <see cref="Buton"/> (or a label, by <see cref="Eticheta"/>): what its caller places
        /// and changes afterwards.</summary>
        public sealed class Facut
        {
            /// <summary>The button itself (its band): the caller gives it its place and its size.</summary>
            public RectTransform rt;
            public Image banda;
            /// <summary>The glow shown under the mouse (null: its band has none, or the button cannot be used).</summary>
            public Image stralucire;
            /// <summary>The icon before the words (null: none).</summary>
            public Image iconita;
            public TextMeshProUGUI text;
            /// <summary>Its mouse (null: a label, or a button that cannot be used). What else it does under the mouse (a
            /// card beside it) is added with +=, so the glow stays.</summary>
            public LaMouse mouse;

            public GameObject gameObject => rt.gameObject;
        }

        // the gold of the names and the dim of what cannot be used, as everywhere outside the fight
        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);
        // the cream of the words on leather (#f3dfae, the one of Act 1's titles on a band)
        static Color CremPiele => new Color(243f / 255f, 223f / 255f, 174f / 255f);
        // the tint of a leather, wooden or navy band that cannot be used
        static Color BandaStinsa => new Color(0.55f, 0.52f, 0.5f);
        // with no picture at all: a plain dark plate, never a white box
        static Color FaraPiesa => new Color(0.09f, 0.1f, 0.16f, 0.95f);

        // How one kind is drawn: its band and the glow of that band, how the band is laid (sliced along its length, or
        // stretched whole), the words on it, and the look of one that cannot be used.
        struct Stil
        {
            public Sprite banda, stralucire;
            public bool intreaga;           // stretched whole, not sliced (Act 1's plaque)
            public float multiplicator;     // above 0: this band has its own (the older plate, with other borders)
            public TMP_FontAsset font;
            public Color cuvinte, cuvinteStinse, bandaStinsa;
            public bool umbra;
        }

        static Stil Al(Fel fel, TemaInterfata tema)
        {
            var titlu = tema != null ? tema.FontTitlu : null;
            if (fel == Fel.Alegere && tema != null && tema.bandaAlegere != null)
                return new Stil
                {
                    banda = tema.bandaAlegere, stralucire = tema.bandaAlegereSub,
                    font = FonturiActul1.GeorgiaBold(titlu), cuvinte = FonturiActul1.Maro,
                    // one that cannot be chosen: the paper greys under a cool tint and stays light under the ink, and the
                    // ink stays whole, so the words and the reason in brackets are still read (5.6:1 measured; a faded
                    // ink on a dimmed paper had about 2:1)
                    cuvinteStinse = FonturiActul1.Maro, bandaStinsa = new Color(0.8f, 0.85f, 1f),
                };
            if (fel == Fel.Fapta && tema != null && tema.bandaFapta != null)
                return new Stil
                {
                    banda = tema.bandaFapta, stralucire = tema.bandaFaptaSub,
                    font = FonturiActul1.GeorgiaBold(titlu), cuvinte = CremPiele, umbra = true,
                    cuvinteStinse = new Color(CremPiele.r, CremPiele.g, CremPiele.b, 0.55f), bandaStinsa = BandaStinsa,
                };
            if (fel == Fel.Inchide)
            {
                var placuta = FonturiActul1.Piesa("ui_hud_placuta");
                if (placuta != null)
                    return new Stil
                    {
                        banda = placuta, stralucire = FonturiActul1.Piesa("ui_hud_placuta_hover"), intreaga = true,
                        font = FonturiActul1.GeorgiaBold(titlu), cuvinte = FonturiActul1.Crem,
                        cuvinteStinse = new Color(FonturiActul1.Crem.r, FonturiActul1.Crem.g, FonturiActul1.Crem.b, 0.55f), bandaStinsa = BandaStinsa,
                    };
            }
            // the navy band (without it, the older plate): the names, and any button whose own picture is missing
            bool albastra = tema != null && tema.banda != null;
            return new Stil
            {
                banda = albastra ? tema.banda : tema != null ? tema.placa : null,
                stralucire = albastra ? tema.bandaSub : null,
                multiplicator = albastra ? 0f : 1.4f,
                font = titlu, cuvinte = Auriu, umbra = true,
                cuvinteStinse = Stins, bandaStinsa = BandaStinsa,
            };
        }

        /// <summary>
        /// A whole button under <paramref name="parinte"/>: the band of its kind, the icon (if any) and the words on
        /// it, the glow under the mouse and the click. The caller places it (Ui.Pune on its <see cref="Facut.rt"/>):
        /// the glow, the icon and the words follow whatever size it is given, then or later.
        /// </summary>
        /// <param name="poate">False: it cannot be used. It is dimmed, it neither glows nor grows, and it has no mouse.</param>
        /// <param name="litera">The size of the words.</param>
        /// <param name="literaMin">Above 0: words too long for the band are set smaller, down to this.</param>
        /// <param name="multiplicator">How short the band's ends are drawn: <see cref="Multiplicator"/> on a button 50
        /// to 54 high, <see cref="MultiplicatorMic"/> on a lower or a narrow one. (Act 1's plaque has none.)</param>
        /// <param name="margine">How far in from each end the words stay. With an icon, the icon stands there (6 further
        /// in) and the words begin 36 after.</param>
        /// <param name="crestere">How much it grows under the mouse (1: not at all).</param>
        /// <param name="nume">The object's name (the tests find the buttons by it); null: "Buton " and its words.</param>
        public static Facut Buton(Fel fel, Transform parinte, TemaInterfata tema, string text, Action clic = null,
                                  Sprite icon = null, bool poate = true, float litera = 21f, float literaMin = 0f,
                                  float multiplicator = Multiplicator, float margine = 44f, float crestere = 1.04f,
                                  string nume = null)
        {
            var s = Al(fel, tema);
            var b = new Facut();
            b.banda = Banda(nume ?? "Buton " + text, parinte, s, multiplicator, poate);
            b.rt = b.banda.rectTransform;
            if (poate) b.stralucire = Stralucire(b.banda, s);
            if (icon != null)
            {
                b.iconita = Ui.Imagine("Iconita", b.rt, icon, poate ? Color.white : new Color(1f, 1f, 1f, 0.55f));
                b.iconita.preserveAspect = true;
                b.iconita.raycastTarget = false;
                Ui.Pune(b.iconita.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 24f), new Vector2(margine + 6f, 0f));
            }
            b.text = Cuvinte(b.rt, s, text, litera, literaMin, icon != null ? margine + 36f : margine, margine, poate);
            if (!poate) return b;

            b.mouse = LaMouse.Buton(b.rt.gameObject, crestere);
            var glow = b.stralucire;
            if (glow != null)
            {
                // (the glow may be gone already when the mouse "leaves" a button that is being destroyed)
                b.mouse.intra += () => { if (glow != null) glow.enabled = true; };
                b.mouse.iese += () => { if (glow != null) glow.enabled = false; };
            }
            if (clic != null) b.mouse.clic += clic;
            return b;
        }

        /// <summary>
        /// A name, a label or a title on the navy band: not a button, the mouse passes through it. The caller places it
        /// and may change its words. <paramref name="multiplicator"/> and <paramref name="margine"/> as the names have
        /// them today: 1.5 and 70 on a band 60 high (a window's title), 3.2 and 30 to 42 on one 34 high (a place's name
        /// on the map), 4.2 and 34 on one 28 high.
        /// </summary>
        public static Facut Eticheta(Transform parinte, TemaInterfata tema, string text, float litera = 21f,
                                     float multiplicator = Multiplicator, float margine = 44f, string nume = null)
        {
            var s = Al(Fel.Nume, tema);
            var b = new Facut();
            b.banda = Banda(nume ?? "Nume " + text, parinte, s, multiplicator, true);
            b.banda.raycastTarget = false;
            b.rt = b.banda.rectTransform;
            b.text = Cuvinte(b.rt, s, text, litera, 0f, margine, margine, true);
            return b;
        }

        // the band itself: sliced along its length, or Act 1's plaque stretched whole
        static Image Banda(string nume, Transform parinte, Stil s, float multiplicator, bool poate)
        {
            var culoare = s.banda != null ? Color.white : FaraPiesa;
            if (!poate) culoare *= s.bandaStinsa;
            var im = Ui.Imagine(nume, parinte, s.banda, culoare);
            if (s.banda != null && !s.intreaga)
            {
                im.type = Image.Type.Sliced;
                im.pixelsPerUnitMultiplier = s.multiplicator > 0f ? s.multiplicator : multiplicator;
            }
            return im;
        }

        // The glow under the mouse: the picture of the band's outline, larger than the band by a margin all round
        // (24 px of the picture), sliced as the band is and drawn over it, under the icon and the words. It follows
        // the button's size by itself: at the left and the right the margin is so many pixels of the picture, as the
        // band's ends are; above and below it is a part of the height, as the band is stretched to the button's height.
        static Image Stralucire(Image banda, Stil s)
        {
            if (s.banda == null || s.stralucire == null) return null;
            if (s.intreaga) return StralucireIntreaga(banda.rectTransform, s.banda, s.stralucire);
            float mx = (s.stralucire.rect.width - s.banda.rect.width) / 2f, my = (s.stralucire.rect.height - s.banda.rect.height) / 2f;
            if (mx < 0f || my < 0f) return null;   // not the glow of this band
            var im = Ui.Imagine("Sub mouse", banda.rectTransform, s.stralucire);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = banda.pixelsPerUnitMultiplier;
            im.raycastTarget = false;
            float dx = mx / (banda.pixelsPerUnitMultiplier * banda.pixelsPerUnit), dy = my / s.banda.rect.height;
            var rt = im.rectTransform;
            rt.anchorMin = new Vector2(0f, -dy);
            rt.anchorMax = new Vector2(1f, 1f + dy);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(-dx, 0f);
            rt.offsetMax = new Vector2(dx, 0f);
            im.enabled = false;   // shown only under the mouse
            return im;
        }

        /// <summary>The glow of a band that is stretched whole (Act 1's plaque: "Închide", "Înapoi"): its margin is the same part of
        /// the button as it is of the picture. Hidden; shown only under the mouse.</summary>
        public static Image StralucireIntreaga(RectTransform buton, Sprite banda, Sprite stralucire)
        {
            if (banda == null || stralucire == null) return null;
            float dx = (stralucire.rect.width / banda.rect.width - 1f) / 2f, dy = (stralucire.rect.height / banda.rect.height - 1f) / 2f;
            if (dx < 0f || dy < 0f) return null;   // not the glow of this band
            var im = Ui.Imagine("Sub mouse", buton, stralucire);
            im.raycastTarget = false;
            Ui.Umple(im.rectTransform);
            im.rectTransform.anchorMin = new Vector2(-dx, -dy);
            im.rectTransform.anchorMax = new Vector2(1f + dx, 1f + dy);
            im.enabled = false;
            return im;
        }

        // the words, on one line in the middle of what the ends (and the icon) leave
        static TextMeshProUGUI Cuvinte(RectTransform banda, Stil s, string text, float litera, float literaMin, float stanga, float dreapta, bool poate)
        {
            var t = Ui.Text("Text", banda, text, litera, poate ? s.cuvinte : s.cuvinteStinse, TextAlignmentOptions.Center, s.font);
            if (s.umbra) Ui.Umbra(t);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            if (literaMin > 0f && literaMin < litera)
            {
                t.enableAutoSizing = true;
                t.fontSizeMin = literaMin;
                t.fontSizeMax = litera;
            }
            Ui.Umple(t.rectTransform, 0f, 2f);
            t.rectTransform.offsetMin = new Vector2(stanga, t.rectTransform.offsetMin.y);
            t.rectTransform.offsetMax = new Vector2(-dreapta, t.rectTransform.offsetMax.y);
            return t;
        }
    }
}
