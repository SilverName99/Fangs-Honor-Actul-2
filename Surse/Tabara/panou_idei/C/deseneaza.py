# -*- coding: utf-8 -*-
"""Ideea C, „Fiecare cu seara lui”: panoul taberei, soră cu inventarul ales (ideea D).
Rulare: python -I -X utf8 deseneaza.py [ecran evantai sase grea piese]
Toate măsurile sunt în pixeli de 1920x1080; se desenează de două ori mai mare și se micșorează la sfârșit.
Materialele (pielea, scândura, butoanele, literele) vin din inventar_idei/D/deseneaza.py, tabăra din v3/unelte/tabara_noua.py."""
import importlib.util, os, sys
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

AICI = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/')
P = os.path.abspath(AICI + '/../../../..').replace('\\', '/')
def modul(nume, cale):
    s = importlib.util.spec_from_file_location(nume, cale); m = importlib.util.module_from_spec(s); s.loader.exec_module(m); return m
D = modul('inventar_d', P + '/Surse/Interfata/inventar_idei/D/deseneaza.py')
T = modul('tabara_noua', P + '/Surse/Tabara/v3/unelte/tabara_noua.py')
s, S, W, H, font = D.s, D.S, D.W, D.H, D.font
CREM, CREM2, AUR, VERDE, ROSU = D.CREM, D.CREM2, D.AUR, D.VERDE, D.ROSU
LUNA = (184, 190, 226)                        # oboseala de mâine: singura culoare rece din tavă

# --- tava: începe sub rândul 724, ca să nu acopere pe nimeni de la foc
SCANDURA, PIELEA = 726, 756
# --- cartonașele
CY, CH = 774, 286                             # sus, înălțime
X0, X1 = 40, 1436                             # între ele stau cartonașele
# poza_y = susul desenului; rand_y = rândul numelui treburii, același pe toate cartonașele; pas = până la rândurile de sub el
MARE = dict(w=330, gol=25, fata=58, nume=27, poza=118, poza_y=76, rand_y=211, pas=25, treaba=25, aduce=21)      # 3-4 oameni
MIC = dict(w=222, gol=12.8, fata=48, nume=22, poza=98, poza_y=80, rand_y=198, pas=24, treaba=21, aduce=20)     # 5-6 oameni
FLAMAND = dict(poza=94, poza_y=100, panglica=88)     # la cel flămând desenul e mai mic, iar panglica stă peste marginea lui de sus
# --- noaptea, pe scurt
NX0, NX1 = 1488, 1880
# --- evantaiul
EY, EH, EW, EP = 600, 160, 168, 86            # sus, înălțime, lățimea unei treburi, poza; stă și peste scândură, ca să urce cât mai puțin peste foc

IC = 'Art/Interfata/Tabara/'
TREBURI = {   # numele, poza
    'Lemne': ('Adună lemne', 'Lemne'), 'Straja': ('Stă de strajă', 'Straja'), 'Odihna': ('Se odihnește', 'Odihna'),
    'VorbaBuna': ('Vorba bună', 'VorbaBuna'), 'Ultimul': ('Ultimul de strajă', 'UltimulDeStraja'),
    'Oblojirea': ('Oblojirea', 'Oblojirea'), 'Musetel': ('Ceaiul de mușețel', 'Musetel'),
    'LaCeaun': ('La ceaun', 'LaCeaun'), 'Iscoada': ('Iscoada', 'Iscoada'),
    'Povestea': ('Povestea de la foc', 'Povestea'), 'StrajaV': ('Straja veteranului', 'StrajaVeteranului'),
    'Nicovala': ('Nicovala de drum', 'Nicovala'), 'Ascutirea': ('Ascuțirea', 'Ascutirea'),
    'Vanatoarea': ('Vânătoarea cu Ember', 'Vanatoarea'), 'Urmele': ('Citește urmele', 'Urmele')}
