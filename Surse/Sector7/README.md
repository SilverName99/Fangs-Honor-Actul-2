# Harta Sectorului 7 (Actul 2)

Sectorul lui Baum. Până pe 18 decembrie 2026 era Sectorul 6; autorul l-a făcut Sectorul 7, iar Sectorul 6 e acum valea de deasupra lui, de sub Caldrath (`Surse/Aldenor/README.md`).

Harta sectorului Baumului, cerută în `interfata_actul2.md` și în `jocul_nou.md` („Harta: Aldenor > sector > locuri de interes”, „Călătoria pe harta sectorului”). E o vedere a scenei satului (`Assets/Scenes/Baum.unity`), deasupra hărții satului:
- din sat, iconița cu harta zonei (jos în dreapta, în locul lui „Înapoi”, cerut de autor) duce aici;
- de aici, iconița cu harta mare duce pe harta Aldenorului (`Surse/Aldenor/README.md`);
- un clic pe Baum, cât grupul e acolo, duce înapoi în sat. Din 27 decembrie 2026 nu ia timp (propus de Claude): harta a fost doar privită. Până atunci lua 15 minute, ca orice hartă, iar cardul nu o spunea. La sosirea de pe drum, „Intră în…” ia tot 15 minute.

## Ilustrația (a doua, 18 decembrie 2026)

Autorul a cerut o hartă nouă, în același stil, dar fidelă hărții Aldenorului (`Surse/Aldenor/README.md`) și locurilor din Actul 1. Cine a jucat Actul 1 trebuie să le recunoască, mai ales drumul de pe harta soldatului; aici se petrece și tutorialul Actului 2.

**Orientarea**, ca pe harta mare: nordul sus. Baum stă la capătul de răsărit al drumului mare, sub Munții Străjii, lângă trecătoarea spre Stepele Roșii (dincolo de munți, la răsărit). Drumul mare pleacă din Baum spre apus, spre Altaris. E toamnă.

**Cum s-a făcut** (Nano Banana 3, 4K):
1. O schiță exactă, cu fiecare loc pus unde trebuie (`generate/schita.png`, desenată în Python).
2. Două variante, după schiță, după harta de dinainte (pentru stil) și după satul văzut în joc (ca Baum să se recunoască). Am ales-o pe a doua (`generate/v2_b.png`). Prima e `generate/v2_a.png`.
3. O editare a ei (`generate/v2_b_edit.png`, copiată ca `sector_zi.png`):
   - crăpătura închisă: o dungă de pământ, nu o râpă;
   - podul ars: pari carbonizați și o singură bârnă;
   - la Margine: o căsuță, coliba vracilei cu ierburi, locul de antrenament și gardul putred cu o spărtură;
   - fără niciun scris pe clădiri.
4. **Noaptea** e editată din ea: lună, câteva lumini (taverna, poarta, tabăra militară, castelul, conacul de la sătuc, focul din pădure, fortul). În noaptea generată, Turnul tăcut avea un foc, așa că l-am stins cu `Tools/img/stinge.py`. Apoi am pus-o exact peste zi cu `Tools/img/aliniaza.py` (`sector_noapte.png`).

Harta de dinainte e păstrată în `generate/v1_sector_zi.png` și `v1_sector_noapte.png`.

**Fără tabăra militară, cu castelul mai departe** (cerut de autor, 18 decembrie 2026):
- tabăra militară din fața Baumului a fost scoasă; în locul ei sunt acum pajiște și lanuri;
- castelul de pe stâncă e mutat mai departe de Baum, în pădurea de deasupra vadului, peste râu (la două zile de mers).

Modelul a făcut bine locurile golite, dar a pus castelul peste locul crăpăturii. Așa că am luat din editarea lui doar locurile golite și castelul, pe care l-am mutat deasupra vadului (`Tools/img/sector7_compune.py`). Restul hărții a rămas neatins. Noaptea a ieșit la fel, fără o generare nouă: bucățile au fost întunecate ca restul nopții.

Imaginile: `generate/v2_c_fara_tabara.png` (editarea), `v2_d_compus.png` și `v2_d_noapte.png` (în joc până la Baum-ul nou, mai jos). Credite: 2.

**Baum, pictat din nou** (cerut de autor: să fie continuitate cu satul, cu Marginea și cu pădurea). După mai multe încercări, autorul a ales o așezare; din prima încercare i-a plăcut cum arată clădirile (par chiar satul văzut de sus). În joc e așezarea aleasă, cu clădirile acelea:
- harta satului e oglindită stânga-dreapta (decis de autor: din sat, poarta e la dreapta; de sus, la stânga), deci:
  - **poarta principală**, cu cele două turnuri și făclii, e **la vest**, pe drumul mare, chiar pe nodul `poarta_baum`;
  - fierăria e la nord-vest, biserica (pe terasa ei, cu stâncile albe) la nord, taverna la nord-est;
  - piața e în mijloc, cu moara, căsuțele, șopronul cu vaci și clăile în jur;
- **pădurea** deasă coboară de la tabăra Kaiei și intră în sat la nord-vest, unde nu e zid (cerut de autor);
- **palisada** înconjoară restul satului, până la pădure; spre est (spre Margine) e răpănoasă, cu o bucată joasă, ușor de sărit (cerut de autor);
- **Marginea**, la est și la sud-est, în afara palisadei: coliba ierbăresei, cimitirul cu manechinul, cocioaba contrabandistului și casa lui Finn; cimitirul de la nord a fost scos.

Cum s-a făcut:
- bucata e mai mare decât prima, la 1960,1090,3660,2046 pe imaginea de 3840×2160;
- așezarea e `generate/v4_baum_zi_b.png`, aleasă de autor;
- clădirile vin din `v3_baum_zi.png`, date modelului ca planșă, fiecare decupată separat, fără așezare;
- rezultatul e `v7_baum_zi.png`, cu noaptea `v7_baum_noapte.png`;
- în joc sunt `generate/v7_zi.png` și `v7_noapte.png`; harta de dinainte de Baum e în `v2_d_compus_inainte_de_baum.png` și `v2_noapte_inainte_de_baum.png`;
- încercările lăsate deoparte sunt v3–v6.

Credite: 6 pe prima încercare (din cele 20 ale hărții sectorului, 18,75 folosite), apoi 18 din cele 20 date de autor pentru Baum (zilele, nopțile și editările).

`python Tools/img/sat_imagini.py Surse/Sector7/sector.txt Assets/Art/Sector7` face fundalul de zi și de noapte (1920×1080) și strălucirea fiecărui loc.

**Noaptea, mai albastră** (pasul V1, 25 decembrie 2026; propus de Claude): imaginile de aici rămân cum sunt, iar scriptul de mai sus le trece prin `Tools/img/noapte_harti.py`, cu rândurile de sub `fundal=` din `sector.txt`. Noaptea iese la fel de albastră ca a Baumului și a Rastului, cu focurile, felinarele și taverna lăsate calde (`arde=`), și la fel pe harta cu podul liber. Geamurile caselor sunt stinse, cum a cerut autorul pentru Baum (18 decembrie 2026): cel de lângă poartă, cel de sus al fierăriei și vitraliul, pictate aprinse, se sting (`stinge=`), iar la Rast ard doar geamurile de jos ale hanului (`fereastra=`), de la 17:30 până la 23. Castelul rămâne stins. Tot acolo e acoperită dunga albastră rămasă din generare pe turnul castelului.

**Viața hărții** (`fum=`, `lumina=`, `pasari=`, `nori=`, `ceata=`): aceleași rânduri ca pe harta Baumului, cu fumul mai mic (ultima cifră). Fără mouse, locurile nu mai strălucesc (`repaus=0|0`): numele lor spun unde se poate apăsa.

**Contururile locurilor le trage autorul** (cerut de el), în pagina de contururi:

```
python Tools/img/sat_editor.py Surse/Sector7/sector.txt _teste/editor/sector7.html --contururi
```

„Salvează” scrie `sector.aranjare.txt`, care se pune aici, lângă `sector.txt`. Contururile din el trec peste cele de aici, apoi se refac imaginile și scena.

**Credite:** 4 pe cele două variante, 2 pe editare, 2 pe noapte, plus 0,75 pe cele două iconițe de hartă (`Surse/Interfata/README.md`): **8,75** din cele 20 date de autor (1060,25 → 1051,5).

