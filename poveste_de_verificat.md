# Poveste pusă în joc, de verificat de autor

Autorul a dat voie pe 24 decembrie 2026 ca în joc să intre nume, misiuni și lucruri de poveste propuse de Claude, cu o condiție: fiecare să fie trecut aici, ca el să le poată vedea și verifica repede. Tot ce e în lista asta e **propus de Claude și pus în joc de probă**; nimic nu e hotărât până nu spune autorul.

Cum se citește un rând: **ce e** (numele, misiunea sau faptul de poveste) · **unde se vede în joc** · **unde e scris** (fișier:rând) · **de unde vine** (partea din `_teste/revizie/date/anexa_poveste.md` sau altă sursă) · **ce alte variante erau**.

## Nume

(nimic încă)

## Misiuni

(nimic încă)

## Alte lucruri de poveste (replici care spun fapte noi, locuri, obiecte)

### Podul fără taxă (pasul 01 al turei de noapte, 25 decembrie 2026)

Autorul a ales pe 23 decembrie „fără taxă, doar luptă sau ocoliș”. Textele care pomeneau taxa au trebuit rescrise; acestea sunt rândurile noi. Niciunul nu aduce un om, un loc sau o misiune nouă.

- **Orcii nu mai cer taxă: nu lasă pe nimeni să treacă** · replica Kaiei, când dă harta: „Țin podul și nu mai lasă pe nimeni să treacă.” (era „…și cer taxă de la oricine trece.”) · `Surse/Baum/dialoguri.txt:117` · vine din propunerea „Taxa de la pod: se poate plăti?” (`_teste/revizie/final/T.json`), unde fraza e dată ca exemplu · altă variantă: „Țin podul închis.”
- **Aceeași frază, în descrierea podului** de pe cardul lui · `Surse/Sector7/sector.txt:70` · aceeași sursă.
- **Un răspuns al lui Finn la „Ce mai faci?”**: „Pe ocoliș sunt fiare, pe drumul mare sunt orci. Eu zic să alegi fiarele: măcar ele n-au topoare.” (era „…măcar ele nu cer taxă.”) · în discuția cu Finn, în Baum · `Surse/Baum/dialoguri.txt:190` · scrisă de Claude; orcii din joc luptă cu topoare (`Surse/luptatori.txt:90–92`) · alte variante: replica scoasă cu totul; „…măcar ele nu stau la pândă.”
- **Podul, după ce cade garnizoana**: „Palisada orcilor a rămas goală: garnizoana e învinsă, iar drumul mare spre sătuc e liber.” · cardul podului, cu semnul `pod_liber` · `Surse/Sector7/sector.txt:72` · vine din propunerea „După ce podul e liber, harta și textele arată tot garnizoana” (`final/P.json`: „Palisada e goală, steagurile sunt jos”) · „steagurile sunt jos” a rămas pe dinafară, fiindcă imaginea hărții arată încă steagurile.
- **Textul garnizoanei, fără nota de lucru**: se termină la „…doi războinici, un zdrobitor și un aruncător.” · panoul de la pod și cardul podului · `Surse/Sector7/sector.txt:134` · câți orci sunt rămâne de hotărât de autor.
- **După înfrângerea de la pod**: „Orcii v-au respins de la pod. Ați scăpat răniți, pe malul vostru.” (fără nota de lucru) · panoul „După luptă” · `Assets/Scripts/Sat/HartaSectorului.cs:1457` · ce se pierde la înfrângere rămâne de hotărât.
- **Garnizoana nu poate fi atacată din spate** (o regulă, nu o replică) · cine a venit pe ocoliș și se uită din sătuc la cardul podului citește: „De pe partea aceasta nu se poate trece: la pod se ajunge doar pe ocoliș, pe malul celălalt.”; pe cardul Baumului: „Drumul mare e închis la Podul de piatră: îl ține garnizoana orcilor. Drumul arătat e ocolișul.” · `Assets/Scripts/Sat/HartaSectorului.cs:944–946` · propus de Claude, ca varianta cea mai prudentă (nu inventează o luptă nouă) · alte variante: garnizoana se poate ataca și dinspre sătuc; garnizoana pleacă singură după un timp.

Un rând vechi, **neschimbat**, de privit: la sosirea la sătuc, „Roderick se întoarce acum la Baum, să-l apere dacă vin orcii de la pod.” apare și când garnizoana de la pod tocmai a fost învinsă (`Assets/Scripts/Sat/HartaSectorului.cs:1420`).

### Sosirea la sătuc (pasul 02 al turei de noapte, 25 decembrie 2026)

Două rânduri noi în vestea de la sosire. Niciunul nu aduce un om, un loc sau o misiune nouă. Rândul vechi de mai sus e acum îndreptat.

- **De ce se întorc Roderick și Bram, după ce garnizoana a căzut**: „Roderick se întoarce acum la Baum, să apere satul.” Cât e garnizoana la pod rămâne rândul vechi, „…să-l apere dacă vin orcii de la pod.” · panoul „Sătucul cu cai”, la sosire · `Assets/Scripts/Sat/HartaSectorului.cs:1435` · scris de Claude; că se întorc să apere Baumul era deja în joc (`Assets/Scripts/Lupta/Grupul.cs:11–12`, PROVIZORIU) · alte variante: fără motiv („se întoarce acum la Baum.”); „…să aibă grijă de sat.”
- **Cine pleacă din grup lasă în rucsac ce i-a dat jucătorul să poarte**: la sosire, „Vă lasă în rucsac ce i-ați dat să poarte: Coif de fier, Gambeson.”; la „Rămâi în sat”, „Vă lasă: Coif de fier”. În jurnal: „Roderick s-a întors la Baum. V-a lăsat: Coif de fier.” · panoul de la sosire, rândurile care urcă din dialog, jurnalul din carte · `Assets/Scripts/Sat/HartaSectorului.cs:1438–1440`, `Assets/Scripts/Sat/Calatoria.cs:475–477` · din propunerea „Echipamentul pus pe Roderick sau pe Bram pleacă cu ei” (`_teste/revizie/final/P.json`), acceptată de autor pe 23 decembrie · altă variantă: piesele rămân la el și se regăsesc dacă mai intră în grup.
