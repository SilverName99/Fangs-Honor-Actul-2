"""The riding animals on bones: meshes with painted weights, a walk of four beats and a rest, for Unity and for the proofs.

The walkers of the road have two legs and AnimBuilder.WalkContact walks them; an animal has four, each of three pieces below the
body (forearm or shank, cannon, hoof) that hang from a shoulder blade or a thigh inside it. So its two loops are worked out here,
key by key, and written as plain numbers (X_mers_curbe.txt, X_odihna_curbe.txt): unity/CurbeBuilder.cs only copies them into a clip,
and what the proofs show is what Unity gets.

    from calare import Animal            (zimbrac.py and cal.py describe the two animals; construieste.py runs everything)

Angles are degrees, + = counter-clockwise; points are canvas pixels, y down in the descriptions, y up inside.
"""
import json
import math
import os
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(AICI, "..", "..", "Tools", "rig"))
import rig_anim as ra   # noqa: E402

VITEZA = 2.254          # the group's speed on the road, units per second (FundalBuilder's group=, TestMers.viteza)


def neted(x):
    x = np.clip(x, 0, 1)
    return x * x * (3 - 2 * x)


def rot(deg):
    a = math.radians(deg)
    return np.array([[math.cos(a), -math.sin(a)], [math.sin(a), math.cos(a)]])


def unghi(v):
    return math.degrees(math.atan2(v[1], v[0]))


def delta(a, b):
    d = (b - a) % 360
    return d - 360 if d > 180 else d


def doua_cercuri(a, ra_, b, rb, parte):
    """The point at ra_ from a and rb from b, on the left (+1) or on the right (-1) of the way from a to b."""
    d = np.linalg.norm(b - a)
    d = min(max(d, abs(ra_ - rb) + 1e-3), ra_ + rb - 1e-3)
    e = (b - a) / max(np.linalg.norm(b - a), 1e-6)
    x = (ra_ * ra_ - rb * rb + d * d) / (2 * d)
    y = math.sqrt(max(ra_ * ra_ - x * x, 0))
    return a + e * x + np.array([-e[1], e[0]]) * y * parte


def periodic(chei, u):
    """A smooth periodic curve through (moment, value) keys (Catmull-Rom by time)."""
    k = sorted(chei)
    t = np.array([a for a, _ in k] + [k[0][0] + 1])
    v = np.array([b for _, b in k] + [k[0][1]])
    n = len(k)
    m = np.zeros(n + 1)
    for i in range(n):
        dt0 = (t[i] - t[i - 1]) if i > 0 else (t[0] + 1 - t[n - 1])
        dv0 = v[i] - (v[i - 1] if i > 0 else v[n - 1])
        dt1, dv1 = t[i + 1] - t[i], v[i + 1] - v[i]
        a, b = dv0 / dt0, dv1 / dt1
        m[i] = 0 if a * b <= 0 else 2 * a * b / (a + b)      # monotone: no overshoot between keys
    m[n] = m[0]
    u = np.asarray(u, float)
    x = (u - t[0]) % 1 + t[0]
    i = np.clip(np.searchsorted(t, x, side="right") - 1, 0, n - 1)
    h = t[i + 1] - t[i]
    s = (x - t[i]) / h
    s2, s3 = s * s, s * s * s
    return (2 * s3 - 3 * s2 + 1) * v[i] + (s3 - 2 * s2 + s) * h * m[i] + (3 * s2 - 2 * s3) * v[i + 1] + (s3 - s2) * h * m[i + 1]


