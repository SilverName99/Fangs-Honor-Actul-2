# Dâmb și Zăbavă la tabăra de noapte: din foile pictate (generate/) în imaginile jocului.
#
#   python -I -X utf8 Surse/Tabara/animale/unelte/animale_tabara.py imagini            desenele finite, la mărimea lor, în damb/ și zabava/
#   python -I -X utf8 Surse/Tabara/animale/unelte/animale_tabara.py joc <folder>       aceleași, la mărimea din joc; lângă folder, tabelul locurilor
#   python -I -X utf8 Surse/Tabara/animale/unelte/animale_tabara.py masoara            cât cad cele ude peste cele uscate
#   python -I -X utf8 Surse/Tabara/animale/unelte/animale_tabara.py fete <folder>      cât le acoperă oamenii fețele, după „joc”; de rulat după orice schimbare la LOC
#
# Ce face: taie fiecare animal din foaie și îl așază în cadrul lui, ca treaz, adormit și ud să cadă unul peste altul; îi pune
# umbra dedesubt; aduce în lumina taberei zimbracul în picioare, chiar desenul autorului; face din cod funia calului; prinde
# șuvița roșie (suvita.py). Locurile de pe cele două fundaluri sunt mai jos, la LOC. Nimic nu se generează aici.
# The code's comments are in English, as in the rest of the project.
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
ANIMALE = os.path.dirname(os.path.dirname(os.path.abspath(__file__))).replace('\\', '/')
RAD = os.path.dirname(os.path.dirname(os.path.dirname(ANIMALE)))
AUTOR = 'C:/Users/axise/Desktop/Fangs&Honor Visual Novel/Actul 2/Personaje/Zimbrac/'
GRI = np.float32([0.299, 0.587, 0.114])

# the frames (left, top, width, height in the pixels of the sheets); the ground is on this row of the frame. (In the game
# every picture has both sides a multiple of 4, or Unity leaves it uncompressed.)
CADRU_DAMB, SOL_DAMB = (76, 0, 1840, 834), 773
CADRU_CAL, SOL_CAL = (20, 60, 1000, 881), 840
CADRU_SA, SOL_SA = (440, 1470, 1190, 595), 551
CADRU_PICIOARE, SOL_PICIOARE = (-10, 10, 1420, 1151), 1096