ALE_LUI = {'Vale': ('VorbaBuna', 'Ultimul'), 'Fratele Elian': ('Oblojirea', 'Musetel'), 'Finn': ('LaCeaun', 'Iscoada'),
           'Roderick': ('Povestea', 'StrajaV'), 'Bram': ('Nicovala', 'Ascutirea'), 'Kaia și Ember': ('Vanatoarea', 'Urmele')}
FATA = {'Fratele Elian': 'Elian', 'Kaia și Ember': 'Kaia'}
SCURT = FATA                                  # la cinci-șase oameni: Elian, Kaia
def ale(nume): return ['Lemne', 'Straja', 'Odihna', *ALE_LUI[nume]]

# --- tabăra (locurile din v3/README.md; Kaia și Ember, cu imaginea veche, pe locul arcașei)
LOC = {'padure': [('Finn', 676, 492, 322), ('Fratele Elian', 1308, 524, 354), ('foc', 0, 0, 0), ('Roderick', 1614, 584, 431), ('Vale', 560, 600, 451), ('Kaia și Ember', 700, 700, 376), ('Bram', 1330, 706, 558)],
       'camp': [('Finn', 628, 506, 340), ('Fratele Elian', 1276, 538, 369), ('foc', 0, 0, 0), ('Roderick', 1576, 598, 442), ('Vale', 506, 612, 459), ('Kaia și Ember', 642, 706, 376), ('Bram', 1280, 712, 552)]}

def lumina_om(a, k):
    """conturul de lumină al celui ales, din forma lui: o dungă moale lângă el și una largă; k = pixeli de ecran / pixel de imagine"""
    m = lambda r: cv2.GaussianBlur(cv2.dilate(a, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * max(1, round(1.5 * k)) + 1,) * 2)), (0, 0), r * k)
    return np.clip(m(2.2) * .62 + m(11) * .55, 0, 1)

INEL = (1.36, .25, .055)                          # lățimea și înălțimea inelului față de lățimea omului; cât urcă mijlocul lui peste marginea saltelei

def scena(teren, cine, ploua=False, stins=False, ales=None):
    im, masti = T.tabara(LOC, teren, cine, 'sta', ploua=ploua, stins=stins)
    if ales:                                      # sub toți oamenii: inelul de aur și lumina; în joc, două imagini puse înaintea lor
        x, y, w = next(l[1:] for l in LOC[teren] if l[0] == ales); om = dict(masti)[ales]; b = np.asarray(im).astype(np.float32)
        toti = 1 - np.max([m for _, m in masti], axis=0)
        inel = D.la('Lupta/ui_lupta_inel.png', w=330).resize((round(w * INEL[0]), round(w * INEL[1])), Image.LANCZOS)
        st = Image.new('RGBA', (W, H)); st.paste(inel, (round(x - inel.width / 2), round(y - w * INEL[2] - inel.height / 2))); st = np.asarray(st).astype(np.float32)
        for c, a in ((np.array([255, 196, 104], np.float32), lumina_om(om, 1) * .62), (st[..., :3], st[..., 3] / 255 * .9)):
            a = (a * toti)[..., None]; b = b * (1 - a) + c * a
        b *= 1 + (.42 if stins else .10) * om[..., None]
        im = Image.fromarray(np.clip(b, 0, 255).astype(np.uint8))
    if ploua: im = T.cu_ploaie(im)
    return D.Panza(im.resize((W * S, H * S), Image.LANCZOS))

def tava(p):
    D.YB, D.YT = SCANDURA, PIELEA
    D.tava(p, romb=False)

def rotund(w, h, r, umplere, op, contur, gros):
    """cartonașul: o adâncitură în piele, luminată de sus; o singură imagine, feliată"""
    n, m = s(w), s(h); yy, xx = np.mgrid[0:m, 0:n]; xx = xx / n - .5; yy = yy / m
    t = np.clip(1 - np.hypot(xx / .75, (yy - .42) / .72), 0, 1)[..., None]
    c = np.array(umplere[0]) * (1 - t) + np.array(umplere[1]) * t
    a = Image.new('L', (n, m)); ImageDraw.Draw(a).rounded_rectangle([0, 0, n - 1, m - 1], s(r), fill=255)
    ad = np.asarray(a.filter(ImageFilter.GaussianBlur(s(6)))).astype(np.float32)[..., None] / 255
    im = Image.fromarray(np.clip(c * (.45 + .55 * ad), 0, 255).astype(np.uint8)).convert('RGBA'); im.putalpha(a.point(lambda v: int(v * op)))
    ImageDraw.Draw(im).rounded_rectangle([0, 0, n - 1, m - 1], s(r), outline=contur, width=s(gros)); return im

