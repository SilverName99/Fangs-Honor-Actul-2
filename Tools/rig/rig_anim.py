"""See a walk or a standing loop without Unity: the same curves as Tools/unity/AnimBuilder.cs (WalkContact and Idle,
from the same spec files), the pieces of rig_cut.py bent with the real meshes and weights of rig_mesh.py, as the
Sprite Skin bends them, drawn in the PSB's order.

Usage: python rig_anim.py <command> ... (run it from the project's root, like the builders: the specs hold paths)

  cifre <spec.txt> [--rig X.rig.txt] [--anim Assets/.../X.anim]
        what the builder would report (stride, speed, how bent the knees are, how much a planted foot slides, how far
        the soles go into the ground); with --anim, how far the curves are from a clip Unity made from the same files
  foaie <spec.txt> <pieces_dir> <out.png|jpg> [--rig ...] [--cadre 8] [--pe-rand 8] [--scara 0.3] [--fundal 808080]
        [--faza 0] [--zoom x0,y0,x1,y1] [--oase] [--sol]
        a sheet of frames spread evenly over the loop; --zoom keeps a box of the drawing's canvas (pixels, y down);
        --oase draws the bones, --sol the ground line under the soles
  cadre <spec.txt> <pieces_dir> <out_dir> [...]            the same frames as separate PNGs (--fundal none: transparent)
  gif   <spec.txt> <pieces_dir> <out.gif> [--cadre 24] [--scara 0.3] [--fundal 808080] [--sol]
        the loop at its real speed; with --sol, marks on the ground going back at the walking speed (a planted foot
        must stay with its mark)
  incheieturi <spec.txt> <pieces_dir> <out.png|jpg> [--os coapsa_fata,gamba_fata,...] [--raza 130] [--peste 3]
        [--scara 1] [--pe-rand 8]
        the joints enlarged at their extremes: for each bone that turns by more than --peste degrees over the loop, the
        two poses where it is turned the most each way from the drawing, around the joint it turns in
  drum  <scene spec of FundalBuilder> <out.png|jpg|gif>
        --om <spec.txt>|<pieces_dir>|<rig.txt>|<x>|<y>[|<phase>][|<scale>][|<torch spec>]
        [--om ...] [--cadre 1] [--fps 15] [--moment 1] [--timp 0] [--camera size,y] [--decupaj x0,y0,x1,y1] [--latime 1920]
        walkers on the road's picture as the game's camera sees it (1080 px high, before --latime): x, y = where each
        stands, in units from the middle of the screen (y up the road); the further back (larger y), the more behind.
        Several frames: the ground and the far layers go by at the walkers' speed. The day's light and the layers'
        colours are the moment's. --camera: another camera_size and camera_y (e.g. 7.2,4.6: closer).
        <torch spec>: the hand= lines of PumnBuilder (Surse/<name>/<name>_torta.txt), "Mers" for a walk, "Odihna" for a
        standing loop: at a moment with torches it burns in that fist, as Torta.cs holds it, and its light falls on the
        road and on whoever is near it (not on the layers of "Fundal"). Light and flame are measured on the game's captures.

The spec's rig= line gives the .rig.txt (a standing loop has none: --rig). "+" angles turn a limb forward.
"""
import argparse
import json
import math
import os
import re
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont


# ---------------------------------------------------------------- files

def read_spec(path):
    """key=value lines, "#" starts a comment, a key may repeat (AnimBuilder's Spec)."""
    d = {}
    for raw in open(path, encoding="utf-8-sig"):
        line = raw.split("#")[0].strip()
        eq = line.find("=")
        if eq > 0:
            d.setdefault(line[:eq].strip(), []).append(line[eq + 1:].strip())
    return d


class Rig:
    """A .rig.txt of rig_mesh.py, in canvas pixels with y up."""

    def __init__(self, path):
        self.bones, self.points, self.layers, self.meshes = {}, {}, [], {}
        cur = None
        for line in open(path, encoding="utf-8-sig"):
            f = line.rstrip("\n").split(",")
            if f[0] == "C":
                self.W, self.H = int(f[1]), int(f[2])
            elif f[0] == "B":
                self.bones[f[1]] = (f[2] or None, np.array([float(f[3]), self.H - float(f[4])]),
                                    np.array([float(f[5]), self.H - float(f[6])]))
            elif f[0] == "M":
                self.points[f[1]] = np.array([float(f[2]), self.H - float(f[3])])
            elif f[0] == "L":
                self.layers.append((f[1], int(f[3]), int(f[4]), int(f[5]), int(f[6])))
            elif f[0] == "P":
                cur = self.meshes[f[1]] = {"bones": f[2].split("|"), "v": [], "i": [], "w": [], "t": []}
            elif f[0] == "V":
                cur["v"].append((float(f[1]), float(f[2])))
                cur["i"].append([int(f[k]) for k in (3, 5, 7, 9)])
                cur["w"].append([float(f[k]) for k in (4, 6, 8, 10)])
            elif f[0] == "T":
                cur["t"].append([int(f[1]), int(f[2]), int(f[3])])
        for m in self.meshes.values():
            for k in "viwt":
                m[k] = np.array(m[k])
        self.rest = {}
        for name, (parent, head, tail) in self.bones.items():
            ang = math.degrees(math.atan2(tail[1] - head[1], tail[0] - head[0]))
            if parent is None:
                self.rest[name] = (head.copy(), ang)
            else:
                pa, ph = self.world_angle(parent), self.bones[parent][1]
                self.rest[name] = (rot(-pa) @ (head - ph), ang - pa)
        self.bind = {n: np.linalg.inv(m) for n, m in Pose(self).matrices().items()}

    def world_angle(self, name):
        _, h, t = self.bones[name]
        return math.degrees(math.atan2(t[1] - h[1], t[0] - h[0]))


def rot(deg):
    a = math.radians(deg)
    return np.array([[math.cos(a), -math.sin(a)], [math.sin(a), math.cos(a)]])


def delta(a, b):
    """Mathf.DeltaAngle: the shortest way from a to b."""
    d = (b - a) % 360.0
    return d - 360.0 if d > 180.0 else d


def signed(u, v):
    """Vector2.SignedAngle."""
    return math.degrees(math.atan2(u[0] * v[1] - u[1] * v[0], u[0] * v[0] + u[1] * v[1]))


def clamp(x, a, b):
    return max(a, min(b, x))


class Pose:
    """The bones' transforms: local position, angle and scale, as in the prefab."""

    def __init__(self, rig):
        self.rig = rig
        self.pos = {n: p.copy() for n, (p, _) in rig.rest.items()}
        self.ang = {n: a for n, (_, a) in rig.rest.items()}
        self.scale = {n: np.ones(2) for n in rig.rest}

    def matrix(self, name):
        parent = self.rig.bones[name][0]
        m = np.eye(3)
        m[:2, :2] = rot(self.ang[name]) * self.scale[name]
        m[:2, 2] = self.pos[name]
        return m if parent is None else self.matrix(parent) @ m

    def matrices(self):
        out = {}
        for name, (parent, _, _) in self.rig.bones.items():   # parents come first
            m = np.eye(3)
            m[:2, :2] = rot(self.ang[name]) * self.scale[name]
            m[:2, 2] = self.pos[name]
            out[name] = m if parent is None else out[parent] @ m
        return out

    def position(self, name):
        return self.matrix(name)[:2, 2]

    def world_z(self, name):
        m = self.matrix(name)
        return math.degrees(math.atan2(m[1, 0], m[0, 0]))

    def turn(self, name, deg):
        self.ang[name] += deg   # RotateAround its own position


