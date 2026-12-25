"""The meetings with the four beasts and with the orc hunters (25 December 2026): the finish of their paintings, by code (no
credits), and the sheet that shows them. Used by ../pregateste.py, which cuts the two sizes: INTALNIRI[<id>](picture) gives the
finished picture; the originals in generate/ stay untouched.

    python Surse/Revizie25dec/pregateste.py evenimente lup_ceata scorburar salamazdra pietros vanatori vanatori_vechi
    python Surse/Revizie25dec/evenimente/intalniri.py                                the sheet: planse/fiarele_pe_drum.jpg

What each one is: README.md, "Fiarele pe drum". The numbers are pixels of the paintings in generate/. Needs numpy, Pillow, OpenCV.
"""
import os
import sys

sys.dont_write_bytecode = True

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, AICI)
from finisaje import LUM, _f, _im, compune, nori, petic, ploaie, ton, zona  # noqa: E402

GEN = os.path.join(AICI, 'generate')


def _grila(a):
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    return h, w, xx, yy


def _mareste(a, x, y, raza, k):
    """a small thing made k times larger where it stands, melting into what is round it at `raza` pixels"""
    x0, y0, x1, y1 = int(x - raza) - 1, int(y - raza) - 1, int(x + raza) + 2, int(y + raza) + 2
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    t = np.clip(1 - np.hypot(xx - x, yy - y) / raza, 0, 1)
    s = 1 / (1 + (k - 1) * np.clip(t * t * (3 - 2 * t) * 1.9, 0, 1))
    a[y0:y1, x0:x1] = cv2.remap(a.copy(), x + (xx - x) * s, y + (yy - y) * s, cv2.INTER_CUBIC)
    return a


# ---------------------------------------------------------------------------------------------------- the fog wolves
def lup_ceata(im):
    """two pairs of pale eyes are what the text speaks of: they are a third larger and a little clearer, so that they are found
    in the small panel too; the wolves come a little nearer out of the fog, the one at the right more. No glow: living eyes"""
    a = _f(im)
    h, w, xx, yy = _grila(a)
    jur = cv2.GaussianBlur(a, (0, 0), 70)
    for cx, cy, rx, ry, k in ((880, 640, 330, 330, 0.24), (1720, 640, 300, 320, 0.60)):
        a = a + (a - jur) * k * np.exp(-(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2) ** 2)[:, :, None]
    for x, y, r, k, t in ((913.2, 575.5, 30, 1.30, 0.05), (969.1, 576.8, 28, 1.30, 0.05), (1653.3, 593.3, 28, 1.42, 0.08), (1698.8, 591.7, 28, 1.42, 0.08)):
        a = _mareste(a, x, y, r, k)
        q = (xx - x) ** 2 + (yy - y) ** 2
        iris = np.exp(-(q / (11 * k) ** 2) ** 2) * np.clip((a @ LUM - 150) / 40, 0, 1)
        a = a * (1 + 0.035 * iris[:, :, None])
        g = (np.exp(-q / (15 * k) ** 2) * t)[:, :, None]
        a = a * (1 - g) + np.float32([214, 222, 220]) * g
    return _im(a)


