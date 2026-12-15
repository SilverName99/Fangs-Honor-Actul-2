"""Small retouches on a background layer after its mirror axes are repainted (Tools/fundal/axa_oglinda.py), each
for a flaw the author saw in the game (15 December 2026). Every command reads a layer and writes the retouched copy.

  jos-cald IN OUT --rows Y0,Y1
      a greyish haze at the bottom of a far layer (a repaint) is pulled toward the warm colour the same rows have
      elsewhere, from row Y0 (none) to Y1 (all of it) and below; the texture stays. (Plains far layer.)
  margine-calda IN OUT --rows Y0,Y1 [--fade 30]
      a grey-blue line on a layer's top edge (a repainted misty horizon) is warmed to the colour the edge has elsewhere,
      on rows Y0..Y1 and fading out below; then the bluish pixels left right on the edge take the colour of the edge
      just below them. Only where the edge is grey; the alpha stays. (Plains middle layer.)
  margine-moale IN OUT --rows Y0,Y1 [--sigma 2.5]
      a cut-out top edge (pale haze clumps with hard outlines) is softened: the edge colour is carried up into the
      transparent pixels and the alpha there blurred; bluish pixels on it take the warm colour below. (Fields.)
  margine-cer IN OUT
      the sky-blue fringe a colour key leaves on a keyed edge: in the columns where the thin edge is greyish (the
      repaints), the edge takes the colour from a little inside; then greyish-blue pixels up to 14 px in take the
      colour of the first warm pixel below them. (Plateau middle layer.)
  nuanta IN OUT --x X0,X1[,X0,X1...] --rows Y0,Y1 (--prag-din ORIG | --albastru [--turcoaz]) [--croma R,G,B]
      a blue cast the repaint gave (a bluish trunk, a bluish crown) is pulled to the warm grey of the layer: the
      pixel keeps its lightness and takes the layer's own tint. --prag-din: the tint and how blue a pixel may be
      before it counts are measured on ORIG (the layer before the repaints, rows 560..760, x 2300..2960; far layer);
      --albastru: it counts from blue = red - 6, fully from 22 bluer, --turcoaz also counts a green-blue cast.
      --croma gives the tint; without it, it is measured on ORIG (--orig, x 2220..2920 of the same rows as the
      layer rolled by half). X may be negative: the layer repeats.
  acopera IN OUT --x X0,X1 --rows Y0,Y1 --dx D --stil umbra|margini|ton
      covers a spot with the same rows copied from D px aside. umbra: a soft blob (the start of a hedge cut by a
      join); margini: soft at both sides and at the bottom (a crown); ton: the copy is first brought to the light,
      colour and opacity around the spot, soft at the sides, top and bottom (a crown in front of a gap).
  franjuri-jos IN OUT --x X0,X1[,...] --de-la-rand Y [--lat 5]
      a light, bluish fringe on a layer's bottom edge (below row Y), in the given columns: those pixels take the
      colour from a little above them.

Usage: python retus.py <command> in.png out.png [options]
"""
import argparse

import cv2
import numpy as np
from PIL import Image

LUM = np.array([0.299, 0.587, 0.114], np.float32)


def load(p):
    return np.array(Image.open(p).convert("RGBA")).astype(np.float32)


def as_saved(a):                       # what a png keeps of it (the steps below were tuned on saved images)
    return np.clip(a, 0, 255).astype(np.uint8).astype(np.float32)


def save(a, p):
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(p)


def wrap_blur(x, W, sx, sy=None):
    if sy is None:
        return cv2.GaussianBlur(np.concatenate([x, x, x], 1), (0, 0), sx)[:, W:2 * W]
    return cv2.GaussianBlur(np.concatenate([x, x, x], 1), (0, 0), sigmaX=sx, sigmaY=sy)[:, W:2 * W]


def pairs(s):
    v = [int(t) for t in s.split(",")]
    return list(zip(v[0::2], v[1::2]))


