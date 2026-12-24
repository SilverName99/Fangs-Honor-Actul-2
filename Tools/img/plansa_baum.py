"""Face o planșă de comparație: fiecare imagine nouă lângă perechea ei din Baumul Actului 1, cu cifrele măsurate
dedesubt (verde = în intervalul Baumului, roșu = în afara lui). E ce vede cel care aprobă o imagine a sătucului
(planul sătucului, _teste/revizie/date/satuc_plan.md, partea 4: „fiecare imagine lângă perechea ei, cu cifrele”).

    python Tools/img/plansa_baum.py iesire.jpg --titlu "Hanul, ziua" --coloane 2 \
        "Baum: taverna=Surse/Baum/taverna/taverna_zona.png@zona" \
        "Hanul nou=Surse/Satuc/nou/zone/han.png@zona"

O celulă e „<eticheta>=<imaginea>[@<tip>[:<scara>]][#x0,y0,x1,y1]”:
- <tip> e felul măsurătorii din masoara_baum.py (zona, noapte, noapte_luminata, harta, harta_noapte, piesa,
  piesa_noapte, om); fără el, imaginea e doar arătată. La piese, <scara> e înălțimea lor din ecran (0.27);
- #x0,y0,x1,y1 arată doar o bucată, în pixeli pe imaginea adusă la 1920×1080 (un detaliu 1:1, pentru tușă);
- o imagine cu fundal străveziu e pusă pe gri (--fundal R,G,B).

--latime e lățimea unei celule în pixeli (940), --coloane câte celule pe rând. Scrie un JPEG.
Din alt script: plansa_baum.plansa(iesire, celule, titlu, coloane, latime), cu celule = listă de dicționare
{eticheta, imagine (cale, imagine PIL sau matrice), tip, scara, cutie, nota}.
"""
import argparse
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masoara_baum as mb  # noqa: E402

Image.MAX_IMAGE_PIXELS = None
VERDE, ROSU, ALB, GRI = (140, 220, 140), (255, 120, 110), (240, 240, 240), (165, 165, 165)


def font(marime, gros=False):
    for nume in (('segoeuib.ttf', 'arialbd.ttf') if gros else ('segoeui.ttf', 'arial.ttf')) + ('DejaVuSans.ttf',):
        try:
            return ImageFont.truetype(nume, marime)
        except OSError:
            pass
    return ImageFont.load_default()


def ca_imagine(sursa, fundal):
    if isinstance(sursa, np.ndarray):
        a = sursa if sursa.max() > 1.5 else sursa * 255
        im = Image.fromarray(np.clip(a + 0.5, 0, 255).astype(np.uint8))
    else:
        im = sursa if isinstance(sursa, Image.Image) else Image.open(sursa)
    if im.mode == 'RGB' and 'transparency' in im.info:  # a palette picture made RGB: its black is not a hole
        im = im.copy()
        del im.info['transparency']
    im = im.convert('RGBA')
    bg = Image.new('RGBA', im.size, tuple(fundal) + (255,))
    bg.alpha_composite(im)
    return bg.convert('RGB')


def celula(c, latime, fundal):
    """One tile: the picture fitted to the width, its label and its numbers."""
    im = ca_imagine(c['imagine'], fundal)
    if c.get('cutie'):
        x0, y0, x1, y1 = c['cutie']
        w, h = im.size
        im = im.crop((round(x0 / 1920 * w), round(y0 / 1080 * h), round(x1 / 1920 * w), round(y1 / 1080 * h)))
    inalt = c.get('inaltime')
    if inalt:                                           # a fixed tile height: fit inside, centred
        k = min(latime / im.width, inalt / im.height)
        mic = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
        im = Image.new('RGB', (latime, inalt), tuple(fundal))
        im.paste(mic, ((latime - mic.width) // 2, (inalt - mic.height) // 2))
    else:
        im = im.resize((latime, max(1, round(im.height * latime / im.width))), Image.LANCZOS)
    randuri = [[(c['eticheta'], ALB)]]
    if c.get('tip'):
        m = mb.masoara(c['imagine'], c['tip'], c.get('scara', 0.27))
        rand, lat = [], 0
        f = font(19)
        for cheie, (v, jos, sus, verdict) in mb.judeca(m, c['tip']).items():
            bucata = f"{mb.NUME[cheie]} {mb.fmt(v)}"
            interval = f" ({mb.fmt(jos)}–{mb.fmt(sus)})   "
            l = f.getlength(bucata + interval)
            if lat + l > latime - 16 and rand:
                randuri.append(rand)
                rand, lat = [], 0
            rand += [(bucata, VERDE if verdict == 'da' else ROSU), (interval, GRI)]
            lat += l
        if rand:
            randuri.append(rand)
        c['cifre'] = m
    for nota in c.get('nota', '').split('\n'):
        if nota:
            randuri.append([(nota, GRI)])
    inaltime_text = 34 + 26 * (len(randuri) - 1) + 10
    tile = Image.new('RGB', (latime, im.height + inaltime_text), (24, 24, 24))
    tile.paste(im, (0, 0))
    d = ImageDraw.Draw(tile)
    y = im.height + 6
    for i, rand in enumerate(randuri):
        f = font(23, True) if i == 0 else font(19)
        x = 8
        for text, culoare in rand:
            d.text((x, y), text, fill=culoare, font=f)
            x += f.getlength(text)
        y += 30 if i == 0 else 26
    return tile


def plansa(iesire, celule, titlu='', coloane=2, latime=940, fundal=(104, 104, 104), calitate=90):
    tiles = [celula(c, latime, fundal) for c in celule]
    randuri = [tiles[i:i + coloane] for i in range(0, len(tiles), coloane)]
    spatiu, sus = 10, (58 if titlu else 10)
    W = coloane * latime + (coloane + 1) * spatiu
    H = sus + sum(max(t.height for t in r) + spatiu for r in randuri)
    foaie = Image.new('RGB', (W, H), (12, 12, 12))
    if titlu:
        ImageDraw.Draw(foaie).text((spatiu, 12), titlu, fill=ALB, font=font(30, True))
    y = sus
    for r in randuri:
        for i, t in enumerate(r):
            foaie.paste(t, (spatiu + i * (latime + spatiu), y))
        y += max(t.height for t in r) + spatiu
    os.makedirs(os.path.dirname(os.path.abspath(iesire)), exist_ok=True)
    foaie.save(iesire, quality=calitate)
    print(f'{iesire}: {foaie.width}x{foaie.height}, {len(tiles)} imagini')
    return celule


def main():
    ap = argparse.ArgumentParser(description='Planșă de comparație cu Baumul, cu cifre.')
    ap.add_argument('iesire')
    ap.add_argument('celule', nargs='+')
    ap.add_argument('--titlu', default='')
    ap.add_argument('--coloane', type=int, default=2)
    ap.add_argument('--latime', type=int, default=940)
    ap.add_argument('--fundal', default='104,104,104')
    a = ap.parse_args()
    celule = []
    for text in a.celule:
        eticheta, rest = text.split('=', 1)
        c = {'eticheta': eticheta}
        if '#' in rest:
            rest, cutie = rest.rsplit('#', 1)
            c['cutie'] = [float(v) for v in cutie.split(',')]
        if '@' in rest:
            rest, tip = rest.rsplit('@', 1)
            if ':' in tip:
                tip, scara = tip.split(':')
                c['scara'] = float(scara)
            c['tip'] = tip
        c['imagine'] = rest
        celule.append(c)
    plansa(a.iesire, celule, a.titlu, a.coloane, a.latime, tuple(int(v) for v in a.fundal.split(',')))


if __name__ == '__main__':
    main()
