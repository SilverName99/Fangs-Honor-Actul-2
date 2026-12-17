# Finn: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `finn_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Finn/hot_idle.png`, 584×735), adusă la RGBA. E referința.
- `finn_idle_gen.png` (1760×2352): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:4, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same scruffy young thief, the same face, messy brown hair and stubble, the same ragged torn brown clothes, wraps and boots, the same crouched stance, the same dagger in the same hand at the same angle, the same open left hand, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole dagger inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `finn_idle.png` (1202×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Finn/finn_idle_gen.png Surse/Finn/finn_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `finn_lupta.rig.json`: 15 oase și 8 bucăți: capul, brațul cu cuțitul (cel dinspre noi, peste piept), cu mâna și cuțitul pe osul mâinii, mâna întinsă (cea din spate, desenată în spatele trunchiului), cele două picioare (care urcă sub zdrențele tunicii) și trunchiul. Completările: gâtul sub cap, pieptul sub brațul cu cuțitul, sub mână și sub lamă, umărul din spate sub trunchi, coapsele sub tunică.
- `finn_lupta_idle.txt`: animația (1,3 s, mai repede decât la ceilalți, ca la cineva gata să sară). Corpul coboară 8 px și își mută puțin greutatea în față, tălpile rămân pe loc, pieptul respiră, cuțitul și mâna întinsă se mișcă puțin.
- `finn_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 233, ca fața (de la ochi la bărbie, ~98 px pe desen) să fie cât a lui Vale în luptă (0,42 unități). Ghemuit, Finn are ~6,9 unități.

**Ce iese în Unity:** `Assets/Art/Personaje/Finn/`: `Finn.psb`, `Finn_Stat.anim`, `Finn.controller` și `Finn.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Finn/finn_lupta.rig.json _teste/finn/bucati
python Tools/rig/rig_mesh.py _teste/finn/bucati _teste/finn/finn_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/finn/bucati Assets/Art/Personaje/Finn/Finn.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Finn
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Finn.psb\", 233]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Finn.psb\", \"_teste/finn/finn_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Finn/finn_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Finn/finn_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Finn.psb\", \"$R/Finn.prefab\", \"$R/Finn.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Finn/finn_lupta.rig.json _teste/finn/editor_contururi.html`.

## Actul 2: hainele noi, mersul și statul pe loc

Cerut de autor (15 decembrie 2026): Finn arată altfel decât în Actul 1, cu haine noi: tunică de piele ruginie, peticită, cu gluga lăsată pe umeri, o curea peste piept cu trei cuțite de aruncat, centura cu o pungă și o teacă cu trei cuțite, apărători de antebraț legate în cruce, pantaloni peticiți și cizme legate. Autorul l-a pus în A-pose, din față și din spate, în `Fangs&Honor Visual Novel/Actul 2/Personaje/Finn/`; copiile de aici: `finn_apose_fata.png`, `finn_apose_spate.png`.

**Desenele**, generate cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite fiecare, 6 în total), din cele două A-pose, plus o referință de poză:
- mersul (poza de contact, din lateral, spre dreapta, cu brațele legănate; poza din `Surse/Vale/vale_mers.png`): `finn_mers_gen_1.png` (ales, cu fața refăcută mai jos, 812×1600 în `finn_mers.png`) și `finn_mers_gen_2.png`;
- statul pe loc (din trei sferturi, spre dreapta; încadrarea din `Surse/Vale/vale_odihna.png`): `finn_odihna_gen_1.png`, cu brațele lăsate și greutatea pe un picior (ales, cu fața refăcută mai jos, 575×1600 în `finn_odihna.png`: cu o mână liberă poate ține și o torță pe drum) și `finn_odihna_gen_2.png`, cu brațele încrucișate.

**Fața din Actul 1** (cerut de autor: fața din desenele noi nu era a lui Finn): capul (fața, părul mai lung și ciufulit, barba nerasă, zgârietura de pe obraz) e pus din nou pe cele două desene alese, cu Nano Banana 3 (2K, cu mască doar pe cap; 0,75 credite imaginea, 3 în total, câte două variante). Referințele, copiate din Actul 1 la cererea autorului: `finn_portret_act1.png` (`Actul 1/Personaje/Finn/Hot normal.png`) și `finn_apose_act1.png` (`Finn A pose fata.png`). Desenul de pornire a fost compus pe gri (128), iar rezultatele sunt pe gri: `finn_mers_cap_gri_1.png` (ales), `finn_mers_cap_gri_2.png`, `finn_odihna_cap_gri_1.png` (ales), `finn_odihna_cap_gri_2.png`. În afara măștii, desenul a rămas neschimbat (diferența medie e sub 1 nivel).

