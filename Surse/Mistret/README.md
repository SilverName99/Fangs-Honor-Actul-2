# Mistrețul: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `mistret_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Mistret/Mistres idle.png`, 735×597), adusă la RGBA. E referința.
- `mistret_idle_gen.png` (2352×1760): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 4:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same big wild boar, the same shaggy dark brown bristly fur, the same big curved tusks, the same head, ears and tail, the same crouched stance on all four legs, the same pose of the arms, legs and feet, the same proportions and the same view facing left. Do not change the pose, the design or the colors. Framing: the whole boar from its snout to its tail, all four hooves inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `mistret_idle.png` (1604×1300): cea regenerată, tăiată la ce se vede și adusă la 1300 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Mistret/mistret_idle_gen.png Surse/Mistret/mistret_idle.png --height 1300 --margin 12 --threshold 30
```

**Specificațiile:**
- `mistret_lupta.rig.json`: 18 oase și 7 bucăți, ca la lup: spatele (rădăcina, la șold), pieptul, gâtul, capul (cu urechile și colții), coada din 2 bucăți și 4 picioare cu câte 3 oase. Picioarele `a` și `b` sunt în față, `c` și `d` în spate; `a` și `d` sunt cele dinspre noi, desenate peste corp. Completările: corpul sub cap, sub coadă și în spatele picioarelor dinspre noi (ca să nu se vadă o fantă când se mișcă), picioarele din spate sub corp și sub cap.
- `mistret_lupta_idle.txt`: animația (1,5 s). Șoldurile coboară 7 px, spatele se rotește puțin în jurul lor, copitele rămân pe loc, pieptul respiră, capul cu colții pufnește după corp, iar coada se leagănă.
- `mistret_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 300: ~4,3 unități înălțime (cu coama de peri) și ~5,3 lungime. **Ales de Claude**: spatele, fără peri, ajunge cam la 3 unități, cam la brâul lui Vale (6,6), ca un mistreț mare; puțin mai înalt și mai masiv decât lupul.

**Ce iese în Unity:** `Assets/Art/Personaje/Mistret/`: `Mistret.psb`, `Mistret_Stat.anim`, `Mistret.controller` și `Mistret.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Mistret/mistret_lupta.rig.json _teste/mistret/bucati
python Tools/rig/rig_mesh.py _teste/mistret/bucati _teste/mistret/mistret_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/mistret/bucati Assets/Art/Personaje/Mistret/Mistret.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Mistret
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Mistret.psb\", 300]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Mistret.psb\", \"_teste/mistret/mistret_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Mistret/mistret_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Mistret/mistret_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Mistret.psb\", \"$R/Mistret.prefab\", \"$R/Mistret.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Mistret/mistret_lupta.rig.json _teste/mistret/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Colții; **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`mistret_atac_act1.png`, `mistret_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața: din poza lui de luptă din Actul 1, ca la lup (`Tools/img/pregateste_interfata.py`). Mistrețul privește spre stânga, ca toți inamicii.

## Se ferește și căzut (27 decembrie 2026)

Cerute de autor, odată cu ale lupului cenușiu. GPT Image 2.6, calitate high, 2K, fundal transparent, 2 credite fiecare (27 decembrie 2026). Referințele, pe gri, în ordine: `mistret_idle.png`, atacul și „lovit” din joc. Amândouă păstrate din prima.

- `mistret_ferit_gen.png` (2048×1360): se oprește din fugă și se trage înapoi. Pe câmp, 1,07 din el în picioare (potrivit după cap: rât, ochi, colțul mare).

> Images 1, 2 and 3 are the same big wild boar from one hand-painted story game: standing, charging, and just struck. Paint exactly this boar once more, in a NEW pose, as if by the same painter: the same shaggy red-brown bristly fur with the high ridge of bristles on the shoulders, the same long scarred snout, the same four big curved ivory tusks as in image 1, the same small angry eyes, the same ears, dark hooves and short tufted tail, the same massive build with heavy shoulders and lighter hips, the same semi-realistic painted rendering with crisp fine detail, the same warm light from the viewer's left with a darker right side.
>
> POSE, dodging a blow that comes from the left: a heavy animal, but fast. He stops dead and shies back from it, facing LEFT, seen from the side. The forequarters are drawn back and low, both front hooves are planted forward to the left and skid, the hind legs are bent deep under him on the right and take the weight, the hips lower than the shoulders. The great head is swung down and a little aside, close to the chest, out of reach, the tusks still turned to the left, the mouth shut, the eye watching the enemy at the left, the ears flat back. The bristles of the back stand up, the tail is lifted. Two or three small crumbs of earth spring up right at the front hooves, nothing more.
>
> LEGS: exactly four, each one easy to follow from the body to the hoof. The near front leg comes from the near shoulder; the far front leg is seen beyond it, a little further left and darker; the near hind leg comes from the hip, with a clear knee and hock; the far hind leg is seen beyond it, darker. All four hooves are cloven and rest on the same unseen level ground. Correct boar anatomy. One tail.
>
> FRAMING: the whole boar from the snout to the tail inside the frame, nothing cut off, a little empty space all around. Transparent background, nothing else: no ground, no shadow on the ground, no dust cloud, no blood, no text.

- `mistret_cazut_gen.png` (2048×1152): culcat pe o parte, cu picioarele spre noi. Pe câmp, 0,78. POSE și LEGS ca la lupul căzut (`Surse/Lup/README.md`), cu: *The great head lies heavy on the ground, the snout to the left, the tusks clear against it, the eye closed, the mouth a little open with the tip of the tongue out, the ears slack. The whole body is heavy and loose, a big mound of ruffled bristles, the tail limp.*

Finisarea: `python Surse/Fiare/unelte_B/ceilalti.py` scrie `mistret_ferit.png` și `mistret_cazut.png`; în joc, `Assets/Art/Lovituri/Mistret_Ferit.png` și `Mistret_Cazut.png`.
