# Kaia si Ember la focul taberei noi: au doar imaginile vechi, pictate ziua. Aici primesc lumina celorlalti: calda dinspre
# foc, rece dinspre noapte, mai stinse si mai putin colorate. Imaginile vechi raman neatinse; se scriu altele.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/kaia_tabara.py <folder>      (din radacina proiectului; Assets/Art/Tabara/Foc)
#
# Scrie kaia_foc_{sta, sta_ploaie, adoarme, doarme, doarme_ploaie}.png, cu aceeasi forma si marime ca originalele. Cand vor
# avea patru imagini ale lor (Surse/Tabara/v3/README.md), scriptul si fisierele lui ies.
import os
import sys

import cv2
import numpy as np
from PIL import Image

DE = "Assets/Art/Tabara/Oameni/kaia_"
STARI = ("sta", "sta_ploaie", "adoarme", "doarme", "doarme_ploaie")


def lin(c):
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).astype(np.float32)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055)


def normala(a, raza):
    """incotro priveste marginea formei, din conturul ei estompat: (x, y), cu y in jos, cel mult 1"""
    f = cv2.GaussianBlur(a, (0, 0), raza)
    x, y = -cv2.Sobel(f, cv2.CV_32F, 1, 0, ksize=3), -cv2.Sobel(f, cv2.CV_32F, 0, 1, ksize=3)
    n = np.sqrt(x * x + y * y)
    k = np.clip(n * raza * 0.45, 0, 1) / np.maximum(n, 1e-6)
    return x * k, y * k


def lumina(p, ploaie):
    """p: imaginea, 0..1; focul e in dreapta lor, putin mai jos de fete, cerul in stanga sus"""
    rgb, a = p[..., :3], p[..., 3]
    h, w = a.shape
    g = (rgb * np.float32([0.3, 0.55, 0.15])).sum(-1, keepdims=True)
    rgb = g + (rgb - g) * (0.52 if ploaie else 0.74)               # blana lui Ember era de zi
    c = lin(np.clip(rgb, 0, 1)) * (0.70 if ploaie else 0.86)
    # corpurile: partea dinspre foc mai calda si mai luminata, cealalta rece
    nx, ny = normala(a, 30)
    x = np.linspace(-1, 1, w, dtype=np.float32)[None]               # 1 = capatul dinspre foc
    cald = np.clip(0.46 + 0.26 * x + 0.55 * (nx + 0.15 * ny), 0, 1)[..., None]
    if ploaie:
        cald = cald * 0.55
    c = c * (np.float32([1.40, 0.97, 0.62]) * cald + np.float32([0.50, 0.54, 0.76]) * (1 - cald))
    # marginile, subtiri si moi: portocaliul focului in dreapta, albastrul noptii sus in stanga
    nx, ny = normala(a, 5)
    rama = np.clip(a - cv2.GaussianBlur(cv2.erode(a, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (7, 7))), (0, 0), 2.2), 0, 1)
    c += (rama * np.clip(nx * 0.95 + ny * 0.15 - 0.15, 0, 1))[..., None] * np.float32([0.62, 0.22, 0.05]) * (0.35 if ploaie else 1)
    c += (rama * np.clip(-nx * 0.55 - ny * 0.80 - 0.25, 0, 1))[..., None] * np.float32([0.05, 0.055, 0.11])
    # jos, langa pamant, mai putina lumina
    y = np.linspace(0, 1, h, dtype=np.float32)[:, None, None]
    c *= 1.04 - 0.18 * np.clip((y - 0.55) / 0.45, 0, 1)
    return np.dstack([srgb(c), a])


def main():
    if len(sys.argv) < 2:
        print(open(__file__, encoding="utf-8").read().split("import os")[0])
        return
    out = sys.argv[1].rstrip("/\\")
    os.makedirs(out, exist_ok=True)
    for s in STARI:
        p = np.asarray(Image.open(DE + s + ".png").convert("RGBA")).astype(np.float32) / 255
        q = lumina(p, "ploaie" in s)
        Image.fromarray(np.round(np.clip(q, 0, 1) * 255).astype(np.uint8), "RGBA").save(f"{out}/kaia_foc_{s}.png", optimize=True)
    print(len(STARI), "imagini in", out)


if __name__ == "__main__":
    main()
