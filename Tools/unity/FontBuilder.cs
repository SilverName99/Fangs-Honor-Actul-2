// TextMeshPro font assets with a fixed set of characters (a static atlas), so they do not change on disk while the game
// runs (a dynamic font asset adds every new character it meets and saves itself, which shows up as a change in git).
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --file Tools/unity/FontBuilder.cs --entry FontBuilder.Static --args '["Assets/.../X SDF.asset", ""]'
// The second argument adds characters to the default set: printable ASCII, Latin-1, Romanian (ă â î ș ț, with the old
// cedilla forms ş ţ) and the punctuation the game's texts use („ ” – — … · −).
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;

public static class FontBuilder
{
    static string DefaultCharacters()
    {
        var sb = new StringBuilder();
        for (int c = 32; c < 127; c++) sb.Append((char)c);
        for (int c = 160; c < 256; c++) sb.Append((char)c);
        sb.Append("ĂăÂâÎîȘșȚțŞşŢţ„”“‘’–—…·•−°€");
        return sb.ToString();
    }

    /// <summary>
    /// A new static TextMeshPro font asset from a font file (TTF/OTF), with the default characters (and <paramref name="extra"/>):
    /// SDF, sampled at <paramref name="size"/> points on a 2048 atlas, the atlas and material kept inside the asset.
    ///   unity command script run --file Tools/unity/FontBuilder.cs --entry FontBuilder.Create --args '["Assets/Fonts/X/X.ttf", "Assets/Fonts/X/X SDF.asset", 72, ""]'
    /// </summary>
    public static string Create(string fontPath, string fontAssetPath, int size, string extra)
    {
        var src = AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(fontPath) ?? throw new System.Exception("no font " + fontPath);
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath) != null) AssetDatabase.DeleteAsset(fontAssetPath);
        var font = TMP_FontAsset.CreateFontAsset(src, size, size / 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048,
                                                 AtlasPopulationMode.Dynamic, false);
        string name = System.IO.Path.GetFileNameWithoutExtension(fontAssetPath);
        font.name = name;
        AssetDatabase.CreateAsset(font, fontAssetPath);
        string wanted = new string((DefaultCharacters() + (extra ?? "")).Distinct().ToArray());
        font.TryAddCharacters(wanted, out string missing);
        font.atlasTextures[0].name = name + " Atlas";
        AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
        font.material.name = name + " Material";
        AssetDatabase.AddObjectToAsset(font.material, font);
        font.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        return $"{fontAssetPath}: static, {font.characterTable.Count} characters" +
               (string.IsNullOrEmpty(missing) ? "" : $", not in the font: {missing}");
    }

    public static string Static(string fontAssetPath, string extra)
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath) ?? throw new System.Exception("no font asset " + fontAssetPath);
        string wanted = new string((DefaultCharacters() + (extra ?? "")).Distinct().ToArray());
        if (font.atlasPopulationMode != AtlasPopulationMode.Static)
            font.atlasPopulationMode = AtlasPopulationMode.Dynamic;   // characters can only be added while dynamic
        font.TryAddCharacters(wanted, out string missing);
        font.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        return $"{fontAssetPath}: static, {font.characterTable.Count} characters" +
               (string.IsNullOrEmpty(missing) ? "" : $", not in the font: {missing}");
    }
}
