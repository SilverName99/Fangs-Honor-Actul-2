# Scorburarul și Lupul de ceață: imaginile

> **Lupul de ceață s-a schimbat** (ales de autor, 25 decembrie 2026): imaginile, mărimile și numerele lui de acum sunt în `README_lup.md`. Ce scrie mai jos despre el e despre cel vechi, din `poze/vechi_lup/`.

Făcute în noaptea de 24 decembrie 2026, după ideile alese de autor. Creditele: `_teste/revizie/implementare/credite_fiare_A.md`.

- `generate/`: originalele, neatinse. `poze/`: cele gata de joc. `planse/`: de văzut (`a_fiarele.jpg`, `a_pe_camp.jpg`, `Scorburar_prima.jpg`, `LupCeata_prima.jpg`).
- `unelte_A/`: codul cu care au fost curățate. Căile din el duc în folderul temporar al sesiunii; trebuie schimbate dacă se rulează din nou.

## Mărimea pe câmp (propusă de Claude)

| Fiara | Înălțime | PPU pentru `_Idle.png` |
|---|---|---|
| Lupul de ceață | 4,23 unități (cu 8% peste lupul cenușiu, 3,92) | 266 |
| Scorburarul | 4,7 unități (pieptul lui Vale) | 251 |

Scorburarul e de 1,6 ori mai lung decât înalt, nu de 2 ori: așa a ieșit desenul, iar lungit ar părea turtit.

## Înălțimile pentru lovituri.txt

Față de `_Stat` = 1. Potrivite după cap (ochi, bot, ureche) măsurat pe imagini, apoi verificate cu ochiul pe `a_fiarele.jpg`.

| Imaginea | Scorburar | LupCeata |
|---|---|---|
| prima faptă | Scorburar_Laba 1.16 | LupCeata_Muscatura 0.88 |
| a doua faptă | Scorburar_Bustean 0.81 | LupCeata_Ceata 0.96 |
| Lovit | 1.11 | 1.21 |
| Ferit | 0.60 | 1.13 |
| Cazut | 0.83 | 0.65 |

## Curățarea

- Fundalul aproape invizibil și firimiturile scoase, tăiate cu 4 px gol în jur (`_Idle`: 12 px).
- Pozele aduse la lumina și culoarea desenului în picioare.
- Lupul de ceață: ceața e transparență adevărată. Era prea albă la desenul în picioare; a fost făcută cenușie și mai subțire spre capete. Irișii, decolorați spre alb. La „Căzut” marginile sunt tari, fără ceață.
- La importul lupului de ceață nu se rulează `curata_desen.py` sau `crop_alpha.py --threshold 30`: ar tăia ceața.
- Pentru oase: ceața de pe spate, burtă și coadă merge cu bucata de care ține.

## Runda a doua (după critic, numai din cod, fără credite)

- Lupul de ceață, toate imaginile: contrast ca la lupul cenușiu (nas, gură și gheare aproape negre, blana luminată mai deschisă), jumătatea dreaptă a statului mai întunecată, irișii aproape albi. Ceața a rămas cum era.
- Labele, picioarele, botul și urechile lui au acum marginea de circa 2-3 px, în loc de 5-7. Ceața de pe spate, burtă, coadă și glezne și picioarele din spate la „Mușcătura” sunt neatinse.
- `Scorburar_Cazut` e refăcut din două desene: capul, burta și labele din `Scorburar_poze_gen.png` (celula 5: culcat pe o parte, gura căscată, labele moi), iar scoarța ruptă de pe spate din `Scorburar_poze_gen2.png`. Pe jos sunt bucăți de scoarță din aceleași desene. Înălțimea lui s-a schimbat: 0.83.
- Codul: `unelte_A/lup2.py`, `scorb2.py`, `scorb3.py`, `scrie.py`. Pornesc de la imaginile rundei întâi (cele pe care le dă `final.py`), deci nu se rulează de două ori peste cele gata.

## Rețetele

