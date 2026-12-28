// The import settings of the waters crossed on the road seen up close (Assets/Resources/Treceri; Surse/Drum/README.md). Outside
// Assets/; run in the open Editor:
//   unity command script run --file Tools/unity/ApaBuilder.cs --entry ApaBuilder.Build
// The pictures: sprites, whole rectangles (the shader counts on it), 58.305 pixels a unit (straturi.py). *_curs (where the water
// flows) and apa_zgomot (its glints) are numbers, not colours: linear, uncompressed.
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ApaBuilder
{
    const string k_Folder = "Assets/Resources/Treceri";
    const float k_Ppu = 58.305f;

    public static string Build()
    {
        AssetDatabase.Refresh();
        var log = new StringBuilder();
        foreach (var f in Directory.GetFiles(k_Folder, "*.png"))
        {
            string cale = f.Replace('\\', '/'), nume = Path.GetFileNameWithoutExtension(f);
            var t = (TextureImporter)AssetImporter.GetAtPath(cale);
            bool date = nume.EndsWith("_curs") || nume == "apa_zgomot";
            t.textureType = date ? TextureImporterType.Default : TextureImporterType.Sprite;
            t.sRGBTexture = !date;
            t.mipmapEnabled = false;
            t.filterMode = FilterMode.Bilinear;
            t.wrapMode = nume == "apa_zgomot" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            t.npotScale = TextureImporterNPOTScale.None;
            t.maxTextureSize = 4096;
            t.textureCompression = date ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
            t.alphaIsTransparency = !date;
            if (!date)
            {
                t.spriteImportMode = SpriteImportMode.Single;
                t.spritePixelsPerUnit = k_Ppu;
                var s = new TextureImporterSettings();
                t.ReadTextureSettings(s);
                s.spriteMeshType = SpriteMeshType.FullRect;
                s.spriteAlignment = (int)SpriteAlignment.Center;
                s.spriteGenerateFallbackPhysicsOutline = false;
                t.SetTextureSettings(s);
            }
            t.SaveAndReimport();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(cale);
            log.Append($"{nume} {tex.width}x{tex.height} {tex.format}; ");
        }
        return log.ToString();
    }
}
