using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What the group says on the road (accepted by the author, 23 December 2026: lines that fit what happens, and talks
    /// between two that are remembered), from Assets/Resources/Drum/vorbe.txt, where the format is described. A talk between
    /// two is had once in the whole game, at most one a day; a line of one, once on a way; the sky's news, when the weather
    /// changes. ReplicileGrupului asks here what comes next. The lines are DRAFTS and the numbers PROVISIONAL (proposed by
    /// Claude).
    /// </summary>
    public static class VorbeleDrumului
    {
        class Vorba
        {
            public string id, cand, dupa, jurnal;
            public readonly List<(string cine, string text)> replici = new List<(string, string)>();
            public string Semn => "vorba:" + id;
        }

        const string k_Fisier = "Drum/vorbe";

        [Uitat("read from the file")] static List<Vorba> s_Vorbe;
        [Uitat("read from the file")] static List<(string cine, string cand, string text)> s_Replici;

        // the lines of a talk not read yet, the one on the screen (s_PeEcran) at their head: kept here, so that it goes on when the
        // map gives way to the road seen up close, or the other way round
        [Uitat("over before the camp, where the journey is saved")]
        static readonly Queue<(string cine, string text)> s_Rand = new Queue<(string, string)>();
        [Uitat("over before the camp, where the journey is saved")] static bool s_PeEcran;
        [Uitat("of the screen")] static string s_Singura;   // the line of one on the screen, or the last one

        [Salvat] static readonly HashSet<string> s_Spuse = new HashSet<string>();   // the lines of one said on this way
        [Salvat] static float s_DeLa;           // from how many hours of it a talk that follows nothing in particular may start (-1: not drawn yet)
        [Salvat] static int s_ZiuaVorbei;       // the day of the last talk between two
        [Salvat] static float s_Vestita;        // the rain already foretold (when it comes)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Vorbe = null;
            s_Replici = null;
            Taie();
            s_Spuse.Clear();
            s_DeLa = 0f;
            s_ZiuaVorbei = -1;
            s_Vestita = -1f;
        }

        static void Citeste()
        {
            if (s_Vorbe != null) return;
            s_Vorbe = new List<Vorba>();
            s_Replici = new List<(string, string, string)>();
            var t = Resources.Load<TextAsset>(k_Fisier);
            if (t == null)
            {
                Debug.LogWarning($"no Assets/Resources/{k_Fisier}.txt: the group is silent on the road");
                return;
            }
            foreach (var brut in t.text.Split('\n'))
            {
                var l = brut.Trim();
                int eq = l.IndexOf('=');
                if (l.Length == 0 || l[0] == '#') continue;
                var f = l.Substring(eq + 1).Split('|').Select(x => x.Trim()).ToArray();
                // (a wrong row is only left out: the file is made to be changed often, and the walk must not stop for it)
                switch (eq > 0 ? l.Substring(0, eq).Trim() : "")
                {
                    case "vorba" when f.Length > 3:
                        s_Vorbe.Add(new Vorba { id = f[0], cand = f[1], dupa = f[2], jurnal = f[3] });
                        break;
                    case "spune" when f.Length > 2 && s_Vorbe.Find(v => v.id == f[0]) is Vorba a:
                        a.replici.Add((f[1], f[2]));
                        break;
                    case "replica" when f.Length > 2:
                        s_Replici.Add((f[0], f[1], f[2]));
                        break;
                    default:
                        Debug.LogWarning("vorbe.txt, not understood: " + l);
                        break;
                }
            }
            s_Vorbe.RemoveAll(v => v.replici.Count == 0);
        }

        static void Taie()
        {
            s_Rand.Clear();
            s_PeEcran = false;
            s_Singura = null;
        }

        static Grupul.Membru Om(string nume) => Grupul.Membri.FirstOrDefault(m => m.Viu && m.fisa != null && m.fisa.nume == nume);

        /// <summary>A way begins (Calatoria.Porneste): a talk left in the middle is over. From a place, the lines of one may be
        /// said again and the first talk waits a few hours; another way taken on the road, <paramref name="mers"/> hours from
        /// where the last one began, only carries on.</summary>
        public static void DrumNou(bool dinDrum, float mers)
        {
            Taie();
            if (dinDrum)
            {
                if (s_DeLa > 0f) s_DeLa = Mathf.Max(0f, s_DeLa - mers);
                return;
            }
            s_Spuse.Clear();
            s_DeLa = -1f;
        }

        // ---------------------------------------------------------------- the moments

        static bool Oricand(string cand) => cand == "oricand" || cand == "pe_jos";

        // tied to something that has just happened, or is just ahead: it need not wait for its turn
        static bool Legata(string cand) => cand == "dupa_lupta" || cand == "aproape_pod" || cand.StartsWith("dupa=");

        /// <summary>Whether a moment of the file holds now. (The sky's own, ploaie_vine and the like, never do: they are said by
        /// <see cref="Vestea"/>.)</summary>
        static bool Tine(string cand)
        {
            switch (cand)
            {
                case "oricand": return true;
                case "pe_jos": return true;   // (step C5: not while they ride; and its own lines, "calare")
                case "dupa_lupta": return Povestea.AreAzi(Calatoria.SemnVictorieAzi);
                case "aproape_pod": return Calatoria.Plan.spre.id == "pod" && Calatoria.Plan.oreMers - Calatoria.Mers <= 6f && !Povestea.Are("pod_liber");
                case "flamanzi": return Grupul.Ratii + Ratia.CateSePot < Grupul.Membri.Count;
                case "ceata": return VremeaDrumului.Acum == VremeaDrumului.Ceata;
                case "ploaie": return VremeaDrumului.Acum >= VremeaDrumului.Ploaie;
                case "dimineata": return TimpSat.Intre(TimpSat.Ora, 7f, 9f);
                case "apus": return TimpSat.Intre(TimpSat.Ora, 17f, 19f);
            }
            return cand.StartsWith("dupa=") && Povestea.AreAzi(Calatoria.SemnVazut(cand.Substring(5)));
        }

        // the evening at the fire ("diseară, la foc", "până la apus") is spoken of only when it finds them on the road: not on
        // the march through the dark, nor on the day they get there
        static readonly string[] k_DeSeara = { "apus", "diseară", "la noapte", "foc", "tabăra" };

        static bool SePotriveste(string text) => Calatoria.Popas < Calatoria.Plan.popasuri.Count
            || !k_DeSeara.Any(x => text.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0);

        // ---------------------------------------------------------------- a talk between two

        /// <summary>A talk is under way: a line of it is still to come, or the last one is still being read. (So is a line of one
        /// that is said only once: <see cref="DeAuzit"/>.)</summary>
        public static bool InSchimb => s_Rand.Count > 0;

        /// <summary>A line of one that must not be lost (the rain foretold, a word about the convoy: each is said only once): it goes as
        /// a talk does, so nothing opens over it.</summary>
        public static void DeAuzit(Grupul.Membru cine, string text) => s_Rand.Enqueue((cine.fisa.nume, text));

        /// <summary>For so many hours of walking such a line may last.</summary>
        public const float OreDeUna = 1.6f;

        /// <summary>For so many hours of walking a talk may last: nothing of the road's own may come in that time.</summary>
        const float k_OreDeVorba = 5f;

        /// <summary>Starts a talk that fits now (at most one a day, both of them in the group, never had before): of those that
        /// fit, one of the moment written first in the file. It is remembered at once: the sign "vorba:id", which any text can
        /// ask for, and a row in the journal.</summary>
        public static bool Incepe()
        {
            if (!Calatoria.Activa || s_ZiuaVorbei == Povestea.Azi || Calatoria.Plan.spre.id == "baum") return false;
            if (Calatoria.AjungeLaCeva(k_OreDeVorba)) return false;
            Citeste();
            if (s_DeLa < 0f) s_DeLa = Random.Range(4f, 10f);
            bool randul = Calatoria.Mers >= s_DeLa;
            var bune = new List<Vorba>();
            foreach (var v in s_Vorbe)
            {
                if (bune.Count > 0 && v.cand != bune[0].cand) continue;
                if (!randul && !Legata(v.cand)) continue;
                if (Povestea.Are(v.Semn) || v.dupa != "" && !Povestea.Are("vorba:" + v.dupa)) continue;
                if (!Tine(v.cand) || v.replici.Any(r => Om(r.cine) == null || !SePotriveste(r.text))) continue;
                bune.Add(v);
            }
            if (bune.Count == 0) return false;
            if (bune.Exists(v => v.dupa != "")) bune.RemoveAll(v => v.dupa == "");   // (what goes on from an older talk, first)
            Porneste(bune[Random.Range(0, bune.Count)]);
            return true;
        }

        static void Porneste(Vorba v)
        {
            foreach (var r in v.replici) s_Rand.Enqueue(r);
            Incredere(v);
            s_ZiuaVorbei = Povestea.Azi;
            s_DeLa = Calatoria.Mers + Random.Range(14f, 26f);
            Povestea.Pune(v.Semn);
            if (v.jurnal != "") JurnalulDrumului.Scrie(v.jurnal);
        }

        // the talks with Vale bring trust (accepted by the author, 23 December 2026): the first one with each of them, +1, said
        // under his face when the talk is over. (Step C4: Grupul.CresteDeDrum(cu) in place of the last condition and of
        // CresteIncrederea, GrupulPeDrum.RandIncredere(cu, true) for the text.)
        static void Incredere(Vorba v)
        {
            string cu = v.replici.Any(r => r.cine == "Vale") ? v.replici.Select(r => r.cine).FirstOrDefault(c => c != "Vale") : null;
            if (cu == null || Povestea.Are("apropiat:" + cu) || Grupul.IncredereaLui(cu) >= Grupul.IncredereMax) return;
            Povestea.Pune("apropiat:" + cu);
            Grupul.CresteIncrederea(cu, 1);
            s_Rand.Enqueue((cu, "<i>(încrederea crește)</i>"));
        }

        /// <summary>The next line of the talk under way, the one on the screen being read (false: it is over).</summary>
        public static bool Urmatoarea(out Grupul.Membru cine, out string text)
        {
            if (s_PeEcran) s_Rand.Dequeue();
            s_PeEcran = false;
            s_Singura = null;
            while (s_Rand.Count > 0)
            {
                var r = s_Rand.Peek();
                cine = Om(r.cine);
                text = r.text;
                if (cine != null) return s_PeEcran = true;
                s_Rand.Dequeue();
            }
            cine = null;
            text = null;
            return false;
        }

        /// <summary>The line on the screen went (a stop, an event, the other view): one of a talk is said again; a line of one that
        /// went before it could be <paramref name="citita"/> may come again on this way.</summary>
        public static void DinNou(bool citita)
        {
            s_PeEcran = false;
            if (!citita && s_Singura != null) s_Spuse.Remove(s_Singura);
            s_Singura = null;
        }

        // ---------------------------------------------------------------- lines of one

        /// <summary>The sky's news: a change that has just come and nobody foretold. (One that came while the group slept, fought or
        /// talked is an old story: nobody says it.) The rain a few hours away, told once, begins here too, but as a talk does
        /// (false then).</summary>
        public static bool Vestea(out Grupul.Membru cine, out string text)
        {
            cine = null;
            text = null;
            var vs = VremeaDrumului.Veste;
            VremeaDrumului.Veste = null;
            var mz = TimpSat.Momentul;
            if (mz == null || !Calatoria.Activa) return false;
            string cand = null;
            if (vs is var (era, vine, ora))
            {
                if (mz.OraTotala - ora < 1f && ora != s_Vestita)
                    cand = vine == VremeaDrumului.Ploaie ? (era == VremeaDrumului.Potop ? "potop_slabeste" : "ploaie_incepe")
                         : vine == VremeaDrumului.Senin ? (era == VremeaDrumului.Ceata ? "ceata_ridica" : "ploaie_sta") : null;
            }
            else if (VremeaDrumului.VinePloaia && s_Vestita != VremeaDrumului.Cand && !Calatoria.AjungeLaCeva(OreDeUna))
            {
                s_Vestita = VremeaDrumului.Cand;
                cand = "ploaie_vine";
            }
            if (cand == null) return false;
            Citeste();
            var cei = s_Replici.Where(r => r.cand == cand && Om(r.cine) != null).ToList();
            var noi = cei.Where(r => !s_Spuse.Contains(r.text)).ToList();   // one not heard yet on this way, while there is one
            if (noi.Count > 0) cei = noi;
            if (cei.Count == 0) return false;
            var ales = cand == "ploaie_vine" ? cei[0] : cei[Random.Range(0, cei.Count)];   // (the knee knows first)
            s_Spuse.Add(ales.text);
            s_Singura = null;
            if (cand == "ploaie_vine")
            {
                DeAuzit(Om(ales.cine), ales.text);
                return false;
            }
            cine = Om(ales.cine);
            text = ales.text;
            return true;
        }

        /// <summary>A line of one of the group, not said yet on this way: when one is tied to the moment (fog, rain, dusk, an
        /// empty bag, the bridge), six times in ten that one. When none is left, the group is silent.</summary>
        public static bool Replica(out Grupul.Membru cine, out string text)
        {
            cine = null;
            text = null;
            if (!Calatoria.Activa) return false;
            Citeste();
            var bune = s_Replici.Where(r => !s_Spuse.Contains(r.text) && Om(r.cine) != null && Tine(r.cand) && SePotriveste(r.text)).ToList();
            var aleClipei = bune.Where(r => !Oricand(r.cand)).ToList();
            var din = aleClipei.Count > 0 && (aleClipei.Count == bune.Count || Random.value < 0.6f) ? aleClipei : bune.Where(r => Oricand(r.cand)).ToList();
            if (din.Count == 0) return false;
            var ales = din[Random.Range(0, din.Count)];
            s_Spuse.Add(s_Singura = ales.text);
            cine = Om(ales.cine);
            text = ales.text;
            return true;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        /// <summary>Tests: this talk, now, whatever the moment (null: it began; else why not).</summary>
        public static string Cere(string id)
        {
            Citeste();
            var v = s_Vorbe.Find(x => x.id == id);
            if (v == null) return "no such talk; there are: " + string.Join(", ", s_Vorbe.Select(x => x.id));
            if (!Calatoria.Activa) return "nobody walks";
            string lipsa = v.replici.Select(r => r.cine).FirstOrDefault(c => Om(c) == null);
            if (lipsa != null) return lipsa + " is not in the group";
            Taie();
            Porneste(v);
            return null;
        }

        /// <summary>Tests: the first line of one of his that hangs on nothing.</summary>
        public static string UnaALui(string nume)
        {
            Citeste();
            return s_Replici.Where(r => r.cine == nume && Oricand(r.cand)).Select(r => r.text).FirstOrDefault();
        }
#endif
    }
}
