"""Face noaptea unei imagini de zi noi fără nicio generare, cu culorile învățate dintr-o pereche zi–noapte a Baumului
din Actul 1 (de pildă zona tavernei): noaptea iese exact peste zi, albastru-închis, cu aceleași obiecte, cu geamurile
și felinarele stinse și cu stele pe cer. E „întâi din unealtă” din planul sătucului (_teste/revizie/date/
satuc_plan.md, M2, M4, M16): dacă nu ajunge, noaptea se generează din ziua aprobată și se pune peste ea cu aliniaza.py.

    python Tools/img/noapte_ca_baum.py zi.png noapte.png --pereche taverna_zi.png taverna_noapte.png
    python Tools/img/noapte_ca_baum.py piesa.png piesa_noapte.png --pereche piesa_taverna.png piesa_taverna_noapte.png

Cum lucrează:
- din pereche învață, pentru fiecare culoare de zi, ce culoare are noaptea (un tabel 3D, netezit; pentru culorile pe
  care perechea nu le are, o potrivire liniară pe toată imaginea). Perechea trebuie să fie aceeași imagine, zi și
  noapte, suprapuse (cum sunt cele ale Actului 1; o piesă de noapte se pune întâi peste cea de zi cu aliniaza.py);
- înainte, --netezeste (0,5) ridică umbrele mari ale soarelui și coboară petele de soare, ca noaptea să fie egală, cum
  sunt nopțile Baumului (acolo nu se vede nicio umbră aruncată); 0 = lasă lumina zilei;
- ce a rămas cald (geam aprins, felinar) se stinge;
- --tonuri (1) aduce apoi tonurile nopții noi la cele ale nopții din pereche (aceeași împărțire între întunecat și
  luminos: pereții văruiți rămân palizi, pădurea neagră), separat pentru cer și pentru rest; 0 = doar tabelul;
- cerul (albastrul și norii legați de marginea de sus, ca la „cer=” din sat_imagini.py) ia culoarea cerului de noapte
  din pereche și primește --stele stele (600 pe un cer cât tot ecranul; 0 = fără); --luna x,y,r pune o lună (în pixeli
  la 1920×1080; ține-o în cer liber, nu sub butoanele de sus);
- --luminat x0,y0,x1,y1 (în pixeli la 1920×1080, de mai multe ori, câte o cutie strânsă pe fiecare geam sau felinar)
  aprinde geamurile din cutii, iar lumina lor se revarsă pe ce e în jur (peretele, stâlpii, pământul), cu textura din
  imaginea de zi: varianta luminată a hanului, cât e deschis. --revarsare (1) e tăria luminii revărsate. Geamul se
  ia din imaginea de zi: partea cea mai caldă din cutie, deci merge și la un geam aflat ziua în umbră;
- la sfârșit, imaginea e adusă la luminozitatea și la roșu/albastru ale nopții din pereche (sau la --lumina, --rb).

O imagine cu fundal străveziu (o piesă, un om) își păstrează forma: se schimbă doar culorile. Scrie la sfârșit cifrele
față de Baum (Tools/img/masoara_baum.py). E o noapte recolorată, nu luminată din nou: fața bătută de soare a clădirii
rămâne puțin mai deschisă decât cea din umbră.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masoara_baum as mb  # noqa: E402

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])
N = 24                                              # bins of the colour table, per channel


def incarca(cale, marime=None):
    im = Image.open(cale).convert('RGBA')
    if marime:
        im = im.resize(marime, Image.LANCZOS)
    return np.asarray(im, np.float32) / 255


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


def cerul(rgb):
    """The sky of a day picture: blue pixels and white clouds joined to the top edge (as cer= in sat_imagini.py).
    Returns the whole sky and its clear (blue) part."""
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx, mn = rgb.max(-1), rgb.min(-1)
    sat = (mx - mn) / np.maximum(mx, 1e-3)
    albastru = (b > r * 1.02) & (b > g * 0.98) & (mx > 0.3)
    m = (albastru | ((mx > 0.62) & (sat < 0.22))).astype(np.uint8)
    m[int(m.shape[0] * 0.6):] = 0
    m = cv2.morphologyEx(m, cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))
    n, eti, stat, _ = cv2.connectedComponentsWithStats(m)
    cer = np.zeros_like(m)
    for i in range(1, n):
        if stat[i, cv2.CC_STAT_TOP] == 0:
            cer[eti == i] = 1
    return cer.astype(bool), (cer.astype(bool) & albastru)


def netezeste_lumina(rgb, cat, afara):
    """Lift the big sun shadows and lower the sunlit patches: divide by the large-scale light, partly."""
    lum = rgb @ GRI
    s = rgb.shape[0] / 14.0
    pondere = (~afara).astype(np.float32)
    mare = cv2.GaussianBlur(lum * pondere, (0, 0), s) / np.maximum(cv2.GaussianBlur(pondere, (0, 0), s), 1e-3)
    medie = float((lum * pondere).sum() / max(1.0, pondere.sum()))
    castig = np.clip((medie / np.maximum(mare, 0.03)) ** cat, 0.55, 1.9)
    castig = np.where(afara, 1.0, castig)
    return np.clip(rgb * castig[..., None], 0, 1)


def stinge(rgb):
    lum = rgb @ GRI
    cald = np.clip((rgb[..., 0] - rgb[..., 2]) * 4.0, 0, 1)[..., None]
    return rgb * (1 - cald) + (lum[..., None] * np.float32([0.62, 0.7, 0.95]) * 0.8) * cald


def ca_tonurile(rgb, unde, tinta, cat, fara_varf=1.0):
    """Bring the luminance of the pixels in `unde` to the distribution of the samples `tinta` (the pair's night):
    the same share of dark and of light. `fara_varf` cuts the target's brightest tail (the stars of a sky)."""
    if cat <= 0 or unde.sum() < 100 or len(tinta) < 100:
        return rgb
    y = rgb @ GRI
    q = np.linspace(0, 1, 257)
    sq, tq = np.quantile(y[unde], q), np.quantile(tinta, q)
    tq = np.minimum(tq, np.quantile(tinta, fara_varf))
    sq = np.maximum.accumulate(sq + np.arange(257) * 1e-7)       # strictly rising, for the interpolation
    y2 = np.interp(y, sq, tq)
    castig = np.clip(np.where(y > 1e-4, y2 / np.maximum(y, 1e-4), 1.0), 0.25, 4.0)
    castig = 1 + (castig - 1) * cat
    out = rgb.copy()
    out[unde] = np.clip(rgb * castig[..., None], 0, 1)[unde]
    return out


def la_cifre(rgb, vizibil, lumina, rb):
    px = rgb[vizibil]
    k = rb * float(px[:, 2].mean()) / max(float(px[:, 0].mean()), 1e-6)
    rgb = rgb * np.float32([k ** 0.5, 1.0, 1 / k ** 0.5])
    return np.clip(rgb * (lumina / max(float(rgb[vizibil].max(-1).mean()), 1e-6)), 0, 1)


def stele(rgb, liber, cate, samanta=11):
    h, w = rgb.shape[:2]
    k = h / 1080.0
    liber = cv2.erode(liber.astype(np.uint8), np.ones((7, 7), np.uint8)).astype(bool)
    ys, xs = np.nonzero(liber)
    if len(xs) == 0 or cate <= 0:
        return rgb
    rng = np.random.default_rng(samanta)
    strat = np.zeros((h, w), np.float32)
    n = max(1, int(cate * liber.mean()))                 # `cate` stars on a sky as large as the whole screen
    for i in rng.integers(0, len(xs), n):
        strat[ys[i], xs[i]] = max(strat[ys[i], xs[i]], float(0.15 + 0.85 * rng.random() ** 3))
    mici = cv2.GaussianBlur(strat, (0, 0), 0.6 * k) * 6.0
    mari = cv2.GaussianBlur(np.where(strat > 0.6, strat, 0).astype(np.float32), (0, 0), 1.2 * k) * 14.0
    lumina = np.clip(mici + mari, 0, 1) * liber
    return np.clip(rgb + lumina[..., None] * np.float32([0.80, 0.86, 1.0]) * 0.8, 0, 1)


def luna(rgb, cer, x, y, r):
    h, w = rgb.shape[:2]
    k = h / 1080.0
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    d = np.hypot(xx - x * k, yy - y * k)
    disc = np.clip((r * k - d) / 1.5 + 0.5, 0, 1)
    halou = np.exp(-(d / (r * k * 4.5)) ** 2) * 0.22
    lum = (disc * 0.9 + halou) * cer
    return np.clip(rgb + lum[..., None] * np.float32([0.85, 0.9, 1.0]), 0, 1)


def aprinde(noapte, zi, baza, cutii, revarsare):
    """The lit variant: in each box (tight round a window or a lantern, in px at 1920x1080) the warm panes of the day
    picture are lit amber, and their light spills on what is around them, showing its day texture (the wall, the
    posts, the ground), as at the lit tavern of Act 1."""
    h, w = zi.shape[:2]
    k = h / 1080.0
    lum = zi @ GRI
    geam = np.zeros((h, w), np.float32)
    aprins = noapte.copy()
    for cutie in cutii:
        x0, y0, x1, y1 = (float(v) for v in cutie.split(','))
        a, b, c, d = int(x0 / 1920 * w), int(y0 / 1080 * h), int(x1 / 1920 * w), int(y1 / 1080 * h)
        bz, bl = zi[b:d, a:c], lum[b:d, a:c]
        # the panes: the warmest part of the box (a window in the shade is dim by day, so relative to the box)
        cald = bz[..., 0] - bz[..., 2]
        prag = max(0.10, float(np.percentile(cald, 60)))
        m = np.clip((cald - prag) / 0.08, 0, 1) * np.clip((bl - 0.5 * float(np.percentile(bl, 90))) * 6.0, 0, 1)
        m = cv2.GaussianBlur(m.astype(np.float32), (0, 0), 0.8 * k)
        varf = max(1e-3, float(np.percentile(bl[m > 0.5], 90)) if (m > 0.5).any() else 0.5)
        chihlimbar = np.clip(bz * (0.80 / varf), 0, 1) * np.float32([1.0, 0.88, 0.62])
        aprins[b:d, a:c] = aprins[b:d, a:c] * (1 - m[..., None]) + chihlimbar * m[..., None]
        geam[b:d, a:c] = np.maximum(geam[b:d, a:c], m)
    # the spill: a tight glow and a wide one, multiplied by the day picture's own texture
    aproape = cv2.GaussianBlur(geam, (0, 0), 22 * k)
    departe = cv2.GaussianBlur(geam, (0, 0), 70 * k)
    lumina = np.clip(aproape * 2.2 + departe * 3.0, 0, 1) * revarsare
    textura = np.clip((baza @ GRI) / max(1e-3, float((baza @ GRI).mean())), 0.25, 1.8)
    cald = baza / np.maximum(baza.max(-1, keepdims=True), 1e-3) * np.float32([1.0, 0.72, 0.38])
    return np.clip(aprins + (lumina * textura)[..., None] * cald * 0.55 * (1 - geam[..., None]), 0, 1)


def main():
    ap = argparse.ArgumentParser(description='Noaptea unei imagini de zi, cu culorile unei perechi a Baumului.')
    ap.add_argument('zi')
    ap.add_argument('iesire')
    ap.add_argument('--pereche', nargs=2, required=True, metavar=('ZI_BAUM', 'NOAPTE_BAUM'))
    ap.add_argument('--netezeste', type=float, default=0.5)
    ap.add_argument('--tonuri', type=float, default=1.0)
    ap.add_argument('--stele', type=int, default=600)
    ap.add_argument('--luna')
    ap.add_argument('--luminat', action='append', default=[])
    ap.add_argument('--revarsare', type=float, default=1.0)
    ap.add_argument('--lumina', type=float)
    ap.add_argument('--rb', type=float)
    a = ap.parse_args()

    pz, pn = incarca(a.pereche[0], (960, 540)), incarca(a.pereche[1], (960, 540))
    vz = (pz[..., 3] > 0.9) & (pn[..., 3] > 0.9)
    pz, pn = pz[..., :3], pn[..., :3]
    tabel = invata(pz, pn, vz)
    lumina = a.lumina or float(pn[vz].max(-1).mean())
    rb = a.rb or float(pn[..., 0][vz].mean() / max(float(pn[..., 2][vz].mean()), 1e-6))
    pn_lum = pn @ GRI

    zi = incarca(a.zi)
    alfa = zi[..., 3]
    rgb = zi[..., :3]
    # a full frame (a zone) or a cut-out (a piece, a person); Act 1's palette pictures keep alpha at 252-253
    intreaga = bool((alfa > 0.9).mean() > 0.995)
    if intreaga:
        alfa = np.ones_like(alfa)
    cer, cer_liber = cerul(rgb) if intreaga else (np.zeros(alfa.shape, bool), np.zeros(alfa.shape, bool))
    vizibil = alfa > 0.9
    baza = netezeste_lumina(rgb, a.netezeste, cer | ~vizibil) if a.netezeste > 0 else rgb
    noapte = stinge(aplica(tabel, baza))

    # the tones of the pair's night: the ground and the sky apart
    cer_p = cerul(pz)[0] if intreaga else np.zeros(vz.shape, bool)
    noapte = ca_tonurile(noapte, vizibil & ~cer, pn_lum[vz & ~cer_p], a.tonuri)
    if intreaga and cer.mean() > 0.01 and cer_p.mean() > 0.01:
        noapte = ca_tonurile(noapte, cer, pn_lum[cer_p], a.tonuri, fara_varf=0.97)
        # the sky takes the tint of the pair's night sky, at its own luminance; clouds stay as lighter patches
        tenta = pn[cer_p].mean(0) / max(float(pn_lum[cer_p].mean()), 1e-6)
        moale = cv2.GaussianBlur(cer.astype(np.float32), (0, 0), 1.5)[..., None] * 0.85
        noapte = noapte * (1 - moale) + ((noapte @ GRI)[..., None] * tenta) * moale
    noapte = la_cifre(noapte, vizibil, lumina, rb)
    if intreaga:
        noapte = stele(noapte, cer_liber, a.stele)
        if a.luna:
            x, y, r = (float(v) for v in a.luna.split(','))
            noapte = luna(noapte, cer.astype(np.float32), x, y, r)
    tip = 'noapte' if intreaga else 'piesa_noapte'
    if a.luminat:
        noapte = aprinde(noapte, rgb, baza, a.luminat, a.revarsare)
        tip = 'noapte_luminata' if intreaga else 'piesa_noapte'
    out = np.dstack([noapte, alfa])
    Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGBA').convert(
        'RGB' if intreaga else 'RGBA').save(a.iesire)
    print(f'ținta: luminozitate {lumina:.2f}, roșu/albastru {rb:.2f} (din pereche, dacă n-au fost date)')
    mb.arata(a.iesire, mb.masoara(a.iesire, tip), tip)


if __name__ == '__main__':
    main()
