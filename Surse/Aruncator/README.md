# Aruncătorul: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `aruncator_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Orc aruncator/orc_aruncator_idle.png`, 601×859), adusă la RGBA. E referința.
- `aruncator_idle_gen.png` (1760×2352): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:4, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same lean green orc, the same face, tusks and black mohawk, the same leather harness with throwing axes, the same skull buckle and red loincloth, the same throwing axe raised in one hand and the same axe held low in the other, the same wrapped legs and feet, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing left. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, both axes inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `aruncator_idle.png` (1104×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Aruncator/aruncator_idle_gen.png Surse/Aruncator/aruncator_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `aruncator_lupta.rig.json`: 15 oase și 8 bucăți: capul cu creasta, cele două brațe (amândouă desenate în spatele umerilor de piele), fiecare cu mâna și toporul pe osul mâinii, cele două picioare și trunchiul (cu centura de topoare, fâșiile de piele și pânza roșie). Completările: gâtul sub cap, umerii sub umerarele de piele, încheieturile sub pumni, coapsele sub fâșii și sub pânză.
- `aruncator_lupta_idle.txt`: animația (1,5 s). Corpul coboară 8 px și își mută puțin greutatea în față, tălpile rămân pe loc, pieptul respiră, toporul ridicat se leagănă ca înainte de aruncare, iar cel de jos se mișcă puțin.
- `aruncator_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 188: ~8,5 unități, ca orcul normal (după statură, cu 20% mai înalt decât oamenii).

**Ce iese în Unity:** `Assets/Art/Personaje/Aruncator/`: `Aruncator.psb`, `Aruncator_Stat.anim`, `Aruncator.controller` și `Aruncator.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Aruncator/aruncator_lupta.rig.json _teste/aruncator/bucati
python Tools/rig/rig_mesh.py _teste/aruncator/bucati _teste/aruncator/aruncator_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/aruncator/bucati Assets/Art/Personaje/Aruncator/Aruncator.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Aruncator
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Aruncator.psb\", 188]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Aruncator.psb\", \"_teste/aruncator/aruncator_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Aruncator/aruncator_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Aruncator/aruncator_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Aruncator.psb\", \"$R/Aruncator.prefab\", \"$R/Aruncator.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Aruncator/aruncator_lupta.rig.json _teste/aruncator/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Toporul aruncat (lovește pe oricine din grup); **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`aruncator_atac_act1.png`, `aruncator_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața: din `orc_aruncator_normal.png` (`Tools/img/pregateste_interfata.py`).
