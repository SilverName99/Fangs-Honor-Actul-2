// Side-view scenes with a moving (parallax) background, from a text spec. Outside Assets/; run in the open Editor:
//   unity command script run --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["path/fundal.txt"]'
//
// fundal.txt (one "key=value" per line, "#" starts a comment; y = 0 is where the characters' feet are):
//   scene=Assets/Scenes/X.unity              the scene, made anew each time
//   camera_size=12.6                         orthographic size (half the screen height, in units)
//   camera_y=8.2                             camera height
//   layer=<name>|<image>|<pixels per unit>|<y of the image's bottom edge>|<parallax factor>|<sorting order>
//         far to near; the image repeats side by side (Tools/fundal/tile_h.py). Factor: 1 = with the camera, 0 = the
//         ground the characters walk on, below 0 = in front of them. Sorting order: below 0 behind the characters.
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
            var line = raw.Split('#')[0].Trim();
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

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = size;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.5f, 0.45f);
        camGo.AddComponent<UniversalAdditionalCameraData>();
        camGo.transform.position = new Vector3(0, camY, -10);
        new GameObject("Global Light 2D").AddComponent<Light2D>().lightType = Light2D.LightType.Global;
        float screenW = size * 2 * 16f / 9f;   // the widest screen we plan for: 16:9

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
            go.transform.position = new Vector3(0, bottom, 0);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(n * tileW, h);
            sr.sortingOrder = int.Parse(f[5], CI);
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

        EditorSceneManager.SaveScene(scene, scenePath);
        return $"{scenePath}: {log}camera size {size}, y {camY}";
    }
}
