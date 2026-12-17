using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A picture of the village with its day and night versions (Act 1): the night one, drawn over the day one, shows as
    /// the night comes (<see cref="TimpSat.Noapte"/>). A variant takes the night picture's place between two hours (the
    /// tavern lit and full of people until it closes); the change between them fades over a second.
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

        [Tooltip("Cât ține trecerea de la o variantă la alta, în secunde.")]
        public float trecere = 1f;

        float[] m_Pondere;

        void Awake()
        {
            m_Pondere = new float[variante.Count + 1];
            Pune(Alege(), 1f);
        }

        int Alege()
        {
            float ora = TimpSat.Ora;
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
            float n = TimpSat.Noapte;
            if (stingeZiua) Alfa(zi, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 1f, n)));
            Alfa(noapte, n * m_Pondere[0]);
            for (int i = 0; i < variante.Count; i++)
                Alfa(variante[i].imagine, n * m_Pondere[i + 1]);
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
