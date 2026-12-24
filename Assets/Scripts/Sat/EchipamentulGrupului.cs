using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Each one's gear, in a window of its own (asked by the author: as Vale's in Act 1, with drag and drop, the
    /// character in an A-pose; not a page of the book; free hand at the design). In the middle he stands on the velvet,
    /// in the thin gold frame, and round him his five places (the head, the coat, the weapon, the trousers, the second
    /// hand), each joined by a thin gold line to where it sits on him. On the right, the group's backpack: a piece is
    /// dragged onto its place (the places it fits glow), or back into the backpack; a click does the same. Under it,
    /// the hunter's set. Opened from "Echipamentul lui" in the book or from the inventory: then "Înapoi" goes back there
    /// (asked by the author); otherwise "Închide". Esc and a click beside it do the same. While it is open, the walk waits.
    /// </summary>
    public partial class EchipamentulGrupului : MonoBehaviour
    {
        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);
        static Color Verde => new Color(0.55f, 0.95f, 0.45f);
        static Color Rosu => new Color(1f, 0.45f, 0.36f);
        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        /// <summary>The window is open somewhere (the walk waits, Esc closes it).</summary>
        public static bool Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = false;

        TemaInterfata m_Tema;
        InterfataSat m_Ui;
        Forme m_Forme;
        RectTransform m_Panou, m_Continut;
        Grupul.Membru m_Ales;
        TextMeshProUGUI m_ButonText;

        /// <summary>Where "Înapoi" goes (the book, the inventory); null: "Închide".</summary>
        public Action Inapoi { get; private set; }

        public static EchipamentulGrupului Creeaza(InterfataSat ui, RectTransform canvas, TemaInterfata tema)
        {
            var root = Ui.Nou("Echipamentul", canvas);
            Ui.Umple(root);
            var e = root.gameObject.AddComponent<EchipamentulGrupului>();
            e.m_Ui = ui;
            e.m_Tema = tema;
            e.m_Forme = new Forme();
            MiniGrila.Chenar = tema.celula;
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.35f));   // over the blurred screen
            Ui.Umple(umbra.rectTransform, -10f, -10f);
            LaMouse.Pe(umbra.gameObject).clic = () => e.Iesi();
            e.Construieste();
            root.gameObject.SetActive(false);
            return e;
        }

        public bool Activ => gameObject.activeSelf;

        void Construieste()
        {
            var f = Ui.Imagine("Panou", transform, m_Tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.1f;
            m_Panou = f.rectTransform;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1440f, 812f), new Vector2(0f, -36f));
            var b = Ui.Imagine("Banda", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1.5f;
            b.raycastTarget = false;
            Ui.Pune(b.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(390f, 62f), Vector2.zero);
            // the letters 15% smaller, the band as it was (asked by the author)
            var t = Ui.Umbra(Ui.Text("Titlu", b.rectTransform, "Echipament", 25.5f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            Ui.Umple(t.rectTransform, 70f, 6f);
            m_Continut = Ui.Nou("Continut", m_Panou);
            Ui.Umple(m_Continut);
            // "Închide" (or "Înapoi", to the window it was opened from), on Act 1's wooden plaque (Benzi)
            var inchide = Benzi.Buton(Benzi.Fel.Inchide, m_Panou, m_Tema, "Închide", Iesi, litera: 20f, margine: 40f, nume: "Inchide");
            Ui.Pune(inchide.rt, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(200f, 52f), new Vector2(-30f, 24f));
            m_ButonText = inchide.text;
        }

        /// <summary>Opens the window on one of the group (or the last one), with where "Înapoi" goes (null:
        /// "Închide"), or closes it.</summary>
        public void Arata(bool da, Grupul.Membru pe = null, Action inapoi = null)
        {
            gameObject.SetActive(da);
            Deschis = da;
            RenuntaTras();
            if (!da)
            {
                m_Dulap?.Fisa(null, null);
                m_Dulap?.FaraToast();
                m_Ui.Fisa(null, null);
                return;
            }
            Inapoi = inapoi;
            m_ButonText.text = inapoi != null ? "‹ Înapoi" : "Închide";
            // on Act 1's cabinet; or, with it off (F2), in the navy window it had before
            m_PeDulap = Dulapul.Pornit;
            m_Panou.gameObject.SetActive(!m_PeDulap);
            if (m_PeDulap && m_Dulap == null) m_Dulap = new Dulapul(m_Ui, (RectTransform)transform);
            if (m_Dulap != null) m_Dulap.scena.gameObject.SetActive(m_PeDulap);
            transform.SetAsLastSibling();
            if (pe != null) m_Ales = pe;
            if (m_Ales == null || !Grupul.Membri.Contains(m_Ales)) m_Ales = Grupul.Membri.FirstOrDefault(x => x.fisa != null);
            Reface();
        }

        void OnDisable()
        {
            Deschis = false;
            RenuntaTras();
        }

        /// <summary>"Înapoi" (to the window it was opened from) or "Închide"; while a piece is dragged, only lets it go.</summary>
        public void Iesi()
        {
            if (m_Tras != null)
            {
                RenuntaTras();
                Reface();
                return;
            }
            var inapoi = Inapoi;
            Inapoi = null;
            if (inapoi != null) inapoi();   // the window opened closes this one, over the same blurred screen
            else Arata(false);
        }

        void Reface()
        {
            if (m_PeDulap)
            {
                RefacePeDulap();
                return;
            }
            foreach (Transform c in m_Continut) Destroy(c.gameObject);
            m_Locuri.Clear();
            Stanga();
            Dreapta();
        }

        TextMeshProUGUI Text(string s, float marime, Color c, Vector2 pos, Vector2 size, TextAlignmentOptions al, bool titlu = false)
        {
            var t = Ui.Text("Text", m_Continut, s, marime, c, al, titlu ? m_Tema.FontTitlu : m_Tema.font);
            t.richText = true;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, size, pos);
            return t;
        }

        // ---------------------------------------------------------------- him, and his places

        // where on the A-pose each place points (parts of the picture, from its top left)
        static readonly Dictionary<Echipamentul.Loc, Vector2> k_PeCorp = new Dictionary<Echipamentul.Loc, Vector2>
        {
            [Echipamentul.Loc.Cap] = new Vector2(0.5f, 0.07f),
            [Echipamentul.Loc.Haina] = new Vector2(0.6f, 0.3f),
            [Echipamentul.Loc.Arma] = new Vector2(0.08f, 0.47f),
            [Echipamentul.Loc.Pantaloni] = new Vector2(0.42f, 0.66f),
            [Echipamentul.Loc.Mana] = new Vector2(0.92f, 0.47f),
        };

        // the places round him: the head, the weapon and the trousers on the left; the coat (asked by the author) and
        // the second hand on the right
        static readonly Dictionary<Echipamentul.Loc, Vector2> k_Locuri = new Dictionary<Echipamentul.Loc, Vector2>
        {
            [Echipamentul.Loc.Cap] = new Vector2(64f, -160f),
            [Echipamentul.Loc.Haina] = new Vector2(600f, -232f),
            [Echipamentul.Loc.Arma] = new Vector2(64f, -372f),
            [Echipamentul.Loc.Pantaloni] = new Vector2(64f, -572f),
            [Echipamentul.Loc.Mana] = new Vector2(600f, -440f),
        };

        // how tall each one is, from the tallest (asked by the author: Elian the tallest, Vale a very little shorter,
        // Finn almost as Vale)
        static float Statura(string nume) => nume switch { "Fratele Elian" => 1f, "Vale" => 0.975f, "Finn" => 0.965f, "Roderick" => 0.985f, "Bram" => 0.9f, _ => 0.95f };

        static string Apoza(string nume) => nume switch { "Vale" => "ApozaVale", "Fratele Elian" => "ApozaElian", "Finn" => "ApozaFinn", "Roderick" => "ApozaRoderick", "Bram" => "ApozaBram", _ => null };

        static Sprite Apoza(FisaLuptator f)
        {
            string nume = Apoza(f.nume);
            var s = nume != null ? Resources.Load<Sprite>("Echipament/" + nume) : null;
            return s != null ? s : f.imagini != null && f.imagini.stat?.sprite != null ? f.imagini.stat.sprite : f.portret;
        }

        readonly List<(Image img, Echipamentul.Loc loc)> m_Locuri = new List<(Image, Echipamentul.Loc)>();

        void Stanga()
        {
            // the group's faces, to choose whose gear
            var membri = Grupul.Membri.Where(x => x.fisa != null).ToList();
            float pas = Medalion.Latime(52f, true) + 70f;
            float start = 380f - (membri.Count - 1) * pas / 2f;
            for (int i = 0; i < membri.Count; i++)
            {
                var mb = membri[i];
                var med = Medalion.Creeaza(m_Continut, m_Tema, m_Forme, 52f, false, true);
                med.ArataMembru(mb);
                med.Marcheaza(mb == m_Ales ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(52f, 52f), new Vector2(start + i * pas, -66f));
                LaMouse.Pe(med.transform.Find("Fond").gameObject).clic = () => { m_Ales = mb; Reface(); };
            }
            var m = m_Ales;
            var f = m?.fisa;
            if (f == null) return;

            // he stands in the middle, on the velvet, in the thin gold frame; all three at one measure, so each is as
            // tall as he is beside the others
            const float x0 = 206f, y0 = -122f, w = 340f, h = 580f;
            var corp = Corpul(membri, f, x0, y0, w, h);

            // the five places, joined to where they sit on him by a thin gold line
            foreach (Echipamentul.Loc loc in Enum.GetValues(typeof(Echipamentul.Loc)))
            {
                var poz = k_Locuri[loc];
                const float s = 86f;
                Linie(new Vector2(poz.x + (poz.x < x0 ? s : 0f), poz.y - s / 2f), PeCorp(corp, loc));
                var c = Caseta(poz, s, Echipamentul.Purtat(m, loc), loc);
                m_Locuri.Add((c, loc));
                Text(Echipamentul.NumeLoc[(int)loc], 15f, Stins, new Vector2(poz.x - 20f, poz.y - s - 2f), new Vector2(s + 40f, 22f), TextAlignmentOptions.Center);
            }

            // his armour
            int ech = Echipamentul.Armura(m);
            Text($"<b>Armura</b> {f.ArmuraCuNivel}{(ech > 0 ? $" <color=#{Hex(Verde)}>+{ech} din echipament</color>" : "")} · <i>{f.numeArmura}</i>",
                 17f, Crem, new Vector2(64f, -716f), new Vector2(660f, 56f), TextAlignmentOptions.TopLeft);

            var linie = Ui.Imagine("Despartitor", m_Continut, null, new Color(1f, 0.84f, 0.5f, 0.35f));
            linie.raycastTarget = false;
            Ui.Pune(linie.rectTransform, Vector2.up, Vector2.up, new Vector2(2f, 660f), new Vector2(752f, -60f));
        }

        // where a place is on him
        static Vector2 PeCorp(Rect corp, Echipamentul.Loc loc) => new Vector2(corp.x + k_PeCorp[loc].x * corp.width, corp.y - k_PeCorp[loc].y * corp.height);

        /// <summary>He, on the velvet, in the thin gold frame at (x0, y0), y upwards; where he stands in it. All of the
        /// group at one measure. Who has no A-pose is shown by his drawing from the fight.</summary>
        Rect Corpul(List<Grupul.Membru> membri, FisaLuptator f, float x0, float y0, float w, float h)
        {
            var scena = Rama(new Vector2(x0, y0), new Vector2(w, h));
            var sp = Apoza(f);
            Rect corp = new Rect(x0 + 20f, y0 - 20f, w - 40f, h - 40f);
            if (sp != null)
            {
                float hMax = h - 14f - 46f;
                foreach (var alt in membri)
                {
                    var sa = Apoza(alt.fisa);
                    if (sa != null) hMax = Mathf.Min(hMax, (w - 30f) / (sa.rect.width / sa.rect.height) / Statura(alt.fisa.nume));
                }
                float ph = hMax * Statura(f.nume), pw = ph * sp.rect.width / sp.rect.height;
                // he stands on the ground: a pool of warm light, and his short shadow under his feet
                var lumina = Ui.Imagine("Lumina", scena, m_Forme.pata, new Color(1f, 0.84f, 0.58f, 0.3f));
                lumina.raycastTarget = false;
                Ui.Pune(lumina.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(w * 0.95f, 64f), new Vector2(0f, 26f));
                var umbra = Ui.Imagine("Umbra", scena, m_Forme.pata, new Color(0f, 0f, 0f, 0.85f));
                umbra.raycastTarget = false;
                Ui.Pune(umbra.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(pw * 0.8f, 22f), new Vector2(0f, 24f));
                var p = Ui.Imagine("Apoza", scena, sp);
                p.raycastTarget = false;
                Ui.Pune(p.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(pw, ph), new Vector2(0f, 22f));
                corp = new Rect(x0 + 7f + (w - 14f - pw) / 2f, y0 - 7f - (h - 14f - 22f - ph), pw, ph);
            }
            return corp;
        }

        // ---------------------------------------------------------------- the backpack and the set

        TextMeshProUGUI m_Mesaj;

        void Dreapta()
        {
            var m = m_Ales;
            if (m?.fisa == null) return;
            const float x0 = 790f;
            Text("Rucsacul grupului", 22f, Auriu, new Vector2(x0, -48f), new Vector2(560f, 32f), TextAlignmentOptions.TopLeft, true);
            Text($"<i>Trage o piesă pe locul ei, la {m.fisa.nume.Replace("Fratele ", "")}; înapoi, trage-o în rucsac. Sau un clic.</i>", 16f, Stins,
                 new Vector2(x0, -82f), new Vector2(600f, 30f), TextAlignmentOptions.TopLeft);
            var rucsac = Ui.Imagine("Rucsac", m_Continut, null, new Color(0f, 0f, 0f, 0.18f));
            Ui.Pune(rucsac.rectTransform, Vector2.up, Vector2.up, new Vector2(486f, 356f), new Vector2(x0 - 10f, -114f));
            rucsac.gameObject.AddComponent<TintaPiesa>();   // a drop on it: back into the backpack
            var piese = Echipamentul.Rucsac;
            for (int i = 0; i < 12; i++)
                Caseta(new Vector2(x0 + (i % 4) * 120f, -126f - (i / 4) * 116f), 100f, i < piese.Count ? piese[i] : null, null);

            // the hunter's set: its three pieces, those he wears ticked, and what the whole set gives
            var nume = new[] { "Căciulă de blană", "Mantie de lână", "Pantaloni de piele" };
            var ic = new[] { "Caciula", "Mantie", "PantaloniPiele" };
            Text(Echipamentul.SetVanator, 21f, Auriu, new Vector2(x0, -496f), new Vector2(560f, 30f), TextAlignmentOptions.TopLeft, true);
            for (int k = 0; k < 3; k++)
            {
                bool are = Echipamentul.Poarta(m, Echipamentul.PieseSetVanator[k]);
                var im = Ui.Imagine("Set", m_Continut, Resources.Load<Sprite>("Echipament/" + ic[k]), are ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.45f));
                im.preserveAspect = true;
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(56f, 56f), new Vector2(x0 + k * 196f, -536f));
                Text($"{(are ? $"<color=#{Hex(Verde)}>✓</color> " : "")}{nume[k]}", 16f, are ? Crem : Stins, new Vector2(x0 + 62f + k * 196f, -548f), new Vector2(130f, 44f), TextAlignmentOptions.TopLeft);
            }
            bool tot = Echipamentul.AreSetul(m);
            Text(tot ? $"<color=#{Hex(Verde)}><b>Setul întreg: +{Echipamentul.BonusSet} armură.</b></color>"
                     : $"Cu toate trei: +{Echipamentul.BonusSet} armură.",
                 17f, Crem, new Vector2(x0, -606f), new Vector2(600f, 48f), TextAlignmentOptions.TopLeft);
            m_Mesaj = Text("", 16f, Rosu, new Vector2(x0, -690f), new Vector2(380f, 44f), TextAlignmentOptions.TopLeft);
        }

        // ---------------------------------------------------------------- pieces

        /// <summary>The velvet backdrop, the picture cut to the frame's opening, the thin gold frame on top.</summary>
        RectTransform Rama(Vector2 pos, Vector2 marime)
        {
            var c = Ui.Nou("Rama", m_PeDulap ? m_Dulap.scena : m_Continut);
            Ui.Pune(c, Vector2.up, Vector2.up, marime, pos);
            var interior = Ui.Nou("Interior", c);
            Ui.Umple(interior, 7f, 7f);
            interior.gameObject.AddComponent<RectMask2D>();
            var fond = Ui.Imagine("Fond", interior, m_Tema.fundalPortret, m_Tema.fundalPortret != null ? Color.white : new Color(0.1f, 0.12f, 0.22f));
            fond.raycastTarget = false;
            var fit = fond.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 0.75f;
            var continut = Ui.Nou("Continut", interior);
            Ui.Umple(continut);
            var r = Ui.Imagine("Chenar", c, m_Tema.ramaAbilitate != null ? m_Tema.ramaAbilitate : m_Tema.rama);
            r.type = Image.Type.Sliced;
            r.pixelsPerUnitMultiplier = 4f;
            r.raycastTarget = false;
            Ui.Umple(r.rectTransform);
            return continut;
        }

        void Linie(Vector2 a, Vector2 b)
        {
            var d = b - a;
            var pe = m_PeDulap ? m_Dulap.scena : m_Continut;
            var l = Ui.Imagine("Linie", pe, null, new Color(1f, 0.8f, 0.4f, 0.7f));
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(d.magnitude, 1.6f), a);
            l.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            var cap = Ui.Imagine("Capat", pe, m_Forme.disc, new Color(1f, 0.82f, 0.42f, 0.95f));
            cap.raycastTarget = false;
            Ui.Pune(cap.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(7f, 7f), b);
        }

        static Color Gol => new Color(0.5f, 0.45f, 0.4f);

        // a box (one of his places, or of the backpack) with its piece, which can be dragged
        Image Caseta(Vector2 poz, float s, Echipamentul.Piesa p, Echipamentul.Loc? loc)
        {
            var fund = Ui.Imagine("Fund", m_Continut, null, new Color(0f, 0f, 0f, p == null ? 0.75f : 0.4f));
            fund.raycastTarget = false;
            Ui.Pune(fund.rectTransform, Vector2.up, Vector2.up, new Vector2(s - 10f, s - 10f), poz + new Vector2(5f, -5f));
            var c = Ui.Imagine("Caseta", m_Continut, m_Tema.ramaAbilitate, p == null ? Gol : Color.white);
            Ui.Pune(c.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(s, s), poz + new Vector2(s / 2f, -s / 2f));
            var tinta = c.gameObject.AddComponent<TintaPiesa>();
            tinta.loc = loc;
            Sprite sp = p == null ? null : p.fixa && m_Ales?.fisa != null ? m_Ales.fisa.arma : p.Sprite;
            if (sp != null)
            {
                var ic = Ui.Imagine("Iconita", c.rectTransform, sp);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, s * 0.13f, s * 0.13f);
            }
            var lm = p != null ? LaMouse.Buton(c.gameObject, 1.06f) : LaMouse.Pe(c.gameObject);
            lm.intra = () =>
            {
                if (m_Tras != null) return;
                c.color = p == null ? new Color(0.65f, 0.6f, 0.55f) : new Color(1.2f, 1.15f, 1.05f);
                var (titlu, text) = TextCaseta(p, loc);
                if (titlu != null) m_Ui.Fisa(titlu, text);
            };
            lm.iese = () => { c.color = p == null ? Gol : Color.white; m_Ui.Fisa(null, null); };
            // a click: on him, it goes to the backpack; in the backpack, onto him
            lm.clic = () => ClicCaseta(p, loc);
            FaDeTras(c, p, loc, sp);
            return c;
        }

        // the card of a box: the piece in it, or what the empty place is for
        static (string titlu, string text) TextCaseta(Echipamentul.Piesa p, Echipamentul.Loc? loc)
        {
            if (p != null)
                return (p.nume, (p.armura > 0 ? $"+{p.armura} armură. " : "") + p.descriere + (p.set != null ? $"\n<i>Din „{p.set}”.</i>" : "") +
                                (p.fixa ? "\n<i>Nu se schimbă aici.</i>" : loc.HasValue ? "\n<i>Trage-o în rucsac, sau un clic, ca s-o scoți.</i>" : $"\n<i>Locul ei: {Echipamentul.NumeLoc[(int)p.loc].ToLowerInvariant()}. Trage-o acolo, sau un clic.</i>"));
            return loc.HasValue ? (Echipamentul.NumeLoc[(int)loc.Value], "Gol. Trage aici o piesă din rucsac.") : (null, null);
        }

        void ClicCaseta(Echipamentul.Piesa p, Echipamentul.Loc? loc)
        {
            if (p == null || p.fixa || m_Tras != null) return;
            bool ok = loc.HasValue ? Echipamentul.Scoate(m_Ales, loc.Value) : Echipamentul.Pune(m_Ales, p, p.loc);
            m_Ui.Fisa(null, null);
            if (ok) Reface();
        }

        void FaDeTras(Image c, Echipamentul.Piesa p, Echipamentul.Loc? loc, Sprite sp)
        {
            if (p == null || p.fixa) return;
            var t = c.gameObject.AddComponent<TragePiesa>();
            t.fereastra = this;
            t.piesa = p;
            t.din = loc;
            t.sprite = sp;
        }

        // ---------------------------------------------------------------- drag and drop

        Image m_Fantoma;
        TragePiesa m_Tras;

        // the dragged piece goes back where it was, and nothing of it stays on the screen
        void RenuntaTras()
        {
            if (m_Fantoma != null) Destroy(m_Fantoma.gameObject);
            m_Fantoma = null;
            m_Tras = null;
        }

        internal void IncepeTras(TragePiesa t, PointerEventData e)
        {
            RenuntaTras();
            m_Tras = t;
            m_Ui.Fisa(null, null);
            m_Dulap?.Fisa(null, null);
            m_Fantoma = Ui.Imagine("Fantoma", transform, t.sprite, new Color(1f, 1f, 1f, 0.9f));
            m_Fantoma.preserveAspect = true;
            m_Fantoma.raycastTarget = false;
            m_Fantoma.rectTransform.sizeDelta = new Vector2(84f, 84f);
            m_Fantoma.transform.SetAsLastSibling();
            // the places it fits glow gold, the others dim
            if (m_PeDulap) LumineazaLocurile(t.piesa.loc);
            else foreach (var (img, loc) in m_Locuri)
                img.color = loc == t.piesa.loc ? new Color(1.45f, 1.25f, 0.7f) : new Color(0.45f, 0.42f, 0.4f);
            Trage(e);
        }

        internal void Trage(PointerEventData e)
        {
            if (m_Fantoma == null) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, e.position, e.pressEventCamera, out var p);
            m_Fantoma.rectTransform.anchoredPosition = p;
        }

        internal void LasaTras(PointerEventData e)
        {
            var t = m_Tras;
            RenuntaTras();
            if (t == null) return;
            var go = e.pointerCurrentRaycast.gameObject;
            var tinta = go != null ? go.GetComponentInParent<TintaPiesa>() : null;
            string mesaj = "";
            if (tinta != null)
            {
                if (tinta.loc.HasValue)
                {
                    if (tinta.loc.Value != t.piesa.loc) mesaj = $"„{t.piesa.nume}” nu se poartă acolo. Locul potrivit: {Echipamentul.NumeLoc[(int)t.piesa.loc].ToLowerInvariant()}.";
                    else Echipamentul.Pune(m_Ales, t.piesa, tinta.loc.Value);
                }
                else if (t.din.HasValue) Echipamentul.Scoate(m_Ales, t.din.Value);
            }
            Reface();
            if (mesaj.Length == 0) return;
            if (m_PeDulap) m_Dulap.Toast(mesaj);
            else if (m_Mesaj != null) m_Mesaj.text = mesaj;
        }
    }

    /// <summary>A piece of gear that can be dragged (onto one of his places, or back into the backpack).</summary>
    public class TragePiesa : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public EchipamentulGrupului fereastra;
        public Echipamentul.Piesa piesa;
        public Echipamentul.Loc? din;   // where he wears it (null = in the backpack)
        public Sprite sprite;

        public void OnBeginDrag(PointerEventData e) => fereastra.IncepeTras(this, e);
        public void OnDrag(PointerEventData e) => fereastra.Trage(e);
        public void OnEndDrag(PointerEventData e) => fereastra.LasaTras(e);
    }

    /// <summary>Where a dragged piece can be let go: one of his places, or the backpack (null).</summary>
    public class TintaPiesa : MonoBehaviour
    {
        public Echipamentul.Loc? loc;
    }
}
