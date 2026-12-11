// Animation builder for characters rigged with Tools/unity/RigBuilder.cs. Outside Assets/, run in the open Editor:
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["path/idle.txt"]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Walk --args '["path/walk.txt"]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Controller --args '["Assets/.../X.controller", "Assets/.../X_Idle.anim", "Assets/.../X_Mers.anim", "Viteza"]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Render --args '["Assets/.../X.psb", "Assets/.../X_Mers.anim", 16, "_teste/frames", 800, 900]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.CapturePlay --args '["_teste/play", 9.5, 0.1, 960, 540]'
//
// Spec files: one "key=value" per line, "#" starts a comment, list keys repeat. Angles in degrees, "+" = forward
// for limbs (towards where the character faces). Pixels are canvas pixels (y down), as in the .rig.txt.
//
// idle.txt                                   walk.txt
//   psb=Assets/.../X.psb                       psb=Assets/.../X.psb
//   clip=Assets/.../X_Idle.anim                rig=path/X.rig.txt         (canvas size and bone heads)
//   seconds=2.4                                clip=Assets/.../X_Mers.anim
//   keys=24                                    ppu=500
//   facing=right                               facing=right               (or left)
//   wobble=<bone>,<degrees>,<phase 0..1>       seconds=2                  (one step per second)
//   breathe=<bone>,<along>,<across>[,<phase>]  keys=48
//   (fighting stance, feet planted:)
//   ppu=175
//   root=<pelvis bone>   bob=<pixels down>,<phase>   (the body sinks and rises)
//   sway=<pixels forward>,<phase>                    (and shifts its weight forward as it sinks, same 0 -> 1 -> 0
//                                                     shape as bob: with phase as bob's, a nearly straight back leg
//                                                     keeps its length and does not have to bend much)
//   plant=<thigh>,<shin>,<foot>   once per leg: the foot stays where it is, the knee bends to follow the body
//                                              root=<pelvis bone>         (rises and falls with the feet)
//                                              leg=<thigh>,<shin>,<foot>,<x:y x:y ...>   sole points; twice: near, far
//                                              arm=<upper arm>,<forearm>,<hand>          twice: same side as each leg
//                                              torso=<bone>   head=<bone>
//                                              follow=<bone>,<leg 1|2>,<scale>,<lag seconds>   (flaps, coat tails)
//                                              thigh=14  knee_lift=34  knee_contact=5  knee_bend=2  foot=0.7
//                                              arm_swing=11  elbow=7,5  hand=3  lean=-2.5,0.8  head_nod=1.5,-0.8
// Each foot keeps its own ground line (in three-quarter view the far foot stands higher in the picture); the root
// bone moves so the lowest sole stays on its line, and the walking speed comes from the planted foot.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class AnimBuilder
{
    static readonly CultureInfo CI = CultureInfo.InvariantCulture;

    class Spec
    {
        readonly Dictionary<string, List<string>> values = new Dictionary<string, List<string>>();
        public Spec(string path)
        {
            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Split('#')[0].Trim();
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                var key = line.Substring(0, eq).Trim();
                if (!values.TryGetValue(key, out var list)) values[key] = list = new List<string>();
                list.Add(line.Substring(eq + 1).Trim());
            }
        }
        public List<string> All(string key) => values.TryGetValue(key, out var l) ? l : new List<string>();
        public string S(string key, string def = null) => values.TryGetValue(key, out var l) ? l[0] : def ?? throw new Exception("missing " + key);
        public float F(string key, float def) => values.TryGetValue(key, out var l) ? float.Parse(l[0], CI) : def;
        public float[] Fs(string key, params float[] def) => values.TryGetValue(key, out var l) ? l[0].Split(',').Select(v => float.Parse(v, CI)).ToArray() : def;
    }

    // Bones are the renderer-less transforms; the PSD importer adds "_1" when a layer has the same name.
    static Func<string, Transform> BoneFinder(GameObject root)
    {
        var bones = root.GetComponentsInChildren<Transform>(true).Where(t => !t.GetComponent<Renderer>()).ToArray();
        return n => bones.FirstOrDefault(t => t.name == n) ?? bones.FirstOrDefault(t => t.name == n + "_1") ?? throw new Exception("no bone " + n);
    }

    static void Smooth(AnimationCurve c)
    {
        for (int i = 0; i < c.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(c, i, AnimationUtility.TangentMode.ClampedAuto);
            AnimationUtility.SetKeyRightTangentMode(c, i, AnimationUtility.TangentMode.ClampedAuto);
        }
    }

    // A rotation curve on z, with x and y kept explicit so Unity does not treat it as a quaternion curve.
    static void SetRotation(AnimationClip clip, string path, Transform t, AnimationCurve z, float seconds)
    {
        Smooth(z);
        clip.SetCurve(path, typeof(Transform), "localEulerAnglesRaw.z", z);
        clip.SetCurve(path, typeof(Transform), "localEulerAnglesRaw.x", AnimationCurve.Constant(0, seconds, t.localEulerAngles.x));
        clip.SetCurve(path, typeof(Transform), "localEulerAnglesRaw.y", AnimationCurve.Constant(0, seconds, t.localEulerAngles.y));
    }

    static void SaveLooping(AnimationClip clip, string path)
    {
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        clip.name = Path.GetFileNameWithoutExtension(path);  // CopySerialized copies the name too
        var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (existing != null) { EditorUtility.CopySerialized(clip, existing); EditorUtility.SetDirty(existing); }
        else AssetDatabase.CreateAsset(clip, path);  // keeps the asset's GUID, so Animators keep pointing at it
        AssetDatabase.SaveAssets();
    }

    /// <summary>Standing loop: small sine wobbles on chosen bones and a breathing stretch. With root/bob/plant, a
    /// fighting stance: the body sinks and rises while the feet stay planted (two-bone IK on each leg).</summary>
    public static string Idle(string specPath)
    {
        var spec = new Spec(specPath);
        var inst = (GameObject)UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(spec.S("psb")));
        try
        {
            inst.transform.position = Vector3.zero;
            var find = BoneFinder(inst);
            string PathOf(Transform t) => AnimationUtility.CalculateTransformPath(t, inst.transform);
            float T = spec.F("seconds", 2.4f), sign = spec.S("facing", "right") == "left" ? -1 : 1, ppu = spec.F("ppu", 100f);
            int keys = (int)spec.F("keys", 24);
            float Wave(float phi, float phase) => Mathf.Sin(2 * Mathf.PI * (phi - phase));
            float Breath(float phi, float phase) => 0.5f - 0.5f * Mathf.Cos(2 * Mathf.PI * (phi - phase));  // 0 -> 1 -> 0

            var wobbles = spec.All("wobble").Select(w => w.Split(','))
                              .Select(f => (t: find(f[0].Trim()), amp: sign * float.Parse(f[1], CI), phase: float.Parse(f[2], CI))).ToList();
            var breathes = spec.All("breathe").Select(b => b.Split(','))
                               .Select(f => (t: find(f[0].Trim()), along: float.Parse(f[1], CI), across: float.Parse(f[2], CI),
                                             phase: f.Length > 3 ? float.Parse(f[3], CI) : 0f)).ToList();
            var root = spec.S("root", "") == "" ? null : find(spec.S("root"));
            float[] bob = spec.Fs("bob", 0, 0), sway = spec.Fs("sway", 0, 0);
            var legs = spec.All("plant").Select(l => l.Split(',').Select(n => find(n.Trim())).ToArray()).ToList();

            // Rest state.
            var rotated = wobbles.Select(w => w.t).Concat(legs.SelectMany(l => l)).Distinct().ToList();
            var baseRot = rotated.ToDictionary(t => t, t => t.localEulerAngles);
            var baseScale = breathes.ToDictionary(b => b.t, b => b.t.localScale);
            Vector3 basePos = root ? root.localPosition : Vector3.zero;
            var rest = legs.Select(l =>
            {
                Vector2 hip = l[0].position, knee = l[1].position, ankle = l[2].position;
                return (ankle, footZ: l[2].eulerAngles.z, bend: Mathf.Sign(Vector2.SignedAngle(ankle - hip, knee - hip)),
                        l1: (knee - hip).magnitude, l2: (ankle - knee).magnitude);
            }).ToList();

            var rotCurves = rotated.ToDictionary(t => t, t => new AnimationCurve());
            var scaleCurves = breathes.ToDictionary(b => b.t, b => (x: new AnimationCurve(), y: new AnimationCurve()));
            var posX = new AnimationCurve();
            var posY = new AnimationCurve();
            float maxReach = 0;
            for (int k = 0; k <= keys; k++)
            {
                float phi = (float)k / keys, time = phi * T;
                foreach (var t in rotated) t.localEulerAngles = baseRot[t];
                foreach (var w in wobbles) w.t.localEulerAngles = baseRot[w.t] + new Vector3(0, 0, w.amp * Wave(phi, w.phase));
                foreach (var b in breathes)
                {
                    float s = Breath(phi, b.phase);
                    b.t.localScale = Vector3.Scale(baseScale[b.t], new Vector3(1f + b.along * s, 1f + b.across * s, 1f));  // x runs along the bone
                    scaleCurves[b.t].x.AddKey(time, b.t.localScale.x);
                    scaleCurves[b.t].y.AddKey(time, b.t.localScale.y);
                }
                if (root)
                {
                    root.localPosition = basePos + new Vector3(sign * sway[0] / ppu * Breath(phi, sway[1]), -bob[0] / ppu * Breath(phi, bob[1]), 0);
                    posX.AddKey(time, root.localPosition.x);
                    posY.AddKey(time, root.localPosition.y);
                }
                for (int i = 0; i < legs.Count; i++)
                {
                    Transform thigh = legs[i][0], shin = legs[i][1], foot = legs[i][2];
                    var r = rest[i];
                    Vector2 hip = thigh.position, target = r.ankle;
                    float d = Mathf.Clamp((target - hip).magnitude, Mathf.Abs(r.l1 - r.l2) + 1e-4f, r.l1 + r.l2 - 1e-4f);
                    maxReach = Mathf.Max(maxReach, (target - hip).magnitude / (r.l1 + r.l2));
                    float a = Mathf.Acos(Mathf.Clamp((r.l1 * r.l1 + d * d - r.l2 * r.l2) / (2 * r.l1 * d), -1f, 1f)) * Mathf.Rad2Deg;
                    Vector2 knee = hip + (Vector2)(Quaternion.Euler(0, 0, r.bend * a) * (target - hip).normalized) * r.l1;
                    thigh.RotateAround(thigh.position, Vector3.forward, Vector2.SignedAngle((Vector2)shin.position - hip, knee - hip));
                    shin.RotateAround(shin.position, Vector3.forward,
                                      Vector2.SignedAngle((Vector2)(foot.position - shin.position), target - (Vector2)shin.position));
                    foot.RotateAround(foot.position, Vector3.forward, Mathf.DeltaAngle(foot.eulerAngles.z, r.footZ));
                }
                foreach (var t in rotated)
                    rotCurves[t].AddKey(time, baseRot[t].z + Mathf.DeltaAngle(baseRot[t].z, t.localEulerAngles.z));
            }

            var clip = new AnimationClip { frameRate = 30 };
            foreach (var t in rotated) SetRotation(clip, PathOf(t), t, rotCurves[t], T);
            foreach (var b in breathes)
            {
                Smooth(scaleCurves[b.t].x);
                Smooth(scaleCurves[b.t].y);
                clip.SetCurve(PathOf(b.t), typeof(Transform), "m_LocalScale.x", scaleCurves[b.t].x);
                clip.SetCurve(PathOf(b.t), typeof(Transform), "m_LocalScale.y", scaleCurves[b.t].y);
                clip.SetCurve(PathOf(b.t), typeof(Transform), "m_LocalScale.z", AnimationCurve.Constant(0, T, baseScale[b.t].z));
            }
            if (root)
            {
                Smooth(posX);
                Smooth(posY);
                clip.SetCurve(PathOf(root), typeof(Transform), "m_LocalPosition.x", posX);
                clip.SetCurve(PathOf(root), typeof(Transform), "m_LocalPosition.y", posY);
                clip.SetCurve(PathOf(root), typeof(Transform), "m_LocalPosition.z", AnimationCurve.Constant(0, T, basePos.z));
            }
            SaveLooping(clip, spec.S("clip"));
            var legInfo = legs.Count > 0 ? $"; {legs.Count} planted legs, longest reach {maxReach * 100:0}% of the leg" : "";
            return $"idle clip {spec.S("clip")}: {T}s, {wobbles.Count} wobbling bones, {breathes.Count} breathing{legInfo}";
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(inst);
        }
    }

    static float Bump(float u, float c, float w)
    {
        float d = Mathf.Abs(u - c);
        d = Mathf.Min(d, 1f - d);
        return Mathf.Exp(-(d / w) * (d / w));
    }

    /// <summary>Walk loop in place, with the body bob and the walking speed worked out from the feet.</summary>
    public static string Walk(string specPath)
    {
        var spec = new Spec(specPath);
        float T = spec.F("seconds", 2f), ppu = spec.F("ppu", 500f), sign = spec.S("facing", "right") == "left" ? -1 : 1;
        int keys = (int)spec.F("keys", 48);
        float aThigh = spec.F("thigh", 14), aLift = spec.F("knee_lift", 34), aContact = spec.F("knee_contact", 5),
              aBend = spec.F("knee_bend", 2), aFoot = spec.F("foot", 0.7f), aArm = spec.F("arm_swing", 11), aHand = spec.F("hand", 3);
        float[] elbow = spec.Fs("elbow", 7, 5), lean = spec.Fs("lean", -2.5f, 0.8f), nod = spec.Fs("head_nod", 1.5f, -0.8f);
        float Thigh(float u) => aThigh * Mathf.Cos(2 * Mathf.PI * u);
        float Knee(float u) => -(aBend + aLift * Bump(u, 0.68f, 0.13f) + aContact * Bump(u, 0.08f, 0.07f));
        float Foot(float u) => -aFoot * (Thigh(u) + Knee(u));

        // Canvas and bone heads from the .rig.txt.
        float H = 0;
        var heads = new Dictionary<string, Vector2>();
        foreach (var line in File.ReadAllLines(spec.S("rig")))
        {
            var f = line.Split(',');
            if (f[0] == "C") H = float.Parse(f[2], CI);
            if (f[0] == "B") heads[f[1]] = new Vector2(float.Parse(f[3], CI), float.Parse(f[4], CI));
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(spec.S("psb"));
        var inst = (GameObject)UnityEngine.Object.Instantiate(prefab);
        try
        {
            inst.transform.position = Vector3.zero;
            var find = BoneFinder(inst);
            string PathOf(Transform t) => AnimationUtility.CalculateTransformPath(t, inst.transform);
            string rootName = spec.S("root");
            var pelvis = find(rootName);
            Vector3 anchor = pelvis.position - new Vector3(heads[rootName].x / ppu, (H - heads[rootName].y) / ppu, 0);
            Vector3 World(float x, float y) => anchor + new Vector3(x / ppu, (H - y) / ppu, 0);

            var legs = spec.All("leg").Select(l => l.Split(',')).ToList();
            var arms = spec.All("arm").Select(l => l.Split(',')).ToList();
            if (legs.Count != 2) throw new Exception("walk needs two leg= lines");
            // Sole points of each foot, kept in the foot bone's rest space.
            var soles = new List<(Transform foot, Vector3 local, int leg)>();
            for (int i = 0; i < 2; i++)
            {
                var foot = find(legs[i][2].Trim());
                foreach (var p in legs[i][3].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    var xy = p.Split(':');
                    soles.Add((foot, foot.InverseTransformPoint(World(float.Parse(xy[0], CI), float.Parse(xy[1], CI))), i));
                }
            }
            var groundOf = new float[2];
            for (int i = 0; i < 2; i++) groundOf[i] = soles.Where(s => s.leg == i).Min(s => s.foot.TransformPoint(s.local).y);
            float Lowest(out int leg, out float x)
            {
                float best = float.MaxValue; leg = 0; x = 0;
                foreach (var s in soles)
                {
                    var p = s.foot.TransformPoint(s.local);
                    if (p.y - groundOf[s.leg] < best) { best = p.y - groundOf[s.leg]; leg = s.leg; x = p.x; }
                }
                return best;
            }

            // Bone -> angle offset for a cycle phase phi (leg 1 lands in front at phi = 0, leg 2 half a cycle later).
            var parts = new List<(string bone, Func<float, float> angle)>();
            for (int i = 0; i < 2; i++)
            {
                float shift = i * 0.5f;
                parts.Add((legs[i][0].Trim(), phi => Thigh((phi + shift) % 1f)));
                parts.Add((legs[i][1].Trim(), phi => Knee((phi + shift) % 1f)));
                parts.Add((legs[i][2].Trim(), phi => Foot((phi + shift) % 1f)));
                if (i < arms.Count)  // each arm swings against the leg on its own side
                {
                    parts.Add((arms[i][0].Trim(), phi => -aArm * Mathf.Cos(2 * Mathf.PI * ((phi + shift) % 1f))));
                    parts.Add((arms[i][1].Trim(), phi => elbow[0] - elbow[1] * Mathf.Cos(2 * Mathf.PI * ((phi + shift) % 1f))));
                    parts.Add((arms[i][2].Trim(), phi => aHand * Mathf.Sin(2 * Mathf.PI * ((phi + shift) % 1f))));
                }
            }
            var torso = spec.S("torso", "");
            if (torso != "") parts.Add((torso, phi => lean[0] + lean[1] * Mathf.Cos(4 * Mathf.PI * phi)));
            var head = spec.S("head", "");
            if (head != "") parts.Add((head, phi => nod[0] + nod[1] * Mathf.Cos(4 * Mathf.PI * phi)));
            foreach (var fl in spec.All("follow"))
            {
                var f = fl.Split(',');
                float shift = (int.Parse(f[1]) - 1) * 0.5f, scale = float.Parse(f[2], CI), lag = float.Parse(f[3], CI) / T;
                parts.Add((f[0].Trim(), phi => scale * Thigh((phi + shift - lag + 2f) % 1f)));
            }

            var bones = parts.Select(p => find(p.bone)).ToArray();
            var baseRot = bones.Select(b => b.localEulerAngles).ToArray();
            Vector3 basePos = pelvis.localPosition;
            float ground = Lowest(out _, out _);
            var curves = bones.Select(_ => new AnimationCurve()).ToArray();
            var bob = new AnimationCurve();
            var contacts = new List<(float t, int leg, float x)>();
            for (int k = 0; k <= keys; k++)
            {
                float phi = (float)k / keys, time = phi * T;
                pelvis.localPosition = basePos;
                for (int i = 0; i < bones.Length; i++)
                {
                    float z = baseRot[i].z + sign * parts[i].angle(phi);
                    bones[i].localEulerAngles = new Vector3(baseRot[i].x, baseRot[i].y, z);
                    curves[i].AddKey(time, z);
                }
                float low = Lowest(out int leg, out float fx);
                float dy = ground - low;  // the lowest sole stays on its ground line
                bob.AddKey(time, basePos.y + dy);
                contacts.Add((time, leg, fx));
            }

            var clip = new AnimationClip { frameRate = 30 };
            for (int i = 0; i < bones.Length; i++) SetRotation(clip, PathOf(bones[i]), bones[i], curves[i], T);
            string pp = PathOf(pelvis);
            Smooth(bob);
            clip.SetCurve(pp, typeof(Transform), "m_LocalPosition.x", AnimationCurve.Constant(0, T, basePos.x));
            clip.SetCurve(pp, typeof(Transform), "m_LocalPosition.y", bob);
            clip.SetCurve(pp, typeof(Transform), "m_LocalPosition.z", AnimationCurve.Constant(0, T, basePos.z));
            SaveLooping(clip, spec.S("clip"));

            // Speed: how fast the planted sole moves back while it is the lowest one, so it does not slide.
            var speeds = new List<float>();
            for (int i = 1; i < contacts.Count; i++)
                if (contacts[i].leg == contacts[i - 1].leg)
                    speeds.Add(-sign * (contacts[i].x - contacts[i - 1].x) / (contacts[i].t - contacts[i - 1].t));
            float speed = speeds.Count > 0 ? speeds.OrderBy(s => s).ElementAt(speeds.Count / 2) : 0;
            var speedOut = spec.S("speed_out", "");
            if (speedOut != "") File.WriteAllText(speedOut, speed.ToString("0.000", CI));
            float bobMin = bob.keys.Min(k => k.value) - basePos.y, bobMax = bob.keys.Max(k => k.value) - basePos.y;
            float height = inst.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; }).size.y;
            return $"walk clip {spec.S("clip")}: {T}s, {bones.Length + 1} bones; body bob {bobMin * ppu:0}..{bobMax * ppu:0} px " +
                   $"({(bobMax - bobMin) / height * 100:0.0}% of the height); walking speed {speed:0.00} units/s";
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(inst);
        }
    }

    /// <summary>Animator with "Stat" (default) and "Mers", switched by a float parameter (walking speed).
    /// With an empty walk clip path, only "Stat".</summary>
    public static string Controller(string controllerPath, string idleClipPath, string walkClipPath, string parameter)
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath)
                         ?? AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var sm = controller.layers[0].stateMachine;
        foreach (var s in sm.states.ToArray()) sm.RemoveState(s.state);
        var stat = sm.AddState("Stat");
        stat.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(idleClipPath);
        sm.defaultState = stat;
        if (string.IsNullOrEmpty(walkClipPath))
        {
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return $"{controllerPath}: Stat ({stat.motion?.name ?? "no clip"})";
        }
        if (!controller.parameters.Any(p => p.name == parameter))
            controller.AddParameter(parameter, AnimatorControllerParameterType.Float);
        var mers = sm.AddState("Mers");
        mers.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(walkClipPath);
        var toWalk = stat.AddTransition(mers);
        toWalk.hasExitTime = false; toWalk.duration = 0.2f;
        toWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, parameter);
        var toIdle = mers.AddTransition(stat);
        toIdle.hasExitTime = false; toIdle.duration = 0.25f;
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, parameter);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return $"{controllerPath}: Stat ({stat.motion?.name ?? "no clip"}) <-> Mers ({mers.motion?.name ?? "no clip"}) on {parameter}";
    }

    static (object manager, System.Reflection.MethodInfo update) Deformer()
    {
        // Sprite Skin deforms meshes in the player loop; in edit mode it has to be asked after each sample.
        var t = typeof(UnityEngine.U2D.Animation.SpriteSkin).Assembly.GetType("UnityEngine.U2D.Animation.DeformationManager");
        var fl = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        return (t.GetProperty("instance", fl | System.Reflection.BindingFlags.Static).GetValue(null),
                t.GetMethod("Update", fl | System.Reflection.BindingFlags.Instance, null, Type.EmptyTypes, null));
    }

    /// <summary>Edit mode: frames of a clip on a character (prefab or PSB), in a throwaway scene, to PNGs.
    /// The open scene must be saved first; it is opened again at the end.</summary>
    public static async Task<string> Render(string prefabPath, string clipPath, int frames, string outDir, int width, int height)
    {
        var previous = SceneManager.GetActiveScene();
        if (previous.isDirty) return "save the open scene first";
        string previousPath = previous.path;
        Directory.CreateDirectory(outDir);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        try
        {
            var camGo = new GameObject("Camera");
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<UniversalAdditionalCameraData>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(1f, 0f, 1f);  // magenta, so holes show
            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            var character = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
            var b = character.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
            float aspect = width / (float)height;
            cam.orthographicSize = Mathf.Max(b.extents.y, b.extents.x / aspect) * 1.2f;
            cam.transform.position = new Vector3(b.center.x, b.center.y, -10);
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            var (dm, upd) = Deformer();
            AnimationMode.StartAnimationMode();
            try
            {
                for (int i = 0; i < frames; i++)
                {
                    AnimationMode.BeginSampling();
                    AnimationMode.SampleAnimationClip(character, clip, clip.length * i / frames);
                    AnimationMode.EndSampling();
                    upd.Invoke(dm, null);
                    await Task.Yield();
                    cam.targetTexture = rt;
                    cam.Render();
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                    tex.Apply();
                    File.WriteAllBytes(Path.Combine(outDir, $"cadru_{i:00}.png"), tex.EncodeToPNG());
                    cam.targetTexture = null;
                    RenderTexture.active = null;
                }
            }
            finally { AnimationMode.StopAnimationMode(); }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);
            if (!string.IsNullOrEmpty(previousPath)) EditorSceneManager.OpenScene(previousPath, OpenSceneMode.Single);
            else EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        }
        return $"{frames} frames of {Path.GetFileName(clipPath)} in {outDir}";
    }

    /// <summary>Play mode: frames from the main camera every interval seconds, to PNGs.</summary>
    public static async Task<string> CapturePlay(string outDir, float seconds, float interval, int width, int height)
    {
        if (!Application.isPlaying) return "not in Play mode";
        Directory.CreateDirectory(outDir);
        var cam = Camera.main;
        var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        float t0 = Time.time;
        int frame = 0;
        while (Time.time - t0 < seconds)
        {
            await Task.Delay((int)(interval * 1000));
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = null;
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(outDir, $"cadru_{frame++:000}.png"), tex.EncodeToPNG());
        }
        UnityEngine.Object.Destroy(rt);
        UnityEngine.Object.Destroy(tex);
        return $"{frame} frames in {outDir}";
    }
}
