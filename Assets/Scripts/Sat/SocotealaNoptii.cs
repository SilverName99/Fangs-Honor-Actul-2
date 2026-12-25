using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What tonight's plan will bring, worked out before "Dormi" (accepted by the author, 23 December 2026: what follows
    /// is seen before one sleeps): the rules of <see cref="TreburiTabara.Treci"/> without its dice, and without changing
    /// anybody. What hangs on luck is given from-to (the wood, the hunt) or said in words (what Finn may find); the
    /// supper counts on the poorest hunt, and the life is that of a quiet night. A rule changed there is changed here too.
    /// </summary>
    public partial class SocotealaNoptii
    {
        /// <summary>One of the group in the morning, after a quiet night.</summary>
        public class Om
        {
            public int viata, odihna, armura;   // his life then; how much of it his rest gave him; the armour mended by the fire
            public bool obosit, eraObosit, ranit;
            public bool ranaGrea, inchisa;   // his heavy wound still there; closed tonight by Elian
        }

        public readonly bool foc, ceaun;
        public readonly int lemneMin, lemneMax, vanatMin, vanatMax;   // gathered and hunted tonight, from-to
        public readonly int trebuie, mancat;                          // the rations of the supper: needed, eaten
        public readonly List<Grupul.Membru> flamanzi, straja;
        public readonly float atac;
        public readonly int viata, viataDupa, viataMax, oblojire;
        public readonly Dictionary<Grupul.Membru, Om> oameni = new Dictionary<Grupul.Membru, Om>();

        readonly IReadOnlyDictionary<Grupul.Membru, Treaba> m_Treburi;
        readonly string m_Teren;

        public SocotealaNoptii(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi, string teren, bool ploua, bool foc, int ziuaMaine)
        {
            m_Treburi = treburi;
            m_Teren = teren;
            this.foc = foc;
            var membri = treburi.Keys.ToList();
            bool Are(Treaba x) => treburi.Values.Contains(x);

            foreach (var kv in treburi)
            {
                if (kv.Value != Treaba.Lemne) continue;
                var (min, max) = Lemne(kv.Key, teren);
                lemneMin += min;
                lemneMax += max;
            }
            if (Are(Treaba.Vanatoarea)) (vanatMin, vanatMax) = Vanatul(teren);

            ceaun = Are(Treaba.LaCeaun);
            int ratii = Grupul.Ratii + vanatMin;
            trebuie = TreburiTabara.RatiiNecesare(membri.Count, ceaun);
            mancat = Mathf.Min(trebuie, ratii);
            flamanzi = membri.OrderByDescending(m => m.noptiFlamand).Skip(TreburiTabara.Satui(membri.Count, ratii, ceaun)).ToList();
            straja = membri.Where(m => TreburiTabara.Toate[treburi[m]].paza > 0).ToList();
            atac = TreburiTabara.SansaAtac(teren, foc, ploua, TreburiTabara.Paza(treburi.Values));

            bool ultimul = Are(Treaba.UltimulDeStraja), ceai = Are(Treaba.Musetel);
            oblojire = Are(Treaba.Oblojirea) ? TreburiTabara.Oblojire + (foc ? TreburiTabara.OblojireCuFoc : 0) : 0;
            foreach (var m in membri)
            {
                var info = TreburiTabara.Toate[treburi[m]];
                int nopti = flamanzi.Contains(m) ? m.noptiFlamand + 1 : 0, v = m.viata, cat = 0;
                if (m.Viu && nopti < TreburiTabara.FlamandNeoblojit) v = Mathf.Min(m.ViataMax, v + oblojire);
                bool oblojit = Are(Treaba.Oblojirea) && nopti < TreburiTabara.FlamandNeoblojit;
                bool doarme = info.odihneste && nopti == 0;
                if (doarme) cat = (foc ? TreburiTabara.OdihnaCuFoc : TreburiTabara.OdihnaFaraFoc) + (ultimul ? TreburiTabara.DormMaiBine : 0);
                if (nopti > 0) cat -= TreburiTabara.Flamand;
                if (m.noptiSangerare > 0) cat -= TreburiTabara.RanaUrataPeNoapte;
                if (m.noptiOtrava > 0) cat -= TreburiTabara.RanaUrataPeNoapte;
                var om = new Om
                {
                    viata = Mathf.Clamp(v + cat, 1, m.ViataMax),
                    armura = doarme && foc ? Mathf.Min(TreburiTabara.OdihnaArmura, Mathf.Max(0, m.ArmuraMax - m.armura)) : 0,
                    eraObosit = m.obosit,
                    ranit = !ceai && (m.noptiSangerare > 1 || m.noptiOtrava > 1),
                    ranaGrea = !oblojit && m.noptiRanaGrea > 1,
                    inchisa = oblojit && m.noptiRanaGrea > 0,
                };
                om.odihna = doarme ? Mathf.Max(0, om.viata - v) : 0;
                bool deFoame = nopti >= TreburiTabara.FlamandObosit;
                om.obosit = deFoame || (!ceai && (info.vegheaza || (doarme ? m.obositPanaInZiua >= ziuaMaine : m.obosit)));
                oameni[m] = om;
                viata += m.viata;
                viataDupa += om.viata;
                viataMax += m.ViataMax;
            }
        }

        /// <summary>How much wood one brings, from-to (TreburiTabara.Treci: his skill, the land, and the luck between 0.8 and
        /// 1.4).</summary>
        public static (int min, int max) Lemne(Grupul.Membru m, string teren)
        {
            float cat = TreburiTabara.PricepereLemne(m) * TreburiTabara.Locul(teren).lemne;
            int macar = teren == "padure" ? 1 : 0;
            return (Mathf.Max(macar, Mathf.RoundToInt(cat * 0.8f)), Mathf.Max(macar, Mathf.RoundToInt(cat * 1.4f)));
        }

        /// <summary>What he most likely brings: whole armfuls, as they are counted (two who find nothing do not make a fire).</summary>
        public static int LemneDeObicei(Grupul.Membru m, string teren) =>
            Mathf.Max(teren == "padure" ? 1 : 0, Mathf.RoundToInt(TreburiTabara.PricepereLemne(m) * TreburiTabara.Locul(teren).lemne * 1.1f));

        /// <summary>The rations of a hunt, from-to.</summary>
        public static (int min, int max) Vanatul(string teren) => teren == "padure" ? (3, 5) : teren == "podis" ? (2, 4) : (1, 3);

        /// <summary>"2 brațe", "1–3 brațe".</summary>
        public static string Intre(int min, int max, string unu, string multe) =>
            min >= max ? HartaSectorului.Cate(max, unu, multe) : $"{min}–{HartaSectorului.Cate(max, unu, multe)}";

        /// <summary>The chance in percent, as it is written.</summary>
        public static string Procent(float sansa)
        {
            int p = Mathf.RoundToInt(sansa * 100f);
            return p > 0 ? p + "%" : "sub 1%";
        }

        // ("Kaia și Ember" are two)
        static string Cum(Grupul.Membru m, string unul, string mai) => m.fisa.nume.Contains(" și ") ? mai : unul;

        /// <summary>What the night leaves for tomorrow, in a few words: the good things and the bad ones (by name when it
        /// is about one).</summary>
        public (List<string> bune, List<string> rele) Maine()
        {
            var bune = new List<string>();
            var rele = new List<string>();
            bool Are(Treaba x) => m_Treburi.Values.Contains(x);
            if (Are(Treaba.Povestea)) bune.Add("curaj");
            if (Are(Treaba.Ascutirea)) bune.Add("arme ascuțite");
            if (Are(Treaba.Iscoada)) bune.Add("gata de luptă");
            else if (Are(Treaba.Urmele)) bune.Add("gata de fiare");
            void Rele(IEnumerable<Grupul.Membru> cine, string unul, string mai)
            {
                var l = cine.ToList();
                if (l.Count > 0) rele.Add(l.Count == 1 ? $"{TreburiTabara.Nume(l)}: {Cum(l[0], unul, mai)}" : l.Count == oameni.Count ? "toți " + mai : $"{l.Count} {mai}");
            }
            Rele(oameni.Where(x => x.Value.obosit).Select(x => x.Key), "obosit", "obosiți");
            Rele(oameni.Where(x => x.Value.ranit || x.Value.ranaGrea).Select(x => x.Key), "rănit urât", "răniți urât");
            return (bune, rele);
        }
    }
}
