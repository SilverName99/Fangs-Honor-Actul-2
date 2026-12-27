# Dâmb și Zăbavă la tabăra de noapte (25 decembrie 2026)

De la Rast mai departe, grupul are un zimbrac și un cal. La tabără erau doar în vorbe. Aici sunt desenele lor, ca să se vadă lângă foc.

**De privit:** `_teste/revizie/runda2/ramuri/schite/ANIMALE_planse.jpg`. Acolo e tabăra întreagă cu trei, patru și șase oameni, în pădure și pe câmp, seara, noaptea și dimineața, cu focul aprins, fără foc și pe ploaie.

**În joc din 27 decembrie 2026** (pasul `6_01`), odată cu darul boierului: `Assets/Scripts/Sat/TaberaNoptii.Animale.cs` citește tabelul. Când plouă abia dimineața, după o seară uscată, desenele ude se pun peste cele uscate, prin ceața zorilor.

## Cine unde stă

- **Dâmb**, zimbracul, e culcat în dreapta, în spatele lui Elian și al lui Roderick, cu fața la foc. Șaua lungă e jos, lângă el.
- **Zăbavă**, murgul cu stea albă, stă în picioare în stânga, legat cu o funie de copac.

Amândoi sunt desenați sub oameni, deci nu acoperă pe nimeni, nici cu șase la foc. Sunt aceleași desene în pădure și pe câmp.

Când doarme, Dâmb stă puțin mai la dreapta și mai în spate decât treaz. Doar acolo i se vede toată fața, lângă perna lui Elian și deasupra sabiei lui Roderick, în nopțile când Roderick veghează. Își schimbă locul pe întuneric, deci nu se vede.

| Când | Dâmb | Zăbavă |
|---|---|---|
| seara | culcat, treaz, se uită la foc | treaz |
| noaptea, cu foc | doarme, cu botul pe pământ | doarme în picioare, cu o copită din spate sprijinită doar în vârf |
| noaptea, fără foc | rămâne în picioare: „fără foc, Dâmb nu se culcă” | doarme |
| vin lupii | se ridică: el îi simte primul | se trezește |
| dimineața | treaz | mai doarme |
| pe ploaie | coama și blana, ude | pe spinare, pătura albastră cu tiv auriu a regelui |

De ce mai doarme calul dimineața: oamenii se trezesc ascunși de ceața zorilor, dar ea e subțire la înălțimea capului lui, și i s-ar vedea capul sărind în sus.

## Șuvița roșie a birului

Zimbracul era promis orcilor și poartă în coamă o șuviță roșie. Jucătorul o taie sau o lasă. E un strat mic, care cade exact peste desenele de la țarc, peste chipul din interfață și peste cele de la tabără. E făcută din **smocul cozii din desenul autorului**, subțiat, vopsit în roșu și legat cu un șiret negru, deci are aceeași tușă. Desenele autorului nu s-au schimbat.

## Ce e în folder

| Unde | Ce e |
|---|---|
| `generate/` | cele trei foi pictate, neatinse |
| `damb/` | Dâmb: treaz, adormit și în picioare, uscat și ud; șaua; șuvița, pentru fiecare |
| `zabava/` | Zăbavă: treaz și adormit, uscat și pe ploaie; funia, pentru fiecare loc |
| `suvita/` | șuvița, peste desenele autorului, peste cele de la țarc (zi, amurg, noapte) și peste chip |
| `unelte/` | `animale_tabara.py` face imaginile și tabelul locurilor, iar cu `fete` spune dacă oamenii le acoperă fețele; `suvita.py` face șuvița |

## Cum s-au făcut

**Pictate**, cu GPT Image 2.6 (`quality: high`, `resolution: 2k`, `size: 2048x2048`, `background: transparent`), câte 2 credite foaia. Modelul e cel cu care s-au făcut și oamenii de la foc.

