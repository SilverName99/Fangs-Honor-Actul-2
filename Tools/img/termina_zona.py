"""Termină din unealtă o zonă venită de la un model (casa, curtea, cerul, pe tot ecranul): repară locurile greșite,
estompează prim-planul din colțuri ca la Baum, scoate roșul și o aduce la 1920×1080. Fără nicio generare.

    python Tools/img/termina_zona.py generata.png zona.png --reteta zona.txt [--verifica v.jpg]

Rețeta e un fișier text de lângă imagine, cu câte o faptă pe rând, făcute în ordinea din fișier (# = notă). Punctele
sunt pe ecran (1920×1080), oricât de mare ar fi imaginea; un poligon e „x,y x,y x,y”, iar „x0,y0,x1,y1” e o cutie:
- clona=, petic=, nuanta=, potoleste=, umple=   ca la curata_piesa.py;
- copiaza=<poligon>|dx,dy[|K[,Ky][|grade[|pană[|lumină]]]]   mută o copie a locului cu dx,dy, mărită de K ori (K cu
                                       minus = în oglindă) și întoarsă cu atâtea grade în jurul mijlocului ei;
- estompeaza=<poligon>|raza[|lumină]   scoate din focalizare ce e în poligon (prim-planul din colțuri): conturul lui se
                                       topește peste ce e în spate, ca într-o fotografie; lumină = ×K;
- lumineaza=<poligon>|K[|pană]         mai luminos sau mai stins;
- coloreaza=<poligon>|K[|pană]         mai mult sau mai puțin colorat (saturația ×K), la aceeași lumină;
- stinge=<poligon>|cât[|pană]          petele palide (apă, zăpadă) trag spre culoarea locului din jurul lor (0–1);
- brun=<poligon>|grade|K sat[|K lumină]   roșul (nuanțele sub 22°) se întoarce spre brun cu atâtea grade, cu saturația ×K;
- capastru=x,y|scară[|r,g,b]           un căpăstru de frânghie atârnat într-un cui, cu umbra lui pe perete;
- urma=x,y|unghi|lungime|s sau d|putere[|turtire[|moale]]   o urmă de cizmă în noroi: mijlocul ei, încotro merge omul (0 = spre
                                       dreapta, 90 = în depărtare), cât de lungă e văzută dintr-o parte, piciorul,
                                       cât de adâncă (0.4 = veche, 1 = proaspătă), cât e turtit pământul acolo (0.45),
                                       pe câți pixeli i s-au tocit marginile (0);
- saturatie=K, lumina=K, contrast=K, claritate=C   pentru toată imaginea, la sfârșit (ca la curata_piesa.py);
- adancime=K                           pentru toată imaginea: umbrele mai adânci (0 = deloc; 0.35 = ca la fierărie);
- arbori=, coroana=, ruginiu=          copacii din zare trec în toamnă (toamna.py), la urma urmei, pe imaginea gata.

--verifica scrie imaginea înainte și după, cu locurile atinse. La sfârșit spune cifrele față de Baum.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import curata_piesa as cp  # noqa: E402
import masoara_baum as mb  # noqa: E402
import toamna as ta  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])


def copiaza(rgb, p, kp, w, h):
    """A copy of what lies in the polygon, moved, scaled, mirrored, turned about its own middle."""
    m = cp.masca(p[0], w, h, 0, kp=kp)
    ys, xs = np.nonzero(m > 0.5)
    cx, cy = (xs.min() + xs.max()) / 2, (ys.min() + ys.max()) / 2
    dx, dy = (float(v) * k for v, k in zip(p[1].split(','), kp))
    sc = [float(v) for v in p[2].split(',')] if len(p) > 2 else [1.0]
    sx, sy = sc[0], abs(sc[-1])
    t = np.deg2rad(float(p[3]) if len(p) > 3 else 0.0)
    pana = float(p[4]) * kp[0] if len(p) > 4 else 1.2 * kp[0]
    lum = float(p[5]) if len(p) > 5 else 1.0
    A = np.float32([[np.cos(t), -np.sin(t)], [np.sin(t), np.cos(t)]]) @ np.float32([[sx, 0], [0, sy]])
    M = np.concatenate([A, (np.float32([cx + dx, cy + dy]) - A @ np.float32([cx, cy]))[:, None]], 1)
    s = cv2.warpAffine(rgb, M, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)
    q = cv2.GaussianBlur(cv2.warpAffine(m, M, (w, h), flags=cv2.INTER_LINEAR), (0, 0), pana)[..., None]
    return np.clip(rgb * (1 - q) + s * lum * q, 0, 1), q[..., 0]


def estompeaza(rgb, m, raza, lum):
    """Out of focus: the thing is blurred with its own outline, so its edge melts over what lies behind it."""
    a = cv2.GaussianBlur(m, (0, 0), raza)
    f = cv2.GaussianBlur(rgb * m[..., None], (0, 0), raza) / np.maximum(a, 1e-3)[..., None]
    # a lens gathers light: the bright grains swell a little
    f = f * (0.9 + 0.1 * lum) if lum == 1 else f * lum
    return rgb * (1 - a[..., None]) + np.clip(f, 0, 1) * a[..., None], a


def stinge(rgb, m, cat, k):
    """Pale patches brought to the light and colour of the ground round them; the drawing in them stays."""
    lum = np.maximum(rgb @ GRI, 1e-3)
    e = m > 0.5
    med = float(np.median(lum[e]))
    prag = med * 1.12
    w = np.clip((cv2.GaussianBlur(lum, (0, 0), 1.2 * k) - prag) / (0.22 * med), 0, 1)
    w = cv2.GaussianBlur(cv2.dilate(w, np.ones((3, 3), np.uint8)), (0, 0), 0.8 * k) * m
    liber = (1 - np.clip(w * 2, 0, 1)) * m
    jur = cv2.GaussianBlur(rgb * liber[..., None], (0, 0), 14 * k) / \
        np.maximum(cv2.GaussianBlur(liber, (0, 0), 14 * k), 1e-3)[..., None]
    jl = np.maximum(jur @ GRI, 1e-3)
    fin = np.clip(lum / np.maximum(cv2.GaussianBlur(lum, (0, 0), 3 * k), 1e-3), 0.75, 1.25)
    q = (cat * w)[..., None]
    return rgb * (1 - q) + np.clip(jur * (0.92 * fin)[..., None], 0, 1) * q * (jl[..., None] > 0), w


def brun(rgb, m, grade, ks, kl):
    """The reddish hues turned towards brown, as Baum's timber, coats and roofs are."""
    hsv = cv2.cvtColor(np.clip(rgb, 0, 1).astype(np.float32), cv2.COLOR_RGB2HSV)
    h, s, v = hsv[..., 0], hsv[..., 1], hsv[..., 2]
    dist = np.where(h > 180, h - 360, h)
    rosu = np.clip((24 - dist) / 8, 0, 1) * np.clip((dist + 25) / 8, 0, 1) * np.clip((s - 0.18) / 0.15, 0, 1) * m
    hsv[..., 0] = np.mod(dist + grade * rosu, 360)
    hsv[..., 1] = s * (1 + (ks - 1) * rosu)
    hsv[..., 2] = v * (1 + (kl - 1) * rosu)
    return cv2.cvtColor(hsv, cv2.COLOR_HSV2RGB), rosu


