"""Aduce un om (desen pe fundal străveziu) la locul unde stă: îi taie sau îi întoarce desenul, îi schimbă culoarea unei
haine, îi ridică un braț și îi pune lumina locului. Fără nicio generare: fața și hainele rămân cele din desen.

    python Tools/img/om_la_loc.py desen.png om.png --reteta om.txt [--verifica v.jpg]

Rețeta e un fișier text de lângă imagine, cu câte o faptă pe rând, făcute în ordinea din fișier (# = notă). Punctele
sunt în pixelii desenului, așa cum e el în clipa aceea (după tăiat, după oglindă); un poligon e „x,y x,y x,y”:
- taie=x0,y0,x1,y1                     rămâne doar cutia asta;
- sterge=<poligon>[|pană]              locul devine străveziu;
- oglinda=1                            întors ca în oglindă;
- inaltime=H                           adus la H pixeli înălțime;
- alege=<poligon>|<nuanțe>[|pană]      alege o stofă: pixelii din poligon care au nuanța cerută, „h0-h1” în grade (poate
                                       trece prin 360), cu saturația minimă după virgulă („70-170,0.12”), sau „*” = tot
                                       ce e în poligon; mai multe poligoane se despart cu „;”, iar unul care începe cu
                                       „-” se scoate din ele (blana, de pildă). Mai multe rânduri alege= se adună;
- vopseste=r,g,b[|cât[|K contrast]]    ce s-a ales mai sus trece la culoarea r,g,b, cu cutele, tușa și petele ei;
- romb=x,y|lat|inalt|grade|r,g,b       un romb de pânză cusut pe haină (semnul regatului), cu umbra cutelor de sub el;
- brat=<poligonul brațului>|umăr x,y|cot x,y|mână x,y|cot nou x,y|mână nouă x,y[|groapa <poligon>]
                                       îndoaie un braț: bucata din poligon se mișcă după cele două oase ale ei (umăr–cot,
                                       cot–mână), cu îndoitura topită la cot; în urma ei rămâne ce e în „groapă”,
                                       umplut din jur, sau nimic, dacă brațul atârna pe lângă trup;
- trage=<poligon>|dx,dy[|pană]         mută puțin ce e în poligon (o sprânceană, colțul gurii), cu marginile topite;
- mareste=<poligon>|Kx,Ky[|pană]       mărește sau micșorează puțin ce e în poligon, în jurul mijlocului lui (un ochi);
- lumina=dx,dy,dz|r,g,b|K[|r,g,b umbră[|relief]]   lumina locului: de unde vine (dx sub 0 = din stânga, dy sub 0 = de sus,
                                       dz = din față), culoarea ei, cât schimbă desenul (0–1), culoarea umbrei;
- contur=dx,dy|r,g,b|lat|K             marginea aprinsă dinspre lumină, pe lat pixeli;
- jos=h|K[|r,g,b]                      ultima parte h din înălțime (0–1) coboară spre K din lumină (picioarele, lângă pământ);
- loc_luminat=<poligon>|K[|pană]       doar locul acela, mai luminos sau mai stins;
- nuanta=r,g,b                         toată imaginea, înmulțită cu culoarea asta (1,1,1 = neschimbat);
- expunere=K, contrast=K, saturatie=K, ascute=K       pentru toată imaginea, unde sunt scrise.

--verifica scrie desenul înainte și după, pe gri. La sfârșit spune cifrele față de oamenii Baumului (masoara_baum.py).
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masoara_baum as mb  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])


def puncte(t):
    return np.float32([[float(v) for v in p.split(',')] for p in t.split()])


def numere(t):
    return [float(v) for v in t.split(',')]


def gauss(x, s):
    return cv2.GaussianBlur(x, (0, 0), s) if s > 0 else x


def masca(poligoane, w, h, pana=0.0):
    """One or more polygons („;” between them) as a mask 0-1, with a soft edge; one that starts with „-” is taken out."""
    m = np.zeros((h * 2, w * 2), np.uint8)
    for t in poligoane.split(';'):
        t = t.strip()
        if t:
            cv2.fillPoly(m, [np.round(puncte(t.lstrip('- ')) * 2 + 0.5).astype(np.int32)], 0 if t[0] == '-' else 255)
    m = cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255
    return gauss(m, pana)


def intins(rgb, a, raza=24):
    """The colour of the drawing spread a little past its edge, so that nothing dark or white creeps in when it moves."""
    s = gauss(rgb * a[..., None], raza / 4)
    n = gauss(a, raza / 4)
    f = s / np.maximum(n, 1e-4)[..., None]
    k = np.clip(a * 1.02, 0, 1)[..., None]
    return rgb * k + f * (1 - k)


def hsv(rgb):
    mx, mn = rgb.max(-1), rgb.min(-1)
    d = np.maximum(mx - mn, 1e-6)
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    h = np.where(mx == r, (g - b) / d % 6, np.where(mx == g, (b - r) / d + 2, (r - g) / d + 4)) * 60
    return h, (mx - mn) / np.maximum(mx, 1e-4), mx


# ---------------------------------------------------------------- the deeds
def alege(rgb, a, p):
    """The places of a cloth: inside the polygon, and of the hue asked for."""
    h, w = a.shape
    m = masca(p[0], w, h, float(p[2]) if len(p) > 2 else 2.0)
    if len(p) > 1 and p[1] != '*':
        interval, _, smin = p[1].partition(',')
        h0, h1 = (float(v) for v in interval.split('-'))
        smin = float(smin) if smin else 0.1
        # the hue is read on a slightly calmed copy: single grains must not fall out of the cloth
        hh, ss, _ = hsv(cv2.bilateralFilter(rgb, 5, 0.12, 3))
        mij, jum = ((h0 + (h1 + (360 if h1 < h0 else 0))) / 2) % 360, ((h1 - h0) % 360) / 2
        dist = np.abs((hh - mij + 180) % 360 - 180)
        q = np.clip((jum + 5 - dist) / 5, 0, 1) * np.clip((ss - smin * 0.6) / (smin * 0.6), 0, 1)
        m = m * gauss(q.astype(np.float32), 0.7)
    return m


def vopseste(rgb, a, m, p):
    """Dyes the chosen cloth: it takes the new colour; folds, brush and stains stay."""
    tinta = np.float32(numere(p[0])) / 255
    cat = float(p[1]) if len(p) > 1 else 1.0
    kc = float(p[2]) if len(p) > 2 else 1.0
    lum = rgb @ GRI
    greu = m * a
    ref = float((lum * greu).sum() / max(greu.sum(), 1e-3))
    raport = (np.maximum(lum, 1e-3) / ref) ** kc
    # the bright threads pale a little, as a dyed cloth does in the light
    nou = tinta[None, None] * raport[..., None]
    peste = np.clip(nou.max(-1) - 0.85, 0, 1)[..., None]
    nou = nou * (1 - peste) + peste * (nou @ GRI)[..., None]
    # a little of the old play of colour stays, as grain
    joc = rgb - lum[..., None]
    nou = nou + 0.18 * (joc - gauss(joc, 6))
    q = (m * cat)[..., None]
    print(f'   vopsit: {100 * (greu > 0.5).sum() / max((a > 0.5).sum(), 1):.1f}% din om')
    return np.clip(rgb * (1 - q) + nou * q, 0, 1)


def romb(rgb, a, p):
    """The kingdom's lozenge, a patch of cloth sewn on: gold with a darker seam, over the folds that are there."""
    h, w = a.shape
    x, y = numere(p[0])
    lat, inalt, grade = float(p[1]), float(p[2]), np.deg2rad(float(p[3]))
    c = np.float32(numere(p[4])) / 255
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    dx, dy = xx - x, yy - y
    u = dx * np.cos(grade) + dy * np.sin(grade)
    v = -dx * np.sin(grade) + dy * np.cos(grade)
    r = np.abs(u) / (lat / 2) + np.abs(v) / (inalt / 2)          # 1 on the edge
    px = 2.0 / lat
    m = np.clip((1 - r) / (px * 1.6) + 0.5, 0, 1) * a
    cus = np.exp(-((r - 0.80) / 0.055) ** 2)                      # the seam, a little inside the edge
    fir = 0.5 + 0.5 * np.sin((u - v) * 2 * np.pi / max(lat / 13, 2.4))   # its stitches
    tes = 0.94 + 0.06 * np.sin((u + v) * 2 * np.pi / 3.1) * np.sin((u - v) * 2 * np.pi / 3.1)
    lum = rgb @ GRI
    loc = gauss(lum, lat / 7)
    med = float((loc * m).sum() / max(m.sum(), 1e-3))
    cute = (gauss(lum, 1.2) / max(med, 1e-3)) ** 0.75             # the light and folds of the coat below
    f = c[None, None] * (cute * tes * (1 - 0.42 * cus * fir) * (1.06 - 0.12 * np.clip(v / inalt + 0.5, 0, 1)))[..., None]
    umb = np.clip(gauss(m, lat / 16) - m, 0, 1)[..., None]        # the hair of shadow round the patch
    rgb = rgb * (1 - 0.55 * umb)
    return np.clip(rgb * (1 - m[..., None]) + f * m[..., None], 0, 1)


