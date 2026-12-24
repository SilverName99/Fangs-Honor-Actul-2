# Benzile butoanelor (24 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta, `machete.py` și `Tools/img/benzi.py`.

**Ce ai cerut:** banda albastră cu vârfuri aurii îți place, dar e pe prea multe butoane; să aibă unele și alt fundal.

**Ce s-a hotărât** (sesiunea principală, fiindcă n-ai vrut să alegi din propuneri): patru feluri de benzi, fiecare cu rostul ei, toate din materialele interfeței Actului 1.

| Fel | Piesa | Pentru ce |
|---|---|---|
| NUME | `Banda.png`, banda albastră, neschimbată | nume, etichete și titluri (nu butoane) |
| ALEGERE | `BandaAlegere.png`, nouă | opțiunile unui eveniment |
| FAPTĂ | `BandaFapta.png`, nouă | butoanele care fac ceva: „Pornește”, „Pe ocoliș”, „Dormiți”, „La luptă”, „Mai departe”, „Fă rația”, „Toate”, „Echipamentul” |
| ÎNCHIDE | plăcuța de lemn a Actului 1 (`ui_hud_placuta`), cea de la „Înapoi” | „Închide” |

Aici sunt făcute cele două benzi noi și strălucirea de sub mouse. **În joc nu e legat încă nimic:** codul îl schimbă tura.

## Ce am făcut

Toate sunt în `Assets/Art/Interfata/Panou/`, scrise de `python Tools/img/benzi.py` (se poate rula din nou; dă aceleași fișiere). Uneltele au nevoie de Pillow, numpy și OpenCV.

- **`BandaAlegere.png`** (1024×104): un sul de pergament. Hârtia e cea a Actului 1 (ocru cald, pătată, cu marginile arse), cu câte un colț de filigran în cerneală lângă fiecare capăt, un fir subțire pe margine și capetele rulate. Cuvintele: Georgia groasă, cerneală `#2a1a0e`.
- **`BandaFapta.png`** (1024×100): o curea de piele vișinie, pielea butoanelor pătrate din Actul 1, cu un filet de bronz sus și jos și câte un capăt de bronz gravat. Fără nituri. Cuvintele: Georgia groasă, crem `#f3dfae`, cu umbră moale.
- **`BandaSub.png`, `BandaAlegereSub.png`, `BandaFaptaSub.png`**: doar strălucirea de sub mouse a fiecărei benzi (și a celei albastre), caldă ca la butoanele Actului 1 (`#ffb84a`, cu un fir deschis chiar pe margine). E făcută din cod, din conturul benzii, nu generată.

Cele trei benzi se deosebesc dintr-o privire: albastru cu vârfuri ascuțite, pergament cu capete rulate, piele cu capete pătrate de bronz. Lângă plăcuța de lemn a Actului 1 arată ca un singur set (`_teste/revizie/butoane/benzi.png`).

### A doua trecere (tot 24 decembrie, după ce un critic s-a uitat la probe)

Piesele au rămas aceleași (`benzi.py`, rulat din nou, dă aceleași cinci fișiere, bit cu bit); nicio generare nouă. S-a schimbat felul în care se desenează două lucruri:

- **O opțiune care nu se poate alege** avea cuvintele șterse și motivul din paranteză nu se citea. Acum cuvintele și motivul rămân în cerneală întreagă, iar banda se face cenușie. Se vede că e stinsă lângă una obișnuită și se citește tot.
- **Butoanele mici din inventar** („Fă rația”, „Toate”, „Echipamentul”) au capetele de bronz mai scurte, aceleași la toate trei, iar „Fă rația” și „Toate” au litera cu un punct mai mică. Înainte, „Toate” stătea înghesuit între capete.

Probe noi: inventarul (`macheta_inventar.png`) și un eveniment cu o opțiune care nu se poate alege (în `macheta_eveniment.png`, jos).

## Probele