# a rope halter seen flat on a wall, in screen pixels from its nail: the two cheeks, the crown, the nose band, the lead
CAPASTRU = [
    [(0, 0), (-5, 6), (-9, 17), (-9.5, 27)], [(0, 0), (5.5, 6), (9, 16), (9.5, 26)],
    [(-9, 18), (-3, 22), (4, 22), (9, 17)],
    [(-9.5, 27), (-6, 35), (0, 38), (6, 35), (9.5, 26)], [(-9.5, 27), (-4, 30.5), (4, 30.5), (9.5, 26)],
    [(0, 38), (1.5, 45), (-1, 53), (1, 61)],
]


def neteda(pct, n=60):
    """A smooth line through the points (Catmull-Rom)."""
    p = np.float32([pct[0]] + list(pct) + [pct[-1]])
    out = []
    for i in range(1, len(p) - 2):
        t = np.linspace(0, 1, n, endpoint=False)[:, None]
        a, b, c, d = p[i - 1], p[i], p[i + 1], p[i + 2]
        out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3))
    return np.concatenate(out + [p[-1:]])


def capastru(rgb, x, y, scara, culoare, kp):
    """A rope halter drawn on its nail: twisted strands lit from the left, a soft shadow on the wall behind."""
    h, w = rgb.shape[:2]
    k, s4 = kp[0] * scara, 4
    r = int(80 * k)
    x0, y0 = int(x * kp[0]) - r, int(y * kp[1]) - int(12 * k)
    x0, y0 = max(0, x0), max(0, y0)
    x1, y1 = min(w, x0 + 2 * r), min(h, y0 + int(90 * k))
    W, H = (x1 - x0) * s4, (y1 - y0) * s4
    strat, plin = np.zeros((H, W, 3), np.float32), np.zeros((H, W), np.float32)
    ox, oy = (x * kp[0] - x0) * s4, (y * kp[1] - y0) * s4
    lat = 2.7 * k * s4                                   # the rope is under three pixels wide on the screen
    for linie in CAPASTRU:
        q = neteda(linie) * k * s4 + np.float32([ox, oy])
        lung = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(q, axis=0).T))])
        for (px, py), L in zip(q, lung):
            rasucire = 0.92 + 0.08 * np.sin(2 * np.pi * L / (2.6 * k * s4))
            cv2.circle(strat, (int(px), int(py)), int(lat / 2), [float(c * 0.62 * rasucire) for c in culoare], -1, cv2.LINE_AA)
            cv2.circle(plin, (int(px), int(py)), int(lat / 2), 1.0, -1, cv2.LINE_AA)
        for (px, py), L in zip(q, lung):                     # the lit side
            rasucire = 0.91 + 0.09 * np.sin(2 * np.pi * L / (2.6 * k * s4) + 0.9)
            cv2.circle(strat, (int(px - lat * 0.13), int(py - lat * 0.13)), max(1, int(lat * 0.27)),
                       [float(c * rasucire) for c in culoare], -1, cv2.LINE_AA)
    for px, py in ((-9.5, 27), (9.5, 26), (0, 38)):         # the knots
        c = (int(ox + px * k * s4), int(oy + py * k * s4))
        cv2.circle(strat, c, int(lat * 0.72), [float(v * 0.72) for v in culoare], -1, cv2.LINE_AA)
        cv2.circle(plin, c, int(lat * 0.72), 1.0, -1, cv2.LINE_AA)
    c = (int(ox), int(oy))                                    # the nail
    cv2.circle(strat, c, int(1.9 * k * s4), (0.16, 0.15, 0.15), -1, cv2.LINE_AA)
    cv2.circle(strat, (c[0] - s4, c[1] - s4), int(0.7 * k * s4), (0.42, 0.40, 0.38), -1, cv2.LINE_AA)
    cv2.circle(plin, c, int(1.9 * k * s4), 1.0, -1, cv2.LINE_AA)
    strat = cv2.resize(strat, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA)
    plin = cv2.resize(plin, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA)
    loc = rgb[y0:y1, x0:x1]
    umbra = cv2.GaussianBlur(cv2.warpAffine(plin, np.float32([[1, 0, 2.2 * k], [0, 1, 2.6 * k]]), (x1 - x0, y1 - y0)),
                             (0, 0), 1.3 * k)
    loc = loc * (1 - 0.62 * np.clip(umbra, 0, 1))[..., None]
    rgb = rgb.copy()
    rgb[y0:y1, x0:x1] = loc * (1 - plin[..., None]) + strat
    m = np.zeros((h, w), np.float32)
    m[y0:y1, x0:x1] = np.clip(plin + umbra, 0, 1)
    return np.clip(rgb, 0, 1), m


