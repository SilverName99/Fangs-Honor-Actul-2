using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A picture of the village with its day and night versions (Act 1): the night one, drawn over the day one, shows as
    /// the night comes (<see cref="TimpSat.Noapte"/>: in a second or two). A variant takes the night picture's place between two hours (the
    /// tavern lit and full of people until it closes); the change between them fades over a second. Other pictures may
    /// show over the day one between two hours, day or night (the taproom at lunch, in the afternoon, full at night).
    /// </summary>
    public class ZiNoapte : MonoBehaviour
    {
        [Serializable]
        public class Varianta
        {
            public SpriteRenderer imagine;
            [Tooltip("De la ora (0..24).")] public float de;
            [Tooltip("Până la ora (0..24; mai mică decât „de” = trece de miezul nopții).")] public float pana;
        }

        public SpriteRenderer zi;
        public SpriteRenderer noapte;

        [Tooltip("Ziua se stinge sub noapte (piesele: imaginea de noapte nu acoperă exact aceeași formă).")]
        public bool stingeZiua;
        public List<Varianta> variante = new List<Varianta>();

        [Tooltip("Peste imaginea de zi, între ore, și ziua și noaptea (sala tavernei la prânz, după-amiază, plină).")]
        public List<Varianta> peste = new List<Varianta>();

        [Tooltip("Între ce ore nu se vede deloc (grâul care se mișcă, cât imaginea de dimineață are secerători în lan); egale = mereu se vede.")]
        public Vector2 ascuns;

        [Tooltip("Cât ține trecerea de la o variantă la alta, în secunde.")]
        public float trecere = 1f;

        float[] m_Pondere, m_Peste;
        float m_Ascuns;

        float Ascuns => ascuns.x != ascuns.y && TimpSat.Intre(TimpSat.OraLocului, ascuns.x, ascuns.y) ? 1f : 0f;

        void Awake()
        {
            m_Pondere = new float[variante.Count + 1];
            m_Peste = new float[peste.Count];
        }

        // the view comes on the screen, perhaps at another hour than one left it: the picture of this hour, at once
        void OnEnable()
        {
            m_Ascuns = Ascuns;
            Pune(Alege(), 1f);
            PunePeste(1f);
        }

        void PunePeste(float pas)
        {
            int ales = -1;
            for (int i = 0; i < peste.Count && ales < 0; i++)
                if (TimpSat.Intre(TimpSat.OraLocului, peste[i].de, peste[i].pana))
                    ales = i;
            for (int i = 0; i < peste.Count; i++)
            {
                m_Peste[i] = Mathf.MoveTowards(m_Peste[i], i == ales ? 1f : 0f, pas);
                Alfa(peste[i].imagine, m_Peste[i]);
            }
        }

        int Alege()
        {
            float ora = TimpSat.OraLocului;
            for (int i = 0; i < variante.Count; i++)
                if (TimpSat.Intre(ora, variante[i].de, variante[i].pana))
                    return i + 1;
            return 0;
        }

        void Pune(int ales, float pas)
        {
            for (int i = 0; i < m_Pondere.Length; i++)
                m_Pondere[i] = Mathf.MoveTowards(m_Pondere[i], i == ales ? 1f : 0f, pas);
        }

        void LateUpdate()
        {
            Pune(Alege(), Time.deltaTime / Mathf.Max(0.01f, trecere));
            PunePeste(Time.deltaTime / Mathf.Max(0.01f, trecere));
            float n = TimpSat.Noapte;
            m_Ascuns = Mathf.MoveTowards(m_Ascuns, Ascuns, Time.deltaTime / Mathf.Max(0.01f, trecere));
            float vad = 1f - m_Ascuns;
            if (stingeZiua) Alfa(zi, vad * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 1f, n))));
            else if (ascuns.x != ascuns.y) Alfa(zi, vad);
            // the variants lie over the night's picture, the later ones on top; while one fades into another, each gets what the ones
            // over it leave, so that together they cover the day as much as the night has come (it used to flash through them)
            float deasupra = 0f;
            for (int i = variante.Count - 1; i >= 0; i--)
            {
                float a = n * m_Pondere[i + 1];
                Alfa(variante[i].imagine, a / Mathf.Max(0.001f, 1f - deasupra));
                deasupra += a;
            }
            Alfa(noapte, n * m_Pondere[0] / Mathf.Max(0.001f, 1f - deasupra) * vad);
        }

        static void Alfa(SpriteRenderer sr, float a)
        {
            if (sr == null) return;
            var c = sr.color;
            if (Mathf.Abs(c.a - a) < 0.002f) return;
            c.a = a;
            sr.color = c;
            sr.enabled = a > 0.002f;
        }
    }
}