def neted(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def gauss(x, s):
    return cv2.GaussianBlur(x, (0, 0), s) if s > 0 else x


def citeste(cale):
    a = np.asarray(Image.open(cale).convert('RGBA')).astype(np.float32) / 255
    a[..., 3] = np.clip(a[..., 3] * 255 / 254, 0, 1)            # (the generator's opaque is 254)
    a[..., 3] = np.where(a[..., 3] < 0.03, 0, a[..., 3])         # its faint haze goes
    return a


def singur(a, cutie):
    """The largest thing inside a box of the sheet, the rest cleared."""
    x0, y0, x1, y1 = cutie
    s = a[y0:y1, x0:x1].copy()
    n, l, st, _ = cv2.connectedComponentsWithStats((s[..., 3] > 0.1).astype(np.uint8), connectivity=8)
    m = cv2.dilate((l == 1 + int(np.argmax(st[1:, 4]))).astype(np.uint8), np.ones((7, 7), np.uint8))
    s[..., 3] *= m
    f = np.zeros_like(a)
    f[y0:y1, x0:x1] = s
    return f


def inmultit(a):
    p = a.copy()
    p[..., :3] *= p[..., 3:4]
    return p


def desfacut(p):
    a = np.clip(p, 0, 1)
    a[..., :3] = np.where(a[..., 3:4] > 1e-3, a[..., :3] / np.maximum(a[..., 3:4], 1e-3), 0)
    return np.clip(a, 0, 1)


def in_cadru(a, dx, dy, cadru, k=1.0):
    """Moves a drawing into its frame (dx, dy: how far it stands from the first pose on the sheet; k: made larger)."""
    x0, y0, w, h = cadru
    m = np.float32([[k, 0, -(x0 + dx)], [0, k, -(y0 + dy)]])
    return desfacut(cv2.warpAffine(inmultit(a), m, (w, h), flags=cv2.INTER_CUBIC if k >= 1 else cv2.INTER_AREA))


def peste(jos, sus):
    """One picture over another (both not multiplied)."""
    a = sus[..., 3:4] + jos[..., 3:4] * (1 - sus[..., 3:4])
    c = sus[..., :3] * sus[..., 3:4] + jos[..., :3] * jos[..., 3:4] * (1 - sus[..., 3:4])
    return np.dstack([np.where(a > 1e-4, c / np.maximum(a, 1e-4), 0), a])


def lumina_(rgb):
    return (rgb @ GRI)[..., None]


def satura(rgb, k):
    l = lumina_(rgb)
    return np.clip(l + (rgb - l) * k, 0, 1)


def uv(h, w):
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    return x / (w - 1), y / (h - 1)


def mic(a, w):
    """Made smaller, its colour multiplied by its alpha, so that the edges stay clean."""
    h = round(a.shape[0] * w / a.shape[1])
    return desfacut(cv2.resize(inmultit(a), (w, h), interpolation=cv2.INTER_AREA))


def scrie(a, cale):
    os.makedirs(os.path.dirname(cale), exist_ok=True)
    b = np.round(np.clip(a, 0, 1) * 255).astype(np.uint8)
    b[b[..., 3] == 0] = 0
    Image.fromarray(b, 'RGBA').save(cale, optimize=True)


# ---------------------------------------------------------------- the light of the place
# One drawing serves the fire, the night without it and the dawn: the game only tints it, as it does the people. So what
# comes from the distance to the fire is not painted in: it is one number for each picture (LA_FOC), used only while the
# fire burns. Here: the colours a little quieter, the feet a little darker, near the ground.

def loc_damb(a, sol, ploaie=False):
    h, w = a.shape[:2]
    u, v = uv(h, w)
    m = (1.0 - 0.12 * neted(0.30, 0.95, u)) * (1.0 - 0.24 * neted(sol / h - 0.16, sol / h, v))
    return np.dstack([np.clip(satura(a[..., :3], 0.82 if not ploaie else 0.70) * m[..., None] * (1 if not ploaie else 0.96), 0, 1), a[..., 3]])


def loc_picioare_ploaie(a):
    h, w = a.shape[:2]
    u, v = uv(h, w)
    m = (1.0 - 0.10 * neted(0.15, 0.80, u)) * (1 - 0.30 * neted(0.62, 0.95, v))
    return np.dstack([np.clip(satura(a[..., :3], 0.70) * m[..., None] * 0.96, 0, 1), a[..., 3]])


def loc_cal(a, sol, ploaie):
    h, w = a.shape[:2]
    u, v = uv(h, w)
    m = (0.94 + 0.06 * neted(0.30, 0.95, u)) * (1.0 - 0.20 * neted(0.62, sol / h, v))
    if ploaie:
        m = m * 1.03                                               # (the blanket and the wet coat are painted very dark)
    rgb = satura(a[..., :3], 0.84 if not ploaie else 0.80) * m[..., None]
    l = lumina_(rgb)                                               # the white socks held down, far from any light
    sosete = (neted(0.78, 0.84, v) * (1 - neted(0.34, 0.42, u)))[..., None]
    rgb = rgb * (1 - sosete) + sosete * rgb * np.where(l > 0.34, 0.34 + (l - 0.34) * 0.55, l) / np.maximum(l, 1e-4)
    return np.dstack([np.clip(rgb, 0, 1), a[..., 3]])


def loc_sa(a, sol, ploaie=False):
    h, w = a.shape[:2]
    v = uv(h, w)[1]
    m = 0.94 * (1.0 - 0.24 * neted(sol / h - 0.3, sol / h, v))
    return np.dstack([np.clip(satura(a[..., :3], 0.80) * m[..., None], 0, 1), a[..., 3]])


# ---------------------------------------------------------------- the ground under them

def margine_moale(a, sol, k, seed):
    """The lower edge is never a ruler's line: some hairs lower, some higher."""
    h, w = a.shape[:2]
    val = gauss(np.random.default_rng(seed + 1).normal(0, 1, (1, w)).astype(np.float32), 2.4 * k)[0]
    jos = sol - 0.9 * k + val / max(val.std(), 1e-6) * 0.8 * k
    b = a.copy()
    b[..., 3] *= np.clip((jos[None] - np.mgrid[0:h, 0:w][0]) / (1.1 * k) + 0.5, 0, 1)
    return b


def pe_pamant(a, umbra_, sol, k, seed):
    """The animal over its shadow, in one picture. (Blades of grass cut out of its lower edge were tried: against the dark
    of the shadow they look like splinters. The people's mats have none either.)"""
    return peste(umbra_, margine_moale(a, sol, k, seed))


def umbra(h, w, bucati):
    """The shadow on the ground: soft ellipses (x, y, half-width, half-height, how dark, softness), as one black picture."""
    s = np.zeros((h, w), np.float32)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    for x, y, a, b, t, moale in bucati:
        d = np.sqrt(((xx - x) / a) ** 2 + ((yy - y) / b) ** 2)
        s = 1 - (1 - s) * (1 - t * (1 - neted(1 - moale, 1 + moale * 0.35, d)))
    lateral = neted(0, 0.075 * w, np.minimum(xx, w - 1 - xx))                   # gone long before the picture's sides
    return np.dstack([np.zeros((h, w, 3), np.float32), s * lateral * np.clip(np.minimum(yy, h - 1 - yy) / 14.0, 0, 1)])


# ---------------------------------------------------------------- the zimbrac on his feet: the author's own drawing, in this light

def lin(c):
    return np.where(c <= 0.04045, c / 12.92, ((np.clip(c, 0, 1) + 0.055) / 1.055) ** 2.4).astype(np.float32)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055).astype(np.float32)