Modelul: gpt_image_2_6, calitate „high”, fundal transparent. „Planșa de stil”: lup_idle, mistret_idle, lup_atac_intreg și „Lup apara” din Actul 1, pe un fond gri. „Schița pozelor”: siluete gri în 6 celule, din pozele lupului și ale mistrețului.

### Scorburar_Idle_gen1.png (2048x1360)

Referințe: planșa de stil. Păstrat din prima.

```
Image 1 shows how one painter paints the wild animals of a story: a real grey wolf and a real boar, painterly semi-realistic illustration, every tuft and scar painted with care, crisp detail, muted earth colours, warm light from the left, the right side darker. Paint ONE NEW animal in exactly that hand, that finish and that light.

The animal: a shy forest beast as big as a bear that lives in hollow trees. It is built like a wolverine crossed with an old badger: low, very broad and heavy, massive shoulders, a long back that slopes to a lower rump, short strong bowed legs with broad paws, a short thick shaggy tail, a wide flat head with a broad wet black nose, a blunt muzzle, small amber animal eyes set deep under the brow, short round ears like two knots of wood. Its one strange trait: over its back, shoulders, neck, brow and the outside of the upper legs its coat has grown into BARK: long overlapping grey-brown plates running along the body like the bark of a very old oak, with deep dark furrows, the edges of the plates lifted a little; dull green moss in the furrows, four or five small shelf mushrooms on the shoulder and flank, a few wet brown and ochre autumn leaves stuck between the plates. Everywhere else, in the seams between plates, on the cheeks, throat, belly, inside and lower part of the legs and the tail, coarse dark brown animal fur that grows out from under the bark. Claws long, dull and crooked like broken roots. It is a living, breathing, warm animal, wary and heavy, not a plant and not a monster: believable bones, muscles and weight.

Pose: standing on all four legs like the wolf and the boar in image 1, facing LEFT, seen from the side and turned slightly toward us, head carried low and forward below the shoulders, mouth closed, watching us from under its brow. All four legs apart and clearly readable, with empty space between them, all four paws on the same level ground, the head clear of the front legs, the tail clear of the hind leg.

The whole animal inside the picture with empty space on all sides, nothing cut off. Transparent background, nothing else in the picture: no ground, no shadow on the ground, no grass, no text. No horns, no spikes, no branches growing out of it, nothing glowing, no snarl.
```

### LupCeata_Idle_gen1.png (2048x1360)

Referințe: planșa de stil. Respins: urechi de șacal, picioare prea subțiri.

```
Image 1 shows how one painter paints the wild animals of a story: a real grey wolf and a real boar, painterly semi-realistic illustration, every tuft and scar painted with care, crisp detail, muted colours, soft warm light from the left, the right side darker. Paint ONE NEW animal in exactly that hand, that finish and that light: the FOG WOLF, a different kind of wolf from the grey one in image 1, not the same wolf.

The animal: taller and leaner than the grey wolf, with noticeably longer thin legs, a longer narrow muzzle, a deep narrow chest and a tucked-up belly, almost like a very old borzoi crossed with a wolf, long upright ears. Its colour is wet ash and dark slate: cool blue-grey along the back, head and mane, paler ash on the cheeks, chest and legs, no brown and no tan. Its eyes are pale, almost white, with small dark pupils; they do not glow. Its one strange trait: its long coat ENDS IN FOG. On the head, neck, chest, shoulder and lower legs the fur is crisp and real; along the top of the back, under the belly, on the back of the thighs, at the hocks and over the whole outer half of the long tail the hair grows long and thin and turns into soft trailing wisps that hang in the still air, drift a little to the right and fade to nothing: truly see-through, thinner and thinner until they are gone, strands of hair becoming mist. The wisps are the same ash grey as the coat, never white glowing smoke, never a cloud painted behind it.

Pose: standing perfectly still on all four legs, seen in LEFT profile, its head level with its shoulders and stretched a little forward, the face turned very slightly so that it looks at us, mouth closed, calm, quiet and patient, ears up. All four long legs apart and clearly readable with empty space between them, all paws on the same level ground, the tail hanging free of the hind leg.

The whole animal inside the picture with empty space on all sides, nothing cut off, not even the wisps. Transparent background, nothing else in the picture: no ground, no shadow on the ground, no text, no light effects, no snarl, no teeth.
```

