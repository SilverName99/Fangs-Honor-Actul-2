"""Provisional strike images from a character's Act 1 fighting pictures (attack and struck), on one canvas.

    python Tools/img/lovituri_act1.py <idle.png> <attack.png> <struck.png> <out_attack.png> <out_struck.png>

Each picture is cut to what is visible, then both stand on a canvas as tall as the tallest of the three pictures (the
fighting stance included), feet on the bottom, the empty space above: so a lunge stays lower than someone standing, as
in Act 1, where a character's pictures share one scale. A transparent margin (4 px at the sides and bottom) keeps the
feet off the edges, so the strike does not take them for a cut. Prints the canvas height over the stance's: the last
number of the character's line in Surse/lovituri.txt.
"""
import sys

import numpy as np
from PIL import Image


def bbox(im, threshold=30):
    a = np.array(im)[..., 3]
    ys, xs = np.nonzero(a > threshold)
    return xs.min(), ys.min(), xs.max() + 1, ys.max() + 1


def main():
    idle, atac, lovit, out_atac, out_lovit = sys.argv[1:6]
    b = bbox(Image.open(idle).convert('RGBA'))
    h_idle = b[3] - b[1]
    crops = []
    for p in (atac, lovit):
        im = Image.open(p).convert('RGBA')
        crops.append(im.crop(bbox(im)))
    h = max(h_idle, *(c.height for c in crops))
    for c, out in zip(crops, (out_atac, out_lovit)):
        canvas = Image.new('RGBA', (c.width + 8, h + 4), (0, 0, 0, 0))
        canvas.paste(c, (4, h - c.height))
        canvas.save(out)
        print(f'{out}: {canvas.size[0]}x{canvas.size[1]}')
    print(f'canvas {h} px, stance {h_idle} px: {h / h_idle:.2f}')


if __name__ == '__main__':
    main()
