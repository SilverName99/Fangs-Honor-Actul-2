# Arcașa la foc: rețeta (24 decembrie 2026)

**Locul 6**: în fața focului, în stânga, pe jumătate din spate, întorsă spre foc. Se uită de-a lungul unei săgeți, ridicată spre lumină, să vadă dacă e dreaptă; tolba și arcul sunt lângă ea.
**Doarme** ghemuită pe o parte, cu fața la noi și capul în stânga, cu mâinile sub obraz și coada căzută în față; tolba și arcul, la picioare. Focul e dincolo de ea, în dreapta: marginea caldă e pe partea aceea, spatele e în lumina rece a nopții.

Felul de lucru e cel de la Elian (`../README.md`). Aici e doar ce diferă.

## Cum arată din spate (pentru imaginile viitoare)

Nu exista nicio imagine cu spatele ei; s-a construit după `Surse/Satuc/oameni/arcasa.png`. De acum, așa e:
- **Părul**: roșu-arămiu, strâns de la tâmple și din creștet în șuvițe răsucite, prinse într-o singură coadă groasă, drept pe mijlocul spatelui, până la brâu; legată jos cu un șnur maro înfășurat, cu un smoc lung la capăt. Fire scăpate la ceafă și la tâmplă. Urechea e descoperită.
- **Tunica**: albastru închis, matlasată în dungi drepte, de sus până jos; guler ridicat, tivit; fără cusătură pe mijloc și fără semn pe spate (căluțul auriu e doar pe piept, în stânga). Strânsă de brâu, apoi evazată, până sub șolduri, cu tiv cusut.
- **Umerii**: mânecile scurte sunt prinse cu șnur gros de piele maro, șase-șapte ochiuri în arc, de la guler spre subraț.
- **Mânecile** de in de culoarea ovăzului ies până la cot; apărători de piele maro, legate cu șnur pe partea dinafară.
- **Brâul** lat, maro, fără cataramă la spate; o punguță mică pe șoldul stâng. Pantaloni maro; cizme înalte cu manșetă răsfrântă și curea cu cataramă la gleznă.
- La foc nu poartă tolba, cureaua ei sau geanta: tolba stă pe saltea, cu cureaua desfăcută.
- **Pe ploaie**: mantaua cenușiu-maronie cerată a celorlalți, cu pelerină scurtă pe umeri. Gluga lasă la vedere tâmpla, urechea și profilul; coada iese din glugă pe sub ureche și cade peste umărul dinspre noi.

**Salteaua ei**: pâslă de culoarea paiului, tivită cu ață deschisă; pe ea, o pătură de cai cenușiu-crem cu dungi albastru închis și ruginii; perna, o pătură cenușie făcută sul, cu o curea de căpăstru cu cataramă mică de bronz. Aceeași pătură în dungi o învelește când doarme.

## Referințele, în ordinea trimisă

