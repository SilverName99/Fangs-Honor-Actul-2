# Bram la foc: rețeta (24 decembrie 2026)

**Locul:** în fața focului, în dreapta, cu spatele la noi; focul arde dincolo de el, în stânga.
**Poziția:** stă turcește și repară o platoșă, cu ciocanul lăsat jos și toporul lângă el; noaptea doarme pe spate, cu gura puțin deschisă și o mână pe burtă.

Salteaua lui: lână ocru, cu câteva arsuri mici; pătură maro căptușită cu blană de oaie; perna e un sul de pânză cu două curele.

Modelul: GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1024`, `background: transparent`; 2 credite bucata. Cinci imagini, 10 credite.

## Referințele, în ordinea trimisă

Toate pe fond (70, 74, 85). „În oglindă” înseamnă întoarsă stânga-dreapta, ca focul și perna să fie pe partea bună.

| Imaginea | Referințele |
|---|---|
| `bram_sta_gpt_1` | Vale `sta` în oglindă; `Bram A pose spate`; `Bram Emberforge eating` în oglindă; o foaie cu `Bram Emberforge normal` și `Bram trist` alături; `Bram idle` (toporul) |
| `bram_sta_gpt_2` | `bram_sta_gpt_1`; foaia cu fețele |
| `bram_sta_ploaie_gpt_1` | „sta” cu platoșa corectată; Vale `sta ploaie` în oglindă; foaia cu fețele |
| `bram_doarme_gpt_1` | „sta” cu platoșa corectată; Vale `doarme` în oglindă; foaia cu fețele; `Bram idle` |
| `bram_doarme_ploaie_gpt_1` | `bram_doarme_gpt_1`; Vale `doarme ploaie` în oglindă; `bram_sta_ploaie_gpt_1`; foaia cu fețele |

## Ce s-a păstrat și de ce

- `bram_sta_gpt_1`, respinsă: platoșa ieșise ca o oală, barba avea un nod cenușiu, iar spatele era prea cald și prea luminos pentru cineva cu focul în față.
- `bram_sta_gpt_2`, păstrată: spatele e în umbra nopții, cu muchia caldă doar în stânga. Platoșa mai avea un gât de ulcior; l-am tăiat din cod și i-am pus o curea cu cataramă, luată de pe sulul lui.
- `bram_sta_ploaie_gpt_1`, păstrată din prima.
- `bram_doarme_gpt_1`, păstrată: mâna de pe saltea ieșise mâna dreaptă la brațul stâng. Am cerut-o corect la „doarme ploaie” și am mutat-o de acolo, din cod, la culoarea imaginii uscate.
- `bram_doarme_ploaie_gpt_1`, păstrată din prima.

`unelte/bram_tabara.py` face imaginile finite din originale. Pe lângă pașii lui Elian: platoșa, mâna, potrivirea ploii peste imaginea uscată și tonul (inul cămășii, dus puțin de la albăstrui spre in). `unelte/planse_bram.py` face planșele.

## În cifre

Între paranteze, valoarea de la Vale, la aceeași imagine, măsurată la fel. Claritatea e panta medie a luminii (Sobel); formula nu e neapărat cea din `README.md`, deci cifrele se compară doar în tabelul acesta.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| sta | 0,23 (0,28) | 0,12 (0,15) | 0,43 (0,48) | 63 (81) |
| sta ploaie | 0,18 (0,18) | 0,11 (0,11) | 0,24 (0,26) | 54 (61) |
| doarme | 0,24 (0,27) | 0,13 (0,13) | 0,46 (0,52) | 61 (70) |
| doarme ploaie | 0,22 (0,24) | 0,12 (0,12) | 0,30 (0,36) | 63 (53) |

„sta” e mai întunecată și mai domoală decât la Vale fiindcă vedem partea lui din umbră; dacă o luminez, nu mai pare că focul e dincolo de el.

Toate au 1774×887, salteaua de la x 11 la x 1762 (la „doarme”, de la 10), cu marginea din față pe rândul 873–874. „sta ploaie” cade peste „sta” și „doarme ploaie” peste „doarme” cu abateri sub 1,2 pixeli în aproape toate locurile măsurate (topor, sul, față, mâini, blană). Mai mari sunt doar la genunchiul stâng (cam 2 pixeli) și la antebrațul de pe saltea (cam 5 pixeli pe verticală), unde desenul însuși diferă puțin.

## Runda a doua (fără credite)

- Cureaua platoșei, la „sta” și „sta ploaie”: se termina retezată în aer, cu margine frântă, câțiva pixeli albi și fără lumină. Acum trece lin peste marginea gulerului și intră în spatele bărbii, cu muchie caldă pe stânga (mai slabă pe ploaie). Făcută din cod, `cureaua()` din `bram_tabara.py`, din pielea curelei vechi; e în același loc în amândouă (un singur pixel de contur diferă).
- Verificată la 400% și 800%, pe fond închis și deschis. În afara curelei nimic nu s-a schimbat; „doarme” și „doarme ploaie” sunt identice cu cele dinainte. Numerele din tabel rămân aceleași.

## Prompturile, întregi

### sta (`bram_sta_gpt_1.png`)

```text
Paint one character sprite for a story game: Bram, the village blacksmith, sitting on his own bedroll at a camp fire, at night, seen from behind. Wide 2:1 picture, fully transparent background.

