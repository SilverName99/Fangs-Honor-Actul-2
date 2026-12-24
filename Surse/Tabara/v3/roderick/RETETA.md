# Roderick la foc: rețeta (24 decembrie 2026)

**Locul**: în dreapta focului, din profil, cu fața la foc (spre stânga); oglinda locului lui Vale.
**Poziția**: treaz, își șterge sabia cu o cârpă, cu ochii în foc și o umbră de zâmbet, ca înaintea unei povești. Adormit, stă pe jumătate, rezemat de ranița din Gardă, cu sabia în brațe.

**Locul pe ecran, de folosit și în joc**: mijlocul saltelei la **1580**, marginea ei din față la **596** (pixeli, 1920×1080), în loc de 1482, 612, cum scrie în `README.md` și în `planse_elian.py`. Se desenează după Elian și înaintea lui Bram. Elian rămâne unde era.

Salteaua lui: pâslă gri închis cu margine dreaptă, pătură de armată gri-măslinie cu câte două dungi bleumarin la capete, ranița veche de piele cu un sul gri legat deasupra.

## Cum s-a făcut

GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1024`, `background: transparent`; 2 credite bucata, 8 în total, fără reluări. Referințele, pe fond neutru (70, 74, 85); ale lui Vale, în oglindă (la Roderick focul e în stânga).

| Imaginea | Referințele, în ordinea trimisă |
|---|---|
| sta | Vale `sta.png` în oglindă; `Roderick Lightfinder normal`, `Roderick zambeste`, `Roderick trist`, `Roderick A pose fata`, `Roderick A pose spate`, `Roderick eating`, `Roderick idle`, `Sword` |
| sta ploaie | „sta” cu capul corectat; Vale `sta ploaie.png` în oglindă; `Roderick Lightfinder normal` |
| doarme | „sta” cu capul corectat; Vale `doarme.png` în oglindă; `Roderick trist`; `Roderick Lightfinder normal`; `Roderick A pose fata`; `Sword` |
| doarme ploaie | „doarme”; Vale `doarme ploaie.png` în oglindă; „sta ploaie” (mantaua); `Roderick Lightfinder normal` |

**Din unealtă** (`unelte/roderick_tabara.py`, cu funcțiile lui Elian):
1. la „sta”, capul la 89%: ieșise mai mare decât al lui Vale, pe același rând;
2. la „sta” și „sta ploaie”, lama scurtată între cârpă și vârf: ieșise mai lungă decât sabia din Actul 1, iar la foc vârful cădea pe stola lui Elian;
3. decupajul curățat și așezarea pe marginile saltelei lui Vale;
4. extremele de portocaliu și albastru potolite; umbrele hainei puțin ridicate; la „doarme ploaie”, culoarea puțin mai vie.

`unelte/planse_roderick.py` face planșele.

## Ce s-a păstrat și de ce

Toate patru, din prima. Fața e a lui (cicatricea prin sprânceană, tâmplele cărunte, barba), mâinile sunt întregi, tușa e ca la Vale.

**Altfel decât fusese gândit:**
- mâinile sunt invers: stânga (cea dinspre noi) ține mânerul, dreapta trage cârpa. Așa brațul se sprijină firesc pe genunchiul ridicat și nu acoperă sabia;
- locul e mutat puțin mai în dreapta. La cel vechi, lama trecea peste poala lui Elian și părea îndreptată spre el. Acum roba e liberă, iar vârful trece doar prin fața sulului lui: Roderick acoperă 1% din Elian (înainte, 16%) și 2% când dorm.

**Runda a doua:** cele patru imagini au rămas neatinse, fără credite. Se propusese 1560, 625, dar acolo capătul saltelei urca pe bolovanul din dreapta, iar Bram îl acoperea mai mult (14% treaz, 36% adormit; acum 4% și 26%). Verificat și pe `camp.png`, și cu Bram în față: treaz, se văd fața, mâinile, sabia și cizmele; adormit, Bram îi ascunde picioarele, iar lama intră după basmaua lui Bram. Fața și mâinile rămân libere.

## Lângă Vale, în cifre

Între paranteze, valoarea de la Vale, la aceeași imagine. Claritatea e tăria medie a contururilor (Sobel); nu e chiar aceeași măsură ca în tabelul lui Elian, dar aici Vale e măsurat la fel.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| sta | 0,24 (0,28) | 0,15 (0,15) | 0,44 (0,48) | 67 (83) |
| sta ploaie | 0,18 (0,18) | 0,12 (0,11) | 0,25 (0,26) | 61 (61) |
| doarme | 0,26 (0,27) | 0,14 (0,13) | 0,44 (0,52) | 66 (72) |
| doarme ploaie | 0,21 (0,24) | 0,11 (0,12) | 0,28 (0,36) | 59 (54) |

„sta” e mai închisă fiindcă haina lui e bleumarin, iar claritatea mai mică vine din postavul neted (la Vale, împletituri și franjuri). La „doarme ploaie”, mantaua lui e mai cenușie decât a lui Vale. „sta ploaie” cade peste „sta” cu abateri de cel mult 2 pixeli (vârful lamei, 5); „doarme ploaie” peste „doarme”, de cel mult 2 (garda sabiei, 4). În joc, imaginile sunt de vreo patru ori mai mici.

## Prompturile, întregi

### sta (`roderick_sta_gpt_1.png`)

```text
Paint one character sprite for a story game: Roderick, an old soldier, sitting on his own bedroll at a camp fire, at night, in profile, facing LEFT. Wide 2:1 picture, fully transparent background.

