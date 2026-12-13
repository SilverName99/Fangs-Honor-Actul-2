"""Cleans a picture made on a transparent background before it goes into the game.

Usage: python curata_desen.py in.png out.png [--margin 4] [--denoise 0] [--specks 300] [--alpha 10,245] [--max 0]

- Alpha: at or below the first value it goes to 0, at or above the second to 255. A picture saved with a palette keeps
  its figure at 252-253 and a ring of nearly invisible pixels at 1 round it.
- Specks: visible bits not joined to the figure and smaller than --specks pixels go.
- --denoise H smooths the grain of a picture saved with a 256-colour palette (dithering), keeping its edges (OpenCV
  fast non-local means, in colour, strength H; 5 is gentle). The transparent pixels first take the colours of the
  edge beside them, so the edge does not darken. 0: off.
- It is cropped to what is visible with --margin pixels of empty border: a whole figure keeps its feet off the
  bottom edge, so the fight does not take it for a picture cut at the knees.
- --max N scales it down so its longer side is at most N (0: as it is).
"""
import argparse

import cv2
import numpy as np
from PIL import Image

p = argparse.ArgumentParser()
p.add_argument("src")
p.add_argument("dst")
p.add_argument("--margin", type=int, default=4)
p.add_argument("--denoise", type=float, default=0)
p.add_argument("--specks", type=int, default=300)
p.add_argument("--alpha", default="10,245")
p.add_argument("--max", type=int, default=0)
a = p.parse_args()

im = np.array(Image.open(a.src).convert("RGBA"))
lo, hi = map(int, a.alpha.split(","))
al = im[..., 3]
al[al <= lo] = 0
al[al >= hi] = 255

# specks: keep the biggest visible part and everything big enough
n, lab, st, _ = cv2.connectedComponentsWithStats((al > 0).astype(np.uint8), connectivity=8)
dropped = 0
if n > 1:
    biggest = 1 + int(np.argmax(st[1:, cv2.CC_STAT_AREA]))
    for k in range(1, n):
        if k != biggest and st[k, cv2.CC_STAT_AREA] < a.specks:
            al[lab == k] = 0
            dropped += int(st[k, cv2.CC_STAT_AREA])

if a.denoise > 0:
    # bleed the edge colours into the transparent pixels, then smooth the colours and keep the alpha
    w = (al / 255.0).astype(np.float32)[..., None]
    rgb = im[..., :3].astype(np.float32)
    num = cv2.GaussianBlur(rgb * w, (0, 0), 3)
    den = cv2.GaussianBlur(w[..., 0], (0, 0), 3)[..., None] + 1e-4
    bled = np.where(w > 0.99, rgb, rgb * w + (num / den) * (1 - w))
    bgr = cv2.cvtColor(np.clip(bled, 0, 255).astype(np.uint8), cv2.COLOR_RGB2BGR)
    h = float(a.denoise)
    bgr = cv2.fastNlMeansDenoisingColored(bgr, None, h, h, 5, 15)
    im[..., :3] = cv2.cvtColor(bgr, cv2.COLOR_BGR2RGB)

ys, xs = np.nonzero(al > 0)
m = a.margin
x0, y0 = max(0, xs.min() - m), max(0, ys.min() - m)
x1, y1 = min(im.shape[1], xs.max() + 1 + m), min(im.shape[0], ys.max() + 1 + m)
crop = np.zeros((ys.max() - ys.min() + 1 + 2 * m, xs.max() - xs.min() + 1 + 2 * m, 4), np.uint8)
oy, ox = m - (ys.min() - y0), m - (xs.min() - x0)
crop[oy:oy + (y1 - y0), ox:ox + (x1 - x0)] = im[y0:y1, x0:x1]
out = Image.fromarray(crop)
if a.max and max(out.size) > a.max:
    k = a.max / max(out.size)
    out = out.resize((round(out.width * k), round(out.height * k)), Image.LANCZOS)
out.save(a.dst)
print(f"{a.src} -> {a.dst}: {out.width}x{out.height}, {dropped} speck px dropped" + (f", denoised {a.denoise:g}" if a.denoise else ""))
