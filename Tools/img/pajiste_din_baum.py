"""Pajiștile unei hărți noi, refăcute din iarba hărților Actului 1: netedă, cu fire scurte, cu pietricele deschise și cu
pietre cenușii în grupuri mici. Modelele de generare fac iarba din cocoloașe și așchii în relief, ca o pătură
mototolită; aici rămân lumina largă și culoarea locului, iar tot ce e mai mic de vreo 15 pixeli vine din pictura
Baumului. Fără nicio generare.

    python Tools/img/pajiste_din_baum.py harta.png iesire.png --reteta harta_goala_pajiste.txt [--verifica v.jpg]
    python Tools/img/pajiste_din_baum.py --pietre foaie.png --reteta …      # pietrele și pietricelele tăiate, mărite

În afara locurilor din rețetă imaginea rămâne pixel cu pixel cea dată. Rețeta: câte un rând „cheie=valoare” (# = notă);
toate punctele, și ale hărților din care se ia, sunt la 1920×1080. Un poligon e „x,y x,y x,y”; „+” leagă poligoane, „;”
scoate din ele. „Scara” cu minus = în oglindă (la Baum lumina bate din dreapta, pe harta sătucului din stânga).
- iarba=<imagine>|<scări>|<poligoane>     de unde se ia iarba, la una sau mai multe mărimi (-0.8,-0.92); tufele, bolovanii
                                          și pământul gol le sare singură. Din ea ies două lucruri: fondul, curățat de tot
                                          ce iese în ochi și cusut din bucăți mici, și firele, smocurile, crenguțele,
                                          fiecare tăiată separat, întoarse după semnul primei mărimi (în fondul curățat nu
                                          se mai vede de unde bate lumina, așa că el poate veni și întors, și neîntors);
- pajiste=<poligoane>[|pana[|cat]]        unde se reface iarba; pana = cât se stinge spre margine, înăuntru (9);
                                          cat = cât din relieful vechi pleacă (1 = tot);
- pastreaza=<poligoane>[|pana]            obiecte neatinse (copac, gard, tufă);
- lumina-din-jur=<poligoane>              aici lumina largă nu se citește, se ia din jur (o umbră fără stăpân);
- verde=K                                 culoarea largă a ierbii, trasă spre verdele-gălbui al Baumului (0–1);
- relief=K, varf=a,b[,c]                  cât relief vine din Baum (1) și cât de tare poate ieși un fir în jos și în sus
                                          (0.6,0.4, în unități de logaritm), iar petele mai late de 4 pixeli, cel mult c (0.2):
                                          smocurile care s-ar repeta se potolesc;
- prag=K                                  cât de mult trebuie să iasă un fir din iarbă ca să fie tăiat din fond (1);
- clar=K                                  cât se ascute la sfârșit desenul cel mai mărunt al pajiștilor (0): micșorarea
                                          bucăților îl înmoaie, iar iarba Baumului e mai clară;
- pietricele=<imagine>|<1 sau -1>|<poligoane>    pietricele deschise, găsite și tăiate singure din iarba de acolo;
- fire=<poligoane>|n|s0,s1                n fire, smocuri și crenguțe la 10.000 de pixeli, fiecare la alt loc decât în Baum
                                          (cusute cu fondul cu tot, aceleași semne s-ar repeta în rânduri);
- presara=<poligoane>|n|s0,s1[|a,b,c]     n pietricele la 10.000 de pixeli, risipite și în pâlcuri; mărimea crește de la
                                          s0 (sus) la s1 (jos). a = cât din pâlcuri sunt o singură pietricică (0.45), b = câte
                                          are cel mult un pâlc (7), c = cât din pâlcuri se strâng lângă pietrele puse cu
                                          pune= (0): în Baum pietricelele stau lângă pietre, iar iarba dintre ele e goală;
- palc=<x,y x,y …>|n|lat|s                n pietricele adunate de-a lungul liniei (un singur punct = o grămadă), cel mult cam
                                          „lat” pixeli într-o parte și în alta, cu mărimea s: pe lângă gard, drum, curte;
- piatra=<nume>|<imagine>|<poligoane>     o piatră sau un grup, cu conturul dat de mână;
- pune=<nume>|x,y|scara[|lumina]          piatra așezată cu mijlocul bazei la x,y, în culoarea ei, cu iarba de la poale;
- clona=, planteaza=                      ca în curata_piesa.py, la sfârșit (o tufă tăiată, un colț de prim-plan);
- muta=<poligon>|X,Y|x,y|sx,sy[|pana]     ce e în poligon se ia din imaginea dată la intrare, din altă parte a ei: locul x,y
                                          ajunge la X,Y, mărit de sx,sy ori (sx cu minus = în oglindă): tufele din
                                          prim-plan trecute dintr-un colț în celălalt;
- bucata=40,28, suprapunere=12, sigma=17, samanta=3    potriviri ale coaserii (bucățile sunt late și scunde, ca iarba).

La sfârșit spune, pentru fiecare pajiște, cifrele cu care se compară cu Baumul: pixeli deschiși (luminanță peste 0,55,
saturație sub 0,35) și cenușii (luminanță peste 0,25, saturație sub 0,22); în Baum 1,1–1,6% și 0,8–1,2%.
"""
import argparse
import os
import sys
import time

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import curata_piesa as cp  # noqa: E402
import noapte_ca_baum as nb  # noqa: E402
import tusa_din_baum as td  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])
JOS = 2 / 255.0
W0, H0 = 1920, 1080


