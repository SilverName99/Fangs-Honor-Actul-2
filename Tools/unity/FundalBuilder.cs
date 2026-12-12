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
//   moments=<file>                           the times of day (MomentulZilei), from a file of lines:
//         moment=<name>|<light colour>|<light strength>|<colour of each layer, in layer order>|<torches 0..1>|<stars 0..1>
//         start=<1-based moment at start>   fade=<seconds of a change>      colours as #rrggbb, layer colours apart by spaces
//   stars=1                                  stars (particles) in the sky, seen as far as the moment says
//   torches=<1-based group members>          e.g. 1,4: they carry a torch (Assets/Art/Efecte/Torta.prefab, made if missing)
//   torch_hand=<drawing>|<hand bone>|<x,y>   the hand that holds it in each drawing, and where along the bone
//   ground_torch=<x>,<y>                     a torch stuck in the ground there, drawn behind the characters
//   battle=<ally prefab>|<enemy prefab>|<ally front x>|<ally spacing>|<enemy front x>|<enemy spacing>|<low line y>|<high line y>|<allies>|<enemies>
//         a test fight (AsezareLupta): allies on the left, enemies on the right, each side on 2 lines with 3 places
//         (front, middle, back; the front ones towards the middle). Each place of the high line (further back on the
//         road, drawn behind) is right above the one of the low line. Allies/enemies: how many without the test panel.
//         The camera stays still.
// The scene is added to the Build Settings (so the test panel can load it).
//   group=<prefab>|<count>|<spacing>|<depth>|<speed>|<walk seconds>|<group centre on screen>|<seed>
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
    /// tiled drawing), the given pixels per unit, mipmaps (layers are drawn smaller than their source).</summary>
    static Sprite Layer(string png, float ppu)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        s.spritePixelsPerUnit = ppu;
        s.mipmapEnabled = true;
        s.filterMode = FilterMode.Trilinear;
        s.wrapMode = TextureWrapMode.Clamp;
        s.alphaIsTransparency = true;
        imp.SetTextureSettings(s);
        imp.maxTextureSize = 4096;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(png);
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
            float tileW = sprite.rect.width / ppu, h = sprite.rect.height / ppu;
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

        if (spec.TryGetValue("group", out var groups))
        {
            var f = groups[0].Split('|').Select(x => x.Trim()).ToArray();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(f[0]) ?? throw new Exception("no prefab " + f[0]);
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
            log.Append($"group: {count} x {prefab.name} at {where}(seed {seed}), {at.Max(p => p.x) - at.Min(p => p.x):0.0} units from first to last, " +
                       $"{speed} units/s for {walk}s, middle at {onScreen:0.00} of the screen; ");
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
        }

        Lights(spec, global, layerRenderers, camGo, screenW, size, log);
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

    /// <summary>The id of a sorting layer, made (behind all the others) if there is none of that name.</summary>
    static int SortingLayerId(string name)
    {
        foreach (var l in SortingLayer.layers)
            if (l.name == name) return l.id;
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var list = tags.FindProperty("m_SortingLayers");
        list.InsertArrayElementAtIndex(0);
        var e = list.GetArrayElementAtIndex(0);
        e.FindPropertyRelative("name").stringValue = name;
        e.FindPropertyRelative("uniqueID").longValue = (uint)new System.Random(name.GetHashCode()).Next(1, int.MaxValue);
        e.FindPropertyRelative("locked").boolValue = false;
        tags.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return SortingLayer.layers.First(l => l.name == name).id;
    }

    static Color Hex(string s) => ColorUtility.TryParseHtmlString(s.Trim(), out var c) ? c : throw new Exception("not a colour: " + s);

    // Times of day, stars and torches.
    static void Lights(Dictionary<string, List<string>> spec, Light2D global, List<SpriteRenderer> layers, GameObject camGo,
                       float screenW, float size, StringBuilder log)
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
            mz.stele = Stars(camGo.transform, screenW, size, layers.Count > 0 ? layers[0] : null);
            log.Append("stars; ");
        }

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
            var t = ((GameObject)PrefabUtility.InstantiatePrefab(torch)).GetComponent<FangsHonor.Lumina.Torta>();
            t.name = "Torta in pamant";
            t.transform.position = new Vector3(xy[0], xy[1], 0);
            t.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = -5;   // behind the characters, over the road
            t.lungime = 3.2f;
            t.sub = 0.25f;
            t.aplecare = 4f;
            mz.torte.Add(t);
            log.Append($"torch in the ground at ({xy[0]}, {xy[1]}); ");
        }
        log.Append($"times of day: {string.Join(", ", mz.momente.Select(x => x.nume))}, start {mz.momente[mz.laPornire].nume}; ");
    }

    const string TorchPath = "Assets/Art/Efecte/Torta.prefab", FlamePath = "Assets/Art/Efecte/Flacara.mat",
                 StickPath = "Assets/Art/Efecte/Torta.png";   // the painted stick (optional; without it, one drawn in code)

    /// <summary>Makes (again) the torch prefab and its flame material: Assets/Art/Efecte/Torta.prefab.</summary>
    public static string Torch()
    {
        AssetDatabase.DeleteAsset(TorchPath);
        var p = TorchPrefab();
        return $"{AssetDatabase.GetAssetPath(p)} with {FlamePath}";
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
        var mat = FlameMaterial();
        var root = new GameObject("Torta");
        var t = root.AddComponent<FangsHonor.Lumina.Torta>();
        root.AddComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder = 100;   // in a character's hand: over the drawing

        var bat = new GameObject("Bat").AddComponent<SpriteRenderer>();
        bat.transform.SetParent(root.transform, false);
        bat.sortingOrder = 100;
        t.bat = bat;
        if (AssetImporter.GetAtPath(StickPath) is TextureImporter imp)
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
            bat.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(StickPath);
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
        light.intensity = 6f;
        light.pointLightInnerRadius = 0.6f;
        light.pointLightOuterRadius = 7f;
        light.falloffIntensity = 0.5f;
        light.targetSortingLayers = new[] { SortingLayer.NameToID("Default") };   // the ground and the characters, not the far layers
        t.lumina = light;

        Directory.CreateDirectory(Path.GetDirectoryName(TorchPath));
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, TorchPath);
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
