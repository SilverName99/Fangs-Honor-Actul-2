# -*- coding: utf-8 -*-
"""Ideea A, „Pe rând, la foc”: panoul taberei de noapte. Desenează ecran.png, sase.png, grea.png.
Rulare: <python> -I -X utf8 deseneaza.py [ecran sase grea]
Măsurile sunt în pixeli de 1920x1080; interfața se desenează de două ori mai mare și se micșorează la sfârșit.
Tava, scândura, locurile, literele și butoanele sunt chiar cele din inventar_idei/D/deseneaza.py (alese de autor);
tabăra se desenează cu funcțiile din Surse/Tabara/v3/unelte/tabara_noua.py."""
import os, sys, importlib.util
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter

AICI = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/')
P = os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(AICI))))
sys.dont_write_bytecode = True
def modul(nume, cale):
    sp = importlib.util.spec_from_file_location(nume, cale); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m); return m
D = modul('inv_d', P + '/Surse/Interfata/inventar_idei/D/deseneaza.py')
T = modul('tabara_noua', P + '/Surse/Tabara/v3/unelte/tabara_noua.py')
s, S, W, H, font = D.s, D.S, D.W, D.H, D.font
CREM, CREM2, AUR, VERDE, ROSU, CERNEALA = D.CREM, D.CREM2, D.AUR, (186, 216, 134), (240, 138, 106), D.CERNEALA
TB, IC, FT = 'Art/Interfata/Tabara/', 'Art/Interfata/Iconite/', 'Art/Interfata/Fete/'

# ------------------------------------------------------------------ măsurile
D.YB, D.YT = 724, 758            # scândura tăvii; de aici în jos, pielea
STG_X, STG_L = 40, 330           # cine e ales
CART_X, CART_Y, CART_L, CART_H, CART_G, CART_GRUP = 418, 822, 184, 232, 12, 34   # cartonașele; GRUP = golul dintre treburile tuturor și ale lui
DR_X, DR_L = 1480, 400           # noaptea pe scurt
RAND1, RAND = 823, 36            # rândurile nopții: primul, pasul
ETIC_D = 84                      # desenul din etichetă
# locurile la foc: README-ul taberei v3 (mijlocul saltelei, marginea din față, lățimea)
LOCURI = {
 'padure': [('Finn', 676, 492, 322), ('Fratele Elian', 1308, 524, 354), ('foc',), ('Roderick', 1614, 584, 431), ('Vale', 560, 600, 451), ('Kaia și Ember', 715, 700, 400), ('Bram', 1330, 706, 558)],
 'camp': [('Finn', 628, 506, 340), ('Fratele Elian', 1276, 538, 369), ('foc',), ('Roderick', 1576, 598, 442), ('Vale', 506, 612, 459), ('Kaia și Ember', 690, 706, 400), ('Bram', 1280, 712, 552)]}
# unde e capul, față de loc, în lățimi de imagine; ultima cifră împinge eticheta la o parte, în pixeli
CAP = {'Finn': (0, -.459, -18), 'Fratele Elian': (.092, -.477, 0), 'Vale': (-.231, -.484, 0), 'Roderick': (.217, -.475, 0), 'Bram': (-.235, -.489, 0), 'Kaia și Ember': (.205, -.69, 22)}
FATA = {'Vale': 'Vale', 'Fratele Elian': 'Elian', 'Finn': 'Finn', 'Roderick': 'Roderick', 'Bram': 'Bram', 'Kaia și Ember': 'Kaia'}
SCURT = {'Fratele Elian': 'Elian', 'Kaia și Ember': 'Kaia'}

