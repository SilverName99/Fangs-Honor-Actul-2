"""Write the pieces made by rig_cut.py as a layered PSB (Photoshop Large Document, version 2), and check it.

Raw 8-bit RGBA channels, bottom layer first, a composite image, and a stable layer id per layer name
('lyid', so reordering layers never remaps one layer onto another's import data in Unity).

Usage: python rig_psb.py <pieces_dir> <out.psb>        writes, then reads the file back to check it
"""
import json
import os
import struct
import sys
import zlib

import numpy as np
from PIL import Image

pieces_dir, out_path = sys.argv[1], sys.argv[2]
meta = json.load(open(os.path.join(pieces_dir, "pieces.json"), encoding="utf-8-sig"))
W, H = meta["canvas"]

layers = []
for p in meta["pieces"]:
    img = np.array(Image.open(os.path.join(pieces_dir, p["name"] + ".png")).convert("RGBA"))
    assert img.shape[:2] == (p["bottom"] - p["top"], p["right"] - p["left"]), p["name"]
    layers.append((p, img))


def pascal_name(name):
    b = name.encode("ascii")[:255]
    raw = bytes([len(b)]) + b
    return raw + b"\0" * ((4 - len(raw) % 4) % 4)


records, channel_data = bytearray(), bytearray()
for p, img in layers:
    h, w = img.shape[:2]
    planes = [(-1, img[..., 3]), (0, img[..., 0]), (1, img[..., 1]), (2, img[..., 2])]
    records += struct.pack(">iiii", p["top"], p["left"], p["bottom"], p["right"])
    records += struct.pack(">H", len(planes))
    for cid, _ in planes:
        records += struct.pack(">hQ", cid, 2 + w * h)  # PSB: 8-byte channel length
    records += b"8BIMnorm" + struct.pack(">BBBB", 255, 0, 0, 0)
    layer_id = zlib.crc32(p["name"].encode("ascii")) & 0x7FFFFFFF
    extra = struct.pack(">II", 0, 0) + pascal_name(p["name"]) + b"8BIMlyid" + struct.pack(">Ii", 4, layer_id)
    records += struct.pack(">I", len(extra)) + extra
    for _, plane in planes:
        channel_data += struct.pack(">H", 0) + np.ascontiguousarray(plane).tobytes()

layer_info = struct.pack(">h", -len(layers)) + bytes(records) + bytes(channel_data)
if len(layer_info) % 2:
    layer_info += b"\0"
layer_and_mask = struct.pack(">Q", len(layer_info)) + layer_info + struct.pack(">I", 0)

comp = np.zeros((H, W, 4), np.float32)
for p, img in layers:
    full = np.zeros((H, W, 4), np.float32)
    full[p["top"]:p["bottom"], p["left"]:p["right"]] = img.astype(np.float32) / 255
    a = full[..., 3:4]
    comp[..., :3] = full[..., :3] * a + comp[..., :3] * (1 - a)
    comp[..., 3:4] = a + comp[..., 3:4] * (1 - a)
alpha = comp[..., 3:4]
straight = np.where(alpha > 0, comp[..., :3] / np.maximum(alpha, 1e-6), 0)
comp8 = (np.clip(np.concatenate([straight, alpha], axis=2), 0, 1) * 255 + 0.5).astype(np.uint8)

with open(out_path, "wb") as f:
    f.write(b"8BPS" + struct.pack(">H", 2) + b"\0" * 6)
    f.write(struct.pack(">HIIHH", 4, H, W, 8, 3))
    f.write(struct.pack(">II", 0, 0))  # colour mode data, image resources
    f.write(struct.pack(">Q", len(layer_and_mask)) + layer_and_mask)
    f.write(struct.pack(">H", 0))
    for c in range(4):
        f.write(np.ascontiguousarray(comp8[..., c]).tobytes())

# Read it back: structure, layer names and sizes.
data = open(out_path, "rb").read()
pos = 26
pos += 4 + struct.unpack_from(">I", data, pos)[0]
pos += 4 + struct.unpack_from(">I", data, pos)[0]
lm_len = struct.unpack_from(">Q", data, pos)[0]; pos += 8; lm_end = pos + lm_len
li_len = struct.unpack_from(">Q", data, pos)[0]; pos += 8; li_end = pos + li_len
count = abs(struct.unpack_from(">h", data, pos)[0]); pos += 2
names = []
for _ in range(count):
    t, l, b, r = struct.unpack_from(">iiii", data, pos); pos += 16
    nch = struct.unpack_from(">H", data, pos)[0]; pos += 2 + nch * 10 + 12
    extra = struct.unpack_from(">I", data, pos)[0]; pos += 4; ex_end = pos + extra
    pos += 4 + struct.unpack_from(">I", data, pos)[0]
    pos += 4 + struct.unpack_from(">I", data, pos)[0]
    names.append(data[pos + 1:pos + 1 + data[pos]].decode())
    pos = ex_end
assert names == [p["name"] for p, _ in layers]
assert lm_end + 2 + W * H * 4 == len(data), "size mismatch"
print(f"wrote and checked {out_path}: {count} layers, {len(data) // 1024} KB")
