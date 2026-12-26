using System;
using System.Collections.Generic;

namespace FangsHonor.Lupta
{
    /// <summary>What a foe does at his turn: chosen by <see cref="RegulaInamic.Alege"/>, done by <see cref="LuptaPeRunde"/>.</summary>
    public class Fapta
    {
        public enum Fel
        {
            /// <summary>He uses <see cref="cu"/> on <see cref="tinte"/>.</summary>
            Foloseste,
            /// <summary>He reaches nobody: he waits.</summary>
            Asteapta,
            /// <summary>He runs from the fight.</summary>
            Fuge,
            /// <summary>He makes ready a heavy blow (<see cref="cu"/>), which comes at his next turn; <see cref="tinte"/>:
            /// whom it would strike now.</summary>
            Pregateste,
            /// <summary>The blow he had ready finds nobody where it was aimed.</summary>
            InGol,
            /// <summary>He catches his breath: he does nothing.</summary>
            Rasufla,
        }

        public Fel fel;
        public Abilitate cu;
        /// <summary>All it strikes, the one he goes for first.</summary>
        public List<InLupta> tinte;
        /// <summary>That, in a short sentence, for the panel ("Mistrețul atacă").</summary>
        public string spune;
        /// <summary>For one made ready: the line it is aimed at (<see cref="Stare.linie"/>).</summary>
        public int linie = -1;
        /// <summary>It is the blow he had ready, and it falls now.</summary>
        public bool pregatita;
    }

    /// <summary>
    /// How the foes choose: each kind has one rule, without dice, written on his card (<see cref="FisaLuptator.regula"/>), so
    /// the player can read it and turn it to his use (proposed by Claude; two abilities for each orc: asked by the author).
    /// By the name on his sheet, which his looks share. <see cref="Alege"/> writes nothing down: what he remembers from a turn
    /// to the next is written after it (<see cref="Dupa"/>). Of those alike, the first one in the group's order.
    /// </summary>
    public static partial class RegulaInamic   // (the orcs that came later: RegulaInamic.Orci.cs; Aldaria's beasts: Fiarele.cs)
    {
        const string k_Lupul = "Lup cenușiu", k_Mistretul = "Mistreț", k_Orcul = "Orc", k_Zdrobitorul = "Zdrobitorul",
                     k_Aruncatorul = "Aruncătorul", k_Tobosarul = "Toboșarul";

        static bool E(InLupta l, string nume) => l != null && l.fisa != null && l.fisa.nume == nume;

        /// <summary>What he does now.</summary>
        public static Fapta Alege(InLupta l, AsezareLupta s) => (l.fisa != null ? l.fisa.nume : "") switch
        {
            k_Lupul => Lupul(l, s),
            k_Mistretul => Mistretul(l, s),
            k_Scorburarul => Scorburarul(l, s),
            k_Salamazdra => Salamazdra(l, s),
            k_Pietrosul => Pietrosul(l, s),
            k_LupulDeCeata => LupulDeCeata(l, s),
            k_Orcul => Orcul(l, s),
            k_Zdrobitorul => Zdrobitorul(l, s),
            k_Aruncatorul => Aruncatorul(l, s),
            k_Tobosarul => Tobosarul(l, s),
            k_Scutasul => Scutasul(l, s),
            k_Vanatorul => Vanatorul(l, s),
            k_Stegarul => Orcul(l, s),   // he strikes as an orc does; his flag, whose state has no term, comes with a later step (T)
            _ => LaIntamplare(l, s),
        };

        /// <summary>He enters the fight (from the start, or with a wave: AsezareLupta puts him on the field).</summary>
        public static void Incepe(InLupta l, AsezareLupta s)
        {
            if (Ocheste(l)) l.ochit = CelMaiSlab(s, null);
            if (E(l, k_LupulDeCeata)) VineDinCeata(l);
            l.prinArmura = E(l, k_Lupul);   // the pack's first tearing bite that lands (LuptaPeRunde.Executa takes it from all)
            l.aPandit = E(l, k_Vanatorul);   // his first deed is the spear
        }

        /// <summary>He has done it: what he remembers from it.</summary>
        public static void Dupa(InLupta l, Fapta f, AsezareLupta s)
        {
            l.dupaPregatita = f.pregatita;
            if (f.cu == null) return;
            l.dinainte = f.cu;
            if (f.cu.peSine) l.cateOri++;
            if (E(l, k_Orcul) && f.cu.peSine) l.racnit = true;
            if (E(l, k_Vanatorul)) l.aPandit = f.cu.peSine;
            if (Ocheste(l))
            {
                l.zimtatUltima = f.cu.efect == Efect.Sangerare;
                l.ochit = CelMaiSlab(s, f.tinte[0]);
            }
        }

        // ---------------------------------------------------------------- the kinds

