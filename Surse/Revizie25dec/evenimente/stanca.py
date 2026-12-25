"""The red rock of „Stânca de pe podiș” (pietros), put together by code, without credits. Used by intalniri.py.

pietros_1.png is the painting: the sky, the plain, the grey stones, the beast's own slabs and its dust are from it, untouched. But
the beast in it was an animal at first sight, and the stone it became in pietros_2.png looked like clay. So here, under those
slabs, the body is made of whole boulders of the same hand: they are lifted from Act 1's paintings of the third day (drum_stanci,
drum_spre_rapa, drum_piatra) and from the grey stones of this very picture, each bent to its place, in the red of the slabs. The
places are those of the beast asleep: the forehead slab, a cheek under it, a long block for the folded foreleg, a big one for the
haunch, one for the hind foot; both feet end in a few blunt stones. A rock at first sight, an animal at the second.

All the numbers are pixels: of pietros_1.png (2688x1520), or of the painting a boulder comes from (1920x1080).
"""
import os
import sys
import warnings

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, AICI)
from finisaje import LUM, _din, _f, _im, zona  # noqa: E402

GEN = os.path.join(AICI, 'generate')
ZIUA3 = os.path.join(os.path.expanduser('~'), 'Desktop', 'Fangs&Honor Visual Novel', 'Actul 1', 'Misiuni', 'Roderick', 'Drumul catre crapatura', 'A treia zi')
B = lambda a, r: cv2.GaussianBlur(a, (0, 0), r)

# the outline: that of the beast in the painting, without its ears and tail, the neck in small ledges, the right end in steps
CONTUR = [(813, 1012), (818, 1023), (866, 1029), (901, 1045), (928, 1068), (945, 1095), (956, 1100), (991, 1103), (996, 1095), (1020, 1094), (1077, 1099), (1090, 1093), (1122, 1095), (1135, 1107), (1153, 1101),
          (1161, 1117), (1196, 1118), (1224, 1122), (1229, 1114), (1262, 1117), (1270, 1111), (1298, 1110), (1309, 1098), (1329, 1099), (1346, 1093), (1356, 1101), (1377, 1105), (1402, 1099), (1452, 1087),
          (1464, 1074), (1502, 1073), (1513, 1060), (1527, 1064), (1544, 1076), (1559, 1093), (1571, 1107), (1605, 1111), (1648, 1113), (1659, 1103), (1687, 1105), (1703, 1107), (1711, 1100), (1734, 1095),
          (1759, 1093), (1792, 1092), (1824, 1086), (1843, 1074), (1847, 1056), (1862, 1049), (1867, 1024), (1861, 1003), (1848, 996), (1838, 984), (1840, 962), (1846, 950), (1858, 941), (1870, 936), (1873, 908),
          (1868, 896), (1873, 872), (1864, 853), (1846, 847), (1836, 838), (1836, 820), (1826, 810), (1812, 807), (1797, 801), (1790, 785), (1775, 769), (1744, 737), (1714, 722), (1707, 713), (1662, 693),
          (1616, 676), (1585, 670), (1545, 655), (1515, 651), (1489, 638), (1445, 632), (1415, 629), (1394, 617), (1367, 607), (1328, 606), (1315, 594), (1297, 589), (1224, 586), (1209, 594), (1188, 603),
          (1174, 608), (1160, 623), (1142, 641), (1132, 656), (1119, 673), (1088, 701), (1051, 745), (1037, 760), (1028, 782), (1015, 787), (1010, 797), (999, 803), (995, 815), (983, 822), (979, 834),
          (965, 842), (959, 856), (946, 864), (939, 876), (925, 886), (904, 904), (866, 941), (819, 993), (813, 1003)]
