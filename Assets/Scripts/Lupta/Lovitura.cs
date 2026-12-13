using System.Collections;
using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The strike: the rest of the fight goes behind, blurred, greyer and darkened (shader FangsHonor/EstompareFundal),
    /// and the one who strikes and the ones struck stay where they stand, each shown by his strike image (the pose of
    /// the blow, or of being hit), 20% bigger than he is on the field and growing to it there (asked by the author:
    /// not big from the screen's sides). The edges at which an image is cut off (the knees, the body behind) fade out
    /// (shader FangsHonor/ImagineEstompata). Over them: the weapon's trail in its direction, blood, the damage and
    /// "Crit!", or "Ratat" for a miss; an ability on allies shows its user and its name. The striker lunges a little
    /// towards his target; the ones struck jolt, flash red and are pushed back. The images are not lit by the scene's
    /// lights but tinted by the general light, so they are darker at night. The bottom panel stays, darkened (by the
    /// interface).
    /// </summary>
    public class Lovitura : MonoBehaviour
    {
        [Tooltip("Cât durează toată lovitura, în secunde.")]
        public float durata = 1.8f;

        [Tooltip("Cât de mare e fiecare în lovitură, față de cât e pe câmp (1.32 = cu 20% și apoi încă 10% mai mare).")]
        public float marire = 1.32f;   // 20% asked first, then 10% more (13 December 2026)

        /// <summary>
        /// Where the fight's panel ends at the top, in pixels from the bottom of the screen (set by the interface). The
        /// images then stand on it, their lower part behind it (asked by the author); without it they stand where the
        /// fighters' feet are.
        /// </summary>
        public System.Func<float> susPanou;

        [Tooltip("Cât din înălțimea imaginii stă în spatele panoului de jos.")]
        public float subPanou = 0.14f;

        [Tooltip("Cât se apropie camera (0.03 = 3%).")]
        [Range(0f, 0.2f)] public float apropiere = 0.03f;

        [Tooltip("Cât se avântă cel care lovește spre țintă, în unități.")]
        public float avant = 0.6f;

        [Tooltip("Cât e împins înapoi cel lovit, în unități.")]
        public float impingere = 0.4f;

        [Tooltip("Materialul care estompează marginile tăiate ale imaginilor (FangsHonor/ImagineEstompata).")]
        public Material imagine;

        [Tooltip("Materialul neluminat al sprite-urilor (Sprite-Unlit-Default), pentru efecte.")]
        public Material neluminat;

        [Tooltip("Materialul care estompează și întunecă lupta din spate (FangsHonor/EstompareFundal).")]
        public Material estompare;

        [Tooltip("Lumina generală: imaginile iau din culoarea și tăria ei.")]
        public Light2D lumina;

        [Tooltip("Tema interfeței: sângele, „Crit!”.")]
        public TemaInterfata tema;

        /// <summary>True while a strike is on screen.</summary>
        public bool Ruleaza { get; private set; }

        const string k_Strat = "Ecran"; // after the Camera Sorting Layer Texture, so the blur does not take in the strike
        const int k_Fond = -40;         // the blurred fight; the images and effects over it, the drops on the screen (0) over all

        Camera m_Cam;
        SpriteRenderer m_Fond, m_Atacator, m_Urma;
        Sprite m_Dara, m_Arc;
        readonly List<SpriteRenderer> m_Tinte = new List<SpriteRenderer>(), m_Sange = new List<SpriteRenderer>(), m_Crit = new List<SpriteRenderer>();
        readonly List<TextMeshPro> m_Numere = new List<TextMeshPro>();
        MaterialPropertyBlock m_Bloc;
        int m_Intensitate, m_Culoare, m_Margini;

        void Awake()
        {
            m_Cam = Camera.main;
            m_Bloc = new MaterialPropertyBlock();
            m_Intensitate = Shader.PropertyToID("_Intensitate");
            m_Culoare = Shader.PropertyToID("_Culoare");
            m_Margini = Shader.PropertyToID("_Margini");
            var alb = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                                    new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width);
            m_Fond = Nou("Lovitura: fundalul estompat", k_Fond, estompare, true);
            m_Fond.sprite = alb;
            m_Atacator = Nou("Lovitura: cel care loveste", k_Fond + 20, imagine != null ? imagine : neluminat, false);
            m_Urma = Nou("Lovitura: urma armei", k_Fond + 25, neluminat, false);
            m_Dara = Dara();
            m_Arc = Arc();
        }

        /// <summary>A renderer on the strike's layer: on the camera (the blur over the whole screen) or in the world.</summary>
        SpriteRenderer Nou(string nume, int ordine, Material mat, bool peCamera)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(peCamera && m_Cam != null ? m_Cam.transform : transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, peCamera ? 9f : 0f);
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
            go.transform.SetParent(transform, false);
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

        /// <summary>Where an image stands: its centre, width and height (world units) and its top.</summary>
        struct Loc
        {
            public Vector2 centru;
            public float latime, inaltime, sus;
        }

        /// <summary>Shows an ability used in the fight, with what it did to each one it reached; ends when it is over.</summary>
        public IEnumerator Joaca(InLupta atacator, Abilitate a, List<LuptaPeRunde.Rezultat> rez)
        {
            if (Ruleaza || m_Cam == null || atacator == null || a == null) yield break;
            var imAt = a.imagine != null && a.imagine.sprite != null ? a.imagine : atacator.imagini != null ? atacator.imagini.lovitura : null;
            if (imAt == null || imAt.sprite == null) yield break;
            Ruleaza = true;
            bool loveste = a.Loveste;

            // the ones struck, each at his place; the fighters on the field are hidden meanwhile
            var arata = new List<LuptaPeRunde.Rezultat>();
            if (loveste) foreach (var r in rez) if (r.tinta != null && r.tinta.imagini != null && r.tinta.imagini.lovit.sprite != null) arata.Add(r);
            while (m_Tinte.Count < arata.Count)
            {
                m_Tinte.Add(Nou("Lovitura: cel lovit", k_Fond + 10, imagine != null ? imagine : neluminat, false));
                m_Sange.Add(Nou("Lovitura: sange", k_Fond + 30, neluminat, false));
                m_Crit.Add(Nou("Lovitura: crit", k_Fond + 32, neluminat, false));
                m_Numere.Add(Text(k_Fond + 31));
            }
            var bAt = atacator.Margini();
            var bTinte = new List<Bounds>();
            foreach (var r in arata) bTinte.Add(r.tinta.Margini());
            var ascunse = new List<Renderer>();
            Ascunde(atacator, ascunse);
            foreach (var r in arata) Ascunde(r.tinta, ascunse);

            m_Atacator.sprite = imAt.sprite;
            m_Atacator.enabled = m_Fond.enabled = true;
            for (int i = 0; i < arata.Count; i++)
            {
                m_Tinte[i].sprite = arata[i].tinta.imagini.lovit.sprite;
                m_Tinte[i].sortingOrder = k_Fond + 10 + i;
                m_Tinte[i].enabled = true;
                m_Sange[i].sprite = tema != null ? tema.sange : null;
                m_Crit[i].sprite = tema != null ? tema.crit : null;
                var n = m_Numere[i];
                n.text = arata[i].ratat ? "Ratat" : arata[i].dauna.ToString();
                n.color = arata[i].ratat ? new Color(0.92f, 0.9f, 0.84f) : arata[i].critic ? new Color(1f, 0.62f, 0.14f) : new Color(0.96f, 0.22f, 0.12f);
                n.fontSize = arata[i].ratat ? 15f : arata[i].critic ? 22f : 19f;
            }
            float unghiSange = Random.Range(-25f, 25f);
            bool cuUrma = loveste && a.urma != TipUrma.Niciuna;
            if (cuUrma) m_Urma.sprite = a.urma == TipUrma.Taietura ? m_Arc : m_Dara;
            // towards the ones struck (or the enemy's side)
            float sens = arata.Count > 0 ? Mathf.Sign(bTinte[0].center.x - bAt.center.x) : (atacator.aliat ? 1f : -1f);

            TextMeshPro numeAbil = null;
            if (!loveste)
            {
                if (m_Numere.Count == 0) m_Numere.Add(Text(k_Fond + 31));
                numeAbil = m_Numere[0];
                numeAbil.text = a.nume;
                numeAbil.color = new Color(1f, 0.86f, 0.45f);
                numeAbil.fontSize = 16f;
            }

            // two struck in the same column (the high line behind the low one): the one behind stands a little higher,
            // smaller, and is drawn under the other, as if further back
            var inSpate = new bool[arata.Count];
            for (int i = 0; i < arata.Count; i++)
                for (int j = 0; j < arata.Count; j++)
                    if (i != j && AsezareLupta.Loc(arata[i].tinta.loc).linie == 1 && AsezareLupta.Loc(arata[j].tinta.loc).linie == 0
                        && Mathf.Abs(bTinte[i].center.x - bTinte[j].center.x) < bTinte[i].size.x * 0.5f)
                        inSpate[i] = true;
            for (int i = 0; i < arata.Count; i++) m_Tinte[i].sortingOrder = k_Fond + 10 + (inSpate[i] ? 0 : 5) + i;

            float marime0 = m_Cam.orthographicSize;
            var nuanta = Nuanta();
            const float impact = 0.24f;
            for (float t = 0f; t < durata; t += Time.deltaTime)
            {
                float u = t / durata;
                float vizibil = Mathf.Clamp01(t / 0.12f) * Mathf.Clamp01((durata - t) / 0.28f);
                float mers = 1f - Mathf.Pow(1f - u, 3f);
                float creste = Mathf.Lerp(1f, marire, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.18f)));   // grows where he stands
                creste = Mathf.Lerp(creste, 1f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - (durata - 0.28f)) / 0.28f)));   // and back
                m_Cam.orthographicSize = marime0 * (1f - apropiere * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.2f)) * Mathf.Clamp01((durata - t) / 0.3f));
                float H = m_Cam.orthographicSize * 2f, W = H * m_Cam.aspect;

                m_Fond.transform.localScale = new Vector3(W * 1.1f, H * 1.1f, 1f);
                m_Fond.GetPropertyBlock(m_Bloc);
                m_Bloc.SetFloat(m_Intensitate, vizibil);
                m_Fond.SetPropertyBlock(m_Bloc);

                // the striker, lunging a little towards his target
                float avantAcum = avant * Mathf.Sin(Mathf.Clamp01(t / (impact * 1.6f)) * Mathf.PI * 0.5f);
                var lAt = Aseaza(m_Atacator, imAt, atacator.imagini, bAt, creste, sens * avantAcum, new Color(nuanta.r, nuanta.g, nuanta.b, vizibil));

                float dupa = t - impact;   // the effects start at the blow
                for (int i = 0; i < arata.Count; i++)
                {
                    var r = arata[i];
                    float tremur = r.ratat ? 0f : Mathf.Sin(t * 70f) * Mathf.Exp(-t * 9f) * 0.12f;
                    float inapoi = (r.ratat ? impingere * 1.5f : impingere) * Mathf.Clamp01(dupa / 0.3f);   // a miss: he leaps aside
                    var rosu = r.ratat || dupa < 0f ? Color.white : Color.Lerp(new Color(1f, 0.5f, 0.45f), Color.white, Mathf.Clamp01(dupa / 0.35f));
                    var lt = Aseaza(m_Tinte[i], r.tinta.imagini.lovit, r.tinta.imagini, bTinte[i], creste, sens * (inapoi + tremur),
                                    new Color(nuanta.r * rosu.r, nuanta.g * rosu.g, nuanta.b * rosu.b, vizibil), inSpate[i]);

                    // blood bursting from the upper body, towards the striker's side
                    var sa = m_Sange[i];
                    sa.enabled = !r.ratat && dupa > 0f && sa.sprite != null;
                    if (sa.enabled)
                    {
                        float s = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(dupa / 0.12f)) * (r.critic ? 1.25f : 1f);
                        float k = lt.inaltime * 0.55f / sa.sprite.bounds.size.y * s;
                        sa.transform.position = new Vector3(lt.centru.x - sens * lt.latime * 0.12f, lt.sus - lt.inaltime * 0.38f, 0f);
                        sa.transform.localScale = new Vector3(sens > 0f ? k : -k, k, 1f);
                        sa.transform.localRotation = Quaternion.Euler(0f, 0f, unghiSange + i * 40f);
                        sa.color = new Color(1f, 1f, 1f, vizibil * Mathf.Clamp01((durata - 0.35f - t) / 0.5f + 0.4f));
                    }

                    // the damage rising over his head, and "Crit!" over it
                    var n = m_Numere[i];
                    n.gameObject.SetActive(dupa > 0f);
                    if (dupa > 0f)
                    {
                        float pop = 1f + 0.5f * Mathf.Exp(-dupa * 12f);
                        n.transform.position = new Vector3(lt.centru.x, lt.sus + lt.inaltime * (0.04f + 0.08f * Mathf.Sqrt(Mathf.Clamp01(dupa))), 0f);
                        n.transform.localScale = Vector3.one * pop * lt.inaltime / 7f;
                        n.alpha = vizibil;
                    }
                    var cr = m_Crit[i];
                    cr.enabled = r.critic && dupa > 0f && cr.sprite != null;
                    if (cr.enabled)
                    {
                        float pop = 1f + 0.6f * Mathf.Exp(-dupa * 10f);
                        float k = lt.inaltime * 0.2f / cr.sprite.bounds.size.y * pop;
                        cr.transform.position = new Vector3(lt.centru.x, lt.sus + lt.inaltime * (0.24f + 0.08f * Mathf.Sqrt(Mathf.Clamp01(dupa))), 0f);
                        cr.transform.localScale = new Vector3(k, k, 1f);
                        cr.transform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                        cr.color = new Color(1f, 1f, 1f, vizibil);
                    }
                }

                // the weapon's trail, in its direction (asked by the author): a thrust leaves a straight streak along the
                // blade, shooting on beyond its tip; a cut, an arc swept from the tip towards the ones struck. Pale, like
                // steel, not blue: a plain iron sword (a magic weapon could have its own colour)
                m_Urma.enabled = cuUrma && dupa > -0.08f && dupa < 0.42f;
                if (m_Urma.enabled)
                {
                    float viata = Mathf.Clamp01((dupa + 0.08f) / 0.5f);
                    float stanga = lAt.centru.x - lAt.latime * 0.5f, susAt = lAt.sus;
                    float fx = sens > 0f ? a.varf.x : 1f - a.varf.x;   // the images face right; one facing left is mirrored
                    var varf = new Vector2(stanga + fx * lAt.latime, susAt - a.varf.y * lAt.inaltime);
                    float lama = Mathf.Max(0.3f, (a.varf.x - a.maner) * lAt.latime);
                    float alfa = Mathf.Clamp01(viata * 5f) * Mathf.Clamp01(1f - viata) * vizibil;
                    if (a.urma == TipUrma.Impunsatura)
                    {
                        float lung = lama * 2.1f, gros = lAt.inaltime * 0.06f;
                        float inainte = lama * 0.6f * Mathf.Sqrt(viata);          // the streak shoots on with the blow
                        float capat = varf.x + sens * (lama * 0.45f + inainte);   // its front end, ahead of the tip
                        m_Urma.transform.position = new Vector3(capat - sens * lung * 0.5f, varf.y, 0f);
                        m_Urma.transform.localScale = new Vector3(sens * lung / m_Urma.sprite.bounds.size.x, gros / m_Urma.sprite.bounds.size.y, 1f);
                        m_Urma.transform.localRotation = Quaternion.identity;
                        m_Urma.color = new Color(0.95f, 0.94f, 0.9f, 0.9f * alfa);
                    }
                    else
                    {
                        float spre = arata.Count > 0 ? Mathf.Abs(bTinte[0].center.x - varf.x) : lAt.latime;
                        float lat = Mathf.Max(lAt.latime * 0.8f, spre * 1.05f), inalt = lAt.inaltime * 0.3f;
                        m_Urma.transform.position = new Vector3(varf.x + sens * lat * 0.45f, varf.y - inalt * 0.15f, 0f);
                        m_Urma.transform.localScale = new Vector3(sens * lat / m_Urma.sprite.bounds.size.x * (0.9f + 0.15f * viata), inalt / m_Urma.sprite.bounds.size.y, 1f);
                        m_Urma.transform.localRotation = Quaternion.Euler(0f, 0f, -sens * 6f);
                        m_Urma.color = new Color(0.95f, 0.94f, 0.9f, 0.85f * alfa);
                    }
                }

                if (numeAbil != null)
                {
                    numeAbil.gameObject.SetActive(t > impact);
                    numeAbil.transform.position = new Vector3(lAt.centru.x, lAt.sus + lAt.inaltime * 0.08f, 0f);
                    numeAbil.transform.localScale = Vector3.one * lAt.inaltime / 7f;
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

        /// <summary>
        /// Puts a fighter's strike image where he stands across the screen, <paramref name="scara"/> times as big as he is
        /// there. With the interface's panel shown it stands on the panel, its lower part behind it (<see cref="subPanou"/>);
        /// without it, his feet stay put. An image cut at the bottom covers his sheet's <see cref="ImaginiLovitura.parte"/> of him from the head down; one cut at a
        /// side keeps its whole side on his matching edge (the wolf's head, Vale's sword). The images already face the
        /// foe (Vale's to the right, the wolves' to the left). Its cut edges fade. Moved by <paramref name="dx"/>.
        /// </summary>
        Loc Aseaza(SpriteRenderer sr, ImaginiLovitura.Imagine im, ImaginiLovitura fisa, Bounds b, float scara, float dx, Color culoare, bool inSpate = false)
        {
            if (inSpate) scara *= 0.92f;
            float hFig = b.size.y * scara, wFig = b.size.x * scara;
            float h = im.taiatJos ? hFig * (fisa != null ? fisa.parte : 0.78f) : hFig;
            var sb = sr.sprite.bounds;
            float k = h / sb.size.y, w = sb.size.x * k;
            float sus = b.min.y + hFig;
            float px = susPanou != null ? susPanou() : -1f;
            bool pepanou = px >= 0f;   // below 0: no panel shown
            if (pepanou)
            {
                // standing on the panel, its lower part behind it; the one behind a little higher
                float marginePanou = m_Cam.ScreenToWorldPoint(new Vector3(0f, px, 0f)).y;
                sus = marginePanou - h * subPanou + h + (inSpate ? h * 0.2f : 0f);
            }
            float x;
            if (im.taiatDreapta && !im.taiatStanga) x = b.center.x - wFig * 0.5f + w * 0.5f;        // its left side on his left edge
            else if (im.taiatStanga && !im.taiatDreapta) x = b.center.x + wFig * 0.5f - w * 0.5f;   // its right side on his right edge
            else x = b.center.x;
            x += dx;
            float y = sus - h * 0.5f;
            sr.transform.position = new Vector3(x - sb.center.x * k, y - sb.center.y * k, 0f);
            sr.transform.localScale = new Vector3(k, k, 1f);
            sr.GetPropertyBlock(m_Bloc);
            m_Bloc.SetColor(m_Culoare, culoare);
            m_Bloc.SetVector(m_Margini, new Vector4(im.taiatJos ? (pepanou && !inSpate ? subPanou * 0.85f : 0.24f) : 0f, im.taiatSus ? 0.15f : 0f, im.taiatStanga ? 0.2f : 0f, im.taiatDreapta ? 0.22f : 0f));
            sr.SetPropertyBlock(m_Bloc);
            sr.color = culoare;   // for the plain material, without the fading
            return new Loc { centru = new Vector2(x, y), latime = w, inaltime = h, sus = sus };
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
