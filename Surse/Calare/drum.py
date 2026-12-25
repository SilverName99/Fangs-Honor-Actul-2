"""The riding group on the game's roads, without Unity: the layers, the camera, the day's light, and by night the torch.

The light is not assumed, it was measured on the game's own captures of 25 December 2026 (what the picture shows divided by the painted
road, both in linear space; `probe_lumina.py` measures it again):
 - everything is its colour times the light; URP takes a light's colour AS IT IS WRITTEN, not turned to linear. The general light of
   the night is #7f93d2 x 0.32 = (0.159, 0.184, 0.264), of the dusk #ffc8a0 x 0.85. (The layers' own colours are turned to linear.)
 - the torch falls from its inner to its outer radius through URP's fall-off picture (Light2DLookupTexture.cs), which is an sRGB one:
   half way out there is a fifth of it left, not a half. Its colour, too, is as it is written.
 - the far layers get only the general light (sorting layer "Fundal").
The flame is the particles of Torta.prefab: 70 a second, along the stick, left behind by whoever walks.
"""
import json
import math
import os
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, AICI)
sys.path.insert(0, os.path.join(AICI, "..", "..", "Tools", "rig"))
import rig_anim as ra   # noqa: E402

SCENE = {"padure": "Surse/Fundaluri/Padure/padure_drum.txt", "campie": "Surse/Fundaluri/Campie/campie_drum.txt",
         "lanuri": "Surse/Fundaluri/Lanuri/lanuri_drum.txt", "podis": "Surse/Fundaluri/Podis/podis_drum.txt"}


def specul(cale):
    s = {}
    for raw in open(cale, encoding="utf-8-sig"):
        linie = raw.strip()
        if "=" in linie and not linie.startswith("#"):
            k, v = linie.split("=", 1)
            s.setdefault(k.strip(), []).append(v.split(" # ")[0].strip())
    return s


def liniar(a):
    """A picture (0..1, RGBA) in linear space, premultiplied."""
    a = a.astype(np.float32)
    a[..., :3] = ra.lin(a[..., :3]) * a[..., 3:4]
    return a


class Panza:
    """What is drawn so far, not lit yet: the far layers, the near ones, and what shines by itself."""

    def __init__(self, h, w):
        self.departe, self.aproape, self.foc = (np.zeros((h, w, 3), np.float32) for _ in range(3))

    def pune(self, a, x, y, unde="aproape"):
        """A premultiplied picture with its corner at (x, y), over what is there."""
        x, y = int(round(x)), int(round(y))
        h, w = self.aproape.shape[:2]
        x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x + a.shape[1], w), min(y + a.shape[0], h)
        if x1 <= x0 or y1 <= y0:
            return
        c = a[y0 - y:y1 - y, x0 - x:x1 - x]
        for n in ("departe", "aproape", "foc"):
            p = getattr(self, n)
            p[y0:y1, x0:x1] = p[y0:y1, x0:x1] * (1 - c[..., 3:4]) + (c[..., :3] if n == unde else 0)

    def aprinde(self, a, x, y):
        """Fire: added to the picture."""
        x, y = int(round(x)), int(round(y))
        h, w = self.foc.shape[:2]
        x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x + a.shape[1], w), min(y + a.shape[0], h)
        if x1 > x0 and y1 > y0:
            self.foc[y0:y1, x0:x1] += a[y0 - y:y1 - y, x0 - x:x1 - x]


