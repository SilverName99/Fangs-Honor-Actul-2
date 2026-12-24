# -*- coding: utf-8 -*-
"""Piesele ideii D, pentru cine construiește ecranul: folderul piese/ și piese/piese.json.
Nu desenează nimic de mână: pornește deseneaza.py, ia din el fiecare piesă și ține minte fiecare lucru pus pe fiecare foaie
(ce piesă, unde, cât de mare, ce culoare), în ordinea desenării. Dovada: refa.py redesenează foile doar din piese/.
Rulare: python piese.py"""
import os, sys, json, contextlib
AICI = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, AICI)
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter
import deseneaza as D
from deseneaza import S, W, H, s

OUT = AICI + '/piese/'; JOC = OUT + 'din_joc/'
os.makedirs(JOC, exist_ok=True)
PIESE, FOI, LOG, STARE = {}, {}, [], dict(mut=0, grupa='sus')
R = lambda v: round(float(v), 2)
ALB = (255, 255, 255)

# ---------------------------------------------------------------- piesele
def scrie(nume, im, ce, ecran=None, borduri=None, margine=None, pivot=(.5, .5), culoare=None, joc=None, **alt):
    """ecran = mărimea pe ecran (lăț., înălț.); borduri = 9-slice, în pixelii fișierului (stânga, sus, dreapta, jos);
    margine = cât iese în afara formei: în pixeli de ecran sau, cu margine_din_latime, ca parte din lățimea lucrului"""
    f = ('din_joc/' if joc else '') + nume + '.png'; assert nume.lower() not in {n.lower() for n in PIESE}, nume
    im.save(OUT + f, optimize=True)
    d = dict(fisier=f, ce=ce, marime_fisier=list(im.size))
    if ecran: d['pe_ecran'] = [R(ecran[0]), R(ecran[1])]
    if borduri: d['borduri'] = list(borduri); d['pixeli_pe_unitate'] = 2
    if margine is not None: d['margine'] = margine
    d['pivot'] = list(pivot)
    if culoare: d['culoare'] = culoare
    if joc: d['in_joc'] = joc
    d.update(alt); PIESE[nume] = d

def alba(a): return Image.merge('RGBA', [Image.new('L', a.size, 255)] * 3 + [a])
def panza(): return D.Panza(Image.new('RGBA', (W * S, H * S)))
def taie(p, x, y, w, h, k=1):
    """bucata de ecran (x, y, w, h), la k ori mărimea de pe ecran"""
    c = p.im.crop((s(x), s(y), s(x + w), s(y + h)))
    return c if k == S else c.resize((round(w * k), round(h * k)), Image.LANCZOS)

def silueta(nume, im, raza, gros, ce, k=1.0):
    """silueta albă, încețoșată, a unei poze (im = la mărimea ei de pe ecran, de două ori); fișierul e la mărimea de pe ecran"""
    m = s(raza * 3 + gros); a = Image.new('L', (im.width + 2 * m, im.height + 2 * m)); a.paste(im.getchannel('A'), (m, m))
    if gros: a = Image.fromarray(cv2.dilate(np.asarray(a), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * s(gros) + 1,) * 2)))
    a = a.filter(ImageFilter.GaussianBlur(s(raza))); e = (a.width / S, a.height / S)
    scrie(nume, alba(a.resize((round(e[0] * k), round(e[1] * k)), Image.LANCZOS)), ce, margine_din_latime=round(m / im.width, 5))

def bordura_moale(nume, w, h, colt, raza, gros, ce):
    m = s(raza * 3 + gros); im = Image.new('L', (s(w) + 2 * m, s(h) + 2 * m)); ImageDraw.Draw(im).rounded_rectangle([m, m, m + s(w) - 1, m + s(h) - 1], s(colt), fill=255)
    if gros: im = Image.fromarray(cv2.dilate(np.asarray(im), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * s(gros) + 1,) * 2)))
    im = im.filter(ImageFilter.GaussianBlur(s(raza))); b = m + s(raza * 2.2)
    scrie(nume, alba(im), ce, borduri=(b, b, b, b), margine=m / S)

NUME_OM = {'Vale': 'Vale', 'Fratele Elian': 'Elian', 'Finn': 'Finn', 'Roderick': 'Roderick', 'Bram': 'Bram', 'Kaia': 'Kaia'}
COPT_ODIHNA, COPT_ALES = 1.12, 1.08
COPT = {}                                       # de câte ori e deja luminată piesa în fișier
CALE = {}                                       # calea din deseneaza.py -> numele piesei
LUCRURI = [D.EC + x + '.png' for x in 'Caciula Mantie Gambeson Coif PantaloniPiele Vesta PantaloniPanza Roba Tunica PantaloniPeticiti Scut Pumnal Ratii Lemne'.split()] + \
          [D.IT + x + '.png' for x in 'Sabie Paine PotiuneViata PotiuneVigoare Pansament LeacOtrava'.split()] + [D.MR + x + '.png' for x in 'Carne Tocana Apa Lapte Bere BlanaLup Piele'.split()]
