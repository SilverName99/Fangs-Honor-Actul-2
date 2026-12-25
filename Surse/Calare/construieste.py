"""Everything Unity gets for the riding group, from the pictures: pieces, PSB, bones and meshes, the walk and the rest.

    python Surse/Calare/construieste.py [zimbrac] [cal] [--desene]           (from the project's root; without a name: both)

With --desene it starts from generate/ (pregateste.py), otherwise from the drawings already in zimbrac/ and cal/.
Writes unity/: Zimbrac_Calare.psb, Cal_Calare.psb, *.rig.txt, *_mers_curbe.txt, *_odihna_curbe.txt, the fist for Vale's torch
(vale_calare_pumn.png and .json), and unity/bucati/ (the pieces, for the proofs of planse.py).
"""
import json
import os
import subprocess
import sys

import cv2
import numpy as np

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, AICI)
import cal                     # noqa: E402
import cal_bucati              # noqa: E402
import calare                  # noqa: E402
import unelte as u             # noqa: E402
import zimbrac                 # noqa: E402
import zimbrac_bucati          # noqa: E402

ra = calare.ra
U = os.path.join(AICI, "unity")
FEL = {"zimbrac": (zimbrac, zimbrac_bucati, "Zimbrac"), "cal": (cal, cal_bucati, "Cal")}
PROIECT = os.path.join(AICI, "..", "..")
# Vale's near hand, closed on his thigh: at night it holds the torch, so the same hand is drawn again over the stick
PUMN = [(967, 806), (985, 796), (1002, 796), (1032, 811), (1058, 832), (1072, 866), (1071, 891), (1061, 908), (1046, 901), (1024, 898), (1005, 883), (985, 867), (965, 851), (951, 833), (951, 818)]
# where the stick goes through it (canvas pixels) and how it leans (Unity's z): the flame stays behind whoever walks, so more upright it would trail
# over his throat and chin, more leant it would burn in the mane (-33 is where the fire over both is least)
PRINDERE, UNGHI = (1016, 856), -33.0


def pumnul():
    M = u.citeste(os.path.join(AICI, "zimbrac", "zimbrac_calare.png"))
    m = u.poligon(PUMN, M.shape[:2])
    yy, xx = np.mgrid[0:M.shape[0], 0:M.shape[1]].astype(np.float32)
    h, t = zimbrac.OASE["mana_vale"][1], zimbrac.OASE["mana_vale"][2]
    e = np.array(t, float) - h
    e /= np.linalg.norm(e)
    lung = (xx - h[0]) * e[0] + (yy - h[1]) * e[1]
    m = m * np.clip((lung + 4) / 16, 0, 1)                    # it fades into the wrist
    a = u.castig(u.nuanta(u.cu_masca(M, m), *zimbrac_bucati.NUANTA), zimbrac_bucati.OAMENI["vale"])
    ys, xs = np.where(a[..., 3] > 4)
    x0, y0, x1, y1 = int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1
    u.scrie(a[y0:y1, x0:x1], os.path.join(U, "vale_calare_pumn.png"))
    json.dump({"left": x0, "top": y0, "size": [x1 - x0, y1 - y0], "head": list(map(float, h)), "tail": list(map(float, t)),
               "grip": list(map(float, PRINDERE)), "angle": UNGHI}, open(os.path.join(U, "vale_calare_pumn.json"), "w"), indent=1)
    return x1 - x0, y1 - y0


def unul(n):
    m, taie, N = FEL[n]
    dir_ = os.path.join(U, "bucati", n)
    b, forma = taie.bucati()
    zimbrac_bucati.scrie_bucati(b, forma, taie.ORDINE, dir_)
    a = m.animal(dir_)
    rig = os.path.join(U, f"{n}_calare.rig.txt")
    print(f"{N}: " + "; ".join(a.scrie_rig(rig)) + f"; {a.triunghiuri} triangles")
    r = subprocess.run([sys.executable, "-X", "utf8", os.path.join(PROIECT, "Tools", "rig", "rig_psb.py"), dir_, os.path.join(U, f"{N}_Calare.psb")],
                       capture_output=True, text=True, encoding="utf-8")
    print("  " + (r.stdout + r.stderr).strip())
    R = ra.Rig(rig)
    psb = f"Assets/Art/Personaje/Calare/{N}_Calare.psb"
    c, p = m.mersul(a)
    k = c.scrie(os.path.join(U, f"{n}_mers_curbe.txt"), psb, f"Assets/Art/Personaje/Calare/{N}_Calare_Mers.anim",
                [f"{N}: the walk, four beats (near hind, near fore, far hind, far fore), {calare.VITEZA} units/s.", "Made by Surse/Calare/construieste.py; do not edit.",
                 "Values are added to each bone's place in the PSB: rot = degrees, pos = pixels (y up, in the parent's frame), scale = times."], p)
    al = calare.aluneca(a, c, p, R)
    print(f"  walk: {c.T:g} s, a planted hoof goes back {c.S:.0f} px ({c.S / a.ppu:.2f} units) in {c.beta * c.T:.2f} s; {k} curves; the hooves slide at most "
          f"{max(v[0] for v in al.values()):.2f} px and rise {max(v[1] for v in al.values()):.2f} px while planted; the joints: " +
          ", ".join(f"{b} {q[0]:.0f}-{q[1]:.0f} deg" for b, q in c.raport["indoit"].items() if b.endswith("_a")))
    o = m.odihna(a)
    k = o.scrie(os.path.join(U, f"{n}_odihna_curbe.txt"), psb, f"Assets/Art/Personaje/Calare/{N}_Calare_Odihna.anim",
                [f"{N}: the rest.", "Made by Surse/Calare/construieste.py; do not edit."], p, (1, 2, 3))      # the near hind hoof (0) is tipped now and then
    print(f"  rest: {o.T:g} s, {k} curves")
    top = {}
    for f in np.linspace(0, 1, 24, endpoint=False):
        z = c.clip(R).pose(R, f * c.T)
        for cap in [x for x in a.oase if x.startswith("cap_")]:
            q = z.matrix(cap) @ R.bind[cap] @ np.array([*a.coada(cap), 1.0])
            top.setdefault(cap, []).append(q[:2])
    rx = a.oase[next(iter(a.oase))][1][0]
    jos = min(p["bottom"] for p in [max(a.meta["pieces"], key=lambda q: q["bottom"])])
    for cap, v in top.items():
        v = np.array(v)
        print(f"  {cap}: the top of the head at x {(v[:, 0].mean() - rx) / a.ppu:+.2f}, y {(v[:, 1].mean() - (a.H - jos)) / a.ppu:.2f} units from the prefab's root "
              f"(it moves {np.ptp(v[:, 0]) / a.ppu:.2f} x {np.ptp(v[:, 1]) / a.ppu:.2f})")
    print(f"  the figure: {(max(p['right'] for p in a.meta['pieces']) - min(p['left'] for p in a.meta['pieces'])) / a.ppu:.2f} units long, "
          f"{(jos - min(p['top'] for p in a.meta['pieces'])) / a.ppu:.2f} tall")


if __name__ == "__main__":
    os.makedirs(U, exist_ok=True)
    arg = [x for x in sys.argv[1:] if not x.startswith("-")]
    if "--desene" in sys.argv:
        subprocess.run([sys.executable, "-X", "utf8", os.path.join(AICI, "pregateste.py")], check=True)
    for n in arg or list(FEL):
        unul(n)
    print("fist:", pumnul())