def blur(a, s):
    return cv2.GaussianBlur(a, (0, 0), s)


def poligoane(text, w=W0, h=H0):
    nb.CADRU[:] = [float(W0), float(H0)]
    return nb.masca_poligoane(text, w, h)


def contur(text, w, h, z=4):
    """The coverage of a hand-drawn outline, with soft steps: drawn four times larger, then averaged."""
    m = np.zeros((h * z, w * z), np.uint8)
    for t in text.split('+'):
        p = np.float32([[float(v) for v in q.split(',')] for q in t.split()])
        cv2.fillPoly(m, [((p + 0.5) * z).round().astype(np.int32)], 1)
    return cv2.resize(m.astype(np.float32), (w, h), interpolation=cv2.INTER_AREA)


def iarba_calma(rgb, k):
    """Where a map of Act 1 shows only grass with the small things on it: no bush, no boulder, no road."""
    larg = np.log(np.maximum(blur(rgb, 3 * k), 0.02))
    cald, verde = larg[..., 0] - larg[..., 2], larg[..., 1] - 0.5 * (larg[..., 0] + larg[..., 2])
    g = np.log(np.maximum(rgb @ GRI, 0.02)).astype(np.float32)
    jos = blur(g, 14 * k)
    mij = blur(g, 2.2 * k) - jos
    ob = cv2.morphologyEx((np.abs(mij) > 0.42).astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))
    n = max(3, int(5 * k) | 1)
    ob = cv2.dilate(ob, np.ones((n, n), np.uint8)) > 0
    m = (verde > 0.13) & (cald > 0.55) & (cald < 1.6) & (jos > np.log(0.15)) & (jos < np.log(0.5)) & ~ob
    n = max(5, int(7 * k) | 1)
    return cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_OPEN, np.ones((n, n), np.uint8)) > 0


def lumina_larga(lg, bun, sigma):
    """The wide light and tint of the ground, read only where it is ground; the holes take what is round them."""
    p = bun.astype(np.float32)
    l = (lg @ GRI).astype(np.float32)
    med = blur(l * p, sigma) / np.maximum(blur(p, sigma), 1e-3)
    p = p * np.exp(-((l - med) / 0.45) ** 2)                         # the flecks and the creases do not count
    out = stiut = None
    for s in (sigma, 2.5 * sigma, 7 * sigma):
        w = blur(p, s)
        strat = blur(lg * p[..., None], s) / np.maximum(w, 1e-4)[..., None]
        if out is None:
            out, stiut = strat, np.clip(w / 0.25, 0, 1)
        else:
            out = out * stiut[..., None] + strat * (1 - stiut)[..., None]
            stiut = np.maximum(stiut, np.clip(w / 0.05, 0, 1))
    return out


def moale(x, jos, sus):
    """Nothing sticks out more than this: a soft limit, linear in the middle."""
    return np.where(x > 0, sus * np.tanh(x / sus), jos * np.tanh(x / jos))


