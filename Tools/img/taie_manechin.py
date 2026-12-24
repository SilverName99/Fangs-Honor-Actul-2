# -*- coding: utf-8 -*-
"""The straw dummy of Roderick's lesson, cut out of Act 1's training-place picture (it is in the Act 2 project already,
with the dummy painted in: Surse/Baum/antrenament/antrenament_zona_manechin.png). No new picture is made: a hand-drawn
outline, refined by GrabCut in a narrow band around it, on a transparent background. Four files come out:

    Manechin.png        the dummy standing: on the field (Assets/Art/Personaje/Manechin/)
    Manechin_Stat.png   the same, for the strike (Assets/Art/Lovituri/)
    Manechin_Lovit.png  struck: the same drawing leaning back 8 degrees about its foot (Assets/Art/Lovituri/)
    Manechin_Fata.png   its head, for the card under the mouse and the test panel (Assets/Art/Interfata/Fete/Manechin.png)

    python -I -X utf8 Tools/img/taie_manechin.py            from the project's root: writes them where the game reads them
    python -I -X utf8 Tools/img/taie_manechin.py <folder>   all four in one folder, to look at

Needs numpy, OpenCV and PIL (the Python the tools' README names).
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

SURSA = "Surse/Baum/antrenament/antrenament_zona_manechin.png"
UNDE = {
    "Manechin.png": "Assets/Art/Personaje/Manechin/Manechin.png",
    "Manechin_Stat.png": "Assets/Art/Lovituri/Manechin_Stat.png",
    "Manechin_Lovit.png": "Assets/Art/Lovituri/Manechin_Lovit.png",
    "Manechin_Fata.png": "Assets/Art/Interfata/Fete/Manechin.png",
}
APLECAT = 8      # degrees the struck dummy leans back
MARGINE = 4      # transparent pixels round the struck one
FATA = 190       # the head's square, in pixels


def taie(sursa):
    im = np.asarray(Image.open(sursa).convert("RGB"))
    bgr = cv2.cvtColor(im, cv2.COLOR_RGB2BGR)
    h, w = bgr.shape[:2]
    if (w, h) != (1920, 1080):
        raise SystemExit(f"the outline is drawn for the 1920 x 1080 picture; this one is {w} x {h}")

    # the outline, in the picture's pixels: head, neck, collar, the beam of the arms, the body of straw, the post, the
    # wedges at its foot
    u = np.zeros((h, w), np.uint8)
    cv2.ellipse(u, (682, 237), (62, 68), 0, 0, 360, 255, -1)
    cv2.rectangle(u, (638, 290), (726, 322), 255, -1)
    cv2.fillPoly(u, [np.array([(636, 312), (728, 312), (790, 356), (580, 356)], np.int32)], 255)
    cv2.rectangle(u, (474, 352), (890, 404), 255, -1)
    cv2.ellipse(u, (474, 378), (9, 26), 0, 0, 360, 255, -1)
    cv2.ellipse(u, (890, 378), (9, 26), 0, 0, 360, 255, -1)
    cv2.fillPoly(u, [np.array([(592, 350), (778, 350), (774, 470), (762, 520), (784, 614), (588, 614), (606, 520), (596, 470)], np.int32)], 255)
    cv2.rectangle(u, (654, 600), (720, 806), 255, -1)
    cv2.fillPoly(u, [np.array([(596, 814), (632, 736), (662, 736), (664, 792), (712, 792), (716, 736), (750, 736), (784, 808), (784, 822), (596, 822)], np.int32)], 255)

    k = lambda n: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * n + 1, 2 * n + 1))
    inside = cv2.erode(u, k(9))
    around = cv2.dilate(u, k(12))
    mask = np.full((h, w), cv2.GC_BGD, np.uint8)
    mask[around > 0] = cv2.GC_PR_BGD
    mask[u > 0] = cv2.GC_PR_FGD
    mask[inside > 0] = cv2.GC_FGD
    # beside the post, under the skirt of straw: the fence's shadow is as dark as the post, so it is told apart by hand
    mask[620:732, 722:800] = cv2.GC_BGD
    mask[620:732, 580:652] = cv2.GC_BGD
    bgd, fgd = np.zeros((1, 65), np.float64), np.zeros((1, 65), np.float64)
    cv2.setRNGSeed(1)   # the same cut each time
    cv2.grabCut(bgr, mask, None, bgd, fgd, 6, cv2.GC_INIT_WITH_MASK)
    m = ((mask == cv2.GC_FGD) | (mask == cv2.GC_PR_FGD)).astype(np.uint8)
    n, lab, st, _ = cv2.connectedComponentsWithStats(m, 8)
    if n > 1:
        m = (lab == 1 + int(np.argmax(st[1:, cv2.CC_STAT_AREA]))).astype(np.uint8)
    m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, k(2))
    a = cv2.GaussianBlur((m * 255).astype(np.uint8), (0, 0), 1.0)
    ys, xs = np.where(a > 8)
    box = (int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1)
    return Image.fromarray(np.dstack([im, a]), "RGBA").crop(box), box


def main():
    folder = sys.argv[1] if len(sys.argv) > 1 else None
    stat, box = taie(SURSA if os.path.isfile(SURSA) else os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", SURSA))
    w, h = stat.size
    # struck: leaning back (to the right: the blows come from the left) about the middle of its foot, with room under it
    # for the side of the foot that goes down, and a small margin all round (LovituraBuilder takes an edge that the
    # drawing touches for a cut one, and keeps it off the screen)
    larg = Image.new("RGBA", (w + 160, h + 120), (0, 0, 0, 0))
    larg.alpha_composite(stat, (60, 40))
    lovit = larg.rotate(-APLECAT, resample=Image.BICUBIC, center=(60 + w // 2, 40 + h - 20))
    x0, y0, x1, y1 = lovit.getchannel("A").point(lambda v: 255 if v > 8 else 0).getbbox()
    lovit = lovit.crop((x0 - MARGINE, y0 - MARGINE, x1 + MARGINE, y1 + MARGINE))
    fata = stat.crop((w // 2 - FATA // 2, 0, w // 2 + FATA // 2, FATA))
    for nume, imagine in (("Manechin.png", stat), ("Manechin_Stat.png", stat), ("Manechin_Lovit.png", lovit), ("Manechin_Fata.png", fata)):
        cale = os.path.join(folder, nume) if folder else UNDE[nume]
        os.makedirs(os.path.dirname(cale) or ".", exist_ok=True)
        imagine.save(cale)
        print(f"{cale}: {imagine.size[0]} x {imagine.size[1]}")
    print("cut from", box)


if __name__ == "__main__":
    main()
