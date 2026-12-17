"""A fist that holds the torch: prepares the hand for an image model and cuts the fist out of its answer.

The torch is a separate image (Assets/Art/Efecte/Torta.png) drawn over a character's hand. The hands of the drawings are
open, so the torch floats beside the palm. This makes, for one drawing, a fist closed on the torch's handle:

  python Tools/img/pumn_torta.py pregateste <spec.rig.json> <pieces dir> <hand bone> <out prefix>
         [--grip 0.45] [--angle -18] [--length 552] [--sub 0.25] [--stick Assets/Art/Efecte/Torta.png] [--scale 3]
  python Tools/img/pumn_torta.py extrage <out prefix> <answer.png> <fist.png>

pregateste: only the arm whose chain holds the hand bone (from rig_cut's pieces, no body behind it) on flat grey (128),
with the handle through the hand where the game puts it: --grip of the way from the wrist (the bone's head) to its tail,
leaning --angle degrees (Unity's z: minus leans the top forward, to the right), --length px long, held --sub of the way
up. A square around the hand, --scale times larger: <prefix>_compus.png, the mask of the hand (white = to redraw):
<prefix>_masca.png, and <prefix>.json (the square, the grip, the angle).

extrage: the model's answer (the same square, any size) brought back to the drawing's pixels, taken off the grey (alpha
from the distance to grey, the colour as if over grey), kept only inside the mask (its edge faded over a few px): the
fist with the bit of handle it holds, <fist.png>, cropped, and <fist>.json with where it lies on the drawing's canvas
(left, top) and the hand bone's head and tail, for the game to put it on the hand. It does not go up the forearm: past
the wrist's bending band (--wrist px, the arm piece's radius at the wrist in the rig) it fades out, since the fist turns
with the hand and the forearm with its own bone.
"""
import argparse
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

GREY = np.array([127.5, 127.5, 127.5])


def pregateste(a):
    spec = json.load(open(a.spec, encoding="utf-8"))
    bone = spec["bones"][a.bone]
    head, tail = np.array(bone["head"], float), np.array(bone["tail"], float)
    L = np.linalg.norm(tail - head)
    pj = json.load(open(os.path.join(a.pieces, "pieces.json"), encoding="utf-8"))
    W, H = pj["canvas"]
    arm = [p for p in pj["pieces"] if a.bone in (p.get("chain") or []) or p.get("bone") == a.bone]
    if not arm:
        sys.exit(f"no piece holds {a.bone}")
    canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    for p in arm:
        canvas.alpha_composite(Image.open(os.path.join(a.pieces, p["name"] + ".png")).convert("RGBA"), (p["left"], p["top"]))

    grip = head + a.grip * (tail - head)
    stick = Image.open(a.stick).convert("RGBA")
    sw = max(1, round(stick.width * a.length / stick.height))
    stick = stick.resize((sw, round(a.length)), Image.LANCZOS)
    big = Image.new("RGBA", (round(a.length) * 2 + sw, round(a.length) * 2 + sw), (0, 0, 0, 0))
    c = np.array(big.size) / 2
    piv = np.array([stick.width / 2, stick.height * (1 - a.sub)])
    big.alpha_composite(stick, tuple(np.round(c - piv).astype(int)))
    big = big.rotate(a.angle, resample=Image.BICUBIC, center=tuple(c))   # PIL turns anticlockwise: Unity's z, y down
    ox, oy = np.round(grip - c).astype(int)   # the pivot onto the grip (placed on a padded canvas: it may stick out)
    full = Image.new("RGBA", (W + big.width * 2, H + big.height * 2), (0, 0, 0, 0))
    full.alpha_composite(big, (ox + big.width, oy + big.height))
    layer = full.crop((big.width, big.height, big.width + W, big.height + H))

    # the square around the hand
    mid = (head + tail) / 2
    half = 1.35 * L
    box = [int(mid[0] - half), int(mid[1] - half), int(mid[0] + half), int(mid[1] + half)]
    grey = Image.new("RGBA", (W, H), (128, 128, 128, 255))
    grey.alpha_composite(canvas)
    grey.alpha_composite(layer)
    pad = Image.new("RGB", (W + 4 * int(half), H + 4 * int(half)), (128, 128, 128))
    pad.paste(grey.convert("RGB"), (2 * int(half), 2 * int(half)))
    sq = pad.crop(tuple(v + 2 * int(half) for v in box))

    # the mask: a capsule over the hand, from a little before the wrist to past the fingertips
    m = Image.new("L", (W, H), 0)
    d = ImageDraw.Draw(m)
    u = (tail - head) / L
    p0, p1, r = head - 0.18 * L * u, tail + 0.25 * L * u, 0.55 * L
    for t in np.linspace(0, 1, 40):
        q = p0 + t * (p1 - p0)
        d.ellipse([q[0] - r, q[1] - r, q[0] + r, q[1] + r], fill=255)
    mpad = Image.new("L", pad.size, 0)
    mpad.paste(m, (2 * int(half), 2 * int(half)))
    msq = mpad.crop(tuple(v + 2 * int(half) for v in box))

    n = (box[2] - box[0]) * a.scale
    sq.resize((n, n), Image.LANCZOS).save(a.out + "_compus.png")
    msq.resize((n, n), Image.NEAREST).save(a.out + "_masca.png")
    info = {"spec": a.spec, "bone": a.bone, "box": box, "grip": grip.tolist(), "angle": a.angle, "length": a.length,
            "sub": a.sub, "head": head.tolist(), "tail": tail.tolist(), "canvas": [W, H]}
    json.dump(info, open(a.out + ".json", "w", encoding="utf-8"), indent=1)
    print(f"{a.out}: box {box}, {n}x{n} px, grip {grip.round(1).tolist()}, angle {a.angle}")


