"""Podul de piatră după ce cade garnizoana: peticele de zi și de noapte puse exact peste harta Sectorului 7.

Din liber_zi_gen.png (bucata de zi, repictată cu Nano Banana 3 la aceeași mărime ca zi_a.png) păstrează doar ce s-a
schimbat cu adevărat, într-o mască moale; restul rămâne harta, pixel cu pixel. Noaptea iese din zi, fără altă generare:
culorile zi -> noapte sunt învățate din perechile care există (harta de dinainte de garnizoană și bucățile zi_a/noapte_a
unde nu bate lumina focului), iar focul, făclia de la poartă și lumina lor se sting.

    python Surse/Sector7/pod/liber.py          (din rădăcina proiectului; scrie liber_zi.png și liber_noapte.png)
"""
import os

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
S7 = os.path.dirname(AICI)
BUCATA = (880, 1200, 1600, 1604)      # the painted piece on the 3840x2160 map (zi_a.png is this piece, 2720x1530)
PETIC = (1252, 1328, 1516, 1596)      # the patch on the same map: even numbers, so it is whole at 1920x1080 too
# what the model was allowed to repaint, on the 2720x1530 piece
VOIE = [(1415, 735), (1575, 520), (1600, 495), (1700, 515), (1760, 655), (1900, 690), (1925, 800), (1890, 880), (1960, 880),
        (1995, 860), (2030, 880), (2130, 925), (2215, 950), (2345, 1000), (2385, 1055), (2385, 1250), (2020, 1460),
        (1960, 1450), (1820, 1410), (1690, 1330), (1595, 1255), (1595, 1065), (1500, 1070), (1415, 1045)]


def deschide(cale):
    return Image.open(cale).convert('RGB')


def gauss(x, sigma):
    return cv2.GaussianBlur(x.astype(np.float32), (0, 0), sigma)


def disc(r):
    return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))


def masca_zilei(vechi, nou):
    """Where the piece truly changed: soft, without the ragged line the model leaves along the border of its mask."""
    voie = np.zeros(vechi.shape[:2], np.uint8)
    cv2.fillPoly(voie, [np.array(VOIE, np.int32)], 1)
    inauntru = cv2.distanceTransform(voie, cv2.DIST_L2, 5)
    dif = np.abs(nou.astype(np.float32) - vechi.astype(np.float32)).max(2)
    miez = cv2.morphologyEx(((gauss(dif, 2.0) > 11) & (inauntru > 20)).astype(np.uint8), cv2.MORPH_OPEN, disc(2))
    n, et, st, _ = cv2.connectedComponentsWithStats(miez)
    m = np.isin(et, [i for i in range(1, n) if st[i, cv2.CC_STAT_AREA] >= 220]).astype(np.uint8)
    cv2.ellipse(m, (1912, 881), (34, 16), 0, 0, 360, 1, -1)      # the tip of the third banner's crossbar, past the border
    inauntru[840:920, 1870:1970] = 99
    m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, disc(12))
    afara = m.copy()
    cv2.floodFill(afara, np.zeros((m.shape[0] + 2, m.shape[1] + 2), np.uint8), (0, 0), 1)
    m = cv2.dilate(m | (1 - afara), disc(9))
    m = np.clip(gauss(m, 4.0), 0, 1)
    m[inauntru < 6] = 0
    return m


def trasaturi(d):
    """What the night's colour is told from: the pixel's day colour and the soft light around it."""
    r, g, b = d[..., 0], d[..., 1], d[..., 2]
    s = gauss(d, 14)
    pond = np.array([0.3, 0.59, 0.11], np.float32)
    lum, sl = d @ pond, s @ pond
    return np.stack([np.ones_like(r), r, g, b, r * r, g * g, b * b, r * g, r * b, g * b, lum ** 3,
                     s[..., 0], s[..., 1], s[..., 2], sl * sl, lum * sl, (r - b) * sl], -1)


