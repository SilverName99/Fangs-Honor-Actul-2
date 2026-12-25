"""The pieces of the night camp as the author chose it (idea A of three, "Pe rând, la foc"), made ready for the game:
Surse/Tabara/panou_idei/A/deseneaza.py -> Assets/Resources/Tabara/ (loaded by name: Tava.Piesa("Tabara/...")).

    python Tools/img/tabara_piese.py [<folder> [<spec>]]
        (from the project's root; default: Assets/Resources/Tabara and Surse/Tabara/piese.txt)

Then, in Unity: InterfataBuilder.Build with Surse/Tabara/piese.txt, written here too: the import, the borders of the sliced
ones, and by how much each soft shape reaches over the picture it belongs to (as its border; Tava.Contur reads it).

Every measure is the design's own: this script draws with its functions and asks it for its numbers. The tray, the plank,
the bar, the lit button and the letters are the inventory's (Tools/img/inventar_piese.py). What changes on the way: the
design was drawn with sRGB blending, the game blends in linear space, where the same soft light comes out wide and strong
and the same shadow weak. So every translucent piece gets, pixel by pixel, the alpha that gives in linear space, over the
ground it lies on, the colour the design has there; its strength is in the piece, the game only gives it its colour.

    the leather           cartonas, cartonas_ales (a chore, plain and lit), eticheta, eticheta_ales (the tag over somebody;
                          sliced), varf, varf_ales (its point), buton (a quiet one; sliced)
    lights and shadows    lumina_* (white, coloured by the game), umbra_* (black)
    contur_<om>_<stare>   the light round the one chosen: his own shape
    siluete.txt           the same shapes as small maps of bits, so that a click finds the one under it and not his picture's
                          empty corner
    camp_stinsa_ploaie, padure_stinsa_ploaie   the two camps in the rain with no fire, painted (Surse/Tabara/v3/unelte/
                          ploaie_fara_foc.py)
    camp_zori, padure_zori   the two camps at dawn, the fire burnt down; with _ploaie, a grey morning, for the rain
    ceata                 the mist of that hour, in which they get up
"""
import importlib.util
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

P = os.getcwd().replace('\\', '/')
OUT = sys.argv[1].rstrip('/\\') if len(sys.argv) > 1 else 'Assets/Resources/Tabara'
SPEC = sys.argv[2] if len(sys.argv) > 2 else 'Surse/Tabara/piese.txt'

sys.dont_write_bytecode = True
sp = importlib.util.spec_from_file_location('tabara_a', P + '/Surse/Tabara/panou_idei/A/deseneaza.py')
A = importlib.util.module_from_spec(sp)
sp.loader.exec_module(A)
D, T, s, S = A.D, A.T, A.s, A.S

LUMINA, AUR_RAMA = (255, 190, 84), (255, 214, 130)      # the light round what is chosen, its edge
NOAPTE = (17, 24, 40)                                   # the ground under the tags: the dark behind the camp
FOC = 'Assets/Art/Tabara/Foc/'
OAMENI = {'Vale': 'vale', 'Elian': 'elian', 'Finn': 'finn', 'Roderick': 'roderick', 'Bram': 'bram', 'Tessa': 'tessa'}
KAIA = 'Assets/Art/Tabara/Oameni/kaia'
BORDURI, FACUTE = {}, []


def lin(c):
    c = np.asarray(c, np.float32) / 255
    return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)


def liniar(a, culoare, fond):
    """the alpha that in linear space gives over this ground the colour that `a` gives in sRGB"""
    a = np.asarray(a, np.float32)[..., None]
    b, f = np.asarray(fond, np.float32), np.asarray(culoare, np.float32)
    d, x = lin(f) - lin(b), lin(b + a * (f - b)) - lin(b)
    return np.clip((x * d).sum(-1) / (d * d).sum(-1), 0, 1)


def scrie(nume, im, bordura=None):
    """bordura: left, bottom, right, top, in pixels of the file; or one number for all"""
    im.save(f'{OUT}/{nume}.png', optimize=True)
    FACUTE.append(nume)
    if bordura is not None:
        BORDURI[nume] = bordura if isinstance(bordura, (list, tuple)) else [bordura] * 4


