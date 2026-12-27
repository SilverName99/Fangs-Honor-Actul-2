# Sălămâzdra și Pietrosul: imaginile

Făcute pe 24 decembrie 2026, după ideile alese de autor. Imaginile stau doar pe PC. Planșele: `planse/Salamazdra_prima.jpg`, `planse/Pietros_prima.jpg`, `planse/b_fiarele.jpg`, `planse/b_pe_camp.jpg`.

## Mărimea pe câmp (propusă de Claude)

| Fiara | desenul | înălțimea | lungimea | PPU pentru `_Idle` |
|---|---|---|---|---|
| Sălămâzdra | 1970×946 | 3,82 unități (capul la șoldul lui Vale) | 8,0 (lupul: 5,6) | 245,6 |
| Pietrosul | 1913×1275 | 5,4 unități (cocoașa la umărul lui Vale) | 8,1 | 234,6 |

## Înălțimea imaginilor, pentru `lovituri.txt` (față de el pe câmp, potrivită după cap)

| Fiara | Stat | fapta 1 | fapta 2 | Lovit | Ferit | Cazut |
|---|---|---|---|---|---|---|
| Sălămâzdra | 1 | Scuipat 1,08 | Coada 1,15 (desenul nou; cel vechi, 1,33) | 1,38 | 0,92 | 0,85 |
| Pietrosul | 1 | Izbitura 0,92 | Ridicat 1,50 | 1,06 | 1,00 | 0,80 |

- Unde capul e mai aproape sau mai departe de noi decât trupul (Coada, Izbitura, Ridicat, Lovit și Ferit ale Pietrosului), numărul stă între cap și trup.
- `Salamazdra_Scuipat`: stânga imaginii (19%) e doar jetul; capul începe la 0,19 din lățime.
- `Pietros_Ridicat` pe câmp, cu labele din spate unde sunt când stă: la înălțimea 1,50 marginea din stânga a imaginii vine la 1,5 unități (0,19 din lățimea statului) în dreapta marginii din stânga a statului.
- Pe câmp, cât stă ridicat, e `poze/Pietros_Ridicat_camp.png`: același desen, fără pietricelele care îi zboară de sub labe (ar atârna în aer o rundă întreagă). Îl face `pe_camp.py`; la lovitură rămâne desenul cu ele.
- `_Stat` e același desen cu `_Idle`. `_Fata`: 260×260, ca a mistrețului.

## Pentru oase

- Sălămâzdra: cele patru labe, capul și coada nu se acoperă între ele; laba din spate dinspre fundal iese doar de la gleznă în jos de sub burtă. Firele de salivă de sub falcă merg cu capul.
- Pietrosul: capul acoperă puțin piciorul din față dinspre fundal; plăcile de pe umăr merg cu pieptul, cele mici cu spatele.

## Finisarea

Din `unelte_B/`: `idle.py`, `poze.py`, `fata.py`, `planse.py` (toate folosesc `fin.py`; scriu în `poze/` și `planse/`). Taie bucata din foaie, curăță alfa și marginea, scoate textura de pânză, apoi potrivește tonul: galbenul Sălămâzdrei stins spre ocru, Pietrosul mai închis și mai puțin portocaliu, dreapta puțin mai întunecată. Măsurate lângă mistreț (luminozitate 0,25, contrast 0,14, saturație 0,56): Sălămâzdra 0,25 / 0,14 / 0,43, Pietrosul 0,29 / 0,14 / 0,54.

Runda a doua, doar din cod (`petice.py`, chemat din `poze.py`; fără generări):

- `Pietros_Ridicat`: grăunțele albe de pe laba din față dinspre fundal sunt acoperite cu blană luată de pe brațul celălalt, cu margine topită și fără chenar. Restul imaginii e neschimbat.
- `Pietros_Cazut`: tivul împletit din jurul celor două goluri e acum o cută ruptă de piele, întreruptă de bucățele de gresie luate de pe marginea spartă din `Pietros_Lovit` (care trebuie făcut înainte). Mărimea și conturul imaginilor sunt aceleași, deci și numerele de înălțime.

## Rețetele

Toate: GPT Image 2.6, calitate high, fundal transparent.

### 1. `generate/B_salamazdra_stat_1.png` (2048x1200)

păstrat, din prima: `Salamazdra_Idle`.

