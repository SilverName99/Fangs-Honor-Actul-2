"""Puts the hamlet made like Baum (Surse/Satuc/nou) into the game's sources, and takes it back out.

    python Surse/Satuc/nou/satuc_aplica.py <project root>                      a trial: says what it would do, writes nothing
    python Surse/Satuc/nou/satuc_aplica.py <project root> --scrie              does it
    python Surse/Satuc/nou/satuc_aplica.py <project root> --inapoi [--scrie]   the way back, to the hamlet of before
    ... --fara-texte    leaves the talks' changed lines out (the fountain's talk stays: its place on the map needs it)
    ... --fara="words"  leaves out the changes with these words in their name (as the trial prints it), for a place that another
                        pack has changed meanwhile: do that one by hand (integrare.md, part B); it can be given several times
    ... --peste         also writes over a spec or a picture that is neither the old one nor the new one

What it does, in this order (the same, in words, with every exact line: Surse/Satuc/nou/integrare.md):
    1. checks the new pictures (all there, each of its size, with or without transparency);
    2. copies every file it is going to change into _teste/satuc_inainte/ (on this PC only, never in git);
    3. moves the present pictures of the map and of the places to Surse/Satuc/vechi2/ and copies the new ones in their place;
    4. writes the hamlet's seven specs from Surse/Satuc/nou/*_nou.txt, with the paths of their new home, and its walkers' file;
    5. adds the rows of sat.txt, program.txt, portrete.txt and discutii.txt, and the picture of the hamlet's card;
    6. makes the two changes in the code: the shadow under people's feet, and the night that no longer lets the day through;
    7. brings the hamlet's README up to date (its table, and that the new pictures are in the game).

It never deletes a picture and never runs git, Unity or the image tools. Every place in a text file must be found exactly
once: if one is not, it says which, and nothing at all is written. What is there already is said and left alone, so it can
be run again. Needs nothing but Python.
"""
import filecmp
import hashlib
import os
import shutil
import struct
import sys

sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding='utf-8')

NOU, VIU, VECHI = 'Surse/Satuc/nou', 'Surse/Satuc', 'Surse/Satuc/vechi2'
COPIE, SCOASE, GATA = '_teste/satuc_inainte', '_teste/satuc_inainte/scoase', '_teste/satuc_inainte/COPIAT.txt'
ART, PORTRETE = 'Assets/Art/Satuc', 'Assets/Art/Dialog/Portrete'

# ------------------------------------------------------------------------------------------------ the pictures
# the new ones: size, and whether they are transparent (all the pieces, the people, the portraits)
HARTA = {
    'harta_goala': (1920, 1080), 'harta_goala_noapte': (1920, 1080), 'harta_intreaga': (1920, 1080),
    'piesa_conac': (929, 551), 'piesa_conac_noapte': (929, 551), 'piesa_fantana': (533, 335), 'piesa_fantana_noapte': (533, 335),
    'piesa_grajduri': (1003, 583), 'piesa_grajduri_noapte': (1003, 583), 'piesa_han': (1681, 1228), 'piesa_han_noapte': (1681, 1228),
    'piesa_han_noapte_luminata': (1681, 1228), 'piesa_posta': (647, 475), 'piesa_posta_noapte': (647, 475),
    'piesa_tarc': (1336, 540), 'piesa_tarc_noapte': (1336, 540),
}
ZONE = {n: (1920, 1080) for n in (
    'han', 'han_noapte', 'han_noapte_luminat', 'posta', 'posta_noapte', 'grajduri', 'grajduri_noapte', 'grajduri_noapte_devreme',
    'grajduri_sub_noapte', 'tarc', 'tarc_noapte', 'tarc_noapte_devreme', 'tarc_sub_noapte', 'conac', 'conac_noapte', 'han_sala')}
OAMENI = {
    'arcasa_tinte': (668, 1238), 'arcasa_vatra': (1763, 858), 'boier_trepte': (359, 979), 'cal_arcasa': (304, 284),
    'crescatoare_gard': (559, 999), 'grajdar_masa': (526, 972), 'grajdar_tesala': (620, 1000), 'hangita_matura': (763, 1201),
    'hangita_tejghea': (440, 998), 'murg_sa': (74, 107), 'zimbrac_inseuat': (1322, 1190), 'zimbrac_inseuat_tarc': (1304, 1064),
    'zimbrac_inseuat_tarc_amurg': (1304, 1064), 'zimbrac_inseuat_tarc_noapte': (1304, 1064), 'zimbrac_tanar': (1321, 1191),
    'zimbrac_tanar_tarc': (1275, 1114),
}
FETE = {
    'arcasa': ('normal', 'zambet', 'trist', 'speriat', 'suparat'), 'boier': ('normal', 'trist', 'suparat'),
    'hangita': ('normal', 'trist'), 'grajdar': ('normal', 'trist'), 'crescatoare': ('normal', 'trist'),
}
MARIME_FETE = {'arcasa': (884, 896), 'boier': (698, 956), 'hangita': (1293, 1745), 'grajdar': (822, 900), 'crescatoare': (858, 881)}

