# Iconița jocului: autorul a ales A, „Sigiliul cu «II»” (25 decembrie 2026)

Deschide **`idei.jpg`**: sus, fiecare mare; dedesubt, la mărimile din Windows, pe închis și pe deschis, lângă iconița ta din Actul 1.

| | Ce e | Ce are bun | Ce are slab |
|---|---|---|---|
| **A**, Sigiliul cu „II” | sigiliul tău din Actul 1, neschimbat, cu un medalion de fier jos, pe care scrie „II” | nimic nu e mai aproape de Actul 1 | pe desktop, lângă cealaltă, le poți încurca |
| **B**, Sigiliul, seara | același dragon și aceeași sabie; în spate, seara de pe drum, cu podul și castelul din Sectorul 7 | se vede din prima că sunt surori și nu se încurcă la nicio mărime | podul și castelul se văd doar când iconița e mare |
| **C**, Ochiul și sabia | ochiul deschis al dragonului, cu sabia acolo unde i-ar fi pupila | se citește cel mai bine foarte mică | dragonul nu se mai vede întreg |
| **D**, Drumul grupului | dragonul arcuit peste un deal, pe care merg Vale, cu sabia de pe sigiliu pe spate, Fratele Elian, Finn și Bram | spune cel mai mult din poveste | sub 32 de pixeli, oamenii nu mai încap |

**Ales de autor: A**, sigiliul lui din Actul 1, cu „II” pe medalionul de jos. (Claude recomandase B.) Se vede de la următorul joc construit.

Celelalte trei rămân aici. Schimbarea e o singură comandă (`Tools/unity/IconitaJocului.cs`, `Pune` cu litera).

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
