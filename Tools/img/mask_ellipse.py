"""Fade out, below a line, everything outside an ellipse: e.g. keep only a little earth around the foot of a stick.

    python Tools/img/mask_ellipse.py in.png out.png --center 695,2300 --radii 150,55 --below 2150 [--feather 70] [--fade 0.8]
                                     [--keep x0,y0,x1,y1 ...]

Only rows from --below down are touched (blended in over 40 rows, so there is no edge). There, a pixel keeps its alpha
inside the ellipse, loses it over --feather pixels outside, and the whole kept part is multiplied by --fade (to make it
fainter). Above --below the image stays as it is, and so does every --keep box (e.g. the stick itself).
"""
import argparse

import numpy as np
from PIL import Image


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("src")
    ap.add_argument("dst")
    ap.add_argument("--center", required=True, help="x,y of the ellipse")
    ap.add_argument("--radii", required=True, help="rx,ry of the ellipse")
    ap.add_argument("--below", type=float, required=True, help="only rows from this y down")
    ap.add_argument("--feather", type=float, default=70.0, help="pixels over which the alpha goes to 0 outside")
    ap.add_argument("--fade", type=float, default=1.0, help="multiplies the alpha of what is kept below the line")
    ap.add_argument("--keep", nargs="*", default=[], help="boxes x0,y0,x1,y1 left as they are")
    a = ap.parse_args()

    im = np.array(Image.open(a.src).convert("RGBA")).astype(np.float32)
    h, w = im.shape[:2]
    cx, cy = (float(v) for v in a.center.split(","))
    rx, ry = (float(v) for v in a.radii.split(","))
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    e = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)               # 1 on the ellipse
    outside = (e - 1.0) * min(rx, ry)                                        # about pixels outside it
    keep = np.clip(1.0 - outside / a.feather, 0.0, 1.0) * a.fade
    touch = np.clip((yy - a.below) / 40.0, 0.0, 1.0)                         # 0 above the line, 1 well below it
    factor = 1.0 - touch * (1.0 - keep)
    for box in a.keep:
        x0, y0, x1, y1 = (int(float(v)) for v in box.split(","))
        factor[max(0, y0):y1, max(0, x0):x1] = 1.0
    im[:, :, 3] *= factor
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).save(a.dst)
    print(f"{a.src} -> {a.dst}: kept an ellipse at ({cx:.0f}, {cy:.0f}) r ({rx:.0f}, {ry:.0f}) below y {a.below:.0f}")


if __name__ == "__main__":
    main()
