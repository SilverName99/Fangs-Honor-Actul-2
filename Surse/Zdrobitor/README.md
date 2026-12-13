# Zdrobitorul: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `zdrobitor_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Orc zdrobitor/orc_zdrobitor_idle.png`, 601×887), adusă la RGBA. E referința.
- `zdrobitor_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same massive green orc brute, the same face, tusks and spiked helmet, the same armor, belts, skull buckle and red loincloth, the same huge spiked war hammer resting across his shoulders in both hands at the same angle, the same wrapped legs and feet, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing left. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole hammer inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `zdrobitor_idle.png` (1067×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Zdrobitor/zdrobitor_idle_gen.png Surse/Zdrobitor/zdrobitor_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `zdrobitor_lupta.rig.json`: 9 oase și 4 bucăți, ca la orcul normal: capul cu coiful, trunchiul (cu brațele, ciocanul pe umăr, centura, fâșiile de piele și pânza roșie) și cele două picioare. Completările: gâtul sub cap, coapsele sub fâșii și sub pânză.
- `zdrobitor_lupta_idle.txt`: animația (2 s, încet). Corpul masiv coboară 9 px din genunchi, cizmele rămân pe loc, pieptul respiră adânc, trunchiul cu ciocanul se apleacă puțin, iar capul urmează.
- `zdrobitor_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 178: ~9 unități. **Ales de Claude**: ca orcii (după statură, cu 20% mai înalți decât oamenii), plus puțin, fiindcă e cel mai masiv dintre ei.

**Ce iese în Unity:** `Assets/Art/Personaje/Zdrobitor/`: `Zdrobitor.psb`, `Zdrobitor_Stat.anim`, `Zdrobitor.controller` și `Zdrobitor.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Zdrobitor/zdrobitor_lupta.rig.json _teste/zdrobitor/bucati
python Tools/rig/rig_mesh.py _teste/zdrobitor/bucati _teste/zdrobitor/zdrobitor_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/zdrobitor/bucati Assets/Art/Personaje/Zdrobitor/Zdrobitor.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Zdrobitor
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Zdrobitor.psb\", 178]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Zdrobitor.psb\", \"_teste/zdrobitor/zdrobitor_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Zdrobitor/zdrobitor_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Zdrobitor/zdrobitor_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Zdrobitor.psb\", \"$R/Zdrobitor.prefab\", \"$R/Zdrobitor.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Zdrobitor/zdrobitor_lupta.rig.json _teste/zdrobitor/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Ciocanul; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`zdrobitor_atac_act1.png`, `zdrobitor_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața: din `orc_zdrobitor_normal.png` (`Tools/img/pregateste_interfata.py`).
