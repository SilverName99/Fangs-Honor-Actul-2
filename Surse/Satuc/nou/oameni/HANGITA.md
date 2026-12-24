# Hangița sătucului cu cai

Cerută de autor pe 24 decembrie 2026: hangița de până acum semăna cu Agnes, iar ea „trebuie să arate diferită de cea din satul Baum… evident!”. Acum e altă femeie: alt trup, altă față, alt păr, alte culori.

**Începe cu `../planse/hangita_noua.png`** (Agnes, cea veche tăiată, cea nouă în toate pozele, apoi toate femeile din Baum și din sătuc la 90 de pixeli) și cu `../planse/hangita_noua_in_scena.png` (la hanul ei și în dialog cu Vale).

Înfățișarea și povestea ei sunt „propuse de Claude”. Numele e de hotărât.

## Imaginile

| Fișier | Ce e |
|---|---|
| `oameni/hangita_model.png` | **modelul**: în picioare, cu scândura, pâinea și ulciorul (532×1200) |
| `oameni/hangita_matura.png` | mătură pragul, cu ochii la mătură (763×1201) |
| `portrete/hangita_normal.png` | portretul „normal” din dialog (1293×1745); brațul din dreapta, reparat în runda a doua: `planse/hangita_portret_brat.png` |
| `generate/hangita_noua_model_mare.png`, `hangita_noua_matura_mare.png` | aceleași două poze, mari (2125 și 2149 px înălțime): pe acestea le dai ca referință |
| `generate/hangita_noua_B1…B8_*.png` | cele opt generări, neatinse |

## Cum arată

Cuvintele de aici sunt bune pentru orice imagine viitoare.

- **Statura**: înaltă și osoasă, mai înaltă decât celelalte femei (în scenă, cu vreo 8%); trupul are aproape opt capete. Umeri lați și drepți, gât lung, piept plat, șolduri înguste, picioare și antebrațe lungi.
- **Mâinile**: mari, osoase, de muncă, cu încheieturile roșii.
- **Vârsta**: vreo 45 de ani.
- **Fața**: lungă, îngustă, cu pomeții sus și obrajii supți; nas drept și puternic, bărbie lungă, gură lată cu buze subțiri.
- **Ochii**: cenușii, obosiți, cu riduri de râs. Sprâncene deschise, ca paiul.
- **Pielea**: deschisă, bătută de vânt, roșie pe pomeți și pe nas.
- **Părul**: drept, blond ca paiul, încărunțit la tâmple, cu cărare pe mijloc, lipit de cap. **Două cozi lungi**, câte una pe fiecare umăr, legate cu șnur de piele.
- **Hainele**:
  - rochie de lână galben-ocru stins, ca muștarul uscat, lungă până la gleznă, cu mânecile suflecate până la cot și petice maro la poale;
  - vestă scurtă, maro închis, îmblănită cu oaie, deschisă în față, cu cusături groase;
  - șorț lung, cenușiu ca de cărbune, legat la brâu (fără pieptar și fără bretele), cârpit;
  - un inel mare de fier cu patru chei vechi, în fața șorțului;
  - cizme scurte, maro, purtate.
- **Firea**: caldă, dar obosită. Întâi îți pune masa, apoi întreabă. Bărbatul ei, mesager, nu s-a mai întors. Jumătate de zâmbet și ochi care numără cine a intrat.
- **Nu e** nici frumoasă, nici caraghioasă: o femeie simplă dintr-o stație de cai săracă, toamna.

**Ce nu are niciodată**, ca să nu semene cu nimeni:
- coc, bucle sau basma (Agnes, Marta, Miriam, crescătoarea);
- o singură coadă (Kaia, arcașa, Morwen);
- roșu, alb sau șorț crem (Agnes, hangița veche);
- trup plin sau obraji rotunzi.

### Pentru prompt (în engleză, de lipit)

