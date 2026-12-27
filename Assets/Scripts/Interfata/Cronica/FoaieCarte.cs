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
    /// The shader: Resources/Cartea/Foaia.shader.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class FoaieCarte : MaskableGraphic
    {
        /// <summary>The grid: steps from the spine outwards and up the leaf.</summary>
        public const int N = 34, M = 8;

        /// <summary>The leaf's width from the spine and its height, the spine's place and the leaf's middle (in the units of its parent,
        /// whose middle the eye looks at), and how high the eye is.</summary>
        public float latime = 683f, inaltime = 922f, cotor, mijloc, ochi = 3000f;

        /// <summary>How far the spine's side stays behind the outer edge, and the upper corner behind the lower one.</summary>
        public float intarziere = 0.6f, colt = 0.16f;

        /// <summary>No bend: a board.</summary>
        public bool tare;

        /// <summary>Which way it goes: +1 from right to left (forward), -1 back.</summary>
        public int spre = 1;

        /// <summary>How near the leaf over it is, in radians (it darkens towards the spine; a large one: no leaf over it).</summary>
        public float deasupra = 9f;

        /// <summary>The bent sheet: across from the spine, up, and over the page, before the perspective (the shadow asks for it).</summary>
        public readonly Vector3[] puncte = new Vector3[(N + 1) * (M + 1)];

        /// <summary>The angle of the sheet as a whole: 0 = flat on the right, PI = flat on the left.</summary>
        public float Unghi { get; private set; }

        /// <summary>How high its highest point is.</summary>
        public float Inaltimea { get; private set; }

        readonly float[] m_Fata = new float[(N + 1) * (M + 1)], m_LuminaF = new float[(N + 1) * (M + 1)], m_LuminaS = new float[(N + 1) * (M + 1)];
        Texture m_Poza;
        Material m_Material;

        public override Texture mainTexture => m_Poza != null ? m_Poza : s_WhiteTexture;

        static readonly int k_Spate = Shader.PropertyToID("_Spate"), k_FataST = Shader.PropertyToID("_FataST"), k_SpateST = Shader.PropertyToID("_SpateST"),
            k_MascaFata = Shader.PropertyToID("_MascaFata"), k_MascaSpate = Shader.PropertyToID("_MascaSpate"),
            k_MascaFataST = Shader.PropertyToID("_MascaFataST"), k_MascaSpateST = Shader.PropertyToID("_MascaSpateST"), k_Strabate = Shader.PropertyToID("_Strabate");

        /// <summary>The material of a leaf or of the leaves' shadow (null: the shader is not in the build).</summary>
        public static Material Materialul()
        {
            var s = Resources.Load<Shader>("Cartea/Foaia");
            return s != null ? new Material(s) { hideFlags = HideFlags.HideAndDontSave } : null;
        }

        public static FoaieCarte Creeaza(Transform parinte)
        {
            var rt = Ui.Nou("Foaie", parinte);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var f = rt.gameObject.AddComponent<FoaieCarte>();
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
            m_Material.SetVector(k_FataST, fataST);
            m_Material.SetTexture(k_Spate, spate);
            m_Material.SetVector(k_SpateST, spateST);
            m_Material.SetTexture(k_MascaFata, mascaFata);
            m_Material.SetVector(k_MascaFataST, mascaFataST);
            m_Material.SetTexture(k_MascaSpate, mascaSpate);
            m_Material.SetVector(k_MascaSpateST, mascaSpateST);
            SetMaterialDirty();
        }

        static float Lin(float t) => t * t * (3f - 2f * t);

        /// <summary>The sheet after <paramref name="s"/> of its way (0..1), whichever way it goes.</summary>
        public void Indoaie(float s)
        {
            float tot = tare ? 0f : intarziere + colt, du = 1f / N, sus = 0f, suma = 0f;
            for (int j = 0, k = 0; j <= M; j++)
            {
                float v = j / (float)M, y = mijloc + (v - 0.5f) * inaltime, x = 0f, z = 0f, inainte = 0f;
                for (int i = 0; i <= N; i++, k++)
                {
                    float u = i * du;
                    float t = tare ? s : Mathf.Clamp01(s * (1f + tot) - intarziere * (1f - u) - colt * v);
                    float unghi = Mathf.PI * (tare ? Lin(t) : 0.3f * t + 0.7f * Lin(t));
                    if (spre < 0) unghi = Mathf.PI - unghi;
                    if (i > 0)
                    {
                        float m = (unghi + inainte) * 0.5f;
                        x += Mathf.Cos(m) * du * latime;
                        z += Mathf.Sin(m) * du * latime;
                    }
                    inainte = unghi;
                    puncte[k] = new Vector3(x, y, z);
                    float c = Mathf.Cos(unghi), sn = Mathf.Sin(unghi);
                    // which side the eye sees: how the place on the screen grows from the spine outwards
                    m_Fata[k] = c * (1f - z / ochi) + (x + cotor) * sn / ochi;
                    // the light from the upper left, 1 where the sheet lies flat; some of it comes through the paper
                    float umbra = Umbrit(u, c >= 0f);
                    m_LuminaF[k] = Mathf.Clamp(0.4f + 0.6f * (c + 0.45f * sn), 0.3f, 1.12f) * umbra;
                    m_LuminaS[k] = Mathf.Clamp(0.42f + 0.58f * Mathf.Max(0f, -c - 0.4f * sn) + 0.16f * sn * sn, 0.3f, 1.12f) * umbra;
                    sus = Mathf.Max(sus, z);
                    if (j == M / 2) suma += unghi;
                }
            }
            Unghi = suma / (N + 1);
            Inaltimea = sus;
            m_Material.SetFloat(k_Strabate, tare ? 0f : 0.2f * Mathf.Clamp01(sus / (0.4f * latime)));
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
            var p = UIVertex.simpleVert;
            p.color = color;
            for (int j = 0, k = 0; j <= M; j++)
                for (int i = 0; i <= N; i++, k++)
                {
                    var q = puncte[k];
                    float e = ochi / (ochi - q.z);
                    p.position = new Vector3((q.x + cotor) * e, q.y * e);
                    p.uv0 = new Vector4(i / (float)N, j / (float)M, m_Fata[k], m_LuminaF[k]);
                    p.uv1 = new Vector4(m_LuminaS[k], 0f, 0f, 0f);
                    vh.AddVert(p);
                }
            // from the spine outwards: the edge, which leads, is always over what follows it
            for (int i = 0; i < N; i++)
                for (int j = 0; j < M; j++)
                {
                    int a = j * (N + 1) + i, b = a + N + 1;
                    vh.AddTriangle(a, b, b + 1);
                    vh.AddTriangle(a, b + 1, a + 1);
                }
        }
    }
}
