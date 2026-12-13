"""A gold hourglass icon in relief, drawn here, for the fight panel's "Așteaptă" button (Wait, in place of Defend).

PROVISIONAL: drawn in code to match the other action icons (gold, embossed, with a dark brown outline), until the author
decides whether to generate one. No credits spent.

    python Tools/img/iconita_clepsidra.py Assets/Art/Interfata/Iconite/Asteapta.png
"""
import sys

import cv2
import numpy as np
from PIL import Image

S = 1024  # drawn at 4x, then brought down to 256 wide for smooth edges


def forma():
    m = np.zeros((S, S), np.uint8)
    # the two bars, top and bottom, with rounded ends
    for y0 in (110, 834):
        cv2.rectangle(m, (230, y0), (794, y0 + 80), 255, -1)
        cv2.circle(m, (230, y0 + 40), 40, 255, -1)
        cv2.circle(m, (794, y0 + 40), 40, 255, -1)
    # the side posts
    cv2.rectangle(m, (254, 190), (318, 834), 255, -1)
    cv2.rectangle(m, (706, 190), (770, 834), 255, -1)
    # the glass: two bulbs meeting at a narrow neck, drawn as a thick line
    sus = [(372, 200), (652, 200), (640, 300), (590, 400), (540, 470), (524, 512)]
    jos = [(x, S - y) for x, y in sus]
    curba = sus + [(500, 512)] + [(S - x, y) for x, y in reversed(sus)][1:]
    curba_j = jos + [(500, 512)] + [(S - x, y) for x, y in reversed(jos)][1:]
    for c in (curba, curba_j):
        cv2.polylines(m, [np.array(c, np.int32)], False, 255, 36, cv2.LINE_AA)
    # the sand: what is left in the top bulb, the thin stream, the heap at the bottom
    cv2.fillPoly(m, [np.array([(452, 400), (572, 400), (530, 468), (494, 468)], np.int32)], 255, cv2.LINE_AA)
    cv2.line(m, (512, 470), (512, 790), 255, 12, cv2.LINE_AA)
    cv2.fillPoly(m, [np.array([(404, 812), (620, 812), (560, 740), (512, 716), (464, 740)], np.int32)], 255, cv2.LINE_AA)
    return m


def main(out):
    m = forma().astype(np.float32) / 255.0
    # relief: a height from the distance to the edge, lit from the top left
    dist = cv2.distanceTransform((m > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    h = cv2.GaussianBlur(np.minimum(dist, 24.0), (0, 0), 4)
    gy, gx = np.gradient(h)
    n = np.dstack([-gx, -gy, np.full_like(h, 1.2)])
    n /= np.linalg.norm(n, axis=2, keepdims=True)
    lumina = np.array([-0.55, -0.65, 0.52])
    lumina /= np.linalg.norm(lumina)
    d = np.clip((n * lumina).sum(axis=2), 0, 1)
    # gold, lighter at the top left, deeper at the bottom right, as on the other icons
    yy, xx = np.mgrid[0:S, 0:S] / S
    t = np.clip(0.55 * yy + 0.45 * xx, 0, 1)[..., None]
    aur_sus = np.array([250, 222, 140], np.float32)
    aur_jos = np.array([176, 118, 38], np.float32)
    baza = aur_sus * (1 - t) + aur_jos * t
    culoare = baza * (0.42 + 0.8 * d[..., None]) + 150 * (d[..., None] ** 10)
    # fine scratches, like worn metal
    rng = np.random.default_rng(7)
    zgomot = cv2.GaussianBlur(rng.normal(0, 1, (S, S)).astype(np.float32), (0, 0), 1.2)
    culoare *= (1 + 0.05 * zgomot)[..., None]
    culoare = np.clip(culoare, 0, 255)
    # the dark brown outline around it
    contur = cv2.dilate((m > 0.5).astype(np.uint8) * 255, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (27, 27)))
    contur = cv2.GaussianBlur(contur.astype(np.float32) / 255.0, (0, 0), 1.5)
    maro = np.array([40, 22, 8], np.float32)
    rgb = maro * (1 - m[..., None]) + culoare * m[..., None]
    alfa = np.clip(np.maximum(contur, m), 0, 1)
    img = np.dstack([rgb, alfa * 255]).astype(np.uint8)
    # crop to what is seen, then bring it down
    ys, xs = np.where(alfa > 0.02)
    img = img[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    im = Image.fromarray(img, 'RGBA')
    w = 256
    im = im.resize((w, round(im.height * w / im.width)), Image.LANCZOS)
    im.save(out)
    print(f'saved {out} {im.size}')


if __name__ == '__main__':
    main(sys.argv[1])
