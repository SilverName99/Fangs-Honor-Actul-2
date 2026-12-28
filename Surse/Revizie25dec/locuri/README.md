# Imaginile locurilor de pe harta Sectorului 7 (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta și scripturile `../pregateste.py`, `../compune.py`.

Ai ales pe 23 decembrie „o imagine și un paragraf la fiecare loc”, cu imaginile Actului 1 unde există. Aici e câte o imagine pentru fiecare loc de pe hartă: `<id>.png` (800×450, pentru cardul locului: `Assets/Resources/Locuri/<id>.png`) și `mari/<id>.png` (aceeași, la 1920×1080 sau cât de mare e sursa). Niciuna n-are oameni în ea, în afară de orcii de la pod.

| Loc | Fișier | De unde | Credite |
|---|---|---|---|
| Tabăra Kaiei | `tabara_kaiei.png` | Actul 1, neatinsă: `Harta Satul/Padure/Padure camp.png` | 0 |
| Piatra cu semne | `piatra.png` | Actul 1, tăiată: `Misiuni/Roderick/Drumul catre crapatura/A treia zi/drum_piatra.png`, doar piatra și urmele de gheare (fără Vale și Roderick, care erau în stânga) | 0 |
| Podul ars | `pod_ars.png` | Actul 1, `…/Prima zi/drum_rau.png`, fără Vale și Roderick | 0,75 |
| Poarta de piatră | `poarta_piatra.png` | Actul 1, `…/A doua zi/drum_poarta.png`, fără cei doi | 0,75 |
| Copacul mare | `copac.png` | Actul 1, `Misiuni/Roderick/Locul de lupta/roderick_locul_3.png`, fără cei doi | 0,75 |
| Locul crăpăturii | `crapatura.png` | Actul 1, `…/Intoarcerea/drum_fara_rapa.png` (dunga de pământ în iarba albă de brumă), fără cei doi | 0,75 |
| Trecătoarea | `trecatoare.png` | Actul 1, `…/A doua zi/drum_turn_3.png` (creasta, cu stepa roșiatică dedesubt), fără cei trei călăreți | 0,75 |
| Fortul Străjii | `fort.png` | Actul 1, `…/A doua zi/drum_turn_1.png` (poarta fortului de piatră, cu steagul Străjii), fără soldați și cal, cu focul stins | 0,75 |
| Castelul de pe stâncă | `castel.png` | generată, după castelul de pe harta sectorului | 2 |
| Garnizoana tăcută (până pe 28 decembrie 2026, „Turnul tăcut”) | `turn_tacut.png` | cea de dinainte (generată, 2 credite), editată: fără turnul de piatră, cu ce a rămas din garnizoana de lemn din Actul 1 (`drum_turn_4.png`); `Surse/Sector7/actul1/` | 2,75 |
| Podul de piatră | `pod.png` | generată: garnizoana orcilor (aceeași imagine ca întâmplarea `bariera_pod_piatra`) | (2, la întâmplări) |
| Podul de piatră, liber | `pod_liber.png` | editarea celei de sus: fără orci, bariera ruptă, steagurile jos, focul stins | 0,75 |
| Sătucul cu cai | `satuc.png` | harta sătucului din joc, cu piesele pe ea (`Surse/Satuc/harta/harta_intreaga.png`), micșorată | 0 |
| Baum | `baum.png` | o bucată mărită din harta sectorului (`Surse/Sector7/sector_zi.png`) | 0 |
| Vadul | `vad.png` | generată: vadul de sub castel (nu e încă loc pe hartă; pentru popasurile de pe ocoliș, acceptate) | 2 |

**De știut:**
- La cele cinci „fără oameni” din Actul 1, restul imaginii e pixel cu pixel al tău: modelul a scos oamenii, iar `../compune.py` a pus înapoi peste original doar locul de unde au plecat. La **Fort** n-a mers așa (modelul a repictat ceața și tufele), deci acolo imaginea e editarea întreagă: arată ca a ta, dar nu e identică.
- **Fortul** l-am lăsat fără foc și fără lumină în turn, ca imaginea să nu spună dacă mai stă cineva acolo (în joc scrie doar „fosta garnizoană a lui Roderick”).
- **Castelul** n-are steaguri, fum sau lumini: al cui e și cine stă în el n-ai hotărât.
- **Garnizoana tăcută**: cioturile arse ale palisadei, stâlpii porții, foișorul de lemn ars și fântâna, la unsprezece ani după foc. Turnul de piatră a ieșit de pe card și de pe hartă (cerut de autor, 28 decembrie 2026).
- **Baum** e doar un decupaj din hartă, nu o pictură ca restul; dacă nu-ți place, cardul Baumului poate rămâne fără imagine.
- Pe cardul podului: `pod.png` cât ține garnizoana, `pod_liber.png` după ce a căzut (semnul `pod_liber`).

## Cum s-au făcut

Sursele generate, neatinse, sunt în `generate/`. `python Surse/Revizie25dec/pregateste.py locuri` face din ele și din imaginile Actului 1 toate fișierele de mai sus (tabelul `LOCURI` din script spune, pentru fiecare, sursa, editarea și cutia tăiată).

