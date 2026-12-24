"""Dă nopții făcute din unealtă culorile pe care le are noaptea Baumului: iarba verzuie, pământul gol albastru-violet,
lemnul și frunzele brune, băltoacele stinse. noapte_ca_baum.py nimerește lumina, dar trage toate culorile spre același
gri-albastru (iarba iese „ca sub brumă”). Unealta de față citește dintr-o pereche zi–noapte a Actului 1 ce nuanță ia
noaptea fiecare culoare de zi și o pune peste noaptea noastră, pixel cu pixel, după ziua ei. Fără nicio generare.

    python Tools/img/noapte_culori.py zi.png noapte.png iesire.png --pereche <zi Baum> <noapte Baum> [--cat 0.8]

- zi.png și noapte.png sunt una peste alta (noaptea făcută cu noapte_ca_baum.py din aceeași zi);
- --pereche se poate repeta: culorile se învață din toate perechile (taverna n-are pajiște: se adaugă ferma);
- --cat K         cât din nuanța învățată se pune (0–1); --lumina K, cât se apropie și lumina de cea învățată (0–1);
- --doar "<poligon> [+ <poligon>] [; <de scos>]" [--pana P]   lucrează doar acolo;
- --nuante h0,h1[,s]   lucrează doar pe ce are ziua nuanța dintre h0 și h1 grade (și saturația peste s): 33,75 = iarba;
- --verde K       împinge verdele și brunul naturii ceva mai departe decât perechea (1 = ca ea);
- --rece K        din K (de ex. 0.02) în sus, muchiile rămân reci: cât din nuanță se pierde pe luciri (0 = nimic);
- --tine-cifrele  la sfârșit readuce luminozitatea și roșu/albastru la cele de dinainte (cifrele sunt deja ale Baumului).

Punctele sunt în pixeli la 1920×1080 pentru o hartă sau o zonă și în pixelii ei pentru o piesă cu fundal străveziu.
La sfârșit spune cât din imagine e verde sau brun noaptea (peste 18/255 și cu cel puțin 2% peste albastru), lângă
aceeași cifră a perechii.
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

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])
N = 26                                              # bins on each axis of the table
MIN = np.float32([-0.5, -1.7, np.log(0.02)])        # log r/g, log b/g, log light: the corner of the table
MAX = np.float32([1.0, 0.6, 0.0])


def trasaturi(rgb, blur):
    """What the table is read by: the day colour, a little blurred, as log r/g, log b/g and log light."""
    a = np.maximum(cv2.GaussianBlur(rgb, (0, 0), blur) if blur > 0 else rgb, 1e-3)
    x = np.dstack([np.log(a[..., 0] / a[..., 1]), np.log(a[..., 2] / a[..., 1]), np.log(np.maximum(a @ GRI, 1e-3))])
    return np.clip((x - MIN) / (MAX - MIN), 0, 1) * (N - 1)


def invata(perechi):
    """The table: day colour -> night colour. Bins the pairs do not fill are read from wider and wider blurs of it."""
    suma, cate = np.zeros((N, N, N, 3)), np.zeros((N, N, N))
    for zi, noapte in perechi:
        z, n = nb.perechea(zi, noapte)
        v = (z[..., 3] > 0.9) & (n[..., 3] > 0.9)
        t = trasaturi(z[..., :3], 0.8)[v]
        i = (t + 0.5).astype(int)
        plat = (i[:, 0] * N + i[:, 1]) * N + i[:, 2]
        for c in range(3):
            suma[..., c] += np.bincount(plat, weights=n[..., c][v], minlength=N ** 3).reshape(N, N, N)
        cate += np.bincount(plat, minlength=N ** 3).reshape(N, N, N)
    tabel, plin = np.zeros((N, N, N, 3)), np.zeros((N, N, N))
    for sigma in (0.7, 1.4, 2.8, 5.6, 11.0):
        s = np.stack([nb.neted3(suma[..., c], sigma) for c in range(3)], -1)
        k = nb.neted3(cate, sigma)
        w = (1 - plin) * np.clip(k / 6.0, 0, 1)
        tabel += w[..., None] * s / np.maximum(k, 1e-9)[..., None]
        plin += w
    return (tabel / np.maximum(plin, 1e-9)[..., None]).astype(np.float32)


def aplica(tabel, t):
    i0 = np.clip(np.floor(t).astype(np.int32), 0, N - 2)
    f = t - i0
    out = np.zeros(t.shape, np.float32)
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1):
                w = (f[..., 0] if a else 1 - f[..., 0]) * (f[..., 1] if b else 1 - f[..., 1]) * \
                    (f[..., 2] if c else 1 - f[..., 2])
                out += tabel[i0[..., 0] + a, i0[..., 1] + b, i0[..., 2] + c] * w[..., None]
    return out


def natura(rgb, v):
    """The share of green or brown at night: lighter than 18/255, the green or the red over the blue by 2%."""
    m = v & (rgb.max(-1) > 18 / 255) & (np.maximum(rgb[..., 0], rgb[..., 1]) > rgb[..., 2] * 1.02)
    return float(m.sum() / max(1, v.sum()) * 100)


def main():
    ap = argparse.ArgumentParser(description='Culorile naturii noaptea, învățate dintr-o pereche a Baumului.')
    ap.add_argument('zi')
    ap.add_argument('noapte')
    ap.add_argument('iesire')
    ap.add_argument('--pereche', nargs=2, action='append', required=True, metavar=('ZI_BAUM', 'NOAPTE_BAUM'))
    ap.add_argument('--cat', type=float, default=0.8)
    ap.add_argument('--lumina', type=float, default=0.0)
    ap.add_argument('--verde', type=float, default=1.0)
    ap.add_argument('--rece', type=float, default=0.0)
    ap.add_argument('--doar')
    ap.add_argument('--pana', type=float, default=6)
    ap.add_argument('--nuante')
    ap.add_argument('--tine-cifrele', action='store_true')
    a = ap.parse_args()

    zi, no = nb.incarca(a.zi), nb.incarca(a.noapte)
    h, w = no.shape[:2]
    if zi.shape[:2] != (h, w):
        zi = nb.incarca(a.zi, (w, h))
    alfa, plin = no[..., 3], no[..., 3] > 0.9
    piesa = (alfa < 0.99).mean() > 0.005
    if piesa:
        nb.CADRU[:] = [float(w), float(h)]
    k = h / 1080.0 if not piesa else 1.0
    z, n = zi[..., :3], no[..., :3].copy()
    tabel = invata(a.pereche)
    tinta = np.maximum(aplica(tabel, trasaturi(z, 1.6 * max(k, 0.6))), 1e-4)
    tl = np.maximum(tinta @ GRI, 1e-4)
    nuanta = np.log(tinta / tl[..., None])
    if a.verde != 1.0:                                   # away from the blue: what is green or brown, a little more
        cald = np.clip((np.maximum(nuanta[..., 0], nuanta[..., 1]) - nuanta[..., 2] + 0.05) / 0.15, 0, 1)
        nuanta = nuanta * (1 + (a.verde - 1) * cald)[..., None]
    lum = np.maximum(n @ GRI, 1e-4)
    vechi = np.log(np.maximum(n, 1e-4) / lum[..., None])

    m = np.ones((h, w), np.float32)
    if a.doar:
        m = cv2.GaussianBlur(nb.masca_poligoane(a.doar, w, h).astype(np.float32), (0, 0), a.pana * k)
    if a.nuante:
        q = [float(v) for v in a.nuante.split(',')]
        hue, sat, _ = nb.culori(cv2.GaussianBlur(z, (0, 0), 2.2 * k))
        g = np.clip((hue - q[0]) / 4 + 0.5, 0, 1) * np.clip((q[1] - hue) / 6 + 0.5, 0, 1)
        if len(q) > 2:
            g = g * np.clip((sat - q[2]) / 0.08 + 0.5, 0, 1)
        m = m * cv2.GaussianBlur(g.astype(np.float32), (0, 0), 1.5 * k)
    if a.rece > 0:                                       # a glint of the sky stays cold
        fin = lum - cv2.GaussianBlur(lum, (0, 0), 4 * k)
        m = m * (1 - np.clip((fin - a.rece) / (2 * a.rece), 0, 1) * 0.8)
    c = (a.cat * m)[..., None]
    x = vechi * (1 - c) + nuanta * c
    out = np.exp(x)
    l2 = lum
    if a.lumina > 0:                                     # the broad light, not the grain
        s = 5 * k
        p = plin.astype(np.float32)
        g = cv2.GaussianBlur((np.log(tl) - np.log(lum)) * p, (0, 0), s) / np.maximum(cv2.GaussianBlur(p, (0, 0), s), 1e-3)
        g = g - np.average(g[plin], weights=lum[plin])
        l2 = lum * np.exp(np.clip(g, -0.9, 0.9) * a.lumina * m)
    out = out / np.maximum(out @ GRI, 1e-4)[..., None] * l2[..., None]
    if a.tine_cifrele:
        v0, r0 = n[plin].max(-1).mean(), n[..., 0][plin].mean() / max(float(n[..., 2][plin].mean()), 1e-6)
        r1 = out[..., 0][plin].mean() / max(float(out[..., 2][plin].mean()), 1e-6)
        q = (r0 / max(float(r1), 1e-6)) ** 0.5
        out = out * np.float32([q, 1.0, 1 / q])
        out = out * (v0 / max(float(out[plin].max(-1).mean()), 1e-6))
    out = np.clip(out, 0, 1)
    if piesa:
        Image.fromarray((np.dstack([out, alfa]) * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    else:
        Image.fromarray((out * 255 + 0.5).astype(np.uint8)).save(a.iesire)
    pz, pn = nb.perechea(*a.pereche[0])
    vp = (pz[..., 3] > 0.9) & (pn[..., 3] > 0.9)
    print(f'{a.iesire}: verde sau brun {natura(n, plin):.1f}% -> {natura(out, plin):.1f}% (perechea: {natura(pn[..., :3], vp):.1f}%)')


if __name__ == '__main__':
    main()
