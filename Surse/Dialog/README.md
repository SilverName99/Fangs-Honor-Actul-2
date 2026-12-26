# Dialogurile, ca în Actul 1

Cerut de autor (19 decembrie 2026): dialogurile se fac acum, ca în Actul 1. Asta înseamnă:
- chenarul de jos, cu portretele: Vale în stânga, celălalt în dreapta, fiecare cu emoția replicii;
- numele vorbitorului și alegerile de sub replică;
- meniul de discuție: „Ce mai faci?”, misiunile (! nouă, ? gri în lucru, ? aurie gata) și „La revedere.”;
- un clic pe un personaj din sat pornește discuția, iar personajele stau unde spune `program_personaje.md`.

## Cum arată

E făcut după `src/dialog.js` și `src/stil.css` din Actul 1 (`Assets/Scripts/Sat/DialogSat.cs`).

- **Piesele Actului 1**: chenarul, plăcuța numelui, rombul de sus, alegerea, alegerea sub mouse și săgeata. Sunt copiate din `Actul 1/Interfata/Dialog`, pe care autorul a dat voie să le folosim direct.
- **Proporțiile, ca acolo**: chenarul are 1640 px lățime pe scena de 1920×1080, iar restul pieselor se micșorează la fel. Săgeata e pe jumătate.
- **Portretele** au 88% din înălțimea ecranului. Cel care nu vorbește e întunecat, iar scena din spate e întunecată puțin.
- **Alegerile**: cel mult trei la vedere, plus o bucată din a patra. Restul se derulează.

**Tastele**: un clic, Spațiu sau Enter trece mai departe; 1–9 aleg.

**Ce primește Vale** urcă pe ecran deasupra chenarului (de exemplu „+2 × Pâine”).

**Discuțiile vechi din sătuc** apar tot aici: o replică a celui care vorbește, cu opțiunile ca alegeri.

## Portretele

`portrete.txt` spune ce imagine are fiecare personaj pentru fiecare emoție. Emoțiile sunt cele din Actul 1: normal, zambet, trist, speriat, suparat, rade, ranit, plange, inrosit. Unde lipsește o emoție, se arată portretul „normal”.

Portretele sunt cele din `Actul 1/Personaje`, pentru că autorul a cerut „portretele… cu emoții”, ca în Actul 1.

`python Tools/img/portrete_dialog.py` le taie și le pune în `Assets/Art/Dialog/Portrete`, ca `<cine>_<emoție>.png`. Tot el copiază chenarul.

- **Finn**: în Actul 2 poartă hainele de piele, iar portretele lui din Actul 1 au hainele vechi. Are deci portrete noi (cerute de autor, 20 decembrie 2026), în `Surse/Dialog/finn/`: `normal`, `zambet`, `trist`, `speriat`, `suparat`. Sunt generate cu nano_banana_3 (2k, fundal transparent), din A-pose-ul și fața lui. S-au făcut două variante de `normal` (`normal_a`, `normal_b`; s-a ales `a`), apoi emoțiile, ca editări ale lui `a`. Au costat 4,5 credite.
- **Fără portret** sunt locurile. Issem și Hagen au busturile lor din Actul 1, luate din folderele lor, cu `../` în `portrete.txt` (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude).

## Replicile

Replicile sunt în `Surse/Baum/dialoguri.txt`. Formatul e explicat în capul fișierului. O ramură nu e o discuție: `cartoane`, cu cartoanele pe negru de la „Joc nou” (un rând = un carton, `<br>` = rând nou), arătate de `Assets/Scripts/Sat/CartoaneInceput.cs`.

**Toate replicile sunt ciorne, scrise de Claude**, ca să le schimbe autorul. La fel cifrele: prețurile, orele de muncă și ce se primește sunt provizorii.

După o schimbare, scena se reface cu `SatBuilder.Build`. Generatorul verifică că există fiecare ramură la care duce o alegere.
