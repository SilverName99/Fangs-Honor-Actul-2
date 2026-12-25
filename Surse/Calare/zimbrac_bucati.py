"""The zimbrac with Vale and Finn, cut into pieces: what each one hides is painted in.

    python Surse/Calare/zimbrac_bucati.py <folder for the pieces>            (from the project's root)

Takes zimbrac/zimbrac_calare.png (the picture with the riders) and zimbrac/zimbrac_gol.png (the same picture without them, lying
exactly over it). Points are pixels of the 2048 x 2048 canvas, y down. The order of ORDINE is the PSB's, bottom to top.
"""
import json
import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unelte as u   # noqa: E402

AICI = os.path.dirname(os.path.abspath(__file__))
DEPARTE = {"picior_fata": (70, -12), "picior_spate": (64, -10)}      # where the far legs stand beside the near ones
NUANTA = (.93, .95)      # the picture's light brought to the walkers' (their drawings are a little darker and calmer)
OAMENI = {"vale": (1.0, 1.03, 1.07), "finn": (.99, 1.02, 1.10)}      # and the riders' tint to that of their own walking drawings
ORDINE = ["picior_spate_d", "picior_fata_d", "coada", "trup", "picior_spate_a", "picior_fata_a", "desaga", "haturi", "finn", "vale"]

# ---------------------------------------------------------------- the riders, as they lie over the animal
FINN = [(330, 60), (720, 60), (735, 300), (725, 420), (712, 560), (715, 640), (730, 690), (725, 708), (717, 728), (712, 747), (706, 752), (699, 747), (690, 737),
        (672, 727), (655, 728), (649, 735), (648, 745), (645, 770), (645, 800), (648, 830), (655, 852), (664, 878), (670, 900), (682, 922), (688, 950), (687, 980),
        (683, 1001), (676, 1016), (706, 1018), (700, 1060), (692, 1100), (685, 1150), (682, 1200), (682, 1225), (685, 1242), (684, 1262), (682, 1275), (692, 1286),
        (701, 1305), (707, 1336), (722, 1345), (729, 1362), (731, 1380), (722, 1394), (713, 1399), (713, 1419), (601, 1420), (597, 1425), (553, 1425), (549, 1400),
        (550, 1350), (553, 1310), (556, 1270), (552, 1220), (547, 1170), (542, 1120), (540, 1101), (530, 1097), (530, 1088), (537, 1070), (543, 1045), (545, 1025),
        (549, 1011), (552, 1000), (552, 975), (546, 959), (529, 943), (500, 922), (473, 911), (463, 922), (449, 915), (444, 900), (446, 885), (444, 860), (437, 838),
        (424, 818), (409, 797), (393, 782), (390, 770), (392, 755), (400, 737), (394, 722), (392, 690), (330, 690)]
VALE = [(735, 60), (1120, 60), (1120, 540), (1170, 570), (1222, 640), (1218, 688), (1206, 706), (1190, 715), (1174, 711), (1159, 704), (1141, 695), (1133, 697),
        (1110, 696), (1085, 699), (1055, 700), (1030, 702), (1022, 703), (1034, 716), (1043, 730), (1053, 750), (1056, 770), (1063, 790), (1065, 810), (1064, 835),
        (1071, 868), (1068, 890), (1061, 905), (1072, 921), (1082, 940), (1091, 955), (1095, 980), (1093, 1000), (1085, 1020), (1081, 1040), (1071, 1060), (1063, 1085),
        (1062, 1097), (1062, 1180), (1060, 1240), (1065, 1255), (1064, 1280), (1062, 1289), (1077, 1300), (1085, 1325), (1089, 1352), (1110, 1355), (1124, 1374),
        (1134, 1385), (1133, 1399), (1119, 1409), (1096, 1415), (1095, 1433), (1088, 1435), (990, 1435), (955, 1437), (921, 1441), (915, 1415), (915, 1370), (919, 1340),
        (916, 1310), (923, 1270), (921, 1240), (923, 1190), (924, 1171), (910, 1163), (913, 1150), (921, 1120), (927, 1085), (934, 1079), (943, 1075), (954, 1050),
        (959, 1030), (951, 1015), (956, 1000), (953, 990), (938, 975), (931, 966), (926, 985), (921, 1000), (913, 1015), (909, 1035), (906, 1047), (896, 1043),
        (893, 1060), (886, 1102), (879, 1110), (870, 1096), (863, 1072), (852, 1062), (841, 1062), (836, 1074), (823, 1072), (815, 1087), (805, 1077), (791, 1077),
        (775, 1085), (789, 1066), (806, 1046), (818, 1028), (826, 1008), (812, 1010), (803, 1008), (800, 1000), (790, 993), (774, 998), (780, 978), (765, 972),
        (750, 967), (735, 962), (720, 967), (700, 977), (684, 988), (690, 972), (698, 957), (706, 942), (716, 924), (723, 910), (716, 905), (700, 897), (690, 902),
        (682, 903), (684, 886), (694, 869), (702, 856), (713, 841), (726, 821), (736, 806), (746, 786), (753, 771), (755, 740), (760, 715), (735, 700), (745, 600)]
