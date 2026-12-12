// Rig builder for a layered PSB made with Tools/rig (rig_cut.py -> rig_mesh.py -> rig_psb.py).
// Outside Assets/, so Unity never compiles it as project code. Run it in the open Editor:
//   unity command script run --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args '["Assets/.../X.psb", 500]'
//   unity command script run --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args '["Assets/.../X.psb", "path/X.rig.txt"]'
//   unity command script run --file Tools/unity/RigBuilder.cs --entry RigBuilder.Hierarchy --args '["Assets/.../X.psb"]'
// Weapons (images from Tools/rig/weapon_prep.py) and the character's prefab variant:
//   ... --entry RigBuilder.Weapon --args '["Assets/.../Sabie.png", "path/Sabie.json", 175]'
//   ... --entry RigBuilder.Variant --args '["Assets/.../X.psb", "Assets/.../X.prefab", "Assets/.../X.controller"]'
//   ... --entry RigBuilder.Combined --args '["Assets/.../Vale.prefab", "Assets/.../Vale.controller", ["Odihna|Assets/.../Vale_Odihna.psb|bazin|Odihna", "Mers|Assets/.../Vale_Mers.psb|bazin|Mers"]]'
//   ... --entry RigBuilder.WeaponSlot --args '["Assets/.../X.prefab", "path/X.rig.txt", "mana", "sabie", 131.6, 340.8, 24.6, 175, ["Sabia de fier|Assets/.../Sabie_Fier.png", "Sabia tatălui|Assets/.../Sabia_Tatalui.png"], "ArmaInMana"]'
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

    static readonly CultureInfo CI = CultureInfo.InvariantCulture;

    /// <summary>A weapon image from Tools/rig/weapon_prep.py: one sprite, pivot at the grip (from its .json),
    /// the character's pixels per unit, mipmaps.</summary>
    public static string Weapon(string pngPath, string jsonPath, float pixelsPerUnit)
    {
        var m = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(jsonPath), "\"pivot\":\\s*\\[\\s*([-0-9.eE]+),\\s*([-0-9.eE]+)");
        if (!m.Success) return "no pivot in " + jsonPath;
        var pivot = new Vector2(float.Parse(m.Groups[1].Value, CI), float.Parse(m.Groups[2].Value, CI));
        AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(pngPath);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = pixelsPerUnit;
        imp.mipmapEnabled = true;
        imp.alphaIsTransparency = true;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        imp.SetTextureSettings(s);
        imp.SaveAndReimport();
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
        return $"{pngPath}: {sp.rect.width}x{sp.rect.height}, pivot {pivot.x:0.000},{pivot.y:0.000}, PPU {pixelsPerUnit}";
    }

    /// <summary>Prefab variant of the character, for the scene: an Animator (with the controller, made empty if
    /// missing) and a Sorting Group, so the character sorts as one against other characters.</summary>
    public static string Variant(string psbPath, string variantPath, string controllerPath)
    {
        var controller = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(controllerPath)
                         ?? UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(variantPath) != null;
        var root = exists ? PrefabUtility.LoadPrefabContents(variantPath)
                          : (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(psbPath));
        try
        {
            var animator = root.GetComponent<Animator>();  // Unity objects: no ?? (a missing component is a fake null)
            if (animator == null) animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            if (!root.GetComponent<UnityEngine.Rendering.SortingGroup>()) root.AddComponent<UnityEngine.Rendering.SortingGroup>();
            PrefabUtility.SaveAsPrefabAsset(root, variantPath);
        }
        finally
        {
            if (exists) PrefabUtility.UnloadPrefabContents(root);
            else Object.DestroyImmediate(root);
        }
        return $"{variantPath}: variant of {Path.GetFileName(psbPath)}, Animator {Path.GetFileName(controllerPath)}, Sorting Group";
    }

    /// <summary>Weapon slot in a character variant: an "Arma" sprite on the hand bone, at the grip (canvas pixels)
    /// and angle (degrees, counter-clockwise) the drawing holds the weapon, drawn in the place of the PSB layer
    /// that had the drawn weapon (that layer is turned off). weapons are "Name|Assets/.../Weapon.png"; the first is
    /// in the hand. If the project has a component named componentType, it is added to the root and its fields are
    /// set: "slot" (the sprite renderer), "arme" (a list of {nume, imagine}) and "aleasa" (0).</summary>
    public static string WeaponSlot(string variantPath, string rigTxt, string handBone, string psbLayer, float gripX, float gripY,
                                    float angleDeg, float pixelsPerUnit, string[] weapons, string componentType)
    {
        var list = weapons.Select(w => w.Split('|')).Select(f => (name: f[0], sprite: AssetDatabase.LoadAssetAtPath<Sprite>(f[1]), path: f[1])).ToList();
        var missing = list.Where(w => w.sprite == null).Select(w => w.path).ToList();
        if (list.Count == 0 || missing.Count > 0) return "no weapons, or no sprite at: " + string.Join(", ", missing);
        Vector2 head = Vector2.zero;
        foreach (var line in File.ReadAllLines(rigTxt))
        {
            var f = line.Split(',');
            if (f[0] == "B" && f[1] == handBone) head = new Vector2(float.Parse(f[3], CI), float.Parse(f[4], CI));
        }
        var root = PrefabUtility.LoadPrefabContents(variantPath);
        try
        {
            var all = root.GetComponentsInChildren<Transform>(true);
            var hand = all.FirstOrDefault(t => !t.GetComponent<Renderer>() && t.name == handBone)
                       ?? all.First(t => !t.GetComponent<Renderer>() && t.name == handBone + "_1");
            var layer = all.First(t => t.name == psbLayer && t.GetComponent<SpriteRenderer>()).GetComponent<SpriteRenderer>();
            var slotTf = hand.Find("Arma");
            if (slotTf == null) slotTf = new GameObject("Arma").transform;
            slotTf.SetParent(hand, false);
            // The prefab is at rest: the bone's head is at its canvas point, so the grip is an offset from it.
            var gripWorld = hand.position + new Vector3((gripX - head.x) / pixelsPerUnit, (head.y - gripY) / pixelsPerUnit, 0);
            slotTf.position = gripWorld;
            slotTf.rotation = Quaternion.Euler(0, 0, angleDeg);
            slotTf.localScale = Vector3.one;
            var sr = slotTf.GetComponent<SpriteRenderer>();
            if (sr == null) sr = slotTf.gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = list[0].sprite;
            sr.sharedMaterial = layer.sharedMaterial;
            sr.sortingLayerID = layer.sortingLayerID;
            sr.sortingOrder = layer.sortingOrder;
            layer.gameObject.SetActive(false);

            string comp = "no component";
            var type = System.AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => { try { return a.GetTypes(); } catch { return new System.Type[0]; } })
                                       .FirstOrDefault(t => t.Name == componentType && typeof(Component).IsAssignableFrom(t));
            if (type != null)
            {
                var c = root.GetComponent(type);
                if (c == null) c = root.AddComponent(type);
                var so = new SerializedObject(c);
                so.FindProperty("slot").objectReferenceValue = sr;
                var arme = so.FindProperty("arme");
                arme.arraySize = list.Count;
                for (int i = 0; i < list.Count; i++)
                {
                    arme.GetArrayElementAtIndex(i).FindPropertyRelative("nume").stringValue = list[i].name;
                    arme.GetArrayElementAtIndex(i).FindPropertyRelative("imagine").objectReferenceValue = list[i].sprite;
                }
                so.FindProperty("aleasa").intValue = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                comp = type.FullName;
            }
            PrefabUtility.SaveAsPrefabAsset(root, variantPath);
            return $"Arma on {hand.name} at {slotTf.localPosition} rot {slotTf.localEulerAngles.z:0.0}, order {sr.sortingOrder} " +
                   $"(layer {psbLayer} off), weapons {string.Join(", ", list.Select(w => w.name))}, {comp}";
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    /// <summary>One character made of several drawings (each its own rig, e.g. walking and fighting): a root with the
    /// Animator and a Sorting Group, one child per drawing ("Name|Assets/.../X.prefab or .psb|pelvis bone[|state[|scale]]"),
    /// each placed with its pelvis over the root and its feet on the root's y = 0. The scale (default 1) sizes a drawing
    /// in this character only, e.g. to give it the same face size as the others. The children's own Animators are
    /// turned off; only the first child is active. With a state after each drawing, the root gets the Desene component
    /// (Assets/Scripts/Personaje/Desene.cs): it shows the drawing of the Animator's state and fades from one drawing
    /// to the next over the transition's duration (see AnimBuilder.States). Without states, the Animator's clips
    /// switch the drawings (see AnimBuilder.ForChild with the list of drawings).
    /// Run again after a drawing's rig changed: an existing prefab is updated in place (children re-placed, missing ones
    /// added), so scenes keep their instances and what was added to them.</summary>
    public static string Combined(string prefabPath, string controllerPath, string[] children)
    {
        var controller = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(controllerPath)
                         ?? UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null;
        var root = exists ? PrefabUtility.LoadPrefabContents(prefabPath) : new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
        var log = new StringBuilder();
        var states = new List<(string state, GameObject child)>();
        try
        {
            var animator = root.GetComponent<Animator>();
            if (animator == null) animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            if (!root.GetComponent<UnityEngine.Rendering.SortingGroup>()) root.AddComponent<UnityEngine.Rendering.SortingGroup>();
            for (int i = 0; i < children.Length; i++)
            {
                var f = children[i].Split('|');
                var found = root.transform.Find(f[0]);
                var child = found != null ? found.gameObject : (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(f[1]));
                child.name = f[0];
                child.transform.SetParent(root.transform, false);
                float scale = f.Length > 4 && f[4].Trim() != "" ? float.Parse(f[4], System.Globalization.CultureInfo.InvariantCulture) : 1f;
                child.transform.localScale = new Vector3(scale, scale, 1f);
                child.SetActive(true);  // to measure it
                foreach (var a in child.GetComponentsInChildren<Animator>(true)) a.enabled = false;
                var all = child.GetComponentsInChildren<Transform>(true).Where(t => !t.GetComponent<Renderer>()).ToArray();
                var pelvis = all.FirstOrDefault(t => t.name == f[2]) ?? all.First(t => t.name == f[2] + "_1");
                var b = child.GetComponentsInChildren<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy)
                             .Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
                var at = child.transform.position;
                child.transform.localPosition = new Vector3(-(pelvis.position.x - at.x), -(b.min.y - at.y), 0);
                child.SetActive(i == 0);
                if (f.Length > 3) states.Add((f[3], child));
                log.Append($"{f[0]}: {b.size.y:0.00} units tall{(scale != 1f ? $" (x{scale})" : "")}{(found != null ? " (re-placed)" : "")}; ");
            }
            if (states.Count > 0)
            {
                var type = System.AppDomain.CurrentDomain.GetAssemblies()
                                 .SelectMany(a => { try { return a.GetTypes(); } catch { return new System.Type[0]; } })
                                 .FirstOrDefault(t => t.Name == "Desene" && typeof(Component).IsAssignableFrom(t))
                           ?? throw new System.Exception("no Desene component (Assets/Scripts/Personaje/Desene.cs)");
                var c = root.GetComponent(type) ?? root.AddComponent(type);
                var so = new SerializedObject(c);
                var list = so.FindProperty("desene");
                list.arraySize = states.Count;
                for (int i = 0; i < states.Count; i++)
                {
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("stare").stringValue = states[i].state;
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("desen").objectReferenceValue = states[i].child;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                log.Append($"Desene: {string.Join(", ", states.Select(x => x.state + " -> " + x.child.name))}; ");
            }
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            if (exists) PrefabUtility.UnloadPrefabContents(root);
            else Object.DestroyImmediate(root);
        }
        return $"{prefabPath}: {log}Animator {Path.GetFileName(controllerPath)}";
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
