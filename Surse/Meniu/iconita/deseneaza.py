"""The game's icon: four ideas for the author, each at every size Unity asks for, and the sheet that shows them.

    python Surse/Meniu/iconita/deseneaza.py            all four and the sheet (under a minute)
    python Surse/Meniu/iconita/deseneaza.py B D        only these ideas, then the sheet
    python Surse/Meniu/iconita/deseneaza.py foaia      only the sheet

Reads:  generate/A.png ... D.png (the paintings, 2048 x 2048 on white; how they were asked for: generate/cereri.txt),
        Act 1's icon (only read), the walking drawings of Vale, Elian, Finn and Bram, Cinzel from the project.
Writes: A_1024.png ... D_1024.png, marimi/<letter>_<size>.png (512, 256, 128, 64, 48, 32, 16), idei.jpg.
        (The Windows program also holds 24, 96 and 192: the build makes them from the 32, the 128 and the 256.)

From 1024 to 48 pixels an icon is its painting made smaller, a little lighter and sharper as it shrinks. From 32 down it is
drawn again on the pixels' own grid: the painted field stays, but the dragon is fuller, the blade is two whole pixels, the
ring is one clean line of gold.
Everything is measured in the frame of the paintings (2048 x 2048); all four have the ring in the same place there.
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/') + '/'
PROIECT = os.path.abspath(AICI + '../../..').replace('\\', '/') + '/'
ACT1 = 'C:/Users/axise/Desktop/Fangs&Honor Visual Novel/ui_icon_joc.png'          # the author's own; only read
if not os.path.exists(ACT1):
    ACT1 = PROIECT + 'Surse/Revizie25dec/meniu/icon_meniul_principal.png'
CINZEL = PROIECT + 'Assets/Resources/Fonturi/CinzelBold.ttf'

N = 2048
DX, DY = 1004.3, 1036.8                         # the middle of the seal's disc in the paintings (its radius: 872)
CAMP = 760.0                                    # the radius of the field inside the gold ring
X0, Y0, LAT = 75, 94, 1860                      # the square of the paintings that becomes the icon
MARIMI = (512, 256, 128, 64, 48, 32, 16)
GRI = np.array([.30, .59, .11], np.float32)
yy, xx = np.mgrid[0:N, 0:N].astype(np.float32)


# ---------------------------------------------------------------- the painter's tools

def citeste(cale):
    return np.array(Image.open(cale).convert('RGB')).astype(np.float32)


def elipsa(r):
    return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))


def peste(jos, sus, alfa):
    a = np.clip(alfa, 0, 1)[..., None]
    return jos * (1 - a) + sus * a


def disc(cx, cy, r, moale=1.0):
    return np.clip((r - np.hypot(xx - cx, yy - cy)) / moale + 0.5, 0, 1)


def poligon(puncte, moale=0.0):
    m = np.zeros((N, N), np.uint8)
    cv2.fillPoly(m, [np.int32(puncte)], 255)
    m = m.astype(np.float32) / 255
    return cv2.GaussianBlur(m, (0, 0), moale) if moale else m


def zgomot(h, w, scari, samanta):
    """The unevenness of a brush: several sizes of soft noise, together of strength 1."""
    r = np.random.default_rng(samanta)
    s = np.zeros((h, w), np.float32)
    for marime, tarie in scari:
        g = r.normal(size=(max(2, int(h / marime) + 2), max(2, int(w / marime) + 2))).astype(np.float32)
        s += tarie * cv2.resize(g, (w, h), interpolation=cv2.INTER_CUBIC)
    return s / np.sqrt(sum(t * t for _, t in scari))


def decupeaza(a):
    """A painting cut out of its white ground: (colour, alpha), the edge's colour taken from inside, so no white halo."""
    dinfund = 255 - a.min(2)
    m = (dinfund > 26).astype(np.uint8)
    cv2.floodFill(m, np.zeros((N + 2, N + 2), np.uint8), (0, 0), 2)
    _, et, st, _ = cv2.connectedComponentsWithStats((m != 2).astype(np.uint8))
    corp = (et == 1 + np.argmax(st[1:, 4])).astype(np.uint8)
    miez = cv2.distanceTransform(corp, cv2.DIST_L2, 5) >= 3
    fata = din_aproape(a, miez)
    alfa = np.clip(((255 - a) * (255 - fata)).sum(2) / (((255 - fata) ** 2).sum(2) + 1e-3), 0, 1)
    alfa = np.where(miez, 1, np.where(cv2.dilate(corp, np.ones((5, 5), np.uint8)) > 0, alfa, 0))
    alfa[alfa < 0.03] = 0
    return np.where(miez[..., None], a, fata), alfa.astype(np.float32)


