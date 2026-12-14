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

`Assets/Art/Fundaluri/Campie/Campie_Departe.png` și `Campie_Mijloc.png`:
- **Ceața de la orizont** e mai deasă într-o parte a imaginilor. Prima dată am tăiat-o tare (tot ce era sub o anumită opacitate), dar autorul a văzut (14 decembrie 2026): departe, dealurile păreau „munți tăiați”, cu vârful drept și o treaptă la repetare; la mijloc, o dungă verticală, mai cețoasă într-o parte, la fiecare repetare („par lipite între ele”). Acum:
  - **repetarea se îmbină în două benzi** (`tile_h.py --low`): ceața și lumina trec uniform de la un capăt la celălalt pe toată suprapunerea, iar iarba și copacii se îmbină pe tăietură, deci rămân clare;
  - **departele** folosește coloanele 700–3120 ale sursei, fără pâlcul mare de copaci din stânga (amestecat cu ceața, lăsa pete), și are 1820 px. Deasupra lui stă o bandă de ceață, la fel pe toată lățimea: o umbră a dealurilor se termina ca un vârf de stâncă (văzut de autor), iar ceața o acoperă, apoi se pierde lin în cer, fără dealuri tăiate;
  - **mijlocul** își estompează lin ceața slabă de deasupra orizontului (opacitatea 110–230), fără muchie tare;
  - culorile benzii orizontului sunt egalizate și peste lipitura repetării (`egalizeaza.py --color --wrap`).
- Benzile trecerilor spre câmpie (din pădure, din podiș, spre lanuri și înapoi) s-au refăcut cu noul mijloc, ca să se lege de el; bucata trecerii pădure → câmpie e aceeași, la fel de întinsă și mutată.
- **Departele** e mai sus decât la pădure și podiș (y 7,8): orizontul câmpiei e mai sus decât al pădurii, iar altfel s-ar fi ascuns în spatele mijlocului.

Scenele:
- `Test_CampieDrum` (`campie_drum.txt`): grupul merge prin câmpie.
- `Test_LuptaCampie` (`campie_lupta.txt`): lupta. În F2, „Locul”: „Câmpie”.
- **Zona din spatele fețelor** (`portrait_zone=-2|13|8`): un copac singuratic, șiruri de copaci la orizont și un nor.

## Refacerea

```bash
S=Surse/Fundaluri/Campie; A=Assets/Art/Fundaluri/Campie; C=/tmp/campie; mkdir -p $C
python Tools/fundal/tile_h.py $S/campie_2_departe.png $C/cd.png --cols 700,3120 --overlap 600 --feather 30 --flatten --low 25
python Tools/fundal/egalizeaza.py $C/cd.png $C/cd2.png --sigma 80 --strength 0.8 --rows 940,1328 --wrap
# banda de ceață peste cd2.png (ss = smoothstep, y = rândul): culoarea ceții e media pixelilor opaci din rândurile 1030–1070,
# cam (169,148,128); sub conturul dealurilor golurile se umplu cu ea, cu opacitatea ss((y-975)/65); peste pământ se pune
# ceață în față, cu tăria (1-ss((y-990)/85))*0.85; la sfârșit opacitatea se înmulțește cu ss((y-990)/70) -> $C/cd3.png
python Tools/fundal/egalizeaza.py $C/cd3.png $A/Campie_Departe.png --sigma 45 --strength 1 --rows 900,1200 --wrap --color
python Tools/fundal/tile_h.py $S/campie_3_mijloc.png $C/cm.png --overlap 800 --feather 24 --search 0.8 --flatten --low 12
python Tools/fundal/egalizeaza.py $C/cm.png $C/cm2.png --sigma 70 --strength 0.85 --rows 760,1050 --wrap
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/cm2.png').convert('RGBA')).astype(np.float32); al=a[:840,:,3]; t=np.clip((al-110)/120,0,1); a[:840,:,3]=al*(t*t*(3-2*t)); Image.fromarray(np.clip(a,0,255).astype(np.uint8)).save('$C/cm3.png')"
python Tools/fundal/egalizeaza.py $C/cm3.png $A/Campie_Mijloc.png --sigma 45 --strength 1 --rows 780,880 --wrap --color
# apoi benzile trecerilor (Surse/Fundaluri/Trecere/README.md) și scenele: câmpia, lanurile (au același departe) și trecerile
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Campie/campie_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Campie/campie_lupta.txt"]'
```