WHAT EACH REFERENCE IS FOR
Image 1 is only the model for HOW to paint and frame: the same painting technique (finely painted, crisp woven cloth, leather and separate strands of hair), the same night light coming from the left, the same oblong mat lying horizontally across the whole width of the picture, the same very low side camera just above the ground, the same scale of figure and head to mat. The young dark-haired man in image 1 is somebody else: he, his clothes, his pose and his red-brown fringed blanket must NOT appear.
Images 2, 3 and 4 are Roderick's face. The painted man must be recognisably him: about fifty, weather-beaten tanned skin with deep lines, strong straight nose, heavy dark brows, thick wavy dark brown hair brushed back and clearly going grey at the temple, short full beard, dark on the lip and grey on the chin and cheek, a thin pale scar running from the forehead down through his left eyebrow (the side turned to us). Image 3 shows his smile; here only a shadow of it.
Images 5 and 6 are his clothes, front and back: a dark navy-blue quilted coat edged with orange-gold braid, standing collar, stitched shoulder pieces with a red-brown patch on the shoulder, short over-sleeves with braid over long dark sleeves, a wide brown leather strap with a buckle across the chest, a broad leather belt, brown leather bracers, grey-brown trousers, high brown boots with turned-down cuffs.
Image 7 shows how this coat falls when he sits. Images 8 and 9 are his sword: a straight, slim, polished steel blade with a fuller, a bronze cross-guard with small points, a brown leather-wrapped grip, a small bronze pommel.

POSE
He sits on the right half of the mat, seen from the side, body and head in clean profile to the LEFT, towards a low fire that burns outside the picture on the left. His back is straight, the back of an old soldier, but his shoulders are easy: he is resting, calm, among friends, not on guard and not posing. The far leg (his right) is raised, the knee up, the sole of that boot flat on the mat to the left of him. The near leg (his left) is bent and lies on the mat in front, the shin and boot turned to the left along the mat. The skirts of the coat fall over his thighs and onto the blanket.
His sword lies across his lap and rests on the raised knee, its whole length seen from the side, the blade pointing LEFT, almost level, only slightly rising to the left. The guard and the grip are in his lap; his far (right) hand holds the grip loosely there. His near (left) hand, in front of the raised knee, draws a folded piece of pale grey linen cloth slowly along the middle of the blade, the fingers pressing the cloth on the steel. Exactly two hands, five fingers each. One sword, straight and unbroken, one point at the left end.
He is not looking at the sword: his head is up and his eyes are in the fire at the left, warm and far away, with the shadow of a smile in his beard, as if he were about to begin a story from the old years.

