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