# --------------------------------------------------------------------------------------------- the salamander's ditch
def salamazdra(im):
    """the rings round the bubbles were drawn too evenly: broken, almost lost; the bubbles are of muddy water, not of glass; and
    the game's fine rain, thin, none of it across the two eyes, whose gold is a little clearer, for the small panel"""
    a = _f(im)
    h, w, xx, yy = _grila(a)
    r = np.hypot(xx - 1486, (yy - 1012) * 3.36)
    fara = cv2.GaussianBlur(cv2.morphologyEx(a, cv2.MORPH_OPEN, np.ones((17, 1), np.uint8)), (0, 0), 1.0)
    k = np.clip(np.clip((r - 190) / 30, 0, 1) * np.clip((470 - r) / 30, 0, 1) * (0.35 + 0.75 * nori(h, w, 31, 0.05, 4, 2.2)), 0, 0.92)[:, :, None]
    a = a * (1 - k) + np.minimum(a, fara + 2) * k
    m = np.exp(-(((xx - 1484) / 150) ** 2 + ((yy - 1016) / 62) ** 2) ** 3)[:, :, None]
    l = (a @ LUM)[:, :, None]
    a = a * (1 - m) + a * (np.where(l > 96, 96 + (l - 96) * 0.60, l) / np.maximum(l, 1)) * np.float32([1.0, 0.985, 0.95]) * m
    ud = ploaie(a, 0.52, 0.985, 0.06, 0.05, 6, 5, None, 0.0, 0.50)
    ochi = np.exp(-(((xx - 1484) / 150) ** 2 + ((yy - 965) / 46) ** 2) ** 3)[:, :, None]
    t = 0.58 * (1 - 0.8 * ochi)
    a = a * (1 - t) + ud * t
    for x, y in ((1394.5, 957.0), (1577.0, 958.2)):
        a = _mareste(a, x, y, 34, 1.16)
        aur = np.exp(-(((xx - x) ** 2 + (yy - y) ** 2) / 15.0 ** 2) ** 2) * np.clip((a[:, :, 0] - a[:, :, 2] - 30) / 40, 0, 1)
        a = a * (1 + aur[:, :, None] * np.float32([0.42, 0.34, 0.10]))
    return _im(a)


# ---------------------------------------------------------------------------------------------------- the red rock
# the outline of the rock in pietros_1.png, without the beast's tail
CONTUR = [(813, 1012), (818, 1023), (866, 1029), (901, 1045), (928, 1068), (945, 1095), (956, 1100), (991, 1103), (996, 1095), (1020, 1094), (1077, 1099), (1090, 1093), (1122, 1095), (1135, 1107), (1153, 1101),
          (1161, 1117), (1196, 1118), (1224, 1122), (1229, 1114), (1262, 1117), (1270, 1111), (1298, 1110), (1309, 1098), (1329, 1099), (1346, 1093), (1356, 1101), (1377, 1105), (1402, 1099), (1452, 1087),
          (1464, 1074), (1502, 1073), (1513, 1060), (1527, 1064), (1544, 1076), (1559, 1093), (1571, 1107), (1605, 1111), (1648, 1113), (1659, 1103), (1687, 1105), (1703, 1107), (1711, 1100), (1734, 1095),
          (1759, 1093), (1789, 1081), (1804, 1070), (1812, 1046), (1826, 1016), (1838, 990), (1849, 960), (1856, 930), (1858, 905), (1853, 883), (1835, 852), (1821, 834), (1814, 804), (1796, 804), (1790, 785),
          (1775, 769), (1744, 737), (1714, 722), (1707, 713), (1662, 693), (1616, 676), (1585, 670), (1545, 655), (1515, 651), (1489, 638), (1445, 632), (1415, 629), (1394, 617), (1367, 607), (1328, 606),
          (1315, 594), (1297, 589), (1224, 586), (1209, 594), (1188, 603), (1174, 608), (1160, 623), (1142, 641), (1132, 656), (1119, 673), (1088, 701), (1051, 745), (1037, 760), (1023, 785), (994, 813),
          (925, 890), (904, 904), (866, 941), (819, 993), (813, 1003)]