def forma(a, umflat=70.0, relief=0.55):
    """Normals good enough for one low light: the silhouette swollen like a pillow, with the painted muscles on it."""
    m = a[..., 3]
    d = cv2.distanceTransform((m > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    z = np.sqrt(np.clip(1 - (1 - np.minimum(d, umflat) / umflat) ** 2, 0, 1)) * umflat
    l = lumina_(a[..., :3])[..., 0]
    l = gauss(l * m, 7) / np.maximum(gauss(m, 7), 1e-3)
    z = gauss(z, 5) + relief * umflat * l
    gx, gy = cv2.Sobel(z, cv2.CV_32F, 1, 0, ksize=3) / 8, cv2.Sobel(z, cv2.CV_32F, 0, 1, ksize=3) / 8
    n = np.dstack([-gx, -gy, np.ones_like(gx)])
    return n / np.linalg.norm(n, axis=-1, keepdims=True)


def pe_lungime(a, n=24):
    """The mean colour (linear) of an animal along its body, from nose to rump, in n parts; without the blue of its rim."""
    c = lin(a[..., :3])
    m = (a[..., 3] > 0.9) & (c[..., 2] < 0.55 * c[..., 0])
    xs = np.where((a[..., 3] > 0.9).any(0))[0]
    x0, x1 = xs[0], xs[-1]
    r = []
    for i in range(n):
        p, q = int(x0 + (x1 - x0) * i / n), int(x0 + (x1 - x0) * (i + 1) / n) + 1
        r.append(c[:, p:q][m[:, p:q]].mean(0))
    return np.float32(r), x0, x1


def in_picioare(model):
    """„Majestic Reddish-Brown Ox Beast.png”, with the fire at the left and the night behind, in the colours of the lying
    one (model): the drawing itself is not changed, only its light."""
    a = citeste(AUTOR + 'Majestic Reddish-Brown Ox Beast.png')
    h, w = a.shape[:2]
    y = np.mgrid[0:h, 0:w][0]
    a[..., 3] = np.where(y > 1030, np.clip((a[..., 3] - 0.62) / 0.3, 0, 1), a[..., 3])     # (the painted shadow under the hooves)
    n = forma(a)
    foc = np.float32([-0.86, 0.22, 0.46])
    cer = np.float32([0.18, -0.97, 0.10])
    d = np.clip((n * foc).sum(-1), 0, 1)
    c = np.clip((n * cer).sum(-1), 0, 1)
    u = uv(h, w)[0]
    s = 0.20 + 1.05 * (d * (1 - 0.75 * neted(0.10, 0.75, u)))
    rgb = lin(a[..., :3]) * s[..., None]
    b = np.dstack([srgb(rgb), a[..., 3]])
    # the lying one's colours, along the body (the tail, which hangs away from it, like the rump)
    corp = b.copy()
    corp[:, 1150:, 3] = 0
    corp[int(h * 0.64):, :, 3] = 0
    cm, _, _ = pe_lungime(model)
    cb, x0, x1 = pe_lungime(corp)
    k = cm / np.maximum(cb, 1e-4)
    l = (k @ GRI)[:, None]
    k = l * (k / l) ** 0.45                                                    # (its light, and half of its colour: the cream hair stays cream)
    k = gauss(k.reshape(1, -1, 3), 1.6)[0]
    poz = (np.arange(w) - x0) / (x1 - x0) * len(k) - 0.5
    g = np.stack([np.interp(poz, np.arange(len(k)), k[:, i]) for i in range(3)], -1)
    rgb = rgb * g[None].astype(np.float32)
    # the cold rim of the night, along the back
    contur = np.clip(a[..., 3] - gauss(np.roll(np.roll(a[..., 3], 5, 0), -3, 1), 2.0), 0, 1) * a[..., 3]
    rgb += (contur * c * neted(0.12, 0.5, u))[..., None] * np.float32([0.060, 0.092, 0.200])
    v = uv(h, w)[1]
    rgb *= ((1 - 0.45 * neted(0.62, 0.93, v)) * (1 - 0.30 * neted(0.35, 0.90, u)))[..., None]     # the legs and the rump, out of the light
    return np.dstack([srgb(rgb), a[..., 3]])


# ---------------------------------------------------------------- the horse's rope

def curba(puncte, pas):
    """A smooth line through the points (Catmull-Rom), walked in equal steps: points, directions, how far along."""
    p = np.float32([puncte[0], *puncte, puncte[-1]])
    r = []
    for i in range(1, len(p) - 2):
        t = np.linspace(0, 1, 60, endpoint=False)[:, None]
        a, b, c, d = p[i - 1], p[i], p[i + 1], p[i + 2]
        r.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    r = np.concatenate(r + [p[-2:-1]])
    s = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(r, axis=0).T))])
    q = np.arange(0, s[-1], pas)
    x, y = np.interp(q, s, r[:, 0]), np.interp(q, s, r[:, 1])
    dx, dy = np.gradient(gauss(x.astype(np.float32).reshape(1, -1), 2)[0]), np.gradient(gauss(y.astype(np.float32).reshape(1, -1), 2)[0])
    n = np.maximum(np.hypot(dx, dy), 1e-6)
    return x, y, dx / n, dy / n, q


