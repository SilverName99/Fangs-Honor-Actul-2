using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The group outside the fight (interfata_actul2.md: now the whole group counts, not only Vale): who is in it, with
    /// their health, armour and states as they are now, the rations (one a day for each, decided by the author), the
    /// coins, and how many days the orcs' convoy still has to Altaris (proposed by Claude). The group is the one who
    /// leaves Baum: Vale, Elian and Finn (decided by the author: only Elian and Finn go with Vale). PROVISIONAL: rested,
    /// with 18 rations and 42 coins, the convoy about 60 days away on day 1 (jocul_nou.md, „Socoteala zilelor”), until
    /// the story says what they carry. Back to its start at each Play.
    /// </summary>
    public static class Grupul
    {
        public class Membru
        {
            public FisaLuptator fisa;
            public int viata, armura;
            public readonly List<Efect> stari = new List<Efect>();

            public int ViataMax => fisa != null ? fisa.viata : 1;
            public int ArmuraMax => fisa != null ? fisa.armura : 0;
            public bool Viu => viata > 0;

            /// <summary>Health and armour as parts of the ring, as in the fight (InLupta.Parti).</summary>
            public (float viata, float armura) Parti()
            {
                float tot = ViataMax + Mathf.Max(ArmuraMax, armura);
                return tot <= 0f ? (0f, 0f) : (viata / tot, armura / tot);
            }
        }

        /// <summary>In order, as they stand in the group (the one who leads first).</summary>
        static readonly string[] k_Cine = { "Vale", "Fratele Elian", "Finn" };

        static List<Membru> s_Membri;
        public static int Ratii = 18;
        public static int Monede = 42;

        /// <summary>The firewood carried, in armfuls: one burns each night at the camp (PROVISIONAL: 2 at the start).</summary>
        public static int Lemne = 2;
        public const int ZileConvoiLaStart = 60;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput()
        {
            s_Membri = null;
            Ratii = 18;
            Monede = 42;
            Lemne = 2;
        }

        public static IReadOnlyList<Membru> Membri
        {
            get
            {
                if (s_Membri != null) return s_Membri;
                s_Membri = new List<Membru>();
                var lista = ListaLuptatori.Incarca();
                if (lista == null) return s_Membri;
                foreach (var nume in k_Cine)
                {
                    var f = lista.aliati.Find(x => x != null && x.nume == nume);
                    if (f != null) s_Membri.Add(new Membru { fisa = f, viata = f.viata, armura = f.armura });
                }
                return s_Membri;
            }
        }

        /// <summary>For how many days the rations last, one a day for each.</summary>
        public static int ZileRatii => Membri.Count == 0 ? 0 : Ratii / Membri.Count;

        /// <summary>About how many days the convoy still has to Altaris on day <paramref name="ziua"/> of the game.</summary>
        public static int ZileConvoi(int ziua) => Mathf.Max(0, ZileConvoiLaStart - (ziua - 1));
    }
}
