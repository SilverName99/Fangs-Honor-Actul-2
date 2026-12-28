"""Puts the four beasts (Lupul de ceață, Scorburarul, Sălămâzdra, Pietrosul) into the game's files: pictures, faces, PSB files, and the
rows of _teste/revizie/date/fiare.md (parts 2 and 6), exactly as they are written there. Also what they leave (part 7): the four
goods' pictures, their rows in the backpack, the loot and the journal's words, and who buys them. These wait for nothing: until a
beast is met, nobody has them.

    python fiare_aplica.py <project root>            a trial: says what it would do, writes nothing
    python fiare_aplica.py <project root> --scrie    does it
    ... --peste                                      also replaces pictures and PSB files that differ from the ones in Surse/Fiare

It puts in only what the game can already take, and says what waits and for what; run it again after each of these:
    the fog wolf's rows      wait for his rule (Assets/Scripts/Lupta/Fiarele.cs) and for the state Efect.Ceata: without it the builder stops
    the road's events        wait for the beasts' rules (Assets/Scripts/Lupta/Fiarele.cs) and for the beast's prefab;
                             the fog wolves and the Sălămâzdra also for C2 (weather on events), the Pietros also for C3 (the high plain
                             on the detour). The Scorburar needs neither.
Every place must be found exactly once; if one is not, nothing is written. What is there already is said and left alone. A row of ours
that somebody changed by hand is said and left as it is.
"""
import filecmp
import os
import re
import shutil
import sys
import tempfile

sys.stdout.reconfigure(encoding='utf-8')
AICI = os.path.dirname(os.path.abspath(__file__))

NUME = ('LupCeata', 'Scorburar', 'Salamazdra', 'Pietros')
POZE = {'LupCeata': ('Muscatura', 'Ceata'), 'Scorburar': ('Laba', 'Bustean'), 'Salamazdra': ('Scuipat', 'Coada'), 'Pietros': ('Izbitura', 'Ridicat')}

LOVITURI = '''# Fiarele Aldariei (24 decembrie 2026): imaginile și înălțimile, din Surse/Fiare/README_lup.md, README_A.md și README_B.md
lovituri=Assets/Art/Lovituri/LupCeata.asset|Assets/Art/Lovituri/LupCeata_Muscatura.png|Assets/Art/Lovituri/LupCeata_Lovit.png|0.7|0.52|1.01|Assets/Art/Lovituri/LupCeata_Ferit.png|1.00|Assets/Art/Lovituri/LupCeata_Stat.png|1|Assets/Art/Lovituri/LupCeata_Cazut.png|0.43|0
lovituri=Assets/Art/Lovituri/Scorburar.asset|Assets/Art/Lovituri/Scorburar_Laba.png|Assets/Art/Lovituri/Scorburar_Lovit.png|0.75|0.55|1.11|Assets/Art/Lovituri/Scorburar_Ferit.png|0.6|Assets/Art/Lovituri/Scorburar_Stat.png|1|Assets/Art/Lovituri/Scorburar_Cazut.png|0.83|0
lovituri=Assets/Art/Lovituri/Salamazdra.asset|Assets/Art/Lovituri/Salamazdra_Scuipat.png|Assets/Art/Lovituri/Salamazdra_Lovit.png|0.75|0.55|1.38|Assets/Art/Lovituri/Salamazdra_Ferit.png|0.92|Assets/Art/Lovituri/Salamazdra_Stat.png|1|Assets/Art/Lovituri/Salamazdra_Cazut.png|0.85|0
lovituri=Assets/Art/Lovituri/Pietros.asset|Assets/Art/Lovituri/Pietros_Izbitura.png|Assets/Art/Lovituri/Pietros_Lovit.png|0.75|0.55|1.06|Assets/Art/Lovituri/Pietros_Ferit.png|1|Assets/Art/Lovituri/Pietros_Stat.png|1|Assets/Art/Lovituri/Pietros_Cazut.png|0.8|0'''

