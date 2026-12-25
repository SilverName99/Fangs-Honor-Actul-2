# Iconița jocului: patru idei de ales (25 decembrie 2026)

Deschide **`idei.jpg`**: sus, fiecare mare; dedesubt, la mărimile din Windows, pe închis și pe deschis, lângă iconița ta din Actul 1.

| | Ce e | Ce are bun | Ce are slab |
|---|---|---|---|
| **A**, Sigiliul cu „II” | sigiliul tău din Actul 1, neschimbat, cu un medalion de fier jos, pe care scrie „II” | nimic nu e mai aproape de Actul 1 | pe desktop, lângă cealaltă, le poți încurca |
| **B**, Sigiliul, seara | același dragon și aceeași sabie; în spate, seara de pe drum, cu podul și castelul din Sectorul 7 | se vede din prima că sunt surori și nu se încurcă la nicio mărime | podul și castelul se văd doar când iconița e mare |
| **C**, Ochiul și sabia | ochiul deschis al dragonului, cu sabia acolo unde i-ar fi pupila | se citește cel mai bine foarte mică | dragonul nu se mai vede întreg |
| **D**, Drumul grupului | dragonul arcuit peste un deal, pe care merg Vale, cu sabia de pe sigiliu pe spate, Fratele Elian, Finn și Bram | spune cel mai mult din poveste | sub 32 de pixeli, oamenii nu mai încap |

**Recomand B.** E sigiliul tău, cu același dragon și aceeași sabie, deci se vede din prima că e același joc.
Cerul de seară spune, la orice mărime, că e celălalt act.

**Cum alegi:** îmi spui litera. Până atunci, jocul de încercat îl are pe B. Schimbarea e o singură comandă și se vede la următorul joc construit.

## De știut

- Dragonul e peste tot cel negru cu auriu din Actul 1. În niciuna nu e foc și nimic nu spune al cui e.
- Oamenii din D sunt desenele lor de mers din joc, făcute siluete. Nu i-a desenat niciun model.
- În meniul din joc, butonul „Meniul principal” are tot sigiliul din Actul 1. Rămâne așa, dacă nu vrei altfel.
- Imaginile au costat 3 credite: patru picturi, fiecare din prima încercare.

## Ce e în folder

- `A_1024.png` … `D_1024.png`: iconițele mari, transparente în afara sigiliului.
- `marimi/`: aceleași, de la 512 la 16 pixeli. Până la 48 e pictura micșorată; la 32 și la 16 e desenată din nou, mai simplu: dragonul mai gros, sabia mai lată, rama dintr-o singură linie de aur.
- `deseneaza.py` face toate mărimile și foaia, din picturile din `generate/`. Literele sunt puse din cod, cu Cinzel. Cum au fost cerute picturile: `generate/cereri.txt`.
- În joc le pune `Tools/unity/IconitaJocului.cs`.
