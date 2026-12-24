# Fundalurile taberei fara nimeni si fara culcusuri: doar focul si oala pe trepied (decis de autor, 19 decembrie 2026).
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/fundaluri_tabara.py [plansa]
#
# Padurea e imaginea autorului (Actul 2/tabara/padure.png). Celelalte se fac din originalele din Surse/Tabara/v3/generate/
# (fundal_*.png); fundal_camp_fara_trepied.png e Camp.png din joc, dinainte de trepied. Reteta, cu prompturile: Surse/Tabara/v3/fundal/RETETA.md.
import os
import subprocess
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
UNELTE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, UNELTE)
import planse_elian as pe                                              # padurea(): cum se taie imaginea autorului

V3 = os.path.dirname(UNELTE)
PROIECT = os.path.dirname(os.path.dirname(os.path.dirname(V3)))
GEN, OUT = V3 + "/generate", V3 + "/fundal"
JOC, VECHI = PROIECT + "/Assets/Art/Tabara", PROIECT + "/Surse/Tabara/generate"
W, H = 1920, 1080
LUM = np.array([0.2126, 0.7152, 0.0722], np.float32)

# trepiedul din padurea autorului, pus pe campie: cu 15% mai mare (atat e mai mare si inelul de pietre de acolo),
# cu mijlocul lemnelor din padure (1018, 565) peste cel de pe campie (957, 578)
K = 1.15
PUS = np.float32([[K, 0, 957 - K * 1018], [0, K, 578 - K * 565]])


def citeste(cale):
    return np.array(Image.open(cale).convert("RGB").resize((W, H), Image.LANCZOS)).astype(np.float32)


def scrie(a, nume):
    a = np.clip(np.round(a), 0, 255).astype(np.uint8)
    Image.fromarray(a, "RGBA" if a.shape[2] == 4 else "RGB").save(f"{OUT}/{nume}.png", optimize=True)


def aliniata(baza_png, nume):
    """Originalul generat, pus exact peste baza lui cu unealta proiectului (Tools/img/aliniaza.py)."""
    tmp = os.path.join(os.environ.get("TEMP", "."), f"fundal_{nume}_aliniat.png")
    subprocess.run([sys.executable, "-X", "utf8", PROIECT + "/Tools/img/aliniaza.py", baza_png, f"{GEN}/{nume}.png", tmp], check=True)
    im = Image.open(tmp).convert("RGBA")
    fond = Image.open(f"{GEN}/{nume}.png").convert("RGBA").resize(im.size, Image.LANCZOS)   # marginile ramase goale
    fond.alpha_composite(im)
    os.remove(tmp)
    return np.array(fond.convert("RGB").resize((W, H), Image.LANCZOS)).astype(np.float32)


# ------------------------------------------------------------------ trepiedul autorului, decupat dupa conturul lui
STANGA = [(1015, 338), (1011, 350), (1005, 360), (1001, 370), (997, 380), (992.5, 390), (989, 400), (985, 410), (980, 420), (975, 430),
          (970.5, 440), (967, 450), (962.5, 460), (959, 470), (954.8, 480), (950.3, 490), (946.6, 500), (939, 520), (930.3, 540), (921.7, 560),
          (913, 580), (909.6, 590), (908.8, 595), (917, 595.5), (918, 590), (921, 580), (925.5, 570), (928.5, 566), (931, 560), (934.6, 550),
          (938.6, 540), (942.6, 530), (946.6, 520), (952, 510), (956.4, 500), (959.8, 490), (963.6, 480), (969, 470), (972, 460), (976, 450),
          (980.5, 440), (985, 430), (989, 419.5), (995, 405), (1000, 392), (1006, 378), (1010, 367), (1019, 349), (1021, 338)]
DREAPTA = [(1005, 307), (1010.5, 302), (1017, 315), (1022, 322), (1031, 340), (1036, 350), (1042, 360), (1048, 370), (1053, 380), (1058.5, 390),
           (1064, 401), (1069, 411), (1074, 420), (1078, 426), (1085, 440), (1089, 450), (1092.8, 460), (1096.8, 470), (1101, 480),
           (1105.8, 490), (1110.4, 500), (1115.6, 510), (1120.3, 520), (1125.3, 530), (1130, 540), (1134.8, 550), (1139.6, 560), (1144, 570),
           (1148, 580), (1149, 583.5), (1141, 584), (1138.5, 581), (1133, 570), (1128.8, 560), (1123.5, 550), (1119, 540), (1114.6, 530),
           (1110, 520), (1105.6, 510), (1100.6, 500), (1096, 490), (1091.4, 480), (1086.6, 470), (1081.8, 460), (1077.3, 450), (1072.5, 440),
           (1068, 430), (1065, 425), (1059, 413), (1054, 402), (1049, 392), (1043, 381), (1038, 371), (1033, 361), (1028, 351), (1023, 341),
           (1018, 336), (1014.5, 333), (1014.5, 327.5), (1010, 319)]
