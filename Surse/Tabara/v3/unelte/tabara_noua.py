# Tabara noua, intreaga: imaginile pentru joc si plansele, desenate din chiar cifrele jocului.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/tabara_noua.py planse [sector.txt]     cele cinci planse, in planse/
#   python -I -X utf8 Surse/Tabara/v3/unelte/tabara_noua.py joc <folder>            imaginile pentru Assets/Art/Tabara/Foc
#   python -I -X utf8 Surse/Tabara/v3/unelte/tabara_noua.py masoara [sector.txt]    cat acopera fiecare din ceilalti, si dimineata
#   python -I -X utf8 Surse/Tabara/v3/unelte/tabara_noua.py zori [cine] [folder] [sector.txt]    tabara in zori, patru planse:
#                                       padure si camp, uscat si pe ploaie; cine: "Vale,Finn" (fara, sau toti: toti sase);
#                                       folder: planse/
#
# Locurile, marimile si ordinea vin din randurile sector_tabara_loc= din Surse/Sector7/sector.txt (alt fisier: ca argument).
# Desenul e facut ca in joc (TaberaNoptii.cs, TaberaNoptii.Foc.cs): spatiu liniar, intunericul de departe, lumina focului,
# umbra de sub saltele, flacarile si trepiedul de pe camp peste cei din spatele focului.
import os
import sys
import cv2
import numpy as np
from PIL import Image

V3 = os.path.dirname(os.path.dirname(os.path.abspath(__file__))).replace("\\", "/")
RAD = os.path.dirname(os.path.dirname(os.path.dirname(V3)))
VALE = "C:/Users/axise/Desktop/Fangs&Honor Visual Novel/Actul 2/tabara/Vale"
OUT = V3 + "/planse"
W, H = 1920, 1080
IW, IH, JOS = 1774.0, 887.0, 874.0            # imaginea unui om; randul marginii din fata a saltelei
OAMENI = {"Vale": ("vale", VALE), "Fratele Elian": ("elian", V3 + "/elian"), "Finn": ("finn", V3 + "/finn"),
          "Roderick": ("roderick", V3 + "/roderick"), "Bram": ("bram", V3 + "/bram"), "Tessa": ("tessa", V3 + "/arcasa")}
VECHI = {"Kaia și Ember": "kaia"}
STARI = {"sta": "sta", "sta_ploaie": "sta ploaie", "doarme": "doarme", "doarme_ploaie": "doarme ploaie"}
FUNDALURI = ("padure", "padure_stinsa", "padure_ploaie", "camp", "camp_stinsa", "camp_ploaie", "camp_trepied")

# aceleasi cifre ca in cod
FOCUL = {"padure": (0.530, 0.502), "camp": (0.496, 0.517)}
FLACARA = (805, 405, 300, 250)
UMBRA_LAT, UMBRA_INALT, UMBRA_JOS, UMBRA_TARE = 1.14, 0.20, 0.010, 0.88   # fata de latimea imaginii
RECE = (0.36, 0.48, 0.70)                              # focul stins
RECE_PLOAIE = (0.40, 0.51, 0.63)                       # focul stins, sub nori: noaptea e cenusie, nu albastra
CALD = (0.95, 0.92, 0.89)                              # la foc: pictati deja in lumina lui, doar putin mai jos
CERC = (2200, 1400, 0.42)                              # lumina focului scade spre margini, si pe oameni: latime, inaltime, tarie
PANOU_SUS = 724
# dimineata (m_Zori = 1): focul e stins, intunericul de departe scade la o cincime, ceata s-a ridicat
ZORI_INTUNERIC = 0.2
SEARA_IN_ZORI = (0.72, 0.84, 1.00)                     # imaginile de seara, racite (cine n-are inca imagine de dimineata)
SEARA_IN_ZORI_PLOAIE = (0.88, 0.94, 1.00)
TARE_IN_ZORI = (1.02, 1.08, 1.20)                      # si materialul lor (l.tare, TaberaNoptii.Etichete.cs): mai mult albastru
# imaginile de dimineata, pictate deja in lumina zorilor: tonul intreg, cu materialul alb (l.tare = 1, 1, 1 pentru ele)
TON_ZORI = (0.95, 0.97, 1.00)
TON_ZORI_PLOAIE = (0.93, 0.97, 1.00)
DIMINEATA = {n: V3 + "/vale" if s == VALE else s for n, (_, s) in OAMENI.items()}


