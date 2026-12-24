"""The author's sheet, planse/fiarele_toate.jpg: the four beasts beside Vale at their true sizes, and two fights at the game's own size
(1920x1080, 49 px a unit), on the road's own grounds. The beasts are drawn with their bones (unity/*.rig.txt and the curves of
*_idle.txt), the grounds and the light as the fight's camera sees them, the interface cut from two captures of the game.

    python Surse/Fiare/plansa.py            from the project's root, after oase.py
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
P = os.path.normpath(os.path.join(AICI, '..', '..'))
os.chdir(P)
sys.path.insert(0, os.path.join(P, 'Tools', 'rig'))
import rig_anim as ra  # noqa: E402
from oase import NUME  # noqa: E402

CAP = '_teste/revizie/cap_dupa/'
CX = 2.9
FONT = 'C:/Windows/Fonts/georgia%s.ttf'
F = lambda n, b='': ImageFont.truetype(FONT % b, n)
CERNEALA, ROSU = (44, 32, 22), (112, 40, 26)


def fiara(nume, k, faza):
    """The beast in its standing loop, k px a unit: premultiplied picture, where its left edge and its soles are."""
    spec, rig, clip = ra.make(f'Surse/Fiare/{nume}/{nume}_idle.txt', f'Surse/Fiare/unity/{NUME[nume]}.rig.txt')
    piese = os.path.join(AICI, nume, '_piese')
    os.makedirs(piese, exist_ok=True)
    (l,) = rig.layers
    a = np.array(Image.open(f'Surse/Fiare/{nume}/{nume}_idle.png').convert('RGBA'))
    lo, hi = ra.Values(ra.read_spec(f'Surse/Fiare/{nume}/{nume}_idle.txt')), None
    import json
    lo, hi = json.load(open(f'Surse/Fiare/{nume}/{nume}.rig.json', encoding='utf-8'))['alpha_clean']
    a[a[..., 3] <= lo] = 0
    a[a[..., 3] >= hi, 3] = 255
    Image.fromarray(a[l[2]:l[4], l[1]:l[3]]).save(os.path.join(piese, l[0] + '.png'))
    s = k / clip.ppu
    dr = ra.Drawing(rig, piese, s, 3)
    cut = ra.reach_box(rig, clip)
    img = dr.draw(clip.pose(rig, clip.T * faza), cut)
    os.remove(os.path.join(piese, l[0] + '.png'))
    os.rmdir(piese)
    return img, (l[1] - cut[0]) * s, (l[4] - cut[1]) * s, (l[3] - l[1]) * s, (l[4] - l[2]) * s


def om(nume, h):
    a = np.array(Image.open(f'Assets/Art/Lovituri/{nume}_Stat.png').convert('RGBA')).astype(np.float32) / 255
    a = a[4:-4, 4:-4]
    a[..., :3] *= a[..., 3:4]
    return cv2.resize(a, (round(a.shape[1] * h / a.shape[0]), round(h)), interpolation=cv2.INTER_AREA)


def linie(a):
    a = a.copy()
    a[..., :3] = ra.lin(a[..., :3] / np.maximum(a[..., 3:4], 1e-6)) * a[..., 3:4]
    return a


# ------------------------------------------------------------------ a fight

class Teren(ra.Road):
    """The road's ground, with the weather's fog over each layer (padure_vreme.txt: ceata_straturi, ceata_plutire)."""
    ceata = None

    def paint(self, out, below, cam):
        if not self.ceata:
            return super().paint(out, below, cam)
        toate = self.layers
        for i, l in enumerate(toate):
            self.layers = [l]
            if (l[0] < 0) != below:
                continue
            # the veil lies on the layer's own shape, over what is behind it too
            gol, plin = np.zeros_like(out), np.ones_like(out)
            super().paint(gol, below, cam)
            super().paint(plin, below, cam)
            m = np.clip(1 - (plin - gol), 0, 1).max(2, keepdims=True)
            g = (gol @ np.float32([.3, .59, .11]))[..., None]
            out[:] = (gol * .6 + g * .4) + out * (1 - m)
            q = self.ceata[i] * .72 * m
            out[:] = out * (1 - q) + self.c_ceata * q
        self.layers = toate


def norii(seed, jos, sus, tarie):
    r = np.random.default_rng(seed)
    n = sum(cv2.resize(r.random((a, b)).astype(np.float32), (1920, 1080), interpolation=cv2.INTER_CUBIC) * w
            for a, b, w in ((4, 6, .6), (9, 15, .4)))
    y = np.linspace(0, 1, 1080)[:, None]
    m = np.clip((n - .28) * 1.7, 0, 1) * np.clip((y - sus) / .12, 0, 1) * np.clip((jos - y) / .16, 0, 1)
    return (cv2.GaussianBlur(m.astype(np.float32), (0, 0), 14) * tarie)[..., None]


def lupta(teren, moment, figuri, ceata=False, interfata=None):
    T = Teren(f'Surse/Fundaluri/{teren}/{teren.lower()}_lupta.txt', moment)
    if ceata:
        T.light = T.light * .82
        T.ceata, T.c_ceata = (.3, .62, .45, .16, .4), ra.lin(np.float32([196, 196, 192]) / 255) * .82
    Y = lambda y: (T.cam_y + T.size - y) * T.k
    img = np.zeros((1080, 1920, 3), np.float32)
    # the layers follow the camera, which stands at x = 2.9
    T.paint(img, True, 0)
    if ceata:
        q = norii(3, .78, .38, .34)
        img[:] = img * (1 - q) + T.c_ceata * q
    for f in sorted(figuri, key=lambda f: -f['y']):
        if f['cine'] in NUME:
            a, st, jos, w, h = fiara(f['cine'], T.k, f.get('faza', .3))
        else:
            a = om(f['cine'], f['h'] * T.k)
            st, jos, w, h = 0, a.shape[0], a.shape[1], a.shape[0]
        a = linie(a) * f.get('tarie', 1)
        a[..., :3] *= T.light
        if ceata:
            g = a[..., :3] @ np.float32([.3, .59, .11])
            a[..., :3] = a[..., :3] * .82 + g[..., None] * .18
        x = 960 + (f['x'] - CX) * T.k - w / 2 - st
        ra.blit(img, a, x, Y(f['y']) - jos)
        f['px'], f['sus'] = 960 + (f['x'] - CX) * T.k, Y(f['y']) - h
    if ceata:
        q = norii(8, .80, .50, .26)
        img[:] = img * (1 - q) + T.c_ceata * q
    T.paint(img, False, 0)
    im = ra.to_image(ra.srgb(img))
    if interfata:
        interfata(im, figuri)
    return im


def disc(im, src, c, r, la, poza=None):
    """A face of the round's row, cut from a capture; with `poza`, another face inside its ring."""
    m = Image.new('L', (r * 8, r * 8), 0)
    ImageDraw.Draw(m).ellipse([0, 0, r * 8 - 1, r * 8 - 1], fill=255)
    b = src.crop((c[0] - r, c[1] - r, c[0] + r, c[1] + r))
    if poza:
        q = r - 5
        f = Image.new('RGB', (q * 2, q * 2), (26, 22, 22))
        p = Image.open(poza).convert('RGBA').resize((q * 2, q * 2), Image.LANCZOS)
        f.paste(p, (0, 0), p)
        cifra = src.crop((c[0] + 8, c[1] + 8, c[0] + 27, c[1] + 27)) if poza and r == 23 and src.info.get('cifre') else None
        b.paste(f, (r - q, r - q), m.resize((q * 2, q * 2), Image.LANCZOS))
    im.paste(b, (la[0] - r, la[1] - r), m.resize((r * 2, r * 2), Image.LANCZOS))


