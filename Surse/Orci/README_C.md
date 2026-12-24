# Stegarul și marfa fiarelor (C)

**De văzut:** `planse/c_stegarul.png`.

## Sursele (neatinse)

Toate cu GPT Image 2.6, quality high, fundal transparent. Orcul colector nu a fost printre referințe.

| Fișier | Mărime | Credite | Lucrarea Higgsfield (promptul întreg e acolo) | Referințe, în ordine |
|---|---|---|---|---|
| `generate/Stegar_Idle_gen1.png` | 1536×2048 | 2 | `3c7b0ba2-48ac-4317-ab87-1185ca964cc5` | patru orci în picioare; steagul-trofeu; pozele orcilor din Actul 1 |
| `generate/Stegar_poze_gen1.png` | 3840×2160, cinci poze | 3,25 | `81e8a72c-1003-4348-a5f9-0379eb11587a` | desenul în picioare; schița pozelor; pozele din Actul 1 |
| `../Fiare/marfa/generate/marfa_gen1.png` | 2048×2048, patru lucruri | 2 | `ffbc9916-5952-4184-90d4-38d236cd5d28` | șase lucruri din joc; cele patru fiare |

## Finisarea (din cod, fără credite; `unelte_d/`)

- `d_stegar.py`: taie foaia, strânge marginile, duce pielea puțin spre verde-cenușiu (ieșise prea maronie) și potrivește lumina și saturația pozelor cu desenul în picioare.
- `d_repara.py` (runda a doua, chemat de `d_stegar.py`, fără credite): capul are acum culoarea trupului în toate cele cinci poze; toporul e același peste tot, cu lama pe latura cozii (în `Atac` și `Ferit` e cel din `Cazut`, fără sânge, în `SteagulSus` cel din `Lovit`); fără fâșia de lângă pânză din `Ferit` și fără al doilea capăt de prăjină din `Atac` și `Lovit`. `Stegar_Atac` e cu 34 px mai lată la stânga, ca să încapă lama; înălțimile au rămas aceleași.
- `d_marfa.py`: cele patru lucruri, la 256×256, ca în `Assets/Resources/Merinde/`.
- `d_plansa.py`: planșa.

## Mărimea

`Stegar_Idle` și `Stegar_Stat` sunt același desen, 1453×2189: omul are 1600 px din creștet până în talpă, ca Scutașul; steagul trece cu 589 px deasupra. `Stegar_Fata` are 260×260.

Pe câmp (propunere): **PPU 190**, adică 8,4 unități până în creștet și 11,5 cu steagul. Orcul are 8,1 până în creștet.

## Numerele pentru `Surse/lovituri.txt`

Înălțimea imaginii față de `Stegar_Stat` întreg, **cu steag cu tot** (= 1), potrivită după cap. La `SteagulSus` și `Cazut` capul e dat pe spate sau aplecat: potrivit din ochi, cu câteva procente greșeală.

| Poza | Număr |
|---|---|
| `Stegar_Atac` | 0.745 |
| `Stegar_SteagulSus` | 1.215 (în joc 1.05: la 1.215 stinghia ar ieși pe sus din ecran) |
| `Stegar_Lovit` | 0.763 |
| `Stegar_Ferit` | 0.686 |
| `Stegar_Stat` | 1 |
| `Stegar_Cazut` | 0.553 |

Jocul înmulțește numărul cu înălțimea lui de pe câmp, luată cu steag cu tot. Dacă steagul ajunge să fie măsurat separat de trup, toate numerele se împart la 0,735 (omul fără steag).

## Pentru oase

Oasele sunt făcute: `Stegar/`, `README.md`. La tăiere, pânza a ieșit sub băț, nu peste el, așa că sub băț e completată pânza.

- Pânza nu atinge trupul nicăieri. Marginea ei din dreapta stă peste băț, deci bățul de sub ea trebuie umplut la tăiere, dacă pânza se leagănă mult.
- Bățul, stinghia și pumnul merg împreună, ca o singură piesă. Toporul acoperă puțin gamba din stânga.
- Trupul stă în stânga imaginii (bățul e în dreapta): mijlocul dintre tălpi e pe la 42% din lățime, nu la jumătate. De luat în seamă la pivot.

## Marfa fiarelor (`Surse/Fiare/marfa/`)

`BlanaCeata.png`, `Placa.png`, `Venin.png`, `Scoarta.png`: numele din `_teste/revizie/date/fiare.md`. În joc merg în `Assets/Resources/Merinde/`.
