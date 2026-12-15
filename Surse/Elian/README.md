# Fratele Elian: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `elian_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Fratele Elian/Fratele Elian idle.png`, 601×897), adusă la RGBA. E referința.
- `elian_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same young monk, the same face, the same hood, the same patched sandy-beige robe over the blue tabard with the gold diamond emblem, the same rope belt with tassels, the same glowing light in both open hands, the same boots, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `elian_idle.png` (896×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Elian/elian_idle_gen.png Surse/Elian/elian_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `elian_lupta.rig.json`: 21 de oase și 10 bucăți: capul cu gluga, cele două mâneci largi de la cot în jos, mâinile (fiecare o bucată pe osul ei, cu contur strâns), cele două sfori cu ciucuri de la brâu, cizmele și rasa, cu brațele de sus. Picioarele au oase, dar sub rasă se văd doar cizmele. Brațul din dreapta (cel din spate) e desenat în spatele rasei. Completările: gâtul sub glugă, rasa sub mâneca dinspre noi și sub mână, mâneca din spate sub rasă, cizmele sub tivul rasei, tabardul sub sfori.
  - Partea care atârnă din fiecare mânecă are osul ei (`maneca_s`, `maneca_f`, din antebraț), iar mânecile sunt tăiate prin golul dintre ele și rasă, ca rasa să rămână pe trunchi.
  - Fiecare sfoară are două oase (`snur_a1`, `snur_a2` pentru cea scurtă; `snur_b1`, `snur_b2` pentru cea lungă), din nod. Contururile lor sunt trase după culoare (sfoara e deschisă și caldă, tabardul albastru închis, dunga aurie mai saturată).
  - Fiecare sfoară își ia cu ea și umbra de pe tabard: marginea închisă de până la 6 px din jur și, sub ciucuri, umbra aruncată, până la 14 px. Altfel umbra ar rămâne pe loc când sfoara pleacă. Ce e dincolo de sfoara propriu-zisă (`feather.core`) se estompează pe 10 px. Așa, peste dunga aurie, umbra o întunecă puțin, fără să lase un petic de tabard.
  - Sub sfori, rasa își ia partea ascunsă (`hidden_from`) din `elian_idle_fara_sfori.png`: desenul fără sfori, refăcut cu `Tools/img/umple_textura.py`, din petice de țesătură de alături. Zonele sunt în `elian_umplere.json`: dunga aurie se umple doar din dungă, rasa din rasă, iar tabardul din tabard. Brâul nu e luat ca model. Dunga e copiată întreagă, de cu 180 px mai jos, după marginea ei măsurată (e puțin curbă), cu tot cu cusătura (cerut de autor, 13 decembrie 2026: în spatele sforilor să fie curat).
- `elian_lupta_idle.txt`: animația (1,8 s). Corpul coboară 6 px din genunchi, fără să-și mute greutatea, ca rasa să nu alunece peste cizme; cizmele rămân pe loc. Pieptul respiră, capul se mișcă puțin, iar mânecile și mâinile se leagănă încet, ca și cum ar ține lumina. Partea care atârnă din mâneci și sforile se clatină după antebraț și după corp, puțin mai târziu, cu o a doua legănare mică de două ori pe buclă (cerut de autor, 13 decembrie 2026).
- `elian_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 221, ca fața (de la ochi la bărbie, ~93 px pe desen) să fie cât a lui Vale în luptă (0,42 unități). Elian are ~7,2 unități, cât Roderick.

**Ce iese în Unity:** `Assets/Art/Personaje/Elian/`: `Elian.psb`, `Elian_Stat.anim`, `Elian.controller` și `Elian.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/img/umple_textura.py Surse/Elian/elian_lupta.rig.json snur_a,snur_b Surse/Elian/elian_idle_fara_sfori.png --regions Surse/Elian/elian_umplere.json --near 0.01
python Tools/rig/rig_cut.py Surse/Elian/elian_lupta.rig.json _teste/elian/bucati
python Tools/rig/rig_mesh.py _teste/elian/bucati _teste/elian/elian_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/elian/bucati Assets/Art/Personaje/Elian/Elian.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Elian
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Elian.psb\", 221]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Elian.psb\", \"_teste/elian/elian_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Elian/elian_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Elian/elian_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Elian.psb\", \"$R/Elian.prefab\", \"$R/Elian.controller\"]"
```

