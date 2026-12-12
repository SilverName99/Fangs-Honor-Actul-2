"""Meshes and bone weights for the pieces made by rig_cut.py, written as one text file for Unity's RigBuilder.

Rigid pieces (one bone) get a quad. Soft pieces (a chain of bones) get a grid mesh over their visible pixels
and weights that pass smoothly from one bone to the next across a band around each joint. Optional "blends"
pull vertices near a point towards a bone (e.g. the crotch towards the pelvis, so the cloth stretches), optionally only
in some pieces ("pieces": [...]), e.g. so a coat flap follows its thigh only part of the way.

Usage: python rig_mesh.py <pieces_dir> <out.rig.txt>

Output lines (bones and layout in canvas pixels, y down; meshes in sprite-local pixels, origin bottom-left, y up):
  C,<width>,<height>
  B,<bone>,<parent or empty>,<head x>,<head y>,<tail x>,<tail y>
  M,<point>,<x>,<y>                    named points of the spec (e.g. heel, ball and toe of each foot)
  L,<piece>,<main bone>,<left>,<top>,<right>,<bottom>
  P,<piece>,<bone>|<bone>|...          bones of the piece, parent first (vertex weights index this list)
  V,x,y,i0,w0,i1,w1,i2,w2,i3,w3
  T,a,b,c
  E,a,b
"""
import json
import os
import sys

import numpy as np
from PIL import Image

pieces_dir, out_path = sys.argv[1], sys.argv[2]
meta = json.load(open(os.path.join(pieces_dir, "pieces.json"), encoding="utf-8-sig"))
bones = meta["bones"]
CELL = meta.get("mesh_cell", 24)
W, H = meta["canvas"]


def smooth(x):
    x = np.clip(x, 0.0, 1.0)
    return x * x * (3 - 2 * x)


def chain_weights(px, py, chain, radii, planes=None):
    """Weights (points x len(chain)) for canvas points (y down). planes[i] (optional) = {"at", "axis"} for joint i+1."""
    def unit(b):
        v = np.array(bones[b]["tail"], np.float64) - np.array(bones[b]["head"], np.float64)
        return v / np.linalg.norm(v), np.linalg.norm(v)

    ts = []
    for i in range(1, len(chain)):
        b = bones[chain[i]]
        hx, hy = b["head"]
        d, _ = unit(chain[i])
        # The joint's dividing line: across the bisector of the two bones when the joint ends the previous one
        # (knee, ankle, elbow: a foot at right angles to the shin must not take part of the shin), else across the
        # next bone (a hip or shoulder hanging off the pelvis or torso bone).
        p, plen = unit(chain[i - 1])
        ptail = np.array(bones[chain[i - 1]]["tail"], np.float64)
        if np.linalg.norm(ptail - (hx, hy)) < 0.25 * plen and np.linalg.norm(p + d) > 0.2:
            d = (p + d) / np.linalg.norm(p + d)
        if planes and planes[i - 1]:
            (hx, hy), d = planes[i - 1]["at"], np.array(planes[i - 1]["axis"], np.float64)
            d /= np.linalg.norm(d)
        s = (px - hx) * d[0] + (py - hy) * d[1]
        r = radii[i - 1]
        ts.append(smooth((s + r) / (2 * r)))
    w = np.zeros((len(px), len(chain)))
    carry = np.ones(len(px))
    for i in range(len(chain)):
        if i < len(ts):
            w[:, i] = carry * (1 - ts[i])
            carry = carry * ts[i]
        else:
            w[:, i] = carry
    return w


def apply_blends(px, py, chain, w, name):
    for bl in meta.get("blends", []):
        if bl["bone"] not in chain or ("pieces" in bl and name not in bl["pieces"]):
            continue
        j = chain.index(bl["bone"])
        e = smooth(1.0 - np.hypot(px - bl["center"][0], py - bl["center"][1]) / bl["radius"]) * bl.get("max", 0.7)
        w = w * (1 - e)[:, None]
        w[:, j] += e
    return w


lines = [f"C,{W},{H}"]
for name, b in bones.items():
    lines.append(f"B,{name},{b['parent'] or ''},{b['head'][0]},{b['head'][1]},{b['tail'][0]},{b['tail'][1]}")
for name, (x, y) in meta.get("points", {}).items():
    lines.append(f"M,{name},{x},{y}")
for p in meta["pieces"]:
    main = p["chain"][1] if len(p["chain"]) > 1 else p["chain"][0]
    lines.append(f"L,{p['name']},{main},{p['left']},{p['top']},{p['right']},{p['bottom']}")

for p in meta["pieces"]:
    name, chain, radii = p["name"], p["chain"], p["radii"]
    img = np.array(Image.open(os.path.join(pieces_dir, name + ".png")).convert("RGBA"))
    h, w = img.shape[:2]
    lines.append(f"P,{name},{'|'.join(chain)}")
    if len(chain) == 1:
        for x, y in [(0, 0), (w, 0), (w, h), (0, h)]:
            lines.append(f"V,{x},{y},0,1,0,0,0,0,0,0")
        lines += ["T,0,1,2", "T,0,2,3", "E,0,1", "E,1,2", "E,2,3", "E,3,0"]
        print(f"{name}: quad on {chain[0]}")
        continue
    xs = list(range(0, w, CELL)) + [w]
    ys = list(range(0, h, CELL)) + [h]
    alpha = img[..., 3] > 0
    kept = [(i, j) for j in range(len(ys) - 1) for i in range(len(xs) - 1)
            if alpha[ys[j]:ys[j + 1], xs[i]:xs[i + 1]].any()]
    index = {}
    for i, j in kept:
        for g in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)):
            index.setdefault(g, len(index))
    pts = sorted(index.items(), key=lambda kv: kv[1])
    gx = np.array([xs[gi] for (gi, gj), _ in pts], np.float64)
    gy = np.array([ys[gj] for (gi, gj), _ in pts], np.float64)  # rows, top-down
    cx, cy = p["left"] + gx, p["top"] + gy
    wts = apply_blends(cx, cy, chain, chain_weights(cx, cy, chain, radii, p.get("planes")), name)
    for k in range(len(pts)):
        order = np.argsort(-wts[k])[:4]
        ww = wts[k][order] / wts[k][order].sum()
        parts = []
        for bi, bw in zip(order, ww):
            parts += [str(int(bi)), f"{bw:.4f}"]
        parts += ["0", "0"] * (4 - len(order))
        lines.append(f"V,{int(gx[k])},{int(h - gy[k])},{','.join(parts)}")
    edges = {}
    for i, j in kept:
        a, b, c, d = index[(i, j)], index[(i + 1, j)], index[(i + 1, j + 1)], index[(i, j + 1)]
        lines += [f"T,{a},{b},{c}", f"T,{a},{c},{d}"]
        for e in ((a, b), (b, c), (c, d), (d, a)):
            edges[(min(e), max(e))] = edges.get((min(e), max(e)), 0) + 1
    lines += [f"E,{a},{b}" for (a, b), n in edges.items() if n == 1]
    print(f"{name}: {len(pts)} vertices, {2 * len(kept)} triangles, bones {'+'.join(chain)}")

open(out_path, "w", newline="\n", encoding="utf-8").write("\n".join(lines) + "\n")
print("wrote", out_path)
