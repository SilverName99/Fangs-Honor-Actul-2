using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FangsHonor.Sat
{
    // What didn't fit in the backpack (Rucsacul.DeLuat: a gift, a thing found, what is left after a fight) lies on the plank,
    // before Vale, and what is put out of the backpack to make room lies beside it. Nothing is lost here: each can still be
    // taken until the screen closes, and closing it asks once, at the left of the tray, about what nobody said to leave.
    public partial class FoileRucsacului
    {
        /// <summary>In Vale's room: what is left goes into the chest.</summary>
        public bool Acasa;

        readonly HashSet<string> m_Lasate = new HashSet<string>();   // "Lasă-l" was said of it

        // said as of several: more than one, or a name that is of several by itself
        static bool Multe(string id, int cate) => cate > 1 || id == "ciuperci" || id == "lemne";

        void Asteapta()
        {
            var lucruri = Lucrurile(true);
            m_Lasate.RemoveWhere(id => lucruri.All(l => l.id != id));
            if (m_Ales == null && !LocAles.HasValue && lucruri.FirstOrDefault(l => !m_Lasate.Contains(l.id)) is { } primul) (m_Ales, m_AlesSus, m_AlesLoc, m_AlesSingur) = (primul, true, 0, true);
            var p = Tava.Zona(m_T.spate, "Vale");
            var chip = Tava.Piesa("vale_normal");   // (his portrait of the talks; the road's scenes have none)
            if (chip != null) m_T.Chipul(p, chip, -14f, 600f, true);
            bool raft = lucruri.Count > 4;
            float x = raft ? 700f : 650f, y = raft ? 58f : 118f;
            string unu = Acasa ? "Ce rămâne aici merge în cufăr." : "Ce rămâne aici nu se mai poate lua.", doi = "Din rucsac poți trage pe scândură ce vrei să lași.";
            float l = Tava.Lat(m_T.Rand(p, "De luat", m_T.titlu, 46f, Tava.Aur, x, y));
            if (raft) m_T.Rand(p, $"{unu} {doi}", m_T.fi, 24f, Tava.Crem, x + 2f, 106f, 0f, 1180f);
            else
            {
                m_T.Rand(p, unu, m_T.fi, 24f, Tava.Crem, x + 2f, 170f);
                m_T.Rand(p, doi, m_T.fi, 24f, Tava.Crem, x + 2f, 208f);
            }
            // (each may have room by itself, and all of them together still not)
            int locuri = lucruri.Sum(z => (Rucsacul.Cate(z.id) + z.cate + Rucsacul.PeLoc - 1) / Rucsacul.PeLoc - (Rucsacul.Cate(z.id) + Rucsacul.PeLoc - 1) / Rucsacul.PeLoc);
            m_T.Buton(p, locuri <= Rucsacul.Locuri - Rucsacul.Folosite ? "Ia tot" : "Ia tot ce încape", raft ? x + l + 30f : 650f, raft ? 34f : 248f, 236f, 48f, 23f,
                      lucruri.Any(z => Rucsacul.Incape(z.id, 1) > 0) ? IaTot : (Action)null);
            if (lucruri.Count == 0) m_T.Rand(p, "Nu mai așteaptă nimic.", m_T.fi, 26f, Tava.CremStins, 1240f, 520f, 0.5f);
            PeScandura(lucruri, 0f, 384f, 29f, 38f, 306f, 770f, 246f, 236f, (z, ce, xm, ym, mic) =>
            {
                int n = Rucsacul.Incape(ce.id, ce.cate);
                var (text, c) = m_Lasate.Contains(ce.id) ? (Multe(ce.id, ce.cate) ? "rămân aici" : "rămâne aici", Tava.CremStins)
                              : n == 0 ? (Multe(ce.id, ce.cate) ? "n-au loc" : "n-are loc", Tava.Rosu)
                              : n < ce.cate ? (n == 1 ? "încape una" : $"încap {n}", Tava.Aur)
                              : (Multe(ce.id, ce.cate) ? "au loc" : "are loc", Tava.Verde);
                m_T.Rand(z, (ce.cate > 1 ? $"×{ce.cate} · " : "") + text, m_T.fb, mic ? 21f : 23f, c, xm, ym, 0.5f);
            });
        }

        void IaTot()
        {
            Rucsacul.IaCeIncape();
            Nimic();
            m_Refa();
        }

        // ---------------------------------------------------------------- what is said at the left

        void DeLuat(Detalii d, Rucsacul.Lucru l)
        {
            int n = Rucsacul.Incape(l.id, l.cate), are = Rucsacul.Cate(l.id), rest = (Rucsacul.PeLoc - are % Rucsacul.PeLoc) % Rucsacul.PeLoc;
            string p = Multe(l.id, l.cate) ? "le" : Pronume(l.nume);
            d.rau = n == 0;
            if (n == 0) d.urmare = $"Rucsacul e plin: scoate ceva din el, ca {(Multe(l.id, l.cate) ? "să le" : "să-i")} faci loc.";
            else if (n < l.cate) d.urmare = $"{(n == 1 ? "Încape doar una" : $"Încap doar {n}")} din {l.cate}.";
            else d.urmare = are > 0 && rest >= l.cate ? $"Ai {are}; mai {(rest == 1 ? "încape una" : $"încap {rest}")} pe același\u00a0loc." : $"{(Multe(l.id, l.cate) ? "Au" : "Are")} loc în\u00a0rucsac.";
            d.fapta = $"Ia-{p}";
            d.laFapta = n > 0 ? () =>
            {
                m_Lasate.Remove(l.id);
                Muta(l, true);
            } : (Action)null;
            d.aDoua = $"Lasă-{p}";
            d.laADoua = m_Lasate.Contains(l.id) ? (Action)null : () =>
            {
                m_Lasate.Add(l.id);
                Nimic();
                m_Refa();
            };
        }

        void DeLasat(Detalii d, Rucsacul.Lucru l)
        {
            m_Cate = Mathf.Clamp(m_Cate, 1, l.cate);
            d.pas = l.cate;
            d.urmare = l.id == "ratii" ? RatiiRamase(Rucsacul.Cate("ratii") - m_Cate) : "Scoase din rucsac, le mai poți lua cât ești aici.";
            d.fapta = "Lasă aici";
            d.laFapta = () => Muta(Bucati(l, m_Cate), false);
        }

        /// <summary>The player leaves: true when it can close now. Otherwise it asks once about what is still there and nobody
        /// said to leave.</summary>
        public bool PotPleca(Action apoi)
        {
            if (Rucsacul.DeLuat.All(x => m_Lasate.Contains(x.id))) return true;
            var ramas = Rucsacul.DeLuat;
            bool una = ramas.Count == 1 && !Multe(ramas[0].id, ramas[0].cate);
            Intreaba(una ? "Rămâne aici" : "Rămân aici", Rucsacul.Icon(ramas[0].id), $"{Rucsacul.TextDeLuat()}.", $"Nu se mai {(una ? "poate" : "pot")} lua.", "Lasă aici", apoi, "Înapoi");
            return false;
        }
    }
}
