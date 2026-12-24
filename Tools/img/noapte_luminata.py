"""Aprinde geamurile și felinarele într-o noapte făcută cu noapte_ca_baum.py: varianta „deschis” a unui loc (hanul între
18 și 23), ca taverna luminată a Actului 1. Doar ce scrie în fișierul de lumini se schimbă; restul rămâne pixel cu
pixel noaptea, deci cele două imagini stau exact una peste alta.

    python Tools/img/noapte_luminata.py noapte.png noapte_luminata.png --zi zi.png --textura zi_fara_soare.png \
        --lumini Surse/Satuc/nou/zone/han_lumini.txt [--verifica v.jpg]

--textura e ziua fără soare, scrisă de noapte_ca_baum.py --textura: lumina cade pe ea, deci se văd fibra lemnului și
rosturile pietrei, nu umbrele zilei. Fără ea se folosește ziua.

Fișierul de lumini, câte un rând (punctele, în pixeli la 1920×1080):
- geam=x0,y0,x1,y1[|<putere>[|<cutia altui geam>]]  un geam aprins, cu sticla și zăbrelele lui din imaginea de zi; a
      treia parte ia zăbrelele altui geam, dacă ale lui nu se văd bine;
- cade=<poligon>|<cx,cy>|<rx,ry>|<putere>[|felinar]  lumina care cade pe o suprafață (o masă, o treaptă, fața unui
      stâlp): doar în poligon, cea mai tare în cx,cy și tot mai slabă cu depărtarea (rx,ry: la cât ajunge pe lat și pe
      înalt). Două lumini pe același loc folosesc același poligon, altfel rămâne o margine între ele. Lumina unui geam
      e chihlimbarie, a unui „felinar” mai galbenă;
- fara=<poligon>[|<pană>]  ce stă în față și rămâne neluminat (iarba și gardul din prim-plan);
- din=<imagine>|<poligon>[|<pană>]  lumina luată dintr-o altă imagine a aceluiași loc, care stă exact peste cadru (o
      generare reușită doar pe alocuri): se ia numai unde imaginea aceea e luminată cald.

Scrie la sfârșit cifrele față de taverna luminată (masoara_baum.py). Privește rezultatul la 1:1: o margine de poligon
care se vede înseamnă că lumina se oprește acolo prea brusc (poligon mai mare sau rx,ry mai mici).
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

GRI = np.float32([0.299, 0.587, 0.114])
FEREASTRA = np.float32([1.0, 0.52, 0.10])           # the light of a window on what it falls on (the tavern's tables)
FELINAR = np.float32([1.0, 0.70, 0.32])             # the light of a lantern: yellower
W, H = 1920, 1080


def incarca(cale, marime=None):
    im = Image.open(cale).convert('RGB')
    if marime and im.size != marime:
        im = im.resize(marime, Image.LANCZOS)
    return np.asarray(im, np.float32) / 255


def neted(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


def poligon(text, w, h, pana):
    """'x,y x,y x,y' or 'x0,y0,x1,y1' (px at 1920x1080) as a soft mask."""
    bucati = text.split()
    if len(bucati) == 1:
        x0, y0, x1, y1 = (float(v) for v in bucati[0].split(','))
        pts = [[x0, y0], [x1, y0], [x1, y1], [x0, y1]]
    else:
        pts = [[float(v) for v in p.split(',')] for p in bucati]
    m = np.zeros((h * 2, w * 2), np.uint8)           # drawn twice as large: a smooth edge
    cv2.fillPoly(m, [np.array([[x / W * w * 2, y / H * h * 2] for x, y in pts]).round().astype(np.int32)], 255)
    m = cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255
    return cv2.GaussianBlur(m, (0, 0), pana * h / H) if pana > 0 else m


def citeste(cale):
    out = []
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if linie and not linie.startswith('#') and '=' in linie:
                fel, rest = linie.split('=', 1)
                out.append((fel.strip(), [c.strip() for c in rest.split('|')]))
    return out


def geamuri(aprins, zi, cutie, putere, k, model=None):
    """The panes of a window: the day picture's own glass and lattice, lit from inside (deep amber at the rim, yellow
    at the heart), whether it glowed by day or not."""
    h, w = zi.shape[:2]
    x0, y0, x1, y1 = (float(v) for v in cutie.split(','))
    a, b, c, d = int(round(x0 / W * w)), int(round(y0 / H * h)), int(round(x1 / W * w)), int(round(y1 / H * h))
    bz = zi[b:d, a:c]
    if model:                                                  # the glass of another window, a better one
        p0, q0, p1, q1 = (float(v) for v in model.split(','))
        bz = zi[int(round(q0 / H * h)):int(round(q1 / H * h)), int(round(p0 / W * w)):int(round(p1 / W * w))]
        bz = cv2.resize(bz, (c - a, d - b), interpolation=cv2.INTER_AREA)
    # what is glass and what is lattice, from the picture itself: glass is the warm, lighter part
    cald = np.clip(bz[..., 0] - bz[..., 2], 0, 1)
    jos, sus = np.percentile(cald, 25), max(np.percentile(cald, 92), 0.05)
    sticla = neted((cald - jos) / max(sus - jos, 1e-3) * 1.15)
    grau = cald / max(sus, 1e-3)                                   # the glass's own unevenness
    yy, xx = np.mgrid[b:d, a:c].astype(np.float32)
    inima = np.exp(-(((xx - (a + c) / 2) / (0.55 * (c - a))) ** 2 + ((yy - (b + 0.62 * (d - b))) / (0.55 * (d - b))) ** 2))
    t = np.clip((0.55 + 0.45 * grau) * (0.72 + 0.38 * inima), 0, 1.15) * putere
    lumina = np.stack([t * 0.98, t * (0.44 + 0.20 * inima * np.clip(grau, 0, 1)), t * (0.03 + 0.09 * inima)], -1)
    zabrea = np.float32([0.115, 0.050, 0.018]) * putere
    geam = sticla[..., None] * lumina + (1 - sticla[..., None]) * zabrea
    m = np.zeros((h, w), np.float32)
    m[b:d, a:c] = 1
    m = cv2.GaussianBlur(m, (0, 0), 0.6 * k)[b:d, a:c, None]
    aprins[b:d, a:c] = aprins[b:d, a:c] * (1 - m) + np.clip(geam, 0, 1) * m
    plin = np.zeros((h, w), np.float32)
    plin[b:d, a:c] = sticla * putere
    return plin


def main():
    ap = argparse.ArgumentParser(description='Varianta luminată a unei nopți: geamuri aprinse și lumina lor pe ce e în jur.')
    ap.add_argument('noapte')
    ap.add_argument('iesire')
    ap.add_argument('--zi', required=True)
    ap.add_argument('--textura')
    ap.add_argument('--lumini', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()

    noapte = incarca(a.noapte)
    h, w = noapte.shape[:2]
    k = h / H
    zi = incarca(a.zi, (w, h))
    textura = incarca(a.textura, (w, h)) if a.textura else zi
    linii = citeste(a.lumini)
    aprins = noapte.copy()

    # 1. light taken from another picture of the same place, where that picture is lit
    for fel, c in linii:
        if fel != 'din':
            continue
        sursa = incarca(c[0], (w, h))
        m = poligon(c[1], w, h, float(c[2]) if len(c) > 2 else 6)
        moale = cv2.GaussianBlur(sursa, (0, 0), 4 * k)
        cald = moale[..., 0] - moale[..., 2]
        u = (neted((cald - 0.012) / 0.055) * m)[..., None]
        aprins = aprins * (1 - u) + sursa * u

    # 2. light falling on surfaces
    adaos = np.zeros_like(noapte)
    voie = np.ones((h, w), np.float32)
    for fel, c in linii:
        if fel == 'fara':
            voie *= 1 - poligon(c[0], w, h, float(c[1]) if len(c) > 1 else 3)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    urme = []
    for fel, c in linii:
        if fel != 'cade':
            continue
        m = poligon(c[0], w, h, 1.0)
        cx, cy = (float(v) for v in c[1].split(','))
        rx, ry = (float(v) for v in c[2].split(','))
        putere = float(c[3])
        culoare = FELINAR if len(c) > 4 and c[4] == 'felinar' else FEREASTRA
        d2 = ((xx - cx * k) / (rx * k)) ** 2 + ((yy - cy * k) / (ry * k)) ** 2
        cadere = 1.0 / (1.0 + 1.6 * d2) * neted((3.2 - np.sqrt(d2)) / 2.0)
        adaos += (m * voie * cadere * putere)[..., None] * culoare
        urme.append(c[0])
    lum_t = np.maximum(textura @ GRI, 1e-3)[..., None]
    material = np.clip(textura / lum_t, 0, 2.2) * 0.35 + 0.65            # the light tints more than the wood does
    grau = np.clip(lum_t / 0.30, 0.10, 1.9)
    aprins = 1 - (1 - aprins) * (1 - np.clip(adaos * material * grau * 0.62, 0, 0.97))

    # 3. the panes, and a small halo of theirs
    plin = np.zeros((h, w), np.float32)
    for fel, c in linii:
        if fel == 'geam':
            plin = np.maximum(plin, geamuri(aprins, zi, c[0], float(c[1]) if len(c) > 1 else 1.0, k,
                                            c[2] if len(c) > 2 else None))
    halou = cv2.GaussianBlur(plin, (0, 0), 9 * k) * 0.10 + cv2.GaussianBlur(plin, (0, 0), 28 * k) * 0.09
    aprins = 1 - (1 - aprins) * (1 - np.clip(halou * (1 - plin), 0, 1)[..., None] * FEREASTRA)

    Image.fromarray((np.clip(aprins, 0, 1) * 255 + 0.5).astype(np.uint8)).save(a.iesire)
    if a.verifica:
        v = (np.clip(textura, 0, 1) * 255).astype(np.uint8).copy()
        for u in urme:
            mm = poligon(u, w, h, 0) > 0.5
            v[cv2.morphologyEx(mm.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0] = (0, 255, 0)
        Image.fromarray(v).save(a.verifica, quality=92)
    mb.arata(a.iesire, mb.masoara(a.iesire, 'noapte_luminata'), 'noapte_luminata')


if __name__ == '__main__':
    main()
