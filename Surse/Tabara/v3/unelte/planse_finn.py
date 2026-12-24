# Plansele lui Finn: cele patru imagini, fata lui langa portrete, tabara cu Vale si Elian.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_finn.py
#
# Functiile si locurile sunt cele din planse_elian.py.
import os
import sys
from PIL import Image, ImageDraw

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import planse_elian as p

FINN = os.path.join(p.V3, "finn")
PORTRETE = os.path.join(os.path.dirname(os.path.dirname(p.V3)), "Dialog", "finn")


def plansa_patru():
    o = Image.new("RGB", (1500, 1520), p.ARDEZIE)
    for nume, loc in (("doarme ploaie", (5, 5)), ("doarme", (755, 5)), ("sta ploaie", (5, 765)), ("sta", (755, 765))):
        im = p.rgba(f"{FINN}/{nume}.png").resize((740, 370), Image.LANCZOS)
        o.paste(im, loc, im)
    o.save(p.OUT + "/finn_4.png")


def tabara(bg, nume, tare=0.55):
    bg = p.pune(bg, p.rgba(f"{FINN}/{nume}.png"), p.LOC["finn"], tare)
    return p.perechea(bg, nume, tare)


def fetele():
    # portretele, taiate la cap; la imaginile de tabara, patratul e ales ca fata sa iasa la aceeasi marime
    bucati = [
        ("portretul: zâmbet", f"{PORTRETE}/zambet.png", (230, 0, 1440, 1210), 0),
        ("stă", f"{FINN}/sta.png", (752, 62, 1022, 332), 0),
        ("stă, pe ploaie", f"{FINN}/sta ploaie.png", (752, 62, 1022, 332), 0),
        ("portretul: trist", f"{PORTRETE}/trist.png", (230, 0, 1440, 1210), 0),
        ("doarme (întors, ca să se compare)", f"{FINN}/doarme.png", (110, 455, 380, 725), -68),
        ("doarme, pe ploaie", f"{FINN}/doarme ploaie.png", (110, 455, 380, 725), 0),
    ]
    h, s = 560, 12
    o = Image.new("RGB", (3 * h + 4 * s, 2 * (h + 44) + s), p.ARDEZIE)
    d = ImageDraw.Draw(o)
    for i, (t, cale, cutie, unghi) in enumerate(bucati):
        im = p.rgba(cale)
        if unghi:
            im = im.rotate(unghi, resample=Image.BICUBIC, center=((cutie[0] + cutie[2]) / 2, (cutie[1] + cutie[3]) / 2))
        im = im.crop(cutie).resize((h, h), Image.LANCZOS)
        x, y = s + (i % 3) * (h + s), (i // 3) * (h + 44 + s)
        d.text((x + 4, y + 8), t, font=p.font("georgia.ttf", 22), fill=(236, 220, 186))
        o.paste(im, (x, y + 40), im)
    o.save(p.OUT + "/finn_fata.png")


def main():
    plansa_patru()
    bg = p.padurea()
    tabara(bg, "sta").save(p.OUT + "/finn_tabara.png")
    tabara(bg, "doarme").save(p.OUT + "/finn_tabara_doarme.png")
    fetele()


if __name__ == "__main__":
    main()
