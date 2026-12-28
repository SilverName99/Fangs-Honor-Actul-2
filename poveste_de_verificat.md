# Poveste pusă în joc, de verificat de autor

Autorul a dat voie pe 24 decembrie 2026 ca în joc să intre nume, misiuni și lucruri de poveste propuse de Claude, cu o condiție: fiecare să fie trecut aici, ca el să le poată vedea și verifica repede. Tot ce e în lista asta e **propus de Claude și pus în joc de probă**; nimic nu e hotărât până nu spune autorul.

Cum se citește un rând: **ce e** (numele, misiunea sau faptul de poveste) · **unde se vede în joc** · **unde e scris** (fișier:rând) · **de unde vine** (partea din `_teste/revizie/date/anexa_poveste.md` sau altă sursă) · **ce alte variante erau**.

## Nume

- **„Drumul spre Altaris”, subtitlul Actului II** · meniul de pornire, sub „Actul II” · `Assets/Scripts/Interfata/MeniuPornire.cs:20` și câmpul `subtitlu` din `Assets/Scenes/Meniu.unity` · e numele misiunii principale, care era deja în carte (`CarteaJocului.cs`); ales ca subtitlu în planul turei de noapte · alte variante: fără subtitlu, doar „Actul II”; „Înaintea convoiului”.

### Oamenii și locul de la sătuc (pasul 11 al turei de noapte, 25 decembrie 2026)

Toate vin din recomandarea din `_teste/revizie/date/anexa_poveste.md` (părțile 0 și 5). Se văd pe plăcuța discuției, pe fișele de sub mouse și în carte.

- **Rast**, numele sătucului („popas”) · harta sectorului, titlul hărții lui, replica Kaiei, cartea · `Surse/Sector7/sector.txt:71`, `Surse/Baum/sat.txt:51`, `Surse/Baum/dialoguri.txt:148`, `Surse/Baum/misiuni_baum.txt:94`, `InterfataSat.cs:450`, `Surse/Satuc/misiuni.txt:10` · alte variante: Trift, Stal, Koppel, Zaum. De știut: există o comună Rast, în Dolj.
- **Boierul Dobromir** · curtea boierului · `Surse/Satuc/dar_animale.txt:21`, `Surse/Satuc/conac.txt:8`, `Surse/Satuc/misiuni.txt:10`, `Surse/Baum/program.txt` · alte variante: Radomir, Borek, Godwin.
- **Berta**, hangița · hanul · `Surse/Satuc/discutii.txt:85`, `han.txt:23`, `misiuni.txt:17`, `program.txt:99–100` · alte variante: Tilda, Odila.
- **Bătrânul Odo**, grăjdarul · grajdurile · `Surse/Satuc/dar_animale.txt:23`, `Surse/Satuc/discutii.txt:31–47`, `Surse/Satuc/grajduri.txt:18`, `Surse/Satuc/misiuni.txt:24` · alte variante: Jorn, Rolf, Ansel.
- **Frida**, crescătoarea de zimbraci · țarcul · `Surse/Satuc/dar_animale.txt:22`, `Surse/Satuc/tarc.txt:12` · alte variante: Tova, Ida, Brida.
- **Tessa Swiftroad**, arcașa · casa mesagerilor · `Surse/Satuc/discutii.txt:62–74`, `posta.txt:15`, `misiuni.txt:16`, `program.txt:109`; numele de familie se citește doar la Colm, pe tablă · alte variante: Dara, Brenna, Runa, Roana.
- **Colm Swiftroad**, fratele Tessei, ultimul mesager plecat · `Surse/Satuc/discutii.txt:62–96`, `misiuni.txt:16` · alte variante: Joss, Sten, Dain. Nicăieri nu se spune ce a pățit.
- **Pell și Wendel**, ceilalți doi mesageri neîntorși · tabla mesagerilor · `Surse/Satuc/discutii.txt:78` · alte variante: Joss, Sten.

## Misiuni

### Drumul și două misiuni pe lângă drum (pasul 12 al turei de noapte, 25 decembrie 2026)

Toate vin din recomandarea din `_teste/revizie/date/anexa_poveste.md`. Titlurile și pașii se văd în carte, la Misiuni; pasul de acum, și sub monede. Rămân de hotărât.

**„Drumul”, misiunea principală, pe capitole** · `Surse/Baum/misiuni_baum.txt:25–142`:

- **Capitolul întâi, „Douăzeci și șase de ierni”**: visul, Fratele Elian, harta Kaiei · rândurile 25–47.
- **Capitolul al doilea, „Merinde și rămas-bun”**: cine vine, apoi rațiile, apoi plecarea · rândurile 49–76 · în anexă rațiile erau înainte; le-am pus după, ca numărul să fie pentru cei care chiar pleacă.
- **Capitolul al treilea, „Până la poșta regelui”** (era „Până la stația de cai”; schimbat la turul de probă, ca să aibă un singur nume): podul (doar dacă l-ai luat cu lupta) și Rastul · rândurile 78–89.
- **Capitolul al patrulea, „Caii regelui”**: boierul, apoi drumul spre Altaris. „Ultimii trei nu s-au mai întors.” · rândurile 91–102.
- **Lipsește capitolul al cincilea din anexă**, „Vatra mesagerilor”: locul lui nu există încă în joc.
- Altă variantă pentru toate: o singură misiune, „Drumul spre Altaris”, cum era.
- **Kaia dă harta doar după ce ai vorbit cu Elian**: „Vale! Ce-i cu fața asta?” / „Am visat ceva, Kaia. Îi spun întâi Fratelui Elian, apoi mă întorc la tine.” · `Surse/Baum/dialoguri.txt:136–139` · scris de Claude · altă variantă: ordine liberă, ca înainte.
- **Roderick și Bram pot fi lăsați acasă**: „Mai bine rămâi cu mama.”, „Mai bine rămâneți la nicovală.” · `Surse/Baum/dialoguri.txt:283–322` · scris de Claude.

**„Cine bate la ușa bătrânei”** · începe la Lina, după-amiaza, în coliba Bătrânei Morwen · `Surse/Baum/dialoguri_misiuni.txt:13–201`, `misiuni_baum.txt:145–201` · anexa, 2.3 și 7a:

- **Orcul de la poartă, cel cu zarurile din Actul 1, trăiește**: e ascuns la Bătrâna Morwen, cu o săgeată în coapsă și cu umărul ars de lumina lui Elian · alte variante: alt orc, necunoscut; misiunea scoasă.
- **Trei sfârșituri**: Elian îl vindecă, iar a doua zi orcul lasă un iepure la ușă (două pansamente, încrederea lui Elian +1); îi spui unchiului, iar orcul e **spânzurat la poartă** (încrederea lui Elian −1, o tocană de la Agnes); îl lași, iar a treia zi patul e gol.
- **„La noi, un nume se câștigă. Tu l-ai câștigat la poartă.”** Numele nu se spune încă; în carte rămâne un rând punctat.
- **Ce spune orcul despre pod**: „la podul de piatră, nu toți stau la foc. Cel care aruncă stă în spate.” (schimbat la pasul podului; era „sunt patru”) · în anexă era vorba de o tobă, dar în lupta de la pod nu e nicio tobă.
- **Reîntâlnirea cu orcul pe drum**, din anexă, nu e făcută.

**„O farfurie mai puțin”** · începe la mama, seara, după 18 · `Surse/Baum/dialoguri_misiuni.txt:203–277`, `misiuni_baum.txt:203–244` · anexa, 2.5:

- Mama îi vrea o dată la masă pe Elian, pe Finn și pe unchiul. Aduci două mâncări și o băutură, apoi stați la masă, între 18 și 21. Primești două pâini și un lapte.
- **Mama și unchiul**: ea mută solnița și nu spune nimic, iar tu hotărăști la masă dacă el vine până la Rast sau rămâne cu ea. „Până la cai, Roderick. Nu mai departe.”
- **Tatăl lui Vale**: „Te aștept în copac, băiete.” / „Cu vorba asta l-a petrecut tata pe el, la paisprezece ani.” · rândurile 268–269 · din anexă, după Actul 1.
- Din anexă n-a intrat pătura pentru drum: n-are încă rost în joc.

## Alte lucruri de poveste (replici care spun fapte noi, locuri, obiecte)

### Podul fără taxă (pasul 01 al turei de noapte, 25 decembrie 2026)

Autorul a ales pe 23 decembrie „fără taxă, doar luptă sau ocoliș”. Textele care pomeneau taxa au trebuit rescrise; acestea sunt rândurile noi. Niciunul nu aduce un om, un loc sau o misiune nouă.

- **Orcii nu mai cer taxă: nu lasă pe nimeni să treacă** · replica Kaiei, când dă harta: „Țin podul și nu mai lasă pe nimeni să treacă.” (era „…și cer taxă de la oricine trece.”) · `Surse/Baum/dialoguri.txt:147` · vine din propunerea „Taxa de la pod: se poate plăti?” (`_teste/revizie/final/T.json`), unde fraza e dată ca exemplu · altă variantă: „Țin podul închis.”
- **Aceeași frază, în descrierea podului** de pe cardul lui · `Surse/Sector7/sector.txt:106` · aceeași sursă.
- **Un răspuns al lui Finn la „Ce mai faci?”**: „Pe ocoliș sunt fiare, pe drumul mare sunt orci. Eu zic să alegi fiarele: măcar ele n-au topoare.” (era „…măcar ele nu cer taxă.”) · în discuția cu Finn, în Baum · `Surse/Baum/dialoguri.txt:256` · scrisă de Claude; orcii din joc luptă cu topoare (`Surse/luptatori.txt:110–114`) · alte variante: replica scoasă cu totul; „…măcar ele nu stau la pândă.”
- **Podul, după ce cade garnizoana**: „Palisada orcilor a rămas goală: garnizoana e învinsă, iar drumul mare spre sătuc e liber.” · cardul podului, cu semnul `pod_liber` · `Surse/Sector7/sector.txt:110` · vine din propunerea „După ce podul e liber, harta și textele arată tot garnizoana” (`final/P.json`: „Palisada e goală, steagurile sunt jos”) · „steagurile sunt jos” a rămas pe dinafară, fiindcă imaginea hărții arată încă steagurile.
- **Textul garnizoanei, fără nota de lucru**: se termină la „…doi războinici, un zdrobitor și un aruncător.” · panoul de la pod și cardul podului · `Surse/Sector7/sector.txt:200` · câți orci sunt rămâne de hotărât de autor.
- **După înfrângerea de la pod**: „Orcii ne-au respins de la barieră. Ne-am trezit în zori, pe malul nostru.” sau, cu bariera deja căzută, „Cei din palisadă ne-au respins. Ne-am trezit în zori, pe malul nostru. Bariera a rămas ruptă: ce am doborât rămâne doborât.” · panoul „După luptă” · `Assets/Scripts/Sat/TextePod.cs:123–125`.
- **Garnizoana nu poate fi atacată din spate** (o regulă, nu o replică) · cine a venit pe ocoliș și se uită din sătuc la cardul podului citește: „De pe partea aceasta nu se poate trece: la pod se ajunge doar pe ocoliș, pe malul celălalt.”; pe cardul Baumului: „Drumul mare e închis la Podul de piatră: îl ține garnizoana orcilor. Drumul arătat e ocolișul.” · `Assets/Scripts/Sat/HartaSectorului.Foaia.cs:311–313` · propus de Claude, ca varianta cea mai prudentă (nu inventează o luptă nouă) · alte variante: garnizoana se poate ataca și dinspre sătuc; garnizoana pleacă singură după un timp.

Un rând vechi, **îndreptat între timp** (vezi mai jos, „Sosirea la sătuc”): la sosirea la sătuc, „Roderick se întoarce acum la Baum, să-l apere dacă vin orcii de la pod.” apare și când garnizoana de la pod tocmai a fost învinsă (`Assets/Scripts/Sat/HartaSectorului.cs:1204`).

### Sosirea la sătuc (pasul 02 al turei de noapte, 25 decembrie 2026)

Două rânduri noi în vestea de la sosire. Niciunul nu aduce un om, un loc sau o misiune nouă. Rândul vechi de mai sus e acum îndreptat.

- **De ce se întorc Roderick și Bram, după ce garnizoana a căzut**: „Unchiul Roderick se întoarce acum la Baum, să apere satul.” Cât e garnizoana la pod rămâne rândul vechi, „…să-l apere dacă vin orcii de la pod.” · panoul „Sătucul cu cai”, la sosire · `Assets/Scripts/Sat/HartaSectorului.cs:1204` · scris de Claude; că se întorc să apere Baumul era deja în joc (`Assets/Scripts/Lupta/Grupul.cs:12–13`, PROVIZORIU) · alte variante: fără motiv („se întoarce acum la Baum.”); „…să aibă grijă de sat.”
- **Cine pleacă din grup lasă în rucsac ce i-a dat jucătorul să poarte**: la sosire, „Ne lasă în rucsac ce i-am dat să poarte: Coif de fier, Gambeson.”; la „Rămâi în sat”, „Lasă în rucsac: Coif de fier”. În jurnal: „Roderick s-a întors la Baum. Ne-a lăsat: Coif de fier.” · panoul de la sosire, rândurile care urcă din dialog, jurnalul din carte · `Assets/Scripts/Sat/HartaSectorului.cs:1207–1209`, `Assets/Scripts/Sat/Calatoria.cs:826` · din propunerea „Echipamentul pus pe Roderick sau pe Bram pleacă cu ei” (`_teste/revizie/final/P.json`), acceptată de autor pe 23 decembrie · altă variantă: piesele rămân la el și se regăsesc dacă mai intră în grup.

### Elian despre trezire (24 decembrie 2026, după ce a scris autorul)

Autorul: „nimeni nu știe că cineva se poate naște legat de dragon. Ăsta este un secret pe care doar Vale îl știe.” De aceea s-au schimbat două replici din discuția despre vis (`Surse/Baum/dialoguri.txt`, `elian_ce`):

- **Ce e trezirea**: „E clipa în care se trezește darul dragonilor. Li se întâmplă foarte puținor oameni, tocmai la vârsta ta. Abia apoi se pot lega de un dragon.” (era „Unii oameni se nasc legați de dragoni. Legătura doarme în ei…”) · după `lore.md`: darul se trezește la 26 de ani, la foarte puțini, iar legământul vine după.
- **Cât de puternică e**: „Iar ție ți-a spus până și numele lui. De o trezire atât de puternică n-am auzit niciodată.” (era „N-am auzit de nimeni care să fi vorbit cu un dragon înainte să se lege de el. Tu ești primul.”, care atrăgea atenția tocmai asupra secretului și se bătea cu hotărârea că Vale crede firesc să vorbească cu dragonul în vis) · altă variantă: replica veche, dacă autorul vrea ca lumea să se mire.

**Lămurit de autor, tot pe 24 decembrie, seara:** Vale încă nu știe că e legat; i se pare normal să poată vorbi cu Osaryon în vis, dar ține asta ascuns și nu spune nimănui, „nici Elian”. Discuția cu Elian e rescrisă după hotărârea asta: el și Finn află doar că Vale a visat un dragon; cum îl cheamă, că i-a vorbit și că el l-a trimis la Altaris știu doar Vale și cartea lui. Replicile noi (propuse de Claude) sunt în joc, din turul de probă al rundei 1; rândul „Cât de puternică e” de mai sus a ieșit. `Surse/Baum/dialoguri.txt`, `elian_trezire`, `elian_ce`, `elian_altaris`; `Surse/Baum/misiuni_baum.txt`; `Assets/Scripts/Sat/CarteaJocului.cs`:

