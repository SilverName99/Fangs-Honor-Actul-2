"""Noaptea unei imagini de zi editate, fără o generare nouă (așa s-a mutat poarta lui Baum pe harta Sectorului 7,
cerut de autor): unde ziua nouă diferă de ziua veche, se ia ziua nouă întunecată ca noaptea veche din jur; în rest
rămâne noaptea veche. Flăcările din locurile schimbate (făcliile) rămân aprinse, cu o lumină caldă în jur.

    python Tools/img/noapte_din_editare.py <zi_veche.png> <noapte_veche.png> <zi_noua.png> <noapte_noua.png>

Ziua nouă și noaptea veche sunt puse întâi exact peste ziua veche (aliniaza.py). Potrivirea culorilor zi → noapte e
învățată din perechea veche, pe fiecare loc schimbat în parte (o hartă afină a culorilor, fără ferestrele aprinse).
"""
import os
import subprocess
import sys
import tempfile

import cv2
import numpy as np
from PIL import Image


def gauss(x, sigma):
    return cv2.GaussianBlur(x, (0, 0), sigma)


def creste(m, r, fel=cv2.MORPH_DILATE):
    k = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))
    return cv2.morphologyEx(m.astype(np.uint8), fel, k) > 0


def aliniaza(original, editata, d, nume):
    iesire = os.path.join(d, nume)
    aici = os.path.dirname(os.path.abspath(__file__))
    subprocess.run([sys.executable, '-I', '-X', 'utf8', os.path.join(aici, 'aliniaza.py'), original, editata, iesire], check=True)
    return Image.open(iesire).convert('RGB')


def main():
    zi_v_cale, noapte_cale, zi_n_cale, iesire = sys.argv[1:5]
    zi_v = Image.open(zi_v_cale).convert('RGB')
    W, H = zi_v.size
    with tempfile.TemporaryDirectory() as d:
        zi_n = aliniaza(zi_v_cale, zi_n_cale, d, 'zi.png').resize((W, H), Image.LANCZOS)
        noapte = aliniaza(zi_v_cale, noapte_cale, d, 'noapte.png').resize((W, H), Image.LANCZOS)
    a = np.asarray(zi_v, np.float32) / 255
    b = np.asarray(zi_n, np.float32) / 255
    n = np.asarray(noapte, np.float32) / 255
    s = W / 1920   # the sizes below are on a 1920-wide picture

    # where the day changed: the difference, smoothed, closed and grown a little
    dif = np.abs(gauss(b - a, 3 * s)).mean(axis=2)
    sch = dif > 0.06
    sch = creste(sch, max(1, int(2 * s)), cv2.MORPH_OPEN)
    sch = creste(sch, int(12 * s), cv2.MORPH_CLOSE)
    sch = creste(sch, int(14 * s))
    cate, et = cv2.connectedComponents(sch.astype(np.uint8))
    cate -= 1
    print(f'{cate} locuri schimbate')

    out = n.copy()
    for i in range(1, cate + 1):
        loc = et == i
        ys, xs = np.nonzero(loc)
        if len(ys) < 400 * s * s:
            continue
        y0, y1, x0, x1 = ys.min(), ys.max(), xs.min(), xs.max()
        py, px = int((y1 - y0) * 0.4) + 20, int((x1 - x0) * 0.4) + 20
        y0, y1, x0, x1 = max(0, y0 - py), min(H, y1 + py), max(0, x0 - px), min(W, x1 + px)
        # the colour map day -> night, learned around the place on the old pair (the lit windows left out)
        za, na = a[y0:y1, x0:x1].reshape(-1, 3), n[y0:y1, x0:x1].reshape(-1, 3)
        bun = na.max(axis=1) < 0.5
        A = np.hstack([za[bun], np.ones((bun.sum(), 1), np.float32)])
        M, *_ = np.linalg.lstsq(A, na[bun], rcond=None)
        zb = b[y0:y1, x0:x1]
        nb = np.clip(np.concatenate([zb, np.ones(zb.shape[:2] + (1,), np.float32)], axis=2) @ M, 0, 1)
        m = gauss(loc[y0:y1, x0:x1].astype(np.float32), 8 * s)[..., None]
        out[y0:y1, x0:x1] = out[y0:y1, x0:x1] * (1 - m) + nb * m
        print(f'  loc {i}: {x1 - x0}x{y1 - y0} px')

    # the flames in the changed places stay lit, with a warm light around them
    r, g, bl = b[..., 0], b[..., 1], b[..., 2]
    flacara = sch & (r > 0.8) & (g > 0.35) & (g < 0.85) & (bl < 0.4) & (r - bl > 0.45)
    flacara = creste(flacara, 1, cv2.MORPH_OPEN)
    print(f'{int(flacara.sum())} pixeli de flacără')
    fm = gauss(flacara.astype(np.float32), 1.5 * s)[..., None]
    out = out * (1 - fm) + b * fm
    lum = gauss(flacara.astype(np.float32), 14 * s)
    lum = np.clip(lum / max(lum.max(), 1e-6), 0, 1)[..., None] * 0.55
    out = 1 - (1 - out) * (1 - lum * np.array([1.0, 0.62, 0.28], np.float32))
    Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8)).save(iesire)
    print('ok')


if __name__ == '__main__':
    main()
