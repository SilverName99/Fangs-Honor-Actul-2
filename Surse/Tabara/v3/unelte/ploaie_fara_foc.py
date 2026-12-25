# The camp's ground in the rain with no fire (no wood left): the forest and the open field (25 December 2026).
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/ploaie_fara_foc.py [masoara]
#
# Writes Surse/Tabara/v3/fundal/{padure,camp}_stinsa_ploaie.png from the untouched originals in Surse/Tabara/v3/generate/
# (fundal_*_stinsa_ploaie_nano_*.png). The recipe, with the prompts: Surse/Tabara/v3/fundal/RETETA.md. After it,
# Tools/img/tabara_piese.py brings them into the game and makes the rainy dawns out of them.
#
# In the game such a picture lies exactly over two others: over the rainy one with the fire burning, into which it melts when
# somebody is sent for wood (so the same water, the same small roof, the same clouds in the same places), and over the places
# of the bedrolls. Its night is the one of the picture with the fire out. "masoara" says how far it stands from both.
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fundaluri_tabara as ft

W, H, LUM = ft.W, ft.H, ft.LUM
YY, XX = np.mgrid[0:H, 0:W].astype(np.float32)


def moale(a, s):
    return cv2.GaussianBlur(a, (0, 0), s)


def lum(a):
    return (a @ LUM)[..., None]


def neted(x):
    x = np.clip(x, 0, 1)
    return x * x * (3 - 2 * x)


def noaptea(a, s, cald, culoare, lumina, uda=1.0):
    """The light of the picture with the fire out (s) on the new one (a): what stayed warm turns cold (cald), then the colour
    (culoare) and the brightness (lumina) of s come over it in wide patches, so that its own water and detail stay. uda: how
    much darker the soaked ground is than the dry one."""
    a = ft.fara_cald(a, cald)
    e = 3.0
    r = np.exp(moale(np.log(s + e), 70) - moale(np.log(a + e), 70))
    l = np.exp(moale(np.log(s @ LUM + e), 70) - moale(np.log(a @ LUM + e), 70))[..., None]
    return a * (r / l) ** culoare * l ** lumina * uda


def cer(a, jos, de, pana):
    """Where the sky and the mist are, down to the row jos: what is brighter than the land (from de to pana) and blue, so that no
    edge is cut round the leaves and the trunks."""
    return neted((lum(a) - de) / (pana - de)) * neted((a[..., 2:] - a[..., :1] - 3) / 10) * neted((jos - YY) / 70)[..., None]


def cerul(a, k, cat, ton, tarie):
    """The clouds over a camp with no fire, there (k): darker, and of a colder grey."""
    c = a * (1 - k * (1 - cat))
    return c * (1 - tarie * k) + lum(c) * np.float32(ton) * tarie * k


def ardezie(a, cat, ton=(0.89, 1.0, 1.19)):
    """Under a covered sky the colours of the ground go out: a part of the way towards a cold slate. It also brings the ground
    nearer to the people, whom the game tints cold when there is no fire (TaberaNoptii.Foc.cs: ton)."""
    return a * (1 - cat) + lum(a) * np.float32(ton) * cat


def apa(a, de, cat, ton=(0.80, 1.02, 1.30)):
    """No water is brighter than the sky it gives back, but for its glints: what is over de on the ground is pressed down, and
    takes the clouds' colour. (In front of the forest's pit there was still the fire's own reflection, only turned white.)"""
    l = lum(a)
    k = neted((l - de) / 70) * neted((YY - 320) / 60)[..., None]
    b = a * np.where(l > de, (de + (l - de) * cat) / np.maximum(l, 1), 1)
    b = b * (1 - 0.6 * k) + lum(b) * np.float32(ton) * 0.6 * k
    jos = neted((YY - 300) / 60)[..., None]
    return a * (1 - jos) + b * jos


def poligon(p, s):
    m = np.zeros((H, W), np.uint8)
    cv2.fillPoly(m, [np.int32(p)], 255)
    return moale(m.astype(np.float32) / 255, s)


def generat(nume, w, h, randuri=None):
    """An original made smaller by area, all of it or only its first rows."""
    a = np.asarray(Image.open(f"{ft.GEN}/{nume}.png").convert("RGB")).astype(np.float32)
    return cv2.resize(a[:randuri], (w, h), interpolation=cv2.INTER_AREA)


