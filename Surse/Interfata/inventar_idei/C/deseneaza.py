# -*- coding: utf-8 -*-
"""Ideea C, „Catifea și aur”: desenează ecran.png, magazin.png, sase.png (1920x1080, lucrate la dublu).
Rulare: <python cu PIL, numpy, cv2> -I -X utf8 deseneaza.py [ecran|magazin|sase]
        ... deseneaza.py proba <folder>   (fiecare om ales, ca să se vadă că încape între inele)
Toate locurile sunt în pixeli de 1920x1080 (ca în Canvas), la început de fiecare parte."""
import os, sys
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter

AICI = os.path.dirname(os.path.abspath(__file__))
P = os.path.abspath(os.path.join(AICI, '..', '..', '..', '..'))
A1 = os.path.join(os.path.dirname(P), 'Fangs&Honor Visual Novel', 'Actul 1', 'Interfata')
ECH, UI, MER = P + '/Assets/Resources/Echipament/', P + '/Assets/Art/Interfata/', P + '/Assets/Resources/Merinde/'
K = 2
W, H = 1920 * K, 1080 * K

# ---------- culorile ----------
AUR, AUR_STINS, AUR_VIU = (214, 173, 98), (158, 128, 80), (255, 219, 140)
CREM, CREM_STINS = (243, 230, 202), (186, 178, 166)
CERNEALA, CERNEALA2 = (52, 30, 14), (96, 62, 32)
VIATA = (188, 38, 34)

# ---------- literele ----------
_f = {}
def font(fel, px):
    k = (fel, px)
    if k not in _f:
        _f[k] = ImageFont.truetype({'b': 'georgiab.ttf', 'n': 'georgia.ttf', 'i': 'georgiai.ttf'}[fel], int(round(px * K)))
    return _f[k]

