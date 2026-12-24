# Rucsacul desfacut (ideea A): deseneaza ecran.png, magazin.png, sase.png si piesele din piese/.
# Ruleaza cu Python-ul care are PIL, numpy si cv2:  python -I -X utf8 deseneaza.py
# Toate masurile sunt in pixeli de ecran 1920x1080; desenul se face de doua ori mai mare si se micsoreaza.
import os, math, sys
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops

AICI = os.path.dirname(os.path.abspath(__file__)).replace("\\", "/")
R = os.path.abspath(AICI + "/../../../..").replace("\\", "/") + "/"
V = "C:/Users/axise/Desktop/Fangs&Honor Visual Novel/Actul 1/Interfata/"
E = R + "Assets/Resources/Echipament/"; I = R + "Assets/Art/Interfata/"
S = 2; W, H = 1920 * S, 1080 * S
os.makedirs(AICI + "/piese", exist_ok=True)

CREM = (240, 224, 192); AUR = (236, 204, 134); STINS = (201, 178, 142)
CERNEALA = (52, 32, 18); CERNEALA2 = (92, 62, 38); VERDE = (44, 92, 44); VERDE2 = (150, 204, 124); ATA = (214, 176, 124)

def px(v): return int(round(v * S))
_f = {}
def font(nume, m):
    k = (nume, m)
    if k not in _f:
        cale = {"b": "C:/Windows/Fonts/georgiab.ttf", "r": "C:/Windows/Fonts/georgia.ttf", "i": "C:/Windows/Fonts/georgiai.ttf",
                "mana": R + "Assets/Fonts/Caveat/Caveat.ttf"}[nume]
        if not os.path.exists(cale):
            cale = R + "Assets/Fonts/Caveat.ttf"
        f = ImageFont.truetype(cale, px(m))
        if nume == "mana":
            try: f.set_variation_by_axes([600])
            except Exception: pass
        _f[k] = f
    return _f[k]

_im = {}
def poza(cale):
    if cale not in _im:
        im = Image.open(cale).convert("RGBA")
        b = im.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox()
        _im[cale] = im.crop(b) if b else im
    return _im[cale]

def incape(im, w, h):
    k = min(px(w) / im.width, px(h) / im.height)
    return im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)

def lumina(im, k, sat=1.0):
    a = np.asarray(im).astype(np.float32); g = a[..., :3].mean(-1, keepdims=True)
    a[..., :3] = np.clip((g + (a[..., :3] - g) * sat) * k, 0, 255)
    return Image.fromarray(a.astype(np.uint8), "RGBA")

def umbra(C, im, x, y, dx=3, dy=6, blur=7, a=.6):
    """umbra moale a unei poze asezate la (x, y), pixeli de desen"""
    m = px(blur) * 3
    s = Image.new("L", (im.width + 2 * m, im.height + 2 * m), 0); s.paste(im.getchannel("A"), (m, m))
    s = s.filter(ImageFilter.GaussianBlur(px(blur))).point(lambda v: int(v * a))
    n = Image.new("RGBA", s.size, (10, 5, 3, 255)); n.putalpha(s)
    C.alpha_composite2(n, x - m + px(dx), y - m + px(dy))

class Panza:
    def __init__(s, im): s.im = im
    def alpha_composite2(s, im, x, y):
        x, y = int(x), int(y); x0, y0 = max(0, x), max(0, y)
        c = im.crop((x0 - x, y0 - y, min(im.width, s.im.width - x), min(im.height, s.im.height - y)))
        if c.width > 0 and c.height > 0: s.im.alpha_composite(c, (x0, y0))
    def pune(s, im, x, y): s.alpha_composite2(im, x, y)

def rr(w, h, r, inset=0, jos=None):
    """masca unui dreptunghi rotunjit, neteda"""
    k = 4 if w * h < 500000 else 2
    m = Image.new("L", (w * k, h * k), 0)
    ImageDraw.Draw(m).rounded_rectangle((inset * k, inset * k, (w - inset) * k - 1, (h - inset) * k - 1), max(0, r - inset) * k, 255)
    return m.resize((w, h), Image.LANCZOS)

