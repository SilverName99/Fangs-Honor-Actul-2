# Trecerile dintre locuri: pădure, podiș, câmpie, lanuri

Cerute de autor pe 13 decembrie 2026: în timp ce grupul merge, sus o să fie o hartă care arată unde e. Ar arăta bine cum iese grupul din pădure sau cum intră în ea, apoi și dintre podiș și câmpie. Autorul a lăsat la Claude ce generează.

**În joc** (făcut, 25 decembrie 2026, pasul V1): când drumul de pe harta sectorului trece dintr-un loc în altul, drumul văzut de aproape trece prin scena de aici, în amândouă sensurile.
- **Perechile de locuri** sunt în `Surse/Sector7/sector.txt` (`sector_teren=padure>podis|Test_TrecerePadurePodis`). Lanurile n-au o trecere a lor spre pădure și podiș: în locul ei, cea a câmpiei.
- **Cât de departe începe** (`Calatoria.Treceri`, `DrumulDeAproape.Treceri.cs`): atât de departe de mijloc cât spun orele rămase, deci grupul e la lizieră chiar la ora la care harta schimbă locul. La un loc străbătut în mai puțin de trei ore, între alte două, trece direct prin trecerea dintre vecinii lui.
- **Când se deschide**: când intri pe drum, după o luptă sau dimineața, sub imaginea taberei, ca să nu se vadă schimbarea; la vedere doar când în aceeași zi vin două hotare.
- **Oamenii** sunt cei cinci care știu să meargă, ca în `padure_drum.txt`; se văd doar cei din grup.

## Cum (propus de Claude)

Straturile se schimbă unul câte unul, fiecare cu viteza lui. Așa pădurea se rărește treptat, iar dealurile coboară încet în câmpie.
- **Cerul și departele** abia se mișcă cu camera, așa că trec încet unul în celălalt cât merge grupul (`fade=`, componenta `ApareCuCamera`).
  - Se schimbă abia cât se rărește pădurea. Departele locului nou urcă de jos cât apare (`urca=`). Cerut de autor: podișul apărea prea devreme și prea sus, „de după copac”.
  - Între câmpie și lanuri departele e același, dar la lanuri stă cu 1,7 unități mai sus (cerut de autor, 15 decembrie 2026; întâi 2, apoi coborât puțin). Acolo nu se estompează, doar urcă sau coboară încet cât trece imaginea de trecere (`fade=Departe|in|170|230|urca=1.7|muta`).
- **Mijlocul** are o imagine generată pentru fiecare trecere: liziera, dealurile care coboară, marginea lanului.
- **Drumul**, la pădure, are o bucată în care rădăcinile și frunzele fac loc ierbii (pentru intrare, întoarsă în oglindă). Câmpia și lanurile au drumul podișului, deci între ele drumul nu se schimbă.
- **Prim-planul** se schimbă acolo unde nu e nimic.

| Trecerea | Mijlocul (generat) | Drumul și prim-planul | Cerul și departele |
|---|---|---|---|
| pădure ↔ podiș | `Podis/trecere_iesire_padure.png`, `trecere_intrare_padure.png` | benzile pădure ↔ podiș | se estompează |
| pădure ↔ câmpie | `Campie/trecere_iesire_padure.png`, `trecere_intrare_padure.png` | aceleași ca la podiș | se estompează |
| podiș ↔ câmpie | `Campie/trecere_din_podis.png`, `trecere_spre_podis.png` | la fel (ale podișului) | departele se estompează |
| câmpie ↔ lanuri | `Lanuri/trecere_din_campie.png` (pentru întoarcere, în oglindă) | la fel | la fel |

## Benzile și bucățile

