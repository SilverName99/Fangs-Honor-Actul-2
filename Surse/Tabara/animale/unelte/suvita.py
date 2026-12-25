# Șuvița roșie a birului, din coama lui Dâmb: un strat mic, străveziu, care cade exact peste fiecare desen al lui.
#
#   python -I -X utf8 Surse/Tabara/animale/unelte/suvita.py <folder>        straturile și desenele întregi, pentru joc
#
# Șuvița e chiar smocul legat de la coada zimbracului autorului („Rust-Red Lion Beast with Saddle Gear.png”), subțiat,
# muiat în roșu și legat cu un șiret negru, prins în coamă în spatele urechii. Desenele autorului nu se schimbă.
# The code's comments are in English, as in the rest of the project.
import os
import subprocess
import sys
import tempfile

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from animale_tabara import AUTOR, RAD, citeste, desfacut, gauss, inmultit, lin, lumina_, neted, peste, scrie, srgb  # noqa: E402

INSEUAT = AUTOR + 'Rust-Red Lion Beast with Saddle Gear.png'
FARA_SA = AUTOR + 'Majestic Reddish-Brown Ox Beast.png'
SMOC = (1150, 600, 1322, 920)          # the tail's tuft in the saddled drawing
K = 3                                  # it is bent and thinned at three times its size

# where it is tied and where its tip hangs, on each drawing: x, y of the knot, x, y of the tip, how wide it is
LOCURI = {
    'inseuat': (421, 203, 452, 360, 38),
    'fara_sa': (457, 205, 490, 366, 39),
    'treaz': (617, 196, 660, 370, 43),
    'doarme': (536, 436, 560, 600, 41),
}


# how much of the empty margin at the left and at the top Tools/img/om_la_loc.py cut off the pen's copies
TAIAT = {'inseuat': (15, 66), 'tanar': (30, 19)}


def smocul():
    """The author's own tuft, upright: the knot at the top middle, the tip at the bottom middle; dyed."""
    a = citeste(INSEUAT)[SMOC[1]:SMOC[3], SMOC[0]:SMOC[2]]
    h, w = a.shape[:2]
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    a[..., 3] *= neted(5, 11, y) * neted(8, 16, x - np.clip(30 - y, 0, 30) * 1.6)       # the tail's own skin over the knot, the hoof's hair at the left
    p = cv2.resize(inmultit(a), None, fx=K, fy=K, interpolation=cv2.INTER_CUBIC)
    h, w = p.shape[:2]
    # its middle line, straightened: from the knot (row 24) to the tip (row 306)
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    t = np.clip((y / K - 22) / 284, 0, 1)
    mijloc = (np.interp(t.ravel(), [0, 0.18, 0.4, 0.62, 0.82, 1], [115, 110, 108, 106, 94, 72]).reshape(t.shape)) * K
    p = cv2.remap(p, (x - w / 2 + mijloc).astype(np.float32), y, cv2.INTER_LINEAR)
    a = desfacut(p)
    l = lumina_(a[..., :3])[..., 0]
    l = np.clip((l - 0.24) / 0.58, 0, 1)
    # madder red, dark in the gaps between the hairs, a little orange where the light falls
    r = [np.interp(l, [0, 0.35, 0.7, 1], c) for c in ((0.095, 0.36, 0.60, 0.84), (0.012, 0.036, 0.078, 0.270), (0.016, 0.040, 0.066, 0.190))]
    rosu = np.dstack(r)
    # the paint is thicker at the tip, thinner at the knot, where the cream shows through
    y = np.mgrid[0:h, 0:w][0] / K
    subtire = (1 - neted(34, 74, y)) * 0.42
    rgb = rosu * (1 - subtire[..., None]) + a[..., :3] * np.float32([0.92, 0.55, 0.42]) * subtire[..., None]
    # the lace: two turns of black leather over the knot, round, darker where they go behind
    x = (np.mgrid[0:h, 0:w][1] - w / 2) / K
    arc = y - 19 + 2.2 * (x / 24) ** 2                              # (it goes round: a little bent)
    siret = neted(-11, -8.5, arc) * (1 - neted(8.5, 11, arc))
    tur = np.sqrt(np.clip(1 - ((np.mod(arc + 9.5, 9.5) - 4.75) / 4.75) ** 2, 0, 1))
    rot = np.sqrt(np.clip(1 - (x / 30) ** 2, 0, 1))
    piele = np.float32([0.175, 0.118, 0.088]) * (0.28 + 0.95 * tur * (0.35 + 0.65 * rot) + 0.35 * tur ** 6 * np.clip(1 - np.abs(x + 8) / 16, 0, 1))[..., None]
    rgb = rgb * (1 - siret[..., None]) + piele * siret[..., None]
    return np.dstack([np.clip(rgb, 0, 1), a[..., 3]])


