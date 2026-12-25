// The icon of the game built for Windows, from the four ideas in Surse/Meniu/iconita (their sheet: idei.jpg). The program's
// file, its window and the taskbar take it at the next build; nothing in the game itself changes.
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --project-path . --file Tools/unity/IconitaJocului.cs --entry IconitaJocului.Pune --args '["B"]'
//       puts the pictures of that idea (A, B, C or D) in Assets/Art/Meniu/Iconita and gives them to the Windows game, each
//       size its own picture. Another letter later writes over the same files, so only the pictures change. What it makes
//       goes into git: ProjectSettings/ProjectSettings.asset and the .meta files (the pictures stay on the PC, as all do).
//   ... --entry IconitaJocului.Stare
//       which idea the game has now, and what is wrong with it, if anything.
//   ... --entry IconitaJocului.Inapoi
//       back to Unity's own icon: the slots are emptied and the copies in Assets/ go away (those in Surse/ stay).
// The pictures are drawn by Surse/Meniu/iconita/deseneaza.py.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public static class IconitaJocului
{
    const string k_Surse = "Surse/Meniu/iconita", k_Parinte = "Assets/Art/Meniu", k_Locul = k_Parinte + "/Iconita";
    static readonly string[] k_Idei = { "A", "B", "C", "D" };

    // (the only kind the Windows build asks for; in 6000.7: 1024, 512, 256, 128, 64, 48, 32, 16)
    const IconKind k_Fel = IconKind.Application;
    static int[] Marimi => PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, k_Fel);

    static string Sursa(string litera, int px) => px == 1024 ? $"{k_Surse}/{litera}_1024.png" : $"{k_Surse}/marimi/{litera}_{px}.png";
    static string Copia(int px) => $"{k_Locul}/iconita_{px}.png";

    // ---------------------------------------------------------------- the commands

    public static string Pune(string litera)
    {
        litera = (litera ?? "").Trim().ToUpperInvariant();
        var rau = Editorul();
        if (!k_Idei.Contains(litera)) rau.Add($"there is no idea {litera}: say {string.Join(", ", k_Idei)}");
        var marimi = Marimi;
        if (marimi.Length == 0) rau.Add("Unity names no icon size for Windows");
        if (rau.Count == 0) rau.AddRange(marimi.Select(px => Sursa(litera, px)).Where(f => !File.Exists(f)).Select(f => $"{f} is missing (python Surse/Meniu/iconita/deseneaza.py)"));
        if (rau.Count > 0) return "NOT DONE:\n  - " + string.Join("\n  - ", rau);

        Folder(k_Parinte);
        Folder(k_Locul);
        foreach (int px in marimi)
        {
            File.Copy(Sursa(litera, px), Copia(px), true);
            Importa(Copia(px), px);
        }
        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, marimi.Select(px => AssetDatabase.LoadAssetAtPath<Texture2D>(Copia(px))).ToArray(), k_Fel);
        AssetDatabase.SaveAssets();
        return Stare();
    }

    public static string Stare()
    {
        var marimi = Marimi;
        var puse = PlayerSettings.GetIcons(NamedBuildTarget.Standalone, k_Fel);
        if (puse.All(t => t == null)) return "the icon is Unity's own";
        var rau = new List<string>();
        var idei = new HashSet<string>();
        for (int i = 0; i < marimi.Length; i++)
        {
            int px = marimi[i];
            var t = i < puse.Length ? puse[i] : null;
            if (t == null) { rau.Add($"{px}: no picture"); continue; }
            string cale = AssetDatabase.GetAssetPath(t), idee = Ideea(cale, px);
            idei.Add(idee ?? "?");
            if (idee == null) rau.Add($"{px}: {cale} is none of the ideas");
            if (t.width != px || t.height != px) rau.Add($"{px}: {cale} came in at {t.width} x {t.height}");
            if (GraphicsFormatUtility.IsCompressedFormat(t.format)) rau.Add($"{px}: {cale} is compressed ({t.format})");
        }
        if (idei.Count > 1) rau.Add($"the sizes are not of one idea: {string.Join(", ", idei)}");
        string ce = $"the icon is {string.Join(" and ", idei)}; its own picture at {string.Join(", ", marimi)}";
        return rau.Count == 0 ? "READY: " + ce : $"{ce}\nNOT RIGHT:\n  - {string.Join("\n  - ", rau)}";
    }

    public static string Inapoi()
    {
        var rau = Editorul();
        if (rau.Count > 0) return "NOT DONE:\n  - " + string.Join("\n  - ", rau);
        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, new Texture2D[0], k_Fel);
        string ramas = "";
        if (AssetDatabase.IsValidFolder(k_Locul))
        {
            // only copies are thrown away: pictures in Assets/ are in no git
            var altele = Directory.GetFiles(k_Locul).Where(f => !f.EndsWith(".meta")).Select(f => f.Replace('\\', '/'))
                                  .Where(f => !int.TryParse(Path.GetFileNameWithoutExtension(f).Replace("iconita_", ""), out int px) || Ideea(f, px) == null).ToList();
            if (altele.Count > 0) ramas = $"\nleft where they are, for they are not copies of anything in {k_Surse}: {string.Join(", ", altele)}";
            else
            {
                AssetDatabase.DeleteAsset(k_Locul);
                if (Directory.Exists(k_Parinte) && !Directory.EnumerateFileSystemEntries(k_Parinte).Any()) AssetDatabase.DeleteAsset(k_Parinte);
            }
        }
        AssetDatabase.SaveAssets();
        return Stare() + ramas;
    }

    // ---------------------------------------------------------------- the pieces

    static List<string> Editorul()
    {
        var rau = new List<string>();
        if (EditorApplication.isPlayingOrWillChangePlaymode) rau.Add("the Editor is in Play");
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) rau.Add("the Editor is still compiling or importing");
        if (BuildPipeline.isBuildingPlayer) rau.Add("a build is going on");
        return rau;
    }

    static void Folder(string cale)
    {
        if (!AssetDatabase.IsValidFolder(cale)) AssetDatabase.CreateFolder(Path.GetDirectoryName(cale).Replace('\\', '/'), Path.GetFileName(cale));
    }

    /// <summary>The idea this file is a copy of, byte for byte; null for none.</summary>
    static string Ideea(string cale, int px)
    {
        if (!File.Exists(cale)) return null;
        var octeti = File.ReadAllBytes(cale);
        return k_Idei.FirstOrDefault(l => File.Exists(Sursa(l, px)) && File.ReadAllBytes(Sursa(l, px)).SequenceEqual(octeti));
    }

    /// <summary>
    /// A plain picture, exactly as drawn: not a sprite (the project's default), not compressed, at its own size (48 is no
    /// power of two: left alone, Unity would make it 64 and the drawing's pixels would be lost), no mipmaps: every size the
    /// program holds has its own picture, or is made from the next larger one.
    /// </summary>
    static void Importa(string cale, int px)
    {
        AssetDatabase.ImportAsset(cale, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(cale);
        imp.textureType = TextureImporterType.Default;
        imp.textureShape = TextureImporterShape.Texture2D;
        imp.spriteImportMode = SpriteImportMode.None;
        imp.sRGBTexture = true;
        imp.alphaSource = TextureImporterAlphaSource.FromInput;
        imp.alphaIsTransparency = true;
        imp.npotScale = TextureImporterNPOTScale.None;
        imp.mipmapEnabled = false;
        imp.isReadable = true;        // (the build takes the pixels from here; the pictures themselves never reach the game)
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.filterMode = FilterMode.Bilinear;
        imp.maxTextureSize = Mathf.Max(32, Mathf.NextPowerOfTwo(px));
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.ClearPlatformTextureSettings("Standalone");
        imp.SaveAndReimport();
    }
}