# the beast's own slabs, with their thickness: the hump, the five of the back, the two of the shoulder, the forehead
PLACI = [
    [(1030, 774), (1040, 757), (1056, 738), (1075, 716), (1088, 700), (1106, 684), (1119, 672), (1132, 655), (1142, 640), (1160, 622), (1174, 607), (1188, 602), (1209, 593), (1224, 585), (1280, 583), (1300, 588),
     (1318, 597), (1331, 610), (1343, 630), (1353, 648), (1358, 660), (1356, 668), (1351, 678), (1341, 688), (1326, 700), (1311, 710), (1295, 717), (1270, 724), (1240, 733), (1216, 740), (1200, 746), (1181, 759),
     (1166, 772), (1155, 782), (1142, 787), (1127, 783), (1112, 777), (1100, 773), (1086, 768), (1075, 762), (1068, 760), (1056, 768), (1044, 776), (1032, 780)],
    [(1341, 606), (1366, 605), (1382, 610), (1400, 618), (1415, 628), (1427, 641), (1438, 653), (1447, 670), (1456, 684), (1453, 691), (1445, 697), (1430, 699), (1414, 698), (1401, 693), (1389, 683), (1379, 671),
     (1369, 656), (1358, 645), (1349, 627), (1340, 612)],
    [(1414, 627), (1440, 631), (1466, 635), (1491, 639), (1511, 648), (1521, 656), (1531, 668), (1541, 682), (1546, 700), (1548, 712), (1541, 721), (1526, 725), (1505, 723), (1489, 717), (1474, 707), (1463, 697),
     (1457, 685), (1449, 667), (1437, 652)],
    [(1513, 649), (1540, 654), (1560, 660), (1582, 669), (1602, 675), (1620, 682), (1640, 695), (1647, 706), (1656, 722), (1663, 735), (1658, 743), (1650, 749), (1640, 756), (1632, 763), (1620, 766), (1604, 763),
     (1589, 753), (1574, 743), (1559, 731), (1547, 712), (1545, 695), (1538, 677), (1526, 660)],
    [(1600, 673), (1636, 683), (1664, 692), (1691, 705), (1709, 714), (1721, 724), (1725, 740), (1726, 752), (1719, 759), (1705, 765), (1689, 759), (1679, 751), (1669, 741), (1661, 728), (1653, 714), (1638, 697), (1620, 684)],
    [(1718, 722), (1745, 737), (1763, 752), (1777, 770), (1791, 785), (1798, 797), (1796, 806), (1780, 799), (1765, 791), (1750, 783), (1739, 775), (1727, 762), (1723, 745)],
    [(1157, 838), (1165, 819), (1174, 805), (1185, 790), (1200, 776), (1216, 769), (1235, 762), (1252, 755), (1275, 749), (1277, 738), (1285, 732), (1300, 728), (1320, 722), (1342, 719), (1361, 721), (1379, 725),
     (1391, 735), (1399, 745), (1407, 755), (1414, 768), (1421, 780), (1423, 790), (1416, 800), (1406, 806), (1403, 817), (1380, 826), (1356, 833), (1331, 839), (1311, 851), (1301, 863), (1290, 876), (1275, 889),
     (1251, 897), (1236, 906), (1223, 916), (1212, 920), (1200, 917), (1192, 906), (1187, 890), (1177, 870), (1169, 855), (1160, 846)],
    [(1222, 917), (1236, 906), (1251, 897), (1275, 889), (1290, 876), (1301, 863), (1311, 851), (1331, 839), (1356, 833), (1380, 826), (1402, 822), (1408, 840), (1407, 855), (1399, 866), (1386, 876), (1370, 884),
     (1352, 893), (1337, 903), (1325, 914), (1309, 924), (1290, 932), (1270, 940), (1254, 943), (1240, 939), (1228, 929)],
    [(812, 1003), (820, 994), (835, 979), (850, 961), (867, 941), (880, 927), (900, 904), (920, 892), (940, 884), (955, 880), (985, 881), (1005, 882), (1013, 890), (1008, 900), (1001, 915), (995, 926), (989, 936),
     (995, 942), (1000, 951), (1002, 962), (1000, 976), (997, 984), (984, 988), (970, 990), (955, 996), (941, 1002), (931, 1012), (920, 1018), (905, 1026), (890, 1033), (877, 1034), (860, 1029), (845, 1025),
     (832, 1021), (818, 1015), (811, 1009)]]

# the boulders, back to front: the painting it comes from; three points of it and where they come; the polygon it fills; its middle
# light, how much of its contrast stays, how dark the gap round it is and how wide, what is added to its sharpness
S, R, P, E = 'drum_stanci', 'drum_spre_rapa', 'drum_piatra', None                          # None = this very picture
VARF, LATURA = [(1262, 776), (1364, 765), (1272, 836)], [(1562, 604), (1624, 590), (1548, 664)]                 # two small broken stones
COLT = [(1262, 778), (1362, 768), (1290, 836)]
# the neck, the breast and the cheek: one big block, lit along its ridge
GAT = (R, [(1590, 390), (1420, 600), (1780, 410)], [(1034, 779), (902, 1000), (1196, 862)],
       [(1024, 776), (1066, 762), (1112, 778), (1142, 789), (1168, 792), (1166, 830), (1176, 868), (1196, 914), (1226, 938), (1262, 950), (1300, 946), (1286, 962), (1230, 984), (1186, 1008), (1150, 1044), (1112, 1050),
        (1060, 1040), (1000, 1030), (940, 1040), (880, 1040), (980, 980), (985, 884), (915, 890), (960, 838), (1000, 802)], 66, 0.70, 0.0, 9, 0.0)
