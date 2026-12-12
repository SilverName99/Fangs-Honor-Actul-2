using System.Collections;
using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The strike, as in DD: the one who strikes comes out of his place into the foreground, big, on his own side
    /// (allies on the left, enemies on the right), and the ones struck come up on the other side, all of them when an
    /// ability reaches several at once; neither stays at his place on the field meanwhile. The rest of the fight stays
    /// behind, blurred, greyer and darkened (shader FangsHonor/EstompareFundal). Over the images: the sword's trail (the
    /// arc of light it leaves in the air), blood, the damage and "Crit!", or "Ratat" for a miss. An ability on allies
    /// shows the one using it and its name. The striker presses in and grows a little; the ones struck jolt, flash red
    /// and are pushed back. An image cut off at an edge keeps that edge just outside the screen. The images are not lit
    /// by the scene's lights but tinted by the general light, so they are darker at night. The bottom panel stays,
    /// darkened (by the interface).
    /// </summary>
    public class Lovitura : MonoBehaviour
    {
        [Tooltip("Cât durează toată lovitura, în secunde.")]
        public float durata = 1.9f;

        [Tooltip("Cât se apropie camera (0.04 = 4%).")]
        [Range(0f, 0.2f)] public float apropiere = 0.04f;

        [Tooltip("Centrul unei imagini netăiate în spate: cât de departe de mijlocul ecranului, din lățimea lui.")]
        [Range(0f, 0.5f)] public float departeDeMijloc = 0.21f;

        [Tooltip("Cât înaintează cel care lovește spre mijloc, din lățimea ecranului.")]
        [Range(0f, 0.2f)] public float inaintare = 0.05f;

        [Tooltip("Cât e împins înapoi cel lovit, din lățimea ecranului.")]
        [Range(0f, 0.2f)] public float impingere = 0.035f;

        [Tooltip("Cât din înălțimea ecranului acoperă jos panoul interfeței: imaginile încap deasupra lui, iar marginea de jos tăiată stă după el.")]
        [Range(0f, 0.5f)] public float josPanou = 0.26f;

        [Tooltip("Materialul neluminat al sprite-urilor (Sprite-Unlit-Default).")]
        public Material neluminat;

        [Tooltip("Materialul care estompează și întunecă lupta din spate (FangsHonor/EstompareFundal).")]
        public Material estompare;

        [Tooltip("Lumina generală: imaginile iau din culoarea și tăria ei.")]
        public Light2D lumina;

        [Tooltip("Tema interfeței: sângele, urma sabiei, „Crit!”.")]
        public TemaInterfata tema;

        /// <summary>True while a strike is on screen.</summary>
        public bool Ruleaza { get; private set; }

        const float k_Peste = 0.015f;   // how far a cut edge stays outside the screen, of the screen's width or height
        const string k_Strat = "Ecran"; // after the Camera Sorting Layer Texture, so the blur does not take in the strike
        const int k_Fond = -40;         // the blurred fight; the images and effects over it, the drops on the screen (0) over all

        Camera m_Cam;
        SpriteRenderer m_Fond, m_Atacator, m_Urma;
        Sprite m_Dara, m_Arc;
        readonly List<SpriteRenderer> m_Tinte = new List<SpriteRenderer>(), m_Sange = new List<SpriteRenderer>(), m_Crit = new List<SpriteRenderer>();
        readonly List<TextMeshPro> m_Numere = new List<TextMeshPro>();
        MaterialPropertyBlock m_Bloc;
        int m_Intensitate;

        void Awake()
        {
            m_Cam = Camera.main;
            m_Bloc = new MaterialPropertyBlock();
            m_Intensitate = Shader.PropertyToID("_Intensitate");
            var alb = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                                    new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width);
            m_Fond = Nou("Lovitura: fundalul estompat", k_Fond, estompare);
            m_Fond.sprite = alb;
            m_Atacator = Nou("Lovitura: cel care loveste", k_Fond + 20, neluminat);
            m_Urma = Nou("Lovitura: urma armei", k_Fond + 25, neluminat);
            m_Dara = Dara();
            m_Arc = Arc();
        }

        SpriteRenderer Nou(string nume, int ordine, Material mat)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(m_Cam != null ? m_Cam.transform : transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, 9f);
            var sr = go.AddComponent<SpriteRenderer>();
            if (mat != null) sr.sharedMaterial = mat;
            sr.sortingLayerName = k_Strat;
            sr.sortingOrder = ordine;
            sr.enabled = false;
            return sr;
        }

        TextMeshPro Text(int ordine)
        {
            var go = new GameObject("Lovitura: numar");
            go.transform.SetParent(m_Cam.transform, false);
            var t = go.AddComponent<TextMeshPro>();
            if (tema != null && tema.FontTitlu != null) t.font = tema.FontTitlu;
            t.alignment = TextAlignmentOptions.Center;
            t.fontStyle = FontStyles.Bold;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.25f;
            t.outlineColor = new Color32(25, 6, 2, 255);
            t.rectTransform.sizeDelta = new Vector2(20f, 4f);
            var r = t.GetComponent<MeshRenderer>();
            r.sortingLayerName = k_Strat;
            r.sortingOrder = ordine;
            go.SetActive(false);
            return t;
        }

        /// <summary>For the test panel: the front ally strikes the front enemy with his first ability, or the other way round.</summary>
        public void Testeaza(bool aliatulLoveste)
        {
            var a = FindAnyObjectByType<AsezareLupta>();
            if (Ruleaza || a == null || a.aliatiPusi.Count == 0 || a.inamiciPusi.Count == 0)
                return;
            var cine = aliatulLoveste ? a.aliatiPusi[0] : a.inamiciPusi[0];
            var tinta = aliatulLoveste ? a.inamiciPusi[0] : a.aliatiPusi[0];
            var abil = cine.active.Count > 0 ? cine.active[0] : null;
            if (abil == null) return;
            bool crit = Random.value < 0.3f;
            var rez = new List<LuptaPeRunde.Rezultat> { new LuptaPeRunde.Rezultat { tinta = tinta, critic = crit, dauna = crit ? 11 : 7 } };
            StartCoroutine(Joaca(cine, abil, rez));
        }

        /// <summary>Shows an ability used in the fight, with what it did to each one it reached; ends when it is over.</summary>
        public IEnumerator Joaca(InLupta atacator, Abilitate a, List<LuptaPeRunde.Rezultat> rez)
        {
            if (Ruleaza || m_Cam == null || atacator == null || a == null) yield break;
            var imagine = a.imagine != null && a.imagine.sprite != null ? a.imagine : atacator.imagini != null ? atacator.imagini.lovitura : null;
            if (imagine == null || imagine.sprite == null) yield break;
            Ruleaza = true;
            bool loveste = a.Loveste;

            // the ones struck, on the other side; those at the field are hidden meanwhile
            var arata = new List<LuptaPeRunde.Rezultat>();
            if (loveste) foreach (var r in rez) if (r.tinta != null && r.tinta.imagini != null && r.tinta.imagini.lovit.sprite != null) arata.Add(r);
            while (m_Tinte.Count < arata.Count)
            {
                m_Tinte.Add(Nou("Lovitura: cel lovit", k_Fond + 10, neluminat));
                m_Sange.Add(Nou("Lovitura: sange", k_Fond + 30, neluminat));
                m_Crit.Add(Nou("Lovitura: crit", k_Fond + 32, neluminat));
                m_Numere.Add(Text(k_Fond + 31));
            }
            var ascunse = new List<Renderer>();
            Ascunde(atacator, ascunse);
            foreach (var r in arata) Ascunde(r.tinta, ascunse);

            m_Atacator.sprite = imagine.sprite;
            m_Atacator.enabled = m_Fond.enabled = true;
            for (int i = 0; i < arata.Count; i++)
            {
                m_Tinte[i].sprite = arata[i].tinta.imagini.lovit.sprite;
                m_Tinte[i].sortingOrder = k_Fond + 10 + i;   // the outer ones in front: they cover the inner ones' cut backs
                m_Tinte[i].enabled = true;
                m_Sange[i].sprite = tema != null ? tema.sange : null;
                m_Crit[i].sprite = tema != null ? tema.crit : null;
                var n = m_Numere[i];
                n.text = arata[i].ratat ? "Ratat" : arata[i].dauna.ToString();
                n.color = arata[i].ratat ? new Color(0.92f, 0.9f, 0.84f) : arata[i].critic ? new Color(1f, 0.62f, 0.14f) : new Color(0.96f, 0.22f, 0.12f);
                n.fontSize = arata[i].ratat ? 16f : arata[i].critic ? 26f : 21f;
            }
            float unghiSange = Random.Range(-25f, 25f);
            bool cuUrma = loveste && a.urma != TipUrma.Niciuna;
            if (cuUrma) m_Urma.sprite = a.urma == TipUrma.Taietura ? m_Arc : m_Dara;

            // an ability on allies: the one using it, and its name
            TextMeshPro numeAbil = null;
            if (!loveste)
            {
                if (m_Numere.Count == 0) m_Numere.Add(Text(k_Fond + 31));
                numeAbil = m_Numere[0];
                numeAbil.text = a.nume;
                numeAbil.color = new Color(1f, 0.86f, 0.45f);
                numeAbil.fontSize = 18f;
            }

            float marime0 = m_Cam.orthographicSize;
            var nuanta = Nuanta();
            const float impact = 0.22f;
            for (float t = 0f; t < durata; t += Time.deltaTime)
            {
                float u = t / durata;
                float vizibil = Mathf.Clamp01(t / 0.12f) * Mathf.Clamp01((durata - t) / 0.28f);
                float mers = 1f - Mathf.Pow(1f - u, 3f);
                m_Cam.orthographicSize = marime0 * (1f - apropiere * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.2f)) * Mathf.Clamp01((durata - t) / 0.3f));
                float H = m_Cam.orthographicSize * 2f, W = H * m_Cam.aspect;

                m_Fond.transform.localScale = new Vector3(W * 1.1f, H * 1.1f, 1f);
                m_Fond.GetPropertyBlock(m_Bloc);
                m_Bloc.SetFloat(m_Intensitate, vizibil);
                m_Fond.SetPropertyBlock(m_Bloc);

                var cAt = Aseaza(m_Atacator, imagine, atacator.aliat, atacator.imagini, inaintare * (1f - mers), 1f + 0.04f * mers, 0, 1);
                m_Atacator.color = new Color(nuanta.r, nuanta.g, nuanta.b, vizibil);

                float dupa = t - impact;   // the effects start at the blow
                for (int i = 0; i < arata.Count; i++)
                {
                    var r = arata[i];
                    float tremur = r.ratat ? 0f : Mathf.Sin(t * 70f) * Mathf.Exp(-t * 9f) * 0.012f;
                    float inapoi = r.ratat ? impingere * 1.6f * mers : impingere * mers;   // a miss: he leaps aside
                    float sc = arata.Count == 1 ? 1f : arata.Count == 2 ? 0.86f : 0.74f;
                    var c = Aseaza(m_Tinte[i], r.tinta.imagini.lovit, r.tinta.aliat, r.tinta.imagini, inapoi + tremur, (1.02f - 0.02f * mers) * sc, i, arata.Count);
                    var rosu = r.ratat ? Color.white : Color.Lerp(new Color(1f, 0.5f, 0.45f), Color.white, Mathf.Clamp01(t / 0.35f));
                    m_Tinte[i].color = new Color(nuanta.r * rosu.r, nuanta.g * rosu.g, nuanta.b * rosu.b, vizibil);

                    // blood bursting from the middle of the body
                    var sa = m_Sange[i];
                    sa.enabled = !r.ratat && dupa > 0f && sa.sprite != null;
                    if (sa.enabled)
                    {
                        float s = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(dupa / 0.12f)) * (r.critic ? 1.25f : 1f);
                        float k = H * 0.3f / sa.sprite.bounds.size.y * s;
                        sa.transform.localPosition = new Vector3(c.x + (r.tinta.aliat ? 1f : -1f) * W * 0.02f, c.y + H * 0.06f, 9f);
                        sa.transform.localScale = new Vector3(r.tinta.aliat ? -k : k, k, 1f);
                        sa.transform.localRotation = Quaternion.Euler(0f, 0f, unghiSange + i * 40f);
                        sa.color = new Color(1f, 1f, 1f, vizibil * Mathf.Clamp01((durata - 0.35f - t) / 0.5f + 0.4f));
                    }

                    // the damage rising, and "Crit!" over it
                    var n = m_Numere[i];
                    n.gameObject.SetActive(dupa > 0f);
                    if (dupa > 0f)
                    {
                        float pop = 1f + 0.5f * Mathf.Exp(-dupa * 12f);
                        n.transform.localPosition = new Vector3(c.x, c.y + H * (0.12f + 0.05f * Mathf.Sqrt(Mathf.Clamp01(dupa))), 8f);
                        n.transform.localScale = Vector3.one * pop * H / 20f;
                        n.alpha = vizibil;
                    }
                    var cr = m_Crit[i];
                    cr.enabled = r.critic && dupa > 0f && cr.sprite != null;
                    if (cr.enabled)
                    {
                        float pop = 1f + 0.6f * Mathf.Exp(-dupa * 10f);
                        float k = H * 0.11f / cr.sprite.bounds.size.y * pop;
                        cr.transform.localPosition = new Vector3(c.x, c.y + H * (0.24f + 0.05f * Mathf.Sqrt(Mathf.Clamp01(dupa))), 9f);
                        cr.transform.localScale = new Vector3(k, k, 1f);
                        cr.transform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                        cr.color = new Color(1f, 1f, 1f, vizibil);
                    }
                }

                // the weapon's trail, in its direction (asked by the author): a thrust leaves a straight streak along the
                // blade, shooting on beyond its tip; a cut, an arc swept from the tip. Pale, like steel, not blue: a plain
                // iron sword (a magic weapon could have its own colour)
                m_Urma.enabled = cuUrma && dupa > -0.08f && dupa < 0.42f;
                if (m_Urma.enabled)
                {
                    float viata = Mathf.Clamp01((dupa + 0.08f) / 0.5f);
                    var bAt = m_Atacator.sprite.bounds;
                    float kAt = m_Atacator.transform.localScale.x;
                    float wAt = bAt.size.x * kAt, hAt = bAt.size.y * kAt;
                    Vector2 colt = (Vector2)m_Atacator.transform.localPosition + (Vector2)bAt.center * kAt - new Vector2(wAt, -hAt) * 0.5f;   // top-left
                    float sens = atacator.aliat ? 1f : -1f;   // an enemy's image would face the other way
                    var varf = new Vector2(colt.x + a.varf.x * wAt, colt.y - a.varf.y * hAt);
                    float lama = Mathf.Max(0.05f * W, (a.varf.x - a.maner) * wAt);
                    float alfa = Mathf.Clamp01(viata * 5f) * Mathf.Clamp01(1f - viata) * vizibil;
                    if (a.urma == TipUrma.Impunsatura)
                    {
                        float lung = lama * 2.1f, gros = H * 0.06f;
                        float inainte = W * 0.07f * Mathf.Sqrt(viata);            // the streak shoots on with the blow
                        float capat = varf.x + sens * (lama * 0.45f + inainte);   // its front end, ahead of the tip
                        m_Urma.transform.localPosition = new Vector3(capat - sens * lung * 0.5f, varf.y, 9f);
                        m_Urma.transform.localScale = new Vector3(sens * lung / m_Urma.sprite.bounds.size.x, gros / m_Urma.sprite.bounds.size.y, 1f);
                        m_Urma.transform.localRotation = Quaternion.identity;
                        m_Urma.color = new Color(0.95f, 0.94f, 0.9f, 0.9f * alfa);
                    }
                    else
                    {
                        float lat = W * 0.36f, inalt = H * 0.2f;
                        m_Urma.transform.localPosition = new Vector3(varf.x + sens * lat * 0.42f, varf.y - inalt * 0.15f, 9f);
                        m_Urma.transform.localScale = new Vector3(sens * lat / m_Urma.sprite.bounds.size.x * (0.9f + 0.15f * viata), inalt / m_Urma.sprite.bounds.size.y, 1f);
                        m_Urma.transform.localRotation = Quaternion.Euler(0f, 0f, -sens * 6f);
                        m_Urma.color = new Color(0.95f, 0.94f, 0.9f, 0.85f * alfa);
                    }
                }

                if (numeAbil != null)
                {
                    numeAbil.gameObject.SetActive(t > impact);
                    numeAbil.transform.localPosition = new Vector3(atacator.aliat ? W * 0.12f : -W * 0.12f, H * 0.1f, 8f);
                    numeAbil.transform.localScale = Vector3.one * H / 20f;
                    numeAbil.alpha = vizibil;
                }
                yield return null;
            }
            m_Cam.orthographicSize = marime0;
            m_Fond.enabled = m_Atacator.enabled = m_Urma.enabled = false;
            foreach (var x in m_Tinte) x.enabled = false;
            foreach (var x in m_Sange) x.enabled = false;
            foreach (var x in m_Crit) x.enabled = false;
            foreach (var x in m_Numere) x.gameObject.SetActive(false);
            foreach (var r in ascunse) if (r != null) r.enabled = true;
            Ruleaza = false;
        }

        /// <summary>A thrust's streak (256×32), drawn in code, white: a thin bright core, bright near its front end (+x) and
        /// fading in a long tail behind, with two faint speed lines beside it.</summary>
        static Sprite Dara()
        {
            const int w = 256, h = 32;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { name = "Dara", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = (x + 0.5f) / w, v = (y + 0.5f) / h * 2f - 1f;
                    float lung = Mathf.Pow(u, 1.6f) * Mathf.Clamp01((1f - u) / 0.06f);               // long tail, sharp front
                    float miez = Mathf.Exp(-v * v / 0.012f) + 0.35f * Mathf.Exp(-v * v / 0.08f);       // core and soft halo
                    float linii = 0.3f * (Mathf.Exp(-(v - 0.55f) * (v - 0.55f) / 0.004f) + Mathf.Exp(-(v + 0.6f) * (v + 0.6f) / 0.004f))
                                  * Mathf.Clamp01((u - 0.25f) / 0.4f) * Mathf.Clamp01((0.92f - u) / 0.1f);
                    float a = Mathf.Clamp01(lung * miez + linii);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>A cut's arc (256×128), drawn in code, white: a crescent, thickest in its middle and thin at both ends,
        /// brighter towards its front end (+x).</summary>
        static Sprite Arc()
        {
            const int w = 256, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { name = "Arc", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[w * h];
            var c = new Vector2(0.5f, -0.5f);   // the arc's centre, below the image (in units of the width)
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var p = new Vector2((x + 0.5f) / w, (y + 0.5f) / w);
                    var d = p - c;
                    float r = d.magnitude, ang = Mathf.Atan2(d.x, d.y);   // 0 at the top, + to the right
                    float t = Mathf.InverseLerp(-0.55f, 0.55f, ang);        // 0..1 along the arc, left to right
                    float gros = 0.085f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) + 0.005f;
                    float a = t <= 0f || t >= 1f ? 0f : Mathf.Clamp01(1f - Mathf.Abs(r - 0.9f) / gros) * (0.35f + 0.65f * t);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>Hides a fighter at his place for the strike (remembering what to show again).</summary>
        static void Ascunde(InLupta l, List<Renderer> ascunse)
        {
            foreach (var r in l.GetComponentsInChildren<Renderer>())
                if (r.enabled) { r.enabled = false; ascunse.Add(r); }
        }

        /// <summary>
        /// Puts an image on its side of the screen, as big as fits (scaled by <paramref name="scara"/>), moved out
        /// towards its own side by <paramref name="spreAfara"/> (of the screen's width), with its cut edges outside.
        /// With several on one side (<paramref name="cati"/>), the i-th stands further out; only the outermost keeps its
        /// cut back edge at the screen's edge. Returns the image's centre (camera space).
        /// </summary>
        Vector2 Aseaza(SpriteRenderer sr, ImaginiLovitura.Imagine im, bool stanga, ImaginiLovitura fisa, float spreAfara, float scara, int i, int cati)
        {
            float H = m_Cam.orthographicSize * 2f, W = H * m_Cam.aspect;
            var b = sr.sprite.bounds;
            float latime = fisa != null ? fisa.latimeMaxima : 0.5f, inaltime = fisa != null ? fisa.inaltimeMaxima : 0.9f;
            float jos = -H / 2f + josPanou * H, inalt = H / 2f - jos;   // the room above the panel
            float k = Mathf.Min(latime * W / b.size.x, inaltime * inalt / b.size.y) * scara;
            float w = b.size.x * k, h = b.size.y * k;
            float semn = stanga ? -1f : 1f;
            bool taiatInSpate = stanga ? im.taiatStanga : im.taiatDreapta;
            float x;
            if (cati <= 1)
                x = taiatInSpate ? semn * (W / 2f + k_Peste * W - w / 2f) : semn * departeDeMijloc * W;
            else
            {
                // spread from near the middle to the edge; the outermost one keeps its cut edge outside
                float exterior = taiatInSpate ? W / 2f + k_Peste * W - w / 2f : (departeDeMijloc + 0.12f) * W;
                float interior = Mathf.Min(exterior, W * 0.1f + w * 0.3f);
                x = semn * Mathf.Lerp(interior, exterior, cati == 1 ? 1f : (float)i / (cati - 1));
            }
            x += semn * spreAfara * W;
            float y = im.taiatJos ? jos - 0.07f * H + h / 2f          // the cut bottom edge behind the panel
                    : im.taiatSus ? H / 2f + k_Peste * H - h / 2f
                    : jos + inalt * 0.46f;
            sr.transform.localPosition = new Vector3(x - b.center.x * k, y - b.center.y * k, 9f);
            sr.transform.localScale = new Vector3(k, k, 1f);
            return new Vector2(x, y);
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
