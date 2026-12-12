"""Clears the faint light haze that some generated icons keep around them on a "transparent" background.

A pixel that is both nearly transparent and nearly white/grey is background haze, not part of the painted object
(the icons are bronze, gold or red): its alpha goes to 0. Pixels further in keep their colour; only the haze goes.

Usage: python clean_haze.py <in.png> <out.png> [--alpha 140] [--light 185]
"""
import argparse
from PIL import Image
import numpy as np


def main():
    p = argparse.ArgumentParser()
    p.add_argument('src')
    p.add_argument('dst')
    p.add_argument('--alpha', type=int, default=140, help='pixels under this alpha may be haze')
    p.add_argument('--light', type=int, default=185, help='... if all their channels are above this')
    a = p.parse_args()
    im = np.array(Image.open(a.src).convert('RGBA'))
    rgb, al = im[:, :, :3], im[:, :, 3]
    haze = (al < a.alpha) & (rgb.min(axis=2) > a.light)
    im[haze, 3] = 0
    Image.fromarray(im).save(a.dst)
    print(f'{a.src}: {int(haze.sum())} haze pixels cleared')


if __name__ == '__main__':
    main()
