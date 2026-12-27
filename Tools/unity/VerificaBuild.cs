// What a build would miss, or should not have, told without building it; above all the game as it goes to others (a final
// build: no test panels, no test keys). Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --project-path . --file Tools/unity/VerificaBuild.cs --entry VerificaBuild.Verifica
//       looks at: the names, the version, the icon, the splash; the project's own list of scenes (the start menu first, then
//       every scene the game opens and no other); the shaders and the keywords asked for by name or put on materials made in
//       code; what is asked by its name from Resources; the files read from outside (StreamingAssets, beside the project);
//       the keys a final game hears, and the components of its scenes that a final game does not have. The last line is the
//       verdict, "GATA" or "NU E GATA" with the number of faults.
//   ... --entry VerificaBuild.Pune --args '["<version>", "fara"]'
//       puts right what can be put right from here: the names, the version, Unity's sign at the start ("fara": none, "cu":
//       it stays) and the list of scenes; then checks. What it changes goes into git: ProjectSettings/ProjectSettings.asset
//       and ProjectSettings/EditorBuildSettings.asset. The icon is IconitaJocului.cs's.
// The build itself, and what stands in its way in the Editor (Play, scenes not saved), is ConstruiesteJocul.cs's.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

public static class VerificaBuild
{
    const string k_Firma = "Fangs&Honor Visual Novel", k_Nume = "Fangs&Honor Actul 2";   // (chosen by the author: the journeys' folder is named after them)

    /// <summary>The keys the game has. One heard by a final game and not written here is a fault: a test key, or a new key of
    /// the game (then its row is here). F4 only takes away the errors' line, which a final game does not have.</summary>
    static readonly HashSet<string> k_Taste = new HashSet<string>
    {
        "escape", "enter", "numpadEnter", "space", "tab", "alt", "shift", "leftArrow", "rightArrow", "upArrow", "downArrow",
        "c", "f", "g", "h", "i", "r", "v", "digit1", "digit2", "numpad1", "numpad2", "Digit1", "Numpad1", "f4",
    };

    /// <summary>What is defined for the game's scripts in a final Windows build, of what they ask about.</summary>
    static readonly HashSet<string> k_Final = new HashSet<string> { "UNITY_STANDALONE", "UNITY_STANDALONE_WIN", "UNITY_64" };

    // ---------------------------------------------------------------- the commands

