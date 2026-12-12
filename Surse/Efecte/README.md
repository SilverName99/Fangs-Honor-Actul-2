# Efecte: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

## Torța

**Sursa:** `torta.png` (1536×2720), Seedream 5.5 (Higgsfield), 9:16, 2k, fundal transparent. Am făcut două variante, deci 3 credite, și am ales-o pe cea cu coada mai lungă și mai subțire (`generat/torta_b.png`). Cealaltă e `generat/torta_a.png`.

**Referința de stil:** sabia din joc, `Surse/Arme/sabie_fier.png`.

**Promptul:**

> A single unlit medieval wooden hand torch as a game item, standing straight up, centered, seen from the side, on a fully transparent background. A rough dark wooden shaft, slightly crooked and worn, with the top wrapped in strips of dark pitch-soaked cloth bound with twine, the cloth head a little thicker than the shaft and charred black at the very top, no fire, no flame, no smoke, no glow. Match the painting style, rendering and colours of the reference sword exactly: painterly semi-realistic hand-painted game item, soft warm light from the upper left, fine texture detail. Only the torch, nothing else, no hand, no wall bracket, no text, no frame, no shadow on the ground.

Torța e generată stinsă: flacăra o fac particulele, ca să se miște și să pâlpâie.

**Ce iese în Unity:**
- `Assets/Art/Efecte/Torta.png`, bățul, tăiat pe ce se vede și adus la 512 px înălțime;
- `Torta.prefab`: bățul, flacăra din particule, un halou și o lumină 2D care pâlpâie (componenta `Torta`, din `Assets/Scripts/Lumina/`);
- `Flacara.mat`: materialul flăcării, al haloului și al stelelor, pe care se adună lumina.

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/img/crop_alpha.py Surse/Efecte/torta.png Assets/Art/Efecte/Torta.png --height 512
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Torch
```

După `Torch`, scenele cu torțe se fac din nou (de exemplu `padure_drum.txt` cu `FundalBuilder.Build`).

## Bălțile de noroi

**Sursa:** `balti.png` (3120×1328), Seedream 5.5, 21:9, 2k, fundal transparent, cu drumul pădurii (`Surse/Fundaluri/Padure/padure_4_drum.png`) ca referință. Am făcut două variante, deci 3 credite, aprobate de autor (251 → 248). Am ales-o pe a doua, cu bălți mai variate și mai plate (`generat/balti_b.png`); cealaltă e `generat/balti_a.png`.

**Promptul:**

> Four separate muddy rain puddles for a side-scrolling 2D game, on a fully transparent background, spread apart in a single row with wide empty gaps between them. Each puddle is seen from the side at a very low angle like the dirt road in the reference, so it is a flat, wide, thin horizontal shape (about six times wider than tall), with irregular soft edges of wet brown mud. The water is murky brown-grey, slightly reflective, catching a faint pale grey sky glint along its far edge, with a few fallen autumn leaves floating in one of them. Match the painting style, colours and lighting of the reference road exactly: painterly semi-realistic hand-painted illustration. Only the puddles and their wet muddy rims: no road around them, no grass, no stones, no people, no text, no frame, no shadow, nothing else.

**Ce iese în Unity:** `Assets/Art/Efecte/Balta_1.png` … `Balta_4.png`, câte o baltă pe imagine, pe care `FundalBuilder` le pune pe drum (`balti=` în `Surse/Fundaluri/Padure/padure_vreme.txt`).

**Refacerea:**

```bash
python Tools/img/split_alpha.py Surse/Efecte/balti.png Assets/Art/Efecte/Balta --join 10
```

## Torța înfiptă în pământ

**Sursa:** `torta_pamant.png` (1536×2720), Seedream 5.5, 9:16, 2k, fundal transparent. Referințele de stil: torța de mai sus (`torta.png`) și drumul pădurii. Am făcut două variante, deci 3 credite (248 → 245), și am ales-o pe cea cu bățul mai lung (`generat/torta_pamant_b.png`); cealaltă e `generat/torta_pamant_a.png`.

**Promptul:**

> The same unlit wooden torch as in the first reference (rough dark wooden shaft, top wrapped in dark pitch-soaked cloth bound with twine, charred at the very top), stuck upright into the ground: its lower end is pushed into a small low mound of brown earth piled around it, with three or four small grey stones and a couple of fallen autumn leaves at the base. Seen from the side, centered, standing straight up, on a fully transparent background. No fire, no flame, no smoke, no glow. Match the painting style, colours and lighting of the references exactly (the torch and the forest road): painterly semi-realistic hand-painted game art, soft warm light from the upper left. Only the torch and its little mound of earth and stones, nothing else: no road around it, no grass patch, no hand, no text, no frame, no cast shadow.

**Grămăjoara mai mică:** autorul a vrut-o mult mai mică, abia vizibilă. Din imagine rămâne doar puțin pământ la baza bățului, mai șters (`mask_ellipse.py`); restul grămăjoarei și pietrele se estompează până dispar.

**Ce iese în Unity:** `Assets/Art/Efecte/Torta_Pamant.png` (768 px înălțime) și `TortaPamant.prefab`, cu baza pe sol și flacăra pe vârful bățului, desenată în spatele personajelor. `FundalBuilder` îl folosește la `ground_torch=`.

**Refacerea:**

```bash
python Tools/img/mask_ellipse.py Surse/Efecte/torta_pamant.png _teste/torte/torta_pamant_mica.png --center 695,2300 --radii 125,42 --below 2090 --feather 50 --fade 0.6 --keep 632,0,758,2290
python Tools/img/crop_alpha.py _teste/torte/torta_pamant_mica.png Assets/Art/Efecte/Torta_Pamant.png --height 768 --threshold 30
unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Torch
```
