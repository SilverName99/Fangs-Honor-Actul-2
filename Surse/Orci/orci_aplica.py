"""Pune orcii în datele jocului: pozele la locul lor și rândurile din Surse/lovituri.txt și Surse/luptatori.txt.

    python orci_aplica.py <rădăcina proiectului> --part acum             probă: spune ce ar face, nu scrie nimic
    python orci_aplica.py <rădăcina proiectului> --part noi              la fel, pentru cele două înfățișări și orcii noi
    ... --scrie                                                          scrie fișierele
    ... --inlocuieste                                                    pune peste o poză care e deja acolo și e alta

acum: ce le lipsea celor patru orci de acum: ferit, în picioare, căzut, poza faptei a doua. Rândurile cu abilitățile lor sunt
      ale pasului L4. Dacă sunt deja puse, le completează doar poza (unde e „-”), înălțimea ei (unde e „1”) și ciocanul
      ridicat de pe câmp (după ORCI_1.patch). Dacă nu sunt, spune și le lasă. Se poate rula din nou după L4.
noi:  Orc2, Orc3, Scutașul, Vânătorul, Stegarul: fețele, PSB-urile, pozele, fișele. Cere rândurile lui L4: fără regulile
      care aleg, un orc ar răcni la întâmplare. Stegarul intră doar în fișe și în lista F2: la pod vine, cu Toboșarul, abia
      la pasul T din planul luptei.

Fiecare loc de schimbat trebuie găsit exact o dată; altfel nu se scrie nimic. Ce e deja pus se spune și rămâne.
După el: comenzile din Editor, în _teste/revizie/runda2/ramuri/LIPIRE_ORCI.md. Rândurile abilităților vin din
_teste/revizie/date/orci_abilitati.md (II.1), înălțimile pozelor din README_A.md, README_B.md și README_C.md. Regula fiecăruia
(regula=, pe fișa lui din luptă) e deja în Surse/luptatori.txt, pusă de pasul R1; de aceea descrierile de aici spun doar cum arată.
Tot de la R1, Scutașul are 32 viață și daune 3–5, iar Izbitura lui, ×1. În pagină erau 30, 5–8 și ×0,5: podul cu un veteran ieșea
prea ușor, iar pe fișă scria un număr pe care nu-l dă niciodată (Izbitura e singura lui lovitură).
"""
import hashlib
import os
import shutil
import sys
import tempfile

sys.stdout.reconfigure(encoding='utf-8')

LOVITURI, LUPTATORI = 'Surse/lovituri.txt', 'Surse/luptatori.txt'
CONSTRUCTOR = 'Tools/unity/LuptatoriBuilder.cs'
POZE, UNITY = 'Surse/Orci/poze/', 'Surse/Orci/unity/'
L, F, PERS = 'Assets/Art/Lovituri/', 'Assets/Art/Interfata/Fete/', 'Assets/Art/Personaje/'
AB, FI = 'Assets/Date/Abilitati/', 'Assets/Date/Luptatori/'

# ---------------------------------------------------------------- pozele: (de unde, unde)
POZE_ACUM = [(POZE + n + '.png', L + n + '.png') for n in (
    'Orc_Atac Orc_Lovit Orc_Racnet Orc_Ferit Orc_Stat Orc_Cazut '
    'Zdrobitor_CiocanulSus Zdrobitor_CiocanulSus_camp Zdrobitor_Ferit Zdrobitor_Stat Zdrobitor_Cazut '
    'Aruncator_Zimtat Aruncator_Ferit Aruncator_Stat Aruncator_Cazut '
    'Tobosar_Bat Tobosar_Ferit Tobosar_Stat Tobosar_Cazut').split()]
POZE_NOI = [(POZE + n + '.png', L + n + '.png') for n in (
    'Orc2_Atac Orc2_Racnet Orc2_Lovit Orc2_Ferit Orc2_Stat Orc2_Cazut '
    'Orc3_Atac Orc3_Racnet Orc3_Lovit Orc3_Ferit Orc3_Stat Orc3_Cazut '
    'Scutas_Izbitura Scutas_Pavaza Scutas_Lovit Scutas_Ferit Scutas_Stat Scutas_Cazut '
    'Vanator_Sulita Vanator_Panda Vanator_Lovit Vanator_Ferit Vanator_Stat Vanator_Cazut '
    'Stegar_Atac Stegar_SteagulSus Stegar_Lovit Stegar_Ferit Stegar_Stat Stegar_Cazut').split()]
