"""The group at the night's camp: each picture in Surse/Tabara/oameni/ (not respinse/) into the game, cut to what is
drawn and at most 1024 px, in Assets/Art/Tabara/Oameni/ (Surse/Tabara/README.md).

    python Tools/img/tabara_oameni.py
"""
import glob
import os
from PIL import Image

SURSE, JOC = 'Surse/Tabara/oameni', 'Assets/Art/Tabara/Oameni'
os.makedirs(JOC, exist_ok=True)
for f in sorted(glob.glob(os.path.join(SURSE, '*.png'))):
    im = Image.open(f).convert('RGBA')
    bb = im.getchannel('A').point(lambda v: 255 if v > 8 else 0).getbbox()
    im = im.crop(bb)
    im.thumbnail((1024, 1024), Image.LANCZOS)
    dst = os.path.join(JOC, os.path.basename(f))
    im.save(dst, optimize=True)
    print(dst, im.size)
