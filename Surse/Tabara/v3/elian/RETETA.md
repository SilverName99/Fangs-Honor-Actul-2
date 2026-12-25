# Fratele Elian dimineața: rețeta (25 decembrie 2026)

Imaginile de seară și de noapte ale lui Elian au rețeta în `../README.md`. Aici sunt doar cele de dimineață:
- `dimineata.png`: se roagă în genunchi, cu gluga pe cap; în fața lui, cădelnița mică și un fir de fum.
- `dimineata ploaie.png`: aceeași rugăciune, sub mantaua cerată, fără cădelniță: pe ploaie n-ar arde.

De privit: `../planse/elian_dimineata.jpg`. Se refac cu `../unelte/dimineata_elian.py`. Lumina, mărimile și pașii, aceiași la toți, sunt în `../DIMINEATA.md`.

## Dimineața

**Ce face** (propus de Claude): stă în genunchi, așezat pe călcâie, cu spatele drept, palmele lipite și ochii închiși. Gluga ridicată și cădelnița sunt cele din desenul autorului din Actul 1, `Fratele Elian dimineata`.

### Referințele, în ordinea trimisă

GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1360`, `background: transparent`; 2 credite bucata. Toate pe fond neutru (70, 74, 85), cu focul scos. Se refac cu `../unelte/dimineata_elian.py --referinte FOLDER` (cele pentru ploaie ies în `FOLDER/ploaie`).

| | uscat | pe ploaie |
|---|---|---|
| 1 | `sta.png`, jos pe pânza de 2048×1360 | originalul uscat, cu cădelnița ștearsă din cod |
| 2 | `doarme.png`, la fel: ochii închiși | `sta ploaie.png`: mantaua, picăturile |
| 3 | `Elian_Portret.png`: fața | același |
| 4 | capul din `Fratele Elian citeste`, mărit și în oglindă: gluga ridicată, din unghiul cerut | `Fratele Elian A pose fata`: hainele |
| 5 | `Fratele Elian A pose fata`: hainele | luminișul în zori, pe ploaie: doar lumina |
| 6 | `Fratele Elian dimineata`: gluga, cădelnița | |
| 7 | cădelnița din el, mărită de 5 ori | |
| 8 | luminișul în zori: doar lumina | |

Ce a ajutat:
- **Gluga în oglindă**: în Actul 1, cu gluga pe cap, el e întors spre dreapta; în oglindă are chiar unghiul de la tabără.
- **Cădelnița mărită**: în desenul întreg e mică. Mărită, a ieșit la fel ca acolo: capacul cu găurele, butonul, piciorul, lanțul.
- **Cădelnița ștearsă înainte de ploaie** (`fara_cadelnita`): sub ea s-a pus pătura din imaginea de seară. În imaginea pe ploaie n-a rămas nimic din ea.

### Ce a ieșit și ce s-a îndreptat

Amândouă sunt de la prima încercare. Fața e a lui, mâinile au câte cinci degete, fiecare cu mâneca ei. Capul e cât cel de seară (102%), deci n-a fost micșorat. Salteaua și perna cad peste cele de seară. Cea pe ploaie cade peste cea uscată cu 1–3 pixeli abatere (din 1774), adică sub un pixel în joc.

Din cod, fără credite:
- **Firul de fum** era prea stins ca să se vadă la mărimea din joc: aceeași formă, puțin mai plin.
- **Un inel mic și negru cu un punct alb**, în marginea saltelei, părea un ochi: șters.
- **Lumina**: uscat, cifrele comune, puțin mai închis (`lumina=0.86`), fiindcă roba e deschisă la culoare. Pe ploaie, cifrele lui Vale, cu puțin mai mult rece (`SUB_NORI`): cele comune îi făceau pielea vânătă și roba verzuie.

**De știut:**
- Când e și Bram în grup, cotul lui ridicat ascunde cădelnița: acoperă cam 35% din Elian în pădure și 30% pe câmp. Fața și mâinile rămân libere.
- Pătura cu care a dormit nu se vede, ca în imaginea de seară.

### Lângă imaginea de seară, în cifre

Între paranteze, valoarea de seară.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| dimineața | 0,30 (0,32) | 0,14 (0,15) | 0,20 (0,48) | 85 (87) |
| dimineața, pe ploaie | 0,25 (0,21) | 0,13 (0,12) | 0,12 (0,31) | 73 (67) |

Credite: **4** (împreună cu Roderick, 8 din 10). Registrul: `_teste/revizie/implementare/credite_dimineata.md`.

### Promptul, uscat (`elian_dimineata_gpt_1.png`)

```text
Paint one character sprite for a story game: Brother Elian at a camp in the woods, just before sunrise, kneeling on his bedroll at his morning prayer. Wide 3:2 picture, fully transparent background. It is the companion of image 1: the same man on the same bedroll, a few hours later, painted by the same hand. In the game it is laid exactly over image 1, so the bedroll must be exactly the same and in exactly the same place.

