# Finn la câmp (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta și `../pregateste.py`.

Cerut de pasul 10 al planului: dimineața (8–13) Finn „muncește cu ziua la fermier”, dar pe câmp nu e nimeni de apăsat. În Actul 1 există Finn la câmp (`Harta Satul/Camp/hot_campuri.png`: sprijinit în hârleț, ștergându-și fruntea), dar în zdrențele de atunci.

| Fișier | Ce e | Credite |
|---|---|---|
| `finn_la_camp.png` (481×1024, fundal transparent) | același Finn, în aceeași poză, în hainele de piele din Actul 2 | 1,25 |

**Privit lângă Actul 1:** poza și zâmbetul sunt cele din `hot_campuri.png`; hainele sunt cele din A-pose-ul tău din Actul 2 (tunica de piele ruginie cu gluga lăsată, cureaua cu trei cuțite peste piept, punga și teaca la brâu, apărătorile legate în cruce, cizmele legate); fața are barba nerasă și zgârietura de pe obraz. Mâinile și hârlețul n-au greșeli.

**În joc:** se pune ca fermierul Issem în `Surse/Baum/campuri.txt` (`personaj=…|<imagine>|x|y|înălțime|8|13`). E desenat întreg, din creștet până la tălpi, ca Issem; înălțimea pe ecran se potrivește după ochi, lângă el (Finn e cu puțin mai scund decât Vale).

## Cum s-a făcut

GPT Image 2.6, 1K, high, fundal transparent, 2:3. Referințe: imaginea 1 = `Actul 1/Harta Satul/Camp/hot_campuri.png` (poza), imaginea 2 = `Actul 2/Personaje/Finn/A pose front.png` (hainele), imaginea 3 = `Actul 1/Personaje/Finn/Hot normal.png` (fața). Sursa neatinsă: `generate/finn_la_camp_1.png`; curățată și tăiată cu `python Surse/Revizie25dec/pregateste.py baum`.

> Redraw the young man of image 1 in exactly the same pose: standing, leaning with one hand on the long handle of the farm tool planted on the ground beside him, wiping his brow with the back of his other forearm, with a tired half-smile. Dress him in the outfit of image 2: the rust-brown patched leather tunic with its hood down on the shoulders, the strap across the chest with three throwing knives, the belt with the pouch and the knife sheath, the laced leather bracers, the patched trousers and the laced boots. His face and hair are those of image 3: the same messy brown hair, the stubble and the scratch on the cheek. The same proportions, the same three-quarter view and the same size in the frame as in image 1; his whole body and the whole tool inside the frame, nothing cut off. Painterly semi-realistic illustration in exactly the style of images 1 and 2, warm morning light. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

A ieșit din prima.

## Portretele lui Issem și Hagen

Nu sunt aici: pasul 10 le ia ca atare din Actul 1 (`Harta Satul/Camp/Fermier normal.png`, `suparat`, `speriat`, `ranit`; `Evenimente/Hnefatafl/batran_normal.png`, `batran_zambet.png`). Nimic de generat.
