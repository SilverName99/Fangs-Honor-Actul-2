using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>Follows a target horizontally with smoothing; the height stays fixed.</summary>
    public class CameraUrmarire : MonoBehaviour
    {
        [Tooltip("Ce urmărește camera.")]
        public Transform tinta;

        [Tooltip("Decalaj față de țintă (x: privește puțin înainte).")]
        public Vector2 decalaj = new Vector2(1.5f, 0f);

        [Tooltip("Cât de lin urmărește, în secunde.")]
        public float netezire = 0.3f;

        float m_Viteza;

        void LateUpdate()
        {
            if (tinta == null)
                return;
            var p = transform.position;
            float x = Mathf.SmoothDamp(p.x, tinta.position.x + decalaj.x, ref m_Viteza, netezire);
            transform.position = new Vector3(x, p.y, p.z);
        }
    }
}
