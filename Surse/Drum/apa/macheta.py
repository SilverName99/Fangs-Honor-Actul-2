"""Trecerile, cu oamenii adevarati ai jocului (oasele si pasii lor), lumina si straturile drumului: Surse/Calare/drum.py. Apa e miscata
aici exact ca in cod/Apa.shader. macheta.py cadru <pod|vad> <jos|calare> <moment 1-4> <unde e mijlocul grupului> <timp> <iesire> [ploaie]"""
import sys, json, math
import cv2, numpy as np
from PIL import Image
sys.path.insert(0, "Surse/Calare")
import planse as pl
from drum import Drum, Om, Panza, Torta, liniar, ra
S = "Surse/Drum/apa/straturi"
D = json.load(open(f"{S}/straturi.json"))
VMAX, T = D["vmax"], 1.2
MIJ = -5.4                                     # unde sta mijlocul grupului pe ecran
_n = np.random.default_rng(5)
def zgomot(w=512, h=256):
    o = np.zeros((h, w), np.float32)
    for sx, sy, a in ((9, 2.0, 1), (22, 4, .8), (4, 1.2, .5)):
        r = cv2.GaussianBlur(np.tile(_n.normal(size=(h, w)).astype(np.float32), (3, 3)), (0, 0), sigmaX=sx, sigmaY=sy)[h:2*h, w:2*w]; o += a * r / r.std()
    o = o.argsort(axis=None).argsort().reshape(h, w) / (h * w - 1)      # intins egal: 0..1
    return o.astype(np.float32)
ZG = zgomot()
ss = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
def esant(im, x, y, rep=False): return cv2.remap(im, x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR, borderMode=cv2.BORDER_WRAP if rep else cv2.BORDER_REPLICATE)
frac = lambda x: x - np.floor(x)

class Strat:
    def __init__(self, nume, drum, cul):
        d = D[nume]; self.d, self.k = d, drum.k
        a = np.array(Image.open(f"{S}/{nume}.png")).astype(np.float32) / 255
        w, h = round(d["lat"] * drum.k), round(d["inalt"] * drum.k)
        a = liniar(a); self.a = cv2.resize(a, (w, h), interpolation=cv2.INTER_AREA); self.a[..., :3] *= cul
        self.c = None
        try: c = np.array(Image.open(f"{S}/{nume}_curs.png")).astype(np.float32) / 255
        except FileNotFoundError: return
        c = cv2.resize(c, (w, h), interpolation=cv2.INTER_LINEAR); self.v = (c[..., :2] - .5) * 2 * VMAX; self.m = c[..., 2]
        self.X, self.Y = np.meshgrid(np.arange(w, dtype=np.float32), np.arange(h, dtype=np.float32))
    def la(self, t, luciu=.16, ploaie=0.0, cer=(1, 1, 1)):
        """stratul la timpul t, cu apa curgand"""
        if self.c is None and not hasattr(self, "m"): return self.a
        k, a = self.k, self.a
        x_, y_ = self.X / k, self.Y / k; dep = .5 + .25 * np.sin(x_ * .7 + np.sin(y_ * .5)) + .25 * np.sin(y_ * .9 - x_ * .3 + 2)   # nu tot raul deodata
        out = 0; lum = 0
        for j, off in ((0, 0.0), (1, .5)):
            f = frac(t / T + dep * .3 + off); w = 1 - np.abs(2 * f - 1)
            dx, dy = self.v[..., 0] * T * (f - .5) * k, -self.v[..., 1] * T * (f - .5) * k
            x, y = self.X - dx, self.Y - dy
            m = esant(self.m, x, y); c = esant(a, x, y); m = m * (m > .5)
            out = out + w[..., None] * (a * (1 - m[..., None]) + c * m[..., None])
            zx, zy = (self.X - dx * 1.6) / k * 30 + 190 * j, (self.Y - dy * 1.6) / k * 58 + 90 * j
            lum = lum + w * esant(ZG, zx, zy, True)
        val = ss(.62, .95, lum) - .55 * ss(.4, .1, lum)
        c = out[..., :3] * (1 + .22 * val[..., None]) + a[..., 3:4] * np.array(cer) * (luciu * ss(.74, 1, lum))[..., None]
        if ploaie > 0:
            cx, cy = self.X / k / .8, self.Y / k / .36; ix, iy = np.floor(cx), np.floor(cy)
            h = frac(np.sin(ix * 127.1 + iy * 311.7) * 43758.5453); f = frac(t * 1.3 + h); fel = np.floor(t * 1.3 + h)
            ox, oy = .3 + .4 * frac(h * 57 + fel * .37), .3 + .4 * frac(h * 91 + fel * .71)
            r = np.hypot((cx - ix - ox), (cy - iy - oy)); inel = np.exp(-((r - f * .34) / .045) ** 2) * (1 - f) * (frac(h * 13 + fel * .53) < ploaie)
            c = c + a[..., 3:4] * np.array(cer) * (inel * .2)[..., None]
        m = self.m[..., None]
        return np.dstack([a[..., :3] * (1 - m) + c * m, a[..., 3]])

