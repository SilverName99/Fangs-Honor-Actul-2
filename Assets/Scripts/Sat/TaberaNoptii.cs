using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The night's camp (decided by the author): each night's stop on the way is a camp, calm, quiet and safe; the rations
    /// are eaten, the wounds tended, stories told at the fire; the fire needs wood; near a forest someone can gather wood
    /// or hunt, and some are better at it than others. Over the map or the road: the camp painted at night (in the
    /// forest or in the open, with the fire burning or out), its sound, and at the bottom the camp's panel: for each in
    /// the group, what they do tonight (rest, gather wood, hunt, tend the wounds); the fire, the supper and the stories.
    /// "Dormiți" shows how the night went; "La drum" lets the night pass. How good each one is and what the night gives
    /// are PROVISIONAL (proposed by Claude).
    /// </summary>
    public partial class TaberaNoptii : MonoBehaviour
    {
        /// <summary>The camp is on the screen (the map's icon hides under it).</summary>
        public static bool Deschisa => s_Cate > 0;
        [Uitat("which window is open now")] static int s_Cate;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaDeschisa() => s_Cate = 0;

        void OnEnable() => s_Cate++;
        void OnDisable() => s_Cate = Mathf.Max(0, s_Cate - 1);

        // a little talk at the fire, only among those in the group (PROVISIONAL, proposed by Claude)
        static readonly (string cine, string text)[][] k_Povesti =
        {
            new[] { ("Finn", "Dacă tot nu dormim, cine știe o poveste?"), ("Fratele Elian", "Una veche: despre lumina care a ținut piept primei ierni."), ("Vale", "Spune-o, frate Elian. Noaptea e lungă.") },
            new[] { ("Vale", "Mama spunea că focul ține lupii departe."), ("Finn", "Și pe hoți. În afară de mine.") },
            new[] { ("Fratele Elian", "Mâine, la prima rază, ne rugăm, apoi plecăm."), ("Finn", "Voi vă rugați. Eu mai dorm puțin.") },
            new[] { ("Finn", "Mama m-a pus să-i jur că mănânc la timp."), ("Vale", "Și ții jurământul?"), ("Finn", "La cină, da. La prânz mai uit.") },
            new[] { ("Vale", "Mă întreb ce a găsit Kaia în pădurile tăcute."), ("Fratele Elian", "O să aflăm când o revedem. Era sigură că ne mai vedem.") },
        };

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);
        static Color Verde => new Color(0.55f, 0.95f, 0.45f);
        static Color Rosu => new Color(1f, 0.45f, 0.36f);

        /// <summary>"La drum" was clicked: the night can pass.</summary>
        public bool Gata { get; private set; }

        TemaInterfata m_Tema;
        InterfataSat m_Ui;
        Forme m_Forme;
        CanvasGroup m_Grup;
        Image m_Aprins, m_Stins, m_Lumina, m_Miez;
        AudioSource m_Sunet, m_SunetPloaie;
        RawImage m_Ploaie1, m_Ploaie2;
        bool m_Ploua;
        Vector2 m_Focul;   // where the fire is in the picture, 0..1 from the top left

        // where the group sits and sleeps in each camp's picture (pixels of the 1920×1080 picture): sitting at the
        // fire-side end of each bedroll, asleep on it; the first slots are the most in sight. The fifth and the sixth
        // sit by the tent and the lantern and sleep in the tent.
        struct Culcus
        {
            public Vector2 sta;          // where the seat is (the bottom middle of the one sitting)
            public float inaltime;       // how tall the one sitting is
            public bool spreStanga;      // the fire on the left: the picture is mirrored
            public Vector2 pat;          // the bedroll's middle (0 = no bedroll: they sleep in the tent)
            public float lungime, unghi; // the bedroll's length and tilt
            public bool capulDreapta;    // the pillow on the right: the sleeping picture is mirrored
            public bool spate;           // behind the fire, facing us (the flames are drawn over him)
        }

        // the open field with only the fire (asked by the author, 19 December 2026): round the ring, nothing painted on
        // the ground; each sleeps where he sits (his own sleeping bag, or the mat of the older pictures)
        static readonly Culcus[] k_LocDeschis =
        {
            new Culcus { sta = new Vector2(705f, 645f), inaltime = 215f, pat = new Vector2(690f, 600f), lungime = 330f },
            new Culcus { sta = new Vector2(1210f, 645f), inaltime = 215f, spreStanga = true, pat = new Vector2(1225f, 600f), lungime = 330f, capulDreapta = true },
            new Culcus { sta = new Vector2(755f, 528f), inaltime = 175f, pat = new Vector2(745f, 492f), lungime = 270f },
            new Culcus { sta = new Vector2(1160f, 528f), inaltime = 175f, spreStanga = true, pat = new Vector2(1170f, 492f), lungime = 270f, capulDreapta = true },
            new Culcus { sta = new Vector2(540f, 600f), inaltime = 195f, pat = new Vector2(530f, 560f), lungime = 300f },
            new Culcus { sta = new Vector2(962f, 588f), inaltime = 300f, spate = true, pat = new Vector2(960f, 545f), lungime = 330f },   // the bag's front under the ring's back stones
        };

        static readonly Culcus[] k_Padure =
        {
            new Culcus { sta = new Vector2(1185f, 672f), inaltime = 215f, spreStanga = true, pat = new Vector2(1310f, 625f), lungime = 405f, unghi = 6f, capulDreapta = true },
            new Culcus { sta = new Vector2(775f, 640f), inaltime = 200f, pat = new Vector2(662f, 595f), lungime = 380f, unghi = -10f },
            new Culcus { sta = new Vector2(1115f, 505f), inaltime = 150f, spreStanga = true, pat = new Vector2(1210f, 480f), lungime = 285f, unghi = -3f },
            new Culcus { sta = new Vector2(725f, 525f), inaltime = 150f, pat = new Vector2(805f, 505f), lungime = 275f, unghi = 5f, capulDreapta = true },
            new Culcus { sta = new Vector2(560f, 470f), inaltime = 145f },
            new Culcus { sta = new Vector2(1420f, 522f), inaltime = 165f, spreStanga = true },
        };

        // one of the group at the camp: sitting, about to sleep, asleep (two pictures, one fading into the other)
        class Om
        {
            public Image sta, somn, somnApoi, umbra;
            public bool sac;      // on his sleeping bag: the shadow stays under it while he sleeps
            public float tinta;   // 0 sitting, 1 about to sleep, 2 asleep
        }
        readonly List<Om> m_Oameni = new List<Om>();
        float m_Somn;   // where the group is between sitting (0), about to sleep (1) and asleep (2)
        RectTransform m_Panou, m_Zona, m_Bara;
        TextMeshProUGUI m_Foc, m_Cina, m_Straja, m_Starea, m_Rezumat, m_Maine;
        List<Grupul.Membru> m_Membri;
        readonly Dictionary<Grupul.Membru, TextMeshProUGUI> m_CeFace = new Dictionary<Grupul.Membru, TextMeshProUGUI>();
        readonly Dictionary<Grupul.Membru, List<(Treaba t, Image card)>> m_CarduriLui = new Dictionary<Grupul.Membru, List<(Treaba, Image)>>();
        RectTransform m_Dormiti;
        TextMeshProUGUI m_DormitiText;
        Image m_DormitiIcon;
        readonly Dictionary<Grupul.Membru, Treaba> m_Treburi = new Dictionary<Grupul.Membru, Treaba>();
        string m_Teren;
        bool m_Dormit;
        // after "Dormi" its button goes for a while, and comes back with what follows: the same spot used to take the
        // second of two quick clicks, and the morning came before the night could be read (PROVISIONAL: seconds)
        const float k_PauzaButon = 2.2f;

        /// <summary>The camp over <paramref name="panza"/>, under the rest of the interface (at <paramref name="loc"/> among its children).</summary>
        public static TaberaNoptii Arata(InterfataSat ui, int loc, string teren = null)
        {
            var root = Ui.Nou("Tabara", ui.Panza);
            Ui.Umple(root);
            root.SetSiblingIndex(Mathf.Clamp(loc, 0, ui.Panza.childCount - 1));
            var t = root.gameObject.AddComponent<TaberaNoptii>();
            t.m_Ui = ui;
            t.m_Tema = ui.tema;
            t.m_Forme = new Forme();
            t.m_Teren = teren ?? Calatoria.Teren ?? "campie";
            t.Construieste(root);
            return t;
        }

        static string Stele(int n) => new string('★', n) + new string('☆', 3 - n);

        void Construieste(RectTransform root)
        {
            m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            m_Grup.alpha = 0f;
            // the camp painted at night: the fire burning, and the same camp with the fire out over it; in the rain,
            // the camp ready for it, its fire weaker (asked by the author)
            bool padure = m_Teren == "padure";
            m_Ploua = TimpSat.Ploaie > 0.2f;
            var (aprins, stins) = padure ? (Calatoria.TaberaPadure, Calatoria.TaberaPadureStinsa) : (Calatoria.TaberaCamp, Calatoria.TaberaCampStinsa);
            var ploaie = padure ? Calatoria.TaberaPadurePloaie : Calatoria.TaberaCampPloaie;
            if (m_Ploua && ploaie != null) aprins = ploaie;
            m_Focul = padure ? new Vector2(0.530f, 0.502f) : new Vector2(0.496f, 0.517f);
            m_Aprins = Fundal("Focul arde", root, aprins);
            m_Stins = Fundal("Focul stins", root, stins);

            // over the picture, in its own pixels: the light round the fire, then the group
            var scena = Ui.Nou("Scena", root);
            scena.pivot = k_PeLat;
            var fit = scena.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            // the dark away from the fire, a little (the light is only there), and the fire's warmth breathing on
            // the ground round it, slowly and only there (asked by the author: the flicker was too much)
            var intuneric = Ui.Imagine("Intuneric", scena, Departe(), new Color(0.02f, 0.02f, 0.05f, m_Ploua ? 0.3f : 0.22f));
            intuneric.raycastTarget = false;
            Pune(intuneric.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f, 3400f, 2300f);
            float mare = m_Ploua ? 0.7f : 1f;
            m_Lumina = Ui.Imagine("Lumina focului", scena, m_Forme.pata, new Color(1f, 0.6f, 0.26f, 0f));
            m_Lumina.raycastTarget = false;
            Pune(m_Lumina.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f + 20f, 700f * mare, 360f * mare);
            m_Miez = Ui.Imagine("Miezul focului", scena, m_Forme.pata, new Color(1f, 0.72f, 0.35f, 0f));
            m_Miez.raycastTarget = false;
            Pune(m_Miez.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f, 260f * mare, 170f * mare);
            Grupul_(scena, padure);

            // the rain falling over the camp
            if (m_Ploua)
            {
                m_Ploaie1 = Ploaie("Ploaia", root, 0.9f);
                m_Ploaie2 = Ploaie("Ploaia aproape", root, 0.55f);
            }
            // the night's sound only (asked by the author), and the rain's when it rains
            m_Sunet = Bucla(root, Calatoria.TaberaSunet);
            if (m_Ploua) m_SunetPloaie = Bucla(root, Calatoria.TaberaPloaie);

            // the panel at the bottom: one of the group at a time (asked by the author: each chosen in turn), his face
            // among the others at the top, his five choices under it; the fire, the supper and the watch on the right
            TreburiTabara.ZiuaTrecuta();   // what the last camp left for the day is spent
            var f = Ui.Imagine("Panoul taberei", root, m_Tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.3f;
            m_Panou = f.rectTransform;
            m_Membri = Grupul.Membri.Where(m => m.fisa != null).ToList();
            foreach (var m in m_Membri) m_Treburi[m] = Treaba.Odihna;
            Implicit();
            const float latime = 1460f;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(latime, InaltimePanou), new Vector2(0f, 26f));

            var mz = TimpSat.Momentul;
            var cal = Calendar.Data(mz != null ? mz.Ziua : 1);
            string d = $"{cal.ziSaptamana}, {cal.zi} {cal.luna}";
            var titlu = Ui.Umbra(Ui.Text("Titlu", m_Panou, $"Tabăra de noapte <size=70%><color=#{ColorUtility.ToHtmlStringRGB(Crem)}>· {d}</color></size>", 24f, Auriu, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu));
            titlu.richText = true;
            Ui.Pune(titlu.rectTransform, Vector2.up, Vector2.up, new Vector2(latime - 60f, 40f), new Vector2(30f, -20f));

            // one row for each of the group (asked by the author): his face and what he does on the left, his five
            // choices beside; more than three rows scroll, with a slider
            int vizibile = Mathf.Min(RanduriVizibile, m_Membri.Count);
            m_Zona = Ui.Nou("Randurile", m_Panou);
            Ui.Pune(m_Zona, Vector2.up, Vector2.up, new Vector2(LatimeRand, RandH * vizibile), new Vector2(24f, -62f));
            m_Zona.gameObject.AddComponent<RectMask2D>();
            var fundalZona = m_Zona.gameObject.AddComponent<Image>();   // takes the wheel and the drag over the rows
            fundalZona.color = Color.clear;
            var continut = Ui.Nou("Continut", m_Zona);
            continut.anchorMin = new Vector2(0f, 1f);
            continut.anchorMax = new Vector2(1f, 1f);
            continut.pivot = new Vector2(0.5f, 1f);
            continut.sizeDelta = new Vector2(0f, RandH * m_Membri.Count);
            continut.anchoredPosition = Vector2.zero;
            for (int i = 0; i < m_Membri.Count; i++) Rand_(continut, m_Membri[i], i);
            if (m_Membri.Count > RanduriVizibile) Glisor(continut);

            // the fire, the supper, the watch, how the group is (above the button)
            const float x = 880f;
            m_Foc = Rand("Foc", m_Tema.iconFoc, x, -70f, 520f);
            m_Cina = Rand("Cina", m_Tema.iconRatii, x, -114f, 520f);
            m_Straja = Rand("Straja", Iconita("Straja"), x, -158f, 520f);
            m_Starea = Rand("Starea", m_Tema.iconPansament, x, -202f, 520f);
            m_Rezumat = Ui.Text("Rezumat", m_Panou, "", 18f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Rezumat.richText = true;
            m_Rezumat.gameObject.SetActive(false);
            m_Maine = Ui.Text("Maine", m_Panou, "", 18f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Maine.richText = true;
            m_Maine.gameObject.SetActive(false);
            m_Dormiti = Buton("Dormi", m_Tema.iconCort, () => { if (!m_Dormit) Dormiti(); else if (m_Lupi != null) LuptaCuLupii(); else Gata = true; }, out m_DormitiText, out m_DormitiIcon);
            Ui.Pune(m_Dormiti, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(310f, 54f), new Vector2(-46f, 26f));   // its end inside the frame
            Actualizeaza();
            StartCoroutine(Intra());
        }

        // a camp icon by its name (ink on parchment, like the fight's; Assets/Art/Interfata/Tabara), or the tent
        Sprite Iconita(string nume) => nume != null && Calatoria.IconiteTabara.TryGetValue(nume, out var s) && s != null ? s : m_Tema.iconCort;

        const float InaltimePanou = 330f, RandH = 82f, LatimeRand = 820f;
        const int RanduriVizibile = 3;

        // one of the group's row: his face, his name and what he does, then his five choices as cards
        void Rand_(RectTransform continut, Grupul.Membru m, int i)
        {
            var r = Ui.Nou(m.fisa.nume, continut);
            Ui.Pune(r, Vector2.up, Vector2.up, new Vector2(LatimeRand, RandH), new Vector2(0f, -i * RandH));
            if (i % 2 == 1)
            {
                var dunga = Ui.Imagine("Dunga", r, null, new Color(1f, 0.9f, 0.7f, 0.035f));
                dunga.raycastTarget = false;
                Ui.Umple(dunga.rectTransform);
            }
            var med = Medalion.Creeaza(r, m_Tema, m_Forme, 62f, false, true);
            Ui.Pune((RectTransform)med.transform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(62f, 62f), new Vector2(38f, 0f));
            med.ArataMembru(m);
            m_Medalioane[m] = med;
            var n = Ui.Umbra(Ui.Text("Nume", r, TreburiTabara.Scurt(m.fisa.nume), 19f, Auriu, TextAlignmentOptions.BottomLeft, m_Tema.FontTitlu));
            n.textWrappingMode = TextWrappingModes.NoWrap;
            n.raycastTarget = false;
            Ui.Pune(n.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(152f, 28f), new Vector2(86f, 2f));
            var ce = Ui.Text("Ce face", r, "", 15f, Stins, TextAlignmentOptions.TopLeft, m_Tema.font);
            ce.raycastTarget = false;
            ce.enableAutoSizing = true;
            ce.fontSizeMin = 11f;
            ce.fontSizeMax = 15f;
            Ui.Pune(ce.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 1f), new Vector2(152f, 30f), new Vector2(86f, -2f));
            m_CeFace[m] = ce;

            var loc = TreburiTabara.Locul(m_Teren);
            var lista = new List<(Treaba, Image)>();
            var optiuni = TreburiTabara.Pentru(m);
            for (int k = 0; k < optiuni.Count; k++)
            {
                var t = optiuni[k];
                var info = TreburiTabara.Toate[t];
                var c = Ui.Imagine(info.nume, r, m_Tema.sectiune);
                c.type = Image.Type.Sliced;
                c.pixelsPerUnitMultiplier = 3f;
                Ui.Pune(c.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(106f, 74f), new Vector2(298f + k * 112f, 0f));
                var ic = Ui.Imagine("Iconita", c.rectTransform, Iconita(info.icon));
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(42f, 42f), new Vector2(0f, -4f));
                var nt = Ui.Text("Nume", c.rectTransform, info.nume, 12f, info.abilitate ? Auriu : Crem, TextAlignmentOptions.Center, info.abilitate ? m_Tema.FontTitlu : m_Tema.font);
                nt.raycastTarget = false;
                nt.lineSpacing = -14f;
                nt.enableAutoSizing = true;
                nt.fontSizeMin = 9f;
                nt.fontSizeMax = 12f;
                Ui.Pune(nt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(100f, 26f), new Vector2(0f, 2f));
                var o = c.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(1f, 0.82f, 0.4f, 0.95f);
                o.effectDistance = new Vector2(2f, -2f);
                string cum = info.cum;
                if (t == Treaba.Lemne) cum += $"\n<i>Pricepere {Stele(TreburiTabara.PricepereLemne(m))}. Aici, {loc.cum}.</i>";
                if (info.abilitate) cum = $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>Abilitate de tabără.</color> " + cum;
                var lm = LaMouse.Buton(c.gameObject, 1.05f);
                lm.intra += () =>
                {
                    string x = cum;
                    if (info.paza > 0)
                    {
                        var alt = new Dictionary<Grupul.Membru, Treaba>(m_Treburi) { [m] = t };
                        x += $"\n<i>Șansa unui atac, cu {TreburiTabara.Scurt(m.fisa.nume)} de strajă: {Procent(alt)}.</i>";
                    }
                    m_Ui.Fisa($"{TreburiTabara.Scurt(m.fisa.nume)}: {info.nume}", x);
                };
                lm.iese += () => m_Ui.Fisa(null, null);
                lm.clic += () =>
                {
                    if (m_Dormit) return;
                    m_Treburi[m] = t;
                    Actualizeaza();
                };
                lista.Add((t, c));
            }
            m_CarduriLui[m] = lista;
        }

        // the slider beside the rows, when there are more than three (the wheel scrolls them too)
        void Glisor(RectTransform continut)
        {
            var sr = m_Zona.gameObject.AddComponent<ScrollRect>();
            sr.content = continut;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 24f;
            sr.inertia = false;
            var bara = Ui.Imagine("Glisor", m_Panou, null, new Color(0f, 0f, 0f, 0.45f));
            m_Bara = bara.rectTransform;
            Ui.Pune(m_Bara, Vector2.up, Vector2.up, new Vector2(10f, RandH * RanduriVizibile), new Vector2(24f + LatimeRand + 8f, -62f));
            var zona = Ui.Nou("Zona", m_Bara);
            Ui.Umple(zona);
            var maner = Ui.Imagine("Maner", zona, null, new Color(1f, 0.82f, 0.45f, 0.85f));
            Ui.Umple(maner.rectTransform);
            var sb = bara.gameObject.AddComponent<Scrollbar>();
            sb.handleRect = maner.rectTransform;
            sb.targetGraphic = maner;
            sb.direction = Scrollbar.Direction.BottomToTop;
            sr.verticalScrollbar = sb;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            sr.verticalNormalizedPosition = 1f;
        }

        string Procent(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi) =>
            $"{Mathf.RoundToInt(100f * TreburiTabara.SansaAtac(m_Teren, Foc(treburi), m_Ploua, TreburiTabara.Paza(treburi.Values)))}%";

        // a piece over the picture, at its middle (cx, cy) in the picture's pixels, w × h of them
        static void Pune(RectTransform rt, float cx, float cy, float w, float h)
        {
            rt.anchorMin = new Vector2((cx - w / 2f) / 1920f, 1f - (cy + h / 2f) / 1080f);
            rt.anchorMax = new Vector2((cx + w / 2f) / 1920f, 1f - (cy - h / 2f) / 1080f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
        }

        // the same, standing on (x, y): the bottom middle there
        static void PuneJos(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2((x - w / 2f) / 1920f, 1f - y / 1080f);
            rt.anchorMax = new Vector2((x + w / 2f) / 1920f, 1f - (y - h) / 1080f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0f);
        }

        // the group round the fire, each at a bedroll: sitting, and asleep on it later
        void Grupul_(RectTransform scena, bool padure)
        {
            if (LaFoc(scena, padure)) return;   // each on his own bedroll, in his own place (TaberaNoptii.Foc.cs)
            var locuri = padure ? k_Padure : k_LocDeschis;
            // who sits where: first those who like a place (behind the fire, facing us), then the rest in order
            var cine = Grupul.Membri.Where(m => m.fisa != null)
                .Select(m => (m, om: Calatoria.OameniTabara.FirstOrDefault(o => o.nume == m.fisa.nume)))
                .Where(x => x.om != null && (x.om.sta != null || x.om.sac != null)).ToList();
            var libere = Enumerable.Range(0, locuri.Length).ToList();
            var unde = new Dictionary<Grupul.Membru, int>();
            foreach (var (m, om) in cine.Where(x => x.om.loc == "spate"))
            {
                int i = libere.FirstOrDefault(j => locuri[j].spate);
                if (libere.Contains(i) && locuri[i].spate) { unde[m] = i; libere.Remove(i); }
            }
            foreach (var (m, om) in cine.Where(x => !unde.ContainsKey(x.m)))
            {
                if (libere.Count == 0) break;
                int i = libere.Any(j => !locuri[j].spate) ? libere.First(j => !locuri[j].spate) : libere[0];
                unde[m] = i;
                libere.Remove(i);
            }

            var asezati = new List<(float y, Om om)>();
            foreach (var (m, om) in cine)
            {
                if (!unde.TryGetValue(m, out int k)) continue;
                var c = locuri[k];
                bool sac = om.sac != null;
                var o = new Om { sac = sac };
                var sta = sac ? om.sac : m_Ploua && om.staPloaie != null ? om.staPloaie : om.sta;
                float w = c.inaltime * sta.rect.width / sta.rect.height;
                o.umbra = Ui.Imagine("Umbra", scena, m_Forme.pata, new Color(0f, 0f, 0f, 0.5f));
                o.umbra.raycastTarget = false;
                Pune(o.umbra.rectTransform, c.sta.x, c.sta.y - (sac ? c.inaltime * 0.12f : 4f), w * 0.95f, c.inaltime * (sac ? 0.3f : 0.2f));
                if (sac) o.umbra.color = new Color(0f, 0f, 0f, 0.7f);   // the bag lies on the ground: a darker shadow under it
                o.sta = Ui.Imagine(m.fisa.nume + " stă", scena, sta);
                o.sta.raycastTarget = false;
                PuneJos(o.sta.rectTransform, c.sta.x, c.sta.y, w, c.inaltime);
                if (c.spreStanga) o.sta.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                if (sac && om.sacDoarme != null)
                {
                    // asleep in his sleeping bag, where he sat: the same frame, so he seems to get into it
                    o.somn = Ui.Imagine(m.fisa.nume + " doarme", scena, om.sacDoarme);
                    o.somn.raycastTarget = false;
                    PuneJos(o.somn.rectTransform, c.sta.x, c.sta.y, w, c.inaltime);
                    o.somn.rectTransform.localScale = o.sta.rectTransform.localScale;
                    o.somn.color = Color.clear;
                }
                else if (!sac)
                {
                    // the older pictures: asleep on their own mat, where they sat (in the rain under an oilcloth)
                    var adoarme = m_Ploua ? (om.doarmePloaie != null ? om.doarmePloaie : om.doarme) : (om.adoarme != null ? om.adoarme : om.doarme);
                    var doarme = m_Ploua && om.doarmePloaie != null ? om.doarmePloaie : om.doarme;
                    if (c.lungime > 0f && doarme != null)
                    {
                        Image Culcat(string nume, Sprite s)
                        {
                            var im = Ui.Imagine(nume, scena, s);
                            im.raycastTarget = false;
                            // the picture's mat on the ground: its bottom edge there (Ember lies above Kaia's)
                            float lw = c.lungime * 1.12f, lh = lw * s.rect.height / s.rect.width;
                            PuneJos(im.rectTransform, c.pat.x, c.pat.y + c.lungime * 0.14f, lw, lh);
                            im.rectTransform.localScale = new Vector3(c.capulDreapta ? -1f : 1f, 1f, 1f);
                            im.rectTransform.localEulerAngles = new Vector3(0f, 0f, c.unghi);
                            im.color = Color.clear;
                            return im;
                        }
                        o.somn = Culcat(m.fisa.nume + " adoarme", adoarme);
                        o.somnApoi = Culcat(m.fisa.nume + " doarme", doarme);
                    }
                }
                asezati.Add((c.sta.y, o));
                m_Oameni.Add(o);
            }
            // those further back drawn first; the flames over those behind the fire, under those before it
            bool flacari = false;
            foreach (var (y, o) in asezati.OrderBy(a => a.y))
            {
                if (!flacari && y > 600f) { Flacari(scena, padure); flacari = true; }
                if (o.somn != null) o.somn.transform.SetAsLastSibling();
                if (o.somnApoi != null) o.somnApoi.transform.SetAsLastSibling();
                o.umbra.transform.SetAsLastSibling();
                o.sta.transform.SetAsLastSibling();
                if (o.somn != null && o.somnApoi == null) o.somn.transform.SetAsLastSibling();   // the sleeping bag over the one who sat on it
            }
            if (!flacari) Flacari(scena, padure);
        }

        Image m_Flacari;

        // the open field's flames alone, over those sitting behind the fire
        void Flacari(RectTransform scena, bool padure)
        {
            if (padure || Calatoria.TaberaCampFlacara == null || (m_Ploua && Calatoria.TaberaCampPloaie != null)) return;
            var r = Calatoria.TaberaCampFlacaraLoc;
            m_Flacari = Ui.Imagine("Flacarile", scena, Calatoria.TaberaCampFlacara);
            m_Flacari.raycastTarget = false;
            Pune(m_Flacari.rectTransform, r.x + r.width / 2f, r.y + r.height / 2f, r.width, r.height);
        }

        // the dark away from the fire: clear in the middle, darkest at the edge
        static Sprite s_Departe;
        static Sprite Departe()
        {
            if (s_Departe != null) return s_Departe;
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Departe", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.95f, r));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            return s_Departe = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

        // the rain over the camp: thin streaks lying the way they fall (Update moves the tile along them), a tile repeated;
        // their edges are soft, or at full size each is a little stair
        static Texture2D s_Ploaie;
        const float k_Vant = 0.237f;   // how far aside for each step down
        RawImage Ploaie(string nume, RectTransform root, float cat)
        {
            if (s_Ploaie == null)
            {
                const int n = 512;
                s_Ploaie = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Ploaie", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear };
                var px = new Color32[n * n];
                for (int i = 0; i < px.Length; i++) px[i] = new Color32(200, 215, 235, 0);
                var r = new System.Random(7);
                for (int i = 0; i < 70; i++)
                {
                    int x0 = r.Next(n), y0 = r.Next(n), l = 20 + r.Next(44);
                    float tare = 60 + r.Next(90);
                    for (int j = 0; j < l; j++)
                    {
                        float x = x0 + j * k_Vant, capat = Mathf.Clamp01(Mathf.Min(j + 1, l - j) / 6f);
                        for (int k = Mathf.FloorToInt(x) - 1; k <= Mathf.FloorToInt(x) + 2; k++)
                        {
                            byte a = (byte)(tare * capat * Mathf.Clamp01(1.2f - Mathf.Abs(k - x)));
                            int p = (y0 + j) % n * n + (k + n) % n;
                            if (a > px[p].a) px[p].a = a;
                        }
                    }
                }
                s_Ploaie.SetPixels32(px);
                s_Ploaie.Apply();
            }
            var im = Ui.Nou(nume, root).gameObject.AddComponent<RawImage>();
            Ui.Umple(im.rectTransform);
            im.texture = s_Ploaie;
            im.raycastTarget = false;
            im.uvRect = new Rect(0f, 0f, 3.2f / cat, 1.8f / cat);
            im.color = new Color(1f, 1f, 1f, 0f);
            return im;
        }

        AudioSource Bucla(RectTransform root, AudioClip clip)
        {
            if (clip == null) return null;
            var a = root.gameObject.AddComponent<AudioSource>();
            a.clip = clip;
            a.loop = true;
            a.volume = 0f;
            a.Play();
            return a;
        }

        // a screen wider than 16:9 cuts the picture at the top and at the bottom: cut so that the lowest mat (its edge on row
        // 712 of 1080) keeps its place above the panel, as on 16:9; cut the same on both sides, the panel stood over it. Every
        // layer as large as the picture takes this pivot, or it stands off the others there
        static readonly Vector2 k_PeLat = new Vector2(0.5f, 1f - 712f / 1080f);

        Image Fundal(string nume, RectTransform root, Sprite s)
        {
            var im = Ui.Imagine(nume, root, s, s != null ? Color.white : new Color(0.03f, 0.04f, 0.08f));
            im.raycastTarget = nume == "Focul arde";   // the camp takes the clicks, not the map under it
            im.rectTransform.pivot = k_PeLat;
            var fit = im.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            return im;
        }

        TextMeshProUGUI Rand(string nume, Sprite icon, float x, float y, float w)
        {
            var ic = Ui.Imagine(nume, m_Panou, icon);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(34f, 34f), new Vector2(x, y - 20f));
            var t = Ui.Text(nume + " text", m_Panou, "", 19f, Crem, TextAlignmentOptions.MidlineLeft, m_Tema.font);
            t.richText = true;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 42f), new Vector2(x + 44f, y + 1f));
            return t;
        }

        readonly Dictionary<Grupul.Membru, Medalion> m_Medalioane = new Dictionary<Grupul.Membru, Medalion>();

        // the first plan for the night (PROVISIONAL, proposed by Claude): the rest rest; the best at it gathers wood
        // when there is little; Elian tends the wounds, or makes the tea when someone is poisoned, bleeding or tired;
        // Kaia hunts when the rations run low, else Finn cooks; Bram mends dented armour; Roderick keeps the watch
        void Implicit()
        {
            var liberi = new List<Grupul.Membru>(m_Membri);
            Grupul.Membru Cu(string nume) => liberi.FirstOrDefault(m => m.fisa.nume == nume);
            void Pune(Grupul.Membru m, Treaba t)
            {
                if (m == null) return;
                m_Treburi[m] = t;
                liberi.Remove(m);
            }
            var elian = Cu("Fratele Elian");
            if (elian != null)
            {
                if (m_Membri.Any(m => m.viata < m.ViataMax * 3 / 4)) Pune(elian, Treaba.Oblojirea);
                else if (m_Membri.Any(m => (m.obosit && m.noptiFlamand < TreburiTabara.FlamandObosit) || m.noptiSangerare > 0 || m.noptiOtrava > 0)) Pune(elian, Treaba.Musetel);
            }
            if (Grupul.Ratii < m_Membri.Count * 2)
            {
                if (Cu("Kaia și Ember") != null) Pune(Cu("Kaia și Ember"), Treaba.Vanatoarea);
                else if (Cu("Finn") != null && Grupul.Ratii > 0) Pune(Cu("Finn"), Treaba.LaCeaun);
            }
            if (Cu("Bram") != null && m_Membri.Any(m => m.armura < m.ArmuraMax)) Pune(Cu("Bram"), Treaba.Nicovala);
            if (Cu("Roderick") != null) Pune(Cu("Roderick"), Treaba.StrajaVeteranului);
            if (Grupul.Lemne < 2 && liberi.Count > 0) Pune(liberi.OrderByDescending(TreburiTabara.PricepereLemne).First(), Treaba.Lemne);
        }

        // the camp's button does something ("Dormiți", then "La drum, în zori"): on the leather strap (Benzi)
        RectTransform Buton(string text, Sprite icon, System.Action clic, out TextMeshProUGUI t, out Image iconita)
        {
            var b = Benzi.Buton(Benzi.Fel.Fapta, m_Panou, m_Tema, text, clic, icon: icon, nume: "Buton");
            t = b.text;
            iconita = b.iconita;
            return b.rt;
        }

        // the wood there will be tonight: what is carried, and what those gathering are likely to bring
        float LemneAsteptate(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi)
        {
            var loc = TreburiTabara.Locul(m_Teren);
            float l = Grupul.Lemne;
            foreach (var kv in treburi)
                if (kv.Value == Treaba.Lemne) l += Mathf.Max(m_Teren == "padure" ? 1f : 0f, TreburiTabara.PricepereLemne(kv.Key) * loc.lemne);
            return l;
        }

        bool Foc(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi) => LemneAsteptate(treburi) >= 0.7f;
        bool FocAcum => Foc(m_Treburi);

        void Actualizeaza()
        {
            string S(string s) => $"<size=85%><color=#{ColorUtility.ToHtmlStringRGB(Stins)}>{s}</color></size>";
            string R(string s) => $"<color=#{ColorUtility.ToHtmlStringRGB(Rosu)}>{s}</color>";
            foreach (var m in m_Membri)
            {
                // his choice lit, with a gold edge; the others dimmed
                foreach (var (t, card) in m_CarduriLui[m])
                {
                    bool e = m_Treburi[m] == t;
                    card.GetComponent<Outline>().enabled = e;
                    card.color = e ? new Color(1.25f, 1.15f, 0.85f) : new Color(0.62f, 0.62f, 0.68f);
                }
                m_CeFace[m].text = TreburiTabara.Toate[m_Treburi[m]].nume.ToLowerInvariant();
            }
            bool foc = FocAcum;
            m_Foc.text = foc
                ? $"Focul arde {S($"(lemne: {Grupul.Lemne}{(LemneAsteptate(m_Treburi) > Grupul.Lemne + 0.01f ? " + ce se adună" : "")})")}"
                : $"{R("Fără lemne, fără foc")} {S("(odihnă slabă, fiarele vin mai ușor)")}";
            bool ceaun = m_Treburi.ContainsValue(Treaba.LaCeaun);
            int trebuie = TreburiTabara.RatiiNecesare(m_Membri.Count, ceaun);
            var flamanzi = TreburiTabara.Flamanzi(m_Membri, ceaun);
            m_Cina.text = flamanzi.Count == 0
                ? $"Cina: −{HartaSectorului.Cate(trebuie, "rație", "rații")} {S($"(după cină: {Grupul.Ratii - trebuie}{(ceaun ? "; Finn gătește la ceaun" : "")})")}"
                : R(Grupul.Ratii <= 0 ? "N-ai nicio rație: toți se culcă flămânzi"
                    : $"Rații: {Grupul.Ratii} din {trebuie}. {(flamanzi.Count == 1 ? "Se culcă flămând" : "Se culcă flămânzi")}: {TreburiTabara.Nume(flamanzi)}");
            var straja = m_Treburi.Where(kv => TreburiTabara.Toate[kv.Value].paza > 0).Select(kv => TreburiTabara.Scurt(kv.Key.fisa.nume)).ToList();
            float sansa = TreburiTabara.SansaAtac(m_Teren, foc, m_Ploua, TreburiTabara.Paza(m_Treburi.Values));
            string p = $"șansa unui atac: {Mathf.RoundToInt(sansa * 100f)}%";
            m_Straja.text = straja.Count > 0 ? $"De strajă: {string.Join(", ", straja)} {S($"({p})")}" : $"Nimeni de strajă {S($"({p})")}";
            int v = m_Membri.Sum(m => m.viata), vm = m_Membri.Sum(m => m.ViataMax);
            var semne = new List<(string nume, string ce)>();
            foreach (var m in m_Membri)
            {
                var ce = new List<string>();
                if (m.noptiFlamand > 0) ce.Add("foame");
                if (m.obosit) ce.Add("oboseală");
                if (m.noptiSangerare > 0) ce.Add("sângerare");
                if (m.noptiOtrava > 0) ce.Add("otravă");
                if (ce.Count > 0) semne.Add((TreburiTabara.Scurt(m.fisa.nume), string.Join(", ", ce)));
            }
            // those with the same troubles together, so the line stays clear of the button
            var pe = semne.GroupBy(x => x.ce).Select(g => $"{(g.Count() == m_Membri.Count && g.Count() > 1 ? "toți" : string.Join(", ", g.Select(x => x.nume)))}: {g.Key}");
            m_Starea.text = $"Viața grupului: {v}/{vm}{(semne.Count > 0 ? " " + S("· " + string.Join(" · ", pe)) : "")}";
        }

        void Update()
        {
            if (m_Aprins == null) return;
            // the fire, burning or out, changes slowly
            float tinta = (m_Dormit ? m_ArdeAzi : FocAcum) ? 1f : 0f;
            var c = m_Stins.color;
            c.a = Mathf.MoveTowards(c.a, 1f - tinta, Time.deltaTime / 0.8f);
            m_Stins.color = c;
            float foc = 1f - c.a, baza = m_Ploua ? 0.6f : 1f;
            if (m_Flacari != null) m_Flacari.color = new Color(1f, 1f, 1f, foc);
            // the fire's light on the ground round it: breathing slowly, only a little (asked by the author)
            float z1 = Mathf.PerlinNoise(Time.time * 0.6f, 0.3f), z2 = Mathf.PerlinNoise(Time.time * 1.3f, 2.1f);
            m_Lumina.color = new Color(1f, 0.6f, 0.26f, foc * baza * (0.13f + 0.03f * z1));
            m_Miez.color = new Color(1f, 0.72f, 0.35f, foc * baza * (0.08f + 0.04f * z2));
            m_Lumina.rectTransform.localScale = Vector3.one * (1f + 0.02f * (z1 - 0.5f));

            ArataLaFoc(foc);
            // the older camp's group: sitting, about to fall asleep, asleep; warm by the fire, cold without it
            m_Somn = Mathf.MoveTowards(m_Somn, !m_Dormit ? 0f : m_Adormit ? 2f : 1f, Time.deltaTime / 0.9f);
            var cald = new Color(0.93f, 0.85f, 0.77f) * (m_Ploua ? 0.85f : 1f);
            var rece = new Color(0.42f, 0.47f, 0.6f);
            var nuanta = Color.Lerp(rece, cald, foc);
            float a = m_Grup.alpha;
            foreach (var o in m_Oameni)
            {
                o.sta.color = new Color(nuanta.r, nuanta.g, nuanta.b, 1f - Mathf.Clamp01(m_Somn));
                o.umbra.color = new Color(0f, 0f, 0f, o.sac ? 0.7f : 0.5f * (1f - Mathf.Clamp01(m_Somn)));
                if (o.somn == null) continue;
                if (o.somnApoi == null)
                {
                    o.somn.color = new Color(nuanta.r, nuanta.g, nuanta.b, Mathf.Clamp01(m_Somn));
                    continue;
                }
                o.somn.color = new Color(nuanta.r, nuanta.g, nuanta.b, m_Somn >= 2f ? 0f : Mathf.Clamp01(m_Somn));
                o.somnApoi.color = new Color(nuanta.r, nuanta.g, nuanta.b, Mathf.Clamp01(m_Somn - 1f));
            }
            // the rain falls
            if (m_Ploaie1 != null)
            {
                float p = Mathf.Lerp(0.35f, 0.75f, TimpSat.Ploaie) * a;
                var r1 = m_Ploaie1.uvRect;
                r1.y += Time.deltaTime * 1.9f;
                r1.x += Time.deltaTime * 1.9f * k_Vant;
                m_Ploaie1.uvRect = r1;
                m_Ploaie1.color = new Color(1f, 1f, 1f, p);
                var r2 = m_Ploaie2.uvRect;
                r2.y += Time.deltaTime * 1.4f;
                r2.x += Time.deltaTime * 1.4f * k_Vant;
                m_Ploaie2.uvRect = r2;
                m_Ploaie2.color = new Color(1f, 1f, 1f, p * 0.6f);
            }
        }

        bool m_Adormit, m_Strans;

        // a moment after "Dormi": they fall asleep
        IEnumerator Adorm()
        {
            yield return new WaitForSeconds(m_Ploua ? 0.5f : 2.6f);
            m_Adormit = true;
        }

        bool m_ArdeAzi;

        // the night: the rules in TreburiTabara (who did what, the fire, the supper, the abilities, the beasts, the rest,
        // the tea), then the stories at the fire; the panel shows how it went and what it leaves for tomorrow
        void Dormiti()
        {
            m_Dormit = true;
            m_Ui.Fisa(null, null);
            StartCoroutine(Adorm());
            var mz = TimpSat.Momentul;
            var n = TreburiTabara.Treci(m_Treburi, m_Teren, m_Ploua, mz != null ? 1 + Mathf.FloorToInt(Calatoria.ZoriDupa(mz.OraTotala) / 24f) : 2);
            m_ArdeAzi = n.arde;
            foreach (var kv in m_Medalioane) kv.Value.ArataMembru(kv.Key);

            // the stories at the fire
            string poveste = "";
            if (m_ArdeAzi && !n.atac)
            {
                var nume = new HashSet<string>(m_Treburi.Keys.Select(x => x.fisa.nume));
                var bune = k_Povesti.Where(p => p.All(r => nume.Contains(r.cine))).ToList();
                if (bune.Count > 0)
                {
                    var p = bune[Random.Range(0, bune.Count)];
                    poveste = "\n<i>" + string.Join("\n", p.Select(r => $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>{TreburiTabara.Scurt(r.cine)}:</color> {r.text}")) + "</i>";
                }
            }

            // the journal: where they camped, the fire, what happened
            string unde = !Calatoria.Activa ? "lângă pod" : m_Teren == "padure" ? "în pădure" : m_Teren == "podis" ? "pe podiș" : "în câmp";
            var jurnal = new List<string> { $"Am făcut tabăra {unde}" + (m_ArdeAzi ? ", la foc" : ", fără foc") };
            jurnal.AddRange(n.jurnal);
            JurnalulDrumului.Scrie(string.Join("; ", jurnal) + ".");

            // the panel shows how the night went, and on the right what it leaves for tomorrow
            foreach (var go in new Component[] { m_Zona, m_Foc, m_Cina, m_Straja, m_Starea })
                go.gameObject.SetActive(false);
            if (m_Bara != null) m_Bara.gameObject.SetActive(false);
            foreach (var nume in new[] { "Foc", "Cina", "Straja", "Starea" })
            {
                var ic = m_Panou.Find(nume);
                if (ic != null) ic.gameObject.SetActive(false);
            }
            m_Rezumat.gameObject.SetActive(true);
            m_Rezumat.text = string.Join("\n", n.linii) + (poveste.Length > 0 ? "\n" + poveste : "");
            // in the panel's own height, whatever there is to say: a taller one would climb over those asleep in front. What it
            // leaves for tomorrow begins beside the title and ends above the button
            const float w = 900f, sus = 62f, jos = 24f, susMaine = 26f, josMaine = 96f;
            LiteraCareIncape(m_Rezumat, w, InaltimePanou - sus - jos - 8f);
            float h = m_Rezumat.GetPreferredValues(m_Rezumat.text, w, 2000f).y + 8f;
            Ui.Pune(m_Rezumat.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(30f, -sus));
            m_Maine.gameObject.SetActive(true);
            m_Maine.text = $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>Mâine</color>\n" + (n.maine.Count > 0 ? string.Join("\n", n.maine.Select(x => "· " + x)) : $"<color=#{ColorUtility.ToHtmlStringRGB(Stins)}><i>O zi ca oricare alta.</i></color>");
            LiteraCareIncape(m_Maine, 460f, InaltimePanou - susMaine - josMaine - 8f);
            float hm = m_Maine.GetPreferredValues(m_Maine.text, 460f, 2000f).y + 8f;
            Ui.Pune(m_Maine.rectTransform, Vector2.up, Vector2.up, new Vector2(460f, hm), new Vector2(960f, -susMaine));
            m_Panou.sizeDelta = new Vector2(m_Panou.sizeDelta.x, Mathf.Max(InaltimePanou, sus + h + jos, susMaine + hm + josMaine));
            m_DormitiText.text = Calatoria.Activa ? "La drum, în zori" : "Se face ziuă";   // (at the garrison's bridge: no road yet)
            if (n.atac)
            {
                // the wolves: a fight, in the fight's scene of this land; back here at dawn
                m_Lupi = n;
                m_DormitiText.text = "La luptă";
            }
            // its picture goes with its words: a sword for the wolves, the boots for the road, the tent where they stay
            var semn = n.atac ? m_Tema.daune : Calatoria.Activa ? m_Tema.iconPeJos : m_Tema.iconCort;
            if (m_DormitiIcon != null)
            {
                m_DormitiIcon.sprite = semn;
                m_DormitiIcon.enabled = semn != null;
            }
            m_Dormiti.gameObject.SetActive(false);
            StartCoroutine(ButonulInapoi());
        }

        IEnumerator ButonulInapoi()
        {
            yield return new WaitForSecondsRealtime(k_PauzaButon);
            m_Dormiti.localScale = Vector3.one;
            m_Dormiti.gameObject.SetActive(true);
        }

        TreburiTabara.Noapte m_Lupi;

        void LuptaCuLupii()
        {
            if (m_Lupi == null) return;
            var n = m_Lupi;
            m_Lupi = null;
            if (Calatoria.LuptaDeNoapte(n.lupi, n.surprinsi, gameObject.scene.name, m_Teren)) return;
            TreburiTabara.CeaiulDeDimineata();   // no fight scene: the night just passes
            Gata = true;
        }

        IEnumerator Intra()
        {
            for (float a = 0f; a < 1f; a += Time.deltaTime / 0.8f)
            {
                m_Grup.alpha = a;
                Volum(a);
                yield return null;
            }
            m_Grup.alpha = 1f;
            Volum(1f);
        }

        void Volum(float a)
        {
            if (m_Sunet != null) m_Sunet.volume = 0.8f * a;
            if (m_SunetPloaie != null) m_SunetPloaie.volume = 0.7f * a * Mathf.Lerp(0.6f, 1f, TimpSat.Ploaie);
        }

        /// <summary>The camp fades away (the night is over).</summary>
        public IEnumerator Iesi()
        {
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.8f)
            {
                m_Grup.alpha = a;
                Volum(a);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