def _fire(b, linie, cate, samanta, inalt=(26, 78)):
    """dry golden grass that grows up in front of something, along a line [(x, y of the root)]: long thin blades, bent to the right
    by the wind as in the painting; their roots melt into the grass that is there"""
    rng, k = np.random.default_rng(samanta), 6
    lx, ly = [p[0] for p in linie], [p[1] for p in linie]
    for cx in rng.uniform(lx[0], lx[-1], cate):
        H, L = 120, 190
        X, Y = int(cx) - 70, int(np.interp(cx, lx, ly)) - H + 16
        strat, acop, lat = np.zeros((H, L, 3), np.float32), np.zeros((H, L), np.float32), rng.uniform(3, 16)
        for _ in range(rng.integers(2, 8)):
            bx = cx + rng.normal(0, lat)
            by = float(np.interp(bx, lx, ly)) + rng.uniform(-2, 12)
            lung = rng.uniform(*inalt) * rng.choice([0.45, 0.7, 1.0], p=[0.4, 0.35, 0.25])
            plec, t = rng.normal(0.50, 0.42), np.linspace(0, 1, 14)
            px, py = bx - X + plec * lung * t ** 1.7, by - Y - lung * (t - 0.42 * abs(plec) * t ** 2.4)
            c, gros = np.zeros((H * k, L * k), np.uint8), rng.uniform(0.9, 2.1)
            for i in range(13):
                cv2.line(c, (int(px[i] * k), int(py[i] * k)), (int(px[i + 1] * k), int(py[i + 1] * k)), 255, max(1, int(round(gros * (1 - 0.75 * t[i]) * k))), cv2.LINE_AA)
            m = cv2.resize(c, (L, H), interpolation=cv2.INTER_AREA).astype(np.float32) / 255 * rng.uniform(0.55, 0.98)
            sus = np.clip((by - Y - np.arange(H)) / max(lung, 1), 0, 1)[:, None]
            m = m * np.clip(sus / 0.30, 0, 1)                                                              # no root is seen
            f = rng.uniform(0, 1) ** 1.5
            cul = (np.float32([112, 66, 34]) * (1 - f) + np.float32([226, 158, 88]) * f) * (0.60 + 0.55 * sus[:, :, None])
            strat, acop = strat * (1 - m[:, :, None]) + cul * m[:, :, None], 1 - (1 - acop) * (1 - m)
        z = b[Y:Y + H, X:X + L]
        b[Y:Y + H, X:X + L] = z * (1 - acop[:, :, None]) + strat
    return b


