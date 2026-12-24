# Sătucul cu cai, refăcut „ca Baumul”: imaginile noi

Cerut de autor pe 22 decembrie 2026: „Vreau să recreezi satul, dar în stilul (neapărat stilul și design-ul satului Baum din primul act)”. Pe 24 decembrie a spus că nu trece prin propuneri: alegem noi, iar el joacă și spune ce nu-i place. S-a ales **varianta medie** din planul de producție (`_teste/revizie/date/satuc_plan.md`), cu răspunsul recomandat la fiecare întrebare a lui.

Aici se strânge tot ce se face pentru sătucul nou. **Nimic de aici nu e încă în joc**: sursele vii ale sătucului (`Surse/Satuc/*.txt` și imaginile de lângă ele) sunt neatinse. Ce are de schimbat pasul care pune sătucul în joc e în `integrare.md`.

- `harta/` piesele hărții · `zone/` zonele · `oameni/` oamenii la treabă · `portrete/` portretele de dialog
- `generate/` imaginile cum au venit de la model, neatinse · `planse/` planșele de comparație cu Baumul
- Creditele: `_teste/revizie/implementare/credite_satuc.md`

Tot ce e mai jos e „propus de Claude”. Numele oamenilor și ale sătucului rămân nehotărâte.

## Etapa 1: proba pe han (24 decembrie 2026)

### Pe scurt

- Hanul a fost făcut cap-coadă pe două căi: piesa de hartă, zona de zi și de noapte, hangița la treabă, un portret.
- **Calea 1 arată ca Baumul; calea 2 nu.** Calea 1 pornește de la o imagine a Actului 1 ca bază și o editează (Seedream 5.5; la portret, Nano Banana 3). Calea 2 generează cu referințe (GPT Image 2.6): ține bine proiectul clădirii, dar iese mai luminoasă, mai colorată și mai „desenată”. Din unealtă se aduce în cifre, nu și în fel.
- **Recomand calea 1 pentru tot restul**, cu nopțile făcute din unealtă, fără credite.
- Cheltuit: **10 credite din 10**. Rămân ca imagini ale jocului cele patru ale căii 1 (3,75 credite). O generare a fost respinsă (0,75).
- Pe calea 1, o piesă costă 1 credit, o zonă 1, un om 1, un portret 0,75, iar nopțile nimic. Restul variantei medii ar costa cam 31 de credite, nu 46, cât dădea lista din plan.

### Cele trei căi

| | Cum | Model |
|---|---|---|
| **Calea 0** | fără credite: clădirea tăiată din harta de acum; zona de acum strânsă pe clădire și potolită; noaptea stinsă și răcită | unelte |
| **Calea 1** | imaginea Actului 1 ca bază de editare (piesa și zona tavernei, „Agnes șterge masa”, portretul lui Agnes), cu hanul și hangița de acum ca proiect | Seedream 5.5; portretul, Nano Banana 3 |
| **Calea 2** | generare cu referințe: hanul și hangița de acum, cu imaginile Actului 1 ca model de stil | GPT Image 2.6 |

### Planșele (`planse/`)

Fiecare imagine stă lângă perechea ei din Baum, cu cifrele dedesubt: verzi în intervalul Baumului, roșii în afara lui.

| Planșa | Ce arată |
|---|---|
| `01_piesa_han.jpg` | piesa: taverna Baumului și cele trei căi, singure și puse pe harta goală a Baumului, între tavernă și fierărie |
| `02_piesa_han_noapte.jpg` | la fel, noaptea |
| `03_piesa_han_detaliu.jpg` | piesele, de două ori cât se văd pe ecran |
| `04_zona_han_zi.jpg` | zona de zi: taverna, hanul de acum, cele trei căi; și cum au ieșit din model |
| `05_zona_han_detaliu.jpg` | zona la mărimea din joc (1:1): acoperiș, parter, colțul estompat |
| `06_zona_han_noapte.jpg` | nopțile: taverna și fierăria, cele trei căi, varianta luminată, generarea respinsă |
| `07_hangita_figuri.jpg` | Agnes, hangița de acum și cele două poze noi |
| `08_hangita_in_scena.jpg` | hangița pusă în zonă, lângă taverna cu Agnes și Hagen și lângă sătucul de acum |
| `09_portret_hangita.jpg`, `10_portret_in_dialog.jpg` | portretul, lângă al lui Agnes; cum s-ar vedea în dialog |
| `plan_proba0_*.jpg` | planșele simulării din plan (partea 3.1), copiate din folderul de lucru, care se șterge singur |