def ecran(cap, fata, bare, fiare, nume_f, ceata=False):
    """The game's interface over the fight, cut from the capture `cap`."""
    def pune(im, figuri):
        s = Image.open(CAP + cap).convert('RGB')
        m = Image.new('L', im.size, 0)
        d = ImageDraw.Draw(m)
        d.rectangle([0, 807, 1919, 1079], fill=255)
        d.polygon([(4, 794), (72, 788), (74, 810), (4, 810)], fill=255)
        d.polygon([(946, 807), (960, 793), (974, 807)], fill=255)
        d.pieslice([845, 20, 996, 176], 180, 360, fill=255)
        d.rectangle([836, 92, 1003, 104], fill=255)
        d.polygon([(890, 22), (920, 10), (950, 22)], fill=255)
        d.polygon([(1012, 85), (1026, 70), (1108, 70), (1121, 85), (1108, 100), (1026, 100)], fill=255)
        d.rectangle([1737, 27, 1798, 83], fill=255)
        d.rectangle([1811, 14, 1900, 96], fill=255)
        d.polygon([(28, 146), (33, 116), (62, 122), (90, 113), (96, 146), (62, 150)], fill=255)
        im.paste(s, (0, 0), m)
        if ceata:
            z = Image.open('Assets/Art/Interfata/Vreme/Ceata.png').convert('RGBA').resize((62, 62), Image.LANCZOS)
            im.paste(Image.new('RGB', (66, 60), (24, 25, 29)), (1823, 26))
            im.paste(z, (1825, 25), z)
        d = ImageDraw.Draw(im)
        rand = fata + [('F', x) for x in fiare]
        d.line([(118, 60), (155 + 56 * (len(rand) - 2) + 28, 60)], fill=(190, 160, 100), width=2)
        x = 155
        for i, (cine, c) in enumerate(rand):
            if i == 0:
                disc(im, s, c, 46, (73, 60))
                continue
            if cine == 'F':
                sr = Image.open(CAP + '06_tabara_proba_lupta.png').convert('RGB')
                disc(im, sr, (267, 60), 23, (x, 60), f'Surse/Fiare/poze/{nume_f}_Fata.png')
                if c:
                    d.ellipse([x + 8, 68, x + 27, 87], fill=(24, 20, 20), outline=(196, 160, 92), width=2)
                    d.text((x + 17, 77), str(c), font=F(13, 'b'), fill=(240, 230, 210), anchor='mm')
            else:
                disc(im, s, c, 23, (x, 60))
            x += 56
        b = Image.open(CAP + '06_tabara_proba_lupta.png').convert('RGB')
        for f in figuri:
            plin = f['cine'] in NUME or f.get('plin')   # health and armour, as wide as they are worth
            q = b.crop(bare['lup_ceata' if f.get('plin') else f['cine']][0])
            if plin:
                v, ar = (1, 0) if f.get('plin') else bare[f['cine']][1]
                q = q.copy()
                rosu, gri = q.crop((60, 0, 61, q.height)), q.crop((149, 0, 150, q.height))
                L = 151
                for px in range(5, L + 5):
                    q.paste(gri if (px - 5) / L > v / (v + ar) else rosu, (px, 0))
            jos = f['y'] < 0
            im.paste(q, (round(f['px'] - q.width / 2), 747 if jos else round(f['sus'] - 26)))
            if f.get('nr'):
                X, Y0 = round(f['px'] - q.width / 2 - 14), (755 if jos else round(f['sus'] - 18))
                d.ellipse([X - 12, Y0 - 12, X + 12, Y0 + 12], fill=(24, 20, 20), outline=(196, 160, 92), width=2)
                d.text((X, Y0), str(f['nr']), font=F(14, 'b'), fill=(240, 230, 210), anchor='mm')
    return pune


