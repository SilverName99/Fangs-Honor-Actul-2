# Plansele pentru autor: cele patru imagini ale lui Elian, tabara cu Vale si Elian la foc, locurile celorlalti.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/planse_elian.py
#
# Scara: inelul de pietre al focului are cam un metru (220 px la 1920), salteaua 1,9 m. Orizontul iese din cat de
# turtit se vede inelul, deci cine sta mai departe iese singur mai mic.
import os
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

V3 = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ELIAN = os.path.join(V3, "elian")
OUT = os.path.join(V3, "planse")
AUTOR = r"C:/Users/axise/Desktop/Fangs&Honor Visual Novel"
TABARA = AUTOR + "/Actul 2/tabara"
VALE = TABARA + "/Vale"
ACT1 = AUTOR + "/Actul 1/Personaje/Fratele Elian"

ARDEZIE = (70, 74, 84)
W, H = 1920, 1080
FOC = (1020, 578)            # mijlocul inelului
PX_METRU = 220.0             # la randul inelului
ORIZONT = 248.0
SALTEA_M = 1.9
SALTEA_PX, SALTEA_JOS, SALTEA_MIJLOC = 1752.0, 874.0, 887.0   # in imaginile de 1774x887

# locul saltelei: mijlocul pe orizontala, randul marginii din fata
LOC = {"vale": (571, 612), "elian": (1310, 532), "finn": (742, 512),
       "roderick": (1482, 612), "bram": (1324, 686), "arcasa": (726, 686)}


def px_m(y):
    return PX_METRU * (y - ORIZONT) / (FOC[1] - ORIZONT)


def font(nume, marime):
    return ImageFont.truetype("C:/Windows/Fonts/" + nume, marime)


def padurea():
    im = Image.open(TABARA + "/padure.png").convert("RGB")
    im = im.resize((W, round(im.height * W / im.width)), Image.LANCZOS)
    t = (im.height - H) // 2
    return im.crop((0, t, W, t + H))


def umbra(b, m, tare):
    s = cv2.GaussianBlur(m, (0, 0), 5.0) * 0.55 + cv2.GaussianBlur(m, (0, 0), 14.0) * 0.45
    return b * (1 - tare * np.clip(s, 0, 1))[..., None]


def pune(bg, spr, loc, tare=0.55):
    """Asaza o imagine de tabara (1774x887) cu saltea cu tot, cu o umbra moale de atingere sub saltea."""
    xc, yf = loc
    k = SALTEA_M * px_m(yf) / SALTEA_PX
    w, h = round(spr.width * k), round(spr.height * k)
    p = np.array(spr).astype(np.float32)                       # media pe suprafata: micsorat moale, ca fundalul pictat
    p[..., :3] *= p[..., 3:4] / 255.0
    a = cv2.resize(p, (w, h), interpolation=cv2.INTER_AREA)
    a[..., :3] = np.where(a[..., 3:4] > 0.5, a[..., :3] / np.maximum(a[..., 3:4] / 255.0, 1e-4), 0)
    x0, y0 = round(xc - SALTEA_MIJLOC * k), round(yf - SALTEA_JOS * k)
    al = a[..., 3] / 255.0
    talpa = al.copy()
    talpa[: int(h * 0.74)] = 0
    m = np.zeros((H, W), np.float32)
    m[y0:y0 + h, x0:x0 + w] = talpa[: H - y0, : W - x0]
    b = umbra(np.array(bg).astype(np.float32), np.roll(m, max(3, round(24 * k)), axis=0), tare)
    z = b[y0:y0 + h, x0:x0 + w]
    b[y0:y0 + h, x0:x0 + w] = z * (1 - al[..., None]) + a[..., :3] * al[..., None]
    return Image.fromarray(np.clip(b, 0, 255).astype(np.uint8))


def rgba(cale):
    return Image.open(cale).convert("RGBA")


def perechea(bg, nume, tare=0.55):
    bg = pune(bg, rgba(f"{ELIAN}/{nume}.png"), LOC["elian"], tare)
    return pune(bg, rgba(f"{VALE}/{nume}.png"), LOC["vale"], tare)