```
the innkeeper of a poor roadside inn, about forty-five: very tall and rawboned, nearly eight heads tall, a small head on a long neck, wide square shoulders, flat chest, long arms and legs, big bony working hands; a long, narrow, bony face with high wide cheekbones, hollow cheeks, a long straight strong nose, a long firm chin and a wide thin-lipped mouth, tired light-grey eyes with fanned laughter lines, pale straw-coloured eyebrows, fair skin reddened by the wind over the cheekbones and the nose; straight straw-blond hair going silver, parted in the middle and combed flat, in TWO long plaits over her shoulders, tied with leather strings; a muted ochre-yellow wool dress like dry mustard, ankle-length, sleeves pushed up to the elbows, brown patches at the hem; a short dark-brown vest lined with sheepskin, open at the front; a long charcoal-grey linen apron tied at the waist (no bib, no straps), mended; a big iron ring with four old keys at the front of the apron; worn brown ankle boots. No bun, no curls, no headscarf, no red, no white, no cream apron.
```

## Cum faci o imagine nouă cu ea

1. **Altă poză**: Nano Banana 3, 2K, fundal transparent, 0,75 credite. Imagini: `generate/hangita_noua_model_mare.png` (pe fundal gri simplu) și `generate/hangita_noua_B4_fata_nanobanana3.png`. Promptul de la B5, cu altă poză. A ieșit din prima.
2. **Alt portret (tristă, speriată, supărată)**: pornește de la `portrete/hangita_normal.png` și cere să se schimbe doar expresia, ca la Finn. Nu porni de la B8: originalul are încă dunga portocalie pe mânecă.
3. **Nu da ca bază portretul altui om din Actul 1.** Fața lui trece în a ei (așa a ieșit portretul vechi cu fața lui Agnes). Pentru lumină și pensulă, dă-l ca a doua imagine, de preferat un bărbat.
4. **Pensula**: Seedream 5.5 pictează cel mai aproape de Actul 1. Nano Banana 3, de la zero, desenează cu contur negru; la editare păstrează pictura.
5. **Nu muta soarele din unealtă pe jumătate.** Dacă stingi o dungă de lumină, stinge-o toată: ce rămâne din ea e pictat de model ca un lucru adevărat (așa a apărut dunga de pe mânecă). Uită-te apoi la brațul din partea stinsă, la mărimea din joc și de aproape.
6. La sfârșit: `margine_curata.py`, `curata_desen.py`, apoi `masoara_baum.py --tip om`.

## Cifrele

Oamenii Baumului: luminozitate 0,38–0,57 · culoare 40–71 · foarte saturați 16–54% · contur străveziu sub 5%.

| | Luminozitate | Culoare | Foarte saturați | Contur străveziu |
|---|---|---|---|---|
| Modelul | 0,41 | 46 | 35% | 1,5% |
| Mătură pragul | 0,40 | 47 | 32% | 2,5% |
| Portretul | 0,42 | 46 | 34% | 1,8% |
| Baum: Miriam la vatră | 0,40 | 49 | 25% | 2,2% |
| Baum: portretul Martei | 0,43 | 47 | 21% | 2,3% |

Pielea are nuanța oamenilor din Actul 1: 19–20° (Marta 21–22°, Bram 20°).

## De pus în joc

- **La han, afară** (`integrare.md`, 3.1): `personaj=hangita|Surse/Satuc/oameni/hangita_matura.png|0.262|0.872|0.235|6|23`. Scara e 0,235, nu 0,225: e mai înaltă. În planșă are sub tălpi o umbră pusă de mână; în joc umbra mai trebuie adăugată (`integrare.md`, 2.2).
- **Portretul**: `portret=hangita|normal|Surse/Satuc/portrete/hangita_normal.png`.
- **Până intră hanul nou**, `hangita_model.png` poate lua locul pozei de acum din joc (`Surse/Satuc/oameni/hangita.png`): are aceeași treabă, pâinea și ulciorul.
- **Atenție**: `README.md`, `integrare.md` și planșele 07–10 din folderul sătucului arată încă hangița veche. Comenzile de acolo pentru hangiță și portret (din `c1_hangita_matura…` și `c2_portret_hangita…`) nu se mai rulează: ar pune-o pe cea veche peste cea nouă.

