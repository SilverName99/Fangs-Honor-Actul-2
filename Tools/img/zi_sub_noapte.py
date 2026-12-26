"""Ziua unui loc văzut de aproape (1920×1080), cu animalele acolo unde stau noaptea: imaginea care se vede pe sub noapte
cât timp noaptea nu e încă deplină.

În joc, noaptea vine treptat peste zi (18:30–22) și pleacă la fel (4:30–7:30). Dacă la 21 animalele se mută în imaginea de
noapte, cele din imaginea de zi s-ar vedea mai departe pe sub ea, la locul vechi; iar dacă sub noapte s-ar pune tot noaptea,
cerul s-ar stinge de tot într-o clipă. Aici ziua rămâne zi și se mută numai animalele.
(Din 25 decembrie 2026, noaptea vine la 20:45 și pleacă la 5:15, în două secunde: Assets/Scripts/Lumina/OreleZilei.cs.)

    python Tools/img/zi_sub_noapte.py zi.png noapte.png iesire.png --reteta x_sub_noapte.txt
                                      [--devreme noapte_devreme.png --verifica v.jpg]

Ce face, în ordine: șterge din zi animalele și umbrele lor (locul de sub ele vine din noapte, cu lumina și culorile pe care
le au ziua lucrurile la fel de lângă el); pune animalele din noapte, fiecare cu lumina și culorile pe care le are el ziua.
Restul imaginii e ziua, neatinsă. Cu --devreme și --verifica scrie cum se vede locul la 20:59, 21:00, 21:30 și 22:00 și
lumina de atunci: între 20:59 și 21:00 trebuie să se schimbe doar animalele.

Rețeta: câte o opțiune pe rând, „cheie=valoare”; # = notă; o cheie se poate repeta. Punctele sunt în pixeli la
1920×1080; „+” leagă poligoane, „;” scoate din ele.
- animal=<poligonul din noapte>|<poligonul din zi>[|pană[|a:b c:d …]]    același animal, unde stă noaptea și unde stă ziua;
                             cu treptele a:b, ce are noaptea lumina a (0–255) are ziua lumina b (altfel se citesc din zi);
- loc=<poligon>              ce se mai reface din zi: umbrele animalelor pe pământ (locul de sub animale intră singur);
- pamant=<poligon>           unde e pământul: el se ia numai după pământ, iar pereții și ușile numai după ele; nescris =
                             totul e la fel (iarbă);
- umbra=<poligon>            umbra unei clădiri pe pământ, ziua: ce e în ea se reface numai după pământul umbrit, iar restul
                             numai după cel luminat (altfel locul unui animal rămâne o pată de soare în umbră);
- neatins=<poligon>          gardul din fața animalelor: rămâne cel din zi;
- raza=60                    de cât de departe se citesc culorile, în pixeli.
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
import noapte_din_model as nm  # noqa: E402
import noapte_zona as nz  # noqa: E402

GRI, W, H = nz.GRI, nz.W, nz.H
MULTE = ('animal', 'loc', 'neatins', 'umbra')


def reteta(cale):
    r = {k: [] for k in MULTE}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if not linie or linie.startswith('#'):
                continue
            cheie, _, val = (t.strip() for t in linie.partition('='))
            if cheie in MULTE:
                r[cheie].append(val)
            else:
                r[cheie] = val
    return r


def masca(texte):
    m = np.zeros((H, W), bool)
    for t in texte:
        m |= nb.masca_poligoane(t, W, H)
    return m


def mare(m, r):
    return cv2.dilate(m.astype(np.uint8), nb.disc(r)).astype(bool)


def ca_ziua(zi, noapte, bun, raza):
    """The night's picture with the day's light and colours: around each point, a straight line (in logarithms) from what a
    thing is at night to what it is by day, read only from the good points."""
    bun = bun.astype(np.float32)
    lz = np.log(np.maximum(zi, 4 / 255.0))
    x = np.stack([np.log(np.maximum(noapte @ GRI, 2 / 255.0)), *nm.axe(cv2.GaussianBlur(noapte, (0, 0), 1.0))], -1).astype(np.float32)

    def g(a):
        return cv2.GaussianBlur(a, (0, 0), raza)

    w = np.maximum(g(bun), 1e-4)
    mx = np.stack([g(x[..., i] * bun) / w for i in range(3)], -1)
    cov = np.zeros((H, W, 3, 3), np.float32)
    for i in range(3):
        for j in range(i, 3):
            cov[..., i, j] = cov[..., j, i] = g(x[..., i] * x[..., j] * bun) / w - mx[..., i] * mx[..., j]
    cov += np.eye(3, dtype=np.float32) * np.float32([0.01, 0.004, 0.004])
    nou = np.zeros_like(zi)
    for c in range(3):
        mz = g(lz[..., c] * bun) / w
        cr = np.stack([g(x[..., i] * lz[..., c] * bun) / w - mx[..., i] * mz for i in range(3)], -1)
        a = np.linalg.solve(cov, cr[..., None])[..., 0]
        a[..., 0] = np.clip(a[..., 0], 0.3, 1.2)
        nou[..., c] = np.exp(((x - mx) * a).sum(-1) + mz)
    return np.clip(nou, 0, 1)


def la_ora(jos, sus, ora):
    """What the game shows at an hour of the evening: the night over the day, mixed in linear light."""
    t = np.clip((ora - 18.5) / 3.5, 0, 1)
    n = t * t * (3 - 2 * t)
    a, b = (np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4) for c in (jos, sus))
    v = a * (1 - n) + b * n
    return np.where(v <= 0.0031308, v * 12.92, 1.055 * np.maximum(v, 0) ** (1 / 2.4) - 0.055).astype(np.float32)


def main():
    ap = argparse.ArgumentParser(description='Ziua, cu animalele acolo unde stau noaptea (se vede pe sub noapte, de la 21 la 5).')
    ap.add_argument('zi')
    ap.add_argument('noapte')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--devreme')
    ap.add_argument('--verifica')
    a = ap.parse_args()
    r = reteta(a.reteta)
    zi, noapte = (nb.incarca(f)[..., :3].astype(np.float32) for f in (a.zi, a.noapte))
    if zi.shape[:2] != (H, W) or noapte.shape[:2] != (H, W):
        raise SystemExit('ziua și noaptea trebuie să fie 1920×1080')
    fiare = [[t.strip() for t in v.split('|')] for v in r['animal']]
    unde_n, unde_z = masca(f[0] for f in fiare), masca(f[1] for f in fiare)
    gard = masca(r['neatins'])
    refac = (masca(r['loc']) | mare(unde_z, 7) | mare(unde_n, 5)) & ~gard
    clase = [np.ones((H, W), bool)]
    if 'pamant' in r:
        clase = [masca([r['pamant']])]
        clase.append(~clase[0])
        if r['umbra']:
            umbra = masca(r['umbra'])
            clase = [clase[0] & ~umbra, clase[0] & umbra, clase[1]]
    rgb = zi.copy()
    p = cv2.GaussianBlur(refac.astype(np.float32), (0, 0), 3.0) * ~gard
    for c in clase:
        nou = ca_ziua(zi, noapte, c & ~gard & ~refac & ~mare(unde_z, 9) & ~mare(unde_n, 7), float(r.get('raza', 60)))
        q = (p * c)[..., None]
        rgb = rgb * (1 - q) + nou * q
    for f in fiare:
        rgb, _ = nz.animal(rgb, noapte, zi, '|'.join(f[:2] + (f[2:] or ['0.8'])))
    rgb = np.where(gard[..., None], zi, rgb)
    bun = Image.fromarray(np.uint8(np.clip(rgb, 0, 1) * 255 + 0.5))
    bun.save(a.iesire, optimize=True)
    rgb = np.float32(bun) / 255
    alt = np.abs(rgb - zi).max(-1) > 1.5 / 255
    print(f'{os.path.basename(a.iesire)}: diferă de zi pe {alt.mean() * 100:.1f}% din imagine')
    if not a.devreme:
        return
    devreme = nb.incarca(a.devreme)[..., :3].astype(np.float32)
    sir = [('20:59', la_ora(zi, devreme, 20.983)), ('21:00', la_ora(rgb, noapte, 21.0)), ('21:30', la_ora(rgb, noapte, 21.5)),
           ('22:00', la_ora(rgb, noapte, 22.0))]
    for ora, v in sir:
        print(f'  {ora}: lumina {v.max(-1).mean():.3f}, cerul {v[:150].max(-1).mean():.3f}')
    if a.verifica:
        v = np.hstack([np.vstack([sir[0][1], sir[2][1]]), np.vstack([sir[1][1], sir[3][1]])])
        Image.fromarray(np.uint8(np.clip(v, 0, 1) * 255 + 0.5)).resize((W, H), Image.LANCZOS).save(a.verifica, quality=92)


if __name__ == '__main__':
    main()
