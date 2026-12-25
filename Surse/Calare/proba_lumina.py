"""How the game lights a road, measured on its own captures: what the light of the proofs (drum.py) stands on.

    python Surse/Calare/proba_lumina.py            (from the project's root; half a minute)

1. The general light: a capture (in linear space) divided by the painted road under it, beside the numbers of the day's moments,
   with the light's colour as it is written and with the colour turned to linear.
2. The torch: what is there over the general light, by the distance from the flame, and its colour.
3. planse/noapte_ca_in_joc.jpg: today's five walkers at ten in the evening, in the game (above) and drawn by drum.py (below).
The captures are only on the PC (_teste/).
"""
import importlib.util
import os

import cv2
import numpy as np
from PIL import Image

from drum import SCENE, Drum, Om, Torta, cadru, liniar, ra, specul

CAPTURI = "_teste/revizie/cap_dupa/2_06_mersul_"
ORE = (7.5, 13.0, 18.5, 22.0)                          # MomentulZilei.oreMomente; the night lasts whole until half past four
# where the five stand in the capture of ten o'clock (units from the middle of the screen, and up from the road's line)
CINCI = {"Vale": (1.52, .03), "Elian": (-2.57, 1.32), "Finn": (-5.37, -.08), "Roderick": (-6.77, .85), "Bram": (-10.97, -.67)}


def la_ora(scena, ora):
    """The general light's colour, its strength and the road's own colour at an hour, as MomentulZilei mixes them."""
    m = [[x.strip() for x in q.split("|")] for q in ra.read_moments(specul(SCENE[scena])["moments"][0])]
    p = sorted([(o, i) for i, o in enumerate(ORE)] + [(4.5, 3)])
    k = max(i for i, (o, _) in enumerate(p) if o <= ora)
    (de, a), (spre, b) = p[k], p[(k + 1) % len(p)]
    t = min(max((ora - de) / ((spre - de) % 24 or 24), 0), 1)
    t = t * t * (3 - 2 * t)
    mix = lambda x, y: np.array(ra.colour(x)) * (1 - t) + np.array(ra.colour(y)) * t
    return mix(m[a][1], m[b][1]), float(m[a][2]) * (1 - t) + float(m[b][2]) * t, ra.lin(mix(m[a][3].split()[3], m[b][3].split()[3]))