Capul ales e scos de pe gri (alfa după distanța de la gri, iar culoarea e refăcută ca pe un fundal cunoscut; golurile gri dintre șuvițe rămân transparente) și pus peste `finn_<mers|odihna>_gen_1.png` cu marginea măștii estompată: `finn_<mers|odihna>_gen_cap.png`. Desenul final e tăiat cu aceeași cutie ca înainte (cea a lui `gen_1`, cu marginea de 12 px), ca oasele să rămână pe loc: părul nou nu iese deasupra vechiului contur.

```bash
python Tools/img/crop_alpha.py Surse/Finn/finn_mers_gen_1.png Surse/Finn/finn_mers.png --height 1600 --margin 12 --threshold 30
python Tools/img/crop_alpha.py Surse/Finn/finn_odihna_gen_1.png Surse/Finn/finn_odihna.png --height 1600 --margin 12 --threshold 30
```

Comenzile de mai sus dau cutia; cu fața din Actul 1, aceeași cutie se aplică pe `finn_<mers|odihna>_gen_cap.png` (mers: 191, 23, 1435, 2475; stat pe loc: 373, 37, 1247, 2471), adusă la 1600 px înălțime.

**Specificațiile:** oasele și contururile le-a trasat întâi Claude, apoi autorul le-a potrivit în editor (16 decembrie 2026).
- `finn_mers.rig.json`: 18 oase, 8 bucăți: capul, cele două brațe (umăr, cot, încheietură; cel apropiat e în spate și e desenat deasupra), cele două pulpane ale tunicii (fiecare pe osul ei, atârnată de curea), cele două picioare și trunchiul. Punctele tălpilor (călcâi, talpă, vârf) sunt cele din editor.
  - **Șoldurile** stau în același punct (422, 806), în locul celor ale autorului (piciorul din față de la x 375, cel din spate de la x 469, încrucișate). Pasul se măsoară de la șoldul fiecărui picior, deci cu șoldurile încrucișate pașii ieșeau unul scurt, unul lung, ca șchiopătat: la al doilea, picioarele ar fi stat cu 188 px mai depărtate decât în desen. La x 422, cele două picioare au aceeași lungime (686 și 689 px). Mutat o vreme la x 462 (ca piciorul să se ducă mai în spate), piciorul din față ieșea cu 27 px mai scurt, iar corpul cobora ca să ajungă: genunchii se îndoiau mult (văzut de autor, 16 decembrie 2026). Genunchii și tălpile sunt ale autorului.
  - **Completările** urmează corpul, nu dreptunghiuri: pieptul de sub brațul apropiat merge până la linia spatelui (din dreptunghi, ieșea o dungă dreaptă în spatele umărului când brațul venea în față), iar fiecare coapsă de sub pulpane, până la marginea ei (din dreptunghi, ieșea o pată maro în fața coapsei). Partea de sus a coapsei din spate, ascunsă sub piciorul din față, e copiată din coapsa din față (`copy_from`, aceeași pânză, puțin mai închisă), ca la Vale: completată prin întinderea culorii, ieșea ca o pată închisă, netedă, când piciorul din spate venea în față.
- `finn_odihna.rig.json`: 17 oase, 7 bucăți: capul, cele două brațe, tunica de sub curea (pe osul ei), cele două picioare și trunchiul.
- Paginile editorului: `python Tools/rig/rig_editor.py Surse/Finn/finn_<mers|odihna>.rig.json _teste/finn_<mers|odihna>/editor_contururi.html`.

