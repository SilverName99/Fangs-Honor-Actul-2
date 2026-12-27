using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// How Unity reads the calendar's pictures (Assets/Resources/Calendar, put there by Tools/img/calendar.py) and those of what
/// Vale does (Assets/Resources/Fapte: Tools/img/fapte.py): plain textures,
/// each in its own size, without smaller copies, compressed well; the game reads one only when it shows it
/// (Interfata/CalendarulJocului.cs, Sat/ImagineaFaptei.cs). To be run after new pictures:
///     unity command script run --project-path . --file Tools/unity/CalendarBuilder.cs --entry CalendarBuilder.Build
/// </summary>
public static class CalendarBuilder
{
    static readonly string[] k_Foldere = { "Assets/Resources/Calendar", "Assets/Resources/Fapte" };

    static string[] Toate() => k_Foldere.SelectMany(d => Directory.GetFiles(d, "*.*", SearchOption.AllDirectories)).Where(f => f.EndsWith(".png") || f.EndsWith(".jpg")).ToArray();

    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new Exception("stop Play first");
        AssetDatabase.Refresh();
        int schimbate = 0, toate = 0;
        foreach (var f in Toate())
        {
            toate++;
            var ti = (TextureImporter)AssetImporter.GetAtPath(f.Replace('\\', '/'));
            bool alfa = f.EndsWith(".png");
            if (ti.textureType == TextureImporterType.Default && ti.npotScale == TextureImporterNPOTScale.None && !ti.mipmapEnabled && ti.maxTextureSize == 4096
                && ti.textureCompression == TextureImporterCompression.CompressedHQ && ti.alphaIsTransparency == alfa && ti.wrapMode == TextureWrapMode.Clamp) continue;
            ti.textureType = TextureImporterType.Default;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.mipmapEnabled = false;
            ti.maxTextureSize = 4096;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.alphaIsTransparency = alfa;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
            schimbate++;
        }
        long octeti = Toate().Select(f => AssetDatabase.LoadAssetAtPath<Texture2D>(f.Replace('\\', '/'))).Sum(t => UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t));
        Resources.UnloadUnusedAssets();
        return $"{schimbate} of {toate} pictures set, {octeti / 1048576f:0.0} MB if all were read";
    }
}
