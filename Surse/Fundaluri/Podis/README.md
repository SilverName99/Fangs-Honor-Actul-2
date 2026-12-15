# Podișul: dealuri mici, înierbate, pentru drumul văzut din lateral

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

Făcut pe 13 decembrie 2026 drept „câmpia fără plantații”. Autorul a văzut că nu e o câmpie, ci un podiș cu dealuri mici: „când am spus câmpii, mă refeream la lanuri întinse”. L-a păstrat ca zonă separată, pentru că voia oricum și o astfel de zonă. Câmpiile adevărate sunt în `Surse/Fundaluri/Campie` (plată) și `Surse/Fundaluri/Lanuri` (cu plantații).

## Sursele

Cinci straturi, ca la pădure, generate cu Seedream 5.5 (Higgsfield), format 21:9, rezoluția 2k (3120×1328), câte două variante. Împreună cu trecerile spre pădure (`Surse/Fundaluri/Trecere/README.md`): 16 imagini, 24 de credite (142,25 → 118,25).

| Fișier | Stratul | Ales din |
|---|---|---|
| `podis_1_cer.png` | cerul larg, la apus, cu nori luminați de jos | 2 aproape la fel (`variante/cer_b.png`) |
| `podis_2_departe.png` | dealuri line și păduri de toamnă în ceață, transparent deasupra | 2 (`variante/departe_b.png`, folosită și ea: vezi mai jos) |
| `podis_3_mijloc_a.png` (și `podis_3_mijloc_b.png`) | pajiști pe dealuri joase, copaci răzleți (un stejar, un mesteacăn, un păr), tufișuri, bucăți dintr-un zid de piatră | prima (a doua era luminată altfel; mai jos) |
| `podis_4_drum.png` | drumul de pământ prin iarbă înaltă aurie, cu flori de toamnă | 2 (`variante/drum_b.png`) |
| `podis_5_prim_plan.png` | smocuri de iarbă, un scaiete, un măceș cu bobițe, o piatră | 2 (`variante/prim_plan_b.png` avea plantele plutind, nu jos) |

**Referințele** (doar citite), din Actul 1: `Harta Satul/Camp/lupta_campuri.png`, `Harta Satul/Camp/Ferma poza.png`, `Misiuni/Roderick/Drumul catre crapatura/Prima zi/drum_amintire_camp.png`, `drum_amintire_plecare.png`, `drum_dupa_pod.png`. Și harta regiunii trimisă de autor (doar peisajul, fără cetăți). La cer și la departe, și cerul și departele pădurii, ca să se poată îmbina la trecere.

**Prompturile** se termină toate cu partea comună de stil:

> Match the painting style, colour palette and lighting of the reference images exactly: painterly semi-realistic digital illustration of open autumn countryside at golden hour [...]. Autumn only, no snow. No people, no animals, no buildings, no windmill, no fences, no crops or ploughed fields, no text, no frame. Flat side view for a side-scrolling 2D game, the horizon level, evenly spread across the whole width with no single focal point, so it can repeat side by side.

1. *Cerul:* "Parallax background layer 1 of 5, the sky: only the wide open sky above autumn countryside at golden hour, a warm hazy glow, pale gold and soft peach near the bottom fading to muted dusty blue at the top, long soft clouds lit warm from below, a little more cloud than over a forest. Keep the colours and soft painterly clouds of the sky in image 4 so the two skies can blend into each other. Nothing else: no hills, no trees, no ground, no sun disc, no birds."
2. *Departele:* "Parallax background layer 2 of 5, the far distance, on a fully transparent background: a long, low horizontal band of distant rolling hills and gentle open plains fading into atmospheric haze, with soft dark lines of far-off autumn woods and hedgerows on the hills and faint blue mountains on the horizon [...]. The band fills only the lower 45% of the image and reaches the bottom edge [...]; everything above it is fully transparent (no sky)."
3. *Mijlocul:* "Parallax background layer 3 of 5, the middle distance, on a fully transparent background: gently rolling open meadows of tall autumn grass in gold, ochre and faded green, with a few scattered lone trees (an old oak, a birch, a wild pear) with amber, orange and rust foliage standing far apart, low bushes and bramble patches, a few grey boulders and short broken sections of an old dry-stone wall half sunk in the grass. Wild meadow only: no crops, no fields, no fences. The meadow fills the lower 50% of the image [...]."
4. *Drumul:* "Parallax layer 4 of 5, the ground the characters walk on, on a fully transparent background: a side view of a dirt country road running straight and level across the whole width, packed brown earth with faint wheel ruts, small stones and a few fallen leaves, with a low back verge of tall golden grass, seed heads and small autumn wildflowers along its far edge and a front verge of grass tufts and clover along the bottom edge. The road and its verges fill only the lower 35% of the image [...]."
5. *Prim-planul:* "Parallax layer 5 of 5, the foreground closest to the viewer, on a fully transparent background: a few sparse elements standing on the bottom edge, far apart with long empty stretches between them - a big clump of tall golden grass with seed heads, a dry thistle plant, a low bush of wild rose with red hips, and a mossy grey stone half hidden in grass. None of them rises above the lowest 30% of the image [...]."

