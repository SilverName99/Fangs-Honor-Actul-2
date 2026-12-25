"""Planșele 34–46 ale etapei „oamenii și portretele” (sătucul refăcut): fiecare om și fiecare portret lângă perechea lui
din Actul 1, cu cifrele; oamenii la locurile lor, ziua și seara; fețele lângă toți oamenii Baumului; 44–46, ce a cerut
judecata, înainte și acum (cele dinainte stau în generate/poze_runda1/).

    python Surse/Satuc/nou/planse/fa_planse_oameni.py [34 38 ...]      (fără numere: toate)

Doar citește imaginile; scrie numai în Surse/Satuc/nou/planse/. Folosește Tools/img/plansa_baum.py (foile),
masoara_baum.py (cifrele) și previzualizare_loc.py (locul la o oră). Când o imagine se schimbă, se rulează din nou.
"""
import glob
import os
import sys

from PIL import Image, ImageDraw, ImageFont

sys.dont_write_bytecode = True
AICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(AICI, '..', '..', '..', '..'))
sys.path.insert(0, os.path.join(R, 'Tools', 'img'))
import masoara_baum as mb  # noqa: E402
import plansa_baum as pb  # noqa: E402
import previzualizare_loc as pl  # noqa: E402

NOU = os.path.join(R, 'Surse', 'Satuc', 'nou')
OM, PT, INAINTE = os.path.join(NOU, 'oameni'), os.path.join(NOU, 'portrete'), os.path.join(NOU, 'generate', 'poze_runda1')
VECHI = os.path.join(R, 'Surse', 'Satuc', 'oameni')
BAUM = os.path.join(R, 'Surse', 'Baum')
ACT1 = os.path.join(R, 'Assets', 'Art', 'Dialog', 'Portrete')
NUME = {'arcasa': 'Tessa, arcașa', 'boier': 'Dobromir, boierul', 'hangita': 'Berta, hangița', 'grajdar': 'Bătrânul Odo, grăjdarul',
        'crescatoare': 'Frida, crescătoarea'}


def j(*p):
    return os.path.join(*p)


def om(cale):
    """A figure cut to its outline, on a taller tile."""
    im = Image.open(cale).convert('RGBA')
    return im.crop(im.getchannel('A').point(lambda v: 255 if v > 24 else 0).getbbox())


def loc(fisier, ora, semne=(), umbre=True):
    """A place as the game shows it, with its people (the shadows only in the hamlet: Baum has none yet)."""
    return pl.compune(fisier, pl.ora(ora), set(semne), umbre)


def bucata(im, cx, cy, w, h):
    """A piece of the screen, 1:1, around a point (fractions)."""
    x, y = round(cx * 1920 - w / 2), round(cy * 1080 - h / 2)
    x, y = max(0, min(1920 - w, x)), max(0, min(1080 - h, y))
    return im.crop((x, y, x + w, y + h))


def interval_portrete():
    v = [mb.masoara(f, 'om') for f in sorted(glob.glob(j(ACT1, '*_normal.png'))) if not os.path.basename(f).startswith('orc')]
    return {k: (min(m[k] for m in v), max(m[k] for m in v)) for k in v[0]}, len(v)


def foaie(nr, nume, celule, titlu, coloane, latime, **k):
    pb.plansa(j(AICI, f'{nr}_{nume}.jpg'), celule, titlu, coloane, latime, **k)