- **Pe drum**, de față cu toți, Vale spune „Toamna, toate drumurile miros a frunze ude.” (era „Am visat iar ochiul acela. Auriu, ca focul.”) · `Assets/Resources/Drum/vorbe.txt:262`.

- **Vale tace, Elian nu întreabă**: „Atât?” / „Atât.” / „Bine. Ce nu poți spune, nu spune.”, ca la al cincilea vis din Actul 1. În gând: „Restul nu i-l spun. Nici cum îl cheamă pe dragon, nici că am stat de vorbă cu el. În vis, o fi așa la toți.”
- **Elian e sigur fiindcă a simțit-o**: „Am simțit-o azi-noapte, prin zidurile bisericii. N-am simțit niciodată una atât de puternică.”
- **La Altaris îl trimite Elian**, la Cercul Luminii, iar Vale adaugă convoiul orcilor, pe care îl știe din Actul 1.
- **Finn află de la Vale**, nu de la Elian: „Am făcut douăzeci și șase de ani. Și am visat un dragon.” · `Surse/Baum/dialoguri.txt:226` · toată discuția e la pasul 4_08, mai jos.
- **Mama** nu mai aude că visul îl trimite: „Un vis, mamă. A trecut. Dar trebuie să plec la Altaris: convoiul orcilor merge într-acolo, iar ei nu știu nimic.”
- **Hotărât de tine, pentru mai târziu** (24 decembrie, 22:14): Elian le spune regelui și Cercului că Vale a avut trezirea și că se poate lega de un dragon. Ce dragon anume nu-și poate da seama nimeni, pentru prima dată; toți o să creadă că e cel al focului. Actul 2 se termină la rege, cu asociația de informații și cu ochii pe care Vale îi regăsește.

### Textele după regula Actului 1 (pasul 02b_texte al turei de noapte, 25 decembrie 2026)

Cele mai multe texte s-au schimbat doar ca voce („voi” a devenit „eu”, „noi” sau „tu”). Mai jos sunt doar rândurile care spun acum **alt fapt** decât înainte. Toate vin din lista echipei de texte (`_teste/revizie/runda2/texte/TOATE.json`, cu motivul fiecăruia).

- **De ce e Elian în Baum**: „E trezirea. Pentru ea m-a trimis Cercul aici, acum câțiva ani. Și era la tine.” (era „Am căutat-o ani de zile, din sat în sat, și era aici, la tine.”) · discuția despre vis · `Surse/Baum/dialoguri.txt:85` · după Actul 1 · altă variantă: rândul vechi.
- **Cercul Luminii**: „Sunt magii luminii, în capitală, lângă Inima Luminii.” (era „preoții care păzesc lumina”) · la Elian · `Surse/Baum/dialoguri.txt:126` · după Actul 1.
- **Kaia nu mai știe de plecare de la Elian**: „La Altaris... Am cercetat împrejurimile cu Ember, zilele astea. O să-ți prindă bine.” (era „Știu. Fratele Elian mi-a spus.”) · `Surse/Baum/dialoguri.txt:144` · visul a fost abia azi-noapte.
- **Sătucul e „poșta regelui”** (era „stația de cai a regelui”) · la Kaia și pe cardul sătucului · `Surse/Baum/dialoguri.txt:148`, `Surse/Sector7/sector.txt:105` · nume provizoriu · altă variantă: numele vechi.
- **Miriam are grijă de mama lui Finn și de Lina** (era unchiul Roderick, care poate veni și el cu grupul) · la Finn · `Surse/Baum/dialoguri.txt:244` · schimbat la pasul 4_08; pe pagina lui Finn din carte, la turul de probă de după runda a patra: „iar mama mea a zis că are grijă de ele” (`Assets/Scripts/Sat/CarteaJocului.Omul.cs:31`; „mama mea” din 26 decembrie: altfel se citea ca mama lui Finn).
- **Finn își poartă deja hainele noi**: „Tot Miriam mi-a cusut haine noi, din piele de mistreț: păcat să le port doar prin sat.” (era „nu le stric prin sat”, adică nu le purta încă) · la Finn, înainte de plecare · `Surse/Baum/dialoguri.txt:246`.
- **Bram știe că Vale pleacă**: „Vale! Am auzit că pleci.” (era „Ai venit după vreo lamă nouă?”), iar dacă rămâne: „Bine. Am eu grijă de sat.” · `Surse/Baum/dialoguri.txt:305, 332`.
- **Magazia de la poartă**: „a rămas ce au strâns orcii: saci, butoaie și un cufăr” (era „tributul strâns de orci”) · `Surse/Baum/dialoguri.txt:519` · taxa din Baum era în monede, deci cuvântul „taxă” nu se potrivea cu sacii.
- **Kaia nu mai așteaptă la sătuc**: la foc, Vale spune „Mă întreb ce a găsit Kaia în pădurile tăcute.”, iar Elian „O să aflăm când o revedem. Era sigură că ne mai vedem.”; pe drum, Vale: „Kaia o fi ajuns la hotar. Să nu întârziem nici noi.” · `Assets/Scripts/Sat/TaberaNoptii.cs:41`, `Assets/Resources/Drum/vorbe.txt:263` · urmează hotărârea autorului că ea pleacă la Străjeri · altă variantă: replicile scoase.
- **Baumul e „liber de curând”** (era „de trei zile”), ca rândul să fie adevărat și după mai multe zile · `Surse/Sector7/sector.txt:103`.
- **Căruța răsturnată** are „o traistă cu merinde” (era „doi saci de grâu”) · `Surse/Drum/evenimente.txt:66–67` · grâul nu se putea mânca pe drum.

### După luptă (pasul 03 al turei de noapte, 25 decembrie 2026)

Niciun om, loc sau misiune nouă; doar ce se întâmplă după o luptă și cum se povestește. Direcțiile (retragere cu pierderi, prada, prețul fugii) sunt ale autorului, din 23 decembrie; cifrele sunt PROVIZORII, în `Assets/Scripts/Sat/UrmariLupta.cs`.

- **Garnizoana avea merinde și bani**: 6 rații și 18 monede, luate după victorie · pagina de sfârșit, vestea de pe hartă, jurnalul · din `_teste/revizie/final/T.json` („merindele orcilor, 15–20 de monede”) · alte variante: și steagul garnizoanei, ca trofeu, sau o piesă de armură (n-au intrat).
- **Mistrețul lasă carne de 3 rații** · la fel · altă variantă: „carne friptă” ca merinde, din care se face rația.
- **Înfrângerea de la pod**: „Orcii ne-au respins de la pod. Ne-am trezit în zori, răniți, pe malul nostru.” (înlocuiește rândul de la pasul 01) · vestea „După luptă” · `Assets/Scripts/Sat/HartaSectorului.cs` · altă variantă: orcii alungă grupul până la răscruce, patru ore înapoi.
- **Cine cade în luptă scapă cu viață**: „Am căzut cu toții, dar am scăpat cu viață. Ne-am trezit în zori, la ultimul loc de tabără.” · pagina „Înfrângere” · `Assets/Scripts/Sat/Calatoria.cs` · jocul nu spune cum au ajuns înapoi la tabără.
- **Lupii de noapte, la fugă**: „Am fugit prin întuneric și ne-am strâns abia în zori.” · `Assets/Scripts/Sat/Calatoria.cs`.
- **Jurnalul evenimentelor**, unsprezece rânduri la trecut („Finn a momit departe o haită de lupi.”) · cartea, Jurnal · `Surse/Drum/evenimente.txt` · scrise de echipa de texte (`_teste/revizie/runda2/texte/drum.json`, la note); la căruță am adăugat și merindele, fiindcă Finn le găsește și pe ele.

### Tabăra și drumul (pasul 06 al turei de noapte, 25 decembrie 2026)

Niciun om, loc sau misiune nouă; doar rânduri noi povestite. Foamea pe trei nopți și alegerea de la apus sunt ale autorului, din 23 decembrie; cuvintele sunt propuse de Claude.

- **Marșul de seară**: „Nu ne-am mai oprit la asfințit: am mers pe întuneric, spre Sătucul cu cai.” · cartea, Jurnal · `Assets/Scripts/Sat/Calatoria.cs` · altă variantă: rândul scos.
- **Se lasă seara**: „E ora 19:00. Până la Sătucul cu cai mai avem o oră de mers.”, cu „(Facem tabără aici.)” și „(Mergem până la Sătucul cu cai.)” · panoul de la apus · `Assets/Scripts/Sat/HartaSectorului.cs`.
- **Rațiile nu ajung**: „N-avem nicio rație, iar până la Podul de piatră ne trebuie 6... Plecăm așa?” · panoul de la „Pornește” · același fișier.
- **Foamea**: „Vale, Elian și Finn se culcă flămânzi”, „sunt prea slăbiți de foame: oblojirea nu mai ajută” · rezumatul nopții, iar pe scurt în Jurnal · `Assets/Scripts/Sat/TreburiTabara.cs`.
- **Tabăra la pod**: grupul poate dormi lângă garnizoană, pe malul dinspre Baum, iar orcii nu-l atacă („Am făcut tabăra lângă pod, la foc.”) · panoul garnizoanei și Jurnalul · `HartaSectorului.cs`, `TaberaNoptii.cs` · alte variante: tabăra mai departe, ferită de ochii orcilor, sau o noapte cu mai mulți lupi ori o patrulă.
- **Într-un sat, grupul e hrănit** peste noapte: foamea trece după somnul până dimineața · nu scrie nicăieri · `Assets/Scripts/Lupta/Grupul.cs` · altă variantă: foamea trece doar cu rații.
- **Patul de la han** (sătucul cu cai): „Dormim în paturi adevărate. La trezire, rănile nu mai dor.” · după „Vrem să dormim aici.” · `Surse/Satuc/discutii.txt` · înainte era „rănile dor mai puțin”.
- **Fără drum înainte** (la pod), iscoada: „Finn a dat ocol locului și n-a văzut nimic nou.”, iar Kaia: „n-a găsit urme de fiare prin preajmă.” · rezumatul nopții · `TreburiTabara.cs`.

### Semnele și harta sectorului (pasul 08 al turei de noapte, 25 decembrie 2026)

Niciun nume, nicio misiune și niciun fapt nou; doar texte de interfață.

- **Loc gol**: „Încă nu e nimic de făcut aici.” · cardul locului de pe harta sectorului · `Assets/Scripts/Sat/HartaSectorului.cs`.
- **Un drum degeaba?**: „La Garnizoana tăcută încă nu e nimic de făcut, iar drumul ia 1 zi. Plecăm totuși?”, cu „(Plecăm.)” și „(Rămânem.)” · panoul de la „Pornește” · același fișier.

### Baum: numele drumurilor și Finn la câmp (pasul 10 al turei de noapte, 25 decembrie 2026)

Niciun nume de om sau de loc nou, nicio misiune nouă.

- **„Spre pădure”, „Spre marginea satului”** · plăcuțe pe harta satului · `Surse/Baum/harta.txt` · din numele locurilor, care erau deja în joc · alte variante: „Pădurea”, „Marginea satului”.
- **„Spre sat”** · plăcuță la marginea satului · `Surse/Baum/marginea.txt` · propus de Claude · altă variantă: „Spre Baum”.
- **Finn muncește dimineața la câmp**, între 8 și 13, și îi poți vorbi acolo · Câmpurile · `Surse/Baum/campuri.txt` · ora vine din programul personajelor („Finn muncește cu ziua la fermier”), locul din Actul 1. Discuția e cea pe care o avea deja, fără cuvinte despre câmp · altă variantă: o replică a lui despre muncă.
- **Doi secerători fără nume** se văd în lan dimineața · Câmpurile · sunt în desenul folosit deja; înainte jocul îi ștergea pe jumătate.
- **Chipurile lui Issem și Hagen** din discuții sunt busturile lor din Actul 1 · `Surse/Dialog/portrete.txt`.

### Textele sigur greșite (pasul 11 al turei de noapte, 25 decembrie 2026)

- **Mesagerii au plecat „după seceriș”**, nu „acum o lună” sau acum „treizeci și una de zile” · Berta (Tessa, tabla și misiunea nu mai spun când) · `Surse/Satuc/discutii.txt:103` · din anexă, 4.3: numai dusul până la Altaris ține cam o lună, deci după o lună nimeni nu s-ar mira că n-a venit · altă variantă: „acum două luni”.
- **Finn, înainte să vorbești cu Elian**: „Douăzeci și șase de ani! Te-ai făcut bătrân, Vale.” / „Am și visat ceva. Întâi vorbesc cu Fratele Elian, apoi îți spun și ție.” · `Surse/Baum/dialoguri.txt:218` · scris de Claude; înainte Finn știa de vis și de plecare de la Elian, deși Elian nu aflase.
- **Bram, înainte să se știe că pleci**: „Vale! Hai mai aproape, că nu te aud de ciocan.” · `Surse/Baum/dialoguri.txt:302` · scris de Claude.
- **Moara e încuiată noaptea** (18–6): „Morarul doarme; vine iar dimineața, la 6.” · `Surse/Baum/dialoguri.txt:500`.
- **Pânda începe doar între 5 și 16** · `Surse/Baum/dialoguri.txt:530`.
- **Agnes deschide taverna la 9** · la ușa închisă · `Surse/Baum/taverna.txt:9` · ora era deja în program.
- **Banca hanului** · un loc nou, unde grupul așteaptă seara sau dimineața fără bani · `Surse/Satuc/discutii.txt:112–115`, `han.txt:10` · scris de Claude.

### Cuvintele stărilor din luptă (pasul L1, 25 decembrie 2026)

Niciun nume, nicio misiune și niciun fapt nou; doar texte de interfață și trei descrieri de abilități, propuse de Claude.

- **Dezmeticire**: „Amețeala și Orbirea nu prind · până după tura lui”, iar înainte de clic „Dezmeticire: nu prinde” · lupta, la mouse · `Assets/Scripts/Interfata/InterfataLupta.cs`, `InterfataLupta.Prognoza.cs` · starea e acceptată pe 23 decembrie · altă variantă: „Revenire”.
- **Obiectele**: „Obiecte: unul pe tură, înaintea abilității”, „Un obiect pe tură: folosit”, „Un singur obiect pe tură” · deasupra raftului și deasupra luptătorului · `InterfataLupta.cs`, `Assets/Scripts/Lupta/LuptaPeRunde.cs`.
- **Rănile**: „−3 viață la tura lui, apoi −2, −1”, „dacă ia viață”, „Armura ține: fără sângerare”, „Armura poate ține: fără sângerare”, „ajunge la 6” · lupta, la mouse · aceleași fișiere.
- **Deasupra luptătorilor**: „Nu prinde”, „Anulat” (Curajul și Groaza se șterg unul pe altul), „Groaza a trecut” (poțiunea de vigoare, băută de cineva speriat) · `Lovitura.cs`, `LuptaPeRunde.cs`.
- **Cartea grupului, pe drum**: „Abilitățile fiecăruia, explicate. Se deschide la tura ta.”, „Se aleg înainte de luptă. Cele cu lacăt sunt încă de învățat.”, „În luptă nu se mai schimbă: cele active se aleg înainte de ea.” · `InterfataLupta.cs`, `PanoulGrupului.cs`.
- **Sfâșierea**: „Îl sfâșie pe cel din față; dacă trece de armură, rana sângerează.” · cartea grupului · `Surse/luptatori.txt` · înainte: „rana sângerează două runde”.
- **Saltul lui Ember**: „Ember sare asupra unui inamic din față sau de la mijloc și îl sfâșie: daune și, dacă trece de armură, sângerare. […]” · la fel · restul, neschimbat.
- **Cuțitul otrăvit**: „[…] daune mici, dar otrava trece prin armură și îi ia viață la începutul turelor lui, întâi 3, apoi 2, apoi 1. Otrăvit din nou, cifrele se adună. De oriunde.” · la fel · înainte: „la începutul fiecărei ture a lui, trei runde”.

