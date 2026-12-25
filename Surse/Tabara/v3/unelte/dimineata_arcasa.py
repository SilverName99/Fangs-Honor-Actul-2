# Tessa (arcasa) dimineata: isi impleteste coada; pe ploaie, ii leaga capatul. Face imaginile finite din originalele neatinse
# din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_arcasa.py                          arcasa/dimineata.png, "dimineata ploaie.png"
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_arcasa.py --vezi FOLDER            si langa cele de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_arcasa.py --referinte FOLDER       referintele trimise modelului; cele
#                                                                                        pentru ploaie, in FOLDER/ploaie
#
# Fata de reteta comuna (dimineata_tabara.py), doar ale ei:
#   1. parul aramiu nu se raceste odata cu focul: in referinte isi ia inapoi culoarea (aramiu);
#   2. uscat: doua petice cat unghia, sterse: o luminita sub gene, care parea lacrima, si niste fire de par de pe gat, care
#      pareau crapaturi (sters); capul la 95%, strans spre guler, cat e in imaginea de seara (CAP); lana cenusie a pernei si a
#      paturilor, mai putin albastra (lana);
#   3. pe ploaie: snurul dintre maini, mai gros si mai deschis, altfel la marimea din joc nu se vede (snurul); poala tunicii,
#      iesita cafenie, din nou bleumarin (tunica); asezarea e cea a imaginii uscate, ca sa cada una peste alta.
import os
import sys
import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dimineata_tabara as D                                    # noqa: E402
import dimineata_vale as V                                      # noqa: E402

CHIP = D.RAD + "/Surse/Satuc/oameni/arcasa.png"
PORTRET = D.RAD + "/Assets/Art/Dialog/Portrete/arcasa_normal.png"
# conturul parului ei, in imaginile din care se fac referintele
PAR = {
    "sta": [(925, 12), (1165, 12), (1160, 118), (1122, 116), (1112, 150), (1086, 150), (1080, 205), (1104, 232), (1060, 236),
            (1030, 236), (1000, 330), (985, 470), (975, 655), (905, 655), (905, 470), (925, 300)],
    "doarme": [(125, 455), (300, 455), (362, 520), (356, 590), (400, 590), (490, 740), (490, 825), (415, 825), (430, 740),
               (370, 650), (345, 575), (330, 545), (300, 520), (262, 520), (225, 560), (215, 632), (140, 632)],
    "portret": [(275, 0), (610, 0), (612, 260), (600, 400), (545, 470), (530, 620), (440, 620), (452, 540), (478, 480), (490, 380),
                (503, 300), (506, 232), (545, 225), (548, 165), (506, 168), (498, 195), (478, 150), (440, 92), (400, 72), (370, 76),
                (345, 95), (330, 130), (330, 200), (345, 330), (275, 330)],
}
PAR_PLOAIE = [(1048, 50), (1160, 50), (1160, 112), (1125, 118), (1112, 140), (1088, 142), (1078, 205), (1100, 222), (1180, 300),
              (1240, 380), (1260, 500), (1205, 500), (1190, 390), (1120, 310), (1050, 245), (1035, 190)]     # "sta ploaie"
CAP = dict(s=0.95, centru=(1248, 290), gat=(1212, 428), plin=165, stins=330)


def poligon(marime, contururi, moale):
    m = np.zeros(marime, np.float32)
    for c in contururi:
        cv2.fillPoly(m, [np.int32(c)], 1.0, cv2.LINE_AA)
    return cv2.GaussianBlur(m, (0, 0), moale)


def aramiu(a, r, contur, ros=0.68, galben=0.66):
    """r = a, racita: parul ei (in conturul dat, si doar ce e aramiu) isi ia inapoi culoarea."""
    la, lr = D._lab(a), D._lab(r)
    m = poligon(a.shape[:2], [contur], 5.0) * D.E.lin(la[..., 2], 1, 8)
    lr[..., 1] += m * (la[..., 1] * ros - lr[..., 1])
    lr[..., 2] += m * (la[..., 2] * galben - lr[..., 2])
    return D._cu_lab(r, lr)


