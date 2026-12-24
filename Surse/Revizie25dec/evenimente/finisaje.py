"""The finish of the event pictures, by code (no credits): the weather painted over them (rain, fog, smoke, dusk) and small
retouches. Used by ../pregateste.py: FINISAJE[<id>](picture) gives the finished 16:9 picture; the originals in generate/ stay
untouched.

The weather imitates what the game already shows (Surse/Fundaluri/Padure/padure_vreme.txt, padure_momente.txt) and Act 1's own
painted rain (Intoarcerea/drum_intoarcere_ploaie.png): thin, pale, slightly slanted streaks that show on the dark things and
vanish on the bright sky. Everything is repeatable (fixed seeds). Positions are parts of the width and of the height.
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(AICI))
from compune import compune  # noqa: E402

LUM = np.array([0.299, 0.587, 0.114], np.float32)


# ---------------------------------------------------------------------------------------------------------------- tools
def _f(im):
    return np.asarray(im.convert('RGB')).astype(np.float32)


def _im(a):
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def _uv(h, w):
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    return xx / w, yy / h


def nori(h, w, samanta, baza=0.30, octave=6, latire=1.6, pers=0.55):
    """cloudy noise 0..1, from big puffs to small; baza = the biggest puff, as a part of the height; latire = wider than tall"""
    rng = np.random.default_rng(samanta)
    out = np.zeros((h, w), np.float32)
    amp, s = 1.0, baza
    for _ in range(octave):
        ph, pw = max(2, int(round(1 / s))), max(2, int(round(w / h / s / latire)))
        out += amp * cv2.resize(rng.random((ph + 3, pw + 3)).astype(np.float32), (w, h), interpolation=cv2.INTER_CUBIC)
        amp *= pers
        s /= 2.0
    lo, hi = np.percentile(out, [1, 99])
    return np.clip((out - lo) / (hi - lo), 0, 1)


def rasucit(n, samanta, cat):
    """bends the noise by another noise, so that mist and smoke curl"""
    h, w = n.shape
    dx = (nori(h, w, samanta, 0.34, 4, 1.0) - 0.5) * cat * h
    dy = (nori(h, w, samanta + 1, 0.34, 4, 1.0) - 0.5) * cat * h
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    return cv2.remap(n, (xx + dx).astype(np.float32), (yy + dy).astype(np.float32), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)


def forma(h, w, puncte, moale):
    """soft mask 0..1 of a polygon; moale = the softness, as a part of the height"""
    m = np.zeros((h, w), np.uint8)
    cv2.fillPoly(m, [np.array([(int(x * w), int(y * h)) for x, y in puncte], np.int32)], 255)
    return cv2.GaussianBlur(m, (0, 0), max(0.4, moale * h)).astype(np.float32) / 255


def pensula(a, r, sectoare=8, q=6.0):
    """a painter's smoothing: round each point look eight soft sectors; the calmest ones give the colour (generalized Kuwahara)"""
    c = max(2, int(r))
    yy, xx = np.mgrid[-c:c + 1, -c:c + 1].astype(np.float32)
    g = np.exp(-(xx ** 2 + yy ** 2) / (2 * (r * 0.55) ** 2))
    g[(xx ** 2 + yy ** 2) > (r + 0.5) ** 2] = 0
    th = np.arctan2(yy, xx)
    f = a / 255
    num, den = np.zeros_like(f), np.zeros(f.shape[:2], np.float32)
    for i in range(sectoare):
        d = np.angle(np.exp(1j * (th - 2 * np.pi * i / sectoare)))
        k = (g * np.exp(-(d / (np.pi / sectoare * 1.1)) ** 2)).astype(np.float32)
        k[c, c] = g[c, c] * 0.5
        k /= k.sum()
        m = cv2.filter2D(f, -1, k, borderType=cv2.BORDER_REFLECT)
        v = np.sqrt(np.clip(cv2.filter2D(f * f, -1, k, borderType=cv2.BORDER_REFLECT) - m * m, 0, None)).sum(2)
        p = 1 / (1 + (255 * v / 8) ** q)
        num += m * p[:, :, None]
        den += p
    return num / np.maximum(den, 1e-12)[:, :, None] * 255


def ton(a, gama=1.0, lumina=1.0, culoare=1.0, tenta=(1, 1, 1)):
    """gama < 1 opens the shadows, > 1 deepens the picture; culoare = how much of the colour stays"""
    a = 255 * (np.clip(a, 0, 255) / 255) ** gama * lumina
    l = (a @ LUM)[:, :, None]
    return (l + (a - l) * culoare) * np.array(tenta, np.float32)


# -------------------------------------------------------------------------------------------------------------- weather
def vreme(a, lumina, gri):
    """the light of a grey sky: weaker and a little colder; gri = how much of the colour goes"""
    l = (a @ LUM)[:, :, None]
    return (a * (1 - gri) + l * np.array([0.955, 0.995, 1.05], np.float32) * gri) * lumina


