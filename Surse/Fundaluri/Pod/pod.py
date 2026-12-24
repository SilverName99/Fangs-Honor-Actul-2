# Mijlocul locului „pod”: palisada orcilor și podul de piatră, pe câmpia de acum. Din rădăcina proiectului:
#   python Surse/Fundaluri/Pod/pod.py
# Citește:  Assets/Art/Fundaluri/Campie/Campie_Mijloc.png   câmpia, care rămâne neatinsă în afara locurilor pictate
#           generate/pod_1_inchis.png, pod_2_rupt.png       fâșia pictată (4096×1024), cu bariera întreagă și cu ea ruptă
# Scrie:    pod_3_mijloc.png, pod_3_mijloc_bariera_rupta.png (6240×1328, ca mijlocul câmpiei, aceeași scară)
#
# Fâșia e pictată peste coloanele 1584..4656 și rândurile 560..1328 ale câmpiei, pe un cer de o singură culoare. Aici:
# 1. din cele două pictări se ia fiecare loc de unde a ieșit mai bine (sunt suprapuse la 0,00 px);
# 2. cerul se scoate (diferența față de culoarea lui, netezită); la steaguri, din pictarea la mărimea ei, fiecare pixel de pe
#    contur e despărțit în pânză (sau lemn) și cer: altfel le rămânea pe margine o dungă deschisă, din cerul fâșiei;
# 3. fiecare lucru se duce spre culoarea câmpiei de la adâncimea lui (ceața depărtării): palisada mai mult, malul de aproape puțin;
# 4. în afara locurilor pictate rămâne câmpia, pixel cu pixel.
import functools, os
import numpy as np, cv2
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
PROIECT = os.path.normpath(os.path.join(AICI, '..', '..', '..'))
CAMPIE = os.path.join(PROIECT, 'Assets/Art/Fundaluri/Campie/Campie_Mijloc.png')
PPU, LAT, INALT = 68, 6240, 1328                 # câmpia: pixeli pe unitate, mărimea stratului
K = 1080 / 22 / PPU                              # un pixel al stratului, pe ecranul de 1920×1080 (camera_size 11)
C0, C1, R0, R1 = 1584, 4656, 560, 1328           # locul fâșiei pe strat
CHEIE = np.float32([188, 180, 184]) / 255        # cerul fâșiei
ORIZONT = 186                                    # pe ecran

# punctele de mai jos sunt fie pe ecran (E), fie pe fâșia de 3072×768 (F)
def fx(X): return LAT / 2 + (X - 960) / K - C0
def fy(Y): return INALT - (558.2 - Y) / K - R0
def E(*p): return [(fx(x), fy(y)) for x, y in p]
def mic(*p): return [(1880 + x / 2, 180 + y / 2) for x, y in p]                    # pe bucata mărită de la poartă
def tarus(*p): return [((2650 + x) * .75, (560 + y) * .75) for x, y in p]          # pe bucata mărită cu bariera ruptă

def trepte(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)

def masca(pts, moale=0.0):
    m = np.zeros((R1 - R0, C1 - C0), np.uint8)
    cv2.fillPoly(m, [np.round(np.float32(pts) * 16).astype(np.int32)], 255, cv2.LINE_AA, 4)
    m = m.astype(np.float32) / 255
    return cv2.GaussianBlur(m, (0, 0), moale) if moale else m

@functools.lru_cache(None)
def pictat(nume): return np.asarray(Image.open(os.path.join(AICI, 'generate', nume)).convert('RGB'), np.float32) / 255
def fasie(nume): return cv2.resize(pictat(nume), (C1 - C0, R1 - R0), interpolation=cv2.INTER_AREA)

def pune(jos, sus, m): return jos + (sus - jos) * m[..., None]

# copacii (F): locul fiecăruia, rândul unde i se termină coroana și cât de deasă o facem
COPACI = [((286, 146, 612, 314), 270, .8), ((986, 160, 1116, 290), 260, .8), ((2744, 160, 2940, 314), 284, .8), ((776, 116, 995, 302), 262, .55)]
POARTA = mic((688, 60), (1300, 60), (1300, 330), (1262, 352), (1180, 372), (1130, 382), (1000, 406), (968, 428), (962, 405),
             (890, 405), (886, 428), (862, 430), (757, 425), (738, 423), (733, 470), (733, 556), (700, 580), (688, 560))