HIS BEDROLL (his own, different from image 1), neat as if folded in a barracks
An oblong dark grey felt mat with a plain straight bound edge, in exactly the position, size and perspective of the mat in image 1: a thin flat trapezoid across the whole width, its long front edge a straight horizontal line along the bottom of the picture, its back edge only a little higher, seen almost from the side. On the mat, lying flat and straight, an olive-grey army wool blanket without fringe, with two straight dark-blue stripes across it near each short end. At the RIGHT end of the mat, behind him, stands his old pack: low, square, worn brown leather with two buckled straps down the front, and a grey wool blanket rolled tight and strapped on top of it, its round spiral end towards us; together about as wide as the roll in image 1 and nearly twice as high, standing wholly on the mat, not touching the picture's edge.

LIGHT
Night. Warm orange firelight from the left: on his face, beard, chest, hands, the cloth, the front of the raised leg, the edge of the blade and the left part of the mat. A cool blue night rim on the RIGHT side: along the back of his head, his neck, his back and the top and right of the pack. Deep soft shadows in the folds. The same darkness, warmth and contrast as image 1.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture; the top of his hair almost reaches the top. His head is no bigger than the head in image 1. Nothing is cut off.

NOT IN THE PICTURE
No fire, no ground, no shadow on the ground, no scenery, no second person, no scabbard, no text, no frame, no glow around the figure. Clean hard edges against full transparency.
```

### sta ploaie (`roderick_sta_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Roderick, an old soldier, sitting on his bedroll at night with his sword; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the striped blanket, the pack with the rolled blanket on it, his seat, both legs and boots, his arms and both hands, the sword and the folded cloth, the size and tilt of his head, his profile, his eyes looking to the left, the shadow of a smile in his beard, the scar through the eyebrow, the leather strap and buckle on the chest.

WHAT CHANGES
1. Over his coat he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, like the one in image 2: stitched hems, a short shoulder cape, closed at the throat with a small brown leather strap and buckle. The hood is UP over his hair, close to the head, its edge framing his face; the whole profile with the brow, the scar, the eye, the nose and the beard is still clearly seen, and a few dark and grey locks show at the forehead and temple. The cloak falls over both shoulders, the upper arms and the back and lies in folds on the mat behind him, between him and the pack. In front it is open, so that both forearms with the leather bracers, both hands, the whole sword, the cloth, the chest with the leather strap, the raised leg, the near leg and the gold-edged skirt of the navy coat stay visible. The pack and its rolled blanket stay visible as in image 1.
2. Everything is wet: small water drops and a dull wet sheen on the cloak, on the leather of the boots, bracers and pack, a few drops on the blade; darker damp wool on the blanket, the mat and the rolled blanket.
3. The light is the light of image 2: the fire is weak, so the whole picture is clearly darker, cooler and less saturated than image 1; only a little dull warm light from the left is left on the face, the hands, the cloth, the front of the raised leg and the blade, with a thin cold blue-grey rim on the right.

Image 2 (another man, on a red-brown blanket) is only the model for what a rain version looks like: the cloak, the drops, the darkness and the cold colour. He, his clothes, his pose and his blanket must NOT appear. Image 3 is Roderick's face, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean edges. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text.
```

### doarme (`roderick_doarme_gpt_1.png`)

```text
Image 1 is the finished picture of Roderick, an old soldier, sitting on his bedroll at night, by a fire that burns outside the picture on the left. Paint its companion picture: the same man, later the same night, asleep on the same bedroll the way an old guard sleeps, half sitting against his pack, painted by the same hand. In the game it takes the place of image 1, so the bedroll must be exactly the same and in exactly the same place.

KEEP FROM IMAGE 1
The mat: the same dark grey felt mat with its plain bound edge, at the same position, size and perspective, across the whole width of the picture, its front edge on the same line at the bottom. On it, lying flat, the same olive-grey army blanket with the two straight dark-blue stripes near each short end. At the right end the same old brown leather pack with the two buckled straps and the grey blanket rolled tight and strapped on top of it, at the same place and the same size. The same painting technique: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair. The same light: warm orange firelight from the left, a cool blue night rim on the right and from above. The same navy quilted coat with orange-gold braid, chest strap, bracers, trousers and boots. The same head, no bigger.

