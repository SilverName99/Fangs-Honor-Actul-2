# Iconițe noi (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar fișierul acesta și `../pregateste.py`.

Cerute de planul turei: pasul 04 (starea „Prins în somn”) și pasul 06 („Flămând”). Planul le-a cerut „cerneală pe pergament”, ca iconițele tale de abilități și ca ale taberei. Am făcut fiecare în **două feluri**, fiindcă jocul are azi două familii de iconițe de stare: pe pergament (abilitățile, tabăra) și în relief de bronz (picăturile de sânge și otravă, stelele amețelii, luna de la „Obosit”).

| Fișier | Ce e | Cum e făcut | Credite |
|---|---|---|---|
| `PrinsInSomn.png` (512×512) | cel care doarme pe culcuș, cu lupul deasupra lui și luna; **pe pergament** (cel cerut de plan) | Nano Banana 3, 1K | 0,5 |
| `PrinsInSomn_bronz.png` (499×512) | ochi închis, cu gene, sub o lună; **relief de bronz**, pe fundal transparent | GPT Image 2.6, 1K, high | 1,25 |
| `Flamand.png` (512×512) | blidul gol, cu lingura și câteva firimituri; **pe pergament** (cel cerut de plan) | Nano Banana 3, 1K | 0,5 |
| `Flamand_bronz.png` (512×500) | blidul gol cu lingura; **pictat ca „Rații”**, pe fundal transparent | GPT Image 2.6, 1K, high | 1,25 |

Toate patru au ieșit din prima. Le-am privit lângă `Tabara/Odihna.png`, `Abilitati/Roderick_Strigat.png`, `Stari/Ametit.png`, `Stari/Sangerare.png`, `Iconite/Obosit.png` și `Iconite/Ratii.png`, mari și la 30 px (cât pătrățelele de stare din luptă): cele pe pergament se confundă cu ale tale, cele de bronz cu picăturile și cu luna.

**Care unde:** deasupra barei de viață stau azi și pătrățele de pergament, și picături de bronz. Pe fețele de sus, lângă luna de la „Obosit”, se potrivește mai bine `Flamand_bronz.png`. Alege tu; până atunci pasul ia varianta pe pergament, cum a cerut planul.

## Rețetele

Sursele generate, neatinse: `generate/`. Din ele, `python Surse/Revizie25dec/pregateste.py iconite` face fișierele de mai sus: curăță marginea aproape nevăzută, taie la ce se vede și aduce la 512 px (ca `Tools/img/iconite_tabara.py`; la cele de bronz și aburul alb, ca `Tools/img/clean_haze.py`).

**Pe pergament** (ca iconițele taberei: Nano Banana 3, 1K, fundal transparent, 1:1). Referințe: `Assets/Art/Interfata/Tabara/Odihna.png`, `Tabara/LaCeaun.png`, `Abilitati/Roderick_Strigat.png`, `Abilitati/Elian_Vindecarea.png`. Promptul, cu subiectul schimbat:

> Game icon in exactly the same style as the four reference icons: a hand-drawn dark sepia ink woodcut engraving with fine hatching, printed on a square piece of aged golden-tan parchment with torn, darkened, uneven edges; warm monochrome brown ink only, no other colours. Subject, large, bold and centred: … Simple strong shapes that still read when the icon is very small. No text, no letters, no frame lines. The parchment square fills the picture; outside its torn edges the background is transparent.

- „Prins în somn”: *a traveller asleep on the ground under a blanket, his head resting on a pack, in the lower half; right above him, very close, the big head of a snarling wolf with bared teeth coming out of the dark; a small crescent moon in the top corner.*
- „Flămând”: *an empty wooden bowl tilted towards the viewer so that its bare inside shows, a wooden spoon lying across it, and two or three small bread crumbs beside it on the ground; the picture of hunger.*

**În relief de bronz** (rețeta din `Surse/Interfata/README.md`: GPT Image 2.6, 1K, high, fundal transparent, 1:1).

- „Prins în somn”, cu `Stari/Ametit.png`, `Sangerare.png` și `Otrava.png` ca referințe:
  > Game UI icon in exactly the same style as the reference icons: hand-painted carved bronze and copper relief, warm golden-orange highlights, dark brown outline, worn metal texture, soft painterly shading, a single centered object, no text, no letters, no frame, no background, isolated on a transparent background. Subject: a closed sleeping eye, the eyelid a thick downward curve with five short lashes below it, and a small crescent moon just above it.
- „Flămând”, cu `Iconite/Obosit.png`, `Ratii.png` și `Lacat.png` ca referințe: aceleași cuvinte, cu *thick dark brown outline* și subiectul *an empty round wooden bowl tilted towards the viewer so that its bare empty inside shows, with a wooden spoon resting inside it; nothing else.*

## Ce n-am generat

- Semnele „!” și „?”: în Actul 1 sunt litere (Georgia groasă, aurie, cu strălucire), nu imagini; anexa satului le face tot din cod. Nicio imagine nu s-ar potrivi mai bine.
- Lacătul: există (`Assets/Art/Interfata/Iconite/Lacat.png`).
