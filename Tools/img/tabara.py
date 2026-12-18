"""Imaginile taberei de noapte (Assets/Scripts/Sat/TaberaNoptii.cs), din cele generate în Surse/Tabara/generate:
tabăra din pădure și cea de pe câmp, fiecare cu focul aprins și cu focul stins. Cea cu focul stins e pusă exact peste
cea cu focul aprins (Tools/img/aliniaza.py), ca la trecerea dintre ele să nu se miște nimic; apoi toate sunt aduse la
1920×1080, în Assets/Art/Tabara/.

    python Tools/img/tabara.py
"""
import os
import subprocess
import sys

from PIL import Image

SURSE = 'Surse/Tabara/generate'
IESIRE = 'Assets/Art/Tabara'
PERECHI = [
    ('padure_a_umplut.png', 'padure_a_umplut_stins.png', 'Padure.png', 'PadureStinsa.png'),
    ('camp_b.png', 'camp_b_stins.png', 'Camp.png', 'CampStinsa.png'),
]


def main():
    os.makedirs(IESIRE, exist_ok=True)
    aici = os.path.dirname(os.path.abspath(__file__))
    for aprins, stins, out_a, out_s in PERECHI:
        a = os.path.join(SURSE, aprins)
        s = os.path.join(SURSE, stins)
        aliniat = os.path.join(SURSE, stins.replace('.png', '_aliniat.png'))
        subprocess.run([sys.executable, '-X', 'utf8', os.path.join(aici, 'aliniaza.py'), a, s, aliniat], check=True)
        for src, dst in ((a, out_a), (aliniat, out_s)):
            im = Image.open(src).convert('RGBA')
            # the edges left empty by the alignment take the picture's own colour
            fond = Image.open(a).convert('RGBA')
            fond.alpha_composite(im)
            fond.convert('RGB').resize((1920, 1080), Image.LANCZOS).save(os.path.join(IESIRE, dst))
            print(dst)


if __name__ == '__main__':
    main()
