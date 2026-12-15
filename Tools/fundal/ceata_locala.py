"""Lay a soft, local haze over a few places of a background layer: over the joins of a repainted mirror axis (asked by
the author, 15 December 2026: "put an effect over it"), so a seam or a last trace of the mirror melts away.

Each place gets a haze of one colour, strongest at its centre column and fading out to the sides (a Gaussian of --latime
px), only on the rows --rows y0,y1,y2,y3: rising from 0 at y0 to full at y1, full to y2, falling to 0 at y3. The layer
repeats, so a place near one end also reaches over the other end. The opacity is not changed: the haze only lies over
what is there.

Usage: python ceata_locala.py in.png out.png --x 6150,820,3030,3900 --latime 170 --rows 990,1040,1090,1140
                               --culoare 170,158,152 --tarie 0.22
"""
import argparse

import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--x", required=True)
ap.add_argument("--latime", type=float, default=170)
ap.add_argument("--rows", required=True)
ap.add_argument("--culoare", required=True)
ap.add_argument("--tarie", type=float, default=0.22)
a = ap.parse_args()

im = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
H, W = im.shape[:2]
xs = np.arange(W, dtype=np.float32)
k = np.zeros(W, np.float32)
for c in (float(v) for v in a.x.split(",")):
    d = np.abs(xs - c)
    d = np.minimum(d, W - d)                                   # the layer wraps round
    k = np.maximum(k, np.exp(-0.5 * (d / a.latime) ** 2))
y0, y1, y2, y3 = (float(v) for v in a.rows.split(","))
y = np.arange(H, dtype=np.float32)


def ss(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


v = ss((y - y0) / max(y1 - y0, 1)) * (1 - ss((y - y2) / max(y3 - y2, 1)))
t = (a.tarie * v[:, None] * k[None, :])[..., None]
col = np.array([float(c) for c in a.culoare.split(",")], np.float32)
im[..., :3] = im[..., :3] * (1 - t) + col * t
Image.fromarray(np.clip(im + 0.5, 0, 255).astype(np.uint8), "RGBA").save(a.dst)
print(f"{a.dst}: haze {col.astype(int).tolist()} up to {a.tarie:g} at x {a.x}, rows {a.rows}")
