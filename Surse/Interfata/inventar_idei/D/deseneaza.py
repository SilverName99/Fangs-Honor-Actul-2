# -*- coding: utf-8 -*-
"""Ideea D, „Grupul în picioare”: desenează ecran.png, magazin.png, sase.png, pas_in_fata.png, tras.png (alese de autor, nu se
mai scriu niciodată: se redesenează și se compară) și foile de același fel făcute după aceea (vezi ECRANE, la sfârșit).
Rulare: python deseneaza.py [ecran magazin sase pas_in_fata tras cufar asteapta asteapta_intrebare poveste poveste_goala magazin_mult gol nepotrivit]
Toate măsurile sunt în pixeli de 1920x1080; se desenează de două ori mai mare (S = 2) și se micșorează la sfârșit."""
import os, sys
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops

AICI = os.path.dirname(os.path.abspath(__file__))
P = os.path.abspath(os.path.join(AICI, '..', '..', '..', '..'))
A = P + '/Assets/'
ACT1 = os.path.abspath(os.path.join(P, '..', 'Fangs&Honor Visual Novel', 'Actul 1', 'Interfata')) + '/'
FUNDAL = P + '/_teste/revizie/cap_dupa/tur1_06_harta.jpg'
S, W, H = 2, 1920, 1080

# --- culori
CREM, CREM2 = (240, 224, 192), (205, 184, 148)
AUR, AUR2 = (233, 190, 104), (150, 110, 56)
VERDE, ROSU = (176, 206, 128), (232, 128, 98)
CERNEALA = (48, 28, 14)
STINS = (128, 108, 82)      # scrisul unui buton care nu se poate apăsa

def s(v): return int(round(v * S))

# --- litere
_f = {}
def font(fam, px, w=400):
    k = (fam, px, w)
    if k not in _f:
        if fam == 'cinzel':
            f = ImageFont.truetype(A + 'Fonts/Cinzel/Cinzel.ttf', s(px)); f.set_variation_by_axes([w])
        else:
            f = ImageFont.truetype('C:/Windows/Fonts/' + {'g': 'georgia.ttf', 'gb': 'georgiab.ttf', 'gi': 'georgiai.ttf'}[fam], s(px))
        _f[k] = f
    return _f[k]

_img = {}
def img(cale):
    if cale not in _img:
        for c in (A + cale, ACT1 + cale, P + '/' + cale, cale):
            if os.path.exists(c):
                im = Image.open(c).convert('RGBA'); _img[cale] = im.crop(im.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()); break
    return _img[cale]

def la(cale, w=None, h=None, cutie=None):
    im = img(cale) if isinstance(cale, str) else cale
    if cutie: k = min(s(cutie[0]) / im.width, s(cutie[1]) / im.height)
    elif h: k = s(h) / im.height
    else: k = s(w) / im.width
    return im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)

def ton(im, k=1.0, sat=1.0, cald=0.0):
    a = np.asarray(im).astype(np.float32); rgb = a[..., :3]
    g = rgb.mean(-1, keepdims=True)
    rgb = (g + (rgb - g) * sat) * k * np.array([1 + cald, 1, 1 - cald])
    return Image.fromarray(np.dstack([np.clip(rgb, 0, 255), a[..., 3]]).astype(np.uint8), 'RGBA')

class Panza:
    def __init__(p, im): p.im = im.convert('RGBA'); p.d = ImageDraw.Draw(p.im)
    def pune(p, im, x, y, ax=0, ay=0, op=1.0):
        """x, y în pixeli de ecran; ax, ay = ancora (0 stânga/sus, .5 mijloc, 1 dreapta/jos)"""
        if op < 1:
            im = im.copy(); im.putalpha(im.getchannel('A').point(lambda a: int(a * op)))
        X, Y = round(x * S - im.width * ax), round(y * S - im.height * ay)
        strat = Image.new('RGBA', p.im.size); strat.paste(im, (X, Y)); p.im.alpha_composite(strat); p.d = ImageDraw.Draw(p.im)
        return X / S, Y / S, im.width / S, im.height / S
    def umbra(p, im, x, y, ax=0, ay=0, raza=8, dx=0, dy=4, op=.6, cul=(0, 0, 0), gros=0):
        m = s(raza * 3 + gros)
        a = Image.new('L', (im.width + 2 * m, im.height + 2 * m)); a.paste(im.getchannel('A'), (m, m))
        if gros: a = Image.fromarray(cv2.dilate(np.asarray(a), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * s(gros) + 1,) * 2)))
        a = a.filter(ImageFilter.GaussianBlur(s(raza))).point(lambda v: min(255, int(v * op)))
        u = Image.new('RGBA', a.size, cul + (0,)); u.putalpha(a)
        X, Y = x * S - im.width * ax - m + s(dx), y * S - im.height * ay - m + s(dy)
        p.pune(u, X / S, Y / S)
    def text(p, x, y, t, f, cul=CREM, anc='lm', umbra=True, pe=None):
        if umbra:
            q = Image.new('L', p.im.size); ImageDraw.Draw(q).text((x * S, y * S + 3), t, font=f, fill=255, anchor=anc)
            bb = q.getbbox()
            if bb:
                bb = (max(0, bb[0] - 14), max(0, bb[1] - 14), min(q.width, bb[2] + 14), min(q.height, bb[3] + 14))
                z = q.crop(bb).filter(ImageFilter.GaussianBlur(4)).point(lambda v: min(255, int(v * 1.5)))
                n = Image.new('RGBA', z.size, (10, 5, 2, 0)); n.putalpha(z.point(lambda v: int(v * .85))); p.im.alpha_composite(n, bb[:2]); p.d = ImageDraw.Draw(p.im)
        p.d.text((x * S, y * S), t, font=f, fill=cul, anchor=anc)
        return p.d.textlength(t, font=f) / S
    def lat(p, t, f): return p.d.textlength(t, font=f) / S
    def randuri(p, x, y, t, f, lat, pas, cul=CREM, **k):
        """textul rupt pe rânduri; y = mijlocul primului rând; întoarce mijlocul rândului de după"""
        r = ''
        for c in t.split(' '):
            if r and p.lat(r + ' ' + c, f) > lat: p.text(x, y, r, f, cul, **k); y += pas; r = c
            else: r = (r + ' ' + c).strip()
        p.text(x, y, r, f, cul, **k); return y + pas

def lumina(p, x, y, rx, ry, cul, op):
    """pată moale de lumină sau de umbră (o singură imagine rotundă, colorată din cod)"""
    w, h = s(rx * 2), s(ry * 2)
    yy, xx = np.mgrid[0:h, 0:w]
    r = np.hypot((xx - w / 2) / (w / 2), (yy - h / 2) / (h / 2)); a = np.clip(1 - r, 0, 1); a = a * a * (3 - 2 * a)
    im = np.zeros((h, w, 4), np.uint8); im[..., :3] = cul; im[..., 3] = (a * op * 255)
    p.pune(Image.fromarray(im, 'RGBA'), x, y, .5, .5)

