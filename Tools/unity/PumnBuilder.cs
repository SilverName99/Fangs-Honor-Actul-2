// Puts on a character's prefab which hand holds a torch in each drawing, with the fist closed on the handle
// (FangsHonor.Lumina.TortaInMana). Outside Assets/, run in the open Editor:
//   unity command script run --file Tools/unity/PumnBuilder.cs --entry PumnBuilder.Build --args '["Surse/Vale/vale_torta.txt"]'
//
// Spec: one "key=value" per line, "#" starts a comment.
//   prefab=Assets/.../Vale.prefab
//   hand=<drawing>|<hand bone>|<fist json>|<fist png>   once per drawing, e.g. Mers|mana_fata|Surse/Vale/vale_mers_pumn.json|Assets/.../Vale_Mers_Pumn.png
// The json and png come from Tools/img/pumn_torta.py extrage: the fist on the drawing's canvas (left, top), the hand bone
// (head = the wrist, tail), the grip point and the torch's angle there. The png is imported as a sprite as large as the
// drawing (its PPU), pivoted on the wrist; the grip becomes a point in the bone's coordinates.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class PumnBuilder
{
    static readonly CultureInfo CI = CultureInfo.InvariantCulture;

    [Serializable]
    class Fist
    {
        public int left, top;
        public int[] size;
        public float[] head, tail, grip;
        public float angle;
    }

    public static string Build(string specPath)
    {
        var lines = File.ReadAllLines(specPath).Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("#")).ToList();
        string prefabPath = lines.First(l => l.StartsWith("prefab=")).Substring(7).Trim();
        var hands = lines.Where(l => l.StartsWith("hand=")).Select(l => l.Substring(5).Split('|').Select(x => x.Trim()).ToArray()).ToList();
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        var log = new List<string>();
        try
        {
            root.transform.position = Vector3.zero;
            var tim = root.GetComponent<FangsHonor.Lumina.TortaInMana>() ?? root.AddComponent<FangsHonor.Lumina.TortaInMana>();
            tim.prinderi.Clear();
            foreach (var h in hands)
            {
                var drawing = root.transform.Find(h[0]) ?? throw new Exception($"no drawing {h[0]} in {prefabPath}");
                var bone = drawing.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == h[1])
                           ?? throw new Exception($"no bone {h[1]} in {h[0]}");
                var sr = drawing.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.sprite != null)
                         ?? throw new Exception($"no sprite in {h[0]}");
                float ppu = sr.sprite.pixelsPerUnit;
                var f = JsonUtility.FromJson<Fist>(File.ReadAllText(h[2]));

                // the fist: a sprite as large as the drawing, pivoted on the wrist (the hand bone's head)
                if (!(AssetImporter.GetAtPath(h[3]) is TextureImporter imp))
                {
                    AssetDatabase.ImportAsset(h[3]);
                    imp = AssetImporter.GetAtPath(h[3]) as TextureImporter ?? throw new Exception("not an image: " + h[3]);
                }
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                var s = new TextureImporterSettings();
                imp.ReadTextureSettings(s);
                s.spriteAlignment = (int)SpriteAlignment.Custom;
                s.spritePivot = new Vector2((f.head[0] - f.left) / f.size[0], 1f - (f.head[1] - f.top) / f.size[1]);
                s.spritePixelsPerUnit = ppu;
                s.mipmapEnabled = false;
                s.alphaIsTransparency = true;
                s.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(s);
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(h[3]) ?? throw new Exception("no sprite " + h[3]);

                // the grip, from canvas pixels to the bone's coordinates (y up; the drawing's scale)
                float k = drawing.lossyScale.x / ppu;
                var world = bone.position + new Vector3((f.grip[0] - f.head[0]) * k, -(f.grip[1] - f.head[1]) * k, 0f);
                var local = bone.InverseTransformPoint(world);
                tim.prinderi.Add(new FangsHonor.Lumina.TortaInMana.Prindere
                {
                    desen = h[0], os = h[1], apucare = new Vector2(local.x, local.y), pumn = sprite, unghi = f.angle
                });
                log.Add($"{h[0]}: {h[1]}, fist {f.size[0]}x{f.size[1]} px at PPU {ppu:0}, grip ({local.x:0.###}, {local.y:0.###}), angle {f.angle:0}");
            }
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        return $"{prefabPath}: " + string.Join("; ", log);
    }
}
