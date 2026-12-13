using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>
    /// A far layer that fades in (or out) as the camera goes by, for a walk from one place into another: the sky and
    /// the far hills change little by little instead of along the road, since they barely move with the camera
    /// (Tools/unity/FundalBuilder.cs, fade=). Only the alpha changes, so the time of day still colours it.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ApareCuCamera : MonoBehaviour
    {
        public Transform camera;

        [Tooltip("Apare (de la nevăzut la văzut) sau dispare.")]
        public bool apare = true;

        [Tooltip("Unde e camera când începe și când se termină schimbarea, în unități.")]
        public Vector2 schimbare;

        [Tooltip("Unde e camera când începe și când se termină schimbarea înapoi (y < x: niciuna).")]
        public Vector2 inapoi = new Vector2(1e9f, 0f);

        SpriteRenderer m_R;

        void Awake() => m_R = GetComponent<SpriteRenderer>();

        void Update()
        {
            if (camera == null)
                return;
            float x = camera.position.x;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(schimbare.x, schimbare.y, x));
            if (inapoi.y > inapoi.x)
                t *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inapoi.x, inapoi.y, x));
            var c = m_R.color;
            c.a = apare ? t : 1f - t;
            m_R.color = c;
        }
    }
}
