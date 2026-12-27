using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// The time of day and the weather of a scene, from lights, colours and particles only (no other images).
    /// A moment sets the colour and strength of the global 2D light, a colour for each background layer, how lit the
    /// torches are and how visible the stars are. The weather goes over the moment: it makes the light greyer and
    /// weaker, sinks the far layers into fog (sheets of fog in front of them, fog drifting behind the characters and
    /// along the ground), lets rain fall (with splashes on the road when it pours, and drops sliding down the screen, as
    /// on a wet lens, bending what is behind them: few and faint in light rain, many and clear in a downpour), dims the
    /// torches and hides the stars. Both change smoothly. The light follows an hour of the day (<see cref="Ora"/>, shown by
    /// the day/night clock): each moment is whole at its hour (<see cref="OreleZilei"/>, the same for every scene) and the
    /// light passes from one to the next in between, so
    /// a fight's rounds, each moving the hour on a little, take it slowly towards evening. Choosing a moment moves the
    /// hour forward to it. It hears no keys: the moment, the hour and the weather are changed from the test panel (F2),
    /// whose test keys (1-4 the moment, V the next weather, S the stars) work only while it is open. A scene loaded
    /// with <see cref="Cerut"/> / <see cref="CerutaVreme"/> set (by the test panel) starts with them.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]   // statics back to their start values on each Play
    public partial class MomentulZilei : MonoBehaviour
    {
        [System.Serializable]
        public class Moment
        {
            public string nume;

            [Tooltip("Culoarea luminii generale 2D.")]
            public Color lumina = Color.white;

            [Tooltip("Tăria luminii generale.")]
            public float intensitate = 1f;

            [Tooltip("Culoarea fiecărui strat, în ordinea din „Straturi”.")]
            public Color[] straturi = new Color[0];

            [Tooltip("Cât de aprinse sunt torțele (0..1).")]
            [Range(0f, 1f)] public float torte;

            [Tooltip("Cât de mult se văd stelele (0..1).")]
            [Range(0f, 1f)] public float stele;
        }

        [System.Serializable]
        public class Vreme
        {
            public string nume;

            [Tooltip("Cât din tăria luminii rămâne (1 = toată).")]
            public float lumina = 1f;

            [Tooltip("Cât de cenușii devin lumina și straturile (0..1).")]
            [Range(0f, 1f)] public float gri;

            [Tooltip("Cât de deasă e ceața (0..1).")]
            [Range(0f, 1f)] public float ceata;

            [Tooltip("Cât de tare plouă (0..1; de la jumătate în sus sar și stropi pe drum).")]
            [Range(0f, 1f)] public float ploaie;

            [Tooltip("Cât din lumina torțelor rămâne (1 = toată).")]
            [Range(0f, 1f)] public float torte = 1f;

            [Tooltip("Cât acoperă norii cerul (0..1): cerul pictat al vremii rele (NoriPloaie), iar lumina de afară se răcește.")]
            [Range(0f, 1f)] public float nori;
        }

        /// <summary>The moment the next scene starts with (set by the test panel); null: the scene's own.</summary>
        [Uitat("asked of the next scene")] public static int? Cerut;

        /// <summary>The weather the next scene starts with (set by the test panel); null: the scene's own.</summary>
        [Uitat("asked of the next scene; a save keeps the hour and the weather above the state")] public static int? CerutaVreme;

        /// <summary>The day and the hour asked for at the next start, as hours since the first day's midnight (a walk
        /// going from the sector's map to the road and back keeps its time); used once.</summary>
        [Uitat("asked of the next scene; a save keeps the hour and the weather above the state")] public static float? OraCeruta;

        public Light2D luminaGenerala;

        [Tooltip("Straturile fundalului, cele care își schimbă culoarea.")]
        public SpriteRenderer[] straturi = new SpriteRenderer[0];

        [Tooltip("Torțele aprinse după moment.")]
        public List<Torta> torte = new List<Torta>();

        [Tooltip("Stelele (opțional).")]
        public ParticleSystem stele;

        [Tooltip("Dacă se văd stelele (când momentul le are).")]
        public bool cuStele = true;

        public List<Moment> momente = new List<Moment>();

        [Tooltip("Momentul de la pornire (0 = primul).")]
        public int laPornire = 1;

        [Tooltip("Cât ține trecerea de la un moment (sau o vreme) la alta, în secunde.")]
        public float durata = 2f;

        // (No keys here any more: 1–4, V and S were test keys heard in every scene, so "1" at a dialogue's answer also
        // moved the clock to the next morning. They are the test panel's now, heard only while it is open: PanouTest.)

        [Header("Noaptea pictată (satele, hărțile)")]
        [Tooltip("Noaptea are imaginile ei: vin în câteva clipe, la ora lor (OreleZilei), nu se topesc ore întregi peste cele de zi.")]
        public bool noaptePictata;

        [Tooltip("Spre ce lumină se întunecă seara imaginea de zi, sub cerul liber, până vine cea de noapte.")]
        public Moment amurg = new Moment();

        [Header("Vremea")]
        public List<Vreme> vremi = new List<Vreme>();

        [Tooltip("Vremea de la pornire (0 = prima).")]
        public int vremeLaPornire;

        [Tooltip("Pânzele de ceață din fața straturilor, de departe în aproape.")]
        public SpriteRenderer[] panzeCeata = new SpriteRenderer[0];

        [Tooltip("Cât de deasă e fiecare pânză la ceață deplină (0..1).")]
        public float[] desimePanze = new float[0];

        [Tooltip("Ceața care plutește: în spatele personajelor și la sol, prin fața lor.")]
        public ParticleSystem[] ceataPlutind = new ParticleSystem[0];

        [Tooltip("Cât de deasă e fiecare la ceață deplină (0..1).")]
        public float[] desimePlutire = new float[0];

        public ParticleSystem ploaie;

        [Tooltip("Stropii care sar de pe drum când toarnă.")]
        public ParticleSystem stropi;

        [Tooltip("Câte picături pe secundă la ploaie deplină.")]
        public float picaturi = 2400f;

        [Tooltip("Câți stropi pe secundă sar de pe drum la ploaie deplină.")]
        public float stropiPeSecunda = 180f;

        [Tooltip("De la ce înălțime cad picăturile până jos, în unități (pentru cât trăiesc).")]
        public float cadere = 30f;

        [Tooltip("Bălțile de pe drum: apar când toarnă.")]
        public SpriteRenderer[] balti = new SpriteRenderer[0];

        [Tooltip("Cercurile picăturilor pe bălți.")]
        public ParticleSystem[] cercuri = new ParticleSystem[0];

        [Tooltip("Câte cercuri pe secundă pe o baltă, când toarnă.")]
        public float cercuriPeSecunda = 9f;

        [Tooltip("Picăturile de pe ecran (ca pe o lentilă udă).")]
        public ParticleSystem picaturiEcran;

        [Tooltip("Câte picături pe ecran pe secundă la ploaie deplină.")]
        public float picaturiEcranPeSecunda = 2.5f;

        /// <summary>The moment nearest to the hour now (the one the light is closest to).</summary>
        public int Curent { get; private set; }
        public int VremeaCurenta { get; private set; }

        /// <summary>The hour of the day now, 0..24 (the clock shows it).</summary>
        public float Ora => Mathf.Repeat(m_Ora, 24f);

        /// <summary>The day of the game, from 1: one more each time the hour passes midnight (<see cref="Calendar"/>).</summary>
        public int Ziua => 1 + Mathf.FloorToInt(m_Ora / 24f);

        /// <summary>True while the hour is moving towards a new one.</summary>
        public bool OraSeMisca => m_OraT < 1f;

        /// <summary>The moment now, mixed from the two around the hour (null before the first is applied).</summary>
        public Moment Acum => m_M;

        /// <summary>The weather now, mixed while it changes (null before the first is applied).</summary>
        public Vreme VremeAcum => m_V;

        // The project enters Play without reloading the scripts (Enter Play Mode Options), so what a test asked for
        // would stay for the next Play: forgotten at each start.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaCererile()
        {
            Cerut = null;
            CerutaVreme = null;
            OraCeruta = null;
        }

        const float k_VineNoaptea = 1.5f;   // how long the night's picture takes to come, in seconds
        static readonly Color k_SubNori = new Color(0.82f, 0.94f, 1.07f);       // what a covered sky makes of the light
        // the roads' fog, thinner than their scenes were built with (decided by the author, 27 December 2026: it covered too much);
        // the village's is as Surse/Baum/vreme.txt says
        const float k_CeataPeDrum = 0.6f;
        static readonly Color k_CeataNoaptea = new Color(0.36f, 0.42f, 0.6f);   // fog and rain over a picture of the night

        /// <summary>The light now, moment and weather, as the colour of a sprite: what an unlit one is multiplied by to match
        /// the lit ones around it (the light's colour counts as it is written, a sprite's is first turned to linear).</summary>
        public Color LuminaAcum { get; private set; } = Color.white;

        Moment m_M;
        float m_Ora = 13f, m_OraDe, m_OraSpre, m_OraT = 1f, m_OraDurata = 2f;
        bool m_SubCer = true, m_CuNoapte = true;   // the place seen (Loc)
        float m_Pictata;                           // 0..1: how much its night picture covers the day's
        Vreme m_V, m_VDe, m_VSpre;
        float m_VT = 1f;
        MaterialPropertyBlock m_Bloc;
        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");
        readonly Vreme m_Senin = new Vreme { nume = "senin" };

        void Awake()
        {
            // the fog sheets are plain colour: a white square, coloured and faded by the weather
            var alb = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                                    new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width);
            foreach (var p in panzeCeata)
                if (p != null && p.sprite == null)
                    p.sprite = alb;
            if (cercuri.Length > 0)
            {
                Material inel = null;
                foreach (var c in cercuri)
                {
                    if (c == null) continue;
                    var r = c.GetComponent<ParticleSystemRenderer>();
                    if (inel == null && r.sharedMaterial != null)
                    {
                        inel = new Material(r.sharedMaterial) { name = "Cerc" };
                        inel.SetTexture("_BaseMap", Cerc());
                    }
                    r.sharedMaterial = inel;
                }
            }
            if (picaturiEcran != null)
            {
                // only the rivulets show (no drop head); they bend what is behind them (shader FangsHonor/PicaturaEcran)
                var r = picaturiEcran.GetComponent<ParticleSystemRenderer>();
                if (r.trailMaterial != null)
                {
                    var dara = new Material(r.trailMaterial) { name = "Dara" };
                    dara.SetTexture("_BaseMap", Dara());
                    r.trailMaterial = dara;
                }
            }
        }

        /// <summary>A ripple on a puddle (64×64): a thin soft ring.</summary>
        static Texture2D Cerc()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "Cerc" };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                float ring = Mathf.Clamp01(1f - Mathf.Abs(Mathf.Sqrt(u * u + v * v) - 0.8f) / 0.12f);
                px[y * n + x] = new Color(1f, 1f, 1f, ring * ring);
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        /// <summary>The rivulet a sliding drop leaves (32×32, along u from the running end, across v): rounded across, round
        /// at its running end and narrowing to a rounded tip at the other, so neither end looks cut off; its normal across
        /// it in R (0.5 = flat).</summary>
        static Texture2D Dara()
        {
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "Dara" };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float across = (y + 0.5f) / n * 2f - 1f, along = (x + 0.5f) / n;
                float cap = Mathf.Clamp01(along / 0.15f);                                     // the running end, rounded
                float tip = Mathf.Clamp01((1f - along) / 0.35f);                              // the other end, tapering
                float halfWidth = Mathf.Min(Mathf.Sqrt(Mathf.Max(0f, cap * (2f - cap))), Mathf.Sqrt(tip) * (0.4f + 0.6f * tip));
                float mask = Mathf.Clamp01((halfWidth - Mathf.Abs(across)) / 0.35f);
                px[y * n + x] = new Color(0.5f + 0.5f * across, 0.5f, 0f, mask);
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        void Start()
        {
            Curent = Mathf.Clamp(Cerut ?? laPornire, 0, Mathf.Max(0, momente.Count - 1));
            VremeaCurenta = Mathf.Clamp(CerutaVreme ?? vremeLaPornire, 0, Mathf.Max(0, vremi.Count - 1));
            m_V = vremi.Count > 0 ? vremi[VremeaCurenta] : m_Senin;
            AplicaAcum(Curent);
            if (OraCeruta.HasValue)
            {
                PuneOraTotala(OraCeruta.Value);
                OraCeruta = null;
            }
        }

        /// <summary>
        /// Goes to moment i over <see cref="durata"/> seconds: the hour moves forward to the moment's hour (through the
        /// moments between, so from noon to night the light passes through evening).
        /// </summary>
        public void Schimba(int i)
        {
            if (i < 0 || i >= momente.Count)
                return;
            float inainte = Mathf.Repeat(OreleZilei.Ora(i) - Ora, 24f);
            if (inainte > 0.01f)
                MutaOra(m_Ora + inainte, durata);
            Curent = i;
        }

        /// <summary>Moves the hour forward by <paramref name="ore"/> hours over <paramref name="secunde"/> seconds (a fight's round: 10 minutes).</summary>
        public void AvanseazaOra(float ore, float secunde)
        {
            float de = m_OraT < 1f ? m_OraSpre : m_Ora;   // a move already under way: the new one starts where it ends
            MutaOra(de + ore, secunde);
        }

        /// <summary>The hours since the first day's midnight: the day and the hour together (the sector's map walks on it).</summary>
        public float OraTotala => m_Ora;

        /// <summary>The hour the clock is moving to, or the hour now when it stands (hours since the first day's
        /// midnight): what a change of scene hands over, so that hours being spent (the time lost at an event on the
        /// road, a night) are not cut short by leaving the scene while they pass.</summary>
        public float OraTotalaTinta => m_OraT < 1f ? m_OraSpre : m_Ora;

        /// <summary>The day of <see cref="OraTotalaTinta"/>: what is written down or counted while the hours of a sleep
        /// pass belongs to it, not to an hour on the way there.</summary>
        public int ZiuaTinta => 1 + Mathf.FloorToInt(OraTotalaTinta / 24f);

        /// <summary>The day and the hour at once, as hours since the first day's midnight (a walk on the sector's map).</summary>
        public void PuneOraTotala(float ore)
        {
            bool salt = Mathf.Abs(ore - m_Ora) > 1f;   // (not a step of a walk: the night's picture of the new hour at once)
            m_Ora = Mathf.Max(0f, ore);
            m_OraT = 1f;
            if (salt) m_Pictata = Pictata;
            LaOra();
        }

        /// <summary>The hour, at once (0..24), on the same day.</summary>
        public void SeteazaOra(float ora)
        {
            m_Ora = Mathf.Floor(m_Ora / 24f) * 24f + Mathf.Repeat(ora, 24f);
            m_OraT = 1f;
            m_Pictata = Pictata;
            LaOra();
        }

        /// <summary>The place seen from now on, where the night is a picture: under the open sky or not (in a room the dusk
        /// doesn't come: the evening's light stays until the night), and whether it has a night picture (without one, the
        /// evening's light stays all night, as in Act 1's taproom). The picture of this hour is there at once.</summary>
        public void Loc(bool subCer, bool cuNoapte)
        {
            m_SubCer = subCer;
            m_CuNoapte = cuNoapte;
            if (!noaptePictata || m_M == null) return;
            m_Pictata = Pictata;
            LaOra();
        }

        // 1 while the night's picture is the one to be seen; the few minutes of the way into a place count as passed, as for
        // its people (TimpSat.OraLocului)
        float Pictata => noaptePictata && OreleZilei.NoaptePictata(Mathf.Repeat(m_OraT < 1f && m_OraSpre - m_Ora <= 0.26f ? m_OraSpre : m_Ora, 24f)) ? 1f : 0f;

        void LaOra()
        {
            m_M = MomentLaOra(out int aproape);
            Curent = aproape;
            Compune();
        }

        void MutaOra(float spre, float secunde)
        {
            m_OraDe = m_Ora;
            m_OraSpre = spre;
            m_OraDurata = Mathf.Max(0.01f, secunde);
            m_OraT = 0f;
        }

        /// <summary>The light at the hour now: the two moments around it, mixed by how far it is between them
        /// (<see cref="OreleZilei"/>).</summary>
        Moment MomentLaOra(out int aproape)
        {
            aproape = Mathf.Clamp(Curent, 0, Mathf.Max(0, momente.Count - 1));
            if (momente.Count <= OreleZilei.Noapte) return momente.Count > 0 ? momente[aproape] : null;
            var (de, spre, cat) = OreleZilei.La(Ora);
            aproape = cat < 0.5f ? de : spre;
            if (!noaptePictata) return de == spre ? momente[de] : Amesteca(momente[de], momente[spre], Lin(cat));
            // the light of the day's picture, until the night's covers it (that one is painted dark, so its light is white; it
            // grows late, or the day still to be seen under the night would flash)
            var m = Amesteca(DeZi(de), DeZi(spre), Lin(cat));
            if (m_CuNoapte) m = Amesteca(m, momente[OreleZilei.Noapte], Mathf.Pow(m_Pictata, 4f));
            m.stele = m_Pictata;
            return m;
        }

        Moment DeZi(int i) => i != OreleZilei.Noapte ? momente[i] : m_SubCer ? amurg : momente[OreleZilei.Seara];

        /// <summary>Goes to weather i over <see cref="durata"/> seconds.</summary>
        public void SchimbaVremea(int i)
        {
            if (i < 0 || i >= vremi.Count)
                return;
            m_VDe = m_V ?? vremi[i];
            m_VSpre = vremi[i];
            m_VT = 0f;
            VremeaCurenta = i;
        }

        /// <summary>Moment i at once (also in edit mode), with the weather there is now; the hour goes to the moment's hour.</summary>
        public void AplicaAcum(int i)
        {
            if (i < 0 || i >= momente.Count)
                return;
            Curent = i;
            m_M = momente[i];
            m_Ora = OreleZilei.Ora(i);
            m_OraT = 1f;
            m_Pictata = Pictata;
            Compune();
        }

        /// <summary>Weather i at once (also in edit mode).</summary>
        public void AplicaVremeaAcum(int i)
        {
            if (i < 0 || i >= vremi.Count)
                return;
            VremeaCurenta = i;
            m_V = vremi[i];
            m_VT = 1f;
            Compune();
        }

        /// <summary>Shows or hides the stars (the test panel).</summary>
        public void ComutaStelele()
        {
            cuStele = !cuStele;
            Compune();
        }

        void Update()
        {
            bool schimbat = false;
            float pictata = Pictata;
            if (m_OraT < 1f || m_Pictata != pictata)
            {
                if (m_OraT < 1f)
                {
                    m_OraT = Mathf.Min(1f, m_OraT + Time.deltaTime / m_OraDurata);
                    m_Ora = Mathf.Lerp(m_OraDe, m_OraSpre, Lin(m_OraT));
                }
                m_Pictata = Mathf.MoveTowards(m_Pictata, pictata, Time.deltaTime / k_VineNoaptea);
                m_M = MomentLaOra(out int aproape);
                Curent = aproape;
                schimbat = true;
            }
            if (m_VT < 1f)
            {
                m_VT = Mathf.Min(1f, m_VT + Time.deltaTime / Mathf.Max(0.01f, durata));
                m_V = Amesteca(m_VDe, m_VSpre, Lin(m_VT));
                schimbat = true;
            }
            if (schimbat)
                Compune();
        }

        static float Lin(float t) => t * t * (3f - 2f * t);

        static Moment Amesteca(Moment a, Moment b, float t)
        {
            var m = new Moment
            {
                nume = t < 0.5f ? a.nume : b.nume,
                lumina = Color.Lerp(a.lumina, b.lumina, t),
                intensitate = Mathf.Lerp(a.intensitate, b.intensitate, t),
                straturi = new Color[Mathf.Max(a.straturi.Length, b.straturi.Length)],
                torte = Mathf.Lerp(a.torte, b.torte, t),
                stele = Mathf.Lerp(a.stele, b.stele, t),
            };
            for (int i = 0; i < m.straturi.Length; i++)
                m.straturi[i] = Color.Lerp(i < a.straturi.Length ? a.straturi[i] : Color.white, i < b.straturi.Length ? b.straturi[i] : Color.white, t);
            return m;
        }

        static Vreme Amesteca(Vreme a, Vreme b, float t) => new Vreme
        {
            nume = t < 0.5f ? a.nume : b.nume,
            lumina = Mathf.Lerp(a.lumina, b.lumina, t),
            gri = Mathf.Lerp(a.gri, b.gri, t),
            ceata = Mathf.Lerp(a.ceata, b.ceata, t),
            ploaie = Mathf.Lerp(a.ploaie, b.ploaie, t),
            torte = Mathf.Lerp(a.torte, b.torte, t),
            nori = Mathf.Lerp(a.nori, b.nori, t),
        };

        static Color Gri(Color c)
        {
            float g = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
            return new Color(g, g, g, c.a);
        }

        // The moment with the weather over it, on the lights, layers, torches, stars, fog and rain.
        void Compune()
        {
            if (m_M == null)
                return;
            var m = m_M;
            var v = m_V ?? m_Senin;

            var lumina = Color.Lerp(m.lumina, Gri(m.lumina), v.gri);
            if (m_SubCer) lumina *= Color.Lerp(Color.white, k_SubNori, 0.6f * v.nori + 0.4f * v.ploaie);
            float tarie = m.intensitate * v.lumina;
            if (luminaGenerala != null)
            {
                luminaGenerala.color = lumina;
                luminaGenerala.intensity = tarie;
            }
            LuminaAcum = new Color(lumina.r * tarie, lumina.g * tarie, lumina.b * tarie).gamma;
            for (int i = 0; i < straturi.Length && i < m.straturi.Length; i++)
                if (straturi[i] != null)
                {
                    var c = Color.Lerp(m.straturi[i], Gri(m.straturi[i]), v.gri * 0.8f);
                    c.a = straturi[i].color.a;
                    straturi[i].color = c;
                }
            foreach (var t in torte)
                if (t != null)
                {
                    t.aprinsa = m.torte;
                    t.vreme = v.torte;
                }
            Culoare(stele, Color.white, (cuStele ? m.stele : 0f) * (1f - Mathf.Max(v.ceata, v.ploaie)));

            // fog and rain take the colour of the light: pale grey by day, dark blue-grey at night; over a picture of the
            // night (painted dark, under a white light) they are given it, and the fog thins, or they would wash it grey
            float noapte = noaptePictata && m_CuNoapte ? m_Pictata : 0f;
            var intuneric = Color.Lerp(Color.white, k_CeataNoaptea, noapte);
            var ceata = Color.Lerp(Gri(lumina), lumina, 0.3f) * Mathf.Clamp(0.75f * tarie, 0.08f, 0.85f) * intuneric;
            float desime = v.ceata * (panzeCeata.Length > 1 ? k_CeataPeDrum : 1f);
            for (int i = 0; i < panzeCeata.Length; i++)
                if (panzeCeata[i] != null)
                {
                    float a = desime * (i < desimePanze.Length ? desimePanze[i] : 0f) * (1f - 0.5f * noapte);
                    panzeCeata[i].color = new Color(ceata.r, ceata.g, ceata.b, a);
                    panzeCeata[i].enabled = a > 0.001f;
                }
            for (int i = 0; i < ceataPlutind.Length; i++)
                Culoare(ceataPlutind[i], ceata, desime * (i < desimePlutire.Length ? desimePlutire[i] : 0f));

            var apa = Color.Lerp(Gri(lumina), lumina, 0.2f) * Mathf.Clamp(0.9f * tarie, 0.18f, 0.95f) * intuneric;
            if (ploaie != null)
            {
                float viteza = Mathf.Lerp(13f, 24f, v.ploaie);
                var e = ploaie.emission;
                e.rateOverTime = picaturi * v.ploaie * v.ploaie;   // light rain is sparse, a downpour very dense
                var vel = ploaie.velocityOverLifetime;
                vel.x = new ParticleSystem.MinMaxCurve(-Mathf.Lerp(1.5f, 4.5f, v.ploaie));
                vel.y = new ParticleSystem.MinMaxCurve(-viteza);
                var main = ploaie.main;
                main.startLifetime = cadere / viteza;
                Culoare(ploaie, apa, Mathf.Lerp(0.6f, 1f, v.ploaie), v.ploaie > 0.001f || ploaie.particleCount > 0);
            }
            float toarna = Mathf.Clamp01((v.ploaie - 0.5f) * 2f);   // a downpour: puddles, ripples, splashes
            foreach (var b in balti)
                if (b != null)
                {
                    b.color = new Color(1f, 1f, 1f, toarna);
                    b.enabled = toarna > 0.001f;
                }
            foreach (var c in cercuri)
                if (c != null)
                {
                    var e = c.emission;
                    e.rateOverTime = cercuriPeSecunda * toarna;
                    Culoare(c, Color.Lerp(apa, Color.white, 0.3f), 0.8f * toarna, toarna > 0.001f || c.particleCount > 0);
                }
            if (picaturiEcran != null)
            {
                var e = picaturiEcran.emission;
                e.rateOverTime = picaturiEcranPeSecunda * Mathf.Pow(v.ploaie, 1.3f);   // light rain: about one a second; a downpour: a few more
                Culoare(picaturiEcran, Color.Lerp(apa, Color.white, 0.5f), 0.25f + 0.65f * v.ploaie * v.ploaie,
                        v.ploaie > 0.001f || picaturiEcran.particleCount > 0);
            }
            if (stropi != null)
            {
                float s = Mathf.Clamp01((v.ploaie - 0.5f) * 2f);
                var e = stropi.emission;
                e.rateOverTime = stropiPeSecunda * s;
                Culoare(stropi, apa, 1f, s > 0.001f || stropi.particleCount > 0);
            }
        }

        // A particle system's colour and opacity, through its renderer (also for the particles already there).
        void Culoare(ParticleSystem ps, Color c, float a, bool? vizibil = null)
        {
            if (ps == null)
                return;
            var r = ps.GetComponent<ParticleSystemRenderer>();
            m_Bloc ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(m_Bloc);
            m_Bloc.SetColor(k_BaseColor, new Color(c.r, c.g, c.b, a));
            r.SetPropertyBlock(m_Bloc);
            r.enabled = vizibil ?? a > 0.001f;
        }
    }
}
