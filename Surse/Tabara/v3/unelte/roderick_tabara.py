# Roderick la foc: face cele patru imagini finite din originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/roderick_tabara.py
#
# Foloseste functiile din elian_tabara.py (acelasi decupaj, aceeasi asezare, aceeasi potolire a extremelor),
# cu marginile saltelei masurate in originalele lui Roderick si cu tonul lui, potrivit dupa Vale.
import os
import sys
import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import elian_tabara as E                                        # noqa: E402

OUT = os.path.join(E.V3, "roderick")
CAP = dict(s=0.89, centru=(1475, 150), gat=(1478, 300), plin=190, stins=330)   # la "sta", capul la 89%

# fisierul; salteaua in originalul de 2048x1024 (stanga, dreapta, jos), masurata; portocaliul de la foc; albastrul
# noptii; lumina (peste 1: umbrele si tonurile de mijloc putin mai deschise);
# culoarea (peste 1: putin mai vie)
IMAGINI = {
    "sta": ("roderick_sta_gpt_1.png", (11, 2037, 1010), 0.72, 0.62, 1.09, 1.05),
    "sta ploaie": ("roderick_sta_ploaie_gpt_1.png", (11, 2037, 1011), 0.68, 0.70, 1.0, 1.05),
    "doarme": ("roderick_doarme_gpt_1.png", (11, 2037, 1010), 0.72, 0.62, 1.03, 1.05),
    "doarme ploaie": ("roderick_doarme_ploaie_gpt_1.png", (12, 2038, 1011), 0.80, 0.70, 1.10, 1.28),
}


def original(fisier):
    return np.array(Image.open(os.path.join(E.GEN, fisier)).convert("RGBA"))


def lama(a, x0=648, s=0.69, jos=568):
    """Scurteaza lama dintre carpa si varf, in lungul ei: iesise mai lunga decat sabia din Actul 1 si, la foc,
    varful cadea pe stola lui Elian. Carpa, mana si garda raman neatinse."""
    al = a[..., 3]
    xs = [x for x in range(330, x0, 4) if (al[:jos, x] > 127).any()]
    ys = [np.where(al[:jos, x] > 127)[0].mean() for x in xs]
    panta = np.polyfit(xs, ys, 1)[0]
    yy, xx = np.mgrid[0:jos, 0:x0].astype(np.float32)
    sx = x0 - (x0 - xx) / s
    sy = yy + np.float32(panta) * (sx - xx)
    z = cv2.remap(E.premult(a), sx, sy, cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    o = a.copy()
    o[:jos, :x0] = E.demult(z)
    return o


def lumineaza(a, g, culoare):
    """Ridica usor intunericul hainei bleumarin; albul si negrul raman."""
    lab = cv2.cvtColor(a[..., :3].astype(np.float32) / 255.0, cv2.COLOR_RGB2LAB)
    lab[..., 0] = 100.0 * (lab[..., 0] / 100.0) ** (1.0 / g)
    lab[..., 1:] *= culoare
    o = a.copy()
    o[..., :3] = np.clip(cv2.cvtColor(lab, cv2.COLOR_LAB2RGB) * 255, 0, 255).round().astype(np.uint8)
    return o


def main():
    os.makedirs(OUT, exist_ok=True)
    for nume, (fisier, saltea, cald, rece, lumina, culoare) in IMAGINI.items():
        E.SALTEA = saltea
        a = E.curata(original(fisier))
        if nume == "sta":
            a = E.capul(a, **CAP)
        if nume.startswith("sta"):
            a = lama(a)
        a = lumineaza(E.potoleste(E.asaza(a), cald=cald, rece=rece), lumina, culoare)
        a[a[..., 3] < 10] = 0
        Image.fromarray(a, "RGBA").save(os.path.join(OUT, nume + ".png"), optimize=True)
        ys, xs = np.where(a[..., 3] > 127)
        print(f"{nume:14s} {E.W}x{E.H}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}")


if __name__ == "__main__":
    main()