MAL = [(2796, 300), (3080, 300), (3080, 780), (2796, 780), (2850, 520), (2880, 420), (2850, 380)]                          # F
CORT = mic((60, 505), (225, 235), (520, 235), (640, 415), (730, 610), (690, 660), (560, 650), (360, 652), (200, 625), (80, 600))
TARUSI = [((53, 31), (78, 43), (90, 57), (116, 83), (110, 98), (101, 98), (75, 70), (60, 47)),
          ((92, 25), (125, 50), (135, 64), (157, 92), (147, 114), (125, 84), (103, 50)),
          ((183, 12), (174, 42), (165, 57), (150, 78), (137, 60), (151, 40), (168, 23)),
          ((211, 43), (200, 71), (181, 100), (172, 116), (150, 150), (125, 180), (103, 178), (130, 135), (155, 95), (176, 71), (190, 55)),
          ((118, 82), (127, 92), (126, 106), (118, 120), (100, 145), (75, 175), (45, 175), (70, 145), (100, 107), (107, 92)),
          ((124, 96), (135, 99), (147, 113), (140, 130), (128, 136), (115, 121))]

def inchis(a, b):
    """bariera întreagă: prima pictare, cu interiorul palisadei, copacii și malul din a doua"""
    e = a.copy()
    e = pune(e, b, masca(POARTA, 1.6))
    for (x0, y0, x1, y1), _, _ in COPACI: e = pune(e, b, masca([(x0, y0), (x1, y0), (x1, y1), (x0, y1)], 4))
    return pune(e, b, masca(MAL, 10))

def rupt(a, b):
    """bariera ruptă: a doua pictare, cu cortul din prima; parii rupți stau în fața lui"""
    t = masca(CORT, 2.5); jos = np.zeros_like(t)
    for q in TARUSI: jos = np.maximum(jos, masca(tarus(*q), 0.7))
    y = np.arange(R1 - R0, dtype=np.float32)[:, None]
    t = t * (1 - trepte(y, 500, 508)) * (1 - jos)
    return pune(b, a, t)

def decupaj(e):
    """opacitatea și culoarea proprie deasupra orizontului, față de cerul fâșiei (netezit, cum l-a lăsat pictarea)"""
    oriz = int(fy(ORIZONT)) + 6
    lum = cv2.GaussianBlur(e @ np.float32([.3, .59, .11]), (0, 0), 1.0)
    panta = np.hypot(cv2.Sobel(lum, cv2.CV_32F, 1, 0), cv2.Sobel(lum, cv2.CV_32F, 0, 1))
    m = ((np.abs(e - CHEIE).max(-1) < 0.075) & (panta < 0.02)).astype(np.float32); m[oriz - 4:] = 0
    m = cv2.erode(m, np.ones((5, 5), np.uint8)); n = cv2.GaussianBlur(m, (0, 0), 28)
    cer = np.dstack([cv2.GaussianBlur(e[..., i] * m, (0, 0), 28) for i in range(3)])
    cer = np.where(n[..., None] > 1e-3, cer / np.maximum(n[..., None], 1e-3), CHEIE)
    a = trepte(np.sqrt(((e - cer) ** 2 * np.float32([.9, 1.2, .9])).sum(-1)), 0.035, 0.115)
    _, et, st, _ = cv2.connectedComponentsWithStats((a > .15).astype(np.uint8))
    praf = st[:, 4] < 40; praf[0] = False; a[praf[et]] = 0
    return a, np.clip((e - (1 - a[..., None]) * cer) / np.maximum(a[..., None], 0.12), 0, 1)

# (pe strat) steagurile și parii de lângă ele, până la capătul grinzii de la poartă, deasupra orizontului
STEAGURI = [[(3474, 650), (3608, 650), (3608, 816), (3480, 816), (3480, 745), (3474, 735)],
            [(3950, 640), (4140, 640), (4140, 807), (4090, 807), (4088, 816), (3974, 816), (3972, 807), (3918, 807), (3918, 796), (3934, 794), (3935, 786), (3950, 786)]]

