using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// An engraving at one end of the fight panel (the Sol Library on the left, the dragon's eye on the right, asked by the
    /// author): in the middle of the empty square between the panel's outer rim and its first (or last) part, as big as
    /// that square lets it, touching its edges, without a frame. The square is wider on a wider screen (the panel's parts
    /// stay in the middle, 1920 wide), so it is measured again whenever the panel's width changes. Where the banner hangs
    /// over the square, the engraving stays clear of it: whole under its point or, on a wider screen, whole beside it.
    /// </summary>
    public class CapatPanou : MonoBehaviour
    {
        [Tooltip("Panoul întreg, cât ecranul de lat (părțile stau la mijlocul lui, pe 1920).")]
        public RectTransform panou;

        [Tooltip("La capătul din dreapta (altfel, din stânga).")]
        public bool dreapta;

        [Tooltip("Unde începe (stânga) sau se termină (dreapta) partea de lângă el, din cei 1920 ai părților.")]
        public float marginePartii = 172f;

        [Tooltip("Cât ține rama de piatră de la marginea ecranului.")]
        public float rama = 18f;

        [Tooltip("Spațiul liber până la rama părții de lângă el.")]
        public float spatiu = 6f;

        [Tooltip("De jos și de sus: cât ocupă și părțile.")]
        public float jos = 24f, sus = 256f;

        [Tooltip("Lățimea și înălțimea imaginii (pentru proporții).")]
        public Vector2 imagine = new Vector2(1f, 1f);

        [Tooltip("Steagul care atârnă peste pătrat: până unde ține în lat (de la marginea ecranului) și cât de jos îi ajunge vârful (de la marginea de jos a panoului). Zero: nu e niciunul.")]
        public Vector2 steag;

        [Tooltip("Cât e mutat desenul față de marginea lui întunecată: pe mijloc stă desenul, nu marginea.")]
        public Vector2 relief;

        float m_Latime = -1f;

        void LateUpdate()
        {
            if (panou == null) return;
            float w = panou.rect.width;
            if (Mathf.Approximately(w, m_Latime)) return;
            m_Latime = w;
            float mijloc = w * 0.5f, parti = 1920f * 0.5f;
            float x0, x1;
            if (!dreapta) { x0 = rama; x1 = mijloc - parti + marginePartii - spatiu; }
            else { x0 = mijloc - parti + marginePartii + spatiu; x1 = w - rama; }
            float lat = Mathf.Max(10f, x1 - x0), mijlocul = (x0 + x1) * 0.5f, pana = sus;
            float k = Mathf.Min(lat / imagine.x, (sus - jos) / imagine.y);   // as big as the square lets it: it touches its edges
            if (steag.y > 0f)
            {
                // clear of the banner, always in the middle between the square's sides: under its point or beside it,
                // whichever leaves it bigger
                float sub = Mathf.Min(lat / imagine.x, (steag.y - jos) / imagine.y);
                float langa = Mathf.Min(2f * (mijlocul - steag.x) / imagine.x, (sus - jos) / imagine.y);
                k = Mathf.Max(sub, langa);
                if (sub >= langa) pana = steag.y;
            }
            var rt = (RectTransform)transform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(imagine.x * k, imagine.y * k);
            rt.anchoredPosition = new Vector2(mijlocul, (jos + pana) * 0.5f) - relief;
        }
    }
}
