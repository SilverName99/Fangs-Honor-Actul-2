"""O noapte făcută de model peste o zi de-a noastră (aceleași forme, dar cu umbre de zi și încă prea caldă) devine
noapte de-a Baumului: umbrele aruncate dispar, iar lumina, contrastul și culorile ajung cele ale unei perechi din
Actul 1. Spre deosebire de noapte_ca_baum.py, care pleacă de la zi, aici verdele, brunul și cremul rămân cum le-a pus
modelul, doar mutate în răceala nopții Baumului; și rămâne ce s-a schimbat noaptea (animalele culcate, o curte goală).

    python Tools/img/noapte_din_model.py model.png noapte.png --reteta piesa_x_noapte.txt --forma piesa_zi.png

--forma e piesa de zi: noaptea ia exact conturul ei. Rețeta: câte o opțiune pe rând, „cheie=valoare”; rândurile cu #
sunt note; o cheie se poate repeta. Punctele sunt în pixelii piesei; „+” leagă poligoane, „;” scoate din ele.
- pereche=<zi>|<noapte>        perechea din Actul 1 de la care se iau lumina, contrastul și culorile;
- foaie=x,y[|r,g,b]            model.png e o foaie cu mai multe piese: aici, colțul de sus din stânga al piesei de zi pe
                               foaia trimisă modelului, și culoarea fundului ei. Piesa e tăiată și pusă exact peste zi;
- clona=<poligon>|dx,dy[|pană]     acoperă locul cu ce e la distanța dx,dy, în poza modelului;
- muta=<poligon>|x,y|K[|pană]      copiază ce e în poligon, mărit de K ori (K negativ: întors în oglindă), cu mijlocul de
                               jos la x,y;
- umbra=, ca-lumina=, acopera=   umbra zilei scoasă de pe un zid, un acoperiș sau pământ, cu marginea ei cu tot; o
                               suprafață adusă la lumina alteia; o pată acoperită cu ce e alături. Cum se scriu:
                               umbra_zilei.py. Se fac după clona și muta, în ordinea din rețetă;
- neteda=<poligon>[@pană[,rest]]   lumină la fel peste tot, fără umbra aruncată (vezi noapte_ca_baum.py);
- ton-ca=<A> ~ <B>             A ia nuanța lui B (un loc rămas albastru după ce s-a ridicat umbra de pe el);
- nuanta=<poligon>|cald,verde[|pană]   mută nuanța locului (0.2,0 = mai cald; 0,0.05 = mai verde), după ce a ajuns noapte;
- piatra=<poligon>|K[|pană]    piatra ieșită prea albastră: cât de albastră poate fi, ca (albastru−roșu)/albastru; peste K
                               se strânge spre gri (zidurile fierăriei din Baum: 0.47, iar vârful 0.58);
- din-zi=<poligon>|r,g,b[|K]   locul din poligon vine din piesa de zi, stins (un steag pe care modelul l-a pierdut):
                               pânza ia noaptea culoarea r,g,b, iar lemnul și aurul rămân cu lumina ×K (0.33);
- pamant=<poligon>|r,g,b[|contrast[|pană[|felurime[|lat]]]]   pământul vine din piesa de zi, cu desenul lui, când modelul l-a
                               umplut de pete albe: media lui devine r,g,b, desenul mărunt ×contrast (de la zi la
                               noapte, la Baum: ×1,1–1,9), iarba rămâne verde. felurime = cât rămâne din felurimea
                               culorilor zilei (0.9; 0.2 unde ziua erau dungi galbene de soare); lat = scris doar unde
                               umbrele zilei erau dungi înguste, cu margini: se șterge ce e mai lat de atâția pixeli;
- zi-umbra=, zi-ca-lumina=, zi-acopera=, zi-neteda=   umbrele scoase întâi din ziua de unde vine pământul (se scriu ca
                               umbra=, ca-lumina=, acopera=, neteda=; se fac în ordinea din rețetă);
- animal=<poligon>[|K]         un animal care stă în picioare și noaptea, din piesa de zi: poligonul e conturul lui. Se
                               stinge cum se sting vacile din ferma Baumului (brunul rămâne brun, albul se face
                               gri-albastru, lumina ×K, 0.30) și primește o umbră mică pe pământ, sub copite;
- lumina=, rb=                 luminozitatea și roșu/albastru; nescrise, sunt ale perechii;
- culoare=K                    cât din felurimea culorilor are, față de pereche (1 = cât ea);
- tonuri=, contrast=           cât se apropie împărțirea luminii și contrastul mărunt de ale perechii (0–1);
- ridica=<poligon>|K[|pană], potoleste=<poligon>|V, apa=<poligon>|r,g,b, sclipiri=V   ca la noapte_culori.py;
- fara-sclipiri=<poligon>      unde nu se pun sclipiri (muchiile unui gard, pământul).

La sfârșit scrie cifrele și cât e verde sau brun, lângă pereche.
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
import noapte_ca_baum as nb  # noqa: E402
import noapte_culori as nc  # noqa: E402
import umbra_zilei as uz  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])
MULTE = ('clona', 'muta', 'neteda', 'ton-ca', 'nuanta', 'piatra', 'din-zi', 'pamant', 'animal', 'ridica', 'potoleste', 'apa',
         'fara-sclipiri')


def piatra(rgb, m, k_max):
    """Stone that came out indigo: how blue it is, (blue - red) / blue, is squeezed under a ceiling; the light stays."""
    lum = np.maximum(rgb @ GRI, 1e-4)
    r, b = rgb[..., 0], np.maximum(rgb[..., 2], 1e-4)
    s = (b - r) / b
    jos, loc = 0.75 * k_max, 0.35 * k_max                # untouched under `jos`; the rest bends towards jos + loc
    t = np.where(s > jos, jos + loc * np.tanh((s - jos) / loc), s)
    f = np.where(s > jos, t * lum / np.maximum((b - r) - t * (b - lum), 1e-4), 1.0)
    f = 1 + (np.clip(f, 0, 1) - 1) * m
    return np.clip(lum[..., None] + (rgb - lum[..., None]) * f[..., None], 0, 1)


def reteta(cale):
    r = {k: [] for k in MULTE + ('umbre', 'zi')}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if not linie or linie.startswith('#'):
                continue
            cheie, _, val = (t.strip() for t in linie.partition('='))
            if cheie in MULTE:
                r[cheie].append(val)
            elif cheie in uz.CHEI:
                r['umbre'].append((cheie, val))
            elif cheie[:3] == 'zi-' and cheie[3:] in uz.CHEI + ('neteda',):
                r['zi'].append((cheie[3:], val))
            else:
                r[cheie] = val
    return r


def din_foaie(foaie, zi, text):
    """One piece out of the model's sheet, laid exactly over the day piece (an affine fit on the edges of both)."""
    bucati = text.split('|')
    x, y = (int(v) for v in bucati[0].split(','))
    fund = np.float32([float(v) for v in bucati[1].split(',')] if len(bucati) > 1 else [20, 25, 31]) / 255
    h, w = zi.shape[:2]
    mg = 24
    H, W = foaie.shape[:2]
    x0, y0, x1, y1 = max(0, x - mg), max(0, y - mg), min(W, x + w + mg), min(H, y + h + mg)
    a = np.ones((y1 - y0, x1 - x0, 3), np.float32) * fund
    al = zi[..., 3:]
    a[y - y0:y - y0 + h, x - x0:x - x0 + w] = zi[..., :3] * al + fund * (1 - al)

    def muchii(c):
        g = cv2.GaussianBlur(np.log(c @ GRI + 0.03).astype(np.float32), (0, 0), 1.0)
        return np.minimum(np.hypot(cv2.Sobel(g, cv2.CV_32F, 1, 0), cv2.Sobel(g, cv2.CV_32F, 0, 1)), 1.2)

    b = foaie[y0:y1, x0:x1, :3]
    cc, M = cv2.findTransformECC(muchii(a), muchii(b), np.float32([[1, 0, 0], [0, 1, 0]]), cv2.MOTION_AFFINE,
                                 (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 300, 1e-7), None, 5)
    r = cv2.warpAffine(b, M, (x1 - x0, y1 - y0), flags=cv2.INTER_CUBIC | cv2.WARP_INVERSE_MAP,
                       borderMode=cv2.BORDER_REPLICATE)
    print(f'potrivire peste zi: {cc:.3f}; mutare {M[0, 2]:.2f},{M[1, 2]:.2f} px')
    return np.clip(r[y - y0:y - y0 + h, x - x0:x - x0 + w], 0, 1)


