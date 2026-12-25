using System.Collections.Generic;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Two bars of one line keep clear of one another (proposed by Claude). A bar stands under the middle of its fighter, and one
    /// who is wide (the hunter with his long spear, the standard bearer with his pole) is moved from his place so that all of him
    /// stays on the field: his bar lay then over the numbers of the one beside him. The two share the way, half each; with room
    /// between them, as in every fight of usual fighters, nothing moves.
    /// </summary>
    public partial class InterfataLupta
    {
        const float k_IntreBare = 4f;         // left free between the numbers of one and the next bar
        const float k_SeIncruciseaza = 90f;   // over one another by more than this: they pass each other, going to other places

        struct Capete { public InLupta l; public Bara b; public float st, dr, tinta; }   // where a bar and its numbers begin and end, and how far it should give way

        readonly Capete[] m_PeLinie = new Capete[AsezareLupta.Locuri];
        readonly Dictionary<InLupta, float> m_Alaturi = new Dictionary<InLupta, float>();   // how far each bar stands now from under its fighter's middle

        /// <summary>How far his bar stands from under his middle: what hangs on its ends goes with it.</summary>
        float Alaturi(InLupta l) => m_Alaturi.TryGetValue(l, out float d) ? d : 0f;

        /// <summary>How far the numbers go past a bar's end (<see cref="ScrieCifrele"/>).</summary>
        static float LatimeaCifrelor(Bara b) => 8f + b.cifra.rectTransform.sizeDelta.x + (b.scut.enabled ? 22f + b.cifraArmura.rectTransform.sizeDelta.x : 0f);

        /// <summary>After the bars were put, each under its fighter.</summary>
        void DesparteBarele()
        {
            DesparteBarele(asezare.aliatiPusi, 0);
            DesparteBarele(asezare.aliatiPusi, 1);
            DesparteBarele(asezare.inamiciPusi, 0);
            DesparteBarele(asezare.inamiciPusi, 1);
        }

        void DesparteBarele(List<InLupta> tabara, int linie)
        {
            int n = 0;
            foreach (var l in tabara)
            {
                if (n == m_PeLinie.Length || AsezareLupta.Loc(l.loc).linie != linie || !m_BareLuptatori.TryGetValue(l, out var b) || !b.masurat || !b.root.gameObject.activeSelf) continue;
                float x = b.root.anchoredPosition.x;
                var c = new Capete { l = l, b = b, st = x - k_BaraL * 0.5f - (b.disc != null ? 27f : 0f), dr = x + k_BaraL * 0.5f + LatimeaCifrelor(b) };
                int i = n++;
                for (; i > 0 && m_PeLinie[i - 1].st > c.st; i--) m_PeLinie[i] = m_PeLinie[i - 1];   // from the left to the right
                m_PeLinie[i] = c;
            }
            for (int pas = 0; pas < 3; pas++)
                for (int i = 1; i < n; i++)
                {
                    ref var p = ref m_PeLinie[i - 1];
                    ref var q = ref m_PeLinie[i];
                    float peste = p.dr + p.tinta + k_IntreBare - q.st - q.tinta;
                    if (peste <= 0f || p.dr - q.st > k_SeIncruciseaza) continue;
                    p.tinta -= peste * 0.5f;
                    q.tinta += peste * 0.5f;
                }
            for (int i = 0; i < n; i++)
            {
                // at once when it first shows; then gently: someone falls or steps past, and the way between them changes
                var c = m_PeLinie[i];
                float d = m_Alaturi.TryGetValue(c.l, out float acum) ? Mathf.MoveTowards(acum, c.tinta, Time.unscaledDeltaTime * 160f) : c.tinta;
                m_Alaturi[c.l] = d;
                if (d != 0f) c.b.root.anchoredPosition += new Vector2(d, 0f);
            }
        }
    }
}