WHAT EACH REFERENCE IS FOR
Image 1 is only the model for HOW to paint and frame: the same painting technique (finely painted, crisp woven cloth, leather and separate strands of hair), the same night darkness, the same oblong mat lying horizontally across the whole width of the picture, the same very low side camera just above the ground, the same scale of figure and mat, the rolled pillow at the right end. The dark-haired man in image 1 is somebody else: he, his clothes, his pose and his red-brown fringed blanket must NOT appear.
Image 2 is Bram's back and clothing: a linen headscarf knotted at the nape with two short hanging ends, curly dark red hair under it, a linen shirt with thickly rolled sleeves, the two wide leather straps of the apron crossed on the back and riveted to a six-sided leather plate, the leather apron tied at the waist with a bow and two long hanging ends, brown trousers.
Image 3 shows his broad back when he sits and his lost profile, turned to the left. No bowl, no spoon here, and he does not sit on a stool.
Image 4 is his face, twice: a huge, round, strong man of about fifty, thick straight brows, a broad nose, full cheeks, a big red beard with a grey streak, ending in one short braid with a metal ring; soot smudges on the skin.
Image 5 shows his axe: a wide double-headed steel blade on a thick wooden handle with a leather grip. Only the axe is taken from here.

POSE
He sits cross-legged on the LEFT half of the mat, his very broad back turned to us, on the mat itself, his seat and crossed legs resting heavily on the blanket, one knee showing on the left and one on the right, the tip of one heavy boot under a knee. He is bent a little forward over his work, the shoulders round and relaxed, absorbed and at peace, tired after the day. His head is bent down and turned to the LEFT just enough to show the ear, the cheek-bone, the brow, the tip of the broad nose, the moustache and the side of the beard with its short braid and metal ring hanging in front of the left shoulder. He is mending armour: past his left side shows the curved polished steel edge of a breastplate that lies in his lap. His left hand is hidden in front of him. His right arm hangs relaxed at the right side, the elbow out, and the hand rests low near the right knee, loosely holding a small smith's hammer by its short wooden handle, the hammer head hanging down, at rest. The hand is well drawn, five fingers.
His double-headed axe lies flat on the blanket on the right half of the mat, seen from the side: the handle points towards him, the steel head lies near the pillow.

HIS BEDROLL (his own, different from image 1)
An oblong thick ochre-brown wool mat with a plain stitched edge and a few small singed spots, in exactly the position, size and perspective of the mat in image 1: a thin flat trapezoid across the whole width, its long front edge a straight horizontal line along the bottom of the picture, its back edge only a little higher, seen almost from the side. On the mat lies a heavy dark-brown wool blanket lined with sheepskin; where its edge is turned over near the right end and along the front, the greyish curly fleece shows. At the RIGHT end of the mat lies his pillow: a fat roll of brown canvas held by two leather straps with small buckles, its round spiral end towards us, the same size as the roll in image 1.

