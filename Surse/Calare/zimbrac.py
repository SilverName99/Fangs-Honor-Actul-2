"""The zimbrac with Vale and Finn: its bones, where each one's hold reaches, its walk and its rest (see calare.py)."""
import math

import numpy as np

from calare import Animal, Picior, mers, neted, odihna as _odihna, patura

PPU = 236
DEP_F, DEP_S = (70, -12), (64, -10)        # where the far legs stand beside the near ones (zimbrac_bucati.py shifts them so)


def _d(p, q):
    return (p[0] + q[0], p[1] + q[1])


OASE = {
    # name: (parent, head, tail), pixels of the canvas, y down
    "trup": (None, (820, 1010), (1220, 1010)),
    "burta": ("trup", (830, 1250), (830, 1430)),
    "gat": ("trup", (1290, 1010), (1530, 920)),
    "cap": ("gat", (1530, 920), (1960, 1030)),
    "ureche": ("cap", (1628, 880), (1462, 838)),
    "barba": ("cap", (1600, 1130), (1420, 1545)),
    "haturi": ("gat", (1470, 1080), (1470, 1180)),
    "coada1": ("trup", (262, 962), (128, 1085)),
    "coada2": ("coada1", (128, 1085), (98, 1210)),
    "coada3": ("coada2", (98, 1210), (125, 1305)),
    "coada4": ("coada3", (125, 1305), (118, 1480)),
    "coada5": ("coada4", (118, 1480), (82, 1665)),
    "desaga": ("trup", (385, 950), (375, 1265)),
}
_FATA = {"umar": ((1272, 930), (1205, 1345)), "antebrat": ((1205, 1345), (1228, 1592)), "fluier_f": ((1228, 1592), (1214, 1798)), "copita_f": ((1214, 1798), (1318, 1915))}
_SPATE = {"coapsa": ((385, 1090), (480, 1325)), "gamba": ((480, 1325), (236, 1545)), "fluier_s": ((236, 1545), (238, 1778)), "copita_s": ((238, 1778), (330, 1912))}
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
    # Finn, behind
    "bazin_finn": ("trup", (560, 850), (560, 760)),
    "trunchi_finn": ("bazin_finn", (555, 740), (540, 560)),
    "piept_finn": ("trunchi_finn", (540, 560), (545, 390)),
    "cap_finn": ("piept_finn", (548, 372), (580, 108)),
    "mana_finn": ("trup", (640, 710), (700, 700)),
    "gamba_finn": ("trup", (640, 960), (590, 1370)),
    # Vale, in front
    "bazin_vale": ("trup", (930, 850), (930, 770)),
    "trunchi_vale": ("bazin_vale", (930, 740), (905, 560)),
    "piept_vale": ("trunchi_vale", (905, 560), (915, 390)),
    "cap_vale": ("piept_vale", (925, 372), (950, 95)),
    "poala_vale": ("bazin_vale", (790, 800), (770, 1060)),
    "mana_vale": ("trup", (962, 822), (1058, 880)),
    "pumn_vale": ("trup", (1090, 672), (1200, 668)),
    "gamba_vale": ("trup", (1040, 980), (960, 1380)),
})