# the rein, from the fist (it goes on a little under it) to the loop at the ring
HAT = [(1150, 688), (1174, 690), (1178, 704), (1188, 722), (1200, 760), (1222, 810), (1250, 862), (1286, 915), (1330, 968), (1382, 1012), (1440, 1052), (1505, 1078),
       (1580, 1096), (1640, 1100), (1700, 1090), (1740, 1074), (1756, 1066), (1764, 1088), (1740, 1100), (1680, 1118), (1610, 1126), (1540, 1118), (1470, 1096),
       (1405, 1062), (1345, 1018), (1292, 962), (1250, 905), (1212, 840), (1184, 780), (1166, 735)]

# ---------------------------------------------------------------- the animal
# the near foreleg: the elbow and the muscle of the forearm, down to the hoof; its top fades out over the shoulder, along the crease
FATA = [(1168, 1243), (1152, 1262), (1143, 1290), (1134, 1320), (1132, 1345), (1138, 1370), (1141, 1400), (1135, 1425), (1131, 1442), (1080, 1446), (1050, 1960),
        (1420, 1960), (1420, 1700), (1340, 1600), (1310, 1530), (1330, 1482), (1343, 1457), (1349, 1430), (1352, 1400), (1353, 1380), (1350, 1355), (1344, 1330),
        (1335, 1310), (1322, 1294), (1312, 1286), (1295, 1283), (1270, 1287), (1240, 1283), (1215, 1272), (1195, 1258), (1180, 1243)]
FATA_CUTA = [(1160, 1240), (1180, 1243), (1195, 1258), (1215, 1272), (1240, 1283), (1270, 1287), (1295, 1283), (1318, 1290)]
# the near hind leg, from under the saddlebag down; in front it fades into the flank
SPATE = [(180, 1150), (640, 1150), (610, 1230), (590, 1290), (566, 1322), (552, 1342), (530, 1372), (505, 1408), (470, 1470), (440, 1960), (60, 1960), (60, 1700),
         (212, 1500), (216, 1400), (216, 1262), (180, 1262)]
SPATE_BURTA = [(620, 1150), (605, 1230), (588, 1290), (566, 1322), (550, 1344), (530, 1372), (504, 1409)]
DESAGA = [(255, 961), (240, 980), (232, 1010), (227, 1040), (214, 1070), (205, 1110), (199, 1150), (200, 1182), (209, 1211), (221, 1236), (239, 1253), (262, 1263),
          (300, 1269), (380, 1272), (440, 1271), (470, 1267), (496, 1256), (511, 1236), (521, 1206), (522, 1160), (523, 1100), (525, 1060), (523, 1020), (516, 1002),
          (506, 994), (501, 980), (491, 967), (475, 960), (440, 957), (380, 957), (300, 959), (270, 957)]
COADA = [(236, 953), (222, 944), (100, 960), (0, 1150), (0, 1690), (150, 1690), (213, 1500), (214, 1400), (205, 1290), (150, 1240), (160, 1160), (206, 1090),
         (214, 1070), (227, 1040), (231, 1010), (237, 985)]
# where the belly ends over the far legs, and the beard's edge over the far foreleg
SUB_BURTA = [(430, 1398), (470, 1402), (505, 1404), (530, 1392), (560, 1379), (600, 1376), (640, 1386), (664, 1402), (700, 1414), (740, 1421), (795, 1428)]
BARBA = [(1478, 1457), (1500, 1441), (1520, 1427), (1540, 1413), (1560, 1400), (1580, 1385), (1600, 1365), (1620, 1341), (1640, 1322), (1660, 1303), (1676, 1300),
         (1690, 1290), (1694, 1262)]


