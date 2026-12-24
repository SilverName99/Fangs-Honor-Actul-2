# Sătucul refăcut: ce trebuie schimbat ca imaginile noi să intre în joc

Scris de etapa 1 (proba pe han), 24 decembrie 2026; adus la zi după judecată (runda 2) și de etapa 2, cu amândouă rundele ei (harta și piesele: partea 5). Etapele de artă nu ating jocul: nu rulează Unity, nu schimbă nimic în `Assets/`, nu schimbă uneltele care există și nici sursele vii ale sătucului (`Surse/Satuc/*.txt`). Aici se strânge, pentru pasul care pune sătucul în joc, tot ce are de schimbat. Fiecare etapă adaugă la sfârșit partea ei.

Tot ce e mai jos e „propus de Claude”. Cifrele de așezare sunt citite de pe imagini și se potrivesc din ochi în editor.

## 1. Uneltele noi (fișiere noi în `Tools/img/`, nimic vechi atins)

| Unealta | Ce face | Unde e folosită |
|---|---|---|
| `masoara_baum.py` | spune dacă o imagine e în intervalele Baumului (zonă, noapte, hartă, piesă, om) | la primirea fiecărei imagini |
| `potoleste_zona.py` | strânge cadrul pe clădire, potolește (detaliu, saturație, lumină, roșu), ascute puțin, răcește o noapte | zone |
| `taie_piesa.py` | taie o clădire din hartă după contur, zi și noapte, și scrie rândul `piesa=` | baza pieselor; varianta minimă |
| `noapte_ca_baum.py` | face noaptea dintr-o zi nouă, cu culorile unei perechi zi–noapte a Baumului, după o rețetă (`.txt`) de lângă imagine | nopțile pieselor și ale zonelor |
| `noapte_luminata.py` | aprinde geamurile și felinarele într-o noapte și lasă lumina lor să cadă pe ce e în jur, după un fișier de lumini | hanul deschis (18–23) |
| `margine_curata.py` | scoate dunga albicioasă de pe conturul unei imagini cu fundal străveziu | piese, oameni, portrete |
| `sat_piese.py` | pagina în care se mută și se măresc piesele pe harta goală; imaginea de probă a hărții compuse | așezarea pieselor |
| `plansa_baum.py` | planșe: fiecare imagine lângă perechea ei din Baum, cu cifrele | ce vede cel care aprobă |
| `curata_piesa.py` | îndreaptă o imagine loc cu loc, după o rețetă: acoperă, șterge, copiază, schimbă culoarea unui loc | harta goală, piesele, ziua |
| `tusa_din_baum.py` | coase peste pământul prea neted smocurile și bulgării unei imagini a Baumului | harta goală, iarba țarcului |
| `noapte_culori.py` | pasul al doilea al nopții: aduce înapoi verdele ierbii și brunul lemnului, stinge soarele rămas, ridică lucirile | nopțile făcute cu `noapte_ca_baum.py` |
| `noapte_din_model.py` | aduce la nopțile Baumului o noapte făcută de model (una sau o foaie cu mai multe piese) | nopțile celor cinci piese |
| `umbra_zilei.py` | ridică umbra lăsată ziua de o streașină, un horn, un copac, ca să nu rămână în noapte; poate și să pună doar un loc dintr-o imagine peste alta | zona hanului, noaptea; la piese, prin rețeta lui `noapte_din_model.py` |
| `pajiste_din_baum.py` | face o pajiște din iarba, pietricelele și pietrele hărților Baumului | harta goală |
| `stele_din_baum.py` | pune pe un cer de noapte stelele mărunte ale Baumului | noaptea hărții goale |
| `piesa_luminata.py` | aprinde geamurile și felinarele unei piese de pe hartă | hanul deschis, pe hartă |

Câte un paragraf pentru fiecare e în `Tools/README.md`, la „Satul (Baum)”.

## 2. Ce are de schimbat pasul de integrare în uneltele care există

### 2.1 Mutatul pieselor în editorul satului (`Tools/img/sat_editor.py`, `sat_editor.html`)

Planul cerea ca autorul să mute piesele în editorul satului. Editorul le lipește acum în fundal (`sat_editor.py:75-80`) și nu le poate muta. Sunt două căi:

- **Fără nicio schimbare (gata acum):** `python Tools/img/sat_piese.py <harta.txt> --pagina _teste/editor/satuc_piese.html`. Pagina mută și mărește piesele și scrie rândurile `piesa=` întregi în `<vedere>.piese.txt`; ele se copiază în specificația hărții, în locul celor vechi.
- **Dacă se vrea totul într-un singur editor:**
  1. în `sat_editor.py`, piesele nu se mai lipesc în `fundal` (rândurile 75–80): se trimit paginii ca listă, cum se trimit personajele (`personaje`, rândurile 82–89), cu `id`, `x`, `y`, `scara`, imaginea de zi și raportul lățime/înălțime;
  2. în `sat_editor.html`, piesele se desenează ca personajele și primesc aceleași gesturi (tras cu mouse-ul, Shift + rotița pentru mărime, săgețile câte un pixel); la „Salvează” se scrie câte un rând `piesa_loc=<id>|<x>|<y>|<scara>` în `<vedere>.aranjare.txt`;
  3. `sat_imagini.py:cu_aranjare` (rândurile 46–73) și `SatBuilder.cs:CuAranjare` (rândurile 661–693) pun `piesa_loc` peste câmpurile 3–5 ale rândului `piesa=` cu același id, exact cum pun `personaj_loc` peste `personaj=`.

### 2.2 Umbra de sub oameni (`Tools/unity/SatBuilder.cs`): obligatorie

**Niciun om al sătucului nu intră în joc fără umbră sub tălpi** (cerut la judecată).

Oamenii puși cu `personaj=` n-au umbră (rândurile 866–889); au doar trecătorii (`tr.umbra`, rândul 1787). În imaginile noi, hangița stă pe pământul din fața hanului, lângă umbre lungi, și pare lipită. De adăugat, în bucla `personaj` (după `Pune(dosar, az, f[0], …)`, rândul 873): un copil cu imaginea `umbra` din `Assets/Art/Baum/Efecte` (aceeași ca la trecători), sub tălpi, lat cam cât 60% din lățimea omului, turtit, cu opacitatea 0,35 ziua, desenat sub om (ordinea 19). PROVIZORIU: mărimea și opacitatea se potrivesc din ochi.

### 2.3 Nimic de schimbat pentru piese, nopți și varianta luminată

Verificat în cod, pe 24 decembrie:
- `piesa=`, `temelie=`, `varianta=`, `fereastra=` (hartă) și `varianta_fundal=`, `blocat=`, `decupaj=`, `leagana=` (zonă) există deja (`sat_imagini.py:361-386`, `SatBuilder.cs:717-730`, `:745-792`);
- o hartă cu piese dă singură 15 minute de mers până la o zonă (`SatBuilder.cs:514-517`);
- noaptea unei piese se pune singură exact peste zi (`sat_imagini.py:376-377`). Piesele de noapte făcute cu `noapte_ca_baum.py` au deja aceeași formă și aceeași mărime ca ziua.

### 2.4 Portretele (`Surse/Dialog/portrete.txt`, `Tools/img/portrete_dialog.py`)

Un rând nou, ca la Finn (calea poate începe cu `Surse/`): `portret=hangita|normal|Surse/Satuc/portrete/hangita_normal.png`. `portrete_dialog.py` îl aduce singur la cel mult 1000 px. Discuțiile sătucului sunt încă în formatul vechi, cu o singură replică și fără emoție, deci se va vedea doar „normal” (`_teste/revizie/date/satuc_plan.md`, 0.1).

## 3. Ce are de schimbat în sursele sătucului: hanul

Imaginile finale au deja numele din plan. Se copiază **doar** `.png`-urile din `harta/`, `zone/`, `oameni/` și `portrete/`:

| Din `Surse/Satuc/nou/` | În `Surse/Satuc/` | Nr. din plan |
|---|---|---|
| `harta/piesa_han.png`, `piesa_han_noapte.png`, `piesa_han_noapte_luminata.png` | `harta/`, cu același nume | M3, M4 |
| `zone/han.png`, `han_noapte.png` | `zone/`, cu același nume | M15, M16 |
| `zone/han_noapte_luminat.png` | `zone/`, cu același nume | M17 |
| `oameni/hangita_matura.png` | `oameni/`, cu același nume | M27 |
| `portrete/hangita_normal.png` | `portrete/` (sau `Surse/Dialog/satuc/`) | unul din M37–M51 |

