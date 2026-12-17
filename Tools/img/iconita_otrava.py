"""The poisoned state's icon (Finn's Cuțitul otrăvit; chosen by Claude, 17 December 2026): the bleeding drop
(Assets/Art/Interfata/Stari/Sangerare.png, generated with the other state icons), turned from blood red to a sickly
green. Only the drop's red changes: the gold rim and the dark outline keep their colours, so it sits with the others.

Usage (from the project folder):
  python Tools/img/iconita_otrava.py [Assets/Art/Interfata/Stari/Sangerare.png] [Assets/Art/Interfata/Stari/Otrava.png]
"""
import sys

import numpy as np
from PIL import Image

src = sys.argv[1] if len(sys.argv) > 1 else 'Assets/Art/Interfata/Stari/Sangerare.png'
dst = sys.argv[2] if len(sys.argv) > 2 else 'Assets/Art/Interfata/Stari/Otrava.png'

im = Image.open(src).convert('RGBA')
a = np.array(im).astype(np.float32) / 255.0
rgb = a[:, :, :3]
hsv = np.array(im.convert('RGB').convert('HSV')).astype(np.float32)
h, s = hsv[:, :, 0] / 255.0 * 360.0, hsv[:, :, 1] / 255.0

# how red a pixel is: hue near 0 (or 360), saturated; the gold rim (hue ~35-50) is left alone
d = np.minimum(np.abs(h), np.abs(360.0 - h))
rosu = np.clip(1.0 - (d - 12.0) / 10.0, 0, 1) * np.clip((s - 0.35) / 0.2, 0, 1)

# the same light, in green: the red channel's light goes to green, a little yellow in it, the shadows deep
l = rgb.max(axis=2)
verde = np.stack([l * 0.55, l * 0.84, l * 0.1], axis=2)
verde = np.clip(verde * 1.08 + np.stack([0.02 * l, 0.05 * l, 0.0 * l], axis=2), 0, 1)
rgb = rgb * (1 - rosu[:, :, None]) + verde * rosu[:, :, None]

out = np.dstack([rgb, a[:, :, 3:4]])
Image.fromarray((out * 255).round().astype(np.uint8), 'RGBA').save(dst)
print(dst, im.size, f'{(rosu > 0.5).mean() * 100:.0f}% turned green')
