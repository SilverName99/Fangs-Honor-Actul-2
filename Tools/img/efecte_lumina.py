"""Prepares the light effects of the fight (Elian's powers) from the generated images in Surse/Efecte/lumina:
light on black (the ray, the flash, the stream; the shield is the author's, drawn with transparency, and made light on
black here), shown in the game so that they add themselves to what is
behind (shader FangsHonor/Lumina), and two images with transparency (the burnt mark, the blinded sign).

- light on black: the near-black is pressed to black (so it adds nothing), the image is cut to its light and made smaller;
  the stream fades at both ends, the ray at its top;
- the burnt mark: its light sandy ring fades away towards the edge, so only the charred middle and its embers stay;
- the blinded sign: cut to what shows and made 256 px wide.

Usage (from the project folder):
  python Tools/img/efecte_lumina.py
"""
import os
import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(ROOT, 'Surse', 'Efecte', 'lumina')
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Efecte', 'Lumina')


def negru(a, prag=10):
    """Light on black: near-black to black, the rest stretched back to full."""
    a = a.astype(np.float32)
    a = np.clip((a - prag) / (255 - prag), 0, 1) * 255
    return a


def taie_lumina(a, prag=6, margine=16):
    l = a[:, :, :3].max(axis=2)
    ys, xs = np.nonzero(l > prag)
    y0, y1 = max(0, ys.min() - margine), min(a.shape[0], ys.max() + margine + 1)
    x0, x1 = max(0, xs.min() - margine), min(a.shape[1], xs.max() + margine + 1)
    return a[y0:y1, x0:x1]


def salveaza(a, nume, latime=None, inaltime=None):
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA' if a.shape[2] == 4 else 'RGB').convert('RGBA')
    if latime:
        im = im.resize((latime, round(latime * im.height / im.width)), Image.LANCZOS)
    elif inaltime:
        im = im.resize((round(inaltime * im.width / im.height), inaltime), Image.LANCZOS)
    os.makedirs(OUT, exist_ok=True)
    im.save(os.path.join(OUT, nume))
    print(nume, im.size)


def lumina(src):
    a = np.array(Image.open(os.path.join(SRC, src)).convert('RGB'))
    return negru(a)


