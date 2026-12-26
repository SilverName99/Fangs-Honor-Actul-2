using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// One view of the village, as in Act 1: the map, a zone (Vale's house from outside) or a place (the kitchen). Only
    /// the view you are in is active; <see cref="SatNavigare"/> goes from one to another. Its sound is the village's
    /// ambience, by day or by night, heard clear outside and muffled through the walls inside, with a second sound over
    /// it (the hearth in the kitchen), as in Act 1 (data/sunete.json).
    /// </summary>
    public class VedereSat : MonoBehaviour
    {
        public string id;
        public string nume;

        [Tooltip("Vederea în care duce „Înapoi” (gol = nu are; harta).")]
        public string parinte;

        [Tooltip("O cameră: se intră pe ușă (sunetul ușii, nu pașii).")]
        public bool interior;

        [Tooltip("Se vede vremea (ploaia, ceața): afară da, în camere și sub șopron nu.")]
        public bool cuVreme = true;

        /// <summary>It has a picture of its own for the night (the taproom has none: it keeps the evening's light).</summary>
        public bool CuNoapte
        {
            get
            {
                var fundal = transform.Find("Spate/Fundal");
                var zn = fundal != null ? fundal.GetComponent<ZiNoapte>() : null;
                return zn == null || zn.noapte != null || zn.variante.Count > 0;
            }
        }

        [Tooltip("Câte minute trec până ajungi aici, intrând (ca în Actul 1: 15 spre o zonă sau o hartă, 2 spre un loc). Ieșirea, înapoi, nu ia timp.")]
        public float minute;

        [Header("Sunetul")]
        public AudioClip ambiantaZi;
        public AudioClip ambiantaNoapte;
        [Range(0f, 1f)] public float volum = 1f;
        [Range(0f, 1f)] public float volumNoapte = 1f;

        [Tooltip("Cât de înfundat se aude (prin pereți): 0 = deloc, 1 = puțin, 2 = mult; noaptea, ce e scris la noapte.")]
        public int infundat, infundatNoapte;

        [Tooltip("Un al doilea sunet, clar, peste ambianță (focul din vatră).")]
        public AudioClip strat;
        [Range(0f, 1f)] public float volumStrat = 1f;
        [Tooltip("Între ce ore se aude al doilea sunet (muzica hanului, cât e lume în el); egale = mereu.")]
        public Vector2 stratOre;

        [System.Serializable]
        public class SunetLaOra
        {
            public AudioClip sunet;
            public float de, pana;
            [Range(0f, 1f)] public float volum = 1f;
            public int infundat;
        }

        [Tooltip("Între ore, alt sunet în locul ambianței (taverna închisă: satul; Actul 1, data/sunete.json): primul care se potrivește.")]
        public System.Collections.Generic.List<SunetLaOra> laOre = new System.Collections.Generic.List<SunetLaOra>();
    }
}
