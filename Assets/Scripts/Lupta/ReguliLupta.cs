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
            int inFata = peAliatiLui ? 0 : PrimaColoana(tabara);
            foreach (var l in tabara)
                if ((l.Viu || a.ridica && peAliatiLui && l.Cazut) && l.loc >= 0 && l.loc < a.peLocuri.Length && (a.peLocuri[l.loc - inFata * 2] && (!a.langa || Langa(cine.loc, l.loc)) || a.siPeSine && l == cine))
                    r.Add(l);
            return r;
        }

        /// <summary>
        /// The foremost column of a side with someone standing in it. With nobody standing in front, those further back count
        /// as the front for the other side's blows (proposed by Claude): the group no longer steps forward by itself, and a
        /// whole group drawn back would otherwise be out of the reach of nearly every foe. 0 when all are down.
        /// </summary>
        public static int PrimaColoana(List<InLupta> tabara)
        {
            int col = int.MaxValue;
            foreach (var l in tabara)
                if (l.Viu && l.loc >= 0) col = System.Math.Min(col, AsezareLupta.Loc(l.loc).coloana);
            return col == int.MaxValue ? 0 : col;
        }

        /// <summary>All of a side standing on a line (0 low, 1 high), front first.</summary>
        public static List<InLupta> PeLinia(List<InLupta> tabara, int linie)
        {
            var pe = tabara.FindAll(l => l.Viu && l.loc >= 0 && AsezareLupta.Loc(l.loc).linie == linie);
            pe.Sort((x, y) => x.loc.CompareTo(y.loc));
            return pe;
        }

        /// <summary>The first one standing on each line of a side, wherever he stands on it, the low line's first.</summary>
        public static List<InLupta> Primii(List<InLupta> tabara)
        {
            var r = new List<InLupta>();
            for (int linie = 0; linie < 2; linie++)
            {
                var pe = PeLinia(tabara, linie);
                if (pe.Count > 0) r.Add(pe[0]);
            }
            return r;
        }

        /// <summary>Whom the heavy blow he has ready (<see cref="InLupta.Pregatita"/>) is meant for, if it fell now: for a
        /// charge, whoever stands on the line it was aimed at (nobody any more: none); for one on all in its places at once (the
        /// Pietros), whoever stands in them.</summary>
        public static List<InLupta> Amenintati(InLupta l, AsezareLupta s)
        {
            var p = l != null ? l.Pregatita : null;
            if (p == null || s == null) return new List<InLupta>();
            if (p.cu != null && p.cu.toateDeodata) return Tinte(l, p.cu, s);
            var tabara = l.aliat ? s.inamiciPusi : s.aliatiPusi;
            return p.linie < 0 ? Primii(tabara) : PeLinia(tabara, p.linie);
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
            if (a.primii) return Primii(t.aliat ? s.aliatiPusi : s.inamiciPusi);   // Zdrobirea
            if (a.peLinie)   // all alive on the target's line (Razele arzătoare), front first
            {
                var pe = PeLinia(t.aliat ? s.aliatiPusi : s.inamiciPusi, AsezareLupta.Loc(t.loc).linie);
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

        /// <summary>The nearest column from which one has something to use, by his abilities' places (of two as near, the one
        /// with more); -1 when he has something from where he stands, or from nowhere.</summary>
        public static int ColoanaMaiBuna(InLupta c)
        {
            if (c == null || c.loc < 0 || Cate(c.active, c.loc) > 0) return -1;
            int acum = AsezareLupta.Loc(c.loc).coloana, bun = -1, scor = 0;
            for (int col = 0; col < 3; col++)
            {
                int n = System.Math.Max(Cate(c.active, col * 2), Cate(c.active, col * 2 + 1));
                if (n == 0) continue;
                int s = 100 - 10 * System.Math.Abs(col - acum) + n;
                if (s > scor) { scor = s; bun = col; }
            }
            return bun;
        }

        /// <summary>How many of his abilities work from a place.</summary>
        public static int Cate(List<Abilitate> active, int loc)
        {
            int n = 0;
            foreach (var a in active) if (a != null && a.dinLocuri[loc]) n++;
            return n;
        }

        /// <summary>
        /// Where each of the group starts from, after the abilities of each (proposed by Claude; on the screen before the
        /// fight the player moves whom he wants: <see cref="LocurileGrupului"/>): of all the ways to stand, the one with
        /// nobody left without anything to do, then with the most abilities at hand; of those as good, the one where nobody
        /// would be left without any by stepping into the place in front of him when the one there falls (Elian not behind
        /// Vale), then the ones nearer to the front, then the one where whoever has nothing to do in front stands on the line
        /// whose first man holds longest (Elian on the veteran's: pulled to the front last), then the group's order. At most
        /// 720 ways, tried all.
        /// </summary>
        public static int[] LocuriDupaAbilitati(IList<FisaLuptator> grup)
        {
            int n = System.Math.Min(grup.Count, AsezareLupta.Locuri);
            var active = new List<Abilitate>[n];
            for (int i = 0; i < n; i++) active[i] = grup[i] != null ? grup[i].ActiveLaInceput() : new List<Abilitate>();
            var acum = new int[n];
            var bun = new int[n];
            for (int i = 0; i < n; i++) bun[i] = i;
            var scorBun = (int.MinValue, 0);
            var ocupat = new bool[AsezareLupta.Locuri];

            void Incearca(int i)
            {
                if (i == n)
                {
                    var s = Scor();
                    if (s.CompareTo(scorBun) > 0) { scorBun = s; System.Array.Copy(acum, bun, n); }
                    return;
                }
                for (int loc = 0; loc < AsezareLupta.Locuri; loc++)
                {
                    if (ocupat[loc]) continue;
                    ocupat[loc] = true;
                    acum[i] = loc;
                    Incearca(i + 1);
                    ocupat[loc] = false;
                }
            }

            (int, int) Scor()   // the second only parts those equal at the first
            {
                int s = 0, adapost = 0;
                for (int i = 0; i < n; i++)
                {
                    int loc = acum[i], cate = 0;
                    foreach (var a in active[i])
                    {
                        if (a == null || !a.dinLocuri[loc]) continue;
                        bool areCui = !a.langa || a.siPeSine;   // one for a comrade next to him needs one there (Garda)
                        for (int j = 0; j < n && !areCui; j++) areCui = j != i && a.peLocuri[acum[j]] && Langa(loc, acum[j]);
                        if (areCui) cate++;
                    }
                    s += cate == 0 ? -100000 : cate * 1000;
                    if (loc >= 2 && ocupat[loc - 2] && Cate(active[i], loc - 2) == 0) s -= 50;
                    s -= AsezareLupta.Loc(loc).coloana;
                    int linie = AsezareLupta.Loc(loc).linie, primul = System.Array.IndexOf(acum, linie);   // column 0 of his line
                    if (primul >= 0 && primul != i && grup[primul] != null && Cate(active[i], linie) == 0) adapost += grup[primul].viata + grup[primul].armura;
                }
                return (s, adapost);
            }

            Incearca(0);
            return bun;
        }
    }
}
