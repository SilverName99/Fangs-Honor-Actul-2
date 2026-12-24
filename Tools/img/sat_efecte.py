"""Imaginile mici care fac satul viu (Assets/Art/Baum/Efecte), făcute aici din cod, plus sătenii și căruța tăiați din
foile generate (Surse/Baum/harta/sateni_gen.png, caruta_gen.png; Seedream 5.5, cu fundal transparent):

- fum.png: un fuior moale de fum, alb (particulele îl colorează);
- stralucire.png: o lumină rotundă, caldă, pentru ferestre, vetre și licurici (se adaugă peste ce e dedesubt);
- umbra.png: umbra ovală de sub un sătean;
- nor.png: umbra unui nor, moale și neregulată, care alunecă peste sat ziua;
- ceata.png: o pată albă de ceață joasă, dimineața (cea neagră a norilor, colorată, rămânea o umbră);
- pasare_0..2.png: o pasăre în zbor, de departe (trei poziții ale aripilor), neagră;
- liliac_0..1.png: un liliac (două poziții ale aripilor), negru;
- satean_1..8.png, caruta.png: tăiați, cu o margine mică, micșorați la cel mult 160 px înălțime;
- frunza.png: o frunză albă (particulele o colorează de toamnă);
- gaina_1..3.png (în picioare) și gaina_1c..3c.png (ciugulind): din Surse/Baum/casa/gaini_gen.png (Seedream 5.5),
  toate cu capul spre dreapta (două din cele care ciugulesc erau întoarse);
- porumbel_1..3.png și porumbel_1c..3c.png, la fel, din Surse/Baum/piata/porumbei_gen.png (al treilea care ciugulește
  era întors).

    python Tools/img/sat_efecte.py
"""
import math
import os

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Baum', 'Efecte')
SRC = os.path.join(ROOT, 'Surse', 'Baum', 'harta')
rng = np.random.default_rng(7)


def salveaza(img, nume):
    img.save(os.path.join(OUT, nume), optimize=True)
    print(nume, img.size)


