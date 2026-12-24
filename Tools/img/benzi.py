"""The button bands of Act 2 (24 December 2026; asked by the author: the navy band with pointed ends was on every
button). Four families now, each with its role (decided in the main session), all in materials of Act 1's interface:

  NUME     Banda.png, the navy band, as it was: names, labels and titles (not buttons);
  ALEGERE  BandaAlegere.png, a scroll strip of Act 1's parchment: a choice among several (the options of an event);
  FAPTA    BandaFapta.png, a strap of oxblood leather with bronze caps: a button that does something;
  INCHIDE  Act 1's wooden plaque with the gold rope (Assets/Resources/Actul1/ui_hud_placuta.png): "Închide", "Înapoi".

This tool cuts the two new bands from the pictures generated with Nano Banana 3 after Act 1's own pieces (kept
untouched in Surse/Revizie25dec/butoane/generate; the recipe is in the README.md beside them) and draws, from the
silhouettes, the glow lit under the mouse for the three bands (<band>Sub.png: only the glow, with a margin around).

A band is drawn by the game as a sliced image: its two ends keep their size (the border of Surse/interfata.txt,
140 px, divided by the multiplier) and the middle is stretched or squeezed along x. So, from a generated band:
  - it is cut to what shows and brought to its height (the bands are 1024 px wide, like Banda.png);
  - its two ends stay as they were painted (the scroll's rolls and flourishes, the bronze caps);
  - its middle is rebuilt so that stretching does not show: the band's own cross-section (the median of every row:
    the paper or the leather, its darker edges, the gold lines), the soft mottling of the painted middle without its
    creases and patterns, and its painted grain; the deckled edges of the paper are calmed to long, low waves;
  - between an end and the middle the two are mixed over a ramp that ends before the border, so everything the game
    stretches is the rebuilt part;
  - the colour of the transparent pixels is taken from the nearest opaque one (no halo when the image is filtered).

    python Tools/img/benzi.py              the five pieces, into Assets/Art/Interfata/Panou (Unity makes the .meta)
    python Tools/img/benzi.py <folder>     the same pieces into another folder, for trials

Needs numpy, Pillow and OpenCV. The proofs (the bands at every size the game uses, over real captures) are drawn by
Surse/Revizie25dec/butoane/machete.py, with felie() from here: the same slicing as Unity's.
"""
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
GENERATE = os.path.join(ROOT, 'Surse', 'Revizie25dec', 'butoane', 'generate')
PANOU = os.path.join(ROOT, 'Assets', 'Art', 'Interfata', 'Panou')

LATIME = 1024      # every band is as wide as Banda.png
BORDURA = 140      # the 9-slice border on the left and on the right, in pixels of the piece (as Banda.png)
MARGINE = 24       # the glow's margin on every side of the band, in pixels of the piece

# The two new bands. For each:
#   sursa     the generated picture kept (the others, and why, are in the README of the recipe);
#   inaltime  the height of the piece (the game asks for 93..104 px at 1024 px of width);
#   rampa     where an end stops and the rebuilt middle begins, in pixels from that end: before the first number the
#             band is as painted, after the second it is the rebuilt middle (the second stays under BORDURA);
#   pete      the mottling kept in the middle: (the blur that takes the creases and patterns out, how much stays);
#   graunte   the fine grain kept in the middle, the painted one: (its size in pixels, how much stays); what stands
#             out of it (a crease's bright line) is cut down to the grain;
#   zimti     the deckle left on the long edges of the middle, in pixels (0 = straight edges, for the leather);
#   adanc     how far inside an edge the calming of the deckle reaches (it stops before the gold line).
BENZI = {
    'BandaAlegere': dict(sursa='alegere_gen_3.png', inaltime=104, rampa=(70, 132), pete=(3.0, 0.9), graunte=(2.0, 1.0),
                         zimti=1.8, adanc=6.0),
    'BandaFapta': dict(sursa='fapta_gen_2.png', inaltime=100, rampa=(70, 130), pete=(8.0, 0.5), graunte=(1.0, 1.0),
                       zimti=0.0, adanc=5.0),
}