Modelul: GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1024`, `background: transparent`; 2 credite bucata. Referințele, pe fond neutru (70, 74, 85). Ale lui Vale n-au fost întoarse în oglindă: și la el focul e în dreapta, iar perna în stânga.

| Imaginea | Referințele |
|---|---|
| sta | Vale `sta.png`; `arcasa.png` întreagă; fața ei, decupată din `arcasa.png` (215, 0, 465, 400) și mărită de 4 ori |
| sta ploaie | „sta” cu capul corectat; Vale `sta ploaie.png`; fața ei |
| doarme | „sta” cu capul corectat; Vale `doarme.png`; `arcasa.png` întreagă; fața ei |
| doarme ploaie | „doarme” cu capul corectat; Vale `doarme ploaie.png`; „sta ploaie” (mantaua); fața ei |

„sta” și „doarme” cu capul corectat se refac cu `arcasa_tabara.py --referinte FOLDER`.

## Ce s-a păstrat și de ce

Toate patru, de la prima încercare; reluarea n-a fost nevoie.
- `arcasa_sta_gpt_1.png`: spatele, coada, mâinile și lumina de dincolo de ea, cum erau cerute; pensula lui Vale.
- `arcasa_sta_ploaie_gpt_1.png`: cade peste „sta” la 0–1,5 pixeli (din 2048); profilul și coada se văd și cu gluga pusă.
- `arcasa_doarme_gpt_1.png`: aceeași saltea; fața e clar a ei.
- `arcasa_doarme_ploaie_gpt_1.png`: cade peste „doarme” la 0,3–2,6 pixeli (din 2048), adică sub un pixel la mărimea din joc.

**Abateri mici, lăsate așa:** în tolbă se văd patru săgeți, nu cinci (cu cea din mână sunt cinci); mâna dreaptă ține săgeata de departe și stânga la pană, invers decât s-a cerut, dar firesc; arcul de la „doarme” e cu vreo 15% mai scurt decât cel de la „sta”; dungile păturii sunt și în lung, nu doar în lat.

## După generare: `../unelte/arcasa_tabara.py`

1. capul la 93%, la „sta” și la „doarme” (ieșise puțin mare lângă al lui Vale); cele de ploaie s-au generat din imaginile corectate;
2. decupajul curățat și așezarea, cu funcțiile lui Elian; salteaua ei în originale: „sta” 11–2036, jos 1010; „doarme” 9–2039, jos 1008;
3. extremele de culoare potolite, dar mai puțin decât la Elian: ea stă cel mai aproape de foc;
4. „doarme”, puțin mai întunecată (era mai luminoasă decât a lui Vale); capătul saltelei departe de foc, puțin umbrit; la „sta”, țesătura foarte ușor ascuțită.

Planșele le face `../unelte/planse_arcasa.py`.

## Lângă Vale, în cifre

Între paranteze, valoarea de la Vale, la aceeași imagine. Claritatea e măsurată altfel decât în tabelul lui Elian (media marginilor, Sobel), deci se compară doar pe rând.

| | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| sta | 0,26 (0,28) | 0,13 (0,15) | 0,41 (0,48) | 76 (81) |
| sta ploaie | 0,19 (0,18) | 0,11 (0,11) | 0,26 (0,26) | 59 (61) |
| doarme | 0,27 (0,27) | 0,14 (0,13) | 0,46 (0,52) | 83 (70) |
| doarme ploaie | 0,23 (0,24) | 0,12 (0,12) | 0,31 (0,36) | 67 (53) |

La „sta” saturația e mai mică fiindcă o vedem din partea nopții, în tunică albastră. La „doarme”, claritatea e mai mare din cauza dungilor păturii și a împletiturii.

Credite: **8 din 10**. Registrul: `_teste/revizie/implementare/credite_tabara_arcasa.md`.

## Prompturile, întregi

### sta

```text
Paint one character sprite for a story game: a young archer sitting on her own bedroll at a camp fire, at night, seen half from behind. Wide 2:1 picture, fully transparent background.

WHAT EACH REFERENCE IS FOR
Image 1 is only the model for HOW to paint and frame: the same painting technique (finely painted, crisp woven cloth, leather and separate strands of hair), the same night, the same oblong mat lying horizontally across the whole width of the picture, the same very low side camera just above the ground, the same scale of figure and mat. The dark-haired man in image 1 is somebody else: he, his clothes, his pose and his red-brown fringed blanket must NOT appear.
Images 2 and 3 are the archer: her face, hair, build and clothes. She is a slim, wiry young woman of twenty with copper-red hair in one thick braid with loose strands, freckled fair skin, straight brows, grey-green eyes, a straight nose, a stubborn chin. Clothes: a dark blue quilted tunic with vertical stitched channels, a stand-up collar and short sleeves laced on at the shoulders with thick brown leather cord; oatmeal linen sleeves under it; brown laced leather bracers; a brown leather belt; brown trousers; high brown leather boots with a turned-down cuff and a buckled strap.

POSE
She sits on the RIGHT half of the mat and is turned three-quarters AWAY from us and to the RIGHT, towards a low camp fire that burns outside the picture, beyond her, on the right. So we look at her from behind her right shoulder: we see her whole back, the nape and collar, her right shoulder and right arm. The thick copper braid hangs straight down the middle of her back to the belt. Of her face we see only the lost profile at the right edge of the head: the ear, the freckled cheek-bone and jaw, the lashes, the tip of the nose; no front view, not looking at us. Her right leg, nearer to us, is folded flat on the mat; the other knee is raised beyond it on the right, the boot standing on the mat. Her back is a little bent, relaxed.
With both hands she holds one arrow up in front of her face, level, pointing to the right and slightly up: the fingertips of the right hand hold the feathered end close to her cheek, the fingertips of the left hand hold the shaft further out. She looks along it against the firelight to see whether it is straight: a quiet evening habit. Exactly one straight thin arrow, two hands with five natural fingers each. She does not hold a bow and is not shooting.
On the empty LEFT half of the mat lie her things: her brown leather quiver, lying on its side with five more arrows with cream-white feathers, its strap loose beside it; and her long wooden bow with the wrapped grip, lying flat along the front edge of the mat, from the left end almost to her hip. She wears no quiver, no bag and no straps across her back.