def jos_cald(a, y0, y1):
    H, W = a.shape[:2]
    rgb = a[..., :3]
    L = np.stack([wrap_blur(rgb[..., c], W, 40) for c in range(3)], -1)
    br = L[..., 2] - L[..., 0]
    warm = br < -60
    T = np.zeros_like(L)
    for y in range(H):
        m = warm[y]
        T[y] = np.median(L[y, m], 0) if m.sum() > 200 else L[y].mean(0)
    T = np.stack([cv2.GaussianBlur(T[..., c], (0, 0), 3) for c in range(3)], -1)
    w = wrap_blur(np.clip((br + 58) / 18, 0, 1), W, 25)          # how grey the broad colour is
    ry = np.clip((np.arange(H) - y0) / (y1 - y0), 0, 1)
    ry = ry * ry * (3 - 2 * ry)
    w = np.clip(w * ry[:, None], 0, 1)
    a[..., :3] = np.clip(rgb * (T / np.maximum(L, 1)) ** w[..., None], 0, 255)
    return a


def margine_calda(a, y0, y1, fade):
    orig = a.copy()
    H, W = a.shape[:2]
    rgb = a[..., :3]
    L = np.stack([wrap_blur(rgb[..., c], W, 15, 0.4) for c in range(3)], -1)   # along the row only
    br = L[..., 2] - L[..., 0]
    c = np.clip((br[y1 - 6:y1 - 1].mean(0) + 62) / 16, 0, 1)                    # how grey the edge is, per column
    c = wrap_blur(c[None], W, 30, 0.4)[0]
    T = np.zeros_like(L)
    for y in range(y0 - 4, min(H, y1 + fade + 4)):
        m = br[y] < -64
        T[y] = np.median(L[y, m], 0) if m.sum() > 300 else L[y].mean(0)
    ys = np.arange(H)
    ry = np.where(ys < y0, 0, np.where(ys <= y1, 1, np.clip(1 - (ys - y1) / fade, 0, 1)))
    w = np.clip(np.repeat(c[None], H, 0) * ry[:, None], 0, 1)
    gain = np.clip((T / np.maximum(L, 1)) ** w[..., None], 0.5, 2.0)
    a[..., :3] = np.where(w[..., None] > 0, np.clip(rgb * gain, 0, 255), rgb)
    a = as_saved(a)
    # bluish pixels right on the edge: the colour of the edge just below, in the same column
    for k, (rows, thr, src_row, only_changed) in enumerate(((range(y0, y1 - 5), -45, y1 - 2, False),
                                                            (range(y0, y1 - 3), -58, y1 - 1, True))):
        src = np.stack([wrap_blur(a[src_row, :, c][None], W, 3, 0.3)[0] for c in range(3)], -1)
        cols = np.abs(a - orig)[y0 + 5:y1 + 2, :, :3].max((0, 2)) > 3 if only_changed else np.ones(W, bool)
        for y in rows:
            px = a[y, :, :3]
            sel = ((px[:, 2] - px[:, 0]) > thr) & (a[y, :, 3] > 0) & cols
            px[sel] = src[sel]
        a = as_saved(a)
    return a


def margine_moale(a, y0, y1, sig):
    H, W = a.shape[:2]
    al = a[..., 3]
    top = np.argmax(al[y0:] >= 200, axis=0) + y0                  # first solid row per column
    for y in range(y0, y1):
        above = y < top
        a[y, above, :3] = a[top[above], np.where(above)[0], :3]
    band = al[y0 - 20:y1 + 20].copy()
    b = wrap_blur(band, W, sig)
    w = np.zeros(band.shape[0]); w[20:-20] = 1
    w = cv2.GaussianBlur(w[:, None], (0, 0), 6)[:, 0][:, None]
    a[y0 - 20:y1 + 20, :, 3] = band * (1 - w) + b * w
    a = as_saved(a)
    for y in range(y0 - 10, y1 + 10):                             # bluish pixels: the warm colour below them
        blu = ((a[y, :, 2] - a[y, :, 0]) > -20) & (a[y, :, 3] > 0)
        for x in np.where(blu)[0]:
            for yy in range(y + 1, min(H, y + 40)):
                p = a[yy, x]
                if p[3] > 200 and p[2] - p[0] < -30:
                    a[y, x, :3] = p[:3]
                    break
    return a