# ---------------------------------------------------------------- (a) cele patru, asezate ca plansa lui Vale
def plansa_patru():
    o = Image.new("RGB", (1500, 1520), ARDEZIE)
    for nume, loc in (("doarme ploaie", (5, 5)), ("doarme", (755, 5)), ("sta ploaie", (5, 765)), ("sta", (755, 765))):
        im = rgba(f"{ELIAN}/{nume}.png").resize((740, 370), Image.LANCZOS)
        o.paste(im, loc, im)
    o.save(OUT + "/elian_4.png")


# ---------------------------------------------------------------- (c) ploaia, doar ca idee, din cod
def noapte_ploioasa(bg):
    a = np.array(bg).astype(np.float32) / 255.0
    gri = (a @ np.array([0.2126, 0.7152, 0.0722], np.float32))[..., None]
    a = gri + (a - gri) * 0.66
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    d = np.sqrt((xx - FOC[0]) ** 2 + ((yy - 545) * 1.35) ** 2)
    f = np.exp(-(d / 95.0) ** 2)[..., None]                     # flacara ramane, dar mai slaba
    rece = np.array([0.60, 0.68, 0.80], np.float32)
    cald = np.array([0.98, 0.90, 0.80], np.float32)
    a = a * (rece * (1 - f) + cald * f)
    return Image.fromarray(np.clip(a * 255, 0, 255).astype(np.uint8))


def ploaia(im, seminte=7):
    r = np.random.default_rng(seminte)
    strat = np.zeros((H, W), np.float32)
    for n, lung, gros, tare in ((900, (14, 26), 1, 0.13), (330, (30, 54), 1, 0.20)):
        s = np.zeros((H, W), np.uint8)
        for _ in range(n):
            x, y, l = r.uniform(-40, W + 40), r.uniform(-40, H), r.uniform(*lung)
            cv2.line(s, (int(x), int(y)), (int(x - l * 0.17), int(y + l)), 255, gros, cv2.LINE_AA)
        strat = np.maximum(strat, cv2.GaussianBlur(s, (0, 0), 0.6).astype(np.float32) / 255.0 * tare)
    a = np.array(im).astype(np.float32)
    a = a * (1 - strat[..., None]) + np.array([176, 192, 214], np.float32) * strat[..., None]
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


# ---------------------------------------------------------------- (d) cele sase locuri
S = 4   # siluetele se deseneaza de patru ori mai mari