### Ce trebuia să apară (lista autorului), verificat pe hartă

1. **Baum**: satul cu biserica, moara, câmpurile de grâu, zidul ridicat de orci și poarta deschisă, spre apus. Pădurea e lângă sat.
2. **Marginea satului**, la nord, în afara zidului:
   - cimitirul, cu crucea;
   - o căsuță și coliba vracilei, la marginea pădurii;
   - locul de antrenament, cu o momâie;
   - gardul putred, cu o spărtură.

   Mici la scara asta. Marginea are oricum vederea ei, în sat.
3. **Copacul mare**, dincolo de gard: un stejar auriu pe un câmp cu sulițe rupte și movile, câmpul bătăliei celor 23.
4. **Pădurea de lângă Baum**, cu tabăra Kaiei (focul și adăpostul) și locurile de vânătoare.
5. **Drumul de pe harta soldatului**, spre nord: pădurea, râul cu podul ars (o singură bârnă), pădurea de lângă pod, dealurile, casa surpată lângă poarta de piatră, piatra înaltă, urcușul printre stânci, apoi locul crăpăturii, o dungă lungă de pământ în iarba albă de brumă. Urmele de gheare de pe piatră nu se văd la scara asta; le spune fișa ei.
6. **Munții Străjii**, cu turnurile de piatră ale Străjii Hotarelor și fortul. Pe culmea vecină, Garnizoana tăcută, arsă (până pe 28 decembrie 2026, un turn negru). Dincolo, Stepele Roșii.
7. **Drumul mare spre apus** și drumurile laterale: unul prin nord, peste vad, și unul prin sud, prin lanuri, peste podul de lemn, pentru ocolirea convoiului orcilor.
8. **Castelul de pe stâncă** și **tabăra militară** (apoi, cerut de autor: tabăra scoasă, castelul mutat mai departe, peste vad).
9. **Sătucul cu cai**, la marginea de apus: grajduri, conacul, țarcuri cu cai și pășuni cu zimbraci.
10. **Detaliile**: pârâul din pădure, crânguri, stâna cu oi, turnul în ruine de pe deal, ferma cu căpițe, podul de piatră și cel de lemn.

## Locurile ca în Actul 1 (28 decembrie 2026, cerut de autor)

Autorul a văzut că unele locuri nu seamănă cu ce apare în Actul 1. Comparația, loc cu loc: `_teste/revizie/harta_actul1/harta_actul1.md`. Ce s-a pictat din nou, cum și cu ce unelte: `actul1/README.md` (9 credite, cu cardul garnizoanei). Pe scurt: Poarta de piatră e peste drum, la răscrucea de deasupra podului ars; puțin mai sus, la piciorul stâncilor, e piatra cu semne, apoi vine urcușul, iar sus, dincolo de stânci, crăpătura (ordinea, decisă de autor); „Turnul tăcut” e „Garnizoana tăcută”, de lemn, arsă; podul ars are bârna lui, tabăra Kaiei cortul ei; fortul e mic, cu steag; casa cu fum din pădure nu mai e. Harta de dinainte: `generate/v9_zi.png` și `v9_noapte.png`.

**Contururile** celor cinci locuri pictate din nou (Poarta de piatră, Piatra cu semne, Locul crăpăturii, Fortul Străjii, Garnizoana tăcută) le-a desenat tot autorul, a doua oară, pe 28 decembrie 2026. Pagina: `_teste/editor/contururi_sector7.html`.

## Locurile

Textele și numele noi sunt PROVIZORII, propuse de Claude. „Fortul Străjii”, „Trecătoarea” și „Garnizoana tăcută” sunt nume noi; „Copacul mare” și „Podul ars” vin din Actul 1. Locurile mici au numele mai mic și mai stins, care se aprinde sub mouse.

| Loc | Mic | Ore de mers de la Baum | Se poate intra? |
|---|---|---|---|
| Baum | | | da, în sat |
| Castelul de pe stâncă | | 58, pe ocoliș (mutat de autor mai departe) | nu: poarta e închisă |
| Sătucul cu cai | | 113, pe ocoliș: ~10 zile (decis de autor) | da: harta lui și cinci locuri (`Surse/Satuc/README.md`) |
| Copacul mare | da | 1 | încă nu |
| Tabăra Kaiei | da | 2 | încă nu |
| Podul ars | da | 13 | încă nu |
| Vadul | da | 60, pe ocoliș | încă nu |
| Poarta de piatră | da | 27 | încă nu |
| Stâna | da | 29 | încă nu |
| Piatra cu semne | da | 30 | încă nu |
| Locul crăpăturii | | 37: 3 zile, ca în Actul 1 („Drumul trezirii”) | încă nu |
| Fortul Străjii | | 11 | încă nu |
| Garnizoana tăcută | da | 12 | încă nu |
| Trecătoarea | da | 11,5 | încă nu |

O zi are 12 ore de mers: grupul pornește la 7 și se oprește la 19.

**Orele de mers** sunt ale fiecărui drum (`sector_drum=…|<ore>`), după poveste, nu după lungimea lui pe hartă. Harta nu e la scară: drumul soldatului e cam cât drumul mare, dar ține 3 zile, iar sătucul e la 10. Indicatorul merge pe fiecare drum în ritmul lui.

## Cum se merge (`Assets/Scripts/Sat/HartaSectorului.cs`)

- **Indicatorul**: fața lui Vale în rama de bronz, deasupra locului unde e grupul (decis de autor). Lângă el, iconița cu felul în care merge grupul; deocamdată pe jos.
- **La mouse**, un loc arată cât e drumul până la el și câte nopți în tabără.
- **La clic**, cardul locului:
  - cât ține drumul (zile, ore) și câte ore de mers;
  - când ajung (azi, mâine sau ziua și data);
  - câte nopți în tabără;
  - câte rații trebuie (o rație pe personaj pe zi, decis de autor; aici, câte una la fiecare tabără) și câte are grupul. Cu roșu, când nu ajung.
  - Din 25 decembrie 2026, cardul e foaia drumului, mereu în același loc (la sfârșit, „Interfața drumului”).
- **Ziua de mers**: grupul pornește la 7 și se oprește la 19 (`sector_zi=`). Noaptea, pornesc în zori. Pe jos, fiecare drum își are orele lui (vezi „Locurile”); unde un drum nu și le spune, 1,5 ore la 100 px (`sector_ore=`).
- **La pornire**:
  - drumul punctat, cu o iconiță de cort la fiecare oprire de noapte, și rombul auriu deasupra locului spre care merg (decis de autor);
  - indicatorul merge pe drum, iar ora curge (o oră de mers ține 0,8 secunde);
  - la apus fac tabără: se duce câte o rație de fiecare, cu roșu deasupra indicatorului, și noaptea trece în 2,6 secunde;
  - cât merg, vorbesc între ei: fața celui care vorbește și replica lui, jos în stânga, fără să oprească mersul (decis de autor). Replicile sunt PROVIZORII (din pasul C2, în `Assets/Resources/Drum/vorbe.txt`: „Vorbele de pe drum”, mai jos).
  - Panoul taberei vine la partea „tabăra de noapte”.
- **Locul grupului** și drumul început stau în salvare (`Assets/Scripts/Salvare/Salvare.cs`): se scriu la plecare, la sosire și în zorii fiecărei tabere. „Continuă” deschide harta aici, iar mersul merge mai departe.

## Drumul văzut de aproape și evenimentele (18 decembrie 2026)

