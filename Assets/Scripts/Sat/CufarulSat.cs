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

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame && PanouMic.Deschis == null) Inchide();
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
            TitluMare("Inventar", 1352f, 93f);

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

            // the box at the bottom: what is picked, or how to
            float hBox = 200f * k + 30f;
            float yBox = 746f - jos - hBox;
            if (!cufar || !m_CuCufar || true) Descriere(f, cufar, pad, yBox, lat, hBox);

            // the grid
            int col = cufar ? 6 : 4;
            float celula = (cufar ? 104f : 160f) * k, gap = (cufar ? 12f : 16f) * k;
            var vizor = Ui.Nou("Grila", f);
            Ui.Pune(vizor, Vector2.up, Vector2.up, new Vector2(lat, yBox - y - 12f), new Vector2(pad, -y));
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
                for (int i = 0; i < l.Locuri; i++)
                {
                    int cate = l.piesa != null ? 1 : Mathf.Min(Rucsacul.PeLoc, l.cate - i * Rucsacul.PeLoc);
                    celule.Add((new Rucsacul.Lucru { id = l.id, nume = l.nume, text = l.text, icon = l.icon, cate = cate, piesa = l.piesa }, false));
                }
            int totale = Mathf.Max(celule.Count, (cufar ? locuri : locuri + 1));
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

        void Descriere(RectTransform f, bool cufar, float pad, float y, float lat, float h)
        {
            var box = Ui.Imagine("Descriere", f, Forme().rotunjit, new Color(90f / 255f, 60f / 255f, 30f / 255f, 0.5f));
            box.type = Image.Type.Sliced;
            box.raycastTarget = false;
            Ui.Pune(box.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, h), new Vector2(pad, -y));
            var fund = Ui.Imagine("Fund", box.rectTransform, Forme().rotunjit, new Color(1f, 245f / 255f, 220f / 255f, 0.55f));
            fund.type = Image.Type.Sliced;
            fund.raycastTarget = false;
            Ui.Umple(fund.rectTransform, 1.5f, 1.5f);
            var l = m_Ales != null && m_AlesDinCufar == cufar ? m_Ales : null;
            // the box of the sheet not picked from: only on the backpack's sheet, the help
            if (l == null)
            {
                if (cufar) { Destroy(box.gameObject); return; }
                var ajutor = Scrie(box.rectTransform, m_CuCufar ? "Apasă pe un obiect ca să vezi ce face. Trage obiectele între rucsac și cufăr."
                                                               : "Apasă pe un obiect ca să vezi ce face. Aruncă ce nu-ți trebuie, ca să faci loc.",
                                   23f * k * 1.15f, MaroText, TextAlignmentOptions.TopLeft);
                Ui.Umple(ajutor.rectTransform, 18f * k, 14f * k);
                return;
            }
            float ic = 110f * k;
            if (l.icon != null)
            {
                var im = Ui.Imagine("Iconita", box.rectTransform, l.icon);
                im.preserveAspect = true;
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(ic, ic), new Vector2(18f * k, -14f * k));
            }
            float x = 18f * k + ic + 12f;
            var nume = Scrie(box.rectTransform, l.nume, 32f * k, Maro, TextAlignmentOptions.TopLeft, true);
            Ui.Pune(nume.rectTransform, Vector2.up, Vector2.up, new Vector2(lat - x - 10f, 24f), new Vector2(x, -10f));
            var text = Scrie(box.rectTransform, l.text ?? "", 23f * k, MaroText, TextAlignmentOptions.TopLeft);
            Ui.Pune(text.rectTransform, Vector2.up, Vector2.up, new Vector2(lat - x - 10f, 40f), new Vector2(x, -34f));
            // what can be done with it
            var butoane = new List<(string, System.Action)>();
            if (cufar) butoane.Add(("Ia în inventar", () => { if (!Rucsacul.DinCufar(l)) Toast("Nu e loc în rucsac."); m_Ales = null; Refa(); }));
            else
            {
                if (m_CuCufar) butoane.Add(("În cufăr", () => { if (!Rucsacul.InCufar(l)) Toast("Cufărul e plin."); m_Ales = null; Refa(); }));
                butoane.Add(("Aruncă", () => PanouMic.Arata(m_Ui.Panza, m_Ui.tema.font, null, $"Arunci {l.nume}{(l.piesa == null && l.cate > 1 ? $" ×{l.cate}" : "")}? Nu se mai poate recupera.", true,
                    ("Aruncă", () => { Rucsacul.Arunca(l); m_Ales = null; Refa(); }), ("Păstrează", null))));
            }
            float bx = x;
            foreach (var (bt, clic) in butoane)
            {
                float w = Mathf.Max(80f, 25f * k * 0.62f * bt.Length + 2f * 22f * k + 8f);
                var b = PanouMic.Buton(box.rectTransform, bt, new Vector2(w, 34f), 25f * k, m_Ui.tema.font);
                Ui.Pune(b, Vector2.up, Vector2.up, new Vector2(w, 34f), new Vector2(bx, -h + 44f));
                LaMouse.Pe(b.gameObject).clic += () => clic();
                bx += w + 8f;
            }
        }

        // ---------------------------------------------------------------- what waits for a place

        float DeLuat(RectTransform f, string id, int cate, float pad, float y, float lat)
        {
            string text = $"N-ai loc pentru: {Rucsacul.Nume(id)} ×{cate}. Aruncă sau mută ceva, apoi ia-l.";
            float hText = 0f;
            var chenar = Ui.Imagine("De luat", f, Forme().rotunjit, new Color(138f / 255f, 106f / 255f, 62f / 255f, 0.9f));
            chenar.type = Image.Type.Sliced;
            chenar.raycastTarget = false;
            var fund = Ui.Imagine("Fund", chenar.rectTransform, Forme().rotunjit, new Color(1f, 245f / 255f, 220f / 255f, 0.35f));
            fund.type = Image.Type.Sliced;
            fund.raycastTarget = false;
            Ui.Umple(fund.rectTransform, 1.5f, 1.5f);
            var t = Scrie(chenar.rectTransform, text, 26f * k, Maro, TextAlignmentOptions.TopLeft);
            hText = t.GetPreferredValues(text, lat - 2f * 18f * k, 200f).y + 2f;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(lat - 2f * 18f * k, hText), new Vector2(18f * k, -14f * k));
            float h = 14f * k + hText + 8f + 40f + 14f * k;
            Ui.Pune(chenar.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, h), new Vector2(pad, -y));
            bool incape = Rucsacul.Incape(id, cate) > 0;
            var ia = PanouMic.Buton(chenar.rectTransform, "Ia-l", new Vector2(90f, 40f), 31f * k, m_Ui.tema.font);
            Ui.Pune(ia, Vector2.up, Vector2.up, new Vector2(90f, 40f), new Vector2(18f * k, -(14f * k + hText + 8f)));
            if (incape) LaMouse.Pe(ia.gameObject).clic += () =>
            {
                Rucsacul.IaDeLuat(id);
                if (Rucsacul.DeLuat.Any(x => x.id == id)) Toast("Tot nu e loc.");
                Refa();
            };
            else ia.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.45f);
            var lasa = PanouMic.Buton(chenar.rectTransform, "Lasă-l", new Vector2(100f, 40f), 31f * k, m_Ui.tema.font);
            Ui.Pune(lasa, Vector2.up, Vector2.up, new Vector2(100f, 40f), new Vector2(18f * k + 98f, -(14f * k + hText + 8f)));
            LaMouse.Pe(lasa.gameObject).clic += () => { Rucsacul.LasaDeLuat(id); Refa(); };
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
