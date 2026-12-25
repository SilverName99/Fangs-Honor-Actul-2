# Scrisoarea și steagul, mai mari (făcut, 25 decembrie 2026; propus de Claude)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta.

În inventar, la obiectele de poveste, scrisoarea boierului și steagul garnizoanei se văd mari: 330 și 430 px pe un ecran de 1920, 440 și 573 px pe unul de 2560. Desenele lor aveau 166 și 291 px, deci erau moi. Sunt aceleași lucruri, pictate din nou după ele, la 700 px, ca obiectele Actului 1. Pe pergament nu scrie nimic: scrisoarea e pecetluită și n-o citește nimeni pe drum.

| În joc (`Assets/Resources/Poveste`) | De unde | Credite |
|---|---|---|
| `Scrisoare.png` (700×552) | `scrisoare_nano_2.png`; pecetea și panglica, din `poveste_nano_1.png` | 0,75 |
| `Steag.png` (700×260) | `poveste_nano_1.png`; acum are bățul întreg, rupt la capete | 0,75, cu pecetea |

**Cum s-au făcut:** Nano Banana 3, 2K, pe gri. Întâi amândouă pe o singură foaie (`poveste_intrare.png`, 16:9: scrisoarea de până acum și steagul tăiat din nou din `Surse/Revizie25dec/locuri/generate/pod_liber_1.png`, mărite), cu patru obiecte din Actul 1 ca referință de penel: hârtiile vechi, steagul rupt al satului, pansamentul, gluga. Hârtia păstrase granulația desenului mic, așa că a fost pictată încă o dată, singură, cu mască (`scrisoare_intrare_2.png`, `scrisoare_masca_2.png`, 5:4).

> Image 1 shows two small items of a fantasy game, enlarged and therefore blurred, on flat grey: on the left an unrolled parchment letter with a green wax seal; on the right a war banner lying flat, seen in perspective: torn red cloth with a bone-white skull, tied to a broken wooden staff. Redraw both at this large size, crisp and finely painted, by the same hand that painted the four items of image 2: semi-realistic painterly rendering, strong warm light from the upper left, deep soft shadows in the folds, visible fibres, weave and wood grain, clean sharp edges. Keep each item exactly as it is in image 1: its place in the picture, its size, its outline, the way it lies, its colours. (…) The paper is blank: no writing, no letters, no lines, no drawing on it. (…) The background is exactly the same flat plain grey as in image 1: no ground, no mud, no shadow under the items, no glow, no frame, no text, nothing else.

> Image 1 is a painted game item on flat grey: an unrolled parchment letter with a green wax seal. Its parchment was enlarged from a tiny picture, so its surface is blotchy and flat. Repaint only the parchment, inside the mask, as real old parchment, by the same hand that painted the torn papers in the upper left of image 2: rich semi-realistic painting, warm honey-tan sheet with fine fibres, softly lighter where the light from the upper left falls along the top of the curve, deeper warm brown in the hollow of the curve and inside the four rolls; worn, slightly scorched darker edges with small nicks and thin torn flakes that catch the light; a few faint creases and old stains, irregular and natural. Keep the same shape and outline (…). The parchment is blank: no writing, no letters, no lines of text, no drawing, no pattern. The seal, its ribbon and the flat plain grey background stay exactly as they are: no shadow, no glow, no text.

**Refacerea** (din rădăcina proiectului):

```bash
python Tools/img/obiecte_poveste.py          # de pe gri, la 700 px; netezește și muchia de sus a pergamentului
python Tools/img/inventar_piese.py           # umbra și lumina lor, din desenele noi
unity command script run --project-path . --file Tools/unity/InterfataBuilder.cs --entry InterfataBuilder.Build --args '["Surse/Interfata/inventar.txt"]'
```

Constructorul le importă și pe ele (`import=Assets/Resources/Poveste`), fiecare ca o singură imagine întreagă. Până acum erau importate ca foi, cu un dreptunghi de mărimea desenului mic: fără el, din desenul nou s-ar vedea doar un colț.

**De știut:** la pod, Finn „îl împăturește în patru”, iar aici steagul e întins, legat de băț, ca în desenul de până acum.