MICI = {D.DS + x + '.png': (92, 92) for x in ('cap', 'arma_primara', 'pantaloni', 'haina', 'arma_secundara')}
MICI.update({'Art/Interfata/Iconite/Monede.png': (36, 36), 'Art/Interfata/Iconite/Cal.png': (36, 36), 'Art/Interfata/Iconite/Zimbrac.png': (36, 36), 'Art/Interfata/Iconite/Lacat.png': (24, 24),
             'Art/Interfata/Iconite/Rucsac.png': (150, 150), 'Art/Interfata/Mici/Scut.png': (40, 40), 'Surse/Interfata/cursor.png': (70, 70)})
PORTRETE = {'Art/Dialog/Portrete/negustor_normal.png': 664, 'Art/Dialog/Portrete/vale_normal.png': 600, 'Art/Dialog/Portrete/agnes_normal.png': 664}

def din_joc(cale, cutie, nume=None):
    """o poză care e deja în joc, tăiată la ce se vede din ea; cel mult de două ori mărimea de pe ecran"""
    src = next(c for c in (D.A + cale, D.P + '/' + cale, cale) if os.path.exists(c)); plin = Image.open(src).convert('RGBA')
    b = plin.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox(); im = D.img(cale); nume = nume or os.path.basename(cale)[:-4]; CALE[cale] = nume
    k = min(1, s(cutie[0]) / im.width, s(cutie[1]) / im.height); mic = im if k == 1 else im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS)
    rel = os.path.relpath(src, D.P).replace('\\', '/')
    scrie(nume, mic, 'din joc', joc=rel, decupaj=list(b[:2]) + [b[2] - b[0], b[3] - b[1]], plansa=list(plin.size))
    return im

