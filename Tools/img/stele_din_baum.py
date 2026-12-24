"""Stelele mărunte din nopțile Actului 1, puse pe cerul unei nopți noi: multe, mici și fără halou, ca pe harta Baumului.
noapte_ca_baum.py pune și el stele, dar pe o fâșie îngustă de cer ies puține și cu halou. Fără nicio generare.

    python Tools/img/stele_din_baum.py noapte.png iesire.png --reteta harta_goala_noapte_stele.txt

Rețeta: câte un rând „cheie=valoare” (# = notă); toate punctele sunt la 1920×1080.
- cer=<poligon>                    cerul nopții noi, până la linia dealurilor; stelele se răresc și se sting spre ea;
- din=<imagine>|x0,y0,x1,y1        o noapte a Actului 1 și un loc de cer curat din ea: de acolo se iau stelele, una câte una;
- cate=N                           stele la 10.000 de pixeli de cer, cu tot cu cele abia văzute (120);
- putere=K                         cât de tare se văd (1 = ca acolo);
- samanta=5                        altă așezare.

La sfârșit numără stelele care se văd (cu peste 12 trepte peste cerul din jur) la 10.000 de pixeli, la noi și acolo de
unde vin.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import noapte_ca_baum as nb  # noqa: E402

W0, H0 = 1920, 1080
RAZA = 3


def cerul_si_restul(rgb):
    """The sky without its stars, and what the stars have over it."""
    fund = np.dstack([cv2.medianBlur(rgb[..., c], 7) for c in range(3)]).astype(np.float32)
    return fund, np.clip(rgb.astype(np.float32) - fund, 0, 255)


def varfuri(rgb, prag):
    """The stars: points brighter than the sky round them by more than `prag`."""
    a = rgb.max(-1).astype(np.float32)
    d = a - cv2.medianBlur(rgb.max(-1), 7)
    return (d > prag) & (a >= cv2.dilate(a, np.ones((3, 3), np.uint8)))


def main():
    ap = argparse.ArgumentParser(description='Stelele mărunte ale Actului 1, puse pe cerul unei nopți noi.')
    ap.add_argument('noapte')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    a = ap.parse_args()
    ch = {}
    with open(a.reteta, encoding='utf-8') as f:
        for rand in f:
            rand = rand.strip()
            if rand and not rand.startswith('#') and '=' in rand:
                k, v = rand.split('=', 1)
                ch[k.strip()] = v.strip()
    rest = set(ch) - {'cer', 'din', 'cate', 'putere', 'samanta'}
    if rest or 'cer' not in ch or 'din' not in ch:
        raise SystemExit(f'cheie necunoscută sau lipsă: {", ".join(sorted(rest)) or "cer, din"}')
    im = np.asarray(Image.open(a.noapte).convert('RGB')).copy()
    h, w = im.shape[:2]
    if (w, h) != (W0, H0):
        raise SystemExit(f'imaginea trebuie să fie {W0}×{H0}')
    nb.CADRU[:] = [float(W0), float(H0)]
    cer = nb.masca_poligoane(ch['cer'], w, h)

    cale, loc = (p.strip() for p in ch['din'].split('|'))
    x0, y0, x1, y1 = (int(v) for v in loc.split(','))
    model = np.asarray(Image.open(cale).convert('RGB').resize((W0, H0), Image.LANCZOS))[y0:y1, x0:x1].copy()
    _, peste = cerul_si_restul(model)
    v = varfuri(model, 6)
    # only the ones that stand alone: a close pair would come as a small dash
    vecini = cv2.filter2D(v.astype(np.float32), -1, np.ones((2 * RAZA + 1,) * 2, np.float32), borderType=cv2.BORDER_CONSTANT)
    ys, xs = np.nonzero(v & (vecini < 1.5))
    bune = [(y, x) for y, x in zip(ys, xs) if RAZA <= y < model.shape[0] - RAZA and RAZA <= x < model.shape[1] - RAZA]
    yy, xx = np.mgrid[-RAZA:RAZA + 1, -RAZA:RAZA + 1]
    rotund = np.clip(RAZA + 0.3 - np.hypot(yy, xx), 0, 1)[..., None]
    stele = [peste[y - RAZA:y + RAZA + 1, x - RAZA:x + RAZA + 1] * rotund for y, x in bune]
    if not stele:
        raise SystemExit('nicio stea în locul dat')

    # fewer and fainter towards the hills: there the sky is haze
    departe = cv2.distanceTransform(np.pad(cer, ((40, 0), (0, 0)), mode='edge').astype(np.uint8), cv2.DIST_L2, 5)[40:]
    stins = np.clip((departe - 4) / 9.0, 0, 1)
    rng = np.random.default_rng(int(ch.get('samanta', 5)))
    ys, xs = np.nonzero(stins > 0)
    n = int(round(float(ch.get('cate', 120)) * len(ys) / 1e4))
    strat, ocupat = np.zeros((h, w, 3), np.float32), np.zeros((h, w), bool)
    for i in rng.permutation(len(ys)):
        if n <= 0:
            break
        y, x = ys[i], xs[i]
        if ocupat[y, x] or rng.random() > 0.25 + 0.75 * stins[y, x]:
            continue
        ocupat[max(0, y - 3):y + 4, max(0, x - 4):x + 5] = True
        s = stele[int(rng.integers(len(stele)))] * float(ch.get('putere', 1)) * float(stins[y, x])
        a0, b0 = max(0, y - RAZA), max(0, x - RAZA)
        a1, b1 = min(h, y + RAZA + 1), min(w, x + RAZA + 1)
        s = s[a0 - (y - RAZA):a1 - (y - RAZA), b0 - (x - RAZA):b1 - (x - RAZA)]
        strat[a0:a1, b0:b1] = np.maximum(strat[a0:a1, b0:b1], s)
        n -= 1
    out = np.clip(im + strat * np.minimum(1, departe / 4.0)[..., None], 0, 255)
    out = np.where(cer[..., None], out, im)
    out = (out + 0.5).astype(np.uint8)
    Image.fromarray(out).save(a.iesire, optimize=True)
    m = stins > 0.5
    print(f'{len(stele)} stele luate; se văd {varfuri(out, 12)[m].sum() / (m.sum() / 1e4):.0f} la 10.000 de pixeli '
          f'(acolo de unde vin: {varfuri(model, 12).sum() / (model.shape[0] * model.shape[1] / 1e4):.0f})')


if __name__ == '__main__':
    main()
