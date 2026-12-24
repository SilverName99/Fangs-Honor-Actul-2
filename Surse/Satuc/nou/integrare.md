# Sătucul refăcut: ce trebuie schimbat ca imaginile noi să intre în joc

Scris de etapa 1 (proba pe han), 24 decembrie 2026. Etapele de artă nu ating jocul: nu rulează Unity, nu schimbă nimic în `Assets/`, nu schimbă uneltele care există și nici sursele vii ale sătucului (`Surse/Satuc/*.txt`). Aici se strânge, pentru pasul care pune sătucul în joc, tot ce are de schimbat. Fiecare etapă adaugă la sfârșit partea ei.

Tot ce e mai jos e „propus de Claude”. Cifrele de așezare sunt citite de pe imagini și se potrivesc din ochi în editor.

## 1. Uneltele noi (fișiere noi în `Tools/img/`, nimic vechi atins)

| Unealta | Ce face | Unde e folosită |
|---|---|---|
| `masoara_baum.py` | spune dacă o imagine e în intervalele Baumului (zonă, noapte, hartă, piesă, om) | la primirea fiecărei imagini |
| `potoleste_zona.py` | strânge cadrul pe clădire, potolește (detaliu, saturație, lumină, roșu), ascute puțin, răcește o noapte | zone |
| `taie_piesa.py` | taie o clădire din hartă după contur, zi și noapte, și scrie rândul `piesa=` | baza pieselor; varianta minimă |
| `noapte_ca_baum.py` | face noaptea dintr-o zi nouă, cu culorile unei perechi zi–noapte a Baumului; și varianta cu geamurile aprinse | nopțile pieselor și ale zonelor |
| `margine_curata.py` | scoate dunga albicioasă de pe conturul unei imagini cu fundal străveziu | piese, oameni, portrete |
| `sat_piese.py` | pagina în care se mută și se măresc piesele pe harta goală; imaginea de probă a hărții compuse | așezarea pieselor |
| `plansa_baum.py` | planșe: fiecare imagine lângă perechea ei din Baum, cu cifrele | ce vede cel care aprobă |

Câte un paragraf pentru fiecare e în `Tools/README.md`, la „Satul (Baum)”.

## 2. Ce are de schimbat pasul de integrare în uneltele care există

### 2.1 Mutatul pieselor în editorul satului (`Tools/img/sat_editor.py`, `sat_editor.html`)

Planul cerea ca autorul să mute piesele în editorul satului. Editorul le lipește acum în fundal (`sat_editor.py:75-80`) și nu le poate muta. Sunt două căi:

- **Fără nicio schimbare (gata acum):** `python Tools/img/sat_piese.py <harta.txt> --pagina _teste/editor/satuc_piese.html`. Pagina mută și mărește piesele și scrie rândurile `piesa=` întregi în `<vedere>.piese.txt`; ele se copiază în specificația hărții, în locul celor vechi.
- **Dacă se vrea totul într-un singur editor:**
  1. în `sat_editor.py`, piesele nu se mai lipesc în `fundal` (rândurile 75–80): se trimit paginii ca listă, cum se trimit personajele (`personaje`, rândurile 82–89), cu `id`, `x`, `y`, `scara`, imaginea de zi și raportul lățime/înălțime;
  2. în `sat_editor.html`, piesele se desenează ca personajele și primesc aceleași gesturi (tras cu mouse-ul, Shift + rotița pentru mărime, săgețile câte un pixel); la „Salvează” se scrie câte un rând `piesa_loc=<id>|<x>|<y>|<scara>` în `<vedere>.aranjare.txt`;
  3. `sat_imagini.py:cu_aranjare` (rândurile 46–73) și `SatBuilder.cs:CuAranjare` (rândurile 661–693) pun `piesa_loc` peste câmpurile 3–5 ale rândului `piesa=` cu același id, exact cum pun `personaj_loc` peste `personaj=`.

### 2.2 Umbra de sub oameni (`Tools/unity/SatBuilder.cs`)

