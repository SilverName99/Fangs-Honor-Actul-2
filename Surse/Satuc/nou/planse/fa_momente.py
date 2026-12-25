"""Toate locurile sătucului la cele patru momente ale zilei (8:00, 13:00, 19:00, 23:30), așa cum le arată jocul: harta cu
piesele ei și hanul luminat, oamenii care sunt atunci acolo, umbrele lor, noaptea și lumina orei. Se rulează din rădăcina
proiectului și nu atinge nimic altceva.

    python Surse/Satuc/nou/planse/fa_momente.py planșa.jpg [--semne dar_promis]       o singură planșă
    ... --imagini <dosar> [--ore 19,20:55]                                             și fiecare imagine, la mărimea ei
    ... --vii                                    după fișierele jocului (Surse/Satuc/*.txt), nu după cele din nou/

Lumina orei e cea din Surse/Baum/momente.txt, amestecată ca în MomentulZilei.cs. Lipsesc focurile, fumul, ceața, norii,
trecătorii, strălucirea contururilor și butoanele, pe care le pune jocul.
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
MOMENTE = {'8:00': '1dimineata', '13:00': '2amiaza', '19:00': '3seara', '23:30': '4noapte'}      # as VizualTest names its captures
CHEI = [(4.5, 'Noapte'), (7.5, 'Dimineata'), (13.0, 'Amiaza'), (18.5, 'Seara'), (22.0, 'Noapte')]   # MomentulZilei.oreMomente
L = 640


def noapte(h):
    """0 = day, 1 = night: from 18:30 to 22 and from 4:30 to 7:30, softly at both ends (MomentulZilei.Lin)."""
    t = (h - 18.5) / 3.5 if h >= 18.5 else (7.5 - h) / 3.0 if h < 7.5 else 0.0
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def liniar(a):
    return np.where(a <= 0.04045, a / 12.92, ((np.maximum(a, 0) + 0.055) / 1.055) ** 2.4)


def ecran(a):
    return np.where(a <= 0.0031308, a * 12.92, 1.055 * np.maximum(a, 1e-9) ** (1 / 2.4) - 0.055)


def peste(zi, nt, k):
    """The night over the day, as much as it has come, mixed in linear light, as Unity does: the dusk stays light longer."""
    a, b = (np.asarray(im.convert('RGB'), np.float32) / 255 for im in (zi, nt))
    return Image.fromarray(np.round(np.clip(ecran(liniar(a) * (1 - k) + liniar(b) * k), 0, 1) * 255).astype(np.uint8)).convert('RGBA')


def fundal(d, h):
    """In place of the tool's own: the same pictures of the hour, mixed as the game mixes them."""
    zi, nt = d['fundal'][0], d['fundal'][1] if len(d['fundal']) > 1 else None
    for cale, a, b, fel in d['variante']:
        if pl.intre(h, a, b):
            zi, nt = (cale, nt) if fel == 'zi' else (zi, cale)
    f = pl.deschide(zi).resize((pl.W, pl.H), Image.LANCZOS)
    k = noapte(h) if nt else 0.0
    return (peste(f, pl.deschide(nt).resize((pl.W, pl.H), Image.LANCZOS), k) if k > 0 else f), k


pl.noapte, pl.fundal = noapte, fundal


def lumina(h):
    """The general light at an hour: the two moments around it, mixed as MomentulZilei does it."""
    m = {}
    for r in open('Surse/Baum/momente.txt', encoding='utf-8'):
        if r.startswith('moment='):
            f = r[7:].strip().split('|')
            m[f[0]] = np.array([int(f[1][i:i + 2], 16) / 255 for i in (1, 3, 5)], np.float32) * float(f[2])
    k = max([i for i, (o, _) in enumerate(CHEI) if o <= h], default=len(CHEI) - 1)
    a, b = CHEI[k], CHEI[(k + 1) % len(CHEI)]
    t = ((h - a[0]) % 24) / ((b[0] - a[0]) % 24)
    t = t * t * (3 - 2 * t)
    return m[a[1]] * (1 - t) + m[b[1]] * t


def in_lumina(im, h):
    """The hour's light over the picture (Unity multiplies in linear light)."""
    a = np.asarray(im.convert('RGB'), np.float32) / 255
    return Image.fromarray(np.round(np.clip(ecran(liniar(a) * lumina(h)), 0, 1) * 255).astype(np.uint8))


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
    return peste(zi, sp.compune(spec, noapte=True), k).convert('RGB')


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('iesire')
    ap.add_argument('--semne', default='')
    ap.add_argument('--vii', action='store_true')
    ap.add_argument('--imagini', default='')
    ap.add_argument('--ore', default=','.join(MOMENTE))
    a = ap.parse_args()
    os.chdir(RADACINA)
    semne = {s.strip() for s in a.semne.split(',') if s.strip()}
    f = ImageFont.truetype('segoeui.ttf', 22)
    hl, ore = round(pl.H * L / pl.W), a.ore.split(',')
    T = Image.new('RGB', (len(ore) * (L + 10) + 10, 44 + len(LOCURI) * (hl + 42)), (24, 24, 26))
    d = ImageDraw.Draw(T)
    for j, o in enumerate(ore):
        d.text((14 + j * (L + 10), 10), o, font=f, fill=(240, 240, 240))
    for i, (loc, nume) in enumerate(LOCURI):
        cale = f'Surse/Satuc/{loc}.txt' if a.vii else f'Surse/Satuc/nou/{loc}_nou.txt'
        for j, o in enumerate(ore):
            h = pl.ora(o)
            im = in_lumina(harta(cale, h) if loc == 'satuc' else pl.compune(cale, h, semne), h)
            if a.imagini:
                os.makedirs(a.imagini, exist_ok=True)
                im.save(os.path.join(a.imagini, f'{loc}_{MOMENTE.get(o, o.replace(":", "h"))}.png'))
            T.paste(im.resize((L, hl), Image.LANCZOS), (10 + j * (L + 10), 44 + i * (hl + 42)))
        d.text((14, 44 + i * (hl + 42) + hl + 6), nume, font=f, fill=(215, 215, 215))
    T.save(a.iesire, quality=90)
    print(a.iesire, T.size)


if __name__ == '__main__':
    main()
