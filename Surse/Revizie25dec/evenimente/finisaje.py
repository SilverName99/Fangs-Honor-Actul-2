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
EL = lambda d: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (d, d))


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


def _acelasi(d, g):
    """what is known (g = 1) flows smoothly into what is not (g = 0): the picture halved again and again, then filled back"""
    if min(g.shape) <= 2:
        return np.broadcast_to((d * g[:, :, None]).sum((0, 1)) / max(float(g.sum()), 1e-6), d.shape).astype(np.float32)
    dj, gj = cv2.pyrDown(d * g[:, :, None]), cv2.pyrDown(g)
    jos = _acelasi((dj / np.maximum(gj, 1e-4)[:, :, None]).astype(np.float32), np.clip(gj * 2, 0, 1))
    sus = cv2.resize(jos, (g.shape[1], g.shape[0]), interpolation=cv2.INTER_LINEAR)
    return d * g[:, :, None] + sus * (1 - g[:, :, None])


def _din(a, p, raza):
    """the colour round each point, taken only from the pixels that count (p = 1)"""
    s, g = cv2.GaussianBlur(a * p[:, :, None], (0, 0), raza), cv2.GaussianBlur(p, (0, 0), raza)
    return _acelasi((s / np.maximum(g, 1e-4)[:, :, None]).astype(np.float32), np.clip(g * 12, 0, 1))


def zona(h, w, puncte, moale):
    """soft mask 0..1 (one channel) of a polygon given in pixels, to parts of a pixel; the softness is in pixels too"""
    m = np.zeros((h, w), np.uint8)
    cv2.fillPoly(m, [np.int32(np.round(np.float32(puncte) * 8))], 255, cv2.LINE_AA, 3)
    return cv2.GaussianBlur(m, (0, 0), max(0.4, moale)).astype(np.float32)[:, :, None] / 255


def petic(b, a, puncte, dx, dy, moale=2.0, fir=0.0, tine=None, oglinda=None):
    """covers a place of the picture b (a polygon, in its own pixels) with the piece of a that lies (dx, dy) away from it.
    fir > 0 = only the grain finer than that is taken from there (weave, crust, stone), the light and the shade flow in from
    round the place; tine = a map 0..1 that holds the piece back; oglinda = the axis x, if the piece is taken mirrored"""
    h, w = b.shape[:2]
    p = np.array(puncte, np.float32)
    r = int(4 * moale + 3 * fir) + 14
    x0, y0 = np.maximum(p.min(0).astype(int) - r, 0)
    x1, y1 = np.minimum(p.max(0).astype(int) + r, (w, h))
    m = zona(y1 - y0, x1 - x0, p - (x0, y0), moale)
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    q = cv2.remap(a, (xx if oglinda is None else 2 * oglinda - xx) + dx, yy + dy, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)
    z = b[y0:y1, x0:x1]
    if fir > 0:
        afara = (m[:, :, 0] < 0.02).astype(np.float32)
        g = cv2.GaussianBlur(afara, (0, 0), fir)
        jur = _acelasi((cv2.GaussianBlur(z * afara[:, :, None], (0, 0), fir) / np.maximum(g, 1e-3)[:, :, None]).astype(np.float32),
                       np.clip(g * 1.6 - 0.6, 0, 1))
        baza = cv2.GaussianBlur(q, (0, 0), fir)
        q = jur + (q - baza) * np.clip((jur @ LUM + 6) / (baza @ LUM + 6), 0.4, 1.8)[:, :, None]
    if tine is not None:
        m = m * (1 - tine[y0:y1, x0:x1, None])
    b[y0:y1, x0:x1] = z * (1 - m) + q * m
    return b


def piramida(x, y, m, n=5):
    """the picture y laid over x along the mask m (HxWx1): the big shapes meet over a wide seam, the small ones over a narrow one"""
    if n == 0:
        return x * (1 - m) + y * m
    sus = lambda p: cv2.resize(p, (x.shape[1], x.shape[0]), interpolation=cv2.INTER_LINEAR)
    jx, jy, jm = cv2.pyrDown(x), cv2.pyrDown(y), cv2.pyrDown(m)[:, :, None]
    return sus(piramida(jx, jy, jm, n - 1)) + (x - sus(jx)) * (1 - m) + (y - sus(jy)) * m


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


def _cana(a, linie, latime=9.0):
    """a bramble cane of the painting lifted off the dark behind it: its colours, what is cane (0..1) and where it lies"""
    p = np.array(linie, np.float32)
    x0, y0 = np.floor(p.min(0) - 22).astype(int)
    x1, y1 = np.ceil(p.max(0) + 22).astype(int)
    q, m = a[y0:y1, x0:x1], np.zeros((y1 - y0, x1 - x0), np.uint8)
    cv2.polylines(m, [np.int32(np.round((p - (x0, y0)) * 8))], False, 255, int(2 * latime), cv2.LINE_AA, 3)
    m = cv2.GaussianBlur(m, (0, 0), 1.5).astype(np.float32) / 255
    l = q @ LUM + 0.35 * (q[:, :, 0] - q[:, :, 2])
    fund = cv2.GaussianBlur(cv2.erode(cv2.GaussianBlur(l, (0, 0), 0.8), EL(15)), (0, 0), 5)
    c = p[-1] - p[0]
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
    t = np.clip(((xx - p[0][0]) * c[0] + (yy - p[0][1]) * c[1]) / (c @ c), 0, 1)       # 0 at the root, which is lost in the leaves
    return (q * np.clip(0.45 + 1.8 * t, 0, 1)[:, :, None], np.clip((l - fund - 16) / 44, 0, 1) * m * np.clip(t * 7, 0, 1),
            p[[0, -1]] - (x0, y0))


