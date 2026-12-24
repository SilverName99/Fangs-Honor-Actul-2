"""Dă nopții făcute din unealtă culorile pe care le are noaptea Baumului: iarba verzuie, pământul gol albastru-violet,
lemnul și frunzele brune, băltoacele stinse. noapte_ca_baum.py nimerește lumina, dar trage toate culorile spre același
gri-albastru (iarba iese „ca sub brumă”). Unealta de față citește dintr-o pereche zi–noapte a Actului 1 ce nuanță ia
noaptea fiecare culoare de zi și o pune peste noaptea noastră, pixel cu pixel, după ziua ei. Fără nicio generare.

    python Tools/img/noapte_culori.py zi.png noapte.png iesire.png --pereche <zi Baum> <noapte Baum> [--cat 0.8]
    python Tools/img/noapte_culori.py zi.png noapte.png iesire.png --reteta harta_goala_culori.txt

- zi.png și noapte.png sunt una peste alta (noaptea făcută cu noapte_ca_baum.py din aceeași zi);
- --pereche se poate repeta: culorile se învață din toate perechile (taverna n-are pajiște: se adaugă ferma);
- --cat K         cât din nuanța învățată se pune (0–1); --lumina K, cât se apropie și lumina de cea învățată (0–1);
- --verde K       împinge verdele și brunul naturii ceva mai departe decât perechea (1 = ca ea);
- --rece K        din K (de ex. 0.02) în sus, muchiile rămân reci: cât din nuanță se pierde pe luciri (0 = nimic);
- --doar "<poligon> [+ <poligon>] [; <de scos>]" [--pana P]   lucrează doar acolo;
- --nuante h0,h1[,s]   lucrează doar pe ce are ziua nuanța dintre h0 și h1 grade (și saturația peste s): 33,75 = iarba;
- --tine-cifrele  la sfârșit readuce luminozitatea și roșu/albastru la cele de dinainte;
- --potoleste "<poligon>|V"   nimic din poligon nu trece de lumina V (0–255): garduri și muchii pe care bătea soarele;
- --apa "<poligon>|r,g,b"     apa din poligon ia nuanța și lumina asta (în Baum: 38,51,78);
- --ridica "<poligon>|K[|pana]"   înmulțește lumina din poligon cu K (0.8 = mai închis);
- --nuanta "<poligon>|cald,verde[|pana]"   mută nuanța locului, fără să-i schimbe lumina (0.15,0 = pământ mai brun;
                  0,0.05 = mai verde);
- --iarba "<poligon>|g/b,r/b[|h0,h1[|pana]]"   iarba din poligon (ce are ziua nuanța peste h0 grade, lin până la h1;
                  27,31: pământul și gardurile sunt sub 27) ajunge la raporturile verde/albastru și roșu/albastru date;
                  firele mai verzi ziua rămân mai verzi, lumina nu se schimbă (iarba tavernei: 0.95,0.80);
- --sclipiri "V[|<poligon>]"    cele mai luminoase 0,1% muchii (lemn, piatră, șindrilă) urcă până la V (în Baum:
                  130–200); în poligon (o balustradă, iarba din față) nu se adaugă luciri.

Rețeta (--reteta) are câte o opțiune pe rând, fără „--”: „pereche=<zi>|<noapte>”, „cat=0.9”, „apa=…”; rândurile cu #
sunt note. Punctele sunt în pixeli la 1920×1080 pentru o hartă sau o zonă și în pixelii ei pentru o piesă cu fundal
străveziu. La sfârșit spune cât din imagine e verde sau brun noaptea (peste 18/255 și cu cel puțin 2% peste albastru),
lângă aceeași cifră a perechii.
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


def netezit(a, sigma):
    """Gaussian smoothing of a table along its three axes, for any sigma (a wide one too)."""
    d = np.arange(N)[:, None] - np.arange(N)[None]
    g = np.exp(-0.5 * (d / sigma) ** 2)
    return np.einsum('ai,bj,ck,ijk->abc', g, g, g, a, optimize=True) / (sigma ** 3 * 15.75)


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
        s = np.stack([netezit(suma[..., c], sigma) for c in range(3)], -1)
        k = netezit(cate, sigma)
        w = (1 - plin) * np.clip(k / 6.0, 0, 1)
        tabel += w[..., None] * s / np.maximum(k, 1e-9)[..., None]
        plin += w
    return (tabel / np.maximum(plin, 1e-9)[..., None]).astype(np.float32)


def aplica(tabel, t):
    """Trilinear look-up."""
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


def apa(out, zi, veche, text, w, h, k):
    """The water of a polygon: what the first step made a strong blue (it mirrors the sky by day) takes the tint and
    the light of Baum's night puddles."""
    bucati = text.split('|')
    m = nb.masca_poligoane(bucati[0], w, h)
    ton = np.float32([float(v) for v in bucati[1].split(',')]) / 255
    lum = out @ GRI
    e = m & (veche[..., 2] > veche[..., 0] * 2.3) & (veche[..., 2] > 0.17) & (zi[..., 2] > zi[..., 0] * 0.93)
    e = cv2.morphologyEx(e.astype(np.uint8), cv2.MORPH_CLOSE, nb.disc(1.5 * k)).astype(bool) & m
    if e.sum() < 20:
        return out
    g = cv2.GaussianBlur(cv2.dilate(e.astype(np.uint8), nb.disc(1)).astype(np.float32), (0, 0), 0.8 * k) * m
    rel = np.clip(lum / max(1e-4, float(np.median(lum[e]))), 0.25, 1.35)
    return out * (1 - g[..., None]) + (rel[..., None] * ton) * g[..., None]