class Animal:
    """What zimbrac.py and cal.py fill in: bones, areas, legs, riders; here is what is done with them."""

    def __init__(self, nume, ppu, oase, bucati_dir, celula=26):
        self.nume, self.ppu, self.dir, self.celula = nume, ppu, bucati_dir, celula
        self.meta = json.load(open(os.path.join(bucati_dir, "pieces.json"), encoding="utf-8"))
        self.W, self.H = self.meta["canvas"]
        self.oase = {}
        for n, (parinte, cap, coada) in oase.items():
            self.oase[n] = (parinte, np.array([cap[0], self.H - cap[1]], float), np.array([coada[0], self.H - coada[1]], float))
        self.rest_ang = {n: unghi(t - h) for n, (_, h, t) in self.oase.items()}
        self.greutati = {}       # piece -> function(x, y down) -> {bone: weight array}
        self.triunghiuri = 0

    # ---------------------------------------------------------------- bones
    def cap(self, n):
        return self.oase[n][1].copy()

    def coada(self, n):
        return self.oase[n][2].copy()

    def lungime(self, n):
        return float(np.linalg.norm(self.oase[n][2] - self.oase[n][1]))

    def stramosi(self, n):
        out = []
        while n:
            out.append(n)
            n = self.oase[n][0]
        return out[::-1]

    # ---------------------------------------------------------------- meshes and weights
    def zone(self, baza, zone, x, y):
        """Weights painted as in Surse/Fiare/oase.py: a base bone, then areas over it, each with a soft edge."""
        w = {baza: np.ones(len(x))}
        for os_, pol, pana, cat in zone:
            p = np.array(pol, np.float32).reshape(-1, 1, 2)
            d = np.array([cv2.pointPolygonTest(p, (float(a), float(b)), True) for a, b in zip(x, y)])
            m = neted((d + pana) / (2 * pana)) * cat
            for k in w:
                w[k] = w[k] * (1 - m)
            w[os_] = w.get(os_, 0) + m
        return w

    def lant(self, x, y, oase, raze):
        """Weights along a limb: one bone after another, the joint's band across the bisector of the two bones."""
        Y = self.H - y
        rest = np.ones(len(x))
        w = {}
        for i, n in enumerate(oase):
            if i + 1 < len(oase):
                m = oase[i + 1]
                h = self.cap(m)
                a = (self.coada(n) - self.cap(n)) / self.lungime(n)
                b = (self.coada(m) - self.cap(m)) / self.lungime(m)
                e = a + b
                e /= np.linalg.norm(e)
                s = (x - h[0]) * e[0] + (Y - h[1]) * e[1]
                t = neted((s + raze[i]) / (2 * raze[i]))
                w[n] = rest * (1 - t)
                rest = rest * t
            else:
                w[n] = rest
        return w

    def scrie_rig(self, iesire):
        r = [f"C,{self.W},{self.H}"]
        for n, (p, h, t) in self.oase.items():
            r.append(f"B,{n},{p or ''},{h[0]:g},{self.H - h[1]:g},{t[0]:g},{self.H - t[1]:g}")
        for p in self.meta["pieces"]:
            r.append(f"L,{p['name']},{self.greutati[p['name']][1]},{p['left']},{p['top']},{p['right']},{p['bottom']}")
        info = []
        for p in self.meta["pieces"]:
            f, _, cel = self.greutati[p["name"]]
            img = np.array(Image.open(os.path.join(self.dir, p["name"] + ".png")).convert("RGBA"))
            h, w = img.shape[:2]
            c = cel or self.celula
            xs, ys = list(range(0, w, c)) + [w], list(range(0, h, c)) + [h]
            if len(xs) > 2 and xs[-1] - xs[-2] < c * .3:
                xs.pop(-2)
            if len(ys) > 2 and ys[-1] - ys[-2] < c * .3:
                ys.pop(-2)
            plin = [(i, j) for j in range(len(ys) - 1) for i in range(len(xs) - 1) if (img[ys[j]:ys[j + 1], xs[i]:xs[i + 1], 3] > 6).any()]
            nr = {}
            for i, j in plin:
                for g in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)):
                    nr.setdefault(g, len(nr))
            gx = np.array([xs[i] for i, _ in nr], float)
            gy = np.array([ys[j] for _, j in nr], float)
            g = f(p["left"] + gx, p["top"] + gy)
            folosite = [n for n in g if np.max(g[n]) > 1e-4]
            lista = []
            comun = None
            for n in folosite:                       # with the bones between them, so that the piece has one root
                s = self.stramosi(n)
                comun = s if comun is None else [a for a, b in zip(comun, s) if a == b]
            for n in self.oase:                      # parents first, as in the skeleton
                if any(n in self.stramosi(m)[len(comun) - 1:] for m in folosite):
                    lista.append(n)
            W = np.stack([g[n] if n in g else np.zeros(len(gx)) for n in lista], 1)
            W = np.clip(W, 0, None)
            r.append(f"P,{p['name']},{'|'.join(lista)}")
            for k in range(len(gx)):
                o = np.argsort(-W[k], kind="stable")[:4]
                v = W[k][o] / W[k][o].sum()
                v = [round(float(a), 4) for a in v]
                v[0] = round(1 - sum(v[1:]), 4)
                v += [0.0] * (4 - len(v))
                o = [int(b) if a else 0 for b, a in zip(o, v)] + [0] * (4 - len(o))
                r.append(f"V,{int(gx[k])},{int(h - gy[k])}," + ",".join(f"{b},{a:.4f}" for b, a in zip(o, v)))
            margini = {}
            for i, j in plin:
                a, b, d, e = nr[(i, j)], nr[(i + 1, j)], nr[(i + 1, j + 1)], nr[(i, j + 1)]
                r += [f"T,{a},{b},{d}", f"T,{a},{d},{e}"]
                for m in ((a, b), (b, d), (d, e), (e, a)):
                    m = (min(m), max(m))
                    margini[m] = margini.get(m, 0) + 1
            r += [f"E,{a},{b}" for (a, b), n in margini.items() if n == 1]
            info.append(f"{p['name']}: {len(nr)} points, {len(lista)} bones")
            self.triunghiuri += 2 * len(plin)
        open(iesire, "w", newline="\n", encoding="utf-8").write("\n".join(r) + "\n")
        return info