class Clip:
    """Curves with a key every seconds / keys, the first and the last alike (a loop)."""

    def __init__(self, seconds, keys):
        self.T, self.keys = seconds, keys
        self.rot, self.scale, self.pos, self.report = {}, {}, {}, ""
        self.speed, self.sign, self.ground = 0.0, 1.0, None

    def pose(self, rig, t):
        p = Pose(rig)
        x = (t / self.T) % 1.0 * self.keys
        for name, v in self.rot.items():
            p.ang[name] = hermite(v, x)
        for name, (sx, sy) in self.scale.items():
            p.scale[name] = np.array([hermite(sx, x), hermite(sy, x)])
        for name, (vx, vy) in self.pos.items():
            p.pos[name] = np.array([hermite(vx, x), hermite(vy, x)])
        return p


def slopes(v):
    """Unity's ClampedAuto tangents (per key step): the mean of the two sides, none where the curve turns, never more
    than three times the gentler side; flat at both ends of the clip."""
    v = np.asarray(v, float)
    d = np.diff(v)
    m = np.zeros(len(v))
    a, b = d[:-1], d[1:]
    lim = 3 * np.minimum(np.abs(a), np.abs(b))
    m[1:-1] = np.where(a * b <= 0, 0, np.clip((a + b) / 2, -lim, lim))
    return m


_slopes = {}


def hermite(v, x):
    k = min(int(x), len(v) - 2)
    s = x - k
    key = id(v)
    if key not in _slopes or _slopes[key][0] is not v:
        _slopes[key] = (v, slopes(v))
    m = _slopes[key][1]
    s2, s3 = s * s, s * s * s
    return ((2 * s3 - 3 * s2 + 1) * v[k] + (s3 - 2 * s2 + s) * m[k] + (3 * s2 - 2 * s3) * v[k + 1] + (s3 - s2) * m[k + 1])


# ---------------------------------------------------------------- the builder's two animations

class Values:
    def __init__(self, d):
        self.d = d

    def all(self, k):
        return self.d.get(k, [])

    def s(self, k, default=""):
        return self.d[k][0] if k in self.d else default

    def f(self, k, default):
        return float(self.d[k][0]) if k in self.d else default

    def fs(self, k, *default):
        return [float(v) for v in self.d[k][0].split(",")] if k in self.d else list(default)


def parts(line):
    return [x.strip() for x in line.split(",")]


def periodic(keys, u):
    """Periodic Catmull-Rom through (u, value) keys on [0, 1)."""
    n = len(keys)
    u = u % 1.0
    i = max((k for k in range(n) if keys[k][0] <= u), default=n - 1)
    k0, k1, k2, k3 = keys[(i - 1) % n], keys[i], keys[(i + 1) % n], keys[(i + 2) % n]
    u1, u2 = k1[0], k2[0] + 1 if k2[0] <= k1[0] else k2[0]
    uu = u + 1 if u < u1 else u
    t = (uu - u1) / (u2 - u1)
    t2, t3 = t * t, t * t * t
    return 0.5 * (2 * k1[1] + (-k0[1] + k2[1]) * t + (2 * k0[1] - 5 * k1[1] + 4 * k2[1] - k3[1]) * t2
                  + (-k0[1] + 3 * k1[1] - 3 * k2[1] + k3[1]) * t3)


def two_bones(l1, l2, d, eps):
    d = clamp(d, abs(l1 - l2) + eps, l1 + l2 - eps)
    a = math.degrees(math.acos(clamp((l1 * l1 + d * d - l2 * l2) / (2 * l1 * d), -1, 1)))
    bend = 180 - math.degrees(math.acos(clamp((l1 * l1 + l2 * l2 - d * d) / (2 * l1 * l2), -1, 1)))
    return d, a, bend


