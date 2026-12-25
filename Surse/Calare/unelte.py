"""Small painting tools for cutting the riding pictures into pieces (used by zimbrac_bucati.py and cal_bucati.py).

Everything works on float RGBA pictures (0..255) of the whole canvas; a mask is a float 0..1 of the canvas' size.
"""
import cv2
import numpy as np
from PIL import Image


def citeste(path):
    return np.array(Image.open(path).convert("RGBA")).astype(np.float32)


def scrie(a, path):
    Image.fromarray(np.clip(a + .5, 0, 255).astype(np.uint8)).save(path)


def poligon(p, forma, moale=0):
    """The inside of a polygon: a smooth edge one pixel wide, or, with moale, a soft one that many pixels to each side."""
    H, W = forma
    if moale:
        m = np.zeros((H, W), np.uint8)
        cv2.fillPoly(m, [np.array(p, np.int32)], 1)
        d = cv2.distanceTransform(m, cv2.DIST_L2, 5) - cv2.distanceTransform(1 - m, cv2.DIST_L2, 5)
        t = np.clip((d + moale) / (2 * moale), 0, 1)
        return (t * t * (3 - 2 * t)).astype(np.float32)
    s = 4
    q = np.array(p, np.float32)
    x0, y0 = np.floor(q.min(0)).astype(int) - 2
    x1, y1 = np.ceil(q.max(0)).astype(int) + 3
    m = np.zeros(((y1 - y0) * s, (x1 - x0) * s), np.uint8)
    cv2.fillPoly(m, [np.round((q - (x0, y0) + .5) * s - .5).astype(np.int32)], 255)
    m = cv2.resize(m, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA).astype(np.float32) / 255
    out = np.zeros((H, W), np.float32)
    a, b, c, d = max(x0, 0), max(y0, 0), min(x1, W), min(y1, H)
    out[b:d, a:c] = m[b - y0:d - y0, a - x0:c - x0]
    return out


def distanta(linie, forma, deschis=True):
    """Distance of every pixel to a line through points."""
    m = np.ones(forma, np.uint8)
    cv2.polylines(m, [np.array(linie, np.int32)], not deschis, 0, 1)
    return cv2.distanceTransform(m, cv2.DIST_L2, 5)


def peste(jos, sus):
    """One picture over another."""
    a = sus[..., 3:4] / 255
    b = jos[..., 3:4] / 255
    o = a + b * (1 - a)
    rgb = (sus[..., :3] * a + jos[..., :3] * b * (1 - a)) / np.maximum(o, 1e-4)
    return np.concatenate([np.where(o > 0, rgb, 0), o * 255], 2).astype(np.float32)


def cu_masca(a, m):
    b = a.copy()
    b[..., 3] = b[..., 3] * m
    return b


def amesteca(a, b, m):
    """a where m = 0, b where m = 1 (premultiplied in between)."""
    m = m[..., None]
    pa, pb = a[..., 3:4] / 255 * (1 - m), b[..., 3:4] / 255 * m
    o = pa + pb
    rgb = (a[..., :3] * pa + b[..., :3] * pb) / np.maximum(o, 1e-4)
    return np.concatenate([np.where(o > 0, rgb, 0), o * 255], 2).astype(np.float32)


def muta(a, dx, dy):
    """The picture moved by whole pixels (what lay at (x - dx, y - dy) comes to (x, y))."""
    M = np.array([[1, 0, dx], [0, 1, dy]], np.float32)
    return cv2.warpAffine(a, M, (a.shape[1], a.shape[0]), flags=cv2.INTER_NEAREST, borderValue=(0, 0, 0, 0))


def intinde(a, regiune, raza=9):
    """Fills a region (bool) of the picture from its own edges (inpainting), opaque."""
    b = a.copy()
    ys, xs = np.where(regiune)
    if len(ys) == 0:
        return b
    y0, y1, x0, x1 = max(ys.min() - 60, 0), ys.max() + 61, max(xs.min() - 60, 0), xs.max() + 61
    s = b[y0:y1, x0:x1]
    r = regiune[y0:y1, x0:x1]
    gol = (r | (s[..., 3] < 235)).astype(np.uint8)
    p = cv2.inpaint(np.ascontiguousarray(np.clip(s[..., :3], 0, 255).astype(np.uint8)), gol, raza, cv2.INPAINT_TELEA)
    s[r, :3] = p[r]
    s[r, 3] = 255
    return b


def blana(a, regiune, samanta=1, tarie=9.0, unghi=70):
    """A little of the coat's grain over a filled region (bool), so that it is not smooth: short strokes along a direction."""
    H, W = regiune.shape
    n = np.random.default_rng(samanta).normal(0, 1, (H, W)).astype(np.float32)
    k = np.zeros((13, 13), np.float32)
    cv2.line(k, (6 - int(round(5 * np.cos(np.radians(unghi)))), 6 + int(round(5 * np.sin(np.radians(unghi))))),
             (6 + int(round(5 * np.cos(np.radians(unghi)))), 6 - int(round(5 * np.sin(np.radians(unghi))))), 1, 1)
    n = cv2.filter2D(n, -1, k / k.sum())
    n = n / n.std() * tarie
    w = cv2.GaussianBlur(regiune.astype(np.float32), (0, 0), 3)[..., None]
    lum = a[..., :3].mean(2, keepdims=True) / 100
    b = a.copy()
    b[..., :3] = np.clip(b[..., :3] + n[..., None] * w * np.clip(lum, .3, 1.4) * np.array([1.15, .85, .6], np.float32), 0, 255)
    return b


def lumina(a, k, m=None, culoare=(1, 1, 1)):
    """Brightness times k (where m says)."""
    b = a.copy()
    f = 1 + (np.array(culoare, np.float32) * k - 1) * (1 if m is None else m[..., None])
    b[..., :3] = np.clip(b[..., :3] * f, 0, 255)
    return b


def curata(a, jos=10, sus=247):
    b = a.copy()
    al = b[..., 3]
    b[..., 3] = np.where(al >= sus, 255, np.where(al <= jos, 0, al))
    b[b[..., 3] == 0] = 0
    return b


def intreg(a, cate=1, prag=20):
    """Only the largest connected parts of a piece: crumbs of its neighbours go."""
    m = (a[..., 3] > prag).astype(np.uint8)
    n, lab, st, _ = cv2.connectedComponentsWithStats(m, connectivity=8)
    if n <= cate + 1:
        return a
    mari = 1 + np.argsort(-st[1:, cv2.CC_STAT_AREA])[:cate]
    tine = cv2.dilate(np.isin(lab, mari).astype(np.uint8), np.ones((5, 5))) > 0
    b = a.copy()
    b[~tine] = 0
    return b


def nuanta(a, lum, sat):
    """The whole piece a little darker and calmer: brightness times lum, colour times sat around its own grey."""
    b = a.copy()
    g = (b[..., :3] @ np.array([.30, .59, .11], np.float32))[..., None]
    b[..., :3] = np.clip((g + (b[..., :3] - g) * sat) * lum, 0, 255)
    return b


def castig(a, rgb, m=None):
    """Each colour times its own number (where m says): a figure's tint brought to that of another drawing of the same person."""
    return lumina(a, 1.0, m, rgb)