# ---------------------------------------------------------------- where each bone's hold reaches: (bone, polygon, soft edge, most)
Z_TRUP = [
    ("gat", [(1290, 480), (1560, 480), (2060, 700), (2060, 1300), (1480, 1600), (1385, 1560), (1420, 1330), (1400, 1120), (1290, 960), (1215, 820)], 130, 1),
    ("cap", [(1600, 520), (2060, 700), (2060, 1300), (1700, 1330), (1560, 1170), (1470, 980), (1470, 760)], 105, 1),
    ("umar_a", [(1185, 1050), (1300, 1000), (1420, 1110), (1440, 1290), (1370, 1420), (1120, 1420), (1130, 1240)], 105, 1),
    ("coapsa_a", [(280, 1010), (450, 1060), (535, 1200), (515, 1330), (430, 1430), (250, 1430), (225, 1260), (240, 1100)], 105, 1),
    ("burta", [(640, 1290), (1040, 1290), (1060, 1500), (620, 1500)], 85, .8),
    ("barba", [(1330, 1430), (1480, 1300), (1700, 1190), (1800, 1240), (1500, 1540), (1400, 1600)], 75, .65),
    ("trup", [(480, 700), (1140, 690), (1165, 900), (1150, 1200), (1060, 1225), (520, 1235)], 34, .75),
    ("trup", patura((950, 1030), [(1140, 700), (1140, 890), (1156, 1000), (1172, 1140), (1168, 1235)], [(1060, 1236), (1170, 1232), (1400, 1215)],
                    [(760, 60), (950, 100), (1080, 170), (1300, 200)], 95), None, 1),
    ("ureche", [(1448, 832), (1500, 822), (1570, 828), (1622, 850), (1640, 884), (1606, 916), (1545, 926), (1492, 896)], 15, 1),
]
Z_FINN = [
    ("trunchi_finn", [(300, 760), (400, 742), (640, 735), (760, 700), (760, 60), (300, 60)], 46, 1),
    ("piept_finn", [(300, 520), (760, 520), (760, 60), (300, 60)], 90, 1),
    ("cap_finn", [(430, 330), (520, 372), (600, 392), (690, 372), (760, 340), (760, 60), (430, 60)], 34, 1),
    ("mana_finn", [(600, 670), (680, 640), (760, 660), (760, 770), (690, 770), (610, 745)], 34, 1),
    ("trup", [(400, 905), (520, 870), (650, 850), (740, 880), (740, 1500), (500, 1500), (520, 1060), (440, 930)], 55, 1),
    ("gamba_finn", [(500, 1070), (740, 1070), (760, 1500), (500, 1500)], 70, 1),
    ("trup", [(676, 1000), (720, 1000), (720, 1060), (676, 1060)], 24, 1),
]
Z_VALE = [
    ("trunchi_vale", [(700, 770), (820, 745), (1010, 745), (1100, 700), (1260, 560), (1260, 60), (700, 60)], 46, 1),
    ("piept_vale", [(700, 540), (1080, 540), (1260, 500), (1260, 60), (700, 60)], 90, 1),
    ("cap_vale", [(820, 330), (900, 350), (960, 392), (1060, 372), (1140, 330), (1140, 60), (820, 60)], 34, 1),
    ("pumn_vale", [(1090, 640), (1120, 590), (1260, 590), (1260, 760), (1120, 740)], 42, 1),
    ("poala_vale", [(690, 850), (850, 930), (930, 960), (900, 1140), (740, 1130), (670, 1000)], 44, .8),
    ("trup", [(900, 905), (960, 840), (1060, 815), (1120, 860), (1150, 1500), (880, 1500), (900, 1100), (930, 960)], 48, 1),
    ("gamba_vale", [(870, 1070), (1090, 1070), (1160, 1330), (1160, 1500), (870, 1500)], 70, 1),
    ("mana_vale", [(975, 815), (1040, 825), (1070, 870), (1060, 900), (1010, 890), (968, 850)], 16, .02),
]