VARF = [(1037, 298), (1042, 301), (1041, 306), (1036, 317), (1032, 324), (1031, 328), (1034.5, 333), (1033.5, 337), (1031, 341), (1016, 341),
        (1014.5, 337), (1014.5, 328), (1021, 319), (1020, 313), (1021, 310), (1025, 310), (1025.5, 319), (1028, 318), (1030, 312), (1034, 300)]
CURMEZIS = [(949, 415.5), (971, 418.5), (970.8, 411), (972.5, 409), (974.5, 410), (976, 416), (981, 420), (988, 419.5), (1018, 421.5),
            (1043, 424), (1066, 425), (1078, 424), (1080, 417), (1082.5, 414), (1085.5, 415), (1083.5, 424), (1084, 427), (1102, 428),
            (1103, 431), (1101, 435), (1084, 434), (1085, 440), (1077, 441), (1068, 433.5), (1050, 431.8), (1024, 430.8), (1015, 429.8),
            (987, 427.8), (984, 432), (975, 432), (970, 430), (968.5, 426), (949, 424.3)]
SPATE = [(976, 446), (982, 436), (982, 470), (981, 490), (980.3, 505), (979.6, 520), (979, 532), (978.4, 546), (972.8, 546), (973.4, 530),
         (974, 518), (974.7, 500), (975.6, 486), (976.4, 470), (977, 458)]
OALA = [(988.5, 476), (992, 473), (996, 470.7), (1008, 469), (1020, 468.6), (1032, 469.5), (1043, 472), (1047, 471.5), (1049, 474),
        (1051.5, 476), (1048, 480), (1047.6, 500), (1045, 505), (1038, 509), (1030, 511), (1010, 511), (1002, 508.7), (994.3, 504.5),
        (992, 498), (992, 481)]
TOARTA = [(995, 472), (996, 466), (998, 460.5), (1001, 456), (1005, 451), (1010, 447.3), (1015, 445.2), (1020, 444.6), (1025, 445.4),
          (1030, 447.3), (1035, 450.8), (1039, 455.2), (1042, 460), (1044, 466), (1045, 473)]
LANT = [(1020, 340), (1020.3, 447)]


def masca_trepied(k=8):
    """Conturul trepiedului, in padurea de 1920x1080, desenat de 8 ori mai mare ca sa aiba marginea moale."""
    x0, y0, x1, y1 = 890, 290, 1160, 610
    m = np.zeros(((y1 - y0) * k, (x1 - x0) * k), np.uint8)

    def p(q):
        return np.array([[round((x + 0.0 - x0) * k), round((y + 0.0 - y0) * k)] for x, y in q], np.int32)

    for f in (STANGA, DREAPTA, VARF, CURMEZIS, SPATE, OALA):
        cv2.fillPoly(m, [p(f)], 255)
    cv2.polylines(m, [p(TOARTA)], False, 255, round(2.3 * k))
    mic = cv2.resize(m, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA).astype(np.float32) / 255
    o = np.zeros((H, W), np.float32)
    o[y0:y1, x0:x1] = mic
    # lantul e subtire si cu gauri: ce e mai inchis decat ce se vede in jurul lui
    f = np.array(pe.padurea()).astype(np.float32) @ LUM
    fund = np.minimum(f[:, 1012:1016].mean(1), f[:, 1025:1029].mean(1))
    fund = np.convolve(np.pad(fund, 8, "edge"), np.ones(17) / 17, "valid")
    for y in range(340, 449):
        lat = (1015.6, 1023.8) if y > 426 else (1017.6, 1023.2)
        for x in range(1015, 1025):
            if lat[0] <= x + 0.5 <= lat[1]:
                o[y, x] = max(o[y, x], np.clip((fund[y] * 0.97 - f[y, x]) / (0.42 * fund[y] + 1e-3), 0, 1))
    return o


def trepiedul(sursa_1920, mare=None):
    """Trepiedul decupat dintr-o imagine a padurii si pus pe campie: (culori, alfa)."""
    a = cv2.warpAffine(masca_trepied(), PUS, (W, H), flags=cv2.INTER_CUBIC)
    a = np.clip(a, 0, 1)
    if mare is None:
        c = cv2.warpAffine(sursa_1920, PUS, (W, H), flags=cv2.INTER_LANCZOS4)
    else:                                                              # din originalul la rezolutia lui, o singura marire
        k = W / mare.shape[1]
        t = (round(mare.shape[0] * k) - H) // 2
        c = cv2.warpAffine(mare, PUS @ np.float32([[k, 0, k / 2 - 0.5], [0, k, k / 2 - 0.5 - t], [0, 0, 1]]), (W, H), flags=cv2.INTER_LANCZOS4)
    # talpile intra putin in iarba
    r = np.random.default_rng(3)
    for x0, x1, jos in ((826, 850, 612), (1090, 1114, 600)):
        for x in range(x0, x1):
            fir = jos - r.uniform(0, 7)
            for y in range(int(fir) - 2, jos + 4):
                a[y, x] *= np.clip((fir - y) / 2 + 0.5, 0, 1)
    return np.clip(c, 0, 255), a