def funie(cadru, fire, k=3, lat=3.0, fin=4):
    """A twisted hemp rope, in a small picture of its own (cadru: left, top, width, height on the 1920 screen; k: its pixels
    to one of the screen). fire: each piece as (points, how lit it is at its beginning, at its end)."""
    x0, y0, w, h = cadru
    s = k * fin
    o = np.zeros((int(h * s), int(w * s), 4), np.float32)
    for puncte, l0, l1 in fire:
        x, y, dx, dy, q = curba([((a - x0) * s, (b - y0) * s) for a, b in puncte], 0.5)
        m = int(np.ceil(lat * s / 2 / 0.5))
        for i in range(-m, m + 1):
            v = i / m
            px, py = np.round(x - dy * v * lat * s / 2).astype(int), np.round(y + dx * v * lat * s / 2).astype(int)
            bun = (px >= 0) & (py >= 0) & (px < o.shape[1]) & (py < o.shape[0])
            fir = 0.5 + 0.5 * np.cos(2 * np.pi * (q / (2.3 * s) + 0.42 * v))        # the two strands, twisted
            rot = np.sqrt(max(0.0, 1 - v * v))                                      # round, lit from above
            sus = 0.5 - 0.5 * (dx * v)                                              # (v < 0: the upper side of a rope that runs to the right)
            l = np.interp(q, [0, q[-1]], [l0, l1]) * (0.30 + 0.70 * rot) * (0.52 + 0.62 * fir ** 0.8) * (0.72 + 0.56 * sus)
            o[py[bun], px[bun], :3] = np.clip(l[bun, None] * np.float32([1.0, 0.76, 0.52]), 0, 1)
            o[py[bun], px[bun], 3] = 1
    p = cv2.resize(np.dstack([o[..., :3] * o[..., 3:], o[..., 3]]), (int(w * k), int(h * k)), interpolation=cv2.INTER_AREA)
    return desfacut(p)


# on the 1920 screen: two turns round the tree and the knot, behind the horse; from the knot the rope hangs slack, before
# him, to the ring of his halter
CADRU_FUNIE = {'padure': (322, 232, 136, 148), 'camp': (226, 250, 84, 116)}
COPAC = {
    'padure': [([(389, 251), (396, 253.5), (412, 255.5), (430, 254), (446, 249), (451, 246)], 0.23, 0.46),
               ([(389, 247), (398, 249), (413, 250.5), (431, 249), (446, 244.5), (451, 242)], 0.24, 0.50)],
    'camp': [([(226, 303), (240, 303.5), (252, 301), (259, 297)], 0.24, 0.38),
             ([(226, 298.5), (240, 299), (251, 296.5), (257.5, 293)], 0.24, 0.40)],
}
NOD = {'padure': (395, 250.5), 'camp': (252.5, 299)}
AGATAT = {
    'padure_treaz': [(395, 250), (392, 262), (385, 284), (373, 299), (358, 303), (346, 296), (339, 282), (336.8, 265)],
    'padure_doarme': [(395, 250), (391, 274), (381, 318), (366, 356), (350, 373), (337, 367), (331.5, 352), (330.3, 335)],
    'camp_treaz': [(252.5, 299), (257, 306), (267, 309), (279, 303), (290, 290), (296, 276), (297.4, 263)],
    'camp_doarme': [(252.5, 299), (255, 316), (262, 340), (272, 356), (283, 357), (289.5, 346), (291.2, 331)],
}


