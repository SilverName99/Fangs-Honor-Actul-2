# A. Rucsacul desfăcut

Rucsacul lui Vale, deschis pe masă și văzut drept de sus: în stânga, pe căptușeala albastră, omul ales; în dreapta, buzunarele cusute, cu lucrurile vârâte în ele.
Ce nu e purtat atârnă de curea, lucrul ales e povestit pe o etichetă de hârtie, iar banii stau în gura unei pungi mici.

- `ecran.png`: inventarul (patru oameni, 12 locuri). `magazin.png`: negustorul vinde. `sase.png`: șase oameni, 24 de locuri.
- `deseneaza.py`: desenează cele trei ecrane și piesele, cu Python-ul care are PIL, numpy și cv2. Se poate cere doar unul: `deseneaza.py ecran`.

## Ce e pictat și ce e desenat de cod

- **Pictat (o imagine, 2 credite):** `piese/_fund_generat.png`, rucsacul gol. Din el ies `fund_rucsac.png` (fără pungă, pielea puțin mai liniștită) și `punga.png`.
- **Desenat de cod, din pielea, pânza și hârtia pictate:** buzunarele, butoanele, etichetele, sfoara, nasturii de cositor, romburile. Sunt în `piese/`, la dublul mărimii de pe ecran, fără text. Cele fără „buzunar” sau „etichetă” în nume au 14 px de margine pentru umbră (`insigna_aleasa`: 40 px, pentru lumină).
- **Luate din proiect și din Actul 1:** oamenii, chipurile, lucrurile, abilitățile, inima, scutul, monedele, lacătul, coiful-umbră din locul gol.

## Ce cere de la cine o construiește

- Un loc are patru straturi: `_spate`, poza lucrului, `_fata` (buza buzunarului, care îi acoperă poala) și numărul pe buză. Trei stări: plin, `_gol`, `_ales`; cusătura e tare doar la cel ales, mai slabă la cele pline și abia văzută la cele goale.
- Mărimile locurilor: 138×164 la 12 locuri, 100×102 la 24 (4 + 2 + 2 coloane: pe jos, zimbracul, calul), 148×160 lângă om. Zona rămâne aceeași, deci nimic nu se mută când rucsacul crește.
- Lucrul ales și locul în care s-ar pune se luminează împreună (aici coiful și „Capul”). Lângă scut scrie și urmarea: „5 → 7 armură”, cu 7 în verde. Fără un lucru ales care schimbă armura rămâne „5 armură”. Săgeata e desenată de cod: Georgia nu o are.
- Butoanele se întind 9-slice. Pânză albastră: fapta etichetei („Pune-l”, „Cumpără”). Piele: restul.
- Sub curea încap cinci lucruri la 155 px unul de altul; de la șase, pasul se strânge. Sabia e o piesă gata făcută, cu bucla ei: `sabie_atarnata.png` (primii 14 px stau sub curea).
- În magazin, rândul de jos („Ca să vinzi, alegi un lucru din rucsac.”) rămâne mereu pe căptușeală.
- Arcul roșu din nasture e viața fiecăruia (`Image` de tip Filled, Radial 360).
- Cufărul și „De luat” folosesc partea albastră cu buzunare de 100×102 (șase pe rând). Obiectele de poveste iau locul buzunarelor, ca foi de hârtie. Nu sunt desenate aici.
- Umbrele moi se pun în poze sau ca o copie neagră, estompată dinainte: uGUI nu estompează singur.

## De știut

- Textele de la „Carne friptă” și „Apă” din magazin sunt scurtate pentru schiță; în joc rămân cele din `Ratia.cs`.
- A patra abilitate (Tăietura largă) e pusă ca să se vadă toate patru locurile.