def potoleste(out, text, w, h):
    bucati = text.split('|')
    v = float(bucati[1]) / 255
    m = cv2.GaussianBlur(nb.masca_poligoane(bucati[0], w, h).astype(np.float32), (0, 0), 1.5)
    lum = np.maximum(out @ GRI, 1e-4)
    de_la = 0.55 * v
    nou = np.where(lum > de_la, de_la + (v - de_la) * np.tanh(np.maximum(lum - de_la, 0) / (v - de_la)), lum)
    return out * (1 + (nou / lum - 1) * m)[..., None]


def ridica(out, text, w, h, k):
    bucati = text.split('|')
    m = nb.masca_poligoane(bucati[0], w, h).astype(np.float32)
    m = cv2.GaussianBlur(m, (0, 0), (float(bucati[2]) if len(bucati) > 2 else 8.0) * k)
    return out * np.exp(np.log(float(bucati[1])) * m)[..., None]


def nuanta_mutata(out, text, w, h, k):
    """The tint of a place, moved: log(red/blue) by the first number, green against the other two by the second."""
    bucati = text.split('|')
    du, dv = (float(v) for v in bucati[1].split(','))
    m = nb.masca_poligoane(bucati[0], w, h).astype(np.float32)
    m = cv2.GaussianBlur(m, (0, 0), (float(bucati[2]) if len(bucati) > 2 else 8.0) * k)[..., None]
    nou = out * np.exp(m * np.float32([0.5 * du - dv / 3, 2 * dv / 3, -0.5 * du - dv / 3]))
    return nou / np.maximum(nou @ GRI, 1e-4)[..., None] * (out @ GRI)[..., None]


def iarba(out, z, text, w, h, k):
    """The grass of a polygon, told from the dirt by its day hue, brought to a tint (green/blue, red/blue): the median of
    the place reaches it, and the blades keep a part of their day differences. The light stays."""
    bucati = text.split('|')
    gb, rb = (float(v) for v in bucati[1].split(','))
    h0, h1 = (float(v) for v in bucati[2].split(',')) if len(bucati) > 2 else (27.0, 31.0)
    m = nb.masca_poligoane(bucati[0], w, h).astype(np.float32)
    m = cv2.GaussianBlur(m, (0, 0), (float(bucati[3]) if len(bucati) > 3 else 6.0) * k)
    zb = cv2.GaussianBlur(z, (0, 0), 1.4 * k)
    hsv = cv2.cvtColor(zb, cv2.COLOR_RGB2HSV)
    g = np.clip((hsv[..., 0] - h0) / max(h1 - h0, 0.1), 0, 1) * np.clip((130 - hsv[..., 0]) / 20, 0, 1)
    g = g * np.clip((hsv[..., 1] - 0.12) / 0.10, 0, 1)
    m = m * cv2.GaussianBlur(g.astype(np.float32), (0, 0), 1.2 * k)
    lum = np.maximum(out @ GRI, 1e-4)
    e = (m > 0.6) & (lum > 8 / 255)
    if e.sum() < 30:
        print('iarba: poligon fără iarbă:', bucati[0][:40])
        return out
    a, zz = np.maximum(out, 1e-4), np.maximum(zb, 1e-3)
    u, v = np.log(a[..., 0] / a[..., 2]), np.log(a[..., 1] / a[..., 2])
    du = np.clip(np.log(zz[..., 0] / zz[..., 1]), -0.4, 0.8)                    # by day: redder or greener blades
    du = du - float(np.median(du[e]))
    u2 = u + m * (np.log(rb) - float(np.median(u[e])) + 0.25 * du)
    v2 = v + m * (np.log(gb) - float(np.median(v[e])) - 0.15 * du)
    r, g_, b = np.exp(u2), np.exp(v2), 1.0
    s = lum / (GRI[0] * r + GRI[1] * g_ + GRI[2] * b)
    return np.dstack([r * s, g_ * s, s]).astype(np.float32)


