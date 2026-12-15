"""The windmill far off on the fields (Lanuri): smaller, a little out of focus, a little hazy, with its mound melting into
the stubble it stands on (asked by the author, 14 and 15 December 2026).

From the windmill cut to what shows (Assets/Art/Fundaluri/Lanuri/Moara.png, 1200 px tall):
  - 400 px tall, blurred 1.6 px, with --ceata of the far fields' haze and a little less contrast;
  - the mound under the tower: its colour drawn toward the stubble's (--camp, by --nuanta), and its edge fading out in an
    ellipse round the tower's foot (--baza cx,cy as parts of the picture, --raza rx,ry as parts), so no edge of a
    grassy island shows on the field; the tower and the sails stay whole.

Usage: python moara_departe.py Moara.png Moara_Departe.png [--ceata 0.15] [--camp 200,165,105] [--nuanta 0.45]
                                [--baza 0.53,0.83] [--raza 0.24,0.08] [--pana 0.09]
"""
import argparse

import numpy as np
from PIL import Image, ImageFilter

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--ceata", type=float, default=0.15)
ap.add_argument("--camp", default="200,165,105")
ap.add_argument("--nuanta", type=float, default=0.45)
ap.add_argument("--baza", default="0.53,0.83")
ap.add_argument("--raza", default="0.24,0.08")
ap.add_argument("--pana", type=float, default=0.09)
a = ap.parse_args()

s = Image.open(a.src).convert("RGBA")
im = s.resize((round(s.width * 400 / s.height), 400), Image.LANCZOS)
p = Image.new("RGBA", (im.width + 16, im.height + 16))
p.paste(im, (8, 8))
x = np.array(p).astype(np.float32)
x[..., :3] *= x[..., 3:4] / 255                                   # premultiplied, so the blur does not bleed dark edges
b = np.array(Image.fromarray(x.astype(np.uint8), "RGBA").filter(ImageFilter.GaussianBlur(1.6))).astype(np.float32)
al = b[..., 3:4]
rgb = np.where(al > 0, b[..., :3] * 255 / np.maximum(al, 1e-3), 0)
rgb = rgb * (1 - a.ceata) + np.array([214, 188, 150], np.float32) * a.ceata
rgb = (rgb - rgb.mean()) * 0.85 + rgb.mean()

# the mound: toward the stubble's colour, and fading out round the tower's foot
H, W = al.shape[:2]
cx, cy = (float(v) for v in a.baza.split(","))
rx, ry = (float(v) for v in a.raza.split(","))
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
under = np.clip((yy / H - (cy - ry)) / ry, 0, 1)                  # 0 above the foot, 1 lower down: the mound
under = under * under * (3 - 2 * under)
dist = np.sqrt(((xx / W - cx) / rx) ** 2 + ((yy / H - cy) / ry) ** 2)
fade = 1 - np.clip((dist - 1) / (a.pana / min(rx, ry)), 0, 1)    # 1 inside the ellipse, falling to 0 beyond it
fade = fade * fade * (3 - 2 * fade)
keep = 1 - under * (1 - fade)                                     # the tower stays; the mound fades out at its edge
camp = np.array([float(v) for v in a.camp.split(",")], np.float32)
t = (under * a.nuanta)[..., None]
rgb = rgb * (1 - t) + camp * t
al = al * keep[..., None]
Image.fromarray(np.dstack([np.clip(rgb, 0, 255), al]).astype(np.uint8), "RGBA").save(a.dst)
print(f"{a.dst}: {W}x{H}, haze {a.ceata:g}, mound toward {camp.astype(int).tolist()} by {a.nuanta:g}, fading round {cx:g},{cy:g}")
