using UnityEngine;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// The hours of the light, one table for every scene: the villages, the maps, the road seen up close and its fights. At
    /// each hour of it one moment is whole, and between two hours the light passes from one to the other: noon lasts until
    /// four, the evening is whole at half past six, then it darkens until ten; the night is whole until half past four.
    /// Where the night is a picture of its own (the villages, the maps) that picture comes in a second or two, over a day
    /// already dark, as in Act 1, and leaves the same way before the morning: melted over the day's for hours, it had two
    /// suns and two moons in the sky at once.
    /// </summary>
    public static class OreleZilei
    {
        /// <summary>The moments, in the order every file of them has (Surse/**/*momente.txt).</summary>
        public const int Dimineata = 0, Amiaza = 1, Seara = 2, Noapte = 3;

        static readonly float[] k_Ore = { 4.5f, 7.5f, 13f, 16f, 18.5f, 22f };
        static readonly int[] k_Momente = { Noapte, Dimineata, Amiaza, Amiaza, Seara, Noapte };

        /// <summary>The hour the night's own picture comes at (and, in words, the night: TimpSat.Moment).</summary>
        public const float VineNoaptea = 20.75f;
        const float k_PleacaNoaptea = 5.25f;

        /// <summary>Whether the night's own picture is the one seen at this hour (0..24), by the minute the clock shows: after a way the
        /// hours add up to a hair less than 20:45, and the picture stayed at dusk under a clock that already told the night.</summary>
        public static bool NoaptePictata(float ora)
        {
            ora = Mathf.Round(ora * 60f) / 60f;
            return ora >= VineNoaptea || ora < k_PleacaNoaptea;
        }

        /// <summary>The hour from which a moment is whole.</summary>
        public static float Ora(int moment) => moment == Noapte ? k_Ore[k_Ore.Length - 1] : k_Ore[System.Array.IndexOf(k_Momente, moment)];

        /// <summary>The two moments around an hour (0..24), and how far it is from the first to the second (0..1).</summary>
        public static (int de, int spre, float cat) La(float ora)
        {
            int k = k_Ore.Length - 1;                    // the last hour of the table at or before this one (over midnight)
            for (int i = 0; i < k_Ore.Length; i++)
                if (k_Ore[i] <= ora) k = i;
            int k2 = (k + 1) % k_Ore.Length;
            float lung = Mathf.Repeat(k_Ore[k2] - k_Ore[k], 24f);
            return (k_Momente[k], k_Momente[k2], Mathf.Clamp01(Mathf.Repeat(ora - k_Ore[k], 24f) / lung));
        }
    }
}
