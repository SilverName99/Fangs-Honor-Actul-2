# Fundalurile taberei, goale (24 și 25 decembrie 2026)

Decis de autor: „Fundalul are doar focul și oala pe trepied, fără saci de dormit, cort sau bagaje.” Toate au 1920×1080.

| Fișier | Ce e | Cum s-a făcut |
|---|---|---|
| `padure.png` | pădurea autorului | doar mărită și tăiată, ca în `planse_elian.py`; nimic repictat |
| `padure_stinsa.png` | focul stins, noapte rece | editare Nano Banana 3, apoi răcită din unealtă (mai rămăsese cald pe trunchiuri și pe frunze) |
| `padure_ploaie.png` | ud, foc slab, acoperiș mic pe trepied | editare Nano Banana 3; șterse câteva picături încremenite sub pânză |
| `camp.png` | câmpul din joc, cu trepied | trepiedul **autorului**, decupat din `padure.png` și mărit cu 15%, cât e mai mare inelul de aici; în rest, pixelii vechi |
| `camp_trepied.png` | doar trepiedul, lanțul și oala | același decupaj, pe transparent |
| `camp_stinsa.png` | câmpul cu focul stins | din unealtă, fără generare (mai jos) |
| `camp_ploaie.png` | câmpul pe ploaie | editare Nano Banana 3 a lui `camp.png` |
| `padure_stinsa_ploaie.png` | pădurea pe ploaie, fără foc | patru editări Nano Banana 3, din fiecare doar ce e bun (mai jos, „Pe ploaie, fără foc”) |
| `camp_stinsa_ploaie.png` | câmpul pe ploaie, fără foc | două editări Nano Banana 3 |

**În joc, pe câmp:** fundalul, oamenii din spatele focului, `CampFlacara.png` la locul ei de acum (805, 405), apoi `camp_trepied.png` peste tot ecranul. Ploaia nu e pictată: o desenează jocul.

**`camp_stinsa.png`** nu pornește din `CampStinsa.png`: acela păstra flacăra, decolorată, și iarba caldă. Pornește din `Camp.png`; lumina rece și cenușa vin din perechea veche (`camp_b.png` / `camp_b_stins_aliniat.png`), care are același inel. Trepiedul e cel din `padure_stinsa.png`.

**Refacere:** `python -I -X utf8 Surse/Tabara/v3/unelte/fundaluri_tabara.py` (cu `plansa` la sfârșit face și planșa, cât timp cele vechi mai sunt în joc). Originalele: `Surse/Tabara/v3/generate/fundal_*.png`. Suprapunerea o face `Tools/img/aliniaza.py`.

**Verificat:** față de imaginea cu focul aprins, abaterea e de 0,02–0,08 pixeli la mijloc și sub 0,7 pixeli oriunde. Nicio urmă de culcuș, cort sau copertină.

## Pe ploaie, fără foc (25 decembrie 2026)

E seara cea mai grea: plouă și nu mai sunt lemne. Același loc, dar ud: noroi, apă în urmele de roți, vatra înecată, nori joși, ultimul fir de fum.

- **Apa stă în aceleași locuri ca în imaginea de ploaie cu focul aprins**, iar acoperișul mic de pe trepied rămâne. În joc, una trece în cealaltă când trimiți pe cineva după lemne.
- **Noaptea e cea din imaginea cu focul stins**: ce rămăsese cald s-a răcit, iar culoarea și lumina ei s-au pus pe pete mari. Norii sunt cei de pe ploaie, puțin mai închiși.
- **Pământul e tras puțin spre ardezie**: când nu arde focul, jocul îi arată pe oameni în culori reci, iar pe un pământ cafeniu păreau lipiți. Din același motiv, pe ploaie ei sunt puțin mai cenușii decât pe vreme uscată.
- **Nicio apă nu e mai luminoasă decât cerul**, în afară de sclipiri.

**Pădurea**, din patru treceri: prima (`..._nano_1`), tot locul; a doua, cu mască, apa din urmele de roți; a treia, de aproape, pământul din poiană; a patra, de aproape, vatra. Cele patru băltoace din părțile poienii ieșiseră dintr-o singură culoare: unealta le dă copacii oglindiți, ca la băltoaca din față. **Câmpul**, din două: tot locul, apoi, de aproape, iarba culcată și băltoacele. O a cincea trecere a pădurii n-a fost păstrată.