def brat(rgb, a, p):
    """Bends an arm: the piece in the polygon follows its two bones; the bend melts at the elbow."""
    h, w = a.shape
    m = masca(p[0], w, h, 0.8) * a
    U, C, M, C2, M2 = (np.float32(numere(t)) for t in p[1:6])

    def intoarce(x, y, din, spre, dela, la):
        """Backwards: where the point (x, y) of the new bone din->spre was on the old bone dela->la."""
        v, o = spre - din, la - dela
        k = np.hypot(*o) / max(np.hypot(*v), 1e-3)
        t = np.arctan2(o[1], o[0]) - np.arctan2(v[1], v[0])
        ct, st = np.cos(t) * k, np.sin(t) * k
        return dela[0] + (x - din[0]) * ct - (y - din[1]) * st, dela[1] + (x - din[0]) * st + (y - din[1]) * ct

    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    x1, y1 = intoarce(xx, yy, U, C2, U, C)                        # upper arm: the shoulder stays
    x2, y2 = intoarce(xx, yy, C2, M2, C, M)                       # forearm and hand
    # the weight of the forearm: 0 on the upper arm, 1 past the elbow, along the line that halves the new bend
    b = (C2 - U) / max(np.hypot(*(C2 - U)), 1e-3) + (M2 - C2) / max(np.hypot(*(M2 - C2)), 1e-3)
    b = b / max(np.hypot(*b), 1e-3)
    gros = 0.11 * (np.hypot(*(C - U)) + np.hypot(*(M - C)))
    q = np.clip(((xx - C2[0]) * b[0] + (yy - C2[1]) * b[1]) / gros + 0.5, 0, 1)
    q = q * q * (3 - 2 * q)
    # near the shoulder nothing moves: the sleeve stays sewn on
    lung = max(np.hypot(*(C2 - U)), 1e-3)
    s = np.clip((np.hypot(xx - U[0], yy - U[1]) / lung - 0.12) / 0.5, 0, 1)
    x1, y1 = xx + (x1 - xx) * s, yy + (y1 - yy) * s
    mx, my = (x1 * (1 - q) + x2 * q).astype(np.float32), (y1 * (1 - q) + y2 * q).astype(np.float32)
    plin = intins(rgb, a)
    piesa = cv2.remap(plin, mx, my, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)
    pm = np.clip(cv2.remap(m, mx, my, cv2.INTER_LINEAR, borderValue=0), 0, 1)
    # what is left behind: nothing, or the hollow filled from round it
    ra, raf = a * (1 - m), rgb.copy()
    if len(p) > 6 and p[6].strip():
        g = masca(p[6], w, h, 1.0)
        gol = ((m > 0.02) & (g > 0.02)).astype(np.uint8) * 255
        baza = np.round(np.clip(intins(rgb, ra), 0, 1) * 255).astype(np.uint8)
        um = cv2.inpaint(baza, cv2.dilate(gol, np.ones((5, 5), np.uint8)), 9, cv2.INPAINT_TELEA).astype(np.float32) / 255
        raf = raf * (1 - g[..., None] * m[..., None]) + um * (g * m)[..., None]
        ra = np.maximum(ra, g * m)
    # the arm over the body
    oa = pm + ra * (1 - pm)
    o = (np.clip(piesa, 0, 1) * pm[..., None] + raf * (ra * (1 - pm))[..., None]) / np.maximum(oa, 1e-4)[..., None]
    return np.clip(o, 0, 1), oa