NOI = ([('harta/' + n, m, not n.startswith('piesa')) for n, m in HARTA.items()] + [('zone/' + n, m, True) for n, m in ZONE.items()]
       + [('oameni/' + n, m, False) for n, m in OAMENI.items()]
       + [(f'portrete/{c}_{e}', MARIME_FETE[c], False) for c, es in FETE.items() for e in es])

# the present ones, which go to vechi2/ (the people's old drawings stay: the recipes in nou/ start from them)
VECHI_IMG = ['harta/' + n for n in ('harta', 'harta_gen', 'harta_noapte', 'harta_noapte_gen')] + \
    ['zone/' + n for n in ('conac', 'conac_noapte', 'grajduri', 'grajduri_noapte', 'han', 'han_noapte', 'posta', 'posta_noapte', 'tarc', 'tarc_noapte')]

# the hamlet's picture on its card, on the sector's map: (the new one, where it goes, where the old one is kept)
CARD = [
    (f'{NOU}/harta/harta_intreaga_card.png', 'Surse/Revizie25dec/locuri/satuc.png', f'{VECHI}/locuri/satuc.png'),
    (f'{NOU}/harta/harta_intreaga.png', 'Surse/Revizie25dec/locuri/mari/satuc.png', f'{VECHI}/locuri/satuc_mare.png'),
    (f'{NOU}/harta/harta_intreaga_card.png', 'Assets/Resources/Locuri/satuc.png', f'{VECHI}/locuri/satuc.png'),
]

# ------------------------------------------------------------------------------------------------ the specs
REFACUT = """# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
"""
SPEC = {   # the live file: (from, the sha1 of the file it replaces, on 25 December 2026, its new head)
    'satuc': ('satuc_nou.txt', '9040758f97d34ca8bec2fd49dea61d13a7a67650', """\
# Rast, sătucul cu cai (Actul 2; jocul_nou.md, „Actul 2: drumul spre Altaris”): stația de cai a regelui de pe drumul mare,
# la vreo 10 zile de mers de Baum, la marginea de apus a Sectorului 7.
# Refăcut ca Baumul (cerut de autor, 22 decembrie 2026): harta goală și șase piese puse peste ea. Formatul e în capul lui
# Surse/Baum/harta.txt; cum s-a făcut fiecare imagine, în Surse/Satuc/nou/README.md; harta de dinainte, în
# Surse/Satuc/vechi2/. Viața ei (drumurile oamenilor, găinile) e în satuc.aranjare.txt.
# Locurile, oamenii, discuțiile și misiunile sunt PROVIZORII (propuse de Claude, de hotărât de autor).
# Se ajunge de pe harta sectorului (Sectorul 7, „Rast”); iconița cu harta zonei duce înapoi acolo.
"""),
    'han': ('han_nou.txt', 'bcf5a20dd38876461ae2707e399727bf94c2a071', """\
# Hanul de la drumul mare (sătucul cu cai; PROVIZORIU, propus de Claude). Berta vinde rații pentru drum, dă un pat pentru o
# noapte și știe veștile drumului (Surse/Satuc/discutii.txt); de la 11 e în sală (han_sala.txt).
""" + REFACUT),
    'posta': ('posta_nou.txt', 'd0970441b6226b0316daf12289ba275a3671c7fb', """\
# Casa mesagerilor (sătucul cu cai; PROVIZORIU, propus de Claude): de aici pleacă mesagerii regelui spre Altaris. Lângă ușă,
# tabla cu numele lor. Arcașa (idee a autorului, încă de hotărât) trage cu arcul în ținte.
""" + REFACUT),
    'grajduri': ('grajduri_nou.txt', 'd7a9d2e9a27336330e531bbf5d1d2ed3af886dc1', """\
# Grajdurile regelui (sătucul cu cai; PROVIZORIU, propus de Claude): caii mesagerilor. Grăjdarul; noaptea, la gardul din
# față, se poate pândi ce sperie caii (misiunea „Caii neliniștiți”, Surse/Satuc/misiuni.txt).
""" + REFACUT),
    'tarc': ('tarc_nou.txt', '2d8b028e13dff9aa8a4d437ce578f46425622d3d', """\
# Țarcul zimbracilor (sătucul cu cai; PROVIZORIU, propus de Claude): zimbracii (decis de autor: animalul pe care merg doi)
# și șopronul cu șaua pentru doi. Crescătoarea de zimbraci.
""" + REFACUT),
    'conac': ('conac_nou.txt', '3cd21188187c759f62ee7c52527b5fe6deac8888', """\
# Curtea boierului (sătucul cu cai; PROVIZORIU, propus de Claude): conacul, cu boierul. Kaia și Ember nu mai sunt aici
# (decis de autor, 19 decembrie 2026): au plecat la Străjeri din Baum.
""" + REFACUT),
    'han_sala': ('han_sala_nou.txt', None, """\
# Sala hanului (sătucul cu cai; vedere nouă, PROVIZORIE, propusă de Claude): se intră pe ușa din stânga a hanului, până la
# 23. Berta e la tejghea, iar seara vin Odo și Tessa. E luminată de vatră și de lumânări: noaptea rămâne cum e pictată, ca
# sala tavernei.
""" + REFACUT),
}
ARANJARE = ('satuc_nou.aranjare.txt', f'{VIU}/satuc.aranjare.txt', ' La integrare, fișierul devine Surse/Satuc/satuc.aranjare.txt.')

