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

        [Tooltip("Strălucirile pieselor de noapte (altă imagine, altă margine): vin în locul celorlalte pe măsură ce se înnoptează.")]
        public List<SpriteRenderer> straluciriNoapte = new List<SpriteRenderer>();

        [Tooltip("Strălucește puțin și fără mouse (zonele fără piesă).")]
        public bool vizibila;

        [Tooltip("Cât de tare strălucește sub mouse (0..1).")]
        public float aprinsa = 1f;

        [Tooltip("Cât de tare strălucește în repaus, ziua și noaptea (doar dacă e vizibilă). Pe ploaie și ceață, ca noaptea; un om, în ceață, mai tare.")]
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
            m_Om = GetComponent<PersonajSat>();
            var v = GetComponentInParent<VedereSat>(true);
            m_Vreme = v == null || v.cuVreme;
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

        float m_A = -1f, m_P = 1f, m_N;
        PersonajSat m_Om;            // who it is, when it is somebody
        bool m_Vreme = true;         // the weather is seen where it is (not in a room)
        bool m_Raspunde = true;
        float m_Intreb;

        // whoever has nothing to say now is not outlined at rest: only what answers is
        bool Raspunde()
        {
            if (string.IsNullOrEmpty(discutie) || discutie.StartsWith("@")) return true;
            if (Time.unscaledTime >= m_Intreb)
            {
                m_Intreb = Time.unscaledTime + 0.5f;
                m_Raspunde = PovesteaSat.AreCeSpune(discutie);
            }
            return m_Raspunde;
        }

        // How bright it is at rest: fainter as the picture gets darker (over a dark picture the same pale line would be its
        // brightest thing). The fog makes the picture paler, not darker, and stands before the people: their line is drawn
        // stronger in it, to be seen as in fair weather.
        float InRepaus()
        {
            // (outside the dusk darkens the picture long before the night's own comes; in a room the evening's light stays until then)
            float intuneric = m_Vreme ? TimpSat.Intuneric : TimpSat.Noapte;
            if (m_Om == null) return Mathf.Lerp(repaus.x, repaus.y, Mathf.Max(intuneric, m_Vreme ? TimpSat.Acoperit : 0f));
            float ploaie = m_Vreme ? Mathf.Clamp01(TimpSat.Ploaie * 1.6f) : 0f, ceata = m_Vreme ? TimpSat.Ceata : 0f;
            return Mathf.Lerp(repaus.x, repaus.y, Mathf.Max(intuneric, ploaie)) * (1f + 0.5f * ceata);
        }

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
            // (not while one talks: then nothing in the picture is pressed)
            // (a way with its name on a plate answers through the plate: its outline, half under the interface, was a scrawl)
            float tinta = Sub ? string.IsNullOrEmpty(eticheta) ? aprinsa : 0f : vizibila && string.IsNullOrEmpty(eticheta) && !PovesteaSat.Deschisa && Raspunde() ? InRepaus() : 0f;
            float a = m_A < 0f ? tinta : Mathf.MoveTowards(m_A, tinta, Time.deltaTime / 0.25f);
            float p = m_Om != null ? m_Om.Prezent : 1f;   // someone's outline comes and goes with him
            float n = straluciriNoapte.Count > 0 ? TimpSat.Noapte : 0f;
            if (Mathf.Abs(a - m_A) < 0.001f && Mathf.Abs(p - m_P) < 0.001f && Mathf.Abs(n - m_N) < 0.001f) return;
            m_A = a;
            m_P = p;
            m_N = n;
            a *= p * p;
            foreach (var s in straluciri) Aprinde(s, a * (1f - n));
            foreach (var s in straluciriNoapte) Aprinde(s, a * n);
        }

        static void Aprinde(SpriteRenderer s, float a)
        {
            if (s == null) return;
            var c = s.color;
            c.a = a;
            s.color = c;
            s.enabled = a > 0.001f;
        }
    }
}