- **Grupul** e cel care pleacă din Baum: Vale, Elian și Finn (decis de autor). Până acum erau, provizoriu, cei 6 din lupte. O rație pe zi pentru fiecare: 18 rații ajung 6 zile.
- **Un clic pe indicator, cât merge grupul**, deschide drumul văzut de aproape (decis de autor): cei din grup merg din profil pe drumul locului prin care trec. Fiecare bucată de drum de pe hartă are un loc (`sector_drum=…|<loc>`):
  - lanuri, de la Baum până la pod;
  - pădure, de la pod până sub stâncă;
  - podiș, pe urcușul spre castel;
  - lanuri, spre apus, pe drumul mare;
  - câmpie, spre apus.

  Sunt scenele de test ale drumurilor (`sector_teren=`), iar între două locuri, trecerea pictată dintre ele (`sector_teren=padure>podis|…`; `Surse/Fundaluri/Trecere/README.md`).
  - **Cine se vede** (făcut, 25 decembrie 2026, în tura de noapte; Roderick și Bram, ceruți de autor pe 23 decembrie; așezarea, **propusă de Claude**): scena drumului îi are pe toți cei care au desen de mers (Vale, Elian, Finn, Roderick, Bram), iar `DrumulDeAproape.Aseaza` îi arată doar pe cei din grup:
    - stau pe locurile scenei, în ordinea grupului, deci cine lipsește nu lasă un loc gol; mijlocul șirului rămâne în același loc pe ecran, iar cu trei oameni drumul arată ca înainte;
    - cineva fără desen de mers e sărit. Cineva nou: prefabul lui de drum, la sfârșitul lui `group=` din cele patru `*_drum.txt`, cu un om în plus la număr;
    - noaptea, torțele le țin tot Vale și Finn.
  - **Replica** apare într-un balon deasupra capului celui care vorbește (cerut de autor). Dacă ar acoperi capul altcuiva, balonul urcă peste el, iar codița se lungește (`ReplicileGrupului.PuneBalonul`; făcut, 25 decembrie 2026, **propus de Claude**). Când se deschide o întâmplare, replica dispare. Pe marșul de noapte nu se mai spun replicile despre apus și despre seara care vine (`SePotriveste`).
  - **Interfața** e cea din sat, așezarea A. Sus scrie „Spre <loc>”, iar „Înapoi” (sau Esc) duce pe hartă, unde mersul continuă.
  - **Harta mică**, sub plăcuța convoiului, arată bucata de hartă din jurul grupului, cu drumul punctat, corturile, ținta și fața lui Vale care merge (decis de autor). Un clic pe ea duce tot pe hartă.
  - **Timpul curge mai încet** decât pe hartă: o oră de mers ține 4 secunde.
    - La apus, grupul se oprește, mănâncă câte o rație, noaptea trece și în zori merge mai departe.
    - Când se schimbă locul (din pădure în lanuri), se schimbă și drumul, cu o trecere prin negru.
    - Când ajung, se întorc pe hartă.
  - **Ora, ziua și vremea** trec dintr-o scenă în alta (`MomentulZilei.OraCeruta`), la fel și mersul (`Assets/Scripts/Sat/Calatoria.cs`).
- **Evenimentele de pe drum** (decis de autor: grupul e anunțat și alege, de exemplu să fugă sau să lupte; dacă luptă, începe lupta). Sunt PROVIZORII, propuse de Claude, în `Surse/Drum/evenimente.txt`, ușor de schimbat:
  - o haită de lupi (în pădure și pe podiș);
  - un mistreț în drum (în pădure și în lanuri);
  - un călător cu pâine și vești;
  - o căruță răsturnată (în lanuri și pe câmpie);
  - alte zece, din pasul C2: „Întâmplări noi, vremea și vorbele de pe drum”, mai jos.

  Cum apar:
  - La întâmplare vine cam una la două zile de mers, cel mult una pe zi, pe hartă sau pe drumul de aproape. Fiecare, o singură dată în tot jocul. Mersul așteaptă.
  - Unele opțiuni apar doar cu cineva în grup (Finn, Elian). Altele cer rații sau monede: fără ele, se văd stinse, cu motivul.
  - Ce urmează arată și ce s-a câștigat sau pierdut: rații, monede, viață, timp. Timpul pierdut mută și opririle de noapte.
  - **„Luptați”** pornește lupta în scena de luptă a locului (`sector_lupta=`): cei trei, cu rănile lor, contra lupilor sau a mistrețului. După luptă, „Mai departe” îi duce înapoi unde erau, iar rănile rămân. Ce se întâmplă după fugă, înfrângere sau victorie: „După luptă”, mai jos (25 decembrie 2026).

## Locurile ocolișului, popasurile și convoiul (pasul C3, făcut 26 decembrie 2026, în tura de noapte)

Direcțiile sunt ale autorului (răspunsurile din 23 decembrie 2026). Locurile, numele, textele și cifrele sunt **propuse de Claude**, PROVIZORII; povestea, cu variante, e în `poveste_de_verificat.md`.

- **Locurile de pe drum** (`Calatoria.Locuri.cs`): un eveniment din `Surse/Drum/evenimente.txt` cu `nod:<nodul de pe hartă>` în locul terenului se deschide când grupul ajunge la locul acela, ales de jucător pe hartă (din 28 decembrie 2026: pe lângă celelalte trece fără oprire, iar ce e în ele rămâne), o singură dată în tot jocul, și niciodată din întâmplare. Semnul lui e `vazut_<id>`. Nu ține loc de întâmplarea zilei. Sunt șapte: Copacul mare, Podul ars, Stâna de sub poartă, Poarta de piatră, Muchia dealului, castelul și Vadul.
  - **În trecere** (`trece:<nodul>`; propus de Claude, 28 decembrie 2026): o priveliște dintr-un nod care nu e loc pe hartă. Vine o dată în tot jocul, ziua, în primele două ore de mers după nod, oriunde ar duce drumul, și nu ține loc de întâmplarea zilei. Acum e doar Muchia dealului, scoasă de autor dintre locuri. O salvare mai veche care stă acolo pornește de la castel (`InLoculLui`).
  - O opțiune cu `popas=<id>` oprește grupul acolo peste noapte. Se vede doar între orele din `ora=`; la sosire, tabăra se face chiar acolo.
  - `vede=1`: de sus se vede ce așteaptă pe drum: la un loc, primele două zile ale drumului următor, arătate pe hartă la plecare (`s_DrumulVazut`).
- **Pământul ocolișului** se schimbă de patru ori: pădure, dealuri, pădure, câmp, lanuri. Terenul și orele fiecărei bucăți sunt în `sector.txt` (`sector_drum=`). Dacă ocolișul pare prea lung sau prea scurt, se întoarce o singură cifră: orele de la `vad|rascruce_stanca` (19).
- **Ce s-a văzut dinainte** (`Calatoria.Vazute.cs`) se ține pe zile: o întâmplare văzută vine în ziua ei, iar o zi văzută liberă rămâne liberă, în afară de locuri.
- **Popasurile cu nume** (`sector_popas=` în `sector.txt`; `Calatoria.Popasuri.cs`): nouăsprezece, fiecare cel mult o dată pe drum. Dintre cele trase după teren vin întâi cele la care grupul n-a dormit încă în călătoria asta (`s_PopasuriStiute`, 27 decembrie 2026): drumul mare e făcut din două drumuri, iar câmpul deschis venea pe amândouă. Șapte sunt ale unor locuri: grupul le prinde dacă seara cade aproape, și merge până la două ore peste apus ca să ajungă la ele. Celelalte se trag după teren. Fiecare are un singur dar sau o singură hibă, doar pentru noaptea aceea (`TreburiTabara.Popasul.cs`); cheile sunt explicate deasupra rândurilor din `sector.txt`. Unde nu vine nicio fiară (`atac=0`, sub zidul castelului) nu rămâne nimeni de strajă degeaba, iar seara următoare se întoarce straja de dinainte (`TaberaNoptii.Panoul.cs`, `NuVineNimic`).
- **Lemnele**: un om aduce cel mult două brațe pe seară, iar grupul duce cel mult patru (`TreburiTabara.LemnePeSeara`, `PlafonLemne`).
- **Convoiul** (`Convoiul.cs`) are trepte cu nume, la 50, 40, 30, 20, 10 și 0 zile rămase: o veste pe panoul mic, un rând în jurnal, vorbe pe drum. Vestea așteaptă până nu mai e nimic pe ecran, iar cea nespusă până la capăt vine din nou. Tot acolo stau faptele care îl întârzie (`k_Fapte`: deocamdată doar podul eliberat, două zile) și zilele de drum ale grupului: 26 de la sătuc, 4 prin pod, 10 pe ocoliș. La zero jocul merge mai departe.
- **Pe hartă** (`HartaSectorului.Vazute.cs`): un semn pentru azi și unul pentru mâine, acolo unde vine întâmplarea, cu cine a văzut-o pe cartonașul lui. O zi văzută liberă are punctele verzi. La fel pe banda drumului, și pe drumul văzut de aproape: un disc pe zilele ei, sau o dungă verde sub ziua liberă.
- **De pe marginea drumului** (`DrumulDeAproape.Margine.cs`), doar pe drumul văzut de aproape, doar ziua și nu la ×2: vreascuri, un izvor, sunătoare (cu Fratele Elian), hribi, o pungă pierdută (cu Finn). Apar cam o dată pe zi, cel mult de două ori, și se iau cu un clic. Câte, unde și cât de des: tabelul `k_Culese` și cifrele de sub el.