def adancime(x): return 1.7 * float(ss(-14.8, -8.2, x) * (1 - ss(7.4, 14.0, x)))
def ridica(x): return D["cocoasa"]["inalt"] * math.cos(math.pi * max(-1, min(1, x / D["cocoasa"]["jumatate"])) / 2) ** 2

def inel_fata(k, t, faza, spate, lat=.35):
    """cercul din jurul piciorului: jumatatea din spate (sub om) si cea din fata, cu urma apei la vale"""
    w, h = int((2.6 + 2 * lat) * k), int(2.2 * k); X, Y = np.meshgrid((np.arange(w) - w / 2) / k, (np.arange(h) - .7 * k) / k)
    o = 0
    for i in (0, .5):
        f = frac(t * .8 + faza + i); a, b = lat + .12 + .55 * f, .10 + .2 * f; r = np.hypot(X / a, Y / b); o = o + np.exp(-((r - 1) * b / .035) ** 2) * (1 - f) ** 1.3 * min(1, f * 5) * (.45 + .55 * np.sin(np.arctan2(Y / b, X / a) * 3 + faza * 20 + i * 9 + t))
    o = o * (Y < 0.02 if spate else Y >= -.02)
    if not spate:
        for s in (-1, 1): o = o + .55 * np.exp(-((X * s - lat - .05 - .30 * np.maximum(Y, 0) - .03 * np.sin(Y * 9 - t * 8 + s)) / (.035 + .05 * np.maximum(Y, 0))) ** 2) * ss(-.02, .12, Y) * (1 - ss(.1, .95, Y)) * (.55 + .45 * np.sin(Y * 11 - t * 9 + faza * 6 + s))
    return np.clip(o, 0, 1).astype(np.float32)

