"""Taie picturile in straturile jocului: podul (raul din spate, tablierul, fata cu arcul) si vadul, plus cursul apei
(R, G = incotro si cat de repede, 0,5 = pe loc; B = unde e apa). Tot in unitati ale scenei: x = 0 mijlocul, y = 0 talpile."""
import cv2, numpy as np, json
from PIL import Image
P, IES = "Surse/Drum/apa/imagini", "Surse/Drum/apa/straturi"
import os; os.makedirs(IES, exist_ok=True)
CX, CY = 26.25, 4.47
def citeste(n): return np.array(Image.open(f"{P}/{n}.png").convert("RGB")).astype(np.float32) / 255
rau, pod, vad = citeste("rau_pod_2"), citeste("pod_4"), citeste("vad_2")
H, W = rau.shape[:2]; K = W / 52.5
XX, YY = np.meshgrid((np.arange(W) + .5) / K - CX, (H - np.arange(H) - .5) / K - CY)
XX, YY = XX.astype(np.float32), YY.astype(np.float32)
ss = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
px = lambda q: np.array([((x + CX) * K, H - (y + CY) * K) for x, y in q])
def neted(q, n=12):                                             # Catmull-Rom printre puncte
    q = np.array(q, float); p = np.vstack([2 * q[0] - q[1], q, 2 * q[-1] - q[-2]]); o = []
    for i in range(1, len(p) - 2):
        for t in np.linspace(0, 1, n, endpoint=False):
            a, b, c, d = p[i - 1:i + 3]; o.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return np.array(o + [q[-1]])
def pol(q, moale=0.0, curb=False):
    m = np.zeros((H, W), np.float32)
    if curb: q = neted(list(q) + [q[0]])
    cv2.fillPoly(m, [np.round(px(q) * 16).astype(np.int32)], 1.0, cv2.LINE_AA, 4)
    return cv2.GaussianBlur(m, (0, 0), moale * K) if moale else m
def elipsa(x, y, a, b, u=0, moale=.04):
    c, s = np.cos(np.radians(u)), np.sin(np.radians(u)); dx, dy = XX - x, YY - y
    r = np.hypot((dx * c + dy * s) / a, (-dx * s + dy * c) / b)
    return 1 - ss(1 - moale / min(a, b), 1 + moale / min(a, b), r)