## Imaginile respinse

Nu se folosesc și nu se dau ca referință pentru ea.

| Imaginea | De ce |
|---|---|
| `Surse/Satuc/oameni/hangita.png` (cea din joc) | e Agnes: plinuță, coc cărunt, șorț crem, rochie roșie |
| `proba/hangita_matura_c1.png`, `proba/hangita_matura_c2.png` | aceeași femeie, măturând |
| `proba/hangita_normal_c1.png` | fața lui Agnes, cu părul cărunt |
| `proba/hangita_normal_c2.png` | aceeași femeie ca în joc |
| `generate/hangita_noua_B2_…`, `B3_…` | femeia e cea bună, pictura nu: contur negru (B2), tușe plate (B3) |
| `proba/hangita_normal_cu_dunga.png` | portretul ei din prima rundă: o dungă portocalie pe mânecă și trei pete pe manșetă și pe antebraț |

Cele vechi erau la `oameni/hangita_matura_c1.png`, `_c2.png` și `portrete/hangita_normal_c1.png`, `_c2.png`. Acum sunt toate patru în `proba/`, neschimbate.

## Cum s-a făcut

**7 credite din 9**, din cele 75 ale sătucului. Runda a doua (repararea brațului din portret) a fost făcută din unealtă: 0 credite. Registrul: `_teste/revizie/implementare/credite_elian_hangita.md`.

Pe scurt: prima candidată avea pictura Actului 1, dar era o femeie prea blândă. A doua era femeia bună, desenată cu contur negru. Am păstrat pictura uneia și omul celeilalte.

`VN/` = `Fangs&Honor Visual Novel/Actul 1/Personaje/`, pe desktop. Pozele Actului 1 au fost date doar pentru pensulă; promptul spune că ea nu seamănă cu niciunul.

| Nr. | Ce | Model | Imaginile date | Credite | Verdict |
|---|---|---|---|---|---|
| B1 | candidata 1 | Seedream 5.5, 1,5K, 9:16 | `VN/Miriam Lightfinder/Miriam piata.png` (din spate), `VN/Negustorul/Negustor normal.png`, `VN/Bram Emberforge/Bram A pose fata.png` | 1 | pictura păstrată |
| B2 | candidata 2 | Nano Banana 3, 2K, 9:16 | aceleași trei | 0,75 | omul păstrat, pictura nu |
| B3 | candidata 3 | Seedream 5.5, 1,5K, 9:16 | B2 fără contur (din unealtă), apoi aceleași trei | 1 | fața aleasă, hainele nu |
| B4 | fața și mâinile, pe pictura din B1 | Nano Banana 3, 2K, 1:1 | bustul din B1, înălțat din unealtă; capul din B3 | 0,75 | **păstrat** |
| B5 | mătură pragul | Nano Banana 3, 2K, 3:4 | modelul întreg; B4 | 0,75 | **păstrat** |
| B6 | portretul, trecerea 1 | Nano Banana 3, 2K, 4:5 | bustul din B4, întors spre stânga; `VN/Negustorul/Negustor normal.png` | 0,75 | fața bună; lipsea un braț |
| B7 | portretul, trecerea 2 | Seedream 5.5, 1,5K | B6; Negustorul; `VN/Bram Emberforge/Bram Emberforge normal.png` | 1 | brațul și lumina bune; pielea prea roz |
| B8 | portretul, trecerea 3 | Seedream 5.5, 1,5K | B7, reluminat și estompat din unealtă; Negustorul; `VN/Marta/mama_finn_normal.png` | 1 | **păstrat** |

Toate cu fundal transparent.

### Din unealtă, fără credite

