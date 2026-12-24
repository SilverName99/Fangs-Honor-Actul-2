"""Pictează ce stă ascuns sub haine în desenele de mers, ca să se vadă întreg când se mișcă picioarele și brațele.

    python Surse/Revizie25dec/mers/ascunse.py [roderick_mers|bram_mers]        (din rădăcina proiectului)

Citește X.rig.json (ca să știe ce pixeli are fiecare bucată) și ascunse.json (ce se ascunde, sub ce margini) și
scrie imaginile sursă de lângă desen, pe aceeași pânză; rig_cut.py le ia prin "sources" și "hidden_from".

Coapsa continuă sub haină cu pânza ei desenată: în lungul osului, rândurile vizibile se întorc în oglindă, iar
marginile (cu conturul lor cu tot) merg pe liniile date. Coapsa din spate se face din cea din față, în culoarea ei.
"""
import json
import os
import sys

import cv2
import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
RAD = os.path.abspath(os.path.join(AICI, "..", "..", ".."))
N = 256                                                   # coloanele fâșiei desfășurate: de la spate la față
PREA = 0.06                                               # cât trece fâșia de margini, pentru contur


def poligon(h, w, pts):
    m = np.zeros((h * 2, w * 2), np.uint8)
    cv2.fillPoly(m, [np.round(np.array(pts, np.float32) * 2).astype(np.int32)], 255)
    return cv2.resize(m, (w, h), interpolation=cv2.INTER_AREA).astype(np.float32) / 255


def pixelii(im, spec, nume):
    """Pixelii vizibili ai unei bucăți, ca în rig_cut.py: primul poligon care îi prinde."""
    liber = im[..., 3] > 0
    for p in spec["pieces"]:
        m = liber.copy() if p.get("rest") else (poligon(*liber.shape, p["polygons"][0]) > 0.5) & liber
        for q in p.get("polygons", [])[1:]:
            m |= (poligon(*liber.shape, q) > 0.5) & liber
        if p["name"] == nume:
            return m
        liber &= ~m
    raise SystemExit(f"nu e nicio bucată „{nume}”")


class Membru:
    """Sistemul de coordonate al osului: v în lungul lui (0 la șold), u de la spate (−) spre față (+)."""

    def __init__(self, cap, coada):
        self.o = np.array(cap, float)
        d = np.array(coada, float) - self.o
        self.lung = np.hypot(*d)
        self.a = d / self.lung
        self.f = np.array([self.a[1], -self.a[0]])

    def uv(self, p):
        d = np.asarray(p, float) - self.o
        return d @ self.f, d @ self.a

    def xy(self, u, v):
        return self.o[0] + u * self.f[0] + v * self.a[0], self.o[1] + u * self.f[1] + v * self.a[1]


def neteda(x, sigma=4.0):
    k = np.exp(-0.5 * (np.arange(-12, 13) / sigma) ** 2)
    return np.convolve(np.pad(x, 12, mode="edge"), k / k.sum(), mode="valid")


def marginea(mem, masca, pts, spre, masurat, vv):
    """u-ul marginii pe rândurile vv: măsurat pe desen între v0 și v1 (una sau mai multe perechi), iar în rest pe linia dată."""
    perechi = list(zip(masurat[::2], masurat[1::2]))
    g = np.array([mem.uv(p) for p in pts])
    g = g[np.argsort(g[:, 1])]
    linie = np.interp(vv, g[:, 1], g[:, 0])
    uu = np.arange(-260, 261)
    mas = np.full(len(vv), np.nan)
    for i, v in enumerate(vv):
        if any(v0 <= v <= v1 for v0, v1 in perechi):
            x, y = mem.xy(uu, v)
            xi, yi = np.round(x).astype(int), np.round(y).astype(int)
            ok = (xi >= 0) & (yi >= 0) & (xi < masca.shape[1]) & (yi < masca.shape[0])
            on = np.zeros(len(uu), bool)
            on[ok] = masca[yi[ok], xi[ok]]
            if on.any():
                mas[i] = uu[on].max() if spre > 0 else uu[on].min()
    ok = ~np.isnan(mas)
    if ok.any():                                          # peste zona măsurată linia dată se mută lin pe cea măsurată
        i0 = np.where(ok)[0][0]
        dif = mas[i0] - linie[i0]
        out = np.where(ok, np.nan_to_num(mas), linie)
        sus = vv < vv[i0]
        out[sus] = linie[sus] + dif * np.exp(-(vv[i0] - vv[sus]) / 25)
        jos = vv > vv[np.where(ok)[0][-1]]
        out[jos] = mas[ok][-1]
        return neteda(out)
    return neteda(linie)


