"""The orcs' garrison at the stone bridge, by night, and the same place once the barrier has fallen: the night of
bariera_pod_piatra and of pod_liber. Two edits were paid for (README.md, „Garnizoana, noaptea”), all the rest is done here.

    python -I -X utf8 Surse/Revizie25dec/evenimente/noaptea_podului.py [--verifica <folder>]

What it starts from, in generate/:
- pod_noapte_1_fara_zdrobitor.png   the day's painting without the crusher: where he stood, the palisade's gate, shut; the fire
                                    small. Outside the mask nothing moved (0.00 px);
- pod_noapte_2.png                  that picture painted at night by the model. It lies over the day within a fifth of a pixel;
- ../locuri/generate/pod_liber_1.png   the day of the broken barrier.

What it does:
1. takes away the bar the model put on our side of the gate (it is barred from inside: „cineva trage bârna de la poartă”);
2. finds the fire's light: where the night is warmer than its day, near the fire. That light stays as it was painted; all the
   rest goes under the moon of the game's nights: darker, colder, the hues nearer to grey, the leaves still a dull rust;
3. gives the banners a little of their red back, closes the light lines between the logs (by day the sky is seen through them),
   puts a few stars where the clouds part and a few sparks over the fire, which the panel's box hides;
4. the broken barrier: the gate goes into its day too, behind the woodpile and the stakes („Poarta palisadei e închisă”). Then the
   same night: where the two days show the same things, the very pixels of the garrison's night; where they do not, or where the
   fire shone, the day through what the moon did to the garrison's (learned from the pair, place by place), with no fire.

It writes, beside this file, each in the two sizes of the others (1280x600, and 1920x1080 as <name>_16x9.png):
bariera_pod_piatra_noapte, pod_liber_noapte, pod_liber_poarta (the day of the broken barrier, with the gate; the rest of it is
pod_liber.png, to the last pixel), and ../locuri/pod_liber_poarta.png, the same for the place's card (800x450).
--verifica: also the masks and the pictures at full size.

The polygons are in pixels of the 1920x1080 picture; those of the gate in the broken barrier's day, of the 2720x1530 one.
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
GEN = os.path.join(AICI, 'generate')
LUM = np.float32([0.2126, 0.7152, 0.0722])
GRI = np.float32([0.299, 0.587, 0.114])
W, H = 2720, 1530
S = W / 1920
FOC = (2002, 965)                                   # the fire, in the big picture
LUNA = np.float32([0.66, 1.0, 1.44])                # the moon's colour on what it falls on
LUNA /= (LUNA * LUM).sum()

yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)


# ---------------------------------------------------------------- small tools

def citeste(*cale):
    return np.asarray(Image.open(os.path.join(*cale)).convert('RGB')).astype(np.float32)


def lin(c):
    c = c.astype(np.float32) / 255
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).astype(np.float32)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * np.power(c, 1 / 2.4) - 0.055).astype(np.float32)


def trepte(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def G(x, s):
    return cv2.GaussianBlur(x.astype(np.float32), (0, 0), s)


def poli(ps, moale=0.0, k=S):
    """The polygons, 0..1, with a soft edge (their points times k)."""
    m = np.zeros((H, W), np.uint8)
    for p in ps:
        cv2.fillPoly(m, [np.int32(np.round(np.float32(p) * k * 8))], 255, cv2.LINE_AA, 3)
    m = m.astype(np.float32) / 255
    return G(m, moale) if moale else m


def scrie(o, nume, sus):
    """o (sRGB 0..1, 2720x1530) in the two sizes the game's pictures have; sus = the first row of the strip. A grain of half a
    step keeps the dark sky from showing bands."""
    rng = np.random.default_rng(3)
    for coada, marime, cutie in (('_16x9', (1920, 1080), (0, 0, W, H)), ('', (1280, 600), (0, sus, W, sus + W * 600 / 1280))):
        c = [np.asarray(Image.fromarray(o[..., i] * 255, 'F').resize(marime, Image.LANCZOS, box=cutie)) for i in range(3)]
        a = np.dstack(c) + (rng.random((marime[1], marime[0], 1)) - rng.random((marime[1], marime[0], 1))) * 0.5
        Image.fromarray(np.clip(a + 0.5, 0, 255).astype(np.uint8)).save(os.path.join(AICI, nume + coada + '.png'))
        print(nume + coada + '.png', marime)


# ---------------------------------------------------------------- 1. the day without the crusher, without the bar

def fara_barna(g):
    o = g.copy()

    def pune(de, la, m, ca):
        """The piece `de` of the picture over the place `la`, soft at its edge, in the light of the box `ca`."""
        s = g[de[1]:de[3], de[0]:de[2]]
        s = cv2.resize(s, (la[2] - la[0], la[3] - la[1]), interpolation=cv2.INTER_CUBIC)
        r, t = g[ca[1]:ca[3], ca[0]:ca[2]].reshape(-1, 3), s.reshape(-1, 3)
        s = (s - t.mean(0)) * np.clip(r.std(0) / np.maximum(t.std(0), 1), 0.7, 1.3) + r.mean(0)
        a = np.zeros(s.shape[:2], np.float32)
        a[m:-m, m:-m] = 1
        a = G(a, m * 0.55)[..., None]
        o[la[1]:la[3], la[0]:la[2]] = o[la[1]:la[3], la[0]:la[2]] * (1 - a) + s * a

    # the beams, from the upper ones of the same leaves; then the brackets' ends, from the logs beside them
    pune((1944, 571, 2023, 603), (1944, 729, 2023, 768), 3, (1900, 731, 1956, 766))
    pune((2023, 570, 2116, 602), (2023, 731, 2116, 769), 4, (2098, 733, 2160, 766))
    pune((2008, 571, 2042, 603), (2008, 730, 2042, 768), 4, (1985, 733, 2010, 766))
    pune((1973, 690, 1994, 712), (1973, 714, 1994, 734), 3, (1970, 695, 1994, 714))
    pune((2054, 690, 2076, 712), (2054, 713, 2076, 734), 3, (2054, 695, 2076, 713))
    pune((1936, 765, 1957, 783), (1974, 765, 1995, 783), 3, (1966, 768, 1978, 790))
    pune((2086, 765, 2107, 783), (2054, 765, 2075, 783), 3, (2053, 783, 2062, 800))
    return np.clip(np.floor(np.clip(o, 0, 255)), 0, 255)


# ---------------------------------------------------------------- 2. the moon and the fire

def la_luna(x, k, stins, g):
    """The colours of x (linear) under the moon: k of their light, their hues nearer to grey, then the moon's own colour."""
    y = np.maximum((x * LUM).sum(-1, keepdims=True), 1e-5)
    c = np.power(np.maximum(x / y, 0.02), 1 - stins) * LUNA
    return k * np.power(y, g) * c / np.maximum((c * LUM).sum(-1, keepdims=True), 1e-4)