- **B1, înălțată**: poalele lungite cu 17%, capul micșorat la 88%, gâtul mai lung, umerii mai lați și mai drepți, fusta strânsă cu 12%. De la vreo șase capete și jumătate la aproape opt.
- **Rochia**: de la portocaliu la ocru stins (nuanța cu 3–4° spre galben).
- **Modelul**: jumătatea de sus din B4, cea de jos din B1. Cheile sunt ale candidatei B3, tăiate și agățate în fața șorțului.
- **Pielea** modelului și a pozei cu mătura: de la roz spre bronzul Actului 1.
- **Portretul**, între B7 și B8: soarele mutat în stânga, dunga luminoasă din dreapta stinsă, tușele estompate, ca modelul să le picteze din nou. După B8, rochia adusă la ocrul din figuri.
- **Portretul, brațul din dreapta (runda a doua)**: pe mânecă rămăsese o dungă portocalie care nu ținea de nimic, iar pe manșetă și pe antebraț trei pete la fel. Veneau din „dunga luminoasă din dreapta stinsă” de mai sus: fusese stinsă doar la margine. Reparate fără generare nouă:
  - pânza: mâneca e desfășurată după conturul ei, țesătura bună de alături e continuată până la margine din bucăți potrivite fir la fir, apoi e pusă la loc pe braț;
  - culoarea: ocrul de alături, puțin mai închis spre margine; pe contur, o lumină caldă de vreo doi pixeli;
  - cusătura umărului merge mai departe, până la margine; nodul ei e cel vechi;
  - manșeta și antebrațul: umplute din culoarea și din firul de alături.
  - S-au schimbat 2,4% din pixelii portretului, toți în dreapta (x 1086–1280, y 905–1728). Fața, părul, restul hainelor și decupajul sunt neatinse, pixel cu pixel.
- **Marginile**: `margine_curata.py` și `curata_desen.py`. Fără halou pe negru, alb, verde și albastru de noapte; nicio umbră pictată.

### Prompturile, întregi

**B1, candidata 1.**

```
A character sprite for a 2D story game: one woman standing, full figure from the top of her head to her boots, on a transparent background with nothing around her.

Images 1, 2 and 3 are references for the BRUSH ONLY, the way this game paints its people: realistic painted rendering with natural proportions; coarse hand-woven cloth with visible weave, big hand stitches, a few mended patches and worn hems; natural skin with pores and small wrinkles; fine separate strands of hair; soft warm low late-afternoon sunlight from the left with a thin warm rim on the edges; a muted earthy palette; matte, no outlines. Do not copy any person or any costume from them. The woman must resemble none of them.

THE WOMAN, a new person: the innkeeper of a poor roadside inn at a horse station, in autumn. About forty-five years old. Tall and rawboned, almost eight heads tall, with long legs, long forearms, broad square shoulders, a long neck, a flat strong body and big bony working hands. A long narrow face with high cheekbones and slightly hollow cheeks, a straight strong nose, a firm long chin, thin lips, pale straw-coloured eyebrows, grey eyes with laughter lines, fair skin reddened by the wind over the cheekbones. Straight, smooth, straw-blond hair going silver, parted in the middle and combed flat to the head, worn in TWO long straight plaits, one over each shoulder, hanging down the front to her waist, each tied with a leather string. No bun, no curls, no loose cloud of hair, no headscarf.

HER CLOTHES: a muted ochre-yellow wool dress, the colour of dry mustard, ankle-length, with the sleeves pushed up to the elbows; over it a short dark-brown vest lined with sheepskin, open at the front, the pale fleece showing along its edges and armholes; a long charcoal-grey linen apron tied at the waist (no bib, no straps over the shoulders), hanging below the knees, faded and mended; a leather belt with a big ring of iron keys hanging at her hip; worn brown ankle boots. No red, no white, no cream apron.

POSE: she stands upright with her weight on one leg, her body turned three-quarters towards the right side of the picture, and carries in front of her, at waist height, a plain wooden board with a round dark loaf of bread and a small clay jug on it. Both hands hold the board, one at each short end, thumbs on top and fingers underneath, five well-drawn fingers on each hand.

EXPRESSION: warm but tired, a half-smile with closed lips; her eyes look past the viewer, to the right, at the people who have just come in, as if counting them. A plain, weathered woman, not a beauty, not a comic figure.

The whole figure is inside the frame with a small empty margin on every side. No ground, no cast shadow, no scenery, no text.
```

