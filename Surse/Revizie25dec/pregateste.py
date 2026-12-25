"""The pictures of the night shift of 24-25 December 2026 (the image workshop), made ready for the game.

Everything here is cut from three kinds of sources and nothing else:
  - Act 1's own pictures (the folder "Fangs&Honor Visual Novel/Actul 1" on the desktop), taken as they are;
  - the pictures generated tonight, kept untouched in <subject>/generate/ (their recipes are in each README.md);
  - two pictures the game already has (the hamlet's map and the sector map), for the cards of the hamlet and of Baum.

    python Surse/Revizie25dec/pregateste.py            everything
    python Surse/Revizie25dec/pregateste.py locuri     one subject: echipament, locuri, evenimente, iconite, mers,
                                                       meniu_iconite, baum
    python Surse/Revizie25dec/pregateste.py evenimente pietros       only some of the road's events
    python Surse/Revizie25dec/meniu.py                 the menu's tables, title and mock-ups

It only writes inside Surse/Revizie25dec. Bringing a picture into Assets/ is the job of the step that uses it.
"""
import os
import sys

sys.dont_write_bytecode = True   # no __pycache__ beside the pictures (it would go into git)

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import numpy as np
from PIL import Image

AICI = os.path.dirname(os.path.abspath(__file__))
ACT1 = os.path.join(os.path.expanduser('~'), 'Desktop', 'Fangs&Honor Visual Novel', 'Actul 1')
DRUM = 'Misiuni/Roderick/Drumul catre crapatura/'

# ---------------------------------------------------------------------------------------------------------------
# the places of the sector map: locuri/<id>.png (800x450, for Assets/Resources/Locuri) and locuri/mari/<id>.png (the
# same at 1920x1080 or as large as its source allows). Each entry: the source, the edit (or None) and the box cut
# from the result (left, top, right, bottom in pixels of the source; None = the whole picture).
#   "act1:<path>"  a picture of Act 1, as it is;
#   an edit        a file in locuri/generate: Act 1's picture with the people taken out by the image model; it is put
#                  back over the original only where it differs (compune.py), with the given settings;
#   a plain name   a file in locuri/generate, generated tonight, taken whole;
#   "proiect:<path>"  a picture the game already has (from the project's root), as it is.
LOCURI = {
    'tabara_kaiei': ('act1:Harta Satul/Padure/Padure camp.png', None, None),
    'piatra': ('act1:' + DRUM + 'A treia zi/drum_piatra.png', None, (760, 0, 1920, 652)),
    'pod_ars': ('act1:' + DRUM + 'Prima zi/drum_rau.png', ('pod_ars_fara_oameni.png', {}), None),
    'poarta_piatra': ('act1:' + DRUM + 'A doua zi/drum_poarta.png', ('poarta_piatra_fara_oameni.png', {}), None),
    'copac': ('act1:Misiuni/Roderick/Locul de lupta/roderick_locul_3.png', ('copac_fara_oameni.png', {}), None),
    'crapatura': ('act1:' + DRUM + 'Intoarcerea/drum_fara_rapa.png', ('crapatura_fara_oameni.png', {}), None),
    # the first rider's spear tip stood apart from him: a lower threshold and smaller spots, only around the riders
    'trecatoare': ('act1:' + DRUM + 'A doua zi/drum_turn_3.png',
                   ('trecatoare_fara_calareti.png', dict(prag=14, minim=120, doar=[(60, 150, 1150, 740)])), None),
    # the fort: the edit repainted the whole of Act 1's picture (mist, bushes), so it is taken whole, not put back
    'fort': ('fort_fara_oameni.png', None, None),
    # generated tonight (GPT Image 2.6), with Act 1's paintings as style and the sector map as the place
    'castel': ('castel_1.png', None, None),
    'turn_tacut': ('turn_tacut_1.png', None, None),
    'pod': ('../../evenimente/generate/pod_garnizoana_1.png', None, None),
    # the same picture edited: the bridge after the garrison has fallen (for the card once the flag pod_liber is set)
    'pod_liber': ('pod_liber_1.png', None, None),
    # the ford under the castle: a node of the detour, not yet a place with a card (for the detour's stops, accepted)
    'vad': ('vad_1.png', None, None),
    # the two places that have a view of their own, from the game's own pictures (nothing generated tonight)
    'satuc': ('proiect:Surse/Satuc/harta/harta_intreaga.png', None, None),
    'baum': ('proiect:Surse/Sector7/sector_zi.png', None, (2120, 1100, 3720, 2000)),
}

