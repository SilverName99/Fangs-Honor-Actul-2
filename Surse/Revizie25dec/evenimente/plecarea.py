"""„Plecăm călare din Rast”: the picture for the place where, for now, the game stops (the group rides away from Rast on the
great road, westwards). Finished by code from the painting generate/plecarea_2.png (GPT Image 2.6; how it was made is in
README.md). The originals stay untouched, and everything here is repeatable (fixed seeds, no credits).

    python Surse/Revizie25dec/evenimente/plecarea.py      writes, beside this file:

    plecarea_din_rast.png        1280x600    the strip of an event's panel (Assets/Resources/Evenimente)
    plecarea_din_rast_16x9.png   1920x1080   as large as the screen, over the talk's box (Assets/Resources/Evenimente/mari)
    plecarea_din_rast_mare.png   2688x1512   the whole painting, for a screen of its own
    plecarea_din_rast_amurg*.png             the same three, the same place at dusk
    ..._suvita*.png                          all of them once more, with the red lock of the tribute in the zimbrac's mane: for
                                             the player who leaves it there (the sign suvita_lasata)

What the code mends in the painting: the zimbrac's bridle with its single rein, as in the author's drawing; the heads of the
two young men, which came out as large as children's; a strap that hung from the horse's bit into the grass; two patches on the
priest's robe; two poles and a white spot on the hamlet's roofs. What it adds: the thin pale line at the end of the road, and
the red lock.

All places are pixels of the painting (2688x1520).
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, AICI)
from finisaje import nori, petic, zona  # noqa: E402

LUM = np.array([0.299, 0.587, 0.114], np.float32)
SUP = 8          # the strokes are drawn eight times larger, then brought down
SUS_16_9 = 4     # where the 16:9 picture begins in the painting
SUS_FASIE = 100  # where the strip begins in the 16:9 picture


# ---------------------------------------------------------------------------------------------------------------- tools
def C(*c):
    return np.array(c, np.float32)


def sm(a, b, x):
    """0 under a, 1 over b, soft between them"""
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def lerp(a, b, t):
    t = np.asarray(t, np.float32)
    if t.ndim == 2:
        t = t[..., None]
    return a * (1 - t) + b * t


def pata(x, y, cx, cy, rx, ry):
    """a soft round spot of light"""
    return np.exp(-(((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2))


def bez(p, n=80):
    """the points of a Bezier curve with three or four handles"""
    t, p = np.linspace(0, 1, n)[:, None], np.float32(p)
    if len(p) == 3:
        return (1 - t) ** 2 * p[0] + 2 * (1 - t) * t * p[1] + t ** 2 * p[2]
    return (1 - t) ** 3 * p[0] + 3 * (1 - t) ** 2 * t * p[1] + 3 * (1 - t) * t ** 2 * p[2] + t ** 3 * p[3]


def curea(a, colt, pts, lat, cul, umbra=0.35):
    """A leather strap painted over the picture. The points are in a window eight times larger, whose corner is colt. Its
    upper edge catches the light, the lower one is dark, and a thin shade falls under it"""
    pts = np.float32(pts)
    r = lat * 2 + 24
    x0, y0 = np.floor((pts.min(0) - r) / SUP).astype(int)
    x1, y1 = np.ceil((pts.max(0) + r) / SUP).astype(int)
    w, h = x1 - x0, y1 - y0
    q = np.round((pts - (x0 * SUP, y0 * SUP)) * 16).astype(np.int32).reshape(-1, 1, 2)

    def linie(gros, dx=0.0, dy=0.0):
        m = np.zeros((h * SUP, w * SUP), np.uint8)
        cv2.polylines(m, [q + np.int32([round(dx * 16), round(dy * 16)])], False, 255, max(1, int(round(gros))), cv2.LINE_AA, 4)
        return cv2.GaussianBlur(m, (0, 0), SUP * 0.25).astype(np.float32) / 255

    def jos(m):
        return cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA)[..., None]

    corp = linie(lat)
    sclipire = linie(lat * 0.30, -lat * 0.10, -lat * 0.30)
    sub = linie(lat * 1.15, lat * 0.22, lat * 0.42)
    z = a[colt[1] + y0:colt[1] + y1, colt[0] + x0:colt[0] + x1]
    z[:] = z * (1 - jos(sub) * umbra)
    m, s = jos(corp), jos(np.clip(sclipire * corp, 0, 1))
    z[:] = z * (1 - m) + C(*cul) * (0.55 + 0.75 * np.clip(0.35 + 0.9 * s / np.maximum(m, 0.05), 0, 1)) * m


def inel(a, colt, c, raza, gros, cul):
    """a small brass ring, lighter at the top right"""
    x0, y0 = int((c[0] - raza - 24) // SUP), int((c[1] - raza - 24) // SUP)
    n = int((2 * raza + 64) // SUP) + 1
    cx, cy = c[0] - x0 * SUP, c[1] - y0 * SUP
    m = np.zeros((n * SUP, n * SUP), np.uint8)
    cv2.circle(m, (int(cx * 16), int(cy * 16)), int(raza * 16), 255, gros, cv2.LINE_AA, 4)
    m = cv2.GaussianBlur(m, (0, 0), 2).astype(np.float32) / 255
    yy, xx = np.mgrid[0:n * SUP, 0:n * SUP].astype(np.float32)
    lum = 0.72 + 0.55 * np.clip((cy - yy) / raza * 0.6 + (xx - cx) / raza * 0.5, -0.8, 1)
    al = cv2.resize(m, (n, n), interpolation=cv2.INTER_AREA)[..., None]
    lum = cv2.resize(lum * m, (n, n), interpolation=cv2.INTER_AREA)[..., None] / np.maximum(al, 1e-3)
    z = a[colt[1] + y0:colt[1] + y0 + n, colt[0] + x0:colt[0] + x0 + n]
    z[:] = z * (1 - al) + C(*cul) * lum * al


# ------------------------------------------------------------------------------------------------------------ the riders
def hatul(a):
    """The zimbrac's bridle, as in the author's drawing: a band round the nose, a cheek strap with its buckle, the ring, and
    one rein on this side, to the hand of the one in front"""
    o, src = (660, 740), a.copy()

    def P(l):
        return [(o[0] + x / SUP, o[1] + y / SUP) for x, y in l]

    # two curls over the ear could pass for the stumps of horns, and it has none: the hair of the crest lies over them
    petic(a, src, P([(290, 196), (372, 186), (414, 236), (404, 304), (318, 306)]), 4, -9, 1.3)
    petic(a, src, P([(402, 246), (487, 228), (496, 314), (430, 326)]), 3, -10, 1.3)
    # the end of the rein that ran up behind the ear
    petic(a, src, P([(690, 560), (706, 600), (650, 632), (590, 636), (530, 600), (482, 520), (478, 455), (508, 452),
                     (528, 520), (572, 580), (610, 592), (655, 575)]), -3, 11, 1.1)
    piele = (92, 57, 41)
    curea(a, o, bez([(205, 750), (306, 796), (382, 898)]), 30, piele)                       # round the nose
    curea(a, o, bez([(383, 905), (380, 968), (352, 1022)]), 24, (76, 48, 36))               # under the jaw
    curea(a, o, bez([(378, 888), (346, 706), (348, 524)]), 21, piele)                       # up the cheek, to the ear
    curea(a, o, [(337, 655), (360, 651)], 15, (168, 132, 78), 0.2)                          # its buckle
    curea(a, o, bez([(396, 912), (500, 1012), (668, 872), (712, 528)]), 13, (84, 53, 38), 0.45)   # the rein, over the mane
    inel(a, o, (384, 902), 18, 9, (184, 148, 88))


def capete(a, cap=0.82, trup=1.09):
    """The two young men came out with children's heads: smaller, on their own necks, the same meadow behind them. Then the
    two, from the hips up, a little larger: grown men, as the priest who rides nearer to us"""
    src = a.copy()
    h, w = a.shape[:2]

    def P(l):
        return np.float32([(640 + x / 4, 610 + y / 4) for x, y in l])

    vale = P([(764, 120), (800, 84), (872, 78), (930, 108), (946, 160), (936, 214), (912, 246), (884, 262), (838, 266), (806, 254),
              (786, 214), (768, 172)])
    finn = P([(972, 150), (990, 106), (1060, 86), (1130, 104), (1166, 160), (1160, 214), (1136, 252), (1100, 266), (1050, 268),
              (1018, 250), (990, 214)])
    # over the places they leave, the free meadow beside them
    for c, dx in ((vale, -52), (finn, 56)):
        petic(a, src, [tuple(p) for p in (c - c.mean(0)) * 1.10 + c.mean(0)], dx, 1, 2.2)
    for c, (gx, gy) in ((vale, P([(858, 262)])[0]), (finn, P([(1078, 266)])[0])):
        x0, y0 = (c.min(0) - 14).astype(int)
        x1, y1 = (c.max(0) + 16).astype(int)
        yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
        z = a[y0:y1, x0:x1]
        z[:] = lerp(z, src[y0:y1, x0:x1], np.clip((yy - (gy - 5.5)) / 3.0, 0, 1))           # from the neck down nothing moves
        ux, uy = (xx - gx) / cap + gx, (yy - gy) / cap + gy
        m = cv2.remap(zona(h, w, c, 0.9)[:, :, 0], ux, uy, cv2.INTER_LINEAR)
        z[:] = lerp(z, cv2.remap(src, ux, uy, cv2.INTER_CUBIC), m)
    # everything in a soft box round them is drawn larger, from the saddle's line up
    ax, ay, x0, y0, x1, y1 = 877.0, 752.0, 740, 590, 1010, 756
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    f = sm(0, 1, (ay - yy) / 34) * sm(0, 1, (yy - y0) / 26) * sm(0, 1, (132 - np.abs(xx - ax)) / 62)
    g = 1 + (trup - 1) * f
    a[y0:y1, x0:x1] = cv2.remap(a.copy(), (xx - ax) / g + ax, (yy - ay) / g + ay, cv2.INTER_CUBIC)


def calul(a):
    """The horse: the strap that hung from the bit and ended in the grass is gone; the two reins stay"""
    petic(a, a.copy(), [(1140 + x / SUP, 720 + y / SUP) for x, y in (
        (286, 684), (352, 712), (430, 712), (548, 702), (552, 740), (566, 800), (590, 880), (622, 962), (640, 1022), (520, 1026),
        (430, 968), (366, 880), (318, 780))], -40, 5, 1.0)


def petice_roba(a):
    """Two of the darker patches of the priest's robe, sewn with coarse stitches, as in all his drawings"""
    def una(colturi, cul, tarie):
        q = np.float32(colturi)
        x0, y0 = (q.min(0) - 3).astype(int)
        x1, y1 = (q.max(0) + 4).astype(int)
        p = (q - (x0, y0)) * SUP
        m = np.zeros(((y1 - y0) * SUP, (x1 - x0) * SUP), np.uint8)
        ate = m.copy()
        cv2.fillPoly(m, [np.round(p * 16).astype(np.int32)], 255, cv2.LINE_AA, 4)
        for i in range(4):
            u, d = p[i], p[(i + 1) % 4] - p[i]
            lung = float(np.hypot(*d))
            n = np.float32([-d[1], d[0]]) / lung * 6
            cate = max(2, int(lung / 22))
            for j in range(cate):
                z = u + d * (j + 0.5) / cate
                cv2.line(ate, tuple(np.round(z - n).astype(int).tolist()), tuple(np.round(z + n).astype(int).tolist()), 255, 3, cv2.LINE_AA)

        def jos(r):
            r = cv2.GaussianBlur(r, (0, 0), 2.5)
            return cv2.resize(r, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA).astype(np.float32) / 255

        z = a[y0:y1, x0:x1]
        z[:] = lerp(z, z * C(*cul), jos(m) * tarie)
        z[:] = lerp(z, z * 0.45, jos(ate))

    una([(1291, 745), (1303, 742), (1306, 756), (1294, 760)], (0.70, 0.63, 0.61), 0.85)     # on the sleeve
    una([(1283, 842), (1300, 838), (1303, 857), (1287, 862)], (0.66, 0.60, 0.58), 0.90)     # over the knee


