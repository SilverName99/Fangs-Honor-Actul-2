# Orcii noi (B): Scutașul și Vânătorul

Stegarul nu e făcut: vezi la sfârșit.

## Sursele (`generate/`, neatinse)

Toate cu GPT Image 2.6, quality high, fundal transparent. Referințe la toate: cei patru orci de acum (sau, la foi, desenul în picioare al omului) și o planșă cu pozele de apărare, lovit și căzut ale orcilor din Actul 1. Orcul colector nu a fost printre referințe.

| Fișier | Mărime | Credite | Lucrarea Higgsfield (promptul întreg e acolo) |
|---|---|---|---|
| `Scutas_Idle_gen1.png` | 1536×2048 | 2 | `084c6322-a489-43f5-bbab-2895cb45dbbe` |
| `Vanator_Idle_gen1.png` | 2048×2048 | 2 | `f6f551c0-c24f-43ed-aae8-b58e731139cf` |
| `Scutas_poze_gen1.png` | 3840×2160, cinci poze | 3,25 | `a0409889-eb65-47fa-ba89-52de76f8c57e` |
| `Vanator_poze_gen1.png` | 3840×2160, cinci poze | 3,25 | `6ea70d38-d7d4-4df3-b009-c314cbce3fd6` |

Foile cer: două celule late sus (cele două fapte), trei jos (lovit, ferit, căzut), aceeași mărime a trupului, nimic peste marginea celulei, fața spre stânga.

## Finisarea (din cod, fără credite)

`unelte_b/b_taiere.py` taie foile în figuri, apoi `unelte_b/b_finisare.py`: margini strânse, fără halou, grăuntele foilor netezit puțin, luminozitatea și saturația aduse spre desenul în picioare. La `Scutas_Ferit`, steaua de lumină de pe marginea scutului a fost scoasă; au rămas doar așchiile.

`_Idle` și `_Stat` sunt același desen (1600 px înălțime). `_Fata` are 260×260, ca `Fete/Zdrobitor.png`.

## Mărimea pe câmp (propunere)

| Orc | PPU | Înălțime |
|---|---|---|
| Scutașul | 206 | 7,8 unități (orcul are 8,1 până în creștet): mai scund și mai lat |
| Vânătorul | 195 | 8,2 unități până în vârful urechilor, cât Aruncătorul până la creastă; cu sulița are 8,3 unități lățime |

## Numerele pentru `Surse/lovituri.txt`

Înălțimea imaginii față de el în picioare (`_Stat` = 1), potrivită după cap. La `Scutas_Lovit`, `Scutas_Cazut` și `Vanator_Cazut` capul e întors sau aplecat, deci e potrivit din ochi (greșeală de câteva procente).

| Poza | Scutas | Poza | Vanator |
|---|---|---|---|
| `Izbitura` | 0.695 | `Sulita` | 0.68 |
| `Pavaza` | 0.648 | `Panda` | 0.691 |
| `Lovit` | 0.872 | `Lovit` | 0.969 |
| `Ferit` | 0.894 | `Ferit` | 1.033 |
| `Cazut` | 0.765 | `Cazut` | 0.766 |

`Vanator_Sulita` e foarte lată (2176×895): la limita de lățime de acum (0,45–0,5 din ecran) ar ieși mică; îi trebuie cam 0,62, ca la Roderick.

## Pentru oase

- Scutașul ține mâna pe marginea de sus a scutului: scutul și mâna merg împreună, ca o singură piesă. Gamba dinspre scut e acoperită în parte de el.
- Vânătorul: sulița trece peste fustă și peste sfoara iepurilor. Ce e sub ea trebuie umplut la tăiere, dacă brațele o mișcă mult.

## Stegarul

Din partea de 14 credite au rămas 3,5. Desenul în picioare (2) și foaia cu poze (3,25) cer 5,25, fără nicio reluare. În plus, limita nopții a fost atinsă (871 − 675,75 = 195,25, peste pragul de 186). Tot ce-i trebuie: 5,25 credite, 8,5 cu o reluare a foii.
