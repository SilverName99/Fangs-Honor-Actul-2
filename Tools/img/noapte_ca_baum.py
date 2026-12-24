"""Face noaptea unei imagini de zi noi fără nicio generare, cu culorile învățate dintr-o pereche zi–noapte a Baumului
din Actul 1 (de pildă zona tavernei): noaptea iese exact peste zi, albastru-închis, cu aceleași obiecte, cu geamurile
și felinarele stinse și cu stele pe cer. E „întâi din unealtă” din planul sătucului (_teste/revizie/date/
satuc_plan.md, M2, M4, M16). Varianta cu geamurile aprinse se face după aceea, cu noapte_luminata.py.

    python Tools/img/noapte_ca_baum.py zi.png noapte.png --reteta han_noapte.txt --verifica v.jpg
    python Tools/img/noapte_ca_baum.py zi.png noapte.png --pereche taverna_zi.png taverna_noapte.png
    python Tools/img/noapte_ca_baum.py piesa.png piesa_noapte.png --pereche piesa_taverna.png piesa_taverna_noapte.png

Ziua are soare, noaptea Baumului nu: întâi se scoate soarele din imaginea de zi, apoi se recolorează. Pașii:
- cerul: albastrul și norii legați de marginea de sus, până la linia dealurilor și a copacilor (un deal în ceață e
  albăstrui ca cerul, dar mai închis decât cerul de deasupra lui, deci rămâne deal). Un cer plumburiu, cu nori
  închiși sau tăiat de crengi, se trage de mână: --cer "<poligon>", jos chiar pe linia dealurilor, iar peste crengi și
  acoperiș cum vine (ele se scot singure). Un cer de apus nu merge;
- geamurile și felinarele aprinse ziua le găsește singură; --geam adaugă unul (o cutie sau un poligon, tras strâns pe
  sticlă), --nu-geam x0,y0,x1,y1 scoate ce a găsit greșit (spice, frunze galbene la soare). Se sting: mai închise decât zidul, reci, cu zăbrelele abia
  văzute; dispare și lumina lor de pe zidul din jur;
- --neteda "<poligon>[@pană[,rest]]", pentru fiecare loc dintr-un singur material pe care soarele îl împarte în două (un
  acoperiș cu un versant la soare, o curte cu umbra casei pe ea, un horn, un colț de zid): lumina e adusă la fel peste
  tot, iar umbrele aruncate dispar. „pană” e lățimea pe care se pierde marginea deschisă (o curte care merge mai
  departe), „rest” cât rămâne din lumina largă, fără margini (0,6: curtea e puțin mai închisă lângă zid);
- --egal "<poligon> ~ <poligon model>": un perete bătut de soare e adus la lumina altuia, din umbră;
- --petic "<linie>|<lățime>|dx,dy" acoperă o umbră subțire cu pământul de la distanța dx,dy; --linie "<linie>|<lățime>"
  șterge dunga rămasă de-a lungul marginii unei umbre;
- ce rămâne luminat tare de soare (o balustradă, muchia unui stâlp) e potolit, ca să nu lucească noaptea ca metalul
  (--luciri, cât poate ieși o muchie din jurul ei; --lemn, de la ce lumină în sus se potolește lemnul);
- culorile vin dintr-un tabel învățat de pe pământul perechii (cerul ei e lăsat deoparte), iar împărțirea între
  întunecat și luminos e cea din mijlocul perechii (casa și curtea);
- --contrast (1): rosturile și muchiile primesc contrastul mărunt al nopții din pereche (0 = deloc);
- --departe "<poligon>": dealurile și copacii din zare devin siluete închise pe cer, în tonul câmpului (poligonul merge
  pe lângă casă și se oprește, jos, pe câmp);
- cerul ia culoarea și tonurile cerului de noapte al perechii și primește --stele stele (0 = fără), niciuna lângă
  dealuri; --luna x,y,r pune o lună (ține-o în cer liber, nu sub butoanele de sus);
- la sfârșit, imaginea e adusă la luminozitatea și la roșu/albastru ale nopții din pereche (sau la --lumina, --rb).

Rețeta unei nopți (--reteta) e un fișier text de lângă imagine, cu câte o opțiune pe rând, fără „--”: „neteda=…”,
„geam=…”, „pereche=<zi>|<noapte>”; rândurile care încep cu # sunt note. Căile sunt față de rădăcina proiectului. Așa
noaptea se poate face oricând din nou la fel.

Un poligon e „x,y x,y x,y”; „+” adaugă altul, „;” scoate din el. Punctele sunt în pixeli la 1920×1080 pentru o zonă și
în pixelii ei pentru o imagine cu fundal străveziu (o piesă, un om), care își păstrează forma întocmai. Perechea
trebuie să fie aceeași imagine, zi și noapte; piesele Actului 1, care nu au același cadru ziua și noaptea, sunt
suprapuse întâi cu aliniaza.py, de la sine. --verifica scrie ziua cu tot ce a găsit: cerul (mov), geamurile (albastru-deschis), locurile netezite
(verde), zarea (galben), liniile (portocaliu). --textura scrie ziua fără soare, pe care cade lumina în
noapte_luminata.py.

Cifrele de la sfârșit (Tools/img/masoara_baum.py) nu prind petele, muchiile arse și umbrele rămase: privește fiecare
noapte și luminată de două ori, la 1:1, lângă perechea ei. Exemplul întreg, cu poligoane: Surse/Satuc/nou/README.md.
"""
import argparse
import os
import subprocess
import sys
import tempfile

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masoara_baum as mb  # noqa: E402

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])
N = 24                                              # bins of the colour table, per channel
RECE = np.float32([0.80, 0.90, 1.12])               # the cold tint of unlit glass at night
CADRU = [1920.0, 1080.0]                            # what the polygons are drawn on (a cut-out: its own pixels)


def incarca(cale, marime=None):
    im = Image.open(cale).convert('RGBA')
    if marime:
        im = im.resize(marime, Image.LANCZOS)
    return np.asarray(im, np.float32) / 255


def perechea(cale_zi, cale_noapte):
    """The pair's day and night, one over the other. Act 1's night pieces are not framed like the day ones, so a
    cut-out night is first laid over its day with aliniaza.py."""
    zi = incarca(cale_zi)
    if (zi[..., 3] > 0.9).mean() > 0.995:
        return incarca(cale_zi, (960, 540)), incarca(cale_noapte, (960, 540))
    with tempfile.TemporaryDirectory() as dosar:
        peste = os.path.join(dosar, 'noapte.png')
        subprocess.run([sys.executable, '-I', '-X', 'utf8', os.path.join(os.path.dirname(os.path.abspath(__file__)),
                        'aliniaza.py'), cale_zi, cale_noapte, peste], check=True)
        return incarca(cale_zi, (960, 540)), incarca(peste, (960, 540))


def disc(r):
    r = max(1, int(round(r)))
    return cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))


def impar(v):
    v = max(3, int(round(v)))
    return v if v % 2 else v + 1


def culori(rgb):
    """Hue (degrees), saturation and value of an RGB picture (0..1)."""
    mx, mn = rgb.max(-1), rgb.min(-1)
    d = mx - mn
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    h = np.zeros_like(mx)
    m = d > 1e-5
    rc = m & (mx == r)
    gc = m & ~rc & (mx == g)
    bc = m & ~rc & ~gc
    h[rc] = ((g - b)[rc] / d[rc]) % 6
    h[gc] = (b - r)[gc] / d[gc] + 2
    h[bc] = (r - g)[bc] / d[bc] + 4
    return h * 60, d / np.maximum(mx, 1e-3), mx


# ---------------------------------------------------------------- the colour table learnt from Baum's pair