def suvita_rosie(a):
    """The red lock of the tribute, left in the mane: the very lock of the pen and of the night camp (the author's own tail tuft,
    dyed: Surse/Tabara/animale/unelte/suvita.py), at the same place behind the ear and as long for this animal's size, in the
    light of the mane round it; two of its strands hang loose. Nothing outside it changes by a single step"""
    sys.path.insert(0, os.path.normpath(os.path.join(AICI, '../../Tabara/animale/unelte')))
    from suvita import strat
    x0, y0, w, h, k = 672, 704, 100, 180, 4          # it is laid on the picture made four times larger, then brought down
    z = a[y0:y0 + h, x0:x0 + w]
    mare = np.clip(cv2.resize(z / 255, None, fx=k, fy=k, interpolation=cv2.INTER_CUBIC), 0, 1)
    coama = np.zeros((h * k, w * k), np.uint8)       # the cream hair, which tells what light there is
    cv2.fillPoly(coama, [np.int32([((x - x0) * k, (y - y0) * k) for x, y in (
        (722, 770), (742, 748), (770, 726), (788, 728), (782, 746), (756, 784), (744, 806), (740, 854), (728, 850), (716, 824), (720, 804))])], 1)
    ca, plin = np.dstack([mare, coama.astype(np.float32)]), np.dstack([mare, np.ones_like(mare[..., 0])])

    def fir(x, y, gros, par=None):
        """a strand from the knot to its tip (x, y); par: the picture whose hair falls over the knot"""
        s = strat((h * k, w * k), ((729 - x0) * k, (767 - y0) * k, (x - x0) * k, (y - y0) * k, gros * k), ca=ca, par=par)
        s[..., :3] *= s[..., 3:4]
        return s

    tot = fir(736, 806.5, 6.0)
    for s in (fir(728.5, 804, 6.0), 0.6 * fir(732, 811, 9.5) + 0.4 * fir(732, 811, 9.5, plin)):
        tot = s + tot * (1 - s[..., 3:4])
    gri = (tot[..., :3] @ LUM)[..., None]
    tot[..., :3] = np.clip(gri + (tot[..., :3] - gri) * 0.92, 0, 1) * 0.86                   # (this side of the animal is in the shade)
    s = cv2.resize(tot, (w, h), interpolation=cv2.INTER_AREA)
    z[:] = np.where(s[..., 3:4] > 0.004, z * (1 - s[..., 3:4]) + s[..., :3] * 255, z)