def cadru(ce, cum, moment, X, t, ploaie=0.0, torte=True, drum=None, cal_unghi=True):
    """X: mijlocul grupului fata de mijlocul trecerii"""
    d = drum or Drum("campie" if ce == "pod" else "padure", moment)
    cam = X - MIJ                                # camera, fata de mijlocul trecerii (= 0 in lume)
    p = Panza(d.H, d.W)
    if not hasattr(d, "_str"):
        import drum as dr
        m = [x.strip() for x in ra.read_moments(dr.specul(dr.SCENE["campie" if ce == "pod" else "padure"])["moments"][0])[moment - 1].split("|")]
        c = [ra.lin(ra.colour(q)) for q in m[3].split()]
        d._str = {n: Strat(n, d, c[2] if n == "pod_rau" else c[3]) for n in (("pod_rau", "pod_tablier", "pod_fata") if ce == "pod" else ("vad",))}
    L = 100.0                                    # drumul de dinainte: straturile merg cu camera ca in joc
    def straturi(cond):
        tot = d.straturi; d.straturi = [s for s in tot if cond(s[0])]
        d.picteaza(p, True, cam + L); d.picteaza(p, False, cam + L); d.straturi = tot
    def pune(n, a=None, forfecare=False, unde="aproape"):
        s = d._str[n]; a = s.la(t, ploaie=ploaie, luciu=LUCIU[moment]) if a is None else a
        x, y = d.pe_ecran(s.d["x"] - s.d["lat"] / 2 - cam, s.d["jos"] + s.d["inalt"])
        if forfecare:                            # malurile departate raman in urma: 0 la parapet, 0,55 (ca mijlocul) sus
            h = a.shape[0]; f = lambda r: (s.d["jos"] + s.d["inalt"] - r / d.k - 2.5) / (9.5 - 2.5) * .55 * cam * d.k
            M = np.array([[1, (f(h) - f(0)) / h, f(0) - min(f(0), f(h))], [0, 1, 0]], np.float32); W2 = a.shape[1] + int(abs(f(h) - f(0))) + 2
            a = cv2.warpAffine(a, M, (W2, h), flags=cv2.INTER_LINEAR); x += min(f(0), f(h))
        p.pune(a, x, y, unde)
    straturi(lambda o: o <= -30)
    if ce == "pod": pune("pod_rau", forfecare=True, unde="departe")
    straturi(lambda o: o == -20)
    if ce == "pod": pune("pod_tablier")
    else: apa = d._str["vad"].la(t, ploaie=ploaie, luciu=LUCIU[moment]); pune("vad", apa)
    if cum == "calare": oam = [pl.om(n, x, y, torta=n == "zimbrac", faza=f) for n, x, y, f in (("cal", -4.54, .55, .62), ("zimbrac", 4.54, -.29, 0))]
    else:
        m = pl.mergatorii(True); loc = {"Vale": (.472, -.173), "Elian": (-3.481, .873), "Finn": (-6.48, -.348)}; mj = sum(v[0] for v in loc.values()) / 3
        oam = [Om(m[n][0], m[n][1], m[n][2], x + 3.0, y, .23 * i, m[n][3] * (1 - .025 * y), None) for i, (n, (x, y)) in enumerate(loc.items())]
    lumini = []; viteza = 2.254
    for o in sorted(oam, key=lambda q: -q.y):
        lume = X + o.x; y0 = o.y; unghi = 0
        if ce == "pod": o.y = y0 + ridica(lume); unghi = math.atan((ridica(lume + 1.6) - ridica(lume - 1.6)) / 3.2) if cum == "calare" else 0
        else: ad = adancime(lume); o.y = y0 - ad
        o.x = lume - cam
        o.pregateste(d); poza = o.poza(t); arde = torte and d.torte > 0 and o.torta is not None
        if arde: tinut = o.poza(t); poza.scale[o.torta.os] = np.ones(2) * .001
        a = o.dr.draw(poza, o.box); a[..., :3] = ra.lin(a[..., :3] / np.maximum(a[..., 3:4], 1e-6)) * a[..., 3:4]
        ex, ey = o.ecran(d, (o.box[0], o.rig.H - o.box[1]))
        # umbra
        U = np.zeros((int(1.4 * d.k), int((9.5 if cum == "calare" else 3.4) * d.k), 4), np.float32); hh, ww = U.shape[:2]
        U[..., 3] = .42 * np.clip(1.15 - np.hypot(*np.meshgrid(np.linspace(-1, 1, ww), np.linspace(-1, 1, hh))) , 0, 1) * (1 if ce == "pod" else max(0, 1 - ad / .5))
        ux, uy = d.pe_ecran(o.x, o.y + .05); p.pune(U, ux - ww / 2, uy - hh / 2)
        if ce == "vad" and ad > .02:             # genunchii / fluierele: unde taie apa fiecare picior
            wm = o.dr.world(poza) if hasattr(o.dr, "world") else None
            lin = d.pe_ecran(0, y0)[1]; r = int(round(lin - ey)); rand = a[max(0, r - 1):r + 2, :, 3].mean(0) > .5 if 0 < r < a.shape[0] - 1 else np.zeros(a.shape[1], bool)
            m2 = np.diff(np.r_[0, rand.astype(int), 0]); buc = [((i + j) / 2, j - i) for i, j in zip(np.where(m2 == 1)[0], np.where(m2 == -1)[0]) if j - i > 4]
            for i, (xm, lt) in enumerate(buc):
                q = inel_fata(d.k, t, i * .37 + y0, True, min(1.3, lt / 2 / d.k)) * .5; e = np.dstack([np.repeat(q[..., None], 3, 2) * .8, q]); p.pune(e, ex + xm - e.shape[1] / 2, lin - .7 * d.k)
        if unghi:                                # animalul se inclina cu podul
            hA, wA = a.shape[:2]; fx, fy = d.pe_ecran(o.x, o.y); M = cv2.getRotationMatrix2D((fx - round(ex), fy - round(ey)), math.degrees(unghi), 1); a = cv2.warpAffine(a, M, (wA, hA), flags=cv2.INTER_LINEAR)
        p.pune(a, ex, ey)
        if arde: lumini.append((o.torta, o.torta.deseneaza(p, o, d, t, tinut)))
        if ce == "vad" and ad > .02:
            s = d._str["vad"]; sx, sy = d.pe_ecran(s.d["x"] - s.d["lat"] / 2 - cam, s.d["jos"] + s.d["inalt"]); sx, sy = int(round(sx)), int(round(sy))
            x0 = int(max(0, d.pe_ecran(o.x - (5.2 if cum == "calare" else 2.2), 0)[0] - sx)); x1 = int(min(apa.shape[1], d.pe_ecran(o.x + (5.2 if cum == "calare" else 2.2), 0)[0] - sx)); r0 = int(round(d.pe_ecran(0, y0)[1])) - sy; r1 = min(apa.shape[0], r0 + int((ad + .7) * d.k))
            if x1 > x0 + 4:
                pt = apa[r0 - 4:r1, x0:x1].copy(); hh, ww = pt.shape[:2]; yy = (np.arange(hh) - 4)[:, None] / d.k; xx = np.arange(ww)[None] / d.k
                val = .035 * np.sin((xx + x0 / d.k) * 5 - t * 5) + .02 * np.sin((xx + x0 / d.k) * 11 + t * 7)
                al = ss(-.02, .03, yy - val) * (.44 + .42 * ss(0, 1.5, yy)) * ss(0, .5, xx) * ss(0, .5, ww / d.k - xx) * (1 - ss(ad + .3, ad + .68, yy)) * s.m[r0 - 4:r1, x0:x1]
                p.pune(pt * al[..., None], sx + x0, sy + r0 - 4)
            for i, (xm, lt) in enumerate(buc):
                q = inel_fata(d.k, t, i * .37 + y0, False, min(1.3, lt / 2 / d.k)) * .55; e = np.dstack([np.repeat(q[..., None], 3, 2) * .8, q]); p.pune(e, ex + xm - e.shape[1] / 2, lin - .7 * d.k)
    straturi(lambda o: o > 0)
    if ce == "pod": pune("pod_fata")
    else:
        s = d._str["vad"]; a = apa.copy(); y = s.d["jos"] + s.d["inalt"] - np.arange(a.shape[0]) / d.k; a *= (1 - ss(-1.7, -1.0, y))[:, None, None].astype(np.float32); pune("vad", a)
    ap = np.broadcast_to(d.light, p.aproape.shape)
    for tt, u in lumini: ap = ap + tt.lumina(d, u)
    return ra.srgb(p.departe * d.light + p.aproape * ap + p.foc)
LUCIU = {1: .15, 2: .16, 3: .14, 4: .10}
if __name__ == "__main__":
    a = sys.argv; im = cadru(a[2], a[3], int(a[4]), float(a[5]), float(a[6]), float(a[8]) if len(a) > 8 else 0.0); pl.imagine(im).save(a[7])
