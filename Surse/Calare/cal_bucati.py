"""The bay with Brother Elian, cut into pieces: what each one hides is painted in (see zimbrac_bucati.py).

    python Surse/Calare/cal_bucati.py <folder for the pieces>            (from the project's root)
"""
import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unelte as u                                    # noqa: E402
from zimbrac_bucati import scrie_bucati, u_neted      # noqa: E402

AICI = os.path.dirname(os.path.abspath(__file__))
DEPARTE = {"picior_fata": (52, -11), "picior_spate": (50, -10)}      # where the far legs stand beside the near ones
NUANTA = (.945, .96)      # the picture's light brought to the walkers' (their drawings are a little darker and calmer)
OAMENI = {"elian": (.96, 1.01, 1.10)}      # and Elian's robe to that of his own walking drawing
ORDINE = ["picior_spate_d", "picior_fata_d", "coada", "trup", "picior_spate_a", "picior_fata_a", "desaga", "haturi", "elian"]

ELIAN = [(600, 40), (1060, 40), (1060, 330), (1062, 450), (1080, 560), (1112, 608), (1146, 650), (1144, 690), (1131, 706), (1123, 723), (1111, 731), (1122, 745), (1118, 764),
         (1102, 764), (1096, 745), (1098, 731), (1088, 726), (1076, 713), (1068, 717), (1060, 723), (1046, 734), (1035, 739), (1021, 733), (1010, 719), (998, 712), (984, 706), (974, 702),
         (962, 725), (955, 748), (950, 765), (966, 781), (986, 801), (1006, 821), (1021, 840), (1032, 862), (1042, 888), (1050, 915), (1058, 950), (1065, 985), (1074, 1022), (1083, 1075),
         (1090, 1125), (1096, 1166), (1097, 1174), (1083, 1186), (1068, 1197), (1050, 1206), (1034, 1211), (1020, 1219), (1009, 1225), (1004, 1226), (1008, 1250), (1015, 1290), (1021, 1322),
         (1025, 1332), (1022, 1346), (1030, 1366), (1037, 1392), (1062, 1396), (1082, 1409), (1090, 1424), (1097, 1436), (1092, 1448), (1080, 1455), (1081, 1471), (1062, 1479), (964, 1480),
         (960, 1462), (953, 1467), (930, 1472), (880, 1473), (867, 1467), (864, 1440), (866, 1410), (873, 1380), (870, 1350), (866, 1322), (857, 1337), (846, 1346), (836, 1338), (826, 1328),
         (812, 1345), (801, 1348), (790, 1359), (779, 1345), (765, 1349), (751, 1361), (738, 1368), (727, 1358), (713, 1342), (703, 1324), (688, 1302), (678, 1283), (666, 1272), (657, 1240),
         (652, 1210), (646, 1170), (643, 1130), (641, 1080), (638, 1040), (638, 1003), (631, 987), (620, 972), (617, 950), (613, 930), (607, 915), (601, 897), (603, 891), (614, 899), (626, 902),
         (637, 901), (644, 888), (654, 868), (660, 850), (654, 838), (644, 818), (634, 798), (627, 778), (624, 762), (631, 745), (643, 726), (654, 712), (640, 690), (600, 690)]
# the near rein from the hand to the ring, with what shows of the far one behind it; and the far one's end at the other hand
_AX = [(1052, 712), (1062, 733), (1085, 780), (1115, 830), (1150, 880), (1190, 925), (1240, 970), (1290, 1010), (1340, 1040), (1390, 1062), (1440, 1078), (1490, 1088), (1540, 1090), (1590, 1084),
       (1640, 1072), (1690, 1052), (1740, 1025), (1772, 1005), (1792, 992)]
HAT_SPATE = [(1396, 1034), (1412, 1041), (1450, 1056), (1500, 1070), (1550, 1078), (1550, 1092), (1480, 1090), (1410, 1072)]
HAT_CAPAT = [(1113, 720), (1126, 716), (1144, 758), (1134, 764), (1126, 748)]

FATA = [(1064, 1234), (1054, 1258), (1050, 1290), (1052, 1318), (1056, 1346), (1020, 1352), (1020, 1960), (1240, 1960), (1240, 1500), (1186, 1402), (1198, 1354), (1206, 1322), (1210, 1290), (1209, 1262),
        (1203, 1234), (1196, 1212), (1172, 1226), (1140, 1238), (1100, 1246)]