### Podul în două valuri, prada și steagul (pasul 2_02, 25 decembrie 2026)

Toate sunt propuse de Claude, din `_teste/revizie/runda2/c1_pod_si_lectie.md` și `_teste/revizie/date/anexa_lupta.md`. Rândurile mai vechi despre textul garnizoanei și despre înfrângerea de la pod sunt înlocuite de cele de aici. Textele podului sunt în `Assets/Scripts/Sat/TextePod.cs`, dacă nu scrie altfel.

- **„Bariera” și „Palisada”**, cele două valuri · titlurile din luptă · alte variante: „valul întâi” și „valul al doilea”.
- **„Răgaz”** · titlul dintre valuri și plăcuța de sus · altă variantă: „Pauză”.
- **Garnizoana are șase orci, plus câte unul de val pentru Roderick și pentru Bram** · lupta; textele nu-i numără · `Surse/Sector7/sector.txt` · alte variante: patru, ca înainte; cinci, oricâți suntem.
- **Când vede armele, Zdrobitorul se trage în poarta palisadei** și iese după ce cad ceilalți · panoul podului și lupta · altă variantă: sar toți deodată.
- **Noaptea, Zdrobitorul doarme în palisadă**, „un sforăit gros” · panoul de noapte · altă variantă: garnizoana e mereu trează.
- **Vorbele orcilor**: „Ia uite cine-a venit! Pui de om, cu fier în mână.” · „Hei! Cine-i acolo?! Sus! Sus, toți!” · „Pe ăștia i-ați prins la masă. Pe mine, nu.” · „Hrr. V-ați întors.” · la atac și la ieșirea din palisadă · altă variantă: un orc care îl recunoaște pe Vale (cere hotărârea ta).
- **Unchiul, la pod**: „Podul ăsta l-am trecut o singură dată, când m-am întors acasă. Mâncam un măr. Acum îi cer voie unui orc.” · înaintea luptei, ziua, dacă e în grup · `Assets/Scripts/Sat/TextePod.cs` · schimbat la pasul 5_02 (era „când am plecat la Strajă”, dar Straja e la răsărit de Baum, iar podul, la apus) · **de hotărât de tine, fără grabă**: de unde se întorcea · altă variantă: fără rând.
- **Vorbele din răgaz**: Elian, „Am lumină pentru unul singur, până se deschide poarta.” · unchiul, „Ăsta a fost gardul. Acum iese câinele.” · domnul Bram, „La cel mare nu te uiți la mâini, băiete. Te uiți la umeri.” · Finn, „Cel mare face cât doi, și nu e singur. Mai putem pleca, zic și eu.” · Vale, dacă a rămas singur, „Aud râul, apoi bârna porții, trasă încet.” · vorbește unul singur.
- **Ce am doborât rămâne doborât**: bariera căzută nu se mai ridică · panoul, cardul („Bariera e ruptă. În palisadă au rămas zdrobitorul și ai lui.”) și vestea de după înfrângere · altă variantă: garnizoana se reface.
- **Finn ia steagul garnizoanei**: „Pentru rege. Să nu zică nimeni că ne-am lăudat.” · vestea de după victorie și jurnalul · alte variante: îl ia Vale; îl ard pe loc.
- **În palisadă sunt merindele lor și „monede de-ale noastre, roase de atâtea mâini”** · aceeași veste · nu spune de unde le au.
- **Berta și steagul**: „Strângeți-l. Aici vin și de-ai lor, după bir.”, apoi o oală de tocană și trei halbe de bere, „din partea casei. Pentru pod.” · hanul din Rast, o dată · `Surse/Satuc/discutii.txt` · spune că orcii trec pe la han după bir · altă variantă: nu reacționează nimeni.
- **Lupii lasă blăni, mistrețul carne și piele, orcii monede** · pagina de victorie · `Assets/Scripts/Sat/Prada.cs`.
- **Negustorul din Baum și Berta cumpără blăni și piei, cu 3 monede** · „Mai mult nu dau nici pe a mea.”, „Bună de căptușit o manta.”, „Din asta ies două perechi de opinci.” · `Surse/Baum/dialoguri_prada.txt`, `Surse/Satuc/discutii.txt`.
- **Negustorul din Baum, după ce podul e liber**: „Se trece iar peste podul de piatră. De-acum îmi vine și mie marfa pe drumul mare.” · la „Ce mai faceți?” (înainte spunea și atunci că drumul e închis) · `Surse/Baum/dialoguri.txt`.
- **„Lecția unchiului”**, o misiune mică, și toate vorbele ei („bătătura unde o are un cosaș”, „Nu tare. Larg.”, „acum țăranul ajunge la doi”) · meniul unchiului, cartea și lecția · `Surse/Baum/dialoguri_lectie.txt`, `misiuni_baum.txt:249`, `Assets/Scripts/Sat/LectiaLuiRoderick.cs` · lecția e în joc și probată (pasul 2_03) · lecția e lângă lan, nu la gardul cu un singur manechin: „Trece de manechinul nostru și se oprește abia pe drumul de lângă lan: acolo a înfipt alte două, unul lângă altul.” · departe de Baum, fără lecție, cartea zice „Am plecat fără lecție. Manechinele mai așteaptă, în Baum.” · altă variantă: fără misiune, doar rândul din meniu.
- **„Manechin de paie”**, numele țintei din lecție · alte variante: „Manechin”, „Omul de paie”.
- **Cine pleacă fără lecție învață Tăietura largă după prima luptă câștigată**; cu unchiul în grup, i-o arată el · vestea de după luptă · altă variantă: n-o mai învață.

### Ce a rămas după runda întâi (pasul 2_04, 25 decembrie 2026)

Toate sunt propuse de Claude.

- **Unchiul, când îl chemi**: „Bine, băiete. Îmi iau sabia și plecăm când zici tu.” · meniul lui, după „Vino, unchiule.” · `Surse/Baum/dialoguri.txt` · altă variantă: „Bine. Pentru mama ta, nu pentru tine.”
- **Domnul Bram, când îl chemi**: „Atunci îmi strâng sculele. Pietrele de ascuțit și nicovala de drum vin cu mine, cea mare rămâne acasă.” · meniul lui, după „Veniți cu noi, domnule Bram.” · `Surse/Baum/dialoguri.txt` · nicovala de drum, mai mică, e cea cu care lucrează seara, la tabără (27 decembrie: înainte zicea că nicovala rămâne acasă, iar la plecare că a luat-o cu el) · altă variantă: „Bine. Dar focul din forjă îl sting eu.”
- **Frida, înainte de boier**: „Nu-s de vânzare. Dacă vreți unul, vorbiți cu boierul Dobromir, la conac. Dacă vă trimite el, e altă vorbă.” · țarcul din Rast · `Surse/Satuc/dar_animale.txt:120` · altă variantă: țarcul e gol până vorbești cu boierul.
- **Jurnalul**: „Frida ne-a dat zimbracul promis orcilor. I-am pus nume: Dâmb.”, „Bătrânul Odo ne-a dat un murg din grajdurile regelui: Zăbavă.” și „Boierul ne-a dat o scrisoare pentru rege, pecetluită cu ceară verde.” · `Surse/Satuc/dar_animale.txt:164`, `:225`, `:97`.
- **Retragerea de la pod**: „Ne tragem înapoi pe malul nostru, cu ce am luat. Bariera rămâne ruptă în urma noastră. Zdrobitorul stă în palisadă, cu poarta proptită.” · pagina luptei · `Assets/Scripts/Sat/TextePod.cs`.
- **După lupii de noapte**: „Restul nopții a trecut liniștit, iar acum se luminează de ziuă.” · pagina de victorie · `Assets/Scripts/Sat/Calatoria.cs`.

### Inventarul, magazinul și obiectele de poveste (pasul 2_07, 25 decembrie 2026)

Niciun nume și niciun fapt nou. Toate textele sunt propuse de Claude.

- **„Ce aveți de vânzare?”** · alegerea lui Vale la negustor, în locul câte unei alegeri pentru fiecare lucru · `Surse/Baum/dialoguri.txt:380` · deschide marfa · altă variantă: „Ce ați mai adus?”.
- **„Ce aveți azi, doamna Agnes?”** · alegerea lui Vale la tavernă · `Surse/Baum/dialoguri.txt:350` · altă variantă: „Ce e bun azi?”.
- **„Vrem mâncare pentru drum. Luați și blănuri?”** · alegerea de la Berta; deschide marfa ei, unde se și vinde · `Surse/Satuc/discutii.txt:86` · din 26 decembrie 2026 e una singură, în locul alegerilor „Avem blană de lup de vânzare.” și celelalte, care deschideau același ecran · altă variantă: „Ne trebuie ceva de drum.”.
- **„De la Kaia: a însemnat pe ea ce a văzut.”** · harta, la obiectele de poveste · `Assets/Scripts/Sat/ObiectePoveste.cs:34`.
- **„Pecetluită cu ceară verde. Pentru rege, la Altaris.”** · scrisoarea boierului, tot acolo · `Assets/Scripts/Sat/ObiectePoveste.cs:40` · cum o dă Dobromir în discuție; nu se poate citi.
- **„De pe palisada de la podul de piatră. Pentru rege.”** · steagul garnizoanei, tot acolo · `ObiectePoveste.cs:46`.
- **„Aici se adună ce ține de poveste.”** și **„Cheile, scrisorile și celelalte lucruri importante apar aici și nu se pot pierde.”** (din Actul 1) · aceeași pagină, cât e goală · `Assets/Scripts/Sat/FoileRucsacului.Poveste.cs`.
- **Cele două șei**: „Un zimbrac duce doi oameni într-o singură șa…”, „Un cal duce un om…”, cu „Zimbraci cresc la sătucul de la apus.” și „Caii regelui sunt la sătucul de la apus.” · cardurile de la „+6 locuri”, sub mouse, până primești animalele · `Assets/Scripts/Sat/Seile.cs`.
- **„Ce rămâne aici nu se mai poate lua.”**, **„Ce rămâne aici merge în cufăr.”**, **„Nu se mai pot lua.”**, **„Ce n-ai luat e în cufăr.”** · ecranul „De luat” · `Assets/Scripts/Sat/FoileRucsacului.Asteapta.cs`, `CufarulSat.cs` · altă variantă pentru prima: „Ce lași aici nu mai iei înapoi.”.
- **„Ce lași aici rămâne acasă, în Baum.”** · cufărul · `Assets/Scripts/Sat/FoileRucsacului.Cufar.cs`.
- **„Prețul e pentru o bucată.”**, **„Ca să vinzi, alegi un lucru din rucsac.”**, **„Acum n-are nimic de vânzare.”**, **„Negustorul nu cumpără așa ceva.”** · magazinul · `Assets/Scripts/Sat/FoileRucsacului.Marfa.cs`.
- **„Fiecare rămâne cu arma lui.”**, **„Fratele Elian nu o poate purta: fiecare rămâne cu arma lui.”** · o armă trasă pe altcineva · `Assets/Scripts/Sat/FoileRucsacului.Cutia.cs` · altă variantă: „Armele nu se schimbă între ei.”.

### Armele grupului (25 decembrie 2026)

Numele și rândurile sunt propuse de Claude, din ce spun Actul 1 și desenele. Se văd în inventar, la locul „Arma”, sub mouse și în stânga tăvii. Toate sunt în `Assets/Scripts/Sat/Echipamentul.cs:144–150`.

- **„Sabie de fier”**: „Din fierăria lui Bram. Cu ea l-a învățat Roderick pe Vale să lovească.” · Vale · din Actul 1: Roderick îl trimite după o sabie („Bram are în fierărie. Fără sabie, nu ne antrenăm.”), apoi îl învață; e aceeași sabie și în Actul 2 (decis de tine) · altă variantă a rândului: „De la Bram. Roderick zice că Vale o ține ca un țăran.”
- **„Sabie a Străjii”**: „A primit-o la șaisprezece ani, când a jurat la Straja Hotarelor.” · Roderick · din „Drumul trezirii”: „La șaisprezece ani am jurat și am primit sabia.” · alte variante: „Sabie veche”, „Sabia unchiului”
- **„Carte de rugăciuni”**: „Rugăciuni mai vechi decât biserica. Îi aprind lumina din palme.” · Fratele Elian · din „Lumina de la cimitir”: „Doar o rugăciune. Una mai veche decât biserica noastră.”, iar lumina iese „din carte și din palmele lui” · altă variantă: cristalul lui, dacă s-a întors la el (are desen în Actul 1)
- **„Topor cu două tăișuri”**: „Greu. Îl ține cu amândouă mâinile și îl ascute singur.” · Bram · din desenele lui de luptă; că și-l ascute, din „Pietrele de ascuțit vin cu mine” · alte variante: „Topor greu”, „Toporul fierarului”
- **„Cuțite de aruncat”**: „Trei, la curea, lustruite până strălucesc.” · Finn · din tunica lui („la curea, trei cuțite de aruncat”) și din scena zarurilor („cuțitul lui, lustruit până strălucește”)
- **„Arc lung”**: „La țintele de la casa mesagerilor, săgețile ei se strâng în mijloc.” · Tessa, doar dacă intră în grup; acum nu se vede · din discuția cu ea, la sătuc · altă variantă: „Arcul Tessei”

### Sătucul refăcut ca Baumul (pasul 3_01, 25 decembrie 2026)

Toate sunt propuse de Claude. Niciun nume nou.

- **Fântâna de la răscruce, cu semnul birului**: un stâlp gros cu belciug de fier, fâșii de pânză roșie și un răboj crestat „două câte două” · pe harta sătucului, la clic pe fântână · `Surse/Satuc/discutii.txt`, `discutie=fantana` · din planul sătucului (`_teste/revizie/date/satuc_plan.md`); se leagă de ce spune boierul mai târziu („Poșta plătește în zimbraci, doi pe an.”) · altă variantă: o fântână fără semn.
- **Seara, în sala hanului**: Odo mănâncă la masa cea lungă (19–21), Tessa își drege săgețile lângă vatră (19–22), cu alte prime replici · `Surse/Satuc/discutii.txt`, `grajdar_la_masa`, `arcasa_la_vatra`, `arcasa_ramas_la_vatra` · scrise de echipa imaginilor · altă variantă: aceleași vorbe ca ziua.
- **Cinci rânduri potrivite cu imaginile**: Berta „își șterge mâinile de șorț”; Frida „aruncă grăunțe în iarbă”, „cu o găleată de grăunțe pe braț” (ale ei, acum în `Surse/Satuc/dar_animale.txt`); „Caii sunt liniștiți.”; Odo „dă din cap, mai mult pentru el” · în același fișier.
- **Berta, despre Colm**: „Clatină din cap. „Acum e brumă în fiecare dimineață. Mesagerii nu întârzie niciodată.””, în loc de „Se uită afară, la brumă.” (dimineața e deja afară, în curte, iar în sală oblonul e închis) · discuția ei, la „Ce știți de Colm, mesagerul?” · `Surse/Satuc/discutii.txt`, `hangita` · scrisă la proba pasului.
- **„Ducem scrisoarea boierului la Altaris.”**, în loc de „O ducem la Altaris, la sfatul regelui.” (pe pergamentul din stânga nu se știa ce ducem) · misiunea „Scrisoarea boierului” · `Surse/Satuc/misiuni.txt` · scrisă la proba pasului.
- **Haina boierului Dobromir e albastră, cu găitane aurii și rombul regatului pe piept** (în anexa poveștii era verde), iar basmaua Fridei e albastru-cenușie · în imagini · ales la revizia de stil.
- **Cu ce chip spune fiecare**: Frida are lacrimi când vorbește de zimbracul promis orcilor, Dobromir e supărat când vorbește de bir, Tessa e tristă când vorbește de fratele ei și zâmbește doar dacă o iei cu tine · portretele din discuții · tabelul `chip=` de la sfârșitul lui `Surse/Satuc/discutii.txt`; la Dobromir și la Frida, la fiecare replică, în `Surse/Satuc/dar_animale.txt` · altă variantă: toți liniștiți.

