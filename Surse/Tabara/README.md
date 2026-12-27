# Tabăra de noapte (Actul 2)

Decis de autor (`jocul_nou.md`, „Tabăra de noapte”):
- fiecare oprire de noapte e o tabără: se folosesc rațiile, se oblojesc rănile, se spun povești la foc;
- trebuie să dea o senzație de liniște, calm și siguranță;
- pentru foc trebuie lemne; lângă o pădure, cineva din grup poate aduna lemne sau vâna;
- unii sunt mai buni decât alții la treburile astea.

`interfata_actul2.md` adaugă panoul taberei, în locul panoului mic cu Dormi și Muncă din Actul 1: focul, rațiile, oblojitul, cine adună lemne sau vânează și poveștile.

## Imaginile

Sunt patru, generate cu Seedream 5.5, la 2K (16:9). Nu au oameni; grupul e în panou. Ca referință stilul locului de campare din pădurea Baumului (`Surse/Baum/padure/padure_campsite_seara_aliniat.png`) și mijlocul drumului:
- **pădurea**, după mijlocul pădurii;
- **locul deschis** (câmpie, lanuri, podiș), după mijlocul câmpiei.

Ce e în ele:
- un foc mic, între pietre, cu un ceaun pe un trepied, aproape de mijloc;
- trei culcușuri, desagi, lemne, un felinar și o copertină;
- noaptea, liniște.

Din câte două variante, alese de Claude: `generate/padure_a.png` și `generate/camp_b.png`.
- Pădurea avea jos o bandă goală, întunecată. Pământul pădurii e prelungit până jos printr-o editare (`padure_a_umplut.png`).
- Pentru fiecare loc, o editare cu **focul stins**: cenușă rece, felinarul stins, lumină rece de lună (`padure_a_umplut_stins.png`, `camp_b_stins.png`).

`python Tools/img/tabara.py` pune fiecare imagine cu focul stins exact peste cea cu focul aprins (`aliniaza.py`) și le aduce la 1920×1080, în `Assets/Art/Tabara/`. Sunetul e cel al locului de campare din Actul 1 (`campsite.mp3`).

**Credite:** 6 pe cele 2×2 variante, 1,5 pe pământul pădurii, 3 pe focul stins: **10,5** (1090,75 → 1080,25).

## Cum merge (`Assets/Scripts/Sat/TaberaNoptii.cs`)

La apus, pe hartă sau pe drumul de aproape, peste ce se vedea, apare tabăra: imaginea locului (pădure sau loc deschis), sunetul ei și o căldură care respiră puțin peste foc. Grupul, ora și butoanele rămân sus, ca peste tot.

**Panoul taberei**, jos:
- **Fiecare din grup** are fața, viața și patru treburi pentru noaptea asta: se odihnește, adună lemne, vânează, oblojește rănile. La mouse se vede cât de priceput e la ele și ce dă locul.
- **La început**, cel mai bun la oblojit îngrijește rănile, dacă e cineva rănit. Cel mai bun la lemne le adună, când sunt puține. Cel mai bun vânător vânează, dacă e pădure. Ceilalți se odihnesc.
- **Focul**: arde dacă sunt lemne (grupul pornește cu 2 brațe; arde unul pe noapte) sau dacă cineva le adună. Fără lemne, imaginea trece în cea cu focul stins.
- **Cina**: câte o rație de fiecare.
- **Poveștile**: doar la foc.

**„Dormiți”** arată cum a trecut noaptea:
- cine a adunat câte lemne;
- cine a vânat și ce a prins;
- focul;
- cina;
- cine pe cine a oblojit;
- cât s-au odihnit;
- și, la foc, câteva vorbe între ei.

**„La drum, în zori”** lasă noaptea să treacă. Tabăra se stinge, iar grupul pleacă mai departe.

**PROVIZORIU** (propus de Claude, de hotărât de autor):

| | lemne | vânat | oblojit |
|---|---|---|---|
| Vale | ★★ | ★ | ★ |
| Elian | ★ | – | ★★★ |
| Finn | ★★ | ★★ | ★ |

