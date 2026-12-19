"""The group at the night's camp: each picture in Surse/Tabara/oameni/ (not respinse/) into the game, cut to what is
drawn and at most 1024 px, in Assets/Art/Tabara/Oameni/ (Surse/Tabara/README.md). The pictures on the sleeping bag
(<name>_sac.png and <name>_sac_doarme.png) are cut alike, by what both show, so that one lies exactly over the other.

    python Tools/img/tabara_oameni.py
"""
import glob
import os
from PIL import Image

SURSE, JOC = 'Surse/Tabara/oameni', 'Assets/Art/Tabara/Oameni'
os.makedirs(JOC, exist_ok=True)


def cutie(im):
    return im.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox()


def uneste(a, b):
    return (min(a[0], b[0]), min(a[1], b[1]), max(a[2], b[2]), max(a[3], b[3]))


for f in sorted(glob.glob(os.path.join(SURSE, '*.png'))):
    nume = os.path.basename(f)
    im = Image.open(f).convert('RGBA')
    bb = cutie(im)
    pereche = f.replace('_sac_doarme.png', '_sac.png') if nume.endswith('_sac_doarme.png') else f.replace('_sac.png', '_sac_doarme.png') if nume.endswith('_sac.png') else None
    if pereche and os.path.exists(pereche):
        alta = Image.open(pereche).convert('RGBA')
        if alta.size == im.size:
            bb = uneste(bb, cutie(alta))
    im = im.crop(bb)
    im.thumbnail((1024, 1024), Image.LANCZOS)
    dst = os.path.join(JOC, nume)
    im.save(dst, optimize=True)
    print(dst, im.size)