LUPTATORI = '''# Fiarele Aldariei (alese de autor, 24 decembrie 2026). Cifrele, regulile și textele: propuse de Claude, PROVIZORII
# (_teste/revizie/date/fiare.md). Cine ce alege: Assets/Scripts/Lupta/Fiarele.cs.
# Ceata (efect): următoarea lovitură cu daune trece prin gol și îl scoate din ceață; lumina (vizual=Orbire, Raze) îl scoate și
# îl și atinge. Dacă iese singur, lovitura lui e cu <tărie>% mai tare.
abilitate=Assets/Date/Abilitati/LupCeata_Muscatura.asset|Mușcătura din ceață|Assets/Art/Interfata/Iconite/Lovitura.png|Assets/Art/Lovituri/LupCeata_Muscatura.png|111/111|110/110|inamic|0|1|0|0|Niciunul|0|0|1|Mușcă pe unul din față sau de la mijloc. Din ceață, mușcă de o dată și jumătate mai tare.||1|0|0.69|0
abilitate=Assets/Date/Abilitati/LupCeata_Ceata.asset|Se pierde în ceață|Assets/Art/Interfata/Vreme/Ceata.png|Assets/Art/Lovituri/LupCeata_Ceata.png|111/111|111/111|sine|0|0|0|0|Ceata|99|50|1|Se pierde în ceață: următoarea lovitură trece prin gol, apoi lupul se vede iar.||1|0|0.90|0
abilitate=Assets/Date/Abilitati/Scorburar_Laba.asset|Laba de scoarță|Assets/Art/Interfata/Iconite/Lovitura.png|Assets/Art/Lovituri/Scorburar_Laba.png|111/111|100/100|inamic|0|1|0|0|Niciunul|0|0|1|O labă grea, cu gheare ca niște rădăcini, peste unul din față.||1|0|1.16|0
abilitate=Assets/Date/Abilitati/Scorburar_Bustean.asset|Se face buștean|Assets/Art/Interfata/Iconite/Garda.png|Assets/Art/Lovituri/Scorburar_Bustean.png|111/111|111/111|sine|0|0|0|0|Niciunul|0|0|1|Se strânge ghem și nu lovește: scoarța se închide la loc, 5–7 armură.||1|0|0.81|0|armura=5-7 camp=Assets/Art/Lovituri/Scorburar_Bustean.png,0.81,0.01
abilitate=Assets/Date/Abilitati/Salamazdra_Scuipat.asset|Scuipatul|Assets/Art/Interfata/Iconite/Impunsatura.png|Assets/Art/Lovituri/Salamazdra_Scuipat.png|111/111|111/111|inamic|0|0.5|0|0|Otrava|3|3|1|Scuipă venin pe oricine, oriunde ar sta: daune mici, dar otrava trece prin armură.||1|0|1.08|1
abilitate=Assets/Date/Abilitati/Salamazdra_Coada.asset|Coada|Assets/Art/Interfata/Iconite/TaieturaLarga.png|Assets/Art/Lovituri/Salamazdra_Coada.png|111/111|100/100|inamic|1|1|0|0|Niciunul|0|0|1|Mătură cu coada pe toți cei din față, sus și jos.||1|0|1.15|0
abilitate=Assets/Date/Abilitati/Pietros_Izbitura.asset|Izbitura|Assets/Art/Interfata/Iconite/Lovitura.png|Assets/Art/Lovituri/Pietros_Izbitura.png|111/111|110/110|inamic|0|1|0|0|Niciunul|0|0|1|Izbește cu fruntea de piatră pe unul din față sau de la mijloc.||1|0|0.92|0
abilitate=Assets/Date/Abilitati/Pietros_Ridicat.asset|Bate pământul|Assets/Art/Interfata/Iconite/LovituraScut.png|Assets/Art/Lovituri/Pietros_Ridicat.png|111/111|110/110|inamic|1|1|0|0|Niciunul|0|0|1|Stă o rundă pe picioarele din spate, apoi cade cu toată greutatea: îi lovește pe toți cei din față și de la mijloc.||1|0|1.5|0|camp=Assets/Art/Lovituri/Pietros_Ridicat_camp.png,1.5,0.16
luptator=Assets/Date/Luptatori/LupCeata.asset|Lup de ceață|Assets/Art/Interfata/Fete/LupCeata.png|Assets/Art/Interfata/Fete/LupCeata.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|18|0|7|80|25|6|8|5|Assets/Art/Lovituri/LupCeata.asset|Un lup cu picioare lungi și urechi înalte, care vine doar pe ceață.|Assets/Art/Personaje/LupCeata/LupCeata.prefab
abilitati=Assets/Date/Luptatori/LupCeata.asset|Assets/Date/Abilitati/LupCeata_Muscatura.asset,Assets/Date/Abilitati/LupCeata_Ceata.asset
stiute=Assets/Date/Luptatori/LupCeata.asset|Assets/Date/Abilitati/LupCeata_Muscatura.asset,Assets/Date/Abilitati/LupCeata_Ceata.asset
active=Assets/Date/Luptatori/LupCeata.asset|Assets/Date/Abilitati/LupCeata_Muscatura.asset,Assets/Date/Abilitati/LupCeata_Ceata.asset
luptator=Assets/Date/Luptatori/Scorburar.asset|Scorburarul|Assets/Art/Interfata/Fete/Scorburar.png|Assets/Art/Interfata/Fete/Scorburar.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|42|8|3|80|3|10|16|5|Assets/Art/Lovituri/Scorburar.asset|Cât un urs, cu blana ca scoarța: pare un buștean până te apropii.|Assets/Art/Personaje/Scorburar/Scorburar.prefab
abilitati=Assets/Date/Luptatori/Scorburar.asset|Assets/Date/Abilitati/Scorburar_Laba.asset,Assets/Date/Abilitati/Scorburar_Bustean.asset
stiute=Assets/Date/Luptatori/Scorburar.asset|Assets/Date/Abilitati/Scorburar_Laba.asset,Assets/Date/Abilitati/Scorburar_Bustean.asset
active=Assets/Date/Luptatori/Scorburar.asset|Assets/Date/Abilitati/Scorburar_Laba.asset,Assets/Date/Abilitati/Scorburar_Bustean.asset
luptator=Assets/Date/Luptatori/Salamazdra.asset|Sălămâzdra|Assets/Art/Interfata/Fete/Salamazdra.png|Assets/Art/Interfata/Fete/Salamazdra.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|38|2|4|85|8|6|10|5|Assets/Art/Lovituri/Salamazdra.asset|Cât un vițel, neagră și udă, cu pete galbene; iese din șanțuri când plouă.|Assets/Art/Personaje/Salamazdra/Salamazdra.prefab
abilitati=Assets/Date/Luptatori/Salamazdra.asset|Assets/Date/Abilitati/Salamazdra_Scuipat.asset,Assets/Date/Abilitati/Salamazdra_Coada.asset
stiute=Assets/Date/Luptatori/Salamazdra.asset|Assets/Date/Abilitati/Salamazdra_Scuipat.asset,Assets/Date/Abilitati/Salamazdra_Coada.asset
active=Assets/Date/Luptatori/Salamazdra.asset|Assets/Date/Abilitati/Salamazdra_Scuipat.asset,Assets/Date/Abilitati/Salamazdra_Coada.asset
luptator=Assets/Date/Luptatori/Pietros.asset|Pietrosul|Assets/Art/Interfata/Fete/Pietros.png|Assets/Art/Interfata/Fete/Pietros.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|44|22|1|80|0|9|13|5|Assets/Art/Lovituri/Pietros.asset|O fiară din Stepele Roșii, cu plăci de piatră crescute în piele.|Assets/Art/Personaje/Pietros/Pietros.prefab
abilitati=Assets/Date/Luptatori/Pietros.asset|Assets/Date/Abilitati/Pietros_Izbitura.asset,Assets/Date/Abilitati/Pietros_Ridicat.asset
stiute=Assets/Date/Luptatori/Pietros.asset|Assets/Date/Abilitati/Pietros_Izbitura.asset,Assets/Date/Abilitati/Pietros_Ridicat.asset
active=Assets/Date/Luptatori/Pietros.asset|Assets/Date/Abilitati/Pietros_Izbitura.asset,Assets/Date/Abilitati/Pietros_Ridicat.asset
articulat=Assets/Date/Luptatori/LupCeata.asset|Lupul de ceață
articulat=Assets/Date/Luptatori/Scorburar.asset|Scorburarul
articulat=Assets/Date/Luptatori/Salamazdra.asset|Sălămâzdra
articulat=Assets/Date/Luptatori/Pietros.asset|Pietrosul
regula=Assets/Date/Luptatori/LupCeata.asset|Începe lupta în ceață. Mușcă pe cine stă singur pe coloana lui, altfel pe cel mai slab. Rănit, se pierde iar în ceață și mușcă de acolo mai tare; rămas ultimul și rănit, fuge.
regula=Assets/Date/Luptatori/Scorburar.asset|Lovește drept în fața lui. Cu scoarța spartă, se face buștean, de cel mult două ori.
regula=Assets/Date/Luptatori/Salamazdra.asset|Pe rând: scuipă pe cel mai din spate care n-are Otravă, apoi dă cu coada în cei din față.
regula=Assets/Date/Luptatori/Pietros.asset|Se ridică o rundă, bate pământul (cei din față și de la mijloc), apoi îl izbește pe cel care l-a lovit ultimul. Fără piatră și rănit, fuge.'''
# the same rows as this script wrote them before step R2, when the rule had no field of its own (regula=) and nothing kept the
# two drawings on the field (camp=): where they are found, they are put right
VECHI = []
for _nou, _vechi in (
        ('care vine doar pe ceață.|', 'care vine doar pe ceață. Începe lupta în ceață. Mușcă pe cine stă singur pe coloana lui, altfel pe cel mai slab. Rănit, se pierde iar în ceață și mușcă de acolo mai tare; rămas ultimul și rănit, fuge.|'),
        ('pare un buștean până te apropii.|', 'pare un buștean până te apropii. Lovește drept în fața lui; cu scoarța spartă, se face buștean, de cel mult două ori.|'),
        ('iese din șanțuri când plouă.|', 'iese din șanțuri când plouă. Pe rând: scuipă pe cineva din spate, apoi dă cu coada în cei din față.|'),
        ('cu plăci de piatră crescute în piele.|', 'cu plăci de piatră crescute în piele. Se ridică o rundă, bate pământul, apoi îl izbește pe cel care l-a lovit ultimul; fără piatră și rănit, fuge.|'),
        (' camp=Assets/Art/Lovituri/Scorburar_Bustean.png,0.81,0.01', ''), ('|camp=Assets/Art/Lovituri/Pietros_Ridicat_camp.png,1.5,0.16', ''),
        ('Pietros_Ridicat_camp.png,1.5', 'Pietros_Ridicat.png,1.5')):
    VECHI += [_r.replace(_nou, _vechi) for _r in LUPTATORI.split('\n') if _nou in _r]

