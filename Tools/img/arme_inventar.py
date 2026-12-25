"""The group's weapons as they lie in the inventory (Assets/Resources/Echipament; whose is which, its name and its line:
Assets/Scripts/Sat/Echipamentul.cs, ArmaLui). Vale's sword is Act 1's own item (Assets/Art/Interfata/Iteme/Sabie.png). The
others are what each of them really holds, taken from the author's own drawings, where they already are whole:

- SabieRoderick.png: his sword, on the ground beside him (Surse/Roderick/roderick_cazut.png);
- ToporBram.png: his axe, on the ground beside him (Surse/Bram/bram_cazut.png); only its upper blade lies over his apron,
  and is cut along its edge;
- CutiteFinn.png: three of his throwing knife of Act 1 (Surse/Finn/finn_cutit_act1.png), in a fan;
- CarteElian.png: Fratele Elian fights with bare light; the thing it comes from is the small leather book he reads in, as
  the author painted it at the graveyard (Act 1, elian_cimitir_2-4). It was half under his hands there, so this one is
  generated after it (Surse/Arme/carte_elian_gen_1.png; the recipe: Surse/Arme/README.md);
- ArcTessa.png: her bow, from her drawing (Surse/Satuc/oameni/arcasa.png), without her hand, with the string drawn again and
  shorter, as Act 1's bows are; ready for the day she comes with the group.

    python Tools/img/arme_inventar.py [<folder>]          (from the project's root; default: Assets/Resources/Echipament)

All lie as Act 1's items do: diagonally, the head or the point up at the right, the light from the upper left, 512 pixels
on the longer side. After it: Tools/img/inventar_piese.py (their shadows and lights) and InterfataBuilder.
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

OUT = 'Assets/Resources/Echipament'
LUNG, MARGINE = 512, 3


def citeste(cale, cutie):
    """a part of a picture, 0..1, colour and alpha"""
    return np.asarray(Image.open(cale).convert('RGBA').crop(cutie)).astype(np.float32) / 255


def poligon(forma, puncte, s=4):
    """a shape traced by hand (in the picture's own pixels), its edge as soft as a painted one"""
    m = np.zeros((forma[0] * s, forma[1] * s), np.uint8)
    cv2.fillPoly(m, [np.round(np.array(puncte, np.float64) * s * 256).astype(np.int32)], 255, cv2.LINE_AA, shift=8)
    return cv2.resize(m, (forma[1], forma[0]), interpolation=cv2.INTER_AREA).astype(np.float32) / 255


def bucata(a, x, y):
    """only the piece of the alpha that holds this point"""
    _, e = cv2.connectedComponents((a > 0.02).astype(np.uint8), connectivity=8)
    return a * (e == e[y, x])


def din_interior(im, unde):
    """the colour there comes from what is beside it, inside the thing, so that no rim of what was behind it stays"""
    rgb = cv2.inpaint((im[..., :3] * 255 + .5).astype(np.uint8), unde.astype(np.uint8), 2, cv2.INPAINT_TELEA)
    return np.dstack([rgb.astype(np.float32) / 255, im[..., 3]])


def ton(im, a, b, contrast, aur=False):
    """a little less warm (Lab): the fallen ones are painted in a warmer light than the same weapons in the hand, and than
    the other things of the inventory. With `aur`, what is of gold keeps its colour"""
    l = cv2.cvtColor(im[..., :3], cv2.COLOR_RGB2LAB)
    cat = 1 - np.clip((cv2.GaussianBlur(np.hypot(l[..., 1], l[..., 2]), (0, 0), 1.5) - 20) / 14, 0, 1) if aur else 1
    l[..., 0] = np.clip((l[..., 0] - 45) * contrast + 45, 0, 100)
    l[..., 1] += a * cat
    l[..., 2] += b * cat
    return np.dstack([np.clip(cv2.cvtColor(l, cv2.COLOR_LAB2RGB), 0, 1), im[..., 3]])


def rotatie(grade):
    """counterclockwise, in a picture's pixels (y down)"""
    t = np.deg2rad(grade)
    return np.array([[np.cos(t), np.sin(t)], [-np.sin(t), np.cos(t)]])


def intoarsa(im, r):
    """turned round by `r`; premultiplied, on a sheet just large enough"""
    a = im[..., 3:4]
    pm = np.dstack([im[..., :3] * a, a]).astype(np.float32)
    ys, xs = np.nonzero(a[..., 0] > 0.02)
    p = r @ np.vstack([xs, ys])
    mn, mx = p.min(1) - 2, p.max(1) + 2
    w, h = np.ceil(mx - mn).astype(int)
    return np.clip(cv2.warpAffine(pm, np.column_stack([r, -mn]), (int(w), int(h)), flags=cv2.INTER_CUBIC), 0, 1)


def gata(pm, nume, out):
    """cut to what is seen, 512 on the longer side, a thin empty margin round it"""
    ys, xs = np.nonzero(pm[..., 3] > 0.03)
    pm = pm[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    k = (LUNG - 2 * MARGINE) / max(pm.shape[:2])
    pm = cv2.resize(pm, (round(pm.shape[1] * k), round(pm.shape[0] * k)), interpolation=cv2.INTER_AREA if k < 1 else cv2.INTER_CUBIC)
    pm = np.clip(cv2.copyMakeBorder(pm, *[MARGINE] * 4, cv2.BORDER_CONSTANT, value=0), 0, 1)
    a = pm[..., 3]
    rgb = np.clip(pm[..., :3] / np.maximum(a, 1e-4)[..., None], 0, 1)
    # (beyond its edge the colour goes on for two pixels, or drawn smaller it would get a dark rim)
    afara = (a < .02) & (cv2.dilate((a >= .02).astype(np.uint8), np.ones((5, 5), np.uint8)) > 0)
    rgb = np.where(afara[..., None], din_interior(np.dstack([rgb, a]), afara)[..., :3], rgb)
    im = Image.fromarray((np.dstack([rgb, a]) * 255 + .5).astype(np.uint8), 'RGBA')
    im.save(f'{out}/{nume}.png', optimize=True)
    print(f'{out}/{nume}.png', im.size)


def topor(out):
    x0, y0 = 520, 555
    im = citeste('Surse/Bram/bram_cazut.png', (x0, y0, 1330, 787))
    # the edge of the upper blade, where the apron and the trousers are behind it
    lama = [(1050, 592.2), (1051, 590.6), (1052.5, 589.4), (1054, 588.4), (1056, 587.2), (1058, 586), (1060, 584.9), (1062, 584), (1065, 582.7), (1068, 581.8),
            (1072, 580.7), (1075, 580), (1078, 579.6), (1081, 579), (1085, 578), (1088, 577.3), (1092, 576.6), (1096, 576), (1100, 575.5), (1104, 575),
            (1108, 574.6), (1112, 574.2), (1116, 573.8), (1120, 573.3), (1124, 572.9), (1128, 572.4), (1132, 572), (1136, 571.8), (1140, 571.6), (1144, 571.3),
            (1148, 571.15), (1152, 571.05), (1160, 571), (1164, 571.15), (1168, 571.5), (1172, 571.85), (1176, 572.1), (1180, 572.5), (1184, 573), (1188, 573.6),
            (1192, 574.1), (1196, 574.8), (1200, 575.4), (1204, 576.1), (1208, 576.8), (1212, 577.4)]
    # (and above the handle: his towel)
    restul = [(1330, 577.4), (1330, 787), (520, 787), (520, 555), (900, 555), (1000, 610), (1040, 600)]
    m = poligon(im.shape, [(x - x0, y - y0) for x, y in lama + restul])
    im[..., 3] = bucata(im[..., 3] * m, 700 - x0, 620 - y0)
    im = din_interior(im, (cv2.dilate((im[..., 3] > 0.01).astype(np.uint8), np.ones((3, 3), np.uint8)) > 0) & (m < 0.999))
    gata(intoarsa(ton(im, -3.2, -4.6, 1.12), rotatie(54.5)), 'ToporBram', out)


def sabia(out):
    x0, y0 = 855, 535
    im = citeste('Surse/Roderick/roderick_cazut.png', (x0, y0, 1900, 769))
    im[..., 3] = bucata(im[..., 3], 960 - x0, 605 - y0)
    gata(intoarsa(ton(im, -3.2, -4.6, 1.1, aur=True), rotatie(53)), 'SabieRoderick', out)


def cutitele(out):
    im = citeste('Surse/Finn/finn_cutit_act1.png', (85, 320, 665, 435))
    pivot, s, n = np.array([30., 54.]), 2.0, 2000
    foaie = np.zeros((n, n, 4), np.float32)
    a = im[..., 3:4]
    pm = np.dstack([im[..., :3] * a, a]).astype(np.float32)
    for grade, d in ((63, -34), (47, 0), (31, 34)):   # the ring of each beside the next one's; the lowest is on top
        r = rotatie(grade) * s
        x = np.clip(cv2.warpAffine(pm, np.column_stack([r, np.array([500 + d * s, 1500 + d * s]) - r @ pivot]), (n, n), flags=cv2.INTER_CUBIC), 0, 1)
        umbra = np.roll(cv2.GaussianBlur(x[..., 3], (0, 0), 9 * s), (10, 6), (0, 1)) * .75   # on those under it only
        foaie[..., :3] *= 1 - umbra[..., None]
        foaie = foaie * (1 - x[..., 3:4]) + x
    gata(foaie, 'CutiteFinn', out)


def cartea(out):
    im = np.asarray(Image.open('Surse/Arme/carte_elian_gen_1.png').convert('RGBA')).astype(np.float32) / 255
    a = im[..., 3:4]
    gata(np.dstack([im[..., :3] * a, a]), 'CarteElian', out)


def arcul(out):
    x0, y0 = 395, 55
    im = citeste('Surse/Satuc/oameni/arcasa.png', (x0, y0, 675, 1200))
    h, w = im.shape[:2]

    def margini(y):   # of the grip, where her fingers are over it
        return np.interp(y, [540, 605, 620, 640, 656], [607.5, 588, 585, 580, 577]), np.interp(y, [545, 620, 640, 656], [642.5, 620.5, 615, 613])

    # the cord's corner under her thumb: the cord a little higher
    im[532 - y0:549 - y0, 604 - x0:618 - x0] = im[522 - y0:539 - y0, 607 - x0:621 - x0]
    # the leather under her fingers (546-624) is the one seen below them (624-655), there and back
    for y in np.arange(546, 624) + .5:
        t = 624 - y
        yy = min(624 + abs((t + 30) % 60 - 30), 654)
        (st, dr), (s0, d0) = margini(y), margini(yy)
        xs = np.arange(int(st) - 2, int(dr) + 3) + .5
        u = np.clip((xs - st) / (dr - st), .06, .94)
        c = cv2.remap(im, (s0 + u * (d0 - s0) - x0 - .5).astype(np.float32)[None], np.full((1, len(xs)), yy - y0 - .5, np.float32), cv2.INTER_LINEAR)[0]
        c[:, 3] = 1
        im[int(y) - y0, (xs - .5).astype(int) - x0] = c
    # the bow alone: down its left side and up its right one (over her boot traced by hand; on free ground a little wider)
    stanga = [(640, 66), (628, 85), (618, 108), (615, 122), (615, 150), (616, 200), (622, 250), (630, 300), (637, 350), (640, 400), (637, 440), (630, 480), (617, 495),
              (612, 510), (607.5, 540), (588, 605), (585, 620), (580, 640), (577, 656), (573, 660), (571, 680), (570, 698), (572, 705), (566, 740), (556, 790),
              (543, 840), (525, 890), (506, 935), (485, 981), (479.5, 992), (468.5, 1011), (461, 1025), (453, 1040), (448, 1050), (443, 1060), (438, 1070),
              (434, 1080), (430, 1090), (426.5, 1100), (423.2, 1110), (420.5, 1118), (416, 1124), (413, 1136), (411, 1147), (413.8, 1150.5), (413, 1158),
              (414, 1168), (417, 1176.5), (420.5, 1182), (423, 1183.3)]
    dreapta = [(425.8, 1181), (427.7, 1174), (428.5, 1163), (428.7, 1151), (432.2, 1147), (434.3, 1141), (433.2, 1136.5), (432.8, 1130), (436.2, 1119), (440.6, 1108),
               (445.6, 1097), (450.6, 1087), (455.6, 1077), (461.6, 1065.5), (467.6, 1054), (473.6, 1043), (479.6, 1031.5), (487, 1018), (494, 1008), (510, 980),
               (535, 935), (556, 890), (574, 840), (588, 790), (600, 740), (608, 705), (612, 698), (613, 680), (615, 660), (613, 656), (615, 640), (620.5, 620),
               (642.5, 545), (655, 512), (657, 505), (660, 470), (664, 400), (660, 340), (654, 280), (646, 230), (641, 180), (644, 130), (650, 115), (653, 95),
               (662, 75), (660, 66)]
    im[..., 3] *= poligon(im.shape, [(x - x0, y - y0) for x, y in stanga + dreapta])
    a = im[..., 3:4]
    pm = np.dstack([im[..., :3] * a, a])
    # the string, straight from knot to knot, a little thicker than hers, as on Act 1's bows: so it is seen in a small square too

    def linie(gros, dx=0.0, s=4):
        m = np.zeros((h * s, w * s), np.uint8)
        cv2.line(m, *[(round((x + dx - x0) * s), round((y - y0) * s)) for x, y in ((619.5, 128), (417.5, 1121))], 255, round(gros * s), cv2.LINE_AA)
        return cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32)[..., None] / 255

    sfoara, luciu = linie(5.5), linie(2.4, -1.0)
    pm = np.dstack([(np.float32([.45, .37, .29]) * (1 - luciu) + np.float32([.85, .77, .65]) * luciu) * sfoara, sfoara]) * (1 - pm[..., 3:4]) + pm
    a = np.maximum(pm[..., 3:4], 1e-4)
    im = ton(np.dstack([pm[..., :3] / a, pm[..., 3]]).astype(np.float32), 1.5, 5, 1.3)
    # as long as she is tall, it would be a thread in a square of the inventory: shorter along its string (first upright),
    # as thick as it was, which is how Act 1's bows are drawn
    gata(intoarsa(im, rotatie(-42) @ np.diag([1, .6]) @ rotatie(11.5)), 'ArcTessa', out)


def main():
    out = (sys.argv[1] if len(sys.argv) > 1 else OUT).rstrip('/\\')
    os.makedirs(out, exist_ok=True)
    for f in (sabia, topor, cutitele, cartea, arcul):
        f(out)


if __name__ == '__main__':
    main()
