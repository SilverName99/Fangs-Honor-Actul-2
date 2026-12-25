# Lupul de ceață, cel ales de autor

Autorul, 25 decembrie 2026, ora 01:34, despre prima încercare, pusă deoparte de Claude: „Și am uitat să-ți spun, asta mi-a plăcut mai mult... este mai diferit și ciudățel. Îmi plac așa.”

De acum acesta e Lupul de ceață. Cel de dinainte e în `poze/vechi_lup/`, cu tot cu planșa lui.

**De văzut întâi:** `planse/a2_lupul_ales.jpg`, apoi `planse/LupCeata_prima.jpg`.

**Ce îl face el:** urechi cât capul, bot lung și îngust, ochi palizi, coamă, piept adânc și burtă suptă, picioare ca niște catalige, păr lung care curge și se pierde în aer. În nicio poză nu se îmblânzește înapoi într-un lup obișnuit.

## Imaginile (`poze/`)

| Imaginea | De unde | Mărime |
|---|---|---|
| LupCeata_Idle, LupCeata_Stat | chiar desenul ales, `generate/LupCeata_Idle_gen1.png` | 1826x1299, 1810x1283 |
| LupCeata_Muscatura, _Ceata, _Lovit, _Ferit, _Cazut | `generate/LupCeata_ales_poze_gen2.png`, celulele 1–5 | vezi fișierele |
| LupCeata_Fata | capul din Idle, 240x240, ochii la mijloc | 240x240 |

Rezerve, nefolosite: celula 6 din aceeași foaie (căzut, cu picioarele întinse; are o singură ureche la vedere) și `LupCeata_ales_poze_gen1.png`.

## Mărimea (propusă de Claude)

- **PPU 257** pentru `LupCeata_Idle.png`: 5,05 unități cu tot cu margine. Spatele vine la brâul lui Vale, vârful urechilor la pieptul lui. Lupul cenușiu are 3,92.
- Înălțimile pentru `lovituri.txt` și pentru abilități, față de `_Stat` = 1, potrivite după cap:

| Imaginea | Înălțimea | La lupul vechi era |
|---|---|---|
| Muscatura | 0.69 | 0.88 |
| Ceata | 0.90 | 0.96 |
| Lovit | 1.01 | 1.21 |
| Ferit | 1.00 | 1.13 |
| Cazut | 0.43 | 0.65 |

Rândul întreg:

```
lovituri=Assets/Art/Lovituri/LupCeata.asset|Assets/Art/Lovituri/LupCeata_Muscatura.png|Assets/Art/Lovituri/LupCeata_Lovit.png|0.7|0.52|1.01|Assets/Art/Lovituri/LupCeata_Ferit.png|1.00|Assets/Art/Lovituri/LupCeata_Stat.png|1|Assets/Art/Lovituri/LupCeata_Cazut.png|0.43|0
```

La abilități, penultimul număr: Muscatura `0.69`, Ceata `0.90`. Numerele sunt puse și în `fiare_aplica.py` și în `_teste/revizie/date/fiare.md`.

## Oasele (`lup_ceata/`)

Refăcute pe desenul acesta: 32 de oase, o singură plasă moale, o răsuflare la 6 secunde.

- Corpul coboară 4 px din 1299, iar labele nu se mișcă deloc.
- Urechile au osul lor. Se apleacă pe rând cu 3–4 grade și se îngustează cu cel mult o zecime, cum se vede o ureche care se întoarce. Nu se scurtează.
- Părul de pe spate, de sub burtă, de la jaret și de pe coadă plutește: mișcarea pornește de la rădăcină și ajunge târziu la vârf.
- Oasele și mișcarea lupului de dinainte: `lup_ceata/vechi/`.

## Finisarea (`unelte_lup/`)

- Desenul nu s-a schimbat. Marginile strânse la bot, urechi, picioare și labe; în rest, blana a rămas moale.
- Vârfurile firelor se subțiază până dispar. Pe spate, sub burtă și la coadă, puțină ceață în plus, făcută din firele lui.
- Tonul, adus lângă lupul cenușiu: nas, gură și gheare închise, dreapta mai umbrită. Luminozitate medie 0,36 (lupul cenușiu 0,34), contrast 0,153 (0,140).
- „Ferit” ieșise cu trei urechi: cea din mijloc a fost scoasă. La „Mușcătura”, o dungă albă de pe burtă a fost acoperită cu blana de alături.
- „Căzut” n-are ceață: margini pline.
- Runda a doua, tot din cod, 0 credite (`repara.py`): la „Mușcătura”, falca de sus are acum dinți (un colț și măsele mici); la „Căzut”, ochii sunt închiși, coada are fire desenate la margine în loc de peliculă, iar umbra rămasă sub gât și burtă a fost scoasă; la „Lovit”, pata ruptă de lângă urechi a fost ștearsă. Înălțimile au rămas aceleași.
- La import nu se rulează `curata_desen.py` sau `crop_alpha.py --threshold 30`: îi taie părul.
- Ordinea: `salveaza_idle.py`, `final.py` (cheamă `repara.py`), `plansa.py`. Căile duc în folderul temporar al sesiunii (și la `fin.py`, `camp.py` din `unelte_A/`); se schimbă dacă se rulează din nou. `schita.py`, `refs.py`, `schita2.py` au făcut referințele.

