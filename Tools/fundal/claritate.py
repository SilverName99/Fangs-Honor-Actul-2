"""The road's backgrounds made clearer, as clear as the villages': the middle land, the road and the foreground were painted
in a haze, softer than everything round them. Every picture gets a copy beside it, <name>_Clar.png; FundalBuilder.cs takes
the copy wherever it is there (delete the copies and build again: the road is as it was). The pictures themselves stay.

The light of a picture is split in three, each along its own edges (guided filters, so no halo round a tree): the fine
grain (grass, bark, pebbles), the forms (a bush, a stone, a rut) and the wide light and shade. Each is made stronger, what
is strong already the least, and the colours a little fuller. The wide mean stays where it is, so the hours' light and the
people's place in it don't change; the sky and the far land keep their haze, so the distance stays.

A copy is four fifths of its picture, about as large as it is seen: drawn from it, the grass keeps still while the land
slides by, with no smaller copies in memory (mipmaps; Unity cannot compress a picture that has them unless its sides are
powers of two). FundalBuilder.cs gives it the pixels per unit that keep it as large, and where it was, on the road.

Which pictures, and what stands beside what, is read from the scenes' own specs: a layer that repeats is treated as it
repeats, and a passage's strips (route=) as one long picture between the two lands, so every join stays exact.

Usage, from the project's folder (about three minutes for all):
  python Tools/fundal/claritate.py [spec.txt ...] [--iar] [--art DIR] [--iesire DIR] [--tarie 1]
  no names    all the specs in Surse/Fundaluri; only the copies missing or older than their picture (--iar: all again)
  --art       where the pictures are read (default: here)   --iesire   where the copies are written (default: beside them)
  --tarie     1 = as chosen on 25 December 2026; 0.5 = half as much
"""
import argparse
import glob
import math
import os
from concurrent.futures import ThreadPoolExecutor

import cv2
import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
LUM = np.array([0.299, 0.587, 0.114], np.float32)
FIN, FORME, LARG, CULORI = 2.1, 1.8, 1.25, 1.10   # how much stronger each part is made
STRATURI = ("Mijloc", "Drum", "PrimPlan")
TARIE = {"Padure_Mijloc": 0.6, "PrimPlan": 0.8}   # the forest is dense already; the foreground stands nearest, out of focus
MARGINE = {"Podis_Mijloc"}                        # grey crumbs of a cut-out sky on the meadow's upper edge
FRUNZE = "Padure_Mijloc"                          # bright crumbs of it between the forest's leaves
MARGIN = 800                                      # what is seen on each side of a piece: more than the widest blur reaches
MARIME = 0.8                                      # how large the copy is, against its picture (sides that divide by four)


