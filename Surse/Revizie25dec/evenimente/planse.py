"""The two sheets that show the event pictures (nothing here goes into the game; they are written in planse/).

    python Surse/Revizie25dec/evenimente/planse.py

  runda2.png          all the strips, those of the first round and the new ones, in one grid, with their titles
  runda2_in_panou.png three of them in the event panel, over a real capture of the game, one screen pixel for one pixel:
                      the window, the ornament, the parchment options, the small faces and the letters are the game's
                      own, laid as PanouEveniment.cs lays them; the strip (580 x 272) on top, where this sheet proposes it
                      (see panou)

The bands and the words are drawn by ../butoane/machete.py, which has proved its drawing against real captures.
Needs numpy, Pillow, OpenCV and Windows' Georgia.
"""
import os
import sys

sys.dont_write_bytecode = True

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(AICI)))
sys.path.insert(0, os.path.join(os.path.dirname(AICI), 'butoane'))
import machete as mc  # noqa: E402

FONTURI = os.path.join(ROOT, 'Assets', 'Fonts')
CINZEL = os.path.join(FONTURI, 'Cinzel', 'Cinzel.ttf')
ALEGREYA = os.path.join(FONTURI, 'Alegreya', 'Alegreya.ttf')
GEORGIA_I = 'C:/Windows/Fonts/georgiai.ttf'
INTERFATA = os.path.join(ROOT, 'Assets', 'Art', 'Interfata')
CAPTURI = os.path.join(ROOT, '_teste', 'revizie', 'cap_dupa')
OUT = os.path.join(AICI, 'planse')
AURIU, CREM = (255, 214, 128), (242, 230, 204)

GRUPE = [
    ('Dinainte', [('lupi', 'O haită de lupi'), ('mistret', 'Un mistreț în drum'), ('calator', 'Un călător'), ('caruta', 'O căruță răsturnată'),
                  ('bariera_pod_piatra', 'Garnizoana de la pod'), ('pod_liber', 'Podul, după garnizoană')]),
    ('Întâmplările noi de pe drum', [('capcane', 'Fier în frunze'), ('fag_cazut', 'Fagul căzut'), ('apa_rea', 'Apa de după cot'), ('vanatori', 'Fum printre copaci'),
                                     ('foc_miriste', 'Foc în miriște'), ('intorsi', 'Cei care se întorc'), ('talpi', 'Tălpile lui Finn'), ('merinde_ude', 'Merinde ude'),
                                     ('ceata_deasa', 'Ceață deasă'), ('rupere_nori', 'Rupere de nori'), ('apus', 'Se lasă seara')]),
    ('Locurile de pe drum', [('loc_copac', 'Copacul mare'), ('loc_pod_ars', 'Podul ars'), ('loc_stana', 'Stâna de sub poartă'), ('loc_poarta_piatra', 'Poarta de piatră'),
                             ('loc_muchie', 'Muchia dealului'), ('loc_castel', 'Castelul de pe stâncă')]),
]

# the options: the words, the price at the right end, the one who does it (the texts are those of c2 and c3, in _teste/revizie/runda2)
PANOURI = [
    ('intorsi', 'Cei care se întorc',
     'Pe marginea drumului stau doi bătrâni, lângă o targă de crengi încărcată cu boccele. El își ține genunchiul cu amândouă mâinile. „Ne întoarcem acasă”, zice ea. '
     '„Am auzit că la Baum nu mai sunt orci. Dar mai avem o bucată bună, iar el nu mai poate trage.”',
     [('(Le ducem noi targa până acasă.)', '−2 ore', None), ('(Le lăsăm merinde.)', '−2 rații', None), ('(Elian îi leagă bătrânului genunchiul.)', '−1 oră', 'Elian'),
      ('(Bram le drege targa.)', '−o jumătate de oră', 'Bram')]),
    ('vanatori', 'Fum printre copaci',
     'Miroase a fum și a carne friptă. La o aruncătură de băț de potecă, doi orci stau la un foc mic: vânători, cu doi iepuri atârnați de o cracă. Încă nu ne-au văzut.',
     [('(Îi atacăm.)', 'luptă', None), ('(Îi ocolim pe departe.)', '−3 ore', None), ('(Finn le ia merindele pe la spate.)', '−3 viață', 'Finn'),
      ('(Roderick ne trece pe sub vânt.)', '−1 oră', 'Roderick')]),
    ('loc_stana', 'Stâna de sub poartă',
     'Sub Poarta de piatră e o stână: un țarc de nuiele plin de oi și o colibă cu ușa proptită pe dinafară. Data trecută, țarcul era gol. Doi câini mari ne latră de la gard. '
     'Pe prag stă o doniță cu lapte, acoperită cu un ștergar.',
     [('(Luăm lapte de pe prag și lăsăm plata.)', '−2 monede', None), ('(Rămânem la noapte sub stână.)', 'restul zilei', None), ('(Mergem mai departe.)', '', None)]),
]


