"""Cut a leftover of the painted sky from the upper edge of a land's picture: a pale haze that stayed over a field when its
sky was taken away, seen in the game as a white ragged line along the horizon.

In the columns given, from the edge down, what is much paler and greyer than the land under it is made see-through, along one
smooth line (so no notches), with a soft edge of two pixels; the land itself is not touched. A copy of the rows it changes is
kept beside the variants, so it can be put back.

Usage, from the project's folder:  python Tools/fundal/margine.py <picture.png> <x0> <x1> --pastreaza <band.png>
                                   python Tools/fundal/margine.py <picture.png> <x0> <x1> --inapoi <band.png>
"""
import argparse

import cv2
import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
ap = argparse.ArgumentParser()
ap.add_argument("png")
ap.add_argument("x0", type=int)
ap.add_argument("x1", type=int)
ap.add_argument("--pastreaza", default="")
ap.add_argument("--inapoi", default="")
ap.add_argument("--adanc", type=int, default=26, help="how far under the edge the haze may reach, in pixels")
a = ap.parse_args()

im = np.array(Image.open(a.png).convert("RGBA"))
x0, x1 = a.x0, a.x1
top = np.argmax(im[:, x0:x1, 3] > 60, axis=0)
y0, y1 = max(0, int(top.min()) - 12), int(top.max()) + a.adanc + 20
if a.inapoi:
    band = np.array(Image.open(a.inapoi).convert("RGBA"))
    y0 = int(Image.open(a.inapoi).info.get("y0", y0))
    im[y0:y0 + band.shape[0], x0:x1] = band
    Image.fromarray(im).save(a.png)
    raise SystemExit(f"{a.png}: columns {x0}..{x1} are as they were")

part = im[y0:y1, x0:x1].astype(np.float32)
warm = cv2.GaussianBlur(part[..., 0] - part[..., 2], (0, 0), 1.2)         # the land is golden, the haze nearly grey
n = x1 - x0
edge = np.zeros(n, np.float32)
for x in range(n):
    t = top[x] - y0
    land = np.median(warm[t + a.adanc:t + a.adanc + 14, x])
    pale = np.where(warm[t:t + a.adanc, x] < 0.80 * land)[0]
    edge[x] = t + (pale.max() + 1 if pale.size and pale.max() + 1 < a.adanc else 0)
smooth = cv2.medianBlur(edge.astype(np.float32)[None], 5)[0]
for _ in range(3):                                                        # one line over the notches: the lowest of what is near
    smooth = np.maximum(smooth, cv2.GaussianBlur(cv2.dilate(smooth[None], np.ones((1, 61), np.uint8)), (0, 0), 24)[0] - 1.5)
w = np.clip((np.minimum(np.arange(n), n - 1 - np.arange(n))) / 40, 0, 1)  # at both ends back to the edge it had
line = edge * 0 + (top - y0) * (1 - w) + smooth * w
ys = np.arange(y1 - y0)[:, None]
keep = np.clip((ys - line[None] + 1) / 2.5, 0, 1)
if a.pastreaza:
    from PIL.PngImagePlugin import PngInfo
    info = PngInfo()
    info.add_text("y0", str(y0))
    Image.fromarray(im[y0:y1, x0:x1]).save(a.pastreaza, pnginfo=info)
part[..., 3] *= keep
im[y0:y1, x0:x1] = np.clip(part + 0.5, 0, 255).astype(np.uint8)
Image.fromarray(im).save(a.png)
print(f"{a.png}: columns {x0}..{x1}, the edge lowered by {np.mean(line - (top - y0)):.1f} px on average, at most {np.max(line - (top - y0)):.0f}")