def lin(c):
    c = np.asarray(c, np.float32)
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).astype(np.float32)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055)


def citeste(cale):
    """Locurile din sector.txt: {teren: [(nume, x, y, latime), ...]}, in ordinea desenarii."""
    loc = {}
    for r in open(cale, encoding="utf-8"):
        if r.startswith("sector_tabara_loc="):
            f = [x.strip() for x in r.split("=", 1)[1].split("|")]
            loc.setdefault(f[0], []).append((f[1], *map(float, f[2:])))
    if not loc:
        sys.exit("niciun rand sector_tabara_loc= in " + cale)
    return loc


def mic(cale, w, h):
    """Micsorat pe suprafata, cu culoarea inmultita cu transparenta, ca marginile sa ramana curate."""
    p = np.array(Image.open(cale).convert("RGBA")).astype(np.float32) / 255.0
    p[..., :3] *= p[..., 3:4]
    a = cv2.resize(p, (w, h), interpolation=cv2.INTER_AREA)
    a[..., :3] = np.where(a[..., 3:4] > 1e-3, a[..., :3] / np.maximum(a[..., 3:4], 1e-3), 0)
    return np.clip(a, 0, 1)


def umbra():
    """Umbra de sub o saltea: forma saltelei, moale; mai mare decat imaginea unui om (UMBRA_LAT, UMBRA_INALT)."""
    w, h = 512, 128
    m = np.zeros((h, w), np.float32)
    k = w / UMBRA_LAT                                  # latimea imaginii omului, in pixelii umbrei
    mx, jos = w / 2, h * 0.62
    q = np.array([[mx - 0.494 * k, jos], [mx + 0.494 * k, jos], [mx + 0.44 * k, jos - 0.085 * k], [mx - 0.44 * k, jos - 0.085 * k]])
    cv2.fillPoly(m, [np.round(q * 16).astype(np.int32)], 1.0, cv2.LINE_AA, 4)
    s = cv2.GaussianBlur(m, (0, 0), 2.2) * 0.62 + cv2.GaussianBlur(m, (0, 0), 9.0) * 0.55
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)     # marginile fisierului, curat transparente
    margine = np.clip(np.minimum(np.minimum(xx, w - 1 - xx), np.minimum(yy, h - 1 - yy)) / 10.0, 0, 1)
    return np.dstack([np.zeros((h, w, 3), np.float32), np.clip(s, 0, 1) * margine])


def salveaza(a, cale):
    Image.fromarray(np.round(np.clip(a, 0, 1) * 255).astype(np.uint8), "RGBA").save(cale, optimize=True)


def dimineata_pentru_joc(cale):
    """O imagine de dimineata, la 1024 latime si atat de inalta cat e pictata; peste 512, cu randuri goale deasupra, pana la 1024:
    Unity comprima o imagine cu copii mai mici ale ei (mipmaps) doar daca laturile ii sunt puteri ale lui 2. Salteaua ramane
    jos, pe acelasi rand, deci in joc se vede la fel, cu sau fara randurile goale."""
    w, h = Image.open(cale).size
    a = mic(cale, 1024, round(1024 * h / w))
    return np.pad(a, (((512 if a.shape[0] <= 512 else 1024) - a.shape[0], 0), (0, 0), (0, 0)))


def pentru_joc(folder):
    """Imaginile din Assets/Art/Tabara/Foc: oamenii la 1024x512, cei de dimineata la 1024x512 sau 1024x1024, umbra, fundalurile
    neatinse."""
    os.makedirs(folder, exist_ok=True)
    for nume, (id_, sursa) in OAMENI.items():
        for s, f in STARI.items():
            salveaza(mic(f"{sursa}/{f}.png", 1024, 512), f"{folder}/{id_}_{s}.png")
        for ploaie in ("", "_ploaie"):
            cale = f"{DIMINEATA[nume]}/dimineata{ploaie.replace('_', ' ')}.png"
            if os.path.exists(cale):
                salveaza(dimineata_pentru_joc(cale), f"{folder}/{id_}_dimineata{ploaie}.png")
    salveaza(umbra(), folder + "/umbra.png")
    for f in FUNDALURI:
        with open(f"{V3}/fundal/{f}.png", "rb") as a, open(f"{folder}/{f}.png", "wb") as b:
            b.write(a.read())
    print(len(os.listdir(folder)), "fisiere in", folder)