# ------------------------------------------------------------------------------------------------ the changes in text files
# (the file, what it is, the text of now, the text of after); a changed talk is marked with 'texte'
F_SAT, F_PRO, F_POR, F_DIS = 'Surse/Baum/sat.txt', 'Surse/Baum/program.txt', 'Surse/Dialog/portrete.txt', f'{VIU}/discutii.txt'
F_CIT = f'{VIU}/README.md'
F_CON, F_PER, F_ZIN = 'Tools/unity/SatBuilder.cs', 'Assets/Scripts/Sat/PersonajSat.cs', 'Assets/Scripts/Sat/ZiNoapte.cs'


def dupa(rand, noi):
    """New lines right after one that is there."""
    return rand, rand + noi


R_CONAC = 'view=conac|Curtea boierului|satuc|Surse/Satuc/conac.txt|Assets/Art/Satuc/Conac|0\n'
R_SUNET = ('sound=han|Assets/Audio/Baum/ambianta/sat_zi.mp3|Assets/Audio/Baum/ambianta/sat_noapte.mp3|1|0.8|0|0|'
           'Assets/Audio/Baum/ambianta/taverna_muzica.mp3|0.35\n')
R_HAN = 'p=han|06:00|23:00|Berta e la han: rații, un pat, vești.\n'
R_BANCA = '# ---- Banca hanului: se așteaptă, fără bani (și noaptea, când hanul e închis) ----\n'
R_ORC = 'portret=orc|ranit|Orc normal/Orc normal lovit portret.png\n'
R_ODO = ('discutie=grajdar|grajdar|fara=misiune:caii|Bătrânul Odo|Bătrânul Odo, grăjdarul, perie un cal murg, fără grabă. „Caii regelui sunt '
         'cei mai buni de pe drumul mare. Dar de câteva nopți nu se mai liniștesc deloc.”\n')
R_TESSA = ('discutie=arcasa|arcasa|fara=misiune:mesagerul|Tessa|Tessa trage cu arcul în țintele de paie; săgețile se strâng toate în mijloc. Când '
           'ne vede, coboară arcul. „Mergeți spre Altaris? Fratele meu, Colm, a plecat într-acolo după seceriș, cu vestea despre orci. N-a mai '
           'venit.”\n')
R_RAMAS = 'discutie=arcasa_ramas|arcasa|semn=arcasa_ramane|Tessa|Trage mai departe în ținte, fără să se oprească. Toate săgețile, în mijloc.\n'

SCHIMBARI = [
    (F_SAT, "the inn's hall, a view of its own", *dupa(R_CONAC, 'view=han_sala|Sala hanului|han|Surse/Satuc/han_sala.txt|Assets/Art/Satuc/HanSala|1\n')),
    (F_SAT, "the hall's sound: the fire, and the music one already hears from the yard, a little louder", *dupa(
        R_SUNET, 'sound=han_sala|Assets/Audio/Baum/ambianta/casa.mp3|Assets/Audio/Baum/ambianta/casa.mp3|1|1|0|0|'
                 'Assets/Audio/Baum/ambianta/taverna_muzica.mp3|0.5\n')),

    (F_PRO, 'who is at the inn, in the yard and in the hall', *dupa(R_HAN, '''\
p=han|19:00|21:00|Bătrânul Odo mănâncă în sală.|fara=dar_promis
p=han|19:00|21:00|Bătrânul Odo mănâncă în sală.|semn=dar_promis,cal
p=han|19:00|22:00|Tessa e în sală, lângă vatră.
p=han_sala|11:00|23:00|Berta e la tejghea
p=han_sala|19:00|21:00|Bătrânul Odo mănâncă la masa cea lungă|fara=dar_promis
p=han_sala|19:00|21:00|Bătrânul Odo mănâncă la masa cea lungă|semn=dar_promis,cal
p=han_sala|19:00|22:00|Tessa își drege săgețile lângă vatră
p=han_sala|23:00|06:00|Hanul e închis
''')),
    (F_PRO, 'Odo leaves the stables at 19 (at 21 while he waits to give the horse, pack c5)',
     'p=grajduri|05:00|21:00|Bătrânul Odo e la grajduri.\n',
     'p=grajduri|05:00|19:00|Bătrânul Odo e la grajduri.\np=grajduri|19:00|21:00|Bătrânul Odo e la grajduri.|semn=dar_promis;fara=cal\n'),

    (F_POR, 'the five people of the hamlet', *dupa(R_ORC, '''
# Oamenii sătucului (25 decembrie 2026): din desenele lor, cu Tools/img/om_la_loc.py; rețetele, în Surse/Satuc/nou/portrete
''' + ''.join(f'portret={c}|{e}|Surse/Satuc/portrete/{c}_{e}.png\n' for c, es in FETE.items() for e in es))),

    (F_DIS, 'the well at the crossroads (its place on the new map opens this talk)', R_BANCA, '''\
# ---- Fântâna de la răscruce (harta sătucului, refăcută ca Baumul) ----
discutie=fantana|fantana||Fântâna de la răscruce|Jgheabul e lung, făcut pentru zece cai deodată. Apa abia îi acoperă fundul. Lângă el stă un stâlp gros, cu un belciug de fier și cu fâșii de pânză roșie, decolorate de ploi. De el atârnă un răboj crestat, cu semnele puse două câte două.
optiune=fantana|Pleacă||||

''' + R_BANCA),

    ('Surse/Revizie25dec/pregateste.py', "the card's picture comes from the new map",
     "'satuc': ('proiect:Surse/Satuc/harta/harta.png', None, None),", "'satuc': ('proiect:Surse/Satuc/harta/harta_intreaga.png', None, None),"),
    ('Surse/Revizie25dec/locuri/README.md', "the card's picture, in its table",
     'harta sătucului din joc (`Surse/Satuc/harta/harta.png`), micșorată',
     'harta sătucului din joc, cu piesele pe ea (`Surse/Satuc/harta/harta_intreaga.png`), micșorată'),
    (f'{NOU}/oameni/cal_arcasa.txt', "the recipe of Tessa's horse reads the old inn's picture from its new folder",
     '(Surse/Satuc/zone/han.png)', '(Surse/Satuc/vechi2/zone/han.png)'),
]

