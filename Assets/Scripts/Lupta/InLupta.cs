using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>A fighter in a fight: their side, their place and their strike images. Put on by <see cref="AsezareLupta"/>.</summary>
    public class InLupta : MonoBehaviour
    {
        [Tooltip("Aliat (în stânga) sau inamic (în dreapta).")]
        public bool aliat;

        [Tooltip("Locul, în ordinea în care se umplu (0 = în față, jos).")]
        public int loc;

        [Tooltip("Imaginile lui de lovitură.")]
        public ImaginiLovitura imagini;
    }
}
