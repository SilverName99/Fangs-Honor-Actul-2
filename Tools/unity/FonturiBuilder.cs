// The handwriting fonts of Act 1's book (Caveat, Dancing Script; OFL, from Google Fonts) as TextMeshPro fonts the
// game loads by name (Resources/Fonturi): dynamic, so every letter (ș, ț, ă, î, â) is added when it is first written.
// Georgia, the font of Act 1's other text, is not here: it is Microsoft's and may not be shared, so the game takes it
// from the system while it runs (Interfata/FonturiActul1.cs).
//
//     unity command script run --project-path . --file Tools/unity/FonturiBuilder.cs --entry FonturiBuilder.Build
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public static class FonturiBuilder
{
    static readonly (string ttf, string nume)[] k_Fonturi =
    {
        ("Assets/Fonts/Caveat/Caveat.ttf", "Caveat SDF"),
        ("Assets/Fonts/DancingScript/DancingScript.ttf", "DancingScript SDF"),
    };

    public static string Build()
    {
        const string dosar = "Assets/Resources/Fonturi";
        Directory.CreateDirectory(dosar);
        var log = new System.Text.StringBuilder();
        foreach (var (ttf, nume) in k_Fonturi)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttf);
            if (font == null) return "no font " + ttf;
            string cale = $"{dosar}/{nume}.asset";
            AssetDatabase.DeleteAsset(cale);
            var fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = nume;
            AssetDatabase.CreateAsset(fa, cale);
            fa.atlasTextures[0].name = nume + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            fa.material.name = nume + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            // the letters of Romanian, at once
            fa.TryAddCharacters("aăâbcdefghiîjklmnopqrsștțuvwxyzAĂÂBCDEFGHIÎJKLMNOPQRSȘTȚUVWXYZ0123456789.,;:!?„”\"'()-–—…/·▸✓✗ ");
            EditorUtility.SetDirty(fa);
            log.Append(nume).Append("; ");
        }
        AssetDatabase.SaveAssets();
        return "made " + log;
    }
}