def lumina_focului(zi, noapte):
    """0..1: how much of each place is the fire's (warmer at night than by day, and near it); and how far from it one is."""
    a, b = G(zi, 3), G(noapte, 3)
    cald = np.log((b[..., 0] + 0.004) / (b[..., 2] + 0.004)) - np.log((a[..., 0] + 0.004) / (a[..., 2] + 0.004))
    d = np.sqrt((xx - FOC[0]) ** 2 + ((yy - FOC[1]) / np.where(yy < FOC[1], 0.85, 0.60)) ** 2)
    f = trepte(G(cald, 1.5), -0.50, 0.05) * (1 - trepte(d, 230, 760))
    f = np.maximum(f, 0.34 * (1 - trepte(d, 200, 620)))     # a little of it on everything near, so that the faces are read
    return np.maximum(f, 1 - trepte(d, 60, 210)), d


def rosul(x, zona):
    """The orcs' red cloth, in a zone."""
    return (trepte(G(x[..., 0] / np.maximum(x[..., 1], 1e-3), 1.2), 2.2, 3.4) * zona)[..., None]


def rosturi(x8, zona):
    """The light lines between the logs of a wall."""
    v = cv2.morphologyEx(x8 @ GRI, cv2.MORPH_TOPHAT, cv2.getStructuringElement(cv2.MORPH_RECT, (13, 1)))
    v = cv2.dilate(cv2.erode(v, np.ones((7, 1), np.uint8)), np.ones((11, 3), np.uint8))
    return (trepte(G(v, 0.7), 14, 40) * zona)[..., None]