- **Hangița nouă e gata** (24 decembrie): `hangita_matura.png` și `hangita_normal.png` de aici sunt ale ei, la fel și `oameni/hangita_model.png` (cu pâinea și ulciorul), care ia locul pozei din joc până intră hanul nou; în hanul de acum, scara ei e 0,43, nu 0,40, fiindcă e mai înaltă. Detaliile sunt în `oameni/HANGITA.md`.
- **Nu se copiază nimic din `proba/`** (căile neluate, portretul respins), din `generate/` sau din `planse/`.
- Rețetele (toate fișierele `.txt` din `harta/` și `zone/`) rămân în `nou/`: nu sunt specificații de vederi.
- `zone/han.png` și `han_noapte.png` există deja în `Surse/Satuc/zone/`, cu imaginile vechi: acelea trec întâi în `Surse/Satuc/vechi2/` (planul, pasul 12), nu se șterg.

### 3.1 `Surse/Satuc/han.txt` (zona)

Rândurile noi, pentru `zone/han.png` (1920×1080). Punctele sunt citite de pe imagine.

```
fundal=Surse/Satuc/zone/han.png|Surse/Satuc/zone/han_noapte.png
# hanul luminat cât e deschis (ca taverna: Surse/Baum/taverna.txt)
varianta_fundal=Surse/Satuc/zone/han_noapte_luminat.png|18|23|noapte

# hangița mătură în fața pragului (planul: 6–11 afară; restul zilei în sală, când va exista)
personaj=hangita|Surse/Satuc/oameni/hangita_matura.png|0.262|0.872|0.235|6|23
vorbeste=hangita|Hangița|hangita
cer=360

# firma cu calul și halba se leagănă (ca firma tavernei)
decupaj=firma|150,470 212,470 232,497 232,600 182,652 128,600 128,497
leagana=firma|180|468|2.2|3.6
fum=1455|18|vatra|5|24
# cele două felinare de lângă ușă
lumina=550|712|50|18|23|0.6|0|0
lumina=626|716|50|18|23|0.6|0|0
frunze=20|330|160|260|2
pasari=20|200|6|19.5|8
nori=0.25|12
ceata=0.4|5|10|700|1080
```

- Se scot cele două `lumina=` vechi (610|636 și 1210|596): erau pe imaginea veche.
- Ușa, pentru sala hanului (M26, etapa interioarelor): `loc=sala|Sala hanului|han_sala` și `contur=sala|0.2266,0.6389 0.2656,0.6389 0.2656,0.7870 0.2266,0.7870` (ușa are 75×160 px; conturul se trage apoi pe forma ei, cu streașina). Noaptea, `blocat=` cu gândul lui Vale, ca la tavernă.
- Dacă se schimbă ziua hanului, noaptea și hanul deschis se fac din nou cu comenzile din `README.md` („Ce s-a făcut din unealtă”); amândouă trebuie să stea exact peste zi. Atunci se sare pasul cu `--peste`, care păstrează noaptea de acum peste tot în afara frontonului din dreapta: noaptea nouă e `t2.png`, întreagă.
- La 23, când hanul se stinge, nu se mișcă nimic pe ecran: în afara luminilor, `han_noapte_luminat.png` și `han_noapte.png` sunt la fel pixel cu pixel.

### 3.2 `Surse/Satuc/satuc.txt` (harta)

Piesa hanului intră odată cu harta goală. Rândurile ei (`piesa=`, `temelie=`, `varianta=`, `fereastra=`) sunt în partea 5, împreună cu ale celorlalte piese. `contur=han|…` se scoate: locul are piesă.

### 3.3 `Surse/Baum/program.txt`

Rândul 84 (`p=han|06:00|23:00|Hangița e la han: rații, un pat, vești.`) rămâne până există sala. Textul de pe fișă îl scrie echipa de poveste.

## 4. Rețeta cu care s-a făcut hanul (calea aleasă), pentru celelalte locuri

