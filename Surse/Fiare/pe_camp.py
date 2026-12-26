"""The drawing in which a beast stands on the field for a whole round, without what flies about in it: the pebbles under the
hoofs of the reared Pietros would hang in the air till his next turn, and glow under the mouse. It keeps the one great piece of the
drawing and writes a new file; the drawing itself stays as it is, and is the one of the strike.

    <python with cv2 and numpy> -I -X utf8 Surse/Fiare/pe_camp.py      poze/Pietros_Ridicat.png -> poze/Pietros_Ridicat_camp.png
"""
import os
import sys

import cv2
import numpy as np

AICI = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/')
DESENE = ('Pietros_Ridicat',)


def fa(nume):
    a = cv2.imdecode(np.fromfile(f'{AICI}/poze/{nume}.png', np.uint8), cv2.IMREAD_UNCHANGED)
    n, lab, st, _ = cv2.connectedComponentsWithStats((a[..., 3] > 8).astype(np.uint8), connectivity=8)
    mare = 1 + int(st[1:, 4].argmax())
    # its own soft edge too, up to 3 pixels out; nothing else
    pastrat = cv2.dilate((lab == mare).astype(np.uint8), np.ones((7, 7), np.uint8)) > 0
    b = a.copy()
    b[~pastrat] = 0
    cv2.imencode('.png', b, [cv2.IMWRITE_PNG_COMPRESSION, 9])[1].tofile(f'{AICI}/poze/{nume}_camp.png')
    print(f'poze/{nume}_camp.png: {a.shape[1]}x{a.shape[0]}, {n - 2} bucăți mici scoase ({int((a[..., 3] > 8).sum() - (b[..., 3] > 8).sum())} pixeli)')


if __name__ == '__main__':
    if hasattr(sys.stdout, 'reconfigure'):
        sys.stdout.reconfigure(encoding='utf-8')
    for x in DESENE:
        fa(x)
