"""Aripile morii de pe harta satului, ca să se poată învârti (Claude, 17 decembrie 2026).

Piesa morii din Actul 1 (Surse/Baum/harta/piesa_moara.png și varianta de noapte) e desenată cu aripile pe ea: trei se
văd (sus-stânga, sus-dreapta, jos-stânga), a patra e după turn, iar butucul lor e ascuns sub acoperiș. Unealta:

1. desparte turnul de aripi după un contur al turnului (acoperișul, zidul, șopronul și tot ce e jos), desenat aici în
   coordonatele piesei; tot ce e opac în afara lui sunt aripi;
2. scrie turnul fără aripi (piesa_moara_turn.png, _noapte), care ia locul piesei pe hartă;
3. face crucea întreagă a aripilor „din față”: aripile stau într-un plan văzut din unghi, deci pe imagine două aripi
   alăturate nu fac 90°. Din direcțiile aripilor sus-dreapta și sus-stânga (de la butuc) iese transformarea planului
   (A); aripa sus-stânga, cea mai curată, se aduce în plan (A⁻¹), cu bârna ei prelungită până la butuc, și se pune de
   patru ori, la 90°. În joc crucea se rotește în plan și se arată prin A (Tools/unity/SatBuilder.cs, „moara=”);
4. noaptea, la fel, cu turnul și aripa mutate pe piesa de noapte (potrivirea dintre cele două piese).

Scrie Assets/Art/Baum/Harta/moara_aripi.png, moara_aripi_noapte.png și Surse/Baum/harta/moara_aripi.txt: butucul pe
ecran și A în pixeli de ecran pe pixel al crucii, după locul piesei din Surse/Baum/harta.txt.

    python Tools/img/moara.py
"""
import math
import os

import cv2
import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Baum', 'harta')
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Baum', 'Harta')
W, H = 1920, 1080

# În coordonatele piesei de zi (945×1246): conturul turnului, butucul și capetele aripilor
K = 4 / 3
ACOPERIS = [(462, 125), (430, 175), (400, 205), (360, 240), (320, 280), (290, 320), (268, 360), (258, 400), (270, 415),
            (690, 415), (690, 385), (655, 330), (610, 280), (560, 230), (520, 185), (495, 150), (480, 128)]
ZID = [(325, 410), (316, 470), (305, 560), (296, 640), (288, 652), (709, 652), (709, 405)]
JOS = 652                                   # de aici în jos e tot turn (șopronul, lemnele, iarba)
BUTUC = (381 * K, 296 * K)                  # unde se întâlnesc axele aripilor (sub acoperiș)
CAPAT_SD = (680 * K, 60 * K)                # mijlocul capătului aripii sus-dreapta
CAPAT_SS = (160 * K, 45 * K)                # al aripii sus-stânga
R = 420                                     # pixeli ai crucii pe lungimea unei aripi
GRADE_PE_SECUNDA = 12


def masca_turn(dim, transforma=lambda p: p):
    m = Image.new('L', dim, 0)
    d = ImageDraw.Draw(m)
    d.polygon([transforma((x * K, y * K)) for x, y in ACOPERIS], fill=255)
    d.polygon([transforma((x * K, y * K)) for x, y in ZID], fill=255)
    d.polygon([transforma(p) for p in [(0, JOS * K), (dim[0] * 2, JOS * K), (dim[0] * 2, dim[1] * 2), (0, dim[1] * 2)]], fill=255)
    return np.asarray(m) > 0


def potrivire(zi, noapte):
    """Mutarea (mărire, rotire, deplasare) de pe piesa de zi pe cea de noapte."""
    def gri(a):
        return cv2.equalizeHist(cv2.cvtColor((a[..., :3] * (a[..., 3:4] / 255.0)).astype(np.uint8), cv2.COLOR_RGB2GRAY))
    orb = cv2.ORB_create(5000)
    k1, d1 = orb.detectAndCompute(gri(zi), None)
    k2, d2 = orb.detectAndCompute(gri(noapte), None)
    m = sorted(cv2.BFMatcher(cv2.NORM_HAMMING, crossCheck=True).match(d1, d2), key=lambda x: x.distance)[:1000]
    M, inl = cv2.estimateAffinePartial2D(np.float32([k1[x.queryIdx].pt for x in m]), np.float32([k2[x.trainIdx].pt for x in m]),
                                         method=cv2.RANSAC, ransacReprojThreshold=2.5)
    print(f'zi -> noapte: {int(inl.sum())} potriviri bune, mărire {math.hypot(M[0, 0], M[1, 0]):.4f}')
    return M


