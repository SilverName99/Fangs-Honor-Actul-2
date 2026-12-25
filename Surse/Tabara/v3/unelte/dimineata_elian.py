# Fratele Elian dimineata: se roaga in genunchi, cu gluga pe cap si cadelnita mica in fata. Face imaginile finite din
# originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_elian.py                        elian/dimineata.png si dimineata ploaie.png
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_elian.py --vezi FOLDER          si langa cele de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_elian.py --referinte FOLDER     referintele trimise modelului
import os
import sys
import cv2
import numpy as np

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dimineata_tabara as D                                    # noqa: E402
import dimineata_vale as V                                      # noqa: E402  (lumina ploii)

ACT1 = D.ACT1 + "/Actul 1/Personaje/Fratele Elian/"
MARIME = (2048, 1360)
INALT = 1074                                                    # imaginea finita, aceeasi la uscat si pe ploaie
FUM = (490, 477, 600, 803)                                      # unde e firul de fum, in imaginea finita
# Ploaia lui Vale (V.PLOAIE), cu inca putin rece: la Elian si la Roderick imaginea trimisa modelului n-a fost mutata intai
# sub nori, ca la ceilalti, iar originalele au iesit cu o umbra mai calde.
SUB_NORI = {**V.PLOAIE, "alb": (0.915, 0.987, 1.065)}
SPRE = (0.25, -1.0)                                             # spatele lui e in dreapta: acolo cade dunga zarii


def bucata(fisier, cutie, k, oglinda=False):
    """O bucata dintr-un desen din Actul 1, marita de k ori si racita ca celelalte referinte."""
    x0, y0, x1, y1 = cutie
    a = D.deschide(ACT1 + fisier)[y0:y1, x0:x1]
    a = D.E.demult(cv2.resize(D.E.premult(a), None, fx=k, fy=k, interpolation=cv2.INTER_CUBIC))
    a[[0, -1]], a[:, [0, -1]] = 0, 0                            # o margine goala: raceste cauta conturul desenului
    return D.raceste(a[:, ::-1].copy() if oglinda else a, lumina=1.0)


def original(fisier):
    """Originalul, fara un inel mic si negru din marginea saltelei, cu un punct alb in el: parea un ochi."""
    a = D.original(fisier)
    m = np.zeros(a.shape[:2], np.uint8)
    cv2.circle(m, (1690, 1335), 8, 255, -1)
    return np.dstack([cv2.inpaint(a[..., :3].copy(), m, 4, cv2.INPAINT_TELEA), a[..., 3]])


def fara_cadelnita(a):
    """Pe ploaie cadelnita n-ar arde: din originalul uscat trimis modelului dispare, cu lant si fum. Sub ea se pune patura
    din imaginea de seara, care e in acelasi loc; unde seara era poala robei, randurile ei se lungesc spre dreapta."""
    x0, x1, sus, jos = 440, 720, 1126, 1262
    s = D.pe_panza(D.raceste(D.de_seara("elian")), *MARIME)
    xx = np.arange(x0, x1, dtype=np.float32)
    lung = 470 + (xx - 470) * (560 - 470) / (x1 - 470)          # pana la 560 patura de seara e libera peste tot
    yy = np.arange(sus, jos, dtype=np.float32)[:, None]
    k = np.clip((yy - 1150) / 30, 0, 1)                         # sus, langa marginea din spate, e libera toata
    sx = np.where(xx > 470, xx * (1 - k) + lung * k, xx).astype(np.float32)
    plin = cv2.remap(D.E.premult(s), sx, np.repeat(yy, x1 - x0, 1), cv2.INTER_CUBIC)
    f = D.E.premult(a)
    langa = (slice(1160, 1250), slice(300, 430))
    plin[..., :3] *= f[langa][..., :3].mean((0, 1)) / D.E.premult(s)[langa][..., :3].mean((0, 1))
    n = f[sus:jos, x0 - np.abs((np.arange(x1 - x0) + 185) % 370 - 185)]       # tesatura, din bucata curata din stanga (255..440)
    fir = n - cv2.GaussianBlur(n, (0, 0), 2.5)
    plin[14:, 25:, :3] = cv2.GaussianBlur(plin, (0, 0), 1.6)[14:, 25:, :3] + fir[14:, 25:, :3]
    m = np.zeros(a.shape[:2], np.float32)
    m[1134:1256, x0 + 8:x1 - 12] = 1
    m = cv2.GaussianBlur(m, (0, 0), 6)[sus:jos, x0:x1, None]
    o = a.copy()
    o[600:1134, 520:760] = 0                                    # fumul si capacul, pana la marginea din spate a paturii
    z = D.E.premult(o)[sus:jos, x0:x1] * (1 - m) + plin * m
    z[:1134 - sus + 2, 80:] = plin[:1134 - sus + 2, 80:]        # marginea din spate, intreaga, de seara
    o[sus:jos, x0:x1] = D.E.demult(z)
    return o


def referinte(unde):
    gluga = bucata("Fratele Elian citeste.png", (190, 0, 480, 270), 3, oglinda=True)      # gluga ridicata, intors spre stanga
    cadelnita = bucata("Fratele Elian dimineata.png", (100, 275, 180, 462), 5)
    D.referinte("elian", unde, marime=MARIME,
                fete=(D.RAD + "/Assets/Art/Interfata/Fete/Elian_Portret.png", gluga),
                haine=(ACT1 + "Fratele Elian A pose fata.png", ACT1 + "Fratele Elian dimineata.png", cadelnita))
    D.referinte("elian", unde + "/ploaie", marime=MARIME, fete=(D.RAD + "/Assets/Art/Interfata/Fete/Elian_Portret.png",),
                haine=(ACT1 + "Fratele Elian A pose fata.png",), dimineata=fara_cadelnita(original("elian_dimineata_gpt_1.png")))


def fumul(a, tare=1.7, culoare=(158, 164, 174)):
    """Firul de fum al cadelnitei iesise prea stins ca sa se vada la marimea din joc: aceeasi forma, putin mai plin."""
    x0, y0, x1, y1 = FUM
    z = a[y0:y1, x0:x1].astype(np.float32)
    al = z[..., 3] / 255
    k = (al * (al < 0.9))[..., None] ** 0.5                     # doar fumul, nu si varful capacului
    z[..., :3] += (np.float32(culoare) - z[..., :3]) * np.minimum(k * 1.2, 1)
    z[..., 3] = np.where(al < 0.9, 1 - (1 - al) ** tare, al) * 255
    o = a.copy()
    o[y0:y1, x0:x1] = z.round().astype(np.uint8)
    return o


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    a = fumul(D.finit(original("elian_dimineata_gpt_1.png"), inalt=INALT, spre=SPRE, lumina=0.86))
    D.salveaza(a, "elian", "dimineata")
    p = D.finit(original("elian_dimineata_ploaie_gpt_1.png"), inalt=INALT, spre=SPRE, **SUB_NORI)
    D.salveaza(p, "elian", "dimineata ploaie")
    if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
        D.vezi("elian", a, sys.argv[2])
        D.vezi("elian", p, sys.argv[2] + "/ploaie", ploua=True)


if __name__ == "__main__":
    main()