class Poza:
    """A pose under construction: world angle, place and stretch of each bone; what is not set follows its parent."""

    def __init__(self, a):
        self.a = a
        self.rot = {}       # bone -> degrees added to its angle against its parent
        self.pos = {}       # bone -> its head's shift in its parent's frame at rest (pixels, y up)
        self.scale = {}     # bone -> (along, across)

    def lume(self, n):
        """World transform (2x2, place) of a bone, as Unity composes it."""
        p, h, _ = self.a.oase[n]
        ang = self.a.rest_ang[n]
        if p is None:
            R0, h0 = np.eye(2), np.zeros(2)
            loc, la = h, ang
        else:
            R0, h0 = self.lume(p)
            loc = rot(-self.a.rest_ang[p]) @ (h - self.a.oase[p][1])
            la = ang - self.a.rest_ang[p]
        loc = loc + self.pos.get(n, np.zeros(2))
        s = np.array(self.scale.get(n, (1, 1)), float)
        return R0 @ (rot(la + self.rot.get(n, 0)) * s), h0 + R0 @ loc

    def loc(self, n, punct=None):
        """Where the bone's head is now, or a point of the drawing (y up) that hangs on it."""
        R, h = self.lume(n)
        if punct is None:
            return h
        return h + R @ (rot(-self.a.rest_ang[n]) @ (np.asarray(punct, float) - self.a.oase[n][1]))

    def directie(self, n):
        R, _ = self.lume(n)
        return unghi(R @ np.array([1.0, 0]))

    def indreapta(self, n, tinta, intinde=False):
        """Turns the bone so that it points at a place; with intinde, also stretches it to reach it."""
        h = self.loc(n)
        v = tinta - h
        self.rot[n] = self.rot.get(n, 0) + delta(self.directie(n), unghi(v))
        if intinde:
            p = self.a.oase[n][0]
            k = np.linalg.norm(v) / self.a.lungime(n)
            self.scale[n] = (k, 1.0)
        return self

    def unghi_lume(self, n, grade):
        """Turns the bone so that it stands as in the drawing plus that many degrees, whatever its parents do."""
        self.rot[n] = self.rot.get(n, 0) + delta(self.directie(n), self.a.rest_ang[n] + grade)