for _n in ('Orc2', 'Orc3', 'Scutas', 'Vanator', 'Stegar'):
    POZE_NOI += [(f'{POZE}{_n}_Fata.png', f'{F}{_n}.png'), (f'{UNITY}{_n}.psb', f'{PERS}{_n}/{_n}.psb')]
# pozele din joc care se schimbă cu cele îndreptate: cum erau (provizorii, din 13 decembrie 2026)
VECHI = {L + 'Orc_Atac.png': '8254decf81a67892497cc484211d2fae0e865634', L + 'Orc_Lovit.png': 'ced272d055a213f7362beba0074ad2c535326fb0'}

# ---------------------------------------------------------------- Surse/lovituri.txt
def fisa(n, atac, lovit, lat, h, ferit, cazut):
    return (f'lovituri={L}{n}.asset|{L}{atac}.png|{L}{lovit}.png|0.95|{lat}|{h}|{L}{n}_Ferit.png|{ferit}|{L}{n}_Stat.png|1|'
            f'{L}{n}_Cazut.png|{cazut}|0')

LOV_ACUM = [  # (rândul de acum, rândul întregit)
    (f'lovituri={L}{n}.asset|{L}{n}_Atac.png|{L}{n}_Lovit.png|0.95|{lat}|{h}', fisa(n, n + '_Atac', n + '_Lovit', lat, h, fe, ca))
    for n, lat, h, fe, ca in (('Orc', '0.5', '1.00', '0.91', '0.72'), ('Zdrobitor', '0.5', '1.00', '0.89', '0.75'),
                              ('Aruncator', '0.45', '1.01', '0.92', '0.78'), ('Tobosar', '0.45', '1.00', '0.91', '0.65'))]
NOTA_ACUM = ('# Orcii, întregiți (Claude, 24 decembrie 2026; Surse/Orci/README.md): ferit, în picioare și căzut. „Căzut” e îngenuncheat, ca\n'
             '# în desenele autorului; pe câmp, inamicii căzuți se văd așa o clipă, apoi se sting (pasul R2).')
NOTA_VECHE = '# în desenele autorului; pe câmp, inamicii căzuți dispar ca înainte.'      # cum scria înainte de pasul R2
NOTA_NOI = ('# Celelalte două înfățișări ale orcului (Orc2, Orc3) și orcii noi, Scutașul, Vânătorul și Stegarul (Claude, 24 decembrie\n'
            '# 2026; Surse/Orci/README.md). Poza fiecărei fapte își are înălțimea la abilitate, în luptatori.txt; aici e a celui lovit.')
LOV_NOI = [fisa('Orc2', 'Orc2_Atac', 'Orc2_Lovit', '0.5', '1.00', '0.91', '0.72'),
           fisa('Orc3', 'Orc3_Atac', 'Orc3_Lovit', '0.5', '1.00', '0.92', '0.72'),
           fisa('Scutas', 'Scutas_Izbitura', 'Scutas_Lovit', '0.5', '0.872', '0.894', '0.765'),
           fisa('Vanator', 'Vanator_Sulita', 'Vanator_Lovit', '0.62', '0.969', '1.033', '0.766'),
           fisa('Stegar', 'Stegar_Atac', 'Stegar_Lovit', '0.5', '0.763', '0.686', '0.553')]      # față de el cu steag cu tot

# ---------------------------------------------------------------- Surse/luptatori.txt
# poza și înălțimea ei față de el în picioare, pentru faptele a doua ale celor patru (rândurile le scrie L4)
FAPTE_L4 = {'Orc_Racnet': '0.93', 'Zdrobitor_Zdrobirea': '1.05', 'Aruncator_Zimtat': '1.05', 'Tobosar_Lovitura': '0.89'}
POZA_L4 = {'Zdrobitor_Zdrobirea': 'Zdrobitor_CiocanulSus', 'Tobosar_Lovitura': 'Tobosar_Bat'}
CAMP = f'camp={L}Zdrobitor_CiocanulSus_camp.png,1.131'      # cuvântul e în ORCI_1.patch

