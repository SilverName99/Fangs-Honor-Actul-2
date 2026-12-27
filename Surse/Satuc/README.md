# Rast, sătucul cu cai (Actul 2)

Cerut de autor pe 18 decembrie 2026: sătucul cu cai și zimbraci, ca model de sat, cu 3–5 locuri de interes, oameni de întâlnit și câteva misiuni, ca drumul Baum → sătuc să se poată testa de-a binelea. Ce e hotărât despre el e în `jocul_nou.md` („Actul 2: drumul spre Altaris”):
- stația de cai a regelui (în textele jocului, „poșta regelui”), cu mesagerii care nu s-au mai întors;
- birul în animale către orci;
- zimbracul promis orcilor;
- boierul, care le dă un cal și un zimbrac;
- arcașa, idee a autorului, încă de hotărât.

**Tot ce e mai jos e PROVIZORIU, propus de Claude, de hotărât de autor:** locurile, oamenii, ce spun, misiunile și ce primește grupul. Numele (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude) sunt puse de probă: sătucul e **Rast**, iar oamenii sunt Boierul Dobromir, Berta, Bătrânul Odo, Frida și Tessa, cu fratele ei, Colm. Variantele sunt în `poveste_de_verificat.md`.

**Sătucul e refăcut „ca Baumul”** (cerut de autor, 22 decembrie 2026; imaginile, alese de Claude): o hartă goală cu șase piese, cinci locuri de aproape, sala hanului, oamenii la treabă și portretele lor. Cum s-a făcut fiecare imagine: `nou/README.md`. Cum a intrat în joc și cum se scoate: `nou/integrare.md`. Imaginile de dinainte sunt în `vechi2/`.

## Cum se ajunge

Pe harta Sectorului 7, „Rast” e la marginea de apus: pe ocoliș, 121 de ore de mers, 10 nopți în tabără, 30 de rații pentru trei. Prin podul de piatră, dacă grupul învinge garnizoana, drumul e mult mai scurt (`Surse/Sector7/README.md`). Când grupul ajunge (semnul `ajuns_satuc`), un clic pe sătuc deschide harta lui. Iconița cu harta zonei duce înapoi pe harta sectorului.

Grupul pornește cu 0 rații. În Baum se strâng mâncare și băutură (de cumpărat de la **negustorul din piață**, din muncă, vânătoare și daruri; `Surse/Baum/dialoguri.txt`), iar rațiile se fac din ele, în inventar.

## Locurile (harta: `satuc.txt`)

| Loc | Zona | Cine e acolo | Ce se face |
|---|---|---|---|
| Hanul de la drumul mare | `han.txt` | Berta, hangița, 6–11 (apoi în sală) | rații (3 monede una), pansamente (3 monede) și poțiuni de viață (15), un pat până dimineața, la 7 (8 monede: reface viața, armura și rănile purtate, ca patul de acasă), vești; pe bancă se așteaptă fără bani, până la 21 sau până la 7 |
| Sala hanului | `han_sala.txt` | Berta, 11–23, la tejghea; Odo, 19–21, la masă; Tessa, 19–22, lângă vatră | ca la han; se intră pe ușa din stânga a hanului, iar de la 23 la 6 e încuiată |
| Casa mesagerilor | `posta.txt` | Tessa, arcașa, 7–19 (apoi în sală) | tabla mesagerilor (se poate citi), misiunea arcașei |
| Grajdurile regelui | `grajduri.txt` | Bătrânul Odo, grăjdarul, 5–19 (apoi la masă, în sală; cât ne așteaptă cu calul, rămâne până la 21) | calul din dar, Zăbavă; misiunea cailor; noaptea (21–5), la gardul cailor, se pândesc urmele |
| Țarcul zimbracilor | `tarc.txt` | Frida, crescătoarea, 6–21; zimbracul din dar, la orice oră | zimbracul din dar: șuvița roșie și numele lui, Dâmb |
| Curtea boierului | `conac.txt` | Boierul Dobromir, 8–21 | făgăduiește calul și zimbracul, iar după ce le avem, scrisoarea |
| Fântâna de la răscruce | pe hartă | nimeni | jgheabul și stâlpul birului, la clic |
| Drumul mare, spre apus | pe hartă | nimeni | plăcuța „Spre Altaris”, mereu la vedere (`eticheta=apus\|…`); înainte de darurile boierului, „Pe jos e cale lungă. Întâi vorbim cu boierul despre cai.”, apoi ce mai e de luat (`Animale.PanaLaPlecare`); după ele (semnul `animale`), sub mouse „Un clic: pornești spre Altaris.”, iar la clic pictura plecării și vestea că jocul se oprește aici, deocamdată (`SatNavigare.AiciSeOpreste`) |

