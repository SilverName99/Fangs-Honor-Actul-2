# Lupul: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Inamicii au doar statul în luptă, fără mers (decis de autor).

**Sursa:** `lup_idle.png` (717×472), copiată din Actul 1 (`Actul 1/Personaje/Lup/Lup idle.png`), la cererea autorului, adusă la RGBA. Lupul privește spre stânga.

**Specificațiile:**
- `lup_idle.rig.json`: 21 de oase și 9 bucăți.
  - Oasele: spatele (rădăcina, la șold), pieptul, gâtul, capul, cele două urechi, coada din 3 bucăți și 4 picioare cu câte 3 oase. Picioarele sunt `a` și `b` în față, `c` și `d` în spate; `a` și `d` sunt cele dinspre noi.
  - Bucățile sunt moi, pe lanțurile lor de oase, în afară de urechi.
  - Completările acoperă ce e ascuns: gâtul sub cap, vârful piciorului din față sub falcă, pieptul și șoldul sub picioarele dinspre noi, capetele picioarelor dinspre fundal sub trunchi, rădăcina cozii și marginea ei de lângă piciorul din spate.
  - Contururile și oasele le-a pus autorul în editorul de contururi (mai jos). Cele dintâi, trasate de Claude, tăiau laba din față dinspre noi și laba din spate dinspre fundal când se mișcau. Acum picioarele urcă până în umeri și șolduri, iar completările sunt potrivite după ele.
- `lup_idle.txt`: animația (1,6 s). Șoldurile coboară 3 px, iar pieptul doar ~1,5 px (spatele se rotește puțin în jurul șoldului), ca la un lup gata de salt; labele rămân pe loc. Picioarele din față se îndoaie ușor din umăr și din cot, pe oasele puse de autor: un umăr scurt, un antebraț lung și laba. Pieptul respiră, capul mârâie ușor după corp, iar urechile se mișcă puțin, pe rând. Coada se leagănă doar spre piciorul din spate și înapoi, mai mult spre vârf: dacă s-ar depărta de el, s-ar vedea golul și completarea dintre ei.
- `lup_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` (0..1) spune de unde pornește bucla, ca într-o haită fiecare lup să respire altfel.

**Mărimea:** PPU 120,5, adică ~3,6 unități înălțime și ~5,6 lungime: un lup mare, cu spatele puțin peste jumătatea înălțimii lui Vale în luptă (6,6 unități). La început era PPU 135; autorul l-a vrut cu 12% mai mare.

**Ce iese în Unity:**
- `Assets/Art/Personaje/Lup/Lup.psb`;
- `Lup_Stat.anim` și `Lup.controller`;
- `Lup.prefab`, varianta PSB-ului cu Animator și Sorting Group.

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Lup/lup_idle.rig.json _teste/lup/bucati
python Tools/rig/rig_mesh.py _teste/lup/bucati _teste/lup/lup_idle.rig.txt
python Tools/rig/rig_psb.py _teste/lup/bucati Assets/Art/Personaje/Lup/Lup.psb
U="unity command script run --project-path ."
L=Assets/Art/Personaje/Lup
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$L/Lup.psb\", 120.5]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$L/Lup.psb\", \"_teste/lup/lup_idle.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Lup/lup_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Lup/lup_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$L/Lup.psb\", \"$L/Lup.prefab\", \"$L/Lup.controller\"]"
```

**Contururile și oasele** se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Lup/lup_idle.rig.json _teste/lup/editor_contururi.html`.

## Loviturile (imagini mari, ca în DD)

Când lupul atacă sau e lovit, pe ecran apare mare o imagine cu el (decis de autor: imaginile loviturilor se generează din nou, la rezoluție mare, tăiate). Generate cu Seedream 5.5 (2K, fundal transparent, 3:2, 1,5 credite fiecare), la cererea autorului (12 decembrie 2026):

- `lup_atac_mare.png` (2496×1664): se aruncă spre stânga, cu fălcile deschise și labele din față întinse; încadrat strâns pe cap, piept și labele din față.
- `lup_lovit_mare.png` (2496×1664): se trage înapoi, cu capul dat pe spate, mârâind de durere; aceeași încadrare.

Referințele, din Actul 1 („Fangs&Honor Visual Novel/Actul 1/Personaje/Lup/”): `Lup idle.png` (imaginea 1) și `Lup atac.png` sau `Lup lovit.png` (imaginea 2).

Promptul la atac (la lovit diferă doar acțiunea):

> The same grey wolf as in image 1 and image 2: same thick grey fur with cream and tan, dark markings on the muzzle, amber eyes, same build. Action: the wolf lunges toward the left to attack, jaws wide open showing sharp fangs, both front paws stretched forward with claws out, ears pinned back, savage. The wolf faces left. Framing: tight on the head, chest and front legs, the rest of the body cut off by the right edge of the frame, the wolf fills the frame. Painterly semi-realistic illustration in exactly the style of the references, warm dramatic lighting with deep shadows. Transparent background, nothing else in the image: no ground, no effects, no blood, no text.

Acțiunea la lovit: *the wolf has just been struck and recoils backward (toward the right), head thrown back, snarling in pain with jaws open and teeth bared, ears flat, front paws lifting off the ground.*

**În joc:** tăiate la alfa, fără margine (ca tăietura să rămână pe chenar), cel mult 2048 px lățime, în `Assets/Art/Lovituri/`, apoi fișa `Lup.asset` (`Surse/lovituri.txt`, `Tools/unity/LovituraBuilder.cs`):

```bash
python Tools/img/crop_alpha.py Surse/Lup/lup_atac_mare.png Assets/Art/Lovituri/Lup_Atac.png --height 1365 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Lup/lup_lovit_mare.png Assets/Art/Lovituri/Lup_Lovit.png --height 1577 --margin 0 --threshold 30
```

