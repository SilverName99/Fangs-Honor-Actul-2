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
from finisaje import LUM, _din, _f, _im, compune, nori, petic, ploaie, ton, zona  # noqa: E402
from stanca import stanca  # noqa: E402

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
    l = a @ LUM
    dif = (l - cv2.GaussianBlur(l, (0, 0), 70))[:, :, None]                     # only the light: the fog keeps its one grey
    for cx, cy, rx, ry, k in ((880, 640, 330, 330, 0.24), (1720, 640, 300, 320, 0.60)):
        a = a + dif * k * np.exp(-(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2) ** 2)[:, :, None]
    # the right one's coat was painted a shade greener than the fog it stands in
    m = 0.75 * np.exp(-(((xx - 1760) / 330) ** 2 + ((yy - 680) / 330) ** 2) ** 2)[:, :, None]
    l = (a @ LUM)[:, :, None]
    ceata = cv2.GaussianBlur(a, (0, 0), 60) - (cv2.GaussianBlur(a @ LUM, (0, 0), 60))[:, :, None]
    a = a * (1 - m) + (l + 0.35 * (a - l) + 0.65 * ceata) * m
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


# ---------------------------------------------------------------------------------------------------- the log in the path
# the good mushroom on the log's back
CIUPERCA = [(997, 735), (1002, 727), (1012, 718), (1022, 710), (1032, 704), (1042, 700), (1053, 698.5), (1064, 699), (1074, 702), (1084, 707), (1094, 714), (1102, 721), (1109, 730), (1104, 733.5), (1096, 737),
            (1086, 739.5), (1074, 741), (1063.5, 742), (1064, 748), (1065.5, 754), (1069, 760), (1062, 764), (1048, 764), (1038, 760), (1042, 752), (1043.5, 742), (1034, 742), (1020, 741), (1008, 739.5), (1000, 737.5)]


def scorburar(im):
    """two things on the log's back were half one thing and half another. The tuft of bark that ended in a mushroom's foot: only bark,
    with moss in its shade. The mushroom whose cap had the torn edge of a dry leaf: in its place the good one beside it, turned
    and a little smaller"""
    a = _f(im)
    h, w = a.shape[:2]
    b = petic(a.copy(), a, [(1184, 716), (1212, 712), (1214, 741), (1204, 743), (1190, 740), (1184, 732)], -33, -3, 2.0, 9.0)
    b = petic(b, a, [(1206, 713), (1222, 709), (1242, 709), (1243, 720), (1234, 728), (1224, 736), (1218, 742), (1206, 743)], -56, -2, 2.0, 9.0)
    um = zona(h, w, [(1176, 710.5), (1190, 708.4), (1204, 708.6), (1216, 706.8), (1230, 705.0), (1242, 706.4), (1260, 703.5), (1259, 712), (1246, 721), (1230, 726.5), (1210, 728.5), (1194, 727), (1182, 720)], 2.0) * 0.80
    b = b * (1 - um) + np.float32([16, 11, 7]) * um
    for dx, dy, p in ((62, 22, [(651, 766), (662, 752), (674, 742), (684, 736.5), (700, 731), (714, 728.5), (728, 729), (740, 733), (751, 738), (742, 746), (732, 752), (712, 758), (694, 764), (676, 768)]),
                      (34, 2, [(702, 748), (736, 744), (750, 739), (752, 744), (736, 754), (730, 762), (730, 778), (706, 783), (698, 768)]),
                      (4, 13, [(645, 777), (651, 766), (660, 767), (676, 768), (694, 765), (700, 780), (662, 781)])):
        b = petic(b, a, p, dx, dy, 1.6, 10.0)                                                                    # moss
    t = np.radians(15.8)
    r = 0.92 * np.float32([[np.cos(t), np.sin(t)], [-np.sin(t), np.cos(t)]])
    m = zona(h, w, CIUPERCA, 0.6) * np.clip((764 - np.arange(h, dtype=np.float32)[:, None, None]) / 9, 0, 1)            # its foot is lost in the moss
    q = cv2.warpAffine(np.dstack([a * m, m]), np.hstack([r, (np.float32([701, 754]) - r @ np.float32([1053, 732]))[:, None]]).astype(np.float32), (w, h), flags=cv2.INTER_CUBIC)
    m = np.clip(q[:, :, 3:], 0, 1)
    um = cv2.GaussianBlur(np.roll(m[:, :, 0], (7, 3), (0, 1)), (0, 0), 4)[:, :, None] * (1 - m) * 0.38
    return _im(b * (1 - um) * (1 - m) + np.clip(q[:, :, :3], 0, 255) * np.float32([0.97, 0.95, 0.93]))


# ------------------------------------------------------------------------------------------------------ the orc hunters
def vanatori_vechi(im):
    """the picture of 24 December, with a common orc in the hunter's place"""
    return _im(ton(_f(im), 0.83, 1.02))


