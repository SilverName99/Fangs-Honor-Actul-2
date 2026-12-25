# Manechinul de paie: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele și uneltele.

## Ce e

„Inamicul” din lecția lui Roderick (propus de Claude, 24 decembrie 2026, de hotărât de autor): un manechin de paie, fără oase și fără animație. Nu are abilități, deci nu are tură în rundă și nu sângerează când e lovit.

## Sursa

Nicio imagine nouă: e manechinul pictat deja în imaginea locului de antrenament din Actul 1, aflată în proiect ca `Surse/Baum/antrenament/antrenament_zona_manechin.png` (1920×1080). `Tools/img/taie_manechin.py` îl taie de acolo după un contur tras de mână (cap, gât, guler, bârna brațelor, trupul de paie, parul, penele de la picior), îndreptat cu GrabCut pe o fâșie îngustă în jurul lui. Tăietura e (463, 168)–(899, 837) din imagine.

```bash
python -I -X utf8 Tools/img/taie_manechin.py            # din rădăcina proiectului: scrie cele patru imagini la locul lor
python -I -X utf8 Tools/img/taie_manechin.py <folder>   # toate patru într-un folder, de privit
```

| Imaginea | Unde | Ce e |
|---|---|---|
| `Manechin.png` (436×669) | `Assets/Art/Personaje/Manechin/` | el pe câmp |
| `Manechin_Stat.png` | `Assets/Art/Lovituri/` | același desen, pentru lovitură (când e ratat sau doar arătat) |
| `Manechin_Lovit.png` (441×683) | `Assets/Art/Lovituri/` | lovit: același desen, aplecat pe spate cu 8 grade în jurul piciorului, cu 4 pixeli goi de jur împrejur, ca `LovituraBuilder` să nu-l creadă tăiat jos |
| `Manechin_Fata.png` (190×190) | `Assets/Art/Interfata/Fete/Manechin.png` | capul de sac, pentru fișa de sub mouse și panoul de test |

## Ce iese în Unity

`Tools/unity/ManechinBuilder.cs` importă imaginile ca sprite-uri și face `Assets/Art/Personaje/Manechin/Manechin.prefab`: un singur desen, cu materialul și stratul desenelor orcului, și un Sorting Group. La 105 pixeli pe unitate are cam 6,4 unități: cât un om, lângă Vale (6,6). **Ales de Claude.**

```bash
U="unity command script run --project-path ."
$U --file Tools/unity/ManechinBuilder.cs --entry ManechinBuilder.Build
$U --file Tools/unity/LovituraBuilder.cs --entry LovituraBuilder.Build --args '["Surse/lovituri.txt"]'
$U --file Tools/unity/LuptatoriBuilder.cs --entry LuptatoriBuilder.Build --args '["Surse/luptatori.txt"]'
```

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt`, „Manechin de paie” (viață 40, eschivă −15, restul zero; cifre propuse de Claude, **de hotărât**). E și în lista panoului de test (F2, „Luptători”).
- Imaginile de lovitură: `Surse/lovituri.txt`.
- Lecția: `Assets/Scripts/Sat/LectiaLuiRoderick.cs` (cei trei pași și ce spune unchiul la fiecare); discuția care o pornește, în `Surse/Baum/dialoguri_lectie.txt`; misiunea ei, în `Surse/Baum/misiuni_baum.txt`.
- **Locul**: lupta se dă pe drumul de lângă lan (`Test_LuptaLanuri`), dincolo de locul de antrenament; acolo a înfipt unchiul cele două manechine, și așa spune și discuția. La gard rămâne cel pictat, unul singur.
- **Vale vine cu viața și armura pe care le are în carte**, deci și rănit. Manechinele nu lovesc, deci pleacă la fel.
- **Probată** (făcut, 25 decembrie 2026, în tura de noapte): lecția întreagă, cu greșeli și fără, plecarea, ora prea târzie, lupta de pe drum fără lecție. Ajutoarele: `_teste/revizie/unelte/unity/LectieTest.cs` (`Cere`, `Joaca`, `Pleaca`, `Stare`).
- **Între lovitură și vorba unchiului** nu se poate alege altceva: tura ține până se termină ce s-a ales (`LuptaPeRunde.TuraJucatorului`).