# the road events: evenimente/<id>.png (1280x600, for Assets/Resources/Evenimente) and evenimente/<id>_16x9.png
# (1920x1080, for a framed 16:9 illustration). Each entry: the file in evenimente/generate, the top of the 1280x600
# strip cut from it (the strip takes the whole width; None = centred) or the box of the strip, and, if the 16:9 is not
# the whole picture, its box. A picture with a finish of its own in evenimente/finisaje.py (rain, fog, smoke, small
# retouches) gets it before it is cut.
EVENIMENTE = {
    'lupi': ('lupi_1.png', 120),
    'mistret': ('mistret_1.png', 140),
    'calator': ('calator_1.png', 30),
    'caruta': ('caruta_1.png', 180),
    'bariera_pod_piatra': ('pod_garnizoana_1.png', 125),
    'pod_liber': ('../../locuri/generate/pod_liber_1.png', 125),
    # the second round: the ten new events (Nano Banana 3 on Act 1's own pictures); the trap's
    # picture is cut above its lowest strip, which came out as a mirror of what is above it
    'capcane': ('capcane_1.png', (200, 300, 2520, 1388), (126, 0, 2594, 1388)),
    'fag_cazut': ('fag_cazut_1.png', 170),
    'apa_rea': ('apa_rea_1.png', 230),
    # with the orcs' own hunter at the fire since 25 December (vanatori_2.png, joined in evenimente/intalniri.py)
    'vanatori': ('vanatori_1.png', 100),
    'vanatori_vechi': ('vanatori_1.png', 100),
    'foc_miriste': ('foc_miriste_1.png', 120),
    'intorsi': ('intorsi_1.png', 180),
    'talpi': ('talpi_1.png', 190),
    'merinde_ude': ('merinde_ude_1.png', 200),
    'ceata_deasa': ('ceata_deasa_2.png', 200),
    'rupere_nori': ('rupere_nori_1.png', 255),
    # the four beasts of Aldaria, as the group meets them (GPT Image 2.6; their finish is in evenimente/intalniri.py)
    'lup_ceata': ('lup_ceata_1.png', 130),
    'scorburar': ('scorburar_1.png', 150),
    'salamazdra': ('salamazdra_1.png', 170),
    'pietros': ('pietros_1.png', 150),
    # the choice at sunset: the cart's road without the cart (the box holds only the part cleared by the finish)
    'apus': ('caruta_1.png', (1500, 178, 2688, 735), (1500, 110, 2688, 778)),
    # and the places with a panel of their own; the last four are cut from the places' big pictures (nothing generated)
    'loc_stana': ('loc_stana_1.png', 80),
    'loc_muchie': ('loc_muchie_1.png', 200),
    'loc_pod_ars': ('../../locuri/mari/pod_ars.png', 60),
    'loc_poarta_piatra': ('../../locuri/mari/poarta_piatra.png', 0),
    'loc_castel': ('../../locuri/mari/castel.png', 0),
    # the tree without the torn banner on its left: "Steagul satului" took it away in Act 1
    'loc_copac': ('../../locuri/mari/copac.png', (330, 150, 1920, 895), (330, 150, 1920, 1044)),
}

# the figures of the equipment window, prepared like ApozaVale.png (Tools/img/interfata_v2.py): cut to what is seen,
# with a 4 px margin, at most 1024 px
APOZE = {
    'Roderick': 'Personaje/Roderick Lightfinder/Roderick A pose fata.png',
    'Bram': 'Personaje/Bram Emberforge/Bram A pose fata.png',
}


def deschide(sursa, subiect):
    """A scene picture, opaque. Some of Act 1's pictures are 1921x1081, with a half transparent last row and column:
    those are cut to 1920x1080, so the boxes below are always in pixels of a 1920x1080 picture."""
    if sursa.startswith('act1:'):
        cale = os.path.join(ACT1, sursa[5:])
    elif sursa.startswith('proiect:'):
        cale = os.path.join(os.path.dirname(os.path.dirname(AICI)), sursa[8:])
    else:
        cale = os.path.join(AICI, subiect, 'generate', sursa)
    im = Image.fromarray(np.asarray(Image.open(cale).convert('RGBA'))[:, :, :3])
    if sursa.startswith('act1:') and im.width in (1921, 1922) and im.height in (1081, 1082):
        im = im.crop((0, 0, 1920, 1080))
    return im


