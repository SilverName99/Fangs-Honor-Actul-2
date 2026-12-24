"""The start menu's pictures (night shift of 24-25 December 2026): the title drawn as Act 1 draws it, and mock-ups.

Act 1's main menu (its source, src/stil.css, ".meniu-principal"): the prologue's table, a parchment sheet over the
left 46% of the screen, on it "Fangs&Honor" in Dancing Script (600, 92 px, ink #22160b), "ACTUL I" in Georgia bold
between two gold lines with a diamond each, the subtitle in Dancing Script (600, 56 px, gold #ecc96a with a dark
edge), then the parchment buttons (310 px wide, Georgia bold 27), two on a row; the closed book on the right.

    python Surse/Revizie25dec/meniu.py

writes into Surse/Revizie25dec/meniu:
  titlu_joc.png, titlu_act.png   the two fixed rows of the title, at twice the size they have on a 1920x1080 screen
  masa_actul2*.png               the tables (see mese())
  macheta_*.jpg                  mock-ups of the menu (NOT the game: only to see the pictures together)
"""
import os
import sys

sys.dont_write_bytecode = True   # no __pycache__ beside the pictures (it would go into git)

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(AICI))
ACT1 = os.path.join(os.path.expanduser('~'), 'Desktop', 'Fangs&Honor Visual Novel', 'Actul 1')
OUT = os.path.join(AICI, 'meniu')
DANCING = os.path.join(ROOT, 'Assets', 'Fonts', 'DancingScript', 'DancingScript.ttf')
GEORGIA_B = 'C:/Windows/Fonts/georgiab.ttf'

CERNEALA = (0x22, 0x16, 0x0b)
AUR_ACT = (0xb8, 0x86, 0x2c)
AUR = (0xec, 0xc9, 0x6a)
AUR_LINIE = (0xd9, 0xb4, 0x5a)
LUMINA = (255, 245, 220)


def dancing(px, greutate=600):
    f = ImageFont.truetype(DANCING, px)
    f.set_variation_by_axes([greutate])
    return f


def text_pe_gol(text, font, culoare, umbre=(), spatiu=0.0, margine=24):
    """Text on a transparent picture; umbre = [(dx, dy, blur, colour, alpha)] drawn under it; spatiu = letter
    spacing in em."""
    px = font.size
    lat = [font.getlength(c) + spatiu * px for c in text]
    w = int(sum(lat) + 2 * margine + px)
    asc, desc = font.getmetrics()
    h = asc + desc + 2 * margine
    def strat():
        im = Image.new('L', (w, h), 0)
        d = ImageDraw.Draw(im)
        if spatiu:
            x = margine + px / 2
            for c, l in zip(text, lat):
                d.text((x, margine), c, font=font, fill=255)
                x += l
        else:
            d.text((margine + px / 2, margine), text, font=font, fill=255)
        return im
    litere = strat()
    out = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    for dx, dy, blur, col, alfa in umbre:
        m = Image.new('L', (w, h), 0)
        m.paste(litere, (dx, dy))
        if blur:
            m = m.filter(ImageFilter.GaussianBlur(blur))
        m = m.point(lambda v: int(min(255, v * alfa * (2.2 if blur else 1))))
        out.alpha_composite(Image.merge('RGBA', [Image.new('L', (w, h), c) for c in col] + [m]))
    out.alpha_composite(Image.merge('RGBA', [Image.new('L', (w, h), c) for c in culoare] + [litere]))
    a = np.asarray(out)[:, :, 3]
    ys, xs = np.nonzero(a > 4)
    return out.crop((max(0, xs.min() - 6), max(0, ys.min() - 6), min(w, xs.max() + 7), min(h, ys.max() + 7)))


def titlu_joc(k=2):
    return text_pe_gol('Fangs&Honor', dancing(92 * k), CERNEALA, [(0, 1 * k, 0, LUMINA, 0.5)])