class Drum:
    """A road's scene as its camera sees it, 1920 x 1080, at a moment of the day (1 morning, 2 noon, 3 dusk, 4 night)."""

    def __init__(self, scena, moment, lat=1920):
        s = specul(SCENE[scena])
        self.moment = moment
        self.size, self.cam_y = float(s["camera_size"][0]), float(s["camera_y"][0])
        self.W, self.H = lat, 1080
        self.k = self.H / (2 * self.size)
        m = [x.strip() for x in ra.read_moments(s["moments"][0])[moment - 1].split("|")]
        self.light = np.array(ra.colour(m[1]), np.float32) * float(m[2])          # as it is written
        culori = [ra.lin(ra.colour(c)) for c in m[3].split()]
        self.torte = float(m[4])
        self.straturi = []
        for i, linie in enumerate(s["layer"]):
            f = [x.strip() for x in linie.split("|")]
            r = self.k / float(f[2])
            a = liniar(np.array(Image.open(f[1]).convert("RGBA")) / 255)
            a = cv2.resize(a, (max(1, round(a.shape[1] * r)), max(1, round(a.shape[0] * r))), interpolation=cv2.INTER_AREA if r < 1 else cv2.INTER_LINEAR)
            a[..., :3] *= culori[i]
            self.straturi.append((int(f[5]), a, float(f[3]), float(f[4]), "departe" if f[6:7] == ["Fundal"] else "aproape"))
        self.straturi.sort(key=lambda x: x[0])

    def picteaza(self, panza, sub, cam):
        """The layers under the people (sub) or over them, the camera having gone cam units."""
        for ordine, a, y, factor, unde in self.straturi:
            if (ordine < 0) != sub:
                continue
            h, w = a.shape[:2]
            off = int(round(cam * (1 - factor) * self.k - self.W / 2 + w / 2)) % w
            panza.pune(np.concatenate([a] * (self.W // w + 2), 1)[:, off:off + self.W], 0, int(round((self.cam_y + self.size - y) * self.k)) - h, unde)

    def pe_ecran(self, x, y):
        return self.W / 2 + x * self.k, (self.cam_y + self.size - y) * self.k


class Om:
    """Somebody on the road: a rig, its pieces, a loop, where the feet stand (units from the middle of the screen) and when it began."""

    def __init__(self, rig, bucati, clip, x, y, faza=0.0, marime=1.0, torta=None):
        self.rig, self.bucati, self.clip, self.x, self.y, self.faza, self.marime, self.torta = rig, bucati, clip, x, y, faza, marime, torta
        self.root = next(n for n, b in rig.bones.items() if b[0] is None)
        self.jos = max(b for _, _, _, _, b in rig.layers)
        self.box = ra.reach_box(rig, clip)
        self.dr = None

    def pregateste(self, drum):
        self.scara = drum.k / self.clip.ppu * self.marime
        self.dr = ra.Drawing(self.rig, self.bucati, self.scara, 3)

    @property
    def viteza(self):
        """Units a second it goes ahead."""
        return self.clip.speed / self.clip.ppu * self.marime

    def poza(self, t):
        return self.clip.pose(self.rig, t + self.faza * self.clip.T)

    def ecran(self, drum, punct):
        """A point of the canvas (y up) on the screen."""
        X, Y = drum.pe_ecran(self.x, self.y)
        return X + (punct[0] - self.rig.bones[self.root][1][0]) * self.scara, Y - (punct[1] - (self.rig.H - self.jos)) * self.scara


class Torta:
    """The torch in a fist, as Assets/Scripts/Lumina/Torta.cs holds it: the stick through the grip, turned with the hand; the open
    hand's bone shrunk to nothing, the fist over the stick. Lengths in units, angles in degrees, + = counter-clockwise."""
    LUNGIME, SUB, CULOARE, INAUNTRU = 2.4, .25, (1.0, .62, .3), .5
    PALPAIE = .95                    # the middle of Torta.cs's flicker: 1 - palpaire + palpaire * 1.6 * (about .5)

    def __init__(self, os_, pumn_json, pumn_png, intensitate=3.5, raza=4.5):
        self.os, self.intensitate, self.raza = os_, intensitate, raza
        self.j = json.load(open(pumn_json, encoding="utf-8"))
        self.pumn = liniar(np.array(Image.open(pumn_png).convert("RGBA")) / 255)
        self.unghi = self.j["angle"]

    def tine(self, o, drum, poza):
        """Where it is held on the screen and how it leans, in this pose of whoever holds it."""
        m = poza.matrix(self.os) @ o.rig.bind[self.os]
        p = m @ np.array([self.j["grip"][0], o.rig.H - self.j["grip"][1], 1.0])
        return np.array(o.ecran(drum, p[:2])), self.unghi + math.degrees(math.atan2(m[1, 0], m[0, 0])), m

    def varf(self, drum, prins, grade, peste=0.0):
        """A point of the stick's line: its top, plus so many units."""
        s = (self.LUNGIME * (1 - self.SUB) + peste) * drum.k
        return prins + np.array([-math.sin(math.radians(grade)), -math.cos(math.radians(grade))]) * s

    def deseneaza(self, panza, o, drum, t, poza):
        prins, grade, m = self.tine(o, drum, poza)
        b, ax, ay = _bat(self.LUNGIME * drum.k)
        L = b.shape[0]
        M = cv2.getRotationMatrix2D((ax, ay), grade, 1)
        fx, fy = np.floor(prins)
        M[:, 2] += (L - ax + prins[0] - fx, L - ay + prins[1] - fy)
        panza.pune(cv2.warpAffine(b, M, (2 * L, 2 * L), flags=cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0)), fx - L, fy - L)
        # the fist: a canvas picture carried by the hand's bone (four samples a side: it is several times larger than on the screen)
        q = [np.array(o.ecran(drum, (m @ np.array([self.j["left"] + dx, o.rig.H - self.j["top"] - dy, 1.0]))[:2])) for dx, dy in ((0, 0), (1, 0), (0, 1))]
        n, orig, ori = int(max(self.pumn.shape) * o.scara) + 8, np.floor(q[0]) - 4, 4
        M = np.column_stack([q[1] - q[0], q[2] - q[0], q[0] - orig]) * ori
        f = cv2.warpAffine(self.pumn, M.astype(np.float32), (n * ori, n * ori), flags=cv2.INTER_AREA, borderValue=(0, 0, 0, 0))
        panza.pune(cv2.resize(f, (n, n), interpolation=cv2.INTER_AREA), orig[0], orig[1])
        self.flacara(panza, o, drum, t)
        return self.varf(drum, prins, grade, .1)                 # where its light is

    def flacara(self, panza, o, drum, t):
        """The particles of Torta.prefab: each leaves the top of the stick where it was then, along the stick, and stays in the world
        while the one who holds it walks on; and its glow, four or five large faint ones that stay with the torch."""
        k, v = drum.k, o.viteza
        n = math.floor(t * 70)
        for i in range(n, n - 57, -1):
            rng = np.random.default_rng(100000 + i)
            varsta, viata = t - i / 70, rng.uniform(.45, .8)
            if varsta >= viata:
                continue
            u = varsta / viata
            prins, grade, _ = self.tine(o, drum, o.poza(t - varsta))
            x, y = self.varf(drum, prins, grade, -.06 * self.LUNGIME)
            r = math.radians(grade + rng.uniform(-8, 8) * math.sqrt(rng.random()))
            iute, lat = rng.uniform(1.0, 1.8), .1 * rng.uniform(-1, 1)
            joc = rng.normal(0, .17, 2) * varsta
            x += (lat - math.sin(r) * iute * varsta + joc[0] - v * varsta) * k
            y -= (math.cos(r) * iute * varsta + .49 * varsta ** 2 + joc[1]) * k
            c = np.array([np.interp(u, [0, .4, 1], q) for q in ((1, 1, .75), (.95, .6, .18), (.75, .2, .05))]) * (1, .8, .45)
            _scanteie(panza, x, y, rng.uniform(1.2, 2.0) * (1 - .75 * u) * k / 2, ra.lin(c) * np.interp(u, [0, .12, .6, 1], [0, .9, .5, 0]))
        prins, grade, _ = self.tine(o, drum, o.poza(t))
        x, y = self.varf(drum, prins, grade, .2)
        for i in range(math.floor(t * 8), math.floor(t * 8) - 7, -1):
            rng = np.random.default_rng(900000 + i)
            u = (t - i / 8) / rng.uniform(.5, .8)
            if u < 1:
                _scanteie(panza, x, y, rng.uniform(3, 4.2) * k / 2, ra.lin(np.array([1, .6, .25])) * .22 * np.interp(u, [0, .4, 1], [0, 1, 0]))

    def lumina(self, drum, unde):
        """Its light on the screen: 1 up to the inner radius, 0 at the outer one, through the sRGB fall-off picture."""
        yy, xx = np.mgrid[0:drum.H, 0:drum.W].astype(np.float32)
        d = np.hypot(xx - unde[0], yy - unde[1]) / drum.k
        a = np.clip((self.raza - d) / (self.raza - self.INAUNTRU), 0, 1)
        return ra.lin(a)[..., None] * np.array(self.CULOARE, np.float32) * self.intensitate * self.PALPAIE


_b = {}


def _bat(inalt):
    """The painted stick, so many pixels long, and the point it is held by (a quarter of the way up)."""
    if inalt not in _b:
        a = liniar(np.array(Image.open("Assets/Art/Efecte/Torta.png").convert("RGBA")) / 255)
        s = inalt / a.shape[0]
        a = cv2.resize(a, (max(1, round(a.shape[1] * s)), max(1, round(inalt))), interpolation=cv2.INTER_AREA)
        _b[inalt] = a, a.shape[1] / 2, a.shape[0] * (1 - Torta.SUB)
    return _b[inalt]


def _scanteie(panza, x, y, r, c):
    """One particle: Unity's round default dot (fitted on the game's captures: the fourth power of what is left to its edge)."""
    x0, y0 = math.floor(x - r), math.floor(y - r)
    n = int(2 * r) + 3
    yy, xx = np.mgrid[0:n, 0:n]
    panza.aprinde((np.clip(1 - np.hypot(xx + x0 - x, yy + y0 - y) / r, 0, 1) ** 4)[..., None] * np.asarray(c, np.float32), x0, y0)


def cadru(drum, oameni, t, cam=0.0, torte=True):
    """One frame of the screen, 1920 x 1080 (sRGB, 0..1); returns also where each torch burns."""
    p = Panza(drum.H, drum.W)
    drum.picteaza(p, True, cam)
    lumini = []
    for o in sorted(oameni, key=lambda q: -q.y):
        if o.dr is None:
            o.pregateste(drum)
        poza = o.poza(t)
        arde = torte and drum.torte > 0 and o.torta is not None
        if arde:
            tinut = o.poza(t)
            poza.scale[o.torta.os] = np.ones(2) * .001           # the open hand is hidden, as Torta.Pumni does
        a = o.dr.draw(poza, o.box)
        a[..., :3] = ra.lin(a[..., :3] / np.maximum(a[..., 3:4], 1e-6)) * a[..., 3:4]
        p.pune(a, *o.ecran(drum, (o.box[0], o.rig.H - o.box[1])))
        if arde:
            lumini.append((o.torta, o.torta.deseneaza(p, o, drum, t, tinut)))
    drum.picteaza(p, False, cam)
    aproape = np.broadcast_to(drum.light, p.aproape.shape)
    for torta, unde in lumini:
        aproape = aproape + torta.lumina(drum, unde)
    return ra.srgb(p.departe * drum.light + p.aproape * aproape + p.foc), [u for _, u in lumini]