În `_teste/revizie/butoane/`, făcute de `python Surse/Revizie25dec/butoane/machete.py`. Benzile sunt desenate cum le desenează jocul (imaginea tăiată în trei a lui Unity, amestecată în lumină liniară), cu cuvintele adevărate, în Georgia.

| Fișier | Ce arată |
|---|---|
| `inainte_dupa.png` | **de aici începe:** evenimentul, cardul unui loc, tabăra și inventarul, cum sunt azi (stânga) și cu benzile noi (dreapta), la mărimea din joc |
| `benzi.png` | cele patru feluri împreună, la aceeași scară, pe ardezia ferestrelor și pe o captură luminoasă, cu și fără strălucire |
| `marimi.png` | cele două benzi noi la fiecare mărime din joc, cu cuvintele acelor butoane: opțiunile una sub alta, ca în joc (două care nu se pot alege, cu contrastul măsurat); butoanele care fac ceva; butoanele mici ale inventarului, fiecare obișnuit, sub mouse și stins; jos, mijlocul întins și strâns de la 0,1 la 3 ori |
| `macheta_eveniment.png` | „Un mistreț în drum”: opțiunile pe pergament (a doua sub mouse), apoi „La luptă” pe piele; jos, „O haită de lupi” când grupul n-are rații: a doua opțiune nu se poate alege |
| `macheta_harta.png` | cardurile castelului și podului: „Pornește”, „Mergeți la pod”, „Pe ocoliș” pe piele, „Închide” pe plăcuța de lemn |
| `macheta_tabara.png` | „Dormiți”, lângă „Înapoi” |
| `macheta_inventar.png` | inventarul: „Fă rația” (stins, ca în captură), „Toate” și „Echipamentul” pe piele (al doilea sub mouse), „Închide” pe plăcuța de lemn; numele ferestrei rămâne pe banda albastră |
| `margini.png` | marginile celor două piese la 400%, pe fond închis și deschis: fără urmă de fundal |
| `alegere_act1_sau_sul.png` | același eveniment cu plăcuța de pergament a Actului 1 și cu sulul nou (vezi mai jos) |

Locurile butoanelor vechi din capturi le-am găsit potrivind banda albastră, desenată de unealtă, peste captură: se potrivește la pixel. Asta arată și că unealta taie banda la fel ca Unity.

`machete.py` scrie și ce măsoară (cât loc au cuvintele, contrastul) și se oprește cu eroare dacă un cuvânt nu încape sau dacă pe un buton stins cuvintele scad sub 4,5:1.

## Actul 1 avea deja o plăcuță de pergament

`ui_hud_ceas.png` (a ceasului din Actul 1; e în `Assets/Resources/Actul1/`, nefolosită azi): pergament într-o ramă subțire de bronz, cu vârfuri ascuțite. **N-am folosit-o**, din trei motive:
- hotărârea cerea o fâșie de pergament fără ramă, cu capete de sul sau de panglică, iar ea e o placă în ramă;
- are vârfuri ascuțite la capete, ca banda albastră: tocmai forma care e peste tot acum;
- e mică (532×71) față de celelalte benzi (1024 lățime).

Am luat-o însă ca **referință pentru hârtie**, și așa sulul nou are pergamentul ei. Dacă îți place mai mult plăcuța Actului 1, se poate pune ca atare: uită-te la `alegere_act1_sau_sul.png`. (Pentru cod: bordura 72, 0, 72, 0; multiplicatorul = 71 / înălțimea butonului, adică 1,37 la 52.)

## Pentru cine leagă codul

**Măsurile pieselor**