## Ce iese în Unity

`Assets/Art/Fundaluri/Podis/Podis_Cer.png`, `_Departe`, `_Mijloc`, `_Drum`, `_PrimPlan`, făcute să se repete fără cusătură, cu aceleași mărimi, înălțimi și viteze ca straturile pădurii (`padure_drum.txt`). Cerul, drumul și prim-planul podișului le folosesc și câmpia și lanurile.

**Repetarea prin oglindire** (14 decembrie 2026; autorul a cerut ca drumul de podiș să fie „refăcut puțin”, iar metoda e cea de la câmpie, `Tools/README.md`):
- **Mijlocul** e `podis_3_mijloc_a.png` întreagă, urmată de ea însăși în oglindă (6240 px, cam două ecrane), deci fără îmbinări. La cele două axe ale oglinzii stăteau față în față câte doi copaci (doi stejari, doi peri): partea din dreapta e repictată cu FLUX 3.1 după o mască, fără copacul din pereche (`variante/axa_mijloc_capat2.png`, `axa_mijloc_mijloc.png`), iar cerul repictat e decupat după culoarea lui (`axa_oglinda.py --cheie`). La axa de la capăt, stejarul e mai lat decât o fâșie obișnuită, deci fâșia e mutată 500 px spre dreapta (`--deplasare 500`); prima încercare, pe fâșia obișnuită, lăsase jumătate din stejar (`variante/axa_mijloc_capat.png`). Pe o repetare rămân patru copaci: un stejar, un păr și doi mesteceni departe unul de altul.
  - **Repictate din nou cu Nano Banana 3** (cerut de autor, 15 decembrie 2026: FLUX nu păstra lumina și stilul). Fâșiile sunt tăiate din stratul de până atunci (cu repictările FLUX, care oricum cad sub mască), câte două variante. Alese: axa din mijloc `variante/axa_nb_mijloc_mijloc_1_15dec.png` (pajiște cu tufe roșcate și câteva pietre, fără copac), axa de la capăt `axa_nb_mijloc_capat_2_15dec.png` (cealaltă păstra aproape tot ce pictase FLUX). Stratul cu FLUX e în `variante/mijloc_flux_14dec.png`.
