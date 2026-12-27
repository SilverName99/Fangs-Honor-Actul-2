using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The group's walk across the sector, kept between the scenes: on the sector's map the marker walks on it; a click
    /// on the marker opens the road seen up close (jocul_nou.md, decided by the author), and the walk goes on there,
    /// slower, then on the map again. Here are the way, how many hours of it are walked and which night's stop comes
    /// next; the hour itself is the scene's (MomentulZilei), handed over at each change of scene.
    /// </summary>
    public static partial class Calatoria
    {
        /// <summary>The way being walked (null = none).</summary>
        [field: Salvat] public static HartaSectorului.Plan Plan { get; private set; }

        /// <summary>How many hours of the way are walked.</summary>
        [field: Salvat] public static float Mers { get; private set; }

        /// <summary>The next night's stop (an index into the plan's stops).</summary>
        [field: Salvat] public static int Popas { get; private set; }

        /// <summary>The sector's picture by day and by night (the road's small map shows it).</summary>
        public static Sprite HartaZi, HartaNoapte;

        /// <summary>The night's camp painted, in the forest and in the open, with the fire burning and out; its sound.</summary>
        public static Sprite TaberaPadure, TaberaPadureStinsa, TaberaCamp, TaberaCampStinsa;
        public static AudioClip TaberaSunet;

        /// <summary>The camp when it rains (asked by the author: ready for the rain, the fire weaker), and the rain's sound.</summary>
        public static Sprite TaberaPadurePloaie, TaberaCampPloaie;

        /// <summary>The open field's flames alone, drawn over those sitting behind the fire (and where they are, in the
        /// 1920×1080 picture).</summary>
        public static Sprite TaberaCampFlacara;
        [Uitat("filled by the sector's map when it opens")] public static Rect TaberaCampFlacaraLoc = new Rect(805f, 405f, 300f, 250f);
        public static AudioClip TaberaPloaie;

        /// <summary>The open field's tripod with its pot, over the flames; the soft shadow under a bedroll.</summary>
        public static Sprite TaberaCampTrepied, TaberaUmbra;

        /// <summary>Each of the group at the camp (asked by the author): sitting at the fire, in the rain, about to
        /// fall asleep, asleep, asleep in the rain.</summary>
        [Uitat("filled by the sector's map when it opens")] public static readonly List<OmLaTabara> OameniTabara = new List<OmLaTabara>();

        /// <summary>The camp's icons by name (the chores and the camp abilities, ink on parchment).</summary>
        public static readonly Dictionary<string, Sprite> IconiteTabara = new Dictionary<string, Sprite>();

        /// <summary>The scene of the sector's map (to go back to it).</summary>
        [Uitat("filled by the sector's map when it opens")] public static string ScenaHartii;

        /// <summary>The road seen up close for each kind of land (padure → its scene).</summary>
        [Uitat("filled by the sector's map when it opens")] public static readonly Dictionary<string, string> Drumuri = new Dictionary<string, string>();

        /// <summary>The fight's scene for each kind of land (padure → Test_LuptaPadure).</summary>
        [Uitat("filled by the sector's map when it opens")] public static readonly Dictionary<string, string> Lupte = new Dictionary<string, string>();

        /// <summary>What happens on the road (Surse/Drum/evenimente.txt): PROVISIONAL, proposed by Claude.</summary>
        [Uitat("filled by the sector's map when it opens")] public static readonly List<Eveniment> Evenimente = new List<Eveniment>();
        /// <summary>Who wants which option of an event, and in what words (Surse/Drum/evenimente.txt, sfat=).</summary>
        [Uitat("filled by the sector's map when it opens")] public static readonly List<Sfat> Sfaturi = new List<Sfat>();

        /// <summary>How often something happens, per hour of walking (at most once a day).</summary>
        [Uitat("filled by the sector's map when it opens")] public static float Sansa = 0.06f;

        /// <summary>The next event, at once (tests: F2, a check).</summary>
        [Uitat("for tests")] public static string Fortat;

        /// <summary>What there still is to tell once back from a fight, on Act 1's small panel (null = nothing): only what the
        /// fight's own page has not said (the bridge won, a blow learned), never the loot or the hours a second time.</summary>
        [Salvat] public static string Rezultat;

        /// <summary>The way was just read from a save, in the morning of a camp: the map says where the group is before it walks on.</summary>
        [Uitat("of the reading itself")] public static bool Reluat;

        [Salvat] static int s_ZiuaUltimului;
        [Uitat("of the fight under way: nothing is saved in one")] static string s_Revenire;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            Plan = null;
            Mers = 0f;
            Popas = 0;
            s_TabaraCeruta = false;
            HartaZi = HartaNoapte = null;
            ScenaHartii = null;
            Drumuri.Clear();
            Lupte.Clear();
            Evenimente.Clear();
            Sfaturi.Clear();
            Rezultat = Fortat = null;
            s_ZiuaUltimului = -1;
            s_Revenire = null;
            s_Noaptea = s_Surprinsi = Mars = Reluat = false;
            s_SemnVictorie = s_TextVictorie = s_TextInfrangere = s_CuCine = null;
            s_Prada = null;
            s_Pod = null;
        }

        // Read from a save: a way that is not whole is no way (the group stands where it set out from).
        [DupaIncarcare]
        static void DupaSalvare()
        {
            if (Plan != null && (Plan.spre == null || Plan.puncte == null || Plan.puncte.Count < 2 || Plan.oreMers <= 0f)) Plan = null;
            Popas = Plan != null ? Mathf.Clamp(Popas, 0, Plan.popasuri.Count) : 0;
            Reluat = Plan != null;
        }

        public static bool Activa => Plan != null;

        /// <summary>How much of the way is walked, 0..1.</summary>
        public static float Parte => Plan == null || Plan.oreMers <= 0f ? 0f : Mathf.Clamp01(Mers / Plan.oreMers);

        /// <summary>Where the group is now, in pixels on the sector's picture.</summary>
        public static Vector2 Poz => Plan == null ? Vector2.zero : Plan.La(Parte);

        /// <summary>The kind of land the group walks through now (padure, campie, lanuri, podis).</summary>
        public static string Teren => Plan?.TerenLa(Parte);

        static float Oprire => Popas < Plan.popasuri.Count ? Plan.popasuri[Popas] : Plan.oreMers;

        /// <summary>The group has walked to tonight's stop: the camp.</summary>
        public static bool LaTabara => Plan != null && Popas < Plan.popasuri.Count && Mers >= Plan.popasuri[Popas] - 0.0001f;

        /// <summary>The group has got there.</summary>
        public static bool Ajuns => Plan != null && Mers >= Plan.oreMers - 0.0001f;

        public static void Porneste(HartaSectorului.Plan p)
        {
            if (s_MersUltimului < k_Destule) s_MersUltimului -= Mers;   // (the hours walked since the day's event still count)
            VorbeleDrumului.DrumNou(p.dinDrum, Mers);
            Plan = p;
            HartaSectorului.DrumulPrivit = null;   // no longer a way to get ready for: the one walked now
            Misiunile.Prinde(null);                // under the coins, the main road's step again: a side one's is left behind
            Mers = 0f;
            Popas = 0;
            UitaVazute();
            PopasuriNoi();
            Mars = s_TabaraCeruta = false;
        }

        /// <summary>The group marches on after dark to the end of the way, with no more camps (chosen at dusk, when
        /// little is left: decided by the author, 23 December 2026).</summary>
        [field: Salvat] public static bool Mars { get; private set; }

        /// <summary>At tonight's stop, with the end of the way near: how many hours of walking are left, when the player
        /// may choose between the camp and the march (0 = the camp comes, with no question). Only in the evening, only
        /// when they get there before midnight, and not for a camp the player has just asked for.</summary>
        public static float OrePanaLaTinta(float acum)
        {
            if (!LaTabara || s_TabaraCeruta) return 0f;
            float rest = Plan.oreMers - Mers, ora = Mathf.Repeat(acum, 24f);
            return rest <= TreburiTabara.MarsOre + 0.001f && ora >= Plan.seara - 0.05f && ora + rest < 24f ? rest : 0f;
        }

        /// <summary>The march: the stops still to come are gone, and the whole of the next day all are tired (nobody has
        /// slept enough, whatever bed is at the end).</summary>
        public static void MergiNoaptea(float acum)
        {
            if (Plan == null) return;
            Mars = true;
            foreach (var m in Grupul.Membri)
            {
                m.Oboseste(Grupul.Oboseala.Mars);
                m.obositPanaInZiua = 2 + Mathf.FloorToInt(acum / 24f);   // tomorrow
            }
            Reprogrameaza(acum);
            JurnalulDrumului.Scrie($"Nu ne-am mai oprit la asfințit: am mers pe întuneric, spre {Plan.spre.FaraArticol}.");
        }

        /// <summary>Walks up to <paramref name="ore"/> hours, not past tonight's stop; how many were walked.</summary>
        public static float Mergi(float ore)
        {
            if (Plan == null) return 0f;
            float d = Mathf.Clamp(ore, 0f, Mathf.Max(0f, Oprire - Mers));
            Mers += d;
            return d;
        }

        /// <summary>Tonight's camp: a ration for each (one a day, decided by the author); how many were eaten.</summary>
        public static int Tabara() => Tabara(Grupul.Membri.Count);

        /// <summary>Tonight's camp, with <paramref name="trebuie"/> rations needed (fewer when Finn cooks): how many
        /// were eaten. (<paramref name="damb"/>: those the zimbrac has already taken, for the stage's account.)</summary>
        public static int Tabara(int trebuie, int damb = 0)
        {
            int cat = Mathf.Min(Grupul.Ratii, Mathf.Max(0, trebuie));
            Grupul.Ratii -= cat;
            if (Plan != null) Popas++;   // (the camp at the garrison's bridge is no stop of a way)
            s_TabaraCeruta = false;
            Etapa.Noapte(cat + damb);
            SeaTrecut();
            return cat;
        }

        /// <summary>The beasts an event sends against the group ("Lup cenușiu"), or none.</summary>
        public static bool CuFiare(Eveniment e) => e != null && e.optiuni.Any(o => Chei(o.efecte).TryGetValue("lupta", out var cine)
            && Inamicii.Citeste(cine).SelectMany(val => val).Any(x => k_Fiare.Contains(x.nume)));

        /// <summary>The beasts, by the names on their sheets.</summary>
        public static readonly HashSet<string> k_Fiare = new HashSet<string> { "Lup cenușiu", "Lup de ceață", "Mistreț", "Scorburarul", "Sălămâzdra", "Pietrosul" };

        /// <summary>With so little left at dusk (hours of walking) nobody camps: they walk on to the end.</summary>
        public const float LaPoarta = 0.1f;

        /// <summary>
        /// The night's stops of the rest of the way, anew from the hour <paramref name="acum"/> (time lost on the road,
        /// a fight): the group camps when the evening comes, wherever it is then, or at the named stop just ahead (Trage). A
        /// camp asked for and not made yet (two were still talking, and the view changed meanwhile) stays where it was asked for.
        /// </summary>
        public static void Reprogrameaza(float acum)
        {
            var p = Plan;
            if (p == null) return;
            if (s_TabaraCeruta && LaTabara)
            {
                PopasAici(acum);
                return;
            }
            s_TabaraCeruta = false;
            p.popasuri.RemoveRange(Popas, p.popasuri.Count - Popas);
            float t = acum, mers = Mers, rest = p.oreMers - Mers;
            if (Mars)
            {
                p.sosire = t + rest;
                return;
            }
            while (rest > 0.0001f)
            {
                float panaSeara = Mathf.Floor(t / 24f) * 24f + p.seara - t;
                // before dawn: still the night (the last minute before it is dawn already: a way begun then, for which the map
                // doesn't wait, had its first camp in the very place it set out from)
                if (Mathf.Repeat(t, 24f) < p.plecare - 0.02f) panaSeara = -1f;
                if (rest <= panaSeara + LaPoarta)
                {
                    t += rest;
                    break;
                }
                if (panaSeara <= 0.0001f)
                {
                    // evening already (an event late in the day, another scene): still on to the named stop just ahead, but not so
                    // late that the night goes past midnight
                    if (Mathf.Repeat(t, 24f) >= p.plecare && Mathf.Repeat(t, 24f) <= p.seara + 2f) Trage(p, ref mers, ref rest);
                    p.popasuri.Add(mers);
                    t = Mathf.Repeat(t, 24f) < p.plecare ? Mathf.Floor(t / 24f) * 24f + p.plecare : Zori(t);
                    continue;
                }
                float d = Mathf.Min(rest, panaSeara);
                t += d;
                mers += d;
                rest -= d;
                if (rest > 0.0001f)
                {
                    Trage(p, ref mers, ref rest);
                    p.popasuri.Add(mers);
                    t = Zori(t);
                }
            }
            p.sosire = t;
        }

        /// <summary>The camp where the group stands now, before the evening (chosen at a stop, <see cref="Oprirea"/>): the
        /// rest of the day is given up, and what is left of the way is counted anew from the next dawn.</summary>
        public static void TabaraAici(float acum)
        {
            if (Plan == null || LaTabara || Ajuns) return;
            Mars = false;
            PopasAici(acum);
        }

        static void PopasAici(float acum)
        {
            s_TabaraCeruta = false;
            int aici = Popas;
            Plan.popasuri.RemoveRange(aici, Plan.popasuri.Count - aici);
            Plan.popasuri.Add(Mers);
            Popas = aici + 1;
            Reprogrameaza(ZoriDupa(acum));
            Popas = aici;
            s_TabaraCeruta = true;
        }

        // the stop where they stand was asked for (TabaraAici): at dusk nobody asks again whether to camp or march on
        [Uitat("only until that camp: nothing is saved in between")] static bool s_TabaraCeruta;

        /// <summary>When <paramref name="ore"/> hours of walking are done, set out at <paramref name="acum"/>, with a camp each
        /// evening on the way; and how many camps. What is left of the way under way (<paramref name="restul"/>) has its named
        /// stops, to which the group still walks at dusk. In <paramref name="popasuri"/>, after how many of the hours each camp
        /// comes.</summary>
        public static (float sosire, int nopti) Socoteste(float ore, float acum, bool restul = false, List<float> popasuri = null)
        {
            float plecare = Plan != null ? Plan.plecare : 7f, seara = Plan != null ? Plan.seara : 19f;
            float t = acum, ora = Mathf.Repeat(t, 24f), rest = ore, mers = Mers;
            int nopti = 0;
            if (ora >= seara - 0.001f || ora < plecare)
            {
                nopti++;
                popasuri?.Add(0f);
                t = ZoriDupa(t);
            }
            while (true)
            {
                float azi = Mathf.Floor(t / 24f) * 24f + seara - t;
                if (rest <= azi + LaPoarta) return (t + rest, nopti);
                rest -= azi;
                mers += azi;
                if (restul && Plan != null) Trage(Plan, ref mers, ref rest);
                nopti++;
                popasuri?.Add(mers - Mers);
                t = Mathf.Floor(t / 24f) * 24f + 24f + plecare;
            }
        }

        /// <summary>When they set out again after a night at <paramref name="t"/> (hours since the first day's midnight).</summary>
        public static float Zori(float t) => Mathf.Floor(t / 24f) * 24f + 24f + (Plan != null ? Plan.plecare : 7f);

        /// <summary>The first dawn after <paramref name="t"/> (after midnight, the same day's).</summary>
        public static float ZoriDupa(float t)
        {
            float plecare = Plan != null ? Plan.plecare : 7f;
            return Mathf.Repeat(t, 24f) < plecare ? Mathf.Floor(t / 24f) * 24f + plecare : Zori(t);
        }

        /// <summary>The group is there: the walk ends.</summary>
        public static void Termina()
        {
            if (Plan == null) return;
            HartaSectorului.LoculGrupului = Plan.spre.id;
            JurnalulDrumului.Scrie($"Am ajuns la {Plan.spre.FaraArticol}.");
            Plan = null;
            Mars = false;
            UitaVazute();
            PopasuriNoi();
        }

        /// <summary>Goes to another scene, keeping the hour and the weather. The hour handed over is the one the clock
        /// is moving to: leaving while hours pass (a click on the marker while the time lost at an event goes by)
        /// doesn't give them back.</summary>
        public static void Incarca(string scena)
        {
            var mz = TimpSat.Momentul;
            if (mz != null)
            {
                MomentulZilei.OraCeruta = mz.OraTotalaTinta;
                MomentulZilei.CerutaVreme = mz.VremeaCurenta;
            }
            SceneManager.LoadScene(scena);
        }

        /// <summary>The road seen up close where the group is now, when it is opened there: the land's, or the passage between two
        /// (null = none).</summary>
        public static string ScenaDrumului => Plan == null ? null : new Treceri(Plan).Scena(Mers, null);

        /// <summary>Back to the sector's map (the walk goes on there).</summary>
        public static void InapoiPeHarta()
        {
            if (string.IsNullOrEmpty(ScenaHartii)) return;
            SatNavigare.Cerut = "sector";
            Incarca(ScenaHartii);
        }

        // ---------------------------------------------------------------- what happens on the road

        [Serializable]
        public class Optiune
        {
            public string text, cine, cere, efecte, urmare;
            /// <summary>What it costs, said by the one who makes it (a stop on the road: the hours, the hour of arrival), piece
            /// by piece, with "|" between: it comes after what its effects cost.</summary>
            [NonSerialized] public string pret;
            [UnityEngine.Tooltip("Discuția care urmează (doar la discuțiile din sat; gol = se închide).")]
            public string apoi;
            [UnityEngine.Tooltip("Cu ce chip spune omul urmarea (doar la discuțiile din sat: portretul lui); gol = normal.")]
            public string emotie;
            [UnityEngine.Tooltip("Rândul din jurnalul drumului, la trecut (gol = titlul și urmarea).")]
            public string jurnal;
        }

        /// <summary>The word of one of the group about an option (its number in the data, from 1, the hidden ones counted): he
        /// says it when the mouse is over that option.</summary>
        [Serializable]
        public class Sfat { public string eveniment; public int optiune; public string cine, text; }

        [Serializable]
        public class OmLaTabara
        {
            public string nume;   // as in the group (Vale, Fratele Elian, Kaia și Ember, ...)
            public Sprite sta, staPloaie, adoarme, doarme, doarmePloaie;
            /// <summary>On his sleeping bag (asked by the author): sitting on it looking at the fire, then asleep in
            /// it, the two pictures framed alike, so that he seems to get into it. When there, they take the place of
            /// the pictures above.</summary>
            public Sprite sac, sacDoarme;
            /// <summary>Where he likes to sit: "spate" = behind the fire, facing us; empty = anywhere.</summary>
            public string loc;
            /// <summary>On his own bedroll (asked by the author, 24 December 2026): sitting and asleep, each with its
            /// picture for the rain, all framed alike. When there, they take the place of all the pictures above.</summary>
            public Sprite salteaSta, salteaStaPloaie, salteaDoarme, salteaDoarmePloaie;
            /// <summary>On the same bedroll, as the morning finds them (asked by the author, 25 December 2026), and its
            /// picture for the rain: framed as the others, but as high as the pose needs. Whoever has none is seen in the
            /// morning as in the evening.</summary>
            public Sprite salteaDimineata, salteaDimineataPloaie;
            /// <summary>His place at the fire, for each kind of camp.</summary>
            public List<LocLaFoc> locuri = new List<LocLaFoc>();
        }

        /// <summary>A place at the camp's fire, in the pixels of the 1920×1080 picture.</summary>
        [Serializable]
        public class LocLaFoc
        {
            public string teren;    // padure or camp
            public float x, y;      // the mat's middle; its front edge
            public float latime;    // the picture's width
            public bool spate;      // behind the fire: under the flames and the tripod
            public int rand;        // the drawing order
        }

        [Serializable]
        public class Eveniment
        {
            public string id, unde, titlu, text;
            [UnityEngine.Tooltip("Când poate veni: vreme=1; sigur=1; ratii=2; mers=12; drum=pod; grup=Finn; semn=…; fara=… (gol = oricând), și vazut=, ce se vede de departe (Surse/Drum/evenimente.txt).")]
            public string cand;
            [UnityEngine.Tooltip("Imaginea din panou (Resources/Evenimente), când nu e cea cu id-ul lui (gol = a lui).")]
            public string imagine;
            public List<Optiune> optiuni = new List<Optiune>();

            [NonSerialized] Dictionary<string, string> m_Cand;
            /// <summary>When it may come, by its keys (Calatoria.PoateVeni).</summary>
            public Dictionary<string, string> Cand => m_Cand ??= Chei(cand);
        }

        /// <summary>After walking <paramref name="ore"/> hours on day <paramref name="ziua"/>: something happens now (null = no).
        /// Each comes once in the whole game; one a day by chance, not in the first hour and a half of the way nor in its last
        /// hour. The sure ones go before the others, and one of them may be the day's second (Calatoria.Intamplari.cs). None
        /// comes after dusk, but one seen ahead. A place the group comes to for the first time has its own, beside the day's
        /// (Calatoria.Locuri.cs).</summary>
        public static Eveniment Poate(float ore, int ziua)
        {
            if (Fortat != null && Plan != null)
            {
                var f = Evenimente.Find(e => e.id == Fortat);
                Fortat = null;
                if (f != null) return Vine(f, ziua, false);
            }
            if (s_TabaraCeruta && LaTabara) return null;   // the camp they asked for comes first (asked for in the middle of a talk too)
            if (Mars) return null;   // after dark nothing comes: the hour written on the choice is kept
            var loc = LocAtins(ore);
            if (loc != null) return loc;
            int vreme = VremeaDrumului.Acum;
            // what was seen ahead for today comes when its hour comes; until then (and on a day seen clear), nothing
            if (VazutDinainte(ziua, vreme, out var vazut)) return vazut;
            if (Plan == null || ore <= 0f || Plan.oreMers - Mers < 1f || DupaAsfintit) return null;
            bool azi = ziua == s_ZiuaUltimului;   // the day has had its event
            // what the weather brings for sure, the first time it fits: the first fog in the forest, the first downpour
            if (!azi && AlVremii(vreme, ziua) is Eveniment al) return Vine(al, ziua);
            if (vreme == VremeaDrumului.Potop) return null;   // while it pours nothing else comes
            // the tutorial's events (both ways teach the events and the fight), one after another: each at the first
            // chance on its day of the way or after it, once three hours are walked that day, before any other event
            if (!azi || Mers - s_MersUltimului >= k_OreIntreDoua)
            {
                var g = DinGhid(ZiuaDrumului(ziua), Mers, null, vreme);
                if (g != null) return Mers - MersLaInceputulZilei(ziua) < k_OreGhid ? null : Vine(g, ziua);
            }
            if (azi || Mers < 1.5f || Random.value > Sansa * VremeaDrumului.DesEvenimente(vreme) * ore) return null;
            var posibile = LaIntamplare(Teren, vreme);
            return posibile.Count > 0 ? Vine(posibile[Random.Range(0, posibile.Count)], ziua) : null;
        }

        /// <summary>After how many hours of walking in a day the tutorial's event comes.</summary>
        const float k_OreGhid = 3f;

        /// <summary>The sign that an event was met (each comes only once).</summary>
        public static string SemnVazut(string id) => "eveniment:" + id;

        // it comes now: the day's one, and met from now on
        static Eveniment Vine(Eveniment e, int ziua, bool alZilei = true)
        {
            if (e == null) return null;
            if (alZilei)
            {
                s_MersUltimului = ziua == s_ZiuaUltimului ? k_Destule : Mers;   // (after the second, no third)
                s_ZiuaUltimului = ziua;
            }
            if (CuFiare(e)) Povestea.Pune(k_SemnFiara);
            Povestea.Pune(SemnVazut(e.id));
            return e;
        }

        /// <summary>Which day of the way (1 = the first) day <paramref name="ziua"/> of the game is.</summary>
        static int ZiuaDrumului(int ziua) => ziua - (Mathf.FloorToInt(Plan.pornire / 24f) + 1) + 1;

        static bool PeTeren(Eveniment e, string teren) => e.unde == "*" || e.unde.Split(',').Select(x => x.Trim()).Contains(teren);

        // what may come by chance on a land, in a weather (null = nobody knows it yet): not the sure ones, which come in their
        // turn, nor one seen ahead for another day
        static List<Eveniment> LaIntamplare(string teren, int? vreme) =>
            Evenimente.Where(e => PeTeren(e, teren) && !e.Cand.ContainsKey("sigur") && PoateVeni(e, vreme)
                                  && !Plan.ghid.Any(g => g.eveniment == e.id) && !EVazut(e.id)).ToList();

        static bool EVazut(string id) => s_Vazute.Values.Any(v => v.id == id);

        /// <summary>The tutorial's event whose turn it is on day <paramref name="aZilei"/> of the way, after
        /// <paramref name="mers"/> hours of it: the first not yet met whose day has come, on a land that suits it; one
        /// whose land lies further on waits for it (and lets the next pass), one whose land doesn't come any more comes
        /// anyway. One seen ahead comes on its own day, not before (nor does <paramref name="fara"/>).
        /// <paramref name="vreme"/>: now (null = another day is looked at). Null = none.</summary>
        static Eveniment DinGhid(int aZilei, float mers, string fara = null, int? vreme = null)
        {
            foreach (var (zi, id) in Plan.ghid)
            {
                if (zi > aZilei || id == fara || EVazut(id)) continue;
                var e = Evenimente.Find(x => x.id == id);
                if (e == null || !PoateVeni(e, vreme)) continue;
                bool maiTarziu = false;
                if (!PeTeren(e, Plan.TerenLa(mers / Plan.oreMers)))
                    for (float m = mers; m < Plan.oreMers - 1f && !maiTarziu; m += 0.5f) maiTarziu = PeTeren(e, Plan.TerenLa(m / Plan.oreMers));
                if (!maiTarziu) return e;
            }
            return null;
        }

        // how many hours of the way were walked when day <paramref name="ziua"/> began (its night's stops mark the days)
        static float MersLaInceputulZilei(int ziua)
        {
            if (Plan == null) return 0f;
            int aZilei = ziua - (Mathf.FloorToInt(Plan.pornire / 24f) + 1);   // nights already slept on the way
            return aZilei <= 0 || Plan.popasuri.Count == 0 ? 0f : Plan.popasuri[Mathf.Min(aZilei, Plan.popasuri.Count) - 1];
        }

        static Dictionary<string, string> Chei(string text)
        {
            var d = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(text)) return d;
            foreach (var bucata in text.Split(';'))
            {
                int eq = bucata.IndexOf('=');
                if (eq > 0) d[bucata.Substring(0, eq).Trim()] = bucata.Substring(eq + 1).Trim();
            }
            return d;
        }

        static float Numar(string s) => float.Parse(s.Replace("+", ""), CultureInfo.InvariantCulture);

        // "2,1": two foods and a drink
        static (int mancare, int bautura) Merinde(string s)
        {
            var p = s.Split(',');
            return (Mathf.RoundToInt(Numar(p[0])), p.Length > 1 ? Mathf.RoundToInt(Numar(p[1])) : 0);
        }

        static bool EInGrup(string cine) => Grupul.Membri.Any(m => m.fisa != null && m.fisa.nume == cine);

        /// <summary>The option shows: whoever it needs is in the group (and, to stay the night, the way goes on).</summary>
        public static bool Vizibila(Optiune o) => (string.IsNullOrEmpty(o.cine) || EInGrup(o.cine)) && Povestea.Indeplinite(o.cere)
            && (MergeMaiDeparte || !Chei(o.efecte).ContainsKey("popas"));

        /// <summary>Why the option can't be chosen now (null = it can).</summary>
        public static string DeCeNu(Optiune o)
        {
            foreach (var kv in Chei(o.cere))
            {
                if (kv.Key == "merinde")
                {
                    var c = Merinde(kv.Value);
                    if (Ratia.CateFel("mancare") < c.mancare || Ratia.CateFel("bautura") < c.bautura) return "n-ai destule merinde";
                }
                if (kv.Key != "ratii" && kv.Key != "monede" && kv.Key != "lemne") continue;   // the story's signs and hours: PovesteaSat
                int n = Mathf.RoundToInt(Numar(kv.Value));
                if (kv.Key == "lemne" && Grupul.Lemne < n) return n == 1 ? "n-ai lemne" : "n-ai destule lemne";
                if (kv.Key == "ratii" && Grupul.Ratii < n) return "n-ai destule rații";
                if (kv.Key == "monede" && Grupul.Monede < n) return "n-ai destule monede";
            }
            return null;
        }

        /// <summary>What an option costs, in few words, for the right end of its button: "−1 oră", "−2 rații", "luptă:
        /// 3 lupi cenușii". What it brings is not told (one finds it out), except for a purchase: there it is the
        /// bargain itself.</summary>
        public static List<string> Costuri(Optiune o)
        {
            var c = new List<string>();
            var chei = Chei(o.efecte);
            bool plata = false;
            foreach (var kv in chei)
            {
                if (kv.Key == "lupta")
                {
                    // (a whole garrison is told in the panel's own words)
                    c.Add(kv.Value.Contains(",") ? "luptă" : "luptă: " + UrmariLupta.CuCine(kv.Value));
                    continue;
                }
                if (kv.Key == "popas") c.Add("restul zilei");
                // what one man pays, by his name
                if (kv.Key == "obosit") c.AddRange(Oamenii(kv.Value).Select(x => TreburiTabara.Scurt(x.nume) + " obosește"));
                if (kv.Key == "viata_lui") c.AddRange(Oamenii(kv.Value).Where(x => x.cat < 0).Select(x => $"{TreburiTabara.Scurt(x.nume)}: −{-x.cat} viață"));
                if (kv.Key != "ratii" && kv.Key != "monede" && kv.Key != "ore" && kv.Key != "viata" && kv.Key != "lemne") continue;
                float n = Numar(kv.Value);
                int m = Mathf.RoundToInt(Mathf.Abs(n));
                if (kv.Key == "ore" && n > 0f) c.Add("−" + OreScurt(n));
                else if (n >= 0f) continue;
                else if (kv.Key == "ratii") c.Add("−" + HartaSectorului.Cate(m, "rație", "rații"));
                else if (kv.Key == "lemne") c.Add($"−{HartaSectorului.Cate(m, "braț", "brațe")} de lemne");
                else if (kv.Key == "monede") { c.Add("−" + HartaSectorului.Cate(m, "monedă", "monede")); plata = true; }
                else c.Add($"−{m} viață fiecare");
            }
            if (plata && chei.TryGetValue("ratii", out var r) && Numar(r) > 0f) c.Add("+" + HartaSectorului.Cate(Mathf.RoundToInt(Numar(r)), "rație", "rații"));
            // it brings something: what, one finds out by choosing it (accepted by the author, 23 December 2026)
            else if (!plata && chei.Any(kv => kv.Key == "primiti" || (kv.Key == "ratii" || kv.Key == "monede" || kv.Key == "viata" || kv.Key == "lemne") && Numar(kv.Value) > 0f
                                              || (kv.Key == "obiect" || kv.Key == "viata_lui") && kv.Value.Contains("+"))) c.Add("+ ?");
            if (!string.IsNullOrEmpty(o.pret)) c.AddRange(o.pret.Split('|').Select(CuRatiileDeAcum));
            return c.Select(CuRatiileDeAcum).ToList();
        }

        // "−3 rații (ai 0)", "−5 monede (ai 2)": where there are too few, how many. A price written when the panel was made goes by how
        // many there are now: some may have been made since, in the backpack opened over it
        static string CuRatiileDeAcum(string pret)
        {
            var m = System.Text.RegularExpressions.Regex.Match(pret, @"^−(\d+) (?:de )?(rați|moned)");
            if (!m.Success) return pret;
            int cate = int.Parse(m.Groups[1].Value);
            return m.Groups[2].Value == "rați" ? HartaSectorului.PretRatii(cate) : $"−{HartaSectorului.Cate(cate, "monedă", "monede")}{(cate > Grupul.Monede ? $" (ai {Grupul.Monede})" : "")}";
        }

        /// <summary>What an option takes, in numbers (the hours, the rations, the coins), as its price says it: of what it brings,
        /// only a purchase's.</summary>
        public static (float ore, int ratii, int monede) Schimba(Optiune o)
        {
            var chei = Chei(o.efecte);
            float N(string k) => chei.TryGetValue(k, out var v) ? Numar(v) : 0f;
            float ratii = N("ratii"), monede = N("monede");
            return (Mathf.Max(0f, N("ore")), Mathf.RoundToInt(monede < 0f ? ratii : Mathf.Min(0f, ratii)), Mathf.RoundToInt(Mathf.Min(0f, monede)));
        }

        /// <summary>Does what the option says: the rations, the coins, the wounds; the hours lost and the fight are left to
        /// the caller. Gives each change as a line, good or bad.</summary>
        public static List<(string text, bool bine)> Aplica(Optiune o, out float ore, out string lupta)
        {
            var linii = new List<(string, bool)>();
            ore = 0f;
            lupta = s_PradaCeruta = null;
            foreach (var kv in Chei(o.efecte))
            {
                if (AplicaPeDrum(kv.Key, kv.Value, linii)) continue;
                switch (kv.Key)
                {
                    case "ratii":
                    {
                        int n = Mathf.RoundToInt(Numar(kv.Value));
                        int inainte = Grupul.Ratii;
                        // what is given goes in the backpack as far as it fits (the rest waits: "N-ai loc pentru…")
                        if (n > 0) Rucsacul.Primeste("ratii", n);
                        else Grupul.Ratii = Mathf.Max(0, Grupul.Ratii + n);
                        int d = Grupul.Ratii - inainte;
                        if (d != 0) linii.Add(($"{(d > 0 ? "+" : "−")}{HartaSectorului.Cate(Mathf.Abs(d), "rație", "rații")}", d > 0));
                        break;
                    }
                    case "monede":
                    {
                        int n = Mathf.RoundToInt(Numar(kv.Value));
                        int inainte = Grupul.Monede;
                        Grupul.Monede = Mathf.Max(0, Grupul.Monede + n);
                        int d = Grupul.Monede - inainte;
                        if (d != 0) linii.Add(($"{(d > 0 ? "+" : "−")}{HartaSectorului.Cate(Mathf.Abs(d), "monedă", "monede")}", d > 0));
                        break;
                    }
                    // armfuls of firewood, as many as can still be carried
                    case "lemne":
                    {
                        int n = Mathf.RoundToInt(Numar(kv.Value)), inainte = Grupul.Lemne;
                        if (n > 0) TreburiTabara.PrimesteLemne(n);
                        else Grupul.Lemne = Mathf.Max(0, Grupul.Lemne + n);
                        int d = Grupul.Lemne - inainte;
                        linii.Add(d == 0 ? ("mai multe lemne nu putem duce", false) : ($"{(d > 0 ? "+" : "−")}{HartaSectorului.Cate(Mathf.Abs(d), "braț", "brațe")} de lemne", d > 0));
                        break;
                    }
                    case "viata":
                    {
                        int n = Mathf.RoundToInt(Numar(kv.Value));
                        foreach (var m in Grupul.Membri)
                            if (m.Viu) m.viata = Mathf.Clamp(m.viata + n, 1, m.ViataMax);
                        linii.Add(($"{(n > 0 ? "+" : "−")}{Mathf.Abs(n)} viață fiecăruia", n > 0));
                        break;
                    }
                    case "ore":
                        ore = Numar(kv.Value);
                        int min = Mathf.RoundToInt(ore * 60f);
                        // on the road, time lost; in a village (a talk), time that passes
                        string cat = min >= 60 && min % 60 == 0 ? HartaSectorului.Cate(min / 60, "oră", "ore") : min == 90 ? "1 oră și jumătate" : HartaSectorului.Cate(min, "minut", "minute");
                        linii.Add((Activa ? (min >= 60 && min % 60 == 0 ? $"−{cat} de drum" : min == 30 ? "−½ oră" : $"−{cat}") : (min == 60 ? "trece o oră" : min == 90 ? "trece o oră și jumătate" : $"trec {cat}"), false));
                        break;
                    // they stay here: the rest of the day goes by, and tonight's camp is made on this spot (Reprogrameaza puts the
                    // evening's stop where the group stands), with the name and the gift of that stop
                    case "popas":
                        ore = Mathf.Max(ore, OrePanaSeara());
                        s_PopasCerut = kv.Value.Trim();
                        linii.Add(("tabăra se face aici", true));
                        break;
                    // from a high place: tomorrow's road
                    case "vede":
                        if (VedeDeSus() is var (ce, bun)) linii.Add((ce, bun));
                        break;
                    case "lupta":
                        lupta = kv.Value;
                        break;
                    // the story (the talks in the villages): signs, a new mission, what was received
                    case "semn":
                        foreach (var s in kv.Value.Split(',')) Povestea.Pune(s);
                        break;
                    // whose step is written under the coins: prinde=<a side mission begun>, or prinde=principala (the main
                    // road's again: the side one is put off)
                    case "prinde":
                        Misiunile.Prinde(kv.Value);
                        break;
                    case "misiune":
                    {
                        string id = kv.Value.Trim();
                        if (!Povestea.Are("misiune:" + id))
                        {
                            Povestea.Pune("misiune:" + id);
                            // (in a village the news of the step says it, on its parchment, as the talk ends: Sat/VesteaPasului.cs)
                            var m = Misiunile.Cu(id);
                            if (Activa) linii.Add(($"În carte: {(m != null ? m.titlu : id)}", true));
                            Misiunile.Prinde(id);
                        }
                        break;
                    }
                    // a line of the road's journal: jurnal=<text> (no ";" in it: it parts the effects)
                    case "jurnal":
                        JurnalulDrumului.Scrie(kv.Value);
                        break;
                    case "primiti":
                        linii.Add(($"Primești {kv.Value}", true));
                        break;
                    // the food and the drink the rations are made of: obiect=paine:+2,apa:+1 (Sat/Ratia.cs)
                    case "obiect":
                        foreach (var o2 in kv.Value.Split(','))
                        {
                            var p = o2.Split(':');
                            var l = Ratia.Al(p[0].Trim());
                            if (p.Length < 2) continue;
                            if (l == null)
                            {
                                // a fight item, by its name (obiect=Pansament:+2)
                                string lupt = "obiect:" + p[0].Trim();
                                int cate = Mathf.RoundToInt(Numar(p[1].Trim()));
                                if (cate <= 0 || Rucsacul.Obiecte == null || !Rucsacul.Obiecte.obiecte.Any(x => x != null && x.nume == p[0].Trim())) continue;
                                int intra = Rucsacul.Primeste(lupt, cate);
                                if (intra > 0) linii.Add(($"+{intra} {p[0].Trim()}", true));
                                continue;
                            }
                            int n = Mathf.RoundToInt(Numar(p[1].Trim()));
                            int inainte = Ratia.Cate(l.id);
                            if (n > 0) Rucsacul.Primeste(l.id, n);   // as far as it fits; the rest waits
                            else Ratia.Adauga(l.id, n);
                            int d = Ratia.Cate(l.id) - inainte;
                            if (d != 0) linii.Add(($"{(d > 0 ? "+" : "−")}{Mathf.Abs(d)} {l.Cate(Mathf.Abs(d))}", d > 0));
                        }
                        break;
                    // everything the backpack holds of a kind, sold at so much each: vinde=blana:3 (the option asks for
                    // it with are=blana)
                    case "vinde":
                    {
                        var p = kv.Value.Split(':');
                        var l = Ratia.Al(p[0].Trim());
                        int cate = l != null ? Ratia.Cate(l.id) : 0;
                        if (p.Length < 2 || cate <= 0) break;
                        int bani = cate * Mathf.RoundToInt(Numar(p[1].Trim()));
                        Ratia.Adauga(l.id, -cate);
                        Grupul.Monede += bani;
                        linii.Add(($"−{cate} {l.nume}", false));
                        linii.Add(($"+{HartaSectorului.Cate(bani, "monedă", "monede")}", true));
                        break;
                    }
                    // how much one of the group trusts Vale: incredere=Fratele Elian:+1
                    case "incredere":
                    {
                        int dp = kv.Value.LastIndexOf(':');
                        if (dp <= 0) break;
                        string cineva = kv.Value.Substring(0, dp).Trim();
                        int cu = Mathf.RoundToInt(Numar(kv.Value.Substring(dp + 1).Trim())), avea = Grupul.IncredereaLui(cineva);
                        Grupul.CresteIncrederea(cineva, cu);
                        int d = Grupul.IncredereaLui(cineva) - avea;
                        // (at its most already, it is said so: else the choice seems to have done nothing)
                        if (d != 0 || cu > 0) linii.Add((d > 0 ? GrupulPeDrum.RandCrescut(cineva) : d < 0 ? GrupulPeDrum.RandScazut(cineva) : GrupulPeDrum.RandPlafon(cineva).TrimEnd('.'), d > 0));
                        break;
                    }
                    // food and drink given for a meal, whichever there is most of: merinde=2,1
                    case "merinde":
                    {
                        var c = Merinde(kv.Value);
                        Ratia.Da("mancare", c.mancare);
                        Ratia.Da("bautura", c.bautura);
                        linii.Add(($"−{HartaSectorului.Cate(c.mancare, "mâncare", "mâncări")}, −{HartaSectorului.Cate(c.bautura, "băutură", "băuturi")}", false));
                        break;
                    }
                    // who comes with the group: grup=+Roderick@satuc (as far as the hamlet), grup=-Roderick
                    case "grup":
                        foreach (var g in kv.Value.Split(','))
                        {
                            var s = g.Trim();
                            if (s.Length < 2) continue;
                            var bucati = s.Substring(1).Split('@');
                            string nume = bucati[0].Trim(), panaLa = bucati.Length > 1 ? bucati[1].Trim() : null;
                            // who comes and who stays is news: it goes in the journal too, to be found again (Vale
                            // alone says "with me", with someone beside him already, "with us")
                            string cuCine = Grupul.Membri.Count > 1 ? "noi" : "mine";
                            if (s[0] == '+' && Grupul.Adauga(nume, panaLa))
                            {
                                string vine = $"{nume} vine cu {cuCine}{(panaLa == "satuc" ? " până la sătuc" : "")}";
                                linii.Add((vine, true));
                                JurnalulDrumului.Scrie(vine + ".");
                            }
                            else if (s[0] == '-' && Grupul.Scoate(nume))
                            {
                                linii.Add(($"{nume} rămâne în sat", false));
                                // what the player gave him to wear is back in the backpack (Echipamentul): said, not silent
                                var lasate = Echipamentul.CeALasat(nume);
                                string ceLasa = lasate.Count > 0 ? $"Lasă în rucsac: {string.Join(", ", lasate.Select(x => x.nume))}" : null;
                                if (ceLasa != null) linii.Add((ceLasa, true));
                                JurnalulDrumului.Scrie($"{nume} rămâne în sat." + (ceLasa != null ? $" {ceLasa}." : ""));
                            }
                        }
                        break;
                }
            }
            return linii;
        }

        /// <summary>
        /// A fight on the road: the group (as it is, with its wounds) against the enemies named ("Lup cenușiu*3"), in the
        /// fight's scene of the land it walks through; afterwards back to <paramref name="revenire"/>, the walk going on.
        /// </summary>
        /// <summary>The fight is the night's: wolves on the camp (asked by the author). Afterwards it is dawn.</summary>
        [Uitat("of the fight under way")] static bool s_Noaptea;

        /// <summary>Wolves on the camp at night: <paramref name="surprinsi"/> when nobody kept watch (no time to take their
        /// places: they stand in the order of the march). Back to <paramref name="revenire"/> at dawn.</summary>
        public static bool LuptaDeNoapte(int lupi, bool surprinsi, string revenire, string teren = null)
        {
            s_Noaptea = true;
            s_Surprinsi = surprinsi;
            var mz = TimpSat.Momentul;
            float acum = mz != null ? mz.OraTotalaTinta : 19f;
            s_ZoriNoptii = ZoriDupa(acum);   // by the evening of the camp, however long the fight lasts
            if (Lupta($"Lup cenușiu*{Mathf.Max(1, lupi)}", revenire, teren))
            {
                // in the night's light, not the camp's dusk (the same day: the journal writes it on the evening's date)
                MomentulZilei.OraCeruta = Mathf.Max(acum, Mathf.Floor(acum / 24f) * 24f + UrmariLupta.OraLupilor);
                return true;
            }
            s_Noaptea = s_Surprinsi = false;
            return false;
        }

        [Uitat("of the fight under way")] static bool s_Surprinsi;
        [Uitat("of the fight under way")] static float s_ZoriNoptii;

        /// <summary>The sign set by a victory, and what is said after it, either way (the garrison at the bridge).</summary>
        [Uitat("of the fight under way")] static string s_SemnVictorie, s_TextVictorie, s_TextInfrangere;

        /// <summary>Whom the fight is with, for the journal and the page ("3 lupi cenușii", "garnizoana de la pod"), and
        /// what it gives when won.</summary>
        [Uitat("of the fight under way")] static string s_CuCine;
        [Uitat("of the fight under way")] static Prada.Ce s_Prada;

        /// <summary>A fight at the garrison's bridge (HartaSectorului.LaBariera): how it was begun.</summary>
        public class LaPod
        {
            /// <summary>By night: those in the palisade sleep, and ours, who have not slept, aim worse.</summary>
            public bool noaptea;
            /// <summary>The barrier had fallen in an earlier fight: only those in the palisade are left, and they are awake.</summary>
            public bool rupta;
        }

        [Uitat("of the fight under way")] static LaPod s_Pod;

        /// <summary>
        /// The sheets of one wave. A name can have several looks (the common orc has three sheets, all „Orc”): those of one
        /// name get them in turn, by their places, each wave starting from another one, so two alike never start side by
        /// side (proposed by Claude). <paramref name="nrVal"/>: 0 the first wave, 1 the second (the palisade).
        /// </summary>
        public static List<(FisaLuptator fisa, int loc)> Fisele(List<(string nume, int loc)> val, int nrVal, List<FisaLuptator> toti)
        {
            var ale = new FisaLuptator[val.Count];
            foreach (var g in Enumerable.Range(0, val.Count).GroupBy(i => val[i].nume))
            {
                var feluri = toti.FindAll(f => f != null && f.nume == g.Key);
                if (feluri.Count == 0) continue;
                int k = 0;
                foreach (int i in g.OrderBy(i => val[i].loc))
                    ale[i] = feluri[(k++ + 2 * nrVal) % feluri.Count];
            }
            return val.Select((x, i) => (fisa: ale[i], x.loc)).Where(x => x.fisa != null).ToList();
        }

        public static bool Lupta(string cine, string revenire, string teren = null, string semnVictorie = null,
                                 string textVictorie = null, string textInfrangere = null, string cuCine = null,
                                 Prada.Ce prada = null, LaPod pod = null)
        {
            string aduse = s_PradaCeruta;
            s_PradaCeruta = null;   // (this fight's, or nobody's)
            var lista = ListaLuptatori.Incarca();
            if (lista == null) return false;
            var valuri = Inamicii.Citeste(cine)
                .Select((val, v) => Fisele(val, v + (pod != null && pod.rupta ? 1 : 0), lista.inamici))
                .Where(val => val.Count > 0).ToList();
            if (valuri.Count > 1 && pod == null) Debug.LogError($"Foes in waves are written only for the garrison's bridge (TextePod): the others of \"{cine}\" stay home.");
            var inamici = valuri.SelectMany(val => val).Select(x => x.fisa).ToList();
            var aliati = Grupul.Membri.Where(m => m.Viu && m.fisa != null).Select(m => m.fisa).ToList();
            if (inamici.Count == 0 || aliati.Count == 0) return false;
            string unde = teren ?? Teren;
            string scena = unde != null && Lupte.TryGetValue(unde, out var s) ? s : Lupte.Values.FirstOrDefault();
            if (scena == null) return false;
            s_SemnVictorie = semnVictorie;
            s_TextVictorie = textVictorie;
            s_TextInfrangere = textInfrangere;
            s_CuCine = cuCine ?? UrmariLupta.CuCine(inamici);
            s_Prada = prada ?? Cu(Prada.DeLa(inamici), aduse);
            s_Pod = pod;
            LuptaPeRunde.UitaDrumul();        // nothing left of another one (a lesson left through F2)
            LectiaLuiRoderick.TineMinte();    // what he has learned, before the places are chosen
            AsezareLupta.Cerut = (aliati, valuri[0].Select(x => x.fisa).ToList());
            // each from where he was put last, or else from a place he can fight from; caught asleep, in the order of the march,
            // the group's own (decided by the author: whom a fight surprises can't take his place; the order, proposed by Claude)
            AsezareLupta.CerutLocuri = s_Surprinsi ? null : LocurileGrupului.Pentru(aliati);
            AsezareLupta.CerutLocuriInamici = valuri[0].Select(x => x.loc).ToArray();
            if (valuri.Count > 1 && pod != null)
            {
                LuptaPeRunde.Valuri = TextePod.Valuri(pod.noaptea, BarieraCade);
                LuptaPeRunde.Valuri.urmeaza.AddRange(valuri.Skip(1));
            }
            AsezareLupta.Stare = f =>
            {
                var m = Grupul.Membri.FirstOrDefault(x => x.fisa == f);
                return m != null ? (m.viata, m.armura, m.ArmuraMax) : ((int, int, int)?)null;
            };
            // what last night's camp left on them: ready, courage, sharpened blades, tiredness, wounds carried
            bool fiare = inamici.Any(i => k_Fiare.Contains(i.nume));
            bool noaptea = s_Noaptea, surprinsi = s_Surprinsi;
            LuptaPeRunde.CuAsezare = !surprinsi;   // the player puts them on their places first, unless they are caught asleep (decided by the author)
            AsezareLupta.Pregatit = (f, l) =>
            {
                var m = Grupul.Membri.FirstOrDefault(x => x.fisa == f);
                if (m == null) return;
                if (noaptea) TreburiTabara.LaLuptaDeNoapte(m, l, surprinsi);   // tonight's watch, not last night's
                else TreburiTabara.LaLupta(m, l, fiare);
                if (pod != null && pod.noaptea) l.PuneDePeDrum(TreburiTabara.Obosit("din noaptea nedormită"));   // a night attack: nobody has slept (who is tired already is not tired twice)
            };
            LuptaPeRunde.LaSfarsit = DupaLupta;
            LuptaPeRunde.PretulFugii = (noaptea
                ? $"Fiecare pierde {UrmariLupta.FugaViata} viață{(Grupul.Ratii > 0 ? $", iar în tabără rămâne {HartaSectorului.Cate(UrmariLupta.FugaRatiiNoaptea, "rație", "rații")}" : "")}."
                : $"Pierzi {HartaSectorului.Cate(UrmariLupta.FugaOre, "oră", "ore")}, iar fiecare om pierde {UrmariLupta.FugaViata} viață.") + " Rănile de acum rămân.";
            LuptaPeRunde.PretulFugiiScurt = (noaptea
                ? $"−{UrmariLupta.FugaViata} viață fiecăruia" + (Grupul.Ratii > 0 ? $", −{HartaSectorului.Cate(UrmariLupta.FugaRatiiNoaptea, "rație", "rații")}" : "")
                : $"−{HartaSectorului.Cate(UrmariLupta.FugaOre, "oră", "ore")}, −{UrmariLupta.FugaViata} viață fiecăruia");
            if (!Povestea.Are(k_SemnPregatire)) LuptaPeRunde.PrimaPregatire = PrimaPregatire;
            LuptaPeRunde.FaraFuga = noaptea && surprinsi ? "Lupii ne-au prins dormind. În prima rundă nu avem pe unde fugi." : null;
            s_Revenire = revenire;
            Incarca(scena);
            return true;
        }

        // the first heavy blow a foe makes ready in the game, wherever it comes: said once (the words, proposed by Claude)
        const string k_SemnPregatire = "vazut_lovitura_pregatita";

        static (string, string, string) PrimaPregatire()
        {
            Povestea.Pune(k_SemnPregatire);
            return ("Lovitură pregătită", "Vine abia la tura lui următoare, peste cei cu inel roșu. Până atunci îi poți muta sau apăra.\n<i>O amână „Lovitura cu scutul” a lui Vale. O strică „Lumina orbitoare” a Fratelui Elian.</i>", "Mai departe");
        }

        // at the bridge, those at the barrier are down: what fell stays fallen, however the fight goes on, and what they had
        // is taken at once (the potion serves in the respite). The loot's line, for what is said then
        static string BarieraCade()
        {
            Povestea.Pune(TextePod.SemnBariera);
            var luat = Prada.Da(Prada.Bariera);
            JurnalulDrumului.Scrie($"{TextePod.JurnalBariera} Prada: {luat.Vorbe}.");
            return $"Prada: {string.Join(" · ", luat.lucruri.Select(x => x.text))}" + (luat.incape ? "" : "\nNu încape tot în rucsac: hotărăști după luptă ce lași.");
        }

        /// <summary>
        /// The fight on the road is over: what follows from it is done now, while its page is on the screen (so the page
        /// says what really happened), and the page's button goes back to the walk. Won: the loot. Fled: hours and health
        /// lost, the walk goes on from the same place. Gone back between two waves (at the bridge): only the hours. Beaten: a
        /// retreat with losses (chosen by the author): at dawn the group wakes at the last place it camped at (at the bridge,
        /// on its own bank), at half of its health. Numbers: UrmariLupta.
        /// </summary>
        static void DupaLupta(RaportLupta r, List<InLupta> aliati)
        {
            bool noaptea = s_Noaptea, victorie = r.fel == SfarsitLupta.Victorie, fuga = r.fel == SfarsitLupta.Fuga, invinsi = r.fel == SfarsitLupta.Infrangere;
            s_Noaptea = s_Surprinsi = false;
            var mz = TimpSat.Momentul;
            float acum = mz != null ? mz.OraTotalaTinta : 12f;
            Etapa.Lupta(s_CuCine, r.fel, aliati.Where(l => l.aCazut || !l.Viu).Select(l => l.Nume));
            // the wounds stay
            foreach (var l in aliati)
            {
                var m = Grupul.Membri.FirstOrDefault(x => x.fisa == l.fisa);
                if (m == null) continue;
                m.viata = Mathf.Max(1, l.viata - (fuga ? UrmariLupta.FugaViata : 0));
                m.armura = Mathf.Max(0, l.armura);
                if (invinsi)
                {
                    m.viata = UrmariLupta.DupaInfrangere(m.viata, m.ViataMax);
                    m.armura = UrmariLupta.DupaInfrangere(m.armura, m.ArmuraMax);
                }
                if (l.pansat) m.noptiSangerare = 0;
                // bleeding or poison got in this fight and still on him when it ends: he carries it for a couple of nights
                // (the one he came with only goes on passing: a fight does not start its nights again)
                if (l.RanitAici(Efect.Sangerare)) m.noptiSangerare = Mathf.Max(m.noptiSangerare, TreburiTabara.NoptiRanaUrata);
                if (l.RanitAici(Efect.Otrava)) m.noptiOtrava = Mathf.Max(m.noptiOtrava, TreburiTabara.NoptiRanaUrata);
                // he fell in it, raised or not: a heavy wound (its nights start again)
                if (l.aCazut || !l.Viu) m.noptiRanaGrea = TreburiTabara.NoptiRanaGrea;
                m.ArataRanile();
            }

            float ora = acum;   // when the walk goes on
            string tinut = LuptaPeRunde.CatATinut(r);
            if (victorie)
            {
                r.text = $"Am învins {s_CuCine}. {(r.fugiti.Count == 0 ? "" : r.inamici == 1 ? "A luat-o la fugă. " : "Ultimul a luat-o la fugă. ")}{tinut}";
                var luat = Prada.Da(Prada.Fara(s_Prada, r.fugiti));   // as far as it fits; the rest waits ("N-ai loc pentru…")
                r.prada.AddRange(luat.lucruri);
                if (!luat.incape) r.notaPrada = "Nu încape tot în rucsac. Hotărăști îndată ce lași.";
                string prada = luat.lucruri.Count > 0 ? $" Prada: {luat.Vorbe}." : "";   // (not "am luat": some of it may be left there)
                if (noaptea)
                {
                    ora = s_ZoriNoptii;
                    r.text += "\nRestul nopții a trecut liniștit, iar acum se luminează de ziuă.";
                    JurnalulDrumului.Scrie($"Noaptea, {s_CuCine} ne-au atacat tabăra. I-am alungat.{prada}");
                }
                else
                {
                    if (s_TextVictorie != null) Rezultat = s_TextVictorie;   // a scene of its own, told on the map
                    else r.text += " Drumul e liber.";
                    JurnalulDrumului.Scrie(s_Pod != null ? $"{TextePod.JurnalVictorie} Din palisadă am strâns {luat.Vorbe}." : $"Am învins {s_CuCine}.{prada}");
                    if (!string.IsNullOrEmpty(s_SemnVictorie)) Povestea.Pune(s_SemnVictorie);
                    Povestea.Pune(SemnVictorieAzi);
                    if (s_Pod != null)
                    {
                        Povestea.Pune(TextePod.SemnSteag);
                        Etapa.Deschis(TextePod.DrumDeschis);
                    }
                }
            }
            else if (r.fel == SfarsitLupta.Retragere)
            {
                ora = acum + UrmariLupta.FugaOre;
                r.pierderi.Add($"−{HartaSectorului.Cate(UrmariLupta.FugaOre, "oră", "ore")}");
                r.text = $"{TextePod.Retragere} {tinut}";
                JurnalulDrumului.Scrie(TextePod.JurnalRetragere);
            }
            else if (fuga)
            {
                r.pierderi.Add($"−{UrmariLupta.FugaViata} viață fiecăruia");
                if (noaptea)
                {
                    ora = s_ZoriNoptii;
                    int lasate = Mathf.Min(UrmariLupta.FugaRatiiNoaptea, Grupul.Ratii);
                    Grupul.Ratii -= lasate;
                    if (lasate > 0) r.pierderi.Add($"−{HartaSectorului.Cate(lasate, "rație", "rații")}");
                    r.text = $"Am fugit prin întuneric și ne-am strâns abia în zori. {tinut}";
                    JurnalulDrumului.Scrie($"Noaptea, {s_CuCine} ne-au atacat tabăra. Am fugit și ne-am strâns abia în zori.");
                }
                else
                {
                    ora = acum + UrmariLupta.FugaOre;
                    string ore = HartaSectorului.Cate(UrmariLupta.FugaOre, "oră", "ore");
                    r.pierderi.Insert(0, $"−{ore}{(Activa ? " de drum" : "")}");
                    r.text = $"Am scăpat din luptă, dar am pierdut timp.{(Activa ? "" : " Suntem tot pe malul nostru.")} {tinut}";
                    JurnalulDrumului.Scrie($"Am fugit din lupta cu {s_CuCine} și am pierdut {ore}.");
                }
            }
            else
            {
                Mars = false;   // (they wake at dawn, further back: the evenings count again)
                int ratii = Mathf.Min(UrmariLupta.InfrangereRatii, Grupul.Ratii), monede = Mathf.Min(UrmariLupta.InfrangereMonede, Grupul.Monede);
                Grupul.Ratii -= ratii;
                Grupul.Monede -= monede;
                var pierdut = new List<string>();
                if (ratii > 0) pierdut.Add(HartaSectorului.Cate(ratii, "rație", "rații"));
                if (monede > 0) pierdut.Add(HartaSectorului.Cate(monede, "monedă", "monede"));
                r.pierderi.AddRange(pierdut.Select(x => "−" + x));
                string pierderi = pierdut.Count > 0 ? $" Am pierdut {string.Join(" și ", pierdut)}." : "";
                ora = noaptea ? s_ZoriNoptii : ZoriDupa(acum);
                string unde;
                if (noaptea) unde = "Ne-am trezit în zori, în tabăra risipită.";
                else if (Plan == null) unde = "Ne-am trezit în zori, pe malul nostru.";
                else
                {
                    // back to the last night's camp (none yet: where the way began), and the night goes by there: a stop of
                    // the way too, so the days of the walk stay counted right
                    bool tabara = Popas > 0 && Plan.popasuri[Popas - 1] > 0.001f;   // (a stop at 0 is an earlier defeat's, no camp)
                    float inapoi = tabara ? Plan.popasuri[Popas - 1] : 0f;
                    unde = tabara ? "Ne-am trezit în zori, la ultimul loc de tabără." : "Ne-am trezit în zori, acolo de unde am pornit.";
                    if (Mers - inapoi > 0.5f) r.pierderi.Add($"înapoi cu {HartaSectorului.Cate(Mathf.RoundToInt(Mers - inapoi), "oră", "ore")} de drum");
                    Mers = inapoi;
                    Plan.popasuri.Insert(Popas, inapoi);
                    Popas++;
                }
                r.text = (s_TextInfrangere ?? (s_Pod != null ? TextePod.Infrangere(Povestea.Are(TextePod.SemnBariera)) : $"Am căzut cu toții, dar am scăpat cu viață. {unde}")) + "\n" + UrmariLupta.RaniLegate;
                JurnalulDrumului.Scrie((s_Pod != null ? TextePod.JurnalInfrangere
                    : noaptea ? $"Noaptea, {s_CuCine} ne-au atacat tabăra și ne-au risipit." : $"Ne-am luptat cu {s_CuCine} și am fost învinși.") + pierderi, rau: true);
            }
            // the tea made for the morning after the wolves
            if (noaptea && r.fel != SfarsitLupta.Infrangere && TreburiTabara.CeaiulDeDimineata()) r.text += " Am băut cu toții ceaiul de mușețel.";
            // he left Baum without Roderick's lesson: the first fight won teaches him the blow
            string invatat = victorie ? LectiaLuiRoderick.DupaVictorie() : null;
            if (invatat != null)
            {
                invatat += $"\n<i>{LectiaLuiRoderick.Invatat}</i>";
                Rezultat = Rezultat != null ? Rezultat + "\n\n" + invatat : invatat;
            }
            // it is dawn, or the bridge has fallen, or only its barrier: a moment to keep, once back on the map or the road (with
            // this news still to be read)
            if (noaptea || r.fel == SfarsitLupta.Infrangere) Salvare.Cere("dawn after a fight");
            else if (r.fel == SfarsitLupta.Retragere) Salvare.Cere("back from the bridge, its barrier down");
            else if (victorie && !string.IsNullOrEmpty(s_SemnVictorie)) Salvare.Cere("won: " + s_SemnVictorie);

            foreach (var o in r.oameni)
            {
                var m = Grupul.Membri.FirstOrDefault(x => x.fisa == o.fisa);
                if (m == null) continue;
                o.viata = m.viata;
                o.armura = m.armura;
                o.sangereaza = m.noptiSangerare > 0;
                o.otravit = m.noptiOtrava > 0;
                o.ranaGrea = m.noptiRanaGrea > 0;
            }
            if (r.oameni.Exists(o => o.ranaGrea)) r.notaGrup = TreburiTabara.CeERanaGrea;
            r.buton = "Mai departe";
            r.apoi = () => InapoiDinLupta(ora);
        }

        // the page was read: back to the map or the road, at the hour the walk goes on
        static void InapoiDinLupta(float ora)
        {
            LuptaPeRunde.UitaDrumul();
            s_SemnVictorie = s_TextVictorie = s_TextInfrangere = s_CuCine = null;
            s_Prada = null;
            s_Pod = null;
            string spre = s_Revenire;
            if (spre == ScenaHartii) SatNavigare.Cerut = "sector";
            else if (ScenaDrumului != null) spre = ScenaDrumului;   // seen up close, further back the land may be another
            Incarca(spre);
            MomentulZilei.OraCeruta = ora;
            Reprogrameaza(ora);
        }
    }
}