TEXTE = [
    (F_DIS, 'Berta, in the yard and at the counter', 'Berta, hangița, ne iese în prag cu o pâine caldă. „', 'Berta, hangița, își șterge mâinile de șorț. „'),
    (F_DIS, 'Frida throws grain from the bucket on her arm', 'toarnă grăunțe în jgheab și ne măsoară din ochi, peste gard.',
     'aruncă grăunțe în iarbă și ne măsoară din ochi, peste gard.'),
    (F_DIS, 'the bucket hangs from her arm', 'peste gard, cu găleata de grăunțe în brațe.', 'peste gard, cu găleata de grăunțe pe braț.'),
    (F_DIS, 'the horses eat at the trough', 'Caii pasc liniștiți. Pe lângă gard,', 'Caii sunt liniștiți. Pe lângă gard,'),
    (F_DIS, 'Odo, at the stables and at the table', 'Bătrânul Odo ridică o copită și o curăță cu grijă. „', 'Bătrânul Odo dă din cap, mai mult pentru el. „'),
    (F_DIS, 'Odo at the table, in the evening', R_ODO, '''\
# (de la 19 la 21 mănâncă în sala hanului; cât ne așteaptă cu calul, rămâne la grajduri)
discutie=grajdar_la_masa|grajdar|fara=misiune:caii,dar_promis;ora=19-21|Bătrânul Odo|Bătrânul Odo, grăjdarul, mănâncă încet, aplecat peste strachină. „Caii regelui sunt cei mai buni de pe drumul mare. Dar de câteva nopți nu se mai liniștesc deloc.”
optiune=grajdar_la_masa|Ce îi sperie?|||misiune=caii|„Nu știu. Ceva vine noaptea pe la gardul cailor. Câinii latră, apoi tac de tot, și asta mă sperie mai tare. Dacă aveți ochi buni, veniți după ce se întunecă.”|
optiune=grajdar_la_masa|La revedere.||||
''' + R_ODO),
    (F_DIS, 'Tessa by the hearth, in the evening', R_TESSA, '''\
# (de la 19 la 22 stă în sala hanului, lângă vatră)
discutie=arcasa_la_vatra|arcasa|fara=misiune:mesagerul;ora=19-22|Tessa|Tessa stă jos, lângă vatră, și își drege săgețile, pană cu pană. Când ne vede, lasă săgeata din mână. „Mergeți spre Altaris? Fratele meu, Colm, a plecat într-acolo după seceriș, cu vestea despre orci. N-a mai venit.”
optiune=arcasa_la_vatra|Ce s-a întâmplat cu el?|||misiune=mesagerul|„Asta vreau să aflu. Berta, hangița, știe când a plecat, iar pe tabla mesagerilor e scris tot drumul lui.”|
optiune=arcasa_la_vatra|La revedere.||||
''' + R_TESSA),
    (F_DIS, 'Tessa by the hearth, if she stays behind', R_RAMAS, '''\
discutie=arcasa_ramas_la_vatra|arcasa|semn=arcasa_ramane;ora=19-22|Tessa|Își vede mai departe de săgeți, fără să ridice ochii.
optiune=arcasa_ramas_la_vatra|La revedere.||||
''' + R_RAMAS),
]