LIGHT, the most important thing
Night. The only fire burns BEYOND him, outside the picture, on the far side of the mat, to the LEFT. So the side of him that we see, his back, is the shaded side: lit only by the night, soft, cool, dim and even, bluish grey-brown, with no warm light on the middle of the back; but every fold, seam, strap and rivet is clearly readable, about as dark as the shaded blue side of the man in image 1, never a black silhouette. A strong warm orange edge of firelight runs along his LEFT contour, narrow and bright: on the left edge of the headscarf, the brow, the cheek-bone, the nose, the moustache, the beard and braid, the left shoulder and rolled sleeve, the left forearm, the left knee, and on the steel edge of the breastplate, which catches the light most. This warm edge wraps a little around the form and fades quickly into the cool shade; over the head and along the top of the right shoulder it thins out to a fine line. The far and left part of the mat and blanket is warm; the near front edge of the mat is cool and dim. A faint cool blue night rim lies on the right side of his right arm and on the pillow. The axe head has a thin warm glint along its far edge.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture; the top of his headscarf almost reaches the top of the picture. He is massive: from elbow to elbow about two fifths of the length of the mat. Nothing is cut off.

NOT IN THE PICTURE
No fire, no sparks, no ground, no shadow on the ground, no scenery, no second person, no text, no frame, no glow around the figure. Clean hard edges against full transparency.
```

### sta, a doua (`bram_sta_gpt_2.png`)

```text
Edit image 1: Bram the blacksmith sitting on his bedroll at night, seen from behind, the fire beyond him on the left, outside the picture. The picture is good and stays as it is: the same man, pose, size, outline and place; the same mat, dark-brown blanket with the fleece edge, canvas roll with two straps, axe, hammer, both arms and the right hand, headscarf, crossed leather straps, apron bow; the same crisp fine painting technique; the same framing. Change only these three things.

1. THE STEEL THING AT THE LEFT, between his left sleeve and his left knee. It now looks like a cooking pot or a jar, and that is wrong. Paint in its place a knight's steel BREASTPLATE, the front plate of a cuirass, which stands upright in his lap while he mends it. We see it from the side, exactly as if an invisible man facing left were wearing it: the chest bulges out to the left with a crisp vertical ridge down its middle at the far left; at the upper right a large half-round ARM-HOLE is cut out of the plate, with a narrow rolled edge; at the top a short narrow shoulder end, from which a brown leather strap with a small buckle hangs loose; at the bottom it narrows at the waist and disappears behind his knee. Plain old steel with a few dents and scratches and two or three rivets by the arm-hole. It is an open, shallow, curved plate: it has NO round mouth, NO rim running around, no hollow vessel, no handle, no lid. It takes about as much room as the thing it replaces and is no taller. Its bulging left edge and ridge catch a strong orange glint of the fire; the side turned to us is cool dim grey steel.

2. THE BEARD in front of the left shoulder. The knotty grey lump becomes real hair, as in image 2: the red beard under the chin with a soft grey streak of long hairs, going over into one short plain braid of red hair, held near its end by one smooth bronze ring, with a short tuft below it. Edged by the fire on the left.

3. THE LIGHT ON HIS BACK. The part of him that we see is his shaded side, away from the fire. The linen shirt on the back, the headscarf, the right sleeve and right arm, the apron, the trousers and the near front edge of the mat are lit only by the night: a little darker, cooler and greyer, a soft bluish grey-brown instead of warm beige, still with every fold, seam and rivet clearly readable. The bright warm orange edge of firelight on his left contour stays as strong as it is: headscarf edge, brow, cheek, nose, moustache, beard, left shoulder and sleeve, left knee, and the warm far left part of the blanket. A fine warm line on the top of the headscarf and of the right shoulder, a faint blue night rim on the right side of the right arm.

Image 2 is his face, only to keep the likeness and the beard: thick straight brows, broad nose, full cheeks, big red beard with a grey streak and one braid with a metal ring.

Fully transparent background with clean hard edges. No fire, no ground, no shadow on the ground, no scenery, no second person, no text, no glow.
```

### sta ploaie (`bram_sta_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Bram the blacksmith sitting on his bedroll at night, seen from behind, the fire beyond him on the left, outside the picture; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the dark-brown blanket with its fleece edge, the canvas roll with its two straps, the axe, the steel breastplate in his lap, his seat and crossed legs, the right forearm and hand with the hammer, the tilt and size of his head, his brow, nose, moustache, beard and braid, the ear side of the face.

