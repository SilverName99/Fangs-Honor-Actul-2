# Finn la foc (24 decembrie 2026)

Locul 3: **după foc, în stânga lui, cu fața la noi și la foc**. Focul e jos, în dreapta privitorului; marginea rece a nopții e în stânga; perna, la capătul din stânga.
Stă cu genunchii ridicați și își cioplește o lingură de lemn, zâmbind dintr-un colț; doarme pe burtă, cu mâna sub pernă, lângă mânerul unui cuțitaș.

Salteaua e a lui: lână verde de mușchi, peticită cu maro și ruginiu, cu cusături mari, ca pieile lui; pătură subțire, măslinie, peticită la fel. Perna e mantaua zdrențuită din Actul 1, făcută sul și legată cu o curea.

## Cum s-au făcut

GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1024`, `background: transparent`; 2 credite bucata, **8 în total, fără nicio reluare**. Întâi „sta”; „sta ploaie” și „doarme” din ea; „doarme ploaie” din „doarme”. Referințele, pe fond neutru (70, 74, 85).

| Imaginea | Originalul, în `../generate/` | Referințele, în ordinea trimisă |
|---|---|---|
| sta | `finn_sta_gpt_1.png` | Vale `sta`; Finn `zambet` și `trist` în oglindă; `A pose front`; `Idle in lupta`; `A pose back` |
| sta ploaie | `finn_sta_ploaie_gpt_1.png` | „sta” corectată; Vale `sta ploaie`; `trist` în oglindă; `A pose front` |
| doarme | `finn_doarme_gpt_1.png` | „sta” corectată; Vale `doarme`; `trist` întins (rotit 68° spre stânga); `normal`; `A pose back`; `A pose front` |
| doarme ploaie | `finn_doarme_ploaie_gpt_1.png` | „doarme” corectată; Vale `doarme ploaie`; „sta ploaie”; `normal`; `A pose front` |

Vale e dat așa cum e, neîntors: și la el focul e în dreapta. La portretele în oglindă s-a șters întâi zgârietura de pe obraz, altfel ar fi ajuns pe obrazul greșit: ea e pe **stângul**. Când stă, obrazul acela e cel dinspre foc, aproape ascuns; când doarme, e cel de sus și se vede.

## Ce s-a păstrat și ce s-a corectat

Toate patru, din prima: fața lui, mâinile și lingura bune, aceeași saltea, aceeași tușă ca la Vale. Restul îl face `../unelte/finn_tabara.py`, fără credite:
1. „sta”: omul ieșise prea mare și prea lat în umeri lângă Vale. Trupul e la 89% pe lat și 93% pe înalt, capul încă la 95%; salteaua rămâne neatinsă.
2. „doarme”: netezite cutele dintre sprâncene, ca să doarmă liniștit.
3. „sta ploaie”: ștearsă o picătură rătăcită; fața coborâtă 4 pixeli, peste cea din „sta”.
4. Toate: decupajul curățat, așezarea pe salteaua lui Vale, culorile de la foc și ale nopții potolite ca la Elian, puțină lumină în plus.

„sta ploaie” cade peste „sta” cu abateri de cel mult 1 pixel (perna, mâinile, fața, gheata, petecele), „doarme ploaie” peste „doarme” cu cel mult 2. Marginile, privite la 400% pe închis și pe deschis, sunt curate. Planșele le face `../unelte/planse_finn.py`.

## Lângă Vale, în cifre

Între paranteze, valoarea de la Vale, la aceeași imagine.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| sta | 0,25 (0,28) | 0,15 (0,14) | 0,51 (0,48) | 89 (87) |
| sta ploaie | 0,17 (0,18) | 0,12 (0,11) | 0,29 (0,26) | 74 (72) |
| doarme | 0,25 (0,27) | 0,14 (0,13) | 0,51 (0,52) | 86 (71) |
| doarme ploaie | 0,23 (0,24) | 0,12 (0,12) | 0,29 (0,36) | 73 (63) |

E puțin mai închis fiindcă pieile lui sunt mai închise decât cămașa lui Vale. „doarme” iese mai clar la măsurat din cauza cusăturilor multe.

## Prompturile, întregi

### sta

```text
Paint one character sprite for a story game: Finn sitting on his own bedroll at a camp fire, at night, carving a wooden spoon. Wide 2:1 picture, fully transparent background.