POSE
He sleeps half sitting, half lying, seen from the side, his feet towards the fire on the LEFT. His seat is on the mat a little left of the pack; his back leans at a slant to the right against the pack, his shoulders against the rolled blanket on top of it, so that part of the pack is hidden behind him and its right side with the spiral end of the roll is still seen. Both legs are stretched out straight to the LEFT along the mat, the ankles crossed, the two brown boots at the left with the toes up. His head has sunk forward, the chin resting on the chest, the face in profile to the left and turned a little towards us, both eyes closed, the mouth shut in the grey beard, the brow smooth: deep, quiet, safe sleep. The scar through the eyebrow is seen.
His arms are folded round his sword and hug it to his chest: the sword lies along his body, the bronze guard and the brown grip by his near shoulder, below and beside the beard, not covering the face; the straight steel blade runs down from there to the LEFT along his body, over the blanket on his thighs, its point near the knees. One straight, unbroken sword. Two hands only, relaxed, five fingers each, resting over the blade and on his own forearm.
A second olive-grey army blanket, with the same two straight dark-blue stripes near its end and no fringe, covers his legs from the shins up to the waist, and falls in soft heavy folds over his side onto the mat in front. The crossed boots stick out from under it at the left.
He is as long as the mat allows: the boots near the left end, the back against the pack at the right end. The top of his head is well below the top of the picture, at a little more than half of the picture's height above the mat; the upper part and the whole upper left of the picture are empty and transparent.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 (another man asleep under a red-brown blanket) is only the model for scale, light and stillness: the very low side camera, the size of the head, how a blanket falls over a sleeping body, the soft low firelight. He, his pose, his clothes and his red-brown fringed blanket must NOT appear.
Images 3 and 4 are Roderick's face: about fifty, weather-beaten, strong straight nose, heavy dark brows, thick wavy dark brown hair going grey at the temple, short beard, dark on the lip and grey on the chin, a thin pale scar through the left eyebrow. Image 5 is his clothing. Image 6 is his sword.

Fully transparent background with clean edges. No ground, no shadow on the ground, no fire, no scenery, no scabbard, no second person, no text.
```

### doarme ploaie (`roderick_doarme_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Roderick, an old soldier, asleep half sitting against his pack on his bedroll at night, his arms folded round his sword; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the striped blanket lying flat on it, the pack with the rolled blanket on top, the slant of his back, the length and height of his body and legs, the size and tilt of his sunken head, his face with both eyes closed, the scar, the grey beard, both forearms with the leather bracers, both relaxed hands, and the whole sword with its bronze guard, brown grip and straight blade.

WHAT CHANGES
1. The olive blanket that covered his legs is gone. In its place his long heavy hooded rain cloak of dark grey-brown waxed canvas, the same cloak he wears in image 3, wraps him: it lies over both shoulders and the upper arms with its short shoulder cape, is closed at the throat with the same small brown leather strap and buckle, and is drawn over his waist and legs all the way to the left end, over the boots, which are now hidden under it. It follows the same body underneath, the same hips, knees and crossed feet, falls in heavy soft folds, and its stitched hem lies along the front of the mat, so that the mat's edge and a little of the olive-grey striped blanket can still be seen under it. The hood is UP over his hair, close to the head, and frames his face; the whole face with the closed eyes, the scar, the nose and the beard is still clearly seen, and a few dark and grey locks show at the forehead and temple. His forearms with the bracers and his two hands stay outside the cloak in the same place, and the sword lies on top of the cloak in the same place, its grip by his near shoulder, its blade running down to the left over the waxed cloth.
2. It is wet: small round water drops and a dull wet sheen on the waxed cloth, a few drops on the blade and on the leather; the pack, the rolled blanket and the mat are a little damp and darker.
3. The light is the light of image 2: a little darker, cooler and less saturated than image 1, with the same warm but weak firelight from the left on the folds over the feet and knees, the hands and the face, and the same cool blue-grey night rim from above and on the right.

Image 2 (another man asleep) is only the model for what the rain version of a sleeping figure looks like: the waxed cloth, the drops, the folds, the darkness. He, his pose and his bedroll must NOT appear. Image 3 is Roderick sitting in the same cloak: take the cloak, its hood, stitching and buckle from there. Image 4 is his face, to keep the likeness.

Same painting technique as image 1: crisp, finely painted cloth with fine relief, separate strands of hair.
Fully transparent background with clean edges; the upper left of the picture stays empty. No falling rain, no puddles, no ground, no shadow on the ground, no fire, no second person, no text.
```
