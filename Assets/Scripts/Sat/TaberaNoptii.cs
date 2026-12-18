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
    public class TaberaNoptii : MonoBehaviour
    {
        /// <summary>The camp is on the screen (the map's icon hides under it).</summary>
        public static bool Deschisa => s_Cate > 0;
        static int s_Cate;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaDeschisa() => s_Cate = 0;

        void OnEnable() => s_Cate++;
        void OnDisable() => s_Cate = Mathf.Max(0, s_Cate - 1);

        // a little talk at the fire, only among those in the group (PROVISIONAL, proposed by Claude)
        static readonly (string cine, string text)[][] k_Povesti =
        {
            new[] { ("Finn", "Dacă tot nu dormim, cine știe o poveste?"), ("Fratele Elian", "Una veche: despre lumina care a ținut piept primei ierni."), ("Vale", "Spune-o, frate. Noaptea e lungă.") },
            new[] { ("Vale", "Mama spunea că focul ține lupii departe."), ("Finn", "Și pe hoți. În afară de mine.") },
            new[] { ("Fratele Elian", "Mâine, la prima rază, ne rugăm, apoi plecăm."), ("Finn", "Voi vă rugați. Eu mai dorm puțin.") },
            new[] { ("Finn", "Mama m-a pus să-i jur că mănânc la timp."), ("Vale", "Și ții jurământul?"), ("Finn", "La cină, da. La prânz mai uit.") },
            new[] { ("Vale", "Kaia o fi ajuns de mult la sătuc."), ("Fratele Elian", "Ne așteaptă. Și noi nu ne grăbim degeaba.") },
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
        }

        static readonly Culcus[] k_LocDeschis =
        {
            new Culcus { sta = new Vector2(1185f, 668f), inaltime = 225f, spreStanga = true, pat = new Vector2(1307f, 637f), lungime = 430f, unghi = 6f, capulDreapta = true },
            new Culcus { sta = new Vector2(615f, 603f), inaltime = 200f, pat = new Vector2(507f, 562f), lungime = 370f, unghi = -9f },
            new Culcus { sta = new Vector2(1140f, 532f), inaltime = 165f, spreStanga = true, pat = new Vector2(1242f, 502f), lungime = 340f, unghi = 8f, capulDreapta = true },
            new Culcus { sta = new Vector2(805f, 515f), inaltime = 160f, pat = new Vector2(727f, 485f), lungime = 305f, unghi = -7f },
            new Culcus { sta = new Vector2(470f, 470f), inaltime = 150f },
            new Culcus { sta = new Vector2(1460f, 578f), inaltime = 175f, spreStanga = true },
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
            public float tinta;   // 0 sitting, 1 about to sleep, 2 asleep
        }
        readonly List<Om> m_Oameni = new List<Om>();
        float m_Somn;   // where the group is between sitting (0), about to sleep (1) and asleep (2)
        RectTransform m_Panou, m_Fete, m_Carduri;
        TextMeshProUGUI m_Foc, m_Cina, m_Straja, m_Starea, m_Intrebare, m_Rezumat, m_Maine;
        List<Grupul.Membru> m_Membri;
        int m_Ales;
        readonly Dictionary<Grupul.Membru, Image> m_Insigne = new Dictionary<Grupul.Membru, Image>();
        RectTransform m_Dormiti;
        TextMeshProUGUI m_DormitiText;
        readonly Dictionary<Grupul.Membru, Treaba> m_Treburi = new Dictionary<Grupul.Membru, Treaba>();
        string m_Teren;
        bool m_Dormit;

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

            // the faces, each with what he does tonight in a small badge; a click: his turn to choose
            m_Fete = Ui.Nou("Fetele", m_Panou);
            Ui.Pune(m_Fete, Vector2.up, Vector2.up, new Vector2(74f * m_Membri.Count, 70f), new Vector2(30f, -62f));
            for (int i = 0; i < m_Membri.Count; i++)
            {
                var m = m_Membri[i];
                int ii = i;
                var med = Medalion.Creeaza(m_Fete, m_Tema, m_Forme, 58f, false, true);
                var mrt = (RectTransform)med.transform;
                Ui.Pune(mrt, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), new Vector2(i * 74f + 29f, -29f));
                med.ArataMembru(m);
                m_Medalioane[m] = med;
                m_Stinse[m] = med.gameObject.AddComponent<CanvasGroup>();
                var lm = LaMouse.Buton(med.gameObject, 1.06f);
                lm.intra += () => m_Ui.Fisa(m.fisa.nume, $"În seara asta: {TreburiTabara.Toate[m_Treburi[m]].nume.ToLowerInvariant()}.\n<i>Un clic: alegeți ce face.</i>");
                lm.iese += () => m_Ui.Fisa(null, null);
                lm.clic += () => { if (!m_Dormit) Alege(ii); };
                var ins = Ui.Imagine("Insigna", m_Fete, null);
                ins.preserveAspect = true;
                ins.raycastTarget = false;
                Ui.Pune(ins.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(30f, 30f), new Vector2(i * 74f + 52f, -52f));
                m_Insigne[m] = ins;
            }
            m_Intrebare = Ui.Text("Intrebarea", m_Panou, "", 19f, Crem, TextAlignmentOptions.MidlineLeft, m_Tema.font);
            m_Intrebare.richText = true;
            Ui.Pune(m_Intrebare.rectTransform, Vector2.up, Vector2.up, new Vector2(720f, 26f), new Vector2(30f, -136f));
            m_Carduri = Ui.Nou("Treburile", m_Panou);
            Ui.Pune(m_Carduri, Vector2.up, Vector2.up, new Vector2(5f * 140f, 116f), new Vector2(30f, -166f));

            // the fire, the supper, the watch, how the group is (above the button)
            const float x = 770f;
            m_Foc = Rand("Foc", m_Tema.iconFoc, x, -70f, 620f);
            m_Cina = Rand("Cina", m_Tema.iconRatii, x, -114f, 620f);
            m_Straja = Rand("Straja", Iconita("Straja"), x, -158f, 620f);
            m_Starea = Rand("Starea", m_Tema.iconPansament, x, -202f, 620f);
            m_Rezumat = Ui.Text("Rezumat", m_Panou, "", 18f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Rezumat.richText = true;
            m_Rezumat.gameObject.SetActive(false);
            m_Maine = Ui.Text("Maine", m_Panou, "", 18f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Maine.richText = true;
            m_Maine.gameObject.SetActive(false);
            m_Dormiti = Buton("Dormiți", m_Tema.iconCort, () => { if (!m_Dormit) Dormiti(); else Gata = true; }, out m_DormitiText);
            Ui.Pune(m_Dormiti, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(310f, 54f), new Vector2(-46f, 26f));   // its pointed end inside the frame
            Alege(0);
            Actualizeaza();
            StartCoroutine(Intra());
        }

        // a camp icon by its name (ink on parchment, like the fight's; Assets/Art/Interfata/Tabara), or the tent
        Sprite Iconita(string nume) => nume != null && Calatoria.IconiteTabara.TryGetValue(nume, out var s) && s != null ? s : m_Tema.iconCort;

        // his turn to choose: his five choices as cards; a click puts it and goes on to the next one
        void Alege(int i)
        {
            if (m_Membri.Count == 0) return;
            m_Ales = Mathf.Clamp(i, 0, m_Membri.Count - 1);
            var m = m_Membri[m_Ales];
            for (int k = m_Carduri.childCount - 1; k >= 0; k--) Destroy(m_Carduri.GetChild(k).gameObject);
            m_Ui.Fisa(null, null);
            m_Intrebare.text = $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>{TreburiTabara.Scurt(m.fisa.nume)}</color> · ce face în seara asta?";
            var loc = TreburiTabara.Locul(m_Teren);
            var optiuni = TreburiTabara.Pentru(m);
            for (int k = 0; k < optiuni.Count; k++)
            {
                var t = optiuni[k];
                var info = TreburiTabara.Toate[t];
                var c = Ui.Imagine(info.nume, m_Carduri, m_Tema.sectiune);
                c.type = Image.Type.Sliced;
                c.pixelsPerUnitMultiplier = 3f;
                Ui.Pune(c.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(132f, 112f), new Vector2(k * 140f + 66f, -56f));
                var ic = Ui.Imagine("Iconita", c.rectTransform, Iconita(info.icon));
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(62f, 62f), new Vector2(0f, -8f));
                var n = Ui.Text("Nume", c.rectTransform, info.nume, 15f, info.abilitate ? Auriu : Crem, TextAlignmentOptions.Center, info.abilitate ? m_Tema.FontTitlu : m_Tema.font);
                n.raycastTarget = false;
                n.lineSpacing = -12f;
                n.enableAutoSizing = true;   // two lines of capitals fit inside the card
                n.fontSizeMin = 11f;
                n.fontSizeMax = 15f;
                Ui.Pune(n.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(124f, 38f), new Vector2(0f, 4f));
                var o = c.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(1f, 0.82f, 0.4f, 0.95f);
                o.effectDistance = new Vector2(2.5f, -2.5f);
                bool e = m_Treburi[m] == t;
                o.enabled = e;
                c.color = e ? new Color(1.25f, 1.15f, 0.85f) : new Color(0.62f, 0.62f, 0.68f);
                string cum = info.cum;
                if (t == Treaba.Lemne) cum += $"\n<i>Pricepere {Stele(TreburiTabara.PricepereLemne(m))}. Aici: {loc.cum}.</i>";
                if (info.paza > 0)
                {
                    var alt = new Dictionary<Grupul.Membru, Treaba>(m_Treburi) { [m] = t };
                    cum += $"\n<i>Șansa unui atac, cu el de strajă: {Procent(alt)}.</i>";
                }
                if (info.abilitate) cum = $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>Abilitate de tabără.</color> " + cum;
                var lm = LaMouse.Buton(c.gameObject, 1.05f);
                lm.intra += () => m_Ui.Fisa(info.nume, cum);
                lm.iese += () => m_Ui.Fisa(null, null);
                lm.clic += () =>
                {
                    if (m_Dormit) return;
                    m_Treburi[m] = t;
                    Actualizeaza();
                    // on to the next one; the last stays, his choice shown
                    Alege(m_Ales + 1 < m_Membri.Count ? m_Ales + 1 : m_Ales);
                };
            }
            // the one choosing now in full light, the others a little dimmed
            for (int k = 0; k < m_Membri.Count; k++) m_Stinse[m_Membri[k]].alpha = k == m_Ales ? 1f : 0.5f;
        }

        const float InaltimePanou = 330f;
        readonly Dictionary<Grupul.Membru, CanvasGroup> m_Stinse = new Dictionary<Grupul.Membru, CanvasGroup>();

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
            var locuri = padure ? k_Padure : k_LocDeschis;
            var asezati = new List<(float y, Om om)>();
            int k = 0;
            foreach (var m in Grupul.Membri)
            {
                if (m.fisa == null || k >= locuri.Length) continue;
                var om = Calatoria.OameniTabara.FirstOrDefault(o => o.nume == m.fisa.nume);
                if (om == null || om.sta == null) continue;
                var c = locuri[k++];
                var o = new Om();
                var sta = m_Ploua && om.staPloaie != null ? om.staPloaie : om.sta;
                float w = c.inaltime * sta.rect.width / sta.rect.height;
                o.umbra = Ui.Imagine("Umbra", scena, m_Forme.pata, new Color(0f, 0f, 0f, 0.5f));
                o.umbra.raycastTarget = false;
                Pune(o.umbra.rectTransform, c.sta.x, c.sta.y - 4f, w * 0.95f, c.inaltime * 0.2f);
                o.sta = Ui.Imagine(m.fisa.nume + " stă", scena, sta);
                o.sta.raycastTarget = false;
                PuneJos(o.sta.rectTransform, c.sta.x, c.sta.y, w, c.inaltime);
                if (c.spreStanga) o.sta.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                // asleep on the bedroll (in the rain under an oilcloth); the fifth and the sixth sleep in the tent
                var adoarme = m_Ploua ? (om.doarmePloaie != null ? om.doarmePloaie : om.doarme) : (om.adoarme != null ? om.adoarme : om.doarme);
                var doarme = m_Ploua && om.doarmePloaie != null ? om.doarmePloaie : om.doarme;
                if (c.lungime > 0f && doarme != null)
                {
                    Image Culcat(string nume, Sprite s)
                    {
                        var im = Ui.Imagine(nume, scena, s);
                        im.raycastTarget = false;
                        // the picture's mat on the painted bedroll: its bottom edge on the bedroll's (Ember lies above Kaia's)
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
                asezati.Add((c.sta.y, o));
                m_Oameni.Add(o);
            }
            // those further back drawn first
            foreach (var (_, o) in asezati.OrderBy(a => a.y))
            {
                if (o.somn != null) o.somn.transform.SetAsLastSibling();
                if (o.somnApoi != null) o.somnApoi.transform.SetAsLastSibling();
                o.umbra.transform.SetAsLastSibling();
                o.sta.transform.SetAsLastSibling();
            }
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

        // the rain over the camp: thin slanted streaks that fall, a tile repeated
        static Texture2D s_Ploaie;
        RawImage Ploaie(string nume, RectTransform root, float cat)
        {
            if (s_Ploaie == null)
            {
                const int n = 256;
                s_Ploaie = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Ploaie", wrapMode = TextureWrapMode.Repeat };
                var px = new Color32[n * n];
                var r = new System.Random(7);
                for (int i = 0; i < 70; i++)
                {
                    int x0 = r.Next(n), y0 = r.Next(n), l = 10 + r.Next(22);
                    byte a = (byte)(60 + r.Next(90));
                    for (int j = 0; j < l; j++)
                    {
                        int x = ((x0 - j / 4) % n + n) % n, y = (y0 + j) % n;
                        px[y * n + x] = new Color32(200, 215, 235, a);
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

        Image Fundal(string nume, RectTransform root, Sprite s)
        {
            var im = Ui.Imagine(nume, root, s, s != null ? Color.white : new Color(0.03f, 0.04f, 0.08f));
            im.raycastTarget = nume == "Focul arde";   // the camp takes the clicks, not the map under it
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
                else if (m_Membri.Any(m => m.obosit || m.noptiSangerare > 0 || m.noptiOtrava > 0)) Pune(elian, Treaba.Musetel);
            }
            if (Grupul.Ratii < m_Membri.Count * 2)
            {
                if (Cu("Kaia și Ember") != null) Pune(Cu("Kaia și Ember"), Treaba.Vanatoarea);
                else if (Cu("Finn") != null) Pune(Cu("Finn"), Treaba.LaCeaun);
            }
            if (Cu("Bram") != null && m_Membri.Any(m => m.armura < m.ArmuraMax)) Pune(Cu("Bram"), Treaba.Nicovala);
            if (Cu("Roderick") != null) Pune(Cu("Roderick"), Treaba.StrajaVeteranului);
            if (Grupul.Lemne < 2 && liberi.Count > 0) Pune(liberi.OrderByDescending(TreburiTabara.PricepereLemne).First(), Treaba.Lemne);
        }

        RectTransform Buton(string text, Sprite icon, System.Action clic, out TextMeshProUGUI t)
        {
            var im = Ui.Imagine("Buton", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = m_Tema.banda != null ? 2.2f : 1.4f;
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", im.rectTransform, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 24f), new Vector2(50f, 0f));
            }
            t = Ui.Umbra(Ui.Text("Text", im.rectTransform, text, 21f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform, 2f, 2f);
            t.rectTransform.offsetMin = new Vector2(icon != null ? 80f : 44f, t.rectTransform.offsetMin.y);
            t.rectTransform.offsetMax = new Vector2(-44f, t.rectTransform.offsetMax.y);
            var lm = LaMouse.Buton(im.gameObject, 1.04f);
            lm.intra += () => im.color = new Color(1.2f, 1.15f, 1.05f);
            lm.iese += () => im.color = Color.white;
            lm.clic += () => clic?.Invoke();
            return im.rectTransform;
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
                var ins = m_Insigne[m];
                ins.sprite = Iconita(TreburiTabara.Toate[m_Treburi[m]].icon);
                ins.enabled = ins.sprite != null;
            }
            bool foc = FocAcum;
            m_Foc.text = foc
                ? $"Focul arde {S($"(lemne: {Grupul.Lemne}{(LemneAsteptate(m_Treburi) > Grupul.Lemne + 0.01f ? " + ce se adună" : "")})")}"
                : $"{R("Fără lemne, fără foc")} {S("(odihnă slabă, fiarele vă găsesc mai ușor)")}";
            bool ceaun = m_Treburi.ContainsValue(Treaba.LaCeaun);
            int trebuie = TreburiTabara.RatiiNecesare(m_Membri.Count, ceaun);
            m_Cina.text = Grupul.Ratii >= trebuie
                ? $"Cina: −{HartaSectorului.Cate(trebuie, "rație", "rații")} {S($"(rămân {Grupul.Ratii - trebuie}{(ceaun ? "; Finn gătește la ceaun" : "")})")}"
                : R($"Nu ajung rațiile: {trebuie - Grupul.Ratii} se culcă flămânzi");
            var straja = m_Treburi.Where(kv => TreburiTabara.Toate[kv.Value].paza > 0).Select(kv => TreburiTabara.Scurt(kv.Key.fisa.nume)).ToList();
            float sansa = TreburiTabara.SansaAtac(m_Teren, foc, m_Ploua, TreburiTabara.Paza(m_Treburi.Values));
            string p = $"șansa unui atac: {Mathf.RoundToInt(sansa * 100f)}%";
            m_Straja.text = straja.Count > 0 ? $"De strajă: {string.Join(", ", straja)} {S($"({p})")}" : $"Nimeni de strajă {S($"({p})")}";
            int v = m_Membri.Sum(m => m.viata), vm = m_Membri.Sum(m => m.ViataMax);
            var semne = new List<string>();
            foreach (var m in m_Membri)
            {
                var ce = new List<string>();
                if (m.obosit) ce.Add("obosit");
                if (m.noptiSangerare > 0) ce.Add("sângerează");
                if (m.noptiOtrava > 0) ce.Add("otrăvit");
                if (ce.Count > 0) semne.Add($"{TreburiTabara.Scurt(m.fisa.nume)} {string.Join(", ", ce)}");
            }
            m_Starea.text = $"Viața grupului: {v}/{vm}{(semne.Count > 0 ? " " + S("· " + string.Join(" · ", semne)) : "")}";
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
            // the fire's light on the ground round it: breathing slowly, only a little (asked by the author)
            float z1 = Mathf.PerlinNoise(Time.time * 0.6f, 0.3f), z2 = Mathf.PerlinNoise(Time.time * 1.3f, 2.1f);
            m_Lumina.color = new Color(1f, 0.6f, 0.26f, foc * baza * (0.13f + 0.03f * z1));
            m_Miez.color = new Color(1f, 0.72f, 0.35f, foc * baza * (0.08f + 0.04f * z2));
            m_Lumina.rectTransform.localScale = Vector3.one * (1f + 0.02f * (z1 - 0.5f));

            // the group: sitting, about to fall asleep, asleep; warm by the fire, cold without it
            m_Somn = Mathf.MoveTowards(m_Somn, !m_Dormit ? 0f : m_Adormit ? 2f : 1f, Time.deltaTime / 0.9f);
            var cald = new Color(0.93f, 0.85f, 0.77f) * (m_Ploua ? 0.85f : 1f);
            var rece = new Color(0.42f, 0.47f, 0.6f);
            var nuanta = Color.Lerp(rece, cald, foc);
            float a = m_Grup.alpha;
            foreach (var o in m_Oameni)
            {
                o.sta.color = new Color(nuanta.r, nuanta.g, nuanta.b, 1f - Mathf.Clamp01(m_Somn));
                o.umbra.color = new Color(0f, 0f, 0f, 0.5f * (1f - Mathf.Clamp01(m_Somn)));
                if (o.somn == null) continue;
                o.somn.color = new Color(nuanta.r, nuanta.g, nuanta.b, m_Somn >= 2f ? 0f : Mathf.Clamp01(m_Somn));
                o.somnApoi.color = new Color(nuanta.r, nuanta.g, nuanta.b, Mathf.Clamp01(m_Somn - 1f));
            }
            // the rain falls
            if (m_Ploaie1 != null)
            {
                float p = Mathf.Lerp(0.35f, 0.75f, TimpSat.Ploaie) * a;
                var r1 = m_Ploaie1.uvRect;
                r1.y += Time.deltaTime * 1.9f;
                r1.x += Time.deltaTime * 0.45f;
                m_Ploaie1.uvRect = r1;
                m_Ploaie1.color = new Color(1f, 1f, 1f, p);
                var r2 = m_Ploaie2.uvRect;
                r2.y += Time.deltaTime * 1.4f;
                r2.x += Time.deltaTime * 0.33f;
                m_Ploaie2.uvRect = r2;
                m_Ploaie2.color = new Color(1f, 1f, 1f, p * 0.6f);
            }
        }

        bool m_Adormit, m_Strans;

        // a moment after "Dormiți": they fall asleep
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
            var n = TreburiTabara.Treci(m_Treburi, m_Teren, m_Ploua, (mz != null ? mz.Ziua : 1) + 1);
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
            string unde = m_Teren == "padure" ? "în pădure" : "în câmp";
            var jurnal = new List<string> { $"Tabără {unde}" + (m_ArdeAzi ? ", la foc" : ", fără foc") };
            jurnal.AddRange(n.jurnal);
            JurnalulDrumului.Scrie(string.Join("; ", jurnal) + ".");

            // the panel shows how the night went, and on the right what it leaves for tomorrow
            foreach (var go in new Component[] { m_Fete, m_Carduri, m_Intrebare, m_Foc, m_Cina, m_Straja, m_Starea })
                go.gameObject.SetActive(false);
            foreach (var nume in new[] { "Foc", "Cina", "Straja", "Starea" })
            {
                var ic = m_Panou.Find(nume);
                if (ic != null) ic.gameObject.SetActive(false);
            }
            m_Rezumat.gameObject.SetActive(true);
            m_Rezumat.text = string.Join("\n", n.linii) + (poveste.Length > 0 ? "\n" + poveste : "");
            float w = 900f;
            float h = m_Rezumat.GetPreferredValues(m_Rezumat.text, w, 2000f).y + 8f;
            Ui.Pune(m_Rezumat.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(30f, -62f));
            m_Maine.gameObject.SetActive(true);
            m_Maine.text = $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>Mâine</color>\n" + (n.maine.Count > 0 ? string.Join("\n", n.maine.Select(x => "· " + x)) : $"<color=#{ColorUtility.ToHtmlStringRGB(Stins)}><i>O zi ca oricare alta.</i></color>");
            float hm = m_Maine.GetPreferredValues(m_Maine.text, 460f, 2000f).y + 8f;
            Ui.Pune(m_Maine.rectTransform, Vector2.up, Vector2.up, new Vector2(460f, hm), new Vector2(960f, -62f));
            m_Panou.sizeDelta = new Vector2(m_Panou.sizeDelta.x, Mathf.Max(InaltimePanou, 62f + Mathf.Max(h, hm + 70f) + 40f));
            m_DormitiText.text = "La drum, în zori";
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
