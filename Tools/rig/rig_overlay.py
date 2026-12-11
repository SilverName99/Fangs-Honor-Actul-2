"""Show how rig_cut.py split a drawing: each piece's outline in its own colour over the drawing (faded), bones on
top, and the pixels each piece got from fills (painted, not drawn) hatched. Use it to check and fix the polygons.

Usage: python rig_overlay.py <spec.json> <pieces_dir> <out.png> [scale=2] [crop x0,y0,x1,y1]
"""
import colorsys
import json
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

spec_path, pieces_dir, out_path = sys.argv[1], sys.argv[2], sys.argv[3]
scale = float(sys.argv[4]) if len(sys.argv) > 4 else 2
crop = [int(v) for v in sys.argv[5].split(",")] if len(sys.argv) > 5 else None
spec = json.load(open(spec_path, encoding="utf-8-sig"))
meta = json.load(open(os.path.join(pieces_dir, "pieces.json"), encoding="utf-8-sig"))
img = np.array(Image.open(os.path.join(os.path.dirname(os.path.abspath(spec_path)), spec["image"])).convert("RGBA"))
H, W = img.shape[:2]

base = np.full((H, W, 3), 128, np.float32)
a = img[..., 3:4].astype(np.float32) / 255
base = (img[..., :3] * a + base * (1 - a)) * 0.55 + 128 * 0.45
out = cv2.resize(base.astype(np.uint8), (int(W * scale), int(H * scale)), interpolation=cv2.INTER_LANCZOS4)

n = len(meta["pieces"])
for i, p in enumerate(meta["pieces"]):
    rgb = tuple(int(255 * c) for c in colorsys.hsv_to_rgb(i / n, 0.9, 1.0))
    piece = np.array(Image.open(os.path.join(pieces_dir, p["name"] + ".png")).convert("RGBA"))
    full = np.zeros((H, W), np.uint8)
    full[p["top"]:p["bottom"], p["left"]:p["right"]] = (piece[..., 3] > 128) * 255
    big = cv2.resize(full, (out.shape[1], out.shape[0]), interpolation=cv2.INTER_NEAREST)
    # Pixels that are this piece's own (visible in the drawing) vs. filled under another piece: hatch the latter.
    own = np.zeros((H, W), np.uint8)
    region = full > 0
    same = np.all(np.abs(img[..., :3].astype(int) - np.pad(piece[..., :3], ((p["top"], H - p["bottom"]), (p["left"], W - p["right"]), (0, 0))).astype(int)) < 3, axis=2)
    own[region & same] = 255
    filled = cv2.resize(((full > 0) & (own == 0)).astype(np.uint8), (out.shape[1], out.shape[0]), interpolation=cv2.INTER_NEAREST) > 0
    yy, xx = np.mgrid[0:out.shape[0], 0:out.shape[1]]
    hatch = filled & (((xx + yy) // 3) % 4 == 0)
    out[hatch] = rgb
    contours, _ = cv2.findContours(big, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_NONE)
    cv2.drawContours(out, contours, -1, rgb, 1)

im = Image.fromarray(out)
d = ImageDraw.Draw(im)
try:
    font = ImageFont.truetype("arial.ttf", 13)
except OSError:
    font = ImageFont.load_default()
for name, b in spec["bones"].items():
    (hx, hy), (tx, ty) = b["head"], b["tail"]
    d.line([(hx * scale, hy * scale), (tx * scale, ty * scale)], fill=(255, 255, 255), width=2)
    d.ellipse([hx * scale - 3, hy * scale - 3, hx * scale + 3, hy * scale + 3], fill=(255, 255, 255))
    d.text((tx * scale + 3, ty * scale - 6), name, fill=(255, 255, 255), font=font)
for i, p in enumerate(meta["pieces"]):
    rgb = tuple(int(255 * c) for c in colorsys.hsv_to_rgb(i / n, 0.9, 1.0))
    d.text((p["left"] * scale + 2, p["top"] * scale + 2), p["name"], fill=rgb, font=font)
if crop:
    im = im.crop([int(v * scale) for v in crop])
im.save(out_path)
print("saved", out_path, im.size)
