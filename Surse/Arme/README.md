# Armele grupului, în inventar

Fiecare om din grup are la „Arma” lucrul pe care îl ține cu adevărat (făcut, 25 decembrie 2026, în tura de noapte; **propus de Claude**: numele și rândurile). Desenele se fac cu `python Tools/img/arme_inventar.py`, apoi `python Tools/img/inventar_piese.py` le face umbra și lumina, iar `InterfataBuilder.Build` cu `Surse/Interfata/inventar.txt` le importă. Numele, desenul și rândul fiecăreia sunt într-un singur loc: `ArmaLui`, în `Assets/Scripts/Sat/Echipamentul.cs`.

| Cine | Arma | Desenul din `Assets/Resources/Echipament` | De unde e |
|---|---|---|---|
| Vale | Sabie de fier | `Assets/Art/Interfata/Iteme/Sabie.png`, neschimbat | obiectul din Actul 1 |
| Roderick | Sabie a Străjii | `SabieRoderick.png` | tăiată din desenul autorului în care Roderick e căzut (`Surse/Roderick/roderick_cazut.png`): sabia stă întreagă lângă el |
| Fratele Elian | Carte de rugăciuni | `CarteElian.png` | generată după cartea din imaginile autorului de la cimitir (mai jos) |
| Bram | Topor cu două tăișuri | `ToporBram.png` | tăiat din desenul autorului în care Bram e căzut (`Surse/Bram/bram_cazut.png`): toporul stă întreg lângă el |
| Finn | Cuțite de aruncat | `CutiteFinn.png` | cuțitul de aruncat al Actului 1 (`Surse/Finn/finn_cutit_act1.png`), de trei ori, în evantai: câte are la curea |
| Tessa | Arc lung | `ArcTessa.png` | arcul din desenul ei (`Surse/Satuc/oameni/arcasa.png`), fără mână, cu coarda trasă din nou și mai scurt, ca arcurile din Actul 1; e gata pentru când intră în grup |

Toate stau ca obiectele Actului 1: pe diagonală, cu lama sau vârful în dreapta sus, lumina din stânga sus, 512 px pe latura lungă. Toporul și sabia lui Roderick sunt aduse la culorile din pozele lor de luptă (cele căzute sunt pictate într-o lumină mai caldă).

## Cartea Fratelui Elian

Elian luptă cu lumina din palme, deci n-are o armă de ținut în mână. În Actul 1, la cimitir, „scoate de sub rasă o carte mică, legată în piele”, iar lumina iese „din carte și din palmele lui” (imaginile autorului: `elian_cimitir_2.png`, `_3`, `_4`). Cartea aceea e „arma” lui. **De ce nu cristalul**: la sfârșitul Actului 1 cristalul e în capul Toiagului celor 23, la Vale, iar unde e în Actul 2 n-a hotărât încă autorul.

GPT Image 2.6, high, 1K, fundal transparent, două variante din aceeași cerere: 2,5 credite. În joc e `carte_elian_gen_1.png`; `carte_elian_gen_2.png` rămâne rezervă (în `Tools/img/arme_inventar.py` se schimbă doar numele). Referințe: cartea închisă și cea deschisă, tăiate din imaginile de la cimitir, și o foaie cu șase obiecte din Actul 1, pentru penel și lumină.

> A single inventory item picture for a fantasy game, painted in exactly the same hand as the item pictures in image 3: realistic painterly rendering, worn old materials, crisp clean edges, warm light from the upper left, deep soft shading on the lower right. Subject: exactly the small old leather-bound book of images 1 and 2, complete and without the hands: dark brown worn leather with scuffed rounded corners, raised bands on the spine, a fine double golden border with small golden filigree in its corners, in the middle of the cover the golden diamond (rhombus) emblem with thin rays inside it, one tiny golden diamond above it. The book is closed and lies diagonally, tilted about 28 degrees clockwise so that its top points to the upper right, seen in a slight three-quarter view: the whole front cover, the spine at the left and the thick block of old yellowed pages at the right and below are visible. A warm white-golden light shines from between the pages, only inside the page block, gently lighting the edges of the leaves; nothing glows outside the outline of the book. The whole book is visible, centered, filling about 85 percent of the square. No hands, no person, no table, no ground, no shadow under it, no letters, no runes, no text anywhere. Isolated on a fully transparent background.

## O armă nouă

Un rând în `ArmaLui`, un desen de 512 px în `Assets/Resources/Echipament`, apoi `inventar_piese.py` și `InterfataBuilder.Build`, ca mai sus. Numele e fără articol („Topor cu două tăișuri”), iar rândul spune doar ce știe deja jucătorul. Cine n-are rând (Kaia) rămâne cu „Arma” și cu desenul locului.

`sabia_tata.png` și `sabie_fier.png`, din același folder, sunt săbiile de pus în mâna lui Vale în luptă.
