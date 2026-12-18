"""Piesele cerute de autor după prima trecere prin interfața Actului 2 (18 decembrie 2026), din imaginile generate în
Surse/Interfata/Actul2/v2 (Seedream 5.5) și din A-pose-urile personajelor (Surse/Echipament):

- semnul de carte (în locul plăcuței cu patru nituri, care nu i-a plăcut autorului): Panou/SemnCarte.png, 9-slice;
  și din el, închis și jos cu același șnur (a doua trecere: „butoane, nu jumătăți de butoane”), Panou/SemnButon.png;
- chenarul fin al pătrățelelor din grilele abilităților: Panou/Celula.png, 9-slice;
- fundalul din spatele portretelor și al imaginilor abilităților: Carte/FundalPortret.png;
- rama vieții și armurii din jurul fețelor: Panou/InelViata.png, cu razele canalului în care curge viața (scrise
  în Surse/interfata.txt de mână, după ce le măsoară scriptul);
- iconițele echipamentului și ale rucsacului (două foi de 2×4, în stilul obiectelor din Actul 1, cerut de autor) și
  A-pose-urile (Vale și Elian din Actul 1, Finn cel nou al autorului; cerut de autor), în Assets/Resources/Echipament/.

    python Tools/img/interfata_v2.py
"""
import os

import cv2
import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Interfata', 'Actul2', 'v2')
PANOU = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Panou')
CARTE = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Carte')
ECHIP = os.path.join(ROOT, 'Assets', 'Resources', 'Echipament')

FOI = [('obiecte1_a.png', ['Scut', 'Vesta', 'Roba', 'Tunica', 'PantaloniPanza', 'PantaloniPeticiti', 'Mantie', 'Caciula']),
       ('obiecte2_a.png', ['PantaloniPiele', 'Gambeson', 'Coif', 'Pumnal', 'Ratii', 'Lemne', 'Plosca', 'Ceaun'])]
APOSE = [('vale_apose_act1.png', 'ApozaVale'), ('elian_apose_act1.png', 'ApozaElian'), ('finn_apose_actul2.png', 'ApozaFinn')]


def taie(im, margine=4):
    a = np.asarray(im)[:, :, 3]
    ys, xs = np.nonzero(a > 8)
    return im.crop((max(0, xs.min() - margine), max(0, ys.min() - margine), min(im.width, xs.max() + 1 + margine), min(im.height, ys.max() + 1 + margine)))


def mic(im, maxim):
    k = min(1.0, maxim / max(im.width, im.height))
    return im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS) if k < 1 else im


def main():
    for d in (PANOU, CARTE, ECHIP):
        os.makedirs(d, exist_ok=True)
    # the bookmark and the little square's frame
    semn = mic(taie(Image.open(os.path.join(SRC, 'semn_a.png')).convert('RGBA')), 1024)
    semn.save(os.path.join(PANOU, 'SemnCarte.png'))
    print('SemnCarte', semn.size)
    # the whole button: the bookmark's top half, and under it the same, turned over (without the diamond)
    a = np.asarray(semn.crop((2, 1, 846, 134))).copy()
    cx = a.shape[1] // 2
    sus = a[:68].copy()
    fara = sus.copy()
    fara[:, cx - 46:cx + 46] = sus[:, cx + 160 - 46:cx + 160 + 46]
    buton = Image.fromarray(np.concatenate([sus, fara[::-1]], axis=0))
    buton.save(os.path.join(PANOU, 'SemnButon.png'))
    print('SemnButon', buton.size)
    cel = mic(taie(Image.open(os.path.join(SRC, 'celula_a.png')).convert('RGBA'), 2), 256)
    cel.save(os.path.join(PANOU, 'Celula.png'))
    print('Celula', cel.size)
    # the backdrop
    f = Image.open(os.path.join(SRC, 'fundal_a.png')).convert('RGB').resize((768, 1024), Image.LANCZOS)
    f.save(os.path.join(CARTE, 'FundalPortret.png'))
    # the health ring: square, centred on the ring (the diamonds at the top and the bottom included). Measured on it,
    # in parts of the half size: the hole 0.672, the dark channel from 0.733 to 0.853 (Medalion, TemaInterfata)
    inel = Image.open(os.path.join(SRC, 'inel_b.png')).convert('RGBA')
    a = np.asarray(inel)[:, :, 3]
    ys, xs = np.nonzero(a > 40)
    cx, cy = (xs.min() + xs.max()) / 2, (ys.min() + ys.max()) / 2
    r = max(xs.max() - xs.min(), ys.max() - ys.min()) / 2 + 6
    inel = inel.crop((round(cx - r), round(cy - r), round(cx + r), round(cy + r))).resize((512, 512), Image.LANCZOS)
    inel.save(os.path.join(PANOU, 'InelViata.png'))
    k = (xs.max() - xs.min()) / 2 / r
    print(f'InelViata: hole {0.676 * k:.3f}, channel {0.737 * k:.3f}..{0.857 * k:.3f} of the half size')
    # the items: the 8 biggest blobs of each sheet, in reading order
    for nume_foaie, nume in FOI:
        foaie = Image.open(os.path.join(SRC, nume_foaie)).convert('RGBA')
        m = (np.asarray(foaie)[:, :, 3] > 20).astype(np.uint8)
        m = cv2.dilate(m, np.ones((15, 15), np.uint8))
        n, eti, st, centre = cv2.connectedComponentsWithStats(m)
        pete = sorted(range(1, n), key=lambda i: -st[i, cv2.CC_STAT_AREA])[:len(nume)]
        pete.sort(key=lambda i: (int(centre[i][1] // (foaie.height / 2)), centre[i][0]))
        for nm, i in zip(nume, pete):
            x, y, w, h = st[i, 0], st[i, 1], st[i, 2], st[i, 3]
            ic = mic(taie(foaie.crop((x, y, x + w, y + h))), 256)
            ic.save(os.path.join(ECHIP, nm + '.png'))
            print(nm, ic.size)
    # the A-poses: Vale and Elian from Act 1, Finn the author's new one (Act 2), as the author asked
    for src, nume in APOSE:
        im = mic(taie(Image.open(os.path.join(ROOT, 'Surse', 'Echipament', src)).convert('RGBA')), 1024)
        im.save(os.path.join(ECHIP, nume + '.png'))
        print(nume, im.size)


if __name__ == '__main__':
    main()
