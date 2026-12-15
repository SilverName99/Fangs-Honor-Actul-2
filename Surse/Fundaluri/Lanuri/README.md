# Lanurile: câmpia cu plantații, și moara de vânt

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

Al doilea fel de câmpie cerut de autor, 13 decembrie 2026: lanuri întinse. **Moara de vânt** (decis de autor) apare doar aici, și foarte rar, ca să nu pară că treci mereu pe lângă aceeași moară.

## Sursele

Seedream 5.5, 21:9, 2k. Costul e cu cel al câmpiei (`Surse/Fundaluri/Campie/README.md`).

| Fișier | Ce e | Ales din |
|---|---|---|
| `lanuri_3_mijloc.png` | lanuri în benzi paralele cu drumul: grâu copt în față, miriște cu snopi și baloți, arătură, garduri vii | 2 (`variante/mijloc_b.png` avea brazdele fugind spre un punct, care s-ar fi văzut la fiecare repetare) |
| `moara.png` | moara de vânt din Actul 1 (`Harta Satul/Camp/Moara poza.png`), singură, pe o movilă, pe fundal transparent | 1 (a ieșit bine din prima; 3:4) |
| `trecere_din_campie.png` | iarba sălbatică a câmpiei terminându-se la un gard viu, după care încep lanurile | 2 (`variante/din_campie_b.png`) |

Departele e al câmpiei, iar cerul, drumul și prim-planul sunt ale podișului. Referințele mijlocului: `Ferma poza.png`, `Piesa de harta camp.png`, `drum_amintire_camp.png` și `lupta_campuri.png` din Actul 1. Al doilea prompt cere explicit „the fields lying in long horizontal bands one behind the other, parallel to the bottom edge, with no lines converging to a vanishing point”.

## Ce iese în Unity

- `Assets/Art/Fundaluri/Lanuri/Lanuri_Mijloc.png`: ceața de la orizont e tăiată și egalizată, ca la câmpie.
  - **Oglindit** (cerut de autor, 15 decembrie 2026: același balot se repeta prea des). Înainte, stratul era repetat cu `tile_h.py` din 80% din sursă, avea 1976 px și se repeta la jumătate de ecran, deci același balot apărea de două ori pe ecran. Acum e sursa întreagă, apoi aceeași, întoarsă (`oglinda.py`): 6240 px, cam 1,7 ecrane până se repetă.
  - La axa din mijloc stăteau față în față cei doi baloți mari, ca niște gemeni. Cel din dreapta și umbra lui (x 3290–3690, rândurile 884–1020) sunt acoperiți cu miriște goală, de la x 1700–1960, cu marginile estompate. Stratul vechi e în `variante/mijloc_repetat_14dec.png`.
- `Moara.png`: tăiată la ce se vede, 1200 px înălțime.
  - Pe drum stă **departe** (cerut de autor, 14 decembrie 2026: „mai în spate și puțin nefocusată”), pe benzile de lan de la orizont: `Moara_Departe.png`, aceeași moară, la 400 px înălțime, puțin estompată (blur de 1,6 px), cu 15% din ceața câmpurilor îndepărtate (28% până pe 15 decembrie, când autorul a cerut mai puțină ceață) și ceva mai puțin contrast.
  - **Baza ei se pierde în câmp** (cerut de autor, 15 decembrie 2026). Movila verde-cenușie de sub turn se vedea ca un petic lipit pe miriște. Acum culoarea ei trage spre a miriștii (cu 0,5), iar marginea se estompează într-o elipsă în jurul bazei turnului; turnul și aripile rămân întregi (`Tools/fundal/moara_departe.py`). Cea veche e în `variante/moara_departe_14dec.png`. Pe ecran are ~110 px; `rare=…Moara_Departe.png|138|10.35|0.55|…`. Paralaxa e a mijlocului, ca să nu alunece pe câmpul pe care stă.
  - Apare cam o dată la 10 ecrane de mers, adică la ~3 minute. În scena de test apare după ~13 s.
  - Ia culoarea mijlocului, deci se întunecă seara și noaptea odată cu el.
  - În luptă nu apare: ar fi fost în fiecare luptă din lanuri.

Scenele:
- `Test_LanuriDrum` (`lanuri_drum.txt`): drumul.
- `Test_LuptaLanuri` (`lanuri_lupta.txt`): lupta. În F2, „Locul”: „Lanuri”.
- **Zona din spatele fețelor** (`portrait_zone=-12|13|8`): orizontul lanurilor, cu o căpiță și cer.

## Refacerea

```bash
S=Surse/Fundaluri/Lanuri; A=Assets/Art/Fundaluri/Lanuri; C=/tmp/lanuri; mkdir -p $C
python Tools/fundal/oglinda.py $S/lanuri_3_mijloc.png $C/lm.png
python Tools/fundal/egalizeaza.py $C/lm.png $C/lm2.png --sigma 70 --strength 0.85 --rows 660,900 --wrap
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/lm2.png')); al=a[:710,:,3]; al[al<200]=0; a[:710,:,3]=al; Image.fromarray(a).save('$C/lm3.png')"
python Tools/fundal/egalizeaza.py $C/lm3.png $C/lm4.png --sigma 45 --strength 1 --rows 660,760 --wrap --color
# balotul geamăn de la axa din mijloc: x 3290-3690, rândurile 884-1020, acoperit cu miriștea de la x 1700-1900 și 1760-1960
# (câte 200 px), cu margini estompate pe 28 px
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/lm4.png').convert('RGBA')).astype(np.float32); y0,y1=884,1020; p=np.concatenate([a[y0:y1,1700:1900],a[y0:y1,1760:1960]],1); m=np.ones((y1-y0,400),np.float32); k=(np.arange(28)+0.5)/28; k=k*k*(3-2*k); m[:,:28]*=k; m[:,-28:]*=k[::-1]; m[:28]*=k[:,None]; m[-28:]*=k[::-1][:,None]; m=m[...,None]; a[y0:y1,3290:3690]=a[y0:y1,3290:3690]*(1-m)+p*m; Image.fromarray(np.clip(a+0.5,0,255).astype(np.uint8),'RGBA').save('$A/Lanuri_Mijloc.png')"
python Tools/img/crop_alpha.py $S/moara.png $A/Moara.png --height 1200 --margin 4 --threshold 30
# moara de departe: mai mică, puțin estompată, puțin în ceață, cu movila pierdută în câmp (vezi „Ce iese în Unity”)
python Tools/fundal/moara_departe.py $A/Moara.png $A/Moara_Departe.png --raza 0.2,0.06 --pana 0.12 --nuanta 0.5
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Lanuri/lanuri_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Lanuri/lanuri_lupta.txt"]'
```
