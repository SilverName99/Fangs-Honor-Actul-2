"""Crop an image with a transparent background to what is visible, optionally resized.

    python Tools/img/crop_alpha.py in.png out.png [--height 512] [--margin 4] [--threshold 20]

The box is the pixels with alpha above --threshold, plus --margin pixels on every side (kept inside the image). With
--height, the result is scaled (Lanczos) to that many pixels tall. Used for items generated on a transparent
background (e.g. the torch), so a sprite's size and pivot are those of the item, not of the empty canvas around it.
"""
import argparse

import numpy as np
from PIL import Image


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("src")
    ap.add_argument("dst")
    ap.add_argument("--height", type=int, default=0, help="scale to this many pixels tall")
    ap.add_argument("--margin", type=int, default=4)
    ap.add_argument("--threshold", type=int, default=20, help="alpha above this counts as visible")
    a = ap.parse_args()

    im = Image.open(a.src).convert("RGBA")
    alpha = np.array(im)[:, :, 3]
    ys, xs = np.nonzero(alpha > a.threshold)
    if len(xs) == 0:
        raise SystemExit("nothing visible in " + a.src)
    box = (max(0, xs.min() - a.margin), max(0, ys.min() - a.margin),
           min(im.width, xs.max() + 1 + a.margin), min(im.height, ys.max() + 1 + a.margin))
    out = im.crop(box)
    if a.height:
        out = out.resize((max(1, round(out.width * a.height / out.height)), a.height), Image.LANCZOS)
    out.save(a.dst)
    print(f"{a.src} {im.size} -> box {box} -> {a.dst} {out.size}")


if __name__ == "__main__":
    main()
