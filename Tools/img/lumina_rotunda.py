"""Puts a soft, round glow under the lights drawn in a picture, on a canvas made a little larger so they fade out whole.

Some drawings have a light around a hand (Elian's Razele arzătoare) drawn as a wisp of smoke-like light, close to the
picture's edge; once the background is cleaned away (curata_desen.py) its thin parts are half see-through, and on the
dark field they look like a bite taken out of the light, or a light cut off by the border. This adds transparent room
around the picture (--margine) and draws, under it, a round glow of the light's own colour at each light: where the
picture is opaque nothing changes; where it is see-through the round glow shows through, so the light reads whole and
round, fading out before the new border.

    python Tools/img/lumina_rotunda.py <in.png> <out.png> --margine 100,80 --lumina 0.866,0.101,0.085 --lumina 0.19,0.06,0.07
        [--tarie 0.9] [--culoare 250,229,190] [--estompare 60] [--puncte 0.151,0.045;0.864,0.108]

--margine: transparent pixels added at the top, and at each side (left and right alike, so the figure keeps its middle;
none at the bottom, so the feet stay where they were). --lumina: a light's middle (part of the width from the left,
part of the height from the top, in the picture as it comes in) and its radius, a part of its height; the glow fades
out at 1.6 times that. --estompare: over how many pixels a light cut by the old border (top, left, right) fades out
there, so no straight line is left where the drawing ended; only its see-through part, the figure stays. --puncte: points of the picture as it comes in (e.g. the ability's palme), printed again as
parts of the new picture. Also prints how much taller the picture got: the ability's size (parte) grows by as much.
"""
import argparse
import numpy as np
from PIL import Image


def main():
    p = argparse.ArgumentParser()
    p.add_argument('src'); p.add_argument('dst')
    p.add_argument('--margine', default='0,0')
    p.add_argument('--lumina', action='append', required=True)
    p.add_argument('--tarie', type=float, default=0.9)
    p.add_argument('--culoare', default='250,229,190')
    p.add_argument('--puncte', default='')
    p.add_argument('--estompare', type=float, default=60.0)
    a = p.parse_args()
    src = np.asarray(Image.open(a.src).convert('RGBA')).astype(np.float64) / 255.0
    h0, w0 = src.shape[:2]
    sus, lat = (int(v) for v in a.margine.split(','))
    # a light the drawing's border cut off ends in a straight line there: its see-through part fades out over the last
    # rows and columns (--estompare px) along the old border, so it melts into the round glow; the figure (opaque) stays
    fade = a.estompare
    if fade > 0:
        y0, x0 = np.mgrid[0:h0, 0:w0]
        rampa = np.clip(np.minimum.reduce([y0, x0, w0 - 1 - x0]) / fade, 0.0, 1.0)
        rampa = rampa * rampa * (3.0 - 2.0 * rampa)
        al = src[..., 3]
        tine = np.clip((al - 0.8) / 0.17, 0.0, 1.0)   # opaque: the hand, the sleeve, the core of the light
        src[..., 3] = al * (rampa + (1.0 - rampa) * tine)
    h, w = h0 + sus, w0 + 2 * lat
    im = np.zeros((h, w, 4))
    im[sus:, lat:lat + w0] = src
    yy, xx = np.mgrid[0:h, 0:w]
    edge = np.minimum.reduce([xx, w - 1 - xx, yy, h - 1 - yy]).astype(np.float64)
    g = np.zeros((h, w))
    for l in a.lumina:
        fx, fy, fr = (float(v) for v in l.split(','))
        cx, cy, r = lat + fx * w0, sus + fy * h0, fr * h0
        d = np.hypot(xx - cx, yy - cy) / r
        t = np.clip((d - 0.35) / (1.6 - 0.35), 0.0, 1.0)   # full in the middle, a long soft fall to nothing at 1.6 r
        g = np.maximum(g, a.tarie * (1.0 - t * t * (3.0 - 2.0 * t)) ** 1.6)
        room = min(cx, w - 1 - cx, cy) / r
        print(f'light {fx:.3f},{fy:.3f}: radius {r:.0f} px, {room:.2f} radii from the nearest new edge'
              + ('' if room >= 1.6 else ' (it reaches the edge: more --margine)'))
    g *= np.clip(edge / 4.0, 0.0, 1.0)   # never cut by the border
    col = np.array([float(v) for v in a.culoare.split(',')]) / 255.0
    fa = im[..., 3]
    oa = fa + g * (1.0 - fa)
    rgb = (im[..., :3] * fa[..., None] + col * (g * (1.0 - fa))[..., None]) / np.maximum(oa, 1e-6)[..., None]
    out = np.dstack([rgb, oa])
    Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.dst)
    print(f'{a.dst}: {w0}x{h0} -> {w}x{h}; taller by x{h / h0:.4f} (multiply the size, parte, by that)')
    if a.puncte:
        nou = []
        for q in a.puncte.split(';'):
            fx, fy = (float(v) for v in q.split(','))
            nou.append(f'{(lat + fx * w0) / w:.3f},{(sus + fy * h0) / h:.3f}')
        print('points in the new picture: ' + ';'.join(nou))


if __name__ == '__main__':
    main()
