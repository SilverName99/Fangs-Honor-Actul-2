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
            public bool alifie;   // the ointment out of the backpack is for him
        }

        public readonly bool foc, ceaun;
        public readonly int lemneMin, lemneMax, vanatMin, vanatMax;   // gathered and hunted tonight, from-to
        public readonly int lemneGata, lemneFoc;                      // the wood lying ready at a named stop; what its fire takes
        public readonly int trebuie, mancat;                          // the rations of the supper: needed, eaten
        public readonly int damb;                                     // and the one the zimbrac takes before it (in the forest)
        public readonly Grupul.Membru inSa;                           // who will sleep in the saddle tomorrow, after his watch
        public readonly List<Grupul.Membru> flamanzi, straja;
        public readonly float atac;
        public readonly int viata, viataDupa, viataMax, oblojire;
        public readonly Dictionary<Grupul.Membru, Om> oameni = new Dictionary<Grupul.Membru, Om>();

        readonly IReadOnlyDictionary<Grupul.Membru, Treaba> m_Treburi;
        readonly string m_Teren;
        readonly Calatoria.LocDePopas m_Popas;
        readonly string m_VorbaCu;   // with whom Vale would talk at the fire

        public SocotealaNoptii(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi, string teren, bool ploua, bool foc, int ziuaMaine, Calatoria.LocDePopas popas = null, string vorbaCu = null, string dinRucsac = null)
        {
            m_VorbaCu = vorbaCu;
            m_Treburi = treburi;
            m_Teren = teren;
            m_Popas = popas;
            this.foc = foc;
            var membri = treburi.Keys.ToList();
            bool Are(Treaba x) => treburi.Values.Contains(x);

            foreach (var kv in treburi)
            {
                if (kv.Value != Treaba.Lemne) continue;
                var (min, max) = TreburiTabara.LemneIntre(kv.Key, teren, popas);
                lemneMin += min;
                lemneMax += max;
            }
            lemneGata = Mathf.RoundToInt(TreburiTabara.Regula(popas, "lemne"));
            lemneFoc = TreburiTabara.LemneleFocului(popas);
            if (Are(Treaba.Vanatoarea)) (vanatMin, vanatMax) = Vanatul(teren);

            ceaun = Are(Treaba.LaCeaun);
            damb = Mathf.Min(Animale.DinDesagi(teren), Grupul.Ratii + vanatMin);
            int ratii = Grupul.Ratii + vanatMin - damb;
            trebuie = TreburiTabara.RatiiNecesare(membri.Count, ceaun);
            mancat = Mathf.Min(trebuie, ratii);
            flamanzi = membri.OrderByDescending(m => m.noptiFlamand).Skip(TreburiTabara.Satui(membri.Count, ratii, ceaun)).ToList();
            straja = membri.Where(m => TreburiTabara.Toate[treburi[m]].paza > 0).ToList();
            int paza = TreburiTabara.Paza(treburi.Values);
            float faraLumanare = atac = TreburiTabara.SansaAtac(teren, foc, ploua, paza, popas);
            bool lumanare = dinRucsac == "lumanari" && TreburiTabara.CuLumanarea(treburi.Values, faraLumanare);
            if (lumanare) atac = TreburiTabara.SansaAtac(teren, foc, ploua, paza + TreburiTabara.LumanarePaza, popas);

            bool ultimul = Are(Treaba.UltimulDeStraja), legatura = dinRucsac == "musetel" && !Are(Treaba.Musetel), ceai = Are(Treaba.Musetel) || legatura, strajaOdihnita = TreburiTabara.StrajaOdihnita(popas);
            oblojire = Are(Treaba.Oblojirea) ? TreburiTabara.Oblojire + (foc ? TreburiTabara.OblojireCuFoc : 0) + Mathf.RoundToInt(TreburiTabara.Regula(popas, "oblojire")) : 0;
            int Nopti(Grupul.Membru m) => flamanzi.Contains(m) ? m.noptiFlamand + 1 : 0;
            int Oblojit(Grupul.Membru m) => m.Viu && Nopti(m) < TreburiTabara.FlamandNeoblojit ? Mathf.Min(m.ViataMax, m.viata + oblojire) : m.viata;
            var alifia = dinRucsac != "alifie" ? null
                : TreburiTabara.CuAlifia(membri.Where(m => m.Viu && Nopti(m) < TreburiTabara.FlamandNeoblojit).Select(m => (m, Oblojit(m), m.noptiRanaGrea > 0 && !Are(Treaba.Oblojirea))));
            bool cuFolos = false;   // the tea of the backpack takes something away
            foreach (var m in membri)
            {
                var info = TreburiTabara.Toate[treburi[m]];
                int nopti = Nopti(m), v = Oblojit(m), cat = 0;
                bool oblojit = Are(Treaba.Oblojirea) && nopti < TreburiTabara.FlamandNeoblojit;
                if (m == alifia) v = Mathf.Min(m.ViataMax, v + TreburiTabara.AlifieViata);
                bool doarme = info.odihneste && nopti == 0;
                if (doarme) cat = TreburiTabara.Odihna(foc, popas) + (ultimul ? TreburiTabara.DormMaiBine : 0);
                if (nopti > 0) cat -= TreburiTabara.Flamand;
                if (m.noptiSangerare > 0) cat -= TreburiTabara.RanaUrataPeNoapte;
                if (m.noptiOtrava > 0) cat -= TreburiTabara.RanaUrataPeNoapte;
                var om = new Om
                {
                    viata = Mathf.Clamp(v + cat, 1, m.ViataMax),
                    armura = doarme && foc ? Mathf.Min(TreburiTabara.OdihnaArmura, Mathf.Max(0, m.ArmuraMax - m.armura)) : 0,
                    eraObosit = m.obosit,
                    ranit = !ceai && (m.noptiSangerare > 1 || m.noptiOtrava > 1),
                    ranaGrea = !oblojit && m != alifia && m.noptiRanaGrea > 1,
                    inchisa = oblojit && m.noptiRanaGrea > 0,
                    alifie = m == alifia,
                };
                om.odihna = doarme ? Mathf.Max(0, om.viata - v) : 0;
                bool deFoame = nopti >= TreburiTabara.FlamandObosit, linistit = info.vegheaza && strajaOdihnita;   // (awake, but not tired of it)
                bool faraCeai = (info.vegheaza && !linistit) || (doarme || linistit ? m.obositPanaInZiua >= ziuaMaine : m.obosit);
                om.obosit = deFoame || !ceai && faraCeai;
                // (the horse's gift: the first one the watch would leave tired)
                if (om.obosit && !deFoame && info.vegheaza && m.obositPanaInZiua < ziuaMaine && inSa == null) om.obosit = (inSa = Animale.InSa(new[] { m })) == null;
                cuFolos |= !deFoame && faraCeai || m.noptiSangerare > 1 || m.noptiOtrava > 1;
                oameni[m] = om;
                viata += m.viata;
                viataDupa += om.viata;
                viataMax += m.ViataMax;
            }
            (Foloseste, CeFace) = DinRucsac(dinRucsac, alifia, alifia != null ? Oblojit(alifia) : 0, legatura, cuFolos, faraLumanare);
        }

        /// <summary>The armfuls there will be when the fire has burnt, from-to: no more than can be carried.</summary>
        public (int min, int max) LemneRamase
        {
            get
            {
                int are = Grupul.Lemne + lemneGata;
                return (Mathf.Clamp(are + lemneMin - lemneFoc, 0, TreburiTabara.PlafonLemne), Mathf.Clamp(are + lemneMax - lemneFoc, 0, TreburiTabara.PlafonLemne));
            }
        }

        /// <summary>The rations of a hunt, from-to.</summary>
        public static (int min, int max) Vanatul(string teren) => teren == "padure" ? (3, 5) : teren == "podis" ? (2, 4) : (1, 3);

        /// <summary>"2 brațe", "1–3 brațe".</summary>
        public static string Intre(int min, int max, string unu, string multe) =>
            min >= max ? HartaSectorului.Cate(max, unu, multe) : $"{min}–{HartaSectorului.Cate(max, unu, multe)}";

        /// <summary>The chance in percent, as it is written.</summary>
        public static string Procent(float sansa)
        {
            int p = Mathf.RoundToInt(sansa * 100f);
            return p > 0 || sansa <= 0f ? p + "%" : "sub 1%";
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
