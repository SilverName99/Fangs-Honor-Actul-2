"""Ghidurile pentru pictat: drumul de aproape fara oameni, in culorile lui neatinse (60 px pe unitate, 52,5 x 22,5 unitati), cu raul
si podul insemnate grosolan peste el. ghid.py rau_pod | vad | pod <pictura raului>"""
import os, sys
import cv2, numpy as np
from PIL import Image
P = "Surse/Drum/apa/imagini"
K, X0, Y0, W, H = 60, -26.25, -4.47, 3150, 1350          # px pe unitate; coltul din stanga jos, in unitati

def specul(c):
    return [l.strip().split("=", 1)[1].split("|") for l in open(c, encoding="utf-8-sig") if l.startswith("layer=")]

def scena(spec, fara=("PrimPlan",)):
    o = np.zeros((H, W, 3), np.float32)
    for f in specul(spec):
        if f[0] in fara: continue
        a = np.array(Image.open(f[1]).convert("RGBA")).astype(np.float32) / 255
        r = K / float(f[2])
        a[..., :3] *= a[..., 3:4]
        a = cv2.resize(a, None, fx=r, fy=r, interpolation=cv2.INTER_AREA if r < 1 else cv2.INTER_CUBIC).clip(0, 1)
        h, w = a.shape[:2]
        off = (w // 2 - W // 2) % w
        a = np.concatenate([a] * (W // w + 2), 1)[:, off:off + W]
        jos = H - int(round((float(f[3]) - Y0) * K))      # randul marginii de jos
        y0, y1 = max(0, jos - h), min(H, jos)
        if y1 <= y0: continue
        c = a[y0 - (jos - h):y1 - (jos - h)]
        o[y0:y1] = o[y0:y1] * (1 - c[..., 3:4]) + c[..., :3]
    return o

def px(x, y): return [(x - X0) * K, H - (y - Y0) * K]
def poli(o, pts, cul, moale=2.0, textura=None):
    m = np.zeros((H, W), np.float32)
    cv2.fillPoly(m, [np.array([px(*p) for p in pts], np.int32)], 1.0, cv2.LINE_AA)
    if moale: m = cv2.GaussianBlur(m, (0, 0), moale)
    c = np.array(cul, np.float32) / 255
    if textura is not None: c = textura * c
    o[:] = o * (1 - m[..., None]) + c * m[..., None]
    return m

def zgomot(sx, sy, sem=1):
    r = np.random.default_rng(sem).normal(size=(H, W)).astype(np.float32)
    r = cv2.GaussianBlur(r, (0, 0), sigmaX=sx, sigmaY=sy); r /= r.std()
    return r

def apa(o, st, dr, sem=1):
    """st, dr: malurile, de jos in sus (x, y)"""
    maluri = lambda d: [(x + d * (.25 + .75 * np.clip((9 - y) / 13, 0, 1)), y) for x, y in dr] + [(x - d * (.25 + .75 * np.clip((9 - y) / 13, 0, 1)), y) for x, y in st][::-1]
    poli(o, maluri(1.1), (92, 78, 58), 6)
    t = np.clip(1 + .16 * zgomot(26, 3.2, sem) + .1 * zgomot(8, 2, sem + 1), .5, 1.7)[..., None]
    poli(o, maluri(0), (112, 128, 136), 3, t)

if __name__ == "__main__":
    ce = sys.argv[1]
    if ce in ("rau_pod", "vad"):
        s = "Surse/Fundaluri/Campie/campie_drum.txt" if ce == "rau_pod" else "Surse/Fundaluri/Padure/padure_drum.txt"
        o = scena(s)
        Image.fromarray((o * 255).astype(np.uint8)).save(f"{P}/{ce}_0_gol.png")
        if ce == "rau_pod":
            st = [(-11.5, -4.6), (-10.5, -1), (-9.2, 3), (-6, 5.2), (-1.5, 7.0), (3.0, 8.3), (6.0, 9.0), (7.5, 9.4)]
            dr = [(11.5, -4.6), (10.6, -1), (9.6, 3), (8.2, 5.2), (7.6, 7.0), (8.2, 8.3), (9.0, 9.0), (8.8, 9.4)]
        else:
            st = [(-14.5, -4.6), (-13, -1), (-11.5, 3), (-12.6, 4.1), (-15, 4.9), (-17.5, 5.3)]
            dr = [(14.5, -4.6), (13, -1), (11.2, 3), (7.5, 4.2), (0, 5.0), (-8, 5.4), (-17.5, 5.6)]
        apa(o, st, dr)
        Image.fromarray((o.clip(0, 1) * 255).astype(np.uint8)).save(f"{P}/{ce}_1_ghid.png")
