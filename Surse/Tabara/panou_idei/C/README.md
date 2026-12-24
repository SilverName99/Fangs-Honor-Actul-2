# C. „Fiecare cu seara lui”

Fiecare om are cartonașul lui în tavă: cine e, desenul treburii pe care o are, ce aduce. Dintr-o privire vezi toată seara ca patru desene; ce iese din ea e în dreapta, lângă „Dormi”.

- `ecran.png`: seara obișnuită, cu Finn ales
- `evantai.png`: ai apăsat pe Finn și vezi toate cele cinci treburi ale lui
- `sase.png`: șase oameni
- `grea.png`: plouă, fără lemne, două rații pentru patru
- `piese/`: bucățile noi, la 2x; `deseneaza.py`: toate măsurile

## Cu mouse-ul
- Treci peste un cartonaș: apar săgețile, iar treburile vecine se văd pe jumătate în spatele lor.
- Săgețile sau rotița: treaba următoare, pe loc. Noaptea din dreapta se socotește din nou imediat.
- Apăsat pe cartonaș: se deschide deasupra evantaiul cu cele cinci treburi. Când treci peste una, cartonașul îi arată numele și ce aduce; apăsată, rămâne aleasă și evantaiul se închide. Se închide și cu un clic în altă parte.

## Cu tastele
Stânga / dreapta: alt om. Sus / jos: altă treabă. Spațiu: evantaiul. Enter: dormi. Esc: închide evantaiul.

## Semnele de pe cartonaș
- verde: ce aduce; crem stins: aduce mai puțin (fără foc)
- luna: mâine e obosit
- panglica roșie peste desen și marginea roșie: se culcă flămând, −3 viață
- cine n-a primit nimic are „Se odihnește”

## Ce cere de la cine îl construiește
- Tava, scândura, butoanele, bara și lumina din jurul celui ales vin din `inventar_idei/D/piese`; scândura începe la rândul 726, pielea la 756.
- Trei-patru oameni: cartonașe de 330×286, la 25 px. Cinci-șase: 222×286, la 12,8 px. Rândul stă pe mijloc între x = 40 și 1436, de la y = 774.
- `cartonas*.png`, `evantai.png` și `panglica_flamand.png` se feliază (colțul de 12 px, la panglică 7).
- Treburile vecine sunt aceleași desene, mai stinse, tăiate de un `RectMask2D` pe cartonaș.
- Evantaiul ține rândurile 592–728 doar cât e deschis. În afară de el, nimic nu urcă peste rândul 726.
- În imagini, sus e doar titlul: bara de sus a jocului e ascunsă, ca la inventar.

## De știut
- Cifrele din `ecran.png` sunt cele cerute la toate trei ideile. După regulile din cod, cu „La ceaun” cina ar fi 19 → 16, iar viața ar ajunge la 115, nu la 118.
- Pe ploaie cu focul stins nu există încă un fundal anume: `grea.png` folosește câmpul cu focul stins și ploaia peste el.