WHAT EACH REFERENCE IS FOR
Image 1 is only the model for HOW to paint and frame: the same painting technique (finely painted, crisp woven cloth, leather and separate strands of hair), the same night light, the same oblong mat lying horizontally across the whole width of the picture, the same very low side camera just above the ground, the same scale of figure and mat. The dark-haired man in image 1 is somebody else: he, his clothes, his pose and his red-brown fringed blanket must NOT appear.
Images 2 and 3 are Finn's face. The painted man must be recognisably him: a lean man in his twenties, straight nose with a small thin cut across its bridge, narrow cheeks, straight dark brows, short beard and moustache, thick wavy light-brown hair that never lies flat, with curls over the brow and ears. Both show the angle to use: head turned three-quarters to the RIGHT of the picture. Image 2 is the mood (a smile, but smaller), image 3 the lowered eyes. A small scratch lies on his other cheek, the far one towards the right edge of the face; the near cheek has no wound.
Images 4, 5 and 6 are his clothing, front and back: dark brown patched leathers with laced seams in orange thread, a leather hood lying down on the shoulders, a strap across the chest from his left shoulder with three small sheathed knives with round steel pommels, laced bracers, a belt with a square pouch, leather trousers, high boots laced crosswise. No fighting pose here.

POSE
He sits in the middle of the mat, facing us, his body turned slightly to the right of the picture, knees drawn up in front of him and a little apart, both boot soles flat on the mat. He leans a little forward, the forearms resting on his knees, the hands meeting in front of and just above the knees. In his right hand (on the left of the picture) he holds one of his small knives with a round steel pommel; in his left hand a half-carved wooden spoon of pale fresh wood, its bowl already round, its handle still rough; the short blade rests on the handle of the spoon, shaving it. Natural hands with five fingers each, the grip clearly readable. A few pale thin curls of wood shavings lie on the blanket between his boots. His head is bent and turned three-quarters to the RIGHT of the picture, both eyes lowered to the spoon, one corner of the mouth up: a relaxed man, for once nobody is after him.

HIS BEDROLL (his own, different from image 1)
An oblong old mat of dark moss-green wool, mended with patches of brown and rust-coloured cloth sewn on with big visible stitches, with a plain worn edge, in exactly the position, size and perspective of the mat in image 1: a thin flat trapezoid across the whole width, its long front edge a straight horizontal line along the bottom of the picture, its back edge only a little higher, seen almost from the side. On the mat lies a thin dark olive wool blanket, patched and stitched in the same way, without fringes. At the LEFT end of the mat lies his pillow: an old ragged grey-brown wool cloak rolled up and tied with one leather thong, its round spiral end towards us, in the same place and of the same size as the roll in image 1.

LIGHT
Night. A low fire burns outside the picture, in front of him at the lower right. Warm orange firelight from the lower right and from the front: on his face, hands, chest, shins and boots and on the right part of the mat. A cool blue night rim on the LEFT side and from above: along the top and left of his hair, his shoulder and arm on the left, and the rolled cloak. Deep soft shadows in the folds. His leathers are dark brown, with the same darkness, warmth and contrast as the waistcoat and trousers in image 1, not bright orange.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture; the top of his hair almost reaches the top. His head is the same size as the head in image 1. Nothing is cut off.

NOT IN THE PICTURE
No fire, no ground, no shadow on the ground, no scenery, no second person, no text, no frame, no glow around the figure. Clean hard edges against full transparency.
```

### sta ploaie

```text
Edit image 1. It is the finished picture of Finn sitting on his bedroll at night, carving a wooden spoon; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the patched olive blanket, the rolled grey-brown pillow with its leather thong, his seat, his drawn-up knees, shins and boots, his forearms on the knees, both hands, the knife, the half-carved spoon, the curls of shavings between the boots, the pouch, the size and tilt of his head, his face, the lowered eyes, the small smile, the cut on the bridge of the nose, the strap with the three small knives, the belt. Keep the same empty space above his head.

WHAT CHANGES
1. Over his leathers he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, like the one in image 2: stitched hems, a short shoulder cape, closed at the throat with a small brown leather strap and buckle. The hood is UP over his hair, close around the head, its edge framing his face; the whole face is still clearly seen and a few wavy light-brown locks fall on the forehead. The cloak falls over both shoulders, the upper arms and the back and lies in folds on the mat behind him and beside him. In front it is open, so that the laced forearms, the hands, the knife and the spoon, the chest strap with the three knives, the belt, the knees, the shins and the boots stay visible.
2. Everything is wet: small water drops and a dull wet sheen on the cloak, darker damp leather, darker damp wool on the blanket, the mat and the pillow.
3. The light is the light of image 2: the fire is weak, so the whole picture is darker, cooler and less saturated than image 1; only a little warm light from the lower right is left on the face, the hands, the spoon, the shins and the front folds, with a thin cold blue-grey rim on the left and on the top of the hood.

