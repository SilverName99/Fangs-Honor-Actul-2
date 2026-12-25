# Sătucul refăcut: ce trebuie schimbat ca imaginile noi să intre în joc

Scris de etapa 1 (proba pe han), 24 decembrie 2026; adus la zi după judecată (runda 2), de etapa 2, cu amândouă rundele ei (harta și piesele: partea 5), de etapa 3, cu amândouă rundele ei (locurile de aproape și sala hanului: partea 6), și de etapa 4 (oamenii și portretele: partea 7). Etapele de artă nu ating jocul: nu rulează Unity, nu schimbă nimic în `Assets/`, nu schimbă uneltele care există și nici sursele vii ale sătucului (`Surse/Satuc/*.txt`). Aici se strânge, pentru pasul care pune sătucul în joc, tot ce are de schimbat. Fiecare etapă adaugă la sfârșit partea ei.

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
| `termina_zona.py` | face, din imaginea unui loc venită de la model, imaginea din joc: repară loc cu loc, scoate prim-planul din focalizare, o aduce la cifrele Baumului | zilele locurilor de aproape, sala hanului |
| `noapte_zona.py` | pune noaptea făcută de model exact peste zi, îi ridică umbrele soarelui și îi dă lumina și culorile perechii din Baum; face și a doua noapte a unui loc, cu animalele ca ziua | nopțile locurilor de aproape |
| `zi_sub_noapte.py` | face ziua care se vede pe sub noapte de la 21 la 5: ziua noastră, cu animalele deja la locurile lor de noapte | grajdurile, țarcul |
| `desen_din_zi.py` | spune dacă o imagine e moale (`--proba`) și limpezește o noapte moale cu desenul mărunt al zilei ei | proba, la fiecare imagine nouă; nopțile casei mesagerilor și ale grajdurilor |
| `toamna.py` | trece copacii verzi în toamnă, pâlc cu pâlc, sub ceață; noaptea, pe jumătate | țarcul, ziua și noaptea |
| `om_la_loc.py` | aduce un om desenat la locul lui, după o rețetă: haine schimbate, un braț mutat, lumina locului; întregește un animal scos dintr-o imagine; face și emoțiile portretelor | oamenii, animalele, portretele (partea 7) |
| `om_din_bucati.py` | alcătuiește o poză nouă a unui om din bucăți din desenele lui: capul dintr-unul, picioarele din altul, un braț îndoit, trupul aplecat, capul întors | Tessa trage la țintă, Frida aruncă grăunțe, Odo mănâncă (partea 7) |
| `previzualizare_loc.py` | arată un loc cum îl arată jocul la o oră și cu anumite semne ale poveștii: fundalul, oamenii, umbrele, noaptea, ce stă în fața lor | așezarea oamenilor; `planse/*_cu_oameni.png` |

Câte un paragraf pentru fiecare e în `Tools/README.md`, la „Satul (Baum)”.

## 2. Ce are de schimbat pasul de integrare în uneltele care există

### 2.1 Mutatul pieselor în editorul satului (`Tools/img/sat_editor.py`, `sat_editor.html`)

Planul cerea ca autorul să mute piesele în editorul satului. Editorul le lipește acum în fundal (`sat_editor.py:75-80`) și nu le poate muta. Sunt două căi:

- **Fără nicio schimbare (gata acum):** `python Tools/img/sat_piese.py <harta.txt> --pagina _teste/editor/satuc_piese.html`. Pagina mută și mărește piesele și scrie rândurile `piesa=` întregi în `<vedere>.piese.txt`; ele se copiază în specificația hărții, în locul celor vechi.
- **Dacă se vrea totul într-un singur editor:**
  1. în `sat_editor.py`, piesele nu se mai lipesc în `fundal` (rândurile 75–80): se trimit paginii ca listă, cum se trimit personajele (`personaje`, rândurile 82–89), cu `id`, `x`, `y`, `scara`, imaginea de zi și raportul lățime/înălțime;
  2. în `sat_editor.html`, piesele se desenează ca personajele și primesc aceleași gesturi (tras cu mouse-ul, Shift + rotița pentru mărime, săgețile câte un pixel); la „Salvează” se scrie câte un rând `piesa_loc=<id>|<x>|<y>|<scara>` în `<vedere>.aranjare.txt`;
  3. `sat_imagini.py:cu_aranjare` (rândurile 46–73) și `SatBuilder.cs:CuAranjare` (rândurile 661–693) pun `piesa_loc` peste câmpurile 3–5 ale rândului `piesa=` cu același id, exact cum pun `personaj_loc` peste `personaj=`.

