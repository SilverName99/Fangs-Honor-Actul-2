using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// The time of day of a scene, from lights and colours only (no other images): each moment sets the colour and
    /// strength of the global 2D light, a colour for each background layer, how lit the torches are and how visible
    /// the stars are. Keys 1-4 (or <see cref="Schimba"/>) go to another moment with a smooth change. S shows or hides
    /// the stars. A scene loaded with <see cref="Cerut"/> set starts at that moment.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]   // statics back to their start values on each Play
    public partial class MomentulZilei : MonoBehaviour
    {
        [System.Serializable]
        public class Moment
        {
            public string nume;

            [Tooltip("Culoarea luminii generale 2D.")]
            public Color lumina = Color.white;

            [Tooltip("Tăria luminii generale.")]
            public float intensitate = 1f;

            [Tooltip("Culoarea fiecărui strat, în ordinea din „Straturi”.")]
            public Color[] straturi = new Color[0];

            [Tooltip("Cât de aprinse sunt torțele (0..1).")]
            [Range(0f, 1f)] public float torte;

            [Tooltip("Cât de mult se văd stelele (0..1).")]
            [Range(0f, 1f)] public float stele;
        }

        /// <summary>The moment the next scene starts with (set by the test panel); null: the scene's own.</summary>
        public static int? Cerut;

        public Light2D luminaGenerala;

        [Tooltip("Straturile fundalului, cele care își schimbă culoarea.")]
        public SpriteRenderer[] straturi = new SpriteRenderer[0];

        [Tooltip("Torțele aprinse după moment.")]
        public List<Torta> torte = new List<Torta>();

        [Tooltip("Stelele (opțional).")]
        public ParticleSystem stele;

        [Tooltip("Dacă se văd stelele (când momentul le are).")]
        public bool cuStele = true;

        public List<Moment> momente = new List<Moment>();

        [Tooltip("Momentul de la pornire (0 = primul).")]
        public int laPornire = 1;

        [Tooltip("Cât ține trecerea de la un moment la altul, în secunde.")]
        public float durata = 2f;

        [Tooltip("Dacă tastele 1-4 și S lucrează.")]
        public bool taste = true;

        public int Curent { get; private set; }

        Moment m_De, m_Spre;
        float m_T = 1f;
        float m_Stele;
        MaterialPropertyBlock m_Bloc;
        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");

        void Start()
        {
            Curent = Mathf.Clamp(Cerut ?? laPornire, 0, momente.Count - 1);
            AplicaAcum(Curent);
        }

        /// <summary>Goes to moment i over <see cref="durata"/> seconds.</summary>
        public void Schimba(int i)
        {
            if (i < 0 || i >= momente.Count)
                return;
            m_De = Acum();
            m_Spre = momente[i];
            m_T = 0f;
            Curent = i;
        }

        /// <summary>Moment i at once (also in edit mode).</summary>
        public void AplicaAcum(int i)
        {
            if (i < 0 || i >= momente.Count)
                return;
            Curent = i;
            m_T = 1f;
            m_Spre = momente[i];
            Aplica(m_Spre);
        }

        void Update()
        {
            var k = Keyboard.current;
            if (taste && k != null)
            {
                Key[] cifre = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6 };
                for (int i = 0; i < Mathf.Min(cifre.Length, momente.Count); i++)
                    if (k[cifre[i]].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame)
                        Schimba(i);
                if (k.sKey.wasPressedThisFrame)
                {
                    cuStele = !cuStele;
                    Aplica(Acum());
                }
            }
            if (m_T < 1f)
            {
                m_T = Mathf.Min(1f, m_T + Time.deltaTime / Mathf.Max(0.01f, durata));
                float s = m_T * m_T * (3f - 2f * m_T);
                Aplica(Amesteca(m_De, m_Spre, s));
            }
        }

        // What is shown now (during a change, part way).
        Moment Acum()
        {
            var m = new Moment
            {
                nume = "acum",
                lumina = luminaGenerala != null ? luminaGenerala.color : Color.white,
                intensitate = luminaGenerala != null ? luminaGenerala.intensity : 1f,
                straturi = new Color[straturi.Length],
                torte = torte.Count > 0 && torte[0] != null ? torte[0].aprinsa : 0f,
                stele = m_Stele,
            };
            for (int i = 0; i < straturi.Length; i++)
                m.straturi[i] = straturi[i] != null ? straturi[i].color : Color.white;
            return m;
        }

        static Moment Amesteca(Moment a, Moment b, float t)
        {
            var m = new Moment
            {
                lumina = Color.Lerp(a.lumina, b.lumina, t),
                intensitate = Mathf.Lerp(a.intensitate, b.intensitate, t),
                straturi = new Color[Mathf.Max(a.straturi.Length, b.straturi.Length)],
                torte = Mathf.Lerp(a.torte, b.torte, t),
                stele = Mathf.Lerp(a.stele, b.stele, t),
            };
            for (int i = 0; i < m.straturi.Length; i++)
                m.straturi[i] = Color.Lerp(i < a.straturi.Length ? a.straturi[i] : Color.white, i < b.straturi.Length ? b.straturi[i] : Color.white, t);
            return m;
        }

        void Aplica(Moment m)
        {
            if (luminaGenerala != null)
            {
                luminaGenerala.color = m.lumina;
                luminaGenerala.intensity = m.intensitate;
            }
            for (int i = 0; i < straturi.Length && i < m.straturi.Length; i++)
                if (straturi[i] != null)
                {
                    var c = m.straturi[i];
                    c.a = straturi[i].color.a;
                    straturi[i].color = c;
                }
            foreach (var t in torte)
                if (t != null)
                    t.aprinsa = m.torte;
            m_Stele = m.stele;
            if (stele != null)
            {
                float a = cuStele ? m.stele : 0f;
                var r = stele.GetComponent<ParticleSystemRenderer>();
                m_Bloc ??= new MaterialPropertyBlock();
                r.GetPropertyBlock(m_Bloc);
                m_Bloc.SetColor(k_BaseColor, new Color(1f, 1f, 1f, a));
                r.SetPropertyBlock(m_Bloc);
                r.enabled = a > 0.001f;
            }
        }
    }
}