## Rețetele

gpt_image_2_6, calitate „high”, 4k, 3840x2160, fundal transparent. Rețeta desenului ales e în `README_A.md`, la `LupCeata_Idle_gen1.png`.

### LupCeata_ales_poze_gen1.png

Referințe, în ordine: `unelte_lup/ref_lup.png` (el, pe gri), `ref_cap.png` (capul mărit), `schita.png` (siluete gri cu proporțiile lui). Respins: forma lui era bună, dar blana era scurtă și netedă, iar părul ieșise ca niște panglici; „Căzut” părea că doarme.

```
Image 1 is a finished painting of ONE animal, the FOG WOLF. Image 2 is his head close up. Paint SIX more pictures of this SAME ONE animal on one sheet, by the same painter: put beside image 1, nobody may doubt it is the same animal on the same day.

He is NOT an ordinary wolf and must never become one. In every picture keep exactly his strange shape from image 1:
- EARS as tall as his whole head, narrow, upright, pointed, like a maned wolf's; when laid back they are still just as long and reach far down over the neck;
- a very LONG NARROW muzzle, slim as a borzoi's, small dark nose, fine closed mouth; dark cap on the forehead, pale brows, pale ash cheeks; PALE silver, almost white eyes with small dark pupils, not glowing;
- LEGS LIKE STILTS: very long, thin, straight, pale ash, longer than his chest is deep twice over, with SMALL narrow paws and dark claws;
- deep narrow chest, belly drawn up high like a sighthound's, long slim body, a shaggy slate-grey mane on neck and shoulders;
- long silky hair on belly, back, hocks and tail that flows in thin wavy strands and thins out into the air until it is gone, truly see-through, ash grey, never white, never glowing, never a cloud painted behind him.
Same cool slate and ash colours, no brown, no yellow; same crisp painterly semi-realistic fur; same soft warm light from the LEFT with the right side darker. Elegant, quiet, a little unreal, still a living animal. The head has the same size in all six pictures.

The sheet: two rows of three cells, placed as the rough grey shapes of image 3 show. The shapes give position, size, direction, the length of legs and ears; do not copy their grey, their lines or their flat simple forms.

Cell 1 (top left, wide), THE BITE: a long low leap to the LEFT, body stretched out flat, both endless forelegs reaching far forward, neck stretched, long narrow jaws open to bite with a few real teeth, the long ears laid back along the neck, pale eyes fixed ahead. Head, neck, shoulders, chest and forelegs crisp and solid; from the ribs back he is still coming out of the fog: rump, long hind legs and tail dissolve into thin see-through flowing strands trailing to the right.
Cell 2 (top middle), LOST IN THE FOG: he turns away toward the right and looks back at us over his shoulder, calm, mouth closed, both tall ears upright. More than half of him is gone: only the ears, the eyes, the long muzzle, the cheeks and one long thin foreleg are clear; neck and shoulder are thinning; back, belly, the other legs and tail are only a few long faint wavy see-through strands of hair that keep the shape of his body, trailing to the left.
Cell 3 (top right), STRUCK: just hit from the left; his body still points LEFT, but he is thrown back on his bent long hind legs, both long forelegs off the ground and folded, the neck jerked back, the narrow head thrown up, jaws open in pain, eyes squeezed shut, the long ears flying back; loose strands of hair torn off his back.
Cell 4 (bottom left), DODGING: he bends away from a blow like a reed in the wind: all four paws stay on the ground, long forelegs braced slanting to the left, but chest, neck and head are swung back to the right and curved away, head drawn high over his back, mouth closed, ears laid half back, pale eyes watching the attacker at the left; at the left, where neck and shoulder were a moment ago, only long wavy strands of his hair still fly.
Cell 5 (bottom middle, wide), FALLEN: he lies dead on his side, head at the LEFT with the long cheek on the ground, eyes closed, mouth a little open, the tall ears limp, the very long thin legs folded loosely toward us like dropped sticks, tail flat on the ground at the right. The coat is wet, heavy and plain, lying close to the body in dark damp locks, with clean solid edges: NO flowing strands, NO fog, nothing see-through in this picture. No blood.
Cell 6 (bottom right), DODGING, a second version: chest and head swept down low under the blow, long forelegs stretched out to the left on the ground, rump high at the right on the long hind legs, mouth closed, ears laid back, pale eyes looking up to the left; above him, where he stood, long wavy strands of his hair still fly.

Each picture stays wholly inside its own cell with a wide empty margin, nothing touching the neighbours, nothing cut off: every claw, ear, tail and strand complete. Transparent background everywhere: no ground, no shadow on the ground, no frames, no lines, no numbers, no text, no snarling monster faces.
```