### Cifrele

Măsurate cu `Tools/img/masoara_baum.py`, pe imaginile aduse la 1920×1080 (piesele, la mărimea de pe ecran).

**Zona, ziua** (Baum: luminozitate 0,20–0,46 · culoare 25–58 · foarte saturați 2–38% · claritate 86–358)

| | Luminozitate | Culoare | Foarte saturați | Claritate la mijloc | Jos / mijloc |
|---|---|---|---|---|---|
| Baum: taverna | 0,39 | 58 | 24% | 196 | 0,62 |
| Sătucul acum: hanul | 0,46 | 64 | 30% | 605 | 1,19 |
| Calea 0 | 0,44 | 55 | 24% | 183 | 0,20 |
| **Calea 1**, din model | 0,46 | 50 | 12% | 102 | 0,38 |
| **Calea 1**, livrată | 0,42 | 47 | 12% | 200 | 0,68 |
| Calea 2, din model | **0,51** | **65** | 26% | 222 | 0,65 |
| Calea 2, potolită | 0,45 | 56 | 21% | 177 | 0,65 |

**Piesa** (Baum, cele 10 clădiri: luminozitate 0,33–0,50 · culoare 37–54 · foarte saturați 11–42% · claritate 306–967)

| | Luminozitate | Culoare | Foarte saturați | Claritate |
|---|---|---|---|---|
| Baum: taverna (0,27 din ecran) | 0,36 | 46 | 23% | 466 |
| Calea 0 (0,32) | **0,31** | **33** | **5%** | 391 |
| **Calea 1** (0,32) | 0,36 | 43 | 13% | 316 |
| Calea 2 (0,32) | 0,42 | 45 | 22% | 418 |

**Nopțile** (Baum: luminozitate 0,10–0,21 · roșu față de albastru sub 0,65 · nicio lumină caldă)

| | Luminozitate | Roșu / albastru | Lumini calde |
|---|---|---|---|
| Baum: taverna, noaptea | 0,13 | 0,61 | 0% |
| Sătucul acum: hanul, noaptea | 0,20 | **0,69** | **1,08%** |
| Calea 0 (răcită din unealtă) | 0,15 | 0,56 | 0% |
| **Calea 1** (din unealtă) | 0,13 | 0,61 | 0% |
| Calea 2 (din unealtă) | 0,13 | 0,61 | 0% |
| Baum: taverna luminată | 0,13 | 0,62 | 0,48% |
| **Calea 1**, luminată (din unealtă) | 0,14 | 0,68 | 0,57% |
| Baum: piesa tavernei, noaptea | 0,15 | 0,71 | 0% |
| **Calea 1**: piesa, noaptea (din unealtă) | 0,15 | 0,71 | 0% |

**Hangița** (oamenii Baumului: luminozitate 0,38–0,57 · culoare 40–71 · foarte saturați 16–54% · contur străveziu sub 5%)

| | Luminozitate | Culoare | Foarte saturați | Contur străveziu |
|---|---|---|---|---|
| Baum: Agnes șterge masa | 0,52 | 44 | 24% | 2,9% |
| Hangița de acum | 0,52 | 41 | 25% | 2,5% |
| **Calea 1** | 0,44 | 41 | 28% | 3,3% |
| Calea 2 | 0,53 | 41 | 28% | 4,4% |
| Baum: portretul lui Agnes | 0,56 | 49 | 24% | 3,5% |
| **Calea 1**: portretul | 0,55 | 48 | 34% | 3,7% |
| Calea 2: portretul | 0,56 | 45 | 34% | 3,7% |

### De ce calea 1

