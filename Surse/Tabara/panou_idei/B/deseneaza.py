# -*- coding: utf-8 -*-
"""Ideea B, „Cine ce face”: desenează ecran.png, sase.png, grea.png și tras.png.
Rulare: python -I -X utf8 deseneaza.py [ecran sase grea tras piese]   (piese = locurile goale, în piese/, la dublul mărimii)
Pielea, scândura, butoanele și literele sunt ale ideii D de la rucsac (inventar_idei/D/deseneaza.py); tabăra e cea nouă
(v3/unelte/tabara_noua.py). Toate măsurile sunt în pixeli de 1920x1080; se desenează de două ori mai mare și se micșorează."""
import os, sys, importlib.util
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter

AICI = os.path.dirname(os.path.abspath(__file__))
P = os.path.abspath(os.path.join(AICI, '..', '..', '..', '..'))
def modul(nume, cale):
    sp = importlib.util.spec_from_file_location(nume, cale); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m); return m
D = modul('ideea_d', P + '/Surse/Interfata/inventar_idei/D/deseneaza.py')
T = modul('tabara_noua', P + '/Surse/Tabara/v3/unelte/tabara_noua.py')
S, W, H, s, font, la, ton, lumina = D.S, D.W, D.H, D.s, D.font, D.la, D.ton, D.lumina
CREM, CREM2, AUR, VERDE, ROSU = D.CREM, D.CREM2, D.AUR, D.VERDE, D.ROSU
GRIJA = (238, 172, 96)        # o grijă mică, spusă încet
STINS = (150, 126, 94)        # scânduri la care cel ales n-are ce face

# --- locurile de la foc (rândurile sector_tabara_loc= ale pasului TAB)
LOC = {'padure': [('Finn', 676, 492, 322), ('Fratele Elian', 1308, 524, 354), ('Vale', 560, 600, 451), ('Roderick', 1614, 584, 431), ('foc',), ('Kaia și Ember', 716, 700, 400), ('Bram', 1330, 706, 558)],
       'camp': [('Finn', 628, 506, 340), ('Fratele Elian', 1276, 538, 369), ('Vale', 506, 612, 459), ('Roderick', 1576, 598, 442), ('foc',), ('Kaia și Ember', 654, 706, 400), ('Bram', 1280, 712, 552)]}
CAP = {'padure': {'Finn': (678, 322), 'Vale': (456, 360), 'Fratele Elian': (1342, 334), 'Roderick': (1706, 358), 'Bram': (1196, 408), 'Kaia și Ember': (832, 404)},
       'camp': {'Finn': (630, 326), 'Vale': (400, 366), 'Fratele Elian': (1312, 342), 'Roderick': (1670, 366), 'Bram': (1146, 410), 'Kaia și Ember': (770, 410)}}

# --- măsurile tăvii
YB, YT = 724, 752                       # scândura de sus; de unde începe pielea
YR = 783                                # rândul întrebării și al butoanelor mici (mijlocul)
YS, HS = 818, 244                       # scândurile treburilor: sus, înălțime (16 px sub butoanele mici)
XO, WO = 34, 220                        # „Odihnă”
XS, WS, GS = 272, 196, 10               # prima scândură, lățimea, golul
XD, WD = 1540, 344                      # coloana din dreapta
POZA, MED = 108, 74                      # desenul treburii; medalia unui om
POZA2, MED2 = 84, 58                    # la fel, când pe scândură sunt două desene
TREBURI = ['Lemne', 'Straja', 'Cina', 'Leacuri', 'Povești', 'Pregătiri']      # mereu aceleași, mereu în ordinea asta
IC = 'Art/Interfata/Tabara/'
FATA = {'Vale': 'Vale', 'Fratele Elian': 'Elian', 'Finn': 'Finn', 'Roderick': 'Roderick', 'Bram': 'Bram', 'Kaia și Ember': 'Kaia'}
def scurt(n): return FATA[n]