## Misiunile (`misiuni.txt`) și discuțiile (`discutii.txt`)

- **Drumul** (principala) stă de acum în `Surse/Baum/misiuni_baum.txt`, nu în cod (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude). Darul boierului e în capitolul „Caii regelui”, în trei pași: boierul (`dar_promis`), zimbracul și calul (`zimbrac`, `cal`), scrisoarea (`animale`).
- **Scrisoarea boierului**: scrisoarea pentru rege (câte animale a dat poșta orcilor, câți oameni a trimis spre capitală); se duce la Altaris.
- **Mesagerul care nu s-a întors** (arcașa): pașii sunt hangița (când a plecat), tabla mesagerilor („Pândesc la al doilea vad”) și răspunsul dat arcașei. Arcașa poate fi chemată cu grupul (`arcasa_vine`) sau lăsată acolo (`arcasa_ramane`). Deocamdată e doar un semn: ea nu intră în grup, pentru că e încă de hotărât de autor.
- **Caii neliniștiți** (grăjdarul): noaptea, la gardul țarcului, o iscoadă a orcilor (o săgeată cu pene negre). Grăjdarul dă 4 rații, 10 monede și un sac de ovăz, de prins la șa (`sa_ovaz`).

**Darul boierului** (`dar_animale.txt`; propus de Claude, PROVIZORIU): trei scene și un dus-întors, în formatul discuțiilor din Baum. Boierul le promite, Frida ne dă zimbracul (alegerea cu șuvița roșie a birului, apoi numele: Dâmb), Bătrânul Odo ne dă calul (Zăbavă), iar boierul, la urmă, scrisoarea; cu ea se deschide drumul spre apus. Semnele sunt în capul fișierului. Ce știu să facă animalele, pe drum și la tabără: `Assets/Scripts/Sat/Animale.cs`. O călătorie de dinainte, în care boierul dădea animalele pe loc, le păstrează: Frida și Bătrânul Odo au semnul „!” până li se aude scena (`SemneMisiuni.cs`), iar la țarc stă până atunci tot zimbracul fără nume, cu șuvița (`zimbrac_vechi`, în `tarc.txt`). Boierul și Frida nu mai au nimic în `discutii.txt`.

Al cincilea câmp al unui rând `misiune=` spune de la cine și de unde e; cartea îl scrie deasupra titlului. Rândul `facut=` spune ce s-a făcut, la trecut, cu ce s-a aflat: îl scriu cartea și vestea pasului, jos pe ecran.

**Chipurile** (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude): cu ce portret spune fiecare o replică e scris la sfârșitul lui `discutii.txt`, câte un rând `chip=<discuția>|<chipul>[|<butonul>]`. Ce nu e acolo e spus liniștit. Chipurile fiecăruia sunt în `Surse/Dialog/portrete.txt`; dacă unul lipsește, constructorul satului se oprește și spune rândul.

Când grupul primește calul și zimbracul, șeile lor se deschid în rucsac: încă 12 locuri.

## Arta

**În joc sunt imaginile refăcute ca în Baum** (`nou/README.md`, cu rețetele și creditele lor). Ce urmează, până la „Fără Kaia”, e istoria celor de dinainte, care sunt acum în `vechi2/`.

- **Harta**: `harta/harta.png` și `harta_noapte.png`, generate în stilul hărții Baumului (Nano Banana 3, 4K). Contururile locurilor sunt în `satuc.txt`; autorul le poate trage din nou în pagina de contururi (`Tools/img/sat_editor.py --contururi`).
- **Zonele**: `zone/<loc>.png` și `<loc>_noapte.png`, generate în stilul zonelor Baumului (fierăria și câmpurile ca referință), fiecare după clădirea ei de pe hartă. Noaptea e generată după zi.
- **Oamenii**: `oameni/*.png`, pe fundal transparent (refăcuți în stilul Actului 1, mai jos):
  - boierul, arcașa, grăjdarul, crescătoarea și hangița;
  - Kaia în picioare, cu glaiva (după Kaia din Actul 1 și desenul autorului);
  - Ember e cel din Actul 1, stând cu șaua.
- Zimbracii sunt după desenul ales de autor (`Fangs&Honor Visual Novel/Actul 2/Personaje/Zimbrac`).
- Sunetele sunt cele ale Baumului: câmpurile, satul ziua și noaptea, muzica tavernei, încet, la han. De la 23 la 11 muzica tace (`sound_layer=` în `Surse/Baum/sat.txt`).