**Contururile și oasele** le-a trasat Claude, apoi autorul le-a mutat în editor (13 decembrie 2026). A pus din nou tot scheletul (trunchiul, șoldurile și genunchii mai sus, umerii și coatele), a tras mâinile strâns, fără rasa din spatele lor, și a lăsat brațele de sus cu trunchiul: bucata fiecărui braț începe de la cot. Editorul: `python Tools/rig/rig_editor.py Surse/Elian/elian_lupta.rig.json _teste/elian/editor_contururi.html`; „Salvează” descarcă fișierul, care se pune în locul celui de aici.

## Mersul, cu mâinile în mâneci

Cerut de autor (15 decembrie 2026): animația de mers a lui Elian, ca a lui Vale.

**Sursa:** trei desene de mers generate cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite fiecare, 4,5 în total), cu `elian_idle.png` (imaginea 1, personajul) și `Surse/Vale/vale_mers.png` (imaginea 2, poza și încadrarea) ca referințe. Toate sunt în poza de contact, din lateral, spre dreapta: piciorul din față pune călcâiul, cel din spate împinge.
- Ales de autor: **cu mâinile în mâneci** (antebrațele încrucișate în fața burții, fiecare mână în mâneca celeilalte), ca un călugăr care merge gânditor: `elian_mers_gen.png` (1664×2496), tăiat la ce se vede și adus la 1600 px înălțime în `elian_mers.png` (906×1600).
- Celelalte două, cu brațele legănate ca la Vale: `elian_mers_varianta_brate.png` și `elian_mers_varianta_brate_2.png`.

```bash
python Tools/img/crop_alpha.py Surse/Elian/elian_mers_gen.png Surse/Elian/elian_mers.png --height 1600 --margin 12 --threshold 30
# lumina de pe marginea din spate a cizmei din spate, mai stinsă (vezi mai jos)
python Tools/img/margine_stinsa.py Surse/Elian/elian_mers.png Surse/Elian/elian_mers.png --box 45,1392,128,1522 --lat 6 --putere 0.55
```

**Specificațiile:**
- `elian_mers.rig.json`: 14 oase și 8 bucăți. **Oasele și contururile le-a potrivit autorul** în editor, pornind de la prima variantă a lui Claude. Apoi, la cererea lui, Claude a mutat șoldurile și genunchii (mai jos, la „Pasul”) și a schimbat ce ia fiecare cizmă de pe marginea ei.
  - Capul cu gluga; trunchiul cu ambele mâneci și mâinile din ele, deasupra brâului (brațele nu se mișcă singure).
  - Rasa de sub brâu e în trei bucăți, fiecare cu osul ei, atârnată de brâu: tabardul albastru (`tabard_jos`), jumătatea din spate (`rasa_spate`, după piciorul din spate) și cea din față (`rasa_fata`, după piciorul din față). Cele două jumătăți se întâlnesc în spatele tabardului, deci despărțirea nu se vede; fiecare e completată sub tabard și sub sfori.
  - Sforile au osul lor (`snur`).
  - Cizmele sunt desenate sub toată rasa, deci se vede doar ce iese de sub tiv. Sub rasă, carâmbul fiecăreia e prelungit puțin în sus (25–60 px, cât carâmbul de lat), ca să nu apară o margine tăiată când rasa se ridică. Prelungit mai mult, ieșea de sub rasă, ca un pătrat întunecat deasupra cizmei.
  - **Dunga de lângă cizmă** (văzută de autor, 15 decembrie 2026): pe marginea de sus a fiecărei cizme stăteau câteva fire deschise din franjurii tivului, iar cizma le lua cu ea când pleca de sub rasă. Acum, pe fâșia de sub tiv, pixelii închiși (`max_luma 79`) sunt ai cizmei, iar cei deschiși ai rasei (`extra`). Umbra de sub tiv, din stânga cizmei din față, sub linia tivului, nu e a nimănui (`drop`): cu cizma, mergea după ea ca o clapă; cu rasa, atârna sub tiv ca o dungă.
  - Cizma din spate avea pe marginea din spate o lumină caldă (de la soare, din spate), care se vedea ca o dungă deschisă când piciorul venea în față, pe drum. E stinsă pe desen: marginea e mai întunecată, cel mai mult chiar la contur (`Tools/img/margine_stinsa.py`).
  - Punctele tălpilor (călcâi, talpă, vârf) sunt cele din editor.
