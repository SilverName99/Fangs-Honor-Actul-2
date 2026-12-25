"""Iconițele noi ale interfeței Actului 2 (Claude, 18 decembrie 2026), tăiate din foile generate cu Seedream 5.5 după
iconițele luptei (bronz și aur în relief, fundal transparent): Surse/Interfata/Actul2/iconite_gen_<n>.png.

Fiecare foaie e o grilă; fiecare celulă are o iconiță, care se taie cu o margine mică și se micșorează la cel mult
256 px, în Assets/Art/Interfata/Iconite/<Nume>.png. Zimbracul din prima foaie avea coarne (animalul hotărât de autor
n-are), iar cel din a doua semăna cu un leu; e luat din a treia, făcută după desenul autorului, cu botul de bou.

Tot aici, plăcile noi (placa_gen_1.png, banda_gen_1.png): Assets/Art/Interfata/Panou/PlacaOra.png și Banda.png.

    python Tools/img/iconite_actul2.py            toate
    python Tools/img/iconite_actul2.py luna       doar semnul nopții senine: luna din Obosit.png, fără cele două litere Z
"""
import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Interfata', 'Actul2')
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Iconite')
MAX = 256
MARGINE = 6

FOI = [
    ('iconite_gen_1.png', 4, ['Rucsac', 'Meniu', 'EcranComplet', 'Inapoi',
                              'Ratii', 'Monede', 'Convoi', 'Cal',
                              None, 'Obosit', 'Foc', 'Lemne',
                              'Vanatoare', 'Pansament', 'Povesti', 'Harta']),
    ('iconite_gen_2.png', 2, [None, 'PeJos', 'Cort', 'Desagi']),
    ('iconite_gen_3.png', 1, ['Zimbrac']),
]


# The plates (asked by the author, 18 December 2026: the plate with four rivets in its corners was not liked): the navy
# cartouche with the gold diamonds for the hour and the date, and the long navy band with pointed ends for the place's
# name and "Înapoi". Cut to what shows, at most 1024 px wide.
PLACI = [('placa_gen_1.png', 'PlacaOra'), ('banda_gen_1.png', 'Banda')]
PANOU = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Panou')


def placi():
    for foaie, nume in PLACI:
        cale = os.path.join(SRC, foaie)
        if not os.path.exists(cale):
            continue
        img = Image.open(cale).convert('RGBA')
        a = np.asarray(img)[:, :, 3]
        ys, xs = np.nonzero(a > 12)
        c = img.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))
        if c.width > 1024:
            c = c.resize((1024, round(c.height * 1024 / c.width)), Image.LANCZOS)
        c.save(os.path.join(PANOU, nume + '.png'))
        print(f'{nume}: {c.width}x{c.height}')


def main():
    placi()
    for foaie, n, nume in FOI:
        cale = os.path.join(SRC, foaie)
        if not os.path.exists(cale):
            print('lipsește', foaie)
            continue
        img = Image.open(cale).convert('RGBA')
        cw, ch = img.width / n, img.height / n
        for k, nm in enumerate(nume):
            if nm is None:
                continue
            x, y = k % n, k // n
            c = img.crop((round(x * cw), round(y * ch), round((x + 1) * cw), round((y + 1) * ch)))
            a = np.asarray(c)[:, :, 3]
            ys, xs = np.nonzero(a > 12)
            c = c.crop((max(0, xs.min() - MARGINE), max(0, ys.min() - MARGINE), min(c.width, xs.max() + MARGINE + 1), min(c.height, ys.max() + MARGINE + 1)))
            if max(c.size) > MAX:
                k2 = MAX / max(c.size)
                c = c.resize((max(1, round(c.width * k2)), max(1, round(c.height * k2))), Image.LANCZOS)
            c.save(os.path.join(OUT, nm + '.png'))
            print(f'{nm}: {c.width}x{c.height}')


def luna():
    """The moon of „Obosit”, without its two Z: the largest piece of the icon, cut to what shows."""
    import cv2
    im = np.asarray(Image.open(os.path.join(OUT, 'Obosit.png')).convert('RGBA')).copy()
    _, semne, cifre, _ = cv2.connectedComponentsWithStats((im[..., 3] > 40).astype(np.uint8), connectivity=8)
    mare = 1 + int(np.argmax(cifre[1:, cv2.CC_STAT_AREA]))
    im[..., 3] *= cv2.dilate((semne == mare).astype(np.uint8), np.ones((5, 5), np.uint8))
    c = Image.fromarray(im)
    c = c.crop(c.getbbox())
    c.save(os.path.join(os.path.dirname(OUT), 'Vreme', 'SeninNoapte.png'))
    print(f'SeninNoapte: {c.width}x{c.height}')


if __name__ == '__main__':
    if 'luna' not in sys.argv[1:]:
        main()
    luna()
