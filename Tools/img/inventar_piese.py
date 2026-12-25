"""The pieces of the inventory and of the shop as the author chose them (idea D, "Grupul în picioare"), made ready for the game:
Surse/Interfata/inventar_idei/D/piese/ -> Assets/Resources/Inventar/ (loaded by name: Assets/Scripts/Sat/Tava.cs).

    python Tools/img/inventar_piese.py [<folder> [<spec> [<margins>]]]
        (from the project's root; default: Assets/Resources/Inventar, Surse/Interfata/inventar.txt and
        Assets/Resources/Inventar/vazut.txt, what is seen of each picture inside its margins)

Then, in Unity: InterfataBuilder.Build with Surse/Interfata/inventar.txt, written here too: the import, the borders of the
sliced ones, and by how much each soft shape reaches over the picture it belongs to (as its border; Tava.Contur reads it).

What it changes on the way. The design was drawn with sRGB blending, the game blends in linear space, where the same soft
light comes out wide and strong and the same shadow weak. So the alpha of every translucent piece goes through a curve,
measured on the thirteen sheets: for each pixel, the alpha that gives in linear space the colour the design has there
(CURBE; the opacities that go with them are in Tava.cs). The pictures with a hard edge are copied as they are.

New things need nothing by hand: every picture of Assets/Resources/Echipament, Assets/Resources/Merinde and
Assets/Art/Interfata/Iteme gets its shadow (umbra_<name>) and its light (lumina_<name>), every seller's portrait its
outline (contur_<name>); a new thing of the story, a row in povestea(). A thing without them is still shown, on a plain soft
patch. The same command imports the gear's own pictures too (each one's weapon: Tools/img/arme_inventar.py), and the story's
(Tools/img/obiecte_poveste.py).
"""
import glob
import json
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = 'Surse/Interfata/inventar_idei/D/'
OUT = sys.argv[1].rstrip('/\\') if len(sys.argv) > 1 else 'Assets/Resources/Inventar'
SPEC = sys.argv[2] if len(sys.argv) > 2 else 'Surse/Interfata/inventar.txt'
VAZUT = sys.argv[3] if len(sys.argv) > 3 else 'Assets/Resources/Inventar/vazut.txt'
S = 2   # the design is drawn at twice the size it has on the screen

# the alpha in linear space for the design's 0, 1/8, ... 1 of the largest it has (the second number, when it is not 1),
# and what the whole is multiplied by, for the pieces with a single use
CURBE = {
    'pata_lumina': ([0, .069, .153, .254, .370, .503, .652, .817, 1], 1, 1),
    'pata_umbra': ([0, .203, .383, .539, .673, .786, .877, .948, 1], 1, 1),
    'umbra': ([0, .190, .360, .511, .644, .759, .856, .936, 1], 1, 1),
    'umbra_margine': ([0, .161, .312, .453, .583, .703, .812, .911, 1], 1, 1),
    'contur_sta': ([0, .054, .127, .219, .332, .465, .621, .799, 1], 1, 1),
    'contur_ales': ([0, .085, .180, .286, .402, .531, .673, .829, 1], 1, 1),
    'lumina': ([0, .060, .135, .227, .338, .468, .621, .798, 1], 1, 1),
    'lumina_margine': ([0, .045, .109, .195, .303, .436, .596, .783, 1], 1, 1),
    'inel': ([0, .066, .146, .242, .355, .486, .636, .807, 1], 1, .686),
    'despartitor': ([0, .064, .143, .236, .348, .478, .629, .802, 1], .55, .360),
    'voal': ([0, .163, .317, .463, .598, .721, .829, .923, 1], .51, .734),
    'umbra_tava': ([0, .169, .322, .462, .589, .705, .811, .909, 1], .46, .663),
    'loc_gol': ([0, .10, .207, .37, .54, .705, .80, .90, 1], 1, 1),
    'raft': ([0, .254, .459, .621, .747, .841, .911, .962, 1], 1, 1),
}

NUME = {'steag': 'semn', 'umbra_steag': 'umbra_semn', 'semn_nu': 'nu_se_poate',
        'umbra_SteagulGarnizoanei': 'umbra_Steag', 'lumina_SteagulGarnizoanei': 'lumina_Steag'}
