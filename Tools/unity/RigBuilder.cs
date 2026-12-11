// Rig builder for a layered PSB made with Tools/rig (rig_cut.py -> rig_mesh.py -> rig_psb.py).
// Outside Assets/, so Unity never compiles it as project code. Run it in the open Editor:
//   unity command script run --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args '["Assets/.../X.psb", 500]'
//   unity command script run --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args '["Assets/.../X.psb", "path/X.rig.txt"]'
//   unity command script run --file Tools/unity/RigBuilder.cs --entry RigBuilder.Hierarchy --args '["Assets/.../X.psb"]'
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.U2D.Animation;
using UnityEditor.U2D.PSD;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.U2D;

public static class RigBuilder
{
    class BoneDef { public string name, parent; public float hx, hy, tx, ty; }
    class LayerDef { public string name, bone; public int left, top, right, bottom; }
    class MeshDef
    {
        public List<string> bones;
        public List<Vertex2DMetaData> vertices = new List<Vertex2DMetaData>();
        public List<int> indices = new List<int>();
        public List<Vector2Int> edges = new List<Vector2Int>();
    }

    /// <summary>Importer settings: sprites in a mosaic, character rig, pixels per unit, 4096 max,
    /// mipmaps (the drawing is shown much smaller than its source), sprite rects rebuilt from the layers.</summary>
    public static string Configure(string psbPath, float pixelsPerUnit)
    {
        AssetDatabase.ImportAsset(psbPath, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(psbPath) as PSDImporter;
        if (imp == null) return "no PSDImporter at " + psbPath;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Multiple;
        imp.useMosaicMode = true;
        imp.useCharacterMode = true;
        imp.spritePixelsPerUnit = pixelsPerUnit;
        imp.mipmapEnabled = true;
        var so = new SerializedObject(imp);
        so.FindProperty("m_ResliceFromLayer").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();
        var ps = imp.GetImporterPlatformSettings(BuildTarget.NoTarget);
        ps.maxTextureSize = 4096;
        imp.SetImporterPlatformSettings(ps);
        imp.SaveAndReimport();
        var sprites = AssetDatabase.LoadAllAssetsAtPath(psbPath).OfType<Sprite>().Count();
        var tex = AssetDatabase.LoadAllAssetsAtPath(psbPath).OfType<Texture2D>().FirstOrDefault();
        return $"{psbPath}: {sprites} sprites, atlas {(tex ? tex.width + "x" + tex.height : "none")}, PPU {pixelsPerUnit}";
    }

    /// <summary>Bones on the character, each piece bound to its bone (rigid) or chain (soft mesh with weights).</summary>
    public static string Rig(string psbPath, string rigTxt)
    {
        var ci = CultureInfo.InvariantCulture;
        float H = 0;
        var boneDefs = new List<BoneDef>();
        var layers = new Dictionary<string, LayerDef>();
        var meshes = new Dictionary<string, MeshDef>();
        MeshDef cur = null;
        foreach (var line in File.ReadAllLines(rigTxt))
        {
            var f = line.Split(',');
            switch (f[0])
            {
                case "C": H = float.Parse(f[2], ci); break;
                case "B": boneDefs.Add(new BoneDef { name = f[1], parent = f[2], hx = float.Parse(f[3], ci), hy = float.Parse(f[4], ci), tx = float.Parse(f[5], ci), ty = float.Parse(f[6], ci) }); break;
                case "L": layers[f[1]] = new LayerDef { name = f[1], bone = f[2], left = int.Parse(f[3]), top = int.Parse(f[4]), right = int.Parse(f[5]), bottom = int.Parse(f[6]) }; break;
                case "P": cur = new MeshDef { bones = f[2].Split('|').ToList() }; meshes[f[1]] = cur; break;
                case "V":
                    cur.vertices.Add(new Vertex2DMetaData
                    {
                        position = new Vector2(float.Parse(f[1], ci), float.Parse(f[2], ci)),
                        boneWeight = new BoneWeight
                        {
                            boneIndex0 = int.Parse(f[3]), weight0 = float.Parse(f[4], ci),
                            boneIndex1 = int.Parse(f[5]), weight1 = float.Parse(f[6], ci),
                            boneIndex2 = int.Parse(f[7]), weight2 = float.Parse(f[8], ci),
                            boneIndex3 = int.Parse(f[9]), weight3 = float.Parse(f[10], ci),
                        },
                    });
                    break;
                case "T": cur.indices.AddRange(new[] { int.Parse(f[1]), int.Parse(f[2]), int.Parse(f[3]) }); break;
                case "E": cur.edges.Add(new Vector2Int(int.Parse(f[1]), int.Parse(f[2]))); break;
            }
        }

        var imp = (PSDImporter)AssetImporter.GetAtPath(psbPath);
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(imp);
        dp.InitSpriteEditorDataProvider();
        var charDp = dp.GetDataProvider<ICharacterDataProvider>();
        var boneDp = dp.GetDataProvider<ISpriteBoneDataProvider>();
        var meshDp = dp.GetDataProvider<ISpriteMeshDataProvider>();

        var defs = boneDefs.ToDictionary(b => b.name);
        var order = boneDefs.Select(b => b.name).ToList();
        Vector2 Head(BoneDef b) => new Vector2(b.hx, H - b.hy);
        Vector2 Tail(BoneDef b) => new Vector2(b.tx, H - b.ty);
        float Angle(BoneDef b) { var d = Tail(b) - Head(b); return Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg; }

        // Character bones: roots in character pixels (y up), children local to their parent.
        var bones = new SpriteBone[order.Count];
        for (int i = 0; i < order.Count; i++)
        {
            var b = defs[order[i]];
            var sb = new SpriteBone { name = b.name, guid = GUID.Generate().ToString(), length = (Tail(b) - Head(b)).magnitude,
                                      color = Color.HSVToRGB(i / (float)order.Count, 0.7f, 1f) };
            if (string.IsNullOrEmpty(b.parent))
            {
                sb.parentId = -1;
                sb.position = Head(b);
                sb.rotation = Quaternion.Euler(0, 0, Angle(b));
            }
            else
            {
                var p = defs[b.parent];
                sb.parentId = order.IndexOf(b.parent);
                Vector3 local = Quaternion.Inverse(Quaternion.Euler(0, 0, Angle(p))) * (Vector3)(Head(b) - Head(p));
                sb.position = new Vector3(local.x, local.y, 0);
                sb.rotation = Quaternion.Euler(0, 0, Angle(b) - Angle(p));
            }
            bones[i] = sb;
        }
        var cd = charDp.GetCharacterData();
        cd.bones = bones;

        var log = new StringBuilder();
        var rects = dp.GetSpriteRects();
        int soft = 0;
        for (int pi = 0; pi < cd.parts.Length; pi++)
        {
            var part = cd.parts[pi];
            var rect = rects.First(r => r.spriteID.ToString() == part.spriteId);
            if (!meshes.TryGetValue(rect.name, out var mesh)) { log.AppendLine($"{rect.name}: not in {rigTxt}"); continue; }
            var layer = layers[rect.name];
            part.bones = mesh.bones.Select(n => order.IndexOf(n)).ToArray();
            cd.parts[pi] = part;
            var expected = new Vector2Int(layer.left, (int)H - layer.bottom);
            if (expected != part.spritePosition.position)
                log.AppendLine($"{rect.name}: position {part.spritePosition.position} vs expected {expected}");

            // The piece's own bones (parent first): roots in sprite-local pixels, children local.
            var partBones = new List<SpriteBone>();
            foreach (var n in mesh.bones)
            {
                var b = defs[n];
                var cb = bones[order.IndexOf(n)];
                int parentInPart = string.IsNullOrEmpty(b.parent) ? -1 : mesh.bones.IndexOf(b.parent);
                var sb = new SpriteBone { name = cb.name, guid = cb.guid, length = cb.length, color = cb.color, parentId = parentInPart };
                if (parentInPart < 0) { Vector2 l = Head(b) - (Vector2)part.spritePosition.position; sb.position = l; sb.rotation = Quaternion.Euler(0, 0, Angle(b)); }
                else { sb.position = cb.position; sb.rotation = cb.rotation; }
                partBones.Add(sb);
            }
            boneDp.SetBones(rect.spriteID, partBones);
            // Vertices stay inside the sprite's own rect, so a mesh never samples a neighbour in the atlas.
            var verts = mesh.vertices.Select(v => new Vertex2DMetaData
            {
                position = new Vector2(Mathf.Clamp(v.position.x, 0, rect.rect.width), Mathf.Clamp(v.position.y, 0, rect.rect.height)),
                boneWeight = v.boneWeight,
            }).ToArray();
            meshDp.SetVertices(rect.spriteID, verts);
            meshDp.SetIndices(rect.spriteID, mesh.indices.ToArray());
            meshDp.SetEdges(rect.spriteID, mesh.edges.ToArray());
            soft += mesh.bones.Count > 1 ? 1 : 0;
        }
        charDp.SetCharacterData(cd);
        dp.Apply();
        imp.SaveAndReimport();
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(psbPath);
        int skins = prefab ? prefab.GetComponentsInChildren<UnityEngine.U2D.Animation.SpriteSkin>(true).Length : -1;
        log.AppendLine($"bones {bones.Length}, pieces {cd.parts.Length} ({soft} soft), Sprite Skins {skins}");
        return log.ToString();
    }

    /// <summary>Lists the generated prefab: pieces and the bone tree.</summary>
    public static string Hierarchy(string psbPath)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(psbPath);
        if (!prefab) return "no prefab at " + psbPath;
        var sb = new StringBuilder();
        void Walk(Transform t, int depth)
        {
            var comps = string.Join(",", t.GetComponents<Component>().Where(c => !(c is Transform)).Select(c => c.GetType().Name));
            sb.AppendLine($"{new string(' ', depth * 2)}{t.name} pos={t.localPosition} rotZ={t.localEulerAngles.z:F1} [{comps}]");
            foreach (Transform c in t) Walk(c, depth + 1);
        }
        Walk(prefab.transform, 0);
        return sb.ToString();
    }
}