# ---------------------------------------------------------------- desenul, ca in joc
def peste(b, rgb, alfa, x0, y0, w, h):
    """O imagine (rgb liniar, alfa) intinsa pe dreptunghiul dat, cu fractii de pixel, amestecata in spatiu liniar."""
    ih, iw = alfa.shape
    if w < iw:                                         # micsorat: ca mipmap-urile
        nw, nh = max(1, round(w)), max(1, round(h))
        p = cv2.resize(np.dstack([rgb * alfa[..., None], alfa]), (nw, nh), interpolation=cv2.INTER_AREA)
    else:
        nw, nh, p = iw, ih, np.dstack([rgb * alfa[..., None], alfa])
    m = np.float32([[w / nw, 0, x0 + 0.5 * w / nw - 0.5], [0, h / nh, y0 + 0.5 * h / nh - 0.5]])
    s = cv2.warpAffine(p, m, (W, H), flags=cv2.INTER_LINEAR)
    b[:] = b * (1 - s[..., 3:4]) + s[..., :3]
    return s[..., 3]


def pata(n=256):
    v = (np.arange(n, dtype=np.float32) + 0.5) / n * 2 - 1
    r = np.clip(np.sqrt(v[None] ** 2 + v[:, None] ** 2), 0, 1)
    return (1 - r * r) ** 2


def departe(n=256):
    v = (np.arange(n, dtype=np.float32) + 0.5) / n * 2 - 1
    t = np.clip((np.sqrt(v[None] ** 2 + v[:, None] ** 2) - 0.12) / 0.83, 0, 1)
    return t * t * (3 - 2 * t)


def uni(c, alfa):
    return np.broadcast_to(lin(c), alfa.shape + (3,)).copy()


_mem = {}


def _om(nume, stare):
    k = (nume, stare)
    if k not in _mem:
        id_, sursa = OAMENI[nume]
        _mem[k] = mic(f"{sursa}/{STARI[stare]}.png", 1024, 512)
    return _mem[k]


def cadru(x, y, w):
    """Dreptunghiul imaginii unui om: mijlocul ei la x, marginea din fata a saltelei pe randul y."""
    return x - w / 2, y - w * JOS / IW, w, w * IH / IW