def walk_contact(spec, rig):
    """AnimBuilder.WalkContact, line by line, in canvas pixels (1 unit = ppu pixels)."""
    v = Values(spec)
    T, ppu, sign = v.f("seconds", 2), v.f("ppu", 100), -1 if v.s("facing", "right") == "left" else 1
    keys = int(v.f("keys", 48))
    lift, rise_max = v.f("lift", 50), v.f("rise", 20)
    peak, fall = clamp(v.f("lift_peak", 0.5), 0.1, 0.9), max(v.f("lift_fall", 1), 0.1)
    heel_off, hold = clamp(v.f("heel_off", 0.38), 0.18, 0.48), clamp(v.f("hold", 0.42), 0.2, 0.5)
    smooth_step = v.s("step") == "smooth"
    straight, soft = clamp(v.f("straight", 0.995), 0.9, 0.999), max(v.f("soft", 0), 0)
    stance, eps = 0.5, 1e-4 * ppu
    root = v.s("root")
    p0 = Pose(rig)

    def point(xy):
        if xy.startswith("@"):
            return rig.points[xy[1:]].copy()
        x, y = xy.split(":")
        return np.array([float(x), rig.H - float(y)])

    def sole_angle(heel, ball):
        return math.degrees(math.atan2(ball[1] - heel[1], sign * (ball[0] - heel[0])))

    legs = []
    for line in v.all("leg"):
        f = line.split(",")
        pts = [point(x) for x in f[3].split()]
        th, sh, ft = (x.strip() for x in f[:3])
        hip, knee, ankle = p0.position(th), p0.position(sh), p0.position(ft)
        legs.append(dict(thigh=th, shin=sh, foot=ft, offsets=[q - ankle for q in pts], hip=hip, ankle=ankle,
                         foot_z=p0.world_z(ft), sole=sole_angle(pts[0], pts[1]), ground=min(q[1] for q in pts),
                         l1=np.linalg.norm(knee - hip), l2=np.linalg.norm(ankle - knee)))
    assert len(legs) == 2, "walk needs two leg= lines: the front (landing) leg, then the back one"
    if v.s("ground") == "same":
        g = min(legs[0]["ground"], legs[1]["ground"])
        legs[0]["ground"], legs[1]["ground"] = g, g + v.f("ground_back", 0)
    front_reach = sign * (legs[0]["ankle"][0] - legs[0]["hip"][0])
    back_reach = sign * (legs[1]["hip"][0] - legs[1]["ankle"][0]) + v.f("back", 0)
    stride = front_reach + back_reach

    def front(i):
        return legs[i]["hip"][0] + sign * front_reach

    def back(i):
        return legs[i]["hip"][0] - sign * back_reach

    s0, s1 = legs[0]["sole"], legs[1]["sole"]
    roll = [(0, s0), (0.09, s0 * 0.3), (0.17, 0), (heel_off, 0), (0.5, s1), (0.6, s1 - 15), (0.76, -6), (0.9, s0 * 0.6)]

    def sole(u):
        return periodic(roll, u)

    def ankle_y(i, s):
        q = rot(sign * (s - legs[i]["sole"]))
        return legs[i]["ground"] - min((q @ o)[1] for o in legs[i]["offsets"])

    def lerp(a, b, t):
        return a + (b - a) * clamp(t, 0, 1)

    def target(i, u):
        if u < stance:
            return np.array([lerp(front(i), back(i), u / stance), ankle_y(i, sole(u))])
        w = (u - stance) / (1 - stance)
        e = w * w * (3 - 2 * w)
        y0, y1 = ankle_y(i, sole(stance)), ankle_y(i, sole(0))
        wl = 0.5 * w / peak if w < peak else 0.5 + 0.5 * (w - peak) / (1 - peak)
        up = math.sin(math.pi * wl)
        if w > peak:
            up = max(up, 0) ** fall
        if smooth_step:
            h = w * (-4 * w * w + 6 * w - 1)
            sn = max(math.sin(math.pi * wl), 0)
            up = sn ** (2 * fall) if w > peak else sn * sn
            return np.array([back(i) + (front(i) - back(i)) * h, lerp(y0, y1, e) + lift * up])
        return np.array([lerp(back(i), front(i), e), lerp(y0, y1, w) + lift * up])

    # the body's height at each moment
    def height(phi):
        h = rise_max
        for i in range(2):
            u = (phi + i * 0.5) % 1.0
            if u > hold:
                continue
            a = target(i, u)
            L = straight * (legs[i]["l1"] + legs[i]["l2"])
            dx = a[0] - legs[i]["hip"][0]
            h = min(h, math.sqrt(max(L * L - dx * dx, 0)) - (legs[i]["hip"][1] - a[1]))
        return h

    heights = np.array([min(height(k / keys), height(k / keys + 0.5)) for k in range(keys)])
    wave = np.array([0.5 - 0.5 * math.cos(4 * math.pi * k / keys) for k in range(keys)])
    best_a, best_c, best_mean, a = 0.0, heights.min(), -1e18, 0.0
    while a <= rise_max + 1e-5 * ppu:
        c = (heights - a * wave).min()
        if c + a / 2 > best_mean:
            best_mean, best_a, best_c = c + a / 2, a, c
        a += 0.5
    smooth, rise = best_c + best_a * wave, best_a
    if v.s("path") == "hug":
        lim, held = np.minimum(heights, rise_max), heights < rise_max - 1e-5 * ppu
        for k in range(keys):
            if held[k] or not held.any():
                continue
            a0, b0 = k, k
            while not held[a0 % keys]:
                a0 -= 1
            while not held[b0 % keys]:
                b0 += 1
            lim[k] = lerp(lim[a0 % keys], lim[b0 % keys], (k - a0) / (b0 - a0))

        def hug(cap):
            p = cap.copy()
            for _ in range(keys // 6):
                p = np.minimum(cap, (np.roll(p, 1) + p + np.roll(p, -1)) / 3)
            return p

        p = hug(lim)
        bob = v.f("bob", 0)
        if bob > 0:
            p = hug(np.minimum(lim, p.min() + bob))
        smooth, rise = p, p.max() - p.min()

    swings = [(f[0], f[1], float(f[2]) if len(f) > 2 else 0.0) for f in map(parts, v.all("swing"))]
    wobbles = [(f[0], sign * float(f[1]), float(f[2]), n) for key, n in (("wobble", 1), ("wobble2", 2), ("wobble3", 3))
               for f in map(parts, v.all(key))]
    wobbles += [(f[0], sign * float(f[1]), 0.0, 0) for f in map(parts, v.all("tilt"))]
    follows = [(f[0], f[1], float(f[2]), float(f[3])) for f in map(parts, v.all("follow"))]
    turned = list(dict.fromkeys([b for g in legs for b in (g["thigh"], g["shin"], g["foot"])] + [b for s in swings for b in s[:2]]
                                + [w[0] for w in wobbles] + [f[0] for f in follows]))
    base = {b: p0.ang[b] for b in turned}
    clip = Clip(T, keys)
    curves = {b: np.zeros(keys + 1) for b in turned}
    pos_y = np.zeros(keys + 1)
    bends, slide = np.zeros((2, keys + 1)), []
    miss = land = mid = push = reach_max = 0.0
    soles_at = np.zeros((2, keys + 1, 3, 2))
    for k in range(keys + 1):
        phi = k / keys
        p = Pose(rig)
        p.pos[root] = p0.pos[root] + np.array([0, smooth[k % keys]])
        pos_y[k] = p.pos[root][1]
        for near, far, lag in swings:
            half = delta(base[far], base[near]) / 2
            c = math.cos(2 * math.pi * (phi - lag)) - 1
            p.ang[near] = base[near] + half * c
            p.ang[far] = base[far] - half * c
        for b, amp, phase, n in wobbles:
            p.ang[b] += amp if n == 0 else amp * math.sin(2 * math.pi * n * (phi - phase))
        for i, g in enumerate(legs):
            u = (phi + i * 0.5) % 1.0
            tg, hip = target(i, u), p.position(g["thigh"])
            reach = np.linalg.norm(tg - hip)
            reach_max = max(reach_max, reach / (g["l1"] + g["l2"]))
            d, d_soft = reach, g["l1"] + g["l2"] - soft
            if soft > 0 and d > d_soft:
                d = d_soft + soft * (1 - math.exp(-(d - d_soft) / soft))
            d, a, bend = two_bones(g["l1"], g["l2"], d, eps)
            if abs(u) < 1e-3:
                land = max(land, bend)
            if abs(u - 0.25) < 1e-3:
                mid = max(mid, bend)
            if abs(u - stance) < 1e-3:
                push = max(push, bend)
            bends[i, k] = bend
            if u < stance:
                miss = max(miss, reach - d)
            knee = hip + rot(sign * a) @ ((tg - hip) / reach) * g["l1"]
            p.turn(g["thigh"], signed(p.position(g["shin"]) - hip, knee - hip))
            shin = p.position(g["shin"])
            p.turn(g["shin"], signed(p.position(g["foot"]) - shin, tg - shin))
            p.turn(g["foot"], delta(p.world_z(g["foot"]), g["foot_z"] + sign * (sole(u) - g["sole"])))
            turn, at = rot(p.world_z(g["foot"]) - g["foot_z"]), p.position(g["foot"])
            soles_at[i, k] = [at + turn @ o for o in g["offsets"]]
            if 0.2 < u < 0.36:
                slide.append((i, phi * T, soles_at[i, k][1][0]))
        for b in turned:
            curves[b][k] = base[b] + delta(base[b], p.ang[b])
    for b, thigh, scale, lag in follows:
        n = int(math.floor(lag * keys + 0.5)) if (lag * keys) % 1 != 0.5 else int(2 * round(lag * keys / 2))
        th = curves[thigh]
        curves[b] = np.array([curves[b][k] + scale * (th[(k - n) % keys] - base[thigh]) for k in range(keys + 1)])
    clip.rot = curves
    clip.pos[root] = (np.full(keys + 1, p0.pos[root][0]), pos_y)
    speed = stride / (stance * T)
    jerk, jerk_at = 0.0, 0.0
    for i in range(2):
        for k in range(keys):
            j = abs(bends[i, (k + 1) % keys] - 2 * bends[i, k] + bends[i, (k - 1) % keys])
            if j > jerk:
                jerk, jerk_at = j, (k / keys + i * 0.5) % 1
    slip = 0.0
    for i in range(2):
        xs = [x + sign * speed * t for leg, t, x in slide if leg == i]
        slip = max(slip, max(xs) - min(xs)) if xs else slip
    low = min((soles_at[i, k, :, 1].min() - legs[i]["ground"]) for i in range(2) for k in range(keys))
    clip.speed, clip.sign, clip.ground = speed, sign, min(g["ground"] for g in legs)
    clip.legs, clip.bends, clip.soles, clip.body = legs, bends, soles_at, smooth
    clip.report = (
        f"walk: {T:g}s, stride {stride:.0f} px, speed {speed / ppu:.3f} units/s, {2 / T:.2f} steps/s, body rises {rise:.1f} px "
        f"(from {smooth.min():.1f} to {smooth.max():.1f} px off the drawing), longest reach {reach_max * 100:.0f}% of the leg, planted "
        f"ball slides {slip:.1f} px; heel strike {s0:.0f}°, push-off {s1:.0f}°; knee bent {land:.0f}° at landing, {mid:.0f}° at "
        f"mid-stance, {push:.0f}° at push-off, at most {bends.max():.0f}°; planted foot off its spot by up to {miss:.1f} px; knee jerk "
        f"{jerk:.1f}° (at {jerk_at:.2f} of its leg's loop); lowest sole {low:.1f} px from its ground line; the legs: front "
        f"{legs[0]['l1'] + legs[0]['l2']:.0f} px, back {legs[1]['l1'] + legs[1]['l2']:.0f} px")
    return clip


def idle(spec, rig):
    """AnimBuilder.Idle, in canvas pixels."""
    v = Values(spec)
    T, sign = v.f("seconds", 2.4), -1 if v.s("facing", "right") == "left" else 1
    keys, eps = int(v.f("keys", 24)), 1e-4 * v.f("ppu", 100)

    def wave(phi, phase):
        return math.sin(2 * math.pi * (phi - phase))

    def breath(phi, phase):
        return 0.5 - 0.5 * math.cos(2 * math.pi * (phi - phase))

    wob = [(f[0], sign * float(f[1]), float(f[2]), len(f) > 3 and f[3] == "one", n)
           for key, n in (("wobble", 1), ("wobble2", 2)) for f in map(parts, v.all(key))]
    bre = [(f[0], float(f[1]), float(f[2]), float(f[3]) if len(f) > 3 else 0.0) for f in map(parts, v.all("breathe"))]
    root = v.s("root")
    bob, sway = v.fs("bob", 0, 0), v.fs("sway", 0, 0)
    plants = [parts(x) for x in v.all("plant")]
    arms = [parts(x) for x in v.all("reach")]
    turned = list(dict.fromkeys([w[0] for w in wob] + [b for f in plants for b in f[:3]] + [b for f in arms for b in f[:3]]))
    p0 = Pose(rig)
    base = {b: p0.ang[b] for b in turned}
    legs = []
    for f in plants:
        hip, knee, ankle = (p0.position(b) for b in f[:3])
        side = f[3] if len(f) > 3 else ""
        bend = -sign if side == "back" else sign if side == "forward" else (1 if signed(ankle - hip, knee - hip) >= 0 else -1)
        legs.append((f, ankle, p0.world_z(f[2]), bend, np.linalg.norm(knee - hip), np.linalg.norm(ankle - knee)))
    arm_rest = []
    for f in arms:
        sh, el, wr = (p0.position(b) for b in f[:3])
        arm_rest.append((1 if signed(wr - sh, el - sh) >= 0 else -1, np.linalg.norm(el - sh), np.linalg.norm(wr - el)))
    clip = Clip(T, keys)
    curves = {b: np.zeros(keys + 1) for b in turned}
    scales = {b[0]: (np.zeros(keys + 1), np.zeros(keys + 1)) for b in bre}
    px, py = np.zeros(keys + 1), np.zeros(keys + 1)
    bends, reach_max = np.zeros((max(len(legs), 1), keys + 1)), 0.0

    def limb(p, f, tg, bend, l1, l2):
        hip = p.position(f[0])
        d, a, kink = two_bones(l1, l2, np.linalg.norm(tg - hip), eps)
        knee = hip + rot(bend * a) @ ((tg - hip) / np.linalg.norm(tg - hip)) * l1
        p.turn(f[0], signed(p.position(f[1]) - hip, knee - hip))
        mid = p.position(f[1])
        p.turn(f[1], signed(p.position(f[2]) - mid, tg - mid))
        return kink

    for k in range(keys + 1):
        phi = k / keys
        p = Pose(rig)
        for b, amp, phase, one, n in wob:
            p.ang[b] += amp * (breath(phi * n, phase) if one else wave(phi * n, phase))
        for b, along, across, phase in bre:
            s = breath(phi, phase)
            p.scale[b] = np.array([1 + along * s, 1 + across * s])
            scales[b][0][k], scales[b][1][k] = p.scale[b]
        if root:
            p.pos[root] = p0.pos[root] + np.array([sign * sway[0] * breath(phi, sway[1]), -bob[0] * breath(phi, bob[1])])
            px[k], py[k] = p.pos[root]
        for i, (f, ankle, z, bend, l1, l2) in enumerate(legs):
            reach_max = max(reach_max, np.linalg.norm(ankle - p.position(f[0])) / (l1 + l2))
            bends[i, k] = limb(p, f, ankle, bend, l1, l2)
            p.turn(f[2], delta(p.world_z(f[2]), z))
        for f, (bend, l1, l2) in zip(arms, arm_rest):
            z = p.world_z(f[2])
            tg = p.position(f[2]) + np.array([sign * float(f[3]), -float(f[4])]) * wave(phi, float(f[5]) if len(f) > 5 else 0)
            limb(p, f, tg, bend, l1, l2)
            p.turn(f[2], delta(p.world_z(f[2]), z))
        for b in turned:
            curves[b][k] = base[b] + delta(base[b], p.ang[b])
    clip.rot, clip.scale = curves, scales
    if root:
        clip.pos[root] = (px, py)
    clip.bends = bends
    clip.report = (f"standing: {T:g}s, {len(wob)} wobbles, {len(bre)} breathing, {len(legs)} planted legs, longest reach "
                   f"{reach_max * 100:.0f}% of the leg, knees bend by "
                   + ", ".join(f"{b.max() - b.min():.1f}°" for b in bends[:len(legs)]))
    return clip


def make(spec_path, rig_path=None):
    spec = read_spec(spec_path)
    rig = Rig(rig_path or spec["rig"][0])
    walk = "leg" in spec
    clip = (walk_contact if walk else idle)(spec, rig)
    clip.ppu = float(spec.get("ppu", ["100"])[0])
    return spec, rig, clip


# ---------------------------------------------------------------- drawing

class Drawing:
    """The pieces as textures, shrunk once to the size they are shown at (as the mipmaps do)."""

    def __init__(self, rig, pieces_dir, scale, over=2):
        self.rig, self.scale, self.over = rig, scale, over
        self.k = scale * over                       # canvas pixel -> texture and oversampled output pixel
        self.tex = {}
        for name, left, top, right, bottom in rig.layers:
            a = np.array(Image.open(os.path.join(pieces_dir, name + ".png")).convert("RGBA")).astype(np.float32) / 255
            a[..., :3] *= a[..., 3:4]
            f = min(1.0, self.k)
            w, h = max(1, round(a.shape[1] * f)), max(1, round(a.shape[0] * f))
            if f < 1:
                a = cv2.resize(a, (w, h), interpolation=cv2.INTER_AREA)
            self.tex[name] = (np.pad(a, ((2, 2), (2, 2), (0, 0))), w / (right - left), h / (bottom - top))

    def draw(self, pose, box, hide=()):
        """Premultiplied RGBA of the pose, for a box of the canvas (x0, y0, x1, y1; y down, may go past its edges)."""
        x0, y0, x1, y1 = box
        W, H = int(round((x1 - x0) * self.scale)) * self.over, int(round((y1 - y0) * self.scale)) * self.over
        out = np.zeros((H, W, 4), np.float32)
        mats = pose.matrices()
        for name, left, top, right, bottom in self.rig.layers:
            if name in hide:
                continue
            m = self.rig.meshes[name]
            skin = np.stack([(mats[b] @ self.rig.bind[b])[:2] for b in m["bones"]])
            v = np.column_stack([m["v"][:, 0] + left, m["v"][:, 1] + self.rig.H - bottom, np.ones(len(m["v"]))])
            moved = np.einsum("nk,nkij,nj->ni", m["w"], skin[m["i"]], v)
            at = np.column_stack([(moved[:, 0] - x0) * self.k, (self.rig.H - moved[:, 1] - y0) * self.k])
            tex, sx, sy = self.tex[name]
            uv = np.column_stack([m["v"][:, 0] * sx + 2, (bottom - top - m["v"][:, 1]) * sy + 2])
            self._mesh(out, tex, at, uv, m["t"])
        if self.over > 1:
            out = cv2.resize(out, (W // self.over, H // self.over), interpolation=cv2.INTER_AREA)
        return out

    @staticmethod
    def _mesh(out, tex, at, uv, tris):
        """Draws the triangles in their order, each over the ones before (a bent limb folds over itself)."""
        H, W = out.shape[:2]
        P = at[tris]
        Q = uv[tris]
        x0 = np.clip(np.ceil(P[..., 0].min(1) - 0.5), 0, W).astype(int)
        x1 = np.clip(np.floor(P[..., 0].max(1) - 0.5), -1, W - 1).astype(int)
        y0 = np.clip(np.ceil(P[..., 1].min(1) - 0.5), 0, H).astype(int)
        y1 = np.clip(np.floor(P[..., 1].max(1) - 0.5), -1, H - 1).astype(int)
        area = (P[:, 1, 0] - P[:, 0, 0]) * (P[:, 2, 1] - P[:, 0, 1]) - (P[:, 1, 1] - P[:, 0, 1]) * (P[:, 2, 0] - P[:, 0, 0])
        ok = (x1 >= x0) & (y1 >= y0) & (np.abs(area) > 1e-9)
        if not ok.any():
            return
        P, Q, x0, x1, y0, y1, area = P[ok], Q[ok], x0[ok], x1[ok], y0[ok], y1[ok], area[ok]
        bw, bh = x1 - x0 + 1, y1 - y0 + 1
        n = bw * bh
        t = np.repeat(np.arange(len(n)), n)
        o = np.arange(n.sum()) - np.repeat(np.cumsum(n) - n, n)
        px, py = x0[t] + o % bw[t], y0[t] + o // bw[t]
        cx, cy = px + 0.5, py + 0.5
        s = np.sign(area)[t]
        w = []
        inside = np.ones(len(t), bool)
        for a, b in ((1, 2), (2, 0), (0, 1)):
            ax, ay, bx, by = P[t, a, 0], P[t, a, 1], P[t, b, 0], P[t, b, 1]
            e = ((bx - ax) * (cy - ay) - (by - ay) * (cx - ax)) * s
            dx, dy = (bx - ax) * s, (by - ay) * s
            inside &= (e > 0) | ((e == 0) & ((dy < 0) | ((dy == 0) & (dx > 0))))
            w.append(e)
        t, px, py = t[inside], px[inside], py[inside]
        w = np.stack([e[inside] for e in w], 1) / np.abs(area[t])[:, None]
        u = np.einsum("nk,nkj->nj", w, Q[t])
        q = py * W + px
        order = np.argsort(q, kind="stable")
        qs = q[order]
        first = np.r_[True, qs[1:] != qs[:-1]]
        idx = np.arange(len(qs))
        rank = idx - np.maximum.accumulate(np.where(first, idx, 0))
        if len(qs) == 0:
            return
        bx0, bx1, by0, by1 = px.min(), px.max() + 1, py.min(), py.max() + 1
        roi = out[by0:by1, bx0:bx1]
        for r in range(rank.max() + 1):
            sel = order[rank == r]
            mx = np.full(roi.shape[:2], -9.0, np.float32)
            my = np.full(roi.shape[:2], -9.0, np.float32)
            mx[py[sel] - by0, px[sel] - bx0] = u[sel, 0] - 0.5
            my[py[sel] - by0, px[sel] - bx0] = u[sel, 1] - 0.5
            c = cv2.remap(tex, mx, my, cv2.INTER_LINEAR, borderMode=cv2.BORDER_CONSTANT, borderValue=(0, 0, 0, 0))
            roi[:] = c + roi * (1 - c[..., 3:4])


def reach_box(rig, clip, margin=24):
    """The box of the canvas the loop needs, from the moved vertices over a few poses."""
    lo, hi = np.array([1e9, 1e9]), np.array([-1e9, -1e9])
    for k in range(12):
        mats = clip.pose(rig, clip.T * k / 12).matrices()
        for name, left, top, right, bottom in rig.layers:
            m = rig.meshes[name]
            skin = np.stack([(mats[b] @ rig.bind[b])[:2] for b in m["bones"]])
            v = np.column_stack([m["v"][:, 0] + left, m["v"][:, 1] + rig.H - bottom, np.ones(len(m["v"]))])
            p = np.einsum("nk,nkij,nj->ni", m["w"], skin[m["i"]], v)
            p[:, 1] = rig.H - p[:, 1]
            lo, hi = np.minimum(lo, p.min(0)), np.maximum(hi, p.max(0))
    return [int(lo[0]) - margin, int(lo[1]) - margin, int(hi[0]) + margin, int(hi[1]) + margin]


def colour(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], np.float32) / 255


def over_colour(img, c):
    return img[..., :3] + c * (1 - img[..., 3:4])


def to_image(a):
    return Image.fromarray((np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8))


def font(n):
    try:
        return ImageFont.truetype("arial.ttf", n)
    except OSError:
        return ImageFont.load_default()


def marks(im, rig, clip, pose, box, scale, t, bones, ground):
    d = ImageDraw.Draw(im)

    def at(p):
        return ((p[0] - box[0]) * scale, (rig.H - p[1] - box[1]) * scale)

    if ground and clip.ground is not None:
        x0, y = 0, at((0, clip.ground))[1]
        d.line([(0, y), (im.width, y)], fill=(235, 225, 200), width=1)
        step = 100.0
        shift = (-clip.sign * clip.speed * t) % step
        x = math.floor(box[0] / step) * step + shift - step
        while x < box[2] + step:
            px = at((x, 0))[0]
            d.line([(px, y), (px, y + 10)], fill=(235, 225, 200), width=2)
            x += step
    if bones:
        mats = pose.matrices()
        for name, (_, h, tl) in rig.bones.items():
            a = (mats[name] @ rig.bind[name])[:2]
            p, q = at(a @ [*h, 1]), at(a @ [*tl, 1])
            d.line([p, q], fill=(255, 255, 255), width=2)
            d.ellipse([p[0] - 3, p[1] - 3, p[0] + 3, p[1] + 3], fill=(255, 220, 60))
    return im


def frames(args, count):
    spec, rig, clip = make(args.spec, args.rig)
    box = [int(x) for x in args.zoom.split(",")] if args.zoom else reach_box(rig, clip)
    dr = Drawing(rig, args.pieces, args.scara)
    bg = None if args.fundal == "none" else colour(args.fundal)
    out = []
    for k in range(count):
        t = clip.T * ((k / count + args.faza) % 1)
        pose = clip.pose(rig, t)
        a = dr.draw(pose, box)
        if bg is None:
            al = np.maximum(a[..., 3:4], 1e-6)
            out.append(to_image(np.concatenate([a[..., :3] / al, a[..., 3:4]], 2)))
        else:
            out.append(marks(to_image(over_colour(a, bg)), rig, clip, pose, box, args.scara, t, args.oase, args.sol))
    return clip, out


def joints(args):
    """Each joint where its bone is turned the most each way from the drawing (against the bone it hangs from)."""
    _, rig, clip = make(args.spec, args.rig)
    dr = Drawing(rig, args.pieces, args.scara)
    out, r, n = [], args.raza, 96
    for name in args.os.split(",") if args.os else clip.rot:
        turned = [delta(rig.rest[name][1], clip.pose(rig, clip.T * k / n).ang[name]) for k in range(n)]
        lo, hi = int(np.argmin(turned)), int(np.argmax(turned))
        if turned[hi] - turned[lo] < args.peste:
            continue
        for k in (lo, hi):
            pose = clip.pose(rig, clip.T * k / n)
            x, y = pose.position(name)
            box = [int(round(v)) for v in (x - r, rig.H - y - r, x + r, rig.H - y + r)]
            im = to_image(over_colour(dr.draw(pose, box), colour(args.fundal)))
            d = ImageDraw.Draw(im)
            d.text((6, 4), f"{name}  {turned[k]:+.0f}°  la {k / n:.2f}", fill=(255, 255, 255), font=font(15), stroke_width=2,
                   stroke_fill=(40, 40, 40))
            d.rectangle([0, 0, im.width - 1, im.height - 1], outline=(96, 96, 96))
            out.append(im)
    return clip, out


# ---------------------------------------------------------------- the road's picture

def lin(c):
    c = np.asarray(c, np.float32)
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).astype(np.float32)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055).astype(np.float32)


