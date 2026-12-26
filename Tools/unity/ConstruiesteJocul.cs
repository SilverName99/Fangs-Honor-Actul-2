// The game built for Windows in the open Editor, for the author to play while the work goes on: a development build (F2 and
// F3 work, an error is one line at the bottom), Mono, LZ4, with no script debugging, no profiler and no socket at all.
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --project-path . --file Tools/unity/ConstruiesteJocul.cs --entry ConstruiesteJocul.Modele
//       makes the materials in Assets/Resources/Modele. A shader found by its name, or a keyword put on a material made in
//       code, reaches a build only if a material of the project has it too: these are those materials. Run once, and again
//       when Verifica asks for it; what it makes goes into git, with its .meta.
//   ... --entry ConstruiesteJocul.Verifica
//       what a build would miss, and the scenes it would have. Nothing is built.
//   ... --entry ConstruiesteJocul.Porneste --args '["<folder>", "<state file>"]'
//       checks the same and builds "<folder>/Fangs&Honor Actul 2.exe". It answers at once: a build holds the Editor for
//       minutes, more than a command may last, so it begins at the Editor's next update and says how it goes in the
//       state file (stare=asteapta, construiesc, gata or cazut).
//   ... --entry ConstruiesteJocul.PornesteFinal --args '["<folder>", "<state file>"]'
//       the same game as it goes to others: a final build, with no test panels, no test keys and no line of errors. The hidden
//       check is not in it either, so joc_nou.sh does not make this one. VerificaBuild.cs tells what such a game would miss.
// A build changes no setting of the project (the scenes are given to it only) and leaves the open scenes as they were.
// The whole way, with the hidden check (Assets/Scripts/Test/ProbaAscunsa.cs) and the old game changed for the new one, is
// _teste/revizie/unelte/joc_nou.sh.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ConstruiesteJocul
{
    const string k_Nume = "Fangs&Honor Actul 2", k_Modele = "Assets/Resources/Modele";
    const BuildTarget k_Tinta = BuildTarget.StandaloneWindows64;

    /// <summary>What the code puts on materials it makes itself: the shader, and the keywords, exactly those.</summary>
    static readonly (string nume, string shader, string[] cuvinte)[] k_FacuteInCod =
    {
        ("ConturLuptator", "FangsHonor/ConturLuptator", new string[0]),                       // Lupta/ConturLuptator.cs
        ("UmbraTextului", "TextMeshPro/Mobile/Distance Field", new[] { "UNDERLAY_ON" }),      // Interfata/Ui.cs, MeniuPornire.cs, Sat/Tava.cs, HartaSectorului.cs
        ("SpriteDinCod", "Universal Render Pipeline/2D/Sprite-Lit-Default", new string[0]),   // Lumina/SpriteDinCod.cs: what every sprite made in code takes
    };

    /// <summary>The model of a row, as it must be; null when it is missing or another.</summary>
    static Material Model(string nume, string shader, string[] cuvinte)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>($"{k_Modele}/{nume}.mat");
        return m != null && m.shader == Shader.Find(shader) && Cuvinte(m).SetEquals(cuvinte) ? m : null;
    }

    // ---------------------------------------------------------------- the model materials

    public static string Modele()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return "NOT DONE: not in Play";
        Directory.CreateDirectory(k_Modele);
        AssetDatabase.Refresh();
        var facute = new List<string>();
        foreach (var (nume, shader, cuvinte) in k_FacuteInCod)
        {
            if (Model(nume, shader, cuvinte) != null) continue;
            string cale = $"{k_Modele}/{nume}.mat";
            var sh = Shader.Find(shader) ?? throw new Exception("no shader " + shader);
            var m = AssetDatabase.LoadAssetAtPath<Material>(cale);
            if (m == null)
            {
                m = new Material(sh);
                AssetDatabase.CreateAsset(m, cale);
            }
            m.shader = sh;
            m.shaderKeywords = cuvinte;
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssetIfDirty(m);
            facute.Add(cale);
        }
        return facute.Count == 0 ? "the models are all there" : "made: " + string.Join(", ", facute);
    }

    static HashSet<string> Cuvinte(Material m) => new HashSet<string>(m.shaderKeywords);

    // ---------------------------------------------------------------- what a build would miss

    public static string Verifica()
    {
        var rau = Editorul();
        rau.AddRange(Lipsuri(out var scene, out var spuse));
        return Raspuns(rau, scene) + Spuse(spuse);
    }

    static string Spuse(List<string> spuse) => spuse.Count == 0 ? "" : $"\nto know (missing in the Editor too, so it stops no build):\n  - {string.Join("\n  - ", spuse)}";

    static string Raspuns(List<string> rau, List<string> scene)
    {
        var sb = new StringBuilder(rau.Count == 0 ? "READY: nothing is missing.\n" : $"NOT READY, {rau.Count} to mend:\n  - {string.Join("\n  - ", rau)}\n");
        sb.Append($"{scene.Count} scenes, the first is the one the game opens with: {string.Join(", ", scene.Select(Path.GetFileNameWithoutExtension))}");
        var inLista = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).Except(scene).Select(Path.GetFileNameWithoutExtension).ToList();
        if (inLista.Count > 0) sb.Append($"\nin the project's own list, but never opened by the game, so not in this build: {string.Join(", ", inLista)}");
        return sb.ToString();
    }

    /// <summary>What stands in the way in the Editor itself. (An unsaved scene would stop the build on Unity's own question,
    /// a window nobody answers.)</summary>
    static List<string> Editorul()
    {
        var rau = new List<string>();
        if (EditorApplication.isPlayingOrWillChangePlaymode) rau.Add("the Editor is in Play");
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) rau.Add("the Editor is still compiling or importing");
        if (EditorUtility.scriptCompilationFailed) rau.Add("the scripts have errors");
        if (BuildPipeline.isBuildingPlayer) rau.Add("a build is already going on");
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var s = SceneManager.GetSceneAt(i);
            if (string.IsNullOrEmpty(s.path)) rau.Add("the open scene has never been saved: open Assets/Scenes/Baum.unity");
            else if (s.isDirty) rau.Add($"{s.path} is open with changes that are not saved");
        }
        var prefab = PrefabStageUtility.GetCurrentPrefabStage();
        if (prefab != null && prefab.scene.isDirty) rau.Add($"{prefab.assetPath} is open with changes that are not saved");
        if (EditorUserBuildSettings.activeBuildTarget != k_Tinta) rau.Add($"the active platform is {EditorUserBuildSettings.activeBuildTarget}, not {k_Tinta}");
        else if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, k_Tinta)) rau.Add("the Editor has no Windows build support");
        if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone) != ScriptingImplementation.Mono2x) rau.Add("the scripting backend is not Mono");
        if (!PlayerSettings.usePlayerLog) rau.Add("Use Player Log is off: errors would be written nowhere");
        // (com.unity.pipeline puts its server into a player that has one of these)
        foreach (var d in PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Standalone).Split(';'))
            if (d.StartsWith("ENABLE_RUNTIME_PIPELINE")) rau.Add($"{d} is defined: the game would open a port");
        return rau;
    }

    /// <summary>What the game asks for while it runs and a build would not have. (<paramref name="spuse"/>: what is not there
    /// at all, a picture that a later step may bring; the code goes on without it, here as in the Editor.)</summary>
    static List<string> Lipsuri(out List<string> scene, out List<string> spuse)
    {
        var rau = new List<string>();
        spuse = new List<string>();
        var cod = Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories)
                           .Select(f => f.Replace('\\', '/')).Where(f => !f.Contains("/Editor/")).Select(f => (f, t: InJoc(File.ReadAllText(f)))).ToList();
        scene = Scene(cod, rau);

        var resurse = Directory.GetFiles("Assets", "*", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                               .Where(f => f.Contains("/Resources/") && !f.EndsWith(".meta")).ToList();
        var ajung = new HashSet<string>(AssetDatabase.GetDependencies(scene.Concat(resurse).ToArray(), true));
        var mereu = new SerializedObject(GraphicsSettings.GetGraphicsSettings()).FindProperty("m_AlwaysIncludedShaders");
        for (int i = 0; i < mereu.arraySize; i++) ajung.Add(AssetDatabase.GetAssetPath(mereu.GetArrayElementAtIndex(i).objectReferenceValue));
        var materiale = ajung.Where(c => c.EndsWith(".mat")).Select(AssetDatabase.LoadAssetAtPath<Material>).Where(m => m != null).Select(Cuvinte).ToList();

        foreach (var (nume, shader, cuvinte) in k_FacuteInCod)
            if (Model(nume, shader, cuvinte) == null) rau.Add($"{k_Modele}/{nume}.mat is missing, or no longer what the code makes (ConstruiesteJocul.Modele)");
        // (what the game gives a sprite made in code is written in SpriteDinCod's row; what the Editor gives it, here)
        var dinEditor = GraphicsSettings.currentRenderPipeline.default2DMaterial;
        if (!k_FacuteInCod.Any(r => r.nume == "SpriteDinCod" && dinEditor != null && r.shader == dinEditor.shader.name))
            rau.Add($"a sprite made in code takes {(dinEditor != null ? dinEditor.shader.name : "nothing")} in the Editor, another one than in the game (the row SpriteDinCod in k_FacuteInCod)");

        foreach (var (f, t) in cod)
        {
            foreach (Match m in Regex.Matches(t, @"Shader\.Find\(\s*""([^""]+)"""))
            {
                var sh = Shader.Find(m.Groups[1].Value);
                if (sh == null) rau.Add($"{f}: there is no shader {m.Groups[1].Value}");
                else if (!ajung.Contains(AssetDatabase.GetAssetPath(sh)))
                    rau.Add($"{f}: the shader {sh.name} is found by its name and nothing in the build points to it (a row in k_FacuteInCod, then ConstruiesteJocul.Modele)");
            }
            foreach (Match m in Regex.Matches(t, @"\.EnableKeyword\(\s*""([^""]+)"""))
                if (!materiale.Any(c => c.Count == 1 && c.Contains(m.Groups[1].Value)))
                    rau.Add($"{f}: no material in the build has the keyword {m.Groups[1].Value} alone, so its variant is left out (a row in k_FacuteInCod, then ConstruiesteJocul.Modele)");
            foreach (Match m in Regex.Matches(t, @"Resources\.Load(?:All)?(?:<[\w.]+>)?\(\s*""([^""]+)""\s*(\)|\+)"))
            {
                string cale = m.Groups[1].Value;
                if (m.Groups[2].Value == ")" ? !resurse.Any(r => r.Contains("/Resources/" + cale + ".")) : !resurse.Any(r => r.Contains("/Resources/" + cale)))
                    spuse.Add($"{f}: there is nothing at Resources/{cale}");
            }
            if (Regex.IsMatch(t, @"dataPath\s*(?:,|\+)\s*""[\\/]?\.\.")) rau.Add($"{f}: reads beside the build's own folder (Application.dataPath/..)");
        }
        return rau;
    }

    // A script as a player has it: without comments and without what is only for the Editor.
    static string InJoc(string t)
    {
        t = Regex.Replace(t, @"@""(?:[^""]|"""")*""|""(?:\\.|[^\\""\r\n])*""|'(?:\\.|[^\\'\r\n])+'|//[^\r\n]*|/\*[\s\S]*?\*/", m => m.Value[0] == '/' ? "" : m.Value);
        var sb = new StringBuilder();
        var stiva = new Stack<(bool aici, bool deEditor)>();
        foreach (var linie in t.Split('\n'))
        {
            var d = Regex.Match(linie, @"^\s*#\s*(if|elif|else|endif)\b\s*(.*?)\s*$");
            if (!d.Success)
            {
                if (stiva.All(s => s.aici)) sb.Append(linie).Append('\n');
                continue;
            }
            string ce = d.Groups[1].Value, conditie = d.Groups[2].Value;
            if (ce == "if") stiva.Push((conditie != "UNITY_EDITOR", conditie == "UNITY_EDITOR" || conditie == "!UNITY_EDITOR"));
            else if (stiva.Count > 0)
            {
                var (aici, deEditor) = stiva.Pop();
                if (ce != "endif") stiva.Push((!deEditor || !aici, deEditor));
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// The scenes the game can open: the start menu, the village, then every scene named by a script or by the data of a
    /// scene already found (the sector's map holds its roads and its fights by name) or of an asset. A name put together in
    /// code ("Test_Trecere" + the two lands) brings all the scenes that begin with that piece.
    /// </summary>
    static List<string> Scene(List<(string f, string t)> cod, List<string> rau)
    {
        // (only here: a scene that Unity recovered after a crash, Assets/_Recovery/0.unity, has a name that is in every file)
        var toate = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).Distinct()
                                 .GroupBy(Path.GetFileNameWithoutExtension).ToDictionary(g => g.Key, g => g.First());
        var gasite = new List<string>();
        void Pune(string nume)
        {
            if (toate.ContainsKey(nume) && !gasite.Contains(nume)) gasite.Add(nume);
        }
        foreach (var s in new[] { Joc.ScenaMeniului, Joc.ScenaInceputului })
            if (toate.ContainsKey(s)) Pune(s);
            else rau.Add($"there is no scene {s}");
        foreach (var (f, t) in cod)
        {
            foreach (Match m in Regex.Matches(t, @"""((?:\\.|[^\\""\r\n])*)"""))
            {
                string v = m.Groups[1].Value.Split('{')[0];
                Pune(v);
                if (v.Length >= 8 && v.IndexOf('_') > 0)
                    foreach (var nume in toate.Keys.Where(n => n.StartsWith(v, StringComparison.Ordinal)).ToList()) Pune(nume);
            }
            foreach (Match m in Regex.Matches(t, @"LoadScene(?:Async)?\(\s*""([^""]+)"""))
                if (!toate.ContainsKey(m.Groups[1].Value)) rau.Add($"{f}: opens the scene {m.Groups[1].Value}, which does not exist");
        }
        void DinDate(string fisier)
        {
            foreach (var linie in File.ReadLines(fisier))
            {
                string v = linie.Substring(linie.LastIndexOf(' ') + 1).Trim('\'', '"');
                Pune(v);
                if (v.Length > 0 && Regex.IsMatch(linie, @"^\s*(?:- )?scena: \S+$") && !toate.ContainsKey(v)) rau.Add($"{fisier}: names the scene {v}, which does not exist");
            }
        }
        foreach (var f in Directory.GetFiles("Assets", "*.asset", SearchOption.AllDirectories).Concat(Directory.GetFiles("Assets", "*.prefab", SearchOption.AllDirectories)))
            DinDate(f.Replace('\\', '/'));
        for (int i = 0; i < gasite.Count; i++) DinDate(toate[gasite[i]]);   // (it grows while it is read)
        return gasite.Take(2).Concat(gasite.Skip(2).OrderBy(n => n, StringComparer.Ordinal)).Select(n => toate[n]).ToList();
    }

    // ---------------------------------------------------------------- the build

    public static string Porneste(string folder, string stare) => Incepe(folder, stare, BuildOptions.Development);

    public static string PornesteFinal(string folder, string stare) => Incepe(folder, stare, BuildOptions.None);

    static string Incepe(string folder, string stare, BuildOptions fel)
    {
        folder = Path.GetFullPath(folder).Replace('\\', '/').TrimEnd('/');
        stare = Path.GetFullPath(stare).Replace('\\', '/');
        var rau = Editorul();
        rau.AddRange(Lipsuri(out var scene, out var spuse));
        if ((folder + "/").StartsWith(Path.GetFullPath("Assets").Replace('\\', '/') + "/")) rau.Add("the folder is inside Assets");
        if (Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any() && !File.Exists($"{folder}/{k_Nume}.exe")) rau.Add($"{folder} holds something that is not a build");
        Directory.CreateDirectory(Path.GetDirectoryName(stare));
        if (rau.Count > 0)
        {
            Spune(stare, "cazut", rau.Select(r => "eroare=" + r));
            return Raspuns(rau, scene) + Spuse(spuse);
        }
        Spune(stare, "asteapta", new[] { $"unity={System.Diagnostics.Process.GetCurrentProcess().Id}" });
        void Acum()
        {
            EditorApplication.update -= Acum;
            try { Construieste(folder, stare, scene, fel); }
            catch (Exception e)
            {
                Debug.LogException(e);
                Spune(stare, "cazut", new[] { "eroare=" + e.Message.Split('\n')[0] });
            }
        }
        EditorApplication.update += Acum;
        return $"THE BUILD BEGINS, {scene.Count} scenes; how it goes: {stare}{Spuse(spuse)}";
    }

    static void Construieste(string folder, string stare, List<string> scene, BuildOptions fel)
    {
        var inceput = DateTime.Now;
        Spune(stare, "construiesc", new[] { $"unity={System.Diagnostics.Process.GetCurrentProcess().Id}" });
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        string exe = $"{folder}/{k_Nume}.exe", locul = EditorUserBuildSettings.GetBuildLocation(k_Tinta);
        var deschise = EditorSceneManager.GetSceneManagerSetup();
        var erori = new List<string>();
        void Aude(string text, string stiva, LogType fel)
        {
            if (fel == LogType.Log || fel == LogType.Warning) return;
            lock (erori) erori.Add(text.Split('\n')[0]);
        }
        BuildReport r;
        // the author may be playing meanwhile: his game comes first (the compilers the Editor starts take its priority)
        var editorul = System.Diagnostics.Process.GetCurrentProcess();
        var prioritate = editorul.PriorityClass;
        editorul.PriorityClass = System.Diagnostics.ProcessPriorityClass.BelowNormal;
        Application.logMessageReceivedThreaded += Aude;
        try
        {
            r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scene.ToArray(),
                locationPathName = exe,
                target = k_Tinta,
                targetGroup = BuildTargetGroup.Standalone,
                subtarget = (int)StandaloneBuildSubtarget.Player,
                // (no AllowDebugging, no ConnectWithProfiler, no AutoRunPlayer, no ShowBuiltPlayer)
                options = fel | BuildOptions.CompressWithLz4,
            });
        }
        finally
        {
            Application.logMessageReceivedThreaded -= Aude;
            editorul.PriorityClass = prioritate;
            if (EditorUserBuildSettings.GetBuildLocation(k_Tinta) != locul) EditorUserBuildSettings.SetBuildLocation(k_Tinta, locul);
            var acum = EditorSceneManager.GetSceneManagerSetup();
            if (!acum.Select(s => (s.path, s.isLoaded, s.isActive)).SequenceEqual(deschise.Select(s => (s.path, s.isLoaded, s.isActive))))
                EditorSceneManager.RestoreSceneManagerSetup(deschise);
            // Unity saves the settings in the middle of a build, with what only the build wants in them (the input actions
            // among the preloaded assets, the pipeline's list for a player), and puts them back in memory only: here, on the disk too
            foreach (var g in AssetDatabase.FindAssets("t:RenderPipelineGlobalSettings", new[] { "Assets" }))
                EditorUtility.SetDirty(AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(g)));
            AssetDatabase.SaveAssets();
        }
        foreach (var pas in r.steps)
            foreach (var m in pas.messages)
                if (m.type == LogType.Error || m.type == LogType.Exception)
                    if (!erori.Contains(m.content.Split('\n')[0])) erori.Add(m.content.Split('\n')[0]);
        var spus = new List<string>
        {
            $"secunde={(DateTime.Now - inceput).TotalSeconds:0}",
            $"scene={scene.Count}",
            $"atentionari={r.summary.totalWarnings}",
        };
        erori.AddRange(LuminiStinse(scene));
        spus.AddRange(erori.Distinct().Take(20).Select(e => "eroare=" + e));
        if (r.summary.result != BuildResult.Succeeded || !File.Exists(exe))
        {
            spus.Add($"rezultat={r.summary.result}");
            Spune(stare, "cazut", spus);
            return;
        }
        string date = $"{folder}/{k_Nume}_Data";
        FaraPrize(date + "/boot.config");
        // what was said in the sounds' panel (F3) until now: the built game starts from it (PanouSunete.Citeste)
        if (File.Exists("Surse/Sunete/alegeri.txt")) File.Copy("Surse/Sunete/alegeri.txt", date + "/alegeri_sunete.txt", true);
        foreach (var d in Directory.GetDirectories(folder))   // symbols Unity leaves beside a build, for whoever debugs it
            if (d.EndsWith("_DoNotShip") || d.EndsWith("_ButDontShipItWithYourGame")) Directory.Delete(d, true);
        spus.Add($"mb={Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length) / 1048576}");
        spus.Add("exe=" + exe);
        Spune(stare, "gata", spus);
    }

    /// <summary>
    /// The lights that would be dark in the game just built. The pipeline leaves out the variants of the light's shader that no
    /// light wants, but it looks only in the scenes of the project's own list, never in a prefab (a torch): one of another
    /// kind, with a cookie or a normal map, would shine in the Editor only. (Light2DPrefilteringAnalysis, of the pipeline.)
    /// </summary>
    static IEnumerable<string> LuminiStinse(List<string> scene)
    {
        var pastrate = new SerializedObject(GraphicsSettings.currentRenderPipeline).FindProperty("m_Light2DKeptVariantCombos");
        if (pastrate == null || !pastrate.isArray) yield break;   // (another version of the pipeline)
        var au = new HashSet<string>(Enumerable.Range(0, pastrate.arraySize).Select(i => pastrate.GetArrayElementAtIndex(i).stringValue));
        foreach (var f in scene.Concat(AssetDatabase.GetDependencies(scene.ToArray(), true).Where(c => c.EndsWith(".prefab"))))
            foreach (var bloc in Blocuri(f, "UnityEngine.Rendering.Universal.Light2D"))
            {
                string V(string camp) => Regex.Match(bloc, $@"^  {camp}: (.+?)\s*$", RegexOptions.Multiline).Groups[1].Value;
                var c = new List<string>();
                if (V("m_NormalMapQuality") != "2") c.Add("USE_NORMAL_MAP");
                if (V("m_LightType") == "3" && V("m_LightCookieSprite") != "{fileID: 0}") c.Add("USE_POINT_LIGHT_COOKIES");
                if (V("m_NormalMapQuality") == "0") c.Add("LIGHT_QUALITY_FAST");
                if (V("m_ShadowsEnabled") == "1") c.Add("USE_SHADOW_MAP");
                if (V("m_OverlapOperation") == "0") c.Add("USE_ADDITIVE_BLENDING");
                string vrea = string.Join(",", c.Append("USE_SHAPE_LIGHT_TYPE_0"));
                if (!au.Contains(vrea))
                    yield return $"{f}: a light in it would be dark in the game, its shader variant ({vrea}) is not in the build. The pipeline finds the lights only in the scenes of the project's own list: put there a scene that has such a light";
            }
    }

    // the pieces of a scene's or a prefab's file that are of this class
    static IEnumerable<string> Blocuri(string fisier, string clasa)
    {
        var bloc = new StringBuilder();
        bool al = false;
        foreach (var linie in File.ReadLines(fisier).Append("--- "))
        {
            if (linie.StartsWith("--- "))
            {
                if (al) yield return bloc.ToString();
                bloc.Clear();
                al = false;
            }
            else bloc.Append(linie).Append('\n');
            if (linie.EndsWith("::" + clasa)) al = true;
        }
    }

    /// <summary>
    /// A development player listens on port 55000 for the Editor's profiler, on every address of the computer, whatever the
    /// build's options: Windows would ask about its firewall over the game. An address that is none (inet_addr reads it as
    /// 255.255.255.255, where nothing can listen) leaves it without the socket; the game itself does not use one.
    /// </summary>
    static void FaraPrize(string bootConfig)
    {
        var linii = File.ReadAllText(bootConfig).Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0 && !l.StartsWith("player-connection-")).ToList();
        linii.Add("player-connection-mode=None");
        linii.Add("player-connection-listen-address=none");
        linii.Add("player-connection-multicast=0");
        File.WriteAllText(bootConfig, string.Join("\n", linii) + "\n");
    }

    // the state's file: a line for each thing, for the script that waits
    static void Spune(string fisier, string stare, IEnumerable<string> altele)
    {
        File.WriteAllText(fisier + ".tmp", $"stare={stare}\nla={DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" + string.Concat(altele.Select(l => l + "\n")));
        File.Copy(fisier + ".tmp", fisier, true);
        File.Delete(fisier + ".tmp");
    }
}
