# Pădurea: fundalul în mișcare pentru drumul văzut din lateral

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

## Sursele

Cinci straturi, de departe în aproape, generate cu Seedream 5.5 (Higgsfield), format 21:9, rezoluția 2k (3120×1328), câte 1,5 credite:

| Fișier | Stratul | Fundal |
|---|---|---|
| `padure_1_cer.png` | cerul, la apus de soare, toamna | opac |
| `padure_2_departe.png` | dealuri cu pădure, în ceață | transparent deasupra |
| `padure_3_mijloc.png` | trunchiuri înalte, coroane de toamnă, ferigi la bază | transparent între trunchiuri |
| `padure_4_drum.png` | drumul de pământ, cu marginea din spate (iarbă, ferigi) și cea din față (rădăcini, frunze) | transparent deasupra |
| `padure_5_prim_plan.png` | câteva tufișuri, un trunchi căzut și un ciot, rare | transparent |

**Referințele** (aceleași cinci la toate straturile), din Actul 1, doar citite: `Harta Satul/Padure/Padure - imagine de zona.png`, `Padure camp de lupta.png`, `Padure urme.png`, `Padure camp.png` și `Misiuni/Roderick/Drumul catre crapatura/Prima zi/drum_padure.png`. Toate sunt de toamnă, cu lumină aurie printre trunchiuri.

**Prompturile** (în engleză, ca pentru model). Fiecare se termină cu partea comună de stil:

> Match the painting style, colour palette and lighting of the reference images exactly: painterly semi-realistic digital illustration of an autumn forest at golden hour [...]. Autumn only, no snow. No people, no animals, no text, no frame. Flat side view for a side-scrolling 2D game, [...] evenly spread across the whole width with no single focal point, so it can repeat side by side.

1. *Cerul:* "Parallax background layer 1 of 5, the sky: only the sky seen above an autumn forest at golden hour - a warm hazy glow, pale gold and soft peach near the bottom fading to muted dusty blue at the top, a few soft wispy clouds lit warm from below. Nothing else: no trees, no hills, no ground, no sun disc."
2. *Departele:* "Parallax background layer 2 of 5, the far distance, on a fully transparent background: a long horizontal band of distant rolling hills covered in autumn forest, softened by atmospheric haze, low contrast, desaturated amber, dusty orange and blue-grey, the tree canopies only as soft shapes with faint pine silhouettes. The band fills the lower 65% of the image and reaches the bottom edge; its top edge is an irregular, gentle silhouette of treetops and hills; everything above it is fully transparent (no sky)."
3. *Mijlocul:* "Parallax background layer 3 of 5, the middle distance, on a fully transparent background: a row of tall forest trees - straight pine trunks and a few oaks and beeches with amber, orange and rust foliage - standing across the whole width at irregular spacing, with clear transparent gaps between the trunks and between the crowns where a farther layer will show through. Ferns, low bushes and fallen leaves at their feet along the bottom, reaching the bottom edge; the crowns go out through the top edge. Soft golden light rays and slight haze, a little less detail than a foreground."
4. *Drumul:* "Parallax layer 4 of 5, the ground the characters walk on, on a fully transparent background: a side view of a dirt forest road running straight and level across the whole width, packed brown earth with faint wheel ruts, small stones and scattered fallen autumn leaves, with a low back verge of moss, grass tufts and small ferns along its far edge and a front verge of leaves and roots along the bottom edge. The road and its verges fill only the lower 35% of the image; everything above the back verge is fully transparent. Dappled warm light from the left."
5. *Prim-planul:* "Parallax layer 5 of 5, the foreground closest to the viewer, on a fully transparent background: a few sparse elements standing on the bottom edge, far apart with long empty stretches between them - a large clump of ferns, a low bush with orange leaves, a mossy fallen log lying along the ground and a short broken tree stump. None of them rises above the lowest 30% of the image; everything else is fully transparent. Slightly darker and more saturated than the background, warm rim light, a little soft focus."

## Ce iese în Unity

- `Assets/Art/Fundaluri/Padure/Padure_Cer.png`, `_Departe`, `_Mijloc`, `_Drum`, `_PrimPlan`: straturile, făcute să se repete fără cusătură (`Tools/fundal/tile_h.py`);
- scena `Assets/Scenes/Test_PadureDrum.unity`, făcută din `padure_drum.txt`: cele cinci straturi, fiecare cu `Paralaxa` și repetat fără capăt, plus șase Vale care merg împreună spre dreapta, așezați puțin la întâmplare, cu camera după ei. După 300 s se opresc în Odihnă (cerut de autor: după 20 s se opreau prea repede). În Play: Space = se opresc sau pornesc din nou, L = intră în luptă (încă o dată: ies).

**Mărimile, la 1920×1080:**
- Vale are ~275 px înălțime;
- grupul (cerut de autor): așezat puțin la întâmplare, nu pe rânduri. Vale merg unul după altul la ~125 px (cu până la 30% mai aproape sau mai departe), fiecare la alt loc pe lățimea drumului, pe ~77 px; cei mai din spate sunt mai sus și desenați în spatele celorlalți. Așezarea e sămânța 2 din `padure_drum.txt`, aleasă dintre șase. Tot grupul are ~760 px, cu mijlocul la 38% din lățimea ecranului, iar camera îl ține acolo;
- banda de pământ a drumului are ~170 px, iar tălpile stau pe mijlocul ei, între ~150 și ~230 px de marginea de jos;
- prim-planul stă doar sub drum: cel mai înalt tufiș are ~130 px și nu ajunge la tălpi.

