using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Something in the village you can click (a building on the map, a door, a path): it glows under the mouse like in
    /// Act 1 (a thin white edge and a golden glow around it) and leads to another view. The colliders are on its pieces
    /// (children with a SpriteRenderer); <see cref="SatNavigare"/> finds the one in front under the mouse. A place
    /// without a piece (a path, the forest's edge) glows a little even without the mouse, so it shows it can be clicked.
    /// </summary>
    public class TintaSat : MonoBehaviour
    {
        [Tooltip("Numele de sub mouse.")]
        public string nume;

        [Tooltip("Id-ul locului din program (cine e acolo acum); gol = id-ul obiectului.")]
        public string loc;

        [Tooltip("Vederea în care duce (VedereSat.id); gol = încă nu se poate intra.")]
        public string vedere;

        [Tooltip("Cine vorbește la clic (PovesteaSat: discuțiile lui); gol = nimeni.")]
        public string discutie;

        [Tooltip("Strălucirile (în spatele pieselor sau pe conturul zonei).")]
        public List<SpriteRenderer> straluciri = new List<SpriteRenderer>();

        [Tooltip("Strălucește puțin și fără mouse (zonele fără piesă).")]
        public bool vizibila;

        [Tooltip("Cât de tare strălucește sub mouse (0..1).")]
        public float aprinsa = 1f;

        [Tooltip("Cât de tare strălucește în repaus, ziua și noaptea (doar dacă e vizibilă). Pe ploaie și ceață, ca noaptea.")]
        public Vector2 repaus = new Vector2(0.24f, 0.1f);

        [Tooltip("Numele scris pe plăcuța de lemn de lângă drum (Spre pădure); gol = fără. Cu ea, conturul se aprinde doar sub mouse.")]
        public string eticheta;
        [Tooltip("Mijlocul plăcuței, în pixeli pe imaginea de 1920×1080.")]
        public Vector2 etichetaLa;

        /// <summary>How wide the plate came out (EticheteLocuri), in the picture's pixels; 0 = not made yet.</summary>
        public float EtichetaLatime { get; set; }

        [System.Serializable]
        public class Blocaj
        {
            [Tooltip("Locul și textul rândului din program (Miriam doarme) cât ține ușa încuiată, și ce spune Vale.")]
            public string loc, cand, mesaj;
        }

        [Tooltip("De ce e încuiat (primul rând din program care ține acum).")]
        public List<Blocaj> blocaje = new List<Blocaj>();

        /// <summary>Why it can't be entered now (Miriam asleep); null = it can.</summary>
        public System.Func<string> blocat;

        void Awake()
        {
            if (blocat == null && blocaje.Count > 0)
                blocat = () =>
                {
                    if (ProgramSat.Al == null) return null;
                    foreach (var b in blocaje)
                        if (ProgramSat.Al.Este(b.loc, b.cand, TimpSat.Ora)) return b.mesaj;
                    return null;
                };
        }

        /// <summary>The mouse is over it.</summary>
        public bool Sub { get; set; }

        float m_A = -1f;

        /// <summary>Where the camera goes when it comes in: the middle of its pieces, and their size.</summary>
        public Bounds Margini
        {
            get
            {
                var cs = GetComponentsInChildren<Collider2D>();
                if (cs.Length == 0) return new Bounds(transform.position, Vector3.one);
                var b = cs[0].bounds;
                for (int i = 1; i < cs.Length; i++) b.Encapsulate(cs[i].bounds);
                return b;
            }
        }

        void Update()
        {
            // fainter as the picture gets darker: over a dark picture the same pale line would be its brightest thing
            float tinta = Sub ? aprinsa : vizibila && string.IsNullOrEmpty(eticheta)
                ? Mathf.Lerp(repaus.x, repaus.y, Mathf.Max(TimpSat.Noapte, TimpSat.Acoperit)) : 0f;
            float a = m_A < 0f ? tinta : Mathf.MoveTowards(m_A, tinta, Time.deltaTime / 0.25f);
            if (Mathf.Abs(a - m_A) < 0.001f) return;
            m_A = a;
            foreach (var s in straluciri)
            {
                if (s == null) continue;
                var c = s.color;
                c.a = a;
                s.color = c;
                s.enabled = a > 0.001f;
            }
        }
    }
}