def pe_contur(w, h, r, inset, laturi="NESV"):
    """puncte de-a lungul unui dreptunghi rotunjit"""
    x0 = y0 = inset; x1, y1 = w - inset, h - inset; r = max(1, r - inset); P = []
    def lin(a, b):
        n = max(2, int(math.dist(a, b))); return [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
    def arc(cx, cy, a0, a1):
        n = max(3, int(r * abs(a1 - a0))); return [(cx + r * math.cos(a0 + (a1 - a0) * i / n), cy + r * math.sin(a0 + (a1 - a0) * i / n)) for i in range(n)]
    q = math.pi / 2
    V_ = arc(x0 + r, y1 - r, q, 2 * q) + lin((x0, y1 - r), (x0, y0 + r))
    if laturi == "U":   # stanga, jos, dreapta
        return lin((x0, y0), (x0, y1 - r)) + arc(x0 + r, y1 - r, 2 * q, q) + lin((x0 + r, y1), (x1 - r, y1)) + arc(x1 - r, y1 - r, q, 0) + lin((x1, y1 - r), (x1, y0))
    return arc(x0 + r, y0 + r, 2 * q, 3 * q) + lin((x0 + r, y0), (x1 - r, y0)) + arc(x1 - r, y0 + r, 3 * q, 4 * q) + lin((x1, y0 + r), (x1, y1 - r)) + arc(x1 - r, y1 - r, 0, q) + lin((x1 - r, y1), (x0 + r, y1)) + V_

def cusatura(im, P, pas=9.5, plin=5.8, gros=1.7, cul=ATA, a=235):
    """tighel: fiecare impunsatura are umbra ei"""
    L = [0]
    for i in range(1, len(P)): L.append(L[-1] + math.dist(P[i - 1], P[i]))
    L = np.array(L); X = np.array([p[0] for p in P]); Y = np.array([p[1] for p in P])
    n = max(1, round(L[-1] / px(pas))); p = L[-1] / n
    k = 2; st = Image.new("RGBA", (im.width * k, im.height * k), (0, 0, 0, 0)); d = ImageDraw.Draw(st)
    def pt(t): return float(np.interp(t, L, X)) * k, float(np.interp(t, L, Y)) * k
    for tur, (o, c, g) in enumerate((((1.1, 1.5), (12, 6, 3, 190 * a // 235), gros + 1.0), ((0, 0), cul + (a,), gros))):
        for i in range(n):
            t0 = i * p + (p - px(plin)) / 2; q = [pt(t0 + px(plin) * j / 4) for j in range(5)]
            q = [(x + px(o[0]) * k, y + px(o[1]) * k) for x, y in q]; w = max(1, round(g * S * k))
            d.line(q, fill=c, width=w, joint="curve")
            for e in (q[0], q[-1]): d.ellipse((e[0] - w / 2, e[1] - w / 2, e[0] + w / 2, e[1] + w / 2), fill=c)
    im.alpha_composite(st.resize(im.size, Image.LANCZOS))

# ---------------------------------------------------------------- fundalul
def fundal_piele():
    g = Image.open(AICI + "/piese/_fund_generat.png").convert("RGBA")
    a = np.asarray(g).astype(np.float32).copy()
    # punga de bani: scoasa de la marimea pictata si pusa mai mica, in colt (sub ea, piele din alta parte)
    x0, y0, x1, y1 = 1516, 752, 2003, 1098
    petic = a[y0 - 130:y1 - 130, 1000:1000 + (x1 - x0)][:, ::-1].copy()
    src = a[y0:y1, x0:x1].copy()
    def pana(w, h, f): 
        m = np.zeros((h, w), np.float32); m[f:h - f, f:w - f] = 1; return cv2.GaussianBlur(m, (0, 0), f / 2.4)[..., None]
    curat = a.copy(); lum = lambda z: z[..., :3].mean()
    zona = a[y0:y1, x0 - 330:x0 - 60, :3]; petic[..., :3] *= zona.mean((0, 1)) / petic[..., :3].mean((0, 1)) * .97
    m = pana(x1 - x0, y1 - y0, 9); curat[y0:y1, x0:x1] = petic * m + src * (1 - m)
    curat[..., 3] = a[..., 3]
    return curat, a

def punga(a):
    """punga, decupata de mana (contur + siret), ca piesa separata"""
    m = Image.new("L", (2048, 1152), 0); d = ImageDraw.Draw(m)
    d.polygon([(1712,960),(1722,925),(1745,880),(1741,845),(1760,815),(1795,795),(1845,780),(1890,790),(1925,812),(1950,845),(1960,890),(1975,915),(1988,965),(1982,1015),(1960,1050),(1920,1075),(1860,1088),(1800,1084),(1755,1060),(1722,1020)], fill=255)
    sir = [[(1750,872),(1722,880),(1705,900),(1690,935),(1650,955),(1605,975),(1580,1000),(1552,1018)], [(1735,890),(1715,915),(1700,950),(1685,1000),(1660,1022),(1625,1035),(1602,1053)]]
    for s in sir: d.line(s, fill=255, width=19, joint="curve")
    for c in ((1552,1016),(1602,1052)): d.ellipse((c[0]-15, c[1]-14, c[0]+15, c[1]+14), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(2.2)); b = a.copy(); b[..., 3] = np.asarray(m)
    return Image.fromarray(b.astype(np.uint8), "RGBA").crop((1530, 770, 1998, 1096))

def linisteste(a):
    """pielea din camp putin mai inchisa si mai putin portocalie, ca lucrurile sa straluceasca"""
    x = a[..., :3]; g = x.mean(-1, keepdims=True); piele = (x[..., :1] > x[..., 2:3] * 1.05).astype(np.float32)
    piele = cv2.GaussianBlur(piele[..., 0], (0, 0), 2)[..., None]
    y = (g + (x - g) * .84) * .97
    a[..., :3] = x * (1 - piele) + y * piele
    return a

FUND_CURAT, FUND_GEN = fundal_piele()
PUNGA = lumina(punga(linisteste(FUND_GEN.copy())), 1.12)
_fc = linisteste(FUND_CURAT)
BAZA = Image.fromarray(np.clip(_fc, 0, 255).astype(np.uint8), "RGBA")
PIELE = BAZA.crop((1000, 215, 1700, 505)).convert("RGB").resize((1400, 580), Image.LANCZOS)
CURELUSA = BAZA.crop((985, 553, 1700, 588)).convert("RGB").resize((1430, 70), Image.LANCZOS)
PANZA = BAZA.crop((250, 380, 700, 780)).convert("RGB").resize((900, 800), Image.LANCZOS)

def textura(sursa, w, h, k=1.0, cul=(1, 1, 1), sem=0):
    t = sursa
    while t.width < w or t.height < h:
        n = Image.new("RGB", (t.width * 2, t.height * 2)); f = t.transpose(Image.FLIP_LEFT_RIGHT)
        n.paste(t, (0, 0)); n.paste(f, (t.width, 0)); n.paste(t.transpose(Image.FLIP_TOP_BOTTOM), (0, t.height)); n.paste(f.transpose(Image.FLIP_TOP_BOTTOM), (t.width, t.height)); t = n
    rx = (sem * 137) % max(1, t.width - w + 1); ry = (sem * 89) % max(1, t.height - h + 1)
    a = np.asarray(t.crop((rx, ry, rx + w, ry + h))).astype(np.float32)
    m = cv2.GaussianBlur(a, (0, 0), 40); a = a - m + m.mean((0, 1))      # fara pete mari
    return np.clip(a * k * np.array(cul, np.float32), 0, 255)

def rgba(a, m): 
    return Image.fromarray(np.dstack([np.clip(a, 0, 255), np.asarray(m).astype(np.float32)]).astype(np.uint8), "RGBA")

def ecran_gol():
    j = Image.open(R + "_teste/revizie/cap_dupa/tur1_06_harta.jpg").convert("RGB").resize((W, H), Image.LANCZOS).filter(ImageFilter.GaussianBlur(px(7)))
    j = Image.fromarray((np.asarray(j).astype(np.float32) * .42).astype(np.uint8)).convert("RGBA")
    C = Panza(j); f = BAZA.resize((W, H), Image.LANCZOS)
    umbra(C, f, 0, 0, 0, 6, 9, .8); C.pune(f, 0, 0)
    # lumina molcoma peste piele: marginile raman in umbra
    yy, xx = np.mgrid[0:H // 8, 0:W // 8].astype(np.float32); d = np.hypot((xx / (W / 8) - .72) / .34, (yy / (H / 8) - .42) / .72)
    v = np.clip((d - .55) * .38, 0, .30); v[:, : int(W / 8 * .47)] = 0
    v = cv2.resize(cv2.GaussianBlur(v, (0, 0), 6), (W, H)); n = Image.new("RGBA", (W, H), (12, 6, 3, 255))
    n.putalpha(ImageChops.multiply(Image.fromarray((v * 255).astype(np.uint8)), f.getchannel("A"))); C.pune(n, 0, 0)
    return C

# ---------------------------------------------------------------- litere
def scrie(C, x, y, t, f, cul, anc="la", umb=True, a=170):
    d = ImageDraw.Draw(C.im)
    if umb:
        b = d.textbbox((px(x), px(y)), t, font=f, anchor=anc); m = px(8)
        s = Image.new("L", (int(b[2] - b[0]) + 2 * m, int(b[3] - b[1]) + 2 * m), 0)
        ImageDraw.Draw(s).text((px(x) - b[0] + m, px(y) - b[1] + m), t, font=f, fill=255, anchor=anc)
        s = s.filter(ImageFilter.GaussianBlur(px(1.6))).point(lambda v: min(255, int(v * 1.5)) * a // 255)
        n = Image.new("RGBA", s.size, (8, 4, 2, 255)); n.putalpha(s); C.pune(n, b[0] - m, b[1] - m + px(1.6))
    ImageDraw.Draw(C.im).text((px(x), px(y)), t, font=f, fill=cul, anchor=anc)

def latime(t, f): return f.getlength(t) / S

def randuri(t, f, w):
    out, r = [], ""
    for c in t.split():
        n = (r + " " + c).strip()
        if latime(n, f) > w and r: out.append(r); r = c
        else: r = n
    return out + [r]

# ---------------------------------------------------------------- piese desenate de cod
_bz = {}
def buzunar(w, h, buza, cul=(1.18, 1.12, 1.06), sem=0, ales=False, gol=False):
    """(spatele, fata): lucrul sta intre ele, cu poala varata in buzunar"""
    k = (w, h, buza, cul, sem, ales, gol)
    if k in _bz: return _bz[k]
    ww, hh, b, r = px(w), px(h), px(buza), px(15)
    t = textura(PIELE, ww, hh, 1.0, cul, sem); yy, xx = np.mgrid[0:hh, 0:ww].astype(np.float32)
    M = rr(ww, hh, r); m = np.asarray(M).astype(np.float32) / 255
    # muchia pielii: lumina sus-stanga, umbra jos-dreapta
    g = cv2.GaussianBlur(m, (0, 0), px(1.6)); gx = cv2.Sobel(g, cv2.CV_32F, 1, 0); gy = cv2.Sobel(g, cv2.CV_32F, 0, 1)
    rel = np.clip((gx * .5 + gy) * 1.5, -1, 1)[..., None]; petic = t * (1 + rel * (.30 if gol and not ales else .45))
    # gura buzunarului
    im_ = px(11); o = Image.new("L", (ww * 2, hh * 2), 0)
    ImageDraw.Draw(o).rounded_rectangle((im_ * 2, im_ * 2, (ww - im_) * 2, (hh + r) * 2), px(9) * 2, 255); o = np.asarray(o.resize((ww, hh), Image.LANCZOS)).astype(np.float32) / 255
    ad = cv2.GaussianBlur(o, (0, 0), px(9)); adc = np.clip((ad - .45) / .55, 0, 1)
    jos = np.clip(yy / hh, 0, 1)
    fund = t * ((.30 if not gol else .50) + (.30 if not gol else .24) * adc * (.55 + .6 * jos))[..., None]
    muc = np.clip(cv2.GaussianBlur(o, (0, 0), px(1.0)) * (1 - o) * 2, 0, 1)[..., None]
    sp = petic * (1 - o[..., None]) * (1 - muc * .5) + fund * o[..., None]
    spate = rgba(sp, M)
    if ales:
        l = np.exp(-(((xx - ww / 2) / (ww * .42)) ** 2 + ((yy - hh * .42) / (hh * .42)) ** 2)) * o
        a = np.asarray(spate).astype(np.float32).copy(); a[..., :3] = np.clip(a[..., :3] + l[..., None] * np.array([92, 66, 34]), 0, 255); spate = Image.fromarray(a.astype(np.uint8), "RGBA")
    # buza din fata, cu marginea putin lasata la mijloc
    lasat = px(4) * (1 - ((xx - ww / 2) / (ww / 2)) ** 2); y0 = hh - b + lasat
    fm = np.clip(yy - y0 + .5, 0, 1) * m; lum = np.exp(-((yy - y0 - px(1.6)) / px(1.5)) ** 2)
    ft = petic * (1.02 + .05 * (1 - (yy - (hh - b)) / b))[..., None] + lum[..., None] * np.array([64, 44, 26]) * (.55 if gol and not ales else 1)
    ft *= (1 - .30 * np.exp(-((yy - y0 - px(5)) / px(1.6)) ** 2))[..., None]
    fata = rgba(ft, Image.fromarray((fm * 255).astype(np.uint8)))
    # umbra buzei peste lucru
    s = np.exp(-np.clip(y0 - yy, 0, None) / px(5)) * (yy < y0) * o * .62
    um = rgba(np.zeros((hh, ww, 3), np.float32) + 6, Image.fromarray((s * 255).astype(np.uint8))); um.alpha_composite(fata); fata = um
    P = pe_contur(ww, hh, r, px(5.6)); c = (255, 222, 146) if ales else (178, 144, 100)
    ca = 235 if ales else 106 if gol else 176      # intai se vad lucrurile si locul ales
    cusatura(spate, P, cul=c, a=ca)
    f2 = fata.copy(); cusatura(f2, P, cul=c, a=ca); mk = Image.fromarray((fm * 255).astype(np.uint8))
    fata = Image.composite(f2, fata, mk)
    _bz[k] = (spate, fata); return _bz[k]

def loc(C, x, y, w, h, buza, cale=None, scris=None, fs=24, ales=False, sem=0, stins=False, cul=CREM):
    sp, fa = buzunar(w, h, buza, ales=ales, sem=sem, gol=cale is None)
    if ales: aura(C, x + w / 2, y + h / 2, w * .86, h * .86, .55)
    umbra(C, sp, px(x), px(y), 1, 3, 4, .55 if cale else .38); C.pune(sp, px(x), px(y))
    if cale:
        mw = w - 24; mh = h - buza - 4; q = .93 if "carne" in cale else 1; im = incape(poza(cale), mw * q, mh * q)
        if stins: im = lumina(incape(im, w - 46, h - buza - 26), 1.05, .55); im.putalpha(im.getchannel("A").point(lambda v: int(v * .55)))
        ix = px(x + w / 2) - im.width // 2
        varat = 9 if not stins else -5
        iy = px(y + h - buza + varat) - im.height
        liber = px(y + 15)
        if iy > liber + px(10) and not stins: iy = int(iy - (iy - liber) * .18)
        if not stins: umbra(C, im, ix, iy, 3, 4, 4, .7)
        C.pune(im, ix, iy)
    C.pune(fa, px(x), px(y))
    if scris: scrie(C, x + w / 2, y + h - buza / 2 - ((2.6 if h < 120 else .8) if scris[0].isdigit() else -.5), scris, font("b" if scris[0].isdigit() else "r", fs), cul, "mm")

def aura(C, cx, cy, rx, ry, a=.6, cul=(255, 206, 120)):
    w, h = px(rx * 2), px(ry * 2); yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    d = np.hypot((xx - w / 2) / (w / 2), (yy - h / 2) / (h / 2)); m = np.clip(1 - d, 0, 1) ** 1.7 * a * 255
    n = Image.new("RGBA", (w, h), cul + (255,)); n.putalpha(Image.fromarray(m.astype(np.uint8))); C.pune(n, px(cx) - w // 2, px(cy) - h // 2)

_bt = {}
def buton(C, x, y, w, h, t, fel="piele", fs=24, pictura=None):
    k = (w, h, fel)
    if k not in _bt:
        ww, hh, r = px(w), px(h), px(11); M = rr(ww, hh, r); m = np.asarray(M).astype(np.float32) / 255
        tx = textura(CURELUSA if fel == "piele" and False else (PIELE if fel == "piele" else PANZA), ww, hh, 1.0, (1.62, 1.50, 1.34) if fel == "piele" else (1.0, 1.0, 1.06), 3)
        g = cv2.GaussianBlur(m, (0, 0), px(1.8)); gx = cv2.Sobel(g, cv2.CV_32F, 1, 0); gy = cv2.Sobel(g, cv2.CV_32F, 0, 1)
        yy = np.linspace(1.12, .88, hh)[:, None, None]
        im = rgba(tx * yy * (1 + np.clip((gx * .4 + gy) * 1.7, -.8, 1)[..., None] * .55), M)
        cusatura(im, pe_contur(ww, hh, r, px(5.2)), cul=ATA if fel == "piele" else (226, 190, 118), gros=1.5); _bt[k] = im
    im = _bt[k]; umbra(C, im, px(x), px(y), 1, 3, 3.4, .6); C.pune(im, px(x), px(y))
    f = font("b", fs); lt = latime(t, f); ip = 0
    if pictura:
        p = incape(pictura, h * .9, h - 16); ip = p.width / S + 10; x0 = x + (w - lt - ip) / 2
        umbra(C, p, px(x0), px(y + h / 2) - p.height // 2, 1, 2, 2, .6); C.pune(p, px(x0), px(y + h / 2) - p.height // 2)
        scrie(C, x0 + ip, y + h / 2 + 1, t, f, CREM, "lm")
    else: scrie(C, x + w / 2, y + h / 2 + 1, t, f, CREM, "mm")

HARTIE = Image.open(R + "Assets/Resources/Actul1/ui_meniu_principal_panou.png").convert("RGB").crop((90, 90, 800, 980)).resize((1420, 1780), Image.LANCZOS)
def hartie(w, h, colt=26, sem=0, gaura=True, colturi="stanga"):
    """eticheta de hartie: colturile taiate la capatul cu gaura"""
    ww, hh = px(w), px(h); a = textura(HARTIE, ww, hh, 1.0, (1, 1, 1), sem); g = a.mean(-1, keepdims=True)
    a = g + (a - g) * .75; a = a * (np.array([222, 198, 156]) / a.mean((0, 1)))
    rg = np.random.default_rng(sem + 1); pt = sum(cv2.resize(rg.normal(size=(max(2, hh // q_), max(2, ww // q_))).astype(np.float32), (ww, hh), interpolation=cv2.INTER_CUBIC) * z_ for q_, z_ in ((220, .030), (90, .022), (30, .012), (5, .012))); a = a * (1 + pt[..., None] * np.array([1, 1.15, 1.5]))
    k = 3; m = Image.new("L", (ww * k, hh * k), 0); c = px(colt) * k; q = px(6) * k; X, Y = ww * k - 1, hh * k - 1
    d = ImageDraw.Draw(m); colt_ = [(c, 0), (X - q, 0), (X, q), (X, Y - q), (X - q, Y), (c, Y), (0, Y - c), (0, c), (c, 0)]
    val = np.random.default_rng(sem + 11); fz = val.uniform(0, 6.28, 6); am = min(.85, h / 130); Q = []      # marginea nu e trasa cu rigla
    for (ax, ay), (bx, by) in zip(colt_, colt_[1:]):
        n = max(2, int(math.dist((ax, ay), (bx, by)) / (6 * k)))
        for i in range(n):
            u, v = ax + (bx - ax) * i / n, ay + (by - ay) * i / n; s_ = (u + v * 1.31) / (px(1) * k)
            o_ = (math.sin(s_ / 31 + fz[0]) * .5 + math.sin(s_ / 13.7 + fz[1]) * .32 + math.sin(s_ / 6.1 + fz[2]) * .18) * am - am
            nx = 1 if u < X * .02 else -1 if u > X * .98 else 0; ny = 1 if v < Y * .02 else -1 if v > Y * .98 else 0
            Q.append((u - nx * o_ * px(1) * k, v - ny * o_ * px(1) * k))
    d.polygon(Q, fill=255)
    # margine putin zdrentuita
    gx, gy = px(20) * k, (px(22) if gaura == "sus" else px(h / 2)) * k
    if gaura: d.ellipse((gx - px(4.5) * k, gy - px(4.5) * k, gx + px(4.5) * k, gy + px(4.5) * k), fill=0)
    m = m.resize((ww, hh), Image.LANCZOS)
    rng = np.random.default_rng(sem + 5); z = cv2.GaussianBlur(rng.normal(size=(hh, ww)).astype(np.float32), (0, 0), px(1.6)); z /= z.std()
    mm = np.asarray(m.filter(ImageFilter.GaussianBlur(px(.9)))).astype(np.float32) / 255; mm = np.clip((mm + z * .07 - .5) * 5 + .5, 0, 1)
    plin = Image.new("L", (ww, hh), 0); ImageDraw.Draw(plin).rectangle((px(2), px(2), ww - px(2), hh - px(2)), fill=255)
    ed = 1 - np.clip(cv2.GaussianBlur(mm, (0, 0), px(6)) * 2 - 1, 0, 1); a *= (1 - ed * np.array([.20, .28, .40])[:, None, None].reshape(1, 1, 3).repeat(1, 0) if False else (1 - ed[..., None] * np.array([.20, .28, .40])))
    im = rgba(a, Image.fromarray((mm * 255).astype(np.uint8)))
    if gaura:
        n = Image.new("RGBA", (ww * 2, hh * 2), (0, 0, 0, 0)); d = ImageDraw.Draw(n); cx, cy = gx / k * 2, gy / k * 2
        for rr_, c_ in ((8.6, (120, 78, 44, 255)), (7.4, (164, 112, 66, 255))): d.ellipse((cx - px(rr_) * 2, cy - px(rr_) * 2, cx + px(rr_) * 2, cy + px(rr_) * 2), fill=c_)
        n = n.resize((ww, hh), Image.LANCZOS); im.alpha_composite(n)
        al = np.asarray(im.getchannel("A")).copy(); yy, xx = np.mgrid[0:hh, 0:ww]; al[np.hypot(xx - gx / k, yy - gy / k) < px(4.2)] = 0; im.putalpha(Image.fromarray(al))
    return im

def sfoara(C, pcte, gros=3.4):
    """ata rasucita, prin puncte (Catmull-Rom)"""
    P = [pcte[0]] + list(pcte) + [pcte[-1]]; L = []
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1:i + 3]
        for j in range(40):
            t = j / 40; L.append(tuple(px(.5 * (2 * p1[a] + (p2[a] - p0[a]) * t + (2 * p0[a] - 5 * p1[a] + 4 * p2[a] - p3[a]) * t * t + (3 * p1[a] - p0[a] - 3 * p2[a] + p3[a]) * t ** 3)) for a in (0, 1)))
    L.append((px(pcte[-1][0]), px(pcte[-1][1])))
    xs = [p[0] for p in L]; ys = [p[1] for p in L]; m = px(12); ox, oy = min(xs) - m, min(ys) - m
    im = Image.new("RGBA", (max(xs) - ox + m, max(ys) - oy + m), (0, 0, 0, 0)); d = ImageDraw.Draw(im); Q = [(x - ox, y - oy) for x, y in L]
    d.line(Q, fill=(96, 64, 38, 255), width=px(gros), joint="curve"); d.line(Q, fill=(186, 146, 98, 255), width=max(1, px(gros - 1.3)), joint="curve")
    s = 0
    for i in range(1, len(Q)):
        s += math.dist(Q[i - 1], Q[i])
        if s >= px(3.6):
            s = 0; an = math.atan2(Q[i][1] - Q[i - 1][1], Q[i][0] - Q[i - 1][0]) + .9; r = px(gros) * .55
            d.line((Q[i][0] - math.cos(an) * r, Q[i][1] - math.sin(an) * r, Q[i][0] + math.cos(an) * r, Q[i][1] + math.sin(an) * r), fill=(112, 76, 44, 255), width=max(1, px(.8)))
    umbra(C, im, ox, oy, 1.5, 3, 2.4, .6); C.pune(im, ox, oy)

def insigna(C, cx, cy, dm, fata=None, ales=False, plin=1.0, animal=None, lacat=False):
    """nasture rotund de cositor cu chipul in el; arcul rosu e viata"""
    D = px(dm); k = 2; n = D * k; yy, xx = np.mgrid[0:n, 0:n].astype(np.float32); r = np.hypot(xx - n / 2 + .5, yy - n / 2 + .5) / (n / 2); an = np.arctan2(yy - n / 2, xx - n / 2)
    lat = 9 / dm * 2; q = np.clip((r - (1 - lat)) / lat, 0, 1)
    con = .62 + .30 * np.cos(an + 2.25) + .10 * np.cos(3 * an + 1.1) + .05 * np.cos(7 * an)
    prof = np.sin(q * math.pi) * .55 + .55; bev = np.where(q < .5, -1, 1) * np.cos(an + 2.25) * .22
    zg = np.random.default_rng(int(cx)).normal(size=(n // 8 + 1, n // 8 + 1)).astype(np.float32); zg = cv2.resize(cv2.GaussianBlur(zg, (0, 0), 1.1), (n, n), interpolation=cv2.INTER_CUBIC)
    met = np.clip(con * prof * (1 + zg * .30) + bev, .08, 1.15)[..., None] * (np.array([196, 188, 174]) if ales else np.array([152, 146, 138]))
    inel = np.clip((r - (1 - lat)) * n / 2, 0, 1) * np.clip((1 - r) * n / 2, 0, 1)
    ax = np.zeros((n, n, 4), np.float32)
    c0 = np.array([92, 84, 78]) if ales else np.array([58, 54, 54]); bg = c0 * (1.25 - .75 * r[..., None] * (yy / n)[..., None] * 1.3)
    ax[..., :3] = bg; ax[..., 3] = np.clip((1 - lat * .5 - r) * n / 2, 0, 1) * 255
    im = Image.fromarray(ax.clip(0, 255).astype(np.uint8), "RGBA")
    if fata or animal:
        f = Image.open(fata or animal).convert("RGBA"); z = int(n * (1 - lat) * (1.0 if fata else .66)); f = f.resize((z, int(z * f.height / f.width)), Image.LANCZOS)
        if not ales and fata: f = lumina(f, .84, .82)
        if animal: f = lumina(f, 1.05 if not lacat else 1.0, .85 if not lacat else .5)
        st = Image.new("RGBA", (n, n), (0, 0, 0, 0)); st.paste(f, ((n - z) // 2, (n - f.height) // 2 + (int(n * .02) if fata else 0)), f)
        st.putalpha(ImageChops.multiply(st.getchannel("A"), Image.fromarray((np.clip((1 - lat * .9 - r) * n / 2, 0, 1) * 255).astype(np.uint8)))); im.alpha_composite(st)
    if fata:   # viata
        g = 4.2 / dm * 2; b = np.clip((r - (1 - lat - g)) * n / 2, 0, 1) * np.clip((1 - lat - r) * n / 2 + 1, 0, 1)
        im.alpha_composite(rgba(np.zeros((n, n, 3)) + np.array([26, 12, 10]), Image.fromarray((b * 235).astype(np.uint8))))
        u = (an + math.pi / 2) % (2 * math.pi) / (2 * math.pi); bb = b * (u <= plin)
        im.alpha_composite(rgba(np.zeros((n, n, 3)) + (np.array([176, 40, 34]) if ales else np.array([134, 38, 34])), Image.fromarray((bb * 255).astype(np.uint8))))
    im.alpha_composite(rgba(met, Image.fromarray((inel * 255).astype(np.uint8)))); im = im.resize((D, D), Image.LANCZOS)
    if ales: aura(C, cx, cy, dm * .86, dm * .86, .62)
    x, y = px(cx) - D // 2, px(cy) - D // 2; umbra(C, im, x, y, 2, 4, 4, .75); C.pune(im, x, y)
    if lacat:
        l = incape(poza(I + "Iconite/Lacat.png"), dm * .36, dm * .42); lx, ly = px(cx + dm * .34) - l.width // 2, px(cy + dm * .32) - l.height // 2; umbra(C, l, lx, ly, 1, 2, 3, .9); C.pune(l, lx, ly)

def romb(C, cx, cy, r, plin):
    n = px(r * 2 + 8); k = 4; im = Image.new("RGBA", (n * k, n * k), (0, 0, 0, 0)); d = ImageDraw.Draw(im); c = n * k / 2; q = px(r) * k; t = px(2.4) * k
    P = lambda z, w=1.0: [(c, c - z), (c + z * .78, c), (c, c + z), (c - z * .78, c)]
    d.polygon(P(q), fill=(226, 190, 118, 255) if plin else (128, 112, 96, 255)); d.polygon(P(q - t * 1.3), fill=(236, 200, 122, 255) if plin else (20, 24, 44, 255))
    if plin: d.polygon([(c, c - q + t * 1.6), (c + (q - t * 1.6) * .78, c), (c, c)], fill=(255, 232, 170, 255)); d.polygon([(c, c + q - t * 1.6), (c - (q - t * 1.6) * .78, c), (c, c)], fill=(190, 142, 72, 255))
    im = im.resize((n, n), Image.LANCZOS); umbra(C, im, px(cx) - n // 2, px(cy) - n // 2, 1, 2, 2, .7); C.pune(im, px(cx) - n // 2, px(cy) - n // 2)

def bara(C, x, y, w, h, plin):
    ww, hh = px(w), px(h); M = rr(ww, hh, hh // 2); yy = np.linspace(0, 1, hh)[:, None, None]
    g = rgba(np.zeros((hh, ww, 3)) + np.array([20, 13, 16]) * (1 + yy), M); C.pune(g, px(x), px(y))
    i = px(3); w2 = int((ww - 2 * i) * plin); m2 = rr(w2, hh - 2 * i, (hh - 2 * i) // 2); y2 = np.linspace(0, 1, hh - 2 * i)[:, None, None]
    C.pune(rgba(np.zeros((hh - 2 * i, w2, 3)) + np.array([186, 48, 40]) * (1.16 - .62 * y2), m2), px(x) + i, px(y) + i)

def sageata(C, x, y, w, cul):
    k = 4; n = Image.new("RGBA", (px(w) * k, px(16) * k), (0, 0, 0, 0)); d = ImageDraw.Draw(n); a, b = n.size; g = px(2.6) * k; m = b / 2
    d.line((0, m, a - g * 1.4, m), fill=cul + (255,), width=g); d.polygon([(a - 1, m), (a - b * .52, m - b * .36), (a - b * .52, m + b * .36)], fill=cul + (255,))
    n = n.resize((px(w), px(16)), Image.LANCZOS); umbra(C, n, px(x), px(y) - n.height // 2, 0, 1.6, 1.6, .8); C.pune(n, px(x), px(y) - n.height // 2)

def petic_abil(C, x, y, d, cale):
    n = px(d); M = rr(n, n, px(9))
    if cale:
        im = Image.open(cale).convert("RGBA"); b = Image.new("RGBA", im.size, (214, 180, 128, 255)); b.alpha_composite(im); e = int(b.width * .075)
        b = b.crop((e, e, b.width - e, b.height - e)).resize((n, n), Image.LANCZOS); a = np.asarray(b.convert("RGB")).astype(np.float32); g = a.mean(-1, keepdims=True); a = (g + (a - g) * .62) * np.array([1.0, .99, .97])
        im = rgba(a, M); cusatura(im, pe_contur(n, n, px(9), px(4.2)), pas=8, plin=4.6, gros=1.3, cul=(110, 72, 42))
        umbra(C, im, px(x), px(y), 1, 3, 3, .65); C.pune(im, px(x), px(y))

# ---------------------------------------------------------------- partile ecranului
IT = {"lemne": E + "Lemne.png", "paine": I + "Iteme/Paine.png", "carne": V + "iteme/carne_gatita.png", "apa": V + "iteme/apa.png", "viata": I + "Iteme/PotiuneViata.png",
      "pansament": I + "Iteme/Pansament.png", "antidot": I + "Iteme/LeacOtrava.png", "ratii": E + "Ratii.png", "vigoare": I + "Iteme/PotiuneVigoare.png", "bere": V + "iteme/bere.png",
      "tocana": V + "iteme/tocana_orz.png", "ceai": V + "iteme/ceai_musetel.png", "blana": V + "iteme/blana_lup.png", "piele": V + "iteme/piele.png",
      "caciula": E + "Caciula.png", "mantie": E + "Mantie.png", "gambeson": E + "Gambeson.png", "coif": E + "Coif.png", "sabie": I + "Iteme/Sabie.png", "pantaloni": E + "PantaloniPanza.png"}

ST, DR = 938, 1852          # marginile din stanga si din dreapta ale partii cu rucsacul
def cap_dreapta(C, locuri, inchide="Închide"):
    f = font("b", 40); scrie(C, ST, 108, "Rucsacul", f, AUR, "ls")
    scrie(C, ST + latime("Rucsacul", f) + 22, 107, locuri, font("r", 27), CREM, "ls")
    buton(C, DR - 158, 66, 158, 56, inchide, "piele", 26)
    buton(C, DR - 158 - 18 - 296, 66, 296, 56, "Obiecte de poveste", "piele", 24)

def locuri12(C, ce, ales=None):
    w, h, g = 138, 164, (DR - ST - 6 * 138) / 5
    for i in range(12):
        x = ST + (i % 6) * (w + g); y = 140 + (i // 6) * (h + 16); c = ce[i] if i < len(ce) else None
        loc(C, x, y, w, h, 46, IT[c[0]] if c else None, str(c[1]) if c else None, 27, sem=i, ales=(i == ales))

def locuri24(C, ce):
    w, h, g, G = 100, 102, 10, 32; x = ST; i = 0
    for nume, col in (("Pe jos", 4), ("Desagii zimbracului", 2), ("Desagii calului", 2)):
        lw = col * w + (col - 1) * g; scrie(C, x + lw / 2, 157, nume, font("i", 22), STINS, "ms")
        for r in range(3):
            for c in range(col):
                k = ce[i] if i < len(ce) else None; loc(C, x + c * (w + g), 168 + r * (h + 5), w, h, 36, IT[k[0]] if k else None, str(k[1]) if k else None, 22, sem=i + 20); i += 1
        x += lw + G

def curelusa(C, x, y, h, sem=1, lat=8):
    n = rgba(textura(CURELUSA, px(lat), px(h), .95, (1, 1, 1), sem), rr(px(lat), px(h), px(3))); umbra(C, n, px(x), px(y), 1, 2, 2, .6); C.pune(n, px(x), px(y))

def sabie_atarnata(C, cx, gy, lung=140, inc=27):
    """sabia sta cu varful in jos, garda in (cx, gy): curelusele trec pe sub ea, iar bucla o prinde chiar sub garda"""
    s = poza(IT["sabie"]).rotate(-135.8, expand=True, resample=Image.BICUBIC); s = s.crop(s.getchannel("A").point(lambda v: 255 if v > 40 else 0).getbbox())
    n = px(lung); s = s.resize((round(s.width * n / s.height * 1.22), n), Image.LANCZOS); g = round(n * .268)       # garda in mijlocul panzei, ca sa ramana pe loc la rotit
    q = Image.new("RGBA", (2 * n, 2 * n), (0, 0, 0, 0)); q.paste(s, (n - s.width // 2, n - g)); q = q.rotate(inc, resample=Image.BICUBIC)
    for dx in (-8, 8): curelusa(C, cx + dx - 4, 561, gy + 10 - 561, 3)
    umbra(C, q, px(cx) - n, px(gy) - n, 4, 7, 5, .8); C.pune(q, px(cx) - n, px(gy) - n)
    b = rgba(textura(CURELUSA, px(27), px(9), 1.25, (1, 1, 1), 9), rr(px(27), px(9), px(3))); e = Image.new("RGBA", (px(40), px(40)), (0, 0, 0, 0)); e.paste(b, (px(6.5), px(15.5))); e = e.rotate(inc, resample=Image.BICUBIC)
    u = math.radians(inc); bx, by = cx + 11 * math.sin(u), gy + 11 * math.cos(u); umbra(C, e, px(bx - 20), px(by - 20), 1, 2, 2, .7); C.pune(e, px(bx - 20), px(by - 20))

def nepurtate(C, ce, ales):
    scrie(C, ST, 535, "Echipament nepurtat · nu ține loc", font("i", 25), CREM, "lm")
    pas = min(155, (DR - ST - 148) / max(1, len(ce) - 1))
    for i, c in enumerate(ce):
        cx = ST + 74 + pas * i; al = c == ales; mh = 118 if al else 108
        if al: aura(C, cx, 640, 105, 92, .72)
        if c == "sabie": sabie_atarnata(C, cx + 4, 606); continue
        im = incape(poza(IT[c]), 122 if al else 112, mh); y0 = 588; bx = {"coif": 4}.get(c, 0)
        for dx in (-7, 7): curelusa(C, cx + bx + dx - 4, 561, 40, i + 1)      # bucla de piele de care atarna
        x, y = px(cx) - im.width // 2, px(y0); umbra(C, im, x, y, 4, 8, 6, .75); C.pune(im, x, y)

def eticheta(C, x, y, w, h, cale, nume, fel, randuri_, schimb, butoane):
    im = hartie(w, h, 30, 2, "sus"); 
    umbra(C, im, px(x), px(y), 5, 9, 9, .85); umbra(C, im, px(x), px(y), 2, 4, 2.6, .8); C.pune(im, px(x), px(y))
    sfoara(C, [(x + 20, y + 22), (x + 6, y + 10), (x - 6, y - 18), (x + 1, y - 60), (x + 6, y - 110), (x + 2, y - 158)]); 
    p = incape(poza(cale), 112, 124); ix, iy = px(x + 96) - p.width // 2, px(y + 96) - p.height // 2; umbra(C, p, ix, iy, 3, 5, 5, .45); C.pune(p, ix, iy)
    tx = x + 176; scrie(C, tx, y + 54, nume, font("b", 33), CERNEALA, "ls", False)
    scrie(C, tx, y + 88, fel, font("mana", 30), CERNEALA2, "ls", False)
    f = font("r", 23); yy = y + 122
    for r in randuri_: scrie(C, tx, yy, r, f, CERNEALA, "ls", False); yy += 30
    f = font("r", 24); yy = y + 196
    scrie(C, x + 38, yy, schimb, f, VERDE, "ls", False)
    butoane(x, y)

def ratii(C, gata, mananca, ies):
    x, y = 1478, 716; p = incape(poza(IT["ratii"]), 104, 96); umbra(C, p, px(x), px(y), 3, 5, 5, .7); C.pune(p, px(x), px(y))
    tx = x + 122; scrie(C, tx, y + 26, f"Rații gata: {gata}", font("b", 28), CREM, "ls")
    scrie(C, tx, y + 57, f"Grupul mănâncă {mananca} pe zi.", font("r", 22), STINS, "ls"); scrie(C, tx, y + 86, f"Se mai pot face {ies}.", font("r", 22), STINS, "ls")
    buton(C, x, y + 106, 176, 48, "Fă rația", "piele", 24); buton(C, x + 198, y + 106, 176, 48, f"Toate ({ies})", "piele", 24)

def bani(C, n):
    p = PUNGA; k = .435 * W / 2048; p = p.resize((round(p.width * k), round(p.height * k)), Image.LANCZOS)
    x, y = px(1858) - p.width, px(1027) - p.height; umbra(C, p, x, y, 2, 5, 5, .6); C.pune(p, x, y)
    m = incape(poza(V + "pe harta/ui_icon_monede.png"), 50, 36); cx, cy = x + int(p.width * .688), y + int(p.height * .345)
    M = Image.new("L", m.size, 255); m2 = lumina(m, .92, .85)
    umbra(C, m2, cx - m.width // 2, cy - m.height // 2, 1, 3, 4, .8); C.pune(m2, cx - m.width // 2, cy - m.height // 2)
    scrie(C, 1480, 960, str(n), font("b", 44), AUR, "ls"); scrie(C, 1480, 994, "de monede", font("r", 25), CREM, "ls")

def om(C, grup, animale, lacat):
    # chipurile, prinse pe marginea de sus
    n = len(grup); mic = n > 4; pas = 92 if mic else 124; pa = 84 if mic else 92; tot = pas * n + pa * len(animale); x = 440 - tot / 2 + pas / 2; dm, dA, dl = (74, 86, 60) if mic else (84, 100, 66); cy = 104
    for i, (nume, fis, viu) in enumerate(grup):
        al = i == 0; insigna(C, x, cy, dA if al else dm, I + f"Fete/{fis}.png", al, viu)
        scrie(C, x, 176, nume, font("b" if al else "r", 21), AUR if al else CREM, "ms"); x += pas
    x += (pa - pas) / 2; x0 = x
    for a, nume in animale:
        insigna(C, x, cy, dl, animal=I + f"Iconite/{a}.png", lacat=lacat)
        if not lacat: scrie(C, x, 176, nume, font("r", 21), CREM, "ms")
        x += pa
    if lacat: scrie(C, (x0 + x - pa) / 2, 176, "încă închise", font("i", 20), STINS, "ms")
    # omul
    aura(C, 440, 470, 300, 350, .30, (150, 170, 226)); aura(C, 440, 400, 200, 290, .28, (255, 214, 150))
    v = poza(E + "ApozaVale.png"); v = v.resize((round(v.width * px(600) / v.height), px(600)), Image.LANCZOS)
    n_ = Image.new("RGBA", (px(330), px(60)), (0, 0, 0, 0)); ImageDraw.Draw(n_).ellipse((px(30), px(14), px(300), px(46)), fill=(4, 5, 14, 205)); C.pune(n_.filter(ImageFilter.GaussianBlur(px(7))), px(440 - 165), px(762))
    x, y = px(440) - v.width // 2, px(196); umbra(C, v, x, y, 6, 6, 9, .5); C.pune(v, x, y)
    # cele cinci locuri
    w, h, b = 148, 160, 42; L, Rr = 78, 654
    for x, y, nume, c, gol, al in ((L, 208, "Capul", I and R + "Assets/Resources/Actul1/ui_slot_cap.png", True, True), (L, 402, "Arma", IT["sabie"], False, False), (L, 596, "Pantalonii", IT["pantaloni"], False, False),
                                   (Rr, 286, "Haina", E + "Vesta.png", False, False), (Rr, 502, "Mâna a doua", E + "Scut.png", False, False)):
        loc(C, x, y, w, h, b, c, nume, 20, sem=len(nume) + int(y), stins=gol, ales=al)
    # viata, armura, abilitatile
    ic = incape(poza(I + "Mici/Inima.png"), 38, 36); C.pune(ic, px(88), px(880) - ic.height // 2); bara(C, 138, 868, 172, 24, 1.0); scrie(C, 326, 881, "32 / 32", font("b", 27), CREM, "lm")
    ic = incape(poza(I + "Mici/Scut.png"), 38, 40); C.pune(ic, px(88), px(950) - ic.height // 2); scrie(C, 138, 951, "5", font("b", 34), CREM, "lm"); sageata(C, 166, 952, 24, VERDE2); scrie(C, 200, 951, "7", font("b", 34), VERDE2, "lm"); scrie(C, 230, 952, "armură", font("r", 24), CREM, "lm")
    for i in range(3): romb(C, 352 + i * 34, 950, 15, i == 0)
    for i, a in enumerate(("Impunsatura", "LovituraScut", "Garda", "TaieturaLarga")): petic_abil(C, 470 + i * 84, 877, 74, I + f"Abilitati/{a}.png")
    scrie(C, 470, 859, "Abilități", font("i", 22), STINS, "ls")

def negustor(C, marfa, ales):
    scrie(C, 96, 116, "Negustorul", font("b", 42), AUR, "ls"); scrie(C, 784, 115, "prețul unei bucăți", font("i", 24), STINS, "rs")
    h = 272
    def rand_cusut(y):
            n = Image.new("RGBA", (px(690), px(8)), (0, 0, 0, 0)); cusatura(n, [(q, px(4)) for q in range(0, px(690), 4)], pas=13, plin=7, gros=1.4, cul=(150, 124, 86), a=190); C.pune(n, px(95), px(y - 4))
    for i, (c, nume, r1, pret) in enumerate(marfa):
        y = 146 + i * h; cy = y + h / 2; al = i == ales; rand_cusut(y + h)
        if al: aura(C, 210, cy, 230, 170, .55); aura(C, 440, cy, 420, 160, .16)
        im = incape(poza(IT[c]), 206, 196); x0, y0 = px(204) - im.width // 2, px(cy) - im.height // 2; umbra(C, im, x0, y0, 6, 11, 9, .8); C.pune(im, x0, y0)
        rg = randuri(r1, font('r', 24), 262); ty0 = cy - (34 + 32 * len(rg)) / 2 + 24
        scrie(C, 340, ty0, nume, font("b", 34), AUR if al else CREM, "ls")
        for j, r in enumerate(rg): scrie(C, 340, ty0 + 38 + j * 32, r, font("r", 24), CREM if al else STINS, "ls")
        t = hartie(150, 72, 20, 7 + i); tx, ty = 636, cy - 36; umbra(C, t, px(tx), px(ty), 3, 6, 5, .7); C.pune(t, px(tx), px(ty))
        m = incape(poza(V + "pe harta/ui_icon_monede.png"), 44, 36); C.pune(m, px(tx + 42), px(ty + 36) - m.height // 2); bb = font("b", 36).getbbox(str(pret), anchor="ls"); scrie(C, tx + 112, ty + 36 - (bb[1] + bb[3]) / 2 / S, str(pret), font("b", 36), CERNEALA, "ms", False)
        sfoara(C, [(tx + 20, ty + 36), (tx + 2, ty + 20), (tx - 8, ty - 6), (tx + 10, ty - 14), (tx + 24, ty + 6), (tx + 20, ty + 34)], 2.8)
    scrie(C, 440, 995, "Ca să vinzi, alegi un lucru din rucsac.", font("r", 24), CREM, "mm")

RUCSAC = [("lemne", 2), ("paine", 6), ("carne", 2), ("apa", 4), ("viata", 2), ("pansament", 3), ("antidot", 1), ("ratii", 2)]
NEP = ["caciula", "mantie", "gambeson", "coif", "sabie"]
EX, EY, EW, EH = 938, 726, 506, 288
def eticheta_coif(C):
    eticheta(C, EX, EY, EW, EH, IT["coif"], "Coif de fier", "pentru cap", ["Coif deschis,", "cu apărătoare de nas."], "Îl pui lui Vale: armura crește de la 5 la 7.",
             lambda x, y: buton(C, x + 176, y + 218, 190, 54, "Pune-l", "panza", 27))

def gata(C, nume): C.im.convert("RGB").resize((1920, 1080), Image.LANCZOS).save(AICI + "/" + nume); print(nume)

def ecran():
    C = ecran_gol(); om(C, [("Vale", "Vale", 1), ("Fratele Elian", "Elian", 1), ("Finn", "Finn", 1), ("Roderick", "Roderick", 1)], [("Zimbrac", "Zimbrac"), ("Cal", "Cal")], True)
    cap_dreapta(C, "8 / 12 locuri"); locuri12(C, RUCSAC); nepurtate(C, NEP, "coif"); eticheta_coif(C); ratii(C, 2, 4, 4); bani(C, 30); gata(C, "ecran.png")

def magazin():
    C = ecran_gol(); negustor(C, [("paine", "Pâine", "O pâine rotundă, cu coaja tare.", 2), ("carne", "Carne friptă", "Friptă la jar, bună de pus în rație.", 3), ("apa", "Apă", "Apă de izvor, rece.", 1)], 0)
    cap_dreapta(C, "8 / 12 locuri", "Înapoi"); locuri12(C, RUCSAC); nepurtate(C, NEP, None)
    def bt(x, y):
        buton(C, x + 36, y + 220, 50, 54, "−", "piele", 32); scrie(C, x + 111, y + 246, "3", font("b", 34), CERNEALA, "mm", False); buton(C, x + 136, y + 220, 50, 54, "+", "piele", 32)
        buton(C, x + EW - 32 - 268, y + 220, 268, 54, "Cumpără · 6 monede", "panza", 22)
    eticheta(C, EX, EY, EW, EH, IT["paine"], "Pâine", "2 monede bucata", ["O pâine rotundă, cu coaja", "tare. Ține bine la drum."], "În rucsac ai 6; mai încap 4 pe același loc.", bt)
    ratii(C, 2, 4, 4); bani(C, 30); gata(C, "magazin.png")

def sase():
    C = ecran_gol(); om(C, [("Vale", "Vale", 1), ("Elian", "Elian", 1), ("Finn", "Finn", 1), ("Roderick", "Roderick", 1), ("Bram", "Bram", 1), ("Kaia", "Kaia", 1)], [("Zimbrac", "Zimbrac"), ("Cal", "Cal")], False)
    cap_dreapta(C, "18 / 24 de locuri")
    locuri24(C, [("ratii", 10), ("ratii", 8), ("lemne", 10), ("lemne", 2), ("paine", 10), ("paine", 5), ("carne", 10), ("carne", 3), ("apa", 10), ("apa", 10), ("apa", 5), ("tocana", 2),
                 ("ceai", 1), ("bere", 4), ("viata", 2), ("pansament", 3), ("antidot", 1), ("vigoare", 2)])
    nepurtate(C, NEP, "coif"); eticheta_coif(C); ratii(C, 18, 6, 30); bani(C, 30); gata(C, "sase.png")

def atarnata_decupata():
    """sabia cu bucla ei, o singura piesa (marginea de sus, 14 px, sta sub curea)"""
    C = Panza(Image.new("RGBA", (px(110), px(730)), (0, 0, 0, 0))); sabie_atarnata(C, 40, 606); return C.im.crop((0, px(547), px(110), px(717)))

def piese():
    """piesele pentru Unity, de doua ori marimea de pe ecran, fara text"""
    A = AICI + "/piese/"; m = 14
    def salveaza(nume, w, h, f):
        C = Panza(Image.new("RGBA", (px(w + 2 * m), px(h + 2 * m)), (0, 0, 0, 0))); f(C); C.im.save(A + nume + ".png")
    BAZA.save(A + "fund_rucsac.png"); PUNGA.save(A + "punga.png")
    for w, h, b in ((138, 164, 46), (148, 160, 42), (100, 102, 36)):
        for st, ar in (("", {}), ("_gol", {"gol": True}), ("_ales", {"ales": True})):
            sp, fa = buzunar(w, h, b, sem=1, **ar); sp.save(A + f"buzunar_{w}{st}_spate.png"); fa.save(A + f"buzunar_{w}{st}_fata.png")
    salveaza("buton_piele", 176, 50, lambda C: buton(C, m, m, 176, 50, "", "piele")); salveaza("buton_panza", 190, 54, lambda C: buton(C, m, m, 190, 54, "", "panza"))
    hartie(EW, EH, 30, 2, "sus").save(A + "eticheta.png"); hartie(150, 72, 20, 7).save(A + "pret.png")
    salveaza("insigna", 84, 84, lambda C: insigna(C, m + 42, m + 42, 84)); salveaza("insigna_aleasa", 156, 156, lambda C: insigna(C, m + 78, m + 78, 104, ales=True))
    salveaza("romb_plin", 40, 40, lambda C: romb(C, m + 20, m + 20, 15, True)); salveaza("romb_gol", 40, 40, lambda C: romb(C, m + 20, m + 20, 15, False))
    salveaza("sfoara", 40, 190, lambda C: sfoara(C, [(m + 30, m + 180), (m + 16, m + 168), (m + 4, m + 140), (m + 11, m + 98), (m + 16, m + 48), (m + 12, m)]))
    salveaza("curelusa", 8, 40, lambda C: C.pune(rgba(textura(CURELUSA, px(8), px(40), .95, (1, 1, 1), 1), rr(px(8), px(40), px(3))), px(m), px(m)))
    atarnata_decupata().save(A + "sabie_atarnata.png")
    print("piese")

if __name__ == "__main__":
    for f in (sys.argv[1:] or ["ecran", "magazin", "sase", "piese"]): globals()[f]()