def culoarea_coamei(ca, loc):
    """The mean colour (linear) of the cream hair in the light, round the lock's place."""
    h, w = ca.shape[:2]
    x0, y0, x1, y1, _ = loc
    lung = float(np.hypot(x1 - x0, y1 - y0))
    m = np.zeros((h, w), np.uint8)
    cv2.circle(m, (int(x0), int(y0 + 0.2 * lung)), int(0.75 * lung), 1, -1)
    c = lin(ca[..., :3])
    l = c @ np.float32([0.2126, 0.7152, 0.0722])
    mx, mn = ca[..., :3].max(-1), ca[..., :3].min(-1)
    balan = (m > 0) & (ca[..., 3] > 0.9) & ((mx - mn) / np.maximum(mx, 1e-3) < 0.62)
    return c[balan & (l > np.percentile(l[balan], 45))].mean(0)


CREM = np.float32([0.728, 0.396, 0.219])   # (what culoarea_coamei gives on the author's saddled drawing)
_smoc = None


def strat(forma, loc, ca=None, lat=1.0, par=None):
    """The lock on a clear picture as large as the drawing (forma: height, width). ca: that drawing, whose light it takes from
    the cream hair around it. lat: thinner when wet. par: the drawing whose mane falls over the knot."""
    global _smoc
    if _smoc is None:
        _smoc = smocul()
    h, w = forma
    x0, y0, x1, y1, gros = loc
    sh, sw = _smoc.shape[:2]
    lung = float(np.hypot(x1 - x0, y1 - y0))
    s = _smoc.copy()
    # from the drawing's pixels back to the lock's own: along it (t) and across it (u), a little bent
    yy, xx = np.mgrid[0:h * 2, 0:w * 2].astype(np.float32) / 2 + 0.25
    dx, dy = (x1 - x0) / lung, (y1 - y0) / lung
    t = ((xx - x0) * dx + (yy - y0) * dy) / lung
    u = (xx - x0) * -dy + (yy - y0) * dx
    u = u - 0.055 * lung * np.sin(np.clip(t, 0, 1) * np.pi * 1.35)
    mx = sw / 2 + u / (gros * lat) * 150 * K * -1
    my = (19 + t * 287) * K
    p = cv2.remap(inmultit(s), mx.astype(np.float32), my.astype(np.float32), cv2.INTER_AREA, borderMode=cv2.BORDER_CONSTANT)
    p = cv2.resize(gauss(p, 0.6), (w, h), interpolation=cv2.INTER_AREA)
    a = desfacut(p)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    t = ((xx - x0) * dx + (yy - y0) * dy) / lung
    a[..., 3] *= neted(-0.085, -0.060, t)
    if ca is not None:                                          # the light of the place
        k = np.clip(culoarea_coamei(ca, loc) / CREM, 0, 1.4)
        l0 = float(k @ np.float32([0.2126, 0.7152, 0.0722]))
        k = l0 * (0.45 + 0.55 * k / max(l0, 1e-3))              # its colour only half: a red stays red in the cold
        a[..., :3] = srgb(lin(a[..., :3]) * k * 1.12)
    # its own small shadow on the hair under it
    u = np.zeros((h, w, 4), np.float32)
    sh_ = gauss(np.roll(np.roll(a[..., 3], 3, 0), 3, 1), 3.2)
    u[..., 3] = 0.50 * sh_ * (1 - a[..., 3])
    a = peste(u, a)
    # the mane falls over its root: the bright hairs of the drawing itself, from just above, laid over the knot
    if par is not None:
        d = 0.095 * lung
        m = np.float32([[1, 0, 0.45 * d], [0, 1, d]])
        p = cv2.warpAffine(inmultit(par), m, (w, h), flags=cv2.INTER_CUBIC)
        p = desfacut(p)
        l = lumina_(p[..., :3])[..., 0]
        zona = np.exp(-(((xx - x0 + 1) / (0.62 * gros)) ** 4 + ((yy - y0 + 0.045 * lung) / (0.075 * lung)) ** 4))
        prag = np.percentile(l[zona > 0.5], (38, 78))
        p[..., 3] *= zona * neted(prag[0], prag[1], l) * 0.96
        a = peste(a, p)
    return a