def funii(f):
    """f: the drawings cut out, for the shape of the horse that hides the turns behind him."""
    r = {}
    for n, p in AGATAT.items():
        teren, stare = n.split('_')
        x, y = NOD[teren]
        cadru, k = CADRU_FUNIE[teren], 3
        spate = COPAC[teren] + [([(x - 3.4, y - 3.2), (x - 0.5, y - 4.0), (x + 2.6, y - 1.0), (x + 1.8, y + 3.2), (x - 1.6, y + 3.6)], 0.33, 0.33)]
        s = funie(cadru, spate, k)
        # the horse's shape on the rope's small picture
        cx, sol, lat = LOC[teren]['cal']
        q = lat / CADRU_CAL[2]
        m = np.float32([[q * k, 0, (cx - lat / 2 - cadru[0]) * k], [0, q * k, (sol - SOL_CAL * q - cadru[1]) * k]])
        cal = cv2.warpAffine(f['zabava_' + stare][..., 3], m, (s.shape[1], s.shape[0]), flags=cv2.INTER_AREA)
        s[..., 3] *= 1 - np.clip(cal * 1.05, 0, 1)
        r['funie_' + n] = peste(s, funie(cadru, [(p, 0.31, 0.44)], k))
    return r


# ---------------------------------------------------------------- the animals

# the rain sheet was painted over the dry one: where each frame was laid on it (left, top, width), and how far the painted
# one came out from there (pixels of the frame, measured with „masoara”)
PLOAIE = {'damb_treaz': (20, 20, 1230, -1.0, 3.0), 'damb_doarme': (20, 600, 1230, 0.0, 0.5),
          'damb_in_picioare': (60, 1165, 1060, -1.0, 3.0), 'saua': (1290, 1560, 700, 0.0, 4.0)}
CUTII = {'damb_treaz': (0, 0, 1260, 620), 'damb_doarme': (0, 640, 1260, 1175), 'damb_in_picioare': (0, 1185, 1180, 2048), 'saua': (1260, 1500, 2048, 2000)}
CADRE = {'damb_treaz': CADRU_DAMB, 'damb_doarme': CADRU_DAMB, 'damb_in_picioare': CADRU_PICIOARE, 'saua': CADRU_SA}


def din_ploaie(p, nume):
    x, y, lat, dx, dy = PLOAIE[nume]
    w, h = CADRE[nume][2:]
    k = w / lat
    s = singur(p, CUTII[nume])
    m = np.float32([[k, 0, k * (0.5 - x) - 0.5 - dx], [0, k, k * (0.5 - y) - 0.5 - dy]])
    return desfacut(cv2.warpAffine(inmultit(s), m, (w, h), flags=cv2.INTER_CUBIC))


def foi():
    d, z = citeste(ANIMALE + '/generate/damb_foaie_gpt_1.png'), citeste(ANIMALE + '/generate/zabava_foaie_gpt_1.png')
    p = citeste(ANIMALE + '/generate/damb_ploaie_foaie_gpt_1.png')
    r = {
        'damb_treaz': in_cadru(singur(d, (0, 0, 2048, 792)), 0, 0, CADRU_DAMB),
        'damb_doarme': in_cadru(singur(d, (0, 792, 2048, 1440)), 5, 647, CADRU_DAMB),
        'saua': in_cadru(singur(d, (0, 1440, 2048, 2048)), 0, 0, CADRU_SA),
        'zabava_treaz': in_cadru(singur(z, (0, 0, 1024, 1000)), 0, 0, CADRU_CAL),
        'zabava_doarme': in_cadru(singur(z, (1024, 0, 2048, 1000)), 1008, 0, CADRU_CAL),
        'zabava_treaz_ploaie': in_cadru(singur(z, (0, 1000, 1024, 2048)), 2, 1024, CADRU_CAL),
        'zabava_doarme_ploaie': in_cadru(singur(z, (1024, 1000, 2048, 2048)), 1010, 1024, CADRU_CAL),
    }
    r.update({n + '_ploaie': din_ploaie(p, n) for n in PLOAIE})
    return r