def lemn(w, h):
    """o scândură lată: o bucată din masa Actului 1, întunecată, cu vinele înmuiate, ca literele să se citească"""
    m = D.img('Resources/Actul1/ui_meniu_masa.png').convert('RGB'); x, y = 1120, 480
    a = np.asarray(m.crop((x, y, x + 230, y + 230 * h // w)).resize((s(w), s(h)), Image.LANCZOS)).astype(np.float32)
    g = a.mean(-1, keepdims=True); g = g / g.mean(); g = np.clip(g, .35, 1.9) ** .26
    a = g * np.array([86, 54, 32])
    yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]]; r = np.hypot(xx / a.shape[1] - .5, (yy / a.shape[0] - .36) * .9)
    return a * (1.18 - .85 * r)[..., None]

def scandura(stare, oglinda=False, w=WS):
    """stare: 'ales' (aici e cel ales), 'da' (aici poate merge), 'nu' (aici n-are ce face); o singură bucată de lemn, întoarsă din două în două"""
    a = lemn(w, HS) * {'ales': 1.3, 'da': 1.12, 'nu': .42}[stare]
    if oglinda: a = a[:, ::-1]
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).convert('RGBA')
    m = Image.new('L', im.size); ImageDraw.Draw(m).rounded_rectangle([0, 0, im.width - 1, im.height - 1], s(9), fill=255); im.putalpha(m)
    d = ImageDraw.Draw(im); c = {'ales': (255, 214, 130), 'da': (214, 162, 88), 'nu': (62, 42, 25)}[stare]
    d.rounded_rectangle([0, 0, im.width - 1, im.height - 1], s(9), outline=c, width=s(3 if stare == 'ales' else 1.5))
    return im

def odihna(stare):
    """locul de odihnă: piele moale, nu lemn"""
    a = np.asarray(D.loc(200, True, stare == 'ales').resize((s(WO), s(HS)), Image.LANCZOS)).astype(np.float32); a[..., :3] *= .8 if stare == 'ales' else .66
    l = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA'); mm = Image.new('L', l.size); ImageDraw.Draw(mm).rounded_rectangle([0, 0, l.width - 1, l.height - 1], s(9), fill=255)
    l.putalpha(mm); ImageDraw.Draw(l).rounded_rectangle([0, 0, l.width - 1, l.height - 1], s(9), outline=(255, 214, 130) if stare == 'ales' else (214, 162, 88), width=s(3 if stare == 'ales' else 1.5))
    return l