def _pune_cana(b, cana, de, la, lumina, oglinda=False):
    """the cane laid down so that its root comes to `de` and its tip to `la`"""
    q, af, f = cana
    k = -1.0 if oglinda else 1.0
    r = complex(la[0] - de[0], la[1] - de[1]) / complex(f[1][0] - f[0][0], (f[1][1] - f[0][1]) * k)
    R = np.float32([[r.real, -r.imag * k], [r.imag, r.real * k]])
    colt = np.float32([[0, 0], [q.shape[1], 0], [0, q.shape[0]], [q.shape[1], q.shape[0]]]) - f[0]
    c = colt @ R.T + np.float32(de)
    x0, y0 = np.floor(c.min(0)).astype(int)
    x1, y1 = np.ceil(c.max(0)).astype(int)
    M = np.hstack([R, (np.float32(de) - (x0, y0) - R @ f[0])[:, None]]).astype(np.float32)
    v = cv2.warpAffine(np.dstack([q * af[:, :, None], af]), M, (x1 - x0, y1 - y0), flags=cv2.INTER_AREA if abs(r) < 1 else cv2.INTER_CUBIC)
    al, z = np.clip(v[:, :, 3:], 0, 1), b[y0:y1, x0:x1]
    umbra = cv2.GaussianBlur(np.roll(al[:, :, 0], 4, 0), (0, 0), 2.4)[:, :, None] * 0.34
    b[y0:y1, x0:x1] = z * (1 - umbra) * (1 - al) + np.clip(v[:, :, :3] * lumina, 0, 255)
    return b


def fag_cazut(im):
    """the beech's own boughs, driven into the ground, in place of the stakes of the first picture (fag_cazut_2.png: the first one
    edited under the trunk; only what changed is taken from it). By code: the tips that lay flat on the path go into torn
    earth, as the others do; the bough at the left no longer turns into the bramble beside it; canes of that bramble grow at
    the right end too. Act 1's forest is very dark: the shadows are opened a little, so that the picture reads in the small
    panel. The numbers are pixels of the 2720x1530 picture"""
    a = _f(compune(im.convert('RGB'), Image.open(os.path.join(AICI, 'generate', 'fag_cazut_2.png')), prag=6, creste=18, minim=800)[0])
    b = a.copy()
    for dx, dy, p in ((146, 2, [(1050, 1037), (1058, 1034), (1070, 1033), (1080, 1035), (1092, 1035), (1100, 1040), (1098, 1048), (1084, 1052), (1064, 1052), (1052, 1047)]),
                      (172, 12, [(1064, 1008), (1078, 1003), (1093, 1001), (1096, 1008), (1088, 1016), (1076, 1022), (1064, 1020)]),
                      (-150, -2, [(1352, 1045), (1366, 1041), (1380, 1036), (1393, 1036), (1396, 1044), (1388, 1053), (1372, 1059), (1356, 1057)]),
                      (62, 30, [(1670, 1068), (1680, 1063), (1692, 1066), (1706, 1068), (1718, 1072), (1714, 1080), (1696, 1084), (1676, 1082)]),
                      (206, 4, [(988, 1033), (1000, 1030), (1010, 1033), (1012, 1041), (1000, 1045), (988, 1042)]),
                      (-66, 42, [(878, 913), (896, 914), (912, 920), (913, 929), (906, 935), (892, 931), (880, 928)])):
        b = petic(b, a, p, dx, dy, 1.8)
    c1 = _cana(a, [(690, 899.5), (720, 901), (740, 909), (760, 921), (775, 937), (786, 954)])            # two canes of the bramble at the left
    c2 = _cana(a, [(803, 940), (820, 931), (840, 925.5), (860, 921.5), (884, 922)])
    b = _pune_cana(b, c2, (866, 922.5), (946, 951), 1.0)                                                  # the second one goes on over the bough
    for c, de, la, og, lum in ((c2, (2172, 1002), (2296, 938), False, 0.92), (c2, (2254, 1030), (2126, 966), True, 0.84),
                               (c1, (2204, 924), (2330, 1000), False, 0.86), (c2, (2356, 1040), (2386, 912), False, 0.76),
                               (c1, (2096, 1046), (2196, 1092), False, 0.70), (c2, (2064, 1104), (2184, 1046), False, 0.82),
                               (c1, (2300, 958), (2420, 1040), False, 0.72), (c2, (2300, 1080), (2190, 1040), True, 0.74),
                               (c2, (2226, 960), (2090, 926), True, 0.70)):
        b = _pune_cana(b, c, de, la, lum, og)
    return _im(ton(b, 0.82, 1.03))


def vanatori(im):
    return _im(ton(_f(im), 0.83, 1.02))