def smooth(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


def box(x, r):
    return cv2.boxFilter(x, -1, (2 * r + 1, 2 * r + 1), borderType=cv2.BORDER_REFLECT)


def along_edges(L, A, r, eps):
    """the light smoothed, but not across its own edges, and not mixed with what is transparent"""
    n = box(A, r) + 1e-4
    m = box(L * A, r) / n
    v = np.maximum(box(L * L * A, r) / n - m * m, 0)
    a = v / (v + eps)
    b = m * (1 - a)
    return (box(a * A, r) * L + box(b * A, r)) / n


def wide(L, A, sigma, k=4):
    small = lambda x: cv2.resize(x, (x.shape[1] // k, x.shape[0] // k), interpolation=cv2.INTER_AREA)
    blur = lambda x: cv2.GaussianBlur(x, (0, 0), sigma / k, borderType=cv2.BORDER_REFLECT)
    return cv2.resize(blur(small(L * A)) / (blur(small(A)) + 1e-3), (L.shape[1], L.shape[0]), interpolation=cv2.INTER_LINEAR)


def clean_edge(a, w):
    """on the upper edge, what is much greyer than the land right under it takes the land's own colour (w: 0..1 per column)"""
    H, W = a.shape[:2]
    solid = a[..., 3] > 100
    top = np.where(solid.any(0), solid.argmax(0), H)
    cols = np.where((top < H - 60) & (w > 0.5))[0]
    warm = np.full(W, np.nan, np.float32)
    ref = np.zeros((W, 3), np.float32)
    for x in cols:
        ref[x] = np.median(a[top[x] + 18:top[x] + 42, x, :3], 0)
        warm[x] = ref[x, 0] - ref[x, 2]
    for x in cols:
        y = np.arange(max(0, top[x] - 6), top[x] + 18)
        p = a[y, x, :3]
        gri = (p[:, 0] - p[:, 2] < 0.66 * warm[x]) & (a[y, x, 3] > 0)
        if warm[x] > 40 and gri.any():
            l = (p @ LUM) / max(1.0, ref[x] @ LUM)
            a[y[gri], x, :3] = ref[x] * np.clip(l[gri], 0.9, 1.06)[:, None]
    return a


def crumbs(a):
    """what is left between the leaves of the pale sky the forest was cut out of (white, turquoise dots) takes the colour of what
    is round it; a large patch among dark needles becomes the hole it should have been, and the far land is seen there"""
    rgb, A = a[..., :3], a[..., 3]
    r, g, b = (rgb[..., i] for i in range(3))
    L = rgb @ LUM
    near, wider = (cv2.medianBlur(np.clip(L, 0, 255).astype(np.uint8), k).astype(np.float32) for k in (15, 61))
    pale = (A > 8) & ((b > r - 4) & (g > r) & (L > 105) & (L > near + 30) | (np.minimum(b, g) > r - 6) & (L > 185) & (L > wider + 40))
    rim = (cv2.dilate(pale.astype(np.uint8), np.ones((9, 9), np.uint8)) > 0) & ~pale & (A > 8) & (g > r + 4) & (b > r - 4)
    w = np.where(pale | rim, 0, A / 255).astype(np.float32)
    blur = lambda x: cv2.GaussianBlur(x, (0, 0), 4)
    n = blur(w)
    around = np.stack([blur(rgb[..., i] * w) for i in range(3)], -1) / (n + 1e-5)[..., None]
    _, which, stats, _ = cv2.connectedComponentsWithStats(cv2.dilate(pale.astype(np.uint8), np.ones((3, 3), np.uint8)), connectivity=8)
    large = stats[:, cv2.CC_STAT_AREA] > 150
    large[0] = False
    a = a.copy()
    a[pale | rim, :3] = around[pale | rim]
    a[pale & (large[which] & (around @ LUM < 95) | (n < 0.02)), 3] = 0
    return a


def clear(a, k, edge):
    """a: HxWx4, 0..255; k, edge: how much, per column"""
    if edge.max() > 0:
        a = clean_edge(a.copy(), edge)
    rgb, A = a[..., :3] / 255, a[..., 3] / 255
    L = rgb @ LUM
    n1 = along_edges(L, A, 5, 0.03 ** 2)
    n2 = along_edges(n1, A, 36, 0.10 ** 2)
    b = wide(n2, A, 170)
    more = lambda d, g: d + (g - 1) * k * 0.16 * np.tanh(d / 0.16)
    L2 = b + more(n2 - b, LARG) + more(n1 - n2, FORME) + more(L - n1, FIN)
    lit = 1 - smooth((L - 0.5) / 0.35)                                        # sunlit grass stays as bright as it was painted
    L2 = np.where(L2 > L, L + (L2 - L) * lit, L2)
    L2 = np.where(L2 < 0.03, 0.03 * np.exp((np.minimum(L2, 0.03) - 0.03) / 0.03), L2)   # the dark end bends, it isn't cut
    out = rgb * np.clip(L2 / np.maximum(L, 0.004), 0, 4)[..., None]
    out = L2[..., None] + (out - L2[..., None]) * (1 + (CULORI - 1) * k * lit)[..., None]
    return np.concatenate([np.clip(out, 0, 1) * 255, a[..., 3:]], -1)


def read_spec(path):
    """the pictures that repeat, and the strips [land*, before, @middle, after, land*]"""
    loops, strips = [], []
    for raw in open(path, encoding="utf-8"):
        key, _, val = raw.split(" # ")[0].strip().partition("=")
        f = [x.strip() for x in val.split("|")]
        if key in ("layer", "layer_after") and f[0] in STRATURI:
            loops.append(f[1] if key == "layer" else f[2])
        elif key == "route" and f[0] in STRATURI:
            t = [x.strip() for x in f[2].split(",") if x.strip()]
            strips.append(t)
            loops += [x.rstrip("*") for x in t if x.endswith("*")]
    return loops, strips


def copy_name(png):
    return png[:-4] + "_Clar.png"


ap = argparse.ArgumentParser()
ap.add_argument("spec", nargs="*")
ap.add_argument("--iar", action="store_true")
ap.add_argument("--art", default=".")
ap.add_argument("--iesire", default="")
ap.add_argument("--tarie", type=float, default=1.0)
a = ap.parse_args()
OUT = a.iesire or a.art
images = {}


def image(png):
    if png not in images:
        images[png] = np.asarray(Image.open(os.path.join(a.art, png)).convert("RGBA"))
    return images[png]


def strength(png):
    n = os.path.basename(png)
    return a.tarie * next((v for k, v in TARIE.items() if k in n), 1.0), float(any(n.startswith(m) for m in MARGINE))


def due(png):
    s, d = os.path.join(a.art, png), os.path.join(OUT, copy_name(png))
    return a.iar or not os.path.exists(d) or os.path.getmtime(d) < os.path.getmtime(s)


def smaller(a):
    """a piece with MARGIN on each side -> the piece alone, at MARIME: every column where it was, so the joins stay exact, and
    the bottom row at the bottom (what the height lacks to divide by four is empty, on top)"""
    H, W = a.shape[0], a.shape[1] - 2 * MARGIN
    w = round(W * MARIME / 4) * 4
    unit = W // math.gcd(w, W)                                                # so many columns become a whole number of columns
    p = MARGIN // unit * unit
    h = math.ceil(H * w / W / 4) * 4
    a = a[:, MARGIN - p:MARGIN + W + p]
    a = np.concatenate([np.zeros((max(0, round(h * W / w) - H), a.shape[1], 4), np.float32), a])
    A = a[..., 3:] / 255
    chan = np.concatenate([a[..., :3] * A, A * 255], -1)                       # what is transparent gives its colour to nobody
    size = (a.shape[1] // unit * (unit * w // W), h)
    b = np.stack([np.asarray(Image.fromarray(chan[..., i]).resize(size, Image.BICUBIC)) for i in range(4)], -1)
    b = b[:, p * w // W:p * w // W + w]
    A = np.clip(b[..., 3:], 0, 255)
    return np.concatenate([np.clip(b[..., :3] * 255 / np.maximum(A, 1), 0, 255) * (A > 0.5), A], -1)


def write(png, arr):
    arr = smaller(arr)
    d = os.path.join(OUT, copy_name(png))
    os.makedirs(os.path.dirname(d), exist_ok=True)
    Image.fromarray((arr + 0.5).astype(np.uint8)).save(d)
    print("  " + d.replace("\\", "/"), flush=True)


loops, strips = [], []
for s in a.spec or sorted(glob.glob("Surse/Fundaluri/**/*.txt", recursive=True)):
    l, t = read_spec(s)
    loops += [x for x in l if x not in loops]
    strips += [x for x in t if x not in strips]
missing = [p for p in loops + [x.lstrip("@").rstrip("*") for t in strips for x in t] if not os.path.exists(os.path.join(a.art, p))]
if missing:
    raise SystemExit("not there: " + ", ".join(sorted(set(missing))))

with ThreadPoolExecutor(4) as pool:   # (only the writing of the files waits on the disk)
    jobs = []
    for png in loops:
        if not due(png):
            continue
        im = image(png)
        w = np.concatenate([im[:, -MARGIN:], im, im[:, :MARGIN]], 1).astype(np.float32)
        if FRUNZE in png:
            w = crumbs(w)
        k, e = strength(png)
        n = np.ones(w.shape[1], np.float32)
        jobs.append(pool.submit(write, png, clear(w, k * n, e * n)))
    done = {}
    for t in strips:
        A, B = t[0].rstrip("*"), t[-1].rstrip("*")
        fixed = [x.lstrip("@") for x in t[1:-1]]
        if any(done.get(p, t) != t for p in fixed):
            raise SystemExit("a piece stands in two different strips: " + str(t))
        done.update({p: t for p in fixed})
        if not any(due(p) for p in fixed):
            continue
        parts = [image(A)[:, -MARGIN:]] + [image(p) for p in fixed] + [image(B)[:, :MARGIN]]
        row = np.concatenate(parts, 1).astype(np.float32)
        if FRUNZE in A or FRUNZE in B:
            row = crumbs(row)
        at = np.cumsum([0] + [p.shape[1] for p in parts])
        mid = 1 + next(i for i, x in enumerate(t[1:-1]) if x.startswith("@"))
        s = smooth((np.arange(row.shape[1], dtype=np.float32) - at[mid]) / (at[mid + 1] - at[mid]))   # from the one land's to the other's
        (kA, eA), (kB, eB) = strength(A), strength(B)
        k, e = kA + (kB - kA) * s, eA + (eB - eA) * s
        for i, p in enumerate(fixed, 1):
            x0, x1 = at[i] - MARGIN, at[i + 1] + MARGIN
            jobs.append(pool.submit(write, p, clear(row[:, x0:x1], k[x0:x1], e[x0:x1])))
        for p in fixed:
            images.pop(p, None)
    for j in jobs:
        j.result()
print(f"{len(jobs)} copies made; {len(loops)} repeating pictures and {len(strips)} strips in the specs")