class Silueta:
    """O silueta din bucati asezate una peste alta, in metri, cu (0, 0) unde se asaza omul pe saltea."""

    def __init__(self, x, y, pm):
        self.x, self.y, self.pm = x, y, pm * S
        self.x0, self.y0 = int(x - 1.5 * pm), int(y - 1.15 * pm)
        self.w, self.h = int(3.0 * pm), int(1.40 * pm)
        self.bucati = []

    def p(self, q):
        return (int(round((self.x - self.x0) * S + q[0] * self.pm)), int(round((self.y - self.y0) * S - q[1] * self.pm)))

    def parte(self, ton, *forme, neted=0.010):
        m = np.zeros((self.h * S, self.w * S), np.uint8)
        for f in forme:
            fel, a = f[0], f[1:]
            if fel == "os":                                   # os: a, b, raza la a, raza la b
                a0, b0, r1, r2 = np.array(self.p(a[0]), float), np.array(self.p(a[1]), float), a[2], a[-1]
                n = max(2, int(np.hypot(*(b0 - a0)) / 3))
                for t in np.linspace(0, 1, n):
                    c = a0 + (b0 - a0) * t
                    cv2.circle(m, (int(c[0]), int(c[1])), max(1, int((r1 + (r2 - r1) * t) * self.pm)), 255, -1, cv2.LINE_AA)
            elif fel == "oval":
                cv2.ellipse(m, self.p(a[0]), (int(a[1] * self.pm), int(a[2] * self.pm)), a[3] if len(a) > 3 else 0, 0, 360, 255, -1, cv2.LINE_AA)
            elif fel == "poli":
                cv2.fillPoly(m, [np.array([self.p(q) for q in a[0]], np.int32)], 255, cv2.LINE_AA)
            elif fel == "linie":
                cv2.line(m, self.p(a[0]), self.p(a[1]), 255, max(2, int(a[2] * self.pm)), cv2.LINE_AA)
            elif fel == "curba":                              # prin trei puncte
                p0, p1, p2 = (np.array(q, float) for q in a[0])
                pts = [self.p((1 - t) ** 2 * p0 + 2 * t * (1 - t) * p1 + t * t * p2) for t in np.linspace(0, 1, 50)]
                cv2.polylines(m, [np.array(pts, np.int32)], False, 255, max(2, int(a[1] * self.pm)), cv2.LINE_AA)
        if neted:
            g = cv2.GaussianBlur(m, (0, 0), neted * self.pm).astype(np.float32)
            m = np.clip((g - 100) * 5, 0, 255).astype(np.uint8)
        self.bucati.append((ton, cv2.resize(m, (self.w, self.h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255.0))
        return self

    def deseneaza(self, b, culoare=(104, 110, 128), tare=0.90):
        """b: imaginea (float). Fiecare bucata lasa o umbra moale pe cele de sub ea; dinspre foc vine o dunga calda."""
        col = np.zeros((self.h, self.w, 3), np.float32)
        tot = np.zeros((self.h, self.w), np.float32)
        raza = max(1.6, 0.016 * self.pm / S)
        for ton, m in self.bucati:
            um = np.clip(cv2.GaussianBlur(m, (0, 0), raza) * 1.5, 0, 1) * (1 - m)
            col *= (1 - 0.55 * um)[..., None]
            c = np.array(culoare, np.float32) * ton
            col = col * (1 - m[..., None]) + c * m[..., None]
            tot = np.maximum(tot, m)
        yy, xx = np.mgrid[0:self.h, 0:self.w].astype(np.float32)
        jos = np.clip((yy - 0.35 * self.h) / (0.65 * self.h), 0, 1)
        col *= (1.10 - 0.30 * jos)[..., None]
        # dunga calda: marginea fiecarei bucati, pe partea dinspre foc
        v = np.array([FOC[0] - self.x, 545.0 - (self.y - 0.4 * self.pm / S)])
        v = v / max(1.0, np.hypot(*v)) * max(2.0, 0.018 * self.pm / S)
        cald = np.zeros_like(tot)
        for ton, m in self.bucati:
            mut = cv2.warpAffine(m, np.float32([[1, 0, -v[0]], [0, 1, -v[1]]]), (self.w, self.h))
            cald = cald * (1 - m) + np.clip(m - mut, 0, 1)
        cald = np.clip(cv2.GaussianBlur(cald, (0, 0), 1.0), 0, 1) * tot
        col = col * (1 - 0.55 * cald[..., None]) + np.array([255, 178, 108], np.float32) * 0.55 * cald[..., None]
        z = b[self.y0:self.y0 + self.h, self.x0:self.x0 + self.w]          # ce trece de marginea imaginii se taie
        a, col = (tot * tare)[: z.shape[0], : z.shape[1], None], col[: z.shape[0], : z.shape[1]]
        b[self.y0:self.y0 + self.h, self.x0:self.x0 + self.w] = z * (1 - a) + col * a
        return b


def salteaua(b, loc, perna_dreapta):
    """Salteaua goala, cu perna facuta sul, in felul celor pictate, dar doar ca silueta."""
    xc, yf = loc
    k = SALTEA_M * px_m(yf) / SALTEA_PX
    x0, y0 = int(xc - 900 * k), int(yf - 330 * k)
    w, h = int(1800 * k), int(350 * k)

    def q(x, y):
        return int(round((xc + (x - SALTEA_MIJLOC) * k - x0) * S)), int(round((yf + (y - SALTEA_JOS) * k - y0) * S))

    def f(m):
        return cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255.0

    jos, sus, perna, capat = (np.zeros((h * S, w * S), np.uint8) for _ in range(4))
    cv2.fillPoly(jos, [np.array([q(11, 850), q(26, 870), q(1748, 870), q(1762, 850), q(1650, 690), q(124, 690)], np.int32)], 255, cv2.LINE_AA)
    cv2.fillPoly(sus, [np.array([q(95, 838), q(1680, 838), q(1600, 702), q(174, 702)], np.int32)], 255, cv2.LINE_AA)
    c, e = (1600, -1) if perna_dreapta else (174, 1)
    for t in np.linspace(0, 1, 60):
        cv2.ellipse(perna, q(c + e * 110 * t, 700 - 40 * t), (int(74 * k * S), int(74 * k * S)), 0, 0, 360, 255, -1, cv2.LINE_AA)
    cv2.ellipse(capat, q(c, 700), (int(74 * k * S), int(74 * k * S)), 0, 0, 360, 255, -1, cv2.LINE_AA)
    jos, sus, perna, capat = f(jos), f(sus), f(perna), f(capat)
    plin = np.zeros((H, W), np.float32)
    plin[y0:y0 + h, x0:x0 + w] = np.maximum(jos, perna)
    b = umbra(b, np.roll(plin, 5, axis=0), 0.5)
    z = b[y0:y0 + h, x0:x0 + w]
    for m, col, t in ((jos, (98, 100, 112), .82), (sus, (66, 71, 88), .86), (perna, (104, 108, 122), .92), (capat, (86, 90, 104), .92)):
        if m is perna:
            z = z * (1 - 0.35 * np.clip(cv2.GaussianBlur(m, (0, 0), 3) * 1.3, 0, 1)[..., None])
        z = z * (1 - (m * t)[..., None]) + np.array(col, np.float32) * (m * t)[..., None]
    b[y0:y0 + h, x0:x0 + w] = z
    return b


def loc_pe_saltea(cine, unde):
    """unde: 0 = capatul din stanga al saltelei, 1 = cel din dreapta"""
    xc, yf = LOC[cine]
    k = SALTEA_M * px_m(yf) / SALTEA_PX
    return Silueta(xc + (unde - 0.5) * SALTEA_PX * k, yf - (SALTEA_JOS - 806) * k, px_m(yf) * 0.97)


def finn():        # cu fata la noi, genunchii la piept, cutitul in mana
    s = loc_pe_saltea("finn", 0.55)
    s.parte(.86, ("os", (-.10, .09), (.10, .09), .10))
    s.parte(.92, ("os", (0, .52), (0, .12), .160, .150), ("os", (-.150, .545), (.150, .545), .070), ("os", (0, .66), (0, .58), .050, .075))
    s.parte(1.06, ("oval", (0, .755), .080, .108), ("oval", (0, .81), .100, .082), ("oval", (-.088, .79), .034, .04), ("oval", (.09, .79), .034, .04),
            ("oval", (-.055, .872), .036, .034), ("oval", (.015, .888), .036, .034), ("oval", (.07, .862), .034, .034), ("oval", (-.095, .74), .026, .03), ("oval", (.095, .74), .026, .03))
    s.parte(.90, ("os", (-.09, .13), (-.205, .39), .085, .078), ("os", (.09, .13), (.20, .40), .085, .078))
    s.parte(1.02, ("os", (-.205, .395), (-.225, .06), .074, .050), ("oval", (-.24, .02), .070, .040), ("os", (.20, .405), (.20, .04), .074, .050), ("oval", (.205, .0), .070, .040))
    s.parte(1.10, ("os", (-.205, .53), (-.295, .36), .056, .046), ("os", (-.295, .36), (-.165, .455), .044, .032), ("oval", (-.14, .46), .036, .028))
    s.parte(1.10, ("os", (.205, .53), (.295, .36), .056, .046), ("os", (.295, .36), (.10, .465), .044, .032), ("oval", (.075, .47), .036, .030))
    s.parte(1.55, ("poli", [(.06, .462), (.075, .492), (-.085, .575), (-.105, .56)]), neted=0)
    return s


def roderick():    # din profil, spre foc (spre stanga), cu sabia pe genunchi
    s = loc_pe_saltea("roderick", 0.70)
    s.parte(.84, ("os", (0, .09), (-.36, .20), .095, .066), ("os", (-.36, .19), (-.24, .03), .056, .045), ("oval", (-.27, .01), .075, .036))
    s.parte(.95, ("os", (-.015, .53), (.01, .13), .120, .140), ("os", (-.035, .56), (.025, .56), .082), ("os", (-.045, .67), (-.03, .58), .050, .075))
    s.parte(1.06, ("oval", (-.075, .765), .085, .108), ("oval", (-.05, .80), .092, .080), ("poli", [(-.15, .79), (-.192, .742), (-.15, .728)]),
            ("poli", [(-.155, .735), (-.172, .665), (-.115, .635), (-.05, .675), (-.06, .74)]))
    s.parte(1.02, ("os", (.01, .10), (-.40, .125), .108, .068), ("os", (-.40, .115), (-.12, .03), .058, .048), ("oval", (-.09, .02), .072, .040))
    s.parte(1.55, ("poli", [(-.84, .168), (-.76, .150), (.06, .232), (.06, .262), (-.76, .184)]), ("linie", (.062, .185), (.052, .312), .020),
            ("linie", (.06, .247), (.185, .262), .022), ("oval", (.20, .264), .020, .020), neted=0)
    s.parte(1.10, ("os", (.0, .535), (.045, .335), .060, .050), ("os", (.045, .335), (-.20, .255), .048, .034), ("oval", (-.225, .245), .036, .030))
    return s


def bram():        # cu spatele la noi, lat in umeri, toporul langa el
    s = loc_pe_saltea("bram", 0.225)
    s.parte(.86, ("os", (-.40, .075), (.40, .075), .082), ("oval", (-.42, .07), .10, .075), ("oval", (.42, .07), .10, .075))
    s.parte(1.04, ("os", (-.255, .505), (-.345, .27), .082, .064), ("os", (-.345, .27), (-.33, .13), .060, .050))
    s.parte(1.04, ("os", (.255, .505), (.345, .27), .082, .064), ("os", (.345, .27), (.33, .13), .060, .050))
    s.parte(.98, ("os", (-.185, .515), (.185, .515), .092), ("os", (0, .48), (0, .14), .225, .215), ("oval", (0, .06), .235, .10), ("os", (0, .64), (0, .56), .080, .120))
    s.parte(.70, ("linie", (-.165, .585), (.115, .17), .030), ("linie", (.165, .585), (-.115, .17), .030), neted=0)
    s.parte(1.08, ("oval", (0, .745), .100, .115))
    s.parte(1.26, ("oval", (0, .70), .030, .024), ("os", (0, .70), (-.045, .60), .020, .012), ("os", (0, .70), (.040, .59), .020, .012), neted=.005)
    # toporul, culcat pe saltea, sprijinit de sulul de la cap
    s.parte(1.28, ("linie", (.56, .035), (1.13, .150), .034), neted=0)
    s.parte(1.60, ("poli", [(1.055, .150), (.985, .265), (1.06, .300), (1.135, .285), (1.115, .165)]),
            ("poli", [(1.075, .125), (1.055, .005), (1.135, -.01), (1.20, .035), (1.135, .140)]), neted=0)
    return s


def arcasa():      # pe jumatate din spate, spre foc (spre dreapta), coada pe spate, arcul langa ea
    s = loc_pe_saltea("arcasa", 0.70)
    s.parte(.84, ("os", (.04, .08), (.32, .10), .088, .064), ("os", (.32, .10), (.10, .025), .055, .045))
    s.parte(1.02, ("os", (.135, .53), (.235, .36), .046, .038), ("os", (.235, .36), (.335, .33), .036, .028))
    s.parte(.98, ("os", (.05, .10), (.315, .335), .090, .062), ("os", (.315, .335), (.385, .055), .056, .042), ("oval", (.42, .025), .068, .034))
    s.parte(.96, ("os", (-.105, .535), (.110, .545), .058), ("os", (.0, .50), (.005, .27), .122, .100), ("os", (.005, .27), (.0, .10), .100, .150),
            ("oval", (.0, .055), .165, .085), ("os", (.03, .66), (.015, .58), .042, .060))
    s.parte(1.08, ("os", (-.135, .53), (-.175, .32), .048, .038), ("os", (-.175, .32), (-.03, .205), .036, .028))
    s.parte(1.06, ("oval", (.050, .752), .078, .102), ("oval", (.028, .785), .086, .080), ("poli", [(.118, .772), (.148, .737), (.114, .722)]))
    s.parte(1.26, ("os", (.012, .73), (-.030, .60), .032, .028), ("os", (-.030, .60), (-.050, .42), .027, .016), neted=.005)
    s.parte(1.20, ("os", (.075, .22), (.105, .56), .040, .044), neted=.005)
    s.parte(1.50, *[f for x in (.070, .096, .122, .148) for f in (("linie", (x, .58), (x + .014, .68), .008), ("oval", (x + .014, .685), .010, .026))], neted=0)
    # arcul, culcat pe saltea
    s.parte(1.55, ("curba", [(-1.28, .055), (-.76, .335), (-.24, .055)], .026), ("linie", (-1.28, .055), (-.24, .055), .006), neted=0)
    return s


def text(d, loc, s, f, culoare=(243, 228, 196), ancora="la"):
    for r in ((-1, 0), (1, 0), (0, -1), (0, 1), (2, 2)):
        d.text((loc[0] + r[0], loc[1] + r[1]), s, font=f, fill=(14, 11, 10), anchor=ancora)
    d.text(loc, s, font=f, fill=culoare, anchor=ancora)


def locurile():
    im = pune(padurea(), rgba(f"{ELIAN}/sta.png"), LOC["elian"])

    def omul(im, cine, silueta, perna_dreapta):
        b = salteaua(np.array(im).astype(np.float32), LOC[cine], perna_dreapta)
        b = silueta().deseneaza(b)
        return Image.fromarray(np.clip(b, 0, 255).astype(np.uint8))

    im = omul(im, "finn", finn, False)
    im = pune(im, rgba(f"{VALE}/sta.png"), LOC["vale"])
    im = omul(im, "roderick", roderick, True)
    im = omul(im, "arcasa", arcasa, False)
    im = omul(im, "bram", bram, True)

    # jos, unde in joc sta panoul taberei
    v = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(v)
    d.rounded_rectangle((232, 733, 1688, 1052), 16, fill=(16, 19, 30, 226), outline=(196, 154, 82, 255), width=2)
    im = Image.alpha_composite(im.convert("RGBA"), v).convert("RGB")
    d = ImageDraw.Draw(im)

    mare, nume, mic, cifra = font("georgiab.ttf", 34), font("georgiab.ttf", 25), font("georgia.ttf", 21), font("georgiab.ttf", 22)
    text(d, (40, 34), "Locurile la foc: propunere", mare)
    text(d, (40, 80), "Vale și Elian sunt imaginile adevărate; ceilalți, doar siluete, până dai tu verde.", mic)

    def semn(x, y, n, eticheta, ancora="l"):
        d.ellipse((x - 19, y - 19, x + 19, y + 19), fill=(241, 224, 186), outline=(92, 58, 26), width=3)
        d.text((x, y - 1), str(n), font=cifra, fill=(52, 30, 14), anchor="mm")
        if ancora == "l":
            text(d, (x + 28, y), eticheta, nume, ancora="lm")
        else:
            text(d, (x - 28, y), eticheta, nume, ancora="rm")

    for x, y, n, eticheta, parte in SEMNE:
        semn(x, y, n, eticheta, parte)

    y = 772
    for n, cine, ce in RANDURI:
        d.ellipse((262, y - 14, 290, y + 14), fill=(241, 224, 186))
        d.text((276, y - 1), str(n), font=font("georgiab.ttf", 18), fill=(52, 30, 14), anchor="mm")
        d.text((306, y), cine, font=font("georgiab.ttf", 22), fill=(236, 200, 126), anchor="lm")
        d.text((500, y), ce, font=mic, fill=(232, 224, 206), anchor="lm")
        y += 40
    d.text((960, 1030), "Aici, jos, stă în joc panoul taberei: toate locurile rămân deasupra lui.", font=font("georgiai.ttf", 19),
           fill=(176, 170, 156), anchor="mm")
    im.save(OUT + "/locuri.png")


SEMNE = [(466, 352, 1, "Vale", "r"), (1352, 332, 2, "Fratele Elian", "l"), (760, 318, 3, "Finn", "r"),
         (1557, 364, 4, "Roderick", "l"), (1172, 392, 5, "Bram", "l"), (846, 394, 6, "Arcașa", "l")]
RANDURI = [
    (1, "Vale", "în stânga focului, din profil"),
    (2, "Fratele Elian", "după foc, în dreapta, cu fața la noi și la foc; ceaiul în mâini"),
    (3, "Finn", "după foc, în stânga, cu fața la noi; genunchii la piept, cuțitul în mână"),
    (4, "Roderick", "în dreapta focului, din profil; sabia pe genunchi"),
    (5, "Bram", "în față, în dreapta, cu spatele la noi; toporul lângă el"),
    (6, "Arcașa", "în față, în stânga, pe jumătate din spate; arcul lângă ea"),
]


# ---------------------------------------------------------------- in plus: fata lui, langa portretele din Actul 1
def fetele():
    bucati = [
        ("portretul (Actul 1)", f"{ACT1}/Fratele Elian normal.png", (195, 0, 520, 335)),
        ("cu ochii în jos (Actul 1)", f"{ACT1}/Elian trist.png", (150, 0, 525, 400)),
        ("stă", f"{ELIAN}/sta.png", (935, 28, 1185, 288)),
        ("stă, pe ploaie", f"{ELIAN}/sta ploaie.png", (935, 58, 1185, 318)),
        ("doarme", f"{ELIAN}/doarme.png", (1425, 370, 1675, 630)),
        ("doarme, pe ploaie", f"{ELIAN}/doarme ploaie.png", (1405, 365, 1665, 635)),
    ]
    h, spatiu = 470, 12
    ims = []
    for t, p, box in bucati:
        im = rgba(p).crop(box)
        im = im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
        ims.append((t, im))
    rand = [ims[:3], ims[3:]]
    lat = max(sum(i.width for _, i in r) + spatiu * (len(r) + 1) for r in rand)
    o = Image.new("RGB", (lat, 2 * (h + 44) + spatiu), ARDEZIE)
    d = ImageDraw.Draw(o)
    y = 0
    for r in rand:
        x = (lat - (sum(i.width for _, i in r) + spatiu * (len(r) - 1))) // 2
        for t, i in r:
            d.text((x + 4, y + 8), t, font=font("georgia.ttf", 22), fill=(236, 220, 186))
            o.paste(i, (x, y + 40), i)
            x += i.width + spatiu
        y += h + 44 + spatiu
    o.save(OUT + "/elian_fata.png")


def main():
    os.makedirs(OUT, exist_ok=True)
    plansa_patru()
    bg = padurea()
    perechea(bg, "sta").save(OUT + "/tabara_sta.png")
    perechea(bg, "doarme").save(OUT + "/tabara_doarme.png")
    ud = noapte_ploioasa(bg)
    o = Image.new("RGB", (W, 2 * H + 8), (12, 12, 14))
    o.paste(ploaia(perechea(ud, "sta ploaie", 0.6), 7), (0, 0))
    o.paste(ploaia(perechea(ud, "doarme ploaie", 0.6), 11), (0, H + 8))
    o.save(OUT + "/tabara_ploaie.png")
    locurile()
    fetele()
    for f in ("elian_4", "tabara_sta", "tabara_doarme", "tabara_ploaie", "locuri", "elian_fata"):
        print(f, Image.open(f"{OUT}/{f}.png").size)


if __name__ == "__main__":
    main()