def apa_rea(im):
    """grass over the pale stub on the doe's forehead, that looked like a cut horn"""
    a = _f(im)
    a = petic(a, a.copy(), [(658, 1026), (668, 1024), (681, 1028), (684.5, 1030.5), (680, 1035), (676, 1040), (672, 1046), (668.5, 1052.5), (665, 1059.5),
                            (661, 1066.5), (657, 1073), (654, 1077), (649, 1073), (648, 1060), (649, 1047), (654, 1040), (656, 1032)], -52, -38, 0.9)
    return _im(ton(a, 0.81, 1.02))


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
    """a fine, thick rain over it; the loaf on top is darker, as it is soaked. Before the rain, the pale spots that shone like foil
    on the sack and on the loaves take the weave and the crust from beside them: (dx, dy) of the good piece, then the place"""
    a = _f(im)
    for dx, dy, p in (
        (30, -18, [(1070, 560), (1083, 550), (1094, 556), (1106, 570), (1116, 586), (1122, 602), (1118, 611), (1106, 604), (1092, 588), (1078, 572)]),
        (-66, -12, [(1476, 490), (1490, 485), (1506, 485), (1520, 479), (1528, 481), (1520, 496), (1508, 508), (1498, 516), (1488, 511), (1476, 508)]),
        (2, -47, [(1418, 532), (1428, 520), (1436, 507), (1450, 504), (1464, 511), (1474, 514), (1470, 524), (1456, 538), (1444, 546), (1442, 555), (1432, 561), (1424, 551), (1417, 544)]),
        (6, 27, [(1716, 588), (1722, 581), (1740, 583), (1756, 579), (1770, 569), (1784, 565), (1790, 572), (1780, 582), (1764, 593), (1750, 603), (1736, 607), (1722, 601)]),
        (-14, 0, [(993, 908), (1008, 905), (1009, 914), (996, 919)]),
        (-4, 52, [(957, 858), (966, 847), (978, 840), (990, 839), (1004, 837), (1014, 833), (1021, 837), (1031, 848), (1035, 858), (1030, 867), (1018, 875), (1008, 883), (996, 889), (984, 887), (974, 879), (961, 868)]),
        (58, 46, [(1197, 1048), (1208, 1035), (1214, 1021), (1218, 1009), (1232, 1005), (1250, 1007), (1258, 1010), (1263, 1015), (1272, 1010), (1277, 1020), (1273, 1032), (1279, 1046), (1266, 1055), (1250, 1061), (1234, 1067), (1220, 1067), (1207, 1063)]),
        (4, 13, [(1275, 1020), (1300, 1020), (1302, 1030), (1275, 1031)]),
        (-46, 6, [(1158, 1010), (1166, 997), (1180, 999), (1192, 1010), (1197, 1022), (1191, 1037), (1178, 1047), (1164, 1047), (1157, 1030)]),
        (44, 6, [(1595, 1016), (1612, 1011), (1620, 1023), (1625, 1050), (1631, 1072), (1633, 1093), (1620, 1091), (1608, 1079), (1597, 1072), (1595, 1050)]),
        (-36, 14, [(1558, 1036), (1568, 1029), (1577, 1036), (1581, 1052), (1581, 1073), (1568, 1073), (1559, 1060)]),
        (36, -2, [(1533, 1013), (1546, 1008), (1557, 1020), (1559, 1040), (1552, 1055), (1541, 1048), (1535, 1030)]),
        (2, -36, [(1754, 925), (1768, 921), (1782, 929), (1800, 925), (1812, 929), (1823, 945), (1831, 952), (1827, 961), (1814, 965), (1800, 962), (1790, 958), (1776, 949), (1762, 939)]),
        (-22, 0, [(1776, 944), (1790, 946), (1799, 958), (1801, 975), (1793, 977), (1783, 963)]),
        (-14, 2, [(1757, 964), (1765, 963), (1773, 974), (1774, 987), (1768, 996), (1763, 985)]),
        (24, -3, [(1693, 966), (1700, 963), (1714, 965), (1717, 978), (1713, 993), (1704, 998), (1692, 995), (1680, 992), (1684, 982), (1692, 976)]),
        (-34, 34, [(1481, 942), (1485, 935), (1494, 930), (1503, 929), (1509, 936), (1507, 945), (1498, 950), (1488, 953), (1481, 950)]),
        (-20, 6, [(1474, 922), (1478, 912), (1486, 912), (1491, 918), (1487, 926), (1477, 929)]),
        (20, -4, [(1251, 830), (1257, 822), (1262, 813), (1269, 813), (1268, 826), (1268, 842), (1271, 856), (1277, 872), (1272, 877), (1263, 864), (1257, 848), (1252, 838)]),
        (-22, 0, [(1307, 846), (1320, 841), (1323, 860), (1319, 877), (1307, 872)]),
        (-4, -26, [(1538, 862), (1543, 852), (1550, 848), (1559, 852), (1560, 862), (1554, 870), (1544, 871), (1538, 867)]),
        (-20, -26, [(1571, 862), (1582, 845), (1588, 834), (1597, 837), (1594, 850), (1585, 862), (1576, 868)]),
        (24, 2, [(1263, 976), (1269, 967), (1271, 957), (1281, 961), (1282, 974), (1275, 985), (1265, 987)]),
    ):
        a = petic(a, a.copy(), p, dx, dy, 1.6, 7.0)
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


