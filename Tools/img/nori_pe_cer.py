"""Norii de ploaie peste cerul pictat al unui loc din sat: un petic de nori, tăiat după marginea copacilor și a caselor, pe
care jocul îl arată când plouă (Assets/Scripts/Sat/NoriPloaie.cs). Imaginile locului rămân cum sunt.

    python Tools/img/nori_pe_cer.py Surse/Baum/nori.txt [--art <folder în loc de folderul jocului>] [--verifica <folder>] [<loc> ...]

Rețeta (o linie, „cheie=valoare”; # = notă). Fiecare loc începe cu „loc=”; punctele sunt în pixeli la 1920x1080:
- nori=<imaginea>|<orizontul ei>   norii, din Tools/fundal/cer_ploaie.py, și rândul orizontului lor (o dată, sus);
- loc=<dosarul imaginilor>[|scara=0.5][|mutat=0][|moale=3][|intunecat=0.60][|frunza=0.42][|lumina=1][|lipit=14]
      scara, mutat = cât de mari se văd norii și de unde încep; moale = pe câți pixeli se sting deasupra zării (ceața);
      intunecat = ce e sub atât din lumina cerului de lângă el nu e cer (brad, acoperiș); frunza = ce e mai colorat de atât
      și arămiu nu e cer (frunze); lumina = cât de luminoși sunt norii față de cei de pe drum;
- jos=<x,y x,y ...>                linia sub care nu mai e cer (zarea, coama); ce iese peste ea se vede după culoare;
- fara=<x,y ...>                   ce e deasupra liniei și nu e cer, deși seamănă (un horn de piatră deschisă). Se poate trage
                                   puțin pe dinafară: cât timp culoarea e a cerului de lângă el, marginea se strânge singură
                                   (cel mult „lipit” pixeli), deci nu rămâne o dungă din cerul vechi;
- rar=<x,y ...>                    ce e deasupra liniei și lasă să se vadă cerul printre (aripile unei mori): înăuntru e cer
                                   doar ce are chiar culoarea cerului de lângă el;
- auriu=<x,y ...>                  cerul aprins de apus: acolo nu se mai caută frunze;
- cer=<x,y ...>                    aici e numai cer (luna, nori luminați, colțuri foarte întunecate): nu se mai caută nimic;
- voal=<x,y ...>|<tărie 0..1>|<pană>   sub zare, o ceață de culoarea norilor peste razele soarelui care apune, topită pe
                                   atâția pixeli;
- noapte=[moale=3][|intunecat=0.5][|frunza=-0.2]   de aici, „jos=” și „fara=” sunt ale nopții: pentru un loc al cărui tablou
      de noapte are alți copaci sau luna între ei. Aceiași nori, tăiați după fundal_noapte.png; acolo cerul e albastru, iar
      ce e mai cald de „frunza” nu e cer, în afară de lună;
- varianta=vz1[|moale=3][|...]     de aici, liniile sunt ale altui tablou de zi al locului, fundal_vz1.png, pe care jocul îl
      arată între anumite ore (varianta_fundal= din fișa locului) și care are alți copaci sau altă zare: câmpurile cât se
      lucrează, fierăria cât Bram e afară.
Scrie <dosar>/cer_ploaie.png (și cer_ploaie_noapte.png, cer_ploaie_vz1.png), late cât ecranul, înalte cât cerul;
SatBuilder.cs le pune singur peste fundal."""
import argparse
import os

import cv2
import numpy as np
from PIL import Image, ImageDraw

W, H = 1920, 1080


