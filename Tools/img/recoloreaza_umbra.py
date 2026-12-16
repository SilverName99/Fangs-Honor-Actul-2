"""Turn a dark patch of a drawing into the cloth beside it: inside a box, the pixels darker than --max-luma take the mean
colour of a sample of the cloth (another box), a little darker (--umbra), keeping their own light and shade as a weak
texture. The shape and the opacity stay. For the shadow under Elian's front hem, between the robe's lower layer and
his front boot: alone, it hung under the hem as a dark strip when the boot went back; the author wants robe there
(15 December 2026).

Usage: python recoloreaza_umbra.py in.png out.png --box x0,y0,x1,y1 --mostra x0,y0,x1,y1 [--max-luma 90] [--umbra 0.85]
                                    [--textura 0.35] [--pana 3]
"""
import argparse

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--box", required=True)
ap.add_argument("--mostra", required=True)
ap.add_argument("--max-luma", type=float, default=90)
ap.add_argument("--umbra", type=float, default=0.85)
ap.add_argument("--textura", type=float, default=0.35)
ap.add_argument("--pana", type=float, default=3)
a = ap.parse_args()

im = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
lum = im[..., 0] * 0.3 + im[..., 1] * 0.59 + im[..., 2] * 0.11
x0, y0, x1, y1 = (int(v) for v in a.box.split(","))
sx0, sy0, sx1, sy1 = (int(v) for v in a.mostra.split(","))
sample = im[sy0:sy1, sx0:sx1]
ok = sample[..., 3] > 200
cloth = sample[..., :3][ok].mean(0)
cl = float(cloth @ np.array([0.3, 0.59, 0.11]))
box = np.zeros(lum.shape, bool)
box[y0:y1, x0:x1] = True
dark = box & (im[..., 3] > 0) & (lum < a.max_luma)
w = cv2.GaussianBlur(dark.astype(np.float32), (0, 0), a.pana) * dark           # soft toward the patch's own edge
w = np.maximum(w, dark * 0.0)
w = np.clip(w / max(w.max(), 1e-6) * 1.6, 0, 1)
mean_dark = float(lum[dark].mean()) if dark.any() else 1.0
shade = 1 + a.textura * (lum / max(mean_dark, 1) - 1)                          # its own light and shade, weaker
new = cloth[None, None, :] * a.umbra * shade[..., None]
im[..., :3] = im[..., :3] * (1 - w[..., None]) + new * w[..., None]
Image.fromarray(np.clip(im + 0.5, 0, 255).astype(np.uint8)).save(a.dst)
print(f"{a.dst}: {int(dark.sum())} px of the dark patch take the cloth's colour {tuple(int(c) for c in cloth)} x {a.umbra}")