| Foaia | Ce e în ea | Referințele, în ordinea trimisă |
|---|---|---|
| `damb_foaie_gpt_1.png` | Dâmb culcat, treaz și adormit; șaua | zimbracul autorului, fără șa; zimbracul autorului, cu șaua; zimbracul adormit din noaptea țarcului (doar cum își strânge picioarele); Roderick `sta` (tușa și lumina) |
| `zabava_foaie_gpt_1.png` | Zăbavă treaz și adormit, uscat și pe ploaie | o foaie cu calul din „Grupul călare” și cu murgul din prima iesle; o foaie cu Vale `sta`, Vale `sta ploaie` și Dâmb |
| `damb_ploaie_foaie_gpt_1.png` | Dâmb ud, în toate trei felurile; șaua udă | foaia uscată, așezată din cod; Zăbavă pe ploaie |

**Din cod**, fără credite:
- **Dâmb în picioare**, uscat: e chiar desenul autorului („Majestic Reddish-Brown Ox Beast.png”), adus în lumina focului și a nopții;
- funia, umbrele, șuvița roșie;
- lumina: același desen merge la foc, fără foc și în zori, ca la oameni, iar jocul doar îl colorează.

**Încercate și lăsate deoparte:** blana udă făcută din cod (picăturile arătau ca fulgii de zăpadă) și firele de iarbă din fața lor (păreau așchii).

**Credite: 6 din 6**, trei foi, toate păstrate; a doua rundă, fără credite. Registrul: `_teste/revizie/implementare/credite_desene_ramase.md`.

## Provizorii

Numele (Dâmb, Zăbavă), locurile, mărimile și faptul că Dâmb nu se culcă fără foc sunt propuse de Claude. Locurile sunt în `unelte/animale_tabara.py`, la `LOC`; de acolo le ia și jocul, și planșele.

## Prompturile, întregi

### `damb_foaie_gpt_1.png`

```text
Paint THREE SEPARATE SPRITES for a story game on one fully transparent square sheet, stacked one under another with clear empty space between them, none touching another or the edge of the sheet:
TOP: a great beast resting awake on the ground at a night camp.
MIDDLE: the same beast, in the same place and at the same size, asleep.
BOTTOM, smaller: its saddle, taken off and set down on the ground.

WHAT EACH REFERENCE IS FOR
Image 1 is the beast itself, drawn by the author of the game: a zimbrac, an animal that exists only in this world. It must be recognisably THIS very animal: the heavy, muscular, humped body with a short rust-red coat; the cream lion-like mane that rises over the crown, the nape and the hump and thins out along the middle of the back; the cream beard that runs from the chin down the throat to the chest; the broad gentle face with a wrinkled brow, a pale cream muzzle with wide nostrils, small golden eyes and pointed drooping cow's ears; thick legs with long cream hair over dark brown cloven hooves; a rust-red tail ending in a big cream tuft. It has NO horns.
Image 2 is the same animal wearing its saddle. Take from it ONLY the saddle for the bottom sprite. In the top and middle sprites the beast wears nothing at all: no saddle, no halter, no bridle, no strap, no rope.
Image 3 only shows how such an animal folds its legs and lies when it sleeps. Do not copy its smooth rendering, its spiky mane, its colours or the grass.
Image 4 is only the model for HOW to paint and for the LIGHT: the same finely painted technique, crisp relief in leather and cloth, separate strands of hair; the same night darkness; a warm fire that burns outside the picture at the left; the thin cold blue rim at the right. The man, his clothes, his mat, his sword and his bag must NOT appear.

TOP, AWAKE
The beast lies on its belly, seen from the side and turned a little towards us, its head at the LEFT, its rump at the RIGHT, so that the whole length of the body is seen. Exactly four legs, all folded: the forelegs folded under the chest, the near knee pointing left with its hoof tucked back under the elbow; the hind legs folded along the belly, the near hind hoof resting flat on the ground in front of the haunch. The belly, the folded legs and the haunch lie heavily on the ground, all along ONE straight horizontal line at the bottom. The tail lies curled round the haunch, close to the body, its cream tuft on the ground. The head is held up, relaxed, its forehead a little lower than the top of the mane, turned three-quarters to the left, looking into the fire outside the picture; the golden eyes are half open and calm; the near ear is turned back, listening to the dark behind.

MIDDLE, ASLEEP
Exactly the same body, the same folded legs, haunch and tail, in the same position and size. Only the neck and head have sunk: the head lies low in front of the chest at the left, its chin resting on the ground beside the folded foreleg, both eyes closed, the ears hanging, the face at peace; the mane falls softly forward over the neck.

BOTTOM, THE SADDLE
The long saddle for two riders from image 2: tooled brown leather, two seats one behind the other with three raised ends, brass buckles and studs, under it the dark blue blanket with cream stripes and a cream fringe, behind the rear seat the rolled grey wool bedroll held by two straps. It stands on the ground by itself, seen from the side, front end at the left, the blanket folded under it and touching the ground along a straight line, the two stirrups lying on the ground in front of it, the girth straps folded over the seats; the brown leather saddlebag leans against its right end. Drawn at the same scale as the beast: with the bag a little less than half as long as the beast.

CAMERA
Far away and low, at the height of a sitting man's eyes: we see everything straight from the side, almost nothing from above.

LIGHT, THE SAME ON ALL THREE
Night. The low camp fire burns at the left, a few steps away. Warm orange light falls from the left and from low down on the face, the muzzle, the beard, the chest, the front of the mane and the folded knees, and fades along the flank; the haunch and the rear half lie in deep soft shadow. A thin cold blue night rim runs along the top of the mane, the back, the haunch and the tail. Everything is as dark, as warm and as contrasted as image 4; the red coat must never look as in daylight.

NOT IN THE PICTURE
No ground, no grass, no shadow on the ground, no fire, no smoke, no glow around the figures, no people, no horns, no text, no frame, no lines between the sprites. Clean hard edges against full transparency.
```