`python Tools/img/sat_imagini.py Surse/Satuc/<loc>.txt Assets/Art/Satuc/<Folder>` face imaginile din joc; vederile sunt în `Surse/Baum/sat.txt`.

**Credite**: 28,5 din cele 70 date de autor:
- harta, ziua și noaptea: 4;
- cele cinci zone, ziua și noaptea: 20;
- cei șase oameni: 4,5.

## Refăcut în stilul Actului 1 (19 decembrie 2026)

Cerut de autor: oamenii și imaginile sătucului, în stilul Actului 1.

**Zonele**, ziua (`zone/<loc>.png`):
- **Cum**: editări ale celor vechi cu **GPT Image 2.6** (2K, high), cu fierăria și taverna din Actul 1 ca referințe de stil. Ies mai clare, mai contrastate și mai bogate, cu aceeași așezare, deci oamenii și contururile rămân la locul lor.
- **Ce n-a mers**: Nano Banana 3 (editare, apoi o schiță estompată a imaginii vechi) și Seedream 5.5 lăsau imaginea aproape neschimbată.

**Noaptea** (`<loc>_noapte.png`):
- editată din ziua nouă, cu nopțile fierăriei și ale tavernei din Actul 1 ca referință;
- pusă exact peste zi cu `Tools/img/aliniaza.py`.

**Oamenii** (`oameni/*.png`):
- editați la fel, cu A-pose-urile din Actul 1 ca referință de stil;
- Kaia are A-pose-ul și fața ei.
- Diferența față de cei vechi e mai mică decât la zone: texturi și fețe mai realiste, aceleași haine și poze.

**Ce n-a fost refăcut**: harta sătucului, care era deja în stilul hărții din Actul 1.

**Unde sunt imaginile**: cele vechi în `vechi/`, cele generate (cu probele) în `act1/`.

**Credite**: 39,75. Cu cele 28,5 de la început, sătucul a folosit 68,25 din 70.
- 14,25 pe probe;
- 8 pe patru zone (hanul a ieșit chiar din probă);
- 10 pe cele cinci nopți;
- 7,5 pe cei șase oameni.

## Fără Kaia (decis de autor, 19 decembrie 2026)

Kaia și Ember nu mai sunt la sătuc. Kaia îi dă lui Vale harta Sectorului 7 în Baum, apoi pleacă la Străjeri și nu mai e de găsit în Actul 2.

Ce s-a scos:
- Kaia și Ember din curtea conacului (`conac.txt`);
- discuțiile Kaiei (`discutii.txt`);
- pasul misiunii principale cu Kaia și boierul. Pasul a rămas doar cu boierul.

Discuțiile sătucului apar acum în dialogul ca în Actul 1 (`Surse/Dialog/README.md`).

**Textele, după regula Actului 1** (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude): povestirea e a lui Vale („noi”), iar vorbele omului stau între „ ”. Un text care începe cu povestire nu mai are plăcuța cu numele omului deasupra; unul care începe cu „ o are. Cuvintele: `glosar_actul2.md`.

**Textele și banca hanului** (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude):
- mesagerii au plecat „după seceriș”, fiindcă numai dusul până la Altaris ține cam o lună;
- efectul `somn` doarme până dimineața, iar `asteapta=<ora>` trece timpul până la ora aceea, fără să vindece (`DialogSat.cs`);
- banca (`loc=banca` în `han.txt`) are conturul tras pe hanul nou.

**Frida și jurnalul** (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude):
- până făgăduiește boierul zimbracul, Frida trimite la el (acum `dar_frida_inainte`, în `dar_animale.txt`);
- calul, zimbracul și scrisoarea intră în jurnal, cu efectul `jurnal=`.

**Seara la han și rămasul-bun** (făcut, 27 decembrie 2026, în tura de noapte; propus de Claude; vorbele sunt în `Surse/Drum/grup.txt`):
- prima noapte la hanul Bertei e o seară întreagă, în sală (`seara_satuc`), cu un singur loc pe bancă, lângă Vale. O pornește discuția cu Berta, la orice oră, prin efectele `vedere=` și `seara=`; `pana=19` lasă ziua să treacă. Cu podul liber, patul din seara aceea e din partea casei (`han_gratis`); în nopțile de după, 8 monede;
- când a plecat Colm se află doar de la Berta. Tessa, tabla mesagerilor și misiunea nu mai spun dinainte ce te trimit să afli;
- pentru steag, Berta dă trei tocane și trei halbe de bere, adică trei rații;
- la sosire, după vorbele despre cuvântul dat, unchiul și domnul Bram își iau rămas-bun (`fag_s_adio_bram`, `fag_s_adio`).
