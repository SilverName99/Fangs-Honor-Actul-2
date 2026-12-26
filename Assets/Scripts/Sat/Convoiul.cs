using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The orcs' convoy as the journey's clock (step C3): sixty days when the game begins, one less each day (decided by the
    /// author). Its way has a few steps, each with a name, a news read once, a row in the journal and some words the group
    /// says of it on the road; a deed of the group may hold it back some days. Nothing ends with its days: the group only no
    /// longer gets there first. The names, the texts and the numbers of here are PROVISIONAL (proposed by Claude).
    /// </summary>
    public static class Convoiul
    {
        /// <summary>The days the group's road to Altaris takes (jocul_nou.md, „Socoteala zilelor”): from the hamlet, riding;
        /// before it, from Baum to the hamlet by the main road, or by the way round.</summary>
        public const int ZileCalare = 26, ZilePrinPod = 4, ZilePeOcolis = 10;

        /// <summary>Its steps: from how many days left down, the name, the news, the journal's row. The news may find Vale
        /// alone in Baum or with the others on the road, so its verbs go with both.</summary>
        public static readonly (int deLa, string nume, string veste, string jurnal)[] k_Trepte =
        {
            (Grupul.ZileConvoiLaStart, "Avem vreme", null, null),
            (50, "Zilele se scurtează",
                "Am numărat zilele: convoiul mai are cincizeci până sub zidurile capitalei. Mai e vreme, dar nu de irosit.",
                "Convoiul mai are cincizeci de zile."),
            (40, "Zile numărate",
                "Patruzeci de zile. Convoiul e aproape la jumătatea drumului. De acum, fiecare zi pierdută se vede.",
                "Convoiul mai are patruzeci de zile: e aproape la jumătatea drumului."),
            (30, "Pe muchie de cuțit",
                "Treizeci de zile. Cam cât ține drumul până la capitală, fără nicio oprire.",
                "Convoiul mai are treizeci de zile. Cam cât drumul până la capitală."),
            (20, "Tobele se aud",
                "Douăzeci de zile. Oricât am goni, convoiul ajunge primul. Capitala o să audă tobele înaintea veștii.",
                "Convoiul mai are douăzeci de zile. De acum nu mai poate fi întrecut."),
            (10, "Ultimele zile",
                "Zece zile. Convoiul e pe ultima bucată de drum.",
                "Convoiul mai are zece zile."),
            (0, "Sub ziduri",
                "Azi se împlinesc zilele. Dacă socoteala a fost bună, convoiul orcilor e sub zidurile capitalei. N-am ajuns înaintea lui. Drumul rămâne același: cineva tot trebuie să le spună ce am văzut.",
                "S-au împlinit zilele: convoiul trebuie să fi ajuns la capitală."),
        };

        /// <summary>The deeds that hold it back: the story's sign, how many days, the news, the journal's row.</summary>
        public static readonly (string semn, int zile, string veste, string jurnal)[] k_Fapte =
        {
            ("pod_liber", 2,
                "Podul era al lor. Pe el le veneau din urmă carele și veștile. Fără el, convoiul merge orb și flămând: socotim două zile câștigate.",
                "Garnizoana de la pod a căzut: carele orcilor nu mai trec. Am câștigat două zile față de convoi."),
        };

        /// <summary>What the group says of it on the road, one line at a time, after a news was read: the step's days or the
        /// deed's sign, who, the words. Only those in the group speak.</summary>
        public static readonly (string cand, string cine, string text)[] k_Vorbe =
        {
            ("50", "Fratele Elian", "Cincizeci de zile. Fiecare zi în care stăm pe loc e a lor."),
            ("50", "Finn", "Cincizeci de zile par multe. Așa ziceam și de pâinea de luni, și joi nu mai era."),
            ("50", "Roderick", "Un convoi greu face cât face. Noi putem face mai mult, băiete. Dacă nu stăm."),
            ("40", "Fratele Elian", "Patruzeci de zile, Vale. Să nu le dăruim niciuna."),
            ("40", "Finn", "Dacă orcii nu se opresc duminica, nu ne oprim nici noi. Asta a fost o glumă. Pe jumătate."),
            ("40", "Roderick", "Patruzeci de zile. În război am văzut ce face o săptămână de întârziere. Hai."),
            ("30", "Fratele Elian", "De acum nu mai avem zile de prisos. Avem doar drum."),
            ("30", "Finn", "Treizeci la treizeci. Nu-mi plac socotelile care ies la fix."),
            ("20", "Fratele Elian", "Dacă nu le putem duce vestea la timp, le ducem măcar ajutorul."),
            ("20", "Finn", "Și dacă ajungem după ei... tot ajungem, nu?"),
            ("10", "Fratele Elian", "Zece zile. Mă rog pentru cei de pe ziduri."),
            ("10", "Finn", "Nu mai număr. Merg."),
            ("0", "Fratele Elian", "S-au împlinit zilele. Mergem mai departe, Vale. Acolo e nevoie de noi mai mult ca oricând."),
            ("0", "Finn", "Am mai întârziat eu la câte ceva. Tot am ajuns."),
            ("0", "Roderick", "Un asediu nu se termină într-o zi, băiete. Zidurile capitalei țin."),
            ("pod_liber", "Roderick", "Un convoi merge cât îi ține burta. Acum le-am strâns cureaua."),
            ("pod_liber", "Bram", "Fierul meu nu mai pleacă spre ei. Nici al altuia, pe podul ăsta."),
            ("pod_liber", "Finn", "Două zile câștigate. Primele pe care nu le-am luat din buzunarul nimănui."),
        };

        /// <summary>The last step whose news was read (an index into k_Trepte).</summary>
        [Salvat] static int s_Treapta;

        /// <summary>The deeds whose news was read.</summary>
        [Salvat] static readonly HashSet<string> s_FapteSpuse = new HashSet<string>();

        /// <summary>What there is still to be said of it on the road.</summary>
        [Salvat] static readonly Queue<(string cand, string cine, string text)> s_Vorbe = new Queue<(string, string, string)>();

        /// <summary>When its news may open (-1 = something else has the screen).</summary>
        [Uitat("of the screen: counted again")] static float s_Peste = -1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Treapta = 0;
            s_FapteSpuse.Clear();
            s_Vorbe.Clear();
            s_Peste = -1f;
        }

        // ---------------------------------------------------------------- the days

        /// <summary>The step it is at with so many days left, as an index into k_Trepte.</summary>
        public static int Treapta(int zile)
        {
            for (int i = k_Trepte.Length - 1; i > 0; i--) if (zile <= k_Trepte[i].deLa) return i;
            return 0;
        }

        /// <summary>The days the group's deeds have won, worked out from the story's signs. A deed done after the convoy has
        /// got there wins nothing.</summary>
        public static int ZileCastigate
        {
            get
            {
                int zile = 0;
                foreach (var f in k_Fapte) if (Povestea.Are(f.semn) && Conteaza(f.semn, zile)) zile += f.zile;
                return zile;
            }
        }

        static bool Conteaza(string semn, int castigate) => Povestea.ZiuaLui(semn) - 1 < Grupul.ZileConvoiLaStart + castigate;

        /// <summary>How many days the group still needs to Altaris, by the way that is open to it: on its way to the hamlet,
        /// what is left of that way.</summary>
        public static int ZileGrup
        {
            get
            {
                if (Povestea.Are("ajuns_satuc")) return ZileCalare;
                var mz = TimpSat.Momentul;
                var p = Calatoria.Plan;
                if (p != null && p.spre != null && p.spre.id == "satuc" && mz != null) return ZileCalare + Mathf.Max(1, Mathf.CeilToInt((p.sosire - mz.OraTotalaTinta) / 24f));
                return ZileCalare + (Povestea.Are("pod_liber") ? ZilePrinPod : ZilePeOcolis);
            }
        }

        /// <summary>With so many days left to the convoy on reaching the hamlet, the group no longer gets to Altaris before it
        /// (of other places nothing is said).</summary>
        public static bool PreaPutine(int zile, string loc) => loc == "satuc" && zile < ZileCalare;

        // ---------------------------------------------------------------- what is written of it

        static string Zile(int n) => HartaSectorului.Cate(n, "zi", "zile");

        /// <summary>With no days left: nobody of ours has seen it, it is only what the count says.</summary>
        public const string AAjuns = "După socoteala zilelor, convoiul orcilor a ajuns la Altaris";

        /// <summary>For whoever has just slept: how long it still has on that day.</summary>
        public static string MaiAre(int ziua)
        {
            int z = Grupul.ZileConvoi(ziua);
            return z > 0 ? $"Convoiul orcilor mai are cam {Zile(z)} până la Altaris" : AAjuns;
        }

        /// <summary>Whether the group gets there first, and by how much; <paramref name="tarziu"/>: no longer.</summary>
        public static string Ajunge(int zile, out bool tarziu)
        {
            int grup = ZileGrup, inainte = zile - grup;
            tarziu = inainte < 0;
            return $"Grupului îi trebuie cam {Zile(grup)} de drum: "
                   + (tarziu ? "nu mai ajunge înaintea lui." : inainte == 0 ? "ajunge odată cu el." : inainte == 1 ? "ajunge cu o zi înaintea lui." : $"ajunge cu vreo {Zile(inainte)} înaintea lui.");
        }

        /// <summary>What the group's deeds have won (null = nothing yet).</summary>
        public static string Intarziat => ZileCastigate is var z && z > 0 ? $"Faptele grupului l-au întârziat cu {(z == 1 ? "o zi" : Zile(z))}." : null;

        // ---------------------------------------------------------------- its news, and the words on the road

        /// <summary>The news waiting to be read (null = none): a deed that has held it back first, then the step it has come
        /// to; of several steps slept through, only the last. This only looks: the news counts as told once it was read
        /// (<see cref="Spusa"/>), so one lost with its scene comes again.</summary>
        public static (string semn, int treapta, string text, string jurnal)? Veste(int ziua)
        {
            int castigate = 0;
            foreach (var f in k_Fapte)
            {
                if (!Povestea.Are(f.semn) || !Conteaza(f.semn, castigate)) continue;
                castigate += f.zile;
                if (!s_FapteSpuse.Contains(f.semn)) return (f.semn, 0, f.veste, f.jurnal);
            }
            int t = Treapta(Grupul.ZileConvoi(ziua));
            if (t <= s_Treapta) return null;
            return (null, t, k_Trepte[t].veste, k_Trepte[t].jurnal);
        }

        /// <summary>That news was read ("Mai departe"): it doesn't come again, the journal has it, and the group has something
        /// to say of it on the road.</summary>
        public static void Spusa((string semn, int treapta, string text, string jurnal) v)
        {
            if (v.semn != null) s_FapteSpuse.Add(v.semn);
            else s_Treapta = v.treapta;
            JurnalulDrumului.Scrie(v.jurnal);
            string cand = v.semn ?? k_Trepte[v.treapta].deLa.ToString();
            foreach (var x in k_Vorbe) if (x.cand == cand && Grupul.InGrup(x.cine)) s_Vorbe.Enqueue(x);
        }

        /// <summary>The next words about it on the road, by someone still in the group (false = none). Words about days long
        /// gone are let go: a step told in Baum, the road taken a week later.</summary>
        public static bool IaVorba(out Grupul.Membru cine, out string text)
        {
            int zile = Grupul.ZileConvoi(TimpSat.Momentul != null ? TimpSat.Momentul.Ziua : 1);
            while (s_Vorbe.Count > 0)
            {
                var v = s_Vorbe.Dequeue();
                text = v.text;
                cine = Grupul.Membri.FirstOrDefault(m => m.fisa != null && m.fisa.nume == v.cine);
                if (cine != null && !(int.TryParse(v.cand, out int treapta) && zile < treapta - 2)) return true;
            }
            cine = null;
            text = null;
            return false;
        }

        /// <summary>Looked at each frame (InterfataSat.Update): its news opens once nothing else has been on the screen, or
        /// about to be on it, for 0.3 s in a row, and never over a fight or before what a fight has left to say. Opened at
        /// once, the news about the bridge went under "După luptă", which the map says a moment after it comes back.</summary>
        public static void Vezi(InterfataSat ui)
        {
            var mz = TimpSat.Momentul;
            var v = mz != null ? Veste(mz.Ziua) : null;
            if (v == null || mz.OraSeMisca || Calatoria.Rezultat != null || Calatoria.Reluat || Rucsacul.DeLuat.Count > 0 || ui.AreMesaj || InterfataSat.FereastraDeschisa
                || PanouEveniment.Deschis || TaberaNoptii.Deschisa || VorbeleDrumului.InSchimb || Object.FindAnyObjectByType<LuptaPeRunde>() != null)
            {
                s_Peste = -1f;
                return;
            }
            if (s_Peste < 0f) s_Peste = Time.unscaledTime + 0.3f;
            if (Time.unscaledTime < s_Peste) return;
            s_Peste = -1f;
            ui.Veste("Convoiul orcilor", v.Value.text, () => Spusa(v.Value));
        }
    }
}
