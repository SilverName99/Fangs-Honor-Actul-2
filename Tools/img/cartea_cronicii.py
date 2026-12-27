"""Piesele cărții de la „Joc nou” („Cronica Aldariei”), făcute doar din desene care există: Assets/Resources/Cartea/.

    <python> -I -X utf8 Tools/img/cartea_cronicii.py            (din rădăcina proiectului)

- pagina_stanga.png, pagina_dreapta.png: foaia de deasupra, tăiată din Actul1/Cartea.png pe marginea ei zdrențuită
  (740 × 1000 de pixeli din imaginea cărții, de la cotor spre afară). Foaia care se întoarce e chiar hârtia desenată
  acolo, deci, așezată la loc, nu se vede nicio trecere.
- harta_stanga.png, harta_dreapta.png: harta Aldenorului din joc (Assets/Art/Aldenor/fundal.png), pe cele două foi, cu
  marginea stinsă în hârtie și cu umbra cotorului peste ea. Dacă se schimbă harta, se rulează din nou.
- semn_capitol.png, semn_parte.png: semnele de carte de pe margine: catifeaua steagului de pe masă, cu chenar auriu, și
  hârtie. Se întind din mijloc (9 felii: marginile sunt în Tools/unity/MeniuBuilder.cs).
- Actul1/ui_meniu_masa.png: masa meniului (Surse/Revizie25dec/meniu.py), cu harta mutată puțin spre dreapta: cartea are
  acum mărimea din Actul 1, mai mică decât cea după care fusese tăiată harta, și marginea tăieturii se vedea lângă cotor.
"""
import os
import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFilter

A = 'Assets/Resources/Actul1/'
IESE = 'Assets/Resources/Cartea/'
COTOR, LAT, SUS, INALT = 866, 740, 32, 1000   # foaia, în pixelii lui Cartea.png (aceleași numere în Cronica.cs)

# marginea foii de deasupra, în pixelii lui Cartea.png (urmărită cu ochiul pe mărire de 4 ori)
DREAPTA = [(866, 74), (877, 67), (894, 57), (934, 45), (986, 38), (1060, 36.5), (1147, 39.5), (1170, 41), (1232, 38.5), (1318, 42), (1433, 45),
           (1548, 46.5), (1575, 50), (1588, 60), (1594, 87), (1593, 173), (1593, 240), (1596.5, 313), (1600, 373), (1598, 433), (1601, 513),
           (1600, 600), (1598.5, 687), (1594, 720), (1600, 753), (1602.5, 853), (1602, 920), (1602, 973), (1597, 1000), (1585, 1010), (1571, 1013),
           (1508, 1016), (1496, 1018.5), (1433, 1018), (1370, 1015.5), (1319, 1019), (1227, 1015.5), (1112, 1017), (1055, 1011.5), (1026, 1014),
           (998, 1011.5), (917, 1016), (894, 1022), (880, 1026), (866, 1021)]
STANGA = [(866, 72), (860, 66), (834, 56), (781, 42), (723, 37.5), (642, 39), (607, 42), (584, 39.5), (555, 40), (503, 41), (416, 42.5), (300, 44),
          (242, 47), (158, 50), (153, 60), (141, 87), (138.5, 200), (137, 267), (133.5, 320), (136, 360), (131.5, 420), (133.5, 500), (138.5, 577),
          (131.5, 620), (131, 687), (136, 740), (131.5, 820), (133.5, 887), (136, 973), (150, 1005), (156, 1008), (207, 1012), (230, 1017), (300, 1017),
          (317, 1019), (416, 1020), (451, 1017.5), (532, 1019), (567, 1014), (596, 1016), (665, 1013), (706, 1015), (764, 1013.5), (810, 1016),
          (845, 1024), (858, 1024), (866, 1019)]


def masca(puncte, x0):
    k = 4
    m = Image.new('L', (LAT * k, INALT * k), 0)
    ImageDraw.Draw(m).polygon([((x - x0) * k, (y - SUS) * k) for x, y in puncte], fill=255)
    return m.resize((LAT, INALT), Image.LANCZOS).filter(ImageFilter.GaussianBlur(0.7))


