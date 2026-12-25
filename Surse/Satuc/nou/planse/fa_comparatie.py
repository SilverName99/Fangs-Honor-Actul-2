"""După ce sătucul refăcut e în joc: fiecare loc al lui, la cele patru momente ale zilei, lângă perechea lui din Baum și lângă
cum era înainte, cu lumina și culoarea fiecăruia. Se rulează din rădăcina proiectului; scrie câte o planșă pe loc.

    python Surse/Satuc/nou/planse/fa_comparatie.py <dosarul planșelor>
    ... --noi "_teste/revizie/cap_dupa/10_vizual_{loc}_{moment}.png"     capturile noi (așa le numește VizualTest.Vederi)
    ... --loc han,tarc                                                   doar câteva locuri
    ... --una planșa.jpg [--titlu "..."]                                 și toate pe o singură planșă, ziua și noaptea

Înainte de integrare, în locul capturilor se pot da previzualizările lui fa_momente.py (--imagini <dosar>):
    --noi "<dosar>/{loc}_{moment}.png"

Momentele: 1dimineata (8:00), 2amiaza (13:00), 3seara (19:00), 4noapte (23:30). Baumul e luat din capturile noi, dacă
sunt și ale lui, altfel din _teste/revizie/cap (turul de capturi din 24 decembrie, ca și sătucul de dinainte).
Se măsoară doar mijlocul ecranului, fără butoanele jocului. Un loc e bun când lumina lui e la cel mult 0,06 de a perechii
sau între a celui mai întunecat și a celui mai luminos loc de afară al Baumului, la aceeași oră (cu 0,02 în plus).
"""
import argparse
import os

import numpy as np
from PIL import Image, ImageDraw, ImageFont

PERECHI = [('satuc', 'harta', 'Harta | satul Baum'), ('han', 'taverna', 'Hanul | taverna'),
           ('han_sala', 'taverna_parter', 'Sala hanului | sala tavernei'), ('posta', 'casa_finn', 'Casa mesagerilor | casa lui Finn'),
           ('grajduri', 'fierar', 'Grajdurile | fierăria'), ('tarc', 'campuri', 'Țarcul | câmpurile'),
           ('conac', 'casa', 'Curtea boierului | casa lui Vale')]
MOMENTE = [('1dimineata', '8:00'), ('2amiaza', '13:00'), ('3seara', '19:00'), ('4noapte', '23:30')]
AFARA = ['taverna', 'casa', 'casa_finn', 'fierar', 'campuri', 'piata', 'biserica', 'poarta', 'moara', 'padure', 'marginea', 'iesirea',
         'contrabandist', 'cimitir', 'coliba', 'antrenament']
VECHI = '_teste/revizie/cap/sat_{loc}_{moment}.jpg'
L, H = 640, 360


def deschide(*cai):
    for c in cai:
        if os.path.exists(c):
            return Image.open(c).convert('RGB').resize((1920, 1080), Image.LANCZOS)
    return None


def cifre(im):
    a = np.asarray(im, np.float32)[160:900, 60:1860].reshape(-1, 3) / 255
    lum = float((a @ np.array([.299, .587, .114], np.float32)).mean())
    r, _, b = a.mean(0)
    mx, mn = a.max(1), a.min(1)
    return lum, float(r / max(b, 1e-3)), float(np.where(mx > 0, (mx - mn) / np.maximum(mx, 1e-3), 0).mean())


