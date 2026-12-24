# Plansele lui Bram: cele patru imagini, fata lui langa portrete, tabara cu Vale si Elian.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_bram.py
#
# Asezarea, scara si locurile sunt din planse_elian.py.
import os
import sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import planse_elian as PE

BRAM = os.path.join(PE.V3, "bram")
ACT1 = PE.AUTOR + "/Actul 1/Personaje/Bram Emberforge"


def plansa_patru():
    o = Image.new("RGB", (1500, 1520), PE.ARDEZIE)
    for nume, loc in (("doarme ploaie", (5, 5)), ("doarme", (755, 5)), ("sta ploaie", (5, 765)), ("sta", (755, 765))):
        im = PE.rgba(f"{BRAM}/{nume}.png").resize((740, 370), Image.LANCZOS)
        o.paste(im, loc, im)
    o.save(PE.OUT + "/bram_4.png")


def fetele():
    bucati = [
        ("portretul (Actul 1)", f"{ACT1}/Bram Emberforge normal.png", (300, 20, 760, 620)),
        ("trist (Actul 1)", f"{ACT1}/Bram trist.png", (205, 15, 665, 615)),
        ("din spate (Actul 1), în oglindă", f"{ACT1}/Bram Emberforge eating.png", (100, 0, 330, 300)),
        ("stă", f"{BRAM}/sta.png", (280, 0, 640, 470)),
        ("stă, pe ploaie", f"{BRAM}/sta ploaie.png", (280, 0, 640, 470)),
        ("doarme", f"{BRAM}/doarme.png", (1170, 330, 1700, 630)),
        ("doarme, pe ploaie", f"{BRAM}/doarme ploaie.png", (1170, 330, 1700, 630)),
    ]
    h, spatiu = 470, 12
    ims = []
    for t, p, box in bucati:
        im = PE.rgba(p).crop(box)
        if "oglind" in t:
            im = im.transpose(Image.FLIP_LEFT_RIGHT)
        im = im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
        ims.append((t, im))
    rand = [ims[:5], ims[5:]]
    lat = max(sum(i.width for _, i in r) + spatiu * (len(r) + 1) for r in rand)
    o = Image.new("RGB", (lat, 2 * (h + 44) + spatiu), PE.ARDEZIE)
    d = ImageDraw.Draw(o)
    y = 0
    for r in rand:
        x = (lat - (sum(i.width for _, i in r) + spatiu * (len(r) - 1))) // 2
        for t, i in r:
            d.text((x + 4, y + 8), t, font=PE.font("georgia.ttf", 20), fill=(236, 220, 186))
            o.paste(i, (x, y + 40), i)
            x += i.width + spatiu
        y += h + 44 + spatiu
    o.save(PE.OUT + "/bram_fata.png")


def tabara(nume, fisier):
    bg = PE.perechea(PE.padurea(), nume)
    PE.pune(bg, PE.rgba(f"{BRAM}/{nume}.png"), PE.LOC["bram"]).save(f"{PE.OUT}/{fisier}.png")


def main():
    plansa_patru()
    fetele()
    tabara("sta", "bram_tabara")
    tabara("doarme", "bram_tabara_doarme")


if __name__ == "__main__":
    main()