def sclipiri(out, plin, varf, k, fara=None):
    """The few cold glints Baum's nights have: the sharpest light rims rise until the brightest 0.1% reach `varf`; none
    is added where `fara` is set."""
    lum = np.maximum(out @ GRI, 1e-4)
    acum = float(np.quantile(lum[plin], 0.999)) * 255
    if acum >= varf:
        return out
    fin = lum - cv2.GaussianBlur(lum, (0, 0), 3 * k)
    prag = float(np.quantile(fin[plin], 0.985))
    t = np.clip((fin - prag) / max(1e-4, float(np.quantile(fin[plin], 0.9995)) - prag), 0, 1) * plin
    if fara is not None:
        t = t * (1 - cv2.GaussianBlur(fara.astype(np.float32), (0, 0), 3 * k))
    lo, hi = 1.0, 6.0
    for _ in range(18):
        mij = (lo + hi) / 2
        p = np.quantile((lum * (1 + (mij - 1) * t))[plin], 0.999) * 255
        lo, hi = (mij, hi) if p < varf else (lo, mij)
    f = 1 + (hi - 1) * t
    nou = out * f[..., None]
    rece = (lum * f)[..., None] * (np.float32([0.80, 0.95, 1.22]) / float(np.float32([0.80, 0.95, 1.22]) @ GRI))
    return nou * (1 - 0.6 * t[..., None]) + rece * (0.6 * t[..., None])


def din_reteta(cale):
    out = []
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if linie and not linie.startswith('#'):
                cheie, _, val = (t.strip() for t in linie.partition('='))
                out += [f'--{cheie}'] + ([v.strip() for v in val.split('|')] if cheie == 'pereche' else [val] if val else [])
    return out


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
    ap.add_argument('--potoleste', action='append', default=[], metavar='POLIGON|V')
    ap.add_argument('--apa', action='append', default=[], metavar='POLIGON|R,G,B')
    ap.add_argument('--ridica', action='append', default=[], metavar='POLIGON|K')
    ap.add_argument('--nuanta', action='append', default=[], metavar='POLIGON|CALD,VERDE')
    ap.add_argument('--iarba', action='append', default=[], metavar='POLIGON|GB,RB')
    ap.add_argument('--sclipiri', metavar='V[|POLIGON]')
    arg = sys.argv[1:]
    if '--reteta' in arg:
        i = arg.index('--reteta')
        arg = arg[:i] + din_reteta(arg[i + 1]) + arg[i + 2:]
    a = ap.parse_args(arg)

    zi, no = nb.incarca(a.zi), nb.incarca(a.noapte)
    h, w = no.shape[:2]
    if zi.shape[:2] != (h, w):
        zi = nb.incarca(a.zi, (w, h))
    alfa, plin = no[..., 3], no[..., 3] > 0.9
    piesa = (alfa < 0.99).mean() > 0.005
    if piesa:
        nb.CADRU[:] = [float(w), float(h)]
    k = 1.0 if piesa else h / 1080.0
    z, n = zi[..., :3], no[..., :3].copy()
    tabel = invata(a.pereche)
    tinta = np.maximum(aplica(tabel, trasaturi(z, 1.6 * max(k, 0.6))), 1e-4)
    tl = np.maximum(tinta @ GRI, 1e-4)
    nuanta = np.log(tinta / tl[..., None])
    if a.verde != 1.0:                                   # away from the blue: what is green or brown, a little more
        cald = np.clip((np.maximum(nuanta[..., 0], nuanta[..., 1]) - nuanta[..., 2] + 0.12) / 0.15, 0, 1)
        nuanta = nuanta + (np.log(a.verde) * cald)[..., None] * np.float32([0.45, 0.45, -1.0])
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
    out = np.exp(vechi * (1 - c) + nuanta * c)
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
    for t in a.nuanta:
        out = nuanta_mutata(out, t, w, h, k)
    for t in a.iarba:
        out = iarba(out, z, t, w, h, k)
    for t in a.ridica:
        out = ridica(out, t, w, h, k)
    for t in a.potoleste:
        out = potoleste(out, t, w, h)
    for t in a.apa:
        out = apa(out, z, n, t, w, h, k)
    if a.sclipiri:
        v, _, unde = a.sclipiri.partition('|')
        out = sclipiri(out, plin, float(v), k, nb.masca_poligoane(unde, w, h) if unde.strip() else None)
    out = np.clip(out, 0, 1)
    if piesa:
        Image.fromarray((np.dstack([out, alfa]) * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    else:
        Image.fromarray((out * 255 + 0.5).astype(np.uint8)).save(a.iesire)
    pz, pn = nb.perechea(*a.pereche[0])
    vp = (pz[..., 3] > 0.9) & (pn[..., 3] > 0.9)
    print(f'{a.iesire}: verde sau brun {natura(n, plin):.1f}% -> {natura(out, plin):.1f}% '
          f'(perechea: {natura(pn[..., :3], vp):.1f}%); cele mai luminoase 0,1%: '
          f'{float(np.quantile((out @ GRI)[plin], 0.999)) * 255:.0f}/255')


if __name__ == '__main__':
    main()
