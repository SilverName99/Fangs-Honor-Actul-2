using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The strike, as in DD: when someone strikes, the fight darkens, the camera closes in a little and two big images
    /// come up over it: the striker on their own side (allies on the left, enemies on the right) and the one struck on
    /// the other, with a little movement. The striker presses in towards the middle and grows a little; the one struck
    /// jolts, flashes red and is pushed back. An image cut off at an edge (at the knees, the body behind) keeps that
    /// edge just outside the screen the whole time. The images are not lit by the scene's lights, but tinted by the
    /// general light, so they are darker at night.
    /// </summary>
    public class Lovitura : MonoBehaviour
    {
        [Tooltip("Cât durează toată lovitura, în secunde.")]
        public float durata = 1.6f;

        [Tooltip("Cât de întunecat devine restul luptei (0..1). Amestecul se face în culori liniare, deci pe ecran întunecă mai puțin decât arată numărul: 0.88 lasă cam 40% din luminozitate.")]
        [Range(0f, 1f)] public float intunecare = 0.88f;

        [Tooltip("Cât se apropie camera (0.04 = 4%).")]
        [Range(0f, 0.2f)] public float apropiere = 0.04f;

        [Tooltip("Centrul unei imagini netăiate în spate: cât de departe de mijlocul ecranului, din lățimea lui.")]
        [Range(0f, 0.5f)] public float departeDeMijloc = 0.21f;

        [Tooltip("Cât înaintează cel care lovește spre mijloc, din lățimea ecranului.")]
        [Range(0f, 0.2f)] public float inaintare = 0.05f;

        [Tooltip("Cât e împins înapoi cel lovit, din lățimea ecranului.")]
        [Range(0f, 0.2f)] public float impingere = 0.035f;

        [Tooltip("Ordinea de desenare a întunecării; imaginile vin peste ea (sub ploaia de pe ecran).")]
        public int ordine = 70;

        [Tooltip("Materialul neluminat al sprite-urilor (Sprite-Unlit-Default).")]
        public Material neluminat;

        [Tooltip("Lumina generală: imaginile iau din culoarea și tăria ei.")]
        public Light2D lumina;

        /// <summary>True while a strike is on screen.</summary>
        public bool Ruleaza { get; private set; }

        const float k_Peste = 0.015f;   // how far a cut edge stays outside the screen, of the screen's width or height

        Camera m_Cam;
        SpriteRenderer m_Umbra, m_Atacator, m_Tinta;

        void Awake()
        {
            m_Cam = Camera.main;
            var alb = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                                    new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width);
            m_Umbra = Nou("Lovitura: umbra", ordine);
            m_Umbra.sprite = alb;
            m_Tinta = Nou("Lovitura: cel lovit", ordine + 10);
            m_Atacator = Nou("Lovitura: cel care loveste", ordine + 11);
        }

        SpriteRenderer Nou(string nume, int ordineDesen)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(m_Cam != null ? m_Cam.transform : transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, 9f);
            var sr = go.AddComponent<SpriteRenderer>();
            if (neluminat != null) sr.sharedMaterial = neluminat;
            sr.sortingOrder = ordineDesen;
            sr.enabled = false;
            return sr;
        }

        /// <summary>For the test panel: the front ally strikes the front enemy, or the other way round.</summary>
        public void Testeaza(bool aliatulLoveste)
        {
            var a = FindAnyObjectByType<AsezareLupta>();
            if (a == null || a.aliatiPusi.Count == 0 || a.inamiciPusi.Count == 0)
                return;
            if (aliatulLoveste) Joaca(a.aliatiPusi[0], a.inamiciPusi[0]);
            else Joaca(a.inamiciPusi[0], a.aliatiPusi[0]);
        }

        /// <summary>
        /// Shows an ability used in the fight: the strike of the user on the first one reached, then over each one what
        /// it did (the damage, "Crit!", "Ratat", or the ability's name on an ally). Ends when all of it is over.
        /// </summary>
        public IEnumerator Joaca(InLupta atacator, Abilitate a, System.Collections.Generic.List<LuptaPeRunde.Rezultat> rez)
        {
            var ui = FindAnyObjectByType<FangsHonor.Interfata.InterfataLupta>();
            if (a.Loveste && rez.Count > 0)
            {
                Joaca(atacator, rez[0].tinta);
                while (Ruleaza) yield return null;
            }
            foreach (var r in rez)
            {
                if (ui == null) break;
                if (!a.Loveste) ui.Numar(r.tinta, a.nume, new Color(1f, 0.85f, 0.4f), 28f);
                else if (r.ratat) ui.Numar(r.tinta, "Ratat", new Color(0.9f, 0.88f, 0.8f), 30f);
                else ui.Numar(r.tinta, (r.critic ? "Crit! " : "") + r.dauna, r.critic ? new Color(1f, 0.6f, 0.15f) : new Color(0.95f, 0.2f, 0.12f), r.critic ? 44f : 38f);
            }
            yield return new WaitForSeconds(0.5f);
        }

        /// <summary>Shows the strike of <paramref name="atacator"/> on <paramref name="tinta"/> (nothing if one is already on).</summary>
        public void Joaca(InLupta atacator, InLupta tinta)
        {
            if (Ruleaza || m_Cam == null || atacator == null || tinta == null || atacator.imagini == null || tinta.imagini == null)
                return;
            if (atacator.imagini.lovitura.sprite == null || tinta.imagini.lovit.sprite == null)
                return;
            StartCoroutine(Desfasoara(atacator, tinta));
        }

        IEnumerator Desfasoara(InLupta atacator, InLupta tinta)
        {
            Ruleaza = true;
            var ia = atacator.imagini.lovitura;
            var it = tinta.imagini.lovit;
            m_Atacator.sprite = ia.sprite;
            m_Tinta.sprite = it.sprite;
            m_Umbra.enabled = m_Atacator.enabled = m_Tinta.enabled = true;
            float marime0 = m_Cam.orthographicSize;
            var nuanta = Nuanta();
            for (float t = 0f; t < durata; t += Time.deltaTime)
            {
                float u = t / durata;
                float vizibil = Mathf.Clamp01(t / 0.12f) * Mathf.Clamp01((durata - t) / 0.25f);   // in fast, out a little slower
                float mers = 1f - Mathf.Pow(1f - u, 3f);                                           // fast at first, then slowing
                m_Cam.orthographicSize = marime0 * (1f - apropiere * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.2f)) * Mathf.Clamp01((durata - t) / 0.3f));
                float tremur = Mathf.Sin(t * 70f) * Mathf.Exp(-t * 9f) * 0.012f;                  // the jolt of the blow, dying out

                Aseaza(m_Atacator, ia, atacator.aliat, atacator.imagini, inaintare * (1f - mers), 1f + 0.04f * mers);
                Aseaza(m_Tinta, it, tinta.aliat, tinta.imagini, impingere * mers + tremur, 1.02f - 0.02f * mers);

                var rosu = Color.Lerp(new Color(1f, 0.5f, 0.45f), Color.white, Mathf.Clamp01(t / 0.35f));   // the one struck flashes red
                m_Atacator.color = new Color(nuanta.r, nuanta.g, nuanta.b, vizibil);
                m_Tinta.color = new Color(nuanta.r * rosu.r, nuanta.g * rosu.g, nuanta.b * rosu.b, vizibil);
                float h = m_Cam.orthographicSize * 2f;
                m_Umbra.transform.localScale = new Vector3(h * m_Cam.aspect * 1.2f, h * 1.2f, 1f);
                m_Umbra.color = new Color(0.02f, 0.015f, 0.01f, intunecare * vizibil);
                yield return null;
            }
            m_Cam.orthographicSize = marime0;
            m_Umbra.enabled = m_Atacator.enabled = m_Tinta.enabled = false;
            Ruleaza = false;
        }

        /// <summary>
        /// Puts an image on its side of the screen, as big as fits (scaled by <paramref name="scara"/>), moved out
        /// towards its own side by <paramref name="spreAfara"/> (of the screen's width), with its cut edges outside.
        /// </summary>
        void Aseaza(SpriteRenderer sr, ImaginiLovitura.Imagine im, bool stanga, ImaginiLovitura fisa, float spreAfara, float scara)
        {
            float H = m_Cam.orthographicSize * 2f, W = H * m_Cam.aspect;
            var b = sr.sprite.bounds;
            float k = Mathf.Min(fisa.latimeMaxima * W / b.size.x, fisa.inaltimeMaxima * H / b.size.y) * scara;
            float w = b.size.x * k, h = b.size.y * k;
            float semn = stanga ? -1f : 1f;
            bool taiatInSpate = stanga ? im.taiatStanga : im.taiatDreapta;
            float x = taiatInSpate ? semn * (W / 2f + k_Peste * W - w / 2f) : semn * departeDeMijloc * W;
            x += semn * spreAfara * W;
            float y = im.taiatJos ? -H / 2f - k_Peste * H + h / 2f
                    : im.taiatSus ? H / 2f + k_Peste * H - h / 2f
                    : -0.04f * H;
            sr.transform.localPosition = new Vector3(x - b.center.x * k, y - b.center.y * k, 9f);
            sr.transform.localScale = new Vector3(k, k, 1f);
        }

        /// <summary>White by day; at night or in bad weather, a little of the general light's colour and dimness.</summary>
        Color Nuanta()
        {
            if (lumina == null)
                return Color.white;
            var c = lumina.color * Mathf.Clamp01(lumina.intensity);
            return Color.Lerp(Color.white, new Color(c.r, c.g, c.b, 1f), 0.5f);
        }
    }
}