def pante(v):
    """Tangents of a loop's keys (per key step): half the way from the key before to the one after, across the seam too, so
    that nothing stops for a moment at the start of each round. CurbeBuilder.cs gives the clip the same ones."""
    v = np.asarray(v, float)
    m = np.empty(len(v))
    m[1:-1] = (v[2:] - v[:-2]) / 2
    m[0] = m[-1] = ((v[1] - v[0]) + (v[-1] - v[-2])) / 2
    return m


class ClipLin(ra.Clip):
    """A clip with the tangents of pante()."""

    def pose(self, rig, t):
        p = ra.Pose(rig)
        x = (t / self.T) % 1.0 * self.keys
        k = min(int(x), self.keys - 1)
        s = x - k
        s2, s3 = s * s, s * s * s
        h = (2 * s3 - 3 * s2 + 1, s3 - 2 * s2 + s, 3 * s2 - 2 * s3, s3 - s2)
        if not hasattr(self, "_m"):
            self._m = {id(v): pante(v) for d in (self.rot,) for v in d.values()}
            self._m.update({id(v): pante(v) for d in (self.scale, self.pos) for q in d.values() for v in q})

        def f(v):
            m = self._m[id(v)]
            return h[0] * v[k] + h[1] * m[k] + h[2] * v[k + 1] + h[3] * m[k + 1]
        for n, v in self.rot.items():
            p.ang[n] = f(v)
        for n, (a, b) in self.scale.items():
            p.scale[n] = np.array([f(a), f(b)])
        for n, (a, b) in self.pos.items():
            p.pos[n] = np.array([f(a), f(b)])
        return p


class Curbe:
    """The keys of a loop: for each bone its added degrees, its shift and its stretch at every key (the last = the first)."""

    def __init__(self, a, secunde, chei):
        self.a, self.T, self.n = a, secunde, chei
        self.rot, self.pos, self.scale = {}, {}, {}

    def pune(self, k, poza):
        for d, sursa, zero in ((self.rot, poza.rot, 0.0), (self.pos, poza.pos, np.zeros(2)), (self.scale, poza.scale, np.ones(2))):
            for n, v in sursa.items():
                if n not in d:
                    d[n] = [zero] * (self.n + 1)
                d[n][k] = np.asarray(v, float) if not np.isscalar(v) else float(v)

    def inchide(self):
        for d in (self.rot, self.pos, self.scale):
            for n in d:
                d[n][self.n] = d[n][0]
        for n, v in self.rot.items():          # no jump of a whole turn between two keys
            for k in range(1, self.n + 1):
                while v[k] - v[k - 1] > 180:
                    v[k] -= 360
                while v[k] - v[k - 1] < -180:
                    v[k] += 360
        return self

    def clip(self, rig):
        """The same loop for the proofs' renderer (Tools/rig/rig_anim.py)."""
        c = ClipLin(self.T, self.n)
        c.ppu = self.a.ppu
        for n, v in self.rot.items():
            c.rot[n] = np.array([rig.rest[n][1] + x for x in v])
        for n, v in self.scale.items():
            v = np.array(v)
            c.scale[n] = (v[:, 0], v[:, 1])
        for n, v in self.pos.items():
            v = np.array(v)
            c.pos[n] = (rig.rest[n][0][0] + v[:, 0], rig.rest[n][0][1] + v[:, 1])
        c.speed, c.sign, c.ground = getattr(self, "viteza", 0.0), 1.0, getattr(self, "sol", None)
        return c

    def scrie(self, cale, psb, clip, antet, picioare=(), stau=()):
        """The file for unity/CurbeBuilder.cs. picioare: the legs, for its Check; stau: in a rest, which of them never leave the ground."""
        def nr(v):
            s = f"{v:.3f}".rstrip("0").rstrip(".")
            return "0" if s in ("-0", "") else s
        r = [f"# {x}" for x in antet]
        r += [f"psb={psb}", f"clip={clip}", f"ppu={self.a.ppu:g}", f"seconds={self.T:g}", f"keys={self.n}"]
        for n, v in self.rot.items():
            r.append(f"rot={n}|" + " ".join(nr(x) for x in v))
        for n, v in self.pos.items():
            r.append(f"pos={n}|" + " ".join(nr(x[0]) + "," + nr(x[1]) for x in v))
        for n, v in self.scale.items():
            r.append(f"scale={n}|" + " ".join(f"{x[0]:.4f},{x[1]:.4f}" for x in v))
        mers = getattr(self, "beta", None)
        r.append(f"speed={VITEZA if mers else 0:g}")
        for i, p in enumerate(picioare):
            if mers or i in stau:
                talpa = [p.varf, p.calcai] + p.talpa[2:]
                r.append(f"leg={p.cop}|{(p.faza % 1.0 if mers else 0):g}|{(mers or 1):g}|" + " ".join(f"{q[0]:g}:{self.a.H - q[1]:g}" for q in talpa))
        open(cale, "w", newline="\n", encoding="utf-8").write("\n".join(r) + "\n")
        return len(self.rot) + len(self.pos) + len(self.scale)


