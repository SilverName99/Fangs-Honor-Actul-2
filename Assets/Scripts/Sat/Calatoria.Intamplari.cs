using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    // When an event of the road may come, what is seen of it from afar, and what its answers do beside the hours, the rations
    // and the coins: tiredness, one man's wound, the weather turning, what the beaten ones had with them (step C2; proposed by
    // Claude, PROVISIONAL). The rows: Surse/Drum/evenimente.txt.
    public static partial class Calatoria
    {
        /// <summary>A sure event may be the day's second, after so many hours of walking since the first.</summary>
        const float k_OreIntreDoua = 5f;

        // in place of the hours of the day's last event, once it has had two
        const float k_Destule = 1e6f;

        /// <summary>The weather's own event leaves them time to set out in the morning (hours of walking).</summary>
        const float k_OreAlVremii = 0.5f;

        const string k_SemnFiara = "fiara_azi";

        // Dusk has fallen, and the group still walks to the named stop just ahead (Trage): nothing new comes then, as on the march
        // in the dark (an answer may cost three hours, and the camp would be made at midnight). What was to come waits for the day.
        static bool DupaAsfintit => Plan != null && TimpSat.Momentul != null && Mathf.Repeat(TimpSat.Momentul.OraTotala, 24f) > Plan.seara + 0.05f;

        [Salvat] static float s_MersUltimului;   // how much of the way was walked when the day's event came

        [Uitat("between an answer and the fight it starts")] static string s_PradaCeruta;   // prada=

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaIntamplarile()
        {
            s_MersUltimului = -100f;
            s_PradaCeruta = null;
        }

        // It may come: never met yet, and all that its row asks for holds. vreme = the weather now; null = another day is looked
        // at, whose weather nobody knows yet: what hangs on it is not foreseen. (Its land is asked for apart: PeTeren.)
        static bool PoateVeni(Eveniment e, int? vreme)
        {
            if (Povestea.Are(SemnVazut(e.id))) return false;
            // never two beasts on one day (today's must not hide tomorrow's), nor one on a day Kaia found no tracks for
            if (vreme != null && CuFiare(e) && (Povestea.AreAzi(k_SemnFiara) || s_FaraFiare.Contains(Povestea.Azi))) return false;
            var c = e.Cand;
            if (c.TryGetValue("vreme", out var v) && (vreme == null || !v.Split(',').Any(x => x.Trim() == vreme.ToString()))) return false;
            if (c.TryGetValue("ratii", out var r) && Grupul.Ratii < Numar(r)) return false;
            if (c.TryGetValue("mers", out var m) && Mers < Numar(m)) return false;
            if (c.TryGetValue("drum", out var d) && Plan.fel != d) return false;
            return Povestea.Indeplinite(e.cand);   // the story's keys: grup=, semn=, fara=
        }

        /// <summary>A fight by day was won (Povestea.AreAzi: the group speaks of it that day).</summary>
        public const string SemnVictorieAzi = "lupta_castigata";

        /// <summary>Within so many hours of walking the group comes to something that must not wait: a place it has not seen yet, what
        /// was seen ahead for today; or it is about to get there.</summary>
        public static bool AjungeLaCeva(float ore) => Plan != null
            && (Plan.oreMers - Mers < 1f
                || Plan.noduri.Any(n => n.ore > 0.01f && n.ore > Mers - 1f && n.ore < Mers + ore && LocNevazut(n.nod) != null)
                || s_Vazute.ContainsKey(Povestea.Azi) && UndeVine(Povestea.Azi) < Mers + ore);

        // the weather's own event (sigur=1): the first of the file that fits this weather and this land
        static Eveniment AlVremii(int vreme, int ziua) =>
            Mers < 1.5f || Mers - MersLaInceputulZilei(ziua) < k_OreAlVremii ? null
                : Evenimente.Find(e => e.Cand.ContainsKey("sigur") && PeTeren(e, Teren) && PoateVeni(e, vreme) && !EVazut(e.id));

        /// <summary>What is seen of an event from afar, as in „mâine, pe drum: urme de cizme grele pe potecă” (its vazut=, else
        /// its title in small letters); "-" = nothing can be seen of it.</summary>
        public static string CeSeVede(Eveniment e) => e.Cand.TryGetValue("vazut", out var v) && v != "" ? v : e.titlu.ToLowerInvariant();

        // ---------------------------------------------------------------- what the answers do

        // the one of the group with this name (null = he is not with us)
        static Grupul.Membru Omul(string nume) => Grupul.Membri.FirstOrDefault(m => m.fisa != null && m.fisa.nume == nume);

        // "Finn,Bram" or "Finn:-2,Bram:-1": who, and how much
        static List<(string nume, int cat)> Oamenii(string s) =>
            s.Split(',').Select(x => x.Split(':')).Select(p => (p[0].Trim(), p.Length > 1 ? Mathf.RoundToInt(Numar(p[1].Trim())) : 0)).ToList();

        // tired until he rests: a night's sleep, the tea in the morning
        static void Oboseste(Grupul.Membru m) => m.Oboseste(Grupul.Oboseala.Drum);

        // one of the effects that only the road has; false = it is none of these (Aplica knows the others)
        static bool AplicaPeDrum(string ce, string cat, List<(string text, bool bine)> linii)
        {
            switch (ce)
            {
                case "obosit":
                    foreach (var (nume, _) in Oamenii(cat))
                    {
                        if (!(Omul(nume) is Grupul.Membru m)) continue;
                        Oboseste(m);
                        linii.Add(($"{TreburiTabara.Scurt(nume)} e obosit până se odihnește (−{TreburiTabara.ObositPrecizie} precizie)", false));
                    }
                    return true;
                // one man's health, never under 1, as the whole group's
                case "viata_lui":
                    foreach (var (nume, n) in Oamenii(cat))
                    {
                        if (!(Omul(nume) is Grupul.Membru m) || !m.Viu || n == 0) continue;
                        m.viata = Mathf.Clamp(m.viata + n, 1, m.ViataMax);
                        linii.Add(($"{TreburiTabara.Scurt(nume)}: {(n > 0 ? "+" : "−")}{Mathf.Abs(n)} viață", n > 0));
                    }
                    return true;
                // it turns while they wait
                case "vreme":
                {
                    var mz = TimpSat.Momentul;
                    int v = Mathf.RoundToInt(Numar(cat)), era = VremeaDrumului.Acum;
                    if (mz == null || v < 0 || v >= mz.vremi.Count || v == era) return true;
                    mz.SchimbaVremea(v);
                    if (v == VremeaDrumului.Senin) linii.Add((era == VremeaDrumului.Ceata ? "Ceața s-a ridicat" : "Ploaia s-a oprit", true));
                    else if (era == VremeaDrumului.Potop) linii.Add(("Acum plouă doar mărunt", true));
                    return true;
                }
                // what these foes have with them, beside their kind's own loot: given if the fight is won
                case "prada":
                    s_PradaCeruta = cat;
                    return true;
            }
            return false;
        }

        // a fight's loot and what its foes had beside them ("carne:+3,monede:+6")
        static Prada.Ce Cu(Prada.Ce ce, string aduse)
        {
            foreach (var bucata in (aduse ?? "").Split(','))
            {
                int dp = bucata.LastIndexOf(':');
                if (dp <= 0) continue;
                string id = bucata.Substring(0, dp).Trim();
                int n = Mathf.RoundToInt(Numar(bucata.Substring(dp + 1).Trim())), i = ce.lucruri.FindIndex(x => x.id == id);
                if (id == "monede") ce.monede += n;
                else if (i < 0) ce.lucruri.Add((id, n));
                else ce.lucruri[i] = (id, ce.lucruri[i].cate + n);
            }
            return ce;
        }
    }
}