# --------------------------------------------------------------------------------------------------------------- the land
def rast(a):
    """The hamlet: two thin poles on the inn's ridge go; the thatched house has its thread of smoke, not a white spot"""
    src = a.copy()
    petic(a, src, [(2168, 446), (2178, 446), (2178, 461), (2168, 461)], -14, -3, 1.2)
    petic(a, src, [(2184, 448), (2196, 448), (2196, 461.5), (2184, 461)], 14, -3, 1.0)
    petic(a, src, [(2338, 482), (2356, 482), (2354, 498), (2341, 498)], 22, -4, 1.4)
    # the smoke is the inn's own, taken off its sky, smaller and fainter; the inn's chimney stands at x 2279.5
    x0, y0, x1, y1 = 2196, 330, 2304, 457
    q = src[y0:y1, x0:x1]
    t = np.linspace(0, 1, x1 - x0)[None, :, None]
    margini = [cv2.GaussianBlur(src[y0:y1, i:i + 12].mean(1, keepdims=True), (0, 0), sigmaX=0.1, sigmaY=3).reshape(-1, 1, 3) for i in (x0 - 8, x1 - 4)]
    al = np.clip(((margini[0] * (1 - t) + margini[1] * t - q) @ LUM) / 62, 0, 1)
    al = cv2.GaussianBlur(al, (0, 0), 0.6) * np.clip((np.arange(y1 - y0)[:, None] - 4) / 40, 0, 1)
    k = 0.62
    al = cv2.resize(al, None, fx=k, fy=k, interpolation=cv2.INTER_AREA)
    h, w = al.shape
    x, y = int(round(2346.5 - (2279.5 - x0) * k)), 499 - h
    z = a[y:y + h, x:x + w]
    z[:] = lerp(z, C(214, 191, 178), np.clip(al * 1.10, 0, 0.72))