def umbra_damb(h, w):
    k = 4.0
    return umbra(h, w, [
        (930, SOL_DAMB - 6, 840, 15 * k * 0.55, 0.80, 0.55),       # where he touches the ground
        (1010, SOL_DAMB + 6, 900, 13 * k, 0.55, 0.9),
        (1500, SOL_DAMB + 2, 330, 12 * k, 0.45, 0.9),              # away from the fire
    ])


def umbra_picioare(h, w):
    p = [(260, 1076, 95, 17, 0.75, 0.6), (476, 1102, 98, 18, 0.80, 0.6), (806, 1066, 92, 17, 0.75, 0.6), (1066, 1092, 92, 18, 0.80, 0.6)]
    return umbra(h, w, p + [(700, 1088, 640, 44, 0.45, 0.9), (900, 1092, 470, 40, 0.30, 0.9)])


def umbra_cal(h, w, copite):
    p = [(x - 3, SOL_CAL - 2, 9 + 1.12 * a, 10, 0.86, 0.55) for x, a in copite]      # under each hoof
    p += [(420, SOL_CAL + 2, 440, 26, 0.42, 0.9), (300, SOL_CAL + 3, 300, 24, 0.30, 0.9)]
    return umbra(h, w, p)


def umbra_sa(h, w):
    return umbra(h, w, [(590, SOL_SA - 4, 560, 26, 0.80, 0.55), (640, SOL_SA + 6, 580, 36, 0.5, 0.9)])


# where each hoof touches the ground, in the horse's frame: its middle and half its width (asleep, the first stands on its tip)
COPITE = {'treaz': ((139, 36), (294, 38), (573, 38), (654, 37)), 'doarme': ((220, 13), (318, 36), (563, 37), (656, 36))}


def imagini():
    """Every picture of the camp's animals, in its frame, not yet made smaller."""
    import suvita                                                    # (it uses this file too)
    f, r = foi(), {}
    f['damb_in_picioare'] = in_cadru(in_picioare(loc_damb(f['damb_treaz'], SOL_DAMB)), 0, 0, CADRU_PICIOARE)
    x0, y0 = CADRU_PICIOARE[:2]
    x, y, x1, y1, gros = suvita.LOCURI['fara_sa']
    locuri = dict(suvita.LOCURI, in_picioare=(x - x0, y - y0, x1 - x0, y1 - y0, gros))
    for s in ('treaz', 'doarme', 'in_picioare'):
        for p in ('', '_ploaie'):
            a = f['damb_' + s + p]
            h, w = a.shape[:2]
            if s == 'in_picioare':
                a = loc_picioare_ploaie(a) if p else a
                r['damb_' + s + p] = pe_pamant(a, umbra_picioare(h, w), SOL_PICIOARE, 3.7, 7)
            else:
                a = loc_damb(a, SOL_DAMB, bool(p))
                r['damb_' + s + p] = pe_pamant(a, umbra_damb(h, w), SOL_DAMB, 4.0, 11)
            l = suvita.strat((h, w), locuri[s], ca=a, lat=0.74 if p else 1.0, par=a)
            l[..., 3] *= np.clip(a[..., 3] * 1.2, 0, 1)               # (never off him)
            if p:
                l[..., :3] = satura(l[..., :3], 0.86) * 0.86
            r['suvita_' + s + p] = l
    for p in ('', '_ploaie'):
        a = loc_sa(f['saua' + p], SOL_SA, bool(p))
        r['saua' + p] = pe_pamant(a, umbra_sa(*a.shape[:2]), SOL_SA, 6.3, 5)
        for s in ('treaz', 'doarme'):
            a = loc_cal(f['zabava_' + s + p], SOL_CAL, bool(p))
            r['zabava_' + s + p] = pe_pamant(a, umbra_cal(*a.shape[:2], COPITE[s]), SOL_CAL, 2.8, 23)
    r.update(funii(f))
    return r


LATIME = {'damb_in_picioare': 864, 'suvita_in_picioare': 864, 'damb': 1024, 'suvita': 1024, 'saua': 400, 'zabava': 704}   # in the game