| Piesa | Mărime | Bordura (stânga și dreapta) | Ce ține un capăt | Corpul benzii |
|---|---|---|---|---|
| `BandaAlegere.png` | 1024×104 | 140 | sulul și filigranul: 62 px; banda simplă începe la 106 px | 88 px din 104 (y 8…96): la un buton de 52, fâșia are 44 |
| `BandaFapta.png` | 1024×100 | 140 | capătul de bronz: 68 px; banda simplă începe la 93 px | 91 px din 100 (y 4…95) |
| `BandaSub.png` | 1072×141 | 164 | | banda de 1024×93, cu 24 px în jur |
| `BandaAlegereSub.png` | 1072×152 | 164 | | banda de 1024×104, cu 24 px în jur |
| `BandaFaptaSub.png` | 1072×148 | 164 | | banda de 1024×100, cu 24 px în jur |

Rândurile pentru `Surse/interfata.txt` (bordurile; cheile temei le alege cine scrie codul):

```
border=Assets/Art/Interfata/Panou/BandaAlegere.png|140,0,140,0
border=Assets/Art/Interfata/Panou/BandaFapta.png|140,0,140,0
border=Assets/Art/Interfata/Panou/BandaSub.png|164,0,164,0
border=Assets/Art/Interfata/Panou/BandaAlegereSub.png|164,0,164,0
border=Assets/Art/Interfata/Panou/BandaFaptaSub.png|164,0,164,0
```

**Mijlocul se poate întinde.** De la 140 la 884 px, fiecare bandă e refăcută din secțiunea ei, din petele ei moi și din grăuntele ei: nu are cute, pete tari sau desene care să se lățească. E probat de la 0,1 la 3 ori (`marimi.png`, jos).

**Multiplicatorul și litera.** Mărimile sunt cele din cod. Totul e măsurat de `machete.py` și se vede în `marimi.png`.

| Butonul | Mărimea | Multiplicatorul | Litera | Cât loc au cuvintele |
|---|---|---|---|---|
| opțiunile unui eveniment | 580×52 (probate și la 700) | 2,2 | 21, până la 15 | între ornamente sunt 524; cea mai lungă opțiune din joc, cu motiv cu tot, are 462 (litera 16, motivul 12) |
| „La luptă”, „Mai departe” | 580×52 | 2,2 | 21 | peste 190 de fiecare parte |
| „Pornește”, „Mergeți la pod” (cardul unui loc) | 240×54, 424×54 | 2,2 | 21 | iconița e la 19 de capătul din stânga; cuvântul, la 23 (85) de cel din dreapta |
| „Pe ocoliș” | 230×54 | 2,2 | 21 | 19 în stânga, 18 în dreapta |
| rândul unui drum, pe card | 276×50 | 2,2 | 18, până la 14 | cel puțin 36 de fiecare parte |
| „Dormiți”, „La drum, în zori”, „Luptați cu lupii!” | 310×54 | 2,2 | 21 | 19 în stânga; 63, 18 și 19 în dreapta |
| „Fă rația” | 150×46 | **3** | **18** | 16,6 de fiecare parte |
| „Toate” | 110×46 | **3** | **18** | 6,3 de fiecare parte |
| „Echipamentul” | 206×46 | **3** | 15,5, până la 12 | 24 de fiecare parte |

- Capătul de bronz ține 68 px din piesă: 31 de unități cu multiplicatorul 2,2 și 23 cu 3.
- **De ce 3 la butoanele de 46.** Cu 2,2, „Toate” e mai îngust decât cele două capete la un loc: capetele se strâng, iar cuvântul rămâne la 1 unitate de bronz. Cu 3, toate butoanele mici au aceleași capete.
- **De ce litera 18** la „Fă rația” și „Toate” (azi 19): cu 19, „Toate” ar avea doar 5 unități până la bronz; cu 18 are 6,3.
- „Echipamentul” avea 3,6. L-am trecut la 3, ca butoanele mici ale aceleiași ferestre să aibă aceleași capete (alegerea mea).
- „Echipamentul” ajunge cu mărgeaua din dreapta chiar în linia dintre cele două jumătăți ale inventarului (`macheta_inventar.png`). Și vârful benzii albastre o atinge azi. Dacă supără, butonul se mută câteva unități la stânga.