INALTIMI = {'Orc2_Racnet': '0.94', 'Orc3_Racnet': '0.96', 'Scutas_Izbitura': '0.695', 'Scutas_Pavaza': '0.648',
            'Vanator_Sulita': '0.68', 'Vanator_Panda': '0.691', 'Stegar_Lovitura': '0.745',
            # potrivit după cap ar fi 1.215 (README_C.md), dar atunci stinghia steagului ar ieși pe sus din ecran: 1.05 e cel mai
            # mare număr la care steagul se vede întreg (în lovitură, imaginea e de 1,52 ori mai mare decât pe câmp)
            'Stegar_SteagulSus': '1.05'}
# de la pasul R2: cât stă la pândă, Vânătorul se vede ghemuit și pe câmp, până îi vine rândul
CAMP_NOI = {'Vanator_Panda': f'camp={L}Vanator_Panda.png,0.691'}
ABILITATI = '''abilitate=Assets/Date/Abilitati/Orc2_Lovitura.asset|Toporul|Assets/Art/Interfata/Iconite/Lovitura.png|Assets/Art/Lovituri/Orc2_Atac.png|111/111|110/110|inamic|0|1|0|0|Niciunul|0|0|1|Lovește cu toporul un luptător din față sau de la mijloc.||1|0
abilitate=Assets/Date/Abilitati/Orc2_Racnet.asset|Răcnetul|Assets/Art/Interfata/Abilitati/Strigat.png|Assets/Art/Lovituri/Orc2_Racnet.png|111/111|111/111|sine|0|0|0|0|Atac|2|50|1|Răcnește în loc să lovească: două runde, lovește cu 50% mai tare. O singură dată pe luptă, când a pierdut jumătate din viață.||1|0|1|0|vizual=Strigat
abilitate=Assets/Date/Abilitati/Orc3_Lovitura.asset|Toporul|Assets/Art/Interfata/Iconite/Lovitura.png|Assets/Art/Lovituri/Orc3_Atac.png|111/111|110/110|inamic|0|1|0|0|Niciunul|0|0|1|Lovește cu toporul un luptător din față sau de la mijloc.||1|0
abilitate=Assets/Date/Abilitati/Orc3_Racnet.asset|Răcnetul|Assets/Art/Interfata/Abilitati/Strigat.png|Assets/Art/Lovituri/Orc3_Racnet.png|111/111|111/111|sine|0|0|0|0|Atac|2|50|1|Răcnește în loc să lovească: două runde, lovește cu 50% mai tare. O singură dată pe luptă, când a pierdut jumătate din viață.||1|0|1|0|vizual=Strigat
abilitate=Assets/Date/Abilitati/Scutas_Izbitura.asset|Izbitura cu scutul|Assets/Art/Interfata/Iconite/LovituraScut.png|Assets/Art/Lovituri/Scutas_Izbitura.png|111/111|100/100|inamic|0|1|-10|0|Ametire|1|0|1|Izbește cu scutul pe cineva din față: daune mici, dar dacă nimerește, cel lovit își pierde tura următoare.||1|0|1|0
abilitate=Assets/Date/Abilitati/Scutas_Pavaza.asset|Pavăza|Assets/Art/Interfata/Iconite/Garda.png|Assets/Art/Lovituri/Scutas_Pavaza.png|111/111|111/111|langa|0|0|0|0|Aparat|1|3|1|Se pune cu scutul în fața unui orc rănit de lângă el sau din spatele lui: până la tura lui următoare, primește el loviturile, cu 3 armură în plus.||1|0|1|0
abilitate=Assets/Date/Abilitati/Vanator_Sulita.asset|Sulița|Assets/Art/Interfata/Iconite/Impunsatura.png|Assets/Art/Lovituri/Vanator_Sulita.png|111/111|110/110|inamic strapunge|0|1|0|0|Niciunul|0|0|1|Împinge sulița lungă prin doi deodată: primul de pe o linie și cel din spatele lui.||1|0|1|0
abilitate=Assets/Date/Abilitati/Vanator_Panda.asset|La pândă|Assets/Art/Interfata/Iconite/Contraatac.png|Assets/Art/Lovituri/Vanator_Panda.png|111/111|111/111|sine|0|0|0|0|Riposta|1|0|1|Înfige sulița în pământ și așteaptă: până la tura lui următoare, cine îl lovește de aproape primește înapoi o lovitură de suliță.||1|0|1|0
abilitate=Assets/Date/Abilitati/Stegar_Lovitura.asset|Toporul stegarului|Assets/Art/Interfata/Iconite/Lovitura.png|Assets/Art/Lovituri/Stegar_Atac.png|111/111|110/110|inamic|0|1|0|0|Niciunul|0|0|1|Lovește cu toporul un luptător din față sau de la mijloc.||1|0
abilitate=Assets/Date/Abilitati/Stegar_SteagulSus.asset|Steagul sus|Assets/Art/Interfata/Iconite/Strigat.png|Assets/Art/Lovituri/Stegar_SteagulSus.png|111/111|111/111|aliat|1|0|0|0|Atac|99|25|1|Ridică steagul roșu după ce a căzut alt orc, în afară de Toboșar: cât stă el în picioare, toți orcii lovesc cu 25% mai tare.||1|0|1|0|vizual=Strigat'''.split('\n')
FISE = '''luptator=Assets/Date/Luptatori/Orc2.asset|Orc|Assets/Art/Interfata/Fete/Orc2.png|Assets/Art/Interfata/Fete/Orc2.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|30|3|4|80|5|5|9|5|Assets/Art/Lovituri/Orc2.asset|Un orc cu toporul.|Assets/Art/Personaje/Orc2/Orc2.prefab
abilitati=Assets/Date/Luptatori/Orc2.asset|Assets/Date/Abilitati/Orc2_Lovitura.asset,Assets/Date/Abilitati/Orc2_Racnet.asset
stiute=Assets/Date/Luptatori/Orc2.asset|Assets/Date/Abilitati/Orc2_Lovitura.asset,Assets/Date/Abilitati/Orc2_Racnet.asset
active=Assets/Date/Luptatori/Orc2.asset|Assets/Date/Abilitati/Orc2_Lovitura.asset,Assets/Date/Abilitati/Orc2_Racnet.asset
luptator=Assets/Date/Luptatori/Orc3.asset|Orc|Assets/Art/Interfata/Fete/Orc3.png|Assets/Art/Interfata/Fete/Orc3.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|30|3|4|80|5|5|9|5|Assets/Art/Lovituri/Orc3.asset|Un orc cu toporul.|Assets/Art/Personaje/Orc3/Orc3.prefab
abilitati=Assets/Date/Luptatori/Orc3.asset|Assets/Date/Abilitati/Orc3_Lovitura.asset,Assets/Date/Abilitati/Orc3_Racnet.asset
stiute=Assets/Date/Luptatori/Orc3.asset|Assets/Date/Abilitati/Orc3_Lovitura.asset,Assets/Date/Abilitati/Orc3_Racnet.asset
active=Assets/Date/Luptatori/Orc3.asset|Assets/Date/Abilitati/Orc3_Lovitura.asset,Assets/Date/Abilitati/Orc3_Racnet.asset
luptator=Assets/Date/Luptatori/Scutas.asset|Scutașul|Assets/Art/Interfata/Fete/Scutas.png|Assets/Art/Interfata/Fete/Scutas.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|32|5|3|80|3|3|5|3|Assets/Art/Lovituri/Scutas.asset|Un orc greoi, cu un scut mare, prins în fier.|Assets/Art/Personaje/Scutas/Scutas.prefab
abilitati=Assets/Date/Luptatori/Scutas.asset|Assets/Date/Abilitati/Scutas_Izbitura.asset,Assets/Date/Abilitati/Scutas_Pavaza.asset
stiute=Assets/Date/Luptatori/Scutas.asset|Assets/Date/Abilitati/Scutas_Izbitura.asset,Assets/Date/Abilitati/Scutas_Pavaza.asset
active=Assets/Date/Luptatori/Scutas.asset|Assets/Date/Abilitati/Scutas_Izbitura.asset,Assets/Date/Abilitati/Scutas_Pavaza.asset
luptator=Assets/Date/Luptatori/Vanator.asset|Vânătorul|Assets/Art/Interfata/Fete/Vanator.png|Assets/Art/Interfata/Fete/Vanator.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|26|2|5|80|10|4|8|5|Assets/Art/Lovituri/Vanator.asset|Un vânător orc, în blană de lup, cu suliță lungă.|Assets/Art/Personaje/Vanator/Vanator.prefab
abilitati=Assets/Date/Luptatori/Vanator.asset|Assets/Date/Abilitati/Vanator_Sulita.asset,Assets/Date/Abilitati/Vanator_Panda.asset
stiute=Assets/Date/Luptatori/Vanator.asset|Assets/Date/Abilitati/Vanator_Sulita.asset,Assets/Date/Abilitati/Vanator_Panda.asset
active=Assets/Date/Luptatori/Vanator.asset|Assets/Date/Abilitati/Vanator_Sulita.asset,Assets/Date/Abilitati/Vanator_Panda.asset
luptator=Assets/Date/Luptatori/Stegar.asset|Stegarul|Assets/Art/Interfata/Fete/Stegar.png|Assets/Art/Interfata/Fete/Stegar.png|Assets/Art/Interfata/Iconite/Lovitura.png|-|-|40|5|5|85|8|6|11|8|Assets/Art/Lovituri/Stegar.asset|Cel care duce steagul Craniilor Sângerii.|Assets/Art/Personaje/Stegar/Stegar.prefab
abilitati=Assets/Date/Luptatori/Stegar.asset|Assets/Date/Abilitati/Stegar_Lovitura.asset,Assets/Date/Abilitati/Stegar_SteagulSus.asset
stiute=Assets/Date/Luptatori/Stegar.asset|Assets/Date/Abilitati/Stegar_Lovitura.asset,Assets/Date/Abilitati/Stegar_SteagulSus.asset
active=Assets/Date/Luptatori/Stegar.asset|Assets/Date/Abilitati/Stegar_Lovitura.asset,Assets/Date/Abilitati/Stegar_SteagulSus.asset'''.split('\n')
ARTICULAT = [f'articulat={FI}Orc2.asset|Orcul', f'articulat={FI}Orc3.asset|Orcul']
NOTA_AB = ('# Celelalte două înfățișări ale orcului și orcii noi (propuși de Claude; cifrele, PROVIZORII, din simulator: Surse/Orci/README.md).\n'
           '# Sulița rămâne prima în abilitati=: cu ea răspunde Vânătorul când stă la pândă.')