def peste(b, a, m, x=0, y=0):
    """a over b by the mask m (of the whole picture), its corner at (x, y)."""
    h, w = a.shape[:2]
    m = m[y:y + h, x:x + w, None]
    b = b.copy()
    b[y:y + h, x:x + w] = b[y:y + h, x:x + w] * (1 - m) + a * m
    return b


# ------------------------------------------------------------------ the forest: four passes, each only where it is good
# the bare earth of the clearing, and the road
PAMANT = [(395, 618), (450, 575), (520, 520), (600, 478), (700, 462), (830, 452), (950, 440), (1120, 446), (1190, 470), (1300, 492),
          (1420, 508), (1540, 528), (1590, 584), (1530, 640), (1450, 694), (1350, 718), (1210, 738), (1110, 772), (1070, 806), (960, 806),
          (850, 784), (760, 744), (650, 706), (560, 664), (470, 636)]
DRUM = [(0, 585), (0, 470), (120, 430), (250, 385), (310, 352), (230, 336), (300, 332), (385, 360), (382, 382), (300, 430), (200, 505),
        (60, 590)]
# the third pass was painted on the clearing alone (1160 x 652 at this corner, on 1529 of its 1530 rows), the fourth on the pit
LUMINIS, VATRA = (430, 398), (782, 405)


# the pools at the sides of the clearing (x0, y0, x1, y1): the second pass painted them of one flat colour
BALTI = [(552, 566, 750, 612), (552, 608, 722, 648), (1366, 528, 1512, 558), (1340, 608, 1540, 644)]


def oglinzi(b):
    """The four flat pools become water: they give back, broken by the ripples, the dark trunks standing right behind them and the
    clouds between those, as the pool before us does; they are darker towards us, their far edge has a thin wet rim, and the mud
    about them is darker."""
    l = lum(b)[..., 0]
    p = l[150:300].mean(0)                                              # what stands behind, column by column
    p = np.convolve(np.pad(p, 5, "edge"), np.ones(11) / 11, "valid")
    p = neted((p / moale(p[None], 70)[0] - 0.80) / 0.42)
    val = XX + 1.7 * np.sin(YY * 1.9) + 1.1 * np.sin(YY * 0.83 + XX * 0.05)
    p = np.interp(val.ravel(), np.arange(W), p).reshape(H, W).astype(np.float32)
    apa_ = neted((b[..., 2] - b[..., 0] - 9) / 7) * neted((l - 47) / 8)
    for x0, y0, x1, y1 in BALTI:
        m = np.zeros((H, W), np.float32)
        m[y0:y1, x0:x1] = apa_[y0:y1, x0:x1]
        n, semn, info, _ = cv2.connectedComponentsWithStats((m > 0.5).astype(np.uint8), connectivity=8)
        plin = np.isin(semn, [i for i in range(1, n) if info[i, cv2.CC_STAT_AREA] > 90]).astype(np.float32)   # (not a wet leaf)
        m *= np.clip(moale(cv2.dilate(plin, np.ones((3, 3))), 0.8), 0, 1)
        malul = np.clip(moale(cv2.dilate(plin, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (13, 7))), 1.6) - moale(plin, 0.6), 0, 1)
        b = b * (1 - 0.26 * malul[..., None])
        t = np.clip((YY - y0) / (y1 - y0), 0, 1)
        k = (0.52 + 0.56 * p) * (1.06 - 0.26 * t)
        b = b * (1 - m[..., None] * (1 - k[..., None]))
        sus = np.clip(plin - np.roll(plin, 1, 0), 0, 1)                 # the far edge
        sus = moale(sus, 0.55) * neted((np.sin(XX * 0.23 + y0) + 0.55) / 0.6)
        b = b + sus[..., None] * np.float32([26, 32, 41])
    return b


def baza_padurii():
    """The first pass in the night of the picture with the fire out: what the passes after it were painted on."""
    s = ft.citeste(ft.OUT + "/padure_stinsa.png")
    return noaptea(ft.aliniata(ft.OUT + "/padure_stinsa.png", "fundal_padure_stinsa_ploaie_nano_1"), s, 0.62, 0.9, 0.7)


