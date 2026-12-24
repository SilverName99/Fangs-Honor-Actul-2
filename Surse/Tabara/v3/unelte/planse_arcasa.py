# Plansele arcasei, cu functiile din planse_elian.py: cele patru imagini, fata, tabara cu Vale si Elian.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_arcasa.py
import os
import sys
from PIL import Image, ImageDraw

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import planse_elian as pe

ARCASA = os.path.join(pe.V3, "arcasa")
PORTRET = os.path.join(os.path.dirname(os.path.dirname(pe.V3)), "Satuc", "oameni", "arcasa.png")


def patru():
    o = Image.new("RGB", (1500, 1520), pe.ARDEZIE)
    for nume, loc in (("doarme ploaie", (5, 5)), ("doarme", (755, 5)), ("sta ploaie", (5, 765)), ("sta", (755, 765))):
        im = pe.rgba(f"{ARCASA}/{nume}.png").resize((740, 370), Image.LANCZOS)
        o.paste(im, loc, im)
    o.save(pe.OUT + "/arcasa_4.png")


def fata():
    bucati = [
        ("portretul ei", PORTRET, (225, 0, 455, 230)),
        ("stă", f"{ARCASA}/sta.png", (900, 10, 1220, 330)),
        ("stă, pe ploaie", f"{ARCASA}/sta ploaie.png", (900, 10, 1220, 330)),
        ("portretul ei", PORTRET, (225, 0, 455, 230)),
        ("doarme", f"{ARCASA}/doarme.png", (110, 435, 420, 745)),
        ("doarme, pe ploaie", f"{ARCASA}/doarme ploaie.png", (110, 435, 420, 745)),
    ]
    h, sp = 560, 12
    o = Image.new("RGB", (3 * h + 4 * sp, 2 * (h + 44) + sp), pe.ARDEZIE)
    d = ImageDraw.Draw(o)
    for i, (t, p, box) in enumerate(bucati):
        im = pe.rgba(p).crop(box).resize((h, h), Image.LANCZOS)
        x, y = sp + (i % 3) * (h + sp), (i // 3) * (h + 44 + sp)
        d.text((x + 4, y + 8), t, font=pe.font("georgia.ttf", 22), fill=(236, 220, 186))
        o.paste(im, (x, y + 40), im)
    o.save(pe.OUT + "/arcasa_fata.png")


def tabara(nume, fisier):
    bg = pe.perechea(pe.padurea(), nume)
    pe.pune(bg, pe.rgba(f"{ARCASA}/{nume}.png"), pe.LOC["arcasa"]).save(f"{pe.OUT}/{fisier}.png")


if __name__ == "__main__":
    patru()
    fata()
    tabara("sta", "arcasa_tabara")
    tabara("doarme", "arcasa_tabara_doarme")
