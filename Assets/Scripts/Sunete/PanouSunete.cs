using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace FangsHonor.Sunete
{
    /// <summary>
    /// The sounds panel (F3; asked by the author, 14 December 2026): every kind of sound effect with its variants, to play
    /// each and say which is liked, which not, and which one is chosen, with a note for each kind. What is said is kept in
    /// Surse/Sunete/alegeri.txt (in the Editor; in a build, beside the saves), one line for each variant marked, and a
    /// line for each note, so Claude reads it and puts the chosen ones in the game. Made at start, kept in every scene;
    /// while it is open the game takes neither its letters nor its clicks (<see cref="Retine"/>).
    /// </summary>
    public class PanouSunete : MonoBehaviour
    {
        /// <summary>While the panel is open: the rest of the game leaves the mouse alone.</summary>
        [field: Uitat("which window is open now (F3)")] public static bool Deschis { get; private set; }

        const int k_Nimic = 0, k_Place = 1, k_NuPlace = 2;
        readonly Dictionary<string, int> m_Parere = new Dictionary<string, int>();   // "<kind>|<file>" -> liked or not
        readonly Dictionary<string, string> m_Ales = new Dictionary<string, string>();   // kind -> the chosen file
        readonly Dictionary<string, string> m_Nota = new Dictionary<string, string>();   // kind -> the note
        AudioSource m_Sursa;
        AudioListener m_Ascultator;
        Vector2 m_Scroll;
        string m_Canta;   // "<kind>|<file>" playing now
        GUIStyle m_Titlu, m_Text, m_Mic, m_Fond, m_Buton, m_Rand;
        Texture2D m_TexFond, m_TexRand;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Porneste()
        {
            if (FindAnyObjectByType<PanouSunete>() != null) return;
            var go = new GameObject("Panoul sunetelor");
            DontDestroyOnLoad(go);
            go.AddComponent<PanouSunete>();
        }

        static string Fisier
        {
            get
            {
#if UNITY_EDITOR
                return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Surse", "Sunete", "alegeri.txt"));
#else
                return Path.GetFullPath(Path.Combine(Application.persistentDataPath, "alegeri_sunete.txt"));
#endif
            }
        }

        static string Nume(AudioClip c) => c != null ? c.name : "";

        void Awake()
        {
            Deschis = false;   // (left open when the last Play was stopped, it would keep the mouse and the keys of this one)
            m_Sursa = gameObject.AddComponent<AudioSource>();
            m_Sursa.playOnAwake = false;
            m_Sursa.spatialBlend = 0f;
            m_Sursa.ignoreListenerPause = true;
            m_Ascultator = gameObject.AddComponent<AudioListener>();
            m_Ascultator.enabled = false;
            Citeste();
            InputSystem.onEvent += Retine;
            SceneManager.sceneLoaded += LaScena;
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.f3Key.wasPressedThisFrame) Deschis = !Deschis;
            if (m_Esc) Deschis = m_Esc = false;   // (seen in Retine: the screen under the panel doesn't hear it)
            Asculta();
            if (m_Canta != null && !m_Sursa.isPlaying) m_Canta = null;
        }

        // something has to hear: the scene's own listener, else ours (the fight scenes have none yet)
        void Asculta()
        {
            bool altul = false;
            foreach (var a in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                if (a != m_Ascultator && a.isActiveAndEnabled) { altul = true; break; }
            m_Ascultator.enabled = !altul;
        }

        // before the new scene's first frame: with two listeners at once Unity filled the console with lines about it
        void LaScena(Scene s, LoadSceneMode m) => Asculta();

        bool m_Esc;   // pressed while the panel is open

        /// <summary>While the panel is open, what is typed and clicked in it is only its own: the game gets the keyboard with
        /// nothing but the F keys, and the mouse with no buttons. (A note with an "f" in it changed the full screen, an "i"
        /// opened the inventory, a space or a "2" answered in the talk under the panel, a click went through to a house.)
        /// The panel hears them from the window itself (OnGUI). Once, here: every screen of the game reads the keys by
        /// itself. (Marking the event as handled would not do: the Input System updates the keyboard all the same.)</summary>
        void Retine(InputEventPtr ev, InputDevice de)
        {
            if (!Deschis || !ev.IsA<StateEvent>() && !ev.IsA<DeltaStateEvent>()) return;
            if (de is Keyboard k)
            {
                if (k.escapeKey.ReadValueFromEvent(ev) > 0f) m_Esc = true;
                foreach (var t in k.allKeys)
                    if (t.keyCode < Key.F1 || t.keyCode > Key.F12) t.WriteValueIntoEvent(0f, ev);
            }
            else if (de is Mouse m)
            {
                m.leftButton.WriteValueIntoEvent(0f, ev);
                m.rightButton.WriteValueIntoEvent(0f, ev);
                m.middleButton.WriteValueIntoEvent(0f, ev);
                m.scroll.WriteValueIntoEvent(Vector2.zero, ev);
            }
        }

        // ---------------------------------------------------------------- what the author said

        void Citeste()
        {
            m_Parere.Clear(); m_Ales.Clear(); m_Nota.Clear();
            string fisier = Fisier;
#if !UNITY_EDITOR
            // nothing said in the built game yet: what was said in the Editor until it was made (Tools/unity/ConstruiesteJocul.cs)
            if (!File.Exists(fisier)) fisier = Path.Combine(Application.dataPath, "alegeri_sunete.txt");
#endif
            if (!File.Exists(fisier)) return;
            foreach (var raw in File.ReadAllLines(fisier))
            {
                if (raw.StartsWith("#") || raw.Trim().Length == 0) continue;
                var f = raw.Split('|');
                if (f[0] == "nota" && f.Length >= 3) m_Nota[f[1]] = string.Join("|", f, 2, f.Length - 2);
                else if (f[0] == "sunet" && f.Length >= 4)
                {
                    string cheie = f[1] + "|" + f[2];
                    if (f[3].Contains("place")) m_Parere[cheie] = f[3].Contains("nu-") ? k_NuPlace : k_Place;
                    if (f[3].Contains("ales")) m_Ales[f[1]] = f[2];
                }
            }
        }

        void Scrie()
        {
            var b = BancaSunete.Toate;
            var linii = new List<string>
            {
                "# Alegerile autorului din panoul sunetelor (F3). Scris de joc la fiecare schimbare.",
                "# sunet|<fel>|<fișier>|<ales, place, nu-place>   ·   nota|<fel>|<ce a scris>",
            };
            if (b != null)
                foreach (var fel in b.feluri)
                {
                    foreach (var v in fel.variante)
                    {
                        string n = Nume(v.clip), cheie = fel.cheie + "|" + n;
                        var ce = new List<string>();
                        if (m_Ales.TryGetValue(fel.cheie, out var a) && a == n) ce.Add("ales");
                        if (m_Parere.TryGetValue(cheie, out var p) && p != k_Nimic) ce.Add(p == k_Place ? "place" : "nu-place");
                        if (ce.Count > 0) linii.Add($"sunet|{fel.cheie}|{n}|{string.Join(" ", ce)}");
                    }
                    if (m_Nota.TryGetValue(fel.cheie, out var nota) && nota.Trim().Length > 0)
                        linii.Add($"nota|{fel.cheie}|{nota.Replace("\n", " ").Replace("\r", " ")}");
                }
            Directory.CreateDirectory(Path.GetDirectoryName(Fisier));
            File.WriteAllLines(Fisier, linii);
        }

        // ---------------------------------------------------------------- the panel

        void Stiluri()
        {
            if (m_Titlu != null) return;
            m_TexFond = Culoare(new Color(0.07f, 0.06f, 0.08f, 0.96f));
            m_TexRand = Culoare(new Color(1f, 1f, 1f, 0.05f));
            m_Fond = new GUIStyle(GUI.skin.box) { normal = { background = m_TexFond }, padding = new RectOffset(18, 18, 14, 14) };
            m_Titlu = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = C(new Color(1f, 0.82f, 0.45f)) } };
            m_Text = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true, normal = { textColor = C(new Color(0.93f, 0.89f, 0.8f)) } };
            m_Mic = new GUIStyle(m_Text) { fontSize = 12, normal = { textColor = C(new Color(0.7f, 0.66f, 0.6f)) } };
            m_Buton = new GUIStyle(GUI.skin.button) { fontSize = 14 };
            m_Rand = new GUIStyle { normal = { background = m_TexRand }, padding = new RectOffset(6, 6, 3, 3) };
        }

        static Color C(Color c) => Interfata.EcranulJocului.PentruOnGUI(c);

        static Texture2D Culoare(Color c)
        {
            var t = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        void OnGUI()
        {
            if (!Deschis) return;
            Stiluri();
            // made for a screen 1080 high: on a larger one (the built game in full screen) it grows with it, or its small print is lost
            float k = Mathf.Max(1f, Screen.height / 1080f), latime = Screen.width / k;
            GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
            float w = Mathf.Min(980f, latime - 40f), h = Screen.height / k - 60f;
            var r = new Rect((latime - w) * 0.5f, 30f, w, h);
            GUILayout.BeginArea(r, m_Fond);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Sunetele (F3)", m_Titlu);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Închide", m_Buton, GUILayout.Width(110f))) Deschis = false;
            GUILayout.EndHorizontal();
            GUILayout.Label("▶ ascultă. „Îmi place” / „Nu-mi place” pentru fiecare variantă, iar „Aleg” pe cea care să fie în joc. "
                            + $"Nota, dacă vrei să spui ce lipsește sau ce nu merge. Se salvează singur, în {(Application.isEditor ? "Surse/Sunete/alegeri.txt" : Fisier)}.", m_Mic);
            GUILayout.Space(8f);
            var b = BancaSunete.Toate;
            if (b == null || b.feluri.Count == 0)
            {
                GUILayout.Label("Niciun sunet încă.", m_Text);
                GUILayout.EndArea();
                return;
            }
            m_Scroll = GUILayout.BeginScrollView(m_Scroll);
            bool schimbat = false;
            foreach (var fel in b.feluri)
            {
                GUILayout.Space(10f);
                GUILayout.Label(fel.nume, m_Titlu);
                if (!string.IsNullOrEmpty(fel.descriere)) GUILayout.Label(fel.descriere, m_Mic);
                for (int i = 0; i < fel.variante.Count; i++)
                {
                    var v = fel.variante[i];
                    string n = Nume(v.clip), cheie = fel.cheie + "|" + n;
                    m_Parere.TryGetValue(cheie, out var p);
                    bool ales = m_Ales.TryGetValue(fel.cheie, out var a) && a == n;
                    GUILayout.BeginHorizontal(m_Rand);
                    var cul = GUI.color;
                    if (m_Canta == cheie) GUI.color = C(new Color(1f, 0.85f, 0.5f));
                    if (GUILayout.Button(m_Canta == cheie ? "■" : "▶", m_Buton, GUILayout.Width(40f), GUILayout.Height(26f)))
                    {
                        if (m_Canta == cheie) { m_Sursa.Stop(); m_Canta = null; }
                        else if (v.clip != null) { m_Sursa.Stop(); m_Sursa.clip = v.clip; m_Sursa.Play(); m_Canta = cheie; }
                    }
                    GUI.color = cul;
                    GUILayout.Label($"{(char)('A' + i)}.  {n}", m_Text, GUILayout.Width(300f));
                    GUILayout.Label(v.sursa, m_Mic, GUILayout.Width(220f));
                    GUILayout.FlexibleSpace();
                    GUI.color = p == k_Place ? C(new Color(0.55f, 1f, 0.5f)) : cul;
                    if (GUILayout.Button(p == k_Place ? "✔ Îmi place" : "Îmi place", m_Buton, GUILayout.Width(110f)))
                    { m_Parere[cheie] = p == k_Place ? k_Nimic : k_Place; schimbat = true; }
                    GUI.color = p == k_NuPlace ? C(new Color(1f, 0.5f, 0.45f)) : cul;
                    if (GUILayout.Button(p == k_NuPlace ? "✖ Nu-mi place" : "Nu-mi place", m_Buton, GUILayout.Width(120f)))
                    { m_Parere[cheie] = p == k_NuPlace ? k_Nimic : k_NuPlace; schimbat = true; }
                    GUI.color = ales ? C(new Color(1f, 0.82f, 0.35f)) : cul;
                    if (GUILayout.Button(ales ? "★ Ales" : "Aleg", m_Buton, GUILayout.Width(80f)))
                    {
                        if (ales) m_Ales.Remove(fel.cheie); else m_Ales[fel.cheie] = n;
                        schimbat = true;
                    }
                    GUI.color = cul;
                    GUILayout.EndHorizontal();
                }
                GUILayout.BeginHorizontal();
                GUILayout.Label("Notă:", m_Mic, GUILayout.Width(44f));
                m_Nota.TryGetValue(fel.cheie, out var nota);
                var nou = GUILayout.TextField(nota ?? "", GUILayout.Height(22f));
                if (nou != (nota ?? "")) { m_Nota[fel.cheie] = nou; schimbat = true; }
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            if (schimbat) Scrie();
        }

        void OnDestroy()
        {
            InputSystem.onEvent -= Retine;
            SceneManager.sceneLoaded -= LaScena;
            if (m_TexFond != null) Destroy(m_TexFond);
            if (m_TexRand != null) Destroy(m_TexRand);
        }
    }
}
