"""Taie o clădire dintr-o hartă pictată dintr-o bucată, după un contur, ziua și noaptea, ca piesă cu fundal străveziu:
pusă cu „piesa=” chiar peste locul ei, se aprinde pe forma ei sub mouse, ca piesele Baumului (planul sătucului,
_teste/revizie/date/satuc_plan.md, 3.1, pasul 2). Tot ea dă bucata de pornire pentru o piesă trecută printr-un model.

    python Tools/img/taie_piesa.py --spec Surse/Satuc/satuc.txt --loc han Surse/Satuc/nou/harta/piesa_han
    python Tools/img/taie_piesa.py --harta zi.png --noapte noapte.png --contur "0.71,0.48 0.96,0.48 ..." iesire/piesa_x

- --spec <vedere.txt> --loc <id>   ia imaginile din „fundal=” și conturul din „contur=<id>|…” (cu cel tras de autor în
                                   <vedere>.aranjare.txt peste el, ca la sat_imagini.py);
- --harta, --noapte, --contur      sau le dai de mână; conturul e în părți din imagine (0..1), ca în „contur=”;
- --pana P                         cât de moale e marginea, în pixeli la 1080 (6): opacitatea crește de la contur
                                   spre înăuntru, deci piesa nu iese din contur;
- --zdrente Z                      cât de neregulată e marginea, în pixeli la 1080 (0 = dreaptă): peticul de pământ al
                                   pieselor Baumului are marginea zdrențuită;
- --inaltime N                     înălțimea cea mai mare păstrată, în pixeli (implicit: dublul celei de pe ecran,
                                   cât ține și sat_imagini.py).

Scrie <ieșire>.png și <ieșire>_noapte.png (aceeași formă) și rândul „piesa=” care pune piesa exact peste locul ei:
x, y = mijlocul marginii de jos, scara = înălțimea din ecran. Rândul se copiază în specificația hărții.
"""
import argparse
import os

import cv2
import numpy as np
from PIL import Image, ImageDraw

Image.MAX_IMAGE_PIXELS = None
W, H = 1920, 1080


def citeste(cale):
    d = {}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if linie and not linie.startswith('#') and '=' in linie:
                k, v = linie.split('=', 1)
                d.setdefault(k.strip(), []).append(v.strip())
    return d


def masca(puncte, w, h, pana, zdrente, samanta=7):
    """The polygon as an alpha mask at w×h: opaque inside, fading over `pana` pixels (at 1080) towards the outline."""
    k = h / H
    m = Image.new('L', (w, h), 0)
    ImageDraw.Draw(m).polygon([(x * w, y * h) for x, y in puncte], fill=255)
    m = np.asarray(m, np.uint8)
    if zdrente > 0:
        # push the outline in and out with smooth noise, so the edge is ragged like a torn patch of earth
        rng = np.random.default_rng(samanta)
        zg = cv2.GaussianBlur(rng.standard_normal((h, w)).astype(np.float32), (0, 0), max(1.0, 3.0 * zdrente * k))
        zg /= max(1e-6, float(np.abs(zg).max()))
        d_in = cv2.distanceTransform(m, cv2.DIST_L2, 5)
        m = ((d_in + zg * zdrente * k) > zdrente * k).astype(np.uint8) * 255
    dist = cv2.distanceTransform(m, cv2.DIST_L2, 5)
    return np.clip(dist / max(1.0, pana * k), 0, 1).astype(np.float32)


def main():
    ap = argparse.ArgumentParser(description='Taie o clădire dintr-o hartă, după contur, zi și noapte.')
    ap.add_argument('iesire', help='calea piesei, fără .png')
    ap.add_argument('--spec')
    ap.add_argument('--loc')
    ap.add_argument('--harta')
    ap.add_argument('--noapte')
    ap.add_argument('--contur')
    ap.add_argument('--pana', type=float, default=6.0)
    ap.add_argument('--zdrente', type=float, default=0.0)
    ap.add_argument('--inaltime', type=int, default=0)
    a = ap.parse_args()

    zi, noapte, contur, loc = a.harta, a.noapte, a.contur, a.loc or 'loc'
    if a.spec:
        spec = citeste(a.spec)
        f = spec['fundal'][0].split('|')
        zi, noapte = zi or f[0], noapte or (f[1] if len(f) > 1 else None)
        ct = {l.split('|')[0]: l.split('|')[1] for l in spec.get('contur', [])}
        aranjare = os.path.splitext(a.spec)[0] + '.aranjare.txt'
        if os.path.exists(aranjare):
            ct.update({l.split('|')[0]: l.split('|')[1] for l in citeste(aranjare).get('contur', [])})
        contur = contur or ct.get(loc)
    if not zi or not contur:
        ap.error('trebuie harta și conturul (--spec cu --loc, sau --harta cu --contur)')
    puncte = [tuple(float(c) for c in q.split(',')) for q in contur.split()]

    xs, ys = [p[0] for p in puncte], [p[1] for p in puncte]
    scris = []
    for sufix, cale in (('', zi), ('_noapte', noapte)):
        if not cale:
            continue
        im = np.asarray(Image.open(cale).convert('RGB'))
        h, w = im.shape[:2]
        alfa = masca(puncte, w, h, a.pana, a.zdrente)
        x0, x1 = max(0, int(min(xs) * w)), min(w, int(np.ceil(max(xs) * w)))
        y0, y1 = max(0, int(min(ys) * h)), min(h, int(np.ceil(max(ys) * h)))
        piesa = np.dstack([im[y0:y1, x0:x1], (alfa[y0:y1, x0:x1] * 255 + 0.5).astype(np.uint8)])
        out = Image.fromarray(piesa, 'RGBA')
        pe_ecran = (y1 - y0) / h * H                         # its height on the 1080 screen
        cap = a.inaltime or round(2 * pe_ecran)
        if out.height > cap:
            out = out.resize((max(1, round(out.width * cap / out.height)), cap), Image.LANCZOS)
        os.makedirs(os.path.dirname(os.path.abspath(a.iesire)), exist_ok=True)
        out.save(a.iesire + sufix + '.png', optimize=True)
        scris.append(a.iesire.replace(os.sep, '/') + sufix + '.png')
        print(f'{scris[-1]}: {out.width}x{out.height} ({pe_ecran:.0f} px pe ecran)')
    x = (min(xs) + max(xs)) / 2
    y, scara = max(ys), max(ys) - min(ys)
    nume = os.path.basename(a.iesire)
    pid = nume[6:] if nume.startswith('piesa_') else nume
    print('rândul pentru specificația hărții (pune piesa exact peste locul ei):')
    print(f'piesa={pid}|{loc}|{x:.4f}|{y:.4f}|{scara:.4f}|{scris[0]}|{scris[-1]}')


if __name__ == '__main__':
    main()
