using UnityEngine;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// Holds the game at 60 frames a second. Without it the game draws as fast as the video card can (about 750
    /// frames a second for a picture that stands still, measured in the Editor's Play on 24 December 2026): the card
    /// works flat out for nothing, and that may be what stopped the author's PC that night (a video driver timeout).
    /// PROVIZORIU: until the options screen lets the player choose.
    /// </summary>
    static class LimitaCadre
    {
        const int k_Cadre = 60;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Pune()
        {
            // with vSync on, the target is ignored, and the Editor's Game view may run without vSync: so the target
            // alone decides, the same everywhere
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = k_Cadre;
        }
    }
}