def clona(rgb, text, w, h):
    bucati = text.split('|')
    dx, dy = (int(v) for v in bucati[1].split(','))
    m = cv2.GaussianBlur(nb.masca_poligoane(bucati[0], w, h).astype(np.float32), (0, 0),
                         float(bucati[2]) if len(bucati) > 2 else 4)[..., None]
    sursa = cv2.warpAffine(rgb, np.float32([[1, 0, -dx], [0, 1, -dy]]), (w, h), borderMode=cv2.BORDER_REPLICATE)
    return rgb * (1 - m) + sursa * m


def muta(rgb, sursa, text, w, h):
    bucati = text.split('|')
    m = nb.masca_poligoane(bucati[0], w, h).astype(np.float32)
    m = cv2.GaussianBlur(m, (0, 0), float(bucati[3]) if len(bucati) > 3 else 1.5)
    ys, xs = np.nonzero(m > 0.5)
    cx, jos = (xs.min() + xs.max()) / 2, ys.max()
    x, y = (float(v) for v in bucati[1].split(','))
    k = float(bucati[2])
    M = np.float32([[k, 0, x - k * cx], [0, abs(k), y - abs(k) * jos]])
    s = cv2.warpAffine(sursa, M, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)
    p = cv2.warpAffine(m, M, (w, h), flags=cv2.INTER_LINEAR)[..., None]
    return np.clip(rgb * (1 - p) + s * p, 0, 1)


