"""Aripile morii din zona morii, ca să se poată învârti (Claude, 18 decembrie 2026).

Imaginea zonei din Actul 1 (Surse/Baum/moara/moara_zona.png și _noapte) are aripile pictate pe ea, aproape din față.
Seedream 5.5 a făcut aceeași imagine fără aripi (moara_turn.png, _noapte), pusă exact peste ea cu Tools/img/aliniaza.py:
aceea e fundalul zonei. Unealta:

1. ia aripile din imaginea cu aripi: pixelii care diferă de cea fără aripi, doar în jurul celor patru brațe ale crucii
   (de la butuc spre capetele aripilor), cu marginile puțin moi; prin golurile ramelor se vede cerul de dedesubt;
2. le pune într-un pătrat cu butucul la mijloc (în joc se rotesc în jurul lui);
3. noaptea, aripile au aceeași formă, dar sunt prea aproape de cerul nopții ca să se poată despărți singure: se ia
   conturul de zi (după potrivirea dintre imaginea de zi și cea de noapte) cu culorile de noapte.

Scrie Assets/Art/Baum/Moara/moara_aripi.png, moara_aripi_noapte.png și Surse/Baum/moara/moara_aripi.txt (butucul, în
pixeli pe imaginea de 1920×1080, A = 1 fiindcă aripile sunt văzute din față și viteza), citit de „moara=” din
Tools/unity/SatBuilder.cs.

    python Tools/img/moara_zona.py
"""
import os

import cv2
import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Baum', 'moara')
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Baum', 'Moara')
W, H = 1920, 1080

BUTUC = (960, 326)                                       # unde se întâlnesc brațele (pe imaginea de 1920×1080)
CAPETE = [(540, 70), (1385, 55), (565, 650), (1355, 625)]  # capetele celor patru aripi
LATIME = 190                                             # cât de lată e banda în jurul fiecărui braț
PRAG = 34                                                # cât trebuie să difere un pixel ca să fie aripă
VITEZA = 10                                              # grade pe secundă


def potrivire(zi, noapte):
    """Mutarea (dx, dy) a imaginii de noapte față de cea de zi, din marginile lor (luminile diferă)."""
    def margini(cale):
        g = cv2.cvtColor(np.array(Image.open(cale).convert('RGB').resize((W, H), Image.LANCZOS)), cv2.COLOR_RGB2GRAY)
        g = cv2.equalizeHist(g)
        return cv2.Canny(g, 60, 160).astype(np.float32)
    (dx, dy), _ = cv2.phaseCorrelate(margini(zi), margini(noapte))
    return dx, dy


def aripi(cu, fara, contur=None, mutare=(0.0, 0.0)):
    a = np.array(Image.open(cu).convert('RGB').resize((W, H), Image.LANCZOS)).astype(np.float32)
    b = np.array(Image.open(fara).convert('RGB').resize((W, H), Image.LANCZOS)).astype(np.float32)
    dif = np.abs(a - b).max(axis=2)
    dif = cv2.GaussianBlur(dif, (0, 0), 1.2)
    m = (dif > PRAG).astype(np.uint8)
    # doar în jurul brațelor crucii și al butucului
    brate = np.zeros((H, W), np.uint8)
    for c in CAPETE:
        cv2.line(brate, BUTUC, c, 1, LATIME)
    cv2.circle(brate, BUTUC, 70, 1, -1)
    m &= brate
    # găurile mici închise, firele rătăcite scoase
    m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))
    m = cv2.morphologyEx(m, cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))
    n, eti, st, _ = cv2.connectedComponentsWithStats(m)
    pastreaza = np.zeros_like(m)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] > 400:
            pastreaza[eti == i] = 1
    alfa = cv2.GaussianBlur(pastreaza.astype(np.float32), (0, 0), 0.8)
    if contur is not None:   # noaptea: conturul de zi, mutat pe imaginea de noapte
        alfa = cv2.warpAffine(contur, np.float32([[1, 0, mutare[0]], [0, 1, mutare[1]]]), (W, H))
        pastreaza = (alfa > 0.5).astype(np.uint8)
    rgba = np.dstack([a, alfa * 255]).clip(0, 255).astype(np.uint8)
    # pătratul cu butucul la mijloc: cât ajunge cel mai depărtat capăt, plus o margine
    r = int(max(np.hypot(c[0] - BUTUC[0], c[1] - BUTUC[1]) for c in CAPETE) + LATIME)
    p = np.zeros((2 * r, 2 * r, 4), np.uint8)
    x0, y0 = BUTUC[0] - r, BUTUC[1] - r
    sx0, sy0 = max(0, x0), max(0, y0)
    sx1, sy1 = min(W, x0 + 2 * r), min(H, y0 + 2 * r)
    p[sy0 - y0:sy1 - y0, sx0 - x0:sx1 - x0] = rgba[sy0:sy1, sx0:sx1]
    return p, int(pastreaza.sum()), alfa


def main():
    os.makedirs(OUT, exist_ok=True)
    zi = os.path.join(SRC, 'moara_zona.png')
    noapte = os.path.join(SRC, 'moara_zona_noapte.png')
    p, n, contur = aripi(zi, os.path.join(SRC, 'moara_turn.png'))
    Image.fromarray(p).save(os.path.join(OUT, 'moara_aripi.png'))
    print(f'moara_aripi.png: {p.shape[1]}x{p.shape[0]}, {n} pixeli de aripă')
    mutare = potrivire(zi, noapte)
    p, n, _ = aripi(noapte, os.path.join(SRC, 'moara_turn_noapte.png'), contur, mutare)
    Image.fromarray(p).save(os.path.join(OUT, 'moara_aripi_noapte.png'))
    print(f'moara_aripi_noapte.png: noaptea mutată cu ({mutare[0]:.1f}, {mutare[1]:.1f}), {n} pixeli de aripă')
    with open(os.path.join(SRC, 'moara_aripi.txt'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('# Scris de Tools/img/moara_zona.py: butucul pe imaginea de 1920×1080, A (pixeli de ecran pe pixel al\n'
                '# crucii, pe rânduri: aripile sunt văzute din față) și grade pe secundă\n')
        f.write(f'butuc={BUTUC[0]}|{BUTUC[1]}\nA=1|0|0|1\nviteza={VITEZA}\n')


if __name__ == '__main__':
    main()