# The glow under the mouse, as Act 1's buttons light up (ui_hud_buton_hover, ui_lupta_buton_hover, ui_alegere_hover:
# a warm gold halo, #f5a83f..#fac256, with a pale core on the edge). The project blends in linear colour space, where
# a light overlay comes out stronger than in an image viewer: the strengths below are what the eye should see, and
# the alpha written is that to the power 2.2 (the same look after a linear blend over a dark ground).
#   afara     outside the band: (strength on the edge, how far it reaches in pixels of the piece, how fast it falls);
#   inauntru  inside the band: (strength on the edge, how far it reaches);
#   miez      the pale line on the edge: (strength, half its width).
HALOU = (255, 184, 74)      # #ffb84a
MIEZ = (255, 232, 170)      # the pale line on the edge itself
STRALUCIRE = dict(afara=(0.66, 7.0, 1.2), inauntru=(0.38, 2.8), miez=(0.30, 1.1))


# ---------------------------------------------------------------------------------------------------------------
# pictures: colour kept apart from alpha (never premultiplied on disk), float32 0..1

def sangereaza(c, a, prag=0.2):
    """The colour of the (almost) transparent pixels becomes that of the nearest pixel that shows."""
    ascuns = (a <= prag).astype(np.uint8)
    if not ascuns.any() or ascuns.all():
        return c
    _, etichete = cv2.distanceTransformWithLabels(ascuns, cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
    plat = etichete.reshape(-1)
    bune = np.flatnonzero(ascuns.reshape(-1) == 0)
    lut = np.zeros(int(plat.max()) + 1, np.int64)
    lut[plat[bune]] = bune
    return c.reshape(-1, 3)[lut[plat]].reshape(c.shape)


def desparte(pm):
    """Premultiplied RGBA -> colour (bled into the transparent pixels) and alpha."""
    a = np.clip(pm[:, :, 3], 0.0, 1.0)
    c = np.clip(pm[:, :, :3] / np.maximum(a, 1e-4)[:, :, None], 0.0, 1.0)
    return sangereaza(c, a), a


def uneste(c, a):
    return np.dstack([c * a[:, :, None], a]).astype(np.float32)


def incarca(cale, inaltime=None):
    """A picture cut to what shows and, if asked, scaled to a height: colour and alpha."""
    im = np.asarray(Image.open(cale).convert('RGBA')).astype(np.float32) / 255.0
    ys, xs = np.nonzero(im[:, :, 3] > 12 / 255.0)
    im = im[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    pm = im.copy()
    pm[:, :, :3] *= pm[:, :, 3:4]
    if inaltime is not None and inaltime != pm.shape[0]:
        latime = int(round(pm.shape[1] * inaltime / pm.shape[0]))
        pm = cv2.resize(pm, (latime, inaltime), interpolation=cv2.INTER_AREA)
    return desparte(pm)


def scrie(cale, c, a):
    rgba = np.dstack([sangereaza(c, a, 0.004), a])
    Image.fromarray(np.clip(rgba * 255.0 + 0.5, 0, 255).astype(np.uint8), 'RGBA').save(cale)


def lumina(c):
    return 0.2126 * c[..., 0] + 0.7152 * c[..., 1] + 0.0722 * c[..., 2]


# ---------------------------------------------------------------------------------------------------------------
# the long edges of a band

def margini(a):
    """Where every column's alpha crosses one half, from above and from below (fractions of a pixel)."""
    h, w = a.shape
    plin = a >= 0.5
    col = np.arange(w)
    y1 = plin.argmax(0)
    y0 = np.maximum(y1 - 1, 0)
    d = np.maximum(a[y1, col] - a[y0, col], 1e-4)
    sus = y1 - np.where(y1 > 0, np.clip((a[y1, col] - 0.5) / d, 0, 1), 0.0)
    y1 = h - 1 - plin[::-1].argmax(0)
    y2 = np.minimum(y1 + 1, h - 1)
    d = np.maximum(a[y1, col] - a[y2, col], 1e-4)
    jos = y1 + np.where(y1 < h - 1, np.clip((a[y1, col] - 0.5) / d, 0, 1), 0.0)
    return sus.astype(np.float32), jos.astype(np.float32)


def muta_marginile(pm, ds, dj, sus, jos, ms, mj, adanc):
    """Moves the top edge of every column by ds[x] pixels and its bottom edge by dj[x] (down is positive). The shift
    is whole from the column's own edge outwards and fades to nothing `adanc` pixels inside the band's usual edge
    (ms, mj), so the lines painted inside stay where they are."""
    h, w = pm.shape[:2]
    y = np.arange(h, dtype=np.float32)[:, None]
    lim = 0.45 * (adanc - 1.0)                       # the rows never fold over each other
    ds = np.clip(ds, -lim, lim)[None, :]
    dj = np.clip(dj, -lim, lim)[None, :]
    ws = np.clip((ms + adanc - y) / np.maximum(ms + adanc - (sus[None, :] + 1.0), 1.0), 0.0, 1.0)
    wj = np.clip((y - (mj - adanc)) / np.maximum((jos[None, :] - 1.0) - (mj - adanc), 1.0), 0.0, 1.0)
    mapy = (y - ws * ds - wj * dj).astype(np.float32)
    mapx = np.ascontiguousarray(np.broadcast_to(np.arange(w, dtype=np.float32)[None, :], (h, w)))
    return np.clip(cv2.remap(pm, mapx, mapy, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE), 0.0, 1.0)


def treapta(t):
    t = np.clip(t, 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


# ---------------------------------------------------------------------------------------------------------------
# a band: the ends as painted, the middle rebuilt

def banda(nume, spec, spune=print):
    c, a = incarca(os.path.join(GENERATE, spec['sursa']), spec['inaltime'])
    h, w = a.shape
    r0, r1 = spec['rampa']
    assert r1 < BORDURA, 'the rebuilt middle must begin before the border'
    x = np.arange(w, dtype=np.float32)
    amestec = treapta((np.minimum(x, w - 1 - x) - r0) / (r1 - r0))       # 0 at the ends, 1 over the middle
    mijloc = slice(r1, w - r1)
    yy = np.arange(h, dtype=np.float32)

    # the long edges: straightened little by little from the end of an ornament to the middle; and straightened
    # whole, to read the band's cross-section with its dark rim still crisp
    sus, jos = margini(a)
    ms, mj = float(np.median(sus[mijloc])), float(np.median(jos[mijloc]))
    pm = uneste(c, a)
    drept = pm
    if spec['zimti'] > 0:
        drept = muta_marginile(pm, ms - sus, mj - jos, sus, jos, ms, mj, spec['adanc'])
        pm = muta_marginile(pm, amestec * (ms - sus), amestec * (mj - jos), sus, jos, ms, mj, spec['adanc'])
    cs, as_ = desparte(pm)
    cd, ad = desparte(drept)

    # the cross-section of the band, and what the painted middle has over it: soft mottling and fine grain
    pc = np.median(cd[:, mijloc], axis=1)               # h x 3
    pa = np.median(ad[:, mijloc], axis=1)               # h
    rest = (cd - pc[:, None, :]).astype(np.float32)
    sigma, cat = spec['pete']
    pete = cv2.GaussianBlur(cv2.medianBlur(rest, 5), (0, 0), sigma) * cat
    # (the mottling only well inside the band: near an edge the dark rim follows the edge, not the stains)
    pete *= treapta((np.minimum(yy - ms, mj - yy) - 2.0) / max(spec['adanc'], 1.0))[:, None, None]
    marime, cat = spec['graunte']
    fin = rest - cv2.GaussianBlur(rest, (0, 0), marime)
    miez = fin[int(ms + spec['adanc'] + 3):int(mj - spec['adanc'] - 3), mijloc].reshape(-1, 3)
    tarie = 1.4826 * np.median(np.abs(miez - np.median(miez, axis=0)), axis=0)
    fin = np.clip(fin, -2.5 * tarie, 2.5 * tarie) * cat
    fin *= treapta((np.minimum(yy - ms, mj - yy) + 0.5) / 1.5)[:, None, None]

    # everything on the final canvas: the ends one to one, the middle between them at its new width (the mottling
    # stretched or squeezed to it; the grain kept at its size, with a stretch of it mirrored or left out)
    xf = np.arange(LATIME, dtype=np.float32)
    xs = np.where(xf < r1, xf, np.where(xf >= LATIME - r1, xf - (LATIME - w),
                                        r1 + (xf - r1) * (w - 2.0 * r1) / (LATIME - 2.0 * r1))).astype(np.float32)
    mapx = np.ascontiguousarray(np.broadcast_to(xs[None, :], (h, LATIME)))
    mapy = np.ascontiguousarray(np.broadcast_to(yy[:, None], (h, LATIME)))
    pe_canava = lambda img: cv2.remap(np.ascontiguousarray(img, dtype=np.float32), mapx, mapy, cv2.INTER_LINEAR, borderMode=cv2.BORDER_REPLICATE)
    cs, as_, pete = pe_canava(cs), pe_canava(as_), pe_canava(pete)
    lipsa = LATIME - w
    if lipsa >= 0:
        inapoi = lipsa // 2
        s1 = w // 2 + inapoi // 2
        idx = np.concatenate([np.arange(0, s1), np.arange(s1 - 1, s1 - 1 - inapoi, -1), np.arange(s1 - (lipsa - inapoi), w)])
    else:
        idx = np.concatenate([np.arange(0, LATIME // 2), np.arange(w - (LATIME - LATIME // 2), w)])
    fin = fin[:, idx]
    amestec = treapta((np.minimum(xf, LATIME - 1 - xf) - r0) / (r1 - r0))

    refacut = pc[:, None, :] + pete + fin
    t = amestec[None, :, None]
    cf = np.clip(cs * (1.0 - t) + refacut * t, 0.0, 1.0)
    af = np.clip(as_ * (1.0 - amestec[None, :]) + pa[:, None] * amestec[None, :], 0.0, 1.0)

    # what the ends hold: the last column, from each end, that is not the plain band
    abatere = np.maximum(np.abs(lumina(cf) - lumina(refacut)).max(0), np.abs(af - pa[:, None]).max(0) * 0.5)
    ornament = int(max(np.flatnonzero(abatere[:LATIME // 2] > 0.10).max(initial=0),
                       LATIME - 1 - np.flatnonzero(abatere[LATIME // 2:] > 0.10).min(initial=LATIME // 2) - LATIME // 2)) + 1
    assert ornament <= BORDURA, f'{nume}: an ornament reaches {ornament} px, beyond the border of {BORDURA}'

    # the calm deckle of the middle: the paper's own, only its long waves and at most `zimti` pixels
    if spec['zimti'] > 0:
        def val(e, m):
            d = np.zeros(w, np.float32)
            d[r0:w - r0] = e[r0:w - r0] - m
            d = cv2.GaussianBlur(d[None, :], (0, 0), 10.0)[0]
            d *= spec['zimti'] / max(float(np.abs(d[mijloc]).max()), 1e-3)
            return np.clip(np.interp(xs, np.arange(w), d), -spec['zimti'], spec['zimti']).astype(np.float32) * amestec
        drept_s = np.full(LATIME, ms, np.float32)
        drept_j = np.full(LATIME, mj, np.float32)
        cf, af = desparte(muta_marginile(uneste(cf, af), val(sus, ms), val(jos, mj), drept_s, drept_j, ms, mj, spec['adanc']))

    corp = pa >= 0.5
    spune(f'{nume}: {LATIME}x{h}, din {spec["sursa"]} ({w}x{h} la scara piesei); ce nu e bandă simplă ține {ornament} px de la '
          f'fiecare capăt, mijlocul refăcut începe la {r1} px (bordura {BORDURA}); corpul benzii între y={int(np.argmax(corp))} '
          f'și y={int(h - np.argmax(corp[::-1]))} ({int(corp.sum())} px din {h}); grăunte {float(tarie.mean()) * 255:.1f}/255')
    return cf, af


# ---------------------------------------------------------------------------------------------------------------
# the glow under the mouse, around a silhouette

def stralucire(a, margine=MARGINE):
    """Only the glow: a warm rim strongest on the edge, fading outwards over the margin and a little inwards;
    transparent in the middle of the band and at the picture's border. The band's place is inside the margin."""
    k = 4                                                               # distances measured on a finer grid
    h, w = a.shape
    mare = cv2.copyMakeBorder(a, margine, margine, margine, margine, cv2.BORDER_CONSTANT, value=0)
    fin = cv2.resize(mare, None, fx=k, fy=k, interpolation=cv2.INTER_CUBIC) >= 0.5
    afara = cv2.distanceTransform((~fin).astype(np.uint8), cv2.DIST_L2, 5) / k      # 0 inside, grows outwards
    inauntru = cv2.distanceTransform(fin.astype(np.uint8), cv2.DIST_L2, 5) / k      # 0 outside, grows inwards
    ta, sa, ea = STRALUCIRE['afara']
    ti, si = STRALUCIRE['inauntru']
    tm, sm = STRALUCIRE['miez']
    s = np.where(fin, -inauntru, afara)
    halou = np.where(fin, ti * np.exp(-inauntru / si), ta * np.exp(-(afara / sa) ** ea))
    miez = tm * np.exp(-(s / sm) ** 2)
    # nothing at the picture's border, whatever the numbers above
    stinge = treapta((margine - afara) / 5.0)
    vazut = np.clip((halou + miez) * stinge, 0.0, 0.92)
    cat_miez = np.clip(miez / np.maximum(halou + miez, 1e-4), 0.0, 1.0)[:, :, None]
    culoare = (np.float32(HALOU) * (1.0 - cat_miez) + np.float32(MIEZ) * cat_miez) / 255.0
    alfa = vazut ** 2.2                                                  # see STRALUCIRE: the project blends in linear
    pm = np.dstack([culoare * alfa[:, :, None], alfa]).astype(np.float32)
    pm = cv2.resize(pm, (w + 2 * margine, h + 2 * margine), interpolation=cv2.INTER_AREA)
    a2 = pm[:, :, 3]
    c2 = np.broadcast_to(np.float32(HALOU) / 255.0, pm[:, :, :3].shape).copy()
    vad = a2 > 1e-3
    c2[vad] = np.clip(pm[:, :, :3][vad] / a2[vad][:, None], 0.0, 1.0)
    return c2, a2


# ---------------------------------------------------------------------------------------------------------------
# the band as the game draws it (UnityEngine.UI.Image, Sliced, with borders only on the left and right)

def redimensioneaza(pm, latime, inaltime):
    """Each axis on its own: averaged when it shrinks (as the mipmaps and the anisotropic filter do), linear when it
    grows (as the screen does)."""
    h, w = pm.shape[:2]
    if latime != w:
        pm = cv2.resize(pm, (latime, h), interpolation=cv2.INTER_AREA if latime < w else cv2.INTER_LINEAR)
    if inaltime != h:
        pm = cv2.resize(pm, (latime, inaltime), interpolation=cv2.INTER_AREA if inaltime < h else cv2.INTER_LINEAR)
    return pm


def felie(c, a, latime, inaltime, multiplicator, bordura=BORDURA, scara=1.0):
    """A band drawn `latime` x `inaltime` canvas units at a pixelsPerUnitMultiplier: the two ends keep bordura /
    multiplicator units (shrunk together when the button is narrower than both), the middle takes what is left, the
    height is the button's. `scara` = screen pixels per canvas unit (1 at 1920x1080). Returns premultiplied RGBA."""
    h, w = a.shape
    W, H = max(1, int(round(latime * scara))), max(1, int(round(inaltime * scara)))
    cap = bordura / multiplicator * scara
    if 2 * cap > W:
        cap = W / 2.0
    cap = min(int(round(cap)), W // 2)
    pm = uneste(c, a)

    def bucata(x0, x1, lat):
        if lat <= 0:
            return np.zeros((H, 0, 4), np.float32)
        return redimensioneaza(pm[:, x0:x1], lat, H)

    return np.concatenate([bucata(0, bordura, cap), bucata(bordura, w - bordura, W - 2 * cap), bucata(w - bordura, w, cap)], axis=1)


def main():
    out = sys.argv[1] if len(sys.argv) > 1 else PANOU
    os.makedirs(out, exist_ok=True)
    forme = {}
    for nume, spec in BENZI.items():
        c, a = banda(nume, spec)
        scrie(os.path.join(out, nume + '.png'), c, a)
        forme[nume] = a
    # the navy band stays as it is; only its glow is new
    forme['Banda'] = incarca(os.path.join(PANOU, 'Banda.png'))[1]
    for nume, a in forme.items():
        c2, a2 = stralucire(a)
        scrie(os.path.join(out, nume + 'Sub.png'), c2, a2)
        print(f'{nume}Sub: {a2.shape[1]}x{a2.shape[0]} (banda de {a.shape[1]}x{a.shape[0]} + {MARGINE} px pe fiecare latură)')


if __name__ == '__main__':
    main()