class Canvas:
    """A picture for a night with torches, in linear space. Whatever is painted on it is already lit by the general light,
    as on a plain array (`seen`); what a torch can reach is kept once more by itself (`near`)."""

    def __init__(self, h, w):
        self.seen, self.near = (np.zeros((h, w, 3), np.float32) for _ in range(2))
        self.shape = self.seen.shape

    def lit(self, light, torches):
        """The picture with the torches' light too: theirs is added to the general one."""
        return self.seen + self.near / np.maximum(light, 1e-6) * sum(t.light(*self.shape[:2]) for t in torches)


def over(img, at, c, far=False):
    """A premultiplied picture over what stands at these rows and columns, of a plain array or of a Canvas; far: no torch
    reaches it, so there it only covers."""
    if isinstance(img, Canvas):
        img.near[at] = (0 if far else c[..., :3]) + img.near[at] * (1 - c[..., 3:4])
        img = img.seen
    img[at] = c[..., :3] + img[at] * (1 - c[..., 3:4])


class Road:
    """A FundalBuilder scene as its camera sees it: 1080 px high, the layers coloured by a moment of the day. A layer is
    (order, premultiplied linear picture lit by the general light, y, parallax factor)."""

    def __init__(self, path, moment=1, camera=None):
        s = {}
        for raw in open(path, encoding="utf-8-sig"):
            line = raw.strip()
            cut = 0 if line.startswith("#") else line.find(" # ")
            if cut >= 0:
                line = line[:cut].strip()
            if "=" in line:
                k, val = line.split("=", 1)
                s.setdefault(k.strip(), []).append(val.strip())
        self.size, self.cam_y = camera or (float(s["camera_size"][0]), float(s["camera_y"][0]))
        self.k, self.W, self.H = 1080 / (2 * self.size), 1920, 1080
        m = [x.split("|") for x in read_moments(s["moments"][0])] if "moments" in s else None
        self.light, self.torches = np.ones(3, np.float32), 0.0
        cols = None
        if m:
            f = [x.strip() for x in m[moment - 1]]
            # the colour of a 2D light goes to the shader as it is, not brought to linear space like a sprite's (measured on the
            # game's captures, by night and at noon)
            self.light = colour(f[1]) * float(f[2])
            self.torches = float(f[4]) if len(f) > 4 else 0.0
            cols = [colour(c) for c in f[3].split()]
        self.layers = []
        self.far = set()   # the orders of the layers on the sorting layer "Fundal", where no torch reaches
        for i, line in enumerate(s["layer"]):
            f = [x.strip() for x in line.split("|")]
            ppu, y, factor, order = float(f[2]), float(f[3]), float(f[4]), int(f[5])
            a = np.array(Image.open(f[1]).convert("RGBA")).astype(np.float32) / 255
            r = self.k / ppu
            w, h = max(1, round(a.shape[1] * r)), max(1, round(a.shape[0] * r))
            a[..., :3] = lin(a[..., :3]) * a[..., 3:4]
            a = cv2.resize(a, (w, h), interpolation=cv2.INTER_AREA if r < 1 else cv2.INTER_LINEAR)
            a[..., :3] *= (lin(cols[i]) if cols else 1) * self.light
            self.layers.append((order, a, y, factor))
            if f[6:7] == ["Fundal"]:
                self.far.add(order)
        self.layers.sort(key=lambda x: x[0])

    def paint(self, out, below, cam):
        for order, a, y, factor in self.layers:
            if (order < 0) != below:
                continue
            h, w = a.shape[:2]
            top = int(round((self.cam_y + self.size - y) * self.k)) - h
            off = int(round(cam * (1 - factor) * self.k - self.W / 2 + w / 2)) % w
            row = np.concatenate([a] * (self.W // w + 2), 1)[:, off:off + self.W]
            y0, y1 = max(top, 0), min(top + h, self.H)
            if y1 > y0:
                over(out, np.s_[y0:y1], row[y0 - top:y1 - top], order in self.far)


def point_light(h, w, at, k, rgb, strength, inner, outer):
    """What a round 2D light of URP adds to the general light over a screen of h x w pixels, k of them a unit, from the
    pixel `at`: all of it up to the inner radius, none past the outer one, between them a ramp seen through URP's sRGB
    picture of the fall-off (half way there is only a fifth left). Its colour goes as it is, like the general light's.
    Measured on the game's captures: 3.49, 2.17, 1.02 for the torch's 3.5 x (1, 0.62, 0.3)."""
    yy, xx = np.mgrid[:h, :w].astype(np.float32) + 0.5
    d = np.hypot(xx - at[0], yy - at[1]) / k
    return lin(np.clip((outer - d) / (outer - inner), 0, 1))[..., None] * np.array(rgb, np.float32) * strength


class Torch:
    """The torch in a fist, as Assets/Scripts/Lumina/Torta.cs holds it: the open hand hidden (its bone shrunk to nothing),
    the painted stick through the grip, turned with the hand, the fist over it; the light at its top. Its numbers are those
    of Torta.prefab; FLICKER is the middle of its flickering. Lengths are in units, angles in degrees, + = anticlockwise."""
    STICK, LENGTH, UNDER = "Assets/Art/Efecte/Torta.png", 2.4, 0.25
    COLOUR, STRENGTH, FLICKER, INNER, OUTER = (1, 0.62, 0.3), 3.5, 0.95, 0.5, 4.5

    def __init__(self, path, walks, rig, scale, road):
        drawing = "Mers" if walks else "Odihna"
        hand = next(h for h in (x.split("|") for x in read_spec(path)["hand"]) if h[0].strip() == drawing)
        self.bone = hand[1].strip()
        f = json.load(open(hand[2].strip(), encoding="utf-8"))
        self.rig, self.k, self.angle, self.seed = rig, road.k, f["angle"], sum(map(ord, path))   # (no two flames alike)
        self.grip = np.array([f["grip"][0], rig.H - f["grip"][1], 1.0])
        self.fist = self.shrunk(hand[3].strip(), scale, road.light)
        self.wrist = [(f["head"][0] - f["left"]) * scale, (f["head"][1] - f["top"]) * scale]
        self.stick = self.shrunk(self.STICK, self.LENGTH * self.k / Image.open(self.STICK).height, road.light)
        self.held = [self.stick.shape[1] / 2, self.stick.shape[0] * (1 - self.UNDER)]

    @staticmethod
    def shrunk(path, scale, light):
        a = np.array(Image.open(path).convert("RGBA")).astype(np.float32) / 255
        a[..., :3] = lin(a[..., :3]) * a[..., 3:4] * light
        size = max(1, round(a.shape[1] * scale)), max(1, round(a.shape[0] * scale))
        return cv2.resize(a, size, interpolation=cv2.INTER_AREA if scale < 1 else cv2.INTER_CUBIC)

    def hide_hand(self, pose):
        pose.scale[self.bone] = np.ones(2) * 0.001

    def turned(self, pose):
        return delta(self.rig.world_angle(self.bone), pose.world_z(self.bone))

    def along(self, pose, units, to_screen):
        """A point of the stick's line, so many units above the grip, on the screen; and the stick's own angle."""
        a = math.radians(self.angle + self.turned(pose))
        x, y = to_screen((pose.matrix(self.bone) @ self.rig.bind[self.bone] @ self.grip)[:2])
        return x - math.sin(a) * units * self.k, y - math.cos(a) * units * self.k, a

    def draw(self, img, pose_at, to_screen, speed, t):
        """From back to front, as the prefab sorts them: the halo, the stick, the flame, the fist. pose_at(t): the walker's pose
        (with the hand); to_screen: the drawing's pixels (y up) -> the screen's; speed: units a second."""
        pose, top = pose_at(t), self.LENGTH * (1 - self.UNDER)
        self.light_at = self.along(pose, top + 0.1, to_screen)[:2]
        # the halo: 8 particles a second, wide and faint, which stay with the torch
        x, y, _ = self.along(pose, top + 0.2, to_screen)
        for i in range(math.floor(t * 8), math.floor((t - 0.8) * 8), -1):
            rng = np.random.default_rng([self.seed, 1, 1000 + i])
            u = (t - i / 8) / rng.uniform(0.5, 0.8)
            if u < 1:
                self.dot(img.seen, x, y, rng.uniform(3, 4.2), lin([1, 0.6, 0.25]) * np.interp(u, [0, 0.4, 1], [0, 0.22, 0]))
        x, y, a = self.along(pose, 0, to_screen)
        self.put(img, self.stick, self.held, x, y, math.degrees(a))
        # the flame: 70 a second; each leaves the top of the stick, along it, from where that was then, and the walker goes on
        for i in range(math.floor(t * 70), math.floor((t - 0.8) * 70), -1):
            rng = np.random.default_rng([self.seed, 0, 1000 + i])
            age, life = t - i / 70, rng.uniform(0.45, 0.8)
            u = age / life
            if u >= 1:
                continue
            x, y, a = self.along(pose_at(t - age), top - 0.06 * self.LENGTH, to_screen)
            a += math.radians(rng.uniform(-8, 8))
            out, (dx, dy) = rng.uniform(1.0, 1.8) * age, rng.normal(0, 0.17, 2) * age
            x += (rng.uniform(-0.1, 0.1) - math.sin(a) * out + dx - speed * age) * self.k
            y -= (math.cos(a) * out + dy + 0.49 * age * age) * self.k
            rgb = lin([np.interp(u, [0, 0.4, 1], v) for v in ((1, 1, 0.75), (0.76, 0.48, 0.144), (0.338, 0.09, 0.0225))])
            rgb = rgb * np.interp(u, [0, 0.12, 0.6, 1], [0, 0.9, 0.5, 0])
            self.dot(img.seen, x, y, rng.uniform(1.2, 2) * (1 - 0.75 * u), rgb)
        self.put(img, self.fist, self.wrist, *to_screen(pose.position(self.bone)), self.turned(pose))

    def put(self, img, a, pivot, x, y, turn):
        """A picture with its pivot at (x, y) on the screen, turned."""
        m = cv2.getRotationMatrix2D(pivot, turn, 1)
        r = int(math.hypot(*a.shape[:2])) + 2
        x0, y0 = math.floor(x) - r, math.floor(y) - r
        m[:, 2] += [x - x0 - pivot[0], y - y0 - pivot[1]]
        blit(img, cv2.warpAffine(a, m, (2 * r, 2 * r), flags=cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0)), x0, y0)

    def dot(self, seen, x, y, size, rgb):
        """A particle, added to the picture: Unity's soft round dot (its fall measured on the game's captures)."""
        r = size * self.k / 2
        y0, y1, x0, x1 = (int(clamp(v, 0, n)) for v, n in ((y - r, seen.shape[0]), (y + r + 1, seen.shape[0]),
                                                           (x - r, seen.shape[1]), (x + r + 1, seen.shape[1])))
        yy, xx = np.mgrid[y0:y1, x0:x1]
        seen[y0:y1, x0:x1] += np.clip(1 - np.hypot(xx - x, yy - y) / r, 0, 1)[..., None] ** 4 * rgb

    def light(self, h, w):
        """What it adds to the general light."""
        return point_light(h, w, self.light_at, self.k, self.COLOUR, self.STRENGTH * self.FLICKER, self.INNER, self.OUTER)


def read_moments(path):
    return [ln.strip()[len("moment="):] for ln in open(path, encoding="utf-8-sig") if ln.strip().startswith("moment=")]


def road_frames(args):
    road = Road(args.scena, args.moment, [float(x) for x in args.camera.split(",")] if args.camera else None)
    men = []
    for o in args.om:
        f = [x.strip() for x in o.split("|")]
        spec, rig, clip = make(f[0], f[2] or None)
        size = float(f[6]) if len(f) > 6 else 1.0
        scale = road.k / clip.ppu * size
        dr = Drawing(rig, f[1], scale, 3)
        torch = Torch(f[7], "leg" in spec, rig, scale, road) if len(f) > 7 and f[7] and road.torches > 0 else None
        # as RigBuilder.Combined: the pelvis over the point, the lowest pixel of the drawing on the ground
        root = next(n for n, b in rig.bones.items() if b[0] is None)
        men.append(dict(rig=rig, clip=clip, dr=dr, scale=scale, x=float(f[3]), y=float(f[4]),
                        phase=float(f[5]) if len(f) > 5 and f[5] else 0.0, hip=rig.bones[root][1][0],
                        low=max(b for _, _, _, _, b in rig.layers), box=reach_box(rig, clip), torch=torch))
    men.sort(key=lambda m: -m["y"])
    torches = [m["torch"] for m in men if m["torch"]]
    speed = max([m["clip"].speed / m["clip"].ppu for m in men] or [0])
    out = []
    for n in range(args.cadre):
        t = args.timp + n / args.fps
        cam = speed * t
        img = Canvas(road.H, road.W) if torches else np.zeros((road.H, road.W, 3), np.float32)
        road.paint(img, True, cam)
        for m in men:
            pose_at = lambda s: m["clip"].pose(m["rig"], s + m["phase"] * m["clip"].T)
            pose = pose_at(t)
            if m["torch"]:
                m["torch"].hide_hand(pose)
            a = m["dr"].draw(pose, m["box"])
            a[..., :3] = lin(a[..., :3] / np.maximum(a[..., 3:4], 1e-6)) * a[..., 3:4] * road.light
            px = road.W / 2 + m["x"] * road.k + (m["box"][0] - m["hip"]) * m["scale"]
            py = (road.cam_y + road.size - m["y"]) * road.k + (m["box"][1] - m["low"]) * m["scale"]
            blit(img, a, px, py)
            if m["torch"]:
                m["torch"].draw(img, pose_at, lambda p: (px + (p[0] - m["box"][0]) * m["scale"],
                                                         py + (m["rig"].H - p[1] - m["box"][1]) * m["scale"]), speed, t)
        road.paint(img, False, cam)
        im = to_image(srgb(img.lit(road.light, torches) if torches else img))
        if args.decupaj:
            im = im.crop([int(x) for x in args.decupaj.split(",")])
        if args.latime and im.width != args.latime:
            im = im.resize((args.latime, round(im.height * args.latime / im.width)), Image.LANCZOS)
        out.append(im)
    return out


def blit(img, a, px, py):
    """Draws a premultiplied picture with its corner at a fractional pixel."""
    x, y = math.floor(px), math.floor(py)
    M = np.array([[1, 0, px - x], [0, 1, py - y]], np.float32)
    a = cv2.warpAffine(a, M, (a.shape[1] + 1, a.shape[0] + 1), flags=cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0))
    x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x + a.shape[1], img.shape[1]), min(y + a.shape[0], img.shape[0])
    if x1 > x0 and y1 > y0:
        over(img, np.s_[y0:y1, x0:x1], a[y0 - y:y1 - y, x0 - x:x1 - x])