def _donita(a):
    """the pail cut out along its edge, moved 162 px to the left and 42 px up; the numbers are pixels of loc_stana_1.png"""
    h, w = a.shape[:2]
    contur = [(1970, 1147), (1971.5, 1143), (1976, 1140.5), (1984, 1138), (1996, 1136.8), (2010, 1135.8), (2024, 1135.4), (2038, 1136.2), (2050, 1138), (2060, 1140.5),
              (2067, 1143.5), (2071, 1146.5), (2073, 1151), (2075, 1157), (2079, 1165), (2085, 1175), (2081, 1176.5), (2083, 1183), (2081, 1187), (2078, 1188), (2080, 1192),
              (2075, 1190), (2073.5, 1193), (2072, 1205), (2071, 1220), (2070, 1235), (2068.2, 1245.4), (2063.6, 1252), (2053.8, 1258), (2042, 1262), (2030, 1263.4),
              (2016, 1262.9), (2003, 1261), (1991.2, 1257.5), (1982.4, 1252.2), (1978.4, 1246.6), (1976.5, 1238), (1975, 1222), (1973, 1200), (1972, 1188), (1969, 1189),
              (1966, 1199), (1964, 1190), (1961, 1182), (1957.5, 1177), (1960, 1171), (1964, 1163), (1968, 1155)]
    # the pail without the blades of grass that cross its foot
    c = petic(a.copy(), a, [(2039, 1236), (2044, 1235), (2050, 1243), (2054, 1250), (2050, 1252), (2046, 1250), (2042, 1243)], -13, -1, 1.0)
    umbrit = a * np.interp(np.arange(w), [1984, 2022], [0.50, 0.86]).astype(np.float32)[None, :, None]
    c = petic(c, umbrit, [(2025, 1254), (2046, 1252), (2050, 1248), (2063, 1245), (2066, 1256), (2050, 1268), (2025, 1270)], 0, 0, 1.0, oglinda=2023)
    # its old place: the door post goes on down, a log from three rows higher, stones and grass from the left of the door, the slab
    b = petic(a.copy(), a, [(1954, 1134), (1979.5, 1134), (1979.5, 1206), (1970, 1208), (1954, 1206)], 0, -58, 1.2)
    b = petic(b, a, [(1978.5, 1131), (2072, 1131), (2077, 1142), (2083, 1162), (2088, 1180), (2090, 1190), (1978.5, 1190)], 0, -191, 1.2)
    b = petic(b, a, [(1966, 1190), (2082, 1189), (2080, 1204), (2076, 1216), (2076, 1252), (1980, 1252), (1968, 1240)], -325, -42, 2.0)
    b = petic(b, a, [(1972, 1249), (2012, 1252), (2078, 1248), (2084, 1256), (2064, 1263), (2040, 1268), (2010, 1267.5), (1988, 1263), (1974, 1254)], -165, -37, 1.6)
    fire = np.clip((cv2.GaussianBlur(a, (0, 0), 0.8) @ LUM - 62) / 24, 0, 1)                             # the pale blades over its old shadow stay
    b = petic(b, a, [(2068, 1228), (2092, 1230), (2114, 1236), (2122, 1250), (2116, 1264), (2094, 1262), (2078, 1254), (2070, 1246)], -424, -44, 3.0, 0.0, fire)
    # the new shadow on the slab, darkest where the pail touches it
    for p, moale, cul in (([(1840, 1222), (1872, 1227), (1900, 1224), (1945, 1219), (1984, 1214), (1998, 1206), (1992, 1196), (1962, 1191), (1925, 1190), (1900, 1194), (1880, 1204)], 2.6, (0.44, 0.47, 0.52)),
                          ([(1812, 1212), (1822, 1221), (1848, 1226), (1870, 1227), (1894, 1222), (1910, 1212), (1900, 1204), (1820, 1204)], 1.6, (0.65, 0.65, 0.65))):
        b = b * (1 - zona(h, w, p, moale) * (1 - np.array(cul, np.float32)))
    return petic(b, c, [(x - 162, y - 42) for x, y in contur], 162, 42, 0.7)


def loc_stana(im):
    """the two dogs bark (loc_stana_2.png: the part round them, twice as large, edited once more; only the dogs are taken from
    it); the pail with its cloth stands on the slab before the door, as the text says, and its old place is covered with logs,
    stones and grass; the light of the gate's own picture: a little lower and earthier"""
    c = (170, 765, 1530, 1530)
    caini = Image.open(os.path.join(AICI, 'generate', 'loc_stana_2.png')).convert('RGB')
    im = im.convert('RGB')
    im.paste(compune(im.crop(c), caini, prag=16, creste=9, pana=3, minim=1500, doar=[(330, 230, 990, 610)])[0], c[:2])
    return _im(ton(_donita(_f(im)), 1.12, 1.0, 0.92, (1.0, 0.98, 0.94)))


# the outline of the hill's edge in loc_muchie_1.png, traced by hand, with its stones (pixels)
CREASTA = [(520, 1262), (560, 1242), (575, 1242), (579, 1215), (581, 1193), (590, 1186), (598, 1181), (606, 1176), (618, 1172), (628, 1164), (640, 1158), (652, 1154), (668, 1154), (680, 1151), (686, 1141), (700, 1140), (715, 1134),
 (735, 1126), (745, 1118), (760, 1108), (775, 1100), (790, 1095), (800, 1086), (812, 1076), (825, 1068), (840, 1060), (860, 1046), (880, 1034), (892, 1031), (905, 1026), (920, 1021), (930, 1012), (945, 1005), (958, 1000), (968, 992), (975, 988), (985, 992),
 (995, 996), (1015, 995), (1030, 991), (1037, 990), (1045, 993), (1056, 985), (1064, 990), (1075, 991), (1090, 985), (1098, 981), (1105, 984), (1115, 979), (1128, 973), (1132, 980), (1140, 980), (1150, 976), (1160, 976), (1165, 980), (1180, 979),
 (1195, 977), (1210, 976), (1222, 973), (1232, 971), (1240, 974), (1265, 974), (1280, 974), (1290, 971), (1305, 973), (1320, 975), (1340, 977), (1360, 976), (1380, 975), (1400, 977), (1420, 976), (1432, 973), (1440, 977), (1460, 975), (1470, 968),
 (1480, 964), (1490, 960), (1500, 959), (1510, 965), (1515, 962), (1525, 956), (1540, 959), (1555, 960), (1570, 959), (1585, 958), (1600, 957), (1630, 957), (1645, 953), (1660, 950), (1672, 949), (1680, 953), (1700, 956), (1708, 950), (1716, 948),
 (1724, 952), (1735, 949), (1745, 948), (1755, 952), (1765, 949), (1795, 948), (1805, 944), (1820, 943), (1832, 941), (1842, 940), (1850, 941), (1856, 944), (1865, 941), (1880, 940), (1890, 941), (1898, 944), (1904, 935), (1915, 935), (1925, 938),
 (1940, 939), (1955, 937), (1970, 937), (1982, 938), (1992, 933), (2002, 929), (2008, 930), (2018, 934), (2030, 936), (2045, 934), (2060, 931), (2075, 932), (2090, 930), (2100, 925), (2112, 920), (2122, 917), (2135, 922), (2142, 925), (2152, 920),
 (2162, 915), (2174, 912), (2184, 917), (2192, 919), (2205, 917), (2220, 916), (2228, 914), (2238, 908), (2247, 905), (2258, 906), (2266, 910), (2280, 910), (2285, 906), (2296, 903), (2308, 901), (2320, 902), (2326, 893), (2334, 893), (2342, 900),
 (2355, 901), (2370, 898), (2385, 897), (2398, 892), (2412, 890), (2425, 892), (2440, 892), (2455, 893), (2468, 892), (2478, 890), (2486, 887), (2496, 885), (2502, 885), (2510, 880), (2520, 874), (2526, 870), (2531, 868), (2537, 863), (2545, 861),
 (2556, 865), (2566, 862), (2580, 860), (2600, 856), (2620, 855), (2640, 852), (2655, 850), (2670, 848), (2685, 843), (2700, 842), (2715, 839), (2720, 838)]