### Salvarea (pasul 3_03, 25 decembrie 2026)

Niciun nume și niciun fapt nou.

- **„Am strâns tabăra. Până la Podul de piatră mai avem 1 zi și 1 oră de drum.”** · panoul „Pe drum”, când reiei cu „Continuă” un drum început · `Assets/Scripts/Sat/HartaSectorului.cs:806` · scris de Claude, la „noi”, ca restul drumului; nu adaugă nimic la poveste · altă variantă: fără panou, doar harta.

### Interfața drumului (pasul 3_04, 25 decembrie 2026)

Toate sunt propuse de Claude.

- **Finn, la lupi**: „Două rații pentru niște lupi? Îi duc eu de nas. O oră și sunt înapoi.” · pe alegerea lui, sub mouse · `Surse/Drum/evenimente.txt` · altă variantă: „Lăsați lupii în grija mea.”
- **Fratele Elian, la mistreț**: „Lasă-mă pe mine, Vale. E speriat, nu rău.” · la fel · altă variantă: „Nu scoateți armele. Încă nu.”
- **Finn, la căruță**: „Nu fur, Vale. Dar căruța asta nu mai e a nimănui. Lasă-mă să ciocănesc puțin.” · la fel · altă variantă: „Fundul ăsta sună a gol. Pot?”
- **Treptele convoiului**: „Avem vreme”, „Zilele se scurtează”, „Zile numărate”, „Pe muchie de cuțit”, „Tobele se aud”, „Ultimele zile”, „Sub ziduri” · cartonașul convoiului, la 60, 50, 40, 30, 20, 10 și 0 zile · `Assets/Scripts/Interfata/PlacaConvoiului.cs`
- **„Grupului îi trebuie cam 36 de zile de drum”** · același cartonaș · 10 zile până la Rast pe ocoliș (4 prin pod) și 26 de la Rast la Altaris
- **La oprire**: „Ne-am tras la marginea drumului, între lanuri. Până seara mai avem 7 ore.” · Vale povestește · `Assets/Scripts/Sat/Oprirea.cs`; în jurnal: „Ne-am întors din drum, spre Baum.”, „Am schimbat drumul: mergem spre Copacul mare.”
- **Pagina etapei**: „1 zi și 9 ore de drum, o noapte în tabără.”, „O luptă: 3 lupi cenușii.”, „Finn a căzut o dată.”, „N-am avut rații: ne-am culcat flămânzi.”, „Podul de piatră e liber: drumul mare e deschis.” · Vale povestește · `Assets/Scripts/Sat/Etapa.cs`, `TextePod.cs`

### Tabăra, „Pe rând, la foc” (pasul 3_05, 25 decembrie 2026)

Toate sunt propuse de Claude. Niciun nume și niciun fapt nou.

- **„Fiecare s-a odihnit la locul lui.”** · pagina „Seara”, când nimeni n-a avut altă treabă (altfel, din 26 decembrie 2026: „Vale și Finn s-au odihnit.”, „Roderick a rămas de strajă.”, „Elian a pregătit mușețelul pentru ceaiul de dimineață.”) · `Assets/Scripts/Sat/TaberaNoptii.Noaptea.cs:249–251` · altă variantă: „În seara asta, toți s-au odihnit.”
- **„Roderick a vegheat. Nicio fiară nu s-a apropiat.”**, **„Nimeni n-a vegheat, dar noaptea a fost liniștită.”** · pagina „Noaptea” · același fișier, `:208–208`.
- **„2 lupi se apropie de tabără. Roderick i-a văzut la timp: toți treji, cu armele în mână!”** · pagina „Noaptea”, când vin lupii și cineva e de strajă · `Assets/Scripts/Sat/TreburiTabara.cs:455` · înainte: „toți în picioare, cu armele în mână!”, dar în imagine stau pe saltele.
- **„Cum s-au trezit”**, **„Ziua, pe scurt”** („Gata de orice luptă”, „Gata de fiare”, „2 sunt flămânzi · întâi la cină”) · pagina „Dimineața” · `Assets/Scripts/Sat/TaberaNoptii.Noaptea.cs`, `:317`, `:453–472`.
- **Cuvintele de pe etichete și cartonașe**: „cruță rații”, „armuri întregi”, „monede, vești”, „curaj mâine”, „ceai de leac”, „n-are ce obloji”, „+1 încredere la fiecare”, „din 2 rații mănâncă 3, nu 2” · tabăra, seara · `Assets/Scripts/Sat/SocotealaNoptii.Vorbe.cs`.
- **„Kaia, Ember și Roderick se culcă flămânzi”**: în liste, Ember e numită ca unul din grup · tabăra și jurnalul · `Assets/Scripts/Sat/TreburiTabara.cs:245` · altă variantă: doar „Kaia”.

### Turul de probă după runda a treia (25 decembrie 2026)

Toate sunt propuse de Claude. Niciun nume și niciun fapt nou: patru rânduri care nu se potriveau cu ce se întâmplă în joc.

- **Scrisoarea boierului**: „Scrie în ea câte animale le-am dat orcilor și câți oameni am trimis spre capitală. Să judece el.” · Dobromir, la Rast, și în carte, la „Scrisoarea boierului” · `Surse/Satuc/dar_animale.txt:72`, `Surse/Satuc/misiuni.txt:10` · înainte: ce le dau orcilor ca să fie lăsați în pace și câți mesageri nu s-au mai întors · altă variantă: și numele celor trimiși.
- **Unchiul, după prima luptă fără lecție**: „Larg, băiete: când vin doi, o tragi prin amândoi. Ce nu ți-am arătat eu la manechin, ți-a arătat drumul.” · panoul „După luptă”, cu unchiul în grup · `Assets/Scripts/Sat/LectiaLuiRoderick.cs:65` · înainte: „Prin amândoi. […] ți-au arătat ăștia.”, dar prima luptă de pe drum e de obicei cu un singur mistreț.
- **Vale, singur, în același loc**: „nu mai împungea, tăia larg, cât pentru doi” · același fișier, `:66` · înainte: „prin doi deodată”.
- **Primul pas**: „Îi spun Fratelui Elian despre vis.” · pergamentul de sub monede și cartea · `Surse/Baum/misiuni_baum.txt:30` · înainte: „Îi spun Fratelui Elian.”, fără să spună ce.

### Capătul drumului și lecția (pasul 4_01, 25 decembrie 2026)

Toate sunt propuse de Claude. Niciun nume nou.

- **Unde se oprește jocul, deocamdată**: „Plecăm spre Altaris, înaintea convoiului. Deocamdată, jocul se oprește aici; călătoria rămâne salvată.”, cu „Mergi la meniu” și „(Mai rămânem la Rast.)” (până pe 26 decembrie, doar al doilea) · la Rast, pe „Drumul mare, spre apus”, după darurile boierului (sub mouse, drumul spune „Un clic: pornești spre Altaris.”; din 26 decembrie 2026, pe drum stă plăcuța „Spre Altaris”, înainte de daruri drumul spune „Pe jos e cale lungă. Întâi vorbim cu boierul despre cai.”, apoi ce mai e de luat („Întâi luăm calul de la grajduri.”) și, la urmă, „Întâi trecem iar pe la boier: a zis că are ceva de trimis.”, iar notița de sub monede spune „Din Rast, pe drumul mare, spre apus.”) · `Assets/Scripts/Sat/SatNavigare.cs`, `AiciSeOpreste`; `Surse/Satuc/satuc.txt`; `Surse/Baum/misiuni_baum.txt` · **sfârșitul adevărat al bucății de jucat îl hotărăști tu**: la plecarea din Rast sau după visul lucid.
- **Pictura plecării**: Vale și Finn pe zimbrac, Fratele Elian pe cal, în zori, spre munți · același loc, doar când pleacă exact ei trei · `Assets/Resources/Evenimente/mari/plecarea_din_rast.png`; cum e făcută, în `Surse/Revizie25dec/evenimente/README.md`.
- **Unchiul, despre lecție**: replica lui Vale cu cele două manechine de lângă lan e schimbată la „Lecția unchiului”, mai sus.
- **După o retragere de la pod**: „Ne tragem înapoi de la pod, cu ce am luat.” · pagina luptei · `Assets/Scripts/Sat/TextePod.cs` · înainte: „…înapoi pe malul nostru”, deși nu trecuseră podul.
- **La podul eliberat**: „Podul e liber: drumul mare e deschis. Până seara mai avem 9 ore și trei sferturi.”, cu „(Facem tabără aici.)” și „(Mergem mai departe.)” · un clic pe pod, când grupul e acolo · `Assets/Scripts/Sat/HartaSectorului.Foaia.cs`, `PopasLaLoc`.

### Interfața satului (pasul 4_02, 25 decembrie 2026)

Niciun nume nou. Toate textele sunt propuse de Claude.

- **Cine e fiecare, pe cardul lui**: „mama ta” (Miriam), „prietenul tău” (Finn), „unchiul tău” (Roderick), „preotul din Baum” (Elian), „din Străjerii Sălbăticiei” (Kaia), „fierarul” (Bram), „hangița” (Agnes, Berta), „vinde și cumpără” (Negustorul), „dă de lucru cu ziua” (Issem), „sora lui Finn” (Lina), „mama lui Finn” (Marta), „face poțiuni și leacuri” (Morwen), „joacă „Masa regelui”” (Hagen), „arcașa” (Tessa), „grăjdarul” (Odo), „crescătoarea de zimbraci” (Frida), „răspunde de poșta regelui” (Dobromir) · cardul de lângă om · `Surse/Baum/program.txt`, rândurile `cine=`.
- **„Nimeni aici la ora asta.”**, apoi unde e omul: „Fratele Elian citește pe scări, până la 23:00 (Biserica).” · o cameră goală · `Assets/Scripts/Sat/CineEUnde.cs` · altă variantă: „Acum nu e nimeni aici.”.
- **„Nimeni acum. Bram vine la 14:00.”** și, dacă omul pleacă până ajungi, **„Când ajungi, nu mai e nimeni. Bram vine la 14:00.”** · cardul unui loc gol · `Assets/Scripts/Sat/InterfataSat.Fisa.cs`.
- **„Unchiul e la biserică, domnul Bram la tavernă.”** · notița prinsă sus, între 12 și 14, cât mănâncă Bram · `Surse/Baum/misiuni_baum.txt`.
- **„Kaia și Ember vânează”**, în locul lui „sunt la vânătoare” (10–14), și **„Kaia și Ember dorm”** (23–05, după programul tău) · cardul pădurii · `Surse/Baum/program.txt`.
- **„Toată lumea doarme”** · cardul Marginii satului, între 23 și 5 · același fișier.
- **„poate veni cu tine până la sătuc”** · Roderick și Bram, în „Ziua de azi”, cât îi poți lua; după ore, unde îi găsești apoi: **„până la 12:00, apoi Taverna”** · `Surse/Baum/program.txt`, rândurile `azi=`, și `Assets/Scripts/Sat/AziInSat.cs` · altă variantă: „te poate însoți până la sătuc”.
- **„de ajutat la saci”, „de vânat”, „magazia orcilor”, „butoiul cu apă, pentru ploști”, „de pândit lângă gardul cailor”** · ce e de făcut la un loc · `Surse/Baum/program.txt`, rândurile `lucru=`.
- **„Nu știi încă ce e de făcut aici. Stai de vorbă cu oamenii.”** · „Ziua de azi”, la prima sosire în Rast · `Assets/Scripts/Sat/InterfataSat.Ziua.cs`.
- **„Așteptatul nu vindecă și nu alungă oboseala: pentru asta e patul.”** · „Ziua de azi” · același fișier · altă variantă: „Cât aștepți, nu te odihnești.”.
- **„După socoteala zilelor, convoiul orcilor a ajuns la Altaris.”** · ceasul, „Ziua de azi” și „Dormi”, dacă trec toate zilele · `Assets/Scripts/Sat/InterfataSat.Ziua.cs`, `InterfataSat.Dormi.cs` · nu spune nimic despre ce s-a întâmplat acolo.

### Inamicii cu reguli și loviturile anunțate (pasul 4_03, 25 decembrie 2026)

Niciun om, loc sau misiune nouă; doar nume de abilități și texte de luptă, propuse de Claude. Că fiecare orc are două abilități ai cerut tu.

- **Abilitățile noi**: Răcnetul (orcul), Zdrobirea (Zdrobitorul), Toporul zimțat (Aruncătorul), Toba (Toboșarul), Năvala (mistrețul) · lupta, pe fișa inamicului și pe pergament · `Surse/luptatori.txt` · alte variante: „Urletul”, „Ciocanul greu”, „Toporul cu dinți”.
- **Regula lupilor**: „Haită: simte sângele. Toți îl mușcă pe cel care sângerează; altfel, din față, îl sfâșie pe cel cu cea mai puțină viață. Ultimul rămas, rănit, fuge.” · fișa lor · `Surse/luptatori.txt`, rândurile `regula=`.
- **Regula mistrețului**: „Scurmă o rundă și își arată linia, apoi năvălește peste toți cei de pe ea. După aceea gâfâie o rundă.” · la fel.
- **Regula orcului**: „Îl caută pe cel care l-a rănit ultimul. După ce pierde jumătate din viață, răcnește o dată: +50% daune, două runde.” · la fel.
- **Regula Zdrobitorului**: „Ridică ciocanul și îl ține sus o rundă, apoi lovește primul om de pe fiecare linie. La tura de după, lovește un singur om.” · la fel.
- **Regula Aruncătorului**: „Ochește cu o rundă înainte, de fiecare dată pe altcineva. În cel fără armură aruncă Toporul zimțat, dar nu de două ori la rând.” · la fel.
- **„Ranchiună”**, orcul se întoarce spre cine l-a rănit · linia roșie și fișa lui · `Assets/Scripts/Interfata/InterfataLupta.Pregatite.cs` · altă variantă: „Răzbunare”.
- **„Ochit: Toporul zimțat”**, pe cine aruncă Aruncătorul la tura lui · fâșia de lângă cel ochit · același fișier.
- **„Lovitură pregătită”, „amânată”, „stricată”**, „Dă în gol”, „Gâfâie”, „Fuge” · deasupra inamicului · `Assets/Scripts/Lupta/LuptaPeRunde.cs`.
- **Prima lovitură pregătită**: „Vine abia la tura lui următoare, peste cei cu inel roșu. Până atunci îi poți muta sau apăra. O amână „Lovitura cu scutul” a lui Vale. O strică „Lumina orbitoare” a Fratelui Elian.” (rescris la pasul 5_02) · panoul mic, o dată în joc · `Assets/Scripts/Sat/Calatoria.cs` · altă variantă: „Își ia avânt. Lovește abia la tura lui: până atunci poți pleca de acolo, te poți apăra sau îl poți opri.”
- **După ce fuge lupul**: „Ultimul a luat-o la fugă.” sau, dacă era singur, „A luat-o la fugă.” · vestea de după luptă · `Assets/Scripts/Sat/Calatoria.cs`.
- **Lupul cenușiu**: „Vânează în haită și lasă răni care sângerează.” · fișa lui · `Surse/luptatori.txt` · înainte: „Atacă în haită: îi mușcă pe cei din față și uneori îi sfâșie, lăsând răni care sângerează.”
- **Mistrețul**: „Un mistreț sălbatic: aleargă drept înainte, cu colții în față.” · la fel · înainte: „Un mistreț sălbatic: se năpustește cu colții asupra celor din față.”

