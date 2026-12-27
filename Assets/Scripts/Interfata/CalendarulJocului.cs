using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lumina;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The calendar behind the clock (asked by the author, 27 December 2026): a month to a page, with its drawing and its saying at
    /// the left; the days on which something happened show it as a small painting with a gilded diamond, today is a tile of blue
    /// velvet, the days to come are empty. A click on a painting opens it large, with its title, its date and a few words, and the
    /// arrows go to what happened before and after it. The arrows of the title, the wheel and the arrow keys turn the months and the
    /// years; "Prologul" and "Actul 1", on the frame, go straight to the old years (again: to that chapter's next month).
    /// The words and the pictures are in Resources/Calendar (Tools/img/calendar.py, Tools/unity/CalendarBuilder.cs). A picture is read
    /// from the disk when it is shown and let go right after; when the calendar closes nothing of it stays in memory.
    /// </summary>
    public class CalendarulJocului : MonoBehaviour
    {
        // the page's picture (Surse/Interfata/calendar/arta/pagina_calendar.json): everything on it is measured in its pixels, from the top left
        const float k_Lat = 2688f, k_Inalt = 1520f, k_Scara = 0.69f;
        const float k_GrilaX = 1012f, k_GrilaY = 392f, k_GrilaLat = 1456f, k_GrilaInalt = 864f, k_Col = k_GrilaLat / 7f;
        const float k_Repeta = 0.45f, k_Pas = 0.13f;   // a key held down: the next page after so long, then at every so much

        static readonly Color k_Aur = new Color(0.957f, 0.816f, 0.494f), k_Rama = new Color(0.8f, 0.59f, 0.27f), k_RamaAprinsa = new Color(1f, 0.85f, 0.5f);
        static readonly Color k_Cerneala = new Color(0.24f, 0.15f, 0.08f), k_Duminica = new Color(0.55f, 0.16f, 0.09f), k_Inchis = new Color(0.1f, 0.06f, 0.03f);

        // ---------------------------------------------------------------- what happened

        [Serializable]
        class Eveniment
        {
            public string id, capitol, an_text, titlu, text;
            public int an, luna, zi;

            public string Data => !string.IsNullOrEmpty(an_text) ? an_text : $"{Calendar.ZileSaptamana[Calendar.ZiDinSaptamana(an, luna, zi)]}, {zi} {Calendar.Luni[luna - 1]} {an}";
            public int Luna => CalendarulJocului.Luna(an, luna);
        }

        [Serializable] class Cronologie { public Eveniment[] evenimente; }
        [Serializable] class LunaAnului { public string nume, vorba; }
        [Serializable] class Lunile { public LunaAnului[] luni; }

        // the months counted in a row, from the year 0 (the old years are before it)
        static int Luna(int an, int luna) => an * 12 + luna - 1;

        // ---------------------------------------------------------------- opening

        TemaInterfata m_Tema;
        TMP_FontAsset m_Titluri;
        Forme m_Forme;
        CanvasGroup m_Tot;
        RectTransform m_Pagina;
        Eveniment[] m_Ev;
        LunaAnului[] m_Vorbe;
        (int an, int luna, int zi) m_Azi;
        int m_Prima, m_Ultima, m_Care;         // the first and the last month there is, the one on the page
        readonly Dictionary<string, Texture2D> m_Citite = new Dictionary<string, Texture2D>();

        /// <summary>Opens it on the month of that day of the game (null: something else is open).</summary>
        public static CalendarulJocului Arata(RectTransform panza, TemaInterfata tema, int ziJoc)
        {
            if (!Ferestre.SePoateDeschide) return null;
            var root = Ui.Nou("Calendarul", panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var c = root.gameObject.AddComponent<CalendarulJocului>();
            c.m_Tema = tema;
            c.m_Azi = Calendar.Ziua(ziJoc);
            c.Construieste();
            c.Pune(Luna(c.m_Azi.an, c.m_Azi.luna));
            return c;
        }

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        public void Inchide()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            foreach (var t in m_Citite.Values)
                if (t != null) Resources.UnloadAsset(t);
            m_Citite.Clear();
        }

        // a picture of Resources/Calendar, kept till Lasa or till the calendar closes
        Texture2D Citeste(string nume)
        {
            if (m_Citite.TryGetValue(nume, out var t) && t != null) return t;
            t = Resources.Load<Texture2D>("Calendar/" + nume);
            if (t == null) Debug.LogError($"Resources/Calendar/{nume} is not there: Tools/img/calendar.py");
            return m_Citite[nume] = t;
        }

        void Lasa(string nume)
        {
            if (!m_Citite.TryGetValue(nume, out var t)) return;
            m_Citite.Remove(nume);
            if (t != null) Resources.UnloadAsset(t);
        }

        static RawImage Poza(string nume, Transform parinte, Texture t)
        {
            var im = Ui.Nou(nume, parinte).gameObject.AddComponent<RawImage>();
            im.texture = t;
            im.raycastTarget = false;
            return im;
        }

        // at a place of the page, in its pixels, from the top left
        static T La<T>(T ce, float x, float y, float w, float h) where T : Graphic
        {
            La(ce.rectTransform, x, y, w, h);
            return ce;
        }

        static void La(RectTransform rt, float x, float y, float w, float h) => Ui.Pune(rt, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2(x + w / 2f, -y - h / 2f));

        TextMeshProUGUI Scrie(Transform unde, string nume, string text, float marime, Color c, TMP_FontAsset font = null)
        {
            var t = Ui.Text(nume, unde, text, marime, c, TextAlignmentOptions.Center, font != null ? font : m_Tema.font);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        // ---------------------------------------------------------------- the page

        RectTransform m_Foaia;                 // what changes with the month
        CanvasGroup m_FoaiaG;
        TextMeshProUGUI m_Titlu, m_AnulVechi, m_Vorba;
        RawImage m_Desen;
        CanvasGroup m_LunaInapoi, m_LunaInainte, m_AnInapoi, m_AnInainte;
        AudioSource m_Difuzor;
        AudioClip m_SunetFoaie;
        float m_Deschis, m_Intoarsa, m_Incotro, m_Rotita, m_SunatLa = -1f;

        void Construieste()
        {
            m_Titluri = FonturiActul1.CinzelGros(m_Tema.FontTitlu);
            m_Forme = new Forme();
            m_Ev = JsonUtility.FromJson<Cronologie>(Resources.Load<TextAsset>("Calendar/cronologie").text).evenimente;
            m_Vorbe = JsonUtility.FromJson<Lunile>(Resources.Load<TextAsset>("Calendar/luni").text).luni;
            // (nothing of the days to come)
            m_Ev = m_Ev.Where(e => (e.an, e.luna, e.zi).CompareTo(m_Azi) <= 0).ToArray();
            m_Prima = Luna(m_Ev.Length > 0 ? Mathf.Min(m_Ev[0].an, m_Azi.an) : m_Azi.an, 1);
            m_Ultima = Luna(m_Azi.an, 12);

            m_Tot = gameObject.AddComponent<CanvasGroup>();
            var umbra = Ui.Imagine("Umbra", transform, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.78f)));
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            LaMouse.Pe(umbra.gameObject).clic = () => { if (Ferestre.Aude(this)) Inchide(); };

            var pag = Poza("Pagina", transform, Citeste("pagina"));
            m_Pagina = pag.rectTransform;
            Ui.Pune(m_Pagina, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_Lat, k_Inalt), Vector2.zero);
            m_Pagina.localScale = Vector3.one * k_Scara;
            // (the page takes its own clicks: only one beside it closes the calendar)
            var prinde = La(Ui.Imagine("Prinde", m_Pagina, null, Color.clear), 40f, 60f, k_Lat - 80f, k_Inalt - 90f);
            LaMouse.Pe(prinde.gameObject);

            m_Titlu = Ui.Umbra(La(Scrie(m_Pagina, "Titlu", "", 68f, k_Aur, m_Titluri), 1430f, 112f, 520f, 150f), 1f);
            m_AnulVechi = Ui.Umbra(La(Scrie(m_Pagina, "Anul vechi", "", 38f, new Color(0.93f, 0.86f, 0.7f)), 1390f, 193f, 600f, 50f), 1f);
            m_LunaInapoi = Sageata("Luna dinainte", false, false, 1396f, () => Intoarce(-1));
            m_LunaInainte = Sageata("Luna de după", false, true, 1984f, () => Intoarce(1));
            m_AnInapoi = Sageata("Anul dinainte", true, false, 1316f, () => Intoarce(-12));
            m_AnInainte = Sageata("Anul de după", true, true, 2064f, () => Intoarce(12));

            for (int i = 0; i < 7; i++)
                La(Scrie(m_Pagina, Calendar.ZileSaptamana[i], Calendar.ZileSaptamana[i], 35f, i == 6 ? k_Duminica : k_Cerneala), k_GrilaX + i * k_Col, 336f, k_Col, 48f);

            m_Foaia = Ui.Nou("Foaia", m_Pagina);
            Ui.Umple(m_Foaia);
            m_FoaiaG = m_Foaia.gameObject.AddComponent<CanvasGroup>();

            Capitolul("Prologul", "Prolog", 590f);
            Capitolul("Actul 1", "Actul 1", 2102f);

            // the way out, a stud of the frame's corner (as Esc, the right button and a click beside the page)
            var x = La(Ui.Imagine("Închide", m_Pagina, m_Forme.disc, k_Inchis), 2532f, 74f, 84f, 84f);
            var inel = Ui.Imagine("Inel", x.transform, m_Forme.canal, k_Rama);
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform);
            for (int i = 0; i < 2; i++)
            {
                var l = Ui.Imagine("Linie", x.transform, null, k_Aur);
                l.raycastTarget = false;
                Ui.Pune(l.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40f, 6f), Vector2.zero);
                l.rectTransform.localEulerAngles = new Vector3(0f, 0f, i == 0 ? 45f : -45f);
            }
            var lx = LaMouse.Buton(x.gameObject, 1.1f);
            lx.intra = () => inel.color = k_RamaAprinsa;
            lx.iese = () => inel.color = k_Rama;
            lx.clic = () => { if (Ferestre.Aude(this)) Inchide(); };

            m_SunetFoaie = Resources.Load<AudioClip>("Calendar/foaie");
            m_Deschis = Time.unscaledTime;
            m_Tot.alpha = 0f;
        }

        // a gilded arrow of the title: one head for a month, two for a year
        CanvasGroup Sageata(string nume, bool an, bool dreapta, float mijloc, Action clic)
        {
            float w = (an ? 176f : 124f) * 0.47f, h = 148f * 0.47f;
            var im = Poza(nume, m_Pagina, Citeste(an ? "sageata_an" : "sageata"));
            La(im, mijloc - w / 2f, 187f - h / 2f, w, h);
            im.raycastTarget = true;
            if (!dreapta) im.uvRect = new Rect(1f, 0f, -1f, 1f);
            var c = im.color = new Color(0.9f, 0.86f, 0.8f);
            var g = im.gameObject.AddComponent<CanvasGroup>();
            var lm = LaMouse.Buton(im.gameObject, 1.14f);
            lm.intra = () => im.color = Color.white;
            lm.iese = () => im.color = c;
            lm.clic = () => { if (Ferestre.Aude(this)) clic(); };
            return g;
        }

        // a plate on the foot of the frame: straight to a chapter, and from a month of its own to its next one
        void Capitolul(string text, string capitol, float mijloc)
        {
            var luni = m_Ev.Where(e => e.capitol == capitol).Select(e => e.Luna).Distinct().ToList();
            if (luni.Count == 0) return;
            var im = La(Ui.Imagine(text, m_Pagina, FonturiActul1.Piesa("ui_hud_placuta")), mijloc - 200f, 1352f, 400f, 104f);
            var t = Ui.Umbra(Scrie(im.transform, "Text", text, 42f, k_Aur, m_Titluri), 1f);
            Ui.Umple(t.rectTransform);
            var stins = im.color = new Color(0.9f, 0.86f, 0.82f);
            var lm = LaMouse.Buton(im.gameObject, 1.05f);
            lm.intra = () => { im.color = Color.white; t.color = new Color(1f, 0.94f, 0.76f); };
            lm.iese = () => { im.color = stins; t.color = k_Aur; };
            lm.clic = () =>
            {
                if (Ferestre.Aude(this)) Du(luni[(luni.IndexOf(m_Care) + 1) % luni.Count]);
            };
        }

        void Intoarce(int luni)
        {
            // a year more than there is: the first month, or the last
            Du(Mathf.Clamp(m_Care + luni, m_Prima, m_Ultima));
        }

        void Du(int luna)
        {
            if (luna == m_Care) return;
            m_Incotro = Mathf.Sign(luna - m_Care);
            m_Intoarsa = Time.unscaledTime;
            Pune(luna);
            if (m_SunetFoaie == null || Time.unscaledTime < m_SunatLa + 0.22f) return;   // (a key held down: not at every page)
            m_SunatLa = Time.unscaledTime;
            if (m_Difuzor == null) (m_Difuzor = gameObject.AddComponent<AudioSource>()).playOnAwake = false;
            m_Difuzor.pitch = UnityEngine.Random.Range(1.02f, 1.12f);
            m_Difuzor.PlayOneShot(m_SunetFoaie, 0.45f);
        }

        // ---------------------------------------------------------------- a month

        void Pune(int care)
        {
            int an = Mathf.FloorToInt(care / 12f), luna = care - an * 12 + 1;
            var aici = m_Ev.Where(e => e.an == an && e.luna == luna).ToList();
            var ramane = new HashSet<string>(aici.Select(e => "mici/" + e.id)) { "luni/" + luna };
            m_Care = care;
            for (int i = m_Foaia.childCount - 1; i >= 0; i--)
            {
                var v = m_Foaia.GetChild(i).gameObject;
                v.SetActive(false);
                Destroy(v);
            }
            foreach (var n in m_Citite.Keys.Where(n => (n.StartsWith("mici/", StringComparison.Ordinal) || n.StartsWith("luni/", StringComparison.Ordinal)) && !ramane.Contains(n)).ToList()) Lasa(n);

            string vechi = AnulVechi(an);
            m_Titlu.text = vechi == null ? $"{Calendar.Luni[luna - 1]} {an}" : Calendar.Luni[luna - 1];
            m_Titlu.fontSize = vechi == null ? 68f : 66f;
            m_Titlu.rectTransform.anchoredPosition = new Vector2(1690f, vechi == null ? -187f : -157f);
            m_AnulVechi.text = vechi ?? "";
            Stinge(m_LunaInapoi, care > m_Prima);
            Stinge(m_AnInapoi, care > m_Prima);
            Stinge(m_LunaInainte, care < m_Ultima);
            Stinge(m_AnInainte, care < m_Ultima);

            La(Poza("Desenul lunii", m_Foaia, Citeste("luni/" + luna)), 176f, 356f, 708f, 708f);
            var vorba = La(Scrie(m_Foaia, "Vorba lunii", m_Vorbe[luna - 1].vorba, 41f, k_Cerneala), 400f, 1078f, 440f, 150f);
            vorba.textWrappingMode = TextWrappingModes.Normal;
            vorba.alignment = TextAlignmentOptions.Top;
            vorba.lineSpacing = -8f;

            int prima = Calendar.ZiDinSaptamana(an, luna, 1), randuri = (prima + Calendar.ZilePeLuna + 6) / 7;
            float h = k_GrilaInalt / randuri;
            var linie = new Color(k_Cerneala.r, k_Cerneala.g, k_Cerneala.b, 0.38f);
            for (int i = 0; i <= 7; i++) Linie(k_GrilaX + i * k_Col - 1f, k_GrilaY, 2f, k_GrilaInalt);
            for (int i = 0; i <= randuri; i++) Linie(k_GrilaX, k_GrilaY + i * h - 1f, k_GrilaLat, 2f);
            void Linie(float x, float y, float w, float hl) => La(Ui.Imagine("Linie", m_Foaia, null, linie), x, y, w, hl).raycastTarget = false;

            for (int zi = 1; zi <= Calendar.ZilePeLuna; zi++)
            {
                int loc = prima + zi - 1;
                float x = k_GrilaX + loc % 7 * k_Col, y = k_GrilaY + loc / 7 * h;
                var ale = aici.Where(e => e.zi == zi).ToList();
                bool azi = (an, luna, zi) == m_Azi;
                if (ale.Count > 0) CuIntamplari(zi, ale, azi, x, y, h);
                else if (azi) Azi(zi, x, y, h);
                else
                {
                    bool vine = (an, luna, zi).CompareTo(m_Azi) > 0;
                    var c = loc % 7 == 6 ? k_Duminica : k_Cerneala;
                    c.a = vine ? 0.45f : 0.95f;
                    La(Scrie(m_Foaia, "Ziua " + zi, zi.ToString(), 38f, c), x + 8f, y + 8f, 52f, 50f);
                }
            }
        }

        static void Stinge(CanvasGroup g, bool merge)
        {
            g.alpha = merge ? 1f : 0.25f;
            g.blocksRaycasts = merge;
        }

        // the years before the count is written ("acum vreo 2000 de ani"), as the chronicle says them; null: the year has its number
        string AnulVechi(int an)
        {
            var e = m_Ev.FirstOrDefault(x => x.an == an && !string.IsNullOrEmpty(x.an_text));
            return e != null ? e.an_text : an > 0 ? null : $"acum vreo {Mathf.RoundToInt((m_Azi.an - an) / 10f) * 10} de ani";
        }

        // a day's gilded frame, a little inside its square
        RectTransform Rama(string nume, float x, float y, float h, Color c, out Image rama)
        {
            var umbra = La(Ui.Imagine("Umbra " + nume, m_Foaia, m_Forme.rotunjit, new Color(0.12f, 0.06f, 0.02f, 0.4f)), x + 3f, y + 5f, k_Col - 4f, h - 4f);
            umbra.type = Image.Type.Sliced;
            umbra.raycastTarget = false;
            rama = La(Ui.Imagine(nume, m_Foaia, null, c), x + 5f, y + 5f, k_Col - 10f, h - 10f);
            var dunga = Ui.Imagine("Dunga", rama.transform, null, k_Inchis);
            dunga.raycastTarget = false;
            Ui.Umple(dunga.rectTransform, 5f, 5f);
            return rama.rectTransform;
        }

        void CuIntamplari(int zi, List<Eveniment> ale, bool azi, float x, float y, float h)
        {
            var aici = Rama("Ziua " + zi, x, y, h, k_Rama, out var rama);
            const float marg = 7f, gol = 8f;
            float w = (k_Col - 10f - 2f * marg - gol * (ale.Count - 1)) / ale.Count, inalt = h - 10f - 2f * marg;
            for (int i = 0; i < ale.Count; i++)
            {
                if (i > 0) La(Ui.Imagine("Între ele", aici, null, k_Rama), marg + i * (w + gol) - gol / 2f - 1.5f, marg - 3f, 3f, inalt + 6f).raycastTarget = false;
                var e = ale[i];
                var t = Citeste("mici/" + e.id);
                var im = Poza(e.id, aici, t);
                La(im, marg + i * (w + gol), marg, w, inalt);
                im.raycastTarget = true;
                // its middle, in the shape of the room it has
                float plin = w / inalt / (t != null ? (float)t.width / t.height : 1f), u = Mathf.Min(1f, plin), v = Mathf.Min(1f, 1f / plin);
                im.uvRect = new Rect((1f - u) / 2f, (1f - v) / 2f, u, v);
                var stins = im.color = new Color(0.95f, 0.94f, 0.92f);
                var romb = Poza("Romb", im.transform, Citeste("romb"));
                Ui.Pune(romb.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(36f, 41f), new Vector2(-21f, 23f));
                var lm = LaMouse.Pe(im.gameObject);
                lm.intra = () => { im.color = Color.white; rama.color = k_RamaAprinsa; aici.SetAsLastSibling(); };
                lm.iese = () => { im.color = stins; rama.color = k_Rama; };
                lm.clic = () => { if (Ferestre.Aude(this)) Deschide(Array.IndexOf(m_Ev, e)); };
            }
            LaMouse.Buton(aici.gameObject, 1.05f);
            var disc = La(Ui.Imagine("Disc", aici, m_Forme.disc, new Color(k_Inchis.r, k_Inchis.g, k_Inchis.b, 0.9f)), 8f, 8f, 54f, 54f);
            disc.raycastTarget = false;
            var inel = Ui.Imagine("Inel", disc.transform, m_Forme.canal, azi ? k_RamaAprinsa : k_Rama);
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform);
            var nr = Scrie(disc.transform, "Nr", zi.ToString(), 33f, new Color(1f, 0.91f, 0.7f));
            Ui.Umple(nr.rectTransform);
            if (azi) Lumineaza(aici, rama);
        }

        // today: a tile of the ribbon's velvet, with its number in gold
        void Azi(int zi, float x, float y, float h)
        {
            var aici = Rama("Azi", x, y, h, k_RamaAprinsa, out var rama);
            rama.raycastTarget = false;
            var catifea = Ui.Imagine("Catifea", aici, m_Tema.tesatura, m_Tema.tesatura != null ? new Color(0.62f, 0.68f, 0.58f) : new Color(0.07f, 0.11f, 0.35f));
            catifea.raycastTarget = false;
            Ui.Umple(catifea.rectTransform, 7f, 7f);
            var nr = Ui.Umbra(Scrie(aici, "Nr", zi.ToString(), 82f, k_Aur, m_Titluri), 1f);
            Ui.Umple(nr.rectTransform);
            for (int i = 0; i < 2; i++)
            {
                var romb = Poza("Romb", aici, Citeste("romb"));
                Ui.Pune(romb.rectTransform, new Vector2(0.5f, i), new Vector2(0.5f, 0.5f), new Vector2(38f, 43f), Vector2.zero);
            }
            Lumineaza(aici, rama);
        }

        Image m_Halou;

        // a warm light round today, breathing
        void Lumineaza(RectTransform aici, Image rama)
        {
            rama.color = k_RamaAprinsa;
            m_Halou = Ui.Imagine("Lumina", m_Foaia, m_Forme.pata, new Color(0.86f, 0.47f, 0.04f, 0f));
            m_Halou.raycastTarget = false;
            var r = m_Halou.rectTransform;
            Ui.Pune(r, Vector2.up, new Vector2(0.5f, 0.5f), aici.sizeDelta + new Vector2(150f, 130f), aici.anchoredPosition);
            r.SetSiblingIndex(0);
        }

        // ---------------------------------------------------------------- the keys

        float m_TinutDe = -1f, m_TinutLa;
        int m_Tinut;

        // the pages turned by a key: at once, then again and again while it is held
        int DinTaste()
        {
            var k = Keyboard.current;
            if (k == null) return 0;
            int acum = k.leftArrowKey.isPressed ? -1 : k.rightArrowKey.isPressed ? 1
                     : k.upArrowKey.isPressed || k.pageUpKey.isPressed ? -12 : k.downArrowKey.isPressed || k.pageDownKey.isPressed ? 12 : 0;
            if (acum != m_Tinut)
            {
                m_Tinut = acum;
                m_TinutDe = Time.unscaledTime;
                m_TinutLa = m_TinutDe + k_Repeta;
                return acum;
            }
            if (acum == 0 || Time.unscaledTime < m_TinutLa) return 0;
            m_TinutLa = Time.unscaledTime + k_Pas;
            return acum;
        }

        void Update()
        {
            float d = Mathf.Clamp01((Time.unscaledTime - m_Deschis) / 0.22f);
            m_Tot.alpha = d;
            m_Pagina.localScale = Vector3.one * (k_Scara * Mathf.Lerp(0.965f, 1f, 1f - (1f - d) * (1f - d)));
            float f = Mathf.Clamp01((Time.unscaledTime - m_Intoarsa) / 0.26f), lin = 1f - (1f - f) * (1f - f) * (1f - f);
            m_FoaiaG.alpha = m_Incotro == 0f ? 1f : lin;
            m_Foaia.anchoredPosition = new Vector2(m_Incotro * 46f * (1f - lin), 0f);
            if (m_Halou != null) m_Halou.color = new Color(0.86f, 0.47f, 0.04f, 0.7f + 0.25f * Mathf.Sin(Time.unscaledTime * 1.9f));

            if (Ferestre.Inapoi(this))
            {
                Inchide();
                return;
            }
            if (!Ferestre.Aude(this))
            {
                m_Tinut = 0;
                return;
            }
            int pas = DinTaste();
            m_Rotita -= Time.unscaledDeltaTime;
            float r = Mouse.current != null && m_Rotita <= 0f ? Mouse.current.scroll.ReadValue().y : 0f;
            if (Mathf.Abs(r) > 0.01f)
            {
                m_Rotita = 0.09f;
                pas = (r > 0f ? -1 : 1) * (Keyboard.current != null && Keyboard.current.shiftKey.isPressed ? 12 : 1);
            }
            if (pas != 0) Intoarce(pas);
            else if (Keyboard.current != null && Keyboard.current.homeKey.wasPressedThisFrame) Du(Luna(m_Azi.an, m_Azi.luna));
        }

        // ---------------------------------------------------------------- one of them, large

        void Deschide(int care) => EvenimentMare.Arata(this, care);

        /// <summary>A day's painting over the calendar, with its title, its date and a few words under it.</summary>
        class EvenimentMare : MonoBehaviour
        {
            const float k_PozaLat = 1328f, k_PozaInalt = 747f, k_PozaSus = 40f;

            CalendarulJocului m_C;
            int m_Care;
            RawImage m_Poza, m_Vechea;
            TextMeshProUGUI m_Titlu, m_Data, m_Text;
            CanvasGroup m_Tot, m_Scris, m_Inapoi, m_Inainte;
            float m_De, m_Schimbat, m_Rotita;
            string m_NumeVechi;

            public static EvenimentMare Arata(CalendarulJocului c, int care)
            {
                var fond = Ui.Imagine("Întâmplarea", c.transform, null, new Color(0.02f, 0.012f, 0.008f, FonturiActul1.Voal(0.93f)));
                Ui.Umple(fond.rectTransform, -20f, -20f);
                var m = fond.gameObject.AddComponent<EvenimentMare>();
                m.m_C = c;
                m.m_Tot = fond.gameObject.AddComponent<CanvasGroup>();
                m.m_Tot.alpha = 0f;
                LaMouse.Pe(fond.gameObject).clic = m.Inchide;
                m.Construieste(fond.transform);
                m.m_De = Time.unscaledTime;
                m.Pune(care);
                return m;
            }

            void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
            void OnDisable() => Ferestre.Inchide(this);

            static void Sus(RectTransform rt, float y, float w, float h) => Ui.Pune(rt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(w, h), new Vector2(0f, -y - 20f));   // (the dark hangs 20 out of the screen)

            void Construieste(Transform fond)
            {
                // the frame: gold between two dark edges, with the interface's diamond on top
                (float afara, Color c)[] rame = { (20f, k_Inchis), (16f, new Color(0.45f, 0.3f, 0.12f)), (13f, new Color(0.93f, 0.74f, 0.38f)), (9f, new Color(0.62f, 0.43f, 0.17f)), (5f, k_Inchis) };
                foreach (var (afara, c) in rame)
                {
                    var im = Ui.Imagine("Rama", fond, null, c);
                    im.raycastTarget = false;
                    Sus(im.rectTransform, k_PozaSus - afara, k_PozaLat + 2f * afara, k_PozaInalt + 2f * afara);
                }
                m_Poza = Poza("Pictura", fond, null);
                Sus(m_Poza.rectTransform, k_PozaSus, k_PozaLat, k_PozaInalt);
                m_Vechea = Poza("Pictura dinainte", fond, null);
                Sus(m_Vechea.rectTransform, k_PozaSus, k_PozaLat, k_PozaInalt);
                m_Vechea.enabled = false;
                foreach (float y in new[] { k_PozaSus - 11f, k_PozaSus + k_PozaInalt + 11f })
                {
                    var o = Ui.Imagine("Ornament", fond, m_C.m_Tema.ornament);
                    o.raycastTarget = false;
                    o.enabled = m_C.m_Tema.ornament != null;
                    Sus(o.rectTransform, y - 26f, 178f, 52f);
                }

                var scris = Ui.Nou("Scris", fond);
                Sus(scris, 0f, 1500f, 1080f);
                m_Scris = scris.gameObject.AddComponent<CanvasGroup>();
                m_Scris.blocksRaycasts = false;
                m_Titlu = Ui.Umbra(m_C.Scrie(scris, "Titlu", "", 46f, k_Aur, m_C.m_Titluri), 1f);
                Ui.Pune(m_Titlu.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(1500f, 60f), new Vector2(0f, -822f));
                m_Data = Ui.Umbra(m_C.Scrie(scris, "Data", "", 27f, new Color(0.8f, 0.68f, 0.47f)), 1f);
                Ui.Pune(m_Data.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(1500f, 36f), new Vector2(0f, -884f));
                m_Text = Ui.Umbra(m_C.Scrie(scris, "Text", "", 32f, FonturiActul1.Crem), 1f);
                m_Text.textWrappingMode = TextWrappingModes.Normal;
                m_Text.alignment = TextAlignmentOptions.Top;
                Ui.Pune(m_Text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(1040f, 110f), new Vector2(0f, -932f));

                m_Inapoi = Sageata(fond, "Cea dinainte", false);
                m_Inainte = Sageata(fond, "Cea de după", true);
            }

            CanvasGroup Sageata(Transform fond, string nume, bool dreapta)
            {
                var im = Poza(nume, fond, m_C.Citeste("sageata"));
                im.raycastTarget = true;
                if (!dreapta) im.uvRect = new Rect(1f, 0f, -1f, 1f);
                Ui.Pune(im.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(104f, 124f), new Vector2((dreapta ? 1f : -1f) * (k_PozaLat / 2f + 108f), -k_PozaSus - 20f - k_PozaInalt / 2f));
                var stins = im.color = new Color(0.85f, 0.8f, 0.74f);
                var lm = LaMouse.Buton(im.gameObject, 1.12f);
                lm.intra = () => im.color = Color.white;
                lm.iese = () => im.color = stins;
                lm.clic = () => Pune(m_Care + (dreapta ? 1 : -1));
                return im.gameObject.AddComponent<CanvasGroup>();
            }

            void Pune(int care)
            {
                if (care < 0 || care >= m_C.m_Ev.Length) return;
                var e = m_C.m_Ev[care];
                if (m_NumeVechi != null) m_C.Lasa(m_NumeVechi);   // (one more turned before the last had faded)
                m_NumeVechi = m_Poza.texture != null ? "mari/" + m_C.m_Ev[m_Care].id : null;
                m_Vechea.texture = m_Poza.texture;
                m_Vechea.enabled = m_NumeVechi != null;
                m_Care = care;
                m_Poza.texture = m_C.Citeste("mari/" + e.id);
                m_Titlu.text = e.titlu;
                m_Data.text = e.Data;
                m_Text.text = Ui.Legat(e.text);
                m_Schimbat = Time.unscaledTime;
                Stinge(m_Inapoi, care > 0);
                Stinge(m_Inainte, care < m_C.m_Ev.Length - 1);
                Aseaza();
            }

            void Aseaza()
            {
                float d = Mathf.Clamp01((Time.unscaledTime - m_De) / 0.2f), f = Mathf.SmoothStep(0f, 1f, (Time.unscaledTime - m_Schimbat) / 0.34f);
                m_Tot.alpha = d;
                m_Scris.alpha = m_NumeVechi == null && f >= 1f || d < 1f ? 1f : f;
                m_Vechea.color = new Color(1f, 1f, 1f, 1f - f);
                if (f < 1f || m_NumeVechi == null) return;
                m_Vechea.enabled = false;
                m_Vechea.texture = null;
                m_C.Lasa(m_NumeVechi);
                m_NumeVechi = null;
            }

            // back to the page, on the month of the one last seen
            void Inchide()
            {
                gameObject.SetActive(false);
                m_C.Lasa("mari/" + m_C.m_Ev[m_Care].id);
                if (m_NumeVechi != null) m_C.Lasa(m_NumeVechi);
                int luna = m_C.m_Ev[m_Care].Luna;
                if (luna != m_C.m_Care)
                {
                    m_C.m_Incotro = 0f;
                    m_C.Pune(luna);
                }
                Destroy(gameObject);
            }

            void Update()
            {
                Aseaza();
                if (Ferestre.Inapoi(this))
                {
                    Inchide();
                    return;
                }
                if (!Ferestre.Aude(this)) return;
                var k = Keyboard.current;
                m_Rotita -= Time.unscaledDeltaTime;
                float r = Mouse.current != null && m_Rotita <= 0f ? Mouse.current.scroll.ReadValue().y : 0f;
                if (Mathf.Abs(r) > 0.01f) m_Rotita = 0.2f;
                if (r < 0f || k != null && k.rightArrowKey.wasPressedThisFrame) Pune(m_Care + 1);
                else if (r > 0f || k != null && k.leftArrowKey.wasPressedThisFrame) Pune(m_Care - 1);
            }
        }
    }
}