WHAT EACH REFERENCE IS FOR
Image 1 is the finished picture that is continued. Take from it the painting technique (finely painted, crisp woven cloth in fine relief, separate strands of hair), the man, his size, his robe, the bedroll and the very low side camera just above the ground. His pose there, sitting cross-legged with a cup of tea, is the evening's pose: do NOT repeat it.
Image 2 is the same man asleep on the same bedroll. Take from it only his closed eyes and his calm.
Images 3 and 4 are his face. The painted man must be recognisably him: a slim man in his thirties, long straight nose, high cheekbones, narrow strong jaw, straight dark brows, short light-brown stubble with a thin moustache, wavy chestnut-brown hair. Image 4 shows the angle to use, the head turned three-quarters to the left and a little bowed, and how the raised hood of his own robe frames the face.
Image 5 is his clothing, for the details: a long patched oatmeal wool robe with a frayed hooded shoulder cape and wide frayed sleeves over narrow grey undersleeves, stitched grey-brown patches, a long dark blue stole edged with gold braid with a small gold diamond embroidered on the chest, a rope belt with two tassels.
Image 6 shows him on another morning, with the hood up and his small brass censer on its chains. Image 7 is that censer, enlarged: a round brass bowl on a small round foot, a domed pierced lid with a little knob, three thin brass chains. Take only the censer from image 7.
Image 8 is the clearing where he kneels, at this very hour. Take from it ONLY the light: its colour, its softness, how dim it is. Nothing of it is painted.

POSE
He kneels where he sat in image 1, a little right of the middle of the mat: on both knees, sitting back on his heels, his back straight and quiet, his shoulders easy. Body and head are turned three-quarters to the LEFT of the picture, as in image 1; his two knees, close together under the robe, point to the lower left.
His hands are joined in prayer before his chest: the two palms lie flat against each other, the fingers straight, close together and pointing up, the fingertips a hand's breadth below the chin, the thumbs against the breastbone. We see the back of his left hand, the one nearer to us, with its four fingers and thumb, and behind its edge only the fingertips of the right hand. Exactly two hands, five natural fingers each. Each wrist comes out of its own narrow grey undersleeve and its own wide frayed sleeve; the wide sleeves hang from the forearms in soft folds.
The hood of the robe is UP over his hair, its frayed edge framing the whole face; a few wavy chestnut locks fall on the forehead. His head is a little bowed, both eyes closed, the lips shut, the brow smooth: calm, gathered, at peace, a prayer he has said every morning for years.
The robe hides his folded legs completely and spreads round him on the blanket in soft folds with its frayed hem; no boots are seen. The blue stole falls down his chest, over his thighs and over his knees onto the blanket; the rope belt is tied at the waist and its two tassels rest on the stole.

THE CENSER
On the blanket before his knees, to the left of him and clear of the robe, stands his small brass censer, upright on its little foot, exactly as in images 6 and 7. With its knob it is about as high as his two joined hands. Its thin chains lie gathered beside it on the blanket in one small loose heap. One single thin thread of pale grey smoke rises from the pierced lid almost straight up, softly waving, as high as his chest, and fades there. Between the smoke and his robe there is clear empty space.

THE BEDROLL, the same as in image 1
The same oblong oatmeal-and-grey wool mat with its frayed edge, in exactly the position, size and perspective of image 1: a thin flat trapezoid across the whole width of the picture, its long front edge a straight horizontal line along the bottom. On it, lying flat, the same dark blue-grey wool blanket with the narrow dull-gold woven border. At the RIGHT end the same rolled grey wool pillow tied with a plain cord, its round spiral end towards us, in the same place and of the same size. The left third of the mat is empty.

