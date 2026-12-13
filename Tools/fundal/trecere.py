"""Join background layer images side by side without a seam, the way tile_h joins an image's two ends.

Two uses:
- a strip for going from one place to another, e.g. the forest's middle tile, the forest's edge and the plains' middle
  tile: its left edge continues the first image (a tile made by tile_h, which repeats before it) and its right edge the
  last one (which repeats after it);
- with --tile, one longer repeating tile out of several images, e.g. two plains middles one after the other, so the
  same trees come round half as often.

Each join lays the end of what is joined so far over the start of the next image (`overlap` columns) and cuts along the
path where they differ least (dynamic programming, row by row), feathered a few pixels. On layers with transparency the
cut runs mostly through the empty gaps. All images are brought to the first one's height.

Options:
  --match        bring each next image's colours to those of the end before it (the mean and spread of each channel
                 over what is opaque in the overlap), so two generations lit a little differently show no step
  --shifts a,b,c move each image down (or up, below 0) by that many pixels before joining; "auto" finds the shift (up to
                 --dy pixels) at which its start best matches the end before it. In a strip, the last image's shift
                 must then be given to the tiles that repeat after it (the scene places them as much lower)
  --grow a,b,c   stretch each image down by that many pixels, its top staying (a forest edge whose ground stands
                 higher than the forest's: moved down instead, its trunks would end below the top edge)
  --fit i        find for that image (counted from 1, one in the middle) the stretch down and the shift that best
                 match both its neighbours, as they are: a forest edge between the forest and a plain
  --slant i      for that image (one in the middle), find how far down its left end best meets its left neighbour and
                 its right end its right neighbour, and move each column by as much, from one to the other: hills drawn
                 higher than the plateau they come down from, flattening into a plain that stays where it is
  --match-ends i bring that image's colours (one in the middle) to its left neighbour's at its left end and to its right
                 neighbour's at its right end, from one to the other across it: no step in tone at either join
  --mirror i,j   mirror these images (counted from 1) left to right first: a forest edge or a road change used the
                 other way round
  --head N --head-rest p.png   keep only the first image's last N columns in the strip; the rest goes to p.png, to be
                 placed just before the strip (so the strip stays narrow enough for one texture)
  --tail N --tail-rest p.png   keep only the last image's first N columns; the rest goes to p.png, placed just after
  --fill-bottom F --fill-with g.png   below that fraction of the height, what is see-through gets g.png's ground under it
                 (repeated side by side, the same rows): a forest edge whose ground ends higher than the forest's would
                 leave a gap above the road's verge, where the sky shows

Usage: python trecere.py out.png in1.png in2.png [in3.png ...] [--overlap 520] [--feather 14] [--match] [--tile]
                         [--shifts 0,0,auto] [--dy 160] [--grow 0,86,0] [--mirror 2] [--head N --head-rest p] [--tail N --tail-rest p]
                         [--check check.png]
"""
import argparse

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("dst")
ap.add_argument("src", nargs="+")
ap.add_argument("--overlap", type=int, default=520)
ap.add_argument("--feather", type=int, default=14)
ap.add_argument("--dy", type=int, default=160)
ap.add_argument("--shifts", default="")
ap.add_argument("--mirror", default="")
ap.add_argument("--grow", default="")
ap.add_argument("--fit", type=int, default=0)
ap.add_argument("--slant", type=int, default=0)
ap.add_argument("--match-ends", type=int, default=0)
ap.add_argument("--head", type=int, default=0)
ap.add_argument("--head-rest", default="")
ap.add_argument("--tail", type=int, default=0)
ap.add_argument("--tail-rest", default="")
ap.add_argument("--tile", action="store_true")
ap.add_argument("--match", action="store_true")
ap.add_argument("--fill-bottom", type=float, default=0)
ap.add_argument("--fill-with", default="")
ap.add_argument("--check", default="")
a = ap.parse_args()
O, FE = a.overlap, a.feather


def load(p, h=None):
    im = Image.open(p).convert("RGBA")
    if h and im.height != h:
        im = im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
    return np.array(im).astype(np.float32)


def save(arr, p):
    Image.fromarray(np.clip(arr + 0.5, 0, 255).astype(np.uint8), "RGBA").save(p)


def premult(p):
    return np.concatenate([p[..., :3] * p[..., 3:4] / 255, p[..., 3:4]], -1)


