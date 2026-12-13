"""Fill the drawing under some rig pieces with the cloth around them, patch by patch (exemplar-based inpainting,
Criminisi et al. 2004), so that what shows behind a piece that moves (a cord over a tabard) is cloth with its weave
and its stripes, not a smear.

Usage: python umple_textura.py <spec.json> <piece,piece,...> <out.png> [--regions zone.json] [--patch 9]
                                [--search 70,120] [--near 0.02] [--lines 0] [--light 0]

The area is the named pieces' polygons in the spec, on the spec's drawing. The pixel on the area's edge that has the
most known pixels around it is filled first (from the edge inwards, which suits a weave), with the best-matching patch
of known drawing within --search pixels (x, y) of it; --near prefers the nearer ones, so the light stays the same.
--lines above 0 also fills first where a strong line runs into the area (Criminisi's data term), for a structure that
must carry on; on a weave it draws streaks.
--light N (pixels) then evens the light: the fill's broad brightness is brought to what the cloth around it has,
spread over about N pixels, while the weave stays. Without it, a hole ringed by a shadow fills darker than the cloth
(the darkest patches carry inwards) and shows the hidden thing's shape when it moves. The result is the drawing with the area filled: the spec takes it as a source ("sources") and the piece
below takes its hidden part from it ("hidden_from").

--regions: a JSON file with "regions": [{"name", "polygon", "source": true, "patch": 15, "copy": ...}] that part
the cloth (a stripe, the robe
beside it, a belt). Each region is filled only from itself and matched only on itself, so a stripe does not grow into
the tabard; what no region holds is one more region. "source": false keeps a region from being copied (a belt's rope,
the strings a rag hangs by): what of the area falls in it is filled with the rest;
"fill": false leaves what of the area falls in a region as it is (an axe head over the air, with nothing behind it).
"patch" gives a region its own patch size. "copy": [dx, dy] first takes each pixel of the region from (x + dx, y + dy),
where that pixel is known: a stripe copied whole from further along it, with its edges and seams. For a stripe that
bends, "copy": {"dy": 180, "edge": [[y, x], ...]} follows one of its edges: dx = edge(y + dy) - edge(y), row by row.
What is left is filled patch by patch.
"""
import argparse
import json
import os

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("spec")
ap.add_argument("pieces")
ap.add_argument("out")
ap.add_argument("--patch", type=int, default=9)
ap.add_argument("--search", default="70,120")
ap.add_argument("--near", type=float, default=0.02)
ap.add_argument("--regions")
ap.add_argument("--lines", type=float, default=0.0)
ap.add_argument("--light", type=float, default=0.0)
args = ap.parse_args()

spec = json.load(open(args.spec, encoding="utf-8-sig"))
img = np.array(Image.open(os.path.join(os.path.dirname(os.path.abspath(args.spec)), spec["image"])).convert("RGBA"))
H, W = img.shape[:2]
names = args.pieces.split(",")
area = np.zeros((H, W), np.uint8)
for p in spec["pieces"]:
    if p["name"] in names:
        for pts in p["polygons"]:
            cv2.fillPoly(area, [np.array(pts, np.int32)], 1)
area &= (img[..., 3] > 0).astype(np.uint8)
assert area.any(), "no area: check the piece names"

regions = json.load(open(args.regions, encoding="utf-8-sig"))["regions"] if args.regions else []
sx, sy = map(int, args.search.split(","))
PMAX = max([args.patch] + [r.get("patch", args.patch) for r in regions]) | 1
def reach(r):
    """How far a region's whole copy reaches, in x and y."""
    cp = r.get("copy")
    if cp is None:
        return 0, 0
    if isinstance(cp, dict):
        ex = [x for _, x in cp["edge"]]
        return max(ex) - min(ex), abs(int(cp["dy"]))
    return abs(int(cp[0])), abs(int(cp[1]))


mx = max([sx] + [reach(r)[0] for r in regions]) + PMAX
my = max([sy] + [reach(r)[1] for r in regions]) + PMAX
ys, xs = np.where(area)
x0, x1 = max(0, xs.min() - mx), min(W, xs.max() + mx + 1)
y0, y1 = max(0, ys.min() - my), min(H, ys.max() + my + 1)
im = img[y0:y1, x0:x1, :3].astype(np.float32)
todo_all = area[y0:y1, x0:x1].astype(bool)
opaque = img[y0:y1, x0:x1, 3] >= 250
ch, cw = todo_all.shape