def neted(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


def puncte(s):
    return [tuple(float(v) for v in p.split(',')) for p in s.split()]


def masca(poly, h):
    k = 4
    im = Image.new('L', (W * k, h * k), 0)
    ImageDraw.Draw(im).polygon([(x * k, y * k) for x, y in poly], fill=255)
    return np.asarray(im.resize((W, h), Image.BOX), np.float32) / 255


def ghidat(I, p, r, eps):
    """the guided filter: p smoothed along the edges of I"""
    b = lambda x: cv2.boxFilter(x, -1, (2 * r + 1, 2 * r + 1), borderType=cv2.BORDER_REFLECT)
    mI, mp = b(I), b(p)
    a = (b(I * p) - mI * mp) / (b(I * I) - mI * mI + eps)
    return b(a) * I + b(mp - a * mI)


def citeste(cale):
    nori, locuri = None, []
    for l in open(cale, encoding='utf-8'):
        l = l.strip()
        if not l or l.startswith('#'):
            continue
        k, v = l.split('=', 1)
        if k == 'nori':
            f = v.split('|')
            nori = (f[0], float(f[1]))
        elif k == 'loc':
            f = v.split('|')
            locuri.append(dict(dosar=f[0], fara=[], rar=[], auriu=[], cer=[], voal=[], **{a.split('=')[0]: float(a.split('=')[1]) for a in f[1:]}))
        elif k == 'varianta':   # the same clouds over the place's other picture of the day: its own lines follow
            f, zi = v.split('|'), deZi(locuri)
            locuri.append(dict(dosar=zi['dosar'], varianta=f[0], fara=[], rar=[], auriu=[], cer=[], voal=[], orizont=orizont(zi),
                               **{a: zi[a] for a in ('scara', 'mutat', 'lumina', 'intunecat', 'frunza') if a in zi}))
            locuri[-1].update({a.split('=')[0]: float(a.split('=')[1]) for a in f[1:]})
        elif k == 'noapte':   # the same clouds over the night's picture: its own lines follow
            zi = deZi(locuri)
            locuri.append(dict(dosar=zi['dosar'], noapte=True, fara=[], rar=[], auriu=[], cer=[], voal=[], orizont=orizont(zi), intunecat=0.5,
                               frunza=-0.2, **{a: zi[a] for a in ('scara', 'mutat', 'lumina') if a in zi}))
            locuri[-1].update({a.split('=')[0]: float(a.split('=')[1]) for a in v.split('|') if a})
        elif k == 'jos':
            locuri[-1]['jos'] = puncte(v)
        elif k == 'voal':
            f = v.split('|')
            locuri[-1]['voal'].append((puncte(f[0]), float(f[1]), float(f[2])))
        else:
            locuri[-1][k].append(puncte(v))
    return nori, locuri


def deZi(locuri):
    return next(o for o in reversed(locuri) if not o.get('noapte') and 'varianta' not in o)


def orizont(o):
    return o['orizont'] if 'orizont' in o else float(np.median([y for _, y in o['jos']]))


def departe(im, cer, s):
    """How far each point's colour is from that of the sky around it (the greatest of the three, 0..1)."""
    lin = cv2.GaussianBlur((im * cer[..., None]).astype(np.float32), (0, 0), s)
    return np.abs(im - lin / np.maximum(cv2.GaussianBlur(cer.astype(np.float32), (0, 0), s), 1e-6)[..., None]).max(-1)


def lipite(im, fara, cer, lat):
    """What is sky inside the polygons too: from their edges in, as far as the colour is still that of the sky beside them
    (0..1, together with that sky, so that no hair of the old one stays along the edge)."""
    inauntru = fara > 0.02
    dist = cv2.distanceTransform((fara > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    tot = cer | (inauntru & (dist <= lat) & (departe(im, cer, max(5.0, lat / 3)) < 0.075))
    n, et = cv2.connectedComponents(tot.astype(np.uint8), connectivity=4)
    tot = tot & np.isin(et, np.unique(et[cer]))
    tot = cv2.dilate(tot.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0   # (the pixel where the two are mixed)
    return tot.astype(np.float32) * (cv2.dilate(inauntru.astype(np.uint8), np.ones((5, 5), np.uint8)) > 0)


def alfa_cer(zi, o):
    jos = o['jos']
    h = int(max(y for _, y in jos)) + 6
    im = zi[:h, :, :3]
    L = im @ np.array([0.3, 0.59, 0.11], np.float32)
    cald = (im[..., 0] - im[..., 2]) / np.maximum(im.max(-1), 1e-3)
    x = np.arange(W, dtype=np.float32)
    yl = np.interp(x, [p[0] for p in jos], [p[1] for p in jos])
    y = np.arange(h, dtype=np.float32)[:, None]
    linie = zona = np.clip(yl[None] - y + 0.5, 0, 1)
    fara, rar = np.zeros((h, W), np.float32), np.zeros((h, W), np.float32)
    for p in o['fara']:
        fara = np.maximum(fara, masca(p, h))
    for p in o['rar']:
        rar = np.maximum(rar, masca(p, h))
    zona = zona * (1 - np.maximum(fara, rar))
    luna, egal = 0, im
    if o.get('noapte'):   # as bright as a day's sky, or its shades would be too close to tell; what shines far over it is the moon
        cer = np.percentile(L[zona > 0.5], 75)
        luna = neted((L / cer - 1.3) / 0.5)
        egal = np.clip(im * 0.75 / cer, 0, 1)
        L = egal @ np.array([0.3, 0.59, 0.11], np.float32)
    # the sky's own light around each point: the bright half of what is over the line, spread
    baza = (zona > 0.5) & (L > np.percentile(L[zona > 0.5], 45))
    k = (0, 0), 60
    g = cv2.GaussianBlur((L * baza).astype(np.float32), *k) / np.maximum(cv2.GaussianBlur(baza.astype(np.float32), *k), 1e-3)
    g = np.where(cv2.GaussianBlur(baza.astype(np.float32), *k) > 1e-3, g, L[baza].mean())
    pr = o.get('intunecat', 0.60)
    a = neted((L / np.maximum(g, 1e-3) - (pr - 0.12)) / 0.24)
    aur = np.zeros((h, W), np.float32)
    for p in o['auriu']:
        aur = np.maximum(aur, cv2.GaussianBlur(masca(p, h), (0, 0), 6))
    fr = o.get('frunza', 0.42)
    a = np.maximum(a * (1 - neted((cald - (fr - 0.08)) / 0.16) * (1 - aur)), luna)
    lat, cer = o.get('lipit', 14), (zona > 0.5) & (a > 0.8)
    if o['fara'] and lat > 0:
        zona = np.maximum(zona, lipite(egal, fara, cer, lat) * linie)
    if o['rar']:
        zona = np.maximum(zona, rar * neted((0.15 - departe(egal, cer, 12)) / 0.06) * linie)
    for p in o['cer']:
        a = np.maximum(a, masca(p, h))
    a = np.clip(ghidat(L, a.astype(np.float32), 2, 1e-3), 0, 1) * zona
    # specks: no lone sky under 12 px, no lone hole in it either
    n, et, st, _ = cv2.connectedComponentsWithStats((a > 0.5).astype(np.uint8), connectivity=8)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] < 12:
            a[et == i] = 0
    n, et, st, _ = cv2.connectedComponentsWithStats((a <= 0.5).astype(np.uint8), connectivity=8)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] < 30:
            a[et == i] = 1
    a = cv2.GaussianBlur(a.astype(np.float32), (0, 0), 0.7)
    return a * neted((yl[None] - y) / max(1.0, o.get('moale', 3)))


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument('reteta'); p.add_argument('doar', nargs='*'); p.add_argument('--art', default=''); p.add_argument('--verifica'); p.add_argument('--iesire', default='')
    q = p.parse_args()
    nori, locuri = citeste(q.reteta)
    N = np.asarray(Image.open(next(p for p in (os.path.join(q.iesire, nori[0]), os.path.join(q.art, nori[0])) if os.path.exists(p))).convert('RGB')).astype(np.float32) / 255
    for o in locuri:
        if q.doar and not any(d in o['dosar'] for d in q.doar):
            continue
        nume = '_noapte' if o.get('noapte') else '_' + o['varianta'] if 'varianta' in o else ''
        zi = np.asarray(Image.open(os.path.join(q.art, o['dosar'], f'fundal{nume}.png')).convert('RGBA')).astype(np.float32) / 255
        a = alfa_cer(zi, o)
        h = a.shape[0]
        s = o.get('scara', 0.5)
        oriz = orizont(o)
        mx = (np.arange(W) / s + o.get('mutat', 0)) % N.shape[1]
        my = np.clip(nori[1] + (np.arange(h) - oriz) / s, 0, N.shape[0] - 1)
        N3 = np.concatenate([N, N[:, :64]], 1)
        mic = cv2.GaussianBlur(N3, (0, 0), max(0.01, 0.35 / s)) if s < 1 else N3
        X, Y = np.meshgrid(mx.astype(np.float32), my.astype(np.float32))
        c = np.clip(cv2.remap(mic, X, Y, cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE) * o.get('lumina', 1.0), 0, 1)
        if o['voal']:
            jos = int(max(max(y for _, y in v[0]) + 2 * v[2] for v in o['voal']))
            if jos > h:
                a = np.concatenate([a, np.zeros((jos - h, W), np.float32)])
                c = np.concatenate([c, np.repeat(c[-1:], jos - h, 0)])
                h = jos
            for v in o['voal']:
                p = cv2.GaussianBlur(masca(v[0], h), (0, 0), v[2]) * v[1]
                a = a + (1 - a) * p
        out = np.dstack([c, a])
        d = os.path.join(q.iesire or q.art, o['dosar'])
        os.makedirs(d, exist_ok=True)
        Image.fromarray((out * 255 + 0.5).astype(np.uint8), 'RGBA').save(f'{d}/cer_ploaie{nume}.png', optimize=True)
        print(o['dosar'] + nume, f'{h} px, cerul {100 * a.mean():.0f}% din petic')
        if q.verifica:
            os.makedirs(q.verifica, exist_ok=True)
            v = zi[..., :3].copy()
            v[:h] = v[:h] * (1 - a[..., None]) + c * a[..., None]
            Image.fromarray((v * 255).astype(np.uint8)).save(f"{q.verifica}/{o['dosar'].replace('/', '_')}{nume}.png")


if __name__ == '__main__':
    main()