def ia(im, x, y):
    """Culoarea (cu alfa înmulțit) la coordonatele date."""
    pm = im.astype(np.float32)
    pm[..., :3] *= pm[..., 3:4] / 255
    return cv2.remap(pm, x.astype(np.float32), y.astype(np.float32), cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0))


def desfa(im, masca, mem, sp, fa, vv):
    """Fâșia desfășurată a părții vizibile: rândurile vv, coloanele de la spate la față."""
    s = np.linspace(-PREA, 1 + PREA, N)
    u = sp[:, None] + s[None] * (fa - sp)[:, None]
    x, y = mem.xy(u, vv[:, None])
    d = im.copy()
    d[~masca] = 0
    return ia(d, x, y)


def pune(baza, vizibil, strat, mem, sp, fa, vv, v_jos, castig, stins=18):
    """Așază fâșia pe pânză, sub ce e vizibil; lângă partea vizibilă culoarea ei trece lin în cea desenată."""
    h, w = vizibil.shape
    yy, xx = np.mgrid[0:h, 0:w]
    d0, d1 = xx - mem.o[0], yy - mem.o[1]
    u, v = d0 * mem.f[0] + d1 * mem.f[1], d0 * mem.a[0] + d1 * mem.a[1]
    r = np.clip(v - vv[0], 0, len(vv) - 1)
    b, f = np.interp(v, vv, sp), np.interp(v, vv, fa)
    s = (u - b) / np.maximum(f - b, 1)
    col = (s + PREA) / (1 + 2 * PREA) * (N - 1)
    pm = cv2.remap(strat, col.astype(np.float32), r.astype(np.float32), cv2.INTER_LINEAR, borderValue=(0, 0, 0, 0))
    pm[(v < vv[0]) | (v > v_jos) | (s < -PREA) | (s > 1 + PREA)] = 0
    a = pm[..., 3:4]
    rgb = np.where(a > 0, pm[..., :3] * 255 / np.maximum(a, 1), 0) * castig
    # diferența față de desen, acolo unde se văd amândouă, dusă puțin mai departe
    comun = (vizibil & (a[..., 0] > 200) & (baza[..., 3] > 200)).astype(np.float32)
    dif = (baza[..., :3].astype(np.float32) - rgb) * comun[..., None]
    g = cv2.GaussianBlur(comun, (0, 0), 7)
    dif = cv2.GaussianBlur(dif, (0, 0), 7) / np.maximum(g, 1e-3)[..., None]
    dist = cv2.distanceTransform((~vizibil).astype(np.uint8), cv2.DIST_L2, 5)
    rgb = rgb + dif * (np.exp(-dist / stins) * (g > 0.004))[..., None]
    plin = (a[..., 0] > 100) | vizibil                    # marginea tare, cu 3 px mai strânsă: rig_cut o întinde la loc („underlap”)
    strans = cv2.erode(plin.astype(np.uint8), np.ones((7, 7), np.uint8)) > 0
    out = np.dstack([np.clip(rgb, 0, 255), np.where(strans, 255, 0)])
    out[vizibil] = baza[vizibil]
    return out


