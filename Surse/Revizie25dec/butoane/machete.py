"""The proofs of the button bands (24 December 2026): the bands of Tools/img/benzi.py drawn the way the game draws
them (Unity's sliced image, blended in linear light), with the real words in Georgia, at every size the game uses
and over real captures of the game. Nothing here goes into the game: it writes PNGs into _teste/revizie/butoane.

    python Surse/Revizie25dec/butoane/machete.py             with the pieces of Assets/Art/Interfata/Panou
    python Surse/Revizie25dec/butoane/machete.py <folder>    with the pieces of another folder (trials)

  benzi.png              the four families together, on the slate of the windows and on a bright capture, with and
                         without the glow under the mouse
  marimi.png             the two new bands at every size the game uses, with the words of those buttons: the options
                         stacked as in an event (one that cannot be chosen right under one that can, its contrast
                         measured), the buttons that do something, the small ones of the inventory in their three
                         states, the middle stretched and squeezed
  macheta_eveniment.png  an event's options on parchment, "La luptă" on leather, and an event with an option that
                         cannot be chosen
  macheta_harta.png      the cards of two places on the sector map
  macheta_tabara.png     "Dormiți" at the camp
  macheta_inventar.png   the inventory: "Fă rația", "Toate", "Echipamentul", "Închide"
  margini.png            the edges of the two new pieces at 400%, on a dark and on a light ground
  alegere_act1_sau_sul.png  the same event with Act 1's own parchment plate (the clock's) and with the new strip
  inainte_dupa.png       the event, the map's card, the camp and the inventory as they are today and with the new bands

The places of the old buttons in the captures were found by matching the navy band, drawn with benzi.felie(), to
each capture (the fit is to the pixel, which is also the proof that felie() slices as Unity does).
It prints what it measures (the room the words have, the contrast of the words of a button that cannot be used) and
ends with an error if a word does not fit (on the small buttons: comes nearer than 6 units to a bronze cap) or the
words of a button that cannot be used fall under 4.5:1.
Needs numpy, Pillow, OpenCV and Windows' Georgia.
"""
import collections
import os
import sys

sys.dont_write_bytecode = True

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(AICI)))
sys.path.insert(0, os.path.join(ROOT, 'Tools', 'img'))
import benzi  # noqa: E402

CAPTURI = os.path.join(ROOT, '_teste', 'revizie', 'cap')
OUT = os.path.join(ROOT, '_teste', 'revizie', 'butoane')
ACT1 = os.path.join(ROOT, 'Assets', 'Resources', 'Actul1')
ICONITE = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Iconite')
PANOU = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Panou')
GEORGIA_B = 'C:/Windows/Fonts/georgiab.ttf'
NOTE = 'C:/Windows/Fonts/segoeui.ttf'
CERNEALA = (42, 26, 14)         # #2a1a0e, Act 1's ink (FonturiActul1.Maro)
CREM = (243, 223, 174)          # #f3dfae
K = 4                           # everything is drawn four times finer, then averaged: places to a quarter of a pixel

# How the buttons are drawn (the numbers the README gives to whoever binds the code). Round 2, 24 December 2026,
# after the critic's review: a button that cannot be used keeps its words whole and dims its band, and the small
# buttons of the inventory have shorter caps.
MULT = 2.2                      # the bands' pixelsPerUnitMultiplier, as the navy band has
MULT_MIC = 3.0                  # the buttons 46 high ("Fă rația", "Toate", "Echipamentul"): the same short caps on all
LITERA_MICA = 18                # the letter of "Fă rația" and "Toate" (19 on the navy band): with the multiplier 3,
#                                 "Toate" (110 wide) keeps more than 6 units clear of each bronze cap (5 with 19)
# An option that cannot be chosen: Image.color of its band (alpha 1), the words and the reason in ink, alpha 1, no
# glow. A cool tint, because a tint can only multiply: it takes the red and the green of the ochre down and leaves
# its blue, so the paper greys (it reads as put out beside a live one) and still stays light enough under the ink.
# The plain grey 0.75 asked first gives 4.6:1 on the paper but 4.2:1 on its darker stains (3.9:1 for the reason; a
# quarter of the paper around the letters is under 4.5:1); this one 5.6:1, and 4.7:1 or more on the darkest
# twentieth of the paper around the letters (marimi.png shows both, measured).
ALEGERE_STINSA = (0.80, 0.85, 1.0)
GRI_INCERCAT = (0.75, 0.75, 0.75)
# A leather button that cannot be used: Image.color of its band (alpha 1, as ButonMic has today) and the alpha of
# its cream words
FAPTA_STINSA = (0.55, 0.52, 0.50)
CREM_STINS = 0.55


def lin(c):
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def srgb(l):
    l = np.clip(l, 0.0, 1.0)
    return np.where(l <= 0.0031308, l * 12.92, 1.055 * l ** (1 / 2.4) - 0.055)