def _dungi(h, w, cate, lungime, gros, unghi, rng, putere):
    """one layer of falling streaks with soft tails; 0..1"""
    k = 4                                             # drawn 4 times wider, so that a streak can be thinner than a pixel
    strat = np.zeros((h, w), np.float32)
    dx = np.tan(np.radians(unghi))
    for t in range(4):                                # four tones, so that the streaks are not all alike
        c = np.zeros((h, w * k), np.uint8)
        n = max(1, cate // 4)
        x, y = rng.uniform(-0.06 * w, 1.06 * w, n), rng.uniform(-lungime, h, n)
        lg = lungime * rng.uniform(0.55, 1.35, n)
        for i in range(n):
            cv2.line(c, (int(x[i] * k), int(y[i])), (int((x[i] - dx * lg[i]) * k), int(y[i] + lg[i])), 255, max(1, int(round(gros * k))), cv2.LINE_AA)
        strat = np.maximum(strat, cv2.resize(c, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255 * (0.45 + 0.18 * t))
    m = max(3, int(lungime * 0.35)) | 1
    nucleu = np.zeros((m, m), np.float32)
    cv2.line(nucleu, (int(m / 2 + dx * m / 2), 0), (int(m / 2 - dx * m / 2), m - 1), 1.0, 1, cv2.LINE_AA)
    return np.clip(cv2.filter2D(strat, -1, nucleu / nucleu.sum()) * putere, 0, 1)


def ploaie(a, tarie=0.45, lumina=0.86, gri=0.35, ceata=0.10, unghi=7, samanta=5, stropi=None, perdele=0.0, fin=1.0):
    """rain over a picture: tarie = 0.45 for the game's fine rain, 1 for the cloudburst; fin < 1 = shorter, thinner drops;
    perdele = how much it falls in curtains; stropi = (y0, y1), where the drops hit the ground and jump"""
    h, w = a.shape[:2]
    s = h / 1080
    rng = np.random.default_rng(samanta)
    a = vreme(a, lumina, gri)
    if ceata > 0:
        v = ceata * (0.55 + 0.45 * nori(h, w, samanta + 1))[:, :, None] * np.linspace(1.0, 0.45, h)[:, None, None]
        a = a * (1 - v) + np.array([150, 158, 166], np.float32) * v
    straturi = [(5200, 26, 0.55, 0.34), (2100, 52, 0.75, 0.50), (620, 96, 1.05, 0.62)]
    if tarie > 0.7:
        straturi.append((170, 190, 1.7, 0.50))
    p = np.zeros((h, w), np.float32)
    for n, lg, gr, pt in straturi:
        p = 1 - (1 - p) * (1 - _dungi(h, w, int(n * tarie), lg * s * fin, gr * s * fin, unghi, rng, pt * 1.55))
    if perdele > 0:                                   # wide slanting bands where it falls thicker
        n = cv2.resize(rng.random((3, 13)).astype(np.float32), (int(w * 1.5), h), interpolation=cv2.INTER_CUBIC)
        yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
        b = cv2.remap(n, (xx + 0.05 * w + np.tan(np.radians(unghi)) * yy).astype(np.float32), yy, cv2.INTER_LINEAR,
                      borderMode=cv2.BORDER_REFLECT)
        b = np.clip((b - 0.25) / 0.5, 0, 1)
        p *= 1 - perdele * 0.62 * (1 - b)
        v = (perdele * 0.30 * b * np.linspace(1.0, 0.35, h)[:, None])[:, :, None]
        a = a * (1 - v) + np.array([146, 153, 160], np.float32) * v
    l = cv2.GaussianBlur((a @ LUM) / 255, (0, 0), 10 * s)     # a pale streak shows on the dark and is lost on the bright
    p *= np.clip(1.10 - 1.15 * l, 0.12, 1)
    a = a * (1 - 0.72 * p[:, :, None]) + np.array([196, 206, 216], np.float32) * 0.72 * p[:, :, None]
    if stropi:
        a = _stropi(a, stropi, int(900 * tarie), rng, s)
    return a


def _stropi(a, banda, cati, rng, s):
    """the small crowns that the drops raise on the wet ground"""
    h, w = a.shape[:2]
    c = np.zeros((h, w), np.uint8)
    for _ in range(cati):
        t = rng.random()
        y, x = (banda[0] + (banda[1] - banda[0]) * t ** 0.8) * h, rng.uniform(0, w)
        r = (1.6 + 5.2 * t) * s * rng.uniform(0.6, 1.2)
        cv2.ellipse(c, (int(x), int(y)), (max(1, int(r)), max(1, int(r * 0.34))), 0, 0, 360, int(rng.uniform(70, 150)), 1, cv2.LINE_AA)
        for _ in range(rng.integers(1, 4)):
            u = rng.uniform(-0.9, 0.9)
            cv2.line(c, (int(x + u * r * 0.5), int(y)), (int(x + u * r * 1.3), int(y - r * rng.uniform(0.8, 1.7))), int(rng.uniform(90, 200)), 1, cv2.LINE_AA)
    m = cv2.GaussianBlur(c, (0, 0), 0.6 * s).astype(np.float32)[:, :, None] / 255 * 0.75
    return a * (1 - m) + np.array([206, 214, 222], np.float32) * m


def ceata(a, departe, culoare, samanta=11, valuri=0.40):
    """fog: departe = how far each thing is (1 = gone in it); the fog eats the far things and only veils the near ones"""
    h, w = a.shape[:2]
    n = rasucit(nori(h, w, samanta, 0.26, 6, 2.2), samanta + 3, 0.10)
    v = np.clip(departe * (1 - valuri / 2 + valuri * n), 0, 1)[:, :, None]
    return a * (1 - v) + np.array(culoare, np.float32) * np.linspace(1.05, 0.93, h)[:, None, None] * v


# ------------------------------------------------------------------------------------------------------- picture by picture
def capcane(im):
    """the forest behind the trap came out like a photograph: brushwork, no bright greens, and the grey mist of Act 1's
    trap mission (Misiuni/Kaia/Capcanele)"""
    a = _f(im)
    h, w = a.shape[:2]
    s = w / 2720
    u, v = _uv(h, w)
    linie = np.interp(u[0], [0, 0.12, 0.25, 0.38, 0.5, 0.62, 0.75, 0.9, 1], [0.50, 0.50, 0.47, 0.43, 0.42, 0.43, 0.46, 0.48, 0.50])[None, :]
    m = np.clip((linie - v) / 0.09, 0, 1)                                                    # the forest, above the leaf floor
    dep = np.clip((linie - v) / 0.30, 0, 1) * np.exp(-((u - 0.50) / 0.30) ** 2)               # far = the middle, up
    pr = np.maximum(forma(h, w, [(0.140, 0), (0.212, 0), (0.205, 0.30), (0.228, 0.42), (0.09, 0.34), (0.13, 0.18)], 0.005),
                    forma(h, w, [(0.875, 0), (0.955, 0), (0.965, 0.25), (0.985, 0.42), (0.86, 0.47), (0.885, 0.25)], 0.005))
    b = pensula(a, max(3, int(round(6 * s))))
    a = a * (1 - 0.75 * m[:, :, None]) + b * 0.75 * m[:, :, None]
    l = (a @ LUM)[:, :, None]
    verde = np.clip((a[:, :, 1] - np.maximum(a[:, :, 0], a[:, :, 2]) + 6) / 26, 0, 1)[:, :, None]
    c = a * (1 - 0.55 * verde) + l * np.array([1.02, 0.98, 0.88], np.float32) * 0.55 * verde
    c = (c * 0.72 + l * np.array([0.98, 1.0, 1.03], np.float32) * 0.28) * np.array([0.84, 0.85, 0.87], np.float32)
    a = a * (1 - m[:, :, None]) + c * m[:, :, None]
    vv = ((0.08 + 0.50 * dep) * (1 - 0.80 * pr) * m)[:, :, None]
    a = a * (1 - vv) + np.array([134, 137, 137], np.float32) * vv
    verde = np.clip((a[:, :, 1] - np.maximum(a[:, :, 0], a[:, :, 2]) + 4) / 24, 0, 1)[:, :, None]
    l = (a @ LUM)[:, :, None]
    a = a * (1 - 0.45 * verde) + l * np.array([1.02, 0.97, 0.84], np.float32) * 0.45 * verde
    return _im(a)


def fag_cazut(im):
    """Act 1's forest is very dark: the shadows are opened a little, so that the picture reads in the small panel"""
    return _im(ton(_f(im), 0.82, 1.03))


def vanatori(im):
    return _im(ton(_f(im), 0.83, 1.02))


def apa_rea(im):
    return _im(ton(_f(im), 0.81, 1.02))


def foc_miriste(im):
    """the smoke that is there already is laid again over the road until it hides it; the day is made heavier"""
    a = _f(im)
    h, w = a.shape[:2]
    s = w / 2720
    foc = np.clip((a[:, :, 0] - a[:, :, 2] - 95) / 50, 0, 1) * np.clip((a[:, :, 0] - 150) / 50, 0, 1)
    foc = cv2.dilate(foc, np.ones((5, 5), np.uint8))

    def lipeste(b, cutie, k, oglinda, cx, cy, tarie):
        x0, y0, x1, y1 = [int(v * s) for v in cutie]
        p, f = a[y0:y1, x0:x1], foc[y0:y1, x0:x1]
        if oglinda:
            p, f = p[:, ::-1], f[:, ::-1]
        pw, ph = int((x1 - x0) * k), int((y1 - y0) * k)
        p, f = cv2.resize(p, (pw, ph), interpolation=cv2.INTER_CUBIC), cv2.resize(f, (pw, ph))
        yy, xx = np.mgrid[0:ph, 0:pw].astype(np.float32)
        m = np.clip(1 - np.sqrt((xx / pw * 2 - 1) ** 2 + (yy / ph * 2 - 1) ** 2), 0, 1) ** 0.6 * tarie * (1 - f)
        X, Y = int(cx * s - pw / 2), int(cy * s - ph / 2)
        X0, Y0, X1, Y1 = max(0, X), max(0, Y), min(w, X + pw), min(h, Y + ph)
        p, m = p[Y0 - Y:Y1 - Y, X0 - X:X1 - X], m[Y0 - Y:Y1 - Y, X0 - X:X1 - X]
        z = b[Y0:Y1, X0:X1]
        d = np.clip(((p @ LUM) - (z @ LUM) + 14) / 40, 0, 1) * m          # only where the smoke is paler than what is under it
        b[Y0:Y1, X0:X1] = z * (1 - d[:, :, None]) + p * d[:, :, None]
        return b

    fum, puf = (1180, 300, 1960, 760), (1500, 420, 1960, 745)              # the densest smoke; the puff at the fire's far end
    b = a.copy()
    for x in ((fum, 1.25, False, 2060, 520, 0.95), (puf, 1.35, True, 1900, 590, 0.95), (puf, 1.25, False, 2190, 630, 0.80),
              (puf, 1.05, True, 2430, 650, 0.70), (fum, 1.5, True, 1820, 420, 0.75), (puf, 1.5, True, 2060, 690, 0.95),
              (puf, 1.2, False, 2000, 640, 0.90), (puf, 0.9, True, 1790, 720, 0.85)):
        b = lipeste(b, *x)
    u, v = _uv(h, w)
    fl = np.clip((a[:, :, 0] - a[:, :, 2] - 120) / 60, 0, 1) * np.clip((a[:, :, 0] - 190) / 40, 0, 1) * np.clip((0.68 - v) / 0.05, 0, 1)
    fl = cv2.GaussianBlur(fl, (0, 0), 1.5)[:, :, None]
    c = ton(b, 1.28, 1.0, 1.0, (0.95, 0.91, 0.87))
    c = c * (1 - fl) + np.minimum(b * 1.04, 255) * fl
    g = cv2.GaussianBlur(fl[:, :, 0], (0, 0), 60 * s)
    c = c + np.array([70, 30, 4], np.float32) * (g / max(1e-3, g.max()) * 0.7)[:, :, None] * (1 - fl)
    return _im(c)


def talpi(im):
    """a leather sole of those times, not one with today's deep tread: the dark cuts in it are filled with the leather round
    them; a few nail heads on the heel"""
    a0 = np.asarray(im.convert('RGB'))
    h, w = a0.shape[:2]
    s = w / 2720
    P = lambda x, y: ((1300 + x / 2) * s, (480 + y / 2) * s)
    k = lambda r: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (int(2 * r * s) | 1, int(2 * r * s) | 1))

    def zona(p):
        m = np.zeros((h, w), np.uint8)
        cv2.fillPoly(m, [np.array([P(x, y) for x, y in p], np.int32)], 255)
        return m
    toc = zona([(108, 700), (126, 660), (172, 628), (225, 626), (298, 644), (348, 668), (340, 800), (326, 930), (272, 922), (200, 898), (140, 846), (108, 770)])
    fata = zona([(540, 716), (590, 680), (680, 672), (800, 684), (930, 720), (940, 780), (890, 830), (860, 800), (780, 790), (720, 765), (600, 775), (556, 772)])
    jos = zona([(590, 950), (640, 985), (720, 1005), (800, 985), (880, 975), (935, 960), (948, 1040), (850, 1062), (760, 1066), (680, 1050), (606, 1010)])
    gri = cv2.cvtColor(a0, cv2.COLOR_RGB2GRAY)
    t = ((cv2.morphologyEx(gri, cv2.MORPH_BLACKHAT, k(13)) > 9) & (np.maximum(np.maximum(toc, fata), jos) > 0)).astype(np.uint8) * 255
    gol = np.zeros((h, w), np.uint8)                                     # the round hollow in the middle of the heel
    cx, cy = P(236, 766)
    cv2.ellipse(gol, (int(cx), int(cy)), (int(34 * s), int(38 * s)), -12, 0, 360, 255, -1)
    t = cv2.dilate(np.maximum(t, gol), k(1.8))
    x0, y0, x1, y1 = [int(v * s) for v in (1320, 760, 1800, 1040)]
    b = a0.copy()
    b[y0:y1, x0:x1] = cv2.inpaint(np.ascontiguousarray(a0[y0:y1, x0:x1, ::-1]), t[y0:y1, x0:x1], 9 * s, cv2.INPAINT_TELEA)[:, :, ::-1]
    m = cv2.GaussianBlur(t, (0, 0), 2.0 * s).astype(np.float32)[:, :, None] / 255
    n = cv2.GaussianBlur(b, (0, 0), 3.0 * s).astype(np.float32)
    rng = np.random.default_rng(4)
    for raza, cat in ((1.5, 0.045), (6.0, 0.05)):                         # the grain of old leather
        z = cv2.GaussianBlur(rng.normal(0, 1, (h, w)).astype(np.float32), (0, 0), raza * s)
        n *= 1 + cat * (z / z.std())[:, :, None]
    c = b.astype(np.float32) * (1 - m) + n * m
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    for x, y in ((152, 704), (216, 664), (288, 692), (308, 780), (296, 878), (226, 862), (152, 798)):
        cx, cy = P(x, y)
        q = slice(int(cy - 12 * s), int(cy + 12 * s)), slice(int(cx - 12 * s), int(cx + 12 * s))
        d = np.clip(1.25 - np.sqrt((xx[q] - cx) ** 2 + (yy[q] - cy) ** 2) / (3.4 * s), 0, 1)[:, :, None]
        l = np.clip(0.8 - np.sqrt((xx[q] - cx + 1.1 * s) ** 2 + (yy[q] - cy + 1.3 * s) ** 2) / (2.2 * s), 0, 1)[:, :, None]
        c[q] = c[q] * (1 - 0.62 * d) + np.array([38, 30, 24], np.float32) * 0.62 * d + np.array([90, 78, 62], np.float32) * l
    return _im(ton(c, 1.08, 1.0, 0.94))


def merinde_ude(im):
    """a fine, thick rain over it; the loaf on top is darker, as it is soaked"""
    a = _f(im)
    h, w = a.shape[:2]
    m = forma(h, w, [(0.450, 0.47), (0.470, 0.43), (0.520, 0.41), (0.565, 0.43), (0.592, 0.48), (0.590, 0.54), (0.555, 0.58), (0.500, 0.58), (0.458, 0.54)], 0.010)[:, :, None]
    ud = ton(a, 1.30, 0.94, 0.80, (0.97, 1.0, 1.03))
    a = a * (1 - 0.85 * m) + ud * 0.85 * m
    return _im(ploaie(a, 0.62, 0.95, 0.16, 0.10, 6, 5, (0.80, 1.0), 0.0, 0.62))


def rupere_nori(im):
    """the cloudburst: nothing is seen beyond the first bend, the rain falls in curtains"""
    a = ton(_f(im), 1.12)
    h, w = a.shape[:2]
    u, v = _uv(h, w)
    d = np.clip((0.60 - v) / 0.17, 0, 1) ** 0.8
    gard = forma(h, w, [(0, 0.34), (0.10, 0.34), (0.115, 0.55), (0.09, 0.72), (0, 0.72)], 0.03)
    zid = np.clip((u - 0.46) / 0.42, 0, 1) * np.clip((v - 0.43) / 0.05, 0, 1)
    l = (a @ LUM) / 255
    craca = forma(h, w, [(0.66, 0), (1, 0), (1, 0.36), (0.90, 0.32), (0.72, 0.18)], 0.02) * np.clip((0.40 - cv2.GaussianBlur(l, (0, 0), 1.2)) / 0.18, 0, 1)
    pom = forma(h, w, [(0.475, 0.27), (0.55, 0.27), (0.55, 0.42), (0.475, 0.42)], 0.03) * np.clip((0.46 - cv2.GaussianBlur(l, (0, 0), 1.5)) / 0.14, 0, 1)
    d = d * (1 - 0.72 * gard) * (1 - 0.66 * zid) * (1 - 0.55 * craca) * (1 - 0.22 * pom)
    a = ceata(ton(a, 1.10, 1.06), np.clip(d * 0.97, 0, 1), (118, 124, 129), 17, 0.18)
    return _im(ploaie(a, 1.15, 0.80, 0.26, 0.08, 11, 9, (0.60, 1.0), 0.85))


def loc_stana(im):
    """the two dogs bark (loc_stana_2.png: the part round them, twice as large, edited once more; only the dogs are taken from
    it); the light of the gate's own picture: a little lower and earthier"""
    c = (170, 765, 1530, 1530)
    k = im.width / 2720
    c = tuple(int(round(v * k)) for v in c)
    caini = Image.open(os.path.join(AICI, 'generate', 'loc_stana_2.png')).convert('RGB')
    im = im.convert('RGB')
    im.paste(compune(im.crop(c), caini, prag=16, creste=9, pana=3, minim=1500, doar=[tuple(int(v * k) for v in (330, 230, 990, 610))])[0], c[:2])
    return _im(ton(_f(im), 1.12, 1.0, 0.92, (1.0, 0.98, 0.94)))


def loc_muchie(im):
    """mist rises behind the edge of the hill, so that the crag with the castle stands far off in the valley"""
    a = _f(im)
    h, w = a.shape[:2]
    u, v = _uv(h, w)
    lin = np.interp(u[0], [0.0, 0.175, 0.21, 0.25, 0.30, 0.335, 0.37, 0.42, 0.50, 0.58, 0.66, 0.72, 0.80, 0.87, 0.94, 1.0],
                    [1.0, 1.00, 0.80, 0.745, 0.71, 0.665, 0.645, 0.637, 0.632, 0.628, 0.616, 0.606, 0.592, 0.580, 0.568, 0.553]).astype(np.float32)[None, :]
    vale = np.clip((lin - v) / 0.006, 0, 1)
    n = rasucit(nori(h, w, 5, 0.20, 6, 2.2), 9, 0.10)
    c = np.exp(-np.clip(lin - v, 0, 1) / (0.055 + 0.055 * n)) * (0.78 + 0.45 * n)
    c *= np.interp(u, [0.0, 0.28, 0.36, 0.55, 0.78, 1.0], [0.0, 0.25, 0.95, 1.0, 0.85, 0.55])
    c = (np.clip(c, 0, 0.95) * vale)[:, :, None]
    deal = np.exp(-(((u - 0.575) / 0.12) ** 2 + ((v - 0.50) / 0.17) ** 2)) * vale
    val = np.clip(0.26 * deal + 0.06 * vale, 0, 1)[:, :, None]
    a = a * (1 - val) + np.array([150, 141, 140], np.float32) * val
    a = a * (1 - c) + np.array([158, 149, 147], np.float32) * c
    return _im(ton(a, 1.10))


def ceata_deasa(im):
    """the thick fog: a map of how far each thing stands, traced by hand (the numbers are pixels of the 1600x900 view), from
    the far trees to the near trunks; the three paths end alike, each swallowed after a few steps"""
    o = _f(im)
    h, w = o.shape[:2]
    s = w / 1600
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    x, y = xx / s, yy / s
    Z = lambda p, moale=1.6: forma(h, w, [(px / 1600, py / 900) for px, py in p], moale / 900)
    pe_y = lambda ys, fs: np.interp(y, ys, fs).astype(np.float32)
    # no sun in the fog: the warm patches of light on the ground and on the leaves come down to what is round them
    l = o @ LUM
    a = o * np.clip((cv2.GaussianBlur(l, (0, 0), 90 * s) + 14) / (cv2.GaussianBlur(l, (0, 0), 9 * s) + 14), 0.42, 1.0)[:, :, None] ** 0.8
    a = vreme(np.minimum(a, 60 + 0.62 * a), 0.98, 0.45)
    # the two leafy trees and the dry branches are warmer than the misty forest behind them: they are picked by that
    g = cv2.GaussianBlur(o, (0, 0), 0.55 * s)
    cald = (g[:, :, 0] - g[:, :, 2]) / np.maximum(g.max(2), 8)

    def lemn(jos, latime, zona):
        """what is warmer than `jos` in a zone, without the crumbs that hang on nothing"""
        m = np.clip((cald - jos) / latime, 0, 1) * zona
        _, et, st, _ = cv2.connectedComponentsWithStats((m > 0.25).astype(np.uint8), connectivity=8)
        mare = (st[:, cv2.CC_STAT_AREA] > 170 * s * s).astype(np.uint8)
        mare[0] = 0
        return m * cv2.GaussianBlur(cv2.dilate(mare[et], np.ones((5, 5), np.uint8)).astype(np.float32), (0, 0), 0.6 * s)
    # the ground: farther as it nears the horizon; everything that stands above it is far, if nothing below says otherwise
    F = np.where(y > 429, 1 - np.exp(-78 / np.maximum(y - 428, 1)), 0.97).astype(np.float32)

    def pune(m, f):
        nonlocal F
        F = F * (1 - m) + f * m
    for p, f in (([(905, 0), (945, 0), (948, 400), (905, 400)], 0.95), ([(676, 100), (704, 100), (704, 398), (676, 398)], 0.94),
                 ([(1435, 0), (1466, 0), (1478, 350), (1440, 350)], 0.93), ([(957, 0), (990, 0), (1000, 250), (1012, 415), (965, 415), (957, 200)], 0.90),
                 ([(605, 60), (625, 60), (622, 400), (575, 400), (592, 200)], 0.89), ([(1367, 0), (1400, 0), (1420, 350), (1372, 350)], 0.90),
                 ([(1085, 0), (1118, 0), (1130, 200), (1143, 350), (1165, 430), (1120, 420), (1100, 300), (1090, 150)], 0.83)):
        pune(Z(p, 3.5) * np.clip((400 - y) / 60, 0, 1), f)
    # bushes behind the near trees: the higher, the farther
    pune(Z([(1150, 330), (1320, 330), (1320, 520), (1130, 500)], 18), pe_y([330, 420, 500], [0.95, 0.80, 0.58]))
    pune(Z([(1370, 330), (1600, 310), (1600, 560), (1390, 530)], 14), pe_y([310, 420, 520], [0.94, 0.76, 0.46]))
    pune(Z([(120, 250), (380, 250), (380, 520), (335, 500), (250, 455), (200, 425), (110, 440)], 18), pe_y([250, 360, 440, 500], [0.96, 0.88, 0.70, 0.52]))
    pune(Z([(1503, 0), (1560, 0), (1565, 250), (1580, 390), (1485, 405), (1503, 330)]), pe_y([200, 400], [0.76, 0.82]))
    pune(Z([(1033, 0), (1086, 0), (1095, 200), (1105, 330), (1130, 400), (1150, 460), (1060, 492), (985, 484), (1010, 455), (1035, 380), (1043, 300), (1037, 150)], 2),
         pe_y([300, 480], [0.66, 0.72]))
    # where each path goes under the fog
    n = rasucit(nori(h, w, 23, 0.16, 5, 3.4), 31, 0.08)
    for cx, cy, rx, ry in ((812, 440, 190, 52), (214, 424, 110, 58), (1176, 486, 104, 46)):
        g = np.exp(-(((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2)) * (0.72 + 0.56 * n)
        F = 1 - (1 - F) * (1 - np.clip(1.15 * g, 0, 0.93))
    # the mossy mound that parts the middle path from the right one
    pune(Z([(925, 508), (985, 486), (1062, 492), (1108, 512), (1092, 526), (1020, 546), (955, 536)], 6), pe_y([486, 546], [0.60, 0.40]))
    # the right path, a pale trail as the left one
    pune(Z([(1010, 556), (1059, 538), (1100, 529), (1150, 520), (1150, 545), (1118, 565), (1076, 588), (1030, 612), (1000, 600)], 5),
         np.interp(x, [1005, 1060, 1110, 1145], [0.36, 0.52, 0.74, 0.90]).astype(np.float32))
    # the bank with the red ferns, right; the mossy foot and the ferns under the two trunks, left
    pune(Z([(1190, 455), (1310, 430), (1315, 540), (1230, 580), (1100, 628), (1010, 625), (1070, 590), (1140, 552), (1170, 510)], 10), pe_y([430, 500, 600], [0.70, 0.46, 0.25]))
    pune(Z([(430, 390), (520, 390), (600, 500), (560, 540), (430, 520)], 6), 0.50)
    pune(Z([(462, 0), (531, 0), (531, 120), (526, 250), (528, 370), (547, 400), (562, 430), (602, 460), (640, 500), (690, 546), (620, 546), (590, 520),
            (540, 480), (500, 440), (440, 440), (437, 300), (450, 180), (458, 80)]), pe_y([0, 540], [0.55, 0.47]))
    pune(lemn(0.05, 0.10, Z([(528, 14), (566, 32), (616, 50), (668, 62), (668, 86), (606, 80), (556, 62), (528, 46)], 3)), pe_y([20, 80], [0.58, 0.80]))
    pune(Z([(374, 0), (422, 0), (424, 100), (429, 250), (436, 400), (448, 500), (372, 500), (378, 400), (376, 250), (374, 100)]), 0.38)
    pune(lemn(0.05, 0.12, Z([(384, 122), (340, 100), (300, 86), (246, 86), (240, 72), (178, 56), (178, 36), (206, 28), (300, 44), (350, 64), (384, 84)], 3)),
         np.interp(x, [180, 380], [0.60, 0.40]).astype(np.float32))
    pune(Z([(330, 540), (360, 480), (420, 462), (500, 470), (560, 520), (600, 560), (590, 600), (480, 612), (380, 590), (320, 570)], 9), pe_y([460, 540, 610], [0.50, 0.33, 0.24]))
    # the left edge: sapling, bushes, ferns
    pune(Z([(-40, 296), (90, 306), (140, 352), (190, 440), (225, 510), (250, 560), (330, 610), (380, 690), (-40, 720)], 14), pe_y([290, 340, 450, 560, 700], [0.86, 0.70, 0.48, 0.27, 0.15]))
    pune(Z([(66, 285), (88, 285), (93, 360), (93, 450), (86, 540), (74, 540), (66, 450)], 1.0), 0.28)
    # the ferns in front, right
    pune(Z([(1338, 650), (1362, 590), (1395, 545), (1480, 528), (1600, 540), (1600, 900), (1300, 900), (1250, 760), (1295, 690)], 9), pe_y([530, 640, 760], [0.36, 0.23, 0.15]))
    # the tree on the right, with its roots; then the leaves and the branches of both
    pune(Z([(1299, 0), (1324, 0), (1322, 110), (1321, 170), (1326, 210), (1335, 250), (1345, 290), (1354, 330), (1368, 370), (1386, 430), (1406, 480), (1440, 508), (1480, 520),
            (1440, 536), (1396, 532), (1376, 560), (1340, 600), (1290, 645), (1200, 642), (1110, 627), (1180, 600), (1230, 570), (1297, 531), (1315, 500), (1320, 475), (1316, 430),
            (1315, 390), (1310, 350), (1301, 310), (1293, 270), (1287, 220), (1285, 180), (1284, 130), (1299, 104)], 0.9), 0.19)
    prag = pe_y([200, 280], [0.10, 0.26])
    pune(np.clip((372 - y) / 90, 0, 1) * lemn(prag, 0.15, Z([(0, -20), (196, -20), (205, 50), (232, 66), (300, 92), (372, 100), (380, 135), (352, 150), (340, 165), (345, 215), (372, 232), (368, 252), (300, 262), (262, 270), (240, 300), (238, 380), (0, 400)], 4)), 0.29)
    pune(lemn(0.34, 0.18, Z([(1030, -20), (1620, -20), (1620, 110), (1480, 130), (1510, 170), (1450, 235), (1330, 260), (1240, 275), (1150, 260), (1210, 170), (1240, 110), (1100, 105), (1040, 85)], 10)), 0.22)
    # low, torn wisps over the path
    F = np.clip(F + 0.34 * np.clip(n - 0.50, 0, 1) * np.clip((y - 430) / 60, 0, 1) * np.clip((800 - y) / 220, 0, 1), 0, 0.975)
    return _im(ton(ceata(a, F, (157, 162, 162), 27, 0.10), 1.02))


def intorsi(im):
    """a little darker; the grass goes from green to late autumn; the hills behind stand in the same grey, soft mist as in the
    first round's pictures (the two old people, the tree and the near bushes stay out of it)"""
    a = _f(im)
    h, w = a.shape[:2]
    s = w / 1600
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    x, y = xx / s, yy / s
    Z = lambda p, moale=1.6: forma(h, w, [(px / 1600, py / 900) for px, py in p], moale / 900)
    ei = np.maximum.reduce([
        Z([(500, 360), (516, 322), (529, 308), (530, 291), (546, 268), (570, 250), (598, 243), (625, 251), (638, 268), (646, 298), (644, 345), (650, 360)]),
        Z([(690, 362), (702, 330), (726, 292), (718, 252), (712, 212), (722, 186), (750, 172), (784, 174), (808, 194), (822, 224), (840, 242), (882, 268), (908, 312), (918, 362)]),
        Z([(-20, -20), (262, -20), (200, 42), (152, 110), (104, 180), (74, 240), (52, 300), (40, 362), (-20, 362)])])
    oameni = Z([(350, 640), (400, 400), (500, 300), (560, 235), (640, 240), (690, 330), (706, 180), (760, 165), (830, 200), (920, 320), (970, 700), (930, 840), (560, 860), (480, 700)], 3)
    frunza = np.clip((a[:, :, 0] - a[:, :, 2] - 70) / 40, 0, 1) * Z([(380, 60), (560, 60), (560, 134), (380, 140)], 3)
    a = ton(a, 1.18, 1.0, 0.92, (1.0, 0.985, 0.955))
    l = a @ LUM
    verde = (np.clip((a[:, :, 1] - a[:, :, 0] + 14) / 28, 0, 1) * (1 - oameni) * 0.72)[:, :, None]
    a = a * (1 - verde) + l[:, :, None] * np.array([1.12, 0.98, 0.70], np.float32) * verde
    pomi = cv2.GaussianBlur(np.clip((118 - l) / 36, 0, 1) * np.clip((a[:, :, 0] - a[:, :, 2] - 34) / 26, 0, 1), (0, 0), 1.6 * s) * np.clip((y - 196) / 30, 0, 1)
    v = np.interp(y, [88, 122, 185, 235, 285, 335], [0, 0.34, 0.44, 0.52, 0.30, 0]) * np.interp(x, [0, 260, 470, 570], [0.25, 0.34, 0.60, 1.0])
    v = v * (0.5 + rasucit(nori(h, w, 41, 0.20, 6, 2.6), 43, 0.12)) * (1 - ei) * (1 - frunza) * (1 - 0.62 * pomi)
    v = np.clip(v, 0, 0.78).astype(np.float32)[:, :, None]
    a = a * (1 - v) + np.array([150, 141, 148], np.float32) * v
    cer = (0.55 * np.clip((168 - y) / 50, 0, 1) * np.clip((l - 150) / 40, 0, 1) * (1 - ei))[:, :, None]
    return _im(a * (1 - cer) + (a @ LUM)[:, :, None] * np.array([0.965, 0.93, 0.975], np.float32) * cer)


def apus(im):
    """the road of the overturned cart, at sunset, without the cart (only the part kept by the box in pregateste.py): behind
    the wheel, the trees and the wheat of the same painting; the numbers are pixels of caruta_1.png"""
    a = _f(im)
    h, w = a.shape[:2]
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    ia = lambda mx, my: cv2.remap(a, mx.astype(np.float32), my.astype(np.float32), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)
    Z = lambda p, moale: forma(h, w, [(px / w, py / h) for px, py in p], moale / h)[:, :, None]
    # the trees and the mist: those on the wheel's right, brought 330 px to the left
    m = Z([(1440, 338), (1500, 330), (1560, 322), (1615, 322), (1660, 372), (1712, 440), (1735, 500), (1735, 540), (1440, 540)], 9)
    b = a * (1 - m) + ia(x + 330, y + 14) * m
    # the wheat: mirrored at the wheel's right edge and drawn taller and taller, as it comes nearer
    sx = 2 * 1782 - x
    sus = np.interp(sx, [1782, 1900, 2000, 2100, 2200], [494, 512, 532, 562, 592])
    vrut = np.interp(x, [1380, 1500, 1782], [452, 470, 494])
    sy = np.where(y < vrut, sus - (vrut - y), np.where(y > 716, y, sus + (y - vrut) * (716 - sus) / (716 - vrut)))
    m = Z([(1440, 462), (1500, 462), (1600, 474), (1700, 482), (1776, 486), (1782, 600), (1780, 700), (1740, 745), (1600, 760), (1590, 830), (1440, 830)], 7)
    b = b * (1 - m) + ia(sx, sy) * m
    # and the mirrored thistles covered with grass from farther along the bank, so that nothing is seen twice
    m = Z([(1560, 610), (1640, 596), (1735, 606), (1748, 660), (1700, 700), (1590, 700), (1552, 660)], 14)
    b = b * (1 - m) + ia(x + 460, y + 4) * m
    return _im(ton(b, 1.10, 1.0, 0.96))


FINISAJE = {
    'capcane': capcane, 'fag_cazut': fag_cazut, 'apa_rea': apa_rea, 'vanatori': vanatori, 'foc_miriste': foc_miriste,
    'talpi': talpi, 'merinde_ude': merinde_ude, 'ceata_deasa': ceata_deasa, 'rupere_nori': rupere_nori,
    'intorsi': intorsi, 'loc_stana': loc_stana, 'loc_muchie': loc_muchie, 'apus': apus,
}
