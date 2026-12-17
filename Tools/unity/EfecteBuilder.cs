// The fight's moving light (Elian's powers): imports the images of Assets/Art/Efecte/Lumina as sprites (made by
// Tools/img/efecte_lumina.py), makes the material that adds the light to what is behind (shader FangsHonor/Lumina) and
// fills the asset Assets/Resources/EfecteLumina.asset (FangsHonor.Lupta.EfecteLumina), which the fight loads.
// Outside Assets/; run in the open Editor, not in Play mode, before InterfataBuilder (the blinded sign is also a state icon):
//   unity command script run --file Tools/unity/EfecteBuilder.cs --entry EfecteBuilder.Build
using System;
using System.IO;
using FangsHonor.Lupta;
using UnityEditor;
using UnityEngine;

public static class EfecteBuilder
{
    const string k_Folder = "Assets/Art/Efecte/Lumina";
    const string k_Asset = "Assets/Resources/EfecteLumina.asset";

    public static string Build()
    {
        string[] imagini = { "Raza", "Scut", "Fulger", "Flux", "Arsura", "Orbit", "Glaive", "Semn", "Cutit", "Fum" };
        foreach (var n in imagini) Import($"{k_Folder}/{n}.png", n == "Orbit" || n == "Semn" ? 256 : n == "Glaive" || n == "Cutit" ? 512 : n == "Fum" ? 1024 : 2048);

        var matPath = $"{k_Folder}/Lumina.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        var shader = Shader.Find("FangsHonor/Lumina") ?? throw new Exception("no shader FangsHonor/Lumina (recompile?)");
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.shader = shader;
        EditorUtility.SetDirty(mat);

        var ef = AssetDatabase.LoadAssetAtPath<EfecteLumina>(k_Asset);
        if (ef == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(k_Asset));
            ef = ScriptableObject.CreateInstance<EfecteLumina>();
            AssetDatabase.CreateAsset(ef, k_Asset);
        }
        ef.lumina = mat;
        ef.neluminat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        ef.raza = Sprite("Raza");
        ef.scut = Sprite("Scut");
        ef.fulger = Sprite("Fulger");
        ef.flux = Sprite("Flux");
        ef.arsura = Sprite("Arsura");
        ef.orbit = Sprite("Orbit");
        ef.glaive = Sprite("Glaive");
        ef.semn = Sprite("Semn");
        ef.cutit = Sprite("Cutit");
        ef.fum = Sprite("Fum");
        EditorUtility.SetDirty(ef);
        AssetDatabase.SaveAssets();
        return $"{k_Asset}: {imagini.Length} images, material {matPath}";
    }

    static Sprite Sprite(string n) =>
        AssetDatabase.LoadAssetAtPath<Sprite>($"{k_Folder}/{n}.png") ?? throw new Exception($"no sprite {k_Folder}/{n}.png");

    static void Import(string png, int max)
    {
        var imp = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("no image " + png + " (Tools/img/efecte_lumina.py)");
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.mipmapEnabled = true;
        imp.alphaIsTransparency = true;
        imp.maxTextureSize = max;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.filterMode = FilterMode.Trilinear;
        var st = new TextureImporterSettings();
        imp.ReadTextureSettings(st);
        st.spriteMeshType = SpriteMeshType.FullRect;   // light on black: the whole rectangle, no cut-out
        st.spriteAlignment = (int)SpriteAlignment.Center;
        st.spritePixelsPerUnit = 100;
        imp.SetTextureSettings(st);
        imp.SaveAndReimport();
    }
}