# --- materialele, din bucățile Actului 1
def piele():
    """Pielea coperții cărții din Actul 1 (ui_prolog_coperta), întinsă la lățimea ecranului, fără romb și fără ramă."""
    c = P + '/Surse/Interfata/inventar_idei/D/piele.png'
    if os.path.exists(c): return Image.open(c).convert('RGB')
    src = np.asarray(img('Resources/Actul1/ui_prolog_coperta.png').convert('RGB')).astype(np.float32)
    rnd = np.random.RandomState(7); B, O = 190, 70
    zone = [(130, 180, 640, 80), (130, 860, 640, 40), (95, 190, 60, 560), (560, 190, 60, 560), (110, 130, 90, 60)]
    ok = [(x, y) for zx, zy, zw, zh in zone for x in range(zx, zx + zw, 12) for y in range(zy, zy + zh, 12)
          if x + B < 815 and y + B < 1030 and not any(abs(px - 440) / 200 + abs(py - 525) / 290 < 1 for px in (x, x + B/2, x + B) for py in (y, y + B/2, y + B))
          and not ((x < 215 or x + B > 700) and (y < 145 or y + B > 930))]
    Wt, Ht, pas = 1920, 400, B - O
    ny, nx = (Ht - O + pas - 1) // pas, (Wt - O + pas - 1) // pas
    out = np.zeros((ny * pas + O, nx * pas + O, 3), np.float32)
    def taie(e):   # tăietura cea mai puțin vizibilă, de sus în jos
        c = e.copy()
        for i in range(1, len(c)):
            c[i] += np.minimum(np.minimum(np.roll(c[i-1], 1), np.roll(c[i-1], -1)), c[i-1])
        m = np.ones_like(e); j = int(c[-1].argmin())
        for i in range(len(c) - 1, -1, -1):
            m[i, :j] = 0
            if i: j = max(0, j - 1) + int(c[i-1, max(0, j-1):j+2].argmin())
        return cv2.GaussianBlur(m, (0, 0), 3)
    for r in range(ny):
        for q in range(nx):
            y, x = r * pas, q * pas; v = out[y:y+B, x:x+B]; best = None
            for px, py in [ok[i] for i in rnd.choice(len(ok), 160)]:
                b = src[py:py+B, px:px+B]
                if rnd.rand() < .5: b = b[:, ::-1]
                e = 0
                if q: e += ((v[:, :O] - b[:, :O]) ** 2).mean()
                if r: e += ((v[:O] - b[:O]) ** 2).mean()
                if best is None or e < best[0]: best = (e, b)
            b = best[1]; m = np.ones((B, B), np.float32)
            if q: m[:, :O] *= taie(((v[:, :O] - b[:, :O]) ** 2).sum(-1))
            if r: m[:O] *= taie(((v[:O] - b[:O]) ** 2).sum(-1).T).T
            out[y:y+B, x:x+B] = v * (1 - m[..., None]) + b * m[..., None]
    o = out[:Ht, :Wt]; g = o.mean(-1, keepdims=True); o = g + (o - g) * .66; o = cv2.GaussianBlur(o, (0, 0), 1.2) * .5 + cv2.GaussianBlur(o, (0, 0), 30) * .5; o *= 1.16
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.save(c); return im

def fundalul():
    im = cv2.imdecode(np.fromfile(FUNDAL, np.uint8), 1)
    m = np.zeros(im.shape[:2], np.uint8)   # în joc interfața hărții e ascunsă înainte de poză; aici e ștearsă
    for x, y, w, h in [(20, 15, 370, 120), (15, 158, 360, 125), (12, 285, 302, 140), (418, 135, 215, 62), (800, 5, 315, 90), (1160, 8, 280, 145), (1440, 12, 470, 180), (45, 965, 320, 70), (1715, 912, 200, 150), (995, 85, 45, 75)]:
        m[y:y+h, x:x+w] = 255
    harta = np.asarray(Image.open(A + 'Art/Baum/Harta/fundal.png').convert('RGB').resize((W, H), Image.LANCZOS))[..., ::-1].astype(np.float32)
    mm = cv2.GaussianBlur(cv2.dilate(m, np.ones((9, 9))), (0, 0), 6)[..., None].astype(np.float32) / 255
    im = im * (1 - mm) + harta * .8 * mm
    im = cv2.GaussianBlur(im, (0, 0), 8).astype(np.float32)[..., ::-1]
    g = im.mean(-1, keepdims=True); im = (g + (im - g) * .95) * np.array([.70, .63, .54])
    return Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * S, H * S), Image.BICUBIC)

YB, YT = 700, 734    # bara de lemn; de unde începe pielea
def tava(p, romb=True):
    """scândura de sus + pielea + o singură linie de aur"""
    lp = Image.new('RGBA', (s(W), s(60))); ImageDraw.Draw(lp).rectangle([0, s(20), s(W), s(60)], fill=(0, 0, 0, 255))
    p.umbra(lp, 0, YB - 20, raza=16, dy=-4, op=.8)
    k = piele().crop((0, 0, W, H - YT)).resize((W * S, (H - YT) * S), Image.BICUBIC)
    a = np.asarray(k).astype(np.float32); h, w = a.shape[:2]
    y = np.arange(h)[:, None, None] / h; x = np.abs(np.arange(w) / w - .5)[None, :, None] * 2
    a *= (1.12 - .42 * y ** 1.6) * (1.05 - .38 * x ** 3)
    a[:s(16)] *= np.linspace(.35, 1, s(16))[:, None, None]       # umbra scândurii pe piele
    p.pune(Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).convert('RGBA'), 0, YT)
    pl = img('Lupta/ui_lupta_bara_sus.png'); pl = pl.crop((180, 22, 1780, 60)).resize((W * S, s(YT - YB + 2)), Image.LANCZOS)
    p.pune(ton(pl, .95, .85), 0, YB)
    for yy, c, g in [(YT - .5, (24, 13, 6), 2), (YT + 1.5, (196, 148, 72), 1.5), (YB + .5, (190, 140, 78), 1)]:
        p.d.rectangle([0, s(yy), W * S, s(yy) + s(g) - 1], fill=c)
    if not romb: return
    o = la('Art/Interfata/Panou/Ornament.png', w=170); p.umbra(o, W / 2, YB + 18, .5, .5, raza=4, dy=2, op=.9); p.pune(o, W / 2, YB + 18, .5, .5)

_loc = {}
def loc(d, plin=True, ales=False):
    """un loc pentru un lucru: o adâncitură în piele, luminată dinăuntru; un singur desen, felia se întinde"""
    k = (d, plin, ales)
    if k in _loc: return _loc[k]
    n = s(d); yy, xx = np.mgrid[0:n, 0:n] / n
    r = np.hypot(xx - .5, yy - .46); t = np.clip(1 - r / .68, 0, 1)[..., None]
    c = np.array([40, 24, 13]) * (1 - t) + np.array([174, 121, 70]) * t if plin else np.array([24, 14, 8]) * (1 - t) + np.array([40, 25, 15]) * t
    tx = np.asarray(piele().crop((300, 100, 300 + d, 100 + d)).resize((n, n), Image.BICUBIC)).astype(np.float32).mean(-1, keepdims=True); tx /= tx.mean()
    c = c * (.75 + .25 * tx)
    m = Image.new('L', (n, n)); ImageDraw.Draw(m).rounded_rectangle([0, 0, n - 1, n - 1], s(10), fill=255)
    ad = np.asarray(ImageChops.offset(m, 0, s(5)).filter(ImageFilter.GaussianBlur(s(5)))).astype(np.float32)[..., None] / 255
    c = c * (.35 + .65 * ad)
    im = Image.fromarray(np.clip(c, 0, 255).astype(np.uint8)).convert('RGBA'); im.putalpha(m.point(lambda v: v if plin else int(v * .60)))
    dd = ImageDraw.Draw(im)
    dd.rounded_rectangle([0, 0, n - 1, n - 1], s(10), outline=(255, 214, 130) if ales else (124, 90, 50) if plin else (66, 45, 27), width=s(3 if ales else 1.2))
    _loc[k] = im; return im

