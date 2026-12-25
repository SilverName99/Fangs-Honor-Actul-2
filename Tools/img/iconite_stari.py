"""Four small icons of the fight, drawn here in the relief of the others (bronze, embossed, with a dark brown outline; red
enamel as on the bleeding drop). No credits spent. PROVISIONAL: until the author draws or chooses others.

    Pavaza.png    sheltered: a comrade takes his blows (Vale's Garda): somebody behind a tall shield
    Pregatit.png  a blow announced a round ahead (the raised hammer, the boar's charge): a red burst with a blade over a point
    Ochit.png     the one the thrower aims at (on the strip over him): a throwing axe
    RanaGrea.png  heavily wounded, after a fall (on his face, outside the fight): a split heart, bound with linen

Usage (from the project folder; it writes over them):
    python Tools/img/iconite_stari.py [Assets/Art/Interfata/Stari]
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

S = 1024      # drawn at 4x, then brought down for smooth edges
LATIME = 256
BRONZ = (np.array([236, 190, 120], np.float32), np.array([128, 74, 30], np.float32))
AUR = (np.array([255, 232, 160], np.float32), np.array([190, 128, 44], np.float32))
ROSU = (np.array([214, 44, 26], np.float32), np.array([96, 8, 8], np.float32))
MARO = np.array([34, 18, 8], np.float32)


def gol():
    return np.zeros((S, S), np.uint8)


def poligon(m, puncte, v=255):
    cv2.fillPoly(m, [np.array(puncte, np.int32)], v, cv2.LINE_AA)
    return m


def relief(m, culori, adanc=24.0, seminte=7, zgarieturi=0.05):
    """The colour of a shape in relief: its height from the distance to its edge, lit from the top left."""
    dist = cv2.distanceTransform((m > 127).astype(np.uint8), cv2.DIST_L2, 5)
    h = cv2.GaussianBlur(np.minimum(dist, adanc), (0, 0), 4)
    gy, gx = np.gradient(h)
    n = np.dstack([-gx, -gy, np.full_like(h, 1.2)])
    n /= np.linalg.norm(n, axis=2, keepdims=True)
    l = np.array([-0.55, -0.65, 0.52])
    d = np.clip((n * (l / np.linalg.norm(l))).sum(axis=2), 0, 1)[..., None]
    yy, xx = np.mgrid[0:S, 0:S] / S
    t = np.clip(0.55 * yy + 0.45 * xx, 0, 1)[..., None]
    c = (culori[0] * (1 - t) + culori[1] * t) * (0.42 + 0.8 * d) + 150 * d ** 10
    z = cv2.GaussianBlur(np.random.default_rng(seminte).normal(0, 1, (S, S)).astype(np.float32), (0, 0), 1.2)
    return np.clip(c * (1 + zgarieturi * z)[..., None], 0, 255)


class Icoana:
    """Layers one over another, each with a dark outline of its own, so they stay apart when small."""

    def __init__(self):
        self.rgb = np.zeros((S, S, 3), np.float32)
        self.a = np.zeros((S, S), np.float32)

    def pune(self, m, culori, contur=27, **k):
        f = m.astype(np.float32) / 255.0
        marg = cv2.dilate((m > 127).astype(np.uint8) * 255, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (contur, contur)))
        marg = np.maximum(cv2.GaussianBlur(marg.astype(np.float32) / 255.0, (0, 0), 1.5), f)
        strat = MARO * (1 - f[..., None]) + relief(m, culori, **k) * f[..., None]
        self.rgb = self.rgb * (1 - marg[..., None]) + strat * marg[..., None]
        self.a = np.maximum(self.a, marg)
        return self

    def salveaza(self, cale):
        ys, xs = np.where(self.a > 0.02)
        img = np.dstack([np.clip(self.rgb, 0, 255), self.a * 255]).astype(np.uint8)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        # as wide as it is tall, so no icon is drawn smaller than the others in the same square
        h, w = img.shape[:2]
        lat = max(h, w)
        plin = np.zeros((lat, lat, 4), np.uint8)
        plin[(lat - h) // 2:(lat - h) // 2 + h, (lat - w) // 2:(lat - w) // 2 + w] = img
        Image.fromarray(plin, 'RGBA').resize((LATIME, LATIME), Image.LANCZOS).save(cale)
        print('saved', cale)


def pavaza():
    ic = Icoana()
    om = gol()   # the one sheltered: his head and shoulders, over the shield's edge
    cv2.circle(om, (672, 240), 124, 255, -1, cv2.LINE_AA)
    cv2.ellipse(om, (672, 640), (226, 252), 0, 180, 360, 255, -1, cv2.LINE_AA)
    poligon(om, [(446, 638), (898, 638), (880, 800), (446, 800)])
    ic.pune(om, (BRONZ[0] * 0.86, BRONZ[1] * 0.9))
    scut = gol()   # a tall shield, a little rounded at the top, narrower at the foot
    curba = [(150 + i * 45, int(300 - 70 * np.sin(np.pi * i / 10))) for i in range(11)]
    poligon(scut, curba + [(612, 760), (560, 880), (380, 950), (196, 880), (142, 760)])
    ic.pune(scut, (BRONZ[0] * 1.08, BRONZ[1] * 1.3), contur=33, adanc=40.0)
    # the rim cut into it, the ridge down its middle and the rivets
    adancit = gol()
    miez = cv2.erode(scut, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (91, 91)))
    cv2.drawContours(adancit, cv2.findContours(miez, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE)[0], -1, 255, 15, cv2.LINE_AA)
    k = cv2.GaussianBlur(adancit.astype(np.float32) / 255.0, (0, 0), 2)[..., None] * 0.7
    ic.rgb = ic.rgb * (1 - k) + MARO * k
    muchie = poligon(gol(), [(346, 330), (408, 330), (420, 640), (378, 850), (334, 640)])
    ic.pune(muchie, AUR, contur=17)
    return ic


def pregatit():
    ic = Icoana()
    # a jagged burst, its rays not all alike
    raze = [1.0, 0.80, 0.96, 0.78, 1.0, 0.82, 0.94, 0.80, 1.0, 0.78, 0.96, 0.82]
    p = []
    for i, r in enumerate(raze):
        for u, q in ((i, 480 * r), (i + 0.5, 300)):
            a = 2 * np.pi * u / len(raze) - np.pi / 2
            p.append((512 + q * np.cos(a), 512 + q * np.sin(a)))
    margine = poligon(gol(), p)
    ic.pune(margine, AUR, contur=25)
    miez = cv2.erode(margine, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (57, 57)))
    ic.pune(miez, ROSU, contur=9, adanc=60.0)
    # a blade pointing down, over a small gold rhombus
    ic.pune(poligon(gol(), [(432, 262), (512, 222), (592, 262), (544, 590), (512, 634), (480, 590)]), AUR, contur=29)
    ic.pune(poligon(gol(), [(512, 672), (572, 736), (512, 800), (452, 736)]), AUR, contur=29)
    return ic


def arc(a, b, umflat, n=20):
    """The points from a to b on a curve that bulges by so much to the left of the way."""
    a, b = np.array(a, float), np.array(b, float)
    d = b - a
    lateral = np.array([d[1], -d[0]]) / np.linalg.norm(d)
    return [tuple(a + d * i / n + lateral * umflat * np.sin(np.pi * i / n)) for i in range(n + 1)]


def ochit():
    ic = Icoana()

    def inclinat(puncte, grade=38.0, k=0.86):   # drawn upright, then leaned to the right, a little smaller, all of it on the sheet
        a = np.radians(grade)
        return [(430 + k * ((x - 512) * np.cos(a) - (y - 512) * np.sin(a)), 512 + k * ((x - 512) * np.sin(a) + (y - 512) * np.cos(a))) for x, y in puncte]

    # the handle, thicker at its foot
    ic.pune(poligon(gol(), inclinat([(424, 60), (492, 60), (500, 880), (516, 960), (404, 960), (418, 880)])), (BRONZ[0] * 0.86, BRONZ[1] * 0.8), contur=31)
    # the head, on one side of it: the edge a wide curve, its lower corner hanging (a beard axe)
    lama = [(406, 172), (520, 176)] + arc((520, 176), (822, 40), -46) + arc((822, 40), (838, 594), 128) + arc((838, 594), (520, 372), -74) + [(406, 376)]
    ic.pune(poligon(gol(), inclinat(lama)), (np.array([252, 236, 196], np.float32), np.array([150, 104, 56], np.float32)), contur=33, adanc=84.0)
    # the binding where the head sits on the handle
    ic.pune(poligon(gol(), inclinat([(396, 150), (520, 150), (520, 398), (396, 398)])), AUR, contur=21)
    return ic


def rana_grea():
    ic = Icoana()

    def elipsa(k):
        return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (k, k))

    # the heart, split from its notch downwards
    t = np.linspace(0, 2 * np.pi, 400)
    x, y = 16 * np.sin(t) ** 3, 13 * np.cos(t) - 5 * np.cos(2 * t) - 2 * np.cos(3 * t) - np.cos(4 * t)
    inima = poligon(gol(), np.stack([512 + x * 28.5, 470 - y * 28.5], axis=1))
    rupt = poligon(gol(), [(430, 120), (592, 120), (640, 316), (548, 404), (628, 560), (512, 760), (520, 566), (404, 410), (492, 306)])
    intreg = cv2.bitwise_and(inima, 255 - rupt)
    ic.pune(intreg, AUR, contur=27)
    ic.pune(cv2.erode(intreg, elipsa(47)), ROSU, contur=9, adanc=80.0)
    # bound with two turns of linen
    in_ = (np.array([250, 236, 204], np.float32), np.array([176, 140, 92], np.float32))
    peste = cv2.dilate(inima, elipsa(17))
    for (ya, yb, lat) in ((640, 470, 128), (520, 690, 150)):
        fasie = poligon(gol(), [(0, ya - lat / 2), (1024, yb - lat / 2), (1024, yb + lat / 2), (0, ya + lat / 2)])
        ic.pune(cv2.bitwise_and(fasie, peste), in_, contur=23, adanc=30.0)
    return ic


def main(folder):
    os.makedirs(folder, exist_ok=True)
    for nume, f in (('Pavaza', pavaza), ('Pregatit', pregatit), ('Ochit', ochit), ('RanaGrea', rana_grea)):
        f().salveaza(os.path.join(folder, nume + '.png'))


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else 'Assets/Art/Interfata/Stari')