FATA_CUTA = [(1050, 1240), (1064, 1236), (1100, 1246), (1140, 1238), (1172, 1226), (1196, 1212), (1212, 1206)]
# the near hind leg: everything of the haunch below a soft line across it; in front, clean along the shank, soft up in the flank
SPATE = [(150, 1100), (560, 1100), (560, 1190), (520, 1232), (500, 1248), (478, 1262), (452, 1288), (432, 1308), (417, 1336), (400, 1372), (380, 1410), (330, 1500), (330, 1960), (100, 1960), (100, 1850), (134, 1790), (148, 1740), (164, 1680),
         (171, 1610), (174, 1540), (178, 1486), (120, 1474), (120, 1100)]
SPATE_BURTA = [(560, 1100), (556, 1180), (520, 1232), (500, 1248), (478, 1262), (452, 1288), (432, 1308), (417, 1336)]
DESAGA = [(395, 886), (375, 903), (350, 914), (339, 940), (334, 975), (337, 1000), (329, 1040), (327, 1080), (329, 1110), (339, 1131), (342, 1156), (360, 1171), (400, 1178), (450, 1181), (520, 1181),
          (571, 1179), (596, 1166), (606, 1140), (613, 1100), (618, 1040), (619, 980), (613, 930), (601, 900), (586, 884), (560, 879), (480, 877), (420, 879)]
# the rump's edge, where the tail's hair begins; and the lower edge of the belly over the far hind leg, of the chest over the far foreleg
CRUPA = [(440, 830), (372, 838), (340, 843), (310, 860), (280, 886), (255, 918), (238, 950), (224, 985), (214, 1025), (210, 1070), (211, 1110), (217, 1150), (228, 1190), (240, 1225), (252, 1265),
         (257, 1300), (255, 1335), (245, 1380), (225, 1420), (196, 1455), (180, 1480), (176, 1600), (150, 1750), (130, 1960)]
SUB_BURTA = [(380, 1246), (505, 1247), (530, 1252), (560, 1268), (585, 1290), (604, 1307), (625, 1318), (650, 1331), (700, 1349), (760, 1362)]
SUB_PIEPT = [(1200, 1356), (1206, 1352), (1217, 1312), (1240, 1299), (1275, 1293), (1310, 1283), (1335, 1273), (1348, 1262)]


