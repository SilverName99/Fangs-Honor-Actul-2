# Orcii de acum, întregiți, și două înfățișări noi ale orcului obișnuit (A)

Făcute de Claude în 24 decembrie 2026, la cererea autorului. Planșele: `planse/a_orcii_de_acum.png`, `planse/a_trei_orci.png`, `planse/a_pe_camp.png`. Imaginile gata sunt în `poze/`, cele neatinse în `generate/`, scripturile în `unelte_a/` (merg din folderul de lucru al sesiunii; căile sunt scrise în ele).

## Numerele pentru `Surse/lovituri.txt`

Înălțimea fiecărei imagini față de el în picioare, potrivită după cap, ca la celelalte.

| Orc | lovitura întâi | a doua | lovit | ferit | în picioare | căzut |
|---|---|---|---|---|---|---|
| Orc | `Orc_Atac` 1,00 | `Orc_Racnet` 0,93 | `Orc_Lovit` 1,00 | `Orc_Ferit` 0,91 | `Orc_Stat` 1 | `Orc_Cazut` 0,72 |
| Orc2 | `Orc2_Atac` 1,00 | `Orc2_Racnet` 0,94 | `Orc2_Lovit` 1,00 | `Orc2_Ferit` 0,91 | `Orc2_Stat` 1 | `Orc2_Cazut` 0,72 |
| Orc3 | `Orc3_Atac` 1,00 | `Orc3_Racnet` 0,96 | `Orc3_Lovit` 1,00 | `Orc3_Ferit` 0,92 | `Orc3_Stat` 1 | `Orc3_Cazut` 0,72 |
| Zdrobitor | cea din joc 1,00 | `Zdrobitor_CiocanulSus` 1,05 | cea din joc 1,00 | `Zdrobitor_Ferit` 0,89 | `Zdrobitor_Stat` 1 | `Zdrobitor_Cazut` 0,75 |
| Aruncator | cea din joc 1,01 | `Aruncator_Zimtat` 1,05 | cea din joc 1,01 | `Aruncator_Ferit` 0,92 | `Aruncator_Stat` 1 | `Aruncator_Cazut` 0,78 |
| Tobosar | cea din joc 1,00 | `Tobosar_Bat` 0,89 | cea din joc 1,00 | `Tobosar_Ferit` 0,91 | `Tobosar_Stat` 1 | `Tobosar_Cazut` 0,65 |

- Atacul și lovitul au gol deasupra, măsurat ca un singur număr, 1,00, să meargă la amândouă, la toți trei. `Orc_Lovit` înlocuiește fișierul din joc, dar are pânza mai scurtă (1070 px, nu 1304): cu același număr, omul iese de 1,22 ori mai mare, cât în picioare.
- „Căzut” e îngenuncheat, ca în desenele autorului. Numărul e înălțimea lui adevărată; nu e „lungimea cât el în picioare”, ca la eroii culcați.
- `Orc2_Fata.png`, `Orc3_Fata.png`: 330×330, încadrate ca `Fete/Orc.png`.

## Pentru oase

- `Orc2_Idle.png` și `Orc3_Idle.png` au pânza lui `Surse/Orc/orc_idle.png` (1024×1600), cu tălpile, picioarele, mâinile și toporul în același loc. Conturul se suprapune 96–97%; diferă doar umărul, părul sau coiful. Aceleași oase, același PPU (188).
- Ce trebuie mutat în contururi: la Orc2 blana atârnă pe lângă brațul din stânga până la y≈755, iar cozile cad pe piept (țin de trunchi). La Orc3 coiful trece cu vreo 12 px peste creștet, iar umărul e mai mic.
- `Zdrobitor_CiocanulSus_camp.png` (1447×1800): ciocanul ridicat, pentru câmp, la scara lui `zdrobitor_idle.png` (PPU 178). Pânza e mai largă cu 190 px în stânga și în dreapta și mai înaltă cu 200 px doar în sus, deci cu pivotul jos la mijloc cizmele cad pe locul celor din statul în luptă (739 px între ele, față de 740).

## Rețetele

