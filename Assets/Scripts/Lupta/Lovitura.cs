using System.Collections;
using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The strike, as in DD (asked by the author, 13 December 2026): the one who strikes and the ones struck, each shown
    /// by his strike image (the pose of the blow, or of being hit), rush from where they stand to the middle of the
    /// screen, growing as they come; there they meet, standing on the bottom panel with their lower part behind it,
    /// while the rest of the fight goes behind, blurred, greyer and darkened (shader FangsHonor/EstompareFundal); then
    /// they draw back to their places, shrinking to their size on the field, and the fighters are seen there again.
    /// Over them: the weapon's trail in its direction, blood, the damage and "Crit!", or "Ratat" for a miss; an ability
    /// on allies shows its user and its name. The striker lunges a little towards his target; the ones struck jolt,
    /// flash red and are pushed back. The edges at which an older image is cut off fade out (shader
    /// FangsHonor/ImagineEstompata). The images are not lit by the scene's lights but tinted by the general light, so
    /// they are darker at night. The bottom panel stays, darkened (by the interface).
    /// </summary>
    public class Lovitura : MonoBehaviour
    {
        [Tooltip("Cât durează toată lovitura, în secunde.")]
        public float durata = 1.9f;

        [Tooltip("Cât le ia să vină din locurile lor în mijloc, în secunde.")]
        public float venire = 0.22f;

        [Tooltip("Cât le ia să se retragă la locurile lor, în secunde.")]
        public float retragere = 0.45f;

        [Tooltip("Unde stau în mijloc, din lățimea ecranului: cel care lovește (dinspre partea lui) și primul lovit.")]
        public float locAtacator = 0.36f, locTinta = 0.62f;

        [Tooltip("Cât de departe unul de altul stau ceilalți loviți, din lățimea ecranului.")]
        public float pasTinte = 0.15f;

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
        Sprite m_Dara, m_Arc, m_ArcSus;
        const float k_RazaArc = 0.46f, k_CapatArc = -45f;   // the arc from above: its radius (of its width) and where it ends (degrees)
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
            m_ArcSus = ArcSus();
        }

        /// <summary>A renderer on the strike's layer: on the camera (the blur over the whole screen) or in the world.</summary>
        SpriteRenderer Nou(string nume, int ordine, Material mat, bool peCamera)
        {
            var go = new GameObject(nume) { layer = Camere.ZonaPortret.StratEcran };   // not in the faces' background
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
            var go = new GameObject("Lovitura: numar") { layer = Camere.ZonaPortret.StratEcran };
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

            // the ones struck, each at his place (dodging, on a miss, if he has that image); for an ability on a comrade,
            // the comrade standing beside the user (Garda: the one he guards); the fighters on the field are hidden meanwhile
            var arata = new List<LuptaPeRunde.Rezultat>();
            var imTinte = new List<ImaginiLovitura.Imagine>();
            foreach (var r in rez)
            {
                if (r.tinta == null || r.tinta.imagini == null) continue;
                var im = !loveste ? (r.tinta != atacator ? r.tinta.imagini.stat : null)
                       : r.ratat && r.tinta.imagini.ferit != null && r.tinta.imagini.ferit.sprite != null ? r.tinta.imagini.ferit
                       : r.tinta.imagini.lovit;
                if (im == null || im.sprite == null) continue;
                arata.Add(r);
                imTinte.Add(im);
            }
            bool aparati = !loveste && arata.Count > 0;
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
                m_Tinte[i].sprite = imTinte[i].sprite;
                m_Tinte[i].sortingOrder = k_Fond + 10 + i;
                m_Tinte[i].enabled = true;
                m_Sange[i].sprite = tema != null ? tema.sange : null;
                m_Crit[i].sprite = tema != null ? tema.crit : null;
                var n = m_Numere[i];
                n.text = arata[i].ratat ? "Ratat" : arata[i].dauna.ToString();
                n.color = arata[i].ratat ? new Color(0.92f, 0.9f, 0.84f) : arata[i].critic ? new Color(1f, 0.62f, 0.14f) : new Color(0.96f, 0.22f, 0.12f);
                n.fontSize = arata[i].ratat ? 11f : arata[i].critic ? 22f : 19f;
            }
            float unghiSange = Random.Range(-25f, 25f);
            bool cuUrma = loveste && a.urma != TipUrma.Niciuna;
            if (cuUrma) m_Urma.sprite = a.urma == TipUrma.Taietura ? (a.manerY >= 0f ? m_ArcSus : m_Arc) : m_Dara;
            // towards the ones struck (or the enemy's side)
            float sens = loveste && arata.Count > 0 ? Mathf.Sign(bTinte[0].center.x - bAt.center.x) : (atacator.aliat ? 1f : -1f);

            TextMeshPro numeAbil = null;
            if (!loveste)
            {
                if (m_Numere.Count == 0) m_Numere.Add(Text(k_Fond + 31));
                numeAbil = m_Numere[0];
                numeAbil.text = a.nume;
                numeAbil.color = new Color(1f, 0.86f, 0.45f);
                numeAbil.fontSize = 16f;
            }

            // where each stands in the middle, as a part of the screen's width: the striker on his own side, the ones
            // struck on the other, the first nearest the middle (the side of the screen follows the side of the fight)
            float fAt = sens > 0f ? locAtacator : 1f - locAtacator;
            var fTinte = new float[arata.Count];
            for (int i = 0; i < arata.Count; i++)
            {
                float f = aparati ? locAtacator - 0.13f - i * 0.1f : locTinta + i * pasTinte;   // a guarded comrade: behind the user
                fTinte[i] = sens > 0f ? f : 1f - f;
                m_Tinte[i].sortingOrder = k_Fond + 10 + (arata.Count - i);   // the one nearest the middle over the others
            }

            float marime0 = m_Cam.orthographicSize;
            var nuanta = Nuanta();
            float impact = venire * 0.5f;   // the blow lands as they meet: by then they are nearly in the middle (eased in), the blade already at the target
            bool vazuti = false;
            for (float t = 0f; t < durata; t += Time.deltaTime)
            {
                // how far they are from their places towards the middle: they rush in, stay, and draw back
                float intra = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / venire), 3f);
                float iese = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - (durata - retragere)) / retragere));
                float w = intra * (1f - iese);
                float vizibil = Mathf.Clamp01(t / 0.05f) * Mathf.Clamp01((durata - t) / 0.1f);
                float efecte = vizibil * Mathf.Clamp01(1f - iese * 2.5f);   // blood and numbers go as they draw back
                if (!vazuti && t > durata - 0.12f)
                {
                    // back at their places: the fighters show again under the images, which fade out over them
                    foreach (var r in ascunse) if (r != null) r.enabled = true;
                    vazuti = true;
                }
                m_Cam.orthographicSize = marime0 * (1f - apropiere * w);
                float H = m_Cam.orthographicSize * 2f, W = H * m_Cam.aspect;

                m_Fond.transform.localScale = new Vector3(W * 1.1f, H * 1.1f, 1f);
                m_Fond.GetPropertyBlock(m_Bloc);
                m_Bloc.SetFloat(m_Intensitate, w);
                m_Fond.SetPropertyBlock(m_Bloc);

                // the striker, lunging a little towards his target
                float avantAcum = avant * Mathf.Sin(Mathf.Clamp01((t - venire * 0.5f) / (impact * 1.6f)) * Mathf.PI * 0.5f) * w;
                var lAt = Aseaza(m_Atacator, imAt, atacator.imagini, bAt, w, LaEcran(fAt), sens * avantAcum, new Color(nuanta.r, nuanta.g, nuanta.b, vizibil));

                float dupa = t - impact;   // the effects start at the blow
                for (int i = 0; i < arata.Count; i++)
                {
                    var r = arata[i];
                    if (aparati)
                    {
                        // the comrade he guards, standing behind him, untouched
                        Aseaza(m_Tinte[i], imTinte[i], r.tinta.imagini, bTinte[i], w, LaEcran(fTinte[i]), 0f, new Color(nuanta.r, nuanta.g, nuanta.b, vizibil));
                        m_Sange[i].enabled = m_Crit[i].enabled = false;
                        continue;
                    }
                    float tremur = r.ratat || dupa < 0f ? 0f : Mathf.Sin(dupa * 70f) * Mathf.Exp(-dupa * 9f) * 0.12f;
                    float inapoi = (r.ratat ? impingere * 1.5f : impingere) * Mathf.Clamp01(dupa / 0.3f) * w;   // a miss: he leaps aside
                    var rosu = r.ratat || dupa < 0f ? Color.white : Color.Lerp(new Color(1f, 0.5f, 0.45f), Color.white, Mathf.Clamp01(dupa / 0.35f));
                    var lt = Aseaza(m_Tinte[i], imTinte[i], r.tinta.imagini, bTinte[i], w, LaEcran(fTinte[i]), sens * (inapoi + tremur),
                                    new Color(nuanta.r * rosu.r, nuanta.g * rosu.g, nuanta.b * rosu.b, vizibil));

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
                        sa.color = new Color(1f, 1f, 1f, efecte);
                    }

                    // the damage rising over his head, and "Crit!" over it
                    var n = m_Numere[i];
                    n.gameObject.SetActive(dupa > 0f);
                    if (dupa > 0f)
                    {
                        float pop = 1f + 0.5f * Mathf.Exp(-dupa * 12f);
                        n.transform.position = new Vector3(lt.centru.x, lt.sus + lt.inaltime * (0.04f + 0.08f * Mathf.Sqrt(Mathf.Clamp01(dupa))), 0f);
                        n.transform.localScale = Vector3.one * pop * lt.inaltime / 7f;
                        n.alpha = efecte;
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
                        cr.color = new Color(1f, 1f, 1f, efecte);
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
                    float alfa = Mathf.Clamp01(viata * 5f) * Mathf.Clamp01(1f - viata) * efecte;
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
                    else if (a.manerY >= 0f)
                    {
                        // a cut from above (asked by the author): the arc starts high over the guard and comes down in
                        // front, along the blow, to the blade's tip
                        float gx = sens > 0f ? a.maner : 1f - a.maner;
                        var garda = new Vector2(stanga + gx * lAt.latime, susAt - a.manerY * lAt.inaltime);
                        var d = varf - garda;
                        float raza = d.magnitude * 1.08f, unghi = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                        float k = raza / (k_RazaArc * m_ArcSus.bounds.size.x) * (0.92f + 0.1f * viata);
                        m_Urma.transform.position = new Vector3(garda.x, garda.y, 0f);
                        m_Urma.transform.localScale = new Vector3(sens > 0f ? k : -k, k, 1f);
                        m_Urma.transform.localRotation = Quaternion.Euler(0f, 0f, sens > 0f ? unghi - k_CapatArc : unghi - (180f - k_CapatArc));
                        m_Urma.color = new Color(0.95f, 0.94f, 0.9f, 0.85f * alfa);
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
                    numeAbil.alpha = efecte;
                }
                yield return null;
            }
            m_Cam.orthographicSize = marime0;
            m_Fond.enabled = m_Atacator.enabled = m_Urma.enabled = false;
            foreach (var x in m_Tinte) x.enabled = false;
            foreach (var x in m_Sange) x.enabled = false;
            foreach (var x in m_Crit) x.enabled = false;
            foreach (var x in m_Numere) x.gameObject.SetActive(false);
            if (!vazuti) foreach (var r in ascunse) if (r != null) r.enabled = true;
            Ruleaza = false;
        }

        /// <summary>A part of the screen's width (0 left, 1 right) as a world x, where the camera is now.</summary>
        float LaEcran(float parte) => m_Cam.ScreenToWorldPoint(new Vector3(parte * m_Cam.pixelWidth, 0f, 0f)).x;

        /// <summary>
        /// Puts a fighter's strike image between his place on the field (<paramref name="w"/> = 0: as big as he is there,
        /// his feet where they are) and his place in the middle (<paramref name="w"/> = 1: at <paramref name="xScena"/>,
        /// <see cref="marire"/> times as big, standing on the bottom panel with its lower part behind it; without the
        /// panel, on his feet). The image is his sheet's <see cref="ImaginiLovitura.parte"/> of his height. An older image
        /// cut at the bottom covers him from the head down and fades at the cut; one cut at a side keeps its whole side on
        /// his matching edge. The images already face the foe (Vale's to the right, the wolves' to the left). Moved by
        /// <paramref name="dx"/>.
        /// </summary>
        Loc Aseaza(SpriteRenderer sr, ImaginiLovitura.Imagine im, ImaginiLovitura fisa, Bounds b, float w, float xScena, float dx, Color culoare)
        {
            float scara = Mathf.Lerp(1f, marire, w);
            float hFig = b.size.y * scara, wFig = b.size.x * scara;
            float h = hFig * (im.parte > 0f ? im.parte : fisa != null ? fisa.parte : 1f);   // a whole image: its own size
            var sb = sr.sprite.bounds;
            float k = h / sb.size.y, latime = sb.size.x * k;

            // on the field: an image cut at the bottom from his head down, a whole one on his feet
            float susLoc = im.taiatJos ? b.min.y + hFig : b.min.y + h;
            float xLoc;
            if (im.taiatDreapta && !im.taiatStanga) xLoc = b.center.x - wFig * 0.5f + latime * 0.5f;        // its left side on his left edge
            else if (im.taiatStanga && !im.taiatDreapta) xLoc = b.center.x + wFig * 0.5f - latime * 0.5f;   // its right side on his right edge
            else xLoc = b.center.x;

            // in the middle: on the panel, its lower part behind it
            float px = susPanou != null ? susPanou() : -1f;
            bool pepanou = px >= 0f;   // below 0: no panel shown
            float susScena = pepanou ? m_Cam.ScreenToWorldPoint(new Vector3(0f, px, 0f)).y - h * subPanou + h : susLoc;

            float x = Mathf.Lerp(xLoc, xScena, w) + dx;
            float sus = Mathf.Lerp(susLoc, susScena, w);
            float y = sus - h * 0.5f;
            sr.transform.position = new Vector3(x - sb.center.x * k, y - sb.center.y * k, 0f);
            sr.transform.localScale = new Vector3(k, k, 1f);
            sr.GetPropertyBlock(m_Bloc);
            m_Bloc.SetColor(m_Culoare, culoare);
            float jos = im.taiatJos ? Mathf.Lerp(0.24f, pepanou ? subPanou * 0.85f : 0.24f, w) : 0f;
            m_Bloc.SetVector(m_Margini, new Vector4(jos, im.taiatSus ? 0.15f : 0f, im.taiatStanga ? 0.2f : 0f, im.taiatDreapta ? 0.22f : 0f));
            sr.SetPropertyBlock(m_Bloc);
            sr.color = culoare;   // for the plain material, without the fading
            return new Loc { centru = new Vector2(x, y), latime = latime, inaltime = h, sus = sus };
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
        /// <summary>A cut's arc from above (256×256), drawn in code, white, round its centre: it starts thin and faint over
        /// the top, a little behind, sweeps forward and comes down to <see cref="k_CapatArc"/> degrees, bright and broad near
        /// its end, where the blade's tip is.</summary>
        static Sprite ArcSus()
        {
            const int w = 256;
            const float start = 125f;
            var tex = new Texture2D(w, w, TextureFormat.RGBA32, true) { name = "ArcSus", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            var px = new Color32[w * w];
            for (int y = 0; y < w; y++)
                for (int x = 0; x < w; x++)
                {
                    var d = new Vector2((x + 0.5f) / w - 0.5f, (y + 0.5f) / w - 0.5f);
                    float r = d.magnitude, ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                    float t = (start - ang) / (start - k_CapatArc);   // 0 where it starts, 1 at its end
                    float a = 0f;
                    if (t > 0f && t < 1f)
                    {
                        float gros = 0.008f + 0.05f * Mathf.Pow(t, 1.3f);
                        float miez = Mathf.Clamp01(1f - Mathf.Abs(r - k_RazaArc) / gros);
                        float halo = 0.3f * Mathf.Clamp01(1f - Mathf.Abs(r - k_RazaArc + gros * 0.6f) / (gros * 2.2f));
                        a = Mathf.Clamp01(miez + halo) * Mathf.Pow(t, 0.9f) * Mathf.Clamp01((1f - t) / 0.05f);
                    }
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(true);
            return Sprite.Create(tex, new Rect(0, 0, w, w), new Vector2(0.5f, 0.5f), 100f);
        }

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