def stele(zi8, noapte, cate=30):
    """A few small stars where the clouds part, none on a leaf, a trunk or a hill."""
    rng = np.random.default_rng(11)
    cer = poli([[(0, 0), (1920, 0), (1920, 38), (1800, 62), (1705, 82), (1690, 30), (1400, 20), (1365, 118), (1200, 128), (1100, 134), (1000, 158),
                 (900, 188), (840, 196), (745, 190), (640, 184), (540, 158), (440, 138), (370, 134), (200, 138), (105, 120), (0, 120)]]) > 0.5
    mare = zi8.max(-1)
    liber = cv2.dilate((((mare - zi8.min(-1)) / np.maximum(mare, 1) > 0.2) | (mare < 60)).astype(np.uint8), np.ones((15, 15), np.uint8)) == 0
    gol = G((noapte * LUM).sum(-1), 3)
    q = np.percentile(gol[cer & liber], [55, 97])
    loc = trepte(gol, q[0], q[1]) * (cer & liber)
    ys, xs = np.nonzero(loc > 0.05)
    p = loc[ys, xs].astype(np.float64) ** 1.3
    p /= p.sum()
    o, pus = np.zeros((H, W), np.float32), []
    while len(pus) < cate:
        i = rng.choice(len(ys), p=p)
        y, x = ys[i] + rng.random(), xs[i] + rng.random()
        if any((y - a) ** 2 + (x - b) ** 2 < 38 ** 2 for a, b in pus):
            continue
        pus.append((y, x))
        m = rng.random() ** 2.4
        r, tare = 0.80 + 0.42 * m, 0.13 + 0.75 * m
        Y, X = np.mgrid[int(y) - 6:int(y) + 7, int(x) - 6:int(x) + 7]
        ok = (Y >= 0) & (Y < H) & (X >= 0) & (X < W)
        o[Y[ok], X[ok]] += (tare * np.exp(-((Y - y) ** 2 + (X - x) ** 2) / (2 * r * r)))[ok]
    return o[..., None] * np.float32([0.80, 0.92, 1.10])


def scantei():
    o = np.zeros((H, W), np.float32)
    for x, y, r, tare in [(1403, 641, 1.5, .55), (1424, 628, 1.3, .42), (1392, 622, 1.1, .30), (1436, 603, 1.2, .34), (1415, 590, 1.0, .26),
                          (1447, 571, 1.0, .20), (1429, 552, 0.9, .14)]:
        x, y = x * S, y * S
        Y, X = np.mgrid[int(y) - 8:int(y) + 9, int(x) - 8:int(x) + 9]
        o[Y, X] += tare * np.exp(-(((Y - y) / 1.35) ** 2 + (X - x) ** 2) / (2 * r * r))
    return o[..., None] * np.float32([1.0, 0.33, 0.06])


# ---------------------------------------------------------------- 3. the garrison

K_LUNA = (0.68, 0.46, 1.05)                          # how much light is left under the moon, how grey the hues, the slope