BOLOVANI = [
    # what is seen in the gaps, in the dark: between the hump and the shoulder, and under the belly
    (S, [(1200, 604), (1430, 618), (1250, 722)], [(1040, 720), (1400, 690), (1110, 930)], [(990, 690), (1180, 640), (1330, 590), (1400, 600), (1450, 700), (1450, 830), (1330, 990), (1160, 990), (1000, 900)], 62, 0.75, 0.0, 9, 0.0),
    (R, [(120, 950), (320, 985), (130, 1070)], [(1410, 960), (1620, 985), (1420, 1100)], [(1390, 930), (1640, 930), (1640, 1140), (1390, 1140)], 46, 0.80, 0.0, 9, 0.0),
    # under the slabs of the back: layers that arch as the slabs do (they come mirrored)
    (P, [(1330, 714), (1010, 790), (1335, 772)], [(1376, 708), (1606, 768), (1392, 772)],
     [(1350, 690), (1400, 694), (1450, 700), (1500, 722), (1548, 728), (1580, 748), (1606, 758), (1604, 772), (1560, 783), (1520, 790), (1480, 794), (1440, 791), (1416, 780), (1396, 748), (1366, 722)], 88, 0.62, 0.20, 9, 0.0),
    (E, [(240, 850), (468, 868), (300, 905)], [(1592, 766), (1826, 806), (1640, 842)],
     [(1552, 790), (1590, 764), (1640, 762), (1700, 764), (1740, 774), (1790, 798), (1826, 806), (1840, 824), (1836, 842), (1790, 840), (1700, 848), (1640, 852), (1600, 850), (1570, 832), (1550, 812)], 90, 0.72, 0.20, 9, 0.0),
    # the flank: a broken block in two layers
    (P, [(1618, 490), (1738, 474), (1590, 640)], [(1420, 800), (1572, 790), (1418, 992)],
     [(1398, 800), (1420, 792), (1480, 797), (1530, 791), (1562, 784), (1576, 830), (1584, 880), (1570, 940), (1554, 990), (1500, 1002), (1452, 1002), (1436, 940), (1418, 900), (1400, 860)], 60, 0.62, 0.25, 9, 0.0),
    # the neck; the jaw under it, low and in the shade
    GAT,
    (R, [(100, 962), (330, 990), (110, 1072)], [(896, 1026), (1124, 1036), (902, 1114)],
     [(876, 1036), (925, 1028), (962, 1026), (1000, 1012), (1050, 1020), (1108, 1032), (1152, 1044), (1118, 1078), (1108, 1114), (930, 1114), (900, 1062)], 50, 0.78, 0.50, 9, 0.0),
    # the haunch: a broad front with old cracks, lit along its top and its left side; under it, a darker one
    (S, [(1100, 692), (1216, 576), (1452, 640)], [(1566, 968), (1622, 850), (1866, 868)],
     [(1556, 958), (1572, 905), (1590, 860), (1610, 847), (1660, 839), (1740, 835), (1800, 827), (1838, 839), (1872, 852), (1882, 880), (1878, 912), (1850, 942), (1790, 950), (1740, 958), (1690, 968), (1640, 976), (1608, 988), (1572, 982)],
     78, 0.80, 0.55, 9, 0.0),
    (R, [(1480, 560), (1700, 470), (1640, 600)], [(1556, 990), (1850, 960), (1800, 1090)],
     [(1608, 994), (1640, 982), (1690, 974), (1740, 964), (1790, 956), (1850, 948), (1866, 1000), (1880, 1030), (1856, 1080), (1800, 1100), (1790, 1015), (1764, 990), (1730, 980), (1700, 986), (1650, 1016), (1600, 1050),
      (1575, 1080), (1550, 1040), (1546, 1000), (1560, 984)], 47, 0.75, 0.35, 9, 0.0),
    # the foreleg: its dark front, then the long sloping face of one block, its foot in the grass
    (R, [(1500, 590), (1690, 430), (1650, 570)], [(1262, 1090), (1450, 948), (1452, 1050)],
     [(1250, 1050), (1272, 1024), (1320, 996), (1370, 973), (1402, 953), (1444, 938), (1462, 985), (1465, 1014), (1446, 1050), (1400, 1080), (1350, 1110), (1310, 1124), (1280, 1128), (1246, 1120)], 60, 0.78, 0.45, 9, 0.0),
    (R, [(1175, 662), (945, 902), (1165, 778)], [(1418, 884), (1118, 1084), (1408, 976)],
     [(1284, 958), (1330, 928), (1380, 898), (1416, 884), (1434, 904), (1444, 938), (1400, 955), (1370, 974), (1320, 997), (1274, 1024), (1268, 1050), (1270, 1100), (1240, 1116), (1106, 1114), (1112, 1080), (1140, 1050),
      (1184, 1006), (1230, 982)], 96, 0.60, 0.55, 9, 0.0),
    # the hind foot
    (P, [(1155, 588), (1250, 588), (1132, 658)], [(1668, 1004), (1778, 988), (1584, 1106)],
     [(1572, 1080), (1610, 1044), (1640, 1023), (1660, 1008), (1700, 983), (1732, 977), (1768, 987), (1796, 1014), (1808, 1050), (1802, 1094), (1760, 1112), (1700, 1120), (1650, 1122), (1554, 1116)], 80, 0.80, 0.60, 9, 0.0),
    # the ends of the two feet: broken stones, half sunk in the grass
    (R, COLT, [(1232, 1056), (1282, 1050), (1240, 1110)], [(1226, 1120), (1230, 1080), (1240, 1056), (1256, 1046), (1276, 1056), (1286, 1082), (1284, 1112)], 66, 0.80, 0.50, 6, 0.0),
    (P, LATURA, [(1112, 1072), (1166, 1052), (1104, 1118)], [(1100, 1116), (1106, 1088), (1122, 1064), (1144, 1051), (1160, 1058), (1172, 1080), (1174, 1118)], 84, 0.66, 0.50, 6, 0.0),
    (R, VARF, [(1172, 1062), (1232, 1050), (1176, 1118)], [(1164, 1122), (1166, 1084), (1178, 1058), (1198, 1042), (1222, 1048), (1234, 1074), (1234, 1122)], 90, 0.95, 0.60, 6, 0.0),
    (R, COLT, [(1692, 1064), (1744, 1056), (1700, 1116)], [(1686, 1124), (1688, 1086), (1702, 1060), (1722, 1052), (1742, 1064), (1750, 1090), (1748, 1120)], 62, 0.80, 0.50, 6, 0.0),
    (P, LATURA, [(1566, 1086), (1620, 1068), (1558, 1122)], [(1552, 1120), (1558, 1096), (1574, 1076), (1598, 1066), (1616, 1076), (1626, 1098), (1626, 1122)], 80, 0.66, 0.50, 6, 0.0),
    (R, VARF, [(1630, 1070), (1690, 1060), (1634, 1122)], [(1622, 1124), (1626, 1090), (1638, 1066), (1660, 1056), (1682, 1064), (1692, 1088), (1690, 1124)], 86, 0.95, 0.60, 6, 0.0),
]