- **Zona.** Calea 1 e același fel de imagine ca taverna: machetă fotografiată, lumină joasă din stânga, prim-plan întunecat și estompat în colțuri, fundal moale. Clădirea e cea a piesei (hanul în L, cerdacul, firma cu cal și halbă în stânga, ușa cu streașină și două felinare, șopronul în dreapta, hornul în dreapta). În spate e câmpie cu pășuni împrejmuite și drumul mare, nu pădurea Baumului. Calea 2 are aceleași lucruri, dar lemnul portocaliu, șindrila foarte groasă și tencuiala pistruiată o fac să pară din alt joc (`planse/05_zona_han_detaliu.jpg`).
- **Piesa.** Pe harta goală a Baumului, piesa căii 1 pare din același set cu taverna și fierăria. A căii 2 e în cifre, dar mai tare la culoare și la contur. A căii 0 e cenușie, cu șindrilă măruntă: iese din intervale la trei cifre din patru.
- **Hangița și portretul.** Amândouă căile sunt bune și păstrează fața și hainele. La calea 2 pânza e mai aspră, iar pielea mai roșie. Diferența e mică: aici calea 1 câștigă mai ales la preț (1 și 0,75 față de 1–1,25).
- **Calea 0** intră în cifre, dar rămâne cu ce spunea planul: cer de apus, copaci roșii, niciun prim-plan estompat, calul fără stăpân. E plasa de siguranță, nu ținta.

### Imaginile păstrate

Sufixul spune calea. `_c1` sunt cele care rămân; `_c2` și `_c0` sunt doar de comparat.

| Fișier | Ce e | De unde | De ce a rămas |
|---|---|---|---|
| `harta/piesa_han_c1.png` | piesa hanului (1681×1228; 346 px la 0,32 din ecran) | generarea 1, curățată | tușa și lumina piesei tavernei; în intervale; geamuri aprinse ziua, ca la tavernă |
| `harta/piesa_han_c1_noapte.png` | noaptea ei, aceeași formă | din unealtă | cifrele piesei de noapte a tavernei; geamuri stinse |
| `zone/han_c1.png` | zona de zi (1920×1080) | generarea 3, cadrată și ascuțită din unealtă | arată ca zonele Baumului; clădirea pe 84% din înălțime |
| `zone/han_c1_noapte.png` | noaptea, exact peste zi | din unealtă | cifrele nopții tavernei; aceleași obiecte; fără umbrele mari ale soarelui |
| `zone/han_c1_noapte_luminat.png` | hanul cu geamurile de jos și felinarele aprinse (18–23) | din unealtă | stă exact peste noapte; geamurile sunt chiar ale hanului |
| `oameni/hangita_matura_c1.png` | hangița mătură pragul (866×1132) | generarea 5, curățată | poză de lucru, din trei sferturi, cu ochii la mătură; aceeași femeie |
| `portrete/hangita_normal_c1.png` | portretul „normal” (1718×2317) | generarea 7, curățată | cadrul și lumina portretelor Actului 1 |
| `harta/piesa_han_c2*.png`, `zone/han_c2*.png`, `oameni/hangita_matura_c2.png`, `portrete/hangita_normal_c2.png` | calea 2 | generările 2, 4, 6, 8 | doar de comparat |
| `harta/piesa_han_c0*.png`, `zone/han_c0_strans*.png` | calea 0 | din unealtă, din imaginile de acum | doar de comparat; plasa de siguranță |

### Rețetele

Referințele (codurile sunt cele din plan, partea 3.0; `VN/` = folderul „Fangs&Honor Visual Novel” de pe desktop):
- R5 `VN/Actul 1/Harta Satul/Taverna/Taverna - piese pe harta.png` · R7 `…/Fierarul/Fierar - piese pe harta.png`
- R14 `VN/Actul 1/Harta Satul/Taverna/Taverna - imagine de zona.png` · R16 `…/Fierarul/Fierar - imagine de zona fara nicovala.png`
- R28 `Surse/Satuc/oameni/hangita.png` · R29 `VN/Actul 1/Personaje/Agnes/Agnes cleans.png` · R37 `VN/Actul 1/Personaje/Agnes/Agnes normala.png`
- „hanul de pe hartă” = `harta/piesa_han_c0.png`, tăiat din `Surse/Satuc/harta/harta.png` (R4) cu `taie_piesa.py`

**Generarea 1: piesa, calea 1.** Seedream 5.5, 1,5K, 4:3, fundal transparent (1760×1328). Imagini: R5, hanul de pe hartă. 1 credit.