### `zabava_foaie_gpt_1.png`

```text
Paint FOUR SEPARATE SPRITES of one and the same horse for a story game, on one fully transparent square sheet, in a grid of two by two with clear empty space between them, none touching another or the edge of the sheet. The horse stands tethered at the edge of a night camp.
TOP LEFT: awake, on a dry night.
TOP RIGHT: asleep on its feet, on a dry night.
BOTTOM LEFT: awake, in the rain, under a blanket.
BOTTOM RIGHT: asleep on its feet, in the rain, under the same blanket.

WHAT EACH REFERENCE IS FOR
Image 1 is the horse. Left part: its whole body, painted by the same hand by day. Right part: its head, in its stall. It must be recognisably THIS horse: a light, strong riding horse, red-brown bay, with a black mane and forelock, a black tail, black lower legs, both HIND feet with a short white sock, dark hooves, a grey-black muzzle, dark gentle eyes, and on the forehead ONE small white diamond-shaped star and no other white on the face. The rider, his robe, the saddle, the saddle cloth, the bags, the bridle, the reins, the stall and the banner must NOT appear.
Image 2 is only the model for HOW to paint and for the LIGHT. Its first picture: the finely painted technique, the crisp relief, the separate strands of hair, the darkness of the night, a warm camp fire that burns outside the picture at the RIGHT, the thin cold blue rim at the left. Its second picture: how much darker, colder and wetter the rain pictures of this game are. Its third picture is the other animal of the same camp: the horse must look as if painted beside it. The man, his clothes, his mat and that beast must NOT appear.

THE SAME IN ALL FOUR
The horse is seen from the side, turned only a little towards us, its head at the RIGHT, its tail at the LEFT, the whole body from nose to tail and down to the hooves. It has exactly four legs, all clearly separate, each ending in one hoof; the hooves stand on ONE straight horizontal line at the bottom, the far ones only a very little higher. The body has the same size and the same place in its quarter in all four. No saddle. On its head only a plain brown leather halter: a noseband, a cheek strap and a strap behind the ears, with a brass ring under the chin; nothing hangs from the ring: no rope, no reins.

AWAKE (both left sprites)
It stands at rest on all four legs, the neck raised at an easy slope, the head a little above the back, looking to the right towards the fire; the eye open and calm, the ears forward.

ASLEEP (both right sprites)
It sleeps standing. The neck is lowered, the head hangs so that the ears are level with the back; the eye is closed, the ears droop to the sides, the lower lip is loose. The NEAR HIND LEG, the one on our side, rests: the hip on our side has dropped, the leg is loosely bent and its hoof is tipped, only the front tip of the hoof touching the ground. The other three legs are straight, with their hooves flat on the ground.

THE BLANKET (both bottom sprites)
Over its back, from the withers to the croup, lies a heavy woollen blanket in the king's dark blue with a narrow golden hem, hanging down on our side to the middle of the belly, tied in front of the chest with a brown leather strap. It is soaked through: darker towards the hem, with heavy soft folds and a few drops hanging from the hem. The coat is wet: darker, with a dull gleam and the short hair in fine streaks; the mane, the forelock and the tail hang in wet strands; small water drops on the back and on the blanket.

LIGHT
Night. The camp fire burns low at the right, five or six steps away, so the horse stands at the edge of its light: a warm orange edge along the face, the throat, the chest and the front of the forelegs, a little on the belly, fading quickly to the left; the barrel, the haunch and the hind legs are in deep shadow. A thin cold blue night rim runs along the top of the neck, the back, the croup and the tail. In the bottom sprites the fire is weaker: everything darker, colder and less saturated, as in the second picture of image 2. The bay coat must never look as in daylight.

CAMERA
Far away and low, at the height of the horse's belly: straight from the side, almost nothing from above.

NOT IN THE PICTURE
No ground, no grass, no puddle, no falling rain, no shadow on the ground, no fire, no glow around the figures, no tree, no people, no text, no frame, no lines between the sprites. Clean hard edges against full transparency, also between the legs.
```

