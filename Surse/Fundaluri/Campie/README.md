# Câmpia: plată până la orizont, fără plantații

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

Cerută de autor pe 13 decembrie 2026: „când am spus câmpii, mă refeream la lanuri întinse... câmpii”, plate, nu dealuri (acelea au rămas podișul). Sunt două feluri: aceasta, fără plantații, și lanurile (`Surse/Fundaluri/Lanuri`). Autorul a dat mână liberă la generare.

## Sursele

Seedream 5.5 (Higgsfield), 21:9, 2k, câte două variante. Câmpia, lanurile, moara și toate trecerile lor: 17 imagini, 25,5 credite (118,25 → 92,75).

| Fișier | Stratul | Ales din |
|---|---|---|
| `campie_2_departe.png` | orizontul drept al unei câmpii întinse, cu șiruri de copaci departe, în ceață | 2 (`variante/departe_b.png`, mai ceață decât orizont). Sursa e și în `variante/departe_a.png`. Pe 14 decembrie 2026 l-am regenerat cu orizontul drept (`variante/departe2_a.png`, `departe2_b.png`, 3 credite) și apoi i-am repictat îmbinarea cu FLUX 3.1 după o mască (`variante/imbinare2_a.png`, `imbinare2_b.png`, 8 credite, din care 4 pe o mască pusă greșit), dar autorul a văzut că arăta „mult mai rău” decât acesta, deci a rămas acesta |
| `campie_3_mijloc.png` | iarbă sălbatică înaltă, aurie, plată până departe, câțiva tufani și doi copaci singuratici | 2 (`variante/mijloc_b.png`) |
| `trecere_iesire_padure.png`, `trecere_intrare_padure.png` | liziera pădurii spre câmpia plată (ieșirea și intrarea) | câte 2 (`variante/`) |
| `trecere_din_podis.png`, `trecere_spre_podis.png` | dealurile podișului coborând în câmpie, și invers | câte 2 (`variante/`) |

**Cerul, drumul și prim-planul** sunt ale podișului. Se potrivesc și la câmpie, iar așa trecerea dintre podiș și câmpie schimbă doar mijlocul și departele.

**Referințele** (doar citite), din Actul 1: `Harta Satul/Camp/lupta_campuri.png`, `Ferma poza.png`, `Misiuni/Roderick/Drumul catre crapatura/Prima zi/drum_dupa_pod.png`, `drum_amintire_plecare.png`. Plus harta regiunii trimisă de autor, departele și mijlocul podișului (pentru ceață și scară) și, la lizieră, mijlocul pădurii.

**Prompturile** au partea comună de stil a podișului (README-ul lui). Diferă:
- *Departele:* "the flat horizon of a vast open plain, a long, very low band of distant flat land fading into atmospheric haze, with thin dark lines of far-off autumn woods and rows of trees along the horizon [...] it fills only the lower 25% of the image [...] Flat land only: no rolling hills".
- *Mijlocul:* "a vast flat open plain of wild tall autumn grass in gold, ochre and faded green, stretching flat and level far into the distance like a steppe, with soft waves of wind in the grass, a few low bushes and thistle patches, and only one or two small lone trees far apart. Completely flat and level: no hills [...]".

## Ce iese în Unity