def pe_toate(iesire, titlu, noi):
    """One sheet: every place at 13:00 and at 23:30, each time the new one, its pair in Baum, the old one."""
    lat, inalt = 430, 242
    f, g = ImageFont.truetype('segoeui.ttf', 20), ImageFont.truetype('segoeuib.ttf', 26)
    T = Image.new('RGB', (6 * (lat + 8) + 40, 92 + len(PERECHI) * (inalt + 34)), (24, 24, 26))
    d = ImageDraw.Draw(T)
    d.text((14, 8), titlu, font=g, fill=(245, 245, 245))
    for j, cap in enumerate(('acum, la 13:00', 'perechea din Baum', 'cum era', 'acum, la 23:30', 'perechea din Baum', 'cum era')):
        d.text((14 + j * (lat + 8) + (24 if j > 2 else 0), 56), cap, font=f, fill=(245, 205, 120) if j % 3 == 0 else (190, 190, 190))
    for i, (loc, baum, nume) in enumerate(PERECHI):
        y = 88 + i * (inalt + 34)
        for k, m in enumerate(('2amiaza', '4noapte')):
            for j, im in enumerate((deschide(noi.format(loc=loc, moment=m)),
                                    deschide(noi.format(loc=baum, moment=m), VECHI.format(loc=baum, moment=m)),
                                    deschide(VECHI.format(loc=loc, moment=m)))):
                x = 10 + (3 * k + j) * (lat + 8) + 24 * k
                if im is not None:
                    T.paste(im.resize((lat, inalt), Image.LANCZOS), (x, y))
                else:
                    d.text((x + 10, y + 10), 'nu exista', font=f, fill=(130, 130, 130))
        d.text((14, y + inalt + 3), nume, font=f, fill=(225, 225, 225))
    T.save(iesire, quality=90)
    print(iesire, T.size)


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('dosar')
    ap.add_argument('--noi', default='_teste/revizie/cap_dupa/10_vizual_{loc}_{moment}.png')
    ap.add_argument('--loc', default='')
    ap.add_argument('--una', default='')
    ap.add_argument('--titlu', default='Sătucul refăcut, lângă Baum și lângă cum era')
    a = ap.parse_args()
    os.makedirs(a.dosar, exist_ok=True)
    f = ImageFont.truetype('segoeui.ttf', 18)
    doar = [x for x in a.loc.split(',') if x]
    if a.una:
        pe_toate(a.una, a.titlu, a.noi)
    baumul = {}
    for m, ora in MOMENTE:
        v = [cifre(im)[0] for im in (deschide(VECHI.format(loc=x, moment=m)) for x in AFARA) if im is not None]
        baumul[m] = (min(v), max(v)) if v else (0, 0)
        print(f'Baumul la {ora}: lumina între {baumul[m][0]:.2f} și {baumul[m][1]:.2f} ({len(v)} locuri de afară)')
    for loc, baum, titlu in PERECHI:
        if doar and loc not in doar:
            continue
        T = Image.new('RGB', (3 * (L + 10) + 10, 40 + len(MOMENTE) * (H + 34)), (24, 24, 26))
        d = ImageDraw.Draw(T)
        d.text((14, 8), titlu + ' (Baum) | înainte', font=f, fill=(240, 240, 240))
        print(titlu)
        for i, (m, ora) in enumerate(MOMENTE):
            y, masurat = 40 + i * (H + 34), []
            for j, im in enumerate((deschide(a.noi.format(loc=loc, moment=m)),
                                    deschide(a.noi.format(loc=baum, moment=m), VECHI.format(loc=baum, moment=m)),
                                    deschide(VECHI.format(loc=loc, moment=m)))):
                x = 10 + j * (L + 10)
                if im is None:
                    masurat.append(None)
                    d.text((x + 8, y + 8), 'fără captură', font=f, fill=(150, 150, 150))
                    continue
                masurat.append(cifre(im))
                T.paste(im.resize((L, H), Image.LANCZOS), (x, y))
                d.text((x + 4, y + H + 5), '%s   lumina %.2f   roșu/albastru %.2f   saturația %.2f' % ((ora,) + masurat[-1]), font=f, fill=(205, 205, 205))
            if masurat[0] and masurat[1]:
                dif = masurat[0][0] - masurat[1][0]
                print(f'  {ora:>5}  lumina {masurat[0][0]:.2f}, a perechii {masurat[1][0]:.2f}'
                      f'  roșu/albastru {masurat[0][1]:.2f}, a perechii {masurat[1][1]:.2f}  '
                      + ('bine' if abs(dif) <= 0.06 or baumul[m][0] - 0.02 <= masurat[0][0] <= baumul[m][1] + 0.02 else 'DE PRIVIT'))
        cale = os.path.join(a.dosar, f'satuc_{loc}_fata_de_baum.jpg')
        T.save(cale, quality=90)
        print('  ->', cale)


if __name__ == '__main__':
    main()
