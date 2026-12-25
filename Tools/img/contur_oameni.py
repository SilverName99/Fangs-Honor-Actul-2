"""Conturul oamenilor cu care se poate vorbi în sat, pe forma desenului lor, ca în Actul 1 (src/contur.js: un om fără
zonă desenată primește singur una, trasă din imaginea lui): o margine moale de vreo 7 px, de culoarea contururilor de
la uși, și în jurul ei strălucirea aurie a clădirilor de pe hartă (14 px); toată stă în spatele omului. În joc marginea
se vede slab tot timpul, iar sub mouse se aprinde cu tot cu strălucire (Assets/Scripts/Sat/TintaSat.cs).

Merge peste imaginile deja făcute de sat_imagini.py: pentru fiecare vedere din sat.txt (view=), fiecare om („personaj=”)
care are un rând „vorbeste=” primește <id>_contur.png lângă imaginea lui și un rând în asezare.txt. Nu atinge altceva.
sat_imagini.py face același lucru când scrie o vedere din nou, deci scriptul acesta se rulează o singură dată.

    python contur_oameni.py Surse/Baum/sat.txt                 toate vederile (Baum și sătucul)
    python contur_oameni.py Surse/Baum/sat.txt han taverna     doar vederile numite
    ... --radacina <dosar>                                     imaginile din altă copie a proiectului (pentru probe)
"""
import math
import os
import sys

import cv2
import numpy as np

from sat_imagini import citeste, gauss, incarca, peste, redimensioneaza, salveaza

# mai calde decât la uși: galbenul deschis al lor, slab, peste lemn și lumină de foc, iese verzui
LINIE = (255 / 255, 206 / 255, 118 / 255)
HALOU = (255 / 255, 186 / 255, 78 / 255)
MARGINE = 3.5     # cât iese marginea din forma omului, în pixeli de ecran (apoi se estompează)


def margine(alfa, s):
    """Marginea și strălucirea unei forme, fără forma însăși."""
    r = max(1, int(round(MARGINE * s)))
    gros = cv2.dilate(alfa.astype(np.float32), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1)))
    linie = gauss(gros[..., None], 2.2 * s)
    linie = linie + linie * (1 - linie)                          # ca la uși: estomparea de două ori, una peste alta
    aur = gauss(gros[..., None], 14 * s) * 0.95
    plin = lambda c, a: np.concatenate([np.broadcast_to(np.array(c, np.float32), a.shape[:2] + (3,)), a], -1)
    return peste(plin(LINIE, linie * 0.95), plin(HALOU, aur))


def contur_om(img, stanga, sus, scara):
    """Strălucirea unui om pus cu colțul la (stanga, sus), `scara` pixeli de imagine pe pixel de ecran. Întoarce
    (imaginea, stânga, sus, scara): la cel mult un pixel de imagine pe pixel de ecran, fiindcă e moale oricum.
    Unde desenul e tăiat drept, la marginea imaginii lui (omul din spatele tejghelei), nu strălucește nimic: acolo
    trupul continuă în spatele a ceva."""
    s = min(1.0, scara)
    if s < scara:
        w, h = max(1, round(img.shape[1] * s / scara)), max(1, round(img.shape[0] * s / scara))
        img = redimensioneaza(img, w, h)
    alfa = np.clip(img[..., 3], 0, 1)
    h, w = alfa.shape
    m = int(math.ceil(46 * s))
    taiat = [alfa[-1].max() > 0.5, alfa[0].max() > 0.5, alfa[:, 0].max() > 0.5, alfa[:, -1].max() > 0.5]   # jos, sus, stânga, dreapta
    a = np.pad(alfa, m, mode='edge')
    # doar latura tăiată continuă în afară; celelalte se închid (altfel o margine moale s-ar prelungi și ea)
    if not taiat[0]:
        a[m + h:, :] = 0
    if not taiat[1]:
        a[:m, :] = 0
    if not taiat[2]:
        a[:, :m] = 0
    if not taiat[3]:
        a[:, m + w:] = 0
    g = margine(a, s)
    # ce e dincolo de latura tăiată se stinge în câțiva pixeli
    y, x = np.arange(a.shape[0], dtype=np.float32)[:, None], np.arange(a.shape[1], dtype=np.float32)[None, :]
    pierdut = 8.0 * s
    tine = np.ones_like(a)
    if taiat[0]:
        tine = tine * np.clip((m + h - y) / pierdut, 0, 1)
    if taiat[1]:
        tine = tine * np.clip((y - m) / pierdut, 0, 1)
    if taiat[2]:
        tine = tine * np.clip((x - m) / pierdut, 0, 1)
    if taiat[3]:
        tine = tine * np.clip((m + w - x) / pierdut, 0, 1)
    g[..., 3] *= tine
    return g, stanga - m / s, sus - m / s, s


def vorbitori(spec):
    """Oamenii din specificație cu care se poate vorbi (personaj= cu un rând vorbeste=)."""
    v = {l.split('|')[0].strip() for l in spec.get('vorbeste', [])}
    return [p for p in (l.split('|')[0].strip() for l in spec.get('personaj', [])) if p in v]


def asezarea(dosar):
    with open(os.path.join(dosar, 'asezare.txt'), encoding='utf-8') as f:
        return f.read().split('\n')


def vedere(spec_cale, dosar):
    oameni = vorbitori(citeste(spec_cale))
    if not oameni:
        return 0
    linii = asezarea(dosar)
    loc = {l.split('|')[0]: l.split('|')[1:] for l in linii if l and not l.startswith('#')}
    noi = {}
    for o in oameni:
        if o not in loc:
            print(f'  {o}: nu e în {dosar}/asezare.txt (rulează întâi sat_imagini.py)')
            continue
        st, su, sc = (float(v) for v in loc[o])
        g, st, su, sc = contur_om(incarca(os.path.join(dosar, o + '.png')), st, su, sc)
        salveaza(g, os.path.join(dosar, o + '_contur.png'))
        noi[o + '_contur'] = f'{o}_contur|{st:.2f}|{su:.2f}|{sc:.4f}'
    linii = [l for l in linii if l.split('|')[0] not in noi]
    while linii and not linii[-1].strip():
        linii.pop()
    with open(os.path.join(dosar, 'asezare.txt'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(linii + list(noi.values())) + '\n')
    return len(noi)


def main():
    a = sys.argv[1:]
    radacina = '.'
    if '--radacina' in a:
        i = a.index('--radacina')
        radacina = a[i + 1]
        del a[i:i + 2]
    if not a:
        print(__doc__)
        return
    n = 0
    for rand in citeste(a[0])['view']:
        f = [x.strip() for x in rand.split('|')]
        if len(a) > 1 and f[0] not in a[1:]:
            continue
        c = vedere(f[3], os.path.join(radacina, f[4]))
        if c:
            print(f'{f[0]}: {c}')
        n += c
    print(f'{n} contururi')


if __name__ == '__main__':
    main()
