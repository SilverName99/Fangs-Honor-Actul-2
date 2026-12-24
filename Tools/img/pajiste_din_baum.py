"""Pajiștile unei hărți noi, refăcute din iarba hărții Baumului (Actul 1): netedă, cu smocuri rare, cu pietricele deschise și
cu pietre cenușii în grupuri mici. Modelele de generare fac iarba din cocoloașe și așchii în relief, ca o pătură
mototolită; aici lumina largă și culoarea locului rămân ale hărții noi, iar tot ce e mai mic de vreo 15 pixeli vine
din pictura Baumului, cu pietricelele ei cu tot. Fără nicio generare.

    python Tools/img/pajiste_din_baum.py harta.png iesire.png --reteta harta_goala_pajiste.txt [--verifica v.jpg]

În afara pajiștilor din rețetă imaginea rămâne pixel cu pixel cea dată. Rețeta: câte un rând „cheie=valoare” (# = notă),
punctele în pixelii imaginii; un poligon e „x,y x,y x,y”; „+” leagă poligoane, „;” scoate din ele.
- iarba=<imagine>|W,H|y0,y1      de unde se ia iarba: imaginea adusă la W×H, rândurile y0–y1 (ale ei, la mărimea asta). Cu
                                W negativ e luată în oglindă: la Baum lumina bate din dreapta, pe harta sătucului din stânga.
                                Iarba liniștită (fără tufe, bolovani, drumuri) o găsește singură;
- fara=<n>|<poligon>            loc din sursa n (1, 2…) de unde nu se ia (punctele pe imaginea neîntoarsă, la W×H);
- pajiste=<poligon>[|pana[|cat]]    unde se reface iarba; pana = cât se stinge spre margine; cat = cât din relieful vechi
                                pleacă (1 = tot);
- pastreaza=<poligon>[|pana]    obiect neatins (copac, gard, tufă);
- fara-umbra=<poligon>          lumina largă nu se citește de aici, ci din jur (o umbră rămasă fără stăpân);
- verde=K                       culoarea largă a ierbii, trasă spre verdele-gălbui al Baumului (0–1);
- piatra=<nume>|<imagine>|x0,y0,x1,y1    o piatră din altă hartă: o cutie strânsă în jurul ei; conturul se taie singur;
- pune=<nume>|x,y|scara[|umbra]    piatra așezată cu mijlocul bazei la x,y, în culoarea ei; scara cu minus = în oglindă;
                                umbra = cât se întunecă iarba lângă ea, spre dreapta (0.45);
- clona=, planteaza=            ca în curata_piesa.py, la sfârșit (o tufă tăiată, un colț de prim-plan);
- bucata=44, suprapunere=16, sigma=17, samanta=3    potriviri ale coaserii.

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


def axe(lg):
    """Of a log colour: how warm it is (red over blue) and how green (green over the middle of the other two)."""
    return lg[..., 0] - lg[..., 2], lg[..., 1] - 0.5 * (lg[..., 0] + lg[..., 2])


def iarba_calma(rgb, k):
    """Where a map of Baum's shows only grass with the small things on it: no bush, no boulder, no road."""
    larg = np.log(np.maximum(cv2.GaussianBlur(rgb, (0, 0), 3 * k), 0.02))
    cald, verde = axe(larg)
    g = np.log(np.maximum(rgb @ GRI, 0.02)).astype(np.float32)
    jos = cv2.GaussianBlur(g, (0, 0), 14 * k)
    mij = cv2.GaussianBlur(g, (0, 0), 2.2 * k) - jos
    ob = cv2.morphologyEx((np.abs(mij) > 0.42).astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))
    n = max(3, int(5 * k) | 1)
    ob = cv2.dilate(ob, np.ones((n, n), np.uint8)) > 0
    m = (verde > 0.15) & (cald > 0.55) & (cald < 1.5) & (jos > np.log(0.16)) & (jos < np.log(0.5)) & ~ob
    n = max(5, int(9 * k) | 1)
    return cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_OPEN, np.ones((n, n), np.uint8)) > 0


