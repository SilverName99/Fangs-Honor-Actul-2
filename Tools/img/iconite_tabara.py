"""The camp's icons (the chores and the camp abilities, ink on parchment like the fight's): each picture in
Surse/Tabara/iconite/ into the game, its almost invisible edge cleared, cut to what shows, 512 px wide, in
Assets/Art/Interfata/Tabara/ (loaded by name, sector_tabara_iconite= in Surse/Sector7/sector.txt).

    python Tools/img/iconite_tabara.py
"""
import glob
import os

import numpy as np
from PIL import Image

SURSE, JOC = 'Surse/Tabara/iconite', 'Assets/Art/Interfata/Tabara'
os.makedirs(JOC, exist_ok=True)
for f in sorted(glob.glob(os.path.join(SURSE, '*.png'))):
    a = np.array(Image.open(f).convert('RGBA'))
    a[a[:, :, 3] <= 10, 3] = 0
    a[a[:, :, 3] >= 245, 3] = 255
    ys, xs = np.nonzero(a[:, :, 3] > 8)
    im = Image.fromarray(a).crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))
    im = im.resize((512, round(512 * im.height / im.width)), Image.LANCZOS)
    dst = os.path.join(JOC, os.path.basename(f))
    im.save(dst, optimize=True)
    print(dst, im.size)
