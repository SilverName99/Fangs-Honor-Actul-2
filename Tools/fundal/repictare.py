"""Have one spot of a background layer repainted (Nano Banana 3 on Higgsfield, with a mask), even where two pieces meet:
a seam left where trecere.py joined two different paintings, a smudged patch. The spot is given in the coordinates of
the pieces laid side by side (e.g. a transition strip's _Inainte piece, then the strip), so the repaint sees what is on
both sides of a piece's edge.

  1. python repictare.py pregateste piece1.png[,piece2.png...] strip.png mask.png --x X --rows R0 --masca X0,X1,Y0[,Y1]
     cuts out a strip 1800 px wide centred on column X, from row R0 down, laid over a flat sky colour, and a mask, white
     from column X0 to X1 and from row Y0 (to Y1, or to the bottom): the only part that may change.
  2. repaint strip.png with mask.png (Nano Banana 3, 2k, aspect auto: it keeps what is outside the mask).
  3. python repictare.py lipeste piece1.png[,piece2.png...] repaint.png out1.png[,out2.png...] --x X --rows R0 --masca ...
     puts the masked part of the repaint back: brought to the light of the picture just left and right of the mask
     (row by row, from one side to the other), faded in over --pana px (24) at the mask's edges; the opacity stays the
     picture's, and the sky colour is taken back out where it is see-through. Every piece is written again (out1 for
     piece1...), the untouched ones unchanged.
"""
import argparse

import cv2
import numpy as np
from PIL import Image

SKY = np.array([120, 150, 195], np.float32)
HALF = 900


def pieces(spec):
    ims = [np.array(Image.open(p).convert("RGBA")).astype(np.float32) for p in spec.split(",")]
    assert len({im.shape[0] for im in ims}) == 1, "the pieces must have one height"
    return ims, np.concatenate(ims, 1)


def window(a, C):
    xs = a.x - HALF
    assert xs >= 0 and a.x + HALF <= C.shape[1], "the strip must lie inside the pieces"
    x0, x1, y0 = (int(v) for v in a.masca.split(",")[:3])
    y1 = int(a.masca.split(",")[3]) if len(a.masca.split(",")) > 3 else C.shape[0]
    return xs, x0 - xs, x1 - xs, y0 - a.rows, y1 - a.rows


def pregateste(a):
    _, C = pieces(a.piese)
    xs, mx0, mx1, my0, my1 = window(a, C)
    crop = C[a.rows:, xs:xs + 2 * HALF]
    al = crop[..., 3:4] / 255
    Image.fromarray((crop[..., :3] * al + SKY * (1 - al)).astype(np.uint8)).save(a.strip)
    m = np.zeros(crop.shape[:2], np.uint8)
    m[my0:my1, mx0:mx1] = 255
    Image.fromarray(m).save(a.mask)
    print(f"{a.strip}: {crop.shape[1]}x{crop.shape[0]}, mask x {mx0}..{mx1}, rows {my0}..{my1}")


def lipeste(a):
    ims, C = pieces(a.piese)
    xs, mx0, mx1, my0, my1 = window(a, C)
    o = C[a.rows:, xs:xs + 2 * HALF].copy()
    h = o.shape[0]
    al = o[..., 3:4] / 255
    oc = o[..., :3] * al + SKY * (1 - al)
    g = np.array(Image.open(a.repaint).convert("RGB").resize((2 * HALF, h), Image.LANCZOS)).astype(np.float32)

    def side(x0, x1):                                     # how much lighter the picture is than the repaint, per row
        d = oc[:, x0:x1].mean(1) - g[:, x0:x1].mean(1)
        return cv2.GaussianBlur(d.reshape(-1, 1, 3), (0, 0), sigmaX=0.1, sigmaY=8).reshape(-1, 3)
    dl, dr = side(max(mx0 - 40, 0), max(mx0 - 4, 1)), side(mx1 + 4, min(mx1 + 40, 2 * HALF))
    x = np.arange(2 * HALF, dtype=np.float32)
    t = np.clip((x - mx0) / max(mx1 - mx0, 1), 0, 1)[None, :, None]
    g = g + dl[:, None, :] * (1 - t) + dr[:, None, :] * t
    y = np.arange(h, dtype=np.float32)
    p = float(a.pana)
    wx = np.clip(np.minimum(x - mx0, mx1 - 1 - x) / p, 0, 1)
    top = np.clip((y - my0) / p, 0, 1)
    bot = np.clip((my1 - 1 - y) / p, 0, 1) if my1 < h else (y < my1).astype(np.float32)
    w = (wx[None, :] * np.minimum(top, bot)[:, None])
    w = (w * w * (3 - 2 * w))[..., None]
    mix = oc * (1 - w) + g * w
    aa = o[..., 3:4] / 255.0
    o[..., :3] = np.clip(np.where(aa > 0.15, (mix - SKY * (1 - aa)) / np.maximum(aa, 0.15), o[..., :3]), 0, 255)
    C[a.rows:, xs:xs + 2 * HALF] = o
    outs = a.iesire.split(",")
    assert len(outs) == len(ims), "one output for each piece"
    x0 = 0
    for im, out in zip(ims, outs):
        Image.fromarray(np.clip(C[:, x0:x0 + im.shape[1]], 0, 255).astype(np.uint8)).save(out)
        x0 += im.shape[1]
    print(f"{a.iesire}: repaint put back at x {xs + mx0}..{xs + mx1} of the pieces")


ap = argparse.ArgumentParser()
sub = ap.add_subparsers(dest="cmd", required=True)
p1 = sub.add_parser("pregateste")
p1.add_argument("piese")
p1.add_argument("strip")
p1.add_argument("mask")
p2 = sub.add_parser("lipeste")
p2.add_argument("piese")
p2.add_argument("repaint")
p2.add_argument("iesire")
p2.add_argument("--pana", type=int, default=24)
for p in (p1, p2):
    p.add_argument("--x", type=int, required=True)
    p.add_argument("--rows", type=int, required=True)
    p.add_argument("--masca", required=True)
a = ap.parse_args()
pregateste(a) if a.cmd == "pregateste" else lipeste(a)
