"""Desenul mărunt al unei nopți (fibra lemnului, firul de pai, tușa pietrei), luat din ziua peste care stă exact.

O noapte făcută de un model vine uneori moale: la mărimea din joc pare o poză mică, mărită, deși lumina, culorile și
așezarea ei sunt bune, iar celelalte cifre nu o prind. O ascuțire obișnuită îi pune margini albe. Aici, din loc în loc, se
citește cu cât e noaptea mai moale decât ziua ei și de câte ori e desenul ei mai tare, apoi i se dă exact partea care îi
lipsește. Ce e în afara focalizării ziua rămâne așa; ce e deja clar nu se schimbă.

    python Tools/img/desen_din_zi.py --proba <imagine>[@x0,y0,x1,y1] ...      proba de claritate, fără să schimbe nimic
    python Tools/img/desen_din_zi.py noapte.png iesire.png --zi zi.png [--cat 1] [--propriu 0.5] [--mijloc 0.2] [--varfuri 0.7]
                                     [--fara "<poligon>|K"] [--din "<poligon>|x0,y0,x1,y1"] [--pe "<poligon>|K"] [--cer "<poligon>"]

Proba, la 1920×1080, pe clădire (cutia de după @; fără ea, mijlocul imaginii):
- contrast fin = ce e mai mic de un pixel; contrast mijlociu = între unu și trei pixeli; amândouă în procente din lumina
  medie a locului;
- fin/mijlociu = proba propriu-zisă. Baumul are, noaptea, 0,95–1,30, iar ziua 0,72–1,24. Sub 0,9, noaptea e moale;
- claritate = varianța Laplacianului ×10⁴ pe treimea din mijloc: 55–98 în nopțile clădirilor Baumului.

Din rețeta lui noapte_zona.py se cheamă cu aceleași lucruri, după toate îndreptările de lumină și înaintea sclipirilor:
- desen=<cat>[|<propriu>[|<mijloc>[|<varfuri>[|<panta>]]]]
      cat = cât din desenul lipsă se dă (1 = tot, ca ziua);
      propriu = cât își ascute noaptea și desenul ei (0.5; Baumul are desenul ceva mai gros de un pixel, ziua mai fin);
      mijloc = cu cât scade contrastul de 1–3 pixeli (0.2 = cu 20%): modelul îl face prea tare când nu are desen fin;
      varfuri = cât se oprește desenul de la ce e deja deschis (0.7): vârfurile paielor nu se albesc;
      panta = de câte ori poate fi cel mult desenul nopții mai tare decât al zilei (3.2);
- desen-fara=<poligon>|K[|pană[|lărgire]]      unde ziua nu are același lucru (un animal mutat, jarul din vatră): acolo
      noaptea își ascute desenul ei de K ori (0 = rămâne cum e; 0.6 la animale, ca să nu iasă o dungă albă pe spinare;
      1.2 la zid și lemn); lărgire = cu câți pixeli crește poligonul, ca să prindă și conturul zilei;
- desen-din=<poligon>|x0,y0,x1,y1[|K[|pană]]      pământul de sub un animal care ziua stătea acolo: grăuntele lui vine
      dintr-un petic curat al zilei (colțurile lui), întins peste poligon; se face după desen-fara;
- desen-cat=<poligon>|K[|pană]       altă măsură într-un loc (0.75 pe un acoperiș de paie, care are desen mai mult decât piatra).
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

GRI = np.float32([0.299, 0.587, 0.114])
W, H = 1920, 1080
MOI = (0.0, 0.5, 0.7, 0.9, 1.1, 1.4)                # how soft a place may be, in pixels, against its day


def g(a, s):
    return cv2.GaussianBlur(a, (0, 0), s) if s > 0 else a


def treapta(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def cifre(rgb, cutie=None):
    """How sharp a picture is, whatever its light: the contrast under a pixel, that of 1-3 pixels, their ratio, and the
    clarity of the middle third (the same as masoara_baum.py)."""
    y = (rgb @ GRI).astype(np.float32)
    x0, y0, x1, y1 = cutie or (384, 130, 1536, 918)
    q = y[y0:y1, x0:x1]
    fin, mij = (q - g(q, 1)).std() / q.mean() * 100, (g(q, 1) - g(q, 3)).std() / q.mean() * 100
    lap = -4 * y[1:-1, 1:-1] + y[:-2, 1:-1] + y[2:, 1:-1] + y[1:-1, :-2] + y[1:-1, 2:]
    n = lap.shape[0]
    return {'fin': float(fin), 'mijlociu': float(mij), 'raport': float(fin / max(mij, 1e-6)),
            'claritate': float(lap[n // 3:2 * n // 3].var() * 1e4)}


def spune(nume, c, prag=0.9):
    print(f'{nume}: contrast fin {c["fin"]:.1f}, mijlociu {c["mijlociu"]:.1f}, fin/mijlociu {c["raport"]:.2f}, claritate '
          f'{c["claritate"]:.0f}  ->  ' + ('clară' if c['raport'] >= prag else 'MOALE: fin/mijlociu sub 0,9'))


def desenul_lipsa(ln, lz, panta_max, fereastra=9.0):
    """What the night's drawing lacks against the day's. Round each point: the blur of the day that looks most like the
    night there (the best correlation of what is under three pixels), and how many times stronger the night draws it
    (the slope); what is missing is that slope times what the blur took away. Where the two do not look alike, nothing."""
    hn = ln - g(ln, 3)
    mn = g(hn, fereastra)
    vn = g(hn * hn, fereastra) - mn ** 2
    pante, cor = [], []
    for s in MOI:
        a = g(lz, s)
        hz = np.clip(a - g(a, 3), -0.5, 0.5)                          # the edge of a day's shadow does not decide alone
        mz = g(hz, fereastra)
        vz, c = g(hz * hz, fereastra) - mz ** 2, g(hz * hn, fereastra) - mz * mn
        pante.append(np.clip(c / (vz + 2e-4), 0, panta_max))
        cor.append(np.clip(c / np.sqrt((vz + 2e-5) * (vn + 2e-5)), 0, 1))
    cor = np.stack(cor)
    p = np.exp((cor - cor.max(0)) / 0.015)
    p /= p.sum(0)
    lipsa = np.zeros_like(ln)
    for i, s in enumerate(MOI):
        if s:
            lipsa += p[i] * pante[i] * np.clip(lz - g(lz, s), -0.45, 0.45)
    moale = sum(p[i] * s for i, s in enumerate(MOI))
    panta = sum(p[i] * pante[i] for i in range(len(MOI)))
    return lipsa * treapta(cor.max(0), 0.25, 0.6), panta, moale


def intins(a, petic):
    """A clean patch of `a` laid over the whole frame: mirrored at its edges, each row of patches moved sideways, so that
    nothing repeats in a line."""
    x0, y0, x1, y1 = petic
    w, h = x1 - x0, y1 - y0
    yy, xx = np.mgrid[0:H, 0:W]
    rand = (yy - y0) // h
    pas = lambda v, n: np.where(v % (2 * n) < n, v % (2 * n), 2 * n - 1 - v % (2 * n))      # there and back
    return a[y0 + pas(yy - y0, h), x0 + pas(xx - x0 + rand * int(0.37 * w), w)]


def pune(no, zi, cat=1.0, propriu=0.0, mijloc=0.0, varfuri=0.7, panta=3.2, fara=(), din=(), cate=(), cer=None):
    """The night with the day's fine drawing. `cer` = how much each point is sky (0..1): it stays as it is."""
    lum = np.maximum(no @ GRI, 0).astype(np.float32)
    ln, lz = np.log(lum + 0.012).astype(np.float32), np.log(np.maximum(zi @ GRI, 0) + 0.03).astype(np.float32)
    add, pante, moale = desenul_lipsa(ln, lz, panta)
    pamant = np.ones((H, W), bool) if cer is None else cer < 0.2
    print(f'desenul zilei: noaptea era mai moale cu {np.median(moale[pamant]):.1f} px, desenul ei de '
          f'{np.median(pante[pamant]):.1f} ori mai tare')
    ascutit = np.clip(ln - g(ln, 1), -0.5, 0.5)                       # the night's own drawing
    add = add * cat + ascutit * propriu
    for t in cate:
        b = [v.strip() for v in t.split('|')]
        m = g(nb.masca_poligoane(b[0], W, H).astype(np.float32), float(b[2]) if len(b) > 2 else 4.0)
        add = add * (1 + (float(b[1]) - 1) * m)
    for t in fara:
        b = [v.strip() for v in t.split('|')]
        m = nb.masca_poligoane(b[0], W, H).astype(np.uint8)
        if len(b) > 3:
            m = cv2.dilate(m, nb.disc(int(b[3])))
        m = g(m.astype(np.float32), float(b[2]) if len(b) > 2 else 1.5)
        add = add * (1 - m) + float(b[1]) * ascutit * m
    for t in din:
        b = [v.strip() for v in t.split('|')]
        k = float(b[2]) if len(b) > 2 else float(np.median(pante[pamant]))
        m = g(nb.masca_poligoane(b[0], W, H).astype(np.float32), float(b[3]) if len(b) > 3 else 2.0)
        adus = intins(np.clip(lz - g(lz, 0.8), -0.45, 0.45), [int(v) for v in b[1].split(',')])
        add = add * (1 - m) + (k * adus + max(propriu, 0.5) * ascutit) * m
    if mijloc:
        add = add - mijloc * np.clip(g(ln, 1) - g(ln, 3), -0.6, 0.6)
    # what is already light takes less of the light side of the drawing: a straw tip does not turn white
    add = np.where(add > 0, add * (1 - varfuri * treapta(lum, 0.15, 0.36)), add)
    if cer is not None:
        add = add * (1 - np.clip(cer, 0, 1))
    return np.clip(no * np.exp(np.clip(add, -1.0, 0.6))[..., None], 0, 1).astype(np.float32)