BARE = {'Vale': ((721, 747, 884, 764),), 'Finn': ((391, 749, 554, 766),), 'Elian': ((390, 221, 554, 238),),
        'pietros': ((1069, 745, 1231, 762), (44, 22)), 'lup_ceata': ((1069, 745, 1231, 762), (18, 0))}
GRUP = [dict(cine='Vale', x=-0.32, y=-1.7, h=6.6), dict(cine='Finn', x=-6.98, y=-1.7, h=6.9), dict(cine='Elian', x=-6.98, y=1.1, h=7.3)]

# ------------------------------------------------------------------ the sheet

FIARE = [
    ('lup_ceata', 'Lupul de ceață', 'vin câte doi, dimineața, pe ceață',
     [('Mușcătura din ceață', 'pe un om; mai tare când iese din ceață'), ('Se pierde în ceață', 'următoarea lovitură trece prin gol')]),
    ('scorburar', 'Scorburarul', 'în pădure, un buștean care răsuflă',
     [('Laba de scoarță', 'foarte grea, pe unul din față'), ('Se face buștean', 'nu lovește, dar scoarța i se închide la loc')]),
    ('salamazdra', 'Sălămâzdra', 'lângă apă, când plouă mărunt',
     [('Scuipatul', 'oricât de departe: puține daune, Otravă 3'), ('Coada', 'îi mătură pe toți cei din față')]),
    ('pietros', 'Pietrosul', 'pe podiș; întâi îi spargi piatra',
     [('Izbitura', 'cu fruntea de piatră, pe un singur om'), ('Bate pământul', 'după o rundă, pe toți din față și de la mijloc')]),
]


def randuri(d, text, font, lat):
    out, r = [], ''
    for c in text.split(' '):
        if d.textlength((r + ' ' + c).strip(), font=font) > lat:
            out.append(r)
            r = c
        else:
            r = (r + ' ' + c).strip()
    return out + [r]


