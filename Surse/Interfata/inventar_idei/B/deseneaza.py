# Ideea B, "Paginile cartii": ecran.png, magazin.png, sase.png + piesele gata coapte din piese/.
# Rulare: <venv>/python.exe -I -X utf8 deseneaza.py [ecran] [magazin] [sase]
# Coordonatele sunt cele din joc (1920x1080); se deseneaza la dublu si se micsoreaza la sfarsit.
import os, sys, math
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops

AICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(AICI, "../../../..")).replace("\\", "/") + "/"
S = 2
W, H = 1920 * S, 1080 * S
CARTE = (58, 66, 1686, 1006)            # x, y, latime, inaltime

CERNEALA = (48, 29, 18)
STINS = (80, 49, 28)
CREM = (255, 240, 206)
ROSU = (142, 30, 26)
AUR = (238, 208, 138)
BLEU = (30, 42, 76)
VISIN = (118, 26, 34)
MARO = (74, 44, 27)

ECH, MER, ITE = R + "Assets/Resources/Echipament/", R + "Assets/Resources/Merinde/", R + "Assets/Art/Interfata/Iteme/"
ICO, FETE, ABI = R + "Assets/Art/Interfata/Iconite/", R + "Assets/Art/Interfata/Fete/", R + "Assets/Art/Interfata/Abilitati/"
A1 = R + "Assets/Resources/Actul1/"
LUCRU = dict(lemne=ECH + "Lemne", paine=ITE + "Paine", carne=MER + "Carne", apa=MER + "Apa", viata=ITE + "PotiuneViata",
             pansament=ITE + "Pansament", antidot=ITE + "LeacOtrava", ratii=ECH + "Ratii", tocana=MER + "Tocana",
             lapte=MER + "Lapte", bere=MER + "Bere", caciula=ECH + "Caciula", mantie=ECH + "Mantie",
             gambeson=ECH + "Gambeson", coif=ECH + "Coif", sabie=ITE + "Sabie", scut=ITE + "ScutLemn", vesta=ECH + "Vesta",
             pantaloni=ECH + "PantaloniPanza", monede=ICO + "Monede", lacat=ICO + "Lacat", cal=ICO + "Cal", zimbrac=ICO + "Zimbrac")

# ---------- litere
_f = {}
def lit(nume, px, gros=400):
    k = (nume, px, gros)
    if k not in _f:
        if nume.startswith("georgia"):
            _f[k] = ImageFont.truetype("C:/Windows/Fonts/" + nume + ".ttf", int(px * S))
        else:
            f = ImageFont.truetype(f"{R}Assets/Fonts/{nume}/{nume}.ttf", int(px * S))
            f.set_variation_by_axes([gros]); _f[k] = f
    return _f[k]
mana = lambda px, g=600: lit("Caveat", px, g)
titlu = lambda px: lit("DancingScript", px, 700)
cifre = lambda px: lit("georgiab", px)
def lat(t, f): return f.getlength(t) / S
def scrie(im, x, y, t, f, c=CERNEALA, anc="ls", halo=None):
    d = ImageDraw.Draw(im)
    if halo: d.text((x * S, y * S), t, font=f, fill=c, anchor=anc, stroke_width=int(3 * S), stroke_fill=halo)
    d.text((x * S, y * S), t, font=f, fill=c, anchor=anc)

# ---------- zgomot, cerneala, acuarela
def zgomot(w, h, scara, sam):
    r = np.random.default_rng(sam)
    g = r.random((max(2, int(h / scara) + 3), max(2, int(w / scara) + 3))).astype(np.float32)
    return cv2.resize(g, (w, h), interpolation=cv2.INTER_CUBIC)
def acuarela(w, h, c, sam, tarie=.34):
    """pata de acuarela: margini neregulate, pigment strans la margine"""
    w, h = int(w * S), int(h * S)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    e = 1 - np.sqrt(((xx - w / 2) / (w / 2)) ** 2 + ((yy - h / 2) / (h / 2)) ** 2)
    f = e + .30 * (zgomot(w, h, min(w, h) / 4, sam) - .5) + .16 * (zgomot(w, h, min(w, h) / 14, sam + 1) - .5)
    m = np.clip((f - .20) / (.03 + .16 * zgomot(w, h, min(w, h) / 3, sam + 7)), 0, 1)
    marg = np.exp(-((f - .235) / .028) ** 2)
    a = m * (tarie * (.55 + .75 * zgomot(w, h, min(w, h) / 3, sam + 2)) + 0.10 * marg)
    a *= .9 + .2 * zgomot(w, h, 3, sam + 3)
    o = np.zeros((h, w, 4), np.uint8); o[..., :3] = c; o[..., 3] = np.clip(a, 0, 1) * 255
    return Image.fromarray(o)
