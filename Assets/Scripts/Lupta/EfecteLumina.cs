using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The images of the moving light in the fight (Elian's powers, asked by the author, 13 December 2026): the ray
    /// falling from above, the shield of light, the blinding flash, the stream of healing light, the burnt mark left on
    /// the ground and the small "blinded" sign. The light images are light on black, shown with <see cref="lumina"/>
    /// (FangsHonor/Lumina, which adds them to what is behind); the glow and the sparks are drawn in code. One asset,
    /// Resources/EfecteLumina, made by Tools/unity/EfecteBuilder.cs.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Efectele luminii", fileName = "EfecteLumina")]
    public class EfecteLumina : ScriptableObject
    {
        [Tooltip("Materialul care adună lumina peste ce e în spate (FangsHonor/Lumina).")]
        public Material lumina;

        [Tooltip("Materialul neluminat al sprite-urilor (Sprite-Unlit-Default): urma arsă, semnul de orbire.")]
        public Material neluminat;

        [Tooltip("Raza care cade de sus (Razele arzătoare, ridicarea unui căzut).")]
        public Sprite raza;

        [Tooltip("Scutul de lumină, din față.")]
        public Sprite scut;

        [Tooltip("Fulgerul orbitor (Lumina orbitoare), și sclipirea din palme.")]
        public Sprite fulger;

        [Tooltip("Firul de lumină care curge din palme spre aliat (Vindecarea, Scutul).")]
        public Sprite flux;

        [Tooltip("Urma arsă lăsată pe pământ de raze.")]
        public Sprite arsura;

        [Tooltip("Semnul mic de „orbit”, deasupra capului, cât își pierde tura.")]
        public Sprite orbit;

        [Tooltip("Glaive-ul Kaiei în zbor (desenul din Actul 1; o imagine cu transparență, nu lumină).")]
        public Sprite glaive;

        [Tooltip("Semnul vânătoarei: ținta din iconița autorului, albă, colorată în joc.")]
        public Sprite semn;

        [Tooltip("Cuțitul de aruncat al lui Finn în zbor (desenul din Actul 1; o imagine cu transparență, cu vârful spre dreapta).")]
        public Sprite cutit;

        [Tooltip("Un fir de fum care urcă (generat, alb pe transparent; jocul îl colorează): fumul lui Pas în umbră.")]
        public Sprite fum;

        [Tooltip("Petele de sânge din lovitură, mate, ca în DD (generate; Tools/img/pete_sange.py): 0-1 și 6-7 mari, 2-3 și 8-9 medii, restul stropi mici.")]
        public Sprite[] pete = new Sprite[0];

        [Uitat("a file of the game")] static EfecteLumina s_Toate;
        static Sprite s_Halou, s_Scanteie;

        /// <summary>The asset in Resources (null if it was not made yet: the fight then shows no light).</summary>
        public static EfecteLumina Toate => s_Toate != null ? s_Toate : s_Toate = Resources.Load<EfecteLumina>("EfecteLumina");

        /// <summary>A soft round glow (128×128), white, brightest in the middle and fading to nothing at the edge.</summary>
        public static Sprite Halou => s_Halou != null ? s_Halou : s_Halou = Rotund("Halou", 128, 2.2f);

        /// <summary>A spark (32×32): a small bright core in a faint glow.</summary>
        public static Sprite Scanteie => s_Scanteie != null ? s_Scanteie : s_Scanteie = Rotund("Scanteie", 32, 5f);

        static Sprite Rotund(string nume, int w, float tarie)
        {
            var tex = new Texture2D(w, w, TextureFormat.RGBA32, true) { name = nume, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * w];
            for (int y = 0; y < w; y++)
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f) / w * 2f - 1f, dy = (y + 0.5f) / w * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - r);
                    a = Mathf.Pow(a, tarie) + 0.35f * Mathf.Pow(a, 1.2f) * (tarie > 3f ? 0.4f : 1f);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, w, w), new Vector2(0.5f, 0.5f), w);
        }

        /// <summary>The warm gold of the light.</summary>
        public static readonly Color Auriu = new Color(1f, 0.82f, 0.48f, 1f);
    }
}
