"""Takes a picture painted on a flat grey ground (128) off it, with clean edges.

The image models that paint best over a picture of ours (Nano Banana 3) give no see-through ground: the picture goes to them
on flat grey and comes back on it. Here each pixel at an edge is told apart: how much of it is the thing, and the thing's own
colour there (the nearest one a few pixels inside it), so that no pale or grey rim is left on a dark ground.

    python Tools/img/de_pe_gri.py in.png out.png [--cutie x0,y0,x1,y1] [--mare 700] [--margine 3] [--arie 150]
                                  [--par x0,y0,x1,y1 ...] [--tine x0,y0,x1,y1 ...] [--fara-gri]

--cutie: only this part of the picture (a sheet with more things); --mare: how many pixels the longer side has at the end;
--margine: the empty pixels left around it; --arie: a patch as grey as the ground is ground (a hole, the air between an arm
and the body) if it has at least so many pixels, else it belongs to the thing (a gleam of steel); --par: boxes with hair or
threads, where every gap is ground, however small; --tine: boxes where nothing is ground; --fara-gri: the thing has no grey
of its own (cloth, wood, paper), so whatever is grey is ground, though it came out a little lighter or darker (small holes).

Also a module: `from de_pe_gri import de_pe_gri, micsoreaza` (pumn_torta.py, obiecte_poveste.py).
"""
import argparse

import cv2
import numpy as np
from PIL import Image


def de_pe_gri(im, arie=150, par=(), tine=(), fara_gri=False, prag=9.0, miez=3):
    """im: RGB, 0..255. Returns the colour (0..255) and how much of it is there (0..1), both float32."""
    im = np.asarray(im)[..., :3].astype(np.float32)
    colt = im[:max(8, im.shape[0] // 40), :max(8, im.shape[1] // 40)].reshape(-1, 3)
    g = np.median(colt, 0)                          # the ground as it came out, about 128
    d = np.sqrt(((im - g) ** 2).sum(2))
    n, et, st, _ = cv2.connectedComponentsWithStats((d < prag).astype(np.uint8), connectivity=4)
    mari = np.zeros(n, bool)
    mari[1:] = st[1:, cv2.CC_STAT_AREA] >= arie
    sol = mari[et]
    for x0, y0, x1, y1 in tine:
        sol[y0:y1, x0:x1] = False
    rar = np.zeros(sol.shape, bool)
    for x0, y0, x1, y1 in par:
        rar[y0:y1, x0:x1] = True
    sol |= rar & (d < 2.6 * prag)
    if fara_gri:
        sol |= (np.ptp(im - g, axis=2) < 16) & (np.abs((im - g).mean(2)) < 34)
    # the thing's own colour near its edge: the nearest one a few pixels inside it
    plin = (cv2.dilate(sol.astype(np.uint8), np.ones((3, 3), np.uint8)) == 0).astype(np.uint8)
    miezul = cv2.erode(plin, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * miez + 1,) * 2))
    if not miezul.any():
        miezul = plin
    _, lab = cv2.distanceTransformWithLabels(1 - miezul, cv2.DIST_L2, 5, labelType=cv2.DIST_LABEL_PIXEL)
    y, x = np.where(miezul > 0)
    care = np.zeros(lab.max() + 1, np.int64)
    care[lab[y, x]] = np.arange(len(y))
    F = cv2.GaussianBlur(im, (0, 0), 1.0)[y[care[lab]], x[care[lab]]]
    # how much of the way from the ground to that colour the pixel has gone
    v = F - g
    a = ((im - g) * v).sum(2) / np.maximum((v ** 2).sum(2), 900.0)
    a = np.where(rar, np.maximum(a, d / 110.0), a)  # (a bright hair over a dull neighbour: how far it is from the ground)
    a = np.clip((a - 0.04) / 0.92, 0, 1)
    a[(miezul > 0) & ~(rar & (d < 60))] = 1
    a[cv2.dilate((~sol).astype(np.uint8), np.ones((3, 3), np.uint8)) == 0] = 0
    # its colour without the ground's; where little of it is there it can't be told, so the neighbour's
    C = np.clip((im - (1 - a[..., None]) * g) / np.maximum(a[..., None], 0.08), 0, 255)
    w = np.where(rar, (a - 0.15) / 0.35, (a - 0.5) / 0.45).clip(0, 1)[..., None]
    return (C * w + F * (1 - w)).astype(np.float32), a.astype(np.float32)


def micsoreaza(C, a, w, h):
    """The two at another size: the see-through pixels' colour doesn't creep in."""
    p = cv2.resize(np.dstack([C * a[..., None], a]).astype(np.float32), (w, h), interpolation=cv2.INTER_AREA)
    return np.where(p[..., 3:] > 1e-4, p[..., :3] / np.maximum(p[..., 3:], 1e-4), 0), p[..., 3]


def imagine(C, a):
    return Image.fromarray(np.dstack([C, a * 255]).round().clip(0, 255).astype(np.uint8), "RGBA")


def taiat(C, a, mare=0, margine=3):
    """Cut to what is seen of it, `mare` pixels on the longer side, with an empty margin."""
    y, x = np.where(a > 0.03)
    C, a = C[y.min():y.max() + 1, x.min():x.max() + 1], a[y.min():y.max() + 1, x.min():x.max() + 1]
    if mare:
        k = (mare - 2 * margine) / max(a.shape)
        C, a = micsoreaza(C, a, max(1, round(a.shape[1] * k)), max(1, round(a.shape[0] * k)))
    return imagine(np.pad(C, ((margine,) * 2, (margine,) * 2, (0, 0)), mode="edge"), np.pad(a, margine))


def cutie(s):
    return [int(v) for v in s.split(",")]


if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("intra")
    ap.add_argument("iese")
    ap.add_argument("--cutie", type=cutie)
    ap.add_argument("--mare", type=int, default=0)
    ap.add_argument("--margine", type=int, default=3)
    ap.add_argument("--arie", type=int, default=150)
    ap.add_argument("--par", type=cutie, action="append", default=[])
    ap.add_argument("--tine", type=cutie, action="append", default=[])
    ap.add_argument("--fara-gri", action="store_true")
    o = ap.parse_args()
    poza = Image.open(o.intra).convert("RGB")
    if o.cutie:
        poza = poza.crop(o.cutie)
    r = taiat(*de_pe_gri(poza, o.arie, o.par, o.tine, o.fara_gri), o.mare, o.margine)
    r.save(o.iese)
    print(f"{o.iese}: {r.width}x{r.height}")
