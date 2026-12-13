using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>What an ability leaves on the one it reaches, for a few rounds.</summary>
    public enum Efect
    {
        Niciunul,
        /// <summary>Loses <see cref="Abilitate.efectTarie"/> health at the start of each of its turns.</summary>
        Sangerare,
        /// <summary>Loses its next turn.</summary>
        Ametire,
        /// <summary>Has <see cref="Abilitate.efectTarie"/> armour more while it lasts.</summary>
        Garda,
        /// <summary>Takes <see cref="Abilitate.efectTarie"/>% more damage while it lasts.</summary>
        Marcat,
        /// <summary>Has <see cref="Abilitate.efectTarie"/> precision and critical chance more while it lasts.</summary>
        Incurajare,
        /// <summary>
        /// Guarded by a comrade (Vale's Garda): until the guard's next turn, the blows meant for him go to the guard, who
        /// has <see cref="Abilitate.efectTarie"/> armour more meanwhile (<see cref="Garda"/> on the guard).
        /// </summary>
        Aparat,
        /// <summary>
        /// Roderick's Riposta: while it lasts, whoever strikes him from close by (not <see cref="Abilitate.deDeparte"/>)
        /// gets his basic blow back (his first ability that strikes), right after the blow.
        /// </summary>
        Riposta,
        /// <summary>Does <see cref="Abilitate.efectTarie"/>% more damage while it lasts (Roderick's Strigătul Străjii).</summary>
        Atac,
    }

    /// <summary>How the weapon's trail runs in the strike: none, straight forward along the blade, or an arc.</summary>
    public enum TipUrma
    {
        Niciuna,
        /// <summary>A thrust: a straight streak along the blade, beyond its tip.</summary>
        Impunsatura,
        /// <summary>A cut: an arc swept in the blow's direction, from the blade's tip.</summary>
        Taietura,
    }

    /// <summary>
    /// An ability, as in DD: from which places of one's own side it can be used and which places it reaches (on the
    /// enemy side, or on one's own), how much of the user's damage it does, and what it leaves behind. The places are
    /// numbered as in <see cref="AsezareLupta.Loc"/>: 0 front low, 1 front high, 2 middle low, 3 middle high, 4 back low,
    /// 5 back high. Made by Tools/unity/LuptatoriBuilder.cs from Surse/luptatori.txt.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Abilitate")]
    public class Abilitate : ScriptableObject
    {
        public string nume;

        [TextArea] public string descriere;

        public Sprite iconita;

        [Tooltip("Imaginea celui care o folosește, mare, în lovitură (și ilustrația din panoul grupului). Goală: imaginea lui obișnuită.")]
        public ImaginiLovitura.Imagine imagine;

        [Tooltip("Locurile din tabăra lui de unde se poate folosi.")]
        public bool[] dinLocuri = new bool[AsezareLupta.Locuri];

        [Tooltip("Locurile pe care le atinge (ale inamicilor sau, cu „Pe aliați”, ale taberei lui).")]
        public bool[] peLocuri = new bool[AsezareLupta.Locuri];

        [Tooltip("Atinge tabăra lui, nu pe a inamicilor.")]
        public bool peAliati;

        [Tooltip("Doar pe el însuși.")]
        public bool peSine;

        [Tooltip("Doar pe un aliat de lângă el (deasupra, dedesubt sau alături, pe aceeași linie), nu pe el.")]
        public bool langa;

        [Tooltip("Îi atinge pe toți din locurile alese deodată, nu pe unul ales.")]
        public bool toateDeodata;

        [Tooltip("Străpunge: lovește și pe cel din spatele țintei, pe aceeași linie, cu aceleași daune (Străpungerea lui Roderick).")]
        public bool strapunge;

        [Tooltip("Lovește de departe (aruncat, rază), nu de aproape: Riposta nu-i răspunde.")]
        public bool deDeparte;

        [Tooltip("Cât din dauna lui face (1 = toată, 0 = deloc).")]
        public float daune = 1f;

        [Tooltip("Precizie în plus (sau în minus).")]
        public int precizie;

        [Tooltip("Șansă de lovitură critică în plus, în procente.")]
        public int critic;

        public Efect efect;

        [Tooltip("Câte runde ține efectul.")]
        public int efectRunde = 2;

        [Tooltip("Cât de tare e efectul (viață pe tură, armură, procente; după efect).")]
        public int efectTarie;

        [Tooltip("De câte ori mai tare lovește dacă cel care o folosește a fost lovit în runda asta (contraatacul).")]
        public float dacaLovit = 1f;

        [Tooltip("Urma armei în lovitură: niciuna (lovitura cu scutul), dreaptă înainte (împunsătura) sau un arc (tăietura).")]
        public TipUrma urma = TipUrma.Impunsatura;

        [Tooltip("Vârful lamei în imaginea din lovitură: din lățime de la stânga, din înălțime de sus.")]
        public Vector2 varf = new Vector2(0.99f, 0.36f);

        [Tooltip("Unde începe lama (garda), din lățimea imaginii.")]
        public float maner = 0.52f;

        [Tooltip("Garda, din înălțimea imaginii, de sus (sub 0: necunoscută). La o tăietură, arcul pornește de deasupra ei și coboară la vârf.")]
        public float manerY = -1f;

        [Tooltip("Pentru una încă neînvățată: unde sau cum se învață.")]
        [TextArea] public string seInvata;

        [Tooltip("Provizorie, încă nehotărâtă de autor.")]
        public bool deHotarat;

        /// <summary>The place index of a cell of the 2×3 grid: row 0 = the high line (drawn on top), column 0 = front.</summary>
        public static int LocDinGrila(int rand, int coloana) => coloana * 2 + (rand == 0 ? 1 : 0);

        /// <summary>True when it does damage.</summary>
        public bool Loveste => daune > 0f && !peAliati && !peSine;
    }
}