EVENIMENTE = '''# Fiarele Aldariei (alese de autor, 24 decembrie 2026; textele și prețurile propuse de Claude, PROVIZORII). O dată fiecare,
# nu în prima zi (mers=12), niciodată două fiare în aceeași zi (Calatoria.k_Fiare).
eveniment=lup_ceata|padure,podis|Ochi în ceață|În ceață, de o parte și de alta a potecii, stau două perechi de ochi palizi. Nu clipesc. Facem un pas, fac și ei unul, fără zgomot. „Lupi de ceață”, șoptește Finn. „Credeam că-s din povești.”|vreme=1;sigur=1;mers=12;vazut=-
optiune=lup_ceata|(Luptăm.)|||lupta=Lup de ceață*2|Scoatem armele. Ochii nu se mai văd, iar ceața începe să se miște.|
optiune=lup_ceata|(Așteptăm, spate în spate, să se ridice ceața.)|||ore=3;vreme=0|Stăm lipiți unii de alții și nu scoatem o vorbă. Când soarele sparge ceața, pe potecă nu mai e nimeni. Doar iarba din jurul nostru e călcată în cerc.|Doi lupi de ceață ne-au dat târcoale. Am stat spate în spate până s-a ridicat ceața.
optiune=lup_ceata|(Le aruncăm din rații.)||ratii=2|ratii=-2|Aruncăm merindele cât putem de departe. Ochii se întorc într-acolo, întâi o pereche, apoi cealaltă. Noi plecăm în partea cealaltă.|Doi lupi de ceață ne-au ținut calea. Le-am aruncat din rații și ne-au lăsat.
optiune=lup_ceata|(Elian ține lumina aprinsă.)|Fratele Elian||ore=1|Fratele Elian ridică palma și ține lumina sus. Ceața se albește în jurul nostru, iar ochii se trag înapoi. Mergem în pasul lui, încet, până nu-i mai vedem.|Doi lupi de ceață ne-au urmărit. Lumina Fratelui Elian i-a ținut departe.

eveniment=scorburar|padure|Un buștean în potecă|În mijlocul potecii zace un buștean gros, plin de mușchi. De departe pare căzut de mult. De aproape, scoarța lui se ridică și coboară. „Un scorburar”, șoptește Fratele Elian. „Vânătorii jurau că există.”|mers=12;vazut=un buștean gros, căzut în potecă
optiune=scorburar|(Luptăm.)|||lupta=Scorburarul*1|Bușteanul se desface încet. Are gheare ca niște rădăcini și nu-i place că l-am trezit.|
optiune=scorburar|(Îl ocolim prin desiș.)|||ore=2|Facem un ocol mare, prin desiș, și ne uităm unde călcăm. Când ajungem iar la potecă, bușteanul e tot acolo.|Un scorburar moțăia în mijlocul potecii, cu un ochi întredeschis. L-am ocolit prin desiș.
optiune=scorburar|(Trecem pe lângă el, în vârful picioarelor.)|||viata=-2|Ultimul dintre noi calcă pe o creangă uscată. O labă iese din buștean și ne mătură pe toți în mărăcini, apoi se trage la loc.|Am trecut pe lângă un scorburar care moțăia. Ne-a aruncat în mărăcini fără să se trezească de tot.
optiune=scorburar|(Finn îl momește cu merinde.)|Finn|ratii=1|ratii=-1;ore=0.5|Finn lasă bucăți de pâine în șir, până departe de potecă. Bușteanul adulmecă, se desface și se duce după ele, mormăind. „Orice mormăie așa e flămând”, zice Finn.|Finn a momit un scorburar departe de potecă, cu bucăți de pâine.

eveniment=salamazdra|padure,campie,lanuri|Bule în șanț|Plouă mărunt. În șanțul de lângă drum, apa face bule într-un singur loc. Facem zece pași. Bulele vin după noi. „Sălămâzdră”, zice Finn și se dă la mijlocul drumului. „Să nu stați în fața ei.”|vreme=2;sigur=1;mers=12;vazut=-
optiune=salamazdra|(Luptăm.)|||lupta=Sălămâzdra*1|Din apă iese un cap lat, negru, cu pete galbene. Apoi iese și restul, cât un vițel.|
optiune=salamazdra|(Mergem pe departe de apă.)|||ore=2|Ieșim din drum și mergem pe unde e pământul mai sus, prin noroi până la glezne. Bulele rămân în urmă.|O sălămâzdră ne-a urmărit prin șanț. Am mers pe departe de apă.
optiune=salamazdra|(Fugim pe lângă șanț.)|||viata=-2|O luăm la fugă. Ceva scuipă de două ori în urma noastră, iar stropii ne ard prin haine.|O sălămâzdră ne-a scuipat din șanț. Am scăpat cu fuga.
optiune=salamazdra|(Elian o ține departe cu focul.)|Fratele Elian||ore=1|Fratele Elian aprinde o creangă cu rășină și merge între noi și apă, fără grabă. „Focul nu-i place”, zice. După o vreme, bulele se întorc de unde au venit.|O sălămâzdră ne-a urmărit prin șanț. Fratele Elian a ținut-o departe cu o creangă aprinsă.

eveniment=pietros|podis|Stânca de pe podiș|În mijlocul podișului stă o stâncă roșie. Toate celelalte pietre sunt cenușii. Din crăpăturile ei curge praf, de parcă ar răsufla. Unchiul Roderick mi-a povestit despre pietroșii din Stepele Roșii. Ăsta a venit, pesemne, în urma orcilor.|mers=12;vazut=o stâncă roșie, singură pe podiș
optiune=pietros|(Luptăm.)|||lupta=Pietrosul*1|Stânca se ridică pe patru picioare și lasă fruntea în jos.|
optiune=pietros|(Îl ocolim pe departe.)|||ore=2|Mergem pe marginea podișului. Pietrosul întoarce capul după fiecare piatră care se rostogolește, dar pe noi nu ne vede.|Am ocolit pe departe un pietros, venit din Stepele Roșii.
optiune=pietros|(Finn îl momește cu pietre.)|Finn||ore=1|Finn aruncă o piatră, apoi alta, tot mai departe. Pietrosul pornește greu după zgomot, cu fruntea în jos. Așteptăm până nu-l mai auzim.|Finn a momit departe un pietros, aruncând cu pietre.
optiune=pietros|(Roderick știe cum se trece.)|Roderick||ore=0.5|„Vede prost, băiete, dar aude bine.” Unchiul ne pune să ne legăm cizmele în cârpe. Trecem la treizeci de pași de el, fără o vorbă.|Unchiul Roderick ne-a trecut pe lângă un pietros, cu cizmele legate în cârpe.'''

