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
                if ((l.Viu || a.ridica && peAliatiLui && l.Cazut) && l.loc >= 0 && l.loc < a.peLocuri.Length && (a.peLocuri[l.loc] && (!a.langa || Langa(cine.loc, l.loc)) || a.siPeSine && l == cine))
                    r.Add(l);
            return r;
        }

        /// <summary>
        /// The one standing behind <paramref name="t"/> on the same line (the nearest one alive further back), or null:
        /// the second one struck by a piercing blow (<see cref="Abilitate.strapunge"/>).
        /// </summary>
        public static InLupta CelDinSpate(InLupta t, AsezareLupta s)
        {
            if (t == null || s == null) return null;
            var (linie, col) = AsezareLupta.Loc(t.loc);
            InLupta r = null;
            int cel = int.MaxValue;
            foreach (var l in t.aliat ? s.aliatiPusi : s.inamiciPusi)
            {
                if (l == t || !l.Viu || l.loc < 0) continue;
                var (li, co) = AsezareLupta.Loc(l.loc);
                if (li == linie && co > col && co < cel) { r = l; cel = co; }
            }
            return r;
        }

        /// <summary>Whom an ability aimed at <paramref name="t"/> strikes: all in its places at once, all on the target's
        /// line, the target and the one behind it (a piercing blow), or the target alone.</summary>
        public static List<InLupta> Loviti(InLupta cine, Abilitate a, InLupta t, AsezareLupta s)
        {
            if (a.toateDeodata) return Tinte(cine, a, s);
            if (a.peLinie)   // all alive on the target's line (Razele arzătoare), front first
            {
                int linie = AsezareLupta.Loc(t.loc).linie;
                var pe = (t.aliat ? s.aliatiPusi : s.inamiciPusi).FindAll(l => l.Viu && l.loc >= 0 && AsezareLupta.Loc(l.loc).linie == linie);
                pe.Sort((x, y) => x.loc.CompareTo(y.loc));
                if (!pe.Contains(t)) pe.Insert(0, t);
                return pe;
            }
            if (a.peColoana)   // all alive in the target's column, high and low (Cuțitele gemene), the target first
            {
                int col = AsezareLupta.Loc(t.loc).coloana;
                var pe = (t.aliat ? s.aliatiPusi : s.inamiciPusi).FindAll(l => l.Viu && l.loc >= 0 && l != t && AsezareLupta.Loc(l.loc).coloana == col);
                pe.Insert(0, t);
                return pe;
            }
            var r = new List<InLupta> { t };
            if (a.ricoseuri > 0)   // the glaive (Kaia): it bounces on, each time to the nearest foe not struck yet, anywhere
            {
                var cel = t;
                for (int k = 0; k < a.ricoseuri; k++)
                {
                    InLupta urm = null;
                    float best = float.MaxValue;
                    foreach (var l in t.aliat ? s.aliatiPusi : s.inamiciPusi)
                    {
                        if (!l.Viu || l.loc < 0 || r.Contains(l) || !l.gameObject.activeInHierarchy) continue;
                        float d = (l.transform.position - cel.transform.position).sqrMagnitude;
                        if (d < best) { best = d; urm = l; }
                    }
                    if (urm == null) break;
                    r.Add(urm);
                    cel = urm;
                }
                return r;
            }
            if (a.strapunge)
            {
                var spate = CelDinSpate(t, s);
                if (spate != null) r.Add(spate);
            }
            return r;
        }

        /// <summary>
        /// Who takes a blow meant for <paramref name="t"/>: a comrade guarding him (Vale's Garda); else the nearest one
        /// standing in front of him on his line with a wall up (Bram's Zidul); else he himself.
        /// </summary>
        public static InLupta CinePrimeste(InLupta t, AsezareLupta s)
        {
            if (t == null) return t;
            var p = t.CinePrimeste();
            if (p != t || s == null || t.loc < 0) return p;
            var (linie, col) = AsezareLupta.Loc(t.loc);
            InLupta zid = null;
            int cel = -1;
            foreach (var l in t.aliat ? s.aliatiPusi : s.inamiciPusi)
            {
                if (l == t || !l.Viu || l.loc < 0 || !l.Are(Efect.Zid)) continue;
                var (li, co) = AsezareLupta.Loc(l.loc);
                if (li == linie && co < col && co > cel) { zid = l; cel = co; }
            }
            return zid != null ? zid : t;
        }

        /// <summary>The ones a wall (Bram's Zidul) of <paramref name="zid"/> shelters now: those alive behind him on his line.</summary>
        public static List<InLupta> InSpateleZidului(InLupta zid, AsezareLupta s)
        {
            var r = new List<InLupta>();
            if (zid == null || s == null || zid.loc < 0) return r;
            var (linie, col) = AsezareLupta.Loc(zid.loc);
            foreach (var l in zid.aliat ? s.aliatiPusi : s.inamiciPusi)
            {
                if (l == zid || !l.Viu || l.loc < 0) continue;
                var (li, co) = AsezareLupta.Loc(l.loc);
                if (li == linie && co > col) r.Add(l);
            }
            return r;
        }

        /// <summary>Whether two places of one side are next to each other: one above the other, side by side on a line, or
        /// on the next column of the other line (diagonally; asked by the author, 17 December 2026: Vale in front, low, could
        /// not guard Finn at the middle, high).</summary>
        public static bool Langa(int a, int b)
        {
            if (a == b || a < 0 || b < 0) return false;
            var (_, ca) = AsezareLupta.Loc(a);
            var (_, cb) = AsezareLupta.Loc(b);
            return System.Math.Abs(ca - cb) <= 1;
        }

        /// <summary>Whether <paramref name="cine"/> can use the ability from where he stands, with someone in reach.</summary>
        public static bool PoateFolosi(InLupta cine, Abilitate a, AsezareLupta s)
        {
            if (cine == null || a == null || cine.loc < 0 || cine.loc >= a.dinLocuri.Length || !a.dinLocuri[cine.loc]) return false;
            return Tinte(cine, a, s).Count > 0;
        }
    }
}
