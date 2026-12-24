# Finn la foc: face cele patru imagini finite din originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/finn_tabara.py
#
# Ca la Elian (functiile lui sunt in elian_tabara.py). In plus, la "sta" omul iesise prea mare si prea lat fata de Vale:
#   1. trupul() il micsoreaza pe loc, spre sezut (la 89% pe lat, la 93% pe inalt); salteaua ramane neatinsa;
#   2. capul() mai ia putin din cap (95%). "sta ploaie" s-a facut din "sta" astfel corectat.
import os
import sys
import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import elian_tabara as e

OUT = os.path.join(e.V3, "finn")
IMAGINI = {
    "sta": "finn_sta_gpt_1.png",
}
SALTEA = {"sta": (13, 2036, 1015)}             # in originalele de 2048x1024: stanga, dreapta, jos


def treapta(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * t * (t * (t * 6 - 15) + 10)


def trupul(a, lat=0.89, inalt=0.93, mijloc=1040, sezut=900):
    """Micsoreaza omul spre locul unde sta; capatul cu perna si marginea din fata a saltelei nu se misca."""
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    sx, sy = xx.copy(), yy.copy()
    for _ in range(40):
        d = np.abs(sx - mijloc)
        om = 1 - treapta(d, 460, 640)                                  # pe laturi se stinge inainte de perna
        l = inalt + (lat - inalt) * treapta(sy, 300, 470)              # capul isi pastreaza proportiile
        jos = 1 - treapta(sy, 900, 1003)
        kx = 1 - (1 - l) * om * jos
        ky = np.where(sy < sezut, 1 - (1 - inalt) * om, 1.0)
        sx = mijloc + (xx - mijloc) / kx
        sy = sezut + (yy - sezut) / ky
    sx, sy = sx.astype(np.float32), sy.astype(np.float32)
    o = e.demult(cv2.remap(e.premult(a), sx, sy, cv2.INTER_LANCZOS4, borderMode=cv2.BORDER_CONSTANT, borderValue=0))
    la_fel = (np.abs(sx - xx) < 1e-3) & (np.abs(sy - yy) < 1e-3)
    o[la_fel] = a[la_fel]
    return o


def sta_corectat():
    a = np.array(Image.open(os.path.join(e.GEN, IMAGINI["sta"])).convert("RGBA"))
    a = trupul(a)
    return e.capul(a, s=0.95, centru=(1030, 215), gat=(1035, 360), plin=165, stins=320)


def main():
    os.makedirs(OUT, exist_ok=True)
    for nume, fisier in IMAGINI.items():
        a = sta_corectat() if nume == "sta" else np.array(Image.open(os.path.join(e.GEN, fisier)).convert("RGBA"))
        e.SALTEA = SALTEA[nume]
        a = e.asaza(e.curata(a))
        a[a[..., 3] < 10] = 0
        Image.fromarray(a, "RGBA").save(os.path.join(OUT, nume + ".png"), optimize=True)
        ys, xs = np.where(a[..., 3] > 127)
        print(f"{nume:14s} {e.W}x{e.H}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}")


if __name__ == "__main__":
    main()