def fa_piesele():
    # tava, scândura, umbra ei
    p = panza(); D.tava(p, False); ec = p.im.resize((W, H), Image.LANCZOS)
    scrie('tava', ec.crop((0, D.YT, W, H)).convert('RGB'), 'pielea tăvii, pe toată lățimea', (W, H - D.YT), pivot=(.5, 0))
    scrie('scandura', ec.crop((0, D.YB, W, D.YT + 4)).convert('RGB'), 'scândura cu linia de aur de sub ea; stă peste tavă', (W, D.YT + 4 - D.YB), pivot=(.5, 1))
    p = panza(); lp = Image.new('RGBA', (s(W), s(60))); ImageDraw.Draw(lp).rectangle([0, s(20), s(W), s(60)], fill=(0, 0, 0, 255)); p.umbra(lp, 0, D.YB - 20, raza=16, dy=-4, op=.8)
    a = p.im.resize((W, H), Image.LANCZOS).crop((0, 640, W, D.YB)).getchannel('A'); scrie('umbra_tava', alba(a), 'umbra de deasupra scândurii; oamenii stau sub ea', (W, D.YB - 640), pivot=(.5, 0), culoare='negru')
    # raftul de sus al magazinului (cu umbra lui)
    p = panza(); D.raftul(p); m = 40; scrie('raft', taie(p, D.RX - m, D.RY - m, W - D.RX + m, D.RH + 2 * m), 'raftul al doilea, la mai mult de patru mărfuri; umbra e în el', (W - D.RX + m, D.RH + 2 * m), margine=m, pivot=(1, .5))
    # locurile
    for d, n in ((110, ''), (79, 'mic_')):
        for st, a in (('plin', (True, False)), ('gol', (False, False)), ('ales', (True, True))):
            scrie(f'loc_{n}{st}', D.loc(d, *a), 'un loc pentru un lucru' if not n else 'locul mic (la 24 de locuri și în cufăr)', (d, d))
    bordura_moale('lumina_margine', 60, 60, 10, 9, 2, 'lumina din jurul locului ales și al butonului aprins (albă, colorată din cod)')
    bordura_moale('umbra_margine', 40, 40, 8, 4, 0, 'umbra de sub butoane')
    PIESE['lumina_margine']['culoare'] = dict(loc_ales=[255, 190, 84, .85], buton_aprins=[255, 186, 80, .55]); PIESE['umbra_margine']['culoare'] = [0, 0, 0, .7]
    # butoanele: fără text, fără umbră
    global CAPTURA
    for n, w, h, tare in (('aprins', 232, 48, True), ('inchis', 264, 48, False), ('inchis_mic', 128, 44, False), ('patrat', 46, 48, False)):
        CAPTURA = None; D.buton(panza(), 100, 100, w, h, '', tare=tare); im = CAPTURA
        scrie('buton_' + n, im, 'fapta, singurul buton aprins de pe ecran' if tare else {'inchis': 'celelalte butoane, de la 160 px în sus', 'inchis_mic': 'între 60 și 160 px', 'patrat': 'minus și plus'}[n] + '; stins = opacitate .5', (w, h), borduri=(24, 24, 24, 24))
    # pata moale
    n = 512; yy, xx = np.mgrid[0:n, 0:n] + .5; r = np.clip(1 - np.hypot(xx - n / 2, yy - n / 2) / (n / 2), 0, 1); a = r * r * (3 - 2 * r)
    scrie('pata', alba(Image.fromarray((a * 255 + .5).astype(np.uint8))), 'pata moale: lumină sau umbră, colorată din cod, întinsă cât trebuie')
    # inelul, ornamentul, steagul
    e = D.la('Lupta/ui_lupta_inel.png', w=330).resize((660, s(62)), Image.LANCZOS); scrie('inel', e, 'sub picioarele celui ales; opacitate .8', (330, 62)); CALE['Lupta/ui_lupta_inel.png'] = 'inel'
    o = D.la('Art/Interfata/Panou/Ornament.png', w=170); scrie('ornament', o, 'rombul din mijlocul scândurii; nu se pune când stau lucruri pe ea', (o.width / S, o.height / S)); silueta('umbra_ornament', o, 4, 0, 'umbra ornamentului')
    f = D.steag_desen().resize((s(162), s(222)), Image.LANCZOS); scrie('steag', D.ton(f, .92, .9), 'steagul din colț, cu două rânduri de litere', (162, 222), pivot=(.5, 1)); silueta('umbra_steag', f, 8, 0, 'umbra steagului')
    # semnele mici
    for i, n in ((1, 'plin'), (0, 'gol')):
        p = panza(); D.romburi(p, 100, 100, i, 10); scrie('romb_' + n, taie(p, 88, 88, 24, 24, 2), 'nivelul: trei romburi la 25 px unul de altul', (24, 24))
    p = panza(); D.sageata(p, 100, 100, 20, ALB); scrie('sageata', alba(taie(p, 99, 92, 22, 16, 2).getchannel('A')), '„armura crește”, între cifre', (22, 16), culoare=list(D.VERDE))
    n = s(272); a = np.array([min(1, (1 - abs(i / n - .5) * 2) * 2.2) * .55 for i in range(n)]); scrie('despartitor', alba(Image.fromarray(np.repeat((a * 255)[:, None], 4, 1).astype(np.uint8))), 'linia dintre părțile tăvii', (1.5, 272), culoare=[196, 148, 80])
    p = panza(); D.bara(p, 100, 100, 168, 15); r = p.im.crop((s(100) - 4, s(100) - 4, s(268) + 5, s(115) + 5)); q = r.copy(); ImageDraw.Draw(q).rectangle([4, 4, q.width - 6, q.height - 6], fill=(20, 9, 5))
    ImageDraw.Draw(q).rounded_rectangle([0, 0, q.width - 1, q.height - 1], s(3), outline=(176, 130, 70), width=2)
    scrie('bara_rama', q, 'rama barei de viață', (172.5, 19.5), borduri=(8, 8, 8, 8), margine=2); scrie('bara_plina', r.crop((4, 4, r.width - 5, r.height - 5)).convert('RGB'), 'viața; se umple de la stânga (Image Filled)', (168, 15), pivot=(0, .5))
    scrie('semn_nu', D.semn_nu(), 'lângă lucrul tras peste cine nu-l poate purta', (40, 40))
    scrie('negru', Image.new('RGB', (4, 4)), 'voalul întrebării, opacitate .5')
    # cufărul
    c = D.la(D.CUFAR, w=2048 * D.CK * D.img(D.CUFAR).width / 2048); CALE[D.CUFAR] = 'cufar'; mic = c.resize((min(2010, c.width), round(c.height * min(2010, c.width) / c.width)), Image.LANCZOS) if c.width > 2010 else c
    scrie('cufar', D.ton(mic, .92, .84), 'cufărul deschis din camera lui Vale (pictat); partea de jos stă în spatele scândurii', (c.width / S, c.height / S), pivot=(.5, 1)); COPT['cufar'] = .92; silueta('umbra_cufar', c, 18, 0, 'umbra cufărului', .5)
    # oamenii
    for nume, n in NUME_OM.items():
        poza, od, _, _, k, _, _ = D.OAMENI[nume]
        im = D.img(od); h = min(im.height, s(524 * k)); im = im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
        if nume == 'Kaia': im = im.transpose(Image.FLIP_LEFT_RIGHT)
        scrie('odihna_' + n, D.ton(im, COPT_ODIHNA, .92), 'cum stă în rând; privește spre dreapta', (im.width / im.height * 524 * k, 524 * k), pivot=(.5, 0), la_cinci_sase=[R(im.width / im.height * 432 * k), R(432 * k)]); COPT['odihna_' + n] = COPT_ODIHNA
        silueta('contur_odihna_' + n, D.la(im, h=524 * k), 8, 2, 'conturul lui, când tragi un lucru peste el')
        i = D.la(poza, h=612 * k); i = D.la(poza, w=D.LARG) if i.width > s(D.LARG) else i; im = D.img(poza); im = im if im.height <= i.height else i
        scrie('apoza_' + n, D.ton(im, COPT_ALES), 'cu fața, când e ales', (i.width / S, i.height / S), pivot=(.5, 0)); COPT['apoza_' + n] = COPT_ALES
        silueta('contur_apoza_' + n, i, 16, 2, 'conturul de aur al celui ales', .5)
    # ce e deja în joc: lucrurile (cu umbra și lumina lor), abilitățile, semnele, chipurile
    for c in LUCRURI:
        im = din_joc(c, (250, 250)); n = CALE[c]; i = D.la(im, cutie=(88, 88)); silueta('umbra_' + n, i, 3.6, 0, 'umbra lucrului'); i = D.la(im, cutie=(230, 230)); silueta('lumina_' + n, i, 9, 2, 'lumina lui, când stă ales pe scândură', .5)
    for c, cutie in MICI.items():
        im = din_joc(c, cutie, 'scut_mic' if 'Mici/Scut' in c else None)
        if 'slot_' in c: silueta('umbra_' + CALE[c], D.la(im, cutie=(69, 69)), 3, 0, 'umbra semnului din locul gol')
    silueta('umbra_Rucsac', D.la('Art/Interfata/Iconite/Rucsac.png', cutie=(140, 150)), 8, 0, 'umbra rucsacului'); 
    for o in D.OAMENI.values():
        for a in o[6]: im = din_joc(D.AB + a + '.png', (52, 52))
    silueta('umbra_abilitate', D.la(D.AB + 'Garda.png', w=52), 3, 0, 'umbra unei abilități (aceeași la toate)')
    for c, h in PORTRETE.items(): im = din_joc(c, (999, h)); silueta('contur_' + CALE[c], D.la(im, h=h), 16, 2, 'conturul cald al celui de la scândură', .5)
    for c, n, cutie in ((D.HARTA7, 'HartaZonei', (500, 372)), (D.SCRISOARE, 'Scrisoare', (330, 260)), (D.TROFEU, 'SteagulGarnizoanei', (430, 260))):
        im = din_joc(c, cutie, n); i = D.la(im, cutie=cutie); silueta('lumina_' + n, i, 9, 2, 'lumina lui, când e ales', .5); silueta('umbra_' + n, D.la(im, cutie=(152, 206)), 8, 0, 'umbra lui, în stânga tăvii')
    PIESE['Scrisoare']['in_joc'] = 'Assets/Resources/Poveste/Scrisoare.png (vine cu I1)'; PIESE['SteagulGarnizoanei']['in_joc'] = 'Assets/Resources/Poveste/Steag.png (vine cu I1)'
    # fundalul
    f = np.asarray(D.fundalul().resize((480, 270), Image.BOX)).astype(np.float32) / np.array(FTON)
    scrie('fundal_proba', Image.fromarray(np.clip(f + .5, 0, 255).astype(np.uint8)), 'DOAR pentru dovadă: în joc e poza ecranului, fără interfață, încețoșată', (W, H), joc='poza ecranului (EstompareEcran.shader)', culoare=[round(255 * v) for v in FTON])
    y = (np.arange(270) + .5)[:, None] / 270; x = np.abs((np.arange(480) + .5) / 480 - .5)[None] * 2
    k = (1 - .30 * x ** 2.5) * (1 - .30 * np.clip((y - .40) / .25, 0, 1)) * (.72 + .28 * np.clip(y / .16, 0, 1))
    scrie('voal', alba(Image.fromarray(((1 - k) * 255 + .5).astype(np.uint8))), 'peste fundal: marginile, partea de sus și cea de jos, mai întunecate', (W, H), culoare='negru')
