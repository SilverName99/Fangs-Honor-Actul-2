# Ideea D: „Grupul în picioare”

Îmbraci oameni, nu bifezi o listă: tot grupul stă în picioare în fața locului unde ești; cel ales face un pas în față și se întoarce spre tine, cu cele cinci locuri în jurul lui, iar ceilalți se uită la el.
Jos e o singură tavă de piele cu tot ce cărați; un lucru se trage de acolo drept pe omul care să-l poarte.

## Imaginile

- `ecran.png`: inventarul, cu Vale ales și coiful de fier ales.
- `magazin.png`: aceeași tavă e tejgheaua Negustorului; marfa stă pe ea.
- `sase.png`: șase oameni și 24 de locuri, împărțite pe rucsac, zimbrac și cal.
- `pas_in_fata.png` (în plus): Finn ales. Fiecare rămâne la locul lui în rând; cel ales iese în față.
- `tras.png` (în plus): coiful tras pe Roderick; el se luminează, iar textul din stânga spune ce i se schimbă lui.

Desenul se reface cu `deseneaza.py` (toate sau pe nume: `deseneaza.py ecran sase`). `piele.png` și `steag.png` se fac singure dacă lipsesc.

## Runda a doua: ce s-a schimbat

- Ceilalți nu mai stau cu brațele depărtate, ci în desenele lor de odihnă din Actul 2, întorși spre cel ales. Sunt mai înguști, deci nici la șase nu se mai calcă pe mâini.
- Contur de aur are doar cel ales și cel peste care tragi un lucru.
- Armura se citește într-un singur loc, sub nume: „5 → 7” la Vale, „0 → 2”, „6 → 8” la ceilalți.
- Coloanele de lângă cel ales sunt la 440 px una de alta, iar el are cel mult 400 px lățime: încap toți.
- Un singur buton aprins: fapta. Restul sunt din piele închisă, cu contur.
- Locuri mai mari (110 px la 12, 79 px la 24), cele goale mai stinse; „+6 locuri” lângă animalele închise; „Obiecte de poveste” pe steag; la magazin scrie cum vinzi.

## Ce e pictat și ce e desenat din cod

- **Pictat, din Actul 1, fără nicio generare (0 credite):** pielea tăvii (coperta cărții din prolog, întinsă), scândura (`ui_lupta_bara_sus`), pergamentul butonului aprins (`ui_meniu_principal_panou`), steagul (cu broderia micșorată), inelul de sub cel ales, umbrele locurilor goale.
- **Din Actul 2:** oamenii (`Apoza*` pentru cel ales, `Surse/<Nume>/<nume>_odihna.png` pentru ceilalți), Negustorul, lucrurile, monedele, lacătul, zimbracul, calul, bara de viață, scutul mic, ornamentul.
- **Din cod:** fundalul (imaginea jocului, încețoșată și întunecată), locurile, romburile, săgețile, liniile, luminile, textele. Litere: Cinzel la nume și titluri, Georgia în rest.

## Ce cere de la cine îl construiește

- Fundalul: o poză a ecranului fără interfață, micșorată de 8 ori și mărită la loc, sub o imagine neagră pe jumătate străvezie și una caldă.
- Sprite-uri de salvat din script: tava (1920x380), locul plin, gol și ales, butonul aprins și cel închis (toate 9-slice), o pată rotundă moale (lumină și umbră, colorată din cod), `steag.png`.
- Cinci desene de odihnă de pus în `Resources/Echipament` (Vale, Elian, Finn, Roderick, Bram). Privesc spre dreapta; în dreapta celui ales se întorc cu `localScale.x = -1`.
- Conturul de aur: pentru fiecare desen, o imagine albă încețoșată a siluetei (se face o dată, în script: `umbra()`), pusă în spate și colorată din cod.
- Rândul: cel ales are 700 px, ceilalți cât desenul lor (cel puțin 300 px la trei-patru oameni, 200 la cinci-șase), iar ce rămâne se împarte egal între ei. Înălțimi: 612 cel ales, 524 ceilalți, 432 la cinci-șase. Schimbarea alesului poate fi la început fără animație; pasul în față de 0,2 s se adaugă la urmă.
- Tragerea: ținta e omul întreg, nu locul mic; locul se știe din piesă.
- Nepurtatele: 6, respectiv 12 locuri la vedere; peste atât, se derulează cu rotița.
- Fraza și butonul din stânga sunt mereu despre omul ales sau despre cel de sub lucrul tras.

