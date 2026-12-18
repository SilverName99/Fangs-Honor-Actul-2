"""Harta Sectorului 7 (al Baumului; atunci, Sectorul 6) fără tabăra militară din fața Baumului și cu castelul de pe stâncă mai departe (cerut de autor):
din editarea modelului (aliniată peste hartă cu aliniaza.py) se iau doar locul taberei și locul castelului vechi;
castelul pe stânca lui, pe care modelul îl pusese pe podișul cu brumă (peste locul crăpăturii), e mutat în pădurea de
deasupra vadului; restul hărții rămâne neatins. Noaptea: aceleași bucăți, întunecate ca restul hărții de noapte
(o potrivire de culori zi → noapte, învățată din perechea veche), puse în noaptea veche.

    cd Surse/Sector7/generate
    python ../../../Tools/img/sector7_compune.py v2_d_compus.png v2_noapte_aliniat.png v2_d_noapte.png
"""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
baza = Image.open('v2_b_edit.png').convert('RGB')
edit = Image.open('v2_c_aliniat.png').convert('RGB')
W, H = baza.size
k = W / 1920
def masca(forme, moale):
    m = Image.new('L', (W, H), 0)
    d = ImageDraw.Draw(m)
    for f in forme:
        if f[0] == 'r':
            _, x0, y0, x1, y1 = f
            d.rounded_rectangle([x0 * k, y0 * k, x1 * k, y1 * k], radius=30 * k, fill=255)
        else:
            _, cx, cy, rx, ry = f
            d.ellipse([(cx - rx) * k, (cy - ry) * k, (cx + rx) * k, (cy + ry) * k], fill=255)
    return m.filter(ImageFilter.GaussianBlur(moale * k))
# 1. the camp and the old castle, from the edit
m1 = masca([('r', 730, 684, 1046, 866), ('r', 852, 466, 1050, 684)], 10)
out = Image.composite(edit, baza, m1)
# 2. the castle on its rock, moved: from (1168, 140) to (660, 428)
sx, sy, tx, ty = 1168, 140, 660, 428
dx, dy = int((tx - sx) * k), int((ty - sy) * k)
mut = Image.new('RGB', (W, H))
mut.paste(edit, (dx, dy))
m2 = masca([('e', tx, ty + 8, 60, 78)], 9)
out = Image.composite(mut, out, m2)
out.save(sys.argv[1])
print('ok')

# the night: the same pieces, darkened as the rest of the night map is (an affine colour map day -> night, fitted on
# the old pair, the lit windows left out), laid into the old night
if len(sys.argv) > 3:
    zi_v = np.asarray(baza.resize((480, 270), Image.BILINEAR), np.float32).reshape(-1, 3) / 255
    noapte_v = Image.open(sys.argv[2]).convert('RGB')
    nv = np.asarray(noapte_v.resize((480, 270), Image.BILINEAR), np.float32).reshape(-1, 3) / 255
    bun = nv.max(axis=1) < 0.55
    A = np.hstack([zi_v[bun], np.ones((bun.sum(), 1), np.float32)])
    M, *_ = np.linalg.lstsq(A, nv[bun], rcond=None)
    z = np.asarray(out, np.float32) / 255
    n = np.clip(np.concatenate([z, np.ones(z.shape[:2] + (1,), np.float32)], axis=2) @ M, 0, 1)
    nimg = Image.fromarray((n * 255 + 0.5).astype(np.uint8))
    mm = Image.fromarray(np.maximum(np.asarray(m1), np.asarray(m2)))
    Image.composite(nimg, noapte_v, mm).save(sys.argv[3])
    print('night ok')