Referințele, în ordine: 1. lupul (Surse/Lup/lup_idle.png, pe gri); 2. mistrețul (Surse/Mistret/mistret_idle.png, pe gri); 3. tigrul Ember (Actul 1, „Ember pe jos.png”, pe gri).

> Images 1, 2 and 3 (a grey wolf, a wild boar, a tiger lying down) are animals from one hand-painted story game. Paint a NEW animal of the same game, by exactly the same painter: the same semi-realistic painted rendering, the same crisp fine detail on every surface, the same believable anatomy, the same muted earth colours, the same warm light from the viewer's left with the right side darker. Use the images only for the painting style, not for the animal.
>
> THE ANIMAL: a giant fire salamander as big as a calf, a real wild amphibian that lives in mountain streams, with the heavy low build of a crocodile. Long low barrel body, broad flat head, very wide closed mouth with a rounded blunt snout, soft loose folded throat skin, four short strong splayed legs with blunt soft rounded fingers and no claws, a thick tapering tail as long as the body. The skin is smooth, wet, black, with soft glossy highlights and faint costal grooves along the flank, and a few large irregular blotches of dull muted ochre yellow that turn to rust at their edges, never bright. Small beads of water on the back, a few thin threads of clear slime at the jaw, a few bits of wet reed and autumn leaf stuck to the belly and legs. Her only strange trait: a dense row of swollen venom glands, like a collar of wet dark pebbles, that begins behind the eye and runs down the side of the neck to the shoulder. Small dark gold eyes with a round pupil. She is an animal: wary, hungry, not evil. No teeth showing, no horns, no spikes, no crest, no gills, nothing glowing.
>
> POSE: standing calmly on the watch, seen from the side and slightly from the front, facing LEFT. The front legs push the chest up, the neck and head raised high to the left, the belly low at the back, all four feet flat on an unseen level floor, each of the four legs clearly visible and separated from the others, the tail behind on the right lying in a soft open S, its tip free. The tail, legs and head do not cover each other.
>
> FRAMING: the whole animal from snout to tail tip inside the frame, nothing cut off, a little empty space all around. Transparent background, nothing else: no ground, no puddle, no shadow on the ground, no text.

### 2. `generate/B_pietros_stat_1.png` (2048x1360)

păstrat, din prima: `Pietros_Idle`.

Referințele, în ordine: 1. lupul (Surse/Lup/lup_idle.png, pe gri); 2. mistrețul (Surse/Mistret/mistret_idle.png, pe gri); 3. tigrul Ember (Actul 1, „Ember pe jos.png”, pe gri).

> Images 1, 2 and 3 (a grey wolf, a wild boar, a tiger lying down) are animals from one hand-painted story game. Paint a NEW animal of the same game, by exactly the same painter: the same semi-realistic painted rendering, the same crisp fine detail on every surface, the same believable anatomy, the same muted earth colours, the same warm light from the viewer's left with the right side darker. Use the images only for the painting style, not for the animal; it must not look like the boar of image 2.
>
> THE ANIMAL: a heavy grazing beast of a dry red steppe, a real wild animal with the build of a rhinoceros and a little of a wild boar: a great barrel of a body on short thick pillar legs with broad blunt three-toed feet, a high muscular shoulder hump that is the highest point of the outline, the back sloping down to lower hips, a long wedge of a head carried low on a thick neck, a broad square grazing muzzle with soft lips and wide nostrils, small rounded ears, small dark tired eyes, a short thin tail with a dusty tuft. Short, dusty, red-brown hair, thin enough to show the wrinkles of the thick hide. No horn, no tusks, no teeth showing. His only strange trait: STONE HAS GROWN IN HIS SKIN. Thick chipped plates of rust-red sandstone, finely layered in bands like the rocks of a gorge, sit in the hide like teeth in the gum, with the skin folded round their edges: one broad flat scarred plate over the brow (this is what he rams with), big overlapping plates over the shoulder hump, and a row of smaller ones along the spine to the hips. The plates have worn rounded edges, chips, old scratches and pale dust in the cracks; they are flat slabs lying on the body, never spikes. The flanks, belly and legs are bare hide. He is an animal: heavy, near-sighted, stubborn, without malice. Nothing glowing, no moss, no crystals.
>
> POSE: standing, four legs planted wide, seen from the side and slightly from the front, facing LEFT, the head low to the left in front of the chest, all four feet flat on an unseen level floor, each of the four legs clearly visible and separated from the others with a gap between them. The head does not cover the front legs more than a little.
>
> FRAMING: the whole animal from muzzle to tail inside the frame, nothing cut off, a little empty space all around. Transparent background, nothing else: no ground, no shadow on the ground, no dust cloud, no text.