- **Locul** (cifrele de azi, în cod: lemnele în `TreburiTabara.Locul`, din pasul C3, 26 decembrie 2026; vânatul în `SocotealaNoptii.Vanatul`):
  - pădurea: un braț de lemne sau două de om, 3–5 rații din vânat;
  - podișul: cam un braț, 2–4 rații;
  - locul deschis: cel mult un braț, și nu mereu, 1–3 rații.
- **Ce dă noaptea**:
  - odihna: 4 viață la foc, 1 fără;
  - cei care muncesc: 1 viață la foc;
  - oblojitul: 2 + 2 pe stea, plus 2 la foc;
  - flămânzii pierd 3 viață (din 25 decembrie 2026, foamea crește pe trei nopți: vezi „Foamea și odihna”, la sfârșit);
  - vânatul reușit dă 1 + stelele în rații.
- **Poveștile**: cinci schimburi scurte de vorbe.

## Grupul la tabără, pe ploaie, lumina și sunetul (19 decembrie 2026)

Cerut de autor după primul drum până la sătuc.

**Fiecare din grup se vede la foc.** Sunt Vale, Elian, Finn, Kaia cu Ember, Bram și Roderick, fiecare cu cinci imagini, în `Assets/Art/Tabara/Oameni/`:
- `_sta`: stă la foc, pe un buștean sau jos, întors spre foc;
- `_sta_ploaie`: la fel, cu gluga unei mantale cerate trasă pe cap;
- `_adoarme`: pe culcuș, sprijinit în cot, cu ochii grei;
- `_doarme`: doarme pe culcuș;
- `_doarme_ploaie`: doarme sub o pânză cerată.

Ce face fiecare imagine în joc:
- **Unde stau** (`TaberaNoptii.cs`, `k_LocDeschis` și `k_Padure`): fiecare tabără are patru culcușuri pictate. Primii patru din grup stau la capătul dinspre foc al câte unui culcuș și dorm pe el. Al cincilea și al șaselea stau lângă cort și lângă felinar și dorm în cort.
- **Cum se schimbă**: la „Dormiți” se întind, iar după două-trei secunde adorm. Pe ploaie adorm direct.
- **Lumina**: lângă foc sunt calzi, fără foc devin reci.

**Stilul e cel din Actul 1** (cerut de autor după prima încercare, ieșită ca o ilustrație de carte). Referințele, la fiecare:
- A-pose-ul din Actul 1; Finn are hainele de piele din Actul 2 (`Surse/Echipament/finn_apose_actul2.png`);
- portretul (fața), din `Assets/Art/Interfata/Fete/`;
- o imagine din Actul 1 cu ei stând sau dormind: Elian stă, Bram și Roderick mănâncă, Kaia la foc, Elian și Kaia dorm.

Generarea:
- **Model și format**: nano_banana_3, 2K, cu fundal transparent.
- **Variantele**: cele pentru ploaie și „adoarme” sunt editări ale imaginii aprobate, ca să rămână același om.
- **Unde sunt**: sursele în `Surse/Tabara/oameni/`; cele respinse în `oameni/respinse/`.
- **În joc**: `python Tools/img/tabara_oameni.py` le taie la cât e desenat și le aduce la cel mult 1024 px.

**Pe ploaie** (când `TimpSat.Ploaie` > 0,2):
- **Tabăra** e alta (`CampPloaie.png`, `PadurePloaie.png`, editări ale celor de noapte, cu același loc). Are o copertină peste foc, cortul închis, pânze peste culcușuri, bălți și focul mai slab.
- **Ploaia** cade peste ea în două straturi.
- **Lumina focului** e mai mică.

**Lumina focului**, cerută de autor mai fină și doar în jurul focului:
- **Fără pâlpâit pe tot ecranul**: s-a dus căldura care pâlpâia peste întreaga imagine.
- **O pată caldă pe pământ, în jurul focului**, care respiră încet (o variație de câteva procente).
- **Întunericul de departe**: o umbră ușoară, care nu se mișcă, departe de foc.

**Sunetul**: la tabără se aude doar noaptea (`padure_noapte.mp3`, cerut de autor), iar ambianța hărții tace sub ea.
- Sunetul ploii are loc în `sector_tabara=` (al șaselea câmp), dar **încă lipsește**: în joc nu e niciun sunet de ploaie. Generările de sunete sunt oprite până cere autorul.