Oamenii puși cu `personaj=` n-au umbră (rândurile 866–889); au doar trecătorii (`tr.umbra`, rândul 1787). În imaginile noi, hangița stă pe pământul din fața hanului, lângă umbre lungi, și pare lipită. De adăugat, în bucla `personaj` (după `Pune(dosar, az, f[0], …)`, rândul 873): un copil cu imaginea `umbra` din `Assets/Art/Baum/Efecte` (aceeași ca la trecători), sub tălpi, lat cam cât 60% din lățimea omului, turtit, cu opacitatea 0,35 ziua, desenat sub om (ordinea 19). PROVIZORIU: mărimea și opacitatea se potrivesc din ochi.

### 2.3 Nimic de schimbat pentru piese, nopți și varianta luminată

Verificat în cod, pe 24 decembrie:
- `piesa=`, `temelie=`, `varianta=`, `fereastra=` (hartă) și `varianta_fundal=`, `blocat=`, `decupaj=`, `leagana=` (zonă) există deja (`sat_imagini.py:361-386`, `SatBuilder.cs:717-730`, `:745-792`);
- o hartă cu piese dă singură 15 minute de mers până la o zonă (`SatBuilder.cs:514-517`);
- noaptea unei piese se pune singură exact peste zi (`sat_imagini.py:376-377`). Piesele de noapte făcute cu `noapte_ca_baum.py` au deja aceeași formă și aceeași mărime ca ziua.

### 2.4 Portretele (`Surse/Dialog/portrete.txt`, `Tools/img/portrete_dialog.py`)

Un rând nou, ca la Finn (calea poate începe cu `Surse/`): `portret=hangita|normal|Surse/Satuc/portrete/hangita_normal.png`. `portrete_dialog.py` îl aduce singur la cel mult 1000 px. Discuțiile sătucului sunt încă în formatul vechi, cu o singură replică și fără emoție, deci se va vedea doar „normal” (`_teste/revizie/date/satuc_plan.md`, 0.1).

## 3. Ce are de schimbat în sursele sătucului: hanul

Imaginile probei poartă sufixul căii (`_c1` = calea aleasă, `_c2` = cealaltă, `_c0` = fără credite). La integrare, cele alese se copiază cu numele din plan:

| Din `Surse/Satuc/nou/` | În `Surse/Satuc/` | Nr. din plan |
|---|---|---|
| `harta/piesa_han_c1.png`, `piesa_han_c1_noapte.png` | `harta/piesa_han.png`, `piesa_han_noapte.png` | M3, M4 |
| `zone/han_c1.png`, `han_c1_noapte.png` | `zone/han.png`, `han_noapte.png` | M15, M16 |
| `zone/han_c1_noapte_luminat.png` | `zone/han_noapte_luminat.png` | M17 |
| `oameni/hangita_matura_c1.png` | `oameni/hangita_matura.png` | M27 |
| `portrete/hangita_normal_c1.png` | `portrete/hangita_normal.png` (sau `Surse/Dialog/satuc/`) | unul din M37–M51 |

Imaginile de acum trec atunci în `Surse/Satuc/vechi2/` (planul, pasul 12), nu se șterg.

### 3.1 `Surse/Satuc/han.txt` (zona)

Rândurile noi, pentru `zone/han.png` (1920×1080). Punctele sunt citite de pe imagine.

