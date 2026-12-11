"""Quick pose preview of the pieces (rigid: each piece follows its main bone), on magenta so holes show.

Usage: python rig_pose.py <pieces_dir> <out.png> <scale> [bone=degrees ...] [only=<name prefix>]
Degrees: + = clockwise on screen (image coordinates, y down).
"""
import json
import math
import os
import sys

import cv2
import numpy as np
from PIL import Image

pieces_dir, out_path, scale = sys.argv[1], sys.argv[2], float(sys.argv[3])
meta = json.load(open(os.path.join(pieces_dir, "pieces.json"), encoding="utf-8-sig"))
W, H = meta["canvas"]
bones = meta["bones"]
angles = {k: 0.0 for k in bones}
only = None
for arg in sys.argv[4:]:
    k, v = arg.split("=")
    if k == "only":
        only = v
    else:
        angles[k] = float(v)

world = {}


def world_of(name):
    if name not in world:
        b = bones[name]
        a = math.radians(angles[name])
        c, s = math.cos(a), math.sin(a)
        px, py = b["head"]
        local = np.array([[c, -s, px - c * px + s * py], [s, c, py - s * px - c * py], [0, 0, 1]])
        world[name] = local if b["parent"] is None else world_of(b["parent"]) @ local
    return world[name]


canvas = np.zeros((H, W, 3), np.float32)
canvas[:] = (1.0, 0.0, 1.0)
for p in meta["pieces"]:
    if only and not p["name"].startswith(only):
        continue
    img = np.array(Image.open(os.path.join(pieces_dir, p["name"] + ".png")).convert("RGBA")).astype(np.float32) / 255
    full = np.zeros((H, W, 4), np.float32)
    full[p["top"]:p["bottom"], p["left"]:p["right"]] = img
    main = p["chain"][1] if len(p["chain"]) > 1 else p["chain"][0]
    warped = cv2.warpAffine(full, world_of(main)[:2].astype(np.float32), (W, H), flags=cv2.INTER_LINEAR)
    a = warped[..., 3:4]
    canvas = warped[..., :3] * a + canvas * (1 - a)
out = (np.clip(canvas, 0, 1) * 255).astype(np.uint8)
if scale != 1:
    out = cv2.resize(out, (int(W * scale), int(H * scale)), interpolation=cv2.INTER_AREA)
Image.fromarray(out).save(out_path)
print("saved", out_path)