def lucru(p, x, y, d, cale, n=None, ales=False, plin=None, op=1, desen=.78):
    plin = cale is not None if plin is None else plin
    l = loc(d, plin, ales)
    if ales: p.umbra(l, x, y, raza=9, dy=0, op=.85, cul=(255, 190, 84), gros=2)
    p.pune(l, x, y)
    if cale:
        i = la(cale, cutie=(d * desen, d * desen))
        p.umbra(i, x + d / 2, y + d / 2, .5, .5, raza=3, dy=3, op=.7 * op); p.pune(i, x + d / 2, y + d / 2, .5, .5, op=op)
    if n and n > 1:
        px = 24 if d > 90 else 20
        p.d.text(((x + d - 7) * S, (y + d - 10) * S), str(n), font=font('gb', px), fill=(255, 246, 222), anchor='rs', stroke_width=s(2.2), stroke_fill=(26, 13, 5))

def buton(p, x, y, w, h, t, px=22, tare=False, stins=False):
    """tare = fapta, singurul buton aprins (pergament); celelalte: piele închisă, cu contur"""
    if tare:
        a = np.asarray(img('Resources/Actul1/ui_meniu_principal_panou.png').crop((120, 160, 760, 420)).resize((s(w), s(h)), Image.LANCZOS).convert('RGB')).astype(np.float32) * np.array([1, .93, .8])
    else:
        a = np.asarray(piele().crop((500, 60, 500 + w, 60 + h)).resize((s(w), s(h)), Image.BICUBIC)).astype(np.float32); g = a.mean(-1, keepdims=True); a = g / g.mean() * np.array([62, 40, 25])
    a = a * (1.06 - .24 * np.linspace(0, 1, a.shape[0])[:, None, None])
    b = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).convert('RGBA')
    m = Image.new('L', b.size); ImageDraw.Draw(m).rounded_rectangle([0, 0, b.width - 1, b.height - 1], s(8), fill=255); b.putalpha(m)
    d = ImageDraw.Draw(b); d.rounded_rectangle([0, 0, b.width - 1, b.height - 1], s(8), outline=(58, 34, 17) if tare else (150, 110, 60), width=s(2.5 if tare else 1.5))
    if tare:
        d.rounded_rectangle([s(4), s(4), b.width - 1 - s(4), b.height - 1 - s(4)], s(5), outline=(154, 108, 52), width=s(1))
        p.umbra(b, x, y, raza=9, dy=0, op=.55, cul=(255, 186, 80), gros=1)
    p.umbra(b, x, y, raza=4, dy=3, op=.7 * (.5 if stins else 1)); p.pune(b, x, y, op=.5 if stins else 1)
    p.text(x + w / 2, y + h / 2 - 1, t, font('gb', px), CERNEALA if tare else STINS if stins else CREM, 'mm', umbra=not tare)

def monede(p, x, y, n, px=26, d=34):
    p.pune(la('Art/Interfata/Iconite/Monede.png', w=d), x, y, 0, .5)
    return d + 10 + p.text(x + d + 10, y, n, font('gb', px), AUR)

def bara(p, x, y, w, h, k=1.0):
    p.d.rounded_rectangle([s(x) - 4, s(y) - 4, s(x + w) + 4, s(y + h) + 4], s(3), fill=(20, 9, 5), outline=(176, 130, 70), width=2)
    b = la('Art/Interfata/Bara/BaraViata.png', w=w).resize((s(w * k), s(h)), Image.LANCZOS).convert('RGB'); p.im.paste(b, (s(x), s(y))); p.d = ImageDraw.Draw(p.im)

def romburi(p, x, y, n, r=9):
    for i in range(3):
        cx, cy, R = (x + i * r * 2.5) * S, y * S, r * S
        p.d.polygon([(cx, cy - R), (cx + R * .86, cy), (cx, cy + R), (cx - R * .86, cy)], fill=(236, 188, 92) if i < n else (30, 18, 10), outline=(255, 226, 150) if i < n else (140, 106, 62), width=3)

def sageata(p, x, y, w=24, cul=CREM):
    p.d.line([(s(x), s(y)), (s(x + w - 5), s(y))], fill=cul, width=s(2.5)); p.d.polygon([(s(x + w), s(y)), (s(x + w - 9), s(y - 6)), (s(x + w - 9), s(y + 6))], fill=cul)

# --- oamenii
EC, IT, MR = 'Resources/Echipament/', 'Art/Interfata/Iteme/', 'Resources/Merinde/'
AB = 'Art/Interfata/Abilitati/'
OAMENI = {   # poza cu fața (când e ales), cum stă în rând, viața, armura, înălțimea față de Vale, locurile, abilitățile
    'Vale': (EC + 'ApozaVale.png', 'Surse/Vale/vale_odihna.png', 32, 5, 1.0, dict(arma=IT + 'Sabie.png', haina=EC + 'Vesta.png', pantaloni=EC + 'PantaloniPanza.png', mana=EC + 'Scut.png'), ['Impunsatura', 'LovituraScut', 'Garda', 'TaieturaLarga']),
    'Fratele Elian': (EC + 'ApozaElian.png', 'Surse/Elian/elian_odihna.png', 26, 0, 1.0, dict(haina=EC + 'Roba.png'), ['Elian_Vindecarea', 'Elian_LuminaOrbitoare', 'Elian_ScutulDeLumina', 'Elian_RazeleArzatoare']),
    'Finn': (EC + 'ApozaFinn.png', 'Surse/Finn/finn_odihna.png', 24, 0, .98, dict(arma=EC + 'Pumnal.png', haina=EC + 'Tunica.png', pantaloni=EC + 'PantaloniPeticiti.png'), ['Finn_CutitulAruncat', 'Finn_CutiteleGemene', 'Finn_PasInUmbra', 'Finn_CutitulOtravit']),
    'Roderick': (EC + 'ApozaRoderick.png', 'Surse/Roderick/roderick_odihna.png', 36, 6, 1.02, dict(arma=IT + 'Sabie.png'), ['Roderick_Lovitura', 'Roderick_Riposta', 'Roderick_Strapungere', 'Roderick_Strigat']),
    'Bram': (EC + 'ApozaBram.png', 'Surse/Bram/bram_odihna.png', 38, 4, .97, {}, ['Bram_LovituraDeTopor', 'Bram_Despicatura', 'Bram_ManaDeFierar', 'Bram_Zidul']),
    'Kaia': ('Surse/Satuc/oameni/kaia.png', 'Surse/Satuc/oameni/kaia.png', 28, 2, .97, {}, ['KaiaEmber_Glaive', 'KaiaEmber_Raget', 'KaiaEmber_Saltul', 'KaiaEmber_Semnul']),
}
DS = 'Resources/Actul1/ui_slot_'
LOCURI = [('Capul', 'cap', DS + 'cap.png', 0, 46), ('Arma', 'arma', DS + 'arma_primara.png', 0, 236), ('Pantalonii', 'pantaloni', DS + 'pantaloni.png', 0, 426),
          ('Haina', 'haina', DS + 'haina.png', 1, 46), ('Mâna a doua', 'mana', DS + 'arma_secundara.png', 1, 236)]