Prompturile întregi sunt în `README.md`, lângă fiecare imagine. Pe scurt:

1. **Piesa.** Clădirea se taie din harta de acum (`taie_piesa.py`, cu un contur tras pe forma ei). Seedream 5.5, 1,5K, 4:3, fundal transparent, două imagini: piesa Actului 1 cea mai apropiată (baza: tușa, camera, lumina, peticul de pământ) și clădirea tăiată (doar proiectul). Promptul spune ce se păstrează din bază și descrie clădirea nouă, parte cu parte. Apoi `margine_curata.py --strange 1`, `curata_desen.py --margin 8`, `masoara_baum.py --tip piesa --scara <scara>`.
2. **Noaptea piesei**, pe una din două căi. Pentru o singură piesă, din unealtă, în doi pași: `noapte_ca_baum.py piesa.png t.png --reteta <rețeta>`, cu piesa Baumului cea mai apropiată ca pereche (felinarele și geamurile lipite de ele se trag de mână, cu `geam=`), apoi `noapte_culori.py piesa.png t.png piesa_noapte.png --reteta <rețeta>`. Pentru mai multe piese deodată, sau când animalele trebuie culcate: toate pe o foaie, o singură editare a modelului (0,75), apoi `noapte_din_model.py` pentru fiecare (`README.md`, generarea H10). Umbrele zilei nu pleacă singure pe niciuna din căi: se ridică din rețetă (`umbra=`, `ca-lumina=` la `noapte_din_model.py`; `neteda=` la `noapte_ca_baum.py`), apoi se măsoară lumina fiecărui zid, acoperiș și petic de pământ de o parte și de alta a fostei umbre: **cel mult 1,35**, ca pe acoperișul tavernei din Baum.
3. **Zona.** Seedream 5.5, 1,5K, 16:9, două imagini: zona Actului 1 cea mai apropiată (baza) și piesa nouă (proiectul clădirii). Promptul cere: aceeași cameră, lumină și tușă; clădirea înlocuită; fundalul schimbat (câmpie, nu pădurea Baumului); cerul locului; **alt prim-plan estompat decât al bazei** (câte unul pentru fiecare zonă, în `README.md`, „Ce urmează”). Apoi `potoleste_zona.py --pe-cladire <cutia clădirii> --fara-rosu --ascute 0.7 --jos -` și `masoara_baum.py --tip zona`.
4. **Noaptea zonei**, în doi pași: `noapte_ca_baum.py zi.png t.png --reteta <rețeta>`, după modelul `zone/han_noapte.txt`, apoi `noapte_culori.py zi.png t.png noapte.png --reteta <rețeta>`, după modelul `zone/han_noapte_culori.txt`. Fără al doilea pas, iarba iese gri-albastră. Fără credite, exact peste zi. Dacă o streașină lasă ziua o umbră mare pe un zid cu grinzi, ea se scoate întâi din zi: `umbra_zilei.py zi.png zi_fara_umbra.png --reteta <rețeta>`, după modelul `zone/han_noapte_umbre.txt`, iar noaptea se face din ce iese. Se măsoară ca la piese (cel mult 1,35) și se privește la 1:1, luminată de două ori, lângă perechea din Baum.
5. **Omul la treabă.** Seedream 5.5, 1K, 3:4, fundal transparent, trei imagini: poza de lucru din Actul 1 (baza de stil), omul de acum (fața și hainele), zona nouă (doar lumina). Apoi `margine_curata.py`, `curata_desen.py --margin 6`, `masoara_baum.py --tip om`. Fața se compară cu omul din `Surse/Satuc/oameni/`.
6. **Portretul.** **Baza e omul nostru**: bustul tăiat din `Surse/Satuc/oameni/<om>.png`. Portretul Actului 1 se dă doar pentru cadru și lumină, iar promptul descrie fața omului nostru (vârsta, obrajii, bărbia). Nano Banana 3, 2K (0,75); dacă fața iese a celui din Actul 1, GPT Image 2.6, 1K, high (1,25), cum s-a făcut hangița. Apoi `margine_curata.py`, `curata_desen.py --margin 0`. Înainte să rămână, se pune între omul nostru și personajul din Actul 1: trebuie să fie primul, nu al doilea.

