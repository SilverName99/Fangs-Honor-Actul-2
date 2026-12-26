// Side-view scenes with a moving (parallax) background, from a text spec. Outside Assets/; run in the open Editor:
//   unity command script run --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["path/fundal.txt"]'
//
// fundal.txt (one "key=value" per line; a line starting with "#" is a comment; y = 0 is where the characters' feet are):
//   scene=Assets/Scenes/X.unity              the scene, made anew each time
//   camera_size=12.6                         orthographic size (half the screen height, in units)
//   camera_y=8.2                             camera height
//   camera_x=0                               optional: where the camera starts (or stays, without a group)
//   layer=<name>|<image>|<pixels per unit>|<y of the image's bottom edge>|<parallax factor>|<sorting order>[|<sorting layer>]
//         far to near; the image repeats side by side (Tools/fundal/tile_h.py). Factor: 1 = with the camera, 0 = the
//         ground the characters walk on, below 0 = in front of them. Sorting order: below 0 behind the characters.
//         Sorting layer (made if missing, behind Default): for far layers that torchlight must not reach.
//   layer_after=<layer>|<sign of the story>|<image>   the layer's picture once the sign is set (same size, same scale):
//         the bridge with its barrier broken (StratDupaSemn); the sign may come while the scene is on
//   moments=<file>                           the times of day (MomentulZilei), from a file of lines:
//         moment=<name>|<light colour>|<light strength>|<colour of each layer, in layer order>|<torches 0..1>|<stars 0..1>
//         start=<1-based moment at start>   fade=<seconds of a change>      colours as #rrggbb, layer colours apart by spaces
//   stars=1                                  stars (particles) in the sky, seen as far as the moment says
//   weather=<file>                           the weather (over the moment; MomentulZilei), from a file of lines:
//         vreme=<name>|<light left 0..1>|<greyer 0..1>|<fog 0..1>|<rain 0..1>|<torch light left 0..1>[|<sky covered 0..1>]   start=<1-based>
//         nori=<png>              the clouds that cover the sky then (NoriPloaie), as large as the sky's own picture
//         ceata_straturi=<density of the fog sheet in front of each layer, in layer order; 0 = none>
//         ceata_plutire=<density of the drifting fog behind the characters> <and along the ground in front of them>
//         balti=<png> <png> ...   balti_ppu=<pixels per unit>   balti_y=<low y> <high y>   balti_strat=<layer name>
//         balti_numar=<how many>   balti_perioada=<units>
//                                 puddles (with ripples) on the ground of that layer, shown in a downpour: that many
//                                 spread along every that many units of road (each comes round again after it)
//         with rain falling over everything and, when it pours, splashes on the road (y -2.4 .. 1.8)
//   torches=<1-based group members>          e.g. 1,4: they carry a torch (Assets/Art/Efecte/Torta.prefab, made if missing)
//   torch_hand=<drawing>|<hand bone>|<x,y>   the hand that holds it in each drawing, and where along the bone
//                                            (a character with its own hands and fists, FangsHonor.Lumina.TortaInMana from
//                                            Tools/unity/PumnBuilder.cs, holds it in those instead)
//   ground_torch=<x>,<y>                     a torch stuck in the ground there, drawn behind the characters
//   battle=<ally prefab>|<enemy prefab>|<ally front x>|<ally spacing>|<enemy front x>|<enemy spacing>|<low line y>|<high line y>|<allies>|<enemies>[|<ally strike images>|<enemy strike images>]
//         a test fight (AsezareLupta): allies on the left, enemies on the right, each side on 2 lines with 3 places
//         (front, middle, back; the front ones towards the middle). Each place of the high line (further back on the
//         road, drawn behind) is right above the one of the low line. Allies/enemies: how many without the test panel.
//         The camera stays still. The strike images (ImaginiLovitura assets, Tools/unity/LovituraBuilder.cs) go to
//         each fighter; a Lovitura on the same object shows the strikes (for now from the test panel: F2, Space, L).
//         Four more fields: the ally's and the enemy's sheets (FisaLuptator, Tools/unity/LuptatoriBuilder.cs), the
//         interface theme (TemaInterfata) and the group's items (ObiecteGrup): the fight's interface (InterfataLupta).
//   ui_bottom=<pixels at 1080>               how much of the screen's bottom the interface covers (the fight's panel):
//         the ground need not reach below it
//   clock=<interface theme asset>            the day/night clock at the top middle of the screen (CeasPeEcran), showing
//         the hour of MomentulZilei; the fight's interface has its own
//   portrait_zone=<x>|<y>|<side>              the square of land behind the faces in the fight's interface (ZonaPortret,
//         drawn live by its own camera, lighter at night with Assets/Shaders/LuminarePortret.shader)
//   route=<layer>|<d1>,<d2>,...|<piece>,<piece>,...
//         a walk from one place into another: that layer is laid out of pieces end to end instead of one repeating
//         image (PieseStrat). A piece is a png (imported with the layer's pixels per unit); "<png>*" repeats as often
//         as needed (before the first fixed piece, between two anchors, after the last); "@<png>" is an anchor: its
//         middle is in the middle of the screen once the camera has gone d1 (then d2, ...) units from its start.
//         The strips and the pieces just before and after them come from Tools/fundal/trecere.py.
//   fade=<layer>|in or out|<d0>|<d1>[|<d2>|<d3>][|urca=<units>][|muta]   that layer fades in (or out) while the camera goes
//         from d0 to d1 units from its start, and back between d2 and d3 (ApareCuCamera): the sky and the far hills,
//         which barely move with the camera, change little by little; with urca=, it rises from that much lower as it
//         appears (and sinks as it goes); with muta, it doesn't fade, it only rises (in) or sinks (out) by urca=
//   fast_key=1                               T makes time go four times faster in Play (GrabesteTimpul), for long walks
//   rare=<png>|<pixels per unit>|<y of its bottom>|<parallax factor>|<period>|<sorting order>|<sorting layer>|<d>|<layer>
//         something seen only now and then (a windmill on the fields): one copy that comes round once the camera has
//         gone <period> / (1 - factor) units, first in the middle of the screen after d units of walking; it takes the
//         named layer's colour (the time of day, the fog) through PieseStrat
// The scene is added to the Build Settings (so the test panel can load it).
//   group=<prefab>[,<prefab>...]|<count>|<spacing>|<depth>|<speed>|<walk seconds>|<group centre on screen>|<seed>
//         (several prefabs: the members take them in turn, e.g. Vale, Elian, Vale...)
//         a group of characters (with TestMers) walking right together, set a little at random, not in ranks: one
//         after another about <spacing> apart (each up to 30% off), each at its own place across the road, within
//         <depth> around y = 0 (two neighbours never at nearly the same depth). Further back means higher on the road
//         and drawn behind. The seed picks the arrangement, the same one each time. Each copy starts its loops at
//         another point (TestMers.faza, for an Animator made with cycle_offset, see AnimBuilder.States), so they do
//         not step all at once. The camera keeps the middle of the group at the given place on the screen (0 = left
//         edge, 0.5 = middle, 1 = right edge).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Camere;
using FangsHonor.Test;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class FundalBuilder
{
    static readonly CultureInfo CI = CultureInfo.InvariantCulture;

    static Dictionary<string, List<string>> Read(string path)
    {
        var d = new Dictionary<string, List<string>>();
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            int hash = line.StartsWith("#") ? 0 : line.IndexOf(" # ", StringComparison.Ordinal);   // "#rrggbb" is a colour
            if (hash >= 0) line = line.Substring(0, hash).Trim();
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var key = line.Substring(0, eq).Trim();
            if (!d.TryGetValue(key, out var l)) d[key] = l = new List<string>();
            l.Add(line.Substring(eq + 1).Trim());
        }
        return d;
    }

    /// <summary>Importer settings for a repeating layer: one sprite, pivot at the bottom middle, full rect (needed by
    /// tiled drawing), the given pixels per unit of the picture as it was painted. No smaller copies of it (mipmaps): with
    /// them Unity compresses only a picture whose sides are powers of two, and these would take five times the memory; the
    /// clearer copy is as large as it is seen, so its grass keeps still as it slides by. (<paramref name="mic"/>: drawn many
    /// times smaller than painted, it needs them.)</summary>
    static Sprite Layer(string png, float ppu, bool mic = false)
    {
        var clar = png.Replace(".png", "_Clar.png");   // the clearer copy, where there is one (Tools/fundal/claritate.py)
        if (File.Exists(clar))
        {
            ppu *= Latime(clar) / Latime(png);
            png = clar;
        }
        if (AssetImporter.GetAtPath(png) == null) AssetDatabase.ImportAsset(png);   // just copied there
        var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        s.spritePixelsPerUnit = ppu;
        s.mipmapEnabled = mic;
        s.filterMode = FilterMode.Trilinear;
        s.wrapMode = TextureWrapMode.Clamp;
        s.alphaIsTransparency = true;
        imp.SetTextureSettings(s);
        imp.GetSourceTextureWidthAndHeight(out int srcW, out int srcH);
        imp.maxTextureSize = Mathf.Max(srcW, srcH) > 4096 ? 8192 : 4096;   // a longer tile (two plains middles) stays sharp
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(png);
    }

    // how wide a picture is on the disk
    static float Latime(string png)
    {
        if (AssetImporter.GetAtPath(png) == null) AssetDatabase.ImportAsset(png);
        ((TextureImporter)AssetImporter.GetAtPath(png)).GetSourceTextureWidthAndHeight(out int w, out _);
        return w;
    }

    // the pixels per unit a layer's picture was painted at, as its spec gives them (its clearer copy has fewer)
    static float PpuPictat(Sprite s)
    {
        string png = AssetDatabase.GetAssetPath(s);
        return png.EndsWith("_Clar.png") ? s.pixelsPerUnit * Latime(png.Replace("_Clar.png", ".png")) / Latime(png) : s.pixelsPerUnit;
    }

    public static string Build(string specPath)
    {
        var spec = Read(specPath);
        string F1(string k) => spec[k][0];
        string scenePath = F1("scene");
        float size = float.Parse(F1("camera_size"), CI), camY = float.Parse(F1("camera_y"), CI);
        var log = new StringBuilder();

        // Sorting layers the layers ask for, before any light: a light reaches the layers there are when it is made.
        foreach (var line in spec.TryGetValue("layer", out var ll) ? ll : new List<string>())
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            if (f.Length > 6 && f[6] != "") SortingLayerId(f[6]);
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = size;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.5f, 0.45f);
        camGo.AddComponent<UniversalAdditionalCameraData>();
        float camX0 = spec.TryGetValue("camera_x", out var cx) ? float.Parse(cx[0], CI) : 0f;
        camGo.transform.position = new Vector3(camX0, camY, -10);
        var global = new GameObject("Global Light 2D").AddComponent<Light2D>();
        global.lightType = Light2D.LightType.Global;
        global.targetSortingLayers = SortingLayer.layers.Select(l => l.id).ToArray();
        float screenW = size * 2 * 16f / 9f;   // the widest screen we plan for: 16:9
        var layerRenderers = new List<SpriteRenderer>();

        var root = new GameObject("Fundal").transform;
        foreach (var line in spec.TryGetValue("layer", out var layers) ? layers : new List<string>())
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            float ppu = float.Parse(f[2], CI), bottom = float.Parse(f[3], CI), factor = float.Parse(f[4], CI);
            var sprite = Layer(f[1], ppu);
            float tileW = sprite.bounds.size.x, h = sprite.bounds.size.y;
            int n = Mathf.CeilToInt((screenW + tileW) / tileW) + 1;      // wider than the screen by at least one repeat
            var go = new GameObject(f[0]);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(camX0, bottom, 0);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(n * tileW, h);
            sr.sortingOrder = int.Parse(f[5], CI);
            if (f.Length > 6 && f[6] != "") sr.sortingLayerID = SortingLayerId(f[6]);
            layerRenderers.Add(sr);
            var par = go.AddComponent<Paralaxa>();
            par.camera = camGo.transform;
            par.factor = factor;
            par.repetare = tileW;
            log.Append($"{f[0]}: {tileW:0.0}x{h:0.0} units, y {bottom:0.00}..{bottom + h:0.00}, factor {factor}, {n} repeats; ");
        }

        // a layer that looks otherwise once a sign of the story is set (layer_after=): the bridge with its barrier broken
        foreach (var line in spec.TryGetValue("layer_after", out var after) ? after : new List<string>())
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            var sr = layerRenderers.Find(l => l.name == f[0]) ?? throw new Exception("layer_after: no layer " + f[0]);
            var dupa = sr.gameObject.AddComponent<StratDupaSemn>();
            dupa.semn = f[1];
            dupa.dupa = Layer(f[2], PpuPictat(sr.sprite));
            if (dupa.dupa.rect.size != sr.sprite.rect.size) throw new Exception($"layer_after: {f[2]} is not as large as the layer's picture");
            log.Append($"{f[0]} after {f[1]}: {f[2]}; ");
        }

        if (spec.TryGetValue("group", out var groups))
        {
            var f = groups[0].Split('|').Select(x => x.Trim()).ToArray();
            var prefabs = f[0].Split(',').Select(x => x.Trim())
                              .Select(x => AssetDatabase.LoadAssetAtPath<GameObject>(x) ?? throw new Exception("no prefab " + x)).ToArray();
            int count = int.Parse(f[1], CI), seed = int.Parse(f[7], CI);
            float spacing = float.Parse(f[2], CI), depth = float.Parse(f[3], CI), speed = float.Parse(f[4], CI),
                  walk = float.Parse(f[5], CI), onScreen = float.Parse(f[6], CI);
            var rnd = new System.Random(seed);
            float Rand(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            var at = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                float x = -i * spacing + Rand(-0.3f, 0.3f) * spacing, y = Rand(-depth / 2f, depth / 2f);
                for (int k = 0; k < 100 && i > 0 && Mathf.Abs(y - at[i - 1].y) < depth * 0.3f; k++) y = Rand(-depth / 2f, depth / 2f);
                at.Add(new Vector2(x, y));
            }
            var byDepth = Enumerable.Range(0, count).OrderByDescending(i => at[i].y).ToList();   // the furthest back first
            var grup = new GameObject("Grup").transform;
            Transform first = null;
            var where = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                var prefab = prefabs[i % prefabs.Length];
                var c = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                c.name = $"{prefab.name} {i + 1}";
                c.transform.SetParent(grup, false);
                c.transform.position = new Vector3(at[i].x, at[i].y, 0);
                var sg = c.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (!sg) sg = c.AddComponent<UnityEngine.Rendering.SortingGroup>();
                sg.sortingOrder = byDepth.IndexOf(i);   // further back on the road, drawn behind
                var t = c.AddComponent<TestMers>();
                t.viteza = speed;
                t.pauzaInainte = 1f;
                t.durataMers = walk;
                t.faza = i * 0.618034f % 1f;   // golden ratio steps: no two close to each other
                if (i == 0) first = c.transform;
                where.Append($"({at[i].x:0.0}, {at[i].y:0.00}) ");
            }
            float middle = (at.Max(p => p.x) + at.Min(p => p.x)) / 2f;
            float camX = middle + (0.5f - onScreen) * screenW;   // camera x that puts the group's middle there
            var follow = camGo.AddComponent<CameraUrmarire>();
            follow.tinta = first;
            follow.decalaj = new Vector2(camX - at[0].x, 0);
            camGo.transform.position = new Vector3(camX, camY, -10);
            foreach (var p in root.GetComponentsInChildren<Paralaxa>()) p.transform.position = new Vector3(camGo.transform.position.x, p.transform.position.y, 0);
            log.Append($"group: {count} x {string.Join("/", prefabs.Select(p => p.name))} at {where}(seed {seed}), {at.Max(p => p.x) - at.Min(p => p.x):0.0} units from first to last, " +
                       $"{speed} units/s for {walk}s, middle at {onScreen:0.00} of the screen; ");
        }

        // the ground (the layers of factor 0) must reach below the screen's bottom edge, or the sky shows under it
        var ground = layerRenderers.Where(l => Mathf.Approximately(l.GetComponent<Paralaxa>().factor, 0f)).ToList();
        if (ground.Count > 0)
        {
            var lowest = ground.OrderBy(l => l.transform.position.y).First();
            float covered = spec.TryGetValue("ui_bottom", out var ub) ? float.Parse(ub[0], CI) / 1080f * 2f * size : 0f;   // under the interface
            if (lowest.transform.position.y > camY - size + covered + 0.01f)
                log.Append($"WARNING: the screen's bottom edge (y {camY - size:0.00}) is below the bottom of {lowest.name} (y {lowest.transform.position.y:0.00}): raise camera_y or add ground under it; ");
        }

        if (spec.TryGetValue("battle", out var battle))
        {
            var f = battle[0].Split('|').Select(x => x.Trim()).ToArray();
            float N(int i) => float.Parse(f[i], CI);
            var a = new GameObject("Lupta").AddComponent<FangsHonor.Lupta.AsezareLupta>();
            a.aliat = AssetDatabase.LoadAssetAtPath<GameObject>(f[0]) ?? throw new Exception("no prefab " + f[0]);
            a.inamic = AssetDatabase.LoadAssetAtPath<GameObject>(f[1]) ?? throw new Exception("no prefab " + f[1]);
            float allyX = N(2), allyStep = N(3), enemyX = N(4), enemyStep = N(5), lowY = N(6), highY = N(7);
            a.aliati = int.Parse(f[8], CI);
            a.inamici = int.Parse(f[9], CI);
            for (int i = 0; i < FangsHonor.Lupta.AsezareLupta.Locuri; i++)
            {
                var (line, col) = FangsHonor.Lupta.AsezareLupta.Loc(i);
                float y = line == 1 ? highY : lowY;
                a.locuriAliati[i] = new Vector2(allyX - col * allyStep, y);
                a.locuriInamici[i] = new Vector2(enemyX + col * enemyStep, y);
            }
            log.Append($"battle: {a.aliat.name} x{a.aliati} from x {allyX} every {allyStep}, {a.inamic.name} x{a.inamici} from x {enemyX} every {enemyStep}, lines at y {lowY} and {highY}; ");
            if (f.Length > 11)
            {
                a.imaginiAliat = AssetDatabase.LoadAssetAtPath<FangsHonor.Lupta.ImaginiLovitura>(f[10]) ?? throw new Exception("no strike images " + f[10] + " (LovituraBuilder)");
                a.imaginiInamic = AssetDatabase.LoadAssetAtPath<FangsHonor.Lupta.ImaginiLovitura>(f[11]) ?? throw new Exception("no strike images " + f[11] + " (LovituraBuilder)");
                var lovitura = a.gameObject.AddComponent<FangsHonor.Lupta.Lovitura>();
                lovitura.neluminat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
                lovitura.lumina = global;
                log.Append($"strikes: {a.imaginiAliat.name} and {a.imaginiInamic.name}; ");
            }
            if (f.Length > 15)
            {
                a.fisaAliat = AssetDatabase.LoadAssetAtPath<FangsHonor.Lupta.FisaLuptator>(f[12]) ?? throw new Exception("no fighter sheet " + f[12] + " (LuptatoriBuilder)");
                a.fisaInamic = AssetDatabase.LoadAssetAtPath<FangsHonor.Lupta.FisaLuptator>(f[13]) ?? throw new Exception("no fighter sheet " + f[13] + " (LuptatoriBuilder)");
                var ui = a.gameObject.AddComponent<FangsHonor.Interfata.InterfataLupta>();
                ui.asezare = a;
                ui.tema = AssetDatabase.LoadAssetAtPath<FangsHonor.Interfata.TemaInterfata>(f[14]) ?? throw new Exception("no interface theme " + f[14] + " (InterfataBuilder)");
                ui.obiecte = AssetDatabase.LoadAssetAtPath<FangsHonor.Lupta.ObiecteGrup>(f[15]) ?? throw new Exception("no group items " + f[15] + " (LuptatoriBuilder)");
                var lov = a.GetComponent<FangsHonor.Lupta.Lovitura>();
                if (lov != null)
                {
                    lov.tema = ui.tema;
                    lov.estompare = BlurMaterial();
                    lov.imagine = FadeMaterial();
                }
                var runde = a.gameObject.AddComponent<FangsHonor.Lupta.LuptaPeRunde>();
                runde.asezare = a;
                runde.ui = ui;
                runde.lovitura = a.GetComponent<FangsHonor.Lupta.Lovitura>();
                log.Append($"sheets {a.fisaAliat.name} and {a.fisaInamic.name}, fight interface, rounds; ");
            }
        }

        if (spec.TryGetValue("clock", out var clock))
        {
            var ceas = new GameObject("Ceas").AddComponent<FangsHonor.Interfata.CeasPeEcran>();
            ceas.tema = AssetDatabase.LoadAssetAtPath<FangsHonor.Interfata.TemaInterfata>(clock[0]) ?? throw new Exception("no interface theme " + clock[0] + " (InterfataBuilder)");
            log.Append("day/night clock; ");
        }

        Lights(spec, global, layerRenderers, camGo, screenW, size, camY, log);
        Routes(spec, layerRenderers, camGo.transform, screenW, log);
        PortraitZone(spec, log);
        Rare(spec, layerRenderers, camGo.transform, log);
        if (spec.ContainsKey("fast_key")) new GameObject("Grabeste timpul").AddComponent<GrabesteTimpul>();
        EditorSceneManager.SaveScene(scene, scenePath);
        var inBuild = EditorBuildSettings.scenes.ToList();
        if (!inBuild.Any(x => x.path == scenePath))
        {
            inBuild.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = inBuild.ToArray();
            log.Append("added to the Build Settings; ");
        }
        return $"{scenePath}: {log}camera size {size}, y {camY}";
    }

    /// <summary>The id of a sorting layer, made if there is none of that name: behind all the others, or in front.</summary>
    static int SortingLayerId(string name, bool inFront = false)
    {
        foreach (var l in SortingLayer.layers)
            if (l.name == name) return l.id;
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var list = tags.FindProperty("m_SortingLayers");
        int at = inFront ? list.arraySize : 0;
        list.InsertArrayElementAtIndex(at);
        var e = list.GetArrayElementAtIndex(at);
        e.FindPropertyRelative("name").stringValue = name;
        e.FindPropertyRelative("uniqueID").longValue = (uint)new System.Random(name.GetHashCode()).Next(1, int.MaxValue);
        e.FindPropertyRelative("locked").boolValue = false;
        tags.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return SortingLayer.layers.First(l => l.name == name).id;
    }

    // A walk from one place into another: layers laid out of pieces (route=) and far layers that fade (fade=).
    static void Routes(Dictionary<string, List<string>> spec, List<SpriteRenderer> layers, Transform cam, float screenW, StringBuilder log)
    {
        float camStart = cam.position.x, travel = 0f;
        if (spec.TryGetValue("group", out var g))
        {
            var gf = g[0].Split('|').Select(x => x.Trim()).ToArray();
            travel = float.Parse(gf[4], CI) * float.Parse(gf[5], CI);
        }
        float hw = screenW / 2f + 4f;   // half the widest screen, and a little more
        foreach (var line in spec.TryGetValue("route", out var rl) ? rl : new List<string>())
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            var sr = layers.FirstOrDefault(l => l.name == f[0]) ?? throw new Exception("route: no layer " + f[0]);
            var par = sr.GetComponent<Paralaxa>();
            float k = 1f - par.factor;   // how far along the layer the screen goes for each unit the camera goes
            float ppu = PpuPictat(sr.sprite);
            var anchors = f[1].Split(',').Select(x => camStart + float.Parse(x, CI)).ToArray();
            var toks = f[2].Split(',').Select(x => x.Trim()).Where(x => x.Length > 0)
                           .Select(t => (png: t.TrimStart('@').TrimEnd('*'), rep: t.EndsWith("*"), anchor: t.StartsWith("@"))).ToList();
            var sprites = toks.Select(t => Layer(t.png, ppu)).ToList();
            float W(int i) => sprites[i].bounds.size.x;
            float U(float camX) => (camX - camStart) * k;   // the point of the layer in the screen's middle with the camera at camX
            int first = toks.FindIndex(t => t.anchor);
            if (first < 0) throw new Exception("route " + f[0] + ": no anchor (@)");
            var placed = new List<(int i, float left)>();
            float x0 = U(anchors[0]) - W(first) / 2f, cur = x0;
            placed.Add((first, x0));
            for (int j = first - 1; j >= 0; j--)   // leftwards, down to beyond the screen at the start
            {
                if (toks[j].rep) while (cur > -hw) { cur -= W(j); placed.Add((j, cur)); }
                else { cur -= W(j); placed.Add((j, cur)); }
            }
            cur = x0 + W(first);
            int a = 1;
            float rightLimit = U(camStart + travel) + hw;
            for (int j = first + 1; j < toks.Count; j++)   // rightwards: as many repeats as bring the next anchor to its place
            {
                if (toks[j].rep)
                {
                    int next = toks.FindIndex(j + 1, t => t.anchor), n;
                    if (next >= 0 && a < anchors.Length)
                    {
                        float fixedW = 0f;
                        for (int q = j + 1; q < next; q++) fixedW += W(q);
                        n = Mathf.Max(0, Mathf.RoundToInt((U(anchors[a]) - W(next) / 2f - fixedW - cur) / W(j)));
                    }
                    else n = Mathf.Max(1, Mathf.CeilToInt((rightLimit - cur) / W(j)));
                    for (int q = 0; q < n; q++) { placed.Add((j, cur)); cur += W(j); }
                }
                else
                {
                    if (toks[j].anchor) a++;
                    placed.Add((j, cur));
                    cur += W(j);
                }
            }
            placed.Sort((p, q) => p.left.CompareTo(q.left));
            void Pieces(SpriteRenderer host)
            {
                var list = new List<SpriteRenderer>();
                foreach (var (i, left) in placed)
                {
                    var go = new GameObject($"{host.name}: {Path.GetFileNameWithoutExtension(toks[i].png)}");
                    go.transform.SetParent(host.transform, false);
                    go.transform.localPosition = new Vector3(left + W(i) / 2f, 0f, 0f);   // the sprites' pivot is at the bottom middle
                    var r = go.AddComponent<SpriteRenderer>();
                    r.sprite = sprites[i];
                    r.sharedMaterial = host.sharedMaterial;
                    r.sortingLayerID = host.sortingLayerID;
                    r.sortingOrder = host.sortingOrder;
                    r.color = host.color;
                    r.enabled = host.enabled;
                    list.Add(r);
                }
                host.sprite = null;   // it draws nothing now; its colour and on/off (time of day, fog) go to the pieces
                var ps = host.gameObject.AddComponent<PieseStrat>();
                ps.sursa = host;
                ps.piese = list.ToArray();
            }
            var veil = sr.transform.Find("Ceata peste " + sr.name)?.GetComponent<SpriteRenderer>();   // a near layer's own fog
            Pieces(sr);
            if (veil != null) Pieces(veil);
            par.repetare = 0f;
            log.Append($"route {f[0]}: {placed.Count} pieces from x {placed[0].left:0.0} to {cur:0.0} (layer units), anchors at camera +{f[1]}; ");
        }
        foreach (var line in spec.TryGetValue("fade", out var fl) ? fl : new List<string>())
        {
            var all = line.Split('|').Select(x => x.Trim()).ToArray();
            var f = all.Where(x => !x.StartsWith("urca=") && x != "muta").ToArray();
            var sr = layers.FirstOrDefault(l => l.name == f[0]) ?? throw new Exception("fade: no layer " + f[0]);
            var ap = sr.gameObject.AddComponent<ApareCuCamera>();
            var urca = all.FirstOrDefault(x => x.StartsWith("urca="));
            if (urca != null) ap.urcare = float.Parse(urca.Substring(5), CI);
            ap.camera = cam;
            ap.apare = f[1] == "in";
            float D(int i) => camStart + float.Parse(f[i], CI);
            ap.schimbare = new Vector2(D(2), D(3));
            if (f.Length > 5) ap.inapoi = new Vector2(D(4), D(5));
            ap.doarMuta = all.Contains("muta");
            if (!ap.doarMuta)
            {
                var c = sr.color;
                c.a = ap.apare ? 0f : 1f;
                sr.color = c;
            }
            log.Append($"fade {f[0]} {f[1]}{(ap.doarMuta ? " (moves only)" : "")} at camera +{f[2]}..{f[3]}{(f.Length > 5 ? $", back +{f[4]}..{f[5]}" : "")}; ");
        }
    }

    // Something seen only now and then along the way (rare=).
    static void Rare(Dictionary<string, List<string>> spec, List<SpriteRenderer> layers, Transform cam, StringBuilder log)
    {
        foreach (var line in spec.TryGetValue("rare", out var rl) ? rl : new List<string>())
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            float N(int i) => float.Parse(f[i], CI);
            float factor = N(3), period = N(4), first = N(7);
            var go = new GameObject(Path.GetFileNameWithoutExtension(f[0]));
            // in the middle of the screen once the camera has gone `first`: start + first * factor = camStart + first
            go.transform.position = new Vector3(cam.position.x + first * (1f - factor), N(2), 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Layer(f[0], N(1), true);
            sr.sortingOrder = (int)N(5);
            if (f[6] != "") sr.sortingLayerID = SortingLayerId(f[6]);
            var par = go.AddComponent<Paralaxa>();
            par.camera = cam;
            par.factor = factor;
            par.repetare = period;
            var layer = layers.FirstOrDefault(l => l.name == f[8]) ?? throw new Exception("rare: no layer " + f[8]);
            var ps = go.AddComponent<PieseStrat>();
            ps.sursa = layer;
            ps.piese = new[] { sr };
            log.Append($"rare {go.name}: first after {first} units, then every {period / (1f - factor):0} units of walking, coloured like {f[8]}; ");
        }
    }

    // The square of land behind the faces in the fight's interface.
    static void PortraitZone(Dictionary<string, List<string>> spec, StringBuilder log)
    {
        if (!spec.TryGetValue("portrait_zone", out var pz)) return;
        var f = pz[0].Split('|').Select(x => float.Parse(x.Trim(), CI)).ToArray();
        var z = new GameObject("Zona portretului").AddComponent<ZonaPortret>();
        z.transform.position = new Vector3(f[0], f[1], 0f);
        z.latura = f[2];
        z.luminare = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/LuminarePortret.shader");
        log.Append($"portrait zone at ({f[0]}, {f[1]}), side {f[2]}; ");
    }

    static Color Hex(string s) => ColorUtility.TryParseHtmlString(s.Trim(), out var c) ? c : throw new Exception("not a colour: " + s);

    // Times of day, stars and torches.
    static void Lights(Dictionary<string, List<string>> spec, Light2D global, List<SpriteRenderer> layers, GameObject camGo,
                       float screenW, float size, float camY, StringBuilder log)
    {
        if (!spec.TryGetValue("moments", out var mf)) return;
        var m = Read(mf[0]);
        var go = new GameObject("Momentul zilei");
        var mz = go.AddComponent<FangsHonor.Lumina.MomentulZilei>();
        mz.luminaGenerala = global;
        mz.straturi = layers.ToArray();
        foreach (var line in m["moment"])
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            var cols = f[3].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Hex).ToArray();
            if (cols.Length != layers.Count) throw new Exception($"moment {f[0]}: {cols.Length} layer colours for {layers.Count} layers");
            mz.momente.Add(new FangsHonor.Lumina.MomentulZilei.Moment
            {
                nume = f[0], lumina = Hex(f[1]), intensitate = float.Parse(f[2], CI), straturi = cols,
                torte = float.Parse(f[4], CI), stele = float.Parse(f[5], CI),
            });
        }
        mz.laPornire = m.TryGetValue("start", out var st) ? int.Parse(st[0], CI) - 1 : 0;
        if (m.TryGetValue("fade", out var fd)) mz.durata = float.Parse(fd[0], CI);

        if (spec.TryGetValue("stars", out var sv) && sv[0] == "1")
        {
            // over the uppermost sky: a way from one land to another has two, one fading into the other
            var sky = layers.Where(l => l.name.StartsWith("Cer")).OrderBy(l => l.sortingOrder).LastOrDefault() ?? layers.FirstOrDefault();
            mz.stele = Stars(camGo.transform, screenW, size, sky);
            log.Append("stars; ");
        }

        if (spec.TryGetValue("weather", out var wf)) Weather(Read(wf[0]), mz, layers, camGo.transform, screenW, size, camY, log);

        var torch = TorchPrefab();
        var hands = spec.TryGetValue("torch_hand", out var th) ? th.Select(l => l.Split('|').Select(x => x.Trim()).ToArray()).ToList() : new List<string[]>();
        if (spec.TryGetValue("torches", out var tv))
        {
            var members = GameObject.Find("Grup")?.transform ?? throw new Exception("torches need a group");
            foreach (var idx in tv[0].Split(',').Select(x => int.Parse(x.Trim(), CI)))
            {
                var who = members.GetChild(idx - 1);
                var t = ((GameObject)PrefabUtility.InstantiatePrefab(torch)).GetComponent<FangsHonor.Lumina.Torta>();
                t.transform.SetParent(who, false);
                t.desene = who.GetComponent<FangsHonor.Personaje.Desene>();
                // the character's own hands and fists (Tools/unity/PumnBuilder.cs), else the hands this scene names
                var own = who.GetComponent<FangsHonor.Lumina.TortaInMana>();
                if (own != null && own.prinderi.Count > 0)
                {
                    foreach (var pr in own.prinderi)
                    {
                        var drawing = who.Find(pr.desen) ?? throw new Exception($"no drawing {pr.desen} in {who.name}");
                        var bone = drawing.GetComponentsInChildren<Transform>(true).FirstOrDefault(b => b.name == pr.os)
                                   ?? throw new Exception($"no bone {pr.os} in {pr.desen}");
                        t.maini.Add(new FangsHonor.Lumina.Torta.Mana { desen = drawing.gameObject, os = bone, apucare = pr.apucare, pumn = pr.pumn, unghi = pr.unghi });
                    }
                    mz.torte.Add(t);
                    log.Append($"torch in {who.name}'s fist; ");
                    continue;
                }
                foreach (var h in hands)
                {
                    var drawing = who.Find(h[0]) ?? throw new Exception($"no drawing {h[0]} in {who.name}");
                    var bones = drawing.GetComponentsInChildren<Transform>(true);
                    var bone = bones.FirstOrDefault(b => b.name == h[1]) ?? bones.FirstOrDefault(b => b.name == h[1] + "_1")
                               ?? throw new Exception($"no bone {h[1]} in {h[0]}");
                    var xy = h[2].Split(',').Select(x => float.Parse(x.Trim(), CI)).ToArray();
                    t.maini.Add(new FangsHonor.Lumina.Torta.Mana { desen = drawing.gameObject, os = bone, apucare = new Vector2(xy[0], xy[1]) });
                }
                mz.torte.Add(t);
                log.Append($"torch in {who.name}'s hand; ");
            }
        }
        foreach (var line in spec.TryGetValue("ground_torch", out var gt) ? gt : new List<string>())
        {
            var xy = line.Split(',').Select(x => float.Parse(x.Trim(), CI)).ToArray();
            var ground = GroundTorchPrefab();
            var t = ((GameObject)PrefabUtility.InstantiatePrefab(ground != null ? ground : torch)).GetComponent<FangsHonor.Lumina.Torta>();
            t.name = "Torta in pamant";
            t.transform.position = new Vector3(xy[0], xy[1], 0);
            if (ground == null)   // no mound image: the held torch, longer, stuck a quarter deep
            {
                t.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = -5;   // behind the characters, over the road
                t.lungime = 3.2f;
                t.sub = 0.25f;
                t.aplecare = 4f;
            }
            mz.torte.Add(t);
            log.Append($"torch in the ground at ({xy[0]}, {xy[1]}); ");
        }
        log.Append($"times of day: {string.Join(", ", mz.momente.Select(x => x.nume))}, start {mz.momente[mz.laPornire].nume}; ");
    }

    static void Weather(Dictionary<string, List<string>> w, FangsHonor.Lumina.MomentulZilei mz, List<SpriteRenderer> layers, Transform cam,
                        float screenW, float size, float camY, StringBuilder log)
    {
        float[] Floats(string key) => w.TryGetValue(key, out var l) ? l[0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => float.Parse(x, CI)).ToArray() : new float[0];
        foreach (var line in w["vreme"])
        {
            var f = line.Split('|').Select(x => x.Trim()).ToArray();
            mz.vremi.Add(new FangsHonor.Lumina.MomentulZilei.Vreme
            {
                nume = f[0], lumina = float.Parse(f[1], CI), gri = float.Parse(f[2], CI), ceata = float.Parse(f[3], CI),
                ploaie = float.Parse(f[4], CI), torte = float.Parse(f[5], CI), nori = f.Length > 6 ? float.Parse(f[6], CI) : 0f,
            });
        }
        mz.vremeLaPornire = w.TryGetValue("start", out var st) ? int.Parse(st[0], CI) - 1 : 0;

        // a sheet of fog right in front of each layer that fades into it: the farther, the denser (plain colour, unlit);
        // a layer in front of the characters (parallax factor below 0) gets it only over its own shape, not the screen
        var dens = Floats("ceata_straturi");
        if (dens.Length != layers.Count) throw new Exception($"ceata_straturi: {dens.Length} values for {layers.Count} layers");
        var unlit = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        var sheets = new List<SpriteRenderer>();
        var sheetDens = new List<float>();
        for (int i = 0; i < layers.Count; i++)
        {
            if (dens[i] <= 0f) continue;
            if (layers[i].GetComponent<Paralaxa>().factor < 0f)
            {
                var veil = new GameObject("Ceata peste " + layers[i].name);
                veil.transform.SetParent(layers[i].transform, false);   // moves with the layer
                var vr = veil.AddComponent<SpriteRenderer>();
                vr.sprite = layers[i].sprite;
                vr.drawMode = layers[i].drawMode;
                vr.tileMode = layers[i].tileMode;
                vr.size = layers[i].size;
                vr.sharedMaterial = VeilMaterial();
                vr.sortingLayerID = layers[i].sortingLayerID;
                vr.sortingOrder = layers[i].sortingOrder + 3;
                vr.color = Color.clear;
                vr.enabled = false;
                sheets.Add(vr);
                sheetDens.Add(dens[i]);
                continue;
            }
            var go = new GameObject("Ceata peste " + layers[i].name);
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0f, 0f, 10f);
            go.transform.localScale = new Vector3(screenW * 1.3f, size * 2.6f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sharedMaterial = unlit;
            sr.sortingLayerID = layers[i].sortingLayerID;
            sr.sortingOrder = layers[i].sortingOrder + 3;   // over the layer (and the stars at +1, puddles at +1, ripples at +2)
            sr.color = Color.clear;
            sr.enabled = false;
            sheets.Add(sr);
            sheetDens.Add(dens[i]);
        }
        mz.panzeCeata = sheets.ToArray();
        mz.desimePanze = sheetDens.ToArray();

        // the bad weather's sky: clouds over the fair one (over both, on a way from one land to another) and its stars, under
        // its fog, as far away as it is
        if (w.TryGetValue("nori", out var nv))
        {
            var skies = layers.Where(l => l.name.StartsWith("Cer")).ToList();
            if (skies.Count == 0) throw new Exception("nori: no layer named Cer...");
            var sky = skies[0];
            var clouds = Layer(nv[0], PpuPictat(sky.sprite));
            if (clouds.rect.size != sky.sprite.rect.size) throw new Exception($"nori: {nv[0]} is not as large as {sky.name}'s picture");
            var go = new GameObject("Nori de ploaie");
            go.transform.SetParent(sky.transform.parent, false);
            go.transform.position = sky.transform.position + new Vector3(0f, 0f, 0.1f);   // (behind a sheet of the same order)
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = clouds;
            sr.drawMode = sky.drawMode;
            sr.tileMode = sky.tileMode;
            sr.size = sky.size;
            sr.sortingLayerID = sky.sortingLayerID;
            sr.sortingOrder = skies.Max(l => l.sortingOrder) + 2;
            sr.color = Color.clear;
            sr.enabled = false;
            var from = sky.GetComponent<Paralaxa>();
            var par = go.AddComponent<Paralaxa>();
            par.camera = from.camera;
            par.factor = from.factor;
            par.repetare = from.repetare;
            go.AddComponent<FangsHonor.Sat.NoriPloaie>().cer = sky;
            log.Append("clouds for the bad weather; ");
        }

        var mat = FogMaterial();
        mz.ceataPlutind = new[]
        {
            FogBand("Ceata in spate", cam, screenW, camY, -2.5f, 6f, 7f, 14f, -16, mat),   // behind the characters, over the road
            FogBand("Ceata la sol", cam, screenW, camY, -3f, 0.5f, 6f, 11f, 55, mat),      // along the ground, in front of them and of the foreground
        };
        mz.desimePlutire = Floats("ceata_plutire");
        mz.ploaie = Rain(cam, screenW, size, mat);
        mz.cadere = size * 2f + 4f;
        mz.stropi = Splashes(cam, screenW, camY, mat);
        mz.picaturiEcran = ScreenDrops(cam, screenW, size);
        if (w.ContainsKey("balti")) Puddles(w, mz, layers, cam, mat, log);
        log.Append($"weather: {string.Join(", ", mz.vremi.Select(x => x.nume))}, start {mz.vremi[mz.vremeLaPornire].nume}; ");
    }

    // Puddles on the road, a few spread along a long stretch of it (each comes round again after it, on its own, so
    // they do not repeat as often as the road image does), each with ripples.
    static void Puddles(Dictionary<string, List<string>> w, FangsHonor.Lumina.MomentulZilei mz, List<SpriteRenderer> layers, Transform cam, Material mat, StringBuilder log)
    {
        var pngs = w["balti"][0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        float ppu = float.Parse(w["balti_ppu"][0], CI);
        var yy = w["balti_y"][0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => float.Parse(x, CI)).ToArray();
        var road = layers.FirstOrDefault(l => l.name == w["balti_strat"][0].Trim()) ?? throw new Exception("no layer " + w["balti_strat"][0]);
        int count = w.TryGetValue("balti_numar", out var bn) ? int.Parse(bn[0], CI) : pngs.Length;
        float period = w.TryGetValue("balti_perioada", out var bp) ? float.Parse(bp[0], CI) : road.GetComponent<Paralaxa>().repetare;
        var sprites = pngs.Select(png =>
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spritePixelsPerUnit = ppu;
            s.mipmapEnabled = true;
            s.alphaIsTransparency = true;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(png);
        }).ToArray();
        var rnd = new System.Random(7);
        var puddles = new List<SpriteRenderer>();
        var ripples = new List<ParticleSystem>();
        var root = new GameObject("Balti").transform;
        for (int j = 0; j < count; j++)
        {
            var sprite = sprites[j % sprites.Length];
            float x = cam.position.x - period / 2f + (j + 0.5f + ((float)rnd.NextDouble() - 0.5f) * 0.6f) * period / count;
            float y = yy[0] + (float)rnd.NextDouble() * (yy[1] - yy[0]);
            var go = new GameObject($"Balta {j + 1}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            var par = go.AddComponent<Paralaxa>();   // stays on the ground, comes round again after a period
            par.camera = cam;
            par.factor = 0f;
            par.repetare = period;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = road.sortingLayerID;
            sr.sortingOrder = road.sortingOrder + 1;
            sr.color = Color.clear;
            sr.enabled = false;
            puddles.Add(sr);
            // ripples: flat rings that spread on the water and fade
            var b = sprite.bounds.size;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
            main.startSpeed = 0f;
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.startSizeZ = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 30;
            var e = ps.emission;
            e.rateOverTime = 0f;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(b.x * 0.55f, b.y * 0.3f, 0.01f);
            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.25f, 1f, 1f));
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.sortingLayerID = road.sortingLayerID;
            r.sortingOrder = road.sortingOrder + 2;
            r.enabled = false;
            ripples.Add(ps);
        }
        mz.balti = puddles.ToArray();
        mz.cercuri = ripples.ToArray();
        log.Append($"{puddles.Count} puddles every {period} units of {road.name}; ");
    }

    const string FogPath = "Assets/Art/Efecte/Ceata.mat";

    /// <summary>The material of fog and rain: soft dots, blended over (not added like the flame).</summary>
    static Material FogMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(FogPath);
        if (mat != null) return mat;
        var src = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat")
                  ?? throw new Exception("no URP ParticlesUnlit material");
        mat = new Material(src) { name = "Ceata" };
        mat.SetFloat("_Surface", 1);
        mat.SetFloat("_Blend", 0);   // alpha
        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        var dot = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
        if (dot != null) mat.SetTexture("_BaseMap", dot);
        Directory.CreateDirectory(Path.GetDirectoryName(FogPath));
        AssetDatabase.CreateAsset(mat, FogPath);
        return mat;
    }

    static ParticleSystem Particles(string name, Transform cam, Vector3 at, Material mat, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(cam, false);
        go.transform.localPosition = at;
        var ps = go.AddComponent<ParticleSystem>();
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.sortingOrder = order;
        r.enabled = false;
        var e = ps.emission;
        e.rateOverTime = 0f;
        return ps;
    }

    // Big soft patches of fog drifting slowly left, in a band of the world (y from low to high), around the camera.
    static ParticleSystem FogBand(string name, Transform cam, float screenW, float camY, float low, float high, float min, float max, int order, Material mat)
    {
        var ps = Particles(name, cam, new Vector3(0f, (low + high) / 2f - camY, 10f), mat, order);
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.duration = 10f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(14f, 22f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(min, max);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0.9f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 90;
        var e = ps.emission;
        e.rateOverTime = 4.5f;   // always on; the weather shows it or not
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(screenW * 1.6f, high - low, 0.01f);
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.6f, -0.2f);
        vel.y = new ParticleSystem.MinMaxCurve(-0.02f, 0.02f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        return ps;
    }

    // Rain: thin streaks falling a little slanted (the wind from the right), over everything; how much, how fast and
    // what colour MomentulZilei sets from the weather and the light.
    static ParticleSystem Rain(Transform cam, float screenW, float size, Material mat)
    {
        var ps = Particles("Ploaie", cam, new Vector3(screenW * 0.15f, size + 2f, 10f), mat, 60);
        var main = ps.main;
        main.loop = true;
        main.startLifetime = 2f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.13f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.45f), new Color(1f, 1f, 1f, 0.85f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 6000;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(screenW * 1.7f, 0.5f, 0.01f);
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-3f);
        vel.y = new ParticleSystem.MinMaxCurve(-18f);
        vel.z = new ParticleSystem.MinMaxCurve(0f);
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.06f;
        r.lengthScale = 1f;
        return ps;
    }

    const string VeilPath = "Assets/Art/Efecte/CeataSilueta.mat";

    // Fog over one sprite's shape only (FangsHonor/SilhuetaCeata): colour and thickness from the SpriteRenderer's colour.
    static Material VeilMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(VeilPath);
        if (mat != null) return mat;
        var shader = Shader.Find("FangsHonor/SilhuetaCeata") ?? throw new Exception("no shader FangsHonor/SilhuetaCeata (Assets/Shaders)");
        mat = new Material(shader) { name = "CeataSilueta" };
        Directory.CreateDirectory(Path.GetDirectoryName(VeilPath));
        AssetDatabase.CreateAsset(mat, VeilPath);
        return mat;
    }

    const string BlurPath = "Assets/Art/Efecte/EstompareFundal.mat";

    /// <summary>The material that blurs and darkens the fight behind a strike (shader FangsHonor/EstompareFundal), made if missing.</summary>
    static Material BlurMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(BlurPath);
        if (mat != null) return mat;
        var shader = Shader.Find("FangsHonor/EstompareFundal") ?? throw new Exception("no shader FangsHonor/EstompareFundal (Assets/Shaders)");
        mat = new Material(shader) { name = "EstompareFundal" };
        AssetDatabase.CreateAsset(mat, BlurPath);
        return mat;
    }

    const string FadePath = "Assets/Art/Efecte/ImagineEstompata.mat";

    /// <summary>The material that fades a strike image's cut edges (shader FangsHonor/ImagineEstompata), made if missing.</summary>
    static Material FadeMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(FadePath);
        if (mat != null) return mat;
        var shader = Shader.Find("FangsHonor/ImagineEstompata") ?? throw new Exception("no shader FangsHonor/ImagineEstompata (Assets/Shaders)");
        mat = new Material(shader) { name = "ImagineEstompata" };
        AssetDatabase.CreateAsset(mat, FadePath);
        return mat;
    }

    const string DropPath = "Assets/Art/Efecte/PicaturaEcran.mat";

    /// <summary>The 2D renderer keeps what was drawn up to the Default sorting layer (Camera Sorting Layer Texture), so
    /// the drops on the screen, on the "Ecran" layer in front, can bend it.</summary>
    static string ScreenBehindDrops()
    {
        var guid = AssetDatabase.FindAssets("t:Renderer2DData").FirstOrDefault() ?? throw new Exception("no 2D renderer data");
        var data = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(guid));
        var so = new SerializedObject(data);
        so.FindProperty("m_UseCameraSortingLayersTexture").boolValue = true;
        so.FindProperty("m_CameraSortingLayersTextureBound").intValue = SortingLayer.NameToID("Default");
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        return AssetDatabase.GUIDToAssetPath(guid);
    }

    static Material DropMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(DropPath);
        if (mat == null)
        {
            var shader = Shader.Find("FangsHonor/PicaturaEcran") ?? throw new Exception("no shader FangsHonor/PicaturaEcran (Assets/Shaders)");
            mat = new Material(shader) { name = "PicaturaEcran" };
            Directory.CreateDirectory(Path.GetDirectoryName(DropPath));
            AssetDatabase.CreateAsset(mat, DropPath);
        }
        mat.SetFloat("_Refractie", 0.032f);   // how much it bends what is behind
        mat.SetFloat("_Luciu", 0.45f);        // how bright the water is
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // Rivulets on the screen, as on a wet lens: drops (not drawn themselves) stay with the camera and slide down,
    // wavering, each leaving a trail that bends what is behind it. Its shape (drawn in code) MomentulZilei puts on at
    // start; how many and how clear, from the rain.
    static ParticleSystem ScreenDrops(Transform cam, float screenW, float size)
    {
        int ecran = SortingLayerId("Ecran", inFront: true);
        ScreenBehindDrops();
        var mat = DropMaterial();
        var ps = Particles("Picaturi pe ecran", cam, new Vector3(0f, 0f, 9f), mat, 0);
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sortingLayerID = ecran;
        r.sortingOrder = -60;   // under the fight's strike (blur, images) and its interface, on the same layer
        r.renderMode = ParticleSystemRenderMode.None;   // no drop head: only the rivulet it leaves
        r.trailMaterial = mat;
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 6f);   // some stop soon, some run far
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.4f);   // big, as on a lens close to the eye
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.7f), new Color(1f, 1f, 1f, 1f));
        main.simulationSpace = ParticleSystemSimulationSpace.Local;   // on the lens: they move with the camera
        main.maxParticles = 60;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(screenW, size * 2f, 0.01f);
        sh.position = new Vector3(0f, size * 0.3f, 0f);   // most start in the upper part and run down
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.Local;
        vel.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        vel.y = new ParticleSystem.MinMaxCurve(-3.5f, -0.1f);   // some crawl, some run
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var noise = ps.noise;   // the wavering run, left and right
        noise.enabled = true;
        noise.separateAxes = true;
        noise.strengthX = new ParticleSystem.MinMaxCurve(0.2f);
        noise.strengthY = new ParticleSystem.MinMaxCurve(0.1f);
        noise.strengthZ = new ParticleSystem.MinMaxCurve(0f);
        noise.frequency = 0.35f;
        noise.scrollSpeed = 0.15f;
        noise.damping = true;
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.05f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var tr = ps.trails;
        tr.enabled = true;
        tr.ratio = 1f;
        tr.lifetime = new ParticleSystem.MinMaxCurve(0.6f);
        tr.minVertexDistance = 0.04f;
        tr.dieWithParticles = true;
        tr.inheritParticleColor = true;
        tr.textureMode = ParticleSystemTrailTextureMode.Stretch;
        tr.widthOverTrail = new ParticleSystem.MinMaxCurve(0.8f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 0.6f), new Keyframe(1f, 0.2f)));   // thinning behind, to a tip
        var tg = new Gradient();
        tg.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                   new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.55f, 0.6f), new GradientAlphaKey(0f, 1f) });
        tr.colorOverTrail = tg;
        return ps;
    }

    // Splashes jumping up from the road when it pours.
    static ParticleSystem Splashes(Transform cam, float screenW, float camY, Material mat)
    {
        const float low = -2.4f, high = 1.8f;
        var ps = Particles("Stropi", cam, new Vector3(0f, (low + high) / 2f - camY, 10f), mat, -10);
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.4f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.4f), new Color(1f, 1f, 1f, 0.75f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0.5f;
        main.maxParticles = 800;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(screenW * 1.2f, high - low, 0.01f);
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
        vel.y = new ParticleSystem.MinMaxCurve(1.2f, 2.4f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.4f));
        return ps;
    }

    const string TorchPath = "Assets/Art/Efecte/Torta.prefab", FlamePath = "Assets/Art/Efecte/Flacara.mat",
                 StickPath = "Assets/Art/Efecte/Torta.png",   // the painted stick (optional; without it, one drawn in code)
                 GroundTorchPath = "Assets/Art/Efecte/TortaPamant.prefab",
                 GroundStickPath = "Assets/Art/Efecte/Torta_Pamant.png";   // stuck in a little mound of earth (optional)

    /// <summary>Makes (again) the torch prefabs and their flame material: Assets/Art/Efecte/Torta.prefab (held) and, if
    /// its image is there, TortaPamant.prefab (stuck in the ground, with a little mound of earth).</summary>
    public static string Torch()
    {
        AssetDatabase.DeleteAsset(TorchPath);
        AssetDatabase.DeleteAsset(GroundTorchPath);
        var p = TorchPrefab();
        var g = GroundTorchPrefab();
        return $"{AssetDatabase.GetAssetPath(p)}{(g != null ? ", " + AssetDatabase.GetAssetPath(g) : "")} with {FlamePath}";
    }

    /// <summary>The torch stuck in the ground: the painted torch in its mound, standing on its bottom edge.</summary>
    static GameObject GroundTorchPrefab()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(GroundTorchPath);
        if (existing != null) return existing;
        if (AssetImporter.GetAtPath(GroundStickPath) == null) return null;
        return BuildTorch(GroundTorchPath, GroundStickPath, 0f, 3.4f, 0f, -5);   // drawn behind the characters, over the road
    }

    static Material FlameMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(FlamePath);
        if (mat != null) return mat;
        Directory.CreateDirectory(Path.GetDirectoryName(FlamePath));
        var src = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat")
                  ?? throw new Exception("no URP ParticlesUnlit material");
        mat = new Material(src) { name = "Flacara" };
        mat.SetFloat("_Surface", 1);
        mat.SetFloat("_Blend", 2);   // additive
        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        var dot = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
        if (dot != null) mat.SetTexture("_BaseMap", dot);
        AssetDatabase.CreateAsset(mat, FlamePath);
        return mat;
    }

    static GameObject TorchPrefab()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(TorchPath);
        if (existing != null) return existing;
        return BuildTorch(TorchPath, StickPath, 0.25f, 2.4f, -18f, 100);   // in a character's hand: over the drawing
    }

    // A torch prefab: the stick (its image's pivot "sub" of the way up, "length" units long), the flame, a glow and the light.
    static GameObject BuildTorch(string prefabPath, string stickPath, float sub, float length, float lean, int order)
    {
        var mat = FlameMaterial();
        var root = new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
        var t = root.AddComponent<FangsHonor.Lumina.Torta>();
        t.sub = sub;
        t.lungime = length;
        t.aplecare = lean;
        root.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = order;

        var bat = new GameObject("Bat").AddComponent<SpriteRenderer>();
        bat.transform.SetParent(root.transform, false);
        bat.sortingOrder = 100;
        t.bat = bat;
        if (AssetImporter.GetAtPath(stickPath) is TextureImporter imp)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = new Vector2(0.5f, t.sub);   // held a quarter of the way up
            s.spritePixelsPerUnit = 100;
            s.mipmapEnabled = true;
            s.alphaIsTransparency = true;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
            bat.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(stickPath);
        }

        var fl = new GameObject("Flacara");
        fl.transform.SetParent(root.transform, false);
        var ps = fl.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.0f, 1.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 2.0f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new Color(1f, 0.8f, 0.45f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.1f;
        main.maxParticles = 150;
        var em = ps.emission;
        em.rateOverTime = 70f;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Cone;
        sh.angle = 8f;
        sh.radius = 0.1f;
        sh.rotation = new Vector3(-90f, 0f, 0f);   // up the screen, not into it
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.95f, 0.75f), 0f), new GradientColorKey(new Color(1f, 0.6f, 0.2f), 0.4f), new GradientColorKey(new Color(0.75f, 0.18f, 0.05f), 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.12f), new GradientAlphaKey(0.5f, 0.6f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.25f));
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.35f;
        noise.frequency = 2.5f;
        var pr = fl.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = mat;
        pr.sortingOrder = 101;
        t.flacara = ps;

        // a soft glow around the flame: a few big, faint, slow particles
        var hg = new GameObject("Halou");
        hg.transform.SetParent(root.transform, false);
        var halo = hg.AddComponent<ParticleSystem>();
        var hm = halo.main;
        hm.loop = true;
        hm.duration = 1f;
        hm.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
        hm.startSpeed = 0f;
        hm.startSize = new ParticleSystem.MinMaxCurve(3f, 4.2f);
        hm.startColor = new Color(1f, 0.6f, 0.25f, 0.22f);
        hm.simulationSpace = ParticleSystemSimulationSpace.Local;
        hm.maxParticles = 12;
        var he = halo.emission;
        he.rateOverTime = 8f;
        var hs = halo.shape;
        hs.enabled = false;
        var hc = halo.colorOverLifetime;
        hc.enabled = true;
        var hgr = new Gradient();
        hgr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.4f), new GradientAlphaKey(0f, 1f) });
        hc.color = hgr;
        var hr = hg.GetComponent<ParticleSystemRenderer>();
        hr.sharedMaterial = mat;
        hr.sortingOrder = 99;
        t.halou = halo;

        var lg = new GameObject("Lumina");
        lg.transform.SetParent(root.transform, false);
        var light = lg.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = new Color(1f, 0.62f, 0.3f);
        light.intensity = 3.5f;
        light.pointLightInnerRadius = 0.5f;
        light.pointLightOuterRadius = 4.5f;
        light.falloffIntensity = 0.5f;
        light.targetSortingLayers = new[] { SortingLayer.NameToID("Default") };   // the ground and the characters, not the far layers
        t.lumina = light;

        Directory.CreateDirectory(Path.GetDirectoryName(prefabPath));
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    // Stars: small twinkling dots on the sky layer's sorting layer, just in front of the sky; they move with the camera.
    static ParticleSystem Stars(Transform cam, float screenW, float size, SpriteRenderer sky)
    {
        var go = new GameObject("Stele");
        go.transform.SetParent(cam, false);
        go.transform.localPosition = new Vector3(0f, size * 0.55f, 10f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.duration = 5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.8f, 0.87f, 1f), new Color(1f, 0.97f, 0.9f));
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 400;
        var em = ps.emission;
        em.rateOverTime = 50f;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(screenW * 1.05f, size * 0.9f, 0.01f);
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var pr = go.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = FlameMaterial();
        if (sky != null)
        {
            pr.sortingLayerID = sky.sortingLayerID;
            pr.sortingOrder = sky.sortingOrder + 1;
        }
        return ps;
    }
}