def pietros(im):
    """the first painting (pietros_1.png) showed a sleeping animal at first sight, with its ears and its toes. The place, the sky, the
    grey stones and the dust stay from it; the rock itself is from pietros_2.png, where it was painted once more, as stone, over a
    rough guide. By code: the join, along the rock's outline; no tail at the right; the lower ends of the rock, where the guide
    still showed, sink into shadow and grass; the red dust of the first painting runs again from under the slabs"""
    a = _f(im)
    h, w, xx, yy = _grila(a)
    n = a.copy()
    n[4:1516] = _f(Image.open(os.path.join(GEN, 'pietros_2.png')).convert('RGB').resize((2688, 1512), Image.LANCZOS))
    for (x0, x1), y0 in (((1072, 1334), 1067), ((1540, 1790), 1067)):
        m = zona(h, w, [(x0, y0), (x1, y0), (x1, y0 + 66), (x0, y0 + 66)], 5)
        t = np.clip((yy - y0 + 4) / 40, 0, 1)
        q = cv2.remap(n, xx + 9 + 34 * t, y0 - 8 - 0.45 * (yy - y0), cv2.INTER_LINEAR, borderMode=cv2.BORDER_REFLECT)
        q = q * (1 - 0.86 * t ** 0.8)[:, :, None] + np.float32([30, 22, 18]) * (0.80 * t ** 0.8)[:, :, None]
        fir = cv2.GaussianBlur(np.random.default_rng(x0).normal(0, 1, (h, w)).astype(np.float32), (0, 0), 1.3)
        n = n * (1 - m) + q * (1 + 0.10 * fir / fir.std())[:, :, None] * m
    # pale blots on its neck, like flowers: the grain of another face of the stone
    n = petic(n, n.copy(), [(1098, 838), (1120, 824), (1160, 826), (1182, 850), (1176, 880), (1140, 890), (1104, 878)], 336, 16, 7.0, 12.0)
    m = zona(h, w, CONTUR, 0.9)
    ureche = zona(h, w, [(852, 962), (850, 905), (868, 866), (902, 850), (944, 858), (952, 880), (920, 900), (880, 936)], 3.0)                     # where the far ear stood
    b = petic(a.copy(), a, [(1790, 1084), (1806, 1036), (1828, 1004), (1842, 976), (1852, 946), (1854, 880), (1876, 890), (1892, 930), (1898, 980), (1892, 1016), (1866, 1042),
                            (1832, 1066), (1806, 1088)], 74, 6, 4.0)                                                                             # and the tail
    b = b * (1 - ureche) + n * ureche
    b = b * (1 - m) + n * m
    b = b * (1 - 0.42 * zona(h, w, [(1770, 1080), (1808, 1030), (1846, 960), (1870, 960), (1872, 1010), (1846, 1050), (1800, 1092)], 12) * (1 - m))
    # the dust: what is paler than both its sides, in the four streams of the first painting; and its heap
    l = a @ LUM
    lat5, r = cv2.GaussianBlur(l, (0, 0), 5), np.zeros((h, w), np.float32)
    for x, y0, y1, lat in ((1177, 904, 1042, 13), (1298, 908, 1078, 13), (1416, 806, 1078, 17), (1604, 764, 962, 20)):
        z = np.exp(-((xx - x) / lat) ** 4) * np.clip((yy - y0) / 16, 0, 1) * np.clip((y1 - yy) / 26, 0, 1)
        r = np.maximum(r, z * np.clip((l - np.minimum(np.roll(lat5, int(2.1 * lat), 1), np.roll(lat5, -int(2.1 * lat), 1)) + 3) / 34, 0, 1))
    r = np.clip(r * 1.05, 0, 0.92)[:, :, None]
    b = b * (1 - r) + np.float32([216, 126, 92]) * np.clip(0.78 + 0.5 * (l - 70) / 90, 0.72, 1.12)[:, :, None] * r
    g = zona(h, w, [(1318, 1096), (1346, 1080), (1386, 1066), (1412, 1058), (1440, 1064), (1476, 1082), (1496, 1096), (1470, 1106), (1400, 1112), (1340, 1108)], 5)
    b = b * (1 - g) + a * g
    # the painting's own grass comes a little higher over the feet, then a few long blades before them
    for (x0, x1), dx, dy in (((1084, 1330), 330, 30), ((1548, 1790), -300, 26)):
        q = cv2.remap(a, xx + dx, yy + dy, cv2.INTER_LINEAR, borderMode=cv2.BORDER_REFLECT)
        lin = np.interp(xx[0], [x0, x0 + 60, x1 - 60, x1], [1106, 1096, 1096, 1104]) + 7 * np.sin(xx[0] / 17) + 5 * np.sin(xx[0] / 7.3)
        k = np.clip((yy - lin[None, :]) / 12, 0, 1) * np.clip((xx - x0) / 20, 0, 1) * np.clip((x1 - xx) / 20, 0, 1) * np.clip((1126 - yy) / 10, 0, 1)
        b = b * (1 - k[:, :, None]) + q * k[:, :, None]
    b = _fire(b, [(1090, 1112), (1150, 1114), (1240, 1116), (1330, 1110)], 30, 21)
    b = _fire(b, [(1546, 1096), (1590, 1108), (1650, 1112), (1730, 1106), (1800, 1088)], 30, 22)
    b = _fire(b, [(950, 1102), (1010, 1104), (1086, 1108)], 10, 23, (18, 46))
    return _im(b)


# ------------------------------------------------------------------------------------------------------ the orc hunters
def vanatori_vechi(im):
    """the picture of 24 December, with a common orc in the hunter's place"""
    return _im(ton(_f(im), 0.83, 1.02))


def vanatori(im):
    """the same picture with the orcs' own hunter at the fire (vanatori_2.png: vanatori_1.png edited inside a mask): only the place
    where he sits is taken from the edit, everything else is the old picture to the last pixel; then the same opened shadows"""
    e = Image.open(os.path.join(GEN, 'vanatori_2.png'))
    return vanatori_vechi(compune(im.convert('RGB'), e, prag=7, creste=12, pana=5, minim=1500, doar=[(790, 240, 1390, 990)])[0])


INTALNIRI = {'lup_ceata': lup_ceata, 'salamazdra': salamazdra, 'pietros': pietros, 'vanatori': vanatori, 'vanatori_vechi': vanatori_vechi}