# half the width of a boot's sole along its length (heel at -0.5, tip at 0.5), in lengths of the boot
TALPA = np.float32([(-0.5, 0.0), (-0.475, 0.075), (-0.42, 0.112), (-0.3, 0.12), (-0.2, 0.1), (-0.12, 0.096), (0.0, 0.13),
                    (0.14, 0.162), (0.27, 0.166), (0.38, 0.14), (0.46, 0.088), (0.5, 0.0)])


def urma(rgb, p, kp, w, h):
    """A boot print pressed in the mud: the heel apart from the sole, ribs across the sole, a dark hollow whose near lip,
    raised by the weight, catches the light. The mud keeps its own grain."""
    x, y = (float(v) * k for v, k in zip(p[0].split(','), kp))
    t, lung = np.deg2rad(float(p[1])), float(p[2]) * kp[0]
    parte, putere = (-1 if p[3] == 's' else 1), float(p[4])
    turtire = float(p[5]) if len(p) > 5 else 0.45
    moale = float(p[6]) * kp[0] if len(p) > 6 else 0.0
    s4, r = 4, int(0.85 * lung)
    x0, y0, x1, y1 = max(0, int(x) - r), max(0, int(y) - r), min(w, int(x) + r), min(h, int(y) + r)
    gy, gx = np.mgrid[0:(y1 - y0) * s4, 0:(x1 - x0) * s4].astype(np.float32) / s4
    gx, gz = gx + x0 - x, -(gy + y0 - y) / turtire               # on the ground: to the right, into the distance
    rng = np.random.default_rng(int(x) * 31 + int(y))
    zg = [cv2.resize(rng.standard_normal((n, n)).astype(np.float32), gx.shape[::-1], interpolation=cv2.INTER_CUBIC)
          for n in (9, 9, 26)]
    u = (gx * np.cos(t) + gz * np.sin(t)) / lung + 0.010 * zg[0]
    v = (-gx * np.sin(t) + gz * np.cos(t)) / lung * parte + 0.008 * zg[1]
    v = v - 0.028 * np.cos(np.clip(u, -0.5, 0.5) * np.pi) + 0.010
    lat = np.interp(u, TALPA[:, 0], TALPA[:, 1]).astype(np.float32)
    m = np.clip((lat - np.abs(v)) / 0.022, 0, 1).astype(np.float32)
    adanc = np.interp(u, [-0.5, -0.225, -0.185, -0.12, -0.05, 0.5], [1.0, 1.0, 0.35, 0.35, 0.86, 0.86]).astype(np.float32)
    adanc = adanc - 0.28 * np.clip(np.cos(2 * np.pi * u / 0.105) * 2, 0, 1) * (u > -0.05)
    gol = np.clip(m * adanc * (1 + 0.22 * zg[2]), 0, 1.3).astype(np.float32)
    gol = cv2.GaussianBlur(gol, (0, 0), 0.012 * lung * s4)
    # the mud pushed out all round, more of it on the viewer's side, uneven
    sx, sy = 0.075 * lung * s4, 0.075 * lung * s4 * max(turtire, 0.6)
    buza = np.clip(cv2.GaussianBlur(m, (0, 0), sigmaX=sx, sigmaY=sy) - m, 0, 1)
    jos = cv2.warpAffine(m, np.float32([[1, 0, 0], [0, 1, 0.055 * lung * s4]]), (m.shape[1], m.shape[0]))
    aproape = np.clip(cv2.GaussianBlur(jos, (0, 0), 0.03 * lung * s4) - m, 0, 1)
    buza = (0.5 * buza + 0.75 * aproape) * np.clip(1 + 0.55 * zg[2], 0.1, 2)
    f = np.minimum(np.exp(putere * (1.05 * buza - 1.2 * gol)), 1.35).astype(np.float32)      # mud, not water: no white lips
    f = cv2.resize(f, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA)
    if moale:
        f = cv2.GaussianBlur(f, (0, 0), moale)
    rgb = rgb.copy()
    rgb[y0:y1, x0:x1] = np.clip(rgb[y0:y1, x0:x1] * f[..., None], 0, 1)
    atins = np.zeros((h, w), np.float32)
    atins[y0:y1, x0:x1] = cv2.resize(m, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA)
    return rgb, atins