# ---------------------------------------------------------------- the walk

def _aseaza(poza, n, tinta):
    """Moves the bone's head to a place (its shift in its parent's frame)."""
    p = poza.a.oase[n][0]
    R0, _ = poza.lume(p)
    poza.pos[n] = poza.pos.get(n, np.zeros(2)) + np.linalg.inv(R0) @ (tinta - poza.loc(n))


class Picior:
    """One leg: its bones, its hoof on the ground, when it lands and how it swings.

    oase    (thigh or shoulder blade, forearm or shank, cannon, hoof)
    fel     "fata" (the knee folds forward) or "spate" (the hock points back)
    faza    when in the loop it lands (0..1)
    calcai, varf   the hoof's heel and its foremost tip on the ground, in the drawing (y down); talpa: other points of the sole
    mijloc  how far in front of its drawn place the middle of its ground is (pixels)
    linie   its own line on the ground (pixels above the drawn one: the far feet stand a little higher)
    ridica  how high the toe is carried; desprinde, varf_jos: the hoof's angle as it leaves and at its steepest
    """

    def __init__(self, a, oase, fel, faza, calcai, varf, talpa=(), mijloc=0.0, linie=0.0, ridica=30.0, desprinde=22.0, varf_jos=48.0, cot=.45,
                 indoaie=.0, umar_sus=10.0, balans=1.0):
        self.a, self.oase, self.fel, self.faza = a, oase, fel, faza
        self.sus, self.mij, self.jos, self.cop = oase
        self.calcai, self.varf = (np.array([p[0], a.H - p[1]], float) for p in (calcai, varf))
        self.talpa = [self.calcai, self.varf] + [np.array([p[0], a.H - p[1]], float) for p in talpa]
        self.sol = min(q[1] for q in self.talpa)
        self.mijloc, self.linie, self.ridica = mijloc, linie, ridica
        self.desprinde, self.varf_jos, self.cot, self.indoaie, self.umar_sus = desprinde, varf_jos, cot, indoaie, umar_sus
        self.F0 = a.cap(self.cop)
        self.l1 = float(np.linalg.norm(a.cap(self.jos) - a.cap(self.mij)))
        self.l2 = float(np.linalg.norm(self.F0 - a.cap(self.jos)))
        self.M0 = a.cap(self.mij)                          # the elbow or the stifle
        self.lu = float(np.linalg.norm(self.M0 - a.cap(self.sus)))
        self.D0 = float(np.linalg.norm(self.F0 - self.M0))
        self.balans = balans

    def copita(self, theta, x_varf, y_varf):
        """The fetlock for a hoof turned by theta with its toe there; no point of the sole goes under the ground."""
        R = rot(theta)
        varf = np.array([x_varf, y_varf])
        jos = min((varf + R @ (q - self.varf))[1] for q in self.talpa) - (self.sol + self.linie)
        if jos < 0:
            varf = varf + np.array([0, -jos])
        return varf + R @ (self.F0 - self.varf), varf

    def drum(self, u, S, beta):
        """Toe (x, y up) and the hoof's angle at the moment u of this leg's own loop (0: it lands, beta: it leaves)."""
        x0 = self.varf[0] + self.mijloc
        g = self.varf[1] + self.linie
        t = [(0.0, 3.0), (.05, 0.0), (beta - .13, 0.0), (beta, -self.desprinde), (beta + (1 - beta) * .24, -self.varf_jos),
             (beta + (1 - beta) * .58, -self.varf_jos * .42), (beta + (1 - beta) * .86, 6.0)]
        th = float(periodic(t, u))
        if u < beta:
            return x0 + S / 2 - S * u / beta, g, th
        w = (u - beta) / (1 - beta)
        m = (1 - beta) / beta
        h = 3 * w * w - 2 * w ** 3 - m * (2 * w ** 3 - 3 * w * w + w)
        # up soon after it leaves, then low over the ground, down gently
        up = neted(np.array(w / .34))[()] if w < .34 else 1 - neted(np.array((w - .34) / .66))[()] ** .85
        return x0 - S / 2 + S * h, g + self.ridica * float(up), th