def u_neted(x):
    x = np.clip(x, 0, 1)
    return (x * x * (3 - 2 * x)).astype(np.float32)


def bucati():
    M = u.curata(u.citeste(os.path.join(AICI, "zimbrac", "zimbrac_calare.png")))
    G = u.curata(u.citeste(os.path.join(AICI, "zimbrac", "zimbrac_gol.png")))
    F = M.shape[:2]
    H, W = F
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    b = {}

    # the riders and the rein, from the picture itself
    finn, vale, hat = u.poligon(FINN, F), u.poligon(VALE, F), u.poligon(HAT, F)
    b["finn"], b["vale"] = u.cu_masca(M, finn), u.cu_masca(M, vale)
    h = u.cu_masca(M, hat)
    sus = (hat > .5) & (yy < 712)              # its end inside the fist: the leather goes on
    b["haturi"] = u.intinde(h, sus, 7)

    # the animal: the picture where it is seen, the one without riders where they covered it (and a hair's breadth around them)
    calareti = np.maximum(np.maximum(finn, vale), hat)
    aproape = cv2.GaussianBlur(cv2.dilate((calareti > .5).astype(np.float32), np.ones((7, 7))), (0, 0), 1.2)
    # (the rein leaves no trace on the neck: its edges and its shadow go too)
    aproape = np.maximum(aproape, cv2.GaussianBlur(cv2.dilate((hat > .3).astype(np.float32), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (45, 45))), (0, 0), 3) * ((xx < 1745) & (yy > 700)))
    sub_talpa = u.poligon([(905, 1420), (1075, 1420), (1075, 1470), (905, 1470)], F)
    A = u.amesteca(M, G, np.clip(np.maximum(aproape, sub_talpa), 0, 1))

    # ---- the near legs
    cuta = np.array(FATA_CUTA, np.float32)
    y_cuta = np.interp(xx[0], cuta[:, 0], cuta[:, 1])[None, :]
    peste_cuta = np.clip(1 - (y_cuta - yy) / 46, 0, 1) * ((yy <= y_cuta) & (xx > 1150) & (xx < 1322))
    peste_cuta = peste_cuta * peste_cuta * (3 - 2 * peste_cuta)
    marg = np.clip(np.minimum(xx - 1150, 1322 - xx) / 14, 0, 1)
    fata = np.maximum(u.poligon(FATA, F), peste_cuta * marg)
    b["picior_fata_a"] = u.cu_masca(A, fata)

    spate = u.poligon(SPATE, F)
    d = u.distanta(SPATE_BURTA, F)
    lat = 60 * np.clip((1350 - yy) / 60, 0.02, 1)       # soft up in the flank, a clean edge lower down
    moale = np.clip(d / lat, 0, 1)
    moale = np.where((yy < 1404) & (xx > 470), moale * moale * (3 - 2 * moale), 1)
    S = A.copy()
    # under the saddlebag the thigh goes on: its own coat from a little lower, which also takes away the bag's shadow (the thigh
    # turns under the bag: the shadow stays with the bag, below)
    jos = u.muta(A, -17, -112)
    con = np.interp(yy[:, 0], [1140, 1200, 1262, 1320], [256, 250, 249, 258])[:, None]
    plin = (xx > con) & (xx < 640) & (yy > 1130) & (yy < 1340)
    jos = u.intinde(jos, plin & (jos[..., 3] < 250), 9)
    jos[..., 3] = np.where(plin, 255, 0)
    jos2 = u.muta(A, 78, -112)                 # (its front half from further back: beside it there is the belly's dark fold)
    w2 = np.clip((xx - 424) / 50, 0, 1)
    jos = u.amesteca(jos, jos2, w2 * w2 * (3 - 2 * w2))
    fill = np.clip((1326 - yy) / 34, 0, 1) * np.clip((540 - xx) / 34, 0, 1) * (xx > 200)
    S = u.amesteca(S, u.lumina(jos, .97), fill * fill * (3 - 2 * fill))
    sus = np.where(xx < 508, 1150, np.where(xx < 530, 1150 + (xx - 508) * 4.1, 1240))
    b["picior_spate_a"] = u.intreg(u.cu_masca(S, spate * moale * np.clip((yy - sus) / 22, 0, 1)))

    # ---- the saddlebag, the tail
    sac = u.poligon(DESAGA, F)
    cade = cv2.GaussianBlur(u.muta(sac, 6, 20), (0, 0), 11) * np.clip((xx - 392) / 60, 0, 1) * np.clip((524 - xx) / 30, 0, 1) * (yy > 1225)
    umbra = np.zeros_like(M)
    umbra[..., :3] = (38, 18, 8)
    umbra[..., 3] = cade * 150
    b["desaga"] = u.peste(umbra, u.cu_masca(M, sac))
    coada = u.cu_masca(A, u.poligon(COADA, F))
    coada = u.intreg(coada)
    sub = (u.poligon([(222, 946), (300, 940), (310, 1000), (262, 1050), (205, 1092), (214, 1066), (228, 1034), (236, 985)], F) > .5) & (coada[..., 3] < 250)
    b["coada"] = u.blana(u.intinde(coada, sub, 9), sub, 3)

    # ---- the body: without legs and tail; the chest behind the foreleg, the groin behind the thigh, the rump under the bag
    T = A.copy()
    taie = np.zeros(F, np.float32)
    # the beard over the far foreleg: hair by hair, by colour (the hair is pale, the leg is rust)
    lin = np.array(BARBA, np.float32)
    y_b = np.interp(xx[0], lin[:, 0], lin[:, 1])[None, :]
    sub_b = (yy - y_b) / np.hypot(1, .85)
    m = cv2.GaussianBlur(A[..., :3], (0, 0), .9)
    raport = m[..., 0] / (m[..., 2] + 6)
    par = np.clip((3.12 - raport) / .42, 0, 1)
    par = np.where(sub_b < -14, 1, np.where(sub_b > 24, 0, np.maximum(par, np.clip(-sub_b / 14, 0, 1))))
    zona = (xx > 1478) & (yy > 1240)
    taie = np.where(zona, 1 - par, taie)
    taie = np.where((xx > 1688) & (yy > 1246) & (xx < 1712) & (raport > 2.75), 1, taie)   # the leg's edge beside the last lock
    # the far hind leg, below the belly
    lin = np.array(SUB_BURTA, np.float32)
    y_s = np.interp(xx[0], lin[:, 0], lin[:, 1])[None, :]
    taie = np.where((xx < 797) & (yy > y_s - 1), np.maximum(taie, np.clip(yy - y_s + 1, 0, 1)), taie)
    taie = np.where((xx >= 797) & (xx < 1050) & (yy > 1450), 1, taie)
    taie = np.where((xx < 440) & (yy > 1396), 1, taie)
    # the tail and what is left of the bag
    taie = np.maximum(taie, u.poligon(COADA, F))
    T = u.cu_masca(T, 1 - taie)
    # around the saddle's ridge and at the pommel, where the riders touch it: leather and shade go on under them, not sky
    lipsa = T[..., 3] < 250
    creasta = (u.poligon([(642, 722), (712, 726), (716, 752), (722, 790), (742, 806), (732, 838), (704, 878), (690, 905), (668, 905), (655, 860), (645, 800)], F) > .5) & lipsa
    T = u.intinde(T, creasta, 7)
    umbra_om = (u.poligon([(612, 738), (650, 730), (648, 800), (656, 860), (676, 905), (640, 905), (612, 830)], F) > .5) & lipsa & ~creasta
    umbra_om |= (u.poligon([(1052, 822), (1066, 822), (1072, 860), (1076, 920), (1052, 920)], F) > .5) & lipsa
    T[umbra_om] = (34, 19, 12, 255)
    # behind the foreleg: the lower edge of the chest runs on from the belly to the beard, in the leg's deep shade
    picior = cv2.dilate(u.poligon(FATA, F), np.ones((9, 9))) > .02
    piept = (u.poligon([(1112, 1225), (1330, 1262), (1366, 1300), (1372, 1475), (1340, 1467), (1300, 1459), (1240, 1452), (1180, 1447), (1112, 1440)], F) > .5) & picior & (yy > y_cuta + 30)
    T[picior & (yy > 1430)] = 0
    dens = np.zeros_like(T)
    t = np.clip((yy - 1300) / 150, 0, 1)[..., None]
    dens[..., :3] = np.array([92, 45, 22], np.float32) * (1 - t) + np.array([58, 28, 14], np.float32) * t
    dens[..., 3] = 255
    dens = u.blana(dens, piept, 5, 9)
    d = cv2.distanceTransform(piept.astype(np.uint8), cv2.DIST_L2, 5)
    lipsa = piept & (T[..., 3] < 250)
    T[lipsa] = dens[lipsa]
    T = u.amesteca(T, dens, np.where(piept, u_neted((d - 1) / 13), 0))
    # behind the thigh: the groin, dark
    coapsa = (spate * moale > .02)
    vintre = (u.poligon([(405, 1262), (560, 1250), (566, 1322), (552, 1344), (548, 1385), (505, 1403), (470, 1401), (420, 1396)], F) > .5)
    T[coapsa & (yy > 1262) & (xx < 480)] = 0
    flanc = u.muta(A, 118, -6)                 # the thigh's own coat, from beside: when the leg is far back the flank goes on
    flanc = u.intinde(flanc, vintre & (flanc[..., 3] < 250), 9)
    flanc[..., 3] = 255
    flanc = u.lumina(flanc, 1, np.clip((yy - 1300) / 100, 0, 1), (.62, .58, .55))
    d = u.distanta([(600, 1235), (586, 1290), (562, 1325), (548, 1350), (545, 1385), (505, 1406)], F)
    w = np.where(vintre, np.clip(d / 34, 0, 1), 0)
    T[vintre & (T[..., 3] < 250)] = flanc[vintre & (T[..., 3] < 250)]
    T = u.amesteca(T, flanc, w * w * (3 - 2 * w))
    # under the bag: the rump
    crupa = u.poligon([(262, 940), (266, 985), (300, 1040), (306, 1228), (340, 1242), (560, 1256), (560, 1130), (528, 960), (500, 930)], F) > .5
    sac = u.poligon(DESAGA, F) > .02
    gol = sac & crupa
    T[(cv2.dilate(sac.astype(np.uint8), np.ones((9, 9))) > 0) & (xx < 300) & (yy > 958) & ~crupa] = 0
    T[(yy > 1226) & (yy < 1275) & (xx < 330)] = 0
    src = np.zeros_like(A)
    src[...] = (104, 52, 26, 255)
    src = u.blana(src, sac | gol, 9, 9)
    src[..., 3] = 255
    T = u.amesteca(T, u.lumina(src, .8), cv2.GaussianBlur(gol.astype(np.float32), (0, 0), 1.5) * (sac | gol))
    T[(coapsa) & (yy > 1262) & (xx < 405)] = 0
    b["trup"] = u.intreg(T)

    # ---- the far legs: the near ones again, darker towards the belly, where no light comes
    for n, k, y0, y1 in (("picior_fata", .80, 1250, 1650), ("picior_spate", .80, 1230, 1650)):
        t = np.clip((yy - y0) / (y1 - y0), 0, 1)
        umbra = .60 + (k - .60) * t
        L = b[n + "_a"].copy()
        L[..., :3] *= umbra[..., None] * np.array([1.0, .98, .97], np.float32)
        b[n + "_d"] = u.muta(np.clip(L, 0, 255), *DEPARTE[n])
    return {n: u.castig(u.nuanta(a, *NUANTA), OAMENI.get(n, (1, 1, 1))) for n, a in b.items()}, F


def scrie_bucati(b, forma, ordine, folder, prag=6):
    os.makedirs(folder, exist_ok=True)
    meta = {"canvas": [forma[1], forma[0]], "pieces": []}
    for n in ordine:
        a = b[n].copy()
        a[a[..., 3] <= prag] = 0
        ys, xs = np.where(a[..., 3] > 0)
        x0, x1, y0, y1 = int(xs.min()), int(xs.max()) + 1, int(ys.min()), int(ys.max()) + 1
        u.scrie(a[y0:y1, x0:x1], os.path.join(folder, n + ".png"))
        meta["pieces"].append({"name": n, "left": x0, "top": y0, "right": x1, "bottom": y1})
    json.dump(meta, open(os.path.join(folder, "pieces.json"), "w", encoding="utf-8"), indent=1)
    return meta


if __name__ == "__main__":
    b, F = bucati()
    m = scrie_bucati(b, F, ORDINE, sys.argv[1])
    for p in m["pieces"]:
        print(p["name"], p["right"] - p["left"], "x", p["bottom"] - p["top"])
