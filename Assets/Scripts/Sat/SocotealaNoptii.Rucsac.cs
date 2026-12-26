using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    // What the thing chosen from the backpack would do tonight, by this plan, or why it would stay there (its rules:
    // TreburiTabara.Rucsac.cs).
    public partial class SocotealaNoptii
    {
        /// <summary>The thing chosen would do something tonight: it is used up at "Dormi".</summary>
        public readonly bool Foloseste;

        /// <summary>What it would do, or why it stays in the backpack (null: nothing is chosen).</summary>
        public readonly string CeFace;

        (bool, string) DinRucsac(string id, Grupul.Membru alifia, int viataLui, bool legatura, bool cuFolos, float faraLumanare)
        {
            switch (id)
            {
                case "miere":
                    if (TreburiTabara.CuMierea(m_Treburi, m_VorbaCu) is not { } gusta) return (false, "în seara asta n-ar crește încrederea nimănui");
                    string nume = gusta.fisa.nume;
                    return (true, $"încrederea {GrupulPeDrum.Al(nume)} crește la {Grupul.IncredereaLui(nume) + 1} din {Grupul.IncredereMax}");
                case "alifie":
                    if (alifia == null) return (false, "nimeni n-are nevoie de ea");
                    string al = GrupulPeDrum.Al(alifia.fisa.nume);
                    int cat = Mathf.Min(alifia.ViataMax, viataLui + TreburiTabara.AlifieViata) - viataLui;
                    string viata = cat > 0 ? $"+{cat} viață {al}" : null, rana = alifia.noptiRanaGrea > 0 && !m_Treburi.Values.Contains(Treaba.Oblojirea) ? $"rana grea a {al} se închide" : null;
                    return (true, rana == null ? viata : viata == null ? rana : $"{rana}, +{cat} viață");
                case "musetel":
                    return !legatura ? (false, "Elian face deja ceaiul") : cuFolos ? (true, Ceaiul() ?? "trece oboseala")
                         : (false, atac > 0f ? "fără o luptă la noapte, nimeni n-are nevoie de ceai" : "nimeni n-are nevoie de ceai");
                case "lumanari":
                    return TreburiTabara.CuLumanarea(m_Treburi.Values, faraLumanare) ? (true, $"risc {Procent(atac)}, nu {Procent(faraLumanare)}")
                         : (false, straja.Count == 0 ? "nu stă nimeni de strajă" : faraLumanare <= 0f ? "aici nu vine nicio fiară" : "riscul e deja sub 2%");
            }
            return (false, null);
        }
    }
}