# the regions, on the crop: label 0 = what no region holds
label = np.zeros((ch, cw), np.int32)
names_r, sourcing, patches, copies = ["rest"], [True], [args.patch | 1], [None]
nosource = np.zeros((ch, cw), bool)              # never copied from; filled as part of the rest
keep = np.zeros((ch, cw), bool)                  # not filled at all
for i, r in enumerate(regions, start=1):
    m = np.zeros((ch, cw), np.uint8)
    cv2.fillPoly(m, [np.array(r["polygon"], np.int32) - (x0, y0)], 1)
    if not r.get("fill", True):
        keep |= m > 0
    if not r.get("source", True):
        nosource |= m > 0
        label[m > 0] = 0
        names_r.append(r["name"])
        sourcing.append(False)
        patches.append(args.patch | 1)
        copies.append(None)
        continue
    label[m > 0] = i
    names_r.append(r["name"])
    sourcing.append(r.get("source", True))
    patches.append(r.get("patch", args.patch) | 1)
    copies.append(r.get("copy"))


todo_all &= ~keep


def isophotes(known):
    """Lines of equal light (the gradient turned by 90 degrees), smoothed from the known pixels into the area."""
    g = cv2.cvtColor(np.clip(im, 0, 255).astype(np.uint8), cv2.COLOR_RGB2GRAY).astype(np.float32)
    gx = cv2.Sobel(g, cv2.CV_32F, 1, 0, ksize=3)
    gy = cv2.Sobel(g, cv2.CV_32F, 0, 1, ksize=3)
    k = cv2.erode(known.astype(np.uint8), np.ones((3, 3), np.uint8)).astype(np.float32)   # no gradient across edges
    wsum = cv2.GaussianBlur(k, (0, 0), 2.5) + 1e-6
    return -cv2.GaussianBlur(gy * k, (0, 0), 2.5) / wsum, cv2.GaussianBlur(gx * k, (0, 0), 2.5) / wsum


