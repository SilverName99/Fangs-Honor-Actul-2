using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Act 1's chest and backpack screen (asked by the author, 20 December 2026: a click on the chest in Vale's room
    /// opens it, as in Act 1; and "N-ai loc pentru…" as in Act 1): the painted cabinet, the chest's sheet on the left
    /// ("În cufăr", 40 places) and the backpack's on the right ("Rucsac"), the box describing the thing picked, with
    /// what can be done with it; things are dragged from one sheet to the other. Without the chest (opened by
    /// "Aruncă ceva" elsewhere) only the backpack's sheet. What didn't fit waits at the top of the backpack's sheet:
    /// "N-ai loc pentru: Lemn ×2. Aruncă sau mută ceva, apoi ia-l." with "Ia-l" and "Lasă-l". Sizes are Act 1's, on the
    /// 1920 × 1080 stage (the sheets' insides at 0.597 of Act 1's 900 × 1250 design).
    /// </summary>
    public class CufarulSat : MonoBehaviour
    {
        const float k = 0.597f;
        static Color Titlu => new Color(233f / 255f, 201f / 255f, 127f / 255f);
        static Color Maro => FonturiActul1.Maro;
        static Color MaroText => new Color(74f / 255f, 52f / 255f, 32f / 255f);

        public static CufarulSat Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = null;

        InterfataSat m_Ui;
        TMP_FontAsset m_F, m_FB;
        RectTransform m_Root, m_Scena, m_FoaieCufar, m_FoaieRucsac, m_Descriere;
        bool m_CuCufar;
        Rucsacul.Lucru m_Ales;
        bool m_AlesDinCufar;
        Image m_Fantoma;

        /// <summary>Opens the screen: with the chest (Vale's room) or only the backpack.</summary>
        public static CufarulSat Arata(InterfataSat ui, bool cuCufar)
        {
            if (Deschis != null) Destroy(Deschis.gameObject);
            var root = Ui.Nou("Cufarul", ui.Panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var c = root.gameObject.AddComponent<CufarulSat>();
            c.m_Ui = ui;
            c.m_Root = root;
            c.m_CuCufar = cuCufar;
            c.m_F = FonturiActul1.Georgia(ui.tema.font);
            c.m_FB = FonturiActul1.GeorgiaBold(ui.tema.font);
            Deschis = c;
            ui.Fisa(null, null);
            c.Construieste();
            return c;
        }

        public void Inchide()
        {
            if (Deschis == this) Deschis = null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (Deschis == this) Deschis = null;
        }

        bool m_Inchide;

        // Esc or the right button close it (not under a small panel that waits for its answer, nor while something is
        // dragged)
        void Update()
        {
            if (PanouMic.Deschis != null) return;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if ((kb != null && kb.escapeKey.wasPressedThisFrame) || (mouse != null && mouse.rightButton.wasPressedThisFrame && m_Fantoma == null))
                m_Inchide = true;
        }

        // closed at the frame's end: whoever else hears the same key in this frame (the village, the road seen up
        // close) still finds the screen open and stays in its view, whichever of them is updated first; closed at
        // once, the road took the same Esc for "back to the map"
        void LateUpdate()
        {
            if (m_Inchide) Inchide();
        }

        // ---------------------------------------------------------------- the screen

        void Construieste()
        {
            var umbra = Ui.Imagine("Umbra", m_Root, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.6f)));
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            m_Scena = Ui.Nou("Scena", m_Root);
            Ui.Pune(m_Scena, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1920f, 1080f), Vector2.zero);
            var fundal = Ui.Imagine("Fundal", m_Scena, FonturiActul1.Piesa("ui_inventar_fundal"));
            Ui.Umple(fundal.rectTransform);
            Refa();
        }

        // a thing placed by its bottom middle, as Act 1 places its pieces (x, y from the stage's top left)
        RectTransform Pune(Transform p, string nume, Sprite s, float x, float y, float w, float h)
        {
            var im = Ui.Imagine(nume, p, s);
            Ui.Pune(im.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(w, h), new Vector2(x, -y));
            return im.rectTransform;
        }

        TextMeshProUGUI Scrie(Transform p, string text, float marime, Color c, TextAlignmentOptions al, bool bold = false)
        {
            var t = Ui.Text("Text", p, text, marime, c, al, bold ? m_FB : m_F);
            t.richText = true;
            return t;
        }

        /// <summary>Everything anew (after a move, a throw, a take).</summary>
        public void Refa()
        {
            foreach (Transform c in m_Scena)
                if (c.name != "Fundal") Destroy(c.gameObject);
            if (m_Ales != null && !Exista(m_Ales, m_AlesDinCufar)) m_Ales = null;

            // the titles above the sheets: Georgia 700, small capitals, gold, with a shadow
            if (m_CuCufar) TitluMare("Cufărul", 567f, 92f);
            TitluMare("Rucsacul", 1352f, 93f);

            m_FoaieRucsac = Foaie("Rucsac", 1358f, 875f, false);
            if (m_CuCufar) m_FoaieCufar = Foaie("Cufar", 562f, 875f, true);

            // "Închide": parchment, 89 px high, at the bottom right
            var inchide = PanouMic.Buton(m_Scena, "Închide", new Vector2(230f, 89.3f), 35.7f, m_Ui.tema.font);
            Ui.Pune(inchide, Vector2.up, new Vector2(0.5f, 0f), new Vector2(230f, 89.3f), new Vector2(1653f, -1033f));
            LaMouse.Pe(inchide.gameObject).clic += Inchide;
        }

        bool Exista(Rucsacul.Lucru l, bool cufar) =>
            (cufar ? Rucsacul.InCufar() : Rucsacul.InRucsac()).Any(x => x.id == l.id);

        void TitluMare(string text, float x, float y)
        {
            var t = Scrie(m_Scena, $"<smallcaps>{text}</smallcaps>", 41.8f, Titlu, TextAlignmentOptions.Bottom, true);
            t.characterSpacing = 8f;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umbra(t, 1f);
            Ui.Pune(t.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(600f, 60f), new Vector2(x, -y));
        }

        // a sheet: the parchment, its header (name, places taken), what waits (the backpack's), the grid, the box
        RectTransform Foaie(string care, float x, float yJos, bool cufar)
        {
            var f = Pune(m_Scena, "Foaie " + care, FonturiActul1.Piesa("ui_inventar_foaie"), x, yJos, 537f, 746f);
            float pad = 100f * k, sus = 120f * k, jos = 110f * k, lat = 537f - 2f * pad;
            float y = sus;

            // the header: the name in small capitals, the places on the right, a line under them
            var lucruri = cufar ? Rucsacul.InCufar() : Rucsacul.InRucsac();
            int folosite = lucruri.Sum(l => l.Locuri);
            int locuri = cufar ? Rucsacul.LocuriCufar : Rucsacul.Locuri;
            var nume = Scrie(f, $"<smallcaps>{(cufar ? "În cufăr" : "Rucsac")}</smallcaps>", 46f * k, Maro, TextAlignmentOptions.BottomLeft, true);
            Ui.Pune(nume.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, 34f), new Vector2(pad, -y));
            var nr = Scrie(f, cufar ? $"{folosite} / {locuri}" : $"{folosite + 1} / {locuri + 1}", 34f * k, new Color(Maro.r, Maro.g, Maro.b, 0.8f), TextAlignmentOptions.BottomRight);
            Ui.Pune(nr.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, 34f), new Vector2(pad, -y));
            y += 34f + 10f * k;
            var linie = Ui.Imagine("Linie", f, null, new Color(90f / 255f, 60f / 255f, 30f / 255f, 0.45f));
            Ui.Pune(linie.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, 2f * k * 1.5f), new Vector2(pad, -y));
            y += 22f * k;

            // what waits for a place (Act 1's dashed row): "N-ai loc pentru…", "Ia-l", "Lasă-l"
            if (!cufar)
                foreach (var (id, cate) in Rucsacul.DeLuat.ToList())
                {
                    float h = DeLuat(f, id, cate, pad, y, lat);
                    y += h + 22f * k;
                }

            // the box at the bottom: what is picked, or how to; the grid fills what is left above it
            float hBox = Descriere(f, cufar, pad, jos, lat);
            float yBox = 746f - jos - hBox - (hBox > 0f ? 22f * k : 0f);

            // the grid
            int col = cufar ? 6 : 4;
            float celula = (cufar ? 104f : 160f) * k, gap = (cufar ? 12f : 16f) * k;
            var vizor = Ui.Nou("Grila", f);
            Ui.Pune(vizor, Vector2.up, Vector2.up, new Vector2(lat, yBox - y), new Vector2(pad, -y));
            vizor.gameObject.AddComponent<RectMask2D>();
            var sr = vizor.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 30f;
            var cont = Ui.Nou("Continut", vizor);
            cont.anchorMin = new Vector2(0f, 1f);
            cont.anchorMax = new Vector2(1f, 1f);
            cont.pivot = new Vector2(0.5f, 1f);
            sr.content = cont;
            sr.viewport = vizor;
            var celule = new List<(Rucsacul.Lucru l, bool moneda)>();
            if (!cufar) celule.Add((null, true));   // the coins first, as in Act 1
            foreach (var l in lucruri)
                for (int i = 0; i < l.Casute; i++)
                {
                    int cate = l.piesa != null ? 1 : Mathf.Min(Rucsacul.PeLoc, l.cate - i * Rucsacul.PeLoc);
                    celule.Add((new Rucsacul.Lucru { id = l.id, nume = l.nume, text = l.text, icon = l.icon, cate = cate, piesa = l.piesa }, false));
                }
            // the free places after what there is (the gear's squares come on top: it takes no place)
            int totale = Mathf.Max(celule.Count, (cufar ? locuri : locuri + 1) + lucruri.Count(l => l.piesa != null));
            for (int i = 0; i < totale; i++)
            {
                var pos = new Vector2((i % col) * (celula + gap), -(i / col) * (celula + gap));
                var (l, moneda) = i < celule.Count ? celule[i] : (null, false);
                Celula(cont, pos, celula, l, moneda, cufar, cufar ? 24f * k : 30f * k);
            }
            int randuri = (totale + col - 1) / col;
            cont.sizeDelta = new Vector2(0f, randuri * (celula + gap));
            sr.vertical = cont.sizeDelta.y > vizor.sizeDelta.y + 1f;
            return f;
        }

        void Celula(RectTransform p, Vector2 pos, float m, Rucsacul.Lucru l, bool moneda, bool cufar, float marimeNr)
        {
            bool ales = l != null && m_Ales != null && m_Ales.id == l.id && m_AlesDinCufar == cufar;
            var normal = FonturiActul1.Piesa("ui_slot");
            var sub = FonturiActul1.Piesa("ui_slot_hover");
            var c = Ui.Imagine("Loc", p, ales ? sub : normal, l == null && !moneda ? new Color(1f, 1f, 1f, 0.6f) : Color.white);
            Ui.Pune(c.rectTransform, Vector2.up, Vector2.up, new Vector2(m, m), pos);
            Sprite icon = moneda ? m_Ui.tema.iconMonede : l?.icon;
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", c.rectTransform, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, m * 0.14f, m * 0.14f);
            }
            int cate = moneda ? FangsHonor.Lupta.Grupul.Monede : l != null && l.piesa == null ? l.cate : 0;
            if (moneda || cate > 1)
            {
                var t = Scrie(c.rectTransform, cate.ToString(), marimeNr, Color.white, TextAlignmentOptions.BottomRight, true);
                Ui.Umbra(t, 1f);
                Ui.Umple(t.rectTransform, m * 0.1f, m * 0.06f);
            }
            if (l == null) return;
            var lm = LaMouse.Pe(c.gameObject);
            lm.intra = () => { if (!ales) c.sprite = sub; };
            lm.iese = () => { if (!ales) c.sprite = normal; };
            lm.clic = () =>
            {
                m_Ales = l;
                m_AlesDinCufar = cufar;
                Refa();
            };
            if (m_CuCufar) Tragere(c.gameObject, l, cufar);
        }

        // ---------------------------------------------------------------- the box of the thing picked

        // Act 1's .detalii-inv: at least 200 high, 14 × 18 of room, a fine border (2px, rgba(90,60,30,.5)), round
        // corners (12), a pale wash (rgba(255,245,220,.25)); the picture (110) on the left; on its right the name
        // (Georgia 700 32), what it is (23, #4a3420, line 1.3) and, at the bottom, what can be done (parchment buttons,
        // 12 × 22 of room, Georgia 700 25). Act 1's sizes, × k. Built from the bottom of the sheet; its height back.
        float Descriere(RectTransform f, bool cufar, float pad, float jos, float lat)
        {
            var l = m_Ales != null && m_AlesDinCufar == cufar ? m_Ales : null;
            if (l == null && cufar) return 0f;   // the chest's sheet has the box only for a thing picked from it
            float px = 18f * k, py = 14f * k;
            var box = Cutie(f, "Descriere", Forme().chenar, false, new Color(90f / 255f, 60f / 255f, 30f / 255f, FonturiActul1.Voal(0.5f)), 12f);
            var fund = Ui.Imagine("Fund", box, Forme().rotunjit, new Color(1f, 245f / 255f, 220f / 255f, 0.2f));
            fund.type = Image.Type.Sliced;
            fund.pixelsPerUnitMultiplier = 16f / (12f * k);
            fund.raycastTarget = false;
            Ui.Umple(fund.rectTransform);
            fund.transform.SetAsFirstSibling();
            float h;
            if (l == null)
            {
                string ajutor = m_CuCufar ? "Apasă pe un obiect ca să vezi ce face. Trage obiectele între rucsac și cufăr."
                                          : "Apasă pe un obiect ca să vezi ce face. Aruncă ce nu-ți trebuie, ca să faci loc.";
                var t = Paragraf(box, ajutor, 23f * k, MaroText, false, 1.3f, lat - 2f * px, px, py);
                h = Mathf.Max(200f * k, 2f * py + t);
            }
            else
            {
                float ic = 110f * k;
                if (l.icon != null)
                {
                    var im = Ui.Imagine("Iconita", box, l.icon);
                    im.preserveAspect = true;
                    im.raycastTarget = false;
                    Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(ic, ic), new Vector2(px, -py));
                }
                float x = px + ic + 20f * k, w = lat - x - px;
                float y = py;
                y += Paragraf(box, l.nume, 32f * k, Maro, true, 1.15f, w, x, y);
                y += 6f * k;
                if (!string.IsNullOrEmpty(l.text)) y += Paragraf(box, l.text, 23f * k, MaroText, false, 1.3f, w, x, y);
                y += 10f * k;
                // what can be done with it, in a row at the bottom
                var butoane = new List<(string, System.Action)>();
                if (cufar) butoane.Add(("Ia în rucsac", () => { if (!Rucsacul.DinCufar(l)) Toast("Nu e loc în rucsac."); m_Ales = null; Refa(); }));
                else
                {
                    if (m_CuCufar) butoane.Add(("În cufăr", () => { if (!Rucsacul.InCufar(l)) Toast("Cufărul e plin."); m_Ales = null; Refa(); }));
                    butoane.Add(("Aruncă", () => PanouMic.Arata(m_Ui.Panza, m_Ui.tema.font, null, $"Arunci {l.nume}{(l.piesa == null && l.cate > 1 ? $" (toate {l.cate})" : "")}? Nu se mai poate recupera.", true,
                        ("Aruncă", () => { Rucsacul.Arunca(l); m_Ales = null; Refa(); }), ("Păstrează", null))));
                }
                var rand = butoane.Select(bt => (ButonMic(box, bt.Item1, 25f * k, 22f * k, 12f * k), bt.Item2)).ToList();
                float hb = rand.Count > 0 ? rand.Max(r => r.Item1.sizeDelta.y) : 0f;
                h = Mathf.Max(200f * k, Mathf.Max(py + ic, y + hb) + py);
                float bx = x;
                foreach (var (rt, clic) in rand)
                {
                    Ui.Pune(rt, Vector2.zero, Vector2.zero, rt.sizeDelta, new Vector2(bx, py));
                    LaMouse.Pe(rt.gameObject).clic += () => clic();
                    bx += rt.sizeDelta.x + 12f * k;
                }
            }
            Ui.Pune(box, Vector2.zero, Vector2.zero, new Vector2(lat, h), new Vector2(pad, jos));
            return h;
        }

        // a box with a rounded border (solid or dashed); its place and size are the caller's
        RectTransform Cutie(Transform p, string nume, Sprite chenar, bool punctat, Color culoare, float raza)
        {
            var c = Ui.Imagine(nume, p, chenar, culoare);
            c.type = punctat ? Image.Type.Tiled : Image.Type.Sliced;
            c.pixelsPerUnitMultiplier = 2f / k;   // the sprites are drawn at twice Act 1's size
            c.raycastTarget = false;
            return c.rectTransform;
        }

        // a paragraph from the box's top left, in Act 1's line height; its height back
        float Paragraf(RectTransform p, string s, float marime, Color cul, bool gros, float linie, float w, float x, float y)
        {
            var t = Ui.Text("Text", p, s, marime, cul, TextAlignmentOptions.TopLeft, gros ? m_FB : m_F);
            t.richText = true;
            var fi = t.font != null ? t.font.faceInfo : default;
            float natural = fi.pointSize > 0 ? fi.lineHeight / fi.pointSize : 1.15f;
            t.lineSpacing = (linie - natural) * 100f;
            float h = t.GetPreferredValues(s, w, 10000f).y;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return h;
        }

        // Act 1's small parchment button (.buton-mic-meniu): as wide as its word, with the room around it
        RectTransform ButonMic(Transform p, string text, float font, float padX, float padY)
        {
            var b = PanouMic.Buton(p, text, new Vector2(100f, 40f), font, m_Ui.tema.font);
            var t = b.GetComponentInChildren<TextMeshProUGUI>();
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.lineSpacing = 0f;
            float w = t.GetPreferredValues(text, 10000f, 10000f).x;
            b.sizeDelta = new Vector2(w + 2f * padX, font * 1.15f + 2f * padY);
            Ui.Umple(t.rectTransform, 0f, 0f);
            return b;
        }

        // ---------------------------------------------------------------- what waits for a place

        // Act 1's .de-luat: a dashed border (2px dashed #8a6a3e, round 10), 14 × 18 of room, the sentence (26), then
        // "Ia-l" and "Lasă-l" (Act 1's sheet buttons: 20 × 42 of room, Georgia 700 31)
        float DeLuat(RectTransform f, string id, int cate, float pad, float y, float lat)
        {
            string text = $"N-ai loc pentru: {Rucsacul.Nume(id)} ×{cate}. Aruncă sau mută ceva, apoi {(cate == 1 ? "ia-l" : "ia-le")}.";
            float px = 18f * k, py = 14f * k;
            var chenar = Cutie(f, "De luat", Forme().chenarPunctat, true, new Color(138f / 255f, 106f / 255f, 62f / 255f), 10f);
            float yy = py + Paragraf(chenar, text, 26f * k, Maro, false, 1.25f, lat - 2f * px, px, py) + 14f * k;
            bool incape = Rucsacul.Incape(id, cate) > 0;
            var ia = ButonMic(chenar, cate == 1 ? "Ia-l" : "Ia-le", 31f * k, 42f * k, 20f * k);
            Ui.Pune(ia, Vector2.up, Vector2.up, ia.sizeDelta, new Vector2(px, -yy));
            if (incape) LaMouse.Pe(ia.gameObject).clic += () =>
            {
                Rucsacul.IaDeLuat(id);
                if (Rucsacul.DeLuat.Any(x => x.id == id)) Toast("Tot nu e loc.");
                Refa();
            };
            else
            {
                // as Act 1's disabled button: faded, and it says why
                foreach (var g in ia.GetComponentsInChildren<Graphic>()) g.color = new Color(g.color.r, g.color.g, g.color.b, 0.45f);
                LaMouse.Pe(ia.gameObject).clic += () => Toast("Tot nu e loc.");
            }
            var lasa = ButonMic(chenar, cate == 1 ? "Lasă-l" : "Lasă-le", 31f * k, 42f * k, 20f * k);
            Ui.Pune(lasa, Vector2.up, Vector2.up, lasa.sizeDelta, new Vector2(px + ia.sizeDelta.x + 14f * k, -yy));
            LaMouse.Pe(lasa.gameObject).clic += () => { Rucsacul.LasaDeLuat(id); Refa(); };
            float h = yy + Mathf.Max(ia.sizeDelta.y, lasa.sizeDelta.y) + py;
            Ui.Pune(chenar, Vector2.up, Vector2.up, new Vector2(lat, h), new Vector2(pad, -y));
            return h;
        }

        // ---------------------------------------------------------------- dragging between the sheets

        void Tragere(GameObject go, Rucsacul.Lucru l, bool dinCufar)
        {
            var t = go.AddComponent<Tras>();
            t.ecran = this;
            t.lucru = l;
            t.dinCufar = dinCufar;
        }

        class Tras : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            public CufarulSat ecran;
            public Rucsacul.Lucru lucru;
            public bool dinCufar;

            public void OnBeginDrag(PointerEventData e)
            {
                ecran.m_Fantoma = Ui.Imagine("Fantoma", ecran.m_Root, lucru.icon, new Color(1f, 1f, 1f, 0.85f));
                ecran.m_Fantoma.preserveAspect = true;
                ecran.m_Fantoma.raycastTarget = false;
                ecran.m_Fantoma.rectTransform.sizeDelta = new Vector2(64f, 64f);
                OnDrag(e);
            }

            public void OnDrag(PointerEventData e)
            {
                if (ecran.m_Fantoma == null) return;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(ecran.m_Root, e.position, e.pressEventCamera, out var p);
                ecran.m_Fantoma.rectTransform.anchoredPosition = p;
            }

            public void OnEndDrag(PointerEventData e)
            {
                if (ecran.m_Fantoma != null) Destroy(ecran.m_Fantoma.gameObject);
                var tinta = dinCufar ? ecran.m_FoaieRucsac : ecran.m_FoaieCufar;
                if (tinta == null || !RectTransformUtility.RectangleContainsScreenPoint(tinta, e.position, e.pressEventCamera)) return;
                var tot = (dinCufar ? Rucsacul.InCufar() : Rucsacul.InRucsac()).FirstOrDefault(x => x.id == lucru.id);
                if (tot == null) return;
                bool ok = dinCufar ? Rucsacul.DinCufar(tot) : Rucsacul.InCufar(tot);
                if (!ok) ecran.Toast(dinCufar ? "Nu e loc în rucsac." : "Cufărul e plin.");
                ecran.m_Ales = null;
                ecran.Refa();
            }
        }

        // ---------------------------------------------------------------- a short message at the bottom (Act 1's toast)

        public void Toast(string text)
        {
            var b = Ui.Imagine("Toast", m_Root, Forme().rotunjit, new Color(20f / 255f, 14f / 255f, 8f / 255f, FonturiActul1.Voal(0.92f)));
            b.type = Image.Type.Sliced;
            b.raycastTarget = false;
            var t = Scrie(b.rectTransform, text, 30f, FonturiActul1.Crem, TextAlignmentOptions.Center);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            float w = t.GetPreferredValues(text, 1600f, 60f).x + 64f;
            Ui.Pune(b.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(w, 72f), new Vector2(0f, 60f));
            Ui.Umple(t.rectTransform, 32f, 0f);
            Destroy(b.gameObject, 2.5f);
        }

        static Forme s_Forme;
        static Forme Forme() => s_Forme ??= new Forme();
    }
}