# ---- cursul: intre firul malului stang si al celui drept, amandoua din spate spre noi
def curs(st, dr, viteza, moale=1.0):
    st, dr = neted(st, 20), neted(dr, 20)
    n = 160; rs = lambda q: np.array([[np.interp(t, np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))] / np.hypot(*np.diff(q, axis=0).T).sum(), q[:, i]) for i in (0, 1)] for t in np.linspace(0, 1, n)])
    st, dr = rs(st), rs(dr); V = np.zeros((H // 4, W // 4, 2), np.float32); G = np.zeros((H // 4, W // 4), np.float32)
    for s in np.linspace(0, 1, 60):
        q = st * (1 - s) + dr * s; d = np.gradient(q, axis=0); d /= np.maximum(np.hypot(*d.T), 1e-6)[:, None]
        d *= np.array([viteza(x, y) for x, y in q])[:, None]
        p = px(q) / 4
        for (x, y), v in zip(p.astype(int), d):
            if 0 <= x < W // 4 and 0 <= y < H // 4: V[y, x] += v; G[y, x] += 1
    o = np.zeros_like(V); g = np.zeros_like(G)
    for si, w in ((moale, 1), (moale * 3, .02), (moale * 9, .0004)):
        o += w * cv2.GaussianBlur(V, (0, 0), si * K / 4); g += w * cv2.GaussianBlur(G, (0, 0), si * K / 4)
    return cv2.resize(o / np.maximum(g, 1e-9)[..., None], (W, H), interpolation=cv2.INTER_LINEAR)

# ---- cocoasa podului: tot ce tine de el se ridica la mijloc; apa de jos ramane pe loc
COCOASA, JUMATATE = .9, 13.5
def ridica(x): return COCOASA * np.cos(np.pi * np.clip(x / JUMATATE, -1, 1) / 2) ** 2
def cocoasa(a):
    # unde era fiecare punct: y' = y + h(x) g(y); g = 1 de la -1.2 in sus, 0 la marginea de jos
    y = YY.copy()
    for _ in range(12): y = YY - ridica(XX) * ss(-4.47, -1.0, y)
    return cv2.remap(a, ((XX + CX) * K - .5).astype(np.float32), (H - (y + CY) * K - .5).astype(np.float32), cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE).clip(0, 1)

def buza(im, y0, y1, x0, x1, semn=1):
    """marginea de sus a lespezilor: drumul cel mai contrastant din banda, de la stanga la dreapta"""
    r0, r1 = int(H - (y1 + CY) * K), int(H - (y0 + CY) * K); c0, c1 = int((x0 + CX) * K), int((x1 + CX) * K)
    g = cv2.GaussianBlur(im.mean(2), (0, 0), 1.2)[r0 - 3:r1 + 3, c0:c1]
    e = (g[5:] - g[:-5])[1:1 + r1 - r0] * semn
    c = -e; d = c.copy()
    for i in range(1, d.shape[1]):
        a = d[:, i - 1]; d[:, i] += np.minimum(a, np.minimum(np.r_[9, a[:-1]], np.r_[a[1:], 9]) + .02)
    j = int(d[:, -1].argmin()); o = []
    for i in range(d.shape[1] - 1, -1, -1):
        o.append((c0 + i, r0 + j))
        if i: 
            a = d[:, i - 1]; k = [q for q in (j - 1, j, j + 1) if 0 <= q < len(a)]; j = min(k, key=lambda q: a[q] + (.02 if q != j else 0))
    return [((x + .5) / K - CX, (H - y - .5) / K - CY) for x, y in o[::-1]]

def scoate(nume, rgb, a, x0, x1, y0, y1, cu=None):
    r = (int((x0 + CX) * K), int(round(H - (y1 + CY) * K)), int((x1 + CX) * K), int(round(H - (y0 + CY) * K)))
    r = [max(0, r[0]), max(0, r[1]), min(W, r[2]), min(H, r[3])]
    r[2] -= (r[2] - r[0]) % 8; r[1] += (r[3] - r[1]) % 8            # multipli de 8, pentru comprimare
    s = np.s_[r[1]:r[3], r[0]:r[2]]
    # culoarea de sub marginile stinse ramane a picturii (fara dunga)
    Image.fromarray((np.dstack([rgb, a])[s].clip(0, 1) * 255 + .5).astype(np.uint8), "RGBA").save(f"{IES}/{nume}.png")
    d = dict(x=(r[0] + r[2]) / 2 / K - CX, jos=(H - r[3]) / K - CY, lat=(r[2] - r[0]) / K, inalt=(r[3] - r[1]) / K, ppu=round(K, 3))
    if cu is not None:
        V, m = cu; c = np.dstack([V / VMAX * .5 + .5, m])[s]
        c = cv2.resize(c, None, fx=.5, fy=.5, interpolation=cv2.INTER_AREA)
        Image.fromarray((c.clip(0, 1) * 255 + .5).astype(np.uint8)).save(f"{IES}/{nume}_curs.png")
    DATE[nume] = {k: round(float(v), 4) for k, v in d.items()}
VMAX, DATE = 4.0, {}

# ================= podul
albastru = lambda im, a, b: 1 - ss(a, b, cv2.GaussianBlur(im[..., 0] - im[..., 2], (0, 0), 1.6))
contur = [(-5.9, 1.5), (-5.8, 3.6), (-5.4, 4.35), (-3.0, 5.05), (-1.0, 5.2), (-.75, 5.9), (.2, 6.35), (0, 6.95), (1.6, 7.25), (3.85, 7.35), (3.0, 7.95), (4.9, 8.1), (6.9, 8.5), (6.7, 8.95), (5.1, 9.15), (5.9, 9.5), (7.6, 9.6), (6.6, 9.2), (8.8, 8.85), (8.4, 8.2), (7.2, 7.75), (5.6, 7.1), (5.0, 6.6), (4.9, 6.0), (4.2, 5.3), (6.1, 4.9), (6.5, 4.2), (6.6, 1.5)]
apaA = pol(contur, .05) * albastru(rau, .05, .13)
apaA = cv2.morphologyEx(apaA, cv2.MORPH_CLOSE, np.ones((9, 9), np.uint8))
# malurile: cat sa se simta pamantul si iarba de langa apa; mai late aproape, mai inguste departe
dist = cv2.distanceTransform((pol(contur) < .5).astype(np.uint8), cv2.DIST_L2, 5) / K
lat = np.interp(YY, [2, 5, 7, 9.5], [1.5, 1.35, .75, .3]).astype(np.float32)
aA = (1 - ss(.35, 1, dist / lat)) * (1 - ss(9.45, 9.75, YY)) * ss(2.3, 2.6, YY)
persp = lambda y: np.clip((10.3 - y) / 8.0, .1, 1.0)
VA = curs([(6.6, 9.55), (5.6, 9.1), (6.9, 8.75), (4.8, 8.0), (1.5, 7.2), (-.2, 6.4), (-1.5, 5.0), (-4.5, 3.6), (-5.6, 1.5)], [(7.2, 9.55), (6.6, 9.2), (8.6, 8.7), (7.0, 7.7), (5.2, 6.8), (4.7, 5.6), (5.6, 4.4), (6.2, 3.3), (6.4, 1.5)], lambda x, y: 2.1 * persp(y), .5)
scoate("pod_rau", rau, aA, -8.5, 11.5, 2.2, 9.8, (VA, apaA))

stalp = lambda s, near: ([(-14.22, .92), (-14.2, 1.25), (-13.85, 1.74), (-11.85, 1.74), (-11.76, 1.55), (-11.86, .98), (-11.98, .88), (-11.98, -5), (-14.06, -5), (-14.06, .9)] if s < 0 else [(11.76, 1.74), (13.92, 1.74), (14.26, 1.2), (14.22, .9), (14.14, .86), (14.2, -5), (12.02, -5), (12.0, .86), (11.84, 1.3)]) if near else \
    ([(-14.07, 4.96), (-14.05, 5.22), (-13.68, 5.7), (-11.96, 5.7), (-11.9, 5.4), (-12.0, 5.02), (-12.12, 4.95), (-12.08, 2.4), (-13.94, 2.4), (-13.92, 4.94)] if s < 0 else [(11.92, 5.7), (13.68, 5.7), (14.08, 5.1), (14.04, 4.92), (13.92, 4.92), (13.96, 2.4), (12.1, 2.4), (12.06, 4.94), (11.94, 5.4)])
departe = buza(pod, 4.45, 4.7, -12.25, 12.25); aproape = buza(pod, .55, .82, -12.15, 12.2)
departe = [(x, min(y, 4.655)) for x, y in departe]
print("buza de departe y", np.percentile([y for _, y in departe], [2, 50, 98]).round(3), "de aproape", np.percentile([y for _, y in aproape], [2, 50, 98]).round(3))
zid2 = np.maximum.reduce([pol(departe + [(12.25, 2.4), (-12.25, 2.4)]), pol(stalp(-1, 0)), pol(stalp(1, 0))])
fire = np.maximum(elipsa(-14.25, 2.9, .75, .9, 0, .5), elipsa(14.3, 2.7, .7, .5, 0, .4))   # smocurile de iarba de la picioarele stalpilor
drum = (1 - ss(14.6, 17.6, np.abs(XX) + .25 * np.sin(YY * 2.1))) * (1 - ss(2.45, 2.85, YY))
aB = np.maximum.reduce([zid2, fire * .95, drum])
fata = np.maximum.reduce([pol(aproape + [(12.2, -5), (-12.15, -5)]), pol(stalp(-1, 1)), pol(stalp(1, 1))])
maluri = (1 - ss(15.2, 18.6, np.abs(XX) + .3 * np.sin(YY * 1.7))) * (1 - ss(-1.75, -1.2, YY)) * (np.abs(XX) > 13)
aD = np.maximum(fata, maluri)
arc = pol([(-8.6, -5)] + [(.3 + 8.85 * np.cos(t), -4.75 + 3.42 * np.sin(t)) for t in np.linspace(np.pi, 0, 50)] + [(9.2, -5)], .03)
apaD = arc * albastru(pod, -.02, .035)
apaD = cv2.morphologyEx(cv2.morphologyEx(apaD, cv2.MORPH_CLOSE, np.ones((25, 25), np.uint8)), cv2.MORPH_OPEN, np.ones((15, 15), np.uint8)); apaD = cv2.GaussianBlur(apaD, (0, 0), 2)
VD = curs([(-4.5, 0), (-5.6, -2.5), (-7.4, -5.2)], [(5.0, 0), (6.4, -2.5), (8.6, -5.2)], lambda x, y: 2.3, .6)
b, d = cocoasa(np.dstack([pod, aB])), cocoasa(np.dstack([pod, aD])); q = cocoasa(np.dstack([VD / 8 + .5, apaD]))
scoate("pod_tablier", b[..., :3], b[..., 3], -18, 18, -2.6, 6.8)
scoate("pod_fata", d[..., :3], d[..., 3], -19, 19, -4.47, 2.0, ((q[..., :2] - .5) * 8, q[..., 2]))

# ================= vadul
mal = [(-13.2, 4.35), (-10.4, 4.3), (-8.0, 4.22), (-6.2, 4.12), (-5.0, 3.75), (-4.5, 3.05), (-2.9, 2.85), (-.8, 2.75), (.6, 2.5), (2.3, 2.3), (2.75, 1.85), (4.6, 1.72), (6.2, 1.5), (8.9, 1.15), (10.6, .75), (12.6, .3), (14.05, .05), (14.35, -.3), (13.5, -.75), (12.2, -1.2), (11.0, -1.75), (10.6, -2.3), (11.0, -3.2), (10.4, -3.8), (10.8, -5.2), (-9.0, -5.2), (-9.3, -3.4), (-9.0, -2.4), (-9.3, -1.7), (-10.4, -1.5), (-12.0, -1.35), (-13.3, -.9), (-14.7, -.5), (-15.15, -.1), (-14.2, .3), (-12.8, .78), (-11.0, 1.08), (-9.4, 1.35), (-8.6, 2.0), (-8.0, 2.3), (-8.1, 3.0), (-9.2, 3.15), (-10.5, 3.0), (-10.7, 3.7)]
apaV = pol(mal, .06, True)
for e in ((-9.1, 2.55, 1.25, .55), (-9.7, 1.75, .65, .4), (-7.9, 1.32, .5, .22), (-4.0, 3.5, 1.1, .75, -15), (3.55, 2.0, 1.0, .33), (6.7, .45, .72, .2), (-8.0, -2.25, 1.35, .7), (9.6, -2.6, 1.5, .72), (6.15, -2.4, .75, .42), (-7.95, -3.9, .95, .42), (1.4, 3.1, 1.5, .75)):
    apaV *= 1 - elipsa(*e[:4], e[4] if len(e) > 4 else 0, .1)
sus = [(-18.5, 2.6), (-16, 3.1), (-14.5, 4.3), (-13.2, 5.0), (-10, 5.0), (-7, 4.9), (-5.2, 5.0), (-4, 5.5), (-2.4, 5.5), (-.6, 5.4), (.8, 5.6), (2.4, 5.2), (4, 4.6), (6, 4.6), (8, 4.7), (10, 4.4), (12.5, 4.1), (15, 3.7), (18.5, 2.8)]
aV = pol(sus + [(18.6, -6), (-18.6, -6)], .3) * (1 - ss(15.4, 18.2, np.abs(XX) + .3 * np.sin(YY * 1.9 + 1)))
VV = curs([(-9.8, 4.25), (-8.0, 3.5), (-8.2, 2.0), (-8.9, 0), (-8.6, -1.6), (-7.0, -2.8), (-7.2, -5.2)], [(-9.4, 4.35), (-6.0, 4.05), (-4.2, 3.0), (0, 2.1), (5.2, 1.1), (8.4, -.2), (8.2, -1.7), (7.6, -2.9), (8.6, -5.2)], lambda x, y: np.interp(y, [-5, -2, -1, 1.5, 2.6, 3.4, 4.3], [2.0, 2.2, 1.25, 1.2, 2.2, 2.4, 1.2]), .5)
VV *= (.35 + .65 * np.exp(-(np.maximum(np.abs(XX) - 8, 0) / 2.5) ** 2))[..., None]
scoate("vad", vad, aV, -19, 19, -4.47, 5.9, (VV, apaV))
DATE["cocoasa"] = dict(inalt=COCOASA, jumatate=JUMATATE); DATE["vmax"] = VMAX
json.dump(DATE, open(f"{IES}/straturi.json", "w"), indent=1); print(json.dumps(DATE))
