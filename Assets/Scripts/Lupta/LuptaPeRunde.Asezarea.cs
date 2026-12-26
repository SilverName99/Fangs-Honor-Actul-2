using System.Collections;
using System.Collections.Generic;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// Before the first round, when the fight does not take the group by surprise (decided by the author): the player puts
    /// each of ours on his place, on the field itself (in the interface, the screen „Pregătirea”:
    /// InterfataLupta.Asezarea.cs). The foes wait and no time passes. They stand at first on the places of
    /// <see cref="LocurileGrupului"/>, which then remembers where they were put.
    /// </summary>
    public partial class LuptaPeRunde
    {
        /// <summary>The next fight begins with it: one on the road, unless it takes the group by surprise (set by
        /// Sat.Calatoria); not a lesson, nor a try-out from F2.</summary>
        [Uitat("of the fight about to begin")] public static bool CuAsezare;

        /// <summary>The group is being put on its places; the first round waits for <see cref="IncepeLupta"/>.</summary>
        public bool SeAseaza { get; private set; }

        readonly Queue<(InLupta l, int loc)> m_DeMutat = new Queue<(InLupta, int)>();

        /// <summary>The places are chosen: the first round comes, once whoever is still walking has got to his own.</summary>
        public void IncepeLupta() => SeAseaza = false;

        IEnumerator AsazaGrupul()
        {
            var ai = asezare.aliatiPusi;
            if (ai.Count == 0) yield break;
            SeAseaza = true;
            ui.laAsezare = (l, loc) => { if (SeAseaza) m_DeMutat.Enqueue((l, loc)); };
            ui.laIncepe = IncepeLupta;
            ui.IncepeAsezarea(ai[0]);
            while (SeAseaza || m_DeMutat.Count > 0)
            {
                if (m_DeMutat.Count == 0)
                {
                    yield return null;
                    continue;
                }
                var (l, loc) = m_DeMutat.Dequeue();
                if (l.loc == loc) continue;
                var cel = ai.Find(x => x != l && x.loc == loc);   // whoever stands there takes his place
                yield return Muta(cel != null ? new[] { (l, loc), (cel, l.loc) } : new[] { (l, loc) });
            }
            LocurileGrupului.TineMinte(ai);
            ui.GataAsezarea();
        }
    }
}
