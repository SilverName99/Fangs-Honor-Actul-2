# Roderick dimineata: intr-un genunchi, isi strange ranita, gata inaintea tuturor. Face imaginile finite din originalele
# neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_roderick.py                     roderick/dimineata.png si dimineata ploaie.png
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_roderick.py --vezi FOLDER       si langa cele de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_roderick.py --referinte FOLDER  referintele trimise modelului
#
# Dimineata sta intors spre dreapta, invers decat seara, dar salteaua si ranita raman pe loc. De aceea prima referinta e
# salteaua lui goala, cu ranita (goala), iar fata se da si din profil spre dreapta (profil).
import os
import sys
import cv2
import numpy as np

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dimineata_tabara as D                                    # noqa: E402
from dimineata_elian import SUB_NORI                            # noqa: E402  (lumina ploii)

ACT1 = D.ACT1 + "/Actul 1/Personaje/Roderick Lightfinder/"
MARIME = (2048, 1360)
INALT = 1046                                                    # imaginea finita, aceeasi la uscat si pe ploaie
CICATRICE = [(1201, 106), (1206, 117), (1209, 126), (1213, 133), (1218, 138)]          # pe "sta.png"
RANITA = [(1462, 518), (1461, 498), (1460, 470), (1466, 440), (1480, 418), (1500, 404), (1560, 400), (1650, 407), (1700, 420),
          (1726, 455), (1731, 490), (1716, 528), (1722, 545), (1732, 590), (1732, 620), (1735, 700), (1732, 752), (1722, 764),
          (1690, 768), (1560, 768), (1445, 757), (1432, 735), (1432, 690), (1440, 655), (1448, 618), (1440, 602), (1440, 580),
          (1452, 556), (1462, 535)]                             # conturul ranitei cu sulul ei, pe "sta.png"


def treapta(x, p, q):
    t = np.clip((x - p) / (q - p), 0, 1)
    return t * t * (3 - 2 * t)


def goala():
    """Salteaua lui cu ranita, din "sta", fara el: patura de sub el se umple din bucata ei curata din stanga, cu tesatura
    in oglinda si faldurile lungite."""
    a = D.raceste(D.de_seara("roderick"))
    f = a.astype(np.float32)
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    x0, x1, sus, jos = 238, 442, 700, 876
    n, coloane = x1 - x0, np.arange(w)
    b = f[sus:jos, x0:x1, :3].copy()
    b[:20] = b[20]                                              # marginea din spate, fara pixelii ei pe jumatate stravezii
    moale = cv2.GaussianBlur(b, (0, 0), 4, borderType=cv2.BORDER_REPLICATE)
    t = (coloane - x0) % (2 * n)
    fir = (b - moale)[:, np.where(t < n, t, 2 * n - 1 - t)]
    lung = np.clip((coloane - 330) * (n - 1) / 1250.0, 0, n - 1).astype(np.float32)
    rand = np.repeat(np.arange(jos - sus, dtype=np.float32)[:, None], w, 1)
    val = cv2.remap(moale, np.repeat(lung[None], jos - sus, 0), rand, cv2.INTER_LINEAR)
    dreapta = cv2.GaussianBlur(f[sus:jos, 1500:1560, :3], (0, 0), 9).mean(1, keepdims=True)
    dreapta[:72] = dreapta[72]
    kd = treapta(coloane.astype(np.float32), 1150, 1540)[None, :, None]
    plin = np.zeros_like(f)
    plin[sus:jos, :, :3] = val * (1 - kd) + dreapta * kd + fir
    k = np.maximum(np.maximum(1 - treapta(xx, 330, 440), treapta(yy, 836, 848)), treapta(xx, 1480, 1560) * treapta(yy, 758, 774))
    z = plin * (1 - k[..., None]) + f * k[..., None]
    umbra = np.exp(-((xx - 1440) / 38.0) ** 2) * treapta(yy, 735, 752) * (1 - treapta(yy, 752, 800)) * (xx < 1470)
    z[..., :3] *= (1 - 0.35 * umbra)[..., None]
    alfa = f[..., 3].copy()
    alfa[yy < sus] = 0
    mijloc = (xx > 330) & (xx < 1680) & (yy < 875)
    alfa[mijloc] = 255 * np.clip(yy[mijloc] - 716.5, 0, 1)
    r = np.zeros((h, w), np.uint8)
    cv2.fillPoly(r, [np.int32(RANITA)], 255)
    m = cv2.GaussianBlur(r.astype(np.float32) / 255, (0, 0), 0.8) * f[..., 3] / 255
    rgb = z[..., :3] * (1 - m[..., None]) + f[..., :3] * m[..., None]
    return np.dstack([rgb, np.maximum(alfa, m * 255)]).clip(0, 255).round().astype(np.uint8)