def departe(a):
    """Where the road ends: a cut in the haze is smoothed, and in the gap of the hills, on the horizon, there is a thin pale
    line in the first sun. Whether it is a city, nobody says"""
    x0, y0, w, h = 560, 500, 260, 76
    z = a[y0:y0 + h, x0:x0 + w]
    yy, xx = np.mgrid[y0:y0 + h, x0:x0 + w].astype(np.float32)
    k = np.clip(1 - np.abs(xx - 655) / 46, 0, 1) ** 0.8 * np.clip((yy - 519) / 10, 0, 1) * np.clip((551.5 - yy) / 5, 0, 1)
    z[:] = lerp(z, cv2.GaussianBlur(a[y0 - 20:y0 + h + 20, x0 - 60:x0 + w + 60], (0, 0), sigmaX=22, sigmaY=3.0)[20:20 + h, 60:60 + w], k)
    z[:] = z + (pata(xx, yy, 668, 542, 62, 10) * np.clip((552 - yy) / 6, 0, 1))[..., None] * C(24, 17, 7)
    # the line, drawn eight times larger: low walls, hardly a tower, one a little taller in the middle
    x0, y0, w, h, baza = 626, 530, 90, 20, 546.6
    m = np.zeros((h * SUP, w * SUP), np.float32)
    for x, lat, inalt, tare in ((669, 62, 1.0, 0.70), (670, 38, 1.6, 0.85), (668, 17, 2.3, 1.0), (645, 1.2, 1.9, 1.0), (653.5, 1.0, 2.6, 1.0),
                                (661.5, 1.1, 3.4, 1.0), (667.5, 1.5, 5.6, 1.0), (673.5, 1.0, 3.9, 1.0), (682, 1.0, 2.5, 1.0), (692, 1.2, 1.8, 1.0)):
        st, dr, sus, jos = [int(round(v * SUP)) for v in (x - lat / 2 - x0, x + lat / 2 - x0, baza - inalt - y0, baza - y0)]
        m[sus:jos, st:dr] = np.maximum(m[sus:jos, st:dr], tare)
    m = cv2.resize(cv2.GaussianBlur(m, (0, 0), 4.2), (w, h), interpolation=cv2.INTER_AREA)
    xx = np.arange(w, dtype=np.float32) + x0
    m *= (0.62 + 0.38 * nori(4, w, 77, 0.9, 4, 0.12)[0]) * np.clip((xx - 634) / 14, 0, 1) * np.clip((704 - xx) / 14, 0, 1)
    z = a[y0:y0 + h, x0:x0 + w]
    z[:] = lerp(z, C(240, 216, 188), m * 0.62)


