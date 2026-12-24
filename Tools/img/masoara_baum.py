"""Măsoară o imagine nouă față de Baumul din Actul 1 și spune, cifră cu cifră, dacă e în intervalele lui. Pentru
imaginile sătucului refăcut „ca Baumul” (_teste/revizie/date/satuc_stil.md, anexa; satuc_plan.md, partea 0.1): la
refacerea din 19 decembrie zonele au fost judecate din ochi și au ieșit de trei ori mai clare decât ale Baumului.

    python Tools/img/masoara_baum.py <imagine> [<imagine> ...] --tip zona
    python Tools/img/masoara_baum.py piesa_han.png --tip piesa --scara 0.30
    python Tools/img/masoara_baum.py --etalon          (măsoară din nou Baumul și arată intervalele)

Felurile (--tip):
- zona          o zonă, ziua, adusă la 1920×1080: luminozitate, culoare, pixeli foarte saturați, claritate la mijloc,
                cât de moale e banda de jos față de mijloc, cât roșu are;
- noapte        o zonă, noaptea: luminozitate, roșu față de albastru, lumini calde;
- noapte_luminata  noaptea cu geamurile aprinse (hanul cât e deschis, ca taverna cu lume): la fel, dar cu lumini calde;
- harta         harta goală, ziua: claritatea pe zece benzi, de sus în jos (clară la mijloc, moale sus, estompată jos);
- harta_noapte  harta, noaptea: ca la „noapte”, cu cifrele hărții Baumului;
- piesa         o clădire pe fundal străveziu, măsurată la mărimea ei de pe ecran (--scara = înălțimea ei din ecran,
                ca în „piesa=”), doar pe pixelii ei;
- piesa_noapte  piesa de noapte: luminozitate, roșu față de albastru, lumini calde, pe pixelii ei;
- om            un om pe fundal străveziu: culoare, saturație, cât din contur e pe jumătate străveziu (halou).

Cifrele (aceleași ca în revizia de stil):
- luminozitate = media celui mai luminos canal (0–1);
- culoare      = cât de colorată e imaginea (măsura Hasler–Süsstrunk);
- saturați     = pixeli cu saturația peste 0,6 și lumina peste 0,3, în procente;
- claritate    = varianța Laplacianului ×10⁴ (detaliul mărunt), pe treimea din mijloc;
- jos/mijloc   = claritatea ultimelor 15% rânduri față de cea din mijloc (prim-planul estompat);
- roșu         = pixeli colorați cu nuanța sub 16° (roșu, nu brun-portocaliu), în procente: paleta Baumului n-are roșu;
- roșu/albastru = media roșului pe media albastrului (noaptea Baumului e albastră: sub 0,65);
- lumini calde = pixeli luminoși și calzi (geam aprins, felinar, foc), în procente.

Intervalele de mai jos (ETALON) sunt măsurate pe imaginile Baumului din proiect (Surse/Baum, ale Actului 1): cele 15
zone, nopțile lor, cele două hărți, cele 14 piese și cei 9 oameni din zone. „--etalon” le măsoară din nou și le
arată; dacă Baumul primește imagini noi, cifrele se copiază de acolo în ETALON. Unealta nu schimbă nicio imagine.

Iese cu 1 dacă vreo imagine are o cifră în afara intervalului (ca un pas de lucru să se poată opri singur). Cu
--json <fișier> scrie și cifrele, pentru planșe (Tools/img/plansa_baum.py).
"""
import argparse
import json
import os
import sys

import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
W, H = 1920, 1080
GRI = np.float32([0.299, 0.587, 0.114])