def tabara(loc, teren, cine, stare, ploua=False, stins=False, foc=1.0):
    """loc: ce da citeste(); teren: padure sau camp; stare: sta sau doarme."""
    f = ("_stinsa" if stins else "") + ("_ploaie" if ploua else "")
    b = lin(np.array(Image.open(f"{V3}/fundal/{teren}{f}.png").convert("RGB")) / 255.0)
    fx, fy = FOCUL[teren][0] * W, FOCUL[teren][1] * H
    d, p = departe(), pata()
    peste(b, uni((0.02, 0.02, 0.05), d), d * (0.30 if ploua else 0.22), fx - 1700, fy - 1150, 3400, 2300)
    arde = 0.0 if stins else 0.6 if ploua else 1.0
    mare = 0.7 if ploua else 1.0
    peste(b, uni((1, 0.6, 0.26), p), p * arde * 0.145, fx - 350 * mare, fy + 20 - 180 * mare, 700 * mare, 360 * mare)
    peste(b, uni((1, 0.72, 0.35), p), p * arde * 0.10, fx - 130 * mare, fy - 85 * mare, 260 * mare, 170 * mare)
    u = umbra()[..., 3]
    masti = []

    def flacari():
        if teren == "camp" and not ploua and not stins:
            fl = np.array(Image.open(f"{RAD}/Assets/Art/Tabara/CampFlacara.png").convert("RGBA")).astype(np.float32) / 255.0
            peste(b, lin(fl[..., :3]), fl[..., 3], *FLACARA)
            tr = np.array(Image.open(f"{V3}/fundal/camp_trepied.png").convert("RGBA")).astype(np.float32) / 255.0
            peste(b, lin(tr[..., :3]), tr[..., 3], 0, 0, W, H)

    for nume, *cifre in loc[teren]:
        if nume == "foc":
            flacari()
            continue
        if nume not in cine:
            continue
        x, y, w = cifre
        ul, uh = w * UMBRA_LAT, w * UMBRA_INALT
        if nume in OAMENI:
            peste(b, uni((0, 0, 0), u), u * UMBRA_TARE, x - ul / 2, y + w * UMBRA_JOS - uh * 0.62, ul, uh)
        else:
            peste(b, uni((0, 0, 0), p), p * 0.6, x - w / 2, y - 0.06 * w - uh / 2, w, uh)
        stare_ = stare + ("_ploaie" if ploua else "")
        if nume in OAMENI:
            s, ton, c = _om(nume, stare_), (RECE_PLOAIE if ploua else RECE) if stins else CALD, cadru(x, y, w)
        else:                                          # imaginile vechi (Kaia si Ember), taiate la cat e desenat
            s = np.array(Image.open(f"{RAD}/Assets/Art/Tabara/Oameni/{VECHI[nume]}_{stare_}.png").convert("RGBA")).astype(np.float32) / 255.0
            h = w * s.shape[0] / s.shape[1]
            ton = (0.42, 0.47, 0.60) if stins else np.array((0.93, 0.85, 0.77)) * (0.85 if ploua else 1)
            c = (x - w / 2, y - h, w, h)
        masti.append((nume, peste(b, lin(s[..., :3]) * lin(ton), s[..., 3], *c)))
    lat, inalt, tarie = CERC
    peste(b, uni((0.02, 0.02, 0.05), d), d * tarie * arde, fx - lat / 2, fy - inalt / 2, lat, inalt)
    im = Image.fromarray(np.round(srgb(b) * 255).astype(np.uint8))
    return im, masti


def _dimineata(nume, ploua):
    """Imaginea de dimineata a unui om, la marimea din joc (1024 latime, cat e de inalta), sau None daca n-o are inca."""
    cale = f"{DIMINEATA[nume]}/dimineata{' ploaie' if ploua else ''}.png"
    if not os.path.exists(cale):
        return None
    k = (cale, os.path.getmtime(cale))
    if k not in _mem:
        w, h = Image.open(cale).size
        _mem[k] = mic(cale, 1024, round(1024 * h / w))
    return _mem[k]


def zori(loc, teren, cine, ploua=False, ton=None):
    """Pagina "Dimineata", dupa ce s-a ridicat ceata: cine are imagine de dimineata, cu ea; ceilalti, cu cea de seara."""
    b = lin(np.array(Image.open(f"{RAD}/Assets/Resources/Tabara/{teren}_zori{'_ploaie' if ploua else ''}.png").convert("RGB")) / 255.0)
    fx, fy, d = FOCUL[teren][0] * W, FOCUL[teren][1] * H, departe()
    peste(b, uni((0.02, 0.02, 0.05), d), d * (0.30 if ploua else 0.22) * ZORI_INTUNERIC, fx - 1700, fy - 1150, 3400, 2300)
    u, masti = umbra()[..., 3], []
    for nume, *cifre in loc[teren]:
        if nume not in cine or nume not in OAMENI:
            continue
        x, y, w = cifre
        ul, uh = w * UMBRA_LAT, w * UMBRA_INALT
        peste(b, uni((0, 0, 0), u), u * UMBRA_TARE, x - ul / 2, y + w * UMBRA_JOS - uh * 0.62, ul, uh)
        s, t = _dimineata(nume, ploua), lin(ton or (TON_ZORI_PLOAIE if ploua else TON_ZORI))
        if s is None:
            s = _om(nume, "sta_ploaie" if ploua else "sta")
            t = lin(SEARA_IN_ZORI_PLOAIE if ploua else SEARA_IN_ZORI) * np.float32(TARE_IN_ZORI) ** 2.2
        h = w * s.shape[0] / s.shape[1]                # inaltimea e a imaginii; salteaua sta pe acelasi rand
        masti.append((nume, peste(b, np.clip(lin(s[..., :3]) * t, 0, 1), s[..., 3], x - w / 2, y + w * (IH - JOS) / IW - h, w, h)))
    return Image.fromarray(np.round(srgb(b) * 255).astype(np.uint8)), masti