**Refacere:** `python -I -X utf8 Surse/Tabara/v3/unelte/ploaie_fara_foc.py` (cu `masoara` la sfârșit doar măsoară), apoi `python Tools/img/tabara_piese.py`, care le duce în joc și face din ele zorii pe ploaie. Originalele: `Surse/Tabara/v3/generate/fundal_*_stinsa_ploaie_nano_*.png`.

**Norii din zori** (`camp_zori.png`, `camp_zori_ploaie.png`) se iau din câmpul pe ploaie fără foc. În cel cu focul aprins e pictat fumul focului, iar dimineața fumul rămânea singur deasupra câmpului.

**Verificat:** față de imaginea cu focul stins, trepiedul, vatra, oala și locurile saltelelor stau la cel mult 0,3 pixeli; față de cea cu focul aprins pe ploaie, la cel mult 0,55.

## Prompturile

Nano Banana 3, 2K, 16:9, 0,75 credite bucata.

### padure_stinsa (referință: `padure.png`)

```text
Edit this painted night forest. Same place, same camera, same framing, later in the night: THE FIRE HAS GONE OUT. In the game this picture is laid exactly over the first one, so every tree, stone, fern, root, fallen leaf, the path, the ring of stones, the wooden tripod, the crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move, add or remove anything.

WHAT CHANGES
1. In the ring of stones there are no flames, no embers and no glow: only cold pale-grey ash and the same logs, now charred black and cracked. One thin thread of grey smoke rises from the ash, past the pot, and fades out.
2. All the warm firelight is gone from the whole picture. No orange anywhere on the ground, on the stones, on the tripod, on the pot, on the tree trunks. The clearing, once lit orange, is now lit only by the night: a cold, dim, blue moonlight from the sky behind the trees, soft and even, with a faint cold blue edge on the tops of the stones, the tripod poles and the rim of the pot. The brown earth looks dark blue-grey, the grass a dull cold green. The autumn leaves keep only a trace of muted rust colour.
3. The picture is dark and quiet but still readable: the clearing's ground, the ring, the tripod and the pot can all be seen clearly.

Keep the same painting: the same finely painted brush, the same soft detail in bark, leaves and earth. The clearing stays empty: no people, no tent, no bedrolls, no baggage, no lantern, no awning, no text.
```

### padure_ploaie (referință: `padure.png`)

```text
Edit this painted night forest. Same place, same camera, same framing, ON A RAINY NIGHT. In the game this picture is laid exactly over the first one, so every tree, stone, fern, root, the path, the ring of stones, the wooden tripod with its crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move or remove anything.

WHAT CHANGES
1. The ground is wet: the earth of the clearing and the path is darker, soaked and slightly shiny, with a few small shallow puddles lying flat in the hollows of the earth, mostly in front of the fire; the nearest ones give back the fire as small broken warm glints, the farther ones the cold blue of the sky. Wet sheen on the stones, the roots and the leaves.
2. The fire is weaker: low small flames, about half as high as now, a little smoke. Its warm light reaches only a short way around the ring; the rest of the clearing falls back into cold blue-grey dark. The whole picture is a little darker, cooler and less saturated.
3. A small square of grey-brown waxed canvas is tied like a little roof over the very top of the tripod, right where the three poles cross, its corners pulled down and tied with cord to the upper part of the poles, above the crossbar. It is SMALL: narrower than the distance between the tripod's feet, about as wide as the crossbar; it ends above the crossbar, so that the crossbar, the chain, the pot and everything to the left and right of the tripod stay visible. It rests on the tripod only: no extra poles, no ropes to the ground. A few drops hang from its edge, and the fire lights it faintly from below.
4. Low mist between the far trees; no stars.

VERY IMPORTANT: do NOT paint falling rain, no rain streaks, no drops in the air, no splashes: the game draws the rain itself.
Keep the same painting: the same finely painted brush, the same soft detail in bark, leaves and earth. The clearing stays empty: no people, no tent, no bedrolls, no blankets, no baggage, no firewood pile, no lantern, no awning on poles, no text.
```

