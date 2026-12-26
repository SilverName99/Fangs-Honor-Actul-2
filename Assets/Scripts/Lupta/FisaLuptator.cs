using System.Collections.Generic;
using FangsHonor.Interfata;
using UnityEngine;
using UnityEngine.Serialization;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// A fighter's sheet: name, faces, numbers, weapon and set, abilities (all, the known ones and the 4 active ones at
    /// the start) and strike images. Made by Tools/unity/LuptatoriBuilder.cs from Surse/luptatori.txt; each fighter in a
    /// fight gets a copy of its numbers (<see cref="InLupta"/>).
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Fișa luptătorului")]
    public class FisaLuptator : ScriptableObject
    {
        public string nume;

        [Tooltip("Numele articulat, cum intră într-o frază („Mistrețul atacă”). Gol = numele.")]
        public string numeInFraza;

        [Tooltip("Ce face (se vede la mouse peste un inamic).")]
        [TextArea] public string descriere;

        [Tooltip("La un inamic: regula după care alege ce face și pe cine lovește, pe fișa lui (ce face codul: RegulaInamic.cs). Goală = la întâmplare.")]
        [TextArea] public string regula;

        [Tooltip("Fața, mică (rândul rundei, grilele din colțuri).")]
        public Sprite fata;

        [Tooltip("Portretul din panoul de jos.")]
        public Sprite portret;

        public Sprite arma;

        [Tooltip("Setul purtat (gol = niciunul).")]
        public Sprite set;

        public string numeSet;

        public int viata = 30;

        [Tooltip("Armura de pornire, la nivelul 1 al armurii (poate fi 0).")]
        public int armura;

        [Tooltip("Ce armură poartă (se vede în panoul de test și în cartea grupului).")]
        public string numeArmura;

        [Tooltip("Câtă armură în plus dă fiecare nivel al armurii peste 1 (îmbunătățirea armurii de acum, fără imagini noi).")]
        public int armuraPeNivel;
        [Tooltip("Mort viu (strigoi, schelet, ...): Razele arzătoare îl ard de două ori mai tare.")]
        public bool mortViu;

        public int viteza = 5;
        public int precizie = 85;
        public int eschiva = 5;
        public int dauneMin = 4;
        public int dauneMax = 8;
        public int critic = 5;

        [Tooltip("Toate abilitățile, în ordinea din carte.")]
        public List<Abilitate> abilitati = new List<Abilitate>();

        [Tooltip("Cele știute.")]
        public List<Abilitate> stiute = new List<Abilitate>();

        [Tooltip("Cele active la început, până alege jucătorul altele (cel mult 4).")]
        public List<Abilitate> active = new List<Abilitate>();

        /// <summary>Abilities learned since the game began, without changing the sheets on disk: Vale's Tăietura largă, from
        /// Roderick's lesson or on the road (Sat.LectiaLuiRoderick puts it back from the story's sign); or unlocked for a
        /// try in the test panel (F2).</summary>
        [Salvat] public static readonly HashSet<Abilitate> Deblocate = new HashSet<Abilitate>();

        /// <summary>Whether he knows it (from the start, learned since, or unlocked for a try).</summary>
        public bool Stie(Abilitate a) => a != null && (stiute.Contains(a) || Deblocate.Contains(a));

        /// <summary>His active abilities as he enters a fight: those the player chose for him, or else the sheet's; and those
        /// learned since (or unlocked for a try) in the free slots.</summary>
        public List<Abilitate> ActiveLaInceput() => AbilitatiActive.Ale(this);

        /// <summary>The highest level of one's armour (decided by the author: improved up to level 3).</summary>
        public const int NivelMaxim = 3;

        /// <summary>
        /// The level each person's armour is improved to (1 when missing), by <see cref="Persoana"/>. Chosen in the test
        /// panel (F2) for now; where the improving is done is still to be decided.
        /// </summary>
        [Salvat] public static readonly Dictionary<string, int> NiveluriArmura = new Dictionary<string, int>();

        // a new game, or a new Play, starts without them
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput()
        {
            Deblocate.Clear();
            NiveluriArmura.Clear();
        }

        /// <summary>The level his armour is improved to, 1..<see cref="NivelMaxim"/>.</summary>
        public int NivelArmura
        {
            get => NiveluriArmura.TryGetValue(Persoana, out int n) ? Mathf.Clamp(n, 1, NivelMaxim) : 1;
            set => NiveluriArmura[Persoana] = Mathf.Clamp(value, 1, NivelMaxim);
        }

        /// <summary>His armour at its level: the starting one, plus <see cref="armuraPeNivel"/> for each level above 1.</summary>
        public int ArmuraCuNivel => armura + (NivelArmura - 1) * armuraPeNivel;

        [Tooltip("Imaginile lui de lovitură (cea obișnuită și cea lovit).")]
        public ImaginiLovitura imagini;

        [Tooltip("El pe câmp: prefab-ul cu statul în luptă (gol = încă nu e gata).")]
        [SerializeField, FormerlySerializedAs("prefab")] GameObject prefabDirect;
        [SerializeField] string calePrefab;

        /// <summary>Him on the field, read from the disk when he is first put in a fight (<see cref="LaCerere"/>); null: not
        /// ready yet. To know only whether he is ready, ask <see cref="Gata"/>.</summary>
        public GameObject prefab
        {
            get => prefabDirect != null ? prefabDirect : LaCerere.Prefab(calePrefab);
            set
            {
                prefabDirect = value;
                calePrefab = null;
#if UNITY_EDITOR
                if (LaCerere.Pastreaza(value, out calePrefab)) prefabDirect = null;
#endif
            }
        }

        /// <summary>Whether he can be put in a fight; reads nothing.</summary>
        public bool Gata => !string.IsNullOrEmpty(calePrefab) || prefabDirect != null;

        /// <summary>Begins to read him, for one who comes later in the fight (another wave).</summary>
        public void Pregateste() => LaCerere.Pregateste(calePrefab);

        /// <summary>Begins to read all the pictures a fight may show of him: his strikes, the struck, dodging, standing and
        /// fallen ones, and those of the abilities he has with him (one that is announced a round ahead has two). What is
        /// in memory already is not read again.</summary>
        public void PregatesteImaginile(IEnumerable<Abilitate> aleLui)
        {
            if (imagini != null)
                foreach (var i in new[] { imagini.lovit, imagini.lovitura, imagini.ferit, imagini.stat, imagini.cazut }) i?.Pregateste();
            foreach (var a in aleLui)
            {
                if (a == null) continue;
                a.imagine?.Pregateste();
                a.peCamp?.Pregateste();
            }
        }

        [Tooltip("Cine e, când același personaj are mai multe fișe (de exemplu Kaia pe jos și Kaia pe Ember): în grup intră doar una. Gol = numele.")]
        public string persoana;

        /// <summary>Who this sheet is: two sheets of the same person never fight in one group.</summary>
        public string Persoana => string.IsNullOrEmpty(persoana) ? nume : persoana;
    }
}
