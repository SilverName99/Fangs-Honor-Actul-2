using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// A fighter's sheet: name, faces, numbers, weapon and set, abilities (all, the known ones and the 4 active ones at
    /// the start) and strike images. Made by Tools/unity/LuptatoriBuilder.cs from Surse/luptatori.txt; each fighter in a
    /// fight gets a copy of its numbers (<see cref="InLupta"/>).
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Fișa luptătorului")]
    public class FisaLuptator : ScriptableObject
    {
        public string nume;

        [Tooltip("Ce face (se vede la mouse peste un inamic).")]
        [TextArea] public string descriere;

        [Tooltip("Fața, mică (rândul rundei, grilele din colțuri).")]
        public Sprite fata;

        [Tooltip("Portretul din panoul de jos.")]
        public Sprite portret;

        public Sprite arma;

        [Tooltip("Setul purtat (gol = niciunul).")]
        public Sprite set;

        public string numeSet;

        public int viata = 30;
        public int armura;
        public int viteza = 5;
        public int precizie = 85;
        public int eschiva = 5;
        public int dauneMin = 4;
        public int dauneMax = 8;
        public int critic = 5;

        [Tooltip("Toate abilitățile, în ordinea din carte.")]
        public List<Abilitate> abilitati = new List<Abilitate>();

        [Tooltip("Cele știute.")]
        public List<Abilitate> stiute = new List<Abilitate>();

        [Tooltip("Cele active la început (cel mult 4).")]
        public List<Abilitate> active = new List<Abilitate>();

        /// <summary>Abilities unlocked for trying them out (the test panel, F2), without changing the sheets on disk: such
        /// as Vale's Tăietura largă, which he learns in the tutorial.</summary>
        public static readonly HashSet<Abilitate> Deblocate = new HashSet<Abilitate>();

        /// <summary>Whether he knows it (or it is unlocked for a try).</summary>
        public bool Stie(Abilitate a) => a != null && (stiute.Contains(a) || Deblocate.Contains(a));

        [Tooltip("Imaginile lui de lovitură (cea obișnuită și cea lovit).")]
        public ImaginiLovitura imagini;

        [Tooltip("El pe câmp: prefab-ul cu statul în luptă (gol = încă nu e gata).")]
        public GameObject prefab;

        [Tooltip("Cine e, când același personaj are mai multe fișe (de exemplu Kaia pe jos și Kaia pe Ember): în grup intră doar una. Gol = numele.")]
        public string persoana;

        /// <summary>Who this sheet is: two sheets of the same person never fight in one group.</summary>
        public string Persoana => string.IsNullOrEmpty(persoana) ? nume : persoana;
    }
}