LIGHT: THE HOUR BEFORE SUNRISE, NO FIRE
The camp fire has burnt out. The only light is the open sky before sunrise: soft, cool, grey with a breath of blue, almost without shadows, the same on every side of him. It falls from above, so the upper surfaces are a little lighter, and the folds and undersides a little darker, with soft edges. His skin is natural and a little pale in it, the robe a quiet grey-beige, the stole a muted dark blue, its braid a dull gold, the brass dull and quiet.
Behind him, low over the horizon, the sky has begun to turn pale peach. So only the uppermost edges, seen against that sky, carry a thin pale peach-gold rim: the top of the hood, both shoulders and the round of the back, the upper edges of the sleeves, the knob of the censer, the top of the rolled pillow. It is very narrow and very pale, never orange.
Image 1 was first painted by a camp fire; do not bring that light back. No orange or red glow from the front, from the left or from below, no warm light on the face, the hands or the robe, no glowing embers in the censer, no strong blue rim, no hard sunlight, no cast shadows. The picture is dim and quiet, as dark as image 1 and clearly darker than an ordinary day, yet everything in it is easily read.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture, as in image 1. The man is exactly as large as in image 1: his face, from the hair on the forehead to the chin, is as high as there, and with the hood his head, from the top of the hood to the chin, is a little more than one fifth of the picture's height. Kneeling, he is taller than he sat: the top of the hood stands at about nine tenths of the picture's height, and the strip above it stays empty and transparent. Do not enlarge him to fill the picture. Nothing is cut off.

NOT IN THE PICTURE
No fire, no cup, no book, no beads, no ground, no grass, no shadow on the ground, no scenery, no second person, no text, no letters, no frame, no halo, no glow around the figure, no cloud of smoke. Clean hard edges against full transparency.
```

### Promptul, pe ploaie (`elian_dimineata_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of Brother Elian kneeling on his bedroll at his morning prayer, just before sunrise; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat with its frayed edge, the dark blue-grey blanket with its narrow gold border, the rolled grey pillow with its cord, his kneeling body, his knees under the robe with its frayed hem, his forearms in the wide oatmeal sleeves with the narrow grey undersleeves, his two hands joined palm to palm with the fingers pointing up, the size, turn and tilt of his head, his face with both eyes closed and the lips shut, the dark blue stole with the gold diamond, the rope belt with its two tassels.

WHAT CHANGES
1. Over his robe he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, the same cloak he wears in image 2: stitched hems, a short shoulder cape, closed at the throat with a small brown leather strap and buckle. The hood of the cloak is UP over his head in the place of the robe's own hood, which is no longer seen; it lies close to the head, no bigger than the hood in image 1, and its edge frames his face: the whole face is still clearly seen, and a few wavy chestnut locks, now damp, fall on the forehead. The cloak falls over both shoulders, the upper arms and the back, and lies in heavy folds on the mat behind him, between him and the pillow; the pillow stays fully visible. In front it is open from the throat down, so that both forearms with their wide oatmeal sleeves, the joined hands, the stole on the chest with the gold diamond, the rope belt with its tassels and the robe over his knees stay visible exactly as in image 1.
2. Everything is wet: small round water drops and a dull wet sheen on the waxed cloak; darker damp wool on the robe, the blanket, the mat and the pillow.
3. LIGHT: THE SAME EARLY HOUR UNDER RAIN CLOUDS, NO FIRE. Image 5 is the clearing at this very hour: take from it ONLY the light. It is grey, flat and cold, the same on every side, and falls from the clouds above. No peach and no gold light anywhere: only the uppermost edges carry a thin pale grey rim, the top of the hood, the shoulders, the back, the top of the pillow. No fire, no orange, no warm light on the face or the hands; the skin is natural and pale. The picture is a little darker and colder than image 1, yet everything in it is easily read.

Image 2 is the same man in the same cloak on an earlier evening, sitting cross-legged with a cup: take from it only the cloak with its hood, shoulder cape, stitching and buckle, and how wet cloth looks. His pose there and the cup must NOT appear. Images 3 and 4 are his face and his clothes, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean edges; the strip above his hood stays empty. The left part of the blanket lies bare: no censer, no chains, no smoke. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text, no frame, no glow around the figure.
```