def pagini():
    carte = Image.open(A + 'Cartea.png').convert('RGBA')
    for nume, puncte, x0 in (('dreapta', DREAPTA, COTOR), ('stanga', STANGA, COTOR - LAT)):
        p = carte.crop((x0, SUS, x0 + LAT, SUS + INALT)).convert('RGB')
        p.putalpha(masca(puncte, x0))
        p.save(f'{IESE}pagina_{nume}.png')


def harta():
    """Harta întreagă pe foi, înmulțită cu lumina hârtiei. Marginea se stinge neregulat pe o fâșie în plus (harta oglindită
    puțin peste marginea ei), ca numele scrise lângă margine să rămână întregi."""
    carte = np.asarray(Image.open(A + 'Cartea.png').convert('RGB')).astype(float) / 255
    w, h0, P = 1304, 733, 24
    W, H = w + 2 * P, h0 + 2 * P
    x0, y0 = COTOR - W // 2, SUS + (INALT - H) // 2 - 14
    h = np.asarray(Image.open('Assets/Art/Aldenor/fundal.png').convert('RGB').resize((w, h0), Image.LANCZOS)).astype(float) / 255
    h = np.pad(h, ((P, P), (P, P), (0, 0)), 'reflect')
    hartie = carte[y0:y0 + H, x0:x0 + W]
    lum = np.asarray(Image.fromarray((hartie.mean(2) * 255).astype('uint8')).filter(ImageFilter.GaussianBlur(1.2))).astype(float) / 255
    umbra = np.clip(lum / np.percentile(lum, 70), 0.25, 1.12)[..., None]
    c = h * umbra * np.array([1.05, 1.0, 0.9])                      # hârtia încălzește culorile
    # marginea: o distanță până la margine, tulburată de un zgomot moale, ca o culoare întinsă cu pensula
    rng = np.random.default_rng(7)
    z = sum(np.asarray(Image.fromarray((rng.random((H // p + 2, W // p + 2)) * 255).astype('uint8')).resize((W, H), Image.BICUBIC)).astype(float) / 255 * g
            for p, g in ((60, 0.5), (22, 0.3), (7, 0.2)))
    y, x = np.mgrid[0:H, 0:W]
    d = np.minimum(np.minimum(x, W - 1 - x), np.minimum(y, H - 1 - y)).astype(float)
    a = np.clip((d - 26 * z) / 12, 0, 1)
    a = a * a * (3 - 2 * a) * 0.97
    tot = np.zeros((INALT, 2 * LAT, 4))
    oy, ox = y0 - SUS, x0 - (COTOR - LAT)
    tot[oy:oy + H, ox:ox + W] = np.dstack([np.clip(c, 0, 1), a])
    # nimic din culoare sub un punct gol (altfel marginea ar trage spre negru)
    gol = tot[..., 3] <= 0.002
    tot[gol, :3] = (0.86, 0.7, 0.45)
    im = Image.fromarray((tot * 255 + 0.5).astype('uint8'), 'RGBA')
    im.crop((0, 0, LAT, INALT)).save(IESE + 'harta_stanga.png')
    im.crop((LAT, 0, 2 * LAT, INALT)).save(IESE + 'harta_dreapta.png')


def forma(w, h, k, varf):
    """O fâșie dreaptă la stânga, cu capătul din dreapta tăiat în coadă de rândunică (varf > 0) sau rotunjit."""
    m = Image.new('L', (w * k, h * k), 0)
    d = ImageDraw.Draw(m)
    s, j, dr = 7 * k, (h - 9) * k, (w - 8) * k
    if varf:
        d.polygon([(0, s), (dr, s), (dr - varf * k, (s + j) / 2), (dr, j), (0, j)], fill=255)
    else:
        d.rounded_rectangle((-40 * k, s, dr, j), radius=13 * k, fill=255)
    return m


def semn(nume, w, h, textura, varf, linie, lumina):
    k = 4
    m = forma(w, h, k, varf)
    mic = m.resize((w, h), Image.LANCZOS)
    tex = np.asarray(textura.resize((w, h), Image.LANCZOS).convert('RGB')).astype(float) / 255
    y = np.linspace(0, 1, h)[:, None, None]
    tex = np.clip(tex * (1 + lumina * (0.5 - y) * 1.1), 0, 1)
    im = Image.fromarray((tex * 255).astype('uint8')).convert('RGBA')
    # linia de aur, trasă înăuntrul marginii
    def inauntru(px):
        return m.filter(ImageFilter.MinFilter(2 * int(px * k / 2) * 2 // 2 + 1 | 1))
    a, b = inauntru(2.6), inauntru(5.0)
    chenar = ImageChops.subtract(a, b).resize((w, h), Image.LANCZOS)
    aur = Image.new('RGBA', (w, h), linie)
    im = Image.composite(aur, im, chenar.point(lambda v: int(v * linie[3] / 255)))
    # muchia de jos mai închisă, cea de sus prinsă de lumină
    margine = ImageChops.subtract(m, inauntru(1.6)).resize((w, h), Image.LANCZOS)
    im = Image.composite(Image.new('RGBA', (w, h), (40, 22, 8, 255)), im, margine.point(lambda v: int(v * 0.55)))
    im.putalpha(mic)
    # umbra lui pe masă, moale
    u = Image.new('L', (w, h), 0)
    u.paste(mic, (2, 5))
    u = u.filter(ImageFilter.GaussianBlur(3)).point(lambda v: int(v * 0.6))
    iese = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    iese.putalpha(u)
    iese.alpha_composite(im)
    iese.save(f'{IESE}{nume}.png')


def catifea(w, h):
    """Albastrul steagului de pe masă: o catifea cu ape moi și fir mărunt."""
    rng = np.random.default_rng(3)
    ape = np.asarray(Image.fromarray((rng.random((4, 9)) * 255).astype('uint8')).resize((w, h), Image.BICUBIC)).astype(float)[..., None] / 255
    fir = rng.random((h, w, 1)) - 0.5
    return Image.fromarray((np.clip(np.array([0.10, 0.165, 0.33]) * (0.72 + 0.5 * ape + 0.16 * fir), 0, 1) * 255).astype('uint8'))


def hartie(w, h):
    c = Image.open(A + 'Cartea.png').convert('RGB').crop((1010, 330, 1010 + 2 * w, 330 + 2 * h)).resize((w, h), Image.LANCZOS)
    return Image.fromarray(np.clip(np.asarray(c).astype(float) * np.array([0.93, 0.89, 0.8]), 0, 255).astype('uint8'))


def masa(spre_dreapta=36):
    act1 = os.path.expanduser('~/Desktop/Fangs&Honor Visual Novel/Actul 1/Interfata/Prologul/ui_prolog_masa.png')
    goala = np.asarray(Image.open(act1).convert('RGB').resize((1920, 1080), Image.LANCZOS)).astype(float)
    plina = np.asarray(Image.open('Surse/Revizie25dec/meniu/masa_actul2_cu_cartea.png').convert('RGB')).astype(float)
    x0, x1, y0, y1 = 860, 1091, 215, 850   # harta, cu umbra ei; dedesubt e sabia, care rămâne
    dif = np.abs(plina - goala).mean(2)[y0:y1, x0:x1]
    a = np.asarray(Image.fromarray(np.clip(dif * 3, 0, 255).astype('uint8')).filter(ImageFilter.GaussianBlur(3))).astype(float) / 255
    # harta întreagă, fără găuri unde culoarea ei seamănă cu lemnul
    plin = Image.fromarray(((a > 0.25) * 255).astype('uint8')).filter(ImageFilter.MaxFilter(15)).filter(ImageFilter.MinFilter(15))
    a = np.maximum(np.clip((a - 0.08) / 0.4, 0, 1), np.asarray(plin.filter(ImageFilter.GaussianBlur(1.5))).astype(float) / 255)[..., None]
    iese = plina.copy()
    iese[y0:y1, x0:x1] = goala[y0:y1, x0:x1]
    n0, n1 = x0 + spre_dreapta, x1 + spre_dreapta
    iese[y0:y1, n0:n1] = iese[y0:y1, n0:n1] * (1 - a) + plina[y0:y1, x0:x1] * a
    Image.fromarray(np.clip(iese + 0.5, 0, 255).astype('uint8')).save(A + 'ui_meniu_masa.png')


def main():
    os.makedirs(IESE, exist_ok=True)
    masa()
    pagini()
    harta()
    semn('semn_capitol', 200, 66, catifea(200, 66), 15, (233, 188, 92, 255), 0.75)
    semn('semn_parte', 160, 54, hartie(160, 54), 0, (150, 98, 38, 150), 0.25)
    print('gata:', ', '.join(sorted(f for f in os.listdir(IESE) if f.endswith('.png'))))


main()
