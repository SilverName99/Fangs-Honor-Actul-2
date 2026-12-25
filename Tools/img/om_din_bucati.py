"""O poză nouă pentru un om, alcătuită din bucăți din desenele LUI: capul și spatele dintr-unul, picioarele din altul, un braț
îndreptat, arcul îndoit. Fără nicio generare: fața, părul și hainele rămân ale lui, se schimbă doar cum stau.

    python Tools/img/om_din_bucati.py reteta.txt iesire.png            îl face
    ... --pana_la <bucata>                                             doar până la bucata aceea (cu ea cu tot)
    ... --doar <bucata>[,<bucata>]                                     doar bucățile acelea
    ... --panza                                                        toată pânza, netăiată (ca să citești punctele)
    ... --cifre                                                        îl măsoară pe loc, ca masoara_baum.py --tip om

Rețeta e un fișier text; rândurile se fac în ordine, iar bucățile se pun una peste alta, prima dedesubt (# = notă):
- panza=lat,înalt                      foaia pe care se pun bucățile (toate punctele „spre” sunt pe ea);
- muta=dx,dy                           adaos la toate punctele „spre” (când foaia crește);
- bucata=<nume>|<imagine>[|oglinda]    începe o bucată; punctele ei „din” sunt în imaginea aceasta (deja întoarsă, dacă scrie
                                       oglinda). În loc de imagine, „gol”: o foaie goală, pe care se trage ceva (o coardă, cu
                                       curea=); acolo punctele sunt pe foaie;
- ca_bucata=<nume>|<altă bucată>       începe o bucată din aceeași imagine, cu faptele deja făcute la cealaltă;
- decupaj=<poligon>[;<poligon>]|pană   ce se ia din imagine; fără el se ia tot;
- orice faptă din om_la_loc.py         (sterge=, vindeca=, alege=, vopseste=, umple=, lumina= ...), făcută pe bucată înainte de
                                       a fi pusă, cu punctele din imaginea ei;
- plasa=<rând>/<rând>/... > <rând>/<rând>/...   cum se întinde: rânduri de puncte de-a lungul bucății (de pildă marginea de sus
                                       și cea de jos a unui braț, din loc în loc), întâi „din”, apoi „spre”; între ele se
                                       îndoaie lin. Rândurile au toate același număr de puncte;
- pus=dx,dy[|scara[|unghi[|x,y]]]      pusă dreaptă: mutată, mărită și rotită (grade, invers acelor de ceas) în jurul lui x,y
                                       (în imaginea ei; fără el, colțul);
- umbra=dx,dy|pană|K                   umbra bucății peste ce e deja sub ea;
- taiat_de=<poligon>|pană              pe foaie: bucata nu se vede acolo (e în spatele a ceva);
- gata                                 s-au terminat bucățile: faptele de mai jos se fac pe omul întreg, tot ca în om_la_loc.py.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import om_la_loc as om  # noqa: E402

RADACINA = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def puncte(t):
    return np.float32([[float(v) for v in q.split(',')] for q in t.split()])


def randuri(t):
    r = [puncte(q) for q in t.split('/') if q.strip()]
    if len({len(q) for q in r}) != 1:
        raise SystemExit(f'plasa: rândurile nu au același număr de puncte ({[len(q) for q in r]}): {t[:90]}')
    return np.stack(r)                                                # rows, points, 2


def neted(p, n):
    """Catmull-Rom through the points of axis 0: n steps between two of them."""
    if len(p) == 2:
        t = np.linspace(0, 1, n + 1, dtype=np.float32)
        return p[0] * (1 - t)[:, None, None] + p[1] * t[:, None, None]
    q = np.concatenate([2 * p[:1] - p[1:2], p, 2 * p[-1:] - p[-2:-1]])
    out = []
    for i in range(1, len(q) - 2):
        t = np.linspace(0, 1, n, endpoint=False, dtype=np.float32)[:, None, None]
        a, b, c, d = q[i - 1], q[i], q[i + 1], q[i + 2]
        out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    out.append(p[-1:])
    return np.concatenate(out)


def intinde(rgba, din, spre, W, H, pas=10.0):
    """The strip between the rows of points, bent from „din” to „spre”: one inverse map, so there are no seams inside it."""
    lung = max(float(np.linalg.norm(np.diff(spre, axis=0), axis=-1).max()), 1)
    lat = max(float(np.linalg.norm(np.diff(spre, axis=1), axis=-1).max()), 1)
    na, nb = max(2, int(np.ceil(lung / pas))), max(2, int(np.ceil(lat / pas)))
    d = neted(din, na).transpose(1, 0, 2)
    s = neted(spre, na).transpose(1, 0, 2)
    d, s = (neted(q, nb).transpose(1, 0, 2) if q.shape[0] > 1 else q for q in (d, s))
    mx, my = np.full((H, W), -9.0, np.float32), np.full((H, W), -9.0, np.float32)
    n, m = s.shape[:2]
    for i in range(n - 1):
        for j in range(m - 1):
            for tri in (((i, j), (i + 1, j), (i, j + 1)), ((i + 1, j + 1), (i, j + 1), (i + 1, j))):
                S = np.float64([s[a, b] for a, b in tri])
                D = np.float64([d[a, b] for a, b in tri])
                x0, y0 = np.floor(S.min(0)).astype(int) - 1
                x1, y1 = np.ceil(S.max(0)).astype(int) + 2
                x0, y0, x1, y1 = max(x0, 0), max(y0, 0), min(x1, W), min(y1, H)
                if x1 <= x0 or y1 <= y0:
                    continue
                det = (S[1, 0] - S[0, 0]) * (S[2, 1] - S[0, 1]) - (S[2, 0] - S[0, 0]) * (S[1, 1] - S[0, 1])
                if abs(det) < 1e-6:
                    continue
                yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float64)
                u = ((xx - S[0, 0]) * (S[2, 1] - S[0, 1]) - (S[2, 0] - S[0, 0]) * (yy - S[0, 1])) / det
                v = ((S[1, 0] - S[0, 0]) * (yy - S[0, 1]) - (xx - S[0, 0]) * (S[1, 1] - S[0, 1])) / det
                k = (u >= -0.02) & (v >= -0.02) & (u + v <= 1.02)
                p = D[0] + u[..., None] * (D[1] - D[0]) + v[..., None] * (D[2] - D[0])
                mx[y0:y1, x0:x1][k] = p[..., 0][k]
                my[y0:y1, x0:x1][k] = p[..., 1][k]
    return esantioneaza(rgba, mx, my)


def esantioneaza(rgba, mx, my):
    a = rgba[..., 3]
    im = np.dstack([om.intins(rgba[..., :3], a) * a[..., None], a]).astype(np.float32)
    r = cv2.remap(im, np.float32(mx), np.float32(my), cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=(0, 0, 0, 0))
    al = np.clip(r[..., 3], 0, 1)
    return np.dstack([np.clip(r[..., :3] / np.maximum(al, 1e-3)[..., None], 0, 1), al])


def pune(rgba, p, W, H, mut):
    dx, dy = om.numere(p[0])
    k = float(p[1]) if len(p) > 1 and p[1] else 1.0
    t = np.deg2rad(float(p[2])) if len(p) > 2 and p[2] else 0.0
    cx, cy = om.numere(p[3]) if len(p) > 3 else (0.0, 0.0)
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    X, Y = (xx - cx - dx - mut[0]) / k, (yy - cy - dy - mut[1]) / k
    return esantioneaza(rgba, cx + X * np.cos(t) - Y * np.sin(t), cy + X * np.sin(t) + Y * np.cos(t))


def peste(jos, sus, umbra=None):
    """„sus” over „jos”; its shadow falls only on what is already there."""
    rgb, a = jos[..., :3], jos[..., 3]
    if umbra:
        (dx, dy), pana, k = umbra
        M = np.float32([[1, 0, dx], [0, 1, dy]])
        u = cv2.warpAffine(om.gauss(sus[..., 3], pana), M, (a.shape[1], a.shape[0]))
        rgb = rgb * (1 - k * np.clip(u, 0, 1))[..., None]
    b = sus[..., 3]
    al = b + a * (1 - b)
    c = (sus[..., :3] * b[..., None] + rgb * (a * (1 - b))[..., None]) / np.maximum(al, 1e-3)[..., None]
    return np.dstack([np.clip(c, 0, 1), al]).astype(np.float32)


def citeste(cale):
    r = {'panza': (1024, 1024), 'muta': (0.0, 0.0), 'bucati': [], 'gata': []}
    b, gata = None, False
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if not linie or linie.startswith('#'):
                continue
            cheie, _, val = (t.strip() for t in linie.partition('='))
            if cheie == 'gata':
                gata = True
            elif gata:
                r['gata'].append((cheie, val))
            elif cheie == 'panza':
                r['panza'] = tuple(int(v) for v in om.numere(val))
            elif cheie == 'muta':
                r['muta'] = tuple(om.numere(val))
            elif cheie == 'bucata':
                p = [t.strip() for t in val.split('|')]
                b = {'nume': p[0], 'sursa': p[1], 'oglinda': 'oglinda' in p[2:], 'fapte': [], 'pus': [], 'umbra': None, 'taiat': []}
                r['bucati'].append(b)
            elif cheie == 'ca_bucata':
                p = [t.strip() for t in val.split('|')]
                v = next(q for q in r['bucati'] if q['nume'] == p[1])
                b = dict(v, nume=p[0], fapte=list(v['fapte']), pus=[], umbra=None, taiat=[])
                r['bucati'].append(b)
            elif b is None:
                raise SystemExit(f'Rândul „{linie[:60]}” e înaintea primei bucăți.')
            elif cheie in ('plasa', 'pus'):
                b['pus'].append((cheie, val))
            elif cheie == 'umbra':
                p = val.split('|')
                b['umbra'] = (om.numere(p[0]), float(p[1]), float(p[2]))
            elif cheie == 'taiat_de':
                b['taiat'].append(val.split('|'))
            else:
                b['fapte'].append((cheie, val))
    return r


def taiat(im, b, W, H, mut):
    for p in b['taiat']:
        m = om.masca(' '.join(f'{x + mut[0]:g},{y + mut[1]:g}' for x, y in puncte(p[0])), W, H, float(p[1]) if len(p) > 1 else 1.0)
        im[..., 3] *= 1 - m
    return im


def bucata(b, W, H, mut):
    if b['sursa'] == 'gol':
        im = np.zeros((H, W, 4), np.float32)
        for cheie, val in b['fapte']:
            p = val.split('|')
            p[0] = ' '.join(f'{x + mut[0]:g},{y + mut[1]:g}' for x, y in puncte(p[0]))
            im = om.aplica(im, [(cheie, '|'.join(p))])
        return taiat(im, b, W, H, mut)
    cale = b['sursa'] if os.path.isabs(b['sursa']) else os.path.join(RADACINA, b['sursa'])
    im = np.asarray(Image.open(cale).convert('RGBA')).astype(np.float32) / 255
    if b['oglinda']:
        im = im[:, ::-1].copy()
    h, w = im.shape[:2]
    for cheie, val in b['fapte']:
        if cheie == 'decupaj':
            p = val.split('|')
            im[..., 3] *= om.masca(p[0], w, h, float(p[1]) if len(p) > 1 else 0.7)
        else:
            im = om.aplica(im, [(cheie, val)]) if cheie not in ('alege', 'vopseste') else im
            if cheie == 'alege':
                b.setdefault('_ales', []).append((cheie, val))
            elif cheie == 'vopseste':
                im = om.aplica(im, b.pop('_ales', []) + [(cheie, val)])
    out = np.zeros((H, W, 4), np.float32)
    for cheie, val in b['pus']:
        if cheie == 'plasa':
            din, spre = (randuri(t) for t in val.split('>'))
            if din.shape != spre.shape:
                raise SystemExit(f'{b["nume"]}: plasa are {din.shape[:2]} puncte „din” și {spre.shape[:2]} „spre”.')
            r = intinde(im, din, spre + np.float32(mut), W, H)
        else:
            r = pune(im, [t.strip() for t in val.split('|')], W, H, mut)
        out = peste(out, r)
    return taiat(out, b, W, H, mut)


def compune(cale, pana_la=None, doar=None, tot=False):
    r = citeste(cale)
    W, H = r['panza']
    om_ = np.zeros((H, W, 4), np.float32)
    for b in r['bucati']:
        if doar and b['nume'] not in doar:
            continue
        s = bucata(b, W, H, r['muta'])
        umb = b['umbra'] and ((b['umbra'][0][0], b['umbra'][0][1]), b['umbra'][1], b['umbra'][2])
        om_ = peste(om_, s, umb)
        if b['nume'] == pana_la:
            break
    return om_ if tot else om.aplica(om_, r['gata'])


def main():
    ap = argparse.ArgumentParser(description='O poză nouă, din bucăți din desenele aceluiași om')
    ap.add_argument('reteta')
    ap.add_argument('iesire')
    ap.add_argument('--pana_la')
    ap.add_argument('--doar')
    ap.add_argument('--panza', action='store_true')
    ap.add_argument('--cifre', action='store_true')
    a = ap.parse_args()
    r = compune(a.reteta, a.pana_la, set(a.doar.split(',')) if a.doar else None, a.panza)
    if a.panza:
        Image.fromarray(np.round(np.clip(r, 0, 1) * 255).astype(np.uint8), 'RGBA').save(a.iesire)
        print(f'{a.iesire}: pânza {r.shape[1]}x{r.shape[0]}')
        return
    x0, y0, x1, y1 = om.scrie(r, a.iesire)
    print(f'{a.iesire}: {x1 - x0}x{y1 - y0}')
    if a.cifre:
        import masoara_baum as mb
        mb.arata(a.iesire, mb.masoara(a.iesire, 'om'), 'om')


if __name__ == '__main__':
    main()
