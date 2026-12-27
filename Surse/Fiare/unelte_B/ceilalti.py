"""The grey wolf and the boar dodging and fallen (asked by the author, 27 December 2026): from the generated picture to the
one of the game, with the same finishing as the beasts' (fin.py): the edge cleaned, the grain softened, the light brought to
that of their other pictures (the median brightness of the full pixels: wolf 0.32-0.34, boar 0.22-0.23).

    python Surse/Fiare/unelte_B/ceilalti.py

Writes Surse/Lup/lup_ferit.png, lup_cazut.png and Surse/Mistret/mistret_ferit.png, mistret_cazut.png; the game's copies are
Assets/Art/Lovituri/Lup_Ferit.png, Lup_Cazut.png, Mistret_Ferit.png, Mistret_Cazut.png.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from fin import P, Image, clean, np, save, soft

# what is generated, what comes out, the brightness it is brought to, the smallest crumb that stays (the boar's crumbs of earth)
DESENE = [("Surse/Lup/lup_ferit_gen.png", "Surse/Lup/lup_ferit.png", 0.315, 60),
          ("Surse/Lup/lup_cazut_gen.png", "Surse/Lup/lup_cazut.png", 0.335, 60),
          ("Surse/Mistret/mistret_ferit_gen.png", "Surse/Mistret/mistret_ferit.png", 0.221, 25),
          ("Surse/Mistret/mistret_cazut_gen.png", "Surse/Mistret/mistret_cazut.png", 0.228, 60)]
GRI = np.float32([.299, .587, .114])


def lumina(a):
    return float(np.median((a[..., :3] @ GRI)[a[..., 3] > 250]) / 255)


for din, unde, tinta, firimituri in DESENE:
    a = soft(clean(Image.open(P + din), specks=firimituri), 2)
    g = float(np.clip(np.log(tinta) / np.log(lumina(a)), .9, 1.25))
    y = np.clip(a[..., :3] / 255 @ GRI, 1e-3, 1)[..., None]
    a[..., :3] = np.clip(a[..., :3] * np.power(y, g - 1), 0, 255)
    save(a, P + unde)