FTON = (.70, .63, .54); CAPTURA = None

# ---------------------------------------------------------------- ținutul minte al foilor
def pune_log(**k):
    if STARE['mut']: return
    LOG.append(dict(zona=STARE['grupa'], **{a: (R(b) if isinstance(b, float) else b) for a, b in k.items() if b is not None}))
@contextlib.contextmanager
def mut():
    STARE['mut'] += 1
    try: yield
    finally: STARE['mut'] -= 1
def imagine(piesa, x, y, w, h, cul=None, op=None, oglinda=None, rol=None):
    pune_log(tip='felie' if 'borduri' in PIESE[piesa] else 'imagine', piesa=piesa, x=float(x), y=float(y), w=float(w), h=float(h), culoare=list(cul) if cul and tuple(cul) != ALB else None, op=None if op is None or op >= .999 else float(op), oglinda=oglinda or None, rol=rol)
def moale(piesa, x, y, w, h, cul, op, rol=None):
    m = PIESE[piesa]['margine']; imagine(piesa, x - m, y - m, w + 2 * m, h + 2 * m, cul, op, rol=rol)
FNT = {}
def scris(x, y, t, f, cul, anc, umbra=True, contur=None, rol=None):
    fam, px, g = FNT[id(f)]; a, d = f.getmetrics(); w = f.getlength(t) / S; h = (a + d) / S; b, c = f.getbbox(t, anchor=anc), f.getbbox(t, anchor='ls'); x0 = x + (b[0] - c[0]) / S; y0 = y + (b[1] - c[1] - a) / S
    pune_log(tip='text', text=t, x=float(x0), y=float(y0), w=float(w), h=float(h), font={'cinzel': 'Cinzel', 'g': 'Georgia', 'gb': 'Georgia Bold', 'gi': 'Georgia Italic'}[fam], marime=px, greutate=g if fam == 'cinzel' else None, aliniere={'l': 'stanga', 'm': 'mijloc', 'r': 'dreapta'}[anc[0]], baza=float(y0 + a / S), culoare=list(cul), umbra=umbra or None, contur=contur, rol=rol)

