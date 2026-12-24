# -*- coding: utf-8 -*-
"""Ideea B, „Cine ce face”: desenează ecran.png, sase.png, grea.png și tras.png.
Rulare: python -I -X utf8 deseneaza.py [ecran sase grea tras]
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
CAP = {'padure': {'Finn': (678, 322), 'Vale': (456, 360), 'Fratele Elian': (1342, 334), 'Roderick': (1706, 358), 'Bram': (1196, 408), 'Kaia și Ember': (790, 402)},
       'camp': {'Finn': (630, 326), 'Vale': (400, 366), 'Fratele Elian': (1312, 342), 'Roderick': (1670, 366), 'Bram': (1146, 410), 'Kaia și Ember': (728, 408)}}

# --- măsurile tăvii
YB, YT = 724, 752                       # scândura de sus; de unde începe pielea
YR = 783                                # rândul întrebării și al butoanelor mici (mijlocul)
YS, HS = 808, 254                       # scândurile treburilor: sus, înălțime
XO, WO = 34, 264                        # „Odihnă”
XS, WS, GS = 320, 188, 10               # prima scândură, lățimea, golul
XD, WD = 1540, 344                      # coloana din dreapta
POZA, MED = 96, 72                      # desenul treburii; medalia unui om
TREBURI = ['Lemne', 'Straja', 'Cina', 'Leacuri', 'Povești', 'Mâine']      # mereu aceleași, mereu în ordinea asta
IC = 'Art/Interfata/Tabara/'
FATA = {'Vale': 'Vale', 'Fratele Elian': 'Elian', 'Finn': 'Finn', 'Roderick': 'Roderick', 'Bram': 'Bram', 'Kaia și Ember': 'Kaia'}
def scurt(n): return FATA[n]

def lemn(i, w, h):
    """o scândură lată: bucăți din masa Actului 1, întunecate, ca literele să se citească"""
    m = D.img('Resources/Actul1/ui_meniu_masa.png').convert('RGB')
    x, y = [(500, 310), (1120, 480), (630, 420), (1190, 330), (560, 540), (1140, 540)][i % 6]
    a = np.asarray(m.crop((x, y, x + 230, y + 230 * h // w)).resize((s(w), s(h)), Image.LANCZOS)).astype(np.float32)
    g = a.mean(-1, keepdims=True); g = g / g.mean(); g = np.clip(g, .35, 1.9) ** .62
    a = g * np.array([92, 58, 34])
    yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]]; r = np.hypot(xx / a.shape[1] - .5, (yy / a.shape[0] - .36) * .9)
    return a * (1.18 - .85 * r)[..., None]

def scandura(i, stare):
    """stare: 'ales' (aici e cel ales), 'da' (aici poate merge), 'nu' (aici n-are ce face)"""
    a = lemn(i, WS, HS) * {'ales': 1.3, 'da': 1.12, 'nu': .5}[stare]
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).convert('RGBA')
    m = Image.new('L', im.size); ImageDraw.Draw(m).rounded_rectangle([0, 0, im.width - 1, im.height - 1], s(9), fill=255); im.putalpha(m)
    d = ImageDraw.Draw(im); c = {'ales': (255, 214, 130), 'da': (214, 162, 88), 'nu': (74, 51, 30)}[stare]
    d.rounded_rectangle([0, 0, im.width - 1, im.height - 1], s(9), outline=c, width=s(3 if stare == 'ales' else 1.5))
    return im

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

def poza(p, x, y, d, icon, tare=True, ales=False):
    i = la(IC + icon + '.png', w=d); i = ton(i, *{True: (1, 1), 'mai stins': (.8, .85), False: (.5, .55)}[tare])
    if ales: p.umbra(i, x, y, .5, 0, raza=6, dy=0, op=.9, cul=(255, 196, 92), gros=1)
    p.umbra(i, x, y, .5, 0, raza=4, dy=3, op=.7); p.pune(i, x, y, .5, 0)

def titlu(p, cx, y, t, cul): p.text(cx, y, t, font('cinzel', 25, 700), cul, 'mm')

def scrie(p, cx, y, randuri):
    """rândurile de sub desen: (text, litere, mărime, culoare); („nume”, viață) pentru cine e aici"""
    for r in randuri:
        if r[0] == 'om':
            _, n, v = r; fn, fv = font('gb', 22), font('g', 20); w = p.lat(n, fn) + 8 + p.lat(v, fv); x = cx - w / 2
            x += p.text(x, y, n, fn, CREM) + 8; p.text(x, y, v, fv, CREM2)
        else: p.text(cx, y, r[0], font(r[1], r[2]), r[3], 'mm')
        y += 26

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
    x, y = CAP[c['teren']][ales]; p.text(x, y, ales, font('cinzel', 28, 700), AUR, 'mm')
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
    D.buton(p, xr - 176, YR - 18, 176, 36, 'Împarte singur', 21); D.buton(p, xr - 176 - 12 - 128, YR - 18, 128, 36, 'Ca aseară', 21)
    # „Odihnă”: un loc moale în piele, nu o scândură; aici stau toți cei fără treabă
    od = c['odihna']; aici = ales in od['cine'] and not c.get('tras')
    l = D.loc(200, True, aici).resize((s(WO), s(HS)), Image.LANCZOS)
    a = np.asarray(l).astype(np.float32); a[..., :3] *= .62 if not aici else .8
    l = Image.new('RGBA', (s(WO), s(HS))); mm = Image.new('L', l.size); ImageDraw.Draw(mm).rounded_rectangle([0, 0, l.width - 1, l.height - 1], s(9), fill=255)
    l = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA'); l.putalpha(mm); ImageDraw.Draw(l).rounded_rectangle([0, 0, l.width - 1, l.height - 1], s(9), outline=(255, 214, 130) if aici else (150, 110, 60), width=s(3 if aici else 1.5))
    if aici: p.umbra(l, XO, YS, raza=9, dy=0, op=.8, cul=(255, 190, 84), gros=1)
    p.pune(l, XO, YS); cx = XO + WO / 2
    n = len(od['cine']); titlu(p, cx, YS + 23, 'Odihnă', AUR)
    if n < 2:
        poza(p, cx - (22 if n else 0), YS + 42, POZA, 'Odihna', True)
        for q in od['cine']: medalie(p, cx + 40, YS + 108, MED, q, c['viata'][q][0] / c['viata'][q][1], q == ales and aici)
        scrie(p, cx, YS + 162, od['randuri'])
    else:
        col = 2 if n in (2, 4) else 3; d = 76 if col == 2 else 70; r1 = n > col
        for rr in range(0, n, col):
            cei = od['cine'][rr:rr + col]; lat = [max(d, p.lat(scurt(q), font('g', 22))) for q in cei]
            gol = min(44, (WO - 16 - sum(lat)) / len(cei)); mx = cx - (sum(lat) + gol * (len(cei) - 1)) / 2
            for q, lq in zip(cei, lat):
                my = YS + (82 if r1 else 92) + rr // col * 100; m = mx + lq / 2; mx += lq + gol
                medalie(p, m, my, d, q, c['viata'][q][0] / c['viata'][q][1], q == ales and aici, q in c.get('flamanzi', []))
                p.text(m, my + d / 2 + 15, scurt(q), font('g', 22), AUR if q == ales else CREM, 'mm')
        if not r1: scrie(p, cx, YS + 178, od['randuri'])
    # scândurile
    for i, t in enumerate(TREBURI):
        b = c['treburi'][t]; x = XS + i * (WS + GS); cx = x + WS / 2; st = b['stare']; l = scandura(i, st)
        if st == 'ales' or b.get('peste'): p.umbra(l, x, YS, raza=9, dy=0, op=.8, cul=(255, 190, 84), gros=1)
        p.umbra(l, x, YS, raza=5, dy=3, op=.7); p.pune(l, x, YS)
        titlu(p, cx, YS + 23, t, STINS if st == 'nu' and not b.get('cine') else AUR)
        cine = b.get('cine', [])
        if b.get('doua'):          # Elian și Bram au amândouă treburile lor pe aceeași scândură: două desene, se apasă unul
            for j, (ic, al) in enumerate(b['doua']): poza(p, x + 49 + j * 90, YS + 44, 84, ic, al or 'mai stins', al)
            j = [al for _, al in b['doua']].index(True)
            for q in cine: medalie(p, x + 49 + j * 90 + 18, YS + 120, 56, q, c['viata'][q][0] / c['viata'][q][1], q == ales)
        else:
            poza(p, cx - (22 if cine else 0) - (8 if len(cine) > 1 else 0), YS + 42, POZA, b['icon'], True if st != 'nu' else 'mai stins' if cine else False)
            for j, q in enumerate(cine):
                medalie(p, cx + 40 + (j - (len(cine) - 1) / 2) * 42 - (0 if len(cine) < 2 else 4), YS + 108, MED if len(cine) < 2 else 64, q, c['viata'][q][0] / c['viata'][q][1], q == ales, op=.38 if c.get('tras') and q == ales else 1)
        scrie(p, cx, YS + 162, b['randuri'])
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
def ab(t): return (t, 'gi', 21, AUR)          # treaba pe care ar face-o cel ales, dacă merge aici
def tr(t): return (t, 'gi', 20, CREM2)        # treaba celui care e deja aici
def bun(t): return (t, 'gb', 20, VERDE)
def grija(t): return (t, 'g', 20, GRIJA)
def rau(t): return (t, 'gb', 20, ROSU)
def nu(t): return (t, 'gi', 20, STINS)
V4 = {'Vale': (18, 32), 'Fratele Elian': (22, 26), 'Finn': (18, 24), 'Roderick': (30, 36)}
G4 = list(V4)
I = 'Iconite/'
ecran_ = dict(teren='camp', grup=G4, ales='Finn', viata=V4, locul='popas în loc deschis: puține lemne, puține fiare', ajutor='Apasă o scândură sau trage-i fața pe ea.',
    odihna=dict(cine=['Vale'], randuri=[('om', 'Vale', '18/32'), bun('+3 viață')]),
    treburi={
        'Lemne': dict(stare='da', icon='Lemne', randuri=[bun('+1 braț de lemne'), grija('mâine n-avem foc')]),
        'Straja': dict(stare='da', icon='StrajaVeteranului', cine=['Roderick'], randuri=[('om', 'Roderick', '30/36'), tr('Straja veteranului'), bun('atac: doar 2%')]),
        'Cina': dict(stare='ales', icon='LaCeaun', cine=['Finn'], randuri=[('om', 'Finn', '18/24'), tr('La ceaun'), bun('mai puține rații')]),
        'Leacuri': dict(stare='nu', icon='Oblojirea', cine=['Fratele Elian'], randuri=[('om', 'Elian', '22/26'), tr('Oblojirea'), bun('+8 viață la toți')]),
        'Povești': dict(stare='nu', icon='VorbaBuna', randuri=[nu('Vale sau Roderick')]),
        'Mâine': dict(stare='da', icon='Iscoada', randuri=[ab('Iscoada'), bun('monede, ierburi'), bun('sau vești')])},
    noaptea=[(I + 'Foc.png', 'Focul arde: lemne', ('1', '0'), GRIJA), (I + 'Ratii.png', 'Cina: rații', ('19', '15'), CREM), (I + 'Aparare.png', 'Un atac', '2%', VERDE),
             ('Mici/Inima.png', 'Viața, din 118', ('88', '118'), VERDE), (I + 'Obosit.png', 'Obosit mâine', 'Roderick', GRIJA)])
import copy
tras_ = copy.deepcopy(ecran_); tras_['tras'] = (572, 896); tras_['ajutor'] = 'Lasă-l pe o scândură luminată.'
tras_['treburi']['Cina'].update(stare='da', randuri=[('om', 'Finn', '18/24'), tr('La ceaun'), bun('mai puține rații')])
tras_['treburi']['Straja'].update(stare='ales', randuri=[('Roderick și Finn', 'gb', 20, CREM), bun('atac: 1%, nu 2%'), grija('mâine: obosiți')])
V6 = {'Vale': (18, 32), 'Fratele Elian': (22, 26), 'Finn': (18, 24), 'Kaia și Ember': (31, 40), 'Roderick': (30, 36), 'Bram': (29, 38)}
sase_ = dict(teren='padure', grup=list(V6), ales='Bram', viata=V6, locul='popas în pădure: lemne din belșug, multe fiare', ajutor='Are două treburi pe „Mâine”: apasă una.',
    odihna=dict(cine=['Vale'], randuri=[('om', 'Vale', '18/32'), bun('+3 viață')]),
    treburi={
        'Lemne': dict(stare='da', icon='Lemne', randuri=[bun('+2–4 brațe')]),
        'Straja': dict(stare='da', icon='StrajaVeteranului', cine=['Roderick'], randuri=[('om', 'Roderick', '30/36'), tr('Straja veteranului'), bun('atac: doar 4%')]),
        'Cina': dict(stare='nu', icon='Vanatoarea', cine=['Finn', 'Kaia și Ember'], randuri=[('Finn și Kaia', 'gb', 22, CREM), bun('+3–5 rații'), bun('cina: 4, nu 6')]),
        'Leacuri': dict(stare='nu', icon='Oblojirea', cine=['Fratele Elian'], randuri=[('om', 'Elian', '22/26'), tr('Oblojirea'), bun('+8 viață la toți')]),
        'Povești': dict(stare='nu', icon='VorbaBuna', randuri=[nu('Vale sau Roderick')]),
        'Mâine': dict(stare='ales', cine=['Bram'], doua=[('Nicovala', False), ('Ascutirea', True)], randuri=[('om', 'Bram', '29/38'), tr('Ascuțirea'), bun('+20% daune')])},
    noaptea=[(I + 'Foc.png', 'Focul arde: lemne', ('3', '2'), CREM), (I + 'Ratii.png', 'Cina: rații', ('14', '13–15'), CREM), (I + 'Aparare.png', 'Un atac', '4%', VERDE),
             ('Mici/Inima.png', 'Viața, din 196', ('148', '191'), VERDE), (I + 'Obosit.png', 'Obosit mâine', 'Roderick', GRIJA)])
grea_ = dict(teren='padure', ploua=True, stins=True, grup=G4, ales='Vale', viata=V4, locul='popas în pădure, pe ploaie: multe fiare', ajutor='Apasă o scândură sau trage-i fața pe ea.', flamanzi=['Finn', 'Roderick'],
    odihna=dict(cine=['Vale', 'Finn', 'Roderick'], randuri=[('fără foc: doar +1 viață', 'g', 20, GRIJA), rau('2 flămânzi: −3 viață')]),
    treburi={
        'Lemne': dict(stare='da', icon='Lemne', randuri=[bun('+2–3 brațe: foc'), rau('acum: fără foc')]),
        'Straja': dict(stare='da', icon='UltimulDeStraja', randuri=[ab('Ultimul de strajă'), bun('atac: 6%'), rau('acum: 32%')]),
        'Cina': dict(stare='nu', icon='LaCeaun', randuri=[nu('Finn'), rau('2 rații pentru 4')]),
        'Leacuri': dict(stare='nu', icon='Oblojirea', cine=['Fratele Elian'], randuri=[('om', 'Elian', '22/26'), tr('Oblojirea'), bun('+6 viață la toți')]),
        'Povești': dict(stare='da', icon='VorbaBuna', randuri=[ab('Vorba bună'), bun('+1 încredere')]),
        'Mâine': dict(stare='nu', icon='Iscoada', randuri=[nu('Finn')])},
    noaptea=[(I + 'Foc.png', 'Focul', 'fără lemne, nu arde', ROSU), (I + 'Ratii.png', 'Cina: rații', ('2', '0'), ROSU), ('Stari/Flamand.png', 'Flămânzi', 'Finn, Roderick', ROSU), (I + 'Aparare.png', 'Un atac', '32%', ROSU),
             ('Mici/Inima.png', 'Viața, din 118', ('88', '105'), VERDE)])
ECRANE = dict(ecran=ecran_, sase=sase_, grea=grea_, tras=tras_)
if __name__ == '__main__':
    for n in sys.argv[1:] or ECRANE: ecran(ECRANE[n], n)