WHAT CHANGES
1. Over his clothes he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, like the one in image 2: stitched hems, a short shoulder cape. The hood is UP over the headscarf. It follows the same bent head turned to the left; its edge runs down in front of the ear, so that the brow, the eye, the cheek-bone, the nose, the moustache and the side of the beard with its braid are still clearly seen past it, and a finger's breadth of the headscarf shows on the forehead. The cloak falls over both very broad shoulders and down his whole back, which it covers, over the seat, and lies in a few heavy folds on the blanket behind him; the crossed leather straps, the apron bow and the shirt on the back are hidden under it. The rolled right sleeve, the right forearm and the hand with the hammer come out from under it on the right; both knees and the breastplate stay uncovered on the left and right. His shape under it is the same: as broad and round as in image 1, not taller.
2. Everything is wet: small water drops and a dull wet sheen on the cloak, damp darker wool on the blanket, the mat and the pillow, a few drops on the steel.
3. The light is the light of image 2: the fire is weak, so the whole picture is darker, cooler and less saturated than image 1. The back of the cloak is the shaded side, lit only by the cold night, with every fold and seam readable; only a thin, weaker warm edge of firelight is left along the LEFT contour: the hood's edge, brow, cheek, nose, beard, left shoulder, the breastplate, the left knee and the far left part of the mat. A thin cold blue-grey rim on the right.

Image 2 (another man, on a red-brown blanket) is only the model for what a rain version looks like: the cloak, the drops, the darkness and the cold colour. He, his clothes, his pose and his blanket must NOT appear. Image 3 is Bram's face, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean edges. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text.
```

### doarme (`bram_doarme_gpt_1.png`)

```text
Image 1 is the finished picture of Bram the blacksmith sitting on his bedroll at night, seen from behind, by a fire that burns beyond him, on the far side of the mat, to the left, outside the picture. Paint its companion picture: the same man, later the same night, asleep on the same bedroll, painted by the same hand. In the game it takes the place of image 1, so the bedroll must be exactly the same and in exactly the same place.

KEEP FROM IMAGE 1
The mat: the same thick ochre-brown wool mat with its stitched edge and small singed spots, at the same position, size and perspective, across the whole width of the picture, its front edge on the same line at the bottom. On it the same heavy dark-brown wool blanket lined with greyish curly sheepskin, whose turned edge shows along the front. At the RIGHT end the same fat roll of canvas held by two leather straps with buckles, now a little flattened under his head. The same painting technique: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair. The same linen shirt with rolled sleeves, leather apron, headscarf and heavy laced boots. The hammer and the breastplate are put away and are not in the picture.

POSE
He sleeps deeply, stretched out on his back along the mat: the head at the RIGHT end, resting on the canvas roll, the body straight to the left, the heavy laced boots at the LEFT end with the toes up. His face is turned a little towards us, so that we see both closed eyes, the broad nose, the full cheeks; the mouth is a little open under the moustache; heavy, peaceful sleep. The big red beard with its grey streak and its one short braid with the metal ring lies on his chest. He keeps his linen headscarf on.
A second heavy dark-brown wool blanket, the same as the one under him, its upper edge turned over to show a band of the greyish fleece, covers him from the ankles to the lower chest. His great round belly makes a broad smooth hill under it, the highest point of the whole picture. One big hand, his left, rests on top of the belly on the blanket. The other arm, on our side, has fallen out from under the blanket onto the mat in front of him: the rolled linen sleeve, the bare thick forearm lying on the mat, the open hand with the palm up and the fingers loosely curled. Both hands are well drawn, five fingers each. Above the blanket we see the shirt on the broad chest and shoulders and the top of the scorched leather apron with its strap and buckle. The boots stick out at the left end.
His double-headed axe lies on the mat in front of his legs, close along them on our side, small and flat, the handle to the right, the steel head to the left.
He is as long as the mat allows: the headscarf near the right end, the boots near the left end. The top of the belly stays well below the middle line of the picture's height; the upper half of the picture is empty and transparent.