# --------------------------------------------------------------------------------------------------------------- the dusk
# the line where the sky ends: the mountains, then the pale hills behind the hamlet
CREASTA = [(-5, 212), (20, 222), (50, 238), (80, 247), (110, 238), (150, 216), (190, 202), (215, 210), (250, 220), (275, 205), (310, 193),
           (330, 205), (350, 222), (385, 238), (420, 268), (450, 290), (480, 299), (510, 302), (540, 320), (580, 345), (615, 368), (640, 362),
           (680, 352), (720, 375), (760, 395), (800, 408), (830, 416), (850, 413), (890, 402), (940, 390), (985, 408), (1030, 425), (1080, 438),
           (1140, 435), (1180, 445), (1240, 460), (1290, 466), (1344, 468), (1404, 470), (1474, 455), (1544, 452), (1744, 450), (1790, 462),
           (1850, 468), (1904, 462), (1965, 458), (2144, 458), (2324, 460), (2424, 478), (2524, 475), (2700, 480)]


def ghidat(m, g, r, eps):
    """the mask m, snapped to the edges of the picture g (a guided filter)"""
    def b(x):
        return cv2.blur(x, (2 * r + 1, 2 * r + 1))
    mg, mm = b(g), b(m)
    k = (b(g * m) - mg * mm) / (b(g * g) - mg * mg + eps)
    return np.clip(b(k) * g + b(mm - k * mg), 0, 1)


def masti(a):
    """soft masks of the sky, of the near maple (its trunk, branches and leaves) and of the golden tree in the meadow"""
    h, w = a.shape[:2]
    xx = np.arange(w, dtype=np.float32)[None, :] * np.ones((h, 1), np.float32)
    lum = a @ LUM / 255

    def forma(puncte):
        m = np.zeros((h, w), np.uint8)
        cv2.fillPoly(m, [np.array(puncte, np.int32)], 1)
        return m.astype(np.float32)

    cer = forma(CREASTA + [(w + 5, -5), (-5, -5)])
    cer = lerp(ghidat(cer, lum, 7, 2e-4)[..., None], cv2.GaussianBlur(cer, (0, 0), 4)[..., None], sm(1000, 1300, xx))[..., 0]
    hsv = cv2.cvtColor((a / 255).astype(np.float32), cv2.COLOR_RGB2HSV)
    nuanta, culoare = hsv[..., 0], hsv[..., 1]
    frunze = (((culoare > 0.50) & ((nuanta < 58) | (nuanta > 345))) | (lum < 0.42)).astype(np.float32)
    frunze *= forma([(1555, -5), (w + 5, -5), (w + 5, 1300), (2560, 1200), (2608, 900), (2608, 520), (2560, 420), (2480, 330), (2300, 320),
                     (2090, 275), (1890, 270), (1730, 210), (1555, 90)])
    frunze = cv2.morphologyEx(frunze, cv2.MORPH_CLOSE, np.ones((3, 3)))
    trunchi = forma([(2600, 300), (w + 5, 200), (w + 5, 1300), (2560, 1230), (2588, 1000), (2592, 700), (2580, 520), (2545, 400), (2510, 290)])
    frunze = np.maximum(frunze, trunchi * ((lum < 0.50) | (xx > 2630)))
    frunze = ghidat(cv2.GaussianBlur(frunze, (0, 0), 0.6), lum, 3, 1e-4)
    auriu = np.zeros((h, w), np.uint8)
    cv2.ellipse(auriu, (1644, 490), (118, 122), 0, 0, 360, 1, -1)
    auriu = auriu * ((culoare > 0.40) & (nuanta < 62)).astype(np.float32)
    auriu = cv2.GaussianBlur(cv2.morphologyEx(auriu, cv2.MORPH_CLOSE, np.ones((5, 5))), (0, 0), 1.0)
    return cer * (1 - frunze) * (1 - auriu), frunze, auriu


