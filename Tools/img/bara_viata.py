"""The health and armour bar over the fighters, from the author's two pictures (14 December 2026): the bar full (red
health, grey armour at its right end) and the bar empty (the bronze frame round a dark inside).

Makes four pieces, in Assets/Art/Interfata/Bara/:
- BaraGoala.png: the empty bar, cut to what shows: the bar's back (the dark inside shows where health is lost);
- BaraRama.png: the same frame with its opening made see-through: laid over the fills, its bevelled ends cut their
  corners and its inner shadow line runs over them, as in the picture;
- BaraViata.png: the red of the full bar (a strip from inside it), stretched in the game to the health left;
- BaraArmura.png: the grey of the full bar's end, mirrored along so it is as long as the red, for the armour.
It prints where the opening lies in the cut bar (parts of its width and height), for the game (InterfataLupta).

    python Tools/img/bara_viata.py [Surse/Interfata/bara_plina.png] [Surse/Interfata/bara_goala.png]
"""
import os
import sys
import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Bara')
LATIME = 640   # the frame's width in the game's picture (shown at about 150 px: room for big screens)


def main():
    plina = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, 'Surse', 'Interfata', 'bara_plina.png')
    goala = sys.argv[2] if len(sys.argv) > 2 else os.path.join(ROOT, 'Surse', 'Interfata', 'bara_goala.png')
    p = np.asarray(Image.open(plina).convert('RGBA')).astype(np.float32)
    g = np.asarray(Image.open(goala).convert('RGBA')).astype(np.float32)
    assert p.shape == g.shape, 'the two bars are drawn on the same canvas'

    # what shows of the empty bar (both are drawn in the same place)
    ys, xs = np.nonzero(g[..., 3] > 20)
    y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1

    # the opening: the red and grey of the full bar, measured from the bar's middle outwards. Down the middle column,
    # the run of red through the middle row gives its top and bottom; along each of those rows, from the middle to each
    # side, as far as the fill goes (a short dark gap, such as the line between the red and the grey, is crossed)
    r, gg, b = p[..., 0], p[..., 1], p[..., 2]
    # by hue, not brightness: the red's darker patches are red still (the bronze has its green at more than half its red)
    rosu = (r > 45) & (gg < 0.35 * r) & (b < 0.4 * r)
    gri = (np.abs(r - gg) < 20) & (np.abs(gg - b) < 20) & (r > 60)
    umplut = rosu | gri
    xm, ym = (x0 + x1) // 2, (y0 + y1) // 2
    oy0 = ym
    while oy0 > y0 and rosu[oy0 - 1, xm]: oy0 -= 1
    oy1 = ym + 1
    while oy1 < y1 and rosu[oy1, xm]: oy1 += 1

    def capat(y, pas, salt=10):
        x, gol_ = xm, 0
        ultim = xm
        while x0 <= x + pas < x1:
            x += pas
            if umplut[y, x]: ultim, gol_ = x, 0
            else:
                gol_ += 1
                if gol_ > salt: break
        return ultim

    gol = np.zeros(umplut.shape, bool)
    for y in range(oy0, oy1):
        gol[y, capat(y, -1):capat(y, 1) + 1] = True
    ox = np.nonzero(gol.any(0))[0]
    ox0, ox1 = ox.min(), ox.max() + 1

    # the frame over the fills: the empty bar with its opening see-through, but for a soft inner rim of 3 px (the
    # frame's shadow on the fill), faded in
    alfa = g[..., 3].copy()
    dist = np.zeros(gol.shape, np.float32)   # how far inside the opening, in px (to 4)
    inside = gol.copy()
    for k in range(1, 5):
        er = inside.copy()
        er[1:, :] &= inside[:-1, :]; er[:-1, :] &= inside[1:, :]; er[:, 1:] &= inside[:, :-1]; er[:, :-1] &= inside[:, 1:]
        dist[er] = k
        inside = er
    margine = np.clip(1.0 - dist / 3.0, 0.0, 1.0)   # 1 on the rim, 0 three px in
    alfa = np.where(gol, alfa * margine * 0.85, alfa)
    rama = g.copy()
    rama[..., 3] = alfa

    def taie(a):
        return a[y0:y1, x0:x1]

    def mic(a, w):
        im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')
        return im.resize((w, max(1, round(w * im.height / im.width))), Image.LANCZOS)

    os.makedirs(OUT, exist_ok=True)
    mic(taie(g), LATIME).save(os.path.join(OUT, 'BaraGoala.png'))
    mic(taie(rama), LATIME).save(os.path.join(OUT, 'BaraRama.png'))

    # the red: the strip of the opening's height, from its straight middle part (past the bevels, before the grey)
    iy0, iy1 = oy0 + 2, oy1 - 2
    rx = np.nonzero(rosu[(oy0 + oy1) // 2, ox0:ox1])[0] + ox0
    bevel = (oy1 - oy0)
    rosu_strip = p[iy0:iy1, rx.min() + bevel:rx.max() - 6].copy()
    rosu_strip[..., 3] = 255
    h_in = round(LATIME * (oy1 - oy0) / (x1 - x0))
    w_in = round(LATIME * (ox1 - ox0) / (x1 - x0))
    Image.fromarray(rosu_strip.astype(np.uint8), 'RGBA').resize((w_in, h_in), Image.LANCZOS).save(os.path.join(OUT, 'BaraViata.png'))

    # the grey: its straight part (between the dark line after the red and the bevel at the end), mirrored along
    gx = np.nonzero(gri[(oy0 + oy1) // 2, ox0:ox1])[0] + ox0
    bucata = p[iy0:iy1, gx.min() + 6:gx.max() - bevel].copy()
    bucata[..., 3] = 255
    sir, k = [], 0
    while sum(x.shape[1] for x in sir) < rosu_strip.shape[1]:
        sir.append(bucata if k % 2 == 0 else bucata[:, ::-1]); k += 1
    gri_strip = np.concatenate(sir, axis=1)[:, :rosu_strip.shape[1]]
    Image.fromarray(gri_strip.astype(np.uint8), 'RGBA').resize((w_in, h_in), Image.LANCZOS).save(os.path.join(OUT, 'BaraArmura.png'))

    W, H = x1 - x0, y1 - y0
    print(f'bar {W}x{H} (aspect {W / H:.3f}) -> {LATIME}x{round(LATIME * H / W)}; fills {w_in}x{h_in}')
    print(f'opening in the bar: x {(ox0 - x0) / W:.4f}-{(ox1 - x0) / W:.4f}, y from the bottom {(y1 - oy1) / H:.4f}-{(y1 - oy0) / H:.4f}')


if __name__ == '__main__':
    main()