        // the pack smells blood: all of them bite the one who bleeds, of those within reach; with nobody bleeding, each tears
        // the weakest one in front. The last one left, under half of his health, runs
        static Fapta Lupul(InLupta l, AsezareLupta s)
        {
            if (l.viata * 2 < l.viataMax && !s.inamiciPusi.Exists(o => o != l && o.Viu))
                return new Fapta { fel = Fapta.Fel.Fuge, spune = $"{l.NumeInFraza} fuge" };
            var musca = Abilitatea(l, a => a.Loveste && a.efect != Efect.Sangerare);
            var sfasie = Abilitatea(l, a => a.Loveste && a.efect == Efect.Sangerare);
            var aproape = LaIndemana(l, musca, s);
            var sange = aproape.FindAll(t => t.Are(Efect.Sangerare));
            if (sange.Count > 0) return Loveste(l, musca, Cel(sange, t => t.viata), s);
            var fata = LaIndemana(l, sfasie, s);
            return fata.Count > 0 ? Loveste(l, sfasie, Cel(fata, t => t.viata), s) : Loveste(l, musca, Cel(aproape, t => t.viata), s);
        }

        // the boar paws the ground a round, showing the line most of ours stand on, then charges along it, whoever is there by
        // then, then pants a round
        static Fapta Mistretul(InLupta l, AsezareLupta s)
        {
            if (l.Pregatita != null) return Cade(l, s, "năvălește");
            if (l.dupaPregatita) return new Fapta { fel = Fapta.Fel.Rasufla, spune = $"{l.NumeInFraza} gâfâie" };
            var navala = Abilitatea(l, a => a.Loveste && a.peLinie);
            if (navala == null) return DinFata(l, s);
            int linie = LiniaPlina(s);
            return Pregateste(l, navala, linie, ReguliLupta.PeLinia(s.aliatiPusi, linie), "scurmă pământul");
        }

        // the orc bears a grudge: he goes for the one who wounded him last; for the first one before him till somebody does.
        // Once a fight, with half of his health gone, he roars instead of striking (not while a drum already eggs him on)
        static Fapta Orcul(InLupta l, AsezareLupta s)
        {
            var racnet = Abilitatea(l, a => a.peSine && a.efect == Efect.Atac);
            if (!l.racnit && l.viata * 2 <= l.viataMax && !l.Are(Efect.Atac) && ReguliLupta.PoateFolosi(l, racnet, s))
                return Foloseste(l, racnet, new List<InLupta> { l }, "răcnește");
            var topor = Lovitura(l);
            return Loveste(l, topor, Ranchiuna(l, s) ?? Primul(l, LaIndemana(l, topor, s)), s);
        }

        // Zdrobitorul: three turns, over and over: he raises his hammer and keeps it up a whole round, he brings it down on the
        // first one of each line, he strikes one with it
        static Fapta Zdrobitorul(InLupta l, AsezareLupta s)
        {
            if (l.Pregatita != null) return Cade(l, s, "coboară ciocanul");
            var zdrobirea = Abilitatea(l, a => a.Loveste && a.primii);
            return zdrobirea == null || l.dupaPregatita ? DinFata(l, s)
                 : Pregateste(l, zdrobirea, -1, ReguliLupta.Primii(s.aliatiPusi), "ridică ciocanul");
        }

        // the thrower aims a round ahead (Tintit), at another one than the last time
        static Fapta Aruncatorul(InLupta l, AsezareLupta s)
        {
            var t = Tintit(l, s);
            var topor = ToporulLui(l, t);
            return Loveste(l, topor, LaIndemana(l, topor, s).Contains(t) ? t : null, s);
        }

        // the drummer (in no fight on the road yet) eggs on another orc at each turn, the one who strikes hardest first; with
        // nobody left to egg on, his stick
        static Fapta Tobosarul(InLupta l, AsezareLupta s)
        {
            var toba = Abilitatea(l, a => a.peAliati && a.efect == Efect.Atac);
            var orci = LaIndemana(l, toba, s).FindAll(o => o != l && !o.Are(Efect.Atac));
            return orci.Count > 0 ? Foloseste(l, toba, new List<InLupta> { Cel(orci, o => -o.DauneMax) }, "bate toba") : DinFata(l, s);
        }

        // one with no rule yet: his first ability most of the time, his second now and then, at anybody within its reach
        static Fapta LaIntamplare(InLupta l, AsezareLupta s)
        {
            var bune = l.active.FindAll(x => ReguliLupta.PoateFolosi(l, x, s));
            if (bune.Count == 0) return Loveste(l, null, null, s);
            var a = bune.Count > 1 && UnityEngine.Random.value < 0.35f ? bune[1] : bune[0];
            var tinte = ReguliLupta.Tinte(l, a, s);
            return Loveste(l, a, tinte[UnityEngine.Random.Range(0, tinte.Count)], s);
        }

        // ---------------------------------------------------------------- what is seen before his turn

        /// <summary>The one an orc bears a grudge against: who wounded him last, if he still stands within his reach (else null).</summary>
        public static InLupta Ranchiuna(InLupta l, AsezareLupta s) =>
            E(l, k_Orcul) && l.ranitDe != null && LaIndemana(l, Lovitura(l), s).Contains(l.ranitDe) ? l.ranitDe : null;

        /// <summary>Whether he aims a round ahead.</summary>
        public static bool Ocheste(InLupta l) => E(l, k_Aruncatorul);

