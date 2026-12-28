// In the Editor and in the development builds only: a final game does not have it. (UNITY_INCLUDE_INSTRUMENTATION is what
// Unity 6.8 has in place of DEVELOPMENT_BUILD; 6.7 does not define it in a build.)
#if UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_INCLUDE_INSTRUMENTATION
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using FangsHonor.Sat;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FangsHonor.Test
{
    /// <summary>
    /// The hidden check of a built game, before it takes the place of the one the author plays: started with
    /// <c>-batchmode -proba "file"</c> the game shows no window and makes no sound, walks by itself through the start menu, a new
    /// game, every view of the village, its windows, a save taken up again with "Continuă", a stretch of road, a fight and every
    /// scene of the build, and writes in that file one line for each: loaded or not, the errors, the materials whose shader is
    /// missing or broken, the texts without a font (these make it BAD) and the sprites that are null (only told: many are
    /// filled later, by code). The last line is the verdict, also the exit code (0 good, 1 bad). It touches neither the player's
    /// options nor his journey (its saves are in the tests' folder), and ends by itself in under three minutes, whatever happens.
    /// <para>With no window nothing is drawn: a wrong colour, a shadow or a blur that is missing, a text out of its box, a
    /// black screen are not seen here. For a part of that, <c>-poze "folder"</c>: after the verdict, a picture of every scene,
    /// and of a fight at night, drawn by its camera into a file (the interface hung before it, without the blur).</para>
    /// <para><c>-proba_stiute "file"</c>: pieces of errors that are known and harmless, one on a line; they don't count.</para>
    /// <para>Without <c>-batchmode</c> it is the other check, <see cref="Ecranul"/>: the game with its window, as the player has it,
    /// started on a desktop of its own that is never on the screen (joc_nou.sh --ecran).</para>
    /// Run by _teste/revizie/unelte/joc_nou.sh.
    /// </summary>
    public class ProbaAscunsa : MonoBehaviour
    {
        const float k_Secunde = 170f;      // the longest it may last, the pictures included
        const float k_Asteptare = 10f;     // the longest wait for a scene (loading it holds the frame, so it is there at once or never)

        const BindingFlags BF = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        static string Argument(string nume)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nume);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Porneste()
        {
            if (!Joc.DeProba) return;
            string fisier = Argument("-proba");
            if (fisier == null) return;
            var go = new GameObject("Proba ascunsa");
            DontDestroyOnLoad(go);
            go.AddComponent<ProbaAscunsa>().Incepe(fisier);
        }

        // ---------------------------------------------------------------- the file and the watchman

        readonly object m_Lacat = new object();
        readonly List<(string ce, string stiva)> m_Erori = new List<(string, string)>();   // since the last line
        string[] m_Stiute = new string[0];
        string m_Fisier;
        int m_Rele, m_Iertate;
        long m_Memorie, m_Video;
        System.Diagnostics.Stopwatch m_Ceas;

        void Incepe(string fisier)
        {
            m_Ceas = System.Diagnostics.Stopwatch.StartNew();
            m_Fisier = fisier;
            File.WriteAllText(fisier, "");
            string stiute = Argument("-proba_stiute");
            if (stiute != null && File.Exists(stiute))
                m_Stiute = File.ReadAllLines(stiute).Select(l => l.Trim()).Where(l => l.Length > 0 && l[0] != '#').ToArray();
            Application.logMessageReceivedThreaded += Aude;
            // the watchman is a thread of its own: it ends the game even when the game no longer moves
            new Thread(() =>
            {
                Thread.Sleep((int)(k_Secunde * 1000f));
                Scrie($"VERDICT: BAD (not done after {k_Secunde:0} seconds: ended by the watchman)");
                System.Diagnostics.Process.GetCurrentProcess().Kill();
            }) { IsBackground = true, Name = "paznicul probei" }.Start();
            // the saves of this walk go to the tests' own folder, empty at first: the start menu is a new player's
            Salvare.DeProba();
            foreach (var f in Salvare.Fisiere()) File.Delete(f);
            Scrie($"{Application.productName}, Unity {Application.unityVersion}, {(Debug.isDebugBuild ? "development" : "final")} build {Application.buildGUID}");
            Scrie($"{SystemInfo.graphicsDeviceType} on {SystemInfo.graphicsDeviceName}, quality {QualitySettings.names[QualitySettings.GetQualityLevel()]}, picture {Screen.width}x{Screen.height}");
        }

        void Scrie(string linie)
        {
            lock (m_Lacat) File.AppendAllText(m_Fisier, linie + "\n");
        }

        void Aude(string text, string stiva, LogType fel)
        {
            if (fel == LogType.Log || fel == LogType.Warning || LiniaErorii.Nevinovata(text)) return;
            lock (m_Lacat) m_Erori.Add((LiniaErorii.Pe(text, stiva), stiva));
        }

        float Ramase => k_Secunde - (float)m_Ceas.Elapsed.TotalSeconds;

        // ---------------------------------------------------------------- the walk

        IEnumerator Start()
        {
            // some of the game reads the mouse and the keys without asking whether there are any
            if (Mouse.current == null) InputSystem.AddDevice<Mouse>();
            if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>();
            if (!Application.isBatchMode)
            {
                yield return Pas("the game's screen", Ecranul(Argument("-poze") ?? Path.GetDirectoryName(Path.GetFullPath(m_Fisier))));
                Application.Quit(Verdictul());
                yield break;
            }
            InterfataSat.MouseTest = new Vector2(-9999f, -9999f);   // nothing under the mouse

            yield return Pas("the start menu", Meniul());
            yield return Pas("what the Editor gives by itself", DinEditor());
            yield return Pas("a new game", JoculNou());
            yield return Pas("the village", Satul());
            yield return Pas("the journey on the disk", Salvarea());
            yield return Pas("a stretch of road", Drumul());
            yield return Pas("a fight", Lupta());
            yield return Pas("the fighters", Luptatorii());
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string nume = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
                if (nume != Joc.ScenaMeniului && nume != Joc.ScenaInceputului) yield return Pas(nume, Scena(nume));
            }

            int cod = Verdictul();
            string poze = Argument("-poze");
            if (poze != null) yield return Pas(null, Pozele(poze));
            Application.Quit(cod);
        }

        int Verdictul()
        {
            Scrie($"frames: {QualitySettings.vSyncCount} vSync, at most {Application.targetFrameRate} a second; memory: at most {m_Memorie / 1048576} MB reserved, {m_Video / 1048576} MB of pictures on the video card");
            if (m_Iertate > 0) Scrie($"{m_Iertate} known errors were let pass (-proba_stiute)");
            Scrie(m_Rele == 0 ? $"VERDICT: good ({m_Ceas.Elapsed.TotalSeconds:0} seconds)" : $"VERDICT: BAD ({m_Rele} lines, {m_Ceas.Elapsed.TotalSeconds:0} seconds)");
            return m_Rele == 0 ? 0 : 1;
        }

        // A step, run so that an exception of its own ends only that step.
        IEnumerator Pas(string nume, IEnumerator pas)
        {
            if (nume != null && Ramase < 8f)
            {
                Rau($"{nume}: NOT REACHED, no time left");
                yield break;
            }
            var stiva = new Stack<IEnumerator>();
            stiva.Push(pas);
            while (stiva.Count > 0)
            {
                bool merge = false;
                try { merge = stiva.Peek().MoveNext(); }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    if (nume != null) Judeca(nume, "the check stopped here");
                    yield break;
                }
                if (!merge) stiva.Pop();
                else if (stiva.Peek().Current is IEnumerator altul) stiva.Push(altul);
                else yield return stiva.Peek().Current;
            }
        }

        // until it is so, that many seconds at most
        static IEnumerator PanaCand(Func<bool> asa, float secunde)
        {
            float pana = Time.realtimeSinceStartup + secunde;
            while (!asa() && Time.realtimeSinceStartup < pana) yield return null;
        }

        static IEnumerator Cadre(int cate)
        {
            for (int i = 0; i < cate; i++) yield return null;
        }

        bool m_Deschisa;   // the last scene asked for did open

        IEnumerator Asteapta(string scena, int cadre)
        {
            yield return null;
            float pana = Time.realtimeSinceStartup + Mathf.Min(k_Asteptare, Ramase - 5f);
            while (SceneManager.GetActiveScene().name != scena && Time.realtimeSinceStartup < pana) yield return null;
            m_Deschisa = SceneManager.GetActiveScene().name == scena;
            yield return Cadre(cadre);
        }

        IEnumerator Meniul()
        {
            yield return Asteapta(Joc.ScenaMeniului, 40);
            Judeca("the start menu", m_Deschisa ? null : "NOT LOADED: the game opens with " + SceneManager.GetActiveScene().name);
        }

        // what is there in the Editor without anyone asking for it, and in a built game may not be
        IEnumerator DinEditor()
        {
            // a sprite made in code, with no material of its own (the rings under the fighters), takes the light
            var s = new GameObject("proba").AddComponent<SpriteRenderer>();
            string shader = s.sharedMaterial != null && s.sharedMaterial.shader != null ? s.sharedMaterial.shader.name : "nothing";
            DestroyImmediate(s.gameObject);
            Judeca("a sprite made in code", shader.Contains("Sprite-Lit") ? null : $"it takes no light: {shader} (Assets/Scripts/Lumina/SpriteDinCod.cs)");
            yield break;
        }

        int m_Clicuri;
        Vector2 m_UndeClic;
        string m_Litere = "";

        void OnGUI()
        {
            var e = Event.current;
            if (e.rawType == EventType.MouseDown)
            {
                m_Clicuri++;
                m_UndeClic = e.mousePosition;
            }
            else if (e.rawType == EventType.KeyDown && e.character > ' ') m_Litere += e.character;
        }

        delegate bool PeFereastra(IntPtr fereastra, IntPtr nimic);
        [DllImport("user32.dll")] static extern bool EnumThreadWindows(uint fir, PeFereastra pe, IntPtr nimic);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr fereastra, uint mesaj, IntPtr w, IntPtr l);
        [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();

        // what Windows sends to the game's window for a click at x, y of it, and for a letter
        static void ApasaInFereastra(int x = 5, int y = 5)
        {
            const uint k_Miscat = 0x0200, k_Apasat = 0x0201, k_Lasat = 0x0202;   // WM_MOUSEMOVE, WM_LBUTTONDOWN, WM_LBUTTONUP
            var unde = (IntPtr)(y << 16 | x);
            EnumThreadWindows(GetCurrentThreadId(), (f, _) => PostMessage(f, k_Miscat, IntPtr.Zero, unde) | PostMessage(f, k_Apasat, (IntPtr)1, unde) | PostMessage(f, k_Lasat, IntPtr.Zero, unde) | true, IntPtr.Zero);
        }

        static void ScrieInFereastra(char litera)
        {
            const uint k_Apasat = 0x0100, k_Lasat = 0x0101, k_Litera = 0x0102;   // WM_KEYDOWN, WM_KEYUP, WM_CHAR
            var tasta = (IntPtr)char.ToUpperInvariant(litera);
            EnumThreadWindows(GetCurrentThreadId(), (f, _) => PostMessage(f, k_Apasat, tasta, (IntPtr)1) | PostMessage(f, k_Litera, (IntPtr)litera, (IntPtr)1) | PostMessage(f, k_Lasat, tasta, (IntPtr)1) | true, IntPtr.Zero);
        }

        IEnumerator JoculNou()
        {
            Joc.JocNou();
            yield return Asteapta(Joc.ScenaInceputului, 45);
            Judeca("a new game", m_Deschisa ? null : "NOT LOADED");
            if (!m_Deschisa) yield break;
            // (the cards on black that come first wait for a click: judged, then passed over)
            Judeca("a new game, the cards before Vale's room", CartoaneInceput.PeNegru ? null : "they did not come");
            CartoaneInceput.Sari = true;
            float pana = Time.realtimeSinceStartup + 10f;
            while (!PovesteaSat.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            yield return Cadre(60);
            Judeca("a new game, Vale's first thoughts", PovesteaSat.Deschisa ? null : "they did not come");
            PovesteaSat.Inchide();
        }

        IEnumerator Satul()
        {
            var sat = SatNavigare.Instanta;
            if (sat == null)
            {
                Judeca("the village", "there is no village in " + SceneManager.GetActiveScene().name);
                yield break;
            }
            foreach (var v in sat.vederi.ToList())
            {
                sat.Arata(v);
                yield return Cadre(4);
                Judeca("the village, " + v.id, null);
            }
            // the windows; without the blurred screen behind them, which waits for a frame to be drawn. (By name: a window
            // that a later step calls otherwise is only told, it does not stop the check.)
            sat.Arata(sat.start);
            PovesteaSat.Inchide();
            yield return null;
            typeof(InterfataSat).GetField("m_Fundal", BF)?.SetValue(sat.interfata, null);
            foreach (var fereastra in new[] { "DeschideInventarul", "DeschideCartea", "DeschideMeniul" })
            {
                // (with something else open, a window that never came would be taken for good)
                string peste = InterfataSat.FereastraDeschisa ? "something was already open, so it was not judged" : null;
                if (!Cheama(sat.interfata, fereastra))
                {
                    Scrie($"      (no {fereastra} in {nameof(InterfataSat)}: not opened)");
                    continue;
                }
                for (int i = 0; i < 120 && !InterfataSat.FereastraDeschisa; i++) yield return null;
                bool da = InterfataSat.FereastraDeschisa;
                yield return Cadre(20);
                Judeca("the village, " + fereastra, peste ?? (da ? null : "it did not open"));
                sat.interfata.InchideFereastra();
                for (int i = 0; i < 60 && InterfataSat.FereastraDeschisa; i++) yield return null;
            }
        }

        // The journey: saved, then taken up again with the start menu's own button; the same state, view and hour come back. (The
        // state is gathered by reflection: a field the build has left out, a value it writes otherwise, are seen here.)
        IEnumerator Salvarea()
        {
            var sat = SatNavigare.Instanta;
            if (sat == null) yield break;   // (told by the village)
            const string k_Vedere = "camera_vale";
            const float k_Ora = 24f + 20.25f;
            Povestea.Pune("proba");
            Grupul.Monede = 77;
            TimpSat.Momentul.PuneOraTotala(k_Ora);
            sat.Arata(k_Vedere);
            yield return Cadre(4);
            if (!Salvare.Acum("the hidden check"))
            {
                Judeca("the journey, saved", "it could not be written in " + Salvare.Dosar);
                yield break;
            }
            var necazuri = StareaJocului.Nemarcate();
            var inainte = StareaJocului.Aduna(necazuri);
            Joc.LaMeniu();
            yield return Asteapta(Joc.ScenaMeniului, 40);
            var continua = FindObjectsByType<LaMouse>(FindObjectsSortMode.None).FirstOrDefault(b => b.name == "Buton Continuă");
            Judeca("the start menu, a journey on the disk", !m_Deschisa ? "NOT LOADED" : continua == null ? "no „Continuă” in it" : null);
            if (continua == null) yield break;
            continua.clic();
            yield return Asteapta(Joc.ScenaInceputului, 45);
            necazuri.AddRange(Json.Diferente(inainte, StareaJocului.Aduna(necazuri)));
            string vedere = SatNavigare.Instanta != null && SatNavigare.Instanta.Curenta != null ? SatNavigare.Instanta.Curenta.id : "none";
            float ora = TimpSat.Momentul != null ? TimpSat.Momentul.OraTotalaTinta : 0f;
            if (vedere != k_Vedere) necazuri.Add($"the view is {vedere}, not {k_Vedere}");
            if (Mathf.Abs(ora - k_Ora) > 0.01f) necazuri.Add($"the hour is {ora}, not {k_Ora}");
            Judeca($"„Continuă”, {inainte.Count} saved fields", !m_Deschisa ? "NOT LOADED" : necazuri.Count > 0 ? string.Join("; ", necazuri.Take(6)) : null);
        }

        // a method called with what its parameters are when nobody gives them
        static bool Cheama(object pe, string metoda)
        {
            var m = pe?.GetType().GetMethods(BF).FirstOrDefault(x => x.Name == metoda);
            if (m == null) return false;
            m.Invoke(pe, m.GetParameters().Select(p => p.HasDefaultValue ? p.DefaultValue : p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null).ToArray());
            return true;
        }

        IEnumerator Drumul()
        {
            Joc.DeLaInceput();
            foreach (var cine in new[] { "Fratele Elian", "Finn", "Roderick", "Bram" }) Grupul.Adauga(cine);   // everyone who walks, each with his own drawing
            Povestea.Pune(InterfataSat.SemnHartaSectorului);   // Kaia has given them her map
            foreach (var c in GrupulPeDrum.Cuvinte) Povestea.Pune("fag_dat_" + c.id);   // (what each asks for at the leaving: EcranulDrumului)
            SatNavigare.Cerut = "sector";                      // the village opens on it, as after a road, without Vale's waking
            SceneManager.LoadScene(Joc.ScenaInceputului);
            yield return Asteapta(Joc.ScenaInceputului, 15);
            var harta = FindAnyObjectByType<HartaSectorului>();
            string spre = harta != null ? harta.locuri.Select(l => l.id).FirstOrDefault(harta.PornesteSpre) : null;
            if (spre == null)
            {
                Judeca("a stretch of road", "no place to set out for");
                yield break;
            }
            float pana = Time.realtimeSinceStartup + 15f;
            while ((!Calatoria.Activa || Calatoria.Mers <= 0f) && Time.realtimeSinceStartup < pana) yield return null;
            string scena = Calatoria.ScenaDrumului;
            harta.DeAproape();   // (at once: a few hours further an event stops them, and the road can't be opened over it)
            if (scena != null) yield return Asteapta(scena, 300);   // five seconds of walking
            Judeca($"a stretch of road, towards {spre}, {scena}", scena != null && m_Deschisa ? null : "the road did not open");
        }

        IEnumerator Lupta()
        {
            Joc.DeLaInceput();
            var lista = ListaLuptatori.Incarca();
            var ai = new List<FisaLuptator>();
            foreach (var f in lista.aliati)
                if (ai.Count < 3 && f != null && f.Gata && !ai.Exists(x => x.Persoana == f.Persoana)) ai.Add(f);
            AsezareLupta.Cerut = (ai, lista.inamici.Where(f => f != null && f.Gata).Take(3).ToList());
            SceneManager.LoadScene(PanouTest.ScenaLupta);
            yield return Asteapta(PanouTest.ScenaLupta, 30);
            int ture = 0;
            float pana = Time.realtimeSinceStartup + Mathf.Clamp(Ramase - 60f, 10f, 35f);
            Time.timeScale = 4f;
            while (m_Deschisa && Time.realtimeSinceStartup < pana && FindAnyObjectByType<PaginaLuptei>() == null)
            {
                if (JoacaTura()) ture++;
                yield return Cadre(8);
            }
            bool gata = FindAnyObjectByType<PaginaLuptei>() != null;
            yield return Cadre(30);
            Time.timeScale = 1f;
            Judeca($"a fight, {(gata ? "to its end" : "not to its end")}, {ture} turns of ours", !m_Deschisa ? "NOT LOADED" : ture == 0 ? "nobody's turn came" : null);
        }

        static InLupta LaRand()
        {
            var lupta = FindAnyObjectByType<LuptaPeRunde>();
            return lupta == null ? null : typeof(LuptaPeRunde).GetField("m_Curent", BF)?.GetValue(lupta) as InLupta;
        }

        // The one of ours at turn uses the first ability that has a foe to hit, or waits; false = it is nobody's of ours turn.
        static bool JoacaTura()
        {
            var lupta = FindAnyObjectByType<LuptaPeRunde>();
            var ui = FindAnyObjectByType<InterfataLupta>();
            var asezare = FindAnyObjectByType<AsezareLupta>();
            if (lupta == null || ui == null || asezare == null) return false;
            var cine = LaRand();
            if (cine == null || !cine.aliat || typeof(InterfataLupta).GetField("m_AlJucatorului", BF)?.GetValue(ui) is not true
                || typeof(LuptaPeRunde).GetField("m_DeFacut", BF)?.GetValue(lupta) != null) return false;
            foreach (var a in cine.active)
            {
                if (!ReguliLupta.PoateFolosi(cine, a, asezare)) continue;
                var tinta = ReguliLupta.Tinte(cine, a, asezare).Find(x => !x.aliat);
                if (tinta == null) continue;
                ui.laAbilitate(a);
                ui.laTinta(tinta);
                return true;
            }
            ui.laAsteapta();
            return true;
        }

        IEnumerator Luptatorii()
        {
            var lista = ListaLuptatori.Incarca();
            foreach (var f in lista.aliati.Concat(lista.inamici))
                if (f != null && f.Gata) Judeca("fighter " + f.nume, null, f.prefab.GetComponentsInChildren<Component>(true));
            yield return null;
        }

        IEnumerator Scena(string nume)
        {
            Joc.DeLaInceput();
            SceneManager.LoadScene(nume);
            yield return Asteapta(nume, 25);
            Judeca("scene " + nume, m_Deschisa ? null : "NOT LOADED");
        }

        // ---------------------------------------------------------------- what is wrong in what is loaded now

        void Rau(string linie)
        {
            m_Rele++;
            Scrie("BAD  " + linie);
        }

        readonly HashSet<string> m_Spuse = new HashSet<string>();   // what has been told once of a scene is not told for each of its views

        /// <summary>One line about everything loaded now (or about <paramref name="doar"/>), with what went wrong since the last
        /// one; <paramref name="necaz"/> = the step itself did not do what it should.</summary>
        void Judeca(string nume, string necaz, Component[] doar = null)
        {
            var toate = doar ?? FindObjectsByType<Component>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var shadere = new List<string>();
            var fonturi = new List<string>();
            var goale = new List<string>();
            int desenate = 0, texte = 0;
            foreach (var c in toate)
            {
                if (c is Renderer r)
                {
                    desenate++;
                    bool seVede = r.enabled && r.gameObject.activeInHierarchy;
                    var m = r.sharedMaterials;
                    for (int i = 0; i < m.Length; i++)
                        if (m[i] != null) Shaderul(m[i], c, shadere);
                        else if (i == 0 && seVede && r is not SpriteMask) shadere.Add(Calea(c) + " (no material)");
                    if (seVede && r is SpriteRenderer s && s.sprite == null && s.color.a > 0f) goale.Add(Calea(c));
                }
                else if (c is TMP_Text t)
                {
                    texte++;
                    if (t.fontSharedMaterial != null) Shaderul(t.fontSharedMaterial, c, shadere);
                    if (t.isActiveAndEnabled && (t.font == null || t.fontSharedMaterial == null)) fonturi.Add(Calea(c));   // (one that never showed takes its font when it does)
                }
                else if (c is TMP_SubMeshUI sub)
                {
                    if (sub.sharedMaterial != null) Shaderul(sub.sharedMaterial, c, shadere);
                }
                else if (c is Graphic g && g.material != null) Shaderul(g.material, c, shadere);
            }
            string scena = SceneManager.GetActiveScene().name;
            foreach (var l in new[] { shadere, fonturi, goale }) l.RemoveAll(x => !m_Spuse.Add($"{scena}|{x}"));
            m_Memorie = Math.Max(m_Memorie, Profiler.GetTotalReservedMemoryLong());
            long video = Profiler.GetAllocatedMemoryForGraphicsDriver();
            m_Video = Math.Max(m_Video, video);

            var erori = new Dictionary<string, (int cate, string stiva)>();
            lock (m_Lacat)
            {
                foreach (var (ce, stiva) in m_Erori)
                    if (Array.Exists(m_Stiute, s => ce.Contains(s))) m_Iertate++;
                    else erori[ce] = erori.TryGetValue(ce, out var e) ? (e.cate + 1, e.stiva) : (1, stiva);
                m_Erori.Clear();
            }
            string linie = $"{nume} · {desenate} drawn things, {texte} texts · errors {erori.Values.Sum(e => e.cate)} · materials {shadere.Count} · fonts {fonturi.Count} · null sprites {goale.Count} · pictures {video / 1048576} MB · at {m_Ceas.Elapsed.TotalSeconds:0.0} s";
            if (necaz != null) linie += " · " + necaz;
            if (necaz != null || erori.Count + shadere.Count + fonturi.Count > 0) Rau(linie);
            else Scrie("ok   " + linie);
            foreach (var e in erori.Take(12))
            {
                Scrie($"      error{(e.Value.cate > 1 ? $" ({e.Value.cate} times)" : "")}: {e.Key}");
                foreach (var s in (e.Value.stiva ?? "").Split('\n').Where(s => s.Trim().Length > 0).Take(4)) Scrie("          " + s.Trim());
            }
            Spune("material", shadere);
            Spune("text without a font", fonturi);
            Spune("null sprite", goale);
        }

        void Spune(string ce, List<string> care)
        {
            if (care.Count > 0) Scrie($"      {ce}: {string.Join("; ", care.Take(8))}{(care.Count > 8 ? $"; and {care.Count - 8} more" : "")}");
        }

        static void Shaderul(Material m, Component pe, List<string> rele)
        {
            if (m.shader == null) rele.Add($"{Calea(pe)} ({m.name}: no shader)");
            else if (m.shader.name == "Hidden/InternalErrorShader") rele.Add($"{Calea(pe)} ({m.name}: the error shader)");
            else if (!m.shader.isSupported && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null) rele.Add($"{Calea(pe)} ({m.name}: {m.shader.name} does not run on this card)");
        }

        static string Calea(Component c)
        {
            var t = c.transform;
            return t.parent == null ? t.name : t.parent.parent == null ? $"{t.parent.name}/{t.name}" : $"{t.root.name}/../{t.parent.name}/{t.name}";
        }

        // ---------------------------------------------------------------- the real screen (with a window)

        string m_Poze;
        int m_CatePoze;

        /// <summary>What the check without a window can't see: the size of the picture in full screen and in a window, the start menu
        /// and its buttons, the cards before Vale's room, the windows with the blurred place behind them, the book's pages, the
        /// village's own screens, Brother Elian joining by his talk, the journey left through the menu and taken up again
        /// with "Continuă", F2 and a fight started from it, the glow round a fighter under the mouse, F3 and whether it hears the
        /// window, the line of an error, the road, the places taken before one of its fights. Keys and clicks go through the Input
        /// System, as the player's. Every screen is kept as a picture, numbered, to be looked at.</summary>
        IEnumerator Ecranul(string folder)
        {
            m_Poze = folder;
            Directory.CreateDirectory(folder);
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;   // (its window is never in front)
            yield return Asteapta(Joc.ScenaMeniului, 100);
            Marimea("full screen", true);
            yield return Captura("meniu");
            // (F keeps what the player chose: his choice is put back as it was)
            const string k_Ales = "optiuni.ecran_complet";
            int ales = PlayerPrefs.GetInt(k_Ales, -1);
            yield return Apasa(Key.F);
            yield return Cadre(30);
            Marimea("F: the window", false);
            yield return Captura("fereastra");
            yield return Apasa(Key.F);
            yield return Cadre(30);
            Marimea("F: full screen again", true);
            if (ales < 0) PlayerPrefs.DeleteKey(k_Ales); else PlayerPrefs.SetInt(k_Ales, ales);
            PlayerPrefs.Save();
            yield return Clic("Opțiuni");
            yield return Cadre(30);
            yield return Captura("optiuni");
            Judeca("the start menu's options", FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).Any(t => t.text.Contains("Sunet")) ? null : "a click on „Opțiuni” did not open them");
            yield return Apasa(Key.Escape);

            // „Joc nou”: the book comes to the middle and opens; a leaf turned, the run to the map, „Sari peste” from the contents
            yield return Clic("Joc nou");
            yield return PanaCand(() => Cronica.Acum != null && Cronica.Acum.Asezata, 12f);
            var carte = Cronica.Acum;
            bool deschisa = carte != null && carte.Asezata;
            yield return Cadre(60);
            yield return Captura("cartea_cuprins");
            if (deschisa)
            {
                yield return Apasa(Key.RightArrow);
                yield return Cadre(26);
                yield return Captura("cartea_foaia");
                yield return PanaCand(() => carte.Asezata, 5f);
                int dupa = carte.Foaia;
                bool semne = !Scris("Cuprins", true);   // (one button, on every leaf but the contents)
                yield return Clic("Cuprins");
                yield return PanaCand(() => carte.Asezata, 6f);
                yield return Cadre(20);
                semne |= carte.Foaia != 0 || FindObjectsByType<RectTransform>(FindObjectsSortMode.None).Any(r => r.name == "Buton Cuprins" && r.GetComponent<CanvasGroup>().alpha > 0f);
                yield return Clic("Harta Aldenorului");
                yield return Cadre(30);
                yield return Captura("cartea_fuga");
                yield return PanaCand(() => carte.Asezata, 6f);
                yield return Cadre(20);
                yield return Captura("cartea_harta");
                Judeca("the book: an arrow, „Cuprins”, a row of the contents", dupa != 1 ? $"the arrow turned to leaf {dupa}" : semne ? "„Cuprins” is not there, or stays on the contents" : carte.Foaia != carte.Foi - 1 ? $"the map's row led to leaf {carte.Foaia}" : null);
                yield return Clic("Cuprins");
                yield return PanaCand(() => carte.Asezata, 6f);
            }
            Judeca("the book at „Joc nou”", deschisa ? null : "it did not open");
            yield return Clic("Sari peste");
            // (with the author's opening films in their folder: each is passed over, and no cards come after them)
            bool filme = FilmeInceput.CeleGasite().Count > 0;
            for (int i = 0; i < 12 && filme && SceneManager.GetActiveScene().name == Joc.ScenaMeniului; i++)
            {
                yield return Cadre(50);
                if (i == 1) yield return Captura("filmul");
                yield return Apasa(Key.Escape);
            }

            // the cards on black before Vale's room: the first one, a click for the second, Esc past the others
            yield return Asteapta(Joc.ScenaInceputului, 90);
            yield return Captura("joc_nou_cartoane");
            bool intaiul = CartoaneInceput.PeNegru && Scris("Mă cheamă Vale Lightfinder");
            yield return ClicLa(new Vector2(Screen.width, Screen.height) * 0.5f);
            yield return Cadre(90);
            bool alDoilea = Scris("au venit orcii");
            yield return Apasa(Key.Escape);
            yield return Muta(new Vector2(4f, Screen.height - 4f));
            float pana = Time.realtimeSinceStartup + 10f;
            while (!PovesteaSat.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            Judeca("the cards before Vale's room", filme ? null : !intaiul ? "the first one did not come" : !alDoilea ? "a click did not bring the second" : CartoaneInceput.Deschise ? "Esc did not end them" : null);
            yield return Cadre(90);
            yield return Captura("joc_nou");
            Judeca("a new game", m_Deschisa && PovesteaSat.Deschisa ? null : "Vale's first thoughts did not come");
            // the talk taken back a line by the wheel, and on again by Space
            if (PovesteaSat.Deschisa)
            {
                var mijloc = new Vector2(Screen.width, Screen.height) * 0.5f;
                yield return Apasa(Key.Space);
                yield return Cadre(10);
                InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = mijloc, scroll = new Vector2(0f, 1f) });
                yield return Cadre(2);
                yield return Muta(mijloc);
                yield return Cadre(20);
                var vorba = FindAnyObjectByType<DialogSat>();
                bool inapoi = vorba != null && vorba.InTrecut && Scris("citit", true);
                yield return Captura("replica_trecuta");
                yield return Apasa(Key.Space);
                yield return Cadre(10);
                Judeca("a line of a talk, looked at again", !inapoi ? "the wheel did not bring it back" : vorba.InTrecut || Scris("citit", true) ? "Space did not come back to the talk" : null);
            }
            PovesteaSat.Inchide();
            var sat = SatNavigare.Instanta;
            if (sat == null) yield break;
            sat.Arata("harta");
            yield return Cadre(60);
            yield return Captura("harta");
            yield return Fps("the village's map");
            foreach (var (tasta, nume) in new[] { (Key.I, "inventar"), (Key.C, "cartea") })
            {
                yield return Apasa(tasta);
                yield return Cadre(60);
                yield return Captura(nume);
                var fundal = typeof(InterfataSat).GetField("m_Fundal", BF)?.GetValue(sat.interfata) as RawImage;
                Judeca("the key " + tasta, !InterfataSat.FereastraDeschisa ? "it opened nothing" : fundal == null || fundal.texture == null ? "no blurred place behind the window" : null);
                sat.interfata.InchideFereastra();
                yield return Cadre(30);
            }
            yield return EcranulCartii(sat);
            yield return EcranulSatului(sat);

            // Vale has been alone until now: Brother Elian joins at the end of his talk (Space for the next words, 1 for an answer,
            // Esc for „La revedere.”)
            bool singur = Grupul.Membri.Count == 1;
            PovesteaSat.Deschide("elian");
            pana = Time.realtimeSinceStartup + 15f;
            while (PovesteaSat.Deschisa && !Grupul.InGrup("Fratele Elian") && Time.realtimeSinceStartup < pana)
            {
                yield return Apasa(Key.Space);
                yield return Apasa(Key.Digit1);
            }
            yield return Cadre(40);
            yield return Apasa(Key.Escape);
            yield return Cadre(20);
            yield return Captura("elian_vine");
            Judeca("Brother Elian joins by his talk", !singur ? "Vale was not alone before it" : !Grupul.InGrup("Fratele Elian") ? "he did not join" : PovesteaSat.Deschisa ? "Esc did not end the talk" : null);

            // the journey left through the menu (it is saved then), and taken up again
            sat.interfata.DeschideMeniul();
            yield return Cadre(60);
            yield return Captura("meniul_din_joc");
            yield return Clic("Meniul principal");
            yield return Cadre(20);
            yield return Captura("plecarea");
            yield return Clic("Mergi la meniu");
            yield return Asteapta(Joc.ScenaMeniului, 100);
            yield return Captura("meniu_continua");
            yield return Clic("Continuă");
            yield return Asteapta(Joc.ScenaInceputului, 90);
            yield return Captura("continuat");
            var acum = SatNavigare.Instanta;
            Judeca("„Continuă”", m_Deschisa && acum != null && acum.Curenta != null && acum.Curenta.id == "harta" ? null : "it did not come back to the village's map");

            yield return Apasa(Key.F2);
            yield return Cadre(20);
            yield return Captura("F2");
            yield return Clic("Pornește lupta");
            pana = Time.realtimeSinceStartup + 10f;
            while (LaRand() == null && Time.realtimeSinceStartup < pana) yield return null;
            Judeca("F2, „Pornește lupta”", LaRand() != null ? null : "no fight began");
            yield return Apasa(Key.F2);
            for (int i = 0; i < 900 && !AlNostru(); i++) yield return null;   // (a turn of ours: whom the mouse is over then glows)
            yield return Cadre(30);
            yield return Captura("lupta");
            yield return Fps("a fight");
            var asezare = FindAnyObjectByType<AsezareLupta>();
            var dusman = FindObjectsByType<InLupta>(FindObjectsSortMode.None).FirstOrDefault(l => !l.aliat && l.Viu);
            if (dusman != null && Camera.main != null)
            {
                yield return Muta(Camera.main.WorldToScreenPoint(dusman.Margini().center));
                yield return Cadre(30);
                yield return Captura("sub_mouse");
            }

            // the game's menu, over a fight that stands still for it
            yield return Apasa(Key.Escape);
            yield return Cadre(30);
            yield return Captura("lupta_meniul");
            bool sta = MeniulJocului.Deschis != null && Time.timeScale == 0f;
            yield return Apasa(Key.Escape);
            yield return Cadre(5);
            Judeca("the menu in a fight", !sta ? "Esc did not open it over a fight standing still" : MeniulJocului.Deschis != null || Time.timeScale == 0f ? "after it the fight does not go on" : null);

            yield return Fiarele();
            yield return LovituraPregatita();

            yield return Apasa(Key.F3);
            yield return Cadre(10);
            yield return Captura("F3");
            // the button „Închide”, at the right end of the panel's first row; the picture stands in the middle of the window,
            // between its bands, and the mouse has to be counted from the picture's corner
            int banda = Screen.fullScreen ? Mathf.Max(0, (Screen.mainWindowDisplayInfo.height - Screen.height) / 2) : 0;
            float marit = Mathf.Max(1f, Screen.height / 1080f);
            int x = Mathf.RoundToInt((Screen.width / marit + 980f) / 2f * marit - (18f + 55f) * marit), y = Mathf.RoundToInt((30f + 14f + 14f) * marit);
            m_Clicuri = 0;
            m_Litere = "";
            ScrieInFereastra('g');
            yield return Cadre(5);
            ApasaInFereastra(x, y + banda);
            yield return Cadre(10);
            var soarece = Mouse.current.position.ReadValue();
            Scrie($"      F3: a click sent to the window at ({x}, {y + banda}), under a band of {banda}: OnGUI heard {m_Clicuri}, at {m_UndeClic}, the Input System has the mouse at ({soarece.x:0}, {Screen.height - soarece.y:0}) from the top; of the letter g, „{m_Litere}”");
            Judeca("F3 hears the window", !Sunete.PanouSunete.Deschis ? null : m_Clicuri == 0 ? "OnGUI is deaf: nothing in the panel can be clicked" : "a click on „Închide” did not close it");
            if (Sunete.PanouSunete.Deschis) yield return Apasa(Key.F3);

            const string k_Eroare = "eroare de probă, scrisă anume";
            Debug.LogException(new Exception(k_Eroare));
            yield return Cadre(5);
            yield return Captura("eroare");
            lock (m_Lacat) m_Erori.RemoveAll(e => e.ce.Contains(k_Eroare));
            yield return Apasa(Key.F4);
            yield return Cadre(5);
            yield return Captura("eroare_F4");

            yield return EcranulDrumului();
            yield return EcranulPregatirii();
            yield return EcranulAnimalelor();
            yield return Cadre(20);
            yield return EcranulApelor();
        }

        // The book, by the mouse and the keys: from the mission's page, where C opens on the first day, the place of its step lit on the
        // map and back; then a person's page with his face in ink, the abilities, one of them put aside and taken back, and the journal
        IEnumerator EcranulCartii(SatNavigare sat)
        {
            RectTransform Piesa(string nume) => FindAnyObjectByType<CarteaJocului>() is { } c ? c.GetComponentsInChildren<RectTransform>().FirstOrDefault(r => r.name == nume) : null;
            yield return Apasa(Key.C);
            yield return Cadre(30);
            RectTransform romb = null;   // (the book's first opening takes a while)
            for (int i = 0; i < 150 && romb == null; i++)
            {
                yield return null;
                romb = FindAnyObjectByType<CarteaJocului>() is { } cartea ? cartea.GetComponentsInChildren<RectTransform>().FirstOrDefault(r => r.name.StartsWith("Romb ")) : null;
            }
            bool are = romb != null, inainte = sat.interfata.NotaSeVede;   // (a click writes the page anew: the rhomb itself goes)
            if (romb != null) yield return ClicPe(romb);
            yield return Cadre(40);
            Judeca("a mission followed, by its rhomb", !are ? "no rhomb before it" : inainte ? "its step was on the screen before" : !sat.interfata.NotaSeVede ? "its step did not come on the screen" : null);
            yield return Clic("Arată pe hartă");
            yield return Cadre(50);
            yield return Captura("cartea_pe_harta");
            bool aprins = sat.interfata.SeArataLocul;
            yield return Apasa(Key.Escape);
            yield return Cadre(30);
            Judeca("a step's place on the map, from the book", !aprins ? "it was not lit" : !CarteaJocului.Deschisa ? "Esc did not come back to the book" : null);

            yield return Apasa(Key.Digit1);
            yield return Cadre(60);
            yield return Captura("cartea_om");
            var fata = Piesa("Portret");
            Judeca("a person's page in the book", fata == null ? "no face on it" : fata.GetComponent<Image>().sprite is { } d && d.name.EndsWith("(desen)") ? null : "his face is not drawn in ink");

            yield return Apasa(Key.Digit2);
            yield return Cadre(30);
            var garda = Piesa("Abilitate Garda");
            if (garda != null) yield return ClicPe(garda);
            yield return Cadre(40);   // (a second click within a third of a second would not count)
            bool lasata = Scris("2 din 4 active");
            yield return Captura("cartea_abilitati");
            if (garda != null) yield return ClicPe(garda);
            yield return Cadre(20);
            Judeca("the abilities in the book", garda == null ? "Vale has no „Garda” there" : !lasata ? "a click did not put it aside" : !Scris("3 din 4 active") ? "a second click did not take it back" : null);

            yield return Apasa(Key.Digit4);
            yield return Cadre(40);
            yield return Captura("cartea_jurnal");
            Judeca("the journal in the book", Scris("Până aici") ? null : "it has not its first page");
            sat.interfata.InchideFereastra();
            yield return Cadre(30);
        }

        // The village's own screens, by the mouse and the keys: someone under the mouse in the tavern's hall (only the outline),
        // the faces over a place, a way that is lit, the whole village while Tab is held, the bed's board, and the morning after; back
        // on the map at the end
        IEnumerator EcranulSatului(SatNavigare sat)
        {
            var mz = TimpSat.Momentul;
            mz.SeteazaOra(19f);
            sat.Arata("taverna_parter");
            yield return Cadre(60);
            var agnes = sat.Curenta.GetComponentsInChildren<TintaSat>().FirstOrDefault(t => t.discutie == "agnes" && t.GetComponent<PersonajSat>().Aici);
            if (agnes != null) yield return Muta(sat.cam.WorldToScreenPoint(agnes.Margini.center));
            yield return Cadre(40);
            yield return Captura("sala_tavernei");
            Judeca("someone in the village under the mouse", agnes == null ? "Agnes is not in the hall at 19:00" : !agnes.Sub ? "the mouse is not on her" : Scris("Agnes") ? "her name is written" : agnes.straluciri.Count == 0 || agnes.straluciri[0].color.a < 0.5f ? "her outline is not lit" : null);
            yield return Fps("the tavern's hall");

            sat.Arata("harta");
            mz.SeteazaOra(13f);
            yield return Cadre(20);
            var fete = FindAnyObjectByType<FeteleLocului>();
            var piata = sat.Curenta.GetComponentsInChildren<TintaSat>().FirstOrDefault(t => t.loc == "piata");
            if (piata != null) yield return Muta(sat.cam.WorldToScreenPoint(piata.Margini.center));
            yield return Cadre(40);
            yield return Captura("piata_fete");
            Judeca("the faces over a place", fete == null || piata == null || !piata.Sub ? "the mouse is not on the market" : !fete.Pe(piata) ? "nobody's face over it at 13:00" : null);
            var drum = sat.Curenta.GetComponentsInChildren<TintaSat>().FirstOrDefault(t => t.loc == "marginea");
            if (drum != null) yield return Muta(sat.cam.WorldToScreenPoint(drum.Margini.center));
            yield return Cadre(40);
            yield return Captura("spre_marginea");
            Judeca("the way to the village's edge", drum == null || !drum.Sub ? "the mouse is not on it" : drum.straluciri.Count == 0 || drum.straluciri[0].color.a < 0.3f ? "it is not lit" : null);
            yield return Muta(new Vector2(4f, Screen.height - 4f));
            yield return Cadre(40);
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Tab));
            yield return Cadre(40);
            yield return Captura("tab_tot_satul");
            var tot = FindAnyObjectByType<PrivireAnsamblu>();
            bool deschisa = tot != null && tot.Deschisa;
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            yield return Cadre(10);
            Judeca("the whole village, Tab held", !deschisa ? "it did not open" : tot.Deschisa ? "it did not close with the key" : null);

            // the clock opens the calendar on today; the first stop of Act 1 goes to its month, a painting there opens large; Esc closes one at a time
            var ceas = FindAnyObjectByType<SemneleZilei>();
            if (ceas != null) yield return ClicPe(ceas.Ora);
            yield return Cadre(60);
            yield return Captura("calendar_azi");
            bool azi = Scris("Brumărel 1112");
            int popasuri = FindObjectsByType<RectTransform>(FindObjectsSortMode.None).Count(r => r.name.StartsWith("Popas "));
            Judeca("the calendar's thread of time", popasuri == 14 ? null : $"{popasuri} stops on it, not 14");
            Judeca("the chapters' plates are gone from the thread", Scris("Actul 1", true) || Scris("Prologul", true) ? "one of them is still there" : null);
            var gustar = FindObjectsByType<RectTransform>(FindObjectsSortMode.None).FirstOrDefault(r => r.name == "Popas a01_painea");
            if (gustar != null) yield return ClicPe(gustar);
            yield return Cadre(60);
            yield return Captura("calendar_actul1");
            var painea = FindObjectsByType<RawImage>().FirstOrDefault(r => r.name == "a01_painea");
            if (painea != null) yield return ClicPe(painea.rectTransform);
            yield return Cadre(60);
            yield return Captura("calendar_intamplare");
            bool mare = Scris("Pâinea mamei");
            yield return Apasa(Key.Escape);
            yield return Cadre(30);
            bool inca = Ferestre.Deschisa<CalendarulJocului>() && !Scris("Pâinea mamei");
            yield return Apasa(Key.Escape);
            yield return Cadre(30);
            Judeca("the calendar", !azi ? "a click on the clock did not open it on Brumărel" : !mare ? "the first day of Act 1 did not open" : !inca ? "Esc closed more than the painting"
                : Ferestre.Sus != null ? "Esc did not close it" : null);

            // the nights: a house under the mouse, which glows by its own night picture; the mill; the two large maps, on Aldenor's in the
            // fog, which is not drawn over it, and with nothing of the interface over a painted name
            mz.SeteazaOra(22f);
            var casa = sat.Curenta.GetComponentsInChildren<TintaSat>().FirstOrDefault(t => t.loc == "casa");
            if (casa != null) yield return Muta(sat.cam.WorldToScreenPoint(casa.Margini.center));
            yield return Cadre(40);
            yield return Captura("noaptea_casa");
            Judeca("a house by night, under the mouse", casa == null || !casa.Sub ? "the mouse is not on Vale's house"
                : casa.straluciriNoapte.Count == 0 || !casa.straluciriNoapte[0].enabled || casa.straluciri.Any(s => s.enabled) ? "it does not glow by its night picture" : null);
            yield return Muta(new Vector2(4f, Screen.height - 4f));
            int ceata = mz.vremi.FindIndex(x => x.nume == "Ceata");
            foreach (var noaptea in new[] { "moara", "sector", "aldenor" })
            {
                if (noaptea == "aldenor" && ceata >= 0) mz.AplicaVremeaAcum(ceata);
                sat.Arata(noaptea);
                yield return Cadre(60);
                yield return Captura("noaptea_" + noaptea);
            }
            Judeca("Aldenor's map", sat.interfata.NotaSeVede ? "the note stands over a painted name"
                : sat.vreme != null && sat.vreme.activeSelf ? "the fog is drawn over it" : null);
            mz.AplicaVremeaAcum(0);

            mz.SeteazaOra(21.5f);
            sat.Arata("camera_vale");
            yield return Cadre(60);
            sat.interfata.Actiune("@dormi");
            yield return Cadre(40);
            var buton = FindObjectsByType<RectTransform>(FindObjectsSortMode.None).FirstOrDefault(r => r.name == "Buton Dormi până dimineața");
            if (buton != null) yield return Muta(buton.TransformPoint(buton.rect.center));
            yield return Cadre(10);
            yield return Captura("dormi");
            Judeca("the bed", PanouMic.Deschis != null && Scris(", 07:00") && Scris("+") ? null : "its board did not open, or does not say when one wakes and what it heals");
            yield return ClicPe(buton);
            yield return Cadre(80);
            yield return Captura("somnul");
            bool doarme = ImagineaFaptei.Deschisa && FindObjectsByType<RawImage>(FindObjectsSortMode.None).Any(r => r.name == "Pictura" && r.texture != null && r.texture.name == "somn_casa_noapte");
            float pana = Time.realtimeSinceStartup + 12f;
            while ((ImagineaFaptei.Deschisa || mz.OraTotala < mz.OraTotalaTinta - 0.01f) && Time.realtimeSinceStartup < pana) yield return null;
            Judeca("Vale asleep, over the whole screen", doarme ? null : "his picture did not come");
            yield return Cadre(60);
            yield return Captura("dimineata");
            Judeca("the morning after", Mathf.Abs(mz.Ora - 7f) > 0.1f ? "it is not seven" : InterfataSat.FereastraDeschisa ? "something opened by itself" : null);
            sat.Arata("harta");
            yield return Cadre(20);
        }

        // The road's interface, by the mouse and the keys, in a journey of its own: the sheet of the hamlet with its two ways, the
        // band while they walk, something that happens, the night's camp, the page at the end of the stage, and in through its button
        IEnumerator EcranulDrumului()
        {
            Joc.DeLaInceput();
            foreach (var cine in new[] { "Fratele Elian", "Finn" }) Grupul.Adauga(cine);
            Povestea.Pune(InterfataSat.SemnHartaSectorului);
            Povestea.Pune(Calatoria.SemnLoc("loc_copac"));   // (the big tree, an hour out of Baum, stops them only the first time)
            SatNavigare.Cerut = "sector";
            SceneManager.LoadScene(Joc.ScenaInceputului);
            yield return Asteapta(Joc.ScenaInceputului, 60);
            var harta = FindAnyObjectByType<HartaSectorului>();
            var nume = FindObjectsByType<RectTransform>(FindObjectsSortMode.None).FirstOrDefault(r => r.name == "Nume satuc");
            if (harta == null || nume == null)
            {
                Judeca("the sector's map", "it did not open, or the hamlet has no name on it");
                yield break;
            }
            // (a mission's place shown from the book puts a layer under the map: the camp must still come over all of it)
            yield return Apasa(Key.C);
            yield return PanaCand(() => CarteaJocului.Deschisa, 5f);
            yield return Cadre(40);
            if (Scris("Arată pe hartă"))
            {
                yield return Clic("Arată pe hartă");
                yield return Cadre(40);
                yield return Apasa(Key.Escape);
                yield return Cadre(30);
            }
            if (CarteaJocului.Deschisa) yield return Apasa(Key.Escape);
            yield return Cadre(30);
            // the names: hidden until the small button shows them
            var grupNume = nume.GetComponent<CanvasGroup>();
            bool ascunse = grupNume.alpha < 0.05f;
            yield return Clic("Arată denumirile");
            yield return Cadre(40);
            yield return Captura("harta_cu_nume");
            Judeca("the names of the map", !ascunse ? "they stand on it from the start" : grupNume.alpha < 0.95f ? "the button does not show them" : !Scris("Ascunde denumirile") ? "the button still says \"Arată\"" : null);
            yield return ClicPe(nume);
            yield return Cadre(40);
            bool foaia = harta.FoaieDeschisa;
            yield return ClicPe(FindObjectsByType<RectTransform>(FindObjectsSortMode.None).FirstOrDefault(r => r.name == "Inchide" && r.parent.name == "Cardul locului"));
            yield return Cadre(30);
            Judeca("a place's sheet and its X", !foaia ? "a click on the hamlet did not open it" : harta.FoaieDeschisa ? "the X did not close it" : null);
            yield return ClicPe(nume);
            yield return Cadre(40);
            yield return Captura("foaia_drumului");
            yield return Clic("Ocolește podul");
            yield return Cadre(20);
            if (PanouMic.Deschis != null) yield return Apasa(Key.Digit1);   // too few rations: they set out all the same
            float pana = Time.realtimeSinceStartup + 5f;
            while (!PovesteaSat.Deschisa && !Calatoria.Activa && Time.realtimeSinceStartup < pana) yield return null;
            yield return Vorba("cuvantul_dat");
            Judeca("what each asks for at the leaving", PovesteaSat.Deschisa ? "the talk did not end" : GrupulPeDrum.DeIntrebat ? "somebody was not asked" : null);
            pana = Time.realtimeSinceStartup + 10f;
            while ((!Calatoria.Activa || Calatoria.Mers < 1f) && Time.realtimeSinceStartup < pana) yield return null;
            yield return Captura("in_mers");
            Judeca("setting out from a place's sheet", Calatoria.Activa && Calatoria.Mers >= 1f ? null : "they did not set out");
            if (!Calatoria.Activa) yield break;

            Calatoria.Fortat = "lupi";
            pana = Time.realtimeSinceStartup + 10f;
            while (!PanouEveniment.Deschis && Time.realtimeSinceStartup < pana) yield return null;
            yield return Cadre(40);
            yield return Captura("intamplare");
            Judeca("something happens on the road", PanouEveniment.Deschis ? null : "it did not come");
            yield return Apasa(Key.Digit4);   // (Finn leads them away)
            yield return Cadre(30);
            yield return Apasa(Key.Space);
            pana = Time.realtimeSinceStartup + 5f;
            while (PanouEveniment.Deschis && Time.realtimeSinceStartup < pana) yield return null;

            // a night behind them, and the end of the way near
            yield return TabaraDeNoapte();
            typeof(Calatoria).GetProperty("Mers", BF)?.SetValue(null, Mathf.Max(Calatoria.Mers, Calatoria.Plan.oreMers - 0.3f));
            Calatoria.Reprogrameaza(TimpSat.Momentul.OraTotala);
            pana = Time.realtimeSinceStartup + 15f;
            while (!PaginaDrumului.Deschisa && !PovesteaSat.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            yield return Vorba("cuvantul_tinut");
            Judeca("the word given, answered at the end of a stage", GrupulPeDrum.Cuvinte.Any(c => GrupulPeDrum.Dat(c) && !GrupulPeDrum.Spus(c) && Grupul.InGrup(c.nume)) ? "somebody did not say what he thinks of it" : null);
            pana = Time.realtimeSinceStartup + 10f;
            while (!PaginaDrumului.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            yield return Cadre(60);
            yield return Captura("pagina_etapei");
            Judeca("the page at the end of a stage", PaginaDrumului.Deschisa ? null : "it did not open");
            yield return Apasa(Key.Enter);
            yield return Cadre(120);
            yield return Captura("in_rast");
            var sat = SatNavigare.Instanta;
            Judeca("into the hamlet, from the page", sat != null && sat.Curenta != null && sat.Curenta.id == "satuc" ? null : $"the view is {sat?.Curenta?.id}");

            // from place to place: straight round the bridge nothing opened at the castle; chosen on the map, what is in it opens there
            bool pastrat = Calatoria.LocNevazut("castel_poarta") != null;
            if (sat != null) sat.Arata("sector");
            yield return Cadre(30);
            harta = FindAnyObjectByType<HartaSectorului>();
            if (harta != null && harta.PornesteSpre("castel"))
            {
                pana = Time.realtimeSinceStartup + 6f;
                while (!Calatoria.Activa && Time.realtimeSinceStartup < pana) yield return null;
                if (Calatoria.Activa)
                {
                    typeof(Calatoria).GetProperty("Mers", BF)?.SetValue(null, Calatoria.Plan.oreMers - 0.2f);
                    TimpSat.Momentul.SeteazaOra(10f);
                    Calatoria.Reprogrameaza(TimpSat.Momentul.OraTotala);
                }
                pana = Time.realtimeSinceStartup + 10f;
                while (!PanouEveniment.Deschis && Time.realtimeSinceStartup < pana) yield return null;
                yield return Cadre(50);
                yield return Captura("la_castel");
            }
            Judeca("from place to place, what is in the castle", !pastrat ? "it was lost on the way round the bridge" : !PanouEveniment.Deschis || !Scris("Castelul de pe stâncă") ? "it did not open at the arrival" : null);
        }

        // The waters crossed on the road seen up close: the stone bridge, then the ford, with the group in the middle of each
        IEnumerator EcranulApelor()
        {
            foreach (var (de, spre, poza, unde) in new[] { ("pod", "satuc", "podul_de_piatra", new Vector2(577f, 705f)), ("pod", "castel", "vadul", new Vector2(748f, 557f)) })
            {
                string ce = "across a water, " + poza;
                Joc.DeLaInceput();
                foreach (var cine in new[] { "Fratele Elian", "Finn" }) Grupul.Adauga(cine);
                foreach (var s in new[] { InterfataSat.SemnHartaSectorului, "pod_bariera", "pod_liber" }) Povestea.Pune(s);
                foreach (var c in GrupulPeDrum.Cuvinte) Povestea.Pune("fag_dat_" + c.id);
                Grupul.Ratii = 20;
                HartaSectorului.LoculGrupului = de;
                SatNavigare.Cerut = "sector";
                SceneManager.LoadScene(Joc.ScenaInceputului);
                yield return Asteapta(Joc.ScenaInceputului, 40);
                if (PanouMic.Deschis != null) yield return Apasa(Key.Enter);   // (the news of the bridge)
                yield return Cadre(30);
                var harta = FindAnyObjectByType<HartaSectorului>();
                if (harta == null || !harta.PornesteSpre(spre))
                {
                    Judeca(ce, "they did not set out");
                    continue;
                }
                float pana = Time.realtimeSinceStartup + 6f;
                while (!Calatoria.Activa && Time.realtimeSinceStartup < pana) yield return null;
                if (Calatoria.Plan == null)
                {
                    Judeca(ce, "no way under way");
                    continue;
                }
                // to the middle of the water, as the marker stands on the map
                float mers = 0f, aproape = float.MaxValue;
                for (int i = 0; i <= 400; i++)
                {
                    float d = Vector2.Distance(HartaSectorului.PeCale(Calatoria.Plan.puncte, i / 400f), unde);
                    if (d < aproape) (aproape, mers) = (d, Calatoria.Plan.OreLaLungime(i / 400f));
                }
                typeof(Calatoria).GetProperty("Mers", BF)?.SetValue(null, mers);
                TimpSat.Momentul.SeteazaOra(11f);
                Calatoria.Reprogrameaza(TimpSat.Momentul.OraTotala);
                harta.DeAproape();
                pana = Time.realtimeSinceStartup + 10f;
                while (FindAnyObjectByType<DrumulDeAproape>() == null && Time.realtimeSinceStartup < pana) yield return null;
                yield return Cadre(60);
                yield return Captura(poza);
                var apa = FindAnyObjectByType<TrecereaApei>();
                var cam = Camera.main;
                Judeca(ce, FindAnyObjectByType<DrumulDeAproape>() == null ? "the road did not open" : apa == null ? "there is none on the road"
                    : cam != null && Mathf.Abs(apa.transform.position.x - cam.transform.position.x) > 15f ? "it is not where the marker is" : null);
            }
        }

        // From Rast on they ride: Vale and Finn on the zimbrac, Brother Elian on the bay, on the road seen up close; then both animals at
        // the night's camp, the tribute's red lock left in the mane
        IEnumerator EcranulAnimalelor()
        {
            const string calare = "riding, on the road seen up close", seara = "the two animals at the camp";
            Joc.DeLaInceput();
            foreach (var cine in new[] { "Fratele Elian", "Finn" }) Grupul.Adauga(cine);
            foreach (var s in new[] { InterfataSat.SemnHartaSectorului, "dar_promis", "zimbrac", "sa_patura", "suvita_lasata", "cal", "zabava", "scrisoare", "animale", Animale.SemnVeste }) Povestea.Pune(s);
            (Grupul.Ratii, Grupul.Lemne) = (20, 2);
            HartaSectorului.LoculGrupului = "satuc";
            SatNavigare.Cerut = "sector";
            SceneManager.LoadScene(Joc.ScenaInceputului);
            yield return Asteapta(Joc.ScenaInceputului, 40);
            var harta = FindAnyObjectByType<HartaSectorului>();
            if (harta == null || !Animale.Calare || !harta.PornesteSpre("castel"))
            {
                Judeca(calare, harta == null ? "the sector's map did not open" : !Animale.Calare ? "with both animals they do not ride" : "they did not set out");
                yield break;
            }
            float pana = Time.realtimeSinceStartup + 5f;
            while (!PovesteaSat.Deschisa && !Calatoria.Activa && Time.realtimeSinceStartup < pana) yield return null;
            yield return Vorba(null);
            pana = Time.realtimeSinceStartup + 5f;
            while (!Calatoria.Activa && Time.realtimeSinceStartup < pana) yield return null;
            harta.DeAproape();
            pana = Time.realtimeSinceStartup + 10f;
            while (FindAnyObjectByType<DrumulDeAproape>() == null && Time.realtimeSinceStartup < pana) yield return null;
            yield return Cadre(100);
            yield return Captura("calare");
            var lipsa = new[] { "Zimbrac_Calare", "Cal_Calare" }.FirstOrDefault(n => GameObject.Find(n) == null);
            Judeca(calare, FindAnyObjectByType<DrumulDeAproape>() == null ? "the road did not open" : lipsa != null ? lipsa + " is not on it"
                : FindObjectsByType<TestMers>(FindObjectsSortMode.None).Length > 2 ? "somebody is seen on foot too" : null);
            if (Calatoria.Plan == null) yield break;

            var mz = TimpSat.Momentul;
            mz.PuneOraTotala(Mathf.Floor(mz.OraTotala / 24f) * 24f + Calatoria.Plan.seara - 0.1f);
            Calatoria.Reprogrameaza(mz.OraTotala);
            pana = Time.realtimeSinceStartup + 10f;
            while (!TaberaNoptii.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            pana = Time.realtimeSinceStartup + 3f;
            while (PanouMic.Deschis == null && Time.realtimeSinceStartup < pana) yield return null;   // (what this stop is and gives)
            if (PanouMic.Deschis != null) yield return Apasa(Key.Enter);
            yield return Muta(new Vector2(4f, Screen.height - 4f));
            yield return Cadre(80);
            yield return Captura("tabara_animale");
            var neVazut = new[] { "damb_treaz", "suvita_treaz", "zabava_treaz" }.FirstOrDefault(n =>
                !FindObjectsByType<Image>(FindObjectsSortMode.None).Any(i => (i.name.EndsWith(" " + n) || i.name.EndsWith(" " + n + "_ploaie")) && i.sprite != null && i.color.a > 0.9f));
            Judeca(seara, !TaberaNoptii.Deschisa ? "the camp did not come" : neVazut != null ? neVazut + " is not seen" : null);
        }

        // A talk that the road opens by itself (when there is one), by the keys alone: Space for the next words, 1 for Vale's answer
        IEnumerator Vorba(string nume)
        {
            if (!PovesteaSat.Deschisa) yield break;
            if (nume != null)
            {
                yield return Cadre(60);
                yield return Captura(nume);
            }
            float pana = Time.realtimeSinceStartup + 25f;
            while (PovesteaSat.Deschisa && Time.realtimeSinceStartup < pana)
            {
                yield return Apasa(Key.Space);
                if (PovesteaSat.Deschisa) yield return Apasa(Key.Digit1);
            }
        }

        // The night's camp on that way: somebody chosen by a click on himself, a chore on its card, then the night on the tray, page
        // by page with Enter, until they walk again
        IEnumerator TabaraDeNoapte()
        {
            (Grupul.Ratii, Grupul.Lemne) = (9, 2);
            var vale = Grupul.Membri.FirstOrDefault(m => m.fisa != null && m.fisa.nume == "Vale");
            if (vale != null) vale.noptiRanaGrea = TreburiTabara.NoptiRanaGrea;   // he fell on the way: no watch, till Elian closes his wound tonight
            var mz = TimpSat.Momentul;
            mz.PuneOraTotala(Mathf.Floor(mz.OraTotala / 24f) * 24f + Calatoria.Plan.seara - 0.1f);
            Calatoria.Reprogrameaza(mz.OraTotala);
            float pana = Time.realtimeSinceStartup + 10f;
            while (!TaberaNoptii.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            // (a stop with a name says first, over the camp, what it is and what it gives)
            pana = Time.realtimeSinceStartup + 3f;
            while (PanouMic.Deschis == null && Time.realtimeSinceStartup < pana) yield return null;
            if (PanouMic.Deschis != null)
            {
                yield return Cadre(40);
                yield return Captura("popas");
                yield return Apasa(Key.Enter);
            }
            yield return Cadre(80);
            var om = FindObjectsByType<RectTransform>(FindObjectsSortMode.None).FirstOrDefault(r => r.name == "Om Finn");
            if (om == null)
            {
                Judeca("the night's camp", TaberaNoptii.Deschisa ? "nobody to click at the fire" : "it did not come");
                yield break;
            }
            yield return Captura("tabara_rana");
            var panza = SatNavigare.Instanta != null ? SatNavigare.Instanta.interfata.Panza : null;
            var (strat, tabara) = (panza != null ? panza.Find("Harta sectorului") : null, panza != null ? panza.Find("Tabara") : null);
            Judeca("the camp over the map", strat == null || tabara == null || strat.GetSiblingIndex() < tabara.GetSiblingIndex() ? null : "the map's names and road are drawn over it");
            Judeca("a heavy wound at the camp", Scris("cu rana grea") ? null : "nothing says that Vale cannot keep the watch");
            yield return ClicPe(om);
            yield return Cadre(30);
            bool ales = Scris("Ce face Finn");
            yield return Clic("La ceaun");
            yield return Cadre(12);
            yield return Captura("tabara");
            Judeca("the night's camp", !ales ? "a click on Finn did not choose him" : !Scris("cruță rații") ? "a click on his chore did not give it to him" : null);

            // (no wolves tonight: with nobody on watch in the forest they come one night in five, by fresh tracks almost one in three, so
            // chance begins from where its next throws are all above that)
            for (int samanta = 1, bune = 0; bune < 24; samanta++)
            {
                UnityEngine.Random.InitState(samanta);
                for (bune = 0; bune < 24 && UnityEngine.Random.value > 0.35f;) bune++;
                UnityEngine.Random.InitState(samanta);
            }
            foreach (var (titlu, nume) in new[] { ("Seara", "tabara_seara"), ("Noaptea", "tabara_noaptea"), ("Dimineața", "tabara_zorii") })
            {
                yield return Apasa(Key.Enter);
                pana = Time.realtimeSinceStartup + 12f;
                while (!Scris(titlu, true) && Time.realtimeSinceStartup < pana) yield return null;
                yield return Cadre(110);   // (its rows come one after another)
                yield return Captura(nume);
                if (Scris(titlu, true)) continue;
                Judeca("the night at the camp", $"the page „{titlu}” did not come");
                yield break;
            }
            yield return Apasa(Key.Enter);
            pana = Time.realtimeSinceStartup + 5f;
            while (TaberaNoptii.Deschisa && Time.realtimeSinceStartup < pana) yield return null;
            Judeca("the night at the camp", TaberaNoptii.Deschisa ? "the camp did not end" : mz.Ziua < 2 ? "the night did not pass" : vale != null && vale.noptiRanaGrea > 0 ? "Elian did not close Vale's wound" : null);
        }

        // these words are on the screen (or, tot: a whole text)
        static bool Scris(string ce, bool tot = false) =>
            FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).Any(x => x.isActiveAndEnabled && (tot ? x.text == ce : x.text.Replace('\u00a0', ' ').Contains(ce)));

        void Marimea(string cum, bool plin)
        {
            var d = Screen.mainWindowDisplayInfo;
            int w = d.width, h = Mathf.Min(d.height, Mathf.RoundToInt(d.width * 9f / 16f));
            bool bine = Screen.fullScreen == plin && (plin ? Screen.width == w && Screen.height == h : Mathf.Abs(Screen.width / (float)Screen.height - 16f / 9f) < 0.01f);
            Judeca($"{cum}: {Screen.width}x{Screen.height}, {Screen.fullScreenMode}, on a display of {d.width}x{d.height}{(Application.isFocused ? "" : ", not in front")}", bine ? null : $"it should be {(plin ? $"{w}x{h}, the whole screen" : "a window of 16:9")}");
        }

        IEnumerator Captura(string nume)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            string fisier = $"{++m_CatePoze:00}_{nume}.png";
            File.WriteAllBytes(Path.Combine(m_Poze, fisier), tex.EncodeToPNG());
            Scrie($"picture {fisier}, {tex.width}x{tex.height}: {CumArata(tex)}");
            yield return null;
        }

        IEnumerator Fps(string unde)
        {
            int de = Time.frameCount;
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < t + 2f) yield return null;
            Scrie($"      {unde}: {(Time.frameCount - de) / (Time.realtimeSinceStartup - t):0} frames a second");
        }

        // In the morning's fog, a wolf of the fog as the fight opens, half seen; then ours wait till the Pietros stands on his hind legs, in
        // the drawing that takes his own's place for a round, with the mouse on him: his card
        IEnumerator Fiarele()
        {
            const string scena = "Test_LuptaPodis", ce = "Aldaria's beasts";
            var lista = ListaLuptatori.Incarca();
            AsezareLupta.Cerut = (new[] { "Vale", "Fratele Elian", "Finn" }.Select(n => lista.aliati.Find(f => f != null && f.nume == n)).ToList(),
                                  new[] { "Pietrosul", "Lup de ceață" }.Select(n => lista.inamici.Find(f => f != null && f.nume == n)).ToList());
            AsezareLupta.CerutLocuri = new[] { 0, 3, 2 };
            AsezareLupta.CerutLocuriInamici = new[] { 0, 3 };
            MomentulZilei.Cerut = 0;
            MomentulZilei.CerutaVreme = 1;
            SceneManager.LoadScene(scena);
            yield return Asteapta(scena, 20);
            InLupta Cel(string nume) => FindAnyObjectByType<AsezareLupta>()?.inamiciPusi.Find(l => l.Viu && l.fisa != null && l.fisa.nume == nume);
            float vazut = Cel("Lup de ceață")?.Semne != null ? Cel("Lup de ceață").Semne.CatSeVede : 1f;
            yield return Captura("fiare_ceata");
            float pana = Time.realtimeSinceStartup + Mathf.Clamp(Ramase - 60f, 5f, 15f);
            Time.timeScale = 4f;
            while (m_Deschisa && !(AlNostru() && Cel("Pietrosul")?.Pregatita != null) && Time.realtimeSinceStartup < pana)
            {
                if (AlNostru() && typeof(LuptaPeRunde).GetField("m_DeFacut", BF)?.GetValue(FindAnyObjectByType<LuptaPeRunde>()) == null)
                    FindAnyObjectByType<InterfataLupta>().laAsteapta();
                yield return Cadre(4);
            }
            Time.timeScale = 1f;
            var pietros = Cel("Pietrosul");
            if (pietros != null) yield return Muta(Camera.main.WorldToScreenPoint(FangsHonor.Camere.OrbitaCamerei.Proiecteaza(pietros.Margini().center)));
            yield return Cadre(40);
            Judeca(ce, vazut > 0.7f ? "the wolf did not come out of the fog" : pietros == null || pietros.Semne == null || !pietros.Semne.InAltaPoza ? "the Pietros did not rear up" : !Scris("Fără piatră și rănit, fuge.") ? "no card for him, or without his rule" : null);
            yield return Captura("fiare_pietros");
        }

        // At the bridge, ours wait till Zdrobitorul has his hammer up and the boar has shown its line, on a turn of ours: the
        // medallions, the red rings, the line on the ground. Behind them an orc of another look and the shield bearer, with the mouse
        // then on him: his card, with his rule. (F3 is then looked at over this fight.)
        IEnumerator LovituraPregatita()
        {
            const string scena = "Test_LuptaPod";
            var lista = ListaLuptatori.Incarca();
            List<FisaLuptator> Fise(List<FisaLuptator> din, params string[] cine) => cine.Select(n => din.Find(f => f != null && (f.nume == n || f.name == n))).ToList();
            AsezareLupta.Cerut = (Fise(lista.aliati, "Vale", "Fratele Elian", "Finn"), Fise(lista.inamici, "Zdrobitorul", "Mistreț", "Orc2", "Scutașul"));
            AsezareLupta.CerutLocuri = new[] { 0, 3, 2 };
            AsezareLupta.CerutLocuriInamici = new[] { 0, 2, 1, 3 };
            SceneManager.LoadScene(scena);
            yield return Asteapta(scena, 30);
            bool Gata() => AlNostru() && FindAnyObjectByType<AsezareLupta>() is { } a && a.inamiciPusi.FindAll(l => l.Pregatita != null).Count == 2;
            float pana = Time.realtimeSinceStartup + Mathf.Clamp(Ramase - 40f, 5f, 15f);
            Time.timeScale = 4f;
            while (m_Deschisa && !Gata() && Time.realtimeSinceStartup < pana)
            {
                if (AlNostru() && typeof(LuptaPeRunde).GetField("m_DeFacut", BF)?.GetValue(FindAnyObjectByType<LuptaPeRunde>()) == null)
                    FindAnyObjectByType<InterfataLupta>().laAsteapta();
                yield return Cadre(4);
            }
            Time.timeScale = 1f;
            yield return Muta(new Vector2(4f, Screen.height - 4f));   // off everybody: no card over them in the picture
            yield return Cadre(40);
            Judeca("two heavy blows announced", Gata() ? null : "neither the hammer nor the boar's line, or no turn of ours");
            yield return Captura("lupta_pregatita");
            var scutas = FindAnyObjectByType<AsezareLupta>()?.inamiciPusi.Find(l => l.Viu && l.fisa != null && l.fisa.nume == "Scutașul");
            if (scutas != null)
            {
                var b = scutas.Margini();
                yield return Muta(Camera.main.WorldToScreenPoint(FangsHonor.Camere.OrbitaCamerei.Proiecteaza(new Vector3(b.center.x, b.min.y + b.size.y * 0.8f, 0f))));
            }
            yield return Cadre(20);
            Judeca("a new orc under the mouse", Scris("Izbește cu scutul") ? null : "no card for the shield bearer, or without his rule");
            yield return Captura("lupta_scutas");
        }

        // Before a fight of the road, by the mouse: Finn chosen and sent to the back, the book over the field and away again, then
        // „Începe lupta”, and the fight goes on from there
        IEnumerator EcranulPregatirii()
        {
            const string ce = "the places before a fight of the road";
            static LuptaPeRunde L() => FindAnyObjectByType<LuptaPeRunde>();
            static RectTransform Piesa(string nume) => FindObjectsByType<RectTransform>(FindObjectsSortMode.None).FirstOrDefault(r => r.name == nume);
            bool este = Calatoria.Lupta("Orc@0,Orc@1,Aruncătorul@5", Joc.ScenaInceputului, "pod");
            float pana = Time.realtimeSinceStartup + Mathf.Clamp(Ramase - 20f, 3f, 15f);
            while (este && !(L() is { SeAseaza: true }) && Time.realtimeSinceStartup < pana) yield return null;
            var finn = FindAnyObjectByType<AsezareLupta>()?.aliatiPusi.Find(l => l.Nume == "Finn");
            if (!(L() is { SeAseaza: true }) || finn == null)
            {
                Judeca(ce, !este ? "the road has no such fight" : finn == null ? "Finn is not there" : "the screen did not come");
                yield break;
            }
            yield return Muta(new Vector2(4f, Screen.height - 4f));
            yield return Cadre(60);
            yield return Captura("pregatirea");
            var b = finn.Margini();
            yield return ClicLa(Camera.main.WorldToScreenPoint(FangsHonor.Camere.OrbitaCamerei.Proiecteaza(new Vector3(b.center.x, b.min.y + b.size.y * 0.62f, 0f))));
            yield return Cadre(10);
            yield return ClicPe(Piesa("Locul 5"));
            yield return Cadre(60);
            bool mutat = finn.loc == 4;
            yield return ClicPe(Piesa("Abilități"));
            yield return Cadre(40);
            yield return Captura("pregatirea_cartea");
            bool cartea = CarteaJocului.Deschisa && Scris("Un clic o lasă deoparte");
            yield return Apasa(Key.Escape);
            yield return Cadre(20);
            bool inapoi = !CarteaJocului.Deschisa && L().SeAseaza;
            yield return ClicPe(Piesa("Începe lupta"));
            pana = Time.realtimeSinceStartup + 5f;
            while (L() is { Runda: 0 } && Time.realtimeSinceStartup < pana) yield return null;
            Judeca(ce, !mutat ? "two clicks did not send Finn to the back" : !cartea ? "„Abilități” did not open the book" : !inapoi ? "Esc did not close it" : L() is not { Runda: 1 } || finn.loc != 4 ? "the fight did not begin from there" : null);
            LuptaPeRunde.UitaDrumul();
        }

        static bool AlNostru()
        {
            var cine = LaRand();
            var ui = FindAnyObjectByType<InterfataLupta>();
            return cine != null && cine.aliat && ui != null && typeof(InterfataLupta).GetField("m_AlJucatorului", BF)?.GetValue(ui) is true;
        }

        static IEnumerator Apasa(Key tasta)
        {
            while (Ferestre.PreaDevreme) yield return null;   // (what is on the screen has just come: nobody presses so soon)
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(tasta));
            yield return Cadre(3);
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            yield return Cadre(3);
        }

        static IEnumerator Muta(Vector2 unde)
        {
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = unde });
            yield return Cadre(3);
        }

        // a click on the button with this text, where it is on the screen
        IEnumerator Clic(string text)
        {
            var t = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).FirstOrDefault(x => x.isActiveAndEnabled && x.text.Replace('\u00a0', ' ').Contains(text));   // (its last words may be tied: Ui.Legat)
            if (t == null)
            {
                Rau($"no button „{text}” on the screen");
                yield break;
            }
            yield return ClicPe(t.rectTransform);
        }

        // a click in the middle of a piece of the interface
        static IEnumerator ClicPe(RectTransform rt)
        {
            if (rt == null) yield break;
            var colturi = new Vector3[4];
            rt.GetWorldCorners(colturi);   // (of an interface over the screen: in its pixels; a fight's hangs before the camera)
            var panza = rt.GetComponentInParent<Canvas>() is { } c ? c.rootCanvas : null;
            var cam = panza != null && panza.renderMode == RenderMode.ScreenSpaceCamera ? panza.worldCamera : null;
            yield return ClicLa(RectTransformUtility.WorldToScreenPoint(cam, (colturi[0] + colturi[2]) * 0.5f));
        }

        static IEnumerator ClicLa(Vector2 unde)
        {
            yield return Muta(unde);
            while (!Ferestre.SeAudeClicul) yield return null;
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = unde }.WithButton(MouseButton.Left));
            yield return Cadre(3);
            yield return Muta(unde);
        }

        // ---------------------------------------------------------------- the pictures (after the verdict: nothing hangs on them)

        IEnumerator Pozele(string folder)
        {
            Directory.CreateDirectory(folder);
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings && Ramase > 12f; i++)
            {
                string nume = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
                Joc.DeLaInceput();
                SceneManager.LoadScene(i);
                yield return Asteapta(nume, 60);
                PovesteaSat.Inchide();
                if (SatNavigare.Instanta != null) SatNavigare.Instanta.Arata("harta");
                yield return Cadre(2);
                Scrie($"picture {nume}: {Poza(Path.Combine(folder, nume + ".png"))}");
            }
            // a fight at night, once someone's turn has come: the ring under him must be as dark as the ground
            if (Ramase < 12f) yield break;
            Joc.DeLaInceput();
            MomentulZilei.Cerut = 3;
            SceneManager.LoadScene(PanouTest.ScenaLupta);
            yield return Asteapta(PanouTest.ScenaLupta, 30);
            float pana = Time.realtimeSinceStartup + Mathf.Min(10f, Ramase - 6f);
            while (LaRand() == null && Time.realtimeSinceStartup < pana) yield return null;
            yield return Cadre(30);
            Scrie($"picture {PanouTest.ScenaLupta}, at night: {Poza(Path.Combine(folder, PanouTest.ScenaLupta + "_noapte.png"))}");
        }

        static string Poza(string fisier)
        {
            var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
            if (cam == null) return "no camera";
            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            var cerere = new RenderPipeline.StandardRequest { destination = rt };
            if (!RenderPipeline.SupportsRenderRequest(cam, cerere)) return "this camera can't be asked for a picture";
            // the interface is drawn over the screen, by no camera: for the picture it hangs before this one
            var panze = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                        .Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).OrderBy(c => c.sortingOrder).ToList();
            for (int i = 0; i < panze.Count; i++)
            {
                panze[i].renderMode = RenderMode.ScreenSpaceCamera;
                panze[i].worldCamera = cam;
                panze[i].planeDistance = cam.nearClipPlane + 1f;
                panze[i].sortingOrder = 32740 + i;   // over the village's dark bands
                foreach (var g in panze[i].GetComponentsInChildren<Graphic>()) cam.cullingMask |= 1 << g.gameObject.layer;   // (the start menu's camera sees nothing)
            }
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(cam, cerere);
            var inainte = RenderTexture.active;
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = inainte;
            File.WriteAllBytes(fisier, tex.EncodeToPNG());
            rt.Release();
            return CumArata(tex);
        }

        // what can be said of a picture without looking at it
        static string CumArata(Texture2D tex)
        {
            var p = tex.GetPixels32();
            int magenta = p.Count(c => c.r > 230 && c.g < 40 && c.b > 230), luminoase = p.Count(c => c.r + c.g + c.b > 90);
            Destroy(tex);
            return $"{100f * magenta / p.Length:0.0}% in the error shader's colour, {100f * luminoase / p.Length:0}% not black{(luminoase < p.Length / 100 ? ": ALL BLACK, look at it" : "")}";
        }
    }
}
#endif
