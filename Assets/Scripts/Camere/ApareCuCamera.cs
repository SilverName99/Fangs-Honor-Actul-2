using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>
    /// A far layer that fades in (or out) as the camera goes by, for a walk from one place into another: the sky and
    /// the far hills change little by little instead of along the road, since they barely move with the camera
    /// (Tools/unity/FundalBuilder.cs, fade=). Only the alpha changes, so the time of day still colours it. With
    /// <see cref="urcare"/>, it also rises from lower down as it appears (and sinks as it goes): far hills that come up
    /// from behind the trees as the forest thins, instead of showing all at once above them (asked by the author).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [DefaultExecutionOrder(100)]   // after Paralaxa, which puts the layer back at its height each frame
    public class ApareCuCamera : MonoBehaviour
    {
        public Transform camera;

        [Tooltip("Apare (de la nevăzut la văzut) sau dispare.")]
        public bool apare = true;

        [Tooltip("Unde e camera când începe și când se termină schimbarea, în unități.")]
        public Vector2 schimbare;

        [Tooltip("Unde e camera când începe și când se termină schimbarea înapoi (y < x: niciuna).")]
        public Vector2 inapoi = new Vector2(1e9f, 0f);

        [Tooltip("Cât de jos stă cât e nevăzut, în unități; urcă la locul lui cât apare.")]
        public float urcare;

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

        void LateUpdate()
        {
            if (urcare != 0f)
                transform.position += Vector3.down * urcare * (1f - m_R.color.a);
        }
    }
}
