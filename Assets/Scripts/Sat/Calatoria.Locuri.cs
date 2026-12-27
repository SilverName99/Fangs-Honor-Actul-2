using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    // The places of the way (proposed by Claude, PROVISIONAL): at some nodes of the sector's map something is seen and may be
    // done, once in the whole game, when the group first gets there. They are events with unde = "nod:<the node>"
    // (Surse/Drum/evenimente.txt), never drawn by chance, and they are not the day's event: that one comes all the same.
    public static partial class Calatoria
    {
        /// <summary>The sign that a place's event was lived (vazut_loc_castel).</summary>
        public static string SemnLoc(string eveniment) => "vazut_" + eveniment;

        /// <summary>What there still is to see at a node (null = nothing, or it was seen). A place may have two, by the story's
        /// signs: the burnt bridge is crossed one way on foot, and another with a zimbrac.</summary>
        public static Eveniment LocNevazut(string nod) =>
            string.IsNullOrEmpty(nod) ? null : Evenimente.Find(e => e.unde == "nod:" + nod && !Povestea.Are(SemnLoc(e.id)) && Povestea.Indeplinite(e.cand));

        /// <summary>The same, now: it does not come again. Where one looks far ahead (vede=1), there is something to be seen.</summary>
        public static Eveniment LaLoc(string nod)
        {
            var e = LocNevazut(nod);
            if (e == null) return null;
            Povestea.Pune(SemnLoc(e.id));
            if (e.optiuni.Any(o => Chei(o.efecte).ContainsKey("vede"))) VremeaDrumului.SeVede();
            return e;
        }

        // the place the group has just come to, after walking `ore` hours: not the one it set out from, nor one long passed (a way
        // read from an older save); when tonight's camp is made right there, it waits for the morning
        static Eveniment LocAtins(float ore)
        {
            if (Plan == null || LaTabara) return null;
            foreach (var (nod, la) in Plan.noduri)
                if (la > 0.01f && Mers >= la - 0.0001f && Mers - la < 0.5f + ore && LaLoc(nod) is Eveniment e) return e;
            return null;
        }

        // the hours until tonight's camp, when the group stays where it is
        static float OrePanaSeara()
        {
            var mz = TimpSat.Momentul;
            return Plan == null || mz == null ? 0f : Mathf.Max(0f, Plan.seara - Mathf.Repeat(mz.OraTotalaTinta, 24f));
        }

        // staying the night makes sense only on a way that goes on
        static bool MergeMaiDeparte => Plan != null && Plan.oreMers - Mers >= 3f;

        // "½ oră", "1 oră", "1½ ore", "3 ore": hours in few letters, to the half
        static string OreScurt(float ore)
        {
            int jum = Mathf.Max(1, Mathf.RoundToInt(ore * 2f)), h = jum / 2;
            return jum == 1 ? "½ oră" : jum % 2 == 0 ? HartaSectorului.Cate(h, "oră", "ore") : $"{h}½ ore";
        }
    }
}