def umbra_talpilor(b, tare):
    """Umbra scurta a picioarelor pe iarba, in partea opusa focului."""
    m = np.zeros((H, W), np.float32)
    cv2.line(m, (836, 609), (800, 622), 1.0, 6, cv2.LINE_AA)
    cv2.line(m, (1104, 597), (1146, 605), 1.0, 6, cv2.LINE_AA)
    return b * (1 - tare * cv2.GaussianBlur(m, (0, 0), 2.6))[..., None]


def peste(b, strat):
    c, a = strat
    return b * (1 - a[..., None]) + c * a[..., None]


# ------------------------------------------------------------------ focul stins
def fara_cald(a, tare, umbra=(0.80, 0.93, 1.16)):
    """Ce a ramas cald (rosu, portocaliu) devine rece; verdele si albastrul noptii raman."""
    g = (a @ LUM)[..., None]
    cald = np.clip((a[..., :1] - a[..., 2:3]) / (a.max(-1, keepdims=True) + 6) * 1.6, 0, 1)
    cald = cv2.GaussianBlur(cald, (0, 0), 1.0)[..., None]
    rece = g * np.array(umbra, np.float32)
    t = tare * cald
    return a * (1 - t) + rece * t


def padurea_stinsa():
    a = aliniata(OUT + "/padure.png", "fundal_padure_stinsa_nano_1")
    a = fara_cald(a, 0.70)
    # pata mai deschisa din jurul inelului, ramasa ca de la foc
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    d = np.sqrt(((xx - 1020) / 330) ** 2 + ((yy - 590) / 125) ** 2)
    a *= (1 - 0.30 * np.exp(-d ** 2))[..., None]
    return a * np.array([0.90, 0.99, 1.13], np.float32)


def campia_stinsa(stins_padure):
    """Camp.png fara lumina focului. Lumina rece vine din perechea veche (camp_b: acelasi camp, cu focul aprins si
    stins): cat s-a schimbat lumina de la una la alta, pe pete mari. Cenusa si pietrele inelului sunt chiar de acolo."""
    zi = citeste(GEN + "/fundal_camp_fara_trepied.png")
    v1, v0 = citeste(VECHI + "/camp_b.png"), citeste(VECHI + "/camp_b_stins_aliniat.png")

    def moale(x, s):
        return cv2.GaussianBlur(x, (0, 0), s)

    # doar unde campul e acelasi in amandoua (fara cort, culcusuri, felinar, flacari)
    bun = (np.abs(moale(v1, 4) - moale(zi, 4)).max(-1) < 9).astype(np.float32)
    cv2.ellipse(bun, (957, 540), (75, 75), 0, 0, 360, 0, -1)
    bun = cv2.erode(bun, np.ones((25, 25), np.uint8))[..., None]

    def pata(x, s):
        return moale(x * bun, s)

    r, tot = 0, 0
    for s, greu in ((34, 1.0), (90, 0.02), (240, 0.0004)):             # aproape, iar unde lipseste, de mai departe
        g = moale(bun[..., 0], s)[..., None]
        r = r + greu * g * (pata(v0, s) + 3 * g) / (pata(v1, s) + 3 * g + 1e-4)
        tot = tot + greu * g
    a = zi * np.clip(r / (tot + 1e-9), 0.05, 1.6)
    # flacarile si scanteile: iarba de alaturi pusa peste ele
    m = np.zeros((H, W), np.float32)
    cv2.ellipse(m, (957, 500), (44, 88), 0, 0, 360, 1, -1)
    m = moale(m, 7)[..., None]
    a = a * (1 - m) + np.roll(a, 104, axis=1) * m
    a = fara_cald(a, 0.85)
    # inelul, din perechea veche; picioarele trepiedului vechi se sterg
    ring = np.zeros((H, W), np.uint8)
    cv2.ellipse(ring, (957, 588), (134, 46), 0, 0, 360, 255, -1)
    v = np.clip(v0, 0, 255).astype(np.uint8)
    vechi = np.zeros((H, W), np.uint8)
    for p, q in (((947, 470), (889, 589)), ((959, 470), (1018, 589))):
        cv2.line(vechi, p, q, 255, 7)
    cv2.ellipse(vechi, (952, 525), (26, 27), 0, 0, 360, 255, -1)
    vechi[540:552, 930:976] = 255
    v = cv2.inpaint(v, vechi, 3, cv2.INPAINT_NS).astype(np.float32)
    m = moale(ring.astype(np.float32) / 255, 5)[..., None]
    a = a * (1 - m) + fara_cald(v, 0.7) * m
    return a