def _zgomot(h, w, s, sam):
    """smooth noise, its middle 0 and its spread 1; s = the size of a blot"""
    n = cv2.resize(np.random.default_rng(sam).normal(0, 1, (int(h / s) + 3, int(w / s) + 3)).astype(np.float32), (w, h), interpolation=cv2.INTER_CUBIC)
    return n / n.std()


def _poli(h, w, p, moale=0.0):
    m = np.zeros((h, w), np.uint8)
    cv2.fillPoly(m, [np.int32(np.round(np.float32(p) * 8))], 255, cv2.LINE_AA, 3)
    m = m.astype(np.float32) / 255
    return B(m, moale) if moale > 0 else m


# ------------------------------------------------------------------------------------------------------------- the stone
def _rosu(a, placi):
    """the colours of the slabs, for each light: of their redder half and of their browner one (two tables of 256)"""
    s = placi > 0.97
    c = a[s]
    v, rg = c @ LUM, (c[:, 0] - c[:, 1]) / (c.sum(1) + 1)
    q = rg > 0.135                                                                        # without the pale stripes
    c, v, rg, x = c[q], v[q], rg[q], np.arange(256)
    med = np.array([np.median(rg[np.abs(v - i) < 4]) if (np.abs(v - i) < 4).sum() > 40 else np.nan for i in x])
    ok = ~np.isnan(med)
    lim, tabele = np.interp(x, x[ok], med[ok])[np.clip(v.astype(int), 0, 255)], []
    for semn in (1, -1):
        t, i = np.zeros((256, 3), np.float32), []
        for j in x:
            k = (np.abs(v - j) < 4) & (semn * (rg - lim) > 0)
            if k.sum() > 40:
                t[j] = np.median(c[k], 0)
                i.append(j)
        for k in range(3):
            t[:, k] = np.interp(x, i, t[i, k])
        t[:i[0]] = t[i[0]] * (x[:i[0]][:, None] / max(i[0], 1))
        f = np.clip((x - i[-1]) / (255 - i[-1] + 1e-6), 0, 1)[:, None]                       # lighter than any slab: pale sand
        t = cv2.GaussianBlur((t * (1 - f) + np.float32([255, 214, 176]) * f).astype(np.float32), (1, 9), 2.0)
        tabele.append(t * (x / np.maximum(t @ LUM, 1))[:, None])
    return tabele


def _coloreaza(l, tabele):
    h, w = l.shape
    l = np.clip(l, 0, 255)
    i = np.floor(l).astype(int)
    f = (l - i)[:, :, None]
    k = np.clip(0.5 + 0.30 * _zgomot(h, w, 46, 8) + 0.20 * _zgomot(h, w, 15, 9), 0, 1)[:, :, None]
    t = [q[i] * (1 - f) + q[np.minimum(i + 1, 255)] * f for q in tabele]
    return t[0] * k + t[1] * (1 - k)


def _rupt(m, sam, cat):
    """a mask whose edge is broken, as stone breaks"""
    h, w = m.shape
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    d = [cat * _zgomot(h, w, 22, sam + 2 * i) + 0.5 * cat * _zgomot(h, w, 7, sam + 2 * i + 1) for i in (0, 1)]
    return cv2.remap(m, xx + d[0], yy + d[1], cv2.INTER_LINEAR)


