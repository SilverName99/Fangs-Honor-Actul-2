using System.Collections.Generic;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The rules of the orcs that came after the first four (asked for by the author, 24 December 2026; proposed by Claude):
    /// the shield bearer, the hunter. As the others': without dice, by the name on the sheet, written on their cards (regula=
    /// in Surse/luptatori.txt).
    /// </summary>
    public static partial class RegulaInamic
    {
        const string k_Scutasul = "Scutașul", k_Vanatorul = "Vânătorul", k_Stegarul = "Stegarul";

        static int Coloana(InLupta l) => AsezareLupta.Loc(l.loc).coloana;

        // the shield bearer: once an orc beside him or behind him has lost half of his health, he puts his shield before the one
        // with the least left (Pavăza: till his own next turn he takes the blows meant for him); with nobody like that, he
        // strikes with it the first one before him, who loses his turn
        static Fapta Scutasul(InLupta l, AsezareLupta s)
        {
            var pavaza = Abilitatea(l, a => a.efect == Efect.Aparat);
            var ranit = Cel(LaIndemana(l, pavaza, s).FindAll(o => o.viata * 2 <= o.viataMax && Coloana(o) >= Coloana(l)), o => o.viata);
            if (ranit != null) return Foloseste(l, pavaza, new List<InLupta> { ranit }, "își pune scutul în față");
            var izbitura = Abilitatea(l, a => a.Loveste);
            return Loveste(l, izbitura, Primul(l, LaIndemana(l, izbitura, s)), s);
        }

        // the hunter: his long spear goes through two, the first one on a line and the one behind him: on the line where there are
        // two of ours, his own when they are alike. While no orc stands before him, every other turn he plants it and waits
        // (La pândă: till his next turn, whoever strikes him from close by gets it back); never the first time, nor twice in a row
        static Fapta Vanatorul(InLupta l, AsezareLupta s)
        {
            var panda = Abilitatea(l, a => a.efect == Efect.Riposta);
            if (!l.aPandit && Coloana(l) == ReguliLupta.PrimaColoana(s.inamiciPusi) && ReguliLupta.PoateFolosi(l, panda, s))
                return Foloseste(l, panda, new List<InLupta> { l }, "stă la pândă");
            bool douaJos = ReguliLupta.PeLinia(s.aliatiPusi, 0).Count > 1, douaSus = ReguliLupta.PeLinia(s.aliatiPusi, 1).Count > 1;
            int linie = douaJos == douaSus ? AsezareLupta.Loc(l.loc).linie : douaJos ? 0 : 1;
            var sulita = Abilitatea(l, a => a.Loveste);
            return Loveste(l, sulita, Cel(LaIndemana(l, sulita, s), t => (AsezareLupta.Loc(t.loc).linie == linie ? 0 : AsezareLupta.Locuri) + t.loc), s);
        }

        /// <summary>The one a foe keeps behind his shield now (Pavăza), or null. A stun and a blinding make him let go
        /// (<see cref="LuptaPeRunde"/>).</summary>
        public static InLupta Pazit(InLupta l, AsezareLupta s) =>
            l == null || l.aliat || s == null ? null : s.inamiciPusi.Find(o => o != l && o.Viu && o.CinePrimeste() == l);
    }
}