def amurg(a):
    """The same place in the evening, from the finished dawn: the sun has just gone behind the mountains, where the road leads"""
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    lum = a @ LUM / 255
    cer, fag, auriu = masti(a)
    oameni = np.asarray(Image.open(os.path.join(AICI, 'generate', 'plecarea_masca.png')).convert('L')).astype(np.float32) / 255
    oameni = cv2.GaussianBlur(oameni, (0, 0), 0.9)

    # the sky: the same clouds, their light now from the west
    r = np.sqrt(((xx - 742) / 1150) ** 2 + ((yy - 470) / 420) ** 2)
    foc, larg = np.exp(-(r / 0.62) ** 2), np.exp(-(r / 1.25) ** 2)
    t = np.clip((cv2.GaussianBlur(lum, (0, 0), 0.8) - 0.42) / 0.38, 0, 1)
    t = np.clip(t + 0.10 * (1 - sm(200, 1500, xx)), 0, 1)
    umbra = lerp(lerp(C(58, 60, 92), C(84, 62, 92), larg), C(150, 78, 74), foc * 0.85)
    lumina = lerp(lerp(C(128, 116, 146), C(224, 134, 116), larg), C(255, 190, 112), foc)
    sus = lerp(umbra, lumina, t ** 1.15) * (1 + 0.55 * (lum - cv2.GaussianBlur(lum, (0, 0), 14)))[..., None]

    # the land: what the morning sun warmed loses its colour and some of its light; then the whole is brought down
    cald = np.clip((a[..., 0] - a[..., 2]) / 255 - 0.16, 0, 1) * np.clip(lum * 1.5 - 0.25, 0, 1)
    b = lerp(a, lum[..., None] * 255 * C(1.0, 0.98, 1.02), np.clip(cald * 1.5, 0, 0.62))
    b = b * (1 - 0.35 * np.clip(cald * 1.6, 0, 1))[..., None]
    jur = 0.5 * cv2.GaussianBlur(lum, (0, 0), 26) + 0.5 * cv2.GaussianBlur(lum, (0, 0), 70)
    b = b * np.clip(0.60 * (0.34 / np.maximum(jur, 0.16)) ** 0.42, 0.36, 0.86)[..., None]
    b = b + (b - cv2.GaussianBlur(b, (0, 0), 1.8)) * 0.45                                    # (what was darkened keeps its edges)
    b = b * lerp(C(0.92, 0.94, 1.22), C(1.22, 1.00, 1.04), pata(xx, yy, 640, 560, 1100, 420))
    # the evening mist: blue in the low places, a little rose under the west; the riders are before it
    ceata = sm(455, 540, yy) * (1 - sm(600, 760, yy)) * (0.35 + 0.65 * nori(h, w, 141, 0.10, 5, 5))
    b = lerp(b, lerp(C(92, 92, 124), C(178, 120, 118), pata(xx, yy, 700, 545, 900, 150)), np.clip(ceata * 0.42, 0, 0.6) * (1 - oameni))
    # the riders are dark, with a thin warm edge on the side they turn to what is left of the day
    margine = np.clip(oameni - cv2.warpAffine(oameni, np.float32([[1, 0, 3.0], [0, 1, 2.2]]), (w, h)), 0, 1) * (1 - sm(860, 960, yy))
    margine = cv2.GaussianBlur(margine, (0, 0), 0.8)
    b = b * lerp(C(1, 1, 1), C(0.86, 0.84, 0.90), oameni) + margine[..., None] * C(118, 70, 40) * (0.45 + 1.4 * lum[..., None])
    # the mountains, blue against the light
    munti = sm(180, 330, yy) * (1 - sm(500, 570, yy)) * (1 - sm(1250, 1500, xx))
    b = lerp(b, lerp(C(70, 66, 100), C(190, 116, 112), sm(360, 560, yy) * np.exp(-((xx - 740) / 640) ** 2)), munti * 0.40)
    # the trees stand against the sky: nearly dark, their leaves keep a little of their red
    b = lerp(b, a * C(0.46, 0.40, 0.44), auriu)
    b = lerp(b, a * lerp(C(0.36, 0.33, 0.44), C(0.50, 0.40, 0.42), np.exp(-((xx - 1700) / 500) ** 2)), fag)
    b = lerp(b, sus, cer)

    # the inn's ground floor is lit, as on every evening: a few small windows, and a breath of their light in the mist
    x0, y0, x1, y1 = 2080, 440, 2420, 640
    x, y, z = xx[y0:y1, x0:x1], yy[y0:y1, x0:x1], b[y0:y1, x0:x1]
    for gx, gy, lx, ly, tare in ((2153.5, 545, 2.4, 3.6, 0.55), (2184.5, 544.5, 2.8, 4.2, 0.95), (2208, 545.5, 2.0, 3.4, 0.40), (2222, 545, 3.2, 4.4, 0.80),
                                 (2266.5, 545, 2.4, 3.8, 0.85), (2289, 547, 2.0, 3.0, 0.35)):
        g = np.exp(-(np.maximum(np.abs(x - gx) / lx, np.abs(y - gy) / ly)) ** 5) * tare
        z[:] = z * (1 - 0.55 * g[..., None]) + C(236, 160, 70) * g[..., None]
    z[:] = z + (pata(x, y, 2212, 556, 78, 24) * (0.6 + 0.4 * nori(y1 - y0, x1 - x0, 9, 0.3, 4, 3)))[..., None] * C(74, 42, 14)
    # and at the end of the road the thin line keeps a few sparks
    x0, y0, x1, y1 = 620, 528, 716, 556
    x, y, z = xx[y0:y1, x0:x1], yy[y0:y1, x0:x1], b[y0:y1, x0:x1]
    z[:] = z + pata(x, y, 668, 545, 34, 4.0)[..., None] * C(38, 20, 9)
    for gx, gy, tare in ((652, 545.6, 0.30), (661.5, 545.0, 0.42), (667.5, 543.8, 0.62), (675, 545.2, 0.34), (686, 545.8, 0.24)):
        z[:] = z + pata(x, y, gx, gy, 1.1, 0.9)[..., None] * C(150, 104, 58) * tare
    return np.clip(b * 1.12, 0, 255)


