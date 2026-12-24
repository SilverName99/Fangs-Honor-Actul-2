"""Potolește o imagine de zonă ca să stea lângă zonele Baumului din Actul 1: strânge cadrul pe clădire, coboară
detaliul mărunt și saturația, estompează josul (prim-planul), iar la o imagine de noapte stinge luminile calde și o
răcește până la cifrele nopților Baumului. Fără nicio generare: e proba fără credite din planul sătucului
(_teste/revizie/date/satuc_plan.md, 3.1) și plasa de siguranță pentru imaginile care ies puțin peste intervale.

    python Tools/img/potoleste_zona.py intrare.png iesire.png --pe-cladire 330,115,1590,790 --auto
    python Tools/img/potoleste_zona.py zi.png zi_potolita.png --decupaj 229,92,1691,914 --sigma 0.45 --saturatie 0.9
    python Tools/img/potoleste_zona.py noapte.png noapte_rece.png --decupaj 229,92,1691,914 --sigma 0.45 --noapte

Coordonatele sunt în pixeli pe imaginea adusă la 1920×1080, oricât de mare ar fi sursa.

- --decupaj x0,y0,x1,y1   fereastra păstrată (se aduce la --marime; ține-o 16:9, altfel imaginea se turtește);
- --pe-cladire x0,y0,x1,y1  cutia clădirii: unealta alege singură fereastra 16:9 în care clădirea umple --umple din
                          înălțime (0,82; în Baum 0,81–0,96), cu --pamant din înălțime rămas sub ea (0,15) și o
                          scrie, ca aceeași fereastră să se dea apoi nopții cu --decupaj;
- --sigma S               estomparea măruntă, în pixeli la 1080 (0 = fără; 0,4 a fost destul la hanul din 19 decembrie);
- --saturatie K           saturația înmulțită cu K (1 = neschimbată; 0,9 la același han);
- --auto                  caută singură cea mai mică potolire (sigma și saturație) cu care imaginea intră în intervalele
                          Baumului, cu puțin loc: claritate la mijloc cel mult --tinta-claritate (330), culoare cel
                          mult --tinta-culoare (56), foarte saturați cel mult 37%; o imagine prea luminoasă e adusă
                          la 0,45, iar roșul trecut de 1,5% e împins spre brun;
- --luminozitate L        o imagine de zi mai luminoasă decât L e întunecată până la L (Baum: cel mult 0,46);
- --fara-rosu             nuanțele roșii (sub 21°) sunt împinse spre brun-portocaliu: paleta Baumului n-are roșu;
- --ascute K              ridică detaliul mărunt (mască de neclaritate, rază 1 px, tărie K; 0,5 e puțin): pentru o
                          imagine mai moale decât perechea ei din Baum;
- --jos 0.84:1,0.92:2.5   benzile de estompare de jos (de la ce parte din înălțime : câți pixeli), una peste alta,
                          cu --tranzitie (0,06) între ele; „--jos -” le scoate;
- --noapte                imagine de noapte: luminile calde se sting (--stinge 1; 0 = rămân, pentru hanul luminat),
                          apoi imaginea e răcită până la --rb (roșu față de albastru, 0,56) și întunecată până la
                          --lumina (0,15): cifrele fierăriei din Actul 1;
- --marime LxÎ            mărimea de ieșire (1920x1080).

La sfârșit scrie cifrele imaginii față de Baum (Tools/img/masoara_baum.py). Nu schimbă sursa.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import masoara_baum as mb  # noqa: E402

Image.MAX_IMAGE_PIXELS = None
GRI = np.float32([0.299, 0.587, 0.114])


def fereastra_pe_cladire(cutie, umple=0.82, pamant=0.15):
    """The 16:9 window (on the 1920x1080 frame) in which the building's box fills `umple` of the height."""
    bx0, by0, bx1, by1 = cutie
    h = (by1 - by0) / umple
    w = h * 16 / 9
    if w > 1920:                       # the building is too wide to be brought that close
        w, h = 1920.0, 1080.0
    y1 = min(1080.0, by1 + pamant * h)
    y0 = max(0.0, y1 - h)
    y1 = y0 + h
    cx = (bx0 + bx1) / 2
    x0 = min(max(0.0, cx - w / 2), 1920 - w)
    return x0, y0, x0 + w, y1


