using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    public static partial class Calatoria
    {
        /// <summary>
        /// The scenes of the road seen up close along a way: each kind of land has its own, and between two of them stands the
        /// painted passage from the one to the other (Surse/Fundaluri/Trecere), walked through like any stretch, in both
        /// directions. <see cref="Drumuri"/> names them all ("padure", "padure>podis"). The eight passages are laid out alike,
        /// their middle after <see cref="k_Mijloc"/> units of walking, so a passage opens with the group as far back from it as
        /// the hours left to the border say, and they step into the other land at its own hour. It opens when nobody sees the
        /// road change: when the road is opened, after a fight, at dawn; in plain sight only when two borders come on the same
        /// day. The words, the events and the fights go by the way itself (<see cref="Teren"/>), never by the picture.
        /// </summary>
        public class Treceri
        {
            const float k_Mijloc = 200f;     // units of walking from where a passage's scene begins to its middle (route= in its file)
            const float k_LaVedere = 82f;    // so far before it only the first land is on the screen: it may open there in plain sight
            const float k_Dupa = 60f;        // so far past it, only the second one
            const float k_Pas = 2.254f;      // the walkers' pace in the scenes, in units a second (group= in their files)
            const float k_Scurt = 3f;        // hours: a land crossed sooner, between two others, is not worth two passages

            class Loc
            {
                public string teren, scena, trecere;   // the land, its own scene, the passage to the next one (null = none)
                public float de, pana;                 // from when to when, in hours of walking
            }

            readonly List<Loc> m_Locuri = new List<Loc>();
            readonly float m_Secunde;

            /// <param name="secundePeOra">How many seconds an hour of walking lasts on the road seen up close.</param>
            public Treceri(HartaSectorului.Plan p, float secundePeOra = 4f)
            {
                m_Secunde = secundePeOra;
                if (p?.terenuri == null || p.ore == null) return;
                for (int i = 1; i < p.ore.Count && i < p.terenuri.Count; i++)
                {
                    if (p.ore[i] <= p.ore[i - 1]) continue;
                    var u = m_Locuri.Count > 0 ? m_Locuri[m_Locuri.Count - 1] : null;
                    if (u != null && u.teren == p.terenuri[i]) u.pana = p.ore[i];
                    else m_Locuri.Add(new Loc { teren = p.terenuri[i], de = p.ore[i - 1], pana = p.ore[i] });
                }
                // half an hour of field between the crops and the forest: its neighbours share it
                for (int i = 1; i < m_Locuri.Count - 1; i++)
                {
                    Loc l = m_Locuri[i], a = m_Locuri[i - 1], b = m_Locuri[i + 1];
                    if (l.pana - l.de >= k_Scurt) continue;
                    m_Locuri.RemoveAt(i);
                    a.pana = b.de = (l.de + l.pana) / 2f;
                    if (a.teren == b.teren)
                    {
                        a.pana = b.pana;
                        m_Locuri.RemoveAt(i);
                    }
                    i = 0;   // (those left are looked at again)
                }
                for (int i = 0; i < m_Locuri.Count; i++)
                {
                    m_Locuri[i].scena = Scena(m_Locuri[i].teren);
                    if (i + 1 < m_Locuri.Count) m_Locuri[i].trecere = Scena(m_Locuri[i].teren + ">" + m_Locuri[i + 1].teren);
                }
            }

            static string Scena(string ce) => ce != null && Drumuri.TryGetValue(ce, out var s) ? s : null;

            // units walked in an hour (at twice the pace the hours pass twice as fast, the walkers don't)
            float PeOra => k_Pas * m_Secunde / Pasul.Viteza;

            int La(float mers)
            {
                int i = 0;
                while (i < m_Locuri.Count - 1 && m_Locuri[i].pana <= mers) i++;
                return i;
            }

            /// <summary>The scene for the group after <paramref name="mers"/> hours of the way (null = none is known).
            /// <paramref name="acum"/>: the one they are walking in, kept as long as it can be; null: nobody sees the road change
            /// now, so today's passage opens however far it still is, and one well behind is left.</summary>
            public string Scena(float mers, string acum)
            {
                if (m_Locuri.Count == 0) return null;
                int i = La(mers);
                var l = m_Locuri[i];
                string dupa = i > 0 ? m_Locuri[i - 1].trecere : null;
                float pana = (l.pana - mers) * PeOra, de = (mers - l.de) * PeOra;
                bool azi = l.pana <= Oprire;   // (a border beyond tonight's camp waits for the dawn)
                if (acum == null)
                {
                    if (l.trecere != null && pana <= k_Mijloc && (azi || dupa == null || de >= k_Dupa)) return l.trecere;
                    return dupa != null && de < k_Dupa ? dupa : l.scena;
                }
                if (acum == l.trecere) return acum;
                // in plain sight: once the passage behind is off the screen, or past the middle of a narrow land
                if (l.trecere != null && azi && pana <= k_LaVedere && (acum != dupa || de >= Mathf.Min(k_Dupa, (de + pana) / 2f))) return l.trecere;
                return acum == l.scena || acum == dupa ? acum : l.scena;
            }

            /// <summary>How far into that scene the group stands, in units from where it begins (0 for a land's own).</summary>
            public float Unde(float mers, string scena)
            {
                if (scena == null || m_Locuri.Count == 0) return 0f;
                int i = La(mers);
                if (scena == m_Locuri[i].trecere) return Mathf.Max(0f, k_Mijloc - (m_Locuri[i].pana - mers) * PeOra);
                return i > 0 && scena == m_Locuri[i - 1].trecere ? k_Mijloc + (mers - m_Locuri[i].de) * PeOra : 0f;
            }
        }
    }
}