def p34():
    ai = [('Berta mătură pragul', 'hangita_matura.png', 'taverna/hangita_taverna.png', 'Baum: Agnes, afară'),
          ('Tessa trage la țintă', 'arcasa_tinte.png', 'campuri/finn_campuri.png', 'Baum: Finn, pe câmp'),
          ('Odo țesală murgul', 'grajdar_tesala.png', 'fierar/fierar_fierar.png', 'Baum: Bram, la nicovală'),
          ('Frida aruncă grăunțe zimbracilor', 'crescatoare_gard.png', 'campuri/fermier_campuri.png', 'Baum: Issem, pe câmp'),
          ('Dobromir, în fața treptelor', 'boier_trepte.png', 'taverna/soldat_taverna_parter.png', 'Baum: Roderick, tot în albastru închis')]
    c = [{'eticheta': e, 'imagine': om(j(OM, f)), 'tip': 'om', 'inaltime': 620} for e, f, _, _ in ai]
    c += [{'eticheta': e, 'imagine': om(j(BAUM, f)), 'tip': 'om', 'inaltime': 620} for _, _, f, e in ai]
    foaie(34, 'oamenii_ziua', c, 'Oamenii sătucului la treabă (sus) și perechile lor din Baum (jos)', 5, 500)


def p35():
    ai = [('Berta, la tejghea', 'hangita_tejghea.png', 'taverna/hangita_taverna_parter.png', 'Baum: Agnes, la tejghea'),
          ('Odo mănâncă, aplecat peste strachină', 'grajdar_masa.png', 'taverna/fierar_taverna_parter.png', 'Baum: Bram, la tavernă'),
          ('Tessa își drege săgețile, lângă vatră', 'arcasa_vatra.png', 'taverna/soldat_taverna_parter_seara.png', 'Baum: Roderick, seara, la tavernă')]
    note = {'hangita_tejghea.png': 'în joc se vede de la brâu în sus: restul e în spatele tejghelei',
            'grajdar_masa.png': 'în joc, tăblia mesei și strachina trec peste mijlocul lui (planșa 44)'}
    c = [{'eticheta': e, 'imagine': om(j(OM, f)), 'tip': 'om', 'inaltime': 560, 'nota': note.get(f, '')} for e, f, _, _ in ai]
    c += [{'eticheta': e, 'imagine': om(j(BAUM, f)), 'tip': 'om', 'inaltime': 560} for _, _, f, e in ai]
    foaie(35, 'oamenii_in_sala', c, 'Oamenii din sala hanului (sus) și perechile lor din taverna Baumului (jos)', 3, 700)


def p36():
    w, h = 500, 560
    noi = [('Hanul, 8:00', 'han_nou.txt', '8', 0.198, 0.76), ('Casa mesagerilor, 10:00', 'posta_nou.txt', '10', 0.36, 0.76),
           ('Grajdurile, 10:00', 'grajduri_nou.txt', '10', 0.27, 0.66), ('Țarcul, 10:00', 'tarc_nou.txt', '10', 0.39, 0.62),
           ('Conacul, 12:00', 'conac_nou.txt', '12', 0.475, 0.76)]
    baum = [('Baum: taverna, Agnes', 'taverna.txt', '13', 0.66, 0.74), ('Baum: câmpurile, Finn', 'campuri.txt', '10', 0.24, 0.55),
            ('Baum: fierăria, Bram', 'fierar.txt', '10', 0.718, 0.72), ('Baum: câmpurile, Issem', 'campuri.txt', '10', 0.0828, 0.58),
            ('Baum: taverna, Hagen', 'taverna.txt', '13', 0.4469, 0.80)]
    c = [{'eticheta': e, 'imagine': bucata(loc(j(NOU, f), o), x, y, w, h)} for e, f, o, x, y in noi]
    c += [{'eticheta': e, 'imagine': bucata(loc(j(BAUM, f), o, umbre=False), x, y, w, h)} for e, f, o, x, y in baum]
    foaie(36, 'la_locul_lor_1la1', c, 'La locul lor, pixel cu pixel la 1920×1080: sătucul (sus) și Baumul (jos)', 5, w)