def muta(rgb, a, m, fx, fy):
    """A smooth pull of a small place: (fx, fy) = how far each pixel looks back, times the mask."""
    h, w = a.shape
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    mx, my = xx - (fx * m).astype(np.float32), yy - (fy * m).astype(np.float32)
    plin = intins(rgb, a)
    return (np.clip(cv2.remap(plin, mx, my, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE), 0, 1),
            np.clip(cv2.remap(a, mx, my, cv2.INTER_LINEAR, borderValue=0), 0, 1))


def relief(rgb, a, cat):
    """The normals of a drawing: it swells from its edge inward, and its own folds add their small slopes."""
    h, w = a.shape
    d = cv2.distanceTransform((np.pad(a, 1) > 0.5).astype(np.uint8), cv2.DIST_L2, 5)[1:-1, 1:-1]
    R = max(8.0, 0.055 * h)
    t = np.clip(d / R, 0, 1)
    mare = gauss(np.sqrt(np.clip(1 - (1 - t) ** 2, 0, 1)).astype(np.float32) * R, R * 0.12)
    lum = gauss(rgb @ GRI * a, 0.0016 * h) / np.maximum(gauss(a, 0.0016 * h), 0.05)
    larg = gauss(rgb @ GRI * a, 0.02 * h) / np.maximum(gauss(a, 0.02 * h), 0.05)
    mic = np.clip(lum - larg, -0.25, 0.25) * cat * 0.09 * h
    z = mare + mic.astype(np.float32)
    gx, gy = cv2.Sobel(z, cv2.CV_32F, 1, 0, ksize=3, scale=1 / 8), cv2.Sobel(z, cv2.CV_32F, 0, 1, ksize=3, scale=1 / 8)
    n = np.dstack([-gx, -gy, np.ones_like(gx)])
    return n / np.linalg.norm(n, axis=-1, keepdims=True), d