**Întregi** (cerut de autor, 13 decembrie 2026, ca la Vale): tot lupul, de la bot la coadă. Seedream 5.5, 2K, fundal transparent, 1,5 credite fiecare: atacul 16:9, lovit 4:3. Referințele: imaginea tăiată de până acum și poza întreagă din Actul 1 (`Lup atac.png`, `Lup lovit.png`).

- `lup_atac_intreg.png` (2720×1536): *The same grey wolf as in image 1 and image 2: same thick grey fur with cream and tan, dark markings on the muzzle, amber eyes, same build. Action: the wolf leaps toward the left to attack, exactly like the pose in image 2, its whole body stretched in the air, jaws wide open showing sharp fangs, both front paws stretched forward with claws out, hind legs pushing off behind, tail streaming back, ears pinned back, savage. The wolf faces left. Framing: the whole wolf from the nose to the tip of the tail, all four legs and the whole tail inside the frame, nothing cut off, with a little empty space around it. Painterly semi-realistic illustration in exactly the style of image 1, warm dramatic lighting with deep shadows. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no blood, no text.*
- `lup_lovit_intreg.png` (2352×1760): *The same grey wolf as in image 1 and image 2: same thick grey fur with cream and tan, dark markings on the muzzle, amber eyes, same build. Action: the wolf has just been struck and recoils backward toward the right, exactly like the pose in image 2, rearing up on its hind legs, head thrown back, snarling in pain with jaws open and teeth bared, ears flat, front paws lifted off the ground, tail tucked. Its head and chest face left, where the blow came from. Framing: the whole wolf from the nose to the tip of the tail, all four legs and the whole tail inside the frame, nothing cut off, with a little empty space around it. Painterly semi-realistic illustration in exactly the style of image 1, warm dramatic lighting with deep shadows. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no blood, no text.*

```
python Tools/img/crop_alpha.py Surse/Lup/lup_atac_intreg.png Assets/Art/Lovituri/Lup_Atac.png --height 1145 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Lup/lup_lovit_intreg.png Assets/Art/Lovituri/Lup_Lovit.png --height 1575 --margin 0 --threshold 30
```

## Se ferește și căzut (27 decembrie 2026)

Cerute de autor: până atunci, când o lovitură îl rata, lupul se vedea ca lovit, iar căzut doar se stingea. GPT Image 2.6, calitate high, 2K, fundal transparent, 2 credite fiecare (27 decembrie 2026). Referințele, pe gri, în ordine: `lup_idle.png`, atacul și „lovit” din joc.

- `lup_ferit_gen.png` (2048×1360), păstrat din prima. Pe câmp e 0,86 din el în picioare (potrivit după cap: bot, ochi, colț).

> Images 1, 2 and 3 are the same grey wolf from one hand-painted story game: standing, leaping, and just struck. Paint exactly this wolf once more, in a NEW pose, as if by the same painter: the same thick grey fur with cream and tan, the same dark back and dark markings on the muzzle, the same amber eyes, the same size and shape of head, ears, paws and bushy tail, the same strong build, the same semi-realistic painted rendering with crisp fine fur, the same warm light from the viewer's left with a darker right side.
>
> POSE, dodging a blow that comes from the left: he ducks under it and slips back, facing LEFT, seen from the side. The whole body is low and drawn back to the right like a spring: the belly a hand above the ground, the haunches gathered under him on the right with the knees deeply bent and the hocks close to the ground, the front legs bent at the elbows with both paws planted well forward to the left, holding him back. The neck is pulled in, the head is low and turned a little aside, as if something had just passed over his ears; the ears are flat, the lips lifted off the teeth in a growl, the jaws almost closed, the eyes fixed on the enemy at the left. The bushy tail swings out behind him on the right for balance. A quick, living movement of a wild animal, not a dog lying down, not a playful bow.
>
> LEGS: exactly four, each one easy to follow from the body to the paw. The near front leg comes from the near shoulder; the far front leg is seen beyond it, a little further left and darker; the near hind leg comes from the hip, with a clear knee and hock; the far hind leg is seen beyond it, darker. All four paws rest on the same unseen level ground. Correct wolf anatomy. One tail.
>
> FRAMING: the whole wolf from the nose to the tip of the tail inside the frame, nothing cut off, a little empty space all around. Transparent background, nothing else: no ground, no shadow on the ground, no dust, no effects, no blood, no text.

- `lup_cazut_gen.png` (2048×1152), păstrat din prima: culcat pe o parte, cu labele spre noi. Pe câmp, 0,7. Începutul și LEGS/FRAMING ca mai sus; POSE:

> POSE, defeated: he lies fallen on his side on unseen level ground, seen from the side, the head to the LEFT, the tail to the RIGHT, the back away from us at the top, the belly and all four legs toward us at the bottom. The cheek rests on the ground, the eye is closed, the jaws are a little open with the tip of the tongue out, the ears are slack. The whole body is heavy and loose, the fur of the back ruffled, the tail limp on the ground. Quiet and sad, a tired animal: no blood, no wound. LEGS: exactly four: the two front legs come from the chest side by side and lie loosely toward the lower left, bent at the wrists, one a little in front of the other; the two hind legs come from the hips side by side and lie loosely toward the lower right, with clear knees and hocks, one a little in front of the other. Between the front pair and the hind pair the pale belly is seen, with no leg on it.

Finisarea: `python Surse/Fiare/unelte_B/ceilalti.py` scrie `lup_ferit.png` și `lup_cazut.png`; în joc, `Assets/Art/Lovituri/Lup_Ferit.png` și `Lup_Cazut.png`.
