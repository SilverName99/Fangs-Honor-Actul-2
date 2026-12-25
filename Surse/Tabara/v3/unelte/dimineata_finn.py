# Finn dimineata: se intinde si casca, cu patura inca peste picioare. Face imaginile finite din originalele din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_finn.py                        finn/dimineata.png (si pe ploaie)
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_finn.py --vezi FOLDER          si langa cele de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_finn.py --referinte FOLDER     referintele trimise modelului
#
# Pe langa pasii comuni (dimineata_tabara.py), la originalul uscat, inainte de asezare:
#   1. casca(): gura iesise lata, cu multi dinti, ca la un strigat; acum e mai ingusta si mai inalta, cu dintii sub buza;
#   2. netezeste(CUTE), sprancenele(): cutele dintre sprancene netezite, sprancenele putin ridicate;
#   3. netezeste(OBRAZ): cutele rosiatice de sub ochiul lui drept, domolite; zgarietura lui e doar pe obrazul stang.
# "dimineata ploaie" s-a pictat din originalul astfel corectat (uscat()); acolo doar cutele dintre sprancene se mai netezesc.
# La sfarsit, fara_albastru(): ce mai ramasese din albastrul noptii pe saltea, pe maneci si pe otel (haine albastre n-are).
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cv2                                                      # noqa: E402
import numpy as np                                              # noqa: E402
import dimineata_tabara as D                                    # noqa: E402

MARIME = (2048, 1536)                                           # bratele ridicate cer panza cea mai inalta
INALT = 1261                                                    # imaginea finita, aceeasi la uscat si pe ploaie
APOSE = D.RAD + "/Surse/Echipament/finn_apose_actul2.png"       # pieile din Actul 2
USCAT = "finn_dimineata_gpt_1.png"
PLOAIE = "finn_dimineata_ploaie_gpt_1.png"
# ca la Vale (dimineata_vale.py): modelul a primit imaginea uscata mutata deja sub nori, deci din lumina ploii mai trebuie putin
SUB_NORI = dict(ploua=True, alb=(0.955, 0.99, 1.03), lumina=0.93, culoare=1.05, zare_=0.25)

# ---------------------------------------------------------------- fata, in pixelii originalului
# capul e aplecat spre stanga cu 18 grade: u merge de-a latul fetei, v de-a lungul ei, in jos
UNGHI = np.radians(18.0)
EU, EV = (np.cos(UNGHI), -np.sin(UNGHI)), (np.sin(UNGHI), np.cos(UNGHI))
GURA = (988.0, 615.0)                                           # mijlocul gurii
BUZA = [(-27, -3), (-22.8, -10.6), (-15.3, -17.6), (-7.1, -20.2), (1.7, -21.5), (9, -21.3), (16.9, -19.7), (21.7, -15),
        (24.9, -8.7), (28, -3)]                                 # marginea de jos a buzei de sus: u, v
DINTI = [(-27, 3), (-23.4, 5.1), (-13.4, 7.4), (-4.2, 8.0), (4.3, 8.2), (11.6, 7.9), (17, 9), (23.3, 5.4), (28, 3)]   # u, inaltimea
CUTE = [[(941, 517), (948, 518), (955, 527), (957, 538), (952, 545), (946, 543), (949, 535), (946, 526)],
        [(955, 509), (961, 509), (964, 520), (970, 527), (973, 534), (966, 537), (960, 529), (956, 521)]]
OBRAZ = [[(912, 572), (922, 574), (931, 572), (935, 588), (931, 612), (921, 606), (913, 596)]]


def treapta(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * t * (t * (t * 6 - 15) + 10)


def _uv(a, c):
    yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]].astype(np.float32)
    return (xx - c[0]) * EU[0] + (yy - c[1]) * EU[1], (xx - c[0]) * EV[0] + (yy - c[1]) * EV[1]


def _muta(a, u, v, su, sv, c):
    """Fiecare pixel (u, v) se ia din (su, sv); unde nu se misca nimic, pixelii raman neatinsi."""
    yy, xx = np.mgrid[0:a.shape[0], 0:a.shape[1]].astype(np.float32)
    stau = np.abs(su - u) + np.abs(sv - v) < 1e-3
    sx = np.where(stau, xx, c[0] + su * EU[0] + sv * EV[0]).astype(np.float32)
    sy = np.where(stau, yy, c[1] + su * EU[1] + sv * EV[1]).astype(np.float32)
    o = D.E.demult(cv2.remap(D.E.premult(a), sx, sy, cv2.INTER_LANCZOS4, borderMode=cv2.BORDER_CONSTANT, borderValue=0))
    o[stau] = a[stau]
    return o


