"""Take back much of the haze over the top of a far layer: the band laid by ceata_orizont.py and the picture's own haze
near the horizon (asked by the author, 15 December 2026: "much less fog"), without having to make the layer again.

A haze of colour H and strength k turns a pixel P into (1 - k) P + k H. Going back by a part D of it, the pixel's light
becomes H + (Q - H) / (1 - D) (on the light only, so a mist cooler than H does not turn blue): its own contrast comes
back. D is full above row y0
and falls to 0 at row y1. The faintest top of the layer (the long fade into the sky) is also cut: opacity below a goes,
and what is above it rises back to full, so the land meets the sky over fewer rows.

Usage: python mai_putina_ceata.py in.png out.png --culoare 159,139,121 --tarie 0.5 --pana 1035,1150 [--alfa-taie 0.35]
                                     [--culori 0.6] [--contrast 0.3] [--umbra 0.1] [--cer 168,158,158 --cer-tarie 0.8]
  --culoare R,G,B  the haze colour (ceata_orizont.py measures it: the mean of the opaque pixels of its colour rows)
  --tarie D        how much of the haze to take back where it is strongest (0..0.8)
  --pana y0,y1     D above y0, falling smoothly to 0 at y1
  --alfa-taie a    cut the fade into the sky: opacity a and below goes (0 = keep it)
  --culori, --contrast, --umbra   make the picture's own mist land-like, in the same rows: fuller colours, more contrast
                   against the row's mean, a little less light (each as a part, where the haze is taken back fully)
  --cer R,G,B      the sky's colour at the horizon (as the game shows it): the faint top takes it, the fainter the more
                   (by --cer-tarie at the faintest), so the land's top melts into the sky
  Keep the fade (no --alfa-taie): cut short, the land's top shows as a straight line, the treetops cut off.
The same along the whole width, so the mirrored copies and the repainted axes stay alike.
"""
import argparse

import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("dst")
ap.add_argument("--culoare", required=True)
ap.add_argument("--tarie", type=float, required=True)
ap.add_argument("--pana", required=True)
ap.add_argument("--alfa-taie", type=float, default=0.0)
ap.add_argument("--culori", type=float, default=0.0)
ap.add_argument("--contrast", type=float, default=0.0)
ap.add_argument("--umbra", type=float, default=0.0)
ap.add_argument("--cer", default="")
ap.add_argument("--cer-tarie", type=float, default=0.8)
a = ap.parse_args()

im = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
H, W = im.shape[:2]
hz = np.array([float(v) for v in a.culoare.split(",")], np.float32)
y0, y1 = (float(v) for v in a.pana.split(","))
y = np.arange(H, dtype=np.float32)
t = np.clip((y - y0) / (y1 - y0), 0, 1)
d = a.tarie * (1 - t * t * (3 - 2 * t))                      # the part of the haze taken back, per row
rgb = im[..., :3]
# on the light only (not on the hue): a mist cooler than the haze colour would otherwise turn blue
kl = np.array([0.3, 0.59, 0.11], np.float32)
L = (rgb * kl).sum(2, keepdims=True)
L2 = (hz * kl).sum() + (L - (hz * kl).sum()) / (1 - d)[:, None, None]
rgb = rgb * (np.clip(L2, 0, 255) / np.maximum(L, 1.0))
# the mist painted in the picture itself has nothing under it to bring back: it is made land-like instead, in the same
# rows, fading as d does: its colours fuller (--culori), its contrast against the row's mean higher (--contrast) and its
# light a little lower (--umbra), so a pale grey mist becomes the golden field it lies on and the trees stand out
w = (d / max(a.tarie, 1e-6))[:, None, None]
op = im[..., 3:4] > 8
luma = (rgb * np.array([0.3, 0.59, 0.11], np.float32)).sum(2, keepdims=True)
rgb = luma + (rgb - luma) * (1 + a.culori * w)
mean = np.where(op, rgb, 0).sum(1, keepdims=True) / np.maximum(op.sum(1, keepdims=True), 1)
rgb = mean + (rgb - mean) * (1 + a.contrast * w)
rgb = rgb * (1 - a.umbra * w)
# the faint top (the fade into the sky): its colour drawn toward the sky's at the horizon, the more the fainter it is,
# so it melts into the sky instead of showing as a band (made darker by the steps above, or pale with haze)
if a.cer:
    cer = np.array([float(v) for v in a.cer.split(",")], np.float32)
    f = (a.cer_tarie * (1 - im[..., 3:4] / 255.0) ** 0.7)
    rgb = rgb * (1 - f) + cer * f
im[..., :3] = np.clip(rgb, 0, 255)
if a.alfa_taie > 0:
    al = im[..., 3] / 255.0
    im[..., 3] = np.clip((al - a.alfa_taie) / (1 - a.alfa_taie), 0, 1) * 255
Image.fromarray((im + 0.5).astype(np.uint8), "RGBA").save(a.dst)
print(f"{a.dst}: haze {hz.round().astype(int).tolist()} taken back by {a.tarie:g} above row {y0:g}, none from row {y1:g}"
      + (f"; the fade cut below opacity {a.alfa_taie:g}" if a.alfa_taie else ""))