### camp_ploaie (referințe: 1. `camp.png`; 2. trepiedul cu acoperiș, decupat din `fundal_padure_ploaie_nano_1.png`)

```text
Edit image 1, this painted open field at night. Same place, same camera, same framing, ON A RAINY NIGHT. In the game this picture is laid exactly over image 1, so the tree, the low stone wall, the path, the hills, every stone, bramble and tuft of grass, the ring of stones, the wooden tripod with its crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move or remove anything.

WHAT CHANGES
1. The sky: the stars are gone, covered by low heavy dark blue-grey rain clouds, softly painted. A little mist lies on the far fields.
2. The ground is wet: the grass is darker and soaked, with a dull wet sheen; a few small shallow puddles lie flat between the tufts of grass, mostly in front of the fire and in the ruts of the path; the nearest ones give back the fire as small broken warm glints, the farther ones the cold blue-grey of the sky. Wet sheen on the wall and the stones.
3. The fire is weaker: low small flames, about half as high as now, well below the pot, a little smoke. Its warm light reaches only a short way around the ring; the rest of the field falls back into cold blue-grey dark. The whole picture is a little darker, cooler and less saturated.
4. Over the very top of the tripod a small square of grey-brown waxed canvas is tied like a little roof, exactly the one in image 2: the pole tips stick out above it, cord around its neck, its corners tied down with short cords to the crossbar lashings. It is SMALL: as wide as the crossbar, narrower than the distance between the tripod's feet, ending above the crossbar, so that the crossbar, the chain and the pot stay visible under it. No extra poles, no ropes to the ground.

Image 2 is only the model for the little canvas roof and for how low the fire burns; its forest must not appear.

VERY IMPORTANT: do NOT paint falling rain, no rain streaks, no drops in the air, no drips falling from the canvas, no splashes: the game draws the rain itself.
Keep the same painting as image 1: the same finely painted brush, the same soft detail in grass, bark and stone. The field stays empty: no people, no tent, no bedrolls, no blankets, no baggage, no firewood pile, no lantern, no awning on poles, no text.
```

### padure_stinsa_ploaie, 1 (referințe: 1. `padure_stinsa.png`; 2. `padure_ploaie.png`; 3. Actul 1, `Contrabandistul/contrabandist_zona_noapte.png`, doar pentru noroi)

```text
Edit image 1, this painted night forest. Same place, same camera, same framing, ON THE HARDEST NIGHT OF THE ROAD: it has rained for hours and there is no wood left, so there is NO FIRE. In the game this picture is laid exactly over image 1 and over image 2, so every tree, stone, fern, root, fallen leaf, the road, the ring of stones, the charred logs, the wooden tripod with its crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move, add or remove anything that is not listed below.

THE LIGHT is exactly the light of image 1: a cold, dim, blue-grey night, soft and even, as dark as image 1 and not darker; the clearing, the ring, the tripod and the pot can all be read clearly. No flame, no ember, no glow, nothing warm or orange anywhere.

WHAT CHANGES
1. EVERYTHING IS SOAKED. Image 2 is this same place in this same rain, an hour earlier, while a small fire still burnt: take from it where the water lies. The same small shallow puddles in the same places: in the two ruts of the road at the left, in the hollows of the clearing, and the broken wet streak that runs from the ring of stones down towards us. In image 2 they give back the fire; here they give back only the cold pale grey-blue of the cloudy sky, with dark edges and a few thin cold glints. The bare earth between them is dark, trodden, soaked mud with a dull cold wet sheen on its small ridges. The grass is darker and heavy with water, its blades bent down. A cold wet sheen on the tops of the stones, on the roots, on the ferns and on the fallen leaves.
2. THE FIRE PIT IS DEAD AND SOAKED: the charred logs are black, wet and shiny; the pale ash of image 1 is gone, washed into a small dark puddle of water and soot lying between the logs, inside the ring. One thin low thread of grey smoke still rises from the logs and fades out just under the little roof.
3. THE LITTLE ROOF: the small square of grey-brown waxed canvas tied over the very top of the tripod, exactly the one in image 2: same place, same size, same outline, same cords down to the crossbar. Here it is unlit, dark and wet, with a faint cold blue light on its upper folds. The crossbar, the chain and the pot stay visible under it.
4. THE SKY between the far trees is covered by low heavy grey cloud: a dull, dark slate blue instead of the clear blue of image 1, and low pale mist lies between the far trunks as in image 2. No stars.

Image 3 is only the model for how this painter paints soaked mud and a puddle at night with no fire near: dark earth, a thin cold blue reflection of the sky in only a part of the water, small sharp glints. Its shed, barrels and leaves must not appear.

VERY IMPORTANT: do NOT paint falling rain: no rain streaks, no drops in the air, no drips falling from the canvas, no splashes, no rings on the puddles: the game draws the rain itself.
Keep the same painting as image 1: the same finely painted brush, the same soft detail in bark, leaves and earth. The clearing stays empty: no people, no tent, no bedrolls, no blankets, no baggage, no firewood pile, no lantern, no awning on poles, no text.
```