_font, _img, _ton, _fat, _semn, _fund, _cap = D.font, D.img, D.ton, D.fat, D.semn_nu, D.FUND, D.Panza.umbra
def font(*a):
    f = _font(*a); FNT[id(f)] = (a[0], a[1], a[2] if len(a) > 2 else 400); return f
def img(c):
    im = _img(c); im.info['piesa'] = CALE.get(c) or CALE_OM.get(c); return im
def ton(im, k=1.0, sat=1.0, cald=0.0):
    r = _ton(im, k, sat, cald); r.info.update(im.info); r.info['ton'] = k; return r
def fat(nume, h, stanga=False):
    im = _fat(nume, h, stanga); im.info['piesa'] = 'odihna_' + NUME_OM[nume]; im.info['oglinda'] = stanga; return im
def semn_nu(d=40): im = _semn(d); im.info['piesa'] = 'semn_nu'; return im
def FUND():
    r = _fund(); LOG.clear(); STARE['grupa'] = 'fundal'
    imagine('fundal_proba', 0, 0, W, H, [round(255 * v) for v in FTON]); imagine('voal', 0, 0, W, H, (0, 0, 0)); STARE['grupa'] = 'sus'; return r
CALE_OM = {o[0]: 'apoza_' + NUME_OM[n] for n, o in D.OAMENI.items()}

_pune, _umbra, _text = D.Panza.pune, D.Panza.umbra, D.Panza.text
def pune(p, im, x, y, ax=0, ay=0, op=1.0):
    with mut(): r = _pune(p, im, x, y, ax, ay, op)
    n = im.info.get('piesa')
    if STARE['mut']: return r
    if not n: n = 'negru'; assert np.asarray(im)[..., :3].max() == 0, 'poză necunoscută'
    k = im.info.get('ton', 1) / COPT.get(n, 1); imagine(n, *r, cul=[min(255, round(255 * k))] * 3, op=op, oglinda=im.info.get('oglinda')); return r
def umbra(p, im, x, y, ax=0, ay=0, raza=8, dx=0, dy=4, op=.6, cul=(0, 0, 0), gros=0):
    global CAPTURA
    CAPTURA = im
    with mut(): _umbra(p, im, x, y, ax, ay, raza, dx, dy, op, cul, gros)
    if STARE['mut']: return
    n = im.info['piesa']; w, h = im.width / S, im.height / S
    q = next(a + n for a in (['contur_', 'lumina_'] if gros else ['umbra_', 'contur_']) if a + n in PIESE) if not n in ABILITATI else 'umbra_abilitate'
    m = PIESE[q]['margine_din_latime'] * w
    imagine(q, x - w * ax - m + dx, y - h * ay - m + dy, w + 2 * m, h + 2 * m, cul, op, im.info.get('oglinda'))
ABILITATI = {a for o in D.OAMENI.values() for a in o[6]}
def text(p, x, y, t, f, cul=D.CREM, anc='lm', umbra=True, pe=None):
    r = _text(p, x, y, t, f, cul, anc, umbra, pe)
    if not STARE['mut']: scris(x, y, t, f, cul, anc, umbra)
    return r

