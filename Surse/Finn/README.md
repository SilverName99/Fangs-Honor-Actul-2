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

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Cuțitul; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`finn_atac_act1.png`, `finn_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața și portretul: din `Hot normal.png` (`Tools/img/pregateste_interfata.py`).
