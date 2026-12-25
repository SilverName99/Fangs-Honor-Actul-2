"""From the generated pictures (generate/) to the drawings that are cut: cleaned, with three small things put right by hand.

    python Surse/Calare/pregateste.py                (from the project's root; writes zimbrac/ and cal/)

zimbrac_calare.png, cal_calare.png    the riding pictures as they came, their faint haze gone, and:
    - Finn's third throwing knife, which the picture had left out (his strap holds three): the first one again, behind it;
    - Vale's and Finn's hair, a little darker and less red, as in their walking drawings;
    - Brother Elian's rope belt, where the picture had a leather belt with a buckle: from the cord that hangs from it.
zimbrac_gol.png, cal_gol.png          the same pictures without riders and reins: outside the mask of that edit they are the
    first picture, pixel by pixel; inside it the edit, taken off its flat grey.
"""
import os

import cv2
import numpy as np

import unelte as u

AICI = os.path.dirname(os.path.abspath(__file__))


def cale(*p):
    return os.path.join(AICI, *p)


def al_treilea_cutit(a):
    F = a.shape[:2]
    cutit = u.poligon([(601, 478), (614, 480), (618, 492), (612, 502), (613, 512), (614, 542), (606, 548), (603, 570), (594, 600), (586, 621), (581, 612), (583, 585), (588, 550), (590, 540),
                       (594, 512), (600, 502), (598, 490)], F)
    strat = u.muta(u.cu_masca(a, cutit), -26, 19)
    strat = u.lumina(strat, .93)
    umbra = np.zeros_like(a)
    umbra[..., :3] = (34, 16, 8)
    umbra[..., 3] = cv2.GaussianBlur(u.muta(cutit, -23, 22), (0, 0), 3) * 120
    jos = u.peste(u.peste(a, u.cu_masca(umbra, (a[..., 3] > 200).astype(np.float32))), strat)
    # behind the first knife and its loop, which stay in front
    fata = u.poligon([(601, 478), (614, 480), (640, 455), (650, 470), (640, 560), (612, 625), (580, 625), (582, 585), (588, 546), (576, 540), (574, 522), (594, 510), (599, 500), (598, 488)], F)
    return u.amesteca(jos, a, fata)


# the hair of the two, down to the hairline
PARUL_FINN = [(470, 100), (700, 90), (722, 150), (718, 215), (714, 252), (695, 260), (684, 240), (682, 215), (672, 196), (662, 188), (655, 200), (652, 222), (640, 215), (632, 228), (622, 235),
              (612, 248), (598, 246), (586, 256), (584, 278), (574, 284), (566, 262), (560, 250), (545, 240), (536, 238), (531, 248), (533, 262), (540, 280), (548, 296), (535, 318), (520, 330), (470, 330)]
PARUL_VALE = [(835, 85), (1010, 75), (1062, 110), (1082, 190), (1066, 234), (1056, 222), (1050, 206), (1045, 216), (1040, 236), (1034, 232), (1030, 218), (1016, 220), (1000, 228), (985, 240),
              (972, 252), (962, 268), (950, 262), (942, 250), (936, 240), (918, 232), (910, 240), (912, 256), (922, 270), (930, 282), (918, 296), (905, 306), (890, 302), (880, 296), (835, 290)]


def zimbrac(a):
    F = a.shape[:2]
    a = u.castig(a, (.875, .885, .92), u.poligon(PARUL_FINN, F, 3))
    a = u.castig(a, (.94, .935, .935), u.poligon(PARUL_VALE, F, 3))
    return al_treilea_cutit(a)