def cu_grupa(nume, zona):
    f = getattr(D, nume)
    def g(*a, **k):
        v = STARE['grupa']; STARE['grupa'] = zona
        try: return f(*a, **k)
        finally: STARE['grupa'] = v
    setattr(D, nume, g)

def leaga():
    """de aici încolo, fiecare foaie desenată se și ține minte"""
    D.font, D.img, D.ton, D.fat, D.semn_nu, D.FUND = font, img, ton, fat, semn_nu, FUND
    D._f.clear(); D._img.clear(); D.Panza.pune, D.Panza.umbra, D.Panza.text = pune, umbra, text
    v = {n: getattr(D, n) for n in ('lumina', 'tava', 'lucru', 'buton', 'bara', 'romburi', 'sageata', 'despart', 'raftul', 'steag')}
    def ascuns(n, dupa):
        def g(p, *a, **k):
            with mut(): r = v[n](p, *a, **k)
            dupa(*a, **k); return r
        setattr(D, n, g)
    ascuns('lumina', lambda x, y, rx, ry, cul, op: imagine('pata', x - rx, y - ry, rx * 2, ry * 2, cul, op))
    def tava(romb=True):
        z = STARE['grupa']; STARE['grupa'] = 'tava'
        imagine('umbra_tava', 0, 640, W, D.YB - 640, (0, 0, 0)); imagine('tava', 0, D.YT, W, H - D.YT); imagine('scandura', 0, D.YB, W, D.YT + 4 - D.YB)
        if romb:
            w, h = PIESE['ornament']['pe_ecran']; m = PIESE['umbra_ornament']['margine_din_latime'] * w; x, y = W / 2 - w / 2, D.YB + 18 - h / 2
            imagine('umbra_ornament', x - m, y - m + 2, w + 2 * m, h + 2 * m, (0, 0, 0), .9); imagine('ornament', x, y, w, h)
        STARE['grupa'] = z
    ascuns('tava', tava)
    def lucru(x, y, d, cale, n=None, ales=False, plin=None, op=1, desen=.78):
        plin = cale is not None if plin is None else plin
        if ales: moale('lumina_margine', x, y, d, d, (255, 190, 84), .85)
        imagine(('loc_mic_' if d < 95 else 'loc_') + ('ales' if ales else 'plin' if plin else 'gol'), x, y, d, d, rol='loc')
        if cale:
            i = D.la(cale, cutie=(d * desen, d * desen)); w, h = i.width / S, i.height / S; c = i.info['piesa']; m = PIESE['umbra_' + c]['margine_din_latime'] * w; x0, y0 = x + d / 2 - w / 2, y + d / 2 - h / 2
            imagine('umbra_' + c, x0 - m, y0 - m + 3, w + 2 * m, h + 2 * m, (0, 0, 0), .7 * op); imagine(c, x0, y0, w, h, op=op)
        if n and n > 1: scris(x + d - 7, y + d - 10, str(n), D.font('gb', 24 if d > 90 else 20), (255, 246, 222), 'rs', False, dict(gros=2.2, culoare=[26, 13, 5]), 'cate')
    ascuns('lucru', lucru)
    def buton(x, y, w, h, t, px=22, tare=False, stins=False):
        if tare: moale('lumina_margine', x, y, w, h, (255, 186, 80), .55)
        moale('umbra_margine', x, y + 3, w, h, (0, 0, 0), .35 if stins else .7)
        imagine('buton_aprins' if tare else 'buton_inchis' if w >= 160 else 'buton_inchis_mic' if w > 60 else 'buton_patrat', x, y, w, h, op=.5 if stins else None, rol='buton' + (' stins' if stins else ''))
        scris(x + w / 2, y + h / 2 - 1, t, D.font('gb', px), D.CERNEALA if tare else D.STINS if stins else D.CREM, 'mm', not tare)
    ascuns('buton', buton)
    def bara(x, y, w, h, k=1.0): imagine('bara_rama', x - 2, y - 2, w + 4.5, h + 4.5); imagine('bara_plina', x, y, w * k, h, rol='viata')
    ascuns('bara', bara)
    def romburi(x, y, n, r=9):
        for i in range(3): imagine('romb_plin' if i < n else 'romb_gol', x + i * r * 2.5 - 12 * r / 10, y - 12 * r / 10, 24 * r / 10, 24 * r / 10)
    ascuns('romburi', romburi)
    ascuns('sageata', lambda x, y, w=24, cul=D.CREM: imagine('sageata', x - 1, y - 8, w + 2, 16, cul))
    ascuns('despart', lambda x: imagine('despartitor', x, 764, 1.5, 272, (196, 148, 80)))
    ascuns('raftul', lambda: imagine('raft', D.RX - 40, D.RY - 40, W - D.RX + 40, D.RH + 80))
    def steag(t1='Obiecte de', t2='poveste'):
        z = STARE['grupa']; STARE['grupa'] = 'steag'; m = PIESE['umbra_steag']['margine_din_latime'] * 162
        imagine('umbra_steag', 1744 - m, -14 - m + 5, 162 + 2 * m, 222 + 2 * m, (0, 0, 0), .7); imagine('steag', 1744, -14, 162, 222, rol='buton')
        for y, t in ((77, t1), (102, t2)): scris(1825, y, t, D.font('gb', 20), D.CREM, 'mm')
        STARE['grupa'] = z
    ascuns('steag', steag)
    for f, z in (('scena', 'oameni'), ('ales_jos', 'tava, stânga'), ('nimic_ales', 'tava, stânga'), ('rucsac', 'tava, rucsacul'), ('dreapta', 'tava, dreapta'), ('gasite', 'pe scândură'), ('vale_la_scandura', 'cine stă la scândură')): cu_grupa(f, z)
    def gata(p, nume): FOI[nume] = dict(imagine=nume + '.png', elemente=[dict(e) for e in LOG]); print(nume, len(LOG))
    D.gata = gata