```
Edit image 1, a map piece for a 2D game: a medieval tavern on its ragged patch of packed dirt, on a transparent background, seen from a high three-quarter angle. Keep exactly the look of image 1: the 3D-rendered miniature style with chunky, toy-like forms, thick wooden beams, big rounded stones, large thick brown wooden shingles, stained plaster, no outlines; the same camera angle and scale; the same warm late-afternoon sunlight; the same ragged-edged patch of packed dirt with a few stones and dry grass tufts under the building. Replace the tavern with a different building, the roadside inn shown in image 2 (use image 2 only for the design of the building, not for its drawing style): a larger L-shaped two-storey inn made of two wings that meet at a right angle; ground floor of big grey fieldstones; upper floor half-timbered with stained cream plaster and thick dark beams; each wing has a steep roof with one small dormer; a square stone chimney on the right wing; in the inner corner of the L a covered wooden gallery with a balustrade on the upper floor, above an open porch on thick posts with a bench and a long table; a small lean-to shed with a plank roof at the right end; a shield-shaped wooden sign with a horse head above a mug, hanging from an iron bracket at the left corner; a plank door with a small canopy on the left wing; barrels and a stack of firewood by the wall; two iron lanterns lit warm amber by the door; small lattice windows glowing warm amber. No outside staircase and no round beer-mug sign. The roof is large thick brown wooden shingles with a little moss, like image 1 (not grey, not thin tiles). No smoke, no people, no animals, no text. Transparent background; the whole piece inside the frame with some empty margin all around.
```

**Generarea 2: piesa, calea 2.** GPT Image 2.6, 1K, high, 4:3, fundal transparent (1168×880). Imagini: hanul de pe hartă, R5, R7. 1,25 credite.

```
A map piece for a 2D game, on a transparent background: the roadside inn of image 1, redrawn in exactly the rendering style of images 2 and 3 (two existing map pieces of the same game). The style of images 2 and 3, to match closely: 3D-rendered miniature look, like a photographed diorama model; chunky, toy-like forms; thick wooden beams; big rounded stones; large thick brown wooden shingles with a little moss; stained plaster; no outlines; warm late-afternoon sunlight from the left; muted earthy palette of browns, ochres and grey stone; moderate detail, slightly soft, not crisp, not saturated. The same high three-quarter camera angle from above as images 2 and 3, and the building sits on the same kind of ragged-edged patch of packed dirt with a few stones and tufts of dry grass. The building, taken from image 1: an L-shaped two-storey inn made of two wings that meet at a right angle; ground floor of big grey fieldstones; upper floor half-timbered with stained cream plaster and thick dark beams; each wing has a steep roof with one small dormer; a square stone chimney on the right wing; in the inner corner of the L a covered wooden gallery with a balustrade on the upper floor, above an open porch on thick posts with a bench and a long table; a small lean-to shed with a plank roof at the right end; a shield-shaped wooden sign with a horse head above a mug, hanging from an iron bracket at the left corner; a plank door with a small canopy on the left wing; barrels and a stack of firewood by the wall; two iron lanterns lit warm amber by the door; small lattice windows glowing warm amber. No smoke, no people, no animals, no text. Transparent background; the whole piece inside the frame with some empty margin all around.
```

**Generarea 3: zona de zi, calea 1.** Seedream 5.5, 1,5K, 16:9 (2048×1152). Imagini: R14, piesa de la generarea 1. 1 credit.

```
Edit image 1, a location picture of a 2D game: a medieval tavern seen from close by. Keep exactly the look of image 1: the 3D-rendered miniature style (like a photographed diorama model) with chunky, toy-like forms, thick beams, big rounded stones, large thick brown wooden shingles and stained plaster, no outlines; the same eye-level three-quarter camera from close by; the same warm low late-afternoon sunlight from the left with long soft shadows; the same depth of field, with dark blurred foreground objects in the two bottom corners and a slightly soft background; the same muted earthy colours. Change two things. First, replace the tavern with the roadside inn of image 2 (image 2 shows it from above; show it here from the same eye-level three-quarter angle as the tavern, with the gable end of its left wing and its long front both visible): a large L-shaped two-storey inn; ground floor of big grey fieldstones; upper floor half-timbered with stained cream plaster and thick dark beams; steep roofs of large thick brown wooden shingles with a little moss, one small dormer on each wing; a square stone chimney on the right; in the inner corner a covered wooden gallery with a balustrade on the upper floor, above an open porch on thick posts with a bench and a long table; a small lean-to shed with a plank roof at the right end; a shield-shaped wooden sign with a horse head above a mug hanging from an iron bracket at the left corner; a plank door with a small canopy and two iron lanterns lit warm amber; lattice windows glowing warm amber; barrels and a stack of firewood by the wall. The inn fills the frame: about 85% of the picture's height, with only a strip of packed dirt yard in front of it (the bottom 15 to 20% of the picture). No outside staircase, no round beer-mug sign. Second, replace the fir forest behind with open, flat country: wide pastures enclosed by long pole fences, a broad rutted dirt road, a far line of trees and low hills in haze on the horizon, one or two yellow-orange autumn trees at the sides (no red trees). Blue sky with white clouds, as in image 1. In the two bottom corners keep dark, blurred foreground: a fence post and dry grass on the left, a boulder and grass on the right. No people, no animals, no smoke, no text.
```

