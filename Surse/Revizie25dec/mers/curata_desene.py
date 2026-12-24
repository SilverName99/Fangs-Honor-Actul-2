"""Curăță cele patru desene de drum ale lui Roderick și Bram, ca să poată fi tăiate în bucăți.

    python Surse/Revizie25dec/mers/curata_desene.py        (din rădăcina proiectului)

Ia desenele din Surse/Revizie25dec/mers/ și scrie Surse/Roderick/roderick_mers.png, roderick_odihna.png,
Surse/Bram/bram_mers.png și bram_odihna.png, pe aceeași pânză (coordonatele din .rig.json rămân bune):
- marginea albăstruie-albicioasă (Tools/img/margine_curata.py), ceața aproape străvezie și firimiturile;
- la Roderick: pata neclară de pe limba curelei (amândouă desenele) și dâra ștearsă de sub călcâi (mersul);
- la Roderick, statul pe loc: a doua lamă, cea din stânga jos. Sabia lui e una singură, la șoldul din dreapta
  desenului, cu mânerul la brâu și vârful lângă mână, ca în A-pose; modelul mai desenase una, ieșind de sub haină;
- la Roderick, statul pe loc: vârful lamei, punctat și rupt lângă degete, tras din nou;
- la Bram, statul pe loc: nitul de pe cureaua din dreapta era o gaură prin care se vedea fundalul.
"""
import os
import subprocess
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
RAD = os.path.abspath(os.path.join(AICI, "..", "..", ".."))


def limba_curelei(im, sus, jos, sus_x, jos_x, umbra):
    """Limba curelei, de la `sus` la `jos`, din rândurile curate de sub ea: marginile merg de la sus_x la jos_x."""
    rand = im[jos + 1:jos + 9].astype(np.float32)
    n = len(rand)
    for y in range(sus, jos + 1):
        t = (y - sus) / (jos - sus)
        a, b = (1 - t) * sus_x[0] + t * jos_x[0], (1 - t) * sus_x[1] + t * jos_x[1]
        xs = np.arange(int(np.floor(a)), int(np.ceil(b)) + 1)
        sx = jos_x[0] + (xs - a) / (b - a) * (jos_x[1] - jos_x[0])
        k = (jos - y) % (2 * n - 2)                       # rândurile se iau dus-întors, ca să nu se vadă repetarea
        k = k if k < n else 2 * n - 2 - k
        l0 = np.clip(np.floor(sx).astype(int), 0, im.shape[1] - 2)
        f = (sx - l0)[:, None]
        c = rand[k][l0] * (1 - f) + rand[k][l0 + 1] * f
        c[:, :3] *= umbra + (1 - umbra) * min(1.0, (y - sus) / 14)   # mai închis sub petrecerea de deasupra
        w = np.clip(np.minimum(xs - a, b - xs) + 0.5, 0, 1)[:, None] * min(1.0, (jos + 1 - y) / 4)
        im[y, xs, :3] = np.clip(im[y, xs, :3] * (1 - w) + c[:, :3] * w, 0, 255).astype(np.uint8)


def sterge(im, poligon, sub=256):
    """Scoate ce e în poligon (doar pixelii mai străvezii decât `sub`), cu marginea netedă."""
    h, w = im.shape[:2]
    m = np.zeros((h * 4, w * 4), np.uint8)
    cv2.fillPoly(m, [np.array(poligon, np.int32) * 4], 255)
    m = cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255
    a = im[..., 3].astype(np.float32)
    im[..., 3] = np.where(a < sub, a * (1 - m), a).astype(np.uint8)


def varful_lamei(im):
    """Roderick, statul pe loc: capătul lamei era punctat și rupt lângă degete; se trage din nou, din rândurile curate
    de deasupra, subțiindu-se până la vârf."""
    sursa = im[804:821].astype(np.float32)
    n = len(sursa)
    for y in range(821, 895):
        haina = 490.5 + max(0, y - 830) * 0.16
        for x in range(int(np.ceil(haina)), 517 if y > 865 else int(501.5 + (y - 824) * 0.21)):   # mai jos ajung degetele lângă lamă
            r, _, b, al = (int(v) for v in im[y, x])
            piele = r - b > 45 and r > 80 and x > 503 + (y - 866) * 0.2 and y > 865
            if not piele:
                im[y, x, 3] = 0
        a = np.interp(y, [821, 850, 893], [489.0, 495.7, 507.6])
        c = np.interp(y, [821, 850, 880, 893], [497.4, 503.6, 507.9, 508.4])
        k = (y - 821) % (2 * n - 2)
        k = n - 1 - k if k < n else k - n + 1
        a0, c0 = 484.6 + (k + 4 - 0) * 0.235 - 0.6, 484.6 + (k + 4) * 0.235 + 8.0      # marginile lamei pe rândul-sursă
        for x in range(int(a) - 1, int(c) + 2):
            acop = np.clip(min(x + 0.5 - a, c - x + 0.5), 0, 1)
            if acop <= 0:
                continue
            sx = np.clip(a0 + (x - a) / max(c - a, 1.0) * (c0 - a0), 480, 500)
            i, f = int(sx), sx - int(sx)
            cul = sursa[k, i, :3] * (1 - f) + sursa[k, i + 1, :3] * f
            vechi = im[y, x].astype(np.float32)
            al = acop + vechi[3] / 255 * (1 - acop)
            im[y, x, :3] = np.clip((cul * acop + vechi[:3] * vechi[3] / 255 * (1 - acop)) / al, 0, 255)
            im[y, x, 3] = int(round(al * 255))


def lucreaza(nume, om):
    src, dst = os.path.join(AICI, nume + ".png"), os.path.join(RAD, "Surse", om, nume + ".png")
    subprocess.run([sys.executable, "-X", "utf8", os.path.join(RAD, "Tools", "img", "margine_curata.py"), src, dst], check=True)
    im = np.array(Image.open(dst).convert("RGBA"))
    if nume == "roderick_mers":
        limba_curelei(im, 668, 701, (427.5, 470.5), (423.5, 471.5), 0.72)
        sterge(im, [(650, 1600), (652, 1591), (668, 1587), (690, 1579), (712, 1572), (728, 1562), (770, 1560), (770, 1600)], 150)
    if nume == "roderick_odihna":
        limba_curelei(im, 669, 704, (290.5, 337.5), (284.5, 336.5), 0.72)
        varful_lamei(im)
        sterge(im, [(0, 1230), (0, 1180), (108, 1000), (121, 996), (132, 1003), (152, 1014), (157, 1020), (120, 1090), (40, 1230)])
    if nume == "bram_odihna":
        nit = im[937:953, 216:232].copy()                 # nitul de pe cealaltă curea
        im[948:964, 809:825] = nit
    al = im[..., 3]
    al[al <= 12] = 0
    al[al >= 249] = 255
    n, lab, st, _ = cv2.connectedComponentsWithStats((al > 0).astype(np.uint8), connectivity=8)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] < 300:
            al[lab == i] = 0
    im[al == 0] = 0
    Image.fromarray(im).save(dst)
    print(f"   {dst}: {im.shape[1]}×{im.shape[0]}")


for nume, om in (("roderick_mers", "Roderick"), ("roderick_odihna", "Roderick"), ("bram_mers", "Bram"), ("bram_odihna", "Bram")):
    lucreaza(nume, om)
