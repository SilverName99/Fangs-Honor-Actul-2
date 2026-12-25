"""The riding group on the game's roads, without Unity: the layers, the camera and the day's light of the road's scenes, as in
Tools/rig/rig_anim.py (which this uses), plus what a night needs: the torch's light on the ground and on whoever stands near it.

Light, as URP's 2D renderer works it out: everything on the Default sorting layer is its colour times (the general light + the
torch's, which falls evenly from its inner to its outer radius); the far layers get only the general light.
"""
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
TORTA = dict(culoare=(1.0, .62, .3), tarie=2.4, inauntru=.5, afara=8.0, lungime=2.4, sub=.25)      # (on foot: 3.5 and 4.5)


class Drum(ra.Road):
    def __init__(self, scena, moment):
        super().__init__(SCENE[scena], moment)
        self.moment = moment
        self.torte = float(ra.read_moments(self._momente(SCENE[scena]))[moment - 1].split("|")[4])
        # which layers the torch reaches: those on the Default sorting layer
        self.aproape = {}
        for raw in open(SCENE[scena], encoding="utf-8-sig"):
            if raw.strip().startswith("layer="):
                f = [x.strip() for x in raw.strip()[6:].split("|")]
                self.aproape[int(f[5])] = len(f) < 7 or f[6] in ("", "Default")

    @staticmethod
    def _momente(cale):
        for raw in open(cale, encoding="utf-8-sig"):
            if raw.strip().startswith("moments="):
                return raw.strip()[8:].strip()

    def picteaza(self, out, sus, cam, doar_aproape=False):
        """Like Road.paint; with doar_aproape the picture the torch lights: near layers without the general light, far ones black."""
        for order, a, y, factor in self.layers:
            if (order < 0) == sus:
                continue
            if doar_aproape:
                b = a.copy()
                b[..., :3] = b[..., :3] / np.maximum(self.light, 1e-4) if self.aproape[order] else 0
                a = b
            h, w = a.shape[:2]
            top = int(round((self.cam_y + self.size - y) * self.k)) - h
            off = int(round(cam * (1 - factor) * self.k - self.W / 2 + w / 2)) % w
            row = np.concatenate([a] * (self.W // w + 2), 1)[:, off:off + self.W]
            y0, y1 = max(top, 0), min(top + h, self.H)
            if y1 > y0:
                c = row[y0 - top:y1 - top]
                out[y0:y1] = c[..., :3] + out[y0:y1] * (1 - c[..., 3:4])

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

    def poza(self, t):
        return self.clip.pose(self.rig, t + self.faza * self.clip.T)

    def ecran(self, drum, punct):
        """A point of the canvas (y up) on the screen."""
        X, Y = drum.pe_ecran(self.x, self.y)
        return X + (punct[0] - self.rig.bones[self.root][1][0]) * self.scara, Y - (punct[1] - (self.rig.H - self.jos)) * self.scara


_bat = None


def bat(k):
    """The torch's stick, on screen pixels, held a quarter of the way up, upright; and where it is held."""
    global _bat
    if _bat is None:
        _bat = np.array(Image.open("Assets/Art/Efecte/Torta.png").convert("RGBA")).astype(np.float32) / 255
        _bat[..., :3] = ra.lin(_bat[..., :3]) * _bat[..., 3:4]
    h = TORTA["lungime"] * k
    s = h / _bat.shape[0]
    a = cv2.resize(_bat, (max(1, round(_bat.shape[1] * s)), max(1, round(h))), interpolation=cv2.INTER_AREA)
    return a, (a.shape[1] / 2, a.shape[0] * (1 - TORTA["sub"]))


def flacara(k, t, samanta):
    """A flame like the game's particles: soft round puffs, bright at the root, red and small at the top (added to the picture)."""
    n = int(5 * k)
    out = np.zeros((n, n, 3), np.float32)
    yy, xx = np.mgrid[0:n, 0:n].astype(np.float32)
    rnd = np.random.default_rng(samanta)
    for i in range(46):
        a0, viata, vit, mar, px = rnd.random(), rnd.uniform(.45, .8), rnd.uniform(1.0, 1.8), rnd.uniform(1.2, 2.0), rnd.normal(0, .05)
        v = ((t / viata) + a0) % 1.0
        x = n / 2 + (px + .14 * math.sin(9 * t + 40 * a0) * v) * k
        y = n * .62 - vit * v * viata * k * 1.05
        r = mar * (1 - .75 * v) * k * .165
        alfa = np.interp(v, [0, .12, .6, 1], [0, .9, .5, 0])
        c = np.array([np.interp(v, [0, .4, 1], q) for q in ((1.0, 1.0, .75), (.95, .6, .18), (.75, .2, .05))], np.float32) * (1, .8, .45)
        g = np.exp(-((xx - x) ** 2 + (yy - y) ** 2) / (2 * r * r))
        out += ra.lin(c)[None, None] * (g * alfa * .2)[..., None]
    marg = np.clip(np.minimum(np.minimum(xx, n - 1 - xx), np.minimum(yy, n - 1 - yy)) / (.6 * k), 0, 1)[..., None]
    halo = np.exp(-((xx - n / 2) ** 2 + (yy - n * .54) ** 2) / (2 * (.75 * k) ** 2))
    return (out + ra.lin(np.array([1.0, .6, .25], np.float32))[None, None] * (halo * .10)[..., None]) * marg, (n / 2, n * .62)


def cadru(drum, oameni, t, cam=0.0, torte=True):
    """One frame of the screen, 1920 x 1080 (sRGB, 0..1); returns also the marks (where each torch burns)."""
    A = np.zeros((drum.H, drum.W, 3), np.float32)
    drum.picteaza(A, False, cam)
    noapte = torte and drum.torte > 0 and any(o.torta for o in oameni)
    B = np.zeros_like(A) if noapte else None
    if noapte:
        drum.picteaza(B, False, cam, True)
    focuri = []
    for o in sorted(oameni, key=lambda q: -q.y):
        if o.dr is None:
            o.pregateste(drum)
        poza = o.poza(t)
        a = o.dr.draw(poza, o.box)
        a[..., :3] = ra.lin(a[..., :3] / np.maximum(a[..., 3:4], 1e-6)) * a[..., 3:4]
        px, py = o.ecran(drum, (o.box[0], o.rig.H - o.box[1]))
        lum = a.copy()
        lum[..., :3] *= drum.light
        ra.blit(A, lum, px, py)
        if noapte:
            ra.blit(B, a, px, py)
            if o.torta:
                prindere, grade, pumn = o.torta(o, poza)
                gx, gy = o.ecran(drum, prindere)
                b, (cx, cy) = bat(drum.k)
                M = cv2.getRotationMatrix2D((cx, cy), grade, 1)
                L = b.shape[0]
                M[:, 2] += (L - cx, L - cy)
                b = cv2.warpAffine(b, M, (2 * L, 2 * L), flags=cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0))
                lum = b.copy()
                lum[..., :3] *= drum.light
                ra.blit(A, lum, gx - L, gy - L)
                ra.blit(B, b, gx - L, gy - L)
                if pumn is not None:                      # the fist again, over the stick
                    f, fx, fy = pumn(o, poza, drum)
                    lum = f.copy()
                    lum[..., :3] *= drum.light
                    ra.blit(A, lum, fx, fy)
                    ra.blit(B, f, fx, fy)
                sus = TORTA["lungime"] * (1 - TORTA["sub"]) * drum.k
                r = math.radians(grade)
                focuri.append((gx - math.sin(r) * sus, gy - math.cos(r) * sus, o))
    drum.picteaza(A, True, cam)
    if noapte:
        drum.picteaza(B, True, cam, True)
        yy, xx = np.mgrid[0:drum.H, 0:drum.W].astype(np.float32)
        for i, (fx, fy, _) in enumerate(focuri):
            d = np.hypot(xx - fx, yy - fy) / drum.k
            at = np.clip(1 - (d - TORTA["inauntru"]) / (TORTA["afara"] - TORTA["inauntru"]), 0, 1)
            A += B * at[..., None] * ra.lin(np.array(TORTA["culoare"], np.float32)) * TORTA["tarie"] * .92
        for i, (fx, fy, _) in enumerate(focuri):
            f, (cx, cy) = flacara(drum.k, t, 5 + i)
            x0, y0 = int(round(fx - cx)), int(round(fy - cy))
            a0, b0, a1, b1 = max(x0, 0), max(y0, 0), min(x0 + f.shape[1], drum.W), min(y0 + f.shape[0], drum.H)
            A[b0:b1, a0:a1] += f[b0 - y0:b1 - y0, a0 - x0:a1 - x0]
    return ra.srgb(A), focuri
