"""Even out the broad light and shadow of a background layer, keeping its texture: painted shadows that nothing casts
(long grass shadows across a road) come round at every repeat, and a sunlit patch ending in a straight edge shows as
a seam.

The brightness spread over about --sigma pixels (counting only what is opaque) is brought towards the layer's mean,
by --strength (0 = unchanged, 1 = all of it); the detail finer than that stays as painted. --rows limits it to a band
(e.g. the road's earth, not its verges).

--wrap: the layer repeats side by side (made by tile_h), so the light is measured across its join as well and it
still repeats without a seam: e.g. a haze along the horizon that is denser on one side of a tile.

--color evens each colour channel on its own instead of the brightness alone: a haze that washes the colours out on one
side, not only lightens them.

Usage: python egalizeaza.py in.png out.png [--sigma 90] [--strength 0.7] [--rows y0,y1] [--wrap] [--color]
"""
import argparse

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--sigma", type=float, default=90)
ap.add_argument("--strength", type=float, default=0.7)
ap.add_argument("--rows", default="")
ap.add_argument("--wrap", action="store_true")
ap.add_argument("--color", action="store_true")
a = ap.parse_args()

img = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
H, W = img.shape[:2]
al = img[..., 3] / 255
lum = img[..., :3] @ np.array([0.299, 0.587, 0.114], np.float32)
mask = (al > 0.3).astype(np.float32)
if a.rows:
    y0, y1 = (int(v) for v in a.rows.split(","))
    band = np.zeros_like(mask)
    band[y0:y1] = 1
    mask *= band
def blur(x):
    if not a.wrap:
        return cv2.GaussianBlur(x, (0, 0), a.sigma)
    return cv2.GaussianBlur(np.concatenate([x, x, x], 1), (0, 0), a.sigma)[:, W:2 * W]   # across the repeat's join too


den = blur(mask)
weight = cv2.GaussianBlur(np.concatenate([mask] * 3, 1), (0, 0), 6)[:, W:2 * W] if a.wrap else cv2.GaussianBlur(mask, (0, 0), 6)   # soft at the band's edges
chans = [img[..., c] for c in range(3)] if a.color else [lum]
for c, ch in enumerate(chans):
    broad = blur(ch * mask) / np.maximum(den, 1e-3)
    mean = (ch * mask).sum() / max(mask.sum(), 1)
    gain = np.clip((mean / np.maximum(broad, 1)) ** a.strength, 0.6, 1.7)
    gain = 1 + (gain - 1) * weight
    if a.color:
        img[..., c] = np.clip(img[..., c] * gain, 0, 255)
    else:
        img[..., :3] = np.clip(img[..., :3] * gain[..., None], 0, 255)
Image.fromarray((img + 0.5).astype(np.uint8), "RGBA").save(a.dst)
print(f"{a.dst}: last channel's broad light from {float(broad[mask > 0].min()):.0f} to {float(broad[mask > 0].max()):.0f}, "
      f"mean {mean:.0f}, gain {float(gain[mask > 0].min()):.2f}..{float(gain[mask > 0].max()):.2f}")