def zgomot(w, h, scari=(8, 16, 32, 64)):
    """Zgomot moale, 0..1, din câteva straturi de pete mărite."""
    z = np.zeros((h, w), np.float32)
    for i, s in enumerate(scari):
        mic = rng.random((max(2, h // s), max(2, w // s))).astype(np.float32)
        z += np.asarray(Image.fromarray(mic, 'F').resize((w, h), Image.BICUBIC)) / (2 ** i)
    z -= z.min()
    return z / max(1e-6, z.max())


def alb_cu_alfa(a):
    a = np.clip(a, 0, 1)
    return Image.fromarray(np.dstack([np.full(a.shape + (3,), 255, np.uint8), (a * 255).astype(np.uint8)]), 'RGBA')


def fum():
    n = 128
    y, x = np.mgrid[0:n, 0:n].astype(np.float32)
    r = np.hypot(x - n / 2, y - n / 2) / (n / 2)
    baza = np.clip(1 - r, 0, 1) ** 1.6
    z = zgomot(n, n, (4, 8, 16))
    salveaza(alb_cu_alfa(baza * (0.55 + 0.6 * z) * 0.9), 'fum.png')


def stralucire():
    n = 128
    y, x = np.mgrid[0:n, 0:n].astype(np.float32)
    r = np.hypot(x - n / 2 + 0.5, y - n / 2 + 0.5) / (n / 2)
    a = np.exp(-(r ** 2) * 5.0) * np.clip(1.2 - r, 0, 1)
    salveaza(alb_cu_alfa(a / a.max()), 'stralucire.png')


def umbra():
    w, h = 64, 24
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    r = np.hypot((x - w / 2 + 0.5) / (w / 2), (y - h / 2 + 0.5) / (h / 2))
    a = np.clip(1 - r, 0, 1) ** 1.3
    img = np.dstack([np.zeros((h, w, 3), np.uint8), (a * 255).astype(np.uint8)])
    salveaza(Image.fromarray(img, 'RGBA'), 'umbra.png')


def nor():
    w, h = 512, 288
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    r = np.hypot((x - w / 2) / (w / 2), (y - h / 2) / (h / 2))
    z = zgomot(w, h, (16, 32, 64, 128))
    a = np.clip((1.15 - r * 1.1) + (z - 0.5) * 0.7, 0, 1)   # a full soft patch, its edge broken by the noise
    a = cv2.GaussianBlur(a.astype(np.float32), (0, 0), 18)
    img = np.dstack([np.zeros((h, w, 3), np.uint8), (np.clip(a / max(1e-6, a.max()), 0, 1) * 255).astype(np.uint8)])
    salveaza(Image.fromarray(img, 'RGBA'), 'nor.png')


def ceata():
    """Ceața joasă: albă, cu fuioare, stinsă de tot înainte de marginea imaginii (altfel i se vede dreptunghiul)."""
    w, h = 512, 288
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    r = np.hypot((x - w / 2) / (w / 2), (y - h / 2) / (h / 2))
    t = np.clip(1 - r, 0, 1)
    z = zgomot(w, h, (24, 48, 96, 160))
    a = t * t * (3 - 2 * t) * (0.45 + 0.55 * z)
    a = cv2.GaussianBlur(a.astype(np.float32), (0, 0), 6) * np.clip(t * 6, 0, 1)
    salveaza(alb_cu_alfa(a / a.max()), 'ceata.png')


def pasare(nume, ridicare):
    """O pasăre de departe: un „m” turtit; ridicare = cât de sus sunt vârfurile aripilor (-1 jos .. 1 sus)."""
    w, h, k = 48, 24, 4
    img = Image.new('L', (w * k, h * k), 0)
    d = ImageDraw.Draw(img)
    cx, cy = w * k / 2, h * k / 2 + 2 * k
    for semn in (-1, 1):
        pts = []
        for i in range(9):
            t = i / 8
            xx = cx + semn * t * 20 * k
            yy = cy - ridicare * math.sin(t * math.pi * 0.85) * 9 * k - t * t * ridicare * 2 * k
            pts.append((xx, yy))
        d.line(pts, fill=255, width=int(3.2 * k), joint='curve')
    d.ellipse([cx - 3 * k, cy - 2.2 * k, cx + 3 * k, cy + 2.6 * k], fill=255)
    a = np.asarray(img.resize((w, h), Image.LANCZOS), np.float32) / 255
    salveaza(Image.fromarray(np.dstack([np.zeros((h, w, 3), np.uint8), (a * 255).astype(np.uint8)]), 'RGBA'), nume)


def liliac(nume, sus):
    w, h, k = 48, 28, 4
    img = Image.new('L', (w * k, h * k), 0)
    d = ImageDraw.Draw(img)
    cx, cy = w * k / 2, h * k / 2
    dy = -7 * k if sus else 5 * k
    for semn in (-1, 1):
        # aripa: o margine de sus și una de jos zimțată
        pts = [(cx, cy - 2 * k), (cx + semn * 9 * k, cy + dy - 3 * k), (cx + semn * 20 * k, cy + dy),
               (cx + semn * 16 * k, cy + dy + 4 * k), (cx + semn * 12 * k, cy + dy * 0.4 + 3 * k),
               (cx + semn * 8 * k, cy + dy * 0.2 + 5 * k), (cx + semn * 3 * k, cy + 3 * k)]
        d.polygon(pts, fill=255)
    d.ellipse([cx - 3 * k, cy - 4 * k, cx + 3 * k, cy + 5 * k], fill=255)
    d.polygon([(cx - 3 * k, cy - 3 * k), (cx - 2 * k, cy - 7 * k), (cx - 0.5 * k, cy - 4 * k)], fill=255)
    d.polygon([(cx + 3 * k, cy - 3 * k), (cx + 2 * k, cy - 7 * k), (cx + 0.5 * k, cy - 4 * k)], fill=255)
    a = np.asarray(img.resize((w, h), Image.LANCZOS), np.float32) / 255
    salveaza(Image.fromarray(np.dstack([np.zeros((h, w, 3), np.uint8), (a * 255).astype(np.uint8)]), 'RGBA'), nume)


def taie(img, inaltime_max=160, margine=4):
    a = np.asarray(img)[:, :, 3]
    ys, xs = np.nonzero(a > 8)
    box = (max(0, xs.min() - margine), max(0, ys.min() - margine), min(img.width, xs.max() + margine + 1), min(img.height, ys.max() + margine + 1))
    c = img.crop(box)
    if c.height > inaltime_max:
        c = c.resize((round(c.width * inaltime_max / c.height), inaltime_max), Image.LANCZOS)
    return c


def sateni():
    img = Image.open(os.path.join(SRC, 'sateni_gen.png')).convert('RGBA')
    a = (np.asarray(img)[:, :, 3] > 8).astype(np.uint8)
    # fiecare sătean cu ce ține (coșul, capra și sfoara): petele apropiate se unesc
    leg = cv2.dilate(a, np.ones((41, 41), np.uint8))
    n, eti, stat, centre = cv2.connectedComponentsWithStats(leg)
    grupuri = [i for i in range(1, n) if stat[i, cv2.CC_STAT_AREA] > 5000]
    grupuri.sort(key=lambda i: (centre[i][1] > img.height / 2, centre[i][0]))   # rând cu rând
    for k, i in enumerate(grupuri, 1):
        masca = (eti == i) & (a > 0)
        arr = np.asarray(img).copy()
        arr[~masca] = 0
        salveaza(taie(Image.fromarray(arr, 'RGBA')), f'satean_{k}.png')
    caruta = Image.open(os.path.join(SRC, 'caruta_gen.png')).convert('RGBA')
    salveaza(taie(caruta, 220), 'caruta.png')


def frunza():
    w, h, k = 48, 48, 4
    img = Image.new('L', (w * k, h * k), 0)
    d = ImageDraw.Draw(img)
    cx, cy = w * k / 2, h * k / 2
    pts = []
    for i in range(41):
        t = i / 40 * 2 * math.pi
        r = (1 - 0.18 * math.cos(5 * t) ** 2) * (0.9 + 0.1 * math.sin(3 * t))
        pts.append((cx + math.cos(t) * r * 20 * k * 0.62, cy + math.sin(t) * r * 20 * k))
    d.polygon(pts, fill=255)
    d.line([(cx, cy + 20 * k), (cx, cy + 23 * k)], fill=255, width=int(1.5 * k))
    a = np.asarray(img.rotate(25, resample=Image.BICUBIC).resize((w, h), Image.LANCZOS), np.float32) / 255
    salveaza(alb_cu_alfa(a), 'frunza.png')


def gaini():
    pasari_curte(os.path.join(ROOT, 'Surse', 'Baum', 'casa', 'gaini_gen.png'), 'gaina', {2, 3})
    pasari_curte(os.path.join(ROOT, 'Surse', 'Baum', 'piata', 'porumbei_gen.png'), 'porumbel', {3})


def pasari_curte(cale, nume, intoarse):
    """O foaie cu trei păsări în picioare (sus) și aceleași trei ciugulind (jos); cele de jos din `intoarse` (1..3)
    privesc spre stânga și se întorc."""
    if not os.path.exists(cale):
        return
    img = Image.open(cale).convert('RGBA')
    a = (np.asarray(img)[:, :, 3] > 8).astype(np.uint8)
    n, eti, stat, centre = cv2.connectedComponentsWithStats(cv2.dilate(a, np.ones((25, 25), np.uint8)))
    grupuri = [i for i in range(1, n) if stat[i, cv2.CC_STAT_AREA] > 20000]
    grupuri.sort(key=lambda i: (centre[i][1] > img.height / 2, centre[i][0]))
    for k, i in enumerate(grupuri):
        arr = np.asarray(img).copy()
        arr[~((eti == i) & (a > 0))] = 0
        g = taie(Image.fromarray(arr, 'RGBA'))
        jos = k >= 3
        if jos and (k % 3 + 1) in intoarse:
            g = g.transpose(Image.FLIP_LEFT_RIGHT)
        salveaza(g, f'{nume}_{k % 3 + 1}{"c" if jos else ""}.png')


def main():
    os.makedirs(OUT, exist_ok=True)
    fum()
    stralucire()
    umbra()
    nor()
    for i, r in enumerate((1.0, 0.25, -0.6)):
        pasare(f'pasare_{i}.png', r)
    liliac('liliac_0.png', True)
    liliac('liliac_1.png', False)
    sateni()
    frunza()
    gaini()
    ceata()   # la sfârșit: zgomotul ei nu schimbă imaginile de dinainte


if __name__ == '__main__':
    main()