def alba(a):
    a = np.clip(np.asarray(a, np.float32) * 255 + .5, 0, 255).astype(np.uint8)
    return Image.merge('RGBA', [Image.new('L', (a.shape[1], a.shape[0]), 255)] * 3 + [Image.fromarray(a)])


def halou(masca, raza, gros, op):
    """Panza.umbra: the alpha of the soft shape round a mask (at twice its size on the screen), and how far it reaches"""
    m = s(raza * 3 + gros)
    a = np.zeros((masca.shape[0] + 2 * m, masca.shape[1] + 2 * m), np.uint8)
    a[m:-m, m:-m] = masca
    if gros:
        a = cv2.dilate(a, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * s(gros) + 1,) * 2))
    return np.clip(np.asarray(Image.fromarray(a).filter(ImageFilter.GaussianBlur(s(raza)))).astype(np.float32) / 255 * op, 0, 1), m / S


def mic(a):
    """a soft piece at the size it has on the screen is enough"""
    return cv2.resize(a, (a.shape[1] // S, a.shape[0] // S), interpolation=cv2.INTER_AREA)


# ---------------------------------------------------------------- the tray's pieces
_tava = None


def tava(x, y, w, h):
    """the leather of the tray, as the design has it, at a place of the screen"""
    global _tava
    if _tava is None:
        p = D.Panza(Image.new('RGB', (A.W * S, A.H * S)))
        D.tava(p, False)
        _tava = np.asarray(p.im.convert('RGB')).astype(np.float32)
    return _tava[s(y):s(y) + s(h), s(x):s(x) + s(w)]


def pe_tava(im, x, y):
    """a piece that lets the leather through, drawn whole with the leather under it"""
    a = np.asarray(im.convert('RGBA')).astype(np.float32)
    b, k = tava(x, y, im.width / S, im.height / S), a[..., 3:] / 255
    forma = np.where(a[..., 3] > 0, 255, 0)
    return Image.fromarray(np.dstack([np.clip(a[..., :3] * k + b * (1 - k) + .5, 0, 255), forma]).astype(np.uint8), 'RGBA')


def cartonasele():
    x, y, w, h = A.CART_X + 2 * (A.CART_L + A.CART_G), A.CART_Y, A.CART_L, A.CART_H     # the one in the middle
    scrie('cartonas', pe_tava(A.placa(w, h, False), x, y))
    ales = A.placa(w, h, True)
    scrie('cartonas_ales', ales)
    piele = tava(x - 34, y - 12, 34, h).mean((0, 1))
    a, m = halou(np.asarray(ales.getchannel('A')), 11, 2, .8)
    a = liniar(mic(a), LUMINA, piele)
    scrie('lumina_cartonas', alba(a), m)
    d = D.la(A.TB + 'Lemne.png', w=106)
    a, m = halou(np.asarray(d.getchannel('A')), 4, 0, .75)
    scrie('umbra_desen', alba(liniar(mic(a), (0, 0, 0), (60, 38, 22))), m)
    b = Image.new('RGBA', (s(160), s(46)))
    ImageDraw.Draw(b).rounded_rectangle([0, 0, s(160) - 1, s(46) - 1], s(8), fill=(20, 11, 7, 120), outline=(120, 88, 50, 255), width=s(1.2))
    scrie('buton', pe_tava(b, A.STG_X, 1003), 24)
    n = s(1050 - 784)
    a = np.repeat((np.sin(np.linspace(0, np.pi, n)) ** .6 * 190 / 255)[:, None], 4, 1)
    scrie('despartitor', alba(liniar(a, (150, 108, 58), tava(394, 784, 2, 266).mean((0, 1)))))


def fata():
    """the face of the one chosen: its light and its ring"""
    d = 118
    m = Image.new('L', (s(d),) * 2)
    ImageDraw.Draw(m).ellipse([0, 0, s(d) - 1, s(d) - 1], fill=255)
    a, r = halou(np.asarray(m), 9, 3, .7)
    scrie('lumina_fata', alba(liniar(mic(a), LUMINA, tava(170, 900, 20, 20).mean((0, 1)))), r)
    k, n = 4, s(d + 4)
    q = Image.new('L', (n * k,) * 2)
    ImageDraw.Draw(q).ellipse([0, 0, n * k - 1, n * k - 1], outline=255, width=s(3) * k)
    scrie('inel_fata', alba(np.asarray(q.resize((n, n), Image.LANCZOS)).astype(np.float32) / 255))


# ---------------------------------------------------------------- the tags at the fire
def eticheta(l, h, ales, varf):
    """the leather of a tag (deseneaza.py: eticheta), with or without its point (at its middle)"""
    M = 14
    im = Image.new('RGBA', (s(l), s(h + M)))
    a = Image.new('L', im.size)
    d = ImageDraw.Draw(a)
    d.rounded_rectangle([0, 0, s(l) - 1, s(h) - 1], s(9), fill=255)
    v = l / 2
    if varf:
        d.polygon([(s(v - 11), s(h) - 2), (s(v + 11), s(h) - 2), (s(v), s(h + M) - 2)], fill=255)
    t = np.asarray(D.piele().crop((420, 60, 420 + l, 60 + h + M)).resize(im.size, Image.BICUBIC)).astype(np.float32)
    g = t.mean(-1, keepdims=True)
    t = g / g.mean() * np.array([92, 58, 32] if ales else [50, 31, 20]) * np.linspace(1.15, .8, im.height)[:, None, None]
    im = Image.fromarray(np.clip(t, 0, 255).astype(np.uint8)).convert('RGBA')
    im.putalpha(a.point(lambda q: int(q * .95)))
    er = cv2.erode(np.asarray(a), np.ones((3, 3)), iterations=s(2.5 if ales else 1.2) // 2 + 1, borderType=cv2.BORDER_CONSTANT, borderValue=0)
    rama = Image.fromarray(np.where(er > 0, 0, np.asarray(a)).astype(np.uint8))
    im.paste((*AUR_RAMA, 255) if ales else (146, 106, 56, 255), (0, 0), rama)
    return im, np.asarray(a)


def etichetele():
    l, M = 140, 14
    h = 8 + A.ETIC_D + 56
    x0, x1, y0 = s(l / 2 - 13), s(l / 2 + 13), s(h) - 8        # the point, with what it opens of the edge over it
    for ales, coada in ((False, ''), (True, '_ales')):
        im, _ = eticheta(l, h, ales, False)
        scrie('eticheta' + coada, im.crop((0, 0, s(l), s(h))), [28, 0, 28, 0])
        im, _ = eticheta(l, h, ales, True)
        scrie('varf' + coada, im.crop((x0, y0, x1, s(h + M))))
    fara, cu = (eticheta(l, h, False, v)[1] for v in (False, True))
    # the light and the shadow: of the tag alone, and what its point adds to them
    for nume, raza, gros, op, culoare in (('lumina', 10, 1, .7, LUMINA), ('umbra', 6, 0, .7, (0, 0, 0))):
        a, m = halou(fara, raza, gros, op)
        b, _ = halou(cu, raza, gros, op)
        a, b = liniar(mic(a), culoare, NOAPTE), liniar(mic(b), culoare, NOAPTE)
        m = int(m)
        margine = m + 9 + 2 * raza
        scrie(nume + '_eticheta', alba(a[:h + 2 * m]), margine)
        q = np.clip(1 - (1 - b) / np.maximum(1 - a, 1e-3), 0, 1)
        r = 11 + m
        scrie(nume + '_varf', alba(q[m + h - 6:, m + l // 2 - r:m + l // 2 + r]))


def titlu():
    """the dark behind the place's name, at the top of the camp"""
    n = 256
    yy, xx = np.mgrid[0:n, 0:n] + .5
    r = np.clip(1 - np.hypot(xx - n / 2, yy - n / 2) / (n / 2), 0, 1)
    scrie('umbra_titlu', alba(liniar(r * r * (3 - 2 * r) * .55, (4, 6, 16), (22, 31, 58))))


# ---------------------------------------------------------------- the people
def oamenii():
    """the light round each (as strong as the design has it), and his shape in bits"""
    randuri = []
    k_lat, k_inalt = 64, 32
    for nume, cale in [(n, FOC + f) for n, f in OAMENI.items()] + [('Kaia', KAIA)]:
        for stare in ('sta', 'sta_ploaie'):
            if not os.path.exists(f'{cale}_{stare}.png'):
                continue
            a = np.asarray(Image.open(f'{cale}_{stare}.png').convert('RGBA'))[..., 3].astype(np.float32) / 255
            m = cv2.copyMakeBorder(a, 60, 60, 60, 60, cv2.BORDER_CONSTANT)
            m = cv2.GaussianBlur(cv2.dilate(m, np.ones((5, 5))), (0, 0), 13) * .50
            scrie(f'contur_{nume}_{stare}', alba(cv2.resize(m, (m.shape[1] // 2, m.shape[0] // 2), interpolation=cv2.INTER_AREA)), 30)
            b = cv2.resize(cv2.dilate(a, np.ones((15, 15))), (k_lat, k_inalt), interpolation=cv2.INTER_AREA) > .35
            randuri.append(f'{nume}_{stare} ' + ' '.join(''.join(f'{int("".join("1" if v else "0" for v in r[i:i + 4]), 2):x}' for i in range(0, k_lat, 4)) for r in b))
    with open(f'{OUT}/siluete.txt', 'w', encoding='utf-8', newline='\n') as f:
        f.write(f'# forma fiecaruia la foc, in biti: {k_inalt} randuri de cate {k_lat} (hexa), de sus in jos. Scris de Tools/img/tabara_piese.py\n' + '\n'.join(randuri) + '\n')


# ---------------------------------------------------------------- the camp's ground at other hours
def fundal(nume):
    return np.asarray(Image.open(f'{FOC}{nume}.png').convert('RGB')).astype(np.float32)


def salveaza(b, nume):
    Image.fromarray(np.clip(b + .5, 0, 255).astype(np.uint8)).save(f'{OUT}/{nume}.png', optimize=True)
    FACUTE.append(nume)


def cerul(st, pl, yy):
    """the open field's sky: what is blue in both pictures (not the tree and its leaves, which the fire lights), down to the
    mist"""
    rece = pl[..., 2] > pl[..., 0] * 1.1 + 2
    albastru = (st[..., 2] > st[..., 0] * 1.25 + 4) & (yy < 262)
    stele = (cv2.morphologyEx(st.max(-1), cv2.MORPH_TOPHAT, np.ones((9, 9))) > 14) & (yy < 235)
    cer = cv2.morphologyEx((albastru | stele).astype(np.uint8), cv2.MORPH_CLOSE, np.ones((3, 3))) & cv2.erode(rece.astype(np.uint8), np.ones((3, 3)))
    cate, semn, info, _ = cv2.connectedComponentsWithStats(cer)
    return np.isin(semn, [i for i in range(1, cate) if info[i, cv2.CC_STAT_AREA] > 60]).astype(np.float32)


def ploaia():
    """the two camps in the rain with no fire, as they were painted"""
    ud = {}
    for teren in ('camp', 'padure'):
        ud[teren] = np.asarray(Image.open(f'Surse/Tabara/v3/fundal/{teren}_stinsa_ploaie.png').convert('RGB')).astype(np.float32)
        salveaza(ud[teren], f'{teren}_stinsa_ploaie')
    return ud


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= .0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - .055) * 255


def trepte(yy, *t):
    """a colour that changes down the picture: (row, r, g, b), ..., in linear light"""
    y = [q[0] for q in t]
    c = lin(np.float32([q[1:] for q in t]))
    return np.stack([np.interp(yy[:, 0], y, c[:, i]) for i in range(3)], -1)[:, None].astype(np.float32)


# the trunk of the field's tree, by its outline in the rainy picture: its dark side is as blue as the sky
TRUNCHI = [(100, 172), (106, 190), (110, 206), (122, 222), (133, 240), (138, 262), (140, 290), (138, 320), (134, 350), (122, 372),
           (98, 398), (304, 398), (282, 372), (268, 350), (260, 325), (255, 300), (250, 270), (247, 240), (250, 216), (263, 200),
           (285, 187), (285, 171), (252, 179), (163, 172), (157, 197), (143, 182), (133, 168)]


def norii(p):
    """the clouds of the rainy field: how much lighter or darker each place is than what lies around it. From its picture with
    no fire (p): over the burning one hangs the fire's own smoke, and at dawn it stood alone over the far fields. Where that was
    painted out, the light of the sky stops at an upright line, too faint for the night but not for the dawn: here it goes out
    slowly, over the width the smoke had"""
    n = p.mean(-1)
    y, x = np.arange(n.shape[0], dtype=np.float32)[:, None], np.arange(n.shape[1], dtype=np.float32)[None]
    moale = cv2.GaussianBlur(n, (0, 0), 2.5)
    k = np.clip((1060 - x) / 118, 0, 1)
    k = k * k * (3 - 2 * k) * (x >= 942) * np.clip((y - 158) / 8, 0, 1) * np.clip((226 - y) / 10, 0, 1)
    n = n + k * (moale[:, 930:942].mean(1, keepdims=True) - moale)
    return np.clip(n / cv2.GaussianBlur(n, (0, 0), 46), .6, 1.5)


def zorii(ud):
    """the two camps at dawn, the fire burnt down: the sky pale over the dark land, the light low and still cold; and the same
    in the rain (ud: the two with no fire in the rain, so that the water and the small roof are still there), a grey morning"""
    st, pl = fundal('camp_stinsa'), fundal('camp_ploaie')
    h, w = st.shape[:2]
    yy = np.arange(h, dtype=np.float32)[:, None] * 1080 / h
    trunchi = np.zeros((h, w), np.uint8)
    cv2.fillPoly(trunchi, [np.int32(np.float32(TRUNCHI) * w / 1920)], 1)
    trunchi = cv2.GaussianBlur(trunchi.astype(np.float32), (0, 0), 1.2)
    cer = cv2.GaussianBlur(cerul(st, pl, yy), (0, 0), 1.0) * np.clip((262 - yy) / 30, 0, 1) * (1 - trunchi)
    # the clouds of the rainy picture, thinner, lit from under the edge of the land
    n = norii(ud['camp'])
    # the mist over the far fields; the tree stands before it
    ceata = np.exp(-np.clip(yy - 250, 0, None) / 46) * .42 * np.clip((yy - 205) / 40, 0, 1)
    ceata = (ceata * (1 - trunchi))[..., None]

    def camp(st, sus, jos, tare, culoare, nori, abur):
        sus = np.broadcast_to(trepte(yy, *sus), st.shape) * (n ** nori)[..., None] ** np.float32([1.15, 1.0, .85])
        jos = lin(st) * trepte(yy, *jos) * tare
        g = jos.mean(-1, keepdims=True)
        jos = g + (jos - g) * culoare
        jos = jos * (1 - ceata) + lin(np.float32(abur)) * ceata
        return srgb(jos * (1 - cer[..., None]) + sus * cer[..., None])

    salveaza(camp(st, [(0, 58, 78, 112), (110, 98, 114, 142), (185, 168, 152, 152), (232, 224, 180, 144), (262, 226, 184, 150)],
                  [(0, 215, 215, 225), (262, 255, 245, 235), (420, 235, 230, 232), (1080, 196, 198, 212)], 4.2, .82, 1.3, (196, 172, 156)), 'camp_zori')
    salveaza(camp(ud['camp'], [(0, 62, 72, 88), (110, 88, 98, 113), (185, 122, 130, 140), (232, 150, 154, 158), (262, 156, 159, 162)],
                  [(0, 205, 212, 225), (262, 230, 236, 242), (420, 218, 224, 232), (1080, 186, 194, 210)], 3.6, .68, 1.2, (146, 150, 156)), 'camp_zori_ploaie')

    # the forest: the light comes between the trunks, from behind them (where each picture is blue: in the rain the small roof
    # stands before it, and the clouds are greyer than the clear night)
    st = fundal('padure_stinsa')
    h, w = st.shape[:2]
    yy = np.arange(h, dtype=np.float32)[:, None] * 1080 / h

    def padure(st, prag, ton, tare, culoare, lumina):
        printre = np.clip((st[..., 2] - st[..., 0] * 1.35 - prag[0]) / prag[1], 0, 1) * np.clip((420 - yy) / 90, 0, 1)
        printre = cv2.GaussianBlur(printre, (0, 0), 1.2)
        abur = cv2.GaussianBlur(printre, (0, 0), 34)
        c = lin(st) * trepte(yy, *ton) * tare
        g = c.mean(-1, keepdims=True)
        c = g + (c - g) * culoare
        lumina = trepte(yy, *lumina)
        for m, cat in ((printre, .78), (abur, .34)):
            c = c * (1 - m[..., None] * cat) + lumina * (m[..., None] * cat)
        return srgb(c)

    salveaza(padure(st, (6, 26), [(0, 200, 205, 220), (300, 232, 228, 226), (560, 226, 224, 226), (1080, 186, 190, 206)], 4.0, .80,
                    [(0, 104, 120, 146), (170, 150, 150, 158), (300, 214, 178, 146), (420, 200, 172, 148)]), 'padure_zori')
    salveaza(padure(ud['padure'], (4, 20), [(0, 196, 204, 218), (300, 216, 222, 230), (560, 210, 216, 226), (1080, 180, 188, 206)], 3.5, .66,
                    [(0, 92, 104, 122), (170, 120, 128, 140), (300, 146, 152, 158), (420, 142, 148, 154)]), 'padure_zori_ploaie')


def ceata():
    """the morning's mist over the camp's ground: its upper edge in wisps, darker in its folds"""
    w, h = 1050, 360
    r = np.random.RandomState(5)
    n = np.zeros((h, w), np.float32)
    for cat, x, y in ((1, 90, 26), (.55, 40, 13), (.28, 17, 7)):
        z = cv2.GaussianBlur(r.randn(h, w).astype(np.float32), (0, 0), x, sigmaY=y, borderType=cv2.BORDER_REFLECT)
        n += cat * z / z.std()
    n = n / n.std()
    # it comes out of the ground: thin over the far fields, and over the heads already whole; at its very edge nothing (a wisp
    # cut there is a straight line across the dark trunks of the forest)
    t = np.linspace(0, 1, h, dtype=np.float32)[:, None]
    y, s0 = np.clip(t / .27 + n * .09, 0, 1), np.clip(t / .12, 0, 1)
    x = np.linspace(0, 1, w, dtype=np.float32)[None]
    a = y * y * (3 - 2 * y) * s0 * s0 * (3 - 2 * s0) * np.clip(x / .04, 0, 1) * np.clip((1 - x) / .04, 0, 1)
    g = np.clip(232 + n * 11, 190, 255)
    scrie('ceata', Image.fromarray(np.round(np.dstack([g, g, g, a * 255])).astype(np.uint8), 'RGBA'))


def spec():
    """what InterfataBuilder reads: how the folder is imported, and the borders"""
    with open(SPEC, 'w', encoding='utf-8', newline='\n') as f:
        f.write('# Piesele taberei de noapte (Assets/Resources/Tabara). Scris de Tools/img/tabara_piese.py: nu se schimbă de mână.\n'
                '# unity command script run --project-path . --file Tools/unity/InterfataBuilder.cs --entry InterfataBuilder.Build --args \'["Surse/Tabara/piese.txt"]\'\n\n'
                'import=Assets/Resources/Tabara|2048\n\n'
                '# marginile (stânga, jos, dreapta, sus, în pixelii fișierului): la piesele care se întind, partea care rămâne cum e;\n'
                '# la lumini, umbre și contururi, cât ies în afara imaginii lor\n')
        for nume, b in BORDURI.items():
            f.write(f'border=Assets/Resources/Tabara/{nume}.png|{",".join(f"{x:g}" for x in b)}\n')


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    cartonasele()
    fata()
    etichetele()
    titlu()
    oamenii()
    zorii(ploaia())
    ceata()
    spec()
    print(f'{len(FACUTE)} pictures in {OUT}')
