# Meniul de pornire: imaginile (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta și scripturile `../meniu.py`, `../compune.py`, `../pregateste.py`.

## Cum e meniul Actului 1 (ca să arate la fel)

Din sursa Actului 1 (`src/stil.css`, `.meniu-principal`; `src/prolog.js`), totul „cerut de autor” acolo:

- **Fundalul**: masa prologului (`Interfata/Prologul/ui_prolog_masa.png`, 1920×1080).
- **Foaia de pergament** (`Interfata/Meniu/ui_meniu_principal_panou.png`), întinsă pe cele 46% din stânga ecranului (0–883 px din 1920), pe toată înălțimea.
- **Titlul e scris, nu e imagine**, pe trei rânduri, pe mijlocul foii:
  - „Fangs&Honor”: Dancing Script, grosime 600, 92 px, cerneală `#22160b`, cu o umbră deschisă de 1 px dedesubt (`rgba(255,245,220,0.5)`), la 92 px de marginea de sus;
  - „ACTUL I”: Georgia îngroșat, 26 px, majuscule, cu 0,32 em între litere, auriu `#b8862c`, între două linii aurii de 110×2 px care se sting spre margini, fiecare cu un romb de 9 px la capătul dinspre text;
  - subtitlul: Dancing Script 600, 56 px, auriu `#ecc96a`, cu margine închisă (`0 2px 0 #4f3409, 0 0 2px #3a2507, 0 0 6px rgba(60,35,8,.55)`).
- **Butoanele**: pergamentul `ui_meniu_buton.png` (și `_hover`), late de 310 px, cu scris Georgia îngroșat 27 px `#2a1a0e`, **fără iconițe**, câte două pe rând (22 px între rânduri, 26 între coloane); dacă rămâne unul singur pe ultimul rând, stă pe mijloc.
- **Cartea închisă** (`Interfata/Prologul/ui_prolog_coperta.png`), la 0,72 din mărimea ei, cu mijlocul la (1402, 534): acoperă x 1089–1715, y 143–925.
- **Meniul din joc** e altă piesă: tabla de lemn atârnată (`ui_meniu_panou.png`, 1728×1080 pe ecran), cu titlul pe banda albastră (Georgia îngroșat 64) și butoane mari de pergament (165 px înalte, pe două coloane), fiecare cu **iconița lui de 130 px lângă scris** (Georgia îngroșat 40).

Fonturile sunt în proiect (`Assets/Fonts/DancingScript/DancingScript.ttf`; Georgia vine din Windows), deci titlul se poate scrie direct. Pentru cine îl vrea ca imagine, l-am desenat din același font, mai jos.

## Ce am pregătit

| Fișier | Ce e | Credite |
|---|---|---|
| `masa_actul2_cu_cartea.png` (1920×1080) | **masa pentru meniul cu foaia și cartea la locul lor din Actul 1**: harta iese de sub carte, între foaie și carte, iar sabia în teacă stă sub carte. Restul mesei e masa Actului 1, neatinsă. Se folosește doar cu foaia și cartea desenate peste ea (vezi macheta 3) | 0,75 |
| `masa_actul2.png` (1920×1080) | masa pentru un meniu **fără carte**: harta Sectorului 7 desfăcută în dreapta, sabia în teacă jos (vezi macheta 2). Restul mesei e masa Actului 1, neatinsă | 0,75 |
| `masa_actul2_varianta_sabie_pe_harta.png` | prima încercare, cu sabia pusă peste hartă; păstrată ca variantă | 0,75 |
| `titlu_joc.png` (936×199) | „Fangs&Honor”, desenat din fontul Actului 1 (Dancing Script 600, cerneală), la de două ori mărimea de pe un ecran de 1920×1080; fundal transparent | 0 |
| `titlu_act.png` (927×54) | „ACTUL II” între cele două linii aurii cu romburi, la fel, la de două ori mărimea | 0 |
| `icon_iesire.png` (329×512) | iconița pentru „Ieșire”, în stilul iconițelor din meniul Actului 1: lumânarea de pe masă, abia stinsă, cu un fir de fum | 1,25 |
| `icon_iesire_usa.png` (512×471) | varianta: ușa din iconița „Continuă” a Actului 1, închisă | 1,25 |
| `icon_meniul_principal.png` (524×524) | emblema jocului din Actul 1 (`Fangs&Honor Visual Novel/ui_icon_joc.png`), neatinsă, pentru „Meniul principal” | 0 |
| `macheta_1_masa_actului1_cu_cartea.jpg` | machetă: meniul exact ca în Actul 1 (masa, foaia, cartea), cu vorbele Actului 2 | 0 |
| `macheta_2_masa_actul2_fara_carte.jpg` | machetă: cu `masa_actul2.png`, fără carte | 0 |
| `macheta_3_masa_actul2_cu_cartea.jpg` | machetă: cu `masa_actul2_cu_cartea.png`, foaia și cartea | 0 |