DUPA = {'Orc': ['Orc2', 'Orc3'], 'Zdrobitor': ['Scutas', 'Vanator', 'Stegar']}      # locul lor în lista F2

se_schimba, erau, lipsa, spus = [], [], [], []


def cu_inaltime(rand):
    f = rand.split('|')
    n = f[0].split('/')[-1][:-len('.asset')]
    if n in INALTIMI:
        if len(f) == 19:      # rândul se oprește la urma armei: fără câmpul 20 s-ar lua înălțimea celui lovit
            f.append('1')
        assert f[19] == '1', rand
        f[19] = INALTIMI[n]
    return '|'.join(f)


def cheia(rand):
    return rand.split('|')[0] + '|'


def pune_randuri(t, fisier, ancora, randuri, nota=None):
    """după rândul care începe cu ancora, rândurile care nu sunt deja acolo"""
    linii = t.split('\n')
    noi = []
    for r in randuri:
        ale = [l for l in linii if l.startswith(cheia(r))]
        if len(ale) > 1:
            lipsa.append(f'{fisier}: de {len(ale)} ori: {cheia(r)}')
        elif ale:
            erau.append(f'{fisier}: {cheia(r)[:-1]}' + ('' if ale[0] == r else ' (alte valori decât ale mele: rămân)'))
        else:
            noi.append(r)
    loc = [i for i, l in enumerate(linii) if l.startswith(ancora)]
    if noi and len(loc) != 1:
        lipsa.append(f'{fisier}: găsit de {len(loc)} ori: {ancora}')
        return t
    for r in noi:
        se_schimba.append(f'{fisier}: + {r[:110]}')
    if noi:
        linii[loc[0] + 1:loc[0] + 1] = ([nota] if nota and nota not in t else []) + noi
    return '\n'.join(linii)


