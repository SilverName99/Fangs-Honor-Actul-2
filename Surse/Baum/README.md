# Satul Baum (Actul 2)

Scena `Assets/Scenes/Baum.unity`: satul ca în Actul 1, cu vederile lui (harta, zonele, locurile), vii în cele 4 momente
ale zilei (din panoul F2; tastele 1–4 merg doar cât e el deschis). Totul se face din fișierele text de aici; imaginile (png) stau doar pe PC.

## Sursele

- **Imaginile Actului 1**, din folderul „Fangs&Honor Visual Novel/Actul 1/Harta Satul” (cerut de autor), copiate aici cu
  nume scurte: `harta/` (harta goală zi/noapte și piesele clădirilor), `casa/` (zona casei și camerele), `miriam/`.
- **Datele Actului 1** (GitHub `SilverName99/Fangs-Honor-Visual-Novel`, doar citite): locul și mărimea pieselor
  (`data/aranjare/harta.json`), variantele lor (`data/locations.json`), estomparea de jos (`src/scena.js`), strălucirea
  la mouse (`src/stil.css`), programul personajelor (`data/npcs.json`), sunetele (`data/sunete.json`).
- **Sunetele** Actului 1 (`Actul 1/Sunet/sunete`), în `Assets/Audio/Baum/`.

## Fișierele

- `sat.txt`: scena (momentele, tema interfeței, programul, vederile, sunetele). Formatul: începutul lui
  `Tools/unity/SatBuilder.cs`.
- `harta.txt`: harta (fundalul, piesele, zonele de clic, viața). `momente.txt`: lumina celor 4 momente.
  `program.txt`: cine e unde, după oră (fișa de sub mouse).
- `harta/moara_aripi.txt`: scris de `Tools/img/moara.py`.

## Cum se face din nou

```
python Tools/img/moara.py                                   # aripile morii, din piesa ei
python Tools/img/sat_efecte.py                              # fum, lumini, păsări, nori, sătenii, căruța
python Tools/img/sat_imagini.py Surse/Baum/harta.txt Assets/Art/Baum/Harta
unity command asset refresh
unity command script run --file Tools/unity/SatBuilder.cs --entry SatBuilder.Build --args '["Surse/Baum/sat.txt"]'
```

Scena se face alături de cea deschisă în Editor și se închide după salvare, deci scena deschisă rămâne.

## Harta (făcută pe 17 decembrie 2026)

- **Ca în Actul 1**: harta goală, cu piesele puse după `harta.json` (mijlocul de jos, înălțimea din ecran), cele mai de
  jos în față, moara peste toate. Estomparea de jos e făcută direct în imagini, după rândurile de ecran pe care le
  acoperă fiecare (trei benzi, ca `backdrop-filter` din Actul 1). La mouse, piesa are marginea albă și strălucirea
  aurie din Actul 1; noaptea, pe cea făcută din imaginea ei de noapte, care e puțin mai mică. Pădurea și Marginea
  satului au doar contur, care strălucește puțin și fără mouse.
- **Starea**: acoperișul casei reparat, piața fără prizonier, taverna plină și luminată 23–2.
- **Poarta liberă** (Claude): piesa Actului 1 editată cu Seedream 5.5, fără steagurile cu craniu, fără oase și fără
  craniul de bou, cu porțile deschise. Două variante de zi (s-a ales cea cu porțile deschise), apoi cea de noapte după
  ea. Ambele sunt puse exact peste piesa veche, cu `Tools/img/aliniaza.py`.
