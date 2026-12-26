using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// What Aldaria's beasts bring into the fight's interface (chosen by the author, 24 December 2026; proposed by Claude): one
    /// who stands for a while in another drawing, taller than his own (the Pietros on his hind legs, Zdrobitorul with his hammer
    /// up), has what floats over his head over that drawing, and can be pointed at on all of it; on a beast's card, what comes
    /// next; in the panel, what a deed of theirs that strikes nobody means for us; before the click, what becomes of a blow at
    /// one lost in the fog. What they do: <see cref="RegulaInamic"/> (Fiarele.cs).
    /// </summary>
    public partial class InterfataLupta
    {
        /// <summary>Over his head, for what floats there: over the drawing he stands in now.</summary>
        static Vector3 Crestetul(InLupta l, Bara b) => l.transform.position + b.sus + new Vector3(0f, l.Semne != null ? l.Semne.MaiInalt : 0f, 0f);

        /// <summary>The one under the mouse may have changed with no strike in between (a strike takes the mouse off him, and he is
        /// looked at anew after it): his card says how he is now, and the glow goes round the drawing he stands in now.</summary>
        public void SubMouseDinNou()
        {
            var l = m_SubMouse;
            if (!m_Gata || l == null || m_Clipire) return;
            MouseLa(null);
            if (l.Viu) MouseLa(l);
        }

        /// <summary>The one whose other drawing is under a point of the fight, over his own box (asked only when nobody's box is
        /// there, so it never hides one from the mouse).</summary>
        InLupta InPozaLa(Vector2 p)
        {
            foreach (var l in Toti())
            {
                if (!l.Viu || !l.gameObject.activeInHierarchy || l.Semne == null || !l.Semne.InAltaPoza) continue;
                var b = l.Margini(true);
                if (p.x > b.min.x + b.size.x * 0.12f && p.x < b.max.x - b.size.x * 0.12f && p.y > b.min.y && p.y < b.max.y - b.size.y * 0.05f) return l;
            }
            return null;
        }

        /// <summary>The last row of a beast's card: what he would do if his turn came now, and to whom. His rule says it, but by
        /// what he did last and by who stands where. Null: not a beast, or he will lose that turn, or he has a heavy blow ready
        /// (which has its own row).</summary>
        string Urmeaza(InLupta l)
        {
            if (!RegulaInamic.EFiara(l) || l.Pregatita != null || l.Are(Efect.Ametire) || l.Are(Efect.Orbit)) return null;
            var f = RegulaInamic.Alege(l, asezare);
            string ce = f.fel != Fapta.Fel.Foloseste ? f.spune.Substring(l.NumeInFraza.Length + 1)
                      : f.cu.nume + (f.cu.PeInamici ? ", spre " + string.Join(" și ", f.tinte.ConvertAll(t => t.Nume)) : "");
            return $"<color={k_Rosu}>{Ui.Legat($"Urmează: {ce}")}</color>";
        }

        /// <summary>A beast's deed that strikes nobody, in the panel: its numbers and what it means for us (null: not one of these).</summary>
        static (string cifre, string nota)? FaptaFiarei(Atac at)
        {
            if (at.cu.RefaceArmura && at.ce.Count > 0) return (CatDa(at.ce[0], at.cu), "Acum nu lovește. Otrava trece prin scoarță.");
            if (at.cu.efect == Efect.Ceata) return ("Următoarea lovitură trece prin gol", $"Din ceață mușcă apoi cu {at.cu.efectTarie}% mai tare. Lumina îl găsește.");
            return null;
        }

        /// <summary>The parchment's row for one lost in the fog: a blow is wasted, but he is seen again after it; a light finds him,
        /// hit or miss. Null: he is not in it, or the ability leaves him there (a sign, a roar).</summary>
        static string DespreCeata(Prognoza p, Abilitate a) =>
            p.prinGol ? "<b>Ceață</b>: lovitura trece prin gol, apoi îl vezi iar"
            : a.DeLumina && p.tinta.Are(Efect.Ceata) ? "Lumina îl scoate din ceață, chiar dacă ratează" : null;
    }
}