def din_reteta(no, zi, r, cer=None):
    """The keys desen=, desen-fara=, desen-din=, desen-cat= of a recipe (noapte_zona.py)."""
    b = [float(v) for v in r['desen'].split('|')] + [None] * 5
    cat, propriu, mijloc, varfuri, panta = (v if v is not None else d for v, d in zip(b, (1.0, 0.0, 0.0, 0.7, 3.2)))
    return pune(no, zi, cat, propriu, mijloc, varfuri, panta, r.get('desen-fara', ()), r.get('desen-din', ()),
                r.get('desen-cat', ()), cer)


def deschide(cale):
    im = Image.open(cale).convert('RGB')
    return np.float32(im if im.size == (W, H) else im.resize((W, H), Image.LANCZOS)) / 255


def main():
    ap = argparse.ArgumentParser(description='Desenul mărunt al unei nopți moi, luat din ziua ei; proba de claritate.')
    ap.add_argument('noapte', nargs='?')
    ap.add_argument('iesire', nargs='?')
    ap.add_argument('--zi')
    ap.add_argument('--proba', nargs='+', metavar='IMAGINE')
    ap.add_argument('--cat', type=float, default=1.0)
    ap.add_argument('--propriu', type=float, default=0.0)
    ap.add_argument('--mijloc', type=float, default=0.0)
    ap.add_argument('--varfuri', type=float, default=0.7)
    ap.add_argument('--fara', action='append', default=[])
    ap.add_argument('--din', action='append', default=[])
    ap.add_argument('--pe', action='append', default=[], help='altă măsură într-un loc: „<poligon>|K”')
    ap.add_argument('--cer', help='pe unde e cerul: poligonul lui (rămâne neatins)')
    a = ap.parse_args()
    if a.proba:
        moi = 0
        for t in a.proba:
            cale, _, cutie = t.partition('@')
            c = cifre(deschide(cale), [int(v) for v in cutie.split(',')] if cutie else None)
            spune(os.path.basename(cale), c)
            moi += c['raport'] < 0.9
        sys.exit(1 if moi else 0)
    if not (a.noapte and a.iesire and a.zi):
        ap.error('dă noaptea, ieșirea și --zi; sau --proba')
    no, zi = deschide(a.noapte), deschide(a.zi)
    cer = nb.masca_poligoane(a.cer, W, H).astype(np.float32) if a.cer else None
    spune('înainte', cifre(no))
    rgb = pune(no, zi, a.cat, a.propriu, a.mijloc, a.varfuri, 3.2, a.fara, a.din, a.pe, cer)
    spune('acum', cifre(rgb))
    Image.fromarray((rgb * 255 + 0.5).astype(np.uint8)).save(a.iesire, optimize=True)


if __name__ == '__main__':
    main()