def animal(bucati):
    a = Animal("Zimbrac", PPU, OASE, bucati)

    def trup(x, y):
        return a.zone("trup", Z_TRUP, x, y)

    def fata(l):
        dx, dy = (0, 0) if l == "a" else DEP_F

        def f(x, y):
            w = a.lant(x, y, [f"umar_{l}", f"antebrat_{l}", f"fluier_f_{l}", f"copita_f_{l}"], [84, 46, 42])
            if l == "d":
                return w
            t = trup(x, y)
            s = neted((y - 1262) / 92.0)
            return _amesteca(t, w, s)
        return f

    def spate(l):
        def f(x, y):
            w = a.lant(x, y, [f"coapsa_{l}", f"gamba_{l}", f"fluier_s_{l}", f"copita_s_{l}"], [95, 46, 42])
            if l == "d":
                return w
            t = trup(x, y)
            d = _dist(x, y, [(640, 1120), (622, 1220), (600, 1290)])
            s = neted((y - 1175) / 110.0) * neted(d / 120.0)
            return _amesteca(t, w, s)
        return f

    def coada(x, y):
        return a.lant(x, y, ["coada1", "coada2", "coada3", "coada4", "coada5"], [48, 46, 40, 60])

    def haturi(x, y):
        # along the rein: the ring's end goes with the head, the fist's with the fist, the slack between them hangs from its own bone
        linie = [(1162, 690), (1180, 745), (1212, 815), (1262, 898), (1318, 965), (1392, 1035), (1480, 1080), (1560, 1106), (1640, 1110), (1710, 1096), (1760, 1076)]
        t = dealungul(linie, x, y)
        pumn = np.clip(1 - t / .5, 0, 1)
        cap = np.clip((t - .5) / .5, 0, 1)
        return {"pumn_vale": pumn, "cap": cap, "haturi": 1 - pumn - cap}

    g = a.greutati
    g["trup"] = (trup, "trup", 26)
    g["picior_fata_a"], g["picior_fata_d"] = (fata("a"), "antebrat_a", 20), (fata("d"), "antebrat_d", 20)
    g["picior_spate_a"], g["picior_spate_d"] = (spate("a"), "gamba_a", 20), (spate("d"), "gamba_d", 20)
    g["coada"] = (coada, "coada2", 20)
    g["desaga"] = (lambda x, y: {"desaga": np.ones(len(x))}, "desaga", 90)
    g["haturi"] = (haturi, "haturi", 18)
    g["finn"] = (lambda x, y: a.zone("bazin_finn", Z_FINN, x, y), "trunchi_finn", 20)
    g["vale"] = (lambda x, y: a.zone("bazin_vale", Z_VALE, x, y), "trunchi_vale", 20)
    return a


def dealungul(linie, x, y):
    """How far along a line each point lies (0 at its start, 1 at its end)."""
    linie = np.array(linie, float)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(linie, axis=0), axis=1))]
    best, t = np.full(len(x), 1e9), np.zeros(len(x))
    for k in range(len(linie) - 1):
        e = linie[k + 1] - linie[k]
        s = np.clip(((x - linie[k][0]) * e[0] + (y - linie[k][1]) * e[1]) / (e @ e), 0, 1)
        d = np.hypot(linie[k][0] + e[0] * s - x, linie[k][1] + e[1] * s - y)
        t = np.where(d < best, (L[k] + s * (L[k + 1] - L[k])) / L[-1], t)
        best = np.minimum(best, d)
    return t


def _amesteca(t, w, s):
    out = {n: v * (1 - s) for n, v in t.items()}
    for n, v in w.items():
        out[n] = out.get(n, 0) + v * s
    return out


def _dist(x, y, linie):
    best = np.full(len(x), 1e9)
    for (x0, y0), (x1, y1) in zip(linie[:-1], linie[1:]):
        dx, dy = x1 - x0, y1 - y0
        t = np.clip(((x - x0) * dx + (y - y0) * dy) / (dx * dx + dy * dy), 0, 1)
        best = np.minimum(best, np.hypot(x - x0 - t * dx, y - y0 - t * dy))
    return best


# ---------------------------------------------------------------- the walk
SECUNDE, CHEI, BETA = 1.8, 72, .65


def picioare(a):
    A, S = {}, {}
    out = []
    for l, faza in (("a", 0.0), ("d", 0.5)):
        dx, dy = (0, 0) if l == "a" else DEP_S
        out.append(Picior(a, (f"coapsa_{l}", f"gamba_{l}", f"fluier_s_{l}", f"copita_s_{l}"), "spate", faza, (158 + dx, 1928 + dy), (366 + dx, 1921 + dy), [(312 + dx, 1929 + dy)],
                          mijloc=118, ridica=16, desprinde=19, varf_jos=38, indoaie=.14))
        dx, dy = (0, 0) if l == "a" else DEP_F
        out.append(Picior(a, (f"umar_{l}", f"antebrat_{l}", f"fluier_f_{l}", f"copita_f_{l}"), "fata", faza + .25, (1152 + dx, 1928 + dy), (1364 + dx, 1922 + dy), [(1312 + dx, 1931 + dy)],
                          mijloc=-6, ridica=16, desprinde=20, varf_jos=40, cot=.38, umar_sus=10))
    return out