def planse_zori(cine, folder, sector=None):
    os.makedirs(folder, exist_ok=True)
    loc = citeste(sector or RAD + "/Surse/Sector7/sector.txt")
    for teren in ("padure", "camp"):
        for ploua in (False, True):
            im = zori(loc, teren, cine, ploua)[0]
            cale = f"{folder}/dimineata_{teren}{'_ploaie' if ploua else ''}.png"
            (cu_ploaie(im) if ploua else im).save(cale)
            print(cale)


def cu_ploaie(im):
    """Picaturile din joc, ca idee (acolo cad)."""
    r = np.random.default_rng(7)
    s = np.zeros((H, W), np.float32)
    for n, l0, l1, t in ((1500, 10, 32, 0.20), (420, 18, 58, 0.13)):
        q = np.zeros((H, W), np.uint8)
        for _ in range(n):
            x, y, l = r.uniform(0, W), r.uniform(-30, H), r.uniform(l0, l1)
            cv2.line(q, (int(x), int(y)), (int(x - l * 0.24), int(y + l)), 255, 1, cv2.LINE_AA)
        s = np.maximum(s, q / 255.0 * t)
    a = lin(np.array(im) / 255.0)
    return Image.fromarray(np.round(srgb(a * (1 - s[..., None]) + lin(np.array([200, 215, 235]) / 255.0) * s[..., None]) * 255).astype(np.uint8))


def main():
    a = sys.argv[1:]
    if a and a[0] == "zori":
        cine = [x.strip() for x in a[1].split(",")] if len(a) > 1 and a[1] != "toti" else list(OAMENI)
        return planse_zori(cine, a[2].rstrip("/") if len(a) > 2 else OUT, a[3] if len(a) > 3 else None)
    if not a or a[0] not in ("planse", "joc", "masoara"):
        print(__doc__ or open(__file__, encoding="utf-8").read().split("import os")[0])
        return
    if a[0] == "joc":
        return pentru_joc(a[1].rstrip("/"))
    loc = citeste(a[1] if len(a) > 1 else RAD + "/Surse/Sector7/sector.txt")
    if a[0] == "masoara":
        return masoara(loc)
    toti = list(OAMENI)
    tabara(loc, "padure", toti, "sta")[0].save(OUT + "/tabara_noua_1_stau.png")
    tabara(loc, "padure", toti, "doarme")[0].save(OUT + "/tabara_noua_2_dorm.png")
    cu_ploaie(tabara(loc, "padure", toti, "sta", ploua=True)[0]).save(OUT + "/tabara_noua_3_ploaie.png")
    tabara(loc, "camp", toti, "sta")[0].save(OUT + "/tabara_noua_4_camp.png")
    tabara(loc, "padure", toti[:3], "sta")[0].save(OUT + "/tabara_noua_5_trei.png")


def masoara(loc):
    """Cat din fiecare om e ascuns de cei desenati dupa el, si cat de jos ajunge fiecare."""
    for teren in loc:
        for ploua in (False, True):
            for stare in ("sta", "doarme", "dimineata"):
                _, m = zori(loc, teren, list(OAMENI), ploua) if stare == "dimineata" else tabara(loc, teren, list(OAMENI), stare, ploua)
                r = []
                for i, (n, a) in enumerate(m):
                    sus = np.zeros((H, W), np.float32)
                    for _, c in m[i + 1:]:
                        sus = np.maximum(sus, c)
                    cel = [k for k, c in m[i + 1:] if (np.minimum(c, a) > 0.5).sum() > 0.01 * (a > 0.5).sum()]
                    r.append(f"{n} {100 * (np.minimum(sus, a) > 0.5).sum() / (a > 0.5).sum():.0f}%"
                             + (f" ({', '.join(cel)})" if cel else "") + f" pana la {np.where(a > 0.5)[0].max()}")
                print(teren, "ploaie" if ploua else "uscat", stare, "|", "; ".join(r))
    print("panoul taberei incepe la randul", PANOU_SUS)


if __name__ == "__main__":
    main()