**B2, candidata 2.**

```
A character sprite for a 2D story game: one woman standing, full figure from the top of her head to her boots, on a transparent background with nothing around her.

Images 1, 2 and 3 are references for the BRUSH ONLY, the way this game paints its people: realistic painted rendering with natural proportions; coarse hand-woven cloth with visible weave, big hand stitches, a few mended patches and worn hems; natural skin with pores and small wrinkles; fine separate strands of hair; soft warm low late-afternoon sunlight from the left with a thin warm rim on the edges; a muted earthy palette; matte, no outlines. Do not copy any person, any pose or any costume from them. The woman must resemble none of them.

HER BUILD comes first: a very tall, rawboned countrywoman, a head taller than other women. Eight heads tall: a small head on a long neck, very long legs, long forearms, wide square shoulders as straight as a yoke, big collarbones, flat chest, narrow hips, big bony hands with thick knuckles. Lean and strong from hauling water and hay, never plump, never dainty.

HER FACE: about forty-five. A long, narrow, bony face: high wide cheekbones, hollow cheeks, a long straight strong nose, a long firm chin, a wide thin-lipped mouth. Pale straw-coloured eyebrows, tired grey eyes with deep laughter lines, fair skin roughened and reddened by the wind over the cheekbones and the nose. A plain, weathered, likeable face, not a beauty, not a comic figure.

HER HAIR: straight, smooth, straw-blond going silver, parted exactly in the middle and combed flat to the skull, worn in TWO long straight plaits, one over each shoulder, hanging down the front to her waist, each tied with a leather string. No bun, no curls, no headscarf.

HER CLOTHES: a muted ochre-yellow wool dress, dull like dry mustard or old lichen, ankle-length, with the sleeves pushed up to the elbows; over it a short dark-brown vest lined with sheepskin, open at the front, the pale fleece showing along its edges and armholes; a long charcoal-grey linen apron tied at the waist (no bib, no straps over the shoulders), hanging below the knees, faded and mended; a leather belt with a big iron ring holding five or six old iron keys at her hip; worn brown ankle boots. No red, no white, no cream apron.

POSE: she stands upright with her weight on one leg, her body turned three-quarters towards the right side of the picture, and carries in front of her, at waist height, a plain wooden board with a round dark loaf of bread and a small clay jug on it. Both hands hold the board, one at each short end, thumbs on top and fingers underneath, five well-drawn fingers on each hand.

EXPRESSION: warm but tired, a small crooked half-smile with closed lips; her eyes look past the viewer, to the right, at the people who have just come in, as if counting them.

The whole figure is inside the frame with a small empty margin on every side. No ground, no cast shadow, no scenery, no text. Transparent background.
```

**B3, candidata 3.**