## Drumul liber (decis de autor, 28 decembrie 2026)

1. Un drum duce la un singur loc, ales pe hartă; e cel mai scurt care nu trece prin bucata ținută de garnizoană (`Planifica`, `Cale`). Pe lângă celelalte locuri grupul trece fără oprire, iar semnul „văzut” al unui loc se pune doar la sosirea în el.
2. La sosire (`Sosire`) se deschide ce e în loc: întâmplarea lui, garnizoana, satul, altfel pictura și o frază. Apoi harta e a jucătorului; nimic nu pornește singur.
3. Nopțile și rațiile se socotesc pe fiecare drum, de la ora de acum. Noaptea, dintr-un loc fără casă, prima noapte a drumului e o tabără acolo (`popasuri[0] == 0`), cu popasul cu nume al locului, dacă are.
4. Etapa (pagina cărții, încrederea, cuvintele date) ține din sat în sat (`Etapa.cs`). Întâmplările tutorialului de pe ocoliș vin pe orice drum cu o noapte care folosește o bucată din el (`PeOcolis`), în ordine, cu zilele socotite de la plecarea din sat.
5. „Ocolește podul” e același drum, direct la Rast, și de la pod. O călătorie salvată în mijlocul ocolișului merge mai departe așa.

- **Probe**: `proba_drum.py` (simulatorul, adus la zi: `Locurile`, `LaCerere`), iar în joc `_teste/revizie/unelte/unity/Lista3Test.cs` (`A3.DeOriunde [false]`: de oriunde oriunde, fără pod; `A3.Fa`: gesturi).

### Contururile locurilor

**Toate cele 15 sunt desenate de autor** (28 decembrie 2026, în `_teste/editor/contururi_sector7.html`) și stau în `sector.txt`, puse cu `_teste/editor/pune_contururi_sector7.py <fișierul lui>` (`--proba` întâi); liniile lui nu se simplifică și nu se îndreaptă. Se ating doar Poarta de piatră și Piatra cu semne (câțiva pixeli, la 1006,213). După ele s-au mutat câteva nume (`sector_nume=`), ca niciunul să nu stea peste locul altuia. Proba, în Play: `_teste/revizie/unelte/unity/Contururi7Test.cs` (`Pixeli`, `Fiecare`, `Clicuri`, `Placutele`).

Se pun fără cod: un rând `contur=<locul>|<x,y x,y ...>` pentru fiecare, cu oricâte colțuri (0..1, din stânga sus), în `Surse/Sector7/sector.aranjare.txt`. Ele țin locul celor din `sector.txt`. Lumina intră de pe margine după forma lor (`contur_lumina=`). Apoi:

    python -I -X utf8 Tools/img/sat_imagini.py Surse/Sector7/sector.txt Assets/Art/Sector7
    unity command script run --project-path . --file Tools/unity/SatBuilder.cs --entry SatBuilder.Build --args '["Surse/Baum/sat.txt"]'

## Întâmplări noi, vremea și vorbele de pe drum (pasul C2, 26 decembrie 2026)

Textele și cifrele sunt **propuse de Claude**, PROVIZORII; povestea, cu variante, e în `poveste_de_verificat.md`.

- **Zece întâmplări în plus** (`Surse/Drum/evenimente.txt`; imaginile, `Assets/Resources/Evenimente/<id>.png`): capcanele orcilor, fagul căzut, apa rea, vânătorii orci, focul din miriște, doi bătrâni care se întorc acasă, tălpile lui Finn, merindele ude, ceața deasă, ruperea de nori. Nicio ieșire nu e pe gratis: cu omul potrivit costă mai puțin.
- **Când poate veni una** (al cincilea câmp din `eveniment=`; `Calatoria.PoateVeni`): pe o vreme anume, după atâtea ore de drum, cu atâtea rații, doar pe drumul spre pod, cu cineva în grup. Cheile sunt explicate la începutul fișierului.
  - `sigur=1`: vine prima dată când i se potrivesc vremea și pământul, fără zar (ceața deasă, ruperea de nori).
  - `vazut=`: ce vede de departe cine se uită la drumul de mâine („urme de cizme grele pe potecă”), în locul titlului. Cu `-`, nu se vede nimic dinainte. Nici ce ține de vreme nu se vede dinainte.
- **Cele patru fiare ale Aldariei** (pasul 5_07, 26 decembrie 2026) vin tot de aici, câte o singură dată. Scorburarul (ziua a cincea) și Pietrosul (ziua a treia) sunt în `sector_ghid=ocolis`; lupii de ceață și Sălămâzdra au `sigur=1` și vremea lor. Cine e fiară scrie în `Calatoria.k_Fiare`, după numele de pe fișă. Unde din depărtare se vede altceva decât fiara (`vazut=un buștean gros…`), semnul de pe hartă e cel obișnuit, nu fața ei.
- **Rânduiala unei zile** (`Calatoria.Poate`): întâi ce s-a văzut din ajun; apoi ce aduce vremea; apoi cele sigure ale drumului; la urmă, zarul. Cel mult două pe zi, a doua numai dintre cele sigure. Niciodată două întâmplări cu fiare în aceeași zi. Cât toarnă, nu vine nimic în afară de ruperea de nori. După asfințit, cât mai merg până la popas, vine doar ce s-a văzut din ajun: un răspuns de trei ore ar duce tabăra la miezul nopții.
- **Efecte noi ale opțiunilor** (`Calatoria.Intamplari.cs`): un singur om obosește (`obosit=`) sau pierde viață (`viata_lui=`), vremea se schimbă pe loc (`vreme=`), inamicii au la ei și altceva (`prada=`: se primește numai dacă lupta e câștigată).
- **Vremea se schimbă singură** (`VremeaDrumului.cs`; acceptat de autor, 23 decembrie 2026), în zori (5:00), la amiază (12:00) și seara (19:00), în sat și pe drum. Șansele sunt în cele trei tabele din fruntea clasei: din 100 de dimineți, cam 62 sunt senine, 15 cu ceață, 15 cu ploaie măruntă și 8 cu ploaie torențială. Ceața și ploaia torențială vin numai dimineața și trec până la amiază. Prima zi a jocului rămâne senină până seara.
  - Ce urmează se trage dinainte (`Urmeaza`, `Cand`).
  - La popas, vremea nopții se așază înainte să se deschidă tabăra; în zori, ploaia pornește sau se oprește chiar pe imaginea taberei, iar pagina de dimineață spune ce s-a schimbat.
  - Pe drum, pe ceață întâmplările vin mai des (o dată și jumătate); cât toarnă, nu iese nimic în cale. Se scrie pe cartonașul semnului vremii, de lângă ceas. Ce vine rău se scrie și în jurnal.
  - La cele două priveliști (muchia dealului, în trecere, și castelul), ceața se ridică, iar ploaia torențială se domolește, când ajunge grupul (`VremeaDrumului.SeVede`): valea de care vorbesc trebuie să se vadă.
  - În luptă vremea nu se schimbă: ceasul ei stă.
- **Vorbele de pe drum** (`VorbeleDrumului.cs`; textele, în `Assets/Resources/Drum/vorbe.txt`, cu formatul explicat deasupra lor): o schimbare din fișier se vede la următorul Play, fără refacerea scenei.
  - **Vorbele între doi** (26): se spun o singură dată în tot jocul, cel mult una pe zi, când se potrivesc cu clipa: după o luptă câștigată, aproape de pod, cu sacul gol, pe ceață, pe ploaie, dimineața, spre seară. Fiecare lasă un semn (`vorba:<id>`, de care poate întreba orice text de mai târziu) și un rând în jurnal. Prima vorbă a lui Vale cu fiecare îi aduce +1 încredere (`apropiat:<cine>`).
  - Cât vorbesc doi, nu se deschide nimic peste ei: întâmplările, tabăra și sosirea așteaptă, iar pe hartă pasul e de patru ori mai mic. O vorbă nu începe dacă în următoarele cinci ore de mers îi așteaptă ceva. O tabără cerută cât vorbesc („Oprește”) se face chiar acolo, îndată după ultima vorbă, înaintea oricărei întâmplări. O replică tăiată de o oprire sau de schimbarea vederii se spune din nou; sub carte și sub rucsac, replica așteaptă. La fel merg și două feluri de vorbe de unul singur, spuse o singură dată: ploaia simțită dinainte și vorbele despre convoi (`VorbeleDrumului.DeAuzit`); altfel, întâmplarea care se deschidea imediat după ele le tăia.
  - **Vorbele de unul singur** (56): o dată pe drum, la 8–12 secunde; una tăiată îndată ce a apărut (mai puțin de o secundă și jumătate) poate veni din nou. Când e una legată de clipă, ea vine de șase ori din zece. Vremea are vorbele ei: ploaia se simte cu trei ore înainte (genunchiul lui Roderick), apoi se spune o dată când începe, când stă, când se ridică ceața.
  - Pe drumul spre casă nu vorbesc doi. Pe întuneric și în ziua sosirii nu pomenește nimeni de tabără sau de foc.