FARA = ('negru', 'pata')


def curba(a, care):
    """an alpha (0..1) through its curve"""
    y, mare, cat = CURBE[care]
    return np.interp(np.asarray(a, np.float32) / mare, np.linspace(0, 1, 9), y) * cat


def care(nume):
    """which curve a piece of the design goes through (None: copied as it is)"""
    if nume in CURBE:
        return nume
    if nume.startswith('contur_odihna'):
        return 'contur_sta'
    if nume.startswith('contur_'):
        return 'contur_ales'
    if nume.startswith('lumina_'):
        return 'lumina'
    if nume.startswith('umbra_'):
        return 'umbra'
    return 'loc_gol' if nume == 'loc_mic_gol' else None


def scrie(nume, im, bordura=None):
    """bordura: left, bottom, right, top, in pixels of the file; or one number for all"""
    im.save(f'{OUT}/{nume}.png', optimize=True)
    FACUTE.add(nume.lower())
    if bordura is not None:
        BORDURI[nume] = bordura if isinstance(bordura, (list, tuple)) else [bordura] * 4


def alba(a, linie):
    """a white picture with this alpha, through the curve of its kind"""
    a = np.clip(curba(np.asarray(a, np.float32) / 255, linie) * 255 + .5, 0, 255).astype(np.uint8)
    return Image.merge('RGBA', [Image.new('L', (a.shape[1], a.shape[0]), 255)] * 3 + [Image.fromarray(a)])


def vazut(cale):
    """a picture cut to what is seen of it"""
    im = Image.open(cale).convert('RGBA')
    return im.crop(im.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox())


def in_cutie(im, w=None, h=None):
    k = min(x for x in (w and w * S / im.width, h and h * S / im.height) if x)
    return im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)


def silueta(im, raza, gros, linie, k=1.0):
    """the white blurred shape of a picture (at twice its size on the screen), as the design makes them: Tava.cs knows by how
    much each kind reaches over the picture"""
    m = round((raza * 3 + gros) * S)
    a = Image.new('L', (im.width + 2 * m, im.height + 2 * m))
    a.paste(im.getchannel('A'), (m, m))
    if gros:
        a = Image.fromarray(cv2.dilate(np.asarray(a), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * gros * S + 1,) * 2)))
    a = a.filter(ImageFilter.GaussianBlur(raza * S))
    return alba(a.resize((round(a.width / S * k), round(a.height / S * k)), Image.LANCZOS), linie), m / S * k


def ton(im, k, sat=1.0):
    a = np.asarray(im).astype(np.float32)
    g = a[..., :3].mean(-1, keepdims=True)
    return Image.fromarray(np.dstack([np.clip((g + (a[..., :3] - g) * sat) * k, 0, 255), a[..., 3]]).astype(np.uint8), 'RGBA')


def din_desen():
    """the design's own pieces"""
    for nume, d in json.load(open(D + 'piese/piese.json', encoding='utf-8'))['piese'].items():
        if 'in_joc' in d or nume in FARA:
            continue
        im = Image.open(D + 'piese/' + d['fisier'])
        linie = care(nume)
        if linie:
            im = im.convert('RGBA')
            a = np.asarray(im).copy()
            a[..., 3] = np.clip(curba(a[..., 3] / 255, linie) * 255 + .5, 0, 255).astype(np.uint8)
            im = Image.fromarray(a, 'RGBA')
        b = d.get('borduri')
        if 'margine_din_latime' in d:
            m = d['margine_din_latime']
            b = round(m * im.width / (1 + 2 * m), 2)
        scrie(NUME.get(nume, nume), im, b)
    # the soft patch, once for light and once for shadow
    n = 256
    yy, xx = np.mgrid[0:n, 0:n] + .5
    r = np.clip(1 - np.hypot(xx - n / 2, yy - n / 2) / (n / 2), 0, 1)
    for nume in ('pata_lumina', 'pata_umbra'):
        scrie(nume, alba(r * r * (3 - 2 * r) * 255, nume))
    # the large light behind somebody reaches the top of the place, which is dark: over dark ground the same light needs less
    # alpha in linear space, so it is weaker towards its top (measured over the village's map, for seven places of it)
    a = curba(r * r * (3 - 2 * r), 'pata_lumina') * np.interp((yy - n / 2) / (n / 2), [-.7, -.35, 0, .35], [.65, .74, .98, 1.06])
    a = Image.fromarray(np.clip(a / a.max() * 255 + .5, 0, 255).astype(np.uint8))
    scrie('lumina_mare', Image.merge('RGBA', [Image.new('L', (n, n), 255)] * 3 + [a]))