### `damb_ploaie_foaie_gpt_1.png`

```text
Edit image 1. It is a finished sheet of four separate sprites of a story game: the same great beast, a zimbrac, lying awake (top), lying asleep (middle) and standing (bottom left), and its long saddle set down on the ground (bottom right). Make the RAIN VERSION of the whole sheet.

Everything that is not changed below stays exactly where it is on the sheet, with the same outline, size, pose and drawing: the four sprites in their four places; the beast's body, muscles, folded or standing legs, cloven hooves, tail, face, golden eyes open in the top and in the bottom left sprite and closed in the middle one, ears, pale muzzle; the saddle with its two seats and three raised ends, its straps, buckles, stirrups, striped blanket, rolled bedroll and bag. Nothing is added, nothing is taken away, nothing is turned. The beast has no horns and wears nothing.

WHAT CHANGES
1. The beast is soaked by hours of rain. Its cream mane, its beard, the long hair over its hooves and the tuft of its tail are heavy with water: the hair is gathered in thick pointed wet locks that lie closer to the body, with thin dark gaps between them, the colour of wet straw, no longer fluffy; a small drop hangs from some of the tips. The short rust-red coat is wet: darker, with a dull cold gleam on the back, the shoulders and the haunch, and fine wet streaks running down the flank. A few small water drops on the back, not many.
2. The saddle is wet too: dark leather with a dull gleam, the blanket, its fringe and the bedroll soaked and darker.
3. The light is the light of image 2: the camp fire at the left is weak, so the whole sheet is darker, colder and less coloured than image 1. Only a little warm light from the left is left on the face, the muzzle, the beard, the chest and the front of the forelegs. A thin cold blue-grey rim runs along the top of the mane, the back, the haunch and the tail.

Image 2 is another animal of the same camp, already painted in the same rain by the same hand: it is only the model for how wet hair and wet coat are painted, and for how dark and cold the rain is. That horse, its halter and its blanket must NOT appear.

The same painting technique as image 1: crisp, finely painted, separate strands of hair.
Fully transparent background with clean hard edges, also between the legs. No falling rain, no puddles, no ground, no shadow on the ground, no fire, no smoke, no glow around the figures, no people, no text, no frame, no lines between the sprites.
```