def medalie(p, cx, cy, d, nume, k, ales=False, flamand=False, op=1.0):
    """fața rotundă cu inel de aur; viața e arcul roșu din jurul ei"""
    n = s(d) * 2; im = Image.new('RGBA', (n, n)); q = ImageDraw.Draw(im)
    q.ellipse([0, 0, n - 1, n - 1], fill=(28, 15, 8, 255))
    q.ellipse([n * .015, n * .015, n * .985, n * .985], outline=(255, 220, 138) if ales else (198, 150, 82), width=int(n * .035))
    q.arc([n * .065, n * .065, n * .935, n * .935], -90, 270, fill=(78, 40, 32), width=int(n * .055))
    q.arc([n * .065, n * .065, n * .935, n * .935], -90, -90 + 360 * k, fill=(214, 34, 34), width=int(n * .055))
    r = int(n * .755); f = Image.new('RGBA', (r, r), (112, 82, 54, 255)); ff = Image.open(P + '/Assets/Art/Interfata/Fete/' + FATA[nume] + '.png').convert('RGBA').resize((r, r), Image.LANCZOS)
    f.alpha_composite(ff); m = Image.new('L', (r, r)); ImageDraw.Draw(m).ellipse([0, 0, r - 1, r - 1], fill=255); im.paste(f, ((n - r) // 2,) * 2, m)
    im = im.resize((s(d), s(d)), Image.LANCZOS)
    if ales: p.umbra(im, cx, cy, .5, .5, raza=8, dy=0, op=.95, cul=(255, 196, 92), gros=2)
    p.umbra(im, cx, cy, .5, .5, raza=4, dy=3, op=.85 * op); p.pune(im, cx, cy, .5, .5, op=op)
    if flamand:
        i = la('Art/Interfata/Stari/Flamand.png', w=d * .5); p.umbra(i, cx + d * .4, cy + d * .32, .5, .5, raza=3, dy=1, op=1); p.pune(i, cx + d * .4, cy + d * .32, .5, .5)

# cât de luminat e un desen: ce face sau ar face cel ales; cealaltă treabă a lui; treaba altuia; o scândură la care n-are ce face
TON = {'tare': (1, 1), 'alta': (.74, .85), 'altul': (.6, .7), 'nu': (.36, .45)}
def poza(p, x, y, d, icon, cum='tare', aur=False):
    i = ton(la(IC + icon + '.png', w=d), *TON[cum])
    if aur: p.umbra(i, x, y, .5, 0, raza=6, dy=0, op=.9, cul=(255, 196, 92), gros=1)
    p.umbra(i, x, y, .5, 0, raza=4, dy=3, op=.7); p.pune(i, x, y, .5, 0)

def titlu(p, cx, y, t, cul): p.text(cx, y, t, font('cinzel', 25, 700), cul, 'mm')

def scrie(p, cx, y, randuri, w):
    """sub desen, numai pe scândurile luminate: numele treburii și un rând cu ce aduce"""
    for r in randuri:
        f = font(r[1], r[2]); l = p.lat(r[0], f)
        if l > w - 14: print('  prea lat:', r[0], round(l), 'din', w - 14)
        p.text(cx, y, r[0], f, r[3], 'mm'); y += 28 if len(randuri) < 3 else 24

def buton_joc(p, x, icon, d=84):
    b = la('Resources/Actul1/ui_hud_buton.png', w=d); p.umbra(b, x, 28, raza=5, dy=3, op=.7); p.pune(b, x, 28)
    p.pune(la(icon, cutie=(d * .62, d * .62)), x + d / 2, 28 + b.height / S / 2, .5, .5)

def sageata(p, xr, y, a, b, f, cul):
    """a → b, aliniat la dreapta"""
    wb, wa = p.lat(b, f), p.lat(a, f); p.text(xr - wb, y, b, f, cul); D.sageata(p, xr - wb - 32, y + 1, 24, cul); p.text(xr - wb - 40 - wa, y, a, f, CREM2)

def ecran(c, iesire):
    im, masti = T.tabara({c['teren']: LOC[c['teren']]}, c['teren'], c['grup'], 'sta', c.get('ploua', False), c.get('stins', False))
    if c.get('ploua'): im = T.cu_ploaie(im)
    p = D.Panza(im.resize((W * S, H * S), Image.LANCZOS)); ales = c['ales']
    # cel ales, la foc: un contur moale de aur și numele deasupra
    m = Image.fromarray((np.clip(dict(masti)[ales], 0, 1) * 255).astype(np.uint8)).resize((W * S, H * S), Image.BICUBIC)
    a = np.asarray(m); k = lambda n: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (n, n))
    cont = np.clip(cv2.GaussianBlur(cv2.dilate(a, k(9)), (0, 0), 9).astype(np.float32) * 1.0 + cv2.GaussianBlur(cv2.dilate(a, k(5)), (0, 0), 1.5) * .55 - a.astype(np.float32) * 2, 0, 255) * .8
    z = np.zeros((H * S, W * S, 4), np.uint8); z[..., :3] = (255, 200, 104); z[..., 3] = cont; p.pune(Image.fromarray(z, 'RGBA'), 0, 0)
    # numele și viața fiecăruia, deasupra capului; cine rămâne flămând are castronul lângă nume
    for q in c['grup']:
        x, y = CAP[c['teren']][q]; f, g = font('cinzel', 28 if q == ales else 23, 700), font('g', 20); v = '%d/%d' % c['viata'][q]; zi = q if q == ales or q != 'Kaia și Ember' else 'Kaia'; fl = q in c.get('flamanzi', [])
        w = p.lat(zi, f) + 9 + p.lat(v, g) + (34 if fl else 0); x -= w / 2
        lumina(p, x + w / 2, y, w * .62, 30, (0, 0, 0), .42)
        x += p.text(x, y, zi, f, AUR if q == ales else CREM) + 9; x += p.text(x, y + 1, v, g, CREM if q == ales else CREM2)
        if fl: i = la('Art/Interfata/Stari/Flamand.png', w=28); p.umbra(i, x + 20, y, .5, .5, raza=3, dy=1, op=1); p.pune(i, x + 20, y, .5, .5)
    # sus: ziua și locul; în dreapta, butoanele obișnuite ale jocului
    lumina(p, W / 2, 40, 420, 90, (0, 0, 0), .55)
    p.text(W / 2, 38, 'Miercuri, 17 Brumărel', font('cinzel', 30, 700), AUR, 'mm'); p.text(W / 2, 74, c['locul'], font('gi', 22), CREM, 'mm')
    for i, ic in enumerate(['Resources/Actul1/ui_icon_inventar.png', 'Art/Interfata/Iconite/Grupul.png', 'Resources/Actul1/ui_icon_meniu.png']): buton_joc(p, 1612 + i * 96, ic)
    # tava
    D.YB, D.YT = YB, YT; D.tava(p, romb=False)
    o = la('Art/Interfata/Panou/Ornament.png', w=150); p.umbra(o, W / 2, (YB + YT) / 2, .5, .5, raza=4, dy=2, op=.9); p.pune(o, W / 2, (YB + YT) / 2, .5, .5)
    # întrebarea serii
    f = font('cinzel', 27, 700); x = XO + p.text(XO, YR, 'Ce face ', f, CREM)
    x += p.text(x, YR, ales, f, AUR); x += p.text(x, YR, ' în seara asta?', f, CREM)
    p.text(x + 26, YR + 1, c['ajutor'], font('gi', 21), CREM2)
    xr = XS + 6 * WS + 5 * GS
    D.buton(p, xr - 196, YR - 19, 196, 38, 'Împarte singur', 21); D.buton(p, xr - 196 - 12 - 146, YR - 19, 146, 38, 'Ca aseară', 21)
    # „Odihnă” și cele șase scânduri: titlul, desenul, fețele; scrisul, numai unde poate merge cel ales
    for i, t in enumerate(['Odihnă'] + TREBURI):
        b = c['treburi'][t]; st = b['stare']; x, w = (XO, WO) if i == 0 else (XS + (i - 1) * (WS + GS), WS); cx = x + w / 2
        l = odihna(st) if i == 0 else scandura(st, i % 2 == 0)
        if st == 'ales': p.umbra(l, x, YS, raza=9, dy=0, op=.8, cul=(255, 190, 84), gros=1)
        p.umbra(l, x, YS, raza=5, dy=3, op=.7); p.pune(l, x, YS)
        titlu(p, cx, YS + 26, t, STINS if st == 'nu' else AUR)
        def om(q, mx, my, d): medalie(p, mx, my, d, q, c['viata'][q][0] / c['viata'][q][1], q == ales and not c.get('tras'), q in c.get('flamanzi', []), op=.38 if c.get('tras') and q == ales else 1)
        poze = b['poze']
        if len(poze) == 0:            # „Odihnă” cu trei oameni sau mai mulți: numai fețele, câte trei pe rând
            cine = b['cine']; r = (len(cine) + 2) // 3
            for j, q in enumerate(cine):
                k = min(3, len(cine) - j // 3 * 3); om(q, cx + (j % 3 - (k - 1) / 2) * 65, YS + (104 if r == 1 else 76 + j // 3 * 64), 58)
        elif len(poze) == 1:
            ic, cum, cine = poze[0]; poza(p, cx - (20 if cine else 0), YS + 46, POZA, ic, cum)
            for j, q in enumerate(cine): om(q, cx + 40 - j * 78, YS + 122, MED if len(cine) == 1 else 62)
        else:
            for j, (ic, cum, cine) in enumerate(poze):
                mx = cx + (j - .5) * (POZA2 + 10); poza(p, mx, YS + 54, POZA2, ic, cum, cum == 'tare')
                for q in cine: om(q, mx, YS + 134, MED2)
        scrie(p, cx, YS + (184 if len(b.get('randuri', [])) < 3 else 178), b.get('randuri', []), w)
    # noaptea, pe scurt
    lin = la(D.img('Art/Interfata/Panou/Ornament.png'), w=10)
    for yy in range(s(YR - 12), s(YS + HS)):
        t = 1 - abs((yy - s(YR - 12)) / (s(YS + HS) - s(YR - 12)) - .5) * 2; q = min(1, t * 3)
        p.d.line([(s(XD - 21), yy), (s(XD - 21) + 2, yy)], fill=tuple(int(v * q + 34 * (1 - q)) for v in (150, 110, 60)))
    p.text(XD, YR, 'Noaptea, pe scurt', font('cinzel', 26, 700), AUR)
    y = 827
    for ic, nume, val, cul in c['noaptea']:
        i = la('Art/Interfata/' + ic, cutie=(30, 30)); p.umbra(i, XD + 15, y, .5, .5, raza=2, dy=2, op=.7); p.pune(i, XD + 15, y, .5, .5)
        p.text(XD + 42, y, nume, font('g', 22), CREM)
        if isinstance(val, tuple): sageata(p, XD + WD, y, val[0], val[1], font('gb', 23), cul)
        else: p.text(XD + WD, y, val, font('gb', 22), cul, 'rm')
        y += 35
    D.buton(p, XD, 1000, WD, 62, 'Dormi', 29, tare=True)
    if c.get('tras'):
        x, y = c['tras']; medalie(p, x, y, 96, ales, c['viata'][ales][0] / c['viata'][ales][1], True)
        p.pune(la('Resources/Cursor/CursorClic.png', w=46), x + 16, y + 18)
    p.im.convert('RGB').resize((W, H), Image.LANCZOS).save(AICI + '/' + iesire + '.png'); print(iesire)

# --- ce e pe fiecare ecran
def tr(t): return (t, 'gi', 22, CREM)         # treaba pe care o face sau ar face-o cel ales aici
def bun(t): return (t, 'gb', 20, VERDE)
def grija(t): return (t, 'gi', 20, GRIJA)
def rau(t): return (t, 'gi', 20, ROSU)
V4 = {'Vale': (18, 32), 'Fratele Elian': (22, 26), 'Finn': (18, 24), 'Roderick': (30, 36)}
G4 = list(V4)
I = 'Iconite/'
ELIAN = dict(stare='nu', poze=[('Oblojirea', 'nu', ['Fratele Elian'])])
ecran_ = dict(teren='camp', grup=G4, ales='Finn', viata=V4, locul='popas în loc deschis: puține lemne, puține fiare', ajutor='Apasă un loc luminat sau trage-i fața acolo.',
    treburi={
        'Odihnă': dict(stare='da', poze=[('Odihna', 'tare', ['Vale'])], randuri=[tr('Se odihnește'), bun('+3 viață')]),
        'Lemne': dict(stare='da', poze=[('Lemne', 'tare', [])], randuri=[bun('+1 braț'), grija('altfel, mâine'), grija('fără foc')]),
        'Straja': dict(stare='da', poze=[('StrajaVeteranului', 'altul', ['Roderick']), ('Straja', 'tare', [])], randuri=[tr('Stă de strajă'), bun('atac: 1%, nu 2%')]),
        'Cina': dict(stare='ales', poze=[('LaCeaun', 'tare', ['Finn'])], randuri=[tr('La ceaun'), bun('mai puține rații')]),
        'Leacuri': ELIAN,
        'Povești': dict(stare='nu', poze=[('VorbaBuna', 'nu', [])]),
        'Pregătiri': dict(stare='da', poze=[('Iscoada', 'tare', [])], randuri=[tr('Iscoada'), bun('monede sau vești')])},
    noaptea=[(I + 'Foc.png', 'Focul arde: lemne', ('1', '0'), GRIJA), (I + 'Ratii.png', 'Cina: rații', ('19', '15'), CREM), (I + 'Aparare.png', 'Un atac', '2%', VERDE),
             ('Mici/Inima.png', 'Viața, din 118', ('88', '118'), VERDE), (I + 'Obosit.png', 'Obosit mâine', 'Roderick', GRIJA)])
import copy
tras_ = copy.deepcopy(ecran_); tras_['tras'] = (650, 932); tras_['ajutor'] = 'Lasă-l pe un loc luminat.'
tras_['treburi']['Cina']['stare'] = 'da'; tras_['treburi']['Straja']['stare'] = 'ales'
tras_['noaptea'][2] = (I + 'Aparare.png', 'Un atac', ('2%', '1%'), VERDE); tras_['noaptea'][4] = (I + 'Obosit.png', 'Obosiți', 'Finn, Roderick', GRIJA)
V6 = {'Vale': (18, 32), 'Fratele Elian': (22, 26), 'Finn': (18, 24), 'Kaia și Ember': (31, 40), 'Roderick': (30, 36), 'Bram': (29, 38)}
sase_ = dict(teren='padure', grup=list(V6), ales='Bram', viata=V6, locul='popas în pădure: lemne din belșug, multe fiare', ajutor='Apasă un loc luminat sau trage-i fața acolo.',
    treburi={
        'Odihnă': dict(stare='da', poze=[('Odihna', 'tare', ['Vale'])], randuri=[tr('Se odihnește'), bun('+3 viață')]),
        'Lemne': dict(stare='da', poze=[('Lemne', 'tare', [])], randuri=[tr('Adună lemne'), bun('+2–4 brațe')]),
        'Straja': dict(stare='da', poze=[('StrajaVeteranului', 'altul', ['Roderick']), ('Straja', 'tare', [])], randuri=[tr('Stă de strajă'), bun('atac: 2%, nu 4%')]),
        'Cina': dict(stare='nu', poze=[('LaCeaun', 'nu', ['Finn']), ('Vanatoarea', 'nu', ['Kaia și Ember'])]),
        'Leacuri': ELIAN,
        'Povești': dict(stare='nu', poze=[('VorbaBuna', 'nu', [])]),
        'Pregătiri': dict(stare='ales', poze=[('Nicovala', 'alta', []), ('Ascutirea', 'tare', ['Bram'])], randuri=[tr('Ascuțirea'), bun('+20% daune')])},
    noaptea=[(I + 'Foc.png', 'Focul arde: lemne', ('3', '2'), CREM), (I + 'Ratii.png', 'Cina: rații', ('14', '13–15'), CREM), (I + 'Aparare.png', 'Un atac', '4%', VERDE),
             ('Mici/Inima.png', 'Viața, din 196', ('148', '191'), VERDE), (I + 'Obosit.png', 'Obosit mâine', 'Roderick', GRIJA)])
grea_ = dict(teren='padure', ploua=True, stins=True, grup=G4, ales='Vale', viata=V4, locul='popas în pădure, pe ploaie: multe fiare', ajutor='Apasă un loc luminat sau trage-i fața acolo.', flamanzi=['Finn', 'Roderick'],
    treburi={
        'Odihnă': dict(stare='ales', poze=[], cine=['Vale', 'Finn', 'Roderick'], randuri=[tr('Se odihnește'), grija('fără foc: +1 viață')]),
        'Lemne': dict(stare='da', poze=[('Lemne', 'tare', [])], randuri=[bun('+2–3 brațe'), rau('altfel, fără foc')]),
        'Straja': dict(stare='da', poze=[('Straja', 'alta', []), ('UltimulDeStraja', 'tare', [])], randuri=[tr('Ultimul de strajă'), bun('atac: 6%, nu 32%')]),
        'Cina': dict(stare='nu', poze=[('LaCeaun', 'nu', [])]),
        'Leacuri': ELIAN,
        'Povești': dict(stare='da', poze=[('VorbaBuna', 'tare', [])], randuri=[tr('Vorba bună'), bun('+1 încredere')]),
        'Pregătiri': dict(stare='nu', poze=[('Iscoada', 'nu', [])])},
    noaptea=[(I + 'Foc.png', 'Focul', 'fără lemne, nu arde', ROSU), (I + 'Ratii.png', 'Cina: rații', ('2', '0'), ROSU), ('Stari/Flamand.png', 'Flămânzi', 'Finn, Roderick', ROSU), (I + 'Aparare.png', 'Un atac', '32%', ROSU),
             ('Mici/Inima.png', 'Viața, din 118', ('88', '105'), VERDE)])
ECRANE = dict(ecran=ecran_, sase=sase_, grea=grea_, tras=tras_)
if __name__ == '__main__':
    for n in sys.argv[1:] or [*ECRANE, 'piese']:
        if n != 'piese': ecran(ECRANE[n], n); continue
        os.makedirs(AICI + '/piese', exist_ok=True)
        for st in ('ales', 'da', 'nu'): scandura(st).save(f'{AICI}/piese/scandura_{st}.png')
        for st in ('ales', 'da'): odihna(st).save(f'{AICI}/piese/odihna_{st}.png')
