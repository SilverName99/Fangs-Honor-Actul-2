using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The glow round the fighter under the mouse (asked by the author): gold for ours, red for theirs. A second camera
    /// draws only that fighter (moved for the while onto layer <see cref="Strat"/>) into a texture the size of the screen,
    /// and a quad inside the fighter's sorting group, under all his pieces, draws the glow around that shape (shader
    /// <c>FangsHonor/ConturLuptator</c>). The whole body gets one outline, whatever pieces it is cut into; and since the
    /// quad hangs on the fighter, it turns and grows with him when the fight camera turns (<see cref="Camere.OrbitaCamerei"/>).
    /// </summary>
    public class ConturLuptator : MonoBehaviour
    {
        /// <summary>The layer only the outline camera draws (an unnamed one; the main camera draws it too).</summary>
        public const int Strat = 31;

        [Tooltip("Conturul aliaților.")]
        public Color auriu = new Color(1f, 0.8f, 0.3f, 1f);

        [Tooltip("Conturul inamicilor.")]
        public Color rosu = new Color(0.95f, 0.2f, 0.12f, 1f);

        [Tooltip("Linia de lângă trup, în pixeli de ecran.")]
        public float grosime = 3f;

        [Tooltip("Strălucirea de dincolo de linie, în pixeli de ecran.")]
        public float moale = 10f;

        [Tooltip("Shaderul FangsHonor/ConturLuptator (gol: îl caută după nume).")]
        public Shader shader;

        Camera m_Main, m_Cam;
        RenderTexture m_RT;
        InLupta m_Tinta;
        readonly List<(GameObject go, int strat)> m_Mutate = new List<(GameObject, int)>();
        GameObject m_Quad;
        MeshRenderer m_QuadR;
        Mesh m_Mesh;
        Material m_Mat;
        readonly Vector3[] m_V = new Vector3[4];
        readonly Vector2[] m_UV = new Vector2[4];

        /// <summary>The camera's own, added if it has none.</summary>
        public static ConturLuptator Pe(Camera cam)
        {
            if (cam == null) return null;
            var c = cam.GetComponent<ConturLuptator>();
            return c != null ? c : cam.gameObject.AddComponent<ConturLuptator>();
        }

        void Awake()
        {
            m_Main = GetComponent<Camera>();
            if (m_Main != null) m_Main.cullingMask |= 1 << Strat;   // the fighter stays on screen while he is outlined
        }

        void OnDisable() => Arata(null);

        void OnDestroy()
        {
            if (m_RT != null) m_RT.Release();
            if (m_Mat != null) Destroy(m_Mat);
            if (m_Mesh != null) Destroy(m_Mesh);
        }

        /// <summary>Outlines this fighter (null: none).</summary>
        public void Arata(InLupta l)
        {
            if (l == m_Tinta && (l == null || m_Quad != null && m_Quad.activeSelf)) return;
            foreach (var (go, strat) in m_Mutate) if (go != null) go.layer = strat;
            m_Mutate.Clear();
            m_Tinta = l;
            if (l == null)
            {
                if (m_Quad != null) m_Quad.SetActive(false);
                if (m_Cam != null) m_Cam.enabled = false;
                return;
            }
            int stratSortare = 0;
            foreach (var r in l.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (r.gameObject.name.StartsWith("Inel")) continue;   // not the rings on the ground
                m_Mutate.Add((r.gameObject, r.gameObject.layer));
                r.gameObject.layer = Strat;
                stratSortare = r.sortingLayerID;
            }
            Pregateste();
            m_Quad.transform.SetParent(l.transform, false);
            m_Quad.transform.localPosition = Vector3.zero;
            m_Quad.transform.localRotation = Quaternion.identity;
            m_Quad.transform.localScale = Vector3.one;
            m_QuadR.sortingLayerID = stratSortare;
            m_QuadR.sortingOrder = -32000;   // under all his pieces, inside his sorting group
            m_Mat.SetColor("_Color", l.aliat ? auriu : rosu);
            m_Quad.SetActive(true);
            m_Cam.enabled = true;
        }

        void Pregateste()
        {
            if (m_Cam == null)
            {
                var go = new GameObject("Camera conturului");
                go.transform.SetParent(transform, false);
                m_Cam = go.AddComponent<Camera>();
                m_Cam.orthographic = true;
                m_Cam.cullingMask = 1 << Strat;
                m_Cam.clearFlags = CameraClearFlags.SolidColor;
                m_Cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                m_Cam.enabled = false;
            }
            if (m_Quad == null)
            {
                m_Quad = new GameObject("Contur");
                m_Mesh = new Mesh { name = "Contur" };
                m_Mesh.vertices = m_V;
                m_Mesh.uv = m_UV;
                m_Mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                m_Quad.AddComponent<MeshFilter>().sharedMesh = m_Mesh;
                m_QuadR = m_Quad.AddComponent<MeshRenderer>();
                m_Mat = new Material(shader != null ? shader : Shader.Find("FangsHonor/ConturLuptator"));
                m_QuadR.sharedMaterial = m_Mat;
                m_Quad.SetActive(false);
            }
        }

        void LateUpdate()
        {
            if (m_Tinta == null || m_Main == null) return;
            if (!m_Tinta.gameObject.activeInHierarchy || !m_Tinta.Viu) { Arata(null); return; }

            // the outline camera: the main one's view, at the main one's size
            m_Cam.transform.SetPositionAndRotation(m_Main.transform.position, m_Main.transform.rotation);
            m_Cam.orthographicSize = m_Main.orthographicSize;
            int w = Mathf.Max(1, m_Main.pixelWidth), h = Mathf.Max(1, m_Main.pixelHeight);
            if (m_RT == null || m_RT.width != w || m_RT.height != h)
            {
                if (m_RT != null) m_RT.Release();
                m_RT = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "Contur" };
                m_Cam.targetTexture = m_RT;
                m_Mat.SetTexture("_MainTex", m_RT);
            }
            m_Cam.aspect = (float)w / h;
            m_Cam.depth = m_Main.depth - 1;   // drawn before the main camera, every frame
            m_Mat.SetFloat("_Grosime", grosime);
            m_Mat.SetFloat("_Moale", moale);

            // the quad: his box and room for the glow; each corner shows where it falls on that texture
            var b = m_Tinta.Margini();
            float pad = (grosime + moale) * 2f * m_Main.orthographicSize * 2f / h;
            b.Expand(new Vector3(pad * 2f, pad * 2f, 0f));
            var c = new[] { new Vector3(b.min.x, b.min.y), new Vector3(b.min.x, b.max.y), new Vector3(b.max.x, b.max.y), new Vector3(b.max.x, b.min.y) };
            var t = m_Tinta.transform;
            for (int i = 0; i < 4; i++)
            {
                m_V[i] = t.InverseTransformPoint(c[i]);
                m_UV[i] = m_Main.WorldToViewportPoint(c[i]);
            }
            m_Mesh.vertices = m_V;
            m_Mesh.uv = m_UV;
            m_Mesh.RecalculateBounds();
        }
    }
}