ZONA, LARG = 700, 400        # cât ține cel ales, cu locurile lui; cât de lat poate fi el (între coloane sunt 440)
DE = 22

def fat(nume, h, stanga=False):
    """cum stă în rând: se uită spre cel ales (desenele privesc spre dreapta; Kaia, spre stânga)"""
    im = img(OAMENI[nume][1]); im = la(im, h=h * OAMENI[nume][4])
    return im.transpose(Image.FLIP_LEFT_RIGHT) if stanga != (nume == 'Kaia') else im

def armura(p, x, y, a, b, f, h, cul=CREM):
    """scutul mic și armura; cu un lucru ales, „a → b”."""
    l = h * .95 + 6
    p.pune(la('Art/Interfata/Mici/Scut.png', h=h), x, y, 0, .5); x += l
    if b is None: return l + p.text(x, y - 1, str(a), f, cul)
    w = p.text(x, y - 1, str(a), f, CREM2) + 6; sageata(p, x + w, y, 20, VERDE); w += 26
    return l + w + p.text(x + w, y - 1, str(b), f, VERDE)

def lat_armura(p, a, b, f, h): return h * .95 + 6 + p.lat(str(a), f) + (0 if b is None else 32 + p.lat(str(b), f))

def banda(p, cx, nume, plus, ingust, gol=0):
    """la picioarele celorlalți: numele, viața și armura"""
    viata, arm = OAMENI[nume][2:4]; b = arm + plus if plus else None; f = font('gb', 24)
    p.text(cx, 638, nume, font('cinzel', 25 if ingust else 29, 700), CREM, 'mm')
    lb = 46 + min(0, 2 * gol) if ingust else 118; g = 10 if ingust else 20
    tot = lb + 9 + p.lat(str(viata), f) + g + lat_armura(p, arm, b, f, 25); x = cx - tot / 2; y = 672
    bara(p, x, y - 5, lb, 11); x += lb + 9; x += p.text(x, y - 1, str(viata), f) + g
    armura(p, x, y, arm, b, f, 25)

