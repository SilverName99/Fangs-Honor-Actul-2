# Fratele Elian la foc: face cele patru imagini finite din originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/elian_tabara.py
#
# Ce face, in ordine:
#   1. la "sta": capul la 90% (o intindere lina, care se stinge in gluga), ca sa stea bine langa Vale;
#   2. la toate: valul aproape invizibil din jurul decupajului (alfa sub 14) dispare, ce e aproape opac devine opac;
#   3. la toate: aceeasi asezare pe 1774x887, cu marginile si linia de jos ale saltelei lui Vale,
#      deci "sta ploaie" cade peste "sta", iar "doarme ploaie" peste "doarme";
#   4. la toate: se potolesc putin doar extremele de culoare, ca sa stea langa Vale: portocaliul cel mai tare de la
#      foc (si pe piele) si albastrul cel mai tare al noptii. Aurul stolei si luminozitatea raman ca in model.
import os
import cv2
import numpy as np
from PIL import Image

V3 = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
GEN = os.path.join(V3, "generate")
OUT = os.path.join(V3, "elian")

W, H = 1774, 887
STANGA, DREAPTA, JOS = 11, 1762, 874       # salteaua lui Vale in imaginile autorului
SALTEA = (12, 2036, 1010)                  # salteaua lui Elian in originalele de 2048x1024: stanga, dreapta, jos

IMAGINI = {
    "sta": "elian_sta_gpt_1.png",
    "sta ploaie": "elian_sta_ploaie_gpt_1.png",
    "doarme": "elian_doarme_gpt_1.png",
    "doarme ploaie": "elian_doarme_ploaie_gpt_1.png",
}


def premult(a):
    f = a.astype(np.float32)
    al = f[..., 3:4] / 255.0
    return np.concatenate([f[..., :3] * al, f[..., 3:4]], -1)


def demult(p):
    al = np.clip(p[..., 3:4], 0, 255)
    rgb = np.where(al > 0.5, p[..., :3] / np.maximum(al / 255.0, 1e-4), 0)
    return np.concatenate([np.clip(rgb, 0, 255), al], -1).round().astype(np.uint8)


def capul(a, s=0.90, centru=(1228, 170), gat=(1292, 338), plin=185, stins=345):
    """Micsoreaza doar capul, spre gat; dincolo de raza 'stins' pixelii raman neatinsi."""
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)

    def cat(x, y):
        d = np.sqrt((x - centru[0]) ** 2 + (y - centru[1]) ** 2)
        t = np.clip((stins - d) / (stins - plin), 0, 1)
        return t * t * t * (t * (t * 6 - 15) + 10)

    sx, sy = xx.copy(), yy.copy()
    for _ in range(40):
        k = 1 - (1 - s) * cat(sx, sy)
        sx = gat[0] + (xx - gat[0]) / k
        sy = gat[1] + (yy - gat[1]) / k
    o = demult(cv2.remap(premult(a), sx, sy, cv2.INTER_LANCZOS4, borderMode=cv2.BORDER_CONSTANT, borderValue=0))
    la_fel = (np.abs(sx - xx) < 1e-3) & (np.abs(sy - yy) < 1e-3)
    o[la_fel] = a[la_fel]
    return o


def curata(a, jos=14, sus=243, minim=400):
    al = np.clip((a[..., 3].astype(np.float32) - jos) / (sus - jos), 0, 1) * 255
    n, lab, st, _ = cv2.connectedComponentsWithStats((al > 0).astype(np.uint8), connectivity=8)
    mare = 1 + int(np.argmax(st[1:, cv2.CC_STAT_AREA]))
    for i in range(1, n):
        if i != mare and st[i, cv2.CC_STAT_AREA] < minim:
            al[lab == i] = 0
    o = a.copy()
    o[..., 3] = al.round().astype(np.uint8)
    return o


def asaza(a):
    k = (DREAPTA - STANGA + 1) / float(SALTEA[1] - SALTEA[0] + 1)
    s = 3                                   # se deseneaza de trei ori mai mare, apoi se face media
    m = np.array([[k * s, 0, (STANGA - SALTEA[0] * k) * s + (k - 1) * 0.5 * s],
                  [0, k * s, (JOS - SALTEA[2] * k) * s + (k - 1) * 0.5 * s]], np.float32)
    mare = cv2.warpAffine(premult(a), m, (W * s, H * s), flags=cv2.INTER_CUBIC,
                          borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    return demult(cv2.resize(mare, (W, H), interpolation=cv2.INTER_AREA))


def lin(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def potoleste(a, cald=0.68, rece=0.70, prag=24.0):
    lab = cv2.cvtColor(a[..., :3].astype(np.float32) / 255.0, cv2.COLOR_RGB2LAB)
    l, x, y = lab[..., 0], lab[..., 1], lab[..., 2]             # y: galben (+) sau albastru (-)
    ton = np.degrees(np.arctan2(y, np.maximum(x, 1e-3)))
    aur = lin(ton, 62, 69) * lin(y, 30, 42)
    k = cald + (1 - cald) * aur * 0.85
    y2 = np.where(y > prag, prag + (y - prag) * k, y)
    kc = np.where(y > prag, y2 / np.maximum(y, 1e-3), 1.0)
    kr = 1 - (1 - rece) * lin(-y, 5, 14) * lin(l, 26, 40)       # doar marginea luminata a noptii, nu panza bleumarin
    lab2 = np.dstack([l, x * np.where(y > prag, 0.5 + 0.5 * kc, kr), np.where(y > prag, y2, y * kr)])
    o = a.copy()
    o[..., :3] = np.clip(cv2.cvtColor(lab2.astype(np.float32), cv2.COLOR_LAB2RGB) * 255, 0, 255).round().astype(np.uint8)
    return o


def main():
    os.makedirs(OUT, exist_ok=True)
    for nume, fisier in IMAGINI.items():
        a = np.array(Image.open(os.path.join(GEN, fisier)).convert("RGBA"))
        if nume == "sta":
            a = capul(a)
        a = potoleste(asaza(curata(a)))
        a[a[..., 3] < 10] = 0                    # asezarea lasa pe margini pixeli aproape stravezii, albi
        Image.fromarray(a, "RGBA").save(os.path.join(OUT, nume + ".png"), optimize=True)
        ys, xs = np.where(a[..., 3] > 127)
        print(f"{nume:14s} {W}x{H}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}")


if __name__ == "__main__":
    main()
