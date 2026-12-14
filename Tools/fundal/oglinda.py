"""Make a background layer repeat by mirroring, with nothing cut: the whole image, then the same image flipped left to
right. The two joins (in the middle and where the result meets its next copy) continue pixel for pixel, and the layer
is twice as long, so its repetition shows half as often. What can show is the mirror axis itself: a distinct thing
near it (a tree, a rock) appears twice, face to face, and slanted lines meet in a V. Cover such a spot on the same
layer (a parallax layer nearer or farther moves at another speed and slides off the axis), or repaint a narrow strip
over the axis.

Usage: python oglinda.py in.png out.png [--check check.png]
  --check   write the result twice side by side, shrunk, with the two axes marked, to look at
"""
import argparse

import numpy as np
from PIL import Image, ImageDraw

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--check", default="")
a = ap.parse_args()

im = np.array(Image.open(a.src).convert("RGBA"))
out = np.concatenate([im, im[:, ::-1]], axis=1)
Image.fromarray(out).save(a.dst)
H, W = out.shape[:2]
print(f"{a.dst}: {W}x{H}, mirror axes at x {W // 2} and {W} (= 0)")
if a.check:
    two = np.concatenate([out, out], axis=1)
    bg = Image.new("RGBA", (two.shape[1], H), (110, 140, 185, 255))
    bg.alpha_composite(Image.fromarray(two))
    c = bg.convert("RGB")
    d = ImageDraw.Draw(c)
    for x in (W // 2, W, W + W // 2):
        d.line([(x, 0), (x, 40)], fill=(255, 0, 0), width=6)
    c.resize((c.width // 4, H // 4)).save(a.check)