### 3. `generate/B_salamazdra_foaie_1.png` (3840x2160)

păstrat doar „lovită” (jos-stânga). Scuipatul avea un jet ca un băț, coada arunca doar bulgări, iar la „se ferește” două labe stăteau ridicate pe spate.

Referințele, în ordine: 1. B_salamazdra_stat_1.png; 2. schița de așezare a Sălămâzdrei (unelte_B/lay.py); 3. lupul (Surse/Lup/lup_idle.png, pe gri).

> Image 1 is the animal: a giant fire salamander from a hand-painted story game. Image 2 is a rough layout with four poses, only for placing and gesture, never for shape or colour. Image 3 is a wolf painted by the same painter, only for how crisp and lively the painting is.
>
> Paint a sheet of FOUR separate poses of exactly the animal of image 1, in a 2 by 2 grid, one in each quarter, at the same scale: the same broad flat head and rounded blunt snout, the same folded throat, the same collar of dark pebble-like glands behind the eye and down the neck, the same smooth wet black skin with ochre-yellow blotches edged with rust, blotches on the same places, the same blunt fingers without claws, the same thick tail, the same dark gold eye with a round pupil, the same painting and the same warm light from the viewer's left. Correct salamander anatomy: four legs, one tail. The blotches are dull muted ochre, never bright orange. She has no big fangs: inside the mouth only a wide pink-grey wet mouth, a broad tongue and a row of very small teeth.
>
> TOP LEFT, spitting venom: standing side view facing LEFT, front legs braced, the neck stretched far forward to the left, the mouth wide open, the collar glands swollen and tight, a thin jet of milky pale-yellow venom shooting from the mouth straight to the left and breaking into drops. The venom is a cloudy liquid, it does not glow.
>
> TOP RIGHT, tail sweep: she has whirled round on her feet, her body on the right half turned away from us to the right, the heavy tail lashing low across to the LEFT in front, thick at the root and reaching far left, throwing up a fan of muddy water drops and clods; her head bends back over her shoulder to look LEFT at the one she strikes, mouth closed.
>
> BOTTOM LEFT, just struck: hit from the left, she is thrown back to the right, chest and forelegs lifted off the ground, one foreleg pulled in, the head flung up, mouth open in pain, eye squeezed half shut, the body bent, the hind feet slipping, the tail kicked up; a few drops of water and slime fly off her skin. No blood.
>
> BOTTOM RIGHT, dodging: she drops flat on her belly and slides aside on her own slime, facing LEFT, body pressed low and long, chin on the ground, legs flung out loosely to the sides, tail trailing up behind, wary eye looking up to the left, a wet film and short streaks of clear slime along her belly only.
>
> Each pose is complete, nothing cut off, nothing touching the edge of its quarter, with clear empty space between the four. Transparent background, nothing else: no ground, no shadow on the ground, no puddle, no frames, no text.

### 4. `generate/B_pietros_foaie_1.png` (3840x2160)

păstrat doar „ridicat” (sus-dreapta). Izbitura și „lovit” erau moi, „se ferește” semăna cu statul și avea o pată albă.

Referințele, în ordine: 1. B_pietros_stat_1.png; 2. schița de așezare a Pietrosului (lay.py); 3. mistrețul (Surse/Mistret/mistret_idle.png, pe gri).

