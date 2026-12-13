# Orcul normal: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `orc_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Orc normal/Orc normal idle.png`, 885×1308), adusă la RGBA. E referința.
- `orc_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same green orc warrior, the same face and tusks, the same spiked leather shoulder armor, bone necklace, bracers and belts, the same skull buckle and red loincloth banner, the same big double-headed battle axe held upright at the same angle, the same wrapped legs and feet, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing left. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole axe inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `orc_idle.png` (1024×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Orc/orc_idle_gen.png Surse/Orc/orc_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `orc_lupta.rig.json`: 9 oase și 4 bucăți: capul, trunchiul (cu brațele, umărul cu țepi, centura, pânza roșie și toporul ținut drept cu amândouă mâinile) și cele două picioare. Brațele și toporul merg odată cu trunchiul, ca mâinile să nu se desprindă de coadă. Completările: gâtul sub cap, coapsele sub fâșiile de piele și sub pânza roșie (ca să nu se vadă fundalul când se îndoaie genunchii).
- `orc_lupta_idle.txt`: animația (1,8 s). Corpul greu coboară 9 px din genunchi, fără să-și mute greutatea (stă larg), tălpile goale rămân pe loc, pieptul respiră, trunchiul cu toporul se apleacă puțin, iar capul urmează.
- `orc_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 188: ~8,5 unități, cu 20% mai înalt decât oamenii (Roderick și Elian au ~7,1–7,2), cerut de autor. **Ales de Claude**: orcii au capul desenat mare (fălcile cu colți); potriviți după cap, ar fi ieșit cât oamenii, așa că sunt potriviți după statură. Fața (de la ochi la bărbie, ~115 px pe desen) are 0,61 unități.

**Ce iese în Unity:** `Assets/Art/Personaje/Orc/`: `Orc.psb`, `Orc_Stat.anim`, `Orc.controller` și `Orc.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Orc/orc_lupta.rig.json _teste/orc/bucati
python Tools/rig/rig_mesh.py _teste/orc/bucati _teste/orc/orc_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/orc/bucati Assets/Art/Personaje/Orc/Orc.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Orc
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Orc.psb\", 188]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Orc.psb\", \"_teste/orc/orc_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Orc/orc_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Orc/orc_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Orc.psb\", \"$R/Orc.prefab\", \"$R/Orc.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Orc/orc_lupta.rig.json _teste/orc/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Toporul; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`orc_atac_act1.png`, `orc_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața: din `Orc normal normal.png` (`Tools/img/pregateste_interfata.py`). Orcul privește spre stânga, ca toți inamicii.