def p37():
    c = [{'eticheta': 'Casa mesagerilor, 18:50', 'imagine': loc(j(NOU, 'posta_nou.txt'), '18:50')},
         {'eticheta': 'Conacul, 19:45', 'imagine': loc(j(NOU, 'conac_nou.txt'), '19:45')},
         {'eticheta': 'Grajdurile, 20:15, cât Odo așteaptă să dea calul: șaua e pusă', 'imagine': loc(j(NOU, 'grajduri_nou.txt'), '20:15', ['dar_promis'])},
         {'eticheta': 'Țarcul, 18:50, după făgăduială: zimbracul înșeuat, la poartă', 'imagine': loc(j(NOU, 'tarc_nou.txt'), '18:50', ['dar_promis'])},
         {'eticheta': 'Sala hanului, 20:00', 'imagine': loc(j(NOU, 'han_sala_nou.txt'), '20')},
         {'eticheta': 'Baum: sala tavernei, 20:00', 'imagine': loc(j(BAUM, 'taverna_parter.txt'), '20', umbre=False)}]
    foaie(37, 'seara', c, 'Seara', 2, 1270)


def p38():
    iv, n = interval_portrete()
    per = [('arcasa', 'kaia'), ('boier', 'roderick'), ('hangita', 'agnes'), ('grajdar', 'bram'), ('crescatoare', 'marta')]

    def cel(cale, et):
        im = Image.open(cale).convert('RGBA')
        im.thumbnail((1000, 1000), Image.LANCZOS)                    # as portrete_dialog.py puts it in the game
        m = mb.masoara(im, 'om')
        nota = '\n'.join(f'{mb.NUME[k]} {mb.fmt(m[k])}  (Actul 1: {mb.fmt(iv[k][0])}–{mb.fmt(iv[k][1])}){"" if iv[k][0] <= m[k] <= iv[k][1] else "  ÎN AFARĂ"}' for k in m)
        return {'eticheta': et, 'imagine': im, 'inaltime': 540, 'nota': nota}

    c = [cel(j(PT, f'{a}_normal.png'), NUME[a]) for a, _ in per]
    c += [cel(j(ACT1, f'{b}_normal.png'), 'Actul 1: ' + b.capitalize()) for _, b in per]
    foaie(38, 'portrete', c, f'Portretele „normal” (sus) și cele ale Actului 1 (jos); intervalele sunt ale celor {n} portrete din Actul 1', 5, 500)


def p39():
    em = {'normal': 'normal', 'zambet': 'zâmbet', 'trist': 'trist', 'speriat': 'speriat', 'suparat': 'supărat'}
    sir = [('arcasa', ['normal', 'zambet', 'trist', 'speriat', 'suparat']), ('boier', ['normal', 'trist', 'suparat']), ('grajdar', ['normal', 'trist']),
           ('crescatoare', ['normal', 'trist']), ('hangita', ['normal', 'trist'])]
    c = [{'eticheta': f'{NUME[o].split(",")[0]}: {em[e]}', 'imagine': j(PT, f'{o}_{e}.png'), 'inaltime': 540} for o, l in sir for e in l]
    foaie(39, 'emotii', c, 'Emoțiile, câte are fiecare', 5, 500)


def p40():
    act = [f for f in sorted(glob.glob(j(ACT1, '*_normal.png'))) if not os.path.basename(f).startswith('orc')]
    c = [{'eticheta': NUME[o], 'imagine': j(PT, f'{o}_normal.png'), 'inaltime': 390} for o in ('arcasa', 'hangita', 'crescatoare', 'boier', 'grajdar')]
    c += [{'eticheta': 'Actul 1: ' + os.path.basename(f)[:-11].capitalize(), 'imagine': f, 'inaltime': 390} for f in act]
    foaie(40, 'fetele_langa_baum', c, 'Fețele noastre (primele cinci) lângă toți oamenii din Actul 1: nimeni nu seamănă cu nimeni', 7, 355)


