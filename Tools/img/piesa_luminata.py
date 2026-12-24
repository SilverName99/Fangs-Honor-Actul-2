"""Aprinde geamurile și felinarele unei piese de hartă, noaptea: varianta „deschis” (hanul între 18 și 23), ca
piesa_taverna_noapte_luminata.png a Actului 1. E noapte_luminata.py pentru piese cu fundal străveziu: în afara luminilor,
imaginea rămâne pixel cu pixel noaptea piesei, deci cele două stau exact una peste alta.

    python Tools/img/piesa_luminata.py piesa_noapte.png iesire.png --zi piesa.png --lumini piesa_han_lumini.txt

Fișierul de lumini, câte un rând (punctele, în pixelii piesei):
- geam=x0,y0,x1,y1[|<putere>[|<cutia altui geam>]]   un geam aprins, cu sticla și zăbrelele lui din piesa de zi (a treia
      parte ia sticla altui geam, dacă a lui e stinsă ziua);
- zi=<poligon>|<cx,cy>|<rx,ry>|<putere>   lumina pictată deja în piesa de zi (un felinar aprins și zidul din jurul lui):
      cea mai tare în cx,cy și tot mai slabă cu depărtarea; doar în poligon;
- cade=<poligon>|<cx,cy>|<rx,ry>|<putere>[|felinar]   lumina care cade pe o suprafață (o masă, o treaptă, pământul);
- fara=<poligon>[|<pană>]   ce stă în față și rămâne neluminat.

La sfârșit scrie cât din piesă e luminat cald, lângă aceeași cifră a tavernei luminate.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import noapte_luminata as nl  # noqa: E402

TAVERNA = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Surse', 'Baum', 'harta',
                       'piesa_taverna_noapte_luminata.png')


def cald(rgba):
    """The share of the piece that is warmly lit."""
    v = rgba[..., 3] > 0.9
    q = rgba[v]
    return float(((q[:, 0] > q[:, 2] * 1.6) & (q[:, 0] > 90 / 255)).mean() * 100)


def incarca(cale):
    return np.asarray(Image.open(cale).convert('RGBA'), np.float32) / 255


def main():
    ap = argparse.ArgumentParser(description='Varianta luminată a unei piese de noapte.')
    ap.add_argument('noapte')
    ap.add_argument('iesire')
    ap.add_argument('--zi', required=True)
    ap.add_argument('--lumini', required=True)
    a = ap.parse_args()
    no, zi = incarca(a.noapte), incarca(a.zi)
    h, w = no.shape[:2]
    if zi.shape[:2] != (h, w):
        zi = cv2.resize(zi, (w, h), interpolation=cv2.INTER_AREA)
    nl.W, nl.H = w, h                                          # its polygons are read in this piece's pixels
    alfa, noapte, zi = no[..., 3], no[..., :3], zi[..., :3]
    linii = nl.citeste(a.lumini)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    voie = np.ones((h, w), np.float32)
    for fel, c in linii:
        if fel == 'fara':
            voie *= 1 - nl.poligon(c[0], w, h, float(c[1]) if len(c) > 1 else 3)

    def cadere(c):
        cx, cy = (float(v) for v in c[1].split(','))
        rx, ry = (float(v) for v in c[2].split(','))
        d2 = ((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2
        return nl.poligon(c[0], w, h, 1.5) * voie * nl.neted((3.2 - np.sqrt(d2)) / 2.4) / (1 + 1.3 * d2)

    aprins = noapte.copy()
    # 1. what the day piece has painted lit: a lantern, and the wall it glows on
    for fel, c in linii:
        if fel == 'zi':
            u = np.clip(cadere(c) * float(c[3]), 0, 1)[..., None]
            aprins = np.maximum(aprins, aprins * (1 - u) + zi * u)
    # 2. light falling on surfaces: the grain of the night piece (it has no shadows of the sun), the tint of the day
    lum = noapte @ nl.GRI
    m = alfa > 0.9
    grau = np.clip(lum / max(1e-3, float(np.median(lum[m]))), 0.12, 2.0) * 0.85
    material = np.clip(zi / np.maximum(zi @ nl.GRI, 1e-3)[..., None], 0, 2.2) * 0.35 + 0.65
    adaos = np.zeros_like(noapte)
    for fel, c in linii:
        if fel == 'cade':
            culoare = nl.FELINAR if len(c) > 4 and c[4] == 'felinar' else nl.FEREASTRA
            adaos += (cadere(c) * float(c[3]))[..., None] * culoare
    aprins = 1 - (1 - aprins) * (1 - np.clip(adaos * material * grau[..., None] * 0.62, 0, 0.97))
    # 3. the panes, and a small halo of theirs
    plin = np.zeros((h, w), np.float32)
    for fel, c in linii:
        if fel == 'geam':
            v = aprins.copy()
            p = nl.geamuri(v, zi, c[0], float(c[1]) if len(c) > 1 else 1.0, 1.0, c[2] if len(c) > 2 else None)
            aprins = aprins * (1 - voie[..., None]) + v * voie[..., None]
            plin = np.maximum(plin, p * voie)
    halou = cv2.GaussianBlur(plin, (0, 0), 9) * 0.12 + cv2.GaussianBlur(plin, (0, 0), 28) * 0.10
    aprins = 1 - (1 - aprins) * (1 - np.clip(halou * (1 - plin), 0, 1)[..., None] * nl.FEREASTRA)
    aprins = np.where(np.abs(aprins - noapte).max(-1, keepdims=True) < 1.5 / 255, noapte, aprins)
    out = np.dstack([np.clip(aprins, 0, 1), alfa])
    Image.fromarray((out * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    lasate = float((np.abs(out[..., :3] - noapte).max(-1)[m] < 0.5 / 255).mean() * 100)
    print(f'{a.iesire}: luminat cald {cald(out):.2f}% (taverna luminată: {cald(incarca(TAVERNA)):.2f}%); '
          f'{lasate:.0f}% din piesă e neschimbat față de noapte')


if __name__ == '__main__':
    main()