# with today's grammar (no fifth field), part 6.2
SCORBURAR_AZI = '''eveniment=scorburar|padure|Un buștean în potecă|În mijlocul potecii zace un buștean gros, plin de mușchi. De departe pare căzut de mult. De aproape, scoarța lui se ridică și coboară. „Un scorburar”, șoptește Fratele Elian. „Vânătorii jurau că există.”'''

F_LOV, F_LUP, F_EV, F_SEC = 'Surse/lovituri.txt', 'Surse/luptatori.txt', 'Surse/Drum/evenimente.txt', 'Surse/Sector7/sector.txt'
# ---------------------------------------------------------------- what they leave (part 7)
MARFA = ('BlanaCeata', 'Scoarta', 'Venin', 'Placa')
# (the file, the start of the row they go after, our rows, up to which text a row is the same row)
PRADA = (
    ('Assets/Scripts/Sat/Prada.cs', '            ["Mistreț"] = new Ce(', '''            ["Lup de ceață"] = new Ce(0, ("blana_ceata", 1)),   // 7 each; the last one often runs with his: 9-10 coins' worth a fight
            ["Scorburarul"] = new Ce(0, ("scoarta", 1)),         // 9
            ["Sălămâzdra"] = new Ce(0, ("venin", 1)),            // 9
            ["Pietrosul"] = new Ce(0, ("placa", 3)),             // 9''', ' ='),
    ('Assets/Scripts/Sat/Prada.cs', '            ["piele"] = (', '''            ["blana_ceata"] = ("o blană de lup de ceață", "blănuri de lup de ceață"),
            ["scoarta"] = ("o bucată de scoarță", "bucăți de scoarță"),
            ["venin"] = ("o glandă cu venin", "glande cu venin"),
            ["placa"] = ("o placă de piatră", "plăci de piatră"),''', ' ='),
    ('Assets/Scripts/Sat/Ratia.cs', '            new Lucru("piele",', '''            new Lucru("blana_ceata", "Blană de lup de ceață", "marfa", "BlanaCeata", "O blană lungă și subțire, de culoarea ceții."),
            new Lucru("scoarta", "Scoarță de scorburar", "marfa", "Scoarta", "O bucată de blană tare ca scoarța. Apa nu trece prin ea."),
            new Lucru("venin", "Glandă cu venin", "marfa", "Venin", "Din gâtul unei sălămâzdre, legată strâns la gură."),
            new Lucru("placa", "Placă de pietros", "marfa", "Placa", "O placă roșie de piatră, crescută în pielea unui pietros."),''', ','),
    ('Assets/Scripts/Sat/UrmariLupta.cs', '            ["Mistreț"] = new Dusman', '''            ["Lup de ceață"] = new Dusman { unu = "un lup de ceață", multi = "lupi de ceață" },
            ["Scorburarul"] = new Dusman { unu = "un scorburar", multi = "scorburari" },
            ["Sălămâzdra"] = new Dusman { unu = "o sălămâzdră", multi = "sălămâzdre" },
            ["Pietrosul"] = new Dusman { unu = "un pietros", multi = "pietroși" },''', ' ='),
    ('Surse/Satuc/discutii.txt', 'marfa=hangita|piele|', '''marfa=hangita|blana_ceata||7||Berta suflă în păr și se uită cum se așază la loc. „Din asta iese un guler cum n-are nimeni în Rast.”
marfa=hangita|scoarta||9||Berta varsă o cană de apă pe ea. Pe dos, uscat. „O bat în cuie la ușa pivniței. Nouă monede.”
marfa=hangita|venin||9||Berta o ia cu cleștele de la vatră și o pune într-un borcan. „Pentru șobolanii din pivniță. Un strop ajunge toată iarna.”
marfa=hangita|placa||3||„Piatră? Din piele?” Berta le pune pe vatră și le cântărește din ochi. „Țin căldura toată noaptea. Le iau pe toate.”''', '||'),
    ('Surse/Baum/dialoguri_prada.txt', 'marfa=negustor|piele|', '''marfa=negustor|blana_ceata||7||negustor_blana_ceata
marfa=negustor|scoarta||9||negustor_scoarta
marfa=negustor|venin||9||negustor_venin
marfa=negustor|placa||3||negustor_placa''', '||'))
F_NEGUSTOR = 'Surse/Baum/dialoguri_prada.txt'
VORBE_NEGUSTOR = '''=== negustor_blana_ceata
negustor: Lup de ceață? Am vândut o viață povești despre el, blană niciodată. Șapte monede.

=== negustor_scoarta
negustor: Asta nu-i lemn. E caldă pe dos. Nouă monede și nu te întreb cum ai luat-o.

=== negustor_venin
negustor: Pune-o jos, Lightfinder. Încet. Nouă monede.

=== negustor_placa
negustor: Piatră roșie, din stepă. La noi nu se găsește. Trei monede bucata.'''