def scena(p, grup, ales, plus=None, ce=None, tinta=None, rau=False):
    """plus = cu cât crește armura cu lucrul ales; ce = locul lui; tinta = peste cine e tras"""
    n = len(grup); ingust = n > 4; h = 432 if ingust else 524; ia = grup.index(ales)
    poze = {g: fat(g, h, i > ia) for i, g in enumerate(grup) if g != ales}
    lat = {g: ZONA if g == ales else max(poze[g].width / S, 200 if ingust else 300) for g in grup}
    pana = 1748 if ia == n - 1 else 1880 if ingust else 1790      # în colț e steagul
    gol = (pana - DE - sum(lat.values())) / max(1, n - 1); x = DE if n > 1 else (W - ZONA) / 2; cx = {}
    for g in grup: cx[g] = x + lat[g] / 2; x += lat[g] + gol
    c = cx[ales]
    lumina(p, c, 330, 500, 440, (255, 172, 84), .46)              # lumina celui ales
    for g, i in poze.items():
        lumina(p, cx[g], 612, i.width / S * .72, 20, (0, 0, 0), .62)
        if g == tinta: p.umbra(i, cx[g], 614, .5, 1, raza=8, dy=0, op=.9, cul=(214, 62, 36) if rau else (255, 196, 92), gros=2)
        p.pune(ton(i, 1.12 if g == tinta else .86, .92), cx[g], 614, .5, 1)
        banda(p, cx[g], g, plus, ingust, gol)
    poza, _, viata, arm, k, pe, ab = OAMENI[ales]
    i = la(poza, h=612 * k); i = la(poza, w=LARG) if i.width > s(LARG) else i
    lumina(p, c, 640, i.width / S * .60, 24, (0, 0, 0), .62)
    e = la('Lupta/ui_lupta_inel.png', w=330); p.pune(e.resize((e.width, s(62))), c, 632, .5, .5, op=.8)
    p.umbra(i, c, 640, .5, 1, raza=16, dy=0, op=.42, cul=(255, 206, 120), gros=2)
    p.pune(ton(i, 1.08), c, 640, .5, 1)
    # cele cinci locuri
    d = 112; xs, xd = c - 220 - d, c + 220
    for nume, k, gol, dr, y in LOCURI:
        x = xd if dr else xs
        lucru(p, x, y, d, pe.get(k) or gol, ales=(k == ce and tinta is None), plin=k in pe or k == ce, op=1 if k in pe else .5, desen=.8 if k in pe else .62)
        p.text(x + d / 2, y + d + 19, nume, font('g', 21), CREM, 'mm')
    y0, q = 432, 52
    for i, a in enumerate(ab):
        x, y = xd + (i % 2) * (q + 8), y0 + (i // 2) * (q + 8)
        ic = la(AB + a + '.png', w=q); p.umbra(ic, x, y, raza=3, dy=2, op=.7); p.pune(ic, x, y)
    p.text(xd + d / 2, y0 + d + 19, 'Abilități', font('g', 21), CREM, 'mm')
    # banda celui ales
    b = arm + plus if plus else None
    y = 671; f = font('gb', 27); v = f'{viata} / {viata}'; fn = font('cinzel', 40, 700)
    if p.lat(ales, fn) > 220: fn = font('cinzel', 32, 700)
    rest = p.lat(ales, fn) + 24 + 12 + p.lat(v, f) + 24 + lat_armura(p, arm, b, f, 32) + 24 + 54; lb = min(168, 672 - rest); x = c - (rest + lb) / 2
    p.text(x, y - 1, ales, fn, AUR); x += p.lat(ales, fn) + 24
    bara(p, x, y - 7, lb, 15); x += lb + 12; x += p.text(x, y - 1, v, f) + 24
    x += armura(p, x, y, arm, b, f, 32) + 26
    romburi(p, x, y, 1, 10)
    return cx

def steag_desen():
    """steagul din Actul 1, cu broderia de jos micșorată, ca să încapă două rânduri de litere"""
    c = AICI + '/steag.png'
    if not os.path.exists(c):
        im = Image.open(A + 'Resources/Actul1/ui_inventar_semn.png').convert('RGBA'); a = np.asarray(im).copy(); h, w = a.shape[:2]
        zona = np.zeros((h, w), np.uint8); cv2.fillPoly(zona, [np.array([(38, 240), (w - 39, 240), (w - 39, 326), (w // 2, 438), (38, 326)])], 255)
        aur = ((a[..., 0].astype(int) > a[..., 2].astype(int) - 12) & (zona > 0)).astype(np.uint8) * 255
        m = cv2.dilate(aur, np.ones((7, 7)))
        curat = cv2.inpaint(a[..., :3].copy(), m, 7, cv2.INPAINT_TELEA)
        curat = np.where(m[..., None] > 0, np.clip(curat + np.random.RandomState(1).normal(0, 5, (h, w, 1)), 0, 255), curat).astype(np.uint8)
        o = Image.fromarray(np.dstack([a[..., :3], cv2.GaussianBlur(cv2.dilate(aur, np.ones((3, 3))), (0, 0), 1)]), 'RGBA').crop((38, 240, w - 38, 438))
        k = .62; o = o.resize((round(o.width * k), round(o.height * k)), Image.LANCZOS)
        im = Image.fromarray(np.dstack([curat, a[..., 3]]), 'RGBA'); im.alpha_composite(o, ((w - o.width) // 2, 432 - o.height)); im.save(c)
    return Image.open(c)

def steag(p, t1='Obiecte de', t2='poveste'):
    f = steag_desen().resize((s(162), s(222)), Image.LANCZOS); p.umbra(f, 1825, -14, .5, 0, raza=8, dy=5, op=.7); p.pune(ton(f, .92, .9), 1825, -14, .5, 0)
    p.text(1825, 77, t1, font('gb', 20), CREM, 'mm'); p.text(1825, 102, t2, font('gb', 20), CREM, 'mm')

# --- tava
YC, YS, JOS = 770, 808, 1036          # mijlocul titlurilor; de unde încep locurile; unde se termină
XS, XM, XN, XD = 40, 488, 1222, 1622
def titlu(p, x, t, coada='', f2=None):
    l = p.text(x, YC, t, font('cinzel', 29, 700), AUR)
    if coada: l += 14 + p.text(x + l + 14, YC, coada, f2 or font('gb', 24), CREM)
    return l

def despart(p, x):
    for i in range(s(272)):
        t = 1 - abs(i / s(272) - .5) * 2; k = min(1, t * 2.2) * .55
        px = p.im.getpixel((s(x), s(764) + i)); p.d.rectangle([s(x), s(764) + i, s(x) + 2, s(764) + i], fill=tuple(int(a * (1 - k) + b * k) for a, b in zip(px, (196, 148, 80, 255))))

NEPURTATE = [EC + 'Caciula.png', EC + 'Mantie.png', EC + 'Gambeson.png', EC + 'Coif.png', IT + 'Sabie.png']
DOISPRE = [(EC + 'Lemne.png', 2), (IT + 'Paine.png', 6), (MR + 'Carne.png', 2), (MR + 'Apa.png', 4), (IT + 'PotiuneViata.png', 2), (IT + 'Pansament.png', 3), (IT + 'LeacOtrava.png', 1), (EC + 'Ratii.png', 2)]
SASE = [[(EC + 'Ratii.png', 10), (EC + 'Ratii.png', 8), (EC + 'Lemne.png', 10), (EC + 'Lemne.png', 2), (IT + 'Paine.png', 10), (IT + 'Paine.png', 5), (MR + 'Carne.png', 10), (MR + 'Carne.png', 1), (MR + 'Tocana.png', 2), (MR + 'Apa.png', 10), (MR + 'Apa.png', 10), (MR + 'Apa.png', 5)],
        [(MR + 'Lapte.png', 1), (MR + 'Bere.png', 4), (IT + 'PotiuneViata.png', 2), (IT + 'Pansament.png', 3), (IT + 'LeacOtrava.png', 1), (MR + 'BlanaLup.png', 2)], []]

def rucsac(p, sase, ales_nep=3, luat=False, lucruri=None, nep=None, ales_ruc=None, scris=None):
    DOI, NEP = DOISPRE if lucruri is None else lucruri, NEPURTATE if nep is None else nep
    if not sase:
        d, g = 110, 8
        titlu(p, XM, 'Rucsac', scris or f'{len(DOI)} / 12')
        for i in range(12):
            it = DOI[i] if i < len(DOI) else (None, 0)
            lucru(p, XM + i % 6 * (d + g), YS + i // 6 * (d + g), d, *it, ales=i == ales_ruc)
        x = XM + 6 * d + 5 * g                                     # două șei închise: încă șase locuri fiecare
        for ic in ('Cal', 'Zimbrac'):
            x -= p.lat('+6 locuri', font('g', 21)); p.text(x, YC, '+6 locuri', font('g', 21), CREM2); x -= 40
            p.pune(ton(la(f'Art/Interfata/Iconite/{ic}.png', cutie=(36, 36)), .95, .85), x + 16, YC, .5, .5)
            p.pune(la('Art/Interfata/Iconite/Lacat.png', h=22), x + 29, YC + 9, .5, .5); x -= 22
    else:
        d, g = 79, 5
        x = XM
        for lucruri, cate, col, ic, t in zip(SASE, (12, 6, 6), (4, 2, 2), (None, 'Zimbrac', 'Cal'), ('Rucsac', 'Zimbrac', 'Cal')):
            if ic:
                p.pune(la(f'Art/Interfata/Iconite/{ic}.png', cutie=(34, 34)), x + 17, YC, .5, .5)
                p.text(x + 42, YC, t, font('cinzel', 23, 700), AUR)
            else: titlu(p, x, t, '18 / 24')
            for i in range(cate):
                it = lucruri[i] if i < len(lucruri) else (None, 0)
                lucru(p, x + i % col * (d + g), YS - 6 + i // col * (d + g), d, *it, desen=.84)
            x += col * d + (col - 1) * g + 21.5
    titlu(p, XN, 'Nepurtate', 'nu țin loc', font('gi', 21))
    col, d, g = (3, 110, 8) if not sase else (4, 79, 5)
    for i in range(col * (2 if not sase else 3)):
        c = NEP[i] if i < len(NEP) else None
        lucru(p, XN + i % col * (d + g), YS - 6 * sase + i // col * (d + g), d, c, ales=i == ales_nep and not luat, desen=.8, op=.3 if luat and i == ales_nep else 1)

def dreapta(p, gata, zi, ies, inchide):
    L = 264; monede(p, XD, YC, '30 de monede', 25, 36)
    r = la(EC + 'Ratii.png', w=82); p.umbra(r, XD, 839, 0, .5, raza=4, op=.6); p.pune(r, XD, 839, 0, .5)
    p.text(XD + 94, 825, f'{gata} rații' if gata < 20 and gata != 1 else f'{gata} de rații', font('gb', 25), CREM)
    p.text(XD + 94, 855, f'se mănâncă {zi} pe zi', font('g', 20), CREM2)
    p.text(XD, 899, f'Din merinde mai ies {ies}.' if ies else 'N-ai merinde pentru rații.', font('g', 21), CREM2)
    buton(p, XD, 922, 128, 44, 'Fă rația', 21, stins=not ies); buton(p, XD + 136, 922, 128, 44, f'Toate ({ies})' if ies else 'Toate', 21, stins=not ies)
    buton(p, XD, JOS - 48, L, 48, inchide, 24)

def ales_jos(p, cale, nume, descriere, urmare, fapta=None, cate=None, stins=False, rau=False, a_doua=None, arunca=False):
    """a_doua = al doilea buton, închis, lângă faptă; arunca = lucrul e din rucsac și se poate arunca"""
    titlu(p, XS, nume)
    lumina(p, XS + 78, 900, 120, 130, (255, 190, 100), .30)
    jos = cate or a_doua; i = la(cale, cutie=(152, 206 if not jos else 160)); y = 922 if not jos else 886
    p.umbra(i, XS + 78, y, .5, .5, raza=8, dy=6, op=.8); p.pune(i, XS + 78, y, .5, .5)
    x = XS + 178; y = p.randuri(x, 822, descriere, font('gi', 21), 232, 27, CREM2)
    p.randuri(x, y + 12, urmare, font('gb', 21), 236, 27, ROSU if rau else CREM)
    if arunca: buton(p, 364, 752, 90, 36, 'Aruncă', 19)
    if cate:
        buton(p, XS, JOS - 48, 46, 48, '−', 28); p.text(XS + 75, JOS - 25, str(cate), font('gb', 30), CREM, 'mm'); buton(p, XS + 104, JOS - 48, 46, 48, '+', 28)
    if a_doua: buton(p, XS, JOS - 48, 202, 48, fapta, 23, tare=True); buton(p, XS + 212, JOS - 48, 202, 48, a_doua, 23)
    elif stins: buton(p, x, JOS - 48, 232, 48, fapta, 24, stins=True)
    elif fapta: buton(p, 202 if cate else x, JOS - 48, 252 if cate else 232, 48, fapta, 21 if cate else 24, tare=True)

def inventar(fisier, grup, ales='Vale', sase=False, tras=None):
    p = Panza(FUND()); cx = scena(p, grup, ales, 2, 'cap', tras); steag(p); tava(p)
    lui = {'Vale': 'lui Vale', 'Finn': 'lui Finn', 'Fratele Elian': 'Fratelui Elian', 'Roderick': 'lui Roderick'}
    a = OAMENI[tras or ales][3]
    ales_jos(p, EC + 'Coif.png', 'Coif de fier', 'Coif deschis, cu apărătoare de nas.', f'Îl pui {lui[tras or ales]}: armura crește de\u00a0la\u00a0{a}\u00a0la\u00a0{a + 2}.', 'Pune-l')
    despart(p, 471); rucsac(p, sase, luat=bool(tras)); despart(p, 1599)
    dreapta(p, *((18, 6, 28) if sase else (2, 4, 4)), 'Închide')
    if tras:
        i = la(EC + 'Coif.png', h=104); p.umbra(i, cx[tras] + 26, 236, .5, .5, raza=9, dy=8, op=.75); p.pune(i, cx[tras] + 26, 236, .5, .5)
        p.pune(la('Surse/Interfata/cursor.png', w=58), cx[tras] + 40, 256)
    gata(p, fisier)

def magazin():
    p = Panza(FUND())
    lumina(p, 372, 330, 520, 460, (255, 168, 78), .46)
    m = la('Art/Dialog/Portrete/negustor_normal.png', h=664); p.umbra(m, 356, YB + 8, .5, 1, raza=16, dy=0, op=.38, cul=(255, 206, 120), gros=2); p.pune(m, 356, YB + 8, .5, 1)
    p.text(740, 168, 'Negustorul', font('cinzel', 46, 700), AUR); p.text(742, 218, 'Prețul e pentru o bucată.', font('gi', 24), CREM); p.text(742, 256, 'Ca să vinzi, alegi un lucru din rucsac.', font('gi', 24), CREM)
    tava(p, False)
    for i, (c, n, pr, h) in enumerate([(IT + 'Paine.png', 'Pâine', 2, 214), (MR + 'Carne.png', 'Carne friptă', 3, 246), (MR + 'Apa.png', 'Apă', 1, 250)]):
        x = 900 + i * 350; o = la(c, h=h)
        lumina(p, x, YB + 6, o.width / S * .56, 16, (0, 0, 0), .9)
        if i == 0: p.umbra(o, x, YB + 10, .5, 1, raza=9, dy=0, op=.8, cul=(255, 190, 84), gros=2)
        p.pune(ton(o, 1 if i == 0 else .9), x, YB + 10, .5, 1)
        p.text(x, 372, n, font('cinzel', 30, 700), AUR if i == 0 else CREM, 'mm')
        t = f'{pr} monede' if pr > 1 else '1 monedă'; f = font('gb', 25); tot = 44 + p.lat(t, f); monede(p, x - tot / 2, 412, t, 25)
    ales_jos(p, IT + 'Paine.png', 'Pâine', 'O pâine rotundă, cu coaja tare.', 'Ai 6; mai încap 4 pe același loc.', 'Cumpără · 6 monede', 3)
    despart(p, 471); rucsac(p, False, None); despart(p, 1599); dreapta(p, 2, 4, 4, 'Înapoi')
    gata(p, 'magazin')

_fund = None
def FUND():
    global _fund
    if _fund is None:
        p = Panza(fundalul())
        a = np.asarray(p.im.convert('RGB')).astype(np.float32); h, w = a.shape[:2]
        y = np.arange(h)[:, None, None] / h; x = np.abs(np.arange(w) / w - .5)[None, :, None] * 2
        a *= (1 - .30 * x ** 2.5) * (1 - .30 * np.clip((y - .40) / .25, 0, 1)) * (.72 + .28 * np.clip(y / .16, 0, 1))
        _fund = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    return _fund

ALESE = ('ecran', 'magazin', 'sase', 'pas_in_fata', 'tras')       # imaginile alese de autor: nu se scriu peste ele
def gata(p, nume):
    im = p.im.convert('RGB').resize((W, H), Image.LANCZOS); c = f'{AICI}/{nume}.png'
    if nume in ALESE and os.path.exists(c):
        d = np.abs(np.asarray(im).astype(int) - np.asarray(Image.open(c).convert('RGB')).astype(int))
        print(nume, 'e cea aleasă, nu o scriu; diferența cea mai mare:', d.max())
    else: im.save(c); print(nume)

# --- foile de același fel, făcute după alegere
CUFAR, HARTA7 = AICI + '/cufar_generat.png', 'Art/Interfata/Iconite/HartaZonei.png'
SCRISOARE, TROFEU = AICI + '/surse/scrisoare.png', AICI + '/surse/steag_garnizoana.png'

def marfa(p, x, jos, cale, h, ales=False, stins=False):
    """un lucru mare pe scândură (jos = unde stă); cel mult h înalt"""
    o = la(cale, h=h) if not isinstance(h, tuple) else la(cale, cutie=h)
    lumina(p, x, jos - 4, o.width / S * .56, 16, (0, 0, 0), .9)
    if ales: p.umbra(o, x, jos, .5, 1, raza=9, dy=0, op=.8, cul=(255, 190, 84), gros=2)
    p.pune(ton(o, 1 if ales else .9), x, jos, .5, 1)

# cufărul din camera lui Vale: 40 de locuri, 10 pe rând; ce nu e purtat, 3 pe rând, nu ține loc
CX, CY, CK = 161, 4, .78                       # colțul imaginii de 2048x1024 și scara ei
CD, CG, CL, CN, CS = 82, 6, 361, 1307, 256     # locul, golul, stânga locurilor, stânga nepurtatelor, sus
IN_CUFAR = [(EC + 'Lemne.png', 10), (EC + 'Lemne.png', 6), (IT + 'Paine.png', 4), (MR + 'Bere.png', 3), (MR + 'Lapte.png', 2), (MR + 'BlanaLup.png', 4), (MR + 'Piele.png', 1),
            (IT + 'Pansament.png', 3), (IT + 'PotiuneViata.png', 1), (IT + 'PotiuneVigoare.png', 2), (IT + 'LeacOtrava.png', 2)]
def cufar():
    p = Panza(FUND()); lumina(p, W / 2, 380, 1000, 520, (255, 168, 78), .40)
    c = la(CUFAR, w=2048 * CK * img(CUFAR).width / 2048)
    x0, y0 = W / 2 - c.width / S / 2, CY + 8 * CK
    p.umbra(c, x0, y0, raza=18, dy=6, op=.8); p.pune(ton(c, .92, .84), x0, y0)
    f1, f2 = font('cinzel', 42, 700), font('gb', 28); t1, t2 = 'Cufărul', f'{len(IN_CUFAR)} / 40 de locuri'
    x = W / 2 - (p.lat(t1, f1) + 22 + p.lat(t2, f2)) / 2
    p.text(x, 112, t1, f1, AUR); p.text(x + p.lat(t1, f1) + 22, 114, t2, f2, CREM)
    p.text(CL, 229, 'Ce lași aici rămâne acasă, în Baum.', font('gi', 22), CREM2)
    l = p.text(CN, 228, 'Nepurtate', font('cinzel', 22, 700), AUR); p.text(CN + l + 10, 229, 'nu țin loc', font('gi', 19), CREM)
    for i in range(40): lucru(p, CL + i % 10 * (CD + CG), CS + i // 10 * (CD + CG), CD, *(IN_CUFAR[i] if i < len(IN_CUFAR) else (None, 0)), desen=.84)
    nep = [EC + 'Coif.png', EC + 'PantaloniPiele.png']
    for i in range(12): lucru(p, CN + i % 3 * (CD + CG), CS + i // 3 * (CD + CG), CD, nep[i] if i < len(nep) else None, desen=.8)
    tava(p, False)
    ales_jos(p, EC + 'Ratii.png', 'Rații', 'Mâncare și băutură: una de om pe zi.', 'Grupul rămâne fără rații.', 'În cufăr', 2, arunca=True)
    despart(p, 471); rucsac(p, False, None, nep=[EC + 'Caciula.png', EC + 'Mantie.png', EC + 'Gambeson.png'], ales_ruc=7); despart(p, 1599); dreapta(p, 2, 4, 4, 'Închide')
    gata(p, 'cufar')

# ce s-a găsit și n-are încă loc: aceeași scândură ca la negustor
def vale_la_scandura(p):
    lumina(p, 300, 360, 520, 460, (255, 168, 78), .46)
    m = la('Art/Dialog/Portrete/vale_normal.png', h=600); y = YB + 8
    p.umbra(m, -14, y, 0, 1, raza=16, dy=0, op=.38, cul=(255, 206, 120), gros=2); p.pune(m, -14, y, 0, 1)

GASITE = [(MR + 'Carne.png', 'Carne friptă', 6, 'au loc', 236), (MR + 'Bere.png', 'Bere', 2, 'au loc', 236), (MR + 'BlanaLup.png', 'Blană de lup', 3, 'n-au loc', 190), (EC + 'Coif.png', 'Coif de fier', 1, 'nu ține loc', 236)]
def gasite(p, lista, ales, x0=770, pas=306):
    for i, (c, n, k, loc_, h) in enumerate(lista):
        x = x0 + i * pas; marfa(p, x, YB + 10, c, (246, h), i == ales)
        p.text(x, 384, n, font('cinzel', 29, 700), AUR if i == ales else CREM, 'mm')
        t = (f'×{k} · ' if k > 1 else '') + loc_
        p.text(x, 422, t, font('gb', 23), ROSU if loc_ == 'n-au loc' else VERDE if loc_ == 'au loc' else CREM2, 'mm')

UNSPREZECE = DOISPRE + [(MR + 'Lapte.png', 1), (IT + 'PotiuneVigoare.png', 1), (MR + 'Piele.png', 1)]
def asteapta():
    p = Panza(FUND()); vale_la_scandura(p)
    p.text(650, 118, 'De luat', font('cinzel', 46, 700), AUR)
    p.text(652, 170, 'Ce rămâne aici nu se mai poate lua.', font('gi', 24), CREM); p.text(652, 208, 'Din rucsac poți trage pe scândură ce vrei să lași.', font('gi', 24), CREM)
    buton(p, 650, 248, 236, 48, 'Ia tot ce încape', 23)
    tava(p, False); gasite(p, GASITE, 0)
    ales_jos(p, MR + 'Carne.png', 'Carne friptă', 'Carne friptă, învelită în pânză.', 'Ai 2; mai încap 8 pe același loc.', 'Ia-le', a_doua='Lasă-le')
    despart(p, 471); rucsac(p, False, None, lucruri=UNSPREZECE, nep=NEPURTATE[:3]); despart(p, 1599); dreapta(p, 2, 4, 5, 'Închide')
    gata(p, 'asteapta')

def asteapta_intrebare():
    """la închidere, dacă a rămas ceva: o singură întrebare, în stânga tăvii; restul se stinge"""
    p = Panza(FUND()); vale_la_scandura(p)
    p.text(650, 118, 'De luat', font('cinzel', 46, 700), AUR)
    p.text(652, 170, 'Ce rămâne aici nu se mai poate lua.', font('gi', 24), CREM); p.text(652, 208, 'Din rucsac poți trage pe scândură ce vrei să lași.', font('gi', 24), CREM)
    buton(p, 650, 248, 236, 48, 'Ia tot ce încape', 23, stins=True)
    tava(p, False); gasite(p, GASITE[2:3], None)
    despart(p, 471); rucsac(p, False, None, lucruri=[(c, 8 if c.endswith('Carne.png') else n) for c, n in UNSPREZECE] + [(MR + 'Bere.png', 2)], nep=NEPURTATE[:4]); despart(p, 1599); dreapta(p, 2, 4, 7, 'Închide')
    p.pune(Image.new('RGBA', (s(W), s(YB)), (0, 0, 0, 255)), 0, 0, op=.5); p.pune(Image.new('RGBA', (s(W - 472), s(H - YB)), (0, 0, 0, 255)), 472, YB, op=.5); p.pune(Image.new('RGBA', (s(472), s(YT - YB + 3)), (0, 0, 0, 255)), 0, YB, op=.5)
    ales_jos(p, MR + 'BlanaLup.png', 'Rămân aici', 'Blană de lup ×3.', 'Nu se mai pot lua.', 'Lasă aici', a_doua='Înapoi')
    gata(p, 'asteapta_intrebare')

# foaia din spatele steagului
POVESTE = [(HARTA7, 'Harta Sectorului 7', 'De la Kaia: a însemnat pe ea ce a văzut.', (500, 372)), (SCRISOARE, 'Scrisoarea boierului', 'Pecetluită cu ceară verde. Pentru sfatul regelui, la Altaris.', (330, 260)), (TROFEU, 'Steagul garnizoanei', 'Luat de la podul de piatră.', (430, 260))]
def poveste(goala=False):
    p = Panza(FUND())
    p.text(W / 2, 62, 'Obiecte de poveste', font('cinzel', 46, 700), AUR, 'mm')
    if goala:
        lumina(p, W / 2, 430, 760, 330, (255, 172, 84), .34)
        p.text(W / 2, 380, 'Încă nimic.', font('gi', 30), CREM, 'mm')
        for i, t in enumerate(['Cheile, scrisorile și celelalte lucruri importante', 'apar aici și nu se pot pierde.']): p.text(W / 2, 428 + i * 36, t, font('gi', 26), CREM2, 'mm')
    else:
        p.text(W / 2, 112, 'Nu țin loc în rucsac și nu se pot pierde.', font('gi', 24), CREM, 'mm')
    steag(p, 'Înapoi', 'la grup'); tava(p, goala)
    if not goala:
        for i, (c, n, t, cutie) in enumerate(POVESTE):
            x = 390 + i * 570; lumina(p, x, 520, 330, 260, (255, 172, 84), .40 if i == 0 else .22)
            marfa(p, x, YB + 10, c, cutie, i == 0)
            p.text(x, 210, n, font('cinzel', 30, 700), AUR if i == 0 else CREM, 'mm')
            r, y = '', 252
            for cv in t.split(' ') + [None]:
                if cv is None or p.lat((r + ' ' + cv).strip(), font('gi', 23)) > 430: p.text(x, y, r, font('gi', 23), CREM, 'mm'); y += 30; r = cv
                else: r = (r + ' ' + cv).strip()
        ales_jos(p, HARTA7, 'Harta Sectorului 7', 'De la Kaia: a însemnat pe ea ce a văzut.', 'Nu ține loc în rucsac.', 'Deschide harta')
    else: nimic_ales(p, 'Aici se adună ce ține de poveste.', 'Înapoi la grup: steagul din colț.')
    despart(p, 471); rucsac(p, False, None); despart(p, 1599); dreapta(p, 2, 4, 4, 'Închide')
    gata(p, 'poveste_goala' if goala else 'poveste')

def nimic_ales(p, unu, doi):
    """stânga tăvii când nu e ales nimic: rucsacul, stins, și ce se poate face; niciun buton"""
    titlu(p, XS, 'Nimic ales')
    lumina(p, XS + 78, 900, 120, 130, (255, 190, 100), .16)
    i = la('Art/Interfata/Iconite/Rucsac.png', cutie=(140, 150)); p.umbra(i, XS + 78, 900, .5, .5, raza=8, dy=6, op=.6); p.pune(ton(i, .62, .8), XS + 78, 900, .5, .5)
    x = XS + 178; y = p.randuri(x, 822, unu, font('gi', 21), 232, 27, CREM2); p.randuri(x, y + 12, doi, font('gb', 21), 236, 27, CREM)

def gol():
    p = Panza(FUND()); scena(p, ['Vale', 'Fratele Elian', 'Finn'], 'Vale'); steag(p); tava(p)
    nimic_ales(p, 'Rucsacul e gol.', 'Apasă pe un lucru sau trage-l pe omul care să-l poarte.')
    despart(p, 471); rucsac(p, False, None, lucruri=[], nep=NEPURTATE[:3]); despart(p, 1599); dreapta(p, 0, 3, 0, 'Închide')
    gata(p, 'gol')

def nepotrivit():
    p = Panza(FUND()); cx = scena(p, PATRU, 'Vale', None, None, 'Fratele Elian', rau=True); steag(p); tava(p)
    ales_jos(p, IT + 'Sabie.png', 'Sabie', 'O sabie dreaptă, de oțel.', 'Fratele Elian nu o poate purta: arma lui rămâne a lui.', 'Pune-o', stins=True, rau=True)
    despart(p, 471); rucsac(p, False, 4, luat=True); despart(p, 1599); dreapta(p, 2, 4, 4, 'Închide')
    x = cx['Fratele Elian'] + 26
    i = la(IT + 'Sabie.png', h=112); p.umbra(i, x, 250, .5, .5, raza=9, dy=8, op=.75); p.pune(ton(i, .75, .6), x, 250, .5, .5)
    p.pune(semn_nu(), x + 44, 206, .5, .5); p.pune(la('Surse/Interfata/cursor.png', w=58), x + 14, 270)
    gata(p, 'nepotrivit')

def semn_nu(d=40):
    """semnul „nu se poate”: rotund, din piele închisă, cu o linie roșie"""
    n = s(d) * 4; im = Image.new('RGBA', (n, n)); q = ImageDraw.Draw(im); g = n // 11
    q.ellipse([2, 2, n - 3, n - 3], fill=(28, 14, 8, 255)); q.ellipse([g // 2, g // 2, n - g // 2, n - g // 2], outline=(206, 74, 46), width=g)
    a = n * .27; q.line([(a, a), (n - a, n - a)], fill=(206, 74, 46), width=g)
    return im.resize((s(d), s(d)), Image.LANCZOS)

MULTA = [(IT + 'Paine.png', 'Pâine', 2), (MR + 'Carne.png', 'Carne friptă', 3), (MR + 'Tocana.png', 'Tocană', 3), (MR + 'Apa.png', 'Apă', 1), (MR + 'Lapte.png', 'Lapte', 1), (MR + 'Bere.png', 'Bere', 2), (EC + 'Lemne.png', 'Lemne', 2)]
RX, RY, RH = 700, 398, 22      # raftul de sus: stânga, sus, grosimea; se termină în marginea ecranului
def raftul(p):
    pl = img('Lupta/ui_lupta_bara_sus.png').crop((500, 24, 500 + 1220, 58)).resize((s(W - RX), s(RH)), Image.LANCZOS)
    p.umbra(pl, RX, RY, raza=10, dy=10, op=.8); p.pune(ton(pl, .95, .85), RX, RY)
    p.d.rectangle([s(RX), s(RY), s(W), s(RY) + 1], fill=(190, 140, 78)); p.d.rectangle([s(RX), s(RY + RH) - 3, s(W), s(RY + RH)], fill=(24, 13, 6)); p.d.rectangle([s(RX), s(RY), s(RX) + 3, s(RY + RH)], fill=(110, 74, 40))

def magazin_mult():
    """de la cinci lucruri în sus: două rânduri, patru pe rând; peste opt, rândurile se derulează"""
    p = Panza(FUND()); lumina(p, 372, 330, 520, 460, (255, 168, 78), .46)
    m = la('Art/Dialog/Portrete/negustor_normal.png', h=664); p.umbra(m, 356, YB + 8, .5, 1, raza=16, dy=0, op=.38, cul=(255, 206, 120), gros=2); p.pune(m, 356, YB + 8, .5, 1)
    p.text(700, 58, 'Negustorul', font('cinzel', 46, 700), AUR); p.text(702, 106, 'Prețul e pentru o bucată. Ca să vinzi, alegi un lucru din rucsac.', font('gi', 24), CREM)
    raftul(p); tava(p, False)
    for i, (c, n, pr) in enumerate(MULTA):
        x = 850 + i % 4 * 300; sus = i < 4; y = 166 if sus else 464
        marfa(p, x, RY + 8 if sus else YB + 10, c, (210, 172 if sus else 190), i == 0)
        p.text(x, y, n, font('cinzel', 27, 700), AUR if i == 0 else CREM, 'mm')
        t = f'{pr} monede' if pr > 1 else '1 monedă'; f = font('gb', 22); tot = 38 + p.lat(t, f); monede(p, x - tot / 2, y + 34, t, 22, 28)
    ales_jos(p, IT + 'Paine.png', 'Pâine', 'O pâine rotundă, cu coaja tare.', 'Ai 6; mai încap 4 pe același loc.', 'Cumpără · 6 monede', 3)
    despart(p, 471); rucsac(p, False, None); despart(p, 1599); dreapta(p, 2, 4, 4, 'Înapoi')
    gata(p, 'magazin_mult')

PATRU = ['Vale', 'Fratele Elian', 'Finn', 'Roderick']
ECRANE = {'ecran': lambda: inventar('ecran', PATRU), 'magazin': magazin, 'sase': lambda: inventar('sase', PATRU + ['Bram', 'Kaia'], sase=True),
          'pas_in_fata': lambda: inventar('pas_in_fata', PATRU, 'Finn'), 'tras': lambda: inventar('tras', PATRU, tras='Roderick'),
          'cufar': cufar, 'asteapta': asteapta, 'asteapta_intrebare': asteapta_intrebare, 'poveste': poveste, 'poveste_goala': lambda: poveste(True),
          'magazin_mult': magazin_mult, 'gol': gol, 'nepotrivit': nepotrivit}
if __name__ == '__main__':
    for n in sys.argv[1:] or ECRANE: ECRANE[n]()