### 2.2 Umbra de sub oameni (`Tools/unity/SatBuilder.cs`, `Assets/Scripts/Sat/PersonajSat.cs`): obligatorie

**Niciun om al sătucului nu intră în joc fără umbră sub tălpi** (cerut la judecată). Oamenii puși cu `personaj=` n-au azi umbră; au doar trecătorii (`TrecatoriSat.cs`, `umbra`).

Fiecare om din fișierele `*_nou.txt` are acum rândul lui (adus la zi de etapa 4):

```
umbra_om=<id>|<x>|<y>|<lat>|<opacitate>
```

`x`, `y` = mijlocul umbrei, `lat` = lățimea ei, toate ca fracții din ecran; `lat` 0 = fără umbră (șaua pusă peste un cal din imagine, omul din spatele tejghelei). Rândurile sunt ignorate de codul de azi, deci nu strică nimic până se scrie partea aceasta. `previzualizare_loc.py` desenează umbrele după ele; cu `--umbre` le socotește singur pentru un om nou. PROVIZORIU: potrivite din ochi.

De scris:
1. **`SatBuilder.cs`**, în bucla `personaj`, după `AddComponent<PersonajSat>()`: dacă omul are rând `umbra_om` cu `lat` peste 0, un copil al lui `picioare` cu `Efect("umbra", new Vector2(0.5f, 0.5f))`, la `Lume(x, y)`, cu ordinea 19 (sub oameni, care au 20). Lățimea în unități = `lat * 2 * LatimeJumatate`; înălțimea = 0,20 din lățime (se scalează după `bounds`, ca în `TrecatoriSat.cs`).
2. **`PersonajSat.cs`**: umbra nu merge cu ceilalți. `Update` pune aceeași culoare pe toate imaginile din el, deci ar face-o plină. Trebuie scoasă din `m_S` și ținută aparte: negru, cu opacitatea `opacitate × m_A × (1 − 0,35 × TimpSat.Noapte)`.

### 2.3 Nimic de schimbat pentru piese, nopți și varianta luminată

Verificat în cod, pe 24 decembrie:
- `piesa=`, `temelie=`, `varianta=`, `fereastra=` (hartă) și `varianta_fundal=`, `blocat=`, `decupaj=`, `leagana=` (zonă) există deja (`sat_imagini.py:361-386`, `SatBuilder.cs:717-730`, `:745-792`);
- o hartă cu piese dă singură 15 minute de mers până la o zonă (`SatBuilder.cs:514-517`);
- noaptea unei piese se pune singură exact peste zi (`sat_imagini.py:376-377`). Piesele de noapte făcute cu `noapte_ca_baum.py` au deja aceeași formă și aceeași mărime ca ziua.

### 2.4 Portretele (`Surse/Dialog/portrete.txt`, `Tools/img/portrete_dialog.py`)

Rânduri noi, ca la Finn (calea poate începe cu `Surse/`); toate paisprezece sunt la 7.5. `portrete_dialog.py` le aduce singur la cel mult 1000 px. Discuțiile sătucului de azi sunt încă în formatul vechi, cu o singură replică și fără emoție, deci se va vedea doar „normal” (`_teste/revizie/date/satuc_plan.md`, 0.1); celelalte emoții le folosesc scenele rundei a doua (de pildă darul boierului, pachetul c5).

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