### LupCeata_Idle_gen2.png (2048x1360)

Referințe: 1. LupCeata_Idle_gen1; 2. planșa de stil. Păstrat.

```
Image 1 is a first study of the FOG WOLF, an animal of a story. Image 2 shows the wolves and boar of the same story: the painter's hand to match. Repaint the fog wolf of image 1 with the same colours, the same light from the left, the same calm standing pose in left profile and the same transparent background, but CORRECT ITS BODY so that anyone knows at a glance it is a wild WOLF and not a hound, a jackal or a deer:
- the ears are a wolf's ears: short, triangular, furry, less than half as long as in image 1;
- the skull is a wolf's: broad forehead, strong cheeks with a thick ruff, a long but strong straight muzzle with a dark nose, a hard quiet look; pale almost white irises with small dark pupils, not glowing;
- the head is carried LOW, stretched forward, the top of the head level with the shoulder blades, like a hunting wolf that has stopped to listen; it looks at us from the corner of its eyes, mouth closed;
- the chest is deep and strong, the neck thick under the mane, the shoulders muscular; the legs are long and lean but strong, with a wolf's thick forearms, big wide paws and dark claws, a little shorter than in image 1; he is still taller and leaner than the grey wolves in image 2;
- the coat is wet ash and dark slate grey, cool, darker on the back, no brown.
The coat ENDS IN FOG, more than in image 1: along the whole back, under the belly, on the back of the thighs, around the hocks and over the outer two thirds of the tail the fur does not end in curls of hair; it loosens into soft, low, misty wisps, like ground mist tearing off a wet field, widening and thinning until they are gone, trailing slowly to the right. They are truly see-through, ash grey like the coat, soft at the edges, with a few hairs still visible inside. The head, neck, chest, shoulder, forelegs and all four paws stay crisp and solid.
All four legs apart and clearly readable, all paws on the same level ground, the tail hanging free of the hind leg. Crisp painterly semi-realistic fur detail as in image 2.
The whole animal inside the picture with empty space on all sides, nothing cut off, not even the wisps. Transparent background, nothing else: no ground, no shadow, no text, no light effects, no snarl, no teeth.
```

### Scorburar_poze_gen.png (3840x2160)

Referințe: 1. Scorburar_Idle_gen1; 2. schița pozelor; 3. planșa de stil. Respins: scoarța ieșise solzi, bușteanul semăna cu un arici. În runda a doua, corpul din celula 5 a fost folosit la „Căzut”.

