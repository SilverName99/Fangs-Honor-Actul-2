"""Aripile morii din zona morii, ca să se poată învârti (Claude, 18 decembrie 2026; curățate pe 26 decembrie).

Imaginea zonei din Actul 1 (Surse/Baum/moara/moara_zona.png și _noapte) are aripile pictate pe ea, aproape din față.
Seedream 5.5 a făcut aceeași imagine fără aripi (moara_turn.png, _noapte), pusă exact peste ea cu Tools/img/aliniaza.py:
aceea e fundalul zonei. Unealta decupează aripile din imaginea cu aripi, după contururile din
Surse/Baum/moara/aripi_contur.txt (rândurile lui sunt explicate în capul fișierului):

1. fiecare aripă, conturul ei și golurile prin care se vede cerul; marginea exactă o găsește pe desen (GrabCut), la cel
   mult doi pixeli și jumătate de contur, ca să nu mai rămână pe aripă stuf sau zid;
2. brațele și discul din mijloc, întregi; capetele de ramă tăiate de marginea de sus a picturii, desenate mai departe;
3. culoarea de pe margine vine dinăuntrul aripii: altfel, pe fundal închis, se vede un fir deschis din cerul picturii;
4. noaptea, aripile au aceeași formă, cu culorile de noapte (imaginea de noapte e mutată cu un pixel față de cea de zi);
5. le pune într-un pătrat cu butucul la mijloc (în joc se rotesc în jurul lui).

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
K = 4                                                    # de câte ori mai mare se caută marginea
SUS = 24                                                 # rânduri goale deasupra picturii, pentru capetele de ramă
VITEZA = 10                                              # grade pe secundă


def citeste(cale):
    d = {}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if linie and not linie.startswith('#') and '=' in linie:
                k, v = linie.split('=', 1)
                d.setdefault(k, []).append(v.split('|'))
    return d


def puncte(text):
    return np.float32([[float(v) for v in q.split(',')] for q in text.split()])


def imagine(nume):
    return np.array(Image.open(os.path.join(SRC, nume)).convert('RGB').resize((W, H), Image.LANCZOS))


def elipsa(r):
    return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))


def aripa(zi, contur, goluri, sigure):
    """Cât e aripă din fiecare pixel (0..1), pe toată pictura."""
    m = 12
    x0, y0 = np.maximum(np.floor(contur.min(0)) - m, 0).astype(int)
    x1, y1 = np.minimum(np.ceil(contur.max(0)) + m, (W, H)).astype(int)
    loc = np.array(Image.fromarray(zi[y0:y1, x0:x1]).resize(((x1 - x0) * K, (y1 - y0) * K), Image.BICUBIC))

    def plin(poligoane):
        a = np.zeros(loc.shape[:2], np.uint8)
        for p in poligoane:
            cv2.fillPoly(a, [np.round((p - (x0, y0)) * K).astype(np.int32)], 1)
        return a

    forma, gol, sigur = plin([contur]), plin(goluri), plin(sigure)
    plina = forma & (1 - gol)
    harta = np.full(forma.shape, cv2.GC_PR_BGD, np.uint8)
    harta[plina > 0] = cv2.GC_PR_FGD
    harta[cv2.erode(plina, elipsa(10)) > 0] = cv2.GC_FGD
    harta[cv2.dilate(forma, elipsa(26)) == 0] = cv2.GC_BGD
    harta[cv2.erode(gol, elipsa(3)) > 0] = cv2.GC_BGD
    harta[sigur > 0] = cv2.GC_FGD
    cv2.setRNGSeed(1)
    cv2.grabCut(cv2.cvtColor(loc, cv2.COLOR_RGB2BGR), harta, None, np.zeros((1, 65)), np.zeros((1, 65)), 5, cv2.GC_INIT_WITH_MASK)
    a = ((harta == cv2.GC_FGD) | (harta == cv2.GC_PR_FGD)).astype(np.uint8)
    a &= cv2.dilate(forma, elipsa(10))                   # nimic mai departe de contur
    a = cv2.morphologyEx(cv2.morphologyEx(a, cv2.MORPH_OPEN, elipsa(3)), cv2.MORPH_CLOSE, elipsa(3))
    n, eti, stat, _ = cv2.connectedComponentsWithStats(a)
    for i in range(1, n):                                # firele rătăcite
        if stat[i, cv2.CC_STAT_AREA] < 60 * K * K:
            a[eti == i] = 0
    a = (cv2.GaussianBlur(a.astype(np.float32), (0, 0), 0.6 * K) > 0.55).astype(np.float32)
    tot = np.zeros((H, W), np.float32)
    tot[y0:y1, x0:x1] = cv2.resize(a, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA)
    return tot


def poligon_moale(p, h, w):
    """Un poligon cu marginea netedă (0..1)."""
    a = np.zeros((h * K, w * K), np.uint8)
    cv2.fillPoly(a, [np.round(p * K).astype(np.int32)], 1)
    return cv2.resize(a.astype(np.float32), (w, h), interpolation=cv2.INTER_AREA)


def mutarea(zi, noapte, alfa):
    """Cu cât e mutată noaptea față de zi (dx, dy), din marginile desenului, doar unde sunt aripile."""
    def margini(img):
        g = cv2.GaussianBlur(cv2.equalizeHist(cv2.cvtColor(img, cv2.COLOR_RGB2GRAY)).astype(np.float32), (0, 0), 1)
        return np.hypot(cv2.Sobel(g, cv2.CV_32F, 1, 0), cv2.Sobel(g, cv2.CV_32F, 0, 1)) * alfa
    (dx, dy), _ = cv2.phaseCorrelate(margini(zi), margini(noapte))
    return dx, dy


def main():
    os.makedirs(OUT, exist_ok=True)
    trase = citeste(os.path.join(SRC, 'aripi_contur.txt'))
    bx, by, raza = (float(v) for v in trase['butuc'][0][0].split(','))
    zi, noapte = imagine('moara_zona.png'), imagine('moara_zona_noapte.png')

    alfa = np.zeros((H, W), np.float32)
    for care, text in trase['aripa']:
        ale = lambda ce: [puncte(q[1]) for q in trase.get(ce, []) if q[0] == care]
        alfa = np.maximum(alfa, aripa(zi, puncte(text), ale('gol'), ale('sigur')))
    disc = np.float32([[bx + raza * np.cos(t), by + raza * np.sin(t)] for t in np.linspace(0, 2 * np.pi, 72, endpoint=False)])
    for p in [disc] + [puncte(q[1]) for q in trase['brat']]:
        alfa = np.maximum(alfa, poligon_moale(p, H, W))

    dx, dy = mutarea(zi, noapte, cv2.dilate(alfa, np.ones((9, 9))))
    noapte = cv2.warpAffine(noapte, np.float32([[1, 0, -dx], [0, 1, -dy]]), (W, H), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)

    # deasupra picturii: capetele de ramă, desenate mai departe în direcția lor
    alfa = np.vstack([np.zeros((SUS, W), np.float32), alfa])
    imagini = [np.vstack([np.repeat(i[:1], SUS, 0), i]).astype(np.float32) for i in (zi, noapte)]
    Y, X = np.mgrid[0:H + SUS, 0:W].astype(np.float32)
    prag = SUS + 1.5                                     # de aici în jos e pictură bună
    for _, text, directie in trase.get('varf', []):
        ux, uy = (float(v) for v in directie.split(','))
        a = poligon_moale(puncte(text) + (0, SUS), H + SUS, W)
        t = np.clip(prag - Y, 0, None) / uy
        for i, img in enumerate(imagini):
            lung = cv2.remap(img, X + t * ux, Y + t * uy, cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)
            imagini[i] = np.where(((a > 0) & (Y < prag))[..., None], lung, img)
        alfa = np.maximum(alfa, a)

    # culoarea marginii, dinăuntrul aripii
    bun = alfa > 0.98
    bun = cv2.erode(bun.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
    _, eti = cv2.distanceTransformWithLabels((~bun).astype(np.uint8), cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
    yy, xx = np.nonzero(bun)
    unde = np.zeros(eti.max() + 1, np.int64)
    unde[eti[yy, xx]] = np.arange(len(yy))
    aproape = unde[eti]
    margine = (alfa < 0.98) & (alfa > 0)

    # pătratul cu butucul la mijloc: până la cel mai depărtat capăt, cu latura împărțită la 8 (se comprimă)
    cx, cy = int(round(bx)), int(round(by)) + SUS
    yy2, xx2 = np.nonzero(alfa > 0.01)
    r = int(np.ceil((np.hypot(xx2 - cx, yy2 - cy).max() + 4) / 4) * 4)
    for nume, img in zip(('moara_aripi', 'moara_aripi_noapte'), imagini):
        rgb = img.copy()
        rgb[margine] = img[yy[aproape[margine]], xx[aproape[margine]]]
        rgba = np.dstack([rgb, alfa * 255]).clip(0, 255).round().astype(np.uint8)
        rgba[alfa <= 0] = 0
        p = np.zeros((2 * r, 2 * r, 4), np.uint8)
        x0, y0 = cx - r, cy - r
        sy, sx = slice(max(0, y0), min(H + SUS, y0 + 2 * r)), slice(max(0, x0), min(W, x0 + 2 * r))
        p[sy.start - y0:sy.stop - y0, sx.start - x0:sx.stop - x0] = rgba[sy, sx]
        Image.fromarray(p).save(os.path.join(OUT, nume + '.png'), optimize=True)
        print(f'{nume}.png: {2 * r}x{2 * r}, {int((alfa > 0.5).sum())} pixeli de aripă')
    print(f'butucul la ({cx}, {cy - SUS}); noaptea era mutată cu ({dx:.1f}, {dy:.1f})')
    with open(os.path.join(SRC, 'moara_aripi.txt'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('# Scris de Tools/img/moara_zona.py: butucul pe imaginea de 1920×1080, A (pixeli de ecran pe pixel al\n'
                '# crucii, pe rânduri: aripile sunt văzute din față) și grade pe secundă\n')
        f.write(f'butuc={cx}|{cy - SUS}\nA=1|0|0|1\nviteza={VITEZA}\n')


if __name__ == '__main__':
    main()
