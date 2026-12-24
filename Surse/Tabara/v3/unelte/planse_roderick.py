# Plansele lui Roderick: cele patru imagini, fata langa portrete, tabara cu Vale si Elian (treaz si adormit).
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_roderick.py
#
# Foloseste functiile si locurile din planse_elian.py; doar locul lui Roderick e dat aici.
import os
import sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import planse_elian as P                                        # noqa: E402

EL = os.path.join(P.V3, "roderick")
ACT1 = P.AUTOR + "/Actul 1/Personaje/Roderick Lightfinder"
LOC = (1580, 596)            # mai in dreapta decat in planse_elian.py (1482, 612): sabia nu mai ajunge la roba lui Elian


def patru():
    o = Image.new("RGB", (1500, 1520), P.ARDEZIE)
    for nume, loc in (("doarme ploaie", (5, 5)), ("doarme", (755, 5)), ("sta ploaie", (5, 765)), ("sta", (755, 765))):
        im = P.rgba(f"{EL}/{nume}.png").resize((740, 370), Image.LANCZOS)
        o.paste(im, loc, im)
    o.save(P.OUT + "/roderick_4.png")


def fata():
    bucati = [
        ("portretul (Actul 1)", f"{ACT1}/Roderick Lightfinder normal.png", (180, 0, 530, 355)),
        ("zâmbește (Actul 1)", f"{ACT1}/Roderick zambeste.png", (175, 0, 565, 396)),
        ("cu ochii în jos (Actul 1)", f"{ACT1}/Roderick trist.png", (120, 0, 540, 426)),
        ("stă", f"{EL}/sta.png", (1130, 28, 1400, 288)),
        ("stă, pe ploaie", f"{EL}/sta ploaie.png", (1130, 12, 1430, 301)),
        ("doarme", f"{EL}/doarme.png", (1300, 145, 1570, 405)),
        ("doarme, pe ploaie", f"{EL}/doarme ploaie.png", (1290, 134, 1600, 432)),
    ]
    h, sp = 440, 12
    ims = []
    for t, p, box in bucati:
        im = P.rgba(p).crop(box)
        ims.append((t, im.resize((round(im.width * h / im.height), h), Image.LANCZOS)))
    randuri = [ims[:3], ims[3:]]
    lat = max(sum(i.width for _, i in r) + sp * (len(r) + 1) for r in randuri)
    o = Image.new("RGB", (lat, 2 * (h + 44) + sp), P.ARDEZIE)
    d = ImageDraw.Draw(o)
    y = 0
    for r in randuri:
        x = (lat - (sum(i.width for _, i in r) + sp * (len(r) - 1))) // 2
        for t, i in r:
            d.text((x + 4, y + 8), t, font=P.font("georgia.ttf", 22), fill=(236, 220, 186))
            o.paste(i, (x, y + 40), i)
            x += i.width + sp
        y += h + 44 + sp
    o.save(P.OUT + "/roderick_fata.png")


def tabara(nume, fisier):
    bg = P.perechea(P.padurea(), nume)                          # Elian, apoi Vale; Roderick e in fata lui Elian
    P.pune(bg, P.rgba(f"{EL}/{nume}.png"), LOC).save(f"{P.OUT}/{fisier}.png")


def main():
    patru()
    fata()
    tabara("sta", "roderick_tabara")
    tabara("doarme", "roderick_tabara_doarme")


if __name__ == "__main__":
    main()
