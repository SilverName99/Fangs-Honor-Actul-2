using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>What an ability leaves on the one it reaches, for a few rounds.</summary>
    public enum Efect
    {
        Niciunul,
        /// <summary>
        /// A wound, one number (<see cref="Abilitate.efectTarie"/>): at the start of each of his turns it takes that much
        /// health, past the guard and the armour, and goes down by one (3, then 2, then 1). It catches only from a blow that
        /// took health. Wounds of a kind add up, to <see cref="Socoteala.RanaMax"/>; a critical leaves one greater by one.
        /// The rounds (<see cref="Abilitate.efectRunde"/>) are not read.
        /// </summary>
        Sangerare,
        /// <summary>Loses its next turn.</summary>
        Ametire,
        /// <summary>Has <see cref="Abilitate.efectTarie"/> armour more while it lasts.</summary>
        Garda,
        /// <summary>Takes <see cref="Abilitate.efectTarie"/>% more damage while it lasts. Nothing puts it any more; its number
        /// stays taken (the assets keep the number, not the name).</summary>
        Marcat,
        /// <summary>Has <see cref="Abilitate.efectTarie"/> precision and critical chance more while it lasts. It and
        /// <see cref="Ingrozit"/> put each other out.</summary>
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
        /// <summary>Blinded (Elian's Lumina orbitoare): loses his next turn.</summary>
        Orbit,
        /// <summary>
        /// Elian's Scutul de lumină: stops the next blow completely (no damage, nothing left behind) and breaks. Wounds go
        /// past it. It stays until that blow, or the fight ends (<see cref="Socoteala.FaraTermen"/>).
        /// </summary>
        ScutLumina,
        /// <summary>
        /// Bram's Zidul: while it lasts, the blows meant for the ones behind him on his line (further from the foes) come to
        /// him; with it he has <see cref="Abilitate.efectTarie"/> armour more (<see cref="Garda"/> on him, for as long).
        /// </summary>
        Zid,
        /// <summary>
        /// Ember's Răget: he hits worse, <see cref="Abilitate.efectTarie"/> precision less, and a little weaker, as many
        /// percent of damage less, while it lasts.
        /// </summary>
        Ingrozit,
        /// <summary>
        /// Kaia's Semnul vânătoarei: whoever strikes him has <see cref="Abilitate.efectTarie"/> precision more against him,
        /// and he takes as many percent more damage, while it lasts. A sign shows over his head.
        /// </summary>
        Vanat,
        /// <summary>
        /// Finn's Cuțitul otrăvit: a wound as <see cref="Sangerare"/>, but it catches through the armour too, even when the
        /// blow took no health (proposed by Claude). He shows green.
        /// </summary>
        Otrava,
        /// <summary>
        /// Finn's Pas în umbră: in the shadows till his next turn, hard to hit (<see cref="Abilitate.efectTarie"/> dodge
        /// more); he shows faded and dark. With it he gets <see cref="CriticSigur"/>.
        /// </summary>
        Umbra,
        /// <summary>
        /// After Pas în umbră: his next knife is surely critical. It does not count down: it goes with the next ability of
        /// his that strikes, hit or miss.
        /// </summary>
        CriticSigur,
        /// <summary>Caught asleep by the wolves: took more damage the first rounds. Nothing puts it any more (who is caught
        /// asleep fights in the order of the march, Sat.Calatoria); its number stays taken.</summary>
        PrinsInSomn,
        /// <summary>
        /// Come to himself: he has just lost a turn, so till the end of his next one no stun and no blinding catches on him.
        /// No ability puts it: the fight does, at the turn lost (<see cref="LuptaPeRunde"/>).
        /// </summary>
        Dezmeticire,
        /// <summary>
        /// He has a heavy blow ready (<see cref="Stare.cu"/>: Zdrobitorul's raised hammer, the boar's charge), which comes at
        /// his next turn: announced a whole round ahead, so something can be done about it. A stun puts it off, a blinding
        /// spoils it. No ability puts it: his rule does (<see cref="RegulaInamic"/>, <see cref="LuptaPeRunde"/>).
        /// </summary>
        Pregatit,
        /// <summary>
        /// Lost in the fog (the fog wolf): the next blow meant for him goes through empty air, whatever its chance, and he is seen
        /// again; a light (<see cref="Abilitate.DeLumina"/>) finds him there, and he is seen again even if it misses. What takes
        /// no health and is no light (a roar, the hunter's sign) leaves him where he is; wounds go past it. The blow he gives out
        /// of it is <see cref="Abilitate.efectTarie"/>% harder, and he is out of it.
        /// </summary>
        Ceata,
        // new ones only here, at the end: the assets keep the number
    }

    /// <summary>The moving light an ability shows, in the strike and on the field (Elian's powers, Roderick's cry).</summary>
    public enum EfectVizual
    {
        Niciunul,
        /// <summary>Light flows from the healer's palms to the comrade, who glows warm, with sparks rising.</summary>
        Vindecarea,
        /// <summary>A white flash on the foe; then a small "blinded" sign over his head while he loses his turn.</summary>
        Orbire,
        /// <summary>A shield of light comes up in front of the comrade and stays on the field, flickering.</summary>
        Scut,
        /// <summary>Rays of light fall from above on each foe struck, with sparks; burnt marks stay on the ground.</summary>
        Raze,
        /// <summary>A small warm glow with embers on each comrade who hears the cry (Strigătul Străjii).</summary>
        Strigat,
        /// <summary>Forge sparks flying off the armour the smith beats straight again (Bram's Mâna de fierar).</summary>
        Fierar,
        /// <summary>Kaia's glaive flies from her hand, spinning, to each foe it strikes in turn and back to her hand.</summary>
        Glaive,
        /// <summary>A short arc of claw marks on the foe (Ember's Salt).</summary>
        Gheare,
        /// <summary>A wave from the roaring mouth over the foes, each starting as it reaches him (Ember's Răget).</summary>
        Raget,
        /// <summary>The hunter's sign over the foe's head (Kaia's Semnul vânătoarei).</summary>
        Semn,
        /// <summary>Finn's knife (the Act 1 drawing) flies spinning from his hand to each foe struck, all at once (one knife
        /// each: Cuțitul aruncat, Cuțitele gemene).</summary>
        Cutit,
        /// <summary>The same knife, its tip leaving a greenish trail; a green puff where it strikes (Cuțitul otrăvit).</summary>
        CutitOtravit,
        /// <summary>Dark smoke rises round him and he fades into the shadow (Pas în umbră).</summary>
        Umbra,
    }

    /// <summary>How the weapon's trail runs in the strike: none, straight forward along the blade, or an arc.</summary>
    public enum TipUrma
    {
        Niciuna,
        /// <summary>A thrust: a straight streak along the blade, beyond its tip.</summary>
        Impunsatura,
        /// <summary>A cut: an arc swept in the blow's direction, from the blade's tip.</summary>
        Taietura,
        /// <summary>A cut from below: an arc rising round the grip, from under it up to the blade (Bram's Despicătura).</summary>
        TaieturaSus,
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

        [Tooltip("Cu „Lângă”: și pe el însuși (Mâna de fierar: pe el sau pe un aliat de lângă el).")]
        public bool siPeSine;

        [Tooltip("Îi atinge pe toți din locurile alese deodată, nu pe unul ales.")]
        public bool toateDeodata;

        [Tooltip("Străpunge: lovește și pe cel din spatele țintei, pe aceeași linie, cu aceleași daune (Străpungerea lui Roderick).")]
        public bool strapunge;

        [Tooltip("Lovește de departe (aruncat, rază), nu de aproape: Riposta nu-i răspunde.")]
        public bool deDeparte;

        [Tooltip("Îi atinge pe toți cei de pe linia țintei (sus sau jos), nu doar pe ea (Razele arzătoare).")]
        public bool peLinie;

        [Tooltip("Îi atinge pe toți cei din coloana țintei, sus și jos (Cuțitele gemene: câte un cuțit fiecăruia).")]
        public bool peColoana;

        [Tooltip("Îi atinge pe primii în picioare de pe fiecare linie, oriunde ar sta (Zdrobirea).")]
        public bool primii;

        [Tooltip("Poate ridica un aliat căzut (Vindecarea): îl pune din nou în picioare, cu viața dată.")]
        public bool ridica;

        [Tooltip("Câtă viață dă înapoi (cel puțin; 0 = nu vindecă).")]
        public int vindecareMin;

        [Tooltip("Câtă viață dă înapoi (cel mult).")]
        public int vindecareMax;

        [Tooltip("Câtă armură reface (cel puțin; 0 = nu reface), până la armura lui întreagă (Mâna de fierar).")]
        public int armuraMin;

        [Tooltip("Câtă armură reface (cel mult).")]
        public int armuraMax;

        [Tooltip("De câte ori mai mult lovește în morții vii (Razele arzătoare: de două ori).")]
        public float contraMortiVii = 1f;

        [Tooltip("Lumina care se mișcă, în lovitură și pe câmp (puterile lui Elian, Strigătul lui Roderick).")]
        public EfectVizual vizual;

        [Tooltip("Palmele din care pleacă lumina, în imaginea din lovitură (din lățime de la stânga, din înălțime de sus).")]
        public Vector2[] palme = new Vector2[0];

        [Tooltip("Cât din dauna lui face (1 = toată, 0 = deloc).")]
        public float daune = 1f;

        [Tooltip("Precizie în plus (sau în minus).")]
        public int precizie;

        [Tooltip("Șansă de lovitură critică în plus, în procente.")]
        public int critic;

        public Efect efect;

        [Tooltip("Câte runde ține efectul (la o rană nu se citește: ține cât numărul ei).")]
        public int efectRunde = 2;

        [Tooltip("Cât de tare e efectul (numărul rănii, armură, procente; după efect).")]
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

        [Tooltip("Cât din cerc mătură arcul tăieturii din jurul gărzii, în grade (scurt la Lovitura de topor, mare la Despicătură).")]
        public float arc = 170f;

        [Tooltip("După ce o folosește, face atâția pași în față pe linia lui, schimbând locul cu cel din fața lui (Străpungerea lui Roderick: unul).")]
        public int inainte;

        [Tooltip("După ea sare pe primul loc al liniei lui, iar cel de acolo trece în locul lui (Saltul lui Ember).")]
        public bool laFata;

        [Tooltip("După ce o folosește, se retrage atâtea coloane pe linia lui, schimbând locul cu cel din spatele lui (Pas în umbră: una).")]
        public int inapoi;

        [Tooltip("În câți inamici ricoșează după primul, cel mai apropiat de fiecare dată, fiecare lovit o singură dată (glaive-ul Kaiei: 2).")]
        public int ricoseuri;

        [Tooltip("Cât scad daunele la fiecare ricoșeu, din cele întregi (0,25: 100%, 75%, 50%).")]
        public float scadeRicoseu;

        [Tooltip("Nu ratează (un răget, un semn): ajunge la toți cei vizați.")]
        public bool sigur;

        [Tooltip("Cum arată el pe câmp cât o pregătește (Zdrobirea: ciocanul ținut sus o rundă) sau, la una care nu lovește, după ce a folosit-o, până la tura lui (Scorburarul făcut buștean), întreg, pe tălpile lui; cât de înaltă e imaginea față de el în picioare. Goală: rămâne desenul lui.")]
        public ImaginiLovitura.Imagine peCamp;

        [Tooltip("Cu cât stă mai la dreapta mijlocul acelei imagini, din lățimea lui: tălpile rămase pe pământ sunt unde erau (Pietrosul, pe picioarele din spate).")]
        public float peCampMuta;

        [Tooltip("Pentru una încă neînvățată: unde sau cum se învață.")]
        [TextArea] public string seInvata;

        [Tooltip("Provizorie, încă nehotărâtă de autor.")]
        public bool deHotarat;

        /// <summary>The place index of a cell of the 2×3 grid: row 0 = the high line (drawn on top), column 0 = front.</summary>
        public static int LocDinGrila(int rand, int coloana) => coloana * 2 + (rand == 0 ? 1 : 0);

        /// <summary>True when it does damage.</summary>
        public bool Loveste => daune > 0f && !peAliati && !peSine;

        /// <summary>True when it is aimed at the foes (a blow, or a power like the blinding light): it can miss.</summary>
        public bool PeInamici => !peAliati && !peSine;

        /// <summary>A light (Lumina orbitoare, Razele arzătoare): it finds one lost in the fog (<see cref="Efect.Ceata"/>).</summary>
        public bool DeLumina => vizual == EfectVizual.Orbire || vizual == EfectVizual.Raze;

        /// <summary>True when it gives health back.</summary>
        public bool Vindeca => vindecareMax > 0;

        /// <summary>True when it beats armour straight again (Mâna de fierar).</summary>
        public bool RefaceArmura => armuraMax > 0;
    }
}