def desparte(p, raza=7):
    """fiecare pixel de pe contur, despărțit în ce e plin și cerul din spate. Culoarea lui plină e a vecinului care, amestecat
    cu cerul, îi seamănă cel mai bine. Se deschid și rupturile pânzei. Întoarce opacitatea și culoarea proprie."""
    G = np.float32([.299, .587, .114]); L = p @ G; cald = p[..., 0] - p[..., 2]; h, w = L.shape              # cerul e cenușiu; pânza și lemnul, calde
    med = np.dstack([cv2.medianBlur((p[..., i] * 255).astype(np.uint8), 11) for i in range(3)]).astype(np.float32) / 255
    panza = med[..., 0] - med[..., 1] > 1.6 * (med[..., 1] - med[..., 2] + .02)
    cer = (cald < .07) & (L > .55); gauri = panza & (cald < .26) & (cald < .42 * p[..., 0]) & (L > med @ G + .08)
    ales = cv2.dilate((cer | gauri | ((cald < .17) & (L > .44))).astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5))) > 0
    def medie(sg):
        n = cv2.GaussianBlur(cer.astype(np.float32), (0, 0), sg)[..., None]; return cv2.GaussianBlur(p * cer[..., None], (0, 0), sg) / np.maximum(n, 1e-4), n
    b, n = medie(2.5); t = np.clip(n / .02, 0, 1); b = b * t + medie(20)[0] * (1 - t); d = p - b              # cerul de lângă fiecare pixel
    def vecini():
        for dy in range(-raza, raza + 1):
            for dx in range(-raza, raza + 1):
                if dx * dx + dy * dy > raza * raza: continue
                M = np.float32([[1, 0, dx], [0, 1, dy]]); F, plin = (cv2.warpAffine(x, M, (w, h), flags=cv2.INTER_NEAREST) for x in (p, (~ales).astype(np.float32)))
                f = F - b; a = np.clip((d * f).sum(-1) / np.maximum((f * f).sum(-1), 1e-4), 0, 1)
                yield F, plin, a, ((d - a[..., None] * f) ** 2).sum(-1) + 2e-5 * (dx * dx + dy * dy)
    bun = np.full((h, w), 9, np.float32)
    for _, plin, _, r in vecini(): bun = np.where(plin > 0, np.minimum(bun, r), bun)
    s, sa, sf = np.zeros((h, w), np.float32), np.zeros((h, w), np.float32), np.zeros_like(p)
    for F, plin, a, r in vecini(): g = plin * np.exp(-np.maximum(r - bun, 0) / .0018); s += g; sa += g * a; sf += F * g[..., None]
    a = np.where(cer, 0, sa / np.maximum(s, 1e-6)); F = sf / np.maximum(s, 1e-6)[..., None]
    curat = np.clip((p - (1 - a[..., None]) * b) / np.maximum(a[..., None], .05), F - .08, F + .08); t = np.clip((a - .35) / .4, 0, 1)[..., None]
    a = np.where(ales, a, 1).astype(np.float32); c = np.where(ales[..., None], F * (1 - t) + curat * t, p).astype(np.float32)
    gol = a < .02; o = c * a[..., None]                                 # culoarea trece și dincolo de contur: estomparea din ceata() nu mai aduce cerul înapoi
    for sg in (1, 2.5, 6):
        n = cv2.GaussianBlur(a, (0, 0), sg)[..., None]; e = gol & (n[..., 0] > 1e-3); c = np.where(e[..., None], cv2.GaussianBlur(o, (0, 0), sg) / np.maximum(n, 1e-4), c); gol &= ~e
    return a, c

