using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A little depth in a view, with the mouse: the front (the fence, the road) moves more than what is behind it, as
    /// if the head moved. Both are drawn a little larger, so no edge shows when they move.
    /// </summary>
    public class ParalaxaSat : MonoBehaviour
    {
        public Transform spate, fata;
        [Tooltip("Cât se mută fiecare la marginea ecranului, în pixeli (la 1080).")]
        public float pixeliSpate = 5f, pixeliFata = 14f;
        public float netezire = 4f;

        Vector2 m_P;

        void OnEnable()
        {
            m_P = Vector2.zero;
            Pune();
        }

        void Update()
        {
            var cam = Camera.main;
            Vector2 tinta = Vector2.zero;
            var nav = SatNavigare.Instanta;
            if (cam != null && (nav == null || !nav.Trece))
            {
                var m = InterfataSat.Mouse;
                tinta = new Vector2(Mathf.Clamp(m.x / Screen.width * 2f - 1f, -1f, 1f), Mathf.Clamp(m.y / Screen.height * 2f - 1f, -1f, 1f));
            }
            m_P = Vector2.Lerp(m_P, tinta, 1f - Mathf.Exp(-netezire * Time.deltaTime));
            Pune();
        }

        void Pune()
        {
            Muta(spate, pixeliSpate);
            Muta(fata, pixeliFata);
        }

        void Muta(Transform t, float px)
        {
            if (t == null) return;
            float s = 1f + 2.4f * px / 1080f;
            t.localScale = new Vector3(s, s, 1f);
            t.localPosition = new Vector3(-m_P.x * px / 100f, -m_P.y * px * 0.6f / 100f, 0f);
        }
    }
}
