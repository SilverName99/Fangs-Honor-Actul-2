# Toboșarul: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `tobosar_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Orcul la toba/orc_toba_idle.png`, 601×901), adusă la RGBA. E referința.
- `tobosar_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same fat green orc drummer, the same face, tusks and red war paint, the same leather straps, the same big war drum with the red skull emblem on his belly, the same bone drumsticks in the same hands at the same angles, the same red loincloth, wrapped legs and feet, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing left. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole drum and both drumsticks inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `tobosar_idle.png` (1007×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Tobosar/tobosar_idle_gen.png Surse/Tobosar/tobosar_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `tobosar_lupta.rig.json`: 15 oase și 8 bucăți: capul, brațul cu bățul de jos (în fața burții), cu mâna și bățul pe osul mâinii, brațul cu bățul ridicat (desenat în spatele umărului), cu mâna și bățul pe osul mâinii, cele două picioare și trunchiul (cu toba, pânzele roșii și fâșiile de piele). Completările: gâtul sub cap, burta sub brațul și bățul de jos, umărul sub trunchi, încheieturile sub pumni, coapsele sub fâșii și sub pânze.
- `tobosar_lupta_idle.txt`: animația (1,6 s). Corpul gras coboară 8 px din genunchi, tălpile goale rămân pe loc, burta respiră mult, bățul ridicat se leagănă ca înainte de bătaie, iar cel de jos se mișcă puțin pe tobă.
- `tobosar_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 188: ~8,5 unități, ca orcul normal (după statură, cu 20% mai înalt decât oamenii).

**Ce iese în Unity:** `Assets/Art/Personaje/Tobosar/`: `Tobosar.psb`, `Tobosar_Stat.anim`, `Tobosar.controller` și `Tobosar.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Tobosar/tobosar_lupta.rig.json _teste/tobosar/bucati
python Tools/rig/rig_mesh.py _teste/tobosar/bucati _teste/tobosar/tobosar_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/tobosar/bucati Assets/Art/Personaje/Tobosar/Tobosar.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Tobosar
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Tobosar.psb\", 188]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Tobosar.psb\", \"_teste/tobosar/tobosar_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Tobosar/tobosar_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Tobosar/tobosar_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Tobosar.psb\", \"$R/Tobosar.prefab\", \"$R/Tobosar.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Tobosar/tobosar_lupta.rig.json _teste/tobosar/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Bățul de tobă; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`tobosar_atac_act1.png`, `tobosar_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața: din `orc_toba_normal.png` (`Tools/img/pregateste_interfata.py`).
