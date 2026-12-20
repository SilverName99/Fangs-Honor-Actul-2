"""The portraits of the dialogues (Surse/Dialog/portrete.txt: Act 1's, one for each feeling) and the frame of the dialogue
(Act 1's Interfata/Dialog, which the author allowed to be used as it is): trimmed to what is drawn, the portraits at
most 1000 px high, into Assets/Art/Dialog/Portrete (<cine>_<emotie>.png) and Assets/Art/Interfata/Dialog.

    python Tools/img/portrete_dialog.py
"""
import os
import shutil

from PIL import Image

VN = os.path.join(os.path.expanduser('~'), 'Desktop', 'Fangs&Honor Visual Novel')
PERSONAJE = os.path.join(VN, 'Actul 1', 'Personaje')
DIALOG = os.path.join(VN, 'Actul 1', 'Interfata', 'Dialog')
OUT = 'Assets/Art/Dialog/Portrete'
OUT_DIALOG = 'Assets/Art/Interfata/Dialog'


def main():
    os.makedirs(OUT, exist_ok=True)
    n = 0
    for raw in open('Surse/Dialog/portrete.txt', encoding='utf-8'):
        line = raw.strip()
        if not line.startswith('portret='):
            continue
        cine, emotie, f = (x.strip() for x in line[len('portret='):].split('|'))
        src = f if f.startswith(('Assets/', 'Surse/')) else os.path.join(PERSONAJE, f)
        im = Image.open(src).convert('RGBA')
        im = im.crop(im.getbbox())
        if im.height > 1000:
            im = im.resize((round(im.width * 1000 / im.height), 1000), Image.LANCZOS)
        im.save(os.path.join(OUT, f'{cine}_{emotie}.png'))
        n += 1
    os.makedirs(OUT_DIALOG, exist_ok=True)
    for f in ['ui_dialog.png', 'ui_nume.png', 'ui_alegere.png', 'ui_alegere_hover.png', 'ui_dialog_ornament.png', 'ui_dialog_sageata.png']:
        shutil.copyfile(os.path.join(DIALOG, f), os.path.join(OUT_DIALOG, f))
    print(n, 'portraits;', 'the dialogue frame copied')


if __name__ == '__main__':
    main()
