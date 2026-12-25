# Dimineața la tabără: rețeta (25 decembrie 2026)

Cerut de autor pe 25 decembrie: câte o imagine de dimineață pentru fiecare, diferită de cea dinainte de culcare. Pe pagina „Dimineața” jocul arăta imaginea de seară, doar răcită: aceeași poziție, cu lumina focului pe ea.

**Gata toți șase**, uscat și pe ploaie: douăsprezece imagini, fiecare de la prima încercare, 24 de credite. Planșele lor: `planse/<cine>_dimineata.jpg` (Tessa: `arcasa`). Fiecare își are partea în `RETETA.md`-ul lui, la „Dimineața”; a lui Vale, pe uscat, e aici.

Ce face fiecare dimineața e **propus de Claude**:

| | uscat | pe ploaie |
|---|---|---|
| Vale | își strânge cureaua cizmei, încă adormit | la fel, cu gluga pe cap |
| Fratele Elian | se roagă în genunchi, cu cădelnița mică în față | la fel, sub manta, fără cădelniță |
| Finn | se întinde și cască | la fel, cu mâinile scoase din manta |
| Roderick | într-un genunchi, își strânge ranița | la fel, cu gluga pe cap |
| Bram | cu spatele la noi, își leagă basmaua | își trage gluga peste basma |
| Tessa | își împletește coada | își leagă capătul cozii, scoasă din glugă |

## Pe scurt, pașii

1. **Referințele**, din unealtă: `D.referinte(...)` din `unelte/dimineata_tabara.py`. Scoate focul din „sta” și „doarme” și le așază jos, pe o pânză de mărimea cerută modelului.
2. **Generarea**: GPT Image 2.6, `quality: high`, `resolution: 2k`, `background: transparent`, 2 credite. Promptul întreg e la sfârșit; se schimbă poziția, salteaua și fața, lumina rămâne.
3. **Imaginea finită**: `D.finit(...)`. Decupajul, așezarea, lumina zorilor și dunga palidă a zării sunt aceleași la toți.
4. **De privit**: `D.vezi(...)` (seara și dimineața, la aceeași scară, cu cifrele), apoi `tabara_noua.py zori` (toți în zori, ca în joc).

Fiecare om are fișierul lui, `unelte/dimineata_<cine>.py`; modelul de fișier e la începutul lui `dimineata_tabara.py`.

## Lumina

Paragraful care a mers, același pentru toți (doar „him” și ce are pe muchii se schimbă):

```text
LIGHT: THE HOUR BEFORE SUNRISE, NO FIRE
The camp fire has burnt out. The only light is the open sky before sunrise: soft, cool, grey with a breath of blue, almost without shadows, the same on every side of him. It falls from above, so the upper surfaces are a little lighter, and the folds and undersides a little darker, with soft edges. His skin is natural and a little pale in it, the linen is grey, the leather a quiet brown, the wool a muted red-brown.
Behind him, low over the horizon, the sky has begun to turn pale peach. So only the uppermost edges, seen against that sky, carry a thin pale peach-gold rim: the top of the hair, the shoulders and the round of the back, the top of the raised knee, the top folds of the thrown-off blanket and of the pillow. It is very narrow and very pale, never orange.
Image 1 was first painted by a camp fire; do not bring that light back. No orange or red glow from the front, from the right or from below, no warm light on the face, the hands or the boots, no strong blue rim, no hard sunlight, no cast shadows. The picture is dim and quiet, as dark as image 1 and clearly darker than an ordinary day, yet everything in it is easily read.
```

Au ajutat trei lucruri: focul scos din toate referințele, nu doar interzis în cuvinte; luminișul din zori trimis ca referință doar pentru lumină; și muchiile unde stă dunga palidă, numite una câte una.

## Mărimile

| | pânza cerută modelului | imaginea finită |
|---|---|---|
| lățimea | 2048 | 1774 |
| salteaua | de la 12 la 2036 | de la 11 la 1762 |
| marginea ei din față | cu 14 pixeli mai sus de jos | cu 13 pixeli mai sus de jos |
| înălțimea | 1024, 1152, 1360 sau 1536 | cât are nevoie omul: de la 887 la 1330 |