```
A character sprite for a 2D story game: one woman standing, full figure from the top of her head to her boots, on a transparent background with nothing around her.

Image 1 is a rough, soft design sketch of WHO SHE IS. Keep the person of image 1: the same tall rawboned build (nearly eight heads tall, a small head on a long neck, wide square shoulders as straight as a yoke, long arms and legs, flat chest, big bony hands), the same long narrow bony face (high wide cheekbones, hollow cheeks, a long straight strong nose, a long firm chin, a wide thin-lipped mouth, tired grey eyes with laughter lines, cheeks and nose reddened by the wind), the same straight hair parted in the middle and combed flat, in TWO long plaits over her shoulders, the same clothes and the same pose.

Images 2, 3 and 4 are references for the BRUSH ONLY, the way this game paints its people. Paint her anew, from scratch, exactly in that brush: realistic painted rendering with natural proportions, NO outlines, soft gradual shading; coarse hand-woven cloth with visible weave, big hand stitches, mended patches and worn frayed hems; real sheepskin and worn leather; natural skin with pores and small wrinkles; fine separate strands of hair; soft warm low late-afternoon sunlight from the left with a thin warm rim on the edges; a muted earthy palette; matte. Do not copy any person or any costume from images 2, 3 and 4. She must resemble none of them.

DETAILS: she is about forty-five years old. Her hair is straw-blond going silver at the temples; pale straw-coloured eyebrows; each plait is tied with a leather string. A muted ochre-yellow wool dress, dull like dry mustard, ankle-length, with the sleeves pushed up to the elbows; over it a short dark-brown vest lined with sheepskin, open at the front; a long charcoal-grey linen apron tied at the waist (no bib, no straps over the shoulders), hanging below the knees, faded and mended; a leather belt with a big iron ring holding four or five old iron keys at her hip; worn brown laced ankle boots with grey wool stockings. No red, no white, no cream apron.

POSE: upright, weight on one leg, body turned three-quarters towards the right side of the picture. She carries in front of her, at waist height, a plain wooden board with a round dark loaf of rye bread and a small clay jug on it. Both hands hold the board, one at each short end, thumbs on top and fingers underneath, five well-drawn fingers on each hand.

EXPRESSION: warm but tired, a small half-smile with closed lips; her eyes look past the viewer, to the right, at the people who have just come in, as if counting them. A plain, weathered, likeable woman, not a beauty, not a comic figure.

The whole figure is inside the frame with a small empty margin on every side. No ground, no cast shadow, no scenery, no text.
```

**B4, fața și mâinile.**

```
Edit image 1. It is the upper half of a character in a painted 2D game: a woman carrying a board with bread and a jug. Change ONLY her face, her neck, her forearms and her hands. Image 2 is the design of the new face.

THE NEW FACE: give her the face of the woman in image 2, clearly the same person: a long, narrow, bony face with high wide cheekbones and hollow cheeks, a long straight strong nose, a long firm chin and jaw, a wide thin-lipped mouth, deep-set tired light-grey eyes with fanned laughter lines, pale straw-coloured eyebrows, two fine lines between the brows, skin roughened and reddened by the wind over the cheekbones and the nose. About forty-five years old, plain, weathered and likeable, not pretty, not sweet, not old. A small tired half-smile with closed lips, a little higher on one side. Her eyes look to the right, past us, at the people who have just come in, as if counting them. The head keeps the same place, the same size and the same three-quarter turn to the right as now.

THE BODY: a long neck with visible tendons and strong collarbones; long, lean, sinewy forearms with visible veins; big bony working hands with thick reddened knuckles, holding the board exactly where and how they hold it now, thumbs on top, five fingers on each hand.

KEEP EVERYTHING ELSE exactly as it is in image 1: the framing, the pose, the width of the shoulders, the straw-blond hair parted in the middle with a little silver at the temples and the two long plaits, the brown vest with sheepskin, the ochre-yellow dress, the grey apron, the board, the dark loaf, the jug, the warm low sunlight from the left with its thin warm rim of light.

ABOVE ALL keep the way image 1 is painted, also in the parts you change: the same soft, realistic, finely shaded painted rendering, the same warm skin tones, pores and fine separate hairs. No outlines, no visible flat brush strokes, nothing more drawn or flatter than now. Take from image 2 only the features of the face, never its painting style or its cooler colours.

Transparent background, no text.
```

**B5, mătură pragul.**