**Credite**: 33,75 din cele 50.
- 9 pe prima încercare, respinsă;
- 3 pe proba de stil;
- 19,5 pe cele 26 de imagini bune;
- 1,5 pe cele două tabere pe ploaie;
- 0,75 pe Kaia pe ploaie.

## Ce face fiecare în tabără (19 decembrie 2026)

Decis de autor (`jocul_nou.md`, „Ce face fiecare în tabără”): în fiecare seară fiecare din grup face un singur lucru, o treabă obișnuită (adună lemne, stă de strajă, se odihnește) sau una dintre cele două abilități de tabără ale lui; apoi rațiile, noaptea și dimineața. Cifrele sunt provizorii, de hotărât (lista e în `jocul_nou.md`).

**Panoul** (`TaberaNoptii.cs`), ales de Claude:
- **Sus**: fețele grupului, fiecare cu o iconiță mică a ceea ce face în seara asta. Cel care alege acum e luminat, ceilalți puțin stinși. Un clic pe o față îi dă rândul.
- **Dedesubt**: cele cinci alegeri ale lui, ca niște cartonașe. Primele trei sunt treburile, iar ultimele două, abilitățile lui, scrise cu auriu.
  - La mouse se vede ce face fiecare, cu cifrele (la lemne, priceperea și locul; la strajă, șansa unui atac cu el de strajă).
  - Un clic pune alegerea și trece la următorul.
- **În dreapta**:
  - focul (sunt destule lemne?);
  - cina (câte rații; Finn la ceaun);
  - straja (cine veghează și șansa unui atac);
  - starea grupului (viața, cine e obosit, rănit sau otrăvit).
- **La început** fiecare are o alegere pusă de Claude, provizorie:
  - Elian oblojește dacă e cineva rănit, sau face ceai dacă e cineva otrăvit, rănit sau obosit;
  - Kaia vânează când se termină rațiile (fără ea, Finn gătește la ceaun);
  - Bram repară armurile îndoite;
  - Roderick stă de strajă;
  - cel mai priceput adună lemne, dacă sunt puține;
  - ceilalți se odihnesc.
- **„Dormiți”** arată, în stânga, cum a trecut noaptea și, în dreapta, ce rămâne pentru mâine.

**Regulile** sunt în `Assets/Scripts/Sat/TreburiTabara.cs`, cu cifrele sus. Ce rămâne de la o tabără ține până la tabăra următoare:
- **Pregătirea** (Iscoada, Citește urmele): în luptă, „Încurajare” pe primele runde.
- **Curajul, armele ascuțite și oboseala** intră în luptă cu numele lor (`InLupta.PuneDePeDrum`), toată lupta, și se văd pe fâșia de pe marginea panoului: curajul +5 precizie și +5% critic, armele ascuțite +20% daune, oboseala −10 precizie.
- **Oboseala** e pe fiecare (`Grupul.Membru.obosit`), cu ce l-a obosit (`obositDe`: straja, foamea, marșul de noapte).
- **Otrava și sângerarea** rămase după o luptă (`noptiOtrava`, `noptiSangerare`) se văd pe fața lui.
- **Rana grea** (`noptiRanaGrea`) o are cine a căzut într-o luptă, ridicat sau nu: −10 precizie și nu stă de strajă, două nopți. O închid mai repede Oblojirea lui Elian și o noapte întreagă într-un pat, în sat sau la han. Cine nu poate face o treabă în seara asta e hotărât într-un singur loc, `TreburiTabara.DeCeNu`.
- **Ce a văzut Finn sau Kaia** chiar vine a doua zi (`Calatoria.Prevede`).
- **Încrederea** e acum în `Grupul.Incredere` și o arată cartea.
- **„Vorba bună” e cu un singur om** (făcut, 27 decembrie 2026, în tura de noapte; propus de Claude; înainte, +1 tuturor): scrie pe cartonaș cu cine, iar încă un clic pe el, în mai puțin de două secunde, trece la următorul.
- **Cuvântul dat** (`GrupulPeDrum.cs`): ultimul rând din „Noaptea, pe scurt” spune dacă planul îl ține sau pe care îl calcă; sub mouse, al cui e fiecare și ce cere. „Împarte singur” le ține pe toate cât se poate.
- **Lucrurile de seară** (`TreburiTabara.Rucsac.cs`): unul pe seară, ales pe pătratul mic de lângă „Dormi”, care apare doar când grupul are vreunul. Se consumă doar dacă face ceva în seara aceea; altfel pătratul e stins și spune de ce.
  - mierea: +1 încredere celui mai neîncrezător (altul decât cel cu care vorbește Vale);
  - alifia: +4 viață celui mai rănit și îi închide rana grea;
  - legătura de mușețel: dimineața, ceaiul lui Elian fără seara lui Elian;
  - legătura de lumânări: cu cineva de strajă, încă un punct de pază; rămâne în rucsac unde un atac e oricum sub 2%.

