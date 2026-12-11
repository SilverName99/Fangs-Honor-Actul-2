"""Prepare a weapon image to be held by a rigged character: blade pointing right (+x), pivot where the hand
holds it, and the size set by the hilt (pommel to crossguard), so every weapon prepared for the same hand
fits it the same way and swapping weapons is only swapping the image.

Usage: python weapon_prep.py <image.png> <out.png> --pommel x,y --guard x,y --tip x,y
                             [--hilt-px N] [--grip 0.6] [--offset left,top] [--margin 4] [--json path]
  --pommel/--guard/--tip  points on the weapon's axis, in the image (or in the drawing it was cut from, with --offset
                          giving where the image sits on that drawing)
  --hilt-px               pommel-to-guard length wanted, in the character's pixels (default: keep the size)
  --grip                  where the hand holds, as a fraction from pommel (0) to guard (1)
Writes <out.png> and <out.json> (or --json): pivot in pixels (y down) and as Unity's normalized pivot (y up), sizes, scale.
"""
import argparse
import json
import math

import cv2
import numpy as np
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("image")
ap.add_argument("out")
ap.add_argument("--pommel", required=True)
ap.add_argument("--guard", required=True)
ap.add_argument("--tip", required=True)
ap.add_argument("--hilt-px", type=float)
ap.add_argument("--grip", type=float, default=0.6)
ap.add_argument("--offset", default="0,0")
ap.add_argument("--margin", type=int, default=4)
ap.add_argument("--json", help="where to write the pivot data (default: next to the image)")
args = ap.parse_args()

ox, oy = (float(v) for v in args.offset.split(","))
pt = lambda s: np.array([float(v) for v in s.split(",")]) - (ox, oy)
pommel, guard, tip = pt(args.pommel), pt(args.guard), pt(args.tip)

img = np.array(Image.open(args.image).convert("RGBA")).astype(np.float32) / 255
img[..., :3] *= img[..., 3:4]  # premultiplied, so edges do not darken when resampled
hilt = float(np.linalg.norm(guard - pommel))
scale = args.hilt_px / hilt if args.hilt_px else 1.0
if scale < 0.95:  # shrink first with area averaging, then only rotate
    h, w = img.shape[:2]
    img = cv2.resize(img, (max(1, round(w * scale)), max(1, round(h * scale))), interpolation=cv2.INTER_AREA)
    sx, sy = img.shape[1] / w, img.shape[0] / h
    pommel, guard, tip = (p * (sx, sy) for p in (pommel, guard, tip))
    rest_scale = 1.0
else:
    rest_scale = scale

grip = pommel + args.grip * (guard - pommel)
angle = math.atan2(tip[1] - pommel[1], tip[0] - pommel[0])  # image coordinates, y down
c, s = math.cos(-angle) * rest_scale, math.sin(-angle) * rest_scale
M = np.array([[c, -s, 0.0], [s, c, 0.0]])  # rotate so the axis points to +x

# Output size from the transformed opaque pixels.
ys, xs = np.where(img[..., 3] > 0.01)
corners = np.stack([xs, ys], 1).astype(np.float64)
moved = corners @ M[:, :2].T
x0, y0 = moved.min(0) - args.margin
x1, y1 = moved.max(0) + args.margin
M[:, 2] = (-x0, -y0)
W, H = int(math.ceil(x1 - x0)), int(math.ceil(y1 - y0))
out = cv2.warpAffine(img, M, (W, H), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_CONSTANT, borderValue=(0, 0, 0, 0))
out = np.clip(out, 0, 1)
a = out[..., 3:4]
out[..., :3] = np.where(a > 1e-4, out[..., :3] / np.maximum(a, 1e-4), 0)
Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8)).save(args.out)

move = lambda p: M[:, :2] @ p + M[:, 2]
gp, pp, tp, gd = move(grip), move(pommel), move(tip), move(guard)
info = {
    "pivot_px": [round(float(gp[0]), 2), round(float(gp[1]), 2)],
    "pivot": [round(float(gp[0]) / W, 5), round(1 - float(gp[1]) / H, 5)],
    "size": [W, H],
    "hilt_px": round(float(np.linalg.norm(gd - pp)), 2),
    "length_px": round(float(np.linalg.norm(tp - pp)), 2),
    "scale": round(scale, 5),
    "source_angle_deg": round(math.degrees(-angle), 3),  # counter-clockwise from +x, y up
}
json.dump(info, open(args.json or args.out.rsplit(".", 1)[0] + ".json", "w"), indent=1)
print(f"{args.out}: {W}x{H}, pivot {info['pivot_px']} px, hilt {info['hilt_px']} px, length {info['length_px']} px, "
      f"scale {scale:.3f}; pommel y {pp[1]:.1f} tip y {tp[1]:.1f} (same = level)")