```
Image 1 is the animal: the SCORBURAR, a living forest beast as big as a bear, built like a wolverine crossed with a badger, whose coat on the back, shoulders, brow and outer upper legs has grown into grey-brown oak BARK plates with moss, a few small mushrooms and wet autumn leaves; dark brown coarse fur everywhere else, pale cream muzzle and cheek stripe, black wet nose, small amber eyes, round ears, short bushy tail, dull root-like claws. Image 3 shows other animals by the same painter.

Paint SIX pictures of this SAME ONE animal on one sheet, in a grid of 3 columns and 2 rows, one pose in each cell, placed as the rough grey shapes of image 2 show (the shapes only tell position, size and direction; do not copy the boar, the grey, the frames or the numbers). In every cell it is exactly the animal of image 1: same head and face markings, same plates, same fur, same claws, same size of the head, same crisp painterly semi-realistic finish and warm light from the LEFT with the right side darker.

Cell 1 (top left), THE PAW: half reared on its hind legs, body leaning to the left, its near foreleg swung high and coming down to the left in a heavy blow, the broad paw open with the long root claws spread, the other foreleg just lifted; mouth a little open with a low growl, eyes fixed on the left.
Cell 2 (top middle), THE STUMP: curled up tight into a round heap, head, legs, claws and tail all tucked under, the bark plates closed over it like shingles with the moss on top, so that at first sight it is an old mossy tree stump in the forest and at the second look, low on the left side in a dark gap under the brow plate, one small amber eye watches and the tip of the black nose shows. No legs sticking out.
Cell 3 (top right), STRUCK: just hit from the left, thrown back toward the right, forequarters lifted off the ground, head jerked up and back, mouth open in pain, eyes squeezed, a few chips of bark flying off the shoulder close to the body.
Cell 4 (bottom left), DODGING: dropped flat on its belly, facing left, legs spread and folded beside it, head pressed down between the forepaws, ears flat, eyes up and wary, the bark back turned to the blow like a shield. Long and very low.
Cell 5 (bottom middle), FALLEN: lying dead still on its side, head to the left on the ground, eyes closed, mouth slightly open, legs limp toward us, some of the bark plates cracked and broken with dark fur showing between; a little dark blood at most, no gore.
Cell 6 (bottom right), THE STUMP again, a second version of cell 2 seen slightly more from the front: even rounder and more like a stump of an old oak, the amber eye and the nose just visible low in the middle.

Each picture stays wholly inside its own cell with a wide empty margin, nothing touching the neighbours, nothing cut off: every claw, ear and tail complete. Transparent background everywhere: no ground, no shadow on the ground, no grass, no frames, no lines, no numbers, no text. No horns, no spikes, no branches, nothing glowing.
```

### LupCeata_poze_gen.png (3840x2160)

Referințe: 1. LupCeata_Idle_gen2; 2. schița pozelor; 3. planșa de stil. Păstrate celulele 1–5; a 6-a e o variantă de rezervă pentru „Se pierde în ceață”.

```
Image 1 is the animal: the FOG WOLF, a tall lean wild wolf with a long strong muzzle, a coat of wet ash and dark slate grey, pale almost white irises with small dark pupils, whose long coat ENDS IN FOG: along the back, belly, thighs and tail the fur loosens into soft see-through ash-grey wisps that thin until they are gone. Image 3 shows other animals by the same painter.

Paint SIX pictures of this SAME ONE wolf on one sheet, in a grid of 3 columns and 2 rows, one pose in each cell, placed as the rough grey wolves of image 2 show (they only tell position, size and direction of the body; do not copy that other wolf, its colours, the grey ground, the frames or the numbers). In every cell it is exactly the wolf of image 1: same head and markings, same ash and slate colours without any brown, same pale eyes, same long legs and wide paws, same size of the head, same crisp painterly semi-realistic finish and soft warm light from the LEFT with the right side darker. The mist is truly transparent, ash grey, soft, never white, never glowing, never a cloud painted behind him.

Cell 1 (top left), THE BITE: a long low leap to the LEFT, forelegs stretched forward, jaws open to bite, teeth real and few, ears back, eyes cold; head, neck, shoulders and forelegs crisp and solid; from the ribs back his body is still coming out of the fog: the hindquarters, hind legs and tail are thin see-through wisps trailing to the right.
Cell 2 (top middle), LOST IN THE FOG: he turns away toward the right and looks back at us over his shoulder, calm, mouth closed; more than half of him is already gone: only the eyes, the face, the muzzle and one foreleg are clear, the neck and chest are thinning, and the back, belly, hind legs and tail are only faint see-through streaks of mist in the shape of a wolf.
Cell 3 (top right), STRUCK: just hit from the left, thrown back toward the right on his hind legs, forepaws off the ground, head thrown back, jaws open in pain, eyes squeezed shut, mist torn off his back.
Cell 4 (bottom left), DODGING: facing LEFT, all four feet on the ground, his body bent sharply aside and back like a bow, weight on the hind legs, chest and head pulled low and away from a blow, mouth closed, ears flat, eyes on the attacker at the left; where his shoulder and neck were a moment ago, at the left above him, only torn wisps of mist fly.
Cell 5 (bottom middle), FALLEN: lying dead on his side, eyes closed, muzzle on the ground, legs limp; the coat is wet, flat and plain, with ordinary short wet fur edges: NO fog and NO wisps at all in this picture; no gore.
Cell 6 (bottom right), a second version of cell 2, even further gone: the face with the two pale eyes, the muzzle and one foreleg remain, everything else is a few long faint streaks of mist.

Each picture stays wholly inside its own cell with a wide empty margin, nothing touching the neighbours, nothing cut off, not even the wisps: every paw, ear and tail complete. Transparent background everywhere: no ground, no shadow on the ground, no frames, no lines, no numbers, no text.
```