def mers(a, secunde, chei, beta, picioare, trup, extra, fixe=()):
    """The loop of a walk: a = Animal; trup = dict with the body's motion; extra(phi, poza, stare) adds the rest (head, tail,
    riders). Returns the curves, with what the proof needs (speed, ground, the hooves' track)."""
    v = VITEZA * a.ppu
    S = v * secunde * beta
    c = Curbe(a, secunde, chei)
    c.viteza, c.sol = v, min(p.sol for p in picioare)
    urma = {p.cop: [] for p in picioare}
    raport = {"intins": 0.0, "indoit": {p.jos: [999, -999] for p in picioare}}
    for k in range(chei):
        phi = k / chei
        z = Poza(a)
        r = trup["os"]
        y, grade, x = trup["miscare"](phi)
        z.pos[r] = np.array([x, y])
        z.rot[r] = grade
        for p in picioare:
            u = (phi - p.faza) % 1.0
            xt, yt, th = p.drum(u, S, beta)
            F, varf = p.copita(th, xt, yt)
            w = max(0.0, (u - beta) / (1 - beta))
            if p.fel == "spate":
                H = z.loc(p.sus)
                # the hock gives a little under the weight, opens as it pushes, folds in the air
                stand = p.D0 * (1 + float(periodic([(0, .012), (.18, -.012), (beta * .62, .0), (beta, .02)], min(u, beta)))) if u <= beta else 0
                if u > beta:
                    plec, vin = p.D0 * 1.02, p.D0 * 1.012
                    f = math.sin(math.pi * neted(np.array(w))[()] ** .8) if w < 1 else 0
                    stand = plec + (vin - plec) * w - p.D0 * p.indoaie * f
                D = min(stand, p.l1 + p.l2 - 2)
                raport["intins"] = max(raport["intins"], np.linalg.norm(F - H) / (p.lu + D))
                M = doua_cercuri(H, p.lu, F, D, +1)
                J = doua_cercuri(M, p.l1, F, p.l2, -1)
                z.indreapta(p.sus, M)
            else:
                # the elbow goes along with the hoof, less; it is as high as the straight leg holds it while the hoof is down
                def cot(uu):
                    q, yq, tq = p.drum(uu % 1.0, S, beta)
                    Fq, _ = p.copita(tq, q, yq)
                    ex = p.M0[0] + p.mijloc * .8 + p.cot * (q - p.varf[0] - p.mijloc)
                    return ex, Fq
                if u <= beta:
                    ex, Fq = cot(u)
                    ey = Fq[1] + math.sqrt(max(p.D0 ** 2 - (ex - Fq[0]) ** 2, 1))
                else:
                    e0, F0 = cot(beta)
                    e1, F1 = cot(0.0)
                    y0 = F0[1] + math.sqrt(max(p.D0 ** 2 - (e0 - F0[0]) ** 2, 1))
                    y1 = F1[1] + math.sqrt(max(p.D0 ** 2 - (e1 - F1[0]) ** 2, 1))
                    m_ = (1 - beta) / beta
                    h = 3 * w * w - 2 * w ** 3 - m_ * .6 * (2 * w ** 3 - 3 * w * w + w)
                    h = h + .12 * math.sin(math.pi * w) ** 2       # the elbow leads the hoof
                    ex = e0 + (e1 - e0) * h
                    ey = y0 + (y1 - y0) * w + p.umar_sus * math.sin(math.pi * w) ** 2
                M = np.array([ex, ey])
                D = np.linalg.norm(F - M)
                lim = .996 * (p.l1 + p.l2)
                if D > lim:                                # never pulled out of its joints: the shoulder follows
                    M = F + (M - F) * lim / D
                    D = lim
                raport["intins"] = max(raport["intins"], D / (p.l1 + p.l2))
                J = doua_cercuri(M, p.l1, F, p.l2, +1)
                z.indreapta(p.sus, M)
                _aseaza(z, p.mij, M)
            z.indreapta(p.mij, J)
            z.indreapta(p.jos, F)
            z.unghi_lume(p.cop, th)
            fl = abs(delta(unghi(J - M), unghi(F - J)))
            q = raport["indoit"][p.jos]
            q[0], q[1] = min(q[0], fl), max(q[1], fl)
            urma[p.cop].append((u, float(varf[0]), float(varf[1])))
        extra(phi, z)
        c.pune(k, z)
    c.inchide()
    c.urma, c.raport, c.S, c.beta = urma, raport, S, beta
    return c