> **Întregi și la zi, rândurile hanului sunt în `han_nou.txt`** (partea 6): cu ușa sălii, cu banca și cu Berta afară doar între 6 și 11. Ce urmează aici e hanul singur, fără sală, cum a fost propus la etapa 1.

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
- Ușa spre sala hanului: conturul tras pe forma ei, locul și ce e încuiat noaptea sunt la 6.3 și 6.4.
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

## 6. Locurile de aproape și sala hanului (etapa 3)

Cinci locuri, fiecare ziua și noaptea, și o sală. Tot ce urmează e propus de Claude. Specificațiile au fost citite fără erori de `sat_imagini.py`, într-un folder de lucru; în Unity nu s-a încercat nimic. Punctele sunt citite de pe imagini.

### 6.1 Imaginile de copiat

Întâi, zonele vechi (`Surse/Satuc/zone/*.png`) trec în `Surse/Satuc/vechi2/zone/`; nu se șterg. Apoi:

| Din `Surse/Satuc/nou/zone/` | În `Surse/Satuc/zone/` | Nr. din plan |
|---|---|---|
| `han.png`, `han_noapte.png`, `han_noapte_luminat.png` | cu același nume | M15–M17 |
| `posta.png`, `posta_noapte.png` | la fel | M18, M19 |
| `grajduri.png`, `grajduri_noapte.png`, `grajduri_noapte_devreme.png`, `grajduri_sub_noapte.png` | la fel | M20, M21; ultimele două sunt în plus |
| `tarc.png`, `tarc_noapte.png`, `tarc_noapte_devreme.png`, `tarc_sub_noapte.png` | la fel | M22, M23; ultimele două sunt în plus |
| `conac.png`, `conac_noapte.png` | la fel | M24, M25 |
| `han_sala.png` | la fel (vedere nouă) | M26 |

Rețetele (`.txt`) de lângă ele rămân în `nou/`.

**După judecată (runda 2) s-au schimbat opt imagini**: `posta_noapte.png`, cele patru ale țarcului și cele ale grajdurilor, fără `grajduri.png`. Numele, mărimea, orele și specificațiile sunt aceleași. Dacă vreuna fusese deja copiată, se copiază din nou.

### 6.2 Orele fiecărei imagini

| Locul | Ziua | Noaptea | Între 21 și 5 |
|---|---|---|---|
| Hanul | `han.png` | `han_noapte.png`; **de la 18 la 23**, `han_noapte_luminat.png` | |
| Casa mesagerilor | `posta.png` | `posta_noapte.png` | |
| Grajdurile | `grajduri.png` | `grajduri_noapte_devreme.png` (caii la jgheab, câinele culcat) | `grajduri_noapte.png` (caii strânși la gard, câinele în picioare, urme proaspete) |
| Țarcul | `tarc.png` | `tarc_noapte_devreme.png` (zimbracii în picioare) | `tarc_noapte.png` (dorm toți patru) |
| Conacul | `conac.png` | `conac_noapte.png` | |
| Sala hanului | `han_sala.png` | aceeași: obloanele sunt închise, lumina e a focului | |

- În joc, noaptea vine treptat peste zi între 18:30 și 22 și pleacă între 4:30 și 7:30. De aceea grajdurile și țarcul au două nopți: dacă animalele s-ar muta odată cu lumina, cele de zi s-ar vedea prin cele de noapte, ca niște umbre.
- **Cele două rânduri `varianta_fundal=…|21|5|…` se pun amândouă.** Cel cu `noapte` schimbă noaptea. Cel cu `zi` schimbă ziua, care se mai vede pe sub noapte până la 22 și de la 4:30: imaginea lui (`…_sub_noapte.png`) e ziua noastră, cu animalele deja la locurile de noapte. Așa, la 21 se mută doar animalele (`planse/32_seara_la_21.jpg`).
- Pe rândul cu `zi` nu se pune imaginea de noapte: la 21, lumina ar cădea într-o secundă de la 0,23 la 0,14, iar cerul de la 0,43 la 0,20.
- 21 și 5 sunt orele discuției „Gardul cailor” (`ora=21-5`). Dacă se schimbă acolo, se schimbă și aici. Odo pleacă la masă la 19 (partea 7), dar caii se neliniștesc abia la 21.
- La fiecare loc, noaptea stă exact peste zi (în mijlociu sub un sfert de pixel). Dacă se schimbă ziua, noaptea se face din nou, cu comanda din capul rețetei ei; „devreme” și „sub_noapte” se fac după ea.