steps = 0
report = []
for c in range(len(names_r)):
    inside = label == c
    F = todo_all & inside                       # still to fill in this region
    if not F.any():
        continue
    n0 = int(F.sum())
    copied = 0
    if copies[c]:                               # whole, from further along the region
        cp = copies[c]
        fy, fx = np.where(F)
        if isinstance(cp, dict):                # along a bending edge
            dy = int(cp["dy"])
            ey, ex = np.array(cp["edge"], float).T
            yy_ = fy + y0
            dxs = np.round(np.interp(yy_ + dy, ey, ex) - np.interp(yy_, ey, ex)).astype(int)
        else:
            dxs, dy = int(cp[0]), int(cp[1])
        sy_, sx_ = fy + dy, fx + dxs
        ok = (sy_ >= 0) & (sy_ < ch) & (sx_ >= 0) & (sx_ < cw)
        fy, fx, sy_, sx_ = fy[ok], fx[ok], sy_[ok], sx_[ok]
        ok = ~todo_all[sy_, sx_] & opaque[sy_, sx_] & inside[sy_, sx_]
        fy, fx, sy_, sx_ = fy[ok], fx[ok], sy_[ok], sx_[ok]
        im[fy, fx] = im[sy_, sx_]
        F[fy, fx] = False
        copied = len(fy)
    P = patches[c]
    h = P // 2
    src = ~todo_all & opaque & inside & ~nosource   # patches come only from this region
    valid = cv2.erode(src.astype(np.uint8), np.ones((P, P), np.uint8), borderType=cv2.BORDER_CONSTANT, borderValue=0) > 0
    if not valid.any():
        raise SystemExit(f"region {names_r[c]}: {n0} px to fill but nothing to copy from")
    C = (~F & inside).astype(np.float32)        # confidence: known pixels of this region
    ins = inside.astype(np.float32)
    k_steps = 0
    while F.any():
        if k_steps % 15 == 0:
            ix, iy = isophotes(~F & inside)
        front = F & (cv2.dilate((~F & inside).astype(np.uint8), np.ones((3, 3), np.uint8)) > 0)
        if not front.any():                     # a part cut off from the rest of its region: fill from anywhere in it
            front = F
        conf = cv2.boxFilter(C, -1, (P, P), normalize=False, borderType=cv2.BORDER_CONSTANT) / \
            (cv2.boxFilter(ins, -1, (P, P), normalize=False, borderType=cv2.BORDER_CONSTANT) + 1e-6)
        m = cv2.GaussianBlur(F.astype(np.float32), (0, 0), 1.5)
        nx, ny = cv2.Sobel(m, cv2.CV_32F, 1, 0, ksize=3), cv2.Sobel(m, cv2.CV_32F, 0, 1, ksize=3)
        data = np.abs(ix * nx + iy * ny) / (np.hypot(nx, ny) + 1e-6) / 255.0
        pri = np.where(front, conf * (1.0 + args.lines * data), -1.0)
        py, px = np.unravel_index(np.argmax(pri), pri.shape)
        ty, tx = min(max(py - h, 0), ch - P), min(max(px - h, 0), cw - P)   # the target patch's corner
        T = im[ty:ty + P, tx:tx + P]
        U = F[ty:ty + P, tx:tx + P].copy()
        known = (~F & inside)[ty:ty + P, tx:tx + P]
        K = np.repeat(known.astype(np.float32)[..., None], 3, axis=2)
        wy0, wy1 = max(0, ty - sy), min(ch - P, ty + sy)
        wx0, wx1 = max(0, tx - sx), min(cw - P, tx + sx)
        R = cv2.matchTemplate(np.ascontiguousarray(im[wy0:wy1 + P, wx0:wx1 + P]), np.ascontiguousarray(T), cv2.TM_SQDIFF, mask=K)
        yy, xx = np.mgrid[wy0:wy1 + 1, wx0:wx1 + 1]
        R = R + args.near * ((yy - ty) ** 2 + (xx - tx) ** 2) * max(1.0, float(known.sum()))
        R[~valid[wy0 + h:wy1 + h + 1, wx0 + h:wx1 + h + 1]] = np.inf
        j = np.unravel_index(np.argmin(R), R.shape)
        if not np.isfinite(R[j]):
            raise SystemExit(f"region {names_r[c]}: no source patch near ({x0 + px}, {y0 + py}): widen --search")
        sy0, sx0 = wy0 + j[0], wx0 + j[1]
        im[ty:ty + P, tx:tx + P][U] = im[sy0:sy0 + P, sx0:sx0 + P][U]
        C[ty:ty + P, tx:tx + P][U] = conf[py, px]
        F[ty:ty + P, tx:tx + P][U] = False
        k_steps += 1
    steps += k_steps
    report.append(f"{names_r[c]} {n0} px" + (f" ({copied} copied whole)" if copied else "") + f", {P}x{P}")

filled = area[y0:y1, x0:x1].astype(bool) & ~keep
if args.light > 0:
    # broad brightness of the cloth around (normalized blur of the known pixels) against the fill's own
    lum = im @ np.array([0.299, 0.587, 0.114], np.float32)
    known = (~filled & opaque).astype(np.float32)
    sig = args.light
    around = cv2.GaussianBlur(lum * known, (0, 0), sig) / (cv2.GaussianBlur(known, (0, 0), sig) + 1e-6)
    f = filled.astype(np.float32)
    own = cv2.GaussianBlur(lum * f, (0, 0), sig / 2) / (cv2.GaussianBlur(f, (0, 0), sig / 2) + 1e-6)
    gain = np.clip(around / (own + 1e-3), 0.6, 1.7)
    im[filled] = im[filled] * gain[filled][:, None]

out = img.copy()
crop = out[y0:y1, x0:x1]
crop[filled, :3] = np.clip(im[filled], 0, 255).astype(np.uint8)
crop[filled, 3] = 255
Image.fromarray(out).save(args.out)
print(f"filled under {'+'.join(names)} ({'; '.join(report)}) in {steps} patches: {args.out}")