HER BEDROLL (her own, different from image 1)
An oblong straw-coloured felt mat with a plain stitched edge, in exactly the position, size and perspective of the mat in image 1: a thin flat trapezoid across the whole width, its long front edge a straight horizontal line along the bottom of the picture, its back edge only a little higher, seen almost from the side. On the mat lies a woven horse blanket with narrow cross stripes of cream-grey, dark blue and rust, worn thin at the edges, without fringes. At the LEFT end of the mat lies her pillow: a second horse blanket, plain grey, rolled, held by a brown leather bridle strap with a small bronze buckle, its round spiral end towards us, the same size as the roll in image 1.

LIGHT
Night. The fire is BEYOND her on the right, so she is lit from the far side. A strong warm orange edge of firelight runs along the right contour only: brow, cheek-bone, tip of the nose and lashes, both hands, the arrow, the inner side of the forearms, the raised knee and shin, the right shoulder, the right edge of the braid with glowing loose strands. The part of the mat and blanket to the right of her and beyond her is warm; its near edge is cool.
Her back, the left side of her head, the near leg, the bow and the quiver are in soft, dim, cool blue night light, with a thin cool blue rim along the left contour of hair, shoulder and back. But this shaded side is clearly readable, never a black silhouette: the copper of the braid, the blue cloth with its quilting, the lacing, the weave of the blanket are all well seen, about as bright as the shaded waistcoat and trousers of the man in image 1.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture; the top of her hair almost reaches the top. Her head is not larger than the head in image 1. Nothing is cut off.

NOT IN THE PICTURE
No fire, no ground, no shadow on the ground, no scenery, no second person, no text, no frame, no glow around the figure. Clean hard edges against full transparency.
```

### sta ploaie

```text
Edit image 1. It is the finished picture of a young red-haired archer sitting on her bedroll at night, seen half from behind; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the striped blanket, the rolled pillow with its strap, the quiver with its arrows and its strap, the long bow, her seat, both legs and boots, her raised arms, bracers and both hands, the arrow, the tilt of her head, her lost profile with the freckled cheek and the lashes.

WHAT CHANGES
1. Over her clothes she now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, like the one in image 2: stitched hems, a short shoulder cape. We see it from behind: it covers her back and both shoulders and falls in heavy folds from the shoulders down to the mat, where its stitched hem lies around her seat. The hood is UP over her hair, only a little larger than her head; its front edge lies just behind her temple, so that the profile stays clearly seen from us: the freckled cheek-bone, the lashes, the brow, the tip of the nose, the jaw, with a few loose copper strands. The thick copper braid comes out of the hood below the ear and falls forward over her right shoulder, the one nearer to us, down over the cloak to the elbow, so that its copper colour is still well seen. The cloak falls back from her raised right arm: the elbow with the oatmeal sleeve, the forearm with the laced bracer, both hands and the arrow stay free and visible, and so do the raised knee, the folded leg and the boot.
2. Everything is wet: small water drops and a dull wet sheen on the cloak, on the leather of the quiver, the boots and the bow; darker damp wool on the trousers, the blanket, the mat and the pillow.
3. The light is the light of image 2: the fire is weak, so the whole picture is darker, cooler and less saturated than image 1; only a thin, dull warm edge of the fire beyond her on the right is left on the cheek, the hands, the arrow, the knee and the shin, with a thin cold blue-grey rim on the left. The cloak on her back is clearly readable, folds, seams and drops, never a black silhouette.

Image 2 (another man, on a red-brown blanket) is only the model for what a rain version looks like: the cloak, the drops, the darkness and the cold colour. He, his clothes, his pose and his blanket must NOT appear. Image 3 is the archer's face and hair, to keep the likeness.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean edges. No falling rain, no puddles, no ground, no fire, no shadow on the ground, no second person, no text.
```

### doarme

```text
Image 1 is the finished picture of a young red-haired archer sitting on her bedroll at night, by a fire that burns outside the picture, beyond her, on the right. Paint its companion picture: the same young woman, later the same night, asleep on the same bedroll, painted by the same hand. In the game it takes the place of image 1, so the bedroll must be exactly the same and in exactly the same place.

KEEP FROM IMAGE 1
The mat: the same straw-coloured felt mat with its stitched edge, at the same position, size and perspective, across the whole width of the picture, its front edge on the same line at the bottom. On it the same worn horse blanket with cross stripes of cream-grey, dark blue and rust. At the left end the same grey rolled blanket with the brown leather strap and small bronze buckle, now a little flattened under her head. The same clothes, the same quiver with its arrows and the same long bow. The same painting technique: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.

