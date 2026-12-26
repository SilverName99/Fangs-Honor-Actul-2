"""Pune o imagine editată (generată după alta, de ex. poarta liberă după poarta Actului 1) exact peste originalul ei:
același cadru, aceeași mărime, aceleași locuri. Modelele de editare schimbă uneori proporțiile imaginii (o fac 16:9)
sau o mută puțin; piesa de pe hartă se așază însă după cadrul originalului (mijlocul de jos, înălțimea).

Găsește potrivirea din colțurile asemănătoare ale celor două imagini (ORB), ținând doar ce se potrivește între ele
(RANSAC: părțile schimbate, ca porțile deschise, nu contează), ca o mutare cu mărire și puțină rotire, apoi o
desenează pe editată în cadrul originalului, la rezoluția ei. La fel, o noapte pictată altfel decât ziua ei (coliba).

    python Tools/img/aliniaza.py <original.png> <editata.png> <iesire.png>
"""
import sys

import cv2
import numpy as np
from PIL import Image


def gri(rgba):
    a = rgba[:, :, 3:4].astype(np.float32) / 255
    g = cv2.cvtColor((rgba[:, :, :3].astype(np.float32) * a + 60 * (1 - a)).astype(np.uint8), cv2.COLOR_RGB2GRAY)
    return g


def pana_in_margine(img, M):
    """O imagine întreagă, mutată cu M: unde s-ar vedea o margine goală, mutarea scade treptat până la ea (pe 8% din
    lățime), deci marginea imaginii rămâne marginea ecranului."""
    h, w = img.shape[:2]
    X, Y = np.meshgrid(np.arange(w, dtype=np.float32), np.arange(h, dtype=np.float32))
    I = cv2.invertAffineTransform(M)
    SX, SY = (I[i, 0] * X + I[i, 1] * Y + I[i, 2] for i in (0, 1))
    lin = lambda d: (lambda t: t * t * (3 - 2 * t))(np.clip(d / (0.08 * w), 0, 1))
    px, py = np.ones_like(X), np.ones_like(X)
    if SX[:, 0].min() < 0:
        px *= lin(X)
    if SX[:, -1].max() > w - 1:
        px *= lin(w - 1 - X)
    if SY[0].min() < 0:
        py *= lin(Y)
    if SY[-1].max() > h - 1:
        py *= lin(h - 1 - Y)
    return cv2.remap(img, np.float32(X + (SX - X) * px), np.float32(Y + (SY - Y) * py), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)


def main():
    orig = np.array(Image.open(sys.argv[1]).convert('RGBA'))
    edit = np.array(Image.open(sys.argv[2]).convert('RGBA'))
    # o imagine întreagă (nu o piesă decupată) poate avea un rând gol pe margine: îl umple cel de lângă
    intreaga = (edit[:, :, 3] == 255).mean() > 0.98
    if intreaga:
        gol = edit[:, :, 3] < 255
        jos, dreapta = np.nonzero(~gol.all(1))[0], np.nonzero(~gol.all(0))[0]
        edit = np.pad(edit[jos[0]:jos[-1] + 1, dreapta[0]:dreapta[-1] + 1],
                      ((jos[0], edit.shape[0] - 1 - jos[-1]), (dreapta[0], edit.shape[1] - 1 - dreapta[-1]), (0, 0)), mode='edge')
        edit[:, :, 3] = 255
    k = edit.shape[1] / orig.shape[1]                       # rezoluția editatei, în cadrul originalului
    W, H = round(orig.shape[1] * k), round(orig.shape[0] * k)
    o = cv2.resize(orig, (W, H), interpolation=cv2.INTER_CUBIC)
    # întâi editata întinsă la proporțiile originalului (de cele mai multe ori modelul doar o turtise)
    e0 = cv2.resize(edit, (W, H), interpolation=cv2.INTER_AREA)
    orb = cv2.ORB_create(6000)
    ko, do = orb.detectAndCompute(gri(o), None)
    ke, de = orb.detectAndCompute(gri(e0), None)
    m = cv2.BFMatcher(cv2.NORM_HAMMING, crossCheck=True).match(de, do)
    m = sorted(m, key=lambda x: x.distance)[:1500]
    src = np.float32([ke[x.queryIdx].pt for x in m])
    dst = np.float32([ko[x.trainIdx].pt for x in m])
    M, inl = cv2.estimateAffine2D(src, dst, method=cv2.RANSAC, ransacReprojThreshold=3.0, maxIters=5000)
    n = int(inl.sum()) if inl is not None else 0
    print(f'{len(m)} potriviri, {n} bune; matrice {np.round(M, 4).tolist()}')
    if intreaga:
        out = pana_in_margine(e0, M)
    else:
        out = cv2.warpAffine(e0, M, (W, H), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=(0, 0, 0, 0))
    # cât de bine se suprapun părțile neschimbate (eroarea medie pe pixelii opaci din amândouă)
    a = (o[:, :, 3] > 200) & (out[:, :, 3] > 200)
    err = np.abs(o[:, :, :3].astype(np.float32) - out[:, :, :3].astype(np.float32)).mean(-1)[a]
    print(f'eroare mediană pe ce se suprapune: {np.median(err):.1f} (din 255)')
    Image.fromarray(out, 'RGBA').save(sys.argv[3], optimize=True)


if __name__ == '__main__':
    main()