def referinte(unde):
    """1 sta, 2 doarme (fara foc, pe panza de 2048x1152); 3 portretul (intors: ca in arcasa.png, cu coada pe umarul dinspre noi);
    4 arcasa.png, intreaga: hainele; 5 Vale dimineata, finit, doar pentru lumina; 6 luminisul in zori, doar pentru lumina."""
    os.makedirs(unde, exist_ok=True)
    for i, st in enumerate(("sta", "doarme"), 1):
        a = D.de_seara("arcasa", st)
        D._scrie(D.pe_fond(D.pe_panza(aramiu(a, D.raceste(a), PAR[st]), 2048, 1152)), f"{unde}/{i}_{st}.png")
    p = D.deschide(PORTRET)
    D._scrie(D.pe_fond(aramiu(p, D.raceste(p, lumina=1.0), PAR["portret"], 0.76, 0.74)[:, ::-1]), f"{unde}/3_portret.png")
    D._scrie(D.pe_fond(D.deschide(CHIP)), f"{unde}/4_haine.png")
    D._scrie(D.pe_fond(D.deschide(D.V3 + "/vale/dimineata.png")), f"{unde}/5_vale_dimineata.png")
    D.zorii(unde)
    # pe ploaie: 1 originalul uscat, cu capul corectat, mutat sub nori; 2 "sta ploaie" (mantaua, coada iesita din gluga); apoi
    # portretul si hainele de mai sus; 5 Vale pe ploaie, finit; 6 luminisul in zori, pe ploaie: ultimele doua, doar pentru lumina
    p = unde + "/ploaie"
    os.makedirs(p, exist_ok=True)
    a = D.E.capul(D.E.curata(lana(uscat())), **CAP)
    D._scrie(D.pe_fond(V.sub_nori(a, zare=0.4)), f"{p}/1_dimineata.png")
    a = D.de_seara("arcasa", "sta ploaie")
    D._scrie(D.pe_fond(D.pe_panza(aramiu(a, D.raceste(a), PAR_PLOAIE), 2048, 1152)), f"{p}/2_sta_ploaie.png")
    D._scrie(D.pe_fond(D.deschide(D.V3 + "/vale/dimineata ploaie.png")), f"{p}/5_vale_dimineata_ploaie.png")
    D.zorii(p, True)


def sters(a, petice):
    """Petice mici din piele, netezite: ce e mai deschis sau mai inchis decat in jur se trage spre culoarea din jur; granulatia
    fina a pielii se pune la loc."""
    o, r = a.copy(), np.random.default_rng(5)
    for x, y, rx, ry, raza, cat in petice:
        x0, y0, x1, y1 = x - rx - 24, y - ry - 24, x + rx + 24, y + ry + 24
        p = o[y0:y1, x0:x1, :3]
        neted = cv2.GaussianBlur(cv2.medianBlur(p, raza), (0, 0), 1.6).astype(np.float32)
        fir = cv2.GaussianBlur(r.normal(size=p.shape[:2]).astype(np.float32), (0, 0), 0.8)
        neted += (fir / fir.std() * 3.0)[..., None]
        yy, xx = np.mgrid[y0:y1, x0:x1].astype(np.float32)
        d = np.sqrt(((xx - x) / rx) ** 2 + ((yy - y) / ry) ** 2)
        m = (cat * (1 - D.E.lin(d, 0.65, 1.15)))[..., None]
        o[y0:y1, x0:x1, :3] = np.clip(np.round(p * (1 - m) + neted * m), 0, 255).astype(np.uint8)
    return o


def lana(a, cat=2.5):
    """Lana cenusie a paturilor si a pernei, mai putin albastra; dungile bleumarin raman."""
    lab, (h, w) = D._lab(a), a.shape[:2]
    m = poligon((h, w), [[(0, 700), (940, 700), (940, 1000), (1000, 1040), (1290, 1062), (1560, 1045), (1735, 1010), (1735, 880),
                          (w, 880), (w, h), (0, h)]], 3.0)
    lab[..., 2] += cat * m * D.E.lin(-lab[..., 2], -4, 1) * (1 - D.E.lin(-lab[..., 2], 7, 13))
    return D._cu_lab(a, lab)


def uscat():
    a = D.original("arcasa_dimineata_gpt_1.png")
    return sters(a, [(1331, 354, 5, 9, 7, 0.9), (1234, 374, 12, 24, 9, 0.75)])


