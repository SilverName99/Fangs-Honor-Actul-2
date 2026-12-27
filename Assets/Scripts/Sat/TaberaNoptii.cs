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
    /// forest or in the open, with the fire burning or out), its sound, and the evening: one talks to one of the group at a
    /// time, over the fire and on the tray under it (TaberaNoptii.Panoul.cs). "Dormi" lets the night pass, and tells how it
    /// went (TaberaNoptii.Noaptea.cs). How good each one is and what the night gives are PROVISIONAL (proposed by Claude).
    /// </summary>
    public partial class TaberaNoptii : MonoBehaviour
    {
        /// <summary>The camp is on the screen (the map's icon hides under it).</summary>
        public static bool Deschisa => Ferestre.Deschisa<TaberaNoptii>();

        [Uitat("only not to hear the same talk two nights in a row")] static string s_Povestit;   // how last night's talk at the fire began

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaPovestea() => s_Povestit = null;

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Pagina);
        void OnDisable() => Ferestre.Inchide(this);

        // a little talk at the fire, only among those in the group (PROVISIONAL, proposed by Claude)
        static readonly (string cine, string text)[][] k_Povesti =
        {
            new[] { ("Finn", "Dacă tot nu dormim, cine știe o poveste?"), ("Fratele Elian", "Una veche: despre lumina care a ținut piept primei ierni."), ("Vale", "Spune-o, frate Elian. Noaptea e lungă.") },
            new[] { ("Vale", "Mama spunea că focul ține lupii departe."), ("Finn", "Și pe hoți. În afară de mine.") },
            new[] { ("Fratele Elian", "Mâine, la prima rază, ne rugăm, apoi plecăm."), ("Finn", "Voi vă rugați. Eu mai dorm puțin.") },
            new[] { ("Finn", "Mama m-a pus să-i jur că mănânc la timp."), ("Vale", "Și ții jurământul?"), ("Finn", "La cină, da. La prânz mai uit.") },
            new[] { ("Vale", "Mă întreb ce a găsit Kaia în pădurile tăcute."), ("Fratele Elian", "O să aflăm când o revedem. Era sigură că ne mai vedem.") },
        };

        /// <summary>How those heard on this journey began: one not heard yet comes first.</summary>
        [Salvat] static readonly HashSet<string> s_Povestite = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaPovestile() => s_Povestite.Clear();

        /// <summary>"La drum" was clicked: the night can pass.</summary>
        public bool Gata { get; private set; }

        TemaInterfata m_Tema;
        InterfataSat m_Ui;
        Forme m_Forme;
        CanvasGroup m_Grup;
        Image m_Aprins, m_Stins, m_Zorii, m_Lumina, m_Miez, m_Intuneric;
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
        string m_Teren;
        Calatoria.LocDePopas m_Popas;   // the stop's name and rule for tonight (null = an ordinary camp)
        bool m_Dormit;

        /// <summary>The camp on the interface's canvas, just over <paramref name="peste"/> (what it comes to cover: the sector's map; null: nothing, it is the
        /// lowest) and under the rest of the interface. (By its place, not by a number: a mission's place shown from the book had come
        /// under the map, and the camp was then put under the map too, with its names and its road over the fire.)</summary>
        public static TaberaNoptii Arata(InterfataSat ui, Transform peste, string teren = null)
        {
            VremeaDrumului.Potriveste(TimpSat.Momentul);   // the night's own weather, before the camp looks whether it rains
            var root = Ui.Nou("Tabara", ui.Panza);
            Ui.Umple(root);
            root.SetSiblingIndex(peste != null ? peste.GetSiblingIndex() + 1 : 0);
            var t = root.gameObject.AddComponent<TaberaNoptii>();
            t.m_Ui = ui;
            t.m_Tema = ui.tema;
            t.m_Forme = new Forme();
            t.m_Teren = teren ?? Calatoria.TerenulTaberei ?? "campie";
            t.m_Popas = Calatoria.PopasulDeAcum();
            t.Construieste(root);
            return t;
        }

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
            // (in the rain the fire that is out has a ground of its own: the same water, the same small roof as while it burns,
            // low clouds instead of stars; whoever has no such picture keeps the dry one)
            var stinsPloaie = m_Ploua ? Tava.Piesa($"Tabara/{(padure ? "padure" : "camp")}_stinsa_ploaie") : null;
            if (stinsPloaie != null) stins = stinsPloaie;
            m_Focul = padure ? new Vector2(0.530f, 0.502f) : new Vector2(0.496f, 0.517f);
            m_Aprins = Fundal("Focul arde", root, aprins);
            m_Stins = Fundal("Focul stins", root, stins);
            // the same camp at dawn, the fire burnt down
            var zori = Tava.Piesa($"Tabara/{(padure ? "padure" : "camp")}_zori{(m_Ploua ? "_ploaie" : "")}");
            if (zori != null) (m_Zorii = Fundal("Zorii", root, zori)).color = Color.clear;

            // over the picture, in its own pixels: the light round the fire, then the group
            var scena = Ui.Nou("Scena", root);
            scena.pivot = k_PeLat;
            var fit = scena.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            // the dark away from the fire, a little (the light is only there), and the fire's warmth breathing on
            // the ground round it, slowly and only there (asked by the author: the flicker was too much)
            m_Intuneric = Ui.Imagine("Intuneric", scena, Departe(), new Color(0.02f, 0.02f, 0.05f, k_Intuneric));
            m_Intuneric.raycastTarget = false;
            Pune(m_Intuneric.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f, 3400f, 2300f);
            float mare = m_Ploua ? 0.7f : 1f;
            m_Lumina = Ui.Imagine("Lumina focului", scena, m_Forme.pata, new Color(1f, 0.6f, 0.26f, 0f));
            m_Lumina.raycastTarget = false;
            Pune(m_Lumina.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f + 20f, 700f * mare, 360f * mare);
            m_Miez = Ui.Imagine("Miezul focului", scena, m_Forme.pata, new Color(1f, 0.72f, 0.35f, 0f));
            m_Miez.raycastTarget = false;
            Pune(m_Miez.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f, 260f * mare, 170f * mare);
            Grupul_(scena, padure);

            // the night's sound only (asked by the author), and the rain's when it rains
            m_Sunet = Bucla(root, Calatoria.TaberaSunet);
            if (m_Ploua) CadePloaia(root);

            Panoul(root);   // the evening: who does what tonight, and what it brings (TaberaNoptii.Panoul.cs)
            StartCoroutine(Intra());
        }

        // a camp icon by its name (ink on parchment, like the fight's; Assets/Art/Interfata/Tabara), or the tent
        Sprite Iconita(string nume) => nume != null && Calatoria.IconiteTabara.TryGetValue(nume, out var s) && s != null ? s : m_Tema.iconCort;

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

        // the rain falling over the camp, and its sound
        void CadePloaia(RectTransform root)
        {
            m_Ploaie1 = Ploaie("Ploaia", root, 0.9f);
            m_Ploaie2 = Ploaie("Ploaia aproape", root, 0.55f);
            m_SunetPloaie = Bucla(root, Calatoria.TaberaPloaie);
            if (m_Panou == null) return;
            // (begun at dawn: under the tray, as the one of the evening)
            m_Ploaie1.transform.SetSiblingIndex(m_Panou.GetSiblingIndex());
            m_Ploaie2.transform.SetSiblingIndex(m_Panou.GetSiblingIndex());
        }

        // The dawn has a weather of its own (VremeaDrumului): it may bring rain over a camp that was dry, or stop the night's.
        // Its picture is taken before it shows, by what comes; the rain itself, when it comes.
        void ZoriiVin()
        {
            m_SpreZori = true;
            if (m_Zorii == null || m_Ploua || !(VremeaDrumului.Zori >= VremeaDrumului.Ploaie)) return;
            var uzi = Tava.Piesa($"Tabara/{(m_Teren == "padure" ? "padure" : "camp")}_zori_ploaie");
            if (uzi != null) m_Zorii.sprite = uzi;
        }

        // how much of the rain there is: all of it while it rains, none once it has stopped
        static float CatPloua => Mathf.Clamp01(TimpSat.Ploaie / 0.2f);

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

        // the first plan for the night (PROVISIONAL, proposed by Claude): the rest rest; the best at it gathers wood
        // when there is little; Elian tends the wounds, or makes the tea when someone is poisoned, bleeding or tired;
        // Kaia hunts when the rations run low, else Finn cooks; Bram mends dented armour; Roderick keeps the watch;
        // and a word given is kept whenever somebody can be spared for it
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
            // what there surely is to eat tonight (of it, in the forest, the zimbrac takes his)
            int damb = Animale.DinDesagi(m_Teren);
            int Hrana() => Mathf.Max(0, Grupul.Ratii + (m_Treburi.ContainsValue(Treaba.Vanatoarea) ? SocotealaNoptii.Vanatul(m_Teren).min : 0) - damb);
            var elian = Cu("Fratele Elian");
            if (elian != null)
            {
                if (m_Membri.Any(m => m.viata < m.ViataMax * 3 / 4 || m.noptiRanaGrea > 0)) Pune(elian, Treaba.Oblojirea);
                else if (m_Membri.Any(m => (m.obosit && m.noptiFlamand < TreburiTabara.FlamandObosit) || m.noptiSangerare > 0 || m.noptiOtrava > 0)) Pune(elian, Treaba.Musetel);
            }
            if (Grupul.Ratii - damb < m_Membri.Count * 2)
            {
                bool vaneaza = Cu("Kaia și Ember") != null;
                if (vaneaza) Pune(Cu("Kaia și Ember"), Treaba.Vanatoarea);
                if (Cu("Finn") != null && Hrana() > 0 && (!vaneaza || Hrana() < m_Membri.Count)) Pune(Cu("Finn"), Treaba.LaCeaun);   // (both, when there is not enough for tonight)
            }
            if (Cu("Bram") != null && m_Membri.Any(m => m.armura < m.ArmuraMax)) Pune(Cu("Bram"), Treaba.Nicovala);
            if (Cu("Roderick") != null && TreburiTabara.DeCeNu(Cu("Roderick"), Treaba.StrajaVeteranului) == null && TreburiTabara.Regula(m_Popas, "atac", 1f) > 0f) Pune(Cu("Roderick"), Treaba.StrajaVeteranului);   // (nothing comes under the castle's wall)
            // (the word given to Roderick: somebody awake every night, wherever they sleep. He himself, if he can; else one still free,
            // before the best of them goes for wood; else one taken from his work, if no other word is broken by it)
            int Rupte() => GrupulPeDrum.SeCalca(m_Treburi, m_Membri.Count - TreburiTabara.Satui(m_Membri.Count, Hrana(), m_Treburi.ContainsValue(Treaba.LaCeaun)), m_Popas).Count;
            int rupte = Rupte();
            if (rupte > 0)
                foreach (var m in m_Membri.Where(x => TreburiTabara.DeCeNu(x, Treaba.Straja) == null).OrderBy(x => !liberi.Contains(x)).ThenBy(x => x.fisa.nume != "Roderick").ToList())
                {
                    var avea = m_Treburi[m];
                    m_Treburi[m] = m.fisa.nume == "Roderick" ? Treaba.StrajaVeteranului : Treaba.Straja;
                    if (Rupte() < rupte) { liberi.Remove(m); break; }
                    m_Treburi[m] = avea;
                }
            if (Grupul.Lemne < 2 && liberi.Count > 0) Pune(liberi.OrderByDescending(TreburiTabara.PricepereLemne).First(), Treaba.Lemne);
        }

        // the fire most likely burns tonight: with what is carried, what the stop gives, what those gathering may find
        bool Foc(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi) => TreburiTabara.SansaFocului(treburi, m_Teren, m_Popas) >= 0.7f;
        bool FocAcum => Foc(m_Treburi);

        float k_Intuneric => m_Ploua ? 0.3f : 0.22f;
        float m_Zori;   // 0 the night, 1 the dawn

        void Update()
        {
            if (m_Aprins == null) return;
            Taste();
            // the dawn comes over the same camp: the fire is ash, the dark goes away; but with the wolves near it closes in
            if (m_SpreZori) m_Zori = Mathf.MoveTowards(m_Zori, 1f, Time.deltaTime / 1.3f);
            if (m_Zorii != null) m_Zorii.color = new Color(1f, 1f, 1f, m_Zori);
            var bezna = m_Intuneric.color;
            bezna.a = Mathf.MoveTowards(bezna.a, k_Intuneric * (m_Lupi != null ? 2.6f : 1f - 0.8f * m_Zori), Time.deltaTime / 1.5f);
            m_Intuneric.color = bezna;
            // the fire, burning or out, changes slowly
            float tinta = m_Zori <= 0f && (m_Dormit ? m_ArdeAzi : FocAcum) ? 1f : 0f;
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
            m_Somn = Mathf.MoveTowards(m_Somn, !m_Culcati ? 0f : m_Adormit ? 2f : 1f, Time.deltaTime / 0.9f);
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
            if (m_SpreZori)
            {
                if (m_Ploaie1 == null && CatPloua > 0.5f) CadePloaia((RectTransform)transform);
                Volum(a);
            }
            if (m_Ploaie1 != null)
            {
                float p = Mathf.Lerp(0.35f, 0.75f, TimpSat.Ploaie) * CatPloua * a;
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

        // a moment after they have lain down: they fall asleep (the older pictures)
        IEnumerator Adorm()
        {
            yield return new WaitForSeconds(m_Ploua ? 0.5f : 2.6f);
            m_Adormit = true;
        }

        bool m_ArdeAzi;

        // the night: the rules in TreburiTabara (who did what, the fire, the supper, the abilities, the beasts, the rest,
        // the tea), then the stories at the fire; the tray shows how it went and what it leaves for tomorrow
        void Dormiti()
        {
            if (m_Dormit) return;
            m_Dormit = true;
            m_LaTasta = null;
            m_TreceLa = 0f;
            FaraExplicatie();
            TinePlanul();
            var aseara = m_Membri.ToDictionary(m => m, m => m.viata);
            int aCata = Calatoria.Popas + 1;   // which night of the way
            var n = TreburiTabara.Treci(m_Treburi, m_Teren, m_Ploua, ZiuaMaine, m_Popas, m_VorbaCu, m_DinRucsac);
            m_ArdeAzi = n.arde;

            // the stories at the fire: "<who>|<what he says>", a row each
            string poveste = "";
            if (m_ArdeAzi)
            {
                var nume = new HashSet<string>(m_Treburi.Keys.Select(x => x.fisa.nume));
                // (nobody wonders where Kaia is while she sits there)
                var bune = k_Povesti.Where(p => p.All(r => nume.Contains(r.cine)) && !(nume.Any(x => x.StartsWith("Kaia")) && p.Any(r => r.text.Contains("Kaia")))).ToList();
                if (bune.All(x => s_Povestite.Contains(x[0].text))) s_Povestite.Clear();   // (all heard: from the beginning, but not last night's)
                if (bune.Count > 1) bune.RemoveAll(x => x[0].text == s_Povestit || s_Povestite.Contains(x[0].text));
                if (bune.Count > 0)
                {
                    var p = bune[Random.Range(0, bune.Count)];
                    s_Povestit = p[0].text;
                    s_Povestite.Add(p[0].text);
                    poveste = string.Join("\n", p.Select(r => $"{TreburiTabara.Scurt(r.cine)}|„{r.text}”"));
                }
            }

            // the journal: where they camped, the fire, what happened
            var jurnal = new List<string> { (m_Popas != null ? $"{Calatoria.Noaptea(aCata)}: {m_Popas.nume}" : $"Am făcut tabăra {Oprirea.Unde(m_Teren)}") + (m_ArdeAzi ? ", la foc" : ", fără foc") };
            jurnal.AddRange(n.jurnal);
            JurnalulDrumului.Scrie(string.Join("; ", jurnal) + ".");

            StartCoroutine(TreceNoaptea(n, aseara, poveste));   // told on the tray, one part at a time (TaberaNoptii.Noaptea.cs)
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
            // the tray takes the mouse once the camp is whole: on the road "Oprește" stands where "Dormi" comes, and a click
            // meant for it just as the evening fell put them to sleep at once
            m_PanouGrup.blocksRaycasts = false;
            for (float a = 0f; a < 1f; a += Time.deltaTime / 0.8f)
            {
                m_Grup.alpha = a;
                Volum(a);
                yield return null;
            }
            m_Grup.alpha = 1f;
            if (!m_Dormit) m_PanouGrup.blocksRaycasts = true;
            Volum(1f);
            // a named stop: where they are and what it gives, read once
            if (m_Popas != null) m_Ui.Veste(m_Popas.nume, m_Popas.text + "\n\n" + m_Popas.rand);
        }

        void Volum(float a)
        {
            if (m_Sunet != null) m_Sunet.volume = 0.8f * a;
            if (m_SunetPloaie != null) m_SunetPloaie.volume = 0.7f * a * Mathf.Lerp(0.6f, 1f, TimpSat.Ploaie) * CatPloua;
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
            m_Ui.AscundeHud(false);
            Destroy(gameObject);
        }
    }
}