def profil():
    """Capul lui din "sta", intors spre dreapta: partea pe care o vedem dimineata. Cicatricea e pe cealalta parte, deci
    aici dispare."""
    a = D.raceste(D.de_seara("roderick"), cald=0.62, rece=0.0)[20:300, 1120:1420]
    m = np.zeros(a.shape[:2], np.uint8)
    cv2.polylines(m, [np.int32(CICATRICE) - np.int32([1120, 20])], False, 255, 8)
    a = np.dstack([cv2.inpaint(a[..., :3].copy(), m, 4, cv2.INPAINT_TELEA), a[..., 3]])
    return D.E.demult(cv2.resize(D.E.premult(a), None, fx=3, fy=3, interpolation=cv2.INTER_CUBIC))[:, ::-1].copy()


def referinte(unde):
    D.referinte("roderick", unde, marime=MARIME,
                fete=(D.RAD + "/Assets/Art/Interfata/Fete/Roderick_Portret.png", profil()),
                haine=(ACT1 + "Roderick A pose fata.png", ACT1 + "Roderick idle.png", ACT1 + "Roderick biserica.png"))
    D._scrie(D.pe_fond(D.pe_panza(goala(), *MARIME)), unde + "/0_salteaua.png")
    D.referinte("roderick", unde + "/ploaie", marime=MARIME, fete=(D.RAD + "/Assets/Art/Interfata/Fete/Roderick_Portret.png", profil()),
                haine=(ACT1 + "Roderick A pose fata.png",), dimineata=uscat())


# ---------------------------------------------------------------- ce s-a indreptat in originalul uscat (pixelii lui, 2048x1360)
CAP = dict(s=0.95, centru=(1275, 290), gat=(1290, 430), plin=170, stins=300)           # capul la 95%: parul iesise prea bogat
VARF, HAINA, SCURTATA = (625, 1139), (893, 973), 42            # lama: varful, unde iese de sub haina, cu cat se scurteaza
LAMA = [(897, 949), (860, 971), (760, 1036), (700, 1075), (660, 1101), (646, 1114), (640, 1119), (633, 1125), (627, 1131), (627, 1135),
        (634, 1136), (640, 1134), (654, 1131), (664, 1128), (700, 1111), (760, 1076), (800, 1050), (850, 1018), (889, 994)]     # conturul ei
MARGINE = [(616, 1134.7), (626, 1135.0), (634, 1135.7), (640, 1136.6), (646, 1138.2), (652, 1140.4), (658, 1142.8)]             # marginea paturii, sub varf
PAR = [(1120, 356), (1140, 140), (1280, 130), (1440, 180), (1440, 300), (1398, 288), (1375, 262), (1345, 268), (1342, 300),
       (1300, 326), (1276, 330), (1268, 282), (1240, 290), (1240, 340), (1215, 366), (1170, 362)]
