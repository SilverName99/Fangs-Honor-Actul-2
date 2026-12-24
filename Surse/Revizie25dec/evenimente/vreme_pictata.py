"""The weather painted by code over the event pictures (no credits): fine or heavy rain, thick fog, dusk.

It imitates what the game already shows (Surse/Fundaluri/Padure/padure_vreme.txt, padure_momente.txt) and Act 1's own painted
rain (Intoarcerea/drum_intoarcere_ploaie.png): thin, pale, slightly slanted streaks that show on the dark things and vanish
on the bright sky. Used by ../pregateste.py; every function takes and returns an RGB picture and is repeatable (fixed seed).
"""
import cv2
import numpy as np
from PIL import Image


def _f(im):
    return np.asarray(im.convert('RGB')).astype(np.float32)


def _im(a):
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def nori(h, w, samanta, scari=((0.30, 1.0), (0.14, 0.55), (0.06, 0.30)), latire=1.7):
    """soft cloudy noise 0..1, wider than tall (fog lies in sheets)"""
    rng = np.random.default_rng(samanta)
    out = np.zeros((h, w), np.float32)
    for s, t in scari:
        ph, pw = max(3, int(round(1 / s))), max(3, int(round(w / h / s / latire)))
        out += t * cv2.resize(rng.random((ph + 3, pw + 3)).astype(np.float32), (w, h), interpolation=cv2.INTER_CUBIC)
    out -= out.min()
    return out / out.max()