def odihna(a, secunde, chei, picioare, stare, extra):
    """The loop of a rest: stare(phi, i) says where the i-th leg's toe is (pixels ahead of its drawn place, pixels above the
    ground) and how its hoof is turned; extra(phi, poza) moves the body, the head, the tail and the riders."""
    c = Curbe(a, secunde, chei)
    c.viteza, c.sol = 0.0, min(p.sol for p in picioare)
    urma = []
    for k in range(chei):
        phi = k / chei
        z = Poza(a)
        extra(phi, z)
        for i, p in enumerate(picioare):
            dx, dy, th = stare(phi, i)
            F, varf = p.copita(th, p.varf[0] + dx, p.varf[1] + p.linie + dy)
            if p.fel == "spate":
                H = z.loc(p.sus)
                D = min(p.D0 * .995, p.l1 + p.l2 - 2)
                M = doua_cercuri(H, p.lu, F, D, +1)
                J = doua_cercuri(M, p.l1, F, p.l2, -1)
                z.indreapta(p.sus, M)
            else:
                M = np.array([p.M0[0] + p.cot * dx, 0.0])
                jos = th < -1
                D = p.D0 * (.985 if jos else 1)
                M[1] = F[1] + math.sqrt(max(D ** 2 - (M[0] - F[0]) ** 2, 1))
                J = doua_cercuri(M, p.l1, F, p.l2, +1)
                z.indreapta(p.sus, M)
                _aseaza(z, p.mij, M)
            z.indreapta(p.mij, J)
            z.indreapta(p.jos, F)
            z.unghi_lume(p.cop, th)
        c.pune(k, z)
    return c.inchide()


def aluneca(a, c, picioare, rig, pasi=240):
    """How far a planted hoof slides on the ground once the walk is added, measured on the interpolated clip (pixels)."""
    cl = c.clip(rig)
    out = {}
    for p in picioare:
        xs, ys = [], []
        for i in range(pasi):
            phi = i / pasi
            u = (phi - p.faza) % 1.0
            if .06 < u < c.beta - .14:
                m = cl.pose(rig, phi * c.T).matrix(p.cop) @ rig.bind[p.cop]
                q = m @ np.array([*p.varf, 1.0])
                xs.append(q[0] + c.viteza * u * c.T)
                ys.append(q[1])
        out[p.cop] = (max(xs) - min(xs), max(ys) - min(ys))
    return out