### Fiarele Aldariei, pe drum și în luptă (pașii 4_03 și 5_07, 26 decembrie 2026)

Fiarele le-ai ales tu. Numele, descrierile, regulile, întâmplările și vorbele sunt propuse de Claude. Fiecare vine pe drum o singură dată: pe ocoliș pot veni toate patru, pe drumul mare doar Sălămâzdra.

Pe drum:

- **Oamenii știu de fiare din poveștile vânătorilor**: „Vânătorii jurau că există.” (Fratele Elian), „Credeam că-s din povești.” (Finn) · „Un buștean în potecă”, „Ochi în ceață” · `Surse/Drum/evenimente.txt:134`, `:128` · altă variantă: sunt cunoscute de toți.
- **Titlurile întâlnirilor**: „Ochi în ceață”, „Un buștean în potecă”, „Bule în șanț”, „Stânca de pe podiș” · panoul fiecăreia · `Surse/Drum/evenimente.txt:128–150`.
- **Pietrosul a venit din Stepele Roșii, în urma orcilor**: „Ăsta a venit, pesemne, în urma orcilor.”; pe fișa lui, „O fiară din Stepele Roșii, cu plăci de piatră crescute în piele.”; la negustor, „Piatră roșie, din stepă. La noi nu se găsește.” · „Stânca de pe podiș”, fișa lui, discuția cu negustorul · `Surse/Drum/evenimente.txt:146`, `Surse/luptatori.txt`, `Surse/Baum/dialoguri_prada.txt` · altă variantă: nu se spune de unde a venit.
- **Unchiul Roderick a văzut pietroși de pe zidul Străjii** și i-a povestit lui Vale despre ei: „Doi, într-o iarnă. Treceau pe sub zid și se clătina apa în căni.”; „Vede prost, băiete, dar aude bine.” · „Stânca de pe podiș”, vorba de după · `Surse/Drum/evenimente.txt:146`, `:150`, `Assets/Resources/Drum/vorbe.txt:47` · altă variantă: îi știe doar din auzite.
- **Sălămâzdrei nu-i place focul**: Elian o ține departe cu o creangă aprinsă; ea urmărește oamenii prin șanț și scuipă · „Bule în șanț” · `Surse/Drum/evenimente.txt:140–144`.
- **Scorburarul mormăie când îi e foame**: „Orice mormăie așa e flămând”, zice Finn și îl momește cu pâine · „Un buștean în potecă” · `Surse/Drum/evenimente.txt:138`. În pictură moțăie, cu un ochi întredeschis; jurnalul spune la fel.
- **Vorbele de după**: Finn a numărat opt ochi unde erau patru; de azi bate cu bățul în fiecare buștean; ocolește și bălțile; se uită urât la fiecare piatră. Domnul Bram voia să se așeze pe scorburar · pe drum, în ziua întâlnirii, și în jurnal · `Assets/Resources/Drum/vorbe.txt:27–56`.

În luptă:

- **Numele de pe fișe**: „Lup de ceață”, „Scorburarul”, „Sălămâzdra”, „Pietrosul” · panoul F2 și fișa din luptă · `Surse/luptatori.txt` · alte variante: „Bușteanul viu”, „Salamandra de șanț”, „Fiara de piatră”.
- **Abilitățile lor**: „Mușcătura din ceață”, „Se pierde în ceață”, „Laba de scoarță”, „Se face buștean”, „Scuipatul”, „Coada”, „Izbitura”, „Bate pământul” · la fel.
- **Regula lupului**: „Începe lupta în ceață. Mușcă pe cine stă singur pe coloana lui, altfel pe cel mai slab. Rănit, se pierde iar în ceață și mușcă de acolo mai tare; rămas ultimul și rănit, fuge.” · fișa lui, „Pregătirea” · rândurile `regula=`.
- **Regula Scorburarului**: „Lovește drept în fața lui. Cu scoarța spartă, se face buștean, de cel mult două ori.” · la fel.
- **Regula Sălămâzdrei**: „Pe rând: scuipă pe cel mai din spate care n-are Otravă, apoi dă cu coada în cei din față.” · la fel.
- **Regula Pietrosului**: „Se ridică o rundă, bate pământul (cei din față și de la mijloc), apoi îl izbește pe cel care l-a lovit ultimul. Fără piatră și rănit, fuge.” · la fel.
- **La tura lor**: „se face buștean: scoarța se închide” și „Acum nu lovește. Otrava trece prin scoarță.”; „scuipă”; „dă cu coada”; „se ridică pe picioarele din spate”; „bate pământul”; „se pierde în ceață” și „Din ceață mușcă apoi cu 50% mai tare. Lumina îl găsește.”; „fuge” · panoul din mijloc · `Assets/Scripts/Lupta/Fiarele.cs`, `Assets/Scripts/Interfata/InterfataLupta.Fiare.cs`.
- **Starea „Ceață”**: „Următoarea lovitură trece prin gol · lumina îl scoate” · cardul stării · alte variante: „Ascuns”, „În ceață”.
- **Înainte de clic**: „Ceață: lovitura trece prin gol, apoi îl vezi iar”, „Lumina îl scoate din ceață, chiar dacă ratează” · pergamentul.
- **Deasupra lui**: „Prin gol”, „Se vede iar”, „Fuge” · `Assets/Scripts/Lupta/LuptaPeRunde.cs`.
- **„Urmează: …”**, ultimul rând de pe fișa unei fiare · `InterfataLupta.Fiare.cs` · altă variantă: „Acum pregătește: …”.

Ce rămâne de la ele:

- **Marfa**: „Blană de lup de ceață” („O blană lungă și subțire, de culoarea ceții.”), „Scoarță de scorburar” („O bucată de blană tare ca scoarța. Apa nu trece prin ea.”), „Glandă cu venin” („Din gâtul unei sălămâzdre, legată strâns la gură.”), „Placă de pietros” („O placă roșie de piatră, crescută în pielea unui pietros.”) · rucsacul · `Assets/Scripts/Sat/Ratia.cs:35–36`.
- **Ce zice negustorul când le cumpără**: „Lup de ceață? Am vândut o viață povești despre el, blană niciodată.”, „Asta nu-i lemn. E caldă pe dos.”, „Pune-o jos, Lightfinder. Încet.” · Baum · `Surse/Baum/dialoguri_prada.txt:22–32`.
- **Ce face Berta cu ele**: guler din blană, ușa pivniței bătută cu scoarță, venin pentru șobolani, plăci puse pe vatră, ca să țină căldura · hanul din Rast · `Surse/Satuc/discutii.txt:93–96`.

### Orcii noi (pasul 4_04, 25 decembrie 2026)

- **„Scutașul”**, orcul cu scutul mare · fișa lui și panoul de luptă, la pod, în palisadă, când vine și unchiul sau domnul Bram · `Surse/luptatori.txt` · alte variante: „Purtătorul de scut”, „Zidarul”.
- **„Vânătorul”**, orcul cu cap de lup și suliță · fișa lui, deocamdată doar în lupta de probă (F2); pe drum, și „un vânător orc” după luptă, de la pasul C2 · la fel · alte variante: „Sulițașul”, „Hăitașul”.
- **„Stegarul”**, orcul bătrân și chior, cu steagul · „Cel care duce steagul Craniilor Sângerii.”, pe fișa lui, doar în F2 · la fel · alte variante: „Purtătorul steagului”, „Bătrânul cu steagul”.
- **Abilitățile lor**: „Izbitura cu scutul”, „Pavăza”, „Sulița”, „La pândă”, „Toporul stegarului”, „Steagul sus” · la fel.
- **Regula Scutașului**: „Izbește cu scutul pe cineva din față și îl amețește. Când un orc de lângă el sau din spatele lui a pierdut jumătate din viață, îl păzește: primește el loviturile.” · fișa lui · `Surse/luptatori.txt`, rândurile `regula=`.
- **Regula Vânătorului**: „Împinge sulița prin doi de pe aceeași linie. Când n-are niciun orc în față, stă la pândă o tură din două: atunci răspunde loviturilor de aproape.” · la fel.
- **Cum arată, pe fișă**: „Un orc greoi, cu un scut mare, prins în fier.” și „Un vânător orc, în blană de lup, cu suliță lungă.” · `Surse/luptatori.txt`.
- **La tura lor**: „Scutașul își pune scutul în față” și „Până la tura lui, loviturile spre Orc 2 le primește el.”; „Vânătorul stă la pândă” și „Răspunde loviturilor de aproape cu Sulița.” · panoul din mijloc · `Assets/Scripts/Lupta/RegulaInamic.Orci.cs`, `Assets/Scripts/Interfata/InterfataLupta.Orci.cs`.
- **Înainte de clic**: „Îți răspunde cu Sulița”, „Dacă nu cade, îți răspunde cu Sulița”, „Nu-l mai păzește pe Orc 2”; când lovești doi deodată, „Vânătorul, dacă nu cade, îți răspunde cu Sulița” și „o primește și pentru Orc 2” · pergamentul · `InterfataLupta.Orci.cs` · alte variante: „Îți întoarce lovitura cu Sulița”, „Îl lasă pe Orc 2 fără scut”.
- **Când o lovitură a lor e pentru doi**: „Vale o primește și pentru Finn” · panoul din mijloc · `InterfataLupta.Orci.cs` · altă variantă: „Vale o ia și pe a lui Finn”.
- **„Pavăza cade”**, când Scutașul e amețit sau orbit · deasupra lui · `Assets/Scripts/Lupta/LuptaPeRunde.cs` · altă variantă: „Lasă scutul”.
- **Vânătorul poartă un cap de lup și doi iepuri la brâu**: spune că orcii vânează pe ocoliș, ca să hrănească garnizoana.

### Ce vine de pe drum, rana grea și vremea (pasul 4_05, 26 decembrie 2026)

Niciun om, loc sau misiune nouă: doar nume de stări și texte de luptă și de tabără, propuse de Claude.

- **„Oboseală”, „Rană grea”, „Curaj”, „Arme ascuțite”** · pe marginea panoului de luptă · `Assets/Scripts/Interfata/InterfataLupta.DePeDrum.cs` · alte variante pentru a doua: „Rană adâncă”, „Rănit greu”.
- **De unde vine fiecare**: „din strajă”, „de foame”, „din marșul de noapte”, „din noaptea nedormită” (la atacul de noapte al podului), „din povestea lui Roderick”, „de mâna lui Bram”, „dintr-o luptă trecută”, „a căzut în luptă” · cardul de la mouse, în luptă · `Assets/Scripts/Sat/TreburiTabara.cs`, `Assets/Scripts/Sat/Calatoria.cs`, `Assets/Scripts/Lupta/InLupta.cs`.
- **„a căzut, rană grea”** și **„Rană grea: −10 precizie și nu stă de strajă. Trece cu Oblojirea, cu o noapte în pat sau în 2 nopți.”** · pagina de după luptă; aproape la fel pe cardul feței de sus · `Assets/Scripts/Sat/TreburiTabara.cs`, `Assets/Scripts/Interfata/BaraGrupului.cs`.
- **„Răni grele: Vale și Finn. … O noapte la foc, cu Oblojirea lui Elian, ar schimba lupta.”** · panoul podului · `Assets/Scripts/Sat/TextePod.cs`.
- **„Cu o rană grea nu poate sta de strajă. Oblojirea lui Elian o închide.”** (la Kaia și Ember, „nu pot”) · tabăra, la străji · `Assets/Scripts/Sat/TreburiTabara.cs`.
- **„Elian a oblojit rănile tuturor; rana grea s-a închis: Vale.”** și **„Vale: rana încă e grea (−10 precizie, fără strajă).”** · seara și dimineața, la tabără · tot acolo.
- **În tabăra nouă**: „Rană grea: țintește mai prost.”, „Elian îi închide rana grea.”, „Își închide și rana lui.”, „cu rana grea, nu poate”, „închide rana grea”, „greu rănit” · fișa omului, cartonașele, „Noaptea, pe scurt”, pagina dimineții · `Assets/Scripts/Sat/` SocotealaNoptii.Vorbe.cs, TaberaNoptii.Panoul.cs, .Cartonase.cs, .Noaptea.cs.
- **„trec toate rănile”** · butonul „Dormi până dimineața”, când cineva are o rană grea · `Assets/Scripts/Sat/InterfataSat.Dormi.cs`.
- **Vremea**: „Nu se vede departe: −10 precizie la loviturile de la distanță.”, „Ploaia bate în ochi: −5 precizie la loviturile de la distanță.”, „Toarnă: −15 precizie la loviturile de la distanță, −5 la cele de aproape și −1 viteză la toți.” · semnul vremii, în luptă și în sat · `Assets/Scripts/Lupta/EfectVreme.cs` · înainte, „la toți”.

### Dimineața la tabără (pasul 4_05, 26 decembrie 2026)

Niciun cuvânt nou, doar imagini: ce face fiecare când se trezește, pe pagina „Dimineața”. Toate sunt propuse de Claude. Imaginile: `Assets/Art/Tabara/Foc/<cine>_dimineata.png`; perechile lor pe ploaie, `<cine>_dimineata_ploaie.png`.

- **Vale** își strânge cureaua cizmei, încă adormit, cu părul răvășit și pătura aruncată grămadă.
- **Fratele Elian** se roagă în genunchi, cu gluga pe cap și o **cădelniță mică de alamă** în față · după imaginea lui de dimineață din Actul 1 (`Fratele Elian dimineata.png`), unde umblă cu ea · fapt nou: o ia cu el la drum · altă variantă: se roagă fără ea.
- **Finn** se întinde și cască, cu pătura încă peste picioare.
- **Unchiul Roderick** e gata înaintea tuturor: ranița legată, pătura împăturită pătrat, sabia la brâu · obiceiul unui soldat bătrân.
- **Domnul Bram** își leagă basmaua la ceafă. **Platoșa pe care o repara seara e gata**, lângă el.
- **Tessa** își împletește coada · se vede doar dacă intră în grup.
- **Pe ploaie**, aceleași gesturi sub mantale: Elian n-are cădelniță, Bram își trage gluga peste basma, Tessa își leagă capătul cozii.

### Cartea lui Vale (pasul 4_06, 26 decembrie 2026)

Niciun om, loc sau misiune nouă: ce scrie Vale despre el și despre ceilalți. Faptele sunt din discuțiile care erau deja în joc și din hotărârile tale; cuvintele sunt propuse de Claude.

