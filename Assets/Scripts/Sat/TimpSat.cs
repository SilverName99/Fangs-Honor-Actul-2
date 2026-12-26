using FangsHonor.Lumina;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The time of day as the village reads it, from the scene's <see cref="MomentulZilei"/>: how far into the night
    /// (the night pictures of Act 1 show over the day ones; they come and go within two seconds, OreleZilei), how much the
    /// fires and windows burn, the hour, and the colour of the light. In the village's moments file the night is the
    /// moment's "stars" value and the fires are its "torches" value (Surse/Baum/momente.txt).
    /// </summary>
    public static class TimpSat
    {
        static MomentulZilei s_M;

        public static MomentulZilei Momentul
        {
            get
            {
                if (s_M == null) s_M = Object.FindAnyObjectByType<MomentulZilei>();
                return s_M;
            }
        }

        /// <summary>0 by day, 1 at night: how much the night pictures cover the day ones.</summary>
        public static float Noapte => Momentul != null && Momentul.Acum != null ? Momentul.Acum.stele : 0f;

        /// <summary>0 by day, 1 at night, and the dusk and the dawn between: how dark it is outside. What stands over the picture
        /// (a name's plate, an event's painting) dims by it: the night's pictures come at once, the darkness before them.</summary>
        public static float Intuneric
        {
            get
            {
                var (de, spre, cat) = OreleZilei.La(Ora);
                return Mathf.Max(Noapte, Mathf.SmoothStep(de == OreleZilei.Noapte ? 1f : 0f, spre == OreleZilei.Noapte ? 1f : 0f, cat));
            }
        }

        /// <summary>0..1: how much the hearths, the windows and the fires burn (evening and night).</summary>
        public static float Foc => Momentul != null && Momentul.Acum != null ? Momentul.Acum.torte : 0f;

        /// <summary>0..1: how hard it rains now.</summary>
        public static float Ploaie => Momentul != null && Momentul.VremeAcum != null ? Momentul.VremeAcum.ploaie : 0f;

        /// <summary>0..1: how thick the fog is now.</summary>
        public static float Ceata => Momentul != null && Momentul.VremeAcum != null ? Momentul.VremeAcum.ceata : 0f;

        /// <summary>0..1: how much of the sky the bad weather's clouds cover now.</summary>
        public static float Nori => Momentul != null && Momentul.VremeAcum != null ? Momentul.VremeAcum.nori : 0f;

        /// <summary>0..1: how much the sky is covered (clouds, rain or fog): no sun, no cloud shadows, no birds.</summary>
        public static float Acoperit => Mathf.Clamp01(Mathf.Max(Ploaie * 1.6f, Ceata, Nori));

        /// <summary>The hour, 0..24.</summary>
        public static float Ora => Momentul != null ? Momentul.Ora : 13f;

        /// <summary>The hour a place shows its people and its pictures by. The way into it takes its minutes (15 at most) in
        /// about half a second of the clock: for that long it is already the hour of the arrival, so that nobody fades away
        /// before the eyes of whoever comes in. Longer spans (a wait, a sleep) go through their hours one by one.</summary>
        public static float OraLocului
        {
            get
            {
                if (Momentul == null) return 13f;
                float mai = Momentul.OraTotalaTinta - Momentul.OraTotala;
                return mai > 0f && mai <= 0.26f ? Mathf.Repeat(Momentul.OraTotalaTinta, 24f) : Momentul.Ora;
            }
        }

        /// <summary>The colour of the light, moment and weather: what unlit things (smoke, the cloth in the wind) take to match
        /// the lit ones.</summary>
        public static Color Lumina => Momentul != null ? Momentul.LuminaAcum : Color.white;

        /// <summary>Whether <paramref name="ora"/> lies between two hours, over midnight too (23 to 2).</summary>
        public static bool Intre(float ora, float de, float pana)
        {
            ora = Mathf.Repeat(ora + 0.5f / 60f, 24f);   // to the minute the clock shows (CineEUnde.LaMinut)
            return de <= pana ? ora >= de && ora < pana : ora >= de || ora < pana;
        }

        /// <summary>The name of the part of the day, as the village talks about it (by the minute the clock shows, as the pictures go).</summary>
        public static string Moment(float ora)
        {
            ora = Mathf.Round(ora * 60f) / 60f;
            return ora >= 5f && ora < 11f ? "dimineața" : ora >= 11f && ora < 17f ? "la amiază" : ora >= 17f && ora < OreleZilei.VineNoaptea ? "seara" : "noaptea";
        }
    }
}
