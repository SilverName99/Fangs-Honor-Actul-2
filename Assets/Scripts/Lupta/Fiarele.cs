using System.Collections.Generic;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The rules of Aldaria's beasts (chosen by the author, 24 December 2026; the rules and their numbers, proposed by Claude:
    /// _teste/revizie/date/fiare.md): the Scorburar, the Sălămâzdra, the Pietros, the fog wolf. As the others': without dice, by
    /// the name on the sheet, written on their cards (regula=, in the rows Surse/Fiare/fiare_aplica.py puts in
    /// Surse/luptatori.txt).
    /// </summary>
    public static partial class RegulaInamic
    {
        const string k_Scorburarul = "Scorburarul", k_Salamazdra = "Sălămâzdra", k_Pietrosul = "Pietrosul", k_LupulDeCeata = "Lup de ceață";
        const int k_CatSeFaceBustean = 2;   // in a fight, at most

        /// <summary>Whether he is one of them: his card also says what comes next (InterfataLupta.Fiare.cs).</summary>
        public static bool EFiara(InLupta l) => E(l, k_Scorburarul) || E(l, k_Salamazdra) || E(l, k_Pietrosul) || E(l, k_LupulDeCeata);

        /// <summary>Whether he would run at his turn, as he is now: the Pietros, once his stone is broken and half of his health is
        /// gone; the last fog wolf standing, under half of his health.</summary>
        public static bool VaFugi(InLupta l, AsezareLupta s) =>
            E(l, k_Pietrosul) && l.armura == 0 && l.viata * 2 <= l.viataMax
            || E(l, k_LupulDeCeata) && l.viata * 2 < l.viataMax && !s.inamiciPusi.Exists(o => o != l && o.Viu);

        static Fapta Fuge(InLupta l) => new Fapta { fel = Fapta.Fel.Fuge, spune = $"{l.NumeInFraza} fuge" };

        // the Scorburar, with a coat of bark: he strikes straight before him. Once his bark is broken he curls up into a stump
        // instead, and it closes again: never twice in a row, twice in a fight at most
        static Fapta Scorburarul(InLupta l, AsezareLupta s)
        {
            var bustean = Abilitatea(l, a => a.peSine && a.RefaceArmura);
            return bustean != null && l.armura == 0 && l.dinainte != bustean && l.cateOri < k_CatSeFaceBustean
                ? Foloseste(l, bustean, new List<InLupta> { l }, "se face buștean: scoarța se închide") : DinFata(l, s);
        }

        // the Sălămâzdra, one after the other: she spits at the one furthest back who has no poison in him yet, the weakest of those
        // as far; then she sweeps with her tail all who stand in front
        static Fapta Salamazdra(InLupta l, AsezareLupta s)
        {
            var scuipat = Abilitatea(l, a => a.Loveste && a.efect == Efect.Otrava);
            var coada = Abilitatea(l, a => a.Loveste && a.toateDeodata);
            var inFata = LaIndemana(l, coada, s);
            if (l.dinainte == scuipat && inFata.Count > 0) return Foloseste(l, coada, inFata, "dă cu coada");
            var pe = LaIndemana(l, scuipat, s);
            var curati = pe.FindAll(t => !t.Are(Efect.Otrava));
            var tinta = Cel(curati.Count > 0 ? curati : pe, t => t.viata + t.armura - 1000 * Coloana(t));
            return tinta != null ? Foloseste(l, scuipat, new List<InLupta> { tinta }, "scuipă") : Loveste(l, scuipat, null, s);
        }

        // the Pietros: he stands on his hind legs a whole round, he comes down with all his weight on all who are in front and in
        // the middle, he butts the one who wounded him last; over and over, till his stone is broken and he runs
        static Fapta Pietrosul(InLupta l, AsezareLupta s)
        {
            if (VaFugi(l, s)) return Fuge(l);
            if (l.Pregatita != null) return Cade(l, s, "bate pământul");
            var bate = Abilitatea(l, a => a.Loveste && a.toateDeodata);
            if (bate != null && !l.dupaPregatita) return Pregateste(l, bate, -1, LaIndemana(l, bate, s), "se ridică pe picioarele din spate");
            var izbitura = Lovitura(l);
            return l.ranitDe != null && LaIndemana(l, izbitura, s).Contains(l.ranitDe) ? Loveste(l, izbitura, l.ranitDe, s) : DinFata(l, s);
        }

        // the fog wolves enter the fight lost in the fog. They bite the one who stands alone on his column, of those within reach,
        // else the weakest; one who was struck since his last turn goes back into the fog instead, never twice in a row; the last
        // one runs
        static Fapta LupulDeCeata(InLupta l, AsezareLupta s)
        {
            if (VaFugi(l, s)) return Fuge(l);
            var ceata = InCeata(l);
            if (ceata != null && l.ranit && !l.Are(Efect.Ceata) && l.dinainte != ceata)
                return Foloseste(l, ceata, new List<InLupta> { l }, "se pierde în ceață");
            var musca = Lovitura(l);
            var pe = LaIndemana(l, musca, s);
            var singuri = pe.FindAll(t => !s.aliatiPusi.Exists(o => o != t && o.Viu && Coloana(o) == Coloana(t)));
            return Loveste(l, musca, Cel(singuri.Count > 0 ? singuri : pe, t => t.viata + t.armura), s);
        }

        static Abilitate InCeata(InLupta l) => Abilitatea(l, a => a.peSine && a.efect == Efect.Ceata);

        // out of the fog they come
        static void VineDinCeata(InLupta l)
        {
            var ceata = InCeata(l);
            if (ceata != null) l.PuneStare(Efect.Ceata, ceata.efectRunde, ceata.efectTarie, l, ceata);
        }
    }
}
