// Clips worked out outside Unity (Surse/Calare/construieste.py): four legs, two riders, a walk of four beats, which AnimBuilder's
// walks of two legs cannot make. This only copies the numbers into an animation clip, so what the proofs show is what the game gets.
// Outside Assets/, run in the open Editor, after RigBuilder.Configure and RigBuilder.Rig on the PSB:
//   unity command script run --file Surse/Calare/unity/CurbeBuilder.cs --entry CurbeBuilder.Build --args '["Surse/Calare/unity/zimbrac_mers_curbe.txt"]'
//   unity command script run --file Surse/Calare/unity/CurbeBuilder.cs --entry CurbeBuilder.Check --args '["Surse/Calare/unity/zimbrac_mers_curbe.txt", "Surse/Calare/unity/zimbrac_calare.rig.txt"]'
//
// The file: one "key=value" per line, "#" starts a comment.
//   psb=  clip=  ppu=  seconds=  keys=<n>       then n + 1 values on each line, the last the same as the first
//   rot=<bone>|v v ...            degrees added to the bone's angle in the PSB (+ = counter-clockwise)
//   pos=<bone>|x,y x,y ...        pixels added to the bone's place, in its parent's frame (y up)
//   scale=<bone>|a,b a,b ...      times its size, along it and across it
//   speed=<units per second>      for Check: how fast the ground goes by (0: it stands)
//   leg=<hoof's bone>|<when it lands, 0..1>|<how long it stays down, 0..1>|x:y x:y ...      for Check: the points of its sole in the
//                                 drawing (canvas pixels, y down), the foremost first
// The tangents go across the loop's seam (half the way from the key before to the one after): nothing stops there for a moment, as
// AnimBuilder's do on purpose at the ends of its waves; a planted hoof would slide.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CurbeBuilder
{
    static readonly CultureInfo CI = CultureInfo.InvariantCulture;

    static float N(string s) => float.Parse(s.Trim(), NumberStyles.Float, CI);

    static Vector2 Pair(string s, char between)
    {
        var f = s.Split(between);
        return new Vector2(N(f[0]), N(f[1]));
    }

    static string[] Words(string s) => s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    class Loop
    {
        public string psb, clip;
        public float ppu, seconds, speed;
        public int keys;
        public readonly List<(string bone, float[] v)> rot = new List<(string, float[])>();
        public readonly List<(string bone, Vector2[] v)> pos = new List<(string, Vector2[])>(), scale = new List<(string, Vector2[])>();
        public readonly List<(string bone, float lands, float down, Vector2[] sole)> legs = new List<(string, float, float, Vector2[])>();

        public Loop(string path)
        {
            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Split('#')[0].Trim();
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim(), value = line.Substring(eq + 1).Trim();
                var f = value.Split('|');
                switch (key)
                {
                    case "psb": psb = value; break;
                    case "clip": clip = value; break;
                    case "ppu": ppu = N(value); break;
                    case "seconds": seconds = N(value); break;
                    case "speed": speed = N(value); break;
                    case "keys": keys = int.Parse(value, CI); break;
                    case "rot": rot.Add((f[0].Trim(), Words(f[1]).Select(N).ToArray())); break;
                    case "pos": pos.Add((f[0].Trim(), Words(f[1]).Select(p => Pair(p, ',')).ToArray())); break;
                    case "scale": scale.Add((f[0].Trim(), Words(f[1]).Select(p => Pair(p, ',')).ToArray())); break;
                    case "leg": legs.Add((f[0].Trim(), N(f[1]), N(f[2]), Words(f[3]).Select(p => Pair(p, ':')).ToArray())); break;
                    default: throw new Exception($"{path}: what is \"{key}\"?");
                }
            }
            foreach (var (bone, n) in rot.Select(r => (r.bone, r.v.Length)).Concat(pos.Concat(scale).Select(r => (r.bone, r.v.Length))))
                if (n != keys + 1) throw new Exception($"{path}: {bone} has {n} values, not {keys + 1}");
        }
    }

    // Bones are the renderer-less transforms; the PSD importer adds "_1" when a layer has the same name (as in AnimBuilder).
    static Func<string, Transform> BoneFinder(GameObject root)
    {
        var bones = root.GetComponentsInChildren<Transform>(true).Where(t => !t.GetComponent<Renderer>()).ToArray();
        return n => bones.FirstOrDefault(t => t.name == n) ?? bones.FirstOrDefault(t => t.name == n + "_1") ?? throw new Exception("no bone " + n);
    }

    static GameObject Instance(string psb)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(psb);
        if (prefab == null) throw new Exception("no PSB at " + psb);
        var inst = UnityEngine.Object.Instantiate(prefab);
        inst.transform.position = Vector3.zero;
        return inst;
    }

    static AnimationCurve Curve(float[] v, float seconds)
    {
        int n = v.Length - 1;
        var keys = new Keyframe[n + 1];
        for (int k = 0; k <= n; k++)
        {
            float before = k > 0 ? v[k] - v[k - 1] : v[n] - v[n - 1], after = k < n ? v[k + 1] - v[k] : v[1] - v[0];
            float slope = (before + after) / 2f / (seconds / n);
            keys[k] = new Keyframe(k == n ? seconds : k * seconds / n, v[k], slope, slope);
        }
        return new AnimationCurve(keys);
    }

    /// <summary>The clip of a loop, written over the one that is there (its GUID stays, so the Animators keep it).</summary>
    public static string Build(string path)
    {
        var c = new Loop(path);
        var inst = Instance(c.psb);
        try
        {
            var find = BoneFinder(inst);
            var clip = new AnimationClip { frameRate = 30 };
            // three curves for each thing, with the same keys: Unity keeps them together
            void Set(Transform t, string what, Func<int, float> x, Func<int, float> y, Func<int, float> z)
            {
                string p = AnimationUtility.CalculateTransformPath(t, inst.transform);
                foreach (var (axis, f) in new[] { ("x", x), ("y", y), ("z", z) })
                    clip.SetCurve(p, typeof(Transform), what + "." + axis, Curve(Enumerable.Range(0, c.keys + 1).Select(f).ToArray(), c.seconds));
            }
            foreach (var (bone, v) in c.rot)
            {
                var t = find(bone);
                var e = t.localEulerAngles;
                float z = Mathf.DeltaAngle(0f, e.z);
                Set(t, "localEulerAnglesRaw", k => e.x, k => e.y, k => z + v[k]);   // raw: not a quaternion's curve
            }
            foreach (var (bone, v) in c.pos)
            {
                var t = find(bone);
                var p = t.localPosition;
                Set(t, "m_LocalPosition", k => p.x + v[k].x / c.ppu, k => p.y + v[k].y / c.ppu, k => p.z);
            }
            foreach (var (bone, v) in c.scale)
            {
                var t = find(bone);
                var s = t.localScale;
                Set(t, "m_LocalScale", k => s.x * v[k].x, k => s.y * v[k].y, k => s.z);
            }
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            clip.name = Path.GetFileNameWithoutExtension(c.clip);
            var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(c.clip);
            if (existing != null) { EditorUtility.CopySerialized(clip, existing); EditorUtility.SetDirty(existing); }
            else AssetDatabase.CreateAsset(clip, c.clip);
            AssetDatabase.SaveAssets();
            return $"{c.clip}: {c.seconds.ToString("0.###", CI)} s, {c.keys} keys, bones that turn {c.rot.Count}, move {c.pos.Count}, stretch {c.scale.Count}";
        }
        finally { UnityEngine.Object.DestroyImmediate(inst); }
    }

    /// <summary>Plays the clip on the PSB and measures it: how far a planted hoof slides on ground that goes by at the group's speed,
    /// how far from its own line it rises or sinks. Both are nothing in the proofs; here, under a pixel.</summary>
    public static string Check(string path, string rigTxt)
    {
        var c = new Loop(path);
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(c.clip);
        if (clip == null) throw new Exception("no clip at " + c.clip);
        string rootName = null;
        var head = Vector2.zero;
        foreach (var line in File.ReadAllLines(rigTxt))
        {
            var f = line.Split(',');
            if (f[0] == "B" && f[2] == "" && rootName == null) { rootName = f[1]; head = new Vector2(N(f[3]), N(f[4])); }
        }
        var inst = Instance(c.psb);
        try
        {
            var find = BoneFinder(inst);
            var at = find(rootName).position;
            Vector3 World(Vector2 p) => at + new Vector3((p.x - head.x) / c.ppu, (head.y - p.y) / c.ppu, 0f);
            var legs = c.legs.Select(l => (l.bone, l.lands, l.down, t: find(l.bone), line: l.sole.Min(p => World(p).y),
                                           sole: l.sole.Select(p => find(l.bone).InverseTransformPoint(World(p))).ToArray(),
                                           x: new List<float>(), y: new List<float>())).ToList();
            const int moments = 240;
            AnimationMode.StartAnimationMode();
            try
            {
                for (int i = 0; i < moments; i++)
                {
                    float phi = i / (float)moments;
                    AnimationMode.BeginSampling();
                    AnimationMode.SampleAnimationClip(inst, clip, phi * c.seconds);
                    AnimationMode.EndSampling();
                    foreach (var l in legs)
                    {
                        float u = Mathf.Repeat(phi - l.lands, 1f);
                        if (l.down < 1f && (u < 0.06f || u > l.down - 0.14f)) continue;   // flat on the ground: after the heel, before the toe
                        l.x.Add(l.t.TransformPoint(l.sole[0]).x + c.speed * u * c.seconds);
                        l.y.Add(l.sole.Min(p => l.t.TransformPoint(p).y) - l.line);
                    }
                }
            }
            finally { AnimationMode.StopAnimationMode(); }
            string Px(float units) => (units * c.ppu).ToString("0.00", CI);
            return $"{c.clip}, {clip.length.ToString("0.###", CI)} s, at {c.speed.ToString("0.###", CI)} units/s: " +
                   string.Join("; ", legs.Select(l => $"{l.bone} slides {Px(l.x.Max() - l.x.Min())} px, from {Px(l.y.Min())} to {Px(l.y.Max())} px off its line"));
        }
        finally { UnityEngine.Object.DestroyImmediate(inst); }
    }
}
