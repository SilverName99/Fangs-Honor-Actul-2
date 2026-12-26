# Harta Aldenorului (Actul 2)

Harta mare a regatului, cerută de autor (18 decembrie 2026): de pe harta sectorului, iconița cu harta mare (jos în dreapta, în locul lui „Înapoi”) duce aici.

**Imaginea** (refăcută la cererea autorului, 18 decembrie 2026: „Harta Aldenorului este foarte importantă”). Pornește de la harta din Codexul Aldariei (`Fangs&Honor Visual Novel/Codexul Aldariei/Harta si locatii Aldenor/Harta Aldenor.png`, aceeași cu `map/aldenor_harta.png` din Actul 1, harta din „Cronica Aldariei”). Copia ei e în `generate/v1_aldenor_codex.png`. Harta nouă se vede de la aceeași depărtare, cu aceleași locuri și aceleași nume, dar e pictată mult mai clar, la 4K:
1. **Toată harta, din nou** (Nano Banana 3, 4K; `generate/v2_a.png`, `v2_b.png`, aleasă a doua). Referințele:
   - harta din Codex, pentru așezare;
   - Altaris din Codex;
   - harta sectorului lui Baum (atunci Sectorul 6, acum Sectorul 7);
   - mina Kor, marginea pădurii Sylvareth și Stepele Roșii, din Codex.

   **Altaris** e acum orașul rotund din Codex: trei inele de ziduri cu turnuri cu acoperiș albastru, palatul și biblioteca cu cupola aurie în mijloc, râul de jur împrejur și podurile de piatră.
2. **Sectorul lui Baum, pe bucăți** (cum a propus autorul; atunci era Sectorul 6, acum e Sectorul 7). În harta nouă, satul ieșise jos, pe jumătate în afara conturului. Bucata cu sectorul a fost tăiată și repictată după harta sectorului (`generate/sector_a.png`; varianta `sector_b.png` a rămas nefolosită). Acum Baum stă sub numele lui, la poalele munților:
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

   Lipirea: harta de mai sus, mărită de două ori (10880×6120), cu fiecare bucată pusă exact peste locul ei și cu marginile pierdute treptat. Numele tăiate de marginea bucăților (CALDRATH, THE RED STEPPES) sunt puse înapoi din harta de bază (`Tools/img/aldenor_mozaic.py`, lista bucăților: `generate/sectoare/bucati.txt`). Harta mare e `generate/v3_mozaic.png`.
4. **Mai puține cetăți, mai multe sătuce** (cerut de autor: „sunt multe cetăți... nu prea sunt sătuce”). Trei locuri au fost tăiate din harta din bucăți, repictate și lipite la loc (`Tools/img/lipeste_bucata.py`, pe rând). Bucățile sunt în `generate/sectoare/`:
   - sub Caldrath (`e1_cetate.png`, la 5610,1700,9033,3627 pe harta mare): castelul și turnul de piatră au fost scoase, iar cetatea din mijloc a rămas singură, mai mică, cu câte un sătuc de o parte și de alta;
   - la nord-est de Altaris (`e2_sate.png`, la 3151,2238,5004,3032): în locul cetății sunt trei sătuce de câteva case;
   - lângă statuia regelui (`e3_statuia.png`, la 4477,3627,7083,5100): a rămas doar cetatea de lângă statuie, cu trei sătuce în jur.

   Harta mare e acum `generate/v4_sate.png`, iar în joc e la 3840×2160 (`aldenor.png`).

**Sectoarele, pe harta din joc** (PROVIZORII, propuse de Claude: împărțirea, numerele și numele; `jocul_nou.md` spune doar „Sectorul 1, 2, 3...”):
- Sectorul 1, Solmar;
- Sectorul 2, Marginea Sylvarethului;
- Sectorul 3, Kor;
- Sectorul 4, Caldrath;
- Sectorul 5, Inima regatului;
- Sectorul 6, Valea de sub Caldrath (numele, propus de Claude);
- Sectorul 7, Baum (decis de autor, 18 decembrie 2026; până atunci, Baum era Sectorul 6);
- Altaris, capitala, de sine stătătoare.

