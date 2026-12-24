"""Curăță din unealtă o piesă de hartă (sau altă imagine cu fundal străveziu) venită de la un model: acoperă ce a pictat
modelul în plus (un fir de fum, un corn, un cap de cal), șterge firimituri, umple un gol din peticul de pământ, apoi
aduce contrastul mărunt la cel al pieselor Baumului din Actul 1. Fără nicio generare.

    python Tools/img/curata_piesa.py intrare.png iesire.png --reteta piesa_conac.txt [--verifica v.jpg]

Rețeta e un fișier text de lângă imagine, cu câte o faptă pe rând, făcute în ordinea din fișier (# = notă). Punctele
sunt în pixelii imaginii de intrare; un poligon e „x,y x,y x,y”, iar „x0,y0,x1,y1” e o cutie:
- taie=x0,y0,x1,y1                     păstrează doar fereastra asta (punctele de după sunt tot în pixelii de intrare);
- clona=<poligon>|dx,dy[|pană]         acoperă locul cu ce se află la depărtarea dx,dy (aceeași iarbă, același zid);
                                       lumina e potrivită cu ce e în jur; forma piesei nu se schimbă;
- clona-tot=<poligon>|dx,dy[|pană]     la fel, dar aduce și forma (umple un gol din pământ);
- sterge=<poligon>[|pană]              devine străveziu;
- umple=<poligon>|r,g,b[|pană]         o culoare (interiorul întunecat al unei boxe), cu un grăunte slab;
- nuanta=<poligon>|r,g,b|cât[|pană]    trage culoarea locului spre r,g,b (0–255), păstrând lumina;
- saturatie=K, lumina=K                pentru toată piesa (1 = neschimbat);
- scara=S                              înălțimea piesei din ecran, ca în „piesa=” (după ea se măsoară claritatea);
- inaltime=N                           înălțimea păstrată, în pixeli (implicit: dublul celei de pe ecran, cât ține jocul);
- claritate=C                          contrastul mărunt e ridicat până când claritatea măsurată la mărimea de pe ecran
                                       ajunge la C (piesele Baumului: 306–967); rosturile mai mult decât muchiile;
- contrast=K                           contrastul larg, pe bucăți de 6–10 pixeli de ecran (0 = deloc; 0,15 = puțin).

--verifica scrie piesa pe gri, înainte și după, cu locurile atinse. La sfârșit spune cifrele față de Baum.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masoara_baum as mb  # noqa: E402

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])


def masca(text, w, h, pana, ox=0, oy=0):
    """A polygon (or a box) as a soft mask."""
    pts = [[float(v) for v in p.split(',')] for p in text.split()]
    if len(pts) == 1 and len(pts[0]) == 4:
        x0, y0, x1, y1 = pts[0]
        pts = [[x0, y0], [x1, y0], [x1, y1], [x0, y1]]
    m = np.zeros((h, w), np.uint8)
    cv2.fillPoly(m, [np.array([[x - ox, y - oy] for x, y in pts]).round().astype(np.int32)], 255)
    m = m.astype(np.float32) / 255
    return cv2.GaussianBlur(m, (0, 0), pana) if pana > 0 else m


def mutat(a, dx, dy):
    """What lies at the offset dx,dy, brought here."""
    h, w = a.shape[:2]
    M = np.float32([[1, 0, -dx], [0, 1, -dy]])
    return cv2.warpAffine(a, M, (w, h), flags=cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)


def clona(rgb, alfa, m, dx, dy, tot, pana):
    s, sa = mutat(rgb, dx, dy), mutat(alfa, dx, dy)
    if not tot:
        # the light of the place, read in a ring round it, not on it; and the same ring round the source
        inel = np.clip(cv2.GaussianBlur((m > 0.02).astype(np.float32), (0, 0), 3 * pana + 4) * 2, 0, 1) * (m < 0.02)
        p, ps = inel * (alfa > 0.9), inel * (sa > 0.9)
        if p.sum() > 40 and ps.sum() > 40:
            ton = np.array([np.average(np.log(np.maximum(rgb[..., c], 0.01)), weights=p) -
                            np.average(np.log(np.maximum(s[..., c], 0.01)), weights=ps) for c in range(3)])
            s = np.clip(s * np.exp(np.clip(ton, -0.35, 0.35))[None, None].astype(np.float32), 0, 1)
        k = (m * (sa > 0.5))[..., None]
        return rgb * (1 - k) + s * k, alfa
    # colour and shape together, laid over
    ka = m * sa
    a2 = ka + alfa * (1 - ka)
    out = np.where(a2[..., None] > 1e-3, (s * ka[..., None] + rgb * (alfa * (1 - ka))[..., None]) /
                   np.maximum(a2, 1e-3)[..., None], rgb)
    return out, a2


def sangereaza(rgb, alfa, raza=6):
    """The colours of the full pixels spread under the transparent ones, so that filters do not darken the edge."""
    plin = (alfa > 0.9).astype(np.float32)
    num, den = cv2.GaussianBlur(rgb * plin[..., None], (0, 0), raza), cv2.GaussianBlur(plin, (0, 0), raza)
    return np.where((plin > 0.5)[..., None], rgb, num / np.maximum(den, 1e-3)[..., None])


def contrastul(rgb, alfa, k, fin, larg):
    """Fine contrast (k = pixels of the picture per pixel of the screen). The gaps between shingles and stones are
    deepened more than the rims are lit; nothing may stand out by more than two times."""
    plin = sangereaza(rgb, alfa)
    x = np.log(np.maximum(plin @ GRI, 0.012)).astype(np.float32)
    f = x - cv2.GaussianBlur(x, (0, 0), 1.1 * k)
    g = cv2.GaussianBlur(x, (0, 0), 1.1 * k) - cv2.bilateralFilter(cv2.GaussianBlur(x, (0, 0), 1.1 * k), -1, 0.5, 5 * k)
    d = fin * np.where(f < 0, 1.25, 0.85) * f + larg * np.where(g < 0, 1.3, 0.8) * g
    d = 0.7 * np.tanh(d / 0.7)
    return np.clip(rgb * np.exp(d)[..., None], 0, 1)


def pe_gri(rgb, alfa):
    return rgb * alfa[..., None] + 0.41 * (1 - alfa[..., None])


def main():
    ap = argparse.ArgumentParser(description='Curăță o piesă de hartă după o rețetă și o aduce la contrastul Baumului.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()

    im = np.asarray(Image.open(a.intrare).convert('RGBA'), np.float32) / 255
    rgb, alfa = im[..., :3].copy(), im[..., 3].copy()
    h, w = alfa.shape
    ox = oy = 0
    atins = np.zeros((h, w), np.float32)
    inainte = pe_gri(rgb, alfa)
    opt = {'saturatie': 1.0, 'lumina': 1.0, 'scara': 0.27, 'inaltime': 0.0, 'claritate': 0.0, 'contrast': 0.0}
    rng = np.random.default_rng(7)
    with open(a.reteta, encoding='utf-8') as f:
        randuri = [r.strip() for r in f if r.strip() and not r.strip().startswith('#') and '=' in r]
    for rand in randuri:
        cheie, val = (t.strip() for t in rand.split('=', 1))
        if cheie in opt:
            opt[cheie] = float(val)
            continue
        p = [t.strip() for t in val.split('|')]
        if cheie == 'taie':
            x0, y0, x1, y1 = (int(float(v)) for v in p[0].split(','))
            rgb, alfa, atins = rgb[y0 - oy:y1 - oy, x0 - ox:x1 - ox], alfa[y0 - oy:y1 - oy, x0 - ox:x1 - ox], \
                atins[y0 - oy:y1 - oy, x0 - ox:x1 - ox]
            inainte = inainte[y0 - oy:y1 - oy, x0 - ox:x1 - ox]
            ox, oy = x0, y0
            h, w = alfa.shape
            continue
        pana = {'clona': 2, 'clona-tot': 2, 'sterge': 1, 'umple': 3, 'nuanta': 3}.get(cheie)
        if pana is None:
            raise SystemExit(f'rând necunoscut în rețetă: {rand}')
        pana = {'clona': p[2:], 'clona-tot': p[2:], 'sterge': p[1:], 'umple': p[2:], 'nuanta': p[3:]}[cheie] or [pana]
        pana = float(pana[0])
        m = masca(p[0], w, h, pana, ox, oy)
        atins = np.maximum(atins, m)
        if cheie in ('clona', 'clona-tot'):
            dx, dy = (float(v) for v in p[1].split(','))
            rgb, alfa = clona(rgb, alfa, m, dx, dy, cheie == 'clona-tot', pana)
        elif cheie == 'sterge':
            alfa = alfa * (1 - m)
        elif cheie == 'umple':
            c = np.float32([float(v) for v in p[1].split(',')]) / 255
            graunte = cv2.GaussianBlur(rng.standard_normal((h, w)).astype(np.float32), (0, 0), 1.2)
            strat = np.clip(c[None, None] * (1 + 0.35 * graunte / max(graunte.std(), 1e-6) * 0.4)[..., None], 0, 1)
            rgb = rgb * (1 - m[..., None]) + strat * m[..., None]
        elif cheie == 'nuanta':
            c = np.float32([float(v) for v in p[1].split(',')]) / 255
            lum = rgb @ GRI
            tinta = np.clip(lum[..., None] * (c / max(float(c @ GRI), 1e-3))[None, None], 0, 1)
            k = (float(p[2]) * m)[..., None]
            rgb = rgb * (1 - k) + tinta * k

    # crop to what is seen
    ys, xs = np.nonzero(alfa > 0.04)
    y0, y1, x0, x1 = max(0, ys.min() - 6), min(h, ys.max() + 7), max(0, xs.min() - 6), min(w, xs.max() + 7)
    rgb, alfa, atins, inainte = rgb[y0:y1, x0:x1], alfa[y0:y1, x0:x1], atins[y0:y1, x0:x1], inainte[y0:y1, x0:x1]
    # to the height that is kept
    n = int(opt['inaltime']) or round(2 * opt['scara'] * mb.H)
    if alfa.shape[0] > n:
        img = mb.la_marime(np.dstack([np.clip(rgb, 0, 1), alfa]).astype(np.float32), round(alfa.shape[1] * n / alfa.shape[0]), n)
        rgb, alfa = img[..., :3], img[..., 3]
    k = alfa.shape[0] / (opt['scara'] * mb.H)
    lum = (rgb @ GRI)[..., None]
    rgb = np.clip((lum + (rgb - lum) * opt['saturatie']) * opt['lumina'], 0, 1)
    if opt['contrast'] > 0:
        rgb = contrastul(rgb, alfa, k, 0.0, opt['contrast'])
    if opt['claritate'] > 0:
        def cifra(f):
            return mb.masoara(np.dstack([contrastul(rgb, alfa, k, f, 0.0), alfa]), 'piesa', opt['scara'])['claritate']
        jos, sus = 0.0, 4.0
        if cifra(0.0) < opt['claritate']:
            for _ in range(11):
                mij = (jos + sus) / 2
                jos, sus = (mij, sus) if cifra(mij) < opt['claritate'] else (jos, mij)
            rgb = contrastul(rgb, alfa, k, sus, 0.0)
            print(f'contrastul mărunt ridicat: ×{sus:.2f}')
    out = np.dstack([np.clip(rgb, 0, 1), np.clip(alfa, 0, 1)])
    out[..., 3][out[..., 3] < 0.04] = 0
    Image.fromarray((out * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    print(f'{a.iesire}: {out.shape[1]}x{out.shape[0]} ({out.shape[0] / (opt["scara"] * mb.H):.2f} pixeli de imagine pe pixel de ecran)')
    if a.verifica:
        g2 = pe_gri(out[..., :3], out[..., 3])
        sus = cv2.resize(inainte, (g2.shape[1], g2.shape[0]), interpolation=cv2.INTER_AREA)
        cont = cv2.morphologyEx((cv2.resize(atins, (g2.shape[1], g2.shape[0])) > 0.3).astype(np.uint8), cv2.MORPH_GRADIENT,
                                np.ones((3, 3), np.uint8)) > 0
        sus[cont] = (0, 1, 1)
        Image.fromarray((np.clip(np.vstack([sus, g2]), 0, 1) * 255).astype(np.uint8)).save(a.verifica, quality=92)
    mb.arata(a.iesire, mb.masoara(a.iesire, 'piesa', opt['scara']), 'piesa')


if __name__ == '__main__':
    main()