DOC = [
    (F_CIT, 'the hamlet made like Baum is in the game',
     '**Sătucul refăcut „ca Baumul”** (imagini noi, 24 decembrie 2026; propus de Claude) se pregătește în `nou/` și **nu e încă în joc**: '
     'jocul folosește imaginile descrise aici. Cum intră: `nou/integrare.md`.',
     '**Sătucul e refăcut „ca Baumul”** (cerut de autor, 22 decembrie 2026; imaginile, alese de Claude): o hartă goală cu șase piese, cinci '
     'locuri de aproape, sala hanului, oamenii la treabă și portretele lor. Cum s-a făcut fiecare imagine: `nou/README.md`. Cum a intrat în '
     'joc și cum se scoate: `nou/integrare.md`. Imaginile de dinainte sunt în `vechi2/`.'),
    (F_CIT, 'the table: Berta in the yard', '| Hanul de la drumul mare | `han.txt` | Berta, hangița, 6–23 |',
     '| Hanul de la drumul mare | `han.txt` | Berta, hangița, 6–11 (apoi în sală) |'),
    (F_CIT, 'the table: the hall, and Tessa', '| Casa mesagerilor | `posta.txt` | Tessa, arcașa, 7–19 |',
     '| Sala hanului | `han_sala.txt` | Berta, 11–23, la tejghea; Odo, 19–21, la masă; Tessa, 19–22, lângă vatră | ca la han; se intră pe ușa '
     'din stânga a hanului, iar de la 23 la 6 e încuiată |\n| Casa mesagerilor | `posta.txt` | Tessa, arcașa, 7–19 (apoi în sală) |'),
    (F_CIT, 'the table: Odo', '| Bătrânul Odo, grăjdarul, 5–21 | misiunea cailor; noaptea (21–5), la gardul țarcului, se pândesc urmele |',
     '| Bătrânul Odo, grăjdarul, 5–19 (apoi la masă, în sală) | misiunea cailor; noaptea (21–5), la gardul cailor, se pândesc urmele |'),
    (F_CIT, 'the table: the well and the road west', *dupa(
        '| Curtea boierului | `conac.txt` | Boierul Dobromir, 8–20 | calul, zimbracul și scrisoarea |\n',
        '| Fântâna de la răscruce | pe hartă | nimeni | jgheabul și stâlpul birului, la clic |\n'
        '| Drumul mare, spre apus | pe hartă | nimeni | încă nimic: de aici se va pleca spre Altaris |\n')),
    (F_CIT, 'which pictures the old part is about', '## Arta\n\n- **Harta**: `harta/harta.png`',
     '## Arta\n\n**În joc sunt imaginile refăcute ca în Baum** (`nou/README.md`, cu rețetele și creditele lor). Ce urmează, până la „Fără '
     'Kaia”, e istoria celor de dinainte, care sunt acum în `vechi2/`.\n\n- **Harta**: `harta/harta.png`'),
    (F_CIT, "the bench's outline", 'are conturul tras pe imaginea de acum a hanului. La hanul nou, din `nou/`, conturul se trage din nou.',
     'are conturul tras pe hanul nou.'),
]

COD = [
    (F_CON, 'umbra_om=, in the list of what a spec may hold', *dupa(
        '    //   personaj=<id>|<picture>|<x>|<y>|<scale>|<from>|<to>         someone there by the hours of their day (PersonajSat)\n', '''\
    //   umbra_om=<personaj id>|<x>|<y>|<width>|<opacity>            the shadow under their feet: its middle and its width, parts of
    //                                                               the screen, and how dark (as in Photoshop); width 0 = none
''')),
    (F_CON, "the shadow under people's feet", '''\
            ps.cere = cere;
            // a room with no night picture stays as lit as it is painted (the taproom, the shop): so do its people
''', '''\
            ps.cere = cere;
            var ub = All(spec, "umbra_om").Select(F).FirstOrDefault(x => x[0] == f[0]);
            if (ub != null && P(ub[3]) > 0f)
            {
                var um = new GameObject("Umbra");
                um.transform.SetParent(picioare.transform, false);
                um.transform.position = Lume(P(ub[1]), P(ub[2]));
                var us = um.AddComponent<SpriteRenderer>();
                us.sprite = Efect("umbra", new Vector2(0.5f, 0.5f));
                us.sortingOrder = 19;   // under all the people (20)
                float latUmbra = P(ub[3]) * 2f * LatimeJumatate;
                var mu = us.sprite.bounds.size;
                um.transform.localScale = new Vector3(latUmbra / Mathf.Max(0.001f, mu.x), latUmbra * 0.2f / Mathf.Max(0.001f, mu.y), 1f);
                ps.umbra = us;
                ps.umbraTarie = P(ub[4]);
            }
            // a room with no night picture stays as lit as it is painted (the taproom, the shop): so do its people
'''),
    (F_PER, 'the shadow is not one of the pictures', '''\
        void Awake()
        {
            m_S = GetComponentsInChildren<SpriteRenderer>(true);
        }
''', '''\
        [Tooltip("Umbra de sub tălpi (umbra_om= în fișierul locului); gol = fără.")]
        public SpriteRenderer umbra;
        [Tooltip("Cât de neagră e umbra ziua (0..1), cum s-ar vedea în Photoshop; noaptea, cu o treime mai slabă.")]
        public float umbraTarie = 0.42f;

        void Awake()
        {
            m_S = System.Array.FindAll(GetComponentsInChildren<SpriteRenderer>(true), s => s != umbra);
        }
'''),
    (F_PER, 'the shadow comes and goes with them, black', '''\
                s.color = c;
                s.enabled = m_A > 0.002f;
            }
        }
''', '''\
                s.color = c;
                s.enabled = m_A > 0.002f;
            }
            if (umbra == null) return;
            // weaker in the dark; in a room that has no night picture (noaptea = white), the same all day
            float tarie = umbraTarie * (noaptea == Color.white ? 1f : 1f - 0.35f * TimpSat.Noapte);
            umbra.color = new Color(0f, 0f, 0f, FangsHonor.Interfata.FonturiActul1.Voal(tarie) * m_A);
            umbra.enabled = m_A > 0.002f;
        }
'''),
    (F_ZIN, 'one night takes the place of another without the day showing through', '''\
            Alfa(noapte, n * m_Pondere[0] * vad);
            for (int i = 0; i < variante.Count; i++)
                Alfa(variante[i].imagine, n * m_Pondere[i + 1]);
''', '''\
            // the variants lie over the night's picture, the later ones on top; while one fades into another, each gets what the ones
            // over it leave, so that together they cover the day as much as the night has come (it used to flash through them)
            float deasupra = 0f;
            for (int i = variante.Count - 1; i >= 0; i--)
            {
                float a = n * m_Pondere[i + 1];
                Alfa(variante[i].imagine, a / Mathf.Max(0.001f, 1f - deasupra));
                deasupra += a;
            }
            Alfa(noapte, n * m_Pondere[0] / Mathf.Max(0.001f, 1f - deasupra) * vad);
'''),
]