**Animațiile:**
- `finn_mers_walk.txt`: mersul, ca la Vale. Brațele își schimbă locurile la fiecare pas, pulpanele se leagănă cu coapsele de sub ele, mai puțin și puțin mai târziu, iar trunchiul și capul se clatină la fiecare pas. Trunchiul e aplecat foarte puțin în față (2,5°, din brâu), iar capul se ridică 1° înapoi (cerut de autor, 16 decembrie 2026).
  - **Picioarele** (cerut de autor, 16 decembrie 2026: „prea îndoite”; „în față mai drept, în spate mai puțin drept”): piciorul din față pune călcâiul aproape drept (11–14°; în desen e 6°), cel din spate împinge cu genunchiul îndoit 20° și apoi ridică întâi călcâiul în spatele corpului, înainte să vină în față. Înainte, genunchii erau îndoiți 40–47° tot pasul.
  - Ce le îndoia: corpul mergea pe un val fix, deci stătea jos tot pasul ca să încapă în cel mai greu moment; tălpile erau pe două linii (cea din spate, desenată cu 38 px mai sus); talpa din spate ținea corpul până târziu, prea departe în spate. Acum (opțiuni noi ale lui `WalkContact`): `path=hug` (corpul urmează cât îl lasă picioarele), `ground=same` cu `ground_back=14` (aceeași linie; laba din spate e desenată mai scurtă), `back=-10` (talpa din spate se desprinde cu 10 px mai aproape de corp; întâi 50, apoi autorul a cerut-o de două ori mai în spate, câte 20 px), `lift_peak=0.25` și `lift_fall=2` (călcâiul urcă devreme, în spate, iar laba coboară repede, ca piciorul să vină în față întins). Cu talpa din spate împinsă cu 40 px mai în spate (`back=40`) ieșea invers: piciorul din față îndoit, cel din spate întins.
  - **Fără săritură** (văzut de autor, 16 decembrie 2026: „pare că sare un pic de fiecare dată când aduce un picior în față”): în clipa în care talpa din spate s-a desprins și călcâiul din față încă n-a pus, nicio talpă nu ține corpul, iar acesta urca ~17 px dintr-odată și apoi cădea la loc. Acum trece drept, de la cât era la cât pune călcâiul: corpul coboară încet spre pas și urcă la loc la fel de încet (20 px în tot, sub 4 px pe ecran).
  - **Lin la capete** (văzut de autor, 16 decembrie 2026: „un mic smucit când duce piciorul din față în față de tot și în spate”; „nu e obligatoriu să fie drept, dar să fie smooth”): genunchiul se îndrepta dintr-odată aproape de întins (mai ales chiar înainte de împins), iar laba se oprea brusc când pleca și pornea brusc înapoi când punea. Acum (`step=smooth`, `soft=30`) laba pleacă și pune cu viteza tălpii de pe sol (după împins mai merge puțin înapoi, la sfârșit întinde puțin și se așază), iar în ultimii 30 px până la întins genunchiul se îndreaptă tot mai încet. Smucitura genunchiului (cât i se schimbă viteza de la o cheie la alta) a scăzut de la 19,8° la 3,7°. Genunchii stau îndoiți 22–24° (înainte 14–20°), talpa alunecă sub 5 px.
  - **Fără salt la împins** (cerut de autor, 16 decembrie 2026: „să nu pară că sare puțin în sus când se împinge în piciorul pe care îl are în spate”): cu talpa din spate mai departe, corpul cobora înainte de fiecare pas și urca apoi 30 px. Acum urcă și coboară cel mult 14 px într-un pas (`bob=14`).
  - **Talpa stă pe loc** (văzut de autor, 16 decembrie 2026: „un mic jerk, se dă puțin în față când ridică piciorul dus în spate; ar trebui să-și țină corpul nemișcat, ca Vale”): piciorul care se îndreaptă încet (`soft`) lăsa talpa de pe sol până la 12,6 px în urma locului ei, iar când o ridica, corpul părea că sare în față. Acum `soft=20` și corpul puțin mai jos (`straight=0.98`): talpa rămâne cel mult 3,5 px în urmă, smucitura genunchiului e 5,5°, iar genunchii stau îndoiți 23–36°.
  - **Tunica peste picioare** (văzut de autor, 16 decembrie 2026: „se vede puțin transparent când duce piciorul din față în față”): tunica era desenată sub picioare, deci coapsa din față se termina chiar la tiv; când piciorul se rotea, între tiv și coapsă se deschidea o pană goală, iar prin ea se vedea fundalul (pe lanuri, deschis la culoare). Acum trunchiul e desenat peste ambele picioare (ca în realitate, tunica peste pantaloni), iar coapsa din față continuă sub el până la șold (o completare de ~8000 px). Poza de pe loc a rămas aceeași.
  - Pasul e de 467 px (1,90 unități), deci, ca să meargă cu grupul (2,254 unități/s) fără să-i alunece talpa, bucla ține 1,68 s, ~1,2 pași pe secundă. La fiecare refacere, unealta spune cât de îndoit e genunchiul la pus, la mijloc și la împins și cât de smucit se mișcă.
- `finn_odihna_idle.txt`: statul pe loc (2,4 s). Corpul coboară doar 1,5 px: piciorul din față e desenat drept, deci la 4 px genunchiul i se îndoia ~9° la fiecare respirație, acum ~4° (cerut de autor, 16 decembrie 2026: să se flexeze mai puțin). Tălpile rămân pe loc, pieptul respiră, capul se mișcă puțin, iar brațele și tunica se clatină încet, după corp.
- `finn_drum_stari.txt`: Animator-ul de drum, cu Odihna și Mers, ca la Elian. Statul din luptă (`Finn.prefab`) e încă cel din Actul 1, în hainele vechi, așa că nu e pe drum: și în luptă, pe drum, Finn stă în Odihna (**de hotărât**: un desen de luptă în hainele din Actul 2).

**Mărimea:** PPU 246 la amândouă, ca fața (de la ochi la bărbie, ~93 px pe desen) să fie cât a lui Vale în mers (0,378 unități). Iese ~6,4 unități, cât Vale.