- **Departele** e `podis_2_departe.png` întreagă, urmată de ea însăși în oglindă. **Pe 15 decembrie 2026 are și el axele repictate, cu Nano Banana 3** (cerut de autor: „la fel și la podiș”), fiindcă acesta ține ceața și scara dealurilor, unde FLUX nu reușise (mai jos). Nu mai e „V”-ul dealurilor și nici masa simetrică de pădure. Alese: capăt `variante/axa_nb_departe_capat_2_15dec.png`, mijloc `axa_nb_departe_mijloc_1_15dec.png`, lipite cu `--cheie --contrast 600` (contrastul repictării e adus la al pădurii încețoșate din stânga). Două coroane pictate albăstrui (x 2940–3120, rândurile 570–670; x 3780–4040, rândurile 695–805) sunt aduse spre cenușiul cald al ceții. Stratul de dinainte, **fără repictări** (ales atunci de autor dintre trei variante), e în `variante/departe_fara_repictari_15dec.png`.
- **Două locuri blenduite mai bine** (văzute de autor, 15 decembrie 2026, a doua oară):
  - pe marginea de sus a mijlocului, unde repictările au cerul decupat după culoare (`--cheie`), rămăsese o franjură de cer, o linie alb-albăstruie între pajiște și dealurile din spate. Marginea ia acum culoarea pajiștii de dedesubt (`retus.py margine-cer`). Stratul de dinainte: `variante/mijloc_margine_albastra_15dec.png`;
  - la marginea din dreapta a repictării departelui de la axa din mijloc (x ≈ 4000), un gard viu roșcat începea tăiat drept. Capătul lui tăiat (x 3984–4028, rândurile 1006–1046) e acoperit cu câmpul de la 82 px în stânga, cu margini moi (`retus.py acopera --stil umbra`), deci gardul începe acum cu prima tufă. Stratul de dinainte: `variante/departe_gard_taiat_15dec.png`.
- Înainte de 15 decembrie, departele era **fără repictări** (ales de autor dintre trei variante). Dealurile oblice fac la axe un „V” și pădurea o masă simetrică, dar departele merge încet și nu are nici pete, nici îmbinări. Înainte era făcut din două variante lipite, cu două îmbinări care se vedeau ca benzi verticale cețoase prin pădure. Repictările axelor n-au ieșit: FLUX picta un peisaj clar și mărunt lângă dealurile încețoșate (`variante/axa_departe_capat.png`, `axa_departe_mijloc.png`), iar peste un fond estompat lăsa la marginea măștii o pată cețoasă (`axa_departe_capat2.png`, `axa_departe_mijloc2.png`).
- Straturile de dinainte de oglindire, cu benzile lor, sunt în `inainte_de_oglinda/` (doar pe PC).
- Credite: 14 (6 pe mijloc, 8 pe încercările de la departe).

**Reparat** înainte, după ce l-a văzut autorul:
- **Mijlocul** e doar prima variantă, `podis_3_mijloc_a.png`. Cele două variante lipite aveau lumini diferite: la lipitură apărea o margine de lumină, ca o umbră pe deal, și o pată de ceață. Lumina mare e egalizată (`Tools/fundal/egalizeaza.py`), iar pajiștea e coborâtă în imagine cu 178 px, la cât e în liziera generată.
- **Drumul**: umbrele lungi pictate, pe care nu le arunca nimic și care reveneau la fiecare repetare, sunt egalizate.
- **Prim-planul** e coborât în imagine cu 30 px, ca vârfurile plantelor să stea la înălțimea celor din pădure.

Scenele:
- `Test_PodisDrum` (`podis_drum.txt`): grupul merge prin podiș.
- `Test_LuptaPodis` (`podis_lupta.txt`): lupta de test. În F2, „Locul”: „Podiș”.
- **Zona din spatele fețelor** (`portrait_zone=-12|13|8`): un mesteacăn în fața pădurii de toamnă, cu cer.
- Momentele zilei și vremea sunt la fel ca în pădure (`podis_momente.txt`, `podis_vreme.txt`).

## Refacerea

Git Bash, din rădăcina proiectului, cu Editorul deschis:

```bash
S=Surse/Fundaluri/Podis; A=Assets/Art/Fundaluri/Podis; C=/tmp/podis; mkdir -p $C
python Tools/fundal/tile_h.py $S/podis_1_cer.png $A/Podis_Cer.png --overlap 520 --feather 60 --flatten
python Tools/fundal/oglinda.py $S/podis_2_departe.png $C/d.png
# axele departelui (15 decembrie 2026): fâșiile, repictarea cu Nano Banana 3 (masca albă = se schimbă), lipirea cu cerul decupat
# după culoare și contrastul adus la ceața din stânga; apoi cele două coroane albăstrui aduse spre cenușiul cald (vezi mai sus)
python Tools/fundal/axa_oglinda.py pregateste $C/d.png $C/dc.png $C/dc_m.png --axa capat --rows 560 --mask-top 560
python Tools/fundal/axa_oglinda.py pregateste $C/d.png $C/dm.png $C/dm_m.png --axa mijloc --rows 560 --mask-top 560
python Tools/fundal/axa_oglinda.py lipeste $C/d.png $S/variante/axa_nb_departe_capat_2_15dec.png $C/d2.png --axa capat --rows 560 --cheie --contrast 600
python Tools/fundal/axa_oglinda.py lipeste $C/d2.png $S/variante/axa_nb_departe_mijloc_1_15dec.png $A/Podis_Departe.png --axa mijloc --rows 560 --cheie --contrast 600
python Tools/fundal/egalizeaza.py $S/podis_3_mijloc_a.png $C/m_eg.png --sigma 120 --strength 0.6 --rows 600,1328
python Tools/fundal/oglinda.py $C/m_eg.png $C/m_o.png
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/m_o.png')); o=np.zeros_like(a); o[178:]=a[:-178]; Image.fromarray(o).save('$C/m.png')"
# axele mijlocului: fâșiile de repictat (FLUX 3.1 Image; promptul: pajiștea continuă, fără niciun copac, cer albastru plat),
# apoi lipirea lor, cu cerul decupat după culoare
python Tools/fundal/axa_oglinda.py pregateste $C/m.png $C/mm.png $C/mm_m.png --axa mijloc --rows 570 --mask-top 570
python Tools/fundal/axa_oglinda.py lipeste $C/m.png $S/variante/axa_mijloc_mijloc.png $C/m2.png --axa mijloc --rows 570 --cheie
python Tools/fundal/axa_oglinda.py pregateste $C/m2.png $C/mc.png $C/mc_m.png --axa capat --rows 380 --mask-top 380 --deplasare 500
python Tools/fundal/axa_oglinda.py lipeste $C/m2.png $S/variante/axa_mijloc_capat2.png $C/m3.png --axa capat --rows 380 --cheie --deplasare 500
# apoi (15 decembrie 2026) aceleași două axe, repictate din nou cu Nano Banana 3, din fâșiile tăiate din m3
python Tools/fundal/axa_oglinda.py pregateste $C/m3.png $C/nm.png $C/nm_m.png --axa mijloc --rows 570 --mask-top 570
python Tools/fundal/axa_oglinda.py pregateste $C/m3.png $C/nc.png $C/nc_m.png --axa capat --rows 380 --mask-top 380 --deplasare 500
python Tools/fundal/axa_oglinda.py lipeste $C/m3.png $S/variante/axa_nb_mijloc_mijloc_1_15dec.png $C/m4.png --axa mijloc --rows 570 --cheie
python Tools/fundal/axa_oglinda.py lipeste $C/m4.png $S/variante/axa_nb_mijloc_capat_2_15dec.png $A/Podis_Mijloc.png --axa capat --rows 380 --cheie --deplasare 500
# apoi (15 decembrie 2026, a doua oară) franjura de cer de pe marginea mijlocului și capătul tăiat al gardului viu din departe
python Tools/fundal/retus.py margine-cer $A/Podis_Mijloc.png $A/Podis_Mijloc.png
python Tools/fundal/retus.py acopera $A/Podis_Departe.png $A/Podis_Departe.png --x 3984,4028 --rows 1006,1046 --dx -82 --stil umbra
# apoi benzile trecerilor podișului (Surse/Fundaluri/Trecere/README.md) și scenele: podișul și cele patru treceri ale lui
python Tools/fundal/egalizeaza.py $S/podis_4_drum.png $C/d_eg.png --sigma 70 --strength 0.85 --rows 760,1240
python Tools/fundal/tile_h.py $C/d_eg.png $A/Podis_Drum.png --overlap 520 --feather 30 --search 0.8 --flatten
python Tools/fundal/tile_h.py $S/podis_5_prim_plan.png $C/pp.png --overlap 300 --feather 12 --search 0.75
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/pp.png')); o=np.zeros_like(a); o[30:]=a[:-30]; Image.fromarray(o).save('$A/Podis_PrimPlan.png')"
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Podis/podis_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Podis/podis_lupta.txt"]'
```
