"""A provisional "fallen" image (DE HOTĂRÂT, till the author makes the real one): the fighter's drawing on the field,
laid down on his back with his head behind him (turned a quarter to the left, for one facing right), a little darker
and greyer. Prints the image's height against him standing, for Surse/lovituri.txt.

Usage (from the project folder):
  python Tools/img/cazut_provizoriu.py Assets/Art/Lovituri/Roderick_Stat.png Assets/Art/Lovituri/Roderick_Cazut.png
"""
import sys
import numpy as np
from PIL import Image


def main():
    src, dst = sys.argv[1], sys.argv[2]
    im = Image.open(src).convert('RGBA')
    w, h = im.size
    culcat = im.rotate(90, expand=True, resample=Image.BICUBIC)   # counter-clockwise: the head goes to the left
    a = np.array(culcat).astype(np.float32)
    gri = a[:, :, :3].mean(axis=2, keepdims=True)
    a[:, :, :3] = (a[:, :, :3] * 0.8 + gri * 0.2) * 0.88
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA').save(dst)
    print(f'{dst}: {culcat.size[0]}x{culcat.size[1]}, height against him standing {w / h:.3f}')


if __name__ == '__main__':
    main()
