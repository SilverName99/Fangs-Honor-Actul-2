# C. Catifea și aur

O pânză de catifea albastră, cu un singur șnur de aur în jur: omul ales stă mare în lumină, ca pe o scenă mică, iar lucrurile stau în liniște pe pânză.
Se citește de la stânga la dreapta: cine – ce poartă – ce avem – ce fac cu lucrul ales. Pergamentul apare într-un singur loc: foaia lucrului ales.

- `ecran.png` inventarul · `magazin.png` negustorul · `sase.png` șase oameni, 24 de locuri
- `deseneaza.py [ecran|magazin|sase]` le desenează din nou, în câteva secunde
- `deseneaza.py proba <folder>` desenează pe rând Elian, Finn, Roderick și Bram aleși, ca să se vadă că încap între inele

## Ce e pictat
- `piese/catifea.png`: pânza, șnurul, rombul și lumina (o generare, 2 credite). `piese/fundal.png` e aceeași, cu pata de lumină urcată sub picioare (1920x1080); pe asta o pune jocul.
- Foaia: `ui_meniu_principal_panou.png` din Actul 1; jumătatea de jos, întoarsă, e și sus (colțuri curate, fără pata portocalie).
- Oamenii, fețele, lucrurile, iconițele: cele din joc, neschimbate.
- `piese/abilitati/`: desenele abilităților tăiate de pe pergament și făcute aplicație de aur, cu tușul închis pe ele (`brodata()`, 24 făcute). Nu merge pe Contraatac, Lovitura, OchiulDragonului și Strigat, care sunt pictate, nu în tuș: au nevoie de un desen în tuș. La Finn_CutitulOtravit se pierde semnul de sub cuțit.

## Ce e desenat de cod
Liniile subțiri ale grilei, romburile, inelele, butoanele cu capete în vârf, bara vieții, luminile și umbrele. Toate literele sunt Georgia și Georgia Bold; titlurile, în majusculele mici ale jocului.

## Ce cere de la cine construiește
- Omul: calcă la y 848, înalt de 640, dar cel mult 404 lat cu mâinile (Vale 640, Bram 552); inelele stau la x 268 și 832, deci rămân cel puțin 20 px de aer la fiecare mână.
- La cinci-șase oameni, medalia aleasă nu mai are romburi pe inel (ar atinge numele de deasupra), doar rombul din dreapta.
- Un fundal întreg și vreo zece sprite-uri mici: inel, inel ales, romb plin, romb gol, buton (tăiat în 9) plin și gol, pată de lumină, umbră moale, linie stinsă la capete, foaia. Se scot din funcțiile cu același nume din script.
- Locurile sunt scrise în script în pixeli de 1920x1080, ca în Canvas.
- Umbra de sub lucruri: în joc ajunge pata moale, nu conturul fiecărui lucru.
- Când alegi un lucru de purtat, se aprinde inelul locului lui, lucrul se vede acolo pe jumătate, iar armura arată „5 → 7”.
- Firul roșu din medalie e viața fiecăruia și se scurtează când e rănit.
- 12 locuri: 6 x 2, de 150 px. 24 de locuri: 12 pe jos, 6 la zimbrac, 6 la cal, de 102 px, în trei grămezi. Între ele (18), rămân două grămezi.
- Lângă „Rucsac”, „Obiecte de poveste” schimbă pagina: grila lasă locul listei, iar cele două titluri fac schimb de aprindere.
- Cufărul de acasă și ce așteaptă un loc: aceeași grilă de linii, în stânga, în locul omului (încă nedesenate).

## De știut
- Catifeaua acoperă tot ecranul, deci harta din spate nu se vede.
- Lista obiectelor de poveste nu e desenată încă.
- În „magazin” textele foii pâinii și „Ca să vinzi, alegi un lucru din rucsac.” sunt scrise de mine, de probă.