**Generarea 4: zona de zi, calea 2.** GPT Image 2.6, 2K, high, 16:9 (2688×1520). Imagini: piesa de la generarea 2, R14, R16. 2 credite.

```
A location picture for a 2D game, 16:9: the roadside inn of image 1 seen from close by, in exactly the rendering style and framing of images 2 and 3 (two existing location pictures of the same game). To match closely from images 2 and 3: the 3D-rendered miniature look, like a photographed diorama model; chunky, toy-like forms; thick beams, big rounded stones, large thick brown wooden shingles, stained plaster; no outlines; an eye-level three-quarter camera from close by, the building filling about 85% of the picture's height, with only a strip of packed dirt yard in front of it (the bottom 15 to 20% of the picture); warm low late-afternoon sunlight from the left with long soft shadows; shallow depth of field: dark, blurred foreground objects in the two bottom corners (a fence post and dry grass on the left, a boulder and grass on the right) and a slightly soft background; a muted earthy palette (browns, ochres, dark greens, yellow-orange accents, no red); moderate fine detail, soft rather than crisp, not saturated. The building, from image 1 (image 1 shows it from above; show it from eye level, with the gable end of its left wing and its long front both visible): a large L-shaped two-storey inn; ground floor of big grey fieldstones; upper floor half-timbered with stained cream plaster and thick dark beams; steep roofs of large thick brown wooden shingles with a little moss, one small dormer on each wing; a square stone chimney on the right; in the inner corner a covered wooden gallery with a balustrade on the upper floor, above an open porch on thick posts with a bench and a long table; a small lean-to shed with a plank roof at the right end; a shield-shaped wooden sign with a horse head above a mug hanging from an iron bracket at the left corner; a plank door with a small canopy and two iron lanterns lit warm amber; lattice windows glowing warm amber; barrels and a stack of firewood by the wall. Behind it, open flat country instead of forest: wide pastures enclosed by long pole fences, a broad rutted dirt road, a far line of trees and low hills in haze on the horizon, one or two yellow-orange autumn trees at the sides (no red trees). Blue sky with white clouds. No people, no animals, no smoke, no text.
```

**Generarea 5: hangița, calea 1.** Seedream 5.5, 1K, 3:4, fundal transparent (880×1168). Imagini: R29, R28, zona de la generarea 3. 1 credit.

```
Edit image 1, a character sprite of a 2D game: a tavern hostess at work, full figure, on a transparent background. Keep exactly its look: the realistic painted-3D rendering, natural proportions, earthy stained cloth, soft warm sunlight from the left, a full figure with nothing around it. Replace the woman with the innkeeper of image 2, the same person: the same face, the same grey hair in a loose bun, the same plump build of about fifty, the same brick-red wool dress with rolled-up sleeves, the same cream linen apron stained with flour, the same worn leather boots. She is now sweeping a doorstep with a besom broom (a bundle of twigs tied to a long wooden stick). She stands in three-quarter profile facing right, leaning slightly forward, both hands on the broomstick, the twigs touching the ground by her feet on the right, her eyes on her work, calm face, mouth closed. She does not look at the viewer. No tray, no bread, no jug, no table, no cloth. Warm low sunlight from the left, like the scene in image 3 (use image 3 only for the light, do not draw the building). The whole figure and the whole broom inside the frame with a small empty margin; no ground, no cast shadow, no text; transparent background.
```

**Generarea 6: hangița, calea 2.** GPT Image 2.6, 1K, medium, 2:3, fundal transparent (688×1024). Imagini: R28, R29, zona de la generarea 4. 1 credit. (Calitate „medium”, nu „high”, ca proba să încapă în 10 credite; omul are 250 px pe ecran.)