> Image 1 is the animal: a heavy steppe beast with sandstone plates grown in his skin, from a hand-painted story game. Image 2 is a rough layout with four poses, only for placing and gesture, never for shape or colour. Image 3 is a boar painted by the same painter, only for how crisp and lively the painting is; the beast must not look like it.
>
> Paint a sheet of FOUR separate poses of exactly the animal of image 1, in a 2 by 2 grid, one in each quarter, at the same scale: the same wedge of a head with the flat scarred sandstone plate over the brow, the same broad square muzzle, small rounded ears and small dark eyes, the same big overlapping banded plates over the shoulder hump and the same row of small plates along the spine, the same wrinkled dusty red-brown hide with short hair, the same thick legs with three blunt toes, the same thin tufted tail, the same painting and the same warm light from the viewer's left with a dark right side. Correct anatomy: four legs, one tail. No horn, no tusks, no teeth bared, no blood, nothing glowing.
>
> TOP LEFT, the ram: he drives forward to the LEFT with his whole weight, head down so that the flat stone brow is the foremost point, shoulders bunched behind it, hind legs stretched back and pushing hard, front legs digging in; crumbs and chips of red stone and dust burst from the brow plate.
>
> TOP RIGHT, reared up: he stands on his two hind legs, seen from the side facing LEFT, the body lifted steeply, both forelegs raised together and folded in front of the chest, the huge weight hanging above just before he comes down, head up and looking down to the left, belly and chest visible, stone dust trickling from the plates. The hind feet stand flat and firm.
>
> BOTTOM LEFT, just struck: a heavy blow from the left has hit his shoulder; the head is jerked up and back, eye wide, mouth a little open, one front foot stumbling; one shoulder plate cracks across and a big piece of it flies off to the left with splinters, and where it sat the bare pink-brown wrinkled skin is seen, with the empty stone-edged socket.
>
> BOTTOM RIGHT, the blow glances off: he does not dodge, he has turned his shoulder toward the left and tucked the head low behind it, legs planted like pillars, eye calm and half shut; on the edge of the big shoulder plate a small puff of pale stone dust and a few tiny chips jump off to the left.
>
> Each pose is complete, nothing cut off, nothing touching the edge of its quarter, with clear empty space between the four. Transparent background, nothing else: no ground, no shadow on the ground, no large dust clouds, no weapon, no frames, no text.

### 5. `generate/B_cazuti_foaie_1.png` (2048x2048)

păstrat: `Salamazdra_Cazut`, `Pietros_Cazut`.

Referințele, în ordine: 1. B_salamazdra_stat_1.png; 2. B_pietros_stat_1.png; 3. schița căzuților (lay.py).

> Images 1 and 2 are two animals from one hand-painted story game: a giant fire salamander and a heavy steppe beast with sandstone plates grown in his skin. Image 3 is a rough layout, only for placing and gesture, never for shape or colour.
>
> Paint both animals DEFEATED, one above the other, each in its own half, each exactly the animal of its reference: same head, same skin and markings, same proportions, same painting, same crisp detail, same warm light from the viewer's left with the right side darker.
>
> TOP HALF, the salamander of image 1, fallen: she lies rolled over on her back and side, head to the LEFT, the pale grey-brown wrinkled belly turned up toward us, the throat slack and loose, the head tipped sideways on the ground with the mouth a little open and the tongue tip out, the eye closed, two legs fallen limp in the air with bent wrists and two lying loose, the thick tail lying limp to the RIGHT. Only four legs, one tail. The blotches are dull muted ochre.
>
> BOTTOM HALF, the beast of image 2, fallen: he has sunk on his front knees, facing LEFT, the stone brow resting in the dust, muzzle on the ground, eyes closed, the hind legs folding under him so that the whole body sags, the tail limp. Two plates are gone from the shoulder and the back: there the bare pink-brown wrinkled skin is seen in empty stone-edged sockets, and two broken flat pieces of banded sandstone lie close beside his knees. Only four legs, one tail.
>
> Quiet and sad, tired animals, no blood, no wounds. Each figure complete, nothing cut off, clear empty space around and between them. Transparent background, nothing else: no ground, no shadow on the ground, no puddle, no text.

### 6. `generate/B_feriti_foaie_2.png` (2048x2048)

păstrat: `Salamazdra_Ferit`, `Pietros_Ferit`.

Referințele, în ordine: 1. B_salamazdra_stat_1.png; 2. B_pietros_stat_1.png; 3. schița feriților (lay2.py).

