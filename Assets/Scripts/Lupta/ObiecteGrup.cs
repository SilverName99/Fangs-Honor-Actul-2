using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>What a fight item does to the one at turn.</summary>
    public enum EfectObiect
    {
        /// <summary>Gives back <see cref="ObiecteGrup.Obiect.tarie"/> health.</summary>
        Vindecare,
        /// <summary>Stops bleeding and gives back <see cref="ObiecteGrup.Obiect.tarie"/> health.</summary>
        Pansament,
        /// <summary>Encourages: <see cref="ObiecteGrup.Obiect.tarie"/> precision and critical chance more for 3 rounds.</summary>
        Vigoare,
    }

    /// <summary>
    /// The group's fight items, shown on the right of the bottom panel; using one is free (does not end the turn), as in
    /// DD. Made by Tools/unity/LuptatoriBuilder.cs from Surse/luptatori.txt.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Obiectele grupului")]
    public class ObiecteGrup : ScriptableObject
    {
        [System.Serializable]
        public class Obiect
        {
            public string nume;
            public Sprite iconita;
            [Tooltip("Câte are grupul la începutul jocului; câte are acum: Grupul.CateObiecte.")]
            public int cate = 1;
            public EfectObiect efect;
            public int tarie;
            [TextArea] public string descriere;
        }

        public List<Obiect> obiecte = new List<Obiect>();
    }
}