```
A character sprite for a 2D game, full figure on a transparent background: the innkeeper of image 1, the same person (the same face, the same grey hair in a loose bun, the same plump build of about fifty, the same brick-red wool dress with rolled-up sleeves, the same cream linen apron stained with flour, the same worn leather boots), now sweeping a doorstep with a besom broom (a bundle of twigs tied to a long wooden stick). She stands in three-quarter profile facing right, leaning slightly forward, both hands on the broomstick, the twigs touching the ground by her feet on the right, her eyes on her work, calm face, mouth closed. She does not look at the viewer. No tray, no bread, no jug. Rendered in exactly the style of image 2, an existing character sprite of the same game: realistic painted-3D look, natural proportions, earthy stained cloth, soft warm light, matte, not glossy, not saturated, no outlines. Warm low sunlight from the left, as in the scene of image 3 (image 3 is only for the light, do not draw the building). The whole figure and the whole broom inside the frame with a small empty margin; no ground, no cast shadow, no text; transparent background.
```

**Generarea 7: portretul, calea 1.** Nano Banana 3, 2K, 3:4, fundal transparent (1752×2336). Imagini: R37, R28. 0,75 credite.

```
Edit image 1, a dialogue portrait of a 2D game: a woman's bust from the waist up on a transparent background, turned three-quarters towards the left of the picture. Keep its framing, the size of the figure in the frame, its lighting and its rendering style (realistic painted-3D look, soft warm light from the left, natural skin, earthy cloth). Replace the woman with the innkeeper of image 2, the same person: the same face with rosy cheeks, the same grey hair in a loose bun with stray strands, a plump woman of about fifty, the same brick-red wool dress with rolled-up sleeves and the same cream linen apron with its straps over the shoulders. Neutral, kind, attentive expression, mouth closed, looking towards the left of the picture at the person she is talking to, not at the viewer. No tray, no bread, no jug; her arms hang down and leave the frame. The bust is cut by the bottom edge of the frame at the waist, like image 1. Transparent background, no text.
```

**Generarea 8: portretul, calea 2.** GPT Image 2.6, 1K, high, 3:4, fundal transparent (880×1168). Imagini: R28, R37. 1,25 credite.

```
A dialogue portrait for a 2D game, on a transparent background: the bust, from the waist up, of the innkeeper of image 1, the same person: the same face with rosy cheeks, the same grey hair in a loose bun with stray strands, a plump woman of about fifty, the same brick-red wool dress with rolled-up sleeves and the same cream linen apron with its straps over the shoulders. Framing, size of the figure in the frame, lighting and rendering style exactly as in image 2, an existing dialogue portrait of the same game: turned three-quarters towards the left of the picture, realistic painted-3D look, soft warm light from the left, natural skin, earthy cloth, matte, not glossy, not saturated, no outlines. Neutral, kind, attentive expression, mouth closed, looking towards the left of the picture at the person she is talking to, not at the viewer. No tray, no bread, no jug; her arms hang down and leave the frame. The bust is cut by the bottom edge of the frame at the waist, as in image 2. Transparent background, no text.
```

**Generarea 9, respinsă: hanul luminat.** Nano Banana 3, 2K, 16:9 (2720×1530). Imagini: `zone/han_c1_noapte.png`, taverna luminată (`VN/Actul 1/Harta Satul/Taverna/Taverna - imagine de zona noaptea cu oameni.png`), `zone/han_c1.png`. 0,75 credite. E în `generate/c1_zona_han_noapte_luminat_nanobanana3_gen1.png`.

```
Edit image 1, a night picture of a roadside inn for a 2D game. Keep everything exactly as it is: the same framing, the same building and objects in the same places, the same dark blue moonless night, the same sky with stars. Change only the light: the inn is open in the evening, so light its windows and lanterns from inside. The ground-floor lattice windows and the two iron lanterns by the door glow warm amber, and the small dormer windows glow faintly; warm light spills softly onto the stone wall around them, the door, the porch posts, the bench and the table under the gallery, the doorstep, the firewood and the packed dirt just in front of the door. The upper-floor windows stay dark. Everything farther from the windows stays in the cold dark blue of the night. Image 2 shows how a lit building looks at night in this game (the same strength and colour of light, the same soft spill): match it. Image 3 is the same inn by day, only to show which windows and lanterns exist. No people, no smoke, no moon, no text.
```

