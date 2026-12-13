# Câmpia: plată până la orizont, fără plantații

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

Cerută de autor pe 13 decembrie 2026: „când am spus câmpii, mă refeream la lanuri întinse... câmpii”, plate, nu dealuri (acelea au rămas podișul). Sunt două feluri: aceasta, fără plantații, și lanurile (`Surse/Fundaluri/Lanuri`). Autorul a dat mână liberă la generare.

## Sursele

Seedream 5.5 (Higgsfield), 21:9, 2k, câte două variante. Câmpia, lanurile, moara și toate trecerile lor: 17 imagini, 25,5 credite (118,25 → 92,75).

| Fișier | Stratul | Ales din |
|---|---|---|
| `campie_2_departe.png` | orizontul drept al unei câmpii întinse, cu șiruri de copaci departe, în ceață | 2 (`variante/departe_b.png`, mai ceață decât orizont) |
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
- **Ceața de la orizont** era mai deasă într-o parte a imaginilor. Ar fi apărut ca o dâră la fiecare repetare, exact „blurul” de care se plângea autorul la podiș. Ceața semitransparentă de deasupra orizontului e tăiată, iar culorile benzii orizontului sunt egalizate și peste lipitura repetării (`egalizeaza.py --color --wrap`).
- **Departele** e mai sus decât la pădure și podiș (y 7,8): orizontul câmpiei e mai sus decât al pădurii, iar altfel s-ar fi ascuns în spatele mijlocului.

Scenele:
- `Test_CampieDrum` (`campie_drum.txt`): grupul merge prin câmpie.
- `Test_LuptaCampie` (`campie_lupta.txt`): lupta. În F2, „Locul”: „Câmpie”.
- **Zona din spatele fețelor** (`portrait_zone=-2|13|8`): un copac singuratic, șiruri de copaci la orizont și un nor.

## Refacerea

```bash
S=Surse/Fundaluri/Campie; A=Assets/Art/Fundaluri/Campie; C=/tmp/campie; mkdir -p $C
python Tools/fundal/tile_h.py $S/campie_2_departe.png $C/cd.png --cols 320,3120 --overlap 640 --feather 30 --search 0.8 --flatten
python Tools/fundal/egalizeaza.py $C/cd.png $C/cd2.png --sigma 80 --strength 0.8 --rows 940,1328 --wrap
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/cd2.png')); al=a[:1060,:,3]; al[al<170]=0; a[:1060,:,3]=al; Image.fromarray(a).save('$C/cd3.png')"
python Tools/fundal/egalizeaza.py $C/cd3.png $A/Campie_Departe.png --sigma 45 --strength 1 --rows 900,1200 --wrap --color
python Tools/fundal/tile_h.py $S/campie_3_mijloc.png $C/cm.png --overlap 600 --feather 24 --search 0.8 --flatten
python Tools/fundal/egalizeaza.py $C/cm.png $C/cm2.png --sigma 70 --strength 0.85 --rows 760,1050 --wrap
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/cm2.png')); al=a[:840,:,3]; al[al<200]=0; a[:840,:,3]=al; Image.fromarray(a).save('$C/cm3.png')"
python Tools/fundal/egalizeaza.py $C/cm3.png $A/Campie_Mijloc.png --sigma 45 --strength 1 --rows 780,880 --wrap --color
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Campie/campie_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Campie/campie_lupta.txt"]'
```
