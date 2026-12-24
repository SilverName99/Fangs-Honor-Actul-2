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
        /// <summary>The damage, from-to, without a critical (with it, when the critical is sure), and the critical's chance.</summary>
        public int daunaMin, daunaMax, critic;
        /// <summary>The health really given back, from-to, and the armour.</summary>
        public int vindecaMin, vindecaMax, armuraMin, armuraMax;
        /// <summary>He is fallen and it raises him.</summary>
        public bool ridica;
    }

    /// <summary>
    /// The fight's sums, in one place: the chance to hit, the critical, the damage, the healing. The dice
    /// (<see cref="LuptaPeRunde"/>) and the numbers shown before the click (<see cref="Interfata.InterfataLupta"/>) both
    /// come from here, so what is shown is what is rolled.
    /// </summary>
    public static class Socoteala
    {
        /// <summary>The chance to hit, in percent: his precision now (the weather taken off) and the ability's, less the
        /// target's dodge, more with the hunter's sign on him; never under 5 or over 95. One that never misses: 100.</summary>
        public static int Sansa(InLupta cine, Abilitate a, InLupta t) =>
            a.sigur ? 100 : Mathf.Clamp(cine.PrecizieAcum + a.precizie - t.Eschiva + t.Suma(Efect.Vanat), 5, 95);

        /// <summary>The chance of a critical, in percent; out of the shadows (Pas în umbră) it is sure.</summary>
        public static int Critic(InLupta cine, Abilitate a) =>
            cine.Are(Efect.CriticSigur) ? 100 : Mathf.Clamp(cine.Critic + a.critic, 0, 100);

        /// <summary>The damage of a blow for a roll of <paramref name="zar"/> between his least and his most, before the
        /// target's armour. <paramref name="parte"/>: how much of it is left after bouncing.</summary>
        public static int Dauna(InLupta cine, Abilitate a, InLupta t, int zar, bool critic, float parte = 1f)
        {
            float d = zar * a.daune * parte;
            if (critic) d *= 1.5f;
            if (cine.lovitRundaAsta) d *= a.dacaLovit;
            d *= 1f + cine.AtacInPlus / 100f;   // Strigătul Străjii
            d *= 1f + t.DaunaInPlus / 100f;
            if (t.fisa != null && t.fisa.mortViu) d *= a.contraMortiVii;   // Razele arzătoare burn the undead harder
            return Mathf.Max(1, Mathf.RoundToInt(d));
        }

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
                    p.sansa = Sansa(cine, a, t);
                    p.oprit = t.Are(Efect.ScutLumina);
                    if (a.Loveste)
                    {
                        p.critic = Critic(cine, a);
                        p.daunaMin = Dauna(cine, a, t, cine.DauneMin, p.critic >= 100, Parte(a, i));
                        p.daunaMax = Dauna(cine, a, t, cine.DauneMax, p.critic >= 100, Parte(a, i));
                    }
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
        /// (what takes health, then what takes his turn, then the rest), then what helps him.</summary>
        static readonly Efect[] k_Ordine =
        {
            Efect.Sangerare, Efect.Otrava, Efect.Ametire, Efect.Orbit, Efect.Vanat, Efect.PrinsInSomn, Efect.Marcat, Efect.Ingrozit,
            Efect.ScutLumina, Efect.Aparat, Efect.Zid, Efect.Garda, Efect.Riposta, Efect.Umbra, Efect.CriticSigur, Efect.Atac, Efect.Incurajare,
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
