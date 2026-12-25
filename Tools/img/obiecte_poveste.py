"""The pictures of the story things (the inventory's page turned by the cloth sign, Assets/Scripts/Sat/ObiectePoveste.cs):

- Scrisoare.png: the lord's letter, an unrolled parchment with a green seal (no writing on it: nobody reads it on the way);
- Steag.png: the garrison's banner, torn red cloth with a skull, tied to a broken staff.

    python Tools/img/obiecte_poveste.py [<folder>]          (from the project's root; default: Assets/Resources/Poveste)

They lie large on the inventory's plank: 330 and 430 pixels wide on a 1920 screen, a third more on a 2560 one. So both were
painted anew, larger, after the small pictures that were here (25 December 2026; how: Surse/Interfata/poveste/README.md), on
flat grey; here they are only taken off it and brought to 700 pixels. The small ones came from the scroll on Act 1's cloth
sign, its red wax made green, and from the picture of the bridge set free: the first version of this file cut them.

Then: python Tools/img/inventar_piese.py (their shadow and light), and InterfataBuilder.Build with Surse/Interfata/inventar.txt,
which imports the folder too, each file as one whole sprite.
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from de_pe_gri import de_pe_gri, taiat

OUT = 'Assets/Resources/Poveste'
DIN = 'Surse/Interfata/poveste/'
MARE = 700
# the picture they are on and the part of it
LUCRURI = {
    'Scrisoare': ('scrisoare_nano_2.png', None),
    'Steag': ('poveste_nano_1.png', (1250, 480, 2700, 1060)),
}


def muchia_de_sus(C, a, de_la=250, pana_la=1610):
    """The upper edge of the parchment kept the steps of the small picture it was painted after: one smooth curve just under
    them, with the thin brown line the other edges have. (de_la, pana_la: from the roll at the left to the one at the right)"""
    x = np.arange(de_la, pana_la)
    sus = np.argmax(a[:, de_la:pana_la] > .5, 0).astype(np.float32)
    plin = np.pad(sus, 200, mode='reflect', reflect_type='odd')
    neted = cv2.GaussianBlur(plin[None], (0, 0), 55)[0, 200:-200]
    w = np.clip(np.minimum(x - de_la, pana_la - 1 - x) / 90, 0, 1)
    linia = sus * (1 - w) + (neted + max(0, (sus - neted)[90:-90].max())) * w
    d = np.arange(a.shape[0])[:, None] - linia[None]                # how far under the curve
    a[:, de_la:pana_la] *= np.clip(d + .5, 0, 1)
    k = (np.clip(1 - d / 7, 0, 1) * (d > -1) * .8 * w)[..., None]
    C[:, de_la:pana_la] = C[:, de_la:pana_la] * (1 - k) + np.array([112, 64, 24]) * k
    return C, a


def lucrul(foaie, cutie):
    im = Image.open(DIN + foaie).convert('RGB')
    C, a = de_pe_gri(im.crop(cutie) if cutie else im, fara_gri=True)
    r = taiat(*(muchia_de_sus(C, a) if foaie.startswith('scrisoare') else (C, a)), MARE)
    # (each side a multiple of four: Unity can only compress such pictures)
    plin = Image.new('RGBA', tuple(-(-x // 4) * 4 for x in r.size))
    plin.paste(r, (0, 0))
    a = np.asarray(plin).copy()
    a[a[..., 3] == 0] = 0
    return Image.fromarray(a, 'RGBA')


def main():
    out = sys.argv[1] if len(sys.argv) > 1 else OUT
    os.makedirs(out, exist_ok=True)
    for nume, de_unde in LUCRURI.items():
        p = lucrul(*de_unde)
        p.save(f'{out}/{nume}.png', optimize=True)
        print(f'{out}/{nume}.png', p.size)


if __name__ == '__main__':
    main()