def rama():
    """the thin ring of a place under the mouse, or of a piece that fits (white, coloured by the game; sliced)"""
    n = 80
    im = Image.new('L', (n * 4, n * 4))
    ImageDraw.Draw(im).rounded_rectangle([0, 0, n * 4 - 1, n * 4 - 1], 10 * S * 4, outline=255, width=round(2.2 * S * 4))
    a = im.resize((n, n), Image.LANCZOS)
    scrie('loc_rama', Image.merge('RGBA', [Image.new('L', (n, n), 255)] * 3 + [a]), 26)


def folosinta():
    """what a thing is for, on a small dark disc: a fork and a knife, two crossed swords, a coin"""
    n, k = 64, 4   # (drawn four times larger)
    m = n * k
    linii = {
        'merinde': [(-.36, -.72, -.36, .1, .085), (-.58, .16, -.14, .16, .085), (-.58, .16, -.58, .7, .06), (-.36, .16, -.36, .7, .06), (-.14, .16, -.14, .7, .06),
                    (.4, -.72, .4, -.05, .085), (.36, 0, .4, .62, .13)],
        'lupta': [(-.68, -.68, .7, .7, .075), (-.56, -.2, -.2, -.56, .07), (.68, -.68, -.7, .7, .075), (.56, -.2, .2, -.56, .07)],
        'marfa': None,
    }
    for nume, l in linii.items():
        im = Image.new('RGBA', (m, m))
        d = ImageDraw.Draw(im)
        d.ellipse([0, 0, m - 1, m - 1], fill=(150, 110, 60, 255))
        d.ellipse([m * .05, m * .05, m * .95 - 1, m * .95 - 1], fill=(34, 18, 9, 255))
        if l is None:
            b = in_cutie(vazut('Assets/Art/Interfata/Iconite/Monede.png'), w=m * .74 / S)
            im.alpha_composite(b, ((m - b.width) // 2, (m - b.height) // 2))
        else:
            def la(x, y):
                return m / 2 + x * m * .33, m / 2 - y * m * .33
            for x0, y0, x1, y1, r in l:
                r *= m * .33
                (ax, ay), (bx, by) = la(x0, y0), la(x1, y1)
                for t in np.linspace(0, 1, 60):
                    x, y = ax + (bx - ax) * t, ay + (by - ay) * t
                    d.ellipse([x - r, y - r, x + r, y + r], fill=(240, 224, 192, 255))
        scrie('folos_' + nume, im.resize((n, n), Image.LANCZOS))


def lucrurile():
    """the shadow and the light of the things the design had not"""
    for cale in sorted(glob.glob('Assets/Art/Interfata/Iteme/*.png') + glob.glob('Assets/Resources/Merinde/*.png') + glob.glob('Assets/Resources/Echipament/*.png')):
        nume = os.path.splitext(os.path.basename(cale))[0]
        if nume.startswith('Apoza') or f'umbra_{nume}'.lower() in FACUTE:
            continue
        im = vazut(cale)
        scrie('umbra_' + nume, *silueta(in_cutie(im, 88, 88), 3.6, 0, 'umbra'))
        scrie('lumina_' + nume, *silueta(in_cutie(im, 230, 230), 9, 2, 'lumina', .5))


def povestea():
    """the same for the things of the story, at the size they lie on the plank (the boxes of ObiectePoveste.cs), over the
    design's own, which were drawn after smaller pictures"""
    for nume, cutie in (('Scrisoare', (330, 260)), ('Steag', (430, 260))):
        im = vazut(f'Assets/Resources/Poveste/{nume}.png')
        scrie('lumina_' + nume, *silueta(in_cutie(im, *cutie), 9, 2, 'lumina', .5))
        scrie('umbra_' + nume, *silueta(in_cutie(im, 152, 206), 8, 0, 'umbra'))


def oamenii():
    """who came after the design: a seller's portrait, one more in the group (the same drawing at rest and when chosen, until
    there are two); and Vale's portrait of the talks, for the road's scenes, which have none"""
    Image.open('Assets/Art/Dialog/Portrete/vale_normal.png').save(f'{OUT}/vale_normal.png')
    for cale in ('Surse/Satuc/nou/portrete/hangita_normal.png',):
        if os.path.exists(cale):
            scrie('contur_' + os.path.basename(cale)[:-4], *silueta(in_cutie(vazut(cale), h=664), 16, 2, 'contur_ales', .5))
    for nume, cale, k in (('Tessa', 'Surse/Satuc/oameni/arcasa.png', .97),):
        if not os.path.exists(cale):
            continue
        im = vazut(cale)
        sta, ales = in_cutie(im, h=524 * k), in_cutie(im, w=400, h=612 * k)
        scrie('odihna_' + nume, ton(sta, 1.12, .92))
        scrie('contur_odihna_' + nume, *silueta(sta, 8, 2, 'contur_sta'))
        scrie('apoza_' + nume, ton(ales, 1.08))
        scrie('contur_apoza_' + nume, *silueta(ales, 16, 2, 'contur_ales', .5))


def marginile():
    """what is seen of every picture the inventory shows, for those with margins: Tava.Piese.cs reads it"""
    randuri = []
    iconite = [f'Assets/Art/Interfata/Iconite/{n}.png' for n in ('Cal', 'HartaZonei', 'Monede', 'Rucsac', 'Zimbrac')]
    for d in (iconite, 'Assets/Art/Interfata/Iteme/*.png', 'Assets/Resources/Merinde/*.png', 'Assets/Resources/Echipament/*.png', 'Assets/Resources/Poveste/*.png'):
        for cale in d if isinstance(d, list) else sorted(glob.glob(d)):
            if os.path.basename(cale).startswith('Apoza'):
                continue
            im = Image.open(cale).convert('RGBA')
            b = im.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()
            if b and b != (0, 0, im.width, im.height):
                randuri.append(f'{os.path.basename(cale)[:-4].replace(" ", "_")} {im.width} {im.height} {b[0]} {b[1]} {b[2] - b[0]} {b[3] - b[1]}')
    with open(VAZUT, 'w', encoding='utf-8', newline='\n') as f:
        f.write('# ce se vede din fiecare imagine: nume, mărimea fișierului, x, y (din stânga sus), lățime, înălțime. Scris de Tools/img/inventar_piese.py\n')
        f.write('\n'.join(randuri) + '\n')


def spec():
    """what InterfataBuilder reads: how the folder is imported, and the borders"""
    with open(SPEC, 'w', encoding='utf-8', newline='\n') as f:
        f.write('# Piesele inventarului și ale magazinului (Assets/Resources/Inventar). Scris de Tools/img/inventar_piese.py: nu se schimbă de mână.\n'
                '# unity command script run --project-path . --file Tools/unity/InterfataBuilder.cs --entry InterfataBuilder.Build --args \'["Surse/Interfata/inventar.txt"]\'\n\n'
                'import=Assets/Resources/Inventar|2048\n'
                '# (și echipamentul: o piesă sau o armă nouă e importată la fel de fin ca celelalte)\n'
                'import=Assets/Resources/Echipament|1024\n'
                '# (la fel și lucrurile de poveste, care se văd mari pe scândură)\n'
                'import=Assets/Resources/Poveste|1024\n\n'
                '# marginile (stânga, jos, dreapta, sus, în pixelii fișierului): la piesele care se întind, partea care rămâne cum e;\n'
                '# la siluete (contur_, lumina_, umbra_), cât ies în afara imaginii lor\n')
        for nume, b in BORDURI.items():
            f.write(f'border=Assets/Resources/Inventar/{nume}.png|{",".join(f"{x:g}" for x in b)}\n')


FACUTE, BORDURI = set(), {}

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    din_desen()
    rama()
    folosinta()
    lucrurile()
    povestea()
    oamenii()
    marginile()
    spec()
    print(f'{len(FACUTE)} pictures in {OUT}')