# ------------------------------------------------------------------------------------------------ the work
class Plan:
    """Everything is worked out first; it is written only if nothing is wrong."""

    def __init__(self, root, peste, fara=()):
        self.root, self.peste, self.fara = root, peste, fara
        self.text, self.capat, self.schimbate = {}, {}, []      # text files: in memory, their line ends, the changed ones
        self.muta, self.copiaza, self.rau, self.nota = [], [], [], []
        self.facut = self.era = 0

    def c(self, f):
        return os.path.join(self.root, *f.split('/'))

    def are(self, f):
        return os.path.exists(self.c(f))

    def la_fel(self, a, b):
        return self.are(a) and self.are(b) and filecmp.cmp(self.c(a), self.c(b), shallow=False)

    def t(self, f):
        if f not in self.text:
            s = open(self.c(f), encoding='utf-8', newline='').read()
            self.capat[f] = '\r\n' if s.count('\r\n') == s.count('\n') and '\n' in s else '\n'
            self.text[f] = s.replace('\r\n', '\n')
        return self.text[f]

    def pune(self, f, s):
        self.text[f] = s
        self.capat.setdefault(f, '\n')
        if f not in self.schimbate:
            self.schimbate.append(f)

    def schimba(self, f, ce, acum, apoi):
        if any(x and x in ce for x in self.fara):
            print(f'  LEFT OUT: {f}: {ce}')
            return
        if not self.are(f):
            self.rau.append(f'{f} is not there ({ce})')
            return
        s = self.t(f)
        if s.count(apoi) == 1 and (acum in apoi or acum not in s):
            self.era += 1
            print(f'  already: {f}: {ce}')
        elif s.count(acum) == 1:
            self.pune(f, s.replace(acum, apoi))
            self.facut += 1
            print(f'  change:  {f}: {ce}')
        else:
            self.rau.append(f'{f}: {ce}: the place was found {s.count(acum)} times: {acum.strip()[:110]!r} '
                            f'(do this one by hand, integrare.md part B, then run again with --fara="{ce[:40]}")')


def cap_png(cale):
    b = open(cale, 'rb').read(33)
    return struct.unpack('>II', b[16:24]) + (b[25],) if b[:4] == b'\x89PNG' else (0, 0, 0)


def spec_nou(p, nume):
    """The text of a live spec: its own head, then the rows of the new one, with the paths of their new home. The comments keep
    theirs: they name the recipes, which stay in nou/."""
    din, _, cap = SPEC[nume]
    s = p.t(f'{NOU}/{din}')
    s = s[s.index('\nfundal=') + 1:]
    return cap + '\n'.join(r if r.startswith('#') else r.replace(NOU + '/', VIU + '/') for r in s.split('\n'))