### padure_stinsa_ploaie, 2 (referințe: 1. prima, răcită de unealtă (`baza_padurii`); 2. noroiul din aceeași imagine a Actului 1, decupat; masca: pământul poienii, drumul, interiorul vetrei). De aici s-a luat drumul

```text
Edit image 1 only inside the white area of the mask: the bare earth of the clearing, the bed of the road at the left, and the inside of the ring of stones. It is a painted forest camp on a rainy night, with no fire. The earth is still painted almost dry, like gravel, and there is still pale dry ash in the fire pit. It must look as it does after a whole day of heavy rain.

1. THE EARTH: the same ground, seen from the same low angle, with the same small ridges, the same stones and the same fallen leaves in the same places, but now it is deep, soaked, trodden, black-brown MUD, smooth and shiny, with a thin film of water lying over it. In all its shallow hollows lie flat, broken, long horizontal gleams of water that give back the cold pale grey-blue of the cloudy sky; between them the mud is almost black. The puddles that are already there stay in the same places and grow a little larger, with soft, irregular, dark muddy edges and a thin bright rim; a few new small ones lie near them. The broken wet streak that runs from the ring of stones down towards us becomes a shallow run of standing water. The two ruts of the road are full of water.
2. THE FIRE PIT, inside the ring of stones: rain has filled it. [...]

Keep the light of image 1: a cold, dim, blue-grey night, as dark as now; nothing warm, no fire, no ember, no glow. The tripod, the pot, the chain, the little roof, the stones of the ring, the grass, the ferns and the trees do not change and do not move.
Do NOT paint falling rain: no rain streaks, no drops in the air, no splashes, no rings on the water. No people, no footprints, no bedrolls, no baggage, no text. Keep the same finely painted brush as image 1.
```

### padure_stinsa_ploaie, 3 (poiana, de aproape: 1160×652 din colțul 430, 398, mărită; 2. noroiul Actului 1; 3. vatra de pe câmp, de care n-ar fi trebuit: i-a copiat pietrele). De aici s-a luat pământul

```text
Edit image 1. It is a close part of a painted picture: the clearing of a forest camp on a night of heavy rain, with no fire. In the game it is laid exactly over the same picture, so the tree roots, the grass, the ferns, the stones, the ring of stones, the logs, the three legs of the tripod with the crossbar, the chain, the pot, the bigger fallen leaves and every puddle stay exactly where they are, with the same outline and the same size. Same camera, same framing. Only two things change.

1. THE BARE EARTH of the clearing, between the grass on the left, on the right and at the back. Now it looks like dry gravel. Repaint it as DEEP WET MUD, as in image 2: smooth, heavy, trodden, black-brown mud with soft low ridges and shallow hollows, shining with water. A thin film of water lies in the hollows: many flat, thin, broken, horizontal gleams, faint and cold slate blue, close together, dimmer than the puddles; along the ridges run fine small cold glints. Between them the mud is nearly black. Fewer pebbles and fewer small dry leaves; those that remain are wet and pressed into the mud. The puddles that are already there keep their place, their size and their colour, with soft muddy edges.
2. THE INSIDE OF THE RING OF STONES. [...]

THE LIGHT stays that of image 1: a cold, dim, blue-grey night, exactly as dark as image 1; nothing warm anywhere. The grass, the roots, the stones and the trees keep their colours.
Do NOT paint falling rain: no rain streaks, no drops in the air, no splashes, no rings on the water. No people, no footprints, no text. The same finely painted brush as image 1.
```

