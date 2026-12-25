"""The bay with Brother Elian: its bones, where each one's hold reaches, its walk and its rest (see calare.py)."""
import math

import numpy as np

from calare import Animal, Picior, mers, neted, odihna as _odihna, patura
from zimbrac import _amesteca, _dist, clipa, dealungul, tine

PPU = 212
DEP_F, DEP_S = (52, -11), (50, -10)        # where the far legs stand beside the near ones (cal_bucati.py shifts them so)


def _d(p, q):
    return (p[0] + q[0], p[1] + q[1])


OASE = {
    "trup": (None, (770, 900), (1170, 900)),
    "burta": ("trup", (800, 1180), (800, 1350)),
    "gat": ("trup", (1235, 955), (1640, 715)),
    "cap": ("gat", (1640, 715), (1885, 1020)),
    "ureche_a": ("cap", (1716, 665), (1658, 548)),
    "ureche_d": ("cap", (1764, 625), (1770, 545)),
    "haturi": ("gat", (1400, 1050), (1400, 1150)),
    "coada1": ("trup", (385, 846), (262, 905)),
    "coada2": ("coada1", (262, 905), (170, 1030)),
    "coada3": ("coada2", (170, 1030), (125, 1220)),
    "coada4": ("coada3", (125, 1220), (108, 1450)),
    "coada5": ("coada4", (108, 1450), (105, 1690)),
    "desaga": ("trup", (475, 868), (470, 1180)),
}
_FATA = {"umar": ((1185, 885), (1082, 1262)), "antebrat": ((1082, 1262), (1106, 1562)), "fluier_f": ((1106, 1562), (1096, 1787)), "copita_f": ((1096, 1787), (1196, 1915))}
_SPATE = {"coapsa": ((345, 985), (452, 1256)), "gamba": ((452, 1256), (226, 1502)), "fluier_s": ((226, 1502), (184, 1777)), "copita_s": ((184, 1777), (268, 1915))}
for _l, _q in (("a", None), ("d", 1)):
    _p = "trup"
    for _n, (_h, _t) in _FATA.items():
        OASE[_n + "_" + _l] = (_p, _h if _q is None else _d(_h, DEP_F), _t if _q is None else _d(_t, DEP_F))
        _p = _n + "_" + _l
    _p = "trup"
    for _n, (_h, _t) in _SPATE.items():
        OASE[_n + "_" + _l] = (_p, _h if _q is None else _d(_h, DEP_S), _t if _q is None else _d(_t, DEP_S))
        _p = _n + "_" + _l
OASE.update({
    "bazin_elian": ("trup", (820, 830), (838, 690)),
    "trunchi_elian": ("bazin_elian", (842, 665), (850, 485)),
    "piept_elian": ("trunchi_elian", (850, 485), (882, 312)),
    "cap_elian": ("piept_elian", (900, 305), (912, 84)),
    "maneca_elian": ("trunchi_elian", (800, 620), (868, 800)),
    "maini_elian": ("trup", (985, 672), (1130, 680)),
    "rasa_elian": ("trup", (800, 960), (780, 1340)),
    "tabard_elian": ("trup", (985, 850), (1050, 1200)),
    "snur_elian": ("bazin_elian", (815, 800), (775, 1140)),
    "cizma_elian": ("trup", (945, 1230), (960, 1460)),
})