**Scosul oamenilor** (Nano Banana 3, 2K, 16:9, cu imaginea Actului 1 ca singură referință). Exemplu, podul ars:

> Edit image 1. Remove the two travellers with backpacks who stand in the foreground on the left. Paint what was behind them: the rocky river bank covered with fallen autumn leaves, the dark rushing water and the lower timbers of the burnt bridge. Keep everything else exactly as it is: the burnt wooden bridge with its charred posts and the single remaining charred beam, the river and its rapids, the autumn forest and hills, the tree branch with orange leaves at the top left, the clouded sky, the same light, colours and painterly style. Add nothing new. No people, no animals, no text.

La fel la poarta de piatră (cei doi de pe drum), la copac (cei doi din stânga), la crăpătură (cei doi de pe stâncă), la trecătoare (cei trei călăreți; acolo vârful unei sulițe rămăsese despărțit de călăreț, deci pragul e mai mic, doar în jurul lor) și la fort (*Remove the two soldiers and the horse. Put out the fire in the iron brazier at the right edge, leaving a cold, empty iron basket, and darken the lit window of the watchtower…*).

**Cele generate** (GPT Image 2.6, 2K, high, 16:9: cu el au ieșit cel mai aproape de Actul 1 și zonele sătucului, pe 19 decembrie). Ca referințe de stil au mers imaginile Actului 1 de mai sus, **fără oameni** (ca modelul să nu-i pună înapoi), iar ca referință de loc, bucata din harta sectorului.

- Castelul: bucata de hartă cu castelul, poarta de piatră, podul ars.
  > A painted game illustration in exactly the style of images 2 and 3 (paintings from the same game): richly detailed semi-realistic digital painting, an autumn medieval fantasy land, earthy slightly desaturated colours with orange, red and gold leaves, warm low light, soft mist, deep shadows, crisp painterly detail, cinematic 16:9 composition. Scene: a small castle on a tall rock in an autumn forest, seen from the road below. A compact castle of grey stone, with a round keep, two smaller towers, a curtain wall with battlements and reddish tiled roofs, stands on top of a steep grey rock that rises out of the trees; a narrow path winds up the rock to its gate. Around the rock, a dense forest of pines and oaks in orange, red and gold; in the foreground the dirt road, and lower on the right a glimpse of the river at a ford. The castle and its rock are those of image 1 (a map of the place, seen from above), here seen from the ground. Nothing tells whose castle it is or whether anyone lives in it: no banners, no flags, no coats of arms, no smoke, no lit windows, no people, no animals. No text, no letters, no frame, no interface.
- Turnul tăcut: bucata de hartă cu turnul, `drum_turn_4.png` (garnizoana cum era), trecătoarea fără călăreți.
  > A painted game illustration in exactly the style of images 2 and 3 (paintings from the same game): richly detailed semi-realistic digital painting, a medieval fantasy land in late autumn, cold grey mist, muted colours, deep shadows, crisp painterly detail, cinematic 16:9 composition. Scene: the burnt ruin of a border garrison on a mountain ridge, many years after the fire, seen from the stony path that climbs to it. A round stone watchtower, blackened by fire, roofless, its top broken, stands on a bare rocky spur. Around it are the charred stumps of a log palisade and the two burnt posts of what was its gate: the palisade and the gate of image 2, after the fire and after eleven years of wind and rain. Dry grass and brambles have grown through the old ashes. Cold mist drifts around the ridge; behind it, grey mountains with a little snow, as in image 3, and far below on the right the reddish steppe. The tower and its peak are those of image 1 (a map of the place, seen from above), here seen from the ground. Overcast, cold, utterly still: a place that feels wrong and abandoned. No people, no bodies, no bones, no animals, no birds, no banners, no fire, no smoke, no light. No text, no letters, no frame, no interface.
- Vadul: castelul generat mai sus (ca să fie același castel) și podul ars.
  > … Scene: a ford, the place where an old dirt road crosses a wide, shallow river in an autumn forest, seen from the near bank. The water runs fast and clear, ankle deep, over gravel bars and flat stones; the wheel ruts of the road go down the near bank into the water and come out again on the far bank, where the road climbs into the trees. Mossy boulders, reeds and fallen leaves along the banks, pines and oaks in orange and gold on both sides, mist over the water. Far behind and above the trees, small in the distance, stands the same castle on its tall grey rock as in image 1, seen from below. No bridge, no boats, no people, no animals, no banners, no smoke, no lights. …
- Podul de piatră: rețeta e în `../evenimente/README.md`. `pod_liber` e editarea ei (Nano Banana 3, 2K):
  > Edit image 1: the same place a day after the orc garrison was defeated and driven away. Remove the four orcs. The campfire is out: cold grey ashes and charred logs inside its ring of stones, no flame and no smoke. The barrier of crossed sharpened stakes at the head of the bridge is broken and dragged aside, so the road onto the stone bridge is open. The two red banners with the skull are torn down: their poles stand bare or lean broken, and one torn red banner lies trampled in the mud. One hide tent has collapsed. A dropped orc axe and a dented spiked helmet lie on the ground near the ashes. Keep everything else exactly as it is: … No people, no orcs, no bodies, no animals, no text.

Toate au ieșit din prima; niciuna n-a fost respinsă.