def lumina(rgb, a, p):
    L = np.float32(numere(p[0]))
    L /= np.linalg.norm(L)
    cul = np.float32(numere(p[1])) / 255
    k = float(p[2])
    umb = np.float32(numere(p[3])) / 255 if len(p) > 3 and p[3] else np.float32([0.62, 0.64, 0.70])
    n, _ = relief(rgb, a, float(p[4]) if len(p) > 4 else 1.0)
    ndl = np.clip((n @ L + 0.25) / 1.25, 0, 1)
    ndl = ndl / max(float((ndl * a).sum() / max(a.sum(), 1)), 1e-3)          # its middle is 1: the picture keeps its light
    ndl = np.clip(ndl, 0, 1.9)
    s = umb[None, None] + (cul - umb * 0.55)[None, None] * ndl[..., None]
    s = s / max(float(((s @ GRI) * a).sum() / max(a.sum(), 1)), 1e-3)
    return np.clip(rgb * (1 - k + k * s), 0, 1)


def contur(rgb, a, p):
    L = np.float32(numere(p[0]))
    L /= max(np.linalg.norm(L), 1e-3)
    cul = np.float32(numere(p[1])) / 255
    lat, k = float(p[2]), float(p[3])
    n, d = relief(rgb, a, 0.6)
    nn = n[..., :2] / np.maximum(np.linalg.norm(n[..., :2], axis=-1, keepdims=True), 1e-3)
    fata = np.clip((nn @ L - 0.1) / 0.9, 0, 1) ** 1.2
    banda = np.exp(-(np.maximum(d - 0.5, 0) / lat) ** 2)
    lum = rgb @ GRI
    q = (k * fata * banda)[..., None]
    adaos = cul[None, None] * (0.25 + 1.5 * lum)[..., None]
    return np.clip(1 - (1 - rgb) * (1 - np.clip(q * adaos, 0, 1)), 0, 1)