### 6.3 Specificațiile

Fiecare fișier `Surse/Satuc/nou/<loc>_nou.txt` ia locul lui `Surse/Satuc/<loc>.txt`, **întreg**: din cel vechi rămân doar notele. În căi, `Surse/Satuc/nou/` devine `Surse/Satuc/`. Id-urile locurilor, ale oamenilor și ale discuțiilor sunt cele de acum, deci misiunile și textele merg mai departe. Conturul băncii e deja tras pe hanul nou.

| Fișierul | Ce aduce nou | Unde stau oamenii |
|---|---|---|
| `han_nou.txt` | varianta luminată, ușa sălii (6.4), banca, firma care se leagănă | Berta, 6–11, la stânga ușii, ca ușa să rămână liberă |
| `posta_nou.txt` | tabla, flamura în vânt, focul din vatră (17–22), fumul (6–22) | Tessa, 7–19, în curte, între ținte și tablă; calul ei, la bară |
| `grajduri_nou.txt` | gardul cu urme (contur pe forma lui), steagul în vânt, cele două felinare (18–23), lilieci | Odo, 5–19, lângă murgul de la jgheab (până la 21, cât își așteaptă calul) |
| `tarc_nou.txt` | licurici și lilieci, ceața de dimineață; rândurile șopronului cu șaua, gata, dar oprite cu `#` | Frida, 6–19, în spatele gardului; zimbracul din dar |
| `conac_nou.txt` | steagul în vânt, cele două fumuri, lilieci | Dobromir, 8–20, pe alee, lângă trepte; ușa rămâne liberă |
| `han_sala_nou.txt` | **vedere nouă**: `Surse/Satuc/han_sala.txt` | Berta, 11–23, la tejghea; Odo, 19–21, la masă; Tessa, 19–22, lângă vatră |

- **Se pierd din cele vechi**, fiindcă erau pe imaginile vechi: locurile fumurilor și ale luminilor, `contur=tabla`, `contur=gard_cai`, `contur=banca` și locurile oamenilor. La grajduri și la țarc nu mai iese niciun fum; la țarc și la conac nu mai arde nicio lumină.
- **Prim-planul** (`primplan=`) e gardul, stâlp cu stâlp și scândură cu scândură, poarta, zidul scund, tejgheaua și masa: oamenii stau în spatele lor.
- **Felinarele grajdurilor** ard în imaginea de zi și sunt stinse în cea de noapte: noaptea le aprinde jocul, de la 18 la 23. **Vatra de la casa mesagerilor** are ziua doar jar, noaptea e rece; focul îl face tot jocul.
- **Oamenii și animalele din aceste rânduri sunt cei ai etapei 4**: pozele, orele și condițiile lor sunt în partea 7. `planse/31_oamenii_la_locuri.jpg` îi arată pe cei vechi; cei de acum sunt în `planse/*_cu_oameni.png`.

### 6.4 Ușa sălii hanului

E ușa din stânga, sub streașina mică. Conturul, în părți din imagine, e tras pe ușă, pe prag și pe cele două trepte:

```
loc=han_sala|Sala hanului|han_sala
contur=han_sala|0.2260,0.6259 0.2651,0.6315 0.2651,0.7898 0.2578,0.7944 0.2510,0.8074 0.2505,0.8296 0.2240,0.8241 0.1880,0.8222 0.1880,0.8056 0.2026,0.7981 0.2026,0.7861 0.2260,0.7852
```

Rânduri noi în celelalte fișiere:

```
# Surse/Baum/sat.txt, sub view=conac și, la sunete, sub sound=han
view=han_sala|Sala hanului|han|Surse/Satuc/han_sala.txt|Assets/Art/Satuc/HanSala|1
sound=han_sala|Assets/Audio/Baum/ambianta/casa.mp3|Assets/Audio/Baum/ambianta/casa.mp3|1|1|0|0||

# Surse/Baum/program.txt, sub p=han
p=han_sala|11:00|23:00|Berta e la tejghea
p=han_sala|23:00|06:00|Hanul e închis
```

### 6.5 Ce e încuiat noaptea

- **Sala hanului, de la 23 la 6**, cu rândul care e deja în `han_nou.txt`. Ține cât ține rândul „Hanul e închis” din `program.txt`, deci cele două intră odată:
  `blocat=han_sala|han_sala|Hanul e închis|Ușa e zăvorâtă pe dinăuntru și nu mai arde nicio lumină. Berta deschide la 6.`
- **La celelalte patru locuri nu e nimic de încuiat**: ușile lor se văd, dar nu duc nicăieri. Seara pleacă oamenii: Tessa, Frida și Odo la 19, Dobromir la 20.
- Banca, tabla și gardul cailor se pot apăsa la orice oră.

### 6.6 Texte de potrivit (pentru echipa de poveste)

- **Berta la tejghea** (`hangita_tejghea`) spune acum discuția `hangita`, aceeași ca afară, care începe cu „ne iese în prag cu o pâine caldă”. Pentru sală trebuie altă primă replică.
- **„Caii pasc liniștiți”** (Gardul cailor, ziua): în imagine mănâncă la jgheab.
- **Șopronul țarcului**: căpestre atârnate și o singură șa lungă, pentru doi, pe o capră. Când i se scrie un text, se scoate `#` din fața celor trei rânduri `sopron` din `tarc_nou.txt`.
- **În sală**, la masa mesagerilor sunt puse trei locuri: trei castroane, trei căni, trei linguri. Pe tablă, ultimele trei nume n-au nimic scris lângă ele. Se poate spune ceva la clic; acum masa nu e loc de apăsat.

### 6.7 De privit în Unity, după ce intră

1. **Seara, de la 18:30 la 22, și dimineața, de la 4:30 la 7:30**, la grajduri și la țarc: niciun animal să nu se vadă dublu, iar la 21 și la 5 să se mute doar animalele (o secundă), fără ca lumina sau cerul să sară.
2. **Oamenii în spatele gardului**: Odo și Frida să se vadă printre scânduri, nu peste ele.
3. **Ușa hanului**: se aprinde pe forma ei; Berta, afară până la 11, nu stă peste ea. La 23, cu grupul în sală, să se întâmple ca la taverna din Baum.
4. **Tejgheaua**: Berta să stea în spatele ei, cu ulciorul, pâinea și lumânarea în față.
5. **Focul și luminile**: vatra mesagerilor, felinarele grajdurilor, focul și lumânările din sală, peste cele pictate.
6. **Steagurile și firma**, în vânt: fără margine dublă la capătul de jos.
7. **Umbra de sub tălpi** (2.2), la toți oamenii.

### 6.8 O îndreptare în codul jocului (`Assets/Scripts/Sat/ZiNoapte.cs`)

Când o noapte o înlocuiește pe alta, una se stinge în timp ce cealaltă se aprinde. La mijlocul secundei sunt amândouă pe jumătate străvezii și **ziua se vede prin ele**: la han, la 23, cerul sare de la 0,19 la 0,37 și înapoi. Așa face acum și taverna din Baum, la 2, când se închide. Se va vedea și la grajduri și la țarc, la 21 și la 5.

Îndreptarea, în `LateUpdate`: imaginea de deasupra păstrează `n × ponderea ei`, iar cea de dedesubt primește `n × ponderea ei / (1 − n × ponderea celei de deasupra)`. Noaptea obișnuită e dedesubt, iar varianta, deasupra. Socotit pe imagini, cu asta cerul nu mai sare deloc.