**Viteze** (`Paralaxa`, 1 = cu camera, 0 = cu drumul): cer 0.97, departe 0.85, mijloc 0.55, drum 0, prim-plan −0.45.

**Momentul zilei** (`padure_momente.txt`; în Play, tastele 1–4: dimineață, amiază, seară, noapte, cu o trecere de 2 s):
- doar din lumina generală 2D (culoare și tărie) și din culoarea fiecărui strat, fără imagini noi. Amiaza e cum sunt pictate straturile;
- noaptea, două torțe (în mâna primului și a celui de-al patrulea) și stele mici din particule. Lumina torțelor cade pe drum, pe personaje și pe prim-plan, dar nu pe cer, departe și mijloc, care stau pe stratul de desenare „Fundal”;
- S arată sau ascunde stelele, ca să se vadă noaptea și fără ele.

## Vremea

`padure_vreme.txt`: senin, ceață, ploaie ușoară, ploaie torențială. Se aleg din panoul F2 sau cu tasta V, în ambele scene.
- Fiecare vreme spune cât din lumină rămâne, cât de cenușii devin lumina și straturile, cât de deasă e ceața, cât de tare plouă și cât din lumina torțelor rămâne. Se pune peste momentul zilei.
- Ceața: pânze de ceață în fața straturilor (`ceata_straturi`, cele mai dese la depărtare) și ceață care plutește (`ceata_plutire`). Prim-planul, fiind în fața personajelor, nu primește o pânză pe tot ecranul, ci una doar pe forma lui (shaderul `Assets/Shaders/SilhuetaCeata.shader`); ceața de la sol trece și peste el.
- Ploaia: dungi din particule peste tot; când toarnă, stropi pe drum, bălți de noroi cu cercuri de picături și fire de apă care se scurg pe ecran și deformează ce e în spate (shaderul `Assets/Shaders/PicaturaEcran.shader`, pe stratul de desenare „Ecran”).
- Bălțile (`balti=`) stau pe stratul drumului, câte una din fiecare pe fiecare bucată a lui, ca să vină odată cu el.

## Lupta de test

`padure_lupta.txt` face scena `Assets/Scenes/Test_LuptaPadure.unity`, pe care o pornește panoul de test (F2):
- aceleași cinci straturi și aceleași momente ale zilei, cu camera mai aproape și nemișcată (Vale în luptă are ~325 px). Marginea de jos a ecranului cade pe drum, altfel se vede sub el o fâșie de cer; `FundalBuilder` dă un avertisment dacă se întâmplă;
- aliații (Vale) în stânga, lupii în dreapta, fiecare tabără pe 2 linii cu câte 3 locuri: în față (spre mijloc), la mijloc și în spate. Fiecare loc de sus stă exact deasupra celui de jos, cu ~140 px mai sus pe drum, ca din cei de sus să se vadă cam până la brâu. Locurile lupilor sunt mai rare, pentru că lupii sunt mai lungi;
- fără panou, 4 contra 4; cu panoul, câți se aleg acolo;
- noaptea, două torțe înfipte în pământ, desenate în spatele personajelor;
- lovitura, ca în DD (componenta `Lovitura`): lupta se întunecă, camera se apropie puțin și apar mari cel care lovește, pe partea lui, și cel lovit, pe cealaltă. Cel care lovește înaintează spre mijloc, cel lovit tresare, se înroșește o clipă și e împins înapoi; în 1,6 s totul revine. Marginile tăiate ale imaginilor rămân în afara ecranului. Deocamdată se pornește din panoul de test (F2) sau cu Space (Vale lovește lupul din față) și L (lupul îl lovește pe Vale).

## Refacerea

Git Bash, din rădăcina proiectului, cu Editorul deschis:

```bash
S=Surse/Fundaluri/Padure; A=Assets/Art/Fundaluri/Padure
python Tools/fundal/tile_h.py $S/padure_1_cer.png $A/Padure_Cer.png --overlap 520 --feather 60 --flatten
python Tools/fundal/tile_h.py $S/padure_2_departe.png $A/Padure_Departe.png --overlap 640 --feather 120 --search 0.55
python Tools/fundal/tile_h.py $S/padure_3_mijloc.png $A/Padure_Mijloc.png --overlap 520 --feather 12 --search 0.8
python Tools/fundal/tile_h.py $S/padure_4_drum.png $A/Padure_Drum.png --overlap 520 --feather 14 --search 0.8
python Tools/fundal/tile_h.py $S/padure_5_prim_plan.png $A/Padure_PrimPlan.png --overlap 300 --feather 12 --search 0.75
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Padure/padure_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Padure/padure_lupta.txt"]'
```

- **Departele** se îmbină pe o bandă lată (`--feather 120`), pentru că dealul în ceață din stânga nu se potrivește cu pădurea din dreapta. Așa, ceața apare treptat.
- **Prim-planul:** `--search` lasă afară ferigile tăiate de marginea din stânga a imaginii.
