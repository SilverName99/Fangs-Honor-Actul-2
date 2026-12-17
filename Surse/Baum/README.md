# Satul Baum (Actul 2)

Scena `Assets/Scenes/Baum.unity`: satul ca în Actul 1, cu vederile lui (harta, zonele, locurile), vii în cele 4 momente
ale zilei (tastele 1–4). Totul se face din fișierele text de aici; imaginile (png) stau doar pe PC.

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
  aurie din Actul 1. Pădurea și Marginea satului au doar contur, care strălucește puțin și fără mouse.
- **Starea**: acoperișul casei reparat, piața fără prizonier, taverna plină și luminată 23–2.
- **Poarta liberă** (Claude): piesa Actului 1 editată cu Seedream 5.5, fără steagurile cu craniu, fără oase și fără
  craniul de bou, cu porțile deschise. Două variante de zi (s-a ales cea cu porțile deschise), apoi cea de noapte după
  ea. Ambele sunt puse exact peste piesa veche, cu `Tools/img/aliniaza.py`.
- **Noaptea** se văd imaginile de noapte ale Actului 1. Unele erau mutate cu câțiva pixeli (casa cu 7, fierăria și
  ferma cu 4), așa că `sat_imagini.py` le pune acum exact peste cele de zi. Seara, lumina 2D colorează ziua cum o
  colora Actul 1 (#ffd7bc).
- **Viața** (Claude, cu mână liberă):
  - fum din coșul casei lui Vale, al tavernei și al fierăriei (aceasta are fum mai închis, cu scântei);
  - ferestrele se aprind pe rând seara și se sting pe rând noaptea, cu forma geamurilor luate din imaginea de noapte;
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
- **Vremea** (tasta V): senin, ceață, ploaie ușoară, ploaie torențială (`vreme.txt`), ca pe drumuri: lumina mai
  cenușie, ceață care plutește peste sat, ploaie oblică și stropi pe pământ când toarnă. Se vede afară (harta,
  curtea), nu în camere și nici sub șopronul bucătăriei. Pe ploaie și ceață nu zboară păsările, nu se văd norii și nici
  razele de soare din camere, licuricii dispar, iar găinile intră. Sunetul ploii așteaptă sunetele noi.
- **Scena deschisă**: dacă autorul are `Baum.unity` deschisă (și salvată), `SatBuilder` o face din nou în locul ei.

## După ce a încercat casa (18 decembrie 2026)

- Scoasă adâncimea cu mouse-ul din curte (nu i-a plăcut autorului).
- Trecerea dintr-o vedere în alta e acum pe loc, doar cu sunetul pașilor sau al ușii. Coborârea camerei spre locul ales
  și așezarea ei au fost scoase.
- Găinile stau în curtea din fața ușilor, departe de sârma cu rufe.
- Păsările din curte zboară doar pe cer (`cer=`: masca cerului, din imaginea de zi), deci prin spatele casei și al copacilor.
- Miriam amestecă în oală stând pe dalele din fața vetrei, cu lingura în oală. Actul 1 o punea lângă masă. Focul și
  aburul se desenează acum în spatele ei, nu peste rochie.