def _dungi(h, w, cate, lungime, gros, unghi, rng, putere, sus=0.0, jos=1.0):
    """one layer of falling streaks, each with a soft tail; 0..1"""
    k = 4                                        # drawn 4 times larger in x, so that a streak can be thinner than a pixel
    strat = np.zeros((h, w), np.float32)
    dx = np.tan(np.radians(unghi))
    # drawn in a few tones, so that the streaks are not all alike
    for ton in range(4):
        c = np.zeros((h, w * k), np.uint8)
        n = cate // 4
        x = rng.uniform(-0.06 * w, 1.06 * w, n)
        y = rng.uniform(sus * h - lungime, jos * h, n)
        lg = lungime * rng.uniform(0.55, 1.35, n)
        for i in range(n):
            p0 = (int((x[i] + dx * 0) * k), int(y[i]))
            p1 = (int((x[i] + dx * lg[i]) * k), int(y[i] + lg[i]))
            cv2.line(c, p0, p1, 255, max(1, int(round(gros * k))), cv2.LINE_AA)
        c = cv2.resize(c, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255
        strat = np.maximum(strat, c * (0.45 + 0.18 * ton))
    # the tail: a blur along the fall
    m = max(3, int(lungime * 0.35)) | 1
    nucleu = np.zeros((m, m), np.float32)
    cv2.line(nucleu, (int(m / 2 - dx * m / 2), 0), (int(m / 2 + dx * m / 2), m - 1), 1.0, 1, cv2.LINE_AA)
    strat = cv2.filter2D(strat, -1, nucleu / nucleu.sum())
    return np.clip(strat * putere, 0, 1)


def vreme(a, lumina, gri):
    """the light of a grey sky: weaker and a little colder; gri = how much of the colour goes"""
    l = (a @ np.array([0.299, 0.587, 0.114], np.float32))[:, :, None]
    rece = np.array([0.955, 0.995, 1.05], np.float32)
    return (a * (1 - gri) + l * rece * gri) * lumina


def ploaie(im, tarie=0.45, lumina=0.86, gri=0.35, ceata=0.10, unghi=7, samanta=5, stropi=None, jos=1.0):
    """rain: tarie 0..1 (0.45 = the fine rain of the game, 1 = the cloudburst); stropi = (y0, y1) as parts of the height,
    where the drops hit the ground and jump"""
    a = _f(im)
    h, w = a.shape[:2]
    s = h / 1080
    rng = np.random.default_rng(samanta)
    a = vreme(a, lumina, gri)
    if ceata > 0:
        v = ceata * (0.55 + 0.45 * nori(h, w, samanta + 1))[:, :, None] * np.linspace(1.0, 0.45, h)[:, None, None]
        a = a * (1 - v) + np.array([150, 158, 166], np.float32) * v
    straturi = [  # how many, length, thickness, strength
        (int(5200 * tarie), 26 * s, 0.55 * s, 0.34),
        (int(2100 * tarie), 52 * s, 0.75 * s, 0.50),
        (int(620 * tarie), 96 * s, 1.05 * s, 0.62),
    ]
    if tarie > 0.7:
        straturi.append((int(170 * tarie), 190 * s, 1.7 * s, 0.50))
    p = np.zeros((h, w), np.float32)
    for n, lg, gr, pt in straturi:
        p = 1 - (1 - p) * (1 - _dungi(h, w, n, lg, gr, unghi, rng, pt * 1.55, jos=jos))
    # a pale streak shows on the dark and is lost on the bright
    l = cv2.GaussianBlur((a @ np.array([0.299, 0.587, 0.114], np.float32)) / 255, (0, 0), 10 * s)
    p *= np.clip(1.10 - 1.15 * l, 0.12, 1)
    a = a * (1 - 0.72 * p[:, :, None]) + np.array([196, 206, 216], np.float32) * 0.72 * p[:, :, None]
    if stropi:
        a = _stropi(a, stropi, int(900 * tarie), rng, s)
    return _im(a)


def _stropi(a, banda, cati, rng, s):
    """the small crowns that the drops raise on the wet ground"""
    h, w = a.shape[:2]
    c = np.zeros((h, w), np.uint8)
    for _ in range(cati):
        t = rng.random()
        y = (banda[0] + (banda[1] - banda[0]) * t ** 0.8) * h
        x = rng.uniform(0, w)
        r = (1.6 + 5.2 * t) * s * rng.uniform(0.6, 1.2)
        cv2.ellipse(c, (int(x), int(y)), (max(1, int(r)), max(1, int(r * 0.34))), 0, 0, 360, int(rng.uniform(70, 150)), 1, cv2.LINE_AA)
        for _ in range(rng.integers(1, 4)):
            u = rng.uniform(-0.9, 0.9)
            cv2.line(c, (int(x + u * r * 0.5), int(y)), (int(x + u * r * 1.3), int(y - r * rng.uniform(0.8, 1.7))), int(rng.uniform(90, 200)), 1, cv2.LINE_AA)
    m = cv2.GaussianBlur(c, (0, 0), 0.6 * s).astype(np.float32)[:, :, None] / 255 * 0.75
    return a * (1 - m) + np.array([206, 214, 222], np.float32) * m


def ceata(im, departe, tarie=1.0, lumina=0.9, gri=0.5, culoare=(158, 164, 166), samanta=11):
    """fog: departe = map 0..1 of how far each thing is (1 = far, gone); the fog eats the far things and only veils the near ones"""
    a = vreme(_f(im), lumina, gri)
    h, w = a.shape[:2]
    d = np.asarray(departe, np.float32)
    n = nori(h, w, samanta)
    v = np.clip(d * (0.80 + 0.40 * n) * tarie, 0, 1)[:, :, None]
    luminos = np.linspace(1.05, 0.93, h)[:, None, None]        # a little brighter towards the sky
    return _im(a * (1 - v) + np.array(culoare, np.float32) * luminos * v)


def seara(im, jos=0.80, umbra=0.5, cald=(255, 176, 118), rece=(92, 84, 122), sursa=(0.5, 0.42), raza=0.55):
    """dusk, as in the game's „Seara": the bright things take the low warm light, the shadows go cold; sursa = where the light
    still is (parts of the width and height), raza = how far it reaches"""
    a = _f(im)
    h, w = a.shape[:2]
    l = (a @ np.array([0.299, 0.587, 0.114], np.float32)) / 255
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    r = np.sqrt(((xx / w - sursa[0]) * w / h) ** 2 + (yy / h - sursa[1]) ** 2) / raza
    g = np.exp(-r * r)[:, :, None]
    t = np.clip(l * 1.35, 0, 1)[:, :, None]
    ton = np.array(rece, np.float32) / 255 * 1.25 * (1 - t) + np.array(cald, np.float32) / 255 * 1.02 * t
    b = a * ton * (jos * (1 - umbra) + (jos + 0.30) * umbra * 2 * g * 0.5 + jos * umbra * 0.35)
    return _im(b)