`Tools/fundal/trecere.py` lipește, fără cusătură, ultima parte a unei repetări din primul loc, imaginea de trecere și prima parte a unei repetări din al doilea loc, într-o bandă de cel mult 4080 px. Restul celor două repetări merge în bucăți puse chiar înainte și chiar după bandă. Toate sunt în `Assets/Art/Fundaluri/Trecere/`, numite `<De>_<La>_<strat>.png`, `_Inainte.png` și `_Dupa.png`, de exemplu `Padure_Campie_Mijloc.png`.
- **Înălțimea**: o imagine de trecere nu stă la aceeași înălțime cu vecinii ei.
  - La lizieră, unealta caută singură cât s-o întindă în jos și cât s-o miște (`--fit`), ca trunchiurile să ajungă tot sus.
  - Între podiș și câmpie, își înclină treptat un capăt (`--slant`), pentru că podișul e coborât, iar câmpia nu.
- **Culorile** imaginii de trecere sunt aduse la ale vecinului din stânga la un capăt și la ale celui din dreapta la celălalt (`--match-ends`). Fără asta, pe drum se vedea o treaptă de ton, ca o umbră.
- **Golul de jos**: sub lizieră rămânea un gol prin care se vedea cerul, deasupra ierbii din spatele drumului. Prima dată l-am umplut întinzând pământul în jos, iar autorul a văzut „zone blurate”. Acum sub goluri vine iarba locului (`--fill-bottom 0.8 --fill-with`).
- **Întinderea lizierei câmpie → pădure e fixată** (`--grow 0,30,0`, nu `--fit 2`). Pe 15 decembrie 2026 mijlocul pădurii a fost umplut jos (`Surse/Fundaluri/Padure/README.md`), iar `--fit` ar fi ales altă întindere (45 px în loc de 30), deci altă trecere decât cea aprobată de autor. Benzile refăcute atunci diferă de cele vechi doar jos și cu cel mult câteva niveluri de culoare în rest.
- **Repictări după lipire** (văzute de autor, 15 decembrie 2026), cu Nano Banana 3 și o mască (`Tools/fundal/repictare.py`; 6 imagini, câte două pe loc, 4,5 credite; toate în `variante/`):
  - **cusăturile de la lanuri**: unde `trecere.py` taie între lanuri și imaginea de trecere, rândul de grâu, gardul viu și brazdele nu se potriveau, iar tăietura se vedea ca o linie verticală („se putea puțin mai bine îmbinarea”). Repictate pe 560 px în jurul tăieturii (la x ~540 în `Lanuri_Campie_Mijloc` și ~3530 în `Campie_Lanuri_Mijloc`), din rândul 690 în jos. Alese `cusatura_nb_lc_1_15dec.png` și `cusatura_nb_cl_1_15dec.png`; în variantele 2 se mai vedea o linie în brazde;
  - **bolovanul cu mușchi de la ieșirea din pădure spre podiș**: imaginea de trecere se termina jos într-o fâșie oblică de pământ, întinsă și ștearsă, care cădea peste iarba podișului, iar sub bolovan apăreau pietrele din iarba podișului (`--fill-with`). Umplută în oglindă, ca mijlocul pădurii, se vedea bolovanul răsturnat, ca în apă. Acum e repictat locul (x 2000–3250, de la rândul 1115): bolovanul stă pe pământul pădurii, cu frunze, rădăcini și ferigi, care trece treptat în iarba aurie. Aleasă `bolovan_nb_2_15dec.png` (mai mult pământ de pădure); varianta 1 e mai luminoasă, cu bolovanul în iarbă.
  - Se refac după bandă: `trecere.py` ar scrie peste ele.

## Scenele

Toate au liziera (sau trecerea) la mijlocul ecranului după 200 de unități de mers (~89 s; numărul e și în `Calatoria.Treceri`): înaintea ei e loc cât mai mult de o zi de drum, ca jocul s-o poată deschide dimineața. După o bucată nouă se rulează `python Tools/fundal/claritate.py` (jocul arată copiile ei limpezi, `_Clar.png`). O scenă nouă se verifică fără Unity cu `_teste/revizie/runda2/ramuri/ajutoare/ecran_V1/cusaturi.py`.