# The ranges of Baum (Act 1's images as they are in Surse/Baum), measured with --etalon on 24 December 2026:
# - zona: the 15 outdoor zones by day gave luminosity 0.20-0.45, colour 20-58, saturated 0.4-38, clarity 68-358; the two
#   lowest (colour 20, clarity 68) are the gate and the mill, edited in Act 2, so the ranges kept here are those of the
#   style review (satuc_stil.md, 14 zones of Act 1): 0.20-0.46, 25-58, 2-38, 86-358. The bottom band is 7% of the
#   middle at the house and the square, 62% at the tavern, and sharper than the middle at five zones: a wide range,
#   to be read next to the picture's own pair.
# - noapte: the nights of the same zones without the gate's torches: luminosity 0.10-0.21 (0.08 only deep in the
#   forest), red over blue 0.47-0.66 (the style sheet asks for under 0.65), no warm lights.
# - piesa: the 10 buildings among the 14 map pieces, at their on-screen scale (fields and the graveyard are more
#   saturated, up to 78%); piesa_noapte: all 14.
# - harta: Baum's two empty maps, with some room; om: the 9 people of Baum's outdoor zones.
# The upper ends carry half a unit of room, so the pictures that set them (the tavern: colour 58.2, the house:
# clarity 358.4, the fields: saturated 38.2) fall inside.
ETALON = {
    'zona': {
        'luminozitate': (0.20, 0.46), 'culoare': (25.0, 58.5), 'saturati': (2.0, 38.5),
        'claritate': (86.0, 359.0), 'jos_pe_mijloc': (0.05, 1.0), 'rosu': (0.0, 1.5),
    },
    'noapte': {'luminozitate': (0.10, 0.21), 'rosu_pe_albastru': (0.45, 0.65), 'lumini_calde': (0.0, 0.05)},
    'noapte_luminata': {'luminozitate': (0.10, 0.24), 'rosu_pe_albastru': (0.45, 0.85), 'lumini_calde': (0.05, 1.5)},
    'harta': {'luminozitate': (0.32, 0.43), 'culoare': (40.0, 56.0), 'claritate': (220.0, 358.0),
              'sus_pe_mijloc': (0.0, 0.45), 'jos_pe_mijloc': (0.0, 0.15)},
    'harta_noapte': {'luminozitate': (0.08, 0.14), 'rosu_pe_albastru': (0.45, 0.68), 'lumini_calde': (0.0, 0.05)},
    'piesa': {'luminozitate': (0.33, 0.50), 'culoare': (37.0, 54.0), 'saturati': (11.0, 42.0),
              'claritate': (306.0, 967.0)},
    'piesa_noapte': {'luminozitate': (0.13, 0.24), 'rosu_pe_albastru': (0.38, 0.97), 'lumini_calde': (0.0, 0.35)},
    'om': {'luminozitate': (0.38, 0.57), 'culoare': (40.0, 71.0), 'saturati': (16.0, 54.0),
           'contur_straveziu': (0.0, 5.0)},
}
# the ten bands of Baum's empty map (clarity), for the print-out
BENZI_BAUM = [59, 126, 180, 281, 292, 310, 223, 147, 29, 6]

NUME = {
    'luminozitate': 'luminozitate', 'culoare': 'culoare', 'saturati': 'foarte saturați %',
    'claritate': 'claritate la mijloc', 'jos_pe_mijloc': 'jos / mijloc', 'sus_pe_mijloc': 'sus / mijloc',
    'rosu': 'roșu %', 'rosu_pe_albastru': 'roșu / albastru', 'lumini_calde': 'lumini calde %',
    'contur_straveziu': 'contur străveziu %',
}


def deschide(sursa):
    """An RGBA float picture (0..1) from a path, a PIL image or an array."""
    if isinstance(sursa, np.ndarray):
        a = sursa.astype(np.float32)
        if a.max() > 1.5:
            a = a / 255.0
        if a.shape[2] == 3:
            a = np.dstack([a, np.ones(a.shape[:2], np.float32)])
        return a
    im = sursa if isinstance(sursa, Image.Image) else Image.open(sursa)
    return np.asarray(im.convert('RGBA'), np.float32) / 255.0