def din_aproape(a, unde):
    """Every pixel outside `unde` takes the colour of the nearest one inside."""
    _, et = cv2.distanceTransformWithLabels((~unde).astype(np.uint8), cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
    ys, xs = np.where(unde)
    idx = np.zeros(et.max() + 1, np.int64)
    idx[et[unde]] = np.arange(len(ys))
    return a[ys[idx[et]], xs[idx[et]]]


def pana_la_inel():
    """How far inside the gold ring each pixel is. The ring is painted by hand, 751 to 803 from the centre: it is looked for
    on A, where the field is blue all round, and a soft curve goes over what the hilt and the boss hide."""
    a = cv2.GaussianBlur(citeste(AICI + 'generate/A.png'), (0, 0), 1)
    unghi, raza = [], []
    for t in np.deg2rad(np.arange(0, 360, 0.5)):
        r = np.arange(745, 812)
        p = cv2.remap(a, (DX + r * np.cos(t)).astype(np.float32)[None], (DY + r * np.sin(t)).astype(np.float32)[None], cv2.INTER_LINEAR)[0]
        aur = (p[:, 0] - p[:, 2] > 62) & (p[:, 0] > 120)
        k = [i for i in range(len(r) - 4) if aur[i:i + 4].all()]
        if k and k[0]:
            unghi.append(t)
            raza.append(r[k[0]])
    unghi, raza = np.array(unghi), np.array(raza, float)
    baza = lambda t: np.stack([np.ones_like(t)] + [f(n * t) for n in range(1, 6) for f in (np.cos, np.sin)], -1)
    bun = np.ones(len(raza), bool)
    for _ in range(4):
        c = np.linalg.lstsq(baza(unghi[bun]), raza[bun], rcond=None)[0]
        bun = np.abs(baza(unghi) @ c - raza) < 6
    t = np.arctan2(yy - DY, xx - DX)
    return (baza(t.astype(np.float64)) @ c).astype(np.float32) - np.hypot(xx - DX, yy - DY)


def umbra_inelului(rgb, tarie, latime, deasupra=None):
    """The shadow the ring throws on the field, as on Act 1's seal; not on what lies over the ring."""
    d = pana_la_inel()
    t = np.clip(1 - (d - 2) / latime, 0, 1) ** 2 * np.clip(d + 1, 0, 1)
    return rgb * (1 - tarie * t * (1 if deasupra is None else 1 - deasupra))[..., None]


# ---------------------------------------------------------------- A: Act 1's seal, with a boss that says II

def litere(text, cx, cy, inaltime, spatiu=0, k=4):
    """Letters in Cinzel, gold cut in facets like the diamond of the pommel: colour, letter, dark outline, catch of light."""
    lat = int(inaltime * 3.2)
    c = lat * k
    f = ImageFont.truetype(CINZEL, 1000)
    b = f.getbbox('I')
    f = ImageFont.truetype(CINZEL, int(1000 * inaltime * k / (b[3] - b[1])))
    im = Image.new('L', (c, c), 0)
    d = ImageDraw.Draw(im)
    latimi = [f.getlength(x) + spatiu * k for x in text]
    x, b = c / 2 - (sum(latimi) - spatiu * k) / 2, f.getbbox('I')
    for litera, l in zip(text, latimi):
        d.text((x, c / 2 - (b[1] + b[3]) / 2), litera, font=f, fill=255)
        x += l
    m = cv2.GaussianBlur(np.array(im).astype(np.float32) / 255, (0, 0), 1.1 * k)
    m = np.clip((m - 0.27) / 0.16, 0, 1)                                    # a little weight: hairline serifs vanish when small
    adanc = cv2.distanceTransform((m > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    neted = cv2.GaussianBlur(adanc, (0, 0), 0.7 * k)
    gx, gy = cv2.Sobel(neted, cv2.CV_32F, 1, 0, ksize=5), cv2.Sobel(neted, cv2.CV_32F, 0, 1, ksize=5)
    g = np.hypot(gx, gy) + 1e-6
    lumina = (gx / g * 0.80 + gy / g * 0.60) * np.clip(g / np.percentile(g[m > 0.5], 60), 0, 1)       # lit from the upper left
    creasta = np.clip((adanc - 0.72 * adanc.max()) / (0.2 * adanc.max()), 0, 1)
    z = zgomot(c, c, ((40 * k, 1), (12 * k, .7), (3 * k, .45)), 3)
    t = np.clip(0.47 + 0.36 * lumina + 0.05 * z, 0, 1)
    aur = np.array([(96, 52, 6), (158, 92, 14), (208, 138, 36), (238, 182, 74), (255, 226, 140)], np.float32)   # the diamond's
    rgb = np.dstack([np.interp(t, (0, .22, .5, .75, 1), aur[:, i]) for i in range(3)]).astype(np.float32)
    rgb = peste(rgb, np.array([255, 232, 160], np.float32), creasta * 0.55 * np.clip(0.75 + 0.35 * z, 0, 1))
    rgb *= np.linspace(1.08, 0.90, c)[:, None, None].astype(np.float32)

    def margine(masca, latime):
        d_ = cv2.distanceTransform((masca < 0.5).astype(np.uint8), cv2.DIST_L2, 5)
        return np.clip(cv2.GaussianBlur((d_ < latime * k).astype(np.float32), (0, 0), 0.55 * k), 0, 1)

    contur = margine(m, 3.2)
    prins = np.clip(margine(contur, 1.6) - contur, 0, 1)

    def jos(q):
        return cv2.resize(q.astype(np.float32), (lat, lat), interpolation=cv2.INTER_AREA)

    m_ = jos(m)
    straturi = [jos(rgb * m[..., None]) / np.maximum(m_, 1e-3)[..., None], m_, jos(contur), jos(prins)]
    x0, y0 = int(round(cx - lat / 2)), int(round(cy - lat / 2))
    iesire = []
    for s in straturi:
        t = np.zeros((N, N) + s.shape[2:], np.float32)
        t[max(0, y0):min(N, y0 + lat), max(0, x0):min(N, x0 + lat)] = s[max(0, -y0):min(lat, N - y0), max(0, -x0):min(lat, N - x0)]
        iesire.append(t)
    return iesire


SCUT = (1016.8, 1802.8, 196.1)                  # the boss in the painting: centre, radius
SCUT_MIC = {64: (1.38, 1950, 1.28), 48: (1.55, 1950, 1.30)}       # how much larger, its lowest point, the letters


def idee_A(scara=1.15, jos=1950, inaltime=1.22):
    a, al = decupeaza(citeste(AICI + 'generate/A.png'))
    d, dal = decupeaza(citeste(AICI + 'generate/D.png'))                    # D's rim has nothing on it
    bx, by, br = SCUT
    r = np.hypot(xx - DX, yy - DY)
    # the bare rim where the old boss was
    rgb = peste(a, d, disc(bx, by, br + 70, 30) * np.clip((r - 752) / 8, 0, 1))
    alfa = np.where(yy > 1500, dal, al)
    # the boss again, larger and higher, so that the seal keeps its size in the icon
    r2, cx = br * scara, bx
    cy = jos - r2
    b = cv2.warpAffine(citeste(AICI + 'generate/A.png'), np.float32([[scara, 0, cx - bx * scara], [0, scara, cy - by * scara]]), (N, N),
                       flags=cv2.INTER_LANCZOS4, borderMode=cv2.BORDER_REPLICATE).clip(0, 255)
    rb = np.hypot(xx - cx, yy - cy) / scara
    # its face hammered like the pommel's, not turned on a lathe
    fata = peste(b, cv2.GaussianBlur(b, (0, 0), 7 * scara), np.clip((141 - rb) / 8, 0, 1))
    m, fin = zgomot(N, N, ((95, 1), (38, .8), (15, .55), (5, .35)), 11), zgomot(N, N, ((2.2, 1),), 12)
    fata = fata * (1 + 0.115 * m + 0.03 * fin)[..., None] + np.dstack([m * 2.2, m * 0.6, -m * 1.2])
    b = peste(b, fata, np.clip((147 - rb) / 3, 0, 1) * 0.92)
    rgb = rgb * (1 - 0.62 * cv2.GaussianBlur(disc(cx + 7, cy + 13, r2 + 2), (0, 0), 15) * alfa)[..., None]
    pe = disc(cx, cy, r2 - 0.6, 1.4)
    rgb, alfa = peste(rgb, b, pe), np.maximum(alfa, pe)
    l, lm, contur, prins = litere('II', cx, cy + 1, 147 * scara * inaltime, spatiu=-4)
    rgb = rgb * (1 - 0.45 * cv2.GaussianBlur(np.roll(contur, (6, 4), (0, 1)), (0, 0), 6) * pe)[..., None]
    rgb = rgb + np.array([120, 112, 108], np.float32) * (0.55 * prins * pe * np.clip(((xx - cx) + (yy - cy)) / 220 + 0.35, 0, 1))[..., None]
    return peste(peste(rgb, np.array([14, 9, 6], np.float32), contur * 0.96), l, lm), alfa


# ---------------------------------------------------------------- B: the same seal, in the evening

def idee_B():
    """The painting itself, with a little more light along the horizon, so that the black dragon stands out when small."""
    rgb, alfa = decupeaza(citeste(AICI + 'generate/B.png'))
    cer = np.clip((rgb @ GRI - 92) / 50, 0, 1) * np.clip((rgb[..., 0] - rgb[..., 2] - 5) / 40, 0, 1) * (np.hypot(xx - DX, yy - DY) < 748)      # the lit sky only
    aur = np.clip((rgb[..., 0] - rgb[..., 2] - 95) / 30, 0, 1)                                                                                 # not the dragon's gold
    k = 0.24 * np.exp(-((yy - 1190) / 120) ** 2) * cv2.GaussianBlur((cer * (1 - aur)).astype(np.float32), (0, 0), 2)
    rgb = rgb + (np.array([255, 214, 150], np.float32) - rgb) * k[..., None]
    return umbra_inelului(rgb, 0.45, 130, cv2.dilate(sabia(), np.ones((5, 5), np.uint8))), alfa


# ---------------------------------------------------------------- C: the open eye, the sword where its pupil is

IRIS = ([(957, 792), (860, 806), (780, 836), (700, 876), (630, 926), (575, 986), (545, 1046), (538, 1100), (558, 1152), (600, 1203),
         (660, 1252), (730, 1292), (810, 1324), (890, 1344), (957, 1356)],
        [(1078, 784), (1160, 790), (1240, 810), (1320, 845), (1390, 886), (1450, 938), (1487, 990), (1494, 1040), (1472, 1102), (1430, 1164),
         (1370, 1224), (1300, 1274), (1220, 1314), (1150, 1340), (1078, 1354)])
COLTURI = ([(382, 1146), (430, 1098), (480, 1056), (520, 1018), (538, 1030), (530, 1080), (540, 1140), (575, 1198), (600, 1220), (540, 1192),
            (470, 1170), (410, 1164)],
           [(1488, 962), (1540, 992), (1556, 1006), (1532, 1072), (1488, 1132), (1450, 1170), (1478, 1100), (1498, 1040)])


def idee_C():
    """The iris from orange to the gold of Act 1's eye and ring (nothing here may look like fire), its veins calmer."""
    a, alfa = decupeaza(citeste(AICI + 'generate/C.png'))
    d = np.abs(xx - 1017.5)
    ir = np.clip(sum(poligon(p, 5) for p in IRIS), 0, 1) * (1 - np.clip((61 - d) / 3, 0, 1))
    h = cv2.cvtColor(((a * 0.70 + cv2.GaussianBlur(a, (0, 0), 4) * 0.30) / 255).astype(np.float32), cv2.COLOR_RGB2HSV)
    hue, sat, val = h[..., 0], h[..., 1], h[..., 2]
    sclipire = np.clip((0.45 - sat) / 0.2, 0, 1)                            # the white glint stays white
    lumina = np.exp(-((d - 80) / 190) ** 2) * np.exp(-((yy - 1085) / 300) ** 2)
    nou = np.dstack([hue + (1.2 + 5.0 * val ** 1.5) * (1 - sclipire), sat * (0.95 - 0.12 * np.clip(val - 0.7, 0, 1)),
                     np.clip(val ** 0.93 * (0.98 + 0.24 * lumina), 0, 1)])
    rgb = peste(a, cv2.cvtColor(nou.astype(np.float32), cv2.COLOR_HSV2RGB) * 255, ir)
    g = rgb @ GRI                                                           # the corners of the eye dark, not flesh
    return peste(rgb, np.dstack([g * 0.50 + 3, g * 0.44 + 2, g * 0.42 + 3]), np.clip(sum(poligon(p, 4) for p in COLTURI), 0, 1) * 0.93), alfa


# ---------------------------------------------------------------- D: the four on the hill, under the dragon's arch

def coama(rgb):
    """The line of the hill, from the painting: for each column the last bright pixel of the sky."""
    g = cv2.GaussianBlur(rgb @ GRI, (0, 0), 2.5)
    xs, ys = [], []
    for x in range(690, 1690, 2):
        k = np.where(g[1200:1440, x] > 88)[0]
        if len(k):
            xs.append(x)
            ys.append(1200 + k.max())
    return np.poly1d(np.polyfit(xs, ys, 7))


def sabia():
    """The sword of the seal as a mask (the same in A, B and C)."""
    p = np.array
    m = np.zeros((N, N), np.uint8)
    cv2.circle(m, (1018, 182), 80, 255, -1)
    for v in ([(930, 228), (990, 228), (990, 256), (930, 256)], [(919, 256), (1003, 256), (1006, 500), (914, 500)], [(908, 498), (1014, 498), (1016, 516), (906, 516)],
              [(765, 515), (800, 528), (870, 530), (905, 515), (1018, 515), (1052, 530), (1122, 528), (1160, 515), (1180, 540), (1189, 565), (1176, 611), (1100, 592), (1030, 582),
               (1019, 640), (1017, 1480), (962, 1782), (908, 1480), (904, 640), (893, 582), (824, 592), (748, 611), (735, 565), (744, 540)]):
        cv2.fillPoly(m, [np.int32(p(v, float) * 1.06)], 255)
    return cv2.GaussianBlur(m.astype(np.float32) / 255, (0, 0), 1)


def desen(fisier, h):
    """A walking drawing of the game, cut to its body, h high: colour times alpha, and alpha."""
    im = Image.open(PROIECT + 'Surse/' + fisier).convert('RGBA')
    ys, xs = np.where(np.array(im)[..., 3] > 60)
    im = im.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))
    b = np.array(im.resize((round(im.width * h / im.height), round(h)), Image.LANCZOS)).astype(np.float32)
    return np.dstack([b[..., :3] * (b[..., 3:] / 255), b[..., 3] / 255]).astype(np.float32)


def sabie_pe_spate(forma, mg, h, unghi=-21, lungime=0.76, umar=(0.335, 0.205)):
    """The seal's own sword slung across a back: the guard at the shoulder, the hilt over it. (mg: room round the body.)"""
    m = sabia()
    s = np.dstack([citeste(AICI + 'generate/B.png') * m[..., None], m]).astype(np.float32)
    s[1330:1500] = 0                                                        # the dragon's tail crosses the blade there
    s[1330:1500, 955:1080] = np.dstack([np.tile(s[1320:1321, 955:1080, :3], (170, 1, 1)), np.ones((170, 125), np.float32)])
    s = s[95:1895, 755:1280]
    k = lungime * h / 1800
    s = cv2.GaussianBlur(s, (0, 0), 0.42 / k)
    c, q = np.cos(np.deg2rad(unghi)) * k, np.sin(np.deg2rad(unghi)) * k
    px, py = mg + umar[0] * forma[1], mg + umar[1] * forma[0]
    x, y = 262.5, 500.0
    return cv2.warpAffine(s, np.float32([[c, -q, px - c * x + q * y], [q, c, py - q * x - c * y]]), (forma[1] + 2 * mg, forma[0] + 2 * mg), flags=cv2.INTER_LINEAR)


# from the last to the first: the drawing, where on the crest, how tall beside Vale
DRUMETI = (('Bram/bram_mers.png', 778, 1.0), ('Finn/finn_mers.png', 968, 0.97), ('Elian/elian_mers.png', 1145, 1.03), ('Vale/vale_mers.png', 1338, 1.0))


def idee_D(h=335):
    """The four are the game's own walking drawings, nearly black against the morning. Returns their shape too."""
    fond, alfa = decupeaza(citeste(AICI + 'generate/D.png'))
    y = coama(fond)
    z = zgomot(N, N, ((60, 1), (18, .7), (6, .5)), 5)
    rgb, toti = fond, np.zeros((N, N), np.float32)

    def pe_coama(b, cx, latime, inaltime, mg):
        """Stands on the line of the hill and follows its slope with the soles, the body upright."""
        panta = np.polyfit([cx - 60, cx, cx + 60], [y(cx - 60), y(cx), y(cx + 60)], 1)[0]
        m = np.float32([[1, 0, cx - latime / 2 - mg], [panta, 1, y(cx) + 6 - inaltime - mg - panta * (latime / 2 + mg)]])
        return cv2.warpAffine(b, m, (N, N), flags=cv2.INTER_LINEAR)

    strat = []
    for fisier, cx, q in DRUMETI:
        b = desen(fisier, h * q)
        if fisier.startswith('Vale'):
            mg = int(0.25 * h)
            strat.append((pe_coama(sabie_pe_spate(b.shape, mg, h), cx, b.shape[1], b.shape[0], mg), np.array([.50] * 3, np.float32), False))
        strat.append((pe_coama(b, cx, b.shape[1], b.shape[0], 0), np.array([50, 46, 50], np.float32), True))
    for b, tarie, omul in strat:
        m, c = np.clip(b[..., 3], 0, 1), b[..., :3]
        corp = np.array([9, 10, 18], np.float32) + ((c @ GRI / 255)[..., None] * tarie if omul else c * tarie)
        # a hair of gold on the edges that look at the light, which is low, behind the middle of the hill
        neted = cv2.GaussianBlur(m, (0, 0), 2.4)
        gx, gy = -cv2.Sobel(neted, cv2.CV_32F, 1, 0, ksize=3), -cv2.Sobel(neted, cv2.CV_32F, 0, 1, ksize=3)
        n = np.hypot(gx, gy) + 1e-4
        dx, dy = 1085 - xx, 1215 - yy
        d = np.hypot(dx, dy) + 1
        lum = np.clip(0.30 + 0.75 * (gx * dx + gy * dy) / (n * d) + 0.16 * np.clip(-gy / n, 0, 1) + 0.13 * z, 0, 1.1)
        muchie = np.clip(1.15 * (1 - cv2.GaussianBlur(cv2.erode(m, np.ones((3, 3), np.uint8)), (0, 0), 1.5)), 0, 1) * np.clip(m * 1.3, 0, 1)
        rgb = peste(rgb, peste(corp, np.array([244, 190, 98], np.float32), np.clip(muchie * lum, 0, 0.95)), m)
        toti = np.maximum(toti, m)
    # the soles sink a hair into the grass of the crest
    sub = np.clip((yy - (y(xx[0])[None, :] + 7)) / 3, 0, 1) * (xx > 690) * (xx < 1640)
    rgb = peste(rgb, fond, sub * toti)
    rgb = rgb * (1 - 0.35 * cv2.GaussianBlur(toti, (0, 0), 7) * sub)[..., None]
    return umbra_inelului(rgb, 0.40, 110), alfa, toti


# ---------------------------------------------------------------- the small ones: shapes and fields

def dragonul():
    """The coiled dragon as one shape, from Act 1's own icon: whatever is not blue inside its ring, without the sword."""
    a = citeste(ACT1)
    k = N / 576
    b = cv2.warpAffine(a, np.float32([[k, 0, 26 * k + k / 2 - .5], [0, k, 26 * k + k / 2 - .5]]), (N, N), flags=cv2.INTER_CUBIC)
    m = np.clip((26 - (b[..., 2] - b[..., 0])) / 16, 0, 1) * np.clip((742 - np.hypot(xx - DX, yy - DY)) / 6, 0, 1)
    d = (m > 0.5) & (poligon([(890, 200), (1150, 200), (1150, 560), (1262, 540), (1262, 660), (1085, 690), (1078, 1590), (1020, 1900), (960, 1590), (955, 690),
                              (775, 660), (775, 540), (890, 560)]) < 0.5)
    for p in ([(880, 310), (1160, 310), (1160, 700), (1080, 690), (955, 690), (880, 700)],                                            # behind the hilt
              [(900, 960), (955, 975), (1078, 1010), (1130, 1030), (1130, 1200), (1078, 1180), (955, 1165), (900, 1150)],            # behind the blade
              [(900, 1370), (955, 1352), (1078, 1340), (1130, 1325), (1130, 1480), (1078, 1490), (955, 1500), (900, 1500)]):         # over the blade
        d |= poligon(p) > 0.5
    return m, cv2.morphologyEx(d.astype(np.uint8), cv2.MORPH_CLOSE, elipsa(10))


def arcul():
    """The arched dragon of D as one shape: the black with the gold that touches it, and the tail over the hill by hand."""
    a = citeste(AICI + 'generate/D.png')
    negru = (a @ GRI < 34) & (a[..., 2] - a[..., 0] < 13)
    aur = (a[..., 0] - a[..., 2] > 70) & (a[..., 0] > 95) & (cv2.dilate(negru.astype(np.uint8), np.ones((41, 41), np.uint8)) > 0)
    d = (negru | aur) & (np.hypot(xx - DX, yy - DY) < 742)
    d &= ~(yy > np.interp(xx[0], [250, 330, 460, 640, 1300, 1700], [1450, 1446, 1434, 1404, 1284, 1360])[None, :])
    d |= poligon([(430, 1380), (640, 1400), (700, 1500), (800, 1590), (930, 1640), (1060, 1690), (1150, 1720), (1235, 1775), (1190, 1780), (1100, 1735),
                  (960, 1712), (820, 1695), (690, 1640), (580, 1560), (490, 1470)]) > 0.5
    _, et, st, _ = cv2.connectedComponentsWithStats(d.astype(np.uint8))
    d = (et == 1 + np.argmax(st[1:, 4])).astype(np.uint8)
    contururi, ierarhie = cv2.findContours(d, cv2.RETR_CCOMP, cv2.CHAIN_APPROX_NONE)
    for c, i in zip(contururi, ierarhie[0]):
        if i[3] >= 0 and cv2.contourArea(c) < 4200:                         # the painted lines inside the body
            cv2.fillPoly(d, [c], 1)
    return cv2.morphologyEx(d, cv2.MORPH_CLOSE, elipsa(13))


def camp_fara(rgb, masca, dil=17):
    """The painted field alone, what the mask covers filled from round it (coarse: it is only seen small)."""
    m = cv2.dilate((masca > 0.15).astype(np.uint8), elipsa(dil))
    a = cv2.resize(rgb, (512, 512), interpolation=cv2.INTER_AREA).clip(0, 255).astype(np.uint8)
    mm = (cv2.resize(m.astype(np.float32), (512, 512), interpolation=cv2.INTER_AREA) > 0.02).astype(np.uint8)
    f = cv2.GaussianBlur(cv2.inpaint(a, mm, 9, cv2.INPAINT_TELEA).astype(np.float32), (0, 0), 1.5)
    return peste(rgb, cv2.resize(f, (N, N), interpolation=cv2.INTER_CUBIC), cv2.GaussianBlur(m.astype(np.float32), (0, 0), 6))


def inviora(rgb, gama, sat=1.0, mul=1.0):
    """Lighter and a little livelier: thin gold and light go grey when many pixels become one."""
    x = np.clip(rgb / 255, 0, 1) ** gama * mul
    g = (x @ GRI)[..., None]
    return np.clip(g + (x - g) * sat, 0, 1) * 255


# ---------------------------------------------------------------- the small ones: drawn on the grid of their own pixels

NEGRU, AUR = (7, 7, 11), (236, 174, 66)
#          k: how many times larger it is drawn; raza, cy: the disc; fier, aur: the two rims; the rest: the sword; all in pixels
GRILA = {16: dict(k=32, raza=8.0, cy=8.0, fier=0.0, aur=1.2, lama=2, garda=4, gy=4, gh=1, sus=1, jos=15.4, varf=2.4, cap=0.0, mac=1.05, my=1.0),
         32: dict(k=20, raza=15.5, cy=16.4, fier=0.9, aur=1.45, lama=2, garda=8, gy=9, gh=2, sus=3, jos=30.6, varf=4.0, cap=1.0, mac=2.0, my=2.05)}
#          how much of the thin spikes goes, how much fuller the shape gets (units of the paintings), how much larger in the field
PLIN = {16: (26, 18, 1.05), 32: (13, 9, 1.0)}
OCHIUL = (1421, 659)                            # the dragon's eye in the paintings


class Mic:
    def __init__(s, px):
        s.px, s.g = px, GRILA[px]
        s.k = s.g['k']
        s.c = px * s.k
        s.y, s.x = (np.mgrid[0:s.c, 0:s.c].astype(np.float32) + 0.5) / s.k
        s.cx, s.cy, s.raza = px / 2, s.g['cy'], s.g['raza']
        s.r = np.hypot(s.x - s.cx, s.y - s.cy)
        s.rgb, s.a = np.zeros((s.c, s.c, 3), np.float32), np.zeros((s.c, s.c), np.float32)
        # the rims
        dincolo = ((s.x - s.cx) + (s.y - s.cy)) / s.raza
        s.pune((52, 45, 45), s.r <= s.raza)
        if px >= 32:
            s.pune((104, 95, 93), ((s.r <= s.raza * 0.98) & (s.r > s.raza - s.g['fier'])) * np.clip(0.55 - 0.5 * dincolo, 0, 1))
        g = np.clip(0.56 - 0.44 * ((s.x - s.cx) * 0.6 + (s.y - s.cy)) / (1.17 * s.raza), 0, 1)
        s.camp = s.raza - s.g['fier'] - s.g['aur']
        s.pune(np.dstack([np.interp(g, (0, .35, .7, 1), q) for q in ((146, 196, 228, 250), (90, 132, 170, 212), (18, 32, 58, 116))]),
               (s.r <= s.raza - s.g['fier']) & (s.r > s.camp))

    def pune(s, culoare, masca):
        m = np.clip(np.asarray(masca, np.float32), 0, 1)
        s.rgb = peste(s.rgb, np.asarray(culoare, np.float32), m)
        s.a = np.maximum(s.a, m)

    def drept(s, x0, y0, x1, y1):
        return (s.x >= x0) & (s.x < x1) & (s.y >= y0) & (s.y < y1)

    def colt(s, puncte):
        m = np.zeros((s.c, s.c), np.uint8)
        cv2.fillPoly(m, [np.int32(np.round(np.array(puncte, float) * s.k * 16))], 255, shift=4)
        return m / 255

    def din_pictura(s, im, marire=1.0, dy=0.0):
        """Something of the paintings' frame, laid in this icon's field."""
        g = s.camp / CAMP * marire * s.k
        return cv2.warpAffine(im.astype(np.float32), np.float32([[g, 0, s.cx * s.k - DX * g], [0, g, (s.cy + dy) * s.k - DY * g]]), (s.c, s.c), flags=cv2.INTER_AREA)

    def fundal(s, im, marire=1.0, dy=0.0):
        v = np.clip((s.r - s.camp * 0.8) / (s.camp * 0.2), 0, 1) * 0.30
        s.pune(s.din_pictura(im, marire, dy) * (1 - v[..., None]), s.r <= s.camp + 0.02)

    def dragon(s, forma, subtiri, ingros, marire):
        s.marire = marire
        g = cv2.dilate(cv2.morphologyEx(forma, cv2.MORPH_OPEN, elipsa(subtiri)), elipsa(ingros))
        s.d = np.clip(s.din_pictura(g, marire), 0, 1) * (s.r <= s.camp + 0.1)
        s.pune(NEGRU, s.d)
        s.muchie = np.zeros_like(s.d)
        if s.px > 16:                                                       # gold on what looks up and left
            w = 0.55 * s.k
            s.muchie = np.clip(s.d - cv2.warpAffine(s.d, np.float32([[1, 0, w * 0.8], [0, 1, w]]), (s.c, s.c)), 0, 1) * .75
            s.pune(AUR, s.muchie)
        k = s.camp / CAMP * marire
        ex, ey = s.cx + (OCHIUL[0] - DX) * k, s.cy + (OCHIUL[1] - DY) * k
        if s.px == 16:
            ex, ey = np.floor(ex), np.floor(ey)
            s.pune((255, 206, 92), s.drept(ex, ey, ex + 1, ey + 1))
        else:
            s.pune((255, 204, 86), np.hypot((s.x - ex) * 0.78, (s.y - ey) * 1.3) <= .8)

    def sabie(s, coada=False):
        """The left half of the blade dark, the right half light, whole pixels each."""
        g, c, h = s.g, s.cx, s.g['lama'] / 2
        intunecat, deschis = (142, 133, 131), (226, 219, 214)
        s.pune((34, 54, 96), s.drept(c - h, g['sus'], c + h, g['gy']))
        s.pune((20, 32, 62), s.drept(c - h, g['sus'], c, g['gy']))
        j = g['jos'] - g['varf']
        s.pune(intunecat, s.drept(c - h, g['gy'], c, j))
        s.pune(deschis, s.drept(c, g['gy'], c + h, j))
        s.pune(intunecat, s.colt([(c - h, j), (c, j), (c, g['jos'])]))
        s.pune(deschis, s.colt([(c, j), (c + h, j), (c, g['jos'])]))
        s.pune((206, 198, 194), s.drept(c - g['garda'] / 2, g['gy'], c + g['garda'] / 2, g['gy'] + g['gh']))
        if g['gh'] > 1:
            s.pune((150, 141, 139), s.drept(c - g['garda'] / 2, g['gy'] + g['gh'] / 2, c + g['garda'] / 2, g['gy'] + g['gh']))
        for x0 in (c - g['garda'] / 2, c + g['garda'] / 2 - g['cap']):
            s.pune(AUR, s.drept(x0, g['gy'], x0 + g['cap'], g['gy'] + g['gh']))
        if coada:                                                           # the dragon's tail passes over the blade
            peste_lama = s.din_pictura(((yy > 1330) & (yy < 1500)).astype(np.float32), s.marire) * (np.abs(s.x - c) <= h + 0.01)
            s.pune(NEGRU, s.d * peste_lama)
            s.pune(AUR, s.muchie * peste_lama)
        d = np.hypot(s.x - c, s.y - g['my'])
        s.pune((60, 38, 10), d <= g['mac'] + 0.25 * (s.px > 16))
        s.pune((242, 190, 84), d <= g['mac'])
        if s.px >= 32:
            s.pune((98, 88, 86), d <= g['mac'] * 0.66)

    def gata(s, ascutit=0.2):
        a = cv2.resize(s.a, (s.px, s.px), interpolation=cv2.INTER_AREA)
        c = cv2.resize(s.rgb * s.a[..., None], (s.px, s.px), interpolation=cv2.INTER_AREA) / np.maximum(a, 1e-3)[..., None]
        c = c + (c - cv2.GaussianBlur(c, (0, 0), 0.8)) * ascutit
        return Image.fromarray(np.dstack([c, a * 255]).round().clip(0, 255).astype(np.uint8), 'RGBA')


def mic_A(px, camp, forma):
    s = Mic(px)
    s.fundal(inviora(camp, 0.72, 1.05, 1.15), PLIN[px][2])
    s.dragon(forma, *PLIN[px])
    s.sabie(coada=True)
    # the boss grows as the icon shrinks, and its letters are whole pixels
    r, y, inel = {16: (4.0, 12.0, 1.0), 32: (6.0, 25.8, 1.2)}[px]
    d = np.hypot(s.x - s.cx, s.y - y)
    s.pune((10, 8, 10), d <= r + 0.5)
    g = np.clip(0.6 - 0.5 * ((s.x - s.cx) * .6 + (s.y - y)) / r, 0, 1)[..., None]
    s.pune(np.array((150, 92, 18)) * (1 - g) + np.array((248, 204, 104)) * g, d <= r)
    s.pune((38, 33, 35), d <= r - inel)
    lat, gol, h = {16: (1, 2, 4), 32: (2, 2, 6)}[px]
    y0 = round(y - h / 2)
    for x0 in (s.cx - gol / 2 - lat, s.cx + gol / 2):
        s.pune((250, 202, 96), s.drept(x0, y0, x0 + lat, y0 + h))
        if px >= 32:
            for yt in (y0, y0 + h - 1):
                s.pune((250, 202, 96), s.drept(x0 - 0.7, yt, x0 + lat + 0.7, yt + 1))
            s.pune((176, 112, 26), s.drept(x0 + lat / 2, y0 + 1, x0 + lat, y0 + h - 1))
    return s.gata()


def mic_B(px, camp, forma):
    s = Mic(px)
    s.fundal(inviora(camp, {16: .64, 32: .70}[px], 1.12, 1.12), PLIN[px][2])
    s.dragon(forma, *PLIN[px])
    s.sabie(coada=True)
    return s.gata()


def mic_C(px, pictura):
    s = Mic(px)
    d = np.abs(xx - 1017.5)
    im = pictura.copy()
    im[((d < 63) & (yy > 560)) | ((d < 255) & (yy > 505) & (yy < 655)) | ((d < 95) & (yy < 560))] = (16, 15, 18)       # where the painted sword was
    marire, dy = {16: (1.12, -.35), 32: (1.03, 0)}[px]
    s.fundal(inviora(im, 0.80, 1.06, 1.14), marire, dy)
    k = s.camp / CAMP * marire
    y0, y1 = s.cy + dy + (800 - DY) * k, s.cy + dy + (1392 - DY) * k
    lat = {16: .7, 32: 1.2}[px] * np.sqrt(np.clip(1 - ((s.y - (y0 + y1) / 2) / ((y1 - y0) / 2)) ** 2, 0, 1))
    s.pune((8, 7, 9), (np.abs(s.x - s.cx) <= s.g['lama'] / 2 + lat) & (s.y > y0) & (s.y < y1))                          # the slit, on both sides of the blade
    s.sabie()
    return s.gata(0.25)


def mic_D(px, camp, forma, toti):
    s = Mic(px)
    marire = {16: 1.06, 32: 1.0}[px]
    s.fundal(inviora(camp, 0.80, 1.10, 1.10), marire)
    s.dragon(forma, *{16: (22, 12), 32: (11, 5)}[px], marire)
    if px == 32:                                                            # smaller than this four people are only dirt on the hill
        s.pune((10, 10, 17), s.din_pictura(cv2.dilate((toti > 0.5).astype(np.uint8), elipsa(9)), marire) * (s.r <= s.camp))
    return s.gata()


# ---------------------------------------------------------------- writing

def salveaza(im, cale):
    """A PNG whose transparent pixels beside the rim keep its colour, so that no program that shrinks it gets a dark halo."""
    a = np.array(im)
    plin = a[..., 3] > 8
    departe = cv2.distanceTransform((~plin).astype(np.uint8), cv2.DIST_L2, 5)
    a[..., :3] = np.where((departe < max(2, im.width / 100))[..., None], din_aproape(a[..., :3], plin), np.uint8((58, 51, 50)))
    Image.fromarray(a, 'RGBA').save(cale, optimize=True)


def din_mare(rgb, alfa, px):
    im = Image.fromarray(np.dstack([rgb, alfa * 255]).round().clip(0, 255).astype(np.uint8), 'RGBA').crop((X0, Y0, X0 + LAT, Y0 + LAT)).resize((px, px), Image.LANCZOS)
    if px >= 256:
        return im
    a = np.array(im).astype(np.float32)
    gama, ascutit = {128: (.93, .28), 64: (.84, .42), 48: (.80, .45)}[px]
    c = inviora(a[..., :3], gama, 1.05)
    c = c + (c - cv2.GaussianBlur(c, (0, 0), 0.8)) * ascutit
    return Image.fromarray(np.dstack([c, a[..., 3]]).round().clip(0, 255).astype(np.uint8), 'RGBA')


def deseneaza(litere_):
    dragon_moale, dragon = dragonul()
    os.makedirs(AICI + 'marimi', exist_ok=True)
    for l in litere_:
        if l == 'D':
            rgb, alfa, toti = idee_D()
            forma = arcul()
            camp = camp_fara(citeste(AICI + 'generate/D.png'), forma.astype(np.float32))
            mic = lambda px: mic_D(px, camp, forma, toti)
        elif l == 'C':
            rgb, alfa = idee_C()
            mic = lambda px: mic_C(px, rgb)
        else:
            rgb, alfa = idee_A() if l == 'A' else idee_B()
            acoperit = np.maximum(dragon_moale, sabia())
            if l == 'A':
                acoperit = np.maximum(acoperit, disc(SCUT[0], SCUT[1], SCUT[2] + 36))
            camp = camp_fara(citeste(AICI + f'generate/{l}.png'), acoperit)
            mic = lambda px: (mic_A if l == 'A' else mic_B)(px, camp, dragon)
        salveaza(din_mare(rgb, alfa, 1024), AICI + f'{l}_1024.png')
        for px in MARIMI:
            if l == 'A' and px in SCUT_MIC:                                 # the boss grows as the icon shrinks, or its II is lost
                rgb, alfa = idee_A(*SCUT_MIC[px])
            salveaza(din_mare(rgb, alfa, px) if px >= 48 else mic(px), AICI + f'marimi/{l}_{px}.png')
        print(l, 'done')


# ---------------------------------------------------------------- the sheet

IDEI = (('A', 'Sigiliul cu „II”'), ('B', 'Sigiliul, seara'), ('C', 'Ochiul și sabia'), ('D', 'Drumul grupului'))
RECOMANDAT = 'B'


def foaia():
    W, H = 1920, 1080
    im = Image.new('RGB', (W, H), (43, 40, 46))
    d = ImageDraw.Draw(im)
    font = lambda n, m: ImageFont.truetype({'g': 'C:/Windows/Fonts/georgia.ttf', 'b': 'C:/Windows/Fonts/georgiab.ttf', 'c': CINZEL}[n], m)
    lat, mare = W // 5, 356
    y1, y2 = 508, 794
    d.rectangle((0, y1, W, y2 - 1), fill=(26, 26, 30))
    d.rectangle((0, y2, W, H), fill=(229, 232, 236))
    act1 = Image.open(ACT1).convert('RGBA')
    b = act1.getchannel('A').point(lambda v: 255 if v > 40 else 0).getbbox()
    m = max(b[2] - b[0], b[3] - b[1])
    x0, y0 = (b[0] + b[2] - m) // 2, (b[1] + b[3] - m) // 2
    act1 = act1.crop((x0, y0, x0 + m, y0 + m))
    for i, (l, nume) in enumerate((('', 'Iconița din Actul 1'),) + IDEI):
        x = i * lat
        if not l:
            d.rectangle((0, 0, lat - 1, y1 - 1), fill=(34, 32, 37))

        def poza(px):
            if not l:
                return act1.resize((px, px), Image.LANCZOS)
            f = AICI + (f'marimi/{l}_{px}.png' if px in MARIMI else f'{l}_1024.png')
            p = Image.open(f).convert('RGBA')
            return p if p.width == px else p.resize((px, px), Image.LANCZOS)

        def scrie(y, text, f, culoare):
            d.text((x + lat / 2 - d.textlength(text, font=f) / 2, y), text, font=f, fill=culoare)

        p = poza(mare)
        im.paste(p, (x + (lat - mare) // 2, 14), p)
        scrie(374, l or 'I', font('c', 58), (236, 186, 88) if l else (132, 126, 134))
        scrie(446, nume, font('g', 24), (232, 224, 210) if l else (170, 164, 170))
        if l == RECOMANDAT:
            scrie(477, 'recomandată', font('b', 18), (236, 186, 88))
        for y in (y1 + 15, y2 + 15):
            p = poza(256)
            im.paste(p, (x + 14, y), p)
            jos = y + 6
            for px in (64, 48, 32, 16):
                p = poza(px)
                im.paste(p, (x + 296 + (64 - px) // 2, jos), p)
                d.text((x + 284, jos + px / 2), str(px), font=font('g', 13), fill=(112, 108, 116) if y < y2 else (132, 136, 142), anchor='mm')
                jos += px + 27
    im.save(AICI + 'idei.jpg', quality=94, subsampling=0)
    print('idei.jpg')


if __name__ == '__main__':
    cerut = [a.upper() for a in sys.argv[1:]]
    if cerut != ['FOAIA']:
        deseneaza([l for l in 'ABCD' if not cerut or l in cerut])
    foaia()