# where each stands on the 1920x1080 picture: the middle of its frame, the row of the ground under it, the frame's width.
# Asleep, Dâmb lies further to the right than awake, and a little further back: only there is his whole face seen, beside
# Elian's pillow (and his hood, in the rain) and over the blade of Roderick on watch („fete” measures it). He goes there in
# the dark of the passage and comes back in the mist of the dawn.
LOC = {
    'padure': {'treaz': (1660, 480, 456), 'doarme': (1690, 472, 456), 'in_picioare': (1646, 480, 382), 'saua': (1728, 511, 187), 'cal': (205, 476, 356)},
    'camp': {'treaz': (1622, 488, 456), 'doarme': (1662, 480, 456), 'in_picioare': (1608, 488, 382), 'saua': (1690, 519, 187), 'cal': (168, 470, 350)},
}
# how much of the fire reaches each one (1 = as much as the people round it)
LA_FOC = {'damb': 0.88, 'suvita': 0.88, 'saua': 0.70, 'zabava': 0.68, 'funie': 0.80}
CAP = """# Dâmb și Zăbavă la tabăra de noapte: unde stă fiecare desen și când se vede. Scris de
# Surse/Tabara/animale/unelte/animale_tabara.py: nu se schimbă de mână. Se desenează în ordinea de aici, toate sub oameni.
#
# <locul>|<desenul>|<mijlocul>|<rândul de jos>|<lățimea>|<al cui>|<starea>|<vremea>|<la foc>|<semnul>
# - locul: padure sau camp; mijlocul, rândul de jos al imaginii și lățimea ei, în pixelii fundalului de 1920x1080;
# - al cui: damb (cu semnul zimbrac) sau cal (cu semnul cal); starea: treaz, doarme, picioare, sau * = mereu;
# - vremea: uscat, ploaie sau * = oricând; la foc: câtă lumină îi vine de la foc, cât arde (1 = cât oamenilor de lângă el);
# - semnul: doar cu semnul acela al poveștii (gol = fără nicio condiție).
"""


def randuri(dim):
    """The rows of the table. dim: each picture's width and height in the game."""
    r = []

    def rand(teren, nume, x, sol, lat, cadru, sol_cadru, al, stare, vreme, semn=''):
        k = lat / cadru[2]
        r.append(f"{teren}|{nume}|{x}|{sol + (cadru[3] - sol_cadru) * k:.1f}|{lat}|{al}|{stare}|{vreme}|{LA_FOC[nume.split('_')[0]]}|{semn}")
    for teren, loc in LOC.items():
        for s, stare in (('treaz', 'treaz'), ('doarme', 'doarme'), ('in_picioare', 'picioare')):
            c, sol = (CADRU_PICIOARE, SOL_PICIOARE) if s == 'in_picioare' else (CADRU_DAMB, SOL_DAMB)
            for p, vreme in (('', 'uscat'), ('_ploaie', 'ploaie')):
                for n, semn in (('damb_', ''), ('suvita_', 'suvita_lasata')):
                    rand(teren, n + s + p, *loc[s], c, sol, 'damb', stare, vreme, semn)
        for p, vreme in (('', 'uscat'), ('_ploaie', 'ploaie')):
            rand(teren, 'saua' + p, *loc['saua'], CADRU_SA, SOL_SA, 'damb', '*', vreme)
        for s in ('treaz', 'doarme'):
            for p, vreme in (('', 'uscat'), ('_ploaie', 'ploaie')):
                rand(teren, 'zabava_' + s + p, *loc['cal'], CADRU_CAL, SOL_CAL, 'cal', s, vreme)
        x0, y0, w, h = CADRU_FUNIE[teren]
        for s in ('treaz', 'doarme'):
            r.append(f"{teren}|funie_{teren}_{s}|{x0 + w / 2:g}|{y0 + h}|{w}|cal|{s}|*|{LA_FOC['funie']}|")
    return r


def pentru_joc(folder):
    dim = {}
    for n, a in imagini().items():
        a = a if n.startswith('funie') else mic(a, next(v for k, v in LATIME.items() if n.startswith(k)))
        dim[n] = a.shape[1], a.shape[0]
        scrie(a, f'{folder}/{n}.png')
    with open(os.path.dirname(folder) + '/animale.txt', 'w', encoding='utf-8', newline='\n') as g:
        g.write(CAP + '\n'.join(randuri(dim)) + '\n')
    print(len(dim), 'imagini si tabelul in', folder)


