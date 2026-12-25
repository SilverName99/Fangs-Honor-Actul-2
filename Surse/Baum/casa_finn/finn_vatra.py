"""Finn by the hearth in the leathers of Act 2 (finn_casa_finn_interior.png), from the model's second answer on flat grey
(generate/finn_vatra_nano_2.png; how it was asked for: README.md, beside this file). No credits: only what is done by hand.

    python Surse/Baum/casa_finn/finn_vatra.py [out.png]          (from the project's root)

1. The leather under the knives at his hip came out twice as long as on his A-pose: its end is moved up.
2. He is taken off the grey and brought to the size and the place of the picture he takes over (hot_casa_finn_interior.png,
   751x624: the same canvas, so nothing in Surse/Baum/casa_finn_interior.txt has to move).
3. The fire's light on the edges turned to it, as strong as on that picture (the model painted it weaker, under a dark line).
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(AICI, "..", "..", "..", "Tools", "img"))
from de_pe_gri import de_pe_gri, imagine, micsoreaza

INTRA = os.path.join(AICI, "generate", "finn_vatra_nano_2.png")
W, H = 751, 624                 # the picture in the game
K, OX, OY = 2.5, 64, 40         # the sheet given to the model: that picture on 880x704 of grey, its corner at (64, 40), 2.5 times
# where every gap is air, however small: the hair, under the arm, by the knives, by the boots
PAR = [(740, 100, 1170, 290), (740, 290, 880, 430), (1716, 804, 1758, 842), (900, 690, 1180, 900), (1686, 1420, 1714, 1545),
       (1205, 1195, 1262, 1262)]


def masca(forma, puncte, f):
    m = Image.new("L", (forma[1], forma[0]), 0)
    ImageDraw.Draw(m).polygon(puncte, fill=255)
    return cv2.GaussianBlur(np.asarray(m).astype(np.float32) / 255, (0, 0), f)


def teaca(im):
    """The sheath, its lower end moved up by 100 pixels along itself."""
    f = im.shape[:2]
    A = np.float32([[1, 0, -27], [0, 1, -100]])
    capat = [(1838, 1130), (1850, 1168), (1858, 1190), (1868, 1210), (1882, 1230), (1896, 1246), (1908, 1253), (1922, 1252),
             (1930, 1243), (1928, 1228), (1916, 1184), (1912, 1168), (1902, 1130)]
    toata = [(1822, 1072), (1836, 1120), (1850, 1168), (1858, 1190), (1868, 1212), (1882, 1232), (1896, 1248), (1908, 1255),
             (1924, 1254), (1932, 1244), (1930, 1228), (1916, 1180), (1890, 1072)]
    de_sus = [(1800, 1020), (1824, 1072), (1834, 1112), (1899, 1112), (1893, 1072), (1882, 1020)]
    # what stands behind it: the tunic up to its own edge, carried up along that edge; grey beyond
    y, x = np.mgrid[:f[0], :f[1]].astype(np.float32)
    haina = np.clip((1861 + 0.235 * (y - 1195) + 5 - x) / 2, 0, 1)[..., None]
    spate = cv2.remap(im, x + 0.235 * 92, y + 92, cv2.INTER_LINEAR) * haina + 128 * (1 - haina)
    m = masca(f, toata, 1.2)[..., None]
    r = im * (1 - m) + spate * m
    # the sheath as it was down to y = 1080, then its end: one passes into the other over 14 pixels
    t = np.clip((y - 1073) / 14, 0, 1)
    a = (masca(f, de_sus, 0.8) * (1 - t) + cv2.warpAffine(masca(f, capat, 0.9), A, f[::-1]) * t)[..., None]
    t = t[..., None]
    return r * (1 - a) + (im * (1 - t) + cv2.warpAffine(im, A, f[::-1]) * t) * a


def lumina(c, a, tare=0.25, cald=0.27, lat=4.0):
    """The fire's light along the edges that look at it; c, a: his colour and how much of him is there."""
    n = 3                                               # (worked three times larger, so that it is soft)
    al = cv2.resize(a, None, fx=n, fy=n, interpolation=cv2.INTER_LINEAR)
    b = cv2.GaussianBlur(al, (0, 0), 3.0 * n)
    gx, gy = cv2.Sobel(b, cv2.CV_32F, 1, 0, ksize=3), cv2.Sobel(b, cv2.CV_32F, 0, 1, ksize=3)
    y, x = np.mgrid[:H * n, :W * n].astype(np.float32) / n
    fx, fy = -120.0 - x, 430.0 - y                      # the fire: left of the picture, at the height of his knees
    spre = np.clip(-(gx * fx + gy * fy) / np.maximum(np.hypot(gx, gy) * np.hypot(fx, fy), 1e-6), 0, 1)
    d = cv2.distanceTransform((al > 0.5).astype(np.uint8), cv2.DIST_L2, 5) / n
    m = np.clip((spre - 0.25) / 0.6, 0, 1) * np.exp(-(np.maximum(d - 0.5, 0) / lat) ** 1.3)
    z = cv2.resize(np.random.default_rng(3).random((H // 9, W // 9)).astype(np.float32), (W * n, H * n),
                   interpolation=cv2.INTER_CUBIC)       # (not a ruled line: stronger and weaker along the edge)
    m = cv2.resize(cv2.GaussianBlur(m * (0.65 + 0.6 * z), (0, 0), 0.5 * n), (W, H), interpolation=cv2.INTER_AREA)
    # not on the hand with the stick and on the face, which have it already; less on the hair
    unde = np.ones((H, W), np.float32)
    unde[330:, :200] = unde[88:170, 262:350] = 0
    unde[:125, :262] = 0.45
    m *= cv2.GaussianBlur(unde, (0, 0), 6)
    luma = (c @ np.array([0.299, 0.587, 0.114])).astype(np.float32)
    # the leather's own grain stays in it
    grau = np.clip(cv2.GaussianBlur(luma, (0, 0), 0.8) / np.maximum(cv2.GaussianBlur(luma, (0, 0), 9), 12), 0.45, 1.7)
    return np.clip(c * (1 + tare * m[..., None]) + cald * (m * grau)[..., None] * np.array([224, 112, 48]), 0, 255)


if __name__ == "__main__":
    C, a = de_pe_gri(teaca(np.asarray(Image.open(INTRA).convert("RGB")).astype(np.float32)), arie=40, par=PAR)
    x0, y0 = round(OX * K), round(OY * K)
    C, a = (v[y0:y0 + round(H * K), x0:x0 + round(W * K)] for v in (C, a))
    c, a = micsoreaza(C, a, W, H)
    iese = sys.argv[1] if len(sys.argv) > 1 else os.path.join(AICI, "finn_casa_finn_interior.png")
    imagine(lumina(c, a), a).save(iese)
    print(iese, (W, H))