def reteta(intrare, iesire, fisier):
    subprocess.run([sys.executable, '-I', '-X', 'utf8', RAD + '/Tools/img/om_la_loc.py', intrare, iesire, '--reteta', fisier], check=True, capture_output=True)


def pe_desen(cale, s, iesire):
    """The lock painted on the author's drawing, whose own edge is not touched by a single step of its alpha."""
    o = np.asarray(Image.open(cale).convert('RGBA')).copy()
    a = s[..., 3:4]
    rgb = o[..., :3] / np.float32(255)
    o[..., :3] = np.where(a > 0.002, np.round((rgb * (1 - a) + s[..., :3] * a) * 255), o[..., :3]).astype(np.uint8)
    Image.fromarray(o, 'RGBA').save(iesire)


def desprins(cu, fara, alfa):
    """The lock's own colour in a drawing whose light was changed after it was laid on: cu, with it; fara, without."""
    a = alfa[..., None]
    c = (cu[..., :3] * cu[..., 3:] - fara[..., :3] * fara[..., 3:] * (1 - a)) / np.maximum(a, 1e-3)
    return np.dstack([np.clip(np.where(a > 0.02, c, 0), 0, 1), alfa])


def main(out):
    os.makedirs(out, exist_ok=True)
    with tempfile.TemporaryDirectory() as lucru:                                # (nothing of the work in between is left behind)
        straturile(out, lucru.replace('\\', '/'))


def straturile(out, lucru):
    N = RAD + '/Surse/Satuc/nou/oameni/'
    gata = []
    # the author's two drawings: the saddled one (Dâmb's card, his round face) and the free one
    for nume, cale in (('inseuat', INSEUAT), ('fara_sa', FARA_SA)):
        o = citeste(cale)
        s = strat(o.shape[:2], LOCURI[nume], par=o)
        s[..., 3] *= np.clip(o[..., 3] * 1.2, 0, 1)                             # (never off the animal)
        scrie(s, f'{out}/strat_{nume}.png')
        pe_desen(cale, s, f'{lucru}/{nume}_cu.png')
        gata.append(nume)
        # the pen's copies: the same recipes, over the drawing with the lock
        ce = 'inseuat' if nume == 'inseuat' else 'tanar'
        baza = f'{N}zimbrac_{ce}_tarc.png'
        reteta(f'{lucru}/{nume}_cu.png', f'{lucru}/{ce}_tarc.png', N + 'zimbrac_tarc.txt')
        lumini = [('', baza, f'{lucru}/{ce}_tarc.png')]
        if ce == 'inseuat':
            for l in ('amurg', 'noapte'):
                reteta(f'{lucru}/{ce}_tarc.png', f'{lucru}/{ce}_tarc_{l}.png', f'{N}zimbrac_tarc_{l}.txt')
                lumini.append(('_' + l, f'{N}zimbrac_{ce}_tarc_{l}.png', f'{lucru}/{ce}_tarc_{l}.png'))
        for sufix, fara, cu in lumini:
            f, c = citeste(fara), citeste(cu)
            assert f.shape == c.shape, (f.shape, c.shape)
            dx, dy = TAIAT[ce]                                                   # (the tool trims the empty margins)
            st = desprins(c, f, s[dy:dy + f.shape[0], dx:dx + f.shape[1], 3])
            scrie(st, f'{out}/strat_{ce}_tarc{sufix}.png')
            scrie(peste(f, st), f'{out}/zimbrac_{ce}_tarc{sufix}_suvita.png')
            gata.append(ce + '_tarc' + sufix)
    # his round face in the interface (c5_imagini/taie.py: the box 0,170 – 540,710 of the saddled drawing, at 512)
    s = Image.open(f'{out}/strat_inseuat.png').crop((0, 170, 540, 710))
    p = cv2.resize(inmultit(np.asarray(s).astype(np.float32) / 255), (512, 512), interpolation=cv2.INTER_AREA)
    scrie(desfacut(p), f'{out}/damb_cap_suvita.png')
    print('gata:', ', '.join(gata + ['damb_cap']))


if __name__ == '__main__':
    if len(sys.argv) < 2:
        print(open(__file__, encoding='utf-8').read().split('import os')[0])
    else:
        main(sys.argv[1].rstrip('/'))
