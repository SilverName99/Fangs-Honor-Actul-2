"""Lipește înapoi, într-o imagine mare, o bucată din ea repictată de un model (de ex. sectorul lui Baum pe harta
Aldenorului, cerut de autor: hărțile se pot face pe bucăți și lipite). Bucata repictată e pusă întâi exact peste
bucata veche (Tools/img/aliniaza.py: modelul o mută sau o întinde puțin), apoi intră în imaginea mare cu marginile
pierdute treptat, ca să nu se vadă unde s-a lipit.

    python Tools/img/lipeste_bucata.py <mare.png> <bucata_repictata.png> <x0,y0,x1,y1> <iesire.png> [margine]

x0,y0,x1,y1 = unde a fost tăiată bucata din imaginea mare (pixeli); margine = cât din bucată (parte din latura ei
mică) se pierde treptat la margini, 0.08 dacă lipsește.
"""
import os
import subprocess
import sys
import tempfile

import numpy as np
from PIL import Image, ImageFilter


def main():
    mare = Image.open(sys.argv[1]).convert('RGB')
    x0, y0, x1, y1 = [int(v) for v in sys.argv[3].split(',')]
    margine = float(sys.argv[5]) if len(sys.argv) > 5 else 0.08
    w, h = x1 - x0, y1 - y0
    with tempfile.TemporaryDirectory() as d:
        veche = os.path.join(d, 'veche.png')
        pusa = os.path.join(d, 'pusa.png')
        mare.crop((x0, y0, x1, y1)).save(veche)
        aici = os.path.dirname(os.path.abspath(__file__))
        subprocess.run([sys.executable, '-I', '-X', 'utf8', os.path.join(aici, 'aliniaza.py'), veche, sys.argv[2], pusa], check=True)
        bucata = Image.open(pusa).convert('RGB').resize((w, h), Image.LANCZOS)
    # full inside, fading to nothing at the crop's edges
    m = int(min(w, h) * margine)
    masca = Image.new('L', (w, h), 0)
    masca.paste(255, (m, m, w - m, h - m))
    masca = masca.filter(ImageFilter.GaussianBlur(m / 2.5))
    # the edges of the picture itself stay painted (the crop at the map's edge): no fading there
    a = np.asarray(masca, np.float32)
    if x1 >= mare.width:
        a[:, w - m:] = np.maximum(a[:, w - m:], a[:, w - m - 1:w - m])
    if y1 >= mare.height:
        a[h - m:, :] = np.maximum(a[h - m:, :], a[h - m - 1:h - m, :])
    masca = Image.fromarray(a.astype(np.uint8))
    vechi = mare.crop((x0, y0, x1, y1))
    mare.paste(Image.composite(bucata, vechi, masca), (x0, y0))
    mare.save(sys.argv[4])
    print('ok')


if __name__ == '__main__':
    main()