def steaguri(a, c):
    """steagurile, tăiate din nou din pictările neatinse (de 4/3 ori mai mari decât stratul), apoi aduse la mărimea lui"""
    e = pictat('pod_1_inchis.png'); e = pune(e, pictat('pod_2_rupt.png'), cv2.resize(masca(POARTA, 1.6), e.shape[1::-1]))
    for q in STEAGURI:
        q = [(x - C0, y - R0) for x, y in q]; xs, ys = zip(*q); x0, y0, x1, y1 = (v // 3 * 3 for v in (min(xs) - 12, min(ys) - 12, max(xs) + 14, max(ys) + 14))
        mic = lambda v: cv2.resize(v, (x1 - x0, y1 - y0), interpolation=cv2.INTER_AREA); op, cul = desparte(e[y0 * 4 // 3:y1 * 4 // 3, x0 * 4 // 3:x1 * 4 // 3])
        al = mic(op); cul = np.where(al[..., None] > .02, mic(cul * op[..., None]) / np.maximum(al[..., None], .02), mic(cul))
        s = (slice(y0, y1), slice(x0, x1)); m = masca(q, .7)[s]; nou, vechi = (al * m)[..., None], (a[s] * (1 - m))[..., None]; an = nou + vechi
        c[s] = np.where(an > 1e-3, (cul * nou + c[s] * vechi) / np.maximum(an, 1e-3), pune(c[s], cul, m)); a[s] = an[..., 0]

def coroane(e, a, c, jos):
    """copacii: frunzele se deosebesc de fundal după cât sunt mai închise și mai calde, iar golurile dintre ele se umplu
    cu umbra coroanei; altfel, cerul fâșiei rămâne între frunze ca niște pete deschise"""
    oriz = int(fy(ORIZONT)); n = np.float32([.22, .45, .865])
    for (x0, y0, x1, y1), gata, dens in COPACI:
        p = e[y0:y1, x0:x1]; h = y1 - y0; y = np.arange(y0, y1, dtype=np.float32)[:, None]
        cer = np.median(e[y0 - 40:y0, x0:x1].reshape(-1, 3), 0); camp = np.median(np.concatenate([p[:, :4], p[:, -4:]], 1), 1)
        spate = cv2.GaussianBlur(np.where((np.arange(y0, y1) < oriz - 5)[:, None, None], cer, camp[:, None]).repeat(x1 - x0, 1).astype(np.float32), (1, 3), 0)
        f = np.clip(((spate - p) * n).sum(-1), 0, None)
        f = np.clip((f - .03) / (.20 + .18 * (1 - trepte(y, oriz - 2, oriz + 3))), 0, 1) * (1 - trepte(p[..., 2] - p[..., 0], -.02, .06))
        corp = cv2.morphologyEx((f > .4).astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5)))         # nu și linia orizontului
        f = f * cv2.GaussianBlur(cv2.dilate(corp, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (13, 13))).astype(np.float32), (0, 0), 1.5)
        cul = np.clip((p - (1 - f[..., None]) * spate) / np.maximum(f[..., None], .12), 0, 1)
        plin = trepte(f, .45, .9); g = cv2.GaussianBlur(plin, (0, 0), 5)[..., None]
        medie = cv2.GaussianBlur(cul * plin[..., None], (0, 0), 5) / np.maximum(g, 1e-3)                    # culoarea coroanei din jur
        m = (f > .4).astype(np.uint8); k, et, st, _ = cv2.connectedComponentsWithStats(m); m = np.isin(et, [i for i in range(1, k) if st[i, 4] > 60]).astype(np.uint8)
        m = cv2.erode(cv2.morphologyEx(m, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (9, 9))), np.ones((2, 2), np.uint8))
        umbra = cv2.GaussianBlur(m.astype(np.float32), (0, 0), 1.4) * dens * (1 - f)
        s = trepte(f, .5, .95)[..., None]; cul = cul * s + medie * (1 - s)
        t = f + umbra; cul = (cul * f[..., None] + medie * .8 * umbra[..., None]) / np.maximum(t[..., None], 1e-3)
        sus = (1 - trepte(y, gata - 8, gata + 3)) * masca([(x0 + 3, y0), (x1 - 3, y0), (x1 - 3, y1 + 9), (x0 + 3, y1 + 9)], 1.5)[y0:y1, x0:x1]
        j = jos[y0:y1, :1]; plina = cul * t[..., None] + spate * (1 - t[..., None])                       # sub orizont, stratul e plin
        cul = (cul * (t * (1 - j))[..., None] + plina * j[..., None]) / np.maximum(t * (1 - j) + j, 1e-3)[..., None]; t = t * (1 - j) + j
        a[y0:y1, x0:x1] = a[y0:y1, x0:x1] * (1 - sus) + t * sus
        c[y0:y1, x0:x1] = c[y0:y1, x0:x1] * (1 - sus[..., None]) + cul * sus[..., None]