def asaza(cap, scena):
    """The painted road (linear, not coloured by the hour) as it lies under a capture, and how far the camera has gone."""
    s = specul(SCENE[scena])
    f = next(x for x in s["layer"] if x.startswith("Drum|")).split("|")
    k = 1080 / (2 * float(s["camera_size"][0]))
    a = liniar(np.array(Image.open(f[1]).convert("RGBA")) / 255)
    r = k / float(f[2])
    a = cv2.resize(a, (round(a.shape[1] * r), round(a.shape[0] * r)), interpolation=cv2.INTER_AREA)
    sus = int(round((float(s["camera_y"][0]) + float(s["camera_size"][0]) - float(f[3])) * k)) - a.shape[0]
    w = a.shape[1]
    aa = np.concatenate([a] * (1920 // w + 2), 1)

    def semn(q):
        q = np.log(q @ np.array([.2126, .7152, .0722], np.float32) + 1e-3).astype(np.float32)
        return cv2.GaussianBlur(q, (0, 0), 1.2) - cv2.GaussianBlur(q, (0, 0), 14)
    c = cv2.matchTemplate(semn(aa[850 - sus:960 - sus, :w + 1919, :3]), semn(cap[850:960]), cv2.TM_CCOEFF_NORMED)[0]
    o = int(np.argmax(c))
    tot = np.zeros((1080, 1920, 4), np.float32)
    tot[sus:sus + a.shape[0]] = aa[:1080 - sus, o:o + 1920]
    return tot, (o + 960 - w / 2) / k, float(c[o])


def raport(cap, drum, moale):
    ok = (drum[..., 3] > .995) & (drum[..., :3].min(2) > .004)
    g = lambda q: cv2.GaussianBlur(q.astype(np.float32), (0, 0), moale)
    w = g(ok)
    return np.stack([g(cap[..., i] * ok) / np.maximum(g(drum[..., i] * ok), 1e-6) for i in range(3)], 2), w > .9


def generala():
    print("the light on the road, linear (red green blue)")
    for nume, scena, ora in (("proba_01_mers_amiaza", "padure", 13), ("6_in_zori", "padure", 7.5), ("10_noapte_replica_vale", "campie", 20 + 23 / 60), ("proba_03_noapte_mers", "padure", 22)):
        cap = liniar(np.array(Image.open(f"{CAPTURI}{nume}.png").convert("RGBA")) / 255)[..., :3]
        d, _, potrivire = asaza(cap, scena)
        L, ok = raport(cap, d, 6)
        culoare, tarie, drum = la_ora(scena, ora)
        rgb = lambda q: "/".join(f"{x:.3f}" for x in q)
        print(f"  {int(ora):02d}:{round(ora % 1 * 60):02d} {nume:24s} in the game {rgb(np.median(L[850:960][ok[850:960]], 0))}   the colour as written {rgb(culoare * tarie * drum)}   "
              f"made linear {rgb(ra.lin(culoare) * tarie * drum)}   (the road found: {potrivire:.2f})")


def torta():
    cap = liniar(np.array(Image.open("_teste/torte/drum_noapte.png").convert("RGBA")) / 255)[..., :3]
    d, _, _ = asaza(cap, "padure")
    L, ok = raport(cap, d, 3)
    culoare, tarie, drum = la_ora("padure", 22)
    peste = L / drum - culoare * tarie
    c = np.array(Torta.CULOARE)
    s = (peste * c).sum(2) / (c * c).sum()
    ok &= np.abs(peste - s[..., None] * c).sum(2) < .12 * np.maximum(s, .02) + .02        # (not the people)
    yy, xx = np.mgrid[0:1080, 0:1920]
    r = np.hypot(xx - 1086, yy - 672) / (1080 / 25.2)
    print("a torch, on foot (strength 3.5, radius 4.5), by the distance from it: in the game / by drum.py / if it fell evenly; its colour")
    for q in (1.5, 2, 2.5, 3, 3.5, 4):
        z = ok & (np.abs(r - q) < .06) & (yy > 560)
        a = (4.5 - q) / 4
        k = 3.5 * Torta.PALPAIE
        print(f"  {q:3.1f} units: {np.median(s[z]):.2f} / {float(ra.lin(np.array([a]))[0]) * k:.2f} / {a * k:.2f};  " + " ".join(f"{x:.2f}" for x in np.median(peste[z] / peste[z][:, :1], 0)))


def om_cu_torta(nume, mers):
    for raw in open(f"Surse/{nume}/{nume.lower()}_torta.txt", encoding="utf-8-sig"):
        if raw.startswith("hand=" + mers):
            f = [x.strip() for x in raw.strip()[5:].split("|")]
            return Torta(f[1], f[2], f[3])


def planse():
    cap = Image.open(CAPTURI + "proba_03_noapte_mers.png").convert("RGB")
    _, cam, _ = asaza(liniar(np.array(cap.convert("RGBA")) / 255)[..., :3], "padure")
    s = importlib.util.spec_from_file_location("planse_mers", "Surse/Revizie25dec/mers/planse.py")
    m = importlib.util.module_from_spec(s)
    s.loader.exec_module(m)
    oameni = []
    for i, nume in enumerate(m.OAMENI):
        spec, bucati, rig, k = m.fisiere(nume, True)
        _, R, clip = ra.make(spec, rig)
        n = next(x for x in CINCI if x in nume)
        oameni.append(Om(R, bucati, clip, *CINCI[n], .13 * i, k, om_cu_torta(n, "Mers") if n in ("Vale", "Finn") else None))
    a, _ = cadru(Drum("padure", 4), oameni, 1.9, cam)
    eu = Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8))
    W = Image.new("RGB", (900, 960), (120, 110, 96))
    for i, q in enumerate((cap, eu)):
        W.paste(q.crop((300, 500, 1200, 975)), (0, 485 * i))
    os.makedirs("Surse/Calare/planse", exist_ok=True)
    W.save("Surse/Calare/planse/noapte_ca_in_joc.jpg", quality=92)
    print("saved Surse/Calare/planse/noapte_ca_in_joc.jpg: above, the game; below, drum.py (the background's trees stand elsewhere, the steps are at another moment)")


if __name__ == "__main__":
    generala()
    torta()
    planse()
