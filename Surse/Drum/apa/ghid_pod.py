"""Ghidul podului, peste raul pictat (rau_pod_2.png): tablier, parapete, arc. Coordonate in unitati (y = 0: talpile)."""
import cv2, numpy as np
from PIL import Image
P = "Surse/Drum/apa/imagini"
im = np.array(Image.open(f"{P}/rau_pod_2.png").convert("RGB")).astype(np.float32)
h, w = im.shape[:2]; k = w / 52.5
def p(x, y): return [(x + 26.25) * k, h - (y + 4.47) * k]
def poli(pts, c, moale=1.2, m2=None):
    m = np.zeros((h, w), np.float32); cv2.fillPoly(m, [np.array([p(*q) for q in pts], np.int32)], 1.0, cv2.LINE_AA)
    if m2 is not None: m *= m2
    m = cv2.GaussianBlur(m, (0, 0), moale)[..., None]
    im[:] = im * (1 - m) + np.array(c, np.float32) * m
drept = lambda x0, x1, y0, y1: [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
L = 13.0
poli(drept(-L - .6, L + .6, -.4, 2.7), (128, 116, 100), 5)                    # tablierul
for y in (.9, 1.45, 2.0, 2.4): poli(drept(-L, L, y, y + .05), (92, 82, 70))
for x in np.arange(-L, L, 1.1): poli([(x, .4), (x + .05, .4), (x * .97 + .05, 2.6), (x * .97, 2.6)], (100, 90, 78))
poli(drept(-L, L, 2.55, 4.15), (104, 98, 90)); poli(drept(-L, L, 4.15, 4.55), (150, 143, 130))      # parapetul de dincolo
arc = [(9.2 * np.cos(t), -4.7 + 3.35 * np.sin(t)) for t in np.linspace(0, np.pi, 60)]
gol = np.ones((h, w), np.float32); cv2.fillPoly(gol, [np.array([p(*q) for q in arc], np.int32)], 0.0)
arc2 = [(10.2 * np.cos(t), -4.7 + 4.1 * np.sin(t)) for t in np.linspace(0, np.pi, 60)]
umbra = [(9.2 * np.cos(t), -4.7 + 3.35 * np.sin(t)) for t in np.linspace(0, np.pi, 60)]
m = np.zeros((h, w), np.float32); cv2.fillPoly(m, [np.array([p(*q) for q in umbra], np.int32)], 1.0)
yy = np.clip((np.linspace(22.5 - 4.47, -4.47, h) + 3.6) / 1.4, 0, 1)[:, None]
m = (m * yy * .85)[..., None]; im[:] = im * (1 - m) + np.array((30, 32, 34), np.float32) * m
poli(drept(-L, L, -4.6, .05), (112, 105, 96), 1.2, gol)                       # fata podului
poli(arc2, (138, 130, 118), 1.2, gol)                                         # bolta
for y in (-.55, -1.15, -1.75, -2.4, -3.1, -3.8): poli(drept(-L, L, y, y + .05), (80, 74, 67), 1, gol * 1.0)
poli(drept(-L, L, .0, .42), (158, 150, 136))                                  # buza parapetului de aproape
for s in (-1, 1):
    poli(drept(s * L - .9, s * L + .9, 2.4, 5.3), (118, 111, 101)); poli(drept(s * L - 1.05, s * L + 1.05, 5.3, 5.7), (156, 148, 134))
    poli(drept(s * L - 1.0, s * L + 1.0, -4.6, 1.3), (120, 113, 103)); poli(drept(s * L - 1.2, s * L + 1.2, 1.3, 1.75), (160, 152, 138))
Image.fromarray(im.clip(0, 255).astype(np.uint8)).save(f"{P}/pod_3_ghid.png")
