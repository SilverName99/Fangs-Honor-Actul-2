"""Make a background layer repeat side by side without a seam (horizontal tiling).

The two ends of the image are laid over each other (the last `overlap` columns over the first ones) and joined along
the path where they differ least: a vertical cut found row by row (dynamic programming), feathered a few pixels. On a
layer with transparency the cut runs mostly through the empty gaps (between trees, above hills), where nothing shows.
The result is `overlap` pixels narrower than the input, and its right edge continues into its left edge.

Usage: python tile_h.py in.png out.png [--overlap 400] [--feather 10] [--flatten] [--crop y0,y1] [--cols x0,x1]
                                        [--search 0.6] [--low 40] [--width W] [--check check.png]
  --overlap   width of the overlap in pixels (default: 1/7 of the width)
  --feather   half-width of the soft join along the cut
  --flatten   first take out a slow left-to-right change of brightness and colour (e.g. a sky brighter on one side),
              so the two ends match before they are joined
  --crop      keep only rows y0..y1 first (e.g. the strip of road at the bottom of a generated image)
  --cols      keep only columns x0..x1 first (e.g. to leave out a part that should not repeat)
  --search    use only the part of the image (at least this fraction of its width) whose two ends match best: e.g.
              leaves out an object cut by the image's edge, or a stretch of hills that does not fit the other end
  --low       join in two bands: the slow part (haze, light, colour; a blur of this many pixels) changes evenly from
              one end to the other across the whole overlap, while the fine part (grass, trees) is joined along the
              cut as before, so a haze denser at one end does not show as a stripe and the detail does not blur
  --width     scale the result to this width (height in proportion) at the end
  --check     write the result twice side by side, with the join marked, to look at
"""
import argparse

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--overlap", type=int, default=0)
ap.add_argument("--feather", type=int, default=10)
ap.add_argument("--flatten", action="store_true")
ap.add_argument("--crop", default="")
ap.add_argument("--cols", default="")
ap.add_argument("--search", type=float, default=0)
ap.add_argument("--low", type=float, default=0)
ap.add_argument("--width", type=int, default=0)
ap.add_argument("--check", default="")
a = ap.parse_args()

img = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
if a.crop:
    y0, y1 = (int(v) for v in a.crop.split(","))
    img = img[y0:y1]
if a.cols:
    x0, x1 = (int(v) for v in a.cols.split(","))
    img = img[:, x0:x1]
H, W = img.shape[:2]
O = a.overlap or W // 7
assert 4 * a.feather < O < W // 2, "overlap must be wider than 4x feather and narrower than half the image"


def premult(p):
    return np.concatenate([p[..., :3] * p[..., 3:4] / 255, p[..., 3:4]], -1)


def cut_cost(cost):
    """Cheapest top-to-bottom path through a cost map (one column per row, moving at most one column per row)."""
    acc = cost.copy()
    back = np.zeros(cost.shape, np.int32)
    for y in range(1, cost.shape[0]):
        prev = acc[y - 1]
        left = np.r_[np.inf, prev[:-1]]
        right = np.r_[prev[1:], np.inf]
        choice = np.argmin(np.stack([left, prev, right]), 0) - 1
        back[y] = choice
        acc[y] += np.choose(choice + 1, [left, prev, right])
    return acc, back


