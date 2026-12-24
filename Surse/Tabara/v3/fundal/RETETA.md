# Fundalurile taberei, goale (24 decembrie 2026)

Decis de autor: „Fundalul are doar focul și oala pe trepied, fără saci de dormit, cort sau bagaje.” Toate au 1920×1080. Nu sunt puse în joc.

| Fișier | Ce e | Cum s-a făcut |
|---|---|---|
| `padure.png` | pădurea autorului | doar mărită și tăiată, ca în `planse_elian.py`; nimic repictat |
| `padure_stinsa.png` | focul stins, noapte rece | editare Nano Banana 3, apoi răcită din unealtă (mai rămăsese cald pe trunchiuri și pe frunze) |
| `padure_ploaie.png` | ud, foc slab, acoperiș mic pe trepied | editare Nano Banana 3; șterse câteva picături încremenite sub pânză |
| `camp.png` | câmpul din joc, cu trepied | trepiedul **autorului**, decupat din `padure.png` și mărit cu 15%, cât e mai mare inelul de aici; în rest, pixelii vechi |
| `camp_trepied.png` | doar trepiedul, lanțul și oala | același decupaj, pe transparent |
| `camp_stinsa.png` | câmpul cu focul stins | din unealtă, fără generare (mai jos) |
| `camp_ploaie.png` | câmpul pe ploaie | editare Nano Banana 3 a lui `camp.png` |

**În joc, pe câmp:** fundalul, oamenii din spatele focului, `CampFlacara.png` la locul ei de acum (805, 405), apoi `camp_trepied.png` peste tot ecranul. Ploaia nu e pictată: o desenează jocul.

**`camp_stinsa.png`** nu pornește din `CampStinsa.png`: acela păstra flacăra, decolorată, și iarba caldă. Pornește din `Camp.png`; lumina rece și cenușa vin din perechea veche (`camp_b.png` / `camp_b_stins_aliniat.png`), care are același inel. Trepiedul e cel din `padure_stinsa.png`.

**Refacere:** `python -I -X utf8 Surse/Tabara/v3/unelte/fundaluri_tabara.py` (cu `plansa` la sfârșit face și planșa, cât timp cele vechi mai sunt în joc). Originalele: `Surse/Tabara/v3/generate/fundal_*.png`. Suprapunerea o face `Tools/img/aliniaza.py`.

**Verificat:** față de imaginea cu focul aprins, abaterea e de 0,02–0,08 pixeli la mijloc și sub 0,7 pixeli oriunde. Nicio urmă de culcuș, cort sau copertină.

## Prompturile

Nano Banana 3, 2K, 16:9, 0,75 credite bucata.

### padure_stinsa (referință: `padure.png`)

```text
Edit this painted night forest. Same place, same camera, same framing, later in the night: THE FIRE HAS GONE OUT. In the game this picture is laid exactly over the first one, so every tree, stone, fern, root, fallen leaf, the path, the ring of stones, the wooden tripod, the crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move, add or remove anything.

WHAT CHANGES
1. In the ring of stones there are no flames, no embers and no glow: only cold pale-grey ash and the same logs, now charred black and cracked. One thin thread of grey smoke rises from the ash, past the pot, and fades out.
2. All the warm firelight is gone from the whole picture. No orange anywhere on the ground, on the stones, on the tripod, on the pot, on the tree trunks. The clearing, once lit orange, is now lit only by the night: a cold, dim, blue moonlight from the sky behind the trees, soft and even, with a faint cold blue edge on the tops of the stones, the tripod poles and the rim of the pot. The brown earth looks dark blue-grey, the grass a dull cold green. The autumn leaves keep only a trace of muted rust colour.
3. The picture is dark and quiet but still readable: the clearing's ground, the ring, the tripod and the pot can all be seen clearly.

Keep the same painting: the same finely painted brush, the same soft detail in bark, leaves and earth. The clearing stays empty: no people, no tent, no bedrolls, no baggage, no lantern, no awning, no text.
```

