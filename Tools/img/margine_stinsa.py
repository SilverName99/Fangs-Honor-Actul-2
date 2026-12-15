"""Dim a rim of light along a drawing's outline, inside a box: the pixels within --lat px of the transparent edge (half see-through ones too) are
darkened, the most right at the edge (by --putere) and less and less inward, faded out toward the box's edges. For a
rim light that reads as a light stripe once the part moves into the open, e.g. the back of Elian's back boot when that
leg swings forward (asked by the author, 15 December 2026).

Usage: python margine_stinsa.py in.png out.png --box x0,y0,x1,y1 [--lat 6] [--putere 0.45] [--pana 10]
"""
import argparse

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--box", required=True)
ap.add_argument("--lat", type=float, default=6)
ap.add_argument("--putere", type=float, default=0.45)
ap.add_argument("--pana", type=float, default=10)
a = ap.parse_args()

im = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
H, W = im.shape[:2]
x0, y0, x1, y1 = (int(v) for v in a.box.split(","))
solid = (im[..., 3] > 8).astype(np.uint8)          # the half see-through edge too: the rim is often there
dist = cv2.distanceTransform(solid, cv2.DIST_L2, 5)
ys, xs = np.mgrid[0:H, 0:W]
edge = np.minimum.reduce([xs - x0, x1 - xs, ys - y0, y1 - ys]).astype(np.float32)
box = np.clip(edge / a.pana, 0, 1)
k = np.clip(1 - (dist - 1) / a.lat, 0, 1)
k = k * k * (3 - 2 * k)
dark = a.putere * k * box * (solid > 0)
im[..., :3] *= (1 - dark)[..., None]
Image.fromarray(np.clip(im + 0.5, 0, 255).astype(np.uint8)).save(a.dst)
print(f"{a.dst}: {int((dark > 0.01).sum())} px of the rim darkened in {a.box}")