## 7. Oamenii și portretele (etapa 4, două runde)

Scris pe 25 decembrie 2026, după runda 2. Tot ce urmează e propus de Claude. **Fiecare nume (Dobromir, Berta, Bătrânul Odo, Frida, Tessa, Dâmb, Zăbavă) e o propunere a echipei de poveste**, nu o hotărâre a autorului.

Nu s-a generat nicio imagine: sunt desenele de acum ale oamenilor, aduse la treabă, în lumina locului și la culorile Baumului din unealtă (`Tools/img/om_la_loc.py`; trei poze, din bucăți, cu `om_din_bucati.py`; câte o rețetă `.txt` lângă fiecare). Cele șase specificații au fost citite, tot după runda 2, fără erori de `sat_imagini.py`, într-un folder de lucru; în Unity nu s-a încercat nimic.

### 7.1 Imaginile de copiat

| Din `Surse/Satuc/nou/` | În | Nr. din plan |
|---|---|---|
| `oameni/hangita_matura.png` | `Surse/Satuc/oameni/`, cu același nume | M27 |
| `oameni/arcasa_tinte.png` | la fel | M28: Tessa trage la țintă |
| `oameni/grajdar_tesala.png`, `crescatoare_gard.png`, `boier_trepte.png` | la fel | M29, M30, M31 |
| `oameni/hangita_tejghea.png` | la fel | M32 |
| `oameni/grajdar_masa.png`, `arcasa_vatra.png` | la fel | M33 (văzut din față, nu din spate) și în locul lui M34 |
| `oameni/cal_arcasa.png` | la fel | în plus: calul Tessei, la bară |
| `oameni/murg_sa.png` | la fel | în locul lui M36: șaua și pătura, puse peste murgul din imagine |
| `oameni/zimbrac_tanar_tarc.png`, `zimbrac_inseuat_tarc.png` | la fel | zimbracii autorului, în lumina țarcului: ei sunt în `tarc_nou.txt` |
| `oameni/zimbrac_tanar.png`, `zimbrac_inseuat.png` | la fel | desenele autorului, neatinse: din ele pornesc cele două de mai sus |
| `portrete/*.png` (14) | `Surse/Satuc/portrete/`, cu același nume | M37–M50 |

- **M35 și M51 (al șaselea om) nu există**: anexa de poveste n-are un al șaselea om în sătuc.
- **Desenele vechi din `Surse/Satuc/oameni/` și `Surse/Satuc/act1/` nu se șterg**: rețetele pornesc de la ele. Rămân în `nou/` rețetele, `hangita_model.png` și `HANGITA.md`.

### 7.2 Cine, unde, când

Rândurile întregi (`personaj=`, `umbra_om=`, `vorbeste=`) sunt în fișierele `*_nou.txt`. În căi, `Surse/Satuc/nou/` devine `Surse/Satuc/`. Umbrele au nevoie de codul de la 2.2.

| Cine | Unde | Orele | Imaginea |
|---|---|---|---|
| Berta | afară, la stânga ușii | 6–11 | `hangita_matura.png` |
| | la tejghea, în sală | 11–23 | `hangita_tejghea.png` |
| Tessa | în curtea mesagerilor, lângă ținte | 7–19 | `arcasa_tinte.png` |
| | în sală, pe pătura ei, lângă vatră | 19–22 | `arcasa_vatra.png` |
| calul ei | la bară | 7–19 | `cal_arcasa.png` |
| Bătrânul Odo | la grajduri, lângă murgul de la jgheab | 5–19 | `grajdar_tesala.png` |
| | la masa cea lungă, în sală | 19–21 | `grajdar_masa.png` |
| Frida | în țarc, în spatele gardului | 6–19 | `crescatoare_gard.png` |
| Dobromir | pe alee, în fața treptelor | 8–20 | `boier_trepte.png` |