if a.search:  # try windows [x0, x1) on a quarter-size copy; keep the one whose ends join best
    f = 4
    small = cv2.resize(img, (W // f, H // f), interpolation=cv2.INTER_AREA)
    ps, o, step = premult(small), O // f, max(2, W // f // 80)
    best = None
    for x0 in range(0, W // f - int(a.search * W / f) + 1, step):
        for x1 in range(x0 + int(a.search * W / f), W // f + 1, step):
            c = cv2.GaussianBlur(np.abs(ps[:, x1 - o:x1] - ps[:, x0:x0 + o]).sum(-1), (0, 0), 1)
            acc, _ = cut_cost(c)
            score = acc[-1].min() / c.shape[0]
            if best is None or score < best[0]:
                best = (score, x0 * f, x1 * f)
    img = img[:, best[1]:best[2]]
    H, W = img.shape[:2]
    print(f"search: columns {best[1]}..{best[2]} of the image join best")

if a.flatten:  # remove a linear left-to-right trend of each channel (alpha-weighted column means)
    w = img[..., 3:4] / 255
    cols = (img[..., :3] * w).sum(0) / np.maximum(w.sum(0), 1e-3)          # W x 3
    x = np.arange(W, dtype=np.float32)
    trend = np.stack([np.polyval(np.polyfit(x, cols[:, c], 1), x) for c in range(3)], 1)
    img[..., :3] = np.clip(img[..., :3] - (trend - trend.mean(0))[None], 0, 255)

R = img[:, W - O:]          # the end: goes on the left of the join
L = img[:, :O]              # the start: goes on the right of the join
pR, pL = premult(R), premult(L)
if a.low:   # the slow part of the whole image, blurred round its own ends (it repeats), cut to the two overlaps
    pi = premult(img)
    pad = int(a.low * 3)
    big = np.concatenate([pi[:, -pad:], pi, pi[:, :pad]], 1)
    low = cv2.GaussianBlur(big, (0, 0), a.low)[:, pad:pad + W]
    lowR, lowL = low[:, W - O:], low[:, :O]
    cost = np.abs((pR - lowR) - (pL - lowL)).sum(-1)   # the cut looks only at the fine part
else:
    cost = np.abs(pR - pL).sum(-1)
cost = cv2.GaussianBlur(cost, (0, 0), 2)
m = 2 * a.feather                     # keep the cut away from the overlap's edges, so the feather fits
cost[:, :m] = cost[:, -m:] = 1e9
acc, back = cut_cost(cost)
cut = np.zeros(H, np.int32)
cut[-1] = int(np.argmin(acc[-1]))
for y in range(H - 1, 0, -1):
    cut[y - 1] = cut[y] + back[y, cut[y]]

xs = np.arange(O)[None, :]
wL = np.clip((xs - cut[:, None] + a.feather) / (2 * a.feather), 0, 1)[..., None]   # 0 = R, 1 = L
if a.low:
    r = (xs / (O - 1))[..., None]   # the slow part: from the end to the start, evenly
    mix = lowR * (1 - r) + lowL * r + (pR - lowR) * (1 - wL) + (pL - lowL) * wL
    mix[..., 3:4] = np.clip(mix[..., 3:4], 0, 255)
    mix[..., :3] = np.clip(mix[..., :3], 0, mix[..., 3:4])
else:
    mix = pR * (1 - wL) + pL * wL
alpha = mix[..., 3:4]
seam = np.concatenate([np.where(alpha > 0, mix[..., :3] * 255 / np.maximum(alpha, 1e-3), 0), alpha], -1)
out = np.concatenate([seam, img[:, O:W - O]], 1)
out = np.clip(out + 0.5, 0, 255).astype(np.uint8)
res = Image.fromarray(out, "RGBA")
if a.width:
    res = res.resize((a.width, round(res.height * a.width / res.width)), Image.LANCZOS)
res.save(a.dst)
print(f"{a.dst}: {res.width}x{res.height}, overlap {O} px, cut between x {cut.min()} and {cut.max()} of the overlap, "
      f"mean difference along the cut {float(cost[np.arange(H), cut].mean()):.1f}")

if a.check:
    t = np.array(res.convert("RGBA"))
    both = np.concatenate([t, t], 1)
    bg = np.zeros_like(both)
    bg[..., :3] = (60, 60, 70)
    bg[..., 3] = 255
    fa = both[..., 3:4].astype(np.float32) / 255
    comp = (both[..., :3] * fa + bg[..., :3] * (1 - fa)).astype(np.uint8)
    comp[:8, t.shape[1] - 1:t.shape[1] + 1] = (255, 0, 0)       # where the tile repeats
    comp[-8:, t.shape[1] - 1:t.shape[1] + 1] = (255, 0, 0)
    Image.fromarray(comp).save(a.check)