    public static string Pune(string versiunea, string semnulUnity)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "NOT DONE: not in Play, nor while it compiles";
        if (string.IsNullOrWhiteSpace(versiunea) || semnulUnity != "cu" && semnulUnity != "fara") return "NOT DONE: the version, then \"fara\" or \"cu\"";
        var scene = Scenele(Codul(), out _);
        PlayerSettings.companyName = k_Firma;
        PlayerSettings.productName = k_Nume;
        PlayerSettings.bundleVersion = versiunea.Trim();
        PlayerSettings.SplashScreen.show = PlayerSettings.SplashScreen.showUnityLogo = semnulUnity == "cu";
        EditorBuildSettings.scenes = scene.Select(s => new EditorBuildSettingsScene(s, true)).ToArray();
        AssetDatabase.SaveAssets();
        return Verifica();
    }

    public static string Verifica()
    {
        var rau = new List<string>();     // what must be mended
        var spus = new List<string>();    // only told
        var cod = Codul();
        Setarile(rau, spus);
        var scene = Scenele(cod, out var lipsa);
        Lista(scene, lipsa, rau, spus);

        var resurse = Directory.GetFiles("Assets", "*", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'))
                               .Where(f => f.Contains("/Resources/") && !f.EndsWith(".meta")).ToList();
        var ajung = new HashSet<string>(AssetDatabase.GetDependencies(scene.Concat(resurse).ToArray(), true));
        Materialele(cod, ajung, rau);
        Numele(cod, resurse, rau, spus);
        LaCerere(rau, spus);
        Fisierele(cod, rau);
        Probele(cod, ajung, rau, spus);

        var sb = new StringBuilder();
        foreach (var s in spus) sb.Append("  · ").Append(s).Append('\n');
        foreach (var r in rau) sb.Append("  - ").Append(r).Append('\n');
        return sb + (rau.Count == 0 ? "GATA" : $"NU E GATA: {rau.Count} to mend (the lines with \"-\")");
    }

    // ---------------------------------------------------------------- how it goes out

    static void Setarile(List<string> rau, List<string> spus)
    {
        if (PlayerSettings.companyName != k_Firma) rau.Add($"the company's name is \"{PlayerSettings.companyName}\", not \"{k_Firma}\": the journeys saved so far would be left in another folder (Pune)");
        if (PlayerSettings.productName != k_Nume) rau.Add($"the game's name is \"{PlayerSettings.productName}\", not \"{k_Nume}\" (Pune)");
        if (PlayerSettings.GetIcons(NamedBuildTarget.Standalone, IconKind.Application).All(t => t == null)) rau.Add("the icon is Unity's own (Tools/unity/IconitaJocului.cs)");
        if (!PlayerSettings.usePlayerLog) rau.Add("Use Player Log is off: errors would be written nowhere");
        spus.Add($"the version is {PlayerSettings.bundleVersion}; Unity's sign at the start: {(PlayerSettings.SplashScreen.show ? "yes" : "no")}");
    }

    static void Lista(List<string> scene, List<string> lipsa, List<string> rau, List<string> spus)
    {
        rau.AddRange(lipsa);
        var lista = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
        string N(IEnumerable<string> s) => string.Join(", ", s.Select(Path.GetFileNameWithoutExtension));
        spus.Add($"{scene.Count} scenes are opened by the game: {N(scene)}");
        if (lista.Count == 0 || Path.GetFileNameWithoutExtension(lista[0]) != Joc.ScenaMeniului) rau.Add($"the list of scenes begins with {(lista.Count == 0 ? "nothing" : N(lista.Take(1)))}, not with {Joc.ScenaMeniului} (Pune)");
        var pePlus = lista.Except(scene).ToList();
        if (pePlus.Count > 0) rau.Add($"in the list of scenes, but never opened by the game: {N(pePlus)} (Pune)");
        // (a scene that is not in it can't be opened, and the pipeline keeps no variants for its lights: ConstruiesteJocul.LuminiStinse)
        var pierdute = scene.Except(lista).ToList();
        if (pierdute.Count > 0) rau.Add($"opened by the game, but not in the list of scenes: {N(pierdute)} (Pune)");
    }

    // ---------------------------------------------------------------- shaders, names, files

    static void Materialele(List<(string f, string t)> cod, HashSet<string> ajung, List<string> rau)
    {
        var mereu = new SerializedObject(GraphicsSettings.GetGraphicsSettings()).FindProperty("m_AlwaysIncludedShaders");
        var shadere = new HashSet<string>(ajung.Where(c => c.EndsWith(".shader") || c.EndsWith(".shadergraph")));
        for (int i = 0; i < mereu.arraySize; i++) shadere.Add(AssetDatabase.GetAssetPath(mereu.GetArrayElementAtIndex(i).objectReferenceValue));
        var cuvinte = ajung.Where(c => c.EndsWith(".mat")).Select(AssetDatabase.LoadAssetAtPath<Material>).Where(m => m != null).Select(m => m.shaderKeywords).ToList();
        foreach (var (f, t) in cod)
        {
            foreach (Match m in Regex.Matches(t, @"Shader\.Find\(\s*""([^""]+)"""))
            {
                var sh = Shader.Find(m.Groups[1].Value);
                if (sh == null) rau.Add($"{f}: there is no shader {m.Groups[1].Value}");
                else if (!shadere.Contains(AssetDatabase.GetAssetPath(sh))) rau.Add($"{f}: the shader {sh.name} is found by its name and nothing in the build points to it (a row in ConstruiesteJocul.k_FacuteInCod, then its Modele)");
            }
            foreach (Match m in Regex.Matches(t, @"\.EnableKeyword\(\s*""([^""]+)"""))
                if (!cuvinte.Any(c => c.Length == 1 && c[0] == m.Groups[1].Value)) rau.Add($"{f}: no material in the build has the keyword {m.Groups[1].Value} alone, so its variant is left out (ConstruiesteJocul.k_FacuteInCod, Modele)");
        }
    }

    // Resources: a whole name must be there; a name begun in code, at least something that begins so. Act 1's pieces are asked
    // for by their names alone ("ui_panou": FonturiActul1.Piesa), the rations' things by the names in their list
    static void Numele(List<(string f, string t)> cod, List<string> resurse, List<string> rau, List<string> spus)
    {
        var nume = new HashSet<string>(resurse.Select(r => Path.ChangeExtension(r.Substring(r.LastIndexOf("/Resources/", StringComparison.Ordinal) + 11), null)), StringComparer.OrdinalIgnoreCase);
        var lipsa = new SortedSet<string>();
        foreach (var (f, t) in cod)
        {
            foreach (Match m in Regex.Matches(t, @"Resources\.Load(?:All|Async)?(?:<[\w.]+>)?\(\s*""([^""]+)""\s*(\)|\+)"))
            {
                string cale = m.Groups[1].Value;
                if (m.Groups[2].Value == ")" ? !nume.Contains(cale) : !nume.Any(n => n.StartsWith(cale, StringComparison.OrdinalIgnoreCase))) lipsa.Add($"{cale} ({Path.GetFileName(f)})");
            }
            foreach (Match m in Regex.Matches(t, @"""(ui_[a-z0-9_]+)"""))
                if (!nume.Contains("Actul1/" + m.Groups[1].Value)) lipsa.Add($"Actul1/{m.Groups[1].Value} ({Path.GetFileName(f)})");
        }
        foreach (var l in FangsHonor.Sat.Ratia.Lucruri)
            if (l.Imagine == null) lipsa.Add($"Merinde/{l.imagine} (Ratia.cs)");
        // (missing in the Editor too: the code goes on without it, and a picture may come with a later step)
        if (lipsa.Count > 0) spus.Add($"nothing at these names in Resources, here either: {string.Join(", ", lipsa)}");
        spus.Add($"{resurse.Count} files in Resources");
    }

    // what is read from the disk only when it is needed (Interfata/LaCerere.cs): the sheets and the scenes know its path, not
    // the thing itself, so Unity does not see when it is gone
    static void LaCerere(List<string> rau, List<string> spus)
    {
        int n = 0;
        var lipsa = new SortedSet<string>();
        foreach (var f in Directory.GetFiles("Assets", "*", SearchOption.AllDirectories).Where(f => f.EndsWith(".asset") || f.EndsWith(".unity") || f.EndsWith(".prefab")))
            foreach (Match m in Regex.Matches(File.ReadAllText(f), @"^\s+(?:- )?cale(?:Prefab)?: (LaCerere/[^\r\n]+)", RegexOptions.Multiline))
            {
                n++;
                string cale = m.Groups[1].Value.Trim(), tine = $"Assets/Resources/{cale}.asset";
                if (!File.Exists(tine) || !Regex.IsMatch(File.ReadAllText(tine), @"(?:desen|prefab): \{fileID: -?[1-9]")) lipsa.Add(cale);
            }
        if (lipsa.Count > 0) rau.Add($"read when needed, but not there (run the builder that made them): {string.Join(", ", lipsa)}");
        spus.Add(n == 0 ? "nothing is read only when needed yet: Lovitura-, Luptatori- and SatBuilder were not run since F1/2" : $"{n} pictures and prefabs are read only when needed");
    }

    static void Fisierele(List<(string f, string t)> cod, List<string> rau)
    {
        foreach (var (f, t) in cod)
        {
            if (Regex.IsMatch(t, @"dataPath\s*(?:,|\+)\s*""[\\/]?\.\.")) rau.Add($"{f}: reads beside the game's own folder (Application.dataPath/..), which only the project has");
            foreach (Match m in Regex.Matches(t, @"streamingAssetsPath\s*(?:,|\+)\s*""[\\/]?([^""]+)"""))
                if (!File.Exists("Assets/StreamingAssets/" + m.Groups[1].Value) && !Directory.Exists("Assets/StreamingAssets/" + m.Groups[1].Value)) rau.Add($"{f}: there is no Assets/StreamingAssets/{m.Groups[1].Value}");
        }
    }

    // ---------------------------------------------------------------- what is only for tests

    static void Probele(List<(string f, string t)> cod, HashSet<string> ajung, List<string> rau, List<string> spus)
    {
        var taste = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var (f, t) in cod)
            foreach (Match m in Regex.Matches(t, @"\b(\w+)Key\.(?:was|is)\w+|\[\s*Key\.(\w+)"))
            {
                string k = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                if (!taste.TryGetValue(k, out var unde)) taste[k] = unde = new SortedSet<string>();
                unde.Add(Path.GetFileNameWithoutExtension(f));
            }
        spus.Add("the keys a final game hears: " + string.Join(", ", taste.Keys));
        foreach (var kv in taste)
            if (!k_Taste.Contains(kv.Key)) rau.Add($"a final game would hear the key {kv.Key} ({string.Join(", ", kv.Value)}): a test key belongs under #if UNITY_EDITOR || DEVELOPMENT_BUILD; a key of the game, in k_Taste");
        // a component of the game's scenes whose class a final game does not have would be "missing" there
        var text = cod.ToDictionary(c => c.f, c => c.t);
        foreach (var f in ajung.Where(c => c.StartsWith("Assets/") && c.EndsWith(".cs")))
            if (!text.TryGetValue(f, out var t) || !Regex.IsMatch(t, $@"\bclass\s+{Regex.Escape(Path.GetFileNameWithoutExtension(f))}\b\s*[:<]")) rau.Add($"{f}: a scene or a prefab of the game has this component, and a final game does not have its class");
    }

    // ---------------------------------------------------------------- the scripts, as a final game has them

    static List<(string f, string t)> Codul() =>
        Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).Where(f => !f.Contains("/Editor/"))
                 .Select(f => (f, InFinal(File.ReadAllText(f), k_Final))).ToList();

    /// <summary>A script without its comments and without what the conditions leave out when only these symbols are defined.</summary>
    static string InFinal(string t, HashSet<string> simboluri)
    {
        t = Regex.Replace(t, @"@""(?:[^""]|"""")*""|""(?:\\.|[^\\""\r\n])*""|'(?:\\.|[^\\'\r\n])+'|//[^\r\n]*|/\*[\s\S]*?\*/", m => m.Value[0] == '/' ? "" : m.Value);
        bool Vrea(string c) => c.Split(new[] { "||" }, StringSplitOptions.None).Any(sau => sau.Split(new[] { "&&" }, StringSplitOptions.None).Select(x => x.Trim(' ', '(', ')')).All(x => x.StartsWith("!") ? !simboluri.Contains(x.Substring(1).Trim()) : simboluri.Contains(x)));
        var sb = new StringBuilder();
        var stiva = new Stack<(bool aici, bool deja)>();   // whether these lines are in, and whether a branch of this #if already was
        foreach (var linie in t.Split('\n'))
        {
            var d = Regex.Match(linie, @"^\s*#\s*(if|elif|else|endif)\b\s*(.*?)\s*$");
            if (!d.Success)
            {
                if (stiva.All(s => s.aici)) sb.Append(linie).Append('\n');
                continue;
            }
            string ce = d.Groups[1].Value;
            if (ce == "if")
            {
                bool da = Vrea(d.Groups[2].Value);
                stiva.Push((da, da));
            }
            else if (stiva.Count > 0)
            {
                var (_, deja) = stiva.Pop();
                if (ce == "else") stiva.Push((!deja, true));
                else if (ce == "elif")
                {
                    bool da = !deja && Vrea(d.Groups[2].Value);
                    stiva.Push((da, deja || da));
                }
            }
        }
        return sb.ToString();
    }

    /// <summary>The scenes the game opens, as ConstruiesteJocul finds them: the start menu, the village, then every scene named
    /// by a script (a name put together in code brings all that begin so) or by the data of an asset or of a scene already
    /// found. <paramref name="lipsa"/>: a scene asked for that does not exist.</summary>
    static List<string> Scenele(List<(string f, string t)> cod, out List<string> lipsa)
    {
        var toate = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).Distinct()
                                 .GroupBy(Path.GetFileNameWithoutExtension).ToDictionary(g => g.Key, g => g.First());
        var rau = new List<string>();
        var gasite = new List<string>();
        void Cere(string nume, string cine)
        {
            if (!toate.ContainsKey(nume)) rau.Add($"{cine}: opens the scene {nume}, which does not exist");
            else if (!gasite.Contains(nume)) gasite.Add(nume);
        }
        void Vezi(string nume)
        {
            if (toate.ContainsKey(nume) && !gasite.Contains(nume)) gasite.Add(nume);
        }
        void DinDate(string fisier)
        {
            foreach (var linie in File.ReadLines(fisier))
            {
                string v = linie.Substring(linie.LastIndexOf(' ') + 1).Trim('\'', '"');
                if (v.Length > 0 && Regex.IsMatch(linie, @"^\s*(?:- )?scena: \S+$")) Cere(v, fisier);
                else Vezi(v);
            }
        }
        Cere(Joc.ScenaMeniului, "the start");
        Cere(Joc.ScenaInceputului, "a new game");
        foreach (var (f, t) in cod)
        {
            foreach (Match m in Regex.Matches(t, @"LoadScene(?:Async)?\(\s*""([^""]+)""")) Cere(m.Groups[1].Value, f);
            foreach (Match m in Regex.Matches(t, @"""((?:\\.|[^\\""\r\n])*)"""))
            {
                string v = m.Groups[1].Value.Split('{')[0];
                Vezi(v);
                if (v.Length >= 8 && v.IndexOf('_') > 0)
                    foreach (var nume in toate.Keys.Where(n => n.StartsWith(v, StringComparison.Ordinal)).ToList()) Vezi(nume);
            }
        }
        foreach (var f in Directory.GetFiles("Assets", "*.asset", SearchOption.AllDirectories).Concat(Directory.GetFiles("Assets", "*.prefab", SearchOption.AllDirectories)))
            DinDate(f.Replace('\\', '/'));
        for (int i = 0; i < gasite.Count; i++) DinDate(toate[gasite[i]]);   // (it grows while it is read)
        lipsa = rau.Distinct().ToList();
        return gasite.Take(2).Concat(gasite.Skip(2).OrderBy(n => n, StringComparer.Ordinal)).Select(n => toate[n]).ToList();
    }
}