def axe(rgb):
    """Two axes of colour, free of light: warm-cold (red over blue) and green (green over the mean of the two)."""
    l = np.log(np.maximum(rgb, 2 / 255.0))
    return l[..., 0] - l[..., 2], l[..., 1] - 0.5 * (l[..., 0] + l[..., 2])


def din_axe(u, v, lum):
    """The colour with these axes and this light."""
    out = np.dstack([np.exp(0.5 * u), np.exp(v), np.exp(-0.5 * u)])
    return (out / (out @ GRI)[..., None] * lum[..., None]).astype(np.float32)


def animal(rgb, zi, text, w, h):
    """An animal on its feet at night: the day's drawing, dimmed as the cows of Baum's farm are from day to night."""
    bucati = text.split('|')
    k = float(bucati[1]) if len(bucati) > 1 else 0.30
    m = nb.masca_poligoane(bucati[0], w, h).astype(np.float32)
    ys = np.nonzero(m > 0.5)[0]
    jos, inalt = float(ys.max()), float(ys.max() - ys.min())
    turtit = cv2.warpAffine(m, np.float32([[1, 0, 0], [0, 0.16, jos - 0.16 * jos - 0.03 * inalt]]), (w, h))
    umbra = cv2.GaussianBlur(turtit, (0, 0), 0.035 * inalt) * 0.5       # its body laid flat on the ground, very soft
    u = np.clip(1.08 * axe(zi)[0] - 1.15, -0.68, 0.45)                  # the law measured on the cows: brown stays
    corp = din_axe(u, -0.06 * u, np.maximum(zi @ GRI, 1e-4) * k)      # brown, white turns blue-grey
    p = cv2.GaussianBlur(m, (0, 0), 0.7)[..., None]
    return np.clip(rgb * (1 - umbra[..., None]) * (1 - p) + corp * p, 0, 1)


def netezita(rgb, t, w, h, k, v):
    """One neteda= line: <polygon>[@feather[,rest]]; returns the picture and the region."""
    pana, rest = 0.0, 0.0
    if '@' in t:
        t, coada = t.rsplit('@', 1)
        coada = [float(x) for x in coada.split(',')]
        pana, rest = coada[0], (coada[1] if len(coada) > 1 else 0.0)
    m = nb.masca_poligoane(t, w, h) & v
    return nb.neteda(rgb, m, k, fete=0.0, contrast=0.35, pana=pana, rest=rest, unde=v, spune=print), m


