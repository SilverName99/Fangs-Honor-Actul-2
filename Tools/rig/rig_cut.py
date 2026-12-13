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
  "points": {"heel_near": [x, y], ...},          # optional named points (e.g. where a foot touches the ground)
  "labels": {"thigh.head": "hip", "heel_near": "heel", ...},   # optional names shown by rig_editor.html
  "pieces": [                                    # assignment order: first match wins
    {"name": "head", "bone": "head", "polygons": [[[x, y], ...]]},
    {"name": "arm", "chain": ["torso", "upper_arm", "forearm", "hand"], "radii": [60, 40, 25], "polygons": [...]},
    {"name": "flap", "bone": "flap", "polygons": [...], "diff_with": {"source": "no_flaps", "threshold": 14}},
    #   (the pixels that differ from the edit; "min_area": 1500 also drops differing specks smaller than that)
    {"name": "leg", "chain": [...], "radii": [...], "polygons": [...],
     "hidden_from": {"source": "no_flaps", "under": ["flap"]}},
    #   (also on the rest piece, e.g. a tabard under hanging cords, from the drawing filled by umple_textura.py;
    #   "polygon": [[x, y], ...] keeps it to where the body is behind, not where an axe sticks out into the air)
    {"name": "cord", ..., "feather": {"core": [[[x, y], ...]], "px": 10}},   # what lies past the core (the cord's
    #   shadow on the cloth, cut with it) fades out over px pixels
    {"name": "sleeve", ..., "extra": [{"polygon": [...], "min_luma": 115}]},  # plus the light pixels of an area
    {"name": "torso", "bone": "torso", "rest": true}            # takes every pixel left over
  ],
  "drop": [[[x, y], ...]],                       # optional: pixels here belong to no piece
  "leftovers": [{"to": "coat", "polygon": [...]}],   # optional: what the rest piece got here goes to another piece
  "split_by_gap": [{"left": "leg_near", "right": "leg_far", "from_y": 1345, "x_range": [680, 980], "start_x": 825}],
  "fills": [{"grow": "neck", "under": "head", "center": [x, y], "radius": 70, "stop_below_center": false},
            {"grow": "torso", "under": "sword", "polygon": [[x, y], ...]},    # a polygon instead of a circle
            {"grow": "leg_far", "under": ["leg_near", "coat"], "polygon": [...],  # under several pieces, and the
             "copy_from": {"piece": "leg_near", "from": "thigh_near", "to": "thigh_far", "shade": 0.9, "feather": 10}}],
             # hidden part copied from another piece's pixels, moved from one bone onto another, colour-matched
             # (or "copy_from": {"piece": "torso", "offset": [dx, dy]}: cloned from beside, e.g. vest under a sleeve)
             # "include_empty": true also fills the background inside the area (e.g. a thigh's full width at the
             # crotch, where the drawing shows a gap that a moving leg must not keep)
  "blends": [{"center": [x, y], "radius": 150, "bone": "pelvis", "max": 0.7}],    # used by rig_mesh.py
  "draw_order": ["arm_far", "leg_far", ..., "arm_near"],      # bottom to top; every piece once
  "mesh_cell": 24,
  "crumb_alpha": 8,
  "alpha_clean": [12, 249],                      # optional: drop a faint haze, make a nearly opaque figure opaque
  "haze_clean": [60, 185],                       # optional: drop nearly transparent, nearly white pixels (generator haze)
  "underlap": 3                                  # optional: each piece reaches 3 px under the pieces above it
}
A piece has either "bone" (rigid) or "chain" + "radii" (soft: one bone per segment, a bending band of
half-width radii[i] around each joint after the first bone). "planes": [{"at": [x, y], "axis": [dx, dy]}, ...] (one
per joint) sets where and across which direction each band lies, e.g. a coat panel hanging from the belt that follows
its thigh more the lower it is: {"at": [x, belt_y + r], "axis": [0, 1]}.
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
    a = np.array(Image.open(os.path.join(base, rel)).convert("RGBA"))
    if "alpha_clean" in spec:  # [low, high]: haze at or below low goes, near-opaque at or above high becomes opaque
        low, high = spec["alpha_clean"]
        a[a[..., 3] <= low] = 0
        a[a[..., 3] >= high, 3] = 255
    if "haze_clean" in spec:  # [alpha, light]: nearly transparent and nearly white is background haze, not the figure
        amax, light = spec["haze_clean"]
        a[(a[..., 3] < amax) & (a[..., :3].min(axis=2) > light), 3] = 0
    return a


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


