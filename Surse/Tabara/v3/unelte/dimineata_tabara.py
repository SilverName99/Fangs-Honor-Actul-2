# Dimineata la tabara: ce le trebuie tuturor celor care picteaza un om dimineata. Reteta e in ../DIMINEATA.md.
#
# Fiecare om isi are fisierul lui, dimineata_<cine>.py, langa acesta; pe acesta nu-l schimba nimeni pentru un singur om.
# Fisierul unui om, intreg:
#
#     import os, sys
#     sys.dont_write_bytecode = True
#     sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
#     import dimineata_tabara as D
#
#     def uscat():        return D.original("finn_dimineata_gpt_1.png")
#
#     if "--referinte" in sys.argv:                              # inainte de generare; pe ploaie se da si originalul uscat
#         D.referinte("finn", sys.argv[2], marime=(2048, 1360), fete=[...], haine=[...])
#         D.referinte("finn", sys.argv[2] + "/ploaie", marime=(2048, 1360), fete=[...], dimineata=uscat())
#     else:                                                      # dupa generare: imaginile finite
#         D.salveaza(D.finit(uscat()), "finn", "dimineata")
#         D.salveaza(D.finit(D.original("finn_dimineata_ploaie_gpt_1.png"), ploua=True), "finn", "dimineata ploaie")
#
# De privit: D.vezi("finn", a, FOLDER) (seara si dimineata, la aceeasi scara, si cifrele); tabara_noua.py zori (toti, in
# zori, ca in joc); planse_dimineata.py (plansa pentru autor).
#
# Referintele (referinte):
#   1. "sta" si "doarme" ale omului, cu lumina focului scoasa din ele (raceste) si asezate jos, pe o panza de marimea
#      ceruta modelului (pe_panza): salteaua e in ele exact unde trebuie sa iasa, iar omul nu creste cat sa umple panza;
#   2. fata si hainele lui, pe acelasi fond neutru, racite la fel;
#   3. locul si ceasul (zorii.png): luminisul in zori, doar pentru lumina.
# Imaginea finita (finit):
#   1. decupajul curatat (curata, de la Elian);
#   2. daca a iesit capul mare: micsorat spre gat (cap=dict(s=, centru=, gat=, plin=, stins=), in pixelii originalului);
#   3. asezata pe cadrul comun (asaza): 1774 latime, salteaua de la 11 la 1762, marginea ei din fata la 13 pixeli de josul
#      imaginii; inaltimea e cat are nevoie omul, de la 887 la 1330. Salteaua se masoara singura (saltea) sau se da (s=);
#   4. ce a scapat din seara, stins (potoleste); lumina zorilor, aceeasi la toti (ton, cu cifrele din USCAT si PLOAIE);
#   5. putin mai clara (clar), cu dunga palida a zarii pe muchiile dinspre cer (zare).
import os
import sys
import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import elian_tabara as E                                        # noqa: E402

V3 = E.V3.replace("\\", "/")
RAD = os.path.dirname(os.path.dirname(os.path.dirname(V3))).replace("\\", "/")
GEN = V3 + "/generate"
ACT1 = "C:/Users/axise/Desktop/Fangs&Honor Visual Novel"
SEARA = {"vale": ACT1 + "/Actul 2/tabara/Vale"}                 # imaginile de seara ale lui Vale sunt ale autorului
FOND = (70, 74, 85)
W, H = E.W, E.H                                                 # 1774, 887: cadrul de seara
STANGA, DREAPTA, SUB = E.STANGA, E.DREAPTA, E.H - E.JOS         # salteaua; cat mai e sub marginea ei din fata
PANZA = (12, 2036, 14)                                          # pe panza ceruta modelului: stanga, dreapta, cat e sub ea


def deschide(cale):
    return np.array(Image.open(cale).convert("RGBA"))


def original(fisier):
    return deschide(GEN + "/" + fisier)


def de_seara(cine, stare="sta"):
    return deschide(f"{SEARA.get(cine, V3 + '/' + cine)}/{stare}.png")


def lin(c):
    c = np.asarray(c, np.float32)
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).astype(np.float32)


def srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055).astype(np.float32)


def _lab(a):
    return cv2.cvtColor(a[..., :3].astype(np.float32) / 255.0, cv2.COLOR_RGB2LAB)


def _cu_lab(a, lab):
    o = a.copy()
    o[..., :3] = np.clip(cv2.cvtColor(lab.astype(np.float32), cv2.COLOR_LAB2RGB) * 255, 0, 255).round().astype(np.uint8)
    return o


# ---------------------------------------------------------------- referintele
def _jur(x, al, raza):
    """Media din jur, doar peste desen."""
    return cv2.GaussianBlur(x * al, (0, 0), raza) / np.maximum(cv2.GaussianBlur(al, (0, 0), raza), 1e-3)


def _marginea_noptii(lab, al):
    """Cat de mult e un pixel din dunga albastra a noptii (0..1): albastru aprins, chiar pe conturul desenului. O haina
    albastra (stola lui Elian, haina lui Roderick, tunica Tessei) nu e."""
    d = cv2.distanceTransform((al > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    return np.exp(-(d / 13.0) ** 2) * E.lin(-lab[..., 2], 7, 17) * E.lin(lab[..., 0], 16, 30)


def raceste(a, cat=(0.60, 0.88, 1.13), cald=0.74, rece=0.30, lumina=1.10, varf=(17.0, 0.35)):
    """Scoate focul dintr-o imagine de seara: alb de zi rece in loc de portocaliu, doar unde a batut focul; marginea albastra
    a noptii se stinge, hainele albastre raman albastre. varf: unde focul a batut tare, portocaliul peste prag se strange."""
    al = a[..., 3].astype(np.float32) / 255.0
    lab = _lab(a)
    foc = E.lin(_jur(lab[..., 2], al, 45.0), -3.0, 11.0)[..., None]     # cat de cald e locul
    noapte = _marginea_noptii(lab, al)
    r0 = lin(a[..., :3].astype(np.float32) / 255.0)
    r = r0 * (1 + (np.float32(cat) - 1) * foc)
    y = np.float32((0.2126, 0.7152, 0.0722))
    r *= ((r0 @ y) / np.maximum(r @ y, 1e-5))[..., None]         # aceeasi lumina, alta culoare
    o = a.copy()
    o[..., :3] = np.round(srgb(r) * 255)
    lab = _lab(o)
    k = np.where(lab[..., 2] > 0, cald, 0.92) * (1 - (1 - rece) * noapte)
    lab[..., 1:] *= k[..., None]
    c = np.hypot(lab[..., 1], lab[..., 2])
    strans = np.where((lab[..., 2] > 0) & (c > varf[0]), (varf[0] + (c - varf[0]) * varf[1]) / np.maximum(c, 1e-3), 1.0)
    lab[..., 1:] *= (1 - foc * (1 - strans[..., None]))
    lab[..., 0] = 100 * (lab[..., 0] / 100) ** (1 / lumina)
    return _cu_lab(o, lab)


def pe_fond(a, fond=FOND):
    al = a[..., 3:4].astype(np.float32) / 255.0
    return np.round(a[..., :3] * al + np.float32(fond) * (1 - al)).astype(np.uint8)


def pe_panza(a, w=2048, h=1024):
    """O imagine finita (1774 latime), asezata jos pe o panza de marimea ceruta modelului, cu salteaua unde trebuie sa iasa."""
    k = (PANZA[1] - PANZA[0] + 1) / float(DREAPTA - STANGA + 1)
    jos = a.shape[0] - SUB                                      # randul marginii din fata, in imaginea finita
    m = np.float32([[k, 0, PANZA[0] - STANGA * k + (k - 1) * 0.5], [0, k, (h - PANZA[2]) - jos * k + (k - 1) * 0.5]])
    p = cv2.warpAffine(E.premult(a), m, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    return E.demult(p)


def _scrie(rgb, cale):
    Image.fromarray(rgb, "RGB").save(cale)
    print(cale, rgb.shape[1], "x", rgb.shape[0])


def zorii(unde, ploua=False):
    """Locul si ceasul: luminisul in zori, asa cum il arata jocul (doar pentru lumina)."""
    p = "_ploaie" if ploua else ""
    b = np.array(Image.open(f"{RAD}/Assets/Resources/Tabara/padure_zori{p}.png").convert("RGB"))
    _scrie(b[120:760, 180:1320], f"{unde}/zorii{p}.png")


def referinte(cine, unde, marime=(2048, 1024), fete=(), haine=(), dimineata=None):
    """Scrie in folderul dat referintele unui om, pe fondul neutru, cu focul scos din ele.
    Uscat: 1_sta, 2_doarme (pe panza de marimea ceruta), fata_*, haine_*, zorii.
    Pe ploaie se da si dimineata = originalul uscat (cu capul corectat, daca a fost nevoie), pe care modelul il schimba:
    1_dimineata, 2_sta_ploaie (mantaua, picaturile), fata_*, haine_*, zorii_ploaie.
    O fata sau o haina: calea ei (se raceste), (calea, False) = asa cum e (parul aramiu al Tessei s-ar face castaniu), sau
    o bucata taiata deja (array RGBA)."""
    os.makedirs(unde, exist_ok=True)
    if dimineata is None:
        for i, stare in enumerate(("sta", "doarme"), 1):
            _scrie(pe_fond(pe_panza(raceste(de_seara(cine, stare)), *marime)), f"{unde}/{i}_{stare}.png")
    else:
        _scrie(pe_fond(dimineata), f"{unde}/1_dimineata.png")
        _scrie(pe_fond(pe_panza(raceste(de_seara(cine, "sta ploaie")), *marime)), f"{unde}/2_sta_ploaie.png")
    for fel, cai in (("fata", fete), ("haine", haine)):
        for i, c in enumerate(cai, 1):
            if isinstance(c, np.ndarray):
                a = c
            else:
                c, rece = c if isinstance(c, tuple) else (c, True)
                a = raceste(deschide(c), lumina=1.0) if rece else deschide(c)
            _scrie(pe_fond(a), f"{unde}/{fel}_{i}.png")
    zorii(unde, dimineata is not None)


# ---------------------------------------------------------------- imaginea finita
def saltea(a):
    """Salteaua in original: capatul din stanga, cel din dreapta si randul marginii din fata, masurate pe ultimele randuri."""
    m = a[..., 3] > 127
    jos = int(np.where(m.any(1))[0].max())
    xs = np.where(m[jos - 40:jos + 1].any(0))[0]
    return int(xs.min()), int(xs.max()), jos


def inaltimea(sus):
    """Inaltimea imaginii finite, cand varful desenului e cu 'sus' pixeli peste marginea din fata a saltelei: cel putin 887,
    cel mult 1330, si asa ca la 1024 latime (cum intra in joc) sa fie un multiplu de 4."""
    n = int(np.ceil((sus + 8 + SUB) * 1024.0 / W / 4.0)) * 4
    return int(round(min(max(n, 512), 768) * W / 1024.0))


def asaza(a, s=None, inalt=None):
    """Pe cadrul comun: salteaua de la 11 la 1762, marginea ei din fata la 13 pixeli de josul imaginii."""
    st, dr, jos = s or saltea(a)
    k = (DREAPTA - STANGA + 1) / float(dr - st + 1)
    if inalt is None:
        inalt = inaltimea((jos - np.where((a[..., 3] > 127).any(1))[0].min()) * k)
    t = 3                                                       # de trei ori mai mare, apoi media: ca la Elian
    m = np.float32([[k * t, 0, (STANGA - st * k) * t + (k - 1) * 0.5 * t],
                    [0, k * t, ((inalt - SUB) - jos * k) * t + (k - 1) * 0.5 * t]])
    p = cv2.warpAffine(E.premult(a), m, (W * t, inalt * t), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=0)
    return E.demult(cv2.resize(p, (W, inalt), interpolation=cv2.INTER_AREA))


def potoleste(a, cald=1.0, rece=0.5, prag=20.0):
    """Doar daca a scapat ceva din seara. cald (sub 1): strange portocaliul peste prag, tot, deci si parul rosu ori aurul: se da
    numai cui i-a iesit foc in imagine. rece: stinge marginea albastra a noptii de pe contur; hainele albastre raman."""
    lab = _lab(a)
    c, y = np.hypot(lab[..., 1], lab[..., 2]), lab[..., 2]
    k = np.where((y > 0) & (c > prag), (prag + (c - prag) * cald) / np.maximum(c, 1e-3), 1.0)
    k *= 1 - (1 - rece) * _marginea_noptii(lab, a[..., 3].astype(np.float32) / 255.0)
    lab[..., 1:] *= k[..., None]
    return _cu_lab(a, lab)


def ton(a, lumina=1.0, culoare=1.0, alb=(1.0, 1.0, 1.0)):
    """alb: culoarea luminii, inmultita in spatiu liniar (rosu, verde, albastru); lumina: sub 1 inchide, peste 1 deschide
    (umbrele si mijlocul); culoare: peste 1, mai vie, dar numai de la mijloc in sus (in umbre ar inrosi parul negru) si numai
    ce e stins: pielea, lana, pielaria; aurul stolei si parul aramiu raman cum sunt."""
    o = a.copy()
    o[..., :3] = np.round(srgb(lin(a[..., :3].astype(np.float32) / 255.0) * np.float32(alb)) * 255)
    lab = _lab(o)
    lab[..., 0] = 100 * np.power(np.clip(lab[..., 0] / 100, 0, 1), 1.0 / lumina)
    c = np.hypot(lab[..., 1], lab[..., 2])[..., None]
    lab[..., 1:] *= 1 + (culoare - 1) * E.lin(lab[..., :1], 20, 38) * (1 - E.lin(c, 15, 28))
    return _cu_lab(o, lab)


def zare(a, tarie=0.5, latime=6.0, culoare=(218, 190, 170), spre=(-0.25, -1.0)):
    """Lumina zarii, din spate si de sus: o dunga subtire si palida pe muchiile dinspre cer, care tine tesatura si firele
    de par; pe ce e intunecat (parul) e mai slaba, altfel il face castaniu. Pe ploaie, culoare=(168, 176, 188)."""
    al = a[..., 3].astype(np.float32) / 255.0
    d = cv2.distanceTransform((al > 0.5).astype(np.uint8), cv2.DIST_L2, 5)
    s = cv2.GaussianBlur(al, (0, 0), latime * 0.7)
    gx, gy = cv2.Sobel(s, cv2.CV_32F, 1, 0, ksize=3), cv2.Sobel(s, cv2.CV_32F, 0, 1, ksize=3)
    n = np.hypot(gx, gy)
    u = np.float32(spre) / np.hypot(*spre)
    fata = E.lin(-(gx * u[0] + gy * u[1]) / np.maximum(n, 1e-5), 0.15, 0.95) * E.lin(n, 0.002, 0.02)
    m = tarie * fata * np.exp(-(d / latime) ** 2)
    larg = tarie * fata * np.exp(-(d / (2.4 * latime)) ** 2)
    lab = _lab(a)
    par = 1 - E.lin(_jur(lab[..., 0], al, 9.0), 23, 29)          # ce e intunecat de felul lui: parul
    tinta = cv2.cvtColor(np.float32([[culoare]]) / 255.0, cv2.COLOR_RGB2LAB)[0, 0]
    fir = np.clip(0.55 + (lab[..., 0] - cv2.GaussianBlur(lab[..., 0], (0, 0), 5.0)) / 18.0, 0.15, 1.25)   # firele luminate prind mai mult
    ml = np.clip(m * fir * (1 - 0.6 * par), 0, 1)
    lab[..., 0] += ml * (tinta[0] - lab[..., 0])
    mc = np.clip(1.6 * (m * (1 - par) + larg * par), 0, 0.9)[..., None]     # pe par, aramiul pictat de model se face piersiciu
    lab[..., 1:] = lab[..., 1:] * (1 - mc) + tinta[1:] * np.clip(lab[..., :1] / tinta[0], 0, 1) * mc
    return _cu_lab(a, lab)


def clar(a, cat=0.2, raza=1.1):
    """Tesatura si firele de par, putin mai clare: lumina moale a zorilor le aplatizeaza."""
    f = E.premult(a)
    o = E.demult(f + cat * (f - cv2.GaussianBlur(f, (0, 0), raza)))
    o[..., 3] = a[..., 3]
    return o


# lumina ceasului, aceeasi la toti sase; un om isi poate schimba o cifra in fisierul lui: D.finit(a, lumina=0.97)
USCAT = dict(alb=(0.86, 0.98, 1.10), lumina=0.93, culoare=1.30, zare_=0.42, dunga=(218, 190, 170))
PLOAIE = dict(alb=(0.80, 0.98, 1.16), lumina=1.00, culoare=1.10, zare_=0.35, dunga=(168, 176, 188))


def finit(a, ploua=False, cap=None, s=None, inalt=None, cald=1.0, rece=0.5, clar_=0.2, latime=6.0, spre=(-0.25, -1.0), **altfel):
    """Din originalul neatins, imaginea finita.
    cap: parametrii lui E.capul (in pixelii originalului), daca a iesit capul mare; s: salteaua (stanga, dreapta, jos), daca
    nu se masoara bine singura; inalt: inaltimea, altfel cat trebuie; spre: dincotro e cerul (cine are spatele in dreapta:
    0.25, -1); cald, rece: vezi potoleste; restul: cifrele din USCAT sau PLOAIE."""
    l = {**(PLOAIE if ploua else USCAT), **altfel}
    s = s or saltea(a)
    a = E.curata(a)
    if cap:
        a = E.capul(a, **cap)
    a = ton(potoleste(asaza(a, s, inalt), cald, rece), l["lumina"], l["culoare"], l["alb"])
    if clar_:
        a = clar(a, clar_)
    if l["zare_"]:
        a = zare(a, l["zare_"], latime, l["dunga"], spre)
    a[a[..., 3] < 10] = 0                                       # asezarea lasa pe margini pixeli aproape stravezii
    return a


def salveaza(a, cine, nume="dimineata"):
    os.makedirs(f"{V3}/{cine}", exist_ok=True)
    cale = f"{V3}/{cine}/{nume}.png"
    Image.fromarray(a, "RGBA").save(cale, optimize=True)
    ys, xs = np.where(a[..., 3] > 127)
    print(f"{cale}  {a.shape[1]}x{a.shape[0]}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}  salteaua: {saltea(a)}")


# ---------------------------------------------------------------- de privit si de masurat
def cifre(a):
    """Luminozitate, contrast, saturatie, claritate: ca in tabelele din retete."""
    k = a[..., 3] > 200
    f = a[..., :3].astype(np.float32) / 255.0
    l = f @ np.float32((0.2126, 0.7152, 0.0722))
    mx, mn = f.max(-1), f.min(-1)
    g = np.hypot(cv2.Sobel(l, cv2.CV_32F, 1, 0), cv2.Sobel(l, cv2.CV_32F, 0, 1))
    return l[k].mean(), l[k].std(), ((mx - mn) / np.maximum(mx, 1e-3))[k].mean(), 250 * g[k].mean()


def vezi(cine, a, unde, ploua=False):
    """Scrie in folder: langa.png (seara sus, dimineata jos, la aceeasi scara, pe acelasi fond) si spune cifrele amandurora.
    Luminozitatea buna: cam 0.92 din cea de seara, uscat; cam 1.2 din cea de seara, pe ploaie (seara pe ploaie e mult mai
    intuneric); se potriveste cu lumina= din finit."""
    os.makedirs(unde, exist_ok=True)
    b = de_seara(cine, "sta ploaie" if ploua else "sta")
    for n, i in (("seara", b), ("seara, racita", raceste(b)), ("dimineata", a)):
        print("%-14s luminozitate %.3f  contrast %.3f  saturatie %.2f  claritate %.0f" % ((n,) + tuple(cifre(i))))
    print("luminozitatea de atins, cam %.3f" % (cifre(b)[0] * (1.2 if ploua else 0.92)))
    _scrie(np.concatenate([pe_fond(b), pe_fond(a)], 0), unde + "/langa.png")
