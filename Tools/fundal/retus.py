"""Small retouches on a background layer after its mirror axes are repainted (Tools/fundal/axa_oglinda.py), each
for a flaw the author saw in the game (15 December 2026). Every command reads a layer and writes the retouched copy.

  jos-cald IN OUT --rows Y0,Y1
      a greyish haze at the bottom of a far layer (a repaint) is pulled toward the warm colour the same rows have
      elsewhere, from row Y0 (none) to Y1 (all of it) and below; the texture stays. (Plains far layer.)
  dezalbeste IN OUT --rows Y0,Y1,Y2,Y3 [--putere 1] [--intunecare 0.06]
      pale, washed-out (whitish) fields on a band of rows get the warm tint of the golden pixels near them: each pixel
      keeps its lightness and takes the tint, the more the less warm it was; from none at row Y0 to all of it at Y1,
      all of it to Y2, none again at Y3. --putere scales it, --intunecare darkens what changed a little; --prag-auriu
      (0.55) is how warm a pixel must be (red minus blue, over its lightness) for its tint to count: higher, a
      stronger gold. (Fields middle layer: the far fields right under the far layer.)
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
  taie-ceata IN OUT --rows R --pastreaza inceput|sfarsit [--lat 1000]
      on a transition strip (Tools/fundal/trecere.py), the see-through haze at the top (rows 0..R, opacity under 200)
      is cut away, as on the plains, but not on the --lat px of fields at the strip's start or end, whose edge was
      softened on purpose, with a 100 px ramp between. (Plains <-> fields strips.)
  umple-jos IN OUT --pana-la-rand R
      a ragged bottom edge that rides high in places (a repaint) leaves a gap above the road's verge where the sky
      shows: in every column whose solid part ends above row R, what is below it down to row R is filled with the
      same column mirrored upward from 6 rows above the edge (its highest point nearby), so the pale fringe the
      cut-out left on the edge goes too; small see-through holes just above take the colour above them. Below R,
      nothing changes. (Forest middle layer.)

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


def dezalbeste(a, y0, y1, y2, y3, putere, intunecare, prag_auriu=0.55):
    H, W = a.shape[:2]
    rgb = a[..., :3]
    lum = np.maximum(rgb @ LUM, 1)[..., None]
    warm = (rgb[..., 0] - rgb[..., 2]) / lum[..., 0]                 # how warm (red over blue, for the lightness)
    solid = a[..., 3] > 200
    ys = np.arange(H)
    ry = np.minimum(np.clip((ys - y0) / (y1 - y0), 0, 1), np.clip((y3 - ys) / (y3 - y2), 0, 1))
    ry = ry * ry * (3 - 2 * ry)
    gold = solid & (warm > prag_auriu)                                # the golden pixels: their tint
    sub, m = (rgb / lum)[y1:y3 + 40], gold[y1:y3 + 40]
    fall = np.median(sub[m], 0) if m.sum() > 500 else np.array([1.3, 1.0, 0.6])
    tint = np.tile(fall.astype(np.float32), (H, 1))
    for y in range(max(0, y0 - 2), min(H, y3 + 2)):
        m = gold[max(0, y - 15):y + 16]
        tint[y] = np.median((rgb / lum)[max(0, y - 15):y + 16][m], 0) if m.sum() > 300 else fall
    tint = cv2.GaussianBlur(tint[:, None, :], (0, 0), sigmaX=0.1, sigmaY=4)[:, 0, :]
    target = (tint[:, None, 0] - tint[:, None, 2]) / (tint[:, None, :] @ LUM)
    w = np.clip((target - warm) / np.maximum(target, 0.1), 0, 1) * ry[:, None] * putere
    w = wrap_blur(w, W, 2)
    new = lum * tint[:, None, :] * (1 - intunecare * w[..., None])
    a[..., :3] = np.clip(rgb * (1 - w[..., None]) + new * w[..., None], 0, 255)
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


def taie_ceata(a, R, keep, lat):
    W = a.shape[1]
    al = a[:R, :, 3].copy()
    cut = np.where(al < 200, 0, al)
    w = np.ones(W, np.float32)
    if keep == "sfarsit":
        w[W - lat:] = 0
        w[W - lat - 100:W - lat] = np.linspace(1, 0, 100)
    else:
        w[:lat] = 0
        w[lat:lat + 100] = np.linspace(0, 1, 100)
    a[:R, :, 3] = np.floor(cut * w[None, :] + al * (1 - w[None, :]))
    return a


def umple_jos(a, R):
    H, W = a.shape[:2]
    al = a[..., 3]
    solid = al >= 250
    ys = np.arange(H)[:, None]
    e = np.where(solid.any(0), (solid * ys).max(0), -1)                        # last solid row per column
    k = 9                                                                         # edge smoothed toward its highest
    ep = np.concatenate([e[-k:], e, e[:k]])
    ep = np.where(ep < 0, H, ep)
    b = np.min(np.lib.stride_tricks.sliding_window_view(ep, 2 * k + 1), 1) - 6    # above the pale rows of the cut
    cols = (e >= 0) & (b < R)
    src = np.clip(2 * b[None, :] - ys, 0, H - 1)                                 # the column mirrored up from b
    fill = np.take_along_axis(a[..., :3], np.repeat(src[..., None], 3, 2), 0)
    zone = (ys > b[None, :]) & (ys <= R) & cols[None, :]
    fa = np.where(zone, 255.0, 0.0)
    for y in range(R + 1, min(H, R + 7)):                                         # no hard line under it
        fa[y] = np.where(cols, 255.0 * (1 - (y - R) / 7), 0)
        fill[y] = fill[R]
    t = np.where(zone, 0.0, al / 255.0)                                          # the pale fringe of the cut goes
    al = t * 255.0
    outa = al + fa * (1 - t)
    rgb = (a[..., :3] * t[..., None] + fill * (fa / 255.0 * (1 - t))[..., None]) / np.maximum(outa / 255.0, 1e-6)[..., None]
    a[..., :3] = np.where(outa[..., None] > 0, rgb, a[..., :3])
    a[..., 3] = outa
    top = R - 120                                    # small see-through holes left just above it: the colour above them
    n, lab, st, _ = cv2.connectedComponentsWithStats((a[top:R, :, 3] < 250).astype(np.uint8), connectivity=8)
    for i in range(1, n):
        if st[i, 1] > 0 and st[i, 4] < 500:
            for y, x in sorted(zip(*np.where(lab == i))):
                a[top + y, x, :3] = a[top + y - 1, x, :3]
                a[top + y, x, 3] = 255
    return a


ap = argparse.ArgumentParser()
ap.add_argument("cmd", choices=["jos-cald", "dezalbeste", "margine-calda", "margine-moale", "margine-cer", "nuanta", "acopera",
                                "franjuri-jos", "umple-jos", "taie-ceata"])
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
ap.add_argument("--lat", type=int, default=None)
ap.add_argument("--pana-la-rand", type=int, default=0)
ap.add_argument("--putere", type=float, default=1.0)
ap.add_argument("--intunecare", type=float, default=0.06)
ap.add_argument("--prag-auriu", type=float, default=0.55)
ap.add_argument("--pastreaza", choices=["inceput", "sfarsit"], default="inceput")
args = ap.parse_args()
img = load(args.src)
rows = [int(v) for v in args.rows.split(",")] if args.rows else [0, 0]
r0, r1 = (rows + [0])[:2]
if args.cmd == "jos-cald":
    img = jos_cald(img, r0, r1)
elif args.cmd == "dezalbeste":
    img = dezalbeste(img, *rows[:4], args.putere, args.intunecare, args.prag_auriu)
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
elif args.cmd == "taie-ceata":
    img = taie_ceata(img, r0, args.pastreaza, args.lat or 1000)
elif args.cmd == "umple-jos":
    img = umple_jos(img, args.pana_la_rand)
else:
    img = franjuri_jos(img, pairs(args.x), args.de_la_rand, args.lat or 5)
save(img, args.dst)
print(f"{args.dst}: {args.cmd}")
