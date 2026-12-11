"""Cut one drawing into rig pieces, following a JSON rig spec.

Every visible pixel of the drawing goes to exactly one piece (the first piece whose polygons hold it, in the
order of "pieces"). Hidden parts can be filled where a piece goes under another one ("fills"), or taken from
an aligned edit of the same drawing ("hidden_from"). Writes one PNG per piece plus pieces.json, in draw order.

Usage: python rig_cut.py <spec.json> <out_dir>

Spec (pixel coordinates, y down, on the drawing's canvas):
{
  "image": "drawing.png",                       # relative to the spec file
  "sources": {"no_flaps": "drawing_edit.png"},  # optional aligned edits of the same drawing
  "bones": {"name": {"parent": null, "head": [x, y], "tail": [x, y]}, ...},   # parents first
  "pieces": [                                    # assignment order: first match wins
    {"name": "head", "bone": "head", "polygons": [[[x, y], ...]]},
    {"name": "arm", "chain": ["torso", "upper_arm", "forearm", "hand"], "radii": [60, 40, 25], "polygons": [...]},
    {"name": "flap", "bone": "flap", "polygons": [...], "diff_with": {"source": "no_flaps", "threshold": 14}},
    {"name": "leg", "chain": [...], "radii": [...], "polygons": [...],
     "hidden_from": {"source": "no_flaps", "under": ["flap"]}},
    {"name": "torso", "bone": "torso", "rest": true}            # takes every pixel left over
  ],
  "drop": [[[x, y], ...]],                       # optional: pixels here belong to no piece
  "split_by_gap": [{"left": "leg_near", "right": "leg_far", "from_y": 1345, "x_range": [680, 980], "start_x": 825}],
  "fills": [{"grow": "neck", "under": "head", "center": [x, y], "radius": 70, "stop_below_center": false},
            {"grow": "torso", "under": "sword", "polygon": [[x, y], ...]}],   # a polygon instead of a circle
  "blends": [{"center": [x, y], "radius": 150, "bone": "pelvis", "max": 0.7}],    # used by rig_mesh.py
  "draw_order": ["arm_far", "leg_far", ..., "arm_near"],      # bottom to top; every piece once
  "mesh_cell": 24,
  "crumb_alpha": 8
}
A piece has either "bone" (rigid) or "chain" + "radii" (soft: one bone per segment, a bending band of
half-width radii[i] around each joint after the first bone).
"""
import json
import os
import sys

import cv2
import numpy as np
from PIL import Image

spec_path, out_dir = sys.argv[1], sys.argv[2]
spec = json.load(open(spec_path, encoding="utf-8-sig"))
base = os.path.dirname(os.path.abspath(spec_path))
os.makedirs(out_dir, exist_ok=True)


def load(rel):
    return np.array(Image.open(os.path.join(base, rel)).convert("RGBA"))


img = load(spec["image"])
H, W = img.shape[:2]
sources = {k: load(v) for k, v in spec.get("sources", {}).items()}
for k, s in sources.items():
    assert s.shape == img.shape, f"source {k} must have the drawing's size"


def poly(polys):
    m = np.zeros((H, W), np.uint8)
    for pts in polys:
        cv2.fillPoly(m, [np.array(pts, np.int32)], 255)
    return m > 0


def circle(c, r):
    m = np.zeros((H, W), np.uint8)
    cv2.circle(m, (int(c[0]), int(c[1])), int(r), 255, -1)
    return m > 0


def differs(a, b, threshold, blur=3):
    pa = cv2.GaussianBlur(a[..., :3].astype(np.float32), (0, 0), blur)
    pb = cv2.GaussianBlur(b[..., :3].astype(np.float32), (0, 0), blur)
    d = (np.abs(pa - pb).max(axis=2) > threshold) | ((a[..., 3] > 8) & (b[..., 3] <= 8))
    d = cv2.morphologyEx(d.astype(np.uint8), cv2.MORPH_OPEN, np.ones((5, 5), np.uint8))
    d = cv2.morphologyEx(d, cv2.MORPH_CLOSE, np.ones((21, 21), np.uint8))
    ff = d.copy() * 255
    cv2.floodFill(ff, np.zeros((H + 2, W + 2), np.uint8), (0, 0), 128)
    return (ff == 255) | (ff == 0)  # with enclosed holes filled


def grow_into(piece, region, steps=220):
    """Extend `piece` into `region` (geodesic growth) and paint the new pixels by inpainting."""
    pm = piece[..., 3] > 8
    allowed = (region | pm).astype(np.uint8)
    grown = pm.astype(np.uint8)
    k = np.ones((3, 3), np.uint8)
    for _ in range(steps):
        nxt = cv2.dilate(grown, k) & allowed
        if (nxt == grown).all():
            break
        grown = nxt
    new = (grown > 0) & ~pm
    if not new.any():
        return 0
    ys, xs = np.where(new | pm)
    y0, y1 = max(ys.min() - 4, 0), min(ys.max() + 5, H)
    x0, x1 = max(xs.min() - 4, 0), min(xs.max() + 5, W)
    sub = piece[y0:y1, x0:x1]
    unknown = (~(sub[..., 3] > 200)).astype(np.uint8) * 255
    painted = cv2.inpaint(np.ascontiguousarray(sub[..., :3]), unknown, 9, cv2.INPAINT_TELEA)
    nsub = new[y0:y1, x0:x1]
    sub[nsub, :3] = painted[nsub]
    sub[nsub, 3] = 255
    return int(new.sum())