# ------------------------------------------------------------------ tabăra
def tabara(teren, cine, ales, ploua=False, stins=False):
    """ca în joc; ceilalți sunt puțin mai stinși, alesul e în plină lumină, cu inelul de aur sub saltea"""
    f = '_stinsa' if stins else '_ploaie' if ploua else ''
    b = T.lin(np.array(Image.open(f'{T.V3}/fundal/{teren}{f}.png').convert('RGB')) / 255.0)
    fx, fy = T.FOCUL[teren][0] * W, T.FOCUL[teren][1] * H; d, p, u = T.departe(), T.pata(), T.umbra()[..., 3]
    T.peste(b, T.uni((.02, .02, .05), d), d * (.30 if ploua else .22), fx - 1700, fy - 1150, 3400, 2300)
    arde = 0 if stins else .6 if ploua else 1
    T.peste(b, T.uni((1, .6, .26), p), p * arde * .145, fx - 350, fy - 160, 700, 360)
    T.peste(b, T.uni((1, .72, .35), p), p * arde * .10, fx - 130, fy - 85, 260, 170)
    lat, inalt, tarie = T.CERC
    T.peste(b, T.uni((.02, .02, .05), d), d * tarie * arde, fx - lat / 2, fy - inalt / 2, lat, inalt)
    inel = np.array(D.img('Lupta/ui_lupta_inel.png')).astype(np.float32) / 255
    for nume, *cifre in LOCURI[teren]:
        if nume == 'foc':
            if teren == 'camp' and not ploua and not stins:
                fl = np.array(Image.open(P + '/Assets/Art/Tabara/CampFlacara.png').convert('RGBA')).astype(np.float32) / 255
                T.peste(b, T.lin(fl[..., :3]), fl[..., 3], *T.FLACARA)
                tr = np.array(Image.open(T.V3 + '/fundal/camp_trepied.png').convert('RGBA')).astype(np.float32) / 255
                T.peste(b, T.lin(tr[..., :3]), tr[..., 3], 0, 0, W, H)
            continue
        if nume not in cine: continue
        x, y, w = cifre; al = nume == ales; st = 'sta_ploaie' if ploua else 'sta'
        if nume in T.OAMENI:
            T.peste(b, T.uni((0, 0, 0), u), u * T.UMBRA_TARE, x - w * T.UMBRA_LAT / 2, y + w * T.UMBRA_JOS - w * T.UMBRA_INALT * .62, w * T.UMBRA_LAT, w * T.UMBRA_INALT)
            a, c = T._om(nume, st), T.cadru(x, y, w); ton = np.array(T.RECE if stins else T.CALD)
        else:
            T.peste(b, T.uni((0, 0, 0), p), p * .6, x - w / 2, y - .06 * w - w * .11, w, w * .22)
            a = np.array(Image.open(f'{P}/Assets/Art/Tabara/Oameni/kaia_{st}.png').convert('RGBA')).astype(np.float32) / 255
            h = w * a.shape[0] / a.shape[1]; c = (x - w / 2, y - h, w, h); ton = np.array((.42, .47, .60) if stins else (.93, .85, .77))
        if al:
            T.peste(b, T.uni((1, .68, .30), p), p * (.20 if w < 480 else .12), x - w * .66, y - w * .58, w * 1.32, w * .78)      # lumina alesului
            ew, eh = w * 1.17, w * .25; yi = min(y - w * .045, 719 - eh / 2)      # inelul rămâne deasupra scândurii
            T.peste(b, T.lin(inel[..., :3]), inel[..., 3] * .95, x - ew / 2, yi - eh / 2, ew, eh)
            m = cv2.copyMakeBorder(a[..., 3], 60, 60, 60, 60, cv2.BORDER_CONSTANT); m = cv2.GaussianBlur(cv2.dilate(m, np.ones((5, 5))), (0, 0), 13)
            k = w / a.shape[1]; T.peste(b, T.uni((1, .76, .36), m), m * .50, c[0] - 60 * k, c[1] - 60 * k, c[2] + 120 * k, c[3] + 120 * k)
            ton = np.array((.80, .80, .84)) if stins else np.array((1.10, 1.07, 1.02))
        else: ton = ton * (1.0 if stins else .80)
        q = T.lin(a[..., :3]) * T.lin(np.minimum(ton, 1)) * (1.18 if al and not stins else 1)
        T.peste(b, np.clip(q, 0, 1), a[..., 3], *c)
    im = Image.fromarray(np.round(T.srgb(b) * 255).astype(np.uint8))
    return T.cu_ploaie(im) if ploua else im