`Assets/Art/Fundaluri/Campie/Campie_Departe.png` și `Campie_Mijloc.png` se repetă **prin oglindire** (cerut de autor, 14 decembrie 2026), nu prin tăiere:
- **Fiecare strat e imaginea generată întreagă, urmată de aceeași imagine întoarsă în oglindă** (`Tools/fundal/oglinda.py`). Îmbinările se continuă pixel cu pixel, nu se taie nimic (ambii copaci singuratici rămân), iar un strat are 6240 px, adică vreo două ecrane până se repetă. Înainte, `tile_h.py` tăia capetele și le suprapunea, deci rămânea o bucată de 1840 px (mai puțin de un ecran), cu un singur copac care revenea des, iar pe unde capetele nu se potriveau se vedea o dungă sau o pată.
- **Cele patru axe ale oglinzii** (la capătul și la mijlocul fiecărui strat) se vedeau: copaci și pâlcuri față în față, un arc simetric al șirului de copaci. La fiecare, partea din dreapta e repictată cu FLUX 3.1 după o mască (`Tools/fundal/axa_oglinda.py`, 8 credite în total), ca să fie altfel decât cea din stânga: la mijloc a dispărut copacul din dreapta, cu alte tufișuri și scaieți; la departe, pâlcurile întunecate și arcul s-au rupt în grupuri mici de copaci în ceață. La axa din mijloc a mijlocului, FLUX lăsase trunchiul copacului: l-am acoperit cu iarba de alături, de pe aceleași rânduri. La axa din mijloc a departelui, repictarea ieșise mai luminoasă la orizont: e adusă puțin spre lumina vecinilor (cerut de autor). La axa de la capăt a mijlocului, iarba închisă din stânga trecea brusc în repictarea mai deschisă: lumina trece acum treptat, pe vreo 1000 px, iar iarba de sus are o ceață ușoară care se stinge spre dreapta (cerut de autor). Repictările sunt în `variante/axa_*.png`.
  - **Repictate din nou cu Nano Banana 3** (cerut de autor, 15 decembrie 2026: FLUX nu păstra lumina și stilul). Câte două variante pe axă, din fâșiile stratului de dinainte de repictări; Nano Banana lasă neatins ce e în afara măștii și ține lumina și ceața, așa că nu mai trebuie nici trunchiul acoperit, nici lumina adusă treptat la axa de la capăt a mijlocului. Alese: departe capăt `variante/axa_nb_departe_capat_1_15dec.png`, departe mijloc `axa_nb_departe_mijloc_2_15dec.png`, mijloc capăt `axa_nb_mijloc_capat_2_15dec.png`, mijloc mijloc `axa_nb_mijloc_mijloc_2_15dec.png` (celelalte: la departe, pâlcul închis se oprea brusc la axă sau ceața de la orizont ieșea mai albă; la mijloc, marginea pajiștii urca puțin). Straturile cu FLUX sunt în `variante/departe_flux_15dec.png` și `mijloc_flux_14dec.png`.
