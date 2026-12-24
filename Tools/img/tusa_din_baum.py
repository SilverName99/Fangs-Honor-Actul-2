"""Pune peste pământul prea curat al unei imagini noi tușa pământului din Baumul Actului 1: smocuri, pietricele, frunze
căzute, bulgări. Modelele de generare fac iarba ca o peluză și curtea ca o podea; hărțile Actului 1 au pământul plin.
Unealta ia detaliul mărunt (nu culorile și nici formele mari) din hărțile Baumului și îl coase din bucăți peste
imaginea nouă, materie peste materie: iarbă din iarbă, curte din curte, margine din margine. Fără nicio generare.

    python Tools/img/tusa_din_baum.py intrare.png iesire.png --reteta harta_goala_tusa.txt [--verifica v.jpg]

Cum lucrează: imaginea se desparte în ce e lent (lumina, culoarea; un blur de „sigma” pixeli) și ce e mărunt. Ce e lent
rămâne al ei. Mărunțișul se coase („image quilting”): bucăți de „bucata” pixeli din surse, alese după materie, după
rândul din imagine (cât să se potrivească perspectiva și neclaritatea) și după cum se leagă cu vecinele, tăiate pe
linia unde diferă cel mai puțin. Obiectele (copaci, garduri, căpițe, animale) se păstrează cum sunt.

Rețeta, câte un rând „cheie=valoare” (# = notă); punctele sunt în pixelii imaginii de lucru („marime=”):
- marime=W,H                   la ce mărime se lucrează (hărțile: 1920,1080; o piesă: mărimea ei);
- sursa=<imagine>|a,b[|W,H]    o imagine a Baumului; a,b = de la ce raport albastru/verde pământul e pământ (0,60 – 0,68):
                               sub a e iarbă, peste b e pământ gol. W,H = mărimea la care se ia (implicit „marime”);
                               cu W negativ, sursa e luată în oglindă (punctele ei se dau tot pe imaginea neîntoarsă);
- prag=a,b                     la fel, pentru imaginea nouă;
- fara=<n>|<poligon>           loc din sursa n (1, 2…) de unde nu se ia nimic (copaci, stânci, prim-planul estompat);
- fara-linie=<n>|<puncte>|<lățime>   la fel, de-a lungul unei linii (un gard);
- drum-sursa=<n>|<puncte>|w0,w1      drumurile din sursă; drum=<puncte>|w0,w1 cele din imaginea nouă;
- pastreaza=<poligon>, pastreaza-linie=<puncte>|<lățime>, pastreaza-oval=x0,y0,x1,y1    obiecte neatinse;
- doar=<poligon>               lucrează doar aici (la o piesă: pajiștea ei);
- doar-culoarea=h0,h1,s        lucrează doar pe ce are nuanța dintre h0 și h1 grade și saturația peste s (iarba dintr-un
                               țarc: 32,70,0.45); animalele, gardul și apa scapă singure;
- de-la=Y                      rândul de la care începe (deasupra: zarea, neatinsă);
- cat=nou,vechi,drum           cât din tușa nouă, cât din cea veche rămâne, cât din cea nouă pe drumuri;
- ton=iarba|r,g,b, ton=curte|…, ton=drum|…    culoarea medie la care e adusă materia (0–255);
- lumina=K, contrast=K         la sfârșit, pentru toată imaginea; culoare=K, cât din culoarea tușei se păstrează (0–1);
- claritate=C|scara            la o piesă: contrastul mărunt ridicat până la cifra C, la înălțimea din ecran („scara=”),
                               ca în curata_piesa.py;
- sigma=16, bucata=60, suprapunere=22, randuri=130, samanta=5    potriviri.

Merge și pe o piesă cu fundal străveziu: forma ei nu se schimbă. Durează cam un minut și jumătate pentru o hartă.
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

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])
MATERII = {'iarba': 0, 'curte': 1, 'drum': 2}


def incarca(cale, marime):
    im = Image.open(cale).convert('RGBA')
    if im.size != marime:
        a = np.asarray(im, np.float32) / 255
        pm = np.dstack([a[..., :3] * a[..., 3:4], a[..., 3:4]])
        b = np.dstack([np.asarray(Image.fromarray(np.ascontiguousarray(pm[..., c]), 'F').resize(marime, Image.LANCZOS))
                       for c in range(4)])
        b = np.clip(b, 0, 1)
        return np.dstack([np.where(b[..., 3:4] > 1e-3, b[..., :3] / np.maximum(b[..., 3:4], 1e-3), 0), b[..., 3:4]]).astype(np.float32)
    return np.asarray(im, np.float32) / 255


def puncte(text):
    return np.float32([[float(v) for v in p.split(',')] for p in text.split()])


def curba(p, n=24):
    """A smooth line through the points (Catmull-Rom)."""
    q = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]])
    out = []
    for i in range(1, len(q) - 2):
        a, b, c, e = q[i - 1], q[i], q[i + 1], q[i + 2]
        for t in np.linspace(0, 1, n, endpoint=False):
            out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - e) * t * t + (3 * b - a - 3 * c + e) * t ** 3))
    return np.array(out + [p[-1]])


def drumuri(lista, w, h):
    m = np.zeros((h, w), np.uint8)
    for text in lista:
        pts, late = text.split('|')
        w0, w1 = (float(v) for v in late.split(','))
        c = curba(puncte(pts))
        for i in range(len(c) - 1):
            cv2.line(m, tuple(int(v) for v in c[i]), tuple(int(v) for v in c[i + 1]), 255, max(2, int(w0 + (w1 - w0) * i / len(c))))
    return m > 0


def etichete(rgb, drum, a, b):
    """The materials: grass, bare dirt, road. Dirt is told from grass by blue over green."""
    m = cv2.GaussianBlur(rgb, (0, 0), 3.5)
    d = np.clip((m[..., 2] / np.maximum(m[..., 1], 1e-3) - a) / (b - a), 0, 1)
    g = cv2.GaussianBlur(drum.astype(np.float32), (0, 0), 3)
    return np.dstack([1 - d, d * (1 - g), np.maximum(g * d, g * 0.6)]).astype(np.float32)


def detaliu(rgb, alfa, sigma):
    lg = np.log(np.maximum(rgb, 2 / 255.0))
    p = (alfa > 0.9).astype(np.float32)
    jos = cv2.GaussianBlur(lg * p[..., None], (0, 0), sigma) / np.maximum(cv2.GaussianBlur(p, (0, 0), sigma), 1e-3)[..., None]
    return lg, jos


def nefolosit(rgb, alfa, poligoane, linii):
    """Where a source gives nothing: what is marked by hand, big dark or light things (bushes, boulders), leaves."""
    h, w = alfa.shape
    lg = np.log(np.maximum(rgb @ GRI, 2 / 255.0))
    mijloc = cv2.GaussianBlur(lg, (0, 0), 7) - cv2.GaussianBlur(lg, (0, 0), 60)
    m = cv2.dilate((np.abs(mijloc) > 0.62).astype(np.uint8), np.ones((7, 7), np.uint8))
    b = cv2.GaussianBlur(rgb, (0, 0), 3)
    frunze = ((b[..., 2] / np.maximum(b[..., 1], 1e-3) < 0.36) & (b.max(-1) > 0.36)).astype(np.uint8)
    m |= cv2.dilate(cv2.morphologyEx(frunze, cv2.MORPH_OPEN, np.ones((5, 5), np.uint8)), np.ones((13, 13), np.uint8))
    for p in poligoane:
        cv2.fillPoly(m, [puncte(p).round().astype(np.int32)], 1)
    for text in linii:
        p, lat = text.split('|')
        cv2.polylines(m, [puncte(p).round().astype(np.int32)], False, 1, int(float(lat)))
    m |= cv2.dilate((alfa < 0.95).astype(np.uint8), np.ones((9, 9), np.uint8))
    b = cv2.GaussianBlur(rgb, (0, 0), 2.0)                       # grey stones and puddles: not on a bare yard
    mx, mn = b.max(-1), b.min(-1)
    pietre = (((mx - mn) / np.maximum(mx, 1e-3) < 0.33) | (mx < 0.22)).astype(np.uint8)
    return m.astype(np.float32), np.maximum(m, cv2.dilate(pietre, np.ones((9, 9), np.uint8))).astype(np.float32)


def taietura(e):
    """The path of least difference through an overlap (rows × columns)."""
    h, w = e.shape
    c = e.copy()
    for i in range(1, h):
        c[i] += np.minimum(np.minimum(np.r_[np.inf, c[i - 1, :-1]], c[i - 1]), np.r_[c[i - 1, 1:], np.inf])
    j = int(c[-1].argmin())
    s = [j]
    for i in range(h - 2, -1, -1):
        a, b = max(0, j - 1), min(w, j + 2)
        j = a + int(c[i, a:b].argmin())
        s.append(j)
    return np.array(s[::-1])


def coase(tinta, loc, surse, y0, bucata, supr, randuri, samanta):
    """The detail layer, patch by patch. surse: dictionaries with X (detail), E (materials), B, Y (not to be used)."""
    H, W = loc.shape
    out, pus = np.zeros((H, W, 3), np.float32), np.zeros((H, W), bool)
    rng = np.random.default_rng(samanta)
    for s in surse:
        s['F'] = np.zeros(s['B'].shape, np.float32)
    pas, cate = bucata - supr, 0
    for y in range(y0, H, pas):
        for x in range(-supr, W, pas):
            xa, ya, xb, yb = max(0, x), max(0, y), min(W, x + bucata), min(H, y + bucata)
            w, h = xb - xa, yb - ya
            if w < 12 or h < 12 or not loc[ya:yb, xa:xb].any():
                continue
            lt, m = tinta[ya:yb, xa:xb], pus[ya:yb, xa:xb]
            curte = lt[..., 1].mean() > 0.55
            ales = None
            for s in surse:
                hs, ws = s['B'].shape
                yc = int((ya + h / 2) * hs / H - h / 2)           # the same row of the picture: the same perspective
                a, b = int(np.clip(yc - randuri, 0, hs - h - 1)), int(np.clip(yc + randuri + h, h + 1, hs))
                a = min(a, b - h - 1)
                cost = 26.0 * cv2.matchTemplate(s['E'][a:b], lt, cv2.TM_SQDIFF)
                rau = (s['Y'] if curte else s['B'])[a:b] + s['F'][a:b] * 0.0006
                cost += 4000.0 * cv2.boxFilter(rau, -1, (w, h), normalize=False, anchor=(0, 0),
                                               borderType=cv2.BORDER_CONSTANT)[:b - a - h + 1, :ws - w + 1]
                if m.any():
                    mm = np.repeat(m[..., None], 3, 2).astype(np.float32)
                    cost += cv2.matchTemplate(s['X'][a:b], out[ya:yb, xa:xb] * mm, cv2.TM_SQDIFF, mask=mm)
                c = np.argwhere(cost <= cost.min() * 1.08 + 0.5)
                q = c[rng.integers(len(c))]
                v = float(cost[q[0], q[1]])
                if ales is None or v < ales[0]:
                    ales = (v, s, a + int(q[0]), int(q[1]))
            _, s, sy, sx = ales
            p, vechi = s['X'][sy:sy + h, sx:sx + w], out[ya:yb, xa:xb]
            cv2.circle(s['F'], (sx + w // 2, sy + h // 2), 40, float(s['F'][sy + h // 2, sx + w // 2]) + 30.0, -1)
            al = np.ones((h, w), np.float32)
            if x > 0 and w > supr and m[:, :supr].all():
                t = taietura(((p[:, :supr] - vechi[:, :supr]) ** 2).sum(-1))
                al[:, :supr] = np.minimum(al[:, :supr], np.clip((np.arange(supr)[None] - t[:, None]) / 3 + 0.5, 0, 1))
            if y > y0 and h > supr and m[:supr].all():
                t = taietura(((p[:supr] - vechi[:supr]) ** 2).sum(-1).T)
                al[:supr] = np.minimum(al[:supr], np.clip((np.arange(supr)[:, None] - t[None]) / 3 + 0.5, 0, 1))
            al = np.where(m, al, 1.0)[..., None]
            out[ya:yb, xa:xb] = vechi * (1 - al) + p * al
            pus[ya:yb, xa:xb] = True
            cate += 1
    return out, cate


def main():
    ap = argparse.ArgumentParser(description='Tușa pământului din hărțile Baumului, cusută peste o imagine prea curată.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    r = {}
    with open(a.reteta, encoding='utf-8') as f:
        for rand in f:
            rand = rand.strip()
            if rand and not rand.startswith('#') and '=' in rand:
                k, v = rand.split('=', 1)
                r.setdefault(k.strip(), []).append(v.strip())

    def nr(cheie, implicit):
        return float(r.get(cheie, [implicit])[0])

    def pereche(text):
        return tuple(float(v) for v in text.split(','))

    W, H = (int(v) for v in pereche(r['marime'][0]))
    im = incarca(a.intrare, (W, H))
    rgb, alfa = im[..., :3], im[..., 3]
    sigma = nr('sigma', 16)
    surse = []
    for i, text in enumerate(r['sursa'], 1):
        p = text.split('|')
        ms = tuple(int(v) for v in pereche(p[2])) if len(p) > 2 else (W, H)
        intors, ms = ms[0] < 0, (abs(ms[0]), ms[1])
        s = incarca(p[0], ms)
        if intors:
            s = np.ascontiguousarray(s[:, ::-1])

        def meu(cheie):
            """The lines meant for this source; mirrored with it."""
            out = [t.split('|', 1)[1] for t in r.get(cheie, []) if int(t.split('|', 1)[0]) == i]
            if intors:
                out = ['|'.join([' '.join(f'{ms[0] - float(q.split(",")[0])},{q.split(",")[1]}' for q in t.split('|')[0].split())]
                                + t.split('|')[1:]) for t in out]
            return out
        lg, jos = detaliu(s[..., :3], s[..., 3], sigma)
        B, Y = nefolosit(s[..., :3], s[..., 3], meu('fara'), meu('fara-linie'))
        surse.append({'X': (lg - jos).astype(np.float32), 'E': etichete(s[..., :3], drumuri(meu('drum-sursa'), *ms), *pereche(p[1])),
                      'B': B, 'Y': Y})
    E = etichete(rgb, drumuri(r.get('drum', []), W, H), *pereche(r.get('prag', ['0.60,0.68'])[0]))

    # what stays as it is
    K = np.zeros((H, W), np.uint8)
    for p in r.get('pastreaza', []):
        cv2.fillPoly(K, [puncte(p).round().astype(np.int32)], 1)
    for text in r.get('pastreaza-linie', []):
        p, lat = text.split('|')
        cv2.polylines(K, [puncte(p).round().astype(np.int32)], False, 1, int(float(lat)))
    for text in r.get('pastreaza-oval', []):
        x0, y0, x1, y1 = (int(v) for v in pereche(text))
        cv2.ellipse(K, ((x0 + x1) // 2, (y0 + y1) // 2), ((x1 - x0) // 2, (y1 - y0) // 2), 0, 0, 360, 1, -1)
    if 'doar' in r:
        D = np.zeros((H, W), np.uint8)
        for p in r['doar']:
            cv2.fillPoly(D, [puncte(p).round().astype(np.int32)], 1)
        K |= 1 - D
    if 'doar-culoarea' in r:
        h0, h1, s0 = pereche(r['doar-culoarea'][0])
        hsv = cv2.cvtColor(cv2.GaussianBlur(rgb, (0, 0), 1.2), cv2.COLOR_RGB2HSV)
        g = ((hsv[..., 0] > h0) & (hsv[..., 0] < h1) & (hsv[..., 1] > s0)).astype(np.uint8)
        K |= 1 - cv2.morphologyEx(g, cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))
    y0 = int(nr('de-la', 0))
    K[:y0] = 1
    loc = (K == 0) & (alfa > 0.5)
    if 'doar-culoarea' not in r:
        K = cv2.dilate(K, np.ones((3, 3), np.uint8))
    K = cv2.GaussianBlur(K.astype(np.float32), (0, 0), 2.5 if 'doar-culoarea' not in r else 1.0)

    t0 = time.time()
    X, cate = coase(E, loc, surse, y0, int(nr('bucata', 60)), int(nr('suprapunere', 22)), int(nr('randuri', 130)), int(nr('samanta', 5)))
    print(f'{cate} bucăți cusute, {time.time() - t0:.0f} s')
    XL = (X @ GRI)[..., None]
    X = XL + nr('culoare', 0.45) * (X - XL)
    nou, vechi, pe_drum = pereche(r.get('cat', ['0.85,0.6,0.5'])[0])
    lg, jos = detaliu(rgb, alfa, sigma)
    drum = E[..., 2]
    ka = (nou * (1 - drum) + pe_drum * drum) * (1 - K)
    kb = (vechi * (1 - drum) + 0.95 * drum) * (1 - K) + K
    if y0 > 0:
        sus = np.clip((np.arange(H)[:, None] - y0) / 70.0, 0, 1)
        ka, kb = ka * sus, kb * sus + (1 - sus)
    out = np.exp(jos + (lg - jos) * kb[..., None] + X * ka[..., None])

    # the materials, brought to the tones they have in Baum
    g = np.zeros((H, W, 3), np.float32)
    sus = np.clip((np.arange(H)[:, None] - y0) / 80.0, 0, 1)
    for text in r.get('ton', []):
        nume, t = text.split('|')
        w = cv2.GaussianBlur(E[..., MATERII[nume]], (0, 0), 2.0) * (1 - K)
        m = (w > 0.9) & (np.arange(H)[:, None] > y0 + 50) & (np.arange(H)[:, None] < 0.86 * H)
        if m.sum() < 500:
            continue
        acum = np.median(out[m], 0)
        k = np.float32(pereche(t)) / 255 / acum
        print(f'{nume}: ({", ".join(str(int(v * 255 + 0.5)) for v in acum)}) -> ({t})')
        g += np.log(k) * (w * sus)[..., None]
    out = np.clip(out * np.exp(g), 0, 1)
    lgo = np.log(np.maximum(out, 2 / 255.0))
    out = np.clip(np.exp((lgo - np.log(0.42)) * nr('contrast', 1.0) + np.log(0.42)) * nr('lumina', 1.0), 0, 1)
    if 'claritate' in r:
        import curata_piesa as cp
        tinta, scara = (float(v) for v in r['claritate'][0].split('|'))
        out, _ = cp.la_claritate(out, alfa, H / (scara * cp.mb.H), tinta, 'piesa', scara)
    if (alfa < 0.99).any():
        Image.fromarray((np.dstack([out, alfa]) * 255 + 0.5).astype(np.uint8), 'RGBA').save(a.iesire, optimize=True)
    else:
        Image.fromarray((out * 255 + 0.5).astype(np.uint8)).save(a.iesire)
    if a.verifica:
        v = np.clip(E, 0, 1) * 0.6 + rgb * 0.4
        v[K > 0.5] = v[K > 0.5] * 0.35 + 0.65
        Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8)).save(a.verifica, quality=90)
    print(a.iesire)


if __name__ == '__main__':
    main()