def finit_uscat(**altfel):
    a = uscat()
    return D.finit(lana(a), s=D.saltea(a), cap=CAP, **altfel)


def snurul(a):
    """Snurul de piele dintre maini, capatul lui care atarna si infasuratura de pe coada: mai deschise la culoare; intre maini, si
    putin mai gros, ca sa se vada si la marimea din joc. Pictat de cod peste cel din original, rotund, luminat de sus, rasucit."""
    lab, al = D._lab(a), a[..., 3].astype(np.float32) / 255.0
    m = poligon(a.shape[:2], [[(1380, 653), (1392, 651), (1405, 650), (1406, 660), (1394, 663), (1382, 663)],
                              [(1573, 655), (1584, 655), (1583, 675), (1580, 700), (1576, 742), (1564, 742), (1566, 715), (1571, 690)]], 0.9)
    lab = lab * (1 - m[..., None]) + np.dstack([lab[..., 0] * 1.35 + 4, lab[..., 1] * 0 + 4.0, lab[..., 2] * 0 + 7.5]) * m[..., None]
    o = D._cu_lab(a, lab.astype(np.float32))
    yy = np.arange(a.shape[0], dtype=np.float32)[:, None]
    o[..., 3] = np.round(al * 255 * np.where((m > 0.5) & (yy > 700), 1 - D.E.lin(yy, 722, 731), 1))    # varful, ca un fir de par, taiat
    t, x0, y0, x1, y1 = 4, 1408, 586, 1540, 612                 # intre maini, de patru ori mai mare, apoi media
    y, x = np.mgrid[0:(y1 - y0) * t, 0:(x1 - x0) * t].astype(np.float32)
    x, y = x0 + (x + 0.5) / t - 0.5, y0 + (y + 0.5) / t - 0.5
    gros = 3.1 - 0.9 * D.E.lin(x, 1512, 1532) - 0.6 * (1 - D.E.lin(x, 1414, 1424))
    r = (y - (601.7 - 0.05 * (x - 1418) + 0.9 * np.sin((x - 1416) / 118 * np.pi))) / gros
    k = np.clip((r + 1) / 2, 0, 1)[..., None]
    sus, mijloc, jos = np.float32((160, 148, 135)), np.float32((132, 119, 106)), np.float32((68, 58, 52))
    c = np.where(k < 0.35, sus + (mijloc - sus) * k / 0.35, mijloc + (jos - mijloc) * (k - 0.35) / 0.65)
    c = c * (1 + 0.06 * np.sin((x * 1.15 + y * 0.9) * 1.25))[..., None]
    p = np.dstack([c, np.ones_like(x) * 255]) * ((np.abs(r) <= 1) * (x > 1413.5) * (1 - D.E.lin(x, 1526, 1534)))[..., None]   # spre degetul mare, in umbra
    p = cv2.resize(p.astype(np.float32), (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA)
    f = D.E.premult(o[y0:y1, x0:x1])
    o[y0:y1, x0:x1] = D.E.demult(f * (1 - p[..., 3:4] / 255.0) + p)
    return o


def tunica(a):
    """Poala tunicii, sub cot, iesita cafenie ca mantaua: din nou bleumarin, ca in imaginea uscata."""
    m = poligon(a.shape[:2], [[(1207, 840), (1218, 855), (1280, 866), (1300, 852), (1350, 872), (1391, 891), (1372, 898), (1348, 904),
                               (1330, 921), (1318, 940), (1296, 976), (1276, 1008), (1265, 996), (1245, 940), (1229, 897)]], 1.4)
    lab = D._lab(a)
    lab[..., 2] -= m * 4.5
    return D._cu_lab(a, lab)


def finit_ploaie(**altfel):
    return D.finit(tunica(snurul(D.original("arcasa_dimineata_ploaie_gpt_1.png"))), s=D.saltea(uscat()),
                   **{**V.PLOAIE, "lumina": 0.97, "clar_": 0.05, **altfel})


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    for nume, face in (("dimineata", finit_uscat), ("dimineata ploaie", finit_ploaie)):
        a = face()
        D.salveaza(a, "arcasa", nume)
        if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
            ploua = nume != "dimineata"
            D.vezi("arcasa", a, sys.argv[2] + ("/ploaie" if ploua else ""), ploua=ploua)


if __name__ == "__main__":
    main()
