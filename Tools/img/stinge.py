"""Stinge luminile calde (foc, felinar, geam aprins) dintr-o zonă a unei imagini de noapte: pixelii mai calzi decât
noaptea din jur primesc tonul rece al nopții, la aceeași luminozitate, mai stinsă, cu marginea zonei moale. Pentru
imaginile de noapte generate în care modelul a aprins ceva ce trebuie să rămână stins (Turnul tăcut, pe harta
Sectorului 7, al Baumului).

    python Tools/img/stinge.py <intrare.png> <iesire.png> <x0,y0,x1,y1> [<x0,y0,x1,y1> ...]

Zonele sunt în părți din imagine (0..1, 0,0 = stânga sus).
"""
import sys

import cv2
import numpy as np
from PIL import Image


def main():
    im = np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(np.float32) / 255
    h, w = im.shape[:2]
    for zona in sys.argv[3:]:
        x0, y0, x1, y1 = [float(v) for v in zona.split(',')]
        a, b, c, d = int(x0 * w), int(y0 * h), int(x1 * w), int(y1 * h)
        bucata = im[b:d, a:c]
        lum = bucata @ np.float32([0.299, 0.587, 0.114])
        # how warm a pixel is: red over blue; the night around is blue
        cald = np.clip((bucata[..., 0] - bucata[..., 2]) * 4.0, 0, 1)
        rece = lum[..., None] * np.float32([0.62, 0.7, 0.95]) * 0.8
        masca = np.zeros((d - b, c - a), np.float32)
        m = max(2, int(min(d - b, c - a) * 0.12))
        masca[m:-m, m:-m] = 1
        masca = cv2.GaussianBlur(masca, (0, 0), m / 2)
        k = (cald * masca)[..., None]
        im[b:d, a:c] = bucata * (1 - k) + rece * k
    Image.fromarray((np.clip(im, 0, 1) * 255 + 0.5).astype(np.uint8)).save(sys.argv[2])


if __name__ == '__main__':
    main()