> Images 1 and 2 are two animals from one hand-painted story game: a giant fire salamander and a heavy steppe beast with sandstone plates grown in his skin. Image 3 is a rough layout, only for placing and gesture, never for shape or colour.
>
> Paint both animals escaping a blow that comes from the left, one above the other, each in its own half, each exactly the animal of its reference: same head, same skin and markings, same proportions, same painting, same crisp detail, same warm light from the viewer's left with the right side darker.
>
> TOP HALF, the salamander of image 1, slipping aside: facing LEFT, she has dropped flat, belly and throat pressed to the ground, and slides away on her own slime, the long body bent in a supple curve, the head low and drawn back, chin on the ground, the eye rolled up watchfully to the left, mouth shut. All four legs lie on the ground: the two near legs sprawled out toward us with the palms down, the two far legs mostly hidden behind the body, only their fingers and wrists seen flat on the ground beyond it; no leg is raised, no hand on the back. The tail whips up behind on the right. A thin glistening film of clear slime and a few short wet streaks and drops trail along her belly. Only four legs, one tail. The blotches are dull muted ochre.
>
> BOTTOM HALF, the beast of image 2, letting the blow glance off: he does not dodge. Seen three-quarters from the front, turned toward the LEFT, he has swung his great plated shoulder forward and up like a wall and leans his weight into it, the hump at its highest; the head is tucked very low and in, behind and under the shoulder, brow plate down, the chin near his front feet, eyes narrowed, ears flat. Legs braced wide. From the leading edge of the big shoulder plate a burst of small sharp chips of red sandstone and fine grains of pale stone dust springs off to the left, painted as separate small crumbs and grains, not as a white cloud, not as a blur. Only four legs, one tail.
>
> Each figure complete, nothing cut off, clear empty space around and between them. Transparent background, nothing else: no ground, no shadow on the ground, no puddle, no weapon, no blood, no text.

### 7. `generate/B_salamazdra_foaie_2.png` (2048x2048)

păstrat: `Salamazdra_Scuipat`. (`Salamazdra_Coada` de aici a fost în joc până pe 27 decembrie: autorul a văzut că picioarele nu ieșiseră bine, două erau lipite la mijlocul trupului; cea nouă, la 9.)

Referințele, în ordine: 1. B_salamazdra_stat_1.png; 2. B_salamazdra_foaie_1.png.

> Image 1 is the animal: a giant fire salamander from a hand-painted story game. Image 2 is a sheet of its poses; use only its two TOP poses, as a guide for gesture.
>
> Paint exactly the animal of image 1 twice, large, one above the other, each filling its own half of a square sheet: the same broad flat head and rounded blunt snout, the same folded throat, the same dense collar of dark wet pebble-like glands behind the eye and down the neck, the same SMOOTH wet glossy black skin (no scales, no knitted texture), large irregular dull ochre-yellow blotches with rust edges, blunt fingers without claws, thick tail, dark gold eye with a round pupil, the same crisp painting and the same warm light from the viewer's left with a darker right side. Four legs, one tail.
>
> TOP HALF, spitting venom, a violent moment: facing LEFT, forelegs braced and bent, the whole body thrown forward, the neck stretched far out to the left, the mouth gaping very wide, the glands of the collar swollen hard. From deep in the throat a forceful jet of cloudy milky pale-yellow liquid flies out to the left: a real spurt of liquid, uneven, thicker near the throat, twisting and tearing into ropes, strings and many drops of different sizes that fan out toward the far left, some falling in arcs, a few drops dripping from the lower lip. Opaque like thin milk, not glowing, not smoke. The jet takes the left third of the picture.
>
> BOTTOM HALF, the tail sweep, seen as in the top right pose of image 2: she has whirled round on her feet, hindquarters toward us, head turned back over the shoulder to look LEFT, mouth shut; the heavy tail lashes flat and low across to the LEFT, bent like a whip in its swing with the tip curling, and along its leading edge it rips up a low fan of muddy water: a torn thin sheet of brown water with ragged edges, long flying strings and sprays of drops, a few small wet clods and one or two leaves, thrown up and to the left.
>
> Each figure complete, nothing cut off, nothing touching the edge, clear empty space between the two. Transparent background, nothing else: no ground, no shadow on the ground, no puddle, no text.

### 8. `generate/B_pietros_foaie_2.png` (2048x2048)

păstrat: `Pietros_Izbitura`, `Pietros_Lovit` (albul ochiului, închis din cod).

Referințele, în ordine: 1. B_pietros_stat_1.png; 2. B_pietros_foaie_1.png.