**Schimbate în runda 2**, față de prima: Tessa la ținte și conturul barei calului (`posta_nou.txt`); Frida, zimbracii și scândura de sus a porții (`tarc_nou.txt`); stâlpul din fața lui Odo (`grajduri_nou.txt`); Odo la masă, muchiile mesei, tejgheaua și lumânarea de pe ea (`han_sala_nou.txt`). Omul și rândul `primplan=` din fața lui merg împreună: nu se ia unul fără celălalt.

Orele sunt cele din plan. În anexa de poveste, programul e altul (`anexa_poveste.md`): dacă rămâne al ei, se schimbă doar cifrele din `personaj=` și din `program.txt`.

### 7.3 `Surse/Baum/program.txt`

Se schimbă rândul lui Odo și se adaugă seara din sală (pe lângă rândurile `han_sala` de la 6.4):

```
p=grajduri|05:00|19:00|Bătrânul Odo e la grajduri.
p=grajduri|19:00|21:00|Bătrânul Odo e la grajduri.|semn=dar_promis;fara=cal
p=han|19:00|21:00|Bătrânul Odo mănâncă în sală.|fara=dar_promis
p=han|19:00|21:00|Bătrânul Odo mănâncă în sală.|semn=dar_promis,cal
p=han|19:00|22:00|Tessa e în sală, lângă vatră.
p=han_sala|19:00|21:00|Bătrânul Odo mănâncă la masa cea lungă|fara=dar_promis
p=han_sala|19:00|21:00|Bătrânul Odo mănâncă la masa cea lungă|semn=dar_promis,cal
p=han_sala|19:00|22:00|Tessa își drege săgețile lângă vatră
```

Aici condiția e al cincilea câmp, **fără `?`**; în `personaj=` începe cu `?`. Rândurile merg și azi, când `dar_promis` nu există încă: țin doar cele cu `fara=dar_promis`.

### 7.4 Darul boierului: zimbracul și calul (pachetul c5)

Rândurile sunt scrise să meargă și azi (boierul pune deodată `animale`, `cal`, `zimbrac`), și cu c5 (întâi `dar_promis`, apoi `zimbrac` de la Frida și `cal` de la Odo):

| Când | În țarc | La grajduri, 5–21 |
|---|---|---|
| înainte de dar | zimbracul tânăr, slobod, 5–21 | murgul din imagine, fără șa |
| făgăduit (doar cu c5) | înșeuat, la poartă, la orice oră (`zimbrac_legat`) | șaua pe murg (`murg_sa`); Odo rămâne până la 21 |
| primit | același, cu numele lui (`damb`), până pleacă grupul | iar fără șa |

Amândoi zimbracii sunt copiile în lumina țarcului (`*_tarc.png`). Dacă se vor chiar desenele autorului, locul și mărimea lor sunt scrise în `tarc_nou.txt`, deasupra rândurilor.

Când intră c5:
1. se scot de sub `#` cele două rânduri `vorbeste=` din `tarc_nou.txt` (`zimbrac_legat`, `damb`);
2. **orele cerute de c5 (2.8)**: în `conac_nou.txt`, 20 devine 21; în `tarc_nou.txt`, la Frida, 19 devine 21; la fel în `program.txt`;
3. locul zimbracului înșeuat din c5 (`0.40|0.98|0.50`) era pentru zona veche: rămâne cel din `tarc_nou.txt`. Stă **în spatele porții**, fiindcă gardul se desenează peste oricine din țarc.

De știut: după dar, murgul pictat rămâne la jgheab, deși grupul a plecat cu unul. Merge dacă în grajduri sunt doi murgi; altfel se cere o zi a grajdurilor fără el (`curata_piesa.py`).

### 7.5 `Surse/Dialog/portrete.txt`

