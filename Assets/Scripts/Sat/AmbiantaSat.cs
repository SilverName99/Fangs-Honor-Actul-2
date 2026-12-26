using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The village's sound, as in Act 1: each view's ambience (day and night mixed by <see cref="TimpSat.Noapte"/>),
    /// heard clear or muffled, with a second sound over it. A sound that goes on from one view to the next (the village
    /// heard from the map, then through the kitchen's walls) is not started again: only its loudness and muffling move
    /// slowly to the new ones. Some sounds come at an hour of the day (the cock at dawn, the church bell at noon), once
    /// each time the hour passes, and only outside.
    /// </summary>
    public class AmbiantaSat : MonoBehaviour
    {
        [Serializable]
        public class LaOra
        {
            public AudioClip sunet;
            [Tooltip("Ora (0..24).")] public float ora;
            [Range(0f, 1f)] public float volum = 0.7f;
        }

        [Range(0f, 1f)] public float volumGeneral = 0.8f;

        [Tooltip("Cât durează potrivirea, în secunde.")]
        public float trecere = 1.2f;

        public List<LaOra> laOre = new List<LaOra>();

        [Tooltip("Pașii (hartă ↔ zonă), ușa (zonă ↔ cameră) și ușa încuiată.")]
        public AudioClip pasi, usa, usaIncuiata;

        [System.Serializable]
        public class VolumFisier
        {
            public AudioClip sunet;
            public float cat = 1f;
        }

        [Tooltip("Cât de tare e fiecare fișier față de celelalte (Actul 1: data/aranjare/volume_sunete.json).")]
        public List<VolumFisier> volumeFisiere = new List<VolumFisier>();

        class Sursa
        {
            public AudioSource a;
            public AudioLowPassFilter f;
            public float tinta, taiere = 22000f;
        }

        readonly Dictionary<AudioClip, Sursa> m_Surse = new Dictionary<AudioClip, Sursa>();
        VedereSat m_V;
        AudioSource m_Efect;
        float m_OraDinainte = -1f;

        static readonly float[] k_Taiere = { 22000f, 2600f, 1000f };

        public void Pune(VedereSat v) => m_V = v;

        public void Pasi(bool interior) => Efect(interior ? usa : pasi, interior ? 0.8f : 0.55f);

        public void Incuiat() => Efect(usaIncuiata, 0.8f);

        float CatDeTare(AudioClip c)
        {
            foreach (var v in volumeFisiere)
                if (v.sunet == c) return v.cat;
            return 1f;
        }

        public void Efect(AudioClip c, float volum)
        {
            if (c == null) return;
            if (m_Efect == null)
            {
                m_Efect = gameObject.AddComponent<AudioSource>();
                m_Efect.playOnAwake = false;
            }
            m_Efect.PlayOneShot(c, volum * volumGeneral * CatDeTare(c));
        }

        Sursa Ia(AudioClip c)
        {
            if (m_Surse.TryGetValue(c, out var s)) return s;
            var go = new GameObject("Sunet " + c.name);
            go.transform.SetParent(transform, false);
            s = new Sursa { a = go.AddComponent<AudioSource>(), f = go.AddComponent<AudioLowPassFilter>() };
            s.a.clip = c;
            s.a.loop = true;
            s.a.playOnAwake = false;
            s.a.volume = 0f;
            s.f.cutoffFrequency = 22000f;
            m_Surse[c] = s;
            return s;
        }

        // the layer over a view's sound, by its hours if it has any (the inn's music, while there is somebody in)
        static bool CuStrat(VedereSat v) =>
            v.strat != null && (v.stratOre.x == v.stratOre.y || TimpSat.Intre(TimpSat.Ora, v.stratOre.x, v.stratOre.y));

        void Update()
        {
            foreach (var s in m_Surse.Values) s.tinta = 0f;
            float n = TimpSat.Noapte;
            VedereSat.SunetLaOra acum = null;
            if (m_V != null)
                foreach (var l in m_V.laOre)
                    if (l.sunet != null && TimpSat.Intre(TimpSat.Ora, l.de, l.pana))
                    {
                        acum = l;
                        break;
                    }
            if (acum != null)
            {
                var s = Ia(acum.sunet);
                s.tinta = acum.volum;
                s.taiere = k_Taiere[Mathf.Clamp(acum.infundat, 0, 2)];
                if (CuStrat(m_V))
                {
                    var st = Ia(m_V.strat);
                    st.tinta = Mathf.Max(st.tinta, m_V.volumStrat);
                    st.taiere = 22000f;
                }
            }
            else if (m_V != null)
            {
                var v = m_V;
                bool doarZi = v.ambiantaNoapte == null || v.ambiantaNoapte == v.ambiantaZi;
                if (v.ambiantaZi != null)
                {
                    var s = Ia(v.ambiantaZi);
                    s.tinta = Mathf.Max(s.tinta, doarZi ? Mathf.Lerp(v.volum, v.volumNoapte, n) : v.volum * (1f - n));
                    s.taiere = k_Taiere[Mathf.Clamp(n > 0.5f ? v.infundatNoapte : v.infundat, 0, 2)];
                }
                if (!doarZi)
                {
                    var s = Ia(v.ambiantaNoapte);
                    s.tinta = Mathf.Max(s.tinta, v.volumNoapte * n);
                    s.taiere = k_Taiere[Mathf.Clamp(v.infundatNoapte, 0, 2)];
                }
                if (CuStrat(v))
                {
                    var s = Ia(v.strat);
                    s.tinta = Mathf.Max(s.tinta, v.volumStrat);
                    s.taiere = 22000f;
                }
            }

            // the night's camp has its own sound only (asked by the author): the rest goes quiet under it; and the
            // morning is not heard under the cards at the beginning, which speak of the evening before
            if (TaberaNoptii.Deschisa || CartoaneInceput.PeNegru)
                foreach (var s in m_Surse.Values) s.tinta = 0f;
            float pas = Time.deltaTime / Mathf.Max(0.05f, trecere);
            foreach (var s in m_Surse.Values)
            {
                float t = s.tinta * volumGeneral * CatDeTare(s.a.clip);
                s.a.volume = Mathf.MoveTowards(s.a.volume, t, pas);
                // the muffling moves in octaves, so a door closing sounds like one
                float lg = Mathf.MoveTowards(Mathf.Log(s.f.cutoffFrequency, 2f), Mathf.Log(s.taiere, 2f), pas * 6f);
                s.f.cutoffFrequency = Mathf.Pow(2f, lg);
                if (t > 0f && !s.a.isPlaying)
                {
                    s.a.time = UnityEngine.Random.Range(0f, s.a.clip.length * 0.9f);
                    s.a.Play();
                }
                else if (t <= 0f && s.a.volume <= 0.001f && s.a.isPlaying)
                    s.a.Stop();
            }

            // the sounds of an hour: once each time the clock goes past it, outside only
            float ora = TimpSat.Ora;
            if (m_OraDinainte >= 0f && m_V != null && !m_V.interior)
                foreach (var l in laOre)
                    if (l.sunet != null && Trecut(m_OraDinainte, ora, l.ora))
                        Efect(l.sunet, l.volum);
            m_OraDinainte = ora;
        }

        static bool Trecut(float de, float spre, float ora)
        {
            if (Mathf.Approximately(de, spre)) return false;
            if (spre < de) spre += 24f;   // over midnight
            if (ora < de) ora += 24f;
            return ora > de && ora <= spre;
        }
    }
}
