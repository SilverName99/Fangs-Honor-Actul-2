using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    // What is in the places of the sector (proposed by Claude, PROVISIONAL): something is seen and may be done there, once in the
    // whole game, when the group comes to one the player has chosen on the map (decided by the author, 28 December 2026: past the
    // others they walk without stopping, and what is in them is kept for another time). They are events with unde = "nod:<the
    // node>" (Surse/Drum/evenimente.txt), never drawn by chance, and they are not the day's event: that one comes all the same.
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
            Privelistea(e);
            return e;
        }

        static void Privelistea(Eveniment e)
        {
            if (e.optiuni.Any(o => Chei(o.efecte).ContainsKey("vede"))) VremeaDrumului.SeVede();
        }

        const string k_Trece = "trece:";
        const float k_DupaTrecere = 2f;   // so many hours of walking after it, it is behind them

        // What is met where the way goes over a node that is no place of the map (unde = "trece:<the node>"): the hill's edge, which
        // was one until 28 December 2026. By day, once in the whole game, whatever the way leads to; never by chance, and the
        // day's event comes all the same. Who camps there in the evening sees it in the morning.
        static Eveniment LaTrecere(int ziua)
        {
            if (Plan == null || DupaAsfintit) return null;
            int vreme = VremeaDrumului.Acum;
            var e = Evenimente.Find(x => x.unde.StartsWith(k_Trece) && Plan.OreLaNod(x.unde.Substring(k_Trece.Length)) is float la
                                         && Mers >= la && Mers <= la + k_DupaTrecere && PoateVeni(x, vreme));
            if (e == null) return null;
            Privelistea(e);
            return Vine(e, ziua, false);
        }

        // a place taken off the map: who stands there in an older save, or walks to it, is now at the next one of the same way
        static string InLoculLui(string loc) => loc == "muchie" ? "castel" : loc;

        // the hours until tonight's camp, when the group stays where it is
        static float OrePanaSeara()
        {
            var mz = TimpSat.Momentul;
            return Plan == null || mz == null ? 0f : Mathf.Max(0f, Plan.seara - Mathf.Repeat(mz.OraTotalaTinta, 24f));
        }

        // staying the night makes sense where a way has just ended, or on one that goes on
        static bool SeRamane => Plan != null && (Ajuns || Plan.oreMers - Mers >= 3f);

        /// <summary>The option asks for tonight's camp where they are.</summary>
        public static bool CuPopas(Optiune o) => o != null && Chei(o.efecte).ContainsKey("popas");

        // "½ oră", "1 oră", "1½ ore", "3 ore": hours in few letters, to the half
        static string OreScurt(float ore)
        {
            int jum = Mathf.Max(1, Mathf.RoundToInt(ore * 2f)), h = jum / 2;
            return jum == 1 ? "½ oră" : jum % 2 == 0 ? HartaSectorului.Cate(h, "oră", "ore") : $"{h}½ ore";
        }
    }
}