**Iconițele** sunt 15: cele 12 abilități și cele 3 treburi.
- **Stilul**: cerneală pe pergament, ca cele de luptă, cu trei dintre ele ca referință.
- **Generarea**: Nano Banana 3, 1K, 7,5 credite din cele 15.
- **Unde sunt**: sursele în `Surse/Tabara/iconite/`; în joc, `python Tools/img/iconite_tabara.py` le pune în `Assets/Art/Interfata/Tabara/`.

## Noaptea, socotită înainte de somn (pasul D1/4, 25 decembrie 2026)

Acceptată de autor pe 23 decembrie 2026; cuvintele și cifrele sunt **propuse de Claude**, PROVIZORII. Înfățișarea e cea aleasă de autor, „Pe rând, la foc” (mai jos).

- **`SocotealaNoptii.cs`** socotește planul serii după regulile din `TreburiTabara.Treci`, fără zaruri și fără să schimbe pe cineva: lemnele și vânatul de la–până la, cina, șansa unui atac, viața de dimineață și ce aduce fiecare treabă. O regulă schimbată în `Treci` se schimbă și aici.
- **„Ca aseară”** pune treburile de seara trecută, cu care se și deschide panoul (nu și în serile fără lemne, cu mai puține rații decât oameni sau cu cineva sub jumătate din viață ori cu rană grea: atunci se deschide cu planul jocului); **„Împarte singur”** pune planul jocului (`TaberaNoptii.Implicit`).
- **Tastele**: Enter pentru „Dormi”; după somn, Enter sau Spațiu pentru butonul de dimineață.
- **Noaptea în trei părți** (`TaberaNoptii.Noaptea.cs`): „Seara”, „Noaptea” și „Dimineața”, spuse pe tavă, pe rând (vezi „Pe rând, la foc”, la sfârșit). Când vin lupii, ceasul se oprește la ora lor, iar butonul duce la luptă.

## Tabăra doar cu focul și sacii de dormit (19 decembrie 2026, probă)

Cerut de autor: fundalurile taberei doar cu focul în mijloc, iar personajele pe sacul lor de dormit. Unii stau cu fața spre foc, alții cu spatele. După „Dormiți” dorm în sac, în același loc. Ca probă s-au făcut doar tabăra pe câmpie și Finn; restul vine după ce le vede autorul.

**Tabăra pe câmpie** (`v2/camp_foc.png`): editarea celei vechi (Nano Banana 3, 2K), fără cort, culcușuri și bagaje.

`python Tools/img/tabara_foc.py Surse/Tabara/v2/camp_foc.png` face din ea:
- `Camp.png`;
- `CampStinsa.png`, cu focul stins (mai rece și mai întunecată, fără o generare nouă);
- `CampFlacara.png`, flăcările și pietrele luminate, desenate peste cei care stau în spatele focului.

Cele vechi sunt în `generate/Camp_cu_culcusuri.png` și `CampStinsa_cu_culcusuri.png`.

**Finn pe sac**:
- `oameni/finn_sac.png` stă pe sac cu fața spre noi și se uită în jos, la foc;
- `oameni/finn_sac_doarme.png` e o editare a ei, cu el dormind în același sac.
- `tabara_oameni.py` le taie la fel, deci se suprapun exact.
- În `sector.txt`, `sector_tabara_om=Finn|...|spate` îl pune în spatele focului.

