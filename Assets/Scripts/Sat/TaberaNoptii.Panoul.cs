using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The camp's evening in the look the author chose (25 December 2026, idea A of three, "Pe rând, la foc"): one talks to
    /// one of them at a time. The people at the fire are the menu: over each hangs a leather tag with the drawing of his
    /// chore and one word of what it brings (TaberaNoptii.Etichete.cs). A click on him or on his tag, Tab or a number choose
    /// him, and on the inventory's leather tray (<see cref="Tava"/>) there is who he is, one question with his five chores on
    /// large cards, the night in short, and "Dormi" (TaberaNoptii.Cartonase.cs). A chore given goes at once to his tag, and
    /// the tray turns to the next one not asked yet; nobody has to be. The first evening begins with the game's own plan, the
    /// others with last night's. The interface at the top hides meanwhile, but for the backpack. The measures are the
    /// design's own (Surse/Tabara/panou_idei/A/deseneaza.py); the words are PROVISIONAL (proposed by Claude).
    /// </summary>
    public partial class TaberaNoptii
    {
        /// <summary>The plank's edge: the tray is a little lower than the inventory's, and nobody at the fire is under it.</summary>
        const float k_Scandura = 724f;

        // last night's plan, by names; empty = none yet
        [Salvat] static readonly Dictionary<string, Treaba> s_Aseara = new Dictionary<string, Treaba>();
        [Salvat] static string s_VorbaCu;   // and with whom Vale was to talk at the fire

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaAseara()
        {
            s_Aseara.Clear();
            s_VorbaCu = null;
        }

        RectTransform m_Panou, m_Sus, m_Seara;
        CanvasGroup m_PanouGrup;
        TextMeshProUGUI m_Data;
        Tava m_T;
        List<Grupul.Membru> m_Membri;   // in the group's order (the supper goes by it)
        List<Grupul.Membru> m_LaRand;   // from left to right at the fire
        readonly Dictionary<Grupul.Membru, Treaba> m_Treburi = new Dictionary<Grupul.Membru, Treaba>();
        readonly HashSet<Grupul.Membru> m_Intrebati = new HashSet<Grupul.Membru>();   // who was given a chore this evening
        Grupul.Membru m_Ales;

        // Enter, and once they have slept Space too, does what the button does; not at once: on the road Space holds the
        // walk, and the camp may come under that very finger
        System.Action m_LaTasta;
        float m_TastaDe;
        bool m_Fereastra;

        static Color Verde => Tava.Rgb(186, 216, 134);
        static Color Rosu => Tava.Rgb(240, 138, 106);
        static Color Culoarea(int fel) => fel > 0 ? Verde : fel < 0 ? Rosu : Tava.Crem;

        /// <summary>The day they will wake on.</summary>
        static int ZiuaMaine
        {
            get
            {
                var mz = TimpSat.Momentul;
                return mz != null ? 1 + Mathf.FloorToInt(Calatoria.ZoriDupa(mz.OraTotala) / 24f) : 2;
            }
        }

        void Panoul(RectTransform root)
        {
            TreburiTabara.ZiuaTrecuta();   // what the last camp left for the day is spent
            m_Membri = Grupul.Membri.Where(m => m.fisa != null).ToList();
            // (last night's plan, but on an evening with other needs: no wood, too little food, somebody under half of his health or
            // with a heavy wound)
            bool altaSeara = Grupul.Lemne < 1 || Grupul.Ratii < m_Membri.Count || m_Membri.Any(m => m.viata * 2 < m.ViataMax || m.noptiRanaGrea > 0);
            if (altaSeara || !CaAseara()) ImparteSingur();
            if (NuVineNimic) foreach (var m in m_Membri.Where(DeStraja).ToList()) m_Treburi[m] = Treaba.Odihna;   // (nobody is left awake for nothing)

            m_Ui.AscundeHud(true);
            if (Calcate().Count > 0) ImparteSingur();   // (last night's plan may break a word tonight: the game's own keeps it, if it can)
            AlegeVorba();
            m_Panou = Ui.Nou("Panoul taberei", root);   // (InterfataSat hides it by this name behind a window)
            Ui.Umple(m_Panou);
            m_PanouGrup = m_Panou.gameObject.AddComponent<CanvasGroup>();
            m_Sus = Ui.Nou("Sus", m_Panou);
            Ui.Pune(m_Sus, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(1920f, 1080f), Vector2.zero);
            LaFocul();
            var colt = Ui.Nou("Colt", m_Panou);
            Ui.Umple(colt);
            m_T = new Tava(m_Ui, m_Panou, k_Scandura, false);
            m_T.Romb(17f);
            Titlul();
            Rucsacul_(colt);

            m_Ales = m_LaRand.FirstOrDefault();
            Seara();
            m_LaTasta = Dormiti;
            m_TastaDe = Time.unscaledTime + 1f;
        }

        // the place and the day, at the top; at a named stop its name, and under the day what it gives or takes tonight
        void Titlul()
        {
            Tava.Pune(m_Sus, "Tabara/umbra_titlu", 400f, -70f, 1120f, m_Popas != null ? 300f : 260f, Tava.Rgb(4, 6, 16));
            m_T.Rand(m_Sus, m_Popas != null ? "Popas: " + m_Popas.nume : "Popas " + Oprirea.Unde(m_Teren), m_T.titlu, 40f, Tava.Aur, 960f, 48f, 0.5f);
            DataDeAcum(m_Ploua ? "plouă" : null);
            if (m_Popas != null) RegulaPopasului();
        }

        // in the middle, in one row or, a longer one, in two, broken where the sentence breathes: in a window wider than 16:9
        // the tags over their heads come up as high as this, on its left and on its right
        void RegulaPopasului()
        {
            const float m = 22f, lat = 500f;
            string r = m_Popas.rand;
            float Lat(string s) => m_T.Lat(s, m_T.f, m);
            var randuri = new List<string> { r };
            if (Lat(r) > lat)
            {
                int la = Enumerable.Range(1, r.Length - 1).Where(i => r[i] == ' ' && (r[i - 1] == ':' || r[i - 1] == ','))
                    .OrderBy(i => Mathf.Max(Lat(r.Substring(0, i)), Lat(r.Substring(i + 1)))).FirstOrDefault();
                randuri = la > 0 ? new List<string> { r.Substring(0, la), r.Substring(la + 1) } : Randurile(r, m_T.f, m, lat);
            }
            var z = Tava.Zona(m_Sus, "Regula popasului");
            for (int i = 0; i < randuri.Count; i++) m_T.Rand(z, randuri[i], m_T.f, m, Tava.Crem, 960f, 129f + 26f * i, 0.5f);
        }

        // the line under it: the day, and what is to be said of the hour
        void DataDeAcum(string coada)
        {
            if (m_Data != null) Destroy(m_Data.gameObject);
            var mz = TimpSat.Momentul;
            var d = Calendar.Data(mz != null ? mz.Ziua : 1);
            m_Data = m_T.Rand(m_Sus, $"{d.ziSaptamana.ToLowerInvariant()}, {d.zi} {d.luna}{(coada != null ? " · " + coada : "")}", m_T.fi, 24f, Tava.Crem, 960f, 92f, 0.5f);
        }

        // the one button left of those at the top: rations are made in the backpack, a wound is bound there
        void Rucsacul_(RectTransform p)
        {
            var loc = Ui.Nou("Rucsacul", p);
            Ui.Pune(loc, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(84f, 84f), new Vector2(-82f, -70f));
            Moale(loc, "Tabara/umbra_eticheta", 84f, 84f, 18f, Color.black, 3f);
            var c = m_T.Loc(loc, "Loc", 0f, 0f, 84f, m_Tema.iconRucsac, 0.74f, true, false);
            var lm = LaMouse.Buton(loc.gameObject, 1.05f);
            lm.intra = () => { c.Rama(true); m_T.Fisa("Inventar (I)", "Rucsacul grupului și echipamentul fiecăruia."); };
            lm.iese = () => { c.Rama(false); m_T.FaraFisa(); };
            lm.clic = () => m_Ui.DeschideInventarul(m_Dormit ? null : m_Ales);
        }

        // ---------------------------------------------------------------- the plan

        /// <summary>The game's own plan: the rest rest (<see cref="Implicit"/>).</summary>
        void ImparteSingur()
        {
            foreach (var m in m_Membri) m_Treburi[m] = Treaba.Odihna;
            Implicit();
        }

        // what he can do tonight (with a heavy wound, no watch)
        static bool Poate(Grupul.Membru m, Treaba t) => TreburiTabara.Pentru(m).Contains(t) && TreburiTabara.DeCeNu(m, t) == null;

        /// <summary>Last night's plan; who was not there, or cannot do that any more, rests. False: there is none.</summary>
        bool CaAseara()
        {
            if (s_Aseara.Count == 0) return false;
            foreach (var m in m_Membri)
                m_Treburi[m] = s_Aseara.TryGetValue(m.fisa.nume, out var t) && Poate(m, t) ? t : Treaba.Odihna;
            return true;
        }

        // under the castle's wall no beast comes: nobody has to be on watch there
        bool NuVineNimic => TreburiTabara.Regula(m_Popas, "atac", 1f) <= 0f;

        void TinePlanul()
        {
            if (NuVineNimic && s_Aseara.Count > 0) return;   // (or the next evening would open with nobody on watch)
            s_Aseara.Clear();
            foreach (var kv in m_Treburi) s_Aseara[kv.Key.fisa.nume] = kv.Value;
            s_VorbaCu = m_VorbaCu;
        }

        SocotealaNoptii Socoteala(IReadOnlyDictionary<Grupul.Membru, Treaba> treburi) => new SocotealaNoptii(treburi, m_Teren, m_Ploua, Foc(treburi), ZiuaMaine, m_Popas, m_VorbaCu, m_DinRucsac);

        /// <summary>With whom Vale talks at the fire tonight, if that is what he does (null = there is nobody).</summary>
        string m_VorbaCu;

        // last night's one, while his trust can still rise on this road; else the one who trusts him least
        void AlegeVorba() => m_VorbaCu = (m_Membri.Find(m => m.fisa.nume == s_VorbaCu && !Grupul.LaPlafon(s_VorbaCu)) ?? GrupulPeDrum.CelMaiNeincrezator(m_Membri))?.fisa.nume;

        // the one after him, or before him, at the fire
        void AltaVorba(int pas)
        {
            var l = m_LaRand.Where(m => m.fisa.nume != "Vale").Select(m => m.fisa.nume).ToList();
            if (l.Count > 0) m_VorbaCu = l[(l.IndexOf(m_VorbaCu) + pas + l.Count) % l.Count];
        }

        // the words given that the plan would break tonight
        List<GrupulPeDrum.Cuvant> Calcate(SocotealaNoptii s = null)
        {
            s ??= Socoteala(m_Treburi);
            return GrupulPeDrum.SeCalca(m_Treburi, s.flamanzi.Count, m_Popas, m_Membri.Find(m => s.oameni[m].alifie));
        }

        // ---------------------------------------------------------------- the evening

        // a chore given: at once on his tag, and a moment later the next one not asked yet (later after Vale's talk: with whom
        // is chosen by the same card, pressed again)
        const float k_Trece = 0.6f, k_TreceVorba = 2.2f;
        float m_TreceLa;
        Treaba m_PeTava;   // the chore lit on the tray

        void Seara()
        {
            if (m_DinRucsac != null && Ratia.Cate(m_DinRucsac) <= 0) m_DinRucsac = null;
            var s = Socoteala(m_Treburi);
            Etichetele(s);
            FaraExplicatie();
            if (m_Seara != null) Destroy(m_Seara.gameObject);
            m_Seara = Tava.Zona(m_T.fata, "Seara");
            if (m_Ales != null) m_PeTava = m_Treburi[m_Ales];
            CineE(m_Seara, s);
            Treburile(m_Seara);
            PeScurt(m_Seara, s);
        }

        void Alege(Grupul.Membru m)
        {
            if (m == null || m_Dormit) return;
            m_TreceLa = 0f;
            if (m == m_Ales) return;
            m_Ales = m;
            Seara();
        }

        /// <summary>He does this tonight.</summary>
        void Da(Treaba t)
        {
            if (m_Dormit || !Poate(m_Ales, t)) return;
            m_Treburi[m_Ales] = t;
            m_Intrebati.Add(m_Ales);
            if (t == Treaba.VorbaBuna && m_PeTava == t) AltaVorba(1);
            Seara();
            m_TreceLa = m_LaRand.All(m_Intrebati.Contains) ? 0f : Time.unscaledTime + (t == Treaba.VorbaBuna ? k_TreceVorba : k_Trece);
        }

        void DaTuturor(bool caAseara)
        {
            if (m_Dormit) return;
            if (caAseara) CaAseara();
            else ImparteSingur();
            AlegeVorba();
            m_Intrebati.UnionWith(m_Membri);
            m_TreceLa = 0f;
            Seara();
        }

        // the one beside him at the fire, round and round
        Grupul.Membru Vecin(int pas, System.Func<Grupul.Membru, bool> care = null)
        {
            int n = m_LaRand.Count, i = m_LaRand.IndexOf(m_Ales);
            for (int k = 1; k <= n; k++)
            {
                var m = m_LaRand[((i + pas * k) % n + n) % n];
                if (care == null || care(m)) return m;
            }
            return null;
        }

        static readonly Key[] k_Cifre = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6 };
        static readonly Key[] k_CifreMici = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6 };

        void Taste()
        {
            bool fereastra = InterfataSat.FereastraDeschisa, inchisa = m_Fereastra && !fereastra;
            // rations made in the backpack, or a wound bound there, are counted
            if (inchisa && !m_Dormit) Seara();
            else if (inchisa && m_Scrie != null) Rescrie();
            m_Fereastra = fereastra;
            if (fereastra) return;
            // the screen has another shape (F, or the window pulled larger): the tags go with the heads
            if (!m_Dormit && (m_Etaj.rect.size - m_Forma).sqrMagnitude > 1f) Seara();
            Explicatia();
            // the next one's turn; not while the mouse's button is held: the tray is made anew, and what is pressed on it would be
            // gone before its click
            if (m_TreceLa > 0f && Time.unscaledTime >= m_TreceLa && !(Mouse.current != null && Mouse.current.leftButton.isPressed)) Alege(Vecin(1, m => !m_Intrebati.Contains(m)));
            var k = Keyboard.current;
            if (k == null || !Ferestre.Aude(this)) return;   // (the key that closed a window is not the camp's too)
            if (k.escapeKey.wasPressedThisFrame)
            {
                m_Ui.DeschideMeniul();   // (its button at the top is hidden)
                return;
            }
            if (!m_Dormit && m_Ales != null)
            {
                if (k.tabKey.wasPressedThisFrame) Alege(Vecin(k.shiftKey.isPressed ? -1 : 1));
                if (k.rKey.wasPressedThisFrame && DeSeara.Count > 0) AltulDinRucsac();
                for (int i = 0; i < Mathf.Min(k_Cifre.Length, m_LaRand.Count); i++)
                    if (k[k_Cifre[i]].wasPressedThisFrame || k[k_CifreMici[i]].wasPressedThisFrame) Alege(m_LaRand[i]);
                int pas = k.rightArrowKey.wasPressedThisFrame ? 1 : k.leftArrowKey.wasPressedThisFrame ? -1 : 0;
                if (pas != 0)
                {
                    var l = TreburiTabara.Pentru(m_Ales).Where(t => Poate(m_Ales, t)).ToList();
                    Da(l[(l.IndexOf(m_Treburi[m_Ales]) + pas + l.Count) % l.Count]);
                    m_TreceLa = 0f;   // (with the arrows one looks through them: he stays the one chosen)
                }
                int cu = k.downArrowKey.wasPressedThisFrame ? 1 : k.upArrowKey.wasPressedThisFrame ? -1 : 0;
                if (cu != 0 && m_Treburi[m_Ales] == Treaba.VorbaBuna)
                {
                    AltaVorba(cu);
                    m_TreceLa = 0f;
                    Seara();
                }
            }
            if (m_LaTasta == null || Time.unscaledTime < m_TastaDe) return;
            if (!k.enterKey.wasPressedThisFrame && !k.numpadEnterKey.wasPressedThisFrame && !(m_Dormit && k.spaceKey.wasPressedThisFrame)) return;
            var f = m_LaTasta;
            m_LaTasta = null;
            f();
        }

        /// <summary>The hours until the end of this way, its nights too: as the road's band counts them a moment later ("Până acolo").</summary>
        static float OreRamase => Calatoria.Plan == null || TimpSat.Momentul == null ? 0f : Mathf.Max(0.1f, Calatoria.Plan.sosire - TimpSat.Momentul.OraTotala);
    }
}
