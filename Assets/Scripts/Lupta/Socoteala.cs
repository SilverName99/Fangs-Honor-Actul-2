using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>What an ability would do to one fighter, as numbers, before it is used.</summary>
    public struct Prognoza
    {
        /// <summary>Who takes it, and whom it was aimed at (another one, when a guard or a wall takes the blow).</summary>
        public InLupta tinta, vizat;
        /// <summary>The chance to hit, in percent; 100 for one that never misses or is on our own.</summary>
        public int sansa;
        /// <summary>His shield of light will stop it whole.</summary>
        public bool oprit;
        /// <summary>It will go through empty air: he is lost in the fog (<see cref="Socoteala.PrinGol"/>).</summary>
        public bool prinGol;
        /// <summary>The damage, from-to, without a critical (with it, when the critical is sure), and the critical's chance.</summary>
        public int daunaMin, daunaMax, critic;
        /// <summary>Whether what the ability leaves catches on him, if it reaches him, or why not; <see cref="poateNu"/>: it
        /// may not, for a small roll (bleeding, where the armour can hold the blow).</summary>
        public Prinderea prinderea;
        public bool poateNu;
        /// <summary>The health really given back, from-to, and the armour.</summary>
        public int vindecaMin, vindecaMax, armuraMin, armuraMax;
        /// <summary>He is fallen and it raises him.</summary>
        public bool ridica;
        /// <summary>It goes past his guard and his armour (<see cref="Socoteala.PrinArmura"/>).</summary>
        public bool prinArmura;

        /// <summary>How much health a damage of <paramref name="dauna"/> would take from him.</summary>
        public int Pierde(int dauna) => prinArmura ? Mathf.Min(tinta.viata, dauna) : tinta.PierdeViata(dauna);
    }

    /// <summary>Why what an ability leaves does not catch on the one it reached.</summary>
    public enum Prinderea
    {
        /// <summary>It catches.</summary>
        Prinde,
        /// <summary>He has just lost a turn (<see cref="Efect.Dezmeticire"/>): no stun and no blinding.</summary>
        Dezmeticit,
        /// <summary>Bleeding, and the blow took no health: his guard and his armour held it.</summary>
        ArmuraATinut,
    }

    /// <summary>
    /// The fight's sums and what the states do to each other, in one place: the chance to hit, the critical, the damage,
    /// the healing, whether a state catches. The dice (<see cref="LuptaPeRunde"/>) and what is shown before the click
    /// (<see cref="Interfata.InterfataLupta"/>) both come from here, so what is shown is what is rolled.
    /// </summary>
    public static class Socoteala
    {
        // PROVIZORIU (proposed by Claude): the measures of the states
        /// <summary>The greatest number of a wound: more of the same kind adds up to here.</summary>
        public const int RanaMax = 6;
        /// <summary>By how much a critical blow's wound is greater.</summary>
        public const int RanaLaCritic = 1;
        /// <summary>How far all that is on a fighter can raise or lower his damage, in percent.</summary>
        public const int PlafonAtac = 50;
        /// <summary>What lasts this many rounds or more has no term, it does not count down: Scutul de lumină, 99 in the data,
        /// stays till it stops a blow (chosen by the author).</summary>
        public const int FaraTermen = 50;
        /// <summary>A heavy wound: how much worse one who fell in a fight aims, from when he is raised in it until the wound is
        /// closed (Sat.TreburiTabara: Elian's Oblojirea, a night in a bed, or two nights).</summary>
        public const int RanaGreaPrecizie = 10;

        /// <summary>That wound, as it weighs on him in a fight; <paramref name="deUnde"/>: where he has it from.</summary>
        public static DePeDrum RanaGrea(string deUnde) => new DePeDrum { fel = FelDrum.RanaGrea, precizie = -RanaGreaPrecizie, deUnde = deUnde };

        /// <summary>Whether it is a wound: one number, that takes health at each of his turns and goes down by one.</summary>
        public static bool Rana(Efect e) => e == Efect.Sangerare || e == Efect.Otrava;

        /// <summary>Whether it takes his turn.</summary>
        public static bool IaTura(Efect e) => e == Efect.Ametire || e == Efect.Orbit;

        /// <summary>Whether it is a sign, spent when it works (a shield that stops one blow, a heavy blow ready), and
        /// not something that lasts a time. Two shapes on the field, chosen by the author: what lasts a time is a square with
        /// its number (<see cref="Cifra"/>), a sign is a round medallion, without one.</summary>
        public static bool Semn(Efect e) => e == Efect.ScutLumina || e == Efect.CriticSigur || e == Efect.Pregatit || e == Efect.Ceata;

        /// <summary>The number on a state's square: what a wound takes at his next turn (it lasts as many turns), else the
        /// rounds left. 0: none (a sign, the shelter of a guard, which ends with the guard's turn, what has no term).</summary>
        public static int Cifra(Stare s) =>
            Rana(s.efect) ? s.tarie : Semn(s.efect) || s.efect == Efect.Aparat || s.runde >= FaraTermen ? 0 : s.runde;

        /// <summary>The one that puts it out and is put out by it: courage and fear. <see cref="Efect.Niciunul"/>: none.</summary>
        public static Efect Opusa(Efect e) =>
            e == Efect.Incurajare ? Efect.Ingrozit : e == Efect.Ingrozit ? Efect.Incurajare : Efect.Niciunul;

        /// <summary>How strong what an ability leaves is; a critical blow leaves a greater wound.</summary>
        public static int Tarie(Abilitate a, bool critic) => a.efectTarie + (critic && Rana(a.efect) ? RanaLaCritic : 0);

        /// <summary>Whether what an ability leaves catches on one it reached, or why not. There is no second roll: what hits
        /// leaves it, but for these. <paramref name="viataPierduta"/>: how much health the blow took.</summary>
        public static Prinderea SePrinde(InLupta t, Abilitate a, int viataPierduta) =>
            IaTura(a.efect) && t.Are(Efect.Dezmeticire) ? Prinderea.Dezmeticit
            : a.efect == Efect.Sangerare && viataPierduta <= 0 ? Prinderea.ArmuraATinut
            : Prinderea.Prinde;

        /// <summary>Whether this blow goes past the guard and the armour, straight into his health: the first tearing bite of
        /// a pack that lands in a fight (proposed by Claude: with a whole armour on, bleeding was hardly ever seen).</summary>
        public static bool PrinArmura(InLupta cine, Abilitate a) => cine.prinArmura && a.Loveste && a.efect == Efect.Sangerare;

        /// <summary>How much health a blow of <paramref name="dauna"/> of his would take from this one now.</summary>
        public static int Pierde(InLupta cine, Abilitate a, InLupta t, int dauna) =>
            PrinArmura(cine, a) ? Mathf.Min(t.viata, dauna) : t.PierdeViata(dauna);

        /// <summary>Whether this blow goes through empty air, whatever its chance: the one it is meant for is lost in the fog
        /// (<see cref="Efect.Ceata"/>), and it is no light.</summary>
        public static bool PrinGol(Abilitate a, InLupta t) => a.Loveste && !a.DeLumina && t.Are(Efect.Ceata);

        /// <summary>The chance to hit, in percent: his precision now (the weather taken off) and the ability's, less the
        /// target's dodge, more with the hunter's sign on him; never under 5 or over 95. One that never misses: 100.</summary>
        public static int Sansa(InLupta cine, Abilitate a, InLupta t) =>
            a.sigur ? 100 : Mathf.Clamp(cine.PrecizieCu(a) - t.Eschiva + t.Suma(Efect.Vanat), 5, 95);

        /// <summary>The chance of a critical, in percent; out of the shadows (Pas în umbră) it is sure, but for what he does by
        /// itself, in nobody's turn (<paramref name="deLaSine"/>): that one waits for a knife of his own.</summary>
        public static int Critic(InLupta cine, Abilitate a, bool deLaSine = false) =>
            cine.Are(Efect.CriticSigur) && !deLaSine ? 100 : Mathf.Clamp(cine.Critic + a.critic, 0, 100);

        /// <summary>The damage of a blow for a roll of <paramref name="zar"/> between his least and his most, before the
        /// target's armour. <paramref name="parte"/>: how much of it is left after bouncing.</summary>
        public static int Dauna(InLupta cine, Abilitate a, InLupta t, int zar, bool critic, float parte = 1f)
        {
            float d = zar * a.daune * parte;
            if (critic) d *= 1.5f;
            d *= 1f + cine.AtacInPlus / 100f;   // Strigătul Străjii
            d *= PeTinta(cine, a, t);
            return Mathf.Max(1, Mathf.RoundToInt(d));
        }

        /// <summary>How many times harder this blow lands on this one: of all that would raise it (what is on him, a blow
        /// back after one taken this round, a blow out of the fog, the rays on the undead) only the largest counts, they do not
        /// multiply.</summary>
        static float PeTinta(InLupta cine, Abilitate a, InLupta t)
        {
            float m = 1f + t.DaunaInPlus / 100f;
            if (cine.lovitRundaAsta) m = Mathf.Max(m, a.dacaLovit);
            m = Mathf.Max(m, 1f + cine.Suma(Efect.Ceata) / 100f);
            if (t.fisa != null && t.fisa.mortViu) m = Mathf.Max(m, a.contraMortiVii);   // Razele arzătoare burn the undead harder
            if (PeNicovala(cine, t)) m = Mathf.Max(m, Nicovala);
            return m;
        }

        /// <summary>By how much harder Bram strikes one who is stunned, once he trusts Vale enough ("Nicovala și ciocanul",
        /// LuptaPeRunde.Grup.cs).</summary>
        public const float Nicovala = 1.5f;
        public static bool PeNicovala(InLupta cine, InLupta t) => cine.InDoi && cine.Nume == "Bram" && t.Are(Efect.Ametire);

        /// <summary>The health really given back for a roll (not over his whole health).</summary>
        public static int Vindecare(InLupta t, int zar) => Mathf.Min(zar, t.viataMax - Mathf.Max(0, t.viata));

        /// <summary>How much of the damage the i-th one struck takes: a bouncing glaive does less at each bounce.</summary>
        public static float Parte(Abilitate a, int i) => a.ricoseuri > 0 ? Mathf.Max(0.2f, 1f - i * a.scadeRicoseu) : 1f;

        /// <summary>Who really takes a blow aimed at these: his guard (Vale's Garda) or the wall before him (Bram's Zidul)
        /// in place of each, everyone once. <paramref name="vizati"/>: for one who takes another's blow, whose it was.</summary>
        public static List<InLupta> Primitori(Abilitate a, List<InLupta> tinte, AsezareLupta s, Dictionary<InLupta, InLupta> vizati = null)
        {
            if (!a.Loveste) return tinte;
            var alt = new List<InLupta>();
            foreach (var t in tinte)
            {
                var p = ReguliLupta.CinePrimeste(t, s);
                if (!alt.Contains(p)) alt.Add(p);
                if (p != t && vizati != null && !vizati.ContainsKey(p)) vizati[p] = t;
            }
            return alt;
        }

        /// <summary>What he gives a blow back with (<see cref="Efect.Riposta"/>): his first ability that strikes, of those he
        /// knows; null: he has none.</summary>
        public static Abilitate CuCeRaspunde(InLupta l) => l.fisa != null ? l.fisa.abilitati.Find(x => x != null && x.Loveste && l.fisa.Stie(x)) : null;

        /// <summary>Who gives this blow back, if it lands as hard as <paramref name="dauna"/>: the one who takes it, waiting for
        /// it (<see cref="Efect.Riposta"/>) and still standing after it, or the one it was meant for, waiting behind his guard
        /// (asked by the author: Vale takes it, Roderick steps out from behind him and strikes). Null: nobody; one from afar is
        /// not answered.</summary>
        public static InLupta CineRaspunde(InLupta cine, Abilitate a, InLupta primitor, InLupta vizat, int dauna)
        {
            if (!a.Loveste || a.deDeparte || !cine.Viu) return null;
            var cel = primitor.Viu && primitor.Are(Efect.Riposta) && Pierde(cine, a, primitor, dauna) < primitor.viata ? primitor
                    : vizat != null && vizat != primitor && vizat.Viu && vizat.Are(Efect.Riposta) ? vizat : null;
            return cel != null && cel.aliat != cine.aliat && CuCeRaspunde(cel) != null ? cel : null;
        }

        /// <summary>What an ability of <paramref name="cine"/> aimed at these would do to each one who takes it.</summary>
        public static List<Prognoza> Prognozele(InLupta cine, Abilitate a, List<InLupta> tinte, AsezareLupta s)
        {
            var r = new List<Prognoza>();
            var vizati = new Dictionary<InLupta, InLupta>();
            var primitori = Primitori(a, tinte, s, vizati);
            for (int i = 0; i < primitori.Count; i++)
            {
                var t = primitori[i];
                var p = new Prognoza { tinta = t, vizat = vizati.TryGetValue(t, out var v) ? v : t, sansa = 100 };
                if (a.PeInamici)
                {
                    p.prinGol = PrinGol(a, t);
                    p.sansa = p.prinGol ? 0 : Sansa(cine, a, t);
                    p.oprit = !p.prinGol && t.Are(Efect.ScutLumina);
                    p.prinArmura = PrinArmura(cine, a);
                    if (a.Loveste)
                    {
                        p.critic = Critic(cine, a);
                        p.daunaMin = Dauna(cine, a, t, cine.DauneMin, p.critic >= 100, Parte(a, i));
                        p.daunaMax = Dauna(cine, a, t, cine.DauneMax, p.critic >= 100, Parte(a, i));
                    }
                    // at the greatest roll (with a critical, if it can be one), and at the least
                    p.prinderea = SePrinde(t, a, a.Loveste ? p.Pierde(Dauna(cine, a, t, cine.DauneMax, p.critic > 0, Parte(a, i))) : 0);
                    p.poateNu = p.prinderea == Prinderea.Prinde && SePrinde(t, a, p.Pierde(p.daunaMin)) != Prinderea.Prinde;
                }
                if (a.Vindeca)
                {
                    p.vindecaMin = Vindecare(t, a.vindecareMin);
                    p.vindecaMax = Vindecare(t, a.vindecareMax);
                    p.ridica = !t.Viu;
                }
                if (a.RefaceArmura)
                {
                    p.armuraMin = t.ArmuraDeRefacut(a.armuraMin);
                    p.armuraMax = t.ArmuraDeRefacut(a.armuraMax);
                }
                r.Add(p);
            }
            return r;
        }

        /// <summary>The order in which what is on a fighter shows, where there is not room for all: what harms him first
        /// (what takes health, what takes his turn or keeps it, then the rest), then what helps him.</summary>
        static readonly Efect[] k_Ordine =
        {
            Efect.Pregatit, Efect.Sangerare, Efect.Otrava, Efect.Ametire, Efect.Orbit, Efect.Dezmeticire, Efect.Vanat, Efect.Marcat, Efect.Ingrozit,
            Efect.ScutLumina, Efect.Ceata, Efect.Aparat, Efect.Zid, Efect.Garda, Efect.Riposta, Efect.Umbra, Efect.CriticSigur, Efect.Atac, Efect.Incurajare,
        };

        /// <summary>A place in that order (lower: shown sooner).</summary>
        public static int Ordinea(Efect e)
        {
            int i = System.Array.IndexOf(k_Ordine, e);
            return i < 0 ? k_Ordine.Length : i;
        }

        /// <summary>What is on him, put in that order into <paramref name="unde"/> (cleared first; those alike keep theirs).</summary>
        public static void InOrdine(List<Stare> stari, List<Stare> unde)
        {
            unde.Clear();
            foreach (var s in stari)
            {
                int k = unde.Count;
                while (k > 0 && Ordinea(unde[k - 1].efect) > Ordinea(s.efect)) k--;
                unde.Insert(k, s);
            }
        }
    }
}