### padure_stinsa_ploaie, 4 (vatra, de aproape: 480×270 din colțul 782, 405, mărită; 2. noroiul Actului 1)

```text
Edit image 1. It is a small part of a painted picture, enlarged (so it is a little soft: paint it sharp): the cold fire pit of a forest camp on a night of heavy rain. In the game it is laid exactly over the same picture with the fire burning, so the camera, the framing and every object stay exactly where they are, with the same outline and the same size: EACH stone of the ring (the same number of stones, each with the same shape in the same place), EACH log lying inside it, the three legs of the tripod, the crossbar, the chain, the pot with its handle, the puddles. Do not add, remove, move or reshape any stone or any log.

WHAT CHANGES, only wetness and colour:
1. INSIDE THE RING there is no more ash. The pale grey flakes between the logs and the thin pale stick lying on them are gone. In their place lies black rain water and wet black soot, flat and still, filling the gaps between the logs up to the stones, with two or three thin, short, cold blue-grey glints on it.
2. THE LOGS, the same ones, are charred black, soaked, with a thin cold wet shine along their upper edges.
3. THE STONES are wet: their pale inner sides become darker, cold grey-blue wet stone, with a small bright cold sheen on their tops. They must not look lit by a fire.
4. THE EARTH around the ring is no longer dry gravel but black-brown soaked mud, smooth and shiny, as in image 2: soft low ridges, thin flat broken gleams of water in the hollows, fine cold glints, only a few wet leaves pressed into it. At the foot of the stones, all around, lies a narrow edge of dark standing water.
5. One thin thread of grey smoke rises from the middle of the logs, curls round the pot and fades: fainter than now.

Image 2 is only the model for how this painter paints soaked mud and water at night with no fire near; its door, sack and crates must not appear.
THE LIGHT stays that of image 1: a cold, dim, blue-grey night, exactly as dark as image 1. No red, no orange, no ember, no flame, no glow.
Do NOT paint falling rain: no rain streaks, no drops in the air, no splashes, no rings on the water. No people, no text. The same finely painted brush as image 1.
```

### camp_stinsa_ploaie, 1 (referințe: 1. `camp_stinsa.png`; 2. `camp_ploaie.png`; 3. Actul 1, `Cimitirul/cimitir_zona_noapte.png`, decupat, doar pentru iarba udă)

