using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The group outside the fight (interfata_actul2.md: now the whole group counts, not only Vale): who is in it, with
    /// their health, armour and states as they are now, the rations (one a day for each, decided by the author), the
    /// coins, and how many days the orcs' convoy still has to Altaris (proposed by Claude). It starts with Vale alone:
    /// Elian and Finn go with him for sure, but join at the end of their talks (Surse/Baum/dialoguri.txt), and without
    /// them he doesn't set out from Baum (Sat/HartaSectorului). The player chooses who else (decided by the author, 19
    /// December 2026): Roderick and Bram may come only as far as the hamlet, then go back to guard Baum (PROVISIONAL);
    /// Kaia has left for the Wardens. The rations are made in Baum from the inventory (Sat/Ratia.cs), so the group starts
    /// with none. PROVISIONAL: rested, 12 coins (42 before, for the bridge's toll that is no more), the convoy about 60
    /// days away on day 1 (jocul_nou.md, „Socoteala zilelor”).
    /// </summary>
    public static class Grupul
    {
        public class Membru
        {
            public FisaLuptator fisa;
            public int viata;

            // the armour as it is now; how much was broken off beyond it, when a piece was taken off with it broken
            // (put back on, it doesn't come back whole)
            int m_Armura, m_ArmuraLipsa;

            public int armura
            {
                get => m_Armura;
                set
                {
                    if (value != m_Armura) m_ArmuraLipsa = 0;
                    m_Armura = value;
                }
            }

            /// <summary>His most armour has changed by <paramref name="cat"/> (a piece put on or taken off, the armour
            /// improved): what he has now changes by as much, and what was broken stays broken.</summary>
            public void SchimbaArmura(int cat)
            {
                if (cat == 0) return;
                int a = (m_Armura > 0 ? m_Armura : -m_ArmuraLipsa) + cat;
                m_Armura = Mathf.Clamp(a, 0, Mathf.Max(0, ArmuraMax));
                m_ArmuraLipsa = Mathf.Max(0, -a);
            }

            public readonly List<Efect> stari = new List<Efect>();

            /// <summary>Tired (a night on watch): worse aim in the next day's fights, until he rests.</summary>
            public bool obosit;

            /// <summary>What tired him last (said in a fight's panel; it means something only while he is tired).</summary>
            public Oboseala obositDe;

            public void Oboseste(Oboseala de)
            {
                obosit = true;
                obositDe = de;
            }

            /// <summary>The last day on which the tiredness stays whatever he does (a march after dark: the whole of the
            /// next day; sleeping on arrival doesn't take it away). 0 = none.</summary>
            public int obositPanaInZiua;

            /// <summary>How many nights in a row he has gone to sleep hungry (0 = he has eaten). What each night costs:
            /// Sat/TreburiTabara.</summary>
            public int noptiFlamand;

            /// <summary>He has rested and wakes on day <paramref name="ziua"/>: the tiredness goes, but for that of last
            /// evening's march.</summary>
            public void Odihnit(int ziua) => obosit = obositPanaInZiua >= ziua;

            /// <summary>A whole night in a bed, in a village, waking on day <paramref name="ziua"/>: the health, the
            /// armour and the wounds carried are as new (the author agreed, 23 December 2026), and he has eaten.</summary>
            public void DormitInSat(int ziua)
            {
                viata = ViataMax;
                armura = Mathf.Max(armura, ArmuraMax);
                noptiSangerare = noptiOtrava = noptiRanaGrea = noptiFlamand = 0;
                Odihnit(ziua);
                ArataRanile();
            }

            /// <summary>Bleeding or poison carried out of a fight: for how many more nights (0 = none). Each night it
            /// takes a little health, until it passes or Elian's chamomile tea takes it away.</summary>
            public int noptiSangerare, noptiOtrava;

            /// <summary>A heavy wound: he fell in a fight, raised in it or not (accepted by the author, 23 December 2026). For how
            /// many more nights (0 = none); until then he aims worse and keeps no watch. Elian's Oblojirea closes it
            /// sooner, or a night in a bed.</summary>
            public int noptiRanaGrea;

            /// <summary>Puts the bleeding and the poison carried into <see cref="stari"/> (the face shows them).</summary>
            public void ArataRanile()
            {
                stari.RemoveAll(e => e == Efect.Sangerare || e == Efect.Otrava);
                if (noptiSangerare > 0) stari.Add(Efect.Sangerare);
                if (noptiOtrava > 0) stari.Add(Efect.Otrava);
            }

            public int ViataMax => fisa != null ? fisa.viata : 1;

            /// <summary>The most armour he can have: his own, with its level, and what the pieces he wears add. The same
            /// number in the windows and in the fight.</summary>
            public int ArmuraMax => fisa != null ? fisa.ArmuraCuNivel + (ArmuraDinEchipament?.Invoke(this) ?? 0) : 0;
            public bool Viu => viata > 0;

            /// <summary>Health and armour as parts of the ring, as in the fight (InLupta.Parti).</summary>
            public (float viata, float armura) Parti()
            {
                float tot = ViataMax + Mathf.Max(ArmuraMax, armura);
                return tot <= 0f ? (0f, 0f) : (viata / tot, armura / tot);
            }
        }

        /// <summary>What tires one: a night on watch, hunger, the march after dark.</summary>
        public enum Oboseala { Straja, Foame, Mars, Drum }

        /// <summary>The armour someone's pieces add (set by Sat/Echipamentul; this side knows nothing of the gear).</summary>
        public static System.Func<Membru, int> ArmuraDinEchipament;

        /// <summary>Who is in the group when the game begins.</summary>
        static readonly string[] k_Cine = { "Vale" };

        /// <summary>Those who go for sure (decided by the author), in the order they stand in the group whenever each of
        /// them joins (the one who leads first); the others come after them, as they join.</summary>
        static readonly string[] k_Siguri = { "Vale", "Fratele Elian", "Finn" };

        /// <summary>For how many people a way is counted before it begins (the rations it asks for): those who go for sure
        /// are counted even before they have said they come.</summary>
        public static int LaDrum => Membri.Count + k_Siguri.Count(n => !InGrup(n));

        /// <summary>The most in a group (decided by the author).</summary>
        public const int Maxim = 6;

        [Salvat] static List<Membru> s_Membri;

        /// <summary>Who came only as far as a place, and goes back from it (Roderick and Bram: to the hamlet).</summary>
        [Salvat] static readonly Dictionary<string, string> s_PanaLa = new Dictionary<string, string>();

        public static bool InGrup(string nume) => Membri.Any(m => m.fisa != null && m.fisa.nume == nume);

        /// <summary>Takes someone into the group (by his fighter's name), as far as <paramref name="panaLa"/> (a place's
        /// id; null = all the way). False = he isn't one who can join, or the group is full.</summary>
        public static bool Adauga(string nume, string panaLa = null)
        {
            if (InGrup(nume) || Membri.Count >= Maxim) return false;
            var f = ListaLuptatori.Incarca()?.aliati.Find(x => x != null && x.nume == nume);
            if (f == null) return false;
            s_Membri.Insert(LoculLui(nume), Nou(f));
            if (!string.IsNullOrEmpty(panaLa)) s_PanaLa[nume] = panaLa;
            return true;
        }

        // where someone who joins now stands: the three of k_Siguri in their order, before everyone else
        static int LoculLui(string nume)
        {
            int Rang(string n) => System.Array.IndexOf(k_Siguri, n) is var i && i >= 0 ? i : k_Siguri.Length;
            int loc = s_Membri.FindIndex(m => Rang(m.fisa.nume) > Rang(nume));
            return loc < 0 ? s_Membri.Count : loc;
        }

        static Membru Nou(FisaLuptator f)
        {
            var m = new Membru { fisa = f, viata = f.viata };
            m.armura = m.ArmuraMax;
            return m;
        }

        /// <summary>Someone leaves the group, whichever way (he stays in the village, he came only this far): told just
        /// before he is off the list. The gear the player gave him to wear goes back to the backpack then
        /// (Sat/Echipamentul listens; this side knows nothing of the gear).</summary>
        public static event System.Action<Membru> LaPlecare;

        public static bool Scoate(string nume)
        {
            s_PanaLa.Remove(nume);
            if (!(Membri is List<Membru> l)) return false;
            foreach (var m in l.FindAll(x => x.fisa != null && x.fisa.nume == nume)) LaPlecare?.Invoke(m);
            return l.RemoveAll(m => m.fisa != null && m.fisa.nume == nume) > 0;
        }

        /// <summary>The group has got to a place: who came only this far leaves it (their names).</summary>
        public static List<string> LaSosire(string loc)
        {
            var pleaca = s_PanaLa.Where(kv => kv.Value == loc).Select(kv => kv.Key).ToList();
            foreach (var n in pleaca) Scoate(n);
            return pleaca;
        }

        /// <summary>Where someone goes back from (null = he goes all the way).</summary>
        public static string PanaUnde(string nume) => s_PanaLa.TryGetValue(nume, out var l) ? l : null;

        /// <summary>How much each one trusts Vale, 0..5 (PROVISIONAL, proposed by Claude, until Act 1's trust is carried
        /// over). Everyone starts at the same: what trust opens is won on the road (Sat/GrupulPeDrum).</summary>
        [Salvat] public static readonly Dictionary<string, int> Incredere = new Dictionary<string, int>();
        public const int IncredereMax = 5;
        const int k_IncredereLaInceput = 2;

        public static int IncredereaLui(string nume) => Incredere.TryGetValue(nume, out var v) ? v : k_IncredereLaInceput;

        /// <summary>Trust given by the story (a talk, a promise kept): not counted against the stage's most.</summary>
        public static void CresteIncrederea(string nume, int cat) => Incredere[nume] = Mathf.Clamp(IncredereaLui(nume) + cat, 0, IncredereMax);

        /// <summary>The most one's trust rises on a stage (the way between two villages) from what the road itself gives:
        /// his counsel followed, a talk at the fire, Roderick's story. PROVISIONAL (proposed by Claude).</summary>
        public const int IncrederePeEtapa = 3;

        [Salvat] static readonly Dictionary<string, int> s_CrescutEtapa = new Dictionary<string, int>();
        [Salvat] static readonly HashSet<string> s_SfatAscultat = new HashSet<string>();

        public static int CrescutPeEtapa(string nume) => s_CrescutEtapa.TryGetValue(nume, out var v) ? v : 0;

        /// <summary>The road can raise his trust no more: at the stage's most, or at 5 already.</summary>
        public static bool LaPlafon(string nume) => IncredereaLui(nume) >= IncredereMax || CrescutPeEtapa(nume) >= IncrederePeEtapa;

        /// <summary>+1 from the road; false = nothing rose (<see cref="LaPlafon"/>).</summary>
        public static bool CresteDeDrum(string nume)
        {
            if (LaPlafon(nume)) return false;
            s_CrescutEtapa[nume] = CrescutPeEtapa(nume) + 1;
            CresteIncrederea(nume, 1);
            return true;
        }

        /// <summary>His counsel has been followed on this stage: it brings trust once.</summary>
        public static bool SfatAscultat(string nume) => s_SfatAscultat.Contains(nume);

        /// <summary>His counsel is followed now: true the first time on this stage.</summary>
        public static bool AscultaSfatulLui(string nume) => s_SfatAscultat.Add(nume);

        /// <summary>The group has come to another village: what the road gives is counted anew.</summary>
        public static void EtapaNoua()
        {
            s_CrescutEtapa.Clear();
            s_SfatAscultat.Clear();
        }

        [Salvat] public static int Ratii = 0;
        [Salvat] public static int Monede = 12;

        /// <summary>The firewood carried, in armfuls: one burns each night at the camp (PROVISIONAL: 2 at the start).</summary>
        [Salvat] public static int Lemne = 2;
        public const int ZileConvoiLaStart = 60;

        /// <summary>The fight items the group carries, by name, once their number has changed in this game; before that,
        /// as many as the items' file gives at the start. The file itself (ObiecteGrup) only says what an item is: it is
        /// never written while playing.</summary>
        [Salvat] static readonly Dictionary<string, int> s_Obiecte = new Dictionary<string, int>();

        public static int CateObiecte(ObiecteGrup.Obiect o) => o == null ? 0 : s_Obiecte.TryGetValue(o.nume, out var n) ? n : o.cate;

        public static void PuneObiecte(ObiecteGrup.Obiect o, int cate)
        {
            if (o != null) s_Obiecte[o.nume] = Mathf.Max(0, cate);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput()
        {
            s_Membri = null;
            s_PanaLa.Clear();
            Incredere.Clear();
            s_CrescutEtapa.Clear();
            s_SfatAscultat.Clear();
            s_Obiecte.Clear();
            Ratii = 0;
            Monede = 12;
            Lemne = 2;
        }

        // Read from a save: one whose sheet is no longer in the game can't come along, and nobody has more health than his
        // sheet gives him now (its numbers may have changed since).
        [DupaIncarcare]
        static void DupaSalvare()
        {
            if (s_Membri == null) return;
            s_Membri.RemoveAll(m => m?.fisa == null);
            foreach (var m in s_Membri) m.viata = Mathf.Min(m.viata, m.ViataMax);
            if (s_Membri.Count == 0) s_Membri = null;   // (nobody left: as at the start)
        }

        public static IReadOnlyList<Membru> Membri
        {
            get
            {
                if (s_Membri != null) return s_Membri;
                s_Membri = new List<Membru>();
                var lista = ListaLuptatori.Incarca();
                if (lista == null) return s_Membri;
                foreach (var nume in k_Cine)
                {
                    var f = lista.aliati.Find(x => x != null && x.nume == nume);
                    if (f != null) s_Membri.Add(Nou(f));
                }
                return s_Membri;
            }
        }

        /// <summary>For how many days the rations last, one a day for each.</summary>
        public static int ZileRatii => Membri.Count == 0 ? 0 : Ratii / Membri.Count;

        /// <summary>About how many days the convoy still has to Altaris on day <paramref name="ziua"/> of the game: one less
        /// each day, and those the group's deeds have won (Sat.Convoiul).</summary>
        public static int ZileConvoi(int ziua) => Mathf.Max(0, ZileConvoiLaStart + Sat.Convoiul.ZileCastigate - (ziua - 1));
    }
}
