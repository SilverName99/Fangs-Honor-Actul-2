// The strike images (as in DD) of each fighter: one asset (FangsHonor.Lupta.ImaginiLovitura) with the image of them
// striking and the one of them struck, from a spec such as Surse/lovituri.txt. Imports the images as sprites and finds
// which edges each one is cut off at (opaque pixels along that edge), so the fight keeps those edges off the screen.
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --file Tools/unity/LovituraBuilder.cs --entry LovituraBuilder.Build --args '["Surse/lovituri.txt"]'
// Spec lines (# starts a comment):
//   lovituri=<asset>|<striking png>|<struck png>|<most of the screen's height>|<most of the screen's width>[|<how much of
//            his height an image cut at the bottom shows, for the strike at his place>[|<dodging png or ->|<its height
//            against him on the field>[|<standing png or ->|<its height>[|<fallen png or ->|<its height against him
//            standing>[|1 = the fallen image is provisional]]]]]
// The dodging image shows when a blow misses him; the standing one (his drawing on the field) shows him beside a comrade
// who guards him (Garda); the fallen one lies on the field from his fall to the fight's end (or till he is raised).
// The pngs are already cropped to their opaque box with no margin (Tools/img/crop_alpha.py --margin 0), so a cut edge
// lies on the image's border.
using System;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Lupta;
using UnityEditor;
using UnityEngine;

public static class LovituraBuilder
{
    const float k_Cut = 0.03f;   // an edge with more than this share of opaque pixels is cut off

    public static string Build(string specPath)
    {
        var log = new StringBuilder();
        foreach (var raw in File.ReadAllLines(specPath))
        {
            var line = raw.Split('#')[0].Trim();
            if (!line.StartsWith("lovituri=")) continue;
            var f = line.Substring("lovituri=".Length).Split('|').Select(x => x.Trim()).ToArray();
            if (f.Length < 5) throw new Exception("lovituri needs 5 fields: " + line);
            var fisa = AssetDatabase.LoadAssetAtPath<ImaginiLovitura>(f[0]);
            if (fisa == null)
            {
                fisa = ScriptableObject.CreateInstance<ImaginiLovitura>();
                Directory.CreateDirectory(Path.GetDirectoryName(f[0]));
                AssetDatabase.CreateAsset(fisa, f[0]);
            }
            fisa.lovitura = Image(f[1], log);
            fisa.lovit = Image(f[2], log);
            fisa.inaltimeMaxima = float.Parse(f[3], System.Globalization.CultureInfo.InvariantCulture);
            fisa.latimeMaxima = float.Parse(f[4], System.Globalization.CultureInfo.InvariantCulture);
            if (f.Length > 5) fisa.parte = float.Parse(f[5], System.Globalization.CultureInfo.InvariantCulture);
            fisa.ferit = f.Length > 6 && f[6] != "-" ? Image(f[6], log) : new ImaginiLovitura.Imagine();
            if (f.Length > 7 && f[6] != "-") fisa.ferit.parte = float.Parse(f[7], System.Globalization.CultureInfo.InvariantCulture);
            fisa.stat = f.Length > 8 && f[8] != "-" ? Image(f[8], log) : new ImaginiLovitura.Imagine();
            if (f.Length > 9 && f[8] != "-") fisa.stat.parte = float.Parse(f[9], System.Globalization.CultureInfo.InvariantCulture);
            // fallen: lying on the field till the fight ends; its height against him standing; a provisional one is marked
            fisa.cazut = f.Length > 10 && f[10] != "-" ? Image(f[10], log) : new ImaginiLovitura.Imagine();
            if (f.Length > 11 && f[10] != "-") fisa.cazut.parte = float.Parse(f[11], System.Globalization.CultureInfo.InvariantCulture);
            fisa.cazutProvizoriu = f.Length > 12 && f[12] == "1";
            EditorUtility.SetDirty(fisa);
            log.Append($"=> {f[0]}; ");
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static ImaginiLovitura.Imagine Image(string png, StringBuilder log)
    {
        var imp = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 100f;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = true;                  // shown at about half its size or less: mipmaps keep it smooth
        imp.filterMode = FilterMode.Trilinear;
        imp.maxTextureSize = 2048;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.Center;
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();

        // the cut edges, from the png itself (the imported texture is not readable)
        var t = new Texture2D(2, 2);
        t.LoadImage(File.ReadAllBytes(png));
        var px = t.GetPixels32();
        int w = t.width, h = t.height;
        float Share(Func<int, int> index, int n) => Enumerable.Range(0, n).Count(i => px[index(i)].a > 128) / (float)n;
        var im = new ImaginiLovitura.Imagine
        {
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(png),
            taiatJos = Share(i => i, w) > k_Cut,                       // GetPixels32 starts at the bottom row
            taiatSus = Share(i => (h - 1) * w + i, w) > k_Cut,
            taiatStanga = Share(i => i * w, h) > k_Cut,
            taiatDreapta = Share(i => i * w + w - 1, h) > k_Cut,
        };
        UnityEngine.Object.DestroyImmediate(t);
        var cut = new[] { (im.taiatJos, "bottom"), (im.taiatSus, "top"), (im.taiatStanga, "left"), (im.taiatDreapta, "right") }
            .Where(c => c.Item1).Select(c => c.Item2).ToArray();
        log.Append($"{Path.GetFileName(png)} {w}x{h}, cut at {(cut.Length > 0 ? string.Join("+", cut) : "no edge")}; ");
        return im;
    }
}