Ce s-a învățat și trebuie ținut minte:
- **La portrete, modelul păstrează fața din imaginea de bază.** Cu portretul lui Agnes ca bază, hangița a ieșit Agnes cu părul cărunt, deși promptul cerea fața hangiței. Cifrele erau toate bune.
- **Nu se dă modelului o imagine a Baumului „ca model” la o editare care trebuie să păstreze clădirea** (noapte, variantă luminată): la hanul luminat, Nano Banana 3 a copiat parterul tavernei sub cerdacul hanului. Nopțile și varianta luminată se fac din unealtă.
- O generare reușită doar pe alocuri nu e pierdută: dacă stă exact peste cadru (de măsurat), partea bună se poate lua cu `din=` în fișierul de lumini. Așa a venit lumina felinarelor hanului.
- Seedream 5.5 la 1,5K dă 2048×1152 (destul pentru 1920×1080) cu 1 credit, nu 1,5. Zona iese puțin mai moale decât taverna (claritate 102 față de 196) și se ascute din unealtă; la 2K ar ieși poate destul de clară fără asta.
- Seedream lasă o dungă albicioasă pe marginea peticului de pământ al piesei: `margine_curata.py --strange 1`.
- GPT Image 2.6 ține bine proiectul clădirii, dar iese mai luminos, mai colorat și mai „desenat”; se poate potoli în cifre, nu și în fel.
- Zona de acum, strânsă și potolită (calea 0), nu e plasă de siguranță decât fără cer de apus, copaci roșii și animale tăiate de margine.

## 5. Harta și piesele (etapa 2)

Harta se face acum ca harta Baumului: un fundal gol și șase piese puse peste el. Tot ce urmează e propus de Claude și citit fără erori de `sat_imagini.py`, într-un folder de lucru; în Unity nu s-a încercat nimic.

### 5.1 Imaginile de copiat

| Din `Surse/Satuc/nou/harta/` | În `Surse/Satuc/harta/` | Nr. din plan |
|---|---|---|
| `harta_goala.png`, `harta_goala_noapte.png` | cu același nume | M1, M2 |
| `piesa_han.png`, `piesa_han_noapte.png`, `piesa_han_noapte_luminata.png` | la fel | M3, M4 |
| `piesa_posta.png`, `piesa_posta_noapte.png` | la fel | M5, M6 |
| `piesa_grajduri.png`, `piesa_grajduri_noapte.png` | la fel | M7, M8 |
| `piesa_tarc.png`, `piesa_tarc_noapte.png` | la fel | M9, M10 |
| `piesa_conac.png`, `piesa_conac_noapte.png` | la fel | M11, M12 |
| `piesa_fantana.png`, `piesa_fantana_noapte.png` | la fel | M13, M14 |

- În runda 2 s-au schimbat opt imagini, cu aceleași nume, aceleași mărimi și aceleași locuri: `harta_goala.png`, `harta_goala_noapte.png`, `piesa_conac_noapte.png`, `piesa_posta_noapte.png`, `piesa_grajduri_noapte.png`, `piesa_fantana_noapte.png` și, la zonă, `zone/han_noapte.png` și `zone/han_noapte_luminat.png`. Dacă vreuna a fost copiată mai devreme, se copiază din nou. La 5.2 nu se schimbă nimic.
- Imaginile vechi (`harta.png`, `harta_noapte.png`, `harta_gen.png`, `harta_noapte_gen.png`) trec în `Surse/Satuc/vechi2/harta/`; nu se șterg.
- `Surse/Satuc/nou/satuc_nou.aranjare.txt` se copiază ca `Surse/Satuc/satuc.aranjare.txt`: drumurile oamenilor și locul găinilor. E citit singur, fiindcă stă lângă `satuc.txt`.

### 5.2 `Surse/Satuc/satuc.txt`

Notele din capul fișierului rămân (în rândul 2, „Harta e generată nouă” devine „Harta e compusă din piese”). **Tot restul se înlocuiește** cu rândurile de mai jos. Ce se pierde din cele vechi, fiindcă era pe harta pictată întreagă:
- `fundal=` și toate cele cinci `contur=` (`conac`, `grajduri`, `tarc`, `posta`, `han`): locurile au acum piese, care se aprind pe forma lor;
- toate cele șase `fum=`, `pasari=` și `ceata=`, cu locurile lor vechi.