# ---------------------------------------------------------------- commands

def compare(clip, path):
    """The clip Unity saved from the same files: the largest difference of each bone's curve, key by key."""
    text = open(path, encoding="utf-8").read()
    start = text.index("m_EulerCurves:")
    end = text.index("m_PositionCurves:")
    worst = []
    for block in text[start:end].split("  - curve:")[1:]:
        path_ = re.search(r"\n    path: (.*)", block).group(1).strip()
        bone = path_.split("/")[-1]
        bone = bone if bone in clip.rot else re.sub(r"_1$", "", bone)
        z = np.array([float(x) for x in re.findall(r"value: \{x: [^,]+, y: [^,]+, z: ([^}]+)\}", block)])
        if bone not in clip.rot:
            worst.append((999.0, bone + " (missing here)"))
        elif len(z) != len(clip.rot[bone]):
            worst.append((999.0, f"{bone} ({len(z)} keys, {len(clip.rot[bone])} here)"))
        else:
            worst.append((max(abs(delta(a, b)) for a, b in zip(z, clip.rot[bone])), bone))
    worst.sort(reverse=True)
    pos = text[end:text.index("m_ScaleCurves:")]
    ys = np.array([float(x) for x in re.findall(r"value: \{x: [^,]+, y: ([^,]+), z", pos)])
    root = next(iter(clip.pos), None)
    dy = np.abs((ys - ys[0]) * clip.ppu - (clip.pos[root][1] - clip.pos[root][1][0])).max() if len(ys) and root else 0
    print(f"against {os.path.basename(path)}: {len(worst)} bones, the largest difference {worst[0][0]:.3f}° ({worst[0][1]}), "
          f"the body's height {dy:.2f} px")
    for w, b in worst[1:4]:
        print(f"  then {b} {w:.3f}°")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    p = sub.add_parser("cifre")
    p.add_argument("spec")
    p.add_argument("--rig")
    p.add_argument("--anim")
    for name in ("foaie", "cadre", "gif"):
        p = sub.add_parser(name)
        p.add_argument("spec")
        p.add_argument("pieces")
        p.add_argument("out")
        p.add_argument("--rig")
        p.add_argument("--cadre", type=int, default=24 if name == "gif" else 8)
        p.add_argument("--pe-rand", type=int, default=8)
        p.add_argument("--scara", type=float, default=0.3)
        p.add_argument("--fundal", default="808080")
        p.add_argument("--faza", type=float, default=0)
        p.add_argument("--zoom")
        p.add_argument("--oase", action="store_true")
        p.add_argument("--sol", action="store_true")
        p.add_argument("--etichete", action="store_true")
    p = sub.add_parser("incheieturi")
    p.add_argument("spec")
    p.add_argument("pieces")
    p.add_argument("out")
    p.add_argument("--rig")
    p.add_argument("--os")
    p.add_argument("--raza", type=int, default=130)
    p.add_argument("--peste", type=float, default=3)
    p.add_argument("--scara", type=float, default=1)
    p.add_argument("--pe-rand", type=int, default=8)
    p.add_argument("--fundal", default="808080")
    p = sub.add_parser("drum")
    p.add_argument("scena")
    p.add_argument("out")
    p.add_argument("--om", action="append", default=[])
    p.add_argument("--cadre", type=int, default=1)
    p.add_argument("--fps", type=float, default=15)
    p.add_argument("--moment", type=int, default=1)
    p.add_argument("--timp", type=float, default=0)
    p.add_argument("--camera")
    p.add_argument("--decupaj")
    p.add_argument("--latime", type=int, default=0)
    a = ap.parse_args()
    if a.cmd == "cifre":
        _, _, clip = make(a.spec, a.rig)
        print(clip.report)
        if a.anim:
            compare(clip, a.anim)
        return
    if a.cmd == "drum":
        ims = road_frames(a)
        if a.out.lower().endswith(".gif"):
            save_gif(ims, a.out, 1 / a.fps)
        else:
            sheet(ims, 1, a.out)
        print("saved", a.out, len(ims), "frames", ims[0].size)
        return
    if a.cmd == "incheieturi":
        clip, ims = joints(a)
        if not ims:
            sys.exit("no bone turns that much")
        sheet(ims, a.pe_rand, a.out)
        print("saved", a.out, len(ims), "poses", ims[0].size)
        return
    clip, ims = frames(a, a.cadre)
    if a.cmd == "gif":
        save_gif(ims, a.out, clip.T / a.cadre)
    elif a.cmd == "cadre":
        os.makedirs(a.out, exist_ok=True)
        for i, im in enumerate(ims):
            im.save(os.path.join(a.out, f"cadru_{i:02d}.png"))
    else:
        if a.etichete:
            for i, im in enumerate(ims):
                ImageDraw.Draw(im).text((6, 4), f"{(i / a.cadre + a.faza) % 1:.3f}", fill=(255, 255, 255), font=font(16))
        sheet(ims, a.pe_rand, a.out)
    print("saved", a.out, len(ims), "frames", ims[0].size)
    print(clip.report)