def garnizoana(zi8, noapte):
    zi = lin(zi8)
    f, d = lumina_focului(zi, noapte)
    f = f[..., None]
    luna = la_luna(noapte, *K_LUNA)
    y_n, y_z = (noapte * LUM).sum(-1, keepdims=True), np.maximum((zi * LUM).sum(-1, keepdims=True), 1e-4)
    st = 0.55 * rosul(zi, np.maximum(poli([[(690, 190), (812, 175), (812, 470), (690, 470)]]), poli([[(1180, 245), (1290, 235), (1290, 450), (1180, 450)]])))
    luna = luna * (1 - st) + la_luna(zi * (0.30 * y_n / y_z + 0.05), 0.85, 0.22, 1.0) * st
    r = rosturi(zi8, poli([[(1255, 402), (1535, 402), (1535, 560), (1480, 600), (1448, 612), (1448, 668), (1340, 668), (1335, 560), (1255, 440)]]))
    foc = noapte * (0.98 * (1 - 0.22 * trepte(d, 150, 600)))[..., None]
    o = luna * (1 - 0.5 * r) * (1 - f) + foc * (1 - 0.35 * r) * f
    return o + stele(zi8, noapte) + scantei(), f[..., 0]


# ---------------------------------------------------------------- 4. the broken barrier

def peste_liber(zi8, liber8):
    """The affine that takes the garrison's day over the broken barrier's, by what did not change (the bridge, the river, the hills)."""
    g = [cv2.cvtColor(x.astype(np.uint8), cv2.COLOR_RGB2GRAY).astype(np.float32) for x in (zi8, liber8)]
    m = np.full((H, W), 255, np.uint8)
    m[240:1230, 960:2600] = 0
    a = np.eye(2, 3, dtype=np.float32)
    _, a = cv2.findTransformECC(g[0], g[1], a, cv2.MOTION_AFFINE, (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 200, 1e-6), m, 5)
    return lambda x, fel=cv2.INTER_LANCZOS4: cv2.warpAffine(x, a, (W, H), flags=fel, borderMode=cv2.BORDER_REFLECT)


def cu_poarta(liber8, zi_l):
    """The gate in the wall of the broken barrier's day (zi_l = the garrison's day over it), behind what stands before it."""
    unde = poli([[(1865, 790), (1864, 468), (2228, 436), (2228, 660), (2204, 684), (2181, 712), (2176, 850), (2050, 850), (2050, 900), (1900, 900), (1888, 830)]], 2.5, 1)
    fata = poli([[(1932, 761), (1941, 764), (1962, 798), (1992, 850), (2010, 892), (1995, 896), (1974, 850), (1950, 806)],         # the crossed poles
                 [(2006, 767), (2000, 779), (1966, 816), (1946, 836), (1926, 878), (1910, 880), (1934, 838), (1960, 800), (1990, 772)],
                 [(1920, 794), (2052, 793), (2056, 910), (1910, 910)],                                                             # the woodpile
                 [(2055, 743), (2069, 752), (2097, 785), (2137, 828), (2120, 845), (2095, 832), (2074, 791), (2063, 770)],         # the stakes
                 [(2109, 727), (2125, 738), (2152, 772), (2199, 826), (2180, 845), (2150, 816), (2119, 776), (2113, 750)],
                 [(2111, 799), (2139, 768), (2152, 758), (2152, 768), (2129, 801), (2115, 806)],
                 [(2158, 783), (2171, 765), (2185, 757), (2185, 776), (2179, 798), (2168, 801)],
                 [(2176, 740), (2191, 752), (2216, 782), (2250, 818), (2235, 838), (2204, 811), (2189, 786), (2181, 762)],
                 [(2212, 791), (2227, 768), (2246, 751), (2241, 771), (2226, 801)],
                 [(2050, 806), (2060, 798), (2075, 806), (2100, 822), (2240, 822), (2240, 960), (2050, 960)],
                 [(1840, 835), (1850, 832), (1912, 882), (1990, 935), (1985, 942), (1900, 893), (1866, 862)]], 0.9, 1)              # the tent's pole
    unde = unde * (1 - fata)
    unde[unde < 0.004] = 0
    z = (unde > 0.5) & (yy > 610) & (yy < 740)
    k = 0.5 + 0.5 * np.median(liber8[z], 0) / np.median(zi_l[z], 0)                       # half way to the light of that wall
    o = liber8 * (1 - unde[..., None]) + np.clip(zi_l * k, 0, 255) * unde[..., None]
    return np.floor(np.clip(o + 0.5, 0, 255))