**Cuvintele.** Pe pergament: Georgia groasă (`FonturiActul1.GeorgiaBold`), cerneală `#2a1a0e` (`FonturiActul1.Maro`), fără umbră. Pe piele: Georgia groasă, crem `#f3dfae`, cu umbra de azi (`Ui.Umbra`). Culorile „Auriu” și „Stins” de azi nu merg pe benzile acestea.

**Strălucirea** se desenează ca o imagine-copil a butonului, tăiată la fel (Sliced, **același multiplicator ca butonul**, bordura 164), mai mare decât butonul:
- la stânga și la dreapta cu `24 / multiplicator`: 10,9 cu 2,2; 8 cu 3;
- sus și jos cu `24 × înălțimea butonului / înălțimea piesei` (piesele au 93, 104 și 100): 12 la o opțiune de 52, 13 la un buton de piele de 54, 11 la unul de 46.

Se pune după bandă și înaintea cuvintelor, fără să prindă mouse-ul. E gândită pentru amestecul în lumină liniară al proiectului: tăria scrisă în imagine e cea dorită, ridicată la 2,2.

Strălucirea ia locul tentei de azi de sub mouse (`1,2 · 1,15 · 1,05`). Tenta aceea cel mai probabil nu se vede: culoarea unei imagini de interfață se taie la 1 înainte să ajungă la desen (`Color32`). N-am putut proba în Unity.

**Un buton care nu se poate folosi** nu are strălucire și nu se mărește sub mouse.

| | Banda (`Image.color`) | Cuvintele | Contrast măsurat |
|---|---|---|---|
| opțiune care nu se poate alege | `0,80 · 0,85 · 1`, alfa 1 | cerneală `#2a1a0e`, alfa 1; motivul la fel, la 75% din literă | 5,6:1 (motivul: 5,4:1); pe petele cele mai închise ale hârtiei, cel puțin 4,7:1 |
| buton de piele („Fă rația”, „Toate”) | `0,55 · 0,52 · 0,5`, alfa 1 (ca azi) | crem `#f3dfae`, alfa 0,55, cu umbră | 8,3:1 |

- **De ce o tentă rece și nu gri.** `Image.color` doar înmulțește culorile. Griul `0,75 · 0,75 · 0,75`, încercat întâi, întunecă hârtia cu totul: contrastul iese 4,6:1, iar pe petele hârtiei 4,2:1 (la motiv, 3,9:1). Tenta rece ia din roșul și din verdele hârtiei și îi lasă albastrul: hârtia iese cenușie, deci se vede că e stinsă, și rămâne destul de deschisă sub cerneală. Amândouă sunt în `marimi.png`, una lângă alta.
- **Cum am măsurat.** Contrastul e cel din WCAG, luat de pe machetă: miezul literelor față de banda de sub ele și din jurul lor (3 pixeli). „Pe pete” înseamnă a douăzecea parte cea mai închisă a acelei benzi. Pragul ținut: 4,5:1.
- Azi, în cod: opțiunea stinsă are `0,6 · 0,6 · 0,6`, alfa 0,8, și cuvintele în „Stins”; `ButonMic` stins are aceeași tentă ca mai sus și cuvintele în „Stins”.

**Butoanele mici** strâng mult mijlocul benzii: la „Toate” rămân 17 unități pentru 744 px din piesă. După setările proiectului (calitatea „Ultra”, cu filtrul anizotropic pornit) ar trebui să rămână limpede, ca banda albastră de pe „Fă rația” azi. N-am putut proba asta decât în machete.

**Importul.** Fișierele `.meta` pe care le-a făcut Unity au setările lui obișnuite: fără bordură și fără mipmap-uri. Cele bune (ca la `Banda.png`) le pune `Tools/unity/InterfataBuilder.cs` când rulează cu rândurile `border=` de mai sus.

