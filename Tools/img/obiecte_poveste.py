"""The pictures of the story things (the inventory's page turned by the cloth sign, Assets/Scripts/Sat/ObiectePoveste.cs),
cut from pictures the project already has; nothing is generated:

- Scrisoare.png: the boyar's letter, the sealed scroll painted on Act 1's cloth sign (Assets/Resources/Actul1/
  ui_inventar_semn.png), its red wax made green, as the letter's is;
- Steag.png: the garrison's banner, from the picture of the bridge set free (Surse/Revizie25dec/evenimente/
  pod_liber_16x9.png), without the mud it lies in.

    python Tools/img/obiecte_poveste.py [<folder>]          (from the project's root; default: Assets/Resources/Poveste)

Imported as Assets/Resources/Merinde/Paine.png (a single sprite). The sector's map has its icon already (HartaZonei.png).
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

OUT = 'Assets/Resources/Poveste'


def taie(rgb, masca, margine=3):
    """The picture where the mask is, its edge a little softened, cut to what is left of it."""
    a = cv2.GaussianBlur(masca.astype(np.float32), (0, 0), 0.7)
    # the colour at the edge comes from inside, so that no rim of what was behind it stays
    inauntru = cv2.erode(masca, np.ones((3, 3), np.uint8))
    plin = cv2.inpaint(rgb, ((inauntru == 0) & (cv2.dilate(masca, np.ones((5, 5), np.uint8)) > 0)).astype(np.uint8), 3, cv2.INPAINT_TELEA)
    y, x = np.where(a > 0.02)
    x0, x1, y0, y1 = max(0, x.min() - margine), x.max() + margine, max(0, y.min() - margine), y.max() + margine
    return Image.fromarray(np.dstack([plin, (np.clip(a, 0, 1) * 255).astype(np.uint8)])[y0:y1, x0:x1], 'RGBA')


def cea_mare(m):
    n, et, st, _ = cv2.connectedComponentsWithStats(m.astype(np.uint8), connectivity=4)
    return (et == 1 + st[1:, cv2.CC_STAT_AREA].argmax()).astype(np.uint8)


def scrisoarea():
    im = np.array(Image.open('Assets/Resources/Actul1/ui_inventar_semn.png').convert('RGB'))[30:175, 75:255]
    r, g, b = (im[..., i].astype(np.float32) for i in range(3))
    masca = cea_mare(cv2.morphologyEx(((r > b * 1.12) & (r > 62)).astype(np.uint8), cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8)))
    # the holes inside it (dark lines) belong to it
    c, _ = cv2.findContours(masca, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE)
    masca = cv2.drawContours(np.zeros_like(masca), c, -1, 1, -1)
    # the wax and its ribbon (at the right, below): from red to a deep green, as light as they were
    rosu = (r > g * 1.75) & (r > b * 1.5) & (r > 45)
    rosu[:68], rosu[:, :114], rosu[:, 172:] = False, False, False
    ceara = cv2.GaussianBlur(cv2.morphologyEx(rosu.astype(np.uint8), cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8)).astype(np.float32), (0, 0), 0.8)[..., None]
    verde = np.stack([g * 0.75 + r * 0.10, r * 0.60 + g * 0.25, b * 0.80 + r * 0.16], -1)
    im = np.clip(im * (1 - ceara) + verde * ceara, 0, 255).astype(np.uint8)
    return taie(im, masca)


def steagul():
    im = np.array(Image.open('Surse/Revizie25dec/evenimente/pod_liber_16x9.png').convert('RGB'))[826:962, 1136:1476]
    # the cloth with its holes and the staff, roughly by hand; GrabCut finds their edge
    m = np.full(im.shape[:2], cv2.GC_BGD, np.uint8)
    contur = np.array([[10, 88], [60, 62], [128, 30], [152, 14], [166, 12], [330, 46], [334, 66], [300, 66], [252, 92], [196, 116], [120, 134], [92, 122], [16, 122]])
    cv2.fillPoly(m, [contur], int(cv2.GC_PR_FGD))
    lab = cv2.cvtColor(im, cv2.COLOR_RGB2LAB).astype(np.float32)
    rosu = (lab[..., 1] > 146) & (m > 0)
    m[rosu] = cv2.GC_FGD
    m[(lab[..., 1] < 134) & (m == cv2.GC_PR_FGD) & (lab[..., 0] < 105)] = cv2.GC_PR_BGD
    cv2.grabCut(im[..., ::-1].copy(), m, None, np.zeros((1, 65)), np.zeros((1, 65)), 6, cv2.GC_INIT_WITH_MASK)
    masca = ((m == cv2.GC_FGD) | (m == cv2.GC_PR_FGD)).astype(np.uint8)
    # (the mud at the torn end of the cloth is as dark as its holes: there only what is red stays)
    masca[:, :118] &= (cv2.GaussianBlur(lab[..., 1], (0, 0), 1.0) > 141)[:, :118]
    return taie(im, cea_mare(cv2.morphologyEx(masca, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8))))


def main():
    out = sys.argv[1] if len(sys.argv) > 1 else OUT
    os.makedirs(out, exist_ok=True)
    for nume, face in (('Scrisoare', scrisoarea), ('Steag', steagul)):
        p = face()
        p.save(f'{out}/{nume}.png')
        print(f'{out}/{nume}.png', p.size)


if __name__ == '__main__':
    main()
