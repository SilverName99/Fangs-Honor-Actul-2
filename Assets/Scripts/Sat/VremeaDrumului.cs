using FangsHonor.Lumina;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The weather changes by itself (accepted by the author, 23 December 2026): at dawn, at noon and at dusk, in the village
    /// and on the road. What the next change brings is drawn ahead, so that somebody may feel it coming. Fog and downpours come
    /// only at dawn and are over at noon, so the night's camp is dry or in a light rain. A fight has no such clock: there the
    /// weather waits, and catches up afterwards. The numbers are PROVISIONAL (proposed by Claude).
    /// </summary>
    public static class VremeaDrumului
    {
        /// <summary>The weathers, as they stand in a scene's list (Surse/Baum/vreme.txt).</summary>
        public const int Senin = 0, Ceata = 1, Ploaie = 2, Potop = 3;

        // the three hours of a day at which it may change; the longest wait for the next (a camp made early has its evening at once)
        static readonly float[] k_Ore = { 5f, 12f, 19f };
        const float k_CelMult = 24.1f;

        // out of 100: clear, fog, light rain, downpour, each row by the weather before
        static readonly int[][] k_Zori = { new[] { 68, 16, 11, 5 }, new[] { 68, 16, 11, 5 }, new[] { 40, 10, 30, 20 }, new[] { 40, 10, 30, 20 } };
        static readonly int[][] k_Amiaza = { new[] { 90, 0, 10, 0 }, new[] { 100, 0, 0, 0 }, new[] { 35, 0, 65, 0 }, new[] { 0, 0, 100, 0 } };
        static readonly int[][] k_Seara = { new[] { 88, 0, 12, 0 }, new[] { 100, 0, 0, 0 }, new[] { 40, 0, 60, 0 }, new[] { 0, 0, 100, 0 } };

        [Salvat] static bool s_Pornit;
        [Salvat] static float s_Cand;      // the next change: when (hours since the first day's midnight)...
        [Salvat] static int s_Urmeaza;     // ...and what it brings

        /// <summary>A change that has just come on the road, for whoever speaks of it (VorbeleDrumului takes it): what it was, what
        /// it is, when.</summary>
        [Uitat("said within the hour, or never")] public static (int era, int vine, float ora)? Veste;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Pornit = false;
            s_Cand = 0f;
            s_Urmeaza = Senin;
            Veste = null;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Oprita = false;
#endif
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        /// <summary>Tests: the weather stays as it is.</summary>
        [Uitat("tests")] public static bool Oprita;

        /// <summary>Tests: what the next change brings.</summary>
        public static void PuneUrmatoarea(int vreme) => s_Urmeaza = vreme;
#else
        const bool Oprita = false;
#endif

        /// <summary>What the next change brings, and when (hours since the first day's midnight).</summary>
        public static int Urmeaza => s_Urmeaza;
        public static float Cand => s_Cand;

        /// <summary>It rains within three hours, and it is dry now: somebody on the road feels it.</summary>
        public static bool VinePloaia => s_Pornit && !Oprita && s_Urmeaza >= Ploaie && Acum < Ploaie && TimpSat.Momentul != null
                                         && s_Cand - TimpSat.Momentul.OraTotala <= k_OreInainte;
        const float k_OreInainte = 3f;

        /// <summary>The weather now, in this scene.</summary>
        public static int Acum => TimpSat.Momentul != null ? TimpSat.Momentul.VremeaCurenta : Senin;

        /// <summary>Tomorrow's dawn, once it is the next change (at the night's camp); null before.</summary>
        public static int? Zori => s_Pornit && !Oprita && La(k_Ore[0]) ? s_Urmeaza : (int?)null;

        // ---------------------------------------------------------------- the clock

        /// <summary>Every frame, wherever the village's interface is (the village, the map, the road).</summary>
        public static void Tine(MomentulZilei mz)
        {
            // (a scene has been asked for: this clock is no longer the journey's)
            if (Oprita || !Are(mz) || MomentulZilei.OraCeruta.HasValue) return;
            // the first time, and after a leap of the clock (a new game, a test): it starts from here, with the weather there is
            if (!s_Pornit || s_Cand - mz.OraTotala > k_CelMult || mz.OraTotala - s_Cand > 24f)
            {
                s_Pornit = true;
                Trage(mz.VremeaCurenta, Dupa(mz.OraTotala));
            }
            while (mz.OraTotala >= s_Cand) Schimba(mz, false);
        }

        /// <summary>Right before the night's camp opens (it looks at the rain only once, while it is built): the evening's
        /// change comes now, however early they stopped, and at once, as does one that is still under way.</summary>
        public static void Potriveste(MomentulZilei mz)
        {
            if (!Are(mz)) return;
            Tine(mz);
            while (s_Pornit && !Oprita && !La(k_Ore[0])) Schimba(mz, true);
            mz.AplicaVremeaAcum(mz.VremeaCurenta);
        }

        /// <summary>A wide view is told of (a high place of the road, as the group gets there): the fog lifts, a downpour calms
        /// down.</summary>
        public static void SeVede()
        {
            var mz = TimpSat.Momentul;
            if (Are(mz) && (Acum == Ceata || Acum == Potop)) mz.SchimbaVremea(Acum == Ceata ? Senin : Ploaie);
        }

        static bool Are(MomentulZilei mz) => mz != null && mz.vremi != null && mz.vremi.Count > Potop;

        // the next change is the one of this hour
        static bool La(float ora) => Mathf.Abs(Mathf.Repeat(s_Cand, 24f) - ora) < 0.01f;

        static float Dupa(float t)
        {
            float zi = Mathf.Floor(t / 24f) * 24f;
            foreach (var o in k_Ore)
                if (zi + o > t + 0.0001f) return zi + o;
            return zi + 24f + k_Ore[0];
        }

        static void Schimba(MomentulZilei mz, bool peLoc)
        {
            int era = mz.VremeaCurenta, vine = s_Urmeaza;
            if (vine != era)
            {
                if (peLoc) mz.AplicaVremeaAcum(vine);
                else mz.SchimbaVremea(vine);
                string rand = !Calatoria.Activa ? null
                    : vine == Ceata ? "S-a lăsat ceața."
                    : vine == Potop ? "S-a rupt cerul și a plouat cu găleata."
                    : vine == Ploaie && era != Potop ? "A început să plouă." : null;
                if (rand != null) JurnalulDrumului.Scrie(rand, s_Cand);
                if (Calatoria.Activa && !peLoc) Veste = (era, vine, s_Cand);
            }
            Trage(vine, Dupa(s_Cand));
        }

        // what comes at that hour after this weather; the first day of the game stays as it is until its evening
        static void Trage(int din, float cand)
        {
            s_Cand = cand;
            s_Urmeaza = din;
            if (cand < k_Ore[2]) return;
            var rand = (La(k_Ore[0]) ? k_Zori : La(k_Ore[1]) ? k_Amiaza : k_Seara)[Mathf.Clamp(din, Senin, Potop)];
            int r = Random.Range(0, 100);
            for (int i = 0; i < rand.Length; i++)
                if ((r -= rand[i]) < 0)
                {
                    s_Urmeaza = i;
                    return;
                }
        }

        // ---------------------------------------------------------------- what it does, and how it is told

        /// <summary>How much more often something happens on the road: in the fog half again as often, and while it pours nothing
        /// comes but what the downpour itself brings.</summary>
        public static float DesEvenimente(int vreme) => vreme == Ceata ? 1.5f : vreme == Potop ? 0f : 1f;

        /// <summary>The same in words, under what the weather does in a fight (the card of its icon, on the road).</summary>
        public static string PeDrum(int vreme) =>
            !Calatoria.Activa ? "" : vreme == Ceata ? "\nPe drum, întâmplările vin mai des." : vreme == Potop ? "\nPe drum, cât toarnă nu iese nimic în cale." : "";

        /// <summary>The weather and what it takes in a fight, in a few words: a row of the morning's account.</summary>
        public static (string ce, string cat) PeScurt(int vreme) =>
            (vreme == Ceata ? "Ceață" : vreme == Potop ? "Toarnă" : "Plouă",
             $"−{EfectVreme.Precizie(vreme)} precizie de departe");

        /// <summary>What the dawn has brought, said in the morning's camp after a night with rain or a dry one (null: nothing to
        /// say).</summary>
        public static string Dimineata(bool aPlouat)
        {
            string Spre(string ce) => (!aPlouat && Grupul.InGrup("Roderick") ? "Roderick își freacă genunchiul: spre" : "Spre") + " dimineață " + ce;
            return Acum switch
            {
                Ceata => "Spre dimineață s-a lăsat ceața. Se ridică la amiază.",
                Ploaie => aPlouat ? "Plouă mărunt și dimineața." : Spre("a început să plouă mărunt."),
                Potop => Spre("s-a rupt cerul.") + " Se mai potolește la amiază.",
                _ => aPlouat ? "Spre dimineață, ploaia s-a oprit." : null,
            };
        }
    }
}