### LupCeata_ales_poze_gen2.png

Referințe, în ordine: `ref_lup.png`, `ref_cap.png`, `schita2.png` (pozele 1–4 din foaia întâi, cu panglicile șterse și cu fire din desenul ales puse în locul lor; două celule goale). Păstrat: celulele 1–5.

```
Image 1 is the finished painting of ONE animal, the FOG WOLF. Image 2 is his head close up. Image 3 is a first, unfinished sheet of his poses by the same painter. Paint the FINAL sheet: the same poses, sizes and places as in image 3, two new pictures in its two empty cells, and everywhere the COAT and the FACE of images 1 and 2, which image 3 has not reached yet.

What must be put right against image 3:
- THE COAT. In image 3 it is short, smooth and plush. It must be the long, shaggy, silky coat of image 1: on neck, chest and shoulders a heavy mane of long separate wavy locks, dark slate on top and pale ash below, with deep shadows between the locks; long fine hair hanging from the belly, from the back of the elbows, the thighs and the hocks; a long tail of silky feathering. Rich contrast from almost black slate to pale ash, every lock painted, as crisp as image 2.
- THE FLYING HAIR. No ropes, no ribbons, no tentacles, no separate streamers. The long hair of his own back, belly, thighs and tail simply grows longer and longer, flows in many hair-thin wavy strands of different lengths lying close beside each other, rooted along the whole edge of the body, and thins out until it is gone, exactly as along the back and at the end of the tail in image 1. Ash grey, soft, truly see-through, never white, never glowing, never a cloud painted behind him.
- THE FACE of image 2 in every picture: ears as tall as the whole head, narrow and pointed, with hair inside; very long narrow muzzle; dark forehead, pale brows, dark line from the eye back to the cheek; pale silver eyes with small dark pupils, not glowing; dark wet nose, fine dark mouth line.
- Keep from image 3 the strange shape that is right there: endless thin stilt legs, small paws with dark claws, deep narrow chest, high drawn-up belly. Never an ordinary wolf, never a husky.
Cool slate and ash colours, no brown, no yellow. Soft warm light from the LEFT, the right side darker. An elegant, quiet, slightly unreal, living animal.

Cell 1 (top left), THE BITE: the long low leap to the LEFT, jaws open, ears laid back along the neck. Head, mane, shoulders, chest and both forelegs crisp and solid; from the ribs back he is still coming out of the fog: the rump, the tail and both long hind legs loosen into thin flowing see-through hair trailing to the right, the hind feet already lost in it.
Cell 2 (top middle), LOST IN THE FOG: he has turned away to the right and looks back at us over his shoulder, calm, mouth closed, both tall ears upright. The ears, eyes, muzzle, cheeks and the one long thin foreleg are clear and crisp; the mane thins; the back, belly, hind legs and tail are only long faint flowing hair that still keeps the shape of a wolf's body standing there, more than half gone, trailing to the left.
Cell 3 (top right), STRUCK: thrown back on his hind legs, forelegs folded in the air, head thrown up, jaws open in pain, eyes squeezed shut, ears flying back; the long hair of mane, back and tail whipped to the right.
Cell 4 (bottom left), DODGING: all four paws on the ground, he sways back to the right like a reed, eyes on the attacker at the left; the long hair of his chest and mane still flies far out to the left, to the place where he was a moment ago.
Cell 5 (bottom middle, empty in image 3), FALLEN: he has dropped dead ON HIS SIDE, seen from the side and a little from above: the body lies flat and low on the ground, one flank up, the spine along the far edge, the pale belly and chest turned toward us; the head at the LEFT lies on its cheek on the ground, neck stretched out, eyes closed, mouth a little open, one tall ear lying on the ground, the other fallen back; all four endlessly long thin legs lie limp on the ground toward us, half folded, crossing each other, paws relaxed; the tail lies flat to the right. Not crouching, not sleeping curled, not resting on his belly. The coat is wet, heavy and plain: dark damp locks lying close to the body, clean solid edges. NO flowing hair, NO fog, nothing see-through. No blood.
Cell 6 (bottom right, empty in image 3), FALLEN, a second version of cell 5, seen a little more from above, the legs stretched out longer.

The head has the same size in all six pictures. Each picture stays wholly inside its own cell with an empty margin, nothing touching the neighbours, nothing cut off: every claw, ear, tail and strand complete. Transparent background everywhere: no ground, no shadow on the ground, no frames, no lines, no numbers, no text.
```