- **„Se lasă seara”**, în câmp deschis și pe cer senin, are în spate apusul pictat, cât ecranul (`Assets/Resources/Evenimente/mari/apus.png`; `PanouMic.CuPictura`). În pădure, pe podiș sau pe ploaie rămâne ca înainte, peste hartă.

## Baum, aranjat de autor (19 decembrie 2026)

Autorul a cerut să aranjeze el clădirile Baumului pe harta sectorului, apoi să fie pictat din nou după aranjarea lui. Clădirile sunt cele din hărțile Baumului văzute de aproape. Tot autorul a tras palisada, bucata căzută și un turn de pază.

Unde stau lucrurile:
- **Pagina** a fost făcută cu `Tools/img/baum_aranjare.py`.
- **Aranjarea lui** e în `baum_nou/baum.aranjare.txt`, în pixelii hărții de 1920×1080.
- **Ghidul** pentru model e `baum_nou/colaj.png`, făcut cu `Tools/img/baum_colaj.py`.

Ce conține ghidul:
- partea hărții din jurul Baumului, de patru ori mai mare;
- satul vechi, șters în interiorul zidurilor noi;
- clădirile, palisada și turnul, puse unde le-a pus autorul.

**Pădurea de la nord-vest** umple colțul dintre capătul zidului de vest și începutul celui de nord, în spatele bisericii și al tavernei. Acolo nu e zid (spus de autor: „acolo trebuie să fie peste tot pădure”), iar pădurea coboară de la tabăra Kaiei.

**Prima pictare** (Nano Banana 3, 4K, două variante, 4 credite):
- variantele sunt `baum_nou/zi_a.png` și `zi_b.png`;
- autorul a ales-o pe A;
- pusă pe hartă cu `Tools/img/baum_pune.py`, ea dă `generate/v8_zi_a.png`.

Observațiile autorului la varianta A:
- poarta nu se leagă bine de palisadă;
- sub casa lui Vale sunt două grădini de legume îngrădite, care deranjează;
- vrea să pună el copaci și tufe dese, fiecare separat.

**Pagina pentru copaci** pornește de la aranjarea lui, peste harta cu varianta A:

```
python Tools/img/baum_aranjare.py _teste/baum_aranjare/baum_copaci.html --din Surse/Sector7/baum_nou/baum.aranjare.txt --fundal Surse/Sector7/generate/v8_zi_a.png
```

**Ghidul următor** (`baum_colaj.py --peste zi_a.png`) e varianta A, cu trei lucruri adăugate peste ea:
- copacii și tufele lui, ca semne;
- legăturile porții: zidurile care se termină la poartă pornesc acum din capetele aripilor ei;
- locul grădinilor, șters.

**A doua pictare, cea din joc** (Nano Banana 3, 4K, 2 credite pe zi și 2 pe noapte):
- **aranjarea**: `baum_nou/baum.aranjare.txt` e cea cu copacii, tufele și zidul de vest refăcut de autor, care pornește din poartă; prima aranjare e în `baum.aranjare_cladiri.txt`;
- **ghidul**: `baum_nou/colaj2.png`, adică varianta A cu:
  - semnele copacilor (cei din spatele clădirilor sunt ascunși de ele);
  - zidul vechi de vest șters, iar cel nou tras;
  - grădinile de sub casa lui Vale șterse;
- **ziua** e `baum_nou/zi_c.png`:
  - copacii și brazii sunt pictați, iar brazii din spatele bisericii și al tavernei fac marginea pădurii;
  - tufele dese sunt un gard viu, cu goluri pe unde trec cărările;
  - grădinile au dispărut;
  - palisada se leagă de poartă pe ambele părți;
- **noaptea** e `baum_nou/noapte_c.png`, făcută din zi, cu lumina nopții vechi; lumini sunt la tavernă, la fierărie, la faclele porții și la focul taberei.

Puse pe hartă cu `baum_pune.py`, ele sunt `generate/v8_zi.png` și `v8_noapte.png`, copiate ca `sector_zi.png` și `sector_noapte.png`. Hărțile de dinainte sunt `generate/v7_*`.

Drumul spre gardul putred trecea peste taverna nouă. Acum ocolește taverna prin vest, prin pădure.

**Conturul Baumului** (`contur=baum`) e cel desenat de autor pe 28 decembrie 2026, ca toate celelalte (mai sus, „Contururile locurilor”).

Credite pentru Baumul aranjat de autor: 8 (cele 8 aprobate), deci 4 pe primele două variante, 2 pe zi și 2 pe noapte.

## Garnizoana de la pod și cele două drumuri până la sătuc (decis de autor, 19 decembrie 2026)

Pe drumul mare, la podul de piatră de la apus de Baum, stă o garnizoană de orci care ține podul și nu mai lasă pe nimeni să treacă. Taxa de la început a ieșit din joc (ales de autor, 23 decembrie 2026: „fără taxă, doar luptă sau ocoliș”); cum merge podul acum e mai jos, la „Podul, îndreptat”.

**Pe hartă** (Nano Banana 3, 2K, 2,25 credite din cele 30): bucata din jurul podului e repictată ziua (două variante, aleasă A) și noaptea. Are:
- o palisadă cu corturi și un foc;
- steagurile roșii ale orcilor;
- bariera de pari care închide podul;
- noaptea, lumina focului.

Bucata, la 440,600–800,802 pe imaginea de 1920×1080, e lipită cu `Tools/img/bucata_pune.py` și dă `generate/v9_zi.png` și `v9_noapte.png`, copiate ca `sector_zi.png` și `sector_noapte.png`.

**Podul de piatră** e un loc nou pe hartă (`sector_loc=pod`), cu garnizoana lui (`sector_bariera=`).
- **Lupta** se dă pe locul ei, `Test_LuptaPod` (`Surse/Fundaluri/Pod/README.md`): palisada, bariera și podul, în spatele orcilor.
- **Victoria** pune semnul `pod_liber`, iar drumul mare e deschis.
- **Câți orci sunt** e PROVIZORIU, propus de Claude; vezi „Podul în două valuri”, mai jos.

### Podul, îndreptat (făcut, 25 decembrie 2026, în tura de noapte)

Direcțiile sunt ale autorului (răspunsurile din 23 decembrie: podul nu se ocolește, fără taxă, fără „TODO”, cele două drumuri față în față). Forma, textele noi și cifrele sunt **propuse de Claude**, PROVIZORII.

- **Ce ține garnizoana**: bucata de drum de dincolo de pod, `pod_piatra`–`satuc_drum` (câmpul 6 din `sector_bariera=`). Pe ea nu trece nimeni, din nicio parte, până nu cade garnizoana. Înainte era închis doar nodul podului, iar de la pod se pleca drept la sătuc, fără luptă.
- **De la pod** se pleacă doar înapoi. „Plecați pe ocoliș” deschide cardul întoarcerii la Baum, cu rândul „Ocolișul spre Sătucul cu cai pornește de aici.”; ocolișul de la pod ar fi ținut 12 zile fără oprire.
- **Panoul garnizoanei**: „(Atacăm garnizoana.)”, „(Plecăm pe ocoliș.)”, „(Facem tabără aici.)”. Fără taxă. Noaptea și după ce cade bariera, textul, imaginea și prima alegere sunt altele.
  - Cât e deschis, clicul dreapta și iconița hărții nu schimbă vederea, iar Esc deschide meniul jocului.
  - După noaptea de tabără (grupul așteaptă seara acolo), după lupii de noapte și după „Continuă” se deschide singur (`HartaSectorului.Reluata`, `s_NoapteaLa`). Altfel, un clic pe pod îl deschide din nou; sub mouse scrie „Ești aici. Un clic: garnizoana.”