| Scena | Fișierul |
|---|---|
| `Test_TrecerePadurePodis`, `Test_TrecerePodisPadure` | `trecere_padure_podis.txt`, `trecere_podis_padure.txt` |
| `Test_TrecerePadureCampie`, `Test_TrecereCampiePadure` | `trecere_padure_campie.txt`, `trecere_campie_padure.txt` |
| `Test_TrecerePodisCampie`, `Test_TrecereCampiePodis` | `trecere_podis_campie.txt`, `trecere_campie_podis.txt` |
| `Test_TrecereCampieLanuri`, `Test_TrecereLanuriCampie` | `trecere_campie_lanuri.txt`, `trecere_lanuri_campie.txt` (cu moara, în lanuri) |

Fiecare sens are scena lui: mijlocul abia se mișcă, iar o plimbare cu amândouă trecerile ar fi cerut minute întregi de mers între ele. Momentele zilei și vremea:
- cu pădurea: `trecere_momente.txt` și `trecere_vreme.txt` (7 straturi);
- între podiș și câmpie: `trecere6_momente.txt` și `trecere6_vreme.txt` (6 straturi);
- între câmpie și lanuri: ale câmpiei.

## Refacerea

Benzile, în ordine (Git Bash, din rădăcina proiectului; imaginile de trecere sunt cele din tabelul de sus):

