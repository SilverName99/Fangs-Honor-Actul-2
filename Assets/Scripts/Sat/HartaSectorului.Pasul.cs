using System.Linq;

namespace FangsHonor.Sat
{
    /// <summary>What the book asks the sector's map: where a mission's step leads on it, and where the group is.</summary>
    public partial class HartaSectorului
    {
        /// <summary>The sheet of a place is open (at the bottom of the map).</summary>
        public bool FoaieDeschisa => m_Card != null && m_Card.gameObject.activeSelf;

        /// <summary>The place where the group is.</summary>
        public Loc UndeEste => Aici;

        /// <summary>The place a step asks to be reached, or the one whose barrier it asks to be opened (null = none on this
        /// map, or the group is there): the rule of the gold "!" on the map (<see cref="LoculMisiunii()"/>), for any
        /// mission's step.</summary>
        public Loc LoculPasului(string semne)
        {
            foreach (var x in (semne ?? "").Split(','))
            {
                string s = x.Trim();
                var l = s.StartsWith("ajuns_") ? Gaseste(s.Substring(6))
                    : s == "@plecat" ? Gaseste(bariere.FirstOrDefault()?.ocolis)
                    : Gaseste(bariere.Find(b => b.liber == s)?.loc);
                if (l != null) return l == Aici ? null : l;
            }
            return null;
        }
    }
}
