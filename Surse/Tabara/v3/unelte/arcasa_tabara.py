# Arcasa la foc: face cele patru imagini finite din originalele neatinse din generate/, cu functiile lui Elian.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/arcasa_tabara.py
#   python -I -X utf8 Surse/Tabara/v3/unelte/arcasa_tabara.py --referinte FOLDER   (cele doua imagini cu capul corectat)
#
# Ce face, in ordine:
#   1. la "sta" si la "doarme": capul la 93%, strans spre barbie, ca sa stea bine langa Vale; "sta ploaie" si
#      "doarme ploaie" s-au generat din imaginile corectate, deci la ele capul e deja la locul lui;
#   2. la toate: valul aproape invizibil din jurul decupajului dispare (curata);
#   3. la toate: aceeasi asezare pe 1774x887, pe marginile saltelei ei, masurate in originale (asaza);
#   4. la toate: se potolesc extremele de culoare, ca la Elian (potoleste); apoi fiecare imagine, putin, spre
#      lumina si culoarea imaginii pereche a lui Vale (ton);
#   5. la "sta" si "doarme": capatul saltelei departe de foc, putin umbrit (capat); la "sta", tesatura ascutita
#      foarte usor (clar).
import os
import sys
import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import elian_tabara as et

OUT = os.path.join(et.V3, "arcasa")

# salteaua ei in originalele de 2048x1024: stanga, dreapta, jos
SALTEA = {"sta": (11, 2036, 1010), "doarme": (9, 2039, 1008)}
IMAGINI = {
    "sta": "arcasa_sta_gpt_1.png",
    "sta ploaie": "arcasa_sta_ploaie_gpt_1.png",
    "doarme": "arcasa_doarme_gpt_1.png",
    "doarme ploaie": "arcasa_doarme_ploaie_gpt_1.png",
}
CAP = {
    "sta": dict(s=0.93, centru=(1190, 130), gat=(1305, 272), plin=160, stins=330),
    "doarme": dict(s=0.93, centru=(285, 640), gat=(290, 762), plin=150, stins=310),
}
# lumina (putere: sub 1 deschide umbrele) si culoarea (inmultire)
TON = {"sta": (0.96, 1.04), "sta ploaie": (1.02, 1.08), "doarme": (1.12, 1.0), "doarme ploaie": (0.98, 1.08)}
# marginea calda ramane mai tare decat la Elian (0.68): ea sta cel mai aproape de foc, iar focul e dincolo de ea
CALD = {"sta": 0.86, "sta ploaie": 0.68, "doarme": 0.80, "doarme ploaie": 0.68}
CLAR = {"sta": 0.22}                          # cat se ascute, usor, tesatura
# capatul din stanga al saltelei, cel mai departe de foc: cat ramane din lumina lui
CAPAT = {"sta": 0.84, "doarme": 0.88}


def original(nume):
    a = np.array(Image.open(os.path.join(et.GEN, IMAGINI[nume])).convert("RGBA"))
    return et.capul(a, **CAP[nume]) if nume in CAP else a


def ton(a, putere, culoare):
    lab = cv2.cvtColor(a[..., :3].astype(np.float32) / 255.0, cv2.COLOR_RGB2LAB)
    lab[..., 0] = 100.0 * np.power(np.clip(lab[..., 0] / 100.0, 0, 1), putere)
    lab[..., 1:] *= culoare
    o = a.copy()
    o[..., :3] = np.clip(cv2.cvtColor(lab, cv2.COLOR_LAB2RGB) * 255, 0, 255).round().astype(np.uint8)
    return o


def capat(a, cat):
    """Umbreste lin capatul saltelei dinspre noapte (stanga, jos); omul si partea dinspre foc raman."""
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    k = 1 - (1 - cat) * et.lin(-xx, -1150, -350) * et.lin(yy, 520, 700)
    o = a.copy()
    o[..., :3] = np.clip(a[..., :3] * k[..., None], 0, 255).round().astype(np.uint8)
    return o


def clar(a, cat):
    f = et.premult(a)
    o = et.demult(f + cat * (f - cv2.GaussianBlur(f, (0, 0), 1.1)))
    o[..., 3] = a[..., 3]
    return o


def fa(nume):
    et.SALTEA = SALTEA[nume.split()[0]]
    a = ton(et.potoleste(et.asaza(et.curata(original(nume))), cald=CALD[nume]), *TON[nume])
    if nume in CLAR:
        a = clar(a, CLAR[nume])
    if nume in CAPAT:
        a = capat(a, CAPAT[nume])
    a[a[..., 3] < 10] = 0
    return a


def referinte(unde):
    for nume in CAP:
        im = Image.fromarray(original(nume), "RGBA")
        b = Image.new("RGBA", im.size, (70, 74, 85, 255))
        b.alpha_composite(im)
        b.convert("RGB").save(os.path.join(unde, "ref_" + nume + ".png"))


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    os.makedirs(OUT, exist_ok=True)
    for nume in IMAGINI:
        a = fa(nume)
        Image.fromarray(a, "RGBA").save(os.path.join(OUT, nume + ".png"), optimize=True)
        ys, xs = np.where(a[..., 3] > 127)
        print(f"{nume:14s} {a.shape[1]}x{a.shape[0]}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}")


if __name__ == "__main__":
    main()