## Ce n-am făcut

- N-am atins codul, Unity sau `Surse/interfata.txt`: rândurile de mai sus le pune tura.
- N-am văzut piesele în Unity. Probele sunt machete peste capturi, desenate cu aceeași tăiere ca a jocului.
- N-am scris în `jocul_nou.md` și nici în tabelul din `Surse/Revizie25dec/README.md`: sunt fișierele turei.
- Plăcuța de lemn a Actului 1 („Închide”, „Înapoi”) n-are strălucire făcută de mine, iar Actul 1 n-are o imagine a ei pentru mouse. Codul de la „Înapoi” îi pune sub mouse o tentă peste 1 (`1,12 · 1,08 · 1`), care, din același motiv ca mai sus, cel mai probabil nu se vede. Dacă trebuie și ea luminată, `benzi.py` îi poate face strălucirea din contur, ca la celelalte trei.

## Rețeta

**Model:** Nano Banana 3, 2K, 8:1 (iese 5632×704), fundal transparent, PNG, `use_case: info_ui`. O generare: 0,75 credite. Șase generări: **4,5 credite** (registrul: `_teste/revizie/implementare/credite_butoane.md`).

**Referințe** (niciuna nu e captură de ecran):
- banda albastră, pentru proporții și pentru calitatea liniei: `Surse/Interfata/Actul2/banda_gen_1.png`, tăiată la ce se vede și pusă pe o pânză 8:1;
- pentru pergament, din Actul 1: `Interfata/Meniu/ui_meniu_buton.png`, `Interfata/Meniu/ui_meniu_principal_panou.png`, `Interfata/pe harta/ui_hud_ceas.png`;
- pentru piele și metal, din Actul 1: `Interfata/pe harta/ui_hud_buton.png`, `Interfata/Cartea/Dreapta.png` (săgeata aurie gravată), `Interfata/pe harta/ui_hud_placuta.png`.

Sursele generate, neatinse, sunt în `generate/`.

| Fișier | Referințe, în ordine | Ce a ieșit | Păstrat? |
|---|---|---|---|
| `alegere_gen_1.png` | banda, `ui_meniu_buton` | panglică de pergament cu capetele tăiate în coadă de rândunică | **nu**: hârtia e palidă și netedă, arată a alt joc; o panglică ține mai degrabă de titluri |
| `alegere_gen_2.png` | banda, `ui_meniu_buton`, `ui_meniu_principal_panou` | sul cu capete rulate, hârtie crem | **nu**: forma e bună, dar hârtia e mai palidă decât a Actului 1 |
| `alegere_gen_3.png` | banda, `ui_hud_ceas`, `ui_meniu_buton` | același sul, cu hârtia Actului 1 și colțuri de filigran | **da** |
| `fapta_gen_1.png` | banda, `ui_hud_buton` | curea cu capete rotunde, netede | **nu**: bronzul e plat, mai sărac decât metalul Actului 1 |
| `fapta_gen_2.png` | banda, `ui_hud_buton`, `Cartea/Dreapta` | curea cu capete pătrate de bronz în relief, cu un bob la vârf | **da**: metalul seamănă cu al Actului 1, forma nu seamănă cu vârfurile benzii albastre, iar capetele sunt scurte (68 px), deci cuvintele încap și pe butoanele mici |
| `fapta_gen_3.png` | banda, `ui_hud_buton`, `ui_hud_placuta` | curea cu vârfuri în arc frânt, cel mai frumos metal | **nu**: vârfurile ascuțite seamănă cu ale benzii albastre și sunt lungi (93 px); pe „Toate” cuvântul ar intra peste ele |

Le-am privit pe toate șase în aceleași machete, peste capturile jocului, înainte să aleg.

