using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The moving light over the strike (<see cref="Lovitura"/>), for the abilities that have it (asked by the author,
    /// 13 December 2026; how each looks, chosen by Claude): Vindecarea, light streaming from the healer's palm to the
    /// comrade, who glows warm while sparks rise from him; Lumina orbitoare, a beam from the palm and a white flash on the
    /// foe; Scutul de lumină, the light streaming to the comrade and the shield coming up in front of him; Razele
    /// arzătoare, a ray falling from above on each foe struck, with a burst of sparks where it hits; Strigătul Străjii, a
    /// small warm glow with embers on each comrade. And for any blow stopped by a shield of light: the shield in front of
    /// the one struck, breaking into shards of light. Drawn with the light images of <see cref="EfecteLumina"/>, which add
    /// themselves to what is behind.
    /// </summary>
    public class LuminaInLovitura
    {
        readonly Func<int, Material, SpriteRenderer> m_Nou;
        readonly List<SpriteRenderer> m_Pool = new List<SpriteRenderer>();
        int m_N;
        EfecteLumina m_Ef;
        Abilitate m_A;
        float m_Sens;
        List<LuptaPeRunde.Rezultat> m_Rez;
        bool m_PeSine;
        readonly float[] m_Zar = new float[256];
        readonly Vector2[] m_Ratare = new Vector2[8];   // where a ray that missed lands, fixed as it starts (he leaps aside after)
        readonly bool[] m_RatarePusa = new bool[8];

        const int k_Spate = -37;   // behind the images (over the blurred fight at -40, under the ones struck at -30)
        const int k_Fata = -14;    // over the images and the weapon's trail, under the blood and the numbers
        const int k_Peste = -9;    // over the blood too (Ember's claw marks, which the blood would hide)

        /// <summary>The shield of light (the author's, from Act 1): as tall as the one it guards (asked by the author), and
        /// its tint (it is golden already: only a little warmer).</summary>
        public const float k_ScutH = 1f;
        public static readonly Color k_ScutCuloare = new Color(1f, 0.94f, 0.82f, 1f);

        /// <param name="nou">Makes a renderer on the strike's layer, at a sorting order, with a material.</param>
        public LuminaInLovitura(Func<int, Material, SpriteRenderer> nou)
        {
            m_Nou = nou;
        }

        /// <summary>Whether there is light to show in this strike: the ability's, or a shield of light that breaks.</summary>
        public bool Incepe(Abilitate a, float sens, List<LuptaPeRunde.Rezultat> arata, bool peSine)
        {
            m_Ef = EfecteLumina.Toate;
            m_A = a;
            m_Sens = sens;
            m_Rez = arata;
            m_PeSine = peSine;
            var r = new System.Random(Environment.TickCount);
            for (int i = 0; i < m_Zar.Length; i++) m_Zar[i] = (float)r.NextDouble();
            Array.Clear(m_RatarePusa, 0, m_RatarePusa.Length);
            bool oprit = arata.Exists(x => x.oprit);
            return m_Ef != null && (a.vizual != EfectVizual.Niciunul || oprit);
        }

        /// <summary>One frame of the light. <paramref name="dupa"/>: seconds since the blow landed (below 0 before it);
        /// <paramref name="efecte"/>: how much the effects show (they go as the images draw back).</summary>
        public void Cadru(float dupa, float efecte, Lovitura.Loc at, IList<Lovitura.Loc> tinte, Camera cam)
        {
            m_N = 0;
            if (m_Ef == null || m_A == null) { Ascunde(); return; }
            float susEcran = cam.transform.position.y + cam.orthographicSize;
            switch (m_A.vizual)
            {
                case EfectVizual.Vindecarea:
                    Palme(at, dupa, efecte, 0.55f);
                    for (int i = 0; i < tinte.Count; i++) Vindecare(at, tinte[i], dupa, efecte, i);
                    if (m_PeSine) Vindecare(at, at, dupa, efecte, 7, false);
                    break;
                case EfectVizual.Scut:
                    Palme(at, dupa, efecte, 0.5f);
                    for (int i = 0; i < tinte.Count; i++) ScutNou(at, tinte[i], dupa, efecte, i, true);
                    if (m_PeSine) ScutNou(at, at, dupa, efecte, 7, false);
                    break;
                case EfectVizual.Orbire:
                    Palme(at, dupa, efecte, 0.7f);
                    for (int i = 0; i < tinte.Count; i++) Orbire(at, tinte[i], dupa, efecte, i);
                    break;
                case EfectVizual.Raze:
                    Palme(at, dupa, efecte, 0.8f);
                    for (int i = 0; i < tinte.Count; i++) Raza(tinte[i], dupa, efecte, i, susEcran);
                    break;
                case EfectVizual.Strigat:
                    Strigat(at, dupa, efecte, 9);
                    for (int i = 0; i < tinte.Count; i++) Strigat(tinte[i], dupa - 0.08f * (i + 1), efecte, i);
                    break;
                case EfectVizual.Fierar:
                    Ciocan(at, dupa, efecte);
                    for (int i = 0; i < tinte.Count; i++) Fierar(tinte[i], dupa, efecte, i);
                    if (m_PeSine) Fierar(at, dupa, efecte, 7);
                    break;
                case EfectVizual.Glaive:
                    Glaive(at, tinte, dupa, efecte);
                    break;
                case EfectVizual.Gheare:
                    for (int i = 0; i < tinte.Count; i++) Gheare(tinte[i], dupa, efecte, i);
                    break;
                case EfectVizual.Raget:
                    Val(at, tinte, dupa, efecte);
                    break;
                case EfectVizual.Semn:
                    for (int i = 0; i < tinte.Count; i++) Semn(tinte[i], dupa, efecte);
                    break;
                case EfectVizual.Cutit:
                    Cutite(at, tinte, dupa, efecte, false);
                    break;
                case EfectVizual.CutitOtravit:
                    Cutite(at, tinte, dupa, efecte, true);
                    break;
                case EfectVizual.Umbra:
                    Umbra(at, dupa, efecte);
                    break;
            }
            // a blow stopped by a shield of light: the shield in front of the one struck, breaking into shards
            for (int i = 0; i < tinte.Count && i < m_Rez.Count; i++)
                if (m_Rez[i].oprit) Sparge(tinte[i], dupa, efecte, i);
            Ascunde();
        }

        public void Termina()
        {
            m_N = 0;
            Ascunde();
        }

        void Ascunde()
        {
            for (int i = m_N; i < m_Pool.Count; i++) m_Pool[i].enabled = false;
        }

        // ---------------------------------------------------------------- the powers

        /// <summary>The healer's palms glowing.</summary>
        void Palme(Lovitura.Loc at, float dupa, float efecte, float tarie)
        {
            if (m_A.palme == null) return;
            float a = Mathf.Clamp01((dupa + 0.15f) / 0.12f) * Mathf.Clamp01((1.15f - dupa) / 0.35f) * efecte * tarie;
            for (int i = 0; i < m_A.palme.Length; i++)
            {
                var p = Punct(at, m_A.palme[i]);
                float puls = 1f + 0.12f * Mathf.Sin(dupa * 18f + i);
                Rotund(Ia(EfecteLumina.Halou, k_Fata), p, at.inaltime * 0.2f * puls, new Color(1f, 0.78f, 0.45f, 0.7f * a));
                Rotund(Ia(EfecteLumina.Halou, k_Fata), p, at.inaltime * 0.07f * puls, new Color(1f, 0.95f, 0.8f, 0.8f * a));
            }
        }

        Vector2 Palma(Lovitura.Loc at) => m_A.palme != null && m_A.palme.Length > 0 ? Punct(at, m_A.palme[0]) : Piept(at) + new Vector2(m_Sens * at.latime * 0.3f, 0f);

        void Vindecare(Lovitura.Loc at, Lovitura.Loc lt, float dupa, float efecte, int k, bool flux = true)
        {
            var de = Palma(at);
            var spre = Piept(lt);
            // the stream of light, growing from the palm to him, then fading
            if (flux && m_Ef.flux != null)
            {
                float creste = Mathf.Clamp01((dupa + 0.1f) / 0.28f);
                float a = Mathf.Clamp01((dupa + 0.1f) / 0.08f) * Mathf.Clamp01((1.05f - dupa) / 0.3f) * efecte;
                Fir(Ia(m_Ef.flux, k_Fata), de, Vector2.Lerp(de, spre, creste), lt.inaltime * 0.2f, new Color(1f, 0.84f, 0.52f, 0.7f * a));
                // motes running along it
                for (int j = 0; j < 7; j++)
                {
                    float u = Mathf.Repeat(dupa * 1.4f + j / 7f, 1f);
                    if (u > creste) continue;
                    var d = spre - de;
                    var n = new Vector2(-d.y, d.x).normalized;
                    var p = de + d * u + n * Mathf.Sin(u * 9f + j) * lt.inaltime * 0.025f;
                    Rotund(Ia(EfecteLumina.Scanteie, k_Fata), p, lt.inaltime * 0.04f, new Color(1f, 0.95f, 0.8f, a * Mathf.Sin(u * Mathf.PI)));
                }
            }
            // he glows warm, more as the light reaches him
            float ajunge = Mathf.Clamp01((dupa - 0.15f) / 0.3f) * Mathf.Clamp01((1.3f - dupa) / 0.4f) * efecte;
            Rotund(Ia(EfecteLumina.Halou, k_Spate), spre, lt.inaltime * 1.1f, new Color(1f, 0.72f, 0.36f, 0.42f * ajunge));
            Rotund(Ia(EfecteLumina.Halou, k_Fata), spre, lt.inaltime * 0.7f, new Color(1f, 0.78f, 0.45f, 0.2f * ajunge * (1f + 0.3f * Mathf.Sin(dupa * 9f))));
            Scantei(lt, dupa - 0.2f, efecte, k, 18, new Color(1f, 0.9f, 0.6f), 1.1f, 1.5f);
        }

        void ScutNou(Lovitura.Loc at, Lovitura.Loc lt, float dupa, float efecte, int k, bool flux)
        {
            var scut = new Vector2(lt.centru.x + m_Sens * lt.latime * 0.38f, lt.sus - lt.inaltime * 0.5f);   // as tall as he is, over his middle
            if (flux && m_Ef.flux != null)
            {
                var de = Palma(at);
                float creste = Mathf.Clamp01((dupa + 0.1f) / 0.25f);
                float a = Mathf.Clamp01((dupa + 0.1f) / 0.08f) * Mathf.Clamp01((0.7f - dupa) / 0.3f) * efecte;
                Fir(Ia(m_Ef.flux, k_Fata), de, Vector2.Lerp(de, scut, creste), lt.inaltime * 0.16f, new Color(1f, 0.84f, 0.52f, 0.65f * a));
            }
            if (m_Ef.scut == null) return;
            // the shield comes up in front of him, a little too big at first, and stays, flickering
            float vine = Mathf.Clamp01((dupa - 0.12f) / 0.3f);
            float marime = Mathf.Lerp(0.6f, 1f, vine) + 0.08f * Mathf.Sin(vine * Mathf.PI);
            float alfa = vine * (0.5f + 0.06f * Mathf.Sin(dupa * 13f) + 0.04f * Mathf.Sin(dupa * 31f)) * efecte;
            float h = lt.inaltime * k_ScutH * marime;
            var ss = Ia(m_Ef.scut, k_Fata);
            ss.flipX = m_Sens < 0f;   // the author's shield is drawn with its bright rim to the right: towards the foes
            Inalt(ss, scut, h, 0f, k_ScutCuloare * new Color(1f, 1f, 1f, alfa));
            Rotund(Ia(EfecteLumina.Halou, k_Spate), scut, h * 1.4f, new Color(1f, 0.7f, 0.35f, 0.22f * vine * efecte));
            float sclipire = Mathf.Clamp01(1f - Mathf.Abs(dupa - 0.3f) / 0.15f);   // a flash as it closes
            Rotund(Ia(EfecteLumina.Halou, k_Fata), scut, h * 0.9f, new Color(1f, 0.92f, 0.75f, 0.45f * sclipire * efecte));
        }

        void Orbire(Lovitura.Loc at, Lovitura.Loc lt, float dupa, float efecte, int k)
        {
            var r = k < m_Rez.Count ? m_Rez[k] : default;
            var de = Palma(at);
            var cap = Cap(lt);
            // a quick beam from the palm to his face
            if (m_Ef.raza != null)
            {
                float a = Mathf.Clamp01((dupa + 0.12f) / 0.05f) * Mathf.Clamp01((0.18f - dupa) / 0.12f) * efecte;
                var spre = r.ratat ? cap + new Vector2(0f, lt.inaltime * 0.25f) : cap;   // a miss goes over him
                var d = spre - de;
                var sr = Ia(m_Ef.raza, k_Fata);
                var sb = m_Ef.raza.bounds;
                sr.transform.position = (de + spre) * 0.5f;
                sr.transform.localScale = new Vector3(lt.inaltime * 0.12f / sb.size.x, d.magnitude / sb.size.y, 1f);
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f);
                sr.color = new Color(1f, 0.97f, 0.9f, a);
            }
            if (r.ratat) return;
            // the white flash on him, bursting and fading
            if (m_Ef.fulger != null && dupa > -0.02f)
            {
                float u = Mathf.Clamp01(dupa / 0.55f);
                float m = lt.inaltime * Mathf.Lerp(0.45f, 1.05f, Mathf.Sqrt(u));
                float a = Mathf.Pow(1f - u, 1.5f) * efecte;
                Rotund(Ia(m_Ef.fulger, k_Fata), cap, m, new Color(1f, 0.97f, 0.88f, a), dupa * 12f);
                Rotund(Ia(EfecteLumina.Halou, k_Fata), cap, lt.inaltime * 0.7f, new Color(1f, 0.97f, 0.9f, 0.7f * a * a));
            }
        }

        void Raza(Lovitura.Loc lt, float dupa, float efecte, int k, float susEcran)
        {
            var r = k < m_Rez.Count ? m_Rez[k] : default;
            float u = dupa + 0.1f - k * 0.08f;   // one after the other along the line, the first as the blow lands
            if (u < 0f) return;
            // slanting, from up on the user's side (asked by the author); it lands on him, on his chest as his picture
            // shows it (asked by the author: before, on a picture with room above the head, it stopped over him); a miss
            // falls behind him, into the ground past his back, and behind his picture (asked by the author)
            float unghi = 18f * m_Sens;
            var dir = new Vector2(-Mathf.Sin(unghi * Mathf.Deg2Rad), Mathf.Cos(unghi * Mathf.Deg2Rad));   // from where it hits, up to where it comes from
            float hRef = Mathf.Min(lt.inaltime, 7f);
            bool rataRaza = r.ratat && k < m_Ratare.Length;
            if (rataRaza && !m_RatarePusa[k])
            {
                m_Ratare[k] = new Vector2(lt.centru.x + m_Sens * (lt.latime * 0.5f + hRef * 0.2f), lt.sol + hRef * 0.05f);
                m_RatarePusa[k] = true;
            }
            var p = rataRaza ? m_Ratare[k] : Piept(lt);
            int strat = rataRaza ? k_Spate : k_Fata;
            var start = p + dir * ((susEcran + 1.5f - p.y) / dir.y);
            float creste = Mathf.Clamp01(u / 0.1f);
            float a = Mathf.Clamp01(u / 0.04f) * Mathf.Clamp01((0.85f - u) / 0.35f) * efecte;
            // the more damage, the thicker the ray (a little; asked by the author)
            float gros = r.ratat ? 0.8f : Mathf.Clamp(0.8f + 0.1f * r.dauna, 0.8f, 1.5f);
            if (m_Ef.raza != null)
            {
                var capat = Vector2.Lerp(start, p, creste);
                var sr = Ia(m_Ef.raza, strat);
                var sb = m_Ef.raza.bounds;
                float lung = (start - capat).magnitude;
                sr.transform.position = (start + capat) * 0.5f;
                sr.transform.localScale = new Vector3(hRef * 0.5f * gros / sb.size.x, Mathf.Max(0.01f, lung) / sb.size.y, 1f);
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, unghi);
                sr.color = new Color(1f, 0.82f, 0.55f, 0.8f * a);
            }
            if (creste < 1f) return;
            float v = u - 0.1f;   // since it hit
            Rotund(Ia(EfecteLumina.Halou, strat), p, hRef * 0.5f * gros, new Color(1f, 0.72f, 0.38f, 0.65f * Mathf.Exp(-v * 3f) * efecte));
            if (!r.ratat) Rotund(Ia(EfecteLumina.Halou, k_Spate), Piept(lt), lt.inaltime * 0.9f, new Color(1f, 0.55f, 0.2f, 0.3f * Mathf.Exp(-v * 2.5f) * efecte));
            // sparks bursting from where it hit, away from where it came, and falling again
            for (int j = 0; j < 16; j++)
            {
                float z1 = Zar(k * 31 + j), z2 = Zar(k * 31 + j + 16), z3 = Zar(k * 31 + j + 32);
                float t = v - z3 * 0.08f;
                if (t < 0f || t > 0.7f) continue;
                float ung = (Mathf.Lerp(-10f, 150f, z1) - unghi * 1.5f) * Mathf.Deg2Rad, vit = lt.inaltime * Mathf.Lerp(0.5f, 1.4f, z2);
                if (m_Sens < 0f) ung = Mathf.PI - ung;
                var q = p + new Vector2(Mathf.Cos(ung), Mathf.Sin(ung)) * vit * t + new Vector2(0f, -lt.inaltime * 1.8f * t * t);
                Rotund(Ia(EfecteLumina.Scanteie, strat), q, lt.inaltime * Mathf.Lerp(0.035f, 0.07f, z3) * gros,
                       new Color(1f, Mathf.Lerp(0.6f, 0.9f, z1), 0.35f, efecte * Mathf.Clamp01(1f - t / 0.7f)));
            }
        }

        void Strigat(Lovitura.Loc lt, float dupa, float efecte, int k)
        {
            float a = Mathf.Clamp01(dupa / 0.2f) * Mathf.Clamp01((1.2f - dupa) / 0.45f) * efecte;
            if (a <= 0f) return;
            float puls = 1f + 0.08f * Mathf.Sin(dupa * 10f);
            Rotund(Ia(EfecteLumina.Halou, k_Spate), Piept(lt), lt.inaltime * 0.8f * puls, new Color(1f, 0.5f, 0.18f, 0.32f * a));
            Scantei(lt, dupa, efecte, k, 14, new Color(1f, 0.6f, 0.22f), 0.8f, 1.8f);
        }

        // ---------------------------------------------------------------- Bram's Mâna de fierar

        // ---------------------------------------------------------------- Kaia and Ember

        /// <summary>How long the glaive takes from one foe to the next (the ones struck answer one after the other).</summary>
        public const float k_PasGlaive = 0.24f;
        /// <summary>How long the roar's wave takes from one foe to the next.</summary>
        public const float k_PasRaget = 0.12f;
        /// <summary>The glaive's way back to her hand, after the last foe.</summary>
        public const float k_IntoarcereGlaive = 0.34f;

        /// <summary>
        /// The glaive (asked by the author): it leaves her hand spinning, strikes each foe in turn, leaping visibly from one
        /// to the next on a low arc, then flies back into her hand. The Act 1 drawing, spinning; no other trail.
        /// </summary>
        void Glaive(Lovitura.Loc at, IList<Lovitura.Loc> tinte, float dupa, float efecte)
        {
            if (m_Ef.glaive == null || tinte.Count == 0) return;
            var mana = Palma(at);
            float plecare = -0.2f, sfarsit = (tinte.Count - 1) * k_PasGlaive + k_IntoarcereGlaive;
            float d = at.inaltime * 0.3f;   // a little bigger than in her hand, so it is seen flying
            for (int urma = 2; urma >= 0; urma--)   // two faint copies behind it: the speed
            {
                float t = dupa - urma * 0.025f;
                if (t < plecare || t > sfarsit) continue;
                Vector2 de, la;
                float u;
                if (t < 0f) { de = mana; la = Piept(tinte[0]); u = (t - plecare) / -plecare; }
                else
                {
                    int i = Mathf.FloorToInt(t / k_PasGlaive);
                    if (i < tinte.Count - 1) { de = Piept(tinte[i]); la = Piept(tinte[i + 1]); u = (t - i * k_PasGlaive) / k_PasGlaive; }
                    else { de = Piept(tinte[tinte.Count - 1]); la = mana; u = Mathf.Clamp01((t - (tinte.Count - 1) * k_PasGlaive) / k_IntoarcereGlaive); }
                }
                var p = Vector2.Lerp(de, la, u) + new Vector2(0f, Mathf.Sin(u * Mathf.PI) * at.inaltime * 0.1f);   // a low arc
                var sr = IaNormal(m_Ef.glaive, k_Fata);
                Inalt(sr, p, d * m_Ef.glaive.bounds.size.y / m_Ef.glaive.bounds.size.x, -t * 1080f * m_Sens,
                      new Color(1f, 1f, 1f, efecte * (urma == 0 ? 1f : urma == 1 ? 0.35f : 0.15f)));
            }
        }

        /// <summary>Ember's claws: three short bright slashes raking down across the foe, as the paw lands.</summary>
        void Gheare(Lovitura.Loc lt, float dupa, float efecte, int k)
        {
            if (dupa < -0.02f) return;
            var r = k < m_Rez.Count ? m_Rez[k] : default;
            if (r.ratat) return;
            var c = Piept(lt);
            float h = lt.inaltime;
            var dir = new Vector2(m_Sens * 0.55f, -0.85f).normalized;   // from up on Ember's side down across him
            var per = new Vector2(-dir.y, dir.x);
            for (int j = 0; j < 3; j++)
            {
                float t = dupa - j * 0.03f;
                if (t < 0f) continue;
                float creste = Mathf.Clamp01(t / 0.08f);
                float a = Mathf.Clamp01(1f - (t - 0.12f) / 0.35f) * efecte;
                var mij = c + per * ((j - 1) * h * 0.08f) + dir * (h * 0.02f * (j - 1));
                var de = mij - dir * h * 0.22f;
                var la = Vector2.Lerp(de, mij + dir * h * 0.22f, creste);
                Fir(Ia(Zgarietura, k_Peste), de, la, h * 0.05f, new Color(1f, 0.82f + 0.15f * (1f - creste), 0.75f, a));   // over the blood
            }
            float fl = Mathf.Clamp01(1f - dupa / 0.15f) * efecte;
            if (fl > 0f) Rotund(Ia(EfecteLumina.Halou, k_Peste), c, h * 0.4f, new Color(1f, 0.75f, 0.55f, 0.5f * fl));
        }

        /// <summary>
        /// Ember's roar: a wave from his open mouth runs over the foes, reaching each as he starts (their start is the
        /// strike's, <see cref="k_PasRaget"/> apart): three bent fronts of shaken, dusty air, and motes blown along.
        /// </summary>
        void Val(Lovitura.Loc at, IList<Lovitura.Loc> tinte, float dupa, float efecte)
        {
            if (tinte.Count == 0) return;
            var gura = Palma(at);
            // where the front is at a moment: from the mouth to the first foe as the strike lands, then on from one to the
            // next, and past the last at the same speed
            float Front(float t)
            {
                float x0 = gura.x, x1 = Piept(tinte[0]).x;
                if (t < 0f) return Mathf.Lerp(x0, x1, Mathf.Clamp01((t + 0.15f) / 0.15f));
                int i = Mathf.FloorToInt(t / k_PasRaget);
                if (i < tinte.Count - 1) return Mathf.Lerp(Piept(tinte[i]).x, Piept(tinte[i + 1]).x, (t - i * k_PasRaget) / k_PasRaget);
                float ultim = Piept(tinte[tinte.Count - 1]).x, prev = tinte.Count > 1 ? Piept(tinte[tinte.Count - 2]).x : x0;
                float v = tinte.Count > 1 ? (ultim - prev) / k_PasRaget : (x1 - x0) / 0.15f;
                return ultim + v * (t - (tinte.Count - 1) * k_PasRaget);
            }
            float h = at.inaltime;
            for (int k = 0; k < 3; k++)
            {
                float t = dupa - k * 0.07f;
                if (t < -0.15f) continue;
                float a = Mathf.Clamp01((t + 0.15f) / 0.06f) * Mathf.Clamp01(1f - (t - (tinte.Count - 1) * k_PasRaget) / 0.45f) * efecte * (1f - k * 0.25f);
                if (a <= 0f) continue;
                float x = Front(t);
                float dist = Mathf.Abs(x - gura.x);
                float inalt = h * Mathf.Lerp(0.35f, 1.1f, Mathf.Clamp01(dist / (h * 1.5f)));   // it widens as it goes
                var p = new Vector2(x, gura.y - h * 0.05f);
                var sr = Ia(EfecteLumina.Halou, k_Fata);
                var sb = EfecteLumina.Halou.bounds;
                sr.transform.position = p;
                sr.transform.localScale = new Vector3(h * 0.1f / sb.size.x, inalt / sb.size.y, 1f);
                sr.color = new Color(1f, 0.86f, 0.62f, 0.6f * a);
                var sl = Ia(EfecteLumina.Halou, k_Spate);   // a wide faint band behind it: the air pushed along
                sl.transform.position = p - new Vector2(m_Sens * h * 0.1f, 0f);
                sl.transform.localScale = new Vector3(h * 0.3f / sb.size.x, inalt * 1.1f / sb.size.y, 1f);
                sl.color = new Color(0.95f, 0.8f, 0.55f, 0.25f * a);
            }
            // dust motes blown along by the front
            for (int j = 0; j < 14; j++)
            {
                float z1 = Zar(j), z2 = Zar(j + 14), z3 = Zar(j + 28);
                float t = dupa - z3 * 0.15f;
                if (t < -0.1f) continue;
                float x = Front(t) - m_Sens * h * 0.15f * z1;
                float a = Mathf.Clamp01((t + 0.1f) / 0.1f) * Mathf.Clamp01(1f - (t - (tinte.Count - 1) * k_PasRaget) / 0.4f) * efecte;
                var p = new Vector2(x, gura.y + (z2 - 0.5f) * h * 0.8f);
                Rotund(Ia(EfecteLumina.Scanteie, k_Fata), p, h * Mathf.Lerp(0.015f, 0.035f, z1), new Color(1f, 0.85f, 0.6f, 0.6f * a));
            }
        }

        /// <summary>The hunter's sign (asked by the author): the crosshair comes down onto the foe, big at first, and stays on
        /// him, red, breathing a little, with a dark edge to stand out and a red glow.</summary>
        void Semn(Lovitura.Loc lt, float dupa, float efecte)
        {
            if (m_Ef.semn == null || dupa < 0f) return;
            float u = Mathf.Clamp01(dupa / 0.25f);
            float m = Mathf.Lerp(1.8f, 1f, 1f - (1f - u) * (1f - u)) * (1f + 0.04f * Mathf.Sin(dupa * 9f));
            float d = lt.inaltime * 0.42f * m;
            var c = Piept(lt);
            float a = Mathf.Clamp01(dupa / 0.12f) * efecte;
            float rot = (1f - u) * 40f * m_Sens;
            Rotund(Ia(EfecteLumina.Halou, k_Fata), c, d * 1.4f, new Color(1f, 0.2f, 0.1f, 0.3f * a));
            Inalt(IaNormal(m_Ef.semn, k_Fata), c, d * 1.08f, rot, new Color(0.12f, 0.02f, 0.02f, 0.7f * a));   // the dark edge
            Inalt(IaNormal(m_Ef.semn, k_Fata), c, d, rot, new Color(0.95f, 0.18f, 0.1f, a));
        }

        // ---------------------------------------------------------------- Finn

        /// <summary>How long Finn's knife flies before it strikes, after the strike's usual moment (the ones struck answer
        /// then): the poisoned one, spinning, and the plain ones, thrown straight and faster (asked by the author, 17 December
        /// 2026). It leaves his hand <see cref="k_PlecareCutit"/> before that moment.</summary>
        public const float k_ZborCutit = 0.2f, k_ZborCutitDrept = 0.12f;
        const float k_PlecareCutit = -0.05f;

        /// <summary>The colour of poison in the light: a sickly green.</summary>
        static readonly Color k_Verde = new Color(0.55f, 1f, 0.25f, 1f);

        /// <summary>Where a knife is at <paramref name="t"/> (seconds since the strike's usual moment), its turn, how much
        /// it shows, and whether it flies or is sunk into the one it struck (then <see cref="p"/> is where it went in).</summary>
        struct PozCutit { public Vector2 p; public float unghi, alfa; public bool zboara, infipt; }

        PozCutit Cutit(Vector2 mana, Lovitura.Loc lt, LuptaPeRunde.Rezultat r, float t, bool drept, float lung)
        {
            float zbor = drept ? k_ZborCutitDrept : k_ZborCutit, tz = zbor - k_PlecareCutit;
            var tinta = Piept(lt);
            if (r.ratat) tinta += new Vector2(m_Sens * lt.latime * 0.05f, lt.inaltime * 0.24f);   // over his shoulder, as he leaps aside
            var d = tinta - mana;
            var n = d.normalized;
            float dir = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            float h = lt.inaltime;
            if (t <= zbor)
            {
                float u = Mathf.Clamp01((t - k_PlecareCutit) / tz);
                float a0 = Mathf.Clamp01((t - k_PlecareCutit) / 0.03f);
                // the plain ones straight, tip first; the poisoned one spinning on a low arc, two turns, landing tip first
                if (drept) return new PozCutit { p = Vector2.Lerp(mana, tinta, u), unghi = dir, alfa = a0, zboara = true };
                var pz = Vector2.Lerp(mana, tinta, u) + new Vector2(0f, Mathf.Sin(u * Mathf.PI) * h * 0.05f);
                return new PozCutit { p = pz, unghi = dir - m_Sens * 720f * (1f - u), alfa = a0, zboara = true };
            }
            float s = t - zbor;
            if (r.ratat)   // on past him, and gone
            {
                float v = d.magnitude / tz * (drept ? 1.2f : 1f);
                return new PozCutit { p = tinta + n * v * s, unghi = drept ? dir : dir - m_Sens * 360f * s / tz, alfa = Mathf.Clamp01(1f - s / 0.2f), zboara = true };
            }
            if (r.oprit)   // it rings off the shield of light and falls
            {
                var po = tinta - n * h * 0.1f + new Vector2(-m_Sens * h * 0.35f * s, h * 0.5f * s - h * 2.2f * s * s);
                return new PozCutit { p = po, unghi = dir + m_Sens * 600f * s, alfa = Mathf.Clamp01(1f - s / 0.35f), zboara = false };
            }
            // in him (asked by the author): sunk tip first, its tip hidden in him, quivering a moment; it stays, moving with
            // him, till the strike ends
            float tremura = Mathf.Sin(s * 70f) * Mathf.Exp(-s * 9f) * 6f;
            return new PozCutit { p = Piept(lt) - n * lung * 0.04f, unghi = dir + tremura, alfa = 1f, infipt = true };
        }

        Sprite m_CutitInfipt;
        /// <summary>The knife without its front third (the tip, hidden in the one it struck), its pivot where it goes in.</summary>
        Sprite CutitInfipt
        {
            get
            {
                if (m_CutitInfipt != null || m_Ef.cutit == null) return m_CutitInfipt;
                var c = m_Ef.cutit;
                var r = c.textureRect;
                return m_CutitInfipt = Sprite.Create(c.texture, new Rect(r.x, r.y, r.width * 0.66f, r.height), new Vector2(1f, 0.5f), c.pixelsPerUnit);
            }
        }

        /// <summary>
        /// Finn's knives (asked by the author): the Act 1 throwing knife flies from his hand to each foe struck, all at once
        /// (Cuțitele gemene: one knife to each of the two in the column, from the points of <see cref="Abilitate.palme"/>):
        /// the plain ones straight and fast, the poisoned one spinning. Where it strikes it goes in: its tip hidden in him, a
        /// dark wound round it, and it stays there till the strike ends. A miss flies on past him; a shield of light sends it
        /// falling. The poisoned one's tip leaves a greenish trail, with drops falling from it, and a green puff rises where
        /// it strikes.
        /// </summary>
        void Cutite(Lovitura.Loc at, IList<Lovitura.Loc> tinte, float dupa, float efecte, bool otravit)
        {
            if (m_Ef.cutit == null) return;
            // bigger than the knives in his belt, so it is seen flying; the plain knives a little bigger still
            float lung = at.inaltime * (otravit ? 0.22f : 0.28f);
            bool drept = !otravit;
            float zbor = drept ? k_ZborCutitDrept : k_ZborCutit;
            var sb = m_Ef.cutit.bounds;
            for (int i = 0; i < tinte.Count; i++)
            {
                var r = i < m_Rez.Count ? m_Rez[i] : default;
                if (r.doarArata) continue;
                var mana = m_A.palme != null && m_A.palme.Length > 0 ? Punct(at, m_A.palme[Mathf.Min(i, m_A.palme.Length - 1)]) : Palma(at);
                var lt = tinte[i];
                if (dupa < k_PlecareCutit) continue;
                var c = Cutit(mana, lt, r, dupa, drept, lung);
                if (drept && c.zboara && dupa < zbor + 0.2f)
                {
                    // a faint streak behind it: the speed
                    var urma = c.p - (Vector2)(Quaternion.Euler(0f, 0f, c.unghi) * new Vector3(lung * 1.3f, 0f, 0f));
                    Fir(Ia(Zgarietura, k_Fata), urma, c.p, lung * 0.1f, new Color(1f, 0.97f, 0.9f, 0.35f * c.alfa * efecte));
                }
                Vector2 Varf(PozCutit q) => q.p + (Vector2)(Quaternion.Euler(0f, 0f, q.unghi) * new Vector3(lung * 0.5f, 0f, 0f));

                if (otravit)
                {
                    // the green trail its tip leaves: a soft ribbon through where the tip was (it curls, as the knife spins),
                    // thinning and fading behind
                    Vector2 prev = Vector2.zero;
                    bool are = false;
                    for (int k = 0; k <= 40; k++)
                    {
                        float tk = dupa - k * 0.005f;
                        if (tk < k_PlecareCutit) break;
                        var q = Cutit(mana, lt, r, tk, false, lung);
                        if (!q.zboara) { are = false; continue; }
                        var v = Varf(q);
                        float f = 1f - k / 41f;
                        if (are)
                        {
                            var dv = v - prev;   // each piece reaches well into the next, so the ribbon runs on without gaps
                            Fir(Ia(EfecteLumina.Halou, k_Fata), prev - dv * 0.6f, v + dv * 0.6f, lung * Mathf.Lerp(0.04f, 0.12f, f),
                                new Color(k_Verde.r, k_Verde.g, k_Verde.b, 0.5f * f * q.alfa * efecte));
                        }
                        prev = v;
                        are = true;
                    }
                    if (c.zboara) Rotund(Ia(EfecteLumina.Halou, k_Fata), Varf(c), lung * 0.4f, new Color(k_Verde.r, k_Verde.g, k_Verde.b, 0.55f * c.alfa * efecte));
                    // drops of poison falling from its way
                    for (int j = 0; j < 5; j++)
                    {
                        float tj = k_PlecareCutit + (j + 0.5f) / 5f * (k_ZborCutit - k_PlecareCutit);
                        float s = dupa - tj;
                        if (s < 0f || s > 0.45f) continue;
                        var q = Cutit(mana, lt, r, tj, false, lung);
                        var p = Varf(q) + new Vector2(0f, -lt.inaltime * 1.4f * s * s - lt.inaltime * 0.05f * s);
                        Rotund(Ia(EfecteLumina.Scanteie, k_Fata), p, lung * 0.1f, new Color(k_Verde.r, k_Verde.g, k_Verde.b, 0.9f * (1f - s / 0.45f) * efecte));
                    }
                }

                if (c.infipt && CutitInfipt != null)
                {
                    // where it went in: a dark wound, then the knife, its front third hidden in him
                    float dt = dupa - zbor;
                    float rana = Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(dt / 0.08f));
                    Rotund(IaNormal(EfecteLumina.Halou, k_Peste), c.p, lung * 0.3f * rana, new Color(0.22f, 0.01f, 0.01f, 0.8f * efecte));
                    Rotund(IaNormal(EfecteLumina.Halou, k_Peste), c.p, lung * 0.14f * rana, new Color(0.12f, 0f, 0f, 0.95f * efecte));
                    var sr = IaNormal(CutitInfipt, k_Peste);
                    float kc = lung / sb.size.x;
                    sr.transform.position = new Vector3(c.p.x, c.p.y, 0f);
                    sr.transform.localScale = new Vector3(kc, kc, 1f);
                    sr.transform.localRotation = Quaternion.Euler(0f, 0f, c.unghi);
                    sr.color = new Color(1f, 1f, 1f, efecte);
                }
                else if (c.alfa > 0f)
                    Inalt(IaNormal(m_Ef.cutit, r.ratat || c.zboara ? k_Fata : k_Peste), c.p, lung * sb.size.y / sb.size.x, c.unghi, new Color(1f, 1f, 1f, c.alfa * efecte));

                // where it strikes: a quick glint, and for the poisoned one a green puff with motes rising from him
                float dupaT = dupa - zbor;
                if (dupaT < 0f || r.ratat) continue;
                var piept = Piept(lt);
                float fl = Mathf.Exp(-dupaT * 14f) * efecte;
                if (fl > 0.02f) Rotund(Ia(EfecteLumina.Halou, k_Peste), piept, lt.inaltime * 0.16f, new Color(1f, 0.95f, 0.85f, 0.6f * fl));
                if (otravit && !r.oprit)
                {
                    float pf = Mathf.Clamp01(dupaT / 0.12f) * Mathf.Clamp01((1.1f - dupaT) / 0.5f) * efecte;
                    Rotund(Ia(EfecteLumina.Halou, k_Fata), piept, lt.inaltime * Mathf.Lerp(0.3f, 0.65f, Mathf.Clamp01(dupaT / 0.5f)), new Color(k_Verde.r, k_Verde.g, k_Verde.b, 0.4f * pf));
                    for (int j = 0; j < 12; j++)
                    {
                        float z1 = Zar(i * 37 + j), z2 = Zar(i * 37 + j + 12), z3 = Zar(i * 37 + j + 24);
                        float s = dupaT - z3 * 0.35f;
                        float viata = 0.5f + 0.4f * z2;
                        if (s < 0f || s > viata) continue;
                        float u = s / viata;
                        var p = piept + new Vector2((z1 - 0.5f) * lt.latime * 0.45f + Mathf.Sin(u * 7f + j) * lt.latime * 0.03f, lt.inaltime * (u * 0.35f - 0.12f + 0.1f * z2));
                        Rotund(Ia(EfecteLumina.Scanteie, k_Fata), p, lt.inaltime * Mathf.Lerp(0.025f, 0.05f, z3), new Color(k_Verde.r, k_Verde.g, k_Verde.b, Mathf.Sin(u * Mathf.PI) * efecte));
                    }
                }
            }
        }

        /// <summary>
        /// Pas în umbră: dark smoke rises from the ground round him and wraps him (some behind him, some over him, thinner),
        /// on a dark pool spreading under his feet, while his image darkens (in <see cref="Lovitura"/>).
        /// </summary>
        void Umbra(Lovitura.Loc at, float dupa, float efecte)
        {
            if (dupa < -0.05f) return;
            float h = at.inaltime;
            var fum = new Color(0.05f, 0.045f, 0.075f, 1f);   // the pool on the ground
            // the wisps: a dark violet grey, those over him a little lighter, so they show on the dark fight behind
            var fumSpate = new Color(0.15f, 0.13f, 0.2f, 1f);
            var fumDeschis = new Color(0.25f, 0.22f, 0.31f, 1f);
            float jos = at.sus - h;
            // the pool of shadow under him
            float b = Mathf.Clamp01((dupa + 0.05f) / 0.35f) * efecte;
            var pool = IaNormal(EfecteLumina.Halou, k_Spate);
            var hb = EfecteLumina.Halou.bounds.size;
            pool.transform.position = new Vector3(at.centru.x, jos + h * 0.04f, 0f);
            pool.transform.localScale = new Vector3(at.latime * 1.5f / hb.x, h * 0.16f / hb.y, 1f);
            pool.color = new Color(fum.r, fum.g, fum.b, 0.65f * b);
            for (int j = 0; j < 30; j++)
            {
                float z1 = Zar(j), z2 = Zar(j + 30), z3 = Zar(j + 60);
                float s = dupa + 0.05f - z3 * 0.5f;
                float viata = 0.8f + 0.5f * z2;
                if (s < 0f || s > viata) continue;
                float u = s / viata;
                bool inFata = j % 2 == 0;
                // from the ground, rising and curling round him, growing and thinning
                float x = at.centru.x + (z1 - 0.5f) * at.latime * 1.1f + Mathf.Sin(u * 4f + j) * at.latime * 0.1f;
                float y = jos + h * (0.04f + u * Mathf.Lerp(0.5f, 1f, z2));
                float d = h * Mathf.Lerp(0.2f, 0.55f, u) * Mathf.Lerp(0.8f, 1.2f, z3);
                float a = Mathf.Sin(u * Mathf.PI) * (inFata ? 0.45f : 0.85f) * efecte;
                var cf = inFata ? fumDeschis : fumSpate;
                if (m_Ef.fum != null)
                {
                    // a wisp of the generated smoke, rising from its foot, leaning as it sways, stretching as it goes up
                    var sr = IaNormal(m_Ef.fum, inFata ? k_Fata : k_Spate);
                    var fb = m_Ef.fum.bounds.size;
                    float hf = d * Mathf.Lerp(1.6f, 2.4f, u), k = hf / fb.y;
                    float ung = Mathf.Cos(u * 3f + j) * 14f + (z1 - 0.5f) * 30f;
                    sr.flipX = z2 > 0.5f;
                    var jos2 = new Vector2(x, y - d * 0.6f);   // its foot, low by him
                    sr.transform.localRotation = Quaternion.Euler(0f, 0f, ung);
                    sr.transform.localScale = new Vector3(k * Mathf.Lerp(1.6f, 2.1f, u), k, 1f);   // wider than the thin wisp it was
                    sr.transform.position = jos2 + (Vector2)(Quaternion.Euler(0f, 0f, ung) * new Vector3(0f, hf * 0.5f, 0f));
                    sr.color = new Color(cf.r, cf.g, cf.b, Mathf.Min(1f, a * 1.25f));
                }
                else
                {
                    // without it: a soft wisp, taller than wide, leaning as it sways, thinner as it rises
                    var sr = IaNormal(EfecteLumina.Halou, inFata ? k_Fata : k_Spate);
                    sr.transform.position = new Vector3(x, y, 0f);
                    sr.transform.localScale = new Vector3(d * Mathf.Lerp(0.75f, 0.4f, u) / hb.x, d * Mathf.Lerp(1.1f, 1.7f, u) / hb.y, 1f);
                    sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Cos(u * 4f + j) * 18f);
                    sr.color = new Color(cf.r, cf.g, cf.b, a);
                }
            }
        }

        /// <summary>A pooled renderer drawing an ordinary picture (not light): the glaive, the sign.</summary>
        SpriteRenderer IaNormal(Sprite s, int ordine)
        {
            var sr = Ia(s, ordine);
            if (m_Ef.neluminat != null) sr.sharedMaterial = m_Ef.neluminat;
            return sr;
        }

        static Sprite s_Zgarietura;
        /// <summary>A claw's slash (128×16), drawn in code, white: a thin bright core, tapering at both ends.</summary>
        static Sprite Zgarietura
        {
            get
            {
                if (s_Zgarietura != null) return s_Zgarietura;
                const int w = 128, h = 16;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Zgarietura", wrapMode = TextureWrapMode.Clamp };
                var px = new Color32[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float fx = (x + 0.5f) / w, fy = Mathf.Abs((y + 0.5f) / h * 2f - 1f);
                        float lat = Mathf.Sin(fx * Mathf.PI);                       // thin at both ends
                        float a = Mathf.Clamp01(1f - fy / Mathf.Max(0.05f, lat)) * Mathf.Pow(lat, 0.6f);
                        px[y * w + x] = new Color32(255, 255, 255, (byte)(255 * a * a));
                    }
                tex.SetPixels32(px);
                tex.Apply();
                return s_Zgarietura = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        /// <summary>When the hammer falls on the armour: three quick blows, as on the anvil.</summary>
        static readonly float[] k_Batai = { 0f, 0.24f, 0.46f };

        /// <summary>A glint on the smith's hammer at each blow (where <see cref="Abilitate.palme"/> puts the hammer).</summary>
        void Ciocan(Lovitura.Loc at, float dupa, float efecte)
        {
            if (m_A.palme == null || m_A.palme.Length == 0) return;
            var p = Punct(at, m_A.palme[0]);
            foreach (float b in k_Batai)
            {
                float t = dupa - b;
                if (t < 0f || t > 0.2f) continue;
                float a = Mathf.Exp(-t * 16f) * efecte;
                Rotund(Ia(EfecteLumina.Halou, k_Fata), p, at.inaltime * 0.12f, new Color(1f, 0.75f, 0.4f, 0.8f * a));
            }
        }

        /// <summary>
        /// Forge sparks on the comrade whose armour is beaten straight: at each blow a hot flash on his chest and a spray of
        /// sparks flying off it, short streaks that fall away, yellow-white cooling to orange; then the mended armour
        /// gleams a little, cold, like fresh steel.
        /// </summary>
        void Fierar(Lovitura.Loc lt, float dupa, float efecte, int k)
        {
            var c = Piept(lt) + new Vector2(-m_Sens * lt.latime * 0.06f, -lt.inaltime * 0.02f);
            for (int bi = 0; bi < k_Batai.Length; bi++)
            {
                float t = dupa - k_Batai[bi];
                if (t < 0f) continue;
                float fl = Mathf.Exp(-t * 14f) * efecte;
                if (fl > 0.01f) Rotund(Ia(EfecteLumina.Halou, k_Fata), c, lt.inaltime * 0.3f, new Color(1f, 0.82f, 0.5f, 0.85f * fl));
                for (int j = 0; j < 15; j++)
                {
                    int z = k * 97 + bi * 31 + j;
                    float z1 = Zar(z), z2 = Zar(z + 11), z3 = Zar(z + 22);
                    float viata = Mathf.Lerp(0.3f, 0.6f, z2);
                    if (t > viata) continue;
                    float ung = Mathf.Lerp(15f, 165f, z1) * Mathf.Deg2Rad;   // up and out, mostly
                    var vit = new Vector2(Mathf.Cos(ung) * (0.6f + 0.4f * z3), Mathf.Sin(ung)) * lt.inaltime * Mathf.Lerp(0.7f, 1.45f, z3);
                    var p = c + vit * t + new Vector2(0f, -lt.inaltime * 1.9f * t * t);
                    var v = vit + new Vector2(0f, -lt.inaltime * 3.8f * t);
                    float u = t / viata;
                    float a = (1f - u) * efecte;
                    var sr = Ia(EfecteLumina.Scanteie, k_Fata);
                    var sb = EfecteLumina.Scanteie.bounds;
                    float lung = lt.inaltime * Mathf.Lerp(0.07f, 0.13f, z1) * (1f - 0.5f * u), gros = lt.inaltime * 0.024f;
                    sr.transform.position = p;
                    sr.transform.localScale = new Vector3(lung / sb.size.x, gros / sb.size.y, 1f);
                    sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg);
                    sr.color = Color.Lerp(new Color(1f, 0.95f, 0.75f, a), new Color(1f, 0.5f, 0.15f, a), u);
                }
            }
            // the mended armour gleams, cold
            float rece = Mathf.Clamp01((dupa - 0.5f) / 0.2f) * Mathf.Clamp01((1.3f - dupa) / 0.4f) * efecte;
            if (rece > 0f) Rotund(Ia(EfecteLumina.Halou, k_Fata), c, lt.inaltime * 0.5f, new Color(0.7f, 0.82f, 1f, 0.28f * rece));
        }

        void Sparge(Lovitura.Loc lt, float dupa, float efecte, int k)
        {
            if (m_Ef.scut == null) return;
            var c = new Vector2(lt.centru.x - m_Sens * lt.latime * 0.4f, lt.sus - lt.inaltime * 0.5f);   // between him and the striker
            float h = lt.inaltime * k_ScutH;
            bool spreStanga = m_Sens > 0f;   // its bright rim towards the striker
            if (dupa < 0.03f)
            {
                var s0 = Ia(m_Ef.scut, k_Fata);
                s0.flipX = spreStanga;
                Inalt(s0, c, h, 0f, k_ScutCuloare * new Color(1f, 1f, 1f, 0.5f * efecte));
                return;
            }
            // the blow lands on it: a flash, the shield's light going out, and shards of light flying apart
            float t = dupa - 0.03f;
            Rotund(Ia(EfecteLumina.Halou, k_Fata), c, h * 1.2f, new Color(1f, 0.92f, 0.75f, 0.9f * Mathf.Exp(-t * 7f) * efecte));
            var s1 = Ia(m_Ef.scut, k_Fata);
            s1.flipX = spreStanga;
            Inalt(s1, c, h * (1f + 0.25f * t), 0f, k_ScutCuloare * new Color(1f, 1f, 1f, 0.4f * Mathf.Clamp01(1f - t / 0.18f) * efecte));
            for (int j = 0; j < 22; j++)
            {
                float z1 = Zar(k * 23 + j), z2 = Zar(k * 23 + j + 22), z3 = Zar(k * 23 + j + 44);
                float ung = (z1 * 360f) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(ung) * 0.8f + m_Sens * 0.5f, Mathf.Sin(ung));
                var o = new Vector2(Mathf.Cos(ung) * h * 0.3f * z2, Mathf.Sin(ung) * h * 0.45f * z2);   // from all over the shield
                var vit = dir * lt.inaltime * Mathf.Lerp(0.5f, 1.4f, z3);
                var p = c + o + vit * t + new Vector2(0f, -lt.inaltime * 0.8f * t * t);
                var v = vit + new Vector2(0f, -lt.inaltime * 1.6f * t);
                float a = Mathf.Clamp01(1f - t / Mathf.Lerp(0.45f, 0.8f, z2)) * efecte;
                if (a <= 0f) continue;
                // a glint stretched along its flight: a shard of light
                var sr = Ia(EfecteLumina.Scanteie, k_Fata);
                var sb = EfecteLumina.Scanteie.bounds;
                float lung = lt.inaltime * Mathf.Lerp(0.07f, 0.15f, z1), gros = lt.inaltime * Mathf.Lerp(0.02f, 0.04f, z3);
                sr.transform.position = p;
                sr.transform.localScale = new Vector3(lung / sb.size.x, gros / sb.size.y, 1f);
                sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg);
                sr.color = new Color(1f, Mathf.Lerp(0.8f, 0.95f, z2), Mathf.Lerp(0.5f, 0.8f, z1), a);
            }
        }

        /// <summary>Sparks rising round a figure, swaying, each in its own time.</summary>
        void Scantei(Lovitura.Loc lt, float dupa, float efecte, int k, int cate, Color c, float durata, float marime = 1f)
        {
            for (int j = 0; j < cate; j++)
            {
                float z1 = Zar(k * 41 + j), z2 = Zar(k * 41 + j + 20), z3 = Zar(k * 41 + j + 40);
                float t = dupa - z2 * durata * 0.6f;
                float viata = 0.55f + 0.35f * z3;
                if (t < 0f || t > viata) continue;
                float u = t / viata;
                var p = new Vector2(lt.centru.x + (z1 - 0.5f) * lt.latime * 0.55f + Mathf.Sin(u * 6f + j) * lt.latime * 0.03f,
                                    lt.sus - lt.inaltime * Mathf.Lerp(0.85f, 0.1f, u * (0.7f + 0.3f * z3)));
                Rotund(Ia(EfecteLumina.Scanteie, k_Fata), p, lt.inaltime * Mathf.Lerp(0.022f, 0.045f, z3) * marime, new Color(c.r, c.g, c.b, Mathf.Sin(u * Mathf.PI) * efecte));
            }
        }

        // ---------------------------------------------------------------- helpers

        float Zar(int i) => m_Zar[((i % m_Zar.Length) + m_Zar.Length) % m_Zar.Length];

        SpriteRenderer Ia(Sprite s, int ordine)
        {
            SpriteRenderer sr;
            if (m_N < m_Pool.Count) sr = m_Pool[m_N];
            else
            {
                sr = m_Nou(ordine, m_Ef.lumina);
                m_Pool.Add(sr);
            }
            m_N++;
            sr.sprite = s;
            sr.sharedMaterial = m_Ef.lumina;
            sr.sortingOrder = ordine;
            sr.flipX = false;
            sr.transform.localRotation = Quaternion.identity;
            sr.enabled = true;
            return sr;
        }

        /// <summary>A point of a strike image, from its fractions (from the left and from the top; mirrored for one facing left).</summary>
        Vector2 Punct(Lovitura.Loc l, Vector2 f) =>
            new Vector2(l.centru.x - l.latime * 0.5f + (m_Sens > 0f ? f.x : 1f - f.x) * l.latime, l.sus - f.y * l.inaltime);

        static Vector2 Piept(Lovitura.Loc l) => l.piept != Vector2.zero ? l.piept : new Vector2(l.centru.x, l.sus - l.inaltime * 0.33f);
        static Vector2 Cap(Lovitura.Loc l) => new Vector2(l.centru.x, l.sus - l.inaltime * 0.11f);

        /// <summary>A sprite as wide as <paramref name="d"/> (square scale), turned by <paramref name="unghi"/>.</summary>
        static void Rotund(SpriteRenderer sr, Vector2 p, float d, Color c, float unghi = 0f)
        {
            var sb = sr.sprite.bounds;
            float k = d / Mathf.Max(sb.size.x, sb.size.y);
            sr.transform.position = new Vector3(p.x - sb.center.x * k, p.y - sb.center.y * k, 0f);
            sr.transform.localScale = new Vector3(k, k, 1f);
            sr.transform.localRotation = Quaternion.Euler(0f, 0f, unghi);
            sr.color = c;
        }

        /// <summary>A sprite as tall as <paramref name="h"/>, centred at <paramref name="p"/>.</summary>
        static void Inalt(SpriteRenderer sr, Vector2 p, float h, float unghi, Color c)
        {
            var sb = sr.sprite.bounds;
            float k = h / sb.size.y;
            sr.transform.position = new Vector3(p.x, p.y, 0f);
            sr.transform.localScale = new Vector3(k, k, 1f);
            sr.transform.localRotation = Quaternion.Euler(0f, 0f, unghi);
            sr.color = c;
        }

        /// <summary>A horizontal light image stretched from <paramref name="de"/> to <paramref name="la"/>, <paramref name="gros"/> thick.</summary>
        static void Fir(SpriteRenderer sr, Vector2 de, Vector2 la, float gros, Color c)
        {
            var d = la - de;
            float lung = d.magnitude;
            if (lung < 0.01f) { sr.enabled = false; return; }
            var sb = sr.sprite.bounds;
            sr.transform.position = (de + la) * 0.5f;
            sr.transform.localScale = new Vector3(lung / sb.size.x, gros / sb.size.y, 1f);
            sr.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            sr.color = c;
        }
    }
}