- **Cardul podului**: butonul e „Mergi la pod”. Un rând spune ce mai rămâne după pod: „Apoi, până la Sătucul cu cai: încă o noapte în tabără, 3 rații. La pod alegi: lupți sau pleci pe ocoliș.”
- **Foaia sătucului**, cât e podul închis: două rânduri cu aceleași coloane, „Pe la pod” și „Pe ocoliș”. Fiecare are pe unde trece, durata, sosirea, zilele convoiului la sosire, nopțile, rațiile (cu „lipsesc N”) și butonul lui. Pe hartă se văd amândouă drumurile, iar cel de sub mouse e mai aprins. După ce podul e liber, sătucul are cardul obișnuit. (Din 26 decembrie 2026, rândul spune mai puțin: vezi „Foaia drumului”, mai jos.)
- **După luptă** și la sosirea la sătuc cu oameni care pleacă: vestea vine pe panoul mic al Actului 1 (`PanouMic.Veste`, prin `InterfataSat.Veste`) și rămâne până la „Mai departe” (sau Enter, Spațiu).
- **Mesajele scurte** stau după lungime, între 1,8 și 9 secunde. După primele 1,8 secunde, fișa locului de sub mouse le poate lua locul.
- **Podul liber**: descrierea lui se schimbă (`sector_loc_dupa=pod|pod_liber|…`), iar cardul are „Pornește”. Se schimbă și harta, ziua și noaptea (`fundal_dupa=`, `Surse/Sector7/pod/LIBER.md`): palisada goală, fără steaguri și fără foc, cu bariera ruptă și drumul deschis.
- **De dincolo de pod** (cine a venit pe ocoliș, cu garnizoana încă acolo): cardurile locurilor de dincoace arată doar ocolișul, cu un rând roșu care spune de ce. La pod se ajunge, și se luptă, doar pe malul dinspre Baum.
- **Textele** care pomeneau taxa sunt schimbate: descrierea podului, replica Kaiei („Țin podul și nu mai lasă pe nimeni să treacă.”) și răspunsul lui Finn la „Ce mai faci?” („măcar ele n-au topoare”). Sunt trecute în `poveste_de_verificat.md`.

### Podul în două valuri (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude, cifrele PROVIZORII)

- **Bariera**: doi orci și Aruncătorul, în spate. **Palisada**: Zdrobitorul și doi orci. Fiecare om peste trei (Roderick, Bram) aduce câte un orc în plus în fiecare val (ultimul câmp din `sector_bariera=`).
- **Răgazul** dintre ele: o rundă fără inamici, în care merg abilitățile pe aliați și obiectele. Cu „Fugi” te retragi: 2 ore, fără viață pierdută, și păstrezi prada barierei.
- **Prada** (`Prada.cs`): 9 monede și o poțiune de viață la barieră; 9 monede și merindele la palisadă.
- **Ce cade rămâne căzut**: după retragere sau înfrângere, semnul `pod_bariera` lasă doar palisada de luptat. Panoul, cardul și terenul arată bariera ruptă.
- **Noaptea** (20:00–5:30): cei din palisadă își pierd prima tură, iar ai noștri au 10 precizie mai puțin. Dacă bariera căzuse dinainte, palisada e trează.
- **Semne**: `pod_bariera`, `pod_liber`, `trofeu_steag` (steagul luat de Finn), `steag_aratat` (văzut de Berta).
- **Textele** sunt în `Assets/Scripts/Sat/TextePod.cs`; valurile le citește `Inamicii.cs`. Textele nu numără orcii.
- **Pentru probe, fără Unity**: `python _teste/revizie/unelte/simulator/cod/proba.py . podul` joacă podul cu codul jocului, de la panou până la vestea de după luptă.

### Sosirea, într-un singur loc (făcut, 25 decembrie 2026, în tura de noapte)

Direcțiile sunt ale autorului (răspunsurile din 23 decembrie). Forma, textele noi și cifrele sunt **propuse de Claude**, PROVIZORII.

- **Un singur loc**: `HartaSectorului.Sosire`. Drumul văzut de aproape nu mai încheie el drumul: când grupul ajunge, se oprește o clipă, apoi jocul trece singur pe hartă, iar harta face tot ce ține de sosire. Înainte, de aproape apărea doar „Am ajuns.”
- **Ce face sosirea**:
  - pune semnul `ajuns_<loc>` (pasul din carte se bifează);
  - îi trimite acasă pe cei veniți doar până acolo (Roderick și Bram, la sătuc);
  - întoarce în rucsac piesele puse de jucător pe ei;
  - la podul închis, deschide panoul garnizoanei;
  - spune vestea.
- **Vestea**: după un drum cu o noapte în tabără sau cu o luptă, e pagina etapei (la sfârșit, „Interfața drumului”), care spune și cine se întoarce la Baum. Când pleacă cineva după un drum fără ele, vine pe panoul mic al Actului 1 și rămâne până la „Mai departe”. Altfel (o oră până la Copacul mare) rămâne fișa de la mouse, ca înainte.
- **De ce se întorc Roderick și Bram**: cât e garnizoana la pod, „să-l apere dacă vin orcii de la pod”; după ce podul e liber, „să apere satul”. E trecut în `poveste_de_verificat.md`.
- **Piesele puse pe Roderick sau pe Bram** se întorc în rucsac când pleacă din grup: la sosire și la „Rămâi în sat” (`Grupul.LaPlecare`, `Echipamentul.CeALasat`). Jurnalul o scrie. Ce era al omului de la început rămâne la el.
- **Pe drumul văzut de aproape**:
  - cât e deschis un eveniment sau tabăra, și cât trec orele pierdute sau noaptea, Esc, clicul dreapta, „Înapoi” și harta mică nu mai duc pe hartă, iar „Înapoi” e ascuns;
  - cu ceva deschis deasupra (cartea, inventarul, „De luat”), Esc și clicul dreapta închid cel mult acel lucru.
- **Replica de drum** se stinge odată cu harta: nu mai rămâne aprinsă după ce intri în sat.
- **Pentru probe**: `_teste/revizie/unelte/unity/SosireTest.cs` (starea într-un rând, fețele de sus, un salt aproape de capătul drumului).

**Drumurile** (orele după poveste, decise de autor):
- **prin pod**: Baum–pod, ~25 de ore de mers, deci două zile și două nopți (se ajunge în a treia dimineață); pod–sătuc, ~17,5 ore, deci încă o zi, o noapte și o jumătate de zi;
- **ocolișul**: ~120 de ore, deci ~10 zile, pe la podul ars și poarta de piatră, apoi un drum nou spre castelul de pe stâncă (30 de ore, prin dealuri), vad și sătuc;
- **scoase**, ca să fie doar cele două drumuri ale tutorialului: drumul de la răscruce peste vad și drumul din sud, pe la ferma de lângă podul de lemn.
- **peste vad se trece iar, după ce podul e liber** (28 decembrie 2026: trecerea prin vad, cerută de autor; condiția și orele, propuse de Claude, PROVIZORII): `sector_drum=rascruce_vad|lunca_vad` și `lunca_vad|vad`, 5 + 9 ore, cu semnul `pod_liber` la sfârșitul rândului. Un drum cu semn e închis până se pune semnul (`HartaSectorului.Drum.semn`). Atunci se schimbă și foaia vadului (`sector_loc_dupa=vad`), și panoul lui (`loc_vad_scazut`).

**Tutorialul pe drum** (`sector_ghid=`, provizoriu): pe fiecare drum vin sigur câteva evenimente, după primele trei ore de mers ale zilei:
- **prin pod**: călătorul în ziua 1, mistrețul în ziua 2 și, când e loc, doi bătrâni care se întorc acasă; apoi lupta grea de la pod;
- **pe ocoliș**: lupii (luptă) în ziua 2, capcanele în ziua 3, călătorul în ziua 4, mistrețul în ziua 6, vânătorii orci în ziua 7, căruța în ziua 8 (cele legate de un pământ îl așteaptă: căruța vine abia pe câmp).

Restul, ca până acum: evenimentele la întâmplare, taberele în fiecare noapte și lupii de noapte.

