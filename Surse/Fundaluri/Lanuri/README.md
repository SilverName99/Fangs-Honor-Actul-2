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

Departele e al câmpiei (dar stă mai sus, vezi mai jos), iar cerul, drumul și prim-planul sunt ale podișului. Referințele mijlocului: `Ferma poza.png`, `Piesa de harta camp.png`, `drum_amintire_camp.png` și `lupta_campuri.png` din Actul 1. Al doilea prompt cere explicit „the fields lying in long horizontal bands one behind the other, parallel to the bottom edge, with no lines converging to a vanishing point”.

## Ce iese în Unity

- `Assets/Art/Fundaluri/Lanuri/Lanuri_Mijloc.png`: ceața de la orizont e tăiată și egalizată, ca la câmpie.
  - **Oglindit** (cerut de autor, 15 decembrie 2026: același balot se repeta prea des). Înainte, stratul era repetat cu `tile_h.py` din 80% din sursă, avea 1976 px și se repeta la jumătate de ecran, deci același balot apărea de două ori pe ecran. Acum e sursa întreagă, apoi aceeași, întoarsă (`oglinda.py`): 6240 px, cam 1,7 ecrane până se repetă.
  - La axa din mijloc stăteau față în față cei doi baloți mari, ca niște gemeni. Cel din dreapta și umbra lui (x 3290–3690, rândurile 884–1020) sunt acoperiți cu miriște goală, de la x 1700–1960, cu marginile estompate. Stratul vechi e în `variante/mijloc_repetat_14dec.png`.
  - **Cele două axe ale oglinzii, repictate** (văzut de autor, 15 decembrie 2026: „aici pare dublat ceva”). Lângă fiecare axă, copacii din zare, pâlcurile din gardul viu, tufele din față și snopii apăreau de două ori, față în față; la capăt, cei patru snopi și balotul mare aveau câte un geamăn. Partea din dreapta a fiecărei axe e repictată (`Tools/fundal/axa_oglinda.py`, banda de la rândul 660, masca de la rândul 705, sub conturul dealurilor):
    - Întâi cu FLUX 3.1 (4 credite, `variante/axa_mijloc_15dec.png`, `axa_capat_15dec.png`). Autorul a găsit că FLUX nu păstrează lumina și stilul, așa că le-am refăcut cu **Nano Banana 3** (Google, 0,75 credite pe imagine, 6 imagini). Acesta lasă neatins ce e în afara măștii și ține lumina și pensulația; acum e de preferat la repictări.
    - Alese: la capăt `variante/axa_nb_capat_1_15dec.png` (miriștea din dreapta e deschisă, tufele din față sunt altfel); la mijloc `axa_nb_mijloc_3_15dec.png` (alți copaci în zare, alte pâlcuri în gardul viu, un singur snop, brazdele tot drepte). Celelalte au ieșit așa: `axa_nb_mijloc_1` avea brazde oblice, care fug spre un punct; `axa_nb_mijloc_2` aproape nu schimba nimic; `axa_nb_mijloc_4` avea copaci prea mari, ca în lan.
    - Înainte de lipire, snopii și baloții geamăn care trec de marginea din dreapta a benzii sunt acoperiți în strat cu miriște goală. Altfel, îmbinarea i-ar tăia drept, iar lumina repictării s-ar întuneca spre ei. La capăt, balotul (x 770–1060, rândurile 872–1028) e acoperit cu miriștea repictării de la 400 px în stânga; la mijloc, cei trei snopi (x 3780–4140, rândurile 840–1028) cu câmpul de imediat din dreapta (de la 380 px), unde brazdele arăturii sunt pe aceleași rânduri. Prima dată i-am acoperit cu miriștea de la 500 px în stânga, dar acolo brazdele erau pe alte rânduri, iar arătura părea dublată și ștearsă (văzut de autor, 15 decembrie 2026).
    - Stratul oglindit, de dinainte, e în `variante/mijloc_oglindit_15dec.png`.
  - **Atenție, după orice schimbare de lățime a stratului:** scenele își scriu lățimea stratului când sunt construite (paralaxa sare înapoi exact cu atât). Am uitat la început să le refac, iar drumul lanurilor „se schimba brusc” (văzut de autor, 15 decembrie 2026): stratul sărea înapoi la fiecare 29 de unități, în mijlocul imaginii noi. Trebuie refăcute cu `FundalBuilder` scenele lanurilor (`lanuri_drum.txt`, `lanuri_lupta.txt`) și ale trecerilor câmpie ↔ lanuri, iar înainte, benzile acestor treceri (`Surse/Fundaluri/Trecere/README.md`), fiindcă se leagă de capetele stratului.