### Scorburar_poze_gen2.png (3840x2160)

Referințe: doar Scorburar_Idle_gen1. Păstrate: Laba, Ferit și scoarța din Căzut.

```
Image 1 is a finished painting of one animal, the SCORBURAR. Paint SIX more pictures of this SAME ONE animal on one sheet, in an even grid of 3 columns and 2 rows, one pose in each cell, by the same painter: if a picture is put beside image 1 nobody may doubt it is the same animal on the same day.

What must stay exactly as in image 1:
- THE BARK. It is real old OAK BARK: long, irregular, ragged grey-brown strips and slabs, two to five times longer than wide, running lengthwise from the brow over the neck, shoulders and back to the rump, cracked and fibrous, with deep dark furrows and dull green moss between them, their ends split like torn wood. They are NOT scales, NOT shingles, NOT leaves, not rounded, not all alike, with no saw-toothed or scalloped edges, never like a pangolin, a pine cone or a hedgehog.
- the wide flat badger-wolverine head with bark over the brow, cream muzzle and cheek stripe, dark mask round the small amber eyes, broad wet black nose, white whiskers, short round ears; the coarse shaggy dark brown fur on cheeks, throat, belly and legs with ragged tufts; broad heavy body, short thick legs, thick shaggy tail, dull grey root-like claws; four or five small brown mushrooms, a few wet autumn leaves; the same muted colours, the same warm light from the LEFT with the right side in shadow, the same crisp fur detail. The head has the same size in all six pictures.

Cell 1 (top left), THE PAW: a heavy animal's swipe, not a man's: it is half reared, seen from the side, facing LEFT, the long back rising diagonally from the low rump at the right to the high shoulders at the left, both hind feet planted, the far foreleg still braced on the ground, the near foreleg raised high and coming down toward the left, broad paw open with the root claws spread, head low between the shoulders, mouth open in a growl.
Cell 2 (top middle), THE STUMP: the animal has curled up and tucked everything under so that at first sight this is the STUMP OF A FALLEN OAK: a squat broad trunk shape, wider at the base than at the top, with a broken uneven top, the long bark strips standing UPRIGHT side by side round it from the ground to the rim, thick moss and mushrooms on top, wet leaves stuck to it, the claws at the base looking like short roots. Only at the second look: low on the left, in a dark crack between two strips of bark, one small amber eye and the edge of a wet black nose. No face, no ears, no legs visible.
Cell 3 (top right), STRUCK: hit from the left, it is knocked back toward the right: standing heavily on its hind legs and staggering, forepaws lifted off the ground, the big head wrenched up and to the right, eyes squeezed shut, mouth open in a bellow of pain, one strip of bark on the shoulder split and two or three splinters flying close to it.
Cell 4 (bottom left), DODGING: dropped flat on its belly, facing LEFT, chin on the ground between the forepaws, ears pressed back, eyes looking up, all legs folded out flat, the long bark back humped like a fallen log over it. Long and very low.
Cell 5 (bottom middle), FALLEN: dead on its side, head at the left with the cheek on the ground, eyes closed, all four legs limp toward us, several bark strips on the flank snapped across and hanging, dark fur between them; no blood.
Cell 6 (bottom right), THE STUMP, a second version of cell 2: a little taller, even more like a real rotten oak stump, the eye and nose hidden deeper in the crack.

Each picture stays wholly inside its own cell with a wide empty margin, nothing touching the neighbours, nothing cut off: every claw, ear and tail complete. Transparent background everywhere: no ground, no shadow on the ground, no grass, no frames, no numbers, no text. No horns, no spikes, no branches, nothing glowing.
```