def la_marime(rgba, w, h):
    """Resize with premultiplied alpha (Lanczos), like sat_imagini.py."""
    if rgba.shape[1] == w and rgba.shape[0] == h:
        return rgba
    a = rgba[..., 3:4]
    pm = np.concatenate([rgba[..., :3] * a, a], -1)
    canale =[np.asarray(Image.fromarray(np.ascontiguousarray(pm[..., c]), 'F').resize((w, h), Image.LANCZOS))
              for c in range(4)]
    b = np.clip(np.stack(canale, -1), 0, 1)
    a2 = b[..., 3:4]
    rgb = np.where(a2 > 1e-4, b[..., :3] / np.maximum(a2, 1e-4), 0.0)
    return np.concatenate([np.clip(rgb, 0, 1), a2], -1).astype(np.float32)


def laplacian(gri):
    return -4 * gri[1:-1, 1:-1] + gri[:-2, 1:-1] + gri[2:, 1:-1] + gri[1:-1, :-2] + gri[1:-1, 2:]


def culoarea(rgb):
    """Hasler–Süsstrunk colourfulness of a list of pixels (N×3, 0..1)."""
    rg = rgb[..., 0] - rgb[..., 1]
    yb = 0.5 * (rgb[..., 0] + rgb[..., 1]) - rgb[..., 2]
    return float((np.sqrt(rg.std() ** 2 + yb.std() ** 2) + 0.3 * np.sqrt(rg.mean() ** 2 + yb.mean() ** 2)) * 255)


def saturatia(rgb):
    mx, mn = rgb.max(-1), rgb.min(-1)
    return np.where(mx > 1e-6, (mx - mn) / np.maximum(mx, 1e-6), 0), mx


def nuanta(rgb):
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx, mn = rgb.max(-1), rgb.min(-1)
    d = mx - mn
    h = np.zeros_like(mx)
    m = d > 1e-6
    rc = (mx == r) & m
    gc = (mx == g) & m & ~rc
    bc = m & ~rc & ~gc
    h[rc] = ((g - b)[rc] / d[rc]) % 6
    h[gc] = (b - r)[gc] / d[gc] + 2
    h[bc] = (r - g)[bc] / d[bc] + 4
    return h * 60