def fapta(rgb, alfa, cheie, p, kp, w, h, rng):
    """One line of the recipe; returns the picture and the place it touched."""
    if cheie == 'copiaza':
        return copiaza(rgb, p, kp, w, h)
    if cheie == 'capastru':
        x, y = (float(v) for v in p[0].split(','))
        c = np.float32([float(v) for v in p[2].split(',')]) / 255 if len(p) > 2 else np.float32([0.72, 0.56, 0.37])
        return capastru(rgb, x, y, float(p[1]), c, kp)
    if cheie == 'urma':
        return urma(rgb, p, kp, w, h)
    if cheie == 'estompeaza':
        return estompeaza(rgb, cp.masca(p[0], w, h, 0, kp=kp), float(p[1]) * kp[0], float(p[2]) if len(p) > 2 else 1.0)
    if cheie == 'brun':
        return brun(rgb, cp.masca(p[0], w, h, 2 * kp[0], kp=kp), float(p[1]), float(p[2]), float(p[3]) if len(p) > 3 else 1.0)
    if cheie == 'stinge':
        return stinge(rgb, cp.masca(p[0], w, h, (float(p[2]) if len(p) > 2 else 3) * kp[0], kp=kp), float(p[1]), kp[0])
    if cheie == 'lumineaza':
        m = cp.masca(p[0], w, h, (float(p[2]) if len(p) > 2 else 6) * kp[0], kp=kp)
        return np.clip(rgb * (1 + (float(p[1]) - 1) * m)[..., None], 0, 1), m
    if cheie == 'coloreaza':
        m = cp.masca(p[0], w, h, (float(p[2]) if len(p) > 2 else 6) * kp[0], kp=kp)
        lum = (rgb @ GRI)[..., None]
        return np.clip(lum + (rgb - lum) * (1 + (float(p[1]) - 1) * m)[..., None], 0, 1), m
    if cheie == 'clona':
        pana = (float(p[2]) if len(p) > 2 and p[2] != 'brut' else 2) * kp[0]
        m = cp.masca(p[0], w, h, pana, kp=kp)
        dx, dy = (float(v) * k for v, k in zip(p[1].split(','), kp))
        return cp.clona(rgb, alfa, m, dx, dy, False, pana, p[-1] == 'brut')[0], m
    if cheie == 'petic':
        pana = (float(p[2]) if len(p) > 2 else 6) * kp[0]
        m = cp.masca(p[1], w, h, pana, kp=kp)
        alta = np.asarray(Image.open(p[0]).convert('RGB').resize((w, h), Image.LANCZOS), np.float32) / 255
        return cp.petic(rgb, alfa, alta, m, pana), m
    if cheie == 'potoleste':
        m = cp.masca(p[0], w, h, (float(p[2]) if len(p) > 2 else 8) * kp[0], kp=kp)
        return cp.potoleste(rgb, m, float(p[1]), kp[0]), m
    if cheie == 'nuanta':
        m = cp.masca(p[0], w, h, (float(p[3]) if len(p) > 3 else 3) * kp[0], kp=kp)
        c = np.float32([float(v) for v in p[1].split(',')]) / 255
        tinta = np.clip((rgb @ GRI)[..., None] * (c / max(float(c @ GRI), 1e-3))[None, None], 0, 1)
        k = (float(p[2]) * m)[..., None]
        return rgb * (1 - k) + tinta * k, m
    if cheie == 'umple':
        m = cp.masca(p[0], w, h, (float(p[2]) if len(p) > 2 else 3) * kp[0], kp=kp)
        c = np.float32([float(v) for v in p[1].split(',')]) / 255
        g = cv2.GaussianBlur(rng.standard_normal((h, w)).astype(np.float32), (0, 0), 1.2)
        strat = np.clip(c[None, None] * (1 + 0.14 * g / max(float(g.std()), 1e-6))[..., None], 0, 1)
        return rgb * (1 - m[..., None]) + strat * m[..., None], m
    raise SystemExit(f'rând necunoscut în rețetă: {cheie}={"|".join(p)}')