def cruce(piesa, turn, butuc, A):
    """Crucea din față a aripilor, din aripa sus-stânga a piesei."""
    a = piesa.copy()
    aripi = (a[..., 3] > 10) & ~turn
    n, eti, stat, _ = cv2.connectedComponentsWithStats(aripi.astype(np.uint8))
    # aripa sus-stânga: pata ale cărei puncte sunt cele mai apropiate de capătul ei
    tinta = np.float32(butuc) + A @ np.float32([0, 1])
    alese = min(range(1, n), key=lambda i: np.min(np.hypot(*(np.argwhere(eti == i)[:, ::-1] - tinta).T)))
    a[eti != alese] = 0
    S = int(2 * 1.12 * R)
    c = S / 2
    # pixelul (u, v) al crucii vine din piesă de la butuc + A ((u, v) - c) / R
    M = np.zeros((2, 3), np.float32)
    M[:, :2] = A / R
    M[:, 2] = np.float32(butuc) - (A / R) @ np.float32([c, c])
    ar = cv2.warpAffine(a, M, (S, S), flags=cv2.INTER_LINEAR | cv2.WARP_INVERSE_MAP, borderMode=cv2.BORDER_CONSTANT)
    # bârna, prelungită până la butuc: rândul de la capătul dinspre butuc al aripii, repetat
    rand = np.nonzero(ar[:, :, 3].max(1) > 40)[0]
    r0 = rand.min()
    profil = ar[r0 + 6].copy()
    lat = np.nonzero(profil[:, 3] > 40)[0]
    mij = int(lat.mean()) if len(lat) else int(c)
    profil[:max(0, mij - 9)] = 0
    profil[mij + 10:] = 0
    for v in range(int(c) - 10, r0 + 6):
        ar[v] = np.where(ar[v, :, 3:4] > profil[:, 3:4], ar[v], profil)
    tot = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    for unghi in (0, 90, 180, 270):
        r = cv2.warpAffine(ar, cv2.getRotationMatrix2D((c, c), unghi, 1.0), (S, S), flags=cv2.INTER_LINEAR)
        tot.alpha_composite(Image.fromarray(r, 'RGBA'))
    return tot


def asezare_piesa():
    """Locul piesei morii pe ecran, din harta.txt: colțul din stânga sus și pixeli de ecran pe pixel de piesă."""
    with open(os.path.join(ROOT, 'Surse', 'Baum', 'harta.txt'), encoding='utf-8') as f:
        for linie in f:
            if linie.startswith('piesa=moara|'):
                c = linie.strip().split('=', 1)[1].split('|')
                x, y, sc = float(c[2]), float(c[3]), float(c[4])
                src = Image.open(os.path.join(ROOT, c[5]))
                th = sc * H
                k = th / src.height
                return x * W - src.width * k / 2, y * H - th, k
    raise SystemExit('nu e piesa=moara în harta.txt')


def main():
    zi = np.array(Image.open(os.path.join(SRC, 'piesa_moara.png')).convert('RGBA'))
    noapte = np.array(Image.open(os.path.join(SRC, 'piesa_moara_noapte.png')).convert('RGBA'))
    v1 = np.float32(CAPAT_SD) - np.float32(BUTUC)
    v2 = np.float32(CAPAT_SS) - np.float32(BUTUC)
    A = np.stack([v1, v2], 1)                                  # planul (1, 0) -> aripa sus-dreapta, (0, 1) -> sus-stânga

    turn_zi = masca_turn((zi.shape[1], zi.shape[0]))
    M = potrivire(zi, noapte)
    spre_noapte = lambda p: tuple((M[:, :2] @ np.float32(p) + M[:, 2]).tolist())
    turn_noapte = masca_turn((noapte.shape[1], noapte.shape[0]), spre_noapte)
    butuc_n = spre_noapte(BUTUC)
    A_n = M[:, :2] @ A

    for img, turn, nume in ((zi, turn_zi, 'piesa_moara_turn.png'), (noapte, turn_noapte, 'piesa_moara_turn_noapte.png')):
        t = img.copy()
        t[~turn] = 0
        Image.fromarray(t, 'RGBA').save(os.path.join(SRC, nume), optimize=True)
        print(nume)
    os.makedirs(OUT, exist_ok=True)
    cruce(zi, turn_zi, BUTUC, A).save(os.path.join(OUT, 'moara_aripi.png'), optimize=True)
    cruce(noapte, turn_noapte, butuc_n, A_n).save(os.path.join(OUT, 'moara_aripi_noapte.png'), optimize=True)

    st, su, k = asezare_piesa()
    bx, by = st + BUTUC[0] * k, su + BUTUC[1] * k
    As = A * k / R                                               # pixeli de ecran pe pixel al crucii
    with open(os.path.join(SRC, 'moara_aripi.txt'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('# Scris de Tools/img/moara.py: butucul pe ecran (pixeli la 1080), A (pixeli de ecran pe pixel al crucii,\n')
        f.write('# pe rânduri) și grade pe secundă\n')
        f.write(f'butuc={bx:.2f}|{by:.2f}\n')
        f.write(f'A={As[0, 0]:.5f}|{As[0, 1]:.5f}|{As[1, 0]:.5f}|{As[1, 1]:.5f}\n')
        f.write(f'viteza={GRADE_PE_SECUNDA}\n')
    print(f'butuc ({bx:.1f}, {by:.1f}), A {np.round(As, 4).tolist()}')


if __name__ == '__main__':
    main()
