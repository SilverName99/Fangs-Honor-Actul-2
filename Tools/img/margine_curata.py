"""Curăță marginea unei imagini cu fundal străveziu (o piesă de hartă, un om) de dunga deschisă pe care o lasă uneori
modelul: pixelii pe jumătate străvezii de pe contur poartă albul fundalului pe care a fost desenată imaginea și se văd
ca o margine albicioasă pe harta întunecată. Doar pixelii de margine mai deschiși și mai spălăciți decât interiorul
plin de alături își iau culoarea de la el, iar cei aproape invizibili dintre ei dispar; firele de păr și marginile
care au deja culoarea lor rămân neatinse. Forma rămâne aceeași, cu marginea moale.

    python Tools/img/margine_curata.py intrare.png iesire.png [--plin 0.97] [--prag 0.12] [--strange 0] [--raza 4]

- --plin P     de la ce opacitate un pixel e „plin” și nu se schimbă (0,97);
- --prag T     sub ce opacitate dispare un pixel de margine albicios (0,12);
- --strange S  cu cât se strânge conturul, în pixeli (0): 1–2 scot și o margine deschisă care e opacă;
- --raza R     de la ce depărtare, în pixeli, se ia culoarea interiorului (4);
- --mai-deschis D  cu cât trebuie să fie un pixel mai luminos decât interiorul ca să fie luat drept albicios (0,06).

Scrie câți pixeli a recolorat și câți a șters. Tăierea la ce se vede și firimiturile rămân la curata_desen.py.
"""
import argparse

import cv2
import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])


def saturatie(rgb):
    mx, mn = rgb.max(-1), rgb.min(-1)
    return (mx - mn) / np.maximum(mx, 1e-3)


def main():
    ap = argparse.ArgumentParser(description='Scoate dunga deschisă de pe conturul unei imagini cu fundal străveziu.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--plin', type=float, default=0.97)
    ap.add_argument('--prag', type=float, default=0.12)
    ap.add_argument('--strange', type=float, default=0.0)
    ap.add_argument('--raza', type=float, default=4.0)
    ap.add_argument('--mai-deschis', dest='mai_deschis', type=float, default=0.06)
    a = ap.parse_args()

    im = np.asarray(Image.open(a.intrare).convert('RGBA')).astype(np.float32) / 255
    rgb, alfa = im[..., :3].copy(), im[..., 3].copy()
    if a.strange > 0:
        # pull the outline in: the distance to the outside, turned back into a soft edge
        d = cv2.distanceTransform((alfa > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
        alfa = np.minimum(alfa, np.clip(d - a.strange + 0.5, 0, 1))
    # the colour of the full pixels nearby, one pixel in from the edge
    plin = cv2.erode((alfa >= a.plin).astype(np.uint8), np.ones((3, 3), np.uint8)).astype(np.float32)
    num = cv2.GaussianBlur(rgb * plin[..., None], (0, 0), a.raza)
    den = cv2.GaussianBlur(plin, (0, 0), a.raza)[..., None]
    interior = num / np.maximum(den, 1e-4)
    moale = (plin < 0.5) & (alfa > 0) & (den[..., 0] > 1e-3)
    # how washed out an edge pixel is: lighter than the inside beside it and no more saturated than it
    cat = np.clip(((rgb @ GRI) - (interior @ GRI) - a.mai_deschis) / 0.10, 0, 1)
    cat = cat * (saturatie(rgb) <= saturatie(interior) + 0.05) * moale
    rgb = rgb * (1 - cat[..., None]) + interior * cat[..., None]
    sters = (cat > 0.5) & (alfa < a.prag)
    alfa[sters] = 0
    out = np.dstack([np.clip(rgb, 0, 1), np.clip(alfa, 0, 1)])
    Image.fromarray((out * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    print(f'{a.intrare} -> {a.iesire}: {int((cat > 0.05).sum())} pixeli de margine recolorați, {int(sters.sum())} șterși')


if __name__ == '__main__':
    main()
