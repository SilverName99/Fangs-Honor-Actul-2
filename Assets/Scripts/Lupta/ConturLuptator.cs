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
        readonly List<InLupta> m_Tinte = new List<InLupta>();
        readonly List<(GameObject go, int strat)> m_Mutate = new List<(GameObject, int)>();
        /// <summary>One quad per outlined fighter, inside his sorting group (several when a blow strikes several: asked by the author).</summary>
        class Quad
        {
            public GameObject go;
            public MeshRenderer r;
            public Mesh mesh;
            public Material mat;
            public readonly Vector3[] v = new Vector3[4];
            public readonly Vector2[] uv = new Vector2[4];
        }
        readonly List<Quad> m_Quaduri = new List<Quad>();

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

        void OnDisable() => Arata((InLupta)null);

        void OnDestroy()
        {
            if (m_Cam != null) m_Cam.targetTexture = null;
            if (m_RT != null)
            {
                m_RT.Release();
                Destroy(m_RT);
            }
            foreach (var q in m_Quaduri)
            {
                if (q.mat != null) Destroy(q.mat);
                if (q.mesh != null) Destroy(q.mesh);
            }
        }

        /// <summary>Outlines this fighter (null: none).</summary>
        public void Arata(InLupta l)
        {
            m_Una[0] = l;
            Arata(l != null ? m_Una : null);
        }
        readonly InLupta[] m_Una = new InLupta[1];

        /// <summary>Outlines these fighters (null or none: no one): all a blow would strike.</summary>
        public void Arata(IList<InLupta> toti)
        {
            int n = toti?.Count ?? 0;
            bool la = n == m_Tinte.Count && (n == 0 || m_Cam != null && m_Cam.enabled);
            for (int i = 0; la && i < n; i++) la = toti[i] == m_Tinte[i];
            if (la) return;
            foreach (var (go, strat) in m_Mutate) if (go != null) go.layer = strat;
            m_Mutate.Clear();
            m_Tinte.Clear();
            for (int i = 0; i < n; i++) if (toti[i] != null && !m_Tinte.Contains(toti[i])) m_Tinte.Add(toti[i]);
            if (m_Tinte.Count == 0)
            {
                foreach (var q in m_Quaduri) if (q.go != null) q.go.SetActive(false);
                if (m_Cam != null) m_Cam.enabled = false;
                return;
            }
            // (a build has it because of its model, Resources/Modele/ConturLuptator.mat: Tools/unity/ConstruiesteJocul.cs)
            if (shader == null) shader = Shader.Find("FangsHonor/ConturLuptator");
            if (shader == null)   // no glow then, but the blow it announces is struck all the same
            {
                m_Tinte.Clear();
                return;
            }
            Pregateste();
            for (int k = 0; k < m_Tinte.Count; k++)
            {
                var l = m_Tinte[k];
                int stratSortare = 0;
                foreach (var r in l.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (!InLupta.AlLui(r)) continue;   // not the rings on the ground, nor the signs of what is on him
                    m_Mutate.Add((r.gameObject, r.gameObject.layer));
                    r.gameObject.layer = Strat;
                    stratSortare = r.sortingLayerID;
                }
                var q = QuadNr(k);
                q.go.transform.SetParent(l.transform, false);
                q.go.transform.localPosition = Vector3.zero;
                q.go.transform.localRotation = Quaternion.identity;
                q.go.transform.localScale = Vector3.one;
                q.r.sortingLayerID = stratSortare;
                q.r.sortingOrder = -32000;   // under all his pieces, inside his sorting group
                q.mat.SetColor("_Color", l.aliat ? auriu : rosu);
                q.go.SetActive(true);
            }
            for (int k = m_Tinte.Count; k < m_Quaduri.Count; k++) if (m_Quaduri[k].go != null) m_Quaduri[k].go.SetActive(false);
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
        }

        Quad QuadNr(int k)
        {
            while (m_Quaduri.Count <= k)
            {
                var q = new Quad();
                q.go = new GameObject("Contur");
                q.mesh = new Mesh { name = "Contur" };
                q.mesh.vertices = q.v;
                q.mesh.uv = q.uv;
                q.mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                q.go.AddComponent<MeshFilter>().sharedMesh = q.mesh;
                q.r = q.go.AddComponent<MeshRenderer>();
                q.mat = new Material(shader);
                if (m_RT != null) q.mat.SetTexture("_MainTex", m_RT);
                q.r.sharedMaterial = q.mat;
                q.go.SetActive(false);
                m_Quaduri.Add(q);
            }
            return m_Quaduri[k];
        }

        void LateUpdate()
        {
            if (m_Tinte.Count == 0 || m_Main == null) return;
            if (m_Tinte.Exists(t => t == null || !t.gameObject.activeInHierarchy || !t.Viu))
            {
                var vii = m_Tinte.FindAll(t => t != null && t.gameObject.activeInHierarchy && t.Viu);
                if (vii.Count > 0) m_Tinte.Clear();   // so the same ones are set again (with none left, as when he runs with the mouse on him, the glow goes out)
                Arata(vii);
                if (m_Tinte.Count == 0) return;
            }

            // the outline camera: the main one's view, at the main one's size
            m_Cam.transform.SetPositionAndRotation(m_Main.transform.position, m_Main.transform.rotation);
            m_Cam.orthographicSize = m_Main.orthographicSize;
            int w = Mathf.Max(1, m_Main.pixelWidth), h = Mathf.Max(1, m_Main.pixelHeight);
            if (m_RT == null || m_RT.width != w || m_RT.height != h)
            {
                if (m_RT != null)
                {
                    m_Cam.targetTexture = null;
                    m_RT.Release();
                    Destroy(m_RT);
                }
                m_RT = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "Contur" };
                m_Cam.targetTexture = m_RT;
                foreach (var q in m_Quaduri) q.mat.SetTexture("_MainTex", m_RT);
            }
            m_Cam.aspect = (float)w / h;
            m_Cam.depth = m_Main.depth - 1;   // drawn before the main camera, every frame
            float pad = (grosime + moale) * 2f * m_Main.orthographicSize * 2f / h;
            for (int k = 0; k < m_Tinte.Count; k++)
            {
                var q = m_Quaduri[k];
                q.mat.SetFloat("_Grosime", grosime);
                q.mat.SetFloat("_Moale", moale);
                var c0 = m_Tinte[k].aliat ? auriu : rosu;
                if (m_Tinte[k].Semne != null) c0.a /= m_Tinte[k].Semne.CatSeVede;   // the glow is as faint as he is drawn: round one lost in the fog it is made whole again
                q.mat.SetColor("_Color", c0);
                // the quad: his box and room for the glow; each corner shows where it falls on that texture
                var b = m_Tinte[k].Margini(true);
                b.Expand(new Vector3(pad * 2f, pad * 2f, 0f));
                var c = new[] { new Vector3(b.min.x, b.min.y), new Vector3(b.min.x, b.max.y), new Vector3(b.max.x, b.max.y), new Vector3(b.max.x, b.min.y) };
                var t = m_Tinte[k].transform;
                for (int i = 0; i < 4; i++)
                {
                    q.v[i] = t.InverseTransformPoint(c[i]);
                    q.uv[i] = m_Main.WorldToViewportPoint(c[i]);
                }
                q.mesh.vertices = q.v;
                q.mesh.uv = q.uv;
                q.mesh.RecalculateBounds();
            }
        }
    }
}