class Sursa:
    """A map of Act 1 at 1920×1080, with its calm grass and what the grass has over its wide light."""

    def __init__(self, cale, sigma):
        self.rgb = np.asarray(Image.open(cale).convert('RGB').resize((W0, H0), Image.LANCZOS), np.float32) / 255
        self.calm = iarba_calma(self.rgb, 1.0)
        self.lg = np.log(np.maximum(self.rgb, JOS))
        self.larg = lumina_larga(self.lg, self.calm, sigma)
        self.rest = (self.lg - self.larg).astype(np.float32)
        self.iese = self.baza = None
        # the bare earth of a yard, which must not come along at the foot of a stone; its dark shade may
        lm = np.log(np.maximum(blur(self.rgb, 1.3), JOS))
        verde = lm[..., 1] - 0.5 * (lm[..., 0] + lm[..., 2])
        umbra = np.clip((-(self.rest @ GRI) - 0.35) / 0.25, 0, 1)
        self.e_iarba = np.maximum(np.clip((verde - 0.075) / 0.05, 0, 1), umbra).astype(np.float32)

    def curata(self, vj, vs, vl, prag):
        """What catches the eye in the grass (blades, twigs, pebbles) is marked, to be cut out; the rest is only softened."""
        l = (self.rest @ GRI).astype(np.float32)
        pete = blur(l, 2.2)
        fin, tenta = l - pete, self.rest - l[..., None]
        self.baza = (tenta + (moale(pete, vl, vl) + moale(fin, vj, vs))[..., None]).astype(np.float32)
        iese = (fin > 0.24 * prag) | (fin < -0.32 * prag) | (np.abs(tenta).max(-1) > 0.17 * prag) | (np.abs(pete) > 0.30 * prag)
        self.iese = cv2.dilate(iese.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0

    def bucata(self, a, inel, semn, ancora):
        """A thing cut out: its colours, its coverage a, the ring of grass round it, all in one small window."""
        ys, xs = np.nonzero(np.maximum(a, inel) > 0.004)
        x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1
        f, al, ir, rs = self.rgb[y0:y1, x0:x1], a[y0:y1, x0:x1], inel[y0:y1, x0:x1], self.rest[y0:y1, x0:x1]
        # its own colours spread under the edge, so that no foreign ground comes along
        w = np.clip((al - 0.55) / 0.45, 0, 1)
        sub = blur(f * w[..., None], 1.0) / np.maximum(blur(w, 1.0), 1e-3)[..., None]
        f = f * w[..., None] + sub * (1 - w[..., None])
        lum = float(np.exp((self.larg[y0:y1, x0:x1] @ GRI)[al > 0.3].mean())) if (al > 0.3).any() else 0.3
        return {'rgb': f, 'a': al, 'inel': ir, 'rest': rs, 'x': ancora[0] - x0, 'y': ancora[1] - y0, 'semn': semn, 'lum': lum}


def pietricele(s, semn, unde):
    """The light pebbles in the calm grass of a map: small, bright, not leaves; each with the grass round it."""
    g = (s.lg @ GRI).astype(np.float32)
    r = g - blur(g, 6)
    mx, mn = s.rgb.max(-1), s.rgb.min(-1)
    sat = (mx - mn) / np.maximum(mx, 1e-3)
    plin = ((r > 0.36) & (sat < 0.44) & (s.rgb @ GRI > 0.44)).astype(np.uint8)
    n, eti, st, c = cv2.connectedComponentsWithStats(plin, connectivity=8)
    out = []
    for i in range(1, n):
        x, y, w, h, ar = st[i]
        if not (3 <= ar <= 40 and w <= 11 and h <= 9 and w <= 5 * h and h <= 2.2 * w):
            continue
        if x < 12 or y < 12 or x + w > W0 - 12 or y + h > H0 - 12 or not unde[int(c[i][1]), int(c[i][0])]:
            continue
        X0, Y0, X1, Y1 = x - 7, y - 6, x + w + 7, y + h + 6
        loc = eti[Y0:Y1, X0:X1] == i
        alt = (plin[Y0:Y1, X0:X1] > 0) & ~loc
        if (alt & (cv2.dilate(loc.astype(np.uint8), np.ones((5, 5), np.uint8)) > 0)).any():
            continue
        a = np.zeros((H0, W0), np.float32)
        mz = cv2.dilate(loc.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
        a[Y0:Y1, X0:X1] = np.clip((r[Y0:Y1, X0:X1] - 0.10) / 0.30, 0, 1) * mz
        d = cv2.distanceTransform((~loc).astype(np.uint8), cv2.DIST_L2, 5)
        inel = np.zeros((H0, W0), np.float32)
        inel[Y0:Y1, X0:X1] = np.clip((4.5 - d) / 2.5, 0, 1) * (1 - cv2.dilate(alt.astype(np.float32), np.ones((3, 3))))
        out.append(s.bucata(a, inel, semn, (float(c[i][0]), float(y + h))))
        out[-1]['arie'] = int(ar)
    return out


def fire(s, semn, unde):
    """The loose blades, tufts and twigs of the calm grass, one by one: only their relief, no colour of their own."""
    g = s.rgb @ GRI
    mx, mn = s.rgb.max(-1), s.rgb.min(-1)
    pietre = cv2.dilate(((g > 0.44) & ((mx - mn) / np.maximum(mx, 1e-3) < 0.44)).astype(np.uint8), np.ones((3, 3), np.uint8))
    n, eti, st, c = cv2.connectedComponentsWithStats((s.iese & (pietre == 0) & s.calm).astype(np.uint8), connectivity=8)
    out = []
    for i in range(1, n):
        x, y, w, h, ar = st[i]
        if not (7 <= ar <= 170 and w <= 30 and h <= 15) or not unde[int(c[i][1]), int(c[i][0])]:
            continue
        X0, Y0, X1, Y1 = max(0, x - 5), max(0, y - 5), min(W0, x + w + 5), min(H0, y + h + 5)
        loc = eti[Y0:Y1, X0:X1] == i
        if not s.calm[Y0:Y1, X0:X1][cv2.dilate(loc.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0].all():
            continue
        cul = s.rest[Y0:Y1, X0:X1][loc]
        if np.percentile(cul[:, 0] - cul[:, 2], 85) > 0.45:          # a rust-coloured one is known again wherever it stands
            continue
        d = cv2.distanceTransform((~loc).astype(np.uint8), cv2.DIST_L2, 5)
        inel = np.zeros((H0, W0), np.float32)
        inel[Y0:Y1, X0:X1] = np.clip((2.8 - d) / 2.0, 0, 1)
        out.append(s.bucata(np.zeros((H0, W0), np.float32), inel, semn, (float(c[i][0]), float(y + h))))
        out[-1]['arie'] = int(ar)
    return out


def umple(r, rau, gol, rng, incercari=90):
    """The cut spots of the grass, each filled from one single place beside it, the one that fits best round the edge:
    a spot filled from several places at once would show as a weave. Returns the grass and where it is still bad."""
    h, w = gol.shape
    n, eti = cv2.connectedComponents(gol.astype(np.uint8), connectivity=8)
    larg = cv2.dilate(eti.astype(np.uint16), np.ones((5, 5), np.uint8)).astype(np.int32)
    inel = np.where(gol | rau, 0, larg)
    marime = np.maximum(np.bincount(eti.ravel(), minlength=n), 1)
    cel, ales = np.full(n, np.inf), np.zeros((n, 2), np.int64)
    for _ in range(incercari):
        dy, dx = int(rng.integers(-9, 10)), int(rng.integers(9, max(12, min(70, w // 2)))) * (1 if rng.random() < 0.5 else -1)
        b, s = np.roll(rau, (dy, dx), (0, 1)), np.roll(r, (dy, dx), (0, 1))
        v = (inel > 0) & ~b
        e = np.bincount(inel[v], weights=((r - s)[v] ** 2).sum(-1), minlength=n) / np.maximum(np.bincount(inel[v], minlength=n), 1)
        cost = 3 * np.bincount(eti.ravel(), weights=b.ravel(), minlength=n) / marime + e
        bun = cost < cel
        cel[bun], ales[bun] = cost[bun], (dy, dx)
    y, x = np.nonzero(larg > 0)
    o = ales[larg[y, x]]
    plin, inca = r.copy(), np.zeros((h, w), bool)
    plin[y, x] = r[(y - o[:, 0]) % h, (x - o[:, 1]) % w]
    inca[y, x] = rau[(y - o[:, 0]) % h, (x - o[:, 1]) % w]
    m = (blur(gol.astype(np.float32), 0.8) * (larg > 0))[..., None]
    return (r * (1 - m) + plin * m).astype(np.float32), inca & gol


def insule(s, nr, scari, pol, rng):
    """The calm places as separate small pictures, at every size asked for, mirrored where asked."""
    out = []
    for t in pol.split('+'):
        m = poligoane(t)
        ys, xs = np.nonzero(m)
        x0, x1, y0, y1 = max(0, xs.min() - 9), min(W0, xs.max() + 10), max(0, ys.min() - 6), min(H0, ys.max() + 7)
        rau = (~(s.calm & m) | s.iese)[y0:y1, x0:x1]
        r, inca = umple(s.baza[y0:y1, x0:x1], rau, rau, rng)
        pret = 0.12 * rau + 5.0 * inca                               # its own grass first; never what could not be filled
        for k in scari:
            q = abs(k)
            a = blur(r, 0.30 / q) if q < 0.95 else r
            dim = (max(1, int(round(r.shape[1] * q))), max(1, int(round(r.shape[0] * q))))
            a = cv2.resize(a, dim, interpolation=cv2.INTER_AREA if q < 1 else cv2.INTER_CUBIC)
            b = cv2.resize(pret.astype(np.float32), dim, interpolation=cv2.INTER_AREA)
            if k < 0:
                a, b = a[:, ::-1], b[:, ::-1]
            out.append({'X': np.ascontiguousarray(a.astype(np.float32)), 'B': np.ascontiguousarray(b), 'harta': nr, 'k': k,
                        'x0': x0, 'y0': y0, 'lat': r.shape[1]})
    return out


def coase(loc, surse, bucata, supr, rng, deodata=70):
    """The plain grass, stitched from small patches along the line of least difference. The rows are staggered, and a place
    of the source is never used twice side by side, and seldom twice in the same part of the picture."""
    H, W = loc.shape
    out, pus = np.zeros((H, W, 3), np.float32), np.zeros((H, W), bool)
    ys = np.nonzero(loc)[0]
    (bw, bh), cate, folosite = bucata, 0, []
    for rand, y in enumerate(range(int(ys.min()) - int(rng.integers(0, 8)), int(ys.max()) + 1, bh - supr)):
        for x in range(-supr - (rand % 2) * ((bw - supr) // 2) - int(rng.integers(0, 9)), W, bw - supr):
            xa, ya, xb, yb = max(0, x), max(0, y), min(W, x + bw), min(H, y + bh)
            w, h = xb - xa, yb - ya
            if w < 6 or h < 6 or not loc[ya:yb, xa:xb].any():
                continue
            m = pus[ya:yb, xa:xb]
            mm = np.repeat(m[..., None], 3, 2).astype(np.float32)
            vechi = out[ya:yb, xa:xb]
            aproape = [f for f in folosite if abs(f[3] - xa) < 340 and abs(f[4] - ya) < 150]
            ales = None
            for nr in rng.permutation(len(surse))[:deodata]:
                s = surse[nr]
                hs, ws = s['B'].shape
                if hs < h + 1 or ws < w + 1:
                    continue
                q, pret = abs(s['k']), s['B'].copy()
                for harta, ox, oy, X, Y, semn in aproape:
                    if harta == s['harta']:
                        px = (ox - s['x0']) * q if s['k'] > 0 else (s['lat'] - (ox - s['x0'])) * q
                        py = (oy - s['y0']) * q
                        if -45 < px < ws + 45 and -30 < py < hs + 30:
                            langa = abs(X - xa) < 130 and abs(Y - ya) < 75
                            pata = np.zeros_like(pret)
                            cv2.ellipse(pata, (int(px), int(py)), (int(0.42 * bw), int(0.42 * bh)), 0, 0, 360, 6.0 if langa else 0.8 if semn == (s['k'] > 0) else 0.3, -1)
                            np.maximum(pret, pata, out=pret)
                cost = cv2.boxFilter(pret, -1, (w, h), normalize=False, anchor=(0, 0), borderType=cv2.BORDER_CONSTANT)[:hs - h + 1, :ws - w + 1]
                if m.any():
                    cost = cost + cv2.matchTemplate(s['X'], vechi * mm, cv2.TM_SQDIFF, mask=mm)
                cost = cost + rng.uniform(0, 6.0, cost.shape)
                i, j = np.unravel_index(int(cost.argmin()), cost.shape)
                if ales is None or cost[i, j] < ales[0]:
                    ales = (float(cost[i, j]), s, int(i), int(j))
            if ales is None:
                continue
            _, s, i, j = ales
            q, cx, cy = abs(s['k']), j + w / 2, i + h / 2
            folosite.append((s['harta'], s['x0'] + (cx / q if s['k'] > 0 else s['lat'] - cx / q), s['y0'] + cy / q, xa, ya, s['k'] > 0))
            p = s['X'][i:i + h, j:j + w]
            al = np.ones((h, w), np.float32)
            e = ((p - vechi) ** 2).sum(-1)
            if m[:, 0].all():
                n = int(np.argmin(np.r_[m.all(0), False]))
                if n >= 4:
                    r = td.taietura(e[:, :n])
                    al[:, :n] = np.minimum(al[:, :n], np.clip((np.arange(n)[None] - r[:, None]) / 3 + 0.5, 0, 1))
            if m[0].all():
                n = int(np.argmin(np.r_[m.all(1), False]))
                if n >= 4:
                    r = td.taietura(e[:n].T)
                    al[:n] = np.minimum(al[:n], np.clip((np.arange(n)[:, None] - r[None]) / 3 + 0.5, 0, 1))
            al = np.where(m, al, 1.0)[..., None]
            out[ya:yb, xa:xb] = vechi * (1 - al) + p * al
            pus[ya:yb, xa:xb] = True
            cate += 1
    return out, cate


def aseaza(out, larg, b, x, y, scara, lumina=1.0):
    """One cut thing on the ground: the grass at its foot as relief over our light, the thing itself in its colours."""
    h, w = out.shape[:2]
    s = abs(scara)
    sx = s * b['semn'] * (1 if scara > 0 else -1)
    hh, ww = b['a'].shape
    st, dr = (b['x'], ww - b['x']) if sx > 0 else (ww - b['x'], b['x'])
    X0, Y0 = int(np.floor(x - st * s)) - 2, int(np.floor(y - b['y'] * s)) - 2
    X1, Y1 = int(np.ceil(x + dr * s)) + 3, int(np.ceil(y + (hh - b['y']) * s)) + 3
    M = np.float32([[sx, 0, x - X0 - b['x'] * sx], [0, s, y - Y0 - b['y'] * s]])
    st = np.dstack([b['rgb'] * b['a'][..., None], b['a']])
    rs = np.dstack([b['rest'] * b['inel'][..., None], b['inel']])
    if s < 0.95:                                                     # shrunk without shimmer
        st, rs = blur(st, 0.30 / s), blur(rs, 0.30 / s)
    dim = (X1 - X0, Y1 - Y0)
    st = cv2.warpAffine(st, M, dim, flags=cv2.INTER_CUBIC)
    rs = cv2.warpAffine(rs, M, dim, flags=cv2.INTER_CUBIC)
    ax0, ay0, ax1, ay1 = max(0, X0), max(0, Y0), min(w, X1), min(h, Y1)
    if ax1 <= ax0 or ay1 <= ay0:
        return
    sl = (slice(ay0 - Y0, ay1 - Y0), slice(ax0 - X0, ax1 - X0))
    st, rs = st[sl], rs[sl]
    al, ir = np.clip(st[..., 3:4], 0, 1), np.clip(rs[..., 3:4], 0, 1)
    d = out[ay0:ay1, ax0:ax1]
    rest = rs[..., :3] / np.maximum(ir, 0.02)
    j = larg[ay0:ay1, ax0:ax1]
    fund = np.exp(np.log(np.maximum(d, JOS)) * (1 - ir) + (j + rest) * ir)
    k = lumina * float(np.clip((np.exp((j @ GRI).mean()) / b['lum']) ** 0.5, 0.82, 1.12))
    cul = np.clip(st[..., :3] / np.maximum(st[..., 3:4], 1e-3), 0, 1) * k
    out[ay0:ay1, ax0:ax1] = np.clip(fund * (1 - al) + cul * al, 0, 1)


def presara(rng, unde, n, singure=0.45, cate_cel_mult=7, langa=0.0, pietre=()):
    """Where the pebbles go: loose clusters, longer than high, and some alone; never two in one place. „langa” is how
    many of the clusters gather by one of the stones."""
    aici = [(x, y) for x, y in pietre if 0 <= int(y) < unde.shape[0] and 0 <= int(x) < unde.shape[1] and unde[int(y), int(x)]]
    ys, xs = np.nonzero(unde)
    total = int(round(n * len(xs) / 1e4))
    puse, ocupat = [], np.zeros(unde.shape, np.uint8)
    incercari = 0
    while len(puse) < total and incercari < 60 * total:
        incercari += 1
        i = rng.integers(len(xs))
        cx, cy = float(xs[i]), float(ys[i])
        cate = 1 if rng.random() < singure else int(rng.integers(3, cate_cel_mult + 1))
        if cate > 1 and aici and rng.random() < langa:
            # by the stone that has the fewest around it, of five: no stone gets them all
            alese = [aici[int(q)] for q in rng.integers(len(aici), size=5)]
            cx, cy = min(alese, key=lambda p: sum(abs(x - p[0]) < 48 and abs(y - p[1]) < 26 for x, y in puse))
            cx, cy = cx + rng.normal(0, 19), cy + rng.normal(2, 6)
        lat = 13 * max(cate / 7, 1) ** 0.5
        for k in range(cate):
            x = cx if k == 0 else cx + rng.normal(0, lat)
            y = cy if k == 0 else cy + rng.normal(0, lat * 0.35)
            a, b = int(round(y)), int(round(x))
            if not (0 <= a < unde.shape[0] and 0 <= b < unde.shape[1]) or not unde[a, b] or ocupat[a, b]:
                continue
            cv2.ellipse(ocupat, (b, a), (6, 4), 0, 0, 360, 1, -1)
            puse.append((x, y))
            if len(puse) >= total:
                break
    return sorted(puse, key=lambda p: p[1])


def cifre(rgb, m):
    g = rgb @ GRI
    mx, mn = rgb.max(-1), rgb.min(-1)
    sat = (mx - mn) / np.maximum(mx, 1e-6)
    return ((g > 0.55) & (sat < 0.35))[m].mean() * 100, ((g > 0.25) & (sat < 0.22))[m].mean() * 100


def foaie(cale, bucati, nume):
    """A sheet with what was cut, enlarged, over the colour of the meadow."""
    from PIL import ImageDraw
    z, cw, ch, col = 5, 210, 150, 9
    f = Image.new('RGB', (col * cw, ((len(bucati) + col - 1) // col) * ch), (96, 80, 38))
    d = ImageDraw.Draw(f)
    for k, (b, n) in enumerate(zip(bucati, nume)):
        larg = np.zeros((ch // z, cw // z, 3), np.float32) + np.log(np.float32([0.42, 0.35, 0.17]))
        t = np.exp(larg)
        aseaza(t, larg, b, cw / z / 2, ch / z - 8, 1.0)
        f.paste(Image.fromarray((t * 255).astype(np.uint8)).resize((cw, ch), Image.LANCZOS), ((k % col) * cw, k // col * ch))
        d.text(((k % col) * cw + 3, k // col * ch + 2), n, fill=(255, 255, 0))
    f.save(cale)


def main():
    ap = argparse.ArgumentParser(description='Pajiștile unei hărți, refăcute din iarba, pietricelele și pietrele Baumului.')
    ap.add_argument('intrare', nargs='?')
    ap.add_argument('iesire', nargs='?')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--pietre')
    ap.add_argument('--verifica')
    a = ap.parse_args()
    linii = []
    with open(a.reteta, encoding='utf-8') as f:
        for rand in f:
            rand = rand.strip()
            if rand and not rand.startswith('#') and '=' in rand:
                k, v = rand.split('=', 1)
                linii.append((k.strip(), v.strip()))
    stiute = {'iarba', 'pajiste', 'pastreaza', 'lumina-din-jur', 'verde', 'relief', 'varf', 'pietricele', 'presara', 'palc', 'piatra', 'fire',
              'pune', 'clona', 'planteaza', 'muta', 'bucata', 'suprapunere', 'sigma', 'samanta', 'prag', 'clar'}
    for k, _ in linii:
        if k not in stiute:
            raise SystemExit(f'cheie necunoscută: {k}')

    def toate(k):
        return [[q.strip() for q in v.split('|')] for c, v in linii if c == k]

    def nr(k, implicit):
        return float((toate(k) or [[implicit]])[-1][0])

    sigma = nr('sigma', 17)
    harti = {}

    def sursa(cale):
        if cale not in harti:
            harti[cale] = Sursa(cale, sigma * 0.95)
        return harti[cale]

    # the stones and the pebbles
    pietre, mici = {}, []
    for nume, cale, pol in toate('piatra'):
        s = sursa(cale)
        al = blur(contur(pol, W0, H0), 0.35)
        d = cv2.distanceTransform((al < 0.5).astype(np.uint8), cv2.DIST_L2, 5)
        ys, xs = np.nonzero(al > 0.5)
        # the ring: what is next to the stone; less above it, where another thing may stand
        inel = np.clip((5.5 - d) / 3.0, 0, 1) * np.clip((np.arange(H0)[:, None] - (ys.min() + 0.35 * np.ptp(ys))) / 4.0, 0, 1)
        pietre[nume] = s.bucata(al, (inel * s.e_iarba).astype(np.float32), -1, ((xs.min() + xs.max() + 1) / 2, float(ys.max() + 1)))
    for cale, semn, pol in toate('pietricele'):
        s = sursa(cale)
        mici += pietricele(s, int(semn), poligoane(pol) & (blur(s.calm.astype(np.float32), 3) > 0.3))
    if a.pietre:
        foaie(a.pietre, list(pietre.values()) + mici, list(pietre) + [str(b['arie']) for b in mici])
        print(f'{len(pietre)} pietre, {len(mici)} pietricele -> {a.pietre}')
        return

    im = np.asarray(Image.open(a.intrare).convert('RGB'), np.float32) / 255
    if im.shape[:2] != (H0, W0):
        raise SystemExit(f'imaginea trebuie să fie {W0}×{H0}')
    h, w = H0, W0

    # where: the meadows, less the things that stay
    M = np.zeros((h, w), np.float32)
    pajisti = []
    for p in toate('pajiste'):
        m = poligoane(p[0])
        pajisti.append(m)
        s = np.clip(cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5) / max(float(p[1]) if len(p) > 1 else 9.0, 0.5), 0, 1)
        M = np.maximum(M, s * s * (3 - 2 * s) * (float(p[2]) if len(p) > 2 else 1.0))
    K = np.zeros((h, w), np.float32)
    for p in toate('pastreaza'):
        m = poligoane(p[0]).astype(np.float32)
        K = np.maximum(K, blur(cv2.dilate(m, np.ones((3, 3), np.uint8)), float(p[1]) if len(p) > 1 else 1.2))
    M = M * (1 - K)

    lg = np.log(np.maximum(im, JOS))
    bun = (M > 0.02) & (K < 0.02)
    for p in toate('lumina-din-jur'):
        bun &= ~poligoane(p[0])
    larg = lumina_larga(lg, bun, sigma)

    # the grass of Act 1: only its small drawing
    vj, vs, vl = ([float(v) for v in (toate('varf') or [['0.6,0.4']])[-1][0].split(',')] + [0.2])[:3]
    surse, tonuri, smocuri = [], [], []
    rng = np.random.default_rng(int(nr('samanta', 3)))
    for i, (cale, scari, pol) in enumerate(toate('iarba'), 1):
        s, scari = sursa(cale), [float(v) for v in scari.split(',')]
        s.curata(vj, vs, vl, nr('prag', 1.0))
        unde = poligoane(pol)
        tonuri.append(np.median(s.larg[s.calm & unde], 0))
        surse += insule(s, cale, scari, pol, rng)
        f = fire(s, 1 if scari[0] > 0 else -1, unde)
        smocuri += f
        print(f'iarba {i}: {int((s.calm & unde).sum())} pixeli liniștiți, {len(f)} fire și smocuri')
    t0 = time.time()
    bucata = [int(v) for v in (toate('bucata') or [['40,28']])[-1][0].split(',')]
    D, cate = coase(M > 0.01, surse, bucata, int(nr('suprapunere', 12)), rng)
    print(f'{cate} bucăți cusute, {time.time() - t0:.0f} s')
    cat = nr('verde', 0.0)
    if cat > 0:
        dif = np.mean(tonuri, 0) - larg
        larg = larg + cat * (dif - (dif @ GRI)[..., None])          # only the tint, not the light
    nou = np.log(np.clip(np.exp(larg + nr('relief', 1.0) * D), JOS, 1))
    out = np.where(M[..., None] > 1e-4, np.exp(lg * (1 - M[..., None]) + nou * M[..., None]), im).astype(np.float32)

    # the loose blades, the pebbles, then the stones over them
    rng = np.random.default_rng(int(nr('samanta', 3)) + 100)
    puse = []
    for pol, n, sc in toate('fire'):
        s0, s1 = (float(v) for v in sc.split(','))
        m = poligoane(pol) & (cv2.erode(M, np.ones((3, 3), np.uint8)) > 0.5)
        ys, xs = np.nonzero(m)
        cate = int(round(float(n) * len(xs) / 1e4))
        for i in np.sort(rng.integers(0, len(xs), cate)):
            t = (ys[i] - ys.min()) / max(np.ptp(ys), 1)
            for _ in range(12):                                      # not the same tuft again beside itself
                b = int(rng.integers(len(smocuri)))
                if not any(c == b and abs(x - xs[i]) < 150 and abs(y - ys[i]) < 80 for c, x, y in puse):
                    break
            puse.append((b, xs[i], ys[i]))
            aseaza(out, larg, smocuri[b], xs[i] + float(rng.uniform(0, 1)), ys[i] + float(rng.uniform(0, 1)),
                   (s0 + (s1 - s0) * t) * float(rng.uniform(0.85, 1.15)))
    pline = np.array([b['arie'] for b in mici], np.float64) ** 0.5 if mici else None
    locuri = [tuple(float(v) for v in p[1].split(',')) for p in toate('pune')]
    for pol, n, sc, *cum in toate('presara'):
        s0, s1 = (float(v) for v in sc.split(','))
        sing, mult, langa = (float(v) for v in (cum[0] if cum else '0.45,7,0').split(','))
        m = poligoane(pol) & (cv2.erode(M, np.ones((7, 7), np.uint8)) > 0.75)
        ys = np.nonzero(m)[0]
        for x, y in presara(rng, m, float(n), sing, int(mult), langa, locuri):
            t = (y - ys.min()) / max(np.ptp(ys), 1)
            b = mici[int(rng.choice(len(mici), p=pline / pline.sum()))]
            aseaza(out, larg, b, x, y, (s0 + (s1 - s0) * t) * float(rng.uniform(0.85, 1.15)))
    for pct, n, lat, s in toate('palc'):
        v = np.float32([[float(c) for c in q.split(',')] for q in pct.split()])
        lung = np.r_[0, np.cumsum(np.hypot(*np.diff(v, axis=0).T))] if len(v) > 1 else np.zeros(1)
        ocupat, pus, incercari = np.zeros((h, w), np.uint8), [], 0
        gramezi = rng.uniform(0, lung[-1], max(2, int(n) // 6))      # in small heaps, not like beads on a string
        while len(pus) < int(n) and incercari < 60 * int(n):
            incercari += 1
            d = float(np.clip(gramezi[rng.integers(len(gramezi))] + rng.normal(0, 13), 0, lung[-1])) if len(v) > 1 else 0.0
            x = (np.interp(d, lung, v[:, 0]) if len(v) > 1 else v[0, 0]) + rng.normal(0, float(lat) * (0.5 if len(v) > 1 else 1.0))
            y = (np.interp(d, lung, v[:, 1]) if len(v) > 1 else v[0, 1]) + rng.normal(0, float(lat) * 0.38)
            i, j = int(round(y)), int(round(x))
            if not (0 <= i < h and 0 <= j < w) or ocupat[i, j] or M[i, j] < 0.5:
                continue
            cv2.ellipse(ocupat, (j, i), (4, 3), 0, 0, 360, 1, -1)
            pus.append((x, y))
        for x, y in sorted(pus, key=lambda q: q[1]):
            b = mici[int(rng.choice(len(mici), p=pline ** 1.5 / (pline ** 1.5).sum()))]
            aseaza(out, larg, b, x, y, float(s) * float(rng.uniform(0.8, 1.25)))
    for p in sorted(toate('pune'), key=lambda p: float(p[1].split(',')[1])):
        x, y = (float(v) for v in p[1].split(','))
        aseaza(out, larg, pietre[p[0]], x, y, float(p[2]), float(p[3]) if len(p) > 3 else 1.0)
    clar = nr('clar', 0.0)
    if clar > 0:                                                     # what the resizing took from the finest drawing comes back
        l = np.log(np.maximum(out, JOS))
        g = l @ GRI
        out = np.clip(np.exp(l + (moale(clar * (g - blur(g, 0.9)), 0.35, 0.30) * M)[..., None]), 0, 1).astype(np.float32)
    out = np.where(K[..., None] > 0.98, im, out)
    for cheie, val in linii:
        p = [q.strip() for q in val.split('|')]
        if cheie == 'clona':
            pana = float(p[2]) if len(p) > 2 else 2.0
            dx, dy = (float(v) for v in p[1].split(','))
            out, _ = cp.clona(out.astype(np.float32), np.ones((h, w), np.float32), cp.masca(p[0], w, h, pana), dx, dy, False, pana, p[-1] == 'brut')
        elif cheie == 'muta':
            (X, Y), (x, y), (sx, sy) = ([float(v) for v in q.split(',')] for q in p[1:4])
            m = cp.masca(p[0], w, h, float(p[4]) if len(p) > 4 else 3.0)[..., None]
            yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
            alt = cv2.remap(im, (xx - X) / sx + x, (yy - Y) / sy + y, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT_101)
            out = out * (1 - m) + np.clip(alt, 0, 1) * m
        elif cheie == 'planteaza':
            alta = np.asarray(Image.open(p[0]).convert('RGB'), np.float32) / 255
            x, y = (float(v) for v in p[2].split(','))
            sc = [float(v) for v in p[3].split(',')]
            out, _ = cp.planteaza(out.astype(np.float32), alta, p[1], x, y, sc[0], abs(sc[-1]), (1.0, 1.0))
    iesire = (np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(iesire).save(a.iesire, optimize=True)
    for i, m in enumerate(pajisti, 1):
        v0, v1 = cifre(im, m), cifre(iesire.astype(np.float32) / 255, m)
        print(f'pajiștea {i}: deschiși {v0[0]:.2f}% -> {v1[0]:.2f}%, cenușii {v0[1]:.2f}% -> {v1[1]:.2f}%  (Baum: 1,1–1,6% și 0,8–1,2%)')
    if a.verifica:
        v = iesire.copy()
        for m, c in [(q, (0, 255, 0)) for q in pajisti] + [(K > 0.5, (255, 60, 60))]:
            v[cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0] = c
        Image.fromarray(v).save(a.verifica, quality=92)


if __name__ == '__main__':
    main()