def casca(a, lat=0.80, inalt=1.12, dinti=0.55, adanc=24.0):
    u, v = _uv(a, GURA)
    t, h = v - np.interp(u, *zip(*BUZA)), np.interp(u, *zip(*DINTI))
    ts = np.where(t < dinti * h, t / dinti, h + (t - dinti * h) * (adanc - h) / (adanc - dinti * h))   # dintii, stransi sub buza
    gura = (t > -0.5) & (t < adanc) & (np.abs(u) < 27)
    a = _muta(a, u, v, u, np.where(gura, v - t + ts, v), GURA)
    su, sv = u.copy(), v.copy()
    for _ in range(30):                                         # gura mai ingusta si mai inalta; nasul si barbia stau pe loc
        k = 1 - treapta(np.hypot(su / 62.0, np.where(sv < 0, sv / 50.0, sv / 72.0)), 0.42, 1.0)
        su, sv = u / (1 - (1 - lat) * k), v / (1 + (inalt - 1) * k)
    return _muta(a, u, v, su, sv, GURA)


def netezeste(a, zone, tare, raza, fin=0.8, moale=1.6):
    """Umple cutele din zonele date cu pielea din jur; firele fine raman."""
    m = np.zeros(a.shape[:2], np.uint8)
    for z in zone:
        cv2.fillPoly(m, [np.round(np.float32(z) * 16).astype(np.int32)], 255, cv2.LINE_AA, 4)
    m = cv2.GaussianBlur(m, (0, 0), moale).astype(np.float32)[..., None] / 255 * tare
    f = a[..., :3].astype(np.float32)
    piele = cv2.GaussianBlur(np.maximum(f, cv2.GaussianBlur(f, (0, 0), raza)), (0, 0), 3.0)
    o = a.copy()
    o[..., :3] = np.clip(f * (1 - m) + (piele + (f - cv2.GaussianBlur(f, (0, 0), 0.9)) * fin) * m, 0, 255).round().astype(np.uint8)
    return o


def sprancenele(a, sus=4.5, mijloc=(961.0, 534.0)):
    u, v = _uv(a, mijloc)
    lat = 1 - treapta(np.abs(u), 46, 66)
    sv = v.copy()
    for _ in range(30):                                         # ochii (de la v = 14 in jos) si parul raman
        sv = v + sus * lat * np.where(sv < 0, 1 - treapta(-sv, 8, 34), 1 - treapta(sv, 5, 14))
    return _muta(a, u, v, u, sv, mijloc)


def uscat():
    a = casca(D.original(USCAT))
    return netezeste(sprancenele(netezeste(a, CUTE, 0.85, 5.0)), OBRAZ, 0.75, 5.0, 0.6, 2.2)


# ---------------------------------------------------------------- culoarea
def fara_albastru(a, cat=0.45):
    lab = D._lab(a)
    n = lab[..., 2] < 0
    lab[..., 2] = np.where(n, lab[..., 2] * cat, lab[..., 2])
    lab[..., 1] = np.where(n, lab[..., 1] * (0.4 + 0.6 * cat), lab[..., 1])
    return D._cu_lab(a, lab)


def sub_nori(a, lumina=0.97, cald=0.80, prag=12.0, zare=0.75):
    """Originalul uscat, la marimea lui, mutat in lumina zorilor cu ploaie (ca la Vale): prima referinta pentru ploaie. Ce nu
    se schimba in editare are deja culoarea buna, iar modelul pune doar mantaua si apa."""
    a = fara_albastru(D.potoleste(D.E.curata(a), cald=cald, rece=0.2, prag=prag), 0.5)
    return D.zare(D.ton(a, lumina, 1.0, D.PLOAIE["alb"]), zare, 7.0, (150, 158, 172))


# ---------------------------------------------------------------- referintele
def capul_din_fata():
    """Capul din A-pose, din fata, marit de 3 ori: casca spre noi, iar portretele il arata doar din trei sferturi."""
    a = D.deschide(APOSE)[4:292, 366:654]
    m = cv2.resize(D.E.premult(a), None, fx=3, fy=3, interpolation=cv2.INTER_CUBIC)
    return D.raceste(D.E.demult(m), lumina=1.0)


def referinte(unde):
    portret = D.RAD + "/Assets/Art/Interfata/Fete/Finn_Portret.png"
    D.referinte("finn", unde, marime=MARIME, haine=(APOSE,),
                fete=(portret, capul_din_fata(), D.ACT1 + "/Actul 1/Personaje/Finn/Finn zambeste.png"))
    D.referinte("finn", unde + "/ploaie", marime=MARIME, fete=(portret,), haine=(APOSE,), dimineata=sub_nori(uscat()))


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    ploaie = netezeste(D.original(PLOAIE), CUTE, 0.7, 5.0)
    for nume, a in (("dimineata", fara_albastru(D.finit(uscat(), inalt=INALT, rece=0.2, cald=0.6))),
                    ("dimineata ploaie", D.finit(ploaie, inalt=INALT, clar_=0.0, **SUB_NORI))):
        D.salveaza(a, "finn", nume)
        if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
            D.vezi("finn", a, sys.argv[2] + ("/ploaie" if "ploaie" in nume else ""), ploua="ploaie" in nume)


if __name__ == "__main__":
    main()