def cut_cost(cost):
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


def seam(R, L):
    """R (the end, on the left of the join) and L (the start, on the right) blended along their cheapest cut."""
    H = R.shape[0]
    cost = cv2.GaussianBlur(np.abs(premult(R) - premult(L)).sum(-1), (0, 0), 2)
    m = 2 * FE
    cost[:, :m] = cost[:, -m:] = 1e9
    acc, back = cut_cost(cost)
    cut = np.zeros(H, np.int32)
    cut[-1] = int(np.argmin(acc[-1]))
    for y in range(H - 1, 0, -1):
        cut[y - 1] = cut[y] + back[y, cut[y]]
    xs = np.arange(R.shape[1])[None, :]
    w = np.clip((xs - cut[:, None] + FE) / (2 * FE), 0, 1)[..., None]
    mix = premult(R) * (1 - w) + premult(L) * w
    al = mix[..., 3:4]
    out = np.concatenate([np.where(al > 0, mix[..., :3] * 255 / np.maximum(al, 1e-3), 0), al], -1)
    return out, float(cost[np.arange(H), cut].mean())


def match(img, ref_part, img_part):
    """img with each colour channel moved and stretched so img_part's opaque pixels have ref_part's mean and spread."""
    m = (ref_part[..., 3] > 200) & (img_part[..., 3] > 200)
    if m.sum() < 500:
        return img
    out = img.copy()
    for c in range(3):
        r, i = ref_part[..., c][m], img_part[..., c][m]
        k = r.std() / max(i.std(), 1e-3)
        out[..., c] = np.clip((img[..., c] - i.mean()) * k + r.mean(), 0, 255)
    return out


def shift(img, dy):
    """Moves the picture down by dy pixels (up when negative), filling with transparency."""
    if dy == 0:
        return img
    out = np.zeros_like(img)
    if dy > 0:
        out[dy:] = img[:-dy]
    else:
        out[:dy] = img[-dy:]
    return out


imgs = [load(a.src[0])]
H = imgs[0].shape[0]
imgs += [load(p, H) for p in a.src[1:]]
for i in (int(x) - 1 for x in a.mirror.split(",") if x):
    imgs[i] = imgs[i][:, ::-1].copy()
for i, g in enumerate(int(x) for x in a.grow.split(",") if a.grow):
    if g:
        im = Image.fromarray(np.clip(imgs[i], 0, 255).astype(np.uint8), "RGBA")
        imgs[i] = np.array(im.resize((im.width, H + g), Image.LANCZOS)).astype(np.float32)[:H]
        print(f"{a.src[i]}: stretched down by {g} px")
shifts = a.shifts.split(",") if a.shifts else ["0"] * len(imgs)
assert len(shifts) == len(imgs), "one shift for each image"
if a.fit:
    i = a.fit - 1
    Lft, Rgt = imgs[i - 1][:, -O:], imgs[i + 1][:, :O]
    src = Image.fromarray(np.clip(imgs[i], 0, 255).astype(np.uint8), "RGBA")
    best = None
    for g in range(0, 241, 15):
        st = np.array(src.resize((src.width, H + g), Image.LANCZOS)).astype(np.float32)[:H]
        for d in range(-160, 161, 8):
            t = shift(st, d)
            sc = np.abs(premult(Lft) - premult(t[:, :O])).mean() + np.abs(premult(t[:, -O:]) - premult(Rgt)).mean()
            if best is None or sc < best[0]:
                best = (sc, g, d, t)
    imgs[i] = best[3]
    shifts[i] = "0"
    print(f"{a.src[i]}: fitted, stretched down by {best[1]} px and moved {best[2]:+d} px")
if a.slant:
    i = a.slant - 1
    Lft, Rgt, im = imgs[i - 1][:, -O:], imgs[i + 1][:, :O], imgs[i]
    rng = range(-260, 261, 4)
    dl = min(rng, key=lambda d: np.abs(premult(Lft) - premult(shift(im[:, :O], d))).mean())
    dr = min(rng, key=lambda d: np.abs(premult(shift(im[:, -O:], d)) - premult(Rgt)).mean())
    out = np.zeros_like(im)
    Wi = im.shape[1]
    for x in range(Wi):
        d = int(round(dl + (dr - dl) * x / (Wi - 1)))
        if d > 0:
            out[d:, x] = im[:-d, x]
        elif d < 0:
            out[:d, x] = im[-d:, x]
        else:
            out[:, x] = im[:, x]
    imgs[i] = out
    shifts[i] = "0"
    print(f"{a.src[i]}: slanted, left end moved {dl:+d} px, right end {dr:+d} px")