def _craca(a):
    """the branch with the hares passed right behind the nose of the wolf hood and seemed to grow out of it: now it grows out of the
    dark trunk behind. Where it was: the mist of the gap between the trees, and the trunk's own bark; the lit rim of the nose, the
    teeth and the fur are not touched"""
    h, w = a.shape[:2]
    b, z = a.copy(), np.s_[380:530, 1180:1300]
    c, (yy, xx) = a[z], np.mgrid[z].astype(np.float32)
    loc = lambda p, moale: zona(h, w, p, moale)[z][:, :, 0]
    gol = np.maximum.reduce([
        loc([(1203, 386), (1231, 386), (1229.5, 426), (1224, 426), (1222, 415), (1221, 402), (1213, 402), (1210, 408), (1210, 420), (1204, 417)], 0.8),
        loc([(1194, 468), (1200, 461), (1205, 463), (1201, 473), (1198, 481), (1194, 480)], 0.8), loc([(1222, 495), (1226, 491), (1224.5, 522), (1222, 516)], 0.8)])
    trunchi = np.maximum(loc([(1236, 384), (1256, 384), (1255, 392), (1246, 402), (1239, 412), (1234, 421), (1234, 400)], 0.8),
                         loc([(1266, 436), (1276, 424), (1276, 524), (1230, 524), (1232, 498), (1242, 474), (1254, 454)], 0.8))
    ceata, scoarta = _din(c, (gol > 0.9).astype(np.float32), 7), cv2.GaussianBlur(_din(c, (trunchi > 0.9).astype(np.float32), 9), (0, 0), 5)
    rng = np.random.default_rng(4)
    fir, dungi = cv2.GaussianBlur(rng.normal(0, 1, xx.shape).astype(np.float32), (0, 0), 1.6), cv2.GaussianBlur(rng.normal(0, 1, xx.shape).astype(np.float32), (3, 41), sigmaX=1.6, sigmaY=9)
    fir, dungi = fir / fir.std(), dungi / dungi.std()
    t = np.clip((xx - np.interp(yy, [380, 400, 420, 440, 465, 490, 510, 530], [1233, 1232, 1231, 1230, 1228.2, 1226.5, 1225, 1223]) - 0.6 * dungi) / 2.6 + 0.5, 0, 1)[:, :, None]   # the trunk's edge
    q = ceata * (1 + 0.020 * fir + 0.030 * dungi)[:, :, None] * (1 - t) + scoarta * (1 + 0.030 * fir + 0.022 * dungi)[:, :, None] * t
    # the place of the limb and of its stub, up to the middle of the trunk
    m = loc([(1221.5, 401), (1214, 402), (1210, 410), (1210.5, 421), (1214, 424.5), (1220, 428), (1225, 432), (1228, 439), (1227, 447), (1224, 453), (1218, 456), (1215.5, 463), (1210.5, 468.5), (1207, 460), (1202, 470),
             (1198, 484), (1197, 489), (1204, 492), (1208, 498), (1216, 506), (1221, 503), (1226, 493), (1231, 481), (1234, 472), (1240, 463), (1249, 453), (1258, 443), (1270, 428), (1276, 400), (1262, 386), (1250, 402),
             (1240, 414), (1233, 425), (1228, 427), (1224, 420), (1222, 410)], 1.1)
    m = np.clip(m * 1.35, 0, 1) * np.clip((1258 - 0.10 * (yy - 415) + 2.2 * dungi + 1.2 * fir - xx) / 13 + 0.5, 0, 1)
    lup = cv2.dilate((np.clip((cv2.GaussianBlur(c, (0, 0), 0.5)[:, :, 0] - 96) / 26, 0, 1) * (xx < 1229.5)).astype(np.float32), np.ones((2, 2), np.uint8))
    ciot = loc([(1208, 398), (1223, 398), (1226, 416), (1233, 430), (1231, 434), (1227.6, 433.2), (1224, 429.8), (1220, 427), (1215, 424.2), (1210, 421.4)], 0.5)
    m = (m * (1 - lup * (1 - ciot)))[:, :, None]
    # its beginning lies in the shade of the trunk
    um = np.clip((1284 - xx) / 34, 0, 1) * loc([(1236, 418), (1250, 400), (1262, 390), (1276, 392), (1286, 398), (1278, 416), (1264, 436), (1250, 452), (1238, 456)], 4)
    b[z] = (c * (1 - m) + q * m) * (1 - 0.24 * um)[:, :, None]
    return b


def vanatori(im):
    """the same picture with the orcs' own hunter at the fire (vanatori_2.png: vanatori_1.png edited inside a mask): only the place
    where he sits is taken from the edit, everything else is the old picture, but for the beginning of the branch behind him; then
    the same opened shadows"""
    e = Image.open(os.path.join(GEN, 'vanatori_2.png'))
    return vanatori_vechi(_im(_craca(_f(compune(im.convert('RGB'), e, prag=7, creste=12, pana=5, minim=1500, doar=[(790, 240, 1390, 990)])[0]))))


INTALNIRI = {'lup_ceata': lup_ceata, 'scorburar': scorburar, 'salamazdra': salamazdra, 'pietros': stanca, 'vanatori': vanatori, 'vanatori_vechi': vanatori_vechi}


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
PANOURI = [('scorburar', 'Bușteanul, în panoul lui'), ('pietros', 'Stânca, în panoul ei')]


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
