# -*- coding: utf-8 -*-
"""Dovada: desenează foile din nou DOAR din piese/ și piese/piese.json (plus literele) și le compară cu imaginile alese.
Rulare: python refa.py <unde se scriu> [ecran magazin sase ...]"""
import os, sys, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
AICI = os.path.dirname(os.path.abspath(__file__)); PI = AICI + '/piese/'; J = json.load(open(PI + 'piese.json', encoding='utf-8'))
S = 2; W, H = J['ecran']; UNDE = sys.argv[1]
FT = {'Cinzel': os.path.abspath(AICI + '/../../../../Assets/Fonts/Cinzel/Cinzel.ttf'), 'Georgia': 'C:/Windows/Fonts/georgia.ttf', 'Georgia Bold': 'C:/Windows/Fonts/georgiab.ttf', 'Georgia Italic': 'C:/Windows/Fonts/georgiai.ttf'}
_p, _f = {}, {}
def piesa(n):
    if n not in _p: _p[n] = Image.open(PI + J['piese'][n]['fisier']).convert('RGBA')
    return _p[n]
def font(e):
    k = (e['font'], e['marime'])
    if k not in _f:
        _f[k] = ImageFont.truetype(FT[k[0]], round(k[1] * S))
        if k[0] == 'Cinzel': _f[k].set_variation_by_axes([e['greutate']])
    return _f[k]
def felie(im, b, w, h):
    """9-slice: colțurile rămân, restul se întinde"""
    o = Image.new('RGBA', (w, h)); l, t, r, j = b; xs, xd = (0, l, im.width - r, im.width), (0, l, w - r, w); ys, yd = (0, t, im.height - j, im.height), (0, t, h - j, h)
    for a in range(3):
        for c in range(3):
            z = (xd[a + 1] - xd[a], yd[c + 1] - yd[c])
            if min(z) > 0: o.paste(im.crop((xs[a], ys[c], xs[a + 1], ys[c + 1])).resize(z, Image.BICUBIC), (xd[a], yd[c]))
    return o
def foaie(nume):
    p = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 255))
    for e in J['foi'][nume]['elemente']:
        if e['tip'] == 'text':
            f = font(e); x, y = e['x'] * S, e['baza'] * S
            if e.get('umbra'):
                q = Image.new('L', p.size); ImageDraw.Draw(q).text((x, y + 3), e['text'], font=f, fill=255, anchor='ls'); bb = q.getbbox()
                if bb:
                    bb = (max(0, bb[0] - 14), max(0, bb[1] - 14), min(q.width, bb[2] + 14), min(q.height, bb[3] + 14)); z = q.crop(bb).filter(ImageFilter.GaussianBlur(4)).point(lambda v: int(min(255, v * 1.5) * .85))
                    n = Image.new('RGBA', z.size, (10, 5, 2, 0)); n.putalpha(z); p.alpha_composite(n, bb[:2])
            c = e.get('contur'); ImageDraw.Draw(p).text((x, y), e['text'], font=f, fill=tuple(e['culoare']), anchor='ls', **(dict(stroke_width=round(c['gros'] * S), stroke_fill=tuple(c['culoare'])) if c else {}))
            continue
        im, d = piesa(e['piesa']), J['piese'][e['piesa']]; w, h = max(1, round(e['w'] * S)), max(1, round(e['h'] * S))
        im = felie(im, d['borduri'], w, h) if e['tip'] == 'felie' else im.resize((w, h), Image.LANCZOS if im.width > 8 else Image.BICUBIC)
        if e.get('oglinda'): im = im.transpose(Image.FLIP_LEFT_RIGHT)
        c, op = e.get('culoare', [255] * 3), e.get('op', 1)
        if c != [255] * 3 or op < 1: a = np.asarray(im).astype(np.float32) * (np.array(list(c) + [255 * op]) / 255); im = Image.fromarray((a + .5).astype(np.uint8), 'RGBA')
        st = Image.new('RGBA', p.size); st.paste(im, (round(e['x'] * S), round(e['y'] * S))); p.alpha_composite(st)
    return p.convert('RGB').resize((W, H), Image.LANCZOS)
for n in sys.argv[2:] or J['foi']:
    r = foaie(n); r.save(f'{UNDE}/{n}_din_piese.png'); a, b = np.asarray(r).astype(int), np.asarray(Image.open(f'{AICI}/{n}.png').convert('RGB')).astype(int); d = np.abs(a - b).max(-1)
    print(f'{n}: diferența medie {np.abs(a - b).mean():.2f} din 255; pixeli cu mai mult de 8: {(d > 8).mean() * 100:.2f}%, cu mai mult de 20: {(d > 20).mean() * 100:.3f}%; cea mai mare {d.max()}')
    Image.fromarray(np.clip(d * 6, 0, 255).astype(np.uint8)).save(f'{UNDE}/{n}_diferenta_x6.png')
