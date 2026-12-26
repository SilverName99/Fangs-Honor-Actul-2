using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Test
{
    /// <summary>For a long test walk (from the forest into the plains and back): T makes time go four times faster, or
    /// back to normal. Everything speeds up together, so the steps still match the ground. (A final game does not hear it;
    /// the class stays, for a scene that still names it.)</summary>
    public class GrabesteTimpul : MonoBehaviour
    {
        [Tooltip("De câte ori mai repede, cu T.")]
        public float ori = 4f;

#if UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_INCLUDE_INSTRUMENTATION
        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.tKey.wasPressedThisFrame)
                Time.timeScale = Mathf.Approximately(Time.timeScale, 1f) ? ori : 1f;
        }

        void OnDisable() => Time.timeScale = 1f;
#endif
    }
}
