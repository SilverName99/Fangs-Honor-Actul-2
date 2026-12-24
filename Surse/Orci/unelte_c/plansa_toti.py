# Planșa orcii_toti.jpg: toți orcii în picioare, cu faptele lor, și o luptă la pod, la mărimile din joc (machetă, nu captură).
#   python -I Surse/Orci/unelte_c/plansa_toti.py        (din orice folder; Pillow, numpy, opencv-python)
import importlib.util, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
sys.dont_write_bytecode = True
P = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')).replace('\\', '/') + '/'
sp = importlib.util.spec_from_file_location('macheta', P + 'Surse/Fundaluri/Pod/planse/macheta.py'); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
O = 'Surse/Orci/'
m.DES.update(Orc2=(O + 'Orc2/orc2_idle.png', 188), Orc3=(O + 'Orc3/orc3_idle.png', 188), Scutas=(O + 'Scutas/scutas_idle.png', 206), Vanator=(O + 'Vanator/vanator_idle.png', 195),
             Stegar=(O + 'Stegar/stegar_idle.png', 190),
             Tobosar=('Surse/Tobosar/tobosar_idle.png', 188), Roderick=('Surse/Roderick/roderick_idle.png', 226))

def luptatori(S, img, aliati, inamici, lumina, hw=19.5556, cx=2.9):
    """ca AsezareLupta: locurile după cel de mijloc ca lățime, iar cei mai lați aduși între gol și marginea ecranului"""
    toti = []
    for lista, al in ((aliati, True), (inamici, False)):
        J = {n: m.desen(n).shape[1] / m.K / 2 for n, _ in lista}; j = sorted(J[n] for n, _ in lista); j0 = j[len(j) // 2]
        f = 1.25 + j0; spate = max(f, hw - 1.2 - j0); s = -1 if al else 1
        for n, loc in lista:
            d = f + (spate - f) * (loc // 2) / 2; a, b = 1.25 + J[n], hw - 1.2 - J[n]; d = min(max(d, a), b) if b >= a else (a + b) / 2
            toti.append(((10 if loc % 2 == 0 else 0) + (2 - loc // 2), n, cx + s * d, -1.7 if loc % 2 == 0 else 1.1))
    for _, n, x, y in sorted(toti, key=lambda t: t[0]):
        d = m.desen(n); h, w = d.shape[:2]; x0, y0 = int(round(S.X(x) - w / 2)), int(round(S.Y(y) - h)); a0, b0, a1, b1 = max(0, y0), max(0, x0), min(m.H, y0 + h), min(S.W, x0 + w)
        t = d[a0 - y0:a1 - y0, b0 - x0:b1 - x0].copy(); t[..., :3] *= lumina[a0:a1, b0:b1] if lumina.ndim == 3 else lumina; img[a0:a1, b0:b1] = m.peste(img[a0:a1, b0:b1], t)
    return img
m.luptatori = luptatori

W = 1920; FOND, AUR, CREM, ROSU = (30, 25, 22), (206, 168, 98), (234, 222, 196), (190, 74, 56)
def lit(f, h, var=None):
    x = ImageFont.truetype(P + 'Assets/Fonts/' + f, h)
    if var: x.set_variation_by_axes([var])
    return x
T_NUME, T_FAPTA, T_TEXT, T_MIC, T_TITLU = (lit('Cinzel/Cinzel.ttf', 30, 700), lit('Alegreya/Alegreya.ttf', 24, 800), lit('Alegreya/Alegreya.ttf', 23, 450), lit('Alegreya/Alegreya.ttf', 23, 450), lit('Cinzel/Cinzel.ttf', 40, 700))

ORC = (('Toporul', 'pe cel care l-a rănit ultimul'), ('Răcnetul', 'o dată pe luptă, când a pierdut jumătate din viață; două runde lovește cu 50% mai tare'))
RANDURI = [
    [(('Orc', 'Orc2', 'Orc3'), 'Orcul', 'același orc, trei înfățișări: două noi', ORC)],
    [(('Zdrobitor',), 'Zdrobitorul', '', (('Ciocanul', 'pe unul'), ('Zdrobirea', 'ține ciocanul sus o rundă, apoi îl lovește pe primul de pe fiecare linie, de 1,5 ori mai tare'))),
     (('Aruncator',), 'Aruncătorul', '', (('Toporul aruncat', 'în cel ochit, oriunde'), ('Toporul zimțat', 'mai slab, dar rana sângerează; pentru cine n-are armură'))),
     (('Tobosar',), 'Toboșarul', '', (('Toba', 'alt orc lovește cu 35% mai tare'), ('Bățul de tobă', 'o lovitură slabă, când n-are pe cine îndemna')))],
    [(('Scutas',), 'Scutașul', 'nou', (('Izbitura cu scutul', 'daune mici, dar amețește pe cineva din față'), ('Pavăza', 'primește loviturile în locul unui orc rănit'))),
     (('Vanator',), 'Vânătorul', 'nou', (('Sulița', 'prin doi de pe aceeași linie'), ('La pândă', 'cine îl lovește de aproape primește o suliță înapoi'))),
     (('Stegar',), 'Stegarul', 'nou', (('Toporul stegarului', 'pe unul'), ('Steagul sus', 'o dată, după ce cade un orc: toți lovesc cu 25% mai tare, cât stă el în picioare')))]]
LAT = [[1920], [640, 640, 640], [580, 720, 620]]
SUS = [490, 506, 664]                                                     # cât loc au pe înalt: Stegarul are și steagul
U = 54                                                                    # pixeli pe unitate: aceeași scară pentru toți

def pe_randuri(d, bucati, lat):
    """cât mai puține rânduri, cât mai egale: niciun cuvânt singur pe rândul lui"""
    n = len(rupe(d, bucati, lat))
    while len(rupe(d, bucati, lat - 10)) == n and lat > 120: lat -= 10
    return rupe(d, bucati, lat)

def rupe(d, bucati, lat):
    """bucati: [(text, font, culoare)] -> rânduri de cuvinte, cât încape"""
    r, x = [[]], 0
    for t, f, c in bucati:
        for cuv in t.split(' '):
            l = d.textlength(cuv + ' ', font=f)
            if x + l > lat and r[-1]: r.append([]); x = 0
            r[-1].append((x, cuv, f, c)); x += l
    return [(x_, q) for q in r for x_ in [sum(d.textlength(w + ' ', font=f) for _, w, f, _ in q)]]

def figura(n):
    a = Image.open(P + m.DES[n][0]).convert('RGBA'); a = a.crop(a.getchannel('A').point(lambda v: 255 * (v > 20)).getbbox()); s = U / m.DES[n][1]
    return a.resize((round(a.width * s), round(a.height * s)), Image.LANCZOS)

def rand(celule, lat, H_FIG):
    H = H_FIG + 310; im = Image.new('RGB', (W, H), FOND); d = ImageDraw.Draw(im); x = 0; jos = 0
    g = np.zeros((H, W), np.float32); yy, xx = np.mgrid[0:H, 0:W]
    for L in lat: g += np.exp(-(((xx - x - L / 2) / (L * .42)) ** 2 + ((yy - H_FIG + 190) / 230) ** 2)); x += L
    im = Image.fromarray(np.clip(np.float32(FOND) + np.clip(g, 0, 1)[..., None] * np.float32([62, 50, 38]), 0, 255).astype(np.uint8)); d = ImageDraw.Draw(im); x = 0
    for (cine, nume, langa, fapte), L in zip(celule, lat):
        fg = [figura(n) for n in cine]; tot = sum(f.width for f in fg); gol = (L - tot) / (len(fg) + 1); X = x + gol
        for f in fg:
            um = Image.new('L', im.size, 0); ImageDraw.Draw(um).ellipse([X + f.width * .06, H_FIG - 16, X + f.width * .94, H_FIG + 12], fill=120)
            from PIL import ImageFilter; im.paste((12, 9, 8), (0, 0), um.filter(ImageFilter.GaussianBlur(9))); im.paste(f, (int(X), H_FIG - f.height), f); X += f.width + gol
        d = ImageDraw.Draw(im); cx = x + L / 2; y = H_FIG + 24
        l = d.textlength(nume, font=T_NUME); l2 = d.textlength('  ' + langa, font=T_MIC) if langa else 0
        d.text((cx - (l + l2) / 2, y), nume, font=T_NUME, fill=AUR)
        if langa: d.text((cx + (l - l2) / 2, y + 9), '  ' + langa, font=T_MIC, fill=ROSU if langa == 'nou' else (176, 160, 132))
        y += 50
        for fapta, text in fapte:
            for lw, q in pe_randuri(d, [(fapta + ':', T_FAPTA, CREM), (text, T_TEXT, (206, 194, 170))], min(L - 36, 860)):
                for xq, w, f, c in q: d.text((cx - lw / 2 + xq, y), w, font=f, fill=c)
                y += 29
            y += 7
        jos = max(jos, y); x += L
    return im.crop((0, 0, W, int(jos) + 14))

if __name__ == '__main__':
    A = m.scena_pod()
    lupta = m.poza(m.compune(A, 'Amiaza', 'Senin', aliati=[('Vale', 0), ('Roderick', 1), ('Finn', 2), ('Elian', 5)],
                             inamici=[('Stegar', 0), ('Zdrobitor', 1), ('Orc3', 2), ('Tobosar', 5)], dep=m.RAND_ALIAT)).crop((0, 0, W, m.PANOU))
    cap = Image.new('RGB', (W, 84), FOND); d = ImageDraw.Draw(cap); d.text((40, 18), 'Orcii', font=T_TITLU, fill=AUR); d.text((190, 32), 'Craniile Sângerii. Fiecare are câte două abilități. Încă nu sunt în joc.', font=T_MIC, fill=CREM)
    leg = Image.new('RGB', (W, 62), FOND); ImageDraw.Draw(leg).text((40, 18), 'Palisada de la pod, așa cum va fi mai târziu: Stegarul și Toboșarul vin abia după ce joci podul (machetă, la mărimea din joc)', font=T_MIC, fill=CREM)
    buc = [cap] + [rand(c, l, h) for c, l, h in zip(RANDURI, LAT, SUS)] + [leg, lupta]
    f = Image.new('RGB', (W, sum(b.height for b in buc)), FOND); y = 0
    for b in buc: f.paste(b, (0, y)); y += b.height
    f.save(P + O + 'planse/orcii_toti.jpg', quality=92); print('planse/orcii_toti.jpg', f.size)