def taie(rgb, fereastra, marime):
    """Crop the window (given on the 1920x1080 frame) from the source at its own resolution and bring it to size."""
    H, W = rgb.shape[:2]
    x0, y0, x1, y1 = fereastra
    a, b, c, d = round(x0 / 1920 * W), round(y0 / 1080 * H), round(x1 / 1920 * W), round(y1 / 1080 * H)
    cut = rgb[b:d, a:c]
    if (cut.shape[1], cut.shape[0]) == tuple(marime):
        return cut
    # Lanczos, like sat_imagini.py, so the picture measured here is the one the game will show
    canale = [np.asarray(Image.fromarray(np.ascontiguousarray(cut[..., k]), 'F').resize(marime, Image.LANCZOS))
              for k in range(3)]
    return np.clip(np.stack(canale, -1), 0, 1).astype(np.float32)


def potoleste(rgb, sigma, sat):
    out = cv2.GaussianBlur(rgb, (0, 0), sigma) if sigma > 0.01 else rgb
    g = (out @ GRI)[..., None]
    return np.clip(g + (out - g) * sat, 0, 1)


def la_lumina(rgb, cel_mult):
    """Darken a day picture down to a luminosity (the mean of the brightest channel)."""
    acum = float(rgb.max(-1).mean())
    return rgb * (cel_mult / acum) if acum > cel_mult else rgb


def fara_rosu(rgb, prag=21.0, cat=0.15):
    """Push the red hues (below `prag` degrees) towards orange-brown, keeping saturation and value."""
    hsv = cv2.cvtColor(np.clip(rgb, 0, 1).astype(np.float32), cv2.COLOR_RGB2HSV)
    h = hsv[..., 0]
    h = np.where(h > 300, h - 360, h)                       # the reds just below 0 degrees
    hsv[..., 0] = np.where(h < prag, prag - (prag - h) * cat, h) % 360
    return cv2.cvtColor(hsv, cv2.COLOR_HSV2RGB)


def ascute(rgb, tarie, raza=1.0):
    return np.clip(rgb + (rgb - cv2.GaussianBlur(rgb, (0, 0), raza)) * tarie, 0, 1)


def jos_estompat(rgb, benzi, tranzitie):
    H = rgb.shape[0]
    y = (np.arange(H, dtype=np.float32) + 0.5) / H
    k = H / 1080.0
    for de, blur in benzi:
        m = np.clip((y - de) / tranzitie, 0, 1)[:, None, None]
        rgb = rgb + (cv2.GaussianBlur(rgb, (0, 0), blur * k) - rgb) * m
    return rgb


def stinge(rgb, tarie):
    """Warm pixels (lit window, lantern, fire) take the cold tone of the night, at their own luminance."""
    lum = rgb @ GRI
    cald = np.clip((rgb[..., 0] - rgb[..., 2]) * 4.0, 0, 1)[..., None] * tarie
    rece = lum[..., None] * np.float32([0.62, 0.7, 0.95]) * 0.8
    return rgb * (1 - cald) + rece * cald


def raceste(rgb, lumina, rb):
    r, b = float(rgb[..., 0].mean()), float(rgb[..., 2].mean())
    k = rb * b / max(r, 1e-6)
    rgb = rgb * np.float32([k ** 0.5, 1.0, 1 / k ** 0.5])
    return np.clip(rgb * (lumina / max(float(rgb.max(-1).mean()), 1e-6)), 0, 1)


def cauta(rgb, benzi, tranzitie, tinta_claritate, tinta_culoare, tinta_saturati=37.0):
    """The least calming that brings the picture inside Baum's ranges: first the fine detail, then the colour."""
    sigma = 0.0
    while sigma < 2.01:
        m = mb.masoara(jos_estompat(potoleste(rgb, sigma, 1.0), benzi, tranzitie), 'zona')
        if m['claritate'] <= tinta_claritate:
            break
        sigma += 0.05
    sat = 1.0
    while sat > 0.5:
        m = mb.masoara(jos_estompat(potoleste(rgb, sigma, sat), benzi, tranzitie), 'zona')
        if m['culoare'] <= tinta_culoare and m['saturati'] <= tinta_saturati:
            break
        sat -= 0.02
    return round(sigma, 2), round(sat, 2)