IMPATURITA = [(330, 1133), (640, 1134), (664, 1142), (677, 1170), (677, 1290), (655, 1309), (285, 1309), (254, 1292), (250, 1258), (300, 1150)]
LATURA = [(1900, 985), (1990, 965), (2004, 1000), (2008, 1210), (1990, 1226), (1905, 1230)]       # fata din dreapta a ranitei
TAMPLA = [(1262, 262), (1300, 258), (1338, 262), (1346, 282), (1344, 300), (1322, 314), (1306, 332), (1290, 346), (1280, 344), (1284, 322), (1270, 298)]
CAPAT = [(1690, 1238), (1800, 1228), (1968, 1226), (2014, 1322), (1690, 1322)]               # capatul din dreapta al saltelei, sub ranita
# pe ploaie, in pixelii originalului ei: muchia de sus si cea de jos a lamei, peste manta; cuta in care intra; bucata schimbata
SUS, JOS, CUTA, PESTE_MANTA = ((805, 990), (880, 942)), ((786, 1043), (869, 988)), ((880.5, 938), (866, 990)), (740, 900, 910, 1080)


def masca(a, poligon, moale):
    m = np.zeros(a.shape[:2], np.uint8)
    cv2.fillPoly(m, [np.int32(poligon)], 255)
    return cv2.GaussianBlur(m.astype(np.float32) / 255, (0, 0), moale)


def capatul(a):
    """Capatul din stanga al saltelei tinea inca lumina focului de aseara: aceeasi lana ca la mijloc."""
    def media(x0, x1):
        return D.lin(a[1296:1316, x0:x1, :3].astype(np.float32) / 255).mean((0, 1))
    r = media(740, 860) / media(90, 122)
    xx = np.arange(a.shape[1], dtype=np.float32)[None]
    k = (1 - treapta(xx, 260, 690)) * (1 - masca(a, IMPATURITA, 1.5)) * (np.arange(a.shape[0])[:, None] > 1100)
    o = a.copy()
    o[..., :3] = np.round(D.srgb(D.lin(a[..., :3].astype(np.float32) / 255) * (1 + (r - 1) * k[..., None])) * 255)
    return o


def culori(a):
    """Parul iesise violet, ca in marginea albastra a noptii: din nou saten inchis, cu tampla cenusie. La fel, albastrul
    noptii de pe fata din dreapta a ranitei si de pe capatul saltelei de sub ea."""
    lab = D._lab(a)
    par = masca(a, PAR, 4) * (1 - D.E.lin(lab[..., 2], 6, 11))              # fara piele si fara dunga aramie a zarii
    lab[..., 2] += par * (5.0 - 2.0 * D.E.lin(lab[..., 0], 30, 42))
    lab[..., 1] -= par * 1.0
    noapte = masca(a, LATURA, 4) * D.E.lin(-lab[..., 2], -1, 6)
    lab[..., 1:] *= (1 - 0.8 * noapte)[..., None]
    capat = masca(a, CAPAT, 3) * D.E.lin(-lab[..., 2], -3, 2) * D.E.lin(lab[..., 0], 36, 44)          # fara dungile bleumarin
    lab[..., 2] += 0.92 * capat * (4.8 - lab[..., 2])
    lab[..., 2] += 0.92 * masca(a, TAMPLA, 3) * D.E.lin(-lab[..., 2], -4.4, 1) * (4.4 - lab[..., 2])     # tampla: acelasi carunt ca al barbii
    return D._cu_lab(a, lab)


