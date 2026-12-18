# Harta Aldenorului (Actul 2)

Harta mare a regatului, cerută de autor (18 decembrie 2026): de pe harta sectorului, iconița cu harta mare (jos în dreapta, în locul lui „Înapoi”) duce aici.

**Imaginea** e cea din Codexul Aldariei, `Fangs&Honor Visual Novel/Codexul Aldariei/Harta si locatii Aldenor/Harta Aldenor.png`, arătată de autor. E aceeași cu `map/aldenor_harta.png` din Actul 1, harta din „Cronica Aldariei”. Copia e în `aldenor.png`, care nu intră în git, ca toate imaginile. Are 1672×941; `sat_imagini.py` o aduce la 1920×1080. Numele sunt scrise pe ea (ALDENOR, ALTARIS, BAUM, CALDRATH, KOR, SYLVARETH, THE RED STEPPES), așa că banda cu numele locului nu se arată aici.

**Noaptea** e tenta de noapte a Actului 1, făcută din zi (`noapte_din_zi=1`), pentru că harta e una singură.

**Sectorul 6** e conturul tras de autor cu roșu pe harta mare, scos din imaginea trimisă de el (`contur=sector6` în `aldenor.txt`). E la capătul de răsărit al drumului mare, sub Munții Străjii. Sub mouse, conturul se aprinde și fișa spune al cui e. Un clic pe el, sau iconița cu harta zonei, duce înapoi pe harta sectorului.

Celelalte sectoare n-au încă nume și hotare (`jocul_nou.md`: „Sectorul 1, 2, 3...”). Nici animația de apropiere spre sector nu e încă făcută.

`python Tools/img/sat_imagini.py Surse/Aldenor/aldenor.txt Assets/Art/Aldenor` face fundalul de zi și de noapte și strălucirea sectorului. Vederea e în `Surse/Baum/sat.txt` (`view=aldenor`), deasupra hărții sectorului.