LIGHT
Night. The only fire burns BEYOND him, on the far side, to the left. A warm orange edge of firelight, narrow and bright, runs along the whole UPPER contour of the lying body: the toes of the boots, the shins, the hill of the belly, the hand on it, the beard, the moustache, the tip of the nose, the brow, strongest at the boots and the belly, finer towards the head. The side turned to us, the near side of the blanket, the fallen arm and the front edge of the mat are in the soft cool shade of the night, bluish grey-brown, dim but with every fold and strand clearly readable, never a black silhouette; the face is still easily read, softly lit, with warm light on its far cheek and nose. A faint cool blue rim on the right end of the canvas roll.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 (another man asleep under a red-brown fringed blanket) is only the model for framing and scale: the very low side camera, the size of the head, how low the sleeping body lies in the picture, how the blanket falls. He, his clothes, his pose and his blanket must NOT appear.
Image 3 is his face, twice; the sleeping man must be recognisably him: a huge, round, strong man of about fifty, thick straight brows, a broad nose, full cheeks, soot smudges on the forehead and cheek, a big red beard with a grey streak, one short braid with a metal ring, a linen headscarf.
Image 4 shows his axe.

Fully transparent background with clean edges. No ground, no shadow on the ground, no fire, no scenery, no second person, no text.
```

### doarme ploaie (`bram_doarme_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Bram the blacksmith asleep on his back on his bedroll at night, the fire beyond him on the left, outside the picture; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the lower blanket with its fleece edge, the canvas roll with its straps, the length and height of his lying body, the hill of the belly, his head and its tilt, his face with both eyes closed, the mouth a little open under the moustache, the beard with its braid, the hand on the belly, the bare forearm lying on the mat, the axe.

WHAT CHANGES
1. The dark-brown blanket that covered him is gone. In its place his long heavy hooded rain cloak of dark grey-brown waxed canvas, the same cloak he wears in image 3, covers him from the neck all the way to the left end, over the boots, which are now hidden under it. It follows the same body underneath, the same great round belly, knees and feet, falls in heavy soft folds, and its stitched hem lies along the mat behind the axe, so that the axe, the mat's edge and the fleece of the lower blanket can still be seen in front of it. It is closed at the throat, under the beard, with a small brown leather strap and buckle. The hood is UP over his headscarf and frames his face; the whole face is still clearly seen, with a little of the linen headscarf on the forehead. The beard with its braid lies on top of the cloak. The hand on the belly rests on top of the cloak in the same place, and the arm on our side still lies out on the mat, with its rolled sleeve.
2. THE OPEN HAND ON THE MAT, in front. It belongs to his LEFT arm, but in image 1 it is painted as a right hand, with the thumb on the wrong side. Repaint it in the same place and size as a real LEFT hand, lying on its back, palm up, relaxed in sleep: the THUMB is on the side NEAREST to us, low in front, pointing to the left and resting on the fleece, with the thick pad of its base in the foreground; the four fingers lie BEYOND the thumb, higher in the picture, side by side, pointing to the left, loosely curled upwards. One thumb and four fingers, a broad strong hand.
3. It is wet: small round water drops and a dull wet sheen on the waxed cloth; the canvas roll and the mat are a little damp and darker.
4. The light is the light of image 2: a little darker, cooler and less saturated than image 1. The same narrow warm edge of firelight, only weaker, along the upper contour of the lying body: feet, belly, hand, beard, nose; the side turned to us in the cool grey shade of the night, with every fold readable; a cool blue-grey rim on the right.

Image 2 (another man asleep) is only the model for what the rain version of a sleeping figure looks like: the waxed cloth, the drops, the folds, the darkness. He, his pose and his bedroll must NOT appear. Image 3 is Bram sitting in the same cloak: take the cloak, its hood and stitching from there. Image 4 is his face, to keep the likeness.

Same painting technique as image 1: crisp, finely painted cloth with fine relief, separate strands of hair.
Fully transparent background with clean edges; the upper half of the picture stays empty. No falling rain, no puddles, no ground, no shadow on the ground, no fire, no second person, no text.
```

## Dimineața (25 decembrie 2026)

**Ce face** (propus de Claude): stă turcește, cu spatele la noi, pe locul de aseară, și își leagă basmaua la ceafă. Platoșa reparată stă lângă el, toporul e unde era, a doua pătură e aruncată deoparte.
**Pe ploaie**: cu aceleași brațe își trage gluga peste basma.

Lumina, mărimile și pașii sunt aceiași la toți: `../DIMINEATA.md`. Aici e doar ce diferă la el. De privit: `../planse/bram_dimineata.jpg`.

### Referințele, în ordinea trimisă

GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1360`, `background: transparent`; 2 credite bucata. Toate pe fond neutru (70, 74, 85). Se refac cu `../unelte/dimineata_bram.py --referinte FOLDER` (cele de ploaie ies în `FOLDER/ploaie`).