```
fundal=Surse/Satuc/zone/han.png|Surse/Satuc/zone/han_noapte.png
# hanul luminat cât e deschis (ca taverna: Surse/Baum/taverna.txt)
varianta_fundal=Surse/Satuc/zone/han_noapte_luminat.png|18|23|noapte

# hangița mătură în fața pragului (planul: 6–11 afară; restul zilei în sală, când va exista)
personaj=hangita|Surse/Satuc/oameni/hangita_matura.png|0.262|0.872|0.225|6|23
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
- Cutiile geamurilor aprinse, dacă varianta luminată se face din nou cu `noapte_ca_baum.py`: `--luminat 328,662,378,748 --luminat 525,668,658,768 --luminat 836,676,878,756 --luminat 1108,688,1158,765 --luminat 1252,702,1302,788 --revarsare 1.6`.

### 3.2 `Surse/Satuc/satuc.txt` (harta)

Piesa hanului nu poate sta pe harta de acum: acolo hanul e pictat în imagine. Intră odată cu harta goală (etapa hărții). Atunci:

```
estompare=0.7|1.5
estompare=0.8|3
estompare=0.9|5
tranzitie=0.08
piesa=han|han|<x>|<y>|0.32|Surse/Satuc/harta/piesa_han.png|Surse/Satuc/harta/piesa_han_noapte.png
temelie=han|<x,y x,y ...>
fereastra=<x>|<y>|18|22|17.5|23|0.8
```

- `contur=han|…` se scoate: locul are piesă.
- Scara 0,32: piesa are 1681×1228 px, deci 346 px pe ecran; clădirea e cea mai mare a sătucului (planul: 0,30–0,34). Pe harta goală a Baumului, lângă tavernă (0,27), se vede în `planse/01_piesa_han.jpg`.
- `temelie=` (pe unde trec oamenii prin față și prin spate) și `fereastra=` (geamurile care se aprind seara pe hartă, până la 23) se scriu după ce piesa are loc pe hartă: sunt în pixelii hărții. Piesa de noapte are toate geamurile stinse, ca piesa de noapte a tavernei.

### 3.3 `Surse/Baum/program.txt`

Rândul 84 (`p=han|06:00|23:00|Hangița e la han: rații, un pat, vești.`) rămâne până există sala. Textul de pe fișă îl scrie echipa de poveste.

## 4. Rețeta cu care s-a făcut hanul (calea aleasă), pentru celelalte locuri

Prompturile întregi sunt în `README.md`, lângă fiecare imagine. Pe scurt:

1. **Piesa.** Clădirea se taie din harta de acum (`taie_piesa.py`, cu un contur tras pe forma ei). Seedream 5.5, 1,5K, 4:3, fundal transparent, două imagini: piesa Actului 1 cea mai apropiată (baza: tușa, camera, lumina, peticul de pământ) și clădirea tăiată (doar proiectul). Promptul spune ce se păstrează din bază și descrie clădirea nouă, parte cu parte. Apoi `margine_curata.py --strange 1`, `curata_desen.py --margin 8`, `masoara_baum.py --tip piesa --scara <scara>`.
2. **Noaptea piesei.** `aliniaza.py` pune întâi noaptea piesei din Baum peste ziua ei; apoi `noapte_ca_baum.py piesa.png piesa_noapte.png --pereche <piesa Baum zi> <noaptea ei aliniată>`.
3. **Zona.** Seedream 5.5, 1,5K, 16:9, două imagini: zona Actului 1 cea mai apropiată (baza) și piesa nouă (proiectul clădirii). Promptul cere: aceeași cameră, lumină, tușă și prim-plan estompat; clădirea înlocuită; fundalul schimbat (câmpie, nu pădurea Baumului); cerul locului. Apoi `potoleste_zona.py --pe-cladire <cutia clădirii> --fara-rosu --ascute 0.7 --jos -` și `masoara_baum.py --tip zona`.
4. **Noaptea zonei.** `noapte_ca_baum.py zi.png noapte.png --pereche <zona Baum zi> <zona Baum noapte>`. Fără credite, exact peste zi.
5. **Omul la treabă.** Seedream 5.5, 1K, 3:4, fundal transparent, trei imagini: poza de lucru din Actul 1 (baza de stil), omul de acum (fața și hainele), zona nouă (doar lumina). Apoi `margine_curata.py`, `curata_desen.py --margin 6`, `masoara_baum.py --tip om`.
6. **Portretul.** Nano Banana 3, 2K, 3:4, fundal transparent, două imagini: un portret al Actului 1 (baza de cadru) și omul de acum. Apoi `margine_curata.py`, `curata_desen.py --margin 0`.

Ce s-a învățat și trebuie ținut minte:
- **Nu se dă modelului o imagine a Baumului „ca model” la o editare care trebuie să păstreze clădirea** (noapte, variantă luminată): la hanul luminat, Nano Banana 3 a copiat parterul tavernei sub cerdacul hanului și a mutat cadrul. Nopțile și varianta luminată se fac din unealtă.
- Seedream 5.5 la 1,5K dă 2048×1152 (destul pentru 1920×1080) cu 1 credit, nu 1,5. Zona iese puțin mai moale decât taverna (claritate 102 față de 196) și se ascute din unealtă; la 2K ar ieși poate destul de clară fără asta.
- Seedream lasă o dungă albicioasă pe marginea peticului de pământ al piesei: `margine_curata.py --strange 1`.
- GPT Image 2.6 ține bine proiectul clădirii, dar iese mai luminos, mai colorat și mai „desenat”; se poate potoli în cifre, nu și în fel.