def _smocuri(b, linie, x0, x1, cate, samanta):
    """tufts of dry grass along an edge, thin and dark against the mist behind it"""
    h, w = b.shape[:2]
    rng, k = np.random.default_rng(samanta), 6
    lx, ly = [p[0] for p in linie], [p[1] for p in linie]
    for _ in range(cate):
        cx, lat, inalt = rng.uniform(x0, x1), rng.uniform(4, 15), rng.uniform(8, 22) * rng.choice([0.6, 1.0, 1.0, 1.2])
        X, Y, L, H = int(cx) - 48, int(np.interp(cx, lx, ly)) - 46, 96, 60
        strat, acop = np.zeros((H, L, 3), np.float32), np.zeros((H, L), np.float32)
        fire = rng.integers(6, 15)
        if X < 0 or X + L > w:
            continue
        for _ in range(fire):
            bx = cx + rng.normal(0, lat)
            by = float(np.interp(bx, lx, ly)) + rng.uniform(1.0, 4.5)
            plec, l, t = rng.normal(0.10, 0.42), inalt * rng.uniform(0.45, 1.15), np.linspace(0, 1, 10)
            px, py = bx - X + plec * l * t ** 1.8, by - Y - l * (t - 0.20 * abs(plec) * t ** 2)
            c, gros = np.zeros((H * k, L * k), np.uint8), rng.uniform(0.75, 1.35)
            for i in range(9):
                cv2.line(c, (int(px[i] * k), int(py[i] * k)), (int(px[i + 1] * k), int(py[i + 1] * k)), 255, max(1, int(round(gros * (1 - 0.72 * t[i]) * k))), cv2.LINE_AA)
            m = cv2.resize(c, (L, H), interpolation=cv2.INTER_AREA).astype(np.float32) / 255 * rng.uniform(0.62, 0.95)
            f, sus = rng.uniform(0, 1) ** 1.8, np.clip((by - Y - np.arange(H)) / max(l, 1), 0, 1)[:, None, None]      # darker at the root
            cul = (np.float32([52, 42, 33]) * (1 - f) + np.float32([118, 96, 70]) * f) * (0.72 + 0.45 * sus)
            strat, acop = strat * (1 - m[:, :, None]) + cul * m[:, :, None], 1 - (1 - acop) * (1 - m)
        z = b[Y:Y + H, X:X + L]
        b[Y:Y + H, X:X + L] = z * (1 - acop[:, :, None]) + strat
    return b


def _cer(a):
    """the painting came out with the left half of its sky mirrored from the right one: over it, the sky of loc_stana_1.png (the
    same clouds, lit from the same side), a little larger, with its far hill bent down under this horizon"""
    c = _f(Image.open(os.path.join(AICI, 'generate', 'loc_stana_1.png')))
    for dx, dy, p in ((-26, 6, [(1680, 16), (1700, 14), (1698, 32), (1684, 38), (1678, 28)]), (30, 12, [(1722, 18), (1760, 18), (1762, 32), (1742, 34), (1722, 30)]),
                      (34, 4, [(1726, 38), (1740, 38), (1742, 68), (1730, 70), (1724, 54)]), (52, 20, [(1748, -8), (1786, -8), (1784, 10), (1764, 16), (1750, 10)])):
        c = petic(c, c.copy(), p, dx, dy, 3.0, 9.0)                                                       # four small dark scratches of that sky
    a = petic(a.copy(), a, [(620, 424), (640, 420), (662, 425), (662, 441), (618, 441)], -64, 1, 4.0)     # a tiny white spot, seen twice
    H, w = 512, a.shape[1]
    yy, xx = np.mgrid[0:H, 0:w].astype(np.float32)
    t = np.clip((xx - 240) / 600, 0, 1)
    q = cv2.remap(c, 1574 + xx / 1.42, yy / 1.42 - 126 * t * t * (3 - 2 * t), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)
    z, inalt, lat = a[:H], 470, 860                                                                       # the light of each row stays that of the place
    rand = lambda p: cv2.GaussianBlur(p[:inalt, :lat].mean(1, keepdims=True), (1, 0), sigmaX=1, sigmaY=40, borderType=cv2.BORDER_REPLICATE)
    tot = lambda r: np.concatenate([r, np.repeat(r[-1:], H - inalt, 0)])
    rz, rq = rand(z), rand(q)
    q = tot(rz) + (q - tot(rq)) * ((z[:inalt, :lat] - rz).std((0, 1)) / (q[:inalt, :lat] - rq).std((0, 1)))
    n = nori(H, w, 3, 0.34, 3, 1.6) - 0.5
    m = np.clip((np.interp(yy, [0, 60, 120, 230, 300, 430], [880, 850, 812, 806, 830, 800]) + 70 * n - xx) / 130 + 0.5, 0, 1)
    m = m * np.clip((np.interp(xx, [0, 150, 205, 275, 330], [430, 428, 396, 396, 424]) + 16 * n - yy) / 30 + 0.5, 0, 1)
    a[:H] = piramida(z, q.astype(np.float32), m[:, :, None].astype(np.float32))
    return a


