"""Keeps an Act 1 picture untouched outside what an edit really changed.

An edit made by the image model repaints the whole picture a little. This puts the edited pixels back over the
original only where the edit differs clearly (the added or removed things, with a soft border), so everything else
stays pixel for pixel the picture of Act 1.

    python Surse/Revizie25dec/compune.py <original> <edit> <out.png> [--prag 22] [--creste 22] [--pana 9]
                                         [--minim 3000] [--doar x0,y0,x1,y1 ...] [--masca m.png]

--prag    how different (0-255, after a blur) a place must be to count as changed
--creste  how far the changed places grow (px), to take their soft shadows too
--pana    the feather of the border (px)
--minim   smaller changed spots are ignored (px)
--doar    only changes inside these boxes count (in pixels of the original), when the edit touched something else too
"""
import argparse

import cv2
import numpy as np
from PIL import Image


def opac(cale):
    """A scene picture, opaque; Act 1's 1921x1081 pictures lose their half transparent last row and column."""
    o = Image.fromarray(np.asarray(Image.open(cale).convert('RGBA'))[:, :, :3])
    if o.width in (1921, 1922) and o.height in (1081, 1082):
        o = o.crop((0, 0, 1920, 1080))
    return o


def compune(o, e, prag=22, creste=22, pana=9, minim=3000, doar=()):
    """The original (PIL, RGB) with the edit put back over it only where it differs; returns (picture, mask 0..1)."""
    e = e.convert('RGB').resize(o.size, Image.LANCZOS)
    A, B = np.asarray(o).astype(np.float32), np.asarray(e).astype(np.float32)
    d = cv2.GaussianBlur(np.abs(A - B).mean(axis=2), (0, 0), 6)
    m = (d > prag).astype(np.uint8)
    if doar:
        tine = np.zeros_like(m)
        for x0, y0, x1, y1 in doar:
            tine[y0:y1, x0:x1] = 1
        m &= tine
    n, eti, st, _ = cv2.connectedComponentsWithStats(m)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] < minim:
            m[eti == i] = 0
    m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (41, 41)))
    k = 2 * creste + 1
    m = cv2.dilate(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (k, k)))
    mf = cv2.GaussianBlur(m.astype(np.float32), (0, 0), pana)[:, :, None]
    out = A * (1 - mf) + B * mf
    return Image.fromarray(np.clip(out + 0.5, 0, 255).astype(np.uint8)), mf[:, :, 0]


def main():
    p = argparse.ArgumentParser()
    p.add_argument('original'); p.add_argument('edit'); p.add_argument('out')
    p.add_argument('--prag', type=float, default=22)
    p.add_argument('--creste', type=int, default=22)
    p.add_argument('--pana', type=float, default=9)
    p.add_argument('--minim', type=int, default=3000)
    p.add_argument('--masca')
    p.add_argument('--doar', action='append', default=[])
    a = p.parse_args()
    o = opac(a.original)
    im, m = compune(o, Image.open(a.edit), a.prag, a.creste, a.pana, a.minim,
                    [tuple(int(v) for v in c.split(',')) for c in a.doar])
    im.save(a.out)
    if a.masca:
        Image.fromarray((m * 255).astype(np.uint8)).save(a.masca)
    print(a.out, o.size, 'changed: %.1f%% of the picture' % (100 * (m > 0.5).mean()))


if __name__ == '__main__':
    main()