def sheet(ims, per_row, out):
    w, h = ims[0].size
    rows = (len(ims) + per_row - 1) // per_row
    s = Image.new("RGB", (w * min(per_row, len(ims)), h * rows), (128, 128, 128))
    for i, im in enumerate(ims):
        s.paste(im.convert("RGB"), ((i % per_row) * w, (i // per_row) * h))
    s.save(out, **({"quality": 92} if out.lower().endswith((".jpg", ".jpeg")) else {}))


def save_gif(ims, out, step):
    # one palette for all the frames, so the still parts do not shimmer
    strip = Image.new("RGB", (ims[0].width * min(4, len(ims)), ims[0].height))
    for i in range(min(4, len(ims))):
        strip.paste(ims[i * len(ims) // min(4, len(ims))].convert("RGB"), (i * ims[0].width, 0))
    pal = strip.quantize(256, method=Image.Quantize.MEDIANCUT, kmeans=4)
    q = [im.convert("RGB").quantize(palette=pal, dither=Image.Dither.FLOYDSTEINBERG) for im in ims]
    # a GIF counts in hundredths of a second: the rounding is spread, so the loop keeps its length
    ends = [round((i + 1) * step * 100) for i in range(len(ims))]
    q[0].save(out, save_all=True, append_images=q[1:], duration=[10 * (e - s) for e, s in zip(ends, [0] + ends[:-1])], loop=0,
              disposal=1, optimize=False)


if __name__ == "__main__":
    main()