# ---------------------------------------------------------------- rândul de oameni, 1-6, cu fiecare ales
TOTI = ['Vale', 'Fratele Elian', 'Finn', 'Roderick', 'Bram', 'Kaia']
def randul():
    t, probe = {}, []
    for n in range(1, 7):
        for a in TOTI[:n]:
            p = D.Panza(D.FUND()); cx = D.scena(p, TOTI[:n], a, 2 if n > 1 else None); D.steag(p); D.tava(p); el = {e['piesa']: e for e in LOG if e['tip'] == 'imagine'}
            t.setdefault(str(n), {})[a] = {g: dict(mijloc=R(cx[g]), jos=640 if g == a else 614, **{k: el[('apoza_' if g == a else 'odihna_') + NUME_OM[g]].get(k) for k in ('x', 'y', 'w', 'h')}, oglinda=bool(el[('apoza_' if g == a else 'odihna_') + NUME_OM[g]].get('oglinda')), contur=g == a) for g in TOTI[:n]}
            probe.append((n, a, p.im.convert('RGB').resize((640, 360), Image.LANCZOS).crop((0, 0, 640, 246))))
    return t, probe

REGULI = {
 'ordinea': 'Elementele unei foi sunt în ordinea desenării: primul e cel mai în spate. Dreptunghiurile sunt de la colțul din stânga sus, la 1920x1080 (Canvas Scaler: Scale With Screen Size, 1920x1080).',
 'culoare': 'Image.color; „op” e alfa. Piesele albe (siluetele, pata, lumina_margine, umbra_margine, voalul, săgeata, despărțitorul) se colorează din cod. O culoare cenușie pe o poză = mai stinsă.',
 'siluete': 'O siluetă iese cu margine_din_latime x lățimea lucrului în fiecare parte, deci se întinde odată cu el. Umbra lucrului: neagră .7, cu 3 px mai jos. Conturul celui ales: [255,206,120] .42; al celui peste care tragi: [255,196,92] .9; dacă nu-l poate purta: [214,62,36] .9; marfa aleasă pe scândură: [255,190,84] .8.',
 'oamenii': 'Piesele odihna_ sunt deja luminate în fișier (x1,12): în rând au culoarea [196,196,196], iar cel peste care tragi un lucru rămâne alb. Piesele apoza_ se pun fără culoare. Sub fiecare, pata neagră .62: lată cât 1,44 din desen și 40 înaltă la ceilalți (mijlocul y = 612), 1,2 și 48 la cel ales (y = 640).',
 'butoane': 'Un singur buton aprins pe ecran: fapta. buton_inchis de la 160 px în sus, buton_inchis_mic între 60 și 160, buton_patrat la minus și plus. Cel care nu se poate apăsa: opacitate .5 și scris [128,108,82].',
 'fundal': 'Poza ecranului fără interfață, încețoșată (cât o estompare de 8 px la 1920x1080), cu Image.color [178,161,138]; peste ea, voal.png negru.',
 'randul': {
   'zona_celui_ales': 700, 'coloanele_locurilor': 'x = mijloc - 332 și mijloc + 220, locuri de 112 px; y = 46, 236, 426', 'latimea_cea_mai_mare_a_celui_ales': 400,
   'inaltimi': 'ales: 612 x k; ceilalți: 524 x k până la patru oameni, 432 x k la cinci-șase', 'k': {n: D.OAMENI[n][4] for n in TOTI},
   'picioarele': 'ales y = 640, ceilalți y = 614',
   'latimi': 'zona fiecăruia dintre ceilalți = lățimea desenului, dar cel puțin 300 px (până la patru oameni) sau 200 px (cinci-șase)',
   'golul': '(capăt - 22 - suma zonelor) / (oameni - 1), același între toți; se începe de la x = 22; capătul: 1748 dacă cel ales e ultimul (în colț e steagul), altfel 1790, iar la cinci-șase 1880',
   'singur': 'un singur om stă la mijloc: zona începe la x = 610', 'ordinea': 'rămâne mereu cea din grup; cel ales iese în față pe locul lui',
   'oglinda': 'toate piesele odihna_ privesc spre dreapta; cei din dreapta celui ales se întorc (localScale.x = -1), ca să se uite la el; apoza_ nu se întoarce niciodată',
   'banda': 'numele celorlalți y = 638 (Cinzel 29, la cinci-șase 25), viața și armura y = 672; numele celui ales y = 670 (Cinzel 40, sau 32 dacă trece de 220 px), pe același rând cu viața, armura și romburile, tot rândul centrat sub el'},
 'locuri': '12 locuri: 110 px, gol 8, șase pe rând de la x = 488, y = 808. 18-24: 79 px, gol 5, trei rânduri de la y = 802: rucsacul 4 coloane, zimbracul 2, calul 2. Nepurtatele de la x = 1222: 3 pe rând (110) sau 4 (79); peste 6, respectiv 12, se derulează. Cufărul: 82 px, gol 6, 10 pe rând de la x = 361, y = 256; nepurtatele lui, 3 pe rând de la x = 1307.',
 'titluri': 'Numele din stânga tăvii: Cinzel 29; dacă trece de 416 px (de 312 când e și „Aruncă”), se micșorează până la 22.',
 'scandura': 'Lucrurile de pe scândură stau cu josul la y = 710. Până la patru: marfa negustorului la 350 px (900, 1250, 1600), cele găsite la 306 px (de la 770), cel mult 246 lățime și 250 înălțime. De la cinci: două rânduri de câte patru, la 300 px (de la 850), sus pe raft (josul la y = 406, cel mult 210x172), jos pe scândură (210x190); peste opt se derulează.',
 'cine_sta_la_scandura': 'Portretul: 664 înalt, josul la y = 708, mijlocul la x = 356 (Vale: 600 înalt, stânga la x = -14, ca să nu se vadă tăietura mânecii).',
 'intrebarea': 'La închidere, dacă a rămas ceva pe scândură: partea din stânga a tăvii pune întrebarea, restul se acoperă cu negru .5.',
 'umbra_scrisului': 'TMP Underlay: negru [10,5,2] .85, 1,5 px mai jos, moale de 2 px. Cifrele din locuri: contur de 2,2 px [26,13,5], fără umbră.'}