def lucreaza(nume, reteta):
    cale = os.path.join(RAD, reteta["dosar"])
    spec = json.load(open(os.path.join(cale, nume + ".rig.json"), encoding="utf-8-sig"))
    im = np.array(Image.open(os.path.join(cale, spec["image"])).convert("RGBA"))
    h, w = im.shape[:2]
    imagini, fasii = {}, {}
    for z in reteta["zone"]:
        out = imagini.setdefault(z["in"], np.zeros((h, w, 4), np.float32))
        if z["fel"] == "coapsa":
            os_ = spec["bones"][z["os"]]
            mem = Membru(os_["head"], os_["tail"])
            masca = pixelii(im, spec, z["bucata"]) & (im[..., 3] > 100)
            vv = np.arange(z["de_la"], z["pana_la"] + 1, dtype=float)
            sp = marginea(mem, masca, z["spate"], -1, z["masurat_spate"], vv)
            fa = marginea(mem, masca, z["fata"], 1, z["masurat_fata"], vv)
            if "din" in z:                                # pânza altei coapse, la aceeași înălțime pe os
                sursa, vs, lung = fasii[z["din"]]
                r = np.clip(vv * lung / mem.lung - vs[0], 0, len(vs) - 1)
                strat = cv2.remap(sursa, np.tile(np.arange(N, dtype=np.float32), (len(vv), 1)),
                                  np.tile(r[:, None].astype(np.float32), (1, N)), cv2.INTER_LINEAR)
                mij = pixelii(im, spec, z["bucata"])
                x, y = mem.xy(sp[:, None] + np.linspace(0.2, 0.8, 40)[None] * (fa - sp)[:, None], vv[:, None])
                xi, yi = np.clip(np.round(x).astype(int), 0, w - 1), np.clip(np.round(y).astype(int), 0, h - 1)
                on = mij[yi, xi] & (vv[:, None] > z.get("culoare_de_la", vv[0])) & (vv[:, None] < z["culoare_pana_la"])
                c = ((np.linspace(0.2, 0.8, 40) + PREA) / (1 + 2 * PREA) * (N - 1)).astype(int)
                a_mea = im[yi, xi, :3][on].astype(np.float32).mean(0)
                a_lui = (strat[:, c, :3] * 255 / np.maximum(strat[:, c, 3:4], 1))[on].mean(0)
                castig = a_mea / a_lui
            else:                                         # propria pânză, în oglindă de la rândul „oglinda”
                fas = desfa(im, masca, mem, sp, fa, vv)
                v0, v1 = z["oglinda"], z["pana_unde"]
                k = np.abs(v0 - vv)
                per = v1 - v0
                k = k % (2 * per)
                k = np.where(k > per, 2 * per - k, k)
                r = np.where(vv < v0, v0 + k, vv) - vv[0]
                strat = cv2.remap(fas, np.tile(np.arange(N, dtype=np.float32), (len(vv), 1)),
                                  np.tile(r[:, None].astype(np.float32), (1, N)), cv2.INTER_LINEAR)
                castig = np.ones(3)
            umb = z.get("umbra")                          # [de la v, până la v, cât]: mai închis spre brâu
            if umb:
                t = np.clip((umb[1] - vv) / (umb[1] - umb[0]), 0, 1)
                strat = strat.copy()
                strat[..., :3] *= (1 - (1 - umb[2]) * t)[:, None, None]
            fasii[z["bucata"]] = (strat, vv, mem.lung)
            viz = pixelii(im, spec, z["bucata"])
            nou = pune(im, viz, strat, mem, sp, fa, vv, z["jos"], castig.astype(np.float32))
            m = (nou[..., 3] > 0)
            out[m] = nou[m]
            print(f"   {nume}: {z['bucata']}, {int((m & ~viz).sum())} px pictați (culoare {np.round(castig, 2)})")
        elif z["fel"] == "copie":                         # desenul însuși, mai închis (ce e sub mânecă, din mânecă)
            m = poligon(h, w, z["poligon"])
            dx, dy = z.get("din_loc", [0, 0])
            M = np.float32([[1, 0, -dx], [0, 1, -dy]])
            src = cv2.warpAffine(im, M, (w, h)).astype(np.float32)
            src[..., :3] *= z.get("umbra", 1.0)
            src[..., 3] = np.where((m > 0.5) & (src[..., 3] > 100), 255, 0)
            q = src[..., 3] > 0
            out[q] = src[q]
            print(f"   {nume}: {z['bucata']}, {int(q.sum())} px din desen")
        elif z["fel"] == "culoare":                       # căptușeala dintr-o despicătură: o culoare, mai închisă spre jos
            m = poligon(h, w, z["poligon"]) > 0.5
            yy = np.mgrid[0:h, 0:w][0].astype(np.float32)
            t = np.clip((yy - z["de_la_y"]) / (z["pana_la_y"] - z["de_la_y"]), 0, 1)[..., None]
            c = np.array(z["sus"], np.float32) * (1 - t) + np.array(z["jos"], np.float32) * t
            zgomot = cv2.GaussianBlur(np.random.default_rng(3).normal(0, 1, (h, w)).astype(np.float32), (0, 0), 3) * 14
            out[m] = np.dstack([np.clip(c + zgomot[..., None], 0, 255), np.full((h, w), 255, np.float32)])[m]
            print(f"   {nume}: {z['bucata']}, {int(m.sum())} px căptușeală")
    for n, a in imagini.items():
        Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(os.path.join(cale, n))
        print(f"   scris {os.path.join(reteta['dosar'], n)}")


retete = json.load(open(os.path.join(AICI, "ascunse.json"), encoding="utf-8"))
for nume in sys.argv[1:] or list(retete):
    lucreaza(nume, retete[nume])
