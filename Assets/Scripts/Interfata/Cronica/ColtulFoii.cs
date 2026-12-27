using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The outer lower corner of a page, lifted a little under the mouse. The page itself is not touched: over it, only as far as the
    /// corner is rolled up, lie what is under that corner (the page that comes, in the corner's shadow) and the rolled corner. With
    /// the mouse gone it comes down and nothing is left of it (asked by the author, 27 December 2026).
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class ColtulFoii : MaskableGraphic
    {
        const int k_Fasii = 14;

        public FoaieCarte foaie;   // the corner itself, over this
        float m_Cat;
        Texture m_Poza;
        Material m_Material;

        public int Spre => foaie.spre;

        /// <summary>How much it is lifted (0..1).</summary>
        public float Cat => m_Cat;

        public override Texture mainTexture => m_Poza != null ? m_Poza : s_WhiteTexture;

        public static ColtulFoii Creeaza(Transform parinte, int spre, Rect dreapta)
        {
            var rt = Ui.Nou("Colt ridicat", parinte);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var c = rt.gameObject.AddComponent<ColtulFoii>();
            c.raycastTarget = false;
            c.maskable = false;
            c.material = c.m_Material = FoaieCarte.Materialul();
            c.foaie = FoaieCarte.Creeaza(rt, true);
            c.foaie.doarColtul = true;
            (c.foaie.spre, c.foaie.latime, c.foaie.inaltime, c.foaie.cotor, c.foaie.mijloc) = (spre, dreapta.width, dreapta.height, dreapta.x, dreapta.center.y);
            return c;
        }

        /// <summary>What is seen under it: the front (right) and the back (left) of what lies there, as in <see cref="FoaieCarte.Pune"/>.</summary>
        public void PuneSub(Texture poza, Vector4 st, Texture mascaDreapta, Texture mascaStanga)
        {
            m_Poza = poza;
            FoaieCarte.Pune(m_Material, st, poza, st, mascaDreapta, new Vector4(1f, 1f, 0f, 0f), mascaStanga, new Vector4(-1f, 1f, 1f, 0f));
            SetMaterialDirty();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (m_Material != null) Destroy(m_Material);
        }

        public void Ridica(float cat)
        {
            m_Cat = cat;
            foaie.rasucit = cat;
            foaie.Indoaie(0f);
            SetVerticesDirty();
        }

        // strips along the fold, from it to the corner: darkest under the roll, and clear at the corner
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (foaie == null || m_Cat <= 0f) return;
            float semn = foaie.spre > 0 ? 1f : -1f, tot = FoaieCarte.ColtMare * m_Cat;
            var s = FoaieCarte.ColtSpre;
            var p = UIVertex.simpleVert;
            p.color = color;
            for (int i = 0; i <= k_Fasii; i++)
            {
                float dela = tot * (1f - i / (float)k_Fasii), peste = tot - dela - FoaieCarte.ColtRaza;   // (from the corner; past the roll's edge)
                float l = 1f - 0.42f * m_Cat * Mathf.Exp(-Mathf.Max(0f, peste) / 16f);
                for (int capat = 0; capat < 2; capat++)
                {
                    // where the strip's line meets the foot of the page, and its outer edge
                    float x = foaie.latime - (capat == 0 ? dela / s.x : 0f), y = capat == 0 ? 0f : dela / -s.y;
                    p.position = new Vector3(foaie.cotor + semn * x, foaie.mijloc - foaie.inaltime / 2f + y);
                    p.uv0 = new Vector4(x / foaie.latime, y / foaie.inaltime, semn, l);
                    p.uv1 = new Vector4(l, 0f, 0f, 0f);
                    vh.AddVert(p);
                }
                if (i == 0) continue;
                int a = i * 2;
                vh.AddTriangle(a - 2, a - 1, a + 1);
                vh.AddTriangle(a - 2, a + 1, a);
            }
        }
    }
}
