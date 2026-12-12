using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// Sets up a test fight: allies on the left, enemies on the right, each side on 2 lines (the upper one further back
    /// on the road, drawn behind, each place right above one of the lower line) with 3 places each: front (towards the
    /// middle), middle and back. Places fill from the
    /// front: front low, front high, middle low, middle high, back low, back high. Everyone stands in the fighting stance,
    /// each starting their loop at another point. The counts come from the test panel (<see cref="Cerut"/>) or, without
    /// it, from <see cref="aliati"/> and <see cref="inamici"/>. Each one gets an <see cref="InLupta"/> with their side,
    /// place and strike images (for <see cref="Lovitura"/>).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]   // statics back to their start values on each Play
    public partial class AsezareLupta : MonoBehaviour
    {
        /// <summary>What the test panel asked for, for the next fight scene: allies, enemies (1-6 each).</summary>
        public static (int aliati, int inamici)? Cerut;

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

        /// <summary>The fighters put on the field, in the order of their places.</summary>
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

        void Start()
        {
            int na = Mathf.Clamp(Cerut?.aliati ?? aliati, 0, Locuri), ni = Mathf.Clamp(Cerut?.inamici ?? inamici, 0, Locuri);
            var tabara = new GameObject("Aliati").transform;
            for (int i = 0; i < na; i++) Adauga(aliatiPusi, Pune(aliat, locuriAliati[i], i, tabara, $"Aliat {i + 1}"), true, i, imaginiAliat, fisaAliat);
            tabara = new GameObject("Inamici").transform;
            for (int i = 0; i < ni; i++) Adauga(inamiciPusi, Pune(inamic, locuriInamici[i], i, tabara, $"Inamic {i + 1}"), false, i, imaginiInamic, fisaInamic);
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