Image 2 (another man, on a red-brown blanket) is only the model for what a rain version looks like: the cloak, the drops, the darkness and the cold colour. He, his clothes, his pose and his blanket must NOT appear. Image 3 is Finn's face and image 4 his clothes, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean edges. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text.
```

### doarme

```text
Image 1 is the finished picture of Finn sitting on his bedroll at night, by a fire that burns outside the picture at the lower right. Paint its companion picture: the same man, later the same night, asleep on his stomach on the same bedroll, painted by the same hand. In the game it takes the place of image 1, so the bedroll must be exactly the same and in exactly the same place.

KEEP FROM IMAGE 1
The mat: the same moss-green wool mat with its worn corded edge and its patches, at the same position, size and perspective, across the whole width of the picture, its front edge on the same line at the bottom. At the LEFT end the same rolled ragged grey-brown cloak tied with a leather thong, its spiral end towards us, now a little flattened under his head. The same painting technique: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair. The same light: warm orange firelight from the lower right and from the front, a cool blue night rim from above and on the left. The same dark brown leathers with laced orange seams, laced bracers and high laced boots.

POSE
He lies face down, stretched out on his stomach along the mat, chest and belly flat on the mat: the head at the LEFT end, the body straight to the right, the boots at the RIGHT end, lying relaxed with the toes down and the heels up. His head rests on the rolled cloak, his right cheek pressed into it, the face turned towards us: we see the whole sleeping face, tilted as in image 3, with BOTH eyes closed, the lips closed, relaxed, the frown gone; curls fall over the brow. The small scratch is on the upper, visible cheek, the small cut on the bridge of the nose. The arm on our side is bent, the elbow on the mat in front of his shoulder, the forearm with its laced bracer towards the pillow, the hand pushed under the front edge of the pillow; just beside that hand the round steel pommel and a bit of the grip of one small knife show from under the pillow. No blade is visible.
His blanket, the same thin dark olive wool with brown and rust-coloured patches sewn on with big visible stitches, without fringes, covers him from the shoulder blades to the calves and falls in soft folds over his side onto the mat in front; above it, towards the head, we see the shoulders in dark brown leather and the hood lying flat on his back. The boots and the ends of the shins stick out from under it at the right end.
He is as long as the mat allows: the top of his hair near the left end, the boots near the right end. He lies LOW and flat: the back and the hips rise only a little above the mat, a gentle low line, lower than the sleeping man in image 2, who lies on his side; the upper half of the picture is empty and transparent.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 (another man asleep under a red-brown blanket) is only the model for framing and scale: the very low side camera, the size of the head, how the blanket falls. He, his clothes and his red-brown fringed blanket must NOT appear, nor his pose on the side.
Images 3 and 4 are Finn's face; image 3 is turned the way his head lies here, but asleep the eyes are closed. The sleeping man must be recognisably him: a lean man in his twenties, straight nose, narrow cheeks, straight dark brows, short beard and moustache, thick wavy light-brown hair that never lies flat.
Images 5 and 6 are his clothes, from the back and from the front.

Nothing from the carving is left: no spoon, no shavings. Fully transparent background with clean edges. No ground, no shadow on the ground, no fire, no scenery, no second person, no text.
```

### doarme ploaie

```text
Edit image 1. It is the finished picture of Finn asleep on his stomach on his bedroll at night; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat with its corded edge and patches, the rolled grey-brown pillow with its leather thong, the length and the low height of his lying body, his head and its tilt, the whole sleeping face turned towards us with both eyes closed, the smooth calm brow, the closed lips, the cut on the bridge of the nose and the scratch on the cheek, the bent arm on our side with its laced bracer, the hand pushed under the pillow, the round steel pommel and grip of the small knife beside it.

