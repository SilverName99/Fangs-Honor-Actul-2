"""The proofs of the riding group, without Unity: what the game's camera would show, on the game's roads, at 1920 x 1080.

    python Surse/Calare/planse.py [mers] [incheieturi] [drum] [langa] [gif_drum] [gif_zimbrac] [gif_cal] [plansa] [toate]
    (from the project's root; everything takes about six minutes, each name by itself under a minute)

mers: eight moments of each walk on the forest road, and eight of each rest; incheieturi: the joints enlarged, on magenta;
drum: the group in the forest and on the plain, by day, at dusk and by night; langa: beside today's five walkers, same scale;
gif_*: the group on the road and each animal alone, in motion; plansa: one sheet of them all, CALARE_planse.jpg
(both kept out of git: _teste/revizie/runda2/ramuri/schite/).
"""
import importlib.util
import json
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, AICI)
import calare                               # noqa: E402
import cal                                  # noqa: E402
import zimbrac                              # noqa: E402
from drum import Drum, Om, cadru, ra        # noqa: E402
from construieste import PRINDERE, PUMN, UNGHI, U        # noqa: E402

P = "Surse/Calare/planse"
G = "_teste/revizie/runda2/ramuri/schite"
MODUL = {"zimbrac": zimbrac, "cal": cal}
# the places on the road, in units from the middle of the screen: those of unity/grup_calare_test.txt (FundalBuilder's own way of placing a
# group, seed 2033), the middle of the pair where the middle of the five on foot is today
LOC = {"zimbrac": (-.834, -.293), "cal": (-9.918, .550)}
FAZA = {"zimbrac": 0.0, "cal": .618}
_tine = {}


def animalul(n, mers=True):
    if (n, mers) not in _tine:
        m = MODUL[n]
        a = m.animal(os.path.join(U, "bucati", n))
        rig = ra.Rig(os.path.join(U, f"{n}_calare.rig.txt"))
        c = m.mersul(a)[0] if mers else m.odihna(a)
        _tine[(n, mers)] = (a, rig, c.clip(rig))
    return _tine[(n, mers)]


def torta_lui_vale(o, poza):
    """The torch in Vale's near hand, as Torta.cs holds it: at the grip, turned with the hand, the fist again over the stick."""
    m = poza.matrix("mana_vale") @ o.rig.bind["mana_vale"]
    p = m @ np.array([PRINDERE[0], o.rig.H - PRINDERE[1], 1.0])
    intors = np.degrees(np.arctan2(m[1, 0], m[0, 0]))
    j = json.load(open(os.path.join(U, "vale_calare_pumn.json")))

    def pumn(o, poza, drum):
        a = np.array(Image.open(os.path.join(U, "vale_calare_pumn.png")).convert("RGBA")).astype(np.float32) / 255
        a[..., :3] = ra.lin(a[..., :3]) * a[..., 3:4]
        # canvas pixel of the fist -> screen, through the hand's bone
        s = o.scara
        q0 = np.array(o.ecran(drum, (m @ np.array([j["left"], o.rig.H - j["top"], 1.0]))[:2]))
        qx = np.array(o.ecran(drum, (m @ np.array([j["left"] + 1, o.rig.H - j["top"], 1.0]))[:2])) - q0
        qy = np.array(o.ecran(drum, (m @ np.array([j["left"], o.rig.H - j["top"] - 1, 1.0]))[:2])) - q0
        n = int(max(a.shape) * s) + 8
        orig = np.floor(q0) - 4
        M = np.array([[qx[0], qy[0], q0[0] - orig[0]], [qx[1], qy[1], q0[1] - orig[1]]], np.float32)
        k = 4                                              # four samples a side, then down: the picture is several times larger
        f = cv2.warpAffine(a, M * k, (n * k, n * k), flags=cv2.INTER_AREA, borderValue=(0, 0, 0, 0))
        return cv2.resize(f, (n, n), interpolation=cv2.INTER_AREA), orig[0], orig[1]
    return p[:2], UNGHI + intors, pumn, None


def _torta(o, poza):
    p, g, f, _ = torta_lui_vale(o, poza)
    return p, g, f


def om(n, x, y, mers=True, faza=0.0, torta=False):
    a, rig, clip = animalul(n, mers)
    return Om(rig, os.path.join(U, "bucati", n), clip, x, y, faza, 1.0, _torta if torta else None)


def grupul(mers=True, torta=True):
    return [om(n, *LOC[n], mers=mers, faza=FAZA[n], torta=torta and n == "zimbrac") for n in ("cal", "zimbrac")]