- Cu „sta” deja așezată jos pe pânză, salteaua a ieșit la Vale exact pe aceiași pixeli, iar capul cam la fel de mare ca seara, fără nicio corectură (urechea: 53 de pixeli, față de 49; de la lobul ei la vârful nasului: 108, față de 114).
- În prompt ajută să se spună cât de înalt e capul (la 1152: o cincime din înălțime) și cât rămâne gol sus („do not enlarge him to fill it”).
- La Vale, 887 ajunge: aplecat, e mai scund decât seara. Unealta alege singură înălțimea; la 1024 lățime, cum intră în joc, iese un multiplu de 4.

## Vale: referințele, în ordinea trimisă

Toate pe fond neutru (70, 74, 85), cu focul scos.

| | la ce |
|---|---|
| 1. `sta.png`, pe pânza de 2048×1152 | tușa, omul, mărimea, salteaua |
| 2. `doarme.png`, la fel | doar pătura care îl învelește |
| 3. `Vale_Portret.png` | fața (e decupată din `Vale Lightfinder normal`, din Actul 1) |
| 4. `Vale Lightfinder trist` | ochii în jos |
| 5. `Vale A pose fata` | hainele, cizmele |
| 6. `padure_zori.png`, bucata din mijloc | doar lumina |

## Ce a ieșit și ce s-a îndreptat

Din prima încercare, păstrată (2 credite din 4): mâinile au câte cinci degete, fiecare cu brațul ei; o singură curea, cu o cataramă; două picioare, două cizme; fața e a lui. Cureaua de la gleznă e abia schițată în desenul din Actul 1; aici se vede bine.

Din cod, fără credite:
- **Prea cald și prea luminos** lângă solul din zori, deși singur părea rece. Lumina de pe pietrele cenușii din fundal, măsurată, are roșul mai mic și albastrul mai mare: atât s-a mutat și imaginea, iar luminozitatea a coborât puțin.
- **Dunga de pe păr ieșise arămie**: făcută piersicie și palidă. Pe părul negru e mai slabă, altfel la mărimea din joc părea castaniu.
- **Pielea se făcuse prea cenușie** după răcire: culorile stinse, puțin mai vii.
- **Țesătura**, puțin mai clară.

| lângă imaginea de seară | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| seara | 0,28 | 0,15 | 0,48 | 80 |
| dimineața | 0,26 | 0,14 | 0,16 | 71 |

În tabără, aplecat, avea nasul și bărbia chiar peste capătul în spirală al pernei lui Finn: părea că își ține fața în sulul altuia. S-au mutat puțin locurile, nu imaginile: Finn cu 18 pixeli la dreapta, Vale cu 12 la stânga. Seara și la somn, la fel de bine ca înainte. Când e și Tessa în grup, ea îi acoperă o parte din pătura aruncată; pe el, nu.

## De știut pentru ceilalți

- **Hainele albastre** (stola lui Elian, haina lui Roderick, tunica Tessei) rămân albastre și după ce se scoate focul; prima variantă a uneltei le făcea cenușii.
- **Părul arămiu al Tessei**: portretul ei se dă așa cum e, `(calea, False)`, altfel se face castaniu.
- **Cine are spatele în dreapta** (Elian, Roderick): `spre=(0.25, -1.0)`, ca dunga zării să cadă pe spate.
- **Fumul cădelniței**: la decupare dispare tot ce e aproape invizibil și orice bucată mică desprinsă; de verificat că firul de fum a rămas.
- **Luminozitatea de atins**: cam 0,92 din cea de seară, uscat; cam 1,2 din cea de seară, pe ploaie. O spune `D.vezi` și se potrivește cu `lumina=`.
- Cifrele comune (`USCAT`, `PLOAIE`) s-au încercat pe toți șase, cu imaginile de seară răcite puse în locul celor de dimineață.

## Pe ploaie

Se pornește din originalul uscat: `D.referinte(..., dimineata=originalul)` pregătește referințele, iar promptul e o editare, ca la „sta ploaie” din `README.md` („Edit image 1…”, ce rămâne, ce se schimbă).

**Ce a mers la Vale și la Tessa**, la amândoi din prima:
- originalul uscat se mută întâi sub nori, din cod (`sub_nori`, în `unelte/dimineata_vale.py`): fără dunga piersicie, rece și cenușiu. Modelul pune doar mantaua și apa, iar restul cade peste imaginea uscată la 1–3 pixeli din 2048;
- la finisare îi trebuie apoi foarte puțină lumină: `PLOAIE` din `dimineata_vale.py`. Cifrele comune, făcute pentru originale mai calde, l-ar face albastru.