Z_TRUP = [
    ("gat", [(1190, 560), (1500, 500), (2048, 500), (2048, 1150), (1560, 1130), (1420, 1060), (1330, 1010), (1235, 880), (1160, 760)], 130, 1),
    ("cap", [(1690, 480), (2048, 480), (2048, 1150), (1760, 1100), (1650, 960), (1590, 850), (1610, 740), (1660, 640)], 62, 1),
    ("umar_a", [(1090, 1000), (1200, 940), (1300, 1040), (1290, 1200), (1230, 1330), (1030, 1330), (1040, 1180)], 100, 1),
    ("coapsa_a", [(225, 960), (380, 930), (490, 1080), (500, 1200), (450, 1290), (230, 1330), (180, 1150)], 100, 1),
    ("burta", [(560, 1230), (980, 1230), (1000, 1420), (540, 1420)], 80, .8),
    ("trup", [(560, 700), (1060, 700), (1080, 790), (1120, 1170), (1000, 1200), (560, 1205)], 34, .8),
    ("trup", patura((900, 980), [(1078, 760), (1080, 850), (1100, 1000), (1126, 1172), (1132, 1230)], [(960, 1208), (1040, 1196), (1124, 1176), (1300, 1150)],
                    [(760, 60), (900, 90), (1050, 170), (1250, 190)], 70), None, 1),
    ("ureche_a", [(1640, 528), (1665, 540), (1712, 600), (1742, 640), (1730, 676), (1692, 676), (1662, 620)], 14, 1),
    ("ureche_d", [(1755, 530), (1785, 530), (1782, 600), (1772, 630), (1738, 618)], 10, 1),
]
Z_ELIAN = [
    ("trunchi_elian", [(560, 730), (760, 745), (900, 722), (960, 650), (1000, 585), (1110, 530), (1110, 30), (560, 30)], 52, 1),
    ("piept_elian", [(560, 510), (1110, 490), (1110, 30), (560, 30)], 85, 1),
    ("cap_elian", [(690, 295), (790, 330), (880, 374), (990, 356), (1050, 300), (1100, 200), (1100, 30), (690, 30)], 38, 1),
    ("maneca_elian", [(640, 610), (760, 640), (930, 640), (945, 700), (880, 830), (760, 800), (640, 700)], 42, .75),
    ("maini_elian", [(950, 660), (1010, 600), (1170, 590), (1170, 790), (1010, 770), (945, 720)], 38, 1),
    ("trup", [(580, 890), (700, 868), (900, 838), (1000, 850), (1130, 980), (1130, 1260), (1000, 1280), (640, 1220), (580, 1020)], 60, 1),
    ("rasa_elian", [(600, 1130), (1000, 1130), (1010, 1300), (880, 1330), (740, 1420), (600, 1300)], 75, .85),
    ("tabard_elian", [(985, 1010), (1120, 1010), (1130, 1260), (1000, 1260)], 40, .85),
    ("cizma_elian", [(850, 1310), (985, 1300), (1000, 1240), (1030, 1240), (1130, 1390), (1130, 1500), (850, 1500)], 26, 1),
    ("snur_elian", [(748, 830), (838, 812), (836, 1060), (792, 1165), (738, 1165)], 16, .9),
]


def animal(bucati):
    a = Animal("Cal", PPU, OASE, bucati)

    def trup(x, y):
        return a.zone("trup", Z_TRUP, x, y)

    def fata(l):
        def f(x, y):
            w = a.lant(x, y, [f"umar_{l}", f"antebrat_{l}", f"fluier_f_{l}", f"copita_f_{l}"], [82, 46, 36])
            if l == "d":
                return w
            return _amesteca(trup(x, y), w, neted((y - 1222) / 92.0))
        return f

    def spate(l):
        def f(x, y):
            w = a.lant(x, y, [f"coapsa_{l}", f"gamba_{l}", f"fluier_s_{l}", f"copita_s_{l}"], [88, 46, 36])
            if l == "d":
                return w
            d = _dist(x, y, [(600, 1060), (590, 1150), (560, 1212)])
            sus = np.interp(x, [150, 215, 340, 520, 600], [1142, 1152, 1206, 1236, 1240])
            return _amesteca(trup(x, y), w, neted((y - sus) / 100.0) * neted(d / 100.0))
        return f

    def haturi(x, y):
        linie = [(1052, 712), (1062, 733), (1085, 780), (1115, 830), (1150, 880), (1190, 925), (1240, 970), (1290, 1010), (1340, 1040), (1390, 1062), (1440, 1078), (1490, 1088), (1540, 1090),
                 (1590, 1084), (1640, 1072), (1690, 1052), (1740, 1025), (1792, 992)]
        t = dealungul(linie, x, y)
        t = np.where((x > 1100) & (y < 790), 0, t)          # the far rein's end stays with the far hand
        m = np.clip(1 - t / .5, 0, 1)
        c = np.clip((t - .5) / .5, 0, 1)
        return {"maini_elian": m, "cap": c, "haturi": 1 - m - c}

    g = a.greutati
    g["trup"] = (trup, "trup", 26)
    g["picior_fata_a"], g["picior_fata_d"] = (fata("a"), "antebrat_a", 18), (fata("d"), "antebrat_d", 18)
    g["picior_spate_a"], g["picior_spate_d"] = (spate("a"), "gamba_a", 20), (spate("d"), "gamba_d", 20)
    g["coada"] = (lambda x, y: a.lant(x, y, ["coada1", "coada2", "coada3", "coada4", "coada5"], [56, 60, 66, 70]), "coada2", 22)
    g["desaga"] = (lambda x, y: {"desaga": np.ones(len(x))}, "desaga", 90)
    g["haturi"] = (haturi, "haturi", 16)
    g["elian"] = (lambda x, y: a.zone("bazin_elian", Z_ELIAN, x, y), "trunchi_elian", 20)
    return a


