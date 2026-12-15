"""Break the symmetry at a mirror axis of a layer made with oglinda.py, by having one side of the axis repainted.

A mirrored layer has two axes: at its end (x = 0, where it meets its next copy) and in its middle (x = W/2). Near an
axis a distinct thing shows twice, face to face (a tree, a copse, a bush), and slanted lines meet in a V. The fix is to
repaint the right side of the axis with an inpainting model and a mask (FLUX 3.1 Image on Higgsfield: the first image is
the strip, the mask is white where it may change), so the left side keeps the picture and the right side gets something
else. Both sides are the same picture, so the repaint only has to continue it, not join two different ones.

  1. python axa_oglinda.py pregateste layer.png strip.png mask.png --axa capat|mijloc --rows R0 --mask-top M0 [--sterge-deasupra Y]
     cuts out an 1800 px wide strip around the axis, from row R0 down, laid over a flat sky colour, and a mask over the
     right side (from 150 px left of the axis to 900 px right of it), from row M0 down. --sterge-deasupra Y (for a layer
     whose land starts at row Y, with trees standing above it) takes out what stands above row Y on the right side
     first, so the repaint does not continue a tree that should go.
  2. repaint strip.png with mask.png (prompt: continue the left side, clearly different from it, not a mirror of it).
  3. python axa_oglinda.py lipeste layer.png repaint.png out.png --axa capat|mijloc --rows R0 [--ceata-pana Y | --sterge-deasupra Y] [--acopera x0,x1,y0,y1,dx]
     puts the repaint back: its light is evened toward the mask's left edge and toward the layer at the strip's right
     edge, it is joined on the right along the path where it differs least from the layer (no wide blend, so nothing
     ghosts), and the sky colour is taken back out. --ceata-pana Y (a far layer whose top fades into a level haze) gives
     the repainted rows above Y the layer's usual opacity for each row, so the haze edge stays level; --sterge-deasupra Y
     makes what stood above row Y on the right side see-through, as in step 1. --acopera covers a leftover the repaint
     kept (e.g. a cut-off trunk) with the same rows copied from dx px aside, softly. --cheie rebuilds the opacity of the
     repainted part from the sky colour instead (for a layer whose top is not level, rolling hills or a forest outline,
     where the repaint may take a tree away or change the outline): the sky the repaint kept is measured in its top rows,
     and whatever differs from it is opaque. --contrast N also brings the repaint's contrast to the left side's at the
     mask's edge, fading out over N px (a repaint clearer than the hazy picture beside it). --cheie-plata keys the
     same way, but measures the sky in the gaps that kept the strip's flat blue, wherever they are, and fades the opacity
     over a wider range of colours: a layer with no sky along its top (tall trunks whose crowns leave the image), where
     light rays and haze between the trunks are see-through. Put the strip's top row above everything that stands out (--rows) and the
     mask from that row too (--mask-top), so the repaint may also paint sky where a tree stood.
  --deplasare D (in both steps) moves the strip D px to the right of the axis (the mask still starts 150 px left of
  the axis), for something on the right side too wide for 900 px, e.g. a big oak.
"""
import argparse

import cv2
import numpy as np
from PIL import Image

SKY = np.array([120, 150, 195], np.float32)
HALF = 900          # the strip reaches this far on each side of the axis
LEFT = 150          # the mask starts this far left of the axis


def load(path):
    return np.array(Image.open(path).convert("RGBA")).astype(np.float32)


