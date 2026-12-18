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

Numele sunt pictate pe hartă, ca în Codex (decis de autor în Actul 1): ALDENOR, SYLVARETH, KOR, CALDRATH, ALTARIS, BAUM, THE RED STEPPES. Banda cu numele locului nu se arată aici.

**Credite:** 8 din cele 30 date de autor: 4 pe cele două hărți întregi, 4 pe cele două bucăți cu sectorul (1051,5 → 1043,5; cu cele 2 ale hărții sectorului, 1041,5).

**Noaptea** e tenta de noapte a Actului 1, făcută din zi (`noapte_din_zi=1`), pentru că harta e una singură.

**Sectorul 6** e conturul tras de autor cu roșu pe harta mare, scos din imaginea trimisă de el (`contur=sector6` în `aldenor.txt`). E la capătul de răsărit al drumului mare, sub Munții Străjii. Sub mouse, conturul se aprinde și fișa spune al cui e. Un clic pe el, sau iconița cu harta zonei, duce înapoi pe harta sectorului.

Celelalte sectoare n-au încă nume și hotare (`jocul_nou.md`: „Sectorul 1, 2, 3...”). Nici animația de apropiere spre sector nu e încă făcută.

`python Tools/img/sat_imagini.py Surse/Aldenor/aldenor.txt Assets/Art/Aldenor` face fundalul de zi și de noapte și strălucirea sectorului. Vederea e în `Surse/Baum/sat.txt` (`view=aldenor`), deasupra hărții sectorului.
