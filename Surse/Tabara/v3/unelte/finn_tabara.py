# Finn la foc: face cele patru imagini finite din originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/finn_tabara.py
#
# Ca la Elian (functiile lui sunt in elian_tabara.py). In plus, la "sta" omul iesise prea mare si prea lat fata de Vale:
#   1. trupul() il micsoreaza pe loc, spre sezut (la 89% pe lat, la 93% pe inalt); salteaua ramane neatinsa;
#   2. capul() mai ia putin din cap (95%). "sta ploaie" si "doarme" s-au facut din "sta" astfel corectat;
#   3. la "doarme", fruntea() netezeste cutele dintre sprancene; "doarme ploaie" s-a facut din ea;
#   4. la toate, tonul() le aduce luminozitatea si saturatia mai aproape de Vale;
#   5. la "sta ploaie" dispare o picatura ratacita de pe pantaloni, iar fata coboara 4 pixeli, peste cea din "sta".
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
    "sta ploaie": "finn_sta_ploaie_gpt_1.png",
    "doarme": "finn_doarme_gpt_1.png",
    "doarme ploaie": "finn_doarme_ploaie_gpt_1.png",
}
# salteaua in originalele de 2048x1024: stanga, dreapta, jos; ploaia e masurata pe desen, ca sa cada peste perechea ei
SALTEA = {"sta": (14, 2036, 1016), "sta ploaie": (15, 2037, 1017),
          "doarme": (12, 2036, 1010), "doarme ploaie": (12, 2036, 1010)}


# pieile lui sunt mai inchise decat hainele lui Vale: putina lumina in plus, putina culoare in minus
TON = {"sta": (1.22, 0.91), "sta ploaie": (1.05, 0.90), "doarme": (1.20, 0.92), "doarme ploaie": (1.16, 1.06)}


def tonul(a, lumina, culoare):
    c = a[..., :3].astype(np.float32) / 255
    c = 1 - (1 - c) ** lumina
    gri = (c @ np.array([0.2126, 0.7152, 0.0722], np.float32))[..., None]
    o = a.copy()
    o[..., :3] = np.clip((gri + (c - gri) * culoare) * 255, 0, 255).round().astype(np.uint8)
    return o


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


def fruntea(a, tare=0.85):
    """Netezeste cutele de incruntare dintre sprancene: doarme linistit."""
    z = np.array([(252.5, 732.9), (264.3, 722.1), (272.9, 714.9), (282.3, 716.6), (282.7, 726.0), (275.4, 733.7),
                  (272.9, 744.4), (278.0, 746.6), (272.9, 750.9), (264.3, 750.0), (254.9, 742.3)], np.float32)
    m = np.zeros(a.shape[:2], np.uint8)
    cv2.fillPoly(m, [np.round(z * 16).astype(np.int32)], 255, cv2.LINE_AA, 4)
    m = cv2.GaussianBlur(m, (0, 0), 1.6).astype(np.float32)[..., None] / 255 * tare
    f = a[..., :3].astype(np.float32)
    fin = f - cv2.GaussianBlur(f, (0, 0), 0.9)
    piele = cv2.GaussianBlur(np.maximum(f, cv2.GaussianBlur(f, (0, 0), 5.5)), (0, 0), 3.0)
    o = a.copy()
    o[..., :3] = np.clip(f * (1 - m) + (piele + fin * 0.8) * m, 0, 255).round().astype(np.uint8)
    return o


def fata_la_loc(a, centru=(1050, 262), jos=4.3, plin=105, stins=215):
    """Pe ploaie, fata iesise cu 4 pixeli mai sus decat in "sta": o coboara, iar gluga se intinde lin in jur."""
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    k = 1 - treapta(np.hypot(xx - centru[0], yy - centru[1]), plin, stins)
    o = e.demult(cv2.remap(e.premult(a), xx, (yy - jos * k).astype(np.float32), cv2.INTER_LANCZOS4,
                           borderMode=cv2.BORDER_CONSTANT, borderValue=0))
    o[k <= 0] = a[k <= 0]
    return o


def picatura(a, x=1139, y=799):
    m = np.zeros(a.shape[:2], np.uint8)
    cv2.ellipse(m, (x, y), (5, 9), 0, 0, 360, 255, -1)
    o = a.copy()
    o[..., :3] = cv2.inpaint(a[..., :3].copy(), m, 4, cv2.INPAINT_TELEA)
    return o


CORECTURI = {"sta ploaie": lambda a: fata_la_loc(picatura(a)), "doarme": fruntea}


def main():
    os.makedirs(OUT, exist_ok=True)
    for nume, fisier in IMAGINI.items():
        a = sta_corectat() if nume == "sta" else np.array(Image.open(os.path.join(e.GEN, fisier)).convert("RGBA"))
        e.SALTEA = SALTEA[nume]
        a = CORECTURI.get(nume, lambda b: b)(a)
        a = tonul(e.potoleste(e.asaza(e.curata(a))), *TON[nume])
        a[a[..., 3] < 10] = 0
        n, lab, st, _ = cv2.connectedComponentsWithStats((a[..., 3] > 0).astype(np.uint8), connectivity=8)
        a[lab != 1 + int(np.argmax(st[1:, cv2.CC_STAT_AREA]))] = 0        # niciun pixel ratacit
        Image.fromarray(a, "RGBA").save(os.path.join(OUT, nume + ".png"), optimize=True)
        ys, xs = np.where(a[..., 3] > 127)
        print(f"{nume:14s} {e.W}x{e.H}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}")


if __name__ == "__main__":
    main()