De ce a fost respinsă: ca noapte arată bine, dar modelul a luat din taverna luminată și parterul ei (ușa la mijloc, două geamuri cu obloane, masa) și l-a pus sub cerdacul hanului; a schimbat și cadrul. Nu mai e hanul de zi, deci nu poate sta peste el.

### Ce s-a făcut din unealtă (fără credite)

Comenzile, din rădăcina proiectului (`G` = `Surse/Satuc/nou/generate`, `N` = `Surse/Satuc/nou`, `B` = `Surse/Baum`):

```
# hanul tăiat din harta de acum (calea 0; și referință pentru generările 1 și 2)
python Tools/img/taie_piesa.py --harta Surse/Satuc/harta/harta.png --noapte Surse/Satuc/harta/harta_noapte.png --loc han --pana 5 --zdrente 4 --inaltime 1200 --contur "0.6928,0.6331 0.7075,0.6184 0.7093,0.5791 0.7433,0.4811 0.8738,0.4811 0.8913,0.5415 0.8931,0.5301 0.9146,0.5301 0.9170,0.5579 0.9290,0.5579 0.9565,0.6314 0.9455,0.6788 0.9593,0.7164 0.9768,0.7017 0.9882,0.7115 0.9882,0.7409 0.9602,0.7802 0.9216,0.8047 0.8738,0.8063 0.7856,0.8047 0.7507,0.7834 0.7332,0.7769 0.7102,0.7655 0.7047,0.7213 0.6928,0.7034" N/harta/piesa_han_c0

# piesa căii 1: marginea curățată, tăiată la ce se vede; apoi noaptea
python Tools/img/margine_curata.py G/c1_piesa_han_seedream55_gen1.png t.png --strange 1
python Tools/img/curata_desen.py t.png N/harta/piesa_han_c1.png --margin 8
python Tools/img/aliniaza.py B/harta/piesa_taverna.png B/harta/piesa_taverna_noapte.png taverna_noapte_aliniata.png
python Tools/img/noapte_ca_baum.py N/harta/piesa_han_c1.png N/harta/piesa_han_c1_noapte.png --pereche B/harta/piesa_taverna.png taverna_noapte_aliniata.png

# zona căii 1: cadrată pe clădire, roșul împins spre brun, ascuțită până la claritatea tavernei
python Tools/img/potoleste_zona.py G/c1_zona_han_seedream55_gen1.png N/zone/han_c1.png --decupaj 98,92,1787,1042 --fara-rosu --ascute 0.7 --jos -
# noaptea ei și varianta luminată
python Tools/img/noapte_ca_baum.py N/zone/han_c1.png N/zone/han_c1_noapte.png --pereche B/taverna/taverna_zona.png B/taverna/taverna_zona_noaptea.png
python Tools/img/noapte_ca_baum.py N/zone/han_c1.png N/zone/han_c1_noapte_luminat.png --pereche B/taverna/taverna_zona.png B/taverna/taverna_zona_noaptea.png --luminat 328,662,378,748 --luminat 525,668,658,768 --luminat 836,676,878,756 --luminat 1108,688,1158,765 --luminat 1252,702,1302,788 --revarsare 1.6

# zona căii 2: potolită până în intervale (întunecată la 0,45, saturație ×0,96)
python Tools/img/potoleste_zona.py G/c2_zona_han_gptimage26_gen1.png N/zone/han_c2.png --auto --jos -

# calea 0: zona de acum, strânsă pe clădire și potolită; noaptea ei
python Tools/img/potoleste_zona.py Surse/Satuc/zone/han.png N/zone/han_c0_strans.png --pe-cladire 330,115,1590,790 --auto --tinta-claritate 220
python Tools/img/potoleste_zona.py Surse/Satuc/zone/han_noapte.png N/zone/han_c0_strans_noapte.png --decupaj 228,90,1692,913 --sigma 0.45 --noapte

# hangița și portretul
python Tools/img/margine_curata.py G/c1_hangita_matura_seedream55_gen1.png t.png
python Tools/img/curata_desen.py t.png N/oameni/hangita_matura_c1.png --margin 6
python Tools/img/margine_curata.py G/c1_portret_hangita_nanobanana3_gen1.png t.png
python Tools/img/curata_desen.py t.png N/portrete/hangita_normal_c1.png --margin 0
```

