using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// How the group walks now, the same on the sector's map and on the road seen up close (accepted by the author, 23
    /// December 2026): held for a while (Space, the band's button), or twice as fast (×2). The pause goes from the one
    /// to the other with the walk and ends with it; the pace is the player's and stays for the next way.
    /// </summary>
    public static class Pasul
    {
        /// <summary>The walk is held by the player.</summary>
        [Uitat("how the way is watched")] public static bool Pauza;

        /// <summary>Twice as fast.</summary>
        [Uitat("how the way is watched")] public static bool Repede;

        /// <summary>What was chosen at a stop on the road seen up close and is done on the map (<see cref="Oprirea"/>);
        /// null = nothing.</summary>
        [Uitat("how the way is watched")] public static string DeFacut;

        /// <summary>How many times faster the hours pass while walking.</summary>
        public static float Viteza => Repede ? 2f : 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            Pauza = Repede = false;
            DeFacut = null;
        }

        /// <summary>A way begins, or has ended: nothing is held any more.</summary>
        public static void Liber()
        {
            Pauza = false;
            DeFacut = null;
        }
    }
}