- **Departele stă mai sus decât la câmpie** (cerut de autor, 15 decembrie 2026: „nu ar trebui ridicată puțin mai mult secvența din spate? că abia se vede”): y 9,5 în loc de 7,8 (`lanuri_drum.txt`, `lanuri_lupta.txt`). Orizontul lanurilor e mai sus decât al câmpiei și ascundea aproape tot departele, de se vedeau doar vârfurile copacilor; acum se văd șirurile de copaci întregi, ca la câmpie. La trecerile câmpie ↔ lanuri, departele urcă (sau coboară) încet cu 1,7 unități, fără să se estompeze, cât trece pe ecran imaginea de trecere (`fade=Departe|in|170|230|urca=1.7|muta`).
  - Întâi l-am pus la 9,8; autorul l-a găsit apoi „puțin prea sus” (15 decembrie 2026), cu o fâșie lată de câmpuri palide între copaci și lanuri. La 9,5 (cu ~13 px mai jos pe ecran) șirul de copaci din stânga stă chiar pe marginea lanurilor, iar copacii din dreapta rămân întregi; la 9,4 și mai jos, marginea lanurilor începe să taie copacii din dreapta.
  - Ridicat, departele a ajuns cu gardul viu întunecat chiar în spatele marginii lanurilor, iar pâlcurile de ceață pictate pe margine se vedeau ca niște forme lipite, cu contur tare. Marginea e acum înmuiată (`retus.py margine-moale`, rândurile 650–720). Cea de dinainte: `variante/mijloc_margine_taiata_15dec.png`.
  - **Câmpurile de sub departe erau prea albicioase** (văzut de autor, 15 decembrie 2026: „este prea albicioasă această parte”). Nu erau mai luminoase, ci mai spălate: albastru minus roșu era de −71 pe rândurile 695–750 ale mijlocului, față de −130 la miriștea aurie de dedesubt și −70 la câmpurile departelui, care sunt mai departe și ar trebui să fie ele mai palide. Acum fiecare pixel își păstrează luminozitatea și ia tenta aurie a pixelilor cu adevărat aurii din rândurile vecine, cu atât mai mult cu cât era mai spălat, plus o umbră de întunecare (`retus.py dezalbeste`, rândurile 670–790, `--prag-auriu 0.85`). Acolo, albastru minus roșu a ajuns la −105; în joc, câmpurile de sub copaci sunt aurii, iar cele ale departelui rămân puțin mai palide. Cel de dinainte: `variante/mijloc_albicios_15dec.png`.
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
# apoi cele două axe (15 decembrie 2026): benzile, repictarea cu Nano Banana 3 (masca albă = se schimbă), adusă la 1800x668,
# snopii și baloții de dincolo de marginea benzii acoperiți cu miriște (vezi mai sus: lm5b = stratul cu balotul acoperit,
# lm6b = lm6 cu snopii acoperiți; nbc1, nbm3 = repictările alese), apoi lipirea; întâi capătul, apoi mijlocul
python Tools/fundal/axa_oglinda.py pregateste $A/Lanuri_Mijloc.png $C/s_capat.png $C/m_capat.png --axa capat --rows 660 --mask-top 705
python Tools/fundal/axa_oglinda.py pregateste $A/Lanuri_Mijloc.png $C/s_mijloc.png $C/m_mijloc.png --axa mijloc --rows 660 --mask-top 705
python Tools/fundal/axa_oglinda.py lipeste $C/lm5b.png $C/nbc1.png $C/lm6.png --axa capat --rows 660
python Tools/fundal/axa_oglinda.py lipeste $C/lm6b.png $C/nbm3.png $A/Lanuri_Mijloc.png --axa mijloc --rows 660
# apoi (15 decembrie 2026, după ce departele a fost ridicat) marginea de sus, înmuiată
python Tools/fundal/retus.py margine-moale $A/Lanuri_Mijloc.png $A/Lanuri_Mijloc.png --rows 650,720
# și câmpurile de sub departe, mai puțin albicioase
python Tools/fundal/retus.py dezalbeste $A/Lanuri_Mijloc.png $A/Lanuri_Mijloc.png --rows 670,695,750,790 --intunecare 0.1 --prag-auriu 0.85
# apoi benzile trecerilor câmpie ↔ lanuri (Surse/Fundaluri/Trecere/README.md), care se leagă de capetele stratului
python Tools/img/crop_alpha.py $S/moara.png $A/Moara.png --height 1200 --margin 4 --threshold 30
# moara de departe: mai mică, puțin estompată, puțin în ceață, cu movila pierdută în câmp (vezi „Ce iese în Unity”)
python Tools/fundal/moara_departe.py $A/Moara.png $A/Moara_Departe.png --raza 0.2,0.06 --pana 0.12 --nuanta 0.5
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Lanuri/lanuri_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Lanuri/lanuri_lupta.txt"]'
```