def rupta(zi8, noapte, f, final, liber8):
    """The night of the broken barrier (liber8 = its day, with the gate); final = the garrison's night as it came out."""
    e = 1e-4
    la = peste_liber(zi8, liber8)
    zi, liber = lin(zi8), lin(liber8)
    # what the moon did to the day, where the fire does not reach: to its light (a line), to its hues (a small table), and how much
    # more or less in each place, carried on under the fire's light too
    luna = la_luna(noapte, *K_LUNA)
    yz, yn = np.maximum((zi * LUM).sum(-1), e), np.maximum((luna * LUM).sum(-1), e)
    lz, ln = np.log(yz), np.log(yn)
    aici = (yy > 330 * S) & (yy < 1000 * S) & (xx > 560 * S) & (f < 0.03)
    b, a = np.polyfit(lz[aici][::37], ln[aici][::37], 1)
    cz, cn = np.log(np.maximum(zi / yz[..., None], 0.02))[aici][::37], np.log(np.maximum(luna / yn[..., None], 0.02))[aici][::37]
    K = np.linalg.lstsq(np.c_[cz, np.ones(len(cz))], cn, rcond=None)[0]
    r, g = ln - (a + b * lz), (1 - trepte(f, 0.0, 0.06)) * (yy > 215 * S)
    q = (G(r * g, 70 * S) + 0.02 * np.median(r[aici])) / (G(g, 70 * S) + 0.02)

    y = np.maximum((liber * LUM).sum(-1), e)
    c = np.log(np.maximum(liber / y[..., None], 0.02))
    c = np.exp(c @ K[:3] + K[3])
    c /= np.maximum((c * LUM).sum(-1, keepdims=True), e)
    cod = np.exp(a + b * np.log(y) + la(q.astype(np.float32), cv2.INTER_LINEAR))[..., None] * c.astype(np.float32)

    # where the two days are not the same, or the fire shone
    nl, fl, zl = np.clip(la(final), 0, 1), np.clip(la(f, cv2.INTER_LINEAR), 0, 1), np.clip(la(zi8), 0, 255)
    dif = G(cv2.dilate(np.abs(G(liber8, 2.5) - G(zl, 2.5)).max(-1), np.ones((9, 9))), 4)
    zone = np.maximum.reduce([
        poli([[(676, 150), (830, 150), (830, 520), (676, 520)]]), poli([[(1165, 215), (1305, 215), (1305, 460), (1165, 460)]]),      # the banners
        poli([[(755, 470), (1015, 440), (1015, 315), (1700, 315), (1705, 170), (1560, 170), (1560, 315), (1840, 420), (1840, 790), (1590, 815),
               (1300, 815), (1000, 800), (790, 780), (740, 720)]]),                                                                   # the barrier, the camp
        poli([[(1130, 825), (1490, 825), (1490, 970), (1130, 970)]])])                                                                # the banner in the mud
    altul = np.maximum(trepte(dif, 9, 20) * G(zone, 4), trepte(G(cv2.dilate(fl, np.ones((15, 15))), 6), 0.02, 0.12))
    altul = np.maximum(altul, poli([[(1575, 175), (1700, 175), (1700, 335), (1575, 335)]], 14))                                       # the day's thick smoke

    # the banner in the mud keeps a little red; no light between the logs; the wall as dark as the garrison's, not darker
    st = 0.55 * rosul(liber, poli([[(1140, 835), (1480, 835), (1480, 960), (1140, 960)]], 3))
    yc = (cod * LUM).sum(-1, keepdims=True)
    cod = cod * (1 - st) + la_luna(liber * (yc / np.maximum((liber * LUM).sum(-1, keepdims=True), 1e-4)), 1.15, 0.22, 1.0) * st
    cod = cod * (1 - 0.5 * rosturi(liber8, poli([[(1030, 402), (1690, 402), (1690, 520), (1560, 540), (1430, 540), (1345, 540), (1260, 560), (1130, 500), (1030, 560)]], 2)))
    cod = cod * (1.12 + 0.62 * poli([[(1012, 330), (1700, 330), (1700, 560), (1600, 600), (1345, 640), (1330, 600), (1010, 640)]], 16)[..., None])

    # at the border the two agree: what is left between them is carried a little way in
    langa = (1 - trepte(altul, 0.0, 0.05)) * (1 - trepte(cv2.dilate(fl, np.ones((41, 41))), 0.0, 0.02))
    dl = np.clip(np.log(np.maximum(nl, 3e-4)) - np.log(np.maximum(cod, 3e-4)), -0.8, 0.8)
    cod = cod * np.exp(G(dl * langa[..., None], 30 * S) / (G(langa, 30 * S)[..., None] + 0.06))
    return nl * (1 - altul[..., None]) + cod * altul[..., None], altul