def differs(a, b, threshold, blur=3, min_area=0):
    pa = cv2.GaussianBlur(a[..., :3].astype(np.float32), (0, 0), blur)
    pb = cv2.GaussianBlur(b[..., :3].astype(np.float32), (0, 0), blur)
    d = (np.abs(pa - pb).max(axis=2) > threshold) | ((a[..., 3] > 8) & (b[..., 3] <= 8))
    d = cv2.morphologyEx(d.astype(np.uint8), cv2.MORPH_OPEN, np.ones((5, 5), np.uint8))
    d = cv2.morphologyEx(d, cv2.MORPH_CLOSE, np.ones((21, 21), np.uint8))
    ff = d.copy() * 255
    cv2.floodFill(ff, np.zeros((H + 2, W + 2), np.uint8), (0, 0), 128)
    d = (ff == 255) | (ff == 0)  # with enclosed holes filled
    if min_area:  # drop specks: small differing spots inside what stayed the same
        n, lab, st, _ = cv2.connectedComponentsWithStats((d & (a[..., 3] > 8)).astype(np.uint8), connectivity=8)
        d = (st[:, cv2.CC_STAT_AREA] >= min_area)[lab] & (lab > 0)
    return d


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
luma = cv2.GaussianBlur((img[..., 0] * 0.30 + img[..., 1] * 0.59 + img[..., 2] * 0.11).astype(np.float32), (0, 0), 1.2)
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
            m &= differs(img, sources[dw["source"]], dw.get("threshold", 14), dw.get("blur", 3), dw.get("min_area", 0))
        # extra areas taken only where the drawing is light (or dark) enough: e.g. a light sleeve along a dark vest
        for e in p.get("extra", []):
            m |= poly([e["polygon"]]) & free & (luma >= e.get("min_luma", 0)) & (luma <= e.get("max_luma", 255))
    owner[p["name"]] = owner.get(p["name"], np.zeros((H, W), bool)) | m
    free &= ~m
print("visible pixels with no piece:", int((free & visible).sum()))

# Leftovers: pixels the rest piece got inside an area go to another piece instead (e.g. the bits of a ragged
# hem that no outline caught, which would otherwise stay on the torso while the hem swings).
rest_name = next((p["name"] for p in spec["pieces"] if p.get("rest")), None)
for o in spec.get("leftovers", []):
    if rest_name:
        moved = owner[rest_name] & poly([o["polygon"]])
        owner[rest_name] &= ~moved
        owner[o["to"]] = owner.get(o["to"], np.zeros((H, W), bool)) | moved
        print(f"leftovers: {int(moved.sum())} px from {rest_name} to {o['to']}")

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
        inside = poly(p["polygons"]) if "polygons" in p else np.ones((H, W), bool)   # the rest piece: anywhere
        if "polygon" in hf:   # only where something lies behind (not where an axe sticks out into the air)
            inside &= poly([hf["polygon"]])
        m = inside & covered & (src[..., 3] > 8) & visible
        pieces[p["name"]][m] = src[m]

def bone_map(src_bone, dst_bone):
    """2x3 similarity transform taking src_bone's head and tail onto dst_bone's."""
    sh, dh = np.array(spec["bones"][src_bone]["head"], float), np.array(spec["bones"][dst_bone]["head"], float)
    st, dt = np.array(spec["bones"][src_bone]["tail"], float), np.array(spec["bones"][dst_bone]["tail"], float)
    vs, vd = st - sh, dt - dh
    s = np.linalg.norm(vd) / np.linalg.norm(vs)
    a = np.arctan2(vd[1], vd[0]) - np.arctan2(vs[1], vs[0])
    R = s * np.array([[np.cos(a), -np.sin(a)], [np.sin(a), np.cos(a)]])
    return np.hstack([R, (dh - R @ sh)[:, None]])