def ceata(e, campie, palisada=0.42, pod=0.36, mal=0.18, dincolo=0.36, copaci=0.30):
    """ceața depărtării: cât se duce fiecare spre culoarea câmpiei de la adâncimea lui"""
    X, Y = np.meshgrid(((np.arange(C0, C1) - LAT / 2) * K + 960).astype(np.float32), (558.2 - (INALT - np.arange(R0, R1)) * K).astype(np.float32))
    z = (trepte(X, 1636, 1656) * trepte(Y, 215, 240) * 0.6)[..., None]                                # podul, stâncile și râul: linii mai moi,
    e = e * (1 - z * 0.08 * trepte((e @ np.float32([.299, .587, .114]))[..., None], .52, .80))        # spuma mai puțin albă,
    e = e * (1 - z) + cv2.GaussianBlur(e, (0, 0), 1.2) * z                                            # ca să stea la fel de departe ca palisada
    rand = cv2.GaussianBlur(np.median(campie[:, :1500], axis=1).astype(np.float32), (1, 61), 0)       # culoarea câmpiei, rând cu rând
    la = lambda y: rand[int(np.clip(fy(y), 0, R1 - R0 - 1))]
    dep = (1 - trepte(Y, 350, 372)) * (1 - trepte(X, 1540, 1580))                                     # palisada, poarta, cortul
    h = dep * palisada + (1 - dep) * (pod + (mal - pod) * trepte(Y, 405, 470))
    d = trepte(X, 1700, 1740) * (1 - trepte(Y, 262, 300)); h = h * (1 - d) + dincolo * d              # malul celălalt
    h = h * (1 - .6 * trepte(Y, 318, 334) * (1 - trepte(X, 975, 1090)))                               # iarba de la colț, lângă tufa câmpiei
    s = 1 - trepte(X, 900, 940); h = h * (1 - s) + copaci * s                                         # copacii din stânga
    cul = np.stack([np.interp(np.clip(Y, 200, 470), np.arange(200, 471), [la(y)[i] for y in range(200, 471)]) for i in range(3)], -1).astype(np.float32)
    sus = np.float32(la(300)) * .55 + np.float32([.735, .62, .475]) * .45                             # și puțin din zarea din spate
    w = np.maximum(dep, s)[..., None]; cul = sus * w + cul * (1 - w)
    moale = cv2.GaussianBlur(e, (0, 0), 0.9); f = e * (1 - w) + moale * w                             # ce e departe, și mai puțin ascuțit
    return f * (1 - h[..., None]) + cul * h[..., None]

LOC = E((972, -5), (972, 345), (1060, 382), (1240, 415), (1290, 470), (1300, 600), (2052, 600), (2052, -5))

def strat(e, baza, curat=True):
    """stratul întreg; curat=False: steagurile tăiate ca prima dată, cu dunga lor deschisă (pentru planșa „înainte și acum”)"""
    tot = baza.copy(); f = tot[R0:R1, C0:C1]
    campie = f[..., :3] * f[..., 3:4] + CHEIE * (1 - f[..., 3:4])
    a, c = decupaj(e)
    if curat: steaguri(a, c)
    y = 558.2 - (INALT - np.arange(R0, R1)) * K; jos = trepte(y, 184, 191)[:, None].astype(np.float32)   # sub orizont stratul e plin
    q = a * (1 - jos); c = (c * q[..., None] + e * jos[..., None]) / np.maximum(q + jos, 1e-3)[..., None]; a = np.maximum(a, q + jos)
    coroane(e, a, c, jos)
    m = masca(LOC, 10)
    for (x0, y0, x1, y1), _, _ in COPACI: m = np.maximum(m, masca([(x0, y0), (x1, y0), (x1, y1), (x0, y1)], 4))
    # dincolo de marginea ecranului de 16:9 fâșia se pierde treptat în câmpie (se vede doar pe un ecran mai lat)
    m = m * (1 - trepte((np.arange(C0, C1) - LAT / 2) * K + 960, 1966, 2050))[None].astype(np.float32)
    c = ceata(c, campie)
    # deasupra orizontului, fâșia ia locul câmpiei; la linia lui stă peste ea, ca orizontul să rămână drept
    w = trepte(y, 180, 183)[:, None].astype(np.float32); an = a * m; av = f[..., 3] * ((1 - m) * (1 - w) + (1 - an) * w); at = an + av
    f[..., :3] = np.where(at[..., None] > 1e-4, (c * an[..., None] + f[..., :3] * av[..., None]) / np.maximum(at[..., None], 1e-4), f[..., :3])
    f[..., 3] = at
    return tot

def salveaza(w, nume):
    Image.fromarray((np.clip(w, 0, 1) * 255 + .5).astype(np.uint8), 'RGBA').save(os.path.join(AICI, nume), optimize=True); print(nume, w.shape[1], 'x', w.shape[0])

if __name__ == '__main__':
    baza = np.asarray(Image.open(CAMPIE).convert('RGBA'), np.float32) / 255
    a, b = fasie('pod_1_inchis.png'), fasie('pod_2_rupt.png')
    e1 = inchis(a, b)
    r = rupt(a, b)
    # tot ce nu ține de barieră e același în amândouă: din a doua se ia doar locul barierei și drumul
    loc = masca([(2010, 418), (2130, 395), (2246, 395), (2252, 330), (2560, 330), (2560, 640), (1990, 640), (1990, 500)], 4)
    e2 = pune(e1, r, loc)
    salveaza(strat(e1, baza), 'pod_3_mijloc.png'); salveaza(strat(e2, baza), 'pod_3_mijloc_bariera_rupta.png')