def main():
    ap = argparse.ArgumentParser(description='Potolește o zonă până în intervalele Baumului.')
    ap.add_argument('intrare')
    ap.add_argument('iesire')
    ap.add_argument('--decupaj')
    ap.add_argument('--pe-cladire', dest='pe_cladire')
    ap.add_argument('--umple', type=float, default=0.82)
    ap.add_argument('--pamant', type=float, default=0.15)
    ap.add_argument('--sigma', type=float, default=0.0)
    ap.add_argument('--saturatie', type=float, default=1.0)
    ap.add_argument('--auto', action='store_true')
    ap.add_argument('--tinta-claritate', type=float, default=330.0)
    ap.add_argument('--tinta-culoare', type=float, default=56.0)
    ap.add_argument('--luminozitate', type=float)
    ap.add_argument('--fara-rosu', dest='fara_rosu', action='store_true')
    ap.add_argument('--ascute', type=float, default=0.0)
    ap.add_argument('--jos', default='0.84:1,0.92:2.5')
    ap.add_argument('--tranzitie', type=float, default=0.06)
    ap.add_argument('--noapte', action='store_true')
    ap.add_argument('--stinge', type=float, default=1.0)
    ap.add_argument('--lumina', type=float, default=0.15)
    ap.add_argument('--rb', type=float, default=0.56)
    ap.add_argument('--marime', default='1920x1080')
    a = ap.parse_args()

    marime = tuple(int(v) for v in a.marime.lower().split('x'))
    rgb = np.asarray(Image.open(a.intrare).convert('RGB'), np.float32) / 255
    fereastra = (0.0, 0.0, 1920.0, 1080.0)
    if a.pe_cladire:
        fereastra = fereastra_pe_cladire([float(v) for v in a.pe_cladire.split(',')], a.umple, a.pamant)
        print('fereastra (pentru --decupaj, la noapte): ' + ','.join(f'{v:.0f}' for v in fereastra))
    elif a.decupaj:
        fereastra = tuple(float(v) for v in a.decupaj.split(','))
    raport = (fereastra[2] - fereastra[0]) / max(1e-6, fereastra[3] - fereastra[1])
    if abs(raport - 16 / 9) > 0.02:
        print(f'atenție: fereastra are {raport:.3f}, nu 16:9 (1,778): imaginea se turtește')
    rgb = taie(rgb, fereastra, marime)
    benzi = [] if a.jos.strip() in ('-', '') else [tuple(float(v) for v in b.split(':')) for b in a.jos.split(',')]

    if a.noapte:
        out = potoleste(rgb, a.sigma, 1.0)                 # at night only the fine blur asked for
        out = raceste(stinge(out, a.stinge) if a.stinge > 0 else out, a.lumina, a.rb)
        out = jos_estompat(out, benzi, a.tranzitie)
        tip = 'noapte' if a.stinge > 0 else 'noapte_luminata'
        print(f'noapte: sigma {a.sigma}, lumini stinse ×{a.stinge}, lumina {a.lumina}, roșu/albastru {a.rb}')
    else:
        lum = a.luminozitate or (0.45 if a.auto else None)
        if lum:
            rgb = la_lumina(rgb, lum)
        if a.ascute > 0:
            rgb = ascute(rgb, a.ascute)
        sigma, sat = (cauta(rgb, benzi, a.tranzitie, a.tinta_claritate, a.tinta_culoare) if a.auto
                      else (a.sigma, a.saturatie))
        out = potoleste(rgb, sigma, sat)
        rosu = a.fara_rosu or (a.auto and mb.masoara(out, 'zona')['rosu'] > 1.5)
        if rosu:
            out = fara_rosu(out)
        out = jos_estompat(out, benzi, a.tranzitie)
        tip = 'zona'
        print(f'zi: sigma {sigma}, saturație ×{sat}' + (' (căutate)' if a.auto else '')
              + (f', luminozitate cel mult {lum}' if lum else '') + (', roșul împins spre brun' if rosu else '')
              + (f', ascuțit ×{a.ascute}' if a.ascute > 0 else ''))
    Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8)).save(a.iesire)
    mb.arata(a.iesire, mb.masoara(a.iesire, tip), tip)       # the saved file, as the game will read it


if __name__ == '__main__':
    main()