Rețetele întregi: `vale/RETETA.md`, `arcasa/RETETA.md`. Paragraful de lumină care a mers:

```text
The light: the same early hour under rain clouds, no fire. Image N is the clearing at this very hour: take from it ONLY the light. It is grey, flat and cold, almost without shadows, the same on every side of him, and it falls from the clouds above. No peach and no gold anywhere: only the uppermost edges carry a thin pale grey rim, the top of the hood, the round of the back, the top of the raised knee, the top folds of the heap. No fire, no orange, no warm light on the face or the hands; the skin is natural and pale. The picture is a little darker and colder than image 1, yet everything in it is easily read, the folds, seams and drops of the cloak too: the cloak is never a black silhouette.
```

## În joc

Din 26 decembrie 2026, cu pachetul `DIMINEATA` (`_teste/revizie/runda2/ramuri/LIPIRE_DIMINEATA.md`): cum le arată jocul e scris în `../README.md`, la „Dimineața, fiecare la ale lui”.

- **Tonul** imaginilor de dimineață, găsit pe fundalurile din zori: uscat `(0.95, 0.97, 1.00)`, pe ploaie `(0.93, 0.97, 1.00)`. Sunt în `tabara_noua.py`: `TON_ZORI`, `TON_ZORI_PLOAIE`. Cel pe ploaie s-a privit din nou cu Vale și Tessa pe ploaie: rămâne.
- **Materialul lor e alb.** Cine rămâne în imaginea de seară e luminat în zori și de un material, `l.tare` = (1.02, 1.08, 1.2), din `TaberaNoptii.Etichete.cs`; imaginile de dimineață nu-l primesc.
- **Înălțimea** nu mai e mereu jumătate din lățime (`k_Inalt`): se ia din imagine. Salteaua rămâne pe același rând.
- **Fișierele pentru joc** le scrie `tabara_noua.py joc`: 1024 lățime și 512 înălțime la Vale și Tessa; la ceilalți, 1024 înălțime, cu rânduri goale deasupra, fiindcă Unity comprimă o imagine cu copii mai mici (mipmaps) doar dacă laturile ei sunt puteri ale lui 2.
- Planșele în zori se potrivesc cu jocul: comparate cu patru capturi, uscat și pe ploaie, culoarea oamenilor diferă în medie cu cel mult 2 trepte din 255.

## Refacere

```text
python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_<cine>.py                        cele două imagini ale unuia: vale, elian, finn, roderick, bram, arcasa
python -I -X utf8 Surse/Tabara/v3/unelte/tabara_noua.py zori [cine] [folder]        tabăra în zori, patru planșe
python -I -X utf8 Surse/Tabara/v3/unelte/planse_dimineata.py Vale FISIER.jpg        planșa pentru autor (cu „amandoua” la sfârșit: uscat și pe ploaie)
python -I -X utf8 Surse/Tabara/v3/unelte/planse_dimineata.py toti FISIER.jpg        toți șase: seara, dimineața, pe ploaie
python -I -X utf8 Surse/Tabara/v3/unelte/tabara_noua.py joc FOLDER                  imaginile pentru joc, cu cele de dimineață
```

Lumina ploii trece de la unul la altul: `PLOAIE` din `dimineata_vale.py` o folosesc și Tessa, Elian și Roderick, iar Bram o folosește pe a lui Finn. Cine o schimbă îi reface și pe ei.

## Promptul lui Vale, întreg (`vale_dimineata_gpt_1.png`)

