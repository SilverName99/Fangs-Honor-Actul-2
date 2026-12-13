using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>
    /// Moves a background layer along with the camera by a factor: 1 = stays with the camera (very far away), 0 = stays in
    /// the world (the ground the characters walk on), below 0 = passes faster than the ground (in front of the characters).
    /// With a repeat width (a tiled sprite at least one repeat wider than the screen), the layer jumps by whole repeats,
    /// unseen, so it never runs out. While the fight camera turns (<see cref="OrbitaCamerei"/>), the layer slides as if the
    /// camera had moved sideways by as much as the turn.
    /// </summary>
    public class Paralaxa : MonoBehaviour
    {
        [Tooltip("Camera de urmat.")]
        public Transform camera;

        [Tooltip("1 = merge cu camera (foarte departe), 0 = stă pe loc (solul pe care merg personajele), sub 0 = trece mai repede (în fața personajelor).")]
        [Range(-1f, 1f)]
        public float factor = 0.7f;

        [Tooltip("Lățimea unei repetări a imaginii, în unități (0 = stratul nu se repetă).")]
        public float repetare = 0f;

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
            float x = m_Start.x + (camera.position.x - m_CameraStart + OrbitaCamerei.Deplasare) * factor;
            if (repetare > 0f)
                x += Mathf.Round((camera.position.x - x) / repetare) * repetare;
            transform.position = new Vector3(x, m_Start.y, m_Start.z);
        }
    }
}
