"""A wide sheet of parchment for the road's interface (the road sheet, the road's band, the camp's panel), made from
Act 1's own page of the start menu (Assets/Resources/Actul1/ui_meniu_principal_panou.png), which is tall and has the
candle's light in a corner: its torn edges, its gold line and corners, its paper. Nothing is painted anew, and Act 1's
picture stays as it is.

    python Tools/img/foaie_lata.py [the folder it is written into]

It is stretched in the game by its middle (9-slice, the borders in Assets/Scripts/Interfata/Pergament.cs: MARGINE here).
"""
import os
import sys

import numpy as np
from PIL import Image

SURSA = 'Assets/Resources/Actul1/ui_meniu_principal_panou.png'
OUT = sys.argv[1] if len(sys.argv) > 1 else 'Assets/Resources/Actul1'
W, H = 1400, 420
MARGINE = 72        # the corner, with its ornament: what the 9-slice never stretches
TREC = 26           # how long one piece fades into the next


def lin(x):
    return np.where(x <= 0.04045, x / 12.92, ((x + 0.055) / 1.055) ** 2.4)


def srgb(x):
    x = np.clip(x, 0, 1)
    return np.where(x <= 0.0031308, x * 12.92, 1.055 * x ** (1 / 2.4) - 0.055)


def neted(a, r):
    """A wide soft blur (three boxes), the edges repeated."""
    for _ in range(3):
        for ax in (0, 1):
            k = np.pad(a, [(r, r) if i == ax else (0, 0) for i in range(a.ndim)], mode='edge')
            c = np.cumsum(k, ax)
            c = np.concatenate([np.zeros_like(np.take(c, [0], ax)), c], ax)
            n = a.shape[ax]
            a = (np.take(c, np.arange(2 * r + 1, 2 * r + 1 + n), ax) - np.take(c, np.arange(0, n), ax)) / (2 * r + 1)
    return a


def aliniate(bucati):
    """The pieces' gold line on one row: the picture's edges have it a pixel or two apart."""
    def rand(b):
        l = b[14:58, :, :3].sum(-1).mean(1)
        return 14 + int(np.argmin(l - neted(l[:, None], 6)[:, 0]))
    r0 = rand(bucati[-1])
    r = []
    for b in bucati:
        d = r0 - rand(b)
        r.append(b if d == 0 else np.concatenate([np.repeat(b[:1] * 0, d, 0), b[:-d]], 0) if d > 0 else np.concatenate([b[-d:], np.repeat(b[-1:], -d, 0)], 0))
    return r


def lipite(bucati, lung):
    """Pieces of one height laid one after another, each fading into the next; the ones between the first and the last
    are cut so that the whole has this length."""
    nevoie = lung - bucati[0].shape[1] - bucati[-1].shape[1] + 2 * TREC
    mij, i = None, 0
    while len(bucati) > 2 and (mij is None or mij.shape[1] < nevoie):
        b = bucati[1 + i % (len(bucati) - 2)]
        i += 1
        mij = b if mij is None else topite(mij, b)
    r = bucati[0] if mij is None else topite(bucati[0], mij[:, :nevoie])
    return topite(r, bucati[-1])


def topite(a, b):
    t = np.linspace(0, 1, TREC)[None, :, None]
    t = t * t * (3 - 2 * t)
    return np.concatenate([a[:, :-TREC], a[:, -TREC:] * (1 - t) + b[:, :TREC] * t, b[:, TREC:]], 1)


def main():
    p = np.asarray(Image.open(SURSA).convert('RGBA'), np.float32) / 255
    h, w = p.shape[:2]
    p = np.concatenate([lin(p[..., :3]) * p[..., 3:], p[..., 3:]], -1)   # premultiplied, linear
    M = MARGINE

    # the page's frame, each half of an edge with its own corner, as they are on the page (the top left one, where the
    # candle's light is, is the bottom left one turned over); between the halves, more of the same edge
    d = w // 2 - 34   # (short of the diamond in the middle)
    jos = [p[h - M:, :d], p[h - M:, w - d + 40:w - M - 20], p[h - M:, M + 20:d - 40][:, ::-1], p[h - M:, w - d:]]
    sus = [p[h - M:, :d][::-1], p[:M, w - d + 40:w - M - 20][:, ::-1], p[:M, w - d + 40:w - M - 20], p[:M, w - d:]]
    jos = lipite([b[::-1] for b in aliniate([b[::-1] for b in jos])], W)
    sus = lipite(aliniate(sus), W)
    n = H // 2 + TREC // 2
    st = lipite([p[h - n:, :M][::-1].swapaxes(0, 1), p[h - n:, :M].swapaxes(0, 1)], H).swapaxes(0, 1)
    dr = lipite([b[::-1] for b in aliniate([p[:n, w - M:].swapaxes(0, 1)[::-1], p[h - n:, w - M:].swapaxes(0, 1)[::-1]])], H).swapaxes(0, 1)

    # the paper: the middle of the page, its own slow light and shade taken out, laid side by side
    q = p[360:360 + H, 90:w - 90, :3]
    lent = neted(q, 60)
    ton = lent.mean((0, 1))
    q = q / lent * ton
    hartie = lipite([q[:, :500], q[::-1][:, 100:600], q[:, -500:]], W)
    # darker towards the edges, as the page is
    y, x = np.mgrid[0:H, 0:W].astype(np.float32) + 0.5
    dist = np.minimum(np.minimum(x, W - x), np.minimum(y, H - y))
    v = 1 - 0.34 * np.exp(-dist / 46)
    cald = np.stack([v ** 0.75, v, v ** 1.35], -1)
    o = np.concatenate([hartie * cald, np.ones((H, W, 1), np.float32)], -1)

    rama = np.zeros_like(o)
    rama[:, :M], rama[:, W - M:] = st, dr
    rama[H - M:], rama[:M] = jos, sus
    # the frame whole at its line, fading into the paper just inside it (rounder at the corners, round their ornament)
    colt = np.hypot(np.maximum(0, M - np.minimum(x, W - x)), np.maximum(0, M - np.minimum(y, H - y)))
    r = np.where((np.minimum(x, W - x) < M) & (np.minimum(y, H - y) < M), M - colt * 0.92, dist)
    t = np.clip((r - 34) / (M - 38), 0, 1)[..., None]
    t = t * t * (3 - 2 * t)
    o = rama * (1 - t) + o * t

    a = np.clip(o[..., 3:], 1e-6, 1)
    im = np.concatenate([srgb(o[..., :3] / a), np.clip(o[..., 3:], 0, 1)], -1)
    os.makedirs(OUT, exist_ok=True)
    f = os.path.join(OUT, 'ui_foaie_lata.png').replace('\\', '/')
    Image.fromarray((im * 255 + 0.5).astype(np.uint8)).save(f)
    print(f, f'{W}x{H}, 9-slice {M}')


if __name__ == '__main__':
    main()