def centred(im, axa, dep=0):
    """The layer turned so that the strip's middle (the chosen axis, moved right by dep) sits at x = W/2, and the
    shift to turn it back."""
    W = im.shape[1]
    shift = (W // 2 if axa == "capat" else 0) - dep
    return np.roll(im, shift, axis=1), shift


def above_cols(r, y, dep=0):
    """Columns of the strip, right of the axis, where something stands above row y (a tree, bush tops)."""
    ax = r.shape[1] // 2 - dep
    cols = np.where((r[:y, ax:ax + HALF + dep, 3] > 40).sum(0) > 3)[0]
    if len(cols) == 0:
        return None
    return HALF - dep + cols.min() - 20, HALF - dep + min(cols.max() + 20, HALF + dep - 1)


def pregateste(a):
    r, _ = centred(load(a.layer), a.axa, a.deplasare)
    x0 = r.shape[1] // 2 - HALF
    crop = r[a.rows:, x0:x0 + 2 * HALF]
    al = crop[..., 3:4] / 255
    comp = (crop[..., :3] * al + SKY * (1 - al)).astype(np.uint8)
    if a.sterge_deasupra:
        c = above_cols(r, a.sterge_deasupra, a.deplasare)
        if c:
            comp[:a.sterge_deasupra - a.rows, c[0]:c[1]] = SKY.astype(np.uint8)
    Image.fromarray(comp).save(a.strip)
    m = np.zeros(comp.shape[:2], np.uint8)
    m[a.mask_top - a.rows:, HALF - LEFT - a.deplasare:] = 255
    Image.fromarray(m).save(a.mask)
    print(f"{a.strip}: {comp.shape[1]}x{comp.shape[0]}, mask from x {HALF - LEFT - a.deplasare} and row {a.mask_top - a.rows}")


def lipeste(a):
    R, shift = centred(load(a.layer), a.axa, a.deplasare)
    H, W, _ = R.shape
    ax = W // 2
    x0, r0, ml = ax - HALF, a.rows, HALF - LEFT - a.deplasare
    o = R[r0:, x0:x0 + 2 * HALF].copy()
    al = o[..., 3:4] / 255
    oc = o[..., :3] * al + SKY * (1 - al)
    g = np.array(Image.open(a.repaint).convert("RGB").resize((2 * HALF, H - r0), Image.LANCZOS)).astype(np.float32)
    h = g.shape[0]
    g0 = g.copy()                                                            # as painted, for reading its sky
    ra = R[r0:, x0 + 2 * HALF:x0 + 2 * HALF + 40]
    right = ra[..., :3] * (ra[..., 3:4] / 255) + SKY * (1 - ra[..., 3:4] / 255)

    def sm(v):
        return cv2.GaussianBlur(v.reshape(-1, 1, 3), (0, 0), sigmaX=0.1, sigmaY=8).reshape(-1, 3)

    dl = sm(g[:, ml - 40:ml - 5].mean(1) - g[:, ml + 5:ml + 40].mean(1))     # light step at the mask's left edge
    dr = sm(right.mean(1) - g[:, 2 * HALF - 40:].mean(1))                    # and against the layer on the right
    x = np.arange(2 * HALF, dtype=np.float32)
    wl = np.clip(1 - (x - ml) / 350, 0, 1) * (x >= ml)
    wr = np.clip(1 - (2 * HALF - x) / 350, 0, 1)
    g = g + dl[:, None, :] * wl[None, :, None] + dr[:, None, :] * wr[None, :, None]
    if a.contrast:                                       # also bring the repaint's contrast (haze) to the left side's
        def band_std(im, x0, x1):
            return np.maximum(cv2.GaussianBlur(im[:, x0:x1].std(1).reshape(-1, 1, 3), (0, 0), sigmaX=0.1, sigmaY=8).reshape(-1, 3), 2)
        gain = np.clip(band_std(oc, ml - 120, ml - 10) / band_std(g, ml + 10, ml + 120), 0.4, 1.6)
        mean = cv2.GaussianBlur(g, (0, 0), 40)
        k = 1 + (gain[:, None, :] - 1) * np.clip(1 - (x - ml) / a.contrast, 0, 1)[None, :, None] * (x >= ml - 30)[None, :, None]
        g = mean + (g - mean) * k
    lo, hi = 2 * HALF - 200, 2 * HALF                                        # the join on the right: least-difference cut
    cost = np.abs(g[:, lo:hi] - oc[:, lo:hi]).sum(2)
    acc = cost.copy()
    back = np.zeros_like(acc, dtype=np.int32)
    for y in range(1, h):
        p = acc[y - 1]
        st = np.stack([np.r_[np.inf, p[:-1]], p, np.r_[p[1:], np.inf]])
        k = st.argmin(0)
        back[y] = k - 1
        acc[y] += st.min(0)
    cut = np.zeros(h, np.int32)
    cut[-1] = acc[-1].argmin()
    for y in range(h - 1, 0, -1):
        cut[y - 1] = np.clip(cut[y] + back[y, cut[y]], 0, hi - lo - 1)
    cut += lo
    wx = (np.clip((x - ml + 12) / 24, 0, 1)[None, :] * np.clip((cut[:, None] - x[None, :] + 5) / 10, 0, 1))[..., None]
    mix = oc * (1 - wx) + g * wx
    alpha = o[..., 3].copy()
    if a.ceata_pana:
        med = np.median(R[..., 3], axis=1)[r0:]
        rows = np.arange(h) + r0 < a.ceata_pana
        alpha[rows] = alpha[rows] * (1 - wx[rows, :, 0]) + med[rows, None] * wx[rows, :, 0]
    if a.sterge_deasupra:
        c = above_cols(R, a.sterge_deasupra, a.deplasare)
        if c:
            alpha[:a.sterge_deasupra - r0, c[0]:c[1]] = 0
    if a.cheie or a.cheie_plata:
        top = g0[:12, ml:]                                                   # the sky the repaint kept, at its top
        ramp = 20
        if a.cheie_plata:                                                    # or in the gaps, wherever they are
            right = g0[:, ml:].reshape(-1, 3)
            top = right[np.sqrt(((right - SKY) ** 2).sum(1)) < 30][:, None, :]
            ramp = 45
        sky = np.median(top.reshape(-1, 3), axis=0)
        spread = float(np.percentile(np.sqrt(((top - sky) ** 2).sum(2)), 95))
        d = np.minimum(np.sqrt(((g0 - sky) ** 2).sum(2)), np.sqrt(((g0 - SKY) ** 2).sum(2)))
        key = np.clip((d - (spread + 6)) / ramp, 0, 1) * 255
        alpha = alpha * (1 - wx[..., 0]) + key * wx[..., 0]
        mix = mix - (sky - SKY) * (1 - key[..., None] / 255.0) * wx          # the repaint's own sky tint out of the edges
        print(f"sky in the repaint {tuple(int(v) for v in sky)}, spread {spread:.1f}")
    aa = alpha[..., None] / 255.0
    rgb = np.where(aa > 0.15, (mix - SKY * (1 - aa)) / np.maximum(aa, 0.15), o[..., :3])
    o[..., :3] = np.clip(rgb, 0, 255)
    o[..., 3] = alpha
    R[r0:, x0:x0 + 2 * HALF] = o
    out = np.roll(R, -shift, axis=1)
    if a.acopera:
        cx0, cx1, cy0, cy1, dx = (int(v) for v in a.acopera.split(","))
        src = out[cy0:cy1, cx0 + dx:cx1 + dx].copy()
        n = cx1 - cx0
        w = np.clip(np.minimum(np.arange(n), np.arange(n)[::-1]) / 30, 0, 1)[None, :] * \
            np.clip((cy1 - 1 - np.arange(cy1 - cy0)) / 14, 0, 1)[:, None]
        w = (w * w * (3 - 2 * w))[..., None]
        out[cy0:cy1, cx0:cx1] = out[cy0:cy1, cx0:cx1] * (1 - w) + src * w
    Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)).save(a.out)
    print(f"{a.out}: joined on the right between x {cut.min()} and {cut.max()} of the strip")


ap = argparse.ArgumentParser()
sub = ap.add_subparsers(dest="cmd", required=True)
p1 = sub.add_parser("pregateste")
p1.add_argument("layer")
p1.add_argument("strip")
p1.add_argument("mask")
p2 = sub.add_parser("lipeste")
p2.add_argument("layer")
p2.add_argument("repaint")
p2.add_argument("out")
p2.add_argument("--ceata-pana", type=int, default=0)
p2.add_argument("--acopera", default="")
p2.add_argument("--cheie", action="store_true")
p2.add_argument("--cheie-plata", action="store_true")
p2.add_argument("--contrast", type=int, default=0)
for p in (p1, p2):
    p.add_argument("--axa", choices=["capat", "mijloc"], required=True)
    p.add_argument("--rows", type=int, required=True)
    p.add_argument("--sterge-deasupra", type=int, default=0)
    p.add_argument("--deplasare", type=int, default=0)
p1.add_argument("--mask-top", type=int, required=True)
args = ap.parse_args()
pregateste(args) if args.cmd == "pregateste" else lipeste(args)