def mergatorii(mers=True):
    """Today's five, from their own proofs' tables."""
    s = importlib.util.spec_from_file_location("planse_mers", "Surse/Revizie25dec/mers/planse.py")
    m = importlib.util.module_from_spec(s)
    s.loader.exec_module(m)
    out = {}
    for nume in m.OAMENI:
        spec, bucati, rig, k = m.fisiere(nume, mers)
        _, R, clip = ra.make(spec, rig)
        out[nume] = (R, bucati, clip, k)
    return out


def imagine(a):
    return Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8))


def litera(n):
    return ImageFont.truetype("arial.ttf", n)


def scrie(im, xy, t, n=22):
    ImageDraw.Draw(im).text(xy, t, fill=(255, 255, 255), font=litera(n), stroke_width=3, stroke_fill=(25, 18, 12))


def foaie(ims, pe_rand, cale, etichete=None):
    w, h = ims[0].size
    r = (len(ims) + pe_rand - 1) // pe_rand
    s = Image.new("RGB", (w * pe_rand, h * r), (40, 36, 32))
    for i, im in enumerate(ims):
        im = im.convert("RGB")
        if etichete:
            scrie(im, (10, 8), etichete[i])
        s.paste(im, ((i % pe_rand) * w, (i // pe_rand) * h))
    s.save(cale, quality=90)
    print("saved", cale, s.size)


TIMPI = ["0/8: spate aproape", "1/8", "2/8: față aproape", "3/8", "4/8: spate departe", "5/8", "6/8: față departe", "7/8"]


def mers():
    for n in ("zimbrac", "cal"):
        for m in (True, False):
            d = Drum("padure", 2)
            ims = []
            for i in range(8):
                o = om(n, 0, -.3, m)
                a, _ = cadru(d, [o], o.clip.T * i / 8, calare.VITEZA * o.clip.T * i / 8 if m else 0)
                ims.append(imagine(a).crop((690, 480, 1230, 960)))
            foaie(ims, 4, f"{P}/{n}_{'mers' if m else 'odihna'}_8.jpg", TIMPI if m else [f"{o.clip.T * i / 8:.1f} s" for i in range(8)])


def incheieturi():
    for n in ("zimbrac", "cal"):
        a, rig, clip = animalul(n)
        dr = ra.Drawing(rig, os.path.join(U, "bucati", n), .5, 2)
        ims = []
        for i in range(12):
            z = clip.pose(rig, clip.T * i / 12)
            ims.append(ra.to_image(ra.over_colour(dr.draw(z, [-60, 860, 1900, 1980]), ra.colour("ff00ff"))))
        foaie(ims, 3, f"{P}/{n}_picioare_magenta.jpg", [f"{i / 12:.2f}" for i in range(12)])


def drum():
    for scena, nume in (("padure", "pădure"), ("campie", "câmpie")):
        for moment, ora in ((2, "zi"), (3, "seara"), (4, "noapte")):
            d = Drum(scena, moment)
            a, _ = cadru(d, grupul(), 1.02, 3.1 if scena == "padure" else 12.0)
            imagine(a).save(f"{P}/drum_{scena}_{ora}.png")
            print("saved", f"{P}/drum_{scena}_{ora}.png")
    d = Drum("padure", 2)
    a, _ = cadru(d, grupul(False), .5, 0.0)          # as the test scene stands in its first second
    imagine(a).save(f"{P}/drum_padure_stau.png")


def langa():
    """The riders and today's walkers on one road, side by side: faces, heads, hands of one size."""
    d = Drum("padure", 2)
    w = mergatorii()
    oameni = [om("zimbrac", 12.6, -.3), om("cal", 3.2, -.3)]
    for i, (nume, (R, bucati, clip, k)) in enumerate(w.items()):
        oameni.append(Om(R, bucati, clip, -4.6 - 3.35 * i, -.3, .1 * i, k))
    a, _ = cadru(d, oameni, .9, 2.0)
    imagine(a).save(f"{P}/langa_mergatori.png")
    imagine(a).crop((0, 430, 1920, 1000)).save(f"{P}/langa_mergatori.jpg", quality=92)
    print("saved", f"{P}/langa_mergatori.png")


def gif_drum():
    os.makedirs(G, exist_ok=True)
    d = Drum("padure", 2)
    ims = []
    fps = 12
    for i in range(int(3.6 * fps)):
        t = i / fps
        a, _ = cadru(d, grupul(), t, calare.VITEZA * t)
        ims.append(imagine(a).crop((340, 470, 1180, 960)).resize((756, 441), Image.LANCZOS))
    ra.save_gif(ims, f"{G}/CALARE_mers_pe_drum.gif", 1 / fps)
    print("saved", f"{G}/CALARE_mers_pe_drum.gif")


def _gif(n):
    os.makedirs(G, exist_ok=True)
    for m, cate in ((True, 24), (False, 60)):
        a, rig, clip = animalul(n, m)
        dr = ra.Drawing(rig, os.path.join(U, "bucati", n), .25, 2)
        box = [-60, 20, 2080, 1990]
        f = []
        for i in range(cate):
            t = clip.T * i / cate
            z = clip.pose(rig, t)
            f.append(ra.marks(ra.to_image(ra.over_colour(dr.draw(z, box), ra.colour("8a8478"))), rig, clip, z, box, .25, t, False, m))
        ra.save_gif(f, f"{G}/CALARE_{n}_{'mers' if m else 'odihna'}.gif", clip.T / cate)
        print("saved", f"{G}/CALARE_{n}_{'mers' if m else 'odihna'}.gif")


def gif_zimbrac():
    _gif("zimbrac")


def gif_cal():
    _gif("cal")


def plansa():
    """One sheet for whoever has a minute: the two drawings, the roads, the walks, today's walkers beside them."""
    L, M, fund = 2400, 20, (233, 220, 196)
    cap = ImageFont.truetype("georgiab.ttf", 34)
    mic = ImageFont.truetype("georgia.ttf", 25)
    parti = []

    def titlu(t, sub=""):
        im = Image.new("RGB", (L, 88 if sub else 58), fund)
        d = ImageDraw.Draw(im)
        d.text((M, 10), t, font=cap, fill=(74, 44, 22))
        if sub:
            d.text((M, 52), sub, font=mic, fill=(96, 70, 46))
        parti.append(im)

    def rand(ims, inalt):
        """Pictures side by side, all of one height, the whole width of the sheet."""
        lat = [im.width * inalt / im.height for im in ims]
        k = (L - M * (len(ims) + 1)) / sum(lat)
        h = round(inalt * k)
        r = Image.new("RGB", (L, h + M), fund)
        x = M
        for im, w in zip(ims, lat):
            r.paste(im.convert("RGB").resize((round(w * k), h), Image.LANCZOS), (round(x), 0))
            x += w * k + M
        parti.append(r)

    titlu("Grupul călare", "Vale și Finn pe zimbracul tău, Fratele Elian pe murgul cu stea albă din grajdurile regelui")
    des = []
    for n in ("cal", "zimbrac"):
        a, rig, clip = animalul(n, False)
        des.append(ra.to_image(ra.over_colour(ra.Drawing(rig, os.path.join(U, "bucati", n), .56, 2).draw(clip.pose(rig, .2), [-50, 10, 2060, 1975]), ra.colour("cbbd9f"))))
    rand(des, 1000)
    im = lambda n: Image.open(f"{P}/{n}")
    titlu("Pe drumul văzut de aproape", "la mărimea din joc: în pădure ziua; pe câmp ziua și la apus; în pădure noaptea, cu torța lui Vale (făcute fără Unity)")
    rand([im("drum_padure_zi.png").crop((180, 380, 1740, 1000))], 620)
    rand([im("drum_campie_zi.png").crop((300, 440, 1250, 960)), im("drum_campie_seara.png").crop((300, 440, 1250, 960)), im("drum_padure_noapte.png").crop((300, 440, 1250, 960))], 520)
    titlu("Pasul, în opt momente", "patru bătăi: spate aproape, față aproape, spate departe, față departe; copitele nu alunecă; capul saltă odată cu picioarele din față")
    for n in ("zimbrac", "cal"):
        f = im(f"{n}_mers_8.jpg")
        w, h = f.width // 4, f.height // 2
        rand([f.crop((w * (i % 4), h * (i // 4) + 36, w * (i % 4 + 1), h * (i // 4 + 1))) for i in range(8)], 400)
    titlu("Lângă cei care merg azi pe jos", "aceeași scară: fețele și mâinile au aceeași mărime")
    rand([im("langa_mergatori.png").crop((60, 500, 1860, 960))], 460)
    s = Image.new("RGB", (L, sum(p.height for p in parti) + M), fund)
    y = 0
    for p in parti:
        s.paste(p, (0, y))
        y += p.height
    s.save(f"{G}/CALARE_planse.jpg", quality=90)
    print("saved", f"{G}/CALARE_planse.jpg", s.size)


if __name__ == "__main__":
    os.makedirs(P, exist_ok=True)
    cere = sys.argv[1:] or ["toate"]
    for f in (mers, incheieturi, drum, langa, gif_drum, gif_zimbrac, gif_cal, plansa):
        if f.__name__ in cere or "toate" in cere:
            f()