if a.head:
    imgs[0] = shift(imgs[0], int(shifts[0]))
    shifts[0] = "0"
    if a.head_rest:
        save(imgs[0][:, :-a.head], a.head_rest)
        print(f"{a.head_rest}: {imgs[0].shape[1] - a.head}x{H}")
    imgs[0] = imgs[0][:, -a.head:]

if a.match_ends:
    i = a.match_ends - 1
    im = imgs[i]
    Wi = im.shape[1]

    def lin(ref, part):
        m = (ref[..., 3] > 200) & (part[..., 3] > 200)
        out = []
        for c in range(3):
            r, p = ref[..., c][m], part[..., c][m]
            k = r.std() / max(p.std(), 1e-3) if m.sum() > 500 else 1.0
            out.append((k, p.mean() if m.sum() > 500 else 0.0, r.mean() if m.sum() > 500 else 0.0))
        return out

    L = lin(imgs[i - 1][:, -O:], im[:, :O])
    R = lin(imgs[i + 1][:, :O], im[:, -O:])
    t = (np.arange(Wi) / (Wi - 1))[None, :]
    for c in range(3):
        left = (im[..., c] - L[c][1]) * L[c][0] + L[c][2]
        right = (im[..., c] - R[c][1]) * R[c][0] + R[c][2]
        im[..., c] = np.clip(left * (1 - t) + right * t, 0, 255)
    imgs[i] = im
    print(f"{a.src[i]}: colours matched to both neighbours")

strip = shift(imgs[0], int(shifts[0]))
for i, nxt in enumerate(imgs[1:], 1):
    R = strip[:, -O:]
    if shifts[i] == "auto":
        d = min(range(-a.dy, a.dy + 1, 2), key=lambda d: np.abs(premult(R) - premult(shift(nxt, d)[:, :O])).mean())
    else:
        d = int(shifts[i])
    nxt = shift(nxt, d)
    if d:
        print(f"{a.src[i]}: moved {d:+d} px")
    if a.match:
        nxt = match(nxt, R, nxt[:, :O])
    if i == len(imgs) - 1 and a.tail:
        if a.tail_rest:
            save(nxt[:, a.tail:], a.tail_rest)
            print(f"{a.tail_rest}: {nxt.shape[1] - a.tail}x{H}")
        nxt = nxt[:, :a.tail]
    s, diff = seam(R, nxt[:, :O])
    strip = np.concatenate([strip[:, :-O], s, nxt[:, O:]], 1)
    print(f"join {i}: mean difference along the cut {diff:.1f}")
if a.tile:   # the end over the start, so it repeats
    W = strip.shape[1]
    s, diff = seam(strip[:, W - O:], strip[:, :O])
    strip = np.concatenate([s, strip[:, O:W - O]], 1)
    print(f"repeat join: mean difference along the cut {diff:.1f}")
if a.fill_bottom and a.fill_with:   # another layer's ground under the gaps at the bottom, so nothing shows through
    y0 = int(a.fill_bottom * H)
    g = load(a.fill_with, H)
    reps = strip.shape[1] // g.shape[1] + 1
    under = np.concatenate([g] * reps, 1)[:, :strip.shape[1]]
    top, bot = premult(strip[y0:]), premult(under[y0:])
    mix = top + bot * (1 - top[..., 3:4] / 255)
    al = mix[..., 3:4]
    strip[y0:] = np.concatenate([np.where(al > 0, mix[..., :3] * 255 / np.maximum(al, 1e-3), 0), al], -1)
save(strip, a.dst)
print(f"{a.dst}: {strip.shape[1]}x{strip.shape[0]}")

if a.check:
    t = np.clip(strip, 0, 255).astype(np.uint8)
    bg = np.zeros_like(t)
    bg[..., :3] = (60, 60, 70)
    fa = t[..., 3:4].astype(np.float32) / 255
    comp = (t[..., :3] * fa + bg[..., :3] * (1 - fa)).astype(np.uint8)
    Image.fromarray(comp).resize((comp.shape[1] // 3, comp.shape[0] // 3)).save(a.check)