def aplica(rgba, fapte):
    rgb, a = rgba[..., :3].copy(), rgba[..., 3].copy()
    ales = None                                     # the cloth chosen so far, for vopseste
    for cheie, val in fapte:
        p = [t.strip() for t in val.split('|')]
        h, w = a.shape
        if cheie == 'taie':
            x0, y0, x1, y1 = (int(round(v)) for v in numere(p[0]))
            rgb, a = rgb[max(y0, 0):y1, max(x0, 0):x1].copy(), a[max(y0, 0):y1, max(x0, 0):x1].copy()
        elif cheie == 'sterge':
            a = a * (1 - masca(p[0], w, h, float(p[1]) if len(p) > 1 else 0.8))
        elif cheie == 'oglinda':
            rgb, a = rgb[:, ::-1].copy(), a[:, ::-1].copy()
        elif cheie == 'inaltime':
            H = int(float(p[0]))
            W = max(1, round(w * H / h))
            im = np.dstack([intins(rgb, a) * a[..., None], a])
            im = cv2.resize(im, (W, H), interpolation=cv2.INTER_AREA if H < h else cv2.INTER_LANCZOS4)
            a = np.clip(im[..., 3], 0, 1)
            rgb = np.clip(im[..., :3] / np.maximum(a, 1e-3)[..., None], 0, 1)
        elif cheie == 'alege':
            m = alege(rgb, a, p)
            ales = m if ales is None else np.maximum(ales, m)
        elif cheie == 'vopseste':
            rgb, ales = vopseste(rgb, a, ales, p), None
        elif cheie == 'romb':
            rgb = romb(rgb, a, p)
        elif cheie == 'brat':
            rgb, a = brat(rgb, a, p)
        elif cheie == 'trage':
            m = masca(p[0], w, h, float(p[2]) if len(p) > 2 else 6)
            dx, dy = numere(p[1])
            rgb, a = muta(rgb, a, m, dx, dy)
        elif cheie == 'mareste':
            m = masca(p[0], w, h, float(p[2]) if len(p) > 2 else 6)
            kx, ky = (numere(p[1]) * 2)[:2]
            pts = puncte(p[0].split(';')[0])
            cx, cy = (pts.min(0) + pts.max(0)) / 2
            yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
            rgb, a = muta(rgb, a, m, (xx - cx) * (1 - 1 / kx), (yy - cy) * (1 - 1 / ky))
        elif cheie == 'lumina':
            rgb = lumina(rgb, a, p)
        elif cheie == 'contur':
            rgb = contur(rgb, a, p)
        elif cheie == 'jos':
            hh, k = float(p[0]), float(p[1])
            c = np.float32(numere(p[2])) / 255 if len(p) > 2 else np.float32([1, 1, 1])
            t = np.clip((np.arange(h, dtype=np.float32) / h - (1 - hh)) / max(hh, 1e-3), 0, 1)
            t = (t * t * (3 - 2 * t))[:, None, None]
            rgb = np.clip(rgb * (1 - t + t * k * c[None, None]), 0, 1)
        elif cheie == 'loc_luminat':
            m = masca(p[0], w, h, float(p[2]) if len(p) > 2 else 8)[..., None]
            rgb = np.clip(rgb * (1 - m + m * float(p[1])), 0, 1)
        elif cheie == 'nuanta':
            rgb = np.clip(rgb * np.float32(numere(p[0]))[None, None], 0, 1)
        elif cheie == 'expunere':
            rgb = np.clip(rgb * float(p[0]), 0, 1)
        elif cheie == 'contrast':
            mij = float(((rgb @ GRI) * a).sum() / max(a.sum(), 1))
            rgb = np.clip((rgb - mij) * float(p[0]) + mij, 0, 1)
        elif cheie == 'saturatie':
            g = (rgb @ GRI)[..., None]
            rgb = np.clip(g + (rgb - g) * float(p[0]), 0, 1)
        elif cheie == 'ascute':
            plin = intins(rgb, a)
            rgb = np.clip(rgb + float(p[0]) * (plin - gauss(plin, 1.1)) * a[..., None], 0, 1)
        else:
            raise SystemExit(f'Nu știu fapta „{cheie}”.')
    return np.dstack([rgb, a])


def citeste(cale):
    out = []
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if linie and not linie.startswith('#'):
                cheie, _, val = linie.partition('=')
                out.append((cheie.strip(), val.strip()))
    return out


def scrie(rgba, cale):
    """A thin margin of clear pixels is kept; the clear pixels carry the colour next to them, never white or black."""
    rgb, a = rgba[..., :3], rgba[..., 3]
    ys, xs = np.nonzero(a > 0.02)
    y0, y1, x0, x1 = max(ys.min() - 4, 0), ys.max() + 5, max(xs.min() - 4, 0), xs.max() + 5
    rgb, a = intins(rgb, a)[y0:y1, x0:x1], a[y0:y1, x0:x1]
    a = np.where(a < 0.008, 0, a)
    Image.fromarray(np.round(np.dstack([np.clip(rgb, 0, 1), a]) * 255).astype(np.uint8), 'RGBA').save(cale)
    return x0, y0, x1, y1


def pe_gri(rgba, H=900):
    im = Image.fromarray(np.round(rgba * 255).astype(np.uint8), 'RGBA')
    im = im.resize((max(1, round(im.width * H / im.height)), H), Image.LANCZOS)
    f = Image.new('RGBA', im.size, (92, 90, 86, 255))
    f.alpha_composite(im)
    return f.convert('RGB')


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    src = np.asarray(Image.open(a.intrare).convert('RGBA'), np.float32) / 255
    out = aplica(src, citeste(a.reteta))
    os.makedirs(os.path.dirname(os.path.abspath(a.iesire)), exist_ok=True)
    scrie(out, a.iesire)
    if a.verifica:
        i, o = pe_gri(src), pe_gri(out)
        v = Image.new('RGB', (i.width + o.width + 20, 900), (30, 30, 30))
        v.paste(i, (0, 0))
        v.paste(o, (i.width + 20, 0))
        v.save(a.verifica, quality=93)
    im = Image.open(a.iesire)
    print(f'{a.iesire}: {im.width}x{im.height}')
    c = mb.cifre_om(a.iesire) if hasattr(mb, 'cifre_om') else None
    if c:
        print('  ', c)


if __name__ == '__main__':
    main()