Piesele și oamenii căii 2 au trecut prin aceleași două unelte.

### Ce nu e bine încă (de văzut la judecată)

- **Zona căii 1 a ieșit din model mai moale decât taverna** (claritate 102 față de 196) și cu hanul pe 74% din înălțime. Am strâns cadrul (84%) și am ascuțit-o din unealtă până la 200. La 1:1 nu se văd urme de ascuțire, dar rămâne o imagine mărită cu 7%.
- **Colțul din stânga jos** (stâlpul de gard estompat și bolovanii) e aproape cel al tavernei: a rămas din imaginea de bază. E prim-plan estompat, nu o clădire, dar cine pune cele două imagini alături îl recunoaște.
- **Tencuiala hanului e mai curată** decât a tavernei (mai puține pete), iar piatra parterului mai cenușie.
- **Piesa căii 1 e mai moale** decât piesa tavernei (claritate 316 față de 466) și mai puțin colorată (13% foarte saturați față de 23%). E în intervale, la capătul de jos.
- **Noaptea din unealtă e recolorată, nu luminată din nou**: fața dinspre soare a hanului rămâne puțin mai deschisă, iar cerul păstrează norii zilei. Taverna Baumului are cer senin, cu Calea Lactee.
- **Hanul luminat din unealtă** are geamurile și felinarele aprinse și puțină lumină pe zid; taverna luminată a Baumului revarsă mai multă lumină pe prispă și pe mese.
- **Portretul are poza lui Agnes** (același cadru, aceeași întoarcere a capului), fiindcă portretul ei a fost baza. Fața, părul și hainele sunt ale hangiței.
- **Hangița n-are umbră sub tălpi** în joc (nimeni pus cu `personaj=` nu are): în `planse/08_hangita_in_scena.jpg` se vede fără umbră, cum ar fi acum. Umbra e trecută în `integrare.md`.
- **Seedream a fost folosit la 1,5K, nu la 2K** cum spunea planul: dă 2048×1152, destul pentru joc, cu 1 credit în loc de 1,5.

### Alegerile făcute în locul autorului

- **Calea**: imaginea Actului 1 ca bază, editată (calea 1), în locul generării cu referințe.
- **Zona hanului**: nouă, nu cea de acum strânsă și potolită.
- **Geamurile, noaptea**: stinse; doar hanul are o variantă luminată, cât e deschis (18–23). E răspunsul recomandat.
- **Ziua, geamurile și felinarele hanului sunt aprinse**, ca la taverna Baumului.
- **Cerul hanului**: albastru cu nori albi (răspunsul recomandat pentru han).
- **Firma**: calul rămâne pe firma hanului, cu halba; steagurile cu rombul auriu țin de grajduri și de casa mesagerilor, nu de han.
- **Calul înșeuat de la jgheab** nu mai e la han (răspunsul recomandat: e al arcașei și stă la casa mesagerilor).
- **Hangița**: fața și hainele de acum, neschimbate, cu rochia cărămizie; s-a schimbat doar ce face și unde se uită.
- **Mărimea ei în scenă**: 0,225 din ecran, în fața pragului (în Baum, afară: 0,19–0,35).
- **Piesa pe hartă**: 0,32 din ecran (planul: 0,30–0,34).
- **Nopțile**: din unealtă, nu generate.
- Haina boierului, înfățișarea arcașei, steagurile și semnul birului nu apar la han: rămân pentru etapele lor.

### Ce urmează, pe calea 1

| Etapa | Ce | Credite, cam |
|---|---|---|
| harta goală, zi (noaptea din unealtă) | harta goală a Baumului ca bază, alt teren | 1–2 |
| celelalte cinci piese (nopțile din unealtă) | câte 1 | 5 |
| celelalte patru zone (nopțile din unealtă) | câte 1 | 4 |
| sala hanului | sala tavernei ca bază | 1 |
| opt poze de oameni și murgul | câte 1 | 9 |
| paisprezece portrete | câte 0,75 | 10,5 |
| | **în total, cam** | **31** |

Cu cele 10 ale probei, sătucul ar ajunge la vreo 41 de credite din 75. Rămâne loc pentru refaceri.
