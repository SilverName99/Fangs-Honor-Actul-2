# Bram: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `bram_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Bram Emberforge/Bram idle.png`, 589×792), adusă la RGBA. E referința.
- `bram_idle_gen.png` (1760×2352): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:4, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same stocky bearded blacksmith, the same face and bandana, the same rolled-up shirt, leather apron with tools and trousers, the same boots, the same big axe held across his body in both hands at the same angle, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole axe inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `bram_idle.png` (1174×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Bram/bram_idle_gen.png Surse/Bram/bram_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `bram_lupta.rig.json`: 14 oase și 10 bucăți: capul (cu basmaua, barba și coada din barbă), capetele basmalei de la ceafă, toporul (fierul, coada, capătul și inelul cârpei), cele două mâini, antebrațul de sus, cârpa, trunchiul (cu brațele de sus și șorțul) și cele două picioare, care urcă sub șorț. Completările: gâtul sub barbă, coapsele sub șorț, părul sub capetele basmalei, mâneca de sus sub coadă și sub pumn, corpul sub antebrațul de sus.
  - **Toporul și brațele** (cerut de autor, 13 decembrie 2026): toporul are osul lui (`topor`), cu pivotul în mâna de jos. Mâna de jos e pe el, iar pumnul de sus e pe `mana_f`, copilul lui, deci amândouă rămân pe coadă. Palmele sunt desenate peste coadă, ca degetele s-o cuprindă. Antebrațul de sus (`brat_f`) urmează pumnul cu atât mai puțin cu cât e mai departe de încheietură (`blends`, pe 150 px). Brațul de sus e îndoit spre noi, așa că o încheietură prinsă prin IK ar fi făcut cotul să sară.
  - Sub topor, mâna de jos și cârpă, șorțul își ia partea ascunsă din `bram_idle_fara_topor.png`, dar numai unde e corpul în spate (`hidden_from.polygon`), nu sub fierul din aer.
  - Cârpa (cerut de autor, 13 decembrie 2026: mai multă mișcare la fiecare) are două oase din inelul de la coada toporului (`carpa1`, `carpa2`, pe topor). E tăiată după luminozitate, fiindcă e mult mai deschisă decât șorțul, și își ia cu ea marginea de 4 px, estompată (`feather`).
  - Desenul fără topor, mână și cârpă e refăcut cu `Tools/img/umple_textura.py`: din petice de șorț și cămașă, fără brațe, barbă, uneltele din buzunar și sforile cârpei (`bram_umplere.json`), cu fierul lăsat neumplut și lumina potrivită cu a pânzei din jur (`--light 8`).
  - Capetele basmalei sunt o bucată pe osul lor (`basma`), din nodul de la ceafă.
- `bram_lupta_idle.txt`: animația (1,8 s). Corpul greu coboară 6 px și își mută greutatea 10 px în față, pe piciorul din față: piciorul din spate (dreptul lui) e aproape întins, deci o coborâre dreaptă i-ar îndoi genunchiul mult (13°); așa se îndoaie ~7° (cerut de autor). Cizmele rămân pe loc, pieptul respiră, trunchiul (cu toporul) se apleacă puțin, iar capul cu barba urmează cu mică întârziere. Toporul se rotește 1,5° în jurul mâinii de jos, deci fierul urcă și coboară, puțin după corp. Cârpa se leagănă după topor, iar capetele basmalei după cap, puțin mai târziu, cu o a doua legănare mică de două ori pe buclă.
- `bram_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 238, ca fața (de la ochi la bărbie, ~100 px pe desen, bărbia sub barbă) să fie cât a lui Vale în luptă (0,42 unități). Bram are ~6,7 unități: mai scund și mai lat decât Roderick.

**Ce iese în Unity:** `Assets/Art/Personaje/Bram/`: `Bram.psb`, `Bram_Stat.anim`, `Bram.controller` și `Bram.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/img/umple_textura.py Surse/Bram/bram_lupta.rig.json carpa,topor,mana_s Surse/Bram/bram_idle_fara_topor.png --regions Surse/Bram/bram_umplere.json --near 0.002 --light 8
python Tools/rig/rig_cut.py Surse/Bram/bram_lupta.rig.json _teste/bram/bucati
python Tools/rig/rig_mesh.py _teste/bram/bucati _teste/bram/bram_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/bram/bucati Assets/Art/Personaje/Bram/Bram.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Bram
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Bram.psb\", 238]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Bram.psb\", \"_teste/bram/bram_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Bram/bram_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Bram/bram_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Bram.psb\", \"$R/Bram.prefab\", \"$R/Bram.controller\"]"
```

**Contururile și oasele** le-a trasat Claude, iar autorul le-a mutat apoi în editor (13 decembrie 2026): a pus din nou scheletul și contururile capului, basmalei, cârpei și picioarelor. Toporul, mâinile și antebrațul de sus le-a adăugat Claude după aceea, iar autorul le-a tras apoi strâns în editor: mâinile, pumnul de sus, coada, capătul și inelul, plus osul toporului și încheietura de sus. Ca sforile cârpei și vârful ei să nu se estompeze, miezul cârpei (`feather.core`) le cuprinde și pe ele. Mâneca e completată și sub partea de sus a pumnului, până unde e mânecă în spate, nu aer. Sub tivul șorțului și sub cizme, desenul avea un abur alb aproape transparent, care în joc se vedea ca o pată alb-gri (văzut de autor); `haze_clean` îl scoate la tăiere. Coapsa din spate e completată sub șorț doar până la vreo 50 px de marginea lui din stânga (lângă tiv urmează colțul șorțului), fiindcă la îndoirea genunchiului coapsa se mută până la ~30 px și ieșea pe lângă șorț (văzut de autor). Editorul: `python Tools/rig/rig_editor.py Surse/Bram/bram_lupta.rig.json _teste/bram/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Lovitura cu toporul; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`bram_atac_act1.png`, `bram_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața și portretul: din `Bram Emberforge normal.png` (`Tools/img/pregateste_interfata.py`).