def foaie():
    """the grid: four on a row, 640 x 300 each"""
    W, H, D, col = 640, 300, 16, 4
    f_grup, f_titlu, f_id = ImageFont.truetype(CINZEL, 34), ImageFont.truetype(CINZEL, 25), ImageFont.truetype(mc.NOTE, 15)
    pas = H + 50
    inalt = sum(74 + pas * -(-len(l) // col) for _, l in GRUPE) + D
    s = Image.new('RGB', (col * W + (col + 1) * D, inalt), (22, 21, 20))
    d = ImageDraw.Draw(s)
    y = 0
    for grup, lista in GRUPE:
        d.text((D, y + 46), grup, font=f_grup, fill=AURIU, anchor='ls')
        y += 66
        for i, (nume, titlu) in enumerate(lista):
            x0, y0 = D + (i % col) * (W + D), y + (i // col) * pas
            s.paste(Image.open(os.path.join(AICI, nume + '.png')).convert('RGB').resize((W, H), Image.LANCZOS), (x0, y0))
            d.text((x0 + 4, y0 + H + 27), titlu, font=f_titlu, fill=CREM, anchor='ls')
            d.text((x0 + W - 4, y0 + H + 25), nume, font=f_id, fill=(150, 146, 138), anchor='rs')
        y += pas * -(-len(lista) // col) + 8
    s = s.crop((0, 0, s.width, y))
    s.save(os.path.join(OUT, 'runda2.png'))
    return s.size


def fereastra(panza, x, y, w, h, mult=1.3, b=46):
    """the game's window (Fereastra.png) as a sliced image, b = its border"""
    a = np.asarray(Image.open(os.path.join(mc.PANOU, 'Fereastra.png')).convert('RGBA')).astype(np.float32) / 255
    pm = np.dstack([a[:, :, :3] * a[:, :, 3:4], a[:, :, 3:4]])
    H, W = pm.shape[:2]
    c, w4, h4 = int(round(b / mult * mc.K)), int(round(w * mc.K)), int(round(h * mc.K))
    sx, sy, dx, dy = (0, b, W - b, W), (0, b, H - b, H), (0, c, w4 - c, w4), (0, c, h4 - c, h4)
    out = np.zeros((h4, w4, 4), np.float32)
    for i in range(3):
        for j in range(3):
            out[dy[i]:dy[i + 1], dx[j]:dx[j + 1]] = cv2.resize(pm[sy[i]:sy[i + 1], sx[j]:sx[j + 1]], (dx[j + 1] - dx[j], dy[i + 1] - dy[i]), interpolation=cv2.INTER_LINEAR)
    panza.pune(out, x, y)


def imagine(panza, im, x, y, w, h, alfa=1.0):
    a = np.asarray(im.convert('RGBA').resize((int(w * mc.K), int(h * mc.K)), Image.LANCZOS)).astype(np.float32) / 255
    panza.pune(np.dstack([a[:, :, :3] * a[:, :, 3:4], a[:, :, 3:4]]), x, y, alfa=alfa)


def randuri(text, marime, latime):
    """the words on lines as TextMeshPro breaks them"""
    f = ImageFont.truetype(ALEGREYA, int(marime * 8))
    linii = ['']
    for cuv in text.split(' '):
        t = (linii[-1] + ' ' + cuv).strip()
        if f.getlength(t) / 8 > latime:
            linii.append(cuv)
        else:
            linii[-1] = t
    return linii


def scrie_italic(panza, text, x, baza, marime, culoare, inclinat=0.35):
    """TextMeshPro's slanted letters (italicStyle 35), Alegreya; baza = the line's baseline"""
    k = mc.K
    f = ImageFont.truetype(ALEGREYA, int(round(marime * k)))
    w, sus, jos = int(f.getlength(text)) + 40 * k, 26 * k, 12 * k
    m = Image.new('L', (w, sus + jos), 0)
    ImageDraw.Draw(m).text((12 * k, sus), text, font=f, fill=255, anchor='ls')
    m = cv2.warpAffine(np.asarray(m), np.float32([[1, -inclinat, inclinat * sus], [0, 1, 0]]), (w, sus + jos), flags=cv2.INTER_CUBIC).astype(np.float32) / 255
    c = np.float32(culoare) / 255
    panza.pune(np.dstack([m * c[0], m * c[1], m * c[2], m]), x - 12, baza - 26)


def fata(panza, cine, cx, cy, d=34):
    """a companion's small face, as Medalion.cs makes it: cut round, on a clear sky, in the bronze frame that stands 8% out"""
    n = d * mc.K
    f, disc = Image.open(os.path.join(INTERFATA, 'Fete', cine + '.png')).convert('RGBA').resize((n, n), Image.LANCZOS), Image.new('L', (n, n), 0)
    ImageDraw.Draw(disc).ellipse((0, 0, n - 1, n - 1), fill=255)
    rotund = Image.open(os.path.join(INTERFATA, 'Cer', 'Senin.png')).convert('RGB').resize((n, n), Image.LANCZOS)
    rotund.paste(f, (0, 0), f)
    rotund.putalpha(disc)
    imagine(panza, rotund, cx - d / 2, cy - d / 2, d, d)
    imagine(panza, Image.open(os.path.join(mc.PANOU, 'Medalion.png')), cx - d * 0.58, cy - d * 0.58, d * 1.16, d * 1.16)


def optiune(panza, x, y, w, text, pret, cine, fete, sub=False, h=52):
    """an option: its words from the left, the one who does it before them, the price at the right end"""
    mc.banda(panza, 'BandaAlegere', x, y, w, h, mc.MULT, sub=sub)
    stanga, dreapta = 88 if fete else 54, 50
    if cine:
        fata(panza, cine, x + 62, y + h / 2 - 1)
    if pret:
        lat = mc.latime_text([(pret, 1.0)], 16.5, GEORGIA_I) + 2
        mc.scrie(panza, pret, x + w - dreapta - lat, y + h / 2 - 1, 16.5, (115, 20, 8), font=GEORGIA_I, stanga=True)
        dreapta += lat + 14
    mc.scrie(panza, text, x + stanga, y + h / 2, 21, mc.CERNEALA, loc=w - stanga - dreapta, minim=15, stanga=True)


def panou(panza, x, nume, titlu, text, optiuni, mijloc=540, sub=None):
    """the event's panel, 640 wide, as PanouEveniment.cs makes it, y counted from its top. Three things are proposed here, against
    the code of 24 December: the strip stands 30 from the window's edges (there 20: it runs over the window's cut corners), its
    gold line is square, as the strip is (there rounded: the strip's corners stick out of it), and the panel's middle is the
    screen's (there 40 higher: the tallest one, 780, lies over the corner of the clock)"""
    w, ims, img = 640, 30, 272
    linii = randuri(text, 21, w - 80)
    h_text = len(linii) * 21 * 1.361 + 6
    sus = ims + img + 14
    h = sus + 44 + 30 + h_text + 18 + 58 * len(optiuni) + 20
    y0 = mijloc - h / 2
    vechi = panza.l[312:692, x:x + 640]                 # the capture's own panel, put out: the window lets a hair of it through
    vechi[:, 14:-14] = mc.lin(np.float64([14, 20, 26]) / 255)
    fereastra(panza, x, y0, w, h)
    banda = Image.open(os.path.join(AICI, nume + '.png')).convert('RGB')
    imagine(panza, Image.new('RGB', (8, 8), (199, 153, 77)), x + ims - 2, y0 + ims - 2, w - 2 * ims + 4, img + 4)
    imagine(panza, banda, x + ims, y0 + ims, w - 2 * ims, img)
    y = y0 + sus
    mc.scrie(panza, titlu, x + w / 2, y + 19, 27, AURIU, font=CINZEL, umbra=True)
    y += 44
    orn = Image.open(os.path.join(mc.PANOU, 'Ornament.png'))
    k = min(160 / orn.width, 26 / orn.height)
    imagine(panza, orn, x + w / 2 - orn.width * k / 2, y + 13 - orn.height * k / 2, orn.width * k, orn.height * k)
    y += 30
    for i, l in enumerate(linii):
        scrie_italic(panza, l, x + 40, y + 21 * 1.016 + i * 21 * 1.361, 21, CREM)
    y += h_text + 18
    for i, (cuvinte, pret, cine) in enumerate(optiuni):
        optiune(panza, x + 30, y + 58 * i, w - 60, cuvinte, pret, cine, any(o[2] for o in optiuni), sub=sub == i)
    return y0, h


def in_panou():
    """a whole screen, and two halves of screens under it"""
    mc.P.update(mc.piese(mc.PANOU))
    cap = os.path.join(CAPTURI, '03_sfarsit_t5_eveniment.png')
    ecran = mc.Panza.din(cap)
    print('panoul:', PANOURI[0][0], [round(v) for v in panou(ecran, 640, *PANOURI[0], sub=0)])
    parti = []
    for p in PANOURI[1:]:
        e = mc.Panza.din(cap)
        print('panoul:', p[0], [round(v) for v in panou(e, 640, *p)])
        parti.append(e.imagine().crop((482, 150, 1438, 1050)))
    s = Image.new('RGB', (1920, 1080 + 8 + 900), (0, 0, 0))
    s.paste(ecran.imagine(), (0, 0))
    s.paste(parti[0], (0, 1088))
    s.paste(parti[1], (964, 1088))
    s.save(os.path.join(OUT, 'runda2_in_panou.png'))
    return s.size


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    print('runda2.png', foaie())
    print('runda2_in_panou.png', in_panou())