def bucati():
    M = u.curata(u.citeste(os.path.join(AICI, "cal", "cal_calare.png")))
    G = u.curata(u.citeste(os.path.join(AICI, "cal", "cal_gol.png")))
    F = M.shape[:2]
    H, W = F
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    b = {}

    elian = u.poligon(ELIAN, F)
    b["elian"] = u.intreg(u.cu_masca(M, elian))
    d = u.distanta(_AX, F)
    hat = np.clip(14.5 - d, 0, 1) * (yy > 716)
    hat = np.maximum(np.maximum(hat, u.poligon(HAT_SPATE, F)), u.poligon(HAT_CAPAT, F))
    h = u.cu_masca(M, hat)
    b["haturi"] = u.intinde(h, (d < 12) & (yy <= 740) & (h[..., 3] < 200), 7)

    # the animal: the picture where it is seen, the one without the rider where he covered it
    calaret = np.maximum(elian, hat)
    aproape = cv2.GaussianBlur(cv2.dilate((elian > .5).astype(np.float32), np.ones((7, 7))), (0, 0), 1.2)
    aproape = np.maximum(aproape, cv2.GaussianBlur(cv2.dilate((hat > .3).astype(np.float32), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (41, 41))), (0, 0), 3))
    alt = np.maximum(u.poligon([(690, 1325), (885, 1325), (885, 1405), (690, 1405)], F), u.poligon([(996, 1214), (1062, 1214), (1062, 1350), (996, 1350)], F))
    alt = np.maximum(alt, u.poligon([(1000, 1190), (1060, 1172), (1112, 1140), (1146, 1140), (1152, 1200), (1130, 1246), (1060, 1262), (1000, 1262)], F, 5))      # his tabard's loose threads
    A = u.amesteca(M, G, np.clip(np.maximum(aproape, alt), 0, 1))

    # ---- the near legs
    cuta = np.array(FATA_CUTA, np.float32)
    y_cuta = np.interp(xx[0], cuta[:, 0], cuta[:, 1])[None, :]
    sus = u_neted(1 - (y_cuta - yy) / 50) * ((yy <= y_cuta) & (xx > 1046) & (xx < 1214))
    sus = sus * np.clip(np.minimum(xx - 1046, 1214 - xx) / 14, 0, 1)
    b["picior_fata_a"] = u.intreg(u.cu_masca(A, np.maximum(u.poligon(FATA, F), sus)))

    d = u.distanta(SPATE_BURTA, F)
    lat = 60 * np.clip((1254 - yy) / 46, .02, 1)          # soft up in the flank, a clean edge from where the belly ends
    moale = np.where((yy < 1336) & (xx > 380), u_neted(d / lat), 1)
    y_sus = np.interp(xx[0], [150, 215, 340, 520, 600], [1080, 1092, 1150, 1196, 1200])[None, :]
    S = A.copy()
    # under the saddlebag (and in its shadow) the coat goes on, from lower down
    jos = u.muta(A, 0, -128)
    fill = u_neted((1236 - yy) / 40) * u_neted((xx - 318) / 26) * u_neted((556 - xx) / 40)
    S = u.amesteca(S, u.lumina(jos, .98), fill)
    crupa = np.array(CRUPA + [(130, 2048)], np.float32)
    x_cr = np.interp(yy[:, 0], crupa[1:, 1], crupa[1:, 0])[:, None]
    pe_crupa = np.clip(xx - x_cr + 1.5, 0, 1)
    b["picior_spate_a"] = u.intreg(u.cu_masca(S, u.poligon(SPATE, F) * moale * u_neted((yy - y_sus) / 56) * np.where(yy < 1487, pe_crupa, 1)))

    # ---- the saddlebag with its own shadow; the tail, which goes on under the rump
    sac = u.poligon(DESAGA, F)
    cade = cv2.GaussianBlur(u.muta(sac, 6, 20), (0, 0), 11) * np.clip((xx - 330) / 40, 0, 1) * (yy > 1130)
    umbra = np.zeros_like(M)
    umbra[..., :3] = (40, 18, 8)
    umbra[..., 3] = cade * 140
    b["desaga"] = u.peste(umbra, u.cu_masca(M, sac))
    coada = u.intreg(u.cu_masca(A, np.where((yy > 830) & (yy < 1760) & (xx < 420), np.clip(x_cr - 5 - xx, 0, 1), 0) * (1 - u.poligon([(330, 600), (600, 600), (600, 846), (340, 846)], F))))
    sub = (xx >= x_cr - 7) & (xx < x_cr + 24) & (yy > 850) & (yy < 1120) & (xx < 372)
    parul = u.muta(coada, 40, 6)
    parul = u.intinde(parul, sub & (parul[..., 3] < 250), 7)
    parul[~sub] = 0
    parul[..., 3] *= np.clip((1118 - yy) / 90, 0, 1) * np.clip((x_cr + 24 - xx) / 14, 0, 1)
    b["coada"] = u.peste(parul, coada)

    # ---- the body: without legs and tail; the chest behind the foreleg, the flank behind the thigh, the rump under the bag
    T = A.copy()
    taie = np.zeros(F, np.float32)
    taie = np.maximum(taie, np.where((yy > 846) & (xx < 400), 1 - pe_crupa, 0))
    lin = np.array(SUB_PIEPT, np.float32)
    y_p = np.interp(xx[0], lin[:, 0], lin[:, 1])[None, :]
    taie = np.where((xx > 1200) & (yy > y_p - 1) & (yy < 2000), np.maximum(taie, np.clip(yy - y_p + 1, 0, 1)), taie)
    lin = np.array(SUB_BURTA, np.float32)
    y_s = np.interp(xx[0], lin[:, 0], lin[:, 1])[None, :]
    taie = np.where((xx < 720) & (xx > 380) & (yy > y_s - 6), np.maximum(taie, np.clip(yy - y_s + 6, 0, 1)), taie)
    taie = np.where((yy > 1420), 1, taie)
    T = u.cu_masca(T, 1 - taie)
    # behind his back: the rolled blanket's end against the sky, without the robe's threads and without the other picture's saddle
    sul = u.poligon([(560, 670), (598, 694), (618, 701), (632, 715), (641, 730), (640, 746), (560, 760)], F)
    colt = (xx > 596) & (xx < 690) & (yy > 600) & (yy < 746)
    T = np.where(colt[..., None], u.cu_masca(M, sul), T)
    # between the pommel and the rider there is shade, not sky, however they move
    umbra_om = (u.poligon([(918, 690), (1004, 696), (1014, 716), (990, 738), (968, 772), (962, 806), (925, 806)], F) > .5) & (T[..., 3] < 250)
    T[umbra_om] = (30, 20, 15, 255)
    # behind the foreleg: in its deep shade the lower edge of the chest runs on
    picior = cv2.dilate(u.poligon(FATA, F), np.ones((19, 19))) > .02
    piept = (u.poligon([(1040, 1200), (1206, 1200), (1224, 1250), (1226, 1303), (1190, 1322), (1150, 1335), (1100, 1343), (1040, 1348)], F) > .5) & picior & (yy > y_cuta + 26)
    T[picior & (yy > np.interp(xx[0], [1000, 1040, 1100, 1150, 1190, 1226], [1349, 1348, 1343, 1335, 1322, 1303])[None, :]) & (xx < 1222)] = 0
    dens = u.muta(A, -112, 46)                                 # the chest's own coat, from the other side of the leg, in shade
    dens = u.intinde(dens, piept & (dens[..., 3] < 250), 9)
    dens[..., 3] = 255
    dens = u.lumina(dens, .70, np.clip((yy - 1226) / 112, 0, 1), (.62, .56, .54))
    d = cv2.distanceTransform(piept.astype(np.uint8), cv2.DIST_L2, 5)
    lipsa = piept & (T[..., 3] < 250)
    T[lipsa] = dens[lipsa]
    T = u.amesteca(T, dens, np.where(piept, u_neted((d - 1) / 12), 0))
    # behind the thigh: the flank goes on, darker towards the groin
    coapsa = (u.poligon(SPATE, F) > .02) & (yy > y_sus + 62)
    vintre = (u.poligon([(330, 1190), (560, 1180), (522, 1232), (505, 1248), (470, 1262), (400, 1270), (330, 1262)], F) > .5) & (yy > y_sus + 56)
    T[coapsa & ~vintre] = 0
    flanc = u.muta(A, 90, -8)
    flanc = u.intinde(flanc, vintre & (flanc[..., 3] < 250), 9)
    flanc[..., 3] = 255
    flanc = u.lumina(flanc, 1, np.clip((yy - 1200) / 70, 0, 1), (.62, .58, .55))
    d = u.distanta([(556, 1180), (520, 1232), (500, 1248)], F)
    T[vintre & (T[..., 3] < 250)] = flanc[vintre & (T[..., 3] < 250)]
    T = u.amesteca(T, flanc, np.where(vintre, u_neted(d / 30), 0))
    # under the bag: the haunch, plain
    gol = sac > .02
    plin = np.zeros_like(A)
    plin[...] = (120, 58, 28, 255)
    plin = u.blana(plin, gol, 9, 9)
    jos2 = u.muta(A, 0, -300)
    T = u.amesteca(T, plin, cv2.GaussianBlur(gol.astype(np.float32), (0, 0), 1.5) * gol)
    T[coapsa & ~vintre & (yy > 1200)] = 0
    b["trup"] = u.intreg(T)

    # ---- the far legs: the near ones again, darker, most of all where they come out of the belly's shade
    for n, k, y0, y1 in (("picior_fata", .74, 1240, 1600), ("picior_spate", .74, 1180, 1560)):
        t = np.clip((yy - y0) / (y1 - y0), 0, 1)
        umbra = .56 + (k - .56) * t
        L = b[n + "_a"].copy()
        L[..., :3] *= umbra[..., None] * np.array([1.0, .98, .97], np.float32)
        b[n + "_d"] = u.muta(np.clip(L, 0, 255), *DEPARTE[n])
    return {n: u.castig(u.nuanta(a, *NUANTA), OAMENI.get(n, (1, 1, 1))) for n, a in b.items()}, F


if __name__ == "__main__":
    b, F = bucati()
    m = scrie_bucati(b, F, ORDINE, sys.argv[1])
    for p in m["pieces"]:
        print(p["name"], p["right"] - p["left"], "x", p["bottom"] - p["top"])