def cutie_16_9(im, cutie, raport):
    """The box, trimmed (centred) to the wanted width/height ratio."""
    x0, y0, x1, y1 = cutie or (0, 0, im.width, im.height)
    w, h = x1 - x0, y1 - y0
    if w / h > raport:
        nw = h * raport
        x0 += (w - nw) / 2
        x1 = x0 + nw
    else:
        nh = w / raport
        y0 += (h - nh) / 2
        y1 = y0 + nh
    return tuple(int(round(v)) for v in (x0, y0, x1, y1))


def taie(im, margine=4):
    a = np.asarray(im)[:, :, 3]
    ys, xs = np.nonzero(a > 8)
    return im.crop((max(0, xs.min() - margine), max(0, ys.min() - margine),
                    min(im.width, xs.max() + 1 + margine), min(im.height, ys.max() + 1 + margine)))


def mic(im, maxim):
    k = min(1.0, maxim / max(im.width, im.height))
    return im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS) if k < 1 else im


def locuri():
    from compune import compune
    out = os.path.join(AICI, 'locuri')
    os.makedirs(os.path.join(out, 'mari'), exist_ok=True)
    for nume, (sursa, editare, cutie) in LOCURI.items():
        im = deschide(sursa, 'locuri').convert('RGB')
        if editare:
            im, _ = compune(im, Image.open(os.path.join(out, 'generate', editare[0])), **editare[1])
        c = cutie_16_9(im, cutie, 16 / 9)
        mare = im.crop(c)
        if mare.width > 1920:
            mare = mare.resize((1920, 1080), Image.LANCZOS)
        mare.save(os.path.join(out, 'mari', nume + '.png'))
        im.crop(c).resize((800, 450), Image.LANCZOS).save(os.path.join(out, nume + '.png'))
        print('locuri/%s.png' % nume, '<-', sursa, editare[0] if editare else '', c)


def evenimente(*doar):
    """all of them, or only those named: pregateste.py evenimente lup_ceata pietros"""
    out = os.path.join(AICI, 'evenimente')
    sys.path.insert(0, out)
    import finisaje
    import intalniri
    FINISAJE = {**finisaje.FINISAJE, **intalniri.INTALNIRI}
    for nume, (sursa, sus, *intreg) in EVENIMENTE.items():
        if doar and nume not in doar:
            continue
        im = deschide(sursa, 'evenimente').convert('RGB')
        if nume in FINISAJE:
            im = FINISAJE[nume](im)
        im.crop(cutie_16_9(im, intreg[0] if intreg else None, 16 / 9)).resize((1920, 1080), Image.LANCZOS).save(os.path.join(out, nume + '_16x9.png'))
        if isinstance(sus, tuple):
            c = sus
        else:
            h = round(im.width * 600 / 1280)
            y = (im.height - h) // 2 if sus is None else min(sus, im.height - h)
            c = (0, y, im.width, y + h)
        im.crop(c).resize((1280, 600), Image.LANCZOS).save(os.path.join(out, nume + '.png'))
        print('evenimente/%s.png' % nume, '<-', sursa, c, '+ finisaj' if nume in FINISAJE else '')


# the new icons: (file in iconite/generate, name in iconite/, kind). "pergament" = ink on parchment, prepared like the
# camp's icons (Tools/img/iconite_tabara.py: 512 px wide); "bronz" = a relief on nothing, prepared like the state
# icons (haze cleared as in Tools/img/clean_haze.py, cut to what shows, at most 512 px)
ICONITE = [
    ('prins_in_somn_pergament_1.png', 'PrinsInSomn', 'pergament'),
    ('flamand_pergament_1.png', 'Flamand', 'pergament'),
    ('prins_in_somn_bronz_1.png', 'PrinsInSomn_bronz', 'bronz'),
    ('flamand_bronz_1.png', 'Flamand_bronz', 'bronz'),
]


def iconite():
    out = os.path.join(AICI, 'iconite')
    for sursa, nume, fel in ICONITE:
        a = np.array(Image.open(os.path.join(out, 'generate', sursa)).convert('RGBA'))
        if fel == 'bronz':
            a[(a[:, :, 3] < 140) & (a[:, :, :3].min(axis=2) > 185), 3] = 0
        a[a[:, :, 3] <= 10, 3] = 0
        a[a[:, :, 3] >= 245, 3] = 255
        ys, xs = np.nonzero(a[:, :, 3] > 8)
        im = Image.fromarray(a).crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))
        if fel == 'pergament':
            im = im.resize((512, round(512 * im.height / im.width)), Image.LANCZOS)
        else:
            im = mic(im, 512)
        im.save(os.path.join(out, nume + '.png'), optimize=True)
        print('iconite/%s.png' % nume, im.size, '<-', sursa)