WHAT CHANGES
1. The olive blanket that covered him is gone. In its place his long heavy hooded rain cloak of dark grey-brown waxed canvas, the same cloak he wears in image 3, covers him from the neck all the way to the right end, over the boots, which are now hidden under it. It follows the same body underneath, lying flat on his stomach, the same back, hips, legs and heels, just as low as in image 1; it falls in heavy soft folds, and its stitched hem lies along the front of the mat, so that the mat's edge and a little of the green mat with its patches can still be seen under it. The hood is UP over his hair, lying close around the head, and frames his face; the whole face is still clearly seen and a few wavy light-brown locks fall on the forehead. The bent forearm with the laced bracer stays outside the cloak, in the same place.
2. It is wet: small round water drops and a dull wet sheen on the waxed cloth; the rolled pillow and the mat are a little damp and darker.
3. The light is the light of image 2: a little darker, cooler and less saturated than image 1, with the same warm firelight from the lower right on the folds, the forearm and the face, and the same cool blue-grey night rim from above and on the left.

Image 2 (another man asleep) is only the model for what the rain version of a sleeping figure looks like: the smooth waxed cloth, the drops, the folds, the darkness. He, his pose and his bedroll must NOT appear. Image 3 is Finn sitting in the same cloak: take the cloak, its hood and stitching from there. Image 4 is his face and image 5 his clothes, to keep the likeness.

Same painting technique as image 1: crisp, finely painted cloth with fine relief, separate strands of hair.
Fully transparent background with clean edges; the upper half of the picture stays empty. No falling rain, no puddles, no ground, no shadow on the ground, no fire, no second person, no text.
```

## Dimineața (25 decembrie 2026)

**Ce face** (propus de Claude): tocmai s-a ridicat în șezut, cu pătura verde încă peste picioare. Se întinde cu brațele sus, cu o mână ținându-și încheietura celeilalte, și cască cu ochii strânși.
**Pe ploaie**: la fel, cu gluga pe cap; brațele ies din manta.

Lumina, mărimile și pașii sunt aceiași la toți: `../DIMINEATA.md`. Aici e doar ce diferă la el. De privit: `../planse/finn_dimineata.jpg`.

### Referințele, în ordinea trimisă

GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1536`, `background: transparent`; 2 credite bucata. Toate pe fond neutru (70, 74, 85). Se refac cu `../unelte/dimineata_finn.py --referinte FOLDER` (cele de ploaie ies în `FOLDER/ploaie`).

| | uscat | pe ploaie |
|---|---|---|
| 1 | `sta.png`, fără foc, jos pe pânza de 2048×1536 | originalul uscat, cu fața corectată, mutat deja sub nori |
| 2 | `doarme.png`, la fel: pătura | `sta ploaie.png`, fără foc: mantaua, gluga, catarama |
| 3 | portretul din joc, `Finn_Portret.png`: fața | același |
| 4 | capul din A-pose, mărit: fața privită din față | `finn_apose_actul2.png`: hainele |
| 5 | `Finn zambeste`: cum i se strâng ochii și obrajii | `padure_zori_ploaie.png`, bucata din mijloc: doar lumina |
| 6 | `finn_apose_actul2.png`: hainele | |
| 7 | `padure_zori.png`, bucata din mijloc: doar lumina | |

### Ce a ieșit și ce s-a îndreptat

Amândouă sunt de la prima încercare. Pumnul e al mâinii drepte, cu degetul mare pe partea bună; mâna stângă are patru degete peste încheietură. Tăietura de pe nas și zgârietura de pe obrazul stâng sunt la locul lor. Salteaua, perna și petecele cad peste cele de seară.

Din cod, fără credite (`../unelte/dimineata_finn.py`):
- **Căscatul.** Gura ieșise lată, cu mulți dinți, iar sprâncenele încruntate; cu pumnul sus, părea că strigă. Acum gura e mai îngustă și mai înaltă, dinții stau sub buză, iar sprâncenele sunt puțin ridicate, fără cute între ele. „Pe ploaie” s-a pictat din imaginea astfel corectată.
- **Obrazul drept.** Cutele de sub ochi ieșiseră roșiatice, ca o a doua zgârietură: domolite.
- **Albastrul nopții** rămas pe capătul saltelei, pe mâneci și pe mânerele cuțitelor: stins.
- **Pe ploaie**: puțin mai întunecată decât ieșise; cutele dintre sprâncene, netezite din nou.

„Pe ploaie” cade peste cea uscată cu 1–3 pixeli abatere (din 1774), adică sub un pixel în joc; pumnul, cu vreo 5.

**De știut în joc:** amândouă au aceeași înălțime, 1261 (728 la 1024 lățime), mai mare decât la imaginile de seară. În pădure, pumnul ajunge pe la rândul 270 al ecranului.

