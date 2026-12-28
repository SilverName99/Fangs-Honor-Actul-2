using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FangsHonor.Sat
{
    // What is seen ahead on the road, each under the day it is for (proposed by Claude, PROVISIONAL): Finn's Iscoada and Kaia's
    // Citește urmele look at tomorrow from the camp, a high place looks at it by day (vede=1 in Surse/Drum/evenimente.txt).
    // Each day has its own, or tomorrow, looked at from a ridge, would write over what was seen last night for today. What was
    // seen comes, on its day; a day seen clear stays clear, but for the places of the way (Calatoria.Locuri.cs).
    public static partial class Calatoria
    {
        /// <summary>What was seen for a day: the event, after how many hours of that day's walk it comes, and from whom the
        /// player knows of it, for the sign on the map (null = he was not told: Kaia finds no beasts' tracks, and the old man
        /// with the donkey still comes).</summary>
        [Salvat] static readonly Dictionary<int, (string id, float dupa, string cine)> s_Vazute = new Dictionary<int, (string, float, string)>();

        /// <summary>The days seen clear, and from whom the player knows it (null = he was not told).</summary>
        [Salvat] static readonly Dictionary<int, string> s_Libere = new Dictionary<int, string>();

        /// <summary>The days on which Kaia found no beasts' tracks: none comes then, not even as the day's second event.</summary>
        [Salvat] static readonly HashSet<int> s_FaraFiare = new HashSet<int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaVazute()
        {
            s_Vazute.Clear();
            s_Libere.Clear();
            s_FaraFiare.Clear();
        }

        /// <summary>From the place where they stand they have looked far ahead: the first two days of the next way are known.</summary>
        [Salvat] static bool s_DrumulVazut;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaDrumulVazut() => s_DrumulVazut = false;

        static void SpuneCeSAVazut()
        {
            if (!s_DrumulVazut) return;
            s_DrumulVazut = false;
            for (int zi = Povestea.Azi; zi <= Povestea.Azi + 1; zi++) Prevede(zi, "văzut de sus");
        }

        /// <summary>The piece of the way walked on day <paramref name="ziua"/>, in hours of walking: from where that day begins
        /// (last night's camp) to its evening's stop, or to the way's end. It moves with the stops when hours are lost. There is
        /// one stop for each dawn, a defeat's too. Null = no such day on this way.</summary>
        public static (float de, float pana)? BucataZilei(int ziua)
        {
            if (Plan == null) return null;
            int nopti = ZiuaDrumului(ziua) - 1;   // the nights on the way before that day
            if (nopti < 0 || nopti > Plan.popasuri.Count) return null;
            return (nopti == 0 ? 0f : Plan.popasuri[nopti - 1], nopti < Plan.popasuri.Count ? Plan.popasuri[nopti] : Plan.oreMers);
        }

        // where on the way what was seen for a day comes: counted from where that day begins (an event tied to a fixed hour of
        // the way could fall outside its day once hours are lost), and an hour before its end at the latest
        static float UndeVine(int ziua)
        {
            var (de, pana) = BucataZilei(ziua) ?? (Mers, Plan.oreMers);
            return Mathf.Max(de, Mathf.Min(de + s_Vazute[ziua].dupa, pana - 1f));
        }

        /// <summary>What waits on the road on day <paramref name="ziua"/>, decided now so that what was seen comes true: an event
        /// (it comes that day), or null when that day is clear (nothing comes then) or the way is over before it.
        /// <paramref name="cine"/>: how the player knows, for the sign on the map ("văzut de sus"); with
        /// <paramref name="doarFiare"/> he is told only of beasts (Kaia's tracks).</summary>
        public static Eveniment Prevede(int ziua, string cine = null, bool doarFiare = false)
        {
            var e = Hotaraste(ziua, cine, doarFiare);
            if (doarFiare && (e == null || !CuFiare(e))) s_FaraFiare.Add(ziua);
            return e;
        }

        static Eveniment Hotaraste(int ziua, string cine, bool doarFiare)
        {
            var bucata = BucataZilei(ziua);
            if (bucata == null) return null;
            string Afla(Eveniment e) => doarFiare && !CuFiare(e) ? null : cine;
            if (s_Vazute.TryGetValue(ziua, out var v))   // decided already: the same one, told now if it was not
            {
                var stiut = Evenimente.Find(e => e.id == v.id);
                if (v.cine == null) s_Vazute[ziua] = (v.id, v.dupa, Afla(stiut));
                return stiut;
            }
            if (s_Libere.TryGetValue(ziua, out var liber))
            {
                if (liber == null && !doarFiare) s_Libere[ziua] = cine;
                return null;
            }
            var (de, pana) = bucata.Value;
            // the tutorial's next event first, when its turn comes that day: at the hour it would come anyway (the one still to
            // come today is today's)
            string azi = ziua > Povestea.Azi ? GhidulDeAzi() : null;
            for (float m = de + k_OreGhid; m <= pana - 1f; m += 0.25f)
            {
                var g = DinGhid(ZiuaDrumului(ziua), m, azi);
                if (g == null) continue;
                s_Vazute[ziua] = (g.id, m - de, Afla(g));
                return g;
            }
            // else one drawn now, for the land where it will come: about as likely as on any day of walking (one at most), none
            // when the way ends early that day
            float dupa = Random.Range(2f, 8f);
            // (not one that hangs on the weather, which nobody knows yet, nor one of which nothing can be seen from afar)
            var posibile = LaIntamplare(Plan.TerenLa(Mathf.Max(de, Mathf.Min(de + dupa, pana - 1f)) / Mathf.Max(0.01f, Plan.oreMers)), null);
            posibile.RemoveAll(e => CeSeVede(e) == "-");
            if (posibile.Count == 0 || Plan.oreMers - de < 3f || Random.value > Mathf.Clamp01(Sansa * 12f))
            {
                s_Libere[ziua] = doarFiare ? null : cine;
                return null;
            }
            var ales = posibile[Random.Range(0, posibile.Count)];
            s_Vazute[ziua] = (ales.id, dupa, Afla(ales));
            return ales;
        }

        /// <summary>What the player was told of and has not come yet, today's and tomorrow's: the day, the event, after how many
        /// hours of the way it comes, how he knows.</summary>
        public static List<(int zi, Eveniment e, float ore, string cine)> Prevazute(int azi)
        {
            var l = new List<(int, Eveniment, float, string)>();
            for (int zi = azi; zi <= azi + 1; zi++)
            {
                if (BucataZilei(zi) == null || !s_Vazute.TryGetValue(zi, out var v) || v.cine == null) continue;
                var e = Evenimente.Find(x => x.id == v.id);
                float ore = UndeVine(zi);
                if (zi == azi && ore < Mers) continue;   // (it can't come any more: they camp here, before its place)
                if (e != null) l.Add((zi, e, ore, v.cine));
            }
            return l;
        }

        /// <summary>The player was told that nothing waits on the road that day.</summary>
        public static bool ZiLibera(int ziua) => BucataZilei(ziua) != null && s_Libere.TryGetValue(ziua, out var cine) && cine != null;

        // the tutorial's event still to come today, on the hours of today still to be walked, be it the day's second (null =
        // none, or what comes today is decided)
        static string GhidulDeAzi()
        {
            int azi = Povestea.Azi;
            var bucata = BucataZilei(azi);
            if (bucata == null || Plan.ghid.Count == 0 || s_Vazute.ContainsKey(azi) || s_Libere.ContainsKey(azi)) return null;
            var (de, pana) = bucata.Value;
            pana = Mathf.Min(pana, Mers + OrePanaSeara());   // (after dusk nothing new comes)
            float deLa = Mathf.Max(Mers, de + k_OreGhid);
            if (azi == s_ZiuaUltimului) deLa = Mathf.Max(deLa, s_MersUltimului + k_OreIntreDoua);
            for (float m = deLa; m < pana - 0.001f && m <= Plan.oreMers - 1f; m += 0.25f)
            {
                var g = DinGhid(ZiuaDrumului(azi), m, null, VremeaDrumului.Acum);
                if (g != null) return g.id;
            }
            return null;
        }

        // What was seen for today: true when it is known what today brings, and then what comes now (null = nothing, or not yet)
        static bool VazutDinainte(int ziua, int vreme, out Eveniment acum)
        {
            acum = null;
            foreach (var z in s_Vazute.Keys.Where(x => x < ziua).ToList()) s_Vazute.Remove(z);   // (a day lost to a defeat)
            foreach (var z in s_Libere.Keys.Where(x => x < ziua).ToList()) s_Libere.Remove(z);
            if (s_Libere.ContainsKey(ziua)) return true;   // (the tutorial's events wait too, they are not lost)
            if (Plan == null || !s_Vazute.TryGetValue(ziua, out var v)) return false;
            if (Mers < UndeVine(ziua) || vreme == VremeaDrumului.Potop) return true;   // (a downpour lets nothing come: after it)
            s_Vazute.Remove(ziua);
            acum = Vine(Evenimente.Find(e => e.id == v.id), ziua);
            return true;
        }

        /// <summary>From a high place, by day: tomorrow's road, as a line for the event's panel (null = the way is over before
        /// tomorrow). Where a way has ended, the next one is not known yet: what was seen shows on the map when they set out.</summary>
        static (string text, bool bine)? VedeDeSus()
        {
            if (Ajuns)
            {
                s_DrumulVazut = true;
                return ("știm ce ne așteaptă pe drumul următor", true);
            }
            int maine = Povestea.Azi + 1;
            if (BucataZilei(maine) == null) return null;
            var e = Prevede(maine, "văzut de sus");
            return (e != null ? "mâine, pe drum: " + CeSeVede(e) : "drumul de mâine pare liber", e == null);
        }
    }
}