### Scorburar_Bustean_gen3.png (2048x1360)

Referințe: doar Scorburar_Idle_gen1. Păstrat.

```
Image 1 is a finished painting of one animal, the SCORBURAR. Paint the SAME animal, by the same painter, same warm light from the LEFT, same muted colours, same crisp detail, in another pose: it has CURLED UP and passes for an old mossy stump.

The animal lies curled tight on itself on its belly, a big hunched living mound, a little wider than tall, highest left of the middle, back arched, head pulled in and tucked under the shoulder at the lower left, legs and tail drawn in beneath it. Over it the long ragged oak BARK strips of its back, exactly those of image 1 (long irregular grey-brown slabs, cracked and fibrous, two to five times longer than wide, split torn ends, never scales, never leaves, no saw-toothed edges), hang down from the ridge of the back to the ground on all sides, close together and nearly upright, so the outline is that of a broken, rounded, rotten oak stump: uneven ragged crown of upright bark ends on top, wider at the base. Thick dull green moss lies over the crown and runs down the furrows, four or five small brown mushrooms, a few wet brown and ochre autumn leaves. Between the lower ends of the bark a fringe of coarse dark brown fur touches the ground.

At first sight: a mossy stump. At the second look: low at the left, in a deep dark gap under one lifted slab of bark, ONE small amber eye watching us, with a little dark fur around it and the wet black tip of the nose below it; and beside it the ends of the claws of ONE tucked paw, like short roots. No other claws, no other paws, no ears, no whole face, no hollow or opening on top, no cut wood, no rings.

The whole mound inside the picture with empty space on all sides, nothing cut off. Transparent background, nothing else: no ground, no shadow on the ground, no grass, no text, no branches, no spikes, nothing glowing.
```

### Scorburar_Lovit_gen3.png (2048x1360)

Referințe: doar Scorburar_Idle_gen1. Păstrat.

```
Image 1 is a finished painting of one animal, the SCORBURAR. Paint the SAME animal, by the same painter, same warm light from the LEFT with the right side darker, same muted colours, same crisp detail, in another pose: it has JUST BEEN STRUCK from the left.

It is a heavy four-legged beast, seen from the side, its body pointing LEFT, never upright like a man: the blow on its left shoulder has shoved it back toward the right; the hindquarters have sunk down onto bent hind legs at the right, both hind paws skidding on the ground; the chest is thrown up a little, one forepaw lifted and curled in against the chest, the other forepaw still scraping the ground at the left with its claws; the thick neck twisted, the big flat head wrenched up and turned away to the right, eyes squeezed shut, ears pressed back, mouth open in a bellow of pain with a few real teeth; the back is hunched, tail low. On the struck shoulder one slab of bark is cracked across and three or four splinters of bark fly close beside it.

Everything of the animal as in image 1: the long irregular ragged grey-brown slabs of old oak BARK running from the brow over the neck, shoulders and back to the rump, cracked and fibrous, with deep furrows, dull green moss, small brown mushrooms and a few wet autumn leaves (never scales, never leaf-shaped, no saw-toothed edges); cream muzzle and cheek stripe, dark mask, broad wet black nose, round ears; coarse shaggy dark brown fur; short thick legs, dull root-like claws, thick shaggy tail. Same proportions, head as big as in image 1.

The whole animal inside the picture with empty space on all sides, nothing cut off. Transparent background, nothing else: no ground, no shadow on the ground, no blood, no text, no spikes, nothing glowing.
```
