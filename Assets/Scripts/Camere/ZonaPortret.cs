using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Camere
{
    /// <summary>
    /// A square of the scene's own land, chosen for the background behind the faces (asked by the author: the portraits
    /// take a fine spot of the place the group is in, instead of a painted sky). A small camera of its own draws that
    /// spot live into <see cref="Textura"/>, so it is lit and coloured like the rest of the land: it darkens towards
    /// night, greys and fogs over in bad weather, and the rain falls across it. When it is darker than
    /// <see cref="luminaMinima"/> (at night), it is shown lighter, up to that (asked by the author: at night it was almost
    /// black and the faces were lost on it); the scene itself stays as dark. Each scene puts its own where it looks
    /// best, away from where the fighters stand; the square shows in the Scene view. Without one, the faces keep the
    /// painted skies (<see cref="Interfata.TemaInterfata.Cer"/>).
    /// </summary>
    public class ZonaPortret : MonoBehaviour
    {
        /// <summary>
        /// The layer of what belongs to the screen, not to the land: the strike (<see cref="Lupta.Lovitura"/>) and the
        /// drops on the lens. The portrait's camera leaves it out, as it does the interface and the outline (31).
        /// </summary>
        public const int StratEcran = 30;

        [Tooltip("Latura pătratului, în unități (cât din pădure se vede în spatele feței).")]
        public float latura = 8f;

        [Tooltip("Câți pixeli are pe latură imaginea desenată (mai puțini = mai moale).")]
        public int rezolutie = 256;

        [Tooltip("Cât de luminoasă e cel puțin în spatele fețelor, în medie (0..1, cum se vede). Mai întunecată (noaptea), se luminează până aici; peste, rămâne cum e.")]
        [Range(0f, 1f)] public float luminaMinima = 0.13f;

        [Tooltip("De câte ori se poate lumina cel mult (în lumina liniară).")]
        public float luminareMaxima = 8f;

        [Tooltip("Shaderul care o luminează (FangsHonor/LuminarePortret).")]
        public Shader luminare;

        /// <summary>The one in the scene now (one at a time).</summary>
        public static ZonaPortret Activa { get; private set; }

        Camera m_Cam;
        RenderTexture m_RT, m_Aratat;   // as the camera draws it; as the faces show it (lighter when dark)
        Material m_Mat;
        float m_Castig = 1f, m_CastigCerut = 1f, m_Masurat;
        bool m_Masoara;
        static readonly int k_Castig = Shader.PropertyToID("_Castig");

        /// <summary>The spot, drawn live, lighter when it is dark; made on first use.</summary>
        public RenderTexture Textura
        {
            get
            {
                if (m_RT == null) Pregateste();
                return m_Aratat != null ? m_Aratat : m_RT;
            }
        }

        /// <summary>How many times lighter it is shown now (1 = as drawn).</summary>
        public float Castig => m_Castig;

        void OnEnable() => Activa = this;

        void OnDisable()
        {
            if (Activa == this) Activa = null;
        }

        void OnDestroy()
        {
            if (m_Cam != null) m_Cam.targetTexture = null;   // (Unity complains of a texture let go while a camera draws into it)
            foreach (var rt in new[] { m_RT, m_Aratat })
                if (rt != null)
                {
                    rt.Release();
                    Destroy(rt);
                }
            if (m_Mat != null) Destroy(m_Mat);
        }

        // the one the camera draws into needs a depth buffer, or the render graph warns every frame ("must have a depth buffer")
        static RenderTexture TexturaNoua(int latura, string nume, int adancime = 0) => new RenderTexture(latura, latura, adancime, RenderTextureFormat.ARGB32)
        {
            name = nume,
            useMipMap = true,   // the faces in the round's row are much smaller: no shimmering rain there; the 1-pixel level is the average
            autoGenerateMips = true,
            filterMode = FilterMode.Trilinear,
            wrapMode = TextureWrapMode.Clamp,
        };

        void Pregateste()
        {
            m_RT = TexturaNoua(rezolutie, "Zona portretelor", 24);
            var sh = luminare != null ? luminare : Shader.Find("FangsHonor/LuminarePortret");
            if (sh != null && SystemInfo.supportsAsyncGPUReadback)
            {
                m_Mat = new Material(sh);
                m_Aratat = TexturaNoua(rezolutie, "Fundalul portretelor");
            }
            var main = Camera.main;
            var go = new GameObject("Camera portretului");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, -10f);
            m_Cam = go.AddComponent<Camera>();
            m_Cam.orthographic = true;
            m_Cam.orthographicSize = latura * 0.5f;
            m_Cam.aspect = 1f;
            m_Cam.cullingMask = ~((1 << 5) | (1 << StratEcran) | (1 << 31));   // no interface, strike, lens drops or outline
            m_Cam.clearFlags = CameraClearFlags.SolidColor;
            m_Cam.backgroundColor = main != null ? main.backgroundColor : Color.black;
            m_Cam.depth = main != null ? main.depth - 2f : -2f;
            m_Cam.targetTexture = m_RT;
            var date = m_Cam.GetUniversalAdditionalCameraData();
            var dateMain = main != null ? main.GetUniversalAdditionalCameraData() : null;
            date.renderPostProcessing = dateMain != null && dateMain.renderPostProcessing;   // graded like the land on screen
            date.antialiasing = AntialiasingMode.None;

            // the drops on the lens belong to the main camera's screen
            var vreme = FindAnyObjectByType<Lumina.MomentulZilei>();
            if (vreme != null && vreme.picaturiEcran != null)
                foreach (var t in vreme.picaturiEcran.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = StratEcran;
        }

        void LateUpdate()
        {
            if (m_Aratat == null) return;
            // how light it is: the average of what the camera drew, read back from its smallest level a few times a second
            m_Masurat -= Time.unscaledDeltaTime;
            if (m_Masurat <= 0f && !m_Masoara)
            {
                m_Masurat = 0.25f;
                m_Masoara = true;
                AsyncGPUReadback.Request(m_RT, m_RT.mipmapCount - 1, TextureFormat.RGBA32, Masurat);
            }
            m_Castig = Mathf.MoveTowards(m_Castig, m_CastigCerut, Time.unscaledDeltaTime * 4f);
            m_Mat.SetFloat(k_Castig, m_Castig);
            Graphics.Blit(m_RT, m_Aratat, m_Mat);   // last frame's drawing: a frame late, unseen
        }

        void Masurat(AsyncGPUReadbackRequest r)
        {
            m_Masoara = false;
            if (this == null || r.hasError || r.layerCount == 0) return;
            var c = r.GetData<Color32>()[0];
            float vazut = (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;   // as seen (the texture is sRGB)
            float liniar = Mathf.Max(1e-4f, Mathf.GammaToLinearSpace(vazut));
            m_CastigCerut = Mathf.Clamp(Mathf.GammaToLinearSpace(luminaMinima) / liniar, 1f, luminareMaxima);
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.3f, 0.9f);
            Gizmos.DrawWireCube(transform.position, new Vector3(latura, latura, 0f));
        }
    }
}