# ------------------------------------------------------------------ bucățile
def rand(p, x, y, bucati, f, anc='l'):
    """un rând cu bucăți colorate; '>' = săgeata desenată"""
    lg = sum(34 if t == '>' else p.lat(t, f) for t, _ in bucati); x0 = x - (lg if anc == 'r' else lg / 2 if anc == 'm' else 0); x = x0
    for t, c in bucati:
        if t == '>': D.sageata(p, x + 7, y + 1, 20, c); x += 34
        else: p.text(x, y, t, f, c); x += p.lat(t, f)
    return lg

def rupe(p, t, f, lat):
    l = ['']
    for c in t.split(' '):
        n = (l[-1] + ' ' + c).strip()
        if l[-1] and p.lat(n, f) > lat: l.append(c)
        else: l[-1] = n
    return l

def romb(p, x, y, r=8):
    X, Y, R = x * S, y * S, r * S
    p.d.polygon([(X, Y - R), (X + R * .86, Y), (X, Y + R), (X - R * .86, Y)], fill=(236, 188, 92), outline=(255, 226, 150), width=3)

_pl = {}
def placa(w, h, ales, tare=1.0, raza=10):
    """cartonașul: aceeași adâncitură de piele ca locurile din rucsac, luminată de sus când e ales"""
    k = (w, h, ales, raza)
    if k in _pl: return _pl[k]
    n, m = s(h), s(w); yy, xx = np.mgrid[0:n, 0:m]; r = np.hypot((xx / m - .5) * 1.15, (yy / n - .30)); t = np.clip(1 - r / .78, 0, 1)[..., None]
    c = np.array([58, 34, 18]) * (1 - t) + np.array([196, 138, 78]) * t if ales else np.array([30, 18, 11]) * (1 - t) + np.array([84, 54, 32]) * t
    tx = np.asarray(D.piele().crop((300, 60, 300 + w, 60 + h)).resize((m, n), Image.BICUBIC)).astype(np.float32).mean(-1, keepdims=True); c = c * (.7 + .3 * tx / tx.mean())
    a = Image.new('L', (m, n)); ImageDraw.Draw(a).rounded_rectangle([0, 0, m - 1, n - 1], s(raza), fill=255)
    im = Image.fromarray(np.clip(c, 0, 255).astype(np.uint8)).convert('RGBA'); im.putalpha(a.point(lambda v: int(v * (1 if ales else .85))))
    ImageDraw.Draw(im).rounded_rectangle([0, 0, m - 1, n - 1], s(raza), outline=(255, 214, 130) if ales else (112, 82, 46), width=s(3 if ales else 1.2))
    _pl[k] = im; return im

def cartonas(p, x, nume, icon, aduce, ales, al_lui):
    y = CART_Y; pl = placa(CART_L, CART_H, ales)
    if ales: p.umbra(pl, x, y, raza=11, dy=0, op=.8, cul=(255, 190, 84), gros=2)
    p.pune(pl, x, y); c = x + CART_L / 2
    d = D.la(TB + icon + '.png', w=106); d = d if ales else D.ton(d, .84, .9)
    p.umbra(d, c, y + 12, .5, 0, raza=4, dy=3, op=.75); p.pune(d, c, y + 12, .5, 0)
    fn, fa = font('gb', 22), font('g', 20); l1 = rupe(p, nume, fn, CART_L - 10); l2 = [rupe(p, t, fa, CART_L - 10) for t, _ in aduce]
    yy = y + 139      # primul rând al numelui, același la toate
    for t in l1: p.text(c, yy, t, fn, (255, 244, 214) if ales else CREM, 'mm'); yy += 25
    yy += 3
    for rr, (_, cul) in zip(l2, aduce):
        for t in rr: p.text(c, yy, t, fa, cul, 'mm'); yy += 23
    if al_lui: romb(p, x + CART_L / 2, y, 9)

