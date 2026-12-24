"""Umbra aruncată ziua de soare, scoasă de pe un zid, de pe un acoperiș sau de pe pământ. Noaptea, umbrele zilei nu mai
au de unde să vină, dar rămân în poză: pe zid se vede o margine dreaptă, cu piatra de trei ori mai luminoasă într-o
parte. Netezirea largă a luminii („neteda=”, noapte_ca_baum.py) nu le prinde când locul e mic sau amestecat (tencuială
și grinzi). Aici umbra e scoasă cum a fost pusă: de o parte și de alta a marginii e același zid, deci cât scade lumina
peste margine e chiar umbra; partea umbrită se ridică exact cu atât, pe fiecare culoare, iar marginea se topește cât de
lată e ea în poză.

Se cheamă în două feluri:

1. dintr-o rețetă de noapte (noapte_din_model.py), cu rândurile „umbra=” și „ca-lumina=” de mai jos;
2. singură, pe imaginea de zi din care unealta noapte_ca_baum.py face apoi noaptea:

    python Tools/img/umbra_zilei.py zi.png zi_fara_umbra.png --reteta zona_noapte_umbre.txt [--verifica v.jpg]

Rețeta: câte o linie „cheie=valoare”; # = notă. Punctele sunt în pixelii imaginii (la zone: 1920×1080); „+” leagă
poligoane, „;” scoate din ele.
- umbra=<regiune>|<umbra>[|cat[|pana[|rest]]]
      <regiune> = zidul (acoperișul, pământul) întreg, cu partea luminată și cu cea umbrită; <umbra> = poligonul umbrei:
      contează doar marginea lui dinăuntrul regiunii, în rest poate ieși oricât în afară. Marginea nu trebuie nimerită
      la pixel: unealta o caută la câțiva pixeli în jur. cat = unde se oprește lumina, între umbră (0) și soare (1): la 1
      se ridică doar umbra, la 0.5 se întâlnesc la mijloc. pana = câți pixeli se stinge regiunea spre afară (0.8; mai
      mult la pământ, unde regiunea n-are margine). rest = cât rămâne din lumina largă a regiunii după ce umbra a
      plecat (1 = toată; 0.4 = un zid care se întuneca spre colț ajunge aproape la fel peste tot).
- ca-lumina=<A> ~ <B>[|cat[|pana]]     A ia lumina și culoarea lui B, același material în altă parte (o pantă de acoperiș
      bătută ziua de soare, lângă cea umbrită; o dungă de pământ rămasă brună): o singură mutare pentru tot A, deci
      desenul lui rămâne. cat = cât din drum (1 = de tot).
- acopera=<poligon>|dx,dy[|pana]     locul primește ce e la distanța dx,dy (pământ curat, din curtea deja la fel de
      luminată): pentru petele care nu se mai îndreaptă.
- doar=<poligon>[|pana]     (numai ca unealtă singură) în afara lui, imaginea rămâne pixel cu pixel cea dată; cu
      --peste veche.png, cea veche: așa, dintr-o noapte refăcută se ia doar locul îndreptat, iar restul nu se atinge.

La fiecare umbră scrie de câte ori era mai luminoasă partea dinspre soare și cât a mai rămas (Baumul: sub 1,35).
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import noapte_ca_baum as nb  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])
JOS = 1 / 255.0
CHEI = ('umbra', 'ca-lumina', 'acopera')


def treapta(d, c, s):
    """How deep in the shadow a point is: 0 in the sun, 1 in the shade; `d` grows into the shadow, `s` = softness."""
    return 0.5 * (1 + np.tanh((d - c) / np.maximum(s, 1e-3)))


def potrivire(d, f, p, cs, ss):
    """The step (its place c and softness s) that explains best how the light f falls across the edge."""
    bun = (np.inf, 0.0, 1.0)
    for s in ss:
        for c in cs:
            t = treapta(d, c, s)
            wt = p.sum()
            mt, mf = (p * t).sum() / wt, (p * f).sum() / wt
            var = (p * (t - mt) ** 2).sum()
            if var < 1e-6:
                continue
            panta = (p * (t - mt) * (f - mf)).sum() / var
            if panta >= 0:                                      # the shade must be the darker side
                continue
            rest = (p * (f - mf - panta * (t - mt)) ** 2).sum() / wt
            if rest < bun[0]:
                bun = (rest, c, s)
    return bun


def distanta(u):
    """Signed distance to the edge of the mask, growing inwards, and for each point the nearest point of the edge."""
    inauntru = cv2.distanceTransform(u.astype(np.uint8), cv2.DIST_L2, 5)
    afara = cv2.distanceTransform((~u).astype(np.uint8), cv2.DIST_L2, 5)
    return np.where(u, inauntru - 0.5, -(afara - 0.5)).astype(np.float32)


def din_culoare(lg, ms, e, de_la, pana_la, banda, geo, k):
    """The edge pixel by pixel. The shade is bluer than the sun beside it and the stones of one wall differ among them
    mostly in light, so there is a mix of the three colours that tells sun from shade best (Fisher's discriminant);
    it is trusted only near the drawn edge, and only as far as it tells them apart."""
    a, b = ms & (e < -de_la) & (e > -pana_la), ms & (e > de_la) & (e < pana_la)
    if a.sum() < 40 or b.sum() < 40:
        return geo, 0.0
    xa, xb = lg[a], lg[b]
    ma, mb_ = np.median(xa, 0), np.median(xb, 0)
    cov = (np.cov(xa.T) + np.cov(xb.T)) / 2 + np.eye(3) * 1e-3
    dif = ma - mb_
    pond = np.linalg.solve(cov, dif)
    putere = float(np.sqrt(max(dif @ pond, 0)))                     # how far apart, in spreads: 2 = barely, 4 = clearly
    brut = ((ma - lg) @ pond / max(float(dif @ pond), 1e-6)).astype(np.float32)
    brut = cv2.medianBlur(np.clip(brut, -0.5, 1.5), 5 if k > 0.45 else 3)
    t = np.clip((brut - 0.12) / 0.76, 0, 1)
    t = cv2.GaussianBlur(t * t * (3 - 2 * t), (0, 0), 0.7)
    aproape = np.clip((banda - np.abs(e)) / (0.45 * banda), 0, 1)
    incredere = np.clip((putere - 1.6) / 1.6, 0, 1)
    return geo + (t - geo) * aproape * incredere, putere


def scoate(rgb, text, w, h, unde, k=1.0, spune=None, ghid=None):
    """One cast shadow lifted off one plane. `rgb` is a float picture (0..1), `unde` where it is opaque; `ghid` = the
    day picture, where the edge is looked for when `rgb` is already a night (its own picture, if not given)."""
    buc = [t.strip() for t in text.split('|')]
    m = nb.masca_poligoane(buc[0], w, h) & unde
    u = nb.masca_poligoane(buc[1], w, h)
    cat = float(buc[2]) if len(buc) > 2 else 1.0
    pana = float(buc[3]) if len(buc) > 3 else 0.8
    rest = float(buc[4]) if len(buc) > 4 else 1.0
    ys, xs = np.nonzero(m)
    if len(xs) == 0 or not (m & u).any() or not (m & ~u).any():
        raise SystemExit(f'umbra=: regiunea trebuie să aibă și soare, și umbră: „{text[:60]}”')
    mg = int(40 * k + 3 * pana)
    y0, y1, x0, x1 = max(0, ys.min() - mg), min(h, ys.max() + mg + 1), max(0, xs.min() - mg), min(w, xs.max() + mg + 1)
    sub, ms, us, uz = rgb[y0:y1, x0:x1], m[y0:y1, x0:x1], u[y0:y1, x0:x1], unde[y0:y1, x0:x1]
    lg = np.log(np.maximum(sub, JOS))
    lum = (lg @ GRI).astype(np.float32)
    lz = lg if ghid is None else np.log(np.maximum(ghid[y0:y1, x0:x1], JOS))
    lumz = (lz @ GRI).astype(np.float32)
    d = distanta(us)
    banda = 13 * k
    # the edge: where it is and how soft, first for all of it, then point by point along it (a drawn line is never
    # exactly on the painted one)
    ap = ms & (np.abs(d) < banda)
    py, px = np.nonzero(ap)
    dd, ff = d[ap], cv2.medianBlur(lumz, 5)[ap]
    cs = np.arange(-6, 6.01, 0.5) * k
    ss = np.array([0.6, 1.0, 1.5, 2.2, 3.2, 4.5, 6.0]) * max(k, 0.6)
    adanc = float(min(d[ms].max(), -d[ms].min()))       # a narrow band (of shade or of sun) cannot have a wide edge
    ss = ss[ss <= max(0.30 * adanc, ss[0])]
    _, c0, s0 = potrivire(dd, ff, np.ones_like(dd), cs, ss)
    marg = ms & (np.abs(d) < 1.0)
    my, mx = np.nonzero(marg)
    ales = np.arange(0, len(my), max(1, len(my) // 60))
    ancore = np.stack([mx[ales], my[ales]], 1).astype(np.float32)
    raza = 13.0 * k
    local = np.full(len(ancore), c0, np.float32)
    for i, (ax, ay) in enumerate(ancore):
        g = np.exp(-((px - ax) ** 2 + (py - ay) ** 2) / (2 * raza * raza))
        t = g > 0.05
        if t.sum() < 60:
            continue
        ct = c0 + np.arange(-4, 4.01, 0.5) * k
        rest0 = [potrivire(dd[t], ff[t], g[t], [c], [s0])[0] + 0.0012 * ((c - c0) / k) ** 2 for c in ct]
        if np.isfinite(min(rest0)):
            local[i] = ct[int(np.argmin(rest0))]
    yy, xx = np.mgrid[0:ms.shape[0], 0:ms.shape[1]].astype(np.float32)
    sus, jos = np.zeros_like(d), np.full_like(d, 1e-6)
    for (ax, ay), c in zip(ancore, local):
        g = np.exp(-((xx - ax) ** 2 + (yy - ay) ** 2) / (2 * raza * raza)) + 1e-7
        sus += g * c
        jos += g
    c = sus / jos
    s, putere = din_culoare(lz, ms, d - c, min(1.8 * s0 + 1.0, 0.6 * adanc), 1.8 * s0 + 1.0 + 11 * k,
                            2.2 * s0 + 4 * k, treapta(d, c, s0), k)
    # how much light the shadow takes, colour by colour: pairs of points facing each other across the edge
    neted = np.dstack([cv2.GaussianBlur(np.ascontiguousarray(lg[..., i]), (0, 0), 1.2 * max(k, 0.6)) for i in range(3)])
    gx, gy = cv2.Sobel(cv2.GaussianBlur(d, (0, 0), 2), cv2.CV_32F, 1, 0), cv2.Sobel(cv2.GaussianBlur(d, (0, 0), 2),
                                                                                   cv2.CV_32F, 0, 1)
    gn = np.maximum(np.hypot(gx, gy), 1e-6)
    e = d - c
    de_la, pana_la = min(1.8 * s0 + 1.0, 0.75 * adanc), 1.8 * s0 + 1.0 + 11 * k
    soare = ms & (e < -de_la) & (e > -pana_la)
    sy, sx = np.nonzero(soare)
    pas = -2 * e[soare]
    ox = np.round(sx + gx[soare] / gn[soare] * pas).astype(int)
    oy = np.round(sy + gy[soare] / gn[soare] * pas).astype(int)
    bun = (ox >= 0) & (ox < ms.shape[1]) & (oy >= 0) & (oy < ms.shape[0])
    sx, sy, ox, oy = sx[bun], sy[bun], ox[bun], oy[bun]
    bun = ms[oy, ox] & (e[oy, ox] > de_la * 0.7)
    sx, sy, ox, oy = sx[bun], sy[bun], ox[bun], oy[bun]
    if len(sx) < 30:                                                # a small place: the two sides, each by its middle
        ay, ax = np.nonzero(ms & (e < -de_la * 0.7) & (e > -pana_la))
        by, bx = np.nonzero(ms & (e > de_la * 0.7) & (e < pana_la))
        if len(ay) < 12 or len(by) < 12:
            raise SystemExit(f'umbra=: prea puțin loc de o parte sau de alta a marginii: „{text[:60]}”')
        ordine = lambda y, x: np.argsort(neted[y, x] @ GRI)[np.linspace(0, len(y) - 1, 60).astype(int)]
        oa, ob = ordine(ay, ax), ordine(by, bx)
        sx, sy, ox, oy = ax[oa], ay[oa], bx[ob], by[ob]
    dif = neted[sy, sx] - neted[oy, ox]
    ord_ = np.argsort(dif @ GRI)
    mijloc = ord_[len(ord_) // 5: len(ord_) - len(ord_) // 5]       # the middle 60%: joints and beams set aside
    castig = np.maximum(dif[mijloc].mean(0), 0)
    # the fine drawing of the shaded side brought to the strength it has in the sun
    larg = cv2.GaussianBlur(lum, (0, 0), 4 * k)
    fin = lum - larg
    es, eu = fin[ms & (e < -de_la) & (e > -3 * banda)], fin[ms & (e > de_la) & (e < 3 * banda)]
    scara = float(np.clip((es.std() / max(eu.std(), 1e-3)) ** 0.8, 0.65, 1.5)) if len(es) > 50 and len(eu) > 50 else 1.0
    # what comes out of a deep shade brings the grain of the picture with it: cleaned by how much it was lifted
    urcat = float(castig @ GRI) * cat
    curat = cv2.bilateralFilter(lum, -1, 0.22, 1.3 * max(k, 0.6))
    grai = (curat - lum) * min(max((urcat - 0.25) / 0.6, 0), 1) * 0.7
    aduna = castig[None, None] * (s - (1 - cat))[..., None] + ((fin * (scara - 1) + grai) * s)[..., None]
    if rest < 1:
        # the wide light and tint left in the region, taken towards their middle; they are read on the middle of the
        # material alone (a dark window in a wall does not make the stone round it brighter)
        nou = lg + castig[None, None] * (s - (1 - cat))[..., None]
        ln = nou @ GRI
        jos, sus = np.quantile(ln[ms], (0.28, 0.93))
        mat = (ms & (ln > jos) & (ln < sus)).astype(np.float32)
        pm = cv2.GaussianBlur(mat, (0, 0), 13 * k)
        for i in range(3):
            wide = cv2.GaussianBlur((nou[..., i] * mat).astype(np.float32), (0, 0), 13 * k) / np.maximum(pm, 1e-3)
            aduna[..., i] -= (1 - rest) * (wide - wide[mat > 0].mean()) * np.clip(pm / 0.05, 0, 1)
    moale = cv2.GaussianBlur(ms.astype(np.float32), (0, 0), max(pana, 0.3))
    if pana > 1.5:                                                  # an open side: fades outwards, full inside
        moale = np.clip(moale * 2, 0, 1)
    moale = moale * uz
    out = rgb.copy()
    out[y0:y1, x0:x1] = np.clip(np.exp(lg + aduna * moale[..., None]), 0, 1) * (sub > 0)
    if spune:
        l2 = np.dstack([cv2.GaussianBlur(np.log(np.maximum(out[y0:y1, x0:x1, i], JOS)), (0, 0), 1.2 * max(k, 0.6))
                        for i in range(3)])
        dupa = (l2[sy, sx] - l2[oy, ox])[mijloc].mean(0)
        spune(f'umbră scoasă: soarele era ×{np.exp(float(castig @ GRI)):.2f} (roșu ×{np.exp(castig[0]):.2f}, albastru '
              f'×{np.exp(castig[2]):.2f}), a rămas ×{np.exp(float(dupa @ GRI)):.2f}; marginea mutată cu '
              f'{float(np.median(local)):+.1f} px ({local.min():+.1f}..{local.max():+.1f}), lată de {2 * s0:.1f} px, '
              f'despărțirea {putere:.1f}; desenul mărunt ×{scara:.2f}')
    return out


def ca_lumina(rgb, text, w, h, unde, k=1.0, spune=None):
    """Region A brought to the light and the tint of region B: one gain for the whole of A."""
    buc = [t.strip() for t in text.split('|')]
    ta, tb = buc[0].split('~')
    ma, mb_ = nb.masca_poligoane(ta, w, h) & unde, nb.masca_poligoane(tb, w, h) & unde
    if not ma.any() or not mb_.any():
        raise SystemExit(f'ca-lumina=: o regiune e goală: „{text[:60]}”')
    cat = float(buc[1]) if len(buc) > 1 else 1.0
    pana = float(buc[2]) if len(buc) > 2 else 1.0
    lg = np.log(np.maximum(rgb, JOS))
    lum = cv2.GaussianBlur((lg @ GRI).astype(np.float32), (0, 0), 1.2 * k)

    def ton(m):
        """The middle of the material: neither the joints nor the rims."""
        jos, sus = np.quantile(lum[m], (0.30, 0.85))
        return lg[m & (lum >= jos) & (lum <= sus)].mean(0)

    castig = (ton(mb_) - ton(ma)) * cat
    moale = cv2.GaussianBlur(ma.astype(np.float32), (0, 0), max(pana, 0.3))[..., None] * unde[..., None]
    if spune:
        spune(f'regiune adusă la lumina alteia: ×{np.exp(float(castig @ GRI)):.2f} '
              f'(roșu ×{np.exp(castig[0]):.2f}, albastru ×{np.exp(castig[2]):.2f})')
    return np.clip(np.exp(lg + castig[None, None] * moale), 0, 1).astype(np.float32) * (rgb > 0)


def acopera(rgb, text, w, h):
    """A spot covered with what lies dx,dy away from it."""
    buc = [t.strip() for t in text.split('|')]
    dx, dy = (int(v) for v in buc[1].split(','))
    p = cv2.GaussianBlur(nb.masca_poligoane(buc[0], w, h).astype(np.float32), (0, 0),
                         float(buc[2]) if len(buc) > 2 else 2)[..., None]
    sursa = cv2.warpAffine(rgb, np.float32([[1, 0, -dx], [0, 1, -dy]]), (w, h), borderMode=cv2.BORDER_REPLICATE)
    return rgb * (1 - p) + sursa * p


def aplica(rgb, linii, w, h, unde, k=1.0, spune=None, ghid=None):
    """The lines of a recipe, in the order they are written: [(key, value), ...]."""
    for cheie, val in linii:
        if cheie == 'umbra':
            rgb = scoate(rgb, val, w, h, unde, k, spune, ghid)
        elif cheie == 'acopera':
            rgb = acopera(rgb, val, w, h)
        else:
            rgb = ca_lumina(rgb, val, w, h, unde, k, spune)
    return rgb


def main():
    ap = argparse.ArgumentParser(description='Scoate umbrele zilei dintr-o imagine din care se face noaptea.')
    ap.add_argument('imagine')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--peste', help='imaginea veche, păstrată în afara lui doar=')
    ap.add_argument('--verifica')
    a = ap.parse_args()
    linii, doar = [], None
    with open(a.reteta, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if not linie or linie.startswith('#'):
                continue
            cheie, _, val = (t.strip() for t in linie.partition('='))
            if cheie == 'doar':
                doar = val
            elif cheie in CHEI:
                linii.append((cheie, val))
            else:
                raise SystemExit(f'cheie necunoscută: {cheie}')
    im = nb.incarca(a.imagine)
    h, w = im.shape[:2]
    nb.CADRU[:] = [float(w), float(h)]
    veche = im[..., :3] if not a.peste else nb.incarca(a.peste)[..., :3]
    unde = im[..., 3] > 0.9
    rgb = aplica(im[..., :3].copy(), linii, w, h, unde, max(h / 1080.0, 0.5), print)
    if doar:
        buc = doar.split('|')
        p = cv2.GaussianBlur(nb.masca_poligoane(buc[0], w, h).astype(np.float32), (0, 0),
                             float(buc[1]) if len(buc) > 1 else 1.0)[..., None]
        rgb = veche * (1 - p) + rgb * p
    out = (np.dstack([rgb, im[..., 3]]) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(out if (out[..., 3] < 255).any() else out[..., :3]).save(a.iesire, optimize=True)
    if a.verifica:
        z = (np.clip(rgb, 0, 1) * 255).astype(np.uint8).copy()
        for cheie, val in linii:
            buc = val.split('|')
            if cheie == 'acopera':
                continue
            for text, cul in ((buc[0].split('~')[0], (0, 255, 0)), (buc[1] if cheie == 'umbra' else buc[0].split('~')[1],
                                                                    (255, 60, 60))):
                q = nb.masca_poligoane(text, w, h)
                z[cv2.morphologyEx(q.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0] = cul
        Image.fromarray(z).save(a.verifica, quality=92)


if __name__ == '__main__':
    main()
