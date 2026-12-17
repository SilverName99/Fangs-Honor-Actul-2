using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// Which hand holds a torch in each of a character's drawings, and the fist closed on its handle (made by
    /// Tools/unity/PumnBuilder.cs from the pictures of Tools/img/pumn_torta.py). The road scenes give a torch these
    /// hands (Tools/unity/FundalBuilder.cs); a character without it holds the torch in the hands the scene names.
    /// </summary>
    public class TortaInMana : MonoBehaviour
    {
        [System.Serializable]
        public class Prindere
        {
            [Tooltip("Desenul (copilul personajului): Mers, Odihna.")]
            public string desen;

            [Tooltip("Osul mâinii care ține torța în desenul acesta.")]
            public string os;

            [Tooltip("Unde e apucată torța, în coordonatele osului.")]
            public Vector2 apucare;

            [Tooltip("Pumnul strâns pe mâner, cu pivotul pe încheietură.")]
            public Sprite pumn;

            [Tooltip("Unghiul torței când mâna stă ca în desen.")]
            public float unghi = -40f;
        }

        public List<Prindere> prinderi = new List<Prindere>();
    }
}