# ---------------------------------------------------------------- the walk
SECUNDE, CHEI, BETA = 1.9, 76, .63


def picioare(a):
    out = []
    for l, faza in (("a", 0.0), ("d", 0.5)):
        dx, dy = (0, 0) if l == "a" else DEP_S
        out.append(Picior(a, (f"coapsa_{l}", f"gamba_{l}", f"fluier_s_{l}", f"copita_s_{l}"), "spate", faza, (154 + dx, 1928 + dy), (278 + dx, 1924 + dy), [(262 + dx, 1931 + dy)],
                          mijloc=140, ridica=18, desprinde=24, varf_jos=46, indoaie=.15))
        dx, dy = (0, 0) if l == "a" else DEP_F
        out.append(Picior(a, (f"umar_{l}", f"antebrat_{l}", f"fluier_f_{l}", f"copita_f_{l}"), "fata", faza + .25, (1086 + dx, 1929 + dy), (1211 + dx, 1925 + dy), [(1196 + dx, 1931 + dy)],
                          mijloc=-10, ridica=22, desprinde=26, varf_jos=54, cot=.36, umar_sus=12))
    return out


def unda(phi, varf, de=2):
    return math.cos(2 * math.pi * de * (phi - varf))


def spinare(phi):
    greaban, crupa = 9.5 * unda(phi, .25 + BETA / 2), 9.0 * unda(phi, BETA / 2)
    y = crupa + (greaban - crupa) * (770 - 345) / (1185 - 345) - 9
    return y, math.degrees(math.atan2(greaban - crupa, 1185 - 345)), 3.0 * unda(phi, .16)


def restul(phi, z):
    z.rot["gat"] = -1.9 * unda(phi, .27)
    z.rot["cap"] = -1.3 * unda(phi, .30)
    z.rot["ureche_a"] = 3.0 * unda(phi, .40) + 2.0 * math.sin(2 * math.pi * phi)
    z.rot["ureche_d"] = 2.5 * unda(phi, .42)
    z.pos["burta"] = np.array([0, 2.5 * unda(phi, .36)])
    for i, (g, l) in enumerate(((1.2, .05), (1.6, .12), (2.2, .20), (3.0, .29), (3.8, .38))):
        z.rot[f"coada{i + 1}"] = g * math.sin(2 * math.pi * (phi - l)) + .3 * g * math.sin(4 * math.pi * (phi - l))
    z.rot["desaga"] = 1.0 * unda(phi, .315 + .11)
    urma = .125
    y0, p, _ = spinare(phi)
    y1 = spinare(phi - urma)[0]
    z.pos["bazin_elian"] = np.array([2.2 * unda(phi, .1 + urma), (y1 - y0) * .35])
    inclina = lambda q: -1.35 * spinare(q - urma)[1] + .5 * math.sin(2 * math.pi * (q - .18 - urma))
    z.rot["bazin_elian"] = -p * .6
    z.rot["trunchi_elian"] = inclina(phi) * .62 - p * .4
    z.rot["piept_elian"] = inclina(phi - .035) * .5
    z.rot["cap_elian"] = -inclina(phi - .06) * .9
    z.rot["maneca_elian"] = 1.6 * unda(phi, .315 + .22)
    z.pos["maini_elian"] = np.array([4.5 * unda(phi, .05), 2.5 * unda(phi, .1)])
    z.pos["haturi"] = np.array([2.0 * unda(phi, .1), 7.0 * unda(phi, .30)])
    z.rot["rasa_elian"] = 1.0 * unda(phi, .315 + .20) + .5 * math.sin(2 * math.pi * (phi - .35))
    z.rot["tabard_elian"] = 1.1 * unda(phi, .315 + .24)
    z.rot["snur_elian"] = 2.6 * unda(phi, .315 + .22) + 1.4 * math.sin(2 * math.pi * (phi - .3))
    z.rot["cizma_elian"] = 1.3 * unda(phi, .315 + .17) + .5 * math.sin(2 * math.pi * (phi - .35))


