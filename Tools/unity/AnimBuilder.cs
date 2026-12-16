// Animation builder for characters rigged with Tools/unity/RigBuilder.cs. Outside Assets/, run in the open Editor:
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["path/idle.txt"]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Walk --args '["path/walk.txt"]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Controller --args '["Assets/.../X.controller", "Assets/.../X_Idle.anim", "Assets/.../X_Mers.anim", "Viteza"]'
//   unity command script run --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["path/states.txt"]'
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
//   wobble=<bone>,<degrees>,<phase>,one        (only one way and back: 0 -> degrees -> 0, e.g. a tail that must
//                                               not swing away from the leg it touches)
//   wobble2=<bone>,<degrees>,<phase>           twice per loop, added to wobble= on the same bone (a hanging
//                                               cord or sleeve that does not swing like a clock's pendulum)
//   breathe=<bone>,<along>,<across>[,<phase>]  keys=48
//   (fighting stance, feet planted:)
//   ppu=175
//   root=<pelvis bone>   bob=<pixels down>,<phase>   (the body sinks and rises)
//   sway=<pixels forward>,<phase>                    (and shifts its weight forward as it sinks, same 0 -> 1 -> 0
//                                                     shape as bob: with phase as bob's, a nearly straight back leg
//                                                     keeps its length and does not have to bend much)
//   plant=<thigh>,<shin>,<foot>[,back|forward]   once per leg: the foot stays where it is, the knee bends to follow
//                                 the body, towards the side it is drawn bent to; back/forward choose the side (a
//                                 nearly straight leg may be drawn just past straight)
//   reach=<upper arm>,<forearm>,<hand>,<pixels forward>,<pixels down>,<phase>   the wrist goes that far and back
//                                 (a sine, so as far the other way too) from where the body carries it, the elbow
//                                 bends to follow, and the hand keeps its angle: a hand that moves up and down
//                                 instead of turning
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

            var wobbles = spec.All("wobble").Select(w => (w, n: 1)).Concat(spec.All("wobble2").Select(w => (w, n: 2)))
                              .Select(x => (f: x.w.Split(','), x.n))
                              .Select(x => (t: find(x.f[0].Trim()), amp: sign * float.Parse(x.f[1], CI), phase: float.Parse(x.f[2], CI),
                                            one: x.f.Length > 3 && x.f[3].Trim() == "one", times: x.n)).ToList();
            var breathes = spec.All("breathe").Select(b => b.Split(','))
                               .Select(f => (t: find(f[0].Trim()), along: float.Parse(f[1], CI), across: float.Parse(f[2], CI),
                                             phase: f.Length > 3 ? float.Parse(f[3], CI) : 0f)).ToList();
            var root = spec.S("root", "") == "" ? null : find(spec.S("root"));
            float[] bob = spec.Fs("bob", 0, 0), sway = spec.Fs("sway", 0, 0);
            var plantLines = spec.All("plant").Select(l => l.Split(',').Select(x => x.Trim()).ToArray()).ToList();
            var legs = plantLines.Select(f => f.Take(3).Select(n => find(n)).ToArray()).ToList();
            var bendSide = plantLines.Select(f => f.Length > 3 ? f[3] : "").ToList();   // "", "back" or "forward"
            var arms = spec.All("reach").Select(l => l.Split(',').Select(x => x.Trim()).ToArray())
                           .Select(f => (bones: f.Take(3).Select(n => find(n)).ToArray(), dx: float.Parse(f[3], CI),
                                         dy: float.Parse(f[4], CI), phase: f.Length > 5 ? float.Parse(f[5], CI) : 0f)).ToList();

            // Rest state.
            var rotated = wobbles.Select(w => w.t).Concat(legs.SelectMany(l => l)).Concat(arms.SelectMany(a => a.bones)).Distinct().ToList();
            var baseRot = rotated.ToDictionary(t => t, t => t.localEulerAngles);
            var baseScale = breathes.ToDictionary(b => b.t, b => b.t.localScale);
            Vector3 basePos = root ? root.localPosition : Vector3.zero;
            var rest = legs.Select((l, i) =>
            {
                Vector2 hip = l[0].position, knee = l[1].position, ankle = l[2].position;
                // + turns the hip-to-ankle line counter-clockwise: for a leg hanging down, the knee goes to +x
                float bend = bendSide[i] == "back" ? -sign : bendSide[i] == "forward" ? sign : Mathf.Sign(Vector2.SignedAngle(ankle - hip, knee - hip));
                return (ankle, footZ: l[2].eulerAngles.z, bend,
                        l1: (knee - hip).magnitude, l2: (ankle - knee).magnitude);
            }).ToList();

            var armRest = arms.Select(arm =>
            {
                Vector2 sh = arm.bones[0].position, el = arm.bones[1].position, wr = arm.bones[2].position;
                return (bend: Mathf.Sign(Vector2.SignedAngle(wr - sh, el - sh)), l1: (el - sh).magnitude, l2: (wr - el).magnitude);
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
                foreach (var w in wobbles) w.t.localEulerAngles += new Vector3(0, 0, w.amp * (w.one ? Breath(phi * w.times, w.phase) : Wave(phi * w.times, w.phase)));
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
                for (int i = 0; i < arms.Count; i++)
                {
                    // the wrist off where the body carries it; two-bone IK from the shoulder; the hand keeps its angle
                    Transform up = arms[i].bones[0], fore = arms[i].bones[1], hand = arms[i].bones[2];
                    var r = armRest[i];
                    float handZ = hand.eulerAngles.z;
                    Vector2 sh = up.position;
                    Vector2 target = (Vector2)hand.position + new Vector2(sign * arms[i].dx, -arms[i].dy) / ppu * Wave(phi, arms[i].phase);
                    float d = Mathf.Clamp((target - sh).magnitude, Mathf.Abs(r.l1 - r.l2) + 1e-4f, r.l1 + r.l2 - 1e-4f);
                    float a = Mathf.Acos(Mathf.Clamp((r.l1 * r.l1 + d * d - r.l2 * r.l2) / (2 * r.l1 * d), -1f, 1f)) * Mathf.Rad2Deg;
                    Vector2 elbow = sh + (Vector2)(Quaternion.Euler(0, 0, r.bend * a) * (target - sh).normalized) * r.l1;
                    up.RotateAround(up.position, Vector3.forward, Vector2.SignedAngle((Vector2)fore.position - sh, elbow - sh));
                    fore.RotateAround(fore.position, Vector3.forward,
                                      Vector2.SignedAngle((Vector2)(hand.position - fore.position), target - (Vector2)fore.position));
                    hand.RotateAround(hand.position, Vector3.forward, Mathf.DeltaAngle(hand.eulerAngles.z, handZ));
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
            var legInfo = (legs.Count > 0 ? $"; {legs.Count} planted legs, longest reach {maxReach * 100:0}% of the leg" : "")
                        + (arms.Count > 0 ? $"; {arms.Count} reaching arms" : "");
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

    // Periodic Catmull-Rom through (u, value) keys on [0, 1).
    static float Periodic(List<(float u, float v)> keys, float u)
    {
        int n = keys.Count;
        u = ((u % 1f) + 1f) % 1f;
        int i = keys.FindLastIndex(k => k.u <= u);
        if (i < 0) i = n - 1;
        var k0 = keys[(i - 1 + n) % n]; var k1 = keys[i]; var k2 = keys[(i + 1) % n]; var k3 = keys[(i + 2) % n];
        float u1 = k1.u, u2 = k2.u <= u1 ? k2.u + 1 : k2.u;
        float uu = u < u1 ? u + 1 : u;
        float t = (uu - u1) / (u2 - u1);
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * (2 * k1.v + (-k0.v + k2.v) * t + (2 * k0.v - 5 * k1.v + 4 * k2.v - k3.v) * t2 + (-k0.v + 3 * k1.v - 3 * k2.v + k3.v) * t3);
    }

    /// <summary>Walk loop from a drawing of the contact pose: the front foot lands on its heel, the back one pushes off.
    /// Each ankle follows a path (on the ground going back at a steady speed, so the planted foot does not slide;
    /// then lifted and brought forward), the knees come from two-bone IK (bending forward), the feet roll from heel to
    /// toe, limbs drawn at opposite extremes (the arms) trade places every half cycle, and the body rises at mid-stance.
    /// At the start of the loop the pose is the drawing; half way, the same with the legs and arms swapped.
    /// Spec (walk_contact.txt):
    ///   psb= rig= clip= ppu= facing=right seconds=2 keys=48 root=<pelvis bone>
    ///   leg=<thigh>,<shin>,<foot>,<heel x:y> <ball x:y> <toe x:y>    the front (landing) leg first, then the back one
    ///       (or @name for a named point of the rig spec, e.g. @heel_near)
    ///   lift=<px the swinging foot rises>   rise=<most px the body rises at mid-stance>
    ///   lift_peak=<0..1>   when in the swing the foot is highest (0.5: halfway; 0.3: early, the heel comes up behind
    ///               the body right after push-off and the back knee bends, as in a real step)
    ///   ground_back=<px>   with ground=same, the back foot's line that much higher (feet drawn differently: the ankle
    ///               of a foreshortened foot sits lower, so its leg is always straighter than the other)
    ///   step=smooth   the swinging foot leaves and lands at the planted foot's speed and lifts and sets down gently
    ///               (no jerk at either end of the step)   straight=<0..1>   how far the body may stretch a planted leg
    ///               (0.995; a little less, e.g. 0.985, keeps the knee from snapping straight)
    ///   soft=<px>   within that much of full stretch a leg straightens ever more slowly instead of snapping straight;
    ///               a planted foot then falls a little short of its spot (it slides): keep it small (~20) with straight<1
    ///   bob=<px>   with path=hug, the most the body goes up and down in a step (a little less bounce; the planted
    ///               knee bends a little more where the body would have risen higher)
    ///   path=hug   the body follows what the legs allow, smoothed (else a wave, low at each landing, high at
    ///               mid-stance): the planted legs stay nearly straight all through the step
    ///   ground=same   both feet on one ground line, the lower of the drawn ones (else each keeps its own, as in a
    ///               three-quarter view where the far foot stands higher: the leg on the higher line is always more bent)
    ///   heel_off=<0.18..0.48>   when the planted heel starts to rise (0.38); hold=<0.2..0.5> until when the planted foot
    ///               holds the body up (0.42). Earlier (e.g. 0.28 and 0.36), the back foot rolls onto its toes sooner and no
    ///               longer pulls the body down: the front leg lands straight and the back knee bends as it pushes off
    ///   lift_fall=<power>   after its highest point the foot comes down that much sooner (1: a sine; 2: low again
    ///               by the time it passes in front, so the leg reaches forward nearly straight)
    ///   back=<px>   the foot pushes off that much further back than drawn (a longer stride; the front foot lands
    ///               where drawn); the body sinks at the landing as much as the legs need, rise lifts it again
    ///   swing=<near bone>,<far bone>[,<lag 0..1>]    e.g. the arms: the near one drawn back, the far one forward
    ///   wobble2=<bone>,<degrees>,<phase>              twice per loop (once per step); wobble= once per loop,
    ///                                                 wobble3= three times (a flutter); tilt=<bone>,<degrees> constant
    ///                                                 (e.g. a coat panel blown back while walking); all of them add up
    ///   follow=<bone>,<thigh>,<scale>,<lag 0..1>      e.g. a coat panel on its own bone, hanging from the belt: it
    ///                                                 swings with the thigh, less and a little later
    ///   speed_out=<file>
    /// </summary>
    public static string WalkContact(string specPath)
    {
        var spec = new Spec(specPath);
        float T = spec.F("seconds", 2f), ppu = spec.F("ppu", 100f), sign = spec.S("facing", "right") == "left" ? -1 : 1;
        int keys = (int)spec.F("keys", 48);
        float lift = spec.F("lift", 50) / ppu, riseMax = spec.F("rise", 20) / ppu;
        float liftPeak = Mathf.Clamp(spec.F("lift_peak", 0.5f), 0.1f, 0.9f), liftFall = Mathf.Max(spec.F("lift_fall", 1f), 0.1f);
        // when (0..0.5 of the loop) the planted heel starts to rise, and until when the planted foot holds the body up
        float heelOff = Mathf.Clamp(spec.F("heel_off", 0.38f), 0.18f, 0.48f), hold = Mathf.Clamp(spec.F("hold", 0.42f), 0.2f, 0.5f);
        // step=smooth: the swinging foot leaves and lands at the planted foot's speed (no jerk at either end of the step);
        // straight=<0..1>: how far the body may stretch a planted leg (0.995: nearly straight; less keeps the knee from snapping)
        bool smoothStep = spec.S("step", "") == "smooth";
        float straight = Mathf.Clamp(spec.F("straight", 0.995f), 0.9f, 0.999f);
        // soft=<px>: within that much of full stretch, a leg straightens ever more slowly (the foot lags a few px) instead of snapping
        float soft = Mathf.Max(spec.F("soft", 0f), 0f) / ppu;
        const float stance = 0.5f;
        float H = 0;
        var heads = new Dictionary<string, Vector2>();
        var points = new Dictionary<string, string>();  // named points of the spec (M lines), as "x:y"
        foreach (var line in File.ReadAllLines(spec.S("rig")))
        {
            var f = line.Split(',');
            if (f[0] == "C") H = float.Parse(f[2], CI);
            if (f[0] == "B") heads[f[1]] = new Vector2(float.Parse(f[3], CI), float.Parse(f[4], CI));
            if (f[0] == "M") points[f[1]] = f[2] + ":" + f[3];
        }
        var inst = (GameObject)UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(spec.S("psb")));
        try
        {
            inst.transform.position = Vector3.zero;
            var find = BoneFinder(inst);
            string PathOf(Transform t) => AnimationUtility.CalculateTransformPath(t, inst.transform);
            var root = find(spec.S("root"));
            Vector3 anchor = root.position - new Vector3(heads[spec.S("root")].x / ppu, (H - heads[spec.S("root")].y) / ppu, 0);
            Vector3 World(string xy)
            {
                if (xy.StartsWith("@")) xy = points.TryGetValue(xy.Substring(1), out var named) ? named : throw new Exception("no point " + xy);
                var p = xy.Split(':');
                return anchor + new Vector3(float.Parse(p[0], CI) / ppu, (H - float.Parse(p[1], CI)) / ppu, 0);
            }
            float SoleAngle(Vector3 heel, Vector3 ball) => Mathf.Atan2(ball.y - heel.y, sign * (ball.x - heel.x)) * Mathf.Rad2Deg;  // + = toe up

            var legs = spec.All("leg").Select(l => l.Split(',')).Select(f =>
            {
                var pts = f[3].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(World).ToArray();
                Transform thigh = find(f[0].Trim()), shin = find(f[1].Trim()), foot = find(f[2].Trim());
                var offsets = pts.Select(p => p - foot.position).ToArray();  // heel, ball, toe from the ankle, at rest
                return (thigh, shin, foot, offsets, ankle: foot.position, footZ: foot.eulerAngles.z,
                        sole: SoleAngle(pts[0], pts[1]), ground: pts.Min(p => p.y),
                        l1: (shin.position - thigh.position).magnitude, l2: (foot.position - shin.position).magnitude);
            }).ToList();
            if (legs.Count != 2) throw new Exception("walk needs two leg= lines: the front (landing) leg, then the back one");
            if (spec.S("ground", "") == "same")  // both feet on one ground line, the lower of the drawn ones (a side view)
            {
                float g = Mathf.Min(legs[0].ground, legs[1].ground);
                for (int i = 0; i < 2; i++) { var l = legs[i]; l.ground = g; legs[i] = l; }
                var b = legs[1]; b.ground += spec.F("ground_back", 0) / ppu; legs[1] = b;  // the back foot's line, px up
            }
            // How far each foot lands in front of its hip and pushes off behind it, as drawn (front leg, back leg); the
            // hips are not at the same place in three-quarter view, so each leg measures from its own hip.
            float frontReach = sign * (legs[0].ankle.x - legs[0].thigh.position.x);
            float backReach = sign * (legs[1].thigh.position.x - legs[1].ankle.x) + spec.F("back", 0) / ppu;
            float stride = frontReach + backReach;
            float Front(int i) => legs[i].thigh.position.x + sign * frontReach;
            float Back(int i) => legs[i].thigh.position.x - sign * backReach;

            // Sole angle over a leg's cycle: heel strike (as drawn on the front foot), flat, push-off (as drawn on the
            // back foot), toe-off, swing.
            float s0 = legs[0].sole, s1 = legs[1].sole;
            var roll = new List<(float u, float v)> { (0f, s0), (0.09f, s0 * 0.3f), (0.17f, 0f), (heelOff, 0f), (0.5f, s1),
                                                      (0.6f, s1 - 15f), (0.76f, -6f), (0.9f, s0 * 0.6f) };
            float Sole(float u) => Periodic(roll, u);
            // Ankle height that puts the lowest of heel, ball and toe on the leg's ground line, for a sole angle.
            float AnkleY(int i, float s)
            {
                var q = Quaternion.Euler(0, 0, sign * (s - legs[i].sole));
                return legs[i].ground - legs[i].offsets.Min(o => (q * o).y);
            }
            Vector2 AnkleTarget(int i, float u)
            {
                if (u < stance)
                {
                    float t = u / stance;
                    return new Vector2(Mathf.Lerp(Front(i), Back(i), t), AnkleY(i, Sole(u)));
                }
                float w = (u - stance) / (1f - stance), e = w * w * (3 - 2 * w);
                float y0 = AnkleY(i, Sole(stance)), y1 = AnkleY(i, Sole(0f));
                // the foot is highest at liftPeak of the swing: early, the heel comes up behind the body (the knee bends)
                float wl = w < liftPeak ? 0.5f * w / liftPeak : 0.5f + 0.5f * (w - liftPeak) / (1f - liftPeak);
                float up = Mathf.Sin(Mathf.PI * wl);
                if (w > liftPeak) up = Mathf.Pow(up, liftFall);  // comes down sooner: the leg reaches forward nearly straight
                if (smoothStep)
                {
                    // forward along a curve that starts and ends at the planted foot's speed: after push-off the foot goes on
                    // back a little and slows, at the end it reaches a little past and settles back onto the heel; it lifts
                    // and sets down gently (sin^2), so neither end of the step jerks
                    float h = w * (-4 * w * w + 6 * w - 1);
                    float sn = Mathf.Sin(Mathf.PI * wl);
                    up = w > liftPeak ? Mathf.Pow(sn, 2 * liftFall) : sn * sn;
                    return new Vector2(Mathf.LerpUnclamped(Back(i), Front(i), h), Mathf.Lerp(y0, y1, e) + lift * up);
                }
                return new Vector2(Mathf.Lerp(Back(i), Front(i), e), Mathf.Lerp(y0, y1, w) + lift * up);
            }

            // Body height at each moment: as high as the legs allow (nearly straight at most), never more than rise.
            Vector3 basePos = root.localPosition;
            var hips = legs.Select(l => (Vector2)l.thigh.position).ToArray();
            float Height(float phi)
            {
                float h = riseMax;
                for (int i = 0; i < 2; i++)
                {
                    float u = (phi + i * 0.5f) % 1f;
                    if (u > hold) continue;  // a foot pushing off or in the air does not hold the body up
                    var a = AnkleTarget(i, u);
                    float L = straight * (legs[i].l1 + legs[i].l2), dx = a.x - hips[i].x;
                    h = Mathf.Min(h, Mathf.Sqrt(Mathf.Max(L * L - dx * dx, 0)) - (hips[i].y - a.y));
                }
                return h;
            }
            // the same for both steps (else the walk limps): the lower of each moment and the one half a loop later
            var heights = Enumerable.Range(0, keys).Select(k => Mathf.Min(Height((float)k / keys), Height((float)k / keys + 0.5f))).ToArray();
            // The body's path: low at each landing, high at mid-stance (c + a * wave), as high as the legs allow.
            var wave = Enumerable.Range(0, keys).Select(k => 0.5f - 0.5f * Mathf.Cos(4 * Mathf.PI * k / keys)).ToArray();
            float bestA = 0, bestC = heights.Min(), bestMean = float.MinValue;
            for (float a = 0; a <= riseMax + 1e-5f; a += 0.5f / ppu)
            {
                float c = Enumerable.Range(0, keys).Min(k => heights[k] - a * wave[k]);
                if (c + a / 2 > bestMean) { bestMean = c + a / 2; bestA = a; bestC = c; }
            }
            var smooth = wave.Select(w => bestC + bestA * w).ToArray();
            float rise = bestA;
            if (spec.S("path", "") == "hug")
            {
                // the body follows what the legs allow, smoothed from below (never higher than allowed, at most rise):
                // the planted legs stay as straight as they can all through the step, not only at its highest point
                // where no foot holds the body (the back one has let go, the front one is not down yet) nothing limits it:
                // there it goes straight from where it was to where it lands, not up and back down (a hop)
                var lim = heights.Select(h => Mathf.Min(h, riseMax)).ToArray();
                var held = heights.Select(h => h < riseMax - 1e-5f).ToArray();
                for (int k = 0; k < keys; k++)
                {
                    if (held[k] || !held.Any(x => x)) continue;
                    int a = k, b = k;
                    while (!held[(a + keys) % keys]) a--;
                    while (!held[b % keys]) b++;
                    float t = (float)(k - a) / (b - a);
                    lim[k] = Mathf.Lerp(lim[(a + keys) % keys], lim[b % keys], t);
                }
                float[] Hug(float[] cap)
                {
                    var p = cap.ToArray();
                    for (int it = 0; it < keys / 6; it++)
                    {
                        var q = new float[keys];
                        for (int k = 0; k < keys; k++)
                            q[k] = Mathf.Min(cap[k], (p[(k + keys - 1) % keys] + p[k] + p[(k + 1) % keys]) / 3f);
                        p = q;
                    }
                    return p;
                }
                var p = Hug(lim);
                // bob=<px>: the body goes up and down at most that much in a step (it does not rise sharply after the low point
                // before each landing, like a little hop at push-off); where it would have risen more, the planted knee bends more
                float bob = spec.F("bob", 0f) / ppu;
                if (bob > 0)
                {
                    float top = p.Min() + bob;
                    p = Hug(lim.Select(v => Mathf.Min(v, top)).ToArray());
                }
                smooth = p;
                rise = p.Max() - p.Min();
            }

            var swings = spec.All("swing").Select(s => s.Split(',')).Select(f => (near: find(f[0].Trim()), far: find(f[1].Trim()),
                                                                                lag: f.Length > 2 ? float.Parse(f[2], CI) : 0f)).ToList();
            // wobble (once per loop), wobble2 (once per step), wobble3 (a quicker flutter), tilt (constant): they add up
            var wobbles = new[] { ("wobble", 1f), ("wobble2", 2f), ("wobble3", 3f) }
                .SelectMany(k => spec.All(k.Item1).Select(w => w.Split(','))
                    .Select(f => (t: find(f[0].Trim()), amp: sign * float.Parse(f[1], CI), phase: float.Parse(f[2], CI), freq: k.Item2)))
                .Concat(spec.All("tilt").Select(w => w.Split(','))
                    .Select(f => (t: find(f[0].Trim()), amp: sign * float.Parse(f[1], CI), phase: 0f, freq: 0f)))
                .ToList();
            var follows = spec.All("follow").Select(s => s.Split(',')).Select(f => (t: find(f[0].Trim()), thigh: find(f[1].Trim()),
                              scale: float.Parse(f[2], CI), lag: float.Parse(f[3], CI))).ToList();
            var rotated = legs.SelectMany(l => new[] { l.thigh, l.shin, l.foot })
                              .Concat(swings.SelectMany(s => new[] { s.near, s.far })).Concat(wobbles.Select(w => w.t))
                              .Concat(follows.Select(f => f.t)).Distinct().ToList();
            var baseRot = rotated.ToDictionary(t => t, t => t.localEulerAngles);
            var curves = rotated.ToDictionary(t => t, t => new AnimationCurve());
            var posY = new AnimationCurve();
            var slide = new List<(int leg, float time, float x)>();
            float maxReach = 0, kneeLand = 0, kneeMid = 0, kneePush = 0;  // how bent each knee is (degrees off straight)
            var bends = new float[2, keys + 1];  // to measure how evenly each knee moves
            float missPlanted = 0;
            for (int k = 0; k <= keys; k++)
            {
                float phi = (float)k / keys, time = phi * T;
                foreach (var t in rotated) t.localEulerAngles = baseRot[t];
                root.localPosition = basePos + new Vector3(0, smooth[k % keys], 0);
                posY.AddKey(time, root.localPosition.y);
                foreach (var s in swings)
                {
                    float half = Mathf.DeltaAngle(baseRot[s.far].z, baseRot[s.near].z) / 2f;
                    float c = Mathf.Cos(2 * Mathf.PI * (phi - s.lag)) - 1f;
                    s.near.localEulerAngles = baseRot[s.near] + new Vector3(0, 0, half * c);
                    s.far.localEulerAngles = baseRot[s.far] - new Vector3(0, 0, half * c);
                }
                foreach (var w in wobbles)
                    w.t.localEulerAngles += new Vector3(0, 0, w.freq == 0 ? w.amp : w.amp * Mathf.Sin(2 * Mathf.PI * w.freq * (phi - w.phase)));
                for (int i = 0; i < 2; i++)
                {
                    var g = legs[i];
                    float u = (phi + i * 0.5f) % 1f;
                    Vector2 target = AnkleTarget(i, u), hip = g.thigh.position;
                    float reach = (target - hip).magnitude;
                    maxReach = Mathf.Max(maxReach, reach / (g.l1 + g.l2));
                    float dIn = reach, dSoft = g.l1 + g.l2 - soft;
                    // eases into straight (a planted foot then falls a little short of its spot: keep soft small, and the body
                    // a little lower with straight=, so it stays within a few px; the result says by how much)
                    if (soft > 0 && dIn > dSoft) dIn = dSoft + soft * (1f - Mathf.Exp(-(dIn - dSoft) / soft));
                    float d = Mathf.Clamp(dIn, Mathf.Abs(g.l1 - g.l2) + 1e-4f, g.l1 + g.l2 - 1e-4f);
                    float a = Mathf.Acos(Mathf.Clamp((g.l1 * g.l1 + d * d - g.l2 * g.l2) / (2 * g.l1 * d), -1f, 1f)) * Mathf.Rad2Deg;
                    float bend = 180f - Mathf.Acos(Mathf.Clamp((g.l1 * g.l1 + g.l2 * g.l2 - d * d) / (2 * g.l1 * g.l2), -1f, 1f)) * Mathf.Rad2Deg;
                    if (Mathf.Abs(u) < 1e-3f) kneeLand = Mathf.Max(kneeLand, bend);
                    if (Mathf.Abs(u - 0.25f) < 1e-3f) kneeMid = Mathf.Max(kneeMid, bend);
                    if (Mathf.Abs(u - stance) < 1e-3f) kneePush = Mathf.Max(kneePush, bend);
                    bends[i, k] = bend;
                    if (u < stance) missPlanted = Mathf.Max(missPlanted, reach - d);  // how far a planted ankle falls short of its spot
                    Vector2 knee = hip + (Vector2)(Quaternion.Euler(0, 0, sign * a) * (target - hip).normalized) * g.l1;  // knees bend forward
                    g.thigh.RotateAround(g.thigh.position, Vector3.forward, Vector2.SignedAngle((Vector2)g.shin.position - hip, knee - hip));
                    g.shin.RotateAround(g.shin.position, Vector3.forward,
                                        Vector2.SignedAngle((Vector2)(g.foot.position - g.shin.position), target - (Vector2)g.shin.position));
                    // the foot: world angle = rest + change of sole angle
                    g.foot.RotateAround(g.foot.position, Vector3.forward, Mathf.DeltaAngle(g.foot.eulerAngles.z, g.footZ + sign * (Sole(u) - g.sole)));
                    if (u > 0.2f && u < 0.36f)  // flat on the ground: the ball must not move once the body's walk is added
                        slide.Add((i, time, (g.foot.position + Quaternion.Euler(0, 0, g.foot.eulerAngles.z - g.footZ) * g.offsets[1]).x));
                }
                foreach (var t in rotated)
                    curves[t].AddKey(time, baseRot[t].z + Mathf.DeltaAngle(baseRot[t].z, t.localEulerAngles.z));
            }

            // Followers (coat panels): their thigh's swing, scaled and delayed, added to their own curve.
            foreach (var f in follows)
            {
                int lagKeys = Mathf.RoundToInt(f.lag * keys);
                var own = curves[f.t].keys;
                var thigh = curves[f.thigh].keys;
                var c = new AnimationCurve();
                for (int k = 0; k <= keys; k++)
                {
                    int j = ((k - lagKeys) % keys + keys) % keys;
                    c.AddKey(own[k].time, own[k].value + f.scale * (thigh[j].value - baseRot[f.thigh].z));
                }
                curves[f.t] = c;
            }

            var clip = new AnimationClip { frameRate = 30 };
            foreach (var t in rotated) SetRotation(clip, PathOf(t), t, curves[t], T);
            Smooth(posY);
            string rp = PathOf(root);
            clip.SetCurve(rp, typeof(Transform), "m_LocalPosition.x", AnimationCurve.Constant(0, T, basePos.x));
            clip.SetCurve(rp, typeof(Transform), "m_LocalPosition.y", posY);
            clip.SetCurve(rp, typeof(Transform), "m_LocalPosition.z", AnimationCurve.Constant(0, T, basePos.z));
            SaveLooping(clip, spec.S("clip"));

            float speed = stride / (stance * T);  // the planted ankle goes back one stride while its foot is down
            float jerk = 0, jerkAt = 0;
            for (int i = 0; i < 2; i++)
                for (int k = 0; k < keys; k++)
                {
                    float b0 = bends[i, (k + keys - 1) % keys], b1 = bends[i, k], b2 = bends[i, (k + 1) % keys];
                    float j = Mathf.Abs(b2 - 2 * b1 + b0);
                    if (j > jerk) { jerk = j; jerkAt = ((float)k / keys + i * 0.5f) % 1f; }
                }
            var speedOut = spec.S("speed_out", "");
            if (speedOut != "") File.WriteAllText(speedOut, speed.ToString("0.000", CI));
            float slip = 0;
            foreach (var grp in slide.GroupBy(s => s.leg))
            {
                var xs = grp.Select(s => s.x + sign * speed * s.time).ToList();  // where the ball is on the ground
                slip = Mathf.Max(slip, xs.Max() - xs.Min());
            }
            return $"walk clip {spec.S("clip")}: {T}s, stride {stride * ppu:0} px, speed {speed:0.00} units/s, body rises {rise * ppu:0.0} px, " +
                   $"longest reach {maxReach * 100:0}% of the leg, planted ball slides {slip * ppu:0.0} px; heel strike {s0:0}°, push-off {s1:0}°; " +
                   $"knee bent {kneeLand:0}° at landing, {kneeMid:0}° at mid-stance, {kneePush:0}° at push-off; " +
                   $"planted foot off its spot by up to {missPlanted * ppu:0.0} px; knee jerk (largest change of its turning speed from one key to the next) {jerk:0.0}° (at {jerkAt:0.00} of its leg's loop: 0 landing, 0.5 push-off)";
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(inst);
        }
    }

    /// <summary>A clip of one drawing, for a character made of several (RigBuilder.Combined): the same curves under
    /// the child's name, and the child shown while the others (allChildren) are hidden. With an empty allChildren,
    /// the clip only moves the bones and the Desene component shows the drawings (RigBuilder.Combined with states).</summary>
    public static string ForChild(string srcClipPath, string dstClipPath, string child, string[] allChildren)
    {
        var src = AssetDatabase.LoadAssetAtPath<AnimationClip>(srcClipPath);
        var dst = new AnimationClip { frameRate = src.frameRate };
        int n = 0;
        foreach (var b in AnimationUtility.GetCurveBindings(src))
        {
            var nb = b;
            nb.path = string.IsNullOrEmpty(b.path) ? child : child + "/" + b.path;
            AnimationUtility.SetEditorCurve(dst, nb, AnimationUtility.GetEditorCurve(src, b));
            n++;
        }
        foreach (var name in allChildren)
            AnimationUtility.SetEditorCurve(dst, EditorCurveBinding.FloatCurve(name, typeof(GameObject), "m_IsActive"),
                                            AnimationCurve.Constant(0, src.length, name == child ? 1 : 0));
        SaveLooping(dst, dstClipPath);
        return $"{dstClipPath}: {n} curves of {Path.GetFileName(srcClipPath)} under {child}, shows {child}, hides {string.Join(", ", allChildren.Where(c => c != child))}";
    }

    static bool SwitchesDrawings(AnimationClip clip) =>
        clip != null && AnimationUtility.GetCurveBindings(clip).Any(b => b.propertyName == "m_IsActive");

    /// <summary>Animator with "Stat" (default) and "Mers", switched by a float parameter (walking speed).
    /// Between clips that switch drawings (ForChild), the change is instant: two drawings cannot be blended.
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
        bool swap = SwitchesDrawings(stat.motion as AnimationClip) || SwitchesDrawings(mers.motion as AnimationClip);
        var toWalk = stat.AddTransition(mers);
        toWalk.hasExitTime = false; toWalk.duration = swap ? 0f : 0.2f;
        toWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, parameter);
        var toIdle = mers.AddTransition(stat);
        toIdle.hasExitTime = false; toIdle.duration = swap ? 0f : 0.25f;
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, parameter);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return $"{controllerPath}: Stat ({stat.motion?.name ?? "no clip"}) <-> Mers ({mers.motion?.name ?? "no clip"}) on {parameter}" +
               (swap ? ", instant (different drawings)" : "");
    }

    /// <summary>Animator from a text spec: parameters, states (the first is the default) and transitions with their
    /// conditions, all with the same fixed duration ("fade", seconds), no exit time.
    ///   controller=Assets/.../X.controller
    ///   param=<name>,<float|bool|int|trigger>
    ///   state=<name>,<clip path>
    ///   fade=0.15
    ///   go=<from>><to>: <condition>, <condition>...   conditions: P>0.1  P<0.1  P (bool true or trigger)  !P  P=2
    ///   cycle_offset=<float parameter>   optional: every state starts its loop that far in (0..1), so several copies of
    ///                                    one character (a group) do not breathe and step all at once
    /// States, transitions and parameters already in the controller are replaced; the asset (and its GUID) stays.</summary>
    public static string States(string specPath)
    {
        var spec = new Spec(specPath);
        string path = spec.S("controller");
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path) ?? AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = controller.layers[0].stateMachine;
        foreach (var s in sm.states.ToArray()) sm.RemoveState(s.state);
        foreach (var t in sm.anyStateTransitions.ToArray()) sm.RemoveAnyStateTransition(t);
        foreach (var p in controller.parameters.ToArray()) controller.RemoveParameter(p);
        foreach (var p in spec.All("param"))
        {
            var f = p.Split(',');
            controller.AddParameter(f[0].Trim(), (AnimatorControllerParameterType)Enum.Parse(typeof(AnimatorControllerParameterType), f[1].Trim(), true));
        }
        string offset = spec.S("cycle_offset", "");
        if (offset != "" && !controller.parameters.Any(p => p.name == offset && p.type == AnimatorControllerParameterType.Float))
            throw new Exception("cycle_offset needs a float parameter: param=" + offset + ",float");
        var states = new Dictionary<string, AnimatorState>();
        foreach (var line in spec.All("state"))
        {
            var f = line.Split(',');
            string name = f[0].Trim(), clipPath = f[1].Trim();
            var st = sm.AddState(name);
            st.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath) ?? throw new Exception("no clip " + clipPath);
            st.writeDefaultValues = true;
            if (offset != "")
            {
                st.cycleOffsetParameter = offset;
                st.cycleOffsetParameterActive = true;
            }
            if (states.Count == 0) sm.defaultState = st;
            states[name] = st;
        }
        float fade = spec.F("fade", 0.15f);
        var types = controller.parameters.ToDictionary(p => p.name, p => p.type);
        var log = new List<string>();
        foreach (var line in spec.All("go"))
        {
            int colon = line.IndexOf(':');
            var ends = (colon < 0 ? line : line.Substring(0, colon)).Split('>');
            var tr = states[ends[0].Trim()].AddTransition(states[ends[1].Trim()]);
            tr.hasExitTime = false;
            tr.hasFixedDuration = true;
            tr.duration = fade;
            tr.exitTime = 0;
            tr.canTransitionToSelf = false;
            var conds = colon < 0 ? new string[0] : line.Substring(colon + 1).Split(',').Select(c => c.Trim()).Where(c => c != "").ToArray();
            foreach (var c in conds)
            {
                int op = c.IndexOfAny(new[] { '>', '<', '=' });
                if (c.StartsWith("!")) tr.AddCondition(AnimatorConditionMode.IfNot, 0, c.Substring(1).Trim());
                else if (op < 0) tr.AddCondition(AnimatorConditionMode.If, 0, c);
                else
                {
                    string p = c.Substring(0, op).Trim();
                    float v = float.Parse(c.Substring(op + 1), CI);
                    var mode = c[op] == '>' ? AnimatorConditionMode.Greater : c[op] == '<' ? AnimatorConditionMode.Less : AnimatorConditionMode.Equals;
                    tr.AddCondition(mode, v, p);
                }
            }
            foreach (var cond in tr.conditions)
                if (!types.ContainsKey(cond.parameter)) throw new Exception("no parameter " + cond.parameter + " in: " + line);
            log.Add(line.Trim());
        }
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return $"{path}: states {string.Join(", ", states.Keys)} (default {sm.defaultState.name}{(offset != "" ? ", loops start at " + offset : "")}), {log.Count} transitions of {fade}s, " +
               $"parameters {string.Join(", ", controller.parameters.Select(p => p.name + ":" + p.type))}";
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