def padurea():
    b = baza_padurii()
    d = generat("fundal_padure_stinsa_ploaie_nano_2", W, H)
    b = peste(b, ft.fara_cald(d, 0.6), poligon(DRUM, 4))                                             # the water in the ruts
    m = poligon(PAMANT, 3) * ((XX >= 440) & (XX <= 1580))
    b = peste(b, generat("fundal_padure_stinsa_ploaie_nano_3", 1160, 652, 1529), m, *LUMINIS)         # the soaked earth
    # the drowned pit, with the water round its stones, the tripod's feet and the smoke up to the pot
    r = np.hypot((XX - 1022) / 212, (YY - 575) / 100)
    m = neted((1.0 - r) / 0.30)
    r = np.hypot((XX - 1020) / 118, (YY - 520) / 105)
    m = np.maximum(m, neted((1.0 - r) / 0.25)) * neted((YY - 418) / 22) * neted((672 - YY) / 14)
    b = peste(b, generat("fundal_padure_stinsa_ploaie_nano_4", 480, 270), m, *VATRA)
    b = ft.fara_cald(b, 0.30)                                          # (what was still rust in the leaves)
    b = cerul(b, cer(b, 420, 30, 58), 0.80, (0.74, 1.03, 1.44), 0.6)
    return oglinzi(apa(ardezie(b, 0.27), 60, 0.36))


# ------------------------------------------------------------------ the open field: two passes
def baza_campiei():
    """The first pass in the night of the picture with the fire out, under the clouds of the rainy one: what the second pass was
    painted on."""
    s = ft.citeste(ft.OUT + "/camp_stinsa.png")
    g = ft.aliniata(ft.OUT + "/camp_stinsa.png", "fundal_camp_stinsa_ploaie_nano_1")
    jos = apa(ardezie(noaptea(g, s, 0.62, 0.85, 0.60, 0.97), 0.33), 74, 0.5)
    k = cer(g, 330, 34, 68)
    return jos * (1 - k) + cerul(g, k, 0.735, (0.735, 1.03, 1.42), 0.7) * k


def campia():
    b = baza_campiei()
    # the grass beaten down and the pools as water (1280 x 720 at this corner)
    x, y = 300, 360
    m = neted((XX - x - 4) / 60) * neted((x + 1276 - XX) / 60) * neted((YY - y - 4) / 45)
    return peste(b, generat("fundal_camp_stinsa_ploaie_nano_2", 1280, 720), m, x, y)


# ------------------------------------------------------------------ how far they stand from the pictures they lie over
UNDE = {"padure": {"the tripod": (890, 290, 1160, 610), "the pit": (905, 530, 1140, 625), "the pot": (975, 440, 1065, 520),
                   "the mats at the left": (330, 440, 850, 620), "the mats at the right": (1120, 470, 1830, 600),
                   "the two mats in front": (430, 620, 1610, 724), "the big tree": (370, 120, 520, 500), "the rocks": (1200, 290, 1620, 450)},
        "camp": {"the tripod": (820, 270, 1110, 620), "the pit": (820, 540, 1100, 630), "the pot": (915, 430, 1005, 525),
                 "the mats at the left": (280, 455, 800, 620), "the mats at the right": (1090, 480, 1800, 605),
                 "the two mats in front": (400, 630, 1560, 724), "the tree": (100, 100, 320, 420), "the wall": (360, 280, 1340, 420),
                 "the road": (1270, 300, 1900, 640)}}


def masoara():
    def detaliu(nume):
        a = np.log(ft.citeste(f"{ft.OUT}/{nume}.png") @ LUM + 6)
        return moale(a - moale(a, 6), 1)

    def mutat(a, b, x0, y0, x1, y1):
        p, q = a[y0:y1, x0:x1], b[y0:y1, x0:x1]
        w = cv2.createHanningWindow((x1 - x0, y1 - y0), cv2.CV_32F)
        (dx, dy), _ = cv2.phaseCorrelate(p, q, w)
        (ex, ey), _ = cv2.phaseCorrelate(p, p, w)                       # (its own error, on odd sizes)
        return float(np.hypot(dx - ex, dy - ey))

    for teren, locuri in UNDE.items():
        nou = detaliu(teren + "_stinsa_ploaie")
        for fata in ("_stinsa", "_ploaie"):
            a = detaliu(teren + fata)
            print(f"{teren}_stinsa_ploaie over {teren}{fata}, in pixels of 1920:",
                  ", ".join(f"{k} {mutat(a, nou, *v):.2f}" for k, v in locuri.items()))


if __name__ == "__main__":
    if "masoara" not in sys.argv:
        ft.scrie(padurea(), "padure_stinsa_ploaie")
        ft.scrie(campia(), "camp_stinsa_ploaie")
    masoara()