### padure_ploaie (referință: `padure.png`)

```text
Edit this painted night forest. Same place, same camera, same framing, ON A RAINY NIGHT. In the game this picture is laid exactly over the first one, so every tree, stone, fern, root, the path, the ring of stones, the wooden tripod with its crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move or remove anything.

WHAT CHANGES
1. The ground is wet: the earth of the clearing and the path is darker, soaked and slightly shiny, with a few small shallow puddles lying flat in the hollows of the earth, mostly in front of the fire; the nearest ones give back the fire as small broken warm glints, the farther ones the cold blue of the sky. Wet sheen on the stones, the roots and the leaves.
2. The fire is weaker: low small flames, about half as high as now, a little smoke. Its warm light reaches only a short way around the ring; the rest of the clearing falls back into cold blue-grey dark. The whole picture is a little darker, cooler and less saturated.
3. A small square of grey-brown waxed canvas is tied like a little roof over the very top of the tripod, right where the three poles cross, its corners pulled down and tied with cord to the upper part of the poles, above the crossbar. It is SMALL: narrower than the distance between the tripod's feet, about as wide as the crossbar; it ends above the crossbar, so that the crossbar, the chain, the pot and everything to the left and right of the tripod stay visible. It rests on the tripod only: no extra poles, no ropes to the ground. A few drops hang from its edge, and the fire lights it faintly from below.
4. Low mist between the far trees; no stars.

VERY IMPORTANT: do NOT paint falling rain, no rain streaks, no drops in the air, no splashes: the game draws the rain itself.
Keep the same painting: the same finely painted brush, the same soft detail in bark, leaves and earth. The clearing stays empty: no people, no tent, no bedrolls, no blankets, no baggage, no firewood pile, no lantern, no awning on poles, no text.
```

### camp_ploaie (referințe: 1. `camp.png`; 2. trepiedul cu acoperiș, decupat din `fundal_padure_ploaie_nano_1.png`)

```text
Edit image 1, this painted open field at night. Same place, same camera, same framing, ON A RAINY NIGHT. In the game this picture is laid exactly over image 1, so the tree, the low stone wall, the path, the hills, every stone, bramble and tuft of grass, the ring of stones, the wooden tripod with its crossbar, the chain and the pot stay exactly where they are, with the same outline and the same size. Do not move or remove anything.

WHAT CHANGES
1. The sky: the stars are gone, covered by low heavy dark blue-grey rain clouds, softly painted. A little mist lies on the far fields.
2. The ground is wet: the grass is darker and soaked, with a dull wet sheen; a few small shallow puddles lie flat between the tufts of grass, mostly in front of the fire and in the ruts of the path; the nearest ones give back the fire as small broken warm glints, the farther ones the cold blue-grey of the sky. Wet sheen on the wall and the stones.
3. The fire is weaker: low small flames, about half as high as now, well below the pot, a little smoke. Its warm light reaches only a short way around the ring; the rest of the field falls back into cold blue-grey dark. The whole picture is a little darker, cooler and less saturated.
4. Over the very top of the tripod a small square of grey-brown waxed canvas is tied like a little roof, exactly the one in image 2: the pole tips stick out above it, cord around its neck, its corners tied down with short cords to the crossbar lashings. It is SMALL: as wide as the crossbar, narrower than the distance between the tripod's feet, ending above the crossbar, so that the crossbar, the chain and the pot stay visible under it. No extra poles, no ropes to the ground.

Image 2 is only the model for the little canvas roof and for how low the fire burns; its forest must not appear.

VERY IMPORTANT: do NOT paint falling rain, no rain streaks, no drops in the air, no drips falling from the canvas, no splashes: the game draws the rain itself.
Keep the same painting as image 1: the same finely painted brush, the same soft detail in grass, bark and stone. The field stays empty: no people, no tent, no bedrolls, no blankets, no baggage, no firewood pile, no lantern, no awning on poles, no text.
```