if __name__ == '__main__':
    umbra_v = D.Panza.umbra
    def cap(p, im, *a, **k):
        global CAPTURA
        CAPTURA = im; return umbra_v(p, im, *a, **k)
    D.Panza.umbra = cap; fa_piesele(); D.Panza.umbra = umbra_v
    leaga(); PRIMA = LOG
    for n in D.ECRANE: D.ECRANE[n]()
    rand, probe = randul()
    o = Image.new('RGB', (640 * 3, 246 * 7)); [o.paste(q[2], (i % 3 * 640, i // 3 * 246)) for i, q in enumerate(probe)]
    if len(sys.argv) > 1: o.save(sys.argv[1])
    fonturi = {'Cinzel': 'Assets/Fonts/Cinzel (greutatea 700)', 'Georgia': 'georgia.ttf din Windows', 'Georgia Bold': 'georgiab.ttf', 'Georgia Italic': 'georgiai.ttf'}
    J = dict(despre='Făcut de piese.py din deseneaza.py. Nu se scrie de mână.', ecran=[W, H], fonturi=fonturi, reguli=REGULI, piese=PIESE, rand=rand, foi=FOI)
    t = json.dumps(J, ensure_ascii=False, indent=1)
    import re
    t = re.sub(r'\{[^{}\[\]]*(?:\[[^\[\]{}]*\][^{}\[\]]*)*(?:\{[^{}]*\}[^{}\[\]]*)*\}', lambda m: re.sub(r'\s*\n\s*', ' ', m.group(0)) if '"tip"' in m.group(0) or '"fisier"' in m.group(0) or '"mijloc"' in m.group(0) else m.group(0), t)
    json.loads(t); open(OUT + 'piese.json', 'w', encoding='utf-8', newline='\n').write(t); print(len(PIESE), 'piese')
