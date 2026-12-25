# C. „Fiecare cu seara lui”

Fiecare om are cartonașul lui în tavă: cine e, desenul treburii pe care o are, ce aduce. Dintr-o privire vezi toată seara ca patru desene; ce iese din ea e în dreapta, lângă „Dormi”.

- `ecran.png`: seara obișnuită, cu Finn ales
- `evantai.png`: ai apăsat pe Finn și vezi toate cele cinci treburi ale lui, fiecare cu ce aduce
- `sase.png`: șase oameni
- `grea.png`: plouă, fără lemne, două rații pentru patru
- `piese/`: bucățile noi, la 2x; `deseneaza.py`: toate măsurile

## Cu mouse-ul
- Un clic pe un cartonaș sau pe omul de la foc îl alege: cartonașul se aprinde, iar la foc omul capătă conturul de lumină și inelul de aur. Deasupra cartonașului se deschide evantaiul cu cele cinci treburi.
- Un clic pe o treabă din evantai i-o dă și închide evantaiul. Se închide și cu un clic în altă parte.
- Săgețile sau rotița, pe cartonașul ales: treaba următoare, pe loc. Noaptea din dreapta se socotește din nou imediat.

## Cu tastele
Stânga / dreapta: alt om. Sus / jos: altă treabă. Spațiu: evantaiul. Enter: dormi. Esc: închide evantaiul.

## Semnele
- verde: ce aduce; crem stins: aduce mai puțin (fără foc)
- luna: mâine e obosit (pe cartonaș, în evantai și în rândul „Mâine”)
- panglica roșie peste marginea de sus a desenului și marginea roșie a cartonașului: se culcă flămând, −3 viață
- focul cenușiu din „Noaptea, pe scurt”: în noaptea asta nu arde
- cine n-a primit nimic are „Se odihnește”

## Ce cere de la cine îl construiește
- Tava, scândura, butoanele și bara vin din `inventar_idei/D/piese`; scândura începe la rândul 726, pielea la 756.
- Trei-patru oameni: cartonașe de 330×286, la 25 px. Cinci-șase: 222×286, la 12,8 px, cu „Elian” și „Kaia” pe un rând, viața dedesubt și doar săgețile, fără treburile vecine. Rândul stă pe mijloc între x = 40 și 1436, de la y = 774.
- Numele treburii stă la același rând pe toate cartonașele (985 la patru oameni, 972 la șase); rândurile de sub el coboară. La cel flămând desenul e de 94 px, nu de 118 (84 în loc de 98 la cinci-șase).
- `cartonas*.png`, `evantai.png` și `panglica_flamand.png` se feliază (colțul de 12 px, la panglică 7).
- Treburile vecine sunt aceleași desene, mai stinse, tăiate de un `RectMask2D` pe cartonaș.
- Omul ales, la foc: două imagini puse sub toți oamenii. Inelul e `ui_lupta_inel.png`, lat cât 1,36 din lățimea omului și înalt cât 0,25. Lumina e `piese/lumina_<om>_sta.png` (sau `_sta_ploaie`), albă, colorată din cod (255, 196, 104, cam 62%); are 64 px în plus de jur împrejurul imaginii de 1024×512. Pentru Kaia și Ember nu e făcută, fiindcă imaginea lor de acum e cea veche.
- Evantaiul ține rândurile 600–760, doar cât e deschis: stă peste scândură, ca să urce cât mai puțin peste foc. În afară de el, nimic nu urcă peste rândul 726.
- În imagini, sus e doar titlul: bara de sus a jocului e ascunsă, ca la inventar.

## De știut
- Cifrele din `ecran.png` sunt cele cerute la toate trei ideile. După regulile din cod, cu „La ceaun” cina ar fi 19 → 16, iar viața ar ajunge la 115, nu la 118.
- Pe ploaie cu focul stins nu există încă un fundal anume: `grea.png` folosește câmpul cu focul stins și ploaia peste el.
