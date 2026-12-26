using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// Sets up a test fight: allies on the left, enemies on the right, each side on 2 lines (the upper one further back
    /// on the road, drawn behind, each place right above one of the lower line) with 3 places each: front (towards the
    /// middle), middle and back. Places fill from the
    /// front: front low, front high, middle low, middle high, back low, back high. With <see cref="peTotEcranul"/> the
    /// columns spread with the camera, from the gap in the middle to the screen's edges. Everyone stands in the fighting stance,
    /// each starting their loop at another point. Who fights comes from the test panel (<see cref="Cerut"/>: one sheet
    /// per place, each with its prefab and strike images) or, without it, <see cref="aliati"/> copies of
    /// <see cref="aliat"/> and <see cref="inamici"/> of <see cref="inamic"/>. Each one gets an <see cref="InLupta"/> with
    /// their side, place and strike images (for <see cref="Lovitura"/>).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]   // statics back to their start values on each Play
    public partial class AsezareLupta : MonoBehaviour
    {
        /// <summary>What the test panel asked for, for the next fight scene: the allies' and the enemies' sheets, one per
        /// place, in the order the places fill (1-6 each).</summary>
        [Uitat("of the fight about to begin")] public static (List<FisaLuptator> aliati, List<FisaLuptator> inamici)? Cerut;

        /// <summary>The places the allies asked for start from, in their order (a fight on the road:
        /// <see cref="LocurileGrupului"/>); null = as the places fill (a try-out; a group caught asleep, in the order of the
        /// march).</summary>
        [Uitat("of the fight about to begin")] public static int[] CerutLocuri;

        /// <summary>The same for the foes (the garrison's bridge: its thrower at the back); null = as the places fill.</summary>
        [Uitat("of the fight about to begin")] public static int[] CerutLocuriInamici;

        /// <summary>How an ally comes into the fight (a fight on the road: with the group's wounds, and with the armour of
        /// the pieces he wears); null = whole.</summary>
        public static System.Func<FisaLuptator, (int viata, int armura, int armuraMax)?> Stare;

        /// <summary>For each of the group, once placed: what the night's camp left on them (Calatoria.Lupta).</summary>
        public static System.Action<FisaLuptator, InLupta> Pregatit;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaStarea()
        {
            Stare = null;
            Pregatit = null;
            CerutLocuri = CerutLocuriInamici = null;
        }

        public const int Locuri = 6;

        [Tooltip("Aliatul (de exemplu Vale.prefab).")]
        public GameObject aliat;

        [Tooltip("Inamicul (de exemplu Lup.prefab).")]
        public GameObject inamic;

        [Tooltip("Imaginile de lovitură ale aliatului.")]
        public ImaginiLovitura imaginiAliat;

        [Tooltip("Imaginile de lovitură ale inamicului.")]
        public ImaginiLovitura imaginiInamic;

        [Tooltip("Fișa aliatului (cifrele, abilitățile, fața).")]
        public FisaLuptator fisaAliat;

        [Tooltip("Fișa inamicului.")]
        public FisaLuptator fisaInamic;

        /// <summary>The fighters put on the field, in the order they were asked for (the place of each: <see cref="InLupta.loc"/>).</summary>
        public readonly List<InLupta> aliatiPusi = new List<InLupta>(), inamiciPusi = new List<InLupta>();

        [Range(1, Locuri)] public int aliati = 4;
        [Range(1, Locuri)] public int inamici = 4;

        [Tooltip("Locurile aliaților, în ordinea în care se umplu: tălpile (x, y).")]
        public Vector2[] locuriAliati = new Vector2[Locuri];

        [Tooltip("Locurile inamicilor, în ordinea în care se umplu.")]
        public Vector2[] locuriInamici = new Vector2[Locuri];

        [Tooltip("Parametrul de luptă din Animator (bool), dacă îl are.")]
        public string parametruLupta = "Lupta";

        [Tooltip("Starea de luptă din Animator.")]
        public string stareLupta = "Stat";

        [Header("Pe toată lățimea ecranului")]
        [Tooltip("Coloanele se întind după cameră, de la golul din mijloc până la marginile ecranului (cerut de autor); altfel rămân x-urile de mai sus.")]
        public bool peTotEcranul = true;

        [Tooltip("Golul dintre cele două tabere, la mijlocul ecranului, în unități.")]
        public float golMijloc = 2.5f;

        [Tooltip("Cel mai îngust raport lățime/înălțime după care se întind locurile (16:9): într-o fereastră mai îngustă luptătorii nu se strâng, ci ies la margini.")]
        public float latimeMinima = 16f / 9f;

        [Tooltip("Cât rămâne liber la marginea ecranului, în unități (și pentru rotirea camerei, care apropie și mărește tabăra de la rând).")]
        public float margine = 1.2f;

        float m_Cx, m_Hw;
        bool m_Intins;
        Transform m_Inamicii;   // the foes' side of the field
        readonly Dictionary<InLupta, float> m_Jumatate = new Dictionary<InLupta, float>();

        void Start()
        {
            PuneTabara(true, Cerut?.aliati, aliati, aliat, imaginiAliat, fisaAliat);
            PuneTabara(false, Cerut?.inamici, inamici, inamic, imaginiInamic, fisaInamic);
            if (peTotEcranul) Intinde();
            Intra(inamiciPusi);
            var orbita = FangsHonor.Camere.OrbitaCamerei.Pe(Camera.main);
            if (orbita != null)
                foreach (var l in aliatiPusi.Concat(inamiciPusi)) orbita.corpuri.Add(l.transform);
        }

        /// <summary>Spreads each side's 3 columns over its half of the screen: the front one by the gap in the middle,
        /// the back one by the screen's edge, the middle one halfway. How far in from the middle and from the edge
        /// comes from a usual fighter of that side (the median width: one long tiger does not squeeze all the others).</summary>
        void Intinde()
        {
            var cam = Camera.main;
            if (cam == null || !cam.orthographic) return;
            m_Cx = cam.transform.position.x;
            // at least as wide as the game's 16:9: a narrow Game view in the Editor does not squeeze the fight together
            m_Hw = cam.orthographicSize * Mathf.Max(cam.aspect, latimeMinima);
            m_Intins = true;
            IntindeTabara(true, aliatiPusi);
            IntindeTabara(false, inamiciPusi);
            // the torches stuck in the ground stand in the gaps between the columns: behind somebody, only the flame was seen, on his head
            var torte = FindObjectsByType<FangsHonor.Lumina.Torta>(FindObjectsSortMode.None).Where(t => t.maini.Count == 0)
                .OrderBy(t => Mathf.Abs(t.transform.position.x - m_Cx)).ToArray();
            int k = 0;
            foreach (var t in torte)
            {
                var p = t.transform.position;
                if (p.x < m_Cx && k < 2)
                {
                    p.x = (locuriAliati[k * 2].x + locuriAliati[k * 2 + 2].x) * 0.5f;
                    k++;
                }
                else if (p.x > locuriInamici[2].x) p.x = Mathf.Min(locuriInamici[4].x + 2.6f, m_Cx + m_Hw - 0.8f);
                t.transform.position = p;
            }
        }

        void IntindeTabara(bool esteAliat, List<InLupta> pusi)
        {
            var locuri = esteAliat ? locuriAliati : locuriInamici;
            var jumatati = new List<float>();
            foreach (var l in pusi)
            {
                float j = l.Margini().extents.x;
                m_Jumatate[l] = j;
                jumatati.Add(j);
            }
            jumatati.Sort();
            float j0 = jumatati.Count > 0 ? jumatati[jumatati.Count / 2] : 2f;
            float s = esteAliat ? -1f : 1f;
            float fata = golMijloc * 0.5f + j0, spate = Mathf.Max(fata, m_Hw - margine - j0);   // from the middle
            for (int i = 0; i < Locuri; i++)
                locuri[i] = new Vector2(m_Cx + s * Mathf.Lerp(fata, spate, Loc(i).coloana / 2f), locuri[i].y);
            foreach (var l in pusi)
                l.transform.position += new Vector3(LoculX(l, l.loc) - l.Margini().center.x, 0f, 0f);
        }

        /// <summary>Where a fighter's middle stands at a place: the place, moved only as much as keeps all of him
        /// between the screen's edge and the gap in the middle (a long tiger at the back keeps its tail on screen).</summary>
        float LoculX(InLupta l, int loc)
        {
            float x = Locul(l.aliat, loc).x;
            if (!m_Intins || !m_Jumatate.TryGetValue(l, out float j)) return x;
            float s = l.aliat ? -1f : 1f;
            float aproape = golMijloc * 0.5f + j, departe = m_Hw - margine - j;
            float d = s * (x - m_Cx);
            d = departe >= aproape ? Mathf.Clamp(d, aproape, departe) : (aproape + departe) * 0.5f;
            return m_Cx + s * d;
        }

        /// <summary>How far a fighter moves going from one place to another.</summary>
        public Vector3 Mutare(InLupta l, int de, int la)
        {
            Vector2 a = Locul(l.aliat, de), b = Locul(l.aliat, la);
            return new Vector3(LoculX(l, la) - LoculX(l, de), b.y - a.y, 0f);
        }

        /// <summary>One side: the sheets asked for (each with its own prefab and images), or <paramref name="cati"/>
        /// copies of the scene's own fighter.</summary>
        void PuneTabara(bool esteAliat, List<FisaLuptator> cerute, int cati, GameObject prefab, ImaginiLovitura imagini, FisaLuptator fisa)
        {
            var tabara = new GameObject(esteAliat ? "Aliati" : "Inamici").transform;
            if (!esteAliat) m_Inamicii = tabara;
            int n = cerute != null ? Mathf.Min(cerute.Count, Locuri) : Mathf.Clamp(cati, 0, Locuri);
            var locuri = cerute == null ? null : esteAliat ? CerutLocuri : CerutLocuriInamici;
            for (int i = 0; i < n; i++)
            {
                var f = cerute != null && cerute[i] != null ? cerute[i] : fisa;
                var p = cerute != null && f != null && f.prefab != null ? f.prefab : prefab;
                var im = cerute != null && f != null && f.imagini != null ? f.imagini : imagini;
                int loc = locuri != null && locuri.Length == n ? locuri[i] : i;
                string nume = (f != null ? f.nume : esteAliat ? "Aliat" : "Inamic") + " " + (i + 1);
                Adauga(esteAliat ? aliatiPusi : inamiciPusi, Pune(p, Locul(esteAliat, loc), loc, tabara, nume), esteAliat, loc, im, f);
            }
            if (!esteAliat) Numeroteaza(inamiciPusi);
        }

        // the foes of one name get numbers, to tell them apart ("Lup cenușiu 2"); the orc's three looks are one name
        static void Numeroteaza(IEnumerable<InLupta> cei)
        {
            foreach (var fel in cei.Where(l => l.fisa != null).GroupBy(l => l.fisa.nume).Where(g => g.Count() > 1))
            {
                int k = 0;
                foreach (var l in fel) l.numar = ++k;
            }
        }

        /// <summary>
        /// Another wave of foes, once those before it are down (LuptaPeRunde.Valuri): each one on his place, as the first were
        /// put, numbered among themselves. All in one go, before anything is drawn: the interface makes each one's bar when
        /// it first sees him, and measures him once.
        /// </summary>
        public List<InLupta> AdaugaVal(IList<(FisaLuptator fisa, int loc)> val)
        {
            int inainte = inamiciPusi.Count;
            foreach (var (f, loc) in val)
            {
                if (f == null || loc < 0 || loc >= Locuri) continue;
                var go = Pune(f.prefab != null ? f.prefab : inamic, Locul(false, loc), loc, m_Inamicii, f.nume + " " + (inamiciPusi.Count + 1));
                Adauga(inamiciPusi, go, false, loc, f.imagini != null ? f.imagini : imaginiInamic, f);
            }
            var noi = inamiciPusi.GetRange(inainte, inamiciPusi.Count - inainte);
            Numeroteaza(noi);
            if (m_Intins) IntindeTabara(false, noi);
            Intra(noi);
            var orbita = FangsHonor.Camere.OrbitaCamerei.Pe(Camera.main);
            if (orbita != null)
                foreach (var l in noi) orbita.corpuri.Add(l.transform);
            return noi;
        }

        /// <summary>These foes enter the fight, each by his rule, before anything of them is drawn: one who comes out of the fog is
        /// lost in it from the first moment, never seen whole. (What shows round the others comes with the rounds: LuptaPeRunde.)</summary>
        void Intra(List<InLupta> cei)
        {
            foreach (var l in cei)
            {
                RegulaInamic.Incepe(l, this);
                if (l.Are(Efect.Ceata)) l.gameObject.AddComponent<SemnePeCamp>();
            }
        }

        static void Adauga(List<InLupta> lista, GameObject go, bool esteAliat, int loc, ImaginiLovitura imagini, FisaLuptator fisa)
        {
            if (go == null)
                return;
            var l = go.GetComponent<InLupta>();
            if (l == null) l = go.AddComponent<InLupta>();
            l.aliat = esteAliat;
            l.loc = loc;
            l.imagini = imagini;
            l.Pregateste(fisa);
            var st = esteAliat && Stare != null && fisa != null ? Stare(fisa) : null;
            if (st.HasValue)
            {
                l.viata = Mathf.Clamp(st.Value.viata, 1, l.viataMax);
                l.armuraMax = Mathf.Max(0, st.Value.armuraMax);
                l.armura = Mathf.Clamp(st.Value.armura, 0, l.armuraMax);
            }
            if (esteAliat && fisa != null) Pregatit?.Invoke(fisa, l);
            lista.Add(l);
        }

        /// <summary>Where a fighter's feet stand at a place.</summary>
        public Vector2 Locul(bool esteAliat, int loc) => esteAliat ? locuriAliati[loc] : locuriInamici[loc];

        /// <summary>Sorting order of a place: the low line over the high one, the front over the back.</summary>
        public static int OrdineaLocului(int loc)
        {
            var (linie, coloana) = Loc(loc);
            return (linie == 0 ? 10 : 0) + (2 - coloana);
        }

        /// <summary>The place index's line: 0 = low (in front), 1 = high (further back); and column: 0 = front .. 2 = back.</summary>
        public static (int linie, int coloana) Loc(int i) => (i % 2, i / 2);

        GameObject Pune(GameObject prefab, Vector2 loc, int i, Transform parinte, string nume)
        {
            if (prefab == null)
                return null;
            var go = Instantiate(prefab, parinte);
            go.name = nume;
            // feet on the place, middle of the body over it (from what is drawn now)
            var rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                var b = rs[0].bounds;
                foreach (var r in rs) b.Encapsulate(r.bounds);
                go.transform.position += new Vector3(loc.x - b.center.x, loc.y - b.min.y, 0f);
            }
            var (linie, coloana) = Loc(i);
            var sg = go.GetComponent<SortingGroup>();
            if (sg == null) sg = go.AddComponent<SortingGroup>();
            sg.sortingOrder = (linie == 0 ? 10 : 0) + (2 - coloana);   // low line over high, front over back
            var a = go.GetComponent<Animator>();
            if (a != null)
            {
                foreach (var p in a.parameters)
                {
                    if (p.name == parametruLupta && p.type == AnimatorControllerParameterType.Bool) a.SetBool(p.name, true);
                    if (p.name == "Faza" && p.type == AnimatorControllerParameterType.Float) a.SetFloat(p.name, (i * 0.618034f + 0.3f) % 1f);
                }
                if (a.HasState(0, Animator.StringToHash(stareLupta))) a.Play(stareLupta, 0, 0f);
            }
            return go;
        }
    }
}