def chip(p, nume, x, y, d, stins=False):
    """fața într-un rotund, cu inel subțire de aur; x, y = mijlocul"""
    n = s(d); f = D.img('Art/Interfata/Fete/' + FATA.get(nume, nume) + '.png'); k = n / min(f.size)
    f = f.resize((round(f.width * k), round(f.height * k)), Image.LANCZOS)
    b = Image.new('RGBA', (n, n)); yy, xx = np.mgrid[0:n, 0:n] / n; t = np.clip(1 - np.hypot(xx - .5, yy - .4) / .7, 0, 1)[..., None]
    b = Image.fromarray((np.array([44, 27, 15]) * (1 - t) + np.array([150, 104, 60]) * t).astype(np.uint8)).convert('RGBA')
    b.alpha_composite(f.crop(((f.width - n) // 2, 0, (f.width - n) // 2 + n, n)))
    m = Image.new('L', (n * 2, n * 2)); ImageDraw.Draw(m).ellipse([2, 2, 2 * n - 3, 2 * n - 3], fill=255); b.putalpha(m.resize((n, n), Image.LANCZOS))
    inel = Image.new('RGBA', (n * 2, n * 2)); ImageDraw.Draw(inel).ellipse([2, 2, 2 * n - 3, 2 * n - 3], outline=(206, 158, 84), width=s(4)); b.alpha_composite(inel.resize((n, n), Image.LANCZOS))
    p.umbra(b, x, y, .5, .5, raza=4, dy=2, op=.7); p.pune(b, x, y, .5, .5)

def unghi(p, x, y, semn, h=30, cul=AUR):
    """săgeata care întoarce la treaba vecină"""
    g = Image.new('RGBA', (s(h), s(h * 1.3)));  d = ImageDraw.Draw(g); w, q = g.size; a = [(w * .70, q * .12), (w * .30, q * .5), (w * .70, q * .88)]
    if semn > 0: a = [(w - i, j) for i, j in a]
    d.line(a, fill=cul, width=s(4.5), joint='curve')
    for i, j in a: d.ellipse([i - s(2.2), j - s(2.2), i + s(2.2), j + s(2.2)], fill=cul)
    p.umbra(g, x, y, .5, .5, raza=3, dy=1, op=1); p.pune(g, x, y, .5, .5)

def poza(p, t, x, y, d, op=1, k=1.0):
    i = D.ton(D.la(IC + TREBURI[t][1] + '.png', w=d), k)
    if op == 1: p.umbra(i, x, y, .5, .5, raza=6, dy=4, op=.75)
    p.pune(i, x, y, .5, .5, op=op)

def rupt(p, t, f, lat):
    r = ['']
    for c in t.split(' '):
        if r[-1] and p.lat(r[-1] + ' ' + c, f) > lat: r.append(c)
        else: r[-1] = (r[-1] + ' ' + c).strip()
    return r

def cu_icon(p, cx, y, ic, t, f, cul, d):
    """un rând mic, cu desenul lui, pe mijloc"""
    l = p.lat(t, f) + d + 7; p.pune(D.la(ic, cutie=(d, d)), cx - l / 2 + d / 2, y, .5, .5); p.text(cx - l / 2 + d + 7, y, t, f, cul)

def cartonas(p, x, M, om, ales):
    w, cx = M['w'], x + M['w'] / 2; fl = om.get('flamand'); t = om['treaba']
    c = rotund(w, CH, 12, ((40, 23, 13), (112, 74, 42)) if ales else ((24, 13, 8), (58, 35, 21)), .96 if ales else .80,
               (255, 214, 130) if ales else (150, 62, 42) if fl else (112, 80, 45), 3 if ales else 1.8 if fl else 1.3)
    if ales: p.umbra(c, x, CY, raza=11, dy=0, op=.75, cul=(255, 190, 84), gros=2)
    p.pune(c, x, CY)
    # cine e: fața, numele, viața
    mic = M is MIC; fd = M['fata']; m = 14 if not mic else 9; fy = CY + 12 + fd / 2
    chip(p, om['nume'], x + m + fd / 2, fy, fd)
    nx = x + m + fd + (13 if not mic else 9); f = font('cinzel', M['nume'], 700); lat = x + w - m - nx; nr = f"{om['v']}/{om['vm']}"; fv = font('gb', 20)
    cul = AUR if ales else CREM
    if mic:                                          # cartonașul îngust: numele scurt pe un rând, viața mereu sub el, bara pe toată lățimea
        p.text(nx, fy - 13, SCURT.get(om['nume'], om['nume']), f, cul); p.text(nx, fy + 12, nr, fv, CREM2)
        D.bara(p, x + m + 2, fy + fd / 2 + 6, w - 2 * m - 4, 7, om['v'] / om['vm'])
    else:
        p.text(nx, fy - 14, om['nume'], f, cul); l = p.lat(nr, fv)
        D.bara(p, nx + 2, fy + 11, lat - l - 12, 9, om['v'] / om['vm']); p.text(x + w - m, fy + 14.5, nr, fv, CREM2, 'rm')
    # ce face
    q = {**M, **FLAMAND} if fl else M; fm = 4 if fl and mic else 0; d = q['poza'] - 2.5 * fm; py = CY + q['poza_y'] + fm * .5 + d / 2
    if ales and not mic:
        l = ale(om['nume']); i = l.index(t); vd = d * .72; dx = w / 2 - 6 - vd * .36
        for semn in (-1, 1):                                         # vecinele se văd pe jumătate, sub săgeți
            v = D.ton(D.la(IC + TREBURI[l[(i + semn) % 5]][1] + '.png', w=vd), .62); cap = w / 2 - 5
            xs = cx + semn * dx - vd / 2; lim = (x + 5, x + w - 5); st = max(0, lim[0] - xs); dr = max(0, xs + vd - lim[1])
            v = v.crop((s(st), 0, v.width - s(dr), v.height)); p.pune(v, xs + st, py, 0, .5, op=.75)
    poza(p, t, cx, py, d, k=.62 if fl and t == 'Odihna' else 1)
    if ales:
        for semn in (-1, 1): unghi(p, cx + semn * (w / 2 - (24 if not mic else 19)), py, semn, 30 if not mic else 26, (255, 226, 150))
    # ce aduce
    f = font('gb', M['treaba']); fa = font('g', M['aduce']); jos = [('t', r) for r in rupt(p, TREBURI[t][0], f, w - 22)]
    if om.get('aduce'): jos += [('a', r) for r in rupt(p, om['aduce'], fa, w - 18)]
    if om.get('obosit'): jos.append(('o', 'mâine obosit'))
    if fl:                                           # flămând: o panglică roșie peste marginea de sus a desenului
        t_ = 'flămând: −3 viață' if not mic else 'flămând: −3'; ff = font('gb', 20); l = p.lat(t_, ff) + 26 + 7 + 26; ty = CY + FLAMAND['panglica'] + fm
        e = rotund(l, 32, 7, ((74, 20, 12), (122, 36, 22)), 1, (226, 132, 92), 1.4); p.umbra(e, cx, ty, .5, .5, raza=4, dy=2, op=.8); p.pune(e, cx, ty, .5, .5)
        cu_icon(p, cx, ty - .5, 'Art/Interfata/Stari/Flamand.png', t_, ff, (255, 226, 200), 26)
    y, pas = CY + M['rand_y'], M['pas']
    for ce, r in jos:
        if ce == 't': p.text(cx, y, r, f, CREM, 'mm')
        elif ce == 'a': p.text(cx, y, r, fa, VERDE if not om.get('stins') else CREM2, 'mm')
        else: cu_icon(p, cx, y, 'Art/Interfata/Iconite/Obosit.png', r, fa, LUNA, 24)
        y += pas
    return cx

def foc_stins(i):
    """iconița focului, fără foc: cenușie și întunecată (o imagine nouă, piese/foc_stins.png)"""
    a = np.asarray(i).astype(np.float32); g = a[..., :3].mean(-1, keepdims=True)
    return Image.fromarray(np.dstack([np.clip(g * np.array([.50, .52, .58]) + 8, 0, 255), a[..., 3:] * .95]).astype(np.uint8), 'RGBA')

def rand(p, y, ic, nume, val, rau=False, cul=CREM):
    """ic cu „-” în față: stins; val: bucăți; un număr dublu se scrie „a → b”"""
    i = D.la(ic.lstrip('-'), cutie=(30, 30)); p.pune(foc_stins(i) if ic[0] == '-' else i, NX0 + 18, y, .5, .5); p.text(NX0 + 48, y, nume, font('g', 22), CREM2)
    f = font('gb', 22); x = NX1
    for v in reversed(val):
        if isinstance(v, tuple):
            a, b, cul = v; x -= p.lat(b, f); p.text(x, y, b, f, cul); x -= 30; D.sageata(p, x, y + 1, 22, cul if cul != CREM else CREM2); x -= 8 + p.lat(a, f); p.text(x, y, a, f, CREM); x -= 8
        else:
            x -= p.lat(v, f); p.text(x, y, v, f, ROSU if rau else cul); x -= 8

def noaptea(p, n):
    x = (X1 + NX0) / 2 + 1; g = np.zeros((s(CH), 3, 4), np.uint8); g[..., :3] = (150, 106, 58); g[..., 3] = (np.sin(np.linspace(0, np.pi, s(CH)))[:, None] ** .5 * 150); p.pune(Image.fromarray(g, 'RGBA'), x, CY)
    p.text(NX0, CY + 17, 'Noaptea, pe scurt', font('cinzel', 27, 700), AUR)
    y = CY + 50
    for r in n: rand(p, y, *r); y += 30
    w = 148; D.buton(p, NX0, CY + 193, w, 38, 'Ca aseară', 20); D.buton(p, NX0 + w + 12, CY + 193, NX1 - NX0 - w - 12, 38, 'Împarte singur', 20)
    D.buton(p, NX0, CY + CH - 43, NX1 - NX0, 44, 'Dormi', 25, tare=True)

def titlu(p, sub, y=54):
    D.lumina(p, W / 2, y + 26, 460, 110, (6, 6, 14), .75)
    p.text(W / 2, y, 'Tabăra de noapte', font('cinzel', 42, 700), AUR, 'mm')
    p.text(W / 2, y + 44, sub, font('gi', 24), CREM, 'mm')
    p.text(W / 2, y + 84, 'Fiecare are o treabă în seara asta. Apasă pe un om ca să vezi ce poate face.', font('g', 22), CREM2, 'mm')

def evantai(p, cx, om):
    l = ale(om['nume']); w = EW * 5 + 24; x = min(max(X0, cx - w / 2), X1 - w); t = om['treaba']
    b = rotund(w, EH, 12, ((26, 14, 8), (74, 46, 27)), .97, (206, 158, 84), 1.6)
    p.umbra(b, x, EY, raza=14, dy=3, op=.8); p.pune(b, x, EY)
    q = [(cx - 15, EY + EH - 2), (cx + 15, EY + EH - 2), (cx, EY + EH + 14)]; p.d.polygon([(s(i), s(j)) for i, j in q], fill=(48, 29, 17)); p.d.line([(s(q[0][0]), s(q[0][1])), (s(q[2][0]), s(q[2][1])), (s(q[1][0]), s(q[1][1]))], fill=(206, 158, 84), width=s(1.6))
    for i, k in enumerate(l):
        mx = x + 12 + EW * (i + .5); al = k == t
        if al:
            r = rotund(EW - 6, EH - 12, 9, ((60, 36, 19), (146, 100, 56)), 1, (255, 214, 130), 2.5); p.umbra(r, mx, EY + 6, .5, 0, raza=6, dy=0, op=.6, cul=(255, 190, 84)); p.pune(r, mx, EY + 6, .5, 0)
        poza(p, k, mx, EY + 11 + EP / 2, EP, k=1 if al else .86)
        p.text(mx, EY + EP + 26, TREBURI[k][0], font('gb', 20), CREM if al else CREM2, 'mm')
        ad, luna = om['evantai'][i]; f = font('g', 20); l_ = p.lat(ad, f); yy = EY + EP + 51           # ce aduce; luna: mâine obosit
        p.text(mx - (13 if luna else 0), yy, ad, f, VERDE, 'mm')
        if luna: p.pune(D.la('Art/Interfata/Iconite/Obosit.png', cutie=(22, 22)), mx + l_ / 2 + 5, yy, .5, .5)

def ecran(fis, teren, oameni, ales, n, sub='miercuri, 17 Brumărel', ploua=False, stins=False, deschis=False):
    p = scena(teren, [o['nume'] for o in oameni], ploua, stins, ales); titlu(p, sub)
    tava(p); M = MARE if len(oameni) < 5 else MIC
    tot = len(oameni) * M['w'] + (len(oameni) - 1) * M['gol']; x = X0 + (X1 - X0 - tot) / 2
    ord_ = [(x + i * (M['w'] + M['gol']), o) for i, o in enumerate(oameni)]
    for a, o in sorted(ord_, key=lambda q: q[1]['nume'] == ales):
        c = cartonas(p, a, M, o, o['nume'] == ales)
    noaptea(p, n)
    if deschis: evantai(p, c, next(o for o in oameni if o['nume'] == ales))
    p.im.convert('RGB').resize((W, H), Image.LANCZOS).save(AICI + '/' + fis + '.png'); print(fis)

def om(nume, v, vm, treaba, aduce=None, **k): return dict(nume=nume, v=v, vm=vm, treaba=treaba, aduce=aduce, **k)
FOC, SAC, STR, INI = 'Art/Interfata/Iconite/Foc.png', 'Art/Interfata/Iconite/Ratii.png', 'Art/Interfata/Tabara/Straja.png', 'Art/Interfata/Mici/Inima.png'
LUNI, FOC_STINS = 'Art/Interfata/Iconite/Obosit.png', '-' + FOC
MAINE = (LUNI, 'Mâine', ['Roderick, obosit'], False, LUNA)
EV = [('+1 braț', 0), ('atac 1%', 1), ('+3 viață', 0), ('mai puține rații', 0), ('monede, ierburi', 0)]
PATRU = [om('Vale', 18, 32, 'Odihna', '+3 viață'), om('Fratele Elian', 22, 26, 'Oblojirea', '+8 viață fiecăruia'),
         om('Finn', 18, 24, 'LaCeaun', 'mai puține rații', evantai=EV), om('Roderick', 30, 36, 'StrajaV', 'atac: doar 2%', obosit=True)]
NOAPTE = [(FOC, 'Focul arde', ['lemne', ('1', '0', CREM)]), (SAC, 'Cina', ['rații', ('19', '15', CREM)]),
          (STR, 'Straja', ['Roderick · atac 2%']), (INI, 'Viața', [('88', '118', VERDE), 'din 118']), MAINE]
def piese():
    """bucățile noi pentru Unity, la 2x; restul sunt cele din inventar_idei/D/piese"""
    o = AICI + '/piese/'; os.makedirs(o, exist_ok=True)
    rotund(330, CH, 12, ((24, 13, 8), (58, 35, 21)), .80, (112, 80, 45), 1.3).save(o + 'cartonas.png')
    rotund(330, CH, 12, ((40, 23, 13), (112, 74, 42)), .96, (255, 214, 130), 3).save(o + 'cartonas_ales.png')
    rotund(330, CH, 12, ((24, 13, 8), (58, 35, 21)), .80, (150, 62, 42), 1.8).save(o + 'cartonas_flamand.png')
    rotund(EW * 5 + 24, EH, 12, ((26, 14, 8), (74, 46, 27)), .97, (206, 158, 84), 1.6).save(o + 'evantai.png')
    rotund(EW - 6, EH - 12, 9, ((60, 36, 19), (146, 100, 56)), 1, (255, 214, 130), 2.5).save(o + 'treaba_aleasa.png')
    rotund(240, 32, 7, ((74, 20, 12), (122, 36, 22)), 1, (226, 132, 92), 1.4).save(o + 'panglica_flamand.png')
    q = D.Panza(Image.new('RGBA', (W * S, 200))); unghi(q, 40, 40, 1, 30, (255, 226, 150)); q.im.crop((s(16), s(12), s(64), s(68))).save(o + 'sageata.png')
    foc_stins(D.la(FOC, cutie=(64, 64))).save(o + 'foc_stins.png')
    for n, (id_, dos) in T.OAMENI.items():        # lumina fiecăruia, pe forma lui, albă (culoarea se dă din cod); marginea de 64 px în jurul imaginii de 1024x512
        for st in ('sta', 'sta_ploaie'):
            a = np.pad(T.mic(f'{dos}/{T.STARI[st]}.png', 1024, 512)[..., 3], 64); g = lumina_om(a, 1024 / next((l[3] for l in LOC['camp'] if l[0] == n), 400))
            Image.fromarray(np.dstack([np.full(a.shape + (3,), 255, np.uint8), (g * 255).astype(np.uint8)]), 'RGBA').save(f'{o}lumina_{id_}_{st}.png')
    print('piese')

ECRANE = {
    'piese': piese,
    'ecran': lambda: ecran('ecran', 'camp', PATRU, 'Finn', NOAPTE),
    'evantai': lambda: ecran('evantai', 'camp', PATRU, 'Finn', NOAPTE, deschis=True),
    'sase': lambda: ecran('sase', 'camp', [om('Vale', 18, 32, 'Odihna', '+3 viață'), om('Fratele Elian', 22, 26, 'Oblojirea', '+8 viață fiecăruia'),
        om('Finn', 18, 24, 'LaCeaun', 'mai puține rații', evantai=EV), om('Kaia și Ember', 31, 40, 'Vanatoarea', '+1–3 rații'),
        om('Roderick', 30, 36, 'StrajaV', 'atac: doar 2%', obosit=True), om('Bram', 29, 38, 'Nicovala', 'armuri întregi')], 'Finn',
        [(FOC, 'Focul arde', ['lemne', ('1', '0', CREM)]), (SAC, 'Cina', ['rații', ('19', '16–18', CREM)]),
         (STR, 'Straja', ['Roderick · atac 2%']), (INI, 'Viața', [('148', '191', VERDE), 'din 196']), MAINE]),
    'grea': lambda: ecran('grea', 'camp', [om('Vale', 18, 32, 'Odihna', 'fără foc: doar +1 viață', stins=True), om('Fratele Elian', 22, 26, 'Oblojirea', 'fără foc: +6 fiecăruia', stins=True),
        om('Finn', 18, 24, 'Iscoada', 'monede, ierburi sau vești', flamand=True), om('Roderick', 30, 36, 'StrajaV', 'atac: 3%', obosit=True, flamand=True, stins=True)], 'Finn',
        [(FOC_STINS, 'Focul', ['nu arde: lemne 0'], True), (SAC, 'Cina', ['2 rații pentru 4 oameni'], True),
         (STR, 'Straja', ['Roderick · atac 3%']), (INI, 'Viața', [('88', '105', VERDE), 'din 118']), MAINE], sub='miercuri, 17 Brumărel · plouă', ploua=True, stins=True),
}
if __name__ == '__main__':
    for e in sys.argv[1:] or ECRANE: ECRANE[e]()
