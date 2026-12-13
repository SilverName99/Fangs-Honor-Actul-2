# Kaia: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă (pe jos, varianta din Groapă)

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `kaia_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Kaia & Ember/Pe jos/vanatoare_pejos_idle.png`, 601×849), adusă la RGBA. E referința.
- `kaia_idle_gen.png` (1760×2352): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:4, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same hooded woman with the same face mask, the same brown hooded cloak, belts, bracers, trousers and boots, the same ring-shaped bladed glaive in her right hand at the same angle, the same left hand stretched forward, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole glaive inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `kaia_idle.png` (1189×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Kaia/kaia_idle_gen.png Surse/Kaia/kaia_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `kaia_lupta.rig.json`: 12 oase și 5 bucăți: capul cu gluga și masca, brațul întins spre inamic (cel din spate, desenat în spatele pelerinei), cele două picioare și trunchiul cu haina, cu brațul dinspre noi și glaiva. Glaiva e un inel prin care se vede haina, așa că rămâne pe trunchi, odată cu brațul care o ține. Completările: gâtul sub glugă, umărul brațului întins sub pelerină, coapsele sub haină.
- `kaia_lupta_idle.txt`: animația (1,5 s). Corpul coboară 9 px și își mută puțin greutatea în față (stă larg, gata de salt), tălpile rămân pe loc, pieptul respiră, capul se mișcă puțin, iar mâna întinsă se leagănă.
- `kaia_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 232: Kaia are ~6,9 unități. **Ales de Claude**: are capul desenat mic (cu glugă și mască); potrivită după cap (de la ochi la bărbie, ~77 px pe desen), ar fi ieșit cu o treime mai înaltă decât Vale, așa că e potrivită după statură, cam cât Vale.

**Ce iese în Unity:** `Assets/Art/Personaje/Kaia/`: `Kaia.psb`, `Kaia_Stat.anim`, `Kaia.controller` și `Kaia.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Kaia/kaia_lupta.rig.json _teste/kaia/bucati
python Tools/rig/rig_mesh.py _teste/kaia/bucati _teste/kaia/kaia_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/kaia/bucati Assets/Art/Personaje/Kaia/Kaia.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Kaia
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Kaia.psb\", 232]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Kaia.psb\", \"_teste/kaia/kaia_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Kaia/kaia_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Kaia/kaia_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Kaia.psb\", \"$R/Kaia.prefab\", \"$R/Kaia.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Kaia/kaia_lupta.rig.json _teste/kaia/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Glaiva (o aruncă spre un inamic, oriunde ar fi); **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`kaia_atac_act1.png`, `kaia_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața și portretul: din `Kaia normala.png` (`Tools/img/pregateste_interfata.py`), aceleași ca la Kaia & Ember. Kaia pe jos și Kaia & Ember sunt aceeași persoană: în grup intră doar una.