def masoara():
    """How far the wet ones stand from the dry ones, in pixels of the frame."""
    f = foi()
    f['damb_in_picioare'] = in_cadru(in_picioare(loc_damb(f['damb_treaz'], SOL_DAMB)), 0, 0, CADRU_PICIOARE)

    def gri(a):
        l = lumina_(a[..., :3])[..., 0] * a[..., 3]
        return l - gauss(l, 12)
    for n in PLOAIE:
        a, b = gri(f[n]), gri(f[n + '_ploaie'])
        h, w = a.shape
        r = []
        for i in range(5):
            for j in range(2, 5):
                x0, y0, s = int(w * (0.08 + 0.16 * i)), int(h * (0.10 + 0.17 * j)), 150
                t = a[y0:y0 + s, x0:x0 + s]
                if t.shape != (s, s) or t.std() < 0.012 or x0 < 30 or y0 < 30 or x0 + s + 30 > w or y0 + s + 30 > h:
                    continue
                q = cv2.matchTemplate(b[y0 - 30:y0 + s + 30, x0 - 30:x0 + s + 30], t, cv2.TM_CCOEFF_NORMED)
                _, m, _, p = cv2.minMaxLoc(q)
                if m > 0.35:
                    r.append((p[0] - 30, p[1] - 30, round(m, 2)))
        print(n, 'median', np.median([[x, y] for x, y, _ in r], 0) if r else None, r)


# the face in each picture (left, top, right, bottom, in shares of it)
FETE = {'damb_treaz': (0.05, 0.12, 0.31, 0.62), 'damb_doarme': (0, 0.52, 0.215, 0.965), 'damb_in_picioare': (0.02, 0.03, 0.33, 0.42),
        'zabava_treaz': (0.76, 0.03, 0.99, 0.38), 'zabava_doarme': (0.72, 0.14, 0.99, 0.62)}


def fete(folder):
    """How much of each animal's face the people cover, sitting or asleep, dry or in the rain. folder: the pictures made by
    „joc”, with the table beside it; the people's pictures and places are the game's own (sector.txt)."""
    k = 2

    def pus(cale, x, jos, w, h=None):
        """A picture's alpha where the game lays it (k pixels to one of the screen, from 60 to the left of it), and its height."""
        im = Image.open(cale).convert('RGBA').getchannel('A')
        h = h or w * im.height / im.width
        o = Image.new('L', (2040 * k, 760 * k))
        o.paste(im.resize((round(w * k), round(h * k)), Image.BOX), (round((x - w / 2 + 60) * k), round((jos - h) * k)))
        return np.asarray(o) / 255, h
    camp = [r.strip().split('=', 1)[1].split('|') for r in open(RAD + '/Surse/Sector7/sector.txt', encoding='utf-8') if r.startswith('sector_tabara_')]
    poze = {r[0]: r[3] for r in camp if len(r) == 4 and r[3]}                  # (without Kaia: her older pictures lie far from both)
    oameni = [(r[0], r[1], *map(float, r[2:])) for r in camp if len(r) == 5 and r[1] in poze]
    for r in open(os.path.dirname(folder) + '/animale.txt', encoding='utf-8'):
        r = r.strip().split('|')
        cutie = FETE.get(r[1].replace('_ploaie', '')) if len(r) == 10 else None
        if cutie is None:
            continue
        x, jos, w = map(float, r[2:5])
        a, h = pus(f'{folder}/{r[1]}.png', x, jos, w)
        x0, y0, x1, y1 = [int(v * k) for v in (x - w / 2 + 60 + cutie[0] * w, jos - h + cutie[1] * h, x - w / 2 + 60 + cutie[2] * w, jos - h + cutie[3] * h)]
        fata = a[y0:y1, x0:x1] > 0.97
        q = []
        for teren, om, ox, oy, ow in oameni:
            for stare in ('sta', 'doarme'):
                if teren == r[0]:                                              # (laid as LaFoc does: 2:1, the mat a little above its bottom)
                    o = pus(f"{RAD}/{poze[om]}_{stare}{'_ploaie' if r[7] == 'ploaie' else ''}.png", ox, oy + ow * 13 / 1774, ow, ow / 2)[0]
                    q.append((100 * (fata & (o[y0:y1, x0:x1] > 0.3)).sum() / fata.sum(), f'{om} ({stare})'))
        print(f'{r[0]:7s}{r[1]:26s}', '; '.join(f'{n} {c:.1f}%' for c, n in q if c > 0.05) or 'toata fata se vede')


if __name__ == '__main__':
    a = sys.argv[1:]
    if a[:1] == ['imagini']:
        for n, x in imagini().items():
            scrie(x, f"{ANIMALE}/{'zabava' if n.startswith(('zabava', 'funie')) else 'damb'}/{n}.png")
    elif a[:1] == ['masoara']:
        masoara()
    elif a[:1] == ['joc']:
        pentru_joc(a[1].rstrip('/'))
    elif a[:1] == ['fete']:
        fete(a[1].rstrip('/'))
    else:
        print(open(__file__, encoding='utf-8').read().split('import os')[0])