def copy_fill(piece, region, cf):
    """Fill `region` of `piece` with another piece's pixels moved from one bone onto another (e.g. the visible front
    thigh onto the hidden back thigh), colour-matched to the piece and feathered into it; inpaint underneath."""
    known = piece[..., 3] > 8
    base = piece.copy()
    n = grow_into(base, region)
    src = pieces[cf["piece"]].astype(np.float32)
    if "offset" in cf:  # clone from beside: the pixel at (x + dx, y + dy) fills (x, y)
        M = np.array([[1.0, 0.0, -cf["offset"][0]], [0.0, 1.0, -cf["offset"][1]]])
    else:
        M = bone_map(cf["from"], cf["to"])
    moved = cv2.warpAffine(src, M, (W, H), flags=cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0))
    have = (moved[..., 3] > 200) & region & ~known
    # colour match: the piece's own visible pixels where the moved copy also lies (or all of them, if none)
    both = known & (moved[..., 3] > 200)
    ref = piece[both][:, :3] if both.sum() > 200 else piece[known][:, :3]
    cmp_ = moved[both][:, :3] if both.sum() > 200 else moved[moved[..., 3] > 200][:, :3]
    gain = ref.reshape(-1, 3).mean(0) / np.maximum(cmp_.reshape(-1, 3).mean(0), 1)
    copy = np.clip(moved[..., :3] * gain * cf.get("shade", 1.0), 0, 255)
    dist = cv2.distanceTransform((~known).astype(np.uint8), cv2.DIST_L2, 5)
    w = np.clip(dist / cf.get("feather", 8), 0, 1)[..., None]
    out = base.astype(np.float32)
    out[..., :3] = np.where(have[..., None], base[..., :3] * (1 - w) + copy * w, base[..., :3])
    piece[:] = out.astype(np.uint8)
    return n, int(have.sum())


# 4. Fills: a piece grows under the opaque part of neighbours ("under": one name or a list), near their joint.
for f in spec.get("fills", []):
    g = f["grow"]
    unders = [u for u in ([f["under"]] if isinstance(f["under"], str) else f["under"]) if u in pieces]
    if g in pieces and unders:
        area = poly([f["polygon"]]) if "polygon" in f else circle(f["center"], f["radius"])
        region = np.zeros((H, W), bool)
        for u in unders:
            region |= pieces[u][..., 3] > 250
        region &= area
        if f.get("include_empty"):  # also the drawing's background inside the area (a limb's full shape)
            region |= area & ~visible
        if f.get("stop_below_center"):
            region[int(f["center"][1]):, :] = False
        if "copy_from" in f:
            n, copied = copy_fill(pieces[g], region, f["copy_from"])
            print(f"fill: {g} under {'+'.join(unders)} +{n} px ({copied} copied from {f['copy_from']['piece']})")
        else:
            n = grow_into(pieces[g], region)
            print(f"fill: {g} under {'+'.join(unders)} +{n} px")

# 5. Check the rest pose against the drawing, then save in draw order.
order = spec["draw_order"]
assert sorted(order) == sorted(pieces), f"draw_order must list every piece once: {sorted(set(pieces) ^ set(order))}"

# Underlap: each piece reaches a few pixels under the pieces drawn above it, inside the figure, so where two
# pieces only touch, the smoothed edge of the upper one never shows the background through a 1-pixel seam.
ul = spec.get("underlap", 0)
if ul:
    k = np.ones((2 * ul + 1, 2 * ul + 1), np.uint8)
    for i, name in enumerate(order):
        above = np.zeros((H, W), bool)
        for other in order[i + 1:]:
            above |= pieces[other][..., 3] > 250
        own = pieces[name][..., 3] > 8
        band = cv2.dilate(own.astype(np.uint8), k) > 0
        n = grow_into(pieces[name], band & above & visible & ~own, steps=ul + 1)
        if n:
            print(f"underlap: {name} +{n} px")
# Feather: a piece that carries a soft edge of the cloth around it (a cord's shadow) fades it out past its core, so
# where it moves over something else (a gold stripe) the edge darkens it like a shadow, not a patch of cloth.
for p in spec["pieces"]:
    fe = p.get("feather")
    if fe and p["name"] in pieces:
        d = cv2.distanceTransform((~poly(fe["core"])).astype(np.uint8), cv2.DIST_L2, 5)
        pi = pieces[p["name"]]
        pi[..., 3] = (pi[..., 3] * np.clip(1 - d / (fe["px"] + 1), 0, 1)).astype(np.uint8)
        print(f"feather: {p['name']} fades over {fe['px']} px past its core")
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
meta = {"canvas": [W, H], "bones": spec["bones"], "blends": spec.get("blends", []), "points": spec.get("points", {}),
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
    meta["pieces"].append({"name": name, "chain": chain, "radii": p.get("radii", []), "planes": p.get("planes"),
                           "top": top, "left": left, "bottom": bottom, "right": right})
json.dump(meta, open(os.path.join(out_dir, "pieces.json"), "w", encoding="utf-8"), indent=1)
print(len(meta["pieces"]), "pieces written to", out_dir)