```
Image 1 is a character of a painted 2D story game: the innkeeper of a poor roadside inn. Image 2 is a closer view of the same woman. Make a new picture of exactly THE SAME WOMAN, now at work: she is sweeping the doorstep with a birch broom.

SAME PERSON: the same long, narrow, bony face with high cheekbones, hollow cheeks and a long straight strong nose, wind-reddened cheeks, pale eyebrows; the same straight straw-blond hair going silver, parted in the middle, in two long plaits tied with leather strings; the same tall rawboned build, nearly eight heads tall, long legs, wide square shoulders, long forearms, big bony hands.
SAME CLOTHES, with the same colours, patches and stitches: the ochre-yellow wool dress with sleeves pushed up to the elbows and the brown patches at the hem, the short dark-brown vest lined with sheepskin, the long charcoal-grey linen apron tied at the waist with its mended patch, the big iron ring with four old keys hanging at the front of the apron, the worn brown boots.

NEW POSE: full figure, three-quarter view, turned towards the right side of the picture. She leans a little forward from the hips, one foot half a step ahead, and sweeps. Both hands hold the long wooden broomstick, five fingers on each hand closed around it: one hand high, in front of her chest, the other lower, at the height of her hip. The stick slants down to the right; at its end a bundle of thin birch twigs, bound with withies, brushes the ground in front of her feet, on the right. Her head is bent and her eyes look down at the broom, eyelids lowered; mouth closed, calm, tired, lost in thought. The plaits hang forward from her shoulders. She does not look at us. No board, no bread, no jug.

SAME PAINTING as image 1, exactly: soft, realistic, finely shaded painted rendering with natural proportions; coarse woven wool and linen with visible weave, real sheepskin and worn leather, natural skin, fine separate hairs; warm low late-afternoon sunlight from the left with a thin warm rim of light; muted earthy colours; matte. No outlines, no flat brush strokes, nothing more drawn, flatter or cooler than image 1.

The whole figure and the whole broom are inside the frame, with a small empty margin. No ground, no doorstep, no dust, no cast shadow, no scenery, no text. Transparent background.
```

**B6, portretul, trecerea 1.**

```
Edit image 1. It is a character of a painted 2D story game: the innkeeper of a poor roadside inn. Turn this picture into her DIALOGUE PORTRAIT.

CHANGE ONLY THIS:
1. Take away the board, the loaf of bread and her hands. Both her arms now hang down relaxed at her sides and leave the picture at the bottom; the sleeves are pushed up to the elbows; the hands are not seen. Where the bread was, paint the rest of her vest, her dress and her other arm. At the bottom of the picture the top of the charcoal-grey linen apron, tied at the waist; the bottom edge of the picture cuts her straight across.
2. The light now comes from the LEFT, as in image 2: warm low sunlight falling on her face, with a thin orange rim of light along the left edge of her forehead, nose, cheek, chin, hair, plait and shoulder, and a soft warm shadow on the right side. No bright rim on the right edge any more.
3. Expression: calm, warm but tired. The mouth stays closed; the smile is only a shadow at one corner. She looks to the left, past us, at the person she is talking to, attentively, as if counting who has come in. Never at the viewer.

KEEP EXACTLY AS IT IS: her face, feature by feature (long, narrow and bony, high wide cheekbones, hollow cheeks, long straight strong nose, long firm chin, wide thin-lipped mouth, light-grey eyes with fanned laughter lines, pale eyebrows, cheeks and nose reddened by the wind); her long neck; the straight straw-blond hair going silver, parted in the middle, in two long plaits with leather strings, one down each side of her chest; the ochre-yellow wool dress with the small leather lacing, the dark-brown vest lined with sheepskin and its stitches; the size and the place of her head in the picture; the three-quarter turn to the left; both broad square shoulders inside the picture.

PAINTING: the same soft, realistic, finely shaded painted rendering as in images 1 and 2: natural skin with pores and fine wrinkles, fine separate hairs, coarse woven wool with visible weave, real sheepskin, worn leather, muted earthy colours, matte. No outlines, no flat brush strokes, nothing drawn or cartoon-like. The neck and the face are shaded as softly as in image 2.

Image 2 is another portrait of the same game, ONLY for the light and the brush: she must not resemble the man in it, and nothing of his clothes appears. No scenery, no text. Transparent background.
```