```text
Edit image 1, this painted open field at night. Same place, same camera, same framing, ON THE HARDEST NIGHT OF THE ROAD: it has rained all day and there is no wood left, so there is NO FIRE. In the game this picture is laid exactly over image 1 and over image 2, so the big tree with its branches and leaves, the low stone wall, the hills, the far trees, the road, every stone, bramble and tuft of grass, the ring of stones, the charred logs, the wooden tripod with its crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move, add or remove anything that is not listed below.

THE LIGHT is exactly the light of image 1: a cold, dim, blue-grey night, soft and even, as dark as image 1 and not darker; the wall, the ring, the tripod and the pot can all be read clearly; the lowest third of the picture fades into the same near-black as in image 1. No flame, no ember, no glow, nothing warm or orange anywhere, also not in the leaves of the tree.

WHAT CHANGES
1. THE SKY: the stars are gone. The same low heavy rain clouds as in image 2, the same shapes in the same places, dull dark slate blue; a low pale mist on the far fields as in image 2.
2. EVERYTHING IS SOAKED. Image 2 is this same field in this same rain, an hour earlier, while a small fire still burnt: take from it where the water lies. The same shallow puddles in the same places between the tufts of grass: to the left of the ring, in front of it, to the right of it, and long ones in the two ruts of the road; here each is a little larger, and small flat gleams of standing water show between the blades around them. In image 2 the nearest ones give back the fire; here all give back only the cold pale grey-blue of the clouds, with dark edges, thin bright rims and a few small cold glints. The grass is dark, heavy with water and beaten down by the rain, its blades bent and stuck together, with a cold wet sheen along them. The earth around the ring and in the road is black, trodden, shiny mud. A cold wet sheen on the wall, on the bark, on the stones and on the bramble leaves.
3. THE FIRE PIT IS DEAD AND DROWNED: rain has filled it. Black still water with a grey skin of wet soot lies inside the ring around the charred logs; the logs are black, wet and shiny; no pale ash is left; two or three thin cold glints on the water. One thin low thread of grey smoke still rises from the topmost log and fades out under the little roof.
4. THE LITTLE ROOF: the small square of grey-brown waxed canvas tied over the very top of the tripod, exactly the one in image 2: same place, same size, same outline, same cords down to the crossbar. Here it is unlit, dark and wet, with a faint cold blue light on its upper folds. The crossbar, the chain and the pot stay visible under it.

Image 3 is only the model for how this painter paints wet grass and puddles at night with no fire near: dark grass with small cold glints, dark mud, a thin cold blue reflection of the sky in only a part of the water. Its fence, crosses and flowers must not appear.

VERY IMPORTANT: do NOT paint falling rain: no rain streaks, no drops in the air, no drips falling from the canvas, no splashes, no rings on the puddles: the game draws the rain itself.
Keep the same painting as image 1: the same finely painted brush, the same soft detail in grass, bark and stone. The field stays empty: no people, no tent, no bedrolls, no blankets, no baggage, no firewood pile, no lantern, no awning on poles, no text.
```

### camp_stinsa_ploaie, 2 (iarba, de aproape: 1280×720 din colțul 300, 360, mărită; 2. iarba udă din Actul 1)

```text
Edit image 1. It is a close part of a painted picture, enlarged (so it is a little soft: paint it sharp): the grass round the dead fire pit of a camp in an open field, on a night of heavy rain, with no fire. In the game it is laid exactly over the same picture with the fire burning, so the camera, the framing and every object stay exactly where they are, with the same outline and the same size: EACH stone of the ring (the same stones, the same shapes, the same places), EACH log inside it, the legs of the tripod, the crossbar, the chain, the pot, the stones in the grass, the tall tufts of grass, the bramble at the lower left, the road at the upper right, and EVERY puddle. Do not add, remove, move or reshape any object.

ONLY TWO THINGS CHANGE
1. THE PUDDLES. Now they look like pale flat patches, almost like snow. They must be clearly WATER, as in image 2: still, dark, clear water lying low between the tufts. Most of each puddle is dark and mirrors the dark grass around it; only in a part of it lies a cold slate-blue reflection of the cloudy night sky, not brighter than the sky; along part of its edge runs a thin broken bright rim, with a few tiny cold glints. Single blades of grass stand out of the water. The same puddles in the same places, each a little larger and longer, lying flat. In the low places between them, small dark gleams of standing water show among the blades.
2. THE GRASS IS SOAKED. After a whole day of rain the short grass is dark, heavy and beaten down, its blades bent and stuck together in wet strands, with a thin cold wet sheen along some of them. The tall tufts stay in their places but droop. Around the ring of stones and between the tripod's feet the grass is trodden into black, shiny, soaked mud, with thin flat broken gleams of water in its hollows and a narrow edge of dark water at the foot of the stones. Inside the ring the logs lie in black water and wet soot, black and shiny.

Image 2 is only the model for how this painter paints puddles, mud and wet grass at night with no fire near; its fence, its mound, its flowers and its stones must not appear.
THE LIGHT stays that of image 1: a cold, dim, blue-grey night, exactly as dark as image 1; the lower part fades into the same near-black. The thread of smoke stays thin and faint. No red, no orange, no ember, no flame, no glow.
Do NOT paint falling rain: no rain streaks, no drops in the air, no splashes, no rings on the water. No snow, no frost, no flowers, no people, no text. The same finely painted brush as image 1.
```