```bash
P=Assets/Art/Fundaluri/Padure; PO=Assets/Art/Fundaluri/Podis; A=Assets/Art/Fundaluri/Campie; AL=Assets/Art/Fundaluri/Lanuri; T=Assets/Art/Fundaluri/Trecere
SP=Surse/Fundaluri/Podis; SC=Surse/Fundaluri/Campie; SL=Surse/Fundaluri/Lanuri
b() { python Tools/fundal/trecere.py "$@"; }
r() { echo --head 1000 --head-rest $T/$1_Inainte.png --tail 1000 --tail-rest $T/$1_Dupa.png; }
b $T/Padure_Podis_Mijloc.png $P/Padure_Mijloc.png $SP/trecere_iesire_padure.png $PO/Podis_Mijloc.png --grow 0,90,0 --match-ends 2 $(r Padure_Podis_Mijloc) --fill-bottom 0.8 --fill-with $PO/Podis_Mijloc.png
b $T/Podis_Padure_Mijloc.png $PO/Podis_Mijloc.png $SP/trecere_intrare_padure.png $P/Padure_Mijloc.png --shifts 0,-64,0 --match-ends 2 $(r Podis_Padure_Mijloc) --fill-bottom 0.8 --fill-with $PO/Podis_Mijloc.png
b $T/Padure_Podis_Drum_Egal.png $P/Padure_Drum_Egal.png $SP/trecere_drum.png $PO/Podis_Drum.png --shifts 0,auto,0 --dy 80 --match-ends 2 $(r Padure_Podis_Drum_Egal)
b $T/Podis_Padure_Drum_Egal.png $PO/Podis_Drum.png $SP/trecere_drum.png $P/Padure_Drum_Egal.png --mirror 2 --shifts 0,auto,0 --dy 80 --match-ends 2 $(r Podis_Padure_Drum_Egal)
b $T/Padure_Podis_PrimPlan.png $P/Padure_PrimPlan.png $PO/Podis_PrimPlan.png --overlap 300 --feather 12 --head 1500 --head-rest $T/Padure_Podis_PrimPlan_Inainte.png --tail 1500 --tail-rest $T/Padure_Podis_PrimPlan_Dupa.png
b $T/Podis_Padure_PrimPlan.png $PO/Podis_PrimPlan.png $P/Padure_PrimPlan.png --overlap 300 --feather 12 --head 1500 --head-rest $T/Podis_Padure_PrimPlan_Inainte.png --tail 1500 --tail-rest $T/Podis_Padure_PrimPlan_Dupa.png
b $T/Padure_Campie_Mijloc.png $P/Padure_Mijloc.png $SC/trecere_iesire_padure.png $A/Campie_Mijloc.png --fit 2 --match-ends 2 $(r Padure_Campie_Mijloc) --fill-bottom 0.8 --fill-with $A/Campie_Mijloc.png
b $T/Campie_Padure_Mijloc.png $A/Campie_Mijloc.png $SC/trecere_intrare_padure.png $P/Padure_Mijloc.png --grow 0,30,0 --match-ends 2 $(r Campie_Padure_Mijloc) --fill-bottom 0.8 --fill-with $A/Campie_Mijloc.png
b $T/Podis_Campie_Mijloc.png $PO/Podis_Mijloc.png $SC/trecere_din_podis.png $A/Campie_Mijloc.png --slant 2 --match-ends 2 $(r Podis_Campie_Mijloc) --fill-bottom 0.8 --fill-with $A/Campie_Mijloc.png
b $T/Campie_Podis_Mijloc.png $A/Campie_Mijloc.png $SC/trecere_spre_podis.png $PO/Podis_Mijloc.png --slant 2 --match-ends 2 $(r Campie_Podis_Mijloc) --fill-bottom 0.8 --fill-with $PO/Podis_Mijloc.png
b $T/Campie_Lanuri_Mijloc.png $A/Campie_Mijloc.png $SL/trecere_din_campie.png $AL/Lanuri_Mijloc.png --slant 2 --match-ends 2 $(r Campie_Lanuri_Mijloc) --fill-bottom 0.6 --fill-with $A/Campie_Mijloc.png
b $T/Lanuri_Campie_Mijloc.png $AL/Lanuri_Mijloc.png $SL/trecere_din_campie.png $A/Campie_Mijloc.png --mirror 2 --slant 2 --match-ends 2 $(r Lanuri_Campie_Mijloc) --fill-bottom 0.6 --fill-with $A/Campie_Mijloc.png
# la lanuri, ceața semitransparentă de sus a benzii (rândurile 0..760, alfa sub 200) e tăiată, ca la câmpie, dar nu și pe cei
# 1000 px de lanuri de la capătul benzii (Campie_Lanuri: la sfârșit; Lanuri_Campie: la început), cu o trecere de 100 px:
# marginea lanurilor e înmuiată anume (Surse/Fundaluri/Lanuri/README.md)
R="python Tools/fundal/retus.py"
$R taie-ceata $T/Campie_Lanuri_Mijloc.png $T/Campie_Lanuri_Mijloc.png --rows 760 --pastreaza sfarsit
$R taie-ceata $T/Lanuri_Campie_Mijloc.png $T/Lanuri_Campie_Mijloc.png --rows 760 --pastreaza inceput
# apoi repictările (vezi „Repictări după lipire”; V = Surse/Fundaluri/Trecere/variante)
V=Surse/Fundaluri/Trecere/variante; RP="python Tools/fundal/repictare.py lipeste"
$RP $T/Lanuri_Campie_Mijloc_Inainte.png,$T/Lanuri_Campie_Mijloc.png $V/cusatura_nb_lc_1_15dec.png $T/Lanuri_Campie_Mijloc_Inainte.png,$T/Lanuri_Campie_Mijloc.png --x 5780 --rows 600 --masca 5500,6060,690
$RP $T/Campie_Lanuri_Mijloc.png,$T/Campie_Lanuri_Mijloc_Dupa.png $V/cusatura_nb_cl_1_15dec.png $T/Campie_Lanuri_Mijloc.png,$T/Campie_Lanuri_Mijloc_Dupa.png --x 3530 --rows 600 --masca 3250,3810,690
$RP $T/Padure_Podis_Mijloc.png $V/bolovan_nb_2_15dec.png $T/Padure_Podis_Mijloc.png --x 2780 --rows 700 --masca 2000,3250,1115
# la urmă, fâșia palidă de cer rămasă deasupra lanurilor, pe orizont (26 decembrie 2026: se vedea ca o linie albă, zdrențuită);
# rândurile de dinainte rămân în variante/ (se pun la loc cu --inapoi)
python Tools/fundal/margine.py $T/Lanuri_Campie_Mijloc.png 2470 3420 --pastreaza $V/margine_lanuri_campie_26dec.png
python Tools/fundal/margine.py $T/Campie_Lanuri_Mijloc.png 660 1610 --pastreaza $V/margine_campie_lanuri_26dec.png
# (fâșiile și măștile pentru Nano Banana: aceleași argumente, cu „pregateste piese strip.png mask.png” în loc de „lipeste”)
```

Apoi fiecare scenă: `unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Trecere/<fișierul>"]'`.