def main():
    W, SUS = 1920, 756
    im = Image.new('RGB', (W, SUS), (205, 190, 163))
    # a soft parchment, lighter in the middle
    y, x = np.mgrid[0:SUS, 0:W].astype(np.float32)
    v = 1.04 - .16 * (((x - W / 2) / W * 1.7) ** 2 + ((y - SUS / 2) / SUS * 1.2) ** 2)
    r = np.random.default_rng(2)
    v += cv2.GaussianBlur(cv2.resize(r.standard_normal((SUS // 6, W // 6)).astype(np.float32), (W, SUS)), (0, 0), 3) * .02
    img = np.clip(np.float32([205, 190, 163]) / 255 * v[..., None], 0, 1).astype(np.float32)
    k, baza = 1080 / 22, 512
    fig = [('Vale', om('Vale', 6.6 * k))] + [(n, fiara(n, k, .3)) for n, *_ in FIARE]
    lat = [f[1].shape[1] if n == 0 else f[1][3] for n, f in enumerate(fig)]
    gol = (W - sum(lat)) / (len(lat) + .6)
    X, centre = gol * .8, []
    for i, (n, a) in enumerate(fig):
        if i == 0:
            b, st, jos, w = a, 0, a.shape[0], a.shape[1]
        else:
            b, st, jos, w, _ = a
        umbra = np.zeros(img.shape[:2], np.float32)
        cv2.ellipse(umbra, (round(X + w / 2), baza - 3), (round(w * .46), 11), 0, 0, 360, 1, -1)
        img *= 1 - cv2.GaussianBlur(umbra, (0, 0), 9)[..., None] * .38
        ra.blit(img, np.ascontiguousarray(b), X - st, baza - jos)
        centre.append(X + w / 2)
        X += w + gol
    im = Image.fromarray((np.clip(img, 0, 1) * 255 + .5).astype(np.uint8))
    d = ImageDraw.Draw(im)
    d.text((W / 2, 52), 'Fiarele Aldariei', font=F(54, 'b'), fill=CERNEALA, anchor='mm')
    d.text((W / 2, 102), 'la mărimea lor adevărată, lângă Vale', font=F(25, 'i'), fill=CERNEALA, anchor='mm')
    d.text((centre[0], baza + 44), 'Vale', font=F(30, 'b'), fill=CERNEALA, anchor='mm')
    for (n, nume, unde, fapte), c in zip(FIARE, centre[1:]):
        d.text((c, baza + 44), nume, font=F(30, 'b'), fill=CERNEALA, anchor='mm')
        d.text((c, baza + 78), unde, font=F(20, 'i'), fill=CERNEALA, anchor='mm')
        yy = baza + 116
        for t, ce in fapte:
            d.text((c, yy), t, font=F(22, 'b'), fill=ROSU, anchor='mm')
            yy += 27
            for r_ in randuri(d, ce, F(20), 420):
                d.text((c, yy), r_, font=F(20), fill=CERNEALA, anchor='mm')
                yy += 25
            yy += 11

    pod = lupta('Podis', 2, [dict(f) for f in GRUP] + [dict(cine='pietros', x=8.25, y=-1.7, faza=.3)],
                interfata=ecran('06_tabara_proba_lupta.png', [('A', (73, 60)), ('A', (155, 60)), ('A', (211, 60))], BARE, [0], 'Pietros'))
    lupi = lupta('Padure', 1, [dict(f, plin=f['cine'] == 'Elian') for f in GRUP] + [dict(cine='lup_ceata', x=7.7, y=-1.7, faza=.1, nr=1),
                                                         dict(cine='lup_ceata', x=8.6, y=1.1, faza=.6, tarie=.36, nr=2)], ceata=True,
                 interfata=ecran('12v_lupta.png', [('A', (73, 60)), ('A', (155, 60)), ('A', (267, 60))], BARE, [1, 2], 'LupCeata', ceata=True))
    B = 58
    tot = Image.new('RGB', (W, SUS + 2 * (B + 1080)), (38, 29, 22))
    tot.paste(im, (0, 0))
    d = ImageDraw.Draw(tot)
    yy = SUS
    for t, s in (('Pietrosul, pe podiș', pod), ('Lupii de ceață, dimineața în pădure (al doilea e pierdut în ceață)', lupi)):
        d.text((28, yy + B / 2), t, font=F(27, 'b'), fill=(232, 218, 190), anchor='lm')
        d.text((W - 28, yy + B / 2), 'schiță la mărimea din joc, nu captură', font=F(21, 'i'), fill=(190, 172, 142), anchor='rm')
        tot.paste(s, (0, yy + B))
        yy += B + 1080
    f = os.path.join(AICI, 'planse', 'fiarele_toate.jpg')
    tot.save(f, quality=92)
    print(f, tot.size)


if __name__ == '__main__':
    main()