def braul_de_franghie(a):
    F = a.shape[:2]
    # the hanging cord, straightened: from (815, 832) to (797, 930), 12 px wide
    p0, p1, lat = np.array([814.6, 834.0]), np.array([803.6, 916.0]), 4.5
    e = (p1 - p0) / np.linalg.norm(p1 - p0)
    n = np.array([-e[1], e[0]])
    L, G = 96, 21                                                # the belt: length and thickness
    sx, sy = np.meshgrid(np.arange(L), np.arange(G))
    q = p0[None, None] + e[None, None] * (sx * np.linalg.norm(p1 - p0) / L)[..., None] + n[None, None] * ((sy - (G - 1) / 2) / ((G - 1) / 2) * lat)[..., None]
    cord = cv2.remap(np.ascontiguousarray(a), q[..., 0].astype(np.float32), q[..., 1].astype(np.float32), cv2.INTER_LINEAR)
    cord[..., 3] = 255
    v = np.abs((sy - (G - 1) / 2) / ((G - 1) / 2))[..., None]
    cord[..., :3] *= (1.0 - .45 * v ** 3) * .74                    # round, and in the shade of the tabard and the sleeve
    # laid across the waist, a little lower to the right
    alfa = np.radians(7)
    R = np.array([[np.cos(alfa), -np.sin(alfa)], [np.sin(alfa), np.cos(alfa)]])
    c = np.array([914.0, 606.0])
    M = np.hstack([R, (c - R @ np.array([L / 2, G / 2]))[:, None]])
    pus = cv2.warpAffine(cord, M.astype(np.float32), (F[1], F[0]), flags=cv2.INTER_CUBIC, borderValue=(0, 0, 0, 0))
    loc = u.poligon([(876, 594), (900, 593), (915, 590), (937, 591), (951, 596), (953, 611), (952, 622), (945, 624), (930, 618.5), (915, 613), (905, 604), (896, 600.5), (887, 604), (878, 603)], F)
    fund = np.zeros_like(a)
    fund[...] = (30, 19, 13, 255)
    return u.amesteca(a, u.peste(fund, np.clip(pus, 0, 255)), loc)


def gol(M, E, k):
    """The edit without riders as a transparent picture lying exactly over the first one."""
    k = cv2.dilate(k.astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (81, 81))) > 0      # it reaches past its mask a little
    aproape = np.abs(E[..., :3] - 128).max(2) < 9
    seed = (M[..., 3] == 0) & ~k
    _, lab = cv2.connectedComponents(((aproape & k) | seed).astype(np.uint8), connectivity=4)
    ok = np.unique(lab[seed])
    bg = np.isin(lab, ok[ok > 0]) & k
    bg = cv2.morphologyEx(bg.astype(np.uint8), cv2.MORPH_OPEN, np.ones((3, 3))) > 0
    a = cv2.GaussianBlur(cv2.erode((~bg).astype(np.uint8), np.ones((3, 3))).astype(np.float32), (0, 0), .9)
    a = np.clip((a - .08) / .84, 0, 1)
    a[~cv2.dilate(bg.astype(np.uint8), np.ones((7, 7))).astype(bool)] = 1
    P = E.copy()
    P[..., :3] = np.clip(np.where(a[..., None] > .05, (E[..., :3] - 128 * (1 - a[..., None])) / np.maximum(a[..., None], .05), E[..., :3]), 0, 255)
    P[..., 3] = a * 255
    return u.amesteca(M, P, np.clip(cv2.distanceTransform(k.astype(np.uint8), cv2.DIST_L2, 5) / 12, 0, 1))


if __name__ == "__main__":
    for n, retus in (("zimbrac", zimbrac), ("cal", braul_de_franghie)):
        M = u.curata(u.citeste(cale("generate", n + "_calare_gen_1.png")))
        E = u.citeste(cale("generate", n + "_gol_gen_1.png"))
        k = u.citeste(cale("generate", n + "_masca.png"))[..., 0] > 0
        os.makedirs(cale(n), exist_ok=True)
        u.scrie(retus(M), cale(n, n + "_calare.png"))
        u.scrie(gol(M, E, k), cale(n, n + "_gol.png"))
        print(n, "ready")
