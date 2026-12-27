using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The shadow the turning leaves throw on the two open pages: dark and narrow where a leaf is near the paper, wide and pale
    /// where it stands high, so it runs over the page with the leaf and gathers under it as it lies down. Worked out from the
    /// bent sheets themselves (<see cref="FoaieCarte.puncte"/>), over a grid as large as both pages.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class UmbraFoilor : MaskableGraphic
    {
        const int k_Coloane = 30, k_Din = 2;   // columns of a page; every how many points of a leaf are asked

        float m_Latime, m_Inaltime, m_Cotor, m_Mijloc;
        readonly float[] m_A = new float[2 * (k_Coloane + 1) * (FoaieCarte.M + 1)];
        Material m_Material;

        public static UmbraFoilor Creeaza(Transform parinte, float latime, float inaltime, float cotor, float mijloc, Texture mascaDreapta, Texture mascaStanga)
        {
            var rt = Ui.Nou("Umbra foilor", parinte);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var u = rt.gameObject.AddComponent<UmbraFoilor>();
            u.raycastTarget = false;
            u.maskable = false;
            u.color = Color.black;
            (u.m_Latime, u.m_Inaltime, u.m_Cotor, u.m_Mijloc) = (latime, inaltime, cotor, mijloc);
            u.material = u.m_Material = FoaieCarte.Materialul();
            u.m_Material.SetTexture("_MascaFata", mascaDreapta);
            u.m_Material.SetTexture("_MascaSpate", mascaStanga);
            u.m_Material.SetVector("_MascaSpateST", new Vector4(-1f, 1f, 1f, 0f));
            u.enabled = false;
            return u;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (m_Material != null) Destroy(m_Material);
        }

        /// <summary>The shadow of these leaves, as they are bent now (none in the air: nothing is drawn).</summary>
        public void Pune(List<FoaieCarte> foi)
        {
            enabled = foi.Count > 0;
            if (!enabled) return;
            System.Array.Clear(m_A, 0, m_A.Length);
            const int rand = FoaieCarte.N + 1;
            foreach (var f in foi)
            {
                if (f.Inaltimea < 1f) continue;
                for (int j = 0; j <= FoaieCarte.M; j++)
                    for (int i = 0; i < rand; i += k_Din)
                    {
                        var p = f.puncte[j * rand + i];
                        if (p.z < 0.5f) continue;
                        // thrown a little to the right (the light is at the left), wider and paler with the height
                        float raza = 26f + 0.62f * p.z, x = p.x + 0.10f * p.z, tare = 0.72f * Mathf.Clamp01(p.z / 30f) / (1f + p.z / 300f);
                        for (int parte = 0; parte < 2; parte++)
                        {
                            float in0 = parte == 0 ? x : -x, pas = m_Latime / k_Coloane;
                            int de = Mathf.Max(0, Mathf.CeilToInt((in0 - raza) / pas)), la = Mathf.Min(k_Coloane, Mathf.FloorToInt((in0 + raza) / pas));
                            int baza = (parte * (FoaieCarte.M + 1) + j) * (k_Coloane + 1);
                            for (int c = de; c <= la; c++)
                            {
                                float d = (c * pas - in0) / raza, a = 1f - d * d;
                                a *= a * tare;
                                if (a > m_A[baza + c]) m_A[baza + c] = a;
                            }
                        }
                    }
            }
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var p = UIVertex.simpleVert;
            p.uv1 = new Vector4(1f, 0f, 0f, 0f);
            for (int parte = 0, k = 0; parte < 2; parte++)
                for (int j = 0; j <= FoaieCarte.M; j++)
                    for (int c = 0; c <= k_Coloane; c++, k++)
                    {
                        float u = c / (float)k_Coloane, v = j / (float)FoaieCarte.M, semn = parte == 0 ? 1f : -1f;
                        p.position = new Vector3(m_Cotor + semn * u * m_Latime, m_Mijloc + (v - 0.5f) * m_Inaltime);
                        p.uv0 = new Vector4(u, v, semn, 1f);
                        p.color = new Color(0f, 0f, 0f, FonturiActul1.Voal(m_A[k]));
                        vh.AddVert(p);
                    }
            int rand = k_Coloane + 1;
            for (int parte = 0; parte < 2; parte++)
                for (int j = 0; j < FoaieCarte.M; j++)
                    for (int c = 0; c < k_Coloane; c++)
                    {
                        int a = (parte * (FoaieCarte.M + 1) + j) * rand + c, b = a + rand;
                        vh.AddTriangle(a, b, b + 1);
                        vh.AddTriangle(a, b + 1, a + 1);
                    }
        }
    }
}