ANCORA_LUPTATORI = '# Lista din care alege panoul de test (F2)'
# the detour's sure events: (C2 in, C3 in) -> ours; any other line than the known ones is somebody's change, and it stops here
GHID = {(False, False): 'sector_ghid=ocolis|2:lupi,4:calator,5:scorburar,6:caruta,8:mistret',
        (True, False): 'sector_ghid=ocolis|2:lupi,3:capcane,4:calator,5:scorburar,6:caruta,7:vanatori,8:mistret',
        (True, True): 'sector_ghid=ocolis|2:lupi,3:pietros,3:capcane,4:calator,5:scorburar,6:mistret,7:vanatori,8:caruta',
        (False, True): 'sector_ghid=ocolis|2:lupi,4:calator,5:scorburar,6:mistret,8:caruta'}
GHID_VECHI = ('sector_ghid=ocolis|2:lupi,4:calator,6:caruta,8:mistret', 'sector_ghid=ocolis|2:lupi,4:calator,6:mistret,8:caruta',
              'sector_ghid=ocolis|2:lupi,3:capcane,4:calator,6:caruta,7:vanatori,8:mistret',
              'sector_ghid=ocolis|2:lupi,3:capcane,4:calator,6:mistret,7:vanatori,8:caruta')


class Treaba:
    def __init__(self, root):
        self.root, self.text, self.crlf = root, {}, {}
        self.lipsa, self.asteapta, self.note, self.facute, self.erau = [], [], [], 0, 0

    def t(self, f):
        if f not in self.text:
            s = open(f'{self.root}/{f}', encoding='utf-8', newline='').read()
            self.crlf[f] = '\r\n' in s
            self.text[f] = s.replace('\r\n', '\n')
        return self.text[f]

    def are(self, f):
        return os.path.exists(f'{self.root}/{f}')

    @staticmethod
    def cheie(r):
        """What makes a row the same row when its numbers or words change; an event's buttons are told apart by their text."""
        c = r.split('|')
        return '|'.join(c[:2]) if r.startswith('optiune=') else c[0]

    def randuri(self, f, vrem, ancora, vechi=()):
        """Puts the rows of `vrem` in `f`, in their order. A missing one goes right after the one of ours before it; with none before it,
        above the first of ours that is there; with none at all, above the line that starts with `ancora` (or at the end)."""
        linii = self.t(f).split('\n')
        puse = era = 0
        locuri = {}
        for i, l in enumerate(linii):
            if l and not l.startswith('#'):
                locuri.setdefault(self.cheie(l), []).append(i)
        exista = set(linii)
        # a comment goes with the row under it
        inainte, i = [], 0
        rand = [r for r in vrem if r]
        gata = {}
        for r in rand:
            if r.startswith('#'):
                gata[r] = r in exista
                continue
            k = locuri.get(self.cheie(r), [])
            if len(k) > 1:
                self.lipsa.append(f'{f}: de {len(k)} ori rândul {self.cheie(r)}')
                return
            if not k:
                gata[r] = False
            elif linii[k[0]] == r:
                gata[r] = True
            elif linii[k[0]] in vechi:
                linii[k[0]] = r
                gata[r] = True
                self.facute += 1
                print(f'  se schimbă: {f}: {r[:80]}')
                exista = set(linii)
            else:
                gata[r] = 'altfel'
                self.note.append(f'{f}: rândul „{self.cheie(r)}” e altfel decât în pagină; l-am lăsat cum e')
        ale_noastre = lambda r: linii.index(r) if r in linii else (locuri[self.cheie(r)][0] if gata[r] == 'altfel' else -1)
        lipsesc = [r for r in rand if not gata[r]]
        era = len(rand) - len(lipsesc)
        if len(lipsesc) == len(rand):
            if ancora:
                loc = [i for i, l in enumerate(linii) if l.startswith(ancora)]
                if len(loc) != 1:
                    self.lipsa.append(f'{f}: găsit de {len(loc)} ori: {ancora}')
                    return
                linii[loc[0]:loc[0]] = [*vrem, '']
            else:
                while linii and not linii[-1]:
                    linii.pop()
                linii += ['', *vrem, '']
            puse = len(rand)
        else:
            for j, r in enumerate(rand):
                if gata[r]:
                    continue
                prev = next((q for q in reversed(rand[:j]) if gata[q] and ale_noastre(q) >= 0), None)
                nxt = next((q for q in rand[j + 1:] if gata[q] and ale_noastre(q) >= 0), None)
                linii.insert(ale_noastre(prev) + 1 if prev else ale_noastre(nxt), r)
                locuri = {}
                for i, l in enumerate(linii):
                    if l and not l.startswith('#'):
                        locuri.setdefault(self.cheie(l), []).append(i)
                gata[r] = True
                puse += 1
        self.text[f] = '\n'.join(linii)
        self.facute += puse
        self.erau += era
        print(f'  {f}: {puse} rânduri de pus, {era} erau deja')

    def dupa(self, f, ancora, vrem, pana):
        """Puts each row of `vrem` that is not in `f` after the row that starts with `ancora`, in their order."""
        linii = self.t(f).split('\n')
        loc = [i for i, l in enumerate(linii) if l.startswith(ancora)]
        if len(loc) != 1:
            self.lipsa.append(f'{f}: găsit de {len(loc)} ori: {ancora.strip()}')
            return
        i, puse, era = loc[0], 0, 0
        for r in vrem:
            k = r[:r.index(pana) + len(pana)]
            ale = [j for j, l in enumerate(linii) if l.startswith(k)]
            if len(ale) > 1:
                self.lipsa.append(f'{f}: de {len(ale)} ori: {k.strip()}')
                return
            if ale:
                era += 1
                i = max(i, ale[0])
                if linii[ale[0]] != r:
                    self.note.append(f'{f}: rândul „{k.strip()}” e altfel decât în pagină; l-am lăsat cum e')
            else:
                i += 1
                linii.insert(i, r)
                puse += 1
        self.text[f] = '\n'.join(linii)
        self.facute += puse
        self.erau += era
        print(f'  {f}: {puse} rânduri de marfă de pus, {era} erau deja')

    def un_rand(self, f, inceput):
        r = [l for l in self.t(f).split('\n') if l.startswith(inceput)]
        if len(r) != 1:
            self.lipsa.append(f'{f}: găsit de {len(r)} ori: {inceput}')
            return None
        return r[0]