POSE
She sleeps curled up on her side, FACING US, as young people sleep: the head at the LEFT end on the rolled blanket, the knees drawn up towards us, the back towards the fire. She is slim and takes only the left two thirds of the mat. Her face is turned to us, a little tilted on the pillow: both eyes closed with copper lashes, lips closed and soft, freckles over nose and cheeks, brows relaxed; peaceful. Both hands lie together under her chin, natural, with the laced bracers and the ends of the oatmeal sleeves. The thick copper braid has fallen forward over her shoulder and lies in front of her on the blanket. We see the collar and shoulder of the dark blue quilted tunic with its brown lacing. A second horse blanket, the same weave with the same cream-grey, dark blue and rust stripes, covers her up to the shoulder; under it we can follow the shoulder, the waist, the rounded hip, the drawn-up knees; it falls in soft folds onto the mat in front. The toes of her brown boots peep out from under it.
On the free RIGHT third of the mat, by her feet, lie her things, put down with care: the brown leather quiver with its cream-feathered arrows, lying on its side, and in front of it the long wooden bow, lying flat along the front edge of the mat at the right end, partly in front of the blanket; both wholly on the mat.
Her body rises only a little above the mat, about as much as the sleeping man in image 2; the upper half of the picture is empty and transparent.

LIGHT
Night, as in image 1. The fire is beyond her, on the right: a strong warm orange edge runs along the upper contour of the hair, the shoulder, the hip and the knees, and warms the right end of the mat, the quiver and the bow. Her face and the side of the blanket turned to us are in soft, cool, dim night light, but clear and easily read, never dark: a little warm light given back by the blanket lies on her cheek, nose and hands. A thin cool blue rim on the left side of the hair and of the pillow.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 (another man asleep under a red-brown blanket) is only the model for framing and scale: the very low side camera, the size of the head on the pillow, the height of the sleeping body in the picture, how the blanket falls. He, his clothes and his red-brown fringed blanket must NOT appear.
Images 3 and 4 are the archer. The sleeping woman must be recognisably her: twenty years old, slim, freckled fair skin, straight brown brows, a straight nose, full calm lips, a firm rounded chin, copper-red hair parted near the middle, one thick braid, loose strands at the temples.

Fully transparent background with clean edges. No ground, no shadow on the ground, no fire, no scenery, no second person, no text.
```

### doarme ploaie

```text
Edit image 1. It is the finished picture of a young red-haired archer asleep on her side on her bedroll at night; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the striped blanket spread on it, the rolled pillow with its strap and buckle, the quiver with its arrows and its strap, the long bow, the length and height of her sleeping body, her head and its tilt, her face with both eyes closed, the freckles, the calm lips, her two hands under her cheek with the laced bracers.

WHAT CHANGES
1. The striped blanket that covered her is gone. In its place her long heavy hooded rain cloak of dark grey-brown waxed canvas, the same cloak she wears in image 3, covers her from the neck to the feet, over the boots, which are now hidden under it. It follows the same body underneath: the same shoulder, waist, rounded hip, drawn-up knees and feet; it falls in heavy soft folds, and its stitched hem lies along the front of the mat, so that the mat's edge and a little of the striped lower blanket are still seen under it. The hood is UP over her hair and frames her face; the whole face is still clearly seen, with a few copper locks at the forehead and temple. The copper braid still comes out of the hood and lies in front of her in the same place, on top of the cloak. The hands, the bracers and the end of the oatmeal sleeve stay outside, in the same place.
2. It is wet: small round water drops and a dull wet sheen on the waxed cloth, on the quiver and the bow; the pillow, the lower blanket and the mat are a little damp and darker.
3. The light is the light of image 2, but the fire is weak and burns beyond her, on the right: a little darker, cooler and less saturated than image 1; a thin dull warm edge along the upper contour of the hood, the shoulder, the hip and the knees and on the quiver, a cool blue-grey night rim on the left and from above. Her face stays in soft cool shade, clearly and easily read, with a trace of warm light on the cheek.

Image 2 (another man asleep) is only the model for what the rain version of a sleeping figure looks like: the waxed cloth, the drops, the folds, the darkness. He, his pose and his bedroll must NOT appear. Image 3 is the archer sitting in the same cloak: take the cloak, its hood, stitching and cloth from there. Image 4 is her face, to keep the likeness.

Same painting technique as image 1: crisp, finely painted cloth with fine relief, separate strands of hair.
Fully transparent background with clean edges; the upper half of the picture stays empty. No falling rain, no puddles, no ground, no shadow on the ground, no fire, no second person, no text.
```