- **Dunga albăstruie dintre departe și mijloc** (văzută de autor, 15 decembrie 2026: „pare distanțat prea mult și se vede prin”). Era marginea de sus a mijlocului pe porțiunea repictată de Nano Banana la axa din mijloc (x 3130–3900): acolo pictase un orizont cețos, cenușiu-albăstrui, iar `--sterge-deasupra 812` lăsase din el o linie de 3–5 px. Linia e adusă la culoarea caldă pe care marginea o are în rest (`retus.py margine-calda`). Tot acolo, baza departelui (sub rândul 1190, ascunsă de mijloc) avea o ceață cenușie; e adusă și ea la culoarea câmpului (`retus.py jos-cald`). Straturile de dinainte: `variante/departe_cu_dunga_gri_15dec.png`, `mijloc_cu_dunga_gri_15dec.png`.
- **Departele** are deasupra o bandă de ceață, la fel pe toată lățimea (`Tools/fundal/ceata_orizont.py`): o umbră a dealurilor se termina ca un vârf de stâncă (văzut de autor), iar ceața o acoperă, apoi se pierde lin în cer. Acum are și pâlcul de copaci din stânga sursei, pe care îl lăsam afară când capetele se amestecau.
  - **Refăcut pe 15 decembrie 2026** (cerut de autor). Banda de ceață era prea groasă: peste șirul de copaci se vedea o bandă cenușie-albicioasă. Am încercat întâi s-o scot din stratul gata făcut (`Tools/fundal/mai_putina_ceata.py`). Cu trecerea în cer scurtată, stratul părea tăiat; cu trecerea întreagă, rămânea un fum peste copaci și „tot nu prea” îi plăcea autorului. Autorul a văzut apoi desenul gol, fără niciun efect, și a hotărât: trebuie un efect ca pământul să se piardă în cer, iar axele repictate, cu un efect peste ele. Acum:
    - **Banda de ceață e ușoară și în culoarea cerului** de la orizont (170, 158, 152, cum se vede în joc), nu în bejul pământului. Vălul peste copaci e 0,4 în loc de 0,85, iar trecerea în cer rămâne lungă (`ceata_orizont.py --color --front 990,85,0.4`).
    - **Cele două axe sunt repictate din nou** cu FLUX 3.1, pe stratul cu ceața ușoară (4 credite: `variante/axa_departe_15dec.png`, `axa_departe_mijloc_15dec.png`). Repictările vechi aveau înăuntru ceața grea și ar fi ieșit ca pete. La capăt, pâlcul mare din dreapta, față în față cu cel din stânga, a devenit câmp deschis cu grupuri mici de copaci; la mijloc, arcul simetric s-a rupt în pâlcuri neregulate.
    - **Peste fiecare îmbinare stă o ceață ușoară, locală**, în aceeași culoare (`Tools/fundal/ceata_locala.py`): lângă fiecare axă și la marginea din dreapta a fiecărei repictări, 0,22 în mijloc, stinsă în lături și pe verticală.
  - Variantele de dinainte sunt păstrate: `variante/departe_cu_ceata_14dec.png` (ceața groasă) și `departe_mai_putina_ceata_15dec.png` (ceața scoasă după). Lanurile au același departe.
- **Mijlocul** își estompează lin ceața slabă de deasupra orizontului (opacitatea 110–230), fără muchie tare.
- Lumina mare și culorile benzii orizontului sunt egalizate (`egalizeaza.py --wrap`, cu `--color` la urmă); stratul oglindit se repetă, deci `--wrap` măsoară corect și peste îmbinare.
- Benzile trecerilor spre câmpie (din pădure, din podiș, spre lanuri și înapoi) s-au refăcut cu noul mijloc, ca să se lege de el.
- **Departele** e mai sus decât la pădure și podiș (y 7,8): orizontul câmpiei e mai sus decât al pădurii, iar altfel s-ar fi ascuns în spatele mijlocului.
- **Încercări respinse** (14 decembrie 2026): repetarea prin tăiere a lăsat „munți tăiați” și dungi; un departe regenerat cu orizont drept și apoi cu îmbinarea repictată a arătat „mult mai rău” (11 credite, `variante/departe2_*.png`, `imbinare2_*.png`).

Scenele:
- `Test_CampieDrum` (`campie_drum.txt`): grupul merge prin câmpie.
- `Test_LuptaCampie` (`campie_lupta.txt`): lupta. În F2, „Locul”: „Câmpie”.
- **Zona din spatele fețelor** (`portrait_zone=-2|13|8`): un copac singuratic, șiruri de copaci la orizont și un nor.

## Refacerea