# 1. Assign every visible pixel to one piece.
visible = img[..., 3] > 0
free = visible.copy()
for pts in spec.get("drop", []):
    free &= ~poly([pts])
owner = {}
for p in spec["pieces"]:
    if p.get("rest"):
        m = free.copy()
    else:
        m = poly(p["polygons"]) & free
        if "diff_with" in p:
            dw = p["diff_with"]
            m &= differs(img, sources[dw["source"]], dw.get("threshold", 14), dw.get("blur", 3))
    owner[p["name"]] = owner.get(p["name"], np.zeros((H, W), bool)) | m
    free &= ~m
print("visible pixels with no piece:", int((free & visible).sum()))

# 2. Optional: split two neighbouring pieces along the empty gap between them, row by row.
for s in spec.get("split_by_gap", []):
    both = owner[s["left"]] | owner[s["right"]]
    left = np.zeros((H, W), bool)
    split = s["start_x"]
    x0, x1 = s["x_range"]
    for y in range(H):
        if y >= s["from_y"]:
            row = img[y, x0:x1, 3] == 0
            runs, start = [], None
            for i, v in enumerate(row):
                if v and start is None:
                    start = i
                if (not v or i == len(row) - 1) and start is not None:
                    end = i if not v else i + 1
                    if end - start >= 3:
                        runs.append((start + x0, end + x0))
                    start = None
            if runs:
                split = int(np.mean(min(runs, key=lambda r: abs((r[0] + r[1]) / 2 - split))))
        left[y, :split] = True
    below = np.zeros((H, W), bool)
    below[s["from_y"]:, :] = True  # above from_y the polygons decide
    owner[s["left"]] = (owner[s["left"]] & ~below) | (both & left & below)
    owner[s["right"]] = (owner[s["right"]] & ~below) | (both & ~left & below)

# 3. Piece images; hidden parts from aligned edits.
pieces = {}
by_name = {p["name"]: p for p in spec["pieces"]}
for name, m in owner.items():
    pi = np.zeros((H, W, 4), np.uint8)
    pi[m] = img[m]
    pieces[name] = pi
for p in spec["pieces"]:
    hf = p.get("hidden_from")
    if hf:
        src = sources[hf["source"]]
        covered = np.zeros((H, W), bool)
        for other in hf["under"]:
            covered |= owner.get(other, np.zeros((H, W), bool))
        m = poly(p["polygons"]) & covered & (src[..., 3] > 8) & visible
        pieces[p["name"]][m] = src[m]

# 4. Fills: a piece grows under the opaque part of a neighbour, near their joint.
for f in spec.get("fills", []):
    g, u = f["grow"], f["under"]
    if g in pieces and u in pieces:
        area = poly([f["polygon"]]) if "polygon" in f else circle(f["center"], f["radius"])
        region = (pieces[u][..., 3] > 250) & area
        if f.get("stop_below_center"):
            region[int(f["center"][1]):, :] = False
        n = grow_into(pieces[g], region)
        print(f"fill: {g} under {u} +{n} px")

# 5. Check the rest pose against the drawing, then save in draw order.
order = spec["draw_order"]
assert sorted(order) == sorted(pieces), f"draw_order must list every piece once: {sorted(set(pieces) ^ set(order))}"
comp = np.zeros((H, W, 4), np.float32)
for name in order:
    pf = pieces[name].astype(np.float32) / 255
    a = pf[..., 3:4]
    comp[..., :3] = pf[..., :3] * a + comp[..., :3] * (1 - a)
    comp[..., 3:4] = a + comp[..., 3:4] * (1 - a)
ref = img.astype(np.float32) / 255
err = np.abs(comp[..., :3] - ref[..., :3] * ref[..., 3:4]).max(axis=2) * 255
print(f"rest pose vs drawing: {int((err[visible] > 10).sum())} of {int(visible.sum())} px off by more than 10 levels")

crumb = spec.get("crumb_alpha", 8)
meta = {"canvas": [W, H], "bones": spec["bones"], "blends": spec.get("blends", []),
        "mesh_cell": spec.get("mesh_cell", 24), "pieces": []}
for name in order:
    pi = pieces[name]
    pi[pi[..., 3] <= crumb] = 0  # near-invisible crumbs: the PSD importer trims them
    ys, xs = np.where(pi[..., 3] > 0)
    if len(ys) == 0:
        print("empty piece skipped:", name)
        continue
    top, bottom, left, right = int(ys.min()), int(ys.max()) + 1, int(xs.min()), int(xs.max()) + 1
    Image.fromarray(pi[top:bottom, left:right]).save(os.path.join(out_dir, name + ".png"))
    p = by_name[name]
    chain = p.get("chain", [p.get("bone")])
    meta["pieces"].append({"name": name, "chain": chain, "radii": p.get("radii", []),
                           "top": top, "left": left, "bottom": bottom, "right": right})
json.dump(meta, open(os.path.join(out_dir, "pieces.json"), "w", encoding="utf-8"), indent=1)
print(len(meta["pieces"]), "pieces written to", out_dir)