PICATURI = [(998, 400, 1004, 420), (987, 433, 1004, 467), (995, 427, 1001, 434), (1029, 396, 1034, 405), (1055, 408, 1060, 424), (1050, 435, 1056, 444),
            (1066, 438, 1071, 447), (1088, 435, 1094, 448)]


def fara_picaturi(a):
    """Sterge cele cateva picaturi incremenite sub panza de pe trepied: ploaia o deseneaza jocul."""
    z = np.clip(a, 0, 255).astype(np.uint8)
    fund = cv2.medianBlur(z, 9).astype(np.float32)
    cutii = np.zeros((H, W), bool)
    for x0, y0, x1, y1 in PICATURI:
        cutii[y0:y1, x0:x1] = True
    m = ((a - fund) @ LUM > 5) & cutii
    m = cv2.dilate(m.astype(np.uint8), np.ones((3, 3), np.uint8)) * cutii.astype(np.uint8) * 255
    return np.where(m[..., None] > 0, cv2.inpaint(z, m, 3, cv2.INPAINT_TELEA).astype(np.float32), a)


def plansa():
    """Cele sapte imagini si, langa ele, cele vechi din joc pe care le inlocuiesc."""
    from PIL import ImageDraw
    l, h, sp, sus = 860, 484, 26, 60
    randuri = [("Pădurea (a ta)", "padure", "Padure"), ("Pădurea, focul stins", "padure_stinsa", "PadureStinsa"),
               ("Pădurea, pe ploaie", "padure_ploaie", "PadurePloaie"), ("Câmpul", "camp", "Camp"),
               ("Câmpul, doar trepiedul", "camp_trepied", None), ("Câmpul, focul stins", "camp_stinsa", "CampStinsa"),
               ("Câmpul, pe ploaie", "camp_ploaie", "CampPloaie")]
    o = Image.new("RGB", (2 * l + 3 * sp, 70 + len(randuri) * (h + sus)), pe.ARDEZIE)
    d = ImageDraw.Draw(o)
    pe.text(d, (sp, 20), "Acum", pe.font("georgiab.ttf", 34))
    pe.text(d, (2 * sp + l, 20), "Înainte (în joc)", pe.font("georgiab.ttf", 34))
    for i, (nume, nou, vechi) in enumerate(randuri):
        y = 70 + i * (h + sus)
        pe.text(d, (sp, y + 14), nume, pe.font("georgia.ttf", 28))
        im = Image.open(f"{OUT}/{nou}.png").convert("RGBA").resize((l, h), Image.LANCZOS)
        o.paste(im, (sp, y + sus - 6), im)
        if vechi is None:
            d.rectangle((sp, y + sus - 6, sp + l, y + sus - 6 + h), outline=(120, 124, 134))
            pe.text(d, (2 * sp + l, y + sus + h // 2 - 20), "nou: se pune în joc peste flăcările care se mișcă", pe.font("georgiai.ttf", 26))
        else:
            o.paste(Image.open(f"{JOC}/{vechi}.png").convert("RGB").resize((l, h), Image.LANCZOS), (2 * sp + l, y + sus - 6))
    o.save(V3 + "/planse/fundaluri.png", optimize=True)


def main():
    os.makedirs(OUT, exist_ok=True)
    autor = pe.padurea()
    autor.save(OUT + "/padure.png", optimize=True)
    orig = np.array(Image.open(pe.TABARA + "/padure.png").convert("RGB")).astype(np.float32)
    ps = padurea_stinsa()
    scrie(ps, "padure_stinsa")
    scrie(fara_picaturi(aliniata(OUT + "/padure.png", "fundal_padure_ploaie_nano_1")), "padure_ploaie")

    camp = citeste(GEN + "/fundal_camp_fara_trepied.png")
    trep = trepiedul(None, orig)
    trep[0][..., 1] *= 1.06                                            # focul de pe campie e mai auriu decat cel din padure
    scrie(peste(umbra_talpilor(camp, 0.45), trep), "camp")
    c, a = trep
    scrie(np.dstack([np.where(a[..., None] > 0.003, c, 0), a * 255]), "camp_trepied")
    scrie(peste(campia_stinsa(ps), trepiedul(ps)), "camp_stinsa")
    scrie(aliniata(OUT + "/camp.png", "fundal_camp_ploaie_nano_1"), "camp_ploaie")
    if "plansa" in sys.argv:                                           # doar cat sunt in joc cele vechi
        plansa()


if __name__ == "__main__":
    main()
