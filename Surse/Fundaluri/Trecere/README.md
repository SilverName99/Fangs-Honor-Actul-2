# Trecerea dintre pădure și câmpie

Cerută de autor pe 13 decembrie 2026: în timp ce grupul merge, sus o să fie o hartă care arată unde e. Ar arăta bine cum iese grupul din pădure și cum intră în ea. Autorul a lăsat la Claude ce generează pentru asta.

## Cum (propus de Claude)

Straturile se schimbă unul câte unul, fiecare cu viteza lui, așa că pădurea se rărește treptat în loc să fie tăiată.
- **Cerul și departele** abia se mișcă cu camera. Ar trebui să mergi mult prea mult ca să treci de o bandă de trecere pe ele, așa că se estompează unul în celălalt cât merge camera (`fade=`, componenta `ApareCuCamera`), fără imagini noi.
- **Mijlocul** are liziera, generată: pădurea deasă care se rărește, cu mesteceni tineri, puieți și tufișuri, apoi pajiștea. Sunt două imagini, una pentru ieșire și una pentru intrare, ca lumina să vină mereu din stânga.
- **Drumul**: o bucată în care rădăcinile, frunzele și ferigile de pe margine fac loc ierbii și trifoiului. Pentru intrarea în pădure e întoarsă în oglindă.
- **Prim-planul**: tufișurile pădurii, apoi plantele câmpiei, lipite unde nu e nimic între ele.

| Fișier | Ce e | Ales din |
|---|---|---|
| `Surse/Fundaluri/Campie/trecere_iesire_padure.png` | liziera la ieșirea din pădure (pădurea în stânga) | 2 (`variante/iesire_padure_b.png`) |
| `Surse/Fundaluri/Campie/trecere_intrare_padure.png` | liziera la intrarea în pădure (pădurea în dreapta) | 2 (`variante/intrare_padure_b.png`) |
| `Surse/Fundaluri/Campie/trecere_drum.png` | drumul pădurii trecând în drumul câmpiei | 2 (`variante/drum_trecere_b.png`) |

Seedream 5.5, 21:9, 2k, cu referințele mijlocul (sau drumul) pădurii și cel ales al câmpiei, ca să se potrivească la amândouă capetele. Prompturile spun „the forest of image 1 ends and the open meadow of image 2 begins, read from left to right” (la intrare, invers) și cer aceeași scară, aceeași înălțime a pământului și același stil.

## Benzile și bucățile

`Tools/fundal/trecere.py` lipește, fără cusătură, ultima parte a unei repetări din pădure, liziera și prima parte a unei repetări din câmpie, într-o bandă de cel mult 4080 px. Restul celor două repetări merge în două bucăți puse chiar înainte și chiar după bandă. Toate sunt în `Assets/Art/Fundaluri/Trecere/`: `Iesire_<strat>.png`, `Iesire_<strat>_Inainte.png`, `Iesire_<strat>_Dupa.png` și la fel pentru `Intrare_`.
- **Liziera ieșirii** e întinsă în jos cu 90 px (`--grow`), ca pământul ei să stea la înălțimea pădurii, iar trunchiurile să ajungă tot până sus.
- **Liziera intrării** e ridicată cu 64 px, unde se potrivește cel mai bine la amândouă capetele.
- Sub amândouă, pământul e prelungit în jos (`--fill-bottom 0.8`), altfel se vedea cerul printre ele și iarba din spatele drumului.

Scenele, cu bucățile puse cap la cap (`route=`) și liziera la mijlocul ecranului după 110 unități de mers (~49 s):
- `Test_DrumPadureCampie` (`trecere_padure_campie.txt`): grupul iese din pădure în câmpie.
- `Test_DrumCampiePadure` (`trecere_campie_padure.txt`): grupul intră din câmpie în pădure.

În Play, T grăbește timpul de 4 ori. Sunt două scene, nu una cu ieșire și intrare: mijlocul abia se mișcă, iar câmpia dintre cele două lizieri ar fi cerut peste trei minute de mers. Momentele zilei și vremea sunt cele ale pădurii, cu cerul și departele câmpiei colorate la fel ca ale ei (`trecere_momente.txt`, `trecere_vreme.txt`).

## Refacerea

```bash
S=Surse/Fundaluri/Campie; P=Assets/Art/Fundaluri/Padure; A=Assets/Art/Fundaluri/Campie; T=Assets/Art/Fundaluri/Trecere
python Tools/fundal/trecere.py $T/Iesire_Mijloc.png $P/Padure_Mijloc.png $S/trecere_iesire_padure.png $A/Campie_Mijloc.png --grow 0,90,0 --head 1000 --head-rest $T/Iesire_Mijloc_Inainte.png --tail 1000 --tail-rest $T/Iesire_Mijloc_Dupa.png --fill-bottom 0.8
python Tools/fundal/trecere.py $T/Intrare_Mijloc.png $A/Campie_Mijloc.png $S/trecere_intrare_padure.png $P/Padure_Mijloc.png --shifts 0,-64,0 --head 1000 --head-rest $T/Intrare_Mijloc_Inainte.png --tail 1000 --tail-rest $T/Intrare_Mijloc_Dupa.png --fill-bottom 0.8
python Tools/fundal/trecere.py $T/Iesire_Drum.png $P/Padure_Drum.png $S/trecere_drum.png $A/Campie_Drum.png --shifts 0,auto,0 --dy 80 --head 1000 --head-rest $T/Iesire_Drum_Inainte.png --tail 1000 --tail-rest $T/Iesire_Drum_Dupa.png
python Tools/fundal/trecere.py $T/Intrare_Drum.png $A/Campie_Drum.png $S/trecere_drum.png $P/Padure_Drum.png --mirror 2 --shifts 0,auto,0 --dy 80 --head 1000 --head-rest $T/Intrare_Drum_Inainte.png --tail 1000 --tail-rest $T/Intrare_Drum_Dupa.png
python Tools/fundal/trecere.py $T/Iesire_PrimPlan.png $P/Padure_PrimPlan.png $A/Campie_PrimPlan.png --overlap 300 --feather 12 --head 1500 --head-rest $T/Iesire_PrimPlan_Inainte.png --tail 1500 --tail-rest $T/Iesire_PrimPlan_Dupa.png
python Tools/fundal/trecere.py $T/Intrare_PrimPlan.png $A/Campie_PrimPlan.png $P/Padure_PrimPlan.png --overlap 300 --feather 12 --head 1500 --head-rest $T/Intrare_PrimPlan_Inainte.png --tail 1500 --tail-rest $T/Intrare_PrimPlan_Dupa.png
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Trecere/trecere_padure_campie.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Trecere/trecere_campie_padure.txt"]'
```