### Lângă imaginea de seară, în cifre

Între paranteze, valoarea de seară.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| dimineața | 0,23 (0,25) | 0,13 (0,15) | 0,15 (0,51) | 73 (90) |
| dimineața, pe ploaie | 0,21 (0,17) | 0,13 (0,12) | 0,14 (0,29) | 79 (69) |

Credite: **4**. Registrul: `_teste/revizie/implementare/credite_dimineata.md`.

### Promptul, uscat (`finn_dimineata_gpt_1.png`)

```text
Paint one character sprite for a story game: Finn at a camp in the woods, just before sunrise, newly awake, sitting on his bedroll, stretching both arms high over his head and yawning. Picture format 4:3, fully transparent background. It is the companion of image 1: the same man on the same bedroll, a few hours later, painted by the same hand. In the game it is laid exactly over image 1, so the bedroll must be exactly the same and in exactly the same place.

WHAT EACH REFERENCE IS FOR
Image 1 is the finished picture that is continued. Take from it the painting technique (finely painted, crisp woven cloth and leather in fine relief, separate strands of hair), the man, his size, his clothes, the bedroll and the very low side camera just above the ground. His pose there, bent over a wooden spoon with his knees drawn up, is the evening's pose: do NOT repeat it.
Image 2 is the same man asleep on the same bedroll. Take from it the thin olive-green wool blanket with the sewn-on patches that covers him, and nothing of his pose.
Images 3, 4 and 5 are his face. The painted man must be recognisably him: a lean man in his twenties, a straight nose with a small thin cut across its bridge, narrow cheeks, straight dark brows, a short beard and moustache, thick wavy light-brown hair that never lies flat. Image 4 shows him from the front, the way we see him here, but do not take its frown; image 5 shows how his eyes and cheeks crease when he is merry. The small scratch is on the cheek at the RIGHT side of the picture, as in image 4. The ragged grey cloak of image 5 does not appear.
Image 6 is his clothing, for the details: dark brown patched leathers with laced seams, layered leather shoulder pieces, a leather hood lying down on the shoulders, a strap across the chest with three small sheathed knives with round steel pommels, a belt with a steel buckle, laced bracers from the wrist to below the elbow.
Image 7 is the clearing where he sits, at this very hour. Take from it ONLY the light: its colour, its softness, how dim it is. Nothing of it is painted.

POSE
He has just sat up and is having the first good stretch of the day. He sits upright in the middle of the mat, where he sits in image 1, his chest and his face turned to us. His legs are crossed and still lie under the green blanket: we see only the two low rounded shapes of his knees under the cloth, one to the left and one to the right. No feet, no boots.
BOTH ARMS are stretched high above his head. His right arm, at the LEFT side of the picture, goes almost straight up, and its hand, at the very top, is loosely closed into a relaxed fist. His left arm, at the RIGHT side of the picture, goes up too, its elbow a little bent outwards, and its hand holds the other arm by the wrist: four fingers lie side by side across the front of the right wrist, the thumb is behind it. Exactly two arms and two hands, five natural fingers each. Each hand leads clearly through its wrist and its laced bracer down to its own elbow and its own shoulder. The upper arms rise close beside his ears; the stretch pushes the leather shoulder pieces up towards his neck and pulls the tunic tight over his ribs.
His head is tipped a little back and leans a little to the left, against the raised arm; we still see the whole face from the front. His eyes are squeezed shut, with small creases at their corners, the brows lifted. His mouth is wide open in a deep, slow, happy yawn: a tall soft oval, the upper teeth and the tongue just seen. It is plainly a yawn: not a shout, not pain, not a grimace. He makes us smile, but he is not a clown.
His hair stands up on all sides: tufts and curls stick out at the crown and over both ears, and one side is pressed flat by the pillow.

THE BEDROLL, the same as in images 1 and 2
The same oblong old mat of dark moss-green wool with its worn brown corded edge and a few sewn-on brown patches, in exactly the position, size and perspective of image 1: a thin flat trapezoid across the whole width of the picture, its long front edge a straight horizontal line along the bottom. At the LEFT end the same pillow: the old ragged grey-brown cloak rolled up and tied with one leather thong, its round spiral end towards us, in the same place and of the same size.
His blanket, the thin olive-green one with brown and rust-coloured patches sewn on with big pale stitches, without fringes, has slipped down to his belt. It lies over his lap and both knees in soft broad folds, and from there it spreads in a low rumpled train over the RIGHT half of the mat, where his feet lay a moment ago. It ends before the right end of the mat, which stays visible, and it lies behind the mat's front edge, so that the whole front edge can be seen.

LIGHT: THE HOUR BEFORE SUNRISE, NO FIRE
The camp fire has burnt out. The only light is the open sky before sunrise: soft, cool, grey with a breath of blue, almost without shadows, the same on every side of him. It falls from above, so the upper surfaces are a little lighter, and the folds and undersides a little darker, with soft edges. His skin is natural and a little pale in it, the leather a quiet dark brown, its stitches a dull tan, the wool a muted moss green.
Behind him, low over the horizon, the sky has begun to turn pale peach. So only the uppermost edges, seen against that sky, carry a thin pale peach-gold rim: the top of the hair, the raised fist and the backs of both forearms, the tops of the shoulders, the top folds of the blanket over the knees and the top of the pillow. It is very narrow and very pale, never orange.
Image 1 was first painted by a camp fire; do not bring that light back. No orange or red glow from the front, from the right or from below, no warm light on the face, the hands or the leather, no strong blue rim, no hard sunlight, no cast shadows. The picture is dim and quiet, as dark as image 1 and clearly darker than an ordinary day, yet everything in it is easily read.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture, as in image 1. The man is exactly as large as in image 1: his head, from the top of the hair to the chin, is as high as there, a little less than one fifth of the picture's height. Because he sits upright now, the top of his hair is about half a head higher than in image 1; his raised fist ends about one head higher still. Above it the upper tenth of the picture stays empty and transparent: do not enlarge him to fill it. Nothing is cut off.

NOT IN THE PICTURE
No spoon, no wood shavings, no knife in his hands, no fire, no smoke, no ground, no grass, no shadow on the ground, no scenery, no second person, no text, no letters, no frame, no glow around the figure. Clean hard edges against full transparency.
```

