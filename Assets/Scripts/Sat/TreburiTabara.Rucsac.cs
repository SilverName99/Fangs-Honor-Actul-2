using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    // Something out of the backpack for tonight (step C4): honey, an ointment, chamomile, candles. One an evening, chosen
    // beside "Dormi" (TaberaNoptii.Rucsac.cs); it is used up only when it does something by tonight's plan, else it stays where it
    // was. What it does and to whom is said here once, for the night itself (Treci) and for what the tray tells before it
    // (SocotealaNoptii). The rules and the numbers are PROVISIONAL (proposed by Claude).
    public static partial class TreburiTabara
    {
        public const int AlifieViata = 4;    // health, to the one hurt worst
        public const int LumanarePaza = 1;   // points of watch, beside somebody's own

        /// <summary>What it does in the camp's evening.</summary>
        public static string Rostul(string id) => id switch
        {
            "miere" => "Cine are cea mai puțină încredere în tine capătă +1.",
            "alifie" => $"Cel mai rănit din grup primește +{AlifieViata} viață, iar o rană grea i se închide.",
            "musetel" => "Dimineața, ceai pentru toți: scoate otrava și sângerarea și alungă oboseala.",
            "lumanari" => "Cu cineva de strajă, țin loc de încă un om treaz: scade șansa unui atac.",
            _ => "",
        };

        /// <summary>Whose trust the honey raises: the least trusting one who can still rise on this road; the one Vale talks with
        /// tonight only when there is nobody else and both would count (null: nobody's would rise).</summary>
        public static Grupul.Membru CuMierea(IReadOnlyDictionary<Grupul.Membru, Treaba> t, string vorbaCu)
        {
            static int Poate(Grupul.Membru m) => Mathf.Min(Grupul.IncrederePeEtapa - Grupul.CrescutPeEtapa(m.fisa.nume), Grupul.IncredereMax - Grupul.IncredereaLui(m.fisa.nume));
            string vorba = t.Values.Contains(Treaba.VorbaBuna) ? vorbaCu ?? GrupulPeDrum.CelMaiNeincrezator(t.Keys)?.fisa.nume : null;
            return GrupulPeDrum.CelMaiNeincrezator(t.Keys.Where(m => m.fisa.nume != vorba && Poate(m) >= 1)) ?? GrupulPeDrum.CelMaiNeincrezator(t.Keys.Where(m => Poate(m) >= 2));
        }

        /// <summary>Whom the ointment is for, after Elian's own tending: a heavy wound first, then whoever has the least of his health
        /// left (null: nobody needs it). Not one too weak of hunger, whom no tending helps.</summary>
        public static Grupul.Membru CuAlifia(IEnumerable<(Grupul.Membru m, int viata, bool grea)> cine) =>
            cine.Where(x => x.grea || x.viata < x.m.ViataMax).OrderBy(x => !x.grea).ThenBy(x => (float)x.viata / Mathf.Max(1, x.m.ViataMax)).Select(x => x.m).FirstOrDefault();

        /// <summary>The candles are of use: somebody keeps watch, and something may still come (<paramref name="sansa"/>: the chance
        /// of an attack without them; of one that is written "1%" or less there is nothing to see fall).</summary>
        public static bool CuLumanarea(IEnumerable<Treaba> treburi, float sansa) => Paza(treburi) > 0 && sansa >= 0.015f;

        /// <summary>The tea does something for him (the tiredness of hunger passes only with food).</summary>
        public static bool CereCeai(Grupul.Membru m) => m.noptiSangerare > 0 || m.noptiOtrava > 0 || m.obosit && m.noptiFlamand < FlamandObosit;

        // the ointment on his wound: the row that tells it
        static string Unge(Grupul.Membru m)
        {
            bool grea = m.noptiRanaGrea > 0;
            int inainte = m.viata;
            m.viata = Mathf.Min(m.ViataMax, m.viata + AlifieViata);
            m.noptiRanaGrea = 0;
            string al = GrupulPeDrum.Al(m.fisa.nume);
            return $"Alifia Bătrânei Morwen{(grea ? $" a închis rana grea a {al}" : $", pe rana {al}")}.{(m.viata > inainte ? " " + Verde($"+{m.viata - inainte} viață") : "")}";
        }
    }
}
