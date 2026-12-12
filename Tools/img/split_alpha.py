"""Split an image of several separate things on a transparent background (e.g. puddles) into one PNG each.

    python Tools/img/split_alpha.py in.png out_prefix [--join 12] [--threshold 20] [--margin 4] [--min-area 2000]

The things are the separate patches of visible pixels (alpha above --threshold); bits closer than --join pixels to a
patch (specks, splashes around a puddle) count as part of it. Patches smaller than --min-area pixels are dropped. Each
is cut out on its own (only its own pixels; a neighbour reaching into its box is left out) and cropped, plus --margin.
Writes out_prefix_1.png, out_prefix_2.png, ... left to right, and prints their boxes.
"""
import argparse

import cv2
import numpy as np
from PIL import Image


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("src")
    ap.add_argument("prefix")
    ap.add_argument("--join", type=int, default=12, help="bits this close belong to the same thing")
    ap.add_argument("--threshold", type=int, default=20)
    ap.add_argument("--margin", type=int, default=4)
    ap.add_argument("--min-area", type=int, default=2000)
    a = ap.parse_args()

    im = np.array(Image.open(a.src).convert("RGBA"))
    seen = (im[:, :, 3] > a.threshold).astype(np.uint8)
    k = 2 * a.join + 1
    grown = cv2.dilate(seen, np.ones((k, k), np.uint8))
    n, labels, stats, _ = cv2.connectedComponentsWithStats(grown, connectivity=8)
    pieces = [i for i in range(1, n) if (seen[labels == i]).sum() >= a.min_area]
    pieces.sort(key=lambda i: stats[i, cv2.CC_STAT_LEFT])
    if not pieces:
        raise SystemExit("nothing found in " + a.src)
    H, W = seen.shape
    for j, i in enumerate(pieces, 1):
        x, y, w, h = stats[i, :4]
        box = (max(0, x - a.margin), max(0, y - a.margin), min(W, x + w + a.margin), min(H, y + h + a.margin))
        part = im[box[1]:box[3], box[0]:box[2]].copy()
        part[labels[box[1]:box[3], box[0]:box[2]] != i, 3] = 0   # only this thing's own pixels
        out = f"{a.prefix}_{j}.png"
        Image.fromarray(part).save(out)
        print(f"{out}: box {box}, {box[2] - box[0]}x{box[3] - box[1]}")


if __name__ == "__main__":
    main()