def masoara_zi(rgba):
    rgb = la_marime(rgba, W, H)[..., :3]
    s, v = saturatia(rgb)
    hue = nuanta(rgb)
    lap = laplacian(rgb @ GRI)
    n = lap.shape[0]
    sus = float(lap[: n // 3].var() * 1e4)
    mij = float(lap[n // 3: 2 * n // 3].var() * 1e4)
    jos = float(lap[int(n * 0.85):].var() * 1e4)
    benzi = [float(lap[y: y + 108].var() * 1e4) for y in range(0, H, 108)]
    return {
        'luminozitate': float(v.mean()), 'culoare': culoarea(rgb.reshape(-1, 3)),
        'saturati': float(((s > 0.6) & (v > 0.3)).mean() * 100), 'claritate': mij,
        'jos_pe_mijloc': jos / max(mij, 1e-6), 'sus_pe_mijloc': sus / max(mij, 1e-6),
        'rosu': float(((s > 0.35) & (v > 0.2) & ((hue < 16) | (hue >= 345))).mean() * 100),
        'benzi': benzi,
    }


def masoara_harta(rgba):
    m = masoara_zi(rgba)
    b = m['benzi']
    mij = float(np.mean(b[3:6]))
    m['claritate'] = mij
    m['sus_pe_mijloc'] = b[0] / max(mij, 1e-6)
    m['jos_pe_mijloc'] = b[9] / max(mij, 1e-6)
    return m


def masoara_noapte(rgba):
    rgb = la_marime(rgba, 960, 540)[..., :3]
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    return {
        'luminozitate': float(rgb.max(-1).mean()),
        'rosu_pe_albastru': float(r.mean() / max(b.mean(), 1e-6)),
        'lumini_calde': float(((r > 0.55) & (r > b * 1.5) & (g > b)).mean() * 100),
    }


def pe_ecran(rgba, scara):
    """The piece at the size it has on screen: its height is `scara` of 1080."""
    h = max(8, round(scara * H))
    w = max(8, round(rgba.shape[1] * h / rgba.shape[0]))
    return la_marime(rgba, w, h)


def masoara_piesa(rgba, scara):
    p = pe_ecran(rgba, scara)
    opac = p[..., 3] > 0.9
    rgb = p[..., :3]
    px = rgb[opac]
    s, v = saturatia(px)
    lap = laplacian(rgb @ GRI)
    plin = opac[1:-1, 1:-1] & opac[:-2, 1:-1] & opac[2:, 1:-1] & opac[1:-1, :-2] & opac[1:-1, 2:]
    return {
        'luminozitate': float(v.mean()), 'culoare': culoarea(px),
        'saturati': float(((s > 0.6) & (v > 0.3)).mean() * 100),
        'claritate': float(lap[plin].var() * 1e4), 'inaltime_px': int(p.shape[0]),
        'acoperire': float(opac.mean()),
    }


def masoara_piesa_noapte(rgba, scara):
    p = pe_ecran(rgba, scara)
    px = p[..., :3][p[..., 3] > 0.9]
    r, g, b = px[..., 0], px[..., 1], px[..., 2]
    return {
        'luminozitate': float(px.max(-1).mean()),
        'rosu_pe_albastru': float(r.mean() / max(b.mean(), 1e-6)),
        'lumini_calde': float(((r > 0.55) & (r > b * 1.5) & (g > b)).mean() * 100),
    }


def masoara_om(rgba):
    a = rgba[..., 3]
    px = rgba[..., :3][a > 0.9]
    s, v = saturatia(px)
    vizibil = a > 0.04
    return {
        'culoare': culoarea(px), 'saturati': float(((s > 0.6) & (v > 0.3)).mean() * 100),
        'luminozitate': float(v.mean()),
        'contur_straveziu': float(((a > 0.04) & (a < 0.9)).sum() / max(1, vizibil.sum()) * 100),
    }


def masoara(sursa, tip='zona', scara=0.27):
    """The numbers of one picture. `sursa`: a path, a PIL image or an array."""
    rgba = deschide(sursa)
    if tip == 'zona':
        return masoara_zi(rgba)
    if tip == 'harta':
        return masoara_harta(rgba)
    if tip in ('noapte', 'noapte_luminata', 'harta_noapte'):
        return masoara_noapte(rgba)
    if tip == 'piesa':
        return masoara_piesa(rgba, scara)
    if tip == 'piesa_noapte':
        return masoara_piesa_noapte(rgba, scara)
    if tip == 'om':
        return masoara_om(rgba)
    raise SystemExit(f'tip necunoscut: {tip}')


def judeca(m, tip):
    """For every number that has a range: (value, low, high, verdict), verdict = 'da', 'peste' or 'sub'."""
    out = {}
    for cheie, (jos, sus) in ETALON[tip].items():
        v = m[cheie]
        out[cheie] = (v, jos, sus, 'da' if jos <= v <= sus else ('peste' if v > sus else 'sub'))
    return out


def fmt(v):
    return f'{v:.2f}' if abs(v) < 10 else f'{v:.0f}'


def arata(nume, m, tip):
    j = judeca(m, tip)
    bune = all(x[3] == 'da' for x in j.values())
    print(f'{nume}  [{tip}]  ->  ' + ('în intervalele Baumului' if bune else 'ÎN AFARA intervalelor Baumului'))
    for cheie, (v, jos, sus, verdict) in j.items():
        semn = {'da': 'da', 'peste': 'PESTE', 'sub': 'SUB'}[verdict]
        print(f'    {NUME[cheie]:<22}{fmt(v):>8}   Baum: {fmt(jos)}–{fmt(sus)}   {semn}')
    if tip == 'harta':
        print('    claritatea pe benzi, de sus în jos: ' + ' '.join(f'{b:.0f}' for b in m['benzi']))
        print('    harta goală a Baumului:             ' + ' '.join(str(b) for b in BENZI_BAUM))
    return bune


def etalon(radacina):
    """Measure Baum again from its specs (Surse/Baum) and print the ranges."""
    def spec(cale):
        d = {}
        with open(cale, encoding='utf-8') as f:
            for linie in f:
                linie = linie.strip()
                if linie and not linie.startswith('#') and '=' in linie:
                    k, v = linie.split('=', 1)
                    d.setdefault(k.strip(), []).append(v.strip())
        return d

    sat = spec(os.path.join(radacina, 'Surse/Baum/sat.txt'))
    vederi = [v.split('|') for v in sat.get('view', [])]
    harti = [v for v in vederi if v[0] in ('harta', 'marginea')]
    zone = [v for v in vederi if v[2] in ('harta', 'marginea') and v[0] != 'marginea' and 'Surse/Baum/' in v[3]]
    strang = {k: {} for k in ('zona', 'noapte', 'piesa', 'piesa_noapte', 'harta', 'harta_noapte', 'om')}

    def adauga(tip, nume, m):
        print(f'  {tip:<13}{nume:<30}' + '  '.join(f'{k}={fmt(v)}' for k, v in m.items() if isinstance(v, float)))
        for k, v in m.items():
            if isinstance(v, float):
                strang[tip].setdefault(k, []).append(v)

    for v in zone:
        s = spec(os.path.join(radacina, v[3]))
        f = s['fundal'][0].split('|')
        adauga('zona', v[0], masoara(os.path.join(radacina, f[0]), 'zona'))
        if len(f) > 1:
            adauga('noapte', v[0], masoara(os.path.join(radacina, f[1]), 'noapte'))
        for p in s.get('personaj', []):
            q = p.split('|')
            if os.path.exists(os.path.join(radacina, q[1])):
                adauga('om', q[0], masoara(os.path.join(radacina, q[1]), 'om'))
    for v in harti:
        s = spec(os.path.join(radacina, v[3]))
        f = s['fundal'][0].split('|')
        adauga('harta', v[0], masoara(os.path.join(radacina, f[0]), 'harta'))
        adauga('harta_noapte', v[0], masoara(os.path.join(radacina, f[1]), 'harta_noapte'))
        for p in s.get('piesa', []):
            q = p.split('|')
            adauga('piesa', q[0], masoara(os.path.join(radacina, q[5]), 'piesa', float(q[4])))
            adauga('piesa_noapte', q[0], masoara(os.path.join(radacina, q[6]), 'piesa_noapte', float(q[4])))
    print('\nIntervalele măsurate (cel mai mic – cel mai mare; mediana):')
    for tip, d in strang.items():
        for k, vals in d.items():
            print(f'  {tip:<13}{k:<18}{fmt(min(vals)):>8} – {fmt(max(vals)):<8} ({fmt(float(np.median(vals)))}; {len(vals)} imagini)')


def main():
    ap = argparse.ArgumentParser(description='Măsoară imagini față de Baumul din Actul 1.')
    ap.add_argument('imagini', nargs='*')
    ap.add_argument('--tip', default='zona', choices=sorted(ETALON))
    ap.add_argument('--scara', type=float, default=0.27, help='la piese: înălțimea din ecran (ca în piesa=)')
    ap.add_argument('--json', help='scrie cifrele într-un fișier')
    ap.add_argument('--etalon', action='store_true', help='măsoară din nou Baumul (din Surse/Baum)')
    a = ap.parse_args()
    if a.etalon:
        etalon(os.getcwd())
        return
    if not a.imagini:
        ap.error('dă cel puțin o imagine sau --etalon')
    toate, bune = {}, True
    for cale in a.imagini:
        m = masoara(cale, a.tip, a.scara)
        bune = arata(cale, m, a.tip) and bune
        toate[cale] = {'tip': a.tip, 'cifre': m,
                       'verdict': {k: v[3] for k, v in judeca(m, a.tip).items()}}
    if a.json:
        with open(a.json, 'w', encoding='utf-8') as f:
            json.dump(toate, f, ensure_ascii=False, indent=1)
    sys.exit(0 if bune else 1)


if __name__ == '__main__':
    main()
