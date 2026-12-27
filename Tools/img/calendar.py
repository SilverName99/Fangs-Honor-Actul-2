"""
The calendar's pictures and words, from Surse/Interfata/calendar to Assets/Resources/Calendar (Tools/unity/CalendarBuilder.cs
then sets how Unity reads them). Run it again after a changed picture or text:
    python -X utf8 Tools/img/calendar.py [only the names that contain this | pagina: only the page]

Surse/Interfata/calendar:  cronologie.json (the events), luni.json (the months), imagini/<id>.jpg (1600 x 900),
                           arta/ (the page, the months' drawings; pagina_calendar.json: where things stand on the page)
Resources/Calendar:        cronologie.json, luni.json (only what the game reads), pagina.png, luni/<1..12>.png, mari/<id>.jpg
                           (one at a time in memory), mici/<id>.jpg (the day's cell), sageata.png, romb.png
                           (cut from the interface's gilded pieces), foaie.mp3 (a leaf turned: the book's sound)
"""
import json, os, shutil, sys
from PIL import Image, ImageFilter, ImageOps

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
S, D, I = R + "/Surse/Interfata/calendar/", R + "/Assets/Resources/Calendar/", R + "/Assets/Art/Interfata/"
MIC = (240, 196)   # a day's cell on the page is 208 x 172; both sides multiples of 4, as the video card's formats ask
doar = sys.argv[1] if len(sys.argv) > 1 else ""


def scrie(fisier, ce):
    with open(D + fisier, "w", encoding="utf-8", newline="\n") as f:
        json.dump(ce, f, ensure_ascii=False, indent=1)
        f.write("\n")


def umbra(im, raza=5, tarie=0.75):
    """A soft dark edge round a gilded piece, so it stands out of the velvet and of the paintings."""
    a = im.getchannel("A").filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.GaussianBlur(raza)).point(lambda v: min(255, int(v * tarie * 1.5)))
    s = Image.new("RGBA", im.size, (14, 8, 4, 0))
    s.putalpha(a)
    s.alpha_composite(im)
    return s


def cu_fir(im):
    """The page with its bar of wood made a velvet groove for the thread of time (CalendarulJocului.Firul): the gilded leaves and the
    left clasp are gone, the right one parts the Prologue from Act 1. All of it from the bar's own velvet and wood."""
    sus, jos = 1319, 1496
    petic = im.crop((772, sus, 864, jos))
    lat = petic.width
    banda = Image.new("RGBA", (im.width, jos - sus))
    for i, x in enumerate(range(0, im.width, lat)):
        banda.paste(petic if i % 2 == 0 else ImageOps.mirror(petic), (x, 0))
    # (it comes out of the wood at the two ends of the bar, and stops at the clasp and at its shadow)
    masca = Image.new("L", banda.size, 0)
    px = masca.load()
    for a, b, lin_a, lin_b in ((372, 1731, 80, 2), (1826, 2330, 2, 80)):
        for x in range(a, b):
            v = int(255 * min(1, (x - a) / lin_a, (b - x) / lin_b))
            for y in range(masca.height):
                px[x, y] = v
    # (the leather strap over the left clasp and the page's gilded corners keep their ends)
    for x in range(860, 1000):
        for y in range(0, 7):
            px[x, y] = 0
    im.paste(banda, (0, sus), masca)   # (its edge too: the clasp hung lower than the wood)
    return im


def pe_patru(im, m=10):
    """With room for its shadow, both sides multiples of 4."""
    im = im.crop(im.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox())
    w, h = [-(-(x + 2 * m) // 4) * 4 for x in im.size]
    c = Image.new("RGBA", (w, h))
    c.alpha_composite(im, ((w - im.width) // 2, (h - im.height) // 2))
    return c


for f in ("", "luni", "mari", "mici"):
    os.makedirs(D + f, exist_ok=True)

ev = json.load(open(S + "cronologie.json", encoding="utf-8"))
ev.sort(key=lambda e: (e["an"], e["luna"], e["zi"]))   # (two on the same day keep the order they are written in)
scrie("cronologie.json", {"evenimente": [{k: e[k] for k in ("id", "capitol", "an", "luna", "zi", "an_text", "popas", "titlu", "text") if e.get(k) is not None} for e in ev]})
luni = json.load(open(S + "luni.json", encoding="utf-8"))
scrie("luni.json", {"luni": [{"nume": l["nume"], "vorba": l["vorba"]} for l in luni]})

facut = 0
for e in ev:
    if doar not in e["id"]:
        continue
    sursa = S + "imagini/" + e["id"] + ".jpg"
    shutil.copyfile(sursa, D + "mari/" + e["id"] + ".jpg")
    ImageOps.fit(Image.open(sursa).convert("RGB"), MIC, Image.LANCZOS).filter(ImageFilter.UnsharpMask(0.6, 60, 0)).save(D + "mici/" + e["id"] + ".jpg", quality=95)
    facut += 1
if doar in ("", "pagina"):
    cu_fir(Image.open(S + "arta/pagina_calendar.png").convert("RGBA")).save(D + "pagina.png")
if not doar:
    for l in luni:
        shutil.copyfile(S + l["desen"], D + f"luni/{l['luna']}.png")
    shutil.copyfile(R + "/Assets/Audio/Baum/efecte/pagina.mp3", D + "foaie.mp3")
    # the head of the inventory's gilded arrow
    v = Image.open(I + "Grupul/Dreapta.png").convert("RGBA")
    v = v.crop((v.width - 112, 0, v.width, v.height))
    umbra(pe_patru(v)).save(D + "sageata.png")
    # the diamond in the middle of the interface's ornament
    o = Image.open(I + "Panou/Ornament.png").convert("RGBA")
    m = o.width // 2
    o = o.crop((m - 35, 0, m + 35, o.height))
    px = o.load()
    for y in range(o.height):   # (without the stems at its sides)
        for x in range(o.width):
            if abs(x - 35) / 35 + abs(y - o.height / 2) / (o.height / 2) > 1.06:
                px[x, y] = (0, 0, 0, 0)
    umbra(pe_patru(o, 8), 3).save(D + "romb.png")
print(f"{facut} pictures, {len(ev)} events, {len(luni)} months in {D}")
