# Ideea B: „Cine ce face”

Treburile serii stau pe tavă ca niște scânduri mari, iar fețele oamenilor se așază pe ele, ca medaliile.
Cine nu e pus nicăieri rămâne pe „Odihnă”.

- `ecran.png`: seara obișnuită, cu Finn ales
- `tras.png`: Finn e tras cu mausul peste „Straja”
- `sase.png`: șase oameni, cu Bram ales
- `grea.png`: ploaie, fără lemne, 2 rații pentru 4
- `piese/`: locurile goale, la dublul mărimii: scândura (196×244 pe ecran) în trei stări și „Odihnă” (220×244) în două

## Scândurile: mereu aceleași șase, în aceeași ordine

| Scândura | Cine și ce |
|---|---|
| Lemne | oricine: Adună lemne |
| Straja | oricine: Stă de strajă. În plus, Vale: Ultimul de strajă; Roderick: Straja veteranului |
| Cina | Finn: La ceaun. Kaia: Vânătoarea cu Ember |
| Leacuri | Elian: Oblojirea sau Ceaiul de mușețel |
| Povești | Vale: Vorba bună. Roderick: Povestea de la foc |
| Pregătiri | Finn: Iscoada. Kaia: Citește urmele. Bram: Nicovala de drum sau Ascuțirea |

Toate cele cinci treburi ale fiecăruia au rămas.

- **Scândura luminată** (cel ales poate merge acolo): titlu auriu, desen luminat, numele treburii și ce aduce. „Lemne” spune în plus ce se întâmplă dacă nu merge nimeni.
- **Scândura stinsă** (n-are ce face acolo): numai titlul, desenul stins și fața celui care e deja pus acolo.
- **Desenele de pe o scândură:** cel mult două: în dreapta, luminat, ce face sau ar face cel ales; în stânga, cealaltă treabă a lui sau ce face altcineva acolo. Dacă nu mai e loc pentru desenul altcuiva, rămâne numai fața lui.
- **Două treburi ale aceluiași om** (Elian, Bram, iar la strajă Vale și Roderick): luminată e cea pusă sau, dacă nu e niciuna, cea numai a lui. Scrisul e al celei luminate; mausul pe cealaltă îl schimbă.
- O scândură la care nu se pricepe nimeni din grup nu apare. Celelalte își păstrează locul.
- „Odihnă” cu trei oameni sau mai mulți: numai fețele, câte trei pe rând.

## Cum se folosește

**Cu mausul:** apeși un om, la foc sau pe fața lui din tavă, apoi un loc luminat. Merge și tras. Cât îl ții deasupra unui loc, „Noaptea, pe scurt” arată cum ar fi noaptea așa (în `tras.png`, atacul scade de la 2% la 1%, dar mâine e obosit și Finn).

**Din taste:** Tab, omul următor; stânga și dreapta, scândura; sus și jos, a doua treabă; Enter, îl așază; Spațiu, Dormi.

**Culorile:** marginea groasă de aur e locul celui ales. Verde e ce aduce, portocaliu o grijă, roșu ce lipsește în noaptea asta. Castronul de lângă nume și de pe față: se culcă flămând.

## Ce cere de la cine o construiește

- Tava, scândura de sus, butoanele: piesele ideii D de la rucsac. Tava începe la rândul 724, pielea la 752.
- O singură scândură în trei stări; din două în două se întoarce în oglindă (scala x = −1), ca să nu se vadă că e aceeași.
- Pe scândură: un desen de 108 px și medalia de 74, sau două desene de 84 și medalii de 58; titlul și două rânduri de text (la „Lemne”, trei). Toate măsurile sunt la începutul lui `deseneaza.py`.
- Medalia: fața, inelul și viața ca arc (Image, Filled, Radial 360).
- La foc: numele și viața deasupra fiecăruia; numele se poate apăsa odată cu omul.
- Conturul celui ales: o siluetă albă moale pentru fiecare imagine, colorată din cod, ca la rucsac. Piesele acestea trebuie făcute.
- Trasul: IBeginDrag, IDrag și IDrop pe medalie. Dacă timpul e scurt, poate veni după: apăsatul face același lucru.
- Treburile, socotelile și „Noaptea, pe scurt” rămân cele scrise.
- Cât e deschis panoul, portretele, rațiile și lemnele din stânga sus se ascund.

## De știut despre cifre

Cifrele din `ecran.png` sunt cele cerute, aceleași la toate cele trei idei. După regulile din joc ar ieși altfel: cu Finn la ceaun, rațiile merg de la 19 la 16, nu la 15, iar viața ajunge la 115, nu la 118.