**Roderick și Bram**, dacă vin, pleacă înapoi la Baum când grupul ajunge la sătuc.

**Fortul Străjii** rămâne, cu textul „fosta garnizoană a lui Roderick”. Tabăra militară nu mai e nicăieri: nici pe hartă, nici în locuri.

Calendarul rămâne „Luni, 15 Brumărel · 1112”.

## După luptă: fuga, înfrângerea, prada (făcut, 25 decembrie 2026, în tura de noapte)

Direcțiile sunt ale autorului (23 decembrie 2026); cifrele sunt PROVIZORII, propuse de Claude: fuga și înfrângerea în `Assets/Scripts/Sat/UrmariLupta.cs`, prada în `Assets/Scripts/Sat/Prada.cs`.

| Cum se termină | Ce se întâmplă |
|---|---|
| Victorie | prada: lupul, o blană; mistrețul, 3 bucăți de carne friptă și o piele; orcul 3 monede, zdrobitorul 6, aruncătorul 3; garnizoana de la pod, 9 monede și o poțiune de viață la barieră, apoi 9 monede și magazia ei (6 carne friptă, 4 apă, 2 bere), oricâți ar fi ținut podul |
| Retragere (la pod, în răgaz) | 2 ore; prada luată rămâne, iar cei căzuți rămân căzuți |
| Fugă | 2 ore și 2 viață de fiecare om; de lupii de noapte, o rație în locul orelor |
| Înfrângere | 2 rații și cel mult 3 monede; zorii zilei următoare, la ultimul loc de tabără (fără tabără încă: de unde a pornit drumul; la pod: pe malul dinspre Baum); fiecare cu cel puțin jumătate din viață și din armură |

- **Prada care nu încape** în rucsac așteaptă pe foaia „De luat”, care se deschide singură.
- **Blana și pielea sunt marfă**: nu intră în rații, se vând la magazin, cu 3 monede bucata, negustorului din piața Baumului (`Surse/Baum/dialoguri_prada.txt`) și Bertei, la hanul din Rast (`Surse/Satuc/discutii.txt`).
- **Înapoi la ultima tabără** se numără ca o noapte a drumului, deci zilele tutorialului rămân potrivite.
- **Lupii de noapte**: lupta se dă la ora 23 (`UrmariLupta.OraLupilor`), iar zorii se socotesc din seara taberei, oricât ar ține lupta.
- **Vestea „După luptă”** stă pe panoul mic și pe drumul văzut de aproape, nu doar pe hartă. Vine doar când are ceva ce pagina luptei n-a spus (`Calatoria.Rezultat`): scena de după pod sau Tăietura largă învățată (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude).
- **Dimineața de după tabăra la pod**: panoul garnizoanei se deschide singur, o dată (`HartaSectorului.DupaNoapte`), și după lupta cu lupii (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude).
- **Jurnalul**: la evenimente, câmpul al șaptelea din `optiune=` (`Surse/Drum/evenimente.txt`) e rândul din jurnal, la trecut; rândul unei lupte îl scrie sfârșitul ei.

## Așezarea la începutul luptei (făcut, 25 decembrie 2026, în tura de noapte; ecranul „Pregătirea”, 26 decembrie 2026, la pasul L8)

- Locurile le dă `LocurileGrupului.Pentru`: fiecare unde l-a pus jucătorul ultima dată, altfel după abilități (`ReguliLupta.LocuriDupaAbilitati`: împărțirea cu cele mai multe abilități la îndemână). Jucătorul le schimbă pe ecranul „Pregătirea” (`Surse/Interfata/README.md`). Luptele de probă din F2 păstrează ordinea aleasă acolo, fără ecran.
- **Cine e prins dormind** de lupi, noaptea, fără strajă, nu are când să se așeze (decis de autor). Grupul stă în ordinea de drum: Vale în față, jos; Fratele Elian în față, sus; Finn la mijloc, jos; apoi ceilalți, cum au venit. Altă pedeapsă nu are, în afară de fuga închisă în prima rundă (propus de Claude). Semnul e `Calatoria.s_Surprinsi`; o altă ambuscadă nevăzută îl va pune la fel.
- **Cine cade**: înaintează doar cei din spatele lui, de pe linia lui (`LuptaPeRunde.InainteazaCeiDinSpate`). Loviturile inamicilor se numără de la primul rând ocupat (`ReguliLupta.PrimaColoana`).

## Apusul, rațiile și evenimentele tutorialului (făcut, 25 decembrie 2026, în tura de noapte)

Alegerea de la apus e decisă de autor (23 decembrie 2026); forma, textele și cifrele sunt **propuse de Claude**, PROVIZORII.

- **„Se lasă seara”** (`HartaSectorului.SeLasaSeara`, panoul `PanouMic.DouaCai`): la 19:00, cu cel mult 2 ore până la țintă (`TreburiTabara.MarsOre`), alegi tabăra sau marșul. Marșul (`Calatoria.MergiNoaptea`) n-are popas și nici evenimente, iar a doua zi toți sunt obosiți. Ora de pe buton e ora la care se ajunge. La fel pe drumul văzut de aproape.
- **„Rațiile nu ajung”**: la „Pornește”, o întrebare, cu cardul rămas dedesubt.
- **Evenimentele tutorialului** (`Calatoria.DinGhid`): fiecare la prima ocazie din ziua lui sau de după, după trei ore de mers în ziua aceea, înaintea oricărui alt eveniment. Unul din ele poate fi al doilea din zi, la cinci ore de mers după primul (pasul C2). Cele întâlnite rămân ca semne, `eveniment:<id>`, și nu mai vin niciodată. Iscoada lui Finn le vede din ajun.

## Interfața drumului (pasul D1, 25 decembrie 2026)

Acceptată de autor pe 23 decembrie 2026 (studiul: `_teste/revizie/date/anexa_ui_drum.md`). Forma, textele și cifrele sunt **propuse de Claude**, PROVIZORII. E făcută din piesele Actului 1; nouă e doar foaia lată de pergament, `Assets/Resources/Actul1/ui_foaie_lata.png`, scoasă de `Tools/img/foaie_lata.py` din pergamentul meniului de pornire.

### Foaia drumului, numele și convoiul

- **Foaia unui loc** (simplificată de autor pe 28 decembrie 2026), mereu jos în stânga (`HartaSectorului.Foaia.cs`). În stânga ei: imaginea locului (`Assets/Resources/Locuri/<id>.png`; dacă lipsește, cea a întâmplării lui, `Evenimente/loc_<id>.png`), numele și descrierea. În dreapta: de unde e drumul, cât ține și drumul pe nopți. Se închide cu „X”-ul de la colț (`Interfata/ButonX.cs`), cu un clic pe hartă lângă locuri (`ClicAlaturi`), cu Esc sau clicul dreapta. Enter pornește, dar nu mai scrie. Un clic pe alt loc schimbă doar ce scrie. Cât e deschisă, se scrie din nou la fiecare minut de joc care trece și după fiecare rație făcută (`CuCe`), deci corturile se mută cu ceasul.
- **La sătuc, cât e podul închis**, cele două drumuri stau unul sub altul, la aceeași scară, fiecare cu butonul lui (tastele 1 și 2). Cel de sub mouse e mai aprins pe hartă.
  - Rândul are numele drumului, drumul pe nopți, cât ține și butonul: „Mergi la pod” sau „Ocolește podul”. Fără card sub mouse.
  - Întrebarea de la plecare, când rațiile nu ajung, are „(Facem rațiile.)”.
