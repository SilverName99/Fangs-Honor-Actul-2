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
- `Moara.png`: tăiată la ce se vede, 1200 px înălțime.
  - Pe drum stă **departe** (cerut de autor, 14 decembrie 2026: „mai în spate și puțin nefocusată”), pe benzile de lan de la orizont: `Moara_Departe.png`, aceeași moară, la 400 px înălțime, puțin estompată (blur de 1,6 px), cu 28% din ceața câmpurilor îndepărtate și ceva mai puțin contrast. Pe ecran are ~110 px; `rare=…Moara_Departe.png|138|10.35|0.55|…`. Paralaxa e a mijlocului, ca să nu alunece pe câmpul pe care stă.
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
python Tools/fundal/tile_h.py $S/lanuri_3_mijloc.png $C/lm.png --overlap 520 --feather 24 --search 0.8 --flatten
python Tools/fundal/egalizeaza.py $C/lm.png $C/lm2.png --sigma 70 --strength 0.85 --rows 660,900 --wrap
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/lm2.png')); al=a[:710,:,3]; al[al<200]=0; a[:710,:,3]=al; Image.fromarray(a).save('$C/lm3.png')"
python Tools/fundal/egalizeaza.py $C/lm3.png $A/Lanuri_Mijloc.png --sigma 45 --strength 1 --rows 660,760 --wrap --color
python Tools/img/crop_alpha.py $S/moara.png $A/Moara.png --height 1200 --margin 4 --threshold 30
# moara de departe: mai mică, puțin estompată, în ceață (vezi „Ce iese în Unity”)
python -c "import numpy as np; from PIL import Image, ImageFilter; s=Image.open('$A/Moara.png').convert('RGBA'); im=s.resize((round(s.width*400/s.height),400),Image.LANCZOS); p=Image.new('RGBA',(im.width+16,im.height+16)); p.paste(im,(8,8)); a=np.array(p).astype(np.float32); a[...,:3]*=a[...,3:4]/255; b=np.array(Image.fromarray(a.astype(np.uint8),'RGBA').filter(ImageFilter.GaussianBlur(1.6))).astype(np.float32); al=b[...,3:4]; rgb=np.where(al>0,b[...,:3]*255/np.maximum(al,1e-3),0)*0.72+np.array([214,188,150])*0.28; rgb=(rgb-rgb.mean())*0.85+rgb.mean(); Image.fromarray(np.dstack([np.clip(rgb,0,255),al]).astype(np.uint8),'RGBA').save('$A/Moara_Departe.png')"
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Lanuri/lanuri_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Lanuri/lanuri_lupta.txt"]'
```