def p41():
    v = lambda f: om(j(VECHI, f))  # noqa: E731
    c = [{'eticheta': 'Dobromir, desenul de până acum', 'imagine': v('boier.png'), 'inaltime': 620},
         {'eticheta': 'acum: postavul albastru al regelui', 'imagine': om(j(OM, 'boier_trepte.png')), 'inaltime': 620},
         {'eticheta': 'Frida, până acum', 'imagine': v('crescatoare.png'), 'inaltime': 620},
         {'eticheta': 'acum: albastru spălăcit; la treabă', 'imagine': om(j(OM, 'crescatoare_gard.png')), 'inaltime': 620},
         {'eticheta': 'Tessa, până acum', 'imagine': v('arcasa.png'), 'inaltime': 620},
         {'eticheta': 'acum: trage la țintă', 'imagine': om(j(OM, 'arcasa_tinte.png')), 'inaltime': 620},
         {'eticheta': 'Odo, până acum', 'imagine': v('grajdar.png'), 'inaltime': 620},
         {'eticheta': 'acum: peria pe murg, soarele din dreapta', 'imagine': om(j(OM, 'grajdar_tesala.png')), 'inaltime': 620}]
    foaie(41, 'ce_s_a_schimbat', c, 'Ce s-a schimbat față de desenele de până acum: fețele și hainele rămân ale lor; pozele sunt din bucățile desenelor lor', 4, 620)


def p42():
    w, h = 620, 470
    gr, ta = j(NOU, 'grajduri_nou.txt'), j(NOU, 'tarc_nou.txt')
    han = Image.open(j(R, 'Surse', 'Satuc', 'zone', 'han.png')).convert('RGB').crop((2230, 900, 2688, 1247))
    c = [{'eticheta': 'Calul, în imaginea de până acum a hanului', 'imagine': han},
         {'eticheta': 'Calul Tessei, la bară', 'imagine': bucata(loc(j(NOU, 'posta_nou.txt'), '10'), 0.89, 0.80, w, h)},
         {'eticheta': 'Murgul din imagine, înainte de dar', 'imagine': bucata(loc(gr, '10'), 0.31, 0.65, w, h)},
         {'eticheta': 'Murgul, cu șaua pusă peste el', 'imagine': bucata(loc(gr, '10', ['dar_promis']), 0.31, 0.65, w, h)},
         {'eticheta': 'Zimbracul tânăr al autorului, în lumina țarcului', 'imagine': bucata(loc(ta, '10'), 0.75, 0.55, w, h)},
         {'eticheta': 'Același, înșeuat, la poartă, după făgăduială', 'imagine': bucata(loc(ta, '10', ['dar_promis']), 0.70, 0.62, w, h)}]
    foaie(42, 'animalele', c, 'Animalele, pixel cu pixel la 1920×1080', 4, w)