class Ecran:
    def __init__(s, fundal):
        s.im = fundal.convert('RGBA')

    # --- text: (x, y) = punctul de sprijin, y pe linia de scris ---
    def text(s, x, y, t, px=22, fel='n', cul=CREM, a='l', umbra=True, d=0):
        f = font(fel, px)
        w = sum(f.getlength(c) for c in t) + d * K * (len(t) - 1) if d else f.getlength(t)
        X = x * K - (w if a == 'r' else w / 2 if a == 'm' else 0)
        def scrie(dr, dx, dy, c):
            if d:
                q = X
                for ch in t:
                    dr.text((q + dx, y * K + dy), ch, font=f, fill=c, anchor='ls'); q += f.getlength(ch) + d * K
            else: dr.text((X + dx, y * K + dy), t, font=f, fill=c, anchor='ls')
        if umbra:
            x0, y0 = int(X) - 16, int(y * K - px * K * 1.2) - 16
            st = Image.new('RGBA', (int(w) + 40, int(px * K * 1.7) + 40), (0, 0, 0, 0))
            dd = ImageDraw.Draw(st); X0, y1 = X, y
            f2 = f
            dd.text((X - x0 + 2, y * K - y0 + 4), t, font=f2, fill=(0, 0, 8, 210), anchor='ls') if not d else None
            st = st.filter(ImageFilter.GaussianBlur(4))
            s.lipeste(st, x0, y0)
        scrie(ImageDraw.Draw(s.im), 0, 0, cul + (255,))
        return w / K

    # --- majusculele mici ale jocului: Georgia Bold, prima literă mare, restul la 0,78 ---
    def titlu(s, x, y, t, px=44, cul=AUR_VIU, a='l'):
        buc = [(c.upper(), font('b', px if (c.isupper()) else px * .78)) for c in t]
        sp = px * .045 * K
        w = sum(f.getlength(c) + sp for c, f in buc) - sp
        X = x * K - (w if a == 'r' else w / 2 if a == 'm' else 0)
        h = int(px * K * 1.6)
        m = Image.new('L', (int(w) + 60, h), 0); dm = ImageDraw.Draw(m); q = 30; b = int(px * K * 1.2)
        for c, f in buc:
            dm.text((q, b), c, font=f, fill=255, anchor='ls'); q += f.getlength(c) + sp
        x0, y0 = int(X) - 30, int(y * K) - b
        um = Image.new('RGBA', m.size, (0, 0, 8, 0)); um.putalpha(m.point(lambda v: int(v * .85)))
        s.lipeste(um.filter(ImageFilter.GaussianBlur(5)), x0 + 2, y0 + 6)
        g = np.linspace(0, 1, h)[:, None, None]
        c0, c1 = np.array(cul, float), np.array(cul, float) * np.array([.86, .78, .62])
        t0 = np.clip((g - .3) / .5, 0, 1)
        col = np.repeat(c0 * (1 - t0) + c1 * t0, m.size[0], 1)
        o = Image.fromarray(col.astype('uint8'), 'RGB').convert('RGBA'); o.putalpha(m)
        s.lipeste(o, x0, y0)
        return w / K

    def lipeste(s, im, X, Y):   # X, Y în pixeli de lucru
        X, Y = int(round(X)), int(round(Y))
        l, t = max(0, -X), max(0, -Y)
        r, b = min(im.width, W - X), min(im.height, H - Y)
        if r <= l or b <= t: return
        s.im.alpha_composite(im.crop((l, t, r, b)), (X + l, Y + t))

    # --- o imagine întreagă, în mijlocul unui loc de w x h ---
    def pune(s, im, cx, cy, w, h, alfa=1., umbra=True, stins=0.):
        k = min(w * K / im.width, h * K / im.height)
        m = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
        if stins: m = stinge(m, stins)
        if alfa < 1: m.putalpha(m.getchannel('A').point(lambda v: int(v * alfa)))
        X, Y = cx * K - m.width / 2, cy * K - m.height / 2
        if umbra:
            pad = 40
            u = Image.new('RGBA', (m.width + 2 * pad, m.height + 2 * pad), (0, 0, 6, 0))
            a = Image.new('L', u.size, 0); a.paste(m.getchannel('A').point(lambda v: int(v * .8)), (pad, pad))
            u.putalpha(a.filter(ImageFilter.GaussianBlur(11)))
            s.lipeste(u, X - pad + 4, Y - pad + 15)
        s.lipeste(m, X, Y)
        return m.width / K, m.height / K

    def lumina(s, cx, cy, rx, ry, cul=(255, 206, 128), tarie=.2, putere=1.6):
        s.lipeste(pata(int(rx * K), int(ry * K), cul, tarie, putere), cx * K - int(rx * K), cy * K - int(ry * K))

    # --- linie subțire de aur, stinsă la capete ---
    def linie(s, x0, y0, x1, y1, tarie=.75, cap=.10, gros=1.5, cul=AUR):
        oriz = y0 == y1
        n = int(abs((x1 - x0) if oriz else (y1 - y0)) * K); g = max(2, int(round(gros * K)))
        t = np.linspace(0, 1, n); a = np.clip(np.minimum(t, 1 - t) / max(cap, 1e-6), 0, 1) * tarie if cap else np.full(n, tarie)
        ar = np.zeros((g, n, 4), 'uint8'); ar[..., :3] = cul; ar[..., 3] = (a * 255)[None]
        im = Image.fromarray(ar)
        if not oriz: im = im.transpose(Image.ROTATE_90)
        s.lipeste(im, x0 * K - (0 if oriz else g / 2), y0 * K - (g / 2 if oriz else 0))

    def romb(s, cx, cy, r, plin=True, cul=AUR_VIU, alfa=255, gros=1.6):
        q = 4; n = int((r + 4) * 2 * K)
        im = Image.new('RGBA', (n * q, n * q), cul + (0,)); d = ImageDraw.Draw(im); c = n * q / 2; R = r * K * q
        pct = [(c, c - R), (c + R * .82, c), (c, c + R), (c - R * .82, c)]
        if plin:
            d.polygon(pct, fill=cul + (alfa,))
            d.polygon([(c, c), pct[1], pct[2]], fill=tuple(int(v * .68) for v in cul) + (alfa,))
            d.polygon([(c, c), pct[2], pct[3]], fill=tuple(int(v * .84) for v in cul) + (alfa,))
        else: d.line(pct + [pct[0], pct[1]], fill=cul + (alfa,), width=int(gros * K * q), joint='curve')
        im = im.resize((n, n), Image.LANCZOS)
        s.lipeste(im, cx * K - n / 2, cy * K - n / 2)

    # --- inel de aur, cu patru romburi mici în cele patru vânturi ---
    def halou(s, cx, cy, r):   # lumina celui ales: se pune sub el, înaintea lui
        s.lumina(cx, cy, r * 1.6, r * 1.6, (255, 200, 105), .62, 1.3)

    def inel(s, cx, cy, r, ales=False, gros=2.4, romburi=True, tarie=1.):
        s.lipeste(inel_im(int(r * K), gros * K * (1.5 if ales else 1), ales, tarie), (cx - r - 6) * K, (cy - r - 6) * K)
        if romburi:
            for dx, dy in ((0, -1), (1, 0), (0, 1), (-1, 0)):
                s.romb(cx + dx * r, cy + dy * r, 7.5 if ales else 6, cul=AUR_VIU if ales else AUR)

    def disc(s, cx, cy, r, cul=(10, 14, 44), alfa=150):
        q = 2; n = int(r * 2 * K)
        im = Image.new('RGBA', (n * q, n * q), cul + (0,)); ImageDraw.Draw(im).ellipse((0, 0, n * q - 1, n * q - 1), fill=cul + (alfa,))
        s.lipeste(im.resize((n, n), Image.LANCZOS), (cx - r) * K, (cy - r) * K)

    # --- butonul: capete în vârf, ca rombul; plin = fapta cea mare ---
    def buton(s, cx, cy, w, h, t, px=24, plin=False, stins=False):
        q = 2; pad = 14; n, m = int((w + 2 * pad) * K), int((h + 2 * pad) * K)
        def forma(sub, fill=None, line=None, gros=0):
            im = Image.new('RGBA', (n * q, m * q), (line or fill)[:3] + (0,)); d = ImageDraw.Draw(im)
            z = K * q; x0, x1, y0, y1 = (pad + sub) * z, (pad + w - sub) * z, (pad + sub) * z, (pad + h - sub) * z; v = (h / 2 - sub) * .55 * z
            p = [(x0 + v, y0), (x1 - v, y0), (x1, (y0 + y1) / 2), (x1 - v, y1), (x0 + v, y1), (x0, (y0 + y1) / 2)]
            if fill: d.polygon(p, fill=fill)
            else: d.line(p + p[:2], fill=line, width=int(gros * z), joint='curve')
            return im.resize((n, m), Image.LANCZOS)
        X, Y = (cx - w / 2 - pad) * K, (cy - h / 2 - pad) * K
        if plin:
            u = forma(0, fill=(0, 0, 0, 150)).filter(ImageFilter.GaussianBlur(9)); s.lipeste(u, X, Y + 8)
            b = np.array(forma(0, fill=(24, 34, 96, 255))).astype(float)
            g = np.linspace(1.28, .62, m)[:, None, None]; b[..., :3] = np.clip(b[..., :3] * g, 0, 255)
            s.lipeste(Image.fromarray(b.astype('uint8')), X, Y)
        else: s.lipeste(forma(0, fill=(12, 17, 52, 150)), X, Y)
        s.lipeste(forma(0, line=(AUR_VIU if plin else AUR) + (255,), gros=2.2 if plin else 1.6), X, Y)
        if plin: s.lipeste(forma(5, line=AUR + (130,), gros=1), X, Y)
        s.text(cx, cy + px * .34, t, px, 'b', AUR_VIU if plin else CREM, 'm')

