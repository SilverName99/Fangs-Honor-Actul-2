using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// Every fighter sheet the test panel (F2) can put in a fight: the allies who can join the group and the kinds of
    /// enemies. Made by Tools/unity/LuptatoriBuilder.cs from Surse/luptatori.txt, in Resources, so the panel finds it
    /// from any scene. A sheet without a prefab is not ready yet and stays out of the panel.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Lista luptătorilor")]
    public class ListaLuptatori : ScriptableObject
    {
        /// <summary>Its path under Resources.</summary>
        public const string Cale = "ListaLuptatori";

        [Tooltip("Cei care pot intra în grup, în ordinea din panou.")]
        public List<FisaLuptator> aliati = new List<FisaLuptator>();

        [Tooltip("Felurile de inamici, în ordinea din panou (și a locurilor, din față).")]
        public List<FisaLuptator> inamici = new List<FisaLuptator>();

        public static ListaLuptatori Incarca() => Resources.Load<ListaLuptatori>(Cale);
    }
}