- **Drumul pe nopți** (`BandaZilelor.cs`, din 28 decembrie 2026), același pe foi și pe banda de jos: un drum de cerneală și aur, desenat ca plasă (`DrumDesenat.cs`), cu un cort și ziua lui la fiecare noapte, săbiile la pod, rombul la capăt; partea mersă e doar cerneală. Pe foi, sub fiecare cort stă ce cere noaptea aceea: rațiile una câte una dacă nopțile sunt rare, altfel un săculeț umplut cât ai, și brațul de lemne; cele care lipsesc au doar conturul (`Resources/Interfata/ratii_gol.png`, `lemne_gol.png`, făcute de `Tools/img/harta_provizii.py`). Mărimile: `HartaSectorului.PeUna`, `PeDoua`. Pe hartă, punctele zilei de azi sunt aurii, iar corturile au numărul nopții (`HartaSectorului.Zile.cs`); cu două drumuri, doar pe cel de sub mouse.
- **Numele locurilor** sunt pe plăcuțe de pergament și se apasă ca locul însuși (`HartaSectorului.Nume.cs`). Din 28 decembrie 2026 stau ascunse: butonul mic de sub „Sectorul 7” le arată pe toate (`Joc.DenumirileHartii`, ținut minte în opțiuni); altfel apare doar cea de sub mouse sau a locului cu foaia deschisă, la locul ei. Casa: se poate intra. Săbiile: o primejdie cunoscută. „!”, pe hartă și fără nume: acolo duce pasul de acum al misiunii. Când un cort, indicatorul sau foaia i-ar acoperi numele, el se mută în cel mai apropiat loc liber.
- **Locurile goale**, sau cele în care nu mai e nimic de văzut: la sosire și la clic, pictura lor și prima frază din descriere, cu „(Facem tabără aici.)” și „(Mergem mai departe.)” (`PopasLaLoc`). Ce să fie în ele hotărăște autorul; un loc prinde viață cu un eveniment `nod:<nodul>` în `Surse/Drum/evenimente.txt`.
- **Convoiul** (`Interfata/PlacaConvoiului.cs`), sus în dreapta: zilele lui și șase romburi, unul aprins de la început, apoi încă unul la 50, 40, 30, 20 și 10 zile. Sub mouse, un card: treapta pe nume, zilele de care are nevoie grupul și rezerva. Numele treptelor și zilele drumului sunt în `Convoiul.cs`.

### Cât merg

- **Banda drumului** (`BandaDrumului.cs`), jos, la mijloc, aceeași pe hartă și pe drumul văzut de aproape: cât mai e până la popas și până la capăt, zilele drumului, pauza (Spațiu), ×2 (tasta 2) și „Oprește”. Butonul din stânga trece de pe hartă pe drumul de aproape și înapoi.
  - Cartonașul fiecărui buton stă deasupra benzii, nu peste cuvintele ei (`InterfataSat.Fisa(…, deasupra)`). Un loc de pe hartă lăsat de mouse în clipa în care ajunge pe bandă nu-l mai stinge: `LiberaPentru(gol, lasat)`.
- **Pauza** ține pe loc grupul și ceasul. Cât ține, harta se poate apăsa: foaia altui loc arată drumul de aici (`HartaSectorului.Oprire.cs`). Pauza și ritmul stau în `Pasul.cs`; pauza se termină odată cu drumul, ×2 rămâne și pentru următorul.
- **„Oprește”** (`Oprirea.cs`): tabără aici, înapoi de unde am plecat, în altă parte sau mai departe, fiecare cu prețul ei: rațiile până la capătul drumului și ora la care ajungi, ca să se poată compara. O tabără făcută după-amiaza ia tot restul zilei.
  - Esc sau clic dreapta: grupul merge mai departe (`PanouEveniment.Arata(…, laEsc: true)`), fiindcă panoul l-a deschis chiar jucătorul. La o întâmplare trebuie ales: acolo Esc deschide meniul jocului.
- **Tabără unde ești** (`HartaSectorului.PopasLaLoc`; făcut, 25 decembrie 2026, în tura de noapte; propus de Claude): un clic pe locul unde stă grupul, dacă nu e un sat, deschide pictura locului și două alegeri: „(Facem tabără aici.)”, cu prețul ei, sau „(Mergem mai departe.)”. Până atunci, după lupta de la pod trebuia să pornești și să apeși „Oprește”.
- **Titlul** (`TitluDrum.cs`): „Spre Podul de piatră”, iar sub el „ziua 1 din 3 · lanuri”. Îl scrie banda, și cât e acoperită de o întâmplare.
- **Lemnele** se văd sus, lângă monede. Întrebările panoului mic au tastele 1, 2, 3.
- **Îndreptat la proba pasului** (25 decembrie 2026):
  - numele de pe hartă se feresc și de bandă („Baum” stătea cu marginea pe ea);
  - Esc-ul care închide rucsacul deschis peste „Ne oprim puțin” nu mai închide și panoul, iar prețul în rații („−3 rații (ai 0)”) ține seama de ce ai făcut în rucsac;
  - „Se lasă seara” vine singură, deci tastele ei se aud abia după o treime de secundă: un „2” apăsat pentru grabă nu mai alege mersul pe întuneric;
  - pe drumul de aproape, torțele lui Vale și Finn nu se văd deloc sub o zecime de foc (`Lumina/Torta.cs`). La ora 7 rămâneau o scânteie pe piept și o mână lipsă, iar cu pauza pusă în zori se vedeau tot timpul.

### Întâmplările

- **Un eveniment e o scenă** (`PanouEveniment.cs`): imaginea sus, caseta de dialog a Actului 1 jos (`CasetaDialog.cs`), peste drumul întunecat. Ceasul, rațiile și monedele rămân luminate, fiindcă ele se schimbă. O imagine pe tot ecranul stă în `Assets/Resources/Evenimente/mari/<nume>.png` (podul); celelalte, în `Evenimente/`. Noaptea, între 20 și 5:30, îi ia locul `<nume>_noapte`, dacă există (au una garnizoana și bariera ruptă); o pictură de zi fără noapte primește culoarea lunii, din cod.
- **Opțiunile** au tastele 1–9 și prețul pe plăcuțe (`Calatoria.Costuri`). „+ ?” înseamnă că se poate câștiga ceva, dar nu spune ce. Sub mouse, lângă ceas, rații și monede apare cât ar lua opțiunea.
  - **Un clic grăbit nu alege nimic** (`PanouEveniment.LaClic`; făcut, 26 decembrie 2026, la proba pasului 5_05; propus de Claude): în prima jumătate de secundă a panoului mouse-ul nu se aude, iar o mână care tot apasă nu se aude până nu se oprește puțin. Pe drum panoul vine singur, chiar sub mouse: Copacul mare se deschide la mai puțin de o secundă după „Pornește”, în același loc, și al treilea clic trecea pe lângă el necitit. La fel „Mai departe”, după un dublu clic pe o opțiune. De la pasul 6_02, aceeași regulă e la toate ferestrele (`Ferestre.Apasat`; `Surse/Interfata/README.md`, „Un singur loc știe ce e deschis”).
- **Sfatul grupului**: cine vrea o opțiune are fața pe ea și o vorbă când ții mouse-ul pe ea: rândurile `sfat=` din `Surse/Drum/evenimente.txt`, puse în hartă de `SatBuilder`. Alegerea ei îi aduce +1 încredere, o dată de om pe etapă (`GrupulPeDrum.cs`); fața celui deja ascultat e stinsă. Ocolișul, sfatul lui Elian și al lui Finn la pod, se socotește abia la sosirea în cătun cu podul încă ținut.

### Pagina etapei

- **La capătul unui drum** cu cel puțin o noapte în tabără sau o luptă se deschide cartea (`PaginaDrumului.cs`, `HartaSectorului.Sosire.cs`): în stânga locul, cu imaginea și data; în dreapta ce a fost pe drum. Ține și de ce a fost înainte de o înfrângere, de un ocol sau de așteptarea la pod (`Etapa.cs`).
- **Butoanele**: „Intră în …” (Enter) și „Rămâi pe hartă” (Esc). Din 28 decembrie 2026 pagina vine doar la un sat; la celelalte locuri se deschide ce e în ele, iar etapa merge mai departe.
- **La podul ținut de garnizoană** nu vine nicio pagină: etapa merge mai departe.
- **Cine a căzut** (`Etapa.Lupta`): toți cei care au căzut în luptă, ridicați sau nu, adică aceiași care au „a căzut, rană grea” pe pagina luptei. În câte lupte se spune doar când sunt cel puțin două („Vale (în 2 lupte)”). Până pe 27 decembrie 2026 apăreau doar cei rămași jos la sfârșit. O înfrângere nu-i mai numește: acolo cad toți.
- **Rândurile grupului** (`GrupulPeDrum.Sfarsit`; făcut, 27 decembrie 2026, în tura de noapte; propus de Claude): față de cine s-a ținut Vale de cuvânt și față de cine nu, cu cât a crescut încrederea fiecăruia și, unde hanul are o seară a lui, că diseară se poate dormi în paturi. Înaintea paginii, cei cărora Vale le-a dat un cuvânt spun ce s-a ales de el (`fag_sosire`, în `Surse/Drum/grup.txt`).
