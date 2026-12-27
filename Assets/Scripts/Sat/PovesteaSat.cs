using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.Serialization;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What has happened so far in the story: signs set by the talks and the road ("vorbit_kaia", "ajuns_satuc", "cal"),
    /// read by the talks, the missions and the inventory (the saddles).
    /// </summary>
    public static class Povestea
    {
        [Salvat] static readonly HashSet<string> s_Semne = new HashSet<string>();

        /// <summary>The day each sign was last set on (the things done once a day: Miriam's bread, a day's work).</summary>
        [Salvat] static readonly Dictionary<string, int> s_Ziua = new Dictionary<string, int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Semne.Clear();
            s_Ziua.Clear();
        }

        public static bool Are(string semn) => !string.IsNullOrEmpty(semn) && s_Semne.Contains(semn.Trim());

        public static void Pune(string semn)
        {
            if (string.IsNullOrEmpty(semn)) return;
            s_Semne.Add(semn.Trim());
            s_Ziua[semn.Trim()] = Azi;
        }

        public static void Scoate(string semn)
        {
            if (string.IsNullOrEmpty(semn)) return;
            s_Semne.Remove(semn.Trim());
            s_Ziua.Remove(semn.Trim());
        }

        /// <summary>The game's day now (1 = the first); while the hours of a sleep pass, the day they end on.</summary>
        public static int Azi => TimpSat.Momentul != null ? TimpSat.Momentul.ZiuaTinta : 1;

        /// <summary>The sign was set today.</summary>
        public static bool AreAzi(string semn) => Are(semn) && s_Ziua.TryGetValue(semn.Trim(), out var z) && z == Azi;

        /// <summary>The day a sign was last set on (0 = it isn't set).</summary>
        public static int ZiuaLui(string semn) => Are(semn) && s_Ziua.TryGetValue(semn.Trim(), out var z) ? z : 0;

        public static IEnumerable<string> Semne => s_Semne;

        /// <summary>Whether what a talk or an option asks holds: "semn=a,b" (all set), "fara=c" (none set), "ora=21-5"
        /// (between those hours), "are=blana" (in the backpack); the other keys (rations, coins) are not this one's
        /// business.</summary>
        public static bool Indeplinite(string cere)
        {
            if (string.IsNullOrEmpty(cere)) return true;
            foreach (var bucata in cere.Split(';'))
            {
                int eq = bucata.IndexOf('=');
                if (eq <= 0) continue;
                string k = bucata.Substring(0, eq).Trim();
                var v = bucata.Substring(eq + 1).Split(',').Select(x => x.Trim()).Where(x => x != "");
                if (k == "semn" && !v.All(Are)) return false;
                if (k == "fara" && v.Any(Are)) return false;
                // once a day: set today / not yet today
                if (k == "azi" && !v.All(AreAzi)) return false;
                if (k == "fara_azi" && v.Any(AreAzi)) return false;
                // some days ago: zile=x:2 (set at least two days before today)
                if (k == "zile" && !v.All(x => x.Split(':') is var z && z.Length == 2 && Are(z[0]) && int.TryParse(z[1], out int n) && Azi - ZiuaLui(z[0]) >= n)) return false;
                // who is in the group
                if (k == "grup" && !v.All(Grupul.InGrup)) return false;
                if (k == "fara_grup" && v.Any(Grupul.InGrup)) return false;
                // what the backpack holds, at least one of each: are=blana (without it, the option isn't shown)
                if (k == "are" && !v.All(x => Rucsacul.Cate(x) > 0)) return false;
                if (k == "ora")
                {
                    var o = bucata.Substring(eq + 1).Split('-');
                    if (o.Length == 2 && float.TryParse(o[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float a)
                        && float.TryParse(o[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float b)
                        && !TimpSat.Intre(TimpSat.Ora, a, b)) return false;
                }
            }
            return true;
        }

        /// <summary>The signs of a mission step (comma-separated) are all set.</summary>
        public static bool Toate(string semne) =>
            !string.IsNullOrEmpty(semne) && semne.Split(',').Select(x => x.Trim()).Where(x => x != "").All(Are);
    }

    /// <summary>
    /// The talks with the people of a place and its missions (PROVISIONAL, proposed by Claude: the hamlet with horses):
    /// a click on someone who has something to say opens a talk, in the panel of the road's events, with its options;
    /// an option may lead to another talk, set signs, start a mission, cost or bring rations and coins. Read by
    /// Tools/unity/SatBuilder.cs from the files named in Surse/Baum/sat.txt (discutii=); the missions are ListaMisiuni.
    /// </summary>
    public class PovesteaSat : MonoBehaviour
    {
        [Serializable]
        public class Discutie
        {
            [Tooltip("Id-ul (pentru „apoi” din opțiuni).")]
            public string id;
            [Tooltip("Cu cine (personaj= sau loc= din vedere).")]
            public string cine;
            [Tooltip("Când: semn=a,b; fara=c (gol = oricând). Se deschide prima care ține.")]
            public string cere;
            public string titlu, text;
            [Tooltip("Cu ce chip o spune (portretul lui: trist, suparat...); gol = normal.")]
            public string emotie;
            public List<Calatoria.Optiune> optiuni = new List<Calatoria.Optiune>();
        }

        public List<Discutie> discutii = new List<Discutie>();

        // ---------------------------------------------------------------- the dialogues, as in Act 1

        /// <summary>Someone one talks with (Surse/Baum/dialoguri.txt, om=): the name, the question of "Ce mai faci?", the
        /// portraits (as in Act 1: one for each feeling).</summary>
        [Serializable]
        public class Om
        {
            public string id, nume, intrebare;
            [Tooltip("Al cui portret (gol = al lui); „-” = fără portret.")]
            public string portret;
            [Tooltip("Ultima alegere din meniu (gol = „La revedere.”; la locuri, „Pleacă”).")]
            public string iesire;
        }

        /// <summary>A line: who says it, with which feeling, and what it does when it is said.</summary>
        [Serializable]
        public class Replica
        {
            public string cine, emotie, text, efecte;
            [Tooltip("Un gând (al lui Vale): scris înclinat.")]
            public bool gand;
        }

        /// <summary>A choice under a line: what it needs, what it does, the branch it leads to (gol = the menu).</summary>
        [Serializable]
        public class Alegere
        {
            public string text, cere, efecte, spre;
            [Tooltip("Semnul misiunii, ca în Actul 1: nou (!), lucru (? gri), gata (? auriu).")]
            public string semn;
            public bool inchide;
        }

        /// <summary>A branch: lines one after another, then choices, another branch, the menu or the end.</summary>
        [Serializable]
        public class Ramura
        {
            public string id;
            public List<Replica> replici = new List<Replica>();
            public List<Alegere> alegeri = new List<Alegere>();
            [Tooltip("Ramura care urmează (gol = meniul).")]
            public string apoi;
            [Tooltip("Discuția se încheie aici, fără meniu.")]
            public bool sfarsit;
        }

        /// <summary>How a talk with someone starts (the first that holds; several branches = one of them at random).</summary>
        [Serializable]
        public class Start
        {
            public string cine, cere;
            public List<string> ramuri = new List<string>();
        }

        /// <summary>An answer to "Ce mai faci?" (one of them, the ones not heard yet first).</summary>
        [Serializable]
        public class Vorba
        {
            public string cine, cere, ramura;
        }

        /// <summary>A choice in someone's menu (a mission with its sign, a purchase, "come with us").</summary>
        [Serializable]
        public class Meniu
        {
            public string cine, text, cere, efecte, ramura, semn;
        }

        /// <summary>What someone sells or buys (marfa=, beside his talk): a row for each thing. The effect "magazin" of a
        /// choice opens them on the shop's plank (CufarulSat).</summary>
        [Serializable]
        public class Marfa
        {
            public string cine;
            [Tooltip("Ce: ratii, lemne, o merinde (paine, apa...) sau obiect:<numele unui obiect de luptă>.")]
            public string id;
            [Tooltip("Cât cere pe una (0 = n-o vinde); cât dă el pe una (0 = n-o cumpără).")]
            public int pret, da;
            public string cere;
            [Tooltip("Ce spune la întoarcere, dacă asta a fost ultima cumpărată sau vândută: o ramură sau chiar vorbele.")]
            public string vorba;
        }

        [Serializable]
        public class Portret
        {
            public string cine, emotie;
            [SerializeField, FormerlySerializedAs("imagine")] Sprite direct;
            [SerializeField] string cale;

            /// <summary>Read from the disk when it is first shown (<see cref="LaCerere"/>).</summary>
            public Sprite imagine
            {
                get => direct != null ? direct : LaCerere.Desen(cale);
                set
                {
                    direct = value;
                    cale = null;
#if UNITY_EDITOR
                    if (LaCerere.Pastreaza(value, out cale)) direct = null;
#endif
                }
            }

            /// <summary>Begins to read it beside the game (<see cref="LaCerere.Pregateste"/>).</summary>
            public void Pregateste() => LaCerere.Pregateste(cale);
        }

        public List<Om> oameni = new List<Om>();
        public List<Ramura> ramuri = new List<Ramura>();
        public List<Start> starturi = new List<Start>();
        public List<Vorba> vorbe = new List<Vorba>();
        public List<Meniu> meniuri = new List<Meniu>();
        public List<Marfa> marfa = new List<Marfa>();
        public List<Portret> portrete = new List<Portret>();

        [Header("Chenarul dialogului (din Actul 1)")]
        public Sprite dialogChenar;
        public Sprite dialogNume, dialogAlegere, dialogAlegereSub, dialogOrnament, dialogSageata;

        [Tooltip("Ce i se întâmplă lui Vale la început (vederea și discuția de la trezire).")]
        public string laInceput;

        public Om OmCu(string id) => oameni.FirstOrDefault(o => o.id == id);
        public Ramura RamuraCu(string id) => ramuri.FirstOrDefault(r => r.id == id);

        /// <summary>What someone sells and buys now; of two rows for the same thing, the first that holds.</summary>
        public List<Marfa> MarfaLui(string cine) =>
            marfa.Where(m => m.cine == cine && Povestea.Indeplinite(m.cere)).GroupBy(m => m.id).Select(g => g.First()).ToList();

        /// <summary>Someone's portrait for a feeling (or his usual one; null = none).</summary>
        public Sprite PortretAl(string cine, string emotie)
        {
            if (string.IsNullOrEmpty(cine)) return null;
            var om = OmCu(cine);
            string al = om != null && !string.IsNullOrEmpty(om.portret) ? om.portret : cine;
            if (al == "-") return null;
            string e = string.IsNullOrEmpty(emotie) ? "normal" : emotie;
            return portrete.FirstOrDefault(p => p.cine == al && p.emotie == e)?.imagine
                ?? portrete.FirstOrDefault(p => p.cine == al && p.emotie == "normal")?.imagine;
        }

        /// <summary>Someone's everyday portrait, read ahead of its need: his round face (FataOm) is cut out of it.</summary>
        public void PregatesteFata(string cine)
        {
            var om = OmCu(cine);
            string al = om != null && !string.IsNullOrEmpty(om.portret) ? om.portret : cine;
            portrete.FirstOrDefault(p => p.cine == al && p.emotie == "normal")?.Pregateste();
        }

        public static PovesteaSat Instanta { get; private set; }

        /// <summary>A talk is open (the village waits for it).</summary>
        [field: Uitat("which window is open now")] public static bool Deschisa { get; private set; }

        PanouEveniment m_Panou;

        void Awake()
        {
            Instanta = this;
            CasetaDialog.TinePiesele(this);   // the road's events are told in the talk's box
        }

        void OnDestroy()
        {
            if (Instanta == this) Instanta = null;
            Deschisa = false;
        }

        /// <summary>Someone has something to say now (a dialogue, or a talk whose conditions hold).</summary>
        public static bool AreCeSpune(string cine) => Instanta != null && (Instanta.OmCu(cine) != null && Instanta.starturi.Any(s => s.cine == cine && Povestea.Indeplinite(s.cere)) || Gaseste(cine) != null);

        /// <summary>A place with a talk (the notice board, the horses' fence, the mill), not somebody: one leaves it with
        /// "Pleacă", a person with "La revedere." (the glossary).</summary>
        public static bool ELoc(string cine) => Instanta != null &&
            (Instanta.OmCu(cine)?.iesire == "Pleacă" || Gaseste(cine) is Discutie d && d.optiuni.Any(o => o.text == "Pleacă"));

        /// <summary>Somebody, not an animal or a thing (their om= has the portrait „-”): those are looked at, and are not among
        /// the ones who are somewhere.</summary>
        public static bool EOm(string cine) => Instanta == null || Instanta.OmCu(cine)?.portret != "-";

        /// <summary>A place whose inn has an evening of its own, not had yet: the branch seara_&lt;its view&gt;, which its innkeeper's
        /// talk begins (the effect seara=); the sign of the same name says that it was.</summary>
        public static bool AreSeara(string vedere) =>
            !string.IsNullOrEmpty(vedere) && Instanta != null && Instanta.RamuraCu("seara_" + vedere) != null && !Povestea.Are("seara_" + vedere);

        static Discutie Gaseste(string cine) =>
            Instanta == null ? null : Instanta.discutii.FirstOrDefault(d => d.cine == cine && Povestea.Indeplinite(d.cere));

        /// <summary>Opens the talk with someone (false = nothing to say now): the dialogue as in Act 1 (DialogSat).</summary>
        public static bool Deschide(string cine)
        {
            if (Instanta == null || Deschisa) return false;
            if (Instanta.OmCu(cine) != null && DialogSat.Porneste(Instanta, cine, null)) return true;
            var d = Gaseste(cine);
            if (d == null) return false;
            return DialogSat.PornesteDiscutia(Instanta, d);
        }

        /// <summary>Opens a branch of the dialogues by itself (the waking up), with <paramref name="cine"/> on the right.</summary>
        public static bool DeschideRamura(string ramura, string cine = null)
        {
            if (Instanta == null || Deschisa || Instanta.RamuraCu(ramura) == null) return false;
            return DialogSat.Porneste(Instanta, cine, ramura);
        }

        /// <summary>A dialogue is open or closes (DialogSat).</summary>
        internal static void PuneDeschisa(bool da) => Deschisa = da;

        /// <summary>Closes the open talk at once, wherever it has got to (the view changes; tests). Not the player's
        /// Esc any more: a talk is not cut short (DialogSat hears Esc itself, as "La revedere." in someone's menu).</summary>
        public static void Inchide()
        {
            if (Instanta == null || !Deschisa) return;
            Instanta.StopAllCoroutines();
            if (Instanta.m_Panou != null) Destroy(Instanta.m_Panou.gameObject);
            DialogSat.InchideTot();
            Deschisa = false;
        }

        IEnumerator Ruleaza(Discutie d)
        {
            var ui = SatNavigare.Instanta != null ? SatNavigare.Instanta.interfata : null;
            if (ui == null || ui.Panza == null || ui.tema == null) yield break;
            Deschisa = true;
            ui.Fisa(null, null);
            while (d != null)
            {
                var e = new Calatoria.Eveniment { id = d.id, titlu = d.titlu, text = d.text, optiuni = d.optiuni };
                m_Panou = PanouEveniment.Arata(ui.Panza, ui.tema, e, false);
                while (m_Panou != null && !m_Panou.Gata) yield return null;
                if (m_Panou == null) break;
                var ales = m_Panou.Aleasa;
                float ore = m_Panou.Ore;
                Destroy(m_Panou.gameObject);
                m_Panou = null;
                // the hours it took pass (a rest at the inn)
                if (ore > 0f && TimpSat.Momentul != null) TimpSat.Momentul.AvanseazaOra(ore, 0.6f);
                d = ales != null && !string.IsNullOrEmpty(ales.apoi)
                    ? discutii.FirstOrDefault(x => x.id == ales.apoi.Trim())
                    : null;
                yield return null;
            }
            Deschisa = false;
        }
    }
}