**Ce face unealta cu o imagine păstrată** (`Tools/img/benzi.py`): o taie la ce se vede și o aduce la înălțimea piesei; capetele rămân cum sunt pictate; mijlocul îl reface (secțiunea benzii, petele moi, grăuntele pictat), cu o trecere lină de la capăt la mijloc, terminată înainte de bordură; marginile zimțate ale hârtiei le potolește în valuri lungi și joase (cel mult 1,8 px); pune în pixelii transparenți culoarea celui mai apropiat pixel care se vede.

### Prompturile, întregi

`alegere_gen_1.png`:

> Game interface asset, painted fantasy UI art in exactly the same hand as the reference pieces. ONE long horizontal band, alone, centred, seen perfectly flat from the front, filling almost the whole width of the picture: a long narrow strip of aged parchment, the very same paper as the parchment of the second reference (warm golden ochre, soft mottling, darker scorched brown edges). Its long top and bottom edges are slightly deckled and uneven, like hand-cut old paper. Both ends are cut like a ribbon: a clean swallow-tail V notch cut into each end, mirror-symmetric left and right. Just inside the edge runs one hairline of thin gold, crisp line work of the same quality as the gold line of the navy band in the first reference; near each end the hairline closes with a tiny gold diamond and a faint, delicate flourish of dark brown ink filigree. The whole middle of the strip is completely plain and even paper: no ornaments, no dark stains, no creases, no text, no letters, no symbols. No wooden frame, no metal frame, no rivets, no studs, no nails, no cords, no wax seal. Soft light from the top left; a thin dark edge gives the paper a little thickness. Same proportions as the navy band of the first reference: about eleven times longer than tall. Transparent background, nothing else in the picture.

`alegere_gen_2.png`:

> Game interface asset, painted fantasy UI art in exactly the same hand as the reference pieces. ONE long horizontal band, alone, centred, seen perfectly flat from the front, filling almost the whole width of the picture: a long narrow strip of aged parchment, the very same paper as in the second and third references (warm golden ochre, soft mottling, darker scorched brown deckled edges). Both ends are finished like a scroll: at each end the paper curls up into one small tight roll, seen from the front as a slim upright rolled cylinder a little taller than the strip, with soft round shading; mirror-symmetric left and right. Between the two rolls the strip lies flat. Just inside its top and bottom edges runs one hairline of thin gold, exactly like the thin gold line inside the edge of the parchment sheet in the third reference and with the crisp quality of the gold line of the navy band in the first reference; beside each roll the two hairlines meet in a tiny gold diamond. The whole middle of the strip is completely plain and even paper: no ornaments, no dark stains, no creases, no text, no letters, no symbols. No wooden frame, no metal frame, no rods, no knobs, no rivets, no studs, no cords, no wax seal. Soft light from the top left; a thin dark edge gives the paper a little thickness. Same proportions as the navy band of the first reference: about eleven times longer than tall. Transparent background, nothing else in the picture.

`alegere_gen_3.png` (păstrat):

> Game interface asset, painted fantasy UI art in exactly the same hand as the reference pieces. ONE long horizontal band, alone, centred, seen perfectly flat from the front, filling almost the whole width of the picture: a long narrow scroll strip of aged parchment. The paper is exactly the paper of the second and third references: saturated warm orange-ochre, strongly mottled, slightly crumpled, with dark burnt-umber scorched and deckled edges, painted with the same rich texture and dark outlines. Take only the paper from those two references: no bronze frame, no wooden frame, no metal at all. Both ends are finished like a scroll: at each end the parchment curls up into one small tight roll, seen from the front as a slim upright rolled cylinder only a little taller than the strip, with soft round shading and a dark outline; mirror-symmetric left and right. Between the two rolls the strip lies flat; its long top and bottom edges are slightly deckled. Just inside the top and bottom edges runs one thin hairline of gold, crisp like the gold line of the navy band in the first reference; beside each roll the lines end in a small delicate corner flourish of dark brown ink filigree, like the corner flourishes on the parchment of the third reference. The whole middle of the strip is plain paper: no ornaments, no text, no letters, no symbols. No rods, no knobs, no rivets, no studs, no nails, no cords, no wax seal. Soft light from the top left. Same proportions as the navy band of the first reference: about eleven times longer than tall. Transparent background, nothing else in the picture.

