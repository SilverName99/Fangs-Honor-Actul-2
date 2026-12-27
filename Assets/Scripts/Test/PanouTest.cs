// In the Editor and in the development builds only (as ProbaAscunsa.cs): a final game has neither the panel nor its keys.
#if UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_INCLUDE_INSTRUMENTATION
using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace FangsHonor.Test
{
    /// <summary>
    /// The test panel, as in Act 1: F2 shows or hides it in every scene. A dark, plain panel over the game, with tabs,
    /// which can sit on the left or the right of the screen. The fight tab starts a test fight on the forest background:
    /// the places taken on 2 lines of 3, the time of day and the weather (both also change the scene that is open, at
    /// once: the road or the fight). The fighters tab picks who fights: the group (1-6 of the allies who are ready, each
    /// once; the order picked is the order of the places, from the front) and how many enemies of each kind (1-6 in all),
    /// from <see cref="ListaLuptatori"/>. In the fight, it shows a strike (the front ally strikes the front enemy, or the
    /// other way round). The test keys (1–4, V, S, Space, L) are heard only while the panel is open
    /// (<see cref="TasteDeProba"/>); F2 itself is heard always. A test fight begun in the middle of a journey keeps it
    /// first, and goes back to it from here (<see cref="LaCalatorie"/>).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]   // statics back to their start values on each Play
    public partial class PanouTest : MonoBehaviour
    {
        public const string ScenaLupta = "Test_LuptaPadure";

        /// <summary>Where the test fight is: its scene and its name in the panel (the fight's place, chosen in F2).</summary>
        static readonly float[] k_Viteze = { 1f, 2f, 4f };
        readonly List<(UnityEngine.UI.Image img, float v)> m_ButoaneViteza = new List<(UnityEngine.UI.Image, float)>();

        /// <summary>The game's speed, x1, x2 or x4 (Time.timeScale; it stays when another scene opens).</summary>
        void Viteza(float v)
        {
            Time.timeScale = v;
            Reimprospateaza();
        }

        static readonly (string scena, string nume)[] k_Locuri = { ("Test_LuptaPadure", "Pădure"), ("Test_LuptaPodis", "Podiș"), ("Test_LuptaCampie", "Câmpie"), ("Test_LuptaLanuri", "Lanuri"), ("Test_LuptaPod", "Pod") };

        /// <summary>The place chosen (kept from one fight to the next while in Play).</summary>
        [Uitat("for tests (F2)")] static int s_Loc = -1;
        static readonly string[] k_Momente = { "Dimineață", "Amiază", "Seară", "Noapte" };
        static readonly string[] k_Vremi = { "Senin", "Ceață", "Ploaie", "Torențială" };
        static readonly string[] k_CuIncredere = { "Fratele Elian", "Finn", "Roderick", "Bram" };   // whose trust in Vale does something in a fight

        static readonly Color k_Fundal = new Color(0.07f, 0.07f, 0.09f, 0.94f);
        static readonly Color k_Antet = new Color(0.12f, 0.12f, 0.15f, 1f);
        static readonly Color k_Buton = new Color(0.2f, 0.2f, 0.25f, 1f);
        static readonly Color k_Ales = new Color(0.32f, 0.42f, 0.68f, 1f);
        static readonly Color k_Text = new Color(0.92f, 0.92f, 0.95f, 1f);
        static readonly Color k_TextStins = new Color(0.62f, 0.63f, 0.68f, 1f);
        static readonly Color k_LocGol = new Color(0.18f, 0.18f, 0.21f, 1f);
        static readonly Color k_LocAliat = new Color(0.36f, 0.56f, 0.9f, 1f);
        static readonly Color k_LocLup = new Color(0.82f, 0.36f, 0.3f, 1f);

        static PanouTest s_Panou;

        int m_Moment = 1, m_Vreme;
        bool m_Dreapta;
        GameObject m_Canvas;
        RectTransform m_Panou;
        TextMeshProUGUI m_TextMuta, m_Rezumat;
        GameObject m_LaCalatorie;   // the way back from a test fight (seen only in one)
        ListaLuptatori m_Lista;
        readonly List<FisaLuptator> m_Grup = new List<FisaLuptator>();
        readonly Dictionary<FisaLuptator, int> m_Cati = new Dictionary<FisaLuptator, int>();
        readonly List<(FisaLuptator fisa, TextMeshProUGUI text)> m_ButoaneGrup = new List<(FisaLuptator, TextMeshProUGUI)>();
        readonly List<(FisaLuptator fisa, Abilitate abil, TextMeshProUGUI text)> m_ButoaneDeblocare = new List<(FisaLuptator, Abilitate, TextMeshProUGUI)>();
        readonly List<(string persoana, int nivel, TextMeshProUGUI text)> m_ButoaneArmura = new List<(string, int, TextMeshProUGUI)>();
        readonly List<(FisaLuptator fisa, TextMeshProUGUI text)> m_TexteInamici = new List<(FisaLuptator, TextMeshProUGUI)>();
        readonly UnityEngine.UI.Image[] m_LocuriAliati = new UnityEngine.UI.Image[AsezareLupta.Locuri];
        readonly UnityEngine.UI.Image[] m_LocuriLupi = new UnityEngine.UI.Image[AsezareLupta.Locuri];
        readonly List<UnityEngine.UI.Image> m_ButoaneMoment = new List<UnityEngine.UI.Image>();
        readonly List<UnityEngine.UI.Image> m_ButoaneVreme = new List<UnityEngine.UI.Image>();
        readonly List<UnityEngine.UI.Image> m_ButoaneLoc = new List<UnityEngine.UI.Image>();
        readonly List<(UnityEngine.UI.Image img, int cat)> m_ButoaneIncredere = new List<(UnityEngine.UI.Image, int)>();
        readonly List<(UnityEngine.UI.Image buton, GameObject continut)> m_Taburi = new List<(UnityEngine.UI.Image, GameObject)>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Porneste()
        {
            if (s_Panou != null)
                return;
            var go = new GameObject("Panou de test (F2)");
            DontDestroyOnLoad(go);
            s_Panou = go.AddComponent<PanouTest>();
        }

        void Awake()
        {
            // who fights at first: up to 4 of the allies who are ready, and 4 of the first kind of enemy
            m_Lista = ListaLuptatori.Incarca();
            if (m_Lista != null)
            {
                foreach (var f in m_Lista.aliati)
                    if (f != null && f.Gata && m_Grup.Count < 4 && !m_Grup.Exists(g => g.Persoana == f.Persoana)) m_Grup.Add(f);
                foreach (var f in m_Lista.inamici)   // one row for each name: the common orc has three sheets
                    if (f != null && f.Gata && m_Cati.Keys.All(x => x.nume != f.nume)) m_Cati[f] = m_Cati.Count == 0 ? 4 : 0;
            }
            Construieste();
            m_Canvas.SetActive(false);
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k == null)
                return;
            if (k.f2Key.wasPressedThisFrame)
                Arata(!m_Canvas.activeSelf);
            if (m_Ora != null && m_Canvas.activeSelf)
            {
                var mz = FindAnyObjectByType<MomentulZilei>();
                int minut = mz != null ? Mathf.FloorToInt(mz.Ora * 60f + 0.001f) % (24 * 60) : -1;
                m_Ora.text = minut < 0 ? "Ora" : $"Ora · acum {minut / 60:00}:{minut % 60:00}";
                m_LaCalatorie.SetActive(!LuptaPeRunde.PeDrum && FindAnyObjectByType<LuptaPeRunde>() != null);
            }
            if (m_Canvas.activeSelf)
                TasteDeProba(k);
        }

        /// <summary>
        /// The test keys, heard only while this panel is open (the author, 23 December 2026: he knew only of F2 and F3;
        /// until then they worked in every scene, so "1" at a dialogue's answer also moved the clock to the next
        /// morning, a day off the convoy's count, and Space in a fight played a false strike over the real one): 1–4
        /// the moment of the day, V the next weather, S the stars; Space and L the test strike in a fight, or, in a
        /// test scene, the characters' walk and fighting stance. In a talk 1–9 are the answers and Space goes on, so
        /// none of them is heard there; on a walk of the game the characters are the road's, not the keys'. Where somebody
        /// else asks for a choice by number (<see cref="AleAltuia"/>), the digits are only his.
        /// </summary>
        void TasteDeProba(Keyboard k)
        {
            if (FangsHonor.Sat.PovesteaSat.Deschisa) return;
            var mz = FindAnyObjectByType<MomentulZilei>();
            if (mz != null)
            {
                if (AleAltuia) m_Altuia = Time.frameCount;   // (and the frame after: the very digit that closed a question)
                for (int i = 0; i < Mathf.Min(6, mz.momente.Count) && Time.frameCount > m_Altuia + 1; i++)
                    if (k[Key.Digit1 + i].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame) Moment(i);
                if (k.vKey.wasPressedThisFrame && mz.vremi.Count > 0 && FindAnyObjectByType<LuptaPeRunde>() == null) Vreme((mz.VremeaCurenta + 1) % mz.vremi.Count);   // (in a fight it is the pace's key)
                if (k.sKey.wasPressedThisFrame) mz.ComutaStelele();
            }
            bool space = k.spaceKey.wasPressedThisFrame, l = k.lKey.wasPressedThisFrame;
            if (!space && !l) return;
            if (space) Loveste(true);
            if (l) Loveste(false);
            if (FangsHonor.Sat.Calatoria.Activa) return;
            foreach (var t in FindObjectsByType<TestMers>())
            {
                if (space)
                {
                    if (t.Merge) t.Opreste();
                    else t.MergiIar();
                }
                if (l) t.Lupta(!t.InLupta);
            }
        }

        int m_Altuia = -9;   // the last frame in which the digits were somebody else's

        // the digits choose something else now: an ability in a fight, an event's option, the answer to a question, who sits by the fire,
        // the book's tab, who is looked at in the inventory (FereastraDeschisa holds the questions too)
        static bool AleAltuia => FangsHonor.Sat.PanouEveniment.Deschis || FangsHonor.Sat.InterfataSat.FereastraDeschisa || FangsHonor.Sat.TaberaNoptii.Deschisa
                                 || FindAnyObjectByType<FangsHonor.Interfata.InterfataLupta>() != null;

        /// <summary>In the fight: the front ally strikes the front enemy (or the other way round), as in DD.</summary>
        static void Loveste(bool aliatulLoveste)
        {
            var l = FindAnyObjectByType<Lovitura>();
            if (l != null) l.Testeaza(aliatulLoveste);
        }

        void Arata(bool da)
        {
            if (da)
            {
                var mz = FindAnyObjectByType<MomentulZilei>();
                if (mz != null) { m_Moment = mz.Curent; m_Vreme = mz.VremeaCurenta; }
                if (FindAnyObjectByType<EventSystem>() == null)
                {
                    var es = new GameObject("EventSystem", typeof(EventSystem));
                    es.transform.SetParent(transform, false);
                    es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
                }
                Reimprospateaza();
            }
            m_Canvas.SetActive(da);
        }

        // ---- what the panel does

        int TotiInamicii()
        {
            int n = 0;
            foreach (var kv in m_Cati) n += kv.Value;
            return n;
        }

        /// <summary>An ally joins the group at the next place, or leaves it; another sheet of the same person leaves.</summary>
        void ComutaAliat(FisaLuptator f)
        {
            if (m_Grup.Remove(f))
            {
                if (m_Grup.Count == 0) m_Grup.Add(f);   // at least one
            }
            else
            {
                m_Grup.RemoveAll(g => g.Persoana == f.Persoana);
                if (m_Grup.Count < AsezareLupta.Locuri) m_Grup.Add(f);
            }
            Reimprospateaza();
        }

        /// <summary>Unlocks (or locks again) an ability for trying it: the sheets on disk stay as they are; in a fight on now,
        /// it goes into (or out of) his slots at once.</summary>
        void Deblocheaza(FisaLuptator f, Abilitate a)
        {
            bool acum = !FisaLuptator.Deblocate.Contains(a);
            if (acum) FisaLuptator.Deblocate.Add(a); else FisaLuptator.Deblocate.Remove(a);
            foreach (var l in FindObjectsByType<InLupta>())
            {
                if (l.fisa != f) continue;
                if (acum && !l.active.Contains(a) && l.active.Count < 4) l.active.Add(a);
                if (!acum && !f.stiute.Contains(a)) l.active.Remove(a);
            }
            var ui = FindAnyObjectByType<FangsHonor.Interfata.InterfataLupta>();
            if (ui != null) ui.Actualizeaza();
            ArataDeblocari();
        }

        /// <summary>Sets the level a person's armour is improved to (to try it; the place where it is done comes later): in a
        /// fight on now, his armour grows or shrinks at once by the difference.</summary>
        void NivelArmura(string persoana, int nivel)
        {
            var grup = Grupul.Membri.FirstOrDefault(m => m.fisa != null && m.fisa.Persoana == persoana);
            int inainte = grup != null ? grup.ArmuraMax : 0;
            var inLupta = FindObjectsByType<InLupta>().Where(l => l.fisa != null && l.fisa.Persoana == persoana).Select(l => (l, l.fisa.ArmuraCuNivel)).ToList();
            FisaLuptator.NiveluriArmura[persoana] = nivel;
            grup?.SchimbaArmura(grup.ArmuraMax - inainte);
            foreach (var (l, vechi) in inLupta)
            {
                int cat = l.fisa.ArmuraCuNivel - vechi;   // the difference only: what his pieces add stays
                l.armuraMax += cat;
                l.armura = Mathf.Clamp(l.armura + cat, 0, l.armuraMax);
            }
            var ui = FindAnyObjectByType<FangsHonor.Interfata.InterfataLupta>();
            if (ui != null) ui.Actualizeaza();
            ArataArmura();
        }

        void ArataArmura()
        {
            foreach (var (p, n, t) in m_ButoaneArmura)
            {
                int acum = FisaLuptator.NiveluriArmura.TryGetValue(p, out int x) ? x : 1;
                t.transform.parent.GetComponent<UnityEngine.UI.Image>().color = n == acum ? k_Ales : k_Buton;
            }
        }

        void ArataDeblocari()
        {
            foreach (var (f, a, t) in m_ButoaneDeblocare)
            {
                bool da = FisaLuptator.Deblocate.Contains(a);
                t.text = $"{(da ? "[x]" : "[ ]")}  {f.nume}: {a.nume}";
                t.transform.parent.GetComponent<UnityEngine.UI.Image>().color = da ? k_Ales : k_Buton;
            }
        }

        void SchimbaInamic(FisaLuptator f, int cu)
        {
            int total = TotiInamicii();
            if (cu > 0 && total >= AsezareLupta.Locuri || cu < 0 && (m_Cati[f] == 0 || total <= 1))
                return;
            m_Cati[f] += cu;
            Reimprospateaza();
        }

        void Moment(int i)
        {
            m_Moment = i;
            var mz = FindAnyObjectByType<MomentulZilei>();
            if (mz != null) mz.Schimba(i);   // in a scene that has it, at once
            Reimprospateaza();
        }

        TextMeshProUGUI m_Ora;

        void MutaOra(float ore)
        {
            var mz = FindAnyObjectByType<MomentulZilei>();
            if (mz == null) return;
            mz.AvanseazaOra(ore, 0.4f);   // quickly, so the light passes through the hours between
        }

        void Vreme(int i)
        {
            m_Vreme = i;
            var mz = FindAnyObjectByType<MomentulZilei>();
            if (mz != null) mz.SchimbaVremea(i);   // in a scene that has it, at once
            Reimprospateaza();
        }

        void PornesteLupta()
        {
            if (Salvare.SePoate) Salvare.Acum("a test fight");   // the village closes with it: the journey is taken up again from here
            LuptaPeRunde.UitaDrumul();   // a try-out: nothing of a fight on the road follows from it
            if (m_Lista != null && m_Grup.Count > 0 && TotiInamicii() > 0)
            {
                var val = new List<(string nume, int loc)>();
                foreach (var f in m_Lista.inamici)   // in the list's order: the first kinds take the front places
                    if (f != null && m_Cati.TryGetValue(f, out int n))
                        for (int i = 0; i < n; i++) val.Add((f.nume, val.Count));
                // the standard bearer stands on the low line: on the high one, his bar would be over his flag, under the buttons at the top
                for (int i = 1; i < val.Count; i += 2)
                    if (val[i].nume == "Stegarul") (val[i], val[i - 1]) = ((val[i - 1].nume, i), (val[i].nume, i - 1));
                // the looks of one name in turn, as on the road
                var inamici = FangsHonor.Sat.Calatoria.Fisele(val, 0, m_Lista.inamici.FindAll(f => f != null && f.Gata));
                AsezareLupta.Cerut = (new List<FisaLuptator>(m_Grup), inamici.Select(x => x.fisa).ToList());
            }
            else AsezareLupta.Cerut = null;   // the scene's own fighters
            MomentulZilei.Cerut = m_Moment;
            MomentulZilei.CerutaVreme = m_Vreme;
            SceneManager.LoadScene(k_Locuri[Mathf.Max(0, Loc)].scena);
        }

        /// <summary>From a test fight (whose page only begins another one) back to the journey, as "Continuă" takes it up: where
        /// the group stood when the fight began, or, on a walk, at the last save. With no journey, the start menu.</summary>
        void LaCalatorie()
        {
            Arata(false);
            if (!FangsHonor.Interfata.Joc.Continua()) FangsHonor.Interfata.Joc.LaMeniu();
        }

        /// <summary>The place of the fight: the one chosen, or else the scene's own (the forest if it is not a fight scene).</summary>
        int Loc
        {
            get
            {
                if (s_Loc >= 0) return s_Loc;
                int i = System.Array.FindIndex(k_Locuri, l => l.scena == SceneManager.GetActiveScene().name);
                return i >= 0 ? i : 0;
            }
        }

        void Muta()
        {
            m_Dreapta = !m_Dreapta;
            Aseaza();
        }

        void Aseaza()
        {
            float x = m_Dreapta ? 1f : 0f;
            m_Panou.anchorMin = new Vector2(x, 0f);
            m_Panou.anchorMax = new Vector2(x, 1f);
            m_Panou.pivot = new Vector2(x, 0.5f);
            m_Panou.anchoredPosition = new Vector2(m_Dreapta ? -16f : 16f, 0f);
            m_TextMuta.text = m_Dreapta ? "< În stânga" : "În dreapta >";
        }

        void Reimprospateaza()
        {
            int na = m_Lista != null ? m_Grup.Count : 4, ni = m_Lista != null ? TotiInamicii() : 4;
            for (int i = 0; i < AsezareLupta.Locuri; i++)
            {
                var (linie, coloana) = AsezareLupta.Loc(i);
                int rand = linie == 1 ? 0 : 1;                        // the high line is drawn on top
                m_LocuriAliati[rand * 3 + (2 - coloana)].color = i < na ? k_LocAliat : k_LocGol;   // allies: back on the left
                m_LocuriLupi[rand * 3 + coloana].color = i < ni ? k_LocLup : k_LocGol;             // enemies: front on the left
            }
            foreach (var (f, t) in m_ButoaneGrup)
            {
                int i = m_Grup.IndexOf(f);
                t.text = i >= 0 ? $"{i + 1}. {f.nume}" : f.nume;
                t.transform.parent.GetComponent<UnityEngine.UI.Image>().color = i >= 0 ? k_Ales : k_Buton;
            }
            foreach (var (f, t) in m_TexteInamici)
                t.text = m_Cati[f].ToString();
            if (m_Rezumat != null)
            {
                if (m_Lista == null) m_Rezumat.text = "Lipsește lista luptătorilor: luptă Vale cu lupii.";
                else
                {
                    var grup = new List<string>();
                    foreach (var f in m_Grup) grup.Add(f.nume);
                    var inamici = new List<string>();
                    foreach (var f in m_Lista.inamici)
                        if (f != null && m_Cati.TryGetValue(f, out int n) && n > 0) inamici.Add($"{n} × {f.nume}");
                    m_Rezumat.text = $"Grupul: {string.Join(", ", grup)}\nInamicii: {string.Join(", ", inamici)}\n(se aleg în tabul „Luptători”)";
                }
            }
            for (int i = 0; i < m_ButoaneMoment.Count; i++)
                m_ButoaneMoment[i].color = i == m_Moment ? k_Ales : k_Buton;
            for (int i = 0; i < m_ButoaneVreme.Count; i++)
                m_ButoaneVreme[i].color = i == m_Vreme ? k_Ales : k_Buton;
            for (int i = 0; i < m_ButoaneLoc.Count; i++)
                m_ButoaneLoc[i].color = i == Loc ? k_Ales : k_Buton;
            foreach (var (img, v) in m_ButoaneViteza)
                img.color = Mathf.Approximately(Time.timeScale, v) ? k_Ales : k_Buton;
            foreach (var (img, v) in m_ButoaneIncredere)
                img.color = System.Array.TrueForAll(k_CuIncredere, n => Grupul.IncredereaLui(n) == v) ? k_Ales : k_Buton;
        }

        void Tab(int i)
        {
            for (int t = 0; t < m_Taburi.Count; t++)
            {
                m_Taburi[t].buton.color = t == i ? k_Ales : k_Buton;
                m_Taburi[t].continut.SetActive(t == i);
            }
        }

        // ---- building it (all in code: plain, no game art)

        void Construieste()
        {
            m_Canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            m_Canvas.transform.SetParent(transform, false);
            var canvas = m_Canvas.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            var scaler = m_Canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            m_Panou = Nou("Panou", m_Canvas.transform);
            m_Panou.sizeDelta = new Vector2(440f, -32f);
            Fundal(m_Panou.gameObject, k_Fundal);
            var vl = m_Panou.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.padding = new RectOffset(0, 0, 0, 16);
            vl.spacing = 0f;
            vl.childControlWidth = vl.childControlHeight = true;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;

            // header: title and the button that moves the panel to the other side
            var antet = Rand(m_Panou, 56f, 12f, k_Antet);
            Text(antet, "Panou de test", 28f, k_Text, TextAlignmentOptions.Left, true).fontStyle = FontStyles.Bold;
            m_TextMuta = Buton(antet, "În dreapta >", Muta, 150f, 40f);

            // the way out of a test fight, above the tabs
            var inapoi = Rand(m_Panou, 52f, 0f, k_Antet);
            Buton(inapoi, "Înapoi la călătorie", LaCalatorie, 412f, 40f).transform.parent.GetComponent<UnityEngine.UI.Image>().color = k_Ales;
            m_LaCalatorie = inapoi.gameObject;
            m_LaCalatorie.SetActive(false);

            // tabs
            var taburi = Rand(m_Panou, 48f, 6f, k_Antet);
            var corp = Nou("Continut", m_Panou);
            var corpLe = corp.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            corpLe.flexibleHeight = 1f;
            AdaugaTab(taburi, corp, "Luptă", ConstruiesteLupta);
            AdaugaTab(taburi, corp, "Luptători", ConstruiesteLuptatori);
            Tab(0);

            Aseaza();
            Reimprospateaza();
        }

        void AdaugaTab(RectTransform bara, RectTransform corp, string nume, Action<RectTransform> construieste)
        {
            int i = m_Taburi.Count;
            // it scrolls when taller than the window (the fighters' tab grew with the armour): nothing gets squeezed together
            var vedere = Nou(nume, corp);
            vedere.anchorMin = Vector2.zero;
            vedere.anchorMax = Vector2.one;
            vedere.offsetMin = vedere.offsetMax = Vector2.zero;
            Fundal(vedere.gameObject, new Color(0f, 0f, 0f, 0f)).raycastTarget = true;   // catches the wheel
            vedere.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            var continut = Nou("Continut", vedere);
            continut.anchorMin = new Vector2(0f, 1f);
            continut.anchorMax = Vector2.one;
            continut.pivot = new Vector2(0.5f, 1f);
            continut.offsetMin = continut.offsetMax = Vector2.zero;
            continut.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
            var sr = vedere.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            sr.content = continut;
            sr.viewport = vedere;
            sr.horizontal = false;
            sr.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
            sr.inertia = false;
            sr.scrollSensitivity = 40f;
            var vl = continut.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.padding = new RectOffset(20, 20, 16, 16);
            vl.spacing = 12f;
            vl.childControlWidth = vl.childControlHeight = true;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;
            construieste(continut);
            var b = Buton(bara, nume, () => Tab(i), 120f, 38f);
            m_Taburi.Add((b.transform.parent.GetComponent<UnityEngine.UI.Image>(), vedere.gameObject));
        }

        void ConstruiesteLupta(RectTransform c)
        {
            // where: the forest, the plateau, the plains, the fields or the bridge (each with its own scene)
            Text(c, "Locul", 22f, k_Text, TextAlignmentOptions.Left, false);
            var locuri = Rand(c, 40f, 6f, Color.clear);
            float latime = Mathf.Min(94f, (400f - 6f * (k_Locuri.Length - 1)) / k_Locuri.Length);   // all on one row of the panel
            for (int i = 0; i < k_Locuri.Length; i++)
            {
                int l = i;
                var b = Buton(locuri, k_Locuri[i].nume, () => { s_Loc = l; Reimprospateaza(); }, latime, 40f);
                b.fontSize = 18f;
                m_ButoaneLoc.Add(b.transform.parent.GetComponent<UnityEngine.UI.Image>());
            }

            m_Rezumat = Text(c, "", 18f, k_Text, TextAlignmentOptions.Left, false);

            // the two sides' places: 2 lines (high, low) of 3 places
            Text(c, "Locurile: 2 linii, câte 3 locuri", 22f, k_Text, TextAlignmentOptions.Left, false);
            var grile = Rand(c, 118f, 24f, Color.clear);
            Grila(grile, "aliați", m_LocuriAliati, "spate · mijloc · față");
            Grila(grile, "inamici", m_LocuriLupi, "față · mijloc · spate");

            Text(c, "Momentul zilei", 22f, k_Text, TextAlignmentOptions.Left, false);
            var momente = Rand(c, 40f, 6f, Color.clear);
            for (int i = 0; i < k_Momente.Length; i++)
            {
                int m = i;
                var b = Buton(momente, k_Momente[i], () => Moment(m), 94f, 40f);
                b.fontSize = 18f;
                m_ButoaneMoment.Add(b.transform.parent.GetComponent<UnityEngine.UI.Image>());
            }

            // the hour of the open scene, back and forth (asked by the author: to see the village at any hour)
            m_Ora = Text(c, "Ora", 22f, k_Text, TextAlignmentOptions.Left, false);
            var ore = Rand(c, 40f, 6f, Color.clear);
            foreach (var (eticheta, cat) in new[] { ("−1 oră", -1f), ("−15 min", -0.25f), ("+15 min", 0.25f), ("+1 oră", 1f) })
            {
                float h = cat;
                Buton(ore, eticheta, () => MutaOra(h), 94f, 40f).fontSize = 18f;
            }

            Text(c, "Vremea", 22f, k_Text, TextAlignmentOptions.Left, false);
            var vremi = Rand(c, 40f, 6f, Color.clear);
            for (int i = 0; i < k_Vremi.Length; i++)
            {
                int v = i;
                var b = Buton(vremi, k_Vremi[i], () => Vreme(v), 94f, 40f);
                b.fontSize = 18f;
                m_ButoaneVreme.Add(b.transform.parent.GetComponent<UnityEngine.UI.Image>());
            }

            // how fast the game goes (asked by the author: to walk the long roads faster); all of it at once, so the steps
            // still match the ground. On the same row (one more would push "Pornește lupta" out of the window): the game
            // begins with Vale alone, and a test that starts on the road takes the other two from here
            Text(c, "Viteza pe drum<pos=206>Grupul din joc", 22f, k_Text, TextAlignmentOptions.Left, false);
            var viteze = Rand(c, 40f, 6f, Color.clear);
            foreach (var v in k_Viteze)
            {
                float x = v;
                var b = Buton(viteze, $"x{v:0}", () => Viteza(x), 62f, 40f);
                b.fontSize = 18f;
                m_ButoaneViteza.Add((b.transform.parent.GetComponent<UnityEngine.UI.Image>(), v));
            }

            Buton(viteze, "+ Elian și Finn", () => { Grupul.Adauga("Fratele Elian"); Grupul.Adauga("Finn"); }, 194f, 40f).fontSize = 18f;

            Text(c, "Lovitura (în luptă)", 22f, k_Text, TextAlignmentOptions.Left, false);
            var lovituri = Rand(c, 40f, 6f, Color.clear);
            Buton(lovituri, "Aliatul lovește", () => Loveste(true), 194f, 40f).fontSize = 18f;
            Buton(lovituri, "Inamicul atacă", () => Loveste(false), 194f, 40f).fontSize = 18f;

            ButonPorneste(c);

            Text(c, "Momentul și vremea se schimbă și în scena deschisă (drum sau luptă).\nOricând: F2 panoul · F3 sunetele · F ecran complet\nDoar cu panoul acesta deschis: 1–4 momentul zilei (nu în luptă) · V vremea · S stelele · în luptă, Space: primul aliat lovește, L: primul inamic atacă", 18f, k_TextStins, TextAlignmentOptions.Left, false);
        }

        void ButonPorneste(RectTransform c)
        {
            var spatiu = Nou("Spatiu", c).gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            spatiu.minHeight = 8f;
            var porneste = Rand(c, 56f, 0f, Color.clear);
            var t = Buton(porneste, "Pornește lupta", PornesteLupta, 400f, 56f);
            t.fontSize = 26f;
            t.transform.parent.GetComponent<UnityEngine.UI.Image>().color = k_Ales;
        }

        void ConstruiesteLuptatori(RectTransform c)
        {
            if (m_Lista == null)
            {
                Text(c, "Lipsește lista luptătorilor (Resources/ListaLuptatori, din Tools/unity/LuptatoriBuilder.cs).", 20f, k_TextStins, TextAlignmentOptions.Left, false);
                return;
            }
            Text(c, "Grupul", 22f, k_Text, TextAlignmentOptions.Left, false);
            Text(c, "Cel mult 6. Clic: intră sau iese; ordinea alegerii e ordinea locurilor, din față.", 17f, k_TextStins, TextAlignmentOptions.Left, false);
            var gata = m_Lista.aliati.FindAll(f => f != null && f.Gata);
            var grila = Nou("Grupul", c);
            var grid = grila.gameObject.AddComponent<UnityEngine.UI.GridLayoutGroup>();
            grid.cellSize = new Vector2(194f, 40f);
            grid.spacing = new Vector2(12f, 8f);
            grid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            var gle = grila.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            gle.preferredHeight = gle.minHeight = (gata.Count + 1) / 2 * 48f;
            foreach (var f in gata)
            {
                var t = Buton(grila, f.nume, () => ComutaAliat(f), 194f, 40f);
                t.fontSize = 19f;
                m_ButoaneGrup.Add((f, t));
            }

            // abilities not learned yet, to try them out (asked by the author: Vale's Tăietura largă, learned at Roderick's lesson)
            var incuiate = new List<(FisaLuptator, Abilitate)>();
            foreach (var f in gata)
                foreach (var a in f.abilitati)
                    if (a != null && !f.stiute.Contains(a)) incuiate.Add((f, a));
            if (incuiate.Count > 0)
            {
                Text(c, "De încercat", 22f, k_Text, TextAlignmentOptions.Left, false);
                Text(c, "Abilități încă neînvățate. Bifată, intră în luptă pe loc, doar pentru încercare.", 17f, k_TextStins, TextAlignmentOptions.Left, false);
                foreach (var (f, a) in incuiate)
                {
                    var r = Rand(c, 40f, 6f, Color.clear);
                    var t = Buton(r, "", () => Deblocheaza(f, a), 400f, 40f);
                    t.fontSize = 19f;
                    m_ButoaneDeblocare.Add((f, a, t));
                }
                ArataDeblocari();
            }

            // the level of each one's armour (asked by the author, to try it): 1-3, each level gives more armour
            var persoane = new List<string>();
            foreach (var f in gata)
            {
                if (persoane.Contains(f.Persoana) || f.armuraPeNivel <= 0) continue;
                persoane.Add(f.Persoana);
            }
            if (persoane.Count > 0)
            {
                Text(c, "Armura", 22f, k_Text, TextAlignmentOptions.Left, false);
                Text(c, "Nivelul armurii de acum, 1–3; fiecare nivel dă armură în plus. Se vede pe loc în luptă.", 17f, k_TextStins, TextAlignmentOptions.Left, false);
                foreach (var p in persoane)
                {
                    var foi = gata.FindAll(f => f.Persoana == p);
                    var f0 = foi[0];
                    string cifre = string.Join(" · ", System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(0, FisaLuptator.NivelMaxim), i => (f0.armura + i * f0.armuraPeNivel).ToString()));
                    var r = Rand(c, 48f, 6f, Color.clear);   // room for a long armour name on two lines
                    Text(r, $"{p}: {f0.numeArmura} <size=80%><color=#a89a80>({cifre})</color></size>", 18f, k_Text, TextAlignmentOptions.Left, true);
                    for (int n = 1; n <= FisaLuptator.NivelMaxim; n++)
                    {
                        int nivel = n;
                        var t = Buton(r, n.ToString(), () => NivelArmura(p, nivel), 44f, 40f);
                        t.fontSize = 19f;
                        m_ButoaneArmura.Add((p, n, t));
                    }
                }
                ArataArmura();
            }

            // what the comrades' trust opens in a fight, without the story behind it (LuptaPeRunde.Grup.cs)
            Text(c, "Încrederea în Vale", 22f, k_Text, TextAlignmentOptions.Left, false);
            Text(c, "A celor patru deodată, și în călătoria începută. De la 3: „Umăr la umăr”. La 5: abilitățile în doi, de la runda următoare.", 17f, k_TextStins, TextAlignmentOptions.Left, false);
            var incredere = Rand(c, 40f, 6f, Color.clear);
            foreach (int cat in new[] { 2, 3, 5 })
            {
                int x = cat;
                Buton(incredere, x.ToString(), () =>
                {
                    foreach (var n in k_CuIncredere) Grupul.CresteIncrederea(n, x - Grupul.IncredereaLui(n));
                    Reimprospateaza();
                }, 62f, 40f).fontSize = 18f;
                m_ButoaneIncredere.Add((incredere.GetChild(incredere.childCount - 1).GetComponent<UnityEngine.UI.Image>(), x));
            }

            Text(c, "Inamicii", 22f, k_Text, TextAlignmentOptions.Left, false);
            Text(c, "Cel mult 6 în total; primele feluri stau în față. Înfățișările orcului se împart singure.", 17f, k_TextStins, TextAlignmentOptions.Left, false);
            foreach (var f in m_Lista.inamici)
                if (f != null && m_Cati.ContainsKey(f))
                    m_TexteInamici.Add((f, Numar(c, f.nume, () => SchimbaInamic(f, -1), () => SchimbaInamic(f, 1))));

            ButonPorneste(c);
        }

        TextMeshProUGUI Numar(RectTransform c, string eticheta, UnityEngine.Events.UnityAction minus, UnityEngine.Events.UnityAction plus)
        {
            var r = Rand(c, 44f, 10f, Color.clear);
            Text(r, eticheta, 24f, k_Text, TextAlignmentOptions.Left, true);
            Buton(r, "−", minus, 44f, 44f);
            var n = Text(r, "4", 26f, k_Text, TextAlignmentOptions.Center, false);
            var le = n.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredWidth = le.minWidth = 44f;
            Buton(r, "+", plus, 44f, 44f);
            return n;
        }

        void Grila(RectTransform rand, string titlu, UnityEngine.UI.Image[] locuri, string coloane)
        {
            var g = Nou("Grila " + titlu, rand);
            var vl = g.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vl.spacing = 4f;
            vl.childControlWidth = vl.childControlHeight = true;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;
            var le = g.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredWidth = 180f;
            Text(g, titlu, 18f, k_TextStins, TextAlignmentOptions.Center, false);
            var celule = Nou("Locuri", g);
            var grid = celule.gameObject.AddComponent<UnityEngine.UI.GridLayoutGroup>();
            grid.cellSize = new Vector2(52f, 26f);
            grid.spacing = new Vector2(6f, 6f);
            grid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.MiddleCenter;
            var cle = celule.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            cle.preferredHeight = cle.minHeight = 58f;
            for (int i = 0; i < locuri.Length; i++)
            {
                var loc = Nou("Loc " + i, celule);
                locuri[i] = Fundal(loc.gameObject, k_LocGol);
            }
            Text(g, coloane, 15f, k_TextStins, TextAlignmentOptions.Center, false);
        }

        // ---- small builders

        static RectTransform Nou(string nume, Transform parinte)
        {
            var go = new GameObject(nume, typeof(RectTransform));
            go.transform.SetParent(parinte, false);
            return (RectTransform)go.transform;
        }

        static UnityEngine.UI.Image Fundal(GameObject go, Color c)
        {
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        static RectTransform Rand(RectTransform parinte, float inaltime, float spatiu, Color fundal)
        {
            var r = Nou("Rand", parinte);
            if (fundal.a > 0f) Fundal(r.gameObject, fundal);
            var hl = r.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            hl.spacing = spatiu;
            hl.padding = fundal.a > 0f ? new RectOffset(16, 12, 6, 6) : new RectOffset(0, 0, 0, 0);
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = true;
            var le = r.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = le.minHeight = inaltime;
            le.flexibleHeight = 0f;   // its own height, not a share of the panel (force-expand would make it flexible)
            return r;
        }

        static TextMeshProUGUI Text(RectTransform parinte, string s, float marime, Color c, TextAlignmentOptions aliniere, bool intinde)
        {
            var t = Nou("Text", parinte).gameObject.AddComponent<TextMeshProUGUI>();
            t.text = s;
            t.fontSize = marime;
            t.color = c;
            t.alignment = aliniere;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            if (intinde)
                t.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().flexibleWidth = 1f;
            return t;
        }

        static TextMeshProUGUI Buton(RectTransform parinte, string eticheta, UnityEngine.Events.UnityAction apasat, float latime, float inaltime)
        {
            var b = Nou("Buton " + eticheta, parinte);
            var img = b.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.color = k_Buton;
            var buton = b.gameObject.AddComponent<UnityEngine.UI.Button>();
            var cb = buton.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.25f, 1.25f, 1.3f, 1f);
            cb.pressedColor = new Color(1.6f, 1.6f, 1.7f, 1f);
            cb.selectedColor = Color.white;
            cb.colorMultiplier = 1.3f;
            buton.colors = cb;
            buton.onClick.AddListener(apasat);
            buton.onClick.AddListener(() => { if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null); });   // so Space does not press it again
            var le = b.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredWidth = le.minWidth = latime;
            le.preferredHeight = le.minHeight = inaltime;
            var t = Text(b, eticheta, 22f, k_Text, TextAlignmentOptions.Center, false);
            var tr = t.rectTransform;
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = tr.offsetMax = Vector2.zero;
            return t;
        }
    }
}
#endif
