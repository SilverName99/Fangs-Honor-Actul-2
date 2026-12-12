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
