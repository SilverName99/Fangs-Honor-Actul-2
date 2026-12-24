"""Copacii din zare trec în toamnă, coroană cu coroană, din unealtă: ocru, auriu, ruginiu, câte una rămasă verde-închis.
Desenul frunzelor, lumina dintr-o parte și ceața de la poale rămân cum erau; cerul, câmpul și iarba nu se ating.

    python Tools/img/toamna.py intrare.png iesire.png --reteta x.txt [--noapte zi.png --cat 0.5] [--verifica v.jpg]

Ce face: din conturul copacilor (tras de mână, la câțiva pixeli) scoate marginea adevărată a frunzelor; citește cât din
fiecare loc e copac și cât e ceață, și schimbă numai copacul de sub ceață; în fiecare coroană, frunza luminată merge spre o
nuanță și cea din umbră spre alta. La poale, unde frunzele se pierd în ceață, culoarea se stinge. La noapte (--noapte), locurile, coroanele și lumina se citesc din imaginea de zi, iar
frunzele luminate pierd o parte din albastru, ca toamna din nopțile fermei Baumului: așa nu-și schimbă culoarea seara.

Rândurile din rețetă (aceleași în rețeta lui termina_zona.py; celelalte rânduri se sar). Punctele sunt la 1920×1080:
- arbori=<poligon>                conturul tuturor copacilor care se schimbă („+” leagă, „;” scoate); jos trece prin ceață;
- coroana=x,y,rx,ry|h1,h2|s1,s2[|lumină[|cât]]    o coroană: centrul și jumătățile ei; nuanța (0–360) și saturația (0–1) ale
                                  frunzei luminate și ale celei din umbră; de câte ori e mai luminoasă frunza luminată
                                  (1.15); cât din drum (1; 0 = rămâne verde). Între două coroane se trece lin;
- ruginiu=<poligon>|h|s|cât|parte[|mărime]    pete pe un deal împădurit: ce nuanță și ce saturație, cât din drum, ce parte
                                  din deal (0–1) și cât de mari sunt (14 pixeli).
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import noapte_ca_baum as nb  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])
W, H = 1920, 1080
CHEI = ('arbori', 'coroana', 'ruginiu')


def g(a, s):
    return cv2.GaussianBlur(a, (0, 0), s)


def treapta(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def lista(cale):
    r = {k: [] for k in CHEI}
    with open(cale, encoding='utf-8') as f:
        for rand in f:
            cheie, _, val = (t.strip() for t in rand.partition('='))
            if cheie in CHEI:
                r[cheie].append(val)
    return r


def marginea(rgb, m, raza=5, eps=4e-4):
    """A rough outline taken to the real edge of the leaves (guided filter, on the picture's three colours)."""
    def b(a):
        return cv2.blur(a, (2 * raza + 1, 2 * raza + 1))

    p = m.astype(np.float32)
    mi, mp = b(rgb), b(p)
    cov = np.zeros((H, W, 3, 3), np.float32)
    for i in range(3):
        for j in range(i, 3):
            cov[..., i, j] = cov[..., j, i] = b(rgb[..., i] * rgb[..., j]) - mi[..., i] * mi[..., j]
    cov += np.eye(3, dtype=np.float32) * eps
    cr = np.stack([b(rgb[..., i] * p) - mi[..., i] * mp for i in range(3)], -1)
    a = np.linalg.solve(cov, cr[..., None])[..., 0]
    c = mp - (a * mi).sum(-1)
    q = (b(a.astype(np.float32)) * rgb).sum(-1) + b(c.astype(np.float32))
    return treapta(q, 0.25, 0.8)


def ceata(rgb, m):
    """How much of each place is tree and how much is mist (from the darkest thing around it), and the mist's colour."""
    y = rgb.max(-1)
    ys, xs = np.where(m)
    jos = ys.max()
    banda = g(rgb, 6)[jos - 4:jos + 4].mean(0)                       # the mist just under the trees, along the picture
    banda = cv2.GaussianBlur(banda[None], (0, 0), 30, borderType=cv2.BORDER_REPLICATE)[0]
    aer = banda.max(-1)[None, :]
    negru = cv2.erode(np.where(m, y, 1.0).astype(np.float32), np.ones((13, 13), np.uint8))
    t = 1 - g(np.minimum(negru, 1.0), 5) / np.maximum(aer, 1e-3)
    return np.clip(t / 0.62, 0, 1), np.broadcast_to(banda[None], rgb.shape)


def hsv(h, s, v):
    return cv2.cvtColor(np.dstack([h % 360, np.clip(s, 0, 1), np.clip(v, 0, 1)]).astype(np.float32), cv2.COLOR_HSV2RGB)


def zgomot(marime, samanta, lat=1.0):
    r = np.random.default_rng(samanta).standard_normal((H, W)).astype(np.float32)
    z = cv2.GaussianBlur(r, (0, 0), marime * lat, sigmaY=marime)
    return z / z.std()


def poalele(zi, a, t):
    """Where the foot of a tree goes under the mist (0-1): more mist than on the leaves above it in the same column, and no
    drawing of leaves left. What is light there is mist, not a lit leaf; a tree that stands all in haze has no such place."""
    n = 61
    sus = cv2.dilate((a * t).astype(np.float32), np.ones((n, 7), np.uint8), anchor=(3, n - 1), borderValue=0)
    fata = np.clip(t / np.maximum(g(sus, 3), 1e-3), 0, 1)
    ly = np.log(np.maximum(zi @ GRI, 0.02))
    desen = np.sqrt(np.maximum(g((ly - g(ly, 4.5)) ** 2, 4.5), 0))
    return (1 - treapta(desen, 0.07, 0.16)) * (1 - treapta(fata, 0.75, 1.0))


def citeste(zi, r):
    """From the day: where the trees are, how much of them shows through the mist, how lit each leaf is, whose crown, and
    where their feet are lost in the mist."""
    m = np.zeros((H, W), bool)
    for t in r['arbori']:
        m |= nb.masca_poligoane(t, W, H)
    a = marginea(zi, m) * (cv2.dilate(m.astype(np.uint8), nb.disc(4)) > 0)
    t, aer = ceata(zi, m)
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    cor, w = [], []
    for i, v in enumerate(r['coroana']):
        b = [q.strip() for q in v.split('|')]
        x, y, rx, ry = (float(q) for q in b[0].split(','))
        cor.append((*(float(q) for q in b[1].split(',')), *(float(q) for q in b[2].split(',')),
                    float(b[3]) if len(b) > 3 else 1.15, float(b[4]) if len(b) > 4 else 1.0))
        d = ((xx - x) / rx) ** 2 + ((yy - y) / ry) ** 2               # its edge goes among the leaves, not in a line
        w.append(np.exp(-2.2 * d * np.exp(0.32 * zgomot(5, 100 + i) + 0.22 * zgomot(2.2, 200 + i))) + 1e-9)
    w = np.stack(w) ** 1.6
    w /= w.sum(0)
    cor = np.float32(cor)
    k = np.tensordot(cor[:, 5], w, 1)                                 # how far each point goes; a green crown lends no hue
    w = w * np.maximum(cor[:, 5], 1e-3)[:, None, None]
    par = [*np.tensordot(cor[:, :5].T, w / w.sum(0), 1), k]           # h1 h2 s1 s2 light share, at each point
    # the tree without its mist, and how lit each leaf is within its own crown
    fara = np.clip((zi - (1 - t[..., None]) * aer) / np.maximum(t, 0.3)[..., None], 0.02, 1)
    y = fara @ GRI
    greu = g(a * t, 26) + 1e-3
    med = g(np.log(y) * a * t, 26) / greu
    dev = np.sqrt(np.maximum(g((np.log(y) - med) ** 2 * a * t, 26) / greu, 1e-3))
    lumina = treapta((np.log(y) - med) / dev, -1.0, 1.1) * treapta(t, 0.35, 0.85)     # mist is light too, but no leaf
    t = t * treapta(t, 0.2, 0.7)                                      # where there is almost only mist, only mist stays
    jos = poalele(zi, a, t)
    return a, t, par, fara, lumina * (1 - jos), 1 - 0.45 * jos


def aplica(rgb, r, cat=1.0):
    """The day."""
    if r['ruginiu']:
        rgb = dealul(rgb, r['ruginiu'], cat, rgb)
    if not r['arbori']:
        return rgb
    a, t, (h1, h2, s1, s2, spor, k), fara, lumina, stins = citeste(rgb, r)
    z = 0.6 * zgomot(5, 3) + 0.6 * zgomot(12, 4)                      # no two branches the same
    v = fara.max(-1)
    nou = hsv(h2 + (h1 - h2) * lumina + 3.0 * z, (s2 + (s1 - s2) * lumina) * (1 + 0.07 * z) * stins * (0.45 + 0.55 * treapta(t, 0.3, 0.9)),
              v * (1.04 + (spor - 1.04) * lumina))
    return np.clip(rgb + (nou - fara) * (a * t * k * cat)[..., None], 0, 1).astype(np.float32)


def noaptea(rgb, zi, r, cat=0.5):
    """The night: the places are read from the day; a lit leaf loses part of its blue, at its own light."""
    if r['ruginiu']:
        rgb = dealul(rgb, r['ruginiu'], 0.5 * cat, zi)
    a, t, (h1, h2, s1, s2, _, k), _, lumina, stins = citeste(zi, r)
    y = rgb @ GRI
    cald = hsv(h2 + (h1 - h2) * lumina, 0.6 * (s2 + (s1 - s2) * lumina) * stins, np.ones_like(y))
    cald *= (y / np.maximum(cald @ GRI, 1e-3))[..., None]
    m = (a * t * k * cat * (0.35 + 0.65 * lumina))[..., None]
    return np.clip(rgb * (1 - m) + cald * m, 0, 1).astype(np.float32)


def dealul(rgb, randuri, cat, zi):
    for i, v in enumerate(randuri):
        b = [q.strip() for q in v.split('|')]
        marime = float(b[5]) if len(b) > 5 else 14.0
        loc = g(nb.masca_poligoane(b[0], W, H).astype(np.float32), 3)
        z = zgomot(marime, 11 + i, 1.5) + 0.5 * zgomot(marime / 3, 31 + i, 1.3)
        prag = np.quantile(z[loc > 0.5], 1 - float(b[4]))
        yz = zi @ GRI
        fir = treapta((yz - g(yz, 9)) / 0.03, -1.0, 0.8)              # the crowns' lit side more than what is between them
        m = loc * treapta(z, prag - 0.35, prag + 0.35) * (0.45 + 0.55 * fir) * float(b[3]) * cat
        y = rgb @ GRI
        nou = hsv(np.full_like(y, float(b[1])) + 4 * zgomot(6, 51 + i), np.full_like(y, float(b[2])), np.ones_like(y))
        nou *= (1.04 * y / np.maximum(nou @ GRI, 1e-3))[..., None]
        rgb = rgb * (1 - m[..., None]) + nou * m[..., None]
    return np.clip(rgb, 0, 1).astype(np.float32)


def main():
    ap = argparse.ArgumentParser(description='Copacii din zare, trecuți în toamnă coroană cu coroană.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--noapte', metavar='ZI', help='imaginea e o noapte: locurile se citesc din ziua aceasta')
    ap.add_argument('--cat', type=float, default=None)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    f = lambda c: np.float32(Image.open(c).convert('RGB')) / 255
    r, rgb = lista(a.reteta), f(a.intrare)
    if rgb.shape[:2] != (H, W):
        raise SystemExit('imaginea trebuie să fie 1920×1080')
    nou = noaptea(rgb, f(a.noapte), r, 0.5 if a.cat is None else a.cat) if a.noapte else aplica(rgb, r, 1.0 if a.cat is None else a.cat)
    Image.fromarray((nou * 255 + 0.5).astype(np.uint8)).save(a.iesire, optimize=True)
    if a.verifica:
        al, t, _, _, lum, _ = citeste(f(a.noapte) if a.noapte else rgb, r)
        v = np.vstack([np.dstack([al, al * t, al * lum])[150:420], nou[150:420]])
        Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8)).save(a.verifica, quality=92)


if __name__ == '__main__':
    main()
