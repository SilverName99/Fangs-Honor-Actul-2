"""Noaptea hărților mari (a sectorului și a Aldenorului), din imaginile lor, fără generare: la fel de albastră ca nopțile
din Actul 1 și ale satelor, cu focurile pictate lăsate calde și cu luminițe în orașe. Geamurile caselor rămân stinse,
în afară de han (cerut de autor pentru Baum, 18 decembrie 2026). Tot de aici, un defect pictat acoperit cu ce e în jurul
lui. O cheamă sat_imagini.py; rândurile stau în fișierul hărții, în pixeli pe imaginea de 1920x1080:

  curata=<x,y x,y ...>                        poligonul se acoperă cu ce e în jur, ziua și noaptea
  noapte_albastra=<lumina>|<albastru>|<stins> cât rămâne din lumina nopții, de câte ori e albastrul cât roșul, cât se sting
                                              culorile (0..1)
  arde=<x,y,raza x,y,raza ...>                focurile, felinarele și hanul: ce arde în cercul lor își ține culoarea
  stinge=<x,y,raza x,y,raza ...>              geamurile pictate aprinse la o casă: ce arde în cercul lor se stinge
  lizibil=<de câte ori>|<x,y,rx,ry x,y,rx,ry ...>  numele pictate: în elipsele lor noaptea e de atâtea ori mai luminoasă
  geamuri=<câte>|<tăria>|<x,y x,y ...>        atâtea luminițe în poligon: pe petele mici cele mai închise de lângă un zid,
                                              departe una de alta (aceleași de fiecare dată); „*” în loc de câte: câte una
                                              chiar în fiecare punct dat

Peticele de la „fundal_dupa=” trec prin aceeași noapte, fiindcă se pun înaintea ei.
"""
import cv2
import numpy as np

LUM = np.float32([0.299, 0.587, 0.114])
CALD = np.float32([1.0, 0.70, 0.34])


def _poligon(text, sx, sy):
    p = np.float32([[float(v) for v in q.split(',')] for q in text.split()])
    return np.round(p * np.float32([sx, sy])).astype(np.int32)


def curata(img, spec):
    """Defectele din rândurile curata=, acoperite cu ce e în jur (img: float 0..1, la orice mărime)."""
    if not spec.get('curata'):
        return img
    h, w = img.shape[:2]
    masca = np.zeros((h, w), np.uint8)
    for text in spec['curata']:
        cv2.fillPoly(masca, [_poligon(text, w / 1920, h / 1080)], 255)
    masca = cv2.dilate(masca, np.ones((3, 3), np.uint8))
    y, x = np.nonzero(masca)
    m = 40
    y0, y1, x0, x1 = max(0, y.min() - m), y.max() + m, max(0, x.min() - m), x.max() + m
    loc = np.clip(img[y0:y1, x0:x1, :3] * 255 + 0.5, 0, 255).astype(np.uint8)
    img = img.copy()
    img[y0:y1, x0:x1, :3] = cv2.inpaint(loc, masca[y0:y1, x0:x1], 4, cv2.INPAINT_TELEA).astype(np.float32) / 255
    return img


def _liste(randuri):
    return [tuple(float(v) for v in q.split(',')) for t in randuri for q in t.split()]


def _elipse(h, w, elipse):
    """0..1: cât ține fiecare pixel de una dintre elipse, cu marginea moale."""
    Y, X = np.mgrid[0:h, 0:w].astype(np.float32)
    a = np.zeros((h, w), np.float32)
    for x, y, rx, ry in elipse:
        r = np.hypot((X - x * w / 1920) / (rx * w / 1920), (Y - y * h / 1080) / (ry * h / 1080))
        a = np.maximum(a, np.clip((1 - r) / 0.35, 0, 1))
    return a