| | uscat | pe ploaie |
|---|---|---|
| 1 | `sta.png`, fără foc, jos pe pânza de 2048×1360 | originalul uscat, mutat deja sub nori |
| 2 | `doarme.png`, la fel: a doua pătură | `sta ploaie.png`, fără foc: mantaua, gluga |
| 3 | portretul din joc, `Bram_Portret.png`: barba, basmaua | același |
| 4 | `Bram A pose spate`: spatele, hainele | același |
| 5 | `Bram Emberforge eating`, în oglindă: spatele când stă, un braț ridicat | `padure_zori_ploaie.png`, bucata din mijloc: doar lumina |
| 6 | `padure_zori.png`, bucata din mijloc: doar lumina | |

Ce a ajutat:
- **Focul stins și ca lumină, nu doar ca culoare** (`fara_foc`). Seara focul e dincolo de el și îi aprinde tot conturul din stânga; doar răcit, conturul rămânea luminat și putea fi pictat din nou.
- **Platoșa, spusă pe larg** în prompt („shaped like a man's chest”, „not a pot and not a jar”): la imaginea de seară ieșise de două ori ca un vas; aici e bună din prima.

### Ce a ieșit și ce s-a îndreptat

Amândouă sunt de la prima încercare. Două brațe, două mâini, câte patru degete, cu degetul mare dedesubt; nicio a treia mână. Salteaua, sulul și toporul cad peste cele de seară. Petecul deschis de lângă degetul mare stâng, la cea uscată, e colțul basmalei, ținut între degete.

Din cod, fără credite (`../unelte/dimineata_bram.py`):
- **Lumina.** Stă cu spatele la zare, deci e puțin mai întunecat decât ceilalți. Inul și oțelul ieșeau albăstrui: aduse lângă inul lui Vale.
- **Pielea, pe uscat**: brațele, pumnii și ceafa băteau în roz-violet lângă pielea celorlalți. Doar ele, mai galbene (`aramie`).
- **Pielea, pe ploaie**: brațele goale ieșiseră mult mai palide decât în cea uscată. Doar ele, mai închise și mai calde (`pielea`).

„Pe ploaie” cade peste cea uscată cu 1–3 pixeli abatere (din 1774). Mai mult se mută doar brațele: coatele sunt cu vreo 20 de pixeli mai jos, fiindcă mâinile țin marginea glugii, nu nodul.

**De știut în joc:**
- Amândouă au aceeași înălțime, 998 (576 la 1024 lățime).
- Când e și Fratele Elian în grup, brațul drept al lui Bram îi acoperă cam o treime (35% în pădure, 29% pe câmp; seara, cel mult 20%). Fața și mâinile lui Elian se văd, dar cădelnița rămâne ascunsă după capul lui Bram.

### Lângă imaginea de seară, în cifre

Între paranteze, valoarea de seară.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| dimineața | 0,23 (0,23) | 0,12 (0,12) | 0,14 (0,43) | 60 (63) |
| dimineața, pe ploaie | 0,20 (0,18) | 0,12 (0,11) | 0,09 (0,24) | 59 (54) |

Credite: **4**. Registrul: `_teste/revizie/implementare/credite_dimineata.md`.

### Promptul, uscat (`bram_dimineata_gpt_1.png`)

```text
Paint one character sprite for a story game: Bram, the village blacksmith, at a camp in the woods, just before sunrise, sitting on his bedroll with his back to us and tying on his headscarf. Wide 3:2 picture, fully transparent background. It is the companion of image 1: the same man on the same bedroll, a few hours later, painted by the same hand. In the game it is laid exactly over image 1, so the bedroll must be exactly the same and in exactly the same place.

WHAT EACH REFERENCE IS FOR
Image 1 is the finished picture that is continued. Take from it the painting technique (finely painted, crisp woven cloth and leather in fine relief, separate strands of hair), the man, his size, his clothes, the bedroll, the axe and the very low side camera just above the ground. His pose there, bent over his work with a hammer in his hand, is the evening's pose: do NOT repeat it.
Image 2 is the same man asleep on the same bedroll. Take from it only the second heavy dark-brown wool blanket with its band of greyish sheepskin, the one that covers him.
Image 3 is his face: the big red beard with its grey streak, the dark red curls, the linen headscarf. Here he is seen from behind, so almost nothing of the face shows.
Image 4 is his back and his clothing, for the details: the linen headscarf knotted at the nape with two short ends, dark red curls under it, the linen shirt with thickly rolled sleeves, the two wide leather straps crossed on the back and riveted to a six-sided leather plate, the leather apron tied at the waist with a bow and two long hanging ends, the brown trousers.
Image 5 shows the same broad back when he sits, and how the rolled sleeve and the thick bare forearm look when an arm is raised. No bowl, no spoon, no stool here.
Image 6 is the clearing where he sits, at this very hour. Take from it ONLY the light: its colour, its softness, how dim it is. Nothing of it is painted.

POSE
He sits cross-legged on the LEFT half of the mat, where he sits in image 1, his very broad back turned to us, his seat and crossed legs resting heavily on the blanket as there, one knee to the left and one to the right, the apron bow and its two long ends hanging down over his seat. But now his back is straight, and he is tying his headscarf.
BOTH ARMS are raised. The upper arms go out from the shoulders to the two sides and a little upwards; the two elbows point outwards, one to the left and one to the right, level with each other at the height of his ears. From the elbows the thick bare forearms fold back inwards, behind his head, and the two hands meet at the nape, just under the back of the headscarf, and pull its knot tight: the fingers of the left hand hold one short end of the linen cloth, the fingers of the right hand hold the other, and the small half-tied knot sits between them. We see the backs of both hands, side by side, the knuckles towards us and the thumbs underneath, the left hand coming from the left, the right hand from the right. Exactly two arms and two hands, five natural fingers each; every hand leads clearly through its wrist and its bare forearm to its own elbow and its own rolled sleeve. There is no other hand anywhere.
His head is seen from behind, bent a little forward: the round back of the headscarf, the dark red curls under it. Past the left side of his neck, below the raised left forearm, a little of his big red beard shows. The shirt is pulled up and tight between the shoulder blades by the raised arms, and the leather straps lie crossed on it as in images 1 and 4.

THE BEDROLL, the same as in image 1
The same oblong thick ochre-brown wool mat with its stitched edge, in exactly the position, size and perspective of image 1: a thin flat trapezoid across the whole width of the picture, its long front edge a straight horizontal line along the bottom. On it the same heavy dark-brown wool blanket, whose turned edge shows the greyish curly fleece along the front. At the RIGHT end the same fat roll of canvas held by two leather straps with small buckles, its round spiral end towards us, in the same place and of the same size.
On the RIGHT half of the mat lie his things. His double-headed axe lies flat on the blanket exactly where and as it lies in image 1, its handle towards him, its steel head near the roll. Just behind the end of the axe's handle, close to his right knee, stands the armour he has mended: a knight's plain old steel BREASTPLATE, the front plate of a cuirass, finished, standing upright on its lower rim with its front turned to us. It is shaped like a man's chest: a wide neck opening at the top, a large arm-hole cut out on each side, a crisp vertical ridge down the middle, a narrow waist with a flared lower rim; a short leather strap with a buckle lies over each of its shoulders. It is a little higher than the canvas roll. It is not a pot and not a jar: no round mouth, no handle, no lid.
Behind the axe's head, between the breastplate and the roll, lies his second dark-brown blanket, the one that covers him in image 2, thrown aside in one soft low heap, its band of greyish fleece turned up. The heap is lower than the breastplate.

LIGHT: THE HOUR BEFORE SUNRISE, NO FIRE
The camp fire has burnt out. The only light is the open sky before sunrise: soft, cool, grey with a breath of blue, almost without shadows. It falls from above, so the upper surfaces are a little lighter, and the folds and undersides a little darker, with soft edges. The side of him that we see is turned away from the horizon, so it is his darker side: dim and even, but with every fold, seam, strap and rivet easily read, never a black silhouette. The skin of his arms is natural and a little pale in it, the linen is grey, the leather a quiet dark brown, the wool a muted brown, the steel a plain dull grey.
Beyond him, low over the horizon, the sky has begun to turn pale peach. So only the uppermost edges, seen against that sky, carry a thin pale peach-gold rim: the top of the headscarf, the upper edge of both raised arms from the shoulder over the elbow to the wrist, the tops of the knees, the upper rim of the breastplate, the top of the thrown-off blanket and of the roll. It is very narrow and very pale, never orange.
Image 1 was first painted by a camp fire; do not bring that light back. No orange or red glow on his left side, none from below, no warm light on the blanket, no strong blue rim, no hard sunlight, no cast shadows. The picture is dim and quiet, as dark as image 1 and clearly darker than an ordinary day, yet everything in it is easily read.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture, as in image 1. The man is exactly as large as in image 1: his head, from the top of the headscarf to the collar, is as high as there, about one sixth of the picture's height, and looks small on his huge shoulders; from elbow to elbow he is about two fifths of the length of the mat. Because his back is straight now, the top of the headscarf is about half a head higher than in image 1. Above it the upper sixth of the picture stays empty and transparent: do not enlarge him to fill it. Nothing is cut off.

NOT IN THE PICTURE
No hammer, no fire, no smoke, no ground, no grass, no shadow on the ground, no scenery, no second person, no text, no letters, no frame, no glow around the figure. Clean hard edges against full transparency.
```

### Promptul, pe ploaie (`bram_dimineata_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Bram the blacksmith sitting on his bedroll just before sunrise, his back to us, both arms raised, tying his headscarf; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the dark-brown blanket with its fleece edge along the front, the canvas roll with its two straps, the axe, the steel breastplate that stands beside him with its two straps, the second brown blanket thrown aside behind it, his seat and his crossed legs with both knees, the two raised arms with their elbows, rolled sleeves and bare forearms, the size and the place of his head.

WHAT CHANGES
1. Over his clothes he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, the one he wears in image 2: stitched hems, a short shoulder cape. It has no sleeves. It lies over both very broad shoulders and falls down his whole back, which it covers, over the seat, and ends in a few heavy folds on the blanket behind him; the crossed leather straps, the apron bow and the shirt on the back are hidden under it. The raised arms lift the short cape a little at the two sides and come out from under it: the rolled linen sleeves, the elbows and the thick bare forearms stay visible, exactly as in image 1. Both knees stay uncovered, on the left and on the right. His shape under the cloak is the same as in image 1: as broad and as round, not taller.
2. He no longer ties the scarf: with the same two hands he PULLS UP THE HOOD of the cloak over it. The hood is already up over the back of his head and hides the headscarf, its knot and the curls: from behind we see the round back of the hood, with a few folds running down into the cape. His two hands hold the hood by its front edge, one on each side of the head, at the height of the ears, and draw it forward: the left hand at the left side, the right hand at the right side, the fingers bent around the edge of the cloth, the backs of the hands towards us, the thumbs underneath. The forearms come in from the elbows as in image 1; only the hands are a little further apart than there, with the back of the hood between them. Exactly two arms and two hands, five natural fingers each; there is no other hand anywhere. At the left, below the raised left forearm, a little of the red beard still shows.
3. Everything is wet: small water drops and a dull wet sheen on the cloak, damp darker wool on the blankets, the mat and the roll, drops on the steel of the breastplate and of the axe, a few on the forearms.
4. THE LIGHT IS THE SAME EARLY HOUR UNDER RAIN CLOUDS, NO FIRE. Image 5 is the clearing at this very hour: take from it ONLY the light. It is grey, flat and cold, the same on every side, and falls from the clouds above. No peach and no gold anywhere: only the uppermost edges carry a thin pale grey rim, the top of the hood, the upper edge of both raised arms, the shoulders of the cape, the tops of the knees, the rim of the breastplate, the top of the roll. No fire, no orange, no warm light on the skin, which is natural and pale. We see his back, which is the darker side: dim, but with every fold and seam easily read, never a black silhouette. The picture is a little darker and colder than image 1, yet everything in it is easily read.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 is the same man in the same cloak on a rainy evening: take from it ONLY the cloak, its hood, its cape, its stitching, its folds and the drops on it. His pose there, bent to the left, the hammer in his hand and the armour in his lap must NOT appear. Image 3 is Bram's face, for the red beard, and image 4 his back, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean edges. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text.
```
