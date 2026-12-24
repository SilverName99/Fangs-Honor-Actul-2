// The straw dummy of Roderick's lesson (Surse/Manechin/README.md): a "fighter" with no bones, one still picture, cut from
// Act 1's training place by Tools/img/taie_manechin.py. Imports its pictures as sprites and makes its prefab:
//   Assets/Art/Personaje/Manechin/Manechin.png   on the field
//   Assets/Art/Lovituri/Manechin_Stat.png        the same, standing, in the strike
//   Assets/Art/Lovituri/Manechin_Lovit.png       struck: leaning back
//   Assets/Art/Interfata/Fete/Manechin.png       its face (the card under the mouse, the test panel)
// Outside Assets/; run in the open Editor, not in Play mode, before LovituraBuilder and LuptatoriBuilder:
//   unity command script run --project-path . --file Tools/unity/ManechinBuilder.cs --entry ManechinBuilder.Build
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ManechinBuilder
{
    const string k_Camp = "Assets/Art/Personaje/Manechin/Manechin.png";
    const string k_Stat = "Assets/Art/Lovituri/Manechin_Stat.png";
    const string k_Lovit = "Assets/Art/Lovituri/Manechin_Lovit.png";
    const string k_Fata = "Assets/Art/Interfata/Fete/Manechin.png";
    const string k_Prefab = "Assets/Art/Personaje/Manechin/Manechin.prefab";

    // 669 px tall at 105 px a unit: about 6.4 units, a man's height beside Vale (6.6 units in the fight). PROVISIONAL.
    const float k_PPU = 105f;

    public static string Build()
    {
        var camp = Import(k_Camp, k_PPU, new Vector2(0.5f, 0f), 1024);   // feet on the place
        Import(k_Stat, 100f, new Vector2(0.5f, 0.5f), 2048);
        Import(k_Lovit, 100f, new Vector2(0.5f, 0.5f), 2048);
        Import(k_Fata, 100f, new Vector2(0.5f, 0.5f), 512);

        var root = new GameObject("Manechin");
        try
        {
            var desen = new GameObject("Desen");
            desen.transform.SetParent(root.transform, false);
            var sr = desen.AddComponent<SpriteRenderer>();
            sr.sprite = camp;
            // lit and sorted as the other fighters' drawings: taken from the orc's prefab
            var orc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Personaje/Orc/Orc.prefab");
            var model = orc != null ? orc.GetComponentInChildren<SpriteRenderer>(true) : null;
            if (model != null)
            {
                sr.sharedMaterial = model.sharedMaterial;
                sr.sortingLayerID = model.sortingLayerID;
            }
            root.AddComponent<SortingGroup>();   // AsezareLupta sets its order by the place
            Directory.CreateDirectory(Path.GetDirectoryName(k_Prefab));
            PrefabUtility.SaveAsPrefabAsset(root, k_Prefab);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
        AssetDatabase.SaveAssets();
        return $"{k_Prefab}: {camp.rect.width:0}x{camp.rect.height:0} px at {k_PPU:0} px a unit";
    }

    static Sprite Import(string png, float ppu, Vector2 pivot, int max)
    {
        if (!(AssetImporter.GetAtPath(png) is TextureImporter imp))
        {
            AssetDatabase.ImportAsset(png);
            imp = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("not an image: " + png);
        }
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.maxTextureSize = max;
        imp.mipmapEnabled = true;
        imp.alphaIsTransparency = true;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        s.spritePixelsPerUnit = ppu;
        s.spriteMeshType = SpriteMeshType.FullRect;
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(png) ?? throw new Exception("no sprite " + png);
    }
}
