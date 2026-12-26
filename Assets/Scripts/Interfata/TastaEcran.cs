using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// F: the full screen on and off, in every scene, as the options' button does. (It was heard by the test panel, F2, which a
    /// final game does not have.) While something is written in the sounds' panel (F3) it does not hear the letter: that
    /// panel keeps the keys to itself.
    /// </summary>
    public class TastaEcran : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Porneste()
        {
            var go = new GameObject("Tasta F");
            DontDestroyOnLoad(go);
            go.AddComponent<TastaEcran>();
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.fKey.wasPressedThisFrame) Joc.ComutaEcranComplet();
        }
    }
}