def lumina_larga(lg, bun, sigma):
    """The wide light and tint of the ground, read only where it is ground; the holes take what is round them."""
    p = bun.astype(np.float32)
    # the flecks and the creases do not count: only the middle tones of each place
    l = lg @ GRI
    med = cv2.GaussianBlur((l * p).astype(np.float32), (0, 0), sigma) / np.maximum(cv2.GaussianBlur(p, (0, 0), sigma), 1e-3)
    p = p * np.exp(-((l - med) / 0.45) ** 2)
    out = None
    for s in (sigma, 2.5 * sigma, 7 * sigma):
        w = cv2.GaussianBlur(p, (0, 0), s)
        strat = cv2.GaussianBlur(lg * p[..., None], (0, 0), s) / np.maximum(w, 1e-4)[..., None]
        if out is None:
            out, stiut = strat, np.clip(w / 0.25, 0, 1)
        else:
            out = out * stiut[..., None] + strat * (1 - stiut)[..., None]
            stiut = np.maximum(stiut, np.clip(w / 0.05, 0, 1))
    return out


def taie_piatra(rgb, cutie):
    """A stone cut along its own outline: GrabCut on an enlarged window, started from a box drawn round it."""
    x0, y0, x1, y1 = cutie
    mg, z = 7, 4
    X0, Y0, X1, Y1 = max(0, x0 - mg), max(0, y0 - mg), min(rgb.shape[1], x1 + mg), min(rgb.shape[0], y1 + mg)
    f = rgb[Y0:Y1, X0:X1]
    mare = cv2.resize((f * 255).astype(np.uint8), None, fx=z, fy=z, interpolation=cv2.INTER_CUBIC)
    m = np.full(mare.shape[:2], cv2.GC_BGD, np.uint8)
    a, b, c, d = (x0 - X0) * z, (y0 - Y0) * z, (x1 - X0) * z, (y1 - Y0) * z
    m[b:d, a:c] = cv2.GC_PR_BGD
    cv2.ellipse(m, ((a + c) // 2, (b + d) // 2), (int((c - a) * 0.42), int((d - b) * 0.42)), 0, 0, 360, int(cv2.GC_PR_FGD), -1)
    cv2.grabCut(cv2.cvtColor(mare, cv2.COLOR_RGB2BGR), m, None, np.zeros((1, 65)), np.zeros((1, 65)), 6, cv2.GC_INIT_WITH_MASK)
    plin = ((m == cv2.GC_FGD) | (m == cv2.GC_PR_FGD)).astype(np.uint8)
    plin = cv2.morphologyEx(cv2.morphologyEx(plin, cv2.MORPH_CLOSE, np.ones((7, 7), np.uint8)), cv2.MORPH_OPEN, np.ones((5, 5), np.uint8))
    n, eti, st, _ = cv2.connectedComponentsWithStats(plin, connectivity=8)
    if n < 2:
        raise SystemExit(f'piatra= {cutie}: nu s-a putut tăia; trage cutia mai strâns')
    mari = [i for i in range(1, n) if st[i, 4] > 0.18 * st[1:, 4].max()]
    plin = np.isin(eti, mari).astype(np.float32)
    a = cv2.resize(cv2.GaussianBlur(plin, (0, 0), 0.45 * z), (f.shape[1], f.shape[0]), interpolation=cv2.INTER_AREA)
    # the colours of the stone spread under its edge, so no grass comes along
    w = np.clip((a - 0.6) / 0.4, 0, 1)
    sub = cv2.GaussianBlur(f * w[..., None], (0, 0), 1.2) / np.maximum(cv2.GaussianBlur(w, (0, 0), 1.2), 1e-3)[..., None]
    f = f * w[..., None] + sub * (1 - w[..., None])
    return f.astype(np.float32), a.astype(np.float32)


def pune(rgb, piatra, x, y, scara, umbra):
    """The stone on the ground, its base at x,y, in its own colour, with a soft shade on the side away from the sun."""
    f, a = piatra
    h, w = rgb.shape[:2]
    ys, xs = np.nonzero(a > 0.5)
    x0, y1 = (xs.min() + xs.max()) / 2, ys.max()
    s = abs(scara)
    fx = scara
    M = np.float32([[fx, 0, x - x0 * fx], [0, s, y - y1 * s]])
    if s < 0.9:                                                      # shrunk without shimmer
        f, a = cv2.GaussianBlur(f, (0, 0), 0.32 / s), cv2.GaussianBlur(a, (0, 0), 0.32 / s)
    pm = np.dstack([f * a[..., None], a])
    v = cv2.warpAffine(pm, M, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=(0, 0, 0, 0))
    al = np.clip(v[..., 3], 0, 1)
    cul = np.clip(v[..., :3] / np.maximum(al, 1e-3)[..., None], 0, 1)
    lat, inalt = (xs.max() - xs.min()) * s, (ys.max() - ys.min()) * s
    if umbra > 0:
        baza = al * np.clip((np.arange(h)[:, None] - (y - 0.55 * inalt)) / max(0.3 * inalt, 1), 0, 1)
        sh = cv2.warpAffine(baza.astype(np.float32), np.float32([[1, 0, 0.28 * lat], [0, 1, 0.10 * inalt]]), (w, h))
        sh = np.maximum(sh, cv2.warpAffine(baza.astype(np.float32), np.float32([[1, 0, 0.10 * lat], [0, 1, 0.10 * inalt]]), (w, h)))
        sh = cv2.GaussianBlur(sh, (0, 0), max(0.8, 0.07 * lat)) * umbra
        rgb = rgb * (1 - sh * np.float32([1.0, 0.97, 0.88])[..., None, None].transpose(1, 2, 0))
    # the grass still climbs a little over its foot
    picior = np.clip((np.arange(h)[:, None] - (y - 0.22 * inalt)) / max(0.22 * inalt, 1), 0, 1)
    al = al * (1 - 0.35 * picior)
    return rgb * (1 - al[..., None]) + cul * al[..., None]


def cifre(rgb, m):
    g = rgb @ GRI
    mx, mn = rgb.max(-1), rgb.min(-1)
    sat = (mx - mn) / np.maximum(mx, 1e-6)
    return ((g > 0.55) & (sat < 0.35))[m].mean() * 100, ((g > 0.25) & (sat < 0.22))[m].mean() * 100


def main():
    ap = argparse.ArgumentParser(description='Pajiștile unei hărți, refăcute din iarba, pietricelele și pietrele Baumului.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    linii = []
    with open(a.reteta, encoding='utf-8') as f:
        for rand in f:
            rand = rand.strip()
            if rand and not rand.startswith('#') and '=' in rand:
                k, v = rand.split('=', 1)
                linii.append((k.strip(), v.strip()))
    stiute = {'iarba', 'fara', 'pajiste', 'pastreaza', 'fara-umbra', 'verde', 'piatra', 'pune', 'clona', 'planteaza',
              'bucata', 'suprapunere', 'sigma', 'samanta', 'randuri'}
    for k, _ in linii:
        if k not in stiute:
            raise SystemExit(f'cheie necunoscută: {k}')
    toate = lambda k: [v for c, v in linii if c == k]
    nr = lambda k, implicit: float((toate(k) or [implicit])[-1])

    im = np.asarray(Image.open(a.intrare).convert('RGB'), np.float32) / 255
    h, w = im.shape[:2]
    nb.CADRU[:] = [float(w), float(h)]
    sigma = nr('sigma', 17)

    # where: the meadows, less the things that stay
    M = np.zeros((h, w), np.float32)
    pajisti = []
    for t in toate('pajiste'):
        p = t.split('|')
        m = nb.masca_poligoane(p[0], w, h)
        pajisti.append(m)
        pana = float(p[1]) if len(p) > 1 else 4.0
        miez = cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5)
        s = np.clip(miez / max(pana, 0.5), 0, 1)                    # the border fades inwards: nothing outside is touched
        M = np.maximum(M, s * s * (3 - 2 * s) * (float(p[2]) if len(p) > 2 else 1.0))
    K = np.zeros((h, w), np.float32)
    for t in toate('pastreaza'):
        p = t.split('|')
        m = nb.masca_poligoane(p[0], w, h).astype(np.float32)
        K = np.maximum(K, cv2.GaussianBlur(cv2.dilate(m, np.ones((3, 3), np.uint8)), (0, 0), float(p[1]) if len(p) > 1 else 1.2))
    M = M * (1 - K)

    lg = np.log(np.maximum(im, JOS))
    bun = (M > 0.02) & (K < 0.02)
    for t in toate('fara-umbra'):
        bun &= ~nb.masca_poligoane(t, w, h)
    jos = lumina_larga(lg, bun, sigma)

    # the grass of Baum's: its small drawing, colours and pebbles included
    surse = []
    for i, t in enumerate(toate('iarba'), 1):
        cale, mar, rnd = t.split('|')
        W, H = (int(v) for v in mar.split(','))
        s = np.asarray(Image.open(cale).convert('RGB').resize((abs(W), H), Image.LANCZOS), np.float32) / 255
        k = H / 1080.0
        calm = iarba_calma(s, k)
        r0, r1 = (int(v) for v in rnd.split(','))
        calm[:r0], calm[r1:] = False, False
        for q in toate('fara'):
            n, pol = q.split('|', 1)
            if int(n) == i:
                pts = np.float32([[float(v) for v in x.split(',')] for x in pol.split()])
                z = np.zeros(calm.shape, np.uint8)
                cv2.fillPoly(z, [pts.round().astype(np.int32)], 1)
                calm &= z == 0
        if W < 0:
            s, calm = np.ascontiguousarray(s[:, ::-1]), np.ascontiguousarray(calm[:, ::-1])
        ls = np.log(np.maximum(s, JOS))
        p = calm.astype(np.float32)
        ss = sigma * k * 0.95
        ns = cv2.GaussianBlur(ls * p[..., None], (0, 0), ss) / np.maximum(cv2.GaussianBlur(p, (0, 0), ss), 1e-3)[..., None]
        # what the source itself has in the wide light: the tone of its grass
        surse.append({'X': (ls - ns).astype(np.float32), 'E': np.zeros(s.shape, np.float32), 'B': (~calm).astype(np.float32),
                      'Y': (~calm).astype(np.float32), 'ton': np.median(ls[calm], 0)})
        print(f'iarbă liniștită în sursa {i}: {int(calm.sum())} pixeli')
    loc = M > 0.01
    ys, _ = np.nonzero(loc)
    y0, y1 = int(ys.min()), int(ys.max()) + 1
    t0 = time.time()
    X, cate = td.coase(np.zeros((y1, w, 3), np.float32), loc[:y1], surse, y0, int(nr('bucata', 44)), int(nr('suprapunere', 16)),
                       int(nr('randuri', 300)), int(nr('samanta', 3)))
    print(f'{cate} bucăți cusute, {time.time() - t0:.0f} s')
    D = np.zeros_like(im)
    D[:y1] = X
    ton = np.mean([s['ton'] for s in surse], 0)
    cat = nr('verde', 0.0)
    if cat > 0:
        dif = ton - jos
        dif = dif - (dif @ GRI)[..., None]                          # only the tint, not the light
        jos = jos + cat * dif
    nou = np.clip(np.exp(jos + D), 0, 1)
    out = np.exp(lg * (1 - M[..., None]) + np.log(np.maximum(nou, JOS)) * M[..., None])
    out = np.where(M[..., None] > 1e-4, out, im)

    # the stones, each in its own colour
    surse_p, pietre = {}, {}
    for t in toate('piatra'):
        nume, cale, cutie = (q.strip() for q in t.split('|'))
        if cale not in surse_p:
            surse_p[cale] = np.asarray(Image.open(cale).convert('RGB').resize((1920, 1080), Image.LANCZOS), np.float32) / 255
        pietre[nume] = taie_piatra(surse_p[cale], [int(float(v)) for v in cutie.split(',')])
    for cheie, val in linii:
        p = [q.strip() for q in val.split('|')]
        if cheie == 'pune':
            x, y = (float(v) for v in p[1].split(','))
            out = pune(out, pietre[p[0]], x, y, float(p[2]), float(p[3]) if len(p) > 3 else 0.45)
        elif cheie == 'clona':
            pana = float(p[2]) if len(p) > 2 else 2.0
            m = cp.masca(p[0], w, h, pana)
            dx, dy = (float(v) for v in p[1].split(','))
            out, _ = cp.clona(out.astype(np.float32), np.ones((h, w), np.float32), m, dx, dy, False, pana, p[-1] == 'brut')
        elif cheie == 'planteaza':
            alta = np.asarray(Image.open(p[0]).convert('RGB'), np.float32) / 255
            x, y = (float(v) for v in p[2].split(','))
            sc = [float(v) for v in p[3].split(',')]
            out, _ = cp.planteaza(out.astype(np.float32), alta, p[1], x, y, sc[0], abs(sc[-1]), (1.0, 1.0))
    out = np.clip(out, 0, 1)
    iesire = (out * 255 + 0.5).astype(np.uint8)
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