Cele cinci `loc=`, `repaus=` și `nori=` sunt aceleași ca până acum.

**Rândurile noi**, întregi (aceleași ca în `satuc_nou.txt`, cu căile finale):

```
fundal=Surse/Satuc/harta/harta_goala.png|Surse/Satuc/harta/harta_goala_noapte.png
estompare=0.7|1.5
estompare=0.8|3
estompare=0.9|5
tranzitie=0.08
repaus=0.12|0.08

loc=han|Hanul de la drumul mare|han
loc=posta|Casa mesagerilor|posta
loc=grajduri|Grajdurile regelui|grajduri
loc=tarc|Țarcul zimbracilor|tarc
loc=conac|Curtea boierului|conac
loc=fantana|Fântâna de la răscruce|-
loc=apus|Drumul mare, spre apus|-

piesa=tarc|tarc|0.1729|0.5667|0.25|Surse/Satuc/harta/piesa_tarc.png|Surse/Satuc/harta/piesa_tarc_noapte.png
piesa=conac|conac|0.526|0.4333|0.255|Surse/Satuc/harta/piesa_conac.png|Surse/Satuc/harta/piesa_conac_noapte.png
piesa=posta|posta|0.8344|0.5019|0.22|Surse/Satuc/harta/piesa_posta.png|Surse/Satuc/harta/piesa_posta_noapte.png
piesa=grajduri|grajduri|0.4365|0.6926|0.27|Surse/Satuc/harta/piesa_grajduri.png|Surse/Satuc/harta/piesa_grajduri_noapte.png
piesa=fantana|fantana|0.6542|0.6426|0.155|Surse/Satuc/harta/piesa_fantana.png|Surse/Satuc/harta/piesa_fantana_noapte.png
piesa=han|han|0.8063|0.838|0.32|Surse/Satuc/harta/piesa_han.png|Surse/Satuc/harta/piesa_han_noapte.png

# unde atinge fiecare piesă pământul: cine are tălpile sub linie trece prin față
temelie=tarc|0,462 22,478 33,504 54,528 90,551 136,567 192,584 253,591 320,593 388,588 454,579 512,560 562,548 603,527 628,506 641,478 660,455
temelie=conac|780,398 820,416 870,431 932,441 941,441 947,402 972,402 978,444 1000,455 1050,459 1100,452 1160,437 1205,422 1236,400
temelie=posta|1440,462 1498,483 1545,498 1598,511 1642,520 1690,533 1716,523 1760,505
temelie=grajduri|590,636 612,644 664,662 698,678 732,691 771,705 811,718 850,733 884,717 915,704 960,684 994,668 1023,654 1070,632 1084,622
temelie=fantana|1123,612 1158,596 1162,630 1190,648 1228,664 1250,652 1256,612 1284,608 1290,572 1324,574 1327,633 1344,633 1348,586 1389,626
temelie=han|1325,818 1360,818 1385,836 1420,842 1460,848 1498,850 1560,846 1622,850 1685,848 1702,843 1722,836 1746,822 1785,812

# seara se aprinde doar parterul hanului, cât e deschis
varianta=han|Surse/Satuc/harta/piesa_han_noapte_luminata.png|17.5|23
fereastra=1381|777|8|20|17.5|23|0.3
fereastra=1508|791|8|14|17.5|23|0.3
fereastra=1575.5|785.5|10|18|17.5|23|0.25
fereastra=1612|798|9|18|17.5|23|0.3
lumina=1433|795|36|17.5|23|0.25|0|0
lumina=1451|800|36|17.5|23|0.25|0|0

# drumul spre apus: n-are piesă, deci are contur
contur=apus|0,0.7574 0.0573,0.7519 0.1146,0.7435 0.1250,0.7620 0.1240,0.7806 0.0573,0.7917 0,0.7963

fum=922|211|vatra|5|23
fum=1664|606|vatra|5|24
fum=1558|331|vatra|6|21
pasari=60|300|6|19.5
nori=0.3|12
ceata=0.5|5|10|430|1000

vorbeste=fantana|Fântâna de la răscruce|fantana
```