def inainte(p, texte):
    print('The new pictures')
    for n, (w, h), opac in NOI:
        f = f'{NOU}/{n}.png'
        if not p.are(f):
            p.rau.append(f'{f} is not there')
        elif cap_png(p.c(f)) != (w, h, 2 if opac else 6):
            p.rau.append(f'{f} is {cap_png(p.c(f))}, not {(w, h, 2 if opac else 6)} (width, height, 2 = opaque, 6 = transparent)')
    card = cap_png(p.c(CARD[0][0])) if p.are(CARD[0][0]) else None
    if card != (800, 450, 2):
        p.rau.append(f'{CARD[0][0]} is {card}, not (800, 450, 2)')

    muta = set()
    for n in VECHI_IMG:
        a, b = f'{VIU}/{n}.png', f'{VECHI}/{n}.png'
        if p.are(b):
            p.era += 1
        elif p.are(a):
            p.muta.append((a, b))
            muta.add(a)
        else:
            p.rau.append(f'{a}: not there, and not in {VECHI} either')
    for n, _, _ in NOI:
        a, b = f'{NOU}/{n}.png', f'{VIU}/{n}.png'
        if p.are(b) and b not in muta:
            if p.la_fel(a, b):
                p.era += 1
                continue
            if not p.peste:
                p.rau.append(f'{b} is there and is not the picture of nou/ (--peste writes over it)')
                continue
        p.copiaza.append((a, b))
    for a, b, v in CARD:
        if p.la_fel(a, b):
            p.era += 1
            continue
        if not p.are(b):
            p.rau.append(f'{b} is not there')
            continue
        if not p.are(v) and (b, v) not in p.copiaza and all(x[1] != v for x in p.copiaza):
            p.copiaza.append((b, v))                         # the old card, kept
        p.copiaza.append((a, b))
    print(f'  {len(p.muta)} old pictures to move to {VECHI}/, {len(p.copiaza)} pictures to copy, {p.era} already in their place')

    print('The specs')
    for nume, (din, sha, _) in SPEC.items():
        f = f'{VIU}/{nume}.txt'
        if not p.are(f'{NOU}/{din}'):
            p.rau.append(f'{NOU}/{din} is not there')
            continue
        s = spec_nou(p, nume)
        if p.are(f):
            v = p.t(f)
            if v == s:
                p.era += 1
                print(f'  already: {f}')
                continue
            if hashlib.sha1(v.encode('utf-8')).hexdigest() != sha and not p.peste:
                p.rau.append(f'{f} has changed since 25 December (or is not known): see what (git log -p -- {f}), carry it into '
                             f'{NOU}/{din}, then run again with --peste')
                continue
        p.pune(f, s)
        p.facut += 1
        print(f'  write:   {f}')
    din, f, scos = ARANJARE
    if p.are(f'{NOU}/{din}'):
        s = p.t(f'{NOU}/{din}').replace(scos, '')
        if p.are(f) and p.t(f) == s:
            p.era += 1
            print(f'  already: {f}')
        elif p.are(f) and not p.peste:
            p.rau.append(f'{f} is there and is not the one of nou/ (--peste writes over it)')
        else:
            p.pune(f, s)
            p.facut += 1
            print(f'  write:   {f}')
    else:
        p.rau.append(f'{NOU}/{din} is not there')

    print('The rows of the other files')
    for x in SCHIMBARI:
        p.schimba(*x)
    if texte:
        print('The talks, fitted to the new pictures (left out with --fara-texte)')
        for x in TEXTE:
            p.schimba(*x)
        if p.are(F_DIS) and 'marfa=hangita|' not in p.t(F_DIS):
            p.nota.append("pack I1 is not in yet: its patch I1_2 has Berta's first line of now as context. If I1 is still to come, put it in "
                          'first, or run this with --fara-texte and again without it after I1.')
    print('The code')
    for x in COD:
        p.schimba(*x)
    print("The hamlet's own README")
    for x in DOC:
        p.schimba(*x)


def inapoi(p, texte):
    print('The way back: the text files')
    for f, ce, acum, apoi in DOC[::-1] + COD[::-1] + TEXTE[::-1] + SCHIMBARI[::-1]:
        p.schimba(f, ce, apoi, acum)
    print('The specs')
    for f in [f'{VIU}/{n}.txt' for n in SPEC] + [ARANJARE[1]]:
        c = f'{COPIE}/{f}'
        if p.are(c):
            if p.la_fel(c, f):
                p.era += 1
                continue
            p.copiaza.append((c, f))
        elif p.are(f):
            p.muta.append((f, f'{SCOASE}/{f}'))              # it was not there before
    print('The pictures')
    for n in VECHI_IMG:
        a, b = f'{VIU}/{n}.png', f'{VECHI}/{n}.png'
        if not p.are(b):
            if p.are(a):
                p.era += 1
            else:
                p.rau.append(f'{b} is not there, and {a} neither')
        elif p.are(a) and not p.la_fel(a, f'{NOU}/{n}.png') and not p.peste:
            p.rau.append(f'{a} is not the picture of nou/: look at it, then run with --peste')
        else:
            p.muta.append((b, a))
    for n, _, _ in NOI:                                      # the copies of the new ones go aside (nou/ keeps its own)
        if n not in VECHI_IMG and p.are(f'{VIU}/{n}.png'):
            p.muta.append((f'{VIU}/{n}.png', f'{SCOASE}/{VIU}/{n}.png'))
    for _, b, v in CARD:
        if p.are(f'{COPIE}/{b}') and not p.la_fel(f'{COPIE}/{b}', b):
            p.copiaza.append((f'{COPIE}/{b}', b))
        if p.are(v) and (v, f'{SCOASE}/{v}') not in p.muta:
            p.muta.append((v, f'{SCOASE}/{v}'))
    # the built pictures: the folder as it was; what came since goes aside, with its .meta
    for d, filtru in ((ART, None), (PORTRETE, tuple(c + '_' for c in FETE))):
        for r, _, fis in os.walk(p.c(d)):
            for n in fis:
                f = os.path.relpath(os.path.join(r, n), p.root).replace('\\', '/')
                if filtru and not n.startswith(filtru):
                    continue
                c = f'{COPIE}/{f}'
                if not p.are(c):
                    p.muta.append((f, f'{SCOASE}/{f}'))
                elif not p.la_fel(c, f):
                    p.copiaza.append((c, f))
    meta = f'{ART}/HanSala.meta'
    if p.are(meta) and (meta, f'{SCOASE}/{meta}') not in p.muta and not p.are(f'{COPIE}/{meta}'):
        p.muta.append((meta, f'{SCOASE}/{meta}'))
    if not p.are(GATA):
        p.rau.append(f'{GATA} is not there: this hamlet was not put in by this script on this PC')
    print(f'  {len(p.muta)} files to move, {len(p.copiaza)} to copy back')