**Hotarele** sectoarelor 1–5 și 7 le-a tras autorul, în pagina de mai jos (18 decembrie 2026), și sunt acum în `aldenor.txt`. Sectorul 6 l-a lăsat liber: valea de deasupra lui Baum, de sub Caldrath, cu cetatea mică și cele două sătuce. Claude l-a trasat pe hotarele vecinilor (3, 4, 5 și 7, cu colțurile lor), iar autorul l-a potrivit apoi: spre apus, până în strunga dintre Kor și Caldrath, iar la răsărit, pe munți.

Fiecare se aprinde sub mouse, cu fișa lui (`Surse/Baum/program.txt`). Doar Sectorul 7 se deschide, iar să te uiți pe harta lui nu ia timp; celelalte arată „Încă nu se poate intra”. Fără mouse, contururile abia se văd (`repaus=` în `aldenor.txt`), în afară de al Sectorului 7.

**Hotarele le trage autorul** în pagina de contururi:

```
python Tools/img/sat_editor.py Surse/Aldenor/aldenor.txt _teste/editor/aldenor.html --contururi
```

„Salvează” scrie `aldenor.aranjare.txt`, care se pune aici, lângă `aldenor.txt`. Contururile din el trec peste cele din `aldenor.txt` (`sat_imagini.py` și `SatBuilder.cs`), apoi se refac imaginile și scena.

Numele sunt pictate pe hartă, ca în Codex (decis de autor în Actul 1): ALDENOR, SYLVARETH, KOR, CALDRATH, ALTARIS, BAUM, THE RED STEPPES. Banda cu numele locului nu se arată aici.

**Credite:** 28 din cele 30 date de autor:
- 4 pe cele două hărți întregi;
- 4 pe cele două bucăți cu sectorul lui Baum;
- 12 pe cele șase sectoare;
- 2 pe Altaris;
- 6 pe cele trei locuri cu sătuce.

Soldul a scăzut de la 1051,5 la 1021,5, cu cele 2 credite ale hărții sectorului.

**Noaptea** e tenta de noapte a Actului 1, făcută din zi (`noapte_din_zi=1`), pentru că harta e una singură. Peste ea vine noaptea hărților mari (pasul V1, 25 decembrie 2026; propus de Claude; `Tools/img/noapte_harti.py`): mai albastră, cu numele pictate puțin luminate. Orașele cu ziduri au luminițe (`geamuri=`, câte un poligon pentru fiecare). Într-un sat arde una singură, a hanului, cum a cerut autorul pentru Baum (18 decembrie 2026: fără lumini la geamurile caselor). Ard gura minei din Kor, poarta Caldrathului și farul din Solmar. Castelul de pe stâncă, la apus de Baum, rămâne stins.

**Viața hărții** (`fum=`, `lumina=`, `nori=`): fum peste cel pictat, farul care pâlpâie și umbre de nori care trec încet. Ceață care trece nu are: în joc ștergea numele pictate și culorile, iar pictura o are pe a ei. La fel, vremea locului în care e grupul (ploaia, ceața) nu se desenează peste ea: lumina se schimbă puțin, numele rămân de citit (`SatNavigare.Arata`). Conturul Sectorului 7 se vede și fără mouse (`repaus_loc=`): e singurul în care se poate intra.

Peste numele pictate nu stă nimic din interfață (`InterfataSat.HartaMare.cs`): zilele convoiului coboară sub CALDRATH, cadranul cu ora, puțin mai mic, sub ele, iar bilețelul cu pasul de acum, care stătea peste SYLVARETH, nu se vede aici.

**Sectorul 7**, al lui Baum, are conturul tras de autor (`contur=sector7` în `aldenor.txt`). Primul l-a desenat cu roșu pe harta mare, într-o imagine trimisă de el; al doilea, în pagina de contururi. E la capătul de răsărit al drumului mare, sub Munții Străjii. Sub mouse, conturul se aprinde și fișa spune al cui e. Un clic pe el, sau iconița cu harta zonei, duce înapoi pe harta sectorului.

Nici animația de apropiere spre sector nu e încă făcută.

`python Tools/img/sat_imagini.py Surse/Aldenor/aldenor.txt Assets/Art/Aldenor` face fundalul de zi și de noapte și strălucirea sectorului. Vederea e în `Surse/Baum/sat.txt` (`view=aldenor`), deasupra hărții sectorului.