def noaptea(img, spec):
    """Noaptea hărții (img: float 0..1, rgba) după rândurile de mai sus; fără noapte_albastra=, neschimbată."""
    if not spec.get('noapte_albastra'):
        return img
    lumina, albastru, stins = (float(v) for v in spec['noapte_albastra'][0].split('|'))
    h, w = img.shape[:2]
    rgb = img[..., :3]
    l = (rgb @ LUM)[..., None]
    # culorile mai stinse, apoi canalele trase spre albastru: media iese cu albastrul de `albastru` ori roșul
    c = rgb * (1 - stins) + l * stins
    r, g, b = c.reshape(-1, 3).mean(0)
    k = np.float32([1, (0.42 + 0.58 * albastru) * 0.98 * r / g, albastru * r / b])
    k *= lumina * l.mean() / ((c * k) @ LUM).mean()
    n = np.clip(c * k, 0, 1)
    # ce arde: cald și mai luminos decât noaptea din jur, doar în cercurile focurilor
    arde, stinge = ([(x, y, r, r) for x, y, r in _liste(spec.get(k, []))] for k in ('arde', 'stinge'))
    if arde or stinge:
        cald = np.clip((rgb[..., 0] - rgb[..., 2] - 0.14) / 0.16, 0, 1) * np.clip((l[..., 0] - 0.16) / 0.14, 0, 1)
        cald = cv2.GaussianBlur(cv2.dilate(cald.astype(np.float32), np.ones((3, 3), np.uint8)), (0, 0), 1.6 * w / 1920)
        rece = n
        m = (cald * _elipse(h, w, arde))[..., None]
        n = n * (1 - m) + rgb * m
        m = (cald * _elipse(h, w, stinge))[..., None]
        n = n * (1 - m) + rece * 0.35 * m      # un geam stins: întunecat, în culoarea nopții
    for t in spec.get('lizibil', []):
        ori, nume = t.split('|')
        n = np.clip(n * (1 + (float(ori) - 1) * _elipse(h, w, _liste([nume]))[..., None]), 0, 1)
    n = _geamuri(n, rgb, spec)
    return np.concatenate([n, img[..., 3:]], -1).astype(np.float32)


def _geamuri(n, rgb, spec):
    if not spec.get('geamuri'):
        return n
    h, w = n.shape[:2]
    s = w / 1920
    l = cv2.GaussianBlur((rgb @ LUM).astype(np.float32), (0, 0), 0.7 * s)
    zid = cv2.dilate(l, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (int(9 * s) | 1,) * 2))
    pata = (cv2.GaussianBlur(l, (0, 0), 4 * s) - l) + 0.35 * (zid - l)   # închis, cu ceva mai deschis lângă
    miez, halou = np.zeros((h, w), np.float32), np.zeros((h, w), np.float32)
    sorti = np.random.RandomState(7)
    for t in spec['geamuri']:
        cate, tarie, text = t.split('|')
        if cate == '*':
            locuri = [(int(round(y * h / 1080)), int(round(x * s))) for x, y in _liste([text])]
        else:
            locuri = []
            masca = np.zeros((h, w), np.uint8)
            cv2.fillPoly(masca, [_poligon(text, s, h / 1080)], 1)
            scor = np.where(masca > 0, pata + 0.03 * sorti.rand(h, w).astype(np.float32), -1)
            departe = 0.62 * np.sqrt(masca.sum() / int(cate))
            for _ in range(int(cate)):
                y, x = np.unravel_index(np.argmax(scor), scor.shape)
                if scor[y, x] <= -1:
                    break
                cv2.circle(scor, (int(x), int(y)), int(max(2, departe)), -1, -1)
                locuri.append((y, x))
        for y, x in locuri:
            q = float(tarie) * sorti.uniform(0.7, 1.15)
            miez[y, x] += q
            halou[y, x] += q
    def pata_de(a, sigma, varf):   # varful unui punct de 1, după neclaritate, e `varf`
        return cv2.GaussianBlur(a, (0, 0), sigma) * (2 * np.pi * sigma * sigma) * varf
    L = pata_de(miez, 0.95 * s, 0.95) + pata_de(halou, 3.4 * s, 0.26)
    return 1 - (1 - n) * (1 - np.clip(L[..., None] * CALD, 0, 0.98))