def noaptea(zi_v, noapte_v, zi_n, masca):
    """The night of the edited day, and where it replaces the old night (the changes, the fire's and the torch's light)."""
    H, W = zi_v.shape[:2]
    a, n, b = (x.astype(np.float32) / 255 for x in (zi_v, noapte_v, zi_n))
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    foc = np.hypot((xx - 1992) / 1.25, yy - 1175)                # far from the two flames the old pair is honest
    faclie = np.hypot(xx - 1688, yy - 1225)
    cinstit = (foc > 430) & (faclie > 330)
    aproape = np.exp(-(((xx - 1850) / 620) ** 2 + ((yy - 1000) / 460) ** 2))

    rng = np.random.default_rng(7)
    Ta = trasaturi(a)
    k = Ta.shape[-1]
    i1 = rng.choice(np.flatnonzero(cinstit.ravel()), 260000, replace=False)
    i2 = rng.choice(np.flatnonzero((aproape > 0.3).ravel()), 200000, replace=False)
    v8 = [np.asarray(deschide(f'{S7}/generate/v8_{x}.png').crop(BUCATA).resize((W, H), Image.BICUBIC), np.float32) / 255
          for x in ('zi', 'noapte')]                             # the same place before the garrison
    X = np.concatenate([Ta.reshape(-1, k)[i1], trasaturi(v8[0]).reshape(-1, k)[i2]])
    Y = np.concatenate([n.reshape(-1, 3)[i1], v8[1].reshape(-1, 3)[i2]])
    w = np.concatenate([aproape.ravel()[i1] + 0.05, aproape.ravel()[i2]])
    sw = np.sqrt(w)[:, None]
    for _ in range(3):                                           # least squares, the odd pixels counted less each time
        M, *_ = np.linalg.lstsq(X * sw, Y * sw, rcond=None)
        e = np.abs(X @ M - Y).max(1)
        sw = np.sqrt(w / (1 + (e / 0.05) ** 2))[:, None]
    print(f'culorile nopții, învățate: eroarea mijlocie {np.median(e):.3f}')
    vechi, nou = np.clip(Ta @ M, 0, 1), np.clip(trasaturi(b) @ M, 0, 1)
    # the slow error where the pair is honest, spread softly, so the join has no step of tone
    bun = (cinstit & (np.abs(vechi - n).max(2) < 0.12)).astype(np.float32)
    corectie = np.stack([gauss((n[..., c] - vechi[..., c]) * bun, 70) for c in range(3)], -1) / (gauss(bun, 70)[..., None] + 0.02)
    vechi, nou = np.clip(vechi + corectie, 0, 1), np.clip(nou + corectie, 0, 1)

    dif = n - vechi
    cald = gauss(np.clip(dif[..., 0] * 0.6 + dif[..., 1] * 0.4, 0, 1), 10)
    lum = ((cald > 0.022) & (~cinstit | (cald > 0.05)) & (np.minimum(foc / 640, faclie / 420) < 1)).astype(np.uint8)
    cate, et, st, _ = cv2.connectedComponentsWithStats(cv2.morphologyEx(lum, cv2.MORPH_OPEN, disc(8)))
    lum = np.isin(et, [i for i in range(1, cate) if st[i, 4] > 9000]).astype(np.uint8)
    lum = cv2.morphologyEx(lum, cv2.MORPH_CLOSE, disc(40))
    cv2.fillPoly(lum, [np.array([(1655, 1180), (1720, 1180), (1725, 1330), (1670, 1330)], np.int32)], 1)   # the torch
    return np.rint(nou * 255).astype(np.uint8), np.maximum(masca, np.clip(gauss(cv2.dilate(lum, disc(26)), 18), 0, 1))


def petic(nou, masca, harta, iesire):
    """The changed pixels at the map's size, cut to the patch, with the mask as alpha."""
    w, h = BUCATA[2] - BUCATA[0], BUCATA[3] - BUCATA[1]
    c = np.asarray(Image.fromarray(nou).resize((w, h), Image.LANCZOS))
    m = np.asarray(Image.fromarray(masca.astype(np.float32), mode='F').resize((w, h), Image.LANCZOS)).clip(0, 1)
    a = np.rint(np.where(m < 0.012, 0, m) * 255).astype(np.uint8)
    x0, y0, x1, y1 = PETIC[0] - BUCATA[0], PETIC[1] - BUCATA[1], PETIC[2] - BUCATA[0], PETIC[3] - BUCATA[1]
    dinafara = a.copy()
    dinafara[y0:y1, x0:x1] = 0
    assert dinafara.max() == 0, 'masca iese din petic'
    baza = np.asarray(deschide(harta).crop(PETIC))
    c, a = c[y0:y1, x0:x1], a[y0:y1, x0:x1]
    c = np.where(a[..., None] > 0, c, baza)                      # under a zero alpha, the map's own colour: no dark rim
    Image.fromarray(np.dstack([c, a])).save(iesire, optimize=True)
    print(f'{os.path.basename(iesire)}: {x1 - x0}x{y1 - y0}, pe hartă la {PETIC[0]},{PETIC[1]}; {(a > 0).sum()} pixeli schimbați')


def main():
    zi_v, noapte_v = np.asarray(deschide(f'{AICI}/zi_a.png')), np.asarray(deschide(f'{AICI}/noapte_a.png'))
    zi_n = np.asarray(deschide(f'{AICI}/liber_zi_gen.png'))
    assert zi_n.shape == zi_v.shape
    m = masca_zilei(zi_v, zi_n)
    petic(zi_n, m, f'{S7}/sector_zi.png', f'{AICI}/liber_zi.png')
    noapte_n, mn = noaptea(zi_v, noapte_v, zi_n, m)
    petic(noapte_n, mn, f'{S7}/sector_noapte.png', f'{AICI}/liber_noapte.png')


if __name__ == '__main__':
    main()
