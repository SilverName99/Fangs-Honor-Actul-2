"""The open field's camp with only the fire (asked by the author, 19 December 2026), into the game:
- Camp.png: the picture at 1920×1080;
- CampStinsa.png: the same with the fire out (darker, colder, the flames gone to embers), made here, without a
  new generation;
- CampFlacara.png: the flames alone, with their own transparency, drawn over those sitting behind the fire.

    python Tools/img/tabara_foc.py Surse/Tabara/v2/camp_foc.png
"""
import sys

import numpy as np
from PIL import Image, ImageFilter

src = sys.argv[1]
OUT = 'Assets/Art/Tabara/'
im = Image.open(src).convert('RGB').resize((1920, 1080), Image.LANCZOS)
im.save(OUT + 'Camp.png', optimize=True)
a = np.asarray(im).astype(np.float32) / 255.0
H, W = a.shape[:2]
yy, xx = np.mgrid[0:H, 0:W]

# the fire's place: an ellipse round the ring and the flames
cx, cy, rx, ry = 955.0, 560.0, 150.0, 95.0
d = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
lum = a @ np.array([0.5, 0.4, 0.1], np.float32)

# the flames: bright and warm inside the fire's place, their own alpha, soft at the edge
warm = np.clip((a[..., 0] - a[..., 2]) * 2.2, 0, 1)
warm = np.maximum(warm, np.clip((lum - 0.7) / 0.15, 0, 1))   # the white-hot heart of the fire: opaque too
alfa = np.clip((lum - 0.42) / 0.3, 0, 1) * warm * np.clip((1.15 - d) / 0.25, 0, 1)
alfa = np.asarray(Image.fromarray((alfa * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.5))).astype(np.float32) / 255.0
x0, x1, y0, y1 = int(cx - rx), int(cx + rx), int(cy - ry - 60), int(cy + ry)
fl = np.dstack([a, alfa])[y0:y1, x0:x1]
Image.fromarray((fl * 255).astype(np.uint8), 'RGBA').save(OUT + 'CampFlacara.png', optimize=True)
print('flacara', x0, y0, x1 - x0, y1 - y0)

# the fire out: the whole night colder and darker, the flames and their glow down to grey embers
rece = a * np.array([0.55, 0.62, 0.85], np.float32)
stins = np.clip(1.0 - d / 1.6, 0, 1)[..., None]
gri = (lum[..., None] * np.array([0.32, 0.30, 0.30], np.float32))
s = rece * (1 - stins * np.clip(alfa[..., None] * 1.5 + 0.35, 0, 1)) + gri * stins * np.clip(alfa[..., None] * 1.5 + 0.35, 0, 1)
Image.fromarray((np.clip(s, 0, 1) * 255).astype(np.uint8)).save(OUT + 'CampStinsa.png', optimize=True)
print('ok')