- `elian_mers_walk.txt`: mersul. Fiecare jumătate a rasei se leagănă cu piciorul care vine spre ea (`follow`, 0,12 din mișcarea coapsei, puțin mai târziu): cea din față cu piciorul din spate, când acesta iese în față, iar cea din spate cu piciorul din față, când acesta merge în spate. În poza din desen amândouă stau ca în desen. Când fiecare urma piciorul ei, cea din față se ducea în spate tocmai când piciorul din spate ieșea în față. Tabardul abia se mișcă, sforile se clatină la fiecare pas.
- **Pasul** (cerut de autor, 15 decembrie 2026: piciorul din spate să vină mai în față). Mersul măsoară cât de în față și cât de în spate ajunge fiecare talpă de la șoldul ei. În editor, șoldurile erau la 170 px unul de altul (x 419 și 589), deci piciorul din spate ajungea în față cu 170 px mai puțin decât cel din față. Din lateral, șoldurile stau unul peste altul: acum sunt amândouă la x 530, iar fiecare talpă ajunge exact unde e cea din față și cea din spate în desen. Ca să ajungă, genunchii sunt puțin îndoiți spre față (cel din față la 726,1143, cel din spate la 401,1191); sub rasă nu se văd.
- `elian_drum_stari.txt`: stările lui pe drum, „Stat” și „Mers”, pe parametrul `Viteza`, cu trecere de 0,15 s între desene (`Desene`).

**Mărimea:** PPU 246, ca fața (de la ochi la bărbie, 93 px pe desen) să fie cât a lui Vale în mers (~87 px la PPU 230, 0,38 unități). În picioare iese ~6,4 unități, cât Vale.

**Viteza:** pasul e cel din desen, 559 px (2,27 unități), mai lung decât al lui Vale, așa că, ca să înainteze cu grupul (2,254 unități/s, fără să-i alunece talpa), pășește mai rar: o buclă de 2,016 s, ~1 pas pe secundă (la Vale, 1,2).

