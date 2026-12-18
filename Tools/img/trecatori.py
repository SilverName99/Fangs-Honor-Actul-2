"""Sătenii care se plimbă prin Baum (TrecatoriSat): tăiați din foile generate și pregătiți pentru mers (Claude,
18 decembrie 2026).

Foile (Surse/Baum/harta/trecatori_gen_1.png, _2.png; Seedream 5.5, cu fundal transparent, după foaia veche de săteni
ca stil) au câte 8 săteni văzuți din profil, spre dreapta, la jumătatea pasului, cu picioarele depărtate. Unealta:

1. taie fiecare sătean (cu ce ține în mână: petele apropiate se unesc), cu o margine mică, micșorat la cel mult
   320 px înălțime: Assets/Art/Baum/Efecte/trecator_<n>.png;
2. găsește mersul lui: tălpile (cele două pete cele mai mari din rândurile de jos), mijlocul dintre ele (unde se
   despart picioarele), cât trebuie să vină fiecare talpă spre mijloc ca să se apropie pasul, șoldul (puțin sub
   jumătatea înălțimii) și banda din jurul picioarelor în care se mișcă (ce ține în mâini mai departe, o suliță sau
   două găleți, rămâne pe loc). Le scrie în Assets/Art/Baum/Efecte/trecatori.txt, citit de Tools/unity/SatBuilder.cs, pentru
   shaderul FangsHonor/Mers;
3. cu --proba <gif>, face un GIF cu toți mergând pe loc, cum îi mișcă shaderul (pentru verificat).

    python Tools/img/trecatori.py [--proba _teste/baum/trecatori_mers.gif]
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Baum', 'harta')
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Baum', 'Efecte')
FOI = ['trecatori_gen_1.png', 'trecatori_gen_2.png']
INALTIME = 320          # cel mult, în pixeli (în zone, aproape, sunt mari)
MARGINE = 6
SOLD = 0.46             # șoldul, din înălțime, de jos
INCHIDE = 0.8           # cât din jumătatea pasului se închide (1 = tălpile ajung una lângă alta)


def taie(img):
    a = np.asarray(img)[:, :, 3]
    ys, xs = np.nonzero(a > 8)
    box = (max(0, xs.min() - MARGINE), max(0, ys.min() - MARGINE), min(img.width, xs.max() + MARGINE + 1), min(img.height, ys.max() + MARGINE + 1))
    c = img.crop(box)
    if c.height > INALTIME:
        c = c.resize((round(c.width * INALTIME / c.height), INALTIME), Image.LANCZOS)
    return c


def mers(img):
    """Mijlocul dintre picioare, cât vine fiecare talpă spre el și șoldul, în părți din lățime și înălțime."""
    a = np.asarray(img)[:, :, 3] > 40
    rows = np.nonzero(a.any(axis=1))[0]
    sus, jos = rows.min(), rows.max()
    h = jos - sus + 1
    banda = a[jos - int(h * 0.1):jos + 1]                         # rândurile tălpilor
    n, eti, st, centre = cv2.connectedComponentsWithStats(banda.astype(np.uint8))
    pete = sorted(range(1, n), key=lambda i: -st[i, cv2.CC_STAT_AREA])[:2]
    W = img.width
    if len(pete) == 2 and st[pete[1], cv2.CC_STAT_AREA] > st[pete[0], cv2.CC_STAT_AREA] * 0.2:
        xs = sorted(centre[i][0] for i in pete)
        mijloc, departe = (xs[0] + xs[1]) / 2, (xs[1] - xs[0]) / 2
    else:
        # fusta ascunde picioarele: marginile tivului
        cols = np.nonzero(banda.any(axis=0))[0]
        mijloc, departe = (cols.min() + cols.max()) / 2, (cols.max() - cols.min()) * 0.3
    sold = (img.height - 1 - jos + h * SOLD) / img.height        # de jos, cu margine
    banda = (departe + h * 0.15) / W                                # până dincolo de vârful și călcâiul tălpii
    return mijloc / W, departe * INCHIDE / W, sold, banda


def proba(oameni, cale):
    """Toți pe loc, cu mersul shaderului: deschis → închis → deschis la fiecare pas, corpul puțin mai sus la mijloc."""
    H = 150
    mici = []
    for im, m in oameni:
        k = H / im.height
        mici.append((im.resize((max(1, round(im.width * k)), H), Image.LANCZOS), m))
    W = sum(i.width for i, _ in mici) + 10 * len(mici)
    cadre = []
    for f in range(16):
        inchis = 0.5 - 0.5 * np.cos(2 * np.pi * f / 16)
        c = Image.new('RGB', (W, H + 20), (96, 92, 84))
        x = 5
        for im, (mij, pas, sold, banda) in mici:
            arr = np.asarray(im).astype(np.float32)
            hh, ww = arr.shape[:2]
            ys, xs = np.mgrid[0:hh, 0:ww].astype(np.float32)
            v = 1 - (ys + 0.5) / hh
            u = (xs + 0.5) / ww
            jos = np.clip((sold - v) / sold, 0, 1)
            jos = jos * jos * (3 - 2 * jos)
            d = np.abs(u - mij)
            t = np.clip((d - (banda - 0.08)) / 0.08, 0, 1)
            cat = inchis * pas * jos * (1 - t * t * (3 - 2 * t))
            u2 = u + np.where(u >= mij, cat, -cat)
            mapx = (u2 * ww - 0.5).astype(np.float32)
            out = cv2.remap(arr, mapx, ys, cv2.INTER_LINEAR, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
            sus = round(inchis * hh * 0.012)
            o = Image.fromarray(out.clip(0, 255).astype(np.uint8), 'RGBA')
            c.paste(o, (x, 10 - sus), o)
            x += ww + 10
        cadre.append(c)
    cadre[0].save(cale, save_all=True, append_images=cadre[1:], duration=45, loop=0)


def main():
    os.makedirs(OUT, exist_ok=True)
    oameni = []
    k = 0
    for foaie in FOI:
        img = Image.open(os.path.join(SRC, foaie)).convert('RGBA')
        a = (np.asarray(img)[:, :, 3] > 8).astype(np.uint8)
        leg = cv2.dilate(a, np.ones((31, 31), np.uint8))
        n, eti, st, centre = cv2.connectedComponentsWithStats(leg)
        grupuri = [i for i in range(1, n) if st[i, cv2.CC_STAT_AREA] > 5000]
        grupuri.sort(key=lambda i: (centre[i][1] > img.height * 0.5, centre[i][0]))   # rând cu rând
        for i in grupuri:
            masca = (eti == i) & (a > 0)
            arr = np.asarray(img).copy()
            arr[~masca] = 0
            om = taie(Image.fromarray(arr, 'RGBA'))
            k += 1
            om.save(os.path.join(OUT, f'trecator_{k}.png'))
            oameni.append((om, mers(om)))
    with open(os.path.join(OUT, 'trecatori.txt'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('# Scris de Tools/img/trecatori.py: pentru fiecare sătean, mijlocul dintre picioare, cât vine fiecare talpă spre\n'
                '# el (în părți din lățime), șoldul (din înălțime, de jos) și banda din jurul picioarelor (din lățime)\n')
        for i, (om, (mij, pas, sold, banda)) in enumerate(oameni, 1):
            f.write(f'trecator_{i}|{mij:.4f}|{pas:.4f}|{sold:.4f}|{banda:.4f}\n')
            print(f'trecator_{i}: {om.width}x{om.height}, mijloc {mij:.3f}, pas {pas:.3f}, șold {sold:.3f}')
    if '--proba' in sys.argv:
        proba(oameni, sys.argv[sys.argv.index('--proba') + 1])


if __name__ == '__main__':
    main()
