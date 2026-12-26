"""Take a painted patch of light with a hard edge off a road tile, keeping its earth, stones and leaves as they are.

egalizeaza.py measures the broad light with a blur, so at a hard edge (the forest's road: a sunlit patch cut straight by
the tile's join) the step stays, only narrower. Here the broad light is measured with a running median, which keeps the
edge where it is: divided out, both sides of it come to the same light. Each row keeps its own mean, so the road's own
shape (the bank's shadow above, the roots below) does not change, and the tile still repeats side by side.

Usage: python lumina_drum.py in.png out.png --rows y0,y1,y2,y3 [--lat 200] [--inalt 44] [--putere 1] [--proba check.png]
  --rows     from none at y0 to all of it at y1, all of it to y2, none again at y3 (the earth, not the bank's grass)
  --lat      how wide the running median is, in pixels: wider than a stone or a leaf, narrower than the patch of light
  --inalt    how many rows it takes together (more than a wheel's rut is deep)
  --putere   how much of the difference goes (1 = all)
  --proba    the tile twice side by side, before (above) and after (below), to look at
"""
import argparse

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--rows", required=True)
ap.add_argument("--lat", type=int, default=200)
ap.add_argument("--inalt", type=int, default=44)
ap.add_argument("--putere", type=float, default=1.0)
ap.add_argument("--proba", default="")
a = ap.parse_args()

img = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
orig = img.copy()
H, W = img.shape[:2]
y0, y1, y2, y3 = (int(v) for v in a.rows.split(","))
K = 4   # the median is taken on a picture four times smaller: the broad light has no finer detail
rand0, rand1 = max(0, y0 - a.inalt), min(H, y3 + a.inalt)
band = img[rand0:rand1]
mic = cv2.resize(band, (W // K, (rand1 - rand0) // K), interpolation=cv2.INTER_AREA)
w, h = a.lat // K | 1, a.inalt // K | 1
wide = np.concatenate([mic[:, -w:], mic, mic[:, :w]], 1)
broad = np.zeros((mic.shape[0], mic.shape[1], 3), np.float32)
for y in range(mic.shape[0]):
    fel = wide[max(0, y - h // 2):y + h // 2 + 1]
    ferestre = np.lib.stride_tricks.sliding_window_view(fel, w, axis=1)[:, w - w // 2:w - w // 2 + mic.shape[1]]   # rows, x, rgba, window
    plin = ferestre[:, :, 3] > 128
    for c in range(3):
        v = np.where(plin, ferestre[:, :, c], np.nan)
        broad[y, :, c] = np.nanmedian(v.transpose(1, 0, 2).reshape(mic.shape[1], -1), axis=1)
broad = np.nan_to_num(broad, nan=1.0)
broad = cv2.GaussianBlur(np.concatenate([broad] * 3, 1), (0, 0), sigmaX=1.0, sigmaY=3.0)[:, mic.shape[1]:2 * mic.shape[1]]
gain = broad.mean(1, keepdims=True) / np.maximum(broad, 1.0)
gain = np.clip(gain ** a.putere, 0.55, 1.8)
gain = cv2.resize(gain, (W, rand1 - rand0), interpolation=cv2.INTER_LINEAR)
r = np.arange(rand0, rand1, dtype=np.float32)
weight = np.interp(r, [y0, y1, y2, y3], [0, 1, 1, 0])[:, None, None]
img[rand0:rand1, :, :3] = np.clip(img[rand0:rand1, :, :3] * (1 + (gain - 1) * weight), 0, 255)
Image.fromarray((img + 0.5).astype(np.uint8), "RGBA").save(a.dst)


def treapta(p):   # the largest step of the road's light between two neighbouring stretches of 40 px
    l = (p[y1:y2, :, :3] @ np.array([0.299, 0.587, 0.114], np.float32)).mean(0)
    s = np.convolve(np.concatenate([l, l[:80]]), np.ones(40) / 40, "valid")[:W + 40]
    return np.abs(s[40:] - s[:-40]).max(), l.min(), l.max()


print(f"{a.dst}: the largest step between two stretches of 40 px was {treapta(orig)[0]:.1f}, is {treapta(img)[0]:.1f}")
if a.proba:
    doua = np.concatenate([np.concatenate([orig, orig], 1)[y0 - 120:], np.concatenate([img, img], 1)[y0 - 120:]], 0)
    al = doua[..., 3:4] / 255
    doua = doua[..., :3] * al + np.array([90, 110, 150], np.float32) * (1 - al)
    Image.fromarray(doua.astype(np.uint8)).resize((W, doua.shape[0] // 2), Image.LANCZOS).save(a.proba)
