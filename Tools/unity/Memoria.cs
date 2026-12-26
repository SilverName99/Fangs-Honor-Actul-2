// What the game holds in memory, scene by scene, and the import settings that no builder gives.
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --project-path . --file Tools/unity/Memoria.cs --entry Memoria.Masoara
//       every scene the project lists: how much its pictures take on the video card and its sounds in memory, as they are
//       imported now (all that the scene leads to, the fighters' list with it: the book and the fights read it by name);
//       then what is in Resources and comes only when it is asked for, and the largest pictures kept whole although they are
//       meant to be compressed, with the reason. Changes nothing. A minute or two.
//   ... --entry Memoria.Pune
//       the long sounds (the places' ambience, the music): read from the disk while they are heard instead of being unpacked
//       whole when their scene opens (a minute of stereo: 10 MB; read so: 0.2). Goes into git: the sounds' .meta files.
// The pictures' settings are the builders' (SatBuilder, FundalBuilder, InterfataBuilder, LovituraBuilder, LuptatoriBuilder).
// The rule they keep: Unity compresses a picture with smaller copies of it (mipmaps) only if its sides are powers of two,
// one without them if its sides divide by four; any other stays whole, four bytes for each of its points.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public static class Memoria
{
    /// <summary>A sound longer than this, in seconds, is read from the disk while it is heard.</summary>
    const float k_Lung = 10f;

    const string k_Luptatori = "Assets/Resources/ListaLuptatori.asset";

    class Fisier
    {
        public long marime;        // the pictures of it, on the video card
        public long sunet;         // the sound of it, in memory
        public string intreg;      // why a picture of it is not compressed (null: it is, or is not meant to be)
        public string cum;
    }

    static readonly Dictionary<string, Fisier> s_Fisiere = new Dictionary<string, Fisier>();
    static int s_Citite;

    public static string Masoara()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return "NOT DONE: not in Play";
        s_Fisiere.Clear();
        var sb = new StringBuilder();
        var toate = new HashSet<string>();
        foreach (var s in EditorBuildSettings.scenes.Where(x => x.enabled && File.Exists(x.path)))
        {
            // the start menu shows none of them
            var de = s.path.EndsWith("/Meniu.unity") ? new[] { s.path } : new[] { s.path, k_Luptatori };
            var cai = AssetDatabase.GetDependencies(de, true).Where(EMedia).ToList();
            toate.UnionWith(cai);
            sb.Append($"  · {Path.GetFileNameWithoutExtension(s.path)}: {Mb(cai.Sum(c => Al(c).marime))} of pictures, {Mb(cai.Sum(c => Al(c).sunet))} of sounds\n");
        }

        // by their folder in Resources, without what the scenes hold anyway
        var cerute = new SortedDictionary<string, HashSet<string>>();
        foreach (var f in Directory.GetFiles("Assets/Resources", "*", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).Where(f => !f.EndsWith(".meta")))
        {
            var p = f.Split('/');
            string folder = p.Length <= 3 ? "(root)" : p[2] == "LaCerere" && p.Length > 4 ? "LaCerere/" + p[3] : p[2];
            if (!cerute.TryGetValue(folder, out var l)) cerute[folder] = l = new HashSet<string>();
            foreach (var c in AssetDatabase.GetDependencies(f, true)) if (EMedia(c) && !toate.Contains(c)) l.Add(c);
        }
        sb.Append("  read only when asked for: ").Append(string.Join(", ", cerute.Where(k => k.Value.Count > 0)
            .Select(k => $"{k.Key} {Mb(k.Value.Sum(c => Al(c).marime))}"))).Append('\n');

        var intregi = s_Fisiere.Where(k => k.Value.intreg != null).OrderByDescending(k => k.Value.marime).ToList();
        sb.Append($"  whole, though meant to be compressed: {intregi.Count} pictures, {Mb(intregi.Sum(k => k.Value.marime))}\n");
        foreach (var k in intregi.Take(25)) sb.Append($"    {Mb(k.Value.marime)}  {k.Key} ({k.Value.cum}: {k.Value.intreg})\n");
        var lungi = s_Fisiere.Where(k => k.Value.sunet > 4 << 20).ToList();
        sb.Append(lungi.Count == 0 ? "  no long sound is unpacked whole\n" : $"  long sounds unpacked whole: {lungi.Count} (Pune)\n");
        EditorUtility.UnloadUnusedAssetsImmediate();
        return sb.ToString();
    }

    public static string Pune()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "NOT DONE: not in Play, nor while it compiles";
        var sb = new StringBuilder();
        int n = 0;
        foreach (var cale in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(c => c))
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(cale);
            if (clip == null || clip.length < k_Lung || !(AssetImporter.GetAtPath(cale) is AudioImporter imp)) continue;
            var s = imp.defaultSampleSettings;
            if (s.loadType == AudioClipLoadType.Streaming) continue;
            s.loadType = AudioClipLoadType.Streaming;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = 0.7f;
            imp.defaultSampleSettings = s;
            // not in the background: the places' sounds begin somewhere in their middle (AmbiantaSat), and one still loading
            // could not be told where
            imp.loadInBackground = false;
            imp.SaveAndReimport();
            sb.Append($"  · {Path.GetFileName(cale)}: {clip.length:0} s, {Mb((long)clip.samples * clip.channels * 2)} before\n");
            n++;
        }
        return sb.Append($"{n} long sounds are read from the disk now\nGATA").ToString();
    }

    static bool EMedia(string c)
    {
        string e = Path.GetExtension(c).ToLowerInvariant();
        return e == ".png" || e == ".jpg" || e == ".psb" || e == ".psd" || e == ".mp3" || e == ".wav" || e == ".ogg" || e == ".ttf" || e == ".otf" || e == ".asset";
    }

    static Fisier Al(string cale)
    {
        if (s_Fisiere.TryGetValue(cale, out var f)) return f;
        s_Fisiere[cale] = f = new Fisier();
        var t = AssetDatabase.GetMainAssetTypeAtPath(cale);
        if (t == typeof(AudioClip))
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(cale);
            f.sunet = clip.loadType == AudioClipLoadType.DecompressOnLoad ? (long)clip.samples * clip.channels * 2
                    : clip.loadType == AudioClipLoadType.Streaming ? 200 << 10 : new FileInfo(cale).Length;
            return f;
        }
        // a font's and a drawing in layers' own pictures are inside them
        bool una = typeof(Texture2D).IsAssignableFrom(t);
        foreach (var x in una ? new Object[] { AssetDatabase.LoadAssetAtPath<Texture2D>(cale) } : AssetDatabase.LoadAllAssetsAtPath(cale).Where(x => x is Texture2D).ToArray())
        {
            var tex = x as Texture2D;
            if (tex == null) continue;
            f.marime += (long)GraphicsFormatUtility.ComputeMipChainSize(tex.width, tex.height, tex.graphicsFormat, tex.mipmapCount);
            f.cum = $"{tex.width} × {tex.height}{(tex.mipmapCount > 1 ? ", mipmaps" : "")}";
            if (una && AssetImporter.GetAtPath(cale) is TextureImporter imp && imp.textureCompression != TextureImporterCompression.Uncompressed
                && !GraphicsFormatUtility.IsCompressedFormat(tex.graphicsFormat))
                f.intreg = tex.mipmapCount > 1 ? "its sides are not powers of two" : tex.width % 4 != 0 || tex.height % 4 != 0 ? "a side does not divide by four" : "?";
        }
        if (++s_Citite % 150 == 0) EditorUtility.UnloadUnusedAssetsImmediate();
        return f;
    }

    static string Mb(long b) => $"{b / 1048576f:0.0} MB";
}
