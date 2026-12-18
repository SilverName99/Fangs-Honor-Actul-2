"""Harta Aldenorului din bucăți (cerut de autor: fiecare sector generat separat, apoi lipite împreună): harta de bază
mărită de două ori, peste ea fiecare bucată repictată de model, pusă exact peste locul ei (aliniaza.py) și cu marginile
pierdute treptat; la sfârșit, capitala (de sine stătătoare) și numele de pe hartă, înapoi din harta de bază, ca să nu
le atingă bucățile.

    python Tools/img/aldenor_mozaic.py <baza.png> <iesire.png> <bucati.txt>

bucati.txt: un rând pe bucată, în ordinea în care se lipesc: <imaginea repictată> <x0,y0,x1,y1 pe baza mare, pixeli>
și, opțional, rânduri „pastreaza <x0,y0,x1,y1> elipsa|dreptunghi” (pe baza mare) pentru ce se pune înapoi din bază.
"""
import os
import subprocess
import sys
import tempfile

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

K = 2   # how much bigger the mosaic is than the base


def margini(w, h, m):
    masca = Image.new('L', (w, h), 0)
    masca.paste(255, (m, m, w - m, h - m))
    return masca.filter(ImageFilter.GaussianBlur(m / 2.5))


def main():
    baza = Image.open(sys.argv[1]).convert('RGB')
    mare = baza.resize((baza.width * K, baza.height * K), Image.LANCZOS)
    aici = os.path.dirname(os.path.abspath(__file__))
    pastreaza = []
    for linie in open(sys.argv[3], encoding='utf-8'):
        f = linie.split()
        if not f or f[0].startswith('#'):
            continue
        if f[0] == 'pastreaza':
            pastreaza.append(([int(v) for v in f[1].split(',')], f[2]))
            continue
        x0, y0, x1, y1 = [int(v) for v in f[1].split(',')]
        with tempfile.TemporaryDirectory() as d:
            veche, pusa = os.path.join(d, 'veche.png'), os.path.join(d, 'pusa.png')
            baza.crop((x0, y0, x1, y1)).save(veche)
            subprocess.run([sys.executable, '-I', '-X', 'utf8', os.path.join(aici, 'aliniaza.py'), veche, f[0], pusa], check=True)
            bucata = Image.open(pusa).convert('RGB')
        X0, Y0, X1, Y1 = x0 * K, y0 * K, x1 * K, y1 * K
        w, h = X1 - X0, Y1 - Y0
        bucata = bucata.resize((w, h), Image.LANCZOS)
        m = int(min(w, h) * 0.07)
        masca = np.asarray(margini(w, h, m), np.float32)
        # at the picture's own edges the piece stays whole
        if x0 <= 0: masca[:, :m] = masca[:, m:m + 1]
        if y0 <= 0: masca[:m, :] = masca[m:m + 1, :]
        if x1 >= baza.width: masca[:, w - m:] = masca[:, w - m - 1:w - m]
        if y1 >= baza.height: masca[h - m:, :] = masca[h - m - 1:h - m, :]
        masca = Image.fromarray(masca.astype(np.uint8))
        mare.paste(Image.composite(bucata, mare.crop((X0, Y0, X1, Y1)), masca), (X0, Y0))
        print('pusa', f[0])
    # what stays as on the base (the capital, the names), back from the base, with soft edges
    if pastreaza:
        baza_mare = baza.resize(mare.size, Image.LANCZOS)
        masca = Image.new('L', mare.size, 0)
        d = ImageDraw.Draw(masca)
        for (x0, y0, x1, y1), forma in pastreaza:
            box = [x0 * K, y0 * K, x1 * K, y1 * K]
            (d.ellipse if forma == 'elipsa' else d.rectangle)(box, fill=255)
        masca = masca.filter(ImageFilter.GaussianBlur(14 * K))
        mare = Image.composite(baza_mare, mare, masca)
    mare.save(sys.argv[2])
    print('ok', mare.size)


if __name__ == '__main__':
    main()
