"""The fight's blood splatters, as in DD (asked by the author, 17 December 2026): cut from the generated sheets in
Surse/Efecte/sange (pete_1.png, pete_2.png: six matte dark-red splatters each, on white, in two columns and three rows:
two big, two medium, two small sprays) into separate images with transparency.

On white, a pixel is the ink laid over the paper with some opacity: the opacity comes from how much the green channel
(near 0 in the blood) is missing, and the ink's own colour is taken back out of the white (un-multiplied). The splatters
are told apart by their shape: the ink is spread wide (dilated), so each splatter joins its own drops and specks, and
each of the six biggest such groups is one splatter (a stray speck goes with the nearest one). Each is cut to what
shows, with a small margin, and made at most 512 px; they are numbered row by row, as on the sheet.

Usage (from the project folder):
  python Tools/img/pete_sange.py
Writes Assets/Art/Efecte/Sange/Pata_01.png .. Pata_12.png: 01-02 and 07-08 big, 03-04 and 09-10 medium, the rest small.
"""
import os

import cv2
import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Efecte', 'sange')
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Efecte', 'Sange')


def fara_alb(rgb):
    """Ink on white -> its colour with an opacity."""
    a = np.clip((255.0 - rgb[:, :, 1]) / (255.0 - 18.0), 0, 1)        # the green is what the blood takes away
    a = np.where(a < 0.06, 0, a)                                        # the paper's faint grain goes
    c = (rgb - (1 - a[:, :, None]) * 255.0) / np.maximum(a[:, :, None], 1e-3)
    c = np.clip(c, 0, 255)
    return np.dstack([c, a * 255.0])


def main():
    os.makedirs(OUT, exist_ok=True)
    n = 0
    for foaie in ('pete_1.png', 'pete_2.png'):
        rgb = np.array(Image.open(os.path.join(SRC, foaie)).convert('RGB')).astype(np.float32)
        rgba = fara_alb(rgb)
        h, w = rgba.shape[:2]
        alfa = rgba[:, :, 3] > 25
        lat = cv2.dilate(alfa.astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (35, 35)))
        nr, lab, st, cen = cv2.connectedComponentsWithStats(lat, 8)
        mari = sorted(range(1, nr), key=lambda k: -st[k, cv2.CC_STAT_AREA])[:6]
        # each ink pixel goes to the nearest of the six groups
        dist = np.stack([cv2.distanceTransform((lab != k).astype(np.uint8), cv2.DIST_L2, 5) for k in mari])
        al = np.argmin(dist, axis=0)
        mari_poz = sorted(range(6), key=lambda i: (round(cen[mari[i]][1] / (h / 3)), cen[mari[i]][0]))
        for i in mari_poz:
            cel = rgba.copy()
            cel[al != i, 3] = 0
            ys, xs = np.nonzero(cel[:, :, 3] > 20)
            m = 12
            cel = cel[max(0, ys.min() - m):ys.max() + m + 1, max(0, xs.min() - m):xs.max() + m + 1]
            im = Image.fromarray(np.clip(cel, 0, 255).astype(np.uint8), 'RGBA')
            k = 512 / max(im.size)
            if k < 1:
                im = im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS)
            n += 1
            im.save(os.path.join(OUT, f'Pata_{n:02}.png'))
            print(f'Pata_{n:02}.png {im.size} from {foaie}, around {cen[mari[i]].round()}')


if __name__ == '__main__':
    main()