def titlu_act(text='ACTUL II', k=2):
    """The act between two gold lines that fade outwards, each with a small diamond at its end near the text."""
    t = text_pe_gol(text, ImageFont.truetype(GEORGIA_B, 26 * k), AUR_ACT, [(0, 1 * k, 0, LUMINA, 0.6)], spatiu=0.32)
    linie, gol, romb = 110 * k, 18 * k, 9 * k
    w, h = t.width + 2 * (linie + gol) + 2 * romb, max(t.height, 3 * romb)
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    im.alpha_composite(t, ((w - t.width) // 2, (h - t.height) // 2))
    d = ImageDraw.Draw(im)
    cy = h // 2 + k
    for parte in (0, 1):
        for i in range(linie):
            alfa = int(255 * i / linie)
            x = romb + i if parte == 0 else w - 1 - romb - i
            d.line([(x, cy - k + 1), (x, cy + k - 1)], fill=AUR_LINIE + (alfa,))
        cx = romb + linie if parte == 0 else w - 1 - romb - linie
        r = romb * 0.71
        d.polygon([(cx, cy - r), (cx + r, cy), (cx, cy + r), (cx - r, cy)], fill=AUR + (255,))
    return im


def subtitlu(text, k=1):
    return text_pe_gol(text, dancing(56 * k), AUR, [(0, 2 * k, 0, (0x4f, 0x34, 0x09), 1.0), (0, 0, 2 * k, (0x3a, 0x25, 0x07), 1.0),
                                                   (0, 0, 6 * k, (60, 35, 8), 0.55)])


def act1(cale):
    return Image.open(os.path.join(ACT1, cale)).convert('RGBA')


def pune_cartea(ecran):
    """The closed book as Act 1's menu shows it: at 0.72, centred at (1402, 534), so it covers x 1089-1715,
    y 143-925 of a 1920x1080 screen; with a soft shadow."""
    c = act1('Interfata/Prologul/ui_prolog_coperta.png')
    c = c.resize((round(c.width * 0.72), round(c.height * 0.72)), Image.LANCZOS)
    umbra = Image.new('RGBA', ecran.size, (0, 0, 0, 0))
    um = Image.new('L', ecran.size, 0)
    um.paste(c.split()[3].point(lambda v: int(v * 0.6)), (1402 - c.width // 2 + 10, 534 - c.height // 2 + 16))
    umbra.putalpha(um.filter(ImageFilter.GaussianBlur(14)))
    ecran.alpha_composite(umbra)
    ecran.alpha_composite(c, (1402 - c.width // 2, 534 - c.height // 2))


def pune_foaia(ecran):
    foaie = act1('Interfata/Meniu/ui_meniu_principal_panou.png').resize((883, 1080), Image.LANCZOS)
    ecran.alpha_composite(foaie, (0, 0))


def mese():
    """The tables of Act 2's menu: Act 1's table, untouched outside what each edit added (compune.py).
      masa_actul2.png                 the map and the sword on the right half; for a menu WITHOUT the closed book
      masa_actul2_cu_cartea.png       the map under the book and the sword below it; ONLY with the sheet and the book
                                      drawn over it where Act 1's menu puts them (the edit was made on such a picture)
      masa_actul2_varianta_sabie_pe_harta.png   the first try: the sword across the map"""
    import sys
    sys.path.insert(0, AICI)
    from compune import compune
    masa = act1('Interfata/Prologul/ui_prolog_masa.png').convert('RGB')
    gen = os.path.join(OUT, 'generate')
    for sursa, nume in (('masa_actul2_b.png', 'masa_actul2.png'), ('masa_actul2_a.png', 'masa_actul2_varianta_sabie_pe_harta.png')):
        im, _ = compune(masa, Image.open(os.path.join(gen, sursa)))
        im.save(os.path.join(OUT, nume))
        print('meniu/' + nume)
    # the third: what changed between the base (table + sheet + book) and its edit, put over the bare table.
    #   - under the book nothing is taken: the map goes under it, and nothing of ours lies on it;
    #   - on the sheet, where the edit laid the sword's pommel and grip over the sheet's corner, only the sword's own
    #     pixels are taken, with no border; its shadow, which fell on the sheet, is given to the wood instead.
    # Otherwise a rim of sheet or of book spine would come along and show as soon as the game puts the sheet or the
    # book a few pixels aside.
    import cv2
    baza = Image.open(os.path.join(gen, 'masa_cu_cartea_si_foaia.png')).convert('RGB')
    edit = Image.open(os.path.join(gen, 'masa_actul2_c_cu_cartea.png')).convert('RGB').resize(baza.size, Image.LANCZOS)
    _, larg = compune(baza, edit)
    A, B = np.asarray(baza).astype(np.float32), np.asarray(edit).astype(np.float32)
    T = np.asarray(masa).astype(np.float32)
    dif = cv2.GaussianBlur(np.abs(A - B).mean(axis=2), (0, 0), 2)
    # parchment, lit or in shadow, is yellow (green well above half the red, blue far below); the grip's leather is
    # redder and darker, the pommel grey
    r, g, b = B[:, :, 0], B[:, :, 1], B[:, :, 2]
    foaie_la_culoare = (g > 0.61 * r) & (r - b > 55) & (B.mean(axis=2) > 60)
    strans = ((dif > 38) & ~foaie_la_culoare).astype(np.uint8)
    strans = cv2.morphologyEx(strans, cv2.MORPH_OPEN, np.ones((5, 5), np.uint8))
    strans = cv2.morphologyEx(strans, cv2.MORPH_CLOSE, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (17, 17)))
    # holes inside it (the warm highlights of the pommel read as parchment) are filled
    plin = strans.copy()
    cv2.floodFill(plin, np.zeros((plin.shape[0] + 2, plin.shape[1] + 2), np.uint8), (0, 0), 2)
    strans[plin == 0] = 1
    n, eti, st, _ = cv2.connectedComponentsWithStats(strans)
    for i in range(1, n):
        if st[i, cv2.CC_STAT_AREA] < 800:
            strans[eti == i] = 0
    strans = cv2.GaussianBlur(strans.astype(np.float32), (0, 0), 1.2)

    def acoperit(pune):
        gol = Image.new('RGBA', baza.size, (0, 0, 0, 0))
        pune(gol)
        return cv2.dilate((np.asarray(gol)[:, :, 3] > 200).astype(np.uint8), np.ones((7, 7), np.uint8)) > 0
    sub_carte, sub_foaie = acoperit(pune_cartea), acoperit(pune_foaia)
    # the shadow the sword cast on the sheet, as a darkening of the wood under it
    umbra = np.where(sub_foaie & foaie_la_culoare & (dif > 14),
                     np.clip(B.mean(axis=2) / np.maximum(A.mean(axis=2), 1), 0.45, 1.0), 1.0).astype(np.float32)
    umbra = cv2.GaussianBlur(umbra, (0, 0), 3)[:, :, None]
    m = np.where(sub_carte, 0.0, np.where(sub_foaie, strans, larg))[:, :, None]
    out = T * umbra * (1 - m) + B * m
    Image.fromarray(np.clip(out + 0.5, 0, 255).astype(np.uint8)).save(os.path.join(OUT, 'masa_actul2_cu_cartea.png'))
    print('meniu/masa_actul2_cu_cartea.png', 'changed: %.1f%%' % (100 * (m > 0.5).mean()))


def macheta(masa, nume, cu_carte, subt='Drumul spre Altaris', butoane=('Joc nou', 'Opțiuni', 'Ieșire')):
    """Act 1's menu laid out by its CSS, with Act 2's words."""
    ecran = masa.convert('RGBA').resize((1920, 1080), Image.LANCZOS)
    if cu_carte:
        pune_cartea(ecran)
    pune_foaia(ecran)
    cx = 883 // 2
    def pune(im, y, sus=True):
        ecran.alpha_composite(im, (cx - im.width // 2, y if sus else y - im.height // 2))
    tj = titlu_joc(1)
    pune(tj, 92 + (101 - tj.height) // 2)
    # the act, the subtitle and the buttons, centred together on the sheet (flex column, gap 34)
    ta, ts = titlu_act(k=1), subtitlu(subt)
    b = act1('Interfata/Meniu/ui_meniu_buton.png').resize((310, 124), Image.LANCZOS)
    randuri = (len(butoane) + 1) // 2
    h_grila = randuri * 124 + (randuri - 1) * 22
    h_tot = 94 + 38 + 62 + 34 + h_grila
    y = (1080 - h_tot) // 2 + 94
    pune(ta, y + 8 + 13, sus=False)
    pune(ts, y + 38 + 31, sus=False)
    y += 38 + 62 + 34
    f = ImageFont.truetype(GEORGIA_B, 27)
    d = ImageDraw.Draw(ecran)
    for i, t in enumerate(butoane):
        r, c = divmod(i, 2)
        singur = (i == len(butoane) - 1 and len(butoane) % 2 == 1)
        x = cx - 155 if singur else cx - 310 - 13 + c * (310 + 26)
        ecran.alpha_composite(b, (x, y + r * (124 + 22)))
        d.text((x + 155, y + r * (124 + 22) + 62), t, font=f, fill=(0x2a, 0x1a, 0x0e), anchor='mm')
    ecran.convert('RGB').save(os.path.join(OUT, nume), quality=93)
    print('meniu/' + nume)


def main():
    os.makedirs(OUT, exist_ok=True)
    tj = titlu_joc()
    tj.save(os.path.join(OUT, 'titlu_joc.png'))
    ta = titlu_act()
    ta.save(os.path.join(OUT, 'titlu_act.png'))
    print('meniu/titlu_joc.png', tj.size, ' meniu/titlu_act.png', ta.size)
    mese()
    macheta(act1('Interfata/Prologul/ui_prolog_masa.png'), 'macheta_1_masa_actului1_cu_cartea.jpg', True)
    macheta(Image.open(os.path.join(OUT, 'masa_actul2.png')), 'macheta_2_masa_actul2_fara_carte.jpg', False)
    macheta(Image.open(os.path.join(OUT, 'masa_actul2_cu_cartea.png')), 'macheta_3_masa_actul2_cu_cartea.jpg', True)


if __name__ == '__main__':
    main()