def margine_cer(a):
    H, W = a.shape[:2]
    al = a[..., 3]
    dist = cv2.distanceTransform((al >= 40).astype(np.uint8), cv2.DIST_L2, 3)
    edge = (al > 0) & (dist <= 3.5)
    br = a[..., 2] - a[..., 0]
    colv = np.array([br[edge[:, x], x].mean() if edge[:, x].any() else -80 for x in range(W)])
    colv = wrap_blur(colv[None].astype(np.float32), W, 40, 0.3)[0]
    cols = cv2.dilate((colv > -50).astype(np.uint8)[None], np.ones((1, 121), np.uint8))[0] > 0
    for y, x in zip(*np.where(edge & cols[None, :])):
        for yy in range(y + 3, min(H, y + 40)):
            if dist[yy, x] >= 6 and a[yy, x, 3] > 230:
                a[y, x, :3] = a[yy, x, :3]
                break
    a = as_saved(a)
    al = a[..., 3]
    dist = cv2.distanceTransform((al >= 40).astype(np.uint8), cv2.DIST_L2, 3)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    sky = (b - r > -22) & (b > g - 10)
    for y, x in zip(*np.where((al > 0) & (dist <= 14) & sky)):
        for yy in range(y + 1, min(H, y + 30)):
            p = a[yy, x]
            if p[3] > 200 and not (p[2] - p[0] > -22 and p[2] > p[1] - 10):
                a[y, x, :3] = p[:3]
                break
    return a