- **Vale, despre el**: „Am douăzeci și șase de ani și am visat un dragon: Osaryon, dragonul primordial al morții. M-a trimis la Altaris, să le spun celor de acolo de convoiul orcilor. Alor mei le-am zis doar că am visat. Restul stă aici, în carte.” · cartea, Grup · `Assets/Scripts/Sat/CarteaJocului.Omul.cs:29`
- **Vale, despre el, înainte să vorbească cu Fratele Elian**: la fel, dar se încheie cu „Întâi vorbesc cu Fratele Elian: el ar ști ce înseamnă un vis ca ăsta.” · cartea, Grup, doar la început · `Assets/Scripts/Sat/CarteaJocului.Omul.cs:41`
- **Vale, despre ceilalți cinci**: Elian „E și magul satului. Cercul Luminii l-a trimis la Baum acum câțiva ani, să aștepte o trezire. A găsit-o la mine.”; Finn „A furat ca să-și țină în viață mama și sora…”; Roderick „…Nu mai bea…”; Bram „…satul are nevoie de fierar.”; Kaia „Din Străjerii Sălbăticiei…” · cartea, Grup · `Assets/Scripts/Sat/CarteaJocului.Omul.cs:30` · înainte: fișele lor de luptători.
- **Despre Elian și Finn, înainte de prima discuție cu ei**: „E și magul satului. Cercul Luminii l-a trimis la Baum acum câțiva ani. Dacă știe cineva ce înseamnă un vis ca al meu, el e.”; „A furat ca să-și țină în viață mama și sora. Acum sunt bine amândouă.” · cartea, Grup, doar la început · `Assets/Scripts/Sat/CarteaJocului.Omul.cs:42`
- **„Până aici”**, prima pagină a jurnalului: „Mă cheamă Vale Lightfinder și sunt din Baum, un sat de plugari de la marginea regatului.” · „Primăvara trecută au venit orcii. Oamenii satului le-au ieșit înainte la copacul mare. Douăzeci și trei n-au mai venit acasă. Printre ei, tata.” · „O jumătate de an am plătit taxa și ne-am uitat în pământ. Apoi ne-am ridicat: Fratele Elian, Finn, Kaia, unchiul Roderick, domnul Bram și eu. De câteva zile, poarta e iar a noastră.” · „Dar nu cu mult înainte am văzut de pe deal, noaptea, cu Kaia, un convoi al orcilor trecând pe drumul mare, spre capitală. Merge încet, dar merge.” · `Assets/Scripts/Sat/CarteaJocului.Jurnal.cs:27`
- **Titlurile din jurnal**: „De la Baum la Rast” (`Assets/Scripts/Sat/Etapa.cs:89`), „Sfârșit de etapă”, „Pagina etapei ›” · cartea, Jurnal · `Assets/Scripts/Sat/CarteaJocului.Jurnal.cs:319`
- **În jurnal și pe pagina etapei**, Vale le zice „unchiul Roderick” și „domnul Bram”, nu pe nume: „Unchiul Roderick și domnul Bram s-au întors la Baum.” · cartea, Jurnal · `Assets/Scripts/Sat/JurnalulDrumului.cs:41`
- **Vestea unui pas**: „Pas nou: …” („De făcut: …” când pasul de acum a rămas același), „Misiune nouă: …”, „Misiune terminată.” · jos, pe ecran · `Assets/Scripts/Sat/VesteaPasului.cs:166`
- **Ce s-a făcut, în misiunile din Rast**, spus acum la trecut, ca în Baum, cu ce era deja în discuții: „Boierul ne-a dat scrisoarea.”; „Colm a plecat după seceriș. Berta zice că mesagerii nu întârzie niciodată.”; „Pe tabla mesagerilor, cineva a zgâriat: „Pândesc la al doilea vad.””; „La gardul cailor am găsit urme de cizme și o săgeată cu pene negre.”; „I-am spus Tessei ce am aflat.”, „I-am spus Bătrânului Odo de urme și de săgeată.” · vestea pasului și cartea, Misiuni · `Surse/Satuc/misiuni.txt:12–28` · înainte: „Primim scrisoarea boierului.”, „Citim tabla mesagerilor…”, la prezent, deși erau făcute.
- **Sub o misiune, în carte**: „Arată pe hartă ›”, „Arată pasul ăsta pe ecran ›”, „Pasul ăsta se vede pe ecran, sub monede.” · cartea, Misiuni · `Assets/Scripts/Sat/CarteaJocului.cs:337`
- **Lămuririle**: „Șansa să nimerească, din 100. Eschiva țintei se scade din ea.”, „Fiecare noapte fără mâncare îi ia 3 viață, iar de la a doua la rând e și obosit. Trece cu o rație.” și celelalte · cartea, Grup și Abilități · `Assets/Scripts/Sat/CarteaJocului.Omul.cs:200`

### „Pregătirea”, înainte de luptă (pasul 4_07, 26 decembrie 2026)

Niciun om, loc sau misiune nouă: doar textele ecranului, propuse de Claude.

- **„Pregătirea”**, **„Începe lupta”**, **„Cine te așteaptă”** (la pod: „Cine te așteaptă: valul 1 din 2”) · pe câmpul de luptă, înaintea primei runde · `Assets/Scripts/Interfata/InterfataLupta.Asezarea.cs` · alte variante: „Formația”, ca în Actul 1, sau „Așezarea”; „La luptă”; „Inamicii”.
- **„Un clic pe un aliat, apoi pe locul nou, sau trage-l acolo.”** (când ești singur: „Un clic pe locul de unde vrei să lupți.”), **„Lângă fiecare loc: câte dintre abilitățile lui merg de acolo.”** · tot acolo.
- **„De aici merg toate.”**, **„Din față, jos, merg 2 din 3.”**, **„Din spate, sus, nu merge niciuna.”** · deasupra butoanelor · tot acolo.
- **„„Tăietura largă” nu e încă învățată.”**, **„Trebuie să rămână cel puțin una activă.”**, **„Are deja 4 active: scoate întâi una (un clic pe ea).”** · cartea, la „Abilități” · `Assets/Scripts/Lupta/AbilitatiActive.cs`.

### Începutul și economia din Baum (pasul 4_08, 26 decembrie 2026)

Niciun om nou și nicio misiune nouă; un singur nume de loc, „Butoiul cu apă”, și un pas nou în misiunea principală. Replicile sunt scrise de Claude, în `Surse/Baum/dialoguri.txt`, la rândul scris.

- **Patru cartoane înaintea camerei**, cu glasul lui Vale: satul și drumul până la capitală, primăvara cu orcii („Douăzeci și trei n-au mai venit acasă. Printre ei, tata.”), convoiul văzut de pe deal, ziua lui („în unii oameni se trezește darul dragonilor. În cei mai mulți nu se trezește nimic.”) · pe negru, la „Joc nou” · `:57–60` · faptele sunt din Actul 1; nimic din vis · alte variante: glasul cronicii din Actul 1; trei cartoane, fără cel cu tata; fără cartoane.
- **Elian vine cu Vale**: „Strânge și pentru mine. Merg cu tine, Vale. La Cerc te duc eu.” · sfârșitul discuției despre vis · `:100` · altă variantă: „Te duc eu la ei.”, cum era. Nu mai spune el că vine și Finn; spune în schimb de unde vin merindele (`:99`).
- **Kaia nu știe dacă vine și Finn**: „Iar dacă vine și Finn, ai grijă de el: e mai curajos decât e bine.” · sfârșitul discuției cu harta · `:167` · înainte: „Și ai grijă de Finn”, cu Finn încă neîntrebat.
- **Discuția cu Finn**: Vale îi spune „Am făcut douăzeci și șase de ani. Și am visat un dragon.”, nu și că dragonul i-a vorbit; Finn înțelege („Trezirea. La tine.”) și se oferă singur: „Un oraș mare are multe lacăte, Vale. Cineva trebuie să ți le deschidă.” · `:222–247` · vorba cu lacătele era în joc, spusă de Elian · altă variantă: Finn află de la Elian.
- **„Nu trebuie să vii, Finn.” / „N-am întrebat dacă trebuie.”** · la fel · `:233`, `:240`.
- **Finn te trimite la mama lui**: „Vorbește și cu mama înainte să plecăm: sigur vrea să ne pună ceva pentru drum.” · la fel · `:245` · **Linei încă n-a apucat să-i spună**: „Lina o să vrea să vină cu noi. Îi promit o pană de pajură de la Altaris, poate scap.” · `:259`.
- **Pas nou în „Drumul”**: „Vorbesc cu Finn despre plecare.”, apoi „Finn vine cu mine. N-a trebuit să-l rog.” · cartea · `Surse/Baum/misiuni_baum.txt:51–52`.
- **Vale nu pleacă fără cei doi** · gândul de la „Pornește” · `:541–548` · altă variantă: se alătură singuri la plecare.
- **Cine află de plecare, și când**: Marta vede singură („Finn vine cu tine. Se vede pe fața ta, Vale. Să meargă: lingura lui rămâne pe masă.”) și dă tocana; Lina întreabă („Finn merge cu tine departe, departe? Pe bune?”), iar până atunci te cheamă la joacă („Eu sunt cavalerul. Tu ești orcul!”, din Actul 1); Hagen dă berea după harta Kaiei; unchiul și domnul Bram pot fi chemați după Elian și Finn · `:277`, `:315`, `:423–471` · înainte: oricând.
- **Marta nu mai tușește** și spune unde e Finn dimineața · `:442–446`.
- **Mama spune ce e o rație**: „O pâine și o ploscă: atât îi trebuie unui om pe zi, la drum.” · `:230`; **butoiul cu apă** din bucătărie dă două ploști pe zi · `:478–491` · altă variantă: fântâna din piață.
- **Cum plătește satul**: Issem, „Anul ăsta nu mai pleacă nimic la poartă, așa că plătesc cum se cuvine.” · `:411`; morarul, în monede: „Înainte, monedele astea plecau la poartă. Acum le pot ține.” · `:505–508`.
- **Issem rămâne fără Finn**: „Rămân fără cel mai iute secerător. Să vă țină Dumnezeu pe amândoi, băiete.” · `:403` · felul lui de a vorbi e din Actul 1.
- **Negustorul are doar pâine și apă**: „Restul a plecat cu orcii, pe drumul mare.” · `:364`; trimite la moară după monede · `:377`. **Agnes** ține deschis după ce el strânge taraba „la opt” · `:347`.
- **La magazia de la poartă** au rămas două bucăți de carne friptă și bere cât pentru o halbă · `:514` · înainte: mai multe.
- **Pe potecă sunt urme de lupi**, cu gheare, cum sunt pictate: „Unde umblă ei, e și vânat.” · vânătoarea din pădure · `:528`, `:531` · înainte: „urme de căprior”; căpriorul prins a rămas.
- **Merindele, după desenele lor**: „O halbă de bere de la tavernă.”, „O cană de lapte proaspăt.”, „Un castron de tocană cu orz.”, „O pulpă friptă, rumenă pe margini.” · rucsacul · `Assets/Scripts/Sat/Ratia.cs:25–31`; Hagen: „Ia halbele astea de bere.” · `Surse/Baum/dialoguri.txt:471` · la apă a rămas „ploscă”, deși desenul e o sticlă.

### A doua citire a ecranelor (pasul 5_02, 26 decembrie 2026)

Niciun nume nou și nicio misiune nouă. Vorbe scrise de Claude:

- **Berta, despre pansamente**: „Pânză de in, fiartă. La drumul mare, mereu îi trebuie cuiva.” · după ce cumperi unul, la hanul din Rast · `Surse/Satuc/discutii.txt`.
- **Berta, despre poțiunile de viață**: „Le lasă mesagerii zălog, când n-au cu ce plăti patul. De o vreme nu mai vine nimeni după ele.” · la fel · `Surse/Satuc/discutii.txt` · spune, pe ocolite, că mesagerii nu s-au mai întors, cum se știe deja la Rast.
- **La moară, a doua oară în aceeași zi**: „Sacii de azi sunt cărați. Înăuntru se aude doar piatra morii.” · `Surse/Baum/dialoguri.txt`, `moara_azi`.
- **Pe potecă, a doua oară în aceeași zi**: „Am vânat azi aici. Până mâine, niciun căprior nu mai calcă pe poteca asta.” · `Surse/Baum/dialoguri.txt`, `vanatoare_azi`.
- **Răgazul de la pod**: „Răgaz: fiecare are o tură. Poți folosi un obiect, vindeca pe cineva sau schimba locul. Cu „Fugi” te retragi cu prada.” · între cele două valuri · `Assets/Scripts/Sat/TextePod.cs`.
- **Sub scena în care unchiul îl învață pe Vale**: „Ai învățat Tăietura largă: îi atinge pe amândoi inamicii din față.” · după prima luptă cu doi în față, fără lecție · `Assets/Scripts/Sat/LectiaLuiRoderick.cs`.

### Nopțile hărților (pasul 5_04, 26 decembrie 2026)

Niciun nume și niciun text nou. Propus de Claude, doar în imagini:

- **Cine are lumină noaptea, pe hărți**: castelul de pe stâncă e stins; Fortul Străjii are lumină în curte; în Stepele Roșii ard două focuri ale orcilor; mina din Kor lucrează și noaptea · `Surse/Sector7/sector.txt`, `Surse/Aldenor/aldenor.txt`.

### Ocolișul și convoiul (pasul C3 al turei de noapte, 26 decembrie 2026)

Niciun om nou și nicio misiune nouă. Numele, textele și cifrele sunt propuse de Claude.