def eticheta(p, teren, nume, icon, vorba, cul, ales, flamand):
    """eticheta de piele de la capul fiecăruia: desenul treburii, numele, un cuvânt"""
    x0, y0, w0 = [q for q in LOCURI[teren] if q[0] == nume][0][1:]; dx, dy, imp = CAP[nume]
    f1, f2 = font('gb', 22), font('g', 20); ns = SCURT.get(nume, nume)
    l = round(max(ETIC_D + 24, p.lat(ns, f1) + 22, p.lat(vorba, f2) + 22)); h = 8 + ETIC_D + 56
    cx = x0 + dx * w0; x, y = cx + imp - l / 2, y0 + dy * w0 - 16 - h
    # pielea + vârful spre om (un al doilea desen, triunghiul)
    M = 14; im = Image.new('RGBA', (s(l), s(h + M))); a = Image.new('L', im.size); d = ImageDraw.Draw(a)
    d.rounded_rectangle([0, 0, s(l) - 1, s(h) - 1], s(9), fill=255); v = cx - x
    d.polygon([(s(v - 11), s(h) - 2), (s(v + 11), s(h) - 2), (s(v), s(h + M) - 2)], fill=255)
    t = np.asarray(D.piele().crop((420, 60, 420 + l, 60 + h + M)).resize(im.size, Image.BICUBIC)).astype(np.float32); g = t.mean(-1, keepdims=True)
    t = g / g.mean() * np.array([92, 58, 32] if ales else [50, 31, 20]) * np.linspace(1.15, .8, im.height)[:, None, None]
    im = Image.fromarray(np.clip(t, 0, 255).astype(np.uint8)).convert('RGBA'); im.putalpha(a.point(lambda q: int(q * .95)))
    er = cv2.erode(np.asarray(a), np.ones((3, 3)), iterations=s(2.5 if ales else 1.2) // 2 + 1, borderType=cv2.BORDER_CONSTANT, borderValue=0)
    rama = Image.fromarray(np.where(er > 0, 0, np.asarray(a)).astype(np.uint8)); im.paste((255, 214, 130, 255) if ales else (146, 106, 56, 255), (0, 0), rama)
    if ales: p.umbra(im, x, y, raza=10, dy=0, op=.7, cul=(255, 190, 84), gros=1)
    p.umbra(im, x, y, raza=6, dy=4, op=.7); p.pune(im, x, y)
    c = x + l / 2; de = D.la(TB + icon + '.png', w=ETIC_D); de = de if ales else D.ton(de, .88, .92)
    p.pune(de, c, y + 8, .5, 0)
    if flamand:
        b = D.la('Resources/' + FLAMAND, w=40) if FLAMAND else None
        if b: p.umbra(b, c + 40, y + 78, .5, .5, raza=3, dy=2, op=.9); p.pune(b, c + 40, y + 78, .5, .5)
    p.text(c, y + 8 + ETIC_D + 15, ns, f1, AUR if ales else CREM, 'mm'); p.text(c, y + 8 + ETIC_D + 39, vorba, f2, cul, 'mm')

FLAMAND = None
for r_, _, ff in os.walk(P + '/Assets'):
    if 'Flamand.png' in ff: FLAMAND = os.path.relpath(r_ + '/Flamand.png', P + '/Assets/Resources').replace('\\', '/'); break

def buton_mic(p, x, y, w, h, t):
    """liniștit: doar conturul și scrisul, fără strălucire"""
    b = Image.new('RGBA', (s(w), s(h))); ImageDraw.Draw(b).rounded_rectangle([0, 0, s(w) - 1, s(h) - 1], s(8), fill=(20, 11, 7, 120), outline=(120, 88, 50, 255), width=s(1.2))
    p.pune(b, x, y); p.text(x + w / 2, y + h / 2 - 1, t, font('g', 21), CREM2, 'mm')

def despart(p, x, y0=784, y1=1050):
    n = s(y1 - y0); a = np.zeros((n, 3, 4), np.uint8); a[..., :3] = (150, 108, 58); a[..., 3] = (np.sin(np.linspace(0, np.pi, n)) ** .6 * 190)[:, None]
    p.pune(Image.fromarray(a, 'RGBA'), x, y0)

# ------------------------------------------------------------------ tava
def stanga(p, nume, acum, maine, tot, flamand):
    x = STG_X; d = 118; cx, cy = x + d / 2, 780 + d / 2
    m = Image.new('L', (s(d),) * 2); ImageDraw.Draw(m).ellipse([0, 0, s(d) - 1, s(d) - 1], fill=255)
    fo = Image.new('RGBA', m.size, (92, 60, 34, 255)); fa = D.img(FT + FATA[nume] + '.png').resize(m.size, Image.LANCZOS); fo.alpha_composite(fa); fo.putalpha(m)
    p.umbra(fo, cx, cy, .5, .5, raza=9, dy=0, op=.7, cul=(255, 190, 84), gros=3); p.pune(fo, cx, cy, .5, .5)
    p.d.ellipse([s(cx - d / 2 - 2), s(cy - d / 2 - 2), s(cx + d / 2 + 2), s(cy + d / 2 + 2)], outline=(255, 214, 130), width=s(3))
    x2 = x + d + 20; L = STG_X + STG_L - x2; px = 36
    while p.lat(nume, font('cinzel', px, 700)) > L: px -= 1
    p.text(x2, 797, nume, font('cinzel', px, 700), AUR)
    D.bara(p, x2 + 2, 822, L - 4, 13, acum / tot)
    a, b = sorted((acum, maine)); q = (L - 4) / tot      # partea care se schimbă până dimineață
    p.d.rectangle([s(x2 + 2 + a * q), s(822), s(x2 + 2 + b * q), s(835)], fill=(150, 186, 96) if maine > acum else (110, 60, 40))
    p.text(x2, 861, f'{acum} din {tot} viață', font('gb', 22), CREM)
    rand(p, x2, 890, [('dimineață: ', CREM2), (str(maine), VERDE if maine > acum else ROSU if maine < acum else CREM)], font('gb', 22))
    if flamand: p.text(x, 932, 'Se culcă flămând: −3 viață.', font('gb', 21), ROSU)
    else: p.text(x, 932, 'Alege pe altcineva la foc.', font('gi', 21), CREM2)
    y = 966; p.d.rectangle([s(x), s(y), s(x + STG_L), s(y) + 1], fill=(104, 74, 40))
    p.text(x, y + 18, 'Pentru toți deodată', font('g', 20), CREM2)
    buton_mic(p, x, y + 37, 140, 46, 'Ca aseară'); buton_mic(p, x + 152, y + 37, STG_L - 152, 46, 'Împarte singur')

def treburile(p, nume, cartoane, ales):
    p.text(CART_X, 790, f'Ce face {SCURT.get(nume, nume)} în seara asta?', font('cinzel', 28, 700), AUR)
    x = CART_X; al = {'Kaia și Ember': 'ale Kaiei', 'Fratele Elian': 'ale lui Elian'}.get(nume, 'ale lui ' + nume)
    for i, (n, ic, ad) in enumerate(cartoane):
        if i == 3:
            x += CART_GRUP - CART_G; c = x + CART_L + CART_G / 2; f = font('gi', 22); t = 'doar ' + al
            p.text(c, 792, t, f, CREM2, 'mm'); l = p.lat(t, f) / 2 + 12
            xa, xb = x + 4, x + 2 * CART_L + CART_G - 4
            for a, b in ((xa, c - l), (c + l, xb)): p.d.rectangle([s(a), s(793), s(b), s(793) + 2], fill=(150, 108, 58))
        cartonas(p, x, n, ic, ad, i == ales, i > 2); x += CART_L + CART_G

def dreapta(p, randuri):
    p.text(DR_X, 790, 'Noaptea, pe scurt', font('cinzel', 28, 700), AUR); f, fb = font('g', 21), font('gb', 21)
    for i, (ic, t, cul, val) in enumerate(randuri):
        y = RAND1 + 4 + i * RAND; im = D.la(ic, cutie=(32, 32)); p.umbra(im, DR_X + 16, y, .5, .5, raza=2, dy=2, op=.7); p.pune(im, DR_X + 16, y, .5, .5)
        p.text(DR_X + 46, y, t, fb if cul == ROSU else f, cul)
        if val: rand(p, DR_X + DR_L, y, val, fb, 'r')
    x, y, h = DR_X, 1002, 52
    D.buton(p, x, y, DR_L, h, '', tare=True); f = font('gb', 28); c = D.la(IC + 'Cort.png', w=44); l = 44 + 14 + p.lat('Dormi', f)
    p.pune(c, x + (DR_L - l) / 2, y + h / 2, 0, .5); p.text(x + (DR_L - l) / 2 + 58, y + h / 2 - 2, 'Dormi', f, CERNEALA, umbra=False)

def ecran(fis, teren, data, oameni, ales, viata, cartoane, tr, randuri, ploua=False, stins=False, loc='Popas lângă pod'):
    """oameni: nume -> (desenul treburii, vorba, culoarea, flămând)"""
    b = tabara(teren, oameni, ales, ploua, stins)
    p = D.Panza(b.resize((W * S, H * S), Image.BICUBIC))
    D.lumina(p, W / 2, 60, 560, 130, (4, 6, 16), .55)
    p.text(W / 2, 48, loc, font('cinzel', 40, 700), AUR, 'mm'); p.text(W / 2, 92, data, font('gi', 24), CREM, 'mm')
    l = D.loc(84); p.umbra(l, W - 40 - 84, 28, raza=6, dy=3, op=.7); D.lucru(p, W - 40 - 84, 28, 84, IC + 'Rucsac.png', desen=.74)
    for n in sorted(oameni, key=lambda n: n == ales):
        ic, vb, cul, fl = oameni[n]; eticheta(p, teren, n, ic, vb, cul, n == ales, fl)
    D.tava(p, False)
    o = D.la('Art/Interfata/Panou/Ornament.png', w=170); al = np.asarray(o)[..., 3].astype(int); mij = np.where(al.max(1) > 40)[0]; col = np.where((al > 40).sum(0) > al.shape[0] * .5)[0]
    ox, oy = (col[0] + col[-1]) / 2 / S, (mij[0] + mij[-1]) / 2 / S       # mijlocul rombului însuși, nu al imaginii
    p.umbra(o, W / 2 - ox, D.YB + 17 - oy, raza=4, dy=2, op=.9); p.pune(o, W / 2 - ox, D.YB + 17 - oy)
    stanga(p, ales, *viata, oameni[ales][3]); despart(p, 394); treburile(p, ales, cartoane, tr); despart(p, 1456); dreapta(p, randuri)
    p.im.convert('RGB').resize((W, H), Image.LANCZOS).save(f'{AICI}/{fis}.png'); print(fis)

FOC, RATII, OBOSIT, INIMA, STRAJA = IC + 'Foc.png', IC + 'Ratii.png', IC + 'Obosit.png', 'Art/Interfata/Mici/Inima.png', TB + 'Straja.png'
def dela(a, b, cul=CREM, rest=''): return [(str(a), CREM2), ('>', cul), (str(b), cul)] + ([(rest, CREM2)] if rest else [])

def seara():
    ecran('ecran', 'camp', 'miercuri, 17 Brumărel',
      {'Vale': ('Odihna', '+3 viață', VERDE, 0), 'Fratele Elian': ('Oblojirea', '+8 fiecăruia', VERDE, 0), 'Finn': ('LaCeaun', 'cruță rații', VERDE, 0), 'Roderick': ('StrajaVeteranului', 'mâine obosit', ROSU, 0)},
      'Finn', (18, 24, 24),
      [('Adună lemne', 'Lemne', [('+1 braț de lemne', VERDE)]), ('Stă de strajă', 'Straja', [('scade atacul la 1%', VERDE), ('mâine obosit', ROSU)]), ('Se odihnește', 'Odihna', [('+3 viață', VERDE), ('+1 armură', VERDE)]),
       ('La ceaun', 'LaCeaun', [('cina cere mai puține rații', VERDE)]), ('Iscoada', 'Iscoada', [('monede, ierburi sau vești', VERDE)])], 3,
      [(FOC, 'Focul arde · lemne', CREM, dela(1, 0)), (RATII, 'Cina pentru toți · rații', CREM, dela(19, 15)), (STRAJA, 'Veghează Roderick', CREM, [('atac 2%', VERDE)]),
       (INIMA, 'Viața tuturor', CREM, dela(88, 118, VERDE, ' din 118')), (OBOSIT, 'Mâine, Roderick e obosit', CREM, None)])

def sase():
    ecran('sase', 'padure', 'miercuri, 17 Brumărel',
      {'Vale': ('Odihna', '+3 viață', VERDE, 0), 'Fratele Elian': ('Oblojirea', '+8 fiecăruia', VERDE, 0), 'Finn': ('Lemne', '+2–3 lemne', VERDE, 0), 'Kaia și Ember': ('Vanatoarea', '+3–5 rații', VERDE, 0),
       'Roderick': ('StrajaVeteranului', 'mâine obosit', ROSU, 0), 'Bram': ('Nicovala', 'armuri întregi', VERDE, 0)},
      'Bram', (29, 37, 38),
      [('Adună lemne', 'Lemne', [('+2–4 brațe de lemne', VERDE)]), ('Stă de strajă', 'Straja', [('scade atacul la 2%', VERDE), ('mâine obosit', ROSU)]), ('Se odihnește', 'Odihna', [('+3 viață', VERDE), ('+1 armură', VERDE)]),
       ('Nicovala de drum', 'Nicovala', [('repară armura tuturor', VERDE)]), ('Ascuțirea', 'Ascutirea', [('mâine: +20% daune pentru toți', VERDE)])], 3,
      [(FOC, 'Focul arde · lemne', CREM, dela(1, '2–3')), (RATII, 'Cina pentru toți · rații', CREM, dela(10, '7–9')), (STRAJA, 'Veghează Roderick', CREM, [('atac 4%', VERDE)]),
       (INIMA, 'Viața tuturor', CREM, dela(154, 194, VERDE, ' din 196')), (OBOSIT, 'Mâine, Roderick e obosit', CREM, None)], loc='Popas în pădure')

def grea():
    ecran('grea', 'camp', 'miercuri, 17 Brumărel · plouă',
      {'Vale': ('Odihna', '+1 viață', VERDE, 0), 'Fratele Elian': ('Oblojirea', '+6 fiecăruia', VERDE, 0), 'Finn': ('Odihna', 'flămând', ROSU, 1), 'Roderick': ('StrajaVeteranului', 'flămând', ROSU, 1)},
      'Finn', (18, 21, 24),
      [('Adună lemne', 'Lemne', [('+1 braț de lemne: focul arde', VERDE)]), ('Stă de strajă', 'Straja', [('scade atacul la 1%', VERDE), ('mâine obosit', ROSU)]), ('Se odihnește', 'Odihna', [('flămând, nu se reface', ROSU)]),
       ('La ceaun', 'LaCeaun', [('din 2 rații, tot doi mănâncă', ROSU)]), ('Iscoada', 'Iscoada', [('monede, ierburi sau vești', VERDE)])], 2,
      [(FOC, 'Fără lemne, focul nu arde', ROSU, None), (RATII, 'Flămânzi: Finn, Roderick', ROSU, dela(2, 0, ROSU)), (STRAJA, 'Veghează Roderick', CREM, [('atac 3%', CREM)]),
       (INIMA, 'Viața tuturor', CREM, dela(88, 105, VERDE, ' din 118')), (OBOSIT, 'Mâine, Roderick e obosit', CREM, None)], ploua=True, stins=True)

ECRANE = {'ecran': seara, 'sase': sase, 'grea': grea}
if __name__ == '__main__':
    for n in sys.argv[1:] or ECRANE: ECRANE[n]()
