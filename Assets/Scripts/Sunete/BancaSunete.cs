using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sunete
{
    /// <summary>
    /// The game's sound effects, by kind (a sword's blow, the rays of light, the smith's hammer...), each kind with its
    /// variants to choose from (asked by the author, 14 December 2026). Made by Tools/unity/SuneteBuilder.cs from
    /// Surse/sunete.txt; the sounds panel (F3, <see cref="PanouSunete"/>) plays them so the author picks.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Sunetele", fileName = "Sunete")]
    public class BancaSunete : ScriptableObject
    {
        [Serializable]
        public class Varianta
        {
            public AudioClip clip;
            [Tooltip("De unde e: pachetul, autorul, licența.")]
            public string sursa;
        }

        [Serializable]
        public class Fel
        {
            [Tooltip("Cheia, ca în Surse/sunete.txt (și în alegerile autorului).")]
            public string cheie;
            public string nume;
            [Tooltip("Unde se aude în joc.")]
            public string descriere;
            public List<Varianta> variante = new List<Varianta>();
        }

        public List<Fel> feluri = new List<Fel>();

        [Uitat("a file of the game")] static BancaSunete s_Toate;

        /// <summary>The one in Resources (null if there is none yet).</summary>
        public static BancaSunete Toate => s_Toate != null ? s_Toate : s_Toate = Resources.Load<BancaSunete>("Sunete");
    }
}
