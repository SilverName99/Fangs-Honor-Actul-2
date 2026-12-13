"""A carving generated in stone (the dragon's eye carved into the fight panel's slate, asked by the author), made to melt
into the panel: its stone is brought to the panel's slate (the mean and spread of its plain edge matched to those of
the panel's own image), and its edge fades away in a soft oval, so only the carving and a little of the stone round it
show. With --gri (the author's choice for the eye) it is all the one grey stone: its brightness alone is taken, in the
slate's own colour, so no warm trace is left (in the pupil, say); without it, what is clearly warmer than the stone keeps
some of its warmth.

Usage (from the project folder):
  python Tools/img/gravura_piatra.py Surse/Interfata/generate/decor_ochi_piatra.png Assets/Art/Interfata/Decor/OchiPiatra.png --gri
"""
import sys
import numpy as np
from PIL import Image

ARDEZIE = 'Assets/Art/Interfata/Panou/PanouLupta.png'


def statistici(a):
    a = a.reshape(-1, a.shape[-1])
    return a.mean(axis=0), a.std(axis=0) + 1e-3


def margine(a, h, w):
    b = max(8, int(min(h, w) * 0.07))   # a band all round: the plain stone
    c = a.shape[-1]
    return np.concatenate([a[:b].reshape(-1, c), a[-b:].reshape(-1, c), a[:, :b].reshape(-1, c), a[:, -b:].reshape(-1, c)])


def main():
    src, dst = sys.argv[1], sys.argv[2]
    gri = '--gri' in sys.argv[3:]
    im = np.array(Image.open(src).convert('RGB')).astype(np.float32)
    h, w = im.shape[:2]
    # the panel's slate: the middle of its own image, where nothing is drawn
    pan = np.array(Image.open(ARDEZIE).convert('RGB')).astype(np.float32)
    ph, pw = pan.shape[:2]
    ref = pan[int(ph * 0.3):int(ph * 0.7), int(pw * 0.42):int(pw * 0.58)]
    m_ref, s_ref = statistici(ref)
    if gri:
        lum = im.mean(axis=2, keepdims=True)
        m_gen, s_gen = statistici(margine(lum, h, w))
        s = max(0.85, float(s_ref.mean() / s_gen[0]))   # not too flat: the relief keeps its light and shade
        out = (lum - m_gen[0]) * s + m_ref              # the one slate colour everywhere
    else:
        m_gen, s_gen = statistici(margine(im, h, w))
        s = max(0.85, float(np.mean(s_ref / s_gen)))
        out = (im - m_gen) * s + m_ref
        cald = np.clip(((im[..., 0] - im[..., 2]) - 25) / 40, 0, 1)[..., None]
        out = out * (1 - cald) + im * cald
    out = np.clip(out, 0, 255)
    # a soft oval edge
    yy, xx = np.mgrid[0:h, 0:w]
    r = np.sqrt(((xx - w / 2) / (w / 2)) ** 2 + ((yy - h / 2) / (h / 2)) ** 2)
    alfa = np.clip((1.0 - r) / 0.32, 0, 1) ** 1.5
    rgba = np.dstack([out, alfa * 255]).astype(np.uint8)
    im2 = Image.fromarray(rgba, 'RGBA')
    k = 512 / w
    im2 = im2.resize((512, round(h * k)), Image.LANCZOS)
    im2.save(dst)
    print(f'{dst}: {im2.size[0]}x{im2.size[1]}, {"grey, " if gri else ""}slate {m_ref.round(1)}, spread x{s:.2f}')


if __name__ == '__main__':
    main()