def lovituri_acum(t):
    pus = False
    for vechi, nou in LOV_ACUM:
        linii = t.split('\n')
        if linii.count(nou) == 1:
            erau.append(f'{LOVITURI}: {cheia(nou)[:-1]}')
        elif linii.count(vechi) == 1:
            linii[linii.index(vechi)] = nou
            t, pus = '\n'.join(linii), True
            se_schimba.append(f'{LOVITURI}: întregit {cheia(nou)[:-1]}')
        else:
            lipsa.append(f'{LOVITURI}: găsit de {linii.count(vechi)} ori: {vechi}')
    if pus and NOTA_ACUM not in t:
        r = LOV_ACUM[0][1]
        t = t.replace(r, NOTA_ACUM + '\n' + r, 1)
    return t


def fapte_l4(t, are_camp):
    linii = t.split('\n')
    for n, h in FAPTE_L4.items():
        ale = [i for i, l in enumerate(linii) if l.startswith(f'abilitate={AB}{n}.asset|')]
        poza = f'{L}{POZA_L4.get(n, n)}.png'
        if len(ale) > 1:
            lipsa.append(f'{LUPTATORI}: de {len(ale)} ori: {n}')
            continue
        f = linii[ale[0]].split('|') if ale else []
        if not ale or f[3] == f'{L}Tobosar_Atac.png':      # Bățul de tobă există și azi, cu rândul și poza vechi
            spus.append(f'{n}: rândul lui e al pasului L4 și nu e încă aici. Când vine: poza {poza.split("/")[-1]} (câmpul 4), înălțimea {h} (câmpul 20)')
            continue
        ce = []
        if f[3] == '-':
            f[3] = poza
            ce.append('poza')
        elif f[3] != poza:
            spus.append(f'{n}: are altă poză, {f[3]}: rămâne')
            continue
        if len(f) == 19:      # rândul se oprește la urma armei: fără câmpul 20 s-ar lua înălțimea atacului
            f.append('1')
        if f[19] == '1':
            f[19] = h
            ce.append('înălțimea ' + h)
        if n == 'Zdrobitor_Zdrobirea' and 'camp=' not in linii[ale[0]]:
            if are_camp:
                f = f[:21] + [' '.join(x for x in (f[21] if len(f) > 21 else '', CAMP) if x)]
                ce.append('ciocanul ridicat pe câmp')
            else:
                spus.append('Zdrobitor_Zdrobirea: ciocanul ridicat pe câmp cere întâi ORCI_1.patch (cuvântul camp=); apoi rulează din nou')
        if ce:
            linii[ale[0]] = '|'.join(f)
            se_schimba.append(f'{LUPTATORI}: {n}: ' + ', '.join(ce))
        else:
            erau.append(f'{LUPTATORI}: {n}')
    return '\n'.join(linii)


