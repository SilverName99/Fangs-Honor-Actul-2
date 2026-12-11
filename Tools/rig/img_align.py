"""Align an edited image onto its original (affine, ECC) using only areas the edit should not touch,
then report how well it lines up. Useful before taking hidden parts from an AI edit of a drawing.

Usage: python img_align.py <original.png> <edited.png> <out_aligned.png> ["x0,y0,x1,y1;..." boxes the edit changed]
"""
import sys

import cv2
import numpy as np
from PIL import Image

ref = np.array(Image.open(sys.argv[1]).convert("RGBA")).astype(np.float32)
new = np.array(Image.open(sys.argv[2]).convert("RGBA")).astype(np.float32)
H, W = ref.shape[:2]


def gray(img):
    g = cv2.cvtColor(img[..., :3], cv2.COLOR_RGB2GRAY) * (img[..., 3] / 255)
    return cv2.GaussianBlur(g, (0, 0), 1.5)


mask = (ref[..., 3] > 128).astype(np.uint8)
if len(sys.argv) > 4 and sys.argv[4]:
    for box in sys.argv[4].split(";"):
        x0, y0, x1, y1 = [int(v) for v in box.split(",")]
        mask[y0:y1, x0:x1] = 0
mask = cv2.dilate(mask, np.ones((9, 9), np.uint8))

g_ref, g_new = gray(ref), gray(new)
warp = np.eye(2, 3, dtype=np.float32)
crit = (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 300, 1e-6)
half = lambda a, interp=cv2.INTER_LINEAR: cv2.resize(a, None, fx=0.5, fy=0.5, interpolation=interp)
_, warp = cv2.findTransformECC(half(g_ref), half(g_new), warp, cv2.MOTION_AFFINE, crit, half(mask, cv2.INTER_NEAREST), 5)
warp[:, 2] *= 2
cc, warp = cv2.findTransformECC(g_ref, g_new, warp, cv2.MOTION_AFFINE, crit, mask, 5)
print(f"ECC {cc:.4f}; scale x {np.hypot(warp[0, 0], warp[1, 0]):.4f} y {np.hypot(warp[0, 1], warp[1, 1]):.4f}; "
      f"shift {warp[0, 2]:+.2f},{warp[1, 2]:+.2f}")
aligned = cv2.warpAffine(new, warp, (W, H), flags=cv2.INTER_LINEAR | cv2.WARP_INVERSE_MAP,
                         borderMode=cv2.BORDER_CONSTANT, borderValue=(0, 0, 0, 0))
Image.fromarray(np.clip(aligned, 0, 255).astype(np.uint8)).save(sys.argv[3])
res = np.abs(gray(aligned) - g_ref)[mask > 0]
print(f"residual on untouched areas: median {np.median(res):.1f}, p90 {np.percentile(res, 90):.1f} (a few levels = aligned)")
