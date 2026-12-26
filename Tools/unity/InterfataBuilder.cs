// The interface's images and its theme (FangsHonor.Interfata.TemaInterfata), from a spec such as Surse/interfata.txt.
// Sets how each folder of images is imported (sprites, size, mipmaps, 9-slice borders), then fills the theme asset:
// every other "key=value" line sets the theme's field of that name (an image path for a sprite, numbers for the rest).
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --file Tools/unity/InterfataBuilder.cs --entry InterfataBuilder.Build --args '["Surse/interfata.txt"]'
// Spec lines (# starts a comment):
//   import=<folder>|<max size>                       every png in the folder (and below) as a UI sprite
//   border=<png>|<left>,<bottom>,<right>,<top>       9-slice border, in pixels of the png
//   tema=<asset>                                     the theme asset to fill (made if missing)
//   <field>=<png path> | <number> | <x>,<y>          a field of the theme
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Interfata;
using UnityEditor;
using UnityEngine;

public static class InterfataBuilder
{
    public static string Build(string specPath)
    {
        var log = new StringBuilder();
        var lines = File.ReadAllLines(specPath).Select(l => l.Split('#')[0].Trim()).Where(l => l.Contains('=')).ToList();
        var borders = new Dictionary<string, Vector4>();
        foreach (var l in lines.Where(l => l.StartsWith("border=")))
        {
            var f = l.Substring(7).Split('|');
            var n = f[1].Split(',').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            borders[f[0].Trim()] = new Vector4(n[0], n[1], n[2], n[3]);
        }
        int count = 0;
        foreach (var l in lines.Where(l => l.StartsWith("import=")))
        {
            var f = l.Substring(7).Split('|');
            string folder = f[0].Trim();
            int max = int.Parse(f[1]);
            foreach (var png in Directory.GetFiles(folder, "*.png", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
            {
                Import(png, max, borders.TryGetValue(png, out var b) ? b : Vector4.zero);
                count++;
            }
        }
        log.Append($"{count} images imported; ");
        // the mouse cursor's pictures: imported as cursors (readable, uncompressed, no mipmaps), for Cursor.SetCursor
        foreach (var l in lines.Where(l => l.StartsWith("cursor=")))
        {
            string png = l.Substring(7).Trim();
            if (AssetImporter.GetAtPath(png) == null) AssetDatabase.ImportAsset(png);
            var ci = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("no image " + png);
            ci.textureType = TextureImporterType.Cursor;
            ci.isReadable = true;
            ci.mipmapEnabled = false;
            ci.alphaIsTransparency = true;
            ci.textureCompression = TextureImporterCompression.Uncompressed;
            ci.SaveAndReimport();
            log.Append($"cursor {png}; ");
        }

        var temaLine = lines.FirstOrDefault(l => l.StartsWith("tema="));
        if (temaLine != null)
        {
            string path = temaLine.Substring(5).Trim();
            var tema = AssetDatabase.LoadAssetAtPath<TemaInterfata>(path);
            if (tema == null)
            {
                tema = ScriptableObject.CreateInstance<TemaInterfata>();
                AssetDatabase.CreateAsset(tema, path);
            }
            var so = new SerializedObject(tema);
            int set = 0;
            foreach (var l in lines)
            {
                int eq = l.IndexOf('=');
                string key = l.Substring(0, eq).Trim(), val = l.Substring(eq + 1).Trim();
                if (key == "import" || key == "border" || key == "tema" || key == "cursor") continue;
                var p = so.FindProperty(key) ?? throw new Exception("the theme has no field " + key);
                switch (p.propertyType)
                {
                    case SerializedPropertyType.ObjectReference:
                        var obj = p.type.Contains("Sprite") ? (UnityEngine.Object)AssetDatabase.LoadAssetAtPath<Sprite>(val)
                                                            : AssetDatabase.LoadMainAssetAtPath(val);
                        p.objectReferenceValue = obj ?? throw new Exception($"{key}: nothing at {val}");
                        break;
                    case SerializedPropertyType.Float:
                        p.floatValue = float.Parse(val, CultureInfo.InvariantCulture);
                        break;
                    case SerializedPropertyType.Vector2:
                        var v = val.Split(',').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                        p.vector2Value = new Vector2(v[0], v[1]);
                        break;
                    default:
                        throw new Exception($"{key}: unsupported field type {p.propertyType}");
                }
                set++;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(tema);
            AssetDatabase.SaveAssets();
            log.Append($"theme {path}: {set} fields; ");
        }
        return log.ToString();
    }

    static void Import(string png, int max, Vector4 border)
    {
        if (AssetImporter.GetAtPath(png) == null) AssetDatabase.ImportAsset(png);   // a new image the Editor has not seen yet
        var imp = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 100f;
        imp.alphaIsTransparency = true;
        // most pieces are drawn much smaller than their source; one as large as the screen (the camp's pictures) is not, and
        // without its smaller copies Unity can compress it (with them, only one whose sides are powers of two)
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        imp.mipmapEnabled = w < 1900 || h < 1000;
        imp.filterMode = FilterMode.Trilinear;
        imp.maxTextureSize = max;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.spriteBorder = border;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;  // needed by sliced and tiled UI images
        s.spriteAlignment = (int)SpriteAlignment.Center;
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();
    }
}
