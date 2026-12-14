// The game's sound effects (FangsHonor.Sunete.BancaSunete, Assets/Resources/Sunete.asset), from Surse/sunete.txt:
// each kind of sound and its variants, for the sounds panel (F3) where the author picks. Imports the sounds for short
// effects (decompressed on load, Vorbis). Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --file Tools/unity/SuneteBuilder.cs --entry SuneteBuilder.Build --args '["Surse/sunete.txt"]'
// Spec lines (# starts a comment):
//   fel=<key>|<name shown>|<where it is heard>
//   sunet=<key of its kind>|<the sound under Assets/>|<where it comes from: pack, author, licence>
using System;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Sunete;
using UnityEditor;
using UnityEngine;

public static class SuneteBuilder
{
    const string k_Asset = "Assets/Resources/Sunete.asset";

    public static string Build(string specPath)
    {
        var log = new StringBuilder();
        var b = AssetDatabase.LoadAssetAtPath<BancaSunete>(k_Asset);
        if (b == null)
        {
            b = ScriptableObject.CreateInstance<BancaSunete>();
            AssetDatabase.CreateAsset(b, k_Asset);
        }
        b.feluri.Clear();
        int n = 0;
        foreach (var raw in File.ReadAllLines(specPath))
        {
            var line = raw.Split('#')[0].Trim();
            if (line.Length == 0) continue;
            var kv = line.Split(new[] { '=' }, 2);
            var f = kv[1].Split('|').Select(x => x.Trim()).ToArray();
            if (kv[0] == "fel")
                b.feluri.Add(new BancaSunete.Fel { cheie = f[0], nume = f[1], descriere = f.Length > 2 ? f[2] : "" });
            else if (kv[0] == "sunet")
            {
                var fel = b.feluri.Find(x => x.cheie == f[0]) ?? throw new Exception("no kind " + f[0] + " before " + line);
                var imp = AssetImporter.GetAtPath(f[1]) as AudioImporter ?? throw new Exception("no sound " + f[1]);
                var s = imp.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;   // short effects: ready at once
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.8f;
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(f[1]);
                fel.variante.Add(new BancaSunete.Varianta { clip = clip, sursa = f.Length > 2 ? f[2] : "" });
                n++;
            }
        }
        EditorUtility.SetDirty(b);
        AssetDatabase.SaveAssets();
        log.Append($"{b.feluri.Count} kinds, {n} sounds => {k_Asset}; ");
        foreach (var fel in b.feluri) log.Append($"{fel.cheie}: {fel.variante.Count}; ");
        return log.ToString();
    }
}