**Locurile pe câmpie** (`k_LocDeschis`): șase în jurul focului. Unul e în spatele focului, cu flăcările peste el; ceilalți sunt la stânga, la dreapta și în spate.
- Cine are imagini cu sac doarme în locul unde stă.
- Cei cu imaginile vechi dorm pe salteaua lor, tot acolo.

**Din 24 decembrie 2026**: tabăra nouă e în `v3/README.md`. Cele de aici rămân pentru Kaia și Ember și pentru flăcările câmpului.

**Credite**: 2,25 (fundalul, Finn stând, Finn dormind).

## Foamea și odihna (făcut, 25 decembrie 2026, în tura de noapte)

Foamea pe trei nopți e aleasă de autor (23 decembrie 2026); restul e **propus de Claude**, cu cifre PROVIZORII, în `Assets/Scripts/Sat/TreburiTabara.cs`.

- **Fără rație**: prima noapte −3 viață (nu coboară sub 1) și nicio odihnă; a doua și oboseala, pe care ceaiul nu o ia; din a treia, oblojirea nu-l mai ajută. Cine mănâncă o dată o ia de la capăt (`Grupul.Membru.noptiFlamand`).
- **Cine mănâncă întâi**: cei flămânzi de aseară, apoi în ordinea grupului (`TreburiTabara.Flamanzi`). Ceaunul lui Finn lungește doar ce este: din nimic nu iese cină.
- **Odihna la foc** dă înapoi și 1 armură. **Somnul până dimineața într-un sat** reface viața, armura, rănile purtate și foamea (`Membru.DormitInSat`).
- **„Dormi”** dispare 2,2 secunde după apăsare, ca al doilea clic să nu pornească dimineața.
- **Tabăra la podul cu garnizoană** merge fără drum început: aceeași cină, aceleași treburi, aceiași lupi.
- **Iconița** „Flămând”: `Assets/Art/Interfata/Stari/Flamand.png`, din `Surse/Revizie25dec/iconite/Flamand_bronz.png`.

## Tabăra nouă, în joc (făcut, 25 decembrie 2026, în tura de noapte)

Imaginile (`v3/README.md`) sunt cele ale autorului pentru Vale și cele aprobate de el pentru ceilalți. Locurile, mărimile și felul în care adorm sunt **propuse de Claude**, PROVIZORII.

- **Oamenii**: `Assets/Scripts/Sat/TaberaNoptii.Foc.cs`. Fiecare are două imagini, una peste alta: stă și doarme; pe ploaie, perechea lor cu mantale. Cine lipsește din grup lasă locul gol.
- **Locurile**: rândurile `sector_tabara_loc=` din `Surse/Sector7/sector.txt`, în ordinea desenării. După o schimbare se reface satul (`SatBuilder.Build`).
- **Când adorm**, noaptea se închide o clipă peste tabără (1,6 secunde), iar imaginile se schimbă când e întuneric. Topite una în alta, fiecare se vedea de două ori pe salteaua lui. Dimineața face la fel ceața (`Resources/Tabara/ceata.png`).
- **Cine e de strajă** (orice treabă cu `paza` peste 0) rămâne în imaginea lui „stă”.
- **Fără foc**: fundalul cu cenușă, iar oamenii în albastru rece; pe ploaie, mai cenușii, ca noaptea de sub nori (`ton`, în `TaberaNoptii.Foc.cs`). Pe marginea lui Bram rămâne o urmă slabă de lumină caldă, pictată în imagine.
- **Pe ploaie, fără foc**: pădurea și câmpul au fiecare imaginea lor, udă, cu vatra înecată și nori joși (`Resources/Tabara/padure_stinsa_ploaie.png`, `camp_stinsa_ploaie.png`; cum s-au făcut: `v3/fundal/RETETA.md`). Apa și acoperișul mic de pe trepied sunt ca în imaginea cu focul aprins pe ploaie, fiindcă una trece în cealaltă când trimiți pe cineva după lemne. Fără ele, jocul arată fundalul uscat.
- **Imaginile pentru joc** le scrie comanda `joc` din `v3/unelte/tabara_noua.py`, în `Assets/Art/Tabara/Foc/`. Nu se copiază de mână.
- **Kaia și Ember** au doar imaginile vechi, pictate ziua; `v3/unelte/kaia_tabara.py` le dă lumina celorlalți (`Assets/Art/Tabara/Foc/kaia_foc_*.png`).
- **Micșorate neted**: oamenii noi, Kaia și iconițele treburilor au acum copii mai mici ale imaginii (mipmaps), puse de `SatBuilder`. Înainte ieșeau zimțate.
- **Butonul**: cortul la „Dormi”, bocancii la „La drum”, săbiile la „La luptă”; „Mai departe” e fără desen.
- **Povestea de la foc**: cel care o spune nu mai e și cel care ascultă.
- **Ploaia**: firele au marginile line și cad în direcția în care sunt înclinate (`TaberaNoptii.Ploaie`). Înainte erau în trepte și alunecau pieziș.
- **Pe un ecran mai lat de 16:9** imaginea se taie mai mult de sus decât de jos, ca panoul să nu acopere saltelele din față (`k_PeLat`). Orice strat cât imaginea ia același pivot, altfel stă alături de oameni.
- **Ce urmează**: panoul ales de autor, „Pe rând, la foc” (`panou_idei/A/`), cu o etichetă a treburii deasupra fiecăruia.

