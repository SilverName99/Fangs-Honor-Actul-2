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
- `elian_lupta.rig.json`: 15 oase și 8 bucăți: capul cu gluga, cele două mâneci largi cu mâinile (mâna e o bucată pe osul ei), cizmele și rasa. Picioarele au oase, dar sub rasă se văd doar cizmele. Brațul din dreapta (cel din spate) e desenat în spatele rasei. Completările: gâtul sub glugă, rasa sub mâneca dinspre noi și sub mână, mâneca din spate sub rasă, cizmele sub tivul rasei.
- `elian_lupta_idle.txt`: animația (1,8 s). Corpul coboară 6 px din genunchi, fără să-și mute greutatea, ca rasa să nu alunece peste cizme; cizmele rămân pe loc. Pieptul respiră, capul se mișcă puțin, iar mânecile și mâinile se leagănă încet, ca și cum ar ține lumina.
- `elian_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 221, ca fața (de la ochi la bărbie, ~93 px pe desen) să fie cât a lui Vale în luptă (0,42 unități). Elian are ~7,2 unități, cât Roderick.

**Ce iese în Unity:** `Assets/Art/Personaje/Elian/`: `Elian.psb`, `Elian_Stat.anim`, `Elian.controller` și `Elian.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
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

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Elian/elian_lupta.rig.json _teste/elian/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Lumina (lovește un inamic oriunde ar fi); **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`elian_atac_act1.png`, `elian_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața și portretul: din `Fratele Elian normal.png` (`Tools/img/pregateste_interfata.py`). Imaginea „atacului” e `Fratele Elian heal.png` (lumina din mână), fiindcă Elian n-are o poză de atac.