# ---------- bucăți făcute o dată ----------
_c = {}
def pata(rx, ry, cul, tarie, putere):
    k = (rx, ry, cul, tarie, putere)
    if k not in _c:
        y, x = np.mgrid[-ry:ry, -rx:rx]
        r = np.clip(1 - np.sqrt((x / rx) ** 2 + (y / ry) ** 2), 0, 1) ** putere
        a = r * tarie * 255 + (np.random.default_rng(3).random(r.shape) - .5) * (r > .004)
        o = np.zeros(r.shape + (4,), 'uint8'); o[..., :3] = cul; o[..., 3] = np.clip(a, 0, 255); _c[k] = Image.fromarray(o)
    return _c[k]

def inel_im(R, g, ales, tarie):
    k = ('inel', R, g, ales, tarie)
    if k not in _c:
        n = R + 6 * K; y, x = np.mgrid[-n:n, -n:n] + .5; r = np.hypot(x, y)
        a = np.clip(g / 2 + .7 - np.abs(r - R), 0, 1)
        a2 = np.clip(.5 * K + .5 - np.abs(r - R + 5.5 * K), 0, 1) * .55          # al doilea fir, dinăuntru
        l = .5 - .5 * (y * .8 + x * .45) / R; l = np.clip(l, 0, 1)[..., None]
        c = np.array([128, 92, 44.]) * (1 - l) + np.array([255, 226, 158.]) * l
        if ales: c = np.array([214, 164, 82.]) * (1 - l) + np.array([255, 240, 190.]) * l
        o = np.zeros(r.shape + (4,), 'uint8'); o[..., :3] = c; o[..., 3] = np.maximum(a, a2) * 255 * tarie; _c[k] = Image.fromarray(o)
    return _c[k]

def stinge(m, cat):
    a = np.array(m).astype(float); a[..., :3] = a[..., :3] * (1 - cat) + np.array([22, 28, 66.]) * cat
    return Image.fromarray(a.astype('uint8'))

def ia(cale, taie=True):
    im = Image.open(cale).convert('RGBA')
    if taie:
        b = im.getchannel('A').point(lambda v: 255 if v > 24 else 0).getbbox(); im = im.crop(b)
    return im

def fundal():
    """Catifeaua pictată; pata de lumină de pe jos urcă de la 951 la 848, ca sub picioare să încapă numerele."""
    cale = AICI + '/piese/fundal.png'
    a = cv2.resize(cv2.imread(AICI + '/piese/catifea.png'), (W, H), interpolation=cv2.INTER_CUBIC)
    y, x = np.mgrid[0:H, 0:W].astype('float32')
    nou, vechi = 848. * K, 951. * K
    src = np.where(y < nou, y * vechi / nou, vechi + (y - nou) * (H - vechi) / (H - nou)).astype('float32')
    marg = np.minimum(np.minimum(x, W - 1 - x), np.minimum(y, H - 1 - y)) / K
    t = np.clip((marg - 44) / 90, 0, 1); t = t * t * (3 - 2 * t)
    a = cv2.remap(a, x, (y + (src - y) * t).astype('float32'), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE).astype('float32')
    # unde pânza s-a întins mult, firul se netezește (altfel se văd dungi în picioare)
    yy = y / K; m = np.clip((yy - 870) / 50, 0, 1) * np.clip((1046 - yy) / 14, 0, 1) * np.clip((marg - 34) / 20, 0, 1)
    a = a * (1 - m[..., None]) + cv2.GaussianBlur(a, (0, 0), 9 * K) * m[..., None]
    fir = cv2.GaussianBlur(np.random.default_rng(5).normal(0, 1, a.shape[:2]).astype('float32'), (0, 0), 1.6 * K)
    a = a * (1 + .035 * (fir / fir.std() * m)[..., None])
    a = a * 1.0 + np.array([16, 7, 3], 'float32') * np.clip(1 - a.max(2, keepdims=True) / 120, 0, 1)   # albastrul, un pic mai deschis
    a += np.random.default_rng(1).normal(0, 1.1, a.shape[:2])[..., None]                          # fără dungi în întuneric
    a = np.clip(a, 0, 255).astype('uint8')
    cv2.imwrite(cale, cv2.resize(a, (1920, 1080), interpolation=cv2.INTER_AREA))
    return Image.fromarray(a[..., ::-1])