def loc_muchie(im):
    """the left half of the sky is not the right one mirrored any more; the foot of the crag is laid again from the castle's own
    picture (locuri/mari/castel.png), with its one path; mist rises behind the edge of the hill, so that the crag stands far
    off in the valley: it stops on the edge's real outline, with its stones and tufts of grass in front"""
    a = _cer(_f(im))
    h, w = a.shape[:2]
    k, X, Y = 0.425, (lambda x: 1451 + (x - 930) * 0.425), (lambda y: 531 + (y - 60) * 0.425)            # from castel.png to this picture
    cas = np.asarray(Image.open(os.path.join(AICI, '..', 'locuri', 'mari', 'castel.png')).convert('RGB'))
    cas = cv2.warpAffine(cas, np.float32([[k, 0, X(0)], [0, k, Y(0)]]), (w, h), flags=cv2.INTER_AREA, borderMode=cv2.BORDER_REPLICATE).astype(np.float32)
    m = zona(h, w, [(X(x), Y(y)) for x, y in ((700, 470), (860, 400), (1000, 372), (1240, 372), (1480, 430), (1640, 440), (1830, 520), (1900, 700), (1860, 800), (1500, 800),
                                              (1000, 800), (640, 770), (520, 700), (520, 560))], 14)
    z = m[:, :, 0] > 0.5
    a = a * (1 - m) + ((cas - cas[z].mean(0)) * (a[z].std(0) / cas[z].std(0)) + a[z].mean(0)) * m
    # what was left of the painting's own two paths, and the bank of a stream at the crag's right: under the shrubs of the slope
    V, o = (lambda p: [(1150 + x / 1.7, 480 + y / 1.7) for x, y in p]), a.copy()
    a = petic(a, o, V([(505, 612), (560, 606), (622, 618), (612, 650), (585, 690), (548, 735), (505, 762), (470, 748), (468, 716), (505, 690), (520, 660)]), 62, 14, 4.0)
    a = petic(a, o, V([(1035, 640), (1075, 612), (1118, 630), (1122, 690), (1165, 715), (1222, 738), (1222, 768), (1150, 792), (1128, 762), (1090, 735), (1050, 700)]), -92, -4, 4.0)
    a = petic(a, o, V([(935, 606), (1000, 600), (1085, 608), (1095, 640), (1060, 690), (1010, 668), (960, 640)]), -160, 4, 4.0)
    a = petic(a, a.copy(), V([(1075, 575), (1130, 566), (1200, 570), (1222, 600), (1210, 642), (1130, 650), (1080, 625)]), 66, 6, 5.0)
    a = petic(a, a.copy(), [(1380.5, 697), (1382, 688), (1387, 680), (1390, 672), (1393.5, 664), (1396, 657.5), (1399, 657.5), (1401, 665), (1404, 673), (1407.5, 680),
                            (1407, 685), (1401.5, 688), (1400, 693), (1396, 698), (1388, 701)], -40, 4, 1.6, 7.0)                 # one of two twin firs, into the haze
    # the mist: thickest behind the edge, up to its outline
    u, v = _uv(h, w)
    muchie = np.interp(np.arange(w), [0, 476] + [p[0] for p in CREASTA], [h, h] + [p[1] for p in CREASTA]).astype(np.float32)
    lin = cv2.GaussianBlur(muchie[None, :], (0, 0), 34, borderType=cv2.BORDER_REPLICATE) / h
    vale = np.where(np.arange(w)[None, :] < 540, np.clip((lin - v) / 0.006, 0, 1),
                    1 - zona(h, w, [(520, 1530)] + CREASTA + [(2760, 838), (2760, 1530)], 0.9)[:, :, 0]).astype(np.float32)
    n, n2 = rasucit(nori(h, w, 5, 0.20, 6, 2.2), 9, 0.10), rasucit(nori(h, w, 15, 0.075, 5, 3.6), 19, 0.07)
    c = np.exp(-np.clip(lin - v, 0, 1) / (0.055 + 0.055 * n)) * (0.74 + 0.40 * n)
    c *= np.interp(u, [0.0, 0.28, 0.36, 0.55, 0.78, 1.0], [0.0, 0.25, 0.95, 1.0, 0.85, 0.55])
    jos = np.clip((v - 0.556 + 0.060 * (n2 - 0.5)) / 0.075, 0, 1) ** 1.2 * np.exp(-((u - 0.605) / 0.125) ** 4) * (0.58 + 0.42 * n)
    c = 1 - (1 - np.clip(c, 0, 0.90)) * (1 - 0.72 * np.clip(jos, 0, 1))
    c = (np.clip(c * (0.90 + 0.16 * n2), 0, 0.94) * vale)[:, :, None]
    deal = np.exp(-(((u - 0.575) / 0.12) ** 2 + ((v - 0.50) / 0.17) ** 2)) * vale
    val = np.clip(0.26 * deal + 0.06 * vale, 0, 1)[:, :, None]
    a = a * (1 - val) + np.array([150, 141, 140], np.float32) * val
    a = a * (1 - c) + np.array([158, 149, 147], np.float32) * (0.955 + 0.09 * n2)[:, :, None] * c
    return _im(ton(_smocuri(a, CREASTA, 1010, 2660, 70, 8), 1.10))