def dialog(scena, cine, nume, text):
    """A talk as the game shows it (Assets/Scripts/Sat/DialogSat.cs): the scene darkened, Vale silent on the left, who
    speaks on the right, both 88% of the screen high, Act 1's frame over them."""
    rama = j(R, 'Assets', 'Art', 'Interfata', 'Dialog')
    crem, k = (243, 230, 200), 1640 / 2306
    im = Image.blend(scena.convert('RGB'), Image.new('RGB', scena.size), 0.45).convert('RGBA')
    for cale, stanga in ((j(ACT1, 'vale_normal.png'), True), (cine, False)):
        o = Image.open(cale).convert('RGBA')
        o = o.crop(o.getbbox())
        o = o.resize((round(o.width * 950 / o.height), 950), Image.LANCZOS)
        if stanga:
            o = Image.merge('RGBA', [c.point(lambda v: round(v * 0.55)) for c in o.split()[:3]] + [o.getchannel('A')])
        im.alpha_composite(o, (0 if stanga else 1920 - o.width, 130))
    strat = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(strat).rounded_rectangle((146, 750, 1774, 1044), 18, (18, 12, 7, 184))
    im.alpha_composite(strat)

    def piesa(f, w, h):
        return Image.open(j(rama, f)).convert('RGBA').resize((round(w), round(h)), Image.LANCZOS)

    im.alpha_composite(piesa('ui_dialog.png', 1640, 430 * k), (140, 744))
    orn = piesa('ui_dialog_ornament.png', 285 * k, 83 * k)
    im.alpha_composite(orn, (960 - orn.width // 2, 740 - orn.height // 2))
    placa = piesa('ui_nume.png', 739 * k, 112 * k)
    im.alpha_composite(placa, (176, 744 - placa.height // 2))
    sag = piesa('ui_dialog_sageata.png', 208 * k, 80 * k)
    im.alpha_composite(sag, (1780 - 26 - sag.width, 1050 - 14 - sag.height))
    d = ImageDraw.Draw(im)
    fonturi = j(os.environ.get('WINDIR', 'C:/Windows'), 'Fonts')
    d.text((176 + placa.width / 2, 744), nume, crem, ImageFont.truetype(j(fonturi, 'georgiab.ttf'), 28), anchor='mm')
    f, rand, y = ImageFont.truetype(j(fonturi, 'georgia.ttf'), 32), '', 794
    for cuv in text.split() + [None]:
        if cuv is None or f.getlength(f'{rand} {cuv}') > 1540:
            d.text((190, y), rand, crem, f)
            rand, y = cuv, y + 45
        else:
            rand = f'{rand} {cuv}'.strip()
    return im.convert('RGB')


def p43():
    ai = [('Tessa, la casa mesagerilor', 'posta_nou.txt', '10', 'arcasa_normal', 'Tessa', '„Mergeți spre Altaris? Fratele meu, Colm, a plecat într-acolo după seceriș, cu vestea despre orci. N-a mai venit.”'),
          ('Dobromir, la conac, supărat', 'conac_nou.txt', '12', 'boier_suparat', 'Boierul Dobromir', '„De trei ori am trimis mesageri spre Altaris, cu vestea despre orci. Niciunul nu s-a întors: drumul mare e pândit.”'),
          ('Odo, la grajduri', 'grajduri_nou.txt', '10', 'grajdar_normal', 'Bătrânul Odo', '„Caii regelui sunt cei mai buni de pe drumul mare. Dar de câteva nopți nu se mai liniștesc deloc.”'),
          ('Frida, la țarc, tristă', 'tarc_nou.txt', '10', 'crescatoare_trist', 'Frida', '„Era promis orcilor. La primăvară vin după el.”'),
          ('Berta, în sala hanului', 'han_sala_nou.txt', '20', 'hangita_normal', 'Berta', '„Mâncare pentru drum? Un pat? Sau vești?”')]
    c = [{'eticheta': e, 'imagine': dialog(loc(j(NOU, f), o), j(PT, p + '.png'), n, t)} for e, f, o, p, n, t in ai]
    c.append({'eticheta': 'Baum: Agnes, la tavernă', 'imagine': dialog(loc(j(BAUM, 'taverna.txt'), '13', umbre=False), j(ACT1, 'agnes_zambet.png'), 'Agnes', 'Vale! Ce-ți pun?')})
    foaie(43, 'in_dialog', c, 'În dialog, cum le arată jocul: portretul la 88% din ecran, lângă Vale, sub chenarul Actului 1', 2, 1270)


def acum(fisier, o, cx, cy, semne=(), w=720, h=480):
    return bucata(loc(j(NOU, fisier), o, semne), cx, cy, w, h)


def p44():
    w, h = 720, 480
    ai = [('Tessa', 'loc_tessa', 'posta_nou.txt', '10', 0.2292, 0.7315, 'stătea cu fața la noi, lângă ținte', 'trage: săgeata pe coardă, ochii la țintă',
           ('Baum: Finn, pe câmp', 'campuri.txt', '10', 0.24, 0.55)),
          ('Frida', 'loc_frida', 'tarc_nou.txt', '10', 0.47, 0.60, 'poza pentru noi, cu un zâmbet', 'aruncă grăunțe, cu ochii la treabă',
           ('Baum: Issem, pe câmp', 'campuri.txt', '10', 0.12, 0.58)),
          ('Odo, la masă', 'loc_odo_masa', 'han_sala_nou.txt', '20', 0.385, 0.66, 'un bust pus pe masă', 'aplecat peste strachină, cu brațele pe masă',
           ('Baum: Bram, la tavernă', 'taverna_parter.txt', '13', 0.7148, 0.62)),
          ('Odo, la grajduri', 'loc_odo_murg', 'grajduri_nou.txt', '10', 0.27, 0.66, 'soarele îi venea din stânga', 'soarele vine din dreapta, ca la cai',
           ('Baum: Bram, la nicovală', 'fierar.txt', '10', 0.718, 0.72)),
          ('Dobromir', 'loc_dobromir', 'conac_nou.txt', '12', 0.475, 0.76, 'soarele îi venea din stânga', 'soarele vine din dreapta, ca pe conac',
           ('Baum: Hagen, la tavernă', 'taverna.txt', '13', 0.4469, 0.80))]
    c = []
    for n, v, f, o, x, y, a, b, (e, bf, bo, bx, by) in ai:
        c += [{'eticheta': f'{n}, înainte', 'imagine': j(INAINTE, v + '.jpg'), 'nota': a},
              {'eticheta': f'{n}, acum', 'imagine': acum(f, o, x, y), 'nota': b},
              {'eticheta': e, 'imagine': bucata(loc(j(BAUM, bf), bo, umbre=False), bx, by, w, h)}]
    foaie(44, 'dupa_judecata_oamenii', c, 'După judecată, pixel cu pixel la 1920×1080: înainte, acum și perechea din Baum', 3, w)


def p45():
    w, h = 720, 480
    ai = [('Calul Tessei', 'loc_cal', 'posta_nou.txt', '10', 0.89, 0.80, (), 'picioarele dispăreau înainte de lemn; pătura, prea tare colorată',
           'picioarele se opresc în lemn; pătura, potolită'),
          ('Zimbracul tânăr', 'loc_zimbrac', 'tarc_nou.txt', '10', 0.75, 0.55, (), 'mai deschis decât turma, fără umbre adânci',
           'în lumina turmei; blana de la copite rămâne crem, ca la ea'),
          ('Zimbracul înșeuat, seara', 'loc_zimbrac_inseuat', 'tarc_nou.txt', '18:50', 0.70, 0.62, ('dar_promis',),
           'prea portocaliu; o dungă de iarbă între el și poartă', 'în lumina turmei, chiar în spatele porții')]
    c = []
    for n, v, f, o, x, y, s, a, b in ai:
        c += [{'eticheta': f'{n}, înainte', 'imagine': j(INAINTE, v + '.jpg'), 'nota': a},
              {'eticheta': f'{n}, acum', 'imagine': acum(f, o, x, y, s), 'nota': b}]
    foaie(45, 'dupa_judecata_animalele', c, 'După judecată: animalele, pixel cu pixel la 1920×1080', 2, w)


def p46():
    ai = [('arcasa_normal', 'Tessa', None, None, 'întoarsă spre marginea ecranului', 'întoarsă spre Vale; antebrațul din stânga, întreg'),
          ('arcasa_speriat', 'Tessa speriată, de aproape', (330, 60, 690, 420), (190, 60, 550, 420), 'irisul, tras în oval', 'irisul, rotund'),
          ('crescatoare_normal', 'Frida, de aproape', (200, 90, 620, 510), (200, 90, 620, 510), 'pielea, cu dungi vălurite, ca de la un filtru', 'dungile s-au dus; se văd porii'),
          ('crescatoare_trist', 'Frida tristă, de aproape', (200, 90, 620, 510), (200, 90, 620, 510), 'la fel', 'la fel')]
    c = []
    for p, n, ca, cb, a, b in ai:
        for cale, cutie, et, nota in ((j(INAINTE, f'portret_{p}.png'), ca, 'înainte', a), (j(PT, p + '.png'), cb, 'acum', b)):
            im = Image.open(cale).convert('RGBA')
            c.append({'eticheta': f'{n}, {et}', 'imagine': im.crop(cutie) if cutie else im, 'inaltime': 640, 'nota': nota})
    foaie(46, 'dupa_judecata_portretele', c, 'După judecată: portretele, înainte și acum (lângă ale Actului 1: planșa 38)', 4, 640)


if __name__ == '__main__':
    for n in sys.argv[1:] or [str(n) for n in range(34, 47)]:
        globals()['p' + n]()
