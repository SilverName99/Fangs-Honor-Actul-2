using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// One leaf of the book while it turns: a sheet held by the spine, bent as paper is, seen from above with a little
    /// perspective. Its front lies on the right page, its back comes to lie on the left one; both are pictures of the pages
    /// themselves (<see cref="PozeleFoilor"/>), so a leaf lying flat can't be told from the page under it. The outer edge
    /// leads and the part at the spine follows, the lower corner a little before the upper one; the light falls from the
    /// upper left, so the back darkens as it stands up and clears as it lies down. With no bend at all it is the book's cover.
    /// Its outer lower corner may be rolled up besides, as by a finger (<see cref="rasucit"/>); with <see cref="doarColtul"/>
    /// only that is drawn, over a page that is not touched (<see cref="ColtulFoii"/>). The paper lets nothing through: the words on
    /// its other side are never seen (asked by the author, 27 December 2026). The shader: Resources/Cartea/Foaia.shader.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class FoaieCarte : MaskableGraphic
    {
        /// <summary>The rows the leaves' shadow asks for.</summary>
        public const int Randuri = 8;

        /// <summary>How far from the corner, across the fold, a corner wholly lifted is rolled up, how tightly, and the way it goes: outwards
        /// and down (the last row of a page keeps clear of it). In the book's units.</summary>
        public const float ColtMare = 88f, ColtRaza = 21f;
        public static readonly Vector2 ColtSpre = new Vector2(Mathf.Cos(0.76f), -Mathf.Sin(0.76f));

        /// <summary>The leaf's width from the spine and its height, the spine's place and the leaf's middle (in the units of its parent,
        /// whose middle the eye looks at), and how high the eye is.</summary>
        public float latime = 683f, inaltime = 922f, cotor, mijloc, ochi = 7000f;

        /// <summary>How far the spine's side stays behind the outer edge, and the upper corner behind the lower one.</summary>
        public float intarziere = 0.6f, colt = 0.16f;

        /// <summary>No bend: a board.</summary>
        public bool tare;

        /// <summary>Which way it goes: +1 from right to left (forward), -1 back.</summary>
        public int spre = 1;

        /// <summary>How near the leaf over it is, in radians (it darkens towards the spine; a large one: no leaf over it).</summary>
        public float deasupra = 9f;

        /// <summary>How much of its outer lower corner is rolled up (0..1), and whether only that is drawn.</summary>
        public float rasucit;
        public bool doarColtul;

        /// <summary>The bent sheet: across from the spine, up, and over the page, before the perspective (the shadow asks for it).</summary>
        public Vector3[] puncte;

        /// <summary>The steps from the spine outwards, and a point of it: the i-th of them on one of the shadow's rows.</summary>
        public int Coloane => m_U.Length - 1;
        public Vector3 Punct(int i, int rand) => puncte[RandLa(rand) * m_U.Length + i];

        /// <summary>The angle of the sheet as a whole: 0 = flat on the right, PI = flat on the left.</summary>
        public float Unghi { get; private set; }

        /// <summary>How high its highest point is.</summary>
        public float Inaltimea { get; private set; }

        // the grid, 0..1 (a leaf that turns alone has a fine one at its corner; those that run past need none)
        static readonly float[] k_U = Trepte(34, 0, 0f), k_V = Trepte(Randuri, 0, 0f), k_UFin = Trepte(30, 28, 0.81f), k_VFin = Trepte(33, 13, 0.1875f);
        float[] m_U, m_V;
        Vector2[] m_Vazut;
        float[] m_Fata, m_LuminaF, m_LuminaS, m_Rulat;
        Texture m_Poza;
        Material m_Material;

        // even steps; or so many up to a place and so many after it
        static float[] Trepte(int a, int b, float la)
        {
            var t = new float[a + b + 1];
            for (int i = 0; i < t.Length; i++) t[i] = b == 0 ? i / (float)a : i <= a ? la * i / a : la + (1f - la) * (i - a) / b;
            return t;
        }

        int RandLa(int rand) => m_V.Length == k_V.Length ? rand : rand < 2 ? rand * 22 : 30 + rand * 2;

        public override Texture mainTexture => m_Poza != null ? m_Poza : s_WhiteTexture;

        static readonly int k_Spate = Shader.PropertyToID("_Spate"), k_FataST = Shader.PropertyToID("_FataST"), k_SpateST = Shader.PropertyToID("_SpateST"),
            k_MascaFata = Shader.PropertyToID("_MascaFata"), k_MascaSpate = Shader.PropertyToID("_MascaSpate"),
            k_MascaFataST = Shader.PropertyToID("_MascaFataST"), k_MascaSpateST = Shader.PropertyToID("_MascaSpateST");

        /// <summary>The material of a leaf or of the leaves' shadow (null: the shader is not in the build).</summary>
        public static Material Materialul()
        {
            var s = Resources.Load<Shader>("Cartea/Foaia");
            return s != null ? new Material(s) { hideFlags = HideFlags.HideAndDontSave } : null;
        }

        /// <summary><paramref name="fina"/>: its corner may be rolled up.</summary>
        public static FoaieCarte Creeaza(Transform parinte, bool fina = false)
        {
            var rt = Ui.Nou("Foaie", parinte);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var f = rt.gameObject.AddComponent<FoaieCarte>();
            (f.m_U, f.m_V) = fina ? (k_UFin, k_VFin) : (k_U, k_V);
            int n = f.m_U.Length * f.m_V.Length;
            f.puncte = new Vector3[n];
            f.m_Vazut = new Vector2[n];
            (f.m_Fata, f.m_LuminaF, f.m_LuminaS, f.m_Rulat) = (new float[n], new float[n], new float[n], new float[n]);
            f.raycastTarget = false;
            f.maskable = false;
            f.material = f.m_Material = Materialul();
            return f;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (m_Material != null) Destroy(m_Material);
        }

        /// <summary>What is on its two sides, and the edges of the paper. Each place (scale, offset) takes (across from the spine, up),
        /// 0..1, to the picture.</summary>
        public void Pune(Texture fata, Vector4 fataST, Texture spate, Vector4 spateST, Texture mascaFata, Vector4 mascaFataST, Texture mascaSpate, Vector4 mascaSpateST)
        {
            m_Poza = fata;
            Pune(m_Material, fataST, spate, spateST, mascaFata, mascaFataST, mascaSpate, mascaSpateST);
            SetMaterialDirty();
        }

        internal static void Pune(Material m, Vector4 fataST, Texture spate, Vector4 spateST, Texture mascaFata, Vector4 mascaFataST, Texture mascaSpate, Vector4 mascaSpateST)
        {
            m.SetVector(k_FataST, fataST);
            m.SetTexture(k_Spate, spate);
            m.SetVector(k_SpateST, spateST);
            m.SetTexture(k_MascaFata, mascaFata);
            m.SetVector(k_MascaFataST, mascaFataST);
            m.SetTexture(k_MascaSpate, mascaSpate);
            m.SetVector(k_MascaSpateST, mascaSpateST);
        }

        static float Lin(float t) => t * t * (3f - 2f * t);

        /// <summary>How far past the fold of a corner so much rolled up a place of the leaf is (across from the spine, up; under 0: it lies flat).</summary>
        public static float PesteColt(float x, float y, float latime, float rasucit) => (x - latime) * ColtSpre.x + y * ColtSpre.y + ColtMare * rasucit;

        /// <summary>The sheet after <paramref name="s"/> of its way (0..1), whichever way it goes.</summary>
        public void Indoaie(float s)
        {
            int n = m_U.Length;
            float tot = tare ? 0f : intarziere + colt, sus = 0f, suma = 0f, semn = spre < 0 ? -1f : 1f;
            for (int j = 0, k = 0; j < m_V.Length; j++)
            {
                float v = m_V[j], y = mijloc + (v - 0.5f) * inaltime, x = 0f, z = 0f, inainte = 0f, dinainte = 0f;
                for (int i = 0; i < n; i++, k++)
                {
                    float u = m_U[i];
                    float t = tare ? s : Mathf.Clamp01(s * (1f + tot) - intarziere * (1f - u) - colt * v);
                    float unghi = Mathf.PI * (tare ? Lin(t) : 0.3f * t + 0.7f * Lin(t));
                    if (spre < 0) unghi = Mathf.PI - unghi;
                    if (i > 0)
                    {
                        float m = (unghi + inainte) * 0.5f, du = (u - dinainte) * latime;
                        x += Mathf.Cos(m) * du;
                        z += Mathf.Sin(m) * du;
                    }
                    (inainte, dinainte) = (unghi, u);
                    float c = Mathf.Cos(unghi), sn = Mathf.Sin(unghi);
                    var p = new Vector3(x, y, z);
                    var fata = new Vector3(-sn, 0f, c);   // where its front looks
                    float d = rasucit > 0f ? PesteColt(u * latime, v * inaltime, latime, rasucit) : 0f;
                    m_Rulat[k] = rasucit > 0f ? d : -1f;
                    if (d > 0f)
                    {
                        // round a thin roll lying across the corner, and flat again past half of it
                        float a = Mathf.Min(d / ColtRaza, Mathf.PI), sa = Mathf.Sin(a), ca = Mathf.Cos(a);
                        float cat = (d < Mathf.PI * ColtRaza ? ColtRaza * sa : Mathf.PI * ColtRaza - d) - d, h = ColtRaza * (1f - ca) * semn;
                        var afara = new Vector3(c, 0f, sn);
                        p += afara * (ColtSpre.x * cat) + new Vector3(0f, ColtSpre.y * cat, 0f) + fata * h;
                        fata = fata * ca - (afara * ColtSpre.x + new Vector3(0f, ColtSpre.y, 0f)) * (semn * sa);
                    }
                    puncte[k] = p;
                    // The nearer to the eye, the larger; but one that has only begun to rise doesn't grow past the page it lies on (the page
                    // seemed to swell under the hand)
                    float e = p.z / (ochi - p.z);
                    if (!tare) e *= p.z / (p.z + 120f);
                    m_Vazut[k] = new Vector2((p.x + cotor) * (1f + e), p.y * (1f + e));
                    // the light from the upper left, 1 where the sheet lies flat
                    float umbra = Umbrit(u, c >= 0f), piez = fata.x * fata.x + fata.y * fata.y;
                    m_LuminaF[k] = Mathf.Clamp(0.4f + 0.6f * (fata.z - 0.45f * fata.x + 0.2f * fata.y), 0.3f, 1.12f) * umbra;
                    m_LuminaS[k] = Mathf.Clamp(0.42f + 0.58f * Mathf.Max(0f, -fata.z + 0.4f * fata.x - 0.2f * fata.y) + 0.16f * piez, 0.3f, 1.12f) * umbra;
                    sus = Mathf.Max(sus, p.z);
                    if (j == m_V.Length / 2) suma += unghi;
                }
            }
            Unghi = suma / n;
            Inaltimea = sus;
            // which side the eye sees: which way round the places round a point stand on the screen
            for (int j = 0, k = 0; j < m_V.Length; j++)
                for (int i = 0; i < n; i++, k++)
                {
                    int st = i > 0 ? k - 1 : k, dr = i < n - 1 ? k + 1 : k, jos = j > 0 ? k - n : k, deasupraLui = j < m_V.Length - 1 ? k + n : k;
                    Vector2 a = m_Vazut[dr] - m_Vazut[st], b = m_Vazut[deasupraLui] - m_Vazut[jos];
                    float loc = (m_U[i < n - 1 ? i + 1 : i] - m_U[i > 0 ? i - 1 : i]) * latime * (m_V[j < m_V.Length - 1 ? j + 1 : j] - m_V[j > 0 ? j - 1 : j]) * inaltime;
                    m_Fata[k] = (a.x * b.y - a.y * b.x) / loc;
                }
            SetVerticesDirty();
        }

        float Umbrit(float u, bool dreapta)
        {
            if (deasupra > 1.5f) return 1f;
            float departe = u * latime * deasupra;
            return 1f - 0.34f * Mathf.Exp(-departe / 70f) - 0.1f * Mathf.Exp(-departe / 260f);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (m_U == null) return;
            var p = UIVertex.simpleVert;
            p.color = color;
            int n = m_U.Length;
            for (int j = 0, k = 0; j < m_V.Length; j++)
                for (int i = 0; i < n; i++, k++)
                {
                    p.position = m_Vazut[k];
                    p.uv0 = new Vector4(m_U[i], m_V[j], m_Fata[k], m_LuminaF[k]);
                    p.uv1 = new Vector4(m_LuminaS[k], 0f, 0f, 0f);
                    vh.AddVert(p);
                }
            // from the spine outwards and from the top down: what leads is always over what follows it
            for (int i = 0; i < n - 1; i++)
                for (int j = m_V.Length - 2; j >= 0; j--)
                {
                    int a = j * n + i, b = a + n;
                    if (doarColtul && m_Rulat[a + 1] <= 0f) continue;   // (its lower outer end is the furthest past the fold)
                    vh.AddTriangle(a, b, b + 1);
                    vh.AddTriangle(a, b + 1, a + 1);
                }
        }
    }
}