def _frunze(b, cutie):
    """the edges of the leaves against the fog laid again, without the dark line round them and the pale one beside it: two clean
    layers, the leaf's own colour and what lies behind it (fog, trunks in the fog), meet on the leaf's real edge"""
    x0, y0, x1, y1 = cutie
    z = b[y0:y1, x0:x1].copy()
    l, rb = z @ LUM, z[:, :, 0] - z[:, :, 2]
    spate = ((cv2.GaussianBlur(l, (0, 0), 1.2) > 98) & (cv2.GaussianBlur(rb, (0, 0), 1.2) < 8)).astype(np.uint8)
    spate = cv2.morphologyEx(spate, cv2.MORPH_OPEN, EL(5))
    S0 = _din(z, spate.astype(np.float32), 6.0)
    planta = np.clip((np.maximum(S0 @ LUM - l, rb - (S0[:, :, 0] - S0[:, :, 2])) - 14) / 18, 0, 1)       # what stands in front
    S1 = _din(z, (spate * (cv2.dilate((planta > 0.3).astype(np.uint8), EL(9)) == 0)).astype(np.float32), 3.0)
    m = np.zeros_like(l)                                       # the dark line: closed up, it takes the colour of a leaf, not of the fog
    for d in (5, 7, 9):
        li, lr = cv2.morphologyEx(l, cv2.MORPH_CLOSE, EL(d)), cv2.morphologyEx(rb, cv2.MORPH_CLOSE, EL(d))
        m = np.maximum(m, np.clip((li - l - 8) / 14, 0, 1) * np.clip((lr - 14) / 12, 0, 1) * (li < S0 @ LUM - 12))
    m *= cv2.dilate(spate, EL(11))
    frunza = ((planta > 0.6) & (rb > 20) & (l > 56) & (m < 0.25)).astype(np.uint8)
    m = np.clip(cv2.GaussianBlur(m.astype(np.float32), (0, 0), 0.8) * 1.5, 0, 1)[:, :, None]
    miez = z * (1 - m) + _din(z, frunza.astype(np.float32), 1.6) * m
    A = cv2.GaussianBlur(planta.astype(np.float32), (0, 0), 0.75)[:, :, None]
    pl = (planta > 0.5).astype(np.uint8)
    banda = cv2.dilate(cv2.dilate(pl, EL(3)) - cv2.erode(pl, EL(3)), EL(13)) * cv2.dilate(cv2.morphologyEx(frunza, cv2.MORPH_OPEN, EL(3)), EL(19))
    banda = cv2.GaussianBlur(banda.astype(np.float32), (0, 0), 1.8)[:, :, None]
    b[y0:y1, x0:x1] = z * (1 - banda) + (S1 * (1 - A) + miez * A) * banda
    return b


