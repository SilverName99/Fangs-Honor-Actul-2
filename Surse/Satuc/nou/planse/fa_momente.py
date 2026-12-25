"""Planșa cu toate locurile sătucului la cele patru momente ale zilei (8:00, 13:00, 19:00, 23:30), așa cum le arată jocul:
harta cu piesele ei și hanul luminat, oamenii care sunt atunci acolo, umbrele lor, noaptea. Se rulează din rădăcina
proiectului și scrie o singură imagine; nu atinge nimic altceva.

    python Surse/Satuc/nou/planse/fa_momente.py Surse/Satuc/nou/planse/48_cele_patru_momente.jpg [--semne dar_promis]
    python Surse/Satuc/nou/planse/fa_momente.py iesire.jpg --vii      după fișierele jocului (Surse/Satuc/*.txt), după integrare

Ziua și noaptea se amestecă în lumină liniară, ca în Unity (celelalte unelte le amestecă drept, deci amurgul le iese puțin
mai întunecat). Lipsesc: lumina portocalie a serii și cea a dimineții (Surse/Baum/momente.txt), focurile, fumul, ceața,
trecătorii și strălucirea contururilor, pe care le pune jocul.
"""
import argparse
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.dont_write_bytecode = True
RADACINA = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), *['..'] * 4))
sys.path.insert(0, os.path.join(RADACINA, 'Tools', 'img'))
import previzualizare_loc as pl  # noqa: E402
import sat_piese as sp  # noqa: E402

LOCURI = [('satuc', 'Harta'), ('han', 'Hanul'), ('han_sala', 'Sala hanului'), ('posta', 'Casa mesagerilor'),
          ('grajduri', 'Grajdurile'), ('tarc', 'Țarcul'), ('conac', 'Curtea boierului')]
ORE = ['8:00', '13:00', '19:00', '23:30']
W, H, L = 1920, 1080, 640


def liniar(a):
    return np.where(a <= 0.04045, a / 12.92, ((a + 0.055) / 1.055) ** 2.4)


def ecran(a):
    return np.where(a <= 0.0031308, a * 12.92, 1.055 * np.maximum(a, 1e-9) ** (1 / 2.4) - 0.055)


def amesteca(a, b, k):
    """The night over the day, as much as it has come, in linear light."""
    x, y = (np.asarray(i.convert('RGB'), np.float32) / 255 for i in (a, b))
    return Image.fromarray(np.round(np.clip(ecran(liniar(x) * (1 - k) + liniar(y) * k), 0, 1) * 255).astype(np.uint8)).convert('RGBA')


def fundal(d, h):
    zi, nt = d['fundal'][0], d['fundal'][1] if len(d['fundal']) > 1 else None
    for cale, a, b, fel in d['variante']:
        if pl.intre(h, a, b):
            zi, nt = (cale, nt) if fel == 'zi' else (zi, cale)
    f = pl.deschide(zi).resize((W, H), Image.LANCZOS)
    k = pl.noapte(h) if nt else 0.0
    return (amesteca(f, pl.deschide(nt).resize((W, H), Image.LANCZOS), k) if k > 0 else f), k


def harta(cale, h):
    spec = sp.citeste(cale)
    k = pl.noapte(h)
    zi = sp.compune(spec)
    if k == 0:
        return zi
    # the night's pieces, with the lit one (varianta=) while its hours last
    for v in spec.get('varianta', []):
        pid, img, de, pana = v.split('|')[:4]
        if pl.intre(h, float(de), float(pana)):
            spec['piesa'] = ['|'.join(p.split('|')[:6] + [img] + p.split('|')[7:]) if p.split('|')[0] == pid else p for p in spec['piesa']]
    return amesteca(zi, sp.compune(spec, noapte=True), k).convert('RGB')


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('iesire')
    ap.add_argument('--semne', default='')
    ap.add_argument('--vii', action='store_true')
    a = ap.parse_args()
    os.chdir(RADACINA)
    pl.fundal = fundal
    semne = {s.strip() for s in a.semne.split(',') if s.strip()}
    f = ImageFont.truetype('segoeui.ttf', 22)
    hl = round(H * L / W)
    T = Image.new('RGB', (4 * (L + 10) + 10, 44 + len(LOCURI) * (hl + 42)), (24, 24, 26))
    d = ImageDraw.Draw(T)
    for j, o in enumerate(ORE):
        d.text((14 + j * (L + 10), 10), o, font=f, fill=(240, 240, 240))
    for i, (loc, nume) in enumerate(LOCURI):
        cale = f'Surse/Satuc/{loc}.txt' if a.vii else f'Surse/Satuc/nou/{loc}_nou.txt'
        for j, o in enumerate(ORE):
            h = pl.ora(o)
            im = harta(cale, h) if loc == 'satuc' else pl.compune(cale, h, semne)
            T.paste(im.convert('RGB').resize((L, hl), Image.LANCZOS), (10 + j * (L + 10), 44 + i * (hl + 42)))
        d.text((14, 44 + i * (hl + 42) + hl + 6), nume, font=f, fill=(215, 215, 215))
    T.save(a.iesire, quality=90)
    print(a.iesire, T.size)


if __name__ == '__main__':
    main()