def unda(phi, varf, de=2):
    """1 at the moment varf, twice (or de times) in a loop."""
    return math.cos(2 * math.pi * de * (phi - varf))


def spinare(phi):
    """The back: the withers highest over each upright foreleg, the rump over each upright hind leg; so it also tips."""
    greaban, crupa = 11.0 * unda(phi, .25 + BETA / 2), 10.0 * unda(phi, BETA / 2)
    y = crupa + (greaban - crupa) * (820 - 385) / (1272 - 385) - 10
    return y, math.degrees(math.atan2(greaban - crupa, 1272 - 385)), 3.0 * unda(phi, .16)


def calaretul(z, n, phi, tarie, urma, cap):
    """A rider: his hips go with the saddle, his back answers half a beat later (urma), his head stays level."""
    _, p, _ = spinare(phi)
    y0, y1 = spinare(phi)[0], spinare(phi - urma)[0]
    z.pos["bazin_" + n] = np.array([2.2 * unda(phi, .1 + urma), (y1 - y0) * .35])
    inclina = lambda q: -tarie * spinare(q - urma)[1] + .45 * math.sin(2 * math.pi * (q - .18 - urma))
    z.rot["bazin_" + n] = -p * .6
    z.rot["trunchi_" + n] = inclina(phi) * .62 - p * .4
    z.rot["piept_" + n] = inclina(phi - .035) * .5
    z.rot["cap_" + n] = -inclina(phi - .06) * cap


def restul(phi, z):
    z.rot["gat"] = -1.5 * unda(phi, .27)
    z.rot["cap"] = -1.7 * unda(phi, .30)
    z.rot["ureche"] = 3.5 * unda(phi, .40)
    z.rot["barba"] = 2.6 * unda(phi, .42)
    z.pos["burta"] = np.array([0, 2.5 * unda(phi, .36)])
    for i, (g, l) in enumerate(((2.0, .05), (2.6, .13), (3.4, .21), (4.6, .29), (5.2, .38))):
        z.rot[f"coada{i + 1}"] = g * math.sin(2 * math.pi * (phi - l)) + .25 * g * math.sin(4 * math.pi * (phi - l))
    z.rot["desaga"] = 1.1 * unda(phi, .325 + .11)
    calaretul(z, "vale", phi, 1.25, .125, .9)
    calaretul(z, "finn", phi, 1.55, .155, .85)
    z.pos["pumn_vale"] = np.array([3.5 * unda(phi, .05), 2.5 * unda(phi, .1)])
    z.pos["haturi"] = np.array([2.0 * unda(phi, .1), 6.0 * unda(phi, .30)])
    z.rot["poala_vale"] = 1.6 * unda(phi, .325 + .16)
    z.rot["gamba_vale"] = 1.0 * unda(phi, .325 + .15) + .4 * math.sin(2 * math.pi * (phi - .3))
    z.rot["gamba_finn"] = 1.2 * unda(phi, .325 + .19) + .5 * math.sin(2 * math.pi * (phi - .4))


def mersul(a):
    p = picioare(a)
    return mers(a, SECUNDE, CHEI, BETA, p, {"os": "trup", "miscare": spinare}, restul), p


# ---------------------------------------------------------------- the rest: nine seconds, three slow breaths
ODIHNA_S, ODIHNA_K = 9.0, 135


def clipa(phi, start, cat, lungime=ODIHNA_S):
    """0 outside, up to 1 and back within a moment that starts at `start` seconds and lasts `cat`."""
    t = ((phi * lungime - start) % lungime) / cat
    return float(math.sin(math.pi * neted(np.array(t)))) if t < 1 else 0.0


