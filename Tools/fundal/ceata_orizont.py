"""Lay a band of haze over the top of a far background layer: its holes and dips fill with haze, the land under the
top gets hazier toward it, and the whole top fades into the sky, the same along the whole width. Hides the cut-off
silhouettes of distant hills (a shadow ending like a rock's peak).

Usage: python ceata_orizont.py in.png out.png [--color-rows 1030,1070] [--fill 975,65] [--front 990,85,0.85] [--fade 990,70]
                                              [--color R,G,B]
  --color-rows  rows whose opaque pixels give the haze colour (their mean)
  --fill        y0,h: behind the image a haze backdrop whose opacity rises from 0 at y0 to 1 at y0+h (fills the dips)
  --front       y0,h,k: haze laid over the land, strength k at y0 and above, falling to 0 at y0+h
  --fade        y0,h: the opacity of everything rises from 0 at y0 to full at y0+h (the top fades into the sky)
  --color       the haze's colour itself, instead of the rows' mean (e.g. the sky's at the horizon, as the game shows it)
"""
import argparse

import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--color-rows", default="1030,1070")
ap.add_argument("--fill", default="975,65")
ap.add_argument("--front", default="990,85,0.85")
ap.add_argument("--fade", default="990,70")
ap.add_argument("--color", default="")
a = ap.parse_args()


def ss(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


im = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
H, W = im.shape[:2]
y = np.arange(H, dtype=np.float32)[:, None]
r0, r1 = (int(v) for v in a.color_rows.split(","))
band = im[r0:r1]
op = band[..., 3] > 250
haze = band[..., :3][op].mean(0)
if a.color:   # a colour given instead: e.g. the sky's at the horizon, so the land melts into the sky, not into a pale band
    haze = np.array([float(v) for v in a.color.split(",")], np.float32)
f0, fh = (float(v) for v in a.fill.split(","))
ah = ss((y - f0) / fh)                                       # backdrop opacity per row
al = im[..., 3:4] / 255.0
rgb = im[..., :3] * al + haze * ah[..., None] * (1 - al)
alpha = al + ah[..., None] * (1 - al)
rgb = np.where(alpha > 1e-4, rgb / np.maximum(alpha, 1e-4), haze)
q0, qh, k = (float(v) for v in a.front.split(","))
fata = ((1 - ss((y - q0) / qh)) * k)[..., None]
rgb = rgb * (1 - fata) + haze * fata
d0, dh = (float(v) for v in a.fade.split(","))
alpha = alpha * ss((y - d0) / dh)[..., None]
out = np.concatenate([rgb, alpha * 255], axis=2)
Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)).save(a.dst)
print(f"{a.dst}: haze colour {tuple(int(v) for v in haze)}")