def neted3(a, sigma=1.0):
    """Gaussian smoothing of a table along its first three axes."""
    r = int(3 * sigma + 0.5)
    k = np.exp(-0.5 * (np.arange(-r, r + 1) / sigma) ** 2).astype(np.float64)
    k /= k.sum()
    for axa in range(3):
        a = np.apply_along_axis(lambda v: np.convolve(v, k, mode='same'), axa, a)
    return a


def invata(zi, noapte, vizibil):
    """The day→night colour table from an aligned pair (RGB, 0..1): N×N×N×3."""
    z, n = zi[vizibil].astype(np.float64), noapte[vizibil].astype(np.float64)
    idx = np.clip((z * (N - 1) + 0.5).astype(np.int64), 0, N - 1)
    plat = (idx[:, 0] * N + idx[:, 1]) * N + idx[:, 2]
    suma = np.zeros((N ** 3, 3))
    for c in range(3):
        suma[:, c] = np.bincount(plat, weights=n[:, c], minlength=N ** 3)
    cate = np.bincount(plat, minlength=N ** 3).astype(np.float64)
    suma, cate = neted3(suma.reshape(N, N, N, 3)), neted3(cate.reshape(N, N, N))
    # colours the pair does not have: a straight fit over the whole picture
    A, *_ = np.linalg.lstsq(np.c_[z, np.ones(len(z))], n, rcond=None)
    g = np.linspace(0, 1, N)
    grila = np.stack(np.meshgrid(g, g, g, indexing='ij'), -1)
    liniar = np.clip(grila @ A[:3] + A[3], 0, 1)
    incredere = (cate / (cate + 3.0))[..., None]
    tabel = suma / np.maximum(cate, 1e-9)[..., None]
    return (incredere * tabel + (1 - incredere) * liniar).astype(np.float32)


def aplica(tabel, rgb):
    """Trilinear look-up."""
    p = np.clip(rgb, 0, 1) * (N - 1)
    i0 = np.clip(np.floor(p).astype(np.int32), 0, N - 2)
    f = p - i0
    out = np.zeros_like(rgb)
    for dr in (0, 1):
        for dg in (0, 1):
            for db in (0, 1):
                w = (f[..., 0] if dr else 1 - f[..., 0]) * (f[..., 1] if dg else 1 - f[..., 1]) * \
                    (f[..., 2] if db else 1 - f[..., 2])
                out += tabel[i0[..., 0] + dr, i0[..., 1] + dg, i0[..., 2] + db] * w[..., None]
    return out


# ---------------------------------------------------------------- the sky

def legat_de_sus(m):
    n, eti, stat, _ = cv2.connectedComponentsWithStats(m.astype(np.uint8), connectivity=4)
    bune = [i for i in range(1, n) if stat[i, cv2.CC_STAT_TOP] == 0]
    return np.isin(eti, bune)


def cerul(rgb, pana=0.6, toleranta=0.085, spune=None):
    """The sky of a day picture: blue and white-cloud pixels joined to the top edge, no darker than the sky's own
    brightness on their row. A hazy hill has the sky's hue but is darker than the sky above it: the row test keeps it
    out. Returns the whole sky and its clear (blue) part."""
    h, w = rgb.shape[:2]
    k = h / 1080.0
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx, mn = rgb.max(-1), rgb.min(-1)
    sat = (mx - mn) / np.maximum(mx, 1e-3)
    lum = cv2.GaussianBlur(rgb @ GRI, (0, 0), 1.0 * k)
    albastru = (b > r * 1.02) & (b > g * 0.98) & (mx > 0.3)
    cand = (albastru | ((mx > 0.62) & (sat < 0.22))).astype(np.uint8)
    cand[int(h * pana):] = 0
    cand = cv2.morphologyEx(cand, cv2.MORPH_OPEN, np.ones((3, 3), np.uint8)).astype(bool)
    cer0 = legat_de_sus(cand)
    if cer0.mean() < 0.002:
        return np.zeros((h, w), bool), np.zeros((h, w), bool)
    # the sky's own brightness, row by row; on the way down it may not fall quickly (the horizon is its lightest part)
    nivel = np.full(h, np.nan, np.float32)
    for y in range(h):
        v = lum[y][cer0[y]]
        if len(v) > 0.02 * w:
            nivel[y] = np.percentile(v, 60)
    ys = np.nonzero(~np.isnan(nivel))[0]
    nivel = np.interp(np.arange(h), ys, nivel[ys]).astype(np.float32)
    nivel = cv2.GaussianBlur(nivel.reshape(-1, 1), (0, 0), 6 * k).ravel()
    for y in range(1, h):
        nivel[y] = max(nivel[y], nivel[y - 1] - 0.0004 / k)
    cer = legat_de_sus(cer0 & (lum >= (nivel - toleranta)[:, None]))
    if spune and cer.sum() < 0.72 * cer0.sum():
        spune('ATENȚIE: cerul pare găsit doar pe jumătate (cer plumburiu, cu nori închiși sau tăiat de crengi): '
              'privește --verifica și, dacă e așa, trage-l cu --cer')
    cer = legat_de_sus(cv2.morphologyEx(cer.astype(np.uint8), cv2.MORPH_OPEN, np.ones((5, 5), np.uint8)))
    # what the sky closes in and has the sky's colours (the grey belly of a cloud) is sky too
    n, eti, stat, _ = cv2.connectedComponentsWithStats((~cer).astype(np.uint8), connectivity=4)
    for i in range(1, n):
        if stat[i, cv2.CC_STAT_TOP] + stat[i, cv2.CC_STAT_HEIGHT] >= h:
            continue                                    # the land: it reaches the bottom edge
        bucata = eti == i
        if cand[bucata].mean() > 0.7:
            cer |= bucata
    return cer, cer & albastru


def cerul_din(rgb, m):
    """The sky inside a polygon drawn by hand down to the line of the hills: what is not dark (branches, a roof) and
    not strongly coloured (leaves). The polygon may run over trees and roofs."""
    lum = rgb @ GRI
    r, b = rgb[..., 0], rgb[..., 2]
    _, sat, _ = culori(rgb)
    v = np.clip(lum[m] * 255, 0, 255).astype(np.uint8)
    prag = min(cv2.threshold(v.reshape(-1, 1), 0, 255, cv2.THRESH_BINARY + cv2.THRESH_OTSU)[0] / 255,
               0.75 * float(np.median(lum[m])))
    cer = m & (lum > prag) & ((sat < 0.35) | (b > r))
    cer = cv2.morphologyEx(cer.astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 3), np.uint8)).astype(bool)
    return cer, cer & (b > r * 1.02)


# ---------------------------------------------------------------- lit glass in the day picture

