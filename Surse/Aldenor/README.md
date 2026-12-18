# Harta Aldenorului (Actul 2)

Harta mare a regatului, cerută de autor (18 decembrie 2026): de pe harta sectorului, iconița cu harta mare (jos în dreapta, în locul lui „Înapoi”) duce aici.

**Imaginea** (refăcută la cererea autorului, 18 decembrie 2026: „Harta Aldenorului este foarte importantă”). Pornește de la harta din Codexul Aldariei (`Fangs&Honor Visual Novel/Codexul Aldariei/Harta si locatii Aldenor/Harta Aldenor.png`, aceeași cu `map/aldenor_harta.png` din Actul 1, harta din „Cronica Aldariei”). Copia ei e în `generate/v1_aldenor_codex.png`. Harta nouă se vede de la aceeași depărtare, cu aceleași locuri și aceleași nume, dar e pictată mult mai clar, la 4K:
1. **Toată harta, din nou** (Nano Banana 3, 4K; `generate/v2_a.png`, `v2_b.png`, aleasă a doua). Referințele:
   - harta din Codex, pentru așezare;
   - Altaris din Codex;
   - harta Sectorului 6;
   - mina Kor, marginea pădurii Sylvareth și Stepele Roșii, din Codex.

   **Altaris** e acum orașul rotund din Codex: trei inele de ziduri cu turnuri cu acoperiș albastru, palatul și biblioteca cu cupola aurie în mijloc, râul de jur împrejur și podurile de piatră.
2. **Sectorul 6, pe bucăți** (cum a propus autorul). În harta nouă, satul ieșise jos, pe jumătate în afara conturului. Bucata cu sectorul a fost tăiată și repictată după harta sectorului (`generate/sector_a.png`; varianta `sector_b.png` a rămas nefolosită). Acum Baum stă sub numele lui, la poalele munților:
   - palisada, biserica și moara;
   - stejarul cel mare la nord și râul din munți;
   - castelul pe stâncă, mai spre apus;
   - fără tabără militară.

   Bucata a fost lipită înapoi cu marginile pierdute treptat (`Tools/img/lipeste_bucata.py`; `generate/v2_c_lipit.png`, copiată ca `aldenor.png`).

3. **Harta din bucăți** (cerut de autor, ca încercare: fiecare sector generat separat, apoi lipite împreună; capitala, de sine stătătoare). Fiecare sector a fost tăiat din harta de mai sus și repictat la 4K, cu ce avea deja și cu ceva nou (PROPUS de Claude, de hotărât de autor). Altaris a fost repictat și el separat, doar mai clar, fără nimic schimbat. Bucățile sunt în `generate/sectoare/`:
   - **Solmar** (portul cu far, la vărsarea râului): scheletul uriaș al unei fiare de mare pe plajă, cu colibe de pescari și năvoade între coaste, și încă două corăbii la cheiuri.
   - **Marginea Sylvarethului**: hotarul elfilor, un inel de copaci uriași cu scoarță de argint și frunze de aur pal, cu pietre albe între ei; într-o poiană cu ceață din pădure, o turmă de **ciute de rouă** (din Codex).
   - **Kor**: mina, cu vine de cristal alb-albăstrui care lucesc în stâncă, o pasarelă de lemn cu vagoneți spre satul minerilor și cascada din care se naște râul.
   - **Caldrath**: trei dragoni ai Ordinului Flăcării (roșu, portocaliu, auriu), cu călăreți, rotindu-se deasupra orașului; turnul dragonilor, cu un dragon pe platformă; scara de piatră care urcă la poartă.
   - **Inima regatului**: o statuie uriașă a unui rege încoronat, sprijinit în sabie (regele Aldric), la o răscruce a drumului mare; pășuni cu turme de **zimbraci** și o caravană trasă de zimbraci.
   - **Stepele Roșii**: doi **wyverni** deasupra taberelor huranilor (Codexul: wyvernii vin din stepă, stricați de poarta pământului) și herghelii sălbatice.

   Lipirea: harta de mai sus, mărită de două ori (10880×6120), cu fiecare bucată pusă exact peste locul ei și cu marginile pierdute treptat. Numele tăiate de marginea bucăților (CALDRATH, THE RED STEPPES) sunt puse înapoi din harta de bază (`Tools/img/aldenor_mozaic.py`, lista bucăților: `generate/sectoare/bucati.txt`). Harta mare e `generate/v3_mozaic.png`, iar în joc e la 3840×2160 (`aldenor.png`).

**Sectoarele, pe harta din joc** (PROVIZORII, propuse de Claude: împărțirea, numerele și numele; `jocul_nou.md` spune doar „Sectorul 1, 2, 3...”):
- Sectorul 1, Solmar;
- Sectorul 2, Marginea Sylvarethului;
- Sectorul 3, Kor;
- Sectorul 4, Caldrath;
- Sectorul 5, Inima regatului;
- Sectorul 6, Baum, conturul tras de autor;
- Altaris, capitala, de sine stătătoare.

Fiecare se aprinde sub mouse, cu fișa lui (`Surse/Baum/program.txt`). Doar Sectorul 6 se deschide; celelalte arată „Încă nu se poate intra”. Fără mouse, contururile abia se văd (`repaus=` în `aldenor.txt`).

Numele sunt pictate pe hartă, ca în Codex (decis de autor în Actul 1): ALDENOR, SYLVARETH, KOR, CALDRATH, ALTARIS, BAUM, THE RED STEPPES. Banda cu numele locului nu se arată aici.

**Credite:** 22 din cele 30 date de autor:
- 4 pe cele două hărți întregi;
- 4 pe cele două bucăți cu Sectorul 6;
- 12 pe cele șase sectoare;
- 2 pe Altaris.

Soldul a scăzut de la 1051,5 la 1027,5, cu cele 2 credite ale hărții sectorului.

**Noaptea** e tenta de noapte a Actului 1, făcută din zi (`noapte_din_zi=1`), pentru că harta e una singură.

**Sectorul 6** e conturul tras de autor cu roșu pe harta mare, scos din imaginea trimisă de el (`contur=sector6` în `aldenor.txt`). E la capătul de răsărit al drumului mare, sub Munții Străjii. Sub mouse, conturul se aprinde și fișa spune al cui e. Un clic pe el, sau iconița cu harta zonei, duce înapoi pe harta sectorului.

Celelalte sectoare n-au încă nume și hotare (`jocul_nou.md`: „Sectorul 1, 2, 3...”). Nici animația de apropiere spre sector nu e încă făcută.

`python Tools/img/sat_imagini.py Surse/Aldenor/aldenor.txt Assets/Art/Aldenor` face fundalul de zi și de noapte și strălucirea sectorului. Vederea e în `Surse/Baum/sat.txt` (`view=aldenor`), deasupra hărții sectorului.