def ceata_deasa(im):
    """the fog and the three alike paths are painted: ceata_deasa_2.png, made from ceata_deasa_1.png, and the band with the middle
    path, the right mound and the right path from ceata_deasa_3.png, where they were painted once more. By code only: the foot
    of the tree at the right, where the fog was cut straight, painted again from the dry picture under one even fog; the edges
    of the leaves; a fern from the beech's picture over a smudge in the left mound; other ground before the right mound, where
    the left one's lay mirrored. The numbers are pixels of the 2720x1530 picture"""
    a, o, trei, fag = [_f(p) for p in [im] + [Image.open(os.path.join(AICI, 'generate', f + '.png')) for f in ('ceata_deasa_1', 'ceata_deasa_3', 'fag_cazut_1')]]
    h, w = a.shape[:2]
    unu = lambda p: np.dstack([p, np.ones(p.shape[:2], np.float32)])
    ne = lambda p, raza: cv2.GaussianBlur(p, (0, 0), raza)

    def ca_in_ceata(p, *cutii):
        """the dry painting p as it would look in the fog; how the colours change is measured in those boxes, by least squares"""
        u, v = [np.concatenate([q[y0:y1, x0:x1].reshape(-1, q.shape[2]) for x0, y0, x1, y1 in cutii]) for q in (ne(unu(o), 0.8), ne(a, 0.8))]
        return unu(p) @ np.linalg.lstsq(u, v, rcond=None)[0].astype(np.float32)
    trunchi = ca_in_ceata(o, (2230, 850, 2300, 960), (2150, 960, 2230, 1040))
    ferigi = ca_in_ceata(o, (2390, 930, 2500, 1080), (2330, 1040, 2420, 1110))
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    g = np.clip(((xx - 2373) * 192 + (yy - 904) * 180) / np.hypot(192, 180) / 120 + 0.46, 0, 1)[:, :, None]   # from the trunk to the ferns, slowly
    g = g * g * (3 - 2 * g)
    m = zona(h, w, [(2352, 850), (2420, 868), (2440, 905), (2392, 950), (2372, 985), (2330, 1010), (2320, 1060), (2262, 1110), (2200, 1118), (2196, 1080), (2246, 1010),
                    (2296, 960), (2320, 900)], 11)
    a = a * (1 - m) + (trunchi * (1 - g) + ferigi * g) * m
    a = _frunze(_frunze(a, (0, 0, 640, 620)), (1760, 0, 2720, 520))
    # the band painted the third time
    m = zona(h, w, [(1300, 738), (1420, 728), (1500, 738), (1524, 784), (1602, 798), (1688, 824), (1772, 836), (1868, 820), (1936, 784), (1980, 748), (2030, 728), (2084, 728),
                    (2170, 734), (2200, 750), (2202, 794), (2190, 850), (2164, 890), (2126, 924), (2102, 976), (2066, 1016), (2020, 1056), (1954, 1088), (1846, 1112),
                    (1700, 1108), (1590, 1094), (1490, 1086), (1360, 1086), (1266, 1072), (1176, 1044), (1118, 1010), (1108, 964), (1134, 910), (1176, 852), (1232, 796)], 9)
    a = a * (1 - m) + trei * m
    # the fern at the foot of the fallen beech: its root (660, 1000) comes to (1000, 985), 0.85 of its size
    la = lambda x, y: (1000 + (x - 660) * 0.85, 985 + (y - 1000) * 0.85)
    q = cv2.warpAffine(ne(fag, 0.35), np.float32([[0.85, 0, la(0, 0)[0]], [0, 0.85, la(0, 0)[1]]]), (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)
    m = zona(h, w, [la(x, y) for x, y in (
        (546, 866), (566, 868), (606, 896), (632, 934), (652, 930), (690, 890), (724, 878), (762, 886), (766, 900), (744, 930), (770, 938), (806, 934), (846, 952), (838, 966),
        (812, 976), (812, 1000), (826, 1030), (838, 1052), (820, 1064), (760, 1066), (700, 1072), (640, 1070), (600, 1056), (596, 1020), (614, 990), (612, 968), (594, 944),
        (568, 912), (548, 884))], 3)
    z = slice(760, 1160), slice(780, 1260)
    a[z] = piramida(a[z], ca_in_ceata(q, (620, 800, 900, 940))[z], m[z], 3)
    # the ground before the right mound: its leaves and furrows from a place of the dry picture that is not seen, the light stays
    q = ca_in_ceata(o, (1000, 1180, 1500, 1330))
    q = cv2.warpAffine(q - ne(q, 14), np.float32([[1, 0, 436], [0, 1, 180]]), (w, h), borderMode=cv2.BORDER_REFLECT)
    m = zona(h, w, [(1520, 1092), (1560, 1090), (1620, 1094), (1700, 1100), (1780, 1094), (1850, 1080), (1900, 1062), (1926, 1062), (1912, 1096), (1850, 1140), (1770, 1180),
                    (1670, 1208), (1580, 1208), (1520, 1176), (1496, 1130)], 7)
    return _im(a * (1 - m) + (ne(a, 14) + q * 1.18) * m)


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
    """the road of the overturned cart, at sunset, without the cart (only the part kept by the box in pregateste.py): where it
    lay come other places of the same painting, that this cut does not show: the trees, the wheat, the thistles and the
    grass from its far left, made smaller, and the tuft that grows by the sacks. The numbers are pixels of caruta_1.png"""
    a = _f(im)
    h, w = a.shape[:2]
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    fin = cv2.GaussianBlur(a, (0, 0), 0.5)
    ia = lambda mx, my: cv2.remap(fin, mx.astype(np.float32), my.astype(np.float32), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)

    def pune(b, q, puncte, moale, jur, contrast):
        """q laid in the polygon, in the light of the ground beside it (jur = a box of the picture with that light)"""
        m = zona(h, w, puncte, moale)
        q = (q - q[m[:, :, 0] > 0.5].mean(0)) * contrast + a[jur[1]:jur[3], jur[0]:jur[2]].mean((0, 1))
        return piramida(b, q, m)
    # the trees in the mist
    b = pune(a, ia(560 + (x - 1490) / 0.62, 430 + (y - 480) / 0.62), [(1420, 344), (1484, 344), (1500, 334), (1530, 324), (1560, 322), (1629, 322), (1674, 366), (1726, 436),
                                                                      (1752, 500), (1752, 560), (1420, 560)], 8, (1700, 400, 1900, 480), 0.80)
    # the tuft of grass, between the wheat's foot and the painting's own thistles
    b = pune(b, ia(640 + (x - 1768) / 0.72, 850 + (y - 680) / 0.72), [(1712, 640), (1744, 630), (1770, 634), (1800, 642), (1816, 660), (1820, 700), (1806, 724), (1776, 740),
                                                                      (1740, 750), (1712, 748), (1700, 740), (1704, 690)], 6, (1800, 680, 1900, 750), 0.95)
    # the wheat, from the edge of the field down to the grass: that field's edge on this one's
    xs = 97 + (x - 1500) / 0.70
    ys = np.interp(xs, [0, 200, 400, 500, 600, 700, 800, 900, 960], [424, 424, 426, 430, 436, 442, 448, 455, 462])
    ys = ys + (y - np.interp(x, [1380, 1500, 1782, 1900], [452, 470, 494, 512])) / 0.70
    b = pune(b, ia(xs, ys), [(1420, 440), (1500, 426), (1530, 416), (1580, 414), (1650, 420), (1704, 436), (1752, 462), (1766, 500), (1784, 560), (1784, 600), (1766, 626),
                             (1740, 632), (1728, 650), (1728, 690), (1718, 712), (1690, 730), (1668, 752), (1656, 780), (1650, 840), (1420, 840)], 6, (1800, 520, 1900, 700), 0.95)
    for dx, dy, p in ((26, -6, [(1934, 536), (1946, 536), (1946, 545), (1934, 545)]), (16, -5, [(1965, 535), (1981, 534), (1981, 543), (1965, 545)])):
        b = petic(b, b.copy(), p, dx, dy, 1.2)                                                            # small black dots in the wheat, like eyes
    return _im(ton(b, 1.10, 1.0, 0.96))


FINISAJE = {
    'capcane': capcane, 'fag_cazut': fag_cazut, 'apa_rea': apa_rea, 'vanatori': vanatori, 'foc_miriste': foc_miriste,
    'talpi': talpi, 'merinde_ude': merinde_ude, 'ceata_deasa': ceata_deasa, 'rupere_nori': rupere_nori,
    'intorsi': intorsi, 'loc_stana': loc_stana, 'loc_muchie': loc_muchie, 'apus': apus,
}
