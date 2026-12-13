# Roderick: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă (varianta obișnuită, fără steag)

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `roderick_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Roderick Lightfinder/Roderick idle.png`, 601×879), adusă la RGBA. E referința.
- `roderick_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same man, the same face, hair and beard, the same dark navy quilted tunic with gold trim, the same leather belts, bracers, trousers and boots, the same long steel sword in the same hand at the same angle, the same fighting stance with the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: his whole body from the top of his head down to his boots, the whole sword with its tip inside the frame, nothing cut off, with a little empty space around him. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `roderick_idle.png` (1025×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Roderick/roderick_idle_gen.png Surse/Roderick/roderick_idle.png --height 1600 --margin 12 --threshold 8
```

**Specificațiile:**
- `roderick_lupta.rig.json`: 15 oase și 8 bucăți, trasate de Claude:
  - capul;
  - brațul cu sabia (cel din față, spre noi), cu mâna și sabia pe osul mâinii;
  - brațul întins (cel din spate, desenat în spatele trunchiului);
  - cele două picioare, care urcă sub haină;
  - trunchiul cu haina.
  - Completările acoperă ce e ascuns: gâtul sub cap, haina sub sabie și sub mână, umerii sub brațe, coapsele sub haină.
- `roderick_lupta_idle.txt`: animația (1,6 s). Corpul coboară 9 px și își mută puțin greutatea în față, tălpile rămân pe loc, pieptul respiră, capul și brațele urmează cu mică întârziere. Mâna din față, cea deschisă, urcă și coboară puțin (12 px), puțin după corp: cotul o urmează, iar palma își păstrează unghiul (`reach=`; cerut de autor, 13 decembrie 2026, în locul rotirii de la umăr și din încheietură). Conturul brațului cuprinde toată marginea de jos a mânecii, până la golul de sub ea, ca să nu rămână nimic pe loc.
- `roderick_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 226, ca fața (de la ochi la bărbie, ~95 px pe desen) să fie cât a lui Vale în luptă (0,42 unități). Roderick are ~7,1 unități, puțin mai înalt decât Vale (6,6).

**Ce iese în Unity:** `Assets/Art/Personaje/Roderick/`: `Roderick.psb`, `Roderick_Stat.anim`, `Roderick.controller` și `Roderick.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Roderick/roderick_lupta.rig.json _teste/roderick/bucati
python Tools/rig/rig_mesh.py _teste/roderick/bucati _teste/roderick/roderick_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/roderick/bucati Assets/Art/Personaje/Roderick/Roderick.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Roderick
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Roderick.psb\", 226]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Roderick.psb\", \"_teste/roderick/roderick_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Roderick/roderick_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Roderick/roderick_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Roderick.psb\", \"$R/Roderick.prefab\", \"$R/Roderick.controller\"]"
```

**Contururile și oasele** le-a trasat Claude, apoi autorul le-a mutat în editor (13 decembrie 2026). A pus din nou tot scheletul (trunchiul, șoldurile și genunchii mai sus, umerii, coatele, încheieturile) și a tras strâns capul, mâna cu sabia, sabia, brațele și picioarele. Editorul: `python Tools/rig/rig_editor.py Surse/Roderick/roderick_lupta.rig.json _teste/roderick/editor_contururi.html`; „Salvează” descarcă fișierul, care se pune în locul celui de aici.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Lovitura; **de hotărât** de autor).
- Imaginile de lovitură: pozele `Roderick atac.png` și `Roderick lovit.png` din Actul 1 (`roderick_atac_act1.png`, `roderick_lovit_act1.png`), puse pe aceeași pânză (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul aprobă cele ale lui Vale și ale lupului.
- Fața și portretul: din `Roderick Lightfinder normal.png` (`Tools/img/pregateste_interfata.py`).