- **Noaptea** se văd imaginile de noapte ale Actului 1. Unele erau mutate cu câțiva pixeli (casa cu 7, fierăria și
  ferma cu 4), așa că `sat_imagini.py` le pune acum exact peste cele de zi. Seara, lumina 2D colorează ziua cum o
  colora Actul 1 (#ffd7bc pe ecran; în `momente.txt` e scrisă #ffaf82, cum o cere spațiul liniar).
- **Orele luminii** (25 decembrie 2026) sunt într-un singur loc, pentru sate, hărți, drum și luptele lui:
  `Assets/Scripts/Lumina/OreleZilei.cs`. Amiaza ține până la 16, seara e întreagă la 18:30, apoi se întunecă. Imaginile
  de noapte vin la 20:45, în două secunde, peste ziua deja întunecată (`amurg=` din `momente.txt`), și pleacă la 5:15;
  înainte se topeau ore întregi una peste alta și se vedeau și soarele, și luna. În camere nu e amurg: rămâne lumina
  serii până vine noaptea, iar unde nu e imagine de noapte (sala tavernei), toată noaptea, ca în Actul 1.
- **Viața** (Claude, cu mână liberă):
  - fum din coșul casei lui Vale, al tavernei și al fierăriei (aceasta are fum mai închis, cu scântei);
  - ferestrele se aprind pe rând seara și se sting pe rând noaptea, cu forma geamurilor luate din imaginea de noapte. Niciuna nu arde după ultima ei oră (25 decembrie 2026: un felinar rămânea aprins peste imaginea deja stinsă);
  - focul fierăriei se vede puțin și ziua;
  - aripile morii se învârt (`Tools/img/moara.py`);
  - stoluri de păsări ziua, lilieci la amurg, licurici noaptea;
  - umbre de nori ziua, ceață joasă dimineața;
  - 8 săteni pe trei ulițe (generați, Seedream 5.5) și, din când în când, căruța cu cal pe drumul mare. **Scoși** la
    cererea autorului (18 decembrie 2026); `TrecatoriSat` și imaginile rămân, dacă vor fi vreodată folosite.
- **Fișa de sub mouse**: numele locului și cine e acolo acum, din programul Actului 1. Elian, Bram și Finn lipsesc
  până se hotărăște unde stau în cele două zile de rămas-bun.
- **Interfața**: plăcuța cu numele locului (stânga sus) și „Înapoi”, ceasul zi/noapte (dreapta sus, ca să nu acopere
  biserica), butoanele pentru obiecte, cartea grupului și meniu (dreapta jos; ferestrele lor vin mai târziu).
- **Sunetul**: satul ziua și noaptea, ca în Actul 1. Pașii la trecerea hartă ↔ zonă, ușa la camere.
- **Credite**: 7,5 (poarta: 3 variante, 4,5; sătenii 1,5; căruța 1,5): 1127,75 → 1120,25.

## Casa lui Vale: curtea, bucătăria, camerele (făcute pe 17 decembrie 2026)

- **Ca în Actul 1**:
  - zona casei, cu acoperișul reparat, ziua și noaptea;
  - ușile spre camera mamei și camera lui Vale și bucătăria de sub șopron, cu contururile din `casa.json`;
  - camerele, cu imaginile lor de zi și de noapte;
  - camera mamei n-are imagine de noapte: se face din zi, cu tenta Actului 1;
  - noaptea, cât doarme Miriam (23–7), camera ei e încuiată, cu replica din Actul 1.
- **Miriam, după programul ei din Actul 1** (cu desenele Actului 1, nu pe oase, decis de autor):
  - micul dejun în bucătărie (7–11);
  - coase în camera ei (11–14);
  - cina în bucătărie (18–23).
  
  Respiră încet, iar noaptea e mai întunecată, ca personajele Actului 1.
- **Viața** (Claude):
  - în curte:
    - fum din coș și ferestrele aprinse seara;
    - frunze care cad din cei trei copaci galbeni;
    - rufele de pe sârmă se mișcă în vânt (shaderul `Assets/Shaders/Vant.shader`);
    - 5 găini prin curte ziua (generate, Seedream 5.5, 1,5 credite);
    - păsări, lilieci, licurici, ceață pe drum dimineața, umbre de nori;
    - adâncime cu mouse-ul: gardul și drumul se mișcă mai mult decât casa (`paralaxa=`);
  - în bucătărie: focul din vatră (flăcări și lumina lor; noaptea imaginea Actului 1 n-are foc, iar Miriam gătește până la 23), abur din oală cât gătește, frunze și licurici afară;
  - în camera lui Vale: praful care sclipește în raza de soare, felinarul seara, luna pe geam noaptea;
  - în camera mamei: praful din raza de soare.
- **Sunetul**: satul înfundat prin pereți (puțin ziua, mult noaptea), focul din vatră în bucătărie, ca în Actul 1.
- **Credite**: 1,5 (găinile): 1120,25 → 1118,75.

## După prima încercare a autorului (18 decembrie 2026)

- **Clicul pe casă nu mergea.** Proiectul intră în Play fără să reîncarce scripturile (Enter Play Mode Options), deci
  mouse-ul de test al lui Claude rămăsese setat și îl înlocuia pe cel adevărat; tot de aceea harta pornea la ora
  ultimului test. Acum cererile testelor se uită la fiecare Play.
- **Toată imaginea, mereu**: pe un ecran mai lat decât 16:9 se vedea fără bucata de sus (biserica tăiată). Acum se
  vede toată, cu benzi întunecate pe margini când ecranul are altă formă.
- **Păsările** dau din aripi de vreo cinci ori mai rar (erau „puțin comice”) și planează mai mult.
- **Umbrele norilor** se văd acum: pete mai pline și mai tari, peste toate piesele (și peste moară).
- **Vremea** (din panoul F2; tasta V merge doar cât e el deschis): senin, ceață, ploaie ușoară, ploaie torențială (`vreme.txt`), ca pe drumuri: lumina mai
  cenușie, ceață care plutește peste sat, ploaie oblică și stropi pe pământ când toarnă. Se vede afară (harta,
  curtea), nu în camere și nici sub șopronul bucătăriei. Pe ploaie și ceață nu zboară păsările, nu se văd norii și nici
  razele de soare din camere, licuricii dispar, iar găinile intră. Sunetul ploii așteaptă sunetele noi.
  Din 25 decembrie 2026, cerul se acoperă și el: un petic de nori tăiat după copaci și acoperișuri (`cer_ploaie.png` în
  dosarul fiecărui loc cu cer, din `nori.txt`, cu `Tools/img/nori_pe_cer.py`; `cer_ploaie_noapte.png` la cele șase al
  căror tablou de noapte are alți copaci, `cer_ploaie_vz1.png` la câmpuri și la fierărie, care au alt tablou cât se
  lucrează), lumina de afară e mai rece, iar noaptea ceața și ploaia iau culoarea nopții (o spălau în gri).
- **Scena deschisă**: dacă autorul are `Baum.unity` deschisă (și salvată), `SatBuilder` o face din nou în locul ei.

## După ce a încercat casa (18 decembrie 2026)

- Scoasă adâncimea cu mouse-ul din curte (nu i-a plăcut autorului).
- Trecerea dintr-o vedere în alta e acum pe loc, doar cu sunetul pașilor sau al ușii. Coborârea camerei spre locul ales
  și așezarea ei au fost scoase.
- Găinile stau în curtea din fața ușilor, departe de sârma cu rufe.
- Păsările din curte zboară doar pe cer (`cer=`: masca cerului, din imaginea de zi), deci prin spatele casei și al copacilor.
- Miriam amestecă în oală stând pe dalele din fața vetrei, cu lingura în oală. Actul 1 o punea lângă masă. Focul și
  aburul se desenează acum în spatele ei, nu peste rochie.

## Taverna și piața (făcute pe 18 decembrie 2026)

- **Imaginile** (zona, sala, camera de sus, pivnița, piața fără prizonier) și personajele lor sunt luate de pe
  site-ul Actului 1 (`assets/locations`, `assets/sprites`, fără parolă), în `taverna/` și `piata/`.
- **Taverna, ca în Actul 1**:
  - curtea, cu scările spre camera de sus și ușa sălii (contururile din `taverna.json`);
  - noaptea e luminată și plină cât e deschisă. Actul 1 o arăta așa doar de la 23; aici de când se întunecă, ca ferestrele de pe hartă;
  - bătrânul Hagen la masa lui, cu tabla (11–22), și Agnes care servește afară (12–16).
- **Sala**:
  - goală dimineața, cu lume la prânz (12–14), după-amiaza (14–18) și plină seara (18–2). Sunt imaginile Actului 1, puse peste cea goală după oră (`varianta_fundal=`);
  - Agnes (9–12 și 16–2) și Roderick (14–18, seara 18–24) sunt după programul Actului 1. Bram ia prânzul aici, 12–14 (pus după programul dat de autor);
  - e luminată de lumânări: noaptea rămâne cum e pictată.
- **Camera de sus și pivnița**: în Actul 1 se deschideau cu misiunile lui Agnes. Aici sunt deschise, ca după ele (ales de Claude).
  - Camera de sus n-are imagine de noapte, deci se face din zi.
  - Pivnița e luminată doar de felinare, deci n-o schimbă ora (`fara_lumina=1`).
- **Viața tavernei** (Claude):
  - firma cu halba se leagănă în lanțuri (`leagana=`);
  - fum din horn și felinarele de la ușă aprinse seara;
  - frunze, păsări pe cer, lilieci, licurici, ceață, nori;
  - în sală: lumânările și felinarele pâlpâie, focul din vatră și praful din lumina ferestrei;
  - sus: praful în raza de soare, felinarul și lumânările seara;
  - în pivniță: felinarele și praful din lumina lor.
- **Piața, ca în Actul 1**: fără prizonier. Taraba negustorului se vede dimineața, la amiază și seara, iar Miriam se uită la tarabe între 14 și 18.
- **Viața pieței** (Claude):
  - copertinele tarabelor fâlfâie în vânt (`vant=`: mai încet decât rufele);
  - apa curge din țeava fântânii (`fantana=`);
  - porumbei care ciugulesc prin piață ziua (generați, Seedream 5.5, 1,5 credite);
  - frunze, păsări pe cer, lilieci, licurici, ceață, nori.
- **Sunetele, ca în Actul 1** (`data/sunete.json`), cu fișierele luate de pe site (`assets/sunete`):
  - taverna se aude înfundat de afară și de sus, clar în sală, și mai încet din pivniță;
  - cât e închisă, de afară și de sus se aude satul (2–5 noaptea, 5–9 ziua);
  - piața ziua, satul noaptea și de la 20;
  - volumul fiecărui fișier vine din `volume_sunete.json` (`file_volume=`);
  - la ușa încuiată (camera mamei, noaptea) se aude `usa_incuiata`;
  - un loc fără sunet al lui îl ia pe al zonei, iar o zonă pe al hărții;
  - același fișier nu repornește de la un loc la altul: i se potrivesc doar volumul și filtrul.
- **Credite**: 1,5 (porumbeii): 1118,75 → 1117,25.

## Editorul satului (18 decembrie 2026, cerut de autor)

Autorul așază singur personajele și trasează limitele găinilor și porumbeilor:

```
python Tools/img/sat_editor.py Surse/Baum/<vedere>.txt _teste/editor/<vedere>.html
```

Pagina (cu imaginile înăuntru, deci doar pe PC) salvează `<vedere>.aranjare.txt`, care se pune lângă specificație, în `Surse/Baum/`. Apoi `sat_imagini.py` și `SatBuilder.cs` o citesc peste specificație:
- `personaj_loc=<id>|<x>|<y>|<mărime>`: locul și mărimea fiecărui personaj;
- `gaini_zona=<x,y> ...`: conturul în care umblă găinile (sau porumbeii), care nu ies din el nici pe drum.

Primele aranjări ale autorului:
- găinile, în curtea dintre uși și fântână, deasupra gardului;
- Miriam la oală, puțin mai jos;
- Miriam la cină, la masa din stânga.

## Sunetele, toate (18 decembrie 2026)

- Toate cele 62 de sunete din `data/sunete.json` ale Actului 1 (ambianțe, efecte, muzică) sunt luate de pe site, cum le folosește jocul acum, în `Assets/Audio/Baum/ambianta`, `efecte`, `muzica`, doar pe PC.
- Față de folderul Actului 1, sunt mai noi pe site: `sat_noapte`, `padure_zi`, `campsite`, `casa`, `piata`, `poarta`, `padure_noapte`, `sat_zi` și muzica `final`.
- Fișierele care stăteau separat în folder (`moara_vant`, `poarta_zi`, `taverna_muzica`, `lupta_val` și celelalte) sunt aceleași ca pe site.
- Numele vechi, care nu mai apar în `sunete.json`, nu sunt folosite.
- Volumele fișierelor vin din `volume_sunete.json`: biserica 90%, moara 75%, câmpurile 75%, muzica tavernei 105%.

## Programul personajelor (18 decembrie 2026, dat de autor)

- `program.txt` urmează acum „Programul personajelor din Baum” (luat de autor din `data/npcs.json` al Actului 1): Miriam, Roderick, Bram, Fratele Elian, Agnes, Kaia și Ember, Finn și familia lui, Morwen, Issem, Hagen, Jarek. Excepțiile misiunilor nu sunt puse.
- Jocul n-are încă zilele săptămânii, deci merge programul zilelor de lucru: Miriam nu se roagă la biserică, iar Bram nu merge la biserică și nu lucrează dimineața devreme ca în weekend.
- O ușă poate fi încuiată din mai multe motive (`blocat=` de mai multe ori): primul rând din program care ține acum dă gândul lui Vale.
- Rămân „de hotărât” (din program): cine păzește poarta acum, cele două zile ale Kaiei, unde doarme Roderick, ce se schimbă în cele două zile de rămas-bun.

## Fierăria, biserica și poarta (făcute pe 18 decembrie 2026)

Imaginile și personajele sunt de pe site-ul Actului 1 (`Tools/img/act1_zona.py` le ia și scrie ciornele de specificații), în `fierar/`, `biserica/`, `poarta/`.

- **Fierăria**:
  - Bram bate fierul la nicovală afară, 6–12 și 14–18. Cât nu e acolo se vede nicovala goală, imaginea Actului 1 care e și cea de noapte;
  - imaginea cu Bram e pusă exact peste ea cu `aliniaza.py` (`fierar_zona_bram.png`);
  - viața: fumul forjei cu scântei, focul din forjă, scânteile ciocanului (`scantei=`, în rafale, cât lovește), felinarele și fereastra de sus seara, cât lucrează Bram înăuntru;
  - după ce se culcă Bram, la fierărie nu mai arde nicio lumină, ca în gândul lui Vale din Actul 1.
- **Magazinul**: Bram lustruiește o sabie la tejghea 18–22. Forja arde și felinarele pâlpâie toată ziua.
  - Ușa e încuiată cât doarme Bram (22–6) și cât e la tavernă (12–14), cu gândurile din Actul 1. Gândurile despre fierul luat de colector țin de poveste, deci nu sunt puse.
- **Camera lui Bram**: lumânarea și felinarele. E încuiată cât doarme el.
- **Biserica**:
  - Fratele Elian citește pe scări 14–23;
  - porumbei pe drumul din fața scărilor ziua, frunzele arțarului și ale copacului din dreapta;
  - lumânările din ușa deschisă, iar seara felinarele și vitraliul luminat dinăuntru.
- **Interiorul bisericii**:
  - dimineața, slujba Actului 1 (5–8), cu Elian care tămâie;
  - apoi Elian pe bancă (8–14), Roderick la altar (10–14) și Elian dormind pe o bancă noaptea;
  - lumânările pâlpâie de la 5 la 23 și praful plutește în raza vitraliului.
- **Poarta, după eliberare**:
  - imaginea Actului 1 editată cu Seedream 5.5: fără steagurile cu craniu, fără oase și craniul de bou, cu porțile deschise spre drum. Noaptea e făcută din ea și pusă exact peste ea;
  - prima noapte, editată din cea veche, avea alt cadru;
  - orcii au plecat, iar Groapa nu mai e;
  - viața: torțele (flăcări mici peste cele pictate, cu lumina lor), pânza mesei de taxe în vânt, ciori pe cer, lilieci, ceață, nori.
- **Sunetele, ca în Actul 1**:
  - fierăria cu ciocanul, iar cât e Bram la tavernă și după ce se culcă, doar satul. Camera lui are sunetul casei;
  - la biserică afară se aude satul, înăuntru liniștea bisericii, iar noaptea satul, înfundat;
  - la poartă, ciori și vânt rece. Sunetul serii din Actul 1 (focul orcilor și mormăielile lor) nu mai are loc.
- **Credite**: 4,5 pentru poartă (ziua, o noapte care nu se potrivea, noaptea bună): 1117,25 → 1112,75.

## Câmpurile, moara și pădurea (făcute pe 18 decembrie 2026)

Imaginile și personajele sunt de pe site-ul Actului 1 (`act1_zona.py`), în `campuri/`, `moara/`, `padure/`.

- **Câmpurile**:
  - dimineața, până la 13, se lucrează la câmp (imaginea „lucru” a Actului 1), cu Issem la plug;
  - grâul se unduiește în vânt (`decupaj=` cu `vant=`), cad frunze din copac, pe cer trec păsări, iar noaptea apar licurici pe pășune și ceață dimineața.
  - Câmpul de arat și ferma de vaci (locuri fără imagine în Actul 1, cu misiuni) nu sunt puse: n-ar duce nicăieri, iar contururile lor mari acopereau tot câmpul.
- **Moara**:
  - aripile se învârt. Seedream 5.5 a făcut imaginea fără aripi, ziua și noaptea, pusă exact peste cea veche;
  - `Tools/img/moara_zona.py` decupează aripile din imaginea Actului 1, iar `moara=` le rotește peste turn. Noaptea, aripile sunt prea aproape de cerul nopții, deci se ia conturul de zi cu culorile de noapte;
  - din 26 decembrie 2026, aripile sunt decupate după contururile din `moara/aripi_contur.txt`. Înainte duceau cu ele bucăți de stuf și de zid și aveau o gaură în butuc. Vârfurile celor două aripi de sus, tăiate de marginea picturii, sunt întregite, iar centrul în jurul căruia se învârt e chiar discul;
  - lanurile se mișcă în vânt și făina plutește în ușa deschisă. Ușa morii (fără imagine în Actul 1) nu e pusă.
- **Pădurea**:
  - praful în razele de soare, frunzele arțarilor, licurici pe potecă și ceața dintre copaci;
  - de aici se ajunge în adâncul pădurii și la tabăra Kaiei.
- **Adâncul pădurii**: poteca vânătorilor. Noaptea e făcută din zi; ferigile din față se mișcă în vânt.
- **Tabăra Kaiei**:
  - Kaia și Ember stau aici 5–10 și 14–23 și dorm aici 23–5. Între 10 și 14 sunt la vânătoare;
  - seara, cât sunt treji, arde focul: imaginea Actului 1 de la adunarea grupului, cu flăcări și lumină peste ea;
  - noaptea focul e stins. Ziua iese fum din jar.
- **Sunetele, ca în Actul 1**:
  - câmpurile și moara cu vântul lor, iar noaptea satul;
  - pădurea ziua și noaptea, cu noaptea de la 21; adâncul pădurii o ia pe a ei;
  - tabăra are mereu focul ei, peste pădurea de noapte (decis de autor în Actul 1).
- **Credite**: 3 pentru moara fără aripi (zi și noapte): 1112,75 → 1109,75.

## Marginea satului (făcută pe 18 decembrie 2026)

A doua hartă, ca în Actul 1: `marginea.txt`, cu harta, piesele și contururile din `data/aranjare/marginea.json`, în `marginea/`. Zonele sunt făcute cu `act1_zona.py`.

- **Drumul**:
  - din harta satului, conturul „Marginea satului” (jos, în stânga) duce aici;
  - drumul din dreapta („Satul”) duce înapoi.
  - În Actul 1, trecerea apărea după eliberarea lui Finn. În Actul 2 e mereu acolo.
- **Harta**:
  - casa lui Finn, coliba ierbăresei, cocioaba lui Jarek, cimitirul și gardul vechi (Ieșirea);
  - locul de antrenament, cu manechinul rămas după „Antrenamentul”. În Actul 1 era ascuns până la misiune;
  - viața: fum din hornul lui Finn și al colibei, licurici, lilieci, frunze, nori, ceață.
- **Casa lui Finn**, după vindecarea Martei:
  - afară, Lina se joacă 10–14;
  - înăuntru, Marta stă pe scaun lângă vatră 6–23, Finn face focul 6–8 și e acasă de la 13, iar Lina e acasă 6–10 și 18–23;
  - Finn e în hainele de piele din Actul 2, în poza lui din Actul 1 (făcut, 25 decembrie 2026: `casa_finn/README.md`);
  - vatra arde și praful plutește în raza ferestrei;
  - noaptea casa e încuiată, cu gândul din Actul 1.
- **Coliba ierbăresei**:
  - ierburile de sub streașină se leagănă, iar din horn iese fum;
  - noaptea Actului 1 e altă redare, cu ușa și hornul mutate cu 12–42 de pixeli. Din 26 decembrie 2026 e pusă exact peste zi (`coliba_zona_noapte_aliniata.png`, făcută cu `aliniaza.py`), deci conturul stă pe ușă, iar cele cinci mănunchiuri de ierburi se leagănă întregi;
  - înăuntru, Morwen e printre ierburi 5–23 și Lina o ajută 14–18. Arde vatra, ceaunul aburește și pâlpâie felinarul și lumânările;
  - noaptea e încuiată.
- **Cocioaba lui Jarek**:
  - felinarul de la ușă pâlpâie;
  - înăuntru e luminată doar de felinar;
  - Jarek nu apare: vine doar după ce Vale îl așteaptă pe scăunel, ceea ce ține de poveste;
  - ușa e deschisă, ca după misiunile Actului 1 (ales de Claude).
- **Cimitirul, Ieșirea, locul de antrenament**:
  - frunze, licurici, ceață, la cimitir și noaptea;
  - evenimentele și gândurile din Actul 1 (mormântul tatălui, gardul putred, manechinul) țin de poveste, deci nu sunt puse.
- **Sunetele**: în Actul 1, Marginea n-are sunete ale ei, deci se aude satul, ca acolo (un loc fără sunet îl ia pe al hărții).
- **Credite**: niciunul.

## Oamenii pe drumuri, editorul nou, ora (18 decembrie 2026, cerute de autor)

- **Sătenii care se plimbă** (`TrecatoriSat`):
  - merg doar pe drumurile pe care le desenează autorul în editor (`drum=` în `<vedere>.aranjare.txt`), în orice vedere: harta, Marginea, o zonă;
  - apar la un capăt al drumului și dispar la celălalt, deci capetele se pun la o ușă, la poartă sau la marginea imaginii;
  - sunt mai mici mai sus pe imagine, după cei doi săteni de probă pe care îi așază autorul („aproape” și „departe”);
  - pe o hartă se ascund după casele din fața lor;
  - ziua merg toți, seara jumătate, iar pe ploaie o treime, grăbiți. Noaptea pleacă acasă.
- **Cei 16 săteni noi** sunt generați cu Seedream 5.5 (două foi, 3 credite), în stilul foii vechi, văzuți din profil, cu picioarele depărtate.
  - `Tools/img/trecatori.py` îi taie și le găsește mersul: unde se despart picioarele, cât vine fiecare talpă, șoldul și banda picioarelor.
  - Shaderul `FangsHonor/Mers` închide și deschide pasul la fiecare pas, cât merg, cu corpul puțin mai sus când tălpile sunt împreună. Așa nu mai țopăie.
  - Ce țin în mâini mai departe de picioare, ca gălețile, rămâne pe loc; sulița paznicului și bastonul bătrânului se îndoaie puțin jos.
  - Sătenii vechi (`satean_*`) și căruța nu mai sunt folosiți.
- **Editorul satului** (`sat_editor.py`, rescris ca editorul de contururi al personajelor din oase), pentru fiecare vedere:
  - personajele, contururile găinilor și ale porumbeilor (mai multe, fiecare cu câte și cât de mari: `curte=`), drumurile oamenilor și cei doi săteni de probă;
  - „plimbă-i” trimite sătenii pe drumuri, ca în joc;
  - pe o hartă, piesele caselor sunt puse peste harta goală;
  - conturul vechi al găinilor (`gaini_zona=`) e citit mai departe până se salvează din nou.
- **Mai puține frunze**: 35% din cât e scris în vederi (`FrunzeMaiPutine` în `SatBuilder.cs`).
- **Personajele nu mai respiră.**
- **Ora**:
  - sub cadranul zi/noapte, pe o plăcuță, ora exactă și partea zilei (dimineața, la amiază, seara, noaptea, ca în Actul 1);
  - drumul ia timp, ca în Actul 1: 15 minute spre o zonă sau o hartă și 2 spre un loc, iar ieșirea nu ia timp;
  - în F2, la „Ora”: −1 oră, −15 min, +15 min, +1 oră.
- **Credite**: 3 (sătenii), 1109,75 → 1106,75.

## Fără lumini la geamuri (18 decembrie 2026, cerut de autor)

Seara nu se mai aprind geamurile caselor, nici pe hartă (casa lui Vale, fierăria, moara, biserica), nici în zone (casa, fierăria, casa lui Finn, coliba, vitraliul bisericii). Rămân doar cele ale tavernei. Felinarele, focurile și lumânările rămân.

## Drumurile autorului pe hartă, în față și în spate, pașii care se încrucișează (18 decembrie 2026)

- **Drumurile pe hartă** le-a desenat autorul în editor (`harta.aranjare.txt`): trei drumuri (de la poartă prin fața pieței și prin spatele casei lui Vale; de jos, prin piață, pe lângă tavernă, înapoi la poartă; de la stânga, prin fața tavernei, până în piață), găini lângă fermă și porumbei pe câmp.
- **În față sau în spate** (cerut de autor):
  - o piesă se desena după marginea de jos a imaginii ei, care e curtea, gardul sau pământul din față, mai jos decât casa. Cine trecea pe drum prin fața tavernei sau prin piață ajungea în spatele ei;
  - acum fiecare piesă are linia temeliei (`temelie=` în `harta.txt`), unde casa atinge pământul;
  - cine are tălpile sub linie merge prin fața piesei, cine le are deasupra prin spatele ei (`AdancimeHarta`), la fel pentru găinile și porumbeii de pe hartă;
  - la poartă, linia urcă în deschizătură: cine iese pe poartă se vede prin ea.
- **Pașii** (cerut de autor: picioarele să se suprapună la mijloc):
  - la sătenii cu două picioare, ele trec acum unul pe lângă altul. Fiecare picior e luat din jumătatea lui de desen și mutat până își schimbă locul, cel din față peste celălalt;
  - la cei cu fustă lungă (8 din 16), pasul doar se strânge și se deschide. Două jumătăți de fustă care se încrucișează ar arăta ciudat;
  - `trecatori.py` vede singur care cum e, după lumina dintre gambe.

## Sătenii mai mari, fără porumbei pe hartă (18 decembrie 2026, cerut de autor)

- Sătenii care se plimbă pe harta satului sunt cu 25% mai mari (`trecatori_aproape` și `trecatori_departe` în `harta.aranjare.txt`: 55 și 27,5 px).
- Zona porumbeilor de pe harta satului e scoasă.
- Găinile de pe hartă sunt la jumătate (23 px).

## Începutul Actului 2 și pregătirea de drum (decis de autor, 19 decembrie 2026)

**Începutul**: la „Joc nou” apar întâi patru cartoane pe negru, cu vorbele lui Vale: unde și când suntem (ramura `cartoane` din `dialoguri.txt`; propus de Claude; făcut, 26 decembrie 2026, în tura de noapte). Un clic trece mai departe, Esc le sare. Jocul pornește apoi în camera lui Vale, dimineața (`inceput=` în `sat.txt`), cu gândurile lui după visul cu Osaryon. De acolo trece prin sat și vorbește cu oamenii, în dialogurile ca în Actul 1 (`Surse/Dialog/README.md`, replicile în `dialoguri.txt`).
- **Fratele Elian**, la biserică, îi spune de trezire și de Cercul Luminii, din capitală. Nu spune o zi de plecare.
- **Kaia**, la locul de campare, a cercetat împrejurimile cu Ember. Îi dă lui Vale harta Sectorului 7 și îi spune de garnizoana de la pod și de sătucul cu cai. Apoi pleacă la Străjeri: ea, Ember și focul lor dispar din tabără, iar fișa locului spune că e gol.
- **Harta sectorului** e închisă până o dă Kaia: iconița ei e stinsă, iar un clic spune unde e Kaia.

**Pregătirea**: nu e o zi fixă de plecare. Fiecare zi stată în Baum se scade din ceasul convoiului (~60 de zile la început). Rațiile se fac din merinde, în inventar (`Assets/Scripts/Sat/Ratia.cs`).

De unde vin merindele (cifrele sunt PROVIZORII, propuse de Claude; făcut, 26 decembrie 2026, în tura de noapte). Măsura: o rație, adică o pâine și o ploscă, ține 3 monede sau cam o oră de muncă. La pornire, Vale are 12 monede și niciun fel de merinde.
- **munca**, fiecare o dată pe zi:
  - la Issem, pe câmp (4 ore: 6 pâini) și la vaci (2 ore: 6 căni de lapte);
  - la moară, un clic pe ușă (3 ore: 9 monede și o pâine);
- **vânătoarea**: în adâncul pădurii, un clic pe urme (5 ore: 7 bucăți de carne friptă), o dată pe zi;
- **cumpărate**:
  - de la negustor, până la 20: pâine 2 monede, apă 1, amândouă la un loc 3;
  - de la Agnes, până la 2 noaptea: tocană 3, bere 2;
- **pâinea Miriamei**: dimineața, în bucătărie, 2 pâini și o ploscă de apă, o dată pe zi. Prima dată îi spune lui Vale ce e o rație;
- **butoiul cu apă** și **pâinea de pe masă**, câte un clic: 2 ploști, respectiv 2 pâini pe zi (pâinea e aceeași cu cea a Miriamei: ori de la ea, ori de pe masă), fără timp, cu pictura lor din Actul 1; seara și noaptea, nu (autorul, 27 decembrie 2026);
- **darurile sătenilor**: Marta, 2 tocane (după ce Finn a zis că vine); Hagen, 2 beri (după harta Kaiei);
- **magazia orcilor de la poartă**: o dată, 2 bucăți de carne friptă și o bere.

Lucrurile de seară, pentru tabără (rândurile de la sfârșitul lui `Surse/Drum/grup.txt`; ce fac: `Surse/Tabara/README.md`): o măsură de miere de la Issem, 5 monede, una pe zi; după discuția cu Elian despre vis, o singură dată, o legătură de mușețel și alifia de la Bătrâna Morwen și două legături de lumânări de la el.

Câte rații cere drumul, pentru trei oameni:
- **până la pod**: 6 (două nopți; trei, dacă se pleacă după 17:45);
- **prin pod, până la Rast**, cum socotește harta drumul dintr-o bucată: 9, dacă se pleacă înainte de 13:20 sau după 19:00, altfel 12;
- **mers cu oprirea și lupta de la pod** (10 minute de rundă): trei nopți dacă se pleacă înainte de 12:18 minus cât ține lupta, mai târziu de obicei patru. A patra se hrănește din merindele palisadei (`Prada.cs`): odată podul luat, 9 rații la plecare ajung;
- **pe ocoliș**: 27 (nouă nopți); 30, dacă se pleacă între 14:00 și 19:00.

O dimineață bine gândită dă 9, o zi liniștită 12, o zi plină vreo 20, două zile vreo 34.

**Somnul**: un clic pe patul lui Vale, seara (după 18), duce la dimineața următoare, la 7. Toți se trezesc odihniți, iar convoiul are o zi mai puțin.

**Grupul** pornește doar cu Vale. Elian și Finn merg sigur (decis de autor), dar intră în grup abia la sfârșitul discuției lor (propus de Claude; făcut, 26 decembrie 2026, în tura de noapte): întâi Elian, apoi Finn, dimineața la câmp, după 13 acasă. Fără ei nu se pleacă din Baum: Vale se gândește cine lipsește și unde îl găsește. Până intră, drumul se socotește tot pentru trei (`Grupul.LaDrum`). Roderick și Bram vin doar dacă le ceri („Vino cu noi până la sătuc”), după ce sunt amândoi în grup, și se întorc la Baum de la sătuc. Kaia nu se poate lua.

Locurile noi pe care se dă clic (contururi trase de Claude; ale patului și butoiului, trase de autor în Actul 1):
- patul (`camera_vale.txt`);
- butoiul cu apă și pâinea de pe masă (`bucatarie.txt`; și a doua are conturul autorului din Actul 1);
- ușa morii (`moara.txt`);
- magazia de sub prelată, la poartă (`poarta.txt`);
- urmele de pe potecă (`padure_interior.txt`).

## Textele, după regula Actului 1 (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

Gândurile și povestirea din Baum sunt la „eu”, cumpărăturile și munca sunt replici sau fapte ale lui Vale, iar la un loc se iese cu „Pleacă”. Vale îi spune lui Elian „frate Elian” și „tu”, lui Bram și Agnesei „dumneavoastră”. Cuvintele: `glosar_actul2.md`.

## Ceața, prim-planul, numele drumurilor (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **`primplan=<x,y x,y ...>`** (0..1, câte un poligon pe rând): bucăți din fundal desenate din nou peste oameni. Poligoanele sunt cele trase de autor în Actul 1 (`data/aranjare/*.json`, „primPlan”). Le au: sala tavernei, taverna, piața, biserica, câmpurile, casa lui Finn, coliba, Magazinul, marginea și locul de campare. Pădurea și poarta nu, fiindcă acolo nu stă nimeni.
- **`contur=<loc>|<x,y x,y ...>`** la un drum (0..1): zona lui, desenată de autor în Actul 1 (`data/aranjare/*.json`); lucește puțin și se aprinde sub mouse. Se corectează aici, apoi `Tools/img/sat_imagini.py` (imaginea `contur_<loc>.png`) și `SatBuilder`. Plăcuțele cu nume (`eticheta=`) au ieșit (autorul, 27 decembrie 2026).
- **`decupaj_ascuns=<id>|<de la>|<până la>`**: decupajul lipsește între orele acelea, iar fundalul lor rămâne întreg (dimineața, secerătorii din lan).
- **`lumina=`**: mărimea poate fi și `<lățime>x<înălțime>` (luna din geamul lui Vale).
- **`ceata=`**: doar o dâră subțire la marginea de jos, de zori până pe la 10 (autorul, 27 decembrie 2026: mult mai fină): tăria 0.05–0.09, mijlocul petelor între 1040 și 1120.
- **Oamenii dintr-o cameră fără imagine de noapte** rămân la fel de luminați ca ea.
- **Issem** stă puțin mai jos decât în Actul 1 (0.755 în loc de 0.6416): pergamentul cu pasul de acum îi acoperea fața. Gardul din fața lui are un poligon `primplan=` în plus (Claude).
- După o schimbare la `primplan=` sau `decupaj_ascuns=`, rulează `sat_imagini.py`, apoi construiește satul din nou.

## Misiunile din Baum (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude, de hotărât de autor)

- **`misiuni_baum.txt`**: „Drumul”, pe capitole, și două misiuni pe lângă drum, „Cine bate la ușa bătrânei” și „O farfurie mai puțin”. Formatul e scris sus, în fișier.
- **`dialoguri_misiuni.txt`**: discuțiile celor două. Se citește înaintea lui `dialoguri.txt`, deci discuțiile lui au întâietate.
- **Condiții și efecte noi în dialoguri**: `zile=<semn>:2` (au trecut două zile), `merinde=2,1` (două mâncări și o băutură din rucsac), `incredere=<nume>:+1`, `obiect=Pansament:+2`.
- **Chipul orcului** (`orc_*.png`) e din Actul 1. Perdeaua și patul din fund nu se văd în imaginea colibei; apar doar în poveste.

## Chemarea unchiului și a lui Bram (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- După „Vino, unchiule.” și „Veniți cu noi, domnule Bram.” răspund întâi ei (ramurile `roderick_da` și `bram_da`), apoi revine meniul.
- **`jurnal=<text>`** e un efect nou, în dialoguri și în discuții: scrie un rând în jurnalul drumului. Textul nu poate avea „;”.