def scrie(p, copie):
    if copie:
        de_copiat = [f for f in p.schimbate if p.are(f)]
        if not p.are(GATA):                                  # the pictures of the game: only before the first change
            de_copiat += [b for _, b, _ in CARD if p.are(b)]
            for r, _, fis in os.walk(p.c(ART)):
                de_copiat += [os.path.relpath(os.path.join(r, n), p.root).replace('\\', '/') for n in fis]
        puse = 0
        for f in de_copiat:
            c = p.c(f'{COPIE}/{f}')
            if not os.path.exists(c):                        # the first copy is the one to go back to
                os.makedirs(os.path.dirname(c), exist_ok=True)
                shutil.copy2(p.c(f), c)
                puse += 1
        if not p.are(GATA):
            os.makedirs(p.c(COPIE), exist_ok=True)
            with open(p.c(GATA), 'w', encoding='utf-8', newline='') as g:
                g.write('The hamlet as it was before Surse/Satuc/nou/satuc_aplica.py; the way back (--inapoi) reads it. Do not delete it.\n')
        print(f'Copied {puse} files of now into {COPIE}/')
    for a, b in p.muta:
        os.makedirs(os.path.dirname(p.c(b)), exist_ok=True)
        os.replace(p.c(a), p.c(b))
    for a, b in p.copiaza:
        os.makedirs(os.path.dirname(p.c(b)), exist_ok=True)
        shutil.copyfile(p.c(a), p.c(b))
    for f in p.schimbate:
        c = p.c(f'{COPIE}/{f}')
        if not copie and os.path.exists(c) and open(c, encoding='utf-8', newline='').read().replace('\r\n', '\n') == p.text[f]:
            shutil.copyfile(c, p.c(f))                       # nobody else has touched it since: back to the very same bytes
            continue
        with open(p.c(f), 'w', encoding='utf-8', newline='') as g:
            g.write(p.text[f].replace('\n', p.capat[f]))
    for _, b in p.copiaza:
        if not p.are(b):
            raise SystemExit(f'!! {b} did not get there')
    if not copie:
        for d in (f'{ART}/HanSala', f'{VIU}/portrete', f'{VECHI}/harta', f'{VECHI}/zone', f'{VECHI}/locuri', VECHI):
            if p.are(d) and not os.listdir(p.c(d)):          # the folders it had made, empty now
                os.rmdir(p.c(d))
        k = 1
        while p.are(f'{COPIE}_{k}'):
            k += 1
        os.rename(p.c(COPIE), p.c(f'{COPIE}_{k}'))           # used: putting the hamlet in again makes a new one
        print(f'The copies, with what was taken out, are now in {COPIE}_{k}/')


def main():
    a = sys.argv[1:]
    if not a or a[0].startswith('--') or not os.path.isdir(os.path.join(a[0], 'Surse', 'Satuc', 'nou')):
        print(__doc__)
        return 2
    necunoscut = [x for x in a[1:] if x not in ('--scrie', '--inapoi', '--fara-texte', '--peste') and not x.startswith('--fara=')]
    if necunoscut:
        print('not understood:', ' '.join(necunoscut))
        return 2
    p = Plan(os.path.abspath(a[0]), '--peste' in a, [x[len('--fara='):] for x in a if x.startswith('--fara=')])
    (inapoi if '--inapoi' in a else inainte)(p, '--fara-texte' not in a)
    for x in p.nota:
        print('NOTE:', x)
    if p.rau:
        print(f'\n{len(p.rau)} things are not as expected; nothing was written:')
        for x in p.rau:
            print('  !!', x)
        return 1
    if '--scrie' not in a:
        print(f'\nA trial: {p.facut} text changes, {len(p.muta)} files to move, {len(p.copiaza)} to copy; nothing was written. Do it with --scrie.')
        return 0
    scrie(p, '--inapoi' not in a)
    print(f'\nDone: {p.facut} text changes ({p.era} things were already in place), {len(p.muta)} files moved, {len(p.copiaza)} copied.')
    print('Next: Surse/Satuc/nou/integrare.md, ' + ('step 8, from its point 2 (compile, refresh, build).' if '--inapoi' in a else
                                                    'step 3 (compile), then step 4 (the pictures of the game).'))
    return 0


if __name__ == '__main__':
    sys.exit(main())