def main():
    ap = argparse.ArgumentParser(description='Termină o zonă venită de la un model, după o rețetă.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    rgb = np.asarray(Image.open(a.intrare).convert('RGB'), np.float32) / 255
    h, w = rgb.shape[:2]
    kp, alfa = (w / mb.W, h / mb.H), np.ones((h, w), np.float32)
    inainte, atins, rng = rgb.copy(), np.zeros((h, w), np.float32), np.random.default_rng(7)
    opt = {'saturatie': 1.0, 'lumina': 1.0, 'contrast': 0.0, 'claritate': 0.0, 'adancime': 0.0}
    with open(a.reteta, encoding='utf-8') as f:
        for rand in f:
            rand = rand.strip()
            if not rand or rand.startswith('#') or '=' not in rand:
                continue
            cheie, val = (t.strip() for t in rand.split('=', 1))
            if cheie in ta.CHEI:                                      # the trees on the horizon, last of all
                continue
            if cheie in opt:
                opt[cheie] = float(val)
                continue
            rgb, m = fapta(rgb, alfa, cheie, [t.strip() for t in val.split('|')], kp, w, h, rng)
            rgb = rgb.astype(np.float32)
            atins = np.maximum(atins, m)
    rgb = mb.la_marime(np.dstack([np.clip(rgb, 0, 1), alfa]).astype(np.float32), mb.W, mb.H)[..., :3]
    unu = np.ones(rgb.shape[:2], np.float32)
    lum = (rgb @ GRI)[..., None]
    rgb = np.clip((lum + (rgb - lum) * opt['saturatie']) * opt['lumina'], 0, 1)
    if opt['adancime'] > 0:
        rgb = rgb * (1 - opt['adancime'] * np.exp(-(rgb @ GRI) / 0.12))[..., None]
    if opt['contrast'] > 0:
        rgb = cp.contrastul(rgb, unu, 1.0, 0.0, opt['contrast'])
    if opt['claritate'] > 0:
        rgb, f = cp.la_claritate(rgb, unu, 1.0, opt['claritate'], 'zona', 1.0)
        print(f'contrastul mărunt ridicat: ×{f:.2f}')
    toamna = ta.lista(a.reteta)
    if toamna['arbori'] or toamna['ruginiu']:
        rgb = ta.aplica(np.clip(rgb, 0, 1).astype(np.float32), toamna)
    Image.fromarray((np.clip(rgb, 0, 1) * 255 + 0.5).astype(np.uint8)).save(a.iesire, optimize=True)
    if a.verifica:
        v = cv2.resize(inainte, (mb.W, mb.H), interpolation=cv2.INTER_AREA)
        t = cv2.resize(atins, (mb.W, mb.H), interpolation=cv2.INTER_AREA) > 0.3
        v[cv2.morphologyEx(t.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0] = (0, 1, 0)
        Image.fromarray((np.clip(np.concatenate([v, rgb], 0), 0, 1) * 255).astype(np.uint8)).save(a.verifica, quality=90)
    mb.arata(a.iesire, mb.masoara(a.iesire, 'zona'), 'zona')


if __name__ == '__main__':
    main()