def pamant(rgb, zi, text, w, h, v, k):
    """Bare ground as the day painted it, under Baum's night: its mean becomes the given colour, little is left of the
    wide light, the fine drawing is a little stronger; what is greener or yellower than the rest stays so."""
    bucati = text.split('|')
    m = nb.masca_poligoane(bucati[0], w, h) & v
    ton = np.float32([float(x) for x in bucati[1].split(',')]) / 255
    contrast = float(bucati[2]) if len(bucati) > 2 else 1.3
    pana = float(bucati[3]) if len(bucati) > 3 else 0.8
    felurime = float(bucati[4]) if len(bucati) > 4 else 0.9
    lat = float(bucati[5]) if len(bucati) > 5 else 0.0
    lt = float(ton @ GRI)
    l = np.log(np.maximum(zi @ GRI, 2 / 255.0)).astype(np.float32)
    p = m.astype(np.float32)
    if lat:                                                         # stripes of shade: their edges must go with them
        _, eti = cv2.distanceTransformWithLabels((~m).astype(np.uint8), cv2.DIST_L2, 3, labelType=cv2.DIST_LABEL_PIXEL)
        iy, ix = np.nonzero(m)
        harta = np.zeros(eti.max() + 1, np.int64)
        harta[eti[iy, ix]] = np.arange(len(iy))
        q8 = np.clip((l[iy, ix][harta[eti]] / 5.6 + 1) * 255 + 0.5, 0, 255).astype(np.uint8)    # the ground alone counts
        larg = cv2.GaussianBlur((cv2.medianBlur(q8, 2 * int(lat) + 1).astype(np.float32) / 255 - 1) * 5.6, (0, 0), 0.8)
    else:
        larg = cv2.GaussianBlur(l * p, (0, 0), 22 * k) / np.maximum(cv2.GaussianBlur(p, (0, 0), 22 * k), 1e-3)
    # open ground is lighter than the one by a wall, a trough, a fence: all the wide light a yard of Baum's has at night
    liber = 1 - np.exp(-cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5) / (34 * k))
    x = (0.3 if lat else 0.45) * (larg - float(larg[m].mean())) + contrast * (l - larg) + 0.35 * (liber - 1)
    x = x - float(np.median(x[m]))
    x = np.where(x > 0.45, 0.45 + 0.45 * np.tanh((x - 0.45) / 0.45), np.maximum(x, -1.8))      # no white specks
    u, g = axe(cv2.GaussianBlur(zi, (0, 0), 0.6))
    u0, g0 = axe(ton[None, None])
    # the lit grains are bluer than the gaps between them, as there
    un = float(u0[0, 0]) + np.clip(felurime * (u - float(np.median(u[m]))), -0.35, 0.35) - 0.16 * np.clip(x, -1, 0.8)
    dg = g - float(np.median(g[m]))                             # grass is well over the green of the ground beside it
    gn = float(g0[0, 0]) + np.clip(felurime * dg + (1.1 - felurime) * np.maximum(dg - 0.07, 0), -0.06, 0.22)
    nou = din_axe(un, gn, np.exp(x))
    nou = nou * (lt / max(float((nou @ GRI)[m].mean()), 1e-6))
    q = cv2.GaussianBlur(p, (0, 0), pana)[..., None]
    return np.clip(rgb * (1 - q) + nou * q, 0, 1)


def cuantile(x, w, q):
    i = np.argsort(x)
    c = np.cumsum(w[i])
    return np.interp(np.array(q) * c[-1], c, x[i])


def culorile(rgb, v, pn, vp, cat):
    """The colours of the picture are moved onto those of the pair's night: the same middle, the same spread."""
    lum = np.maximum(rgb @ GRI, 1e-4)
    lp = np.maximum(pn @ GRI, 1e-4)
    m, mp = v & (lum > 10 / 255.0), vp & (lp > 10 / 255.0)
    neted = cv2.GaussianBlur(rgb, (0, 0), 0.8)
    noi = []
    for x, xm, xp in zip(axe(rgb), axe(neted), axe(cv2.GaussianBlur(pn, (0, 0), 0.8))):
        a, b = cuantile(xm[m], lum[m], (0.1, 0.5, 0.9)), cuantile(xp[mp], lp[mp], (0.1, 0.5, 0.9))
        s = np.clip([(b[1] - b[0]) / max(a[1] - a[0], 1e-3), (b[2] - b[1]) / max(a[2] - a[1], 1e-3)], 0.35, 1.5)
        s = s * cat
        d = x - a[1]
        noi.append(b[1] + np.where(d < 0, d * s[0], d * s[1]))
    return din_axe(noi[0], noi[1], lum)