def main():
    if len(sys.argv) < 2 or sys.argv[1].startswith('--'):
        print(__doc__)
        return 2
    root = sys.argv[1].rstrip('/\\')
    scrie, peste = '--scrie' in sys.argv, '--peste' in sys.argv
    T = Treaba(root)
    for f in (F_LOV, F_LUP, F_EV, F_SEC, 'Assets/Scripts/Lupta/Abilitate.cs', *(x[0] for x in PRADA)):
        if not T.are(f):
            print('  !! lipsește', f)
            return 1

    # what the game has already
    enum = re.search(r'enum Efect\s*\{(.*?)\n    \}', T.t('Assets/Scripts/Lupta/Abilitate.cs'), re.S)
    cod = re.sub(r'//.*', '', enum.group(1)) if enum else ''
    reguli = T.are('Assets/Scripts/Lupta/Fiarele.cs')
    # the fog wolf: his state, and his own rule (it comes last, step R2, third piece)
    ceata = bool(re.search(r'\bCeata\b', cod)) and reguli and '"Lup de ceață"' in T.t('Assets/Scripts/Lupta/Fiarele.cs')
    c2 = len(re.findall(r'^eveniment=ceata_deasa\|', T.t(F_EV), re.M)) == 1
    c3 = bool(re.search(r'^sector_drum=(?:poarta_piatra|stana)\|muchie\|', T.t(F_SEC), re.M))
    prefab = {n: T.are(f'Assets/Art/Personaje/{n}/{n}.prefab') for n in NUME}
    da = lambda x: 'da' if x else 'nu'
    print(f'În joc acum: regulile fiarelor {da(reguli)}, a lupului de ceață {da(ceata)}, C2 {da(c2)}, C3 {da(c3)}, prefaburi '
          + (', '.join(n for n in NUME if prefab[n]) or 'niciunul'))

    # 1. the files
    copii = []
    for n in NUME:
        copii += [(f'poze/{n}_{x}.png', f'Assets/Art/Lovituri/{n}_{x}.png') for x in (*POZE[n], 'Lovit', 'Ferit', 'Cazut', 'Stat')]
        copii += [(f'poze/{n}_Fata.png', f'Assets/Art/Interfata/Fete/{n}.png'), (f'unity/{n}.psb', f'Assets/Art/Personaje/{n}/{n}.psb')]
    # the reared Pietros as he stands on the field, without the flying pebbles: made by pe_camp.py
    copii += [('poze/Pietros_Ridicat_camp.png', 'Assets/Art/Lovituri/Pietros_Ridicat_camp.png')]
    copii += [(f'marfa/{n}.png', f'Assets/Resources/Merinde/{n}.png') for n in MARFA]
    noi, la_fel = [], 0
    for a, b in copii:
        sa, sb = os.path.join(AICI, a), f'{root}/{b}'
        if not os.path.exists(sa):
            T.lipsa.append(f'lipsește Surse/Fiare/{a}' + (': îl face Surse/Fiare/pe_camp.py' if a.endswith('_camp.png') else ''))
        elif not os.path.exists(sb):
            noi.append((sa, sb))
        elif filecmp.cmp(sa, sb, shallow=False):
            la_fel += 1
        elif peste:
            noi.append((sa, sb))
            print(f'  se înlocuiește: {b}')
        else:
            T.note.append(f'{b} e alt fișier decât cel din Surse/Fiare; l-am lăsat (--peste îl înlocuiește)')
    print(f'  imagini, fețe, marfă și PSB: {len(noi)} de copiat, {la_fel} erau deja')

    # 2. the strikes' sheets and the fighters
    T.randuri(F_LOV, LOVITURI.split('\n'), None)
    toate = LUPTATORI.split('\n')
    if not ceata:
        toate = [r for r in toate if '/LupCeata' not in r and not r.startswith('# Ceata (efect)') and not r.startswith('# îl și atinge')]
        T.asteapta.append('rândurile Lupului de ceață din luptatori.txt: regula lui nu e în cod (Fiarele.cs, pasul R2, bucata a treia)')
    T.randuri(F_LUP, toate, ANCORA_LUPTATORI, vechi=VECHI)
    l = T.un_rand(F_LUP, 'inamici=')
    if l:
        cine = [f'Assets/Date/Luptatori/{n}.asset' for n in NUME if n != 'LupCeata' or ceata]
        au = l[len('inamici='):].split(',')
        lipsesc = [c for c in cine if c not in au]
        if lipsesc:
            # the wolf stays before the others, as on the page
            rest = [c for c in au if c not in cine]
            nou = 'inamici=' + ','.join(rest + cine)
            T.text[F_LUP] = T.t(F_LUP).replace(l, nou)
            T.facute += 1
            print(f'  se schimbă: lista inamicilor din F2, cu {len(lipsesc)} în plus')
        else:
            T.erau += 1
            print('  era deja: lista inamicilor din F2')

    # what they leave, and who buys it
    for f, ancora, rand, pana in PRADA:
        T.dupa(f, ancora, rand.split('\n'), pana)
    for b in VORBE_NEGUSTOR.split('\n\n'):
        if b.split('\n')[0] in T.t(F_NEGUSTOR).split('\n'):
            T.erau += 1
        else:
            T.text[F_NEGUSTOR] = T.t(F_NEGUSTOR).rstrip('\n') + '\n\n' + b + '\n'
            T.facute += 1
            print(f'  {F_NEGUSTOR}: + {b.split(chr(10))[0]}')

    # 3. the road
    ev = {}
    for r in EVENIMENTE.split('\n'):
        m = re.match(r'(?:eveniment|optiune)=(\w+)\|', r)
        ev.setdefault(m.group(1) if m else '#', []).append(r) if r else None
    cine = {'lup_ceata': 'LupCeata', 'scorburar': 'Scorburar', 'salamazdra': 'Salamazdra', 'pietros': 'Pietros'}
    vin = []
    for k, n in cine.items():
        de_ce = [x for x, are in (('regulile fiarelor (Fiarele.cs)', reguli), (f'{n}.prefab', prefab[n]),
                                  ('regula lupului', ceata or k != 'lup_ceata'), ('C2 (vremea la întâmplări)', c2 or k == 'scorburar'),
                                  ('C3 (podișul pe ocoliș)', c3 or k != 'pietros')) if not are]
        if de_ce:
            T.asteapta.append(f'întâlnirea „{ev[k][0].split("|")[2]}”: ' + ', '.join(de_ce))
        else:
            vin.append(k)
    if vin:
        rand = [r for k in vin for r in [*ev[k], '']][:-1]
        if not c2:
            rand[0] = SCORBURAR_AZI
        cap = ev['#'] if c2 else ev['#'][:1]
        if c2:
            # the weather's sure event is the first in the file that fits: ours above C2's fog (the Scorburar may be in already, lower)
            linii = T.t(F_EV).split('\n')
            loc = [i for i, l in enumerate(linii) if l.startswith('eveniment=ceata_deasa|')]
            ale = {*cap, *rand, SCORBURAR_AZI} - {''}
            if any(l in ale for l in linii[loc[0]:]):
                T.text[F_EV] = re.sub(r'\n{3,}', '\n\n', '\n'.join(l for l in linii if l not in ale))
                T.facute += 1
                print(f'  {F_EV}: fiarele urcă deasupra ceții dese')
        T.randuri(F_EV, cap + rand, 'eveniment=ceata_deasa|' if c2 else None, vechi=(SCORBURAR_AZI,) if c2 else ())
        if 'scorburar' in vin:
            l = T.un_rand(F_SEC, 'sector_ghid=ocolis|')
            nou = GHID[(c2, c3 and 'pietros' in vin)] if c2 else GHID[(c2, c3)]
            if l == nou:
                T.erau += 1
                print('  era deja: ordinea întâmplărilor de pe ocoliș')
            elif l and (l in GHID_VECHI or l in GHID.values()):
                T.text[F_SEC] = T.t(F_SEC).replace(l, nou)
                T.facute += 1
                print(f'  se schimbă: {nou}')
            elif l:
                T.lipsa.append(f'{F_SEC}: „{l}” nu e niciuna din listele știute: pune fiarele de mână, după fiare.md, 6.1')

    for x in T.note:
        print('  de văzut:', x)
    for x in T.asteapta:
        print('  așteaptă:', x)
    for x in T.lipsa:
        print('  !!', x)
    print(f'{len(noi) + T.facute} de făcut, {la_fel + T.erau} erau deja, {len(T.asteapta)} așteaptă, {len(T.lipsa)} nepotriviri')
    if T.lipsa:
        print('Nu s-a scris nimic.')
        return 1
    if not scrie:
        print('Probă: nu s-a scris nimic (--scrie).')
        return 0
    for a, b in noi:
        os.makedirs(os.path.dirname(b), exist_ok=True)
        shutil.copyfile(a, b)
    for f, t in T.text.items():
        c = f'{root}/{f}'
        nou = t.replace('\n', '\r\n') if T.crlf[f] else t
        if open(c, encoding='utf-8', newline='').read() == nou:
            continue
        d, tmp = tempfile.mkstemp(dir=os.path.dirname(c), prefix='._f_', suffix='.tmp')
        with os.fdopen(d, 'w', encoding='utf-8', newline='') as h:
            h.write(nou)
        os.replace(tmp, c)
    print('SCRIS. Urmează builderele, în ordinea din _teste/revizie/runda2/ramuri/LIPIRE_FIARE.md.')
    return 0


sys.exit(main())
