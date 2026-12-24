# B · Paginile cărții

Rucsacul e încă o pagină din cartea în care Vale își ține misiunile și jurnalul: la stânga omul, pictat în acuarelă ca într-un caiet de drum, la dreapta ce cară grupul.
Nu mai e niciun cufăr: o singură carte, o singură hârtie, și lucrurile în culorile lor.

## Regulile, ca să se înțeleagă fără explicații

- **Ce e de pânză se apasă**: panglicile de sus, „Obiecte de poveste”, „Închide”, toate butoanele. Restul e cerneală.
- **Roșul e alegerea**: lucrul ales e încercuit cu roșu, locul în care ar intra are chenarul roșu, cifra care s-ar schimba e roșie (5 → 7), iar fapta e pe pânză vișinie. Celelalte butoane sunt bleumarin.
- **Linia spre om** e cerneală pe hârtie și crem cu contur închis peste haine, până în cercul ei, ca să se vadă și pe piele neagră.
- **Rândul rațiilor** arată regula, nu numărătoarea: 1 mâncare + 1 băutură = 1 rație (două lucruri suprapuse = oricare). Așa e adevărat orice merinde ar fi; câte ies scrie în propoziția de deasupra.
- **Biletul prins cu ac** stă mereu în același loc, jos în dreapta: acolo e lucrul ales, oriunde ai apăsat (rucsac, haine, marfa negustorului, cufărul de acasă).

## Fișiere

- `ecran.png` inventarul, patru oameni, 12 locuri; `magazin.png` negustorul; `sase.png` șase oameni, 24 de locuri, desagii zimbracului și ai calului.
- `deseneaza.py` le desenează pe toate (câteva secunde): `python -I -X utf8 deseneaza.py [ecran|magazin|sase|piese]`. Așezarea e scrisă în coordonatele jocului, 1920x1080.
- `piese/` bucățile gata coapte, pe fond transparent.

## Ce e pictat și ce e pus de cod

- **Pictat (există deja)**: cartea din Actul 1 (`Actul1/Cartea.png`), oamenii în A-poză, fețele, lucrurile, schițele abilităților, coiful schițat, sulul de pe semnul din Actul 1. Nicio imagine nouă generată, 0 credite.
- **Copt o dată de script, în `piese/`**: cartea cu hârtia puțin mai liniștită, oamenii în acuarelă, pata crem care luminează hârtia din spatele lor și cea albastră din jur, panglicile, butoanele de pânză, tabelul cu 12 locuri, chenarul, cercul roșu, biletul, acul, abilitățile în cerneală.
- **Pus de cod în joc**: literele, cifrele, lucrurile în locuri, fețele, liniile spre cele cinci locuri, bara vieții.

## Ce cere de la cine o construiește

1. Cartea la (58, 66), 1686x1006, întinsă, fără proporții păstrate. Panglicile vin peste ea, iar `foi_peste_panglici.png` peste panglici, la același loc și aceeași mărime: așa par ieșite dintre foi.
2. `om_*.png` sunt la dublu și au o margine de 14 px în jur (la mărimea din ecran). Omul stă cu tălpile la y 826, cu mijlocul la x 537, înalt de 580 px, dar nu mai lat de 396 (de aceea Bram are 542). Liniile sunt gata socotite pentru fiecare dintre cei cinci în `piese/linii.json`, în coordonatele ecranului: de la loc până la marginea omului cu cerneală, de acolo până la cerc cu crem. Se schimbă din `PUNCTE`.
3. Biletul e un singur obiect rotit cu 1,6 grade, cu tot cu text și buton. Butoanele se fac din `buton.png` și `buton_principal.png` la lățimea lor (cusătura nu se întinde frumos): se coc din `panza(...)`, câte una pentru fiecare lățime.
4. Tabelul cu 24 de locuri: patru rânduri de șase, cu acolada și cuvintele lui Vale lângă ele. `tabel(...)` îl coace la orice mărime.
5. Paginile vechi ale cărții trebuie să primească aceleași panglici și aceeași așezare, ca să nu sară când treci de la una la alta.

## De știut

- Kaia nu are încă desen în A-poză, deci pagina ei n-are om.
- Sub fețe scrie „Fratele Elian” cât sunt patru oameni; la șase scrie „Elian”, ca să încapă toți pe un rând. Titlul mare de lângă om se micșorează singur la numele lungi.
- La Elian, linia pantalonilor se oprește pe poala robei, fiindcă pantalonii lui nu se văd.
- Textul biletului pentru coif vine din joc („Coif deschis, cu apărătoare de nas.”). „Ce vreau să-i vând aleg din rucsac.” și notele de lângă locuri („nimic, încă”) sunt propuse.
- Scrisul de mână are cel puțin 26 px și grosimea 600 din „Caveat” (700 la titluri): fontul din joc trebuie făcut la grosimile acestea, nu la 400.