## Celelalte foi, în același cadru (desenate după alegere, 24 decembrie, noaptea)

Autorul a ales `ecran.png` și `magazin.png`. `deseneaza.py` nu mai scrie peste cele cinci imagini alese: le redesenează și spune diferența (0).

- `cufar.png`: cufărul din camera lui Vale, deschis, cu 40 de locuri de 82 px (10 pe rând) și cu nepurtatele lui la dreapta; tava rămâne. „Aruncă” stă în colțul părții din stânga, doar la un lucru din rucsac.
- `asteapta.png`: „De luat”. Lucrurile găsite stau pe scândură, cu Vale în locul negustorului; sub nume scrie câte sunt și dacă au loc. „Ia tot ce încape” (sau „Ia tot”, când încape tot); pentru cel ales, „Ia-l” și „Lasă-l” (la mai multe, „Ia-le” și „Lasă-le”).
- `asteapta_intrebare.png`: la închidere, dacă a rămas ceva, întreabă partea din stânga a tăvii, nu o fereastră nouă; restul se stinge.
- `poveste.png`, `poveste_goala.png`: foaia din spatele steagului; steagul scrie atunci „Înapoi la grup”.
- `magazin_mult.png`: de la cinci mărfuri în sus, un raft deasupra scândurii, câte patru pe rând. Prețurile de la tocană, lapte, bere și lemne sunt doar de probă.
- `gol.png`: trei oameni, rucsacul gol, nimic ales: „Nimic ales” și ce se poate face; niciun buton aprins, iar cele de rații sunt stinse.
- `nepotrivit.png`: un lucru tras peste cine nu-l poate purta: contur roșu, semnul „nu se poate”, fraza în roșu și „Pune-o” stins.

## Piesele, pentru cine construiește

- `piese/`: tot ce se pune în `Assets/Resources/Inventar/`, fără text, la mărimea de pe ecran sau la dublul ei. `piese/din_joc/` are poze care sunt deja în joc, tăiate la ce se vede din ele (`in_joc` spune de unde sunt, `decupaj` cât din ele); `fundal_proba` e doar pentru dovadă.
- `piese/piese.json`: piesele (mărime, borduri, margine, pivot, culoare), regulile, rândul de oameni de la unu la șase cu fiecare ales (`rand`) și, pentru fiecare foaie, fiecare lucru de pe ea în ordinea desenării, cu dreptunghiul, litera și culoarea lui.
- `piese.py` le face din `deseneaza.py`; `refa.py <folder>` redesenează foile doar din `piese/` și le compară. La cele trei alese diferența medie e 0,5 din 255; peste 20 trec cel mult 0,007% din pixeli (marginea romburilor).
- Pictat cu Higgsfield: doar cufărul, `cufar_generat.png` (gpt_image_2_6, 2 credite). Harta, scrisoarea și steagul garnizoanei sunt cele de la I1 (`surse/`).

## De știut

- Kaia nu are A-pose în Actul 2; aici e imaginea ei din Sătuc, și când e aleasă. În folderul Actului 1 există una („Kaia A pose fata”), de adus doar dacă spune autorul.
- Bram ales are vreo 550 px înălțime, ca să nu intre în locuri.
- Oamenii rămân desenați în hainele lor: piesa pusă se vede în locul ei, nu pe corp (ca acum în joc).

- Scrisoarea are doar 166 px lățime în original, iar aici e arătată la 324: e puțin moale. O imagine mai mare ar face-o clară.
- În joc arma nu se schimbă de la unul la altul (`Echipamentul.cs`), deci sabia din „Nepurtate” e doar a schiței; `nepotrivit.png` arată cum se spune un refuz, oricare ar fi el.
- Un grup de unul singur stă la mijloc (`rand`, „1”).