def main():
    # the ray falling from above: fades in at its top, so its end above the screen is soft
    a = lumina('raza.png')
    h = a.shape[0]
    a *= np.clip(np.arange(h) / (h * 0.08), 0, 1)[:, None, None]
    salveaza(a, 'Raza.png', inaltime=1360)

    # the shield of light: the author's, from Act 1 (Surse/Elian/elian_scutul.png, asked by the author on 14 December
    # 2026, in place of the generated one, Surse/Efecte/lumina/scut.png): drawn with transparency, so it becomes light on
    # black by its colour times its opacity; cut to its light
    a = np.array(Image.open(os.path.join(ROOT, 'Surse', 'Elian', 'elian_scutul.png')).convert('RGBA')).astype(np.float32)
    a = a[:, :, :3] * (a[:, :, 3:4] / 255.0)
    salveaza(taie_lumina(a), 'Scut.png', inaltime=900)

    # Kaia's glaive in flight (asked by the author: the Act 1 drawing, Surse/Kaia/kaia_glaive.png): an image with
    # transparency, not light; cut to what shows
    g = np.array(Image.open(os.path.join(ROOT, 'Surse', 'Kaia', 'kaia_glaive.png')).convert('RGBA')).astype(np.float32)
    ys, xs = np.nonzero(g[:, :, 3] > 8)
    salveaza(g[ys.min():ys.max() + 1, xs.min():xs.max() + 1], 'Glaive.png', latime=320)

    # Finn's throwing knife in flight (asked by the author: the Act 1 drawing, Surse/Finn/finn_cutit_act1.png, from
    # "Actul 1/Personaje/Finn/cutit_aruncat.png"): its faint haze round it goes (alpha under 24), then cut to what shows;
    # it lies flat, its tip to the right
    c = np.array(Image.open(os.path.join(ROOT, 'Surse', 'Finn', 'finn_cutit_act1.png')).convert('RGBA')).astype(np.float32)
    c[:, :, 3] = np.where(c[:, :, 3] < 24, 0, c[:, :, 3])
    ys, xs = np.nonzero(c[:, :, 3] > 0)
    salveaza(c[max(0, ys.min() - 2):ys.max() + 3, max(0, xs.min() - 2):xs.max() + 3], 'Cutit.png', latime=320)

    # the smoke of Finn's Pas în umbră (generated, Surse/Efecte/lumina/fum.png): white smoke on black becomes white with
    # its brightness as opacity, so the game can tint it dark; it fades out towards the frame's edges and is cut to it
    f = np.array(Image.open(os.path.join(SRC, 'fum.png')).convert('RGB')).astype(np.float32)
    l = f.max(axis=2)
    alfa = np.clip((l - 12.0) / (150.0 - 12.0), 0, 1)   # its brightest wisps (~150 and up) fully opaque
    h, w = alfa.shape
    yy, xx = np.mgrid[0:h, 0:w]
    margine = np.minimum(np.minimum(xx, w - 1 - xx) / (w * 0.08), np.minimum(yy, h - 1 - yy) / (h * 0.06))
    alfa *= np.clip(margine, 0, 1)
    ys, xs = np.nonzero(alfa > 0.02)
    a = np.dstack([np.full_like(alfa, 255), np.full_like(alfa, 255), np.full_like(alfa, 255), alfa * 255])
    salveaza(a[max(0, ys.min() - 8):ys.max() + 9, max(0, xs.min() - 8):xs.max() + 9], 'Fum.png', inaltime=900)

    # the hunter's sign (Semnul vânătoarei): the crosshair from the author's icon (Surse/Kaia/
    # kaia_ember_iconita_semnul_vanatoarei.png), only the ring and its cross (not the speed lines by the finger); its
    # ink becomes white with that opacity, so the game tints it
    ic = np.array(Image.open(os.path.join(ROOT, 'Surse', 'Kaia', 'kaia_ember_iconita_semnul_vanatoarei.png')).convert('RGB')).astype(np.float32)
    h0, w0 = ic.shape[:2]
    cx, cy = 965 * w0 / 1254, 600 * h0 / 1254
    yy, xx = np.mgrid[0:h0, 0:w0]
    k = w0 / 1254
    masca = (np.hypot(xx - cx, yy - cy) < 208 * k) | ((np.abs(xx - cx) < 28 * k) & (np.abs(yy - cy) < 275 * k)) \
            | ((np.abs(yy - cy) < 22 * k) & (xx - cx > -212 * k) & (xx - cx < 212 * k))   # the ticks, not the burnt edge nor the speed lines
    luma = ic @ np.array([0.299, 0.587, 0.114], np.float32)
    alfa = np.clip((150.0 - luma) / 90.0, 0, 1) * masca
    # only the crosshair: its biggest piece and the ones at least 3% of it (not the ends of the speed lines)
    import cv2
    n, lab, st, _ = cv2.connectedComponentsWithStats((alfa > 0.1).astype(np.uint8), 8)
    if n > 1:
        mare = st[1:, cv2.CC_STAT_AREA].max()
        tine = [i for i in range(1, n) if st[i, cv2.CC_STAT_AREA] >= 0.03 * mare]
        alfa = alfa * np.isin(lab, tine)
    semn = np.dstack([np.full_like(luma, 255), np.full_like(luma, 255), np.full_like(luma, 255), alfa * 255])
    ys, xs = np.nonzero(alfa > 0.05)
    salveaza(semn[ys.min():ys.max() + 1, xs.min():xs.max() + 1], 'Semn.png', latime=256)

    # the blinding flash
    salveaza(taie_lumina(lumina('fulger.png')), 'Fulger.png', latime=1024)

    # the stream of healing light: the band where it runs, fading at both ends
    a = taie_lumina(lumina('flux.png'), prag=20)
    w = a.shape[1]
    x = np.arange(w) / w
    a *= (np.clip(x / 0.14, 0, 1) * np.clip((1 - x) / 0.14, 0, 1))[None, :, None]
    salveaza(a, 'Flux.png', latime=1600)

    # the burnt mark: its sandy ring fades towards the edge, the charred middle stays
    im = np.array(Image.open(os.path.join(SRC, 'arsura.png')).convert('RGBA')).astype(np.float32)
    al = im[:, :, 3]
    ys, xs = np.nonzero(al > 20)
    cy, cx = (ys.min() + ys.max()) / 2, (xs.min() + xs.max()) / 2
    ry, rx = (ys.max() - ys.min()) / 2, (xs.max() - xs.min()) / 2
    yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]
    r = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
    lum = im[:, :, :3].mean(axis=2) / 255
    pastreaza = np.clip((0.95 - r) / 0.35, 0, 1)                   # fades out towards the edge
    pastreaza = np.maximum(pastreaza, np.clip((0.5 - lum) / 0.25, 0, 1) * np.clip((1.05 - r) / 0.2, 0, 1))   # the dark stays a little further
    im[:, :, 3] = al * pastreaza
    ys, xs = np.nonzero(im[:, :, 3] > 8)
    im = im[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    salveaza(im, 'Arsura.png', latime=1200)

    # the blinded sign
    im = np.array(Image.open(os.path.join(SRC, 'orbit.png')).convert('RGBA'))
    im[im[:, :, 3] <= 10, 3] = 0
    ys, xs = np.nonzero(im[:, :, 3] > 10)
    im = im[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    salveaza(im.astype(np.float32), 'Orbit.png', latime=256)


if __name__ == '__main__':
    main()