```bash
S=Surse/Fundaluri/Campie; A=Assets/Art/Fundaluri/Campie; V=$S/variante; C=/tmp/campie; mkdir -p $C
# departele: oglindit, egalizat, banda de ceață ușoară în culoarea cerului (15 decembrie 2026), egalizat pe culori
python Tools/fundal/oglinda.py $S/campie_2_departe.png $C/cd.png
python Tools/fundal/egalizeaza.py $C/cd.png $C/cd2.png --sigma 80 --strength 0.8 --rows 940,1328 --wrap
python Tools/fundal/ceata_orizont.py $C/cd2.png $C/cd3.png --color 170,158,152 --front 990,85,0.4
python Tools/fundal/egalizeaza.py $C/cd3.png $C/cd4.png --sigma 45 --strength 1 --rows 900,1200 --wrap --color
# mijlocul: oglindit, egalizat, ceața slabă de sus estompată, egalizat pe culori
python Tools/fundal/oglinda.py $S/campie_3_mijloc.png $C/cm.png
python Tools/fundal/egalizeaza.py $C/cm.png $C/cm2.png --sigma 70 --strength 0.85 --rows 760,1050 --wrap
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/cm2.png').convert('RGBA')).astype(np.float32); al=a[:840,:,3]; t=np.clip((al-110)/120,0,1); a[:840,:,3]=al*(t*t*(3-2*t)); Image.fromarray(np.clip(a,0,255).astype(np.uint8)).save('$C/cm3.png')"
python Tools/fundal/egalizeaza.py $C/cm3.png $C/cm4.png --sigma 45 --strength 1 --rows 780,880 --wrap --color
# axele: fâșiile de repictat (Nano Banana 3, 2k, aspect auto, câte 2 variante; masca albă = se schimbă; promptul: partea din
# dreapta e acum oglinda celei din stânga, repictează-o clar altfel, în același stil, aceeași lumină și ceață; la departe orizontul
# drept, fără pâlc mare și fără arc; la mijloc fără copac), apoi lipirea variantelor alese
python Tools/fundal/axa_oglinda.py pregateste $C/cd4.png $C/dc.png $C/dc_m.png --axa capat --rows 728 --mask-top 960
python Tools/fundal/axa_oglinda.py pregateste $C/cd4.png $C/dm.png $C/dm_m.png --axa mijloc --rows 728 --mask-top 960
python Tools/fundal/axa_oglinda.py pregateste $C/cm4.png $C/mc.png $C/mc_m.png --axa capat --rows 700 --mask-top 806 --sterge-deasupra 812
python Tools/fundal/axa_oglinda.py pregateste $C/cm4.png $C/mm.png $C/mm_m.png --axa mijloc --rows 700 --mask-top 806 --sterge-deasupra 812
python Tools/fundal/axa_oglinda.py lipeste $C/cd4.png $V/axa_nb_departe_capat_1_15dec.png $C/cd5.png --axa capat --rows 728 --ceata-pana 1070
python Tools/fundal/axa_oglinda.py lipeste $C/cd5.png $V/axa_nb_departe_mijloc_2_15dec.png $C/cd6.png --axa mijloc --rows 728 --ceata-pana 1070
# peste îmbinările departelui, o ceață ușoară, locală, în culoarea cerului: lângă fiecare axă și la marginea din dreapta
# a fiecărei repictări
python Tools/fundal/ceata_locala.py $C/cd6.png $A/Campie_Departe.png --x 6150,820,3030,3900 --latime 170 --rows 990,1040,1090,1140 --culoare 170,158,152 --tarie 0.22
python Tools/fundal/axa_oglinda.py lipeste $C/cm4.png $V/axa_nb_mijloc_capat_2_15dec.png $C/cm5.png --axa capat --rows 700 --sterge-deasupra 812
python Tools/fundal/axa_oglinda.py lipeste $C/cm5.png $V/axa_nb_mijloc_mijloc_2_15dec.png $A/Campie_Mijloc.png --axa mijloc --rows 700 --sterge-deasupra 812
# apoi (15 decembrie 2026, a doua oară) ceața cenușie de la baza departelui și linia cenușie-albăstruie de pe marginea de sus
# a mijlocului, aduse la culoarea caldă de alături
python Tools/fundal/retus.py jos-cald $A/Campie_Departe.png $A/Campie_Departe.png --rows 1150,1185
python Tools/fundal/retus.py margine-calda $A/Campie_Mijloc.png $A/Campie_Mijloc.png --rows 800,818
# apoi benzile trecerilor (Surse/Fundaluri/Trecere/README.md) și scenele: câmpia, lanurile (au același departe) și trecerile
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Campie/campie_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Campie/campie_lupta.txt"]'
```