def lista_inamici(t):
    linii = t.split('\n')
    ale = [i for i, l in enumerate(linii) if l.startswith('inamici=')]
    if len(ale) != 1:
        lipsa.append(f'{LUPTATORI}: găsit de {len(ale)} ori: inamici=')
        return t
    ei = linii[ale[0]][len('inamici='):].split(',')
    for dupa, noi in DUPA.items():
        if ei.count(f'{FI}{dupa}.asset') != 1:
            lipsa.append(f'{LUPTATORI}: inamici= nu are {dupa} exact o dată')
            continue
        loc = ei.index(f'{FI}{dupa}.asset') + 1
        for n in noi:
            a = f'{FI}{n}.asset'
            if a in ei:
                erau.append(f'{LUPTATORI}: inamici= {n}')
                loc = ei.index(a) + 1
            else:
                ei.insert(loc, a)
                loc += 1
                se_schimba.append(f'{LUPTATORI}: inamici= + {n}')
    linii[ale[0]] = 'inamici=' + ','.join(ei)
    return '\n'.join(linii)


def main():
    a = sys.argv[1:]
    part = a[a.index('--part') + 1] if '--part' in a and a.index('--part') + 1 < len(a) else None
    if not a or a[0].startswith('-') or part not in ('acum', 'noi'):
        print(__doc__)
        return 2
    root, scrie, peste = a[0].rstrip('/\\'), '--scrie' in a, '--inlocuieste' in a
    texte, crlf = {}, {}
    for f in (LOVITURI, LUPTATORI):
        t = open(f'{root}/{f}', encoding='utf-8', newline='').read()
        crlf[f] = '\r\n' in t
        texte[f] = t.replace('\r\n', '\n')
    inainte = dict(texte)
    if NOTA_VECHE in texte[LOVITURI]:
        texte[LOVITURI] = texte[LOVITURI].replace(NOTA_VECHE, NOTA_ACUM.split('\n')[1])
        se_schimba.append(f'{LOVITURI}: nota despre cei căzuți')

    if part == 'acum':
        texte[LOVITURI] = lovituri_acum(texte[LOVITURI])
        c = f'{root}/{CONSTRUCTOR}'
        texte[LUPTATORI] = fapte_l4(texte[LUPTATORI], os.path.exists(c) and 'kv[0] == "camp"' in open(c, encoding='utf-8').read())
    else:
        if texte[LUPTATORI].count(f'\nabilitate={AB}Orc_Racnet.asset|') != 1:
            lipsa.append(f'{LUPTATORI}: Răcnetul orcului (Orc_Racnet) nu e aici: întâi pasul L4, cu regulile inamicilor')
        texte[LOVITURI] = pune_randuri(texte[LOVITURI], LOVITURI, f'lovituri={L}Tobosar.asset|', LOV_NOI, NOTA_NOI)
        t, randuri = texte[LUPTATORI], []
        for r in (cu_inaltime(r) for r in ABILITATI):
            n = r.split('|')[0].split('/')[-1][:-len('.asset')]
            if n in CAMP_NOI:
                cu = f'{r}|{CAMP_NOI[n]}'
                if t.count(f'\n{r}\n') == 1:      # scris înainte de pasul R2, fără poza lui de pe câmp
                    t = t.replace(f'\n{r}\n', f'\n{cu}\n')
                    se_schimba.append(f'{LUPTATORI}: {n}: poza lui pe câmp')
                r = cu
            randuri.append(r)
        t = pune_randuri(t, LUPTATORI, f'abilitate={AB}Tobosar_Lovitura.asset|', randuri, NOTA_AB)
        t = pune_randuri(t, LUPTATORI, f'active={FI}Tobosar.asset|', FISE)
        t = pune_randuri(t, LUPTATORI, f'articulat={FI}Orc.asset|', ARTICULAT)
        texte[LUPTATORI] = lista_inamici(t)
        spus.append('Stegarul e în fișe și în lista F2, dar nu în vreo luptă: la pod vine cu Toboșarul, la pasul T')

    copii = []
    for de, la in POZE_ACUM if part == 'acum' else POZE_NOI:
        if not os.path.exists(f'{root}/{de}'):
            lipsa.append('nu există ' + de)
            continue
        if os.path.exists(f'{root}/{la}'):
            nou, acolo = (open(f'{root}/{x}', 'rb').read() for x in (de, la))
            if nou == acolo:
                erau.append(la)
                continue
            if hashlib.sha1(acolo).hexdigest() != VECHI.get(la) and not peste:
                lipsa.append(f'{la}: e deja acolo, și e alta (--inlocuieste, dacă a mea trebuie pusă peste)')
                continue
            se_schimba.append(f'poza {la} (în locul celei de acum)')
        else:
            se_schimba.append('poza ' + la)
        copii.append((de, la))

    for s in se_schimba:
        print('  se schimbă:', s)
    for s in erau:
        print('  era deja:', s)
    for s in spus:
        print('  de știut:', s)
    for s in lipsa:
        print('  !!', s)
    print(f'{part}: {len(se_schimba)} de schimbat, {len(erau)} erau deja, {len(lipsa)} nepotriviri')
    if lipsa:
        print('Nu s-a scris nimic.')
        return 1
    if not se_schimba:
        print('Nimic de scris: totul e deja pus.')
        return 0
    if not scrie:
        print('Probă: nu s-a scris nimic (--scrie).')
        return 0
    for de, la in copii:
        os.makedirs(os.path.dirname(f'{root}/{la}'), exist_ok=True)
        shutil.copyfile(f'{root}/{de}', f'{root}/{la}')
    for f, t in texte.items():
        if t == inainte[f]:
            continue
        d, tmp = tempfile.mkstemp(dir=os.path.dirname(f'{root}/{f}'), prefix='._o_', suffix='.tmp')
        with os.fdopen(d, 'w', encoding='utf-8', newline='') as h:
            h.write(t.replace('\n', '\r\n') if crlf[f] else t)
        os.replace(tmp, f'{root}/{f}')
    print('SCRIS. Urmează comenzile din Editor (LIPIRE_ORCI.md).')
    return 0


sys.exit(main())