- **Vadul** · loc nou pe hartă, cu foaie și imagine, și un panou când ajungi · `Surse/Sector7/sector.txt:116`, `Surse/Drum/evenimente.txt:222` · vadul e pictat pe hartă · altă variantă: doar un punct al drumului, fără foaie.
- **Vadul nu se trece toamna**: „apa vine repede, umflată de ploi” · același panou · e pricina pentru care ocolișul trece pe la podul ars, deși de pe drumul mare pleacă o răscruce spre vad · altă variantă: vadul păzit sau stricat.
- **Vadul se trece după ce podul e liber** (28 decembrie 2026; trecerea, cerută de autor; condiția, propusă de Claude și **hotărâtă de autor: „Da, rămâne”**; vorbele, propuse de Claude): „Apa a mai scăzut: acum vine până la genunchi, și se trece.” · foaia vadului și panoul lui · `Surse/Sector7/sector.txt` (`sector_loc_dupa=vad`), `Surse/Drum/evenimente.txt` (`loc_vad_scazut`) · alte variante: deschis de la început (al treilea drum spre Rast, care ocolește garnizoana) sau doar călare.
- **Kaia a scris pe hartă lângă trei locuri**: la Podul ars, „Bârna ține. Treceți pe rând.”; la castel, „Văzut de peste apă. Nici fum, nici lumină.”; la vad, „Apă mare. Toamna nu se trece.” · foile lor · `Surse/Sector7/sector.txt:114`, `:104`, `:116` · altă variantă: fără însemnări.
- **Stâna de sub poartă** · panou pe ocoliș: oi în țarc, doi câini, o colibă „cu ușa proptită pe dinafară”; ciobanul nu se vede; „Data trecută, țarcul era gol.” (în Actul 1, Vale și unchiul n-au întâlnit pe nimeni aici) · `Surse/Drum/evenimente.txt:199` · Vale ia lapte și lasă două monede sub ștergar · alte variante: „Stâna Corwinilor”, cu bătrânul din anexă (2.4); stâna părăsită.
- **Muchia dealului** · panou pe ocoliș, de unde se vede drumul de mâine; din 28 decembrie 2026 nu mai e loc pe hartă, vine când drumul trece pe acolo · `Surse/Drum/evenimente.txt`, `loc_muchie` · altă variantă: fără nume.
- **Castelul de pe stâncă**: „Nu iese fum pe niciun horn și nu flutură niciun steag.”; poarta e închisă și nu răspunde nimeni · panou pe ocoliș · `Surse/Drum/evenimente.txt:216` · nu se spune al cui e și nici dacă e gol: rămâne de hotărât de tine · variantele din anexă (2.8): gol, cu nouă nume scrise lângă vatră; un străjer rămas la fereastră.
- **Unchiul are frânghia în sac**, cea cu care a trecut cu Vale în Actul 1 · o alegere la Podul ars, doar cu el în grup · `Surse/Drum/evenimente.txt:179` · altă variantă: frânghia cumpărată în Baum.
- **La Copacul mare nu mai e steagul** (l-a scos unchiul în Actul 1): „au rămas lame ruginite și un scut” · `Surse/Drum/evenimente.txt:172` · imaginea din foaia locului îl mai arată; cea din panou, nu.
- **Popasurile locurilor**: „La bârna arsă”, „Sub stână”, „Casa surpată”, „Pe creasta vântului”, „Sub zidul castelului”, „La vad”, „La marginea pădurii” · titlul taberei, panoul de la sosire, jurnalul, flăcările de pe hartă · `Surse/Sector7/sector.txt:224–230` · numele din anexă erau: „La podul ars”, „Curtea castelului”, „Unde tace pădurea”, „Marginea lanurilor”.
- **Popasurile trase după teren**: „Poiana cu ferigi”, „Urme proaspete”, „Lângă pârâu”, „La doborâtură”, „Lângă izvor”, „Zidul vechi”, „Scobitura din stâncă”, „Sub copacul singuratic”, „Câmp deschis”, „Vatra veche”, „La căpițe”, „În dosul gardului viu” · la fel · `Surse/Sector7/sector.txt:231–242`.
- **Casa surpată**: „Aici a stat unchiul de strajă cât am dormit eu.” · popasul ei · `Surse/Sector7/sector.txt:226` · „obișnuință veche” e vorba lui din Actul 1 (`drumul_trezirii`), pusă aici cu bună știință, ca și vatra făcută între ziduri (`Surse/Drum/evenimente.txt:205`).
- **Lemnul ars căzut din pod ține focul o noapte** · popasul „La bârna arsă” · `Surse/Sector7/sector.txt:224` · din anexă (1.7).
- **„Vatra veche”**: „cineva a lăsat un braț de lemne uscate pentru cel care vine după el” · `Surse/Sector7/sector.txt:240`; și grupul lasă lângă vatră lemnele pe care nu le poate duce (raportul nopții) · seamănă cu „Vatra mesagerilor” din anexă (1.10), care e mai târziu pe drum.
- **Pe dealuri e un zid vechi de piatră**, „ridicat de cineva demult” · popasul „Zidul vechi” · `Surse/Sector7/sector.txt:236` · zidul e pictat în drumul de podiș.
- **Treptele convoiului**: „Avem vreme”, „Zilele se scurtează”, „Zile numărate”, „Pe muchie de cuțit”, „Tobele se aud”, „Ultimele zile”, „Sub ziduri” · cardul plăcuței, cartea · `Assets/Scripts/Sat/Convoiul.cs:24–40` · alte variante: după anotimp („Frunza căzută”, „Miros de zăpadă”) sau după drumul convoiului („La jumătatea drumului”, „În vederea zidurilor”).
- **Vale ține socoteala zilelor convoiului**: la 40, „Convoiul e aproape la jumătatea drumului.”; la 30, „Cam cât ține drumul până la capitală, fără nicio oprire.”; la 20, „Oricât am goni, convoiul ajunge primul.”; la 10, „Convoiul e pe ultima bucată de drum.” · câte o veste la fiecare treaptă, citită o dată · același loc.
- **Podul căzut întârzie convoiul cu două zile**: „Pe el le veneau din urmă carele și veștile.” · vestea de după pod · `Assets/Scripts/Sat/Convoiul.cs:48` · direcția e aleasă de tine, cifra e din propunere, pricina e cea din anexă (3.9): convoiul e departe, în față, deci îl încetinește lipsa carelor cu merinde · variante: fără zile câștigate; altă pricină.
- **Când se împlinesc zilele**: „Dacă socoteala a fost bună, convoiul orcilor e sub zidurile capitalei. N-am ajuns înaintea lui.”; în carte, „După socoteala zilelor, asediul a început.”; sub monede, „Mergem oricum, pe drumul mare, spre apus.” · `Assets/Scripts/Sat/Convoiul.cs:40`, `Surse/Baum/misiuni_baum.txt:139` · jocul merge mai departe; ce se schimbă la capitală rămâne al tău.
- **Vorbe noi pe drum despre convoi**: Fratele Elian (6), Finn (7), Roderick (4), Bram (1) · `Assets/Scripts/Sat/Convoiul.cs:57–74` · toate sunt ciorne.
- **De pe marginea drumului**: „Vreascuri uscate”, „Un izvor”, „Sunătoare” (Fratele Elian face din ea un pansament), „Hribi” (merinde noi, „Ciuperci”), „Ceva lucește în șanț” (Finn găsește o pungă pierdută) · drumul de aproape · `Assets/Scripts/Sat/DrumulDeAproape.Margine.cs:20–24`, `Assets/Scripts/Sat/Ratia.cs:28`.
- **Finn la Podul ars**: „trece bârna în patru labe și zice că așa trec și pisicile” · `Surse/Drum/evenimente.txt:180`.
- **Foaia Rastului, după ce ajungi**: „un han, grajduri și pășuni pentru cai și zimbraci. De aici plecau mesagerii regelui spre Altaris.” · pagina de la sosire și foaia lui de pe hartă · `Surse/Sector7/sector.txt:111` · în locul rândului care spunea la câte zile e de Baum, pe un drum abia făcut · altă variantă: textul dinainte.

### Întâmplări noi, vremea și vorbele de pe drum (pasul C2 al turei de noapte, 26 decembrie 2026)

Niciun om cu nume, niciun loc și nicio misiune nouă. Titlurile, textele și cifrele sunt propuse de Claude.

- **Titlurile celor zece întâmplări**: „Fier în frunze”, „Fagul căzut”, „Apa de după cot”, „Fum printre copaci”, „Foc în miriște”, „Drumul spre casă”, „Tălpile lui Finn”, „Merinde ude”, „Ceață deasă”, „Rupere de nori” · panoul fiecăreia · `Surse/Drum/evenimente.txt:80–158` · alte variante: „Dinți de fier”, „Poteca închisă”, „Hoitul din pârâu”, „Focul vânătorilor”, „Miriștea aprinsă”, „Cei care se întorc”, „Finn rămâne în urmă”, „Pâinea udă”, „Poteca pierdută”, „Potopul”.
- **Capcanele vânătorilor orci au rămas prin păduri și pe dealuri**, cu craniul bătut pe arc, ca în Actul 1 · „Fier în frunze”, sigur pe ocoliș · `Surse/Drum/evenimente.txt:80` · alte variante: gropi cu țepi; capcane puse de oameni.
- **Doi vânători orci mai umblă prin pădure după eliberarea Baumului**, cu foc mic și iepuri la cracă · „Fum printre copaci”, sigur pe ocoliș · `Surse/Drum/evenimente.txt:97` · alte variante: o tabără părăsită, cu vatra rece; un singur orc, rănit.
- **Kaia îl previne pe Vale**: „Fiare, pe acolo, și capcanele vânătorilor orci. Uitați-vă pe unde călcați.” (era „Doar fiare, pe acolo.”) · discuția cu ea, la „Și dacă nu trecem pe la pod?” · `Surse/Baum/dialoguri.txt:161` · altă variantă: „Fiare, pe acolo, și vânătorii orcilor, cu capcanele lor.”
- **O căprioară moartă în pârâu, cu o săgeată cu pene negre**, ca ale vânătorilor orci din Actul 1 · „Apa de după cot” · `Surse/Drum/evenimente.txt:92` · altă variantă: fără săgeată.
- **Lângă drumul mare trăiesc și muncesc oameni**: ard miriștea și au de dat pâine și lapte · „Foc în miriște” · `Surse/Drum/evenimente.txt:103` · altă variantă: foc de la un trăsnet, fără oameni.
- **Doi bătrâni se întorc la casa lor**, fiindcă au auzit că la Baum nu mai sunt orci; casa are „acoperișul căzut pe jumătate” și o fântână · „Drumul spre casă”, sigur pe drumul mare · `Surse/Drum/evenimente.txt:109` · alte variante: o familie cu un copil; să se spună și unde au stat ascunși (n-am spus).
- **Finn are „tălpile numai bășici sparte” și zice: „Mie mi-a fost frig toată viața.”** · „Tălpile lui Finn”, „Merinde ude” · `Surse/Drum/evenimente.txt:115`, `:124` · altă variantă: talpa ruptă a cizmei lui Vale.
- **Finn: „De la orci nu se cheamă furat.”** Promisiunea făcută Linei rămâne întreagă · „Fum printre copaci”, alegerea lui · `Surse/Drum/evenimente.txt:100` · altă variantă: Finn doar le abate atenția, fără să ia nimic.
- **Genunchiul lui Roderick vestește ploaia**: „Mă ține genunchiul. Vine ploaia.” · pe drum, cu trei ore înainte, și pe pagina de dimineață a taberei („Roderick își freacă genunchiul: spre dimineață a început să plouă mărunt.”) · `Assets/Resources/Drum/vorbe.txt:193`, `Assets/Scripts/Sat/VremeaDrumului.cs:171` · alte variante: umărul; doar Finn, „Miroase a ploaie, să știți.”
- **Obiceiuri ale Străjii**: obielele legate strâns, „fără nicio cută”; marșul pe ploaie „Unul în urma altuia. Mâna pe umărul celui din față.”; „Pe ceață nu strigi. Fluieri.” · „Tălpile lui Finn”, „Rupere de nori”, o vorbă pe ceață · `Surse/Drum/evenimente.txt:119`, `:162`, `Assets/Resources/Drum/vorbe.txt:226`.
- **Roderick ține drumul după mușchiul copacilor**, care „crește spre miazănoapte” · „Ceață deasă” · `Surse/Drum/evenimente.txt:156`.
- **Fratele Elian oblojește fără lumină**: un ceai amar din coajă de salcie, un genunchi legat, tălpi unse cu seu; în fața străinilor, nimic din palme · `Surse/Drum/evenimente.txt:95`, `:112`, `:118` · altă variantă: lumina lui, la vedere.
- **După luptă lui Elian îi tremură mâinile, „De oboseală, Vale. Nu de frică.”; despre lumina lui zice: „Eu doar o țin.”** · vorbe pe drum · `Assets/Resources/Drum/vorbe.txt:61`, `:81` · altă variantă: „Lumina cere mai mult decât dă” (ar fi fost o regulă a magiei; am ocolit-o).
- **Elian se roagă în fiecare dimineață și îl pune și pe Finn în rugăciune**; într-o dimineață, primul, fără să spună de ce · vorbe pe drum · `Assets/Resources/Drum/vorbe.txt:146`, `:150` · altă variantă: doar prima, fără urmare.
- **Bram**: din arcurile capcanelor „scoteam trei cuțite”; „Fierul uns nu ruginește, băiete.”; îi bate lui Finn încă o gaură la curea · vorbe pe drum · `Assets/Resources/Drum/vorbe.txt:21`, `:136`, `:118`.
- **Roderick**: despre Miriam, „Maică-ta a ținut casa aia cu orcii la poartă.”; doarme „Cu un ochi. Celălalt a stat de strajă.”; îl învață pe Finn să arunce „din încheietură”; înainte de pod îi zice lui Vale „Orcul n-are răbdare. Tu să ai.” · vorbe pe drum · `Assets/Resources/Drum/vorbe.txt:178`, `:162`, `:85`, `:93`.
- **Vale nu s-a uitat în urmă de când a pornit**; Elian s-a uitat și pentru el · `Assets/Resources/Drum/vorbe.txt:166`.
- **Elian duce în sac cărți pe care n-a putut să le lase; Bram, nicovala lui de drum** (cea de la tabără) · `Assets/Resources/Drum/vorbe.txt:182` · altă variantă: Elian duce tămâie și lumânări.
- **Cum își vorbesc cei care nu și-au vorbit în Actul 1**: Roderick îi spune lui Elian „părinte”, cu „tu”; Elian le spune pe nume lui Roderick, lui Bram și lui Finn; Bram îi spune lui Elian pe nume; Finn îi spune lui Bram „Domnule Bram”, iar lui Roderick îi vorbește cu „dumneavoastră”, fără nume; Roderick și Bram își spun pe nume · toate vorbele · `Assets/Resources/Drum/vorbe.txt:20–187` · alte variante: Finn către Roderick, „domnule Roderick”; Roderick către Elian, pe nume.
- **Vremea toamnei**: „S-a lăsat ceața.”, „A început să plouă.”, „S-a rupt cerul și a plouat cu găleata.” · se schimbă în zori, la amiază și seara; ceața și ruperile de nori vin doar dimineața · jurnalul, pagina de dimineață · `Assets/Scripts/Sat/VremeaDrumului.cs:126–129`, `:174–177` · alte variante: o singură vreme pe zi; vreme care se schimbă oricând.
- **Merindele de la călător**: „Pâinea e tare, dar ține la drum.” · „Un călător” · `Surse/Drum/evenimente.txt:56` · înainte: „dar ajunge pentru o zi”, ceea ce nu era adevărat pentru patru sau cinci oameni.
- **Trei vorbe vechi de pe drum, schimbate**: Finn, „Dacă vedeți ceva strălucitor pe drum, nu vă uitați la mine.” (era „e al meu”) și „Un oraș mare, Altaris. Și eu, cu mâinile în buzunare. În ale mele.” (era „Lacăte mari, buzunare mari.”), fiindcă i-a promis Linei că nu mai fură; Fratele Elian, „Pas cu pas, Vale. Drumul e lung.” (era „frate”) · vorbe pe drum · `Assets/Resources/Drum/vorbe.txt:256`, `:257`, `:260`.

### Grupul pe drum: sfaturi, cuvântul dat, seara la han, lucrurile de seară (pasul 5_08 al turei de noapte, 27 decembrie 2026)

Niciun om cu nume, niciun loc și nicio misiune nouă. Textele și cifrele sunt propuse de Claude.