def nuanta(a, xs, y0, y1, prag_din, albastru, turcoaz, croma, orig):
    W = a.shape[1]
    if prag_din:
        o = load(prag_din)
        left = o[560:760, 2300:2960]
        m = left[..., 3] > 200
        rgb = left[..., :3][m]
        croma_v = (rgb - (rgb @ LUM)[:, None]).mean(0)
        lim = np.percentile((left[..., 2] - left[..., 0])[m], 99)
    else:
        if croma:
            croma_v = np.array([float(v) for v in croma.split(",")], np.float32)
        else:
            o = np.roll(load(orig), W // 2, axis=1)
            left = o[:, W // 2 - 900:W // 2 - 200]
            m = left[..., 3] > 240
            rgb = left[..., :3][m]
            lum = rgb @ LUM
            sel = (lum > 40) & (lum < 140)
            croma_v = (rgb[sel] - lum[sel, None]).mean(0)
    for x0, x1 in xs:
        sh = -x0 if x0 < 0 else 0                    # a range across the repeat's join: roll it into view
        R = np.roll(a, sh, axis=1)
        reg = R[y0:y1, x0 + sh:x1 + sh]
        rgb = reg[..., :3]
        lum = rgb @ LUM
        br = rgb[..., 2] - rgb[..., 0]
        if prag_din:
            w = np.clip((br - lim) / 12, 0, 1) * (reg[..., 3] > 0)
            target = lum[..., None] + croma_v[None, None, :]
        else:
            v = br + 6
            if turcoaz:
                v = np.maximum(v, (rgb[..., 1] + rgb[..., 2]) / 2 - rgb[..., 0] - 4)
            w = np.clip(v / 22, 0, 1) * (reg[..., 3] > 0)
            target = lum[..., None] + croma_v[None, None, :] * np.clip(lum / 90, 0.3, 1.3)[..., None]
        w = cv2.GaussianBlur(w, (0, 0), 1.5)
        reg[..., :3] = rgb * (1 - w[..., None]) + target * w[..., None]
        R[y0:y1, x0 + sh:x1 + sh] = reg
        a = np.roll(R, -sh, axis=1)
    return a


def acopera(a, x0, x1, y0, y1, dx, stil):
    W = a.shape[1]
    sh = max(0, -min(x0, x0 + dx)) + 200            # roll so the spot and its source are both in view
    R = np.roll(a, sh, axis=1)
    x0, x1 = x0 + sh, x1 + sh
    if stil == "umbra":
        m = np.zeros(R.shape[:2], np.float32)
        m[y0:y1, x0:x1] = 1
        m = np.clip(cv2.GaussianBlur(m, (0, 0), 6) * 1.6, 0, 1)
        big = R.copy()
        ys, xs = np.mgrid[y0 - 20:y1 + 20, x0 - 20:x1 + 20]
        big[y0 - 20:y1 + 20, x0 - 20:x1 + 20] = R[ys, xs + dx]
        R[..., :3] = R[..., :3] * (1 - m[..., None]) + big[..., :3] * m[..., None]
    elif stil == "margini":
        src = R[y0:y1, x0 + dx:x1 + dx].copy()
        n = x1 - x0
        wx = np.clip(np.minimum(np.arange(n), np.arange(n)[::-1]) / 40, 0, 1)[None, :]
        wy = np.clip((y1 - 1 - np.arange(y1 - y0)) / 60, 0, 1)[:, None]
        ww = wx * wy
        ww = (ww * ww * (3 - 2 * ww))[..., None]
        R[y0:y1, x0:x1] = R[y0:y1, x0:x1] * (1 - ww) + src * ww
    else:
        pad = 60
        dst = R[y0 - pad:y1 + pad, x0 - pad:x1 + pad].copy()
        src = R[y0 - pad:y1 + pad, x0 - pad + dx:x1 + pad + dx].copy()

        def prem(v):
            return v[..., :3] * (v[..., 3:] / 255)

        def lf(v):
            return cv2.GaussianBlur(v, (0, 0), 28)
        src_p = prem(src) * np.clip((lf(prem(dst)) + 4) / (lf(prem(src)) + 4), 0.6, 1.6)
        src_a = np.clip(src[..., 3] * np.clip((lf(dst[..., 3]) + 4) / (lf(src[..., 3]) + 4), 0.7, 1.4), 0, 255)
        src2 = np.dstack([np.where(src_a[..., None] > 1, src_p / np.maximum(src_a[..., None] / 255, 1e-3), src[..., :3]), src_a])
        n, h = x1 - x0, y1 - y0
        wx = np.minimum(np.clip(np.arange(n) / 22, 0, 1), np.clip((n - 1 - np.arange(n)) / 12, 0, 1))[None, :]
        wy = np.clip(np.minimum(np.arange(h), np.arange(h)[::-1]) / 50, 0, 1)[:, None]
        ww = wx * wy
        ww = (ww * ww * (3 - 2 * ww))[..., None]
        R[y0:y1, x0:x1] = R[y0:y1, x0:x1] * (1 - ww) + src2[pad:-pad, pad:-pad] * ww
    return np.roll(R, -sh, axis=1)


def franjuri_jos(a, xs, y_from, lat):
    H, W = a.shape[:2]
    cols = np.zeros(W, bool)
    for x0, x1 in xs:
        cols[np.arange(x0, x1) % W] = True
    keep = a[:y_from].copy()
    al = a[..., 3]
    dist = cv2.distanceTransform((al >= 40).astype(np.uint8), cv2.DIST_L2, 3)

    def light(r, g, b):
        return (b - r > -25) & (b > g - 12)
    zone = (al > 0) & (dist <= lat) & light(a[..., 0], a[..., 1], a[..., 2]) & cols[None, :]
    for y, x in zip(*np.where(zone)):
        for yy in range(y - 3, y - 40, -1):
            if 0 <= yy < H and dist[yy, x] >= lat + 2 and a[yy, x, 3] > 230 and not light(*a[yy, x, :3]):
                a[y, x, :3] = a[yy, x, :3]
                break
    a[:y_from] = keep
    return a


ap = argparse.ArgumentParser()
ap.add_argument("cmd", choices=["jos-cald", "margine-calda", "margine-moale", "margine-cer", "nuanta", "acopera",
                                "franjuri-jos"])
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--rows", default="")
ap.add_argument("--fade", type=int, default=30)
ap.add_argument("--sigma", type=float, default=2.5)
ap.add_argument("--x", default="")
ap.add_argument("--dx", type=int, default=0)
ap.add_argument("--stil", choices=["umbra", "margini", "ton"], default="ton")
ap.add_argument("--prag-din", default="")
ap.add_argument("--albastru", action="store_true")
ap.add_argument("--turcoaz", action="store_true")
ap.add_argument("--croma", default="")
ap.add_argument("--orig", default="")
ap.add_argument("--de-la-rand", type=int, default=0)
ap.add_argument("--lat", type=int, default=5)
args = ap.parse_args()
img = load(args.src)
r0, r1 = (int(v) for v in args.rows.split(",")) if args.rows else (0, 0)
if args.cmd == "jos-cald":
    img = jos_cald(img, r0, r1)
elif args.cmd == "margine-calda":
    img = margine_calda(img, r0, r1, args.fade)
elif args.cmd == "margine-moale":
    img = margine_moale(img, r0, r1, args.sigma)
elif args.cmd == "margine-cer":
    img = margine_cer(img)
elif args.cmd == "nuanta":
    img = nuanta(img, pairs(args.x), r0, r1, args.prag_din, args.albastru, args.turcoaz, args.croma, args.orig)
elif args.cmd == "acopera":
    (x0, x1), = pairs(args.x)
    img = acopera(img, x0, x1, r0, r1, args.dx, args.stil)
else:
    img = franjuri_jos(img, pairs(args.x), args.de_la_rand, args.lat)
save(img, args.dst)
print(f"{args.dst}: {args.cmd}")
