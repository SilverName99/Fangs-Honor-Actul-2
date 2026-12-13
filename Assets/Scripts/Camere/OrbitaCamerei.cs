using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Camere
{
    /// <summary>
    /// The fight camera turning a little around the fight, as if it set off towards behind the side whose turn it is
    /// (asked by the author: it stays on the middle and turns 2-3 degrees, just for effect). Nothing moves for real:
    /// the background layers (<see cref="Paralaxa"/>) slide as if the camera had moved by <see cref="Deplasare"/> (the
    /// far ones with it, the ones in front against it), and while this camera draws, each body in <see cref="corpuri"/>
    /// stands as seen in perspective: the near side a little bigger and further out, the far side a little smaller.
    /// <see cref="Proiecteaza"/> and <see cref="Inapoi"/> carry points between the fight and what is seen, for the
    /// interface over the fighters and for the mouse.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class OrbitaCamerei : MonoBehaviour
    {
        [Tooltip("Cât s-a rotit camera în jurul luptei, în grade: sub 0 spre stânga (spre spatele aliaților), peste 0 spre dreapta.")]
        public float unghi;

        [Tooltip("Cât de departe ar sta camera de luptă, în unități: mai aproape = perspectiva se vede mai tare.")]
        public float distanta = 30f;

        /// <summary>What is seen in perspective (the fighters), each turned about the middle of its feet.</summary>
        public readonly List<Transform> corpuri = new List<Transform>();

        /// <summary>The camera that turns (one at a time).</summary>
        public static OrbitaCamerei Activa { get; private set; }

        /// <summary>How far sideways the camera would have moved, in units (+ = right); 0 without a turning camera.</summary>
        public static float Deplasare => Activa != null ? Activa.distanta * Mathf.Sin(Activa.unghi * Mathf.Deg2Rad) : 0f;

        /// <summary>The camera's own, added if it has none.</summary>
        public static OrbitaCamerei Pe(Camera cam)
        {
            if (cam == null) return null;
            var o = cam.GetComponent<OrbitaCamerei>();
            return o != null ? o : cam.gameObject.AddComponent<OrbitaCamerei>();
        }

        Camera m_Cam;
        readonly List<(Transform t, Vector3 pos, Vector3 scara)> m_Puse = new List<(Transform, Vector3, Vector3)>();
        readonly Dictionary<Transform, Vector3> m_Talpi = new Dictionary<Transform, Vector3>();
        readonly List<SpriteRenderer> m_Desene = new List<SpriteRenderer>();

        void Awake() => m_Cam = GetComponent<Camera>();

        void OnEnable()
        {
            Activa = this;
            RenderPipelineManager.beginCameraRendering += Inainte;
            RenderPipelineManager.endCameraRendering += Dupa;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= Inainte;
            RenderPipelineManager.endCameraRendering -= Dupa;
            Repune();
            if (Activa == this) Activa = null;
        }

        /// <summary>Where a point of the fight (z = 0) is seen.</summary>
        public static Vector3 Proiecteaza(Vector3 p)
        {
            var o = Activa;
            if (o == null || o.unghi == 0f) return p;
            var c = o.transform.position;
            float a = o.unghi * Mathf.Deg2Rad, u = p.x - c.x, k = o.distanta / (o.distanta - u * Mathf.Sin(a));
            return new Vector3(c.x + u * Mathf.Cos(a) * k, c.y + (p.y - c.y) * k, p.z);
        }

        /// <summary>The point of the fight that is seen at a point (for the mouse): the reverse of <see cref="Proiecteaza"/>.</summary>
        public static Vector3 Inapoi(Vector3 p)
        {
            var o = Activa;
            if (o == null || o.unghi == 0f) return p;
            var c = o.transform.position;
            float a = o.unghi * Mathf.Deg2Rad, d = o.distanta, v = p.x - c.x;
            float u = v * d / (d * Mathf.Cos(a) + v * Mathf.Sin(a)), k = d / (d - u * Mathf.Sin(a));
            return new Vector3(c.x + u, c.y + (p.y - c.y) / k, p.z);
        }

        void Inainte(ScriptableRenderContext context, Camera cam)
        {
            if (cam != m_Cam) return;
            Repune();
            if (unghi == 0f) return;
            foreach (var t in corpuri)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                if (!m_Talpi.TryGetValue(t, out var talpi))
                {
                    if (!Talpi(t, out talpi)) continue;
                    m_Talpi[t] = talpi;   // measured once, so the turn does not shake with the sword and breath
                }
                Vector3 pos = t.position, f = pos + talpi, f2 = Proiecteaza(f);
                float k = distanta / (distanta - (f.x - transform.position.x) * Mathf.Sin(unghi * Mathf.Deg2Rad));   // nearer = bigger
                m_Puse.Add((t, pos, t.localScale));
                t.position = new Vector3(f2.x + (pos.x - f.x) * k, f2.y + (pos.y - f.y) * k, pos.z);
                t.localScale = Vector3.Scale(t.localScale, new Vector3(k, k, 1f));
            }
        }

        void Dupa(ScriptableRenderContext context, Camera cam)
        {
            if (cam == m_Cam) Repune();
        }

        /// <summary>Everyone back where the fight has them.</summary>
        void Repune()
        {
            for (int i = m_Puse.Count - 1; i >= 0; i--)
            {
                var (t, pos, scara) = m_Puse[i];
                if (t == null) continue;
                t.position = pos;
                t.localScale = scara;
            }
            m_Puse.Clear();
        }

        /// <summary>The middle of the feet (the bottom middle of what is drawn, without the rings on the ground), from the body's origin.</summary>
        bool Talpi(Transform t, out Vector3 talpi)
        {
            talpi = Vector3.zero;
            t.GetComponentsInChildren(false, m_Desene);
            bool primul = true;
            var b = new Bounds();
            foreach (var r in m_Desene)
            {
                if (!r.enabled || r.sprite == null || r.gameObject.name.StartsWith("Inel")) continue;
                if (primul) { b = r.bounds; primul = false; }
                else b.Encapsulate(r.bounds);
            }
            if (primul) return false;
            talpi = new Vector3(b.center.x, b.min.y, t.position.z) - t.position;
            return true;
        }
    }
}
