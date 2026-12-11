"""Draw a labelled coordinate grid over a drawing (on grey), to place bones and cut lines.

Usage: python rig_grid.py <image.png> <out.jpg> [step=100] [crop x0,y0,x1,y1]
"""
import sys

from PIL import Image, ImageDraw, ImageFont

src, dst = sys.argv[1], sys.argv[2]
step = int(sys.argv[3]) if len(sys.argv) > 3 else 100
crop = tuple(int(v) for v in sys.argv[4].split(",")) if len(sys.argv) > 4 else None

img = Image.open(src).convert("RGBA")
bg = Image.new("RGBA", img.size, (120, 120, 120, 255))
bg.alpha_composite(img)
ox, oy = (crop[0], crop[1]) if crop else (0, 0)
if crop:
    bg = bg.crop(crop)
d = ImageDraw.Draw(bg)
try:
    font = ImageFont.truetype("arial.ttf", 22)
except OSError:
    font = ImageFont.load_default()
w, h = bg.size
for x in range((ox // step + 1) * step, ox + w, step):
    d.line([(x - ox, 0), (x - ox, h)], fill=(0, 255, 255, 255), width=1)
    d.text((x - ox + 3, 3), str(x), fill=(0, 255, 255, 255), font=font)
for y in range((oy // step + 1) * step, oy + h, step):
    d.line([(0, y - oy), (w, y - oy)], fill=(255, 255, 0, 255), width=1)
    d.text((3, y - oy + 3), str(y), fill=(255, 255, 0, 255), font=font)
bg.convert("RGB").save(dst)
print("saved", dst, bg.size)