def taie_alfa(im, margine=12, prag=30, inaltime=0):
    """Tools/img/crop_alpha.py: the box of what is visible, with a margin, optionally brought to a height."""
    a = np.asarray(im)[:, :, 3]
    ys, xs = np.nonzero(a > prag)
    im = im.crop((max(0, xs.min() - margine), max(0, ys.min() - margine),
                  min(im.width, xs.max() + 1 + margine), min(im.height, ys.max() + 1 + margine)))
    if inaltime:
        im = im.resize((max(1, round(im.width * inaltime / im.height)), inaltime), Image.LANCZOS)
    return im


# the road drawings chosen (mers/generate/<name>): cut and brought to 1600 px, like Surse/Elian/elian_mers.png
MERS = {'roderick_mers': 'roderick_mers_gen_1.png', 'bram_mers': 'bram_mers_gen_1.png',
        # and standing still on the road, like Surse/Finn/finn_odihna.png
        'roderick_odihna': 'roderick_odihna_gen_1.png', 'bram_odihna': 'bram_odihna_gen_1.png'}


def mers():
    out = os.path.join(AICI, 'mers')
    for nume, sursa in MERS.items():
        im = taie_alfa(Image.open(os.path.join(out, 'generate', sursa)).convert('RGBA'), 12, 30, 1600)
        im.save(os.path.join(out, nume + '.png'))
        print('mers/%s.png' % nume, im.size, '<-', sursa)


def curat(cale, maxim):
    """A generated picture on nothing: the faint white haze cleared (Tools/img/clean_haze.py), cut to what shows."""
    a = np.array(Image.open(cale).convert('RGBA'))
    a[(a[:, :, 3] < 140) & (a[:, :, :3].min(axis=2) > 185), 3] = 0
    a[a[:, :, 3] <= 10, 3] = 0
    a[a[:, :, 3] >= 245, 3] = 255
    return mic(taie(Image.fromarray(a), 4), maxim)


def meniu_iconite():
    """The two candidates for "Ieșire", in the style of Act 1's menu icons, and the game's emblem for "Meniul
    principal" (Act 1's own picture, as it is)."""
    out = os.path.join(AICI, 'meniu')
    for sursa, nume in (('icon_iesire_lumanare.png', 'icon_iesire.png'), ('icon_iesire_usa.png', 'icon_iesire_usa.png')):
        im = curat(os.path.join(out, 'generate', sursa), 512)
        im.save(os.path.join(out, nume), optimize=True)
        print('meniu/' + nume, im.size)
    emblema = Image.open(os.path.join(os.path.dirname(ACT1), 'ui_icon_joc.png')).convert('RGBA')
    emblema.save(os.path.join(out, 'icon_meniul_principal.png'))
    print('meniu/icon_meniul_principal.png', emblema.size, '<- ui_icon_joc.png (Act 1)')


def baum():
    out = os.path.join(AICI, 'baum')
    im = curat(os.path.join(out, 'generate', 'finn_la_camp_1.png'), 1024)
    im.save(os.path.join(out, 'finn_la_camp.png'), optimize=True)
    print('baum/finn_la_camp.png', im.size)


def echipament():
    out = os.path.join(AICI, 'echipament')
    for nume, sursa in APOZE.items():
        im = Image.open(os.path.join(ACT1, sursa)).convert('RGBA')
        im.save(os.path.join(out, nume.lower() + '_apose_act1.png'))
        gata = mic(taie(im), 1024)
        gata.save(os.path.join(out, 'Apoza' + nume + '.png'))
        print('echipament/Apoza%s.png' % nume, gata.size, '<-', sursa)


SUBIECTE = {'echipament': echipament, 'locuri': locuri, 'evenimente': evenimente, 'iconite': iconite, 'mers': mers,
            'meniu_iconite': meniu_iconite, 'baum': baum}

if __name__ == '__main__':
    if sys.argv[1:2] == ['evenimente'] and len(sys.argv) > 2 and not set(sys.argv[2:]) & set(SUBIECTE):
        evenimente(*sys.argv[2:])
    else:
        for s in (sys.argv[1:] or list(SUBIECTE)):
            SUBIECTE[s]()