**Ce iese în Unity:**
- `Assets/Art/Personaje/Elian/Elian_Mers.psb` și `Elian_Mers.anim`;
- `Elian_Drum.prefab`, Elian pentru drum, cu două desene: `Mers` și `Stat`. `Stat` e deocamdată statul din luptă (`Elian.prefab`, cu lumina în palme), micșorat la 0,9, ca fața să fie cât în mers. `Elian.prefab` din luptă rămâne neatins;
- `Elian_Drum.controller`, cu clipurile `Elian_Merge.anim` și `Elian_Drum_Stat.anim`;
- scena de probă `Assets/Scenes/Test_ElianMers.unity` (`elian_mers_test.txt`): drumul prin pădure, cu Vale, Elian și Vale. Space îi oprește sau îi pornește.

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Elian/elian_mers.rig.json _teste/elian_mers/bucati
python Tools/rig/rig_mesh.py _teste/elian_mers/bucati _teste/elian_mers/elian_mers.rig.txt
python Tools/rig/rig_psb.py _teste/elian_mers/bucati Assets/Art/Personaje/Elian/Elian_Mers.psb
U="unity command script run --project-path ."
E=Assets/Art/Personaje/Elian
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$E/Elian_Mers.psb\", 246]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$E/Elian_Mers.psb\", \"_teste/elian_mers/elian_mers.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.WalkContact --args '["Surse/Elian/elian_mers_walk.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Combined --args "[\"$E/Elian_Drum.prefab\", \"$E/Elian_Drum.controller\", [\"Stat|$E/Elian.prefab|bazin|Stat|0.9\", \"Mers|$E/Elian_Mers.psb|bazin|Mers\"]]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$E/Elian_Mers.anim\", \"$E/Elian_Merge.anim\", \"Mers\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$E/Elian_Stat.anim\", \"$E/Elian_Drum_Stat.anim\", \"Stat\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Elian/elian_drum_stari.txt"]'
$U --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Elian/elian_mers_test.txt"]'
```

**Contururile și oasele** se mută în editor: `python Tools/rig/rig_editor.py Surse/Elian/elian_mers.rig.json _teste/elian_mers/editor_contururi.html`. După „Salvează”, fișierul din Descărcări se pune peste `Surse/Elian/elian_mers.rig.json` și se reface tot de mai sus.

## În luptă

- Fișa și cele 4 abilități (Vindecarea, Lumina orbitoare, Scutul de lumină, Razele arzătoare, alese de autor): `Surse/luptatori.txt`. Cifrele sunt **de hotărât**.
- Fața și portretul: din `Fratele Elian normal.png` (`Tools/img/pregateste_interfata.py`).

### Imaginile autorului (13 decembrie 2026)

Autorul le-a făcut în ChatGPT; originalele stau în `Fangs&Honor Visual Novel/Actul 2/Personaje/Elian` și n-au fost atinse. Aici sunt copiate cu nume după regulă:

| Aici | Originalul |
|---|---|
| `elian_vindecarea.png` | `Vindecarea.png` |
| `elian_lumina_orbitoare.png` | `Lumina orbitoare.png` |
| `elian_scutul_de_lumina.png` | `Scutul de lumină.png` |
| `elian_razele_arzatoare.png` | `Razele arzătoare.png` |
| `elian_lovit.png` | `Lovit.png` |
| `elian_ferit.png` | `Ferit.png` |
| `elian_cazut.png` | `Cazut.png` |
| `elian_iconita_vindecarea.png` | `Iconița Vindecarea.png` |
| `elian_iconita_lumina_orbitoare.png` | `Iconița Lumina orbitoare.png` |
| `elian_iconita_scutul_de_lumina.png` | `Iconița Scutul de lumină.png` |
| `elian_iconita_razele_arzatoare.png` | `Iconița Razele arzătoare.png` |

**În joc**, ca la Vale și Roderick: `python Tools/img/curata_desen.py Surse/Elian/elian_<nume>.png Assets/Art/Lovituri/Elian_<Nume>.png --margin 4 --denoise 5` (Vindecarea, LuminaOrbitoare, ScutulDeLumina, RazeleArzatoare, Lovit, Ferit, Cazut), iar iconițele cu `pregateste_interfata.py ... iconite` (în `Assets/Art/Interfata/Abilitati/Elian_*.png`).

La **Razele arzătoare**, lumina din mâna dreaptă e desenată ca un fum de lumină. După curățare, părțile ei subțiri rămân străvezii, iar pe fundalul întunecat arată ca o bucată tăiată din lumină. Lumina din stânga o tăia marginea de sus a desenului. **Cerut de autor** (14 decembrie 2026): să nu mai pară tăiată. Imaginea din joc trece și prin `Tools/img/lumina_rotunda.py`, care pune sub fiecare mână o strălucire rotundă în culoarea luminii:

`python Tools/img/lumina_rotunda.py Assets/Art/Lovituri/Elian_RazeleArzatoare.png Assets/Art/Lovituri/Elian_RazeleArzatoare.png --margine 100,80 --lumina 0.866,0.101,0.085 --lumina 0.19,0.06,0.07 --puncte "0.151,0.045;0.864,0.108"`

Pânza crește cu 100 px sus și câte 80 px în lături (1002×1526 → 1162×1626), ca strălucirile să se stingă înainte de margine. Mărimea abilității crește la fel, de la 1,15 la 1,225, așa că figura rămâne cât era. Palmele ajung la 0,199/0,104 și 0,814/0,163.

**Mărimea**, potrivită după cap cu `Elian_Stat.png`: Vindecarea 1,03, Lumina orbitoare 1,10, Scutul 1,036, Razele 1,15, Lovit 1,04, Ferit 1,05. Căzut: înălțimea imaginii e 0,35 din el în picioare, iar lungimea ei cam cât el în picioare.

**Palmele** din care pleacă lumina, în fiecare imagine (`palme=` în `Surse/luptatori.txt`): Vindecarea 0,661/0,213 și 0,925/0,18; Lumina orbitoare 0,864/0,09; Scutul, ovalul din mână, 0,843/0,153; Razele, ambele mâini ridicate, 0,199/0,104 și 0,814/0,163 (pe imaginea lărgită; pe cea curățată erau 0,151/0,045 și 0,864/0,108).

**Efectele** se mișcă în joc și sunt alese de Claude (cu mână liberă de la autor); vezi `Surse/Efecte/lumina/README.md`:
- **Vindecarea:** lumina curge din palmă spre aliat, care se luminează cald, cu scântei care urcă și viața primită (verde). Un căzut e ridicat: o rază cade pe el și se ridică.
- **Lumina orbitoare:** o rază scurtă din palmă și un fulger alb pe fața inamicului, cu „Orbit”; apoi, pe câmp, semnul mic de orbit deasupra lui, cât își pierde tura. Poate rata (precizia lui contra eschivei).
- **Scutul de lumină:** lumina curge spre aliat, iar scutul apare în fața lui și rămâne pe câmp, pâlpâind, până oprește o lovitură. Atunci se sparge în cioburi de lumină, cu „Oprit”.
  - **Scutul e al autorului** (cerut de autor, 14 decembrie 2026), în locul celui generat (`Surse/Efecte/lumina/scut.png`). Vine din Actul 1, `Personaje/Fratele Elian/Fratele Elian scutul.png`, copiat aici ca `elian_scutul.png`; originalul n-a fost atins.
  - E desenat cu transparență. `python Tools/img/efecte_lumina.py` îl face lumină pe negru (culoarea înmulțită cu opacitatea), ca celelalte lumini ale lui Elian, în `Assets/Art/Efecte/Lumina/Scut.png`.
  - E cât personajul de înalt (cerut de autor), așezat pe mijlocul lui. E desenat cu marginea luminoasă spre dreapta, așa că se întoarce spre inamici. E puțin mai cald la culoare, dar nu portocaliu, fiindcă e auriu deja.
- **Razele arzătoare:** pe fiecare inamic de pe linia aleasă cade o rază, una după alta. Razele vin oblic, din stânga sus, mai groase cu cât e dauna mai mare, și se opresc pe inamic, cu scântei acolo unde îl ating (cerut de autor). Cad pe pieptul lui, măsurat în imaginea lui de `LovituraBuilder`; înainte, la o imagine cu loc gol deasupra capului (orcul lovit), se opreau deasupra lui (cerut de autor, 14 decembrie 2026). Una care ratează cade în spatele lui (cerut de autor): trece pe după el, desenată în spatele imaginii lui, și intră în pământ dincolo de spatele lui, unde se vede, deasupra panoului. Razele nu lasă urme pe jos (cerut de autor, 14 decembrie 2026); `SemnePeCamp.Arsura` a rămas în cod, nefolosit.

**Căzut:** imaginea autorului, culcat, pe câmp până la sfârșitul luptei, respirând ușor din cod (`SemnePeCamp`).
