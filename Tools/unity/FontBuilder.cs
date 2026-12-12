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