Machetele **nu sunt jocul**: sunt făcute din piesele Actului 1, așezate după cifrele din CSS-ul lui, doar ca să se vadă imaginile împreună. Subtitlul din ele, „Drumul spre Altaris”, e cel ales în planul turei (numele misiunii principale); rămâne al tău de hotărât, de aceea nu l-am făcut imagine.

**Ce recomand:** macheta 3 (masa cu harta sub carte): e meniul Actului 1, cu ceva al Actului 2 pe masă. Dacă nu-ți place harta, macheta 1 e meniul Actului 1 întocmai, fără nicio imagine nouă.

**Ce există deja în Actul 1 și nu trebuie generat:** butoanele (`ui_meniu_buton*.png`), tabla meniului din joc (`ui_meniu_panou.png`), iconițele „Joc nou”, „Continuă”, „Opțiuni”, „Galerie”, „Încarcă”, „Salvează” (`Interfata/Meniu/ui_icon_*.png`), ecran complet (`pe harta/ui_icon_ecran.png`), sunet pornit și oprit (`Prologul/ui_prolog_muzica.png`, `ui_prolog_fara_muzica.png`). Lipsea doar „Ieșire” (Actul 1 se juca în browser).

## Cum s-au făcut

**Mesele** sunt editări ale mesei Actului 1 (Nano Banana 3, 2K, 16:9). Modelul repictează puțin toată imaginea, așa că `../compune.py` pune înapoi peste masa Actului 1 doar ce s-a schimbat cu adevărat (harta, sabia și umbrele lor): restul rămâne pixel cu pixel masa ta. Sursele generate, neatinse, sunt în `generate/`.

Referințe la toate trei: imaginea 1 = masa (la a treia, masa cu foaia și cartea puse peste ea: `generate/masa_cu_cartea_si_foaia.png`), imaginea 2 = harta Sectorului 7 (`Surse/Sector7/sector_zi.png`), imaginea 3 = sabia de fier (`Surse/Arme/sabie_fier.png`).

`masa_actul2.png` (`generate/masa_actul2_b.png`):

> Edit image 1. Keep the whole picture exactly as it is: the same dark wooden table seen from straight above, the same two lit candles, the quill and inkwell, the rolled scrolls with the red wax seal, the leather coin pouch, the coins, the autumn leaves and the blue cloth with the gold diamond, the same warm candle light, colours and painterly style; nothing moved, nothing removed. Leave the middle and the left half of the table exactly as they are, empty wood. Add only two things, painted in the same style, lit by the same candle light, with soft shadows on the wood: (1) on the right side of the table, below the blue cloth and to the left of the right candle, an old hand-drawn parchment map lying unrolled and flat, a little tilted, its edges worn and its corners slightly curled; the map shows the land of image 2 in faded brown and muted colour inks: a village among wheat fields on its right side, a river with a stone bridge, autumn forests, a road going west, grey mountains along the top; no writing on it; (2) along the bottom edge of the table, in its right half, a sword in a plain dark brown leather scabbard with a leather belt loosely wound around it, lying flat and almost horizontal, only the hilt out of the scabbard; the hilt is like the sword of image 3: a simple iron crossguard, a brown leather-wrapped grip and a round iron pommel. No people, no hands, no text, no letters.

`masa_actul2_varianta_sabie_pe_harta.png` (`generate/masa_actul2_a.png`): aceleași cuvinte, cu harta „between the blue cloth and the coins … one corner tucked under the base of the right candle” și sabia „lying diagonally across the lower part of the map and holding it flat”.