**Ce iese în Unity:** `Assets/Art/Personaje/Finn/`:
- `Finn_Mers.psb`, `Finn_Mers.anim`, `Finn_Odihna.psb`, `Finn_Odihna.anim`;
- `Finn_Drum.prefab`, Finn pentru drum, cu desenele `Odihna` și `Mers`, și `Finn_Drum.controller`, cu `Finn_Odihneste.anim` și `Finn_Merge.anim`. `Finn.prefab` din luptă rămâne neatins;
- scena de probă `Assets/Scenes/Test_FinnMers.unity` (`finn_mers_test.txt`): drumul prin pădure, cu Vale, Elian și Finn. Space îi oprește sau îi pornește. Tot ei trei merg și în celelalte teste de mers (cele patru drumuri, cele opt treceri și proba lui Elian).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
for n in mers odihna; do
  python Tools/rig/rig_cut.py Surse/Finn/finn_$n.rig.json _teste/finn_$n/bucati
  python Tools/rig/rig_mesh.py _teste/finn_$n/bucati _teste/finn_$n/finn_$n.rig.txt
done
python Tools/rig/rig_psb.py _teste/finn_mers/bucati Assets/Art/Personaje/Finn/Finn_Mers.psb
python Tools/rig/rig_psb.py _teste/finn_odihna/bucati Assets/Art/Personaje/Finn/Finn_Odihna.psb
U="unity command script run --project-path ."
F=Assets/Art/Personaje/Finn
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$F/Finn_Mers.psb\", 246]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$F/Finn_Mers.psb\", \"_teste/finn_mers/finn_mers.rig.txt\"]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$F/Finn_Odihna.psb\", 246]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$F/Finn_Odihna.psb\", \"_teste/finn_odihna/finn_odihna.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.WalkContact --args '["Surse/Finn/finn_mers_walk.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Finn/finn_odihna_idle.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Combined --args "[\"$F/Finn_Drum.prefab\", \"$F/Finn_Drum.controller\", [\"Odihna|$F/Finn_Odihna.psb|bazin|Odihna\", \"Mers|$F/Finn_Mers.psb|bazin|Mers\"]]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$F/Finn_Odihna.anim\", \"$F/Finn_Odihneste.anim\", \"Odihna\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$F/Finn_Mers.anim\", \"$F/Finn_Merge.anim\", \"Mers\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Finn/finn_drum_stari.txt"]'
$U --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Finn/finn_mers_test.txt"]'
```

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Cuțitul; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`finn_atac_act1.png`, `finn_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața și portretul: din `Hot normal.png` (`Tools/img/pregateste_interfata.py`).

## Torța în pumn, pe drum, noaptea

Cerut de autor (17 decembrie 2026): torța părea că plutește lângă palma deschisă. Acum Finn o ține în pumn, în ambele desene de drum: mersul (`finn_mers_pumn_gri.png`, varianta 2) și statul pe loc (`finn_odihna_pumn_gri.png`, varianta 2).

- Pumnii sunt făcuți cu Nano Banana 3 (2K, cu mască doar pe mână; câte 2 variante, 0,75 credite imaginea), din brațul din desen (bucata din `rig_cut`, pe gri), cu mânerul torței pus prin mână cum îl pune jocul: la 55% din osul mâinii, aplecat 40° în față (la 18°, cât era, mânerul trecea peste antebraț). Răspunsurile, pe gri, sunt `finn_*_pumn_gri.png`; pumnii tăiați stau în `Assets/Art/Personaje/Finn/Finn_*_Pumn.png`, cu locul lor în `finn_*_pumn.json`.
- `finn_torta.txt` pune pe prefab mâna și pumnul fiecărui desen (`TortaInMana`). Cât arde torța, mâna deschisă se ascunde, pumnul se desenează peste băț, iar torța se întoarce cu mâna; ziua, mâna rămâne deschisă.

```bash
python Tools/img/pumn_torta.py pregateste Surse/Finn/finn_mers.rig.json _teste/finn_mers/bucati <osul mâinii> _teste/pumn/finn_mers --grip 0.55 --angle -40 --length <2,4 unități în px>
python Tools/img/pumn_torta.py extrage _teste/pumn/finn_mers Surse/Finn/finn_mers_pumn_gri.png _teste/pumn/finn_mers_pumn.png --wrist <raza încheieturii>
unity command script run --project-path . --file Tools/unity/PumnBuilder.cs --entry PumnBuilder.Build --args '["Surse/Finn/finn_torta.txt"]'
```

(la fel pentru `odihna`; osul, lungimea și raza sunt în `finn_torta.txt` și în `Tools/README.md`). După `RigBuilder.Combined` pe prefab, se rulează din nou `PumnBuilder`.