**B7, portretul, trecerea 2.**

```
Edit image 1, a dialogue portrait from a painted 2D story game. Keep the woman exactly as she is: the same face, feature by feature (long, narrow and bony, high wide cheekbones, hollow cheeks, a long straight strong nose, a long firm chin, a wide thin-lipped mouth, light-grey eyes with fanned laughter lines, pale straw-coloured eyebrows, wind-reddened cheeks and nose), the same straight straw-blond hair going silver, parted in the middle, in two long plaits with leather strings, the same clothes, the same size and place in the picture, the same three-quarter turn to the left, the same calm, tired, half-smiling expression with closed lips, the same look to the left, past us.

Change three things:

1. HER OTHER ARM is missing. Add it at the left edge of the figure: her far upper arm, in the same ochre-yellow wool sleeve, comes out of the sheepskin-edged armhole of the left shoulder and hangs straight down beside the vest; the sleeve is pushed up at the elbow, like on the other arm; the arm leaves the picture at the bottom. No hands.

2. THE LIGHT: low, warm, late-afternoon sunlight now comes from the LEFT, as in images 2 and 3. It falls on her forehead, nose, cheek and chin, and draws a thin orange rim along the left edge of her hair, face, plait, shoulder and arm. The right side of her face, the back of her head and the right sleeve lie in soft, warm brown shadow, with no bright rim on the right edge. The whole picture is a little darker and warmer, like images 2 and 3.

3. THE BRUSH, exactly that of images 2 and 3: richer and coarser hand-woven cloth with clearly visible threads (the dress, the apron), matted sheepskin, worn and creased leather; warm, tanned, natural skin with pores and soft gradual shading; many fine separate hairs. No outlines, no smooth plastic surfaces, nothing drawn or cartoon-like.

Images 2 and 3 are other portraits of the same game, ONLY for the light and the brush: she must not resemble the men in them, and nothing of their clothes appears.

The bottom edge of the picture cuts her straight across at the waist, where the charcoal-grey linen apron is tied. No scenery, no text. Transparent background.
```

**B8, portretul, trecerea 3.**

```
Image 1 is an unfinished, blurred underpainting of a dialogue portrait for a painted 2D story game: a woman of about forty-five, the innkeeper of a poor roadside inn. Finish this painting.

KEEP EXACTLY what is in image 1: the same woman and every feature of her face (long, narrow and bony, high wide cheekbones, hollow cheeks, a long straight strong nose, a long firm chin, a wide thin-lipped mouth, light-grey eyes looking to the left, pale straw-coloured eyebrows, laughter lines, the closed mouth with the shadow of a half-smile); the same straight straw-blond hair going silver, parted in the middle, in two long plaits tied with leather strings; the same clothes; the composition, the size and the place of everything; the same colours; and the same light: low warm sun from the LEFT, a thin orange rim along the left edge of the face, hair, plait and arm, warm brown shade on the right.

PAINT IN ALL THE MISSING FINE DETAIL, exactly in the brush of images 2 and 3, two finished portraits of the same game:
- skin: real, tanned, weathered skin with fine pores, a few faint freckles, delicate thin wrinkles at the eyes and on the forehead, soft gradual shading, no visible brush strokes;
- hair: hundreds of fine separate straight hairs, straw-blond mixed with silver, a few stray hairs along the outline lit by the sun, tight well-made plaits;
- the ochre-yellow dress: coarse hand-woven wool, every thread visible, a little worn; the sheepskin: matted, curly fleece; the vest: old, creased, dark-brown leather with thick hand stitches; the apron: rough grey linen.
Depth and softness like a photograph of a real person, but painted. No outlines, no flat patches of colour, nothing drawn or cartoon-like.

Images 2 and 3 are ONLY for the brush: she must not resemble the people in them, and nothing of their hair or clothes appears.

The bottom edge of the picture cuts her straight across at the waist. No hands, no scenery, no text. Transparent background.
```
