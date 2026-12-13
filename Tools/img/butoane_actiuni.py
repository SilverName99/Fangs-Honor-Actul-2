"""The three action buttons of the fight panel (Așteaptă, Schimbă locul, Fugi), from the author's sheet of three
(made by him, 14 December 2026), which is opaque, on a white to light grey ground: the ground is taken away (a flood from
the edges over the light, grey pixels), what is left of the soft shadow under them becomes a faint dark shadow, and the
sheet is cut along its empty columns into the three buttons, each cropped to what shows.

Usage (from the project folder):
  python Tools/img/butoane_actiuni.py Surse/Interfata/generate/butoane_actiuni.png Assets/Art/Interfata/Panou
"""
import os
import sys
from collections import deque
import numpy as np
from PIL import Image

NUME = ['ButonAsteapta.png', 'ButonSchimba.png', 'ButonFugi.png']


def fara_fond(im):
    a = np.array(im.convert('RGB')).astype(np.float32)
    h, w = a.shape[:2]
    lum = a.mean(axis=2)
    sat = a.max(axis=2) - a.min(axis=2)
    fond = (sat < 22) & (lum > 120)            # the light grey ground and its soft shadow
    viz = np.zeros((h, w), bool)
    q = deque()
    for x in range(w):
        for y in (0, h - 1):
            if fond[y, x] and not viz[y, x]:
                viz[y, x] = True
                q.append((y, x))
    for y in range(h):
        for x in (0, w - 1):
            if fond[y, x] and not viz[y, x]:
                viz[y, x] = True
                q.append((y, x))
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < h and 0 <= nx < w and fond[ny, nx] and not viz[ny, nx]:
                viz[ny, nx] = True
                q.append((ny, nx))
    # the ground's own brightness, column by column (white on the left, greyer on the right): the darker than it, the more shadow
    alb = np.array([np.percentile(lum[viz[:, x], x], 90) if viz[:, x].any() else 250 for x in range(w)], np.float32)
    umbra = np.clip((alb[None, :] - lum) / alb[None, :] * 1.6, 0, 1) * 0.7
    out = np.zeros((h, w, 4), np.uint8)
    out[..., :3] = np.where(viz[..., None], 0, a).astype(np.uint8)
    out[..., 3] = np.where(viz, (umbra * 255).astype(np.uint8), 255)
    return out


def main():
    src, dst = sys.argv[1], sys.argv[2]
    a = fara_fond(Image.open(src))
    goale = (a[..., 3] < 40).all(axis=0)
    bucati, x, w = [], 0, a.shape[1]
    while x < w:
        if goale[x]:
            x += 1
            continue
        x0 = x
        while x < w and not goale[x]:
            x += 1
        if x - x0 > 40:
            bucati.append((x0, x))
    if len(bucati) != 3:
        raise SystemExit(f'expected 3 buttons, found {len(bucati)}: {bucati}')
    os.makedirs(dst, exist_ok=True)
    for (x0, x1), nume in zip(bucati, NUME):
        b = a[:, x0:x1]
        ys = np.nonzero((b[..., 3] > 40).any(axis=1))[0]
        b = b[max(0, ys.min() - 2):ys.max() + 3]
        Image.fromarray(b, 'RGBA').save(os.path.join(dst, nume))
        print(nume, b.shape[1], 'x', b.shape[0])


if __name__ == '__main__':
    main()