```text
Paint one character sprite for a story game: a young man at a camp in the woods, just before sunrise, newly awake, sitting on his bedroll and tightening the strap of his boot. Wide 16:9 picture, fully transparent background. It is the companion of image 1: the same man on the same bedroll, a few hours later, painted by the same hand. In the game it is laid exactly over image 1, so the bedroll must be exactly the same and in exactly the same place.

WHAT EACH REFERENCE IS FOR
Image 1 is the finished picture that is continued. Take from it the painting technique (finely painted, crisp woven cloth and leather in fine relief, separate strands of hair), the man, his size, his clothes, the bedroll and the very low side camera just above the ground. His pose there, leaning back on his arms with the legs stretched out, is the evening's pose: do NOT repeat it.
Image 2 is the same man asleep on the same bedroll. Take from it only the red-brown wool blanket with the knotted fringe that covers him.
Images 3 and 4 are his face. The painted man must be recognisably him: lean, in his early twenties, thick tousled black-brown hair falling over the brow, straight dark brows, a long straight nose, a strong clean-shaven jaw, a few faint freckles. Image 4 shows his lowered eyes; image 1 shows his profile.
Image 5 is his clothing, for the details: the oatmeal linen shirt with rolled sleeves, the dark ragged waistcoat with stitched leather edges, the belts with the pouch at the hip, the brown trousers, the high brown leather boots with a broad turned-down cuff below the knee and soft creases at the ankle.
Image 6 is the clearing where he sits, at this very hour. Take from it ONLY the light: its colour, its softness, how dim it is. Nothing of it is painted.

POSE
He has just sat up. He sits on the LEFT half of the mat, a little to the right of the pillow, seen from the side, body and head in profile to the RIGHT.
The near leg, the one towards us, is raised: the knee up before his chest, the shin almost upright, the sole of that boot flat on the mat before him, near the middle of the mat, the toe pointing right. He bends well forward over this raised knee, his back round, and with both hands he pulls tight a narrow brown leather strap that goes once around the ankle of that boot and closes with one small plain buckle. The near arm passes on our side of the knee, and its hand, at the near side of the ankle, draws the loose end of the strap towards him. The far arm passes beyond the shin, and the fingers of that hand hold the buckle at the front of the ankle. Exactly two hands with five natural fingers each; every forearm leads clearly to its own elbow and its own rolled sleeve.
The far leg is folded and lies flat on the mat behind the raised one: its knee, low on the mat, points to the right and is seen beyond the raised shin; its boot is tucked back under the raised thigh. Two legs, two boots, no more.
His head is bowed over the knee, in clean profile to the right. His eyes look down at the boot, the lids heavy and half closed, the lips shut: still half asleep, quiet, not sad. His hair is more tousled than in image 1: pressed flat by the pillow at the back, standing up at the crown, with locks fallen over the brow.
The ragged skirts of the waistcoat spread round his hips on the mat; the belts and the pouch are as in image 1.

THE BEDROLL, the same as in image 1
The same oblong oatmeal wool mat with its stitched edge, in exactly the position, size and perspective of image 1: a thin flat trapezoid across the whole width of the picture, its long front edge a straight horizontal line along the bottom. On it, lying flat, the same red-brown wool blanket with its knotted fringe. At the LEFT end the same rolled oatmeal pillow with its leather strap, its spiral end towards us, in the same place and of the same size.
The second red-brown fringed blanket, the one that covers him in image 2, has just been thrown off: it lies in one soft, low, rumpled heap on the RIGHT half of the mat, beyond his boot, with a few big folds and a part of its knotted fringe falling towards us. The heap is lower than his raised knee and ends before the right end of the mat, which stays visible.

LIGHT: THE HOUR BEFORE SUNRISE, NO FIRE
The camp fire has burnt out. The only light is the open sky before sunrise: soft, cool, grey with a breath of blue, almost without shadows, the same on every side of him. It falls from above, so the upper surfaces are a little lighter, and the folds and undersides a little darker, with soft edges. His skin is natural and a little pale in it, the linen is grey, the leather a quiet brown, the wool a muted red-brown.
Behind him, low over the horizon, the sky has begun to turn pale peach. So only the uppermost edges, seen against that sky, carry a thin pale peach-gold rim: the top of the hair, the shoulders and the round of the back, the top of the raised knee, the top folds of the thrown-off blanket and of the pillow. It is very narrow and very pale, never orange.
Image 1 was first painted by a camp fire; do not bring that light back. No orange or red glow from the front, from the right or from below, no warm light on the face, the hands or the boots, no strong blue rim, no hard sunlight, no cast shadows. The picture is dim and quiet, as dark as image 1 and clearly darker than an ordinary day, yet everything in it is easily read.

FRAMING
The mat fills the whole width with a very small margin left and right, its front edge close to the bottom of the picture, as in image 1. The man is exactly as large as in image 1: his head, from the top of the hair to the chin, is as high as there, one fifth of the picture's height. Bent forward, he is lower than in image 1, so the upper quarter of the picture stays empty and transparent: do not enlarge him to fill it. Nothing is cut off.

NOT IN THE PICTURE
No fire, no smoke, no ground, no grass, no shadow on the ground, no scenery, no second person, no weapon, no text, no letters, no frame, no glow around the figure. Clean hard edges against full transparency.
```