- **Cine ce ar face la garnizoana de la pod**: Roderick și Bram ar lupta, Fratele Elian și Finn ar ocoli · panoul garnizoanei; pe foaia celor două drumuri, un rând, dacă are loc · `Surse/Drum/evenimente.txt:230–233` · din `_teste/revizie/date/anexa_poveste.md` (pasul 10) · altă variantă: Finn s-ar strecura noaptea pe lângă orci.
- **Ce vrea fiecare la lupi, la mistreț, la călător și la căruță** · panoul întâmplării: fața lui, lângă alegere, și vorba lui, sub mouse · `Surse/Drum/evenimente.txt:41–44`, `:50–53`, `:60–63`, `:69–72` · altă variantă: doar fața, fără vorbă.
- **Finn nu ia din căruță ca un hoț**: „Nu fur, Vale. Dar căruța asta nu mai e a nimănui. Lasă-mă să ciocănesc puțin.” · „O căruță răsturnată” · `Surse/Drum/evenimente.txt:71` · promisiunea făcută Linei rămâne întreagă.
- **Șase vorbe la locurile de pe ocoliș** (copacul mare, stâna, Poarta de piatră, muchia dealului, castelul); cea mai apăsată e a lui Finn, la castel: „O poartă închisă. Nu pot trece pe lângă una fără să bat.” · panourile acelor locuri · `Surse/Drum/evenimente.txt:175`, `:203`, `:220`, `:214`, `:220` · altă variantă: fără ele.
- **La plecare, fiecare îi cere lui Vale un cuvânt, iar Vale îl dă**: Finn, „Nicio seară fără cină.”; Fratele Elian, „Niciun om lăsat la nevoie.”; Roderick, „Cineva de strajă în fiecare noapte.”; Bram, „Niciun fier lăsat rupt două nopți la rând.” · discuția dinaintea primului drum cu o noapte pe el, tabăra, cartea, sosirea · `Surse/Drum/grup.txt:20–62`, `Assets/Scripts/Sat/GrupulPeDrum.cs:117–126` · din anexă · alte variante: „Făgăduieli”, ca nume; le cere mama, la cină; la Elian, oameni ajutați în întâmplări, nu răniți oblojiți.
- **Finn a flămânzit „la Margine”**: „Am flămânzit destul la Margine cât să știu cum merge omul a doua zi.” · discuția de la plecare · `Surse/Drum/grup.txt:25` · din Actul 1 (fura ca să-și hrănească mama și sora).
- **Roderick**: „Douăzeci de ierni am dormit doar când veghea altul.” · discuția de la plecare · `Surse/Drum/grup.txt:43` · din Actul 1 (douăzeci de ierni de strajă).
- **Bram ia cu el „nicovala de drum”** · discuția de la plecare · `Surse/Drum/grup.txt:57` · numele abilității lui de la tabără.
- **La sosire, fiecare spune ce s-a ales de cuvântul lui**, ținut sau călcat; Elian, la unul călcat: „Eram și eu acolo, Vale. Vina nu e doar a ta.” · la porțile satului următor · `Surse/Drum/grup.txt:66–127`.
- **„Umăr la umăr”**, ce fac toți pentru Vale când e aproape doborât, de la încrederea 3 în sus · în luptă, în carte, în tabără · `Assets/Scripts/Lupta/LuptaPeRunde.Grup.cs:22` · alte variante: „Lângă tine”; „Nu ești singur”; câte un nume pentru fiecare.
- **„Scut și lumină” (cu Fratele Elian), „Deschide-mi drum” (cu Finn), „Spate în spate” (cu Roderick), „Nicovala și ciocanul” (cu Bram)**: ce fac doi împreună, de la încrederea 5 · în luptă, în carte, în tabără · `Assets/Scripts/Lupta/LuptaPeRunde.Grup.cs:25` · din `_teste/revizie/date/anexa_lupta.md`, 4.5 · alte variante, pentru ultimele două: Roderick îl învață pe Vale Contraatacul la despărțire; Bram îi lucrează armura.
- **Cine a scăpat podul de orci nu plătește patul din prima seară**: „Voi ați deschis podul. Patul din seara asta e din partea casei.” Altfel, și în nopțile de după, 8 monede · hanul din Rast · `Surse/Drum/grup.txt:137`, `Surse/Satuc/discutii.txt:100` · alte variante: pe gratis cât e podul liber; prima noapte pe gratis pentru toți.
- **Sala hanului e mai mare decât taverna doamnei Agnes**; Berta hrănește întâi și întreabă pe urmă, usucă mușețel deasupra cuptorului; paturile au saltele de paie; grăjdarii joacă zaruri pe monede mărunte · seara la han · `Surse/Drum/grup.txt:140–186` · din anexă (pasul 14) · altă variantă: o cină „neatinsă”, ca semn rău. Am lăsat-o deoparte: aici nu se arată nimic din ce vine după Rast.
- **Fratele Elian doarme în biserică pe o bancă**, „Să aud dacă bate cineva noaptea.” · seara la han, dacă rămâne lângă Vale · `Surse/Drum/grup.txt:161`.
- **Finn, despre ai lui**: „De când am plecat, în fiecare seară mă întreb ce au mâncat ele. Mama și Lina.” · seara la han, dacă rămâne lângă Vale · `Surse/Drum/grup.txt:179`.
- **Finn câștigă șase monede la zaruri**, fără să trișeze: „La zaruri, cine numără n-are de ce să trișeze.” · seara la han · `Surse/Drum/grup.txt:172` · altă variantă: poate și pierde.
- **Mierea lui Issem**, „De la stupul cel bun.”: o măsură, 5 monede, una pe zi · Baum, tabăra, rucsacul · `Surse/Drum/grup.txt:190`, `:195`, `Assets/Scripts/Sat/Ratia.cs:40` · din Actul 1 (mierea fermierului) · altă variantă: o ploscă de vin fiert.
- **Și călătorul cu măgarul are miere de vânzare** · „Un călător” · `Surse/Drum/evenimente.txt:57`.
- **Bătrâna Morwen dă în dar mușețel și o alifie**, după ce Vale a vorbit cu Elian: „Nu le vând: le dau.” · Baum, tabăra, rucsacul · `Surse/Drum/grup.txt:191`, `:198`, `Assets/Scripts/Sat/Ratia.cs:41` · în Actul 1 a făcut o alifie verzuie pentru rana lui Ember.
- **Fratele Elian toarnă lumânări din ceara lui Issem** și dă două legături, după aceeași discuție; „Le pui în felinar, la marginea taberei: cine stă de strajă vede mai departe.” · Baum, tabăra, rucsacul · `Surse/Drum/grup.txt:192`, `:201`, `Assets/Scripts/Sat/Ratia.cs:43` · din Actul 1 · altă variantă: niște zaruri, pentru o seară veselă.
- **În căruța răsturnată e și o legătură de lumânări** · „O căruță răsturnată” · `Surse/Drum/evenimente.txt:66`.
- **Rămasul-bun de la Rast**: domnul Bram, „Pe mine mă cheamă nicovala, băiete. Întoarceți-vă întregi: eu dreg doar fier.”; unchiul, „Până aici am zis, băiete. De aici aveți cai, iar satul are nevoie de cineva la poartă.”, apoi, către Fratele Elian, „De Miriam am eu grijă. Pe băiat ți-l las ție, părinte.” Îi strânge mâna, o ia spre răsărit și nu se uită înapoi · la porțile Rastului, după vorbele despre cuvântul dat · `Surse/Drum/grup.txt:111–124` · altă variantă: doar rândul de pe pagina drumului, ca înainte.
- **Călătorul a stat o noapte lângă podul de piatră**: „N-am trecut. Dar noaptea, la foc veghează doar câțiva. Ceilalți dorm, de se aude până la râu.” · „Un călător”, la „(Ascultăm veștile.)” · `Surse/Drum/evenimente.txt:58` · înainte zicea doar că pe drumul mare pândesc orcii, ceea ce știai de la Kaia.

### Zimbracul și calul (pasul C5 al turei de noapte, 27 decembrie 2026)

Niciun loc nou; o misiune iese din carte. Că boierul dă un cal și un zimbrac și că zimbracul era promis orcilor e hotărât de autor. Numele, vorbele, darurile animalelor și cifrele sunt propuse de Claude.

- **Dâmb**, zimbracul grupului; îl botează Vale, după ce spune Frida: „Îl călărești ca pe un deal care respiră.” · țarcul din Rast, fișa lui, rucsacul, harta, tabăra · `Surse/Satuc/dar_animale.txt:153–156`, `Assets/Scripts/Sat/Animale.cs:17` · din `_teste/revizie/date/anexa_poveste.md`, 6.3 · alte variante: Rugină, Fuior, Ghindă, Molcom; numele ales de jucător dintre trei.
- **Zăbavă**, calul, un murg: „Nu se grăbește niciodată și n-a întârziat niciodată.” Mai e în grajd fiindcă „Niciun mesager n-a vrut să plece cu vești pe un cal cu numele ăsta.” · grajdurile regelui, fișa lui, rucsacul, tabăra · `Surse/Satuc/dar_animale.txt:204–211` · numele, din anexă, 6.3 · alte variante: Murgu, Ovăz; fără motivul de la grajd.
- **Șuvița roșie**: orcii îl însemnează din vreme pe cel pe care îl vor la bir. Vale o taie sau o lasă, iar jocul ține minte ce a ales; ce urmează din asta, după Rast, hotărăște autorul · țarcul, răspunsul boierului, fața și fișa lui Dâmb, tabăra · `Surse/Satuc/dar_animale.txt:135–154` · din anexă, 6.2 (varianta A) · alte variante: fără alegere; podul deschis scutește sătucul de bir (varianta B).
- **Ce o să le spună boierul orcilor**: „Atunci le spun că a murit de boală. Uneori merge.” sau, cu șuvița lăsată, „Le spun că ni l-ați luat cu sabia, și să vă caute pe voi.” · curtea boierului, la scrisoare · `Surse/Satuc/dar_animale.txt:82–92` · după anexă · altă variantă: boierul nu spune ce le va zice.
- **Boierul nu pomenește convoiul orcilor**, nici că a trecut, nici că n-a trecut. Cui vine peste pod îi spune doar „Drumeți dinspre răsărit n-am mai văzut de multă vreme.” · prima discuție cu el · `Surse/Satuc/dar_animale.txt:36` · din cifrele autorului, convoiul a trecut prin dreptul sătucului cu cel mult vreo trei zile înaintea grupului · **de hotărât**: a trecut pe acolo? Variante: „Mi-au trecut pe la poartă.”; „N-a mai venit nimeni pe drumul mare.”
- **Birul**: „Baumul a plătit în monede. Poșta plătește în zimbraci, doi pe an. Caii sunt prea firavi pentru ei.” · prima discuție cu boierul · `Surse/Satuc/dar_animale.txt:59` · „doi pe an” era și înainte.
- **Poșta mai are cinci cai**, patru după dar: „Cu patru cai, asta nu mai e poștă. E un grajd cu steag.” · replicile boierului · `Surse/Satuc/dar_animale.txt:55`, `:107` · din anexă · altă variantă: fără număr.
- **Scrisoarea e „pentru rege”**, nu pentru sfatul regelui, despre care nu e hotărât că există · discuția, cartea, obiectele de poveste · `Surse/Satuc/dar_animale.txt:72`, `Surse/Satuc/misiuni.txt:10` · altă variantă: „pentru sfatul regelui”.
- **„Zimbracul promis” nu mai e misiune**: îi ia locul șuvița roșie. Misiunea principală are trei pași la Rast: „Vorbim cu boierul sătucului.”, „Luăm zimbracul de la țarc și calul de la grajduri.”, „Trecem iar pe la boier, înainte de plecare.” · cartea și pasul de pe ecran · `Surse/Baum/misiuni_baum.txt:105–130` · altă variantă: misiunea de dinainte (o promisiune sau 15 monede pentru Frida).
- **Frida** miroase a mere, le zice orcilor „ăia”, nu-și ia rămas-bun și îi dă lui Vale un măr: „Pe cei promiși nu-i botezăm. E mai ușor așa.” · țarcul · `Surse/Satuc/dar_animale.txt:122–135`, `:159–162` · din fișa ei din anexă.
- **Surul lui Colm s-a întors singur**, „cu șaua curată”. „Iscoade, zic eu. Soră-sa, fata de la ținte, trece pe la el în fiecare zi. Frate-su îi zice Mânza. Numai el.” · grajdurile · `Surse/Satuc/dar_animale.txt:219–223` · din anexă, 4.3 · altă variantă: cele trei replici scoase.
- **Fratele Elian, despre călărit**: „Călăreț sunt și mai începător decât preot.” · grajdurile · `Surse/Satuc/dar_animale.txt:214`.
- **Cine pe ce merge**: Vale și Finn pe Dâmb, Fratele Elian pe Zăbavă · scenele, harta, drumul văzut de aproape · `Assets/Scripts/Sat/Animale.cs:57` · din anexă, 6.5.
- **Ce știe să facă fiecare și ce nu**: Dâmb „simte fiarele”, dar e „mâncăcios”; Zăbavă are „pas lin”, dar „nu se grăbește” · fișele lor, tabăra · `Assets/Scripts/Sat/Animale.cs:135` · „simte fiarele” e din propunerea acceptată de autor pe 23 decembrie; celelalte nu · altă variantă, din aceeași propunere: calul trimite dimineața o iscoadă înainte.
- **La șa**: „Pătură de șa”, venită cu Dâmb, și „Sac de ovăz”, de la Bătrânul Odo, după noaptea de la Gardul cailor: „Se prinde la șa.” · fișele, tabăra · `Assets/Scripts/Sat/Animale.cs:106`, `Surse/Satuc/discutii.txt:42` · alte variante: clopotul Fridei; potcoave de la domnul Bram.
- **La podul ars, cu animalele**: „Pe ea nu trece nici Dâmb, nici Zăbavă.” Râul se trece mai sus, unde „Dâmb intră primul și rupe râul cu pieptul”, sau chiar acolo, prin apă · „Podul ars”, dacă vin călare · `Surse/Drum/evenimente.txt:185–189` · altă variantă: cu animalele nu se trece pe acolo.
- **Zece vorbe despre călărit**: Finn, „Mi s-au odihnit tălpile. Acum mă doare altceva.”; Fratele Elian, „Zăbavă merge ca o rugăciune spusă încet.”; Vale, „Dâmb calcă rar, dar nu se oprește.” · pe drum, în baloane · `Assets/Resources/Drum/vorbe.txt:245–254`.
- **Noaptea, cu ei**: lupii vin, iar Dâmb „a pufnit și a bătut din copită”; fără foc, „n-a stat locului toată noaptea”; în pădure, „n-a avut ce paște și și-a băgat botul în desagi”; cine a stat de strajă doarme a doua zi în șa · ce scrie noaptea și dimineața, la tabără · `Assets/Scripts/Sat/TreburiTabara.cs:371`, `:449`, `:460`.
- **Într-o călătorie începută înainte de scenele astea** (cum e a ta, de la Rast), vestea „Călare” spune și: „De unde le vin numele știu Frida, la țarc, și Bătrânul Odo, la grajduri.” Cei doi au semnul „!” până le asculți scena, iar până atunci zimbracul de la țarc e „Zimbracul cel tânăr”, cu șuvița în coamă · prima hartă a sectorului deschisă, Rastul, țarcul · `Assets/Scripts/Sat/Animale.cs:64`.

## Lista a treia a autorului (28 decembrie 2026)

- **Stâna e acum loc pe hartă**, cu o descriere scurtă pe foaia ei („O stână sub Poarta de piatră: un țarc plin de oi și o colibă de nuiele. Doi câini mari o păzesc.”) · `Surse/Sector7/sector.txt`, `sector_loc=` · din întâmplarea ei de până acum · altă variantă: să nu fie pe hartă, iar întâmplarea ei să se mute la Poarta de piatră. (Muchia dealului a fost scoasă de autor.)
- **„Garnizoana tăcută”**, în loc de „Turnul tăcut” · numele de pe hartă și foaia locului: „Garnizoana de lemn de pe culmea vecină, găsită moartă fără nicio rană, cu un an înainte de război. Au ars-o; nimeni n-a aflat ce s-a întâmplat.” · `Surse/Sector7/sector.txt` · din Actul 1 („Drumul trezirii”): garnizoana de pe culmea vecină, arsă „cu garnizoana cu tot”; acolo nu are nume · alte variante: „Garnizoana arsă”, „Garnizoana de pe culme”.
- **Foile Porții de piatră, Pietrei cu semne, Locului crăpăturii și Fortului Străjii**, rescrise după pictura nouă: „O poartă de piatră surpată, cu mușchi și iederă pe ea; drumul vechi trece pe sub arc…”, „Puțin mai sus de Poarta de piatră, la piciorul stâncilor: piatra înaltă…”, „Capătul hărții soldatului, sus, dincolo de stânci…”, „…un zid de piatră și două foișoare ale Străjii Hotarelor…” · tot acolo · din imaginile Actului 1 · altă variantă: textele de dinainte.
- **Ultima alegere de la cinci locuri** spune că grupul e tot acolo, nu că trece mai departe: „(Nu luăm nimic.)”, „(Doar ne uităm.)”, „(Nu stăm în vânt.)”, „(Nu urcăm.)”, „(Lăsăm apa în pace.)” · panourile locurilor · `Surse/Drum/evenimente.txt` · înainte, toate erau „(Mergem mai departe.)”.
- **La un loc gol** se citește prima frază din descrierea lui de pe foaie, nimic nou.
