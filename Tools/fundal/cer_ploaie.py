"""Cerul de ploaie, din norii de furtună pictați (Surse/Interfata/generate/cer_furtuna.png, 1024x1024): o panoramă care se
repetă fără cusătură, pentru drum, la mărimea cerurilor lui (2600x1328, 49 px pe unitate).

    python Tools/fundal/cer_ploaie.py Surse/Interfata/generate/cer_furtuna.png Assets/Art/Fundaluri/Cer_Ploaie.png
        [--latime 2600 --inaltime 1328] [--orizont 690] [--medie 0.56] [--contrast 0.62] [--rece 0.95,0.99,1.05]

Ce face, în ordine:
- pune norii de trei ori unul lângă altul, a doua oară întorși și din altă parte a pânzei, topiți larg unul în altul (și
  ultimul în primul), ca să nu se vadă că sunt aceiași;
- îi turtește spre orizont (acolo sunt mai departe) și îi albește acolo, cum stă ceața ploii;
- îi luminează (pictați pentru furtună, erau aproape negri) și le ia din auriu: ziua stau cât cerul de acum de luminoși,
  iar ora, vremea și noaptea îi colorează în joc, ca pe celelalte straturi (Assets/Scripts/Sat/NoriPloaie.cs)."""
import argparse

import cv2
import numpy as np
from PIL import Image


def lin(c):
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def neted(t):
    t = np.clip(t, 0, 1)
    return t * t * (3 - 2 * t)


def panou(src, w, h, orizont, sus, inalt, intors, putere):
    """w x h px of clouds out of the painting: its rows from `sus` over `inalt` of its height, squeezed towards the horizon"""
    H, W = src.shape[:2]
    v = np.clip(np.arange(h) / orizont, 0, 1.4)
    y = (sus + inalt * np.minimum(v, 1.0) ** putere + inalt * 0.25 * np.maximum(v - 1.0, 0)) * (H - 1)
    x = np.linspace(0, W - 1, w)
    if intors:
        x = x[::-1]
    mx, my = np.meshgrid(x.astype(np.float32), y.astype(np.float32))
    return cv2.remap(src, mx, my, cv2.INTER_CUBIC, borderMode=cv2.BORDER_REFLECT_101)


def panorama(src, w, h, orizont, topit=0.34):
    """three panels round a circle, each melted into the next over `topit` of its width"""
    n = 3
    pas = w / n
    lat = int(round(pas * (1 + topit)))
    fel = [(0.02, 0.62, False), (0.36, 0.62, True), (0.18, 0.66, False)]
    out, tot = np.zeros((h, w, 3), np.float32), np.zeros((h, w, 1), np.float32)
    t = np.arange(lat) / (pas * topit)
    r = neted(t) * neted((lat - 1 - np.arange(lat)) / (pas * topit))
    for i, (sus, inalt, intors) in enumerate(fel):
        p = panou(src, lat, h, orizont, sus, inalt, intors, 1.0 / 0.72 if i != 1 else 1.25)
        x0 = int(round(i * pas))
        for x in range(lat):
            q = (x0 + x) % w
            out[:, q] += p[:, x] * r[x]
            tot[:, q] += r[x]
    return out / np.maximum(tot, 1e-6)


def main():
    a = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    a.add_argument('src'); a.add_argument('out')
    a.add_argument('--latime', type=int, default=2600); a.add_argument('--inaltime', type=int, default=1328)
    a.add_argument('--orizont', type=int, default=690); a.add_argument('--medie', type=float, default=0.56)
    a.add_argument('--contrast', type=float, default=0.62); a.add_argument('--rece', default='0.95,0.99,1.05')
    o = a.parse_args()
    s = np.asarray(Image.open(o.src).convert('RGB')).astype(np.float32) / 255
    p = np.clip(panorama(s, o.latime, o.inaltime, o.orizont), 0, 1)
    L = p @ np.array([0.3, 0.59, 0.11], np.float32)
    # the wide light and dark of the painting evened a little (three times the same bright gap would show), the clouds kept
    lat = cv2.GaussianBlur(np.concatenate([L, L, L], 1), (0, 0), 170)[:, o.latime:2 * o.latime]
    L = L - (lat - lat.mean()) * 0.55
    med, sp = L[:o.orizont].mean(), L[:o.orizont].std()
    v = (np.arange(o.inaltime) / o.orizont)[:, None]
    spre = neted((v - 0.35) / 0.65)                                    # 0 up, 1 at the horizon
    z = (L - med) / sp
    z = np.tanh(z / 2.2) * 2.2                                         # no black and no white holes
    N = o.medie - 0.045 + 0.10 * spre + z * 0.125 * o.contrast * (1 - 0.6 * spre)
    ceata = neted((v - 0.86) / 0.24)                                   # under the horizon only the rain's haze
    N = N * (1 - ceata) + (o.medie + 0.055) * ceata
    cul = np.array([float(x) for x in o.rece.split(',')], np.float32)
    croma = (p - p.mean(-1, keepdims=True)) * 0.35
    rgb = np.clip(N[..., None] * cul + croma * ((1 - 0.5 * spre) * (1 - ceata))[..., None], 0, 1)
    Image.fromarray((rgb * 255 + 0.5).astype(np.uint8)).save(o.out, optimize=True)
    print(o.out, 'media', (rgb[:o.orizont].mean((0, 1)) * 255).round(), 'margini', np.abs(rgb[:, 0] - rgb[:, -1]).mean() * 255)


if __name__ == '__main__':
    main()
