using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>Moves a background layer along with the camera by a factor (1 = stays with the camera, far away).</summary>
    public class Paralaxa : MonoBehaviour
    {
        [Tooltip("Camera de urmat.")]
        public Transform camera;

        [Tooltip("0 = stă pe loc (aproape), 1 = merge cu camera (foarte departe).")]
        [Range(0f, 1f)]
        public float factor = 0.7f;

        Vector3 m_Start;
        float m_CameraStart;

        void Start()
        {
            m_Start = transform.position;
            if (camera != null)
                m_CameraStart = camera.position.x;
        }

        void LateUpdate()
        {
            if (camera == null)
                return;
            transform.position = new Vector3(m_Start.x + (camera.position.x - m_CameraStart) * factor, m_Start.y, m_Start.z);
        }
    }
}