# ------------------------------------------------------------------------------------------------------------ the sheet
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(AICI)))
FONTURI = os.path.join(ROOT, 'Assets', 'Fonts')
# the new one, its title, what is seen; the one beside it, already in the game
PERECHI = [
    ('lup_ceata', 'Ochi în ceață', 'Întâi vezi ochii. Din lupi, doar cât lasă ceața.', 'lupi', 'O haită de lupi'),
    ('scorburar', 'Un buștean în potecă', 'De departe, un buștean. Apoi scoarța are o sprânceană și un ochi.', 'mistret', 'Un mistreț în drum'),
    ('salamazdra', 'Bule în șanț', 'Bule într-un singur loc. În spatele lor, doi ochi și un spate lat.', 'caruta', 'O căruță răsturnată'),
    ('pietros', 'Stânca de pe podiș', 'O stâncă roșie, din care curge praf. Apoi îi vezi fruntea și picioarele.', 'calator', 'Un călător'),
    ('vanatori', 'Fum printre copaci', 'În locul orcului de rând stă acum vânătorul orcilor.', 'bariera_pod_piatra', 'Garnizoana de la pod'),
]
# two of them in the panel of the road, drawn outside the Editor by the game's own code (ramuri/ajutoare/ecran_D1)
PANOURI = [('scorburar', 'Bușteanul, în panoul lui'), ('lup_ceata', 'Lupii de ceață, în panoul lor')]


def plansa():
    W, H, D = 920, 431, 26                                   # a strip, on two columns
    lat = 2 * W + 3 * D
    pw, ph = W, round(W * 905 / 1660)                        # the panel, without the map round it
    fu = lambda n, m: ImageFont.truetype(os.path.join(FONTURI, *n), m)
    f_mare, f_titlu = fu(('Cinzel', 'Cinzel.ttf'), 46), fu(('Cinzel', 'Cinzel.ttf'), 27)
    f_text, f_sub = fu(('Alegreya', 'Alegreya.ttf'), 25), fu(('Alegreya', 'Alegreya.ttf'), 26)
    aur, crem, stins = (255, 214, 128), (242, 230, 204), (168, 160, 146)
    pas = H + 92
    s = Image.new('RGB', (lat, 150 + pas * len(PERECHI) + 76 + ph + 62), (24, 22, 20))
    d = ImageDraw.Draw(s)
    d.text((D, 66), 'Fiarele pe drum', font=f_mare, fill=aur, anchor='ls')
    d.text((D, 108), 'În stânga, imaginile noi. În dreapta, câte una din cele care sunt deja în joc.', font=f_sub, fill=crem, anchor='ls')
    y = 140
    fasie = lambda n: Image.open(os.path.join(AICI, n + '.png')).convert('RGB').resize((W, H), Image.LANCZOS)
    for nou, titlu, text, vechi, titlu2 in PERECHI:
        s.paste(fasie(nou), (D, y))
        s.paste(fasie(vechi), (2 * D + W, y))
        d.text((D + 2, y + H + 32), titlu, font=f_titlu, fill=aur, anchor='ls')
        d.text((D + 2, y + H + 63), text, font=f_text, fill=crem, anchor='ls')
        d.text((2 * D + W + 2, y + H + 32), titlu2, font=f_titlu, fill=stins, anchor='ls')
        d.text((2 * D + W + 2, y + H + 63), 'în joc', font=f_text, fill=stins, anchor='ls')
        y += pas
    d.text((D, y + 44), 'Cum arată în joc, cu vorbele lor', font=f_titlu, fill=aur, anchor='ls')
    d.text((lat - D, y + 44), 'schiță, nu captură', font=f_text, fill=stins, anchor='rs')
    y += 62
    for i, (n, titlu) in enumerate(PANOURI):
        p = Image.open(os.path.join(ROOT, '_teste', 'revizie', 'runda2', 'ramuri', 'schite', 'INTALNIRI_ev_' + n + '.png')).convert('RGB')
        s.paste(p.crop((130, 160, 1790, 1065)).resize((pw, ph), Image.LANCZOS), (D + i * (W + D), y))
        d.text((D + i * (W + D) + 2, y + ph + 32), titlu, font=f_text, fill=crem, anchor='ls')
    cale = os.path.join(AICI, 'planse', 'fiarele_pe_drum.jpg')
    s.save(cale, quality=92, subsampling=0)
    return cale, s.size


if __name__ == '__main__':
    print(*plansa())