def lama(a):
    """Varful sabiei atingea patura impaturita: lama se strange in lungul ei, spre locul de unde iese de sub haina."""
    u = np.float32(VARF) - np.float32(HAINA)
    lung = float(np.hypot(*u))
    u /= lung
    yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]].astype(np.float32)
    s = np.maximum((xx - HAINA[0]) * u[0] + (yy - HAINA[1]) * u[1], 0)
    plus = s * (lung / (lung - SCURTATA) - 1)                   # cu cat mai departe, in lungul lamei, se ia fiecare pixel
    m = np.zeros(a.shape[:2], np.uint8)
    cv2.fillPoly(m, [np.int32(LAMA)], 255)
    f = D.E.premult(a)
    noua = cv2.remap(f * (m[..., None] > 0), xx + plus * u[0], yy + plus * u[1], cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    larg = cv2.dilate(m, np.ones((7, 7), np.uint8)) > 0
    larg[:, 889:] = False
    fara = f * (~larg[..., None])
    x0, x1, y0, y1 = 616, 658, 1128, 1150                       # patura de sub varful vechi: din bucata curata de langa ea
    xs, ys = np.meshgrid(np.arange(x0, x1, dtype=np.float32), np.arange(y0, y1, dtype=np.float32))
    sx = 598 + (xs - x0) * 0.42
    jos = np.interp(xs, *zip(*MARGINE)) - (1133.76 + (sx - 598) * 0.049)
    petic = cv2.remap(f, sx, (ys - jos).astype(np.float32), cv2.INTER_CUBIC)
    k = larg[y0:y1, x0:x1]
    fara[y0:y1, x0:x1][k] = petic[k]
    return D.E.demult(noua + fara * (1 - np.clip(noua[..., 3:4], 0, 255) / 255))


def lama_sub_manta(a):
    """Pe ploaie lama trecea pe deasupra mantalei si intra intr-o cuta, de parca o strapungea; sabia e la soldul celalalt. Peste
    bucata aceea vine mantaua de mai sus, de-a lungul acelorasi cute; lama iese din spatele ei, putin umbrita langa margine."""
    x0, y0, x1, y1 = PESTE_MANTA
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)

    def sub(linie):                                             # cu cat e un pixel sub linie; la cuta: la stanga ei
        (ax, ay), (bx, by) = linie
        return ((bx - ax) * (yy - ay) - (by - ay) * (xx - ax)) / np.hypot(bx - ax, by - ay)

    m = D.E.lin(sub(SUS), -10, -2) * (1 - D.E.lin(sub(JOS), 3, 12)) * D.E.lin(sub(CUTA), -1, 2.5) * (xx > 765)
    margine, cuta = 805 - 0.358 * (yy - 990), 882 - 0.27 * (yy - 942)               # conturul mantalei si cuta, pe fiecare rand
    f = D.E.premult(a)
    petic = cv2.remap(f, xx + 30 - 8 * np.clip((xx - margine) / (cuta - margine), 0, 1), yy - 84, cv2.INTER_CUBIC) * m[..., None]
    al = np.clip(petic[..., 3:4] / 255, 0, 1)
    d = cv2.distanceTransform((al[..., 0] < 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    umbra = 0.45 * np.exp(-(d / 7.0) ** 2) * D.E.lin(sub(SUS), -2, 0) * (1 - D.E.lin(sub(JOS), 0, 2)) * (xx < 830)
    z = f[y0:y1, x0:x1].copy()
    z[..., :3] *= (1 - umbra)[..., None]
    o = a.copy()
    o[y0:y1, x0:x1] = D.E.demult(petic + z * (1 - al))
    return o


def uscat():
    """Originalul uscat, indreptat; din el se fac si imaginea finita, si perechea pe ploaie."""
    return D.E.capul(lama(culori(capatul(D.original("roderick_dimineata_gpt_1.png")))), **CAP)


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    a = D.finit(uscat(), inalt=INALT, lumina=0.88)
    D.salveaza(a, "roderick", "dimineata")
    p = D.finit(lama_sub_manta(D.original("roderick_dimineata_ploaie_gpt_1.png")), inalt=INALT, **SUB_NORI)
    D.salveaza(p, "roderick", "dimineata ploaie")
    if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
        D.vezi("roderick", a, sys.argv[2])
        D.vezi("roderick", p, sys.argv[2] + "/ploaie", ploua=True)


if __name__ == "__main__":
    main()