- Hanul are 0,32 din ecran, cea mai mare clădire; în plan, 0,30–0,34. Celelalte: grajdurile 0,27, conacul 0,255, țarcul 0,25, casa mesagerilor 0,22, fântâna 0,155.
- Pe hartă, hanul se aprinde la 17:30, ca geamurile tavernei pe harta Baumului, și se stinge la 23, când se închide. Zona lui (3.1) începe la 18; dacă se vor deodată, se scrie și acolo 17.5.

### 5.3 Fântâna are nevoie de o discuție

Fără `vorbeste=`, un clic pe fântână ar spune „Până acolo e cale lungă.”, deși e în mijlocul sătucului. Cu `vorbeste=`, dar fără discuție, ar spune „Acum nu are nimic de spus.” Deci cele două intră odată. Textul îl hotărăște echipa de poveste; până atunci, unul provizoriu, pentru `Surse/Satuc/discutii.txt`:

```
# ---- Fântâna de la răscruce (PROVIZORIU, propus de Claude) ----
discutie=fantana|fantana||Fântâna de la răscruce|Jgheabul e lung, făcut pentru zece cai deodată. Apa abia îi acoperă fundul. Lângă el stă un stâlp gros, cu un belciug de fier și cu fâșii de pânză roșie, decolorate de ploi. De el atârnă un răboj crestat, cu semnele puse două câte două.
optiune=fantana|Pleacă||||
```

„Două câte două” se leagă de ce spune boierul mai târziu („Le dăm doi pe an”), fără să o spună înaintea lui.

„Drumul mare, spre apus” (`apus`) e bun și fără discuție: „Până acolo e cale lungă.” Când se leagă plecarea spre Altaris, aici îi e locul.

### 5.4 Ce nu trebuie schimbat

- `Surse/Baum/sat.txt`: vederile sătucului sunt deja acolo, cu aceleași id-uri. Misiunile și discuțiile merg mai departe.
- Uneltele: `piesa=`, `temelie=`, `varianta=`, `fereastra=`, `drum=` și `curte=` există deja (vezi 2.3).
- `Surse/Baum/program.txt`: cele două locuri noi nu au rând acolo; fișa lor arată numele și ce se întâmplă la clic.
- Trecătorii se estompează singuri jos, unde e estompată și harta (`TrecatoriSat.cs`).

### 5.5 De privit în Unity, după ce intră

1. **Butoanele jocului**: nicio clădire sub ele. Pe imaginile compuse, locurile lor sunt libere (`planse/20_asezarea.jpg`): stânga sus 390×280 px; plăcuța cu numele, x 785–1135, y 10–90; ceasul, x 1240–1430, y 10–150; butoanele, de la x 1450, y 20–125; plăcuța convoiului, x 1690–1895, y 135–185; butonul spre sector, x 1725–1910, y 920–1060.
2. **Oamenii pe drumuri**, mai ales la poarta conacului, la fântână și în spatele hanului: să treacă prin față și prin spatele pieselor cum trebuie.
3. **Hanul între 17:30 și 23**: lumina se aprinde lin, iar la 23 nu se mișcă nimic în afara luminilor.
4. **Trecerea de la zi la noapte**: toate piesele stau exact peste zi. Doar zimbracii se culcă; caii rămân în picioare.
5. **Găinile** de la jgheab și **conturul drumului spre apus**, care lucește puțin.
6. **Fumul** celor trei hornuri și ceața de dimineață.

Dacă o piesă trebuie mutată: `python Tools/img/sat_piese.py Surse/Satuc/satuc.txt --pagina _teste/editor/satuc_piese.html`. Pagina scrie doar rândurile `piesa=`. Linia `temelie=`, geamurile, luminile și fumul piesei mutate sunt în pixelii hărții și se mută de mână cu aceeași distanță.

**De la pasul 11_texte (25 decembrie 2026)**: `han.txt` are acum `loc=banca`, `contur=banca` și `vorbeste=banca` (acolo se așteaptă fără bani). Conturul e tras pe hanul vechi; la hanul nou se trage din nou, pe banca de acolo, apoi se rulează `sat_imagini.py` pentru han.