def mersul(a):
    p = picioare(a)
    return mers(a, SECUNDE, CHEI, BETA, p, {"os": "trup", "miscare": spinare}, restul), p


# ---------------------------------------------------------------- the rest: eight seconds and a half, a hind hoof tipped most of the time
ODIHNA_S, ODIHNA_K = 8.5, 128


def _sta(phi, i):
    # the near hind (0) rests on its toe and only now and then takes its share of the weight
    if i == 0:
        s = 1 - tine(phi, 5.6, .5, 7.4, .6, ODIHNA_S)
        return 172 + 16 * s, 0, -31 * s
    return ((0, 0, 0), (-36, 0, 0), (40, 0, 0), (86, 0, 0))[i]


def _stand(phi, z):
    lent = lambda f, n=1: math.sin(2 * math.pi * (n * phi - f))
    piept = .5 - .5 * math.cos(2 * math.pi * 3 * phi)
    s = 1 - tine(phi, 5.6, .5, 7.4, .6, ODIHNA_S)
    z.pos["trup"] = np.array([2.6 * lent(.1), -6 + 1.8 * piept - 3.5 * s])
    z.rot["trup"] = .14 * lent(.3) + .38 * s
    z.pos["burta"] = np.array([0, 3.0 - 7.5 * piept])
    jos = tine(phi, .9, 1.3, 3.6, 1.5, ODIHNA_S)                   # the head sinks for a while
    z.rot["gat"] = -3.2 + 1.0 * lent(.15) - 4.5 * jos
    z.rot["cap"] = 1.0 + .8 * lent(.27) + 1.5 * jos + 2.2 * clipa(phi, 4.5, .5, ODIHNA_S) - 1.6 * clipa(phi, 4.9, .5, ODIHNA_S)
    z.rot["ureche_a"] = 2.0 * lent(.4) + 10 * tine(phi, 2.3, .16, 3.0, .2, ODIHNA_S) + 13 * clipa(phi, 6.2, .3, ODIHNA_S)
    z.rot["ureche_d"] = 1.5 * lent(.6) - 7 * tine(phi, 4.4, .16, 5.1, .2, ODIHNA_S)
    for i, (g, l) in enumerate(((.7, .05), (1.0, .10), (1.5, .16), (2.2, .22), (2.8, .28))):
        val = clipa(phi, 3.3 + .14 * i, 1.5, ODIHNA_S) - .75 * clipa(phi, 4.3 + .14 * i, 1.5, ODIHNA_S)
        z.rot[f"coada{i + 1}"] = g * lent(l) + (1.2 + 1.9 * i) * val
    z.rot["desaga"] = .3 * lent(.2) + .25 * piept
    q = .5 - .5 * math.cos(2 * math.pi * (3 * phi - .3))
    z.rot["bazin_elian"] = -z.rot["trup"] * .6
    z.rot["trunchi_elian"] = .6 * lent(.1) - .5 * q
    z.rot["piept_elian"] = .35 * lent(.16) + .6 * q
    z.scale["piept_elian"] = np.array([1 + .010 * q, 1 + .006 * q])
    z.pos["bazin_elian"] = np.array([1.5 * lent(.2), 0])
    z.rot["cap_elian"] = .8 * lent(.3) - 3.4 * tine(phi, 1.6, 1.0, 3.9, 1.1, ODIHNA_S)      # he looks down at the horse's neck
    z.rot["maneca_elian"] = .9 * lent(.35)
    z.pos["maini_elian"] = np.array([2.0 * lent(.2) + 5 * jos, 1.5 * lent(.35) - 3 * jos])
    z.pos["haturi"] = np.array([1.5 * lent(.3), 6.0 + 3.0 * lent(.2) - 5 * jos])
    z.rot["rasa_elian"] = .5 * lent(.4)
    z.rot["tabard_elian"] = .5 * lent(.45)
    z.rot["snur_elian"] = 1.3 * lent(.35) + .5 * lent(.2, 2)
    z.rot["cizma_elian"] = .6 * lent(.5)


def odihna(a):
    return _odihna(a, ODIHNA_S, ODIHNA_K, picioare(a), _sta, _stand)