def tine(phi, start, urca, pana, coboara, lungime=ODIHNA_S):
    """0, then up to 1 within urca seconds, held until `pana`, back within coboara."""
    t = (phi * lungime) % lungime
    return float(neted(np.array((t - start) / urca)) * (1 - neted(np.array((t - pana) / coboara))))


def _sta(phi, i):
    # the near hind (0) stands a little back and, for a while, only tips its hoof; the far ones stand a little ahead
    if i == 0:
        s = tine(phi, 4.6, .55, 7.3, .5)
        return 52 + 18 * s, 0, -27 * s
    return ((0, 0, 0), (-52, 0, 0), (186, 0, 0), (96, 0, 0))[i]


def _stand(phi, z):
    lent = lambda f, n=1: math.sin(2 * math.pi * (n * phi - f))
    piept = .5 - .5 * math.cos(2 * math.pi * 3 * phi)              # a breath in and out, three times
    s = tine(phi, 4.6, .55, 7.3, .5)
    z.pos["trup"] = np.array([3.0 * lent(.1), -8 + 2.2 * piept - 3.0 * s])
    z.rot["trup"] = .16 * lent(.3) + .32 * s
    z.pos["burta"] = np.array([0, 3.5 - 9.0 * piept])
    z.rot["gat"] = -2.0 + 1.1 * lent(.15) + .5 * piept - 1.6 * tine(phi, 1.2, 1.1, 3.4, 1.3)
    z.rot["cap"] = -2.2 + .9 * lent(.27) - 1.5 * tine(phi, 1.4, 1.0, 3.5, 1.2)
    z.rot["ureche"] = 1.2 * lent(.4, 2) + 17 * clipa(phi, 2.1, .30) + 13 * clipa(phi, 2.42, .30) + 15 * clipa(phi, 6.4, .34)
    z.rot["barba"] = 1.2 * lent(.45) - .8 * piept
    for i, (g, l) in enumerate(((1.6, .05), (2.0, .10), (2.6, .15), (3.4, .20), (3.8, .25))):
        val = clipa(phi, 3.7 + .13 * i, 1.5) - .7 * clipa(phi, 4.7 + .13 * i, 1.4)
        z.rot[f"coada{i + 1}"] = g * lent(l) + (2.2 + 1.7 * i) * val
    z.rot["desaga"] = .35 * lent(.2) + .3 * piept
    for n, f, t in (("vale", .0, 1.0), ("finn", .21, 1.25)):
        q = .5 - .5 * math.cos(2 * math.pi * (3 * phi - f - .1))
        z.rot["bazin_" + n] = -z.rot["trup"] * .6
        z.rot["trunchi_" + n] = .55 * t * lent(f + .1) - .5 * q
        z.rot["piept_" + n] = .35 * t * lent(f + .16) + .6 * q
        z.scale["piept_" + n] = np.array([1 + .010 * q, 1 + .006 * q])
        z.pos["bazin_" + n] = np.array([1.5 * lent(f + .2), 0])
    # Vale looks along the road, then down at the reins; Finn turns his head to the wayside
    z.rot["cap_vale"] = .9 * lent(.3) - 3.6 * tine(phi, 5.2, .9, 6.9, 1.0)
    z.rot["cap_finn"] = 1.0 * lent(.55) + 3.2 * tine(phi, 1.9, .7, 3.6, .9)
    z.pos["pumn_vale"] = np.array([2.0 * lent(.2), 1.5 * lent(.35)])
    z.pos["haturi"] = np.array([1.5 * lent(.3), 7.0 + 3.0 * lent(.2)])
    z.rot["poala_vale"] = .5 * lent(.35)
    z.rot["gamba_vale"] = .5 * lent(.4)
    z.rot["gamba_finn"] = .6 * lent(.65) + 1.6 * clipa(phi, 7.6, 1.2)


def odihna(a):
    return _odihna(a, ODIHNA_S, ODIHNA_K, picioare(a), _sta, _stand)