`fapta_gen_1.png`:

> Game interface asset, painted fantasy UI art in exactly the same hand as the reference pieces. ONE long horizontal band, alone, centred, seen perfectly flat from the front, filling almost the whole width of the picture: a flat strap of dark oxblood leather, the very same leather as the inside of the square button of the second reference (deep reddish brown, fine soft grain, a few faint creases). Along its top and bottom edges runs a thin raised bronze-gold fillet: a crisp polished gold line of the same quality as the gold line of the navy band in the first reference. Each end of the strap is finished with an engraved bronze belt tip: a short, solid, tongue-shaped strap end of warm aged bronze with a softly rounded end, a fine engraved scroll pattern and a thin raised rim; each tip is only about as long as the strap is tall; mirror-symmetric left and right. No rivets, no studs, no nails, no corner brackets, no stitching, no buckle, no holes, no wood. The whole middle of the strap is completely plain, even leather: no ornaments, no text, no letters, no symbols. Soft light from the top left; a thin dark edge gives the strap a little thickness. Same proportions as the navy band of the first reference: about eleven times longer than tall. Transparent background, nothing else in the picture.

`fapta_gen_2.png` (păstrat):

> Game interface asset, painted fantasy UI art in exactly the same hand as the reference pieces. ONE long horizontal band, alone, centred, seen perfectly flat from the front, filling almost the whole width of the picture: a flat belt of dark oxblood leather, the very same leather as the inside of the square button of the second reference (deep reddish brown, fine soft grain). A thin bronze-gold fillet edges the whole belt, top and bottom: a crisp polished line of the same quality as the gold line of the navy band in the first reference. Each end of the belt is capped by a short engraved bronze chape, like the metal tip of a medieval belt: a squared bronze cap that grips the leather and ends in a small rounded lobe with a tiny bead finial, engraved with fine scrollwork of the same metal and engraving quality as the golden piece of the third reference (take only its metal and its engraving, not its arrow shape); each cap is only about as long as the belt is tall; mirror-symmetric left and right. No rivets, no studs, no nails, no corner brackets, no stitching, no buckle, no holes, no wood, no arrow. The whole middle of the belt is completely plain, even leather: no ornaments, no text, no letters, no symbols. Soft light from the top left; a thin dark edge gives the belt a little thickness. Same proportions as the navy band of the first reference: about eleven times longer than tall. Transparent background, nothing else in the picture.

`fapta_gen_3.png`:

> Game interface asset, painted fantasy UI art in exactly the same hand as the reference pieces. ONE long horizontal band, alone, centred, seen perfectly flat from the front, filling almost the whole width of the picture: a flat strap of dark oxblood leather, exactly the leather inside the square button of the second reference (deep reddish brown, fine grain, darker towards the edges). A thin raised bronze-gold fillet runs along its top and bottom edges: a crisp line of the same quality as the gold line of the navy band in the first reference. Each end of the strap is capped by a short bronze strap end shaped like a rounded tongue (a half oval), richly embossed with raised scrollwork and a thin raised rim, in the same antique gold-bronze with dark brown outlines and warm highlights as the metal of the third reference (take only its metal and the way it is painted: no rope, no diamond studs, no wood); each cap is only about as long as the strap is tall and no taller than the strap with its fillets; mirror-symmetric left and right. No rivets, no studs, no nails, no corner brackets, no stitching, no buckle, no holes, no beads. The whole middle of the strap is completely plain, even leather: no pattern, no ornaments, no text, no letters, no symbols. Soft light from the top left; a thin dark edge gives the strap a little thickness. Same proportions as the navy band of the first reference: about eleven times longer than tall. Transparent background, nothing else in the picture.