1. **`A1_opt_poze_gen.png`** (GPT Image 2.6, 4K 3840×2160, high, transparent; 3,25 credite). Referințe: o schiță 4×2 cu cei patru orci în picioare (`unelte_a/asezare1.py`), desenul fiecăruia mare și `Roderick_Ferit.png` în oglindă, doar ca ghid de poziție. Sus toți se feresc; jos: răcnetul, ciocanul ridicat, toporul zimțat, bățul de tobă.
2. **`A2_orc_racnet_gen.png`** (Nano Banana 3, 2K, transparent; 0,75). În prima foaie, umărul cu țepi al orcului ieșise pe partea cealaltă, iar toporul avea două lame. Corectat după `orc_idle.png`.
3. **`A3_orc2_idle_gen.png`, `A4_orc3_idle_gen.png`** (Nano Banana 3, 2K, 2:3, transparent; 0,75 fiecare). Referință: `orc_idle.png` pe gri, pe o pânză 1120×1680; cererea: alt om, aceeași poziție „pixel for pixel”.
   - Orc2: piele verde-cenușie închisă, două cozi negre cu inele de os, inel în nas, un colț rupt, blană de lup cu laba legată pe piept, curele în cruce.
   - Orc3: piele ocru, jumătate de față vopsită ca un craniu, coif ruginit cu apărătoare de piele, urechea ruptă, inel pe colț, cămașă de zale, umăr de fier fără țepi.
4. **`A5_orc2_poze_gen.png`, `A6_orc3_poze_gen.png`** (Nano Banana 3, 4K, 16:9, transparent; 2 fiecare). Referință: o foaie 3×2 (`unelte_a/asezare2.py`) cu omul nou în prima căsuță și cele cinci poze ale orcului de acum în celelalte; cererea: cei cinci devin omul din prima căsuță, pozele rămân.
5. **`A7_orc2_blana_gen.png`** (Nano Banana 3, 2K; 0,75). În pozele lui Orc2, blana căpătase un cap de lup ca viu. Umerii au fost strânși pe o foaie, capul scos și blana pusă la loc (`unelte_a/blana.py`), și la desenul în picioare.

Fără credite: „căzut” e din desenele autorului din Actul 1 (`curata_desen.py --denoise 5`), „stat” din desenele de acum.

## Culorile

- Desenul în picioare al orcului obișnuit are pielea cea mai apropiată de ceilalți orci (saturația pielii 164, față de 162 la zdrobitor și 156 la aruncător). Atacul era prea galben și prea deschis (196). Așa că atacul și lovitul au fost aduse spre el, nu invers.
- Imaginile noi: petele roz de pe piele stinse, apoi culoarea adusă pe jumătate spre desenul în picioare al aceluiași orc, marginile curățate (văzute la 400%, pe închis și pe deschis).
- `Zdrobitor_CiocanulSus`: picioarele strânse cu 8% la tălpi, ca distanța dintre cizme să fie cea din statul în luptă.

## Runda a doua (24 decembrie 2026), după critic: doar din cod, fără credite

Scripturile sunt în `unelte_a/runda2/`.

- **`Tobosar_Ferit`**: scos al treilea braț, cu bățul lui. Rămân mâna de pe tobă și cea cu bățul ridicat.
- **Răcnetul, la cei trei**: scoase cele două linii portocalii de pe gât.
- **Feritul, la cei trei**: toporul are acum capul din răcnet (vârful de fier, curelele în cruce, țepușa), pus pe coada din mână.
- **Petele mov de pe piele**: aduse la verdele din jur, cu umbra păstrată, la `Orc_Ferit`, `Orc_Racnet`, `Zdrobitor_Ferit`, `Zdrobitor_CiocanulSus`, `Tobosar_Ferit`, `Aruncator_Zimtat`, `Aruncator_Ferit`, `Orc2_Racnet`, `Orc2_Ferit`.
- **Orc2**: două cozi peste tot (la „căzut”, părul strâns pe ceafă a rămas), fără cercel, colțul din stânga imaginii rupt în atac, răcnet, lovit și ferit. Pielea, adusă spre ceilalți orci, la fel în toate pozele: nuanța 19–20, saturația 117–125 (înainte 21–24 și în jur de 90; orcul de acum are 16–17 și 156–166).
- **`Orc2_Fata`, `Orc3_Fata`**: tăiate din nou din desenele în picioare, cu urechile întregi.
- **`Zdrobitor_CiocanulSus`** și **`_camp`**: platoșa cu țepi din desenul în picioare, rotită cu 76 de grade, în spatele brațului ridicat. Cizmele și pânza variantei de câmp sunt neschimbate.
- **`Aruncator_Zimtat`, `Aruncator_Ferit`**: topoarele de la brâu și vârful cizmei din față, din desenul în picioare.