def main():
    zi8 = fara_barna(citeste(GEN, 'pod_noapte_1_fara_zdrobitor.png'))
    noapte = lin(citeste(GEN, 'pod_noapte_2.png'))
    liber8 = citeste(AICI, '..', 'locuri', 'generate', 'pod_liber_1.png')
    final, f = garnizoana(zi8, noapte)
    final = np.clip(final, 0, 1)
    poarta8 = cu_poarta(liber8, np.clip(peste_liber(zi8, liber8)(zi8), 0, 255))
    ruptura, altul = rupta(zi8, noapte, f, final, poarta8)
    # the strips: the rows of the day's own (pregateste.py, EVENIMENTE), the garrison's brought to this size of the picture
    scrie(srgb(final), 'bariera_pod_piatra_noapte', 125 * W / 2688 - (1520 * W / 2688 - H) / 2)
    scrie(srgb(ruptura), 'pod_liber_noapte', 125)
    for coada, marime, cutie in (('_16x9', (1920, 1080), (0, 0, W, H)), ('', (1280, 600), (0, 125, W, 1400))):   # by day: as pregateste.py does it
        Image.fromarray(poarta8.astype(np.uint8)).crop(cutie).resize(marime, Image.LANCZOS).save(os.path.join(AICI, 'pod_liber_poarta' + coada + '.png'))
        print('pod_liber_poarta' + coada + '.png', marime)
    Image.fromarray(poarta8.astype(np.uint8)).resize((800, 450), Image.LANCZOS).save(os.path.join(AICI, '..', 'locuri', 'pod_liber_poarta.png'))
    print('../locuri/pod_liber_poarta.png (800, 450)')
    if '--verifica' in sys.argv:
        d = sys.argv[sys.argv.index('--verifica') + 1]
        os.makedirs(d, exist_ok=True)
        for nume, x in (('foc', f), ('altul', altul)):
            Image.fromarray((np.clip(x, 0, 1) * 255).astype(np.uint8)).save(os.path.join(d, nume + '.png'))
        for nume, x in (('garnizoana', srgb(final)), ('rupta', srgb(ruptura)), ('zi', zi8 / 255), ('poarta', poarta8 / 255)):
            Image.fromarray((np.clip(x, 0, 1) * 255 + 0.5).astype(np.uint8)).save(os.path.join(d, nume + '.png'))


if __name__ == '__main__':
    main()