# ----------------------------------------------------------------------------------------------------------------- the files
def salveaza(a, nume):
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    w = im.width
    im = im.crop((0, SUS_16_9, w, SUS_16_9 + w * 9 // 16))
    im.save(os.path.join(AICI, nume + '_mare.png'), optimize=True)
    im.resize((1920, 1080), Image.LANCZOS).save(os.path.join(AICI, nume + '_16x9.png'), optimize=True)
    im.crop((0, SUS_FASIE, w, SUS_FASIE + w * 600 // 1280)).resize((1280, 600), Image.LANCZOS).save(os.path.join(AICI, nume + '.png'), optimize=True)
    print(nume, im.size)


if __name__ == '__main__':
    pictura = np.asarray(Image.open(os.path.join(AICI, 'generate', 'plecarea_2.png')).convert('RGB')).astype(np.float32).copy()
    for f in (hatul, capete, calul, petice_roba, rast, departe):
        f(pictura)
    pictura = np.round(np.clip(pictura, 0, 255))
    cu_suvita = pictura.copy()
    suvita_rosie(cu_suvita)
    for sufix, p in (('', pictura), ('_suvita', np.round(cu_suvita))):
        salveaza(p, 'plecarea_din_rast' + sufix)
        salveaza(amurg(p), 'plecarea_din_rast_amurg' + sufix)
