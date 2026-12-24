"""Compune un loc al satului așa cum îl arată jocul la o oră anume: fundalul orei, oamenii care sunt atunci acolo, cu
umbra de sub tălpi și cu lumina nopții peste ei, și deasupra tot ce stă în fața lor. Doar citește; nu atinge jocul.

    python Tools/img/previzualizare_loc.py Surse/Satuc/nou/conac_nou.txt iesire.png --ora 12 [--semne dar_promis,cal]
                                           [--detaliu x0,y0,x1,y1] [--fara-umbre]

Citește din fișierul locului (formatul lui Surse/Baum/taverna.txt): fundal=, varianta_fundal=, personaj=, decor de felul
„primplan=”. Omul e pus ca în SatBuilder.cs: x = mijlocul imaginii, y = marginea ei de jos, scara = înălțimea ei, toate
ca fracții din ecran. Condițiile „?semn=a;fara=b” se judecă după --semne. Noaptea: ca în PersonajSat.cs (0,62 / 0,56 /
0,56 afară; în locurile fără imagine de noapte, nimic), venind treptat între 18:30 și 22 și plecând între 4:30 și 7:30.
Umbra de sub tălpi e cea cerută la integrare (Surse/Satuc/nou/integrare.md, 2.2): umbra.png din Assets/Art/Baum/Efecte.
--detaliu taie din ecran cutia dată (pixeli la 1920×1080), pentru privit la mărimea adevărată.
"""
import argparse
import os
import sys

import numpy as np
from PIL import Image, ImageDraw

sys.dont_write_bytecode = True
RADACINA = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
W, H = 1920, 1080
NOAPTE_OM = np.float32([0.62, 0.56, 0.56])
UMBRA = os.path.join(RADACINA, 'Assets', 'Art', 'Baum', 'Efecte', 'umbra.png')
UMBRA_LAT, UMBRA_INALT, UMBRA_OPAC = 0.72, 0.20, 0.42      # of the person's width; of the shadow's own width; by day


def ora(t):
    h, _, m = t.partition(':')
    return float(h) + float(m or 0) / 60


def intre(h, a, b):
    """Is the hour h in [a, b), across midnight too?"""
    return a <= h < b if a < b else (h >= a or h < b)


def noapte(h):
    """0 = day, 1 = night: it comes from 18:30 to 22 and leaves from 4:30 to 7:30."""
    if h >= 18.5:
        return min(1.0, (h - 18.5) / 3.5)
    if h < 7.5:
        return min(1.0, max(0.0, (7.5 - h) / 3.0))
    return 0.0


def deschide(cale):
    p = cale if os.path.isabs(cale) else os.path.join(RADACINA, cale)
    return Image.open(p).convert('RGBA')


def indeplinit(cond, semne):
    for c in cond.lstrip('?').split(';'):
        k, _, v = c.strip().partition('=')
        if k == 'semn' and v not in semne:
            return False
        if k == 'fara' and v in semne:
            return False
    return True


def citeste(cale):
    d = {'fundal': None, 'variante': [], 'oameni': [], 'primplan': []}
    with open(cale, encoding='utf-8') as f:
        for r in f:
            r = r.strip()
            if not r or r.startswith('#'):
                continue
            k, _, v = r.partition('=')
            p = [x.strip() for x in v.split('|')]
            if k == 'fundal':
                d['fundal'] = p
            elif k == 'varianta_fundal':
                d['variante'].append((p[0], ora(p[1]), ora(p[2]), p[3]))
            elif k == 'personaj':
                d['oameni'].append((p[0], p[1], float(p[2]), float(p[3]), float(p[4]), ora(p[5]), ora(p[6]),
                                    p[7] if len(p) > 7 else ''))
            elif k == 'primplan':
                d['primplan'].append([tuple(float(c) for c in q.split(',')) for q in v.split()])
    return d


