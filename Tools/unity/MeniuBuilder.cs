// The start menu's scene (Assets/Scenes/Meniu.unity) and the build's list of scenes: Meniu first, Baum second, then
// the roads and the fights as they were; SampleScene (Unity's empty template) is taken out. It also imports the menu's
// pieces in Assets/Resources/Actul1 (brought by Tools/img/interfata_actul1.py) as whole sprites, and the two icons of
// the screen's buttons that had been cut into pieces ("Meniu" showed one bar of three, "Ecran complet" one arrow of four).
// Outside Assets/; run in the open Editor, not in Play mode, with the open scene saved:
//   unity command script run --project-path . --file Tools/unity/MeniuBuilder.cs --entry MeniuBuilder.Build
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FangsHonor.Interfata;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class MeniuBuilder
{
    const string Scena = "Assets/Scenes/Meniu.unity", Inceput = "Assets/Scenes/Baum.unity", Piese = "Assets/Resources/Actul1/";

    static readonly string[] k_Intregi =
    {
        "ui_icon_meniu", "ui_icon_ecran",
        "ui_meniu_masa", "ui_meniu_principal_panou", "ui_prolog_coperta", "ui_meniu_titlu_joc", "ui_meniu_titlu_act",
        "ui_meniu_panou", "ui_icon_continua", "ui_icon_optiuni", "ui_icon_iesire", "ui_icon_meniul_principal",
    };

    // the book of "Joc nou" (Tools/img/cartea_cronicii.py); a bookmark is stretched from its middle: the pixels kept at the left, bottom, right, top
    const string Cronica = "Assets/Resources/Cartea/";
    static readonly (string piesa, Vector4 margine)[] Cartea =
    {
        ("pagina_stanga", default), ("pagina_dreapta", default), ("harta_stanga", default), ("harta_dreapta", default),
        ("semn_capitol", new Vector4(20, 22, 40, 20)), ("semn_parte", new Vector4(12, 22, 32, 20)),
    };

    // whose faces "Încarcă joc" may show: all that can be in the group
    static readonly string[] Fete = { "Vale", "Elian", "Finn", "Roderick", "Bram", "Kaia" };

    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new Exception("stop Play first");
        var log = new StringBuilder();
        foreach (var p in k_Intregi) Importa(Piese + p + ".png");
        foreach (var (p, margine) in Cartea) Importa(Cronica + p + ".png", margine);
        log.Append($"{k_Intregi.Length + Cartea.Length} pieces imported whole; ");

        var inainte = SceneManager.GetActiveScene();
        if (inainte.path == Scena) throw new Exception("open another scene first (Baum)");
        var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(s);
        try
        {
            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.gameObject.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 0;   // everything here is the interface's
            cam.transform.position = new Vector3(0f, 0f, -10f);
            new GameObject("EventSystem", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var m = new GameObject("Meniul").AddComponent<MeniuPornire>();
            m.tema = Cere<TemaInterfata>("Assets/Art/Interfata/Tema.asset");
            m.muzica = Cere<AudioClip>("Assets/Audio/Baum/muzica/meniu.mp3");
            m.pagina = Cere<AudioClip>("Assets/Audio/Baum/efecte/pagina.mp3");
            m.fete = Fete.Select(f => Cere<Sprite>($"Assets/Art/Interfata/Fete/{f}.png")).ToArray();
            EditorSceneManager.SaveScene(s, Scena);
        }
        finally
        {
            if (inainte.IsValid()) SceneManager.SetActiveScene(inainte);
            EditorSceneManager.CloseScene(s, true);
        }

        var lista = EditorBuildSettings.scenes.Where(x => x.path != Scena && x.path != Inceput && x.path != "Assets/Scenes/SampleScene.unity").ToList();
        lista.InsertRange(0, new[] { new EditorBuildSettingsScene(Scena, true), new EditorBuildSettingsScene(Inceput, true) });
        EditorBuildSettings.scenes = lista.ToArray();
        AssetDatabase.SaveAssets();
        log.Append("build: " + string.Join(", ", lista.Select(x => System.IO.Path.GetFileNameWithoutExtension(x.path))));
        return log.ToString();
    }

    static T Cere<T>(string cale) where T : UnityEngine.Object =>
        AssetDatabase.LoadAssetAtPath<T>(cale) ?? throw new Exception("missing " + cale);

    static void Importa(string png, Vector4 margine = default)
    {
        if (AssetImporter.GetAtPath(png) == null) AssetDatabase.ImportAsset(png);
        var ti = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("no image " + png + " (Tools/img/interfata_actul1.py)");
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spriteBorder = margine;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.maxTextureSize = 2048;
        ti.textureCompression = TextureImporterCompression.CompressedHQ;
        ti.SaveAndReimport();
    }
}
