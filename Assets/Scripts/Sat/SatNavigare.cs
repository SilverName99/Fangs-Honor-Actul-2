using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Goes through the village as in Act 1: map → zone → place. Under the mouse, the thing in front glows and its card
    /// shows; a click on it goes in: the camera comes down towards it while the screen goes dark, and the new view opens
    /// settling into place. "Înapoi" (or Esc, or the right button) goes back out: the camera rises, and the view you go
    /// back to opens from close over the place you left. The camera always shows the whole 1920×1080 picture, cut at
    /// the sides or top on screens of another shape, never beyond it.
    /// </summary>
    public class SatNavigare : MonoBehaviour
    {
        public Camera cam;
        public List<VedereSat> vederi = new List<VedereSat>();
        public string start = "harta";
        public InterfataSat interfata;
        public AmbiantaSat ambianta;

        [Tooltip("Jumătatea înălțimii scenei de 1920×1080, în unități (100 de pixeli pe unitate).")]
        public float jumatate = 5.4f;

        [Tooltip("Cât ține coborârea spre un loc și cât așezarea în vederea nouă, în secunde.")]
        public float coborare = 0.55f, asezare = 0.65f;

        /// <summary>The view asked at start (tests).</summary>
        public static string Cerut;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaCererea() => Cerut = null;

        [Tooltip("Vremea (ploaia, ceața): se vede doar în vederile de afară.")]
        public GameObject vreme;

        public static SatNavigare Instanta { get; private set; }
        public VedereSat Curenta { get; private set; }
        public bool Trece { get; private set; }

        TintaSat m_Sub;

        void Awake() => Instanta = this;

        void Start()
        {
            if (cam == null) cam = Camera.main;
            Benzi();
            foreach (var v in vederi) v.gameObject.SetActive(false);
            Arata(Gaseste(Cerut ?? start));
            Cerut = null;
            Incadreaza(Vector2.zero, 1f);
            if (interfata != null) interfata.inapoi = Inapoi;
        }

        public VedereSat Gaseste(string id) => vederi.Find(v => v.id == id);

        /// <summary>Opens a view at once, with no animation (tests, start).</summary>
        public void Arata(VedereSat v)
        {
            if (v == null) return;
            if (Curenta != null) Curenta.gameObject.SetActive(false);
            Curenta = v;
            v.gameObject.SetActive(true);
            if (vreme != null) vreme.SetActive(v.cuVreme);
            if (interfata != null) interfata.Vedere(v);
            if (ambianta != null) ambianta.Pune(v);
            Sub(null);
        }

        public void Arata(string id) => Arata(Gaseste(id));

        // the whole picture, always (asked by the author: the church was cut at the top on a wide window); on a screen
        // of another shape, dark bands beside it or above and below it
        float Plin => Mathf.Max(jumatate, jumatate * 16f / 9f / Mathf.Max(0.1f, cam.aspect));

        void Benzi()
        {
            var alb = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                                    new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width);
            float w = jumatate * 16f / 9f, h = jumatate, d = 60f;
            var benzi = new GameObject("Benzi");
            benzi.transform.SetParent(transform, false);
            foreach (var (poz, marime) in new[]
            {
                (new Vector2(-w - d / 2f, 0f), new Vector2(d, 2f * (h + d))), (new Vector2(w + d / 2f, 0f), new Vector2(d, 2f * (h + d))),
                (new Vector2(0f, h + d / 2f), new Vector2(2f * (w + d), d)), (new Vector2(0f, -h - d / 2f), new Vector2(2f * (w + d), d)),
            })
            {
                var go = new GameObject("Banda");
                go.transform.SetParent(benzi.transform, false);
                go.transform.position = poz;
                go.transform.localScale = new Vector3(marime.x, marime.y, 1f);
                var s = go.AddComponent<SpriteRenderer>();
                s.sprite = alb;
                s.color = new Color(0.02f, 0.02f, 0.025f);
                s.sortingOrder = 32700;
            }
        }

        /// <summary>Puts the camera over a point, at a part of the full size, kept inside the picture.</summary>
        void Incadreaza(Vector2 c, float parte)
        {
            float s = Plin * parte;
            float hx = jumatate * 16f / 9f - s * cam.aspect, hy = jumatate - s;
            c.x = Mathf.Clamp(c.x, -Mathf.Max(0f, hx), Mathf.Max(0f, hx));
            c.y = Mathf.Clamp(c.y, -Mathf.Max(0f, hy), Mathf.Max(0f, hy));
            cam.orthographicSize = s;
            cam.transform.position = new Vector3(c.x, c.y, cam.transform.position.z);
        }

        void Update()
        {
            if (cam == null || Curenta == null) return;
            if (!Trece) Incadreaza(cam.transform.position, cam.orthographicSize / Plin);
            var mouse = Mouse.current;
            if (Trece || mouse == null) return;

            bool peUi = InterfataSat.MouseTest == null && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            Vector2 p = cam.ScreenToWorldPoint(InterfataSat.Mouse);
            Sub(peUi ? null : CeEsteLa(p));

            if (mouse.leftButton.wasPressedThisFrame && m_Sub != null && !peUi)
                Clic(m_Sub);
            var k = Keyboard.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || mouse.rightButton.wasPressedThisFrame)
                Inapoi();
        }

        void Sub(TintaSat t)
        {
            if (t == m_Sub) return;
            if (m_Sub != null) m_Sub.Sub = false;
            m_Sub = t;
            if (t != null) t.Sub = true;
            if (interfata != null && !interfata.AreMesaj) interfata.Fisa(t);
        }

        /// <summary>What can be clicked at a point: of all the pieces there, the one drawn in front.</summary>
        public TintaSat CeEsteLa(Vector2 p)
        {
            TintaSat ales = null;
            int ordine = int.MinValue;
            foreach (var c in Physics2D.OverlapPointAll(p))
            {
                var t = c.GetComponentInParent<TintaSat>();
                if (t == null || !t.isActiveAndEnabled) continue;
                var sr = c.GetComponent<SpriteRenderer>();
                int o = sr != null ? sr.sortingOrder : 0;
                if (o > ordine)
                {
                    ordine = o;
                    ales = t;
                }
            }
            return ales;
        }

        void Clic(TintaSat t)
        {
            string blocat = t.blocat?.Invoke();
            if (blocat != null)
            {
                interfata?.Mesaj(t.nume, blocat);
                return;
            }
            var v = string.IsNullOrEmpty(t.vedere) ? null : Gaseste(t.vedere);
            if (v == null)
            {
                interfata?.Mesaj(t.nume, "Încă nu se poate intra.");
                return;
            }
            StartCoroutine(Treci(v, t, true));
        }

        public void Inapoi()
        {
            if (Trece || Curenta == null || string.IsNullOrEmpty(Curenta.parinte)) return;
            var v = Gaseste(Curenta.parinte);
            if (v != null) StartCoroutine(Treci(v, null, false));
        }

        /// <summary>Goes into a view as if its door on the current one were clicked (tests).</summary>
        public void Mergi(string id)
        {
            var v = Gaseste(id);
            if (v == null || Trece) return;
            TintaSat usa = null;
            foreach (var t in Curenta.GetComponentsInChildren<TintaSat>())
                if (t.vedere == id) usa = t;
            StartCoroutine(Treci(v, usa, v.parinte == Curenta.id));
        }

        IEnumerator Treci(VedereSat spre, TintaSat prin, bool intra)
        {
            Trece = true;
            Sub(null);
            var din = Curenta;
            if (ambianta != null) ambianta.Pasi(intra ? spre.interior : din.interior);

            // out: down towards the place clicked, or up from the view, while it goes dark
            Vector2 c0 = cam.transform.position;
            float p0 = cam.orthographicSize / Plin;
            Vector2 c1 = intra && prin != null ? (Vector2)prin.Margini.center : c0;
            float p1 = intra ? 0.42f : 0.8f;   // going out: a little closer to the middle as it darkens (the camera may not go past the picture)
            for (float t = 0f; t < 1f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / coborare);
                float e = t * t;
                if (intra) Incadreaza(Vector2.Lerp(c0, c1, e), Mathf.Lerp(p0, p1, e));
                else Incadreaza(c0, Mathf.Lerp(p0, p1, e));
                interfata?.Negru(Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 1f, t)));
                yield return null;
            }

            Arata(spre);

            // in: settling from a little closer (going in), or from over the place you left (going out)
            Vector2 d0 = Vector2.zero;
            float q0 = 1.15f;
            if (!intra)
            {
                foreach (var t in spre.GetComponentsInChildren<TintaSat>())
                    if (t.vedere == din.id)
                    {
                        d0 = t.Margini.center;
                        q0 = 0.45f;
                    }
            }
            for (float t = 0f; t < 1f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / asezare);
                float e = 1f - (1f - t) * (1f - t);
                Incadreaza(Vector2.Lerp(d0, Vector2.zero, e), Mathf.Lerp(q0, 1f, e));
                interfata?.Negru(1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.7f, t)));
                yield return null;
            }
            interfata?.Negru(0f);
            Trece = false;
        }
    }
}
