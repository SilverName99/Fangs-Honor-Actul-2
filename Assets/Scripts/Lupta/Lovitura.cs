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
    /// they are darker at night. The bottom panel stays, darkened (by the interface). The powers' moving light (Elian's,
    /// Roderick's cry) and a shield of light breaking are drawn over them by <see cref="LuminaInLovitura"/>; a power on
    /// the foes without damage (Lumina orbitoare) shows them struck, with its effect in place of the number; a healing or
    /// a shield shows the comrade in front of the user, with the health given back.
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
        /// <summary>The blood as in DD (asked by the author, 17 December 2026): a big dark splash behind each one struck,
        /// thrown away from the striker, and a few drops flying off him.</summary>
        readonly List<SpriteRenderer> m_SangeSpate = new List<SpriteRenderer>(), m_SangeMic = new List<SpriteRenderer>(), m_SangeEcran = new List<SpriteRenderer>();

        /// <summary>For each one struck, chosen at random as the strike starts: which splatters, how turned and mirrored,
        /// and where the one on the screen falls (as in DD: blood thrown about by the blow, asked by the author).</summary>
        struct Pete { public int piept, spate, mic, ecran; public float unghi, ex, ey; public bool oglinda; }
        readonly List<Pete> m_Pete = new List<Pete>();

        /// <summary>The generated splatters (Tools/img/pete_sange.py): big, medium and small sprays, by their numbers.</summary>
        static readonly int[] k_PeteMari = { 0, 1, 6, 7 }, k_PeteMedii = { 2, 3, 8, 9 }, k_PeteMici = { 4, 5, 10, 11 };

        /// <summary>Everyone in the strike 15% bigger than before (asked by the author, 17 December 2026).</summary>
        const float k_MaiMari = 1.15f;
        readonly List<TextMeshPro> m_Numere = new List<TextMeshPro>();
        readonly List<Loc> m_LocTinte = new List<Loc>();
        LuminaInLovitura m_Lumina;
        TextMeshPro m_NumarSine, m_NumeAbil, m_NumarAt, m_TextRip;
        SpriteRenderer m_SangeAt, m_CritAt, m_UrmaRip;   // the striker struck by the answer (Riposta), and the answer's trail
        Loc m_UltimLoc;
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
            m_Dara = Forme.Una("Dara", Dara);
            m_Arc = Forme.Una("Arc", Arc);
            m_ArcSus = Forme.Una("ArcSus", () => ArcSus());
            m_Lumina = new LuminaInLovitura((ordine, mat) => Nou("Lovitura: lumina", ordine, mat, false));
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
        public struct Loc
        {
            public Vector2 centru;
            public float latime, inaltime, sus;
            /// <summary>His chest, where the rays and glows land (measured in his picture, see <see cref="ImaginiLovitura.Imagine.piept"/>).</summary>
            public Vector2 piept;
            /// <summary>The ground under him that can be seen: his feet, or the bottom panel's top if they are behind it.</summary>
            public float sol;
        }

        /// <summary>Shows an ability used in the fight, with what it did to each one it reached; ends when it is over. With
        /// <paramref name="rip"/>, the one struck answers in the same strike (Roderick's Riposta, asked by the author): they
        /// do not draw back first; he turns his blow on the striker, who shows struck in his turn. <paramref name="cuvant"/>: a
        /// word over the user, in place of the ability's name (which a blow does not show).</summary>
        public IEnumerator Joaca(InLupta atacator, Abilitate a, List<LuptaPeRunde.Rezultat> rez, LuptaPeRunde.Raspuns rip = null, string cuvant = null)
        {
            if (Ruleaza || m_Cam == null || atacator == null || a == null) yield break;
            var imAt = a.imagine != null && a.imagine.sprite != null ? a.imagine : atacator.imagini != null ? atacator.imagini.lovitura : null;
            if (imAt == null || imAt.sprite == null) yield break;
            Ruleaza = true;
            bool loveste = a.Loveste;

            // the ones struck, each at his place (dodging, on a miss, if he has that image); for an ability on a comrade,
            // the comrade standing beside the user (Garda: the one he guards); the fighters on the field are hidden meanwhile
            bool peInamici = a.PeInamici;   // a blow, or a power on the foes: they show struck (or dodging)
            bool inFata = !peInamici && (a.vizual == EfectVizual.Vindecarea || a.vizual == EfectVizual.Scut || a.vizual == EfectVizual.Fierar);   // the comrade in front of the user
            var arata = new List<LuptaPeRunde.Rezultat>();
            var imTinte = new List<ImaginiLovitura.Imagine>();
            bool peSine = false;
            foreach (var r in rez)
            {
                if (r.tinta == null || r.tinta.imagini == null) continue;
                var ims = r.tinta.imagini;
                if (r.tinta == atacator) peSine = true;
                ImaginiLovitura.Imagine im;
                if (!peInamici)
                    im = r.tinta == atacator ? null
                       : r.tinta.Cazut && ims.cazut != null && ims.cazut.sprite != null ? new ImaginiLovitura.Imagine { sprite = ims.cazut.sprite, parte = 1f }   // lying, as on the field
                       : ims.stat;
                else if (r.oprit) im = ims.stat != null && ims.stat.sprite != null ? ims.stat : ims.lovit;   // behind his shield
                else im = r.ratat && ims.ferit != null && ims.ferit.sprite != null ? ims.ferit : ims.lovit;
                if (im == null || im.sprite == null) continue;
                arata.Add(r);
                imTinte.Add(im);
            }
            // the one guarded, who answers a blow his guard took (asked by the author): he stands behind his guard, untouched,
            // then steps out in front of him and strikes
            int iPazitor = -1;
            if (rip != null && rip.pazitor != null && !arata.Exists(x => x.tinta == rip.cine) && rip.cine.imagini != null
                && rip.cine.imagini.stat != null && rip.cine.imagini.stat.sprite != null)
            {
                iPazitor = arata.FindIndex(x => x.tinta == rip.pazitor);
                if (iPazitor >= 0)
                {
                    arata.Add(new LuptaPeRunde.Rezultat { tinta = rip.cine, doarArata = true });
                    imTinte.Add(rip.cine.imagini.stat);
                }
            }
            bool aparati = !peInamici && arata.Count > 0 && !inFata;
            while (m_Tinte.Count < arata.Count)
            {
                m_Tinte.Add(Nou("Lovitura: cel lovit", k_Fond + 10, imagine != null ? imagine : neluminat, false));
                m_Sange.Add(Nou("Lovitura: sange", k_Fond + 30, neluminat, false));
                m_SangeSpate.Add(Nou("Lovitura: sange (in spate)", k_Fond + 5, neluminat, false));   // over the blurred fight, behind the images
                m_SangeMic.Add(Nou("Lovitura: stropi", k_Fond + 29, neluminat, false));
                m_SangeEcran.Add(Nou("Lovitura: sange (pe ecran)", k_Fond + 4, neluminat, false));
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
                m_Sange[i].sprite = m_SangeSpate[i].sprite = m_SangeMic[i].sprite = m_SangeEcran[i].sprite = tema != null ? tema.sange : null;
                var pete = EfecteLumina.Toate != null ? EfecteLumina.Toate.pete : null;
                var pt = new Pete
                {
                    piept = Alege(Random.value < 0.5f ? k_PeteMari : k_PeteMedii), spate = Alege(k_PeteMari), mic = Alege(k_PeteMici),
                    ecran = Alege(k_PeteMari), unghi = Random.Range(-30f, 30f), oglinda = Random.value < 0.5f,
                    ex = Random.Range(-0.4f, 1.1f), ey = Random.Range(0.05f, 0.75f),
                };
                if (pete != null && pete.Length >= 12)
                {
                    m_Sange[i].sprite = pete[pt.piept];
                    m_SangeSpate[i].sprite = pete[pt.spate];
                    m_SangeMic[i].sprite = pete[pt.mic];
                    m_SangeEcran[i].sprite = pete[pt.ecran];
                }
                if (m_Pete.Count <= i) m_Pete.Add(pt); else m_Pete[i] = pt;
                m_Crit[i].sprite = tema != null ? tema.crit : null;
                var n = m_Numere[i];
                var ri = arata[i];
                bool nuPrinde = !loveste && ri.prinderea != Prinderea.Prinde;   // it reached him, but what it leaves does not catch (Dezmeticire)
                n.text = ri.doarArata ? "" : ri.prinGol ? "Prin gol" : ri.ratat ? "Ratat" : ri.oprit ? "Oprit" : ri.vindecat > 0 ? $"+{ri.vindecat}" : a.RefaceArmura ? (ri.armura > 0 ? $"+{ri.armura}" : "Întreagă")
                       : nuPrinde ? "Nu prinde" : !loveste ? (a.toateDeodata && i > 0 ? "" : a.efect == Efect.Orbit ? "Orbire" : a.efect == Efect.Ingrozit ? "Groază" : a.efect == Efect.Vanat ? "Semnul vânătoarei" : "") : ri.dauna.ToString();   // on all at once: the word once
                n.color = ri.ratat || nuPrinde ? new Color(0.92f, 0.9f, 0.84f) : ri.oprit ? new Color(1f, 0.86f, 0.45f) : ri.vindecat > 0 ? new Color(0.55f, 0.95f, 0.45f)
                        : a.RefaceArmura ? LuptaPeRunde.CuloareArmura
                        : !loveste ? new Color(1f, 0.96f, 0.78f) : ri.critic ? new Color(1f, 0.62f, 0.14f) : new Color(0.96f, 0.22f, 0.12f);
                n.fontSize = ri.ratat || nuPrinde ? 11f : ri.oprit ? 14f : ri.vindecat > 0 ? 19f : a.RefaceArmura ? (ri.armura > 0 ? 19f : 13f) : !loveste ? 13f : ri.critic ? 22f : 19f;
            }
            bool cuLumina = m_Lumina.Incepe(a, atacator.aliat ? 1f : -1f, arata, peSine);
            // on himself: the health or armour given back over his own head (Zidul: the armour it adds)
            var sine = rez.Find(x => x.tinta == atacator && (x.vindecat > 0 || a.RefaceArmura || a.efect == Efect.Zid));
            if (sine.tinta != null)
            {
                if (m_NumarSine == null) m_NumarSine = Text(k_Fond + 31);
                bool armura = a.RefaceArmura || a.efect == Efect.Zid;
                m_NumarSine.text = sine.vindecat > 0 ? $"+{sine.vindecat}" : a.RefaceArmura ? TextArmura(sine.armura) : $"+{a.efectTarie} armură";
                m_NumarSine.color = armura ? LuptaPeRunde.CuloareArmura : new Color(0.55f, 0.95f, 0.45f);
                m_NumarSine.fontSize = armura ? 15f : 19f;
            }
            // the answer (Riposta): who of the ones shown answers, his image striking, and the striker's image struck
            int iRip = rip != null ? arata.FindIndex(x => x.tinta == rip.cine) : -1;
            ImaginiLovitura.Imagine imRip = null, imAtLovit = null;
            if (iRip >= 0)
            {
                imRip = rip.cu.imagine != null && rip.cu.imagine.sprite != null ? rip.cu.imagine : rip.cine.imagini.lovitura;
                var ia = atacator.imagini;
                imAtLovit = ia == null ? null
                          : rip.rez.ratat && ia.ferit != null && ia.ferit.sprite != null ? ia.ferit
                          : rip.rez.oprit && ia.stat != null && ia.stat.sprite != null ? ia.stat : ia.lovit;
                if (imRip == null || imRip.sprite == null || imAtLovit == null || imAtLovit.sprite == null) iRip = -1;
            }
            const float tRip = 0.85f;                                // when he answers: the blow has been read by then
            // the glaive and the roar reach the foes one after the other: each answers in turn, and the glaive flies back
            float pasTinta = a.vizual == EfectVizual.Glaive ? LuminaInLovitura.k_PasGlaive : a.vizual == EfectVizual.Raget ? LuminaInLovitura.k_PasRaget : 0f;
            // Finn's knives fly a moment before they strike, so they are seen spinning: the ones struck answer as they land
            float zbor = a.vizual == EfectVizual.Cutit ? LuminaInLovitura.k_ZborCutitDrept : a.vizual == EfectVizual.CutitOtravit ? LuminaInLovitura.k_ZborCutit : 0f;
            float durataTot = durata + (iRip >= 0 ? 0.95f : 0f)      // they stay in the middle a little longer
                            + Mathf.Max(0, arata.Count - 1) * pasTinta + (a.vizual == EfectVizual.Glaive ? LuminaInLovitura.k_IntoarcereGlaive : 0f) + zbor;
            if (iRip >= 0)
            {
                if (m_SangeAt == null)
                {
                    m_SangeAt = Nou("Lovitura: sange (raspuns)", k_Fond + 30, neluminat, false);
                    m_CritAt = Nou("Lovitura: crit (raspuns)", k_Fond + 32, neluminat, false);
                    m_UrmaRip = Nou("Lovitura: urma armei (raspuns)", k_Fond + 25, neluminat, false);
                    m_NumarAt = Text(k_Fond + 31);
                    m_TextRip = Text(k_Fond + 31);
                }
                var peteAt = EfecteLumina.Toate != null ? EfecteLumina.Toate.pete : null;
                m_SangeAt.sprite = peteAt != null && peteAt.Length >= 12 ? peteAt[Alege(k_PeteMedii)] : tema != null ? tema.sange : null;
                m_CritAt.sprite = tema != null ? tema.crit : null;
                var rr = rip.rez;
                m_NumarAt.text = rr.ratat ? "Ratat" : rr.oprit ? "Oprit" : rr.dauna.ToString();
                m_NumarAt.color = rr.ratat ? new Color(0.92f, 0.9f, 0.84f) : rr.oprit ? new Color(1f, 0.86f, 0.45f) : rr.critic ? new Color(1f, 0.62f, 0.14f) : new Color(0.96f, 0.22f, 0.12f);
                m_NumarAt.fontSize = rr.ratat ? 11f : rr.oprit ? 14f : rr.critic ? 22f : 19f;
                m_TextRip.text = rip.cuvant ?? "Ripostă";
                m_TextRip.color = new Color(1f, 0.86f, 0.45f);
                m_TextRip.fontSize = 14f;
                m_UrmaRip.sprite = rip.cu.urma == TipUrma.Niciuna ? null : SpriteUrma(rip.cu);
            }
            float unghiSange = Random.Range(-25f, 25f);
            bool cuUrma = loveste && a.urma != TipUrma.Niciuna;
            if (cuUrma) m_Urma.sprite = SpriteUrma(a);
            // towards the ones struck (or the enemy's side)
            float sens = peInamici && arata.Count > 0 ? Mathf.Sign(bTinte[0].center.x - bAt.center.x) : (atacator.aliat ? 1f : -1f);

            TextMeshPro numeAbil = null;
            if (!peInamici || cuvant != null)
            {
                if (m_NumeAbil == null) m_NumeAbil = Text(k_Fond + 31);   // its own text: the comrades' numbers are apart
                numeAbil = m_NumeAbil;
                numeAbil.text = cuvant ?? a.nume;
                numeAbil.color = new Color(1f, 0.86f, 0.45f);
                numeAbil.fontSize = 16f;
            }

            // where each stands in the middle, as a part of the screen's width: the striker on his own side, the ones
            // struck on the other, the first nearest the middle (the side of the screen follows the side of the fight).
            // As in DD (asked by the author, 17 December 2026): a blow from afar (a throw, a ray) keeps the striker well
            // away from them; a blow from close by brings him right up to the one he strikes, his weapon nearly touching him
            bool deDeparte = peInamici && a.deDeparte && arata.Count > 0;
            bool deAproape = peInamici && !a.deDeparte && arata.Count > 0;
            // a little further apart than at first (asked by the author, 17 December 2026)
            float locAt = deDeparte ? 0.22f : locAtacator - 0.02f, locT = deDeparte ? 0.7f : deAproape ? 0.62f : locTinta + 0.02f;
            float fAt = sens > 0f ? locAt : 1f - locAt;
            float latAt = LatimeFinala(imAt, atacator.imagini, bAt);
            float latT0 = arata.Count > 0 ? LatimeFinala(imTinte[0], arata[0].tinta.imagini, bTinte[0]) : 0f;
            // how far before his middle his weapon reaches (its tip in the image, or most of his width)
            float atinge = Mathf.Max(((a.urma != TipUrma.Niciuna ? a.varf.x : 0.85f) - 0.5f) * latAt, latAt * 0.25f);
            var fTinte = new float[arata.Count];
            float XAtacator()
            {
                if (!deAproape) return LaEcran(fAt);
                // his weapon just before the front of the one struck (a little apart, asked by the author)
                return LaEcran(fTinte[0]) - sens * (latT0 * 0.48f + atinge + 0.25f);
            }
            for (int i = 0; i < arata.Count; i++)
            {
                // three foes or more (the glaive, the roar) come closer together, so the last stays on the screen
                float start = arata.Count >= 3 ? locT - 0.03f : locT;
                float pas = arata.Count >= 3 ? Mathf.Min(pasTinte, (0.82f - start) / (arata.Count - 1)) : pasTinte;
                float f = aparati ? locAtacator - 0.13f - i * 0.1f : start + i * pas;   // a guarded comrade: behind the user
                fTinte[i] = sens > 0f ? f : 1f - f;
                m_Tinte[i].sortingOrder = k_Fond + 10 + (arata.Count - i);   // the one nearest the middle over the others
            }

            float marime0 = m_Cam.orthographicSize;
            var nuanta = Nuanta();
            float impact = venire * 0.5f;   // the blow lands as they meet: by then they are nearly in the middle (eased in), the blade already at the target
            bool vazuti = false;
            // a critical blow shakes the screen and punches in a little, for a heavier impact (asked by the author)
            // a slow drift while they stand in the middle, in the direction of what each does (asked by the author, 17
            // December 2026, as in DD): a blow carries the striker on towards the ones struck, and them the same way, less;
            // a step into the shadows takes him back; a leap carries him on further; a roar pushes the foes more
            var (vAt, vT) = Alunecare(a, peInamici, inFata, aparati);
            float tCrit = -1f;
            if (loveste)
                for (int i = 0; i < arata.Count; i++)
                    if (arata[i].critic && !arata[i].ratat && !arata[i].oprit && !arata[i].doarArata) { tCrit = impact + i * pasTinta + zbor; break; }
            if (iRip >= 0 && rip.rez.critic && !rip.rez.ratat && !rip.rez.oprit) tCrit = tCrit < 0f ? tRip + 0.1f : tCrit;
            var camBaza = m_Cam.transform.position;
            for (float t = 0f; t < durataTot; t += Time.deltaTime)
            {
                m_Cam.transform.position = camBaza;
                // how far they are from their places towards the middle: they rush in, stay, and draw back
                float intra = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / venire), 3f);
                float iese = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - (durataTot - retragere)) / retragere));
                float w = intra * (1f - iese);
                float vizibil = Mathf.Clamp01(t / 0.05f) * Mathf.Clamp01((durataTot - t) / 0.1f);
                float efecte = vizibil * Mathf.Clamp01(1f - iese * 2.5f);   // blood and numbers go as they draw back
                bool raspunde = iRip >= 0 && t >= tRip;                   // the answer: he strikes back, the striker is struck
                float d2 = t - tRip - 0.1f;                               // since the answer landed
                float efecte1 = efecte * (iRip >= 0 ? Mathf.Clamp01(1f - (t - tRip) / 0.15f) : 1f);   // the first blow's marks go as he answers
                if (!vazuti && t > durataTot - 0.12f)
                {
                    // back at their places: the fighters show again under the images, which fade out over them
                    foreach (var r in ascunse) if (r != null) r.enabled = true;
                    vazuti = true;
                }
                m_Cam.orthographicSize = marime0 * (1f - apropiere * w);
                if (tCrit >= 0f && t > tCrit) m_Cam.orthographicSize *= 1f - 0.035f * Mathf.Exp(-(t - tCrit) * 11f);   // the punch
                float H = m_Cam.orthographicSize * 2f, W = H * m_Cam.aspect;

                m_Fond.transform.localScale = new Vector3(W * 1.1f, H * 1.1f, 1f);
                m_Fond.GetPropertyBlock(m_Bloc);
                m_Bloc.SetFloat(m_Intensitate, w);
                m_Fond.SetPropertyBlock(m_Bloc);

                // the striker, lunging a little towards his target; when he is answered, struck in his turn
                float avantAcum = avant * Mathf.Sin(Mathf.Clamp01((t - venire * 0.5f) / (impact * 1.6f)) * Mathf.PI * 0.5f) * w;
                // the drift: it starts gently as they meet, goes on at an even pace, and goes as they draw back
                float sd = Mathf.Max(0f, t - venire * 0.5f);
                float cale = (sd - 0.25f * (1f - Mathf.Exp(-sd / 0.25f))) * w;   // eased in over a quarter of a second
                float driftAt = sens * vAt * cale, driftT = sens * vT * cale;
                Loc lAt;
                if (!raspunde)
                {
                    var cAt = new Color(nuanta.r, nuanta.g, nuanta.b, vizibil);
                    if (a.vizual == EfectVizual.Umbra)   // Pas în umbră: he darkens and fades a little into the shadow
                    {
                        float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - impact - 0.15f) / 0.6f));
                        cAt = new Color(cAt.r * Mathf.Lerp(1f, 0.5f, u), cAt.g * Mathf.Lerp(1f, 0.5f, u), cAt.b * Mathf.Lerp(1f, 0.6f, u), cAt.a * Mathf.Lerp(1f, 0.85f, u));
                    }
                    lAt = Aseaza(m_Atacator, imAt, atacator.imagini, bAt, w, XAtacator(), sens * avantAcum + driftAt, cAt);
                }
                else
                {
                    var rr = rip.rez;
                    bool atinsAt = !rr.ratat && !rr.oprit;
                    m_Atacator.sprite = imAtLovit.sprite;
                    float tremur = !atinsAt || d2 < 0f ? 0f : Mathf.Sin(d2 * 70f) * Mathf.Exp(-d2 * 9f) * 0.12f;
                    float inapoi = (rr.ratat ? impingere * 1.5f : rr.oprit ? impingere * 0.35f : impingere) * Mathf.Clamp01(Mathf.Max(0f, d2) / 0.3f) * w;
                    var rosu = !atinsAt || d2 < 0f ? Color.white : Color.Lerp(new Color(1f, 0.5f, 0.45f), Color.white, Mathf.Clamp01(d2 / 0.35f));
                    lAt = Aseaza(m_Atacator, imAtLovit, atacator.imagini, bAt, w, XAtacator(), sens * avantAcum * 0.3f - sens * (inapoi + tremur) + driftAt,
                                 new Color(nuanta.r * rosu.r, nuanta.g * rosu.g, nuanta.b * rosu.b, vizibil));
                    Semne(m_SangeAt, m_CritAt, m_NumarAt, lAt, atinsAt, rr.critic, d2, -sens, efecte, unghiSange + 20f);
                }

                float dupa = t - impact;   // the effects start at the blow
                m_LocTinte.Clear();
                for (int i = 0; i < arata.Count; i++)
                {
                    var r = arata[i];
                    if (!peInamici)
                    {
                        // the comrade he guards (behind him) or heals or shields (in front of him), untouched
                        var lc = Aseaza(m_Tinte[i], imTinte[i], r.tinta.imagini, bTinte[i], w, LaEcran(fTinte[i]), driftT, new Color(nuanta.r, nuanta.g, nuanta.b, vizibil));
                        m_LocTinte.Add(lc);
                        m_Sange[i].enabled = m_Crit[i].enabled = false;
                        var nc = m_Numere[i];
                        bool cuNumar = (r.vindecat > 0 || a.RefaceArmura) && dupa > 0.25f;   // the health (or armour) given back, as it reaches him
                        nc.gameObject.SetActive(cuNumar);
                        if (cuNumar)
                        {
                            Numar(nc, lc, dupa - 0.25f, efecte);
                            nc.transform.position += new Vector3(0f, lc.inaltime * 0.1f, 0f);   // clear of the user's ability name beside it
                            if (a.RefaceArmura) InEcran(nc, 0.17f);   // ("Întreagă": it stops short of that name)
                        }
                        continue;
                    }
                    if (raspunde && i == iRip)
                    {
                        // he answers: his blow's image, lunging at the striker (Riposta); from behind his guard, out in
                        // front of him, and over him
                        m_Tinte[i].sprite = imRip.sprite;
                        float uRip = Mathf.Clamp01((t - tRip) / 0.18f);
                        float av = avant * Mathf.Sin(uRip * Mathf.PI * 0.5f) * w;
                        float pasIn = 0f;
                        if (iPazitor >= 0)
                        {
                            pasIn = (LaEcran(fTinte[iPazitor]) - LaEcran(fTinte[i])) * Mathf.SmoothStep(0f, 1f, uRip) * w;
                            m_Tinte[i].sortingOrder = k_Fond + 10 + arata.Count + 1;
                        }
                        var lr = Aseaza(m_Tinte[i], imRip, r.tinta.imagini, bTinte[i], w, LaEcran(fTinte[i]), pasIn - sens * av + driftT, new Color(nuanta.r, nuanta.g, nuanta.b, vizibil));
                        m_LocTinte.Add(lr);
                        m_Sange[i].enabled = m_Crit[i].enabled = false;
                        m_Numere[i].gameObject.SetActive(false);
                        m_TextRip.gameObject.SetActive(true);
                        m_TextRip.transform.position = new Vector3(lr.centru.x, lr.sus + lr.inaltime * 0.06f, 0f);
                        m_TextRip.transform.localScale = Vector3.one * lr.inaltime / 7f;
                        m_TextRip.alpha = efecte;
                        InEcran(m_TextRip, rip.cuvant != null ? k_LatimeCuvant - 0.05f : k_LatimeNume);   // (they stand closer still)
                        Urma(m_UrmaRip, rip.cu, lr, -sens, d2, efecte, Mathf.Abs(lAt.centru.x - lr.centru.x));
                        continue;
                    }
                    // the glaive's foes and the roar's answer one after the other, as it reaches each (asked by the author)
                    float dupaT = dupa - i * pasTinta - zbor;
                    bool atins = loveste && !r.ratat && !r.oprit && !r.doarArata;   // struck for real: he jolts, flashes red and bleeds
                    bool tresare = a.vizual == EfectVizual.Raget && !r.ratat && !r.doarArata;   // the roar's wave shakes him
                    float tremur = !atins && !tresare && !(r.oprit && dupaT > 0f) || dupaT < 0f ? 0f : Mathf.Sin(dupaT * 70f) * Mathf.Exp(-dupaT * 9f) * (atins ? 0.12f : tresare ? 0.09f : 0.05f);
                    float inapoi = r.doarArata ? 0f : (r.ratat ? impingere * 1.5f : r.oprit ? impingere * 0.35f : impingere) * Mathf.Clamp01(dupaT / 0.3f) * w;   // a miss: he leaps aside
                    var rosu = !atins || dupaT < 0f ? Color.white : Color.Lerp(new Color(1f, 0.5f, 0.45f), Color.white, Mathf.Clamp01(dupaT / 0.35f));
                    if (atins && a.vizual == EfectVizual.CutitOtravit && dupaT > 0.15f)   // the poison takes him: a sickly green tint
                        rosu = Color.Lerp(rosu, new Color(0.74f, 1f, 0.6f), Mathf.Clamp01((dupaT - 0.15f) / 0.35f));
                    var lt = Aseaza(m_Tinte[i], imTinte[i], r.tinta.imagini, bTinte[i], w, LaEcran(fTinte[i]), sens * (inapoi + tremur) + (r.doarArata ? 0f : driftT),
                                    new Color(nuanta.r * rosu.r, nuanta.g * rosu.g, nuanta.b * rosu.b, vizibil));
                    m_LocTinte.Add(lt);

                    // blood bursting from the upper body, towards the striker's side (not from burns or light, nor from straw)
                    var sa = m_Sange[i];
                    sa.enabled = atins && a.vizual != EfectVizual.Raze && dupaT > 0f && sa.sprite != null && !r.tinta.DePaie;
                    var ss = m_SangeSpate[i];
                    var sm = m_SangeMic[i];
                    var se = m_SangeEcran[i];
                    ss.enabled = sm.enabled = se.enabled = sa.enabled;
                    if (sa.enabled)
                    {
                        // as in DD (asked by the author): matte splatters thrown about by the blow, chosen at random for each
                        // strike: one on his chest, a big one behind him, away from the striker, drops flying off him, and one
                        // on the screen round him; bigger for a critical
                        var pt = m_Pete[i];
                        float mc = r.critic ? 1.3f : 1f, o = pt.oglinda ? -1f : 1f;
                        float creste = Mathf.Lerp(0.5f, 1f, Mathf.Clamp01(dupaT / 0.1f)) * mc;
                        var lum = new Color(nuanta.r, nuanta.g, nuanta.b, 1f);   // darker at night, like the images
                        float k = lt.inaltime * 0.6f / sa.sprite.bounds.size.x * creste;
                        sa.transform.position = new Vector3(lt.centru.x - sens * lt.latime * 0.06f, lt.sus - lt.inaltime * 0.36f, 0f);
                        sa.transform.localScale = new Vector3(o * k, k, 1f);
                        sa.transform.localRotation = Quaternion.Euler(0f, 0f, pt.unghi);
                        sa.color = lum * new Color(1f, 1f, 1f, 0.95f * efecte1);
                        float k2 = lt.inaltime * 1.1f / ss.sprite.bounds.size.x * creste;
                        ss.transform.position = new Vector3(lt.centru.x + sens * lt.latime * 0.32f, lt.sus - lt.inaltime * 0.4f, 0f);
                        ss.transform.localScale = new Vector3(-o * k2, k2, 1f);
                        ss.transform.localRotation = Quaternion.Euler(0f, 0f, -pt.unghi * 0.6f);
                        ss.color = lum * new Color(0.8f, 0.8f, 0.8f, 0.85f * efecte1);
                        float zb = Mathf.Clamp01(dupaT / 0.3f);
                        float k3 = lt.inaltime * 0.4f / sm.sprite.bounds.size.x * Mathf.Lerp(0.6f, 1f, zb) * mc;
                        sm.transform.position = new Vector3(lt.centru.x + sens * lt.latime * (0.25f + 0.3f * zb), lt.sus - lt.inaltime * (0.24f - 0.06f * zb), 0f);
                        sm.transform.localScale = new Vector3(o * k3, k3, 1f);
                        sm.transform.localRotation = Quaternion.Euler(0f, 0f, 30f + pt.unghi);
                        sm.color = lum * new Color(1f, 1f, 1f, 0.9f * efecte1);
                        float k4 = lt.inaltime * 1.3f / se.sprite.bounds.size.x * Mathf.Lerp(0.7f, 1f, Mathf.Clamp01(dupaT / 0.08f)) * mc;
                        se.transform.position = new Vector3(lt.centru.x + sens * lt.latime * pt.ex, lt.sus - lt.inaltime * pt.ey, 0f);
                        se.transform.localScale = new Vector3(o * k4, k4, 1f);
                        se.transform.localRotation = Quaternion.Euler(0f, 0f, pt.unghi * 1.5f + 20f);
                        se.color = lum * new Color(0.85f, 0.85f, 0.85f, 0.7f * efecte1);
                    }

                    // the damage rising over his head, and "Crit!" over it
                    var n = m_Numere[i];
                    n.gameObject.SetActive(dupaT > 0f && n.text.Length > 0 && efecte1 > 0f);
                    if (dupaT > 0f)
                    {
                        Numar(n, lt, dupaT, efecte1, Coborare(lt));
                        if (!loveste) InEcran(n, k_LatimeNume);   // a word ("Semnul vânătoarei"), not a number
                    }
                    var cr = m_Crit[i];
                    cr.enabled = atins && r.critic && dupaT > 0f && cr.sprite != null;
                    if (cr.enabled)
                    {
                        float pop = 1f + 0.6f * Mathf.Exp(-dupaT * 10f);
                        float k = lt.inaltime * 0.2f / cr.sprite.bounds.size.y * pop;
                        cr.transform.position = new Vector3(lt.centru.x, lt.sus + lt.inaltime * (0.24f + 0.08f * Mathf.Sqrt(Mathf.Clamp01(dupaT))) - Coborare(lt), 0f);
                        cr.transform.localScale = new Vector3(k, k, 1f);
                        cr.transform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                        cr.color = new Color(1f, 1f, 1f, efecte1);
                    }
                }

                // over several struck, each number or word ("Prin gol" beside "Prin gol", the four under the Pietros) keeps to the
                // gap to the nearest one, wherever they are now
                for (int i = 0; loveste && arata.Count > 1 && i < arata.Count; i++)
                {
                    float gol = float.MaxValue;
                    for (int k = 0; k < arata.Count; k++)
                        if (k != i && m_Numere[k].gameObject.activeSelf) gol = Mathf.Min(gol, Mathf.Abs(m_LocTinte[k].centru.x - m_LocTinte[i].centru.x));
                    if (gol < float.MaxValue) InEcran(m_Numere[i], gol * 0.92f / (LaEcran(1f) - LaEcran(0f)));
                }

                // the weapon's trail, in its direction (asked by the author); while he is answered it stays where it was
                if (!raspunde) m_UltimLoc = lAt;
                if (cuUrma) Urma(m_Urma, a, m_UltimLoc, sens, dupa, efecte1, arata.Count > 0 ? Mathf.Abs(bTinte[0].center.x - m_UltimLoc.centru.x) : m_UltimLoc.latime);
                else m_Urma.enabled = false;

                if (cuLumina) m_Lumina.Cadru(dupa, efecte, lAt, m_LocTinte, m_Cam);
                if (m_NumarSine != null)
                {
                    bool are = sine.tinta != null && dupa > 0.25f;
                    m_NumarSine.gameObject.SetActive(are);
                    if (are)
                    {
                        Numar(m_NumarSine, lAt, dupa - 0.25f, efecte);
                        m_NumarSine.transform.position += new Vector3(0f, lAt.inaltime * (m_NumarSine.fontSize < 18f ? 0.17f : 0.12f), 0f);   // over his ability's name
                        InEcran(m_NumarSine, k_LatimeNume);   // ("Armura e întreagă")
                    }
                }

                if (numeAbil != null)
                {
                    numeAbil.gameObject.SetActive(t > impact);
                    numeAbil.transform.position = new Vector3(lAt.centru.x, Mathf.Min(lAt.sus + lAt.inaltime * 0.08f, SusEcran - lAt.inaltime * 0.06f), 0f);
                    numeAbil.transform.localScale = Vector3.one * lAt.inaltime / 7f;
                    numeAbil.alpha = efecte;
                    InEcran(numeAbil, cuvant != null && deAproape ? k_LatimeCuvant : k_LatimeNume);
                }
                if (tCrit >= 0f && t > tCrit)
                {
                    // the shake: everything placed this frame moves with the camera's jolt (the panel stays)
                    float sc = t - tCrit, amp = 0.34f * Mathf.Exp(-sc * 7f);
                    m_Cam.transform.position = camBaza + new Vector3(Mathf.Sin(sc * 63f), Mathf.Cos(sc * 51f) * 0.7f, 0f) * amp;
                }
                yield return null;
            }
            m_Cam.transform.position = camBaza;
            m_Cam.orthographicSize = marime0;
            m_Lumina.Termina();
            if (m_NumarSine != null) m_NumarSine.gameObject.SetActive(false);
            if (m_NumeAbil != null) m_NumeAbil.gameObject.SetActive(false);
            m_Fond.enabled = m_Atacator.enabled = m_Urma.enabled = false;
            if (m_SangeAt != null)
            {
                m_SangeAt.enabled = m_CritAt.enabled = m_UrmaRip.enabled = false;
                m_NumarAt.gameObject.SetActive(false);
                m_TextRip.gameObject.SetActive(false);
            }
            foreach (var x in m_Tinte) x.enabled = false;
            foreach (var x in m_Sange) x.enabled = false;
            foreach (var x in m_SangeSpate) x.enabled = false;
            foreach (var x in m_SangeMic) x.enabled = false;
            foreach (var x in m_SangeEcran) x.enabled = false;
            foreach (var x in m_Crit) x.enabled = false;
            foreach (var x in m_Numere) x.gameObject.SetActive(false);
            if (!vazuti) foreach (var r in ascunse) if (r != null) r.enabled = true;
            Ruleaza = false;
        }

        /// <summary>
        /// The weapon's trail, in its direction (asked by the author): a thrust leaves a straight streak along the blade,
        /// shooting on beyond its tip; a cut, an arc swept from the tip towards the ones struck (from above: from over the
        /// guard down to the tip). Pale, like steel, not blue: a plain iron sword (a magic weapon could have its own colour).
        /// <paramref name="l"/>: where the striking image stands; <paramref name="spre"/>: how far its target is.
        /// </summary>
        void Urma(SpriteRenderer sr, Abilitate a, Loc l, float sens, float dupa, float efecte, float spre)
        {
            sr.enabled = sr.sprite != null && a.urma != TipUrma.Niciuna && dupa > -0.08f && dupa < 0.42f;
            if (!sr.enabled) return;
            float viata = Mathf.Clamp01((dupa + 0.08f) / 0.5f);
            float stanga = l.centru.x - l.latime * 0.5f, sus = l.sus;
            float fx = sens > 0f ? a.varf.x : 1f - a.varf.x;   // the images face right; one facing left is mirrored
            var varf = new Vector2(stanga + fx * l.latime, sus - a.varf.y * l.inaltime);
            float lama = Mathf.Max(0.3f, (a.varf.x - a.maner) * l.latime);
            float alfa = Mathf.Clamp01(viata * 5f) * Mathf.Clamp01(1f - viata) * efecte;
            if (a.urma == TipUrma.Impunsatura)
            {
                float lung = lama * 2.1f, gros = l.inaltime * 0.06f;
                float inainte = lama * 0.6f * Mathf.Sqrt(viata);          // the streak shoots on with the blow
                float capat = varf.x + sens * (lama * 0.45f + inainte);   // its front end, ahead of the tip
                sr.transform.position = new Vector3(capat - sens * lung * 0.5f, varf.y, 0f);
                sr.transform.localScale = new Vector3(sens * lung / sr.sprite.bounds.size.x, gros / sr.sprite.bounds.size.y, 1f);
                sr.transform.localRotation = Quaternion.identity;
                sr.color = new Color(0.95f, 0.94f, 0.9f, 0.9f * alfa);
            }
            else if (a.manerY >= 0f)
            {
                // a cut from above (asked by the author): the arc starts high over the guard and comes down in front,
                // along the blow, to the blade's tip; a cut from below (Despicătura) rises round the grip, from under it,
                // up to the blade: the same arc, turned upside down
                float gx = sens > 0f ? a.maner : 1f - a.maner;
                var garda = new Vector2(stanga + gx * l.latime, sus - a.manerY * l.inaltime);
                var d = varf - garda;
                float raza = d.magnitude * 1.08f, unghi = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                float k = raza / (k_RazaArc * sr.sprite.bounds.size.x) * (0.92f + 0.1f * viata);
                bool urca = a.urma == TipUrma.TaieturaSus;
                sr.transform.position = new Vector3(garda.x, garda.y, 0f);
                sr.transform.localScale = new Vector3(sens > 0f ? k : -k, urca ? -k : k, 1f);
                float rot = urca ? (sens > 0f ? unghi + k_CapatArc : unghi - (180f + k_CapatArc))
                                 : (sens > 0f ? unghi - k_CapatArc : unghi - (180f - k_CapatArc));
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, rot);
                sr.color = new Color(0.95f, 0.94f, 0.9f, 0.85f * alfa);
            }
            else
            {
                float lat = Mathf.Max(l.latime * 0.8f, spre * 1.05f), inalt = l.inaltime * 0.3f;
                sr.transform.position = new Vector3(varf.x + sens * lat * 0.45f, varf.y - inalt * 0.15f, 0f);
                sr.transform.localScale = new Vector3(sens * lat / sr.sprite.bounds.size.x * (0.9f + 0.15f * viata), inalt / sr.sprite.bounds.size.y, 1f);
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, -sens * 6f);
                sr.color = new Color(0.95f, 0.94f, 0.9f, 0.85f * alfa);
            }
        }

        /// <summary>The marks of a blow on a figure: blood towards the striker, the number rising, "Crit!" over it.</summary>
        void Semne(SpriteRenderer sange, SpriteRenderer crit, TextMeshPro numar, Loc l, bool atins, bool critic, float dupa, float spreLovitor, float efecte, float unghi)
        {
            sange.enabled = atins && dupa > 0f && sange.sprite != null;
            if (sange.enabled)
            {
                float s = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(dupa / 0.12f)) * (critic ? 1.25f : 1f);
                float k = l.inaltime * 0.55f / sange.sprite.bounds.size.y * s;
                sange.transform.position = new Vector3(l.centru.x + spreLovitor * l.latime * 0.12f, l.sus - l.inaltime * 0.38f, 0f);
                sange.transform.localScale = new Vector3(spreLovitor < 0f ? k : -k, k, 1f);
                sange.transform.localRotation = Quaternion.Euler(0f, 0f, unghi);
                sange.color = new Color(1f, 1f, 1f, efecte);
            }
            numar.gameObject.SetActive(dupa > 0f);
            if (dupa > 0f) Numar(numar, l, dupa, efecte, Coborare(l));
            crit.enabled = atins && critic && dupa > 0f && crit.sprite != null;
            if (crit.enabled)
            {
                float pop = 1f + 0.6f * Mathf.Exp(-dupa * 10f);
                float k = l.inaltime * 0.2f / crit.sprite.bounds.size.y * pop;
                crit.transform.position = new Vector3(l.centru.x, l.sus + l.inaltime * (0.24f + 0.08f * Mathf.Sqrt(Mathf.Clamp01(dupa))) - Coborare(l), 0f);
                crit.transform.localScale = new Vector3(k, k, 1f);
                crit.transform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                crit.color = new Color(1f, 1f, 1f, efecte);
            }
        }

        /// <summary>The armour given back (Mâna de fierar), or that it was whole already.</summary>
        static string TextArmura(int n) => n > 0 ? $"+{n} armură" : "Armura e întreagă";

        /// <summary>How wide a word over a figure may be, of the screen's width (about 700 of 1920).</summary>
        const float k_LatimeNume = 0.365f;
        const float k_LatimeCuvant = 0.25f;   // a word in a blow from close by: clear of the number over the one struck

        /// <summary>A word over a figure kept whole on the screen: made smaller when it is too wide, and drawn inwards when
        /// it would pass the edge ("Strigătul Străjii", over Roderick at the left, lost its first letter).</summary>
        void InEcran(TextMeshPro t, float maxParte)
        {
            if (!t.gameObject.activeInHierarchy || t.text.Length == 0) return;
            float st = LaEcran(0.02f), dr = LaEcran(0.98f);
            float lat = t.preferredWidth * t.transform.localScale.x, max = (dr - st) / 0.96f * maxParte;
            if (lat > max)
            {
                t.transform.localScale *= max / lat;
                lat = max;
            }
            var p = t.transform.position;
            t.transform.position = new Vector3(Mathf.Clamp(p.x, st + lat * 0.5f, dr - lat * 0.5f), p.y, p.z);
        }

        /// <summary>The top of the screen, in the world (with the camera unshaken).</summary>
        float SusEcran => m_Cam.transform.position.y + m_Cam.orthographicSize;

        /// <summary>How much lower the number and "Crit!" over a figure must go to stay on the screen (the images are
        /// bigger now, and a tall one would push them over its top).</summary>
        float Coborare(Loc l) => Mathf.Max(0f, l.sus + l.inaltime * 0.44f - (SusEcran - 0.15f));

        /// <summary>A number rising over a figure's head, popping as it comes.</summary>
        static void Numar(TextMeshPro n, Loc l, float dupa, float efecte, float coborare = 0f)
        {
            float pop = 1f + 0.5f * Mathf.Exp(-dupa * 12f);
            n.transform.position = new Vector3(l.centru.x, l.sus + l.inaltime * (0.04f + 0.08f * Mathf.Sqrt(Mathf.Clamp01(dupa))) - coborare, 0f);
            n.transform.localScale = Vector3.one * pop * l.inaltime / 7f;
            n.alpha = efecte;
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
            float scara = Mathf.Lerp(1f, marire * k_MaiMari, w);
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
            var piept = im.piept != Vector2.zero ? new Vector2(x - latime * 0.5f + im.piept.x * latime, sus - im.piept.y * h)
                                                  : new Vector2(x, sus - h * 0.33f);
            float sol = pepanou ? Mathf.Max(sus - h, m_Cam.ScreenToWorldPoint(new Vector3(0f, px, 0f)).y) : sus - h;
            return new Loc { centru = new Vector2(x, y), latime = latime, inaltime = h, sus = sus, piept = piept, sol = sol };
        }

        static int Alege(int[] din) => din[Random.Range(0, din.Length)];

        /// <summary>
        /// How fast the striker and the ones he reaches drift while they stand in the middle, in units a second, towards
        /// the foes' side (below 0: back). Chosen by Claude, after what each ability does (asked by the author: Vale's
        /// thrust carries him on to the right, and the foe struck too, less; Finn stepping into the shadows drifts left).
        /// </summary>
        static (float at, float tinte) Alunecare(Abilitate a, bool peInamici, bool inFata, bool aparati)
        {
            if (peInamici)
            {
                if (a.laFata) return (1.6f, 0.65f);                     // a leap: carried on, far
                if (a.vizual == EfectVizual.Raget) return (0.2f, 0.9f);  // a roar: he stands, the wave pushes them
                if (!a.Loveste) return (0.45f, 0.25f);                   // a power on them without damage (a flash, a sign)
                return a.deDeparte ? (0.65f, 0.55f) : (1f, 0.55f);      // a throw or a ray follows through; a blow carries on
            }
            if (a.peSine) return a.inapoi > 0 ? (-0.9f, 0f) : (0.25f, 0f);   // into the shadows: back; on himself: barely on
            if (a.efect == Efect.Aparat) return (0.55f, 0.2f);            // stepping in front of the one he guards
            if (inFata) return (0.35f, 0f);                               // reaching out to heal or shield a comrade
            return (0.25f, 0.12f);                                        // a cry to all
        }

        /// <summary>How wide an image is in the middle of the strike (fully come in), in world units.</summary>
        float LatimeFinala(ImaginiLovitura.Imagine im, ImaginiLovitura fisa, Bounds b)
        {
            if (im == null || im.sprite == null) return 0f;
            float parte = im.parte > 0f ? im.parte : fisa != null ? fisa.parte : 1f;
            var sb = im.sprite.bounds;
            return b.size.y * marire * k_MaiMari * parte * sb.size.x / sb.size.y;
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
        /// <summary>The trail image of an ability: the thrust's streak, the cut's arc from above (with its own sweep), or
        /// the flat arc of a cut without a known guard.</summary>
        Sprite SpriteUrma(Abilitate a)
        {
            if (a.urma == TipUrma.Impunsatura) return m_Dara;
            if (a.manerY < 0f) return m_Arc;
            if (Mathf.Abs(a.arc - 170f) < 1f) return m_ArcSus;
            int cheie = Mathf.RoundToInt(a.arc);
            if (!m_Arce.TryGetValue(cheie, out var s)) m_Arce[cheie] = s = Forme.Una("ArcSus " + cheie, () => ArcSus(k_CapatArc + cheie));
            return s;
        }

        readonly Dictionary<int, Sprite> m_Arce = new Dictionary<int, Sprite>();

        static Sprite ArcSus(float start = 125f)
        {
            const int w = 256;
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
