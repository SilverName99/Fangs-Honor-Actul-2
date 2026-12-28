"""Piesele mici ale hărții sectorului și ale plăcuței „Înapoi”, făcute din desenele care sunt deja în joc (28 decembrie 2026):

- lumina de sub mouse a plăcuței de lemn (ui_hud_placuta), ca la butoanele pătrate: Assets/Resources/Actul1/ui_hud_placuta_hover.png,
  cu 24 de pixeli mai mult pe fiecare parte (margine);
- rația și brațul de lemne „goale” (cele care lipsesc pe foaia unui drum): doar conturul lor, în cerneală:
  Assets/Resources/Interfata/ratii_gol.png și lemne_gol.png, la mărimea iconițelor pline din Assets/Art/Interfata/Iconite.

    python -I -X utf8 Tools/img/harta_provizii.py
"""
import cv2
import numpy as np
from PIL import Image

MARGINE = 24
HALOU, MIEZ = (255, 184, 74), (255, 232, 170)     # ca la benzi.py


def citeste(cale):
    return np.asarray(Image.open(cale).convert('RGBA')).astype(np.float32) / 255


def scrie(cale, rgb, a):
    im = np.dstack([np.clip(rgb, 0, 1), np.clip(a, 0, 1)])
    Image.fromarray((im * 255 + 0.5).astype(np.uint8), 'RGBA').save(cale)
    print(cale, im.shape[1], 'x', im.shape[0])


def placuta():
    p = np.pad(citeste('Assets/Resources/Actul1/ui_hud_placuta.png'), ((MARGINE, MARGINE), (MARGINE, MARGINE), (0, 0)))
    a = p[..., 3]
    forma = (a > 0.5).astype(np.uint8)
    afara = cv2.distanceTransform(1 - forma, cv2.DIST_L2, 5)
    # aurul de pe margine și lemnul, mai luminoase și mai calde; în jur, un halou care se stinge
    lum = (p[..., :3] @ np.array([0.2126, 0.7152, 0.0722], np.float32))[..., None]
    cald = np.clip(p[..., :3] * (1.45 + 0.5 * lum) + np.array([0.075, 0.035, 0.0], np.float32), 0, 1)
    halou = 0.85 * np.exp(-(afara / 9.0) ** 1.15) * np.clip((MARGINE - afara) / 8, 0, 1)
    miez = np.exp(-((afara - 0.6) / 1.6) ** 2) * 0.8
    fund = np.array(HALOU, np.float32) / 255 * (1 - miez[..., None]) + np.array(MIEZ, np.float32) / 255 * miez[..., None]
    alfa_fund = np.maximum(halou, miez) * (afara > 0)
    total = a + alfa_fund * (1 - a)
    rgb = (cald * a[..., None] + fund * (alfa_fund * (1 - a))[..., None]) / np.maximum(total, 1e-4)[..., None]
    scrie('Assets/Resources/Actul1/ui_hud_placuta_hover.png', rgb, total)


def gol(sursa, iesire):
    p = citeste(sursa)
    a = p[..., 3]
    forma = (a > 0.5).astype(np.uint8)
    inauntru = cv2.distanceTransform(np.pad(forma, 2), cv2.DIST_L2, 5)[2:-2, 2:-2]
    linie = np.clip((13 - inauntru) / 3, 0, 1) * (inauntru > 0)
    alfa = np.maximum(linie * 0.62, 0.07 * (a > 0.5))
    alfa = cv2.GaussianBlur(alfa, (0, 0), 1.2)
    scrie(iesire, np.broadcast_to(np.array([74, 46, 22], np.float32) / 255, p.shape[:2] + (3,)), alfa)


if __name__ == '__main__':
    placuta()
    gol('Assets/Art/Interfata/Iconite/Ratii.png', 'Assets/Resources/Interfata/ratii_gol.png')
    gol('Assets/Art/Interfata/Iconite/Lemne.png', 'Assets/Resources/Interfata/lemne_gol.png')
