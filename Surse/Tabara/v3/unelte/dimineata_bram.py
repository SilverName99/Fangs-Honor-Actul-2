# Bram dimineata: cu spatele la noi, isi leaga basmaua la ceafa. Face imaginile finite din originalele din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_bram.py                        bram/dimineata.png (si pe ploaie)
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_bram.py --vezi FOLDER          si langa cea de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_bram.py --referinte FOLDER     referintele trimise modelului
#
# Desenele au ramas neatinse. Doar lumina e a lui: sta cu spatele la zare, deci e putin mai intunecat decat ceilalti
# (LUMINA), iar inul si otelul, care ieseau albastrui, sunt aduse langa inul lui Vale (fara_albastru, de la Finn). Pe ploaie,
# bratele goale iesisera mult mai palide decat in cea uscata: pielea() le coboara, doar pe ele.
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cv2                                                      # noqa: E402
import numpy as np                                              # noqa: E402
import dimineata_tabara as D                                    # noqa: E402
from dimineata_finn import SUB_NORI, fara_albastru, sub_nori    # noqa: E402

MARIME = (2048, 1360)
INALT = 998                                                     # imaginea finita, aceeasi la uscat si pe ploaie
OM = D.ACT1 + "/Actul 1/Personaje/Bram Emberforge/"
USCAT = "bram_dimineata_gpt_1.png"
PLOAIE = "bram_dimineata_ploaie_gpt_1.png"
LUMINA = 0.87
# bratele goale, in pixelii originalului pe ploaie: de la cot la pumn
BRATE = [[(148, 405), (200, 372), (300, 350), (372, 340), (425, 312), (500, 312), (505, 415), (470, 440), (395, 445),
          (340, 470), (255, 470), (225, 505), (205, 560), (170, 520), (146, 440)],
         [(1140, 405), (1085, 372), (985, 350), (912, 342), (858, 312), (765, 312), (760, 415), (800, 440), (880, 445),
          (940, 470), (1025, 470), (1058, 505), (1078, 560), (1112, 520), (1140, 440)]]


def fara_foc(a, stins=0.7):
    """Seara focul e dincolo de el si ii aprinde tare conturul din stanga: aici se stinge si lumina muchiei, nu doar
    culoarea ei, altfel modelul o picteaza din nou."""
    lab, al = D._lab(a), a[..., 3].astype(np.float32) / 255
    f = np.clip(D._jur(D.E.lin(lab[..., 2], 18, 42) * D.E.lin(lab[..., 0], 16, 40), al, 2.0), 0, 1)
    o = D.raceste(a)
    l2 = D._lab(o)
    l2[..., 0] *= 1 - 0.32 * f * D.E.lin(l2[..., 0], 25, 60)
    l2[..., 1:] *= ((1 - stins * f) * (1 - 0.25 * D.E.lin(D._jur(lab[..., 2], al, 30.0), 4, 20)))[..., None]
    return D._cu_lab(o, l2)


def pielea(a, lumina=0.84, rosu=1.20, galben=2.6):
    """Doar pielea bratelor (rosiatica; inul manecii nu e): mai inchisa si mai calda. Dunga cenusie de sus ramane."""
    m = np.zeros(a.shape[:2], np.uint8)
    for z in BRATE:
        cv2.fillPoly(m, [np.int32(z)], 1)
    lab, al = D._lab(a), a[..., 3].astype(np.float32) / 255
    p = m * D.E.lin(D._jur(lab[..., 1], al, 2.5), 1.6, 3.0) * D.E.lin(D._jur(lab[..., 0], al, 2.5), 22, 32)
    p = cv2.GaussianBlur(p.astype(np.float32), (0, 0), 1.6)
    lab[..., 0] *= 1 - (1 - lumina) * p
    lab[..., 1] *= 1 + (rosu - 1) * p
    lab[..., 2] += galben * p
    return D._cu_lab(a, lab)


def oglinda(cale):
    """Racita si intoarsa stanga-dreapta: capul, spre stanga, ca pe saltea."""
    return D.raceste(D.deschide(cale), lumina=1.0)[:, ::-1].copy()


def referinte(unde):
    portret, spate = D.RAD + "/Assets/Art/Interfata/Fete/Bram_Portret.png", OM + "Bram A pose spate.png"
    D.referinte("bram", unde, marime=MARIME, fete=(portret,), haine=(spate, oglinda(OM + "Bram Emberforge eating.png")))
    D.referinte("bram", unde + "/ploaie", marime=MARIME, fete=(portret,), haine=(spate,),
                dimineata=sub_nori(D.original(USCAT), cald=0.5, prag=8.0))
    for stare, fisier in (("sta", "/1_sta.png"), ("doarme", "/2_doarme.png"), ("sta ploaie", "/ploaie/2_sta_ploaie.png")):
        D._scrie(D.pe_fond(D.pe_panza(fara_foc(D.de_seara("bram", stare)), *MARIME)), unde + fisier)


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    ploaie = {**SUB_NORI, "culoare": 1.25}
    for nume, a in (("dimineata", fara_albastru(D.finit(D.original(USCAT), inalt=INALT, lumina=LUMINA, rece=0.3), 0.6)),
                    ("dimineata ploaie", fara_albastru(D.finit(pielea(D.original(PLOAIE)), inalt=INALT, clar_=0.1, **ploaie), 0.7))):
        D.salveaza(a, "bram", nume)
        if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
            D.vezi("bram", a, sys.argv[2] + ("/ploaie" if "ploaie" in nume else ""), ploua="ploaie" in nume)


if __name__ == "__main__":
    main()