def linie(im, pct, gros=1.6, c=CERNEALA, a=215, sam=0, tremur=1.0, cap=0):
    """linie trasa cu mana prin punctele date"""
    r = np.random.default_rng(sam)
    P = []
    for (x0, y0), (x1, y1) in zip(pct[:-1], pct[1:]):
        n = max(2, int(math.hypot(x1 - x0, y1 - y0) / 2.5))
        P += [(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n) for i in range(n)]
    P.append(pct[-1]); n = len(P)
    if n < 2: return
    def nz(k): return np.interp(np.arange(n), np.linspace(0, n, max(3, n // k + 2)), r.random(max(3, n // k + 2)) - .5)
    dx, dy, gr = nz(22) * 2 * tremur, nz(22) * 2 * tremur, 1 + nz(14) * .6
    xs = [p[0] for p in P]; ys = [p[1] for p in P]
    m = 6; x0, y0 = min(xs) - m, min(ys) - m
    w, h = int((max(xs) - min(xs) + 2 * m) * S), int((max(ys) - min(ys) + 2 * m) * S)
    k = 3; M = Image.new("L", (w * k, h * k), 0); d = ImageDraw.Draw(M)                           # desenata de trei ori mai mare, ca marginea sa fie curata
    Q = [((x + dx[i] - x0) * S * k, (y + dy[i] - y0) * S * k) for i, (x, y) in enumerate(P)]
    for i in range(n - 1):
        g = max(1, gros * gr[i] * S * k); (ax, ay), (bx, by) = Q[i], Q[i + 1]; u = math.atan2(by - ay, bx - ax); sx, sy = -math.sin(u) * g / 2, math.cos(u) * g / 2
        d.polygon([(ax + sx, ay + sy), (bx + sx, by + sy), (bx - sx, by - sy), (ax - sx, ay - sy)], fill=a)
        d.ellipse([bx - g / 2 + 1, by - g / 2 + 1, bx + g / 2 - 1, by + g / 2 - 1], fill=a)
    im.paste(Image.new("RGB", (w, h), c), (int(x0 * S), int(y0 * S)), M.resize((w, h), Image.BOX))
def patrat(im, x, y, w, h, sam=0, gros=1.7, a=205, c=CERNEALA, d=5):
    linie(im, [(x - d, y), (x + w + d * .6, y)], gros, c, a, sam); linie(im, [(x + w, y - d * .7), (x + w, y + h + d)], gros, c, a, sam + 1)
    linie(im, [(x + w + d, y + h), (x - d * .7, y + h)], gros, c, a, sam + 2); linie(im, [(x, y + h + d * .6), (x, y - d)], gros, c, a, sam + 3)
def cerc(im, cx, cy, rx, ry, sam=0, gros=2.4, c=ROSU, a=225, ture=1.12, st=-2.2):
    r = np.random.default_rng(sam); n = 46
    P = []
    for i in range(int(n * ture) + 1):
        t = st + 2 * math.pi * i / n; k = 1 + .035 * (i / n - .5) + .008 * math.sin(3 * t + sam)
        P.append((cx + rx * k * math.cos(t), cy + ry * k * math.sin(t)))
    linie(im, P, gros, c, a, sam, .7)
def sageata(im, x0, y0, x1, y1, c=ROSU, gros=2.3, sam=0):
    linie(im, [(x0, y0), (x1, y1)], gros, c, 230, sam); u = math.atan2(y1 - y0, x1 - x0)
    for s in (2.55, -2.55): linie(im, [(x1, y1), (x1 + 10 * math.cos(u + s), y1 + 10 * math.sin(u + s))], gros, c, 230, sam + 1)

# ---------- imagini
_p = {}
def poza(nume):
    if nume not in _p:
        i = Image.open((LUCRU[nume] if nume in LUCRU else nume) + ".png").convert("RGBA")
        a = i.getchannel("A").point(lambda v: 255 if v > 20 else 0); _p[nume] = i.crop(a.getbbox())
    return _p[nume]
def incape(i, w, h):
    k = min(w * S / i.width, h * S / i.height)
    return i.resize((max(1, round(i.width * k)), max(1, round(i.height * k))), Image.LANCZOS)
def pune(im, i, cx, cy, umbra=0, alfa=1.0):
    x, y = round(cx * S - i.width / 2), round(cy * S - i.height / 2)
    if alfa < 1: i = i.copy(); i.putalpha(i.getchannel("A").point(lambda v: int(v * alfa)))
    if umbra:
        b = Image.new("L", (i.width + 60, i.height + 60), 0); b.paste(i.getchannel("A"), (30, 30))
        b = b.filter(ImageFilter.GaussianBlur(5 * S)).point(lambda v: int(v * umbra))
        im.paste(Image.new("RGB", b.size, (70, 38, 14)), (x - 30 + 2 * S, y - 30 + 5 * S), b)
    im.paste(i.convert("RGB"), (x, y), i.getchannel("A"))
def lucru(im, nume, cx, cy, w, h, umbra=.5): pune(im, incape(poza(nume), w, h), cx, cy, umbra)
def in_cerneala(i, tarie=1.5, prag=.06, marja=0.0):
    """din schita pe pergament ramane doar cerneala"""
    if marja: m = int(i.width * marja); i = i.crop((m, m, i.width - m, i.height - m))
    al = np.asarray(i.getchannel("A"), np.float32) / 255
    f = Image.new("RGB", i.size, (222, 178, 112)); f.paste(i.convert("RGB"), (0, 0), i.getchannel("A"))
    l = np.asarray(f.convert("L"), np.float32) / 255
    fund = cv2.GaussianBlur(cv2.dilate(l, np.ones((9, 9))), (0, 0), i.width / 14)
    a = np.clip((1 - l / np.maximum(fund, .05) - prag) * tarie, 0, 1) * np.clip(al * 1.2, 0, 1)
    o = np.zeros((*a.shape, 4), np.uint8); o[..., :3] = CERNEALA; o[..., 3] = a * 255
    return Image.fromarray(o)
def om_acuarela(nume, inalt):
    """omul in A-poza, spalat in hartia cartii: netezit, inmultit cu hartia, cu contur de penel"""
    i = poza(ECH + "Apoza" + nume); k = inalt * S / i.height
    i = i.resize((round(i.width * k), round(i.height * k)), Image.LANCZOS)
    m = 14 * S; F = Image.new("RGBA", (i.width + 2 * m, i.height + 2 * m), (0, 0, 0, 0)); F.paste(i, (m, m))
    a = np.asarray(F, np.float32); al = a[..., 3] / 255; rgb = a[..., :3]
    b = rgb * al[..., None] + 215 * (1 - al[..., None]); u = b.astype(np.uint8)
    for _ in range(2): u = cv2.bilateralFilter(u, 9, 34, 7)
    c = .45 * u.astype(np.float32) + .55 * b
    c = 255 * np.power(c / 255, .74)                                   # ridicat, ca vopseaua subtire
    c = 112 + (c - 112) * 1.24                                         # contrast
    g = c.mean(2, keepdims=True); c = np.clip(g + (c - g) * 1.20, 0, 255)   # culoare
    hart = np.array([243, 212, 158], np.float32)
    mul = c * (hart / 255) ** .42
    h, w = al.shape
    gran = .93 + .14 * zgomot(w, h, 5, 3) * .7 + .10 * (zgomot(w, h, 60, 4) - .5)
    mul = np.clip(mul * gran[..., None], 0, 255)
    contur = np.clip(cv2.GaussianBlur(cv2.dilate(al, np.ones((5, 5))) - cv2.erode(al, np.ones((3, 3))), (0, 0), .9), 0, 1)
    contur *= np.clip(.25 + 1.1 * zgomot(w, h, 26, 9), 0, .9)
    o = np.zeros((h, w, 4), np.uint8)
    o[..., :3] = mul * (1 - contur[..., None]) + np.array(CERNEALA) * contur[..., None]
    o[..., 3] = np.clip(np.maximum(al * .985, contur), 0, 1) * 255
    return Image.fromarray(o), m

# ---------- panza (tot ce se apasa e de panza)
def panza(w, h, c, forma="buton", sam=0, cusatura=True):
    """forma: buton | sus (panglica, crestata sus) | dreapta (panglica, crestata in dreapta)"""
    P = 4; w2, h2 = int(w * S), int(h * S)
    yy, xx = np.mgrid[0:h2, 0:w2].astype(np.float32)
    t = 1 + .055 * np.sin(xx * math.pi / 2.2) + .055 * np.sin(yy * math.pi / 2.2) + .11 * (zgomot(w2, h2, 2, sam) - .5)
    axa = np.arange(w2 if forma != "dreapta" else h2, dtype=np.float32) / S
    r = np.random.default_rng(sam + 5); f = 1 + .10 * np.sin(axa / (13 + 5 * r.random()) + 6 * r.random()) + .07 * np.sin(axa / 31 + 6 * r.random())
    t *= f[None, :] if forma != "dreapta" else f[:, None]
    t *= (1.13 - .24 * yy / h2) if forma == "buton" else 1.03
    col = np.clip(np.array(c, np.float32)[None, None] * t[..., None], 0, 255)
    M = Image.new("L", (w2, h2), 0); d = ImageDraw.Draw(M); n = 15 * S
    if forma == "buton":
        rz = np.random.default_rng(sam)
        def mal(x0, y0, x1, y1): return [(x0 + (x1 - x0) * k / 30 + rz.uniform(-.7, .7) * S, y0 + (y1 - y0) * k / 30 + rz.uniform(-.7, .7) * S) for k in range(30)]
        q = 2 * S; d.polygon(mal(q, q, w2 - q, q) + mal(w2 - q, q, w2 - q, h2 - q) + mal(w2 - q, h2 - q, q, h2 - q) + mal(q, h2 - q, q, q), fill=255)
        cus = [(7, 7), (w - 7, 7), (w - 7, h - 7), (7, h - 7), (7, 7)]
    elif forma == "sus":
        d.polygon([(2, 0), (w2 / 2, n), (w2 - 3, 0), (w2 - 1, h2), (0, h2)], fill=255)
        cus = [(7, h), (7, 13), (w / 2, 24), (w - 7, 13), (w - 7, h)]
    else:
        d.polygon([(0, 0), (w2, 2), (w2 - n, h2 / 2), (w2, h2 - 3), (0, h2 - 1)], fill=255)
        cus = [(0, 7), (w - 13, 7), (w - 24, h / 2), (w - 13, h - 7), (0, h - 7)]
    M = M.filter(ImageFilter.GaussianBlur(.8))
    m = np.asarray(M, np.float32) / 255; ad = cv2.GaussianBlur(m, (0, 0), 5 * S * .6)
    col *= (.62 + .38 * np.clip((ad - .45) / .45, 0, 1))[..., None]
    i = Image.fromarray(np.dstack([col, m * 255]).astype(np.uint8)); d = ImageDraw.Draw(i)
    if cusatura:
        for (x0, y0), (x1, y1) in zip(cus[:-1], cus[1:]):
            L = math.hypot(x1 - x0, y1 - y0); k = 0
            while k + 6 <= L:
                a, b = k / L, (k + 6) / L
                p = [((x0 + (x1 - x0) * q) * S, (y0 + (y1 - y0) * q) * S) for q in (a, b)]
                d.line([(p[0][0] + 1, p[0][1] + 2), (p[1][0] + 1, p[1][1] + 2)], fill=(20, 10, 10, 150), width=2)
                d.line(p, fill=(214, 172, 96, 255), width=3); k += 10
    return i
def buton(im, x, y, w, h, text, c=BLEU, px=24, sam=0):
    pune(im, panza(w, h, c, "buton", sam), x + w / 2, y + h / 2, .75)
    scrie(im, x + w / 2 + .5, y + h / 2 + px * .34 + 1.2, text, cifre(px), (18, 8, 10), "ms")
    scrie(im, x + w / 2, y + h / 2 + px * .34, text, cifre(px), (247, 226, 176), "ms")

def sul():
    """sulul cu pecete, scos de pe semnul bleumarin din Actul 1"""
    i = Image.open(A1 + "ui_inventar_semn.png").convert("RGBA").crop((82, 34, 252, 176)); a = np.asarray(i, np.float32)
    m = np.clip((np.maximum(a[..., 0], a[..., 1]) * 1.0 - a[..., 2] * .9 - 8) / 22, 0, 1)
    n, e, st, _ = cv2.connectedComponentsWithStats((m > .3).astype(np.uint8)); m *= e == 1 + np.argmax(st[1:, 4])
    o = np.dstack([a[..., :3], cv2.GaussianBlur(m, (0, 0), .7) * 255]).astype(np.uint8); i = Image.fromarray(o); return i.crop(i.getchannel("A").getbbox())

# ---------- fundalul: harta stearsa, cartea, panglicile
COAPTE = {}
def carte(panglici, dreapta):
    f = Image.open(R + "_teste/revizie/cap_dupa/tur1_06_harta.jpg").convert("RGB").filter(ImageFilter.GaussianBlur(10))
    a = np.asarray(f, np.float32); g = a.mean(2, keepdims=True); a = (g + (a - g) * .7) * np.array([.80, .72, .66])
    yy, xx = np.mgrid[0:1080, 0:1920]; v = 1 - .45 * np.clip(np.hypot((xx - 960) / 960, (yy - 540) / 540) - .55, 0, 1)
    im = Image.fromarray(np.clip(a * v[..., None], 0, 255).astype(np.uint8)).resize((W, H), Image.BICUBIC)
    x, y, w, h = [v * S for v in CARTE]
    b = Image.open(A1 + "Cartea.png").convert("RGBA").resize((w, h), Image.LANCZOS)
    n = np.asarray(b, np.float32).copy(); g = n[..., :3].mean(2, keepdims=True)
    n[..., :3] = np.clip((g + (n[..., :3] - g) * .84) * 1.025, 0, 255)                          # hartia putin mai linistita
    b = Image.fromarray(n.astype(np.uint8))
    s = Image.new("L", (W, H), 0); s.paste(b.getchannel("A"), (x, y + 10 * S)); s = s.filter(ImageFilter.GaussianBlur(22 * S)).point(lambda v: int(v * .8))
    im.paste((8, 4, 3), (0, 0), s); im.paste(b.convert("RGB"), (x, y), b.getchannel("A"))
    curat = im.copy()
    # foile (hartia) raman deasupra panglicilor
    lum = np.asarray(b.convert("L"), np.float32); lum = cv2.GaussianBlur(lum, (0, 0), 2.5)
    lum[: int(22 * S)] = 0; sus = np.argmax(lum > 118, axis=0).astype(np.float32) + 3 * S; sus = cv2.medianBlur(sus[None].astype(np.float32), 5)[0]
    sus = np.minimum(cv2.GaussianBlur(sus[None], (0, 0), 5 * S)[0], 52 * S)                       # marginea de sus a foii
    rx = (1662 - CARTE[0]) * S + 5 * S * (zgomot(h, 1, 60, 5)[0] - .5) + 3 * S * (zgomot(h, 1, 12, 6)[0] - .5)   # foaia de sub care ies cele din dreapta
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); dst = np.minimum(yy - sus[None], rx[:, None] - xx)
    fo = np.clip(dst / 2 + .5, 0, 1) * 255; um = np.clip(1 + dst / (15 * S), 0, 1) ** 2 * 150    # hartia, si umbra ei pe panglica
    K = Image.new("L", (W, H), 0); K.paste(Image.fromarray(fo.astype(np.uint8)), (x, y))
    U = Image.new("L", (W, H), 0); U.paste(Image.fromarray(um.astype(np.uint8)), (x, y)); inainte = im.copy()
    COAPTE.update(carte=b, foi=Image.fromarray(fo.astype(np.uint8)), umbra=Image.fromarray(um.astype(np.uint8)))
    for t, px, ales, sam in panglici:
        lw, sus = (186, 6) if ales else (172, 22)
        p = panza(lw, 112 - sus, VISIN if ales else BLEU, "sus", sam); pune(im, p, px, sus + (112 - sus) / 2, .85)
        c = (255, 233, 178) if ales else AUR
        scrie(im, px + .8, 68.5 + (0 if ales else 4), t, lit("Cinzel", 25 if ales else 23, 700 if ales else 600), (12, 8, 14), "ms")
        scrie(im, px, 67 + (0 if ales else 4), t, lit("Cinzel", 25 if ales else 23, 700 if ales else 600), c, "ms")
    for t, py, hh, c, ic, sam in dreapta:
        x0, x1 = 1640, 1902
        pune(im, panza(x1 - x0, hh, c, "dreapta", sam), (x0 + x1) / 2, py, .85)
        cx = 1774 if not ic else 1808
        if ic: pune(im, incape(sul(), 66, 60), 1705, py, .6)
        for q, r in enumerate(t):
            yy_ = py + (8.5 if len(t) == 1 else -5 + q * 25); f = cifre(28 if len(t) == 1 else 21)
            scrie(im, cx + .8, yy_ + 1.4, r, f, (14, 8, 8), "ms"); scrie(im, cx, yy_, r, f, (246, 224, 172), "ms")
    peste = ImageChops.difference(im, inainte).convert("L").point(lambda v: 255 if v > 0 else 0)
    im.paste((14, 7, 5), (0, 0), ImageChops.multiply(U, peste)); im.paste(curat, (0, 0), K)
    return im

# ---------- pagina din stanga: omul
def fata(im, cx, cy, r, nume, ales=False, viata=1.0, gros=2.0, sam=0):
    if ales: pune(im, acuarela(r * 3.3, r * 3.3, (176, 128, 60), 40, .42), cx, cy)
    i = Image.open(FETE + nume + ".png").convert("RGBA"); f = Image.new("RGBA", i.size, (232, 200, 148, 255)); f.alpha_composite(i)
    f = f.convert("RGB").resize((round(2 * r * S),) * 2, Image.LANCZOS)
    M = Image.new("L", (f.width * 2,) * 2, 0); ImageDraw.Draw(M).ellipse([2, 2, f.width * 2 - 3, f.width * 2 - 3], fill=255)
    im.paste(f, (round((cx - r) * S), round((cy - r) * S)), M.resize(f.size, Image.LANCZOS))
    cerc(im, cx, cy, r + 1, r + 1, sam + 3, 2.6 if ales else 1.8, CERNEALA, 235, 1.05)
    d = ImageDraw.Draw(im); q = r + 6                                                            # viata, ca o linie rosie de penel
    d.arc([(cx - q) * S, (cy - q) * S, (cx + q) * S, (cy + q) * S], -90, -90 + 360 * viata, fill=ROSU, width=int(3.4 * S))
def animal(im, cx, cy, r, nume, inchis):
    pune(im, incape(in_cerneala(poza(nume), 1.35, .02), r * 1.35, r * 1.35), cx, cy, 0, .5 if inchis else .95)
    cerc(im, cx, cy, r, r, 11, 1.5, CERNEALA, 130 if inchis else 220, 1.04)
    if inchis: lucru(im, "lacat", cx + r * .68, cy + r * .62, 24, 28, .5)
LOCURI = [("Capul", "cap", 0, 274), ("Arma", "arma", 0, 446), ("Pantalonii", "pantaloni", 0, 618), ("Haina", "haina", 1, 350), ("Mâna a doua", "scut", 1, 536)]
# capatul liniei pe fiecare om, in fractiuni din desenul lui (de la stanga, de sus)
PUNCTE = dict(Vale=dict(cap=(.42, .055), arma=(.065, .497), pantaloni=(.39, .70), haina=(.63, .30), scut=(.935, .497)),
              Elian=dict(cap=(.44, .04), arma=(.045, .468), pantaloni=(.36, .80), haina=(.66, .28), scut=(.955, .468)),
              Finn=dict(cap=(.42, .055), arma=(.065, .505), pantaloni=(.33, .70), haina=(.66, .28), scut=(.935, .505)),
              Roderick=dict(cap=(.44, .045), arma=(.055, .497), pantaloni=(.36, .73), haina=(.64, .28), scut=(.945, .497)),
              Bram=dict(cap=(.43, .045), arma=(.05, .50), pantaloni=(.35, .80), haina=(.64, .30), scut=(.95, .50)))
LINII = {}                                                             # coordonatele gata socotite, pentru piese/linii.json
OM_X, OM_JOS, OM_INALT, OM_LAT = 537, 826, 580, 396                    # mijlocul, talpile, inaltimea, cat poate fi de lat
PURTATE = dict(cap=(None, "nimic, încă"), arma=("sabie", "sabia"), pantaloni=("pantaloni", "de pânză"), haina=("vesta", "vestă de mistreț"), scut=("scut", "scut de lemn"))
def pagina_om(im, oameni, animale, inchise, tinta="cap", om="Vale", titlul=None):
    n = len(oameni); mic = n > 4; pas = 84 if mic else 108; x0 = 256 if mic else 272; cy = 166
    for k, (nume, sc, v) in enumerate(oameni):
        cx = x0 + k * pas; al = nume == om
        fata(im, cx, cy, (35 if mic else 40) if al else (31 if mic else 35), nume, al, v, sam=k)
        scrie(im, cx, 233, sc, mana(28 if al else 26, 700 if al else 600), CERNEALA if al else STINS, "ms")
        if al: q = lat(sc, mana(28, 700)) / 2 + 3; linie(im, [(cx - q, 240), (cx + q, 239)], 2.6, ROSU, 220, 5)
    xa = x0 + (n - 1) * pas + (90 if mic else 104); pa = 72 if mic else 78
    linie(im, [(xa - 45, 132), (xa - 45, 198)], 1.2, STINS, 140, 8)
    for k, (nume, sc) in enumerate(animale):
        animal(im, xa + k * pa, cy, 29 if mic else 30, nume, inchise)
        if not inchise: scrie(im, xa + k * pa, 233, sc, mana(26), STINS, "ms")
    if inchise: scrie(im, xa + pa / 2, 233, "încă închise", mana(26), STINS, "ms")
    # omul: intai hartia luminata si doua pete de culoare, apoi umbra, apoi el
    cx, picioare = OM_X, OM_JOS; o = poza(ECH + "Apoza" + om); inalt = min(OM_INALT, OM_LAT * o.height / o.width)
    pune(im, acuarela(500, 640, (132, 168, 206), 26, .42), cx, 548); pune(im, acuarela(470, 610, CREM, 47, .62), cx + 4, 540)
    pune(im, acuarela(330, 62, (60, 40, 28), 8, .55), cx + 14, picioare - 12)
    r = np.random.default_rng(2)
    for k in range(15):
        a = cx - 150 + k * 20 + r.uniform(-4, 4); linie(im, [(a, picioare + r.uniform(-1, 6)), (a + 44, picioare - 15 + r.uniform(-3, 3))], 1.1, CERNEALA, 105, k)
    des, m = om_acuarela(om, inalt); pune(im, des, cx, picioare - inalt / 2); A = np.asarray(des.getchannel("A"))
    lo = (des.width - 2 * m) / S; ox, oy = cx - lo / 2, picioare - inalt
    q = 102; d = ImageDraw.Draw(im)
    for t, cheie, dr, y in LOCURI:
        px, py = PUNCTE[om][cheie]; x = 742 if dr else 230; p, nota = PURTATE[cheie]
        tx, ty = ox + px * lo, oy + py * inalt; sx, sy = x - 3 if dr else x + q + 3, y + q / 2
        k = 0                                                          # pana unde e hartie: cerneala; peste om: crem, cu contur inchis
        while k < 1:
            ix, iy = int((sx + (tx - sx) * k - ox) * S) + m, int((sy + (ty - sy) * k - oy) * S) + m
            if 0 <= ix < A.shape[1] and 0 <= iy < A.shape[0] and A[iy, ix] > 128: break
            k += .004
        mx, my = sx + (tx - sx) * k, sy + (ty - sy) * k
        LINII.setdefault(om, {})[cheie] = dict(loc=[round(sx), round(sy)], marginea_omului=[round(mx, 1), round(my, 1)], cerc=[round(tx, 1), round(ty, 1)])
        linie(im, [(sx, sy), (mx, my)], 1.8, CERNEALA, 225, len(t), .5)
        d.line([(mx * S, my * S), (tx * S, ty * S)], fill=CERNEALA, width=round(5.4 * S)); d.line([(mx * S, my * S), (tx * S, ty * S)], fill=CREM, width=round(2.6 * S))
        for rr, cu in ((8, CERNEALA), (6.2, CREM), (3.2, CERNEALA)): d.ellipse([(tx - rr) * S, (ty - rr) * S, (tx + rr) * S, (ty + rr) * S], fill=cu)
        lumina(im, x, y, q, q)
        if cheie == tinta: patrat(im, x, y, q, q, y, 2.8, 230, ROSU)
        else: patrat(im, x, y, q, q, y)
        if p: lucru(im, p, x + q / 2, y + q / 2, 84, 86, .45)
        else: pune(im, incape(in_cerneala(poza(A1 + "ui_slot_cap"), 1.2, .02), 80, 84), x + q / 2, y + q / 2, 0, .55)
        scrie(im, x + q / 2, y + q + 27, t, mana(29, 700), CERNEALA, "ms")
        scrie(im, x + q / 2, y + q + 51, nota, mana(26), STINS, "ms")
    titlul = titlul or om; px = 58
    while lat(titlul, titlu(px)) > 156: px -= 2
    scrie(im, 793, 312, titlul, titlu(px), CERNEALA, "ms")
    # cat tine
    linie(im, [(228, 846), (872, 844)], 1.3, STINS, 150, 77)
    scrie(im, 230, 894, "Viață", mana(34, 700)); penel(im, 312, 883, 116, 20, 1.0); scrie(im, 440, 893, "32 / 32", cifre(27))
    scrie(im, 230, 953, "Armură", mana(34, 700)); scrie(im, 330, 951, "5", cifre(32))
    sageata(im, 360, 941, 392, 941, ROSU, 2.4, 3); scrie(im, 401, 953, "7", mana(40, 700), ROSU)
    for k in range(3): romb(im, 458 + k * 32, 941, 13, k < 1, k)
    tabel(im, 560, 862, 78, 74, 4, 1, [], 300, 0, 0)
    for k, a in enumerate(("Impunsatura", "LovituraScut", "Garda")):
        pune(im, incape(in_cerneala(Image.open(ABI + a + ".png").convert("RGBA"), 1.9, .22, .11), 66, 66), 599 + k * 78, 899)
    scrie(im, 716, 968, "abilitățile lui, în luptă", mana(28), STINS, "ms")
def lumina(im, x, y, w, h): pune(im, Image.new("RGBA", (int(w * S), int(h * S)), (253, 235, 196, 110)), x + w / 2, y + h / 2)
def penel(im, x, cy, w, h, plin):
    g = acuarela(w * 1.0, h, ROSU, 4, 1); w2, h2 = int(w * S), int(h * S)
    yy, xx = np.mgrid[0:h2, 0:w2].astype(np.float32)
    marg = (zgomot(w2, 1, 14, 6)[0] - .5) * 5 * S; dist = h2 / 2 - 3 * S - np.abs(yy - h2 / 2 + marg[None] * .4) + marg[None] * .3
    a = np.clip(dist / 2, 0, 1) * np.clip(xx / (3 * S), 0, 1) * np.clip((w2 * plin - xx - 6 * S * zgomot(w2, h2, 6, 7)) / 3, 0, 1)
    a *= .74 + .3 * zgomot(w2, h2, 26, 12) * (1 + .3 * (zgomot(w2, h2, 3, 5) - .5))
    o = np.zeros((h2, w2, 4), np.uint8); o[..., :3] = (156, 28, 24); o[..., 3] = np.clip(a, 0, 1) * 255
    pune(im, Image.fromarray(o), x + w / 2, cy)
    linie(im, [(x - 1, cy + h / 2), (x + w, cy + h / 2 - 1)], 1.2, CERNEALA, 170, 9)
def romb(im, cx, cy, r, plin, sam):
    if plin: ImageDraw.Draw(im).polygon([((cx + dx * r) * S, (cy + dy * r) * S) for dx, dy in ((0, -1), (1, 0), (0, 1), (-1, 0))], fill=(178, 122, 40))
    linie(im, [(cx, cy - r), (cx + r, cy), (cx, cy + r), (cx - r, cy), (cx, cy - r)], 1.8, CERNEALA, 225 if plin else 140, sam, .4)

# ---------- pagina din dreapta: rucsacul
DX, DL = 946, 632
def cap_rucsac(im, tinute, locuri, bani):
    scrie(im, DX, 176, "Rucsac", titlu(58))
    scrie(im, DX + 176, 175, f"{tinute} din {locuri} {'de ' if locuri >= 20 else ''}locuri", mana(32), STINS)
    scrie(im, DX + DL, 175, str(bani), cifre(33), CERNEALA, "rs"); lucru(im, "monede", DX + DL - lat(str(bani), cifre(33)) - 38, 162, 50, 42, .4)
def numar(im, x, y, n, px=36):
    if n: scrie(im, x, y, str(n), mana(px, 700), CERNEALA, "rs", (253, 234, 194))
def tabel(im, x, y, cw, ch, col, rand, lucruri, sam, dim, px):
    w, h = cw * col, ch * rand
    pune(im, Image.new("RGBA", (int(w * S), int(h * S)), (253, 235, 196, 100)), x + w / 2, y + h / 2)
    for r in range(rand + 1): linie(im, [(x - 6 - r % 2 * 3, y + r * ch), (x + w + 6, y + r * ch)], 1.8, CERNEALA, 200, sam + r, 1.1)
    for c in range(col + 1): linie(im, [(x + c * cw, y - 6 - c % 2 * 3), (x + c * cw, y + h + 6)], 1.8, CERNEALA, 200, sam + 20 + c, 1.1)
    for k, (nume, n) in enumerate(lucruri):
        cx, cy = x + (k % col + .5) * cw, y + (k // col + .5) * ch
        lucru(im, nume, cx, cy, dim, dim, .5); numar(im, cx + cw / 2 - 8, cy + ch / 2 - 9, n, px)
def nepurtate(im, y, h, eticheta_y, ales="coif"):
    scrie(im, DX, eticheta_y, "Haine și arme nepurtate", mana(30, 700))
    scrie(im, DX + lat("Haine și arme nepurtate", mana(30, 700)) + 14, eticheta_y, "nu țin loc", mana(28), STINS)
    L = ["caciula", "mantie", "gambeson", "coif", "sabie"]; pas = DL / 5
    linie(im, [(DX - 4, y + h + 5), (DX + DL + 4, y + h + 4)], 1.5, CERNEALA, 170, 61)
    for k, n in enumerate(L):
        cx = DX + pas * (k + .5); i = incape(poza(n), 100, h - 4)
        if n == ales: pune(im, acuarela(h * 1.5, h * 1.36, (214, 150, 62), 14, .42), cx, y + h / 2)
        pune(im, i, cx, y + h - i.height / S / 2, .5)
        if n == ales: cerc(im, cx, y + h / 2 + 1, h * .64, h * .60, 7, 2.8)
def ratii(im, y, gata, zi, ies):
    """y = linia de sus a randului"""
    x = DX; f, fb = mana(31), mana(31, 700)
    for t, g in ((f"Rații: {gata} gata.", fb), (f"  Mâncăm {zi} pe zi. Din merinde mai ies {ies}:", f)):
        scrie(im, x, y + 24, t, g, CERNEALA); x += lat(t, g)
    cy = y + 66; x = DX + 2; nr = mana(35, 700)                        # o mancare + o bautura = o ratie
    for nume, semn in ((("carne", "paine"), "+"), (("bere", "apa"), "="), (("ratii",), "")):
        scrie(im, x, cy + 11, "1", nr); x += lat("1", nr) + 6
        for j, e in enumerate(nume):                                   # doua lucruri suprapuse: orice mancare, orice bautura
            i = incape(poza(e), 47, 47 if len(nume) == 1 or j else 42); wi = i.width / S
            pune(im, i, x + wi / 2, cy - (3 if len(nume) > 1 and not j else 0), .4); x += wi * (.62 if len(nume) > 1 and not j else 1)
        x += 9
        if semn: scrie(im, x, cy + 11, semn, nr, STINS); x += lat(semn, nr) + 9
    buton(im, DX + DL - 292, cy - 26, 130, 52, "Fă rația", BLEU, 22, 31); buton(im, DX + DL - 152, cy - 26, 152, 52, f"Toate ({ies})", BLEU, 22, 32)

# ---------- biletul prins cu un ac: lucrul ales
def bilet(im, cx, cy, w, h, umple, unghi=1.6, coapte=None):
    m = 40; L = Image.new("RGBA", (int((w + 2 * m) * S), int((h + 2 * m) * S)), (0, 0, 0, 0))
    w2, h2 = int(w * S), int(h * S); r = np.random.default_rng(12)
    t = 1 + .05 * (zgomot(w2, h2, 90, 1) - .5) + .025 * (zgomot(w2, h2, 9, 2) - .5) + .035 * (zgomot(w2, h2, 2, 3) - .5)
    M = Image.new("L", (w2, h2), 0)
    def mal(a, b, k): return [(a[0] + (b[0] - a[0]) * i / k + r.uniform(0, 1) * 2.4 * S * (1 if a[0] == 0 == b[0] else -1 if a[0] == b[0] else r.choice([-.3, .3])),
                               a[1] + (b[1] - a[1]) * i / k + r.uniform(0, 1) * 2.4 * S * (1 if a[1] == 0 == b[1] else -1 if a[1] == b[1] else 0)) for i in range(k)]
    ImageDraw.Draw(M).polygon(mal((0, 0), (w2, 0), 70) + mal((w2, 0), (w2, h2), 30) + mal((w2, h2), (0, h2), 70) + mal((0, h2), (0, 0), 30), fill=255)
    M = M.filter(ImageFilter.GaussianBlur(1)); a = np.asarray(M, np.float32) / 255
    marg = np.clip((cv2.GaussianBlur(a, (0, 0), 7 * S) - .5) / .4, 0, 1)
    col = np.array([252, 231, 196], np.float32) * t[..., None] * (np.array([.86, .78, .64]) + np.array([.14, .22, .36]) * marg[..., None])
    p = Image.fromarray(np.dstack([np.clip(col, 0, 255), a * 255]).astype(np.uint8))
    sh = Image.new("L", L.size, 0); sh.paste(M, (int(m * S), int((m + 7) * S))); sh = sh.filter(ImageFilter.GaussianBlur(9 * S)).point(lambda v: int(v * .55))
    L.paste((52, 26, 8, 255), (0, 0), sh); L.alpha_composite(p, (int(m * S), int(m * S)))
    if coapte is not None: coapte["bilet"] = L.copy()
    A = L.getchannel("A"); C = L.convert("RGB"); umple(C, m, m, w, h); L = C.convert("RGBA"); L.putalpha(A)
    L = L.rotate(unghi, Image.BICUBIC, expand=True); pune(im, L, cx, cy)
    # acul: gamalie de ceara rosie
    ax, ay = cx - 156, cy - h / 2 + 20; R0 = 11; g = Image.new("RGBA", (60 * S, 60 * S), (0, 0, 0, 0)); c0 = 30 * S
    s = Image.new("L", g.size, 0); ImageDraw.Draw(s).ellipse([c0 - 6 * S, c0 - 2 * S, c0 + 18 * S, c0 + 17 * S], fill=150); s = s.filter(ImageFilter.GaussianBlur(4 * S)); g.paste((40, 18, 8, 255), (0, 0), s)
    yy, xx = np.mgrid[0:60 * S, 0:60 * S].astype(np.float32); u, v = (xx - c0) / (R0 * S), (yy - c0) / (R0 * S); z = np.sqrt(np.clip(1 - u * u - v * v, 0, 1))
    l = np.clip(-.45 * u - .6 * v + .66 * z, 0, 1); o = np.array([176, 34, 30]) * (.38 + .8 * l[..., None]) + 215 * np.clip(l[..., None] - .90, 0, 1) * 8
    al = np.clip((1 - np.hypot(u, v)) * R0 * S, 0, 1) * 255; g.alpha_composite(Image.fromarray(np.dstack([np.clip(o, 0, 255), al]).astype(np.uint8)))
    if coapte is not None: coapte["ac"] = g
    pune(im, g, ax, ay)
def b_coif(c, x, y, w, h):
    lucru(c, "coif", x + 86, y + h / 2 + 2, 118, h - 56, .5); tx = x + 170
    scrie(c, tx, y + 56, "Coif de fier", titlu(42)); scrie(c, tx + lat("Coif de fier", titlu(42)) + 18, y + 55, "+2 armură", mana(29), STINS); scrie(c, tx, y + 89, "Coif deschis, cu apărătoare de nas.", mana(28), STINS)
    f, b, yy = lit("georgia", 23), cifre(25), y + 130
    scrie(c, tx, yy, "Îl pui lui Vale: armura crește", f)
    k = tx
    for t, g, cu in (("de la ", f, CERNEALA), ("5", b, CERNEALA), (" la ", f, CERNEALA), ("7", b, ROSU), (".", f, CERNEALA)): scrie(c, k, yy + 32, t, g, cu); k += lat(t, g)
    buton(c, x + w - 186, y + h - 78, 160, 56, "Pune-l", VISIN, 28, 41)
def b_paine(c, x, y, w, h):
    lucru(c, "paine", x + 92, y + 92, 132, 124, .5); tx = x + 180
    scrie(c, tx, y + 58, "Pâine", titlu(44)); scrie(c, tx + lat("Pâine", titlu(44)) + 16, y + 57, "2 monede bucata", mana(29), STINS)
    f = lit("georgia", 23); scrie(c, tx, y + 98, "În rucsac ai 6. Mai încap 4 pe", f); scrie(c, tx, y + 128, "același loc.", f)
    by = y + h - 82
    buton(c, x + 30, by, 58, 58, "−", BLEU, 32, 51); scrie(c, x + 119, by + 41, "3", cifre(38), CERNEALA, "ms"); buton(c, x + 150, by, 58, 58, "+", BLEU, 32, 52)
    buton(c, x + w - 346, by, 318, 58, "Cumpără · 6 monede", VISIN, 25, 53)

# ---------- negustorul, in locul omului
def pagina_negustor(im):
    p = Image.open(R + "Assets/Art/Dialog/Portrete/negustor_normal.png").convert("RGBA"); p = p.crop(p.getchannel("A").getbbox())
    i = incape(p, 372, 999); a = np.asarray(i, np.float32).copy(); a[..., :3] = 255 * np.power(a[..., :3] / 255, .84) * np.array([.99, .95, .88])
    w, h = 440 * S, 284 * S; T = Image.new("RGBA", (w, h), (0, 0, 0, 0))                          # pata si omul, taiate de aceeasi margine de penel
    T.alpha_composite(acuarela(430, 400, (132, 168, 206), 24, .46), (4 * S, -0)); T.alpha_composite(Image.fromarray(a.astype(np.uint8)), ((w - i.width) // 2, 14 * S))
    a = np.asarray(T, np.float32).copy(); yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); u = (xx - w / 2) / (w / 2)
    marg = h - 26 * S - 52 * S * np.abs(u) ** 2.2 + 26 * S * (zgomot(w, 1, 70 * S, 31)[0] - .5) + 6 * S * (zgomot(w, 1, 16 * S, 32)[0] - .5)
    dist = marg - yy + 5 * S * (zgomot(w, h, 12 * S, 33) - .5)
    a[..., 3] *= np.clip(dist / 3 + .5, 0, 1); a[..., :3] *= (1 - .30 * np.exp(-(np.maximum(dist, 0) / (3.2 * S)) ** 2))[..., None]
    pune(im, Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)), 378, 120 + 142)
    scrie(im, 590, 268, "Negustorul", titlu(62)); scrie(im, 592, 314, "Ce vinde azi, bucata:", mana(32), STINS)
    linie(im, [(226, 402), (872, 400)], 1.4, STINS, 160, 70)
    for k, (n, t, pret, sc) in enumerate((("paine", "Pâine", 2, "monede"), ("carne", "Carne friptă", 3, "monede"), ("apa", "Apă", 1, "monedă"))):
        y = 498 + k * 183
        if k == 0: pune(im, acuarela(250, 220, (214, 150, 62), 15, .42), 318, y)
        lucru(im, n, 318, y, 150, 142, .5)
        if k == 0: cerc(im, 318, y, 98, 84, 7, 3.0)
        scrie(im, 440, y + 14, t, titlu(44)); x = 440 + lat(t, titlu(44)) + 18
        d = ImageDraw.Draw(im)
        for e in range(706, int(x), -12): d.ellipse([(e - 1.6) * S, (y + 11.4) * S, (e + 1.6) * S, (y + 14.6) * S], fill=STINS)
        lucru(im, "monede", 748, y + 2, 58, 46, .4); scrie(im, 790, y + 15, str(pret), cifre(40))
        if k < 2: linie(im, [(226, y + 92), (872, y + 91)], 1.1, STINS, 110, 71 + k)
    scrie(im, 549, 972, "Ce vreau să-i vând aleg din rucsac.", mana(28), STINS, "ms")

# ---------- ecranele
PANGL = [("Grup", 330, 0, 1), ("Abilități", 530, 0, 2), ("Misiuni", 730, 0, 3), ("Jurnal", 1072, 0, 4), ("Rucsac", 1280, 1, 5)]
RUC = [("lemne", 2), ("paine", 6), ("carne", 2), ("apa", 4), ("viata", 2), ("pansament", 3), ("antidot", 1), ("ratii", 2)]
POV, INC = (("Obiecte", "de poveste"), 220, 92, BLEU, 1, 81), (("Închide",), 900, 72, MARO, 0, 82)
def dreapta_12(im):
    cap_rucsac(im, 8, 12, 30); tabel(im, DX, 204, DL / 6, 104, 6, 2, RUC, 200, 88, 36)
def ecran():
    im = carte(PANGL, [POV, INC])
    pagina_om(im, [("Vale", "Vale", 1), ("Elian", "Fratele Elian", 1), ("Finn", "Finn", 1), ("Roderick", "Roderick", 1)], [("zimbrac", ""), ("cal", "")], True)
    dreapta_12(im); nepurtate(im, 472, 92, 458); ratii(im, 592, 2, 4, 4); bilet(im, DX + DL / 2, 846, 612, 244, b_coif); return im
def magazin():
    im = carte([("Negustor", 330, 1, 6)], [((("Înapoi",)), 900, 72, MARO, 0, 82)])
    pagina_negustor(im); dreapta_12(im); nepurtate(im, 472, 92, 458, None); ratii(im, 592, 2, 4, 4); bilet(im, DX + DL / 2, 846, 612, 244, b_paine); return im
def sase():
    im = carte(PANGL, [POV, INC])
    pagina_om(im, [(n, n, v) for n, v in (("Vale", 1), ("Elian", 1), ("Finn", 1), ("Roderick", 1), ("Bram", 1), ("Kaia", 1))], [("zimbrac", "Zimbrac"), ("cal", "Cal")], False)
    cap_rucsac(im, 18, 24, 42); c, h = 72, 69
    A = [("ratii", 10), ("ratii", 8), ("lemne", 10), ("lemne", 2), ("paine", 10), ("paine", 5), ("carne", 10), ("carne", 1), ("tocana", 2), ("apa", 10), ("apa", 10), ("apa", 5)]
    B = [("lapte", 1), ("bere", 4), ("viata", 2), ("pansament", 3), ("antidot", 1), ("lemne", 6)]
    for y, r, L, t, s in ((200, 2, A, "în rucsac", 200), (200 + 2 * h + 12, 1, B, "în desagii\nzimbracului", 240), (200 + 3 * h + 24, 1, [], "în desagii\ncalului", 270)):
        tabel(im, DX, y, c, h, 6, r, L, s, 58, 30); x = DX + 6 * c + 16; m = y + r * h / 2
        linie(im, [(x, y + 3), (x + 9, y + 10), (x + 9, m - 7), (x + 17, m), (x + 9, m + 7), (x + 9, y + r * h - 10), (x, y + r * h - 3)], 1.7, STINS, 200, s)
        q = t.split("\n"); 
        for k, l in enumerate(q): scrie(im, x + 26, m + 9 + (k - (len(q) - 1) / 2) * 27, l, mana(28), CERNEALA)
    nepurtate(im, 546, 70, 536); ratii(im, 636, 18, 6, 28); bilet(im, DX + DL / 2, 866, 612, 226, b_coif, 1.4); return im

def piese():
    P = AICI + "/piese/"
    k = lambda i, n: i.resize((i.width // 2, i.height // 2), Image.LANCZOS).save(P + n)
    for n in ("Vale", "Elian", "Finn", "Roderick", "Bram"): om_acuarela(n, min(OM_INALT, OM_LAT * poza(ECH + "Apoza" + n).height / poza(ECH + "Apoza" + n).width))[0].save(P + f"om_{n.lower()}.png")
    f = Image.new("RGB", (W, H), CREM)
    for n in PUNCTE: pagina_om(f, [(n, n, 1)], [], False, om=n)
    import json; json.dump(LINII, open(P + "linii.json", "w", encoding="utf8"), indent=1)
    f = carte([], []); bilet(f, 960, 540, 612, 244, lambda *a: None, 0, COAPTE); k(COAPTE["bilet"], "bilet.png"); k(COAPTE["ac"], "ac.png"); k(COAPTE["carte"], "carte.png")
    c = COAPTE["carte"].convert("RGB"); fo = np.asarray(COAPTE["foi"], np.float32) / 255; um = np.asarray(COAPTE["umbra"], np.float32) / 255 * (1 - fo)
    al = fo + um; o = np.dstack([(np.asarray(c, np.float32) * fo[..., None] + np.array([14, 7, 5]) * um[..., None]) / np.maximum(al, .01)[..., None], al * 255])
    o[..., 3] *= np.asarray(COAPTE["carte"].getchannel("A"), np.float32) / 255; o[140 * S:, : 1560 * S, 3] = 0; k(Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)), "foi_peste_panglici.png")
    k(acuarela(500, 640, (132, 168, 206), 26, .42), "pata_albastra.png"); k(acuarela(470, 610, CREM, 47, .62), "pata_crem.png"); k(acuarela(330, 62, (60, 40, 28), 8, .55), "umbra_picioare.png")
    k(acuarela(140, 126, (214, 150, 62), 14, .42), "pata_ales.png")
    k(panza(172, 90, BLEU, "sus", 1), "panglica.png"); k(panza(186, 106, VISIN, "sus", 5), "panglica_aleasa.png")
    k(panza(278, 92, BLEU, "dreapta", 81), "panglica_dreapta.png"); k(panza(278, 72, MARO, "dreapta", 82), "panglica_inchide.png")
    k(panza(160, 56, VISIN, "buton", 41), "buton_principal.png"); k(panza(146, 50, BLEU, "buton", 32), "buton.png")
    for a in ("Impunsatura", "LovituraScut", "Garda"): k(incape(in_cerneala(Image.open(ABI + a + ".png").convert("RGBA"), 1.9, .22, .11), 132, 132), f"abilitate_{a.lower()}.png")
    T = lambda w, h: Image.new("RGBA", (w * S, h * S), (0, 0, 0, 0))
    def dun(w, h, f, n):                                             # desen in cerneala, pe fond transparent
        a = Image.new("RGB", (w * S, h * S), (0, 0, 0)); b = Image.new("RGB", a.size, (255, 255, 255)); f(a); f(b)
        A, B = np.asarray(a, np.float32), np.asarray(b, np.float32); al = 1 - (B - A).mean(2) / 255
        o = np.zeros((*al.shape, 4), np.uint8); o[..., :3] = np.clip(A / np.maximum(al[..., None], .02), 0, 255); o[..., 3] = np.clip(al, 0, 1) * 255
        k(Image.fromarray(o), n)
    dun(128, 128, lambda i: patrat(i, 10, 10, 108, 108, 264), "loc_haina.png")
    dun(652, 228, lambda i: tabel(i, 10, 10, DL / 6, 104, 6, 2, [], 200, 88, 36), "tabel_12.png")
    dun(140, 130, lambda i: cerc(i, 70, 65, 59, 55, 7, 2.8), "cerc_ales.png")

if __name__ == "__main__":
    c = sys.argv[1:] or ["ecran", "magazin", "sase", "piese"]
    for n in c:
        if n == "piese": piese(); continue
        globals()[n]().resize((1920, 1080), Image.LANCZOS).save(AICI + f"/{n}.png")
