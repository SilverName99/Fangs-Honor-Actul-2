using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// What shows round a fighter on the field, besides him (added by <see cref="LuptaPeRunde"/>): his shield of light,
    /// in front of him and flickering, while he has <see cref="Efect.ScutLumina"/> (thin and faint in its last round, if it has a term); the
    /// small "blinded" sign over his head while he has <see cref="Efect.Orbit"/>; and him fallen. A fallen comrade stays on the field till the fight
    /// ends (decided by the author): his drawing on the bones fades into his "fallen" image, lying where he stood, which
    /// breathes slowly, in code, without bones (proposed by Claude). Raised by Vindecarea, a ray of light falls on him
    /// and he stands again. Also the burnt marks the rays leave on the ground (<see cref="Arsura"/>).
    /// </summary>
    public class SemnePeCamp : MonoBehaviour
    {
        InLupta m_L;
        SpriteRenderer m_Scut, m_ScutHalou, m_Orbit, m_OrbitHalou, m_ImgCazut, m_Raza, m_Zid, m_Vanat, m_VanatMargine, m_VanatHalou;
        readonly SpriteRenderer[] m_ZidScantei = new SpriteRenderer[4];
        AsezareLupta m_Asezare;
        readonly List<SpriteRenderer> m_Corp = new List<SpriteRenderer>();
        readonly List<Color> m_Culori = new List<Color>();
        Bounds m_InPicioare;          // his box standing, from his position (measured as the fight starts)
        bool m_Masurat;
        float m_Cazut;                // 0 standing .. 1 lying
        float m_Faza;
        float m_ScutSlab;             // 0 the shield whole .. 1 in its last round

        /// <summary>True while he lies fallen (or is falling).</summary>
        public bool EsteCazut { get; private set; }

        /// <summary>How much the fallen image shows (a body moved to the back of the line fades out and in again).</summary>
        public float Vizibil { get; set; } = 1f;

        void Start()
        {
            m_L = GetComponent<InLupta>();
            m_Faza = Random.value * 10f;
            foreach (var r in GetComponentsInChildren<SpriteRenderer>(true))
                if (InLupta.AlLui(r)) m_Corp.Add(r);
            m_Culori.Clear();   // his own colours, before any tint (poison, shadow)
            foreach (var r in m_Corp) m_Culori.Add(r != null ? r.color : Color.white);
            Masoara();
            if (m_L.Are(Efect.Ceata)) m_Nuanta.a = k_InCeata;   // he comes out of the fog, he does not fade into it
        }

        const float k_InCeata = 0.48f;   // how much is seen of one lost in the fog (0.36 at first: over the morning's own fog the one in front was hardly there)

        Color m_Nuanta = Color.white;   // the tint on him now: green while poisoned, faded and dark in the shadows, hardly there in the fog
        bool m_Nuantat;
        readonly SpriteRenderer[] m_Bule = new SpriteRenderer[4];
        SpriteRenderer m_Balta;

        /// <summary>
        /// Poisoned (Finn's Cuțitul otrăvit): a sickly green tint on him, breathing slowly, with a few green motes rising
        /// off him, while it lasts. In the shadows (Pas în umbră): faded and dark till his next turn. Lost in the fog (the fog
        /// wolf): about half of him is seen, coming and going slowly. Eased in and out.
        /// </summary>
        void Nuanta(float t, Bounds b, EfecteLumina ef, bool vazut)
        {
            if (!m_L.Viu || EsteCazut || m_Cazut > 0f)   // falling or fading away: that has its own colours
            {
                m_Nuanta = Color.white;
                m_Nuantat = false;
                foreach (var g in m_Bule) if (g != null) g.enabled = false;
                if (m_Balta != null) m_Balta.enabled = false;
                return;
            }
            bool otravit = m_L.Are(Efect.Otrava);
            var tinta = Color.white;
            if (otravit) tinta *= Color.Lerp(new Color(0.8f, 1f, 0.6f, 1f), new Color(0.66f, 0.94f, 0.46f, 1f), 0.5f + 0.5f * Mathf.Sin(t * 2.4f));
            // in the shadows: dark and only a little see-through (more would show the seams between his pieces)
            bool umbra = m_L.Are(Efect.Umbra);
            if (umbra) tinta *= new Color(0.56f, 0.56f, 0.68f, 0.9f);   // a little more visible than at first (asked by the author)
            // (he is a single drawing, not pieces: no seams show through)
            if (m_L.Are(Efect.Ceata)) tinta.a *= k_InCeata + 0.05f * Mathf.Sin(t * 0.9f);
            m_Nuanta = Color.Lerp(m_Nuanta, tinta, 1f - Mathf.Exp(-Time.deltaTime * 5f));
            float dif = Mathf.Abs(m_Nuanta.r - 1f) + Mathf.Abs(m_Nuanta.g - 1f) + Mathf.Abs(m_Nuanta.b - 1f) + Mathf.Abs(m_Nuanta.a - 1f);
            if (dif < 0.004f && tinta == Color.white) m_Nuanta = Color.white;
            if (m_Nuanta != Color.white || m_Nuantat)
            {
                for (int i = 0; i < m_Corp.Count && i < m_Culori.Count; i++)
                    if (m_Corp[i] != null) m_Corp[i].color = m_Culori[i] * m_Nuanta;
                m_Nuantat = m_Nuanta != Color.white;
            }

            // in the shadows: a pool of shadow on the ground under him
            if (umbra && vazut && m_Balta == null) m_Balta = PePamant("Umbra: balta", EfecteLumina.Halou, ef.neluminat);
            if (m_Balta != null)
            {
                float u = 1f - Mathf.Abs(m_Nuanta.a - 0.9f) / 0.1f;   // with his fading in and out
                m_Balta.enabled = vazut && u > 0.02f && (umbra || m_Nuantat);
                if (m_Balta.enabled)
                {
                    var hb = EfecteLumina.Halou.bounds.size;
                    m_Balta.transform.position = new Vector3(b.center.x, b.min.y + b.size.y * 0.02f, 0f);
                    m_Balta.transform.localScale = new Vector3(b.size.x * 1.6f / hb.x, b.size.y * 0.12f / hb.y, 1f);
                    m_Balta.color = new Color(0.03f, 0.02f, 0.05f, 0.6f * Mathf.Clamp01(u) * (1f + 0.06f * Mathf.Sin(t * 1.7f)));
                }
            }

            // the green motes, rising slowly off the poisoned one and fading
            bool bule = otravit && vazut;
            if (bule && m_Bule[0] == null)
                for (int i = 0; i < m_Bule.Length; i++) m_Bule[i] = Nou("Otrava: bula", EfecteLumina.Scanteie, ef.lumina, 75);
            if (m_Bule[0] == null) return;
            float h = b.size.y;
            for (int i = 0; i < m_Bule.Length; i++)
            {
                var g = m_Bule[i];
                g.enabled = bule;
                if (!bule) continue;
                float u = Mathf.Repeat(t * 0.35f + i / (float)m_Bule.Length + 0.13f * i * i, 1f);
                float x = b.center.x + (Mathf.Repeat(i * 0.618f, 1f) - 0.5f) * b.size.x * 0.5f + Mathf.Sin(u * 6f + i) * b.size.x * 0.04f;
                g.transform.position = new Vector3(x, b.min.y + h * Mathf.Lerp(0.35f, 0.95f, u), 0f);
                float k = h * 0.035f / EfecteLumina.Scanteie.bounds.size.y;
                g.transform.localScale = new Vector3(k, k, 1f);
                var c = LuptaPeRunde.CuloareOtrava;
                g.color = new Color(c.r, c.g, c.b, 0.8f * Mathf.Sin(u * Mathf.PI));
            }
        }

        void Masoara()
        {
            if (m_Masurat || m_L == null) return;
            var b = m_L.Margini();
            b.center -= transform.position;
            m_InPicioare = b;
            m_Masurat = true;
        }

        /// <summary>His box standing, where he is now.</summary>
        Bounds InPicioare
        {
            get
            {
                var b = m_InPicioare;
                b.center += transform.position;
                return b;
            }
        }

        /// <summary>How much of him is seen now (1: whole): the glow round him makes up for the rest.</summary>
        public float CatSeVede => Mathf.Clamp(m_Nuanta.a, 0.2f, 1f);

        /// <summary>Whether he is drawn now (the strike hides the fighters it shows big).</summary>
        bool Vazut()
        {
            if (m_Cazut >= 1f) return m_ImgCazut != null && m_ImgCazut.enabled;
            foreach (var r in m_Corp) if (r != null && r.enabled) return true;
            return false;
        }

        /// <summary>A sign of what is on him: by its name it does not count as a picture of him (<see cref="InLupta.AlLui"/>).</summary>
        SpriteRenderer Nou(string nume, Sprite s, Material m, int ordine) => PeEl("Semn: " + nume, s, m, ordine);

        SpriteRenderer PeEl(string nume, Sprite s, Material m, int ordine)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            if (m != null) sr.sharedMaterial = m;
            sr.sortingOrder = ordine;   // inside his sorting group
            sr.enabled = false;
            return sr;
        }

        /// <summary>A sign outside his sorting group (on the ground, under all the fighters): Zidul's line.</summary>
        SpriteRenderer PePamant(string nume, Sprite s, Material m)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(transform.parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            if (m != null) sr.sharedMaterial = m;
            sr.sortingOrder = -10;   // over the road (-20), under the fighters
            sr.enabled = false;
            return sr;
        }

        void OnDisable()
        {
            if (m_Zid != null) m_Zid.enabled = false;
            foreach (var g in m_ZidScantei) if (g != null) g.enabled = false;
            if (m_Balta != null) m_Balta.enabled = false;
        }

        void OnDestroy()
        {
            if (m_Zid != null) Destroy(m_Zid.gameObject);
            foreach (var g in m_ZidScantei) if (g != null) Destroy(g.gameObject);
            if (m_Balta != null) Destroy(m_Balta.gameObject);
        }

        void LateUpdate()
        {
            if (m_L == null) return;
            var ef = EfecteLumina.Toate;
            if (ef == null) return;
            Masoara();
            bool vazut = Vazut();
            var b = InPicioare;
            float h = b.size.y;
            float t = Time.time + m_Faza;
            float fata = m_L.aliat ? 1f : -1f;   // the side facing the foes
            Nuanta(t, b, ef, vazut);
            ArataPoza(t, b);

            // the shield of light, in front of him, breathing a little and flickering; if it has a term, in its last round thinner and
            // see-through (it always flickers, so that could not say it)
            var alScutului = m_L.stari.Find(s => s.efect == Efect.ScutLumina);
            bool scut = vazut && m_L.Viu && alScutului != null && ef.scut != null;
            m_ScutSlab = alScutului == null ? 0f : Mathf.MoveTowards(m_ScutSlab, alScutului.runde <= 1 ? 1f : 0f, Time.deltaTime * 1.5f);
            if (scut && m_Scut == null)
            {
                m_ScutHalou = Nou("Scutul de lumina: halou", EfecteLumina.Halou, ef.lumina, 60);
                m_Scut = Nou("Scutul de lumina", ef.scut, ef.lumina, 61);
            }
            if (m_Scut != null)
            {
                m_Scut.enabled = m_ScutHalou.enabled = scut;
                if (scut)
                {
                    float k = h * LuminaInLovitura.k_ScutH / ef.scut.bounds.size.y * (1f + 0.012f * Mathf.Sin(t * 2.1f));
                    m_Scut.flipX = fata < 0f;   // the author's shield has its bright rim to the right: towards the foes
                    var p = new Vector3(b.center.x + fata * b.size.x * 0.36f, b.min.y + h * 0.5f, 0f);
                    m_Scut.transform.position = p;
                    m_Scut.transform.localScale = new Vector3(k * (1f - 0.4f * m_ScutSlab), k, 1f);
                    float a = 0.32f + 0.05f * Mathf.Sin(t * 3.3f) + 0.03f * Mathf.Sin(t * 11.7f) + 0.03f * Mathf.PerlinNoise(t * 4f, 0.3f);
                    float cat = 1f - 0.5f * m_ScutSlab;
                    m_Scut.color = LuminaInLovitura.k_ScutCuloare * new Color(1f, 1f, 1f, a * cat);
                    float kh = h * 0.9f / EfecteLumina.Halou.bounds.size.y;
                    m_ScutHalou.transform.position = p;
                    m_ScutHalou.transform.localScale = new Vector3(kh * 0.8f, kh, 1f);
                    m_ScutHalou.color = new Color(1f, 0.7f, 0.35f, (0.12f + 0.03f * Mathf.Sin(t * 3.3f)) * cat);
                }
            }

            // the small blinded sign over his head, bobbing, in a soft glow
            bool orbit = vazut && m_L.Viu && m_L.Are(Efect.Orbit) && ef.orbit != null;
            if (orbit && m_Orbit == null)
            {
                m_OrbitHalou = Nou("Orbit: halou", EfecteLumina.Halou, ef.lumina, 70);
                m_Orbit = Nou("Orbit", ef.orbit, ef.neluminat, 71);
            }
            if (m_Orbit != null)
            {
                m_Orbit.enabled = m_OrbitHalou.enabled = orbit;
                if (orbit)
                {
                    float w = Mathf.Clamp(h * 0.16f, 0.6f, 1.1f);
                    var p = new Vector3(b.center.x, b.max.y + MaiInalt + w * 0.75f + 0.08f * Mathf.Sin(t * 2.6f), 0f);
                    float k = w / ef.orbit.bounds.size.x;
                    m_Orbit.transform.position = p;
                    m_Orbit.transform.localScale = new Vector3(k, k, 1f);
                    m_Orbit.color = Color.white;
                    float kh = w * 2.2f / EfecteLumina.Halou.bounds.size.x;
                    m_OrbitHalou.transform.position = p;
                    m_OrbitHalou.transform.localScale = new Vector3(kh, kh, 1f);
                    m_OrbitHalou.color = new Color(1f, 0.9f, 0.65f, 0.3f + 0.08f * Mathf.Sin(t * 5f));
                }
            }

            // the hunter's sign (Kaia's Semnul vânătoarei, asked by the author): the red crosshair over his head, turning
            // slowly, with a dark edge and a red glow; over the blinded sign if he has both
            bool vanat = vazut && m_L.Viu && m_L.Are(Efect.Vanat) && ef.semn != null;
            if (vanat && m_Vanat == null)
            {
                m_VanatHalou = Nou("Vanat: halou", EfecteLumina.Halou, ef.lumina, 72);
                m_VanatMargine = Nou("Vanat: margine", ef.semn, ef.neluminat, 73);
                m_Vanat = Nou("Vanat", ef.semn, ef.neluminat, 74);
            }
            if (m_Vanat != null)
            {
                m_Vanat.enabled = m_VanatMargine.enabled = m_VanatHalou.enabled = vanat;
                if (vanat)
                {
                    float w = Mathf.Clamp(h * 0.2f, 0.75f, 1.3f);
                    float sus = orbit ? Mathf.Clamp(h * 0.16f, 0.6f, 1.1f) * 1.6f : 0f;
                    var p = new Vector3(b.center.x, b.max.y + MaiInalt + w * 0.7f + sus + 0.06f * Mathf.Sin(t * 2.2f), 0f);
                    float k = w / ef.semn.bounds.size.x * (1f + 0.04f * Mathf.Sin(t * 4f));
                    var rot = Quaternion.Euler(0f, 0f, t * 25f);
                    m_Vanat.transform.SetPositionAndRotation(p, rot);
                    m_Vanat.transform.localScale = new Vector3(k, k, 1f);
                    m_Vanat.color = new Color(0.95f, 0.18f, 0.1f, 1f);
                    m_VanatMargine.transform.SetPositionAndRotation(p, rot);
                    m_VanatMargine.transform.localScale = new Vector3(k * 1.1f, k * 1.1f, 1f);
                    m_VanatMargine.color = new Color(0.1f, 0.02f, 0.02f, 0.75f);
                    float kh = w * 2f / EfecteLumina.Halou.bounds.size.x;
                    m_VanatHalou.transform.position = p;
                    m_VanatHalou.transform.localScale = new Vector3(kh, kh, 1f);
                    m_VanatHalou.color = new Color(1f, 0.25f, 0.12f, 0.28f + 0.07f * Mathf.Sin(t * 4f));
                }
            }

            // Zidul (Bram): while the wall stands, a low warm glow on the ground along his line, from him back under the
            // ones he shelters, with a few glints running along it
            bool zid = vazut && m_L.Viu && m_L.Are(Efect.Zid);
            if (zid && m_Zid == null)
            {
                m_Zid = PePamant("Zidul: linia aparata", EfecteLumina.Halou, ef.lumina);
                for (int i = 0; i < m_ZidScantei.Length; i++) m_ZidScantei[i] = PePamant("Zidul: sclipire", EfecteLumina.Scanteie, ef.lumina);
            }
            if (m_Zid != null)
            {
                m_Zid.enabled = zid;
                foreach (var g in m_ZidScantei) g.enabled = zid;
                if (zid)
                {
                    if (m_Asezare == null) m_Asezare = FindAnyObjectByType<AsezareLupta>();
                    float spate = -fata;
                    float x0 = b.center.x - spate * b.extents.x * 0.15f;
                    float x1 = b.center.x + spate * b.size.x * 1.3f;   // a little way back even with nobody there
                    foreach (var o in ReguliLupta.InSpateleZidului(m_L, m_Asezare))
                    {
                        var ob = o.Margini();
                        float xe = ob.center.x + spate * ob.extents.x * 1.1f;   // on under him, past his back
                        if (spate * (xe - x1) > 0f) x1 = xe;
                    }
                    float y = b.min.y + h * 0.015f, lung = Mathf.Abs(x1 - x0);
                    var hb = EfecteLumina.Halou.bounds.size;
                    m_Zid.transform.position = new Vector3((x0 + x1) * 0.5f, y, 0f);
                    m_Zid.transform.localScale = new Vector3(lung * 1.35f / hb.x, h * 0.07f / hb.y, 1f);
                    m_Zid.color = new Color(1f, 0.78f, 0.45f, 0.32f + 0.06f * Mathf.Sin(t * 2.2f));
                    var sb = EfecteLumina.Scanteie.bounds.size;
                    for (int i = 0; i < m_ZidScantei.Length; i++)
                    {
                        float u = Mathf.Repeat(t * 0.3f + i / (float)m_ZidScantei.Length, 1f);
                        var g = m_ZidScantei[i];
                        g.transform.position = new Vector3(Mathf.Lerp(x0, x1, u), y + h * 0.004f, 0f);
                        float k = h * 0.035f / sb.y;
                        g.transform.localScale = new Vector3(k * 2.2f, k, 1f);
                        g.color = new Color(1f, 0.9f, 0.65f, 0.75f * Mathf.Sin(u * Mathf.PI));
                    }
                }
            }

            // fallen: his image lying where he stood, breathing slowly (the chest rises: the image grows a little upwards)
            if (m_ImgCazut != null && m_ImgCazut.enabled)
            {
                var sb = m_ImgCazut.sprite.bounds;
                float hc = h * Parte();
                float k = hc / sb.size.y;
                float resp = Mathf.Sin(t * Mathf.PI * 2f / 3.8f);
                float ky = k * (1f + 0.014f * resp), kx = k * (1f - 0.003f * resp);
                float jos = b.min.y - hc * 0.02f;
                // (each fallen image is drawn on the side he fights from, a foe's facing left and lit from the left: none is mirrored)
                m_ImgCazut.transform.position = new Vector3(b.center.x - sb.center.x * kx, jos + sb.size.y * ky * 0.5f - sb.center.y * ky, 0f);
                m_ImgCazut.transform.localScale = new Vector3(kx, ky, 1f);
                m_ImgCazut.color = new Color(1f, 1f, 1f, Mathf.Clamp01(m_Cazut) * Vizibil);
            }
        }

        float Parte()
        {
            var im = m_L != null && m_L.imagini != null ? m_L.imagini.cazut : null;
            return im != null && im.parte > 0f ? im.parte : 0.35f;
        }

        /// <summary>He falls: his drawing fades into his fallen image, lying where he stood.</summary>
        public IEnumerator Cade()
        {
            if (EsteCazut) yield break;
            Masoara();
            EsteCazut = true;
            // from what is seen of him now: his own drawing or another one in its place, whole or lost in the fog
            float corp = m_Corp.Count > 0 && m_Corp[0] != null && m_Culori[0].a > 0f ? m_Corp[0].color.a / m_Culori[0].a : 1f;
            float poza = m_Poza != null && m_Poza.enabled ? m_Poza.color.a : 0f;
            m_PozaCeruta = false;
            m_PozaCat = 0f;
            var im = m_L != null && m_L.imagini != null ? m_L.imagini.cazut : null;
            if (im == null || im.sprite == null)
            {
                // no fallen image: he fades away, as before
                yield return Estompeaza(1f, 0f, 0.7f);
                foreach (var r in m_Corp) if (r != null) r.enabled = false;
                yield break;
            }
            if (m_ImgCazut == null)
            {
                var mat = m_Corp.Count > 0 && m_Corp[0] != null ? m_Corp[0].sharedMaterial : null;   // lit like his drawing
                m_ImgCazut = PeEl("Cazut", im.sprite, mat, 0);   // him, not a sign: lying, it is all there is of him to click
            }
            m_Cazut = 0f;
            m_ImgCazut.enabled = true;
            m_ImgCazut.color = new Color(1f, 1f, 1f, 0f);
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / 0.7f);
                SetCorp((1f - u) * corp);
                if (m_Poza != null) m_Poza.color = new Color(1f, 1f, 1f, (1f - u) * poza);
                m_Cazut = u;
                yield return null;
            }
            m_Cazut = 1f;
            if (m_Poza != null) m_Poza.enabled = false;
            SetCorp(1f);
            foreach (var r in m_Corp) if (r != null) r.enabled = false;   // out of his box, so the lying image is his place
        }

        /// <summary>Raised (Vindecarea): a ray of light falls on him and he stands again.</summary>
        public IEnumerator Ridica()
        {
            if (!EsteCazut) yield break;
            var ef = EfecteLumina.Toate;
            var b = InPicioare;
            var cam = Camera.main;
            if (ef != null && ef.raza != null && cam != null)
            {
                if (m_Raza == null) m_Raza = Nou("Raza: ridicarea", ef.raza, ef.lumina, 200);
                m_Raza.enabled = true;
            }
            foreach (var r in m_Corp) if (r != null) r.enabled = true;
            SetCorp(0f, false);
            float sus = cam != null ? cam.transform.position.y + cam.orthographicSize + 1f : b.max.y + 10f;
            const float durata = 1.1f;
            for (float t = 0f; t < durata; t += Time.deltaTime)
            {
                float u = t / durata;
                if (m_Raza != null)
                {
                    float coboara = Mathf.Clamp01(t / 0.2f), jos = Mathf.Lerp(sus, b.min.y, coboara);
                    float lung = sus - jos, lat = b.size.y * 0.75f;
                    var sb = m_Raza.sprite.bounds;
                    m_Raza.transform.position = new Vector3(b.center.x, jos + lung * 0.5f, 0f);
                    m_Raza.transform.localScale = new Vector3(lat / sb.size.x, Mathf.Max(0.01f, lung) / sb.size.y, 1f);
                    m_Raza.color = new Color(1f, 0.88f, 0.62f, 0.9f * Mathf.Clamp01(t / 0.08f) * Mathf.Clamp01((durata - t) / 0.35f));
                }
                float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.25f) / 0.5f));   // he rises in the light
                m_Cazut = 1f - s;
                SetCorp(s, false);
                yield return null;
            }
            if (m_Raza != null) m_Raza.enabled = false;
            m_Cazut = 0f;
            if (m_ImgCazut != null) m_ImgCazut.enabled = false;
            SetCorp(1f);
            EsteCazut = false;
        }

        void SetCorp(float alfa, bool restaureaza = true)
        {
            if (m_Culori.Count != m_Corp.Count)
            {
                m_Culori.Clear();
                foreach (var r in m_Corp) m_Culori.Add(r != null ? r.color : Color.white);
            }
            for (int i = 0; i < m_Corp.Count; i++)
            {
                var r = m_Corp[i];
                if (r == null) continue;
                var c = m_Culori[i];
                r.color = new Color(c.r, c.g, c.b, c.a * (restaureaza && alfa >= 1f ? 1f : alfa));
            }
        }

        IEnumerator Estompeaza(float de, float la, float durata)
        {
            for (float t = 0f; t < durata; t += Time.deltaTime)
            {
                SetCorp(Mathf.Lerp(de, la, t / durata), false);
                yield return null;
            }
            SetCorp(la, false);
        }

        // ---------------------------------------------------------------- another drawing of him, for a while

        /// <summary>The name of that drawing: his to click and to outline, but not counted in his box (InLupta.Margini).</summary>
        public const string PozaPeCamp = "Poza pe camp";

        SpriteRenderer m_Poza;
        ImaginiLovitura.Imagine m_PozaIm;
        bool m_PozaCeruta;
        float m_PozaCat;   // 0 his drawing on the bones .. 1 the other one
        float m_PozaMuta;

        /// <summary>
        /// Another whole drawing of him on the field in place of his own (Zdrobitorul with the hammer lifted, for a round:
        /// <see cref="Abilitate.peCamp"/>; the Pietros on his hind legs; the Scorburar curled up into a stump), standing where he
        /// stands, its middle <paramref name="muta"/> of his width to the right of his; null: his own again. It comes in over his
        /// pieces, which then fade under it, so he is never see-through. They stay on, unseen: his box and his bar don't change.
        /// </summary>
        public void Poza(ImaginiLovitura.Imagine im, float muta = 0f)
        {
            m_PozaCeruta = im != null && im.sprite != null;
            if (!m_PozaCeruta) return;
            m_PozaIm = im;
            m_PozaMuta = muta;
            if (m_Poza == null) m_Poza = PeEl(PozaPeCamp, im.sprite, m_Corp.Count > 0 && m_Corp[0] != null ? m_Corp[0].sharedMaterial : null, 1000);   // lit like his drawing, over all his pieces
            m_Poza.sprite = im.sprite;
            m_Poza.color = new Color(1f, 1f, 1f, 0f);
            m_Poza.enabled = Vazut();
        }

        /// <summary>Whether another drawing stands for him now, or is still going.</summary>
        public bool InAltaPoza => m_PozaCeruta || m_PozaCat > 0f;

        /// <summary>How much taller than standing that drawing makes him now, in units: what floats over his head goes over it.</summary>
        public float MaiInalt => m_PozaIm == null ? 0f : Mathf.SmoothStep(0f, 1f, m_PozaCat) * Mathf.Max(0f, m_PozaIm.parte - 1f) * m_InPicioare.size.y;

        /// <summary>The same, and how far to the right that drawing stands, from the moment it is asked for: the words that rise over
        /// him and the ring under his feet go there at once.</summary>
        public float MaiInaltCerut => m_PozaCeruta ? Mathf.Max(0f, m_PozaIm.parte - 1f) * m_InPicioare.size.y : 0f;
        public float MutatCerut => m_PozaCeruta ? m_PozaMuta * m_InPicioare.size.x : 0f;

        // how much of his own drawing is left under it
        float CorpulCuPoza => 1f - Mathf.SmoothStep(0f, 1f, m_PozaCat * 2f - 1f);

        void ArataPoza(float t, Bounds b)
        {
            if (m_Poza == null || !m_L.Viu || EsteCazut) return;   // felled with it on: it goes as he falls (Cade), or with him (LuptaPeRunde.SeStinge)
            float cerut = m_PozaCeruta ? 1f : 0f;
            m_Poza.enabled = Vazut() && (cerut > 0f || m_PozaCat > 0f);   // (a strike hides all of him, then lights again all it had hidden)
            if (cerut == 0f && m_PozaCat == 0f) return;
            m_PozaCat = Mathf.MoveTowards(m_PozaCat, cerut, Time.deltaTime / 0.4f);
            var sb = m_Poza.sprite.bounds;
            float k = b.size.y * (m_PozaIm.parte > 0f ? m_PozaIm.parte : 1f) / sb.size.y;
            float ky = k * (1f + 0.005f * Mathf.Sin(t * Mathf.PI * 2f / 2.4f));   // holding it up, he breathes a little
            m_Poza.transform.position = new Vector3(b.center.x + m_PozaMuta * b.size.x - sb.center.x * k, b.min.y + sb.size.y * ky * 0.5f - sb.center.y * ky, 0f);
            m_Poza.transform.localScale = new Vector3(k, ky, 1f);
            var c = m_Nuanta;
            m_Poza.color = new Color(c.r, c.g, c.b, c.a * Mathf.SmoothStep(0f, 1f, m_PozaCat * 2f));
            float corp = CorpulCuPoza;
            for (int i = 0; i < m_Corp.Count && i < m_Culori.Count; i++)
                if (m_Corp[i] != null) { var d = m_Culori[i] * c; m_Corp[i].color = new Color(d.r, d.g, d.b, d.a * corp); }
        }

        // ---------------------------------------------------------------- the burnt marks

        /// <summary>A burnt mark on the ground where a ray fell, at a fighter's feet, <paramref name="langa"/> of his width
        /// aside (a ray that missed him); <paramref name="marime"/>: how big. It smokes a while, then fades.</summary>
        public static void Arsura(InLupta l, float marime = 1f, float langa = 0f)
        {
            var ef = EfecteLumina.Toate;
            if (l == null || ef == null || ef.arsura == null) return;
            var b = l.Margini();
            var go = new GameObject("Urma arsa");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ef.arsura;
            var corp = l.GetComponentInChildren<SpriteRenderer>();
            if (corp != null) sr.sharedMaterial = corp.sharedMaterial;   // lit by the scene, like the ground
            var sg = l.GetComponent<SortingGroup>();
            if (sg != null) sr.sortingLayerID = sg.sortingLayerID;
            sr.sortingOrder = -15;   // on the road (-20), under the fighters and the signs on the ground (-10)
            float w = Mathf.Clamp(b.size.x * 0.8f, 2f, 4.5f) * marime;
            float k = w / ef.arsura.bounds.size.x;
            go.transform.position = new Vector3(b.center.x + langa * b.size.x, b.min.y + w * 0.02f, 0f);
            go.transform.localScale = new Vector3(k * (Random.value < 0.5f ? -1f : 1f), k, 1f);
            go.AddComponent<UrmaArsa>();
        }

        /// <summary>A burnt mark's life: it shows at once, stays a while, then fades and goes.</summary>
        class UrmaArsa : MonoBehaviour
        {
            float m_T;
            SpriteRenderer m_R;
            void Awake() => m_R = GetComponent<SpriteRenderer>();
            void Update()
            {
                m_T += Time.deltaTime;
                float a = Mathf.Clamp01(m_T / 0.25f) * Mathf.Clamp01((14f - m_T) / 4f);
                m_R.color = new Color(1f, 1f, 1f, a);
                if (m_T > 14f) Destroy(gameObject);
            }
        }
    }
}