class Panza:
    """A picture kept in linear light, as the game's screen while the interface is blended onto it."""

    def __init__(self, rgb):
        self.l = lin(np.asarray(rgb, np.float64))

    @staticmethod
    def din(cale):
        return Panza(np.asarray(Image.open(cale).convert('RGB')).astype(np.float64) / 255.0)

    def pune(self, pm, x, y, tenta=(1.0, 1.0, 1.0), alfa=1.0):
        """Premultiplied RGBA (sRGB) drawn K times finer than the canvas, its top left at (x, y) canvas pixels. The
        tint multiplies as Image.color does in this project: the colour taken to linear light, the alpha as it is.
        Returns where it fell on the canvas and how much of each pixel it covers: (x0, y0, coverage), or None."""
        x4, y4 = int(round(x * K)), int(round(y * K))
        ix, iy = x4 // K, y4 // K
        h4, w4 = pm.shape[:2]
        W, H = -(-(x4 - ix * K + w4) // K), -(-(y4 - iy * K + h4) // K)
        mare = np.zeros((H * K, W * K, 4), np.float32)
        mare[y4 - iy * K:y4 - iy * K + h4, x4 - ix * K:x4 - ix * K + w4] = pm
        mic = cv2.resize(mare, (W, H), interpolation=cv2.INTER_AREA).astype(np.float64)
        x0, y0, x1, y1 = max(ix, 0), max(iy, 0), min(ix + W, self.l.shape[1]), min(iy + H, self.l.shape[0])
        if x1 <= x0 or y1 <= y0:
            return None
        mic = mic[y0 - iy:y1 - iy, x0 - ix:x1 - ix]
        a = mic[:, :, 3:4]
        c = lin(np.clip(mic[:, :, :3] / np.maximum(a, 1e-5), 0, 1)) * lin(np.float64(tenta))
        a = a * alfa
        self.l[y0:y1, x0:x1] = c * a + self.l[y0:y1, x0:x1] * (1.0 - a)
        return x0, y0, a[:, :, 0]

    def imagine(self):
        return Image.fromarray((srgb(self.l) * 255.0 + 0.5).astype(np.uint8), 'RGB')


# ---------------------------------------------------------------------------------------------------------------
# the pieces

def piese(folder):
    p = {}
    for nume in ('Banda', 'BandaAlegere', 'BandaFapta'):
        p[nume] = benzi.incarca(os.path.join(folder if nume != 'Banda' else PANOU, nume + '.png'))
        im = np.asarray(Image.open(os.path.join(folder, nume + 'Sub.png')).convert('RGBA')).astype(np.float32) / 255.0
        p[nume + 'Sub'] = (im[:, :, :3], im[:, :, 3])
    for nume, cale in (('Placuta', os.path.join(ACT1, 'ui_hud_placuta.png')), ('PeJos', os.path.join(ICONITE, 'PeJos.png')),
                       ('Cort', os.path.join(ICONITE, 'Cort.png'))):
        im = np.asarray(Image.open(cale).convert('RGBA')).astype(np.float32) / 255.0
        p[nume] = (im[:, :, :3], im[:, :, 3])
    return p


P = {}


def banda(panza, nume, x, y, w, h, mult, sub=False, tenta=(1.0, 1.0, 1.0), alfa=1.0, bordura=benzi.BORDURA):
    """A band as a sliced image w x h canvas units at a multiplier; with `sub`, its glow as a child image larger than
    it: by MARGINE / mult on the left and right, by h * MARGINE / (the piece's height) above and below."""
    c, a = P[nume]
    panza.pune(benzi.felie(c, a, w, h, mult, bordura, scara=K), x, y, tenta, alfa)
    if sub:
        cs, as_ = P[nume + 'Sub']
        m = benzi.MARGINE
        dx, dy = m / mult, h * m / a.shape[0]
        panza.pune(benzi.felie(cs, as_, w + 2 * dx, h + 2 * dy, mult, bordura + m, scara=K), x - dx, y - dy)


def intreaga(panza, nume, x, y, w, h, tenta=(1.0, 1.0, 1.0)):
    """A picture stretched whole (Act 1's plaque, an icon)."""
    c, a = P[nume]
    panza.pune(benzi.redimensioneaza(benzi.uneste(c, a), int(round(w * K)), int(round(h * K))), x, y, tenta)


def iconita(panza, nume, x, y, w, h):
    """An icon kept in its proportions inside a box (preserveAspect), its box's left middle at (x, y)."""
    c, a = P[nume]
    k = min(w / a.shape[1], h / a.shape[0])
    iw, ih = a.shape[1] * k, a.shape[0] * k
    intreaga(panza, nume, x + (w - iw) / 2, y - ih / 2, iw, ih)


# ---------------------------------------------------------------------------------------------------------------
# the words

def _font(cale, marime):
    return ImageFont.truetype(cale, int(round(marime * K)))


def latime_text(bucati, marime, font=GEORGIA_B):
    return sum(_font(font, marime * s).getlength(t) for t, s in bucati) / K


def luminanta(l):
    """WCAG's relative luminance of colours kept in linear light."""
    return 0.2126 * l[..., 0] + 0.7152 * l[..., 1] + 0.0722 * l[..., 2]


def contrast(l1, l2):
    """WCAG's contrast ratio of two relative luminances."""
    return (max(l1, l2) + 0.05) / (min(l1, l2) + 0.05)


# What scrie() gives back: the size used, the width, and for each run of the words (the words, then the reason in
# brackets) its contrast measured on the canvas: `contrast` between the cores of the letters and the band under and
# right around the letters, three pixels each way (its median), `cel_putin` against the least favourable twentieth
# of that band (its darkest stains under dark letters, its lightest under light ones), `miez` how much of a pixel
# the thickest strokes cover (under 1 the letters are too thin to show their whole colour, whatever the colours are).
Scris = collections.namedtuple('Scris', 'marime latime contrast')
Masurat = collections.namedtuple('Masurat', 'contrast cel_putin miez')


def scrie(panza, text, cx, cy, marime, culoare, font=GEORGIA_B, umbra=False, alfa=1.0, loc=None, minim=None, stanga=False):
    """Words with their middle at (cx, cy) (or their left at cx, with `stanga`). `text` is a string or a list of
    (words, size as a fraction): "<size=75%>". With `loc` (the width they have) and `minim`, a line too long is set
    smaller, as TextMeshPro's auto-size does. Returns a Scris: the size used, the width and the contrast measured."""
    bucati = [(text, 1.0)] if isinstance(text, str) else text
    if loc is not None:
        while minim is not None and marime > minim and latime_text(bucati, marime, font) > loc:
            marime -= 0.5
    lat = latime_text(bucati, marime, font)
    f0 = _font(font, marime)
    sus, jos = f0.getmetrics()
    H = sus + jos + 8 * K
    W = int(lat * K) + 8 * K
    straturi = []                                   # one layer for each run, to measure each on its own
    xx = 4.0 * K
    for t, s in bucati:
        strat = Image.new('L', (W, H), 0)
        f = _font(font, marime * s)
        ImageDraw.Draw(strat).text((xx, 4 * K + sus), t, font=f, fill=255, anchor='ls')
        xx += f.getlength(t)
        straturi.append(np.asarray(strat).astype(np.float32) / 255.0)
    m = np.max(straturi, axis=0)
    x = (cx if stanga else cx - lat / 2) - 4
    # the line's box in the middle: TextMeshPro centres between ascender and descender
    y = cy - (sus + jos) / 2 / K - 4
    # the canvas under the words, as it was before them (the band they are written on), kept to measure against
    fx0, fy0 = max(int(np.floor(x)) - 2, 0), max(int(np.floor(y)) - 2, 0)
    inainte = panza.l[fy0:fy0 + H // K + 8, fx0:fx0 + W // K + 8].copy()
    if umbra:
        u = cv2.GaussianBlur(m, (0, 0), 1.4 * K) * 0.75
        panza.pune(np.dstack([u * 0, u * 0, u * 0, u]), x + 0.6, y + 1.6)
    c = np.float32(culoare) / 255.0
    masurat = []
    for strat in straturi:
        pus = panza.pune(np.dstack([strat * c[0], strat * c[1], strat * c[2], strat]), x, y, alfa=alfa)
        if pus is None:
            continue
        x0, y0, a = pus
        a = a / max(alfa, 1e-6)                     # how much of each pixel the letters cover
        fond = luminanta(inainte[y0 - fy0:y0 - fy0 + a.shape[0], x0 - fx0:x0 - fx0 + a.shape[1]])
        dupa = luminanta(panza.l[y0:y0 + a.shape[0], x0:x0 + a.shape[1]])
        if fond.shape != a.shape or not (a > 0.05).any():
            continue
        sub = cv2.dilate((a > 0.05).astype(np.uint8), np.ones((7, 7), np.uint8)) > 0
        miez = a >= min(0.97, 0.97 * float(a.max()))
        litera = float(np.median(dupa[miez]))
        inchisa = litera < float(np.median(fond[sub]))
        masurat.append(Masurat(contrast(litera, float(np.median(fond[sub]))),
                               contrast(litera, float(np.percentile(fond[sub], 5 if inchisa else 95))), float(a.max())))
    return Scris(marime, lat, masurat)


def nota(panza, text, x, y, marime=13, culoare=(205, 205, 195)):
    scrie(panza, text, x, y, marime, culoare, font=NOTE, stanga=True)


# ---------------------------------------------------------------------------------------------------------------
# the buttons, as the game lays them out (the numbers are those of the code, 24 December 2026)

def alegere(panza, x, y, w, text, sub=False, stinsa=None, h=52, mult=MULT, tenta=ALEGERE_STINSA):
    """An option of an event (PanouEveniment.Buton): the words in the middle, 50 units clear on each side, set smaller
    down to 15 when long. One that cannot be chosen (`stinsa`: the reason, written after it at 75%) has its band
    dimmed by `tenta`, whole (alpha 1), and its words and reason in the same ink, whole; it never glows."""
    if stinsa:
        banda(panza, 'BandaAlegere', x, y, w, h, mult, tenta=tenta)
        return scrie(panza, [(text + ' ', 1.0), ('(' + stinsa + ')', 0.75)], x + w / 2, y + h / 2, 21, CERNEALA, loc=w - 100, minim=15)
    banda(panza, 'BandaAlegere', x, y, w, h, mult, sub=sub)
    return scrie(panza, text, x + w / 2, y + h / 2, 21, CERNEALA, loc=w - 100, minim=15)


def fapta(panza, x, y, w, h, text, icon=None, mult=MULT, marime=21, minim=None, sub=False, stinsa=False, margini=(44, 44)):
    """A button that does something (HartaSectorului.Buton, TaberaNoptii.Buton, InventarulGrupului.ButonMic): the
    icon 26 x 24 at 50 from the left, the words in the middle of what is left. One that cannot be used has its band
    dimmed (FAPTA_STINSA) and its cream words at CREM_STINS; it never glows."""
    banda(panza, 'BandaFapta', x, y, w, h, mult, sub=sub and not stinsa, tenta=FAPTA_STINSA if stinsa else (1.0, 1.0, 1.0))
    st, dr = (80, margini[1]) if icon else margini
    if icon:
        iconita(panza, icon, x + 50, y + h / 2, 26, 24)
    return scrie(panza, text, x + st + (w - st - dr) / 2, y + h / 2, marime, CREM, umbra=True, alfa=CREM_STINS if stinsa else 1.0,
                 loc=w - st - dr if minim else None, minim=minim)


def mic(panza, x, y, w, text, sub=False, stinsa=False):
    """A small button of the inventory (ButonMic: "Fă rația" 150, "Toate" 110; 46 high, the words 12 from each side)."""
    return fapta(panza, x, y, w, 46, text, mult=MULT_MIC, marime=LITERA_MICA, sub=sub, stinsa=stinsa, margini=(12, 12))


def echipamentul(panza, x, y, sub=False):
    """"Echipamentul", beside each of the group in the inventory: 206 x 46, the word 15.5 (down to 12), 44 from each side."""
    return fapta(panza, x, y, 206, 46, 'Echipamentul', mult=MULT_MIC, marime=15.5, minim=12, sub=sub, margini=(44, 44))


def inchide(panza, x, y, w, h, text='Închide', marime=21):
    """Act 1's wooden plaque stretched whole, the word in Georgia bold, cream (InterfataSat.ButonPlaca)."""
    intreaga(panza, 'Placuta', x, y, w, h)
    return scrie(panza, text, x + w / 2 + 2, y + h / 2, marime, (243, 230, 200), umbra=True)


# ---------------------------------------------------------------------------------------------------------------
# grounds

def ardezie(w, h):
    """The slate inside the game's windows (Fereastra.png), tiled."""
    f = np.asarray(Image.open(os.path.join(PANOU, 'Fereastra.png')).convert('RGB')).astype(np.float64)[110:690, 110:990] / 255.0
    f = np.concatenate([f, f[:, ::-1]], 1)
    f = np.concatenate([f, f[::-1]], 0)
    return np.tile(f, (h // f.shape[0] + 1, w // f.shape[1] + 1, 1))[:h, :w]


def sterge(panza, x0, y0, x1, y1, martor):
    """Takes the old buttons out of a capture: the window's slate over the box (x0, y0)-(x1, y1), in the tone of a
    clean box of the same window (`martor`: x0, y0, x1, y1)."""
    w, h = x1 - x0, y1 - y0
    petic = lin(ardezie(w + 300, h + 300)[150:150 + h, 150:150 + w])
    a, b, c, d = martor
    ton = np.median(panza.l[b:d, a:c].reshape(-1, 3), axis=0)
    petic = petic * (ton / np.median(petic.reshape(-1, 3), axis=0))
    m = np.zeros((h, w), np.float64)
    m[1:-1, 1:-1] = 1.0
    m = cv2.GaussianBlur(m, (0, 0), 0.7)[:, :, None]
    panza.l[y0:y1, x0:x1] = petic * m + panza.l[y0:y1, x0:x1] * (1.0 - m)


def sterge_neted(panza, x0, y0, x1, y1):
    """Takes an old button out of a blurred part of a capture: every column of the box (x0, y0)-(x1, y1) goes evenly
    from what is just above the box to what is just under it."""
    sus = panza.l[y0 - 3:y0, x0:x1].mean(0)
    jos = panza.l[y1:y1 + 3, x0:x1].mean(0)
    t = ((np.arange(y0, y1) - y0 + 0.5) / (y1 - y0))[:, None, None]
    panza.l[y0:y1, x0:x1] = sus[None] * (1.0 - t) + jos[None] * t


# ---------------------------------------------------------------------------------------------------------------
# the sheets

def foaie_benzi():
    L, H = 960, 660
    stanga = Panza(ardezie(L, H))
    camp = np.asarray(Image.open(os.path.join(CAPTURI, 'sat_campuri_2amiaza.jpg')).convert('RGB')).astype(np.float64) / 255.0
    dreapta = Panza(camp[400:400 + H, 0:L])
    for p, scris in ((stanga, (205, 205, 195)), (dreapta, (255, 255, 255))):
        y = 34
        for nume, cuvant, fel in (('Banda', 'Sectorul 7', 'NUME: banda albastră (neschimbată)'),
                                  ('BandaAlegere', 'Ocoliți-l', 'ALEGERE: sulul de pergament (nou)'),
                                  ('BandaFapta', 'Pornește', 'FAPTĂ: cureaua de piele cu capete de bronz (nou)')):
            hp = P[nume][1].shape[0]
            for sub in (False, True):
                scrie(p, fel + (', sub mouse' if sub else ''), 24, y - 16, 13, scris, font=NOTE, stanga=True, umbra=p is dreapta)
                # the piece at its own length, as the game would draw it at the multiplier 2.2
                banda(p, nume, 24, y + (54 - hp / 2.2) / 2, benzi.LATIME / 2.2, hp / 2.2, 2.2, sub=sub)
                # and a button 400 x 54 with a word
                x = 24 + 466 + 30
                if nume == 'Banda':
                    banda(p, nume, x, y, 400, 54, 2.2, sub=sub)
                    scrie(p, cuvant, x + 200, y + 27, 21, (255, 214, 128), umbra=True)
                elif nume == 'BandaAlegere':
                    alegere(p, x, y, 400, cuvant, sub=sub, h=54)
                else:
                    fapta(p, x, y, 400, 54, cuvant, sub=sub)
                y += 86
        scrie(p, 'ÎNCHIDE: plăcuța de lemn a Actului 1 (ui_hud_placuta, întinsă întreagă)', 24, y - 16, 13, scris, font=NOTE,
              stanga=True, umbra=p is dreapta)
        inchide(p, 24, y, 190, 54)
        inchide(p, 24 + 220, y - 11, 300, 76, 'Înapoi', 30)
    out = Panza.__new__(Panza)
    out.l = np.concatenate([stanga.l, dreapta.l], 1)
    out.imagine().save(os.path.join(OUT, 'benzi.png'))


# The options of an event, one under another 58 apart, as the game stacks them (52 high and a gap of 6). The words
# are those of the game's events and village talks (Surse/Drum/evenimente.txt, Surse/Satuc/discutii.txt), all but
# the second, the long example given with the task; the reasons are those of Calatoria.DeCeNu.
MARIMI_ALEGERE = [
    # (words, under the mouse, the reason it cannot be chosen)
    ('Mergeți mai departe', False, None),
    ('Ocoliți prin pădure (pierdeți 2 ore)', True, None),
    ('Luptați', False, None),
    ('Aruncați-le din rații', False, 'nu aveți destule rații'),
    ('Fugiți', False, None),
    ('Dați-i 15 monede, pentru necazul lor', False, 'nu aveți destule monede'),     # the longest the game has
]
MARIMI_FAPTA = [
    # (what, width, height, words, icon, size, smallest size, under the mouse, the words' margins)
    ('după un eveniment (PanouEveniment)', 580, 52, 'La luptă', None, 21, None, False, (50, 50)),
    ('după un eveniment, sub mouse', 580, 52, 'Mai departe', None, 21, None, True, (50, 50)),
    ('cardul unui loc (HartaSectorului)', 240, 54, 'Pornește', 'PeJos', 21, None, False, (44, 44)),
    ('cardul podului, sub mouse', 230, 54, 'Pe ocoliș', 'PeJos', 21, None, True, (44, 44)),
    ('cardul podului', 424, 54, 'Mergeți la pod', 'PeJos', 21, None, False, (44, 44)),
    ('rândul unui drum, pe card', 276, 50, 'Pornește', None, 18, 14, False, (56, 56)),
    ('rândul unui drum, sub mouse', 276, 50, 'Mergeți la pod', None, 18, 14, True, (56, 56)),
    ('rândul unui drum', 276, 50, 'Înapoi la Baum', None, 18, 14, False, (56, 56)),
    ('tabăra (TaberaNoptii)', 310, 54, 'Dormiți', 'Cort', 21, None, False, (44, 44)),
    ('tabăra, sub mouse', 310, 54, 'Dormiți', 'Cort', 21, None, True, (44, 44)),
    ('tabăra, dimineața', 310, 54, 'La drum, în zori', 'Cort', 21, None, False, (44, 44)),
    ('tabăra, cu lupii', 310, 54, 'Luptați cu lupii!', 'Cort', 21, None, False, (44, 44)),
]
MARIMI_MICI = [
    # (width, words): each in its three states; then "Echipamentul" in its two
    (150, 'Fă rația'),
    (110, 'Toate'),
]
# how far the painted ornament of an end reaches, in pixels of the piece: the roll and its flourish; the bronze cap
# (the silhouette is taller than the strap up to 68 px from each end; on the rows of the words the bronze ends at 63)
ORNAMENT = {'BandaAlegere': 62, 'BandaFapta': 68}
LIBER_MIC = 6.0     # asked by the critic: the words of a small button stay at least this far from each bronze cap


def loc_liber(nume, w, mult, bordura=benzi.BORDURA):
    """The width left between the two ornaments of a button, in canvas units (the ends shrink together when the
    button is narrower than both)."""
    cap = min(bordura / mult, w / 2.0)
    return w - 2.0 * ORNAMENT[nume] / mult * cap / (bordura / mult)


def ro(x):
    return f'{x:g}'.replace('.', ',')


def unu(x):
    """A contrast with one decimal, cut, never rounded up (4.48 is written 4,4)."""
    return f'{np.floor(x * 10.0 + 1e-6) / 10.0:.1f}'.replace('.', ',')


def foaie_marimi():
    L, H = 1920, 1700
    p = Panza(ardezie(L, H))
    titlu = lambda text, y: scrie(p, text, 24, y, 16, (255, 214, 128), font=NOTE, stanga=True)
    gri = (150, 150, 145)
    rele = []

    # ---- the options
    titlu(f'ALEGERE: BandaAlegere, opțiunile unui eveniment. 52 înălțime, una sub alta la 58 ca în joc, multiplicatorul {ro(MULT)}; '
          'Georgia groasă, cerneală #2a1a0e', 26)
    y = 72
    for x, w in ((24, 580), (930, 700)):
        nota(p, f'{w}×52', x + 8, y - 14)
        for i, (text, sub, stinsa) in enumerate(MARIMI_ALEGERE):
            yy = y + 58 * i
            s = alegere(p, x, yy, w, text, sub=sub, stinsa=stinsa)
            liber = loc_liber('BandaAlegere', w, MULT)
            if s.latime > liber:
                rele.append(f'alegere {w}x52 „{text}”: cuvintele {s.latime:.0f} nu încap între ornamente ({liber:.0f})')
            xn = x + w + 14
            if not stinsa:
                nota(p, f'litera {ro(s.marime)}' + (' · sub mouse' if sub else ''), xn, yy + 26, 12)
                print(f'  alegere {w}x52 „{text}”: litera {s.marime:g}, cuvintele {s.latime:.0f}, loc între ornamente {liber:.0f}')
                continue
            cuv, motiv = s.contrast
            nota(p, f'nu se poate alege · litera {ro(s.marime)}, motivul {ro(round(s.marime * 0.75, 1))}', xn, yy + 11, 12)
            nota(p, f'contrast: cuvintele {unu(cuv.contrast)}:1 · motivul {unu(motiv.contrast)}:1', xn, yy + 26, 12)
            nota(p, f'pe petele hârtiei: {unu(cuv.cel_putin)}:1 · {unu(motiv.cel_putin)}:1', xn, yy + 41, 12, gri)
            print(f'  alegere {w}x52 „{text} ({stinsa})”, stinsă: litera {s.marime:g} și {s.marime * 0.75:g}, cuvintele {s.latime:.0f} din {liber:.0f}; '
                  f'contrast {cuv.contrast:.2f}:1 (pe petele hârtiei {cuv.cel_putin:.2f}:1), motivul {motiv.contrast:.2f}:1 ({motiv.cel_putin:.2f}:1); '
                  f'miezul literelor acoperă {cuv.miez:.2f} și {motiv.miez:.2f} dintr-un pixel')
            if min(cuv.contrast, motiv.contrast, cuv.cel_putin, motiv.cel_putin) < 4.5:
                rele.append(f'alegere {w}x52 „{text}” stinsă: contrast sub 4,5:1')
    y += 58 * len(MARIMI_ALEGERE) + 16
    nota(p, f'O opțiune care nu se poate alege: banda cu tenta {" · ".join(ro(t) for t in ALEGERE_STINSA)} (alfa 1), cuvintele și motivul (la 75%) în '
            'aceeași cerneală, alfa 1; fără strălucire sub mouse.', 24, y)
    y += 50

    # ---- why not the plain grey asked first
    titlu(f'De ce nu griul simplu: aceeași opțiune stinsă cu tenta {" · ".join(ro(t) for t in GRI_INCERCAT)} (stânga, încercată întâi) și cu tenta '
          f'aleasă, {" · ".join(ro(t) for t in ALEGERE_STINSA)} (dreapta)', y)
    y += 28
    for x, tenta in ((24, GRI_INCERCAT), (930, ALEGERE_STINSA)):
        alegere(p, x, y, 580, 'Luptați')
        s = alegere(p, x, y + 58, 580, 'Aruncați-le din rații', stinsa='nu aveți destule rații', tenta=tenta)
        cuv, motiv = s.contrast
        nota(p, f'tenta {" · ".join(ro(t) for t in tenta)}', x + 594, y + 58 + 11, 12)
        nota(p, f'contrast: {unu(cuv.contrast)}:1 · motivul {unu(motiv.contrast)}:1', x + 594, y + 58 + 26, 12)
        nota(p, f'pe petele hârtiei: {unu(cuv.cel_putin)}:1 · {unu(motiv.cel_putin)}:1', x + 594, y + 58 + 41, 12, gri)
        print(f'  tenta {tenta}: contrast {cuv.contrast:.2f}:1 (pe petele hârtiei {cuv.cel_putin:.2f}:1), motivul {motiv.contrast:.2f}:1 ({motiv.cel_putin:.2f}:1)')
    y += 2 * 58 + 40

    # ---- the buttons that do something
    titlu(f'FAPTĂ: BandaFapta, butoanele care fac ceva. Multiplicatorul {ro(MULT)}; Georgia groasă, crem #f3dfae, cu umbră', y)
    y += 54
    x = 24

    def liber_de_capete(w, mult, lat, icon, margini):
        """How far the words (and the icon) stay from the two bronze caps, in canvas units: (left, right)."""
        cap = (w - loc_liber('BandaFapta', w, mult)) / 2.0
        st, dr = (80, margini[1]) if icon else margini
        mijl = st + (w - st - dr) / 2.0
        return (50 if icon else mijl - lat / 2.0) - cap, (w - cap) - (mijl + lat / 2.0)

    for ce, w, h, text, icon, marime, minim, sub, margini in MARIMI_FAPTA:
        if x + w > L - 24:
            x = 24
            y += 92
        s = fapta(p, x, y, w, h, text, icon=icon, marime=marime, minim=minim, sub=sub, margini=margini)
        nota(p, f'{w}×{h} · ×{ro(MULT)} · litera {ro(s.marime)}', x + 4, y - 26)
        nota(p, ce, x + 4, y - 11, 12, gri)
        st, dr = liber_de_capete(w, MULT, s.latime, icon, margini)
        print(f'  faptă {w}x{h} ×{MULT:g} „{text}”: litera {s.marime:g}, cuvintele {s.latime:.0f}' + (' + iconiță' if icon else '')
              + f'; până la capetele de bronz {st:.1f} și {dr:.1f}')
        if min(st, dr) < 0:
            rele.append(f'faptă {w}x{h} „{text}”: atinge capetele de bronz')
        x += max(w, 190) + 44
    y += 92 + 16

    # ---- the small buttons of the inventory, each in its three states
    titlu(f'FAPTĂ, butoanele mici ale inventarului: 46 înălțime, multiplicatorul {ro(MULT_MIC)} (și strălucirea), litera {ro(LITERA_MICA)}. '
          'Fiecare: obișnuit · sub mouse · nu se poate folosi', y)
    y += 54
    x = 24
    for w, text in MARIMI_MICI:
        for sub, stinsa in ((False, False), (True, False), (False, True)):
            s = mic(p, x, y, w, text, sub=sub, stinsa=stinsa)
            st, dr = liber_de_capete(w, MULT_MIC, s.latime, None, (12, 12))
            m0 = s.contrast[0]
            nota(p, f'{w}×46 · ×{ro(MULT_MIC)} · litera {ro(s.marime)}', x + 4, y - 26)
            nota(p, ('sub mouse' if sub else f'stins · contrast {unu(m0.cel_putin)}:1' if stinsa else f'liber {ro(round(min(st, dr), 1))} de fiecare parte'),
                 x + 4, y - 11, 12, gri)
            print(f'  mic {w}x46 ×{MULT_MIC:g} „{text}”' + (' sub mouse' if sub else ' stins' if stinsa else '') + f': litera {s.marime:g}, cuvintele '
                  f'{s.latime:.1f}; până la capetele de bronz {st:.2f} și {dr:.2f}; contrast {m0.contrast:.2f}:1 (cel puțin {m0.cel_putin:.2f}:1)')
            if min(st, dr) < LIBER_MIC:
                rele.append(f'mic {w}x46 „{text}”: doar {min(st, dr):.2f} până la capete (cerut: {LIBER_MIC:g})')
            if m0.cel_putin < 4.5:
                rele.append(f'mic {w}x46 „{text}”' + (' stins' if stinsa else '') + ': contrast sub 4,5:1')
            x += 190 + 20
        x += 30
    for sub in (False, True):
        s = echipamentul(p, x, y, sub=sub)
        st, dr = liber_de_capete(206, MULT_MIC, s.latime, None, (44, 44))
        nota(p, f'206×46 · ×{ro(MULT_MIC)} · litera {ro(s.marime)}', x + 4, y - 26)
        nota(p, 'sub mouse' if sub else f'„Echipamentul”: liber {ro(round(min(st, dr), 1))} de fiecare parte', x + 4, y - 11, 12, gri)
        print(f'  mic 206x46 ×{MULT_MIC:g} „Echipamentul”' + (' sub mouse' if sub else '') + f': litera {s.marime:g}, cuvintele {s.latime:.1f}; până la '
              f'capetele de bronz {st:.2f} și {dr:.2f}')
        x += 206 + 44
    y += 46 + 22
    nota(p, f'Un buton care nu se poate folosi: banda cu tenta {" · ".join(ro(t) for t in FAPTA_STINSA)} (alfa 1), cuvintele crem cu alfa {ro(CREM_STINS)}; '
            'fără strălucire sub mouse.', 24, y)
    y += 54

    # ---- the middle stretched and squeezed
    titlu(f'Mijlocul întins și strâns: 46 înălțime, multiplicatorul {ro(MULT)}; mijlocul de 0,1 · 0,3 · 0,5 · 1 · 1,5 · 2 · 3 ori cât e pictat', y)
    y += 28
    capete, mijloc = 2 * benzi.BORDURA / MULT, (benzi.LATIME - 2 * benzi.BORDURA) / MULT
    for nume in ('BandaAlegere', 'BandaFapta'):
        for rand in ((0.1, 0.3, 0.5, 1.0, 1.5), (2.0,), (3.0,)):
            x = 24
            for f in rand:
                w = capete + f * mijloc
                banda(p, nume, x, y, w, 46, MULT)
                if nume == 'BandaAlegere':
                    scrie(p, '×' + ro(f), x + w / 2, y + 23, 17, CERNEALA)
                else:
                    scrie(p, '×' + ro(f), x + w / 2, y + 23, 17, CREM, umbra=True)
                x += w + 20
            y += 58
        y += 8
    p.l = p.l[:int(y) + 8]
    p.imagine().save(os.path.join(OUT, 'marimi.png'))
    for r in rele:
        print('  NU TRECE:', r)
    return rele


def macheta_eveniment():
    sus = Panza.din(os.path.join(CAPTURI, 'eveniment_mistret.jpg'))
    sterge(sus, 664, 489, 1256, 669, (690, 474, 1230, 488))
    for k, (text, sub) in enumerate((('Luptați', False), ('Ocoliți-l', True), ('Elian îl liniștește', False))):
        alegere(sus, 670, 495 + 58 * k, 580, text, sub=sub)
    jos = Panza.din(os.path.join(CAPTURI, 'eveniment_mistret_la_lupta.jpg'))
    sterge(jos, 664, 532, 1256, 597, (800, 520, 1230, 531))
    fapta(jos, 670, 538, 580, 52, 'La luptă', margini=(50, 50))
    # the wolves, when the group hasn't the two rations the second option asks: it cannot be chosen, and says why
    # (the strip is cut under the plates of the rations and coins, which show what the group had in the capture)
    lupi = Panza.din(os.path.join(CAPTURI, 'eveniment_lupi.jpg'))
    sterge(lupi, 664, 460, 1256, 697, (690, 444, 1230, 458))
    for k, (text, sub, stinsa) in enumerate((('Luptați', False, None), ('Aruncați-le din rații', False, 'nu aveți destule rații'),
                                             ('Fugiți', True, None), ('Finn îi momește departe', False, None))):
        alegere(lupi, 670, 465.5 + 58 * k, 580, text, sub=sub, stinsa=stinsa)
    out = Panza.__new__(Panza)
    out.l = np.concatenate([sus.l, np.zeros((6, 1920, 3)), jos.l[340:660], np.zeros((6, 1920, 3)), lupi.l[278:722]], 0)
    out.imagine().save(os.path.join(OUT, 'macheta_eveniment.png'))


def macheta_harta():
    a = Panza.din(os.path.join(CAPTURI, 'harta_sector_card_castel.jpg'))
    sterge(a, 147, 523, 573, 589, (170, 510, 540, 521))
    fapta(a, 148, 529, 240, 54, 'Pornește', icon='PeJos')
    inchide(a, 382, 529, 190, 54)
    b = Panza.din(os.path.join(CAPTURI, 'harta_sector_card_pod.jpg'))
    sterge(b, 99, 806, 525, 934, (120, 797, 500, 805))
    fapta(b, 100, 812, 424, 54, 'Mergeți la pod', icon='PeJos')
    fapta(b, 100, 874, 230, 54, 'Pe ocoliș', icon='PeJos', sub=True)
    inchide(b, 334, 874, 190, 54)
    out = Panza.__new__(Panza)
    out.l = np.concatenate([a.l, np.zeros((6, 1920, 3)), b.l[380:960]], 0)
    out.imagine().save(os.path.join(OUT, 'macheta_harta.png'))


def macheta_tabara():
    c = Panza.din(os.path.join(CAPTURI, 'tabara_campie_02_panou.jpg'))
    vechi = c.l.copy()
    sterge(c, 1330, 968, 1648, 1034, (1340, 952, 1560, 966))
    fapta(c, 1334, 974, 310, 54, 'Dormiți', icon='Cort')
    # "Înapoi" lies over the button's end: its plaque back on top, as in the capture
    pc, pa = P['Placuta']
    a = cv2.resize(pa, (300, 76), interpolation=cv2.INTER_AREA)[:, :, None].astype(np.float64)
    c.l[982:982 + 76, 1596:1596 + 300] = vechi[982:982 + 76, 1596:1596 + 300] * a + c.l[982:982 + 76, 1596:1596 + 300] * (1 - a)
    c.imagine().save(os.path.join(OUT, 'macheta_tabara.png'))


def macheta_inventar():
    """The inventory: "Fă rația" (it cannot be used, as in the capture: nothing is picked for a ration) and "Toate" as
    small leather buttons, "Echipamentul" beside each of the group (the second under the mouse), "Închide" on Act 1's
    wooden plaque. The window's name stays on the navy band."""
    c = Panza.din(os.path.join(CAPTURI, 'inventar.jpg'))
    sterge(c, 1366, 826, 1686, 940, (1372, 880, 1470, 938))
    mic(c, 1370, 830, 150, 'Fă rația', stinsa=True)
    mic(c, 1528, 830, 110, 'Toate')
    inchide(c, 1480, 884, 200, 54)
    for k, y in enumerate((405, 601, 797)):
        sterge(c, 737, y - 3, 944, y + 49, (760, y + 52, 930, y + 66))
        echipamentul(c, 739, y, sub=k == 1)
    # the fourth lies under the window in the capture, over the blurred screen
    sterge_neted(c, 735, 990, 948, 1042)
    echipamentul(c, 739, 993)
    c.imagine().save(os.path.join(OUT, 'macheta_inventar.png'))


def foaie_margini():
    """The edges of the two new pieces at 400%, on a dark and on a light ground (no halo of a background colour), and
    a count of the edge pixels lighter than the opaque pixels beside them."""
    bucati = []
    for nume in ('BandaAlegere', 'BandaFapta'):
        c, a = P[nume]
        h = a.shape[0]
        opac = a > 0.98
        k = np.ones((5, 5), np.uint8)
        vecin = cv2.dilate(np.where(opac, benzi.lumina(c), 0).astype(np.float32), k)
        m = (a > 0.05) & (a < 0.95) & (cv2.dilate(opac.astype(np.uint8), k) > 0)
        exces = benzi.lumina(c)[m] - vecin[m]
        print(f'  {nume}: {int(m.sum())} pixeli de margine, {int((exces > 0.08).sum())} mai deschiși decât pixelii opaci de lângă ei')
        for x0, y0, x1, y1 in ((0, 0, 150, h // 2), (437, 0, 587, h // 2), (874, h - h // 2, 1024, h)):
            for fond in ((0.04, 0.05, 0.09), (0.94, 0.91, 0.82)):
                t = Panza(np.broadcast_to(np.float64(fond), (y1 - y0, x1 - x0, 3)).copy())
                t.pune(cv2.resize(benzi.uneste(c, a)[y0:y1, x0:x1], None, fx=K, fy=K, interpolation=cv2.INTER_NEAREST), 0, 0)
                bucati.append(cv2.resize(srgb(t.l), None, fx=4, fy=4, interpolation=cv2.INTER_NEAREST))
    H = max(b.shape[0] for b in bucati)
    bucati = [np.pad(b, ((0, H - b.shape[0] + 6), (0, 6), (0, 0)), constant_values=0.5) for b in bucati]
    randuri = [np.concatenate(bucati[i:i + 2] + bucati[i + 6:i + 8], 1) for i in (0, 2, 4)]
    Image.fromarray((np.clip(np.concatenate(randuri, 0), 0, 1) * 255.0 + 0.5).astype(np.uint8)).save(os.path.join(OUT, 'margini.png'))


def foaie_act1_sau_sul():
    """For the choices, Act 1 has a parchment plate of its own: the clock's (ui_hud_ceas, 532 x 71: parchment in a thin
    bronze frame with pointed ends). The same event with it, sliced as it is (border 72, the multiplier 71 / 52), and
    with the new scroll strip, side by side."""
    im = np.asarray(Image.open(os.path.join(ACT1, 'ui_hud_ceas.png')).convert('RGBA')).astype(np.float32) / 255.0
    cc, ca = im[:, :, :3], im[:, :, 3]
    parti = []
    for care in ('act1', 'sul'):
        p = Panza.din(os.path.join(CAPTURI, 'eveniment_mistret.jpg'))
        sterge(p, 664, 489, 1256, 669, (690, 474, 1230, 488))
        for k, text in enumerate(('Luptați', 'Ocoliți-l', 'Elian îl liniștește')):
            y = 495 + 58 * k
            if care == 'act1':
                p.pune(benzi.felie(cc, ca, 580, 52, ca.shape[0] / 52.0, 72, scara=K), 670, y)
                scrie(p, text, 960, y + 26, 21, CERNEALA)
            else:
                alegere(p, 670, y, 580, text)
        scrie(p, 'Plăcuța de pergament a Actului 1 (ui_hud_ceas), așa cum e' if care == 'act1' else 'Sulul de pergament nou (BandaAlegere)',
              660, 296, 15, (255, 255, 255), font=NOTE, stanga=True, umbra=True)
        parti.append(p.l[280:700, 630:1290])
    out = Panza.__new__(Panza)
    out.l = np.concatenate([parti[0], np.zeros((420, 8, 3)), parti[1]], 1)
    out.imagine().save(os.path.join(OUT, 'alegere_act1_sau_sul.png'))


def foaie_inainte_dupa():
    """The same places as the game shows them today (left) and with the new bands (right), at their real size: cut
    from the captures and from the mock-ups above. The event, the card of a place, the camp, and the inventory's
    two corners with buttons."""
    perechi = []
    for cap, macheta, (x0, y0, x1, y1) in (('eveniment_mistret.jpg', 'macheta_eveniment.png', (600, 290, 1320, 710)),
                                           ('harta_sector_card_castel.jpg', 'macheta_harta.png', (110, 225, 830, 615)),
                                           ('tabara_campie_02_panou.jpg', 'macheta_tabara.png', (1190, 880, 1910, 1070)),
                                           ('inventar.jpg', 'macheta_inventar.png', (990, 690, 1710, 965)),
                                           ('inventar.jpg', 'macheta_inventar.png', (236, 322, 956, 478))):
        a = Image.open(os.path.join(CAPTURI, cap)).convert('RGB').crop((x0, y0, x1, y1))
        b = Image.open(os.path.join(OUT, macheta)).convert('RGB').crop((x0, y0, x1, y1))
        perechi.append((a, b))
    L = 720
    H = sum(a.height for a, _ in perechi) + 8 * (len(perechi) - 1)
    foaie = Image.new('RGB', (2 * L + 8, H), (0, 0, 0))
    y = 0
    for a, b in perechi:
        foaie.paste(a, (0, y))
        foaie.paste(b, (L + 8, y))
        y += a.height + 8
    foaie.save(os.path.join(OUT, 'inainte_dupa.png'))


def main():
    folder = sys.argv[1] if len(sys.argv) > 1 else PANOU
    P.update(piese(folder))
    os.makedirs(OUT, exist_ok=True)
    foaie_benzi()
    rele = foaie_marimi()
    macheta_eveniment()
    macheta_harta()
    macheta_tabara()
    macheta_inventar()
    foaie_margini()
    foaie_act1_sau_sul()
    foaie_inainte_dupa()
    print('scrise în', OUT)
    if rele:
        sys.exit('nu trece: ' + '; '.join(rele))


if __name__ == '__main__':
    main()
