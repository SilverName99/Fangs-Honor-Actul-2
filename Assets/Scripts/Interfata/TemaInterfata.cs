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
        public Sprite panou;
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
        public Sprite aparare;
        public Sprite schimba;
        public Sprite fugi;
        public Sprite obiect;
        public Sprite set;
        public Sprite lacat;
        public Sprite cristal;

        [Header("Vremea")]
        public Sprite vremeSenin;
        public Sprite vremeCeata;
        public Sprite vremePloaie;
        public Sprite vremeTorentiala;

        [Header("Stările")]
        public Sprite stareSangerare;
        public Sprite stareAmetit;
        public Sprite stareGarda;
        public Sprite stareMarcat;
        public Sprite stareIncurajat;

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
        public Sprite Vreme(int i) => i switch { 1 => vremeCeata, 2 => vremePloaie, 3 => vremeTorentiala, _ => vremeSenin };
    }
}