def _corp(a, placi, umbra):
    """the light of the whole body, boulder over boulder, then in the slabs' red"""
    h, w = a.shape[:2]
    with warnings.catch_warnings():
        warnings.simplefilter('ignore')                                                      # Act 1's files have a palette
        surse = {n: _f(Image.open(os.path.join(ZIUA3, n + '.png')))[:1080, :1920] @ LUM for n in (S, R, P)}
    surse[E] = a @ LUM
    q = surse[R][950:1075, 100:330]                                                          # under all of them, rough stone in the dark
    q = np.concatenate([np.concatenate([q, q[:, ::-1]], 1), np.concatenate([q[::-1], q[::-1, ::-1]], 1)], 0)
    l = np.tile((q - q.mean()) * 0.6 + 46, (h // len(q) + 1, w // q.shape[1] + 1))[:h, :w].astype(np.float32)
    for i, bolovan in enumerate(BOLOVANI):
        n, de, la, unde, ton, contrast, gol, lat, clar = bolovan
        t = np.vstack([cv2.getAffineTransform(np.float32(de), np.float32(la)), [0, 0, 1]])
        k = np.sqrt(abs(np.linalg.det(t[:2, :2])))
        q = B(surse[n], 0.45 / k) if k < 0.9 else surse[n]                                    # one made smaller does not sparkle
        q = cv2.warpPerspective(q, t, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT)
        q = q + clar * (q - B(q, 1.9))
        if bolovan is GAT:                                                                      # a few stems of grass grew before this one
            f = _poli(h, w, [(1060, 960), (1130, 950), (1200, 960), (1210, 1010), (1150, 1060), (1060, 1050)], 5)
            q = q * (1 - f) + np.minimum(q, cv2.morphologyEx(q, cv2.MORPH_OPEN, np.ones((5, 5), np.uint8)) + 6) * f
        m = B(_rupt(_poli(h, w, unde), 100 + 4 * i, 2.4), 1.2)
        l = l * (1 - gol * np.clip(B(m, lat) * 1.5, 0, 1) * (1 - m))
        l = l * (1 - m) + np.clip((q - q[m > 0.5].mean()) * contrast + ton, 6, 230) * m
    # the dark under the belly, between the legs; and the closed eye, a thin crack that follows the edge of the forehead slab
    l = l * (1 - 0.24 * _poli(h, w, [(1452, 1006), (1500, 1000), (1548, 1000), (1556, 1042), (1582, 1092), (1440, 1096), (1442, 1050)], 7))
    c = np.zeros((h, w), np.uint8)
    cv2.polylines(c, [np.int32(np.float32([(934, 1027), (952, 1028), (971, 1022), (988, 1011), (1001, 998)]) * 8)], False, 255, 3, cv2.LINE_AA, 3)
    c = B(_rupt(c.astype(np.float32) / 255, 61, 1.4), 0.8)
    l = l * (1 - 0.30 * B(np.roll(c, -3, 1), 3.0)) * (1 - 0.46 * c)
    l = np.clip(l + 0.5 * (l - B(l, 1.2)), 3, 245) * (1 - 0.45 * umbra * (1 - placi))
    return _coloreaza(l, _rosu(a, placi))


# ------------------------------------------------------------------------------------------------------------- the plain
def _taiere(e):
    """the path of least error through a band, from top to bottom: 0 on its left, 1 on its right"""
    c = e.copy()
    for y in range(1, len(c)):
        s = np.pad(c[y - 1], 1, constant_values=1e9)
        c[y] += np.minimum(np.minimum(s[:-2], s[1:-1]), s[2:])
    m, x = np.zeros_like(c), int(np.argmin(c[-1]))
    for y in range(len(c) - 1, -1, -1):
        m[y, x:] = 1
        if y:
            s = max(0, x - 1)
            x = s + int(np.argmin(c[y - 1, s:x + 2]))
    return m


def _umple(a, gol, bun, lat, peste, ton, raza, sam):
    """a hole of the painting (gol, 0..1) filled with square pieces of the painting itself, from where `bun` allows, joined along
    their least difference; ton = how much the light round the hole counts in the choice"""
    rng, (h, w) = np.random.default_rng(sam), gol.shape
    ys, xs = np.nonzero(gol > 0.01)
    x0, x1, y0, y1 = xs.min() - peste - 6, xs.max() + 7, ys.min() - peste - 6, ys.max() + 7
    z = np.s_[max(0, y0 - 120):min(h, y1 + 120 + lat), max(0, x0 - 120):min(w, x1 + 120 + lat)]
    t = np.zeros_like(a)
    t[z] = _din(a[z], (gol[z] < 0.01).astype(np.float32), raza)
    ok = cv2.erode((bun & (gol < 0.01)).astype(np.uint8), np.ones((lat, lat), np.uint8), anchor=(0, 0), borderType=cv2.BORDER_CONSTANT, borderValue=0)
    c = np.argwhere(ok[::2, ::2]) * 2
    c = c[(c[:, 0] + lat < h) & (c[:, 1] + lat < w)]
    mic, o, idx = cv2.blur(a, (4, 4)), np.arange(2, lat - 1, 4)[:lat // 4], np.arange(lat)
    f = mic[c[:, 0][:, None, None] + o[None, :, None], c[:, 1][:, None, None] + o[None, None, :]].reshape(len(c), -1).astype(np.float32)
    f2, luat, sus = (f ** 2).sum(1), np.zeros(len(c), np.float32), min(500, len(c) - 1)
    out, pus = a * (gol < 0.01)[:, :, None], gol < 0.01
    for y in range(y0, y1, lat - peste):
        for x in range(x0, x1, lat - peste):
            if gol[y:y + lat, x:x + lat].max(initial=0) < 0.01:
                continue
            q = cv2.blur(t[y:y + lat, x:x + lat], (4, 4))[o[:, None], o[None, :]].ravel()
            e = (f2 - 2 * f @ q + (q ** 2).sum()) / q.size * ton + luat
            k = np.argpartition(e, sus)[:sus]
            p = a[c[k, 0][:, None, None] + idx[None, :, None], c[k, 1][:, None, None] + idx[None, None, :]]
            u, v = pus[y:y + lat, x:x + lat], out[y:y + lat, x:x + lat]
            b = np.argsort(e[k] + (((p - v) ** 2).mean(3) * u).sum((1, 2)) / max(1, u.sum()))[:3]
            b = b[rng.choice(3, p=[0.6, 0.25, 0.15])]
            m, d = np.ones((lat, lat), np.float32), ((p[b] - v) ** 2).mean(2)
            if u[:, :peste].mean() > 0.5:
                m[:, :peste] = _taiere(np.where(u, d, 0)[:, :peste])
            if u[:peste].mean() > 0.5:
                m[:peste] = np.minimum(m[:peste], _taiere(np.where(u, d, 0)[:peste].T).T)
            m = np.where(u, B(m, 0.9), 1.0)[:, :, None]
            out[y:y + lat, x:x + lat], pus[y:y + lat, x:x + lat] = v * (1 - m) + p[b] * m, True
            luat *= 0.98
            luat[(np.abs(c[:, 0] - c[k[b], 0]) < lat * 0.55) & (np.abs(c[:, 1] - c[k[b], 1]) < lat * 0.55)] += 200
    return out


def _campia(a):
    """the plain behind the rock, without what gave the beast away: its far ear, its tail, and the puff of dust at its rump"""
    h, w = a.shape[:2]
    z = lambda p, moale: zona(h, w, p, moale)[:, :, 0]
    langa = cv2.dilate((_poli(h, w, CONTUR) > 0.01).astype(np.uint8), np.ones((15, 15), np.uint8)) > 0
    # the ear: the stones and the bush painted there the second time
    n = a.copy()
    n[4:1516] = _f(Image.open(os.path.join(GEN, 'pietros_2.png')).convert('RGB').resize((2688, 1512), Image.LANCZOS))
    m = z([(852, 962), (850, 905), (868, 866), (902, 850), (944, 858), (952, 880), (920, 900), (880, 936)], 3.0)[:, :, None]
    a = a * (1 - m) + n * m
    # the puff: where it is thin, the dust is lifted off what is painted under it; where it is thick, heath from beside it
    loc = z([(1780, 880), (1770, 770), (1800, 756), (1830, 730), (1860, 712), (1910, 704), (1960, 704), (2010, 706), (2060, 716), (2100, 736), (2116, 780), (2104, 816), (2060, 834), (2024, 826), (1990, 828),
             (1968, 836), (1948, 830), (1920, 830), (1896, 844), (1870, 856), (1840, 866)], 9.0)
    f = np.clip((B(a[:, :, 0] - a[:, :, 1], 4.0) - 33) / 59, 0, 1) * loc
    k = np.clip(f, 0, 0.62)[:, :, None]
    c = (a - np.float32([214, 124, 90]) * k) / (1 - k)
    c = c - (np.clip(B(c[:, :, 0] - c[:, :, 1], 3.0) - 34, 0, 60) * loc)[:, :, None] * np.float32([0.62, -0.05, -0.05])
    c = 0.45 * np.clip(c, 0, 255) + 0.55 * cv2.medianBlur(np.clip(c, 0, 255).astype(np.uint8), 3)
    k = np.clip(f * 3, 0, 1)[:, :, None]
    a = a * (1 - k) + c * k
    gol = np.maximum(np.clip((B(f, 7.0) - 0.30) / 0.14, 0, 1), z([(1786, 846), (1782, 796), (1806, 792), (1836, 800), (1850, 822), (1866, 850), (1846, 856)], 4.0))
    gol[gol < 0.02] = 0
    bun = np.zeros((h, w), bool)
    for y0, y1, x0, x1 in ((684, 760, 1850, 2050), (740, 850, 2070, 2150), (800, 850, 2084, 2230), (860, 985, 1870, 1935), (925, 985, 1880, 2060)):
        bun[y0:y1, x0:x1] = True
    q = _umple(a, gol, bun & (gol < 0.01) & ~langa & (f < 0.16), 36, 13, 1.0, 20, 4)
    s, t = np.s_[640:960, 1740:2200], np.zeros_like(a)
    t[s] = _din(a[s], ((gol[s] < 0.01) & (_poli(h, w, CONTUR)[s] < 0.01)).astype(np.float32), 16)
    q = q + 0.75 * (B(t, 6) - B(q, 14)) * (np.clip(B((gol > 0.01).astype(np.float32), 3), 0, 1) * (gol > 0.01))[:, :, None]
    a = a * (1 - gol[:, :, None]) + q * gol[:, :, None]
    # and the colour of the heath round it, over the whole place: nothing red is left behind the rock
    s = np.s_[600:960, 1720:2260]
    t = _din(a[s], ((loc[s] < 0.03) & (_poli(h, w, CONTUR)[s] < 0.01)).astype(np.float32), 26)
    d = B(t, 12) - B(a[s], 20)
    d = d - 0.75 * (d @ LUM)[:, :, None]                                                         # its hue more than its light
    a[s] = a[s] + 0.85 * d * np.clip(loc[s] * 1.4, 0, 1)[:, :, None] * (_poli(h, w, CONTUR)[s] < 0.01)[:, :, None]
    # the tail: grass from its right, darker toward the foot of the rock
    gol = z([(1846, 1100), (1840, 1070), (1846, 1030), (1838, 1006), (1826, 990), (1846, 970), (1852, 930), (1848, 880), (1868, 884), (1884, 930), (1896, 980), (1898, 1020), (1884, 1056), (1870, 1090)], 3.0)
    gol[gol < 0.02] = 0
    bun = np.zeros((h, w), bool)
    bun[880:1075, 1896:1945] = bun[935:985, 1896:2050] = True
    q = _umple(a, gol, bun, 32, 12, 0.6, 14, 3)
    um = 1 - np.interp(np.arange(h), [900, 980, 1040, 1090], [0.92, 0.74, 0.62, 0.78])[:, None] * np.ones((1, w))
    q = q * (1 - np.clip((1930 - np.arange(w)) / 70, 0, 1)[None, :] * um)[:, :, None].astype(np.float32)
    return a * (1 - gol[:, :, None]) + q * gol[:, :, None]


# -------------------------------------------------------------------------------------------------------------- the dust
PRAF, PRAF_SUS = np.float32([200, 107, 80]), np.float32([222, 134, 102])
SUVOAIE = [([(1184, 898), (1180, 930), (1177, 970), (1176, 1000), (1174, 1044)], 10), ([(1301, 914), (1298, 960), (1299, 1000), (1303, 1050), (1306, 1078)], 9),
           ([(1412, 806), (1414, 850), (1417, 900), (1416, 950), (1416, 1000), (1416, 1050), (1416, 1080)], 13), ([(1611, 762), (1608, 800), (1606, 850), (1603, 880), (1590, 920), (1577, 960)], 14)]


def _suvoi(a, linie, lat):
    """how much dust there is in a stream of the painting: what is redder and lighter than both its sides (0..1)"""
    h, w = a.shape[:2]
    r, rosu, ys, xx = np.zeros((h, w), np.float32), a[:, :, 0], np.arange(int(linie[0][1]), int(linie[-1][1]) + 1), np.arange(w)
    cx = np.interp(ys, [p[1] for p in linie], [p[0] for p in linie])
    lin = lambda k0, k1: cv2.GaussianBlur(np.float32([rosu[y, int(c + k0 * lat):int(c + k1 * lat)].mean() for y, c in zip(ys, cx)]).reshape(-1, 1), (1, 0), sigmaX=1, sigmaY=9).ravel()
    for y, c, st, dr in zip(ys, cx, lin(-2.6, -1.7), lin(1.7, 2.6)):
        z = slice(int(c - 2.4 * lat), int(c + 2.4 * lat) + 1)
        u = (xx[z] - c) / lat
        fund = st + (dr - st) * np.clip((u + 2) / 4, 0, 1)
        r[y, z] = np.clip((rosu[y, z] - fund) / (PRAF[0] - fund), 0, 0.85) * np.exp(-(u / 1.35) ** 4)
    return r


def _curge(b, s, dx, dy, y0, y1, tarie, jos):
    """a stream laid (dx, dy) from where it was, between y0 and y1; the stone behind it is always seen a little"""
    yy = np.arange(len(b), dtype=np.float32)[:, None]
    q = np.roll(s, (dy, dx), (0, 1)) * np.clip((yy - y0) / 8, 0, 1) * np.clip((y1 - yy) / jos, 0, 1) * tarie
    q = (0.60 * (1 - np.exp(-q / 0.60)))[:, :, None]
    return b * (1 - q) + PRAF_SUS * q


def _gramajoara(b, x, y, lat, inalt, panta, sam):
    """a small heap of dust on a ledge; (x, y) = the middle of its foot"""
    L, H = int(lat * 2.2), int(inalt * 2 + 14)
    z = np.s_[y - H:y + H, x - L:x + L]
    yy, xx = np.mgrid[z].astype(np.float32)
    u, v = (xx - x) / lat, (y + panta * (xx - x)) - yy
    gr = B(np.random.default_rng(sam).normal(0, 1, u.shape).astype(np.float32), 0.8)
    gr /= gr.std()
    m = np.clip((inalt * np.clip(1 - np.abs(u) ** 1.15, 0, 1) - v) / 1.8 + 0.5 + 0.35 * gr, 0, 1) * np.clip((v + 2.5) / 2.5, 0, 1) * np.clip((1.05 - np.abs(u)) * 5, 0, 1)
    r = np.exp(-(u / 0.95) ** 2 - ((v - 0.3 * inalt) / (0.9 * inalt + 3)) ** 2) * np.clip(gr - 0.9, 0, 1) * 0.7                 # grains round it
    m = np.clip(B(m, 0.7) * 0.86 + r, 0, 0.9)[:, :, None]
    b[z] = b[z] * (1 - m) + np.float32([196, 106, 78]) * np.clip(0.80 + 0.16 * v / inalt - 0.12 * u + 0.09 * gr, 0.5, 1.12)[:, :, None] * m


def _praful(b, a, fire):
    """the dust of the painting, as thin and as grainy as it is there: it runs from under the slabs and out of the dark cracks,
    never over a bare face, and gathers in small heaps where it lands"""
    h, w = b.shape[:2]
    g = _poli(h, w, [(1330, 1100), (1352, 1082), (1384, 1068), (1412, 1059), (1440, 1066), (1474, 1083), (1492, 1100), (1470, 1112), (1400, 1116), (1346, 1112)], 5)[:, :, None]
    b = b * (1 - g) + a * g                                                                    # the painting's own heap, in the grass
    for x, y, lat, inalt, panta, sam in ((1204, 1002, 17, 8, -0.42, 3), (1299, 976, 15, 7, -0.36, 5), (1604, 853, 20, 9, -0.16, 7), (1550, 1078, 20, 9, 0.0, 9)):
        _gramajoara(b, x, y, lat, inalt, panta, sam)
    s = [_suvoi(a, *q) for q in SUVOAIE]
    crapatura = np.zeros_like(s[2])
    crapatura[:, 1356:1477] = s[2][:, 1356:1477][:, ::-1]                                       # the long one again, mirrored
    for q, dx, dy, y0, y1, tarie, jos in ((s[0], 26, 20, 920, 1000, 1.6, 10), (s[1], -2, 22, 936, 974, 1.9, 8), (s[2], 0, 0, 806, 1078, 1.9, 12), (s[3], 0, 2, 766, 962, 1.6, 70),
                                          (crapatura, 136, -2, 804, 1074, 1.7, 12)):
        b = _curge(b, q, dx, dy, y0, y1, tarie, jos)
    f = (fire * _poli(h, w, [(1500, 1040), (1600, 1040), (1600, 1110), (1500, 1110)], 4))[:, :, None]
    return b * (1 - f) + a * f


def _rasuflarea(b, a, placi):
    """the painting's puff of dust, mirrored, about half as large and fainter: it comes from behind the grey stone at the left end,
    where the nostrils are"""
    h, w = b.shape[:2]
    x0, y0, x1, y1 = 1796, 690, 2130, 860
    rg = a[y0:y1, x0:x1, 0] - a[y0:y1, x0:x1, 1]
    fin = np.clip((B(rg, 0.5) - 30) / 62, 0, 1.6)
    f = np.clip((B(rg, 3.5) - 34) / 58, 0, 1) * np.clip(fin / (B(fin, 3.5) + 0.12), 0.2, 2.2)       # its cloud and its grains
    yy, xx = np.mgrid[0:y1 - y0, 0:x1 - x0].astype(np.float32)
    f = f * np.clip(1.15 - np.hypot((xx - 95) / 235, (yy - 88) / 84) ** 2, 0, 1) * np.clip(xx / 10, 0, 1)
    k, (px, py) = 0.60, (822, 1012)                                                                # where its beginning comes
    q = cv2.warpAffine(B(f, 0.6), np.float32([[-k, 0, px + k * (1797 - x0)], [0, k * 1.15, py - k * 1.15 * (808 - y0)]]), (w, h), flags=cv2.INTER_AREA)
    fata = _poli(h, w, [(560, 1100), (590, 1062), (640, 1038), (700, 1026), (760, 1020), (800, 1020), (840, 1022), (880, 1032), (920, 1052), (940, 1085), (950, 1120), (560, 1130)], 1.0)
    q = (np.clip(q * 1.15, 0, 0.5) * (1 - fata) * (1 - placi) * (1 - _poli(h, w, CONTUR, 1.0)))[:, :, None]
    return b * (1 - q) + np.float32([214, 126, 96]) * q


def stanca(im):
    """pietros_1.png with the rock in the beast's place"""
    a = _f(im)
    h, w = a.shape[:2]
    placi = np.maximum.reduce([_poli(h, w, p) for p in PLACI])
    umbra = np.maximum(np.roll(B(placi, 5), (9, 3), (0, 1)), 0.75 * np.roll(B(placi, 12), (20, 7), (0, 1)))         # what the slabs cast under them
    m = _poli(h, w, CONTUR, 0.6)
    # the painting's own grass stays before the foot of the rock, blade by blade
    yy, xx = np.arange(h)[:, None], np.arange(w)[None, :]
    fire = np.clip((B(a[:, :, 1] - a[:, :, 2], 0.6) - 26) / 12, 0, 1) * np.clip((B(a @ LUM, 0.6) - 58) / 22, 0, 1) * np.clip((yy - 1030) / 20, 0, 1)
    lin = np.interp(xx[0], [900, 960, 1060, 1130, 1230, 1300, 1330, 1450, 1540, 1600, 1700, 1800, 1870], [1100, 1098, 1096, 1104, 1112, 1110, 1096, 1090, 1088, 1102, 1100, 1084, 1078])[None, :]
    fire = np.maximum(fire, np.clip((yy - lin - 5 * np.sin(xx / 13.0) - 4 * np.sin(xx / 5.7 + 1)) / 9, 0, 1))
    m = (m * (1 - fire * (m > 0.02)))[:, :, None]
    p = placi[:, :, None]
    b = _campia(a) * (1 - m) + _corp(a, placi, umbra) * m
    b = b * (1 - p) + a * p
    return _im(_rasuflarea(_praful(b, a, fire), a, placi))