## „Pe rând, la foc”, în joc (făcut, 25 decembrie 2026, în tura de noapte; pasul 3_05, pachetul N1)

Înfățișarea e **aleasă de autor** din trei idei desenate: `panou_idei/A/ecran.png`, `sase.png`, `grea.png`; măsurile sunt cele din `panou_idei/A/deseneaza.py`. Cuvintele sunt **propuse de Claude**, PROVIZORII. Regulile și cifrele rămân cele de mai sus.

- **Oamenii de la foc sunt meniul** (`TaberaNoptii.Etichete.cs`): deasupra fiecăruia, o etichetă de piele cu desenul treburii lui, numele și un cuvânt despre ce aduce (`SocotealaNoptii.Vorbe.cs`), roșu când îl costă. Cel ales e în lumină, cu inelul de aur sub saltea; ceilalți, puțin mai stinși.
- **Alegi** cu un clic pe om (pe forma lui, nu pe dreptunghiul imaginii) sau pe eticheta lui, cu Tab ori cu tastele 1–6, de la stânga la dreapta. Săgețile îi schimbă treaba, Enter e „Dormi”.
- **Tava** (`TaberaNoptii.Panoul.cs`, `.Cartonase.cs`) e cea a inventarului (`Tava.cs`), puțin mai jos: cine e cel ales, cu viața de acum și de dimineață; cele cinci treburi ale lui, mari, cu ce aduc; „Noaptea, pe scurt”; „Dormi”. O treabă dată trece pe loc pe etichetă, iar după 0,6 secunde vine la rând următorul (nu cât e apăsat butonul mouse-ului: tava se face din nou, iar clicul s-ar pierde).
- **Bara de sus** se ascunde cât e deschisă tabăra; rămâne doar rucsacul. Esc deschide meniul jocului.
- **Cât apare tabăra** (0,8 secunde), tava nu ia clicuri (`Intra`): „Dormi” stă pe jumătate unde e „Oprește” pe drum, iar un clic dat chiar când se lasă seara îi culca pe toți.
- **Piesele** (`Assets/Resources/Tabara`) le scrie `Tools/img/tabara_piese.py`, din rădăcina proiectului; marginile lor sunt în `piese.txt`, pentru `InterfataBuilder`.
- **Noaptea, pe aceeași tavă** (`TaberaNoptii.Noaptea.cs`), câte o pagină, cu „Mai departe” acolo unde era „Dormi”. În stânga stă ceasul zilei, cu luna și soarele care se rotesc cât trec orele. O pagină nouă nu ia nici clicuri, nici taste în primele 0,6 secunde (`Pagina`): un al doilea clic grăbit pe „Dormi” închidea „Seara” înainte să se vadă. Cine tot apasă acolo nu trece de pagină până nu se oprește puțin (`Ferestre.Apasat`; făcut, 27 decembrie 2026; propus de Claude).
  - **„Seara”**: ce a făcut fiecare (și cine s-a odihnit, cine a pregătit mușețelul și cine a rămas de strajă), cina și câteva vorbe la foc. Ei stau încă în jurul lui. Vorbele nu sunt cele de aseară, dacă mai sunt altele potrivite cu cine e la foc (`s_Povestit`).
  - **„Noaptea”**: ceilalți s-au culcat, cine e de strajă veghează. Ceasul merge până cu patru ore înainte de zori.
  - **„Dimineața”**: fundalurile de zori (`camp_zori`, `padure_zori`, și pe ploaie, cu `_ploaie`), făcute din cele de noapte de `Tools/img/tabara_piese.py`; un cartonaș pentru fiecare, cu viața lui; „Ziua, pe scurt”; „La drum”. Drumul rămas se numără ca pe banda drumului, cu nopțile („încă 1 zi și 9 ore”), nu în ore de mers.
  - **Lupii**: ceasul se oprește la ora lor. Cu cineva de strajă, toți sunt treji; fără strajă, dorm încă. De acolo, „La luptă”. Ce contează în lupta care vine stă sus („Suntem pregătiți. +10 precizie, primele 2 runde”), iar ce rămâne pentru mâine, separat, la „Pentru mâine”.
  - Frazele sunt cele din `TreburiTabara.Treci`; aici își primesc doar locul, fața și cifra de la sfârșit. Literele sunt cât încap (de la 25 până la 14), cu fețele lângă ele, iar un cuvânt nu rămâne singur pe ultimul rând.