def pergament(w, h):
    """Foaia din meniul Actului 1, partea ei de jos, întoarsă și deasupra: colțuri curate la orice înălțime."""
    k = ('perg', w, h)
    if k not in _c:
        o = Image.open(A1 + '/Meniu/ui_meniu_principal_panou.png').convert('RGBA'); sc = w * K / o.width
        o = o.resize((w * K, round(o.height * sc)), Image.LANCZOS); a = np.array(o).astype('float32')
        a[..., :3] *= a[..., 3:] / 255
        hh, z = h * K, 30 * K; j = a[-(hh // 2 + z):]; s = j[::-1, ::-1]
        r = np.zeros((hh, w * K, 4), 'float32'); t = np.clip((np.arange(hh) - (hh // 2 - z)) / (2 * z), 0, 1)[:, None, None]
        S = np.zeros_like(r); S[:hh // 2 + z] = s; J = np.zeros_like(r); J[hh - hh // 2 - z:] = j
        r = S * (1 - t) + J * t; r[..., :3] = np.where(r[..., 3:] > 0, r[..., :3] * 255 / np.maximum(r[..., 3:], 1), 0)
        _c[k] = Image.fromarray(np.clip(r, 0, 255).astype('uint8'))
    return _c[k]

def brodata(nume):
    """Desenul abilității, tăiat de pe pergament și făcut aplicație de aur: trupul desenului e plin, tușul rămâne
    închis pe el (se citește ca o monedă bătută), iar razele și dârele sunt fir de aur."""
    k = ('brod', nume)
    if k not in _c:
        n = 432; E = lambda q: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (q, q))
        a = np.array(Image.open(UI + f'Abilitati/{nume}.png').convert('RGB').crop((42, 42, 470, 470)).resize((n, n), Image.LANCZOS)).astype('float32')
        g = a @ np.array([.3, .59, .11], 'float32'); alb = np.percentile(g, 72)
        y, x = np.mgrid[-1:1:n * 1j, -1:1:n * 1j]; marg = np.clip((1 - np.maximum(abs(x), abs(y))) / .10, 0, 1)
        tus = np.clip((alb * .80 - g) / 70, 0, 1) * marg; b = (tus > .45).astype('uint8')
        nr, l, st, _ = cv2.connectedComponentsWithStats(b, connectivity=8)       # petele hârtiei cad
        for i in range(1, nr):
            if st[i, 4] < 45 or (st[i, 0] + st[i, 2] < 60 and st[i, 1] + st[i, 3] < 40): b[l == i] = 0
        c = cv2.morphologyEx(cv2.copyMakeBorder(b, 30, 30, 30, 30, cv2.BORDER_CONSTANT), cv2.MORPH_CLOSE, E(13))
        f = c.copy(); cv2.floodFill(f, None, (0, 0), 1); c = cv2.morphologyEx(c | (1 - f), cv2.MORPH_OPEN, E(9))
        nr, l, st, _ = cv2.connectedComponentsWithStats(c)
        for i in range(1, nr):
            if st[i, 4] < 2500: c[l == i] = 0
        c = c[30:-30, 30:-30]; corp = np.clip(cv2.GaussianBlur(c.astype('float32'), (0, 0), 1.2), 0, 1)
        raze = cv2.dilate((tus * cv2.dilate(b, E(5))).astype('float32'), E(4)) * (1 - cv2.dilate(c, E(3)))
        t = np.clip((cv2.GaussianBlur(g, (0, 0), 1.3) - 45) / (alb * .92 - 45), 0, 1)[..., None]
        col = np.array([38, 24, 26.]) * (1 - t) + np.array([255, 220, 146.]) * t; w = (corp / np.maximum(corp + raze, 1e-3))[..., None]
        o = np.zeros((n, n, 4), 'uint8'); o[..., :3] = np.clip(col * w + np.array([240, 196, 116.]) * (1 - w), 0, 255)
        o[..., 3] = np.maximum(corp, raze) * np.sqrt(marg) * 255
        im = Image.fromarray(o); _c[k] = im; os.makedirs(AICI + '/piese/abilitati', exist_ok=True)
        im.resize((216, 216), Image.LANCZOS).save(AICI + f'/piese/abilitati/{nume}.png')
    return _c[k]

I = {
    'lemne': ECH + 'Lemne.png', 'paine': UI + 'Iteme/Paine.png', 'carne': MER + 'Carne.png', 'apa': MER + 'Apa.png',
    'potiune': UI + 'Iteme/PotiuneViata.png', 'pansament': UI + 'Iteme/Pansament.png', 'antidot': UI + 'Iteme/LeacOtrava.png',
    'ratii': ECH + 'Ratii.png', 'caciula': ECH + 'Caciula.png', 'mantie': ECH + 'Mantie.png', 'gambeson': ECH + 'Gambeson.png',
    'coif': ECH + 'Coif.png', 'sabie': UI + 'Iteme/Sabie.png', 'scut': ECH + 'Scut.png', 'vesta': ECH + 'Vesta.png',
    'pantaloni': ECH + 'PantaloniPanza.png', 'tocana': MER + 'Tocana.png', 'lapte': MER + 'Lapte.png', 'bere': MER + 'Bere.png',
    'vigoare': UI + 'Iteme/PotiuneVigoare.png', 'monede': UI + 'Iconite/Monede.png', 'inima': UI + 'Mici/Inima.png',
    'scutmic': UI + 'Mici/Scut.png', 'lacat': UI + 'Iconite/Lacat.png', 'zimbrac': UI + 'Iconite/Zimbrac.png', 'cal': UI + 'Iconite/Cal.png',
    'cap_gol': P + '/Assets/Resources/Actul1/ui_slot_cap.png',
}
def img(k):
    if k not in _c: _c[k] = ia(I[k])
    return _c[k]

# ================= PĂRȚILE ECRANULUI =================
OM_X = 550                     # mijlocul scenei (pata de lumină)
DR0, DR1 = 930, 1830           # partea dreaptă
OM_H, OM_L, JOS = 640, 404, 848  # omul: cât de înalt, cel mult cât de lat (cu mâinile), unde calcă
BX, BL = 1688, 284             # coloana rațiilor și a butoanelor: 1546–1830
T = 116                        # linia titlurilor

def fetele(e, oameni, ales=0, animale=False):
    """Medaliile din stânga: 3–6 oameni, unul sub altul, apoi cele două animale."""
    n = len(oameni); cx = 128
    pas, r = (158, 52) if n <= 4 else (124, 41)
    r_an = 27; y0 = 132 if n <= 4 else 112
    for i, (nume, f) in enumerate(oameni):
        cy = y0 + i * pas; al = i == ales; R = r + ((5 if n <= 4 else 3) if al else 0)
        if al: cy -= 3; e.halou(cx, cy, R)
        fata = Image.open(UI + f'Fete/{f}.png').convert('RGBA').resize((R * 2 * K, R * 2 * K), Image.LANCZOS)
        if not al: fata = stinge(fata, .14)
        y, x = np.mgrid[-R * K:R * K, -R * K:R * K] + .5; m = np.clip(R * K - 1 - np.hypot(x, y), 0, 1)
        fon = np.zeros(m.shape + (4,), 'uint8'); t = ((y / (R * K) + 1) / 2)[..., None]
        fon[..., :3] = np.array([54, 66, 128]) * (1 - t) + np.array([18, 22, 58]) * t; fon[..., 3] = 255
        fon = Image.fromarray(fon); fon.alpha_composite(fata); fon.putalpha(Image.fromarray((m * 255).astype('uint8')))
        e.lipeste(fon, (cx - R) * K, (cy - R) * K)
        e.inel(cx, cy, R, al, 3, romburi=al and n <= 4)     # la cinci-șase, vârfurile ar atinge numele de deasupra
        arc(e, cx, cy, R - 3.4, 1.)      # viața fiecăruia: firul roșu dinăuntru se scurtează când e rănit
        if al: e.romb(cx + R + 17, cy, 9)
        e.text(cx, cy + R + (27 if n <= 4 else 24), nume, 21 if n <= 4 else 20, 'b' if al else 'n', AUR_VIU if al else CREM, 'm')
    cy = 862 if n <= 4 else 880
    e.linie(cx - 60, cy - 48, cx + 60, cy - 48, .55, .3)
    for k, dx in (('zimbrac', -33), ('cal', 33)):
        e.disc(cx + dx, cy, r_an, alfa=190); e.pune(img(k), cx + dx, cy, 38, 40, .95 if animale else .7, False)
        e.inel(cx + dx, cy, r_an, False, 1.8, False, 1 if animale else .7)
        if not animale: e.disc(cx + dx + 20, cy + 19, 13, alfa=255); e.pune(img('lacat'), cx + dx + 20, cy + 18, 19, 21, 1, False)
    if animale: e.text(cx, cy + 53, 'Zimbrac · Cal', 20, 'n', CREM, 'm')
    else: e.text(cx, cy + 53, 'încă închise', 20, 'i', CREM_STINS, 'm')

def arc(e, cx, cy, r, cat):
    q = 2; n = int((r + 4) * K); y, x = np.mgrid[-n * q:n * q, -n * q:n * q] / q; d = np.hypot(x, y)
    a = np.clip(1.5 * K + .5 - np.abs(d - r * K), 0, 1) * (((np.arctan2(x, -y) / (2 * np.pi)) % 1) <= cat)
    o = np.zeros(d.shape + (4,), 'uint8'); o[..., :3] = (188, 40, 34); o[..., 3] = a * 255
    e.lipeste(Image.fromarray(o).resize((2 * n, 2 * n), Image.LANCZOS), cx * K - n, cy * K - n)

def omul(e, nume, apoza, locuri, viata, armura, nivel, abil, nou=None):
    """Omul ales, întreg, în lumină; cinci inele la înălțimea locului lor pe trup; dedesubt ce poate."""
    e.titlu(OM_X, T, nume, 52, a='m')
    o = ia(ECH + apoza); jos = JOS; h = min(OM_H, int(OM_L * o.height / o.width))
    e.lumina(OM_X, jos - 4, 150, 20, (0, 0, 10), .95, .9)
    k = h * K / o.height; m = o.resize((round(o.width * k), h * K), Image.LANCZOS)
    e.lipeste(m, OM_X * K - m.width / 2, (jos - h) * K)
    R = 58
    for (loc, k, x, y) in locuri:
        al = nou is not None and loc == nou[0]
        if al: e.halou(x, y, R)
        e.disc(x, y, R, alfa=165)
        e.lumina(x, y - 14, R - 4, R - 6, (255, 206, 128), .30, 1.2)
        if k: e.pune(img(k), x, y, 78, 78)
        elif al: e.pune(img(nou[1]), x, y, 76, 80, .42, False)
        else: e.pune(img('cap_gol'), x, y, 62, 66, .34, False)
        e.inel(x, y, R, al)
        e.text(x, y + R + 32, loc, 22, 'b' if al else 'n', AUR_VIU if al else CREM, 'm')
    # viața, armura, nivelul
    y = 906; x0 = 262
    e.pune(img('inima'), x0 + 15, y - 9, 31, 31)
    bara(e, x0 + 42, y - 15, 130, 11, viata[0] / viata[1])
    e.text(x0 + 186, y, f'{viata[0]} / {viata[1]}', 28, 'b')
    xs = 602
    e.pune(img('scutmic'), xs, y - 9, 29, 33)
    e.text(xs + 26, y, str(armura), 28, 'b')
    if nou:
        sageata(e, xs + 53, y - 9, 26); e.text(xs + 89, y, str(nou[2]), 28, 'b', AUR_VIU)
    for i in range(3):
        cx = 752 + i * 30
        e.romb(cx, y - 9, 12, i < nivel, AUR_VIU if i < nivel else AUR_STINS, gros=1.4)
    # abilitățile: cuvântul și cele patru, între aceleași margini ca rândul de sus (262–825)
    L = 84; pas = 100; x = 824 - L / 2 - 3 * pas; cy = 970
    e.text(262, cy + 7, 'Abilități', 22, 'n', CREM)
    for i, a in enumerate(abil):
        cx = x + i * pas; patrat(e, cx, cy, L); e.pune(brodata(a), cx, cy, L - 8, L - 8, 1, False)

def patrat(e, cx, cy, L):
    im = Image.new('RGBA', (L * K, L * K), (12, 17, 52, 150)); e.lipeste(im, (cx - L / 2) * K, (cy - L / 2) * K)
    a, b, c, d = cx - L / 2, cy - L / 2, cx + L / 2, cy + L / 2
    for q in ((a, b, c, b), (a, d, c, d), (a, b, a, d), (c, b, c, d)): e.linie(*q, .8, 0, 1.5)

def sageata(e, x, y, w, cul=AUR_VIU):
    e.linie(x, y, x + w - 5, y, 1, .0, 2, cul)
    q = 4; n = 16 * K; im = Image.new('RGBA', (n * q, n * q), cul + (0,)); z = K * q
    ImageDraw.Draw(im).polygon([(3 * z, 2 * z), (14 * z, 8 * z), (3 * z, 14 * z)], fill=cul + (255,))
    e.lipeste(im.resize((n, n), Image.LANCZOS), (x + w - 14) * K, (y - 8) * K)

def bara(e, x, y, w, h, cat):
    im = Image.new('RGBA', (w * K, h * K), (8, 8, 26, 230)); d = ImageDraw.Draw(im); L = int(w * K * cat)
    for j in range(h * K):
        t = j / (h * K); c = tuple(int(v * (1.25 - .7 * t)) for v in VIATA); d.line((0, j, L, j), fill=tuple(min(255, v) for v in c) + (255,))
    e.lipeste(im, x * K, y * K)
    for q in ((x, y, x + w, y), (x, y + h, x + w, y + h), (x, y, x, y + h), (x + w, y, x + w, y + h)): e.linie(*q, .85, 0, 1.2)

def lucru(e, k, nr, cx, cy, L):
    """Un lucru pe catifea: lumina de sus, umbra moale, numărul în colț."""
    e.lumina(cx, cy - L * .06, L * .5, L * .5, (255, 206, 128), .27, 1.15)
    e.pune(img(k), cx, cy - L * .01, L * .70, L * .70)
    if nr and nr > 1: e.text(cx + L / 2 - L * .085, cy + L / 2 - L * .095, str(nr), 28 if L > 120 else 25, 'b', CREM, 'r')

def grila(e, y, lucruri, col, rand, L, x0=DR0, x1=None, taieturi=()):
    x1 = x0 + col * L
    for i in range(rand + 1): e.linie(x0, y + i * L, x1, y + i * L, .72, .05)
    for j in range(col + 1): e.linie(x0 + j * L, y, x0 + j * L, y + rand * L, .72 , .05 if rand < 3 else .04)
    for i in range(rand + 1):
        for j in range(col + 1):
            if 0 < i < rand and 0 < j < col: e.romb(x0 + j * L, y + i * L, 5, cul=AUR)
    for i in range(rand * col):
        cx, cy = x0 + (i % col + .5) * L, y + (i // col + .5) * L
        if i < len(lucruri) and lucruri[i]: lucru(e, *lucruri[i], cx, cy, L)
        else: e.romb(cx, cy, 7, False, AUR_STINS, 150, 1.3)

def cap_dreapta(e, titlu, locuri, bani, poveste=True):
    w = e.titlu(DR0, T, titlu, 44)
    e.text(DR0 + w + 20, T, locuri, 25, 'n', CREM)
    wb = e.text(DR1, T, str(bani), 32, 'b', AUR_VIU, 'r')
    e.pune(img('monede'), DR1 - wb - 34, T - 12, 44, 36)
    if poveste:   # a doua pagină, pe același rând: un buton ca toate celelalte
        e.buton(DR1 - wb - 90 - 126, T - 11, 252, 46, 'Obiecte de poveste', 21)

def nepurtate(e, y, chei, ales=None):
    """Rândul liniștit: fără linii, doar lumina. Întoarce x-ul celui ales, pentru vârful foii."""
    w = e.titlu(DR0, y, 'Nepurtate', 31)
    e.text(DR0 + w + 16, y, 'nu țin loc în rucsac', 22, 'i', CREM_STINS)
    x_al = None; cy = y + (75 if y < 520 else 70)
    for i, k in enumerate(chei):
        cx = DR0 + (DR1 - DR0) / len(chei) * (i + .5); al = k == ales
        if al: e.halou(cx, cy, 56); e.disc(cx, cy, 56, alfa=130); e.lumina(cx, cy - 8, 54, 52, (255, 206, 128), .4, 1.1); e.inel(cx, cy, 56, True); x_al = cx
        else: e.lumina(cx, cy - 4, 62, 58, (255, 206, 128), .22, 1.2)
        e.pune(img(k), cx, cy, 98 if not al else 80, 94 if not al else 82)
    return x_al

CARD = (DR0 - 10, 672, 600, 330)      # foaia: x, y, lățime, înălțime

def foaia(e, k, nume, la_ce, urmare, fapta_scurta='', cumpara=None):
    x, y, w, h = CARD; p = pergament(w, h)
    u = Image.new('RGBA', (p.width + 160, p.height + 160), (0, 0, 4, 0)); a = Image.new('L', u.size, 0); a.paste(p.getchannel('A').point(lambda v: int(v * .75)), (80, 80))
    u.putalpha(a.filter(ImageFilter.GaussianBlur(22))); e.lipeste(u, x * K - 80, y * K - 80 + 20); e.lipeste(p, x * K, y * K)
    cy = y + h / 2 - (34 if cumpara else 2)
    e.lumina(x + 134, cy - 2, 108, 120, (255, 244, 212), .7, 1.1)
    e.pune(img(k), x + 134, cy, 176, 212 if not cumpara else 170)
    X = x + 256
    e.titlu_inchis(X, y + 76, nume)
    yy = y + 110
    for r in la_ce: e.text(X, yy, r, 22, 'i', CERNEALA2, umbra=False); yy += 28
    yy += 10
    for r in urmare: e.text(X, yy, r, 23, 'n', CERNEALA, umbra=False); yy += 30
    by = y + 252
    if cumpara:      # cât: sub lucru; fapta: la dreapta
        nr, fapta = cumpara
        semn(e, x + 80, by, '-'); e.text(x + 134, by + 11, str(nr), 34, 'b', CERNEALA, 'm', False); semn(e, x + 188, by, '+')
        e.buton(X + 143, by, 286, 56, fapta, 23, True)
    else: e.buton(X + 92, by, 184, 56, fapta_scurta, 26, True)

def _ti(s, x, y, t, px=34):
    q = x * K; d = ImageDraw.Draw(s.im)
    for c in t:
        f = font('b', px if c.isupper() else px * .78); d.text((q, y * K), c.upper(), font=f, fill=CERNEALA + (255,), anchor='ls'); q += f.getlength(c.upper()) + px * .04 * K
Ecran.titlu_inchis = _ti

def ratiile(e, sunt, pe_zi, ies):
    cx = BX
    e.lumina(cx, 716, 100, 80, (255, 206, 128), .3, 1.2)
    e.pune(img('ratii'), cx - 62, 722, 108, 94)
    e.text(cx + 6, 736, str(sunt), 46, 'b', AUR_VIU)
    w = font('b', 46).getlength(str(sunt)) / K
    e.text(cx + 6 + w + 10, 736, 'rații', 25, 'n', CREM)
    e.text(cx, 806, f'Grupul mănâncă {pe_zi} pe zi.', 22, 'n', CREM, 'm')
    e.text(cx, 836, f'Din merinde mai ies {ies}.', 22, 'n', CREM, 'm')
    e.buton(cx - BL / 2 + 64, 886, 128, 50, 'Fă rația', 21)            # 128 + 14 + 142 = 284, cât „Închide”
    e.buton(cx + BL / 2 - 71, 886, 142, 50, f'Toate ({ies})', 21)

def inchide(e, t='Închide'):
    e.linie(BX - 134, 926, BX + 134, 926, .45, .3)
    e.buton(BX, 971, BL, 58, t, 27)

LOCURI = [('Capul', None, 268, 206), ('Arma', 'sabie', 268, 444), ('Pantalonii', 'pantaloni', 268, 682),
          ('Haina', 'vesta', 832, 325), ('Mâna a doua', 'scut', 832, 563)]
VALE = dict(nume='Vale', apoza='ApozaVale.png', locuri=LOCURI, viata=(32, 32), armura=5, nivel=1,
            abil=['Impunsatura', 'LovituraScut', 'Garda', 'TaieturaLarga'], nou=('Capul', 'coif', 7))
PATRU = [('Vale', 'Vale'), ('Fratele Elian', 'Elian'), ('Finn', 'Finn'), ('Roderick', 'Roderick')]
RUCSAC = [('lemne', 2), ('paine', 6), ('carne', 2), ('apa', 4), ('potiune', 2), ('pansament', 3), ('antidot', 1), ('ratii', 2)]
NEP = ['caciula', 'mantie', 'gambeson', 'coif', 'sabie']

def coif(e):
    foaia(e, 'coif', 'Coif de fier', ['Coif deschis, cu apărătoare', 'de nas.'], ['Îl pui lui Vale: armura', 'crește de la 5 la 7.'], 'Pune-l')

def ecran():
    e = Ecran(fundal()); fetele(e, PATRU); omul(e, **VALE)
    cap_dreapta(e, 'Rucsac', '8 / 12 locuri', 30)
    grila(e, 150, RUCSAC, 6, 2, 150)
    nepurtate(e, 502, NEP, 'coif'); coif(e); ratiile(e, 2, 4, 4); inchide(e); return e

def sase():
    e = Ecran(fundal()); fetele(e, PATRU + [('Bram', 'Bram'), ('Kaia', 'Kaia')], animale=True); omul(e, **VALE)
    cap_dreapta(e, 'Rucsac', '18 / 24 de locuri', 42)
    # 24 de locuri: 12 pe jos, 6 la zimbrac, 6 la cal, în trei grămezi pe aceleași trei rânduri
    L = 102; g = 42
    rs = [('ratii', 10), ('ratii', 8), ('lemne', 10), ('lemne', 2), ('paine', 10), ('paine', 5), ('carne', 10), ('carne', 1), ('tocana', 2), ('apa', 10), ('apa', 10), ('apa', 5)]
    x = DR0
    for t, l, c in (('Pe jos', rs, 4), ('Zimbracul', [('lapte', 1), ('bere', 4), ('potiune', 2), ('pansament', 3), ('antidot', 1), ('vigoare', 2)], 2), ('Calul', [], 2)):
        e.text(x + c * L / 2, 160, t, 22, 'i', CREM_STINS, 'm'); grila(e, 172, l, c, 3, L, x); x += c * L + g
    nepurtate(e, 522, NEP, 'coif'); coif(e); ratiile(e, 18, 6, 28); inchide(e); return e

def magazin():
    e = Ecran(fundal())
    e.titlu(OM_X, T, 'Negustorul', 52, a='m')
    n = ia(P + '/Assets/Art/Dialog/Portrete/negustor_normal.png'); h = 590; sus = 134
    m = n.resize((round(n.width * h * K / n.height), h * K), Image.LANCZOS)
    a = np.array(m).astype(float); yy = np.arange(h * K)[:, None] / K + sus       # antebrațele intră în umbră, apoi se sting, deasupra inelelor
    u = np.clip((yy - 560) / 130, 0, 1)[..., None]; a[..., :3] = a[..., :3] * (1 - u) + np.array([9, 11, 34.]) * u
    a[..., 3] *= np.clip((sus + h - 6 - yy) / 70, 0, 1)
    e.lumina(OM_X, 742, 380, 120, (7, 9, 30), .95, .8)
    e.lipeste(Image.fromarray(a.astype('uint8')), OM_X * K - m.width / 2, sus * K)
    e.lumina(OM_X, 742, 380, 90, (7, 9, 30), .8, .8)
    marfa = [('paine', 'Pâine', 2), ('carne', 'Carne friptă', 3), ('apa', 'Apă', 1)]
    for i, (k, t, pret) in enumerate(marfa):
        cx, cy, R = OM_X + (i - 1) * 236, 806, 88; al = i == 0
        if al: e.halou(cx, cy, R)
        e.disc(cx, cy, R, alfa=205); e.lumina(cx, cy - 18, R - 4, R - 8, (255, 206, 128), .34, 1.2)
        e.pune(img(k), cx, cy, 122, 122); e.inel(cx, cy, R, al)
        e.text(cx, cy + R + 39, t, 27, 'b' if al else 'n', AUR_VIU if al else CREM, 'm')
        w = font('b', 30).getlength(str(pret)) / K
        e.pune(img('monede'), cx - w / 2 - 6, cy + R + 66, 38, 30); e.text(cx + 20, cy + R + 76, str(pret), 30, 'b', CREM)
    cap_dreapta(e, 'Rucsac', '8 / 12 locuri', 30, True)
    grila(e, 150, RUCSAC, 6, 2, 150); nepurtate(e, 502, NEP)
    foaia(e, 'paine', 'Pâine', ['Împreună cu apa, face o rație.'], ['În rucsac ai 6.', 'Îți rămân 24 de monede.'], cumpara=(3, 'Cumpără · 6 monede'))
    e.text(OM_X, 1018, 'Ca să vinzi, alegi un lucru din rucsac.', 22, 'i', CREM_STINS, 'm')
    ratiile(e, 2, 4, 4); inchide(e, 'Înapoi'); return e

def semn(e, cx, cy, t):
    e.romb(cx, cy, 25, True, (28, 38, 100)); e.romb(cx, cy, 25, False, AUR_VIU, gros=2)
    e.linie(cx - 7, cy, cx + 7, cy, 1, 0, 2.6, CREM)
    if t == '+': e.linie(cx, cy - 7, cx, cy + 7, 1, 0, 2.6, CREM)

def proba(unde):
    """Fiecare om ales, cu locurile și abilitățile lui: mâinile trebuie să stea în aer între inele."""
    sase_ = PATRU + [('Bram', 'Bram')]
    for i, (n, f, ab) in enumerate((('Fratele Elian', 'Elian', ['Elian_Vindecarea', 'Elian_ScutulDeLumina', 'Elian_RazeleArzatoare', 'Elian_LuminaOrbitoare']),
            ('Finn', 'Finn', ['Finn_CutiteleGemene', 'Finn_CutitulAruncat', 'Finn_CutitulOtravit', 'Finn_PasInUmbra']),
            ('Roderick', 'Roderick', ['Roderick_Lovitura', 'Roderick_Riposta', 'Roderick_Strapungere', 'Roderick_Strigat']),
            ('Bram', 'Bram', ['Bram_LovituraDeTopor', 'Bram_Despicatura', 'Bram_ManaDeFierar', 'Bram_Zidul'])), 1):
        e = Ecran(fundal()); fetele(e, sase_, i); omul(e, n, f'Apoza{f}.png', LOCURI, (24, 32), 5, 1, ab)
        e.im.convert('RGB').resize((1920, 1080), Image.LANCZOS).crop((0, 0, 920, 1080)).save(f'{unde}/proba_{f}.png')

if __name__ == '__main__':
    if sys.argv[1:2] == ['proba']: proba(sys.argv[2]); sys.exit()
    for n in (sys.argv[1:] or ['ecran', 'magazin', 'sase']):
        globals()[n]().im.convert('RGB').resize((1920, 1080), Image.LANCZOS).save(f'{AICI}/{n}.png'); print(n)
