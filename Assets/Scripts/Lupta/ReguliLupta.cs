using System.Collections.Generic;

namespace FangsHonor.Lupta
{
    /// <summary>The fight's rules about places: who can use an ability from where, and whom it reaches.</summary>
    public static class ReguliLupta
    {
        /// <summary>The fighters an ability of <paramref name="cine"/> can reach now (alive, in its places).</summary>
        public static List<InLupta> Tinte(InLupta cine, Abilitate a, AsezareLupta s)
        {
            var r = new List<InLupta>();
            if (cine == null || a == null || s == null) return r;
            if (a.peSine)
            {
                r.Add(cine);
                return r;
            }
            bool peAliatiLui = a.peAliati;
            var tabara = (cine.aliat == peAliatiLui) ? s.aliatiPusi : s.inamiciPusi;
            foreach (var l in tabara)
                if (l.Viu && l.loc >= 0 && l.loc < a.peLocuri.Length && a.peLocuri[l.loc])
                    r.Add(l);
            return r;
        }

        /// <summary>Whether <paramref name="cine"/> can use the ability from where he stands, with someone in reach.</summary>
        public static bool PoateFolosi(InLupta cine, Abilitate a, AsezareLupta s)
        {
            if (cine == null || a == null || cine.loc < 0 || cine.loc >= a.dinLocuri.Length || !a.dinLocuri[cine.loc]) return false;
            return Tinte(cine, a, s).Count > 0;
        }
    }
}