## Dimineața, fiecare la ale lui (în joc din 26 decembrie 2026)

Cerut de autor pe 25 decembrie 2026: câte o imagine de dimineață pentru fiecare, ca să nu mai fie aceeași ca înainte de culcare. Ce face fiecare e **propus de Claude**. Rețeta: `v3/DIMINEATA.md`.

| | dimineața | pe ploaie |
|---|---|---|
| Vale | își strânge cureaua cizmei, încă adormit | la fel, cu mantaua și gluga |
| Fratele Elian | se roagă, cu cădelnița mică în față, ca în imaginea lui de dimineață din Actul 1 | sub manta, fără cădelniță: n-ar arde |
| Finn | se întinde și cască | la fel, cu mantaua și gluga |
| Roderick | își strânge ranița, gata înaintea tuturor | la fel, cu mantaua și gluga |
| Bram | își leagă basmaua la ceafă | își trage gluga peste basma |
| Tessa (nu e încă în grup) | își împletește coada | îi leagă capătul, scos din glugă |

- **Unde sunt**: `Assets/Art/Tabara/Foc/<cine>_dimineata.png` și `<cine>_dimineata_ploaie.png`, scrise de `v3/unelte/tabara_noua.py joc`, ca și celelalte. `SatBuilder` le ia singur, unde le găsește; `sector.txt` spune doar începutul numelui.
- **Când apar** (`TaberaNoptii.Foc.cs`, `PuneDimineata`): pe pagina „Dimineața”, când ceața zorilor e cea mai deasă, imaginea de dimineață ia locul celei adormite, la toți în aceeași clipă. Și cine a stat de strajă se schimbă atunci. Nimeni nu se vede de două ori.
- **Salteaua** e aceeași, în același loc. Imaginea poate fi mai înaltă decât cea de seară; crește doar în sus.
- **Ploaia**: imaginile merg cu pământul din zori. Pe pământ ud sunt în mantale, chiar dacă noaptea a fost uscată.
- **Lumina**: sunt pictate deja în lumina zorilor, fără foc, deci se văd aproape cum sunt pictate (`k_TonZori`, `k_TonZoriPloaie`; aceleași cifre în `tabara_noua.py`).
- **Cine n-are imagine de dimineață** (Kaia și Ember) rămâne ca seara, răcit, cum era până acum la toți.
- **Finn și Vale** stau puțin mai departe unul de altul, și seara: 30 de pixeli cu totul. Dimineața, aplecat peste cizmă, Vale avea fața chiar peste sulul lui Finn.
- **Credite**: 24, câte 2 de imagine, toate de la prima încercare. Registrul: `_teste/revizie/implementare/credite_dimineata.md`.