### Promptul, pe ploaie (`finn_dimineata_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Finn sitting on his bedroll just before sunrise, stretching both arms over his head and yawning; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat with its corded edge and its patches, the green patched blanket over his crossed legs with all its folds, the rolled grey-brown pillow with its leather thong, his seat and his belt, both raised arms in their leather sleeves and laced bracers, the loose fist at the very top, the other hand with its four fingers round the wrist, the size and the tilt of his head, his whole face: the eyes squeezed shut, the lifted brows, the tall open mouth of a deep yawn, the small cut on the bridge of the nose, the scratch on the cheek at the right; the chest strap with the three small sheathed knives. Keep the same empty space above his fist.

WHAT CHANGES
1. Over his leathers he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, the one he wears in image 2: stitched hems, a short shoulder cape, closed at the throat with a small brown leather strap and buckle. It has no sleeves. The hood is UP over his hair, close around the head, between the two raised arms; its edge frames his face, the whole face is still clearly seen, and a few wavy light-brown locks stick out on the forehead. Both arms are stretched up OUT of the cloak: from the shoulders to the hands the leather sleeves, the laced bracers and the hands are bare of it, exactly as in image 1. The short cape, pushed up by the raised arms, lies in soft folds round the neck and over the shoulders at the foot of the arms. From there the cloak falls behind him, down his back, and spreads in low heavy folds on the mat to the left and to the right of him, behind the blanketed knees. In front it is open, so that the chest, the strap with the three knives, the belt and the green blanket stay visible.
2. Everything is wet: small water drops and a dull wet sheen on the cloak, darker damp leather, darker damp wool on the blanket, the mat and the pillow, a few drops on the fist and the bracers.
3. THE LIGHT IS THE SAME EARLY HOUR UNDER RAIN CLOUDS, NO FIRE. Image 5 is the clearing at this very hour: take from it ONLY the light. It is grey, flat and cold, the same on every side, and falls from the clouds above. No peach and no gold anywhere: only the uppermost edges carry a thin pale grey rim, the top of the hood, the fist and the forearms, the folds of the cape, the top folds of the blanket. No fire, no orange, no warm light on the face or the hands; the skin is natural and pale. The picture is a little darker and colder than image 1, yet everything in it is easily read.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 is the same man in the same cloak on a rainy evening: take from it ONLY the cloak, its hood, its stitching, its buckle and the drops on it. His pose there, the drawn-up knees, the spoon, the knife in his hand and the shavings must NOT appear. Image 3 is Finn's face and image 4 his clothes, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair. Exactly two arms and two hands.
Fully transparent background with clean edges. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text.
```