def fundal(d, h):
    """Day, night over it as much as it has come, each with the picture of its hour."""
    zi = d['fundal'][0]
    nt = d['fundal'][1] if len(d['fundal']) > 1 else None
    for cale, a, b, fel in d['variante']:
        if intre(h, a, b):
            if fel == 'zi':
                zi = cale
            else:
                nt = cale
    f = deschide(zi).resize((W, H), Image.LANCZOS)
    k = noapte(h) if nt else 0.0
    if k > 0:
        f = Image.blend(f, deschide(nt).resize((W, H), Image.LANCZOS), k)
    return f, k


def compune(cale, h, semne=(), umbre=True, oameni=True):
    d = citeste(cale)
    baza, k = fundal(d, h)
    ec = baza.copy()
    if oameni:
        u = Image.open(UMBRA).convert('RGBA') if umbre and os.path.exists(UMBRA) else None
        asezati = []
        for (idp, img, x, y, sc, a, b, cond) in d['oameni']:
            if not intre(h, a, b) and not (a == 0 and b == 24):
                continue
            if cond and not indeplinit(cond, semne):
                continue
            im = deschide(img)
            hh = max(1, round(sc * H))
            ww = max(1, round(im.width * hh / im.height))
            # premultiplied, so that no pale or dark hair is left on the edge
            v = np.asarray(im, np.float32) / 255
            v = np.dstack([v[..., :3] * v[..., 3:], v[..., 3]])
            v = np.dstack([np.asarray(Image.fromarray(v[..., c]).resize((ww, hh), Image.LANCZOS)) for c in range(4)])
            al = np.clip(v[..., 3], 0, 1)
            rgb = np.clip(v[..., :3] / np.maximum(al, 1e-3)[..., None], 0, 1)
            rgb = rgb * (1 - k + k * NOAPTE_OM)
            om = Image.fromarray(np.round(np.dstack([rgb, al]) * 255).astype(np.uint8), 'RGBA')
            px, py = round(x * W - ww / 2), round(y * H - hh)
            col = np.nonzero((al > 0.5).any(0))[0]
            asezati.append((idp, om, px, py, ww, hh, col))
        for (idp, om, px, py, ww, hh, col) in asezati:
            if u is not None and len(col):
                lat = UMBRA_LAT * (col[-1] - col[0])
                us = u.resize((max(2, round(lat)), max(2, round(lat * UMBRA_INALT))), Image.LANCZOS)
                op = UMBRA_OPAC * (1 - 0.35 * k)
                us.putalpha(us.getchannel('A').point(lambda q: round(q * op)))
                cx = px + (col[0] + col[-1]) / 2
                ec.alpha_composite(us, (max(0, round(cx - us.width / 2)), max(0, min(H - us.height, round(py + hh - us.height * 0.62)))))
        for (idp, om, px, py, ww, hh, col) in asezati:
            strat = Image.new('RGBA', (W, H))
            strat.paste(om, (px, py))
            ec.alpha_composite(strat)
    if d['primplan'] and oameni:
        m = Image.new('L', (W * 2, H * 2), 0)
        dr = ImageDraw.Draw(m)
        for pol in d['primplan']:
            dr.polygon([(x * W * 2, y * H * 2) for x, y in pol], fill=255)
        ec.paste(baza, (0, 0), m.resize((W, H), Image.BOX))
    return ec.convert('RGB')


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('loc')
    ap.add_argument('iesire')
    ap.add_argument('--ora', default='12')
    ap.add_argument('--semne', default='')
    ap.add_argument('--detaliu')
    ap.add_argument('--fara-umbre', action='store_true')
    a = ap.parse_args()
    im = compune(a.loc, ora(a.ora), {s for s in a.semne.split(',') if s}, not a.fara_umbre)
    if a.detaliu:
        im = im.crop(tuple(int(v) for v in a.detaliu.split(',')))
    os.makedirs(os.path.dirname(os.path.abspath(a.iesire)), exist_ok=True)
    im.save(a.iesire, **({'quality': 93} if a.iesire.lower().endswith(('jpg', 'jpeg')) else {}))
    print(a.iesire, im.size, 'ora', a.ora)


if __name__ == '__main__':
    main()
