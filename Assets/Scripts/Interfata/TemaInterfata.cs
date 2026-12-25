using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The images of the interface, in the style of the Act 1 interface: pieces of it (panel, frames, buttons, rings,
    /// bars, slots, the book, the action icons) and the ones generated for Act 2 in the same style (the clock, the
    /// crystal, the weather and status icons, the strike effects). Made by Tools/unity/InterfataBuilder.cs from
    /// Surse/interfata.txt; each field is named like its key there.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Tema interfeței")]
    public class TemaInterfata : ScriptableObject
    {
        [Header("Panoul și ramele")]
        [Tooltip("Panoul de jos (și rama portretului): lemn, bronz și un câmp albastru, care se întinde (9-slice).")]
        public Sprite panou;
        [Tooltip("Plăcuța butoanelor, a numelui și a rundei: bronz și albastru, care se întinde (9-slice).")]
        public Sprite placa;
        [Tooltip("Țesătura albastră regală din spatele fețelor.")]
        public Sprite tesatura;
        public Sprite rama;
        public Sprite ramaInamic;
        public Sprite buton;
        public Sprite butonHover;
        public Sprite eticheta;
        public Sprite explicatie;
        public Sprite baraViata;
        public Sprite baraRama;
        public Sprite placuta;
        public Sprite nume;
        public Sprite ornament;
        public Sprite slot;
        public Sprite slotHover;
        public Sprite medalion;

        [Header("Stilul machetei autorului (13 decembrie 2026)")]
        [Tooltip("Rama unei părți a panoului (și a căsuțelor obiectelor, a vremii): un câmp închis cu margine aurie subțire.")]
        public Sprite sectiune;
        [Tooltip("Steagul albastru cu diamantul auriu, la capetele panoului.")]
        public Sprite steag;
        [Tooltip("Diamantul auriu de pe marginea panoului.")]
        public Sprite diamant;
        [Tooltip("Rama aurie a unei abilități.")]
        public Sprite ramaAbilitate;
        [Tooltip("Butonul albastru cu ramă aurie (Așteaptă, Schimbă locul, Fugi, runda).")]
        public Sprite butonActiune;
        [Tooltip("Clepsidra butonului „Așteaptă” (sare tura), în locul Apărării.")]
        public Sprite actiuneAsteapta;
        public Sprite actiuneSchimba;
        public Sprite actiuneFugi;
        [Tooltip("Butoanele întregi ale acțiunilor, cu iconița pe ele (făcute de autor): Așteaptă, Schimbă locul, Fugi. Goale: placa și iconițele de mai sus.")]
        public Sprite butonAsteapta, butonSchimba, butonFugi;
        [Tooltip("Fereastra explicației și a fișei unui aliat: albastru-închis, cu ramă aurie.")]
        public Sprite fereastra;
        [Tooltip("Fișa unui inamic: cu ramă roșie.")]
        public Sprite fereastraRosie;
        [Tooltip("Inelul auriu al celui la rând (cu o strălucire care se mișcă).")]
        public Sprite inelAur;
        [Tooltip("Inelul roșu al inamicilor din rândul rundei.")]
        public Sprite inelRosu;
        [Tooltip("Bara cu diamante la capete care leagă fețele din rândul rundei.")]
        public Sprite baraRand;
        public Sprite inima;
        public Sprite scutMic;
        public Sprite viteza;
        public Sprite precizie;
        public Sprite daune;
        public Sprite critic;
        public Sprite eschiva;

        [Header("Cerul din spatele fețelor, după vreme și noaptea")]
        public Sprite cerSenin;
        public Sprite cerInnorat;
        public Sprite cerFurtuna;
        public Sprite cerNoapte;

        /// <summary>The sky behind the faces: the night's at night, otherwise the weather's (clear, fog, rain, downpour).</summary>
        public Sprite Cer(int vreme, bool noapte)
        {
            var c = noapte ? cerNoapte : vreme switch { 1 => cerInnorat, 2 => cerFurtuna, 3 => cerFurtuna, _ => cerSenin };
            return c != null ? c : tesatura;
        }

        [Header("Pe scenă")]
        public Sprite inel;
        public Sprite inelTinta;

        [Header("Panoul grupului")]
        public Sprite cartea;
        public Sprite paginaStanga;
        public Sprite paginaDreapta;
        [Tooltip("Iconița care deschide panoul grupului (cartea din Actul 1).")]
        public Sprite grupul;

        [Header("Iconițe")]
        public Sprite schimba;
        public Sprite fugi;
        public Sprite obiect;
        public Sprite set;
        public Sprite lacat;
        public Sprite cristal;

        [Header("Plăcile Actului 2 (afară din luptă)")]
        [Tooltip("Cartușul albastru cu romburi aurii, sub cadranul zi/noapte: ora și data (în locul plăcii cu nituri, care nu i-a plăcut autorului).")]
        public Sprite placaOra;
        [Tooltip("Banda albastră lungă, cu vârfuri și romburi: nume, etichete și titluri, nu butoane (9-slice pe lățime).")]
        public Sprite banda;
        [Tooltip("Sulul de pergament: opțiunile unui eveniment, o alegere din mai multe (cerut de autor, 24 decembrie 2026; 9-slice pe lățime).")]
        public Sprite bandaAlegere;
        [Tooltip("Cureaua de piele vișinie cu capete de bronz: butoanele care fac ceva („Pornește”, „Dormi”, „Fă rația”; 9-slice pe lățime).")]
        public Sprite bandaFapta;
        [Tooltip("Strălucirea de sub mouse a benzii albastre, a pergamentului și a pielii: fiecare cu 24 px mai mare de jur împrejur decât banda ei (9-slice pe lățime).")]
        public Sprite bandaSub, bandaAlegereSub, bandaFaptaSub;
        [Tooltip("Semnul de carte din catifea albastră cu chenar auriu (în locul plăcuței cu nituri, care nu i-a plăcut autorului; 9-slice pe lățime).")]
        public Sprite semnCarte;
        [Tooltip("Semnul de carte întreg, închis și jos (cerut de autor: butoane, nu jumătăți de butoane).")]
        public Sprite semnButon;
        [Tooltip("Chenarul fin auriu al fiecărui pătrățel din grilele abilităților (cerut de autor; 9-slice).")]
        public Sprite celula;
        [Tooltip("Fundalul din spatele portretelor și al imaginilor abilităților, în carte (catifea albastră cu lumină caldă).")]
        public Sprite fundalPortret;
        [Tooltip("Rama vieții și armurii din jurul fețelor (cerută de autor): canalul ei întunecat ține viața și armura.")]
        public Sprite inelViata;
        [Tooltip("Rama vieții: cât din jumătatea ei e gaura (fața) și între ce raze e canalul (din jumătatea ei).")]
        public float inelGaura = 0.65f, inelCanalDe = 0.709f, inelCanalPana = 0.824f;

        [Header("Iconițele Actului 2 (afară din luptă)")]
        [Tooltip("Generate după iconițele luptei (Tools/img/iconite_actul2.py): butoanele de sus, proviziile, semnele drumului, tabăra.")]
        public Sprite iconRucsac, iconMeniu, iconEcranComplet, iconInapoi, iconRatii, iconMonede, iconConvoi, iconCal, iconZimbrac, iconPeJos, iconObosit, iconFoc, iconLemne, iconVanatoare, iconPansament, iconPovesti, iconHarta, iconCort, iconDesagi;
        [Tooltip("În locul lui „Înapoi” (cerut de autor): harta zonei (din sat spre harta sectorului) și harta mare (spre harta Aldenorului).")]
        public Sprite iconHartaZonei, iconHartaMare;

        [Header("Vremea")]
        public Sprite vremeSenin;
        public Sprite vremeSeninNoapte;
        public Sprite vremeCeata;
        public Sprite vremePloaie;
        public Sprite vremeTorentiala;

        [Header("Decorurile panoului de jos")]
        [Tooltip("Turnul magilor de pe Zidul II, gravat în auriu: între panoul celui la rând și acțiuni.")]
        public Sprite decorTurn;
        [Tooltip("Un Stâlp al Jurământului de pe Zidul III, gravat: între acțiuni și obiecte.")]
        public Sprite decorStalp;
        [Tooltip("Biblioteca Sol, schiță gravată: în stânga panoului celui la rând.")]
        public Sprite decorBiblioteca;
        [Tooltip("Un ochi de dragon, gravat, cu pupila care strălucește puțin: în dreapta obiectelor.")]
        public Sprite decorOchi;
        [Tooltip("Ochiul de dragon sculptat în ardezia panoului (încercarea cerută de autor): dacă e pus, stă în locul celui auriu.")]
        public Sprite decorOchiPiatra;

        [Header("Stările")]
        public Sprite stareSangerare;
        public Sprite stareAmetit;
        public Sprite stareGarda;
        public Sprite stareMarcat;
        public Sprite stareIncurajat;
        [Tooltip("Prins în somn de lupi, fără strajă: primește daune în plus în primele runde.")]
        public Sprite starePrinsInSomn;
        [Tooltip("Flămând: s-a culcat fără rație (pe fețele grupului, în afara luptei).")]
        public Sprite stareFlamand;
        [Tooltip("Rană grea: a căzut într-o luptă (pe fețele grupului, în afara luptei). Goală: pansamentul.")]
        public Sprite stareRanaGrea;
        public Sprite RanaGrea => stareRanaGrea != null ? stareRanaGrea : iconPansament;
        [Tooltip("Riposta lui Roderick: răspunde cu lovitura lui celui care îl lovește de aproape.")]
        public Sprite stareRiposta;
        [Tooltip("Atac în plus (Strigătul Străjii).")]
        public Sprite stareAtac;
        [Tooltip("Orbit (Lumina orbitoare a lui Elian): își pierde tura următoare.")]
        public Sprite stareOrbit;
        [Tooltip("Scutul de lumină al lui Elian: oprește următoarea lovitură.")]
        public Sprite stareScutLumina;
        [Tooltip("Zidul lui Bram: loviturile spre cei din spatele lui, de pe linia lui, le primește el.")]
        public Sprite stareZid;
        [Tooltip("Îngrozit de Răgetul lui Ember: lovește mai prost și puțin mai slab.")]
        public Sprite stareIngrozit;
        [Tooltip("Vânat (Semnul vânătoarei al Kaiei): toți îl lovesc mai sigur și mai tare.")]
        public Sprite stareVanat;
        [Tooltip("Otrăvit (Cuțitul otrăvit al lui Finn): pierde viață la fiecare tură, prin armură.")]
        public Sprite stareOtrava;
        [Tooltip("În umbră (Pas în umbră al lui Finn): greu de nimerit până la tura lui următoare.")]
        public Sprite stareUmbra;
        [Tooltip("Pândă (după Pas în umbră): următorul cuțit al lui Finn e sigur critic.")]
        public Sprite stareCriticSigur;
        [Tooltip("Pavăză: un tovarăș îi primește loviturile (Garda lui Vale). Goală: scutul gărzii.")]
        public Sprite starePavaza;
        [Tooltip("Lovitura pregătită cu o rundă înainte (ciocanul ridicat, năvala), în medalionul de deasupra celui care o pregătește.")]
        public Sprite starePregatit;
        [Tooltip("Cel ochit de Aruncător: toporul de pe tăblița de lângă el (nu e o stare).")]
        public Sprite stareOchit;

        [Header("Bara de viață și armură de deasupra luptătorilor (a autorului, 14 decembrie 2026)")]
        [Tooltip("Bara goală: rama de bronz cu interiorul întunecat (spatele barei).")]
        public Sprite barutaGoala;
        [Tooltip("Rama de bronz cu deschizătura străvezie, pusă peste umpluturi: capetele ei teșite le taie colțurile.")]
        public Sprite barutaRama;
        [Tooltip("Roșul vieții, cât e deschizătura de lung.")]
        public Sprite barutaViata;
        [Tooltip("Griul armurii, cât e deschizătura de lung.")]
        public Sprite barutaArmura;

        [Header("Ceasul")]
        public Sprite ceasDisc;
        public Sprite ceasRama;
        [Tooltip("Golul din ramă, ca mască albă de mărimea ramei.")]
        public Sprite ceasFereastra;
        [Tooltip("Mijlocul marginii de jos a golului (în jurul lui se rotește discul), din mărimea ramei (x de la stânga, y de jos).")]
        public Vector2 ceasOrizont = new Vector2(0.5f, 0.13f);
        [Tooltip("Raza discului, din lățimea ramei.")]
        public float ceasRaza = 0.42f;

        [Header("Lovitura")]
        public Sprite sange;
        public Sprite urma;
        public Sprite crit;

        [Header("Text")]
        [Tooltip("Fontul textului (Alegreya; gol = cel implicit al TextMeshPro).")]
        public TMP_FontAsset font;

        [Tooltip("Fontul titlurilor, numelor, butoanelor și cifrelor din lovitură (Cinzel; gol = cel al textului).")]
        public TMP_FontAsset fontTitlu;

        /// <summary>The titles' font, or the text's when there is none.</summary>
        public TMP_FontAsset FontTitlu => fontTitlu != null ? fontTitlu : font;

        /// <summary>The weather icon for the weather index of <c>MomentulZilei</c> (senin, ceață, ploaie, torențială).</summary>
        public Sprite Vreme(int i, bool noapte = false) => i switch { 1 => vremeCeata, 2 => vremePloaie, 3 => vremeTorentiala, _ => noapte && vremeSeninNoapte != null ? vremeSeninNoapte : vremeSenin };
    }
}
