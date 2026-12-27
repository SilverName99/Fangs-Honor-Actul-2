using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    // What the plan brings, in the words of the two places it is read on: one short word on somebody's tag at the fire, one
    // or two short lines on a chore's card. How each is meant: a gain (1), neither (0), a loss (-1). The numbers are the
    // rules' own (TreburiTabara); the words are PROVISIONAL (proposed by Claude). There Kaia is said alone, without Ember.
    public partial class SocotealaNoptii
    {
        /// <summary>What his chore brings, on his tag: some fourteen letters at most.</summary>
        public (string text, int fel) PeEticheta(Grupul.Membru m)
        {
            if (flamanzi.Contains(m)) return ("flămând" + A(m), -1);
            var om = oameni[m];
            switch (m_Treburi[m])
            {
                case Treaba.Lemne:
                    var (min, max) = TreburiTabara.LemneIntre(m, m_Teren, m_Popas);
                    return max == 0 ? ("nu găsește", -1) : min == 0 ? (max == 1 ? "poate lemne" : $"0–{max} lemne", 0)
                         : (max == 1 ? "aduce lemne" : $"+{(min == max ? "" : min + "–")}{max} lemne", 1);
                case Treaba.Straja:
                case Treaba.StrajaVeteranului:
                case Treaba.UltimulDeStraja:
                    return om.obosit ? ("mâine obosit" + A(m), -1) : ("risc " + Procent(atac), 1);
                case Treaba.Odihna:
                    return om.odihna > 0 ? ($"+{om.odihna} viață", 1) : om.eraObosit && !om.obosit ? ("mâine odihnit" + A(m), 1)
                         : om.armura > 0 ? ($"+{om.armura} armură", 1) : ("doarme", 0);
                case Treaba.VorbaBuna: return Vorba is { } cu ? (cu, Grupul.LaPlafon(m_VorbaCu) ? 0 : 1) : ("n-are cu cine", 0);
                case Treaba.Oblojirea: return Inchise > 0 ? (Inchise == 1 ? "închide rana" : "închide rănile", 1) : Raniti ? ($"+{oblojire} fiecăruia", 1) : ("n-are ce obloji", 0);
                case Treaba.Musetel: return Ceaiul() != null ? ("ceai de leac", 1) : ("ceai cald", 0);
                case Treaba.LaCeaun: return trebuie < TreburiTabara.RatiiNecesare(m_Treburi.Count, false) ? ("cruță rații", 1) : ("gătește", 0);
                case Treaba.Iscoada: return ("monede, vești", 1);
                case Treaba.Vanatoarea: return ($"+{Intre(vanatMin, vanatMax, "rație", "rații")}", 1);
                case Treaba.Urmele: return ("gata de fiare", 1);
                case Treaba.Povestea: return ("curaj mâine", 1);
                case Treaba.Nicovala: return Lovite ? ("armuri întregi", 1) : ("n-are ce repara", 0);
                case Treaba.Ascutirea: return ($"+{TreburiTabara.AscutitDauna}% daune", 1);
            }
            return ("", 0);
        }

        /// <summary>The same on the chore's card; when it can bring nothing tonight, why.</summary>
        public List<(string text, int fel)> PeCartonas(Grupul.Membru m)
        {
            var om = oameni[m];
            var l = new List<(string, int)>();
            switch (m_Treburi[m])
            {
                case Treaba.Lemne:
                    var (min, max) = TreburiTabara.LemneIntre(m, m_Teren, m_Popas);
                    string cate = $"{Intre(min, max, "braț", "brațe")} de lemne";
                    if (max == 0) l.Add(("nu găsește nimic", -1));
                    else if (min == 0) l.Add((max == 1 ? "cel mult un braț de lemne" : cate, 0));
                    else l.Add(($"+{cate}{(foc && !FocFara(m) ? ": focul arde" : "")}", 1));
                    break;
                case Treaba.Straja:
                case Treaba.StrajaVeteranului:
                case Treaba.UltimulDeStraja:
                    l.Add(atac <= 0f ? ("nicio fiară aici", 0) : (atac < 0.005f ? "risc sub 1%" : $"risc de fiare: {Procent(atac)}", 1));
                    if (om.obosit) l.Add(("mâine obosit" + A(m), -1));
                    else if (m == inSa) l.Add(("mâine doarme în șa", 1));
                    break;
                case Treaba.Odihna:
                    if (flamanzi.Contains(m)) l.Add(($"flămând{A(m)}, nu se reface", -1));
                    else
                    {
                        if (om.odihna > 0) l.Add(($"+{om.odihna} viață", 1));
                        if (om.eraObosit && !om.obosit) l.Add(("trece oboseala", 1));
                        if (om.armura > 0 && l.Count < 2) l.Add(($"+{om.armura} armură", 1));
                        if (l.Count == 0) l.Add(("doarme până în zori", 0));
                    }
                    break;
                case Treaba.VorbaBuna:
                    l.Add((Vorba ?? "n-are cu cine", 0));
                    if (m_VorbaCu != null) l.Add(Grupul.LaPlafon(m_VorbaCu) ? ("nu mai crește", 0) : ("+1 încredere", 1));
                    break;
                case Treaba.Oblojirea:
                    if (Raniti) l.Add(($"+{oblojire} viață fiecăruia", 1));
                    if (Inchise > 0) l.Add((Inchise == 1 ? "închide rana grea" : "închide rănile grele", 1));
                    if (l.Count == 0) l.Add(("nimeni nu e rănit", 0));
                    break;
                case Treaba.Musetel: l.Add(Ceaiul() is { } trece ? (trece, 1) : ("un ceai cald pentru toți", 0)); break;
                case Treaba.LaCeaun: l.Add(Ceaunul()); break;
                case Treaba.Iscoada: l.Add(("monede, ierburi sau vești", 1)); break;
                case Treaba.Vanatoarea: l.Add(($"+{Intre(vanatMin, vanatMax, "rație", "rații")}", 1)); break;
                case Treaba.Urmele: l.Add(("fiarele de mâine, văzute din timp", 1)); break;
                case Treaba.Povestea: l.Add(($"mâine: +{TreburiTabara.CurajPrecizie} precizie, +{TreburiTabara.CurajPrecizie}% critic", 1)); break;
                case Treaba.Nicovala: l.Add(Lovite ? ("repară armura tuturor", 1) : ("armurile sunt întregi", 0)); break;
                case Treaba.Ascutirea: l.Add(($"mâine: +{TreburiTabara.AscutitDauna}% daune pentru toți", 1)); break;
            }
            return l;
        }

        // what Finn's cooking changes tonight: fewer rations, or more people fed from the few there are
        (string, int) Ceaunul()
        {
            int oameni = m_Treburi.Count, ratii = Grupul.Ratii + vanatMin - damb;
            int cu = TreburiTabara.Satui(oameni, ratii, true), fara = TreburiTabara.Satui(oameni, ratii, false), cer = TreburiTabara.RatiiNecesare(oameni, false);
            if (ratii <= 0) return ("n-are ce găti", -1);
            string din = ratii == 1 ? "dintr-o rație" : $"din {ratii} rații";
            if (cu < oameni) return cu > fara ? ($"{din} mănâncă {cu}, nu {fara}", 1) : ($"{din}, tot {Cati(cu)} mănâncă", -1);
            return trebuie < cer ? ($"cina cere {(trebuie == 1 ? "o rație" : trebuie + " rații")}, nu {cer}", 1) : ("cina cere la fel", 0);
        }

        // "cu Finn" (null: Vale is alone)
        string Vorba => oameni.Keys.FirstOrDefault(m => m.fisa.nume == m_VorbaCu) is { } cu ? "cu " + TreburiTabara.Scurt(cu.fisa.Persoana) : null;

        /// <summary>The ending of what is said of her: "obosită".</summary>
        public static string A(Grupul.Membru m) => m.fisa.Persoana.StartsWith("Kaia") || m.fisa.Persoana.StartsWith("Tessa") ? "ă" : "";

        static string Cati(int n) => n switch { 1 => "unul", 2 => "doi", 3 => "trei", 4 => "patru", 5 => "cinci", _ => n.ToString() };

        /// <summary>Would the fire burn without the wood he brings?</summary>
        bool FocFara(Grupul.Membru m) =>
            TreburiTabara.SansaFocului(m_Treburi.Where(x => x.Key != m).ToDictionary(x => x.Key, x => x.Value), m_Teren, m_Popas) >= 0.7f;

        bool Raniti => oameni.Keys.Any(x => x.Viu && x.viata < x.ViataMax);
        int Inchise => oameni.Values.Count(x => x.inchisa);   // the heavy wounds Elian closes tonight
        bool Lovite => oameni.Keys.Any(x => x.armura < x.ArmuraMax);

        // what the chamomile tea takes away tonight: the wounds carried and the tiredness, the watch's too (null: nothing)
        string Ceaiul()
        {
            bool otrava = oameni.Keys.Any(x => x.noptiOtrava > 0), sange = oameni.Keys.Any(x => x.noptiSangerare > 0);
            bool oboseala = straja.Count > 0 || oameni.Any(x => x.Key.obosit && !x.Value.obosit);
            if (otrava && sange) return oboseala ? "trec rănile și oboseala" : "trec otrava și sângerarea";
            string rana = otrava ? "otrava" : sange ? "sângerarea" : null;
            return rana == null ? (oboseala ? "trece oboseala" : null) : oboseala ? $"trec {rana} și oboseala" : "trece " + rana;
        }
    }
}