def extrage(a):
    info = json.load(open(a.prefix + ".json", encoding="utf-8"))
    box = info["box"]
    w, h = box[2] - box[0], box[3] - box[1]
    res = Image.open(a.answer).convert("RGB").resize((w, h), Image.LANCZOS)
    mask = Image.open(a.prefix + "_masca.png").convert("L").resize((w, h), Image.NEAREST)
    rgb = np.asarray(res).astype(float)
    dist = np.sqrt(((rgb - GREY) ** 2).sum(2))
    alpha = np.clip((dist - 6) / 30, 0, 1)
    # inside what the grey can't reach from outside, solid (a dark gap between the fingers stays see-through)
    fg = Image.fromarray(((dist > 16) * 255).astype(np.uint8))
    fl = fg.copy()
    ImageDraw.floodfill(fl, (0, 0), 128)
    inside = (np.asarray(fl) != 128) & (dist >= 22)
    alpha = np.maximum(alpha, inside.astype(float))
    col = np.clip((rgb - (1 - alpha[..., None]) * GREY) / np.maximum(alpha[..., None], 1e-3), 0, 255)
    # only inside the mask, its edge faded over 4 px (so the fist meets the forearm and the handle without a seam)
    mk = np.asarray(mask.filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(2))).astype(float) / 255
    alpha = alpha * mk
    # and not up the forearm: the fist turns with the hand, so past the wrist's bending band (--wrist px, the rig's
    # radius there) it fades into the real forearm over 10 px
    head, tail = np.array(info["head"], float), np.array(info["tail"], float)
    u = (tail - head) / np.linalg.norm(tail - head)
    yy, xx = np.mgrid[0:h, 0:w]
    along = (xx + box[0] - head[0]) * u[0] + (yy + box[1] - head[1]) * u[1]
    alpha = alpha * np.clip((along + a.wrist + 14) / 10, 0, 1)
    out = np.dstack([col, alpha * 255]).round().clip(0, 255).astype(np.uint8)
    img = Image.fromarray(out, "RGBA")
    bb = img.getchannel("A").point(lambda v: 255 if v > 4 else 0).getbbox()
    img = img.crop(bb)
    img.save(a.fist)
    left, top = box[0] + bb[0], box[1] + bb[1]
    json.dump({"drawing_canvas": info["canvas"], "left": left, "top": top, "size": [img.width, img.height],
               "bone": info["bone"], "head": info["head"], "tail": info["tail"], "grip": info["grip"],
               "angle": info["angle"]},
              open(os.path.splitext(a.fist)[0] + ".json", "w", encoding="utf-8"), indent=1)
    print(f"{a.fist}: {img.size} at ({left}, {top})")


ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
sub = ap.add_subparsers(dest="cmd", required=True)
p = sub.add_parser("pregateste")
p.add_argument("spec")
p.add_argument("pieces")
p.add_argument("bone")
p.add_argument("out")
p.add_argument("--grip", type=float, default=0.45)
p.add_argument("--angle", type=float, default=-18)
p.add_argument("--length", type=float, default=552)
p.add_argument("--sub", type=float, default=0.25)
p.add_argument("--stick", default="Assets/Art/Efecte/Torta.png")
p.add_argument("--scale", type=int, default=3)
p.set_defaults(fn=pregateste)
p = sub.add_parser("extrage")
p.add_argument("prefix")
p.add_argument("answer")
p.add_argument("fist")
p.add_argument("--wrist", type=float, default=18, help="the rig's bending radius at the wrist, px")
p.set_defaults(fn=extrage)
a = ap.parse_args()
a.fn(a)
