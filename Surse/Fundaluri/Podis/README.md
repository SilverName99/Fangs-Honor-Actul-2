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

**Reparat** după ce l-a văzut autorul:
- **Mijlocul** e acum doar prima variantă, `podis_3_mijloc_a.png`. Cele două variante lipite aveau lumini diferite: la lipitură apărea o margine de lumină, ca o umbră pe deal, și o pată de ceață. Lumina mare e egalizată (`Tools/fundal/egalizeaza.py`), iar pajiștea e coborâtă în imagine cu 178 px, la cât e în liziera generată.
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
python -c "from PIL import Image; [Image.open(s).crop((1150,0,3120,1328)).save(d) for s,d in (('$S/podis_2_departe.png','$C/dep_a.png'),('$S/variante/departe_b.png','$C/dep_b.png'))]"
python Tools/fundal/trecere.py $A/Podis_Departe.png $C/dep_a.png $C/dep_b.png --overlap 520 --feather 120 --tile
python Tools/fundal/egalizeaza.py $S/podis_3_mijloc_a.png $C/m_eg.png --sigma 120 --strength 0.6 --rows 600,1328
python Tools/fundal/tile_h.py $C/m_eg.png $C/m_t.png --overlap 600 --feather 60 --search 0.8
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/m_t.png')); o=np.zeros_like(a); o[178:]=a[:-178]; Image.fromarray(o).save('$A/Podis_Mijloc.png')"
python Tools/fundal/egalizeaza.py $S/podis_4_drum.png $C/d_eg.png --sigma 70 --strength 0.85 --rows 760,1240
python Tools/fundal/tile_h.py $C/d_eg.png $A/Podis_Drum.png --overlap 520 --feather 30 --search 0.8 --flatten
python Tools/fundal/tile_h.py $S/podis_5_prim_plan.png $C/pp.png --overlap 300 --feather 12 --search 0.75
python -c "import numpy as np; from PIL import Image; a=np.array(Image.open('$C/pp.png')); o=np.zeros_like(a); o[30:]=a[:-30]; Image.fromarray(o).save('$A/Podis_PrimPlan.png')"
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Podis/podis_drum.txt"]'
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Podis/podis_lupta.txt"]'
```