```
# Oamenii sătucului (25 decembrie 2026): din desenele lor, cu Tools/img/om_la_loc.py; rețetele, în Surse/Satuc/nou/portrete
portret=arcasa|normal|Surse/Satuc/portrete/arcasa_normal.png
portret=arcasa|zambet|Surse/Satuc/portrete/arcasa_zambet.png
portret=arcasa|trist|Surse/Satuc/portrete/arcasa_trist.png
portret=arcasa|speriat|Surse/Satuc/portrete/arcasa_speriat.png
portret=arcasa|suparat|Surse/Satuc/portrete/arcasa_suparat.png
portret=boier|normal|Surse/Satuc/portrete/boier_normal.png
portret=boier|trist|Surse/Satuc/portrete/boier_trist.png
portret=boier|suparat|Surse/Satuc/portrete/boier_suparat.png
portret=hangita|normal|Surse/Satuc/portrete/hangita_normal.png
portret=hangita|trist|Surse/Satuc/portrete/hangita_trist.png
portret=grajdar|normal|Surse/Satuc/portrete/grajdar_normal.png
portret=grajdar|trist|Surse/Satuc/portrete/grajdar_trist.png
portret=crescatoare|normal|Surse/Satuc/portrete/crescatoare_normal.png
portret=crescatoare|trist|Surse/Satuc/portrete/crescatoare_trist.png
```

Apoi `python Tools/img/portrete_dialog.py`. Id-urile sunt cele ale discuțiilor și ale scenelor c5 (`om=boier`, `om=crescatoare`, `om=grajdar`). O emoție care lipsește arată „normal”. Toți privesc spre stânga sau spre noi, unde e Vale în dialog.

### 7.6 Texte de potrivit (pentru echipa de poveste)

- `anexa_poveste.md:825`: haina lui Dobromir nu mai e verde, cu brâu roșu, ci **albastră, cu găitane de fir auriu, brâu ocru și rombul regatului pe piept** (răspunsul recomandat din revizia de stil: e omul regelui).
- `anexa_poveste.md:851`: basmaua Fridei nu mai e roșcată, ci **albastru-cenușie, spălăcită**, ca șorțul (cerut de autor: să nu aducă a Miriam și a Agnes).
- Discuția Tessei din `discutii.txt` („Tessa trage cu arcul în țintele de paie […] Când ne vede, coboară arcul.”) se potrivește acum întocmai cu poza. Odo „perie un cal murg”: la fel.
- `discutii.txt:53`, Frida: textul o pune „cu găleata de grăunțe în brațe”; în poză, găleata îi atârnă de braț, iar cu cealaltă mână aruncă grăunțe. S-ar potrivi „cu găleata de grăunțe pe braț”.
- **Berta, Odo și Tessa, în sală**, spun aceleași discuții ca afară. Câte o primă replică de seară ar fi mai bună (la Berta s-a cerut deja, 6.6).

### 7.7 De privit în Unity, după ce intră

1. **Umbra de sub tălpi**, ziua și noaptea, la fiecare; la cei din spatele gardului se vede printre scânduri.
2. **Șaua de pe murg** (`murg_sa`): stă la pixel peste calul din imagine. Dacă ziua grajdurilor se mută sau se redimensionează, se face din nou, cu rețeta ei.
3. **La 19**: Odo și Tessa dispar de afară și apar în sală; niciodată în amândouă.
4. **Sala, la 20**: brațele lui Odo stau pe tăblie, iar lingura îi intră în strachină; tejgheaua trece peste Berta. Odo e potrivit la pixel cu masa, deci nu se mută și nu se mărește. Berta e desenată întreagă.
5. **Calul Tessei**: picioarele se opresc chiar în lemnul barei, fără gol deasupra lui.
6. **Tessa la ținte**: săgeata arată spre ținta din dreapta. Imaginea ei cuprinde și arcul, deci locul de apăsat e mai lat decât ea; nu ajunge la tabla mesagerilor.
7. **Țarcul**: grăunțele Fridei cad prin fața ierbii și pe după scândurile gardului; între zimbracul înșeuat și poartă nu se vede iarbă.
8. **Portretele**, lângă Vale: aceeași mărime ca oamenii din Baum, iar toți sunt întorși spre el.