        /// <summary>The one the thrower aims at: chosen after his last throw; with that one fallen, the weakest now.</summary>
        public static InLupta Tintit(InLupta l, AsezareLupta s) => l.ochit != null && l.ochit.Viu ? l.ochit : CelMaiSlab(s, null);

        /// <summary>The axe he would throw at him now: the jagged one, at whom has no armour, but never twice in a row.</summary>
        public static Abilitate ToporulLui(InLupta l, InLupta t)
        {
            var zimtat = Abilitatea(l, a => a.Loveste && a.efect == Efect.Sangerare);
            return zimtat != null && t != null && t.Armura == 0 && !l.zimtatUltima ? zimtat : Lovitura(l);
        }

        // ---------------------------------------------------------------- the pieces

        static Abilitate Abilitatea(InLupta l, Predicate<Abilitate> care) => l.active.Find(a => a != null && care(a));

        /// <summary>His plain blow: the first one that strikes and leaves nothing.</summary>
        static Abilitate Lovitura(InLupta l) => Abilitatea(l, a => a.Loveste && a.efect == Efect.Niciunul);

        /// <summary>Whom he reaches with it from where he stands (none, if he cannot use it from there).</summary>
        static List<InLupta> LaIndemana(InLupta l, Abilitate a, AsezareLupta s) =>
            ReguliLupta.PoateFolosi(l, a, s) ? ReguliLupta.Tinte(l, a, s) : new List<InLupta>();

        static Fapta Foloseste(InLupta l, Abilitate a, List<InLupta> tinte, string ce) =>
            new Fapta { fel = Fapta.Fel.Foloseste, cu = a, tinte = tinte, spune = $"{l.NumeInFraza} {ce}" };

        /// <summary>A blow at <paramref name="t"/>; with nobody to give it to, he waits.</summary>
        static Fapta Loveste(InLupta l, Abilitate a, InLupta t, AsezareLupta s) => a != null && t != null
            ? Foloseste(l, a, ReguliLupta.Loviti(l, a, t, s), "atacă")
            : new Fapta { fel = Fapta.Fel.Asteapta, spune = $"{l.NumeInFraza} nu ajunge la nimeni: așteaptă" };

        /// <summary>His plain blow, at the first one before him.</summary>
        static Fapta DinFata(InLupta l, AsezareLupta s)
        {
            var a = Lovitura(l);
            return Loveste(l, a, Primul(l, LaIndemana(l, a, s)), s);
        }

        /// <summary>He makes ready a heavy blow: it comes at his next turn.</summary>
        static Fapta Pregateste(InLupta l, Abilitate a, int linie, List<InLupta> tinte, string ce) =>
            new Fapta { fel = Fapta.Fel.Pregateste, cu = a, linie = linie, tinte = tinte, spune = $"{l.NumeInFraza} {ce}" };

        /// <summary>The blow he had ready falls, on those it finds there now.</summary>
        static Fapta Cade(InLupta l, AsezareLupta s, string ce)
        {
            var tinte = ReguliLupta.Amenintati(l, s);
            var f = tinte.Count > 0 ? Foloseste(l, l.Pregatita.cu, tinte, ce)
                                    : new Fapta { fel = Fapta.Fel.InGol, spune = $"{l.NumeInFraza} {ce} în gol" };
            f.pregatita = true;
            return f;
        }

        /// <summary>The line most of ours stand on; with as many on each, the line of the first one standing in the group's
        /// order.</summary>
        static int LiniaPlina(AsezareLupta s)
        {
            int jos = ReguliLupta.PeLinia(s.aliatiPusi, 0).Count, sus = ReguliLupta.PeLinia(s.aliatiPusi, 1).Count;
            var primul = s.aliatiPusi.Find(t => t.Viu);
            return jos != sus ? (jos > sus ? 0 : 1) : primul != null ? AsezareLupta.Loc(primul.loc).linie : 0;
        }

        /// <summary>The one with the least of something; of those alike, the first (null: nobody).</summary>
        static InLupta Cel(List<InLupta> dintre, Func<InLupta, int> cat)
        {
            InLupta r = null;
            foreach (var t in dintre) if (r == null || cat(t) < cat(r)) r = t;
            return r;
        }

        /// <summary>The first one before him: on his own line, or on the other when nobody is within reach on it.</summary>
        static InLupta Primul(InLupta l, List<InLupta> dintre)
        {
            int linie = AsezareLupta.Loc(l.loc).linie;
            return Cel(dintre, t => (AsezareLupta.Loc(t.loc).linie == linie ? 0 : AsezareLupta.Locuri) + t.loc);
        }

        /// <summary>The weakest of ours standing (health and armour), other than <paramref name="altul"/>, unless he is the only one left.</summary>
        static InLupta CelMaiSlab(AsezareLupta s, InLupta altul)
        {
            var vii = s.aliatiPusi.FindAll(t => t.Viu);
            if (vii.Count > 1) vii.Remove(altul);
            return Cel(vii, t => t.viata + t.armura);
        }
    }
}