def emitatori(rgb, vizibil, k):
    """The glass that glows in the day picture (lit windows, lantern panes): amber, very saturated and bright at its
    core. The wall lit by a lantern is amber too, but paler, and it must stay a wall: so only the cores are looked
    for, and each is widened to its pane, row by row and column by column, until the frame. Returns a mask with the
    lattice filled in."""
    nuanta, sat, mx = culori(rgb)
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    h, w = mx.shape
    samanta = vizibil & (sat > 0.70) & (mx > 0.86) & (nuanta > 22) & (nuanta < 52)
    samanta = cv2.morphologyEx(samanta.astype(np.uint8), cv2.MORPH_OPEN, np.ones((2, 2), np.uint8)).astype(bool)
    fierbinte = vizibil & (mx > 0.95) & (r >= g * 0.97) & (g >= b)       # the white heart of a lantern
    samanta |= fierbinte & cv2.dilate(samanta.astype(np.uint8), disc(6 * k)).astype(bool)
    sticla = vizibil & (sat > 0.70) & (mx > 0.32) & (nuanta > 14) & (nuanta < 52)      # glass, its dim parts too
    slab = vizibil & (sat > 0.50) & (mx > 0.16) & (nuanta > 12) & (nuanta < 52)
    alb = fierbinte & (sat < 0.40)
    e = cv2.morphologyEx(samanta.astype(np.uint8), cv2.MORPH_CLOSE, disc(4 * k))
    n, eti, stat, _ = cv2.connectedComponentsWithStats(e, connectivity=8)
    out = np.zeros((h, w), np.uint8)
    for i in range(1, n):
        x0, y0, ww, hh, arie = stat[i]
        if arie < 24 * k * k or arie / float(ww * hh) < 0.35:
            continue                                     # shapeless scatter (sunlit leaves) is not a window
        x1, y1 = x0 + ww, y0 + hh
        eu = eti[y0:y1, x0:x1] == i
        if alb[y0:y1, x0:x1][eu].sum() >= 6 * k * k:
            # a lantern (a white-hot heart): the wall behind it is lit as amber as its glass, so it is not widened
            out[y0:y1, x0:x1] |= cv2.dilate(eu.astype(np.uint8), disc(2 * k))
            continue
        # a window: the box of the core, widened row by row while the next row is glass, up to the frame
        lim_x, lim_y = int(0.6 * ww + 4 * k), int(0.6 * hh + 4 * k)
        a0, b0, a1, b1 = x0, y0, x1, y1
        for _ in range(int(round(40 * k))):
            crescut = False
            if y0 > 0 and b0 - y0 < lim_y and sticla[y0 - 1, x0:x1].mean() > 0.35:
                y0 -= 1; crescut = True
            if y1 < h and y1 - b1 < lim_y and sticla[y1, x0:x1].mean() > 0.35:
                y1 += 1; crescut = True
            if x0 > 0 and a0 - x0 < lim_x and sticla[y0:y1, x0 - 1].mean() > 0.35:
                x0 -= 1; crescut = True
            if x1 < w and x1 - a1 < lim_x and sticla[y0:y1, x1].mean() > 0.35:
                x1 += 1; crescut = True
            if not crescut:
                break
        bucata = cv2.morphologyEx(slab[y0:y1, x0:x1].astype(np.uint8), cv2.MORPH_CLOSE, disc(3 * k))
        cnt, _ = cv2.findContours(bucata, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
        if not cnt:
            continue
        plin = np.zeros_like(bucata)
        cv2.drawContours(plin, [max(cnt, key=cv2.contourArea)], -1, 1, -1)
        out[y0:y1, x0:x1] |= plin
    return out.astype(bool)


# ---------------------------------------------------------------- relighting the day picture

def masca_poligoane(text, w, h):
    """'x,y x,y x,y + x,y x,y x,y ; x,y x,y x,y': polygons joined by '+', minus those after ';'. 'x0,y0,x1,y1' is a
    box."""
    sx, sy = w / CADRU[0], h / CADRU[1]

    def umple(bucata, cu):
        pts = [[float(v) for v in p.split(',')] for p in bucata.split()]
        if len(pts) == 1 and len(pts[0]) == 4:
            x0, y0, x1, y1 = pts[0]
            m[int(round(y0 * sy)):int(round(y1 * sy)), int(round(x0 * sx)):int(round(x1 * sx))] = cu
            return
        if len(pts) < 3:
            raise SystemExit(f'un poligon are cel puțin trei puncte: „{bucata.strip()}”')
        cv2.fillPoly(m, [np.array([[x * sx, y * sy] for x, y in pts]).round().astype(np.int32)], cu)

    m = np.zeros((h, w), np.uint8)
    parti = text.split(';')
    for bucata in parti[0].split('+'):
        umple(bucata, 1)
    for bucata in parti[1:]:
        umple(bucata, 0)
    return m.astype(bool)


def linia(text, w, h):
    """'x,y x,y x,y' as points of the picture."""
    return np.array([[float(v) for v in p.split(',')] for p in text.split()]) * [w / CADRU[0], h / CADRU[1]]


def neteda(rgb, m, k, contrast=0.6, fete=0.5, pana=0.0, rest=0.0, unde=None, spune=None):
    """Even light over a region of one material (a roof with a sunlit slope, a shaded one and a cast shadow; a yard
    with the shadow of the house on it). The material is what has the region's main hue; its large-scale light, found
    with a wide median so that the edge of a shadow stays sharp and the shingles do not count, is brought to one
    level, and the fine contrast is evened too. What else lies in the region (moss, a tuft of grass, a stone) gets
    the gain of the material around it, as light would give it."""
    ys, xs = np.nonzero(m)
    if len(xs) == 0:
        return rgb
    h, w = m.shape
    mg = int(40 * k + pana)
    y0, y1, x0, x1 = max(0, ys.min() - mg), min(h, ys.max() + mg + 1), max(0, xs.min() - mg), min(w, xs.max() + mg + 1)
    sub, ms = rgb[y0:y1, x0:x1], m[y0:y1, x0:x1]
    nuanta, sat, _ = culori(sub)
    hist = np.bincount((nuanta[ms] / 5).astype(int) % 72, weights=sat[ms], minlength=72)
    hist = np.convolve(np.r_[hist[-2:], hist, hist[:2]], np.ones(5), mode='valid')
    centru = hist.argmax() * 5 + 2.5
    materie = ms & (np.abs((nuanta - centru + 180) % 360 - 180) < 9) & (sat > 0.08)
    if materie.sum() < 0.45 * ms.sum():
        materie = ms
    lg = np.log(np.maximum(sub, 1 / 255.0))
    # where the material is not, its nearest pixel counts: the border and the foreign things do not pull the median
    _, eti = cv2.distanceTransformWithLabels((~materie).astype(np.uint8), cv2.DIST_L2, 3,
                                             labelType=cv2.DIST_LABEL_PIXEL)
    iy, ix = np.nonzero(materie)
    harta = np.zeros(eti.max() + 1, np.int64)
    harta[eti[iy, ix]] = np.arange(len(iy))
    apropiat = harta[eti]
    lgu = lg[iy[apropiat], ix[apropiat]]
    JOS = float(np.log(1 / 255.0))
    q = np.clip((lgu - JOS) / -JOS * 255 + 0.5, 0, 255).astype(np.uint8)
    lat = impar(25 * k)
    lf = np.stack([cv2.medianBlur(np.ascontiguousarray(q[..., c]), lat) for c in range(3)], -1).astype(np.float32)
    lf = cv2.GaussianBlur(lf / 255 * -JOS + JOS, (0, 0), 2.0 * k)
    lum_lf = lf @ GRI
    tinta = float(np.percentile(lum_lf[materie], 75))             # towards its lit part: what faces the sky is light
    if rest > 0:
        # part of the wide light stays, blurred: no edge of a shadow is left, but a yard is still a little darker by
        # the wall than out in the open, as under any night sky
        p = ms.astype(np.float32)
        larg_l = cv2.GaussianBlur(lum_lf * p, (0, 0), 90 * k) / np.maximum(cv2.GaussianBlur(p, (0, 0), 90 * k), 1e-3)
        tinta = tinta + rest * (np.minimum(larg_l, tinta) - tinta)
    # the light is evened fully, the tint half way (a shadow is bluer than the sun beside it)
    crom = lf - lum_lf[..., None]
    crom_t = np.median(crom[materie], 0)
    castig = (tinta - lum_lf)[..., None] + 0.5 * (crom_t - crom)
    mare_castig = tinta - lum_lf
    if fete > 0:
        # shingle by shingle, stone by stone: the faces come nearer to one tone (a sunlit face is no paler than
        # the one beside it), the gaps and the rims between them stay
        q2 = np.clip(((lgu @ GRI) + (tinta - lum_lf) - JOS) / -JOS * 255 + 0.5, 0, 255).astype(np.uint8)
        fata = cv2.GaussianBlur(cv2.medianBlur(q2, impar(9 * k)).astype(np.float32) / 255 * -JOS + JOS, (0, 0), 1.0 * k)
        castig = castig + (fete * (tinta - fata))[..., None]
        lum_lf = lum_lf - fete * (tinta - fata)                    # what the fine contrast is measured against
    if contrast > 0:
        fin = (lgu @ GRI) - lum_lf
        local = np.sqrt(cv2.GaussianBlur(fin * fin, (0, 0), 18 * k) + 1e-6)
        tel = float(np.median(local[materie]))
        scara = np.clip((tel / local) ** contrast, 0.6, 1.6)
        castig = castig + ((lg @ GRI - lum_lf) * (scara - 1))[..., None]
    moale = cv2.GaussianBlur(ms.astype(np.float32), (0, 0), 1.2 * k)
    if pana > 0:
        # an open edge (the yard goes on past the region): the gain of the nearest point of the region, fading
        # out over `pana` pixels, so that no seam is left where the region was drawn to stop
        dist, eti2 = cv2.distanceTransformWithLabels((~ms).astype(np.uint8), cv2.DIST_L2, 3,
                                                     labelType=cv2.DIST_LABEL_PIXEL)
        jy, jx = np.nonzero(ms)
        harta2 = np.zeros(eti2.max() + 1, np.int64)
        harta2[eti2[jy, jx]] = np.arange(len(jy))
        ap2 = harta2[eti2]
        larg = cv2.GaussianBlur(mare_castig, (0, 0), 6 * k)            # only the light, not the grain
        t = np.clip(1 - dist / pana, 0, 1)
        afara = (t * t * (3 - 2 * t)) * (~ms)
        if unde is not None:
            afara = afara * unde[y0:y1, x0:x1]
        castig = castig * moale[..., None] + (larg[jy[ap2], jx[ap2]] * afara)[..., None] * (1 - moale[..., None])
        moale = np.ones_like(moale)
    # what comes out of a deep shade brings the model's grain with it: cleaned a little, by how much it was lifted
    lum_s = (lg @ GRI).astype(np.float32)
    curat = cv2.bilateralFilter(lum_s, -1, 0.22, 1.4 * k)
    ridicat = np.clip((mare_castig - 0.20) / 0.45, 0, 1) * ms
    castig = castig + ((curat - lum_s) * 0.85 * ridicat)[..., None]
    nou = lg @ GRI + (castig * moale[..., None]) @ GRI
    peste = np.maximum(nou - (np.maximum(tinta, lum_lf.min()) + 0.30), 0)       # pale stones, lifted with the shadow
    castig = castig - (0.65 * peste * ms)[..., None]
    out = rgb.copy()
    out[y0:y1, x0:x1] = np.clip(sub * np.exp(castig * moale[..., None]), 0, 1)
    if spune:
        spune(f'regiune netezită: nuanța materiei {centru:.0f}°, materia {materie.sum() / max(1, ms.sum()) * 100:.0f}% '
              f'din regiune, lumina mare între ×{np.exp(np.percentile(mare_castig[ms], 2)):.2f} și '
              f'×{np.exp(np.percentile(mare_castig[ms], 98)):.2f}')
    return out


def sterge_linia(rgb, text, unde, k):
    """'x,y x,y ... | latime' : along this line, `latime` px wide, the light and dark streaks as wide
    as the soft edge of a shadow (3 to 25 px) are rubbed out; the grain, finer, and the wide light stay."""
    h, w = unde.shape
    puncte, latime = text.split('|')
    latime = float(latime) * k
    pts = linia(puncte, w, h)
    m = np.zeros((h, w), np.uint8)
    cv2.polylines(m, [pts.round().astype(np.int32)], False, 1, max(1, int(round(latime))))
    m = cv2.GaussianBlur(m.astype(np.float32), (0, 0), latime / 5) * unde
    lg = np.log(np.maximum(rgb, 1 / 255.0)).astype(np.float32)
    p = unde.astype(np.float32) + 1e-4

    def neted(sigma):
        return cv2.GaussianBlur(lg * p[..., None], (0, 0), sigma) / cv2.GaussianBlur(p, (0, 0), sigma)[..., None]

    # the wide light is read along the ground, not across it: a flat ellipse
    larg = cv2.GaussianBlur(lg * p[..., None], (0, 0), sigmaX=60 * k, sigmaY=22 * k) / \
        cv2.GaussianBlur(p, (0, 0), sigmaX=60 * k, sigmaY=22 * k)[..., None]
    return np.clip(np.exp(lg - (neted(2.5 * k) - larg) * m[..., None] * 0.9), 0, 1)


def peticeste(rgb, text, unde, k):
    """'x,y x,y ... | latime | dx,dy' : along this line, `latime` px wide, the picture is covered with
    what lies at the offset dx,dy (the same kind of ground), brought to the light of the place, with soft sides."""
    h, w = unde.shape
    puncte, latime, muta = text.split('|')
    latime = float(latime) * k
    dx, dy = (int(round(float(v) * k)) for v in muta.split(','))
    pts = linia(puncte, w, h)
    m = np.zeros((h, w), np.uint8)
    cv2.polylines(m, [pts.round().astype(np.int32)], False, 1, max(1, int(round(latime))))
    m = cv2.GaussianBlur(m.astype(np.float32), (0, 0), latime / 6) * unde
    M = np.float32([[1, 0, -dx], [0, 1, -dy]])
    sursa = cv2.warpAffine(rgb, M, (w, h), flags=cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)
    # the light of the place, read beside the line, not on it
    lg, ls = np.log(np.maximum(rgb @ GRI, 1 / 255.0)), np.log(np.maximum(sursa @ GRI, 1 / 255.0))
    p = unde * (1 - np.clip(m * 1.5, 0, 1)) + 1e-4
    s = latime * 1.5
    aici = cv2.GaussianBlur((lg * p).astype(np.float32), (0, 0), s) / cv2.GaussianBlur(p.astype(np.float32), (0, 0), s)
    acolo = cv2.GaussianBlur(ls.astype(np.float32), (0, 0), s)
    sursa = np.clip(sursa * np.exp(aici - acolo)[..., None], 0, 1)
    return rgb * (1 - m[..., None]) + sursa * m[..., None]


def egal(rgb, ma, mb_, k, spune=None):
    """The light of region A brought to that of region B (the same kind of wall, one in the sun and one in the
    shade): one gain for the whole of A, colour by colour, measured on the lightest quarter of each (the plaster,
    not the beams)."""
    if not ma.any() or not mb_.any():
        return rgb
    moale = cv2.GaussianBlur(rgb, (0, 0), 2.0 * k)
    lum = moale @ GRI

    def ton(m):
        px, l = moale[m], lum[m]
        return np.log(np.maximum(np.median(px[l >= np.percentile(l, 75)], 0), 1 / 255.0))

    castig = ton(mb_) - ton(ma)
    pondere = cv2.GaussianBlur(ma.astype(np.float32), (0, 0), 1.5 * k)[..., None]
    if spune:
        spune(f'regiune adusă la lumina alteia: ×{np.exp(float(castig @ GRI)):.2f}')
    return np.clip(rgb * np.exp(castig[None, None] * pondere), 0, 1)


def fara_stralucire(rgb, e, unde, k, spune=None):
    """By day a lantern or a lit window already throws its own light on the wall round it; at night, unlit, that
    patch must be a wall like the rest. Round each glowing glass, what is both lighter and warmer (the glow is
    amber) than the wall farther away is brought down to it: fully near the glass, less and less up to 100 px
    away. Nothing is lifted, so a dark door beside the lantern stays dark, and pale plaster round a window stays
    pale."""
    if not e.any():
        return rgb
    h, w = e.shape
    moale = cv2.GaussianBlur(rgb, (0, 0), 3 * k)
    cald = np.log(np.maximum(moale[..., 0], 1 / 255.0) / np.maximum(moale[..., 2], 1 / 255.0))
    q = np.clip((rgb @ GRI) * 255 + 0.5, 0, 255).astype(np.uint8)
    lf = cv2.medianBlur(q, impar(9 * k)).astype(np.float32) / 255       # without mortar lines and small stones
    lf = cv2.GaussianBlur(lf, (0, 0), 2 * k)
    R = 100 * k
    castig = np.ones((h, w), np.float32)
    n, eti, stat, _ = cv2.connectedComponentsWithStats(e.astype(np.uint8), connectivity=8)
    cate = 0
    for i in range(1, n):
        x0, y0, ww, hh, _ = stat[i]
        mg = int(R) + 2
        a, b, c, d = max(0, x0 - mg), max(0, y0 - mg), min(w, x0 + ww + mg), min(h, y0 + hh + mg)
        dist = cv2.distanceTransform((eti[b:d, a:c] != i).astype(np.uint8), cv2.DIST_L2, 3)
        bun = unde[b:d, a:c] & ~e[b:d, a:c]
        departe = bun & (dist > 0.6 * R) & (dist <= R)
        if departe.sum() < 200:
            continue
        ref = float(np.percentile(lf[b:d, a:c][departe], 75))
        cald_ref = float(np.median(cald[b:d, a:c][departe]))
        t = np.clip((R - dist) / (0.65 * R), 0, 1)
        pondere = t * t * (3 - 2 * t)
        t = np.clip((cald[b:d, a:c] - cald_ref - 0.10) / 0.25, 0, 1)
        pondere = pondere * (t * t * (3 - 2 * t))
        g = np.minimum(1.0, (ref / np.maximum(lf[b:d, a:c], 1e-3))) ** pondere
        g = np.where(bun, g, 1.0)
        if float(g[bun & (dist < 0.3 * R)].min(initial=1.0)) < 0.9:
            cate += 1
        castig[b:d, a:c] = np.minimum(castig[b:d, a:c], g)
    castig = cv2.GaussianBlur(castig, (0, 0), 2 * k)
    if spune and cate:
        spune(f'strălucirea de zi scoasă în jurul a {cate} geamuri sau felinare')
    return rgb * np.where(unde & ~e, castig, 1.0)[..., None]


def neted_pe_margini(x, k, raza, eps):
    """Smoothing that stops at the picture's own edges (a guided filter, the picture as its own guide): what is
    round a dark sign does not mix with the sign, so no light rim is left round it."""
    r = max(1, int(round(raza * k)))
    nuc = (2 * r + 1, 2 * r + 1)
    m = cv2.blur(x, nuc)
    var = cv2.blur(x * x, nuc) - m * m
    a = np.maximum(var, 0) / (np.maximum(var, 0) + eps)
    b = m * (1 - a)
    return cv2.blur(a, nuc) * x + cv2.blur(b, nuc)


def potoleste_soarele(rgb, unde, k, lemn=0.30, tencuiala=0.46, luciri=0.35):
    """What the sun lights strongly by day may not shine at night: the pair's table knows bright warm colours as
    sunlit plaster, and a sunlit rail or post would come out as white metal. The light is split, on the picture's own
    edges, into its broad part and its fine part. The broad part is bent down above a level (lower for coloured
    things: wood, shingles, dirt; higher for pale plaster and stone); the fine part may stand out of it by at most
    `luciri` (in e-folds: 0.35 = 1.4 times). What is dark is not touched."""
    lum = np.maximum(rgb @ GRI, 1 / 255.0)
    lg = np.log(lum)
    larg = cv2.bilateralFilter(lg.astype(np.float32), -1, 0.45, 6 * k)
    fin = lg - larg
    moale = np.dstack([neted_pe_margini(rgb[..., c], k, 6, 0.004) for c in range(3)])
    _, sat, _ = culori(np.clip(moale, 0, 1))
    t = np.clip((sat - 0.28) / 0.22, 0, 1)
    colorat = t * t * (3 - 2 * t)
    prag = np.log(tencuiala) + colorat * (np.log(lemn) - np.log(tencuiala))
    larg2 = np.where(larg > prag, prag + 0.30 * (larg - prag), larg)
    fin2 = np.where(fin > 0, luciri * np.tanh(fin / luciri), fin)
    f = np.exp(larg2 + fin2 - lg)
    return rgb * np.where(unde, f, 1.0)[..., None]


def netezeste_lumina(rgb, cat, unde, k):
    """Lift the big sun shadows and lower the sunlit patches: divide by the large-scale light, partly. The
    large-scale light stops at strong edges (a dark eave against a pale field), so neither side glows."""
    lg = np.log(np.maximum(rgb @ GRI, 1 / 255.0)).astype(np.float32)
    medie = float(lg[unde].mean())
    plin = np.where(unde, lg, medie).astype(np.float32)
    larg = neted_pe_margini(plin, k, 70, 0.25)
    castig = np.exp(np.clip((medie - larg) * cat, np.log(0.55), np.log(1.9)))
    return np.clip(rgb * np.where(unde, castig, 1.0)[..., None], 0, 1)


# ---------------------------------------------------------------- the night

def ca_tonurile(rgb, unde, miez, tinta, cat, panta=2.3):
    """Bring the luminance of the land to the tones of the pair's night: the same share of dark and of light. The
    curve is learnt on the middle of both pictures (the house and its yard, not the forest or the fields round them)
    and applied to all the land; its slope is bounded (in log-log), so it cannot blow up grain or faint rims."""
    if cat <= 0 or (unde & miez).sum() < 100 or len(tinta) < 100:
        return rgb
    y = np.maximum(rgb @ GRI, 1e-4)
    q = np.linspace(0.005, 0.995, 200)
    sq = np.log(np.maximum(np.quantile(y[unde & miez], q), 1e-4))
    tq = np.log(np.maximum(np.quantile(tinta, q), 2e-3))
    sq = np.maximum.accumulate(sq + np.arange(200) * 1e-6)
    # re-sampled on an even log axis, smoothed, the slope held between 0.35 and `panta`, anchored at the median
    ax = np.linspace(sq[0], sq[-1], 160)
    ty = np.interp(ax, sq, tq)
    ty = np.convolve(np.r_[[ty[0]] * 6, ty, [ty[-1]] * 6], np.ones(13) / 13, mode='valid')
    d = np.clip(np.diff(ty) / np.maximum(np.diff(ax), 1e-9), 0.35, panta) * np.diff(ax)
    mij = int(np.argmin(np.abs(ax - np.interp(0.5, q, sq))))
    cum = np.r_[0, np.cumsum(d)]
    ty2 = cum - cum[mij] + ty[mij]
    ly = np.log(y)
    nou = np.interp(ly, ax, ty2)
    nou = np.where(ly < ax[0], ty2[0] + (ly - ax[0]), nou)          # below and above: parallel to the input
    nou = np.where(ly > ax[-1], ty2[-1] + 0.9 * (ly - ax[-1]), nou)
    f = np.exp((nou - ly) * cat)
    return np.clip(rgb * np.where(unde, f, 1.0)[..., None], 0, 1)


def cu_contrastul(rgb, unde, miez, pn_lum, unde_p, cat, k):
    """The fine contrast of the pair's night: once the sun is out, the shingles and the stones are flatter than
    Baum's, whose gaps are black and whose rims catch the sky. The fine part of the light is strengthened until its
    spread, in the middle of the picture, is the pair's (at most 1.7 times); a rim may stand out of its surroundings
    by at most 1.9 times, and what is out of focus stays soft."""
    h, w = unde.shape

    def imprastiere(lum, m):
        mic = cv2.resize(lum.astype(np.float32), (960, 540), interpolation=cv2.INTER_AREA)
        mm = cv2.resize(m.astype(np.uint8), (960, 540), interpolation=cv2.INTER_NEAREST).astype(bool)
        x = np.log(mic + 0.012)
        return float((x - cv2.GaussianBlur(x, (0, 0), 5))[mm].std())

    if cat <= 0:
        return rgb, 1.0
    lum = np.maximum(rgb @ GRI, 0)
    marire = float(np.clip(imprastiere(pn_lum, unde_p) / max(imprastiere(lum, unde & miez), 1e-3), 1.0, 1.7))
    marire = 1 + (marire - 1) * cat
    x = np.log(lum + 0.012).astype(np.float32)
    larg = cv2.bilateralFilter(x, -1, 0.55, 5 * k)
    fin = x - larg
    clar = np.clip((np.sqrt(cv2.GaussianBlur(fin * fin, (0, 0), 9 * k)) - 0.03) / 0.07, 0, 1)
    # the gaps and the rims are strengthened, the grain of the picture (a pixel or two) hardly
    forma = cv2.GaussianBlur(fin, (0, 0), 1.1 * k)
    cat_forma = np.where(forma < 0, 2.3, 1.25)                     # the gaps more than the rims: they are nearly black
    nou = forma * (1 + (marire - 1) * cat_forma * clar) + (fin - forma) * (1 + (marire - 1) * 0.15 * clar)
    nou = np.where(nou > 0, 0.64 * np.tanh(nou / 0.64), nou)
    l2 = np.maximum(np.exp(larg + nou) - 0.012, 0)
    f = np.where(unde, l2 / np.maximum(lum, 1e-4), 1.0)
    return rgb * f[..., None], marire


def genunchi(rgb, unde, de_la, varf):
    """Nothing in `unde` may be lighter than `varf`: the top of the range is bent softly from `de_la` on."""
    mx = rgb.max(-1)
    nou = de_la + (varf - de_la) * np.tanh(np.maximum(mx - de_la, 0) / (varf - de_la))
    f = np.where(unde & (mx > de_la), nou / np.maximum(mx, 1e-4), 1.0)
    return rgb * f[..., None]


def la_cifre(rgb, vizibil, lumina, rb):
    px = rgb[vizibil]
    k = rb * float(px[:, 2].mean()) / max(float(px[:, 0].mean()), 1e-6)
    rgb = rgb * np.float32([k ** 0.5, 1.0, 1 / k ** 0.5])
    return np.clip(rgb * (lumina / max(float(rgb[vizibil].max(-1).mean()), 1e-6)), 0, 1)


def fara_rosu_in_negru(rgb, unde):
    """The darkest gaps of brown wood come out of the table a little red; at night the dark is cold."""
    lum = rgb @ GRI
    w = np.clip((0.13 - lum) / 0.06, 0, 1) * unde
    r = np.minimum(rgb[..., 0], np.minimum(rgb[..., 1], rgb[..., 2]) * 0.98)
    out = rgb.copy()
    out[..., 0] = rgb[..., 0] * (1 - w) + r * w
    return out


def stinge_geamurile(noapte, zi, e, vizibil, k, cat=0.15, zabrele=0.40):
    """Unlit glass at night, as in Baum: much darker than the wall beside it, cold, never green; the lattice shows
    faintly, a little lighter than the panes."""
    if not e.any():
        return noapte
    out = noapte.copy()
    lz, ln = zi @ GRI, noapte @ GRI
    n, eti, stat, _ = cv2.connectedComponentsWithStats(e.astype(np.uint8), connectivity=8)
    aproape = cv2.dilate(e.astype(np.uint8), disc(2 * k)).astype(bool)
    for i in range(1, n):
        x0, y0, ww, hh, _ = stat[i]
        mg = int(12 * k)
        a, b, c, d = max(0, x0 - mg), max(0, y0 - mg), min(e.shape[1], x0 + ww + mg), min(e.shape[0], y0 + hh + mg)
        bucata = eti[b:d, a:c] == i
        inel = cv2.dilate(bucata.astype(np.uint8), disc(9 * k)).astype(bool) & ~aproape[b:d, a:c] & vizibil[b:d, a:c]
        if inel.sum() < 12:
            continue
        ton = float(np.median(ln[b:d, a:c][inel]))
        sticla = lz[b:d, a:c]
        sus = max(1e-3, float(np.percentile(sticla[bucata], 85)))
        zabrea = 1 - np.clip(sticla / sus, 0, 1)                 # 0 on a pane, towards 1 on the lattice and the frame
        l = ton * (cat + zabrele * zabrea)
        culoare = l[..., None] * (RECE / float(RECE @ GRI))
        m = cv2.GaussianBlur(bucata.astype(np.float32), (0, 0), 0.7 * k)[..., None]
        out[b:d, a:c] = out[b:d, a:c] * (1 - m) + culoare * m
    return out


def fara_tenta(noapte, e, k):
    """Round the glass the day's glow leaves a tint (greenish, after the table): there the colour of the night
    around is put back, at the same luminance."""
    if not e.any():
        return noapte
    zona = cv2.GaussianBlur(cv2.dilate(e.astype(np.uint8), disc(14 * k)).astype(np.float32), (0, 0), 6 * k)
    departe = 1 - np.clip(cv2.GaussianBlur(cv2.dilate(e.astype(np.uint8), disc(40 * k)).astype(np.float32),
                                           (0, 0), 6 * k), 0, 1)
    lum = noapte @ GRI
    pondere = departe * (lum > 0.02)
    s = 60 * k
    tenta = cv2.GaussianBlur(noapte * pondere[..., None], (0, 0), s) / np.maximum(
        cv2.GaussianBlur(pondere * lum, (0, 0), s), 1e-5)[..., None]
    bun = cv2.GaussianBlur(pondere, (0, 0), s) > 0.02
    zona = (zona * bun)[..., None]
    return noapte * (1 - zona) + (lum[..., None] * tenta) * zona


def departe(noapte, pamant, m, cat, k):
    """The far land under the skyline (hazy hills, trees out of focus), in a polygon whose lower side is open: pale by
    day, at night it is a dark shape against the sky, of the field's own tint. Strongest at the top of the polygon,
    nothing at its bottom, so no seam is left on the field."""
    ys = np.nonzero(m.any(1))[0]
    if len(ys) == 0:
        return noapte
    y0, y1 = ys.min(), ys.max()
    t = np.clip((y1 - np.arange(noapte.shape[0], dtype=np.float32)) / max(1.0, 0.75 * (y1 - y0)), 0, 1)
    g = cv2.GaussianBlur((m & pamant).astype(np.float32), (0, 0), 1.0 * k) * (t * t * (3 - 2 * t))[:, None]
    lum = noapte @ GRI
    camp = pamant & (lum > 0.03)
    jos = np.zeros_like(camp)
    jos[y1:min(len(t), y1 + int(120 * k))] = True
    px = noapte[camp & jos & np.any(m, 0)[None]]
    if len(px) < 200:
        return noapte
    tenta = np.median(px / np.maximum(px @ GRI, 1e-3)[:, None], 0)
    vechi = noapte / np.maximum(lum, 1e-4)[..., None]
    nou = vechi * (1 - 0.6 * g[..., None]) + tenta * (0.6 * g[..., None])
    return nou * (lum * (1 - cat * g))[..., None]


def stele(rgb, liber, cate, k, samanta=11):
    """Stars as in Baum's skies: many faint points, a few bright ones with a small glow. None near the skyline:
    there the sky is haze, and a star on a hill gives the trick away."""
    h, w = rgb.shape[:2]
    departe = cv2.distanceTransform(liber.astype(np.uint8), cv2.DIST_L2, 3)
    loc = departe > 14 * k
    ys, xs = np.nonzero(loc)
    if len(xs) == 0 or cate <= 0:
        return rgb
    rng = np.random.default_rng(samanta)
    strat = np.zeros((h, w), np.float32)
    n = max(1, int(cate * loc.mean()))                   # `cate` stars on a sky as large as the whole screen
    for i in rng.integers(0, len(xs), n):
        strat[ys[i], xs[i]] = max(strat[ys[i], xs[i]], float(0.10 + 0.90 * rng.random() ** 5))
    nuc = cv2.getGaussianKernel(9, 0.55 * k)
    puncte = cv2.GaussianBlur(strat, (0, 0), 0.55 * k) / float(nuc.max() ** 2)
    halou = cv2.GaussianBlur(np.where(strat > 0.55, strat, 0).astype(np.float32), (0, 0), 2.2 * k) * (2.2 * k) ** 2 * 1.1
    lumina = np.clip(puncte * 0.75 + halou, 0, 1) * np.clip((departe - 8 * k) / (10 * k), 0, 1)
    return np.clip(rgb + lumina[..., None] * np.float32([0.80, 0.87, 1.0]) * 0.75, 0, 1)


def luna(rgb, cer, x, y, r):
    h, w = rgb.shape[:2]
    k = h / 1080.0
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    d = np.hypot(xx - x * k, yy - y * k)
    disc_ = np.clip((r * k - d) / 1.5 + 0.5, 0, 1)
    halou = np.exp(-(d / (r * k * 4.5)) ** 2) * 0.22
    lum = (disc_ * 0.9 + halou) * cer
    return np.clip(rgb + lum[..., None] * np.float32([0.85, 0.9, 1.0]), 0, 1)


def intinde(valori, pondere, sigma):
    """A plate: the values where `pondere` is 1, spread smoothly over the rest (normalised blur)."""
    p = pondere.astype(np.float32)
    jos = np.maximum(cv2.GaussianBlur(p, (0, 0), sigma), 1e-4)
    if valori.ndim == 3:
        return cv2.GaussianBlur(valori * p[..., None], (0, 0), sigma) / jos[..., None]
    return cv2.GaussianBlur(valori * p, (0, 0), sigma) / jos


def pune_cerul(noapte, zi, cer, pn, pn_lum, cer_p, tonuri, k):
    """The night sky: the day sky's own shapes (clouds as faint lighter patches) in the tones and the tint of the
    pair's night sky. Along the skyline the picture is taken apart into a sky plate and a land plate, each spread
    from its clean side, and put together again with the softness the day picture has there: a blurred tree or a
    hazy hill keeps its soft edge, with no dark line on the sky and no light rim on the land; the sharp edge of a
    roof stays sharp."""
    lum = zi @ GRI
    cer8 = cer.astype(np.uint8)
    curat = cv2.erode(cer8, disc(4 * k)).astype(bool)
    if curat.sum() < 100:
        curat = cer
    adanc = ~cv2.dilate(cer8, disc(9 * k)).astype(bool)
    banda = cv2.dilate(cer8, disc(12 * k)).astype(bool) & ~cv2.erode(cer8, disc(12 * k)).astype(bool)
    lum_cer = np.where(curat, intinde(lum, curat, 2.0 * k), intinde(lum, curat, 6 * k))
    lum_cer = cv2.GaussianBlur(lum_cer.astype(np.float32), (0, 0), 1.5 * k)
    lum_pam = intinde(lum, adanc, 8 * k)
    # the sky's night tones, from the clean sky
    tenta = pn[cer_p].mean(0) / max(float(pn_lum[cer_p].mean()), 1e-6)
    q = np.linspace(0, 1, 257)
    sq = np.maximum.accumulate(np.quantile(lum[curat], q) + np.arange(257) * 1e-7)
    tq = np.quantile(pn_lum[cer_p], q)
    tq = np.clip(tq, np.quantile(pn_lum[cer_p], 0.10), np.quantile(pn_lum[cer_p], 0.97))
    tq = np.convolve(np.r_[[tq[0]] * 12, tq, [tq[-1]] * 12], np.ones(25) / 25, mode='valid')
    if tonuri > 0:
        ln = np.interp(lum_cer, sq, tq)
    else:
        ln = lum_cer * (float(pn_lum[cer_p].mean()) / max(float(lum[curat].mean()), 1e-6))
    placa_cer = ln[..., None] * tenta
    placa_pam = intinde(noapte, adanc, 8 * k)
    # how sharp the skyline is here: a roof against the sky is, a tree out of focus is not
    ml = cv2.GaussianBlur(lum, (0, 0), 1.0 * k)
    gx = cv2.Sobel(ml, cv2.CV_32F, 1, 0, ksize=3) / 8
    gy = cv2.Sobel(ml, cv2.CV_32F, 0, 1, ksize=3) / 8
    g = cv2.dilate(np.hypot(gx, gy) * banda, disc(7 * k))
    t = np.clip((g * k - 0.035) / 0.045, 0, 1)
    ascutit = cv2.GaussianBlur(t * t * (3 - 2 * t), (0, 0), 3 * k)
    alfa_tare = cv2.GaussianBlur(cer.astype(np.float32), (0, 0), 0.9 * k)
    alfa_moale = np.clip((lum - lum_pam) / np.maximum(lum_cer - lum_pam, 0.06), 0, 1)
    alfa_moale = cv2.GaussianBlur(alfa_moale, (0, 0), 1.0 * k)
    alfa = np.where(banda, alfa_tare * ascutit + alfa_moale * (1 - ascutit), cer.astype(np.float32))
    # on the soft stretches the land of the band is the land plate (the day pixels there are mixed with sky)
    moale = (banda * (1 - ascutit))[..., None]
    pamant_n = noapte * (1 - moale) + placa_pam * moale
    alfa = alfa[..., None]
    return pamant_n * (1 - alfa) + placa_cer * alfa


def din_reteta(cale):
    """A recipe file ('cheie=valoare' on each line) as command-line options."""
    out = []
    with open(cale, encoding='utf-8') as f:
        for linie_ in f:
            linie_ = linie_.strip()
            if linie_ and not linie_.startswith('#') and '=' in linie_:
                cheie, val = (t.strip() for t in linie_.split('=', 1))
                out += [f'--{cheie}'] + ([v.strip() for v in val.split('|')] if cheie == 'pereche' else [val])
    return out


def main():
    ap = argparse.ArgumentParser(description='Noaptea unei imagini de zi, cu culorile unei perechi a Baumului.')
    ap.add_argument('--reteta', help='opțiunile de mai jos, dintr-un fișier: câte un rând „cheie=valoare”')
    ap.add_argument('zi')
    ap.add_argument('iesire')
    ap.add_argument('--pereche', nargs=2, required=True, metavar=('ZI_BAUM', 'NOAPTE_BAUM'))
    ap.add_argument('--cer', metavar='POLIGON')
    ap.add_argument('--netezeste', type=float, default=0.5)
    ap.add_argument('--neteda', action='append', default=[], metavar='POLIGON')
    ap.add_argument('--egal', action='append', default=[], metavar='A ~ B')
    ap.add_argument('--linie', action='append', default=[], metavar='PUNCTE|LATIME')
    ap.add_argument('--petic', action='append', default=[], metavar='PUNCTE|LATIME|DX,DY')
    ap.add_argument('--departe', action='append', default=[], metavar='POLIGON')
    ap.add_argument('--cat-departe', type=float, default=0.5)
    ap.add_argument('--luciri', type=float, default=0.5)
    ap.add_argument('--lemn', type=float, default=0.30)
    ap.add_argument('--tonuri', type=float, default=1.0)
    ap.add_argument('--contrast', type=float, default=1.0)
    ap.add_argument('--varf', type=float, default=0.58)
    ap.add_argument('--geam', action='append', default=[], metavar='POLIGON')
    ap.add_argument('--nu-geam', action='append', default=[], metavar='POLIGON')
    ap.add_argument('--stele', type=int, default=1500)
    ap.add_argument('--luna')
    ap.add_argument('--lumina', type=float)
    ap.add_argument('--rb', type=float)
    ap.add_argument('--textura')
    ap.add_argument('--verifica')
    arg = sys.argv[1:]
    if '--reteta' in arg:
        i = arg.index('--reteta')
        arg = arg[:i] + din_reteta(arg[i + 1]) + arg[i + 2:]
    a = ap.parse_args(arg)

    pz, pn = perechea(*a.pereche)
    vz = (pz[..., 3] > 0.9) & (pn[..., 3] > 0.9)
    pz, pn = pz[..., :3], pn[..., :3]
    lumina = a.lumina or float(pn[vz].max(-1).mean())
    rb = a.rb or float(pn[..., 0][vz].mean() / max(float(pn[..., 2][vz].mean()), 1e-6))
    pn_lum = pn @ GRI

    zi = incarca(a.zi)
    alfa = zi[..., 3]
    rgb = zi[..., :3]
    h, w = alfa.shape
    k = h / 1080.0
    # a full frame (a zone) or a cut-out (a piece, a person); Act 1's palette pictures keep alpha at 252-253
    intreaga = bool((alfa > 0.9).mean() > 0.995)
    if intreaga:
        alfa = np.ones_like(alfa)
    else:
        CADRU[:] = [float(w), float(h)]
        k *= 0.75                                        # a whole building in the frame: everything on it is smaller
    vizibil = alfa > 0.9
    if not intreaga:
        cer, cer_liber = np.zeros(alfa.shape, bool), np.zeros(alfa.shape, bool)
    elif a.cer:
        cer, cer_liber = cerul_din(rgb, masca_poligoane(a.cer, w, h))
    else:
        cer, cer_liber = cerul(rgb, spune=print)
    pamant = vizibil & ~cer

    # the glass that glows by day
    e = emitatori(rgb, pamant, k)
    gasite = cv2.connectedComponents(e.astype(np.uint8))[0] - 1
    if gasite > 20 and not a.nu_geam:
        print(f'ATENȚIE: {gasite} „geamuri” aprinse: pot fi spice sau frunze galbene la soare. Privește --verifica; '
              'dacă e așa, --nu-geam 0,0,1920,1080 și geamurile adevărate cu --geam')
    for t in a.nu_geam:                                  # found by mistake, or to be drawn by hand
        e &= ~masca_poligoane(t, w, h)
    for t in a.geam:                                     # a window that does not glow by day, the glass of a lantern
        e |= masca_poligoane(t, w, h) & pamant

    # the day picture, relit: even light on the marked regions, the sun pressed down, the big shadows lifted
    baza = rgb
    regiuni = []
    for t in a.neteda:
        pana, rest = 0.0, 0.0
        if '@' in t:
            t, coada = t.rsplit('@', 1)
            coada = [float(v) for v in coada.split(',')]
            pana, rest = coada[0] * k, (coada[1] if len(coada) > 1 else 0.0)
        regiuni.append(masca_poligoane(t, w, h) & pamant)
        baza = neteda(baza, regiuni[-1] & ~e, k, pana=pana, rest=rest, unde=pamant & ~e, spune=print)
    perechi = []
    for t in a.egal:
        if '~' not in t:
            raise SystemExit('--egal vrea „poligonul de schimbat ~ poligonul model”')
        ta, tb = t.split('~')
        perechi.append((masca_poligoane(ta, w, h) & pamant, masca_poligoane(tb, w, h) & pamant))
        baza = egal(baza, perechi[-1][0] & ~e, perechi[-1][1] & ~e, k, print)
    for t in a.petic:
        baza = peticeste(baza, t, pamant & ~e, k)
    for t in a.linie:
        baza = sterge_linia(baza, t, pamant & ~e, k)
    baza = fara_stralucire(baza, e, pamant, k, print)
    if a.luciri > 0:
        baza = potoleste_soarele(baza, pamant & ~e, k, lemn=a.lemn, luciri=a.luciri)
    if a.textura:
        Image.fromarray((np.clip(baza, 0, 1) * 255 + 0.5).astype(np.uint8)).save(a.textura)
    if a.netezeste > 0:
        baza = netezeste_lumina(baza, a.netezeste, pamant, k)

    # the colours, learnt from the land of the pair (its sky apart, or a hazy hill would turn into sky)
    cer_p = cerul(pz)[0] if intreaga else np.zeros(vz.shape, bool)
    tabel = invata(pz, pn, vz & ~cer_p)
    noapte = aplica(tabel, baza)

    # the tones of the pair's night, on the land
    miez, miez_p = np.ones((h, w), bool), np.ones(vz.shape, bool)
    if intreaga:
        for m in (miez, miez_p):
            hh, ww = m.shape
            m[:] = False
            m[int(0.03 * hh):int(0.93 * hh), int(0.17 * ww):int(0.90 * ww)] = True
    tinta = pn_lum[vz & ~cer_p & miez_p]
    noapte = ca_tonurile(noapte, pamant & ~e, miez, tinta, a.tonuri)
    noapte, marire = cu_contrastul(noapte, pamant & ~e, miez, pn_lum, vz & ~cer_p & miez_p, a.contrast, k)
    de_la = min(float(np.quantile(tinta, 0.99)), a.varf - 0.12)
    noapte = genunchi(noapte, pamant, de_la, a.varf)
    noapte = fara_tenta(noapte, e, k)
    noapte = stinge_geamurile(noapte, rgb, e, pamant, k)
    zari = [masca_poligoane(t, w, h) for t in a.departe]
    for m in zari:
        noapte = departe(noapte, pamant, m, a.cat_departe, k)
    if intreaga and cer.mean() > 0.01 and cer_p.mean() > 0.01:
        noapte = pune_cerul(noapte, rgb, cer, pn, pn_lum, cer_p, a.tonuri, k)
    noapte = la_cifre(noapte, vizibil, lumina, rb)
    noapte = genunchi(noapte, pamant, de_la, a.varf)
    noapte = fara_rosu_in_negru(noapte, pamant)
    if intreaga:
        noapte = stele(noapte, cer_liber, a.stele, k)
        if a.luna:
            x, y, r = (float(v) for v in a.luna.split(','))
            noapte = luna(noapte, cer.astype(np.float32), x, y, r)
    tip = 'noapte' if intreaga else 'piesa_noapte'
    out = np.dstack([noapte, alfa])
    Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGBA').convert(
        'RGB' if intreaga else 'RGBA').save(a.iesire)
    if a.verifica:
        v = (rgb * 255).astype(np.uint8).copy()
        if cer.any():
            v[cer] = (v[cer] * 0.55 + np.array([255, 0, 255]) * 0.45).astype(np.uint8)
        muchie = lambda m: cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0
        for m in regiuni:
            v[muchie(m)] = (0, 255, 0)
        for m in zari:
            v[muchie(m)] = (255, 255, 0)
        for t in a.linie + a.petic:
            pts = linia(t.split('|')[0], w, h)
            cv2.polylines(v, [pts.round().astype(np.int32)], False, (255, 140, 0), 1)
        for ma, mb2 in perechi:
            v[muchie(ma)] = (255, 60, 60)
            v[muchie(mb2)] = (255, 200, 200)
        v[muchie(e)] = (0, 255, 255)
        Image.fromarray(v).save(a.verifica, quality=92)
    print(f'ținta: luminozitate {lumina:.2f}, roșu/albastru {rb:.2f} (din pereche, dacă n-au fost date)')
    print(f'contrastul mărunt, ca al perechii: ×{marire:.2f}')
    print(f'cer {cer.mean() * 100:.1f}% din imagine; geamuri și felinare aprinse ziua: '
          f'{cv2.connectedComponents(e.astype(np.uint8))[0] - 1}')
    mb.arata(a.iesire, mb.masoara(a.iesire, tip), tip)


if __name__ == '__main__':
    main()
