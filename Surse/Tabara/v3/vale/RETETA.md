# Vale dimineața: rețeta (25 decembrie 2026)

Imaginile de seară ale lui Vale sunt ale autorului și stau în folderul lui („Fangs&Honor Visual Novel/Actul 2/tabara/Vale”). Aici sunt doar cele de dimineață, făcute de Claude:
- `dimineata.png`: își strânge cureaua cizmei, încă adormit. Rețeta ei e în `../DIMINEATA.md`.
- `dimineata ploaie.png`: același gest, cu mantaua și gluga, totul ud. Rețeta ei e mai jos.

De privit: `../planse/vale_dimineata.jpg`. Se refac cu `../unelte/dimineata_vale.py`.

## Dimineața, pe ploaie

GPT Image 2.6, `quality: high`, `resolution: 2k`, `size: 2048x1152`, `background: transparent`; 2 credite, de la prima încercare. Referințele, în ordinea trimisă, pe fond neutru (70, 74, 85); se refac cu `dimineata_vale.py --referinte FOLDER` (cele de ploaie ies în `FOLDER/ploaie`):

| | la ce |
|---|---|
| 1. originalul uscat, mutat deja sub nori | tot ce nu se schimbă |
| 2. `sta ploaie.png` a autorului, fără foc | mantaua, picăturile |
| 3. `Vale_Portret.png` | fața |
| 4. `Vale A pose fata` | hainele de sub manta |
| 5. `padure_zori_ploaie.png`, bucata din mijloc | doar lumina |

**Mutat deja sub nori** (`sub_nori`): înainte de a trimite originalul uscat, codul îi scoate dunga piersicie și îl face rece și cenușiu. Modelul a pus doar mantaua și apa, iar lumina a ieșit aproape bună.

**Ce a ieșit:** fața, mâinile, cureaua, cizmele și păturile au rămas aceleași; cade peste cea uscată cu 1–3 pixeli abatere (din 2048), adică sub un pixel la mărimea din joc.

**Din cod:** decupajul, așezarea și puțină lumină (`PLOAIE`, în `dimineata_vale.py`). Cifrele comune pentru ploaie, făcute pentru originale mai calde, l-ar fi făcut albastru. Cu cele de aici, lâna cenușie are în joc culoarea pietrelor cenușii din fundal.

| lângă seara pe ploaie | luminozitate | contrast | saturație | claritate |
|---|---|---|---|---|
| seara | 0,18 | 0,11 | 0,26 | 60 |
| dimineața | 0,22 | 0,14 | 0,14 | 75 |

### Promptul, întreg (`vale_dimineata_ploaie_gpt_1.png`)

```text
Edit image 1. It is the finished picture of a young dark-haired man on his bedroll at a camp, at dawn, tightening the strap of his boot; make its rain version. In the game the two pictures are laid exactly one over the other, so everything that is not changed below stays exactly where it is, with the same outline and size: the mat, the red-brown fringed blanket spread on it, the thrown-off blanket in its heap on the right with all its folds, the rolled pillow with its strap, his seat, both legs and both boots, the narrow leather strap with its one buckle around the ankle, both forearms with the rolled sleeves, both hands with every finger, the bend of his back, the tilt of his bowed head, his face in clean profile with the lowered lids and the closed lips, the locks of dark hair over the brow.

WHAT CHANGES
1. Over his clothes he now wears a long heavy hooded rain cloak of dark grey-brown waxed canvas, the same cloak as in image 2: stitched hems, a short shoulder cape, closed at the throat with a small brown leather strap and buckle, half hidden under his bowed chin. The hood is UP over his hair. It follows the bowed head closely and is only a little larger than it; its front edge lies just in front of the ear, so that the profile stays clearly seen from us: the damp locks on the brow, the lowered eye, the nose, the lips, the chin. The short cape lies over the round of his back and over the near shoulder, down to the middle of the upper arm. From under it the long cloak falls down his back to the mat and lies in a few heavy folds behind him and around his seat, over the ragged skirts of the waistcoat and the pouch; its stitched hem lies on the blanket in front of his hip and leaves both boots free. In front the cloak is open: the near arm comes out of it, and the rolled linen sleeve, the bare forearm, both hands, the strap, the raised knee, the shin and both boots stay uncovered, exactly as they are. The pillow and the front edge of the mat stay uncovered too.
2. Everything is wet: small round water drops and a dull wet sheen on the cloak and on the leather of the boots; darker, damp wool on the trousers, on both blankets, on the mat and on the pillow.
3. The light: the same early hour under rain clouds, no fire. Image 5 is the clearing at this very hour: take from it ONLY the light. It is grey, flat and cold, almost without shadows, the same on every side of him, and it falls from the clouds above. No peach and no gold anywhere: only the uppermost edges carry a thin pale grey rim, the top of the hood, the round of the back, the top of the raised knee, the top folds of the heap. No fire, no orange, no warm light on the face or the hands; the skin is natural and pale. The picture is a little darker and colder than image 1, yet everything in it is easily read, the folds, seams and drops of the cloak too: the cloak is never a black silhouette.

WHAT THE OTHER REFERENCES ARE FOR
Image 2 is the same man on another rainy evening, in another pose: take from it only the cloak (its cut, its cloth, its stitching, its drops) and how wet cloth looks. His pose there, leaning back with the legs stretched out, must NOT appear.
Image 3 is his face, to keep the likeness: lean, in his early twenties, thick black-brown hair, straight dark brows, a long straight nose, a strong clean-shaven jaw. Image 4 is his clothing under the cloak.

Same painting technique as image 1: crisp, finely painted weave, fine relief in cloth and leather, separate strands of hair.
Fully transparent background with clean hard edges; the upper part of the picture stays empty. Exactly two hands with five fingers each, two legs, two boots. No falling rain, no puddles, no ground, no fire, no smoke, no shadow on the ground, no scenery, no second person, no weapon, no text, no letters, no glow around the figure.
```