> Image 1 is the animal: a heavy steppe beast with sandstone plates grown in his skin, from a hand-painted story game. Image 2 is a sheet of its poses; use only its two LEFT poses, as a guide for gesture.
>
> Paint exactly the animal of image 1 twice, large, one above the other, each filling its own half of a square sheet: the same wedge of a head with the flat scarred sandstone plate over the brow, broad square muzzle, small rounded ears, small dark eyes, the same big overlapping banded plates over the shoulder hump and small plates along the spine, the same wrinkled dusty red-brown hide with short hair, thick legs with three blunt toes, thin tufted tail, the same crisp painting and the same warm light from the viewer's left with a dark right side. Four legs, one tail. No horn, no tusks, nothing glowing, no blood.
>
> TOP HALF, the ram, a violent moment: he crashes to the LEFT with his whole weight; the head is swung down and turned so that the flat stone brow plate is the foremost point of the whole figure, the muzzle tucked back under it; the shoulder hump rolls forward behind the head, the skin of the neck bunches in deep folds, the near foreleg digs in, both hind legs are stretched far back and push, muscles tight under the hide, tail streaming. At the brow plate the stone splinters: a burst of sharp chips of red sandstone, crumbs and fine separate grains of pale dust springs off to the left and upward. No soft cloud, no blur.
>
> BOTTOM HALF, just struck: a heavy blow from the left has broken one plate of his shoulder. He staggers back to the right, front end lifted, one front foot off the ground, the head thrown up and turned away from the blow, eye wide and white-rimmed, mouth open in a short bellow, ears flat back. The lower big plate on the shoulder is split by a jagged crack: half of it still sits in the hide, the other half flies off to the left as a thick irregular slab with banded layers and ragged broken edges, tumbling among splinters and crumbs. Where it sat, the bare wrinkled pink-brown skin is seen, in an empty socket with a rim of folded hide.
>
> Each figure complete, nothing cut off, nothing touching the edge, clear empty space between the two. Transparent background, nothing else: no ground, no shadow on the ground, no text.

### 9. `generate/B_salamazdra_coada_3b.png` (2048x1152)

păstrat: `Salamazdra_Coada`, cea nouă, **aleasă de autor** dintre două, făcute deodată (27 decembrie 2026: „Imi place mai mult”): coada ridicată, cu noroiul sărind pe dedesubt, și gulerul de glande mai des. Prima, cu coada jos, e `B_salamazdra_coada_3.png`, nefolosită; desenul de dinainte, în `poze/vechi_coada/`.

Referințele, în ordine: 1. `Salamazdra_Stat`, pe gri; 2. același desen, întors în oglindă: de acolo vin trupul și picioarele. (La prima încercare era și a treia, `Salamazdra_Coada` cea veche.)

> Image 1 is the animal: a giant fire salamander from a hand-painted story game. Image 2 is the same picture turned the other way round: this is exactly how her body and her FOUR LEGS stand in the new picture.
>
> Paint exactly the animal of image 1 once, large: the same broad flat head and rounded blunt snout, the same folded throat, the same dense collar of dark wet pebble-like glands behind the eye and down the neck, the same SMOOTH wet glossy black skin (no scales, no knitted texture), the same large irregular dull ochre-yellow blotches with rust edges, blunt soft fingers without claws, thick tapering tail, dark gold eye with a round pupil, the same crisp painting.
>
> The new picture keeps the body, the belly and the four legs of image 2 as they are, seen from the side, facing RIGHT. Only two things change.
> 1. THE TAIL strikes. From the hips it lashes out low and far to the LEFT, as long as the body, thick at the root and tapering, swung in one long tense curve like a whip, the tip flicking up. Where it cuts through the wet ground it throws up a low spray of muddy brown water to the left: long strings and drops of different sizes, a torn thin sheet with ragged edges, a few small wet clods, two autumn leaves.
> 2. THE HEAD looks back. The neck bends round in a strong supple curve above the shoulders, and the head looks over her own back to the LEFT, at the enemy she strikes, mouth shut, wary and cold.
>
> LEGS, the most important thing in this picture: exactly four. The two hind legs stand together under the hips, right beside the root of the tail: the near one in front, the far one beyond it, darker. The two front legs stand together under the shoulders, right below the neck: the near one in front, the far one beyond it, darker. Between the hind pair and the front pair there is a long bare belly with no leg at all. They are short, strong and splayed like those of a crocodile, with clear elbows and knees; all four feet are flat on the same unseen level ground, and she leans her weight on them against the swing of the tail. Correct salamander anatomy, one tail.
>
> LIGHT: warm, from the viewer's LEFT, with a darker right side, as in image 1, not turned round as in image 2.
>
> FRAMING: the whole animal from the tip of the tail to the chest inside the frame, nothing cut off, a little empty space all around. Transparent background, nothing else: no ground, no shadow on the ground, no puddle, no text.