`masa_actul2_cu_cartea.png` (`generate/masa_actul2_c_cu_cartea.png`), făcută pe masa cu foaia și cartea deja puse, ca harta și sabia să se așeze pe lângă ele:

> Edit image 1. Keep the whole picture exactly as it is: the dark wooden table seen from straight above, the big blank parchment sheet on the left, the closed leather book with the gold diamond on the right, the candle, the blue cloth, the coins, the leaves, the same warm candle light, colours and painterly style; nothing moved, nothing removed, and nothing drawn on the blank parchment sheet. Add only two things on the bare wood, painted in the same style, lit by the same candle light, with soft shadows: (1) an old hand-drawn parchment map lying on the table UNDER the closed book, so that the book rests on top of it; the map sticks out from under the book along the book's left side and below the book's lower left corner, a band of it about as wide as a hand, tilted a little, with worn edges and a curled corner; it shows the land of image 2 in faded brown and muted colour inks: wheat fields, a river with a stone bridge, autumn forests, a road, mountains; no writing on it. (2) Below the book, along the bottom edge of the table, between the parchment sheet and the coins, a sword in a plain dark brown leather scabbard with its leather belt loosely wound around it, lying flat and almost horizontal with the hilt to the left; the hilt is like the sword of image 3: a simple iron crossguard, a brown leather-wrapped grip and a round iron pommel. No people, no hands, no text, no letters.

Din editare am luat doar harta și sabia: sub carte nu e nimic nou (harta intră sub ea), iar de pe foaie am luat doar mânerul sabiei, pe care modelul l-a pus peste colțul foii (în joc ajunge sub foaie). De aceea masa aceasta se folosește cu foaia pe cele 46% din stânga și cu cartea la locul ei; mutate cu câțiva pixeli nu strică nimic, mutate mult lasă harta tăiată drept.

**Titlul** (`python Surse/Revizie25dec/meniu.py`): desenat cu PIL din `Assets/Fonts/DancingScript/DancingScript.ttf` (grosimea 600) și din Georgia îngroșat, cu culorile și umbrele din CSS-ul Actului 1. Același script reface mesele și machetele.

**Iconițele „Ieșire”** (GPT Image 2.6, 1K, high, fundal transparent, 1:1; ca interfața Actului 1, făcută în ChatGPT). Curățate și tăiate cu `python Surse/Revizie25dec/pregateste.py meniu_iconite`.

- Lumânarea, cu `ui_icon_optiuni.png`, `ui_icon_incarca.png`, `ui_icon_salveaza.png` și masa (pentru lumânare) ca referințe:
  > Game menu icon in exactly the same style as the reference icons (images 1 to 3, from the same game's menu): a richly detailed hand-painted fantasy object, warm golden light and deep brown shadows, crisp painterly detail, a soft dark outline, a single object centred, isolated on a transparent background, no text, no letters, no frame. Subject: one thick cream-coloured candle in a low tarnished bronze holder, like the candles of image 4, just blown out: the wick still glows with a tiny red ember, a thin curl of pale smoke rises from it, and melted wax has run down its sides onto the holder. No flame.
- Ușa închisă, cu `ui_icon_continua.png`, `ui_icon_optiuni.png`, `ui_icon_incarca.png`, `ui_icon_salveaza.png` ca referințe: aceleași cuvinte, cu subiectul *the same old stone doorway as in image 1, with the same rough grey stones, the ivy, the cobbles and the tufts of grass at its foot, but with its heavy wooden door closed: dark oak planks, black iron bands and studs, a big iron ring handle; no light comes from inside, only a thin warm line of light under the door.*

Am pus lumânarea prima fiindcă ușa închisă, mică, seamănă prea mult cu ușa deschisă de la „Continuă”.

## Ce n-am generat

- **Titlul jocului ca imagine pictată**: în Actul 1 titlul e scris cu Dancing Script, la cererea ta; un titlu pictat de model ar fi arătat altfel decât al Actului 1.
- **Altă imagine de fundal** („key art”): masa prologului e fundalul meniului Actului 1.
