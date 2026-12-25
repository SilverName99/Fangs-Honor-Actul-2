# Plansa de dimineata a unui om: seara langa dimineata, pe acelasi fond, si dedesubt tabara in zori, la marimea din joc.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_dimineata.py Vale FISIER.jpg [ploaie] [camp]
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_dimineata.py Vale FISIER.jpg amandoua [camp]     uscat si, dedesubt, pe ploaie
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_dimineata.py toti FISIER.jpg       toti sase, cate un rand: seara, dimineata,
#                                                                                      dimineata pe ploaie
#
# Doar imaginea finita a omului (dimineata.png, dimineata ploaie.png) si tabara_noua.py; nimic nu se schimba in ele.
import os
import sys
from PIL import Image, ImageDraw, ImageFont

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dimineata_tabara as D                                    # noqa: E402
import tabara_noua as T                                         # noqa: E402

CE_FAC = {"Vale": ("își strânge cureaua cizmei, încă adormit", "la fel, cu mantaua și gluga"),
          "Fratele Elian": ("se roagă, cu cădelnița mică în față", "sub manta, fără cădelniță"),
          "Finn": ("se întinde și cască", "la fel, cu mantaua și gluga"),
          "Roderick": ("își strânge ranița, gata înaintea tuturor", "la fel, cu mantaua și gluga"),
          "Bram": ("își leagă basmaua la ceafă", "își trage gluga peste basma"),
          "Tessa": ("își împletește coada", "îi leagă capătul, scos din glugă")}
SCRIS = {"Vale": "Vale", "Fratele Elian": "Fratele Elian", "Finn": "Finn", "Roderick": "Roderick", "Bram": "Bram", "Tessa": "Tessa"}


def plansa(cine, cale, ploua=False, teren="padure"):
    marg, sus, lat, fond, cerneala = 24, 58, 1920, (44, 47, 56), (236, 220, 186)
    f = ImageFont.truetype("C:/Windows/Fonts/georgia.ttf", 27)
    pl = " ploaie" if ploua else ""
    seara = D.deschide(f"{T.OAMENI[cine][1]}/sta{pl}.png")
    dim = D.deschide(f"{T.DIMINEATA[cine]}/dimineata{pl}.png")
    w = (lat - marg) // 2
    inalt = max(seara.shape[0], dim.shape[0])
    ims = []
    for a in (seara, dim):                                      # salteaua pe acelasi rand la amandoua
        b = Image.new("RGBA", (D.W, inalt), D.FOND + (255,))
        b.alpha_composite(Image.fromarray(a), (0, inalt - a.shape[0]))
        ims.append(b.convert("RGB").resize((w, round(w * inalt / D.W)), Image.LANCZOS))
    h = ims[0].height
    t = T.zori(T.citeste(T.RAD + "/Surse/Sector7/sector.txt"), teren, [cine], ploua)[0]
    t = (T.cu_ploaie(t) if ploua else t).crop((0, 0, 1920, T.PANOU_SUS))
    o = Image.new("RGB", (lat + 2 * marg, sus + h + sus + t.height + marg), fond)
    d = ImageDraw.Draw(o)
    pe = ", pe ploaie" if ploua else ""
    for i, (im, ce) in enumerate(zip(ims, ("seara", "dimineața"))):
        x = marg + i * (w + marg)
        d.text((x + 4, 16), f"{SCRIS[cine]}, {ce}{pe}", font=f, fill=cerneala)
        o.paste(im, (x, sus))
    unde = "în pădure" if teren == "padure" else "pe câmp"
    d.text((marg + 4, sus + h + 16), f"Tabăra {unde}, în zori{pe}, la mărimea din joc: {SCRIS[cine]}, pe locul de aseară", font=f, fill=cerneala)
    o.paste(t, (marg, 2 * sus + h))
    if cale:
        o.save(cale, quality=93, subsampling=0)
        print(cale, o.size)
    return o


def amandoua(cine, cale, teren="padure"):
    a, b = plansa(cine, None, False, teren), plansa(cine, None, True, teren)
    o = Image.new("RGB", (a.width, a.height + b.height), a.getpixel((0, 0)))
    o.paste(a, (0, 0))
    o.paste(b, (0, a.height))
    o.save(cale, quality=92, subsampling=0)
    print(cale, o.size)


def toti(cale):
    marg, sus, fond, cerneala, stins = 26, 50, (44, 47, 56), (236, 220, 186), (178, 172, 160)
    w = (2600 - 4 * marg) // 3
    f, g = (ImageFont.truetype("C:/Windows/Fonts/" + x + ".ttf", 25) for x in ("georgiab", "georgia"))
    randuri = []
    for cine, (ce, uda) in CE_FAC.items():
        im = [D.deschide(f"{T.OAMENI[cine][1]}/sta.png")] + [D.deschide(f"{T.DIMINEATA[cine]}/dimineata{x}.png") for x in ("", " ploaie")]
        inalt = max(a.shape[0] for a in im)
        h = round(w * inalt / D.W)
        r = Image.new("RGB", (2600, sus + h + 14), fond)
        d = ImageDraw.Draw(r)
        for i, (a, titlu, vorba) in enumerate(zip(im, (SCRIS[cine] + ", seara", "Dimineața", "Pe ploaie"), ("", ": " + ce, ": " + uda))):
            x = marg + i * (w + marg)
            b = Image.new("RGBA", (D.W, inalt), D.FOND + (255,))
            b.alpha_composite(Image.fromarray(a), (0, inalt - a.shape[0]))               # salteaua pe acelasi rand la toate trei
            r.paste(b.convert("RGB").resize((w, h), Image.LANCZOS), (x, sus))
            d.text((x + 2, 12), titlu, font=f, fill=cerneala)
            d.text((x + 2 + d.textlength(titlu, font=f), 12), vorba, font=g, fill=stins)
        randuri.append(r)
    o = Image.new("RGB", (2600, sum(r.height for r in randuri) + marg), fond)
    y = 6
    for r in randuri:
        o.paste(r, (0, y))
        y += r.height
    o.save(cale, quality=91, subsampling=0)
    print(cale, o.size)


if __name__ == "__main__":
    if len(sys.argv) < 3:
        sys.exit("cine si unde: planse_dimineata.py Vale FISIER.jpg [ploaie] [camp]")
    teren = "camp" if "camp" in sys.argv[3:] else "padure"
    if sys.argv[1] == "toti":
        toti(sys.argv[2])
    elif "amandoua" in sys.argv[3:]:
        amandoua(sys.argv[1], sys.argv[2], teren)
    else:
        plansa(sys.argv[1], sys.argv[2], "ploaie" in sys.argv[3:], teren)