def main():
    ap = argparse.ArgumentParser(description='O noapte a modelului, adusă la nopțile Baumului.')
    ap.add_argument('model')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--forma', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    r = reteta(a.reteta)
    zi = nb.incarca(a.forma)
    alfa = zi[..., 3]
    h, w = alfa.shape
    im = nb.incarca(a.model)
    if 'foaie' in r:
        rgb = din_foaie(im, zi, r['foaie'])
    else:
        rgb = cv2.resize(im[..., :3], (w, h), interpolation=cv2.INTER_AREA) if im.shape[:2] != (h, w) else im[..., :3]
    nb.CADRU[:] = [float(w), float(h)]
    k = h / 1080.0 * 0.75
    v = alfa > 0.9
    model = rgb.copy()
    pz, pn = nb.perechea(*[t.strip() for t in r['pereche'].split('|')])
    vp = (pz[..., 3] > 0.9) & (pn[..., 3] > 0.9)
    pn = pn[..., :3]
    pn_lum = pn @ GRI
    lumina = float(r.get('lumina', pn[vp].max(-1).mean()))
    rb = float(r.get('rb', pn[..., 0][vp].mean() / max(float(pn[..., 2][vp].mean()), 1e-6)))

    for t in r['clona']:
        rgb = clona(rgb, t, w, h)
    for t in r['muta']:
        rgb = muta(rgb, model, t, w, h)
    rgb = uz.aplica(rgb, r['umbre'], w, h, v, max(k, 0.55), print, zi[..., :3])
    regiuni = [nb.masca_poligoane(val.split('|')[0].split('~')[0], w, h) & v for _, val in r['umbre']]
    for t in r['neteda']:
        rgb, m = netezita(rgb, t, w, h, max(k, 0.55), v)
        regiuni.append(m)
    for t in r['ton-ca']:
        ta, tb = t.split('~')
        ma, mb_ = nb.masca_poligoane(ta, w, h) & v, nb.masca_poligoane(tb, w, h) & v
        regiuni += [ma, mb_]
        lum = np.maximum(rgb @ GRI, 1e-4)
        u, g = axe(cv2.GaussianBlur(rgb, (0, 0), 2.0))
        uu, gg = axe(rgb)
        p = cv2.GaussianBlur(ma.astype(np.float32), (0, 0), 1.5)
        su, sg = cv2.GaussianBlur(u, (0, 0), 6), cv2.GaussianBlur(g, (0, 0), 6)     # the broad tint only
        rgb = din_axe(uu + (np.median(u[mb_]) - su) * p, gg + (np.median(g[mb_]) - sg) * p, lum)

    rgb = culorile(rgb, v, pn, vp, float(r.get('culoare', 1.0)))
    tinta = pn_lum[vp]
    tot = np.ones((h, w), bool)
    rgb = nb.ca_tonurile(rgb, v, tot, tinta, float(r.get('tonuri', 1.0)))
    rgb, marire = nb.cu_contrastul(rgb, v, tot, pn_lum, vp, float(r.get('contrast', 1.0)), k)
    de_la = min(float(np.quantile(tinta, 0.99)), 0.46)
    rgb = nb.genunchi(rgb, v, de_la, 0.58)
    for t in r['nuanta']:
        bucati = t.split('|')
        du, dv = (float(x) for x in bucati[1].split(','))
        p = cv2.GaussianBlur(nb.masca_poligoane(bucati[0], w, h).astype(np.float32), (0, 0),
                             float(bucati[2]) if len(bucati) > 2 else 4)
        lum = np.maximum(rgb @ GRI, 1e-4)
        u, g = axe(rgb)
        rgb = din_axe(u + du * p, g + dv * p, lum)
    for t in r['din-zi']:
        bucati = [x.strip() for x in t.split('|')]
        m = nb.masca_poligoane(bucati[0], w, h)
        ton = np.float32([float(x) for x in bucati[1].split(',')]) / 255
        cat = float(bucati[2]) if len(bucati) > 2 else 0.33
        l = np.maximum(zi[..., :3] @ GRI, 1e-4)
        u, g = axe(zi[..., :3])
        panza = np.clip((0.1 - axe(cv2.GaussianBlur(zi[..., :3], (0, 0), 0.6))[0]) / 0.4, 0, 1)
        e = m & (panza > 0.5) & v
        rel = l / max(1e-4, float(np.median(l[e]))) if e.any() else l
        restul = din_axe(u * 0.45 - 0.10, g * 0.6, l * cat)          # wood, gold: dimmed, colder
        nou = ton * np.clip(rel, 0.3, 1.8)[..., None] * panza[..., None] + restul * (1 - panza[..., None])
        p = cv2.GaussianBlur(m.astype(np.float32), (0, 0), 0.8)[..., None]
        rgb = rgb * (1 - p) + nou * p
    rgb = nb.la_cifre(rgb, v, lumina, rb)
    rgb = nb.fara_rosu_in_negru(rgb, v)
    if r['pamant']:
        curat = zi[..., :3]                                     # the day, its shadows lifted off the ground
        for cheie, val in r['zi']:
            curat = netezita(curat, val, w, h, max(k, 0.55), v)[0] if cheie == 'neteda' else \
                uz.aplica(curat, [(cheie, val)], w, h, v, max(k, 0.55), print)
        for t in r['pamant']:
            rgb = pamant(rgb, curat, t, w, h, alfa > 0.02, max(k, 0.55))     # with its half-clear rim
    for t in r['piatra']:
        bucati = t.split('|')
        rgb = piatra(rgb, cv2.GaussianBlur(nb.masca_poligoane(bucati[0], w, h).astype(np.float32), (0, 0),
                                           float(bucati[2]) if len(bucati) > 2 else 1.5), float(bucati[1]))
    veche = rgb.copy()
    for t in r['ridica']:
        rgb = nc.ridica(rgb, t, w, h, 1.0)
    for t in r['potoleste']:
        rgb = nc.potoleste(rgb, t, w, h)
    for t in r['apa']:
        bucati = t.split('|')
        m = nb.masca_poligoane(bucati[0], w, h)
        ton = np.float32([float(x) for x in bucati[1].split(',')]) / 255
        u, _ = axe(cv2.GaussianBlur(model, (0, 0), 1.0))
        e = m & (u < -0.25)                                  # what the model painted blue: the mirrored sky
        if e.sum() > 20:
            g = cv2.GaussianBlur(cv2.morphologyEx(e.astype(np.uint8), cv2.MORPH_CLOSE, nb.disc(3)).astype(np.float32),
                                 (0, 0), 1.0) * m
            l = veche @ GRI
            rel = np.clip(l / max(1e-4, float(np.median(l[e]))), 0.3, 1.8)
            rgb = rgb * (1 - g[..., None]) + rel[..., None] * ton * g[..., None]
    for t in r['animal']:
        rgb = animal(rgb, zi[..., :3], t, w, h)
    if 'sclipiri' in r:
        fara = nb.masca_poligoane(' + '.join(r['fara-sclipiri']), w, h) if r['fara-sclipiri'] else None
        rgb = nc.sclipiri(rgb, v, float(r['sclipiri']), 1.0, fara)
    rgb = np.clip(rgb, 0, 1)
    Image.fromarray((np.dstack([rgb, alfa]) * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    if a.verifica:
        z = (np.clip(model * 1.6, 0, 1) * 255).astype(np.uint8)
        for m in regiuni:
            z[cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0] = (0, 255, 0)
        Image.fromarray(z).save(a.verifica, quality=92)
    print(f'contrastul mărunt ×{marire:.2f}; verde sau brun {nc.natura(rgb, v):.1f}% (perechea: {nc.natura(pn, vp):.1f}%); '
          f'cele mai luminoase 0,1%: {float(np.quantile((rgb @ GRI)[v], 0.999)) * 255:.0f}/255 '
          f'(perechea: {float(np.quantile(pn_lum[vp], 0.999)) * 255:.0f})')
    mb.arata(a.iesire, mb.masoara(a.iesire, 'piesa_noapte'), 'piesa_noapte')


if __name__ == '__main__':
    main()
